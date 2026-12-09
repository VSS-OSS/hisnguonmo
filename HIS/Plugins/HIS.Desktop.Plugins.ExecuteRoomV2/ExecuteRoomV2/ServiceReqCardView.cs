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
    /// <summary>One service of a request card: code, name, note (amount and unit of a medicine or material), "view result" icon.</summary>
    public class ReqCardService
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
        public bool CanViewResult { get; set; }
        /// <summary>Given back when the "view result" icon is clicked.</summary>
        public object Tag { get; set; }
    }

    /// <summary>A request card: status icon, request code (and order number), execution room and department, its services.</summary>
    public class ReqCard
    {
        public Image StatusImage { get; set; }
        public string Code { get; set; }
        public string Order { get; set; }
        public string Place { get; set; }
        public bool CanResend { get; set; }
        /// <summary>Given back when the resend icon is clicked.</summary>
        public object Tag { get; set; }
        public List<ReqCardService> Services { get; set; }

        public ReqCard()
        {
            Services = new List<ReqCardService>();
        }
    }

    /// <summary>Cards of one service type, under a title "TYPE  finished/total".</summary>
    public class ReqCardGroup
    {
        public string Title { get; set; }
        public string Summary { get; set; }
        public bool IsDone { get; set; }
        public List<ReqCard> Cards { get; set; }

        public ReqCardGroup()
        {
            Cards = new List<ReqCard>();
        }
    }

    /// <summary>
    /// Services of the treatment drawn as request cards, in the look of the patient panel, in place of the tree:
    /// groups by service type, in a group one card per request (status icon, request code, room and department,
    /// then one line per service, wrapped between words; "view result" icon at the end of the line of a service;
    /// resend icon on a test request). Cards side by side as long as the width allows, each as wide as its text needs.
    /// Scrolls when the cards are taller than the view.
    /// </summary>
    public class ServiceReqCardView : DevExpress.XtraEditors.XtraUserControl
    {
        private static readonly Color CARD_BACK = Color.FromArgb(248, 250, 252);
        private static readonly Color TEXT = Color.FromArgb(17, 24, 39);
        private static readonly Color INFO = Color.FromArgb(75, 85, 99);
        private static readonly Color LABEL = Color.FromArgb(148, 163, 184);
        private static readonly Color DIVIDER = Color.FromArgb(226, 232, 240);
        private static readonly Color DONE = Color.FromArgb(21, 128, 61);
        private static readonly Color PENDING = Color.FromArgb(194, 65, 12);
        private const int VIEW_PADDING = 4;
        private const int CARD_GAP = 6;
        private const int CARD_PADDING = 8;
        private const int CARD_RADIUS = 8;
        /// <summary>Narrowest column of services in a card, in characters (a wider card puts the services in more columns).</summary>
        private const int SERVICE_COLUMN_CHARS = 44;
        private const int COLUMN_GAP = 16;
        private const int ICON = 16;
        private const int ICON_GAP = 4;
        private const int CODE_NAME_GAP = 6;
        private const int GROUP_GAP = 6;

        private List<ReqCardGroup> groups = new List<ReqCardGroup>();
        private Font baseFont, boldFont, smallFont, titleFont;
        private ServiceReqCardCanvas canvas;
        private ThinScrollBar scrollBar;
        private int contentHeight = 0;
        private int layoutWidth = 0;
        /// <summary>Icons drawn at the last paint, with what a click on them gives back.</summary>
        private List<KeyValuePair<Rectangle, Action>> hotSpots = new List<KeyValuePair<Rectangle, Action>>();

        public Image ResultImage { get; set; }
        public Image ResendImage { get; set; }
        public string ResultToolTip { get; set; }
        public string ResendToolTip { get; set; }
        public string EmptyText { get; set; }

        /// <summary>Raised with the Tag of the service whose "view result" icon is clicked.</summary>
        public event Action<object> ViewResultClicked;

        /// <summary>Raised with the Tag of the request whose resend icon is clicked.</summary>
        public event Action<object> ResendClicked;

        private class ServiceReqCardCanvas : Control
        {
            internal Action<Graphics> PaintCards;

            public ServiceReqCardCanvas()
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

        /// <summary>A card at its place, with the lines it is drawn with.</summary>
        private class PlacedCard
        {
            internal ReqCard Card;
            internal Rectangle Bounds;
            internal List<string> PlaceLines;
            /// <summary>Name of each service broken into lines, by index of the service.</summary>
            internal List<List<string>> ServiceLines;
            /// <summary>Indexes of the services in each column, top to bottom.</summary>
            internal List<List<int>> Columns;
            /// <summary>Width of the codes in each column, so that the names of a column start at the same place.</summary>
            internal List<int> CodeWidths;
            internal int ColumnWidth;
        }

        private class PlacedGroup
        {
            internal ReqCardGroup Group;
            internal int Top;
            internal List<PlacedCard> Cards = new List<PlacedCard>();
        }

        private List<PlacedGroup> placed = new List<PlacedGroup>();
        private ToolTip toolTip = new ToolTip();
        private string shownToolTip;

        public ServiceReqCardView()
        {
            canvas = new ServiceReqCardCanvas();
            canvas.Location = new Point(0, 0);
            canvas.BackColor = Color.White;
            canvas.PaintCards = PaintCards;
            canvas.MouseWheel += canvas_MouseWheel;
            canvas.MouseMove += canvas_MouseMove;
            canvas.MouseClick += canvas_MouseClick;
            scrollBar = new ThinScrollBar();
            scrollBar.Dock = DockStyle.Right;
            scrollBar.BackColor = Color.White;
            scrollBar.Visible = false;
            scrollBar.ValueChanged += scrollBar_ValueChanged;
            this.Controls.Add(canvas);
            this.Controls.Add(scrollBar);
            this.BackColor = Color.White;
        }

        public void SetGroups(List<ReqCardGroup> value)
        {
            try
            {
                groups = value ?? new List<ReqCardGroup>();
                scrollBar.Value = 0;
                Arrange();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            Arrange();
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            if (canvas != null) canvas.BackColor = BackColor;
            if (scrollBar != null) scrollBar.BackColor = BackColor;
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            baseFont = null;
            Arrange();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            ScrollBy(-e.Delta / 120 * scrollBar.SmallChange * 3);
        }

        private void canvas_MouseWheel(object sender, MouseEventArgs e)
        {
            ScrollBy(-e.Delta / 120 * scrollBar.SmallChange * 3);
        }

        private void scrollBar_ValueChanged(object sender, EventArgs e)
        {
            canvas.Top = -scrollBar.Value;
        }

        private void ScrollBy(int delta)
        {
            if (!scrollBar.Visible) return;
            int max = Math.Max(0, scrollBar.Maximum - scrollBar.LargeChange + 1);
            scrollBar.Value = Math.Max(0, Math.Min(max, scrollBar.Value + delta));
        }

        private void EnsureFonts()
        {
            Font font = this.Font ?? DevExpress.Utils.AppearanceObject.DefaultFont;
            if (baseFont == font && boldFont != null) return;
            baseFont = font;
            boldFont = new Font(font, FontStyle.Bold);
            smallFont = new Font(font.FontFamily, Math.Max(6f, font.Size - 0.75f), FontStyle.Regular);
            titleFont = new Font(smallFont, FontStyle.Bold);
        }

        /// <summary>Lays the cards out for the width of the view; the scroll bar shows when they are taller than the view.</summary>
        private void Arrange()
        {
            try
            {
                if (canvas == null) return;
                EnsureFonts();
                int full = Math.Max(0, this.ClientSize.Width);
                int height = ArrangeCards(full);
                bool scroll = height > this.ClientSize.Height && this.ClientSize.Height > 0;
                if (scroll)
                {
                    full = Math.Max(0, full - scrollBar.Width);
                    height = ArrangeCards(full);
                }
                layoutWidth = full;
                contentHeight = height;
                scrollBar.Visible = scroll;
                if (scroll)
                {
                    scrollBar.Minimum = 0;
                    scrollBar.LargeChange = Math.Max(1, this.ClientSize.Height);
                    scrollBar.SmallChange = Math.Max(1, baseFont.Height);
                    scrollBar.Maximum = Math.Max(0, contentHeight - 1);
                    int max = Math.Max(0, scrollBar.Maximum - scrollBar.LargeChange + 1);
                    if (scrollBar.Value > max) scrollBar.Value = max;
                }
                else if (scrollBar.Value != 0)
                {
                    scrollBar.Value = 0;
                }
                canvas.Size = new Size(layoutWidth, Math.Max(this.ClientSize.Height, contentHeight));
                canvas.Top = scroll ? -scrollBar.Value : 0;
                canvas.Invalidate();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Places the groups and their cards for the width; returns the height they take.
        /// Every card takes the whole width, one under the other, so that no card moves aside when another is taller;
        /// a wide card puts its services in columns instead.
        /// </summary>
        private int ArrangeCards(int width)
        {
            placed = new List<PlacedGroup>();
            int y = VIEW_PADDING;
            int cardWidth = Math.Max(40, width - VIEW_PADDING * 2);
            foreach (ReqCardGroup group in groups)
            {
                PlacedGroup pg = new PlacedGroup();
                pg.Group = group;
                pg.Top = y;
                y += titleFont.Height + 4;
                foreach (ReqCard card in group.Cards)
                {
                    PlacedCard pc = WrapCard(card, cardWidth);
                    int cardHeight = MeasureCardHeight(pc);
                    pc.Bounds = new Rectangle(VIEW_PADDING, y, cardWidth, cardHeight);
                    pg.Cards.Add(pc);
                    y += cardHeight + CARD_GAP;
                }
                y += GROUP_GAP - CARD_GAP;
                placed.Add(pg);
            }
            return y + VIEW_PADDING;
        }

        private static string JoinHeader(ReqCard card)
        {
            return String.IsNullOrEmpty(card.Order) ? (card.Code ?? "") : (card.Code ?? "") + " · " + card.Order;
        }

        /// <summary>
        /// Lines of the card at the width: room and department, then the services in as many columns as the width holds
        /// (filled top to bottom, then the next column), each name wrapped after its code.
        /// </summary>
        private PlacedCard WrapCard(ReqCard card, int cardWidth)
        {
            PlacedCard pc = new PlacedCard();
            pc.Card = card;
            int inner = Math.Max(20, cardWidth - CARD_PADDING * 2);
            pc.PlaceLines = WrapWords(card.Place, smallFont, inner);
            int count = card.Services.Count;
            int charWidth = Math.Max(1, TextRenderer.MeasureText(new string('a', 20), baseFont).Width / 20);
            int minColumn = charWidth * SERVICE_COLUMN_CHARS;
            int columns = Math.Max(1, Math.Min(Math.Max(1, count), (inner + COLUMN_GAP) / (minColumn + COLUMN_GAP)));
            pc.ColumnWidth = (inner - (columns - 1) * COLUMN_GAP) / columns;
            int perColumn = Math.Max(1, (count + columns - 1) / columns);
            pc.Columns = new List<List<int>>();
            pc.CodeWidths = new List<int>();
            pc.ServiceLines = new List<List<string>>();
            for (int i = 0; i < count; i++) pc.ServiceLines.Add(null);
            for (int c = 0; c < columns; c++)
            {
                List<int> indexes = new List<int>();
                int codeWidth = 0;
                for (int i = c * perColumn; i < Math.Min(count, (c + 1) * perColumn); i++)
                {
                    indexes.Add(i);
                    codeWidth = Math.Max(codeWidth, TextRenderer.MeasureText(card.Services[i].Code ?? "", smallFont).Width);
                }
                if (indexes.Count == 0) break;
                int nameWidth = Math.Max(20, pc.ColumnWidth - codeWidth - CODE_NAME_GAP - ICON - ICON_GAP);
                foreach (int i in indexes) pc.ServiceLines[i] = WrapWords(card.Services[i].Name, baseFont, nameWidth);
                pc.Columns.Add(indexes);
                pc.CodeWidths.Add(codeWidth);
            }
            return pc;
        }

        /// <summary>Height of one service: its name lines, its note, and the gap under it.</summary>
        private int MeasureServiceHeight(PlacedCard pc, int index)
        {
            List<string> lines = pc.ServiceLines[index];
            int height = Math.Max(1, lines != null ? lines.Count : 0) * baseFont.Height + 2;
            if (!String.IsNullOrEmpty(pc.Card.Services[index].Note)) height += smallFont.Height;
            return height;
        }

        private int MeasureCardHeight(PlacedCard pc)
        {
            int height = CARD_PADDING + Math.Max(ICON, boldFont.Height) + 2;
            height += pc.PlaceLines.Count * smallFont.Height;
            height += 5;
            int tallest = 0;
            foreach (List<int> column in pc.Columns)
            {
                int columnHeight = 0;
                foreach (int i in column) columnHeight += MeasureServiceHeight(pc, i);
                tallest = Math.Max(tallest, columnHeight);
            }
            return height + tallest + CARD_PADDING - 2;
        }

        private void PaintCards(Graphics g)
        {
            hotSpots = new List<KeyValuePair<Rectangle, Action>>();
            EnsureFonts();
            TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;
            if (groups.Count == 0)
            {
                if (!String.IsNullOrEmpty(EmptyText))
                    TextRenderer.DrawText(g, EmptyText, baseFont, new Rectangle(0, VIEW_PADDING * 3, layoutWidth, baseFont.Height + 4), LABEL, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
                return;
            }
            System.Drawing.Drawing2D.SmoothingMode oldMode = g.SmoothingMode;
            foreach (PlacedGroup pg in placed)
            {
                // group title: TYPE, then finished/total (green when all the requests are finished)
                string title = (pg.Group.Title ?? "").ToUpper();
                int titleWidth = TextRenderer.MeasureText(title, titleFont).Width;
                TextRenderer.DrawText(g, title, titleFont, new Rectangle(VIEW_PADDING + 2, pg.Top, titleWidth + 2, titleFont.Height), LABEL, flags);
                if (!String.IsNullOrEmpty(pg.Group.Summary))
                {
                    TextRenderer.DrawText(g, pg.Group.Summary, titleFont, new Rectangle(VIEW_PADDING + 2 + titleWidth + 6, pg.Top, 120, titleFont.Height),
                        pg.Group.IsDone ? DONE : PENDING, flags);
                }
                foreach (PlacedCard pc in pg.Cards)
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    using (System.Drawing.Drawing2D.GraphicsPath path = AdditionChipBar.RoundedRect(pc.Bounds, CARD_RADIUS))
                    using (SolidBrush brush = new SolidBrush(CARD_BACK))
                    {
                        g.FillPath(brush, path);
                    }
                    g.SmoothingMode = oldMode;
                    PaintCard(g, pc, flags);
                }
            }
        }

        private void PaintCard(Graphics g, PlacedCard pc, TextFormatFlags flags)
        {
            ReqCard card = pc.Card;
            Rectangle r = pc.Bounds;
            int x = r.X + CARD_PADDING, right = r.Right - CARD_PADDING;
            int y = r.Y + CARD_PADDING;
            int headerHeight = Math.Max(ICON, boldFont.Height);
            // header: status icon, request code and order number, resend icon at the right
            if (card.StatusImage != null) g.DrawImage(card.StatusImage, new Rectangle(x, y + (headerHeight - ICON) / 2, ICON, ICON));
            int textLeft = x + ICON + ICON_GAP;
            int textRight = right;
            if (card.CanResend && ResendImage != null)
            {
                Rectangle icon = new Rectangle(right - ICON, y + (headerHeight - ICON) / 2, ICON, ICON);
                g.DrawImage(ResendImage, icon);
                object tag = card.Tag;
                hotSpots.Add(new KeyValuePair<Rectangle, Action>(icon, () => { if (ResendClicked != null) ResendClicked(tag); }));
                textRight = icon.X - ICON_GAP;
            }
            TextRenderer.DrawText(g, JoinHeader(card), boldFont, new Rectangle(textLeft, y, Math.Max(0, textRight - textLeft), headerHeight), TEXT, flags);
            y += headerHeight + 2;
            foreach (string line in pc.PlaceLines)
            {
                TextRenderer.DrawText(g, line, smallFont, new Rectangle(x, y, right - x, smallFont.Height), INFO, flags);
                y += smallFont.Height;
            }
            using (Pen pen = new Pen(DIVIDER))
            {
                g.DrawLine(pen, x, y + 2, right, y + 2);
            }
            y += 5;
            // services by column: code muted (codes of a column share one width), name wrapped,
            // "view result" icon at the end of the first line; note under the name
            int servicesTop = y;
            for (int c = 0; c < pc.Columns.Count; c++)
            {
                int columnLeft = x + c * (pc.ColumnWidth + COLUMN_GAP);
                int columnRight = columnLeft + pc.ColumnWidth;
                int codeWidth = pc.CodeWidths[c];
                int nameLeft = columnLeft + codeWidth + CODE_NAME_GAP;
                int nameRight = columnRight - ICON - ICON_GAP;
                y = servicesTop;
                foreach (int i in pc.Columns[c])
                {
                    ReqCardService service = card.Services[i];
                    TextRenderer.DrawText(g, service.Code ?? "", smallFont, new Rectangle(columnLeft, y, codeWidth + 2, baseFont.Height), LABEL, flags);
                    if (service.CanViewResult && ResultImage != null)
                    {
                        Rectangle icon = new Rectangle(columnRight - ICON, y + (baseFont.Height - ICON) / 2, ICON, ICON);
                        g.DrawImage(ResultImage, icon);
                        object tag = service.Tag;
                        hotSpots.Add(new KeyValuePair<Rectangle, Action>(icon, () => { if (ViewResultClicked != null) ViewResultClicked(tag); }));
                    }
                    List<string> nameLines = pc.ServiceLines[i] ?? new List<string>();
                    if (nameLines.Count == 0) nameLines = new List<string> { "" };
                    foreach (string line in nameLines)
                    {
                        TextRenderer.DrawText(g, line, baseFont, new Rectangle(nameLeft, y, Math.Max(0, nameRight - nameLeft), baseFont.Height), TEXT, flags);
                        y += baseFont.Height;
                    }
                    if (!String.IsNullOrEmpty(service.Note))
                    {
                        TextRenderer.DrawText(g, service.Note, smallFont, new Rectangle(nameLeft, y, Math.Max(0, nameRight - nameLeft), smallFont.Height), INFO, flags);
                        y += smallFont.Height;
                    }
                    y += 2;
                }
            }
        }

        private int HitTest(Point point)
        {
            for (int i = 0; i < hotSpots.Count; i++)
            {
                if (Rectangle.Inflate(hotSpots[i].Key, 2, 2).Contains(point)) return i;
            }
            return -1;
        }

        private void canvas_MouseMove(object sender, MouseEventArgs e)
        {
            try
            {
                int index = HitTest(e.Location);
                canvas.Cursor = index >= 0 ? Cursors.Hand : Cursors.Default;
                string tip = null;
                if (index >= 0)
                {
                    Rectangle spot = hotSpots[index].Key;
                    tip = IsResendSpot(spot) ? ResendToolTip : ResultToolTip;
                }
                if (tip == shownToolTip) return;
                shownToolTip = tip;
                toolTip.SetToolTip(canvas, tip ?? "");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>The resend icon is the one in the header line of a card.</summary>
        private bool IsResendSpot(Rectangle spot)
        {
            foreach (PlacedGroup pg in placed)
            {
                foreach (PlacedCard pc in pg.Cards)
                {
                    if (pc.Bounds.Contains(spot.Location) && spot.Y < pc.Bounds.Y + CARD_PADDING + Math.Max(ICON, boldFont.Height)) return true;
                }
            }
            return false;
        }

        private void canvas_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (e.Button != MouseButtons.Left) return;
                int index = HitTest(e.Location);
                if (index >= 0) hotSpots[index].Value();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Text broken between words into lines of at most width.</summary>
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

        protected override void Dispose(bool disposing)
        {
            if (disposing && toolTip != null)
            {
                toolTip.Dispose();
                toolTip = null;
            }
            base.Dispose(disposing);
        }
    }
}
