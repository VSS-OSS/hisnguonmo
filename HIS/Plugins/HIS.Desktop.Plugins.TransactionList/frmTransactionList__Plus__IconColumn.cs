using DevExpress.XtraGrid.Columns;
using HIS.Desktop.Plugins.TransactionList.ADO;
using HIS.Desktop.Plugins.TransactionList.Config;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HIS.Desktop.Plugins.TransactionList
{
    public partial class frmTransactionList : HIS.Desktop.Utility.FormBase
    {
        /// <summary>HIS_TRANSACTION.IS_CANCEL value of a cancelled transaction (IMSys.DbConfig has no constant for it)</summary>
        private const short TRANSACTION_IS_CANCEL__TRUE = 1;

        /// <summary>
        /// Show the QR, change pay form and restore button columns only when the current page
        /// has at least one row that gets the button of that column; otherwise hide them so no blank column is left.
        /// Button conditions are the same as in gridViewTransaction_CustomRowCellEdit.
        /// </summary>
        private void ApplyIconColumnVisible(List<HisTransactionADO> data)
        {
            try
            {
                bool hasUnpaidQr = false;
                bool hasUnpaidQrBill = false;
                bool hasCancel = false;
                if (data != null && data.Any())
                {
                    hasUnpaidQr = data.Any(o => IsUnpaidQr(o) && String.IsNullOrEmpty(o.BANK_TRANSACTION_CODE));
                    hasUnpaidQrBill = data.Any(o => IsUnpaidQr(o)
                        && (o.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT || o.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU));
                    hasCancel = data.Any(o => o.IS_CANCEL == TRANSACTION_IS_CANCEL__TRUE);
                }

                // Leading fixed columns in designer order; VisibleIndex is reassigned so a shown column goes back to its place
                var leadingColumns = new List<KeyValuePair<GridColumn, bool>>
                {
                    new KeyValuePair<GridColumn, bool>(gridColumn_Transaction_Stt, true),
                    new KeyValuePair<GridColumn, bool>(gridColumn7, true),
                    new KeyValuePair<GridColumn, bool>(gridColumn_Transaction_BillDetail, true),
                    new KeyValuePair<GridColumn, bool>(grdColDelete, true),
                    new KeyValuePair<GridColumn, bool>(gridColumn_Transaction_CancelTransaction, true),
                    new KeyValuePair<GridColumn, bool>(gridColumn_UnrejectCancellation, HisConfigCFG.AllowWhenRequest == "1"),
                    new KeyValuePair<GridColumn, bool>(gridColumn18, hasUnpaidQr),
                    new KeyValuePair<GridColumn, bool>(gridColumn_Restore, hasCancel),
                    new KeyValuePair<GridColumn, bool>(gridColumnHDDT, true),
                    new KeyValuePair<GridColumn, bool>(gridColumn_Transaction_ChangeLock, true),
                    new KeyValuePair<GridColumn, bool>(gridColumn17, hasUnpaidQrBill),
                };

                gridViewTransaction.BeginUpdate();
                try
                {
                    int index = 0;
                    foreach (var item in leadingColumns)
                    {
                        item.Key.VisibleIndex = item.Value ? index++ : -1;
                    }
                }
                finally
                {
                    gridViewTransaction.EndUpdate();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private bool IsUnpaidQr(HisTransactionADO data)
        {
            return data.PAY_FORM_ID == IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__QR
                && data.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__FALSE;
        }
    }
}
