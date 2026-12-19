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
using HIS.Desktop.Controls.Session;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.LocalData;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using HIS.Desktop.Plugins.ExecuteRoomV2.Resources;
using HIS.Desktop.Utility;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Buttons of the action bar that work on the service request of the focused row:
    /// "Huy bat dau", "Danh sach y lenh", "Lich su dieu tri", "Chuyen phong", "Bang ke (F5)".
    /// Copied from HIS.Desktop.Plugins.ExecuteRoom\UCExecuteRoom.cs.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private const string HIS_EMPLOYEE_GET = "api/HisEmployee/Get";
        private const string LANG_KEY__BTN_EXECUTE = "UCExecuteRoom.btnExecute.Text";
        private const string LANG_KEY__BTN_EXECUTE_FINISHED = "UCExecuteRoom.btnExecuteHT.Text";

        #region Service request actions

        /// <summary>
        /// "Huy bat dau": the request of the focused row goes back to "not started"
        /// (every row of the same request changes).
        /// </summary>
        private void btnUnStart_Click(object sender, EventArgs e)
        {
            try
            {
                LogTheadInSessionInfo(UnStartFocusedServiceReq, "btnUnStart_Click");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void UnStartFocusedServiceReq()
        {
            try
            {
                L_HIS_SERVICE_REQ serviceReq = GetServiceReqOfFocusedRow(true);
                if (serviceReq == null) return;

                if (UnStartEvent(serviceReq))
                {
                    ReloadAfterDataChanged();
                }
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Call api/HisServiceReq/UnStart for one request and show the result. The caller reloads the list.
        /// </summary>
        private bool UnStartEvent(L_HIS_SERVICE_REQ serviceReqInput)
        {
            bool result = false;
            try
            {
                if (serviceReqInput == null) return false;

                if (!IsAllowUnStartCls(serviceReqInput))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(ResourceMessage.KhongCoQuyenHuyBatDauYLenhCls, GetProcessMessageCaption(), MessageBoxButtons.OK);
                    return false;
                }

                CommonParam param = new CommonParam();
                WaitingManager.Show();
                L_HIS_SERVICE_REQ serviceReq = new BackendAdapter(param)
                    .Post<L_HIS_SERVICE_REQ>(HIS.Desktop.ApiConsumer.HisRequestUriStore.HIS_SERVICE_REQ_UNSTART, ApiConsumers.MosConsumer, serviceReqInput.ID, param);
                if (serviceReq != null && serviceReq.ID > 0)
                {
                    result = true;
                    serviceReqInput.SERVICE_REQ_STT_ID = serviceReq.SERVICE_REQ_STT_ID;
                    btnUnStart.Enabled = false;
                }
                WaitingManager.Hide();

                MessageManager.Show(this.ParentForm, param, result);
                SessionManager.ProcessTokenLost(param);
            }
            catch (Exception ex)
            {
                result = false;
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        /// <summary>
        /// MOS.HIS_SERVICE_REQ.CLS.UNFINISH_UNSTART_PERMISSION_MODE = 2: a paraclinical request
        /// (XN, CDHA, SA, NS, TDCN, GPBL) can only be un-started by an administrator or an employee
        /// with ALLOW_UNFINISH_UNSTART_SEREREQ. On error the backend decides.
        /// </summary>
        private bool IsAllowUnStartCls(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                if (serviceReq == null || HisConfigCFG.UnfinishUnstartPermissionMode != "2")
                {
                    return true;
                }
                List<long> subclinicalTypeIds = new List<long>()
                {
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__CDHA,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__GPBL,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__NS,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__SA,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TDCN,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN
                };
                if (!subclinicalTypeIds.Contains(serviceReq.SERVICE_REQ_TYPE_ID))
                {
                    return true;
                }

                string loginName = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginName();
                HIS_EMPLOYEE cachedEmployee = GetLoginEmployee();
                if (cachedEmployee != null && (cachedEmployee.IS_ADMIN == 1 || cachedEmployee.ALLOW_UNFINISH_UNSTART_SEREREQ == 1))
                {
                    return true;
                }

                // The cached employee may be out of date (permission granted after login): ask the server before blocking
                HisEmployeeFilter employeeFilter = new HisEmployeeFilter();
                employeeFilter.LOGINNAME__EXACT = loginName;
                List<HIS_EMPLOYEE> employees = new BackendAdapter(new CommonParam()).Get<List<HIS_EMPLOYEE>>(HIS_EMPLOYEE_GET, ApiConsumers.MosConsumer, employeeFilter, null);
                HIS_EMPLOYEE serverEmployee = employees != null ? employees.FirstOrDefault() : null;
                return serverEmployee != null && (serverEmployee.IS_ADMIN == 1 || serverEmployee.ALLOW_UNFINISH_UNSTART_SEREREQ == 1);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return true;
            }
        }

        /// <summary>"Danh sach y lenh": service requests of the treatment of the focused row.</summary>
        private void btnServiceReqList_Click(object sender, EventArgs e)
        {
            try
            {
                L_HIS_SERVICE_REQ serviceReq = GetServiceReqOfFocusedRow(true);
                if (serviceReq == null) return;

                Inventec.Desktop.Common.Modules.Module moduleData = GetPluginModule(ModuleLinkString.ServiceReqList);
                if (moduleData == null) return;

                List<object> listArgs = new List<object>();
                HIS_TREATMENT treatment = new HIS_TREATMENT();
                treatment.ID = serviceReq.TREATMENT_ID;
                listArgs.Add(treatment);
                listArgs.Add(serviceReq.TREATMENT_ID);

                object extenceInstance = PluginInstance.GetPluginInstance(
                    PluginInstance.GetModuleWithWorkingRoom(moduleData, GetRoomId(), GetRoomTypeId()), listArgs);
                if (extenceInstance == null) throw new ArgumentNullException("extenceInstance is null");
                ((Form)extenceInstance).Show();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>"Lich su dieu tri": treatment history of the patient of the focused row.</summary>
        private void btnTreatmentHistory_Click(object sender, EventArgs e)
        {
            try
            {
                L_HIS_SERVICE_REQ serviceReq = GetServiceReqOfFocusedRow(true);
                if (serviceReq == null) return;

                Inventec.Desktop.Common.Modules.Module moduleData = GetPluginModule(ModuleLinkString.TreatmentHistory);
                if (moduleData == null) return;

                HisTreatmentViewFilter treatmentFilter = new HisTreatmentViewFilter();
                treatmentFilter.ID = serviceReq.TREATMENT_ID;
                List<V_HIS_TREATMENT> treatments = new BackendAdapter(new CommonParam())
                    .Get<List<V_HIS_TREATMENT>>(HIS.Desktop.ApiConsumer.HisRequestUriStore.HIS_TREATMENT_GETVIEW, ApiConsumers.MosConsumer, treatmentFilter, new CommonParam());
                V_HIS_TREATMENT treatment = treatments != null ? treatments.FirstOrDefault() : null;
                if (treatment == null) return;

                List<object> listArgs = new List<object>();
                TreatmentHistoryADO treatmentHistory = new TreatmentHistoryADO();
                treatmentHistory.patientId = treatment.PATIENT_ID;
                treatmentHistory.patient_code = treatment.TDL_PATIENT_CODE;
                listArgs.Add(treatmentHistory);

                object extenceInstance = PluginInstance.GetPluginInstance(
                    PluginInstance.GetModuleWithWorkingRoom(moduleData, GetRoomId(), GetRoomTypeId()), listArgs);
                if (extenceInstance == null) throw new ArgumentNullException("extenceInstance is null");
                ((Form)extenceInstance).Show();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// "Chuyen phong": a request being processed can be un-started first (the user is asked),
        /// then the room transfer screen opens.
        /// </summary>
        private void btnRoomTran_Click(object sender, EventArgs e)
        {
            try
            {
                L_HIS_SERVICE_REQ serviceReq = GetServiceReqOfFocusedRow(true);
                if (serviceReq == null) return;

                bool isUnStarted = false;
                if (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL)
                {
                    DialogResult myResult = MessageBox.Show(
                        ResourceMessage.BanCoMuonHuyBatDauKhong, ResourceMessage.XacNhanHuyBatDau,
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (myResult == DialogResult.Yes)
                    {
                        if (!UnStartEvent(serviceReq)) return;
                        isUnStarted = true;
                    }
                }

                Inventec.Desktop.Common.Modules.Module moduleData = GetPluginModule(ModuleLinkString.ChangeExamRoomProcess);
                if (moduleData != null)
                {
                    List<object> listArgs = new List<object>();
                    listArgs.Add(serviceReq);

                    object extenceInstance = PluginInstance.GetPluginInstance(
                        PluginInstance.GetModuleWithWorkingRoom(moduleData, GetRoomId(), GetRoomTypeId()), listArgs);
                    if (extenceInstance == null) throw new ArgumentNullException("extenceInstance is null");
                    ((Form)extenceInstance).ShowDialog();
                    ReloadAfterDataChanged();
                }
                else if (isUnStarted)
                {
                    ReloadAfterDataChanged();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// "Bang ke (F5)": bordereau of the treatment of the focused row.
        /// The working room is set on the module itself, as in the source screen.
        /// </summary>
        private void btnBordereau_Click(object sender, EventArgs e)
        {
            try
            {
                L_HIS_SERVICE_REQ serviceReq = GetServiceReqOfFocusedRow(true);
                if (serviceReq == null) return;

                Inventec.Desktop.Common.Modules.Module moduleData = GetPluginModule(ModuleLinkString.Bordereau);
                if (moduleData == null) return;

                List<object> listArgs = new List<object>();
                moduleData.RoomId = GetRoomId();
                moduleData.RoomTypeId = GetRoomTypeId();
                listArgs.Add(serviceReq.TREATMENT_ID);

                object extenceInstance = PluginInstance.GetPluginInstance(moduleData, listArgs);
                if (extenceInstance == null) throw new ArgumentNullException("extenceInstance is null");
                ((Form)extenceInstance).ShowDialog();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// "Yeu cau tam ung": shown in an emergency room only, like the old screen (UCExecuteRoom.cs, btnDepositReq_Click).
        /// </summary>
        private void InitDepositReqButton()
        {
            try
            {
                V_HIS_EXECUTE_ROOM executeRoom = GetWorkingExecuteRoom();
                bool isEmergency = executeRoom != null && executeRoom.IS_EMERGENCY == 1;
                lciBtnDepositReq.Visibility = isEmergency ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// "Chi dinh" (bottom button row) only in a room that executes diagnostic imaging, ultrasound, endoscopy or
        /// functional exploration services (V_HIS_SERVICE_ROOM of the working room).
        /// </summary>
        private void InitAddServiceButton()
        {
            try
            {
                long roomId = GetRoomId();
                HashSet<long> imagingTypes = new HashSet<long> {
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__CDHA,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__SA,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__NS,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__TDCN };
                bool isImagingRoom = BackendDataWorker.Get<V_HIS_SERVICE_ROOM>()
                    .Any(o => o.ROOM_ID == roomId && imagingTypes.Contains(o.SERVICE_TYPE_ID));
                lciBtnAddService.Visibility = isImagingRoom ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void btnDepositReq_Click(object sender, EventArgs e)
        {
            try
            {
                L_HIS_SERVICE_REQ serviceReq = GetServiceReqOfFocusedRow(true);
                if (serviceReq == null) return;

                Inventec.Desktop.Common.Modules.Module moduleData = GetPluginModule(ModuleLinkString.RequestDeposit);
                if (moduleData == null) return;

                List<object> listArgs = new List<object>();
                listArgs.Add(serviceReq.TREATMENT_ID);
                object extenceInstance = PluginInstance.GetPluginInstance(PluginInstance.GetModuleWithWorkingRoom(moduleData, GetRoomId(), GetRoomTypeId()), listArgs);
                if (extenceInstance == null) throw new ArgumentNullException("extenceInstance is null");
                ((Form)extenceInstance).ShowDialog();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Loaded plugin module by link, null (logged) when it is missing.</summary>
        private Inventec.Desktop.Common.Modules.Module GetPluginModule(string moduleLink)
        {
            try
            {
                Inventec.Desktop.Common.Modules.Module moduleData = GlobalVariables.currentModuleRaws.FirstOrDefault(o => o.ModuleLink == moduleLink);
                if (moduleData == null || !moduleData.IsPlugin || moduleData.ExtensionInfo == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("Module not found or not a plugin, moduleLink = " + moduleLink);
                    return null;
                }
                return moduleData;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        #endregion

        #region Common

        /// <summary>Enable the buttons by the focused row.</summary>
        private void InitEnableControl()
        {
            try
            {
                SereServRowADO row = GetFocusedRow();

                if (row == null)
                {
                    btnProcess.Enabled = false;
                    btnBordereau.Enabled = false;
                    btnRoomTran.Enabled = false;
                    btnTreatmentHistory.Enabled = false;
                    btnUnStart.Enabled = false;
                    btnServiceReqList.Enabled = false;
                    btnDepositReq.Enabled = false;
                    btnAddService.Enabled = false;
                }
                else
                {
                    // Only a request being processed can be un-started
                    btnUnStart.Enabled = (row.REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL);

                    btnProcess.Enabled = true;
                    btnBordereau.Enabled = true;
                    btnRoomTran.Enabled = true;
                    btnTreatmentHistory.Enabled = true;
                    btnServiceReqList.Enabled = true;
                    btnDepositReq.Enabled = true;
                    btnAddService.Enabled = true;
                }

                SetTextButtonExecute(row);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Caption of the process button: "Huy ket thuc (Ctrl X)" on a finished request, "Xu ly (Ctrl X)" otherwise.
        /// </summary>
        private void SetTextButtonExecute(SereServRowADO row)
        {
            try
            {
                bool isFinished = (row != null
                    && row.REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT);

                string caption = "";
                if (Base.ResourceLangManager.LanguageUCExecuteRoom != null)
                {
                    caption = Inventec.Common.Resource.Get.Value(
                        isFinished ? LANG_KEY__BTN_EXECUTE_FINISHED : LANG_KEY__BTN_EXECUTE,
                        Base.ResourceLangManager.LanguageUCExecuteRoom,
                        Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
                }
                if (String.IsNullOrWhiteSpace(caption))
                {
                    caption = GetLang("UCExecuteRoomV2.btnProcess.Text");
                }

                btnProcess.Text = caption;
                FitProcessButton();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private bool processButtonFitted = false;

        /// <summary>
        /// The process button is as wide as its longer caption ("Huy ket thuc (Ctrl X)" in bold): the 97 pixels of the Designer
        /// cut it to "y ket thuc (Ctrl". Measured once, so the button does not change width between rows.
        /// </summary>
        private void FitProcessButton()
        {
            try
            {
                if (processButtonFitted || Base.ResourceLangManager.LanguageUCExecuteRoom == null) return;
                System.Drawing.Font font = btnProcess.Appearance.Font ?? btnProcess.Font;
                int width = lciBtnProcess.MinSize.Width;
                foreach (string key in new string[] { LANG_KEY__BTN_EXECUTE, LANG_KEY__BTN_EXECUTE_FINISHED })
                {
                    string text = Inventec.Common.Resource.Get.Value(key, Base.ResourceLangManager.LanguageUCExecuteRoom,
                        Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
                    if (String.IsNullOrWhiteSpace(text)) continue;
                    int need = System.Windows.Forms.TextRenderer.MeasureText(text, font).Width + 24;
                    if (need > width) width = need;
                }
                processButtonFitted = true;
                if (width == lciBtnProcess.MinSize.Width) return;
                lciBtnProcess.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
                lciBtnProcess.MaxSize = new System.Drawing.Size(width, lciBtnProcess.MaxSize.Height);
                lciBtnProcess.MinSize = new System.Drawing.Size(width, lciBtnProcess.MinSize.Height);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        #endregion
    }
}
