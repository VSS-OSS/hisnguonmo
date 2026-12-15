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
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using HIS.Desktop.Plugins.SurgServiceReqExecute.Resources;
using HIS.Desktop.Utility;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.SurgServiceReqExecute
{
    /// <summary>
    /// TN-161: a service cancelled by "Swap service" (IS_NO_EXECUTE has value, shown with strikeout)
    /// is view only: no input, edit, save, finish or print. Only the replacement service can be processed.
    /// </summary>
    public partial class SurgServiceReqExecuteControl : UserControlBase
    {
        // Control states captured right before locking, restored at the start of the next SetEnableControl
        // so the permission branches of SetEnableControl always start from the normal state
        private Dictionary<BaseEdit, bool> noExecuteReadOnlyStates;
        private Dictionary<EditorButton, bool> noExecuteEditorButtonStates;
        private Dictionary<Control, bool> noExecuteEnabledStates;
        private bool noExecuteEkipLockedState;
        private bool noExecuteEkipGridReadOnlyState;

        private bool IsSereServNoExecute(V_HIS_SERE_SERV_5 data)
        {
            bool result = false;
            try
            {
                result = data != null && data.IS_NO_EXECUTE.HasValue;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        /// <summary>
        /// Returns true (and warns the user) when the focused service was cancelled: the caller must stop.
        /// </summary>
        private bool CheckAndWarnNoExecuteService()
        {
            bool result = false;
            try
            {
                if (IsSereServNoExecute(this.sereServ))
                {
                    result = true;
                    Inventec.Common.Logging.LogSystem.Warn("TN-161: chan thao tac tren dich vu da huy. SERE_SERV_ID=" + this.sereServ.ID);
                    XtraMessageBox.Show(ResourceMessage.DichVuDaHuyChiDuocXemLai, ResourceMessage.ThongBao, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        private List<BaseEdit> GetNoExecuteLockEdits()
        {
            return new List<BaseEdit>
            {
                txtIcdCode1, txtIcd1, cboIcd1, chkIcd1,
                txtIcdCode2, txtIcd2, cboIcd2, chkIcd2,
                txtIcdCode3, txtIcd3, cboIcd3, chkIcd3,
                txtIcdCmCode, txtIcdCmName, cboIcdCmName, chkIcdCm,
                txtIcdCmSubCode, txtIcdCmSubName, txtIcdExtraCode, txtIcdText,
                txtPtttGroupCode, cbbPtttGroup, txtMANNER,
                txtMethodCode, cboMethod, txtPhuongPhapTT, cboPhuongPhapThucTe,
                txtPhuongPhap2, cboPhuongPhap2, txtEmotionlessMethod, cbbEmotionlessMethod,
                txtKQVoCam, cboKQVoCam, txtLoaiPT, cboLoaiPT,
                txtBanMoCode, cboBanMo, txtMoKTCao, cboMoKTCao,
                txtMachineCode, cboMachine, txtBlood, cbbBlood, txtBloodRh, cbbBloodRh,
                txtCondition, cboCondition, txtCatastrophe, cboCatastrophe,
                txtDeathSurg, cboDeathSurg, cboEndDeptSubs, cboHospSubs,
                dtStart, dtFinish, spinExcuteTimeAdd,
                cboDepartment, cboEkipTemp, cboPtttTemp, chkSaveGroup,
                txtDescription, txtConclude, txtResultNote, txtIntructionNote
            };
        }

        private List<Control> GetNoExecuteLockButtons()
        {
            // btnChonMauPTCHuyenKhoaMat stays enabled: the detail form is opened in view only mode
            return new List<Control>
            {
                btnSave, btnFinish, btnPrint, btnSwapService,
                btnAssignBlood, btnAssignPre, btnPresYhct, btnTuTruc,
                dropDownButtonGPBL, ddbPhatSinh, btnOther,
                btnChoosePtttMethods, btnCoppyInfo, btnImagePublic, btnCreateImageLuuDo,
                btnSaveEkipTemp, btnSavePtttTemp
            };
        }

        /// <summary>
        /// Called at the end of SetEnableControl: locks the screen when the focused service was cancelled.
        /// </summary>
        private void LockControlForNoExecuteService()
        {
            try
            {
                if (!IsSereServNoExecute(this.sereServ))
                    return;

                Inventec.Common.Logging.LogSystem.Debug("TN-161: khoa giao dien dich vu da huy. SERE_SERV_ID=" + this.sereServ.ID);
                noExecuteReadOnlyStates = new Dictionary<BaseEdit, bool>();
                noExecuteEditorButtonStates = new Dictionary<EditorButton, bool>();
                noExecuteEnabledStates = new Dictionary<Control, bool>();

                foreach (var edit in GetNoExecuteLockEdits())
                {
                    if (edit == null || noExecuteReadOnlyStates.ContainsKey(edit))
                        continue;
                    noExecuteReadOnlyStates[edit] = edit.Properties.ReadOnly;
                    edit.Properties.ReadOnly = true;

                    var buttonProperties = edit.Properties as RepositoryItemButtonEdit;
                    if (buttonProperties != null)
                    {
                        foreach (EditorButton button in buttonProperties.Buttons)
                        {
                            noExecuteEditorButtonStates[button] = button.Enabled;
                            button.Enabled = false;
                        }
                    }
                }

                foreach (var control in GetNoExecuteLockButtons())
                {
                    if (control == null || noExecuteEnabledStates.ContainsKey(control))
                        continue;
                    noExecuteEnabledStates[control] = control.Enabled;
                    control.Enabled = false;
                }

                if (ucEkip != null)
                {
                    noExecuteEkipLockedState = ucEkip.IsControlLocked();
                    ucEkip.SetEnableControl(true);
                }
                noExecuteEkipGridReadOnlyState = IsReadOnlyGridViewEkipUser;
                IsReadOnlyGridViewEkipUser = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Called at the start of SetEnableControl: puts back what LockControlForNoExecuteService changed.
        /// </summary>
        private void RestoreControlForNoExecuteService()
        {
            try
            {
                if (noExecuteReadOnlyStates == null)
                    return;

                foreach (var item in noExecuteReadOnlyStates)
                    item.Key.Properties.ReadOnly = item.Value;
                foreach (var item in noExecuteEditorButtonStates)
                    item.Key.Enabled = item.Value;
                foreach (var item in noExecuteEnabledStates)
                    item.Key.Enabled = item.Value;

                if (ucEkip != null)
                    ucEkip.SetEnableControl(noExecuteEkipLockedState);
                IsReadOnlyGridViewEkipUser = noExecuteEkipGridReadOnlyState;

                noExecuteReadOnlyStates = null;
                noExecuteEditorButtonStates = null;
                noExecuteEnabledStates = null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
