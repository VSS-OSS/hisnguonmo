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
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Plugins.EnterKskInfomantionVer2.ADO;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;

namespace HIS.Desktop.Plugins.EnterKskInfomantionVer2.Run
{
    public partial class frmAutoClsSetting
    {
        private const int TEST_INDEX_MIN_COUNT = 2;
        private const int TEST_INDEX_BUTTON_WIDTH = 110;
        private const string TEST_INDEX_BUTTON_CAPTION = "Chọn chỉ số";
        private const string TEST_INDEX_BUTTON_TOOLTIP = "Chọn chỉ số xét nghiệm hiển thị cho dịch vụ đang thiết lập (lưu theo máy)";
        private const string TEST_INDEX_MESSAGE_NO_SERVICE = "Chưa có dịch vụ nào từ 2 chỉ số trở lên trong thiết lập.";
        private const string TEST_INDEX_MESSAGE_TITLE = "Thông báo";
        private const string TEST_INDEX_REPORT_CAPTION = "Chỉ số xét nghiệm hiển thị";
        private const string TEST_INDEX_LOG_ALL = "tất cả";

        private Dictionary<long, List<string>> testIndexSettings = new Dictionary<long, List<string>>();
        private ILookup<long, V_HIS_TEST_INDEX> testIndexByService;
        private HashSet<long> serviceIdsBeforePopup;
        private bool isTestIndexEnabled;
        private SimpleButton btnSelectTestIndex;

