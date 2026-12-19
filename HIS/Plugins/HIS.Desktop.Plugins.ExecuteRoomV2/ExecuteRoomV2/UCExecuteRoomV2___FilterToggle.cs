using DevExpress.XtraLayout;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// "Thu gon / Mo rong" of the filter area: collapsed, only time, patient box and keyword stay (the compact filter).
    /// The mode is kept per machine with the other control states of the screen: empty = automatic (collapsed when the
    /// expanded filter leaves the list fewer than AUTO_COLLAPSE_MIN_GRID_ROWS rows), "1" = always collapsed, "0" = always expanded.
    /// The button sets "1" or "0"; its context menu sets any of the three modes.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private const string FILTER_COLLAPSED_KEY = "FilterCollapsed";
        private const string FILTER_MODE_AUTO = "";
        private const string FILTER_MODE_COLLAPSED = "1";
        private const string FILTER_MODE_EXPANDED = "0";
        /// <summary>Rows of the list the expanded filter must leave visible; with fewer the automatic mode collapses the filter.</summary>
        private const int AUTO_COLLAPSE_MIN_GRID_ROWS = 3;
        /// <summary>Text lines of a usual row of the list (chips of 4-6 lines with their paddings), to estimate its height.</summary>
        private const int GRID_ROW_TEXT_LINES = 8;
        private DevExpress.XtraEditors.SimpleButton btnFilterToggle;
        private LayoutControlItem lciBtnFilterToggle;
        private bool filterCollapsed = false;
        /// <summary>Saved mode: FILTER_MODE_AUTO, FILTER_MODE_COLLAPSED or FILTER_MODE_EXPANDED.</summary>
        private string filterMode = FILTER_MODE_AUTO;
        private ContextMenuStrip filterToggleMenu;
        private ToolStripMenuItem filterModeAutoItem, filterModeCollapsedItem, filterModeExpandedItem;

        /// <summary>Boxes hidden when the filter is collapsed.</summary>
        private LayoutControlItem[] GetCollapsibleFilterItems()
        {
            return new LayoutControlItem[] {
                lciCboService, lciCboDepartment, lciCboRoom, lciCboPatientType, lciCboServiceType, lciCboMachine,
                lciCboGender, lciCboTreatmentType, lciCboKskContract, lciCboSubclinicalPres, lciCboInDebt };
        }

        /// <summary>
        /// Adds the button to the filter group and applies the saved mode. Called in Load after ApplyLayoutSizing,
        /// InitBottomBar and InitControlState.
        /// </summary>
        private void InitFilterToggle()
        {
            try
            {
                if (lciBtnFilterToggle != null) return;
                btnFilterToggle = new DevExpress.XtraEditors.SimpleButton();
                btnFilterToggle.Name = "btnFilterToggle";
                btnFilterToggle.AllowFocus = false;
                btnFilterToggle.Click += btnFilterToggle_Click;
                InitFilterToggleMenu();
                layoutControl1.BeginUpdate();
                try
                {
                    lciBtnFilterToggle = lcgFilter.AddItem(String.Empty, btnFilterToggle);
                    lciBtnFilterToggle.Name = "lciBtnFilterToggle";
                    lciBtnFilterToggle.TextVisible = false;
                    lciBtnFilterToggle.Padding = lciBtnSearch.Padding;
                    lciBtnFilterToggle.SizeConstraintsType = SizeConstraintsType.Custom;
                    lciBtnFilterToggle.MinSize = lciBtnSearch.MinSize;
                    lciBtnFilterToggle.MaxSize = lciBtnSearch.MaxSize;
                }
                finally
                {
                    layoutControl1.EndUpdate();
                }
                // "Mo rong (n)": the number follows the values of the hidden boxes
                foreach (LayoutControlItem item in GetCollapsibleFilterItems())
                {
                    DevExpress.XtraEditors.BaseEdit edit = item.Control as DevExpress.XtraEditors.BaseEdit;
                    if (edit != null) edit.EditValueChanged += collapsibleFilter_EditValueChanged;
                }
                filterMode = FILTER_MODE_AUTO;
                if (currentControlStateRDO != null)
                {
                    var saved = currentControlStateRDO.FirstOrDefault(o => o != null && o.KEY == FILTER_COLLAPSED_KEY);
                    if (saved != null && (saved.VALUE == FILTER_MODE_COLLAPSED || saved.VALUE == FILTER_MODE_EXPANDED)) filterMode = saved.VALUE;
                }
                // the button takes its cell first: the automatic mode reads the rows of the table with it
                filterTableSignature = null;
                ArrangeFilterTable();
                bool collapsed = GetCollapsedOfMode();
                if (collapsed != filterCollapsed)
                {
                    ApplyFilterCollapsed(collapsed);
                }
                else
                {
                    UpdateFilterToggleText();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Context menu of the button: automatic, always collapsed, always expanded.</summary>
        private void InitFilterToggleMenu()
        {
            filterToggleMenu = new ContextMenuStrip();
            filterModeAutoItem = new ToolStripMenuItem(GetLang("UCExecuteRoomV2.btnFilterToggle.Mode.Auto"));
            filterModeAutoItem.Tag = FILTER_MODE_AUTO;
            filterModeCollapsedItem = new ToolStripMenuItem(GetLang("UCExecuteRoomV2.btnFilterToggle.Mode.Collapsed"));
            filterModeCollapsedItem.Tag = FILTER_MODE_COLLAPSED;
            filterModeExpandedItem = new ToolStripMenuItem(GetLang("UCExecuteRoomV2.btnFilterToggle.Mode.Expanded"));
            filterModeExpandedItem.Tag = FILTER_MODE_EXPANDED;
            foreach (ToolStripMenuItem item in new ToolStripMenuItem[] { filterModeAutoItem, filterModeCollapsedItem, filterModeExpandedItem })
            {
                item.Click += filterModeItem_Click;
                filterToggleMenu.Items.Add(item);
            }
            filterToggleMenu.Opening += filterToggleMenu_Opening;
            btnFilterToggle.ContextMenuStrip = filterToggleMenu;
        }

        private void filterToggleMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                filterModeAutoItem.Checked = filterMode == FILTER_MODE_AUTO;
                filterModeCollapsedItem.Checked = filterMode == FILTER_MODE_COLLAPSED;
                filterModeExpandedItem.Checked = filterMode == FILTER_MODE_EXPANDED;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void filterModeItem_Click(object sender, EventArgs e)
        {
            try
            {
                ToolStripMenuItem item = sender as ToolStripMenuItem;
                if (item == null) return;
                SetFilterMode((string)item.Tag);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>The button: the other state, kept as "always" (a click in the automatic mode leaves it).</summary>
        private void btnFilterToggle_Click(object sender, EventArgs e)
        {
            try
            {
                SetFilterMode(filterCollapsed ? FILTER_MODE_EXPANDED : FILTER_MODE_COLLAPSED);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>New mode chosen by the user: saved, then applied.</summary>
        private void SetFilterMode(string mode)
        {
            filterMode = mode ?? FILTER_MODE_AUTO;
            SaveControlState(FILTER_COLLAPSED_KEY, filterMode);
            bool collapsed = GetCollapsedOfMode();
            if (collapsed != filterCollapsed)
            {
                ApplyFilterCollapsed(collapsed);
            }
            else
            {
                UpdateFilterToggleText();
            }
        }

        /// <summary>State of the filter for the mode; the automatic mode keeps the state when the list height is unknown.</summary>
        private bool GetCollapsedOfMode()
        {
            if (filterMode == FILTER_MODE_COLLAPSED) return true;
            if (filterMode == FILTER_MODE_EXPANDED) return false;
            bool? auto = GetAutoCollapsed();
            return auto.HasValue ? auto.Value : filterCollapsed;
        }

        /// <summary>Automatic mode, after a resize of the screen (ArrangeFilterAfterResize): collapse or expand by the list height.</summary>
        private void CheckAutoCollapse()
        {
            try
            {
                if (lciBtnFilterToggle == null || filterMode != FILTER_MODE_AUTO || isLayoutBatch) return;
                bool collapsed = GetCollapsedOfMode();
                if (collapsed != filterCollapsed) ApplyFilterCollapsed(collapsed);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// True when the expanded filter would leave the list fewer than AUTO_COLLAPSE_MIN_GRID_ROWS usual rows, false when
        /// it leaves them and one more filter row (so that a few pixels of resize never switch the state back and forth);
        /// in between, or when the list height is not known yet, the state stays (null when unknown).
        /// </summary>
        private bool? GetAutoCollapsed()
        {
            if (filterRowHeight <= 0 || filterRowCount <= 0 || gridControlSereServ.Height <= 0) return null;
            // list height with the expanded filter: the collapsed filter gives the rows it hides to the list
            int extraRows = filterCollapsed ? Math.Max(0, GetExpandedFilterRowCount() - filterRowCount) : 0;
            int rowsHeight = gridControlSereServ.Height - extraRows * filterRowHeight - GetGridHeaderHeight();
            int needed = AUTO_COLLAPSE_MIN_GRID_ROWS * GetUsualGridRowHeight();
            if (rowsHeight < needed) return true;
            if (rowsHeight >= needed + filterRowHeight) return false;
            return filterCollapsed;
        }

        /// <summary>Rows of the expanded filter table for the width of the screen (same sums as FitPanelToGrid and ArrangeFilterTable).</summary>
        private int GetExpandedFilterRowCount()
        {
            // the list column keeps its width in both states (FitPanelToGrid): the expanded table fits in it
            int listWidth = Math.Max(GetListColumnWidth(), GetFilterTableWidth(1));
            bool isRange = lciDtTimeTo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            int available = listWidth - lcgFilter.Padding.Left - lcgFilter.Padding.Right - FILTER_TABLE_SLACK;
            int firstMin = Math.Max(filterTimeTypeWidth + filterDateFromMin + (isRange ? filterDateToWidth : 0), filterFirstBoxMin);
            int columns = (available - firstMin - GetFilterButtonsWidth()) / Math.Max(filterOtherMin, 1);
            columns = Math.Max(1, Math.Min(FILTER_MAX_COLUMNS, columns));
            HashSet<LayoutControlItem> collapsible = new HashSet<LayoutControlItem>(GetCollapsibleFilterItems());
            int boxes = GetFilterOtherItems().Count(o => o.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Never
                || (filterCollapsed && collapsible.Contains(o)));
            // expanded: time, patient box and service box in the first column
            int firstRows = 3;
            int rows = firstRows;
            while (columns * rows + (rows - firstRows) < boxes) rows++;
            return rows;
        }

        /// <summary>Height of the column headers of the list (estimated from the font before the first paint).</summary>
        private int GetGridHeaderHeight()
        {
            DevExpress.XtraGrid.Views.Grid.ViewInfo.GridViewInfo info = gridViewSereServ.GetViewInfo() as DevExpress.XtraGrid.Views.Grid.ViewInfo.GridViewInfo;
            if (info != null && info.ColumnRowHeight > 0) return info.ColumnRowHeight;
            return Measure("Ág", DevExpress.Utils.AppearanceObject.DefaultFont).Height * 2 + 8;
        }

        /// <summary>
        /// Height of a usual row of the list from the font (the rows grow with their chips, CalcRowHeight): from the code,
        /// not from the rows shown, so that the state does not change with the data.
        /// </summary>
        private int GetUsualGridRowHeight()
        {
            int lineHeight = Measure("Ág", DevExpress.Utils.AppearanceObject.DefaultFont).Height;
            return Math.Max(gridViewSereServ.RowHeight, lineHeight * GRID_ROW_TEXT_LINES);
        }

        /// <summary>
        /// Shows or hides the collapsible boxes. One layout batch (as the Load): the visibility, the filter table, the panel
        /// width and the HardUpdate are calculated once, and the screen is drawn once at the end (each step of its own made
        /// the layout and the list of cards calculate again, the toggle took seconds).
        /// </summary>
        private void ApplyFilterCollapsed(bool collapsed)
        {
            filterCollapsed = collapsed;
            bool ownBatch = !isLayoutBatch;
            bool redrawOff = ownBatch && IsHandleCreated && Visible;
            System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
            layoutTrace = new System.Text.StringBuilder();
            layoutTraceWatch = System.Diagnostics.Stopwatch.StartNew();
            if (redrawOff) SetRedraw(false);
            try
            {
                if (ownBatch) BeginLayoutBatch();
                try
                {
                    foreach (LayoutControlItem item in GetCollapsibleFilterItems())
                    {
                        item.Visibility = collapsed ? DevExpress.XtraLayout.Utils.LayoutVisibility.Never : DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    }
                    LayoutTrace("Visibility");
                    UpdateFilterToggleText();
                    filterTableSignature = null;
                    ArrangeFilterTable();
                    // the list column may change width with the filter (compact or table): the patient panel follows
                    FitPanelToGrid();
                    LayoutTrace("Deferred");
                }
                finally
                {
                    if (ownBatch) EndLayoutBatch();
                }
            }
            finally
            {
                if (redrawOff)
                {
                    SetRedraw(true);
                    Invalidate(true);
                    Update();
                    LayoutTrace("Paint");
                }
            }
            Inventec.Common.Logging.LogSystem.Debug("UCExecuteRoomV2 filter toggle " + (collapsed ? "collapse" : "expand") + ": " + watch.ElapsedMilliseconds + " ms: " + layoutTrace);
            layoutTrace = null;
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        /// <summary>Stops or restarts the drawing of the whole screen (WM_SETREDRAW), so a change of layout shows once.</summary>
        private void SetRedraw(bool on)
        {
            try
            {
                SendMessage(Handle, 0x000B, on ? new IntPtr(1) : IntPtr.Zero, IntPtr.Zero);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void collapsibleFilter_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (filterCollapsed) UpdateFilterToggleText();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// "Thu gon", or "Mo rong" with the number of hidden boxes that still hold a value (they keep filtering);
        /// the tooltip names the mode and the context menu that changes it.
        /// </summary>
        private void UpdateFilterToggleText()
        {
            try
            {
                if (btnFilterToggle == null) return;
                string modeKey = filterMode == FILTER_MODE_COLLAPSED ? "UCExecuteRoomV2.btnFilterToggle.Mode.Collapsed"
                    : (filterMode == FILTER_MODE_EXPANDED ? "UCExecuteRoomV2.btnFilterToggle.Mode.Expanded" : "UCExecuteRoomV2.btnFilterToggle.Mode.Auto");
                string modeHint = FormatLang("UCExecuteRoomV2.btnFilterToggle.ModeHint", GetLang(modeKey));
                if (!filterCollapsed)
                {
                    btnFilterToggle.Text = GetLang("UCExecuteRoomV2.btnFilterToggle.Collapse");
                    btnFilterToggle.ToolTip = JoinToolTip(GetLang("UCExecuteRoomV2.btnFilterToggle.Collapse.ToolTip"), modeHint);
                    return;
                }
                int active = 0;
                foreach (LayoutControlItem item in GetCollapsibleFilterItems())
                {
                    DevExpress.XtraEditors.BaseEdit edit = item.Control as DevExpress.XtraEditors.BaseEdit;
                    if (edit == null) continue;
                    // the service box keeps its checked services in its text, its value may stay empty
                    bool hasValue = (edit.EditValue != null && !String.IsNullOrEmpty(edit.EditValue.ToString()))
                        || (edit == cboService && !String.IsNullOrEmpty(cboService.Text));
                    if (hasValue) active++;
                }
                string text = GetLang("UCExecuteRoomV2.btnFilterToggle.Expand");
                btnFilterToggle.Text = active > 0 ? text + " (" + active + ")" : text;
                btnFilterToggle.ToolTip = JoinToolTip(GetLang("UCExecuteRoomV2.btnFilterToggle.Expand.ToolTip"), modeHint);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private static string JoinToolTip(string text, string hint)
        {
            if (String.IsNullOrEmpty(hint)) return text;
            return String.IsNullOrEmpty(text) ? hint : text + Environment.NewLine + hint;
        }
    }
}
