using DevExpress.XtraGrid.Views.Grid;
using HIS.Desktop.IsAdmin;
using HIS.Desktop.Plugins.AssignBed.ADO;
using System;

namespace HIS.Desktop.Plugins.AssignBed.AssignBed
{
    /// <summary>
    /// TK-609: amount of bed services with "Nhom dv" (HIS_SERVICE.BED_AMOUNT_GROUP) is counted by 12-hour blocks
    /// </summary>
    public partial class frmAssignBed
    {
        private bool? isLoginAdmin;

        /// <summary>True when the row is a group bed service and the login is not admin (amount cannot be edited)</summary>
        private bool IsBedAmountGroupLocked(DataGridAdo row)
        {
            try
            {
                if (row == null || !BedAmountGroupWorker.IsGroupService(row.SERVICE_ID))
                {
                    return false;
                }
                if (!this.isLoginAdmin.HasValue)
                {
                    this.isLoginAdmin = CheckLoginAdmin.IsAdmin(Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginName());
                }
                return !this.isLoginAdmin.Value;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return false;
        }

        /// <summary>Set QUANTITY of a group bed service from its start/finish time</summary>
        private void RecalculateBedAmountGroup(GridView view, int rowHandle, DataGridAdo row)
        {
            try
            {
                if (view == null || row == null || rowHandle < 0)
                {
                    return;
                }
                decimal? amount = BedAmountGroupWorker.Calculate(row.SERVICE_ID, row.TIME_FROM, row.TIME_TO);
                if (amount.HasValue && row.QUANTITY != amount)
                {
                    this.isSyncingQuantityTimeTo = true;
                    try
                    {
                        view.SetRowCellValue(rowHandle, "QUANTITY", amount.Value);
                    }
                    finally
                    {
                        this.isSyncingQuantityTimeTo = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
