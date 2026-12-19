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
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// The two rows at the bottom (counts and options, call and action buttons) are each made of a left and a right part.
    /// A row wide enough for both keeps its left part at the left and its right part at the right edge; a row that is not
    /// (1280, 1366 at 125%) puts its right part on its own line, so the screen is never wider than the window.
    /// The filter boxes not used on this screen leave the filter table (they would hold some height even hidden).
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private LayoutControlGroup lcgBottomBar;
        private LayoutControlGroup[] bottomBarRows;
        private LayoutControlGroup[][] bottomBarParts;
        private string bottomBarSignature;

        /// <summary>Margin kept on the right of a bottom row (borders of the layout).</summary>
        private const int BOTTOM_BAR_SLACK = 12;

        /// <summary>
        /// Builds the group of the bottom rows from the items of the Designer; the filter boxes that never show leave the
        /// filter table. Called once when the screen loads, after ApplyLayoutSizing.
        /// </summary>
        private void InitBottomBar()
        {
            try
            {
                if (lcgBottomBar != null) return;
                BaseLayoutItem[][][] rows = {
                    new BaseLayoutItem[][] {
                        new BaseLayoutItem[] { lciLblServiceReqCount, lciLblSereServCount, lciChkPriorityTime, lciChkScreenSaver, lciChkAutoReload },
                        new BaseLayoutItem[] { lciTxtCallPatientCPA, lciTxtSecretaryLoginname, lciCboSecretary } },
                    new BaseLayoutItem[][] {
                        new BaseLayoutItem[] { lciBtnCallPatient, lciBtnRecallPatient, lciBtnMissCall, lciBtnNotEnter, lciTxtGateNumber, lciTxtStepNumber },
                        new BaseLayoutItem[] { lciBtnDepositReq, lciBtnUnStart, lciBtnAddService, lciBtnServiceReqList, lciBtnTreatmentHistory, lciBtnRoomTran, lciBtnBordereau, lciBtnProcess } } };
                layoutControl1.BeginUpdate();
                try
                {
                    HideUnusedFilterItems();
                    lcgBottomBar = layoutControl1.Root.AddGroup();
                    SetPlainGroup(lcgBottomBar);
                    lcgBottomBar.LayoutMode = LayoutMode.Table;
                    bottomBarRows = new LayoutControlGroup[rows.Length];
                    bottomBarParts = new LayoutControlGroup[rows.Length][];
                    for (int r = 0; r < rows.Length; r++)
                    {
                        LayoutControlGroup rowGroup = lcgBottomBar.AddGroup();
                        SetPlainGroup(rowGroup);
                        rowGroup.LayoutMode = LayoutMode.Table;
                        bottomBarRows[r] = rowGroup;
                        bottomBarParts[r] = new LayoutControlGroup[2];
                        for (int p = 0; p < 2; p++)
                        {
                            LayoutControlGroup part = rowGroup.AddGroup();
                            SetPlainGroup(part);
                            bool right = p == 1;
                            BaseLayoutItem previous = null;
                            // the right part is anchored to the right edge: the free room is before its items
                            if (right) previous = part.AddItem(new EmptySpaceItem());
                            foreach (BaseLayoutItem item in rows[r][p])
                            {
                                previous = previous == null ? part.AddItem(item) : part.AddItem(item, previous, InsertType.Right);
                            }
                            if (!right)
                            {
                                // the Designer's gap of the button row becomes the free room of its left part
                                BaseLayoutItem filler = r == 1 ? (BaseLayoutItem)emptySpaceItem3 : new EmptySpaceItem();
                                part.AddItem(filler, previous, InsertType.Right);
                            }
                            bottomBarParts[r][p] = part;
                        }
                    }
                }
                finally
                {
                    layoutControl1.EndUpdate();
                }
                layoutControl1.SizeChanged -= layoutControl1_SizeChangedBottomBar;
                layoutControl1.SizeChanged += layoutControl1_SizeChangedBottomBar;
                ArrangeBottomBar();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// The filter boxes hidden on this screen (all but "den ngay" and "Co KQ", which show by condition) leave the
        /// filter table. Their controls stay and keep their values.
        /// </summary>
        private void HideUnusedFilterItems()
        {
            List<LayoutControlItem> unused = new List<LayoutControlItem>();
            foreach (BaseLayoutItem baseItem in lcgFilter.Items)
            {
                LayoutControlItem item = baseItem as LayoutControlItem;
                if (item == null || item == lciDtTimeTo || item == lciChkIsResult) continue;
                if (item.Visibility == LayoutVisibility.Never) unused.Add(item);
            }
            foreach (LayoutControlItem item in unused) item.HideToCustomization();
        }

        /// <summary>
        /// "den ngay", "Co KQ" and the boxes of the collapsible filter show by condition: out of the filter table while hidden,
        /// back when shown.
        /// </summary>
        private void SyncConditionalFilterItems()
        {
            List<LayoutControlItem> items = new List<LayoutControlItem>() { lciDtTimeTo, lciChkIsResult };
            items.AddRange(GetCollapsibleFilterItems());
            // in one update: outside it each item taken out of the table made the whole layout calculate again
            // (collapsing the filter took 2.5 s for its 11 boxes)
            layoutControl1.BeginUpdate();
            try
            {
                foreach (LayoutControlItem item in items)
                {
                    bool hidden = item.Visibility == LayoutVisibility.Never;
                    if (hidden && !item.IsHidden) item.HideToCustomization();
                    else if (!hidden && item.IsHidden) item.RestoreFromCustomization(lcgFilter);
                }
            }
            finally
            {
                layoutControl1.EndUpdate();
            }
        }

        private static void SetPlainGroup(LayoutControlGroup group)
        {
            group.GroupBordersVisible = false;
            group.TextVisible = false;
            group.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            group.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            group.Spacing = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
        }

        private void layoutControl1_SizeChangedBottomBar(object sender, EventArgs e)
        {
            ArrangeBottomBar();
        }

        /// <summary>
        /// Each bottom row: one line (left part | right part) when the window is wide enough for both, else two lines.
        /// </summary>
        private void ArrangeBottomBar()
        {
            try
            {
                if (lcgBottomBar == null) return;
                int count = bottomBarRows.Length;
                int[,] widths = new int[count, 2];
                int[,] heights = new int[count, 2];
                bool[] oneLine = new bool[count];
                System.Text.StringBuilder signature = new System.Text.StringBuilder();
                for (int r = 0; r < count; r++)
                {
                    for (int p = 0; p < 2; p++)
                    {
                        foreach (BaseLayoutItem item in bottomBarParts[r][p].Items)
                        {
                            if (item.Visibility == LayoutVisibility.Never) continue;
                            // the free room counts with its smallest width
                            widths[r, p] += item.MinSize.Width;
                            if (!(item is EmptySpaceItem)) heights[r, p] = Math.Max(heights[r, p], item.MinSize.Height);
                        }
                    }
                    oneLine[r] = widths[r, 0] + widths[r, 1] + BOTTOM_BAR_SLACK <= layoutControl1.ClientSize.Width;
                    signature.Append(oneLine[r] + "|" + widths[r, 1] + "|" + heights[r, 0] + "|" + heights[r, 1] + ";");
                }
                if (signature.ToString() == bottomBarSignature) return;
                bottomBarSignature = signature.ToString();
                layoutControl1.BeginUpdate();
                try
                {
                    OptionsTableLayoutGroup outer = lcgBottomBar.OptionsTableLayoutGroup;
                    outer.ColumnDefinitions.Clear();
                    outer.RowDefinitions.Clear();
                    outer.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Percent, 100));
                    for (int r = 0; r < count; r++)
                    {
                        OptionsTableLayoutGroup table = bottomBarRows[r].OptionsTableLayoutGroup;
                        table.ColumnDefinitions.Clear();
                        table.RowDefinitions.Clear();
                        table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Percent, 100));
                        int height;
                        if (oneLine[r])
                        {
                            table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, widths[r, 1]));
                            height = Math.Max(heights[r, 0], heights[r, 1]);
                            AddBottomBarRow(table, height);
                            SetCell(bottomBarParts[r][0], 0, 0, 1);
                            SetCell(bottomBarParts[r][1], 0, 1, 1);
                        }
                        else
                        {
                            AddBottomBarRow(table, heights[r, 0]);
                            AddBottomBarRow(table, heights[r, 1]);
                            SetCell(bottomBarParts[r][0], 0, 0, 1);
                            SetCell(bottomBarParts[r][1], 1, 0, 1);
                            height = heights[r, 0] + heights[r, 1];
                        }
                        AddBottomBarRow(outer, height);
                        SetCell(bottomBarRows[r], r, 0, 1);
                    }
                }
                finally
                {
                    layoutControl1.EndUpdate();
                }
                HardUpdateLayout();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private static void AddBottomBarRow(OptionsTableLayoutGroup table, int height)
        {
            DevExpress.XtraLayout.RowDefinition row = new DevExpress.XtraLayout.RowDefinition();
            row.SizeType = System.Windows.Forms.SizeType.Absolute;
            row.Height = Math.Max(1, height);
            table.RowDefinitions.Add(row);
        }
    }
}
