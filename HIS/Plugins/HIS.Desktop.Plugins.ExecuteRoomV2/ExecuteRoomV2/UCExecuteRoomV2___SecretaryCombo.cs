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
        /// <summary>True while the secretary controls are set by code.</summary>
        private bool isSettingSecretary = false;

        private List<ACS_USER> GetActiveUsers()
        {
            return BackendDataWorker.Get<ACS_USER>()
                .Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE).ToList();
        }

        private void LoadSecretaryCombo()
        {
            try
            {
                List<ColumnInfo> columnInfos = new List<ColumnInfo>();
                columnInfos.Add(new ColumnInfo("LOGINNAME", GetLang("Combo.LoginName"), 120, 1));
                columnInfos.Add(new ColumnInfo("USERNAME", GetLang("Combo.UserName"), 220, 2));
                ControlEditorLoader.Load(cboSecretary, GetActiveUsers(), new ControlEditorADO("USERNAME", "LOGINNAME", columnInfos, true, 360));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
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
                ACS_USER user = GetActiveUsers().FirstOrDefault(o => o.LOGINNAME == item.VALUE);
                if (user == null) return;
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
                ACS_USER user = BackendDataWorker.Get<ACS_USER>().FirstOrDefault(o => o.LOGINNAME == loginName);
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
                List<ACS_USER> matches = GetActiveUsers()
                    .Where(o => o.LOGINNAME != null && o.LOGINNAME.Equals(code, StringComparison.OrdinalIgnoreCase)).ToList();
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
