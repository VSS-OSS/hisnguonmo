using System;

namespace HIS.Desktop.Plugins.TransactionList.Base
{
    /// <summary>
    /// Extracts the e-invoice number from HIS_TRANSACTION.EINVOICE_NUM_ORDER.
    /// Mobifone stores symbol + number without separator (e.g. 2C26MAB245357 -> 245357).
    /// </summary>
    internal class EInvoiceNumberUtil
    {
        /// <summary>
        /// Returns the trailing digits of the stored value; the whole value when it has no trailing digit; empty when null.
        /// </summary>
        internal static string GetEInvoiceNumber(string einvoiceNumOrder)
        {
            string result = "";
            try
            {
                if (!String.IsNullOrWhiteSpace(einvoiceNumOrder))
                {
                    string value = einvoiceNumOrder.Trim();
                    int start = value.Length;
                    while (start > 0 && Char.IsDigit(value[start - 1]))
                    {
                        start--;
                    }
                    result = start < value.Length ? value.Substring(start) : value;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }
    }
}
