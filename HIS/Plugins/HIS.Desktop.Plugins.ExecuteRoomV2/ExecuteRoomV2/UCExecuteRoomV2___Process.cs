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
using EMR.EFMODEL.DataModels;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using HIS.Desktop.Plugins.ExecuteRoomV2.Resources;
using Inventec.Common.Adapter;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// "Xu ly (Ctrl X)" and double click on a row: same checks and same start as the screen
    /// HIS.Desktop.Plugins.ExecuteRoom, then the execute module opens on the service of the row.
    /// Entry points: UCExecuteRoom.cs (btnExecute_Click, btnExecuteByDoubleClick).
    /// Checks: UCExecuteRoomV2___ProcessCheck.cs. Start: ___ProcessStart.cs.
    /// Open module: ___ProcessOpenModule.cs.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private const string EMR_DOCUMENT_GET = "api/EmrDocument/Get";
        private const string HIS_CODE__SERVICE_REQ_CODE_PREFIX = "SERVICE_REQ_CODE:";

        /// <summary>
        /// Button "Xu ly (Ctrl X)" on the focused row.
        /// A finished request is un-finished instead of being processed.
        /// </summary>
        private void ProcessSelectedRow()
        {
            try
            {
                SereServRowADO row = GetFocusedRow();
                if (row == null)
                {
                    MessageBox.Show(ResourceMessage.VuiLongChonMotDong, GetProcessMessageCaption(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!row.SERVICE_REQ_ID.HasValue)
                {
                    Inventec.Common.Logging.LogSystem.Warn("SERVICE_REQ_ID is null, SERE_SERV_ID = " + row.ID);
                    return;
                }

                L_HIS_SERVICE_REQ serviceReq = GetServiceReqOfFocusedRow(true);
                if (serviceReq == null) return;

                if (!CheckSignedBeforeStart(serviceReq)) return;

                if (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)
                {
                    CancelFinish(serviceReq);
                    return;
                }

                LoadModuleExecuteService(serviceReq, row.ID);
                CreateThreadCallPatientRefresh();
                InitEnableControl();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Double click on a row: check, start and open the execute module.
        /// Unlike the button, a finished request is opened (not un-finished).
        /// </summary>
        private void OpenServiceExecuteOfFocusedRow()
        {
            try
            {
                SereServRowADO row = GetFocusedRow();
                if (row == null) return;

                if (!row.SERVICE_REQ_ID.HasValue)
                {
                    Inventec.Common.Logging.LogSystem.Warn("SERVICE_REQ_ID is null, SERE_SERV_ID = " + row.ID);
                    return;
                }

                L_HIS_SERVICE_REQ serviceReq = GetServiceReqOfFocusedRow(true);
                if (serviceReq == null) return;

                LoadModuleExecuteService(serviceReq, row.ID);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Focused row of the grid, null when there is none.</summary>
        private SereServRowADO GetFocusedRow()
        {
            try
            {
                if (gridViewSereServ == null) return null;

                int handle = gridViewSereServ.FocusedRowHandle;
                if (handle < 0) return null;

                return gridViewSereServ.GetRow(handle) as SereServRowADO;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Configuration MustSignBeforeStart = 1: a request that is not the main examination
        /// can only be processed when its assignment form has a signed EMR document.
        /// </summary>
        private bool CheckSignedBeforeStart(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                if (HisConfigCFG.MustSignBeforeStart != "1") return true;

                V_HIS_SERVICE_REQ serviceReqDynamic = GetDynamicData(serviceReq);
                if (serviceReqDynamic == null)
                {
                    MessageBox.Show(ResourceMessage.KhongLayDuocThongTinYLenh, GetProcessMessageCaption(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (serviceReqDynamic.IS_MAIN_EXAM == 1) return true;

                EMR.Filter.EmrDocumentFilter filter = new EMR.Filter.EmrDocumentFilter();
                filter.TREATMENT_CODE__EXACT = serviceReq.TDL_TREATMENT_CODE;
                filter.DOCUMENT_TYPE_ID = IMSys.DbConfig.EMR_RS.EMR_DOCUMENT_TYPE.ID__SERVICE_ASSIGN;
                filter.HIS_CODE = HIS_CODE__SERVICE_REQ_CODE_PREFIX + serviceReq.SERVICE_REQ_CODE;
                List<EMR_DOCUMENT> documents = new BackendAdapter(new CommonParam()).Get<List<EMR_DOCUMENT>>(EMR_DOCUMENT_GET, ApiConsumers.EmrConsumer, filter, null);
                bool hasSignedDocument = documents != null && documents.Any(o => !String.IsNullOrEmpty(o.SIGNERS));
                if (!hasSignedDocument)
                {
                    MessageBox.Show(
                        ResourceMessage.VuiLongKyPhieuChiDinhTruocKhiXuLy,
                        HIS.Desktop.LibraryMessage.MessageUtil.GetMessage(HIS.Desktop.LibraryMessage.Message.Enum.TieuDeCuaSoThongBaoLaCanhBao),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Check, start (when the request is not started) and open the execute module on one service.
        /// </summary>
        private void LoadModuleExecuteService(L_HIS_SERVICE_REQ serviceReqInput, long sereServId)
        {
            try
            {
                LogTheadInSessionInfo(() => LoadModuleExecuteService_Action(serviceReqInput, sereServId), "ProcessServiceReq");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private async Task LoadModuleExecuteService_Action(L_HIS_SERVICE_REQ serviceReqInput, long sereServId)
        {
            bool isStart = false;
            try
            {
                if (serviceReqInput == null) return;

                ShowServiceReqNote(serviceReqInput);

                if (!CheckInstructionTimeBeforeStart(serviceReqInput)) return;
                if (!CheckRequestLimitBeforeStart(serviceReqInput)) return;

                List<HIS_SERE_SERV> sereServCurrentTreatment = null;
                if (!CheckFilmBeforeExecute(serviceReqInput, ref sereServCurrentTreatment)) return;
                if (!await CheckHeinCardBeforeStart(serviceReqInput)) return;
                if (!CheckServiceSimultaneity(serviceReqInput)) return;
                if (!CheckAssignSimultaneity(serviceReqInput)) return;

                if (serviceReqInput.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                {
                    StartEvent(ref isStart, serviceReqInput);
                    if (!isStart) return;
                }

                OpenExecuteModule(serviceReqInput, sereServId, sereServCurrentTreatment);
            }
            catch (Exception ex)
            {
                HideWaiting();
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                // The request changed status: reload the list and the counters,
                // even when the execute module could not be opened.
                if (isStart)
                {
                    ReloadAfterDataChanged();
                }
            }
        }

        /// <summary>Reload the list and the two counters after an action that changed data.</summary>
        private void ReloadAfterDataChanged()
        {
            try
            {
                FillDataToGridControl();
                LoadServiceReqCount();
                LoadSereServCount();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void HideWaiting()
        {
            try
            {
                Inventec.Desktop.Common.Message.WaitingManager.Hide();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Caption "Thong bao" of the message boxes of the process flow.</summary>
        private string GetProcessMessageCaption()
        {
            try
            {
                return HIS.Desktop.LibraryMessage.MessageUtil.GetMessage(HIS.Desktop.LibraryMessage.Message.Enum.TieuDeCuaSoThongBaoLaThongBao);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return "";
        }

        /// <summary>
        /// One service request by ID as V_HIS_SERVICE_REQ (full record).
        /// Used by the popup menu items that open modules taking this type.
        /// </summary>
        private V_HIS_SERVICE_REQ GetVServiceReqById(long serviceReqId)
        {
            try
            {
                CommonParam param = new CommonParam();
                HisServiceReqViewFilter filter = new HisServiceReqViewFilter();
                filter.ID = serviceReqId;

                var data = new BackendAdapter(param).Get<List<V_HIS_SERVICE_REQ>>(
                    ExecuteRoomV2UriStore.HIS_SERVICE_REQ_GET_VIEW,
                    ApiConsumers.MosConsumer,
                    filter,
                    param);

                return data != null ? data.FirstOrDefault() : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Callback of the result screen (ServiceExecuteADO.RefreshData) after it saved:
        /// reload the list and the counters. The signature must match HIS.Desktop.Common.DelegateRefresh.
        /// </summary>
        private void ReloadAfterExecute(V_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                ReloadAfterDataChanged();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Callback of the other execute modules (DelegateSelectData) after they saved.
        /// </summary>
        private void ReLoadServiceReq(object data)
        {
            try
            {
                ReloadAfterDataChanged();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
