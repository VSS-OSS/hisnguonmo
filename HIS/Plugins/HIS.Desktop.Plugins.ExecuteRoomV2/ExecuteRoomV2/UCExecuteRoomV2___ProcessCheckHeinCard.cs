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
using HIS.Desktop.ADO;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.Common;
using HIS.Desktop.LocalStorage.LocalData;
using HIS.Desktop.Plugins.Library.CheckHeinGOV;
using HIS.Desktop.Utility;
using Inventec.Common.Adapter;
using Inventec.Common.QrCodeBHYT;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// HIS.Desktop.Plugins.ExamServiceReqExecute.IsCheckHeinCard = 1: before an examination request created on a previous day
    /// and not started yet is processed, the health insurance card is checked on the insurance portal; when the portal
    /// reports a problem the message is shown, the patient type screen opens and the request is not processed.
    /// Copied from UCExecuteRoom___Load.cs (LoadModuleExecuteService_ActionAsync).
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        /// <summary>Result codes of the portal that do not block the processing.</summary>
        private static readonly HashSet<string> HEIN_CARD_RESULT_CODES_OK = new HashSet<string> { "000", "003", "004" };

        private async Task<bool> CheckHeinCardBeforeStart(L_HIS_SERVICE_REQ serviceReqInput)
        {
            try
            {
                if (!HisConfigCFG.IsCheckHeinCard
                    || String.IsNullOrEmpty(serviceReqInput.TDL_HEIN_CARD_NUMBER)
                    || serviceReqInput.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH
                    || serviceReqInput.START_TIME != null
                    || !(serviceReqInput.CREATE_TIME < Int64.Parse(DateTime.Now.ToString("yyyyMMdd") + "000000")))
                {
                    return true;
                }

                if (!HasBhytService(serviceReqInput.ID)) return true;

                HIS.Desktop.Plugins.Library.RegisterConfig.AppConfigs.LoadConfig();
                HIS.Desktop.Plugins.Library.RegisterConfig.BHXHLoginCFG.LoadConfig();
                V_HIS_TREATMENT_4 treatment = GetTreatment4(serviceReqInput.TREATMENT_ID);
                if (treatment == null || treatment.TDL_TREATMENT_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM) return true;

                HeinCardData heinCardData = new HeinCardData();
                heinCardData.PatientName = treatment.TDL_PATIENT_NAME;
                heinCardData.Address = treatment.TDL_PATIENT_ADDRESS;
                string dob = treatment.TDL_PATIENT_DOB.ToString();
                heinCardData.Dob = treatment.TDL_PATIENT_IS_HAS_NOT_DAY_DOB == 1
                    ? dob.Substring(0, 4)
                    : ProcessDate(dob.Substring(6, 2) + dob.Substring(4, 2) + dob.Substring(0, 4));
                heinCardData.Gender = treatment.TDL_PATIENT_GENDER_NAME;
                heinCardData.HeinCardNumber = treatment.TDL_HEIN_CARD_NUMBER;
                if (treatment.TDL_HEIN_CARD_FROM_TIME.HasValue)
                {
                    string from = treatment.TDL_HEIN_CARD_FROM_TIME.Value.ToString();
                    heinCardData.FromDate = ProcessDate(from.Substring(6, 2) + from.Substring(4, 2) + from.Substring(0, 4));
                }
                heinCardData.MediOrgCode = treatment.TDL_HEIN_MEDI_ORG_CODE;

                HeinGOVManager heinGOVManager = new HeinGOVManager(null);
                ResultDataADO result = await heinGOVManager.Check(heinCardData, null, false, null, DateTime.Now, false, false);
                if (result == null || result.ResultHistoryLDO == null
                    || HEIN_CARD_RESULT_CODES_OK.Contains(result.ResultHistoryLDO.maKetQua)
                    || String.IsNullOrEmpty(result.ResultHistoryLDO.ghiChu))
                {
                    return true;
                }

                DevExpress.XtraEditors.XtraMessageBox.Show(result.ResultHistoryLDO.ghiChu, GetProcessMessageCaption());
                OpenCallPatientTypeAlter(serviceReqInput);
                return false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return true;
            }
        }

        /// <summary>The request has a service paid by health insurance.</summary>
        private bool HasBhytService(long serviceReqId)
        {
            try
            {
                HisSereServFilter filter = new HisSereServFilter();
                filter.SERVICE_REQ_ID = serviceReqId;
                List<HIS_SERE_SERV> data = new BackendAdapter(new CommonParam()).Get<List<HIS_SERE_SERV>>(
                    ExecuteRoomV2UriStore.HIS_SERE_SERV_GET, ApiConsumers.MosConsumer, filter, null);
                long bhytId = HisConfigCFG.PatientTypeId__BHYT;
                return data != null && data.Any(o => o.PATIENT_TYPE_ID == bhytId);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }

        private V_HIS_TREATMENT_4 GetTreatment4(long treatmentId)
        {
            try
            {
                HisTreatmentView4Filter filter = new HisTreatmentView4Filter();
                filter.ID = treatmentId;
                List<V_HIS_TREATMENT_4> data = new BackendAdapter(new CommonParam()).Get<List<V_HIS_TREATMENT_4>>(
                    ExecuteRoomV2UriStore.HIS_TREATMENT_GET_VIEW4, ApiConsumers.MosConsumer, filter, null);
                return data != null ? data.FirstOrDefault() : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Screen "Doi tuong benh nhan" (HIS.Desktop.Plugins.CallPatientTypeAlter) on the last patient type of the treatment.
        /// </summary>
        private void OpenCallPatientTypeAlter(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                Inventec.Desktop.Common.Modules.Module moduleData = GetPluginModule(ModuleLinkString.CallPatientTypeAlter);
                if (moduleData == null) return;

                HisPatientTypeAlterViewFilter filter = new HisPatientTypeAlterViewFilter();
                filter.TREATMENT_ID = serviceReq.TREATMENT_ID;
                List<V_HIS_PATIENT_TYPE_ALTER> alters = new BackendAdapter(new CommonParam()).Get<List<V_HIS_PATIENT_TYPE_ALTER>>(
                    ExecuteRoomV2UriStore.HIS_PATIENT_TYPE_ALTER_GET_VIEW, ApiConsumers.MosConsumer, filter, null);
                V_HIS_PATIENT_TYPE_ALTER alter = alters != null ? alters.OrderByDescending(o => o.ID).ThenByDescending(o => o.LOG_TIME).FirstOrDefault() : null;
                if (alter == null)
                {
                    Inventec.Common.Logging.LogSystem.Warn("V_HIS_PATIENT_TYPE_ALTER not found, TREATMENT_ID = " + serviceReq.TREATMENT_ID);
                    return;
                }

                PatientTypeDepartmentADO ado = new PatientTypeDepartmentADO();
                ado.patientTypeAlter = alter;
                ado.CREATE_TIME = alter.CREATE_TIME;
                ado.LOG_TIME = alter.LOG_TIME;
                ado.MODIFY_TIME = alter.MODIFY_TIME;
                ado.TREATMENT_ID = alter.TREATMENT_ID;
                ado.CREATOR = alter.CREATOR;
                ado.MODIFIER = alter.MODIFIER;
                ado.Id = alter.DEPARTMENT_TRAN_ID.ToString();

                List<object> listArgs = new List<object>();
                listArgs.Add(ado);
                listArgs.Add(this.currentModule);
                listArgs.Add(true);
                listArgs.Add((RefeshReference)ReloadAfterPatientTypeAlter);
                object extenceInstance = PluginInstance.GetPluginInstance(PluginInstance.GetModuleWithWorkingRoom(moduleData, GetRoomId(), GetRoomTypeId()), listArgs);
                if (extenceInstance == null) throw new ArgumentNullException("extenceInstance is null");
                ((Form)extenceInstance).ShowDialog();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void ReloadAfterPatientTypeAlter()
        {
            try
            {
                ClearRowDetailCache();
                FillDataToGridControl();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>"ddMMyyyy" to "dd/MM/yyyy", "MMyyyy" to "MM/yyyy", "yyyy" unchanged (UCExecuteRoom___Load.cs, ProcessDate).</summary>
        private string ProcessDate(string date)
        {
            string result = "";
            try
            {
                if (String.IsNullOrEmpty(date)) return result;
                if (date.Length == 4)
                {
                    result = date;
                }
                else if (date.Length == 6)
                {
                    result = new StringBuilder().Append(date.Substring(0, 2)).Append("/").Append(date.Substring(2, 4)).ToString();
                }
                else if (date.Length == 8)
                {
                    result = new StringBuilder().Append(date.Substring(0, 2)).Append("/").Append(date.Substring(2, 2)).Append("/").Append(date.Substring(4, 4)).ToString();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }
    }
}
