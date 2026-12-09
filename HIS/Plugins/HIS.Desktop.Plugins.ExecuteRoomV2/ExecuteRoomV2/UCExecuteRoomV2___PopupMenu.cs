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
using HIS.Desktop.LibraryMessage;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.LocalData;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using HIS.Desktop.Plugins.ExecuteRoomV2.Config;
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
    /// Right-click menu of a grid row: shows the menu, dispatches the clicked item and holds the helpers
    /// shared by the item handlers. Logic copied from
    /// HIS.Desktop.Plugins.ExecuteRoom\UCExecuteRoom___Popup_Menu_Showing.cs and UCExecuteRoom.cs.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private RowPopupMenuProcessor popupMenuProcessor = null;
        private HIS.Desktop.Plugins.Library.FormMedicalRecord.MediRecordMenuPopupProcessor emrMenuPopupProcessor = null;
        /// <summary>Right-clicked row (one service).</summary>
        private SereServRowADO menuRow = null;

        private void gridViewSereServ_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            try
            {
                DevExpress.XtraGrid.Views.Grid.ViewInfo.GridHitInfo hi = e.HitInfo;
                if (hi == null || !hi.InRowCell) return;

                SereServRowADO row = gridViewSereServ.GetRow(hi.RowHandle) as SereServRowADO;
                if (row == null || !row.SERVICE_REQ_ID.HasValue) return;

                L_HIS_SERVICE_REQ serviceReq = GetServiceReqOfRow(row, false);
                if (serviceReq == null) return;

                // Items that reuse the buttons under the grid act on the focused row
                gridViewSereServ.FocusedRowHandle = hi.RowHandle;
                this.menuRow = row;
                this.currentServiceReq = serviceReq;

                gridViewSereServ.OptionsSelection.EnableAppearanceFocusedCell = true;
                gridViewSereServ.OptionsSelection.EnableAppearanceFocusedRow = true;

                if (this.emrMenuPopupProcessor == null)
                {
                    this.emrMenuPopupProcessor = new HIS.Desktop.Plugins.Library.FormMedicalRecord.MediRecordMenuPopupProcessor();
                }

                RowPopupMenuADO ado = new RowPopupMenuADO();
                ado.Row = row;
                ado.ServiceReq = serviceReq;
                ado.TickedServiceReqs = GetTickedServiceReqs();
                ado.RoomId = GetRoomId();
                ado.BarManager = barManager1;
                ado.EmrMenuPopupProcessor = this.emrMenuPopupProcessor;
                ado.ItemClick = MenuItemClick;
                ado.GetLang = GetLang;

                popupMenuProcessor = new RowPopupMenuProcessor(ado);
                popupMenuProcessor.InitMenu();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void MenuItemClick(RowMenuType type)
        {
            try
            {
                L_HIS_SERVICE_REQ sr = this.currentServiceReq;
                if (sr == null) return;

                switch (type)
                {
                    case RowMenuType.Execute: ProcessSelectedRow(); break;
                    case RowMenuType.UnExecute: CancelFinish(sr); break;
                    case RowMenuType.UnStart: MenuUnStart(sr); break;
                    case RowMenuType.ServiceExecuteGroup: MenuServiceExecuteGroup(); break;
                    case RowMenuType.InPhieuKetQuaDaKy: MenuPrintSignedResult(sr); break;
                    case RowMenuType.Bordereau: btnBordereau_Click(null, null); break;
                    case RowMenuType.ServiceReqList: btnServiceReqList_Click(null, null); break;
                    case RowMenuType.TreatmentHistory: btnTreatmentHistory_Click(null, null); break;
                    case RowMenuType.RoomTran: btnRoomTran_Click(null, null); break;
                    case RowMenuType.DetailMedicalRecord: MenuDetailMedicalRecord(sr); break;
                    case RowMenuType.AggrHospitalFees: MenuOpenByTreatmentId(ModuleLinkString.AggrHospitalFees, sr, false); break;
                    case RowMenuType.TreatmentList: MenuTreatmentList(sr); break;
                    case RowMenuType.AnalyzeMedicalImageAI: MenuAnalyzeMedicalImage(sr); break;
                    case RowMenuType.OtherForms: MenuOpenByTreatmentId(ModuleLinkString.OtherForms, sr, true); break;
                    case RowMenuType.BenhAnNgoaiTru: MenuPrintOutpatientRecord(sr); break;
                    case RowMenuType.Debate: MenuDebate(sr); break;
                    case RowMenuType.MoiHoiChan: MenuInviteConsultation(sr); break;
                    case RowMenuType.MoiKhamChuyenKhoa: MenuInvite(ModuleLinkString.InviteSpecialistExam, sr); break;
                    case RowMenuType.AssignPaan: MenuOpenByTreatmentId(ModuleLinkString.AssignPaan, sr, false); break;
                    case RowMenuType.PhanLoaiBenhNhan: MenuPatientClassify(sr); break;
                    case RowMenuType.AllergyCard: MenuOpenByTreatmentId(ModuleLinkString.AllergyCard, sr, false); break;
                    case RowMenuType.ThongTinChuyenDen: MenuOpenByTreatmentId(ModuleLinkString.HisTranPatiToInfo, sr, false); break;
                    case RowMenuType.SummaryInforTreatmentRecords: MenuSummaryInforTreatmentRecords(sr); break;
                    case RowMenuType.HivTreatment: MenuHivTreatment(sr); break;
                    case RowMenuType.HisTransReqList: MenuOpenByTreatmentIdAndModule(ModuleLinkString.HisTransReqList, sr); break;
                    case RowMenuType.TuberclusisTreatment: MenuOpenByTreatmentIdAndModule(ModuleLinkString.HisTuberclusisTreatment, sr); break;
                    case RowMenuType.SuaYeuCauKham: MenuUpdateExamServiceReq(sr); break;
                    case RowMenuType.Khamsuckhoe: MenuEnterKskInfomation(sr); break;
                    case RowMenuType.KeThuocVatTu: MenuExpendPrescription(); break;
                    case RowMenuType.Thietlapkhotieuhao: MenuSetExpendMediStock(); break;
                    case RowMenuType.KeDonCanLamSang: MenuSubclinicalPrescription(sr, this.menuRow); break;
                    case RowMenuType.DoiDichVu: MenuSwapService(sr, this.menuRow); break;
                    case RowMenuType.ChonMayXuLy: MenuChooseMachine(); break;
                    case RowMenuType.DoThiLuc: MenuOptometrist(sr); break;
                    default: break;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        #region Shared helpers

        /// <summary>Service request of a row: the one joined when the list was loaded, else from the server.</summary>
        private L_HIS_SERVICE_REQ GetServiceReqOfRow(SereServRowADO row, bool showMessageIfNull)
        {
            try
            {
                if (row == null || !row.SERVICE_REQ_ID.HasValue) return null;
                if (row.ServiceReq != null) return row.ServiceReq;
                return GetServiceReqById(row.SERVICE_REQ_ID.Value, showMessageIfNull);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        /// <summary>Ticked rows of the grid (check box column).</summary>
        private List<SereServRowADO> GetTickedRows()
        {
            List<SereServRowADO> result = new List<SereServRowADO>();
            try
            {
                int[] handles = gridViewSereServ.GetSelectedRows();
                if (handles == null) return result;
                foreach (int handle in handles)
                {
                    if (handle < 0) continue;
                    SereServRowADO row = gridViewSereServ.GetRow(handle) as SereServRowADO;
                    if (row != null) result.Add(row);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>Distinct service requests of the ticked rows.</summary>
        private List<L_HIS_SERVICE_REQ> GetTickedServiceReqs()
        {
            List<L_HIS_SERVICE_REQ> result = new List<L_HIS_SERVICE_REQ>();
            try
            {
                HashSet<long> seen = new HashSet<long>();
                foreach (SereServRowADO row in GetTickedRows())
                {
                    if (!row.SERVICE_REQ_ID.HasValue || !seen.Add(row.SERVICE_REQ_ID.Value)) continue;
                    L_HIS_SERVICE_REQ serviceReq = GetServiceReqOfRow(row, false);
                    if (serviceReq != null) result.Add(serviceReq);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private string MenuMessageTitle()
        {
            return MessageUtil.GetMessage(HIS.Desktop.LibraryMessage.Message.Enum.TieuDeCuaSoThongBaoLaThongBao);
        }

        /// <summary>
        /// Finds a module by link and returns it bound to the working room.
        /// Returns null (and logs) when the module is missing or is not a plugin.
        /// </summary>
        private Inventec.Desktop.Common.Modules.Module GetMenuModule(string moduleLink, bool showMessageIfMissing)
        {
            try
            {
                Inventec.Desktop.Common.Modules.Module moduleData = GlobalVariables.currentModuleRaws.FirstOrDefault(o => o.ModuleLink == moduleLink);
                if (moduleData == null || !moduleData.IsPlugin || moduleData.ExtensionInfo == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("Module is missing or is not a plugin, moduleLink = " + moduleLink);
                    if (showMessageIfMissing)
                    {
                        MessageBox.Show(ResourceMessage.ChucNangDangPhatTrienLienHeQuanTri, MenuMessageTitle(), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    return null;
                }
                return PluginInstance.GetModuleWithWorkingRoom(moduleData, GetRoomId(), GetRoomTypeId());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        /// <summary>Creates the plugin form and shows it (modal or not). Returns false when it could not be opened.</summary>
        private bool ShowMenuForm(Inventec.Desktop.Common.Modules.Module module, List<object> listArgs, bool isDialog)
        {
            try
            {
                if (module == null) return false;
                Form form = PluginInstance.GetPluginInstance(module, listArgs) as Form;
                if (form == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("Cannot create the form of moduleLink = " + module.ModuleLink);
                    return false;
                }
                if (isDialog) form.ShowDialog();
                else form.Show();
                return true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return false;
        }

        private bool OpenMenuForm(string moduleLink, List<object> listArgs, bool isDialog)
        {
            try
            {
                return ShowMenuForm(GetMenuModule(moduleLink, false), listArgs, isDialog);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return false;
        }

        private V_HIS_SERVICE_REQ GetMenuViewServiceReq(long serviceReqId)
        {
            try
            {
                CommonParam param = new CommonParam();
                HisServiceReqViewFilter filter = new HisServiceReqViewFilter();
                filter.ID = serviceReqId;
                WaitingManager.Show();
                List<V_HIS_SERVICE_REQ> data = new BackendAdapter(param).Get<List<V_HIS_SERVICE_REQ>>(
                    PopupMenuCFG.URI__SERVICE_REQ_GET_VIEW, ApiConsumers.MosConsumer, filter, param);
                WaitingManager.Hide();
                V_HIS_SERVICE_REQ result = data != null ? data.FirstOrDefault() : null;
                if (result == null)
                {
                    Inventec.Common.Logging.LogSystem.Warn("V_HIS_SERVICE_REQ is null, ID = " + serviceReqId);
                }
                return result;
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        private HIS_TREATMENT GetMenuTreatment(long treatmentId)
        {
            try
            {
                CommonParam param = new CommonParam();
                HisTreatmentFilter filter = new HisTreatmentFilter();
                filter.ID = treatmentId;
                List<HIS_TREATMENT> data = new BackendAdapter(param).Get<List<HIS_TREATMENT>>(
                    HIS.Desktop.ApiConsumer.HisRequestUriStore.HIS_TREATMENT_GET, ApiConsumers.MosConsumer, filter, param);
                return data != null ? data.FirstOrDefault() : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        #endregion

        #region Process the service request

        /// <summary>
        /// Permission to unfinish / unstart a subclinical request. Mirrors the backend check: blocked only when
        /// MOS.HIS_SERVICE_REQ.CLS.UNFINISH_UNSTART_PERMISSION_MODE = 2, the request is subclinical and the account
        /// is neither an administrator nor granted ALLOW_UNFINISH_UNSTART_SEREREQ.
        /// </summary>
        private bool IsAllowUnfinishUnstartCls(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                if (serviceReq == null || PopupMenuCFG.UnfinishUnstartPermissionMode != PopupMenuCFG.UNFINISH_UNSTART_PERMISSION_MODE__GRANTED_ONLY)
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
                HIS_EMPLOYEE employee = BackendDataWorker.Get<HIS_EMPLOYEE>().FirstOrDefault(o => o.LOGINNAME == loginName);
                if (employee != null && (employee.IS_ADMIN == PopupMenuCFG.FLAG__TRUE || employee.ALLOW_UNFINISH_UNSTART_SEREREQ == PopupMenuCFG.FLAG__TRUE))
                {
                    return true;
                }

                // The cached employee may be stale (granted after login): ask the server before blocking
                HisEmployeeFilter employeeFilter = new HisEmployeeFilter();
                employeeFilter.LOGINNAME__EXACT = loginName;
                List<HIS_EMPLOYEE> employees = new BackendAdapter(new CommonParam()).Get<List<HIS_EMPLOYEE>>(
                    PopupMenuCFG.URI__EMPLOYEE_GET, ApiConsumers.MosConsumer, employeeFilter, null);
                employee = employees != null ? employees.FirstOrDefault() : null;
                return employee != null && (employee.IS_ADMIN == PopupMenuCFG.FLAG__TRUE || employee.ALLOW_UNFINISH_UNSTART_SEREREQ == PopupMenuCFG.FLAG__TRUE);
            }
            catch (Exception ex)
            {
                // When the client check fails the backend decides
                Inventec.Common.Logging.LogSystem.Error(ex);
                return true;
            }
        }

        private void MenuUnStart(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                if (!IsAllowUnfinishUnstartCls(serviceReq))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(ResourceMessage.TaiKhoanKhongCoQuyenHuyBatDauCls, MenuMessageTitle(), MessageBoxButtons.OK);
                    return;
                }
                btnUnStart_Click(null, null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Deletes the signed result documents of the request before unfinishing it, when configured
        /// (HIS.Desktop.Plugins.ServiceReqList.AutoDeleteEmrDocumentWhenEditReq = 1 and EMR is connected).
        /// Returns false when the user does not want to continue.
        /// </summary>
        private bool DeleteSignedDocumentBeforeUnfinish(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                if (PopupMenuCFG.AutoDeleteEmrDocumentWhenEditReq != GlobalVariables.CommonStringTrue || !PopupMenuCFG.IsHasConnectionEmr)
                {
                    return true;
                }
                EMR.Filter.EmrDocumentViewFilter filter = new EMR.Filter.EmrDocumentViewFilter();
                filter.TREATMENT_CODE__EXACT = serviceReq.TDL_TREATMENT_CODE;
                filter.IS_DELETE = false;
                filter.DOCUMENT_TYPE_ID = IMSys.DbConfig.EMR_RS.EMR_DOCUMENT_TYPE.ID__SERVICE_RESULT;
                List<EMR.EFMODEL.DataModels.V_EMR_DOCUMENT> documents = new BackendAdapter(new CommonParam()).Get<List<EMR.EFMODEL.DataModels.V_EMR_DOCUMENT>>(
                    PopupMenuCFG.URI__EMR_DOCUMENT_GET_VIEW, ApiConsumers.EmrConsumer, filter, null);
                if (documents == null || documents.Count == 0) return true;

                string hisCode = "SERVICE_REQ_CODE:" + serviceReq.SERVICE_REQ_CODE;
                List<EMR.EFMODEL.DataModels.V_EMR_DOCUMENT> signedDocuments = documents
                    .Where(o => !String.IsNullOrEmpty(o.HIS_CODE) && o.HIS_CODE.Contains(hisCode)).ToList();
                if (signedDocuments.Count == 0) return true;

                if (DevExpress.XtraEditors.XtraMessageBox.Show(ResourceMessage.YLenhDaTonTaiVanBanKy, MenuMessageTitle(), MessageBoxButtons.YesNo) == DialogResult.No)
                {
                    return false;
                }

                WaitingManager.Show();
                foreach (EMR.EFMODEL.DataModels.V_EMR_DOCUMENT document in signedDocuments)
                {
                    new BackendAdapter(new CommonParam()).Post<bool>(PopupMenuCFG.URI__EMR_DOCUMENT_DELETE, ApiConsumers.EmrConsumer, document.ID, null);
                }
                WaitingManager.Hide();
                return true;
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return true;
        }

        /// <summary>"Huy ket thuc": moves a finished service request back to processing.</summary>
        private void CancelFinish(L_HIS_SERVICE_REQ serviceReqInput)
        {
            try
            {
                if (serviceReqInput == null) return;
                if (!IsAllowUnfinishUnstartCls(serviceReqInput))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(ResourceMessage.TaiKhoanKhongCoQuyenHuyKetThucCls, MenuMessageTitle(), MessageBoxButtons.OK);
                    return;
                }
                if (!DeleteSignedDocumentBeforeUnfinish(serviceReqInput)) return;

                CommonParam param = new CommonParam();
                WaitingManager.Show();
                L_HIS_SERVICE_REQ result = new BackendAdapter(param).Post<L_HIS_SERVICE_REQ>(
                    HIS.Desktop.ApiConsumer.HisRequestUriStore.HIS_SERVICE_REQ_UNFINISH, ApiConsumers.MosConsumer, serviceReqInput.ID, param);
                bool success = result != null;
                WaitingManager.Hide();

                MessageManager.Show(this.ParentForm, param, success);
                SessionManager.ProcessTokenLost(param);

                if (success)
                {
                    FillDataToGridControl();
                    LoadServiceReqCount();
                    LoadSereServCount();
                }
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>"Tra ket qua tong hop" for the service requests of the ticked rows.</summary>
        private void MenuServiceExecuteGroup()
        {
            try
            {
                List<L_HIS_SERVICE_REQ> serviceReqs = GetTickedServiceReqs();
                if (serviceReqs.Count == 0) return;

                List<object> listArgs = new List<object>();
                listArgs.Add(serviceReqs);
                listArgs.Add((HIS.Desktop.Common.RefeshReference)FillDataToGridControl);
                OpenMenuForm(ModuleLinkString.ServiceExecuteGroup, listArgs, true);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        #endregion
    }
}