        private void InitTestIndexSetting()
        {
            try
            {
                this.testIndexSettings = KskTestIndexSettingUtil.Load();
                this.isTestIndexEnabled = Config.HisConfigCFG.IsSelectTestIndex && this.comboDefs != null;
                if (!this.isTestIndexEnabled) return;

                List<V_HIS_TEST_INDEX> indexes = BackendDataWorker.Get<V_HIS_TEST_INDEX>()
                    .Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE && !string.IsNullOrWhiteSpace(o.TEST_INDEX_CODE))
                    .ToList();
                int unsafeCount = indexes.Count(o => !KskTestIndexSettingUtil.IsSafeCode(o.TEST_INDEX_CODE));
                if (unsafeCount > 0)
                {
                    LogSystem.Warn("EnterKskInfomantionVer2: " + unsafeCount + " test index code(s) contain reserved characters and cannot be selected");
                }
                this.testIndexByService = indexes
                    .Where(o => KskTestIndexSettingUtil.IsSafeCode(o.TEST_INDEX_CODE))
                    .OrderByDescending(o => o.NUM_ORDER)
                    .ThenBy(o => o.TEST_INDEX_NAME)
                    .ToLookup(o => o.TEST_SERVICE_TYPE_ID);

                foreach (AutoClsComboDef def in this.comboDefs)
                {
                    def.Cbo.Popup += ComboTestIndex_Popup;
                    def.Cbo.Closed += ComboTestIndex_Closed;
                }
                this.AddSelectTestIndexButton();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void AddSelectTestIndexButton()
        {
            this.btnSelectTestIndex = new SimpleButton();
            this.btnSelectTestIndex.Name = "btnSelectTestIndex";
            this.btnSelectTestIndex.Text = TEST_INDEX_BUTTON_CAPTION;
            this.btnSelectTestIndex.ToolTip = TEST_INDEX_BUTTON_TOOLTIP;
            this.btnSelectTestIndex.Click += btnSelectTestIndex_Click;

            this.layoutControl1.BeginUpdate();
            try
            {
                LayoutControlItem item = new LayoutControlItem();
                item.Name = "lciSelectTestIndex";
                item.Control = this.btnSelectTestIndex;
                item.Text = " ";
                item.TextAlignMode = TextAlignModeItem.CustomSize;
                item.TextSize = this.lciPeriodic.TextSize;
                item.TextToControlDistance = this.lciPeriodic.TextToControlDistance;
                System.Drawing.Size itemSize = new System.Drawing.Size(item.TextSize.Width + item.TextToControlDistance + TEST_INDEX_BUTTON_WIDTH + 4, 26);
                item.SizeConstraintsType = SizeConstraintsType.Custom;
                item.MinSize = itemSize;
                item.MaxSize = itemSize;
                this.layoutControlGroup1.AddItem(item, this.emptySpaceItem1, DevExpress.XtraLayout.Utils.InsertType.Top);
                EmptySpaceItem filler = new EmptySpaceItem();
                filler.Name = "esiSelectTestIndex";
                this.layoutControlGroup1.AddItem(filler, item, DevExpress.XtraLayout.Utils.InsertType.Right);
            }
            finally
            {
                this.layoutControl1.EndUpdate();
            }
        }

        private HashSet<long> GetSelectedServiceIds()
        {
            HashSet<long> ids = new HashSet<long>();
            foreach (List<V_HIS_SERVICE> list in this.selecteds.Values)
            {
                if (list == null) continue;
                foreach (V_HIS_SERVICE service in list)
                {
                    if (service != null) ids.Add(service.ID);
                }
            }
            return ids;
        }

        private bool HasMultipleTestIndexes(long serviceId)
        {
            return this.testIndexByService != null && this.testIndexByService[serviceId].Count() >= TEST_INDEX_MIN_COUNT;
        }

        private void ComboTestIndex_Popup(object sender, EventArgs e)
        {
            try
            {
                this.serviceIdsBeforePopup = this.GetSelectedServiceIds();
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void ComboTestIndex_Closed(object sender, ClosedEventArgs e)
        {
            try
            {
                GridLookUpEdit cbo = sender as GridLookUpEdit;
                HashSet<long> before = this.serviceIdsBeforePopup;
                this.serviceIdsBeforePopup = null;
                if (cbo == null || before == null || !this.selecteds.ContainsKey(cbo) || this.selecteds[cbo] == null) return;

                List<V_HIS_SERVICE> added = this.selecteds[cbo]
                    .Where(o => o != null && !before.Contains(o.ID) && this.HasMultipleTestIndexes(o.ID))
                    .ToList();
                if (added.Count == 0) return;
                this.BeginInvoke(new Action(() => this.AskTestIndexes(added)));
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void AskTestIndexes(List<V_HIS_SERVICE> services)
        {
            try
            {
                foreach (V_HIS_SERVICE service in services)
                {
                    this.ShowTestIndexSelect(new List<V_HIS_SERVICE>() { service });
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void btnSelectTestIndex_Click(object sender, EventArgs e)
        {
            try
            {
                Dictionary<long, V_HIS_SERVICE> services = new Dictionary<long, V_HIS_SERVICE>();
                foreach (List<V_HIS_SERVICE> list in this.selecteds.Values)
                {
                    if (list == null) continue;
                    foreach (V_HIS_SERVICE service in list)
                    {
                        if (service != null && !services.ContainsKey(service.ID) && this.HasMultipleTestIndexes(service.ID))
                            services.Add(service.ID, service);
                    }
                }
                if (services.Count == 0)
                {
                    XtraMessageBox.Show(this, TEST_INDEX_MESSAGE_NO_SERVICE, TEST_INDEX_MESSAGE_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                this.ShowTestIndexSelect(services.Values.OrderBy(o => o.SERVICE_NAME).ToList());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void ShowTestIndexSelect(List<V_HIS_SERVICE> services)
        {
            using (frmKskTestIndexSelect frm = new frmKskTestIndexSelect(services, services[0].ID, this.testIndexByService, this.testIndexSettings))
            {
                if (frm.ShowDialog(this) != DialogResult.OK) return;
                V_HIS_SERVICE service = services.FirstOrDefault(o => o.ID == frm.SavedServiceId);
                if (service == null) return;
                this.ApplyTestIndexSelection(service, frm.SavedCodes);
            }
        }

        private void ApplyTestIndexSelection(V_HIS_SERVICE service, List<string> codes)
        {
            bool isAll = codes.Count >= this.testIndexByService[service.ID].Count();
            Dictionary<long, List<string>> stored = KskTestIndexSettingUtil.Load();
            Dictionary<long, List<string>> before = KskTestIndexSettingUtil.Load();
            if (isAll)
            {
                stored.Remove(service.ID);
                this.testIndexSettings.Remove(service.ID);
            }
            else
            {
                stored[service.ID] = codes.ToList();
                this.testIndexSettings[service.ID] = codes.ToList();
            }
            if (KskTestIndexSettingUtil.Build(before, null) == KskTestIndexSettingUtil.Build(stored, null)) return;
            KskTestIndexSettingUtil.Save(stored);
            this.LogTestIndexChanges(before, stored);
        }

        private void SaveTestIndexSettings()
        {
            try
            {
                Dictionary<long, List<string>> before = KskTestIndexSettingUtil.Load();
                Dictionary<long, List<string>> target = new Dictionary<long, List<string>>();
                HashSet<long> selectedIds = this.isTestIndexEnabled ? this.GetSelectedServiceIds() : null;
                foreach (KeyValuePair<long, List<string>> pair in this.testIndexSettings)
                {
                    if (selectedIds != null && !selectedIds.Contains(pair.Key)) continue;
                    target[pair.Key] = pair.Value;
                }
                this.testIndexSettings = target;
                if (KskTestIndexSettingUtil.Build(before, null) == KskTestIndexSettingUtil.Build(target, null)) return;
                KskTestIndexSettingUtil.Save(target);
                this.LogTestIndexChanges(before, target);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void LogTestIndexChanges(Dictionary<long, List<string>> before, Dictionary<long, List<string>> after)
        {
            try
            {
                List<long> changedIds = before.Keys.Union(after.Keys)
                    .Where(id => FormatTestIndexCodes(before, id) != FormatTestIndexCodes(after, id))
                    .OrderBy(id => id)
                    .ToList();
                if (changedIds.Count == 0) return;

                HashSet<long> changedSet = new HashSet<long>(changedIds);
                Dictionary<long, V_HIS_SERVICE> services = BackendDataWorker.Get<V_HIS_SERVICE>()
                    .Where(o => changedSet.Contains(o.ID))
                    .ToDictionary(o => o.ID);

                StringBuilder message = new StringBuilder();
                message.Append("Thiết lập chỉ số xét nghiệm hiển thị (nhập thông tin KSK). Máy: ").Append(Environment.MachineName).Append(".");
                foreach (long id in changedIds)
                {
                    V_HIS_SERVICE service;
                    services.TryGetValue(id, out service);
                    message.Append(" Dịch vụ ")
                        .Append(service == null ? id.ToString() : service.SERVICE_CODE + " - " + service.SERVICE_NAME)
                        .Append(": ").Append(FormatTestIndexCodes(before, id))
                        .Append(" => ").Append(FormatTestIndexCodes(after, id)).Append(".");
                }
                KskEventLogUtil.Create(message.ToString());
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private static string FormatTestIndexCodes(Dictionary<long, List<string>> settings, long serviceId)
        {
            List<string> codes;
            if (!settings.TryGetValue(serviceId, out codes) || codes == null || codes.Count == 0) return TEST_INDEX_LOG_ALL;
            return string.Join(",", codes.ToArray());
        }

        private List<KskTestIndexSettingADO> BuildTestIndexFileSettings()
        {
            List<KskTestIndexSettingADO> result = new List<KskTestIndexSettingADO>();
            try
            {
                if (this.testIndexSettings.Count == 0) return result;
                HashSet<long> ids = new HashSet<long>(this.testIndexSettings.Keys);
                Dictionary<long, V_HIS_SERVICE> services = BackendDataWorker.Get<V_HIS_SERVICE>()
                    .Where(o => ids.Contains(o.ID))
                    .ToDictionary(o => o.ID);
                foreach (KeyValuePair<long, List<string>> pair in this.testIndexSettings.OrderBy(o => o.Key))
                {
                    V_HIS_SERVICE service;
                    if (!services.TryGetValue(pair.Key, out service) || pair.Value == null || pair.Value.Count == 0) continue;
                    result.Add(new KskTestIndexSettingADO()
                    {
                        SERVICE_ID = service.ID,
                        SERVICE_CODE = service.SERVICE_CODE,
                        SERVICE_NAME = service.SERVICE_NAME,
                        TEST_INDEX_CODES = pair.Value.ToList()
                    });
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        private void ImportTestIndexSettings(KskSettingFileADO data, StringBuilder report)
        {
            try
            {
                if (data.TEST_INDEX == null || data.TEST_INDEX.Count == 0)
                {
                    report.Append(TEST_INDEX_REPORT_CAPTION).Append(": file không có phần này → giữ nguyên\r\n");
                    return;
                }

                List<V_HIS_SERVICE> testServices = BackendDataWorker.Get<V_HIS_SERVICE>()
                    .Where(o => o.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__XN)
                    .ToList();
                Dictionary<string, V_HIS_SERVICE> byCode = new Dictionary<string, V_HIS_SERVICE>();
                Dictionary<long, V_HIS_SERVICE> byId = new Dictionary<long, V_HIS_SERVICE>();
                foreach (V_HIS_SERVICE service in testServices)
                {
                    byId[service.ID] = service;
                    if (!string.IsNullOrEmpty(service.SERVICE_CODE)) byCode[service.SERVICE_CODE] = service;
                }

                int accepted = 0;
                int dropped = 0;
                foreach (KskTestIndexSettingADO item in data.TEST_INDEX)
                {
                    V_HIS_SERVICE service = null;
                    if (item != null && !string.IsNullOrEmpty(item.SERVICE_CODE)) byCode.TryGetValue(item.SERVICE_CODE, out service);
                    else if (item != null) byId.TryGetValue(item.SERVICE_ID, out service);
                    List<string> codes = (item == null || item.TEST_INDEX_CODES == null)
                        ? new List<string>()
                        : item.TEST_INDEX_CODES.Where(KskTestIndexSettingUtil.IsSafeCode).Select(o => o.Trim()).Distinct().ToList();
                    if (service == null || codes.Count == 0)
                    {
                        dropped++;
                        continue;
                    }
                    this.testIndexSettings[service.ID] = codes;
                    accepted++;
                }

                report.Append(TEST_INDEX_REPORT_CAPTION).Append(": nhận ").Append(accepted).Append(" dịch vụ");
                if (dropped > 0) report.Append(", bỏ ").Append(dropped).Append(" dịch vụ không có trong danh mục máy này");
                report.Append("\r\n");
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
