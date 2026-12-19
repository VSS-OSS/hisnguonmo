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
using HIS.Desktop.Controls.Session;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using System;
using System.Collections.Generic;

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
                    string reason = GetAutoReloadSkipReason();
                    if (reason != null)
                    {
                        // this turn is skipped, the count starts again
                        Inventec.Common.Logging.LogSystem.Debug("UCExecuteRoomV2: automatic reload skipped (" + reason + ")");
                        RestartAutoReload();
                        return;
                    }
                    ReloadListInBackground();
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

        /// <summary>
        /// Why the automatic reload must not run now (null when it can): another load of the list runs, a filter box
        /// is being typed in, a list or a menu is open, a dialog is open over the screen.
        /// </summary>
        private string GetAutoReloadSkipReason()
        {
            try
            {
                if (isListLoading) return "loading";
                System.Windows.Forms.Form form = this.FindForm();
                System.Windows.Forms.Form active = System.Windows.Forms.Form.ActiveForm;
                if (active != null && active != form && active.Modal) return "dialog";
                if (popupMenuProcessor != null && popupMenuProcessor.IsMenuOpen) return "menu";
                if (filterToggleMenu != null && filterToggleMenu.Visible) return "menu";
                if (IsTypingInFilter()) return "typing";
                if (HasOpenPopup(this)) return "popup";
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return null;
        }

        /// <summary>
        /// The focused box is a box of the screen whose text was changed and not yet used: the patient box or the
        /// keyword box differ from the last load, or any other editor holds a change.
        /// </summary>
        private bool IsTypingInFilter()
        {
            try
            {
                if (txtPatientKey.ContainsFocus && (txtPatientKey.Text ?? "").Trim() != (lastLoadedPatientKey ?? "")) return true;
                if (txtSearchKey.ContainsFocus && (txtSearchKey.Text ?? "").Trim() != (lastLoadedSearchKey ?? "")) return true;
                System.Windows.Forms.Control focused = this.ActiveControl;
                while (focused != null)
                {
                    DevExpress.XtraEditors.BaseEdit edit = focused as DevExpress.XtraEditors.BaseEdit;
                    if (edit != null && edit.ContainsFocus && edit.IsModified) return true;
                    System.Windows.Forms.ContainerControl container = focused as System.Windows.Forms.ContainerControl;
                    focused = container != null ? container.ActiveControl : null;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return false;
        }

        /// <summary>A drop-down (combo, date, check list) of the screen is open.</summary>
        private bool HasOpenPopup(System.Windows.Forms.Control parent)
        {
            try
            {
                foreach (System.Windows.Forms.Control control in parent.Controls)
                {
                    DevExpress.XtraEditors.PopupBaseEdit popup = control as DevExpress.XtraEditors.PopupBaseEdit;
                    if (popup != null && popup.IsPopupOpen) return true;
                    if (control.HasChildren && HasOpenPopup(control)) return true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return false;
        }

        /// <summary>
        /// Automatic reload: the list is loaded without the waiting form and without blocking the screen; when it ends,
        /// if no other load was started meanwhile, the list is replaced keeping the focused row, the ticked rows and the
        /// scroll position, and the cache of the right panels for the rows still there.
        /// </summary>
        private async void ReloadListInBackground()
        {
            int version = ++listLoadVersion;
            isListLoading = true;
            try
            {
                ListQuery query = BuildListQuery();
                ListLoadResult result = await System.Threading.Tasks.Task.Run(() => LoadListDataAsync(query));
                if (version != listLoadVersion || this.IsDisposed) return;

                string focusedKey = GetRowKey(GetFocusedRow());
                int topRowIndex = gridViewSereServ.TopRowIndex;
                HashSet<string> selectedKeys = GetSelectedRowKeys();
                bool wasFirstPage = startPage == 0;

                SetLoadedList(result, true);
                SessionManager.ProcessTokenLost(result.Param);
                ApplyLocalFilter();
                if (wasFirstPage) RestoreGridPosition(focusedKey, topRowIndex, selectedKeys);
                CreateThreadCallPatientRefresh();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            finally
            {
                if (version == listLoadVersion)
                {
                    isListLoading = false;
                    if (!this.IsDisposed) RestartAutoReload();
                }
            }
        }

        /// <summary>Keys of the ticked rows of the page.</summary>
        private HashSet<string> GetSelectedRowKeys()
        {
            HashSet<string> result = new HashSet<string>();
            try
            {
                int[] handles = gridViewSereServ.GetSelectedRows();
                if (handles == null) return result;
                foreach (int handle in handles)
                {
                    if (handle < 0) continue;
                    string key = GetRowKey(gridViewSereServ.GetRow(handle) as SereServRowADO);
                    if (key != null) result.Add(key);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        /// <summary>After an automatic reload: the same row focused, the same rows ticked, the same top row (when the rows are still on the page).</summary>
        private void RestoreGridPosition(string focusedKey, int topRowIndex, HashSet<string> selectedKeys)
        {
            try
            {
                int focusedHandle = -1;
                gridViewSereServ.BeginSelection();
                try
                {
                    for (int handle = 0; handle < gridViewSereServ.RowCount; handle++)
                    {
                        string key = GetRowKey(gridViewSereServ.GetRow(handle) as SereServRowADO);
                        if (key == null) continue;
                        if (key == focusedKey) focusedHandle = handle;
                        if (selectedKeys != null && selectedKeys.Contains(key)) gridViewSereServ.SelectRow(handle);
                    }
                }
                finally
                {
                    gridViewSereServ.EndSelection();
                }
                if (focusedHandle >= 0 && gridViewSereServ.FocusedRowHandle != focusedHandle)
                {
                    gridViewSereServ.FocusedRowHandle = focusedHandle;
                }
                if (topRowIndex > 0) gridViewSereServ.TopRowIndex = Math.Min(topRowIndex, Math.Max(0, gridViewSereServ.RowCount - 1));
                if (focusedHandle >= 0) gridViewSereServ.MakeRowVisible(focusedHandle);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Text of the patient box and the keyword box used by the last load.</summary>
        private string lastLoadedPatientKey = null;
        private string lastLoadedSearchKey = null;

        private void RememberLoadedFilterText()
        {
            try
            {
                lastLoadedPatientKey = (txtPatientKey.Text ?? "").Trim();
                lastLoadedSearchKey = (txtSearchKey.Text ?? "").Trim();
            }
            catch (Exception ex)
            {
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
