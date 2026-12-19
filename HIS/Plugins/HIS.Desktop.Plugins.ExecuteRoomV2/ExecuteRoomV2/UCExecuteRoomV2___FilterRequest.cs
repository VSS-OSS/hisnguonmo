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
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using HIS.Desktop.Utilities.Extensions;
using Inventec.Common.Adapter;
using Inventec.Common.Controls.EditorLoader;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Third filter row, copied from the screen "Xu ly yeu cau" (UCExecuteRoom.cs, UCExecuteRoom___Load.cs):
    /// "Dich vu" (services of the room, or their parent groups when ExecuteRoom.FilterByParentService = 1),
    /// "Dien dieu tri", "Hop dong KSK", "Ke don CLS", "No vien phi" and "Co KQ" (test rooms only).
    /// The service filter runs on the loaded rows; the other filters are request filters sent to the server.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        /// <summary>Group "Khac" of the services without parent (FilterByParentService = 1).</summary>
        private const long OTHER_SERVICE_GROUP_ID = 0;
        private const string OTHER_SERVICE_GROUP_CODE = "OTHER";

        /// <summary>Parent of every service, used by the service filter in parent mode.</summary>
        private Dictionary<long, long?> serviceParentIds = new Dictionary<long, long?>();
        /// <summary>Number of items of the service combo, to know when everything is selected.</summary>
        private int serviceComboCount = 0;

        #region Load combos
        private void LoadRequestFilterCombos()
        {
            try
            {
                List<ComboADO> treatmentTypes = new List<ComboADO>();
                treatmentTypes.Add(new ComboADO((long)TreatmentTypeFilter.Exam, GetLang("TreatmentTypeFilter.Exam")));
                treatmentTypes.Add(new ComboADO((long)TreatmentTypeFilter.InPatient, GetLang("TreatmentTypeFilter.InPatient")));
                treatmentTypes.Add(new ComboADO((long)TreatmentTypeFilter.OutPatient, GetLang("TreatmentTypeFilter.OutPatient")));
                LoadComboStatic(cboTreatmentType, treatmentTypes, 160);

                List<ComboADO> debts = new List<ComboADO>();
                debts.Add(new ComboADO((long)DebtFilter.NotInDebt, GetLang("DebtFilter.NotInDebt")));
                debts.Add(new ComboADO((long)DebtFilter.InDebt, GetLang("DebtFilter.InDebt")));
                LoadComboStatic(cboInDebt, debts, 160);

                List<ComboADO> subclinicalPres = new List<ComboADO>();
                subclinicalPres.Add(new ComboADO((long)SubclinicalPresFilter.NotEnough, GetLang("SubclinicalPresFilter.NotEnough")));
                subclinicalPres.Add(new ComboADO((long)SubclinicalPresFilter.Enough, GetLang("SubclinicalPresFilter.Enough")));
                LoadComboStatic(cboSubclinicalPres, subclinicalPres, 180);

                LoadComboKskContract();
                LoadComboService();
                ShowCheckBoxIsResult();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>True once the contracts of cboKskContract are loaded (first opening of the list).</summary>
        private bool isKskContractLoaded = false;

        /// <summary>
        /// Columns of the health examination contract combo, without data: the contracts are loaded
        /// when the list opens the first time (cboKskContract_QueryPopUp).
        /// </summary>
        private void LoadComboKskContract()
        {
            try
            {
                List<ColumnInfo> columnInfos = new List<ColumnInfo>();
                columnInfos.Add(new ColumnInfo("KSK_CONTRACT_CODE", GetLang("Combo.Code"), 150, 1));
                ControlEditorLoader.Load(cboKskContract, new List<HIS_KSK_CONTRACT>(), new ControlEditorADO("KSK_CONTRACT_CODE", "ID", columnInfos, true, 150));
                isKskContractLoaded = false;
                cboKskContract.QueryPopUp -= cboKskContract_QueryPopUp;
                cboKskContract.QueryPopUp += cboKskContract_QueryPopUp;
                cboKskContract.KeyPress -= cboKskContract_KeyPress;
                cboKskContract.KeyPress += cboKskContract_KeyPress;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Active health examination contracts, newest first (UCExecuteRoom.cs, InitComboSucKhoe). Loaded once.</summary>
        private void EnsureKskContractLoaded()
        {
            try
            {
                if (isKskContractLoaded) return;
                CommonParam param = new CommonParam();
                HisKskContractViewFilter filter = new HisKskContractViewFilter();
                filter.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                filter.ORDER_DIRECTION = "DESC";
                filter.ORDER_FIELD = "CREATE_TIME";
                List<HIS_KSK_CONTRACT> data = new BackendAdapter(param).Get<List<HIS_KSK_CONTRACT>>(
                    ExecuteRoomV2UriStore.HIS_KSK_CONTRACT_GET_VIEW, ApiConsumers.MosConsumer, filter, param);
                // a failed call (null) is asked again at the next opening
                if (data == null) return;
                isKskContractLoaded = true;
                cboKskContract.Properties.DataSource = data;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void cboKskContract_QueryPopUp(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                EnsureKskContractLoaded();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>First character typed in the combo: load the contracts before the text is searched.</summary>
        private void cboKskContract_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            try
            {
                if (!Char.IsControl(e.KeyChar) || e.KeyChar == '\b') EnsureKskContractLoaded();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Services of the working room (V_HIS_SERVICE_ROOM), or their parent services plus "Khac"
        /// when HIS.Desktop.Plugins.ExecuteRoom.FilterByParentService = 1. Multi selection with check marks.
        /// </summary>
        private void LoadComboService()
        {
            try
            {
                long roomId = GetRoomId();
                HashSet<long> roomServiceIds = new HashSet<long>(BackendDataWorker.Get<V_HIS_SERVICE_ROOM>().Where(o => o.ROOM_ID == roomId).Select(o => o.SERVICE_ID));
                List<V_HIS_SERVICE> services = BackendDataWorker.Get<V_HIS_SERVICE>();
                serviceParentIds = services.GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First().PARENT_ID);

                List<V_HIS_SERVICE> data;
                if (HisConfigCFG.FilterByParentService)
                {
                    List<V_HIS_SERVICE> leaves = services.Where(o => roomServiceIds.Contains(o.ID) && o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE && o.IS_LEAF == 1).ToList();
                    HashSet<long> parentIds = new HashSet<long>(leaves.Where(o => o.PARENT_ID.HasValue).Select(o => o.PARENT_ID.Value));
                    data = services.Where(o => parentIds.Contains(o.ID)).OrderBy(o => o.SERVICE_NAME).ToList();
                    if (leaves.Any(o => !o.PARENT_ID.HasValue))
                    {
                        V_HIS_SERVICE other = new V_HIS_SERVICE();
                        other.ID = OTHER_SERVICE_GROUP_ID;
                        other.SERVICE_CODE = OTHER_SERVICE_GROUP_CODE;
                        other.SERVICE_NAME = GetLang("ServiceFilter.Other");
                        data.Add(other);
                    }
                }
                else
                {
                    data = services.Where(o => roomServiceIds.Contains(o.ID) && o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE).OrderBy(o => o.SERVICE_NAME).ToList();
                }
                serviceComboCount = data.Count;

                cboService.Properties.DataSource = data;
                cboService.Properties.DisplayMember = "SERVICE_NAME";
                cboService.Properties.ValueMember = "ID";
                cboService.Properties.View.Columns.Clear();
                DevExpress.XtraGrid.Columns.GridColumn colCode = cboService.Properties.View.Columns.AddField("SERVICE_CODE");
                colCode.VisibleIndex = 1;
                colCode.Width = 100;
                colCode.Caption = GetLang("Combo.Code");
                DevExpress.XtraGrid.Columns.GridColumn colName = cboService.Properties.View.Columns.AddField("SERVICE_NAME");
                colName.VisibleIndex = 2;
                colName.Width = 400;
                colName.Caption = GetLang("Combo.Name");
                cboService.Properties.View.OptionsView.ShowColumnHeaders = true;
                cboService.Properties.View.OptionsSelection.MultiSelect = true;
                cboService.Properties.PopupFormWidth = 500;
                cboService.Properties.ImmediatePopup = true;
                cboService.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;

                if (!(cboService.Properties.Tag is GridCheckMarksSelection))
                {
                    GridCheckMarksSelection gridCheck = new GridCheckMarksSelection(cboService.Properties);
                    gridCheck.SelectionChanged += new GridCheckMarksSelection.SelectionChangedEventHandler(ServiceSelectionChanged);
                    cboService.Properties.Tag = gridCheck;
                    cboService.CustomDisplayText += cboService_CustomDisplayText;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// "Co KQ" is used in a test room only (UCExecuteRoom.cs, ShowCheckBoxIsResult): shown there, hidden in the other rooms.
        /// While hidden it leaves the filter table (SyncConditionalFilterItems) and does not filter (the Data reads its visibility).
        /// </summary>
        private void ShowCheckBoxIsResult()
        {
            try
            {
                V_HIS_EXECUTE_ROOM executeRoom = GetWorkingExecuteRoom();
                bool isTestRoom = executeRoom != null && executeRoom.IS_TEST == 1;
                chkIsResult.Enabled = isTestRoom;
                lciChkIsResult.Visibility = isTestRoom ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                filterTableSignature = null;
                AlignFilterColumns();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Default values of the third filter row: everything empty.</summary>
        private void SetDefaultRequestFilters()
        {
            try
            {
                cboTreatmentType.EditValue = null;
                cboKskContract.EditValue = null;
                cboSubclinicalPres.EditValue = null;
                cboInDebt.EditValue = null;
                chkIsResult.Checked = false;
                GridCheckMarksSelection gridCheck = cboService.Properties.Tag as GridCheckMarksSelection;
                if (gridCheck != null) gridCheck.ClearSelection(cboService.Properties.View);
                cboService.EditValue = null;
                cboService.Text = "";
                // the hidden boxes of the collapsed filter are empty again: "Mo rong" without a number
                UpdateFilterToggleText();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        #region Events
        private void chkIsResult_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (isLoadingControl) return;
                RequestServerFilterLoad();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void ServiceSelectionChanged(object sender, EventArgs e)
        {
            try
            {
                cboService.Text = GetSelectedServiceNames();
                UpdateFilterToggleText();
                if (isLoadingControl) return;
                ApplyLocalFilter();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void cboService_CustomDisplayText(object sender, DevExpress.XtraEditors.Controls.CustomDisplayTextEventArgs e)
        {
            try
            {
                e.DisplayText = GetSelectedServiceNames();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private string GetSelectedServiceNames()
        {
            StringBuilder sb = new StringBuilder();
            GridCheckMarksSelection gridCheck = cboService.Properties.Tag as GridCheckMarksSelection;
            if (gridCheck == null) return "";
            foreach (object item in gridCheck.Selection)
            {
                V_HIS_SERVICE service = item as V_HIS_SERVICE;
                if (service == null) continue;
                if (sb.Length > 0) sb.Append(", ");
                sb.Append(service.SERVICE_NAME);
            }
            return sb.ToString();
        }
        #endregion

        #region Client filter
        /// <summary>
        /// IDs selected in the service combo; null when nothing or everything is selected (no filter).
        /// </summary>
        private HashSet<long> GetSelectedServiceIds()
        {
            GridCheckMarksSelection gridCheck = cboService.Properties.Tag as GridCheckMarksSelection;
            if (gridCheck == null || gridCheck.SelectedCount == 0 || gridCheck.SelectedCount >= serviceComboCount) return null;
            HashSet<long> result = new HashSet<long>();
            foreach (object item in gridCheck.Selection)
            {
                V_HIS_SERVICE service = item as V_HIS_SERVICE;
                if (service != null) result.Add(service.ID);
            }
            return result;
        }

        /// <summary>
        /// Row passes the service filter: its service is selected, or (parent mode) its parent group is selected,
        /// "Khac" standing for the services without parent. A request row without service never passes an active filter.
        /// </summary>
        private bool IsMatchServiceFilter(SereServRowADO row, HashSet<long> selectedIds)
        {
            if (selectedIds == null) return true;
            if (row.IsServiceReqOnly) return false;
            if (!HisConfigCFG.FilterByParentService) return selectedIds.Contains(row.SERVICE_ID);
            long? parentId;
            serviceParentIds.TryGetValue(row.SERVICE_ID, out parentId);
            return selectedIds.Contains(parentId.HasValue ? parentId.Value : OTHER_SERVICE_GROUP_ID);
        }
        #endregion
    }
}
