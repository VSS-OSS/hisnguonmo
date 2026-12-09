﻿/* IVT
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
    /// <summary>One field "label value" of a patient card; Tag draws the value as a tag of that colour.</summary>
    public class PatientCardField
    {
        public string Label { get; set; }
        public string Value { get; set; }
        public bool Bold { get; set; }
        public Color? Tag { get; set; }
    }

    /// <summary>A card of the patient panel: small muted title, optional heading and sub heading, then its fields.</summary>
    public class PatientCard
    {
        public string Title { get; set; }
        public string Heading { get; set; }
        public string SubHeading { get; set; }
        public List<PatientCardField> Fields { get; set; }

        public PatientCard()
        {
            Fields = new List<PatientCardField>();
        }
    }

    /// <summary>Surface the cards are drawn on; as tall as the cards, inside the scrollable view.</summary>
    internal class PatientCardCanvas : Control
    {
        internal Action<Graphics> PaintCards;

        public PatientCardCanvas()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            try
            {
                e.Graphics.Clear(BackColor);
                if (PaintCards != null) PaintCards(e.Graphics);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }

    /// <summary>
    /// Patient panel drawn as cards, in the look of the chips of the list: light background, no border,
    /// labels muted, values clear. Cards side by side as long as the width allows (each as wide as its text needs, the card
    /// with much text gets the room the others do not use), then on new rows; in a card the
    /// fields follow one another on a line and go to the next line when they do not fit; a long value wraps between words.
    /// Scrolls when the cards are taller than the panel.
    /// </summary>
    public class PatientCardView : DevExpress.XtraEditors.XtraUserControl
    {
        private static readonly Color CARD_BACK = Color.FromArgb(248, 250, 252);
        private static readonly Color TEXT = Color.FromArgb(17, 24, 39);
        private static readonly Color INFO = Color.FromArgb(75, 85, 99);
        private static readonly Color LABEL = Color.FromArgb(148, 163, 184);
        private const int CARD_GAP = 6;
        private const int CARD_PADDING = 8;
        private const int CARD_RADIUS = 8;
        private const int TAG_ALPHA = 30;
        /// <summary>Narrowest card that has more text than this: below it the next card goes to a new row.</summary>
        private const int MIN_CARD_WIDTH = 220;
        /// <summary>Width moved at each step when the cards of a row are balanced, and the narrowest a card gets then.</summary>
        private const int BALANCE_STEP = 12;
        private const int MIN_BALANCE_WIDTH = 150;
        /// <summary>Room between a label and its value, and between two fields on one line.</summary>
        private const int LABEL_VALUE_GAP = 4;
        private const int FIELD_GAP = 14;

        private List<PatientCard> cards = new List<PatientCard>();
        private Font baseFont, boldFont, headingFont, smallFont, titleFont;
        private int contentHeight = 0;
        private PatientCardCanvas canvas;
        private ThinScrollBar scrollBar;
        /// <summary>Width the cards are laid out for (the view less its vertical scroll bar when it shows).</summary>
        private int layoutWidth = 0;
        private int naturalHeight = 0;

        /// <summary>Height of all the cards at the full width of the view (no scroll bar).</summary>
        public int NaturalHeight { get { return naturalHeight; } }

        /// <summary>Raised when the height the cards need changes (other cards, other width).</summary>
        public event EventHandler NaturalHeightChanged;

        /// <summary>A card at its place: left edge and width (the top and the height are those of its row).</summary>
        private class PlacedCard
        {
            internal PatientCard Card;
            internal int Left;
            internal int Width;
        }

        public PatientCardView()
        {
            canvas = new PatientCardCanvas();
            canvas.Location = new Point(0, 0);
            canvas.PaintCards = PaintCards;
            canvas.MouseWheel += canvas_MouseWheel;
            scrollBar = new ThinScrollBar();
            scrollBar.Dock = DockStyle.Right;
            scrollBar.Visible = false;
            scrollBar.ValueChanged += scrollBar_ValueChanged;
            this.Controls.Add(canvas);
            this.Controls.Add(scrollBar);
        }

        private void scrollBar_ValueChanged(object sender, EventArgs e)
        {
            canvas.Top = -scrollBar.Value;
        }

        private void canvas_MouseWheel(object sender, MouseEventArgs e)
        {
            ScrollBy(-e.Delta / 120 * scrollBar.SmallChange * 3);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            ScrollBy(-e.Delta / 120 * scrollBar.SmallChange * 3);
        }

        private void ScrollBy(int delta)
        {
            if (!scrollBar.Visible) return;
            int max = Math.Max(0, scrollBar.Maximum - scrollBar.LargeChange + 1);
            scrollBar.Value = Math.Max(0, Math.Min(max, scrollBar.Value + delta));
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            if (canvas != null) canvas.BackColor = BackColor;
            if (scrollBar != null) scrollBar.BackColor = BackColor;
        }

        public void SetCards(List<PatientCard> value)
        {
            try
            {
                cards = value ?? new List<PatientCard>();
                UpdateContentHeight();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            baseFont = null;
            UpdateContentHeight();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateContentHeight();
        }

        private void EnsureFonts()
        {
            Font font = this.Font ?? DevExpress.Utils.AppearanceObject.DefaultFont;
            if (baseFont == font && boldFont != null) return;
            baseFont = font;
            boldFont = new Font(font, FontStyle.Bold);
            headingFont = new Font(font.FontFamily, font.Size + 1f, FontStyle.Bold);
            smallFont = new Font(font.FontFamily, Math.Max(6f, font.Size - 0.75f), FontStyle.Regular);
            titleFont = new Font(smallFont, FontStyle.Bold);
        }

        /// <summary>
        /// Width a card needs to show its text without wrapping: the widest of title, heading, sub heading and of all its
        /// fields on one line, with the padding.
        /// </summary>
        private int NaturalWidth(PatientCard card)
        {
            int width = 0;
            if (!String.IsNullOrEmpty(card.Title)) width = Math.Max(width, TextRenderer.MeasureText(card.Title.ToUpper(), titleFont).Width);
            if (!String.IsNullOrEmpty(card.Heading)) width = Math.Max(width, TextRenderer.MeasureText(card.Heading, headingFont).Width);
            if (!String.IsNullOrEmpty(card.SubHeading)) width = Math.Max(width, TextRenderer.MeasureText(card.SubHeading, smallFont).Width);
            int fields = 0;
            foreach (PatientCardField field in card.Fields)
            {
                Font valueFont = field.Bold ? boldFont : baseFont;
                int segment = TextRenderer.MeasureText(field.Label ?? "", smallFont).Width + LABEL_VALUE_GAP
                    + (field.Tag.HasValue ? TextRenderer.MeasureText(field.Value ?? "", smallFont).Width + 10 : TextRenderer.MeasureText(field.Value ?? "", valueFont).Width);
                fields += (fields > 0 ? FIELD_GAP : 0) + segment;
            }
            return Math.Max(width, fields) + CARD_PADDING * 2 + 2;
        }

        /// <summary>
        /// Cards side by side while the row has room for each at its natural width or at least MIN_CARD_WIDTH (the smaller),
        /// the next ones on new rows.
        /// </summary>
        private List<List<PlacedCard>> Arrange()
        {
            List<List<PlacedCard>> rows = new List<List<PlacedCard>>();
            int total = Math.Max(MIN_CARD_WIDTH, layoutWidth - CARD_GAP);
            List<PatientCard> row = new List<PatientCard>();
            List<int> naturals = new List<int>();
            int needed = 0;
            foreach (PatientCard card in cards)
            {
                int natural = NaturalWidth(card);
                int smallest = Math.Min(natural, MIN_CARD_WIDTH) + CARD_GAP;
                if (row.Count > 0 && needed + smallest > total)
                {
                    rows.Add(PlaceRow(row, naturals, total));
                    row = new List<PatientCard>();
                    naturals = new List<int>();
                    needed = 0;
                }
                row.Add(card);
                naturals.Add(natural);
                needed += smallest;
            }
            if (row.Count > 0) rows.Add(PlaceRow(row, naturals, total));
            return rows;
        }

        /// <summary>
        /// Widths of the cards of a row by the room their text needs: a card that needs less than an equal share keeps its
        /// natural width, the others share the rest equally (so the card with much text wraps less); room left when every
        /// card fits goes to the cards by their natural width.
        /// </summary>
        private List<PlacedCard> PlaceRow(List<PatientCard> row, List<int> naturals, int total)
        {
            int count = row.Count;
            int room = Math.Max(count * 40, total - count * CARD_GAP);
            int[] widths = new int[count];
            bool[] done = new bool[count];
            int remaining = room;
            int open = count;
            bool changed = true;
            while (changed && open > 0)
            {
                changed = false;
                int share = remaining / open;
                for (int i = 0; i < count; i++)
                {
                    if (done[i] || naturals[i] > share) continue;
                    widths[i] = naturals[i];
                    done[i] = true;
                    remaining -= naturals[i];
                    open--;
                    changed = true;
                }
            }
            if (open > 0)
            {
                int share = remaining / open;
                for (int i = 0; i < count; i++) if (!done[i]) widths[i] = share;
            }
            else if (remaining > 0)
            {
                int sum = 0;
                foreach (int n in naturals) sum += n;
                for (int i = 0; i < count; i++) widths[i] += (int)((long)remaining * naturals[i] / Math.Max(1, sum));
            }
            BalanceRow(row, widths, naturals);
            List<PlacedCard> placed = new List<PlacedCard>();
            int left = CARD_GAP;
            for (int i = 0; i < count; i++)
            {
                // the last card ends at the right edge (rounding)
                int width = (i == count - 1) ? Math.Max(40, total - left) : Math.Max(40, widths[i]);
                placed.Add(new PlacedCard() { Card = row[i], Left = left, Width = width });
                left += width + CARD_GAP;
            }
            return placed;
        }

        /// <summary>
        /// The row is as tall as its tallest card: give that card width taken from the card that stays the lowest after
        /// giving it, step by step, while the row gets lower. A card never gets narrower than MIN_BALANCE_WIDTH.
        /// </summary>
        private void BalanceRow(List<PatientCard> row, int[] widths, List<int> naturals)
        {
            int count = row.Count;
            if (count < 2) return;
            int[] heights = new int[count];
            int[] mins = new int[count];
            for (int i = 0; i < count; i++)
            {
                heights[i] = CardHeight(row[i], widths[i]);
                mins[i] = Math.Max(Math.Min(MIN_BALANCE_WIDTH, naturals[i]), MinContentWidth(row[i]));
            }
            for (int round = 0; round < 80; round++)
            {
                int tallest = 0;
                for (int i = 1; i < count; i++) if (heights[i] > heights[tallest]) tallest = i;
                int donor = -1;
                int donorHeight = int.MaxValue;
                for (int i = 0; i < count; i++)
                {
                    if (i == tallest || widths[i] - BALANCE_STEP < mins[i]) continue;
                    int h = CardHeight(row[i], widths[i] - BALANCE_STEP);
                    if (h < heights[tallest] && h < donorHeight)
                    {
                        donor = i;
                        donorHeight = h;
                    }
                }
                if (donor < 0) break;
                int newTallest = CardHeight(row[tallest], widths[tallest] + BALANCE_STEP);
                if (newTallest > heights[tallest]) break;
                widths[donor] -= BALANCE_STEP;
                widths[tallest] += BALANCE_STEP;
                heights[donor] = donorHeight;
                heights[tallest] = newTallest;
            }
        }

        /// <summary>
        /// Narrowest width of a card without cutting a word: label and longest word of each field (card number, codes),
        /// longest word of the heading, with the padding.
        /// </summary>
        private int MinContentWidth(PatientCard card)
        {
            int width = 0;
            if (!String.IsNullOrEmpty(card.Heading))
            {
                foreach (string word in card.Heading.Split(' ')) width = Math.Max(width, TextRenderer.MeasureText(word, headingFont).Width);
            }
            foreach (PatientCardField field in card.Fields)
            {
                Font valueFont = field.Bold ? boldFont : baseFont;
                int longest = 0;
                if (field.Tag.HasValue) longest = TextRenderer.MeasureText(field.Value ?? "", smallFont).Width + 10;
                else foreach (string word in (field.Value ?? "").Split(' ')) longest = Math.Max(longest, TextRenderer.MeasureText(word, valueFont).Width);
                width = Math.Max(width, TextRenderer.MeasureText(field.Label ?? "", smallFont).Width + LABEL_VALUE_GAP + longest);
            }
            return width + CARD_PADDING * 2 + 2;
        }

        private int CardHeight(PatientCard card, int width)
        {
            return DrawCard(null, new PlacedCard() { Card = card, Left = 0, Width = width }, 0, 0);
        }

        private int MeasureAll()
        {
            int height = CARD_GAP;
            foreach (List<PlacedCard> row in Arrange())
            {
                int rowHeight = 0;
                foreach (PlacedCard placed in row) rowHeight = Math.Max(rowHeight, DrawCard(null, placed, 0, 0));
                height += rowHeight + CARD_GAP;
            }
            return height;
        }

        /// <summary>Lays the cards out for the width of the view; when they are taller than the view, for the width left beside the scroll bar.</summary>
        private void UpdateContentHeight()
        {
            if (canvas == null) return;
            EnsureFonts();
            int full = ClientSize.Width;
            layoutWidth = full;
            contentHeight = MeasureAll();
            if (contentHeight != naturalHeight)
            {
                naturalHeight = contentHeight;
                if (NaturalHeightChanged != null) NaturalHeightChanged(this, EventArgs.Empty);
            }
            bool scroll = contentHeight > ClientSize.Height;
            if (scroll)
            {
                layoutWidth = full - scrollBar.Width;
                contentHeight = MeasureAll();
                scrollBar.Minimum = 0;
                scrollBar.LargeChange = Math.Max(1, ClientSize.Height);
                scrollBar.SmallChange = Math.Max(1, baseFont.Height);
                scrollBar.Maximum = contentHeight - 1;
                int max = Math.Max(0, contentHeight - ClientSize.Height);
                if (scrollBar.Value > max) scrollBar.Value = max;
            }
            else if (scrollBar.Value != 0)
            {
                scrollBar.Value = 0;
            }
            if (scrollBar.Visible != scroll) scrollBar.Visible = scroll;
            Size size = new Size(Math.Max(1, layoutWidth), Math.Max(contentHeight, ClientSize.Height));
            if (canvas.Size != size) canvas.Size = size;
            canvas.Top = -scrollBar.Value;
            canvas.Invalidate();
        }

        private void PaintCards(Graphics g)
        {
            EnsureFonts();
            int y = CARD_GAP;
            foreach (List<PlacedCard> row in Arrange())
            {
                // the cards of a row are as tall as the tallest one
                int rowHeight = 0;
                foreach (PlacedCard placed in row) rowHeight = Math.Max(rowHeight, DrawCard(null, placed, 0, 0));
                foreach (PlacedCard placed in row) DrawCard(g, placed, y, rowHeight);
                y += rowHeight + CARD_GAP;
            }
        }

        /// <summary>Draws a card at its place, at y, with the height of its row (or only measures it when g is null); returns the height it needs.</summary>
        private int DrawCard(Graphics g, PlacedCard placed, int top, int rowHeight)
        {
            PatientCard card = placed.Card;
            int x = placed.Left + CARD_PADDING;
            int width = Math.Max(40, placed.Width - CARD_PADDING * 2);
            int y = top + CARD_PADDING - 2;
            List<Action<Graphics>> draws = new List<Action<Graphics>>();
            TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;

            if (!String.IsNullOrEmpty(card.Title))
            {
                int ty = y;
                draws.Add(gr => TextRenderer.DrawText(gr, card.Title.ToUpper(), titleFont, new Rectangle(x, ty, width, titleFont.Height), LABEL, flags));
                y += titleFont.Height + 3;
            }
            if (!String.IsNullOrEmpty(card.Heading))
            {
                foreach (string line in WrapWords(card.Heading, headingFont, width))
                {
                    int ly = y; string text = line;
                    draws.Add(gr => TextRenderer.DrawText(gr, text, headingFont, new Rectangle(x, ly, width, headingFont.Height), TEXT, flags));
                    y += headingFont.Height;
                }
            }
            if (!String.IsNullOrEmpty(card.SubHeading))
            {
                foreach (string line in WrapWords(card.SubHeading, smallFont, width))
                {
                    int ly = y; string text = line;
                    draws.Add(gr => TextRenderer.DrawText(gr, text, smallFont, new Rectangle(x, ly, width, smallFont.Height), INFO, flags));
                    y += smallFont.Height;
                }
                y += 3;
            }

            // fields one after another on a line ("label value"), the next one on a new line when it does not fit;
            // a field longer than the card has its own lines, its value wrapped after the label
            int lineX = x;
            int lineHeight = 0;
            foreach (PatientCardField field in card.Fields)
            {
                Font valueFont = field.Bold ? boldFont : baseFont;
                string label = field.Label ?? "";
                string value = field.Value ?? "";
                int labelWidth = TextRenderer.MeasureText(label, smallFont).Width + LABEL_VALUE_GAP;
                int valueWidth = field.Tag.HasValue ? TextRenderer.MeasureText(value, smallFont).Width + 10 : TextRenderer.MeasureText(value, valueFont).Width;
                int segment = labelWidth + valueWidth;
                if (segment <= width)
                {
                    if (lineX > x && lineX + segment > x + width)
                    {
                        y += lineHeight + 1;
                        lineX = x;
                        lineHeight = 0;
                    }
                    int sx = lineX, sy = y;
                    draws.Add(gr => TextRenderer.DrawText(gr, label, smallFont, new Rectangle(sx, sy + (valueFont.Height - smallFont.Height) / 2, labelWidth, smallFont.Height), LABEL, flags));
                    if (field.Tag.HasValue)
                    {
                        Rectangle tag = new Rectangle(sx + labelWidth, sy + 1, valueWidth, valueFont.Height - 2);
                        Color color = field.Tag.Value;
                        draws.Add(gr => DrawTag(gr, tag, value, color));
                    }
                    else
                    {
                        draws.Add(gr => TextRenderer.DrawText(gr, value, valueFont, new Rectangle(sx + labelWidth, sy, valueWidth + 2, valueFont.Height), TEXT, flags));
                    }
                    lineX += segment + FIELD_GAP;
                    lineHeight = Math.Max(lineHeight, valueFont.Height);
                    continue;
                }
                if (lineX > x)
                {
                    y += lineHeight + 1;
                    lineX = x;
                    lineHeight = 0;
                }
                int lx = x, ly2 = y;
                int labelColumn = Math.Min(labelWidth, width / 2);
                int blockX = x + labelColumn;
                int blockWidth = Math.Max(20, width - labelColumn);
                draws.Add(gr => TextRenderer.DrawText(gr, label, smallFont, new Rectangle(lx, ly2 + (valueFont.Height - smallFont.Height) / 2, labelColumn, smallFont.Height), LABEL, flags));
                foreach (string line in WrapWords(value, valueFont, blockWidth))
                {
                    int vy = y; string text = line;
                    draws.Add(gr => TextRenderer.DrawText(gr, text, valueFont, new Rectangle(blockX, vy, blockWidth, valueFont.Height), TEXT, flags));
                    y += valueFont.Height;
                }
                y += 1;
            }
            if (lineX > x) y += lineHeight + 1;

            int height = y - top + CARD_PADDING - 2;
            if (g != null)
            {
                Rectangle back = new Rectangle(placed.Left, top, placed.Width, Math.Max(height, rowHeight));
                System.Drawing.Drawing2D.SmoothingMode oldMode = g.SmoothingMode;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (System.Drawing.Drawing2D.GraphicsPath path = RoundedRect(back, CARD_RADIUS))
                using (SolidBrush brush = new SolidBrush(CARD_BACK))
                {
                    g.FillPath(brush, path);
                }
                g.SmoothingMode = oldMode;
                foreach (Action<Graphics> draw in draws) draw(g);
            }
            return height;
        }

        private void DrawTag(Graphics g, Rectangle tag, string text, Color color)
        {
            System.Drawing.Drawing2D.SmoothingMode oldMode = g.SmoothingMode;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (System.Drawing.Drawing2D.GraphicsPath path = RoundedRect(tag, 6))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(TAG_ALPHA, color)))
            {
                g.FillPath(brush, path);
            }
            g.SmoothingMode = oldMode;
            TextRenderer.DrawText(g, text ?? "", smallFont, tag, color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        /// <summary>Text broken between words into lines of at most width (GDI may break inside a Vietnamese word).</summary>
        private static List<string> WrapWords(string text, Font font, int width)
        {
            List<string> lines = new List<string>();
            if (String.IsNullOrEmpty(text)) return lines;
            foreach (string paragraph in text.Replace("\r", "").Split('\n'))
            {
                string line = null;
                foreach (string word in paragraph.Split(' '))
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
            }
            return lines;
        }

        private static System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            if (d <= 0)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
