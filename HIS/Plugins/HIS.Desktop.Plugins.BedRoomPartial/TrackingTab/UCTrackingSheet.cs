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
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.BedRoomPartial.TrackingTab
{
    /// <summary>Task 57970: action asked by the treatment sheet grid; handled by UCBedRoomPartial.</summary>
    public enum EnumTrackingSheetAction
    {
        /// <summary>Create a new sheet</summary>
        Create = 1,
        /// <summary>Create a sheet copied from a previous one</summary>
        CopyPrevious = 2,
        /// <summary>Edit the selected sheet</summary>
        Edit = 3,
        /// <summary>Print the sheets</summary>
        Print = 4,
        /// <summary>Digitally sign the sheets</summary>
        Sign = 5,
        /// <summary>Delete the selected sheet</summary>
        Delete = 6
    }

    /// <summary>
    /// Task 57970: "Tờ điều trị" tab of the BedRoom screen, laid out like the web ward-round screen:
    /// toolbar, one row per sheet (date / progress / orders with kind labels / actions on the selected row), footer.
    /// Pure UI: data comes from SetRows, actions and reloads are raised as events.
    /// </summary>
    public partial class UCTrackingSheet : UserControl
    {
        #region Declare
        const int CELL_PADDING = 6;
        const int LINE_GAP = 2;
        const int BADGE_PADDING_X = 6;
        const int BADGE_PADDING_Y = 1;
        const int ACTION_BUTTON_HEIGHT = 20;
        const int ACTION_BUTTON_GAP = 4;
        const int DEFAULT_DAY_RANGE = 7;

        static readonly Color ColorPrimary = Color.FromArgb(37, 99, 235);
        static readonly Color ColorSelectedBack = Color.FromArgb(238, 244, 255);
        static readonly Color ColorText = Color.FromArgb(17, 24, 39);
        static readonly Color ColorMuted = Color.FromArgb(107, 114, 128);
        static readonly Color ColorDimmed = Color.FromArgb(156, 163, 175);
        static readonly Color ColorDanger = Color.FromArgb(220, 38, 38);
        static readonly Color ColorBorder = Color.FromArgb(209, 213, 219);

        List<TrackingRowADO> allRows = new List<TrackingRowADO>();
        List<TrackingRowADO> shownRows = new List<TrackingRowADO>();
        string workingDepartmentName;
        bool isSettingFilter;

        /// <summary>Clickable action rectangles of the focused row (cell coordinates of the grid)</summary>
        List<KeyValuePair<Rectangle, EnumTrackingSheetAction>> actionRects = new List<KeyValuePair<Rectangle, EnumTrackingSheetAction>>();

        Font fontBold;
        Font fontSmall;
        #endregion

        /// <summary>Raised by toolbar buttons, row action buttons and double click (edit)</summary>
        public event Action<EnumTrackingSheetAction, TrackingRowADO> ActionRequested;
        /// <summary>Raised when the date range changes: the owner loads the rows again</summary>
        public event Action ReloadRequested;

        public UCTrackingSheet()
        {
            InitializeComponent();
            try
            {
                this.InitStyle();
                this.SetDefaultDateRange();
                this.SetCaptionByLanguageKey();
                this.UpdateFooter();
                this.pnlToolbar.Resize += this.pnlToolbar_Resize;
                this.InitSmoothScroll();
                // wrapped text: row heights depend on the column widths
                this.grdViewTracking.ColumnWidthChanged += (s, e) => this.grdViewTracking.LayoutChanged();
                this.grdTracking.SizeChanged += (s, e) => this.grdViewTracking.LayoutChanged();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        #region Toolbar layout
        const int TOOLBAR_ROW_HEIGHT = 28;
        const int SEARCH_WIDTH_DEFAULT = 200;
        const int SEARCH_WIDTH_MIN = 120;
        bool isToolbarTwoRows;

        private void pnlToolbar_Resize(object sender, EventArgs e)
        {
            this.ArrangeToolbar();
        }

        private static int GetFlowWidth(Control panel, Control excluded)
        {
            int width = 0;
            foreach (Control c in panel.Controls)
            {
                if (c.Visible && c != excluded)
                    width += c.Width + c.Margin.Horizontal;
            }
            return width;
        }

        /// <summary>
        /// Buttons on the left, filters on the right. When the row is too narrow the search box shrinks first,
        /// then the filters move to a second row so no button is hidden under them.
        /// </summary>
        private void ArrangeToolbar()
        {
            try
            {
                int available = this.pnlToolbar.ClientSize.Width - this.pnlToolbar.Padding.Horizontal;
                if (available <= 0)
                    return;
                int buttonsWidth = GetFlowWidth(this.flpButtons, null);
                int filtersFixedWidth = GetFlowWidth(this.flpFilters, this.txtSearch) + this.txtSearch.Margin.Horizontal;
                int searchRoom = available - buttonsWidth - filtersFixedWidth;
                bool twoRows = searchRoom < SEARCH_WIDTH_MIN;
                int searchWidth = twoRows
                    ? Math.Max(SEARCH_WIDTH_MIN, Math.Min(SEARCH_WIDTH_DEFAULT, available - filtersFixedWidth))
                    : Math.Min(SEARCH_WIDTH_DEFAULT, searchRoom);

                this.pnlToolbar.SuspendLayout();
                try
                {
                    if (this.txtSearch.Width != searchWidth)
                        this.txtSearch.Width = searchWidth;
                    if (twoRows != this.isToolbarTwoRows)
                    {
                        this.isToolbarTwoRows = twoRows;
                        this.flpFilters.AutoSize = !twoRows;
                        this.flpFilters.Dock = twoRows ? DockStyle.Bottom : DockStyle.Right;
                        if (twoRows)
                            this.flpFilters.Height = TOOLBAR_ROW_HEIGHT;
                        this.pnlToolbar.Height = this.pnlToolbar.Padding.Vertical + TOOLBAR_ROW_HEIGHT * (twoRows ? 2 : 1);
                    }
                }
                finally
                {
                    this.pnlToolbar.ResumeLayout(true);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        #region Public
        /// <summary>Selected date range as yyyyMMddHHmmss (from 00:00:00, to 23:59:59)</summary>
        public void GetTimeRange(out long timeFrom, out long timeTo)
        {
            timeFrom = 0;
            timeTo = 0;
            try
            {
                if (this.dteFrom.EditValue != null)
                    timeFrom = Int64.Parse(this.dteFrom.DateTime.ToString("yyyyMMdd") + "000000");
                if (this.dteTo.EditValue != null)
                    timeTo = Int64.Parse(this.dteTo.DateTime.ToString("yyyyMMdd") + "235959");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Department of the working room, selected by default in the department filter</summary>
        public void SetWorkingDepartment(string departmentName)
        {
            this.workingDepartmentName = departmentName;
        }

        /// <summary>Shows the rows (null = clear); keeps the selected sheet when it is still there</summary>
        public void SetRows(List<TrackingRowADO> rows)
        {
            try
            {
                long focusedId = this.FocusedRow != null ? this.FocusedRow.Tracking.ID : 0;
                this.allRows = rows ?? new List<TrackingRowADO>();
                this.FillDepartmentFilter();
                this.ApplyFilter(focusedId);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Back to the default date range of a new patient (does not raise ReloadRequested): the week up to the newest
        /// sheet (latestTrackingTime, 0 = today) through today, so a patient without recent sheet does not open on an empty grid.
        /// </summary>
        public void ResetFilter(long latestTrackingTime)
        {
            try
            {
                this.isSettingFilter = true;
                this.SetDefaultDateRange();
                DateTime? latest = latestTrackingTime > 0 ? Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(latestTrackingTime) : null;
                if (latest != null && latest.Value.Date < DateTime.Today)
                    this.dteFrom.DateTime = latest.Value.Date.AddDays(-(DEFAULT_DAY_RANGE - 1));
                this.txtSearch.EditValue = null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                this.isSettingFilter = false;
            }
        }

        public TrackingRowADO FocusedRow
        {
            get
            {
                return this.grdViewTracking.GetFocusedRow() as TrackingRowADO;
            }
        }

        public int RowCount
        {
            get { return this.allRows != null ? this.allRows.Count : 0; }
        }

        public void SetCaptionByLanguageKey()
        {
            try
            {
                // the "+" icon is drawn by btnPrimary_Paint
                this.btnCreate.Text = TrackingTabText.Get(TrackingTabText.BTN_CREATE);
                this.txtSearch.Properties.NullValuePrompt = TrackingTabText.Get(TrackingTabText.SEARCH_NULL_TEXT);
                this.grdColDate.Caption = TrackingTabText.Get(TrackingTabText.COL_DATE);
                this.grdColContent.Caption = TrackingTabText.Get(TrackingTabText.COL_CONTENT);
                this.grdColOrders.Caption = TrackingTabText.Get(TrackingTabText.COL_ORDERS);
                this.grdColAction.Caption = TrackingTabText.Get(TrackingTabText.COL_ACTION);
                this.lblFooterRight.Text = TrackingTabText.Get(TrackingTabText.FOOTER_OTHER_DEPARTMENT);
                this.AutoSizeButtons();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        #region Style
        private void InitStyle()
        {
            try
            {
                Font baseFont = this.grdViewTracking.Appearance.Row.Font ?? this.Font;
                this.fontBold = new Font(baseFont, FontStyle.Bold);
                this.fontSmall = new Font(baseFont.FontFamily, Math.Max(7f, baseFont.Size - 0.75f), FontStyle.Regular);

                this.SetFlatButton(this.btnCreate, ColorPrimary, Color.White);
                this.InitPrimaryButtonPaint(this.btnCreate);

                // Rows have different heights (CalcRowHeight): row-based scrolling jumped by whole rows and left a blank
                // area under the last row. Pixel scrolling makes the scroll range the real content height
                // (TrackingGridView allows it together with CalcRowHeight).
                this.grdViewTracking.OptionsBehavior.AllowPixelScrolling = DevExpress.Utils.DefaultBoolean.True;

                this.grdViewTracking.Appearance.HeaderPanel.Font = this.fontBold;
                this.grdViewTracking.Appearance.HeaderPanel.ForeColor = ColorMuted;
                this.grdViewTracking.Appearance.HeaderPanel.Options.UseFont = true;
                this.grdViewTracking.Appearance.HeaderPanel.Options.UseForeColor = true;

                this.lblFooterLeft.Appearance.ForeColor = ColorMuted;
                this.lblFooterRight.Appearance.ForeColor = ColorMuted;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void SetFlatButton(SimpleButton button, Color back, Color fore)
        {
            button.LookAndFeel.UseDefaultLookAndFeel = false;
            button.LookAndFeel.Style = LookAndFeelStyle.Flat;
            button.Appearance.BackColor = back;
            button.Appearance.ForeColor = fore;
            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseForeColor = true;
        }

        /// <summary>
        /// Fits "Tạo tờ điều trị" to its (translated) text. It is the only toolbar button:
        /// edit / copy / print / delete are on the focused row (column "Thao tác").
        /// </summary>
        private void AutoSizeButtons()
        {
            // custom painted: plus icon + bold caption
            Size boldSize = TextRenderer.MeasureText(this.btnCreate.Text ?? "", this.fontBold ?? this.btnCreate.Font);
            this.btnCreate.Width = PRIMARY_BUTTON_PADDING * 2 + PRIMARY_BUTTON_ICON + PRIMARY_BUTTON_GAP + boldSize.Width;
        }

        #region Primary button paint
        const int PRIMARY_BUTTON_PADDING = 12;
        const int PRIMARY_BUTTON_ICON = 9;
        const int PRIMARY_BUTTON_GAP = 7;
        const int PRIMARY_BUTTON_RADIUS = 4;
        static readonly Color ColorPrimaryHover = Color.FromArgb(29, 78, 216);
        static readonly Color ColorPrimaryPressed = Color.FromArgb(30, 64, 175);
        static readonly Color ColorPrimaryDisabled = Color.FromArgb(147, 176, 240);
        bool isPrimaryHover;
        bool isPrimaryPressed;

        /// <summary>Rounded solid blue button with a drawn "+" icon, like the web screen (the flat skin draws a square, cramped button).</summary>
        private void InitPrimaryButtonPaint(SimpleButton button)
        {
            try
            {
                button.Paint += this.btnPrimary_Paint;
                button.MouseEnter += (s, e) => { this.isPrimaryHover = true; button.Invalidate(); };
                button.MouseLeave += (s, e) => { this.isPrimaryHover = false; this.isPrimaryPressed = false; button.Invalidate(); };
                button.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { this.isPrimaryPressed = true; button.Invalidate(); } };
                button.MouseUp += (s, e) => { this.isPrimaryPressed = false; button.Invalidate(); };
                button.EnabledChanged += (s, e) => button.Invalidate();
                button.Cursor = Cursors.Hand;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void btnPrimary_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                SimpleButton button = sender as SimpleButton;
                if (button == null)
                    return;
                Graphics g = e.Graphics;
                Rectangle bounds = button.ClientRectangle;
                Color parentBack = button.Parent != null ? button.Parent.BackColor : SystemColors.Control;
                using (SolidBrush parentBrush = new SolidBrush(parentBack))
                    g.FillRectangle(parentBrush, bounds);

                Color back = !button.Enabled ? ColorPrimaryDisabled
                    : this.isPrimaryPressed ? ColorPrimaryPressed
                    : this.isPrimaryHover ? ColorPrimaryHover
                    : ColorPrimary;

                System.Drawing.Drawing2D.SmoothingMode oldMode = g.SmoothingMode;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                Rectangle body = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
                using (System.Drawing.Drawing2D.GraphicsPath path = this.RoundedRect(body, PRIMARY_BUTTON_RADIUS))
                using (SolidBrush brush = new SolidBrush(back))
                    g.FillPath(brush, path);

                // "+" icon
                int iconX = bounds.X + PRIMARY_BUTTON_PADDING;
                int iconY = bounds.Y + (bounds.Height - PRIMARY_BUTTON_ICON) / 2;
                using (Pen pen = new Pen(Color.White, 2f))
                {
                    pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                    float mid = PRIMARY_BUTTON_ICON / 2f;
                    g.DrawLine(pen, iconX + mid, iconY + 1, iconX + mid, iconY + PRIMARY_BUTTON_ICON - 1);
                    g.DrawLine(pen, iconX + 1, iconY + mid, iconX + PRIMARY_BUTTON_ICON - 1, iconY + mid);
                }
                g.SmoothingMode = oldMode;

                Rectangle textRect = new Rectangle(iconX + PRIMARY_BUTTON_ICON + PRIMARY_BUTTON_GAP, bounds.Y,
                    bounds.Right - (iconX + PRIMARY_BUTTON_ICON + PRIMARY_BUTTON_GAP), bounds.Height);
                TextRenderer.DrawText(g, button.Text ?? "", this.fontBold ?? button.Font, textRect, Color.White,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        private void SetDefaultDateRange()
        {
            DateTime today = DateTime.Today;
            this.dteTo.DateTime = today;
            this.dteFrom.DateTime = today.AddDays(-(DEFAULT_DAY_RANGE - 1));
        }
        #endregion

        #region Filter
        private void FillDepartmentFilter()
        {
            try
            {
                this.isSettingFilter = true;
                string selected = this.cboDepartment.SelectedItem as string;
                string all = TrackingTabText.Get(TrackingTabText.DEPARTMENT_ALL);
                List<string> departments = this.allRows.Select(o => o.Tracking.DEPARTMENT_NAME).Where(o => !String.IsNullOrWhiteSpace(o)).Distinct().OrderBy(o => o).ToList();

                this.cboDepartment.Properties.Items.BeginUpdate();
                try
                {
                    this.cboDepartment.Properties.Items.Clear();
                    this.cboDepartment.Properties.Items.Add(all);
                    foreach (string department in departments)
                        this.cboDepartment.Properties.Items.Add(this.DepartmentItemText(department));
                }
                finally
                {
                    this.cboDepartment.Properties.Items.EndUpdate();
                }

                string wanted = selected;
                if (String.IsNullOrEmpty(wanted) || !this.cboDepartment.Properties.Items.Contains(wanted))
                    wanted = !String.IsNullOrWhiteSpace(this.workingDepartmentName) && departments.Contains(this.workingDepartmentName)
                        ? this.DepartmentItemText(this.workingDepartmentName)
                        : all;
                this.cboDepartment.SelectedItem = wanted;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                this.isSettingFilter = false;
            }
        }

        private string DepartmentItemText(string departmentName)
        {
            return String.Format(TrackingTabText.Get(TrackingTabText.DEPARTMENT_PREFIX), departmentName);
        }

        /// <summary>Department + search box filter on the loaded rows (no server call)</summary>
        private void ApplyFilter(long focusedTrackingId)
        {
            try
            {
                string keyword = (this.txtSearch.Text ?? "").Trim();
                string keywordUnsign = keyword.Length > 0 ? Inventec.Common.String.Convert.UnSignVNese(keyword).ToLower() : "";
                string departmentItem = this.cboDepartment.SelectedItem as string;
                string all = TrackingTabText.Get(TrackingTabText.DEPARTMENT_ALL);

                IEnumerable<TrackingRowADO> query = this.allRows;
                if (!String.IsNullOrEmpty(departmentItem) && departmentItem != all)
                    query = query.Where(o => this.DepartmentItemText(o.Tracking.DEPARTMENT_NAME) == departmentItem);
                if (keywordUnsign.Length > 0)
                    query = query.Where(o => (o.SearchText ?? "").Contains(keywordUnsign));
                this.shownRows = query.ToList();

                this.grdViewTracking.BeginUpdate();
                try
                {
                    this.grdTracking.DataSource = null;
                    this.grdTracking.DataSource = this.shownRows;
                }
                finally
                {
                    this.grdViewTracking.EndUpdate();
                }

                int index = focusedTrackingId > 0 ? this.shownRows.FindIndex(o => o.Tracking.ID == focusedTrackingId) : -1;
                this.grdViewTracking.FocusedRowHandle = index >= 0 ? this.grdViewTracking.GetRowHandle(index) : (this.shownRows.Count > 0 ? 0 : GridControl_InvalidRowHandle);
                this.grdViewTracking.LayoutChanged();
                this.UpdateFooter();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        const int GridControl_InvalidRowHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle;

        private void UpdateFooter()
        {
            try
            {
                int notSigned = this.allRows.Count(o => o.SignState == EnumTrackingSignState.NotSigned);
                this.lblFooterLeft.Text = String.Format(TrackingTabText.Get(TrackingTabText.FOOTER_SUMMARY), this.allRows.Count, notSigned)
                    + "     " + TrackingTabText.Get(TrackingTabText.FOOTER_HINT);
                this.lblFooterRight.Visible = this.allRows.Any(o => o.IsOtherDepartment);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void txtSearch_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.isSettingFilter)
                    return;
                this.ApplyFilter(this.FocusedRow != null ? this.FocusedRow.Tracking.ID : 0);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.isSettingFilter)
                    return;
                this.ApplyFilter(this.FocusedRow != null ? this.FocusedRow.Tracking.ID : 0);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void dteRange_Closed(object sender, DevExpress.XtraEditors.Controls.ClosedEventArgs e)
        {
            this.RaiseReloadWhenRangeValid();
        }

        private void dteRange_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                this.RaiseReloadWhenRangeValid();
        }

        private void RaiseReloadWhenRangeValid()
        {
            try
            {
                if (this.isSettingFilter)
                    return;
                if (this.dteFrom.EditValue != null && this.dteTo.EditValue != null && this.dteFrom.DateTime.Date > this.dteTo.DateTime.Date)
                {
                    this.isSettingFilter = true;
                    DateTime from = this.dteFrom.DateTime;
                    this.dteFrom.DateTime = this.dteTo.DateTime;
                    this.dteTo.DateTime = from;
                    this.isSettingFilter = false;
                }
                if (this.ReloadRequested != null)
                    this.ReloadRequested();
            }
            catch (Exception ex)
            {
                this.isSettingFilter = false;
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        #region Toolbar
        private void RaiseAction(EnumTrackingSheetAction action)
        {
            try
            {
                if (this.ActionRequested != null)
                    this.ActionRequested(action, this.FocusedRow);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void btnCreate_Click(object sender, EventArgs e) { this.RaiseAction(EnumTrackingSheetAction.Create); }
        #endregion

        #region Grid events
        private void grdViewTracking_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            try
            {
                this.actionRects.Clear();
                // the focused row is taller (action buttons): heights must be computed again
                this.grdViewTracking.LayoutChanged();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void grdViewTracking_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                GridHitInfo hit = this.grdViewTracking.CalcHitInfo(this.grdTracking.PointToClient(Control.MousePosition));
                if (hit.InRowCell && hit.Column != this.grdColAction && this.FocusedRow != null && !this.FocusedRow.IsOtherDepartment)
                    this.RaiseAction(EnumTrackingSheetAction.Edit);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void grdViewTracking_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                if (e.Button != MouseButtons.Left)
                    return;
                GridHitInfo hit = this.grdViewTracking.CalcHitInfo(e.Location);
                if (!hit.InRowCell || hit.Column != this.grdColAction || hit.RowHandle != this.grdViewTracking.FocusedRowHandle)
                    return;
                foreach (KeyValuePair<Rectangle, EnumTrackingSheetAction> item in this.actionRects)
                {
                    if (item.Key.Contains(e.Location))
                    {
                        this.RaiseAction(item.Value);
                        DevExpress.Utils.DXMouseEventArgs.GetMouseArgs(e).Handled = true;
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void grdViewTracking_MouseMove(object sender, MouseEventArgs e)
        {
            try
            {
                bool overAction = this.actionRects.Any(o => o.Key.Contains(e.Location));
                this.grdTracking.Cursor = overAction ? Cursors.Hand : Cursors.Default;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void grdViewTracking_CustomDrawEmptyForeground(object sender, CustomDrawEventArgs e)
        {
            try
            {
                string text = TrackingTabText.Get(TrackingTabText.EMPTY_TEXT);
                TextRenderer.DrawText(e.Cache.Graphics, text, this.Font, e.Bounds, ColorMuted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                e.Handled = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        #region Row height
        private void grdViewTracking_CalcRowHeight(object sender, RowHeightEventArgs e)
        {
            try
            {
                TrackingRowADO row = this.grdViewTracking.GetRow(e.RowHandle) as TrackingRowADO;
                if (row == null)
                    return;
                int height = Math.Max(this.MeasureDateCell(row), Math.Max(this.MeasureContentCell(row), this.MeasureOrdersCell(row)));
                if (e.RowHandle == this.grdViewTracking.FocusedRowHandle)
                    height = Math.Max(height, CELL_PADDING * 2 + 4 * ACTION_BUTTON_HEIGHT + 3 * ACTION_BUTTON_GAP);
                e.RowHeight = Math.Max(e.RowHeight, height);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private int LineHeight(Font font)
        {
            return TextRenderer.MeasureText("Ág", font).Height;
        }

        private int MeasureDateCell(TrackingRowADO row)
        {
            int height = CELL_PADDING + this.LineHeight(this.fontBold) + LINE_GAP;
            height += row.InfoLines.Count * (this.LineHeight(this.fontSmall) + LINE_GAP);
            height += this.LineHeight(this.fontSmall) + BADGE_PADDING_Y * 2 + 4;
            return height + CELL_PADDING;
        }

        // Progress and orders are wrapped, never cut ("…"): the row height is computed from the wrapped text.
        // Measure and draw use the same widths (from the column, not the cell bounds) so the text always fits.
        const TextFormatFlags WRAP_FLAGS = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix;
        /// <summary>Pixels kept free on the right when measuring, so drawing never wraps more than measured</summary>
        const int TEXT_SAFETY = 2;
        /// <summary>Extra space before each order group but the first (lines are sorted by kind)</summary>
        const int ORDER_GROUP_GAP = 6;
        /// <summary>Space between a kind header and the first line of its group</summary>
        const int ORDER_HEADER_GAP = 3;
        /// <summary>Left indent of the order lines under their kind label</summary>
        const int ORDER_LINE_INDENT = 12;

        /// <summary>True for the first line of a kind group (the header is drawn above it)</summary>
        private static bool IsOrderGroupStart(TrackingOrderLineADO previous, TrackingOrderLineADO line)
        {
            return previous == null || previous.Kind != line.Kind;
        }

        private int ContentTextWidth()
        {
            return Math.Max(20, this.grdColContent.VisibleWidth - CELL_PADDING * 2 - TEXT_SAFETY);
        }

        /// <summary>Order lines use the whole column width: the kind label is a header line above its group</summary>
        private int OrderTextWidth()
        {
            return Math.Max(20, this.grdColOrders.VisibleWidth - CELL_PADDING * 2 - ORDER_LINE_INDENT - TEXT_SAFETY);
        }

        /// <summary>Height of the kind header ("Thuốc", "CLS"...) above a group, gap under it included</summary>
        private int OrderGroupHeaderHeight()
        {
            return this.LineHeight(this.fontSmall) + BADGE_PADDING_Y * 2 + ORDER_HEADER_GAP;
        }

        private int MeasureWrapped(string text, int width)
        {
            return TextRenderer.MeasureText(String.IsNullOrEmpty(text) ? " " : text, this.Font, new Size(width, Int32.MaxValue), WRAP_FLAGS).Height;
        }

        /// <summary>Height of one order line (more than one text line when it wraps)</summary>
        private int OrderLineHeight(TrackingOrderLineADO line, int textWidth)
        {
            return Math.Max(this.LineHeight(this.Font), this.MeasureWrapped(line.Text, textWidth));
        }

        private int MeasureContentCell(TrackingRowADO row)
        {
            return CELL_PADDING * 2 + this.MeasureWrapped(row.Content, this.ContentTextWidth());
        }

        private int MeasureOrdersCell(TrackingRowADO row)
        {
            int textWidth = this.OrderTextWidth();
            int height = 0;
            TrackingOrderLineADO previous = null;
            foreach (TrackingOrderLineADO line in row.OrderLines)
            {
                if (IsOrderGroupStart(previous, line))
                {
                    if (previous != null)
                        height += ORDER_GROUP_GAP;
                    height += this.OrderGroupHeaderHeight();
                }
                height += this.OrderLineHeight(line, textWidth) + LINE_GAP;
                previous = line;
            }
            if (height == 0)
                height = this.LineHeight(this.Font) + BADGE_PADDING_Y * 2;
            return CELL_PADDING * 2 + height;
        }
        #endregion

        #region Draw
        private void grdViewTracking_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
        {
            try
            {
                TrackingRowADO row = this.grdViewTracking.GetRow(e.RowHandle) as TrackingRowADO;
                if (row == null)
                    return;
                bool isFocused = e.RowHandle == this.grdViewTracking.FocusedRowHandle;
                Graphics g = e.Cache.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (SolidBrush back = new SolidBrush(isFocused ? ColorSelectedBack : Color.White))
                    g.FillRectangle(back, e.Bounds);
                if (isFocused && e.Column == this.grdColDate)
                {
                    using (SolidBrush bar = new SolidBrush(ColorPrimary))
                        g.FillRectangle(bar, new Rectangle(e.Bounds.X, e.Bounds.Y, 3, e.Bounds.Height));
                }

                if (e.Column == this.grdColDate)
                    this.DrawDateCell(g, e.Bounds, row);
                else if (e.Column == this.grdColContent)
                    this.DrawContentCell(g, e.Bounds, row);
                else if (e.Column == this.grdColOrders)
                    this.DrawOrdersCell(g, e.Bounds, row);
                else if (e.Column == this.grdColAction)
                    this.DrawActionCell(g, e.Bounds, row, isFocused);
                e.Handled = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void DrawDateCell(Graphics g, Rectangle bounds, TrackingRowADO row)
        {
            int x = bounds.X + CELL_PADDING + 2;
            int y = bounds.Y + CELL_PADDING;
            int width = bounds.Width - CELL_PADDING * 2 - 2;
            Color main = row.IsOtherDepartment ? ColorDimmed : ColorText;
            Color muted = row.IsOtherDepartment ? ColorDimmed : ColorMuted;

            int lineBold = this.LineHeight(this.fontBold);
            TextRenderer.DrawText(g, row.DateText ?? "", this.fontBold, new Rectangle(x, y, width, lineBold), main, TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            y += lineBold + LINE_GAP;

            int lineSmall = this.LineHeight(this.fontSmall);
            foreach (string line in row.InfoLines)
            {
                TextRenderer.DrawText(g, line, this.fontSmall, new Rectangle(x, y, width, lineSmall), muted, TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                y += lineSmall + LINE_GAP;
            }

            Color badgeBack, badgeFore;
            this.GetSignColors(row.SignState, out badgeBack, out badgeFore);
            if (row.IsOtherDepartment)
                badgeFore = ColorDimmed;
            this.DrawBadge(g, x, y + 2, row.SignText ?? "", this.fontSmall, badgeBack, badgeFore, 0);
        }

        private void DrawContentCell(Graphics g, Rectangle bounds, TrackingRowADO row)
        {
            Rectangle rect = new Rectangle(bounds.X + CELL_PADDING, bounds.Y + CELL_PADDING, this.ContentTextWidth() + TEXT_SAFETY, Math.Max(1, bounds.Height - CELL_PADDING));
            TextRenderer.DrawText(g, row.Content ?? "", this.Font, rect, row.IsOtherDepartment ? ColorDimmed : ColorText, WRAP_FLAGS);
        }

        private void DrawOrdersCell(Graphics g, Rectangle bounds, TrackingRowADO row)
        {
            int x = bounds.X + CELL_PADDING;
            int y = bounds.Y + CELL_PADDING;
            int textWidth = this.OrderTextWidth();

            TrackingOrderLineADO previous = null;
            foreach (TrackingOrderLineADO line in row.OrderLines)
            {
                // kind label ("Thuốc", "CLS", "Vật tư"...) once, on its own line above the group
                if (IsOrderGroupStart(previous, line))
                {
                    if (previous != null)
                        y += ORDER_GROUP_GAP;
                    Color back, fore;
                    this.GetKindColors(line.Kind, out back, out fore);
                    if (row.IsOtherDepartment)
                        fore = ColorDimmed;
                    // width fitted to the text (0): the label sits at the left edge, not centered in a fixed box
                    this.DrawBadge(g, x, y, this.KindText(line.Kind), this.fontSmall, back, fore, 0);
                    y += this.OrderGroupHeaderHeight();
                }
                previous = line;
                int lineHeight = this.OrderLineHeight(line, textWidth);
                // order lines are indented under their kind label
                Rectangle textRect = new Rectangle(x + ORDER_LINE_INDENT, y, textWidth + TEXT_SAFETY, lineHeight);
                TextRenderer.DrawText(g, line.Text ?? "", this.Font, textRect, row.IsOtherDepartment ? ColorDimmed : ColorText, WRAP_FLAGS);
                y += lineHeight + LINE_GAP;
            }
        }

        private void DrawActionCell(Graphics g, Rectangle bounds, TrackingRowADO row, bool isFocused)
        {
            if (!isFocused)
            {
                Rectangle hint = new Rectangle(bounds.X + 4, bounds.Y + CELL_PADDING, bounds.Width - 8, bounds.Height - CELL_PADDING * 2);
                TextRenderer.DrawText(g, TrackingTabText.Get(TrackingTabText.ACTION_HINT), this.fontSmall, hint, ColorDimmed, TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                return;
            }

            this.actionRects.Clear();
            int x = bounds.X + 6;
            int width = bounds.Width - 12;
            int y = bounds.Y + CELL_PADDING;
            bool canChange = !row.IsOtherDepartment;

            this.DrawActionButton(g, new Rectangle(x, y, width, ACTION_BUTTON_HEIGHT), TrackingTabText.Get(TrackingTabText.ACTION_EDIT), EnumTrackingSheetAction.Edit, canChange, true, ColorPrimary);
            y += ACTION_BUTTON_HEIGHT + ACTION_BUTTON_GAP;
            this.DrawActionButton(g, new Rectangle(x, y, width, ACTION_BUTTON_HEIGHT), TrackingTabText.Get(TrackingTabText.ACTION_COPY), EnumTrackingSheetAction.CopyPrevious, true, false, ColorText);
            y += ACTION_BUTTON_HEIGHT + ACTION_BUTTON_GAP;
            this.DrawActionButton(g, new Rectangle(x, y, width, ACTION_BUTTON_HEIGHT), TrackingTabText.Get(TrackingTabText.ACTION_PRINT), EnumTrackingSheetAction.Print, true, false, ColorText);
            y += ACTION_BUTTON_HEIGHT + ACTION_BUTTON_GAP;
            this.DrawActionButton(g, new Rectangle(x, y, width, ACTION_BUTTON_HEIGHT), TrackingTabText.Get(TrackingTabText.ACTION_DELETE), EnumTrackingSheetAction.Delete, canChange, false, ColorDanger);
        }

        private void DrawActionButton(Graphics g, Rectangle rect, string text, EnumTrackingSheetAction action, bool enabled, bool isPrimary, Color textColor)
        {
            using (GraphicsPath path = this.RoundedRect(rect, 3))
            {
                if (isPrimary && enabled)
                {
                    using (SolidBrush brush = new SolidBrush(ColorPrimary))
                        g.FillPath(brush, path);
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(Color.White))
                        g.FillPath(brush, path);
                    using (Pen pen = new Pen(ColorBorder))
                        g.DrawPath(pen, path);
                }
            }
            Color fore = !enabled ? ColorDimmed : (isPrimary ? Color.White : textColor);
            TextRenderer.DrawText(g, text, isPrimary ? this.fontBold : this.Font, rect, fore, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            if (enabled)
                this.actionRects.Add(new KeyValuePair<Rectangle, EnumTrackingSheetAction>(rect, action));
        }

        /// <summary>Rounded label; fixedWidth = 0 fits the text</summary>
        private void DrawBadge(Graphics g, int x, int y, string text, Font font, Color back, Color fore, int fixedWidth)
        {
            Size textSize = TextRenderer.MeasureText(text, font);
            int width = fixedWidth > 0 ? fixedWidth : textSize.Width + BADGE_PADDING_X * 2;
            Rectangle rect = new Rectangle(x, y, width, textSize.Height + BADGE_PADDING_Y * 2);
            using (GraphicsPath path = this.RoundedRect(rect, 3))
            using (SolidBrush brush = new SolidBrush(back))
                g.FillPath(brush, path);
            TextRenderer.DrawText(g, text, font, rect, fore, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }


        private GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private string KindText(EnumTrackingOrderKind kind)
        {
            switch (kind)
            {
                case EnumTrackingOrderKind.Procedure: return TrackingTabText.Get(TrackingTabText.KIND_PROCEDURE);
                case EnumTrackingOrderKind.Medicine: return TrackingTabText.Get(TrackingTabText.KIND_MEDICINE);
                case EnumTrackingOrderKind.Subclinical: return TrackingTabText.Get(TrackingTabText.KIND_SUBCLINICAL);
                case EnumTrackingOrderKind.Material: return TrackingTabText.Get(TrackingTabText.KIND_MATERIAL);
                case EnumTrackingOrderKind.Care: return TrackingTabText.Get(TrackingTabText.KIND_CARE);
                default: return TrackingTabText.Get(TrackingTabText.KIND_OTHER);
            }
        }

        private void GetKindColors(EnumTrackingOrderKind kind, out Color back, out Color fore)
        {
            switch (kind)
            {
                case EnumTrackingOrderKind.Procedure: back = Color.FromArgb(220, 252, 231); fore = Color.FromArgb(21, 128, 61); break;
                case EnumTrackingOrderKind.Medicine: back = Color.FromArgb(219, 234, 254); fore = Color.FromArgb(29, 78, 216); break;
                case EnumTrackingOrderKind.Subclinical: back = Color.FromArgb(243, 232, 255); fore = Color.FromArgb(126, 34, 206); break;
                case EnumTrackingOrderKind.Material: back = Color.FromArgb(224, 242, 254); fore = Color.FromArgb(3, 105, 161); break;
                default: back = Color.FromArgb(243, 244, 246); fore = Color.FromArgb(75, 85, 99); break;
            }
        }

        private void GetSignColors(EnumTrackingSignState state, out Color back, out Color fore)
        {
            switch (state)
            {
                case EnumTrackingSignState.Signed: back = Color.FromArgb(220, 252, 231); fore = Color.FromArgb(21, 128, 61); break;
                case EnumTrackingSignState.Waiting: back = Color.FromArgb(254, 243, 199); fore = Color.FromArgb(180, 83, 9); break;
                case EnumTrackingSignState.Rejected: back = Color.FromArgb(254, 226, 226); fore = Color.FromArgb(185, 28, 28); break;
                default: back = Color.FromArgb(255, 237, 213); fore = Color.FromArgb(194, 65, 12); break;
            }
        }
        #endregion
    }
}
