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
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.Controls.Session;
using HIS.Desktop.Plugins.ConnectionTest.ADO;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.LanguageManager;
using Inventec.Desktop.Common.Message;
using LIS.EFMODEL.DataModels;
using LIS.SDO;
using System;

namespace HIS.Desktop.Plugins.ConnectionTest
{
    /// <summary>
    /// TKT-195 (V+ 64054): clear the result machine ("Máy trả KQ") of a service row.
    /// Before: the in-cell editor only had the dropdown button and the save handler ignored an empty value,
    /// so a wrongly selected machine could not be removed.
    /// </summary>
    public partial class UC_ConnectionTest
    {
        private const string URI_LIS_SAMPLE_SERVICE_UPDATE_MACHINE = "api/LisSampleService/UpdateMachine";

        /// <summary>
        /// Adds a clear (X) button to the machine editor of service rows. Added at runtime so the Designer stays untouched.
        /// Must run after SetCaptionByLanguageKey (tooltip comes from Lang resources).
        /// </summary>
        private void InitClearMachineButton()
        {
            try
            {
                EditorButton btnClearMachine = new EditorButton(ButtonPredefines.Delete);
                btnClearMachine.ToolTip = Inventec.Common.Resource.Get.Value("UC_ConnectionTest.GridLookUpEdit__Machine.BtnClear.ToolTip", Resources.ResourceLanguageManager.LanguageResource, LanguageManager.GetCulture());
                this.GridLookUpEdit__Machine.Buttons.Add(btnClearMachine);
                this.GridLookUpEdit__Machine.ButtonClick += this.GridLookUpEdit__Machine_ButtonClick;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void GridLookUpEdit__Machine_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            try
            {
                if (e.Button == null || e.Button.Kind != ButtonPredefines.Delete)
                    return;

                GridLookUpEdit editor = sender as GridLookUpEdit;
                TestLisResultADO data = this.treeListSereServTein.FocusedNode != null
                    ? this.treeListSereServTein.GetDataRecordByNode(this.treeListSereServTein.FocusedNode) as TestLisResultADO
                    : null;
                if (editor == null || data == null || editor.EditValue == null)
                    return;

                // Save first, then clear the cell: if the API fails the row keeps showing what is stored.
                if (!this.ProcessClearMachine(data))
                    return;

                // GridLookUpEdit__Machine_EditValueChanged ignores an empty value, so this does not call the API again.
                editor.EditValue = null;
                this.treeListSereServTein.PostEditor();
                this.treeListSereServTein.RefreshNode(this.treeListSereServTein.FocusedNode);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Saves an empty machine for the sample service. LIS assigns MachineId as sent (LisSampleServiceEvUpdateMachineBehaviorSDO),
        /// so null clears LIS_SAMPLE_SERVICE.MACHINE_ID. The index rows (LIS_RESULT.MACHINE_ID) follow the parent row on the next
        /// "Lưu" because the parent MACHINE_ID then differs from MACHINE_ID_OLD, the same way as when a machine is changed.
        /// </summary>
        private bool ProcessClearMachine(TestLisResultADO data)
        {
            bool success = false;
            CommonParam param = new CommonParam();
            try
            {
                if (data == null || !data.SAMPLE_SERVICE_ID.HasValue)
                    return false;

                LisSampleServiceMachineSDO sdo = new LisSampleServiceMachineSDO();
                sdo.MachineId = null;
                sdo.SampleServiceId = data.SAMPLE_SERVICE_ID.Value;
                Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => sdo), sdo));

                WaitingManager.Show();
                LIS_SAMPLE_SERVICE rs = new BackendAdapter(param).Post<LIS_SAMPLE_SERVICE>(URI_LIS_SAMPLE_SERVICE_UPDATE_MACHINE, ApiConsumers.LisConsumer, sdo, param);
                success = rs != null;
                if (success)
                {
                    data.MACHINE_ID = null;
                }
                WaitingManager.Hide();
                MessageManager.Show(this.ParentForm, param, success);
                SessionManager.ProcessTokenLost(param);
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
                success = false;
            }
            return success;
        }
    }
}
