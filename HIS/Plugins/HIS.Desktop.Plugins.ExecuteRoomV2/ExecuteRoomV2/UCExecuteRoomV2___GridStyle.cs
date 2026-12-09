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
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Grid look: the row under the mouse is highlighted (DevExpress 15.2 has no hot-tracked row option),
    /// and the service code column is widened to show the longest code of the page.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        /// <summary>Colour of the row under the mouse.</summary>
        private static readonly Color HOT_ROW_COLOR = Color.FromArgb(246, 249, 253);
        private int hotRowHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle;
        /// <summary>Row whose "Goi" chip is under the mouse.</summary>
        private int hotCallRowHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle;
        /// <summary>Row and icon (barcode or print) of the service chip under the mouse.</summary>
        private int hotActionRowHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle;
        private ServiceChipAction hotAction = ServiceChipAction.None;
        /// <summary>Colour of the focused row (the row the screen works on).</summary>
        private static readonly Color FOCUSED_ROW_COLOR = Color.FromArgb(222, 236, 252);
        /// <summary>Colour of the ticked rows.</summary>
        private static readonly Color SELECTED_ROW_COLOR = Color.FromArgb(237, 245, 253);
        private int serviceCodeDesignWidth = 0;
        /// <summary>
        /// Columns whose values have very different lengths. They are fitted to the data of the page
        /// (no wrapping), between the width of their caption and a maximum; longer text ends with "..." and shows in the hint.
        /// Columns whose values all have the same shape (codes, times, numbers) keep the width of FitShortColumns.
        /// </summary>
        private const int TEXT_COLUMN_MAX_CHARS = 32;
        /// <summary>Widest service chip, in characters; a longer name goes on two lines.</summary>
        private const int SERVICE_NAME_MAX_CHARS = 46;
        /// <summary>Widest patient chip, in characters: name and tags, or gender, age, code and two tags.</summary>
        private const int PATIENT_CHIP_MAX_CHARS = 44;
        /// <summary>Widest chip of the execution (begin; end, machine) and of the codes.</summary>
        private const int INFO_CHIP_MAX_CHARS = 40;
        /// <summary>Rows measured by FitTextColumns (one page of the list).</summary>
        private const int TEXT_COLUMN_FIT_ROWS = 500;
        private const string BARCODE_IMAGE = "office2013/content/barcode_16x16.png";
        private const string PRINT_IMAGE = "office2013/print/print_16x16.png";
        private void gridViewSereServ_MouseMove(object sender, MouseEventArgs e)
        {
            try
            {
                DevExpress.XtraGrid.Views.Grid.ViewInfo.GridHitInfo hit = gridViewSereServ.CalcHitInfo(e.Location);
                int handle = (hit != null && hit.InRow) ? hit.RowHandle : DevExpress.XtraGrid.GridControl.InvalidRowHandle;
                SetHotRow(handle);
                int callHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle;
                if (hit != null && hit.InRowCell && hit.Column == colCall)
                {
                    DevExpress.XtraGrid.Views.Grid.ViewInfo.GridViewInfo info = gridViewSereServ.GetViewInfo() as DevExpress.XtraGrid.Views.Grid.ViewInfo.GridViewInfo;
                    DevExpress.XtraGrid.Views.Grid.ViewInfo.GridCellInfo cell = info != null ? info.GetGridCellInfo(hit.RowHandle, colCall) : null;
                    if (cell != null && GetCallChipBounds(cell.Bounds).Contains(e.Location)) callHandle = hit.RowHandle;
                }
                SetHotCallRow(callHandle);
                int actionHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle;
                ServiceChipAction action = ServiceChipAction.None;
                if (hit != null && hit.InRowCell && hit.Column == colServiceName)
                {
                    action = GetServiceChipActionAt(hit.RowHandle, e.Location);
                    if (action != ServiceChipAction.None) actionHandle = hit.RowHandle;
                }
                SetHotServiceAction(actionHandle, action);
                bool hand = callHandle != DevExpress.XtraGrid.GridControl.InvalidRowHandle || action != ServiceChipAction.None;
                gridControlSereServ.Cursor = hand ? Cursors.Hand : Cursors.Default;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void gridViewSereServ_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                SetHotRow(DevExpress.XtraGrid.GridControl.InvalidRowHandle);
                SetHotCallRow(DevExpress.XtraGrid.GridControl.InvalidRowHandle);
                SetHotServiceAction(DevExpress.XtraGrid.GridControl.InvalidRowHandle, ServiceChipAction.None);
                gridControlSereServ.Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void SetHotRow(int handle)
        {
            if (handle == hotRowHandle) return;
            int old = hotRowHandle;
            hotRowHandle = handle;
            if (old != DevExpress.XtraGrid.GridControl.InvalidRowHandle) gridViewSereServ.RefreshRow(old);
            if (handle != DevExpress.XtraGrid.GridControl.InvalidRowHandle) gridViewSereServ.RefreshRow(handle);
        }

        /// <summary>
        /// Chip under the mouse: darker chip and a hand cursor.
        /// </summary>
        private void SetHotCallRow(int handle)
        {
            if (handle == hotCallRowHandle) return;
            int old = hotCallRowHandle;
            hotCallRowHandle = handle;
            if (old != DevExpress.XtraGrid.GridControl.InvalidRowHandle) gridViewSereServ.RefreshRowCell(old, colCall);
            if (handle != DevExpress.XtraGrid.GridControl.InvalidRowHandle) gridViewSereServ.RefreshRowCell(handle, colCall);
        }

        /// <summary>Icon of the service chip under the mouse: light background behind it.</summary>
        private void SetHotServiceAction(int handle, ServiceChipAction action)
        {
            if (handle == hotActionRowHandle && action == hotAction) return;
            int old = hotActionRowHandle;
            hotActionRowHandle = handle;
            hotAction = action;
            if (old != DevExpress.XtraGrid.GridControl.InvalidRowHandle) gridViewSereServ.RefreshRowCell(old, colServiceName);
            if (handle != DevExpress.XtraGrid.GridControl.InvalidRowHandle && handle != old) gridViewSereServ.RefreshRowCell(handle, colServiceName);
        }

        /// <summary>
        /// Row under the mouse: light background, unless the row is focused or ticked (their own colours win).
        /// </summary>
        private void gridViewSereServ_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e)
        {
            try
            {
                if (e.RowHandle < 0) return;
                // text colour and weight: pre-computed in ComputeRowColor
                SereServRowADO row = gridViewSereServ.GetRow(e.RowHandle) as SereServRowADO;
                if (row != null)
                {
                    if (row.ROW_FORE_COLOR.HasValue) e.Appearance.ForeColor = row.ROW_FORE_COLOR.Value;
                    if (row.IS_PRIORITY_ROW) e.Appearance.Font = GetPriorityRowFont(e.Appearance.Font);
                }
                // focused row first, then ticked rows, then the row under the mouse
                Color? back = null;
                if (e.RowHandle == gridViewSereServ.FocusedRowHandle) back = FOCUSED_ROW_COLOR;
                else if (gridViewSereServ.IsRowSelected(e.RowHandle)) back = SELECTED_ROW_COLOR;
                else if (e.RowHandle == hotRowHandle) back = HOT_ROW_COLOR;
                if (!back.HasValue) return;
                e.Appearance.BackColor = back.Value;
                e.Appearance.BackColor2 = back.Value;
                e.HighPriority = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Empty cell editor of the barcode and print columns on the rows that have no such button.</summary>
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemEmpty = null;

        /// <summary>
        /// Barcode and print buttons only on the rows of an ultrasound, endoscopy, functional exploration or imaging request;
        /// the other rows show an empty cell (the columns stay).
        /// </summary>
        private void gridViewSereServ_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            try
            {
                if (e.RowHandle < 0 || (e.Column != colBarcode && e.Column != colPrint)) return;
                SereServRowADO row = gridViewSereServ.GetRow(e.RowHandle) as SereServRowADO;
                if (row == null || (row.IS_IMAGING_ROW && !row.IsServiceReqOnly)) return;
                if (repositoryItemEmpty == null)
                {
                    repositoryItemEmpty = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
                    repositoryItemEmpty.ReadOnly = true;
                    repositoryItemEmpty.AllowFocused = false;
                    repositoryItemEmpty.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                    gridControlSereServ.RepositoryItems.Add(repositoryItemEmpty);
                }
                e.RepositoryItem = repositoryItemEmpty;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Bold font of the priority rows, created once per base font.</summary>
        private Font priorityRowFont = null;

        private Font GetPriorityRowFont(Font baseFont)
        {
            try
            {
                if (baseFont == null) return null;
                if (priorityRowFont == null || priorityRowFont.Size != baseFont.Size || priorityRowFont.FontFamily.Name != baseFont.FontFamily.Name)
                {
                    priorityRowFont = new Font(baseFont, FontStyle.Bold);
                }
                return priorityRowFont;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return baseFont;
            }
        }

        #region "STT / Goi" chip
        /// <summary>Background of the icon of the service chip under the mouse.</summary>
        private static readonly Color CHIP_BACK_HOT = Color.FromArgb(191, 219, 254);
        /// <summary>Call chip on the row under the mouse: a little darker than the other chips.</summary>
        private static readonly Color CALL_CHIP_BACK_ROW_HOT = Color.FromArgb(234, 238, 243);
        private static readonly Color CHIP_TEXT = Color.FromArgb(29, 78, 216);
        /// <summary>Size of the status icon in the execution chip.</summary>
        private const int CALL_CHIP_ICON = 14;
        private const int CALL_CHIP_ICON_GAP = 4;
        /// <summary>Text of the second line of the call chip ("Goi").</summary>
        private string callChipLabel = null;

        /// <summary>
        /// Chips drawn instead of the cell text: status icon, call chip (number of the request and "Goi"; a click calls the patient)
        /// and the two-line chips of the information columns.
        /// </summary>
        private void gridViewSereServ_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            try
            {
                if (e.Column == colStatus && e.RowHandle >= 0)
                {
                    DrawStatusIcon(e);
                    return;
                }
                if (e.RowHandle >= 0 && IsChipColumn(e.Column))
                {
                    DrawChipCell(e);
                    return;
                }
                if (e.Column == colCall && e.RowHandle >= 0) DrawCallChip(e);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Click on the "Goi" chip: call the service request of the row.
        /// </summary>
        private void gridViewSereServ_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            try
            {
                if (e.RowHandle < 0 || e.Button != MouseButtons.Left) return;
                if (e.Column != colCall && e.Column != colServiceName) return;
                SereServRowADO row = gridViewSereServ.GetRow(e.RowHandle) as SereServRowADO;
                if (row == null) return;
                // barcode and print: the two icons of the service chip (rows of an ultrasound, endoscopy, functional exploration or imaging request)
                ServiceChipAction action = e.Column == colServiceName ? GetServiceChipActionAt(e.RowHandle, e.Location) : ServiceChipAction.None;
                if (e.Column == colServiceName && action == ServiceChipAction.None) return;
                gridViewSereServ.FocusedRowHandle = e.RowHandle;
                if (e.Column == colCall) CallPatientOfRow(row);
                else if (action == ServiceChipAction.Barcode) ShowAccessionBarcode(row);
                else PrintServiceForm(row);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Column "STT / Goi": line 1 the number of the request (the number read and shown when the patient is called),
        /// line 2 "Goi". The whole chip is the call button: background of the other chips, blue text; a little darker on the row under the mouse, filled blue under the mouse.
        /// </summary>
        private void DrawCallChip(DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            SereServRowADO row = gridViewSereServ.GetRow(e.RowHandle) as SereServRowADO;
            e.Appearance.FillRectangle(e.Cache, e.Bounds);
            e.Handled = true;
            if (row == null) return;
            Graphics g = e.Cache.Graphics;
            EnsureChipFonts(e.Appearance.GetFont());
            Rectangle chip = GetCallChipBounds(e.Bounds);
            bool hot = (e.RowHandle == hotCallRowHandle);
            System.Drawing.Drawing2D.SmoothingMode oldMode = g.SmoothingMode;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (System.Drawing.Drawing2D.GraphicsPath path = RoundedRect(chip, CHIP2_RADIUS))
            // same light background as the other chips (a blue one looks like the focused row); blue text shows it is a button
            using (SolidBrush brush = new SolidBrush(hot ? CHIP_TEXT : (e.RowHandle == hotRowHandle ? CALL_CHIP_BACK_ROW_HOT : NEUTRAL_CHIP_BACK)))
            {
                g.FillPath(brush, path);
            }
            g.SmoothingMode = oldMode;
            Color text = hot ? Color.White : CHIP_TEXT;
            if (String.IsNullOrEmpty(callChipLabel)) callChipLabel = GetLang("UCExecuteRoomV2.colCall.Caption");
            string label = callChipLabel ?? "";
            if (String.IsNullOrEmpty(row.NUM_ORDER_DISPLAY))
            {
                TextRenderer.DrawText(g, label, chipSmallFont, chip, text,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                return;
            }
            int y = chip.Y + (chip.Height - chipBoldFont.Height - chipSmallFont.Height) / 2;
            Rectangle top = new Rectangle(chip.X, y, chip.Width, chipBoldFont.Height);
            Rectangle bottom = new Rectangle(chip.X, y + chipBoldFont.Height, chip.Width, chipSmallFont.Height);
            TextRenderer.DrawText(g, row.NUM_ORDER_DISPLAY, chipBoldFont, top, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(g, label, chipSmallFont, bottom, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }

        /// <summary>
        /// Column "Trang thai": the icon of the old screen instead of the text (the text stays the value of the cell,
        /// so it is the hint of the cell and the value exported to Excel).
        /// </summary>
        /// <summary>Status icon of the old screen for a row, null without icon.</summary>
        private Image GetStatusImage(SereServRowADO row)
        {
            if (row == null || row.ROW_STATUS_ICON < 0 || row.ROW_STATUS_ICON >= imageListStatus.Images.Count) return null;
            return imageListStatus.Images[row.ROW_STATUS_ICON];
        }

        private void DrawStatusIcon(DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            SereServRowADO row = gridViewSereServ.GetRow(e.RowHandle) as SereServRowADO;
            e.Appearance.FillRectangle(e.Cache, e.Bounds);
            if (row != null && row.ROW_STATUS_ICON >= 0 && row.ROW_STATUS_ICON < imageListStatus.Images.Count)
            {
                Image image = imageListStatus.Images[row.ROW_STATUS_ICON];
                int size = Math.Min(image.Width, Math.Min(e.Bounds.Width, e.Bounds.Height) - 2);
                Rectangle target = new Rectangle(e.Bounds.X + (e.Bounds.Width - size) / 2, e.Bounds.Y + (e.Bounds.Height - size) / 2, size, size);
                e.Cache.Graphics.DrawImage(image, target);
            }
            e.Handled = true;
        }

        #region Two-line chips
        private static readonly Color CHIP2_TEXT = Color.FromArgb(17, 24, 39);
        private static readonly Color CHIP2_INFO = Color.FromArgb(75, 85, 99);
        /// <summary>Label in front of a value ("Bat dau", "Ket thuc"): muted.</summary>
        private static readonly Color CHIP2_LABEL = Color.FromArgb(148, 163, 184);
        /// <summary>Thin line between the service and the request in the service chip, and the room it takes.</summary>
        private static readonly Color CHIP_DIVIDER = Color.FromArgb(226, 232, 240);
        /// <summary>Room above the first line of a chip (text is aligned to the top).</summary>
        private const int CHIP_TOP_PADDING = 5;
        private const int CHIP_DIVIDER_SPACE = 7;
        /// <summary>Note of the ordering doctor in the service chip.</summary>
        private static readonly Color CHIP2_NOTE = Color.FromArgb(146, 64, 14);
        private static readonly Color TAG_EMERGENCY = Color.FromArgb(185, 28, 28);
        private static readonly Color TAG_PRIORITY = Color.FromArgb(194, 65, 12);
        private static readonly Color TAG_INPATIENT = Color.FromArgb(109, 40, 217);
        private static readonly Color TAG_NEUTRAL = Color.FromArgb(100, 116, 139);
        /// <summary>Opacity of the background of a tag (the text keeps the full colour).</summary>
        private const int TAG_SOFT_ALPHA = 30;
        private static readonly Color NEUTRAL_CHIP_BACK = Color.FromArgb(248, 250, 252);
        private const int CHIP2_RADIUS = 8;
        private const int CHIP2_MARGIN = 3;
        private const int CHIP2_PADDING = 8;
        private const int CHIP2_TAG_PADDING = 8;
        private const int CHIP2_TAG_GAP = 4;
        /// <summary>Fonts of the chips, made once from the font of the rows.</summary>
        private Font chipBaseFont, chipBoldFont, chipBoldStrikeFont, chipSmallFont, chipNoteFont;

        /// <summary>Content of a two-line chip: bold title and its tags, detail line and its tags, colours.</summary>
        private class ChipContent
        {
            internal string Title;
            internal Color TitleColor = CHIP2_TEXT;
            internal bool Strike;
            internal string Info;
            internal List<KeyValuePair<string, Color>> TopTags = new List<KeyValuePair<string, Color>>();
            internal List<KeyValuePair<string, Color>> BottomTags = new List<KeyValuePair<string, Color>>();
            internal Color Back = NEUTRAL_CHIP_BACK;
            /// <summary>The title goes on as many lines as it needs (service name).</summary>
            internal bool WrapTitle;
            /// <summary>Last lines, small italic text wrapped between words (note of the ordering doctor).</summary>
            internal string Note;
            /// <summary>
            /// Lines "label value" instead of title and details (execution times): label muted, value clear,
            /// the values of all the lines start at the same place.
            /// </summary>
            internal List<KeyValuePair<string, string>> LabeledLines = new List<KeyValuePair<string, string>>();
            /// <summary>Muted line under the labelled lines (machine).</summary>
            internal string Footer;
            /// <summary>
            /// Lines of the request under the service (department and room; instruction time and request code), wrapped,
            /// after a thin line when the chip has a service part.
            /// </summary>
            internal List<string> RequestLines = new List<string>();
            /// <summary>Third line, small text with its tags (treatment code of the patient chip, request code of the request chip).</summary>
            internal string Info2;
            internal List<KeyValuePair<string, Color>> Info2Tags = new List<KeyValuePair<string, Color>>();
            /// <summary>Line of tags only, from the left, under the other lines (emergency, priority, inpatient, patient type of the patient chip).</summary>
            internal List<KeyValuePair<string, Color>> TagLine = new List<KeyValuePair<string, Color>>();
            /// <summary>Status icon at the left of the execution chip; StatusText is shown when the execution has not begun.</summary>
            internal Image StatusIcon;
            internal string StatusText;
            /// <summary>Barcode and print icons at the right end of the chip.</summary>
            internal bool HasActions;

            internal bool IsEmpty
            {
                get { return String.IsNullOrEmpty(Title) && String.IsNullOrEmpty(Info) && TopTags.Count == 0 && BottomTags.Count == 0 && LabeledLines.Count == 0 && String.IsNullOrEmpty(Footer) && RequestLines.Count == 0 && String.IsNullOrEmpty(Info2) && TagLine.Count == 0 && StatusIcon == null && String.IsNullOrEmpty(StatusText); }
            }
        }

        /// <summary>Columns drawn as a two-line chip.</summary>
        private bool IsChipColumn(DevExpress.XtraGrid.Columns.GridColumn column)
        {
            return column == colPatientName || column == colServiceName || column == colBeginTime;
        }

        private static Color GetPatientTagColor(int tag)
        {
            if (tag == (int)PatientTag.Bhyt) return Color.FromArgb(29, 78, 216);
            if (tag == (int)PatientTag.Ksk) return Color.FromArgb(21, 128, 61);
            return Color.FromArgb(75, 85, 99);
        }

        private void EnsureChipFonts(Font font)
        {
            if (chipBaseFont == font && chipBoldFont != null) return;
            chipBaseFont = font;
            chipBoldFont = new Font(font, FontStyle.Bold);
            chipBoldStrikeFont = new Font(font, FontStyle.Bold | FontStyle.Strikeout);
            chipSmallFont = new Font(font.FontFamily, Math.Max(6f, font.Size - 0.75f), FontStyle.Regular);
            chipNoteFont = new Font(chipSmallFont, FontStyle.Italic);
        }

        private static string JoinParts(params string[] parts)
        {
            List<string> list = new List<string>();
            foreach (string part in parts)
            {
                if (!String.IsNullOrEmpty(part)) list.Add(part);
            }
            return String.Join(" · ", list);
        }

        /// <summary>Chip of a cell, null when the column is not a chip column.</summary>
        private ChipContent GetChipContent(DevExpress.XtraGrid.Columns.GridColumn column, SereServRowADO row)
        {
            if (row == null) return null;
            ChipContent chip = new ChipContent();
            if (column == colPatientName)
            {
                // name / gender, age, patient code / treatment code / emergency, priority, inpatient, patient type:
                // the tags have their own line under the treatment code, so that they do not widen the column
                chip.Title = row.TDL_PATIENT_NAME;
                chip.TitleColor = row.ROW_FORE_COLOR ?? CHIP2_TEXT;
                string age = String.IsNullOrEmpty(row.AGE_DISPLAY) ? null : FormatLang("PatientChip.Age", row.AGE_DISPLAY);
                chip.Info = JoinParts(row.TDL_PATIENT_GENDER_NAME, String.IsNullOrEmpty(age) ? row.AGE_DISPLAY : age, row.TDL_PATIENT_CODE);
                chip.Info2 = row.TDL_TREATMENT_CODE;
                if (row.IS_EMERGENCY_ROW) chip.TagLine.Add(new KeyValuePair<string, Color>(GetLang("PatientChip.Emergency"), TAG_EMERGENCY));
                if (row.IS_PRIORITY_ROW) chip.TagLine.Add(new KeyValuePair<string, Color>(GetLang("PatientChip.Priority"), TAG_PRIORITY));
                if (row.IS_INPATIENT_ROW) chip.TagLine.Add(new KeyValuePair<string, Color>(GetLang("PatientChip.Inpatient"), TAG_INPATIENT));
                if (!String.IsNullOrEmpty(row.PATIENT_TYPE_NAME)) chip.TagLine.Add(new KeyValuePair<string, Color>(row.PATIENT_TYPE_NAME, GetPatientTagColor(row.PATIENT_TAG)));
            }
            else if (column == colServiceName)
            {
                // service name, whole, on as many lines as it needs (struck out when not executed) / service code, amount and unit, price, accession /
                // note of the ordering doctor, whole; barcode and print icons on the rows of an imaging request
                // then the request: department and room / instruction time and request code (a request without service shows only these)
                chip.RequestLines.AddRange(GetRequestLines(row));
                if (row.IsServiceReqOnly) return chip;
                chip.Title = row.TDL_SERVICE_NAME;
                chip.TitleColor = row.ROW_FORE_COLOR ?? CHIP2_TEXT;
                chip.Strike = row.IS_NO_EXECUTE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                chip.Note = row.INSTRUCTION_NOTE;
                chip.WrapTitle = true;
                chip.HasActions = row.IS_IMAGING_ROW;
                string amount = row.AMOUNT.ToString("#,##0.####");
                chip.Info = JoinParts(row.TDL_SERVICE_CODE, String.IsNullOrEmpty(row.SERVICE_UNIT_NAME) ? amount : amount + " " + row.SERVICE_UNIT_NAME,
                    row.VIR_PRICE.HasValue ? FormatLang("ServiceChip.Price", row.VIR_PRICE.Value.ToString("#,##0.####")) : null);
                if (!String.IsNullOrEmpty(row.ACCESSION_NUMBER)) chip.BottomTags.Add(new KeyValuePair<string, Color>(FormatLang("ServiceChip.Accession", row.ACCESSION_NUMBER), TAG_NEUTRAL));
            }
            else if (column == colBeginTime)
            {
                // status icon at the left; "Bat dau" begin time / "Ket thuc" end time (dd/MM/yyyy HH:mm, label muted, time clear) / machine;
                // before the beginning the name of the status instead of the times
                chip.StatusIcon = GetStatusImage(row);
                if (!String.IsNullOrEmpty(row.BEGIN_TIME_DISPLAY)) chip.LabeledLines.Add(new KeyValuePair<string, string>(GetLang("ExecuteChip.Begin"), row.BEGIN_TIME_DISPLAY));
                if (!String.IsNullOrEmpty(row.END_TIME_DISPLAY)) chip.LabeledLines.Add(new KeyValuePair<string, string>(GetLang("ExecuteChip.End"), row.END_TIME_DISPLAY));
                chip.Footer = row.MACHINE_NAME;
                if (chip.LabeledLines.Count == 0) chip.StatusText = row.ROW_STATUS_NAME;
            }
            else
            {
                return null;
            }
            return chip;
        }

        private void DrawChipCell(DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            ChipContent content = GetChipContent(e.Column, gridViewSereServ.GetRow(e.RowHandle) as SereServRowADO);
            e.Appearance.FillRectangle(e.Cache, e.Bounds);
            e.Handled = true;
            // nothing to show: empty cell, no chip
            if (content == null || content.IsEmpty) return;
            Graphics g = e.Cache.Graphics;
            EnsureChipFonts(e.Appearance.GetFont());
            Rectangle chip = Rectangle.Inflate(e.Bounds, -CHIP2_MARGIN, -CHIP2_MARGIN);
            System.Drawing.Drawing2D.SmoothingMode oldMode = g.SmoothingMode;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (System.Drawing.Drawing2D.GraphicsPath path = RoundedRect(chip, CHIP2_RADIUS))
            using (SolidBrush backBrush = new SolidBrush(content.Back))
            {
                g.FillPath(backBrush, path);
            }
            Rectangle inner = new Rectangle(chip.X + CHIP2_PADDING, chip.Y, chip.Width - CHIP2_PADDING * 2 - (content.HasActions ? CHIP_ACTION_WIDTH : 0), chip.Height);
            if (content.HasActions) DrawServiceChipActions(g, e.Bounds, e.RowHandle);
            // title (the service name goes on as many lines as it needs); then the line of details, then the note; from the top
            if (content.LabeledLines.Count > 0 || !String.IsNullOrEmpty(content.Footer) || content.StatusIcon != null || !String.IsNullOrEmpty(content.StatusText))
            {
                DrawLabeledLines(g, content, inner);
                g.SmoothingMode = oldMode;
                return;
            }
            Font titleFont = content.Strike ? chipBoldStrikeFont : chipBoldFont;
            int tagsWidth = MeasureChipLine(null, chipSmallFont, content.TopTags);
            // lines wrap at the width the row height was computed for (CalcRowHeight), never wider than the chip
            int wrapWidth = Math.Min(inner.Width, GetChipWrapWidth(e.Column, content.HasActions));
            List<string> titles = content.WrapTitle ? WrapWords(content.Title, titleFont, wrapWidth - tagsWidth) : new List<string>();
            if (!content.WrapTitle && !String.IsNullOrEmpty(content.Title)) titles.Add(content.Title);
            if (titles.Count == 0 && content.TopTags.Count > 0) titles.Add("");
            int titleLines = titles.Count;
            bool hasInfo = !String.IsNullOrEmpty(content.Info) || content.BottomTags.Count > 0;
            int infoHeight = chipSmallFont.Height + 2;
            List<string> noteLines = WrapWords(content.Note, chipNoteFont, wrapWidth);
            bool hasInfo2 = !String.IsNullOrEmpty(content.Info2) || content.Info2Tags.Count > 0;
            bool hasTagLine = content.TagLine.Count > 0;
            List<string> requestLines = new List<string>();
            foreach (string text in content.RequestLines) requestLines.AddRange(WrapWords(text, chipSmallFont, wrapWidth));
            bool hasServicePart = titleLines > 0 || hasInfo || hasInfo2 || hasTagLine || noteLines.Count > 0;
            int divider = (hasServicePart && requestLines.Count > 0) ? CHIP_DIVIDER_SPACE : 0;
            // text from the top of the chip, so the lines of the chips of a row start at the same height
            int y = chip.Y + CHIP_TOP_PADDING;
            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            if (titleLines > 0)
            {
                Rectangle line = new Rectangle(inner.X, y, inner.Width, titleFont.Height);
                line.Width = DrawChipTags(g, content.TopTags, line);
                TextRenderer.DrawText(g, titles[0], titleFont, line, content.TitleColor, flags);
                y += titleFont.Height;
                for (int i = 1; i < titles.Count; i++)
                {
                    TextRenderer.DrawText(g, titles[i], titleFont, new Rectangle(inner.X, y, inner.Width, titleFont.Height), content.TitleColor, flags);
                    y += titleFont.Height;
                }
            }
            if (hasInfo)
            {
                Rectangle line = new Rectangle(inner.X, y, inner.Width, infoHeight);
                line.Width = DrawChipTags(g, content.BottomTags, line);
                TextRenderer.DrawText(g, content.Info ?? "", chipSmallFont, line, CHIP2_INFO, flags);
                y += infoHeight;
            }
            if (hasInfo2)
            {
                Rectangle line = new Rectangle(inner.X, y, inner.Width, infoHeight);
                line.Width = DrawChipTags(g, content.Info2Tags, line);
                TextRenderer.DrawText(g, content.Info2 ?? "", chipSmallFont, line, CHIP2_INFO, flags);
                y += infoHeight;
            }
            if (hasTagLine)
            {
                DrawChipTagsFromLeft(g, content.TagLine, new Rectangle(inner.X, y, inner.Width, infoHeight));
                y += infoHeight;
            }
            foreach (string noteLine in noteLines)
            {
                TextRenderer.DrawText(g, noteLine, chipNoteFont, new Rectangle(inner.X, y, inner.Width, chipNoteFont.Height), CHIP2_NOTE, flags);
                y += chipNoteFont.Height;
            }
            if (divider > 0)
            {
                using (Pen pen = new Pen(CHIP_DIVIDER))
                {
                    int middle = y + divider / 2;
                    g.DrawLine(pen, inner.X, middle, inner.Right, middle);
                }
                y += divider;
            }
            foreach (string requestLine in requestLines)
            {
                TextRenderer.DrawText(g, requestLine, chipSmallFont, new Rectangle(inner.X, y, inner.Width, chipSmallFont.Height), CHIP2_INFO, flags);
                y += chipSmallFont.Height;
            }
            g.SmoothingMode = oldMode;
        }

        /// <summary>Most lines the machine name of the execution chip wraps to; a longer name ends with "...".</summary>
        private const int FOOTER_MAX_LINES = 3;

        /// <summary>Room the status icon takes at the left of the lines of the execution chip.</summary>
        private const int STATUS_ICON_ROOM = CALL_CHIP_ICON + CALL_CHIP_ICON_GAP + 2;

        /// <summary>Lines of the machine name, wrapped between words to the width, at most FOOTER_MAX_LINES (the last one then ends with "...").</summary>
        private List<string> WrapFooter(string footer, int width)
        {
            List<string> lines = WrapWords(footer, chipSmallFont, Math.Max(1, width));
            if (lines.Count <= FOOTER_MAX_LINES) return lines;
            List<string> kept = lines.GetRange(0, FOOTER_MAX_LINES);
            // the rest of the name goes on the last line, which the drawing cuts with "..."
            kept[FOOTER_MAX_LINES - 1] = String.Join(" ", lines.GetRange(FOOTER_MAX_LINES - 1, lines.Count - FOOTER_MAX_LINES + 1));
            return kept;
        }

        /// <summary>Number of text lines of the execution chip: a label line and a value line per time, the status text, the machine lines.</summary>
        private int GetLabeledLineCount(ChipContent content, int textWidth)
        {
            return content.LabeledLines.Count * 2 + WrapFooter(content.Footer, textWidth).Count + (String.IsNullOrEmpty(content.StatusText) ? 0 : 1);
        }

        /// <summary>
        /// Lines "label" then "value" under it (label muted, value in the text colour), and a muted footer line, from the top of the chip;
        /// the value goes under its label so that the column stays narrow.
        /// </summary>
        private void DrawLabeledLines(Graphics g, ChipContent content, Rectangle inner)
        {
            int lineHeight = chipSmallFont.Height + 2;
            bool hasStatusText = !String.IsNullOrEmpty(content.StatusText);
            int y = inner.Y + CHIP_TOP_PADDING;
            // status icon at the left of the first line; the lines start after it
            if (content.StatusIcon != null)
            {
                g.DrawImage(content.StatusIcon, new Rectangle(inner.X, y + (lineHeight - CALL_CHIP_ICON) / 2, CALL_CHIP_ICON, CALL_CHIP_ICON));
                inner = new Rectangle(inner.X + CALL_CHIP_ICON + CALL_CHIP_ICON_GAP + 2, inner.Y, Math.Max(0, inner.Width - CALL_CHIP_ICON - CALL_CHIP_ICON_GAP - 2), inner.Height);
            }
            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            if (hasStatusText)
            {
                TextRenderer.DrawText(g, content.StatusText, chipSmallFont, new Rectangle(inner.X, y, inner.Width, lineHeight), CHIP2_INFO, flags);
                y += lineHeight;
            }
            foreach (KeyValuePair<string, string> pair in content.LabeledLines)
            {
                TextRenderer.DrawText(g, pair.Key ?? "", chipSmallFont, new Rectangle(inner.X, y, inner.Width, lineHeight), CHIP2_LABEL, flags);
                y += lineHeight;
                TextRenderer.DrawText(g, pair.Value ?? "", chipSmallFont, new Rectangle(inner.X, y, inner.Width, lineHeight), CHIP2_TEXT, flags);
                y += lineHeight;
            }
            // the machine name wraps under the times (at most FOOTER_MAX_LINES lines), so it does not widen the column
            foreach (string footerLine in WrapFooter(content.Footer, inner.Width))
            {
                TextRenderer.DrawText(g, footerLine, chipSmallFont, new Rectangle(inner.X, y, inner.Width, lineHeight), CHIP2_INFO, flags);
                y += lineHeight;
            }
        }

        /// <summary>Lines of the request in the service chip: department · room; instruction time · request code.</summary>
        private static List<string> GetRequestLines(SereServRowADO row)
        {
            List<string> lines = new List<string>();
            string place = JoinParts(row.REQUEST_DEPARTMENT_NAME, row.REQUEST_ROOM_NAME);
            string time = JoinParts(row.INTRUCTION_TIME_DISPLAY, row.SERVICE_REQ_CODE);
            if (!String.IsNullOrEmpty(place)) lines.Add(place);
            if (!String.IsNullOrEmpty(time)) lines.Add(time);
            return lines;
        }

        /// <summary>Room kept on the right when the lines of a chip wrap (the cell can be a few pixels narrower than the column).</summary>
        private const int CHIP_WRAP_SLACK = 4;

        /// <summary>Width the lines of a chip of the column wrap to; the same when the row height is computed and when the chip is drawn.</summary>
        private int GetChipWrapWidth(DevExpress.XtraGrid.Columns.GridColumn column, bool hasActions)
        {
            return column.VisibleWidth - (CHIP2_MARGIN + CHIP2_PADDING) * 2 - (hasActions ? CHIP_ACTION_WIDTH : 0) - CHIP_WRAP_SLACK;
        }

        /// <summary>Height of the text of a chip drawn by DrawChipCell (title, details, note, divider, request lines).</summary>
        private int MeasureChipTextHeight(ChipContent content, int wrapWidth)
        {
            Font titleFont = content.Strike ? chipBoldStrikeFont : chipBoldFont;
            int tagsWidth = MeasureChipLine(null, chipSmallFont, content.TopTags);
            int titleLines = content.WrapTitle ? WrapWords(content.Title, titleFont, wrapWidth - tagsWidth).Count : (String.IsNullOrEmpty(content.Title) ? 0 : 1);
            if (titleLines == 0 && content.TopTags.Count > 0) titleLines = 1;
            int infoHeight = chipSmallFont.Height + 2;
            bool hasInfo = !String.IsNullOrEmpty(content.Info) || content.BottomTags.Count > 0;
            bool hasInfo2 = !String.IsNullOrEmpty(content.Info2) || content.Info2Tags.Count > 0;
            bool hasTagLine = content.TagLine.Count > 0;
            int noteLines = WrapWords(content.Note, chipNoteFont, wrapWidth).Count;
            int requestLines = 0;
            foreach (string text in content.RequestLines) requestLines += WrapWords(text, chipSmallFont, wrapWidth).Count;
            bool hasServicePart = titleLines > 0 || hasInfo || hasInfo2 || hasTagLine || noteLines > 0;
            return titleLines * titleFont.Height + (hasInfo ? infoHeight : 0) + (hasInfo2 ? infoHeight : 0) + (hasTagLine ? infoHeight : 0) + noteLines * chipNoteFont.Height
                + ((hasServicePart && requestLines > 0) ? CHIP_DIVIDER_SPACE : 0) + requestLines * chipSmallFont.Height;
        }

        /// <summary>Text broken between words into lines of at most width (GDI may break inside a Vietnamese word).</summary>
        private static List<string> WrapWords(string text, Font font, int width)
        {
            List<string> lines = new List<string>();
            if (String.IsNullOrEmpty(text)) return lines;
            string line = null;
            foreach (string word in text.Split(' '))
            {
                if (word.Length == 0) continue;
                string next = line == null ? word : line + " " + word;
                if (line != null && TextRenderer.MeasureText(next, font).Width > width)
                {
                    lines.Add(line);
                    line = word;
                }
                else
                {
                    line = next;
                }
            }
            if (line != null) lines.Add(line);
            return lines;
        }

        /// <summary>
        /// A row whose chips need more lines than the row has is made taller, so that everything shows whole:
        /// the service chip (name, details, note of the ordering doctor, request lines), the patient chip (with its line of tags)
        /// and the execution chip (label and time on two lines);
        /// the other rows keep the height of three text lines.
        /// </summary>
        private void gridViewSereServ_CalcRowHeight(object sender, DevExpress.XtraGrid.Views.Grid.RowHeightEventArgs e)
        {
            try
            {
                if (e.RowHandle < 0) return;
                SereServRowADO row = gridViewSereServ.GetRow(e.RowHandle) as SereServRowADO;
                if (row == null) return;
                EnsureChipFonts(gridViewSereServ.Appearance.Row.GetFont());
                int extra = CHIP_TOP_PADDING * 2 + CHIP2_MARGIN * 2 + 2;
                int needed = 0;
                // the chips as they are drawn: same text, same wrap width as DrawChipCell
                foreach (DevExpress.XtraGrid.Columns.GridColumn column in new[] { colServiceName, colPatientName })
                {
                    if (!column.Visible) continue;
                    ChipContent content = GetChipContent(column, row);
                    if (content == null || content.IsEmpty) continue;
                    int width = GetChipWrapWidth(column, content.HasActions);
                    if (width <= 0) continue;
                    needed = Math.Max(needed, MeasureChipTextHeight(content, width) + extra);
                }
                if (colBeginTime.Visible)
                {
                    ChipContent execute = GetChipContent(colBeginTime, row);
                    if (execute != null && !execute.IsEmpty)
                    {
                        // the lines are drawn right of the status icon
                        int textWidth = GetChipWrapWidth(colBeginTime, false) - (execute.StatusIcon != null ? STATUS_ICON_ROOM : 0);
                        needed = Math.Max(needed, GetLabeledLineCount(execute, textWidth) * (chipSmallFont.Height + 2) + extra);
                    }
                }
                if (needed > e.RowHeight) e.RowHeight = needed;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        #region Barcode and print icons of the service chip
        private const int CHIP_ACTION_ICON = 16;
        /// <summary>Width kept at the right end of the service chip for the two icons.</summary>
        private const int CHIP_ACTION_WIDTH = CHIP_ACTION_ICON + 10;
        private Image barcodeImage, printImage;

        /// <summary>The two icons, one above the other, at the right end of the service chip of a cell.</summary>
        private void GetServiceChipActionBounds(Rectangle cell, out Rectangle barcode, out Rectangle print)
        {
            Rectangle chip = Rectangle.Inflate(cell, -CHIP2_MARGIN, -CHIP2_MARGIN);
            int size = CHIP_ACTION_ICON + 4;
            int x = chip.Right - CHIP2_PADDING / 2 - size;
            int middle = chip.Y + chip.Height / 2;
            barcode = new Rectangle(x, middle - size - 1, size, size);
            print = new Rectangle(x, middle + 1, size, size);
        }

        /// <summary>Icon of the service chip at a point of the grid, None when the row has no icons or the point is elsewhere.</summary>
        private ServiceChipAction GetServiceChipActionAt(int rowHandle, Point location)
        {
            SereServRowADO row = gridViewSereServ.GetRow(rowHandle) as SereServRowADO;
            if (row == null || row.IsServiceReqOnly || !row.IS_IMAGING_ROW) return ServiceChipAction.None;
            DevExpress.XtraGrid.Views.Grid.ViewInfo.GridViewInfo info = gridViewSereServ.GetViewInfo() as DevExpress.XtraGrid.Views.Grid.ViewInfo.GridViewInfo;
            DevExpress.XtraGrid.Views.Grid.ViewInfo.GridCellInfo cell = info != null ? info.GetGridCellInfo(rowHandle, colServiceName) : null;
            if (cell == null) return ServiceChipAction.None;
            Rectangle barcode, print;
            GetServiceChipActionBounds(cell.Bounds, out barcode, out print);
            if (barcode.Contains(location)) return ServiceChipAction.Barcode;
            if (print.Contains(location)) return ServiceChipAction.Print;
            return ServiceChipAction.None;
        }

        /// <summary>Flat icons, no border; a light rounded background behind the icon under the mouse.</summary>
        private void DrawServiceChipActions(Graphics g, Rectangle cell, int rowHandle)
        {
            if (barcodeImage == null) barcodeImage = DevExpress.Images.ImageResourceCache.Default.GetImage(BARCODE_IMAGE);
            if (printImage == null) printImage = DevExpress.Images.ImageResourceCache.Default.GetImage(PRINT_IMAGE);
            Rectangle barcode, print;
            GetServiceChipActionBounds(cell, out barcode, out print);
            DrawChipAction(g, barcode, barcodeImage, rowHandle == hotActionRowHandle && hotAction == ServiceChipAction.Barcode);
            DrawChipAction(g, print, printImage, rowHandle == hotActionRowHandle && hotAction == ServiceChipAction.Print);
        }

        private void DrawChipAction(Graphics g, Rectangle bounds, Image image, bool hot)
        {
            if (hot)
            {
                using (System.Drawing.Drawing2D.GraphicsPath path = RoundedRect(bounds, 4))
                using (SolidBrush brush = new SolidBrush(CHIP_BACK_HOT))
                {
                    g.FillPath(brush, path);
                }
            }
            if (image != null)
            {
                g.DrawImage(image, new Rectangle(bounds.X + (bounds.Width - CHIP_ACTION_ICON) / 2, bounds.Y + (bounds.Height - CHIP_ACTION_ICON) / 2, CHIP_ACTION_ICON, CHIP_ACTION_ICON));
            }
        }
        #endregion

        /// <summary>Tags from the right end of a line, right to left; returns the width left for the text.</summary>
        private int DrawChipTags(Graphics g, List<KeyValuePair<string, Color>> tags, Rectangle line)
        {
            int right = line.Right;
            for (int i = tags.Count - 1; i >= 0; i--)
            {
                if (String.IsNullOrEmpty(tags[i].Key)) continue;
                Size size = TextRenderer.MeasureText(tags[i].Key, chipSmallFont);
                int height = Math.Min(line.Height - 2, size.Height + 1);
                Rectangle tag = new Rectangle(right - size.Width - CHIP2_TAG_PADDING, line.Y + (line.Height - height) / 2, size.Width + CHIP2_TAG_PADDING, height);
                if (tag.X < line.X) break;
                // secondary information: light background, text in the colour of the tag; only "Cap cuu" stays solid red
                bool solid = tags[i].Value == TAG_EMERGENCY;
                using (System.Drawing.Drawing2D.GraphicsPath path = RoundedRect(tag, 6))
                using (SolidBrush brush = new SolidBrush(solid ? tags[i].Value : Color.FromArgb(TAG_SOFT_ALPHA, tags[i].Value)))
                {
                    g.FillPath(brush, path);
                }
                TextRenderer.DrawText(g, tags[i].Key, chipSmallFont, tag, solid ? Color.White : tags[i].Value,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                right = tag.X - CHIP2_TAG_GAP;
            }
            return Math.Max(0, right - line.X);
        }

        /// <summary>Tags from the left of a line, left to right; tags that do not fit are not drawn.</summary>
        private void DrawChipTagsFromLeft(Graphics g, List<KeyValuePair<string, Color>> tags, Rectangle line)
        {
            int left = line.X;
            foreach (KeyValuePair<string, Color> item in tags)
            {
                if (String.IsNullOrEmpty(item.Key)) continue;
                Size size = TextRenderer.MeasureText(item.Key, chipSmallFont);
                int height = Math.Min(line.Height - 2, size.Height + 1);
                Rectangle tag = new Rectangle(left, line.Y + (line.Height - height) / 2, size.Width + CHIP2_TAG_PADDING, height);
                if (tag.Right > line.Right) break;
                // secondary information: light background, text in the colour of the tag; only "Cap cuu" stays solid red
                bool solid = item.Value == TAG_EMERGENCY;
                using (System.Drawing.Drawing2D.GraphicsPath path = RoundedRect(tag, 6))
                using (SolidBrush brush = new SolidBrush(solid ? item.Value : Color.FromArgb(TAG_SOFT_ALPHA, item.Value)))
                {
                    g.FillPath(brush, path);
                }
                TextRenderer.DrawText(g, item.Key, chipSmallFont, tag, solid ? Color.White : item.Value,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                left = tag.Right + CHIP2_TAG_GAP;
            }
        }

        /// <summary>Width of a line of a chip: text plus its tags.</summary>
        private int MeasureChipLine(string text, Font font, List<KeyValuePair<string, Color>> tags)
        {
            int width = TextRenderer.MeasureText(text ?? "", font).Width;
            foreach (KeyValuePair<string, Color> tag in tags)
            {
                if (String.IsNullOrEmpty(tag.Key)) continue;
                width += TextRenderer.MeasureText(tag.Key, chipSmallFont).Width + CHIP2_TAG_PADDING + CHIP2_TAG_GAP;
            }
            return width;
        }

        /// <summary>Width of a chip column for the rows of the page, at most maxWidth.</summary>
        private int GetChipColumnWidth(DevExpress.XtraGrid.Columns.GridColumn column, List<SereServRowADO> data, int rowCount, int maxWidth, Font font)
        {
            EnsureChipFonts(font);
            int width = 0;
            // lines that cannot wrap (details, tags): the column is at least as wide as they need, whatever maxWidth
            int fixedWidth = 0;
            for (int i = 0; i < rowCount; i++)
            {
                ChipContent chip = GetChipContent(column, data[i]);
                if (chip == null || chip.IsEmpty) continue;
                int line1 = MeasureChipLine(chip.Title, chipBoldFont, chip.TopTags);
                int line2 = MeasureChipLine(chip.Info, chipSmallFont, chip.BottomTags);
                int line3 = MeasureChipLine(chip.Info2, chipSmallFont, chip.Info2Tags);
                // the line of tags: the gap after the last tag is not part of the line
                int line4 = chip.TagLine.Count > 0 ? MeasureChipLine(null, chipSmallFont, chip.TagLine) - CHIP2_TAG_GAP : 0;
                int actions = chip.HasActions ? CHIP_ACTION_WIDTH : 0;
                width = Math.Max(width, Math.Max(Math.Max(line1, line4), Math.Max(line2, line3)) + actions);
                fixedWidth = Math.Max(fixedWidth, Math.Max(Math.Max(line2, line3), line4) + actions);
                int statusIcon = chip.StatusIcon != null ? CALL_CHIP_ICON + CALL_CHIP_ICON_GAP + 2 : 0;
                if (!String.IsNullOrEmpty(chip.StatusText)) width = Math.Max(width, statusIcon + TextRenderer.MeasureText(chip.StatusText, chipSmallFont).Width);
                // label and time are on lines of their own: the widest of them
                foreach (KeyValuePair<string, string> pair in chip.LabeledLines)
                {
                    width = Math.Max(width, statusIcon + Math.Max(TextRenderer.MeasureText(pair.Key ?? "", chipSmallFont).Width, TextRenderer.MeasureText(pair.Value ?? "", chipSmallFont).Width));
                }
                // the machine name wraps to the width of the times: it does not widen the column
            }
            int padding = (CHIP2_MARGIN + CHIP2_PADDING) * 2 + 2;
            return Math.Max(Math.Min(maxWidth, width + padding), fixedWidth + padding);
        }

        /// <summary>
        /// Captions of the columns that hold a chip of several fields: on screen the name of the chip,
        /// in Excel the name of the field of the column (the other fields of the chip are exported as their own columns).
        /// </summary>
        private void SetChipCaptions(bool forExport)
        {
            try
            {
                if (forExport)
                {
                    colCall.Caption = GetLang("UCExecuteRoomV2.colCall.Caption");
                    colBeginTime.Caption = GetLang("UCExecuteRoomV2.colBeginTime.Caption");
                    return;
                }
                callChipLabel = GetLang("UCExecuteRoomV2.colCall.Caption");
                colCall.Caption = GetLang("UCExecuteRoomV2.colSTT.Caption");
                colCall.ToolTip = GetLang("UCExecuteRoomV2.colCallChip.ToolTip");
                colBeginTime.Caption = GetLang("UCExecuteRoomV2.colExecuteChip.Caption");
                colBeginTime.ToolTip = GetLang("UCExecuteRoomV2.colExecuteChip.ToolTip");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        /// <summary>The call chip fills the cell, with the margin of the other chips.</summary>
        private Rectangle GetCallChipBounds(Rectangle cell)
        {
            return Rectangle.Inflate(cell, -CHIP2_MARGIN, -CHIP2_MARGIN);
        }

        private System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
        #endregion

        /// <summary>
        /// Widen the service code column so that the longest code of the page is fully visible.
        /// </summary>
        private void FitServiceCodeColumn(List<SereServRowADO> rows)
        {
            try
            {
                if (serviceCodeDesignWidth == 0) serviceCodeDesignWidth = colServiceCode.Width;
                Font font = DevExpress.Utils.AppearanceObject.DefaultFont;
                int width = serviceCodeDesignWidth;
                if (rows != null)
                {
                    HashSet<string> codes = new HashSet<string>();
                    foreach (SereServRowADO row in rows)
                    {
                        if (!String.IsNullOrEmpty(row.TDL_SERVICE_CODE)) codes.Add(row.TDL_SERVICE_CODE);
                    }
                    foreach (string code in codes)
                    {
                        width = Math.Max(width, TextRenderer.MeasureText(code, font).Width + 12);
                    }
                }
                colServiceCode.Width = width;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Default order of the columns shown: number and call, patient (with treatment code), service (with the request),
        /// execution (with status).
        /// </summary>
        private void SetGridColumnOrder()
        {
            try
            {
                LogColumnOrder("before order");
                DevExpress.XtraGrid.Columns.GridColumn[] order = { colCall, colPatientName, colServiceName, colBeginTime };
                // the check box column of the grid (DX$CheckboxSelectorColumn) is a visible column at index 0 once the grid
                // is shown: the order starts after it, else the first column is pushed to the end
                int start = 0;
                foreach (DevExpress.XtraGrid.Columns.GridColumn column in gridViewSereServ.VisibleColumns)
                {
                    if (column.FieldName != null && column.FieldName.StartsWith("DX$")) start = Math.Max(start, column.VisibleIndex + 1);
                }
                for (int i = 0; i < order.Length; i++)
                {
                    order[i].VisibleIndex = start + i;
                }
                LogColumnOrder("after order");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Last column widened to fill the grid, and by how much (taken off before the widths are measured).</summary>
        private DevExpress.XtraGrid.Columns.GridColumn stretchedColumn = null;
        private int stretchExtra = 0;
        /// <summary>Most the last column gives back when the columns are a few pixels wider than the grid, and its narrowest width then.</summary>
        private const int STRETCH_SHRINK_MAX = 8;
        private const int STRETCH_MIN_WIDTH = 60;

        /// <summary>
        /// The last visible column takes the room left on the right of the grid (the list column can be wider than the
        /// columns because of the filter and the status cards), so the grid has no empty area.
        /// </summary>
        private void StretchLastColumn()
        {
            try
            {
                if (gridViewSereServ.VisibleColumns.Count == 0) return;
                // the room goes to the service column (its name then wraps on fewer lines), not to the execution chip,
                // which stays as narrow as its times; without the service column, to the last column
                DevExpress.XtraGrid.Columns.GridColumn last = colServiceName.Visible ? colServiceName
                    : gridViewSereServ.VisibleColumns[gridViewSereServ.VisibleColumns.Count - 1];
                if (stretchedColumn != null)
                {
                    stretchedColumn.Width = Math.Max(10, stretchedColumn.Width - stretchExtra);
                    stretchedColumn = null;
                    stretchExtra = 0;
                }
                // the visible columns include the check box column of the grid
                int columns = GetVisibleColumnsWidth();
                // current width of the grid (its view info is still the old one during a resize), less the borders; the
                // slim scroll bar is outside the grid (InitGridScrollBar), the grid's own one only before it is set up
                int available = gridControlSereServ.ClientSize.Width - (gridScrollBar != null ? 0 : SystemInformation.VerticalScrollBarWidth) - 4;
                int extra = available - columns;
                // a few pixels too many: the last column (a chip with room inside) gives them, so the grid does not scroll sideways
                if (extra == 0 || (extra < 0 && (-extra > STRETCH_SHRINK_MAX || last.Width + extra < STRETCH_MIN_WIDTH))) return;
                last.Width += extra;
                stretchedColumn = last;
                stretchExtra = extra;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Second pass once the layout has settled: on the first load the grid still had its designer width when the panel
        /// was fitted, so the list column came out too wide and the last column filled the extra room
        /// (it was right only after the next reload). The panel is fitted again with the real widths, then the last column.
        /// </summary>
        private void RefitListAfterLayout()
        {
            try
            {
                FitPanelToGrid();
                StretchLastColumn();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Width of the visible columns, the check box column of the grid included (it is one of the visible columns).</summary>
        private int GetVisibleColumnsWidth()
        {
            int width = 0;
            bool selector = false;
            foreach (DevExpress.XtraGrid.Columns.GridColumn column in gridViewSereServ.VisibleColumns)
            {
                width += column.Width;
                if (column.FieldName != null && column.FieldName.StartsWith("DX$")) selector = true;
            }
            if (!selector) width += gridViewSereServ.OptionsSelection.CheckBoxSelectorColumnWidth;
            return width;
        }

        /// <summary>The column order was set again once the grid got its first data.</summary>
        private bool isColumnOrderAppliedAfterBind = false;

        /// <summary>Visible columns in their order, in the log (to find what moves a column when the order is wrong).</summary>
        private void LogColumnOrder(string stage)
        {
            try
            {
                List<string> names = new List<string>();
                foreach (DevExpress.XtraGrid.Columns.GridColumn column in gridViewSereServ.VisibleColumns) names.Add(column.Name + "=" + column.VisibleIndex);
                Inventec.Common.Logging.LogSystem.Info("UCExecuteRoomV2 column order (" + stage + "): " + String.Join(", ", names));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>A column moved: its place and the call stack in the log (a drag by the user shows the mouse events).</summary>
        private void gridViewSereServ_ColumnPositionChanged(object sender, EventArgs e)
        {
            try
            {
                DevExpress.XtraGrid.Columns.GridColumn column = sender as DevExpress.XtraGrid.Columns.GridColumn;
                string stack = Environment.StackTrace;
                if (stack.Length > 1500) stack = stack.Substring(0, 1500);
                Inventec.Common.Logging.LogSystem.Info("UCExecuteRoomV2 column moved: " + (column != null ? column.Name + "=" + column.VisibleIndex : "") + "\n" + stack);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Images of the two button columns (DevExpress image gallery).</summary>
        private void InitGridButtonImages()
        {
            try
            {
                repositoryItemBtnBarcode.Buttons[0].Image = DevExpress.Images.ImageResourceCache.Default.GetImage(BARCODE_IMAGE);
                repositoryItemBtnPrint.Buttons[0].Image = DevExpress.Images.ImageResourceCache.Default.GetImage(PRINT_IMAGE);
                gridViewSereServ.CustomRowCellEdit -= gridViewSereServ_CustomRowCellEdit;
                gridViewSereServ.CustomRowCellEdit += gridViewSereServ_CustomRowCellEdit;
                gridViewSereServ.ColumnPositionChanged -= gridViewSereServ_ColumnPositionChanged;
                gridViewSereServ.ColumnPositionChanged += gridViewSereServ_ColumnPositionChanged;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Text columns fitted to the data of the page: as wide as the longest value (and the caption), at most
        /// TEXT_COLUMN_MAX_CHARS characters (SERVICE_NAME_MAX_CHARS for the service name).
        /// </summary>
        private void FitTextColumns(List<SereServRowADO> data)
        {
            try
            {
                Font font = gridViewSereServ.Appearance.Row.GetFont() ?? DevExpress.Utils.AppearanceObject.DefaultFont;
                Font headerFont = gridViewSereServ.Appearance.HeaderPanel.GetFont() ?? font;
                int charWidth = Math.Max(1, TextRenderer.MeasureText(new string('a', 20), font).Width / 20);
                // values are read from the rows (the grid may not be bound yet when the screen loads)
                Dictionary<DevExpress.XtraGrid.Columns.GridColumn, Func<SereServRowADO, string>> columns = new Dictionary<DevExpress.XtraGrid.Columns.GridColumn, Func<SereServRowADO, string>>();
                columns[colRoom] = o => o.REQUEST_ROOM_NAME;
                columns[colPatientType] = o => o.PATIENT_TYPE_NAME;
                columns[colMachine] = o => o.MACHINE_NAME;
                int rows = data != null ? Math.Min(data.Count, TEXT_COLUMN_FIT_ROWS) : 0;
                foreach (KeyValuePair<DevExpress.XtraGrid.Columns.GridColumn, Func<SereServRowADO, string>> pair in columns)
                {
                    int max = charWidth * (pair.Key == colServiceName ? SERVICE_NAME_MAX_CHARS : TEXT_COLUMN_MAX_CHARS);
                    int width = TextRenderer.MeasureText(pair.Key.GetCaption() ?? "", headerFont).Width;
                    HashSet<string> texts = new HashSet<string>();
                    for (int i = 0; i < rows && width < max; i++)
                    {
                        string text = pair.Value(data[i]);
                        if (!String.IsNullOrEmpty(text) && texts.Add(text)) width = Math.Max(width, TextRenderer.MeasureText(text, font).Width);
                    }
                    pair.Key.Width = Math.Min(max, width) + 16;
                }
                // chip columns: longest line of the chip with its tags, at least the caption
                foreach (DevExpress.XtraGrid.Columns.GridColumn chipColumn in new DevExpress.XtraGrid.Columns.GridColumn[] { colPatientName, colServiceName, colBeginTime })
                {
                    int maxChars = chipColumn == colServiceName ? SERVICE_NAME_MAX_CHARS
                        : (chipColumn == colPatientName ? PATIENT_CHIP_MAX_CHARS : INFO_CHIP_MAX_CHARS);
                    int max = charWidth * maxChars;
                    int caption = TextRenderer.MeasureText(chipColumn.GetCaption() ?? "", headerFont).Width + 16;
                    chipColumn.Width = Math.Max(caption, data != null ? GetChipColumnWidth(chipColumn, data, rows, max, font) : caption);
                }
                // the patient panel takes the room the columns do not use; the last column fills what is left
                stretchedColumn = null;
                stretchExtra = 0;
                FitPanelToGrid();
                // after the layout has taken the new panel width
                if (IsHandleCreated) BeginInvoke(new Action(RefitListAfterLayout));
                else StretchLastColumn();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
