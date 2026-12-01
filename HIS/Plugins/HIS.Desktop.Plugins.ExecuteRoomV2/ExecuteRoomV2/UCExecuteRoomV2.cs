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
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using HIS.Desktop.Utility;
using Inventec.Common.Controls.EditorLoader;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Screen "Xu ly yeu cau kham/cls/pttt" by service: one grid row per service of the working room,
    /// for every kind of request (examination, test, imaging, functional exploration, surgery...).
    /// Data: the requests of the room (same scope as HIS.Desktop.Plugins.ExecuteRoom) and their services
    /// from api/HisSereServ/GetViewGpbl, joined on the client (see UCExecuteRoomV2___Data.cs).
    /// </summary>
    public partial class UCExecuteRoomV2 : UserControlBase
    {
        #region Declare
        Inventec.Desktop.Common.Modules.Module currentModule;
        V_HIS_ROOM room = null;

        /// <summary>Rows loaded by the server filter.</summary>
        List<SereServRowADO> listAll = new List<SereServRowADO>();
        /// <summary>Rows after the client filters, sorted. Paging and Excel export work on this list.</summary>
        List<SereServRowADO> listFiltered = new List<SereServRowADO>();
        /// <summary>Rows of the current page (bound to the grid).</summary>
        List<SereServRowADO> currentData = null;

        int rowCount = 0;
        int dataTotal = 0;
        int startPage = 0;
        int limit = 0;

        /// <summary>True while the filter controls are being initialized: blocks the reload events.</summary>
        bool isLoadingControl = true;
        /// <summary>True while the cards and the status combo are synchronized by code.</summary>
        bool isSyncStatusControl = false;
        #endregion

        #region Constructor
        public UCExecuteRoomV2()
        {
            InitializeComponent();
        }

        public UCExecuteRoomV2(Inventec.Desktop.Common.Modules.Module currentModule)
            : base(currentModule)
        {
            InitializeComponent();
            try
            {
                this.currentModule = currentModule;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
        #endregion

        #region Load
        private void UCExecuteRoomV2_Load(object sender, EventArgs e)
        {
            try
            {
                isLoadingControl = true;
                if (room == null && currentModule != null)
                {
                    room = BackendDataWorker.Get<V_HIS_ROOM>().FirstOrDefault(o => o.ID == currentModule.RoomId);
                }
                Inventec.Common.Logging.LogSystem.Info("UCExecuteRoomV2: working room ID = " + GetRoomId()
                    + ", name = " + (room != null ? room.ROOM_NAME : ""));

                HIS.Desktop.Plugins.ExecuteRoomV2.Base.ResourceLangManager.InitResourceLanguageManager();
                SetCaptionByLanguageKey();
                ApplyLayoutSizing();
                EnsureStatusChips();
                InitGridScrollBar();
                FitPagingItem();
                // "Tim" never keeps the focus: no focused frame of the skin around it after a click (Ctrl+F calls the search itself)
                btnSearch.AllowFocus = false;
                InitBottomBar();
                InitPatientCards();
                layoutControl1.SizeChanged += lcgPatientInfo_SizeChanged;
                gridControlSereServ.SizeChanged += gridControlSereServ_SizeChanged;
                InitGridButtonImages();
                SetGridColumnOrder();
                LoadComboTimeType();
                LoadComboStatus();
                LoadComboDepartment();
                LoadComboRoom();
                LoadComboPatientType();
                LoadComboServiceType();
                LoadComboMachine();
                LoadComboGender();
                LoadRequestFilterCombos();
                LoadSecretaryCombo();
                SetDefaultValueControl();
                InitAutoReload();
                InitDepositReqButton();
                InitAddServiceButton();
                InitExamInfo();
                InitControlState();
                // tab row of the bottom right panel (all, documents) before the first row is focused
                FillAddition(null, false);
                InitSecretaryControlState();
                InitCallPatientControl();
                isLoadingControl = false;

                FillDataToGridControl();
                LoadServiceReqCount();
                LoadSereServCount();
                LoadDefaultScreenSaver();
            }
            catch (Exception ex)
            {
                isLoadingControl = false;
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Default values of the filters: today, "not finished", advanced filter hidden.
        /// </summary>
        private void SetDefaultValueControl()
        {
            try
            {
                cboTimeType.EditValue = (long)TimeType.Date;
                dtTimeFrom.DateTime = DateTime.Now;
                dtTimeTo.DateTime = DateTime.Now;
                ApplyTimeMask();
                cboStatus.EditValue = (long)StatusFilter.NotFinished;
                cboDepartment.EditValue = null;
                cboRoom.EditValue = null;
                cboPatientType.EditValue = null;
                cboServiceType.EditValue = null;
                cboMachine.EditValue = null;
                cboGender.EditValue = null;
                txtPatientKey.Text = "";
                txtSearchKey.Text = "";
                SetDefaultRequestFilters();
                SyncCardWithStatus();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        #region Init combo
        private void LoadComboStatic(DevExpress.XtraEditors.GridLookUpEdit combo, List<ComboADO> data, int width)
        {
            List<ColumnInfo> columnInfos = new List<ColumnInfo>();
            columnInfos.Add(new ColumnInfo("name", "", width, 1));
            ControlEditorADO ado = new ControlEditorADO("name", "id", columnInfos, false, width);
            ControlEditorLoader.Load(combo, data, ado);
        }

        private void LoadComboTimeType()
        {
            try
            {
                List<ComboADO> data = new List<ComboADO>();
                data.Add(new ComboADO((long)TimeType.Date, GetLang("TimeType.Date")));
                data.Add(new ComboADO((long)TimeType.Month, GetLang("TimeType.Month")));
                data.Add(new ComboADO((long)TimeType.Range, GetLang("TimeType.Range")));
                LoadComboStatic(cboTimeType, data, 100);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void LoadComboStatus()
        {
            try
            {
                List<ComboADO> data = new List<ComboADO>();
                data.Add(new ComboADO((long)StatusFilter.NotFinished, GetLang("StatusFilter.NotFinished")));
                data.Add(new ComboADO((long)StatusFilter.All, GetLang("StatusFilter.All")));
                data.Add(new ComboADO((long)StatusFilter.Wait, GetLang("Status.Wait")));
                data.Add(new ComboADO((long)StatusFilter.Doing, GetLang("Status.Doing")));
                data.Add(new ComboADO((long)StatusFilter.Done, GetLang("Status.Done")));
                data.Add(new ComboADO((long)StatusFilter.MissCall, GetLang("StatusFilter.MissCall")));
                LoadComboStatic(cboStatus, data, 130);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void LoadComboDepartment()
        {
            try
            {
                List<HIS_DEPARTMENT> data = BackendDataWorker.Get<HIS_DEPARTMENT>()
                    .Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                    .OrderBy(o => o.DEPARTMENT_NAME).ToList();
                List<ColumnInfo> columnInfos = new List<ColumnInfo>();
                columnInfos.Add(new ColumnInfo("DEPARTMENT_CODE", GetLang("Combo.Code"), 80, 1));
                columnInfos.Add(new ColumnInfo("DEPARTMENT_NAME", GetLang("Combo.Name"), 220, 2));
                ControlEditorLoader.Load(cboDepartment, data, new ControlEditorADO("DEPARTMENT_NAME", "ID", columnInfos, true, 300));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void LoadComboRoom()
        {
            try
            {
                List<V_HIS_ROOM> data = BackendDataWorker.Get<V_HIS_ROOM>()
                    .Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                    .OrderBy(o => o.ROOM_NAME).ToList();
                List<ColumnInfo> columnInfos = new List<ColumnInfo>();
                columnInfos.Add(new ColumnInfo("ROOM_CODE", GetLang("Combo.Code"), 80, 1));
                columnInfos.Add(new ColumnInfo("ROOM_NAME", GetLang("Combo.Name"), 220, 2));
                ControlEditorLoader.Load(cboRoom, data, new ControlEditorADO("ROOM_NAME", "ID", columnInfos, true, 300));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void LoadComboPatientType()
        {
            try
            {
                List<HIS_PATIENT_TYPE> data = BackendDataWorker.Get<HIS_PATIENT_TYPE>()
                    .Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                    .OrderBy(o => o.PATIENT_TYPE_NAME).ToList();
                List<ColumnInfo> columnInfos = new List<ColumnInfo>();
                columnInfos.Add(new ColumnInfo("PATIENT_TYPE_CODE", GetLang("Combo.Code"), 80, 1));
                columnInfos.Add(new ColumnInfo("PATIENT_TYPE_NAME", GetLang("Combo.Name"), 180, 2));
                ControlEditorLoader.Load(cboPatientType, data, new ControlEditorADO("PATIENT_TYPE_NAME", "ID", columnInfos, true, 260));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void LoadComboServiceType()
        {
            try
            {
                List<HIS_SERVICE_TYPE> data = BackendDataWorker.Get<HIS_SERVICE_TYPE>()
                    .Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                    .OrderBy(o => o.SERVICE_TYPE_NAME).ToList();
                List<ColumnInfo> columnInfos = new List<ColumnInfo>();
                columnInfos.Add(new ColumnInfo("SERVICE_TYPE_CODE", GetLang("Combo.Code"), 80, 1));
                columnInfos.Add(new ColumnInfo("SERVICE_TYPE_NAME", GetLang("Combo.Name"), 200, 2));
                ControlEditorLoader.Load(cboServiceType, data, new ControlEditorADO("SERVICE_TYPE_NAME", "ID", columnInfos, true, 280));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Machines of the working room (HIS_MACHINE.ROOM_IDS contains the room), all machines when none is configured.
        /// </summary>
        private void LoadComboMachine()
        {
            try
            {
                string roomKey = "," + GetRoomId() + ",";
                List<HIS_MACHINE> all = BackendDataWorker.Get<HIS_MACHINE>()
                    .Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE).ToList();
                List<HIS_MACHINE> data = all.Where(o => !String.IsNullOrEmpty(o.ROOM_IDS) && ("," + o.ROOM_IDS + ",").Contains(roomKey)).ToList();
                if (data.Count == 0) data = all;
                data = data.OrderBy(o => o.MACHINE_NAME).ToList();
                List<ColumnInfo> columnInfos = new List<ColumnInfo>();
                columnInfos.Add(new ColumnInfo("MACHINE_CODE", GetLang("Combo.Code"), 80, 1));
                columnInfos.Add(new ColumnInfo("MACHINE_NAME", GetLang("Combo.Name"), 200, 2));
                ControlEditorLoader.Load(cboMachine, data, new ControlEditorADO("MACHINE_NAME", "ID", columnInfos, true, 280));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void LoadComboGender()
        {
            try
            {
                List<HIS_GENDER> data = BackendDataWorker.Get<HIS_GENDER>().OrderBy(o => o.ID).ToList();
                List<ColumnInfo> columnInfos = new List<ColumnInfo>();
                columnInfos.Add(new ColumnInfo("GENDER_NAME", GetLang("Combo.Name"), 120, 1));
                ControlEditorLoader.Load(cboGender, data, new ControlEditorADO("GENDER_NAME", "GENDER_NAME", columnInfos, false, 120));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        #region Filter events
        private long? GetComboValue(DevExpress.XtraEditors.GridLookUpEdit combo)
        {
            try
            {
                if (combo == null || combo.EditValue == null) return null;
                long value;
                if (long.TryParse(combo.EditValue.ToString(), out value) && value > 0)
                {
                    return value;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return null;
        }

        private TimeType GetTimeType()
        {
            long? value = GetComboValue(cboTimeType);
            return value.HasValue ? (TimeType)value.Value : TimeType.Date;
        }

        private StatusFilter GetStatusFilter()
        {
            long? value = GetComboValue(cboStatus);
            return value.HasValue ? (StatusFilter)value.Value : StatusFilter.NotFinished;
        }

        /// <summary>
        /// Edit mask of the date boxes by time type; the "to" box is only used for a date range.
        /// </summary>
        private void ApplyTimeMask()
        {
            try
            {
                TimeType timeType = GetTimeType();
                dtTimeFrom.Properties.Mask.EditMask = (timeType == TimeType.Month) ? "MM/yyyy" : "dd/MM/yyyy";
                dtTimeFrom.Properties.Mask.UseMaskAsDisplayFormat = true;
                // date / month: the date box has arrow buttons to step back / forward; date range: two date boxes
                bool isRange = (timeType == TimeType.Range);
                foreach (DevExpress.XtraEditors.Controls.EditorButton button in dtTimeFrom.Properties.Buttons)
                {
                    if (button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Left || button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Right)
                    {
                        button.Visible = !isRange;
                    }
                }
                lciDtTimeTo.Visibility = isRange ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                AlignFilterColumns();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void cboTimeType_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                ApplyTimeMask();
                if (isLoadingControl) return;
                FillDataToGridControl();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Step the date (or month) backward / forward and reload.
        /// </summary>
        private void StepTime(int step)
        {
            try
            {
                DateTime current = dtTimeFrom.DateTime == DateTime.MinValue ? DateTime.Now : dtTimeFrom.DateTime;
                bool old = isLoadingControl;
                isLoadingControl = true;
                dtTimeFrom.DateTime = (GetTimeType() == TimeType.Month) ? current.AddMonths(step) : current.AddDays(step);
                isLoadingControl = old;
                FillDataToGridControl();
            }
            catch (Exception ex)
            {
                isLoadingControl = false;
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Arrow buttons of the date box: step one day (or one month) back / forward.
        /// </summary>
        private void dtTimeFrom_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            try
            {
                if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Left) StepTime(-1);
                else if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Right) StepTime(1);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// A server filter changed: load the list again.
        /// </summary>
        private void cboFilter_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (isLoadingControl) return;
                FillDataToGridControl();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// A client filter changed (machine, secretary, gender): filter the loaded list.
        /// </summary>
        private void cboLocalFilter_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (isLoadingControl) return;
                ApplyLocalFilter();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void cboStatus_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (isSyncStatusControl) return;
                SyncCardWithStatus();
                if (isLoadingControl) return;
                ApplyLocalFilter();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void cboFilter_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            try
            {
                if (e.Button != null && e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)
                {
                    DevExpress.XtraEditors.GridLookUpEdit combo = sender as DevExpress.XtraEditors.GridLookUpEdit;
                    if (combo != null)
                    {
                        combo.EditValue = null;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void txtFilter_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    FillDataToGridControl();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                FillDataToGridControl();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// "Lam moi": put the filters back to the defaults and load again.
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                isLoadingControl = true;
                SetDefaultValueControl();
                isLoadingControl = false;
                FillDataToGridControl();
                LoadServiceReqCount();
                LoadSereServCount();
            }
            catch (Exception ex)
            {
                isLoadingControl = false;
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// A card was clicked: set the status combo to the status of the card and filter.
        /// </summary>
        private void btnCard_Click(object sender, EventArgs e)
        {
            try
            {
                StatusFilter status = StatusFilter.All;
                if (sender == btnCardNotFinished) status = StatusFilter.NotFinished;
                else if (sender == btnCardMissCall) status = StatusFilter.MissCall;
                else if (sender == btnCardWait) status = StatusFilter.Wait;
                else if (sender == btnCardDoing) status = StatusFilter.Doing;
                else if (sender == btnCardDone) status = StatusFilter.Done;
                SelectStatus(status);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Set the status combo to the status (from a status button or chip) and filter.</summary>
        private void SelectStatus(StatusFilter status)
        {
            try
            {
                isSyncStatusControl = true;
                cboStatus.EditValue = (long)status;
                isSyncStatusControl = false;
                SyncCardWithStatus();
                ApplyLocalFilter();
            }
            catch (Exception ex)
            {
                isSyncStatusControl = false;
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Check the card that matches the status (the status combo is hidden: the cards are the status filter).
        /// </summary>
        private void SyncCardWithStatus()
        {
            try
            {
                StatusFilter status = GetStatusFilter();
                btnCardAll.Checked = (status == StatusFilter.All);
                btnCardWait.Checked = (status == StatusFilter.Wait);
                btnCardDoing.Checked = (status == StatusFilter.Doing);
                btnCardDone.Checked = (status == StatusFilter.Done);
                btnCardNotFinished.Checked = (status == StatusFilter.NotFinished);
                btnCardMissCall.Checked = (status == StatusFilter.MissCall);
                if (statusChipBar != null) statusChipBar.SetSelected(status);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        #region Grid events
        private void gridViewSereServ_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                DevExpress.XtraGrid.Views.Grid.GridView view = sender as DevExpress.XtraGrid.Views.Grid.GridView;
                Point point = view.GridControl.PointToClient(Control.MousePosition);
                DevExpress.XtraGrid.Views.Grid.ViewInfo.GridHitInfo hit = view.CalcHitInfo(point);
                if (hit == null || !hit.InRow || hit.Column == colCall) return;
                OpenServiceExecuteOfFocusedRow();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void gridViewSereServ_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            try
            {
                InitEnableControl();
                RequestLoadRowDetail();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                ProcessSelectedRow();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        #region Room
        private long GetRoomId()
        {
            return currentModule != null ? currentModule.RoomId : 0;
        }

        private long GetRoomTypeId()
        {
            return currentModule != null ? currentModule.RoomTypeId : 0;
        }
        #endregion
    }
}
