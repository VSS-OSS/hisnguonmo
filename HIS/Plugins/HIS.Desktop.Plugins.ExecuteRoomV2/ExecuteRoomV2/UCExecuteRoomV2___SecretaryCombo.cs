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
using ACS.EFMODEL.DataModels;
using DevExpress.XtraEditors.Controls;
using HIS.Desktop.LocalStorage.BackendData;
using Inventec.Common.Controls.EditorLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Secretary box of the action bar. Same mechanism as the "Thu ky" box of the screen
    /// "Xu ly yeu cau": the selected user is remembered per machine (ControlState) and is sent
    /// with api/HisServiceReq/Start when a service request is started.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private const string SECRETARY_CONTROL_STATE_KEY = "cboSecretary";
        private const string ACS_USER_GET = "api/AcsUser/Get";
        /// <summary>True while the secretary controls are set by code.</summary>
        private bool isSettingSecretary = false;
        /// <summary>Active users of the secretary combo, null until the list is opened (or typed in) the first time.</summary>
        private List<ACS_USER> secretaryUsers = null;
        /// <summary>Users found one by one (saved secretary, login name typed) before the whole list is loaded.</summary>
        private List<ACS_USER> secretaryKnownUsers = new List<ACS_USER>();
        /// <summary>Load of the list started once the screen is shown, null when none runs.</summary>
        private Task<List<ACS_USER>> secretaryUsersTask = null;
        /// <summary>The list was asked (popup, typing) while the load runs: it opens when the load ends.</summary>
        private bool isSecretaryPopupWaiting = false;

        /// <summary>
        /// Called once the screen is shown (BeginInvoke at the end of the Load): the list is loaded without blocking the
        /// screen (BackendDataWorkerAsync, as the other plugins), so the first opening of the combo does not wait.
        /// </summary>
        private void StartLoadSecretaryUsers()
        {
            try
            {
                if (this.IsDisposed || secretaryUsers != null || secretaryUsersTask != null) return;
                secretaryUsersTask = LoadSecretaryUsersAsync();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private bool IsSecretaryLoadRunning()
        {
            return secretaryUsersTask != null && !secretaryUsersTask.IsCompleted;
        }

        /// <summary>Active users from the cache or the server; then the data source of the combo, and the popup when it was asked meanwhile.</summary>
        private async Task<List<ACS_USER>> LoadSecretaryUsersAsync()
        {
            List<ACS_USER> result = null;
            try
            {
                System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
                List<ACS_USER> all = await BackendDataWorkerAsync.Get<ACS_USER>();
                if (all != null)
                {
                    result = all.Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE).ToList();
                    Inventec.Common.Logging.LogSystem.Info("UCExecuteRoomV2: secretary list loaded in the background, " + result.Count + " users, " + watch.ElapsedMilliseconds + " ms");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            try
            {
                // back on the UI thread
                if (this.IsDisposed) return result;
                if (secretaryUsers == null && result != null)
                {
                    secretaryUsers = result;
                    RefreshSecretaryDataSource();
                }
                // a failed load is done again (on the UI thread) when the list is opened
                if (result == null) secretaryUsersTask = null;
                if (isSecretaryPopupWaiting)
                {
                    isSecretaryPopupWaiting = false;
                    cboSecretary.Cursor = Cursors.Default;
                    if (cboSecretary.ContainsFocus) cboSecretary.ShowPopup();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        /// <summary>
        /// Active users, loaded on first use (popup of the combo, login name typed): about 20,000 rows, too slow for the Load of the screen.
        /// </summary>
        private List<ACS_USER> GetActiveUsers()
        {
            if (secretaryUsers == null)
            {
                System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
                secretaryUsers = BackendDataWorker.Get<ACS_USER>()
                    .Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE).ToList();
                Inventec.Common.Logging.LogSystem.Info("UCExecuteRoomV2: secretary list loaded, " + secretaryUsers.Count + " users, " + watch.ElapsedMilliseconds + " ms");
            }
            return secretaryUsers;
        }

        /// <summary>
        /// One user by exact login name without loading the whole list: from the loaded list or the cache when there,
        /// else api/AcsUser/Get filtered by LOGINNAME. Null when not found (or not active when activeOnly).
        /// </summary>
        private ACS_USER FindSecretaryUser(string loginName, bool activeOnly)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(loginName)) return null;
                Func<ACS_USER, bool> match = o => o.LOGINNAME == loginName
                    && (!activeOnly || o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE);
                if (secretaryUsers != null) return secretaryUsers.FirstOrDefault(match);
                ACS_USER known = secretaryKnownUsers.FirstOrDefault(match);
                if (known != null) return known;
                List<ACS_USER> users;
                if (BackendDataWorker.IsExistsKey<ACS_USER>())
                {
                    users = BackendDataWorker.Get<ACS_USER>();
                }
                else
                {
                    ACS.Filter.AcsUserFilter filter = new ACS.Filter.AcsUserFilter();
                    filter.LOGINNAME = loginName;
                    users = new Inventec.Common.Adapter.BackendAdapter(new Inventec.Core.CommonParam()).Get<List<ACS_USER>>(
                        ACS_USER_GET, HIS.Desktop.ApiConsumer.ApiConsumers.AcsConsumer, filter, null);
                }
                ACS_USER user = users != null ? users.FirstOrDefault(match) : null;
                if (user != null) secretaryKnownUsers.Add(user);
                return user;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return null;
            }
        }

        /// <summary>
        /// Columns of the secretary combo. The data source only holds the users already known (saved secretary);
        /// the whole list is loaded when the popup opens the first time (cboSecretary_QueryPopUp).
        /// </summary>
        private void LoadSecretaryCombo()
        {
            try
            {
                List<ColumnInfo> columnInfos = new List<ColumnInfo>();
                columnInfos.Add(new ColumnInfo("LOGINNAME", GetLang("Combo.LoginName"), 120, 1));
                columnInfos.Add(new ColumnInfo("USERNAME", GetLang("Combo.UserName"), 220, 2));
                ControlEditorLoader.Load(cboSecretary, new List<ACS_USER>(secretaryKnownUsers), new ControlEditorADO("USERNAME", "LOGINNAME", columnInfos, true, 360));
                cboSecretary.QueryPopUp -= cboSecretary_QueryPopUp;
                cboSecretary.QueryPopUp += cboSecretary_QueryPopUp;
                cboSecretary.KeyPress -= cboSecretary_KeyPress;
                cboSecretary.KeyPress += cboSecretary_KeyPress;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Data source of the combo: the whole list when loaded, else the users known one by one.</summary>
        private void RefreshSecretaryDataSource()
        {
            try
            {
                cboSecretary.Properties.DataSource = secretaryUsers != null ? secretaryUsers : new List<ACS_USER>(secretaryKnownUsers);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>First opening of the list (button or typing): load the users; while the background load runs the popup waits for it.</summary>
        private void cboSecretary_QueryPopUp(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                if (!EnsureSecretaryListLoaded())
                {
                    e.Cancel = true;
                    isSecretaryPopupWaiting = true;
                    cboSecretary.Cursor = Cursors.WaitCursor;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>First character typed in the combo: load the users before the text is searched.</summary>
        private void cboSecretary_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!Char.IsControl(e.KeyChar) || e.KeyChar == '\b') EnsureSecretaryListLoaded();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>True when the list is there; false while the background load runs (it is not asked a second time).</summary>
        private bool EnsureSecretaryListLoaded()
        {
            try
            {
                if (secretaryUsers != null) return true;
                if (IsSecretaryLoadRunning())
                {
                    isSecretaryPopupWaiting = true;
                    return false;
                }
                Cursor oldCursor = Cursor.Current;
                Cursor.Current = Cursors.WaitCursor;
                try
                {
                    GetActiveUsers();
                    RefreshSecretaryDataSource();
                }
                finally
                {
                    Cursor.Current = oldCursor;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return true;
        }

        /// <summary>
        /// Restore the secretary selected last time on this machine. Called after InitControlState.
        /// </summary>
        private void InitSecretaryControlState()
        {
            try
            {
                if (this.currentControlStateRDO == null || this.currentControlStateRDO.Count == 0) return;
                var item = this.currentControlStateRDO.FirstOrDefault(o => o.KEY == SECRETARY_CONTROL_STATE_KEY && o.MODULE_LINK == ModuleLinkName);
                if (item == null || String.IsNullOrEmpty(item.VALUE)) return;
                ACS_USER user = FindSecretaryUser(item.VALUE, true);
                if (user == null) return;
                RefreshSecretaryDataSource();
                SetSecretary(user.LOGINNAME, false);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Set both secretary controls and optionally remember the selection.
        /// </summary>
        private void SetSecretary(string loginName, bool save)
        {
            try
            {
                isSettingSecretary = true;
                cboSecretary.EditValue = String.IsNullOrEmpty(loginName) ? null : loginName;
                txtSecretaryLoginname.Text = loginName ?? "";
                isSettingSecretary = false;
                if (save) SaveControlState(SECRETARY_CONTROL_STATE_KEY, loginName ?? "");
            }
            catch (Exception ex)
            {
                isSettingSecretary = false;
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Login name of the selected secretary, null when nobody is selected.
        /// </summary>
        internal string GetSecretaryLoginName()
        {
            try
            {
                if (cboSecretary == null || cboSecretary.EditValue == null) return null;
                string loginName = cboSecretary.EditValue.ToString();
                return String.IsNullOrWhiteSpace(loginName) ? null : loginName;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return null;
            }
        }

        /// <summary>
        /// Full name of the selected secretary, null when nobody is selected.
        /// </summary>
        internal string GetSecretaryUserName()
        {
            try
            {
                string loginName = GetSecretaryLoginName();
                if (String.IsNullOrEmpty(loginName)) return null;
                ACS_USER user = FindSecretaryUser(loginName, false);
                return user != null ? user.USERNAME : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return null;
            }
        }

        private void cboSecretary_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (isSettingSecretary || isLoadingControl) return;
                SetSecretary(GetSecretaryLoginName(), true);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void cboSecretary_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            try
            {
                if (e.Button.Kind == ButtonPredefines.Delete)
                {
                    SetSecretary(null, true);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Enter in the login name box: select the user with that login name, else open the list.
        /// </summary>
        private void txtSecretaryLoginname_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode != Keys.Enter) return;
                string code = (txtSecretaryLoginname.Text ?? "").Trim();
                if (String.IsNullOrEmpty(code))
                {
                    SetSecretary(null, true);
                    return;
                }
                // exact login name: one user asked to the server, without loading the whole list
                ACS_USER exact = secretaryUsers == null ? FindSecretaryUser(code, true) : null;
                if (exact != null)
                {
                    RefreshSecretaryDataSource();
                    SetSecretary(exact.LOGINNAME, true);
                    return;
                }
                // the list is still loading in the background: the popup opens when it is there
                if (secretaryUsers == null && IsSecretaryLoadRunning())
                {
                    cboSecretary.Focus();
                    cboSecretary.ShowPopup();
                    return;
                }
                List<ACS_USER> matches = GetActiveUsers()
                    .Where(o => o.LOGINNAME != null && o.LOGINNAME.Equals(code, StringComparison.OrdinalIgnoreCase)).ToList();
                RefreshSecretaryDataSource();
                if (matches.Count == 1)
                {
                    SetSecretary(matches[0].LOGINNAME, true);
                }
                else
                {
                    cboSecretary.Focus();
                    cboSecretary.ShowPopup();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
