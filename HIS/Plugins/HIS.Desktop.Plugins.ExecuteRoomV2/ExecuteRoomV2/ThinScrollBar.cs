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
using System.Drawing;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Slim vertical scroll bar for the views drawn like chips: no arrows, no track box, a thin rounded thumb that gets
    /// darker under the mouse. Same values as a scroll bar (Minimum, Maximum, LargeChange, SmallChange, Value): the last
    /// value is Maximum - LargeChange + 1. Drag the thumb, click the track to move one page, or roll the wheel.
    /// </summary>
    public class ThinScrollBar : Control
    {
        private static readonly Color THUMB = Color.FromArgb(148, 163, 184);
        private static readonly Color THUMB_HOT = Color.FromArgb(100, 116, 139);
        private const int BAR_WIDTH = 10;
        private const int THUMB_WIDTH = 6;
        private const int THUMB_MIN_HEIGHT = 24;
        private const int END_GAP = 2;

        private int minimum = 0;
        private int maximum = 100;
        private int largeChange = 10;
        private int smallChange = 1;
        private int value = 0;
        private bool isHot = false;
        private bool isDragging = false;
        private int dragOffset = 0;
        private int topInset = 0;
        private Color topInsetColor = Color.Empty;

        public event EventHandler ValueChanged;

        public ThinScrollBar()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            this.Width = BAR_WIDTH;
            this.Cursor = Cursors.Default;
        }

        public int Minimum { get { return minimum; } set { minimum = value; SetValue(this.value); } }
        public int Maximum { get { return maximum; } set { maximum = value; SetValue(this.value); } }
        public int LargeChange { get { return largeChange; } set { largeChange = Math.Max(1, value); SetValue(this.value); } }
        public int SmallChange { get { return smallChange; } set { smallChange = Math.Max(1, value); } }
        public int Value { get { return value; } set { SetValue(value); } }

        /// <summary>Band at the top of the bar out of the track, drawn in TopInsetColor (beside the column headers of a grid).</summary>
        public int TopInset { get { return topInset; } set { int v = Math.Max(0, value); if (v == topInset) return; topInset = v; Invalidate(); } }
        public Color TopInsetColor { get { return topInsetColor; } set { if (value == topInsetColor) return; topInsetColor = value; Invalidate(); } }

        /// <summary>Last value the bar can take: the page then shows the end of the content.</summary>
        private int MaxValue { get { return Math.Max(minimum, maximum - largeChange + 1); } }

        private void SetValue(int newValue)
        {
            int clamped = Math.Max(minimum, Math.Min(MaxValue, newValue));
            if (clamped == value) { Invalidate(); return; }
            value = clamped;
            Invalidate();
            if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
        }

        /// <summary>Thumb at the place of the value; its height is the share of the content the page shows.</summary>
        private Rectangle GetThumb()
        {
            int track = Math.Max(1, this.Height - topInset - END_GAP * 2);
            int range = Math.Max(1, maximum - minimum + 1);
            int height = Math.Max(THUMB_MIN_HEIGHT, (int)((long)track * Math.Min(largeChange, range) / range));
            height = Math.Min(track, height);
            int span = MaxValue - minimum;
            int top = topInset + END_GAP + (span <= 0 ? 0 : (int)((long)(track - height) * (value - minimum) / span));
            return new Rectangle((this.Width - THUMB_WIDTH) / 2, top, THUMB_WIDTH, height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;
                g.Clear(this.BackColor);
                if (topInset > 0 && !topInsetColor.IsEmpty)
                {
                    using (SolidBrush inset = new SolidBrush(topInsetColor))
                    {
                        g.FillRectangle(inset, 0, 0, this.Width, topInset);
                    }
                }
                if (MaxValue <= minimum) return;
                System.Drawing.Drawing2D.SmoothingMode oldMode = g.SmoothingMode;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (System.Drawing.Drawing2D.GraphicsPath path = AdditionChipBar.RoundedRect(GetThumb(), THUMB_WIDTH / 2))
                using (SolidBrush brush = new SolidBrush(isHot || isDragging ? THUMB_HOT : THUMB))
                {
                    g.FillPath(brush, path);
                }
                g.SmoothingMode = oldMode;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHot = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHot = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            try
            {
                if (e.Button != MouseButtons.Left || e.Y < topInset) return;
                Rectangle thumb = GetThumb();
                if (e.Y >= thumb.Top && e.Y < thumb.Bottom)
                {
                    isDragging = true;
                    dragOffset = e.Y - thumb.Top;
                    this.Capture = true;
                    Invalidate();
                }
                else
                {
                    // click on the track: one page towards the click
                    SetValue(value + (e.Y < thumb.Top ? -largeChange : largeChange));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            try
            {
                if (!isDragging) return;
                Rectangle thumb = GetThumb();
                int track = Math.Max(1, this.Height - topInset - END_GAP * 2);
                int free = track - thumb.Height;
                if (free <= 0) return;
                int top = Math.Max(0, Math.Min(free, e.Y - dragOffset - END_GAP - topInset));
                SetValue(minimum + (int)((long)(MaxValue - minimum) * top / free));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (!isDragging) return;
            isDragging = false;
            this.Capture = false;
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            SetValue(value - e.Delta / 120 * smallChange * 3);
        }
    }
}
