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
using System;
using System.Collections.Generic;
using System.Drawing;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Patient panel as four cards (patient, insurance, diagnosis, treatment). The information labels are still filled
    /// as before and stay hidden; the cards are built from their text. Empty lines and empty cards are not shown.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private static readonly Color PATIENT_PANEL_BACK = Color.FromArgb(238, 241, 245);
        /// <summary>Smallest width of the card view.</summary>
        private const int PATIENT_CARDS_MIN_WIDTH = 200;
        /// <summary>Width of the panel taken by its border and padding.</summary>
        private const int PATIENT_PANEL_PADDING = 12;
        private PatientCardView patientCardView = null;
        private LayoutControlItem lciPatientCards = null;
        /// <summary>Examination room: phone and "TT xu tri" are shown.</summary>
        private bool patientCardExam = false;
        /// <summary>Examination ended with "Ket thuc dieu tri": type and result of the end, transfer place are shown.</summary>
        private bool patientCardTreatmentEnd = false;
        /// <summary>Patient type of the focused row (PatientTag), colour of the patient type tag.</summary>
        private int patientCardTag = 0;
        /// <summary>Expiry of the health insurance card (its own line: a "/" between number and date would mix with the date).</summary>
        private string patientCardHeinExpiry = null;
        /// <summary>Width of the card view when the screen has no room to spare (the width of the panel with the label lines).</summary>
        private int patientCardsBaseWidth = 0;
        private bool isFittingPanel = false;
        /// <summary>The patient panel takes at most this share of the right column; the rest goes to the tabs below.</summary>
        private const double PATIENT_PANEL_MAX_SHARE = 0.65;
        private const int PATIENT_PANEL_MIN_HEIGHT = 80;

        /// <summary>Hides the label lines of the patient panel and puts the card view in their place.</summary>
        private void InitPatientCards()
        {
            try
            {
                if (patientCardView != null) return;
                patientCardView = new PatientCardView();
                patientCardView.Name = "patientCardView";
                patientCardView.BackColor = PATIENT_PANEL_BACK;
                patientCardView.Font = DevExpress.Utils.AppearanceObject.DefaultFont;
                patientCardView.NaturalHeightChanged += patientCardView_NaturalHeightChanged;
                layoutControl1.BeginUpdate();
                try
                {
                    List<BaseLayoutItem> items = new List<BaseLayoutItem>();
                    foreach (BaseLayoutItem item in lcgPatientInfo.Items) items.Add(item);
                    foreach (BaseLayoutItem item in items)
                    {
                        item.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    }
                    // no caption bar or border around the patient cards: the room goes to the cards and the chips below
                    lcgPatientInfo.GroupBordersVisible = false;
                    lcgPatientInfo.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
                    lcgPatientInfo.Spacing = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
                    lciPatientCards = lcgPatientInfo.AddItem(String.Empty, patientCardView);
                    lciPatientCards.Name = "lciPatientCards";
                    lciPatientCards.TextVisible = false;
                    lciPatientCards.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
                    lciPatientCards.SizeConstraintsType = SizeConstraintsType.Custom;
                    // as wide as the panel was: the screen keeps its share between the list and the panel
                    // base width from the HIS font (about 44 characters), not from the panel at load: the filter changes the share of the columns
                    patientCardsBaseWidth = Math.Max(PATIENT_CARDS_MIN_WIDTH, System.Windows.Forms.TextRenderer.MeasureText(new string('a', 44), DevExpress.Utils.AppearanceObject.DefaultFont).Width);
                    lciPatientCards.MinSize = new Size(patientCardsBaseWidth, 60);
                    lciPatientCards.MaxSize = new Size(patientCardsBaseWidth, 0);
                    // the panel width follows the grid (FitPanelToGrid): no splitter between the list and the panel;
                    // its height follows the cards (FitPatientPanelHeight): no splitter between the panel and the tabs
                    splitterMain.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    splitterInfo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                }
                finally
                {
                    layoutControl1.EndUpdate();
                }
                RefreshPatientCards();
                FitPanelToGrid();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// The list column is as wide as the grid needs (its visible columns, check box column, scroll bar), never narrower
        /// than a filter of one box column or the compact filter; the room left goes to the patient panel.
        /// Without room to spare the panel keeps its base width and the grid scrolls.
        /// </summary>
        private void FitPanelToGrid()
        {
            if (lciPatientCards == null || isFittingPanel) return;
            // the Load builds the layout in one update: the widths are read once at the end (EndLayoutBatch)
            if (isLayoutBatch)
            {
                isPanelFitDeferred = true;
                return;
            }
            isFittingPanel = true;
            try
            {
                // visible columns with the check box column, without the room the last column took to fill the grid
                int columns = GetVisibleColumnsWidth();
                if (stretchedColumn != null && stretchedColumn.Visible) columns -= stretchExtra;
                int gridNeeded = columns + GridScrollRoom + 4;
                int listWidth = GetListColumnWidth();
                int listNeeded = gridNeeded + Math.Max(0, listWidth - GridOuterWidth);
                int total = listWidth + lcgPatientInfo.Width;
                // the list column is as wide as the grid needs whatever the filter state: the filter fits in it (one box column at
                // least, more when the grid is wide), so collapsing or expanding the filter never moves the patient panel
                int filterFloor = Math.Max(GetFilterTableWidth(1), GetSingleRowFilterMinWidth(total));
                // the row of status cards is in the list column too
                int cardsWidth = 8;
                foreach (LayoutControlItem card in new LayoutControlItem[] { lciBtnCardNotFinished, lciBtnCardAll, lciBtnCardWait, lciBtnCardDoing, lciBtnCardDone, lciBtnCardMissCall })
                {
                    if (card.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Never) cardsWidth += card.MinSize.Width;
                }
                // the status chips (in the item of "Tat ca", the other card items hidden): their width on one line
                if (statusChipBar != null) cardsWidth = Math.Max(cardsWidth, statusChipBar.SingleLineWidth + 8);
                // the row under the list (page info, paging, "Xuat Excel") too: the paging scrolls when it gets less
                cardsWidth = Math.Max(cardsWidth, PagingRowWidth);
                listNeeded = Math.Max(listNeeded, Math.Max(filterFloor, cardsWidth));
                int width = Math.Max(patientCardsBaseWidth, total - listNeeded - PATIENT_PANEL_PADDING);
                // a panel 1-2 pixels wider is not worth a new layout (the last column fills it); a narrower one always is:
                // else the grid would miss those pixels and scroll sideways
                int current = lciPatientCards.MinSize.Width;
                if (width == current || (width > current && width - current <= 2)) return;
                // first the filter for the new list width (its boxes would hold the list column wide), then the panel
                listWidthOverride = total - width - PATIENT_PANEL_PADDING;
                try
                {
                    filterTableSignature = null;
                    ArrangeFilterTable();
                }
                finally
                {
                    listWidthOverride = 0;
                }
                lciPatientCards.MaxSize = new Size(width, lciPatientCards.MaxSize.Height);
                lciPatientCards.MinSize = new Size(width, lciPatientCards.MinSize.Height);
                // the layout cannot be wider than the screen: when the list column needs more than estimated, the panel gives way
                ArrangeBottomBar();
                int over = layoutControl1.Root.MinSize.Width - layoutControl1.ClientSize.Width;
                if (over > 0 && width - over >= patientCardsBaseWidth)
                {
                    lciPatientCards.MinSize = new Size(width - over, lciPatientCards.MinSize.Height);
                    lciPatientCards.MaxSize = new Size(width - over, lciPatientCards.MaxSize.Height);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                isFittingPanel = false;
            }
        }

        /// <summary>
        /// Width of the list column for a filter table of columns box columns: first column (time / patient box), the boxes,
        /// the button column and the paddings of the group (the same sums as ArrangeFilterTable).
        /// </summary>
        private int GetFilterTableWidth(int columns)
        {
            bool isRange = lciDtTimeTo.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            int first = Math.Max(filterTimeTypeWidth + filterDateFromMin + (isRange ? filterDateToWidth : 0), filterFirstBoxMin);
            return first + GetFilterButtonsWidth() + columns * Math.Max(filterOtherMin, 1) + lcgFilter.Padding.Left + lcgFilter.Padding.Right + FILTER_TABLE_SLACK;
        }

        private void patientCardView_NaturalHeightChanged(object sender, EventArgs e)
        {
            FitPatientPanelHeight();
        }

        /// <summary>
        /// The patient panel is as tall as its cards (at most PATIENT_PANEL_MAX_SHARE of the right column, then it scrolls);
        /// the tabs below (additional requests, documents) get the rest.
        /// </summary>
        private void FitPatientPanelHeight()
        {
            try
            {
                if (lciPatientCards == null || patientCardView == null) return;
                // the Load builds the layout in one update: the heights are read once at the end (EndLayoutBatch)
                if (isLayoutBatch)
                {
                    isPanelHeightFitDeferred = true;
                    return;
                }
                // the right column from the top of the panel to the bottom of the shown items under the chips: tabRightBottom
                // is hidden (FillRightBottomPages), its height is stale
                int bottom = lcgPatientInfo.Y + lcgPatientInfo.Height + lciTabAdditionType.Height;
                foreach (LayoutControlItem item in new LayoutControlItem[] { lciGridControlAddition, lciGridControlExam, lciEmrDocumentReq, lciEmrDocumentResult })
                {
                    if (item != null && item.Visible) bottom = Math.Max(bottom, item.Y + item.Height);
                }
                int column = bottom - lcgPatientInfo.Y;
                int max = Math.Max(PATIENT_PANEL_MIN_HEIGHT, (int)(column * PATIENT_PANEL_MAX_SHARE));
                int height = Math.Max(PATIENT_PANEL_MIN_HEIGHT, Math.Min(max, patientCardView.NaturalHeight + 2));
                if (lciPatientCards.MinSize.Height == height && lciPatientCards.MaxSize.Height == height && lciPatientCards.Height == height && patientCardView.Height <= height) return;
                // inside BeginUpdate/EndUpdate: the layout then places the card view again; without it the view kept its old
                // (taller) height and covered the top of the tabs below
                layoutControl1.BeginUpdate();
                try
                {
                    lciPatientCards.MinSize = new Size(lciPatientCards.MinSize.Width, height);
                    lciPatientCards.MaxSize = new Size(lciPatientCards.MaxSize.Width, height);
                }
                finally
                {
                    layoutControl1.EndUpdate();
                }
                FitPatientCardViewToItem();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// The layout does not always make the card view shorter when its item gets shorter: the view then goes past the
        /// panel and covers the top of the tabs below. Its height follows the item.
        /// </summary>
        private void FitPatientCardViewToItem()
        {
            try
            {
                if (lciPatientCards == null || patientCardView == null) return;
                int height = lciPatientCards.Height - lciPatientCards.Padding.Top - lciPatientCards.Padding.Bottom;
                if (height > 0 && patientCardView.Height != height) patientCardView.Height = height;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Caption of a hidden information line without its colon, as the label of a card line.</summary>
        private static string CardLabel(LayoutControlItem item)
        {
            return (item.Text ?? "").Trim().TrimEnd(':').Trim();
        }

        private static void AddCardField(PatientCard card, LayoutControlItem item, string value, bool bold = false, Color? tag = null)
        {
            AddCardField(card, CardLabel(item), value, bold, tag);
        }

        private static void AddCardField(PatientCard card, string label, string value, bool bold = false, Color? tag = null)
        {
            if (String.IsNullOrWhiteSpace(value)) return;
            card.Fields.Add(new PatientCardField() { Label = label, Value = value.Trim(), Bold = bold, Tag = tag });
        }

        /// <summary>Builds the cards from the information labels; called each time the labels change.</summary>
        private void RefreshPatientCards()
        {
            try
            {
                if (patientCardView == null) return;
                List<PatientCard> cards = new List<PatientCard>();
                if (!String.IsNullOrWhiteSpace(lblInfoPatientName.Text))
                {
                    // patient: name; code, gender, date of birth, age; blood type, phone, address
                    PatientCard patient = new PatientCard() { Title = GetLang("PatientCard.Patient"), Heading = lblInfoPatientName.Text };
                    string age = String.IsNullOrEmpty(lblInfoAge.Text) ? null : FormatLang("PatientChip.Age", lblInfoAge.Text);
                    patient.SubHeading = JoinParts(lblInfoPatientCode.Text, lblInfoGender.Text, lblInfoDob.Text, String.IsNullOrEmpty(age) ? lblInfoAge.Text : age);
                    AddCardField(patient, lciLblInfoBloodType, lblInfoBloodType.Text, true);
                    if (patientCardExam) AddCardField(patient, lciLblInfoPhone, lblInfoPhone.Text);
                    AddCardField(patient, lciLblInfoAddress, lblInfoAddress.Text);
                    cards.Add(patient);

                    // insurance: patient type (tag), card number, expiry (two lines: no "/" between number and date)
                    PatientCard insurance = new PatientCard() { Title = GetLang("PatientCard.Insurance") };
                    AddCardField(insurance, lciLblInfoPatientType, lblInfoPatientType.Text, false, GetPatientTagColor(patientCardTag));
                    AddCardField(insurance, GetLang("PatientCard.CardNumber"), lblInfoHeinCard.Text);
                    AddCardField(insurance, GetLang("PatientCard.CardExpiry"), patientCardHeinExpiry);
                    if (insurance.Fields.Count > 0) cards.Add(insurance);

                    // diagnosis: main (bold), secondary, note
                    PatientCard diagnosis = new PatientCard() { Title = GetLang("PatientCard.Diagnosis") };
                    AddCardField(diagnosis, lciLblInfoIcdMain, lblInfoIcdMain.Text, true);
                    AddCardField(diagnosis, lciLblInfoIcdSub, lblInfoIcdSub.Text);
                    AddCardField(diagnosis, lciLblInfoNote, lblInfoNote.Text);
                    if (diagnosis.Fields.Count > 0) cards.Add(diagnosis);

                    // treatment: status, admission department, examination end
                    PatientCard treatment = new PatientCard() { Title = GetLang("PatientCard.Treatment") };
                    AddCardField(treatment, lciLblInfoStatus, lblInfoStatus.Text);
                    AddCardField(treatment, lciLblInfoInDepartment, lblInfoInDepartment.Text);
                    if (patientCardExam) AddCardField(treatment, lciLblInfoExamEndType, lblInfoExamEndType.Text);
                    if (patientCardExam && patientCardTreatmentEnd)
                    {
                        AddCardField(treatment, lciLblInfoExamTreatmentEndType, lblInfoExamTreatmentEndType.Text);
                        AddCardField(treatment, lciLblInfoExamTreatmentResult, lblInfoExamTreatmentResult.Text);
                        AddCardField(treatment, lciLblInfoTransferInMediOrg, lblInfoTransferInMediOrg.Text);
                    }
                    if (treatment.Fields.Count > 0) cards.Add(treatment);
                }
                patientCardView.BackColor = PATIENT_PANEL_BACK;
                patientCardView.SetCards(cards);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
