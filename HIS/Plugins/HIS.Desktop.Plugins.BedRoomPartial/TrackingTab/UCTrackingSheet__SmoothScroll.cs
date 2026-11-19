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
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.BedRoomPartial.TrackingTab
{
    /// <summary>
    /// Task 57970: smooth mouse-wheel scrolling of the sheet grid. Rows are tall and of different heights, so the
    /// default wheel step (one row) jumps; here every wheel notch moves the view by a fixed number of pixels
    /// (GridView.TopRowPixel, needs OptionsBehavior.AllowPixelScrolling) with a short ease-out animation.
    /// </summary>
    public partial class UCTrackingSheet
    {
        /// <summary>Pixels per wheel notch (WHEEL_DELTA = 120)</summary>
        const int SCROLL_PIXELS_PER_NOTCH = 60;
        const int WHEEL_DELTA = 120;
        const int SCROLL_ANIMATION_INTERVAL_MS = 15;
        /// <summary>Part of the remaining distance covered at each animation step</summary>
        const double SCROLL_EASE_FACTOR = 0.35;

        Timer scrollAnimationTimer;
        int scrollTargetPixel = -1;

        private void InitSmoothScroll()
        {
            try
            {
                this.scrollAnimationTimer = new Timer();
                this.scrollAnimationTimer.Interval = SCROLL_ANIMATION_INTERVAL_MS;
                this.scrollAnimationTimer.Tick += this.scrollAnimationTimer_Tick;
                this.grdTracking.MouseWheel += this.grdTracking_MouseWheel;
                this.Disposed += (s, e) =>
                {
                    if (this.scrollAnimationTimer != null)
                    {
                        this.scrollAnimationTimer.Stop();
                        this.scrollAnimationTimer.Dispose();
                        this.scrollAnimationTimer = null;
                    }
                };
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void grdTracking_MouseWheel(object sender, MouseEventArgs e)
        {
            try
            {
                DevExpress.Utils.DXMouseEventArgs dxArgs = e as DevExpress.Utils.DXMouseEventArgs;
                if (dxArgs != null)
                    dxArgs.Handled = true; // the default handler scrolls by whole rows

                int start = this.scrollTargetPixel >= 0 ? this.scrollTargetPixel : this.grdViewTracking.TopRowPixel;
                int target = start - e.Delta * SCROLL_PIXELS_PER_NOTCH / WHEEL_DELTA;
                this.scrollTargetPixel = Math.Max(0, target);
                if (this.scrollAnimationTimer != null && !this.scrollAnimationTimer.Enabled)
                    this.scrollAnimationTimer.Start();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void scrollAnimationTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                int current = this.grdViewTracking.TopRowPixel;
                int distance = this.scrollTargetPixel - current;
                if (this.scrollTargetPixel < 0 || distance == 0)
                {
                    this.StopScrollAnimation();
                    return;
                }
                int step = (int)Math.Round(distance * SCROLL_EASE_FACTOR);
                if (step == 0)
                    step = Math.Sign(distance);
                this.grdViewTracking.TopRowPixel = current + step;

                // the grid clamps TopRowPixel at the end of the content: stop when it does not move any more
                if (this.grdViewTracking.TopRowPixel == current)
                    this.StopScrollAnimation();
            }
            catch (Exception ex)
            {
                this.StopScrollAnimation();
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void StopScrollAnimation()
        {
            if (this.scrollAnimationTimer != null)
                this.scrollAnimationTimer.Stop();
            this.scrollTargetPixel = -1;
        }
    }
}
