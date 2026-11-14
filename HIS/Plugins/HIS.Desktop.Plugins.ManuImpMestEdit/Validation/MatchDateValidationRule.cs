using System;
using System.Windows.Forms;
using DevExpress.XtraEditors.DXErrorProvider;

namespace HIS.Desktop.Plugins.ManuImpMestEdit.Validation
{
    /// <summary>
    /// Import time must not be earlier than approval time.
    /// Restored from the released assembly (source file was never committed).
    /// </summary>
    internal class MatchDateValidationRule : ValidationRule
    {
        internal DevExpress.XtraEditors.DateEdit dteImpTime;
        internal DevExpress.XtraEditors.DateEdit dteApprovalTime;

        public override bool Validate(Control control, object value)
        {
            bool result = false;
            try
            {
                if (dteImpTime.EditValue != null && dteImpTime.DateTime != DateTime.MinValue
                    && dteApprovalTime.EditValue != null && dteApprovalTime.DateTime != DateTime.MinValue
                    && Convert.ToInt64(dteImpTime.DateTime.ToString("yyyyMMddHHmmss")) < Convert.ToInt64(dteApprovalTime.DateTime.ToString("yyyyMMddHHmmss")))
                {
                    return false;
                }
                result = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }
    }
}
