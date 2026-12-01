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
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>Look of a chip of the bar: what its colour says.</summary>
    public enum AdditionChipKind
    {
        /// <summary>"Tat ca", "Kham benh": slate.</summary>
        Neutral = 0,
        /// <summary>Service type whose requests are all finished: green, with a check mark.</summary>
        Done = 1,
        /// <summary>Service type with requests not finished: amber, with "finished/total".</summary>
        Pending = 2,
        /// <summary>"Phieu chi dinh", "Phieu tra ket qua": slate, after a separator.</summary>
        Document = 3
    }

    /// <summary>One chip of the bar; Key is what the screen gets back when the chip is clicked.</summary>
    public class AdditionChip
    {
        public object Key { get; set; }
        public string Text { get; set; }
        public AdditionChipKind Kind { get; set; }
        public string ToolTip { get; set; }
        /// <summary>Colour of the chip in place of the colour of its kind (status chips: one colour per status).</summary>
        public Color? AccentColor { get; set; }
    }

    /// <summary>
    /// Bar of chips above the right bottom panel, in place of the row of tabs: one chip per service type of the
    /// treatment (green when all its requests are finished, amber with "finished/total" else), then the chips of the
    /// documents after a separator. The chips go on new lines when the width is not enough (no tab is cut).
    /// The selected chip is drawn solid; a click raises ChipClicked.
    /// </summary>
    public class AdditionChipBar : Control
    {
        private static readonly Color NEUTRAL = Color.FromArgb(71, 85, 105);
        private static readonly Color DONE = Color.FromArgb(21, 128, 61);
        private static readonly Color PENDING = Color.FromArgb(194, 65, 12);
        private static readonly Color SEPARATOR = Color.FromArgb(203, 213, 225);
        private const int SOFT_ALPHA = 30;
        private const int CHIP_PADDING = 10;
        private const int CHIP_GAP = 4;
        private const int LINE_GAP = 4;
        private const int BAR_PADDING = 3;
        private const int SEPARATOR_ROOM = 13;
        private const int RADIUS = 9;
        private const string CHECK_MARK = " ✓";

        private List<AdditionChip> chips = new List<AdditionChip>();
        private List<Rectangle> bounds = new List<Rectangle>();
        private object selectedKey;
        private int hotIndex = -1;
        private int naturalHeight = 0;
        private Font boldFont;
        private ToolTip toolTip = new ToolTip();

        /// <summary>Raised with the key of the chip clicked.</summary>
        public event Action<object> ChipClicked;

        /// <summary>Raised when the height the chips need changes.</summary>
        public event EventHandler NaturalHeightChanged;

        public int NaturalHeight { get { return naturalHeight; } }

        /// <summary>Width the chips take on one line (with the separator before the documents), whatever the width of the bar.</summary>
        public int SingleLineWidth
        {
            get
            {
                try
                {
                    Font font = GetBoldFont();
                    int width = BAR_PADDING * 2;
                    bool documentSeen = false;
                    for (int i = 0; i < chips.Count; i++)
                    {
                        if (chips[i].Kind == AdditionChipKind.Document && !documentSeen && i > 0) width += SEPARATOR_ROOM;
                        if (chips[i].Kind == AdditionChipKind.Document) documentSeen = true;
                        width += TextRenderer.MeasureText(GetChipText(chips[i]), font).Width + CHIP_PADDING * 2 + (i > 0 ? CHIP_GAP : 0);
                    }
                    return width;
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                    return 0;
                }
            }
        }

        public object SelectedKey { get { return selectedKey; } }

        public AdditionChipBar()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            this.BackColor = Color.White;
        }

        /// <summary>Chips of the bar and the selected one (keys are compared with Equals).</summary>
        public void SetChips(List<AdditionChip> value, object selected)
        {
            try
            {
                chips = value ?? new List<AdditionChip>();
                selectedKey = selected;
                hotIndex = -1;
                Arrange();
                Invalidate();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        public void SetSelected(object key)
        {
            selectedKey = key;
            Invalidate();
        }

        private Font GetBoldFont()
        {
            Font font = this.Font ?? DevExpress.Utils.AppearanceObject.DefaultFont;
            if (boldFont == null || boldFont.Size != font.Size || boldFont.FontFamily.Name != font.FontFamily.Name)
            {
                boldFont = new Font(font, FontStyle.Bold);
            }
            return boldFont;
        }

        private static string GetChipText(AdditionChip chip)
        {
            return chip.Kind == AdditionChipKind.Done ? chip.Text + CHECK_MARK : chip.Text;
        }

        private static Color GetChipColor(AdditionChip chip)
        {
            if (chip.AccentColor.HasValue) return chip.AccentColor.Value;
            if (chip.Kind == AdditionChipKind.Done) return DONE;
            if (chip.Kind == AdditionChipKind.Pending) return PENDING;
            return NEUTRAL;
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            Arrange();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            boldFont = null;
            Arrange();
        }

        /// <summary>Places the chips left to right, on new lines when they do not fit; a separator before the first document chip.</summary>
        private void Arrange()
        {
            try
            {
                // before the layout has given the bar its width every chip would go on a line of its own,
                // and the bar would ask for a height of its own: wait for the real width
                if (this.Width <= 1) return;
                bounds = new List<Rectangle>();
                Font font = GetBoldFont();
                int height = font.Height + 6;
                int x = BAR_PADDING, y = BAR_PADDING;
                int right = Math.Max(BAR_PADDING * 2 + 40, this.Width - BAR_PADDING);
                bool documentSeen = false;
                for (int i = 0; i < chips.Count; i++)
                {
                    int width = TextRenderer.MeasureText(GetChipText(chips[i]), font).Width + CHIP_PADDING * 2;
                    bool separator = chips[i].Kind == AdditionChipKind.Document && !documentSeen && i > 0;
                    if (chips[i].Kind == AdditionChipKind.Document) documentSeen = true;
                    int lead = separator ? SEPARATOR_ROOM : 0;
                    if (x > BAR_PADDING && x + lead + width > right)
                    {
                        x = BAR_PADDING;
                        y += height + LINE_GAP;
                        lead = 0;
                    }
                    x += lead;
                    bounds.Add(new Rectangle(x, y, width, height));
                    x += width + CHIP_GAP;
                }
                int natural = chips.Count > 0 ? y + height + BAR_PADDING : 0;
                if (natural != naturalHeight)
                {
                    naturalHeight = natural;
                    if (NaturalHeightChanged != null) NaturalHeightChanged(this, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;
                g.Clear(BackColor);
                if (bounds.Count != chips.Count) Arrange();
                Font font = GetBoldFont();
                System.Drawing.Drawing2D.SmoothingMode oldMode = g.SmoothingMode;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                bool documentSeen = false;
                for (int i = 0; i < chips.Count && i < bounds.Count; i++)
                {
                    AdditionChip chip = chips[i];
                    Rectangle r = bounds[i];
                    if (chip.Kind == AdditionChipKind.Document && !documentSeen && i > 0 && r.X > BAR_PADDING)
                    {
                        using (Pen pen = new Pen(SEPARATOR))
                        {
                            int x = r.X - SEPARATOR_ROOM / 2 - CHIP_GAP / 2;
                            g.DrawLine(pen, x, r.Y + 3, x, r.Bottom - 3);
                        }
                    }
                    if (chip.Kind == AdditionChipKind.Document) documentSeen = true;
                    Color color = GetChipColor(chip);
                    bool selected = Equals(chip.Key, selectedKey);
                    int alpha = selected ? 255 : (i == hotIndex ? SOFT_ALPHA * 2 : SOFT_ALPHA);
                    using (System.Drawing.Drawing2D.GraphicsPath path = RoundedRect(r, RADIUS))
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(alpha, color)))
                    {
                        g.FillPath(brush, path);
                    }
                    TextRenderer.DrawText(g, GetChipText(chip), font, r, selected ? Color.White : color,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                }
                g.SmoothingMode = oldMode;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private int HitTest(Point point)
        {
            for (int i = 0; i < bounds.Count; i++)
            {
                if (bounds[i].Contains(point)) return i;
            }
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            try
            {
                int index = HitTest(e.Location);
                this.Cursor = index >= 0 ? Cursors.Hand : Cursors.Default;
                if (index == hotIndex) return;
                hotIndex = index;
                toolTip.SetToolTip(this, index >= 0 && index < chips.Count ? (chips[index].ToolTip ?? "") : "");
                Invalidate();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hotIndex < 0) return;
            hotIndex = -1;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            try
            {
                if (e.Button != MouseButtons.Left) return;
                int index = HitTest(e.Location);
                if (index < 0 || index >= chips.Count) return;
                selectedKey = chips[index].Key;
                Invalidate();
                if (ChipClicked != null) ChipClicked(chips[index].Key);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && toolTip != null)
            {
                toolTip.Dispose();
                toolTip = null;
            }
            base.Dispose(disposing);
        }

        internal static System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle r, int radius)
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
    }
}
