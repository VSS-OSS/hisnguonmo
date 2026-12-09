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
using HIS.Desktop.Common;
using HIS.Desktop.Controls.Session;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.LocalData;
using HIS.Desktop.Plugins.ExecuteRoomV2.Resources;
using HIS.Desktop.Utility;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Open the execute module configured for the service request (HIS_EXE_SERVICE_MODULE) in a new tab.
    /// The result screen (HIS.Desktop.Plugins.ServiceExecute) opens on the service of the selected row.
    /// Copied from HIS.Desktop.Plugins.ExecuteRoom\UCExecuteRoom___Load.cs (LoadModuleExecuteService_ActionAsync).
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private const string METHOD__RELOAD_BY_SERVICE_REQ = "ReloadByServiceReq";
        private const string METHOD__SAVE_SHORT_CUT = "SaveShortCut";

        /// <summary>Opened result screen, reused when the camera connection must be kept.</summary>
        private object openServiceExecuteInstance;

        private void OpenExecuteModule(L_HIS_SERVICE_REQ serviceReqInput, long sereServId, List<HIS_SERE_SERV> sereServCurrentTreatment)
        {
            try
            {
                V_HIS_SERVICE_REQ serviceReqDynamic = GetDynamicData(serviceReqInput);
                if (serviceReqDynamic == null)
                {
                    MessageBox.Show(ResourceMessage.KhongLayDuocThongTinYLenh, GetProcessMessageCaption(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!serviceReqInput.EXE_SERVICE_MODULE_ID.HasValue)
                {
                    MessageBox.Show(ResourceMessage.ChuaGanModuleLinkTuongUngVoiYeuCau, GetProcessMessageCaption(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<HIS_EXE_SERVICE_MODULE> exeServiceModules = BackendDataWorker.Get<HIS_EXE_SERVICE_MODULE>();
                HIS_EXE_SERVICE_MODULE exeServiceModule = exeServiceModules != null
                    ? exeServiceModules.FirstOrDefault(o => o.ID == serviceReqInput.EXE_SERVICE_MODULE_ID.Value)
                    : null;
                if (exeServiceModule == null)
                {
                    MessageBox.Show(ResourceMessage.KhongTimThayModule, GetProcessMessageCaption(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Inventec.Common.Logging.LogSystem.Error("HIS_EXE_SERVICE_MODULE not found, ID = " + serviceReqInput.EXE_SERVICE_MODULE_ID.Value);
                    return;
                }

                Inventec.Desktop.Common.Modules.Module moduleData = GlobalVariables.currentModuleRaws
                    .FirstOrDefault(o => o.ModuleLink == exeServiceModule.MODULE_LINK);
                if (moduleData == null || !moduleData.IsPlugin || moduleData.ExtensionInfo == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("Module not found or not a plugin, moduleLink = " + exeServiceModule.MODULE_LINK);
                    MessageBox.Show(
                        HIS.Desktop.LibraryMessage.MessageUtil.GetMessage(HIS.Desktop.LibraryMessage.Message.Enum.HeThongTBKhongTimThayPluginsCuaChucNangNay),
                        GetProcessMessageCaption(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Inventec.Desktop.Common.Modules.Module openModule = PluginInstance.GetModuleWithWorkingRoom(moduleData, GetRoomId(), GetRoomTypeId());
                string dob = serviceReqDynamic.TDL_PATIENT_DOB > 0
                    ? serviceReqDynamic.TDL_PATIENT_DOB.ToString().Substring(0, 4)
                    : Inventec.Common.DateTime.Convert.TimeNumberToDateString(serviceReqDynamic.TDL_PATIENT_DOB);
                string pageName = openModule.ExtensionInfo.Code + serviceReqDynamic.SERVICE_REQ_CODE;
                string pageText = serviceReqDynamic.SERVICE_REQ_CODE + " - " + serviceReqDynamic.TDL_PATIENT_NAME + " - " + dob + " - " + serviceReqDynamic.TDL_PATIENT_GENDER_NAME;
                List<object> listArgs = new List<object>();

                if (exeServiceModule.MODULE_LINK == ModuleLinkString.ServiceExecute)
                {
                    OpenServiceExecuteModule(openModule, serviceReqDynamic, sereServId, pageName, pageText);
                }
                else if (exeServiceModule.MODULE_LINK == ModuleLinkString.ExamServiceReqExecute)
                {
                    listArgs.Add(serviceReqDynamic);
                    if (sereServCurrentTreatment != null) listArgs.Add(sereServCurrentTreatment);
                    listArgs.Add((DelegateSelectData)ReLoadServiceReq);
                    object extenceInstance = PluginInstance.GetPluginInstance(openModule, listArgs);
                    if (extenceInstance == null) throw new ArgumentNullException("extenceInstance is null");
                    HIS.Desktop.ModuleExt.TabControlBaseProcess.TabCreating(SessionManager.GetTabControlMain(), pageName, pageText, (UserControl)extenceInstance, openModule, SaveShortCutBeforeClose);
                }
                else
                {
                    listArgs.Add(serviceReqDynamic);
                    listArgs.Add((DelegateSelectData)ReLoadServiceReq);
                    object extenceInstance = PluginInstance.GetPluginInstance(openModule, listArgs);
                    if (extenceInstance == null) throw new ArgumentNullException("extenceInstance is null");
                    HIS.Desktop.ModuleExt.TabControlBaseProcess.TabCreating(SessionManager.GetTabControlMain(), pageName, pageText, (UserControl)extenceInstance, openModule);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Result screen: a new tab positioned on the service of the row, or the opened screen reloaded
        /// when IsKeepCameraConnectionOnSwitchPatient is on.
        /// </summary>
        private void OpenServiceExecuteModule(Inventec.Desktop.Common.Modules.Module openModule, V_HIS_SERVICE_REQ serviceReqDynamic, long sereServId, string pageName, string pageText)
        {
            try
            {
                bool isKeepCamera = HisConfigCFG.IsKeepCameraConnectionOnSwitchPatient;
                if (isKeepCamera && TryReloadOpenServiceExecute(serviceReqDynamic)) return;

                ServiceExecuteADO serviceExecute = new ServiceExecuteADO(serviceReqDynamic, ReloadAfterExecute);
                // a request row without service (ID 0): the result screen opens on its first service
                serviceExecute.SereServId = sereServId > 0 ? (long?)sereServId : null;
                List<object> listArgs = new List<object>();
                listArgs.Add(serviceExecute);

                object extenceInstance = PluginInstance.GetPluginInstance(openModule, listArgs);
                if (extenceInstance == null) throw new ArgumentNullException("extenceInstance is null");
                HIS.Desktop.ModuleExt.TabControlBaseProcess.TabCreating(SessionManager.GetTabControlMain(), pageName, pageText, (UserControl)extenceInstance, openModule, CloseCameraBeforeClose);

                if (isKeepCamera)
                {
                    this.openServiceExecuteInstance = extenceInstance;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Load the request into the result screen that is still open (keeps the camera connection)
        /// and activate its tab. False when there is no screen to reuse.
        /// </summary>
        private bool TryReloadOpenServiceExecute(V_HIS_SERVICE_REQ serviceReqDynamic)
        {
            try
            {
                if (this.openServiceExecuteInstance == null) return false;

                Control instanceControl = this.openServiceExecuteInstance as Control;
                if (instanceControl == null || instanceControl.IsDisposed)
                {
                    this.openServiceExecuteInstance = null;
                    return false;
                }

                DevExpress.XtraTab.XtraTabControl tabMain = SessionManager.GetTabControlMain();
                if (tabMain == null) return false;

                DevExpress.XtraTab.XtraTabPage openPage = null;
                foreach (DevExpress.XtraTab.XtraTabPage page in tabMain.TabPages)
                {
                    if (page.Controls.Count > 0 && ReferenceEquals(page.Controls[0], this.openServiceExecuteInstance))
                    {
                        openPage = page;
                        break;
                    }
                }
                if (openPage == null)
                {
                    this.openServiceExecuteInstance = null;
                    return false;
                }

                MethodInfo method = this.openServiceExecuteInstance.GetType().GetMethod(METHOD__RELOAD_BY_SERVICE_REQ);
                if (method == null) return false;

                // The tab must be active before the reload: the reload renames the active tab
                tabMain.SelectedTabPage = openPage;
                method.Invoke(this.openServiceExecuteInstance, new object[] { serviceReqDynamic });
                return true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                this.openServiceExecuteInstance = null;
                return false;
            }
        }

        /// <summary>Tab closing callback of the examination module.</summary>
        private void SaveShortCutBeforeClose(object uc)
        {
            try
            {
                MethodInfo methodInfo = (uc as UserControl).GetType().GetMethod(METHOD__SAVE_SHORT_CUT);
                if (methodInfo != null) methodInfo.Invoke(uc, null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Tab closing callback of the result screen.</summary>
        private void CloseCameraBeforeClose(object uc)
        {
            try
            {
                HIS.Desktop.ModuleExt.TabControlBaseProcess.CloseCameraFormOpened();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
