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
using DevExpress.XtraEditors.DXErrorProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.HisMachine.Validation
{
    class ValidateMaxLength : ValidationRule
    {
        internal DevExpress.XtraEditors.BaseControl textEdit;
        internal int maxLength;
        /// <summary>
        /// true: dem so ky tu (cot DB khai bao CHAR); false: dem byte UTF-8 nhu cu (cot DB khai bao BYTE)
        /// </summary>
        internal bool isCountByChar;
        public override bool Validate(Control control, object value)
        {
            bool valid = false;
            try
            {
                if (textEdit == null) return valid;
                string text = textEdit.Text.Trim();
                int? length = isCountByChar ? text.Length : Inventec.Common.String.CountVi.Count(text);
                if (!String.IsNullOrEmpty(text) && length > maxLength)
                {
                    this.ErrorText = "Vượt quá ký tự cho phép. " + maxLength + " ký tự";
                    this.ErrorType = ErrorType.Warning;
                    return valid;
                }
                valid = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return valid;
        }
    }
}
