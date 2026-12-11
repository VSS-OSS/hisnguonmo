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
using System.Text.RegularExpressions;

namespace HIS.UC.UCPatientRaw.Base
{
    /// <summary>
    /// TN-356: detect patient name / address read from a CCCD QR code that was broken by a wrong input method.
    /// The CCCD scanner types the data in by emulating key presses. When Unikey/EVKey on the machine uses the
    /// wrong typing mode, the tone keys stay in the text as digits, e.g. "LAM VAN LOC" -> "LAM VAN LO69 C",
    /// "LE VAN TUAN" -> "LE VAN TUA68 N", "HUU NGHIA" -> "HU7 U NGHI7 A". CCCD number and date of birth stay correct.
    /// </summary>
    class CccdTypingErrorUtil
    {
        /// <summary>
        /// Letter + vowel + tone-key digits (1-9) + space + letter, checked on the text without diacritics.
        /// The letter before the vowel keeps real address parts out ("Block A3 Chung cu", "Lo B2", "KP3").
        /// </summary>
        static readonly Regex AddressTypingErrorRegex = new Regex(@"[A-Z][AEIOUY][1-9]{1,3}\s[A-Z]", RegexOptions.Compiled);

        /// <summary>
        /// Name from CCCD never has a digit, so any digit means the name was broken by the input method.
        /// </summary>
        internal static bool IsNameTypingError(string patientName)
        {
            try
            {
                if (String.IsNullOrEmpty(patientName)) return false;
                foreach (char c in patientName)
                {
                    if (Char.IsDigit(c)) return true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return false;
        }

        /// <summary>
        /// Address can have house numbers, so only the tone-key pattern inside a word counts ("TUA68 N", "HU7 U").
        /// Broken words without digits (e.g. "TON DA N" for "Ton Dan") cannot be detected.
        /// </summary>
        internal static bool IsAddressTypingError(string address)
        {
            try
            {
                if (String.IsNullOrEmpty(address)) return false;
                return AddressTypingErrorRegex.IsMatch(RemoveDiacritics(address).ToUpper());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return false;
        }

        /// <summary>
        /// Remove Vietnamese diacritics (combining marks after FormD) and turn D-stroke into D.
        /// </summary>
        static string RemoveDiacritics(string text)
        {
            string decomposed = text.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder(decomposed.Length);
            foreach (char c in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                    continue;
                if (c == '\u0110') sb.Append('D');
                else if (c == '\u0111') sb.Append('d');
                else sb.Append(c);
            }
            return sb.ToString();
        }
    }
}
