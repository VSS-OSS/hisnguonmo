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
        /// <summary>Caption width shared by the boxes of the filter table.</summary>
        private int filterCaptionCommon = 0;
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
                // the time type is chosen from the caption "Khoang ngay ▾" in place of "Thoi gian:" (UCExecuteRoomV2___TimeTypeLabel.cs):
                // the caption column is wide enough for it, so the date box lines up with the boxes under it
                InitTimeTypeLabel();
                filterCaption = Math.Max(filterCaption, GetTimeTypeLabelWidth(font) - lciTxtPatientKey.TextToControlDistance);
                foreach (LayoutControlItem item in captioned) filterCaptionWidth[item] = filterCaption;
                filterCaptionCommon = filterCaption;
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
                        else if (control == lblTimeType)
                        {
                            SetSize(item, filterCaption + lciTxtPatientKey.TextToControlDistance, -1, rowHeight);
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
            // the Load builds the layout in one update: the table is arranged once at the end (EndLayoutBatch)
            if (isLayoutBatch)
            {
                isFilterArrangeDeferred = true;
                return;
            }
            isFilterArrangeDeferred = false;
            try
            {
                isAligningFilter = true;
                SyncConditionalFilterItems();
                LayoutTrace("Sync");
                // room inside the filter group: list column width minus the paddings of the group and of its cells
                int available = GetListColumnWidth() - lcgFilter.Padding.Left - lcgFilter.Padding.Right - FILTER_TABLE_SLACK;
                if (available <= 0) return;
                bool isRange = lciDtTimeTo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                int dateTo = isRange ? filterDateToWidth : 0;
                SyncDateFromMinSize();
                int firstMin = Math.Max(GetTimeRowWidth(), filterFirstBoxMin);
                int otherMin = Math.Max(filterOtherMin, 1);
                List<LayoutControlItem> buttons = GetFilterButtonItems();
                int buttonsWidth = GetFilterButtonsWidth();
                int columns = (available - firstMin - buttonsWidth) / otherMin;
                columns = Math.Max(1, Math.Min(FILTER_MAX_COLUMNS, columns));
                // the first column is as wide as the time row: the boxes under it end where the date ends (HAGL)
                int first = firstMin;

                // only the boxes shown take a cell: a hidden box leaves no hole
                List<LayoutControlItem> others = GetFilterOtherItems().Where(o => o.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Never).ToList();
                if (IsSingleRowFilter(others))
                {
                    ArrangeSingleRowFilter(others, isRange, dateTo, available);
                    return;
                }
                // in the table the keyword caption is as wide as the others (the compact filter made it as wide as its text)
                if (filterCaptionCommon > 0)
                {
                    lciTxtSearchKey.TextAlignMode = TextAlignModeItem.CustomSize;
                    lciTxtSearchKey.TextSize = new Size(filterCaptionCommon, lciTxtSearchKey.TextSize.Height);
                }
                int rows = GetFilterRowCount(others.Count, columns);

                // the box columns are percent columns: they share the width of the group whatever it becomes, so the table
                // never holds the list column at an old width; only the number of columns depends on the width
                string signature = columns + "|" + first + "|" + isRange + "|" + filterRowHeight + "|" + others.Count + "|" + rows + "|" + buttons.Count;
                if (signature == filterTableSignature) return;
                filterTableSignature = signature;

                layoutControl1.BeginUpdate();
                try
                {
                    DevExpress.XtraLayout.OptionsTableLayoutGroup table = lcgFilter.OptionsTableLayoutGroup;
                    table.ColumnDefinitions.Clear();
                    table.RowDefinitions.Clear();
                    // date range: the date-to box keeps its width (it does not stretch), the date box takes the rest
                    int dateToColumn = isRange ? filterDateToWidth : 0;
                    table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, filterTimeTypeWidth));
                    table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, first - filterTimeTypeWidth - dateToColumn));
                    // a column of width 0 still takes room once an item was in it (HAGL: back from the date range, the boxes
                    // under the time row were 10 pixels wider than it): the date-to column exists only for a range
                    if (isRange) table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, dateToColumn));
                    int lead = isRange ? 3 : 2;
                    for (int c = 0; c < columns; c++)
                    {
                        table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Percent, 100.0 / columns));
                    }
                    foreach (LayoutControlItem button in buttons)
                    {
                        table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, button.MinSize.Width));
                    }
                    for (int r = 0; r < rows; r++)
                    {
                        DevExpress.XtraLayout.RowDefinition row = new DevExpress.XtraLayout.RowDefinition();
                        row.SizeType = System.Windows.Forms.SizeType.Absolute;
                        row.Height = filterRowHeight;
                        table.RowDefinitions.Add(row);
                    }

                    SetKeywordMinWidth(false);
                    int parked = ParkFilterItems(table);
                    SetCell(lciCboTimeType, 0, 0, 1);
                    SetCell(lciDtTimeFrom, 0, 1, 1);
                    if (isRange) SetCell(lciDtTimeTo, 0, 2, 1);
                    SetCell(lciTxtPatientKey, 1, 0, lead);
                    SetCell(lciCboService, 2, 0, lead);
                    PlaceFilterBoxes(others, lead, columns, rows, buttons.Count);
                    PlaceFilterButtons(buttons, lead + columns, rows - 1);
                    UnparkFilterItems(table, parked);
                }
                finally
                {
                    layoutControl1.EndUpdate();
                }
                // the group keeps its old height when the number of rows goes down: recalculate the whole layout
                if (rows != filterRowCount)
                {
                    filterRowCount = rows;
                    HardUpdateLayout();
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
            AlignTimeTypeLabelToBoxes();
        }

        /// <summary>
        /// The buttons side by side at the end of the last row of the table, after its last box (HAGL: a column of buttons
        /// beside every row took the room of the boxes).
        /// </summary>
        private void PlaceFilterButtons(List<LayoutControlItem> buttons, int firstColumn, int row)
        {
            for (int i = 0; i < buttons.Count; i++)
            {
                SetCell(buttons[i], row, firstColumn + i, 1);
            }
        }

        /// <summary>Items at the end of the last row of the table: "Co KQ" and "Lam moi" when shown, "Tim", "Thu gon".</summary>
        private List<LayoutControlItem> GetFilterButtonItems()
        {
            List<LayoutControlItem> buttons = new List<LayoutControlItem>();
            if (lciChkIsResult.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Never) buttons.Add(lciChkIsResult);
            buttons.Add(lciBtnSearch);
            if (lciBtnRefresh.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Never) buttons.Add(lciBtnRefresh);
            if (lciBtnFilterToggle != null) buttons.Add(lciBtnFilterToggle);
            return buttons;
        }

        private int GetFilterButtonsWidth()
        {
            int width = 0;
            foreach (LayoutControlItem button in GetFilterButtonItems()) width += button.MinSize.Width;
            return width;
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
        /// Smallest width of the compact filter (with the paddings of the group). On one line: row 1 time type, date
        /// (and date to), keyword, "Co KQ", search and toggle buttons; row 2 the patient box. When that line and the smallest
        /// patient panel do not fit in total (width of the list column and of the panel), the keyword goes to
        /// row 2 beside the patient box ("Co KQ" stays on row 1) (GetCompactWrappedWidth). total 0: always the width on one line.
        /// </summary>
        private int GetSingleRowFilterMinWidth(int total)
        {
            int extra = lcgFilter.Padding.Left + lcgFilter.Padding.Right + FILTER_TABLE_SLACK;
            int oneLine = GetCompactOneLineWidth() + extra;
            if (total <= 0 || oneLine + patientCardsBaseWidth + PATIENT_PANEL_PADDING <= total) return oneLine;
            return GetCompactWrappedWidth() + extra;
        }

        /// <summary>Inner width of the compact filter with the keyword on the row of the time.</summary>
        private int GetCompactOneLineWidth()
        {
            int first = GetCompactTimeWidth() + Math.Max(filterOtherMin, 1);
            if (lciChkIsResult.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Never) first += lciChkIsResult.MinSize.Width;
            return Math.Max(first, lciTxtPatientKey.MinSize.Width);
        }

        /// <summary>Inner width of the compact filter with the keyword on the row of the patient box.</summary>
        private int GetCompactWrappedWidth()
        {
            // the patient box under the time columns, the keyword under the room left
            bool isRange = lciDtTimeTo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            int patient = Math.Max(lciTxtPatientKey.MinSize.Width, GetCompactTimeRowWidth());
            int second = patient + GetCompactKeywordMinWidth();
            // "Co KQ" stays on row 1, before the buttons
            int first = GetCompactTimeWidth();
            if (lciChkIsResult.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Never) first += lciChkIsResult.MinSize.Width;
            return Math.Max(first, second);
        }

        /// <summary>
        /// Smallest width of the date box: with its arrows (date, month), or as the date-to box for a date range
        /// (the arrows are hidden): the two date boxes of a range take about the room of one date box with arrows (HAGL:
        /// the range made the time row, the first column of the filter and the list column wider).
        /// </summary>
        private int GetDateFromMin()
        {
            bool isRange = lciDtTimeTo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            return isRange ? Math.Min(filterDateFromMin, filterDateToWidth) : filterDateFromMin;
        }

        /// <summary>
        /// Width of the time row: as wide as a date range (time type and two date boxes) whatever the type, so that the first
        /// column of the filter keeps its width when the type changes and ends where the time row ends (HAGL); for a date or
        /// a month the date box fills it.
        /// </summary>
        /// <summary>Time row of the compact filter: time type, date and date to (range) at their smallest widths.</summary>
        private int GetCompactTimeRowWidth()
        {
            bool isRange = lciDtTimeTo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            return filterTimeTypeWidth + GetDateFromMin() + (isRange ? filterDateToWidth : 0);
        }

        private int GetTimeRowWidth()
        {
            int range = filterTimeTypeWidth + Math.Min(filterDateFromMin, filterDateToWidth) + filterDateToWidth;
            return Math.Max(range, filterTimeTypeWidth + filterDateFromMin);
        }

        /// <summary>The date box may get as narrow as GetDateFromMin (ApplyLayoutSizing gives it the width with arrows).</summary>
        private void SyncDateFromMinSize()
        {
            int width = GetDateFromMin();
            if (lciDtTimeFrom.MinSize.Width == width) return;
            lciDtTimeFrom.SizeConstraintsType = SizeConstraintsType.Custom;
            lciDtTimeFrom.MinSize = new Size(width, lciDtTimeFrom.MinSize.Height);
        }

        /// <summary>Time type, date (and date to), search and toggle buttons.</summary>
        private int GetCompactTimeWidth()
        {
            int width = GetCompactTimeRowWidth() + filterButtonOuter;
            if (lciBtnFilterToggle != null) width += filterButtonOuter;
            return width;
        }

        /// <summary>Keyword beside the patient box: its caption as wide as its text and a box of at least FILTER_MIN_EDITOR.</summary>
        private int GetCompactKeywordMinWidth()
        {
            int caption = Measure(lciTxtSearchKey.Text ?? "", DevExpress.Utils.AppearanceObject.DefaultFont).Width + 4;
            return caption + lciTxtSearchKey.TextToControlDistance + lciTxtSearchKey.Padding.Left + lciTxtSearchKey.Padding.Right + FILTER_MIN_EDITOR;
        }

        /// <summary>Smallest width of the keyword box as sized by ApplyLayoutSizing, kept while the wrapped compact filter lowers it.</summary>
        private Size keywordMinSize = Size.Empty;

        /// <summary>Keyword with its smallest width: wrapped compact filter (true) or the width of the other boxes (false).</summary>
        private void SetKeywordMinWidth(bool wrapped)
        {
            if (keywordMinSize.IsEmpty) keywordMinSize = lciTxtSearchKey.MinSize;
            int width = wrapped ? GetCompactKeywordMinWidth() : keywordMinSize.Width;
            if (lciTxtSearchKey.MinSize.Width == width) return;
            lciTxtSearchKey.SizeConstraintsType = SizeConstraintsType.Custom;
            lciTxtSearchKey.MinSize = new Size(width, lciTxtSearchKey.MinSize.Height);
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
        /// keyword, "Co KQ" when shown, search and toggle buttons; row 2 the patient box on the whole width.
        /// When the list column is narrower than that row 1, the keyword goes to row 2 beside the patient box, "Co KQ" stays.
        /// </summary>
        private void ArrangeSingleRowFilter(List<LayoutControlItem> others, bool isRange, int dateTo, int available)
        {
            bool isResult = lciChkIsResult.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            int rows = others.Count > 0 ? 2 : 1;
            bool hasToggle = lciBtnFilterToggle != null;
            bool wrapped = others.Count > 0 && available < GetCompactOneLineWidth();
            string signature = "compact|" + isRange + "|" + isResult + "|" + filterRowHeight + "|" + others.Count + "|" + hasToggle + "|" + wrapped;
            if (signature == filterTableSignature) return;
            filterTableSignature = signature;
            layoutControl1.BeginUpdate();
            try
            {
                KeepHiddenFilterItemsSmall();
                SetKeywordMinWidth(wrapped);
                DevExpress.XtraLayout.OptionsTableLayoutGroup table = lcgFilter.OptionsTableLayoutGroup;
                table.ColumnDefinitions.Clear();
                table.RowDefinitions.Clear();
                table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, filterTimeTypeWidth));
                // wrapped: the patient box lies under the time columns, they are at least as wide as it
                SyncDateFromMinSize();
                int dateFrom = wrapped ? Math.Max(GetDateFromMin(), lciTxtPatientKey.MinSize.Width - filterTimeTypeWidth - dateTo) : GetDateFromMin();
                table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, dateFrom));
                // a column of width 0 still takes room in the table: the date to and "Co KQ" columns exist only when shown
                if (isRange) table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, dateTo));
                // wrapped: the patient box under the time columns, the keyword in the column that takes the rest
                // (one percent column only: a table with two shares is as wide as the smallest box needs for its share)
                int keywordColumn = table.ColumnDefinitions.Count;
                table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Percent, 100));
                if (isResult) table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, lciChkIsResult.MinSize.Width));
                int searchColumn = table.ColumnDefinitions.Count;
                table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, filterButtonOuter));
                int toggleColumn = table.ColumnDefinitions.Count;
                if (hasToggle) table.ColumnDefinitions.Add(NewColumn(System.Windows.Forms.SizeType.Absolute, filterButtonOuter));
                int columnCount = table.ColumnDefinitions.Count;
                for (int r = 0; r < rows; r++)
                {
                    DevExpress.XtraLayout.RowDefinition row = new DevExpress.XtraLayout.RowDefinition();
                    row.SizeType = System.Windows.Forms.SizeType.Absolute;
                    row.Height = filterRowHeight;
                    table.RowDefinitions.Add(row);
                }
                int parked = ParkFilterItems(table);
                SetCell(lciCboTimeType, 0, 0, 1);
                SetCell(lciDtTimeFrom, 0, 1, 1);
                if (isRange) SetCell(lciDtTimeTo, 0, 2, 1);
                if (others.Count > 0)
                {
                    // the keyword caption as wide as its text, right after the time (or the patient box); its box fills the cell
                    others[0].TextAlignMode = TextAlignModeItem.CustomSize;
                    others[0].TextSize = new Size(Measure(others[0].Text ?? "", DevExpress.Utils.AppearanceObject.DefaultFont).Width + 4, others[0].TextSize.Height);
                    // no maximum width (the Designer has one): the box fills the cell
                    others[0].SizeConstraintsType = SizeConstraintsType.Custom;
                    others[0].MaxSize = new Size(0, others[0].MinSize.Height);
                    if (wrapped)
                    {
                        SetCell(lciTxtPatientKey, 1, 0, keywordColumn);
                        // the keyword goes to the right edge, under "Co KQ" and the buttons
                        SetCell(others[0], 1, keywordColumn, columnCount - keywordColumn);
                    }
                    else
                    {
                        SetCell(others[0], 0, keywordColumn, 1);
                        SetCell(lciTxtPatientKey, 1, 0, columnCount);
                    }
                }
                else
                {
                    SetCell(lciTxtPatientKey, 0, keywordColumn, 1);
                }
                // "Co KQ" right of the keyword (wrapped: right of the empty cell of the keyword), the buttons at the right edge of row 1
                if (isResult) SetCell(lciChkIsResult, 0, keywordColumn + 1, 1);
                SetCell(lciBtnSearch, 0, searchColumn, 1);
                if (hasToggle) SetCell(lciBtnFilterToggle, 0, toggleColumn, 1);
                UnparkFilterItems(table, parked);
            }
            finally
            {
                layoutControl1.EndUpdate();
            }
            if (filterRowCount != rows)
            {
                filterRowCount = rows;
                HardUpdateLayout();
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
        /// The last box of a row stretches over the button columns (the buttons are in the last row only); the last box of all
        /// stretches to the buttons, so the table has no empty cell.
        /// </summary>
        private void PlaceFilterBoxes(List<LayoutControlItem> boxes, int lead, int columns, int rows, int buttonCount)
        {
            int lastColumn = lead + columns;
            List<int[]> cells = new List<int[]>();
            for (int r = 0; r < rows; r++)
            {
                if (r >= FilterFirstColumnRows) cells.Add(new int[] { r, 0, lead });
                for (int c = 0; c < columns; c++) cells.Add(new int[] { r, lead + c, 1 });
            }
            for (int i = 0; i < boxes.Count && i < cells.Count; i++)
            {
                int[] cell = cells[i];
                int span = cell[2];
                if (i == boxes.Count - 1) span = lastColumn - cell[1];
                else if (cell[1] == lastColumn - 1 && cell[0] < rows - 1) span = 1 + buttonCount;
                SetCell(boxes[i], cell[0], cell[1], span);
            }
        }

        /// <summary>
        /// Moves every item of the filter table to a row of its own below the table. The table moves an item whose new cell
        /// is still taken by another item not yet placed (the column count changed): placing from free cells avoids it.
        /// Returns the number of rows added.
        /// </summary>
        private int ParkFilterItems(DevExpress.XtraLayout.OptionsTableLayoutGroup table)
        {
            int first = table.RowDefinitions.Count;
            int count = 0;
            foreach (BaseLayoutItem item in lcgFilter.Items)
            {
                if (item.IsHidden) continue;
                DevExpress.XtraLayout.RowDefinition row = new DevExpress.XtraLayout.RowDefinition();
                row.SizeType = System.Windows.Forms.SizeType.Absolute;
                row.Height = 0;
                table.RowDefinitions.Add(row);
                SetCell(item, first + count, 0, 1);
                count++;
            }
            return count;
        }

        /// <summary>Removes the rows ParkFilterItems added, once every item has its cell.</summary>
        private void UnparkFilterItems(DevExpress.XtraLayout.OptionsTableLayoutGroup table, int count)
        {
            for (int i = 0; i < count && table.RowDefinitions.Count > 0; i++)
            {
                table.RowDefinitions.RemoveAt(table.RowDefinitions.Count - 1);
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

        /// <summary>True while the Load builds the layout (BeginLayoutBatch .. EndLayoutBatch), inside one update of the layout.</summary>
        private bool isLayoutBatch = false;
        /// <summary>Asked during the batch, done once by EndLayoutBatch.</summary>
        private bool isFilterArrangeDeferred = false;
        private bool isHardUpdateDeferred = false;
        private bool isPanelFitDeferred = false;
        private bool isPanelHeightFitDeferred = false;

        /// <summary>
        /// Start of a group of steps of the Load: one BeginUpdate around the steps (DevExpress counts the nested
        /// BeginUpdate/EndUpdate of each step), the filter table, the panel width and height and the HardUpdate wait for EndLayoutBatch.
        /// </summary>
        private void BeginLayoutBatch()
        {
            try
            {
                if (isLayoutBatch) return;
                isLayoutBatch = true;
                layoutControl1.BeginUpdate();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// End of the layout built by the Load: the layout is calculated once, then the steps asked during the batch run once,
        /// in the order of the Load: panel width (it arranges the filter for the list width to come), filter table, HardUpdate, panel height.
        /// </summary>
        private void EndLayoutBatch()
        {
            try
            {
                if (!isLayoutBatch) return;
                isLayoutBatch = false;
                layoutControl1.EndUpdate();
                LayoutTrace("EndUpdate");
                if (isPanelFitDeferred)
                {
                    isPanelFitDeferred = false;
                    FitPanelToGrid();
                    LayoutTrace("FitPanel");
                }
                if (isFilterArrangeDeferred)
                {
                    filterTableSignature = null;
                    ArrangeFilterTable();
                    LayoutTrace("Arrange");
                }
                if (isHardUpdateDeferred)
                {
                    HardUpdateLayout();
                    LayoutTrace("HardUpdate");
                }
                if (isPanelHeightFitDeferred)
                {
                    isPanelHeightFitDeferred = false;
                    FitPatientPanelHeight();
                    LayoutTrace("PanelHeight");
                }
            }
            catch (Exception ex)
            {
                isLayoutBatch = false;
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Steps of a filter toggle and their times (null when not measuring).</summary>
        private System.Text.StringBuilder layoutTrace = null;
        private System.Diagnostics.Stopwatch layoutTraceWatch = null;

        private void LayoutTrace(string step)
        {
            if (layoutTrace == null) return;
            layoutTrace.Append(step).Append('=').Append(layoutTraceWatch.ElapsedMilliseconds).Append("; ");
            layoutTraceWatch.Restart();
        }

        /// <summary>Whole layout calculated again; during the batch of the Load only once, at its end.</summary>
        private void HardUpdateLayout()
        {
            try
            {
                if (isLayoutBatch)
                {
                    isHardUpdateDeferred = true;
                    return;
                }
                isHardUpdateDeferred = false;
                layoutControl1.HardUpdate();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Splitter moved or screen resized: arrange the filter again when the list column width changed, and check the
        /// automatic collapse of the filter when the width or the height of the screen changed.
        /// </summary>
        private void gridControlSereServ_SizeChanged(object sender, EventArgs e)
        {
            try
            {
                StretchLastColumn();
                int width = GetListColumnWidth();
                int height = layoutControl1.ClientSize.Height;
                if ((width == lastListColumnWidth && height == lastLayoutHeight) || isFilterArrangePending || !IsHandleCreated) return;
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
        /// <summary>Height of the layout the automatic collapse was last checked for.</summary>
        private int lastLayoutHeight = -1;
        /// <summary>An arrangement is already posted: resize events in between do not post another one.</summary>
        private bool isFilterArrangePending = false;

        private void ArrangeFilterAfterResize()
        {
            try
            {
                isFilterArrangePending = false;
                if (IsDisposed) return;
                int width = GetListColumnWidth();
                int height = layoutControl1.ClientSize.Height;
                if (width == lastListColumnWidth && height == lastLayoutHeight) return;
                if (width != lastListColumnWidth)
                {
                    lastListColumnWidth = width;
                    AlignFilterColumns();
                }
                lastLayoutHeight = height;
                CheckAutoCollapse();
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
            // the cap of the panel height is a share of the right column: a taller screen raises it
            FitPatientPanelHeight();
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
