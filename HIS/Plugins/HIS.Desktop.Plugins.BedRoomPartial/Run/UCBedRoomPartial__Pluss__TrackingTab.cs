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
using DevExpress.XtraEditors;
using DevExpress.XtraLayout.Utils;
using DevExpress.XtraTab;
using EMR.EFMODEL.DataModels;
using HIS.Desktop.IsAdmin;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.LocalData;
using HIS.Desktop.ModuleExt;
using HIS.Desktop.Plugins.BedRoomPartial.Key;
using HIS.Desktop.Plugins.BedRoomPartial.TrackingTab;
using HIS.Desktop.Utility;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.BedRoomPartial
{
    /// <summary>
    /// Task 57970 (NTP) - "Tờ điều trị" tab first in the order tab row, laid out like the web ward-round screen
    /// (always shown, no config key). The page is created at runtime: the designer
    /// of UCBedRoomPartial is not changed. Data is loaded only when the tab is shown.
    /// </summary>
    public partial class UCBedRoomPartial
    {
        const string MODULE_LINK__TRACKING_CREATE = "HIS.Desktop.Plugins.TrackingCreate";
        const string MODULE_LINK__TRACKING_LIST = "HIS.Desktop.Plugins.HisTrackingList";

        XtraTabPage trackingTabPage;
        UCTrackingSheet ucTrackingSheet;
        TrackingSheetLoader trackingSheetLoader = new TrackingSheetLoader();
        TrackingSheetWorker trackingSheetWorker = new TrackingSheetWorker();

        /// <summary>True while the former code selects the pages one by one (no layout change in between)</summary>
        bool isTrackingTabCycling;
        /// <summary>Sheets of the selected treatment, from the date tree load (-1 = unknown)</summary>
        int trackingTabKnownCount = -1;
        /// <summary>TRACKING_TIME of the newest sheet of the selected treatment (0 = none / unknown): default date range ends there</summary>
        long trackingTabLatestTime;
        long trackingTabTreatmentId;
        bool isTrackingTabDirty = true;
        long trackingTabWorkingDepartmentId;

        bool IsTrackingTabSelected
        {
            get { return this.trackingTabPage != null && this.xtraTabControl1.SelectedTabPage == this.trackingTabPage; }
        }

        /// <summary>Called in Load after InitClsTabs: creates the tab before "Tất cả" when the key is on.</summary>
        private void InitTrackingTab()
        {
            try
            {
                V_HIS_ROOM workingRoom = BackendDataWorker.Get<V_HIS_ROOM>().FirstOrDefault(o => o.ID == this.wkRoomId);
                this.trackingTabWorkingDepartmentId = workingRoom != null ? workingRoom.DEPARTMENT_ID : 0;

                this.ucTrackingSheet = new UCTrackingSheet();
                this.ucTrackingSheet.Dock = DockStyle.Fill;
                this.ucTrackingSheet.SetWorkingDepartment(workingRoom != null ? workingRoom.DEPARTMENT_NAME : null);
                this.ucTrackingSheet.ActionRequested += this.TrackingSheet_ActionRequested;
                this.ucTrackingSheet.ReloadRequested += this.TrackingSheet_ReloadRequested;

                this.trackingTabPage = new XtraTabPage();
                this.trackingTabPage.Name = "xtraTabPageTracking";
                this.trackingTabPage.Controls.Add(this.ucTrackingSheet);

                XtraTabPage selected = this.xtraTabControl1.SelectedTabPage;
                this.xtraTabControl1.BeginUpdate();
                try
                {
                    this.xtraTabControl1.TabPages.Insert(0, this.trackingTabPage);
                }
                finally
                {
                    this.xtraTabControl1.EndUpdate();
                }
                if (selected != null && this.xtraTabControl1.SelectedTabPage != selected)
                    this.xtraTabControl1.SelectedTabPage = selected;

                this.xtraTabControl1.SelectedPageChanged += this.xtraTabControl1_TrackingTabPageChanged;
                // "Tờ điều trị" is the first tab shown (also before a patient is chosen)
                this.SelectTrackingTab();
                // The outer border of the tab control showed as a stray line left of the first tab header.
                this.xtraTabControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                this.UpdateTrackingTabCaption();
            }
            catch (Exception ex)
            {
                this.RemoveTrackingTab();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void RemoveTrackingTab()
        {
            try
            {
                if (this.trackingTabPage != null && this.xtraTabControl1.TabPages.Contains(this.trackingTabPage))
                    this.xtraTabControl1.TabPages.Remove(this.trackingTabPage);
                if (this.trackingTabPage != null)
                    this.trackingTabPage.Dispose();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                this.trackingTabPage = null;
                this.ucTrackingSheet = null;
            }
        }

        private void SelectTrackingTab()
        {
            try
            {
                if (this.trackingTabPage != null && this.trackingTabPage.PageVisible)
                    this.xtraTabControl1.SelectedTabPage = this.trackingTabPage;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>The sheet grid takes the whole lower right block: the "Ngày" tree is hidden while the tab is shown.</summary>
        private void xtraTabControl1_TrackingTabPageChanged(object sender, TabPageChangedEventArgs e)
        {
            try
            {
                if (this.isTrackingTabCycling || this.trackingTabPage == null)
                    return;
                bool isTracking = e.Page == this.trackingTabPage;
                LayoutVisibility visibility = isTracking ? LayoutVisibility.Never : LayoutVisibility.Always;
                // layoutControlItem11 hosts the whole left block (layoutControl6 with the "Ngày" tree):
                // hiding it lets the tab control take the full width.
                if (this.layoutControlItem11.Visibility != visibility)
                    this.layoutControlItem11.Visibility = visibility;
                // Bottom row of the order tree ("Thu gọn" button, department filter) does not apply to the sheets.
                this.layoutControlTreeSereServ.BeginUpdate();
                try
                {
                    if (this.layoutControlItem19.Visibility != visibility)
                        this.layoutControlItem19.Visibility = visibility;
                    if (this.lciFilterByDepartment.Visibility != visibility)
                        this.lciFilterByDepartment.Visibility = visibility;
                    if (this.emptySpaceItem1.Visibility != visibility)
                        this.emptySpaceItem1.Visibility = visibility;
                    // EMR document panel ("Phiếu chỉ định / Phiếu trả kết quả") follows the selected order, none on this tab.
                    // Visibility only: its Expanded state (saved in ControlState) is kept.
                    if (this.LciGroupEmrDocument1.Visibility != visibility)
                        this.LciGroupEmrDocument1.Visibility = visibility;
                }
                finally
                {
                    this.layoutControlTreeSereServ.EndUpdate();
                }
                if (isTracking && this.isTrackingTabDirty)
                    this.LoadTrackingTab();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Called when a patient is selected: the "Tờ điều trị" tab is brought to front (opened first for every patient)
        /// and its data is loaded again.
        /// </summary>
        private void OnTrackingTabPatientChanged(long treatmentId)
        {
            try
            {
                if (this.ucTrackingSheet == null)
                    return;
                this.trackingTabTreatmentId = treatmentId;
                this.isTrackingTabDirty = true;
                this.ucTrackingSheet.ResetFilter(this.trackingTabLatestTime);
                this.ucTrackingSheet.SetRows(null);
                this.UpdateTrackingTabCaption();
                if (this.IsTrackingTabSelected)
                    this.LoadTrackingTab();
                else
                    this.SelectTrackingTab(); // SelectedPageChanged loads the tab (isTrackingTabDirty)
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void LoadTrackingTab()
        {
            try
            {
                if (this.ucTrackingSheet == null)
                    return;
                if (this.trackingTabTreatmentId <= 0)
                {
                    this.ucTrackingSheet.SetRows(null);
                    this.isTrackingTabDirty = false;
                    return;
                }
                long timeFrom, timeTo;
                this.ucTrackingSheet.GetTimeRange(out timeFrom, out timeTo);

                WaitingManager.Show();
                List<TrackingRowADO> rows = null;
                try
                {
                    rows = this.trackingSheetLoader.Load(this.trackingTabTreatmentId, timeFrom, timeTo, this.trackingTabWorkingDepartmentId);
                }
                finally
                {
                    WaitingManager.Hide();
                }
                if (rows == null)
                {
                    MessageManager.Show(this.ParentForm, this.trackingSheetLoader.LastParam, false);
                    rows = new List<TrackingRowADO>();
                }
                this.ucTrackingSheet.SetRows(rows);
                this.isTrackingTabDirty = false;
                this.UpdateTrackingTabCaption();
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>"Tờ điều trị (N)": N = all sheets of the treatment (date tree load), not only the date range</summary>
        private void UpdateTrackingTabCaption()
        {
            try
            {
                if (this.trackingTabPage == null)
                    return;
                string caption = TrackingTabText.Get(TrackingTabText.TAB_CAPTION);
                if (this.trackingTabTreatmentId > 0 && this.trackingTabKnownCount >= 0)
                    caption += " (" + this.trackingTabKnownCount + ")";
                this.trackingTabPage.Text = caption;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void TrackingSheet_ReloadRequested()
        {
            this.LoadTrackingTab();
        }

        /// <summary>After a create / edit / delete: the date tree groups the orders by sheet, it is reloaded too.</summary>
        private void RefreshAfterTrackingChanged()
        {
            try
            {
                if (this.trackingTabTreatmentId <= 0)
                    return;
                this.isTrackingTabDirty = true;
                this.LoadDataDateByTreatmentToTreeList(this.trackingTabTreatmentId, true);
                this.UpdateTrackingTabCaption();
                if (this.isTrackingTabDirty)
                    this.LoadTrackingTab();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        #region Actions
        private void TrackingSheet_ActionRequested(EnumTrackingSheetAction action, TrackingRowADO row)
        {
            try
            {
                if (this.RowCellClickBedRoom == null || this.trackingTabTreatmentId <= 0)
                    return;
                switch (action)
                {
                    case EnumTrackingSheetAction.Create:
                        this.OpenTrackingCreate(null, null);
                        break;
                    case EnumTrackingSheetAction.CopyPrevious:
                        // new sheet pre-filled with the content of the selected one (TrackingCreate selects it in "Tờ điều trị cũ")
                        this.OpenTrackingCreate(null, row != null ? row.Tracking : null);
                        break;
                    case EnumTrackingSheetAction.Edit:
                        this.EditTracking(row);
                        break;
                    case EnumTrackingSheetAction.Print:
                    case EnumTrackingSheetAction.Sign:
                        // print / sign flow of HisTrackingList, opened with the chosen sheet already ticked;
                        // "In" also starts printing at once (template chooser "Chọn mẫu in")
                        this.OpenTrackingList(row != null ? row.Tracking : null, action == EnumTrackingSheetAction.Print);
                        this.isTrackingTabDirty = true;
                        this.LoadTrackingTab();
                        break;
                    case EnumTrackingSheetAction.Delete:
                        this.DeleteTracking(row);
                        break;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Opens "Danh sách tờ điều trị" (HisTrackingList) for print / sign. selected: sheet ticked on open; null = former
        /// behaviour of the "Tờ điều trị" button. Args read by HisTrackingListBehavior: V_HIS_TRACKING = tick only,
        /// List&lt;V_HIS_TRACKING&gt; = tick and print at once (autoPrint).
        /// </summary>
        private void OpenTrackingList(V_HIS_TRACKING selected, bool autoPrint)
        {
            try
            {
                Inventec.Desktop.Common.Modules.Module moduleData = GlobalVariables.currentModuleRaws.FirstOrDefault(o => o.ModuleLink == MODULE_LINK__TRACKING_LIST);
                if (moduleData == null || !moduleData.IsPlugin || moduleData.ExtensionInfo == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("Task 57970: module not found " + MODULE_LINK__TRACKING_LIST);
                    return;
                }
                Inventec.Desktop.Common.Modules.Module module = PluginInstance.GetModuleWithWorkingRoom(moduleData, this.wkRoomId, this.wkRoomTypeId);
                MOS.Filter.HisTreatmentBedRoomLViewFilter treatFilter = new MOS.Filter.HisTreatmentBedRoomLViewFilter();
                this.SetTreatmentBedRoomFilter(ref treatFilter, this.isUseAddedTime);

                List<object> listArgs = new List<object>();
                listArgs.Add(this.trackingTabTreatmentId);
                if (selected != null)
                {
                    if (autoPrint)
                        listArgs.Add(new List<V_HIS_TRACKING> { selected });
                    else
                        listArgs.Add(selected);
                }
                listArgs.Add(treatFilter);
                listArgs.Add(module);

                Form form = PluginInstance.GetPluginInstance(module, listArgs) as Form;
                if (form == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("Task 57970: HisTrackingList returns no form");
                    return;
                }
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// tracking = null: create, otherwise edit.
        /// copySource (create only): sheet whose content (progress, CLS, care, orders text, ICD) is copied into the new one.
        /// </summary>
        private void OpenTrackingCreate(HIS_TRACKING tracking, V_HIS_TRACKING copySource)
        {
            try
            {
                Inventec.Desktop.Common.Modules.Module moduleData = GlobalVariables.currentModuleRaws.FirstOrDefault(o => o.ModuleLink == MODULE_LINK__TRACKING_CREATE);
                if (moduleData == null || !moduleData.IsPlugin || moduleData.ExtensionInfo == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("Task 57970: module not found " + MODULE_LINK__TRACKING_CREATE);
                    return;
                }
                Inventec.Desktop.Common.Modules.Module module = PluginInstance.GetModuleWithWorkingRoom(moduleData, this.wkRoomId, this.wkRoomTypeId);
                MOS.Filter.HisTreatmentBedRoomLViewFilter treatFilter = new MOS.Filter.HisTreatmentBedRoomLViewFilter();
                this.SetTreatmentBedRoomFilter(ref treatFilter, this.isUseAddedTime);

                List<object> listArgs = new List<object>();
                if (tracking != null)
                    listArgs.Add(tracking);
                else
                {
                    listArgs.Add(this.trackingTabTreatmentId);
                    if (copySource != null)
                        listArgs.Add(copySource);
                }
                listArgs.Add(treatFilter);
                listArgs.Add(module);

                object instance = PluginInstance.GetPluginInstance(module, listArgs);
                Form form = instance as Form;
                if (form == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("Task 57970: TrackingCreate returns no form");
                    return;
                }
                form.ShowDialog();
                this.RefreshAfterTrackingChanged();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private bool CheckTrackingRow(TrackingRowADO row)
        {
            if (row == null || row.Tracking == null)
            {
                XtraMessageBox.Show(TrackingTabText.Msg(TrackingTabText.MSG_SELECT_ROW), Resources.ResourceMessage.ThongBao);
                return false;
            }
            if (row.IsOtherDepartment)
            {
                XtraMessageBox.Show(TrackingTabText.Msg(TrackingTabText.MSG_OTHER_DEPARTMENT), Resources.ResourceMessage.ThongBao);
                return false;
            }
            return true;
        }

        private void EditTracking(TrackingRowADO row)
        {
            try
            {
                if (!this.CheckTrackingRow(row))
                    return;
                string loginName = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginName() ?? "";
                bool hasControl = GlobalVariables.AcsAuthorizeSDO != null && GlobalVariables.AcsAuthorizeSDO.ControlInRoles != null
                    && GlobalVariables.AcsAuthorizeSDO.ControlInRoles.Any(o => o.CONTROL_CODE == Base.ControlCode.BtnEditTracking);
                bool isCreator = String.Equals(loginName.Trim(), (row.Tracking.CREATOR ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
                if (!isCreator && !CheckLoginAdmin.IsAdmin(loginName) && !(hasControl && row.Tracking.DEPARTMENT_ID == this.trackingTabWorkingDepartmentId))
                {
                    XtraMessageBox.Show(TrackingTabText.Msg(TrackingTabText.MSG_NO_PERMISSION), Resources.ResourceMessage.ThongBao);
                    return;
                }
                bool isConfirmed;
                if (!this.ConfirmDeleteSignedDocuments(row, out isConfirmed))
                    return;

                HIS_TRACKING tracking = new HIS_TRACKING();
                Inventec.Common.Mapper.DataObjectMapper.Map<HIS_TRACKING>(tracking, row.Tracking);
                this.OpenTrackingCreate(tracking, null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Key AutoDeleteEmrDocumentWhenEditOrDeleteTracking = 1: the signed documents of the sheet are deleted after confirmation.
        /// False = stop (refused, EMR error or delete failed). isConfirmed = the user already said yes.
        /// </summary>
        private bool ConfirmDeleteSignedDocuments(TrackingRowADO row, out bool isConfirmed)
        {
            isConfirmed = false;
            try
            {
                if (!TrackingSheetWorker.IsAutoDeleteEmrDocument)
                    return true;
                bool isError;
                List<V_EMR_DOCUMENT> documents = this.trackingSheetWorker.GetSignedDocuments(row.Tracking, out isError);
                if (isError)
                {
                    XtraMessageBox.Show(TrackingTabText.Msg(TrackingTabText.MSG_CANNOT_CHECK_EMR), Resources.ResourceMessage.ThongBao);
                    return false;
                }
                if (documents.Count == 0)
                    return true;
                if (XtraMessageBox.Show(TrackingTabText.Msg(TrackingTabText.MSG_SIGNED_DOCUMENT_CONFIRM), Resources.ResourceMessage.ThongBao, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return false;
                isConfirmed = true;

                CommonParam param = new CommonParam();
                bool success;
                WaitingManager.Show();
                try
                {
                    success = this.trackingSheetWorker.DeleteDocuments(documents, param);
                }
                finally
                {
                    WaitingManager.Hide();
                }
                if (!success)
                {
                    MessageManager.Show(this.ParentForm, param, false);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return false;
        }

        private void DeleteTracking(TrackingRowADO row)
        {
            try
            {
                if (!this.CheckTrackingRow(row))
                    return;
                string loginName = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginName() ?? "";
                bool isCreator = String.Equals(loginName.Trim(), (row.Tracking.CREATOR ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
                if (!isCreator && !CheckLoginAdmin.IsAdmin(loginName))
                {
                    XtraMessageBox.Show(TrackingTabText.Msg(TrackingTabText.MSG_NO_PERMISSION), Resources.ResourceMessage.ThongBao);
                    return;
                }

                // sheet with orders: "1" = blocked, "2" = asked (checked before deleting any signed document)
                string checkOption = TrackingSheetWorker.CheckServiceReqWhenDelete;
                bool isConfirmed = false;
                if (row.ServiceReqCodes.Count > 0 && (checkOption == "1" || checkOption == "2"))
                {
                    string codes = String.Join(", ", row.ServiceReqCodes);
                    if (checkOption == "1")
                    {
                        XtraMessageBox.Show(String.Format(TrackingTabText.Msg(TrackingTabText.MSG_HAS_ORDERS_BLOCK), codes), Resources.ResourceMessage.ThongBao);
                        return;
                    }
                    if (XtraMessageBox.Show(String.Format(TrackingTabText.Msg(TrackingTabText.MSG_HAS_ORDERS_CONFIRM), codes), Resources.ResourceMessage.ThongBao, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;
                    isConfirmed = true;
                }

                bool isDocumentConfirmed;
                if (!this.ConfirmDeleteSignedDocuments(row, out isDocumentConfirmed))
                    return;
                isConfirmed = isConfirmed || isDocumentConfirmed;

                // task 57970: always confirmed once before the delete
                if (!isConfirmed && XtraMessageBox.Show(String.Format(TrackingTabText.Msg(TrackingTabText.MSG_CONFIRM_DELETE), row.DateText), Resources.ResourceMessage.ThongBao, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                CommonParam param = new CommonParam();
                bool success;
                WaitingManager.Show();
                try
                {
                    success = this.trackingSheetWorker.DeleteTracking(row.Tracking.ID, param);
                }
                finally
                {
                    WaitingManager.Hide();
                }
                MessageManager.Show(this.ParentForm, param, success);
                HIS.Desktop.Controls.Session.SessionManager.ProcessTokenLost(param);
                if (success)
                    this.RefreshAfterTrackingChanged();
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
        #endregion
    }
}
