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
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using HIS.Desktop.Plugins.EnterKskInfomantionVer2.ADO;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;

namespace HIS.Desktop.Plugins.EnterKskInfomantionVer2.Run
{
    public partial class frmKskTestIndexSelect : DevExpress.XtraEditors.XtraForm
    {
        private const string MESSAGE_REQUIRE_ONE = "Vui lòng chọn ít nhất 1 chỉ số";
        private const string MESSAGE_TITLE = "Thông báo";
        private const string COLUMN_SERVICE_CODE = "Mã DV";
        private const string COLUMN_SERVICE_NAME = "Tên dịch vụ";

        private readonly List<V_HIS_SERVICE> services;
        private readonly ILookup<long, V_HIS_TEST_INDEX> testIndexByService;
        private readonly Dictionary<long, List<string>> settings;
        private BindingList<KskTestIndexADO> rows = new BindingList<KskTestIndexADO>();
        private bool isSyncingCheckAll;

        public long SavedServiceId { get; private set; }
        public List<string> SavedCodes { get; private set; }

        public frmKskTestIndexSelect(List<V_HIS_SERVICE> services, long selectedServiceId,
            ILookup<long, V_HIS_TEST_INDEX> testIndexByService, Dictionary<long, List<string>> settings)
        {
            InitializeComponent();
            this.services = services ?? new List<V_HIS_SERVICE>();
            this.testIndexByService = testIndexByService;
            this.settings = settings ?? new Dictionary<long, List<string>>();

            try { this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetEntryAssembly().Location); }
            catch (Exception exIcon) { LogSystem.Warn(exIcon); }

            try
            {
                this.cboService.Properties.DataSource = this.services;
                this.cboService.Properties.ValueMember = "ID";
                this.cboService.Properties.DisplayMember = "SERVICE_NAME";
                this.cboService.Properties.Columns.Add(new LookUpColumnInfo("SERVICE_CODE", COLUMN_SERVICE_CODE, 90));
                this.cboService.Properties.Columns.Add(new LookUpColumnInfo("SERVICE_NAME", COLUMN_SERVICE_NAME, 330));
                this.cboService.Properties.PopupWidth = 440;
                this.cboService.Properties.ReadOnly = this.services.Count <= 1;
                this.grdTestIndex.DataSource = this.rows;
                this.cboService.EditValue = selectedServiceId;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void cboService_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                long serviceId = this.cboService.EditValue == null ? 0 : Convert.ToInt64(this.cboService.EditValue);
                this.LoadRows(serviceId);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void LoadRows(long serviceId)
        {
            List<string> savedCodes;
            HashSet<string> checkedCodes = this.settings.TryGetValue(serviceId, out savedCodes) && savedCodes != null && savedCodes.Count > 0
                ? new HashSet<string>(savedCodes)
                : null;

            this.gvTestIndex.BeginUpdate();
            try
            {
                this.rows.Clear();
                if (this.testIndexByService != null)
                {
                    foreach (V_HIS_TEST_INDEX index in this.testIndexByService[serviceId])
                    {
                        this.rows.Add(new KskTestIndexADO()
                        {
                            IS_CHECKED = checkedCodes == null || checkedCodes.Contains(index.TEST_INDEX_CODE),
                            TEST_INDEX_CODE = index.TEST_INDEX_CODE,
                            TEST_INDEX_NAME = index.TEST_INDEX_NAME
                        });
                    }
                }
            }
            finally
            {
                this.gvTestIndex.EndUpdate();
            }
            this.SyncCheckAll();
        }

        private void SyncCheckAll()
        {
            this.isSyncingCheckAll = true;
            try
            {
                this.chkAll.Checked = this.rows.Count > 0 && this.rows.All(o => o.IS_CHECKED);
            }
            finally
            {
                this.isSyncingCheckAll = false;
            }
        }

        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.isSyncingCheckAll) return;
                this.gvTestIndex.CloseEditor();
                foreach (KskTestIndexADO row in this.rows)
                {
                    row.IS_CHECKED = this.chkAll.Checked;
                }
                this.gvTestIndex.RefreshData();
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void repoChecked_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                this.gvTestIndex.PostEditor();
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void gvTestIndex_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            try
            {
                if (e.Column == this.colChecked) this.SyncCheckAll();
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                this.gvTestIndex.CloseEditor();
                this.gvTestIndex.UpdateCurrentRow();
                List<string> codes = this.rows.Where(o => o.IS_CHECKED).Select(o => o.TEST_INDEX_CODE).ToList();
                if (codes.Count == 0)
                {
                    XtraMessageBox.Show(this, MESSAGE_REQUIRE_ONE, MESSAGE_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                this.SavedServiceId = this.cboService.EditValue == null ? 0 : Convert.ToInt64(this.cboService.EditValue);
                this.SavedCodes = codes;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
