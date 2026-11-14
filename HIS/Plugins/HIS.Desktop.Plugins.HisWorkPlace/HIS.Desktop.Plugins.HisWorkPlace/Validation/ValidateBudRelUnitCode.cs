using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DevExpress.XtraEditors.DXErrorProvider;

namespace HIS.Desktop.Plugins.HisWorkPlace.Validtion
{
    /// <summary>
    /// Validates BUD_REL_UNIT_CODE: optional, digits only, max 7 characters.
    /// Restored from the released assembly (source file was never committed).
    /// </summary>
    public class ValidateBudRelUnitCode : ValidationRule
    {
        private const int MaxLength = 7;

        internal DevExpress.XtraEditors.BaseEdit textEdit;

        public override bool Validate(Control control, object value)
        {
            bool result = false;
            try
            {
                if (textEdit == null)
                    return result;

                if (string.IsNullOrWhiteSpace(textEdit.Text))
                    return true;

                string text = textEdit.Text.Trim();
                if (text.Length > MaxLength)
                {
                    this.ErrorText = "Vượt quá độ dài tối đa (" + MaxLength + ")";
                    this.ErrorType = ErrorType.Warning;
                    return result;
                }

                if (!Regex.IsMatch(text, "^\\d+$"))
                {
                    this.ErrorText = "Chỉ được nhập số";
                    this.ErrorType = ErrorType.Warning;
                    return result;
                }

                result = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
    }
}
