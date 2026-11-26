using HIS.Desktop.ApiConsumer;
using HIS.Desktop.Controls.Session;
using HIS.Desktop.LibraryMessage;
using HIS.Desktop.Plugins.HisCacheMonitor.HisCacheMonitor;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.HisCacheMonitor
{
    /// <summary>
    /// "Refresh all" button: mark every listed data type in HIS_CACHE_MONITOR
    /// so that all workstations reload their local cache (task 57984).
    /// </summary>
    public partial class frmHisCacheMonitor
    {
        private void btnRefreshAll_Click(object sender, EventArgs e)
        {
            try
            {
                List<CacheMonitorADO> rows = this.cacheMonitorSources != null
                    ? this.cacheMonitorSources.Where(o => o != null && !String.IsNullOrEmpty(o.DATA_NAME)).ToList()
                    : new List<CacheMonitorADO>();
                if (!rows.Any())
                    return;

                if (DevExpress.XtraEditors.XtraMessageBox.Show(
                    String.Format(Resources.ResourceMessage.BanCoMuonLamMoiTatCaKhong, rows.Count),
                    MessageUtil.GetMessage(LibraryMessage.Message.Enum.TieuDeCuaSoThongBaoLaThongBao),
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                btnRefreshAll.Enabled = false;
                try
                {
                    this.RefreshAllProcess(rows);
                }
                finally
                {
                    btnRefreshAll.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void RefreshAllProcess(List<CacheMonitorADO> rows)
        {
            CommonParam param = new CommonParam();
            int successCount = 0;
            try
            {
                WaitingManager.Show();
                foreach (var row in rows)
                {
                    if (this.MarkReload(row, param))
                        successCount++;
                }
                WaitingManager.Hide();

                Inventec.Common.Logging.LogSystem.Info("HisCacheMonitor RefreshAll: " + successCount + "/" + rows.Count
                    + Inventec.Common.Logging.LogUtil.TraceData("DATA_NAME", rows.Select(o => o.DATA_NAME).ToList()));

                param.Messages.Insert(0, String.Format(Resources.ResourceMessage.KetQuaLamMoiTatCa, successCount, rows.Count));
                MessageManager.Show(this, param, successCount == rows.Count);
                SessionManager.ProcessTokenLost(param);

                this.FillDataToGridControl();
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Create or update the HIS_CACHE_MONITOR record of one data type.
        /// Does not show any message; the caller decides how to report.
        /// </summary>
        private bool MarkReload(CacheMonitorADO data, CommonParam param)
        {
            bool success = false;
            try
            {
                HIS_CACHE_MONITOR dto = new HIS_CACHE_MONITOR();
                HIS_CACHE_MONITOR rs = null;
                if (data.ID > 0)
                {
                    this.LoadCurrent(data.ID, ref dto);
                    if (dto == null)
                        return false;
                    dto.IS_RELOAD = (short)(0);
                    rs = new Inventec.Common.Adapter.BackendAdapter(param).Post<HIS_CACHE_MONITOR>(HisRequestUriStore.MOSHIS_CACHE_MONITOR_UPDATE, ApiConsumers.MosConsumer, dto, param);
                }
                else
                {
                    dto.IS_RELOAD = (short)(0);
                    dto.DATA_NAME = data.DATA_NAME;
                    rs = new Inventec.Common.Adapter.BackendAdapter(param).Post<HIS_CACHE_MONITOR>(HisRequestUriStore.MOSHIS_CACHE_MONITOR_CREATE, ApiConsumers.MosConsumer, dto, param);
                }
                success = (rs != null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("MarkReload that bai. DATA_NAME=" + (data != null ? data.DATA_NAME : ""), ex);
            }
            return success;
        }
    }
}
