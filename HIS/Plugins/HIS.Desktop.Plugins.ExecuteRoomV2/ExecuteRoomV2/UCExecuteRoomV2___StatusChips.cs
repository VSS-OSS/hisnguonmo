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
    public partial class UCExecuteRoomV2
    {
        /// <summary>Colour of each status chip (same meaning as the colours of the former status buttons).</summary>
        private static readonly Color STATUS_ALL = Color.FromArgb(71, 85, 105);
        private static readonly Color STATUS_NOT_FINISHED = Color.FromArgb(55, 65, 81);
        private static readonly Color STATUS_WAIT = Color.FromArgb(194, 65, 12);
        private static readonly Color STATUS_DOING = Color.FromArgb(37, 99, 235);
        private static readonly Color STATUS_DONE = Color.FromArgb(21, 128, 61);
        private static readonly Color STATUS_MISS_CALL = Color.FromArgb(185, 28, 28);

        /// <summary>Bar of status chips over the list, in place of the six status buttons.</summary>
        private AdditionChipBar statusChipBar;

        /// <summary>
        /// The item of the "Tat ca" button takes the chip bar; the other five status buttons and the filler of the row are hidden.
        /// </summary>
        private void EnsureStatusChips()
        {
            if (statusChipBar != null) return;
            statusChipBar = new AdditionChipBar();
            statusChipBar.Font = DevExpress.Utils.AppearanceObject.DefaultFont;
            statusChipBar.ChipClicked += statusChipBar_ChipClicked;
            statusChipBar.NaturalHeightChanged += statusChipBar_NaturalHeightChanged;
            layoutControl1.BeginUpdate();
            try
            {
                // assigning Control adds the bar to the layout; the button it replaces is taken out of the layout
                // (a control left in Controls without an item is put in a new item by the layout)
                lciBtnCardAll.Control = statusChipBar;
                layoutControl1.Controls.Remove(btnCardAll);
                btnCardAll.Visible = false;
                foreach (LayoutControlItem item in new LayoutControlItem[] { lciBtnCardNotFinished, lciBtnCardWait, lciBtnCardDoing, lciBtnCardDone, lciBtnCardMissCall })
                {
                    item.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                }
                emptySpaceItem1.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                lciBtnCardAll.SizeConstraintsType = SizeConstraintsType.Custom;
                int height = statusChipBar.Font.Height + 12;
                lciBtnCardAll.MinSize = new Size(1, height);
                lciBtnCardAll.MaxSize = new Size(0, height);
            }
            finally
            {
                layoutControl1.EndUpdate();
            }
        }

        /// <summary>Chips with their counts, the chip of the current status selected.</summary>
        private void BindStatusChips(int all, int wait, int doing, int done, int missCall)
        {
            try
            {
                EnsureStatusChips();
                List<AdditionChip> chips = new List<AdditionChip>();
                chips.Add(NewStatusChip(StatusFilter.All, "Card.All", all, STATUS_ALL));
                chips.Add(NewStatusChip(StatusFilter.NotFinished, "Card.NotFinished", wait + doing, STATUS_NOT_FINISHED));
                chips.Add(NewStatusChip(StatusFilter.Wait, "Card.Wait", wait, STATUS_WAIT));
                chips.Add(NewStatusChip(StatusFilter.Doing, "Card.Doing", doing, STATUS_DOING));
                chips.Add(NewStatusChip(StatusFilter.Done, "Card.Done", done, STATUS_DONE));
                chips.Add(NewStatusChip(StatusFilter.MissCall, "Card.MissCall", missCall, STATUS_MISS_CALL));
                statusChipBar.SetChips(chips, GetStatusFilter());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private AdditionChip NewStatusChip(StatusFilter status, string langKey, int count, Color color)
        {
            AdditionChip chip = new AdditionChip();
            chip.Key = status;
            chip.Text = String.Format(GetLang(langKey), count.ToString("#,##0"));
            chip.ToolTip = GetLang(langKey + ".ToolTip");
            chip.Kind = AdditionChipKind.Neutral;
            chip.AccentColor = color;
            return chip;
        }

        private void statusChipBar_ChipClicked(object key)
        {
            try
            {
                if (key is StatusFilter) SelectStatus((StatusFilter)key);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>The bar is as tall as its lines of chips (a narrow list column puts the chips on two lines).</summary>
        private void statusChipBar_NaturalHeightChanged(object sender, EventArgs e)
        {
            try
            {
                int height = Math.Max(statusChipBar.Font.Height + 12, statusChipBar.NaturalHeight);
                if (lciBtnCardAll.MinSize.Height == height && lciBtnCardAll.MaxSize.Height == height) return;
                layoutControl1.BeginUpdate();
                try
                {
                    lciBtnCardAll.MinSize = new Size(1, height);
                    lciBtnCardAll.MaxSize = new Size(0, height);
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
    }
}
