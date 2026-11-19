/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2017 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program. If not, see <http://www.gnu.org/licenses/>.
 */
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.BackendData;
using Inventec.Common.Adapter;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace HIS.Desktop.Plugins.BedRoomPartial.TrackingTab
{
    /// <summary>
    /// Task 57970: loads the treatment sheets of a treatment and builds the grid rows.
    /// Two calls per load: api/HisTracking/GetView (sheets in the date range) and api/HisTracking/GetData
    /// (orders, medicines, materials of the whole treatment, the source of the Mps000062 print).
    /// </summary>
    internal class TrackingSheetLoader
    {
        const string URI_TRACKING_GET_DATA = "api/HisTracking/GetData";

        /// <summary>IS_NOT_PRES = 1: medicine / material taken out of the prescription (not shown, same as the Mps000062 print)</summary>
        const short IS_NOT_PRES__TRUE = 1;

        static readonly HashSet<long> PrescriptionTypeIds = new HashSet<long>
        {
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONK,
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT,
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT,
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONM
        };

        static readonly HashSet<long> SubclinicalTypeIds = new HashSet<long>
        {
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN,
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__CDHA,
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__SA,
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__NS,
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TDCN,
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__GPBL
        };

        static readonly HashSet<long> ProcedureTypeIds = new HashSet<long>
        {
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TT,
            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PT
        };

        /// <summary>Last error of Load (API failure), shown by the caller</summary>
        internal CommonParam LastParam { get; private set; }

        /// <summary>
        /// Loads the sheets of the treatment with TRACKING_TIME in [timeFrom, timeTo] (yyyyMMddHHmmss, 0 = no bound),
        /// newest first. Returns null when the sheet list cannot be loaded.
        /// </summary>
        internal List<TrackingRowADO> Load(long treatmentId, long timeFrom, long timeTo, long workingDepartmentId)
        {
            List<TrackingRowADO> result = null;
            try
            {
                this.LastParam = new CommonParam();
                if (treatmentId <= 0)
                    return new List<TrackingRowADO>();

                List<V_HIS_TRACKING> trackings = this.LoadTrackings(treatmentId, timeFrom, timeTo);
                if (trackings == null)
                    return null;
                if (trackings.Count == 0)
                    return new List<TrackingRowADO>();

                HisTrackingDataSDO data = this.LoadTrackingData(treatmentId);
                result = this.BuildRows(trackings, data, workingDepartmentId);
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private List<V_HIS_TRACKING> LoadTrackings(long treatmentId, long timeFrom, long timeTo)
        {
            List<V_HIS_TRACKING> result = null;
            try
            {
                HisTrackingViewFilter filter = new HisTrackingViewFilter();
                filter.TREATMENT_ID = treatmentId;
                if (timeFrom > 0)
                    filter.TRACKING_TIME_FROM = timeFrom;
                if (timeTo > 0)
                    filter.TRACKING_TIME_TO = timeTo;
                filter.ORDER_FIELD = "TRACKING_TIME";
                filter.ORDER_DIRECTION = "DESC";
                Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => filter), filter));

                result = new BackendAdapter(this.LastParam).Get<List<V_HIS_TRACKING>>(HisRequestUriStore.HIS_TRACKING_GETVIEW, ApiConsumers.MosConsumer, filter, this.LastParam);
                if (result != null)
                    result = result.OrderByDescending(o => o.TRACKING_TIME).ThenByDescending(o => o.ID).ToList();
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private HisTrackingDataSDO LoadTrackingData(long treatmentId)
        {
            HisTrackingDataSDO result = null;
            try
            {
                CommonParam param = new CommonParam();
                TrackingDataInputSDO sdo = new TrackingDataInputSDO();
                sdo.TreatmentId = treatmentId;
                sdo.IncludeMaterial = true;
                result = new BackendAdapter(param).Get<HisTrackingDataSDO>(URI_TRACKING_GET_DATA, ApiConsumers.MosConsumer, sdo, param);
                if (result == null)
                    Inventec.Common.Logging.LogSystem.Warn("Task 57970: api/HisTracking/GetData returns null" + Inventec.Common.Logging.LogUtil.TraceData("param", param));
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private List<TrackingRowADO> BuildRows(List<V_HIS_TRACKING> trackings, HisTrackingDataSDO data, long workingDepartmentId)
        {
            List<TrackingRowADO> result = new List<TrackingRowADO>();
            try
            {
                OrderSource source = new OrderSource(data);
                Dictionary<string, string> doctorNames = this.GetDoctorNames(trackings);
                DateTime? firstDay = this.GetFirstTreatmentDay(data);

                foreach (V_HIS_TRACKING tracking in trackings)
                {
                    TrackingRowADO row = new TrackingRowADO();
                    row.Tracking = tracking;
                    row.Content = (tracking.CONTENT ?? "").Trim();
                    row.IsOtherDepartment = workingDepartmentId > 0 && tracking.DEPARTMENT_ID != workingDepartmentId;
                    this.FillDateInfo(row, tracking, firstDay, doctorNames);
                    this.FillSignState(row, tracking);
                    this.FillOrders(row, tracking, source);
                    row.SearchText = this.BuildSearchText(row);
                    result.Add(row);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private void FillDateInfo(TrackingRowADO row, V_HIS_TRACKING tracking, DateTime? firstDay, Dictionary<string, string> doctorNames)
        {
            try
            {
                DateTime? time = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(tracking.TRACKING_TIME);
                if (time == null)
                    return;
                row.DateText = time.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

                string timeLine = time.Value.ToString("HH:mm", CultureInfo.InvariantCulture);
                if (firstDay != null && time.Value.Date >= firstDay.Value)
                {
                    int day = (int)(time.Value.Date - firstDay.Value).TotalDays + 1;
                    timeLine += " · " + String.Format(TrackingTabText.Get(TrackingTabText.TREATMENT_DAY), day);
                }
                row.InfoLines.Add(timeLine);

                if (!String.IsNullOrWhiteSpace(tracking.DEPARTMENT_NAME))
                    row.InfoLines.Add(tracking.DEPARTMENT_NAME);

                string doctorName = null;
                if (!String.IsNullOrWhiteSpace(tracking.CREATOR) && doctorNames.TryGetValue(tracking.CREATOR.Trim().ToLower(), out doctorName) && !String.IsNullOrWhiteSpace(doctorName))
                    row.InfoLines.Add(String.Format(TrackingTabText.Get(TrackingTabText.DOCTOR_PREFIX), doctorName));
                else if (!String.IsNullOrWhiteSpace(tracking.CREATOR))
                    row.InfoLines.Add(String.Format(TrackingTabText.Get(TrackingTabText.DOCTOR_PREFIX), tracking.CREATOR));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Same mapping as task 57957 (HisTrackingList)</summary>
        private void FillSignState(TrackingRowADO row, V_HIS_TRACKING tracking)
        {
            try
            {
                long stt = tracking.EMR_DOCUMENT_STT_ID ?? 0;
                if (stt == IMSys.DbConfig.HIS_RS.HIS_EMR_DOCUMENT_STT.SIGNING_FINISHED)
                {
                    row.SignState = EnumTrackingSignState.Signed;
                    row.SignText = TrackingTabText.Get(TrackingTabText.SIGN_SIGNED);
                }
                else if (stt == IMSys.DbConfig.HIS_RS.HIS_EMR_DOCUMENT_STT.UNSIGN || stt == IMSys.DbConfig.HIS_RS.HIS_EMR_DOCUMENT_STT.SIGNING)
                {
                    row.SignState = EnumTrackingSignState.Waiting;
                    row.SignText = TrackingTabText.Get(TrackingTabText.SIGN_WAITING);
                }
                else if (stt == IMSys.DbConfig.HIS_RS.HIS_EMR_DOCUMENT_STT.SIGNING_REJECTED)
                {
                    row.SignState = EnumTrackingSignState.Rejected;
                    row.SignText = !String.IsNullOrWhiteSpace(tracking.EMR_DOCUMENT_STT_NAME) ? tracking.EMR_DOCUMENT_STT_NAME : TrackingTabText.Get(TrackingTabText.SIGN_REJECTED);
                }
                else
                {
                    row.SignState = EnumTrackingSignState.NotSigned;
                    row.SignText = TrackingTabText.Get(TrackingTabText.SIGN_NOT_SIGNED);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void FillOrders(TrackingRowADO row, V_HIS_TRACKING tracking, OrderSource source)
        {
            try
            {
                List<TrackingOrderLineADO> lines = new List<TrackingOrderLineADO>();
                List<HIS_SERVICE_REQ> serviceReqs;
                if (source.ServiceReqsByTracking.TryGetValue(tracking.ID, out serviceReqs))
                {
                    foreach (HIS_SERVICE_REQ serviceReq in serviceReqs.OrderBy(o => o.INTRUCTION_TIME).ThenBy(o => o.ID))
                    {
                        row.ServiceReqCodes.Add(serviceReq.SERVICE_REQ_CODE);
                        if (PrescriptionTypeIds.Contains(serviceReq.SERVICE_REQ_TYPE_ID))
                            this.AddPrescriptionLines(lines, serviceReq, source);
                        else
                            this.AddServiceLine(lines, serviceReq, source);
                    }
                }

                if (!String.IsNullOrWhiteSpace(tracking.CARE_INSTRUCTION))
                    lines.Add(new TrackingOrderLineADO { Kind = EnumTrackingOrderKind.Care, Text = this.OneLine(tracking.CARE_INSTRUCTION) });

                // display order: procedure, medicine, subclinical, material, other, care (keeps request order inside a kind)
                lines = lines.Select((o, i) => new { Line = o, Index = i }).OrderBy(o => (int)o.Line.Kind).ThenBy(o => o.Index).Select(o => o.Line).ToList();
                // every order is shown and long ones wrap (no "+ N y lệnh khác", no "…"): the row grows, the grid scrolls by pixel
                row.OrderLines = lines;
                row.MoreText = "";
                row.ServiceReqCodes = row.ServiceReqCodes.Distinct().ToList();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void AddPrescriptionLines(List<TrackingOrderLineADO> lines, HIS_SERVICE_REQ serviceReq, OrderSource source)
        {
            try
            {
                List<HIS_EXP_MEST> expMests;
                if (!source.ExpMestsByServiceReq.TryGetValue(serviceReq.ID, out expMests))
                    return;
                foreach (HIS_EXP_MEST expMest in expMests)
                {
                    List<HIS_EXP_MEST_MEDICINE> medicines;
                    if (source.MedicinesByExpMest.TryGetValue(expMest.ID, out medicines))
                    {
                        foreach (var group in medicines.GroupBy(o => new { o.TDL_MEDICINE_TYPE_ID, o.TUTORIAL }))
                        {
                            V_HIS_MEDICINE_TYPE type = null;
                            source.MedicineTypes.TryGetValue(group.Key.TDL_MEDICINE_TYPE_ID ?? 0, out type);
                            string name = type != null ? type.MEDICINE_TYPE_NAME : "";
                            string unit = type != null ? type.SERVICE_UNIT_NAME : "";
                            lines.Add(new TrackingOrderLineADO
                            {
                                Kind = EnumTrackingOrderKind.Medicine,
                                Text = this.JoinParts(name, this.FormatAmount(group.Sum(o => o.AMOUNT), unit), this.OneLine(group.Key.TUTORIAL))
                            });
                        }
                    }

                    List<HIS_EXP_MEST_MATERIAL> materials;
                    if (source.MaterialsByExpMest.TryGetValue(expMest.ID, out materials))
                    {
                        foreach (var group in materials.GroupBy(o => o.TDL_MATERIAL_TYPE_ID))
                        {
                            V_HIS_MATERIAL_TYPE type = null;
                            source.MaterialTypes.TryGetValue(group.Key ?? 0, out type);
                            string name = type != null ? type.MATERIAL_TYPE_NAME : "";
                            string unit = type != null ? type.SERVICE_UNIT_NAME : "";
                            lines.Add(new TrackingOrderLineADO
                            {
                                Kind = EnumTrackingOrderKind.Material,
                                Text = this.JoinParts(name, this.FormatAmount(group.Sum(o => o.AMOUNT), unit))
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>One line per service request: its service names joined with " · "</summary>
        private void AddServiceLine(List<TrackingOrderLineADO> lines, HIS_SERVICE_REQ serviceReq, OrderSource source)
        {
            try
            {
                List<HIS_SERE_SERV> sereServs;
                if (!source.SereServsByServiceReq.TryGetValue(serviceReq.ID, out sereServs) || sereServs.Count == 0)
                    return;
                EnumTrackingOrderKind kind = EnumTrackingOrderKind.Other;
                if (ProcedureTypeIds.Contains(serviceReq.SERVICE_REQ_TYPE_ID))
                    kind = EnumTrackingOrderKind.Procedure;
                else if (SubclinicalTypeIds.Contains(serviceReq.SERVICE_REQ_TYPE_ID))
                    kind = EnumTrackingOrderKind.Subclinical;

                string text = String.Join(" · ", sereServs.Select(o => (o.TDL_SERVICE_NAME ?? "").Trim()).Where(o => o.Length > 0).Distinct());
                if (text.Length > 0)
                    lines.Add(new TrackingOrderLineADO { Kind = kind, Text = text });
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private string FormatAmount(decimal amount, string unit)
        {
            string number = amount == Math.Floor(amount) ? amount.ToString("0", CultureInfo.InvariantCulture) : amount.ToString("0.###", CultureInfo.InvariantCulture);
            return String.IsNullOrWhiteSpace(unit) ? number : number + " " + unit.Trim().ToLower();
        }

        private string JoinParts(params string[] parts)
        {
            return String.Join(" · ", parts.Where(o => !String.IsNullOrWhiteSpace(o)).Select(o => o.Trim()));
        }

        private string OneLine(string text)
        {
            if (String.IsNullOrWhiteSpace(text))
                return "";
            return String.Join(" ", text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(o => o.Trim())).Trim();
        }

        private string BuildSearchText(TrackingRowADO row)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(row.Content).Append(' ');
                foreach (TrackingOrderLineADO line in row.OrderLines)
                    sb.Append(line.Text).Append(' ');
                return Inventec.Common.String.Convert.UnSignVNese(sb.ToString()).ToLower();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return "";
        }

        private Dictionary<string, string> GetDoctorNames(List<V_HIS_TRACKING> trackings)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            try
            {
                HashSet<string> creators = new HashSet<string>(trackings.Where(o => !String.IsNullOrWhiteSpace(o.CREATOR)).Select(o => o.CREATOR.Trim().ToLower()));
                if (creators.Count == 0)
                    return result;
                List<V_HIS_EMPLOYEE> employees = BackendDataWorker.Get<V_HIS_EMPLOYEE>();
                if (employees == null)
                    return result;
                foreach (V_HIS_EMPLOYEE employee in employees)
                {
                    if (String.IsNullOrWhiteSpace(employee.LOGINNAME))
                        continue;
                    string key = employee.LOGINNAME.Trim().ToLower();
                    if (creators.Contains(key) && !result.ContainsKey(key))
                        result[key] = employee.TDL_USERNAME;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        /// <summary>Day 1 of the treatment: clinical in time, else in time</summary>
        private DateTime? GetFirstTreatmentDay(HisTrackingDataSDO data)
        {
            try
            {
                if (data == null || data.Treatment == null)
                    return null;
                long time = data.Treatment.CLINICAL_IN_TIME ?? data.Treatment.IN_TIME;
                DateTime? result = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(time);
                return result != null ? result.Value.Date : (DateTime?)null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return null;
        }

        /// <summary>Lookups built once per load (O(1) access while building the rows)</summary>
        private class OrderSource
        {
            internal Dictionary<long, List<HIS_SERVICE_REQ>> ServiceReqsByTracking = new Dictionary<long, List<HIS_SERVICE_REQ>>();
            internal Dictionary<long, List<HIS_SERE_SERV>> SereServsByServiceReq = new Dictionary<long, List<HIS_SERE_SERV>>();
            internal Dictionary<long, List<HIS_EXP_MEST>> ExpMestsByServiceReq = new Dictionary<long, List<HIS_EXP_MEST>>();
            internal Dictionary<long, List<HIS_EXP_MEST_MEDICINE>> MedicinesByExpMest = new Dictionary<long, List<HIS_EXP_MEST_MEDICINE>>();
            internal Dictionary<long, List<HIS_EXP_MEST_MATERIAL>> MaterialsByExpMest = new Dictionary<long, List<HIS_EXP_MEST_MATERIAL>>();
            internal Dictionary<long, V_HIS_MEDICINE_TYPE> MedicineTypes = new Dictionary<long, V_HIS_MEDICINE_TYPE>();
            internal Dictionary<long, V_HIS_MATERIAL_TYPE> MaterialTypes = new Dictionary<long, V_HIS_MATERIAL_TYPE>();

            internal OrderSource(HisTrackingDataSDO data)
            {
                if (data == null)
                    return;
                if (data.ServiceReqs != null)
                {
                    foreach (HIS_SERVICE_REQ item in data.ServiceReqs.Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE))
                    {
                        long? trackingId = item.TRACKING_ID ?? item.USED_FOR_TRACKING_ID;
                        if (trackingId.HasValue)
                            Add(this.ServiceReqsByTracking, trackingId.Value, item);
                    }
                }
                if (data.SereServs != null)
                {
                    foreach (HIS_SERE_SERV item in data.SereServs.Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE && o.SERVICE_REQ_ID.HasValue))
                        Add(this.SereServsByServiceReq, item.SERVICE_REQ_ID.Value, item);
                }
                if (data.ExpMests != null)
                {
                    foreach (HIS_EXP_MEST item in data.ExpMests.Where(o => o.SERVICE_REQ_ID.HasValue))
                        Add(this.ExpMestsByServiceReq, item.SERVICE_REQ_ID.Value, item);
                }
                if (data.ExpMestMedicines != null)
                {
                    foreach (HIS_EXP_MEST_MEDICINE item in data.ExpMestMedicines.Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE && o.IS_NOT_PRES != IS_NOT_PRES__TRUE && o.EXP_MEST_ID.HasValue))
                        Add(this.MedicinesByExpMest, item.EXP_MEST_ID.Value, item);
                }
                if (data.ExpMestMaterials != null)
                {
                    foreach (HIS_EXP_MEST_MATERIAL item in data.ExpMestMaterials.Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE && o.IS_NOT_PRES != IS_NOT_PRES__TRUE && o.EXP_MEST_ID.HasValue))
                        Add(this.MaterialsByExpMest, item.EXP_MEST_ID.Value, item);
                }
                if (this.MedicinesByExpMest.Count > 0)
                {
                    List<V_HIS_MEDICINE_TYPE> medicineTypes = BackendDataWorker.Get<V_HIS_MEDICINE_TYPE>();
                    if (medicineTypes != null)
                        this.MedicineTypes = medicineTypes.GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First());
                }
                if (this.MaterialsByExpMest.Count > 0)
                {
                    List<V_HIS_MATERIAL_TYPE> materialTypes = BackendDataWorker.Get<V_HIS_MATERIAL_TYPE>();
                    if (materialTypes != null)
                        this.MaterialTypes = materialTypes.GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First());
                }
            }

            static void Add<T>(Dictionary<long, List<T>> dic, long key, T item)
            {
                List<T> list;
                if (!dic.TryGetValue(key, out list))
                {
                    list = new List<T>();
                    dic[key] = list;
                }
                list.Add(item);
            }
        }
    }
}
