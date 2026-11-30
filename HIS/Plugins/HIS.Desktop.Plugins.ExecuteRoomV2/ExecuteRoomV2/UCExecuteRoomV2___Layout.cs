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
using DevExpress.XtraLayout;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Sizes the layout items from the font actually used by HIS (the user can change the
    /// application font size), so that captions, buttons and boxes are never cut and every
    /// row of buttons and boxes has the same height.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        /// <summary>Space between the text of a button and its border.</summary>
        private const int BUTTON_TEXT_PADDING = 16;
        /// <summary>Width of one button of an editor (combo, arrow, clear).</summary>
        private const int EDITOR_BUTTON_WIDTH = 19;
        /// <summary>Font size the Designer is drawn with; column widths grow with the application font from this size.</summary>
        private const float DESIGN_FONT_SIZE = 8.25f;
        private bool isColumnScaled = false;
        /// <summary>Caption width of the filter items: one width for the first column, one for the other boxes.</summary>
        private Dictionary<LayoutControlItem, int> filterCaptionWidth = null;
        private int filterRowHeight, filterTimeTypeWidth, filterDateToWidth, filterDateFromMin, filterButtonOuter;
        /// <summary>Smallest width of a filter box with its caption: the box shows "Chua ket thuc" and its buttons.</summary>
        private int filterOtherMin;
        /// <summary>Smallest width of the patient box and of the service box (first column, rows 2 and 3).</summary>
        private int filterFirstBoxMin;
        private bool isAligningFilter = false;
        /// <summary>Last arrangement of the filter table (columns, first column width, date range), to skip useless rebuilds.</summary>
        private string filterTableSignature = null;
        /// <summary>Most filter boxes on one row; with less room the boxes go to more rows instead of shrinking.</summary>
        private const int FILTER_MAX_COLUMNS = 4;
        /// <summary>List width to arrange the filter for, before the patient panel takes its new width (0: the current width).</summary>
        private int listWidthOverride = 0;
        /// <summary>Number of filter rows of the last arrangement.</summary>
        private int filterRowCount = 0;
        /// <summary>Room kept free in the filter row, so rounding in the table never makes it wider than the list column.</summary>
        private const int FILTER_TABLE_SLACK = 8;
        /// <summary>Share of the first column (time / patient box) in the filter area.</summary>
        private const double FILTER_FIRST_COLUMN_SHARE = 0.3;
        /// <summary>Smallest width of a filter box (without its caption).</summary>
        private const int FILTER_MIN_EDITOR = 40;

        private void ApplyLayoutSizing()
        {
            try
            {
                Font font = DevExpress.Utils.AppearanceObject.DefaultFont;
                Font boldFont = new Font(font, FontStyle.Bold);
                ApplyBoldFont(boldFont);
                ScaleColumns(font);
                FitShortColumns(font);
                int editorHeight = Math.Max(txtPatientKey.CalcBestSize().Height, txtPatientKey.Height);
                int rowHeight = editorHeight + 4;
                int lineHeight = Measure("Ág", font).Height;

                Dictionary<Control, int> fixedEditorWidth = new Dictionary<Control, int>();
                fixedEditorWidth[cboTimeType] = Math.Max(Measure(GetLang("TimeType.Range"), font).Width, Measure("Khoảng ngày", font).Width) + EDITOR_BUTTON_WIDTH + 12;
                fixedEditorWidth[dtTimeTo] = Measure("88/88/8888", font).Width + EDITOR_BUTTON_WIDTH + 12;
                fixedEditorWidth[txtGateNumber] = Math.Max(Measure(txtGateNumber.Properties.NullValuePrompt, font).Width + 12, 40);
                fixedEditorWidth[txtStepNumber] = Measure(txtStepNumber.Properties.NullValuePrompt, font).Width + 12;
                fixedEditorWidth[txtSecretaryLoginname] = Measure(txtSecretaryLoginname.Properties.NullValuePrompt, font).Width + 12;
                fixedEditorWidth[cboSecretary] = Measure("NGUYỄN THỊ THU THẢO", font).Width + EDITOR_BUTTON_WIDTH * 2 + 12;

                Dictionary<Control, string> labelSample = new Dictionary<Control, string>();
                string pageInfo = GetLang("PageInfo");
                labelSample[lblPageInfo] = String.IsNullOrEmpty(pageInfo) ? lblPageInfo.Text : String.Format(pageInfo, 8888, 8888, 8888, 8888);
                labelSample[lblServiceReqCount] = "8888/8888";
                labelSample[lblSereServCount] = "8888/8888";
                labelSample[lblAdditionTotal] = "888.888.888";

                // chips: wide enough for their name and a 5-digit count
                Dictionary<Control, string> cards = new Dictionary<Control, string>();
                cards[btnCardAll] = "Card.All";
                cards[btnCardWait] = "Card.Wait";
                cards[btnCardDoing] = "Card.Doing";
                cards[btnCardDone] = "Card.Done";
                cards[btnCardNotFinished] = "Card.NotFinished";
                cards[btnCardMissCall] = "Card.MissCall";

                // filter area (table): every box has the same caption width, so that captions and boxes stay in line
                // whatever column a box falls in; the last column (two buttons, "Co KQ") shares one width
                filterCaptionWidth = new Dictionary<LayoutControlItem, int>();
                List<LayoutControlItem> captioned = new List<LayoutControlItem>() { lciCboTimeType, lciTxtPatientKey, lciCboService };
                captioned.AddRange(GetFilterOtherItems());
                int filterCaption = 0;
                foreach (LayoutControlItem item in captioned) filterCaption = Math.Max(filterCaption, Measure(item.Text, font).Width + 4);
                foreach (LayoutControlItem item in captioned) filterCaptionWidth[item] = filterCaption;
                // in the compact filter the keyword sits right after the time: its caption as wide as its text
                filterCaptionWidth.Remove(lciTxtSearchKey);
                // the "Lam moi" button is hidden: the button column is as wide as "Tim"
                int filterButtonWidth = Measure(btnSearch.Text, font).Width + BUTTON_TEXT_PADDING;
                filterButtonWidth = Math.Max(filterButtonWidth, Measure(chkIsResult.Properties.Caption, font).Width + 24);
                int dateMinWidth = Measure("88/88/8888", font).Width + EDITOR_BUTTON_WIDTH * 3 + 12;
                // a filter box never shrinks below its longest short value ("Chua ket thuc", "Tat ca") with its two buttons
                int filterEditorMin = Math.Max(Measure(GetLang("StatusFilter.NotFinished"), font).Width, Measure("Chưa kết thúc", font).Width) + EDITOR_BUTTON_WIDTH * 2;

                layoutControl1.BeginUpdate();
                try
                {
                    foreach (BaseLayoutItem baseItem in layoutControl1.Items)
                    {
                        if (baseItem is SplitterItem) continue;
                        if (baseItem is EmptySpaceItem)
                        {
                            // filler of a bar of buttons: same height as the bar
                            if (!IsInGroup(baseItem, lcgPatientInfo))
                            {
                                SetSize((LayoutControlItem)baseItem, 5, 0, rowHeight);
                            }
                            continue;
                        }
                        LayoutControlItem item = baseItem as LayoutControlItem;
                        if (item == null || item.Control == null) continue;
                        Control control = item.Control;
                        if (control is DevExpress.XtraGrid.GridControl || control is Inventec.UC.Paging.UcPaging) continue;
                        if (IsInGroup(item, lcgPatientInfo)) continue;

                        int captionWidth = CaptionWidth(item, font);
                        if (cards.ContainsKey(control))
                        {
                            string format = GetLang(cards[control]);
                            // six status cards on one row: room for a four-digit count, small padding
                            string sample = String.IsNullOrEmpty(format) ? ((SimpleButton)control).Text + " 8.888" : String.Format(format, "8.888");
                            SetSize(item, Measure(sample, boldFont).Width + BUTTON_TEXT_PADDING, -1, rowHeight);
                        }
                        else if (control == btnSearch || control == btnRefresh)
                        {
                            SetSize(item, filterButtonWidth, -1, rowHeight);
                        }
                        else if (control == dtTimeFrom)
                        {
                            SetSize(item, captionWidth + dateMinWidth, 0, rowHeight);
                        }
                        else if (control is SimpleButton)
                        {
                            Font f = ((SimpleButton)control).Appearance.Options.UseFont ? boldFont : font;
                            SetSize(item, captionWidth + Measure(((SimpleButton)control).Text, f).Width + BUTTON_TEXT_PADDING, -1, rowHeight);
                        }
                        else if (control == chkAutoReload)
                        {
                            // room for the remaining seconds shown in the caption
                            SetSize(item, captionWidth + Measure(GetAutoReloadBaseCaption() + " (8888)", font).Width + 24, -1, rowHeight);
                        }
                        else if (control is CheckEdit)
                        {
                            SetSize(item, captionWidth + Measure(((CheckEdit)control).Properties.Caption, font).Width + 24, -1, rowHeight);
                        }
                        else if (control is LabelControl)
                        {
                            string sample;
                            if (!labelSample.TryGetValue(control, out sample))
                            {
                                // free text labels ("Dang goi") take the room left of their row and may shrink to a short text
                                SetSize(item, captionWidth + 20, 0, rowHeight);
                                continue;
                            }
                            Font f = ((LabelControl)control).Appearance.Options.UseFont ? boldFont : font;
                            SetSize(item, captionWidth + Measure(sample, f).Width + 6, -1, rowHeight);
                        }
                        else if (control is BaseEdit)
                        {
                            int width;
                            if (control == cboSecretary)
                            {
                                // the status bar must fit a 1366 screen: the secretary box gives back room down to a short name
                                int shortWidth = Measure("NGUYỄN VĂN AN", font).Width + EDITOR_BUTTON_WIDTH * 2 + 12;
                                SetSize(item, captionWidth + Math.Min(shortWidth, fixedEditorWidth[cboSecretary]), captionWidth + fixedEditorWidth[cboSecretary], rowHeight);
                            }
                            else if (fixedEditorWidth.TryGetValue(control, out width))
                            {
                                SetSize(item, captionWidth + width, -1, rowHeight);
                            }
                            else if (IsInGroup(item, lcgFilter))
                            {
                                SetSize(item, captionWidth + filterEditorMin, 0, rowHeight);
                            }
                            else
                            {
                                SetSize(item, captionWidth + 80, 0, rowHeight);
                            }
                        }
                    }
                    AlignInfoCaptions(font);
                    FitInfoLabels();
                    filterRowHeight = rowHeight;
                    filterTimeTypeWidth = lciCboTimeType.MinSize.Width;
                    filterDateToWidth = lciDtTimeTo.MinSize.Width;
                    filterDateFromMin = lciDtTimeFrom.MinSize.Width;
                    filterButtonOuter = lciBtnSearch.MinSize.Width;
                    filterOtherMin = GetFilterOtherItems().Max(o => o.MinSize.Width);
                    filterFirstBoxMin = Math.Max(lciTxtPatientKey.MinSize.Width, lciCboService.MinSize.Width);
                }
                finally
                {
                    layoutControl1.EndUpdate();
                }
                // arrange the filter table outside the update above: inside it the table group keeps the height of its old rows
                filterTableSignature = null;
                filterRowCount = 0;
                AlignFilterColumns();

                // fixed row height (two lines): DevExpress 15.2 turns pixel scrolling off when rows grow with their text
                // two text lines: the chips have a line of details; the text columns are fitted to the data of the page (FitTextColumns)
                // three text lines: a long service name on two lines and the line of details, with some space between rows
                gridViewSereServ.RowHeight = lineHeight * 3 + 12;
                // a long note of the ordering doctor makes its row taller (whole note, no "...")
                gridViewSereServ.CalcRowHeight -= gridViewSereServ_CalcRowHeight;
                gridViewSereServ.CalcRowHeight += gridViewSereServ_CalcRowHeight;
                // the chips already mark the columns: no vertical grid lines
                gridViewSereServ.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Bold controls follow the application font size (the Designer can only hold a fixed size).
        /// </summary>
        private void ApplyBoldFont(Font boldFont)
        {
            foreach (SimpleButton button in new SimpleButton[] { btnCardNotFinished, btnCardAll, btnCardWait, btnCardDoing, btnCardDone, btnCardMissCall, btnProcess })
            {
                button.Appearance.Font = boldFont;
                button.Appearance.Options.UseFont = true;
            }
            foreach (LabelControl label in new LabelControl[] { lblInfoPatientName, txtCallPatientCPA, lblAdditionTotal })
            {
                label.Appearance.Font = boldFont;
                label.Appearance.Options.UseFont = true;
            }
        }

        /// <summary>
        /// Widen the grid columns in proportion to the application font, once.
        /// </summary>
        private void ScaleColumns(Font font)
        {
            if (isColumnScaled) return;
            isColumnScaled = true;
            float ratio = font.Size / DESIGN_FONT_SIZE;
            if (ratio <= 1.01f) return;
            foreach (DevExpress.XtraGrid.Columns.GridColumn column in gridViewSereServ.Columns)
            {
                column.Width = (int)Math.Round(column.Width * ratio);
            }
        }

        /// <summary>
        /// Columns with short values: just wide enough for the longest value (measured with the real font)
        /// and for the longest word of the caption, so they stay compact and are not cut when the font grows.
        /// </summary>
        private void FitShortColumns(Font font)
        {
            try
            {
                Font headerFont = gridViewSereServ.Appearance.HeaderPanel.GetFont() ?? font;
                Dictionary<DevExpress.XtraGrid.Columns.GridColumn, string[]> samples = new Dictionary<DevExpress.XtraGrid.Columns.GridColumn, string[]>();
                samples[colSTT] = new string[] { "8888" };
                samples[colIntructionTime] = new string[] { "88/88/8888 88:88" };
                samples[colEndTime] = new string[] { "88/88/8888 88:88" };
                samples[colDob] = new string[] { "8888" };
                samples[colGender] = new string[] { "Nam", "Nữ" };
                samples[colPrice] = new string[] { "88.888.888" };
                samples[colPatientCode] = new string[] { "8888888888" };
                samples[colAccessionNumber] = new string[] { "888888888" };
                samples[colServiceReqCode] = new string[] { "888888888888" };
                foreach (KeyValuePair<DevExpress.XtraGrid.Columns.GridColumn, string[]> pair in samples)
                {
                    int width = 0;
                    foreach (string text in pair.Value)
                    {
                        if (!String.IsNullOrEmpty(text)) width = Math.Max(width, Measure(text, font).Width);
                    }
                    foreach (string word in (pair.Key.Caption ?? "").Split(' '))
                    {
                        width = Math.Max(width, Measure(word, headerFont).Width);
                    }
                    pair.Key.Width = width + 14;
                }
                // icon columns: one button, one status icon
                colBarcode.Width = EDITOR_BUTTON_WIDTH + 10;
                colPrint.Width = EDITOR_BUTTON_WIDTH + 10;
                colStatus.Width = (imageListStatus.ImageSize.Width > 0 ? imageListStatus.ImageSize.Width : 16) + 10;
                // call chip: number of the request (bold) over "Goi", and the caption
                using (Font bold = new Font(font, FontStyle.Bold))
                {
                    int callWidth = Math.Max(Measure("8888", bold).Width, Measure(GetLang("UCExecuteRoomV2.colCall.Caption"), font).Width);
                    callWidth = Math.Max(callWidth, Measure(colCall.Caption ?? "", headerFont).Width);
                    colCall.Width = callWidth + 12;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Filter boxes after the first column, in reading order (row by row).</summary>
        private LayoutControlItem[] GetFilterOtherItems()
        {
            return new LayoutControlItem[] {
                lciCboStatus, lciCboDepartment, lciCboRoom, lciCboPatientType,
                lciTxtSearchKey, lciCboServiceType, lciCboMachine, lciCboGender,
                lciCboTreatmentType, lciCboKskContract, lciCboSubclinicalPres, lciCboInDebt };
        }

        /// <summary>
        /// Filter area as a table on the width of the list: first column (time type, date, date to; patient box; service),
        /// up to FILTER_MAX_COLUMNS columns of boxes, last column (Tim, Lam moi, Co KQ). A box never gets narrower than
        /// filterOtherMin: when the list is narrow, there are fewer box columns and more rows. The box columns share what is left,
        /// so captions and boxes stay in line in every row. Called after sizing, when the list is resized and when the time type changes.
        /// </summary>
        private void AlignFilterColumns()
        {
            if (isAligningFilter || filterRowHeight == 0) return;
            ArrangeFilterTable();
        }

        /// <summary>
        /// Width of the list column, from the width of the screen: layout width minus the right panel and the splitter.
        /// It never comes from the filter itself, so the filter cannot widen the list column it is sized from.
        /// </summary>
        private int GetListColumnWidth()
        {
            // the patient panel is about to change width: the filter is arranged for the list width to come
            if (listWidthOverride > 0) return listWidthOverride;
            int splitter = splitterMain.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Never ? 0 : splitterMain.Width;
            int width = layoutControl1.ClientSize.Width - splitter - lcgPatientInfo.Width
                - layoutControl1.Root.Padding.Left - layoutControl1.Root.Padding.Right;
            return width;
        }

        private void ArrangeFilterTable()
        {
            try
            {
                isAligningFilter = true;
                SyncConditionalFilterItems();
                // room inside the filter group: list column width minus the paddings of the group and of its cells
                int available = GetListColumnWidth() - lcgFilter.Padding.Left - lcgFilter.Padding.Right - FILTER_TABLE_SLACK;
                if (available <= 0) return;
                bool isRange = lciDtTimeTo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                int dateTo = isRange ? filterDateToWidth : 0;
                int firstMin = Math.Max(filterTimeTypeWidth + filterDateFromMin + dateTo, filterFirstBoxMin);
                int otherMin = Math.Max(filterOtherMin, 1);
                int columns = (available - firstMin - filterButtonOuter) / otherMin;
                columns = Math.Max(1, Math.Min(FILTER_MAX_COLUMNS, columns));
                // the first column takes its share of the width, but never the room of a box
                int first = Math.Max(firstMin, Math.Min((int)(available * FILTER_FIRST_COLUMN_SHARE), available - filterButtonOuter - columns * otherMin));

                // only the boxes shown take a cell: a hidden box leaves no hole
                List<LayoutControlItem> others = GetFilterOtherItems().Where(o => o.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Never).ToList();
                if (IsSingleRowFilter(others))
                {
                    ArrangeSingleRowFilter(others, isRange, dateTo);
                    return;
                }
                int rows = GetFilterRowCount(others.Count, columns);

                // the box columns are percent columns: they share the width of the group whatever it becomes, so the table
                // never holds the list column at an old width; only the number of columns depends on the width
                string signature = columns + "|" + first + "|" + isRange + "|" + filterRowHeight + "|" + others.Count;
                if (signature == filterTableSignature) return;
                filterTableSignature = signature;

                layoutControl1.BeginUpdate();
                try
                {
                    DevExpress.XtraLayout.OptionsTableLayoutGroup table = lcgFilter.OptionsTableLayoutGroup;
                    table.ColumnDefinitions.Clear();
                    table.RowDefinitions.Clear();
                    table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, filterTimeTypeWidth));
                    table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, first - filterTimeTypeWidth - dateTo));
                    table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, dateTo));
                    for (int c = 0; c < columns; c++)
                    {
                        table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Percent, 100.0 / columns));
                    }
                    table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, filterButtonOuter));
                    for (int r = 0; r < rows; r++)
                    {
                        DevExpress.XtraLayout.RowDefinition row = new DevExpress.XtraLayout.RowDefinition();
                        row.SizeType = System.Windows.Forms.SizeType.Absolute;
                        row.Height = filterRowHeight;
                        table.RowDefinitions.Add(row);
                    }

                    int buttonColumn = 3 + columns;
                    SetCell(lciCboTimeType, 0, 0, 1);
                    SetCell(lciDtTimeFrom, 0, 1, 1);
                    SetCell(lciDtTimeTo, 0, 2, 1);
                    SetCell(lciTxtPatientKey, 1, 0, 3);
                    SetCell(lciCboService, 2, 0, 3);
                    PlaceFilterBoxes(others, columns, rows);
                    SetCell(lciBtnSearch, 0, buttonColumn, 1);
                    // "Lam moi" is hidden: "Co KQ" takes its row
                    SetCell(lciBtnRefresh, 2, buttonColumn, 1);
                    SetCell(lciChkIsResult, 1, buttonColumn, 1);
                }
                finally
                {
                    layoutControl1.EndUpdate();
                }
                // the group keeps its old height when the number of rows goes down: recalculate the whole layout
                if (rows != filterRowCount)
                {
                    filterRowCount = rows;
                    layoutControl1.HardUpdate();
                }            }
            catch (Exception ex)
            {
                filterTableSignature = null;
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                isAligningFilter = false;
            }
        }

        /// <summary>
        /// Without the service box and with at most one other box (the keyword), the filter is one row:
        /// time, patient box, keyword, search button (and "Co KQ").
        /// </summary>
        private bool IsSingleRowFilter(List<LayoutControlItem> others)
        {
            return lciCboService.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Never && others.Count <= 1;
        }

        /// <summary>
        /// Smallest width of the compact filter: row 1 time type, date (and date to), keyword, search button, "Co KQ";
        /// row 2 the patient box on the whole width.
        /// </summary>
        private int GetSingleRowFilterMinWidth()
        {
            bool isRange = lciDtTimeTo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            int first = filterTimeTypeWidth + filterDateFromMin + (isRange ? filterDateToWidth : 0) + Math.Max(filterOtherMin, 1) + filterButtonOuter;
            if (lciChkIsResult.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Never) first += lciChkIsResult.MinSize.Width;
            int result = Math.Max(first, lciTxtPatientKey.MinSize.Width);
            return result + lcgFilter.Padding.Left + lcgFilter.Padding.Right + FILTER_TABLE_SLACK;
        }

        /// <summary>Sizes of the filter items before they were made small while hidden.</summary>
        private Dictionary<LayoutControlItem, Size[]> hiddenFilterItemSizes = new Dictionary<LayoutControlItem, Size[]>();

        /// <summary>
        /// A hidden item of the filter table still holds the width of its column (date to, "Co KQ"): while hidden it is made
        /// 1 pixel wide, and gets its sizes back when it shows again.
        /// </summary>
        private void KeepHiddenFilterItemsSmall()
        {
            foreach (BaseLayoutItem baseItem in lcgFilter.Items)
            {
                LayoutControlItem item = baseItem as LayoutControlItem;
                if (item == null) continue;
                Size[] saved;
                bool hidden = item.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                // the sizing of the screen may have given a hidden item its real size again: make it small again
                if (hidden && item.MinSize.Width > 1)
                {
                    hiddenFilterItemSizes[item] = new Size[] { item.MinSize, item.MaxSize };
                    item.SizeConstraintsType = SizeConstraintsType.Custom;
                    item.MinSize = new Size(1, 1);
                    item.MaxSize = new Size(1, 1);
                }
                else if (!hidden && hiddenFilterItemSizes.TryGetValue(item, out saved))
                {
                    hiddenFilterItemSizes.Remove(item);
                    if (item.MinSize.Width <= 1)
                    {
                        item.SizeConstraintsType = SizeConstraintsType.Custom;
                        item.MinSize = saved[0];
                        item.MaxSize = saved[1];
                    }
                }
            }
        }

        /// <summary>
        /// Compact filter, narrow enough for a list column as wide as the grid: row 1 time type, date from, date to (range),
        /// keyword, search button, "Co KQ" when shown; row 2 the patient box on the whole width.
        /// </summary>
        private void ArrangeSingleRowFilter(List<LayoutControlItem> others, bool isRange, int dateTo)
        {
            bool isResult = lciChkIsResult.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            int rows = others.Count > 0 ? 2 : 1;
            string signature = "compact|" + isRange + "|" + isResult + "|" + filterRowHeight + "|" + others.Count;
            if (signature == filterTableSignature) return;
            filterTableSignature = signature;
            layoutControl1.BeginUpdate();
            try
            {
                KeepHiddenFilterItemsSmall();
                DevExpress.XtraLayout.OptionsTableLayoutGroup table = lcgFilter.OptionsTableLayoutGroup;
                table.ColumnDefinitions.Clear();
                table.RowDefinitions.Clear();
                table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, filterTimeTypeWidth));
                table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, filterDateFromMin));
                // a column of width 0 still takes room in the table: the date to and "Co KQ" columns exist only when shown
                if (isRange) table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, dateTo));
                int keywordColumn = table.ColumnDefinitions.Count;
                table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Percent, 100));
                if (isResult) table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, lciChkIsResult.MinSize.Width));
                int searchColumn = table.ColumnDefinitions.Count;
                table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, filterButtonOuter));
                for (int r = 0; r < rows; r++)
                {
                    DevExpress.XtraLayout.RowDefinition row = new DevExpress.XtraLayout.RowDefinition();
                    row.SizeType = System.Windows.Forms.SizeType.Absolute;
                    row.Height = filterRowHeight;
                    table.RowDefinitions.Add(row);
                }
                SetCell(lciCboTimeType, 0, 0, 1);
                SetCell(lciDtTimeFrom, 0, 1, 1);
                if (isRange) SetCell(lciDtTimeTo, 0, 2, 1);
                if (others.Count > 0)
                {
                    // the keyword caption as wide as its text, right after the time; its box fills the row
                    others[0].TextAlignMode = TextAlignModeItem.CustomSize;
                    others[0].TextSize = new Size(Measure(others[0].Text ?? "", DevExpress.Utils.AppearanceObject.DefaultFont).Width + 4, others[0].TextSize.Height);
                    // no maximum width (the Designer has one): the box fills the cell
                    others[0].SizeConstraintsType = SizeConstraintsType.Custom;
                    others[0].MaxSize = new Size(0, others[0].MinSize.Height);
                    SetCell(others[0], 0, keywordColumn, 1);
                    SetCell(lciTxtPatientKey, 1, 0, searchColumn + 1);
                }
                else
                {
                    SetCell(lciTxtPatientKey, 0, keywordColumn, 1);
                }
                // "Co KQ" then the search button at the right edge
                if (isResult) SetCell(lciChkIsResult, 0, keywordColumn + 1, 1);
                SetCell(lciBtnSearch, 0, searchColumn, 1);
            }
            finally
            {
                layoutControl1.EndUpdate();
            }
            if (filterRowCount != rows)
            {
                filterRowCount = rows;
                layoutControl1.HardUpdate();
            }
        }

        /// <summary>
        /// Status cards as wide as the text they show (count included), so the row of cards does not hold the list column wide.
        /// Called when the counts change.
        /// </summary>
        private void FitCardWidths()
        {
            try
            {
                Font bold = btnCardAll.Appearance.GetFont() ?? DevExpress.Utils.AppearanceObject.DefaultFont;
                LayoutControlItem[] items = { lciBtnCardNotFinished, lciBtnCardAll, lciBtnCardWait, lciBtnCardDoing, lciBtnCardDone, lciBtnCardMissCall };
                SimpleButton[] buttons = { btnCardNotFinished, btnCardAll, btnCardWait, btnCardDoing, btnCardDone, btnCardMissCall };
                layoutControl1.BeginUpdate();
                try
                {
                    for (int i = 0; i < items.Length; i++)
                    {
                        int width = Measure(buttons[i].Text ?? "", bold).Width + BUTTON_TEXT_PADDING + items[i].Padding.Left + items[i].Padding.Right;
                        int height = items[i].MinSize.Height;
                        if (items[i].MinSize.Width == width && items[i].MaxSize.Width == width) continue;
                        items[i].SizeConstraintsType = SizeConstraintsType.Custom;
                        items[i].MinSize = new Size(width, height);
                        items[i].MaxSize = new Size(width, height);
                    }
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

        /// <summary>Rows of the first column: time, patient box, and the service box when it is shown.</summary>
        private int FilterFirstColumnRows
        {
            get { return lciCboService.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Never ? 2 : 3; }
        }

        /// <summary>
        /// Cells for the boxes: every row has columns box cells; from the row under the first column boxes the first column is free
        /// and takes a box too. Fewest rows that hold every box, never fewer than the rows of the first column.
        /// </summary>
        private int GetFilterRowCount(int boxCount, int columns)
        {
            int firstRows = FilterFirstColumnRows;
            int rows = firstRows;
            while (columns * rows + (rows - firstRows) < boxCount) rows++;
            return rows;
        }

        /// <summary>
        /// Boxes in reading order, row by row: in the rows below the service box the first column comes first.
        /// The last box stretches to the end of its row, so the table has no empty cell.
        /// </summary>
        private void PlaceFilterBoxes(List<LayoutControlItem> boxes, int columns, int rows)
        {
            int lastColumn = 3 + columns;
            List<int[]> cells = new List<int[]>();
            for (int r = 0; r < rows; r++)
            {
                if (r >= FilterFirstColumnRows) cells.Add(new int[] { r, 0, 3 });
                for (int c = 0; c < columns; c++) cells.Add(new int[] { r, 3 + c, 1 });
            }
            for (int i = 0; i < boxes.Count && i < cells.Count; i++)
            {
                int[] cell = cells[i];
                int span = cell[2];
                if (i == boxes.Count - 1) span = lastColumn - cell[1];
                SetCell(boxes[i], cell[0], cell[1], span);
            }
        }

        private DevExpress.XtraLayout.ColumnDefinition NewColumn(System.Windows.Forms.SizeType sizeType, double width)
        {
            DevExpress.XtraLayout.ColumnDefinition column = new DevExpress.XtraLayout.ColumnDefinition();
            column.SizeType = sizeType;
            column.Width = Math.Max(0, width);
            return column;
        }

        private void SetCell(BaseLayoutItem item, int row, int column, int columnSpan)
        {
            item.OptionsTableLayoutItem.RowIndex = row;
            item.OptionsTableLayoutItem.ColumnIndex = column;
            item.OptionsTableLayoutItem.ColumnSpan = columnSpan;
        }

        /// <summary>Splitter moved or screen resized: arrange the filter again when the list column width changed.</summary>
        private void gridControlSereServ_SizeChanged(object sender, EventArgs e)
        {
            try
            {
                StretchLastColumn();
                int width = GetListColumnWidth();
                if (width == lastListColumnWidth || isFilterArrangePending || !IsHandleCreated) return;
                // arrange after the layout has finished its own resize: changing the table inside the resize event
                // leaves the controls at their old places
                isFilterArrangePending = true;
                BeginInvoke(new Action(ArrangeFilterAfterResize));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>List column width the filter was last arranged for.</summary>
        private int lastListColumnWidth = -1;
        /// <summary>An arrangement is already posted: resize events in between do not post another one.</summary>
        private bool isFilterArrangePending = false;

        private void ArrangeFilterAfterResize()
        {
            try
            {
                isFilterArrangePending = false;
                if (IsDisposed) return;
                int width = GetListColumnWidth();
                if (width == lastListColumnWidth) return;
                lastListColumnWidth = width;
                AlignFilterColumns();
            }
            catch (Exception ex)
            {
                isFilterArrangePending = false;
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Captions of the patient panel: one width per column, wide enough for the longest caption.
        /// </summary>
        private void AlignInfoCaptions(Font font)
        {
            List<LayoutControlItem> second = new List<LayoutControlItem>() { lciLblInfoAge, lciLblInfoBloodType };
            List<LayoutControlItem> first = new List<LayoutControlItem>();
            foreach (BaseLayoutItem baseItem in layoutControl1.Items)
            {
                LayoutControlItem item = baseItem as LayoutControlItem;
                if (item != null && item.Control != null && IsInGroup(item, lcgPatientInfo) && !second.Contains(item)) first.Add(item);
            }
            lcgPatientInfo.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lcgPatientInfo.AppearanceItemCaption.Options.UseTextOptions = true;
            foreach (List<LayoutControlItem> column in new List<LayoutControlItem>[] { first, second })
            {
                int width = 0;
                foreach (LayoutControlItem item in column)
                {
                    width = Math.Max(width, Measure(item.Text, font).Width + 4);
                }
                foreach (LayoutControlItem item in column)
                {
                    item.AppearanceItemCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                    item.AppearanceItemCaption.Options.UseTextOptions = true;
                    item.TextAlignMode = TextAlignModeItem.CustomSize;
                    item.TextSize = new Size(width, item.TextSize.Height);
                }
            }
        }

        /// <summary>
        /// Fixed number of text lines for each label of the patient panel, so that the panel keeps the same
        /// height whatever the patient: longer text ends with "..." and is shown in full in the tooltip.
        /// </summary>
        private int InfoLines(LabelControl label)
        {
            if (label == lblInfoIcdSub) return 3;
            if (label == lblInfoAddress || label == lblInfoIcdMain || label == lblInfoNote) return 2;
            return 1;
        }

        private void FitInfoLabels()
        {
            try
            {
                Font font = DevExpress.Utils.AppearanceObject.DefaultFont;
                int lineHeight = Measure("Ág", font).Height;
                foreach (BaseLayoutItem baseItem in layoutControl1.Items)
                {
                    LayoutControlItem item = baseItem as LayoutControlItem;
                    if (item == null || !(item.Control is LabelControl) || !IsInGroup(item, lcgPatientInfo)) continue;
                    LabelControl label = (LabelControl)item.Control;
                    label.AutoSizeMode = LabelAutoSizeMode.None;
                    label.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                    label.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
                    label.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                    label.Appearance.Options.UseTextOptions = true;
                    int padding = item.Padding.Top + item.Padding.Bottom + 2;
                    int height = lineHeight * InfoLines(label) + padding;
                    int minWidth = item.TextSize.Width + item.TextToControlDistance + 40;
                    // every line keeps the height of its number of text lines; the room left goes to emptySpaceInfo at the bottom
                    int minHeight = height;
                    int maxHeight = height;
                    if (item.SizeConstraintsType != SizeConstraintsType.Custom || item.MinSize.Height != minHeight || item.MaxSize.Height != maxHeight)
                    {
                        item.SizeConstraintsType = SizeConstraintsType.Custom;
                        item.MinSize = new Size(minWidth, minHeight);
                        item.MaxSize = new Size(0, maxHeight);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void lcgPatientInfo_SizeChanged(object sender, EventArgs e)
        {
            FitInfoLabels();
            FitPanelToGrid();
            FitPatientCardViewToItem();
            gridControlSereServ_SizeChanged(sender, e);
        }

        /// <summary>
        /// Width taken by the caption of an item (caption text plus the gap to the control), 0 without caption.
        /// </summary>
        private int CaptionWidth(LayoutControlItem item, Font font)
        {
            if (!item.TextVisible || String.IsNullOrEmpty(item.Text)) return 0;
            int forced;
            if (filterCaptionWidth != null && filterCaptionWidth.TryGetValue(item, out forced))
            {
                item.TextAlignMode = TextAlignModeItem.CustomSize;
                item.TextSize = new Size(forced, item.TextSize.Height);
                return forced + item.TextToControlDistance;
            }
            string text = item.Text;
            if (item == lciLblServiceReqCount)
            {
                // the caption changes at runtime (BHYT / desk variants): reserve the longest one
                string desk = GetLang("UCExecuteRoomV2.lciLblServiceReqCount.Desk.Text");
                if (!String.IsNullOrEmpty(desk) && desk.Length > text.Length) text = desk;
            }
            int width = Measure(text, font).Width + 4;
            item.TextAlignMode = TextAlignModeItem.CustomSize;
            item.TextSize = new Size(width, item.TextSize.Height);
            return width + item.TextToControlDistance;
        }

        /// <summary>
        /// Constrain an item: minWidth, maxWidth (-1: same as minWidth, 0: no limit) and a fixed height.
        /// The item padding is added here.
        /// </summary>
        private void SetSize(LayoutControlItem item, int minWidth, int maxWidth, int height)
        {
            int padding = item.Padding.Left + item.Padding.Right;
            int min = minWidth + padding;
            int max = maxWidth < 0 ? min : (maxWidth == 0 ? 0 : maxWidth + padding);
            item.SizeConstraintsType = SizeConstraintsType.Custom;
            item.MinSize = new Size(min, height);
            item.MaxSize = new Size(max, height);
        }

        private bool IsInGroup(BaseLayoutItem item, LayoutGroup group)
        {
            LayoutGroup parent = item.Parent;
            while (parent != null)
            {
                if (parent == group) return true;
                parent = parent.Parent;
            }
            return false;
        }

        /// <summary>Text of a key with one parameter, empty when the key is missing.</summary>
        private string FormatLang(string key, string value)
        {
            try
            {
                string format = GetLang(key);
                return String.IsNullOrEmpty(format) ? "" : String.Format(format, value);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return "";
            }
        }

        private Size Measure(string text, Font font)
        {
            return TextRenderer.MeasureText(String.IsNullOrEmpty(text) ? " " : text, font);
        }
    }
}
