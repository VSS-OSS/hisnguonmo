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
using HIS.Desktop.Controls.Session;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Loads the list from the server and joins the pieces that the view does not have.
    /// The scope of the list is the scope of the screen "Xu ly yeu cau" (HIS.Desktop.Plugins.ExecuteRoom):
    /// the service requests of the room returned by api/HisServiceReq/GetLView with the same conditions
    /// (UCExecuteRoom___Load.cs, FillDataToGridServiceReq). Every service of these requests is one row
    /// (api/HisSereServ/GetViewGpbl); a request without executable service is one row of its own.
    /// The list is kept on the client; counting, client filters and paging run on it (UCExecuteRoomV2___Filter.cs).
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        /// <summary>Maximum number of IDs sent in one request.</summary>
        private const int MAX_ID_PER_REQUEST = 500;
        private const int PATIENT_CODE_LENGTH = 10;

        /// <summary>Patient box parsed once per load.</summary>
        private class PatientKeySearch
        {
            /// <summary>Exact patient code (the box holds digits), else null.</summary>
            internal string Code;
            /// <summary>Patient name or bed (the box holds text), else null.</summary>
            internal string Text;
            /// <summary>Requests of the room whose patient lies in a bed matching Text.</summary>
            internal HashSet<long> BedServiceReqIds = new HashSet<long>();
        }

        /// <summary>
        /// Load the list by the server filters, then apply the client filters and show the first page.
        /// Every action that changes data calls this to refresh the screen.
        /// </summary>
        private void FillDataToGridControl()
        {
            CommonParam param = new CommonParam();
            try
            {
                WaitingManager.Show();
                ClearServiceReqCache();
                ClearRowDetailCache();
                PatientKeySearch key = ParsePatientKey(param);
                Dictionary<long, L_HIS_SERVICE_REQ> serviceReqs = LoadServiceReqs(key, param);
                List<SereServRowADO> rows = new List<SereServRowADO>();
                if (serviceReqs.Count > 0)
                {
                    List<V_HIS_SERE_SERV_GPBL> views = LoadViews(key, param);
                    rows.AddRange(views.Where(o => o.SERVICE_REQ_ID.HasValue && serviceReqs.ContainsKey(o.SERVICE_REQ_ID.Value)).Select(o => new SereServRowADO(o)));
                    rows.AddRange(LoadRowsOfUncoveredServiceReqs(serviceReqs, rows, key, param));
                }
                if (rows.Count > 0)
                {
                    JoinServiceReq(rows, serviceReqs);
                    JoinSecretary(rows, param);
                    JoinPrice(rows, param);
                    JoinExt(rows, param);
                    Dictionary<long, System.Drawing.Color> emergencyColors = LoadEmergencyClassifyColors(rows, param);
                    ComputeDisplay(rows, emergencyColors);
                }
                this.listAll = rows;
                WaitingManager.Hide();
                SessionManager.ProcessTokenLost(param);
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                this.listAll = new List<SereServRowADO>();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            ApplyLocalFilter();
            CreateThreadCallPatientRefresh();
            RestartAutoReload();
        }

        #region Patient box
        /// <summary>
        /// The patient box accepts a patient code (digits), a patient name or a bed code.
        /// A number is an exact patient code (padded to 10 digits); any other text is a name or a bed.
        /// </summary>
        private PatientKeySearch ParsePatientKey(CommonParam param)
        {
            PatientKeySearch result = new PatientKeySearch();
            try
            {
                string patientKey = (txtPatientKey.Text ?? "").Trim();
                if (String.IsNullOrEmpty(patientKey)) return result;

                long number;
                if (patientKey.Length <= PATIENT_CODE_LENGTH && long.TryParse(patientKey, out number))
                {
                    result.Code = number.ToString().PadLeft(PATIENT_CODE_LENGTH, '0');
                    txtPatientKey.Text = result.Code;
                    return result;
                }
                result.Text = patientKey;
                result.BedServiceReqIds = GetServiceReqIdsByBed(patientKey, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Requests of the room whose patient lies in a bed matching the text, in the time of the filter.
        /// </summary>
        private HashSet<long> GetServiceReqIdsByBed(string bedKey, CommonParam param)
        {
            HashSet<long> result = new HashSet<long>();
            try
            {
                HisServiceReqLViewFilter filter = new HisServiceReqLViewFilter();
                filter.EXECUTE_ROOM_ID = GetRoomId();
                filter.BED_CODE__BED_NAME = bedKey;
                SetServiceReqTimeFilter(filter);
                List<L_HIS_SERVICE_REQ> data = new BackendAdapter(param).Get<List<L_HIS_SERVICE_REQ>>(
                    ExecuteRoomV2UriStore.HIS_SERVICE_REQ_GET_LVIEW, ApiConsumers.MosConsumer, filter, param);
                if (data != null)
                {
                    foreach (L_HIS_SERVICE_REQ item in data)
                    {
                        result.Add(item.ID);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
        #endregion

        #region Service requests (scope of the list)
        /// <summary>
        /// Requests of the room with the conditions of the screen "Xu ly yeu cau": not a prescription or blood request,
        /// not "no execute", health examination approved, surgery approved when the configuration requires it,
        /// and the request filters of this screen. Searching an exact patient code ignores the time, like the old screen.
        /// </summary>
        private Dictionary<long, L_HIS_SERVICE_REQ> LoadServiceReqs(PatientKeySearch key, CommonParam param)
        {
            Dictionary<long, L_HIS_SERVICE_REQ> result = new Dictionary<long, L_HIS_SERVICE_REQ>();
            try
            {
                HisServiceReqLViewFilter filter = BuildServiceReqFilter();
                if (!String.IsNullOrEmpty(key.Code))
                {
                    filter.TDL_PATIENT_CODE = key.Code;
                }
                else
                {
                    SetServiceReqTimeFilter(filter);
                }
                Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => filter), filter));
                List<L_HIS_SERVICE_REQ> data = new BackendAdapter(param).Get<List<L_HIS_SERVICE_REQ>>(
                    ExecuteRoomV2UriStore.HIS_SERVICE_REQ_GET_LVIEW, ApiConsumers.MosConsumer, filter, param);
                if (data != null)
                {
                    foreach (L_HIS_SERVICE_REQ item in data)
                    {
                        result[item.ID] = item;
                        serviceReqCache[item.ID] = item;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Conditions copied from UCExecuteRoom___Load.cs (FillDataToGridServiceReq), without the time and the patient.
        /// </summary>
        private HisServiceReqLViewFilter BuildServiceReqFilter()
        {
            HisServiceReqLViewFilter filter = new HisServiceReqLViewFilter();
            filter.EXECUTE_ROOM_ID = GetRoomId();
            filter.NOT_IN_SERVICE_REQ_TYPE_IDs = new List<long> {
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONK,
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONM,
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT,
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT,
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__G };
            filter.HAS_EXECUTE = true;
            filter.IS_NOT_KSK_REQURIED_APROVAL__OR__IS_KSK_APPROVE = true;

            if (HisConfigCFG.MustBeApprovedBeforeProcessSurgery)
            {
                filter.IS_NOT_SURGERY__OR__IS__APPROVED__OR__IS_EMERGENCY = true;
            }
            V_HIS_EXECUTE_ROOM executeRoom = GetWorkingExecuteRoom();
            if (executeRoom != null && executeRoom.MUST_BE_APPROVED_SURGERY == 1)
            {
                filter.IS__APPROVED_SURGERY__OR__IS_EMERGENCY = true;
            }

            long? treatmentType = GetComboValue(cboTreatmentType);
            if (treatmentType.HasValue)
            {
                switch ((TreatmentTypeFilter)treatmentType.Value)
                {
                    case TreatmentTypeFilter.Exam:
                        filter.TDL_TREATMENT_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM;
                        break;
                    case TreatmentTypeFilter.InPatient:
                        filter.TDL_TREATMENT_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU;
                        break;
                    case TreatmentTypeFilter.OutPatient:
                        filter.TDL_TREATMENT_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU;
                        break;
                }
            }
            long? debt = GetComboValue(cboInDebt);
            if (debt.HasValue)
            {
                filter.IS_NOT_IN_DEBT = ((DebtFilter)debt.Value == DebtFilter.NotInDebt);
            }
            long? subclinicalPres = GetComboValue(cboSubclinicalPres);
            if (subclinicalPres.HasValue)
            {
                filter.IS_ENOUGH_SUBCLINICAL_PRES = ((SubclinicalPresFilter)subclinicalPres.Value == SubclinicalPresFilter.Enough);
            }
            long? kskContractId = GetComboValue(cboKskContract);
            if (kskContractId.HasValue)
            {
                filter.TDL_KSK_CONTRACT_ID = kskContractId.Value;
            }
            if (lciChkIsResult.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always && chkIsResult.Checked)
            {
                filter.IS_RESULTED = true;
            }
            return filter;
        }

        /// <summary>
        /// Time of the requests: instruction date (or use date of a reserved request when
        /// MOS.HIS_SERVICE_REQ.IS_MOVING_TO_EXECUTE_ROOM_BY_USE_TIME is on), as in the old screen.
        /// </summary>
        private void SetServiceReqTimeFilter(HisServiceReqLViewFilter filter)
        {
            DateTime from = dtTimeFrom.DateTime == DateTime.MinValue ? DateTime.Now : dtTimeFrom.DateTime;
            bool byUseTime = HisConfigCFG.IsMovingToExecuteRoomByUseTime;
            TimeType timeType = GetTimeType();
            if (timeType == TimeType.Month)
            {
                long month = Convert.ToInt64(from.ToString("yyyyMM") + "00000000");
                if (byUseTime) filter.USE_TIME_OR_INTRUCTION_MONTH__EQUAL = month;
                else filter.VIR_INTRUCTION_MONTH__EQUAL = month;
            }
            else if (timeType == TimeType.Range)
            {
                DateTime to = dtTimeTo.DateTime == DateTime.MinValue ? from : dtTimeTo.DateTime;
                long timeFrom = Convert.ToInt64(from.ToString("yyyyMMdd") + "000000");
                long timeTo = Convert.ToInt64(to.ToString("yyyyMMdd") + "235959");
                if (byUseTime)
                {
                    filter.USE_TIME_OR_INTRUCTION_TIME_FROM = timeFrom;
                    filter.USE_TIME_OR_INTRUCTION_TIME_TO = timeTo;
                }
                else
                {
                    filter.INTRUCTION_TIME_FROM = timeFrom;
                    filter.INTRUCTION_TIME_TO = timeTo;
                }
            }
            else
            {
                long date = Convert.ToInt64(from.ToString("yyyyMMdd") + "000000");
                if (byUseTime) filter.USE_TIME_OR_INTRUCTION_DATE__EQUAL = date;
                else filter.INTRUCTION_DATE__EQUAL = date;
            }
        }
        #endregion

        #region Services (rows)
        /// <summary>
        /// Filters sent to api/HisSereServ/GetViewGpbl, without the patient box and the keyword.
        /// TDL_EXECUTE_ROOM_ID is always set: the screen only shows the services of the working room.
        /// </summary>
        private HisSereServViewGpblFilter BuildFilter(bool includeTime)
        {
            HisSereServViewGpblFilter filter = new HisSereServViewGpblFilter();
            filter.TDL_EXECUTE_ROOM_ID = GetRoomId();
            filter.HAS_EXECUTE = true;

            if (includeTime)
            {
                DateTime from = dtTimeFrom.DateTime == DateTime.MinValue ? DateTime.Now : dtTimeFrom.DateTime;
                TimeType timeType = GetTimeType();
                if (timeType == TimeType.Month)
                {
                    filter.INTRUCTION_MONTH__EQUAL = Convert.ToInt64(from.ToString("yyyyMM"));
                }
                else if (timeType == TimeType.Range)
                {
                    DateTime to = dtTimeTo.DateTime == DateTime.MinValue ? from : dtTimeTo.DateTime;
                    filter.INTRUCTION_TIME_FROM = Convert.ToInt64(from.ToString("yyyyMMdd") + "000000");
                    filter.INTRUCTION_TIME_TO = Convert.ToInt64(to.ToString("yyyyMMdd") + "235959");
                }
                else
                {
                    filter.INTRUCTION_DATE__EQUAL = Convert.ToInt64(from.ToString("yyyyMMdd"));
                }
            }

            long? departmentId = GetComboValue(cboDepartment);
            if (departmentId.HasValue) filter.TDL_REQUEST_DEPARTMENT_ID = departmentId.Value;
            long? requestRoomId = GetComboValue(cboRoom);
            if (requestRoomId.HasValue) filter.TDL_REQUEST_ROOM_ID = requestRoomId.Value;
            long? patientTypeId = GetComboValue(cboPatientType);
            if (patientTypeId.HasValue) filter.PATIENT_TYPE_ID = patientTypeId.Value;
            long? serviceTypeId = GetComboValue(cboServiceType);
            if (serviceTypeId.HasValue) filter.TDL_SERVICE_TYPE_ID = serviceTypeId.Value;

            filter.ORDER_FIELD = "TDL_INTRUCTION_TIME";
            filter.ORDER_DIRECTION = "DESC";
            return filter;
        }

        private List<V_HIS_SERE_SERV_GPBL> GetViews(HisSereServViewGpblFilter filter, CommonParam param)
        {
            Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => filter), filter));
            List<V_HIS_SERE_SERV_GPBL> data = new BackendAdapter(param).Get<List<V_HIS_SERE_SERV_GPBL>>(
                ExecuteRoomV2UriStore.HIS_SERE_SERV_GET_VIEW_GPBL, ApiConsumers.MosConsumer, filter, param);
            return data ?? new List<V_HIS_SERE_SERV_GPBL>();
        }

        /// <summary>
        /// Load the view rows. An exact patient code is searched without time (like the old screen);
        /// a text is searched as a name (KEY_WORD) and as a bed (requests found by BED_CODE__BED_NAME).
        /// </summary>
        private List<V_HIS_SERE_SERV_GPBL> LoadViews(PatientKeySearch key, CommonParam param)
        {
            string keyword = (txtSearchKey.Text ?? "").Trim();
            HisSereServViewGpblFilter filter = BuildFilter(String.IsNullOrEmpty(key.Code));
            if (!String.IsNullOrEmpty(keyword)) filter.KEY_WORD = keyword;

            if (!String.IsNullOrEmpty(key.Code))
            {
                filter.TDL_PATIENT_CODE__EXACT = key.Code;
                return GetViews(filter, param);
            }
            if (String.IsNullOrEmpty(key.Text))
            {
                return GetViews(filter, param);
            }

            // name: KEY_WORD on the server; when the keyword box is also used, the name is filtered on the client
            List<V_HIS_SERE_SERV_GPBL> byName;
            if (String.IsNullOrEmpty(keyword))
            {
                filter.KEY_WORD = key.Text;
                byName = GetViews(filter, param);
                filter.KEY_WORD = null;
            }
            else
            {
                string lower = key.Text.ToLower();
                byName = GetViews(filter, param).Where(o => (o.TDL_PATIENT_NAME ?? "").ToLower().Contains(lower)).ToList();
            }

            if (key.BedServiceReqIds.Count == 0)
            {
                return byName;
            }
            List<V_HIS_SERE_SERV_GPBL> all = GetViews(filter, param);
            HashSet<long> nameIds = new HashSet<long>(byName.Select(o => o.ID));
            List<V_HIS_SERE_SERV_GPBL> result = new List<V_HIS_SERE_SERV_GPBL>(byName);
            result.AddRange(all.Where(o => o.SERVICE_REQ_ID.HasValue && key.BedServiceReqIds.Contains(o.SERVICE_REQ_ID.Value) && !nameIds.Contains(o.ID)));
            return result.OrderByDescending(o => o.TDL_INTRUCTION_TIME).ToList();
        }

        /// <summary>
        /// Requests of the list that have no row yet:
        /// - a reserved request listed on its use date (its services are outside the instruction time of the view):
        ///   its services are loaded by ID;
        /// - a request without executable service (for example an examination request without service):
        ///   one row stands for the request, like a row of the old screen.
        /// The patient box, the keyword and the request filters are applied on the request fields.
        /// </summary>
        private List<SereServRowADO> LoadRowsOfUncoveredServiceReqs(Dictionary<long, L_HIS_SERVICE_REQ> serviceReqs, List<SereServRowADO> rows, PatientKeySearch key, CommonParam param)
        {
            List<SereServRowADO> result = new List<SereServRowADO>();
            try
            {
                long? serviceTypeId = GetComboValue(cboServiceType);
                bool isByUseTime = HisConfigCFG.IsMovingToExecuteRoomByUseTime && String.IsNullOrEmpty(key.Code);
                // without reserved requests, a request with services and no row is out of the service filters
                if (serviceTypeId.HasValue && !isByUseTime) return result;

                HashSet<long> covered = new HashSet<long>(rows.Where(o => o.SERVICE_REQ_ID.HasValue).Select(o => o.SERVICE_REQ_ID.Value));
                List<L_HIS_SERVICE_REQ> candidates = serviceReqs.Values.Where(o => !covered.Contains(o.ID) && IsMatchRequestFilters(o, key)).ToList();
                if (candidates.Count == 0) return result;

                Dictionary<long, List<long>> sereServIdsByReq = GetExecutableSereServIds(candidates.Select(o => o.ID), param);

                if (isByUseTime)
                {
                    List<long> sereServIds = sereServIdsByReq.Values.SelectMany(o => o).ToList();
                    HisSereServViewGpblFilter filter = BuildFilter(false);
                    foreach (List<long> ids in SplitIds(sereServIds))
                    {
                        filter.IDs = ids;
                        result.AddRange(GetViews(filter, param).Select(o => new SereServRowADO(o)));
                    }
                }

                if (!serviceTypeId.HasValue)
                {
                    Dictionary<long, string> departmentNames = BackendDataWorker.Get<HIS_DEPARTMENT>().GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First().DEPARTMENT_NAME);
                    Dictionary<long, string> roomNames = BackendDataWorker.Get<V_HIS_ROOM>().GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First().ROOM_NAME);
                    Dictionary<long, string> patientTypeNames = BackendDataWorker.Get<HIS_PATIENT_TYPE>().GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First().PATIENT_TYPE_NAME);
                    foreach (L_HIS_SERVICE_REQ req in candidates)
                    {
                        if (sereServIdsByReq.ContainsKey(req.ID)) continue;
                        string departmentName, roomName, patientTypeName = null;
                        departmentNames.TryGetValue(req.REQUEST_DEPARTMENT_ID, out departmentName);
                        roomNames.TryGetValue(req.REQUEST_ROOM_ID, out roomName);
                        if (req.TDL_PATIENT_TYPE_ID.HasValue) patientTypeNames.TryGetValue(req.TDL_PATIENT_TYPE_ID.Value, out patientTypeName);
                        result.Add(new SereServRowADO(req, departmentName, roomName, patientTypeName));
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Patient box, keyword, requesting department / room and patient type checked on the request fields.
        /// </summary>
        private bool IsMatchRequestFilters(L_HIS_SERVICE_REQ req, PatientKeySearch key)
        {
            if (!String.IsNullOrEmpty(key.Code) && req.TDL_PATIENT_CODE != key.Code) return false;
            if (!String.IsNullOrEmpty(key.Text)
                && !(req.TDL_PATIENT_NAME ?? "").ToLower().Contains(key.Text.ToLower())
                && !key.BedServiceReqIds.Contains(req.ID)) return false;

            string keyword = (txtSearchKey.Text ?? "").Trim().ToLower();
            if (!String.IsNullOrEmpty(keyword)
                && !(req.SERVICE_REQ_CODE ?? "").ToLower().Contains(keyword)
                && !(req.TDL_TREATMENT_CODE ?? "").ToLower().Contains(keyword)
                && !(req.TDL_PATIENT_CODE ?? "").ToLower().Contains(keyword)
                && !(req.TDL_PATIENT_NAME ?? "").ToLower().Contains(keyword)) return false;

            long? departmentId = GetComboValue(cboDepartment);
            if (departmentId.HasValue && req.REQUEST_DEPARTMENT_ID != departmentId.Value) return false;
            long? requestRoomId = GetComboValue(cboRoom);
            if (requestRoomId.HasValue && req.REQUEST_ROOM_ID != requestRoomId.Value) return false;
            long? patientTypeId = GetComboValue(cboPatientType);
            if (patientTypeId.HasValue && req.TDL_PATIENT_TYPE_ID != patientTypeId.Value) return false;
            return true;
        }

        /// <summary>
        /// api/HisSereServ/Get by SERVICE_REQ_IDs: executable services (not deleted, not "no execute") of each request.
        /// </summary>
        private Dictionary<long, List<long>> GetExecutableSereServIds(IEnumerable<long> serviceReqIds, CommonParam param)
        {
            Dictionary<long, List<long>> result = new Dictionary<long, List<long>>();
            foreach (List<long> ids in SplitIds(serviceReqIds))
            {
                HisSereServFilter filter = new HisSereServFilter();
                filter.SERVICE_REQ_IDs = ids;
                filter.HAS_EXECUTE = true;
                List<HIS_SERE_SERV> data = new BackendAdapter(param).Get<List<HIS_SERE_SERV>>(
                    ExecuteRoomV2UriStore.HIS_SERE_SERV_GET, ApiConsumers.MosConsumer, filter, param);
                if (data == null) continue;
                foreach (HIS_SERE_SERV item in data)
                {
                    if (!item.SERVICE_REQ_ID.HasValue || item.IS_DELETE == IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE) continue;
                    if (item.IS_NO_EXECUTE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE) continue;
                    List<long> list;
                    if (!result.TryGetValue(item.SERVICE_REQ_ID.Value, out list))
                    {
                        list = new List<long>();
                        result[item.SERVICE_REQ_ID.Value] = list;
                    }
                    list.Add(item.ID);
                }
            }
            return result;
        }
        #endregion

        #region Join
        /// <summary>
        /// Split a list of IDs into batches of MAX_ID_PER_REQUEST.
        /// </summary>
        private List<List<long>> SplitIds(IEnumerable<long> ids)
        {
            List<List<long>> result = new List<List<long>>();
            List<long> distinct = ids.Distinct().ToList();
            for (int i = 0; i < distinct.Count; i += MAX_ID_PER_REQUEST)
            {
                result.Add(distinct.Skip(i).Take(MAX_ID_PER_REQUEST).ToList());
            }
            return result;
        }

        /// <summary>
        /// Request of every row (already loaded by LoadServiceReqs): order number, call count, current status, sort fields.
        /// </summary>
        private void JoinServiceReq(List<SereServRowADO> rows, Dictionary<long, L_HIS_SERVICE_REQ> serviceReqs)
        {
            foreach (SereServRowADO row in rows)
            {
                L_HIS_SERVICE_REQ sr;
                if (!row.SERVICE_REQ_ID.HasValue || !serviceReqs.TryGetValue(row.SERVICE_REQ_ID.Value, out sr)) continue;
                row.ServiceReq = sr;
                row.NUM_ORDER = sr.NUM_ORDER;
                row.CALL_COUNT = sr.CALL_COUNT;
                row.REQ_STT_ID = sr.SERVICE_REQ_STT_ID;
                row.PRIORITY = sr.PRIORITY;
                row.ORDER_TIME = sr.ORDER_TIME;
                row.INTRUCTION_DATE = sr.INTRUCTION_DATE;
                // GetViewGpbl does not always fill the treatment of the row; the request has it
                if (!row.TDL_TREATMENT_ID.HasValue) row.TDL_TREATMENT_ID = sr.TREATMENT_ID;
                if (String.IsNullOrEmpty(row.TDL_TREATMENT_CODE)) row.TDL_TREATMENT_CODE = sr.TDL_TREATMENT_CODE;
            }
        }

        /// <summary>
        /// api/HisServiceReq/Get: secretary of the request (the L view does not have these two fields).
        /// </summary>
        private void JoinSecretary(List<SereServRowADO> rows, CommonParam param)
        {
            Dictionary<long, HIS_SERVICE_REQ> dic = new Dictionary<long, HIS_SERVICE_REQ>();
            foreach (List<long> ids in SplitIds(rows.Where(o => o.SERVICE_REQ_ID.HasValue).Select(o => o.SERVICE_REQ_ID.Value)))
            {
                HisServiceReqFilter filter = new HisServiceReqFilter();
                filter.IDs = ids;
                List<HIS_SERVICE_REQ> data = new BackendAdapter(param).Get<List<HIS_SERVICE_REQ>>(
                    ExecuteRoomV2UriStore.HIS_SERVICE_REQ_GET, ApiConsumers.MosConsumer, filter, param);
                if (data == null) continue;
                foreach (HIS_SERVICE_REQ item in data)
                {
                    dic[item.ID] = item;
                }
            }
            foreach (SereServRowADO row in rows)
            {
                HIS_SERVICE_REQ sr;
                if (!row.SERVICE_REQ_ID.HasValue || !dic.TryGetValue(row.SERVICE_REQ_ID.Value, out sr)) continue;
                row.SECRETARY_LOGINNAME = sr.SECRETARY_LOGINNAME;
                row.SECRETARY_USERNAME = sr.SECRETARY_USERNAME;
            }
        }

        /// <summary>
        /// api/HisSereServ/Get: price of the service.
        /// </summary>
        private void JoinPrice(List<SereServRowADO> rows, CommonParam param)
        {
            Dictionary<long, decimal?> dic = new Dictionary<long, decimal?>();
            foreach (List<long> ids in SplitIds(rows.Where(o => !o.IsServiceReqOnly).Select(o => o.ID)))
            {
                HisSereServFilter filter = new HisSereServFilter();
                filter.IDs = ids;
                List<HIS_SERE_SERV> data = new BackendAdapter(param).Get<List<HIS_SERE_SERV>>(
                    ExecuteRoomV2UriStore.HIS_SERE_SERV_GET, ApiConsumers.MosConsumer, filter, param);
                if (data == null) continue;
                foreach (HIS_SERE_SERV item in data)
                {
                    dic[item.ID] = item.VIR_PRICE;
                }
            }
            foreach (SereServRowADO row in rows)
            {
                decimal? price;
                if (!row.IsServiceReqOnly && dic.TryGetValue(row.ID, out price)) row.VIR_PRICE = price;
            }
        }

        /// <summary>
        /// api/HisSereServExt/Get: requester note, machines and the "processed" mark of the service.
        /// </summary>
        private void JoinExt(List<SereServRowADO> rows, CommonParam param)
        {
            Dictionary<long, HIS_SERE_SERV_EXT> dic = new Dictionary<long, HIS_SERE_SERV_EXT>();
            foreach (List<long> ids in SplitIds(rows.Where(o => !o.IsServiceReqOnly).Select(o => o.ID)))
            {
                HisSereServExtFilter filter = new HisSereServExtFilter();
                filter.SERE_SERV_IDs = ids;
                List<HIS_SERE_SERV_EXT> data = new BackendAdapter(param).Get<List<HIS_SERE_SERV_EXT>>(
                    ExecuteRoomV2UriStore.HIS_SERE_SERV_EXT_GET, ApiConsumers.MosConsumer, filter, param);
                if (data == null) continue;
                foreach (HIS_SERE_SERV_EXT item in data)
                {
                    dic[item.SERE_SERV_ID] = item;
                }
            }
            Dictionary<long, string> machineNames = BackendDataWorker.Get<HIS_MACHINE>().GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First().MACHINE_NAME);
            foreach (SereServRowADO row in rows)
            {
                HIS_SERE_SERV_EXT ext;
                if (row.IsServiceReqOnly || !dic.TryGetValue(row.ID, out ext)) continue;
                row.INSTRUCTION_NOTE = ext.INSTRUCTION_NOTE;
                row.IsProcessed = !String.IsNullOrWhiteSpace(ext.NOTE) || !String.IsNullOrWhiteSpace(ext.CONCLUDE) || ext.BEGIN_TIME != null;
                row.MachineIds = ParseMachineIds(ext);
                List<string> names = new List<string>();
                foreach (long machineId in row.MachineIds)
                {
                    string name;
                    if (machineNames.TryGetValue(machineId, out name)) names.Add(name);
                }
                row.MACHINE_NAME = String.Join(", ", names);
            }
        }

        /// <summary>
        /// Machines of a service: MACHINE_IDS (comma separated) when it has a value, else MACHINE_ID.
        /// </summary>
        private List<long> ParseMachineIds(HIS_SERE_SERV_EXT ext)
        {
            List<long> result = new List<long>();
            if (!String.IsNullOrWhiteSpace(ext.MACHINE_IDS))
            {
                foreach (string part in ext.MACHINE_IDS.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    long id;
                    if (long.TryParse(part.Trim(), out id) && !result.Contains(id)) result.Add(id);
                }
            }
            if (result.Count == 0 && ext.MACHINE_ID.HasValue)
            {
                result.Add(ext.MACHINE_ID.Value);
            }
            return result;
        }

        /// <summary>
        /// MOS.HIS_TREATMENT.EMERGENCY_CLASSIFY = 1: text colour of the treatments classified at the first emergency level only
        /// (EMERGENCY_CLASSIFY_ID_1 set, EMERGENCY_CLASSIFY_ID_2 empty), from HIS_PATIENT_CLASSIFY.DISPLAY_COLOR.
        /// Copied from UCExecuteRoom.cs (LoadEmergencyClassifyColorDict).
        /// </summary>
        private Dictionary<long, System.Drawing.Color> LoadEmergencyClassifyColors(List<SereServRowADO> rows, CommonParam param)
        {
            Dictionary<long, System.Drawing.Color> result = new Dictionary<long, System.Drawing.Color>();
            try
            {
                if (!HisConfigCFG.IsEmergencyClassifyEnabled) return result;
                Dictionary<long, HIS_PATIENT_CLASSIFY> classifies = BackendDataWorker.Get<HIS_PATIENT_CLASSIFY>().GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First());
                foreach (List<long> ids in SplitIds(rows.Where(o => o.TDL_TREATMENT_ID.HasValue).Select(o => o.TDL_TREATMENT_ID.Value)))
                {
                    HisTreatmentFilter filter = new HisTreatmentFilter();
                    filter.IDs = ids;
                    List<HIS_TREATMENT> data = new BackendAdapter(param).Get<List<HIS_TREATMENT>>(
                        ExecuteRoomV2UriStore.HIS_TREATMENT_GET, ApiConsumers.MosConsumer, filter, param);
                    if (data == null) continue;
                    foreach (HIS_TREATMENT treatment in data)
                    {
                        if (!treatment.EMERGENCY_CLASSIFY_ID_1.HasValue || treatment.EMERGENCY_CLASSIFY_ID_2.HasValue) continue;
                        HIS_PATIENT_CLASSIFY classify;
                        if (!classifies.TryGetValue(treatment.EMERGENCY_CLASSIFY_ID_1.Value, out classify) || classify == null) continue;
                        System.Drawing.Color? color = ParseColor(classify.DISPLAY_COLOR);
                        if (color.HasValue) result[treatment.ID] = color.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// "r,g,b" to a colour, each value clamped to 0-255. Null when the text is empty or not valid.
        /// </summary>
        private System.Drawing.Color? ParseColor(string rgb)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(rgb)) return null;
                string[] parts = rgb.Split(',');
                int[] values = new int[3];
                for (int i = 0; i < 3; i++)
                {
                    int value = 0;
                    if (i < parts.Length) int.TryParse(parts[i].Trim(), out value);
                    values[i] = Math.Max(0, Math.Min(255, value));
                }
                return System.Drawing.Color.FromArgb(values[0], values[1], values[2]);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return null;
            }
        }
        #endregion

        #region Display
        /// <summary>
        /// True when the result of each service is entered on its own: the request opens the result screen
        /// (ServiceExecute: diagnostic imaging, functional exploration, ultrasound, endoscopy, pathology...)
        /// or the surgery screen (SurgServiceReqExecute). Both write HIS_SERE_SERV_EXT per service.
        /// Examination, test and the other modules work on the whole request.
        /// </summary>
        private bool IsResultBySereServ(L_HIS_SERVICE_REQ serviceReq, Dictionary<long, string> moduleLinks)
        {
            if (serviceReq == null || !serviceReq.EXE_SERVICE_MODULE_ID.HasValue) return false;
            string link;
            if (!moduleLinks.TryGetValue(serviceReq.EXE_SERVICE_MODULE_ID.Value, out link)) return false;
            return link == ModuleLinkString.ServiceExecute || link == ModuleLinkString.SurgServiceReqExecute;
        }

        /// <summary>
        /// Status of a row:
        /// Wait when its request is not processed; Done when its request is finished;
        /// while the request is being processed, a service whose result is entered on its own is Done
        /// once it has the "processed" mark, every other row is Doing.
        /// </summary>
        private RowStatus GetRowStatus(SereServRowADO row, bool isResultBySereServ)
        {
            if (row.REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT) return RowStatus.Done;
            if (row.REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL)
            {
                return (isResultBySereServ && !row.IsServiceReqOnly && row.IsProcessed) ? RowStatus.Done : RowStatus.Doing;
            }
            return RowStatus.Wait;
        }

        /// <summary>
        /// Pre-compute the display texts and colours of the rows before binding.
        /// </summary>
        private void ComputeDisplay(List<SereServRowADO> rows, Dictionary<long, System.Drawing.Color> emergencyColors)
        {
            string wait = GetLang("Status.Wait");
            string doing = GetLang("Status.Doing");
            string done = GetLang("Status.Done");
            string waitChild = FormatLang("Status.WaitChild", doing);
            string haveResultChild = FormatLang("Status.HaveResultChild", doing);
            if (String.IsNullOrEmpty(waitChild)) waitChild = doing;
            if (String.IsNullOrEmpty(haveResultChild)) haveResultChild = doing;
            Dictionary<long, string> moduleLinks = BackendDataWorker.Get<HIS_EXE_SERVICE_MODULE>().GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First().MODULE_LINK);
            Dictionary<long, HIS_PATIENT_CLASSIFY> classifies = BackendDataWorker.Get<HIS_PATIENT_CLASSIFY>().GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First());
            long patientTypeIdKsk = HisConfigCFG.PatientTypeId__KSK;
            long patientTypeIdBhyt = HisConfigCFG.PatientTypeId__BHYT;
            Dictionary<long, string> unitNames = BackendDataWorker.Get<V_HIS_SERVICE>().GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First().SERVICE_UNIT_NAME);
            foreach (SereServRowADO row in rows)
            {
                string unitName;
                row.SERVICE_UNIT_NAME = (!row.IsServiceReqOnly && unitNames.TryGetValue(row.SERVICE_ID, out unitName)) ? unitName : null;
                row.PATIENT_TAG = (int)(patientTypeIdBhyt > 0 && row.PATIENT_TYPE_ID == patientTypeIdBhyt ? PatientTag.Bhyt
                    : (patientTypeIdKsk > 0 && row.PATIENT_TYPE_ID == patientTypeIdKsk ? PatientTag.Ksk : PatientTag.Other));
                L_HIS_SERVICE_REQ sr = row.ServiceReq;
                row.IS_EMERGENCY_ROW = sr != null && sr.IS_EMERGENCY == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                row.IS_INPATIENT_ROW = sr != null && sr.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU;
                RowStatus status = GetRowStatus(row, IsResultBySereServ(sr, moduleLinks));
                row.ROW_STATUS = (int)status;
                row.ROW_STATUS_NAME = status == RowStatus.Done ? done : (status == RowStatus.Doing ? doing : wait);
                row.ROW_STATUS_ICON = (int)(status == RowStatus.Done ? StatusIcon.Done : (status == RowStatus.Doing ? StatusIcon.Doing : StatusIcon.Wait));
                // examination waiting for its paraclinical requests (old screen: icon column BUSY_COUNT_DISPLAY)
                if (sr != null && status == RowStatus.Doing)
                {
                    if (sr.IS_WAIT_CHILD == 1)
                    {
                        row.ROW_STATUS_NAME = waitChild;
                        row.ROW_STATUS_ICON = (int)StatusIcon.WaitChild;
                    }
                    else if (sr.HAS_CHILD == 1)
                    {
                        row.ROW_STATUS_NAME = haveResultChild;
                        row.ROW_STATUS_ICON = (int)StatusIcon.HaveResultChild;
                    }
                }
                row.NUM_ORDER_DISPLAY = row.NUM_ORDER.HasValue ? row.NUM_ORDER.Value.ToString() : "";
                // a request finished as a whole (examination, test...) ends its services at its finish time
                if (!row.END_TIME.HasValue && status == RowStatus.Done && sr != null && sr.FINISH_TIME.HasValue)
                {
                    row.END_TIME_DISPLAY = SereServRowADO.FormatTime(sr.FINISH_TIME);
                }
                ComputeRowColor(row, sr, emergencyColors, classifies, patientTypeIdKsk);
            }
        }

        /// <summary>
        /// Text colour and weight of a row, in the order of the old screen (UCExecuteRoom.cs, gridViewServiceReq_RowStyle):
        /// emergency classification, patient classification colour, health insurance card (blue), KSK patient type (green).
        /// A priority request is bold.
        /// </summary>
        private void ComputeRowColor(SereServRowADO row, L_HIS_SERVICE_REQ sr, Dictionary<long, System.Drawing.Color> emergencyColors, Dictionary<long, HIS_PATIENT_CLASSIFY> classifies, long patientTypeIdKsk)
        {
            row.IS_PRIORITY_ROW = sr != null && sr.PRIORITY == 1;
            row.ROW_FORE_COLOR = null;
            System.Drawing.Color emergency;
            HIS_PATIENT_CLASSIFY classify;
            if (row.TDL_TREATMENT_ID.HasValue && emergencyColors.TryGetValue(row.TDL_TREATMENT_ID.Value, out emergency))
            {
                row.ROW_FORE_COLOR = emergency;
            }
            else if (sr != null && sr.TDL_PATIENT_CLASSIFY_ID.HasValue && classifies.TryGetValue(sr.TDL_PATIENT_CLASSIFY_ID.Value, out classify)
                && classify != null && !String.IsNullOrWhiteSpace(classify.DISPLAY_COLOR))
            {
                row.ROW_FORE_COLOR = ParseColor(classify.DISPLAY_COLOR);
            }
            else if (sr != null && !String.IsNullOrEmpty(sr.TDL_HEIN_CARD_NUMBER))
            {
                row.ROW_FORE_COLOR = System.Drawing.Color.Blue;
            }
            else if (sr != null && patientTypeIdKsk > 0 && sr.TDL_PATIENT_TYPE_ID == patientTypeIdKsk)
            {
                row.ROW_FORE_COLOR = System.Drawing.Color.Green;
            }
        }
        #endregion
    }
}
