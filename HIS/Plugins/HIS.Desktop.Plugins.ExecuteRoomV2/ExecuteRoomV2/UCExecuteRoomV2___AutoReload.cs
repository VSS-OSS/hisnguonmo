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

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Automatic reload of the list, copied from the screen "Xu ly yeu cau" (UCExecuteRoom.cs: timerAutoReload_Tick,
    /// btnRefesh_Click; UCExecuteRoom___Load.cs: MAX_TIME_RELOAD). The box "Tu dong tai lai" is shown when
    /// HIS.EXECUTE_ROOM.MAX_TIME_AUTO_RELOAD (milliseconds) is greater than 0; when it is ticked the list is
    /// reloaded after that time, the remaining seconds are shown in the caption.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private const int AUTO_RELOAD_TICK_MS = 1000;
        private System.Windows.Forms.Timer timerAutoReload = null;
        private long autoReloadElapsed = 0;

        /// <summary>Show the box only when the configuration has a time.</summary>
        private void InitAutoReload()
        {
            try
            {
                bool isEnabled = HisConfigCFG.MaxTimeAutoReload > 0;
                lciChkAutoReload.Visibility = isEnabled ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                if (!isEnabled) chkAutoReload.Checked = false;
                SetAutoReloadCaption(-1);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void chkAutoReload_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (!isNotLoadWhileChangeControlStateInFirst)
                {
                    SaveControlState(chkAutoReload.Name, chkAutoReload.Checked ? "1" : "");
                }
                RestartAutoReload();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Start counting again (after every load), or stop when the box is not ticked.</summary>
        private void RestartAutoReload()
        {
            try
            {
                long maxTime = HisConfigCFG.MaxTimeAutoReload;
                if (!chkAutoReload.Checked || maxTime <= 0)
                {
                    if (timerAutoReload != null) timerAutoReload.Stop();
                    SetAutoReloadCaption(-1);
                    return;
                }
                if (timerAutoReload == null)
                {
                    timerAutoReload = new System.Windows.Forms.Timer();
                    timerAutoReload.Interval = AUTO_RELOAD_TICK_MS;
                    timerAutoReload.Tick += timerAutoReload_Tick;
                }
                autoReloadElapsed = 0;
                SetAutoReloadCaption(maxTime / 1000);
                timerAutoReload.Stop();
                timerAutoReload.Start();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void timerAutoReload_Tick(object sender, EventArgs e)
        {
            try
            {
                if (this.IsDisposed)
                {
                    timerAutoReload.Stop();
                    return;
                }
                long maxTime = HisConfigCFG.MaxTimeAutoReload;
                autoReloadElapsed += AUTO_RELOAD_TICK_MS;
                if (autoReloadElapsed >= maxTime)
                {
                    timerAutoReload.Stop();
                    FillDataToGridControl();
                    return;
                }
                SetAutoReloadCaption((maxTime - autoReloadElapsed) / 1000);
            }
            catch (Exception ex)
            {
                if (timerAutoReload != null) timerAutoReload.Stop();
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Caption of the box without the count: from Lang.resx, else the caption of the Designer.</summary>
        private string autoReloadBaseCaption = null;

        private string GetAutoReloadBaseCaption()
        {
            try
            {
                if (String.IsNullOrEmpty(autoReloadBaseCaption))
                {
                    string caption = GetLang("UCExecuteRoomV2.chkAutoReload.Properties.Caption");
                    autoReloadBaseCaption = String.IsNullOrEmpty(caption) ? chkAutoReload.Properties.Caption : caption;
                }
                return autoReloadBaseCaption;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return "";
            }
        }

        /// <summary>Caption of the box with the remaining seconds (negative: no count).</summary>
        private void SetAutoReloadCaption(long remainSeconds)
        {
            try
            {
                string caption = GetAutoReloadBaseCaption();
                chkAutoReload.Properties.Caption = remainSeconds >= 0 ? String.Format("{0} ({1})", caption, remainSeconds) : caption;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
