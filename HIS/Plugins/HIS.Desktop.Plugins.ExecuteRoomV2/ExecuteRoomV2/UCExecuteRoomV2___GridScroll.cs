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
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    public partial class UCExecuteRoomV2
    {
        /// <summary>The list grid and its slim scroll bar, in the item of the grid.</summary>
        private Panel gridHost;
        /// <summary>Slim scroll bar of the list (the grid's own vertical scroll bar is hidden): one step is one row.</summary>
        private ThinScrollBar gridScrollBar;
        private bool isSyncingGridScroll = false;

        /// <summary>Room the slim scroll bar takes at the right of the list: always kept, so that the grid width does not change when it shows.</summary>
        private int GridScrollRoom { get { return gridScrollBar != null ? gridScrollBar.Width : SystemInformation.VerticalScrollBarWidth; } }

        /// <summary>Width of the list area: the grid with its scroll bar.</summary>
        private int GridOuterWidth { get { return gridHost != null ? gridHost.Width : gridControlSereServ.Width; } }

        /// <summary>
        /// The list takes the slim scroll bar of the cards in place of its own: the item of the grid holds a panel with the
        /// grid and the bar at its right; the bar follows the top row of the grid and moves it.
        /// </summary>
        private void InitGridScrollBar()
        {
            try
            {
                if (gridHost != null) return;
                gridHost = new Panel();
                gridHost.BackColor = Color.White;
                // one frame around the grid and its bar (the grid draws none): the bar stays inside the list
                gridHost.Padding = new Padding(1);
                gridHost.Paint += gridHost_Paint;
                gridScrollBar = new ThinScrollBar();
                gridScrollBar.Dock = DockStyle.Right;
                gridScrollBar.BackColor = Color.White;
                gridScrollBar.ValueChanged += gridScrollBar_ValueChanged;
                layoutControl1.BeginUpdate();
                try
                {
                    // assigning Control adds the panel to the layout; the grid then leaves the layout for the panel
                    lciGridControlSereServ.Control = gridHost;
                    layoutControl1.Controls.Remove(gridControlSereServ);
                    gridControlSereServ.Dock = DockStyle.Fill;
                    gridHost.Controls.Add(gridControlSereServ);
                    gridHost.Controls.Add(gridScrollBar);
                    gridControlSereServ.BringToFront();
                }
                finally
                {
                    layoutControl1.EndUpdate();
                }
                gridViewSereServ.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                gridViewSereServ.VertScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Never;
                gridViewSereServ.TopRowChanged += gridViewSereServ_TopRowChanged;
                gridViewSereServ.CustomDrawColumnHeader += gridViewSereServ_CustomDrawColumnHeader;
                gridControlSereServ.Paint += gridControlSereServ_PaintScroll;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// The paging control holds a layout of its own that shows scroll bars when it gets less than its smallest size:
        /// its item is given that size (width and height, with the HIS font), so the paging never scrolls.
        /// </summary>
        private void FitPagingItem()
        {
            try
            {
                DevExpress.XtraLayout.LayoutControl inner = null;
                foreach (Control control in ucPaging1.Controls)
                {
                    inner = control as DevExpress.XtraLayout.LayoutControl;
                    if (inner != null) break;
                }
                if (inner == null) return;
                HidePagingExportButton(inner);
                Size need = inner.Root.MinSize;
                int width = need.Width + lciUcPaging1.Padding.Left + lciUcPaging1.Padding.Right + 2;
                int height = Math.Max(30, need.Height + lciUcPaging1.Padding.Top + lciUcPaging1.Padding.Bottom + 2);
                if (lciUcPaging1.MinSize.Width == width && lciUcPaging1.MinSize.Height == height) return;
                layoutControl1.BeginUpdate();
                try
                {
                    lciUcPaging1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
                    lciUcPaging1.MinSize = new Size(width, height);
                    lciUcPaging1.MaxSize = new Size(0, height);
                }
                finally
                {
                    layoutControl1.EndUpdate();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// The paging has an Excel button of its own (it exports the grid as drawn, the chip columns come out empty):
        /// the screen has its own "Xuat Excel" (ExportRows), so the paging one is hidden. The paging library is not changed.
        /// </summary>
        private void HidePagingExportButton(DevExpress.XtraLayout.LayoutControl inner)
        {
            try
            {
                foreach (DevExpress.XtraLayout.BaseLayoutItem item in inner.Root.Items)
                {
                    DevExpress.XtraLayout.LayoutControlItem controlItem = item as DevExpress.XtraLayout.LayoutControlItem;
                    if (controlItem == null || controlItem.Control == null || controlItem.Control.Name != "btnPrint") continue;
                    if (controlItem.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Never)
                        controlItem.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Background of the column headers: the grey of the chips, no border.</summary>
        private static readonly Color GRID_HEADER_BACK = Color.FromArgb(238, 241, 245);

        /// <summary>
        /// Column headers without borders: the background in the grey of the chips, the caption, then the inner parts the
        /// grid draws itself (check box of the selector column, sort and filter glyphs).
        /// </summary>
        private void gridViewSereServ_CustomDrawColumnHeader(object sender, DevExpress.XtraGrid.Views.Grid.ColumnHeaderCustomDrawEventArgs e)
        {
            try
            {
                e.Cache.FillRectangle(GRID_HEADER_BACK, e.Bounds);
                if (e.Column != null && e.Info != null)
                {
                    if (!String.IsNullOrEmpty(e.Info.Caption))
                        e.Appearance.DrawString(e.Cache, e.Info.Caption, e.Info.CaptionRect);
                    foreach (DevExpress.Utils.Drawing.DrawElementInfo element in e.Info.InnerElements)
                    {
                        if (!element.Visible) continue;
                        DevExpress.Utils.Drawing.ObjectPainter.DrawObject(e.Cache, element.ElementPainter, element.ElementInfo);
                    }
                }
                e.Handled = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Width the row under the list needs: page info, paging, "Xuat Excel".</summary>
        private int PagingRowWidth
        {
            get { return lciLblPageInfo.MinSize.Width + lciUcPaging1.MinSize.Width + lciBtnExportExcel.MinSize.Width + 8; }
        }

        /// <summary>Frame of the list, in the grey of the frames of the screen.</summary>
        private void gridHost_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                using (Pen pen = new Pen(Color.FromArgb(171, 171, 171)))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, gridHost.Width - 1, gridHost.Height - 1);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void gridViewSereServ_TopRowChanged(object sender, EventArgs e)
        {
            SyncGridScrollBar();
        }

        /// <summary>
        /// After a paint the rows shown are known (their heights differ): the bar takes the count and the top row, only when
        /// the row count, the top row or the area of the rows changed since the last time (or a page was loaded).
        /// </summary>
        private void gridControlSereServ_PaintScroll(object sender, PaintEventArgs e)
        {
            try
            {
                GridViewInfo viewInfo = gridViewSereServ.GetViewInfo() as GridViewInfo;
                Rectangle rows = viewInfo != null ? viewInfo.ViewRects.Rows : Rectangle.Empty;
                string state = gridViewSereServ.RowCount + "|" + gridViewSereServ.TopRowIndex + "|" + rows.Top + "|" + rows.Height;
                if (state != gridScrollState)
                {
                    gridScrollState = state;
                    SyncGridScrollBar();
                }
                // the paging writes its page labels after the page is loaded: its smallest size is read again once the
                // grid shows the page, out of the paint (FitPagingItem changes the layout only when the size changed)
                if (isPagingFitRequested && !isPagingFitPending && this.IsHandleCreated)
                {
                    isPagingFitRequested = false;
                    isPagingFitPending = true;
                    this.BeginInvoke(new Action(() => { isPagingFitPending = false; FitPagingItem(); }));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private bool isPagingFitPending = false;
        /// <summary>Set by LoadPage: the paging is fitted once after the page is shown.</summary>
        private bool isPagingFitRequested = false;
        /// <summary>Row count, top row and area of the rows when the bar was last synchronized.</summary>
        private string gridScrollState = null;

        /// <summary>A page was bound: the bar and the paging are fitted again at the next paint.</summary>
        private void RequestGridScrollRefit()
        {
            gridScrollState = null;
            isPagingFitRequested = true;
        }

        /// <summary>Bar values from the grid: rows 0..RowCount-1, one page is the rows fully shown, the value is the top row.</summary>
        private void SyncGridScrollBar()
        {
            if (gridScrollBar == null || isSyncingGridScroll) return;
            isSyncingGridScroll = true;
            try
            {
                int rowCount = gridViewSereServ.RowCount;
                int shown = Math.Max(1, CountFullyShownRows());
                gridScrollBar.Minimum = 0;
                gridScrollBar.Maximum = Math.Max(0, rowCount - 1);
                gridScrollBar.LargeChange = Math.Min(Math.Max(1, rowCount), shown);
                gridScrollBar.SmallChange = 1;
                gridScrollBar.Value = Math.Max(0, gridViewSereServ.TopRowIndex);
                // the top of the bar beside the column headers takes their colour; the track starts at the first row
                GridViewInfo viewInfo = gridViewSereServ.GetViewInfo() as GridViewInfo;
                gridScrollBar.TopInsetColor = GRID_HEADER_BACK;
                gridScrollBar.TopInset = viewInfo != null ? Math.Max(0, viewInfo.ViewRects.Rows.Top) : 0;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                isSyncingGridScroll = false;
            }
        }

        private int CountFullyShownRows()
        {
            GridViewInfo viewInfo = gridViewSereServ.GetViewInfo() as GridViewInfo;
            if (viewInfo == null || viewInfo.RowsInfo == null) return 1;
            int bottom = viewInfo.ViewRects.Rows.Bottom;
            int count = 0;
            foreach (GridRowInfo row in viewInfo.RowsInfo)
            {
                if (row.Bounds.Bottom <= bottom) count++;
            }
            return count;
        }

        private void gridScrollBar_ValueChanged(object sender, EventArgs e)
        {
            if (isSyncingGridScroll) return;
            try
            {
                isSyncingGridScroll = true;
                gridViewSereServ.TopRowIndex = gridScrollBar.Value;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                isSyncingGridScroll = false;
            }
        }
    }
}
