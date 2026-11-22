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
using System.Globalization;
using System.Linq;

namespace HIS.Desktop.Plugins.ContentSubclinical.Base
{
    internal class TestIndexFilter
    {
        internal const string ARG__TEST_INDEX_FILTER_PREFIX = "TEST_INDEX_FILTER=";

        private const char SERVICE_SEPARATOR = '|';
        private const char SERVICE_ASSIGN = '=';
        private const char CODE_SEPARATOR = ',';
        private static readonly char[] reservedCodeChars = new char[] { '\'', ';', ',', '=', '|' };

        private readonly Dictionary<long, HashSet<string>> allowedCodesByService = new Dictionary<long, HashSet<string>>();

        internal static TestIndexFilter Parse(List<string> flags)
        {
            if (flags == null) return null;
            string flag = flags.FirstOrDefault(o => o != null && o.StartsWith(ARG__TEST_INDEX_FILTER_PREFIX, StringComparison.Ordinal));
            if (flag == null) return null;

            TestIndexFilter result = new TestIndexFilter();
            string raw = flag.Substring(ARG__TEST_INDEX_FILTER_PREFIX.Length);
            foreach (string part in raw.Split(new char[] { SERVICE_SEPARATOR }, StringSplitOptions.RemoveEmptyEntries))
            {
                int index = part.IndexOf(SERVICE_ASSIGN);
                long serviceId;
                if (index <= 0 || !long.TryParse(part.Substring(0, index).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out serviceId)) continue;
                HashSet<string> codes = new HashSet<string>(part.Substring(index + 1)
                    .Split(new char[] { CODE_SEPARATOR }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(o => o.Trim())
                    .Where(o => o.Length > 0));
                if (codes.Count > 0) result.allowedCodesByService[serviceId] = codes;
            }
            return result.allowedCodesByService.Count > 0 ? result : null;
        }

        internal bool IsAllowed(long serviceId, string testIndexCode)
        {
            if (string.IsNullOrWhiteSpace(testIndexCode)) return true;
            HashSet<string> allowedCodes;
            if (!this.allowedCodesByService.TryGetValue(serviceId, out allowedCodes)) return true;
            if (testIndexCode.IndexOfAny(reservedCodeChars) >= 0) return true;
            return allowedCodes.Contains(testIndexCode.Trim());
        }
    }
}
