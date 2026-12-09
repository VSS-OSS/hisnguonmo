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
using System.Globalization;
using System.Text;

namespace HIS.UC.UCPatientRaw.Base
{
    /// <summary>
    /// TK-272: normalize patient name. Must stay identical to MOS.MANAGER.HisPatient.HisPatientUtil.NormalizeName (backend).
    /// </summary>
    class PatientNameUtil
    {
        /// <summary>
        /// Normalize a patient name before saving:
        /// 1. compose combining marks into precomposed letters (NFC),
        /// 2. turn special spaces, tabs and line breaks into a plain space,
        /// 3. remove hidden and control characters, and combining marks left after step 1,
        /// 4. collapse repeated spaces and trim.
        /// Letters, digits and visible punctuation are kept. Does not change case.
        /// </summary>
        internal static string NormalizeName(string name)
        {
            try
            {
                if (String.IsNullOrEmpty(name)) return name;
                string composed = name.Normalize(NormalizationForm.FormC);
                StringBuilder sb = new StringBuilder(composed.Length);
                bool lastIsSpace = true;
                foreach (char c in composed)
                {
                    UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(c);
                    bool isSpace = c == ' ' || c == '\t' || c == '\r' || c == '\n'
                        || category == UnicodeCategory.SpaceSeparator
                        || category == UnicodeCategory.LineSeparator
                        || category == UnicodeCategory.ParagraphSeparator;
                    if (isSpace)
                    {
                        if (!lastIsSpace) sb.Append(' ');
                        lastIsSpace = true;
                        continue;
                    }
                    if (Char.IsControl(c)
                        || category == UnicodeCategory.Format
                        || category == UnicodeCategory.NonSpacingMark
                        || category == UnicodeCategory.EnclosingMark)
                    {
                        continue;
                    }
                    sb.Append(c);
                    lastIsSpace = false;
                }
                return sb.ToString().Trim();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return name;
        }
    }
}