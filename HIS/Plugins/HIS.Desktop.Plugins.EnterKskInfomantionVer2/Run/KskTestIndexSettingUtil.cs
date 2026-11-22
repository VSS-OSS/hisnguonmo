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
using HIS.Desktop.Library.CacheClient;
using HIS.Desktop.Plugins.EnterKskInfomantionVer2.ADO;
using Inventec.Common.Logging;

namespace HIS.Desktop.Plugins.EnterKskInfomantionVer2.Run
{
    public static class KskTestIndexSettingUtil
    {
        public const string STATE_KEY = "AutoCls_TestIndex";
        public const string FLAG_PREFIX = "TEST_INDEX_FILTER=";
        public const string JSON_KEY = "TEST_INDEX";

        private const char SERVICE_SEPARATOR = '|';
        private const char SERVICE_ASSIGN = '=';
        private const char CODE_SEPARATOR = ',';
        private static readonly char[] unsafeCodeChars = new char[] { '\'', ';', ',', '=', '|' };

        private static Dictionary<long, List<string>> cached;

        public static Dictionary<long, List<string>> Load()
        {
            try
            {
                if (cached == null)
                {
                    ControlStateWorker worker = new ControlStateWorker();
                    List<ControlStateRDO> states = worker.GetData(KskDefaultSettingUtil.MODULE_LINK) ?? new List<ControlStateRDO>();
                    ControlStateRDO item = states.FirstOrDefault(o => o.KEY == STATE_KEY && o.MODULE_LINK == KskDefaultSettingUtil.MODULE_LINK);
                    cached = Parse(item != null ? item.VALUE : null);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                cached = new Dictionary<long, List<string>>();
            }
            return Clone(cached);
        }

        public static void Save(Dictionary<long, List<string>> settings)
        {
            try
            {
                Dictionary<long, List<string>> data = Clone(settings ?? new Dictionary<long, List<string>>());
                ControlStateWorker worker = new ControlStateWorker();
                List<ControlStateRDO> states = worker.GetData(KskDefaultSettingUtil.MODULE_LINK) ?? new List<ControlStateRDO>();
                ControlStateRDO item = states.FirstOrDefault(o => o.KEY == STATE_KEY && o.MODULE_LINK == KskDefaultSettingUtil.MODULE_LINK);
                string raw = Build(data, null);
                if (item != null) item.VALUE = raw;
                else states.Add(new ControlStateRDO() { KEY = STATE_KEY, VALUE = raw, MODULE_LINK = KskDefaultSettingUtil.MODULE_LINK });
                worker.SetData(states);
                cached = data;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        public static bool IsSafeCode(string code)
        {
            return !string.IsNullOrWhiteSpace(code) && code.IndexOfAny(unsafeCodeChars) < 0;
        }

        public static string Build(Dictionary<long, List<string>> settings, HashSet<long> onlyServiceIds)
        {
            List<string> parts = new List<string>();
            if (settings == null) return "";
            foreach (KeyValuePair<long, List<string>> pair in settings.OrderBy(o => o.Key))
            {
                if (onlyServiceIds != null && !onlyServiceIds.Contains(pair.Key)) continue;
                List<string> codes = (pair.Value ?? new List<string>()).Where(IsSafeCode).Select(o => o.Trim()).Distinct().ToList();
                if (codes.Count == 0) continue;
                parts.Add(pair.Key.ToString(CultureInfo.InvariantCulture) + SERVICE_ASSIGN + string.Join(CODE_SEPARATOR.ToString(), codes.ToArray()));
            }
            return string.Join(SERVICE_SEPARATOR.ToString(), parts.ToArray());
        }

        public static Dictionary<long, List<string>> Parse(string raw)
        {
            Dictionary<long, List<string>> result = new Dictionary<long, List<string>>();
            if (string.IsNullOrEmpty(raw)) return result;
            foreach (string part in raw.Split(new char[] { SERVICE_SEPARATOR }, StringSplitOptions.RemoveEmptyEntries))
            {
                int index = part.IndexOf(SERVICE_ASSIGN);
                if (index <= 0) continue;
                long serviceId;
                if (!long.TryParse(part.Substring(0, index).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out serviceId)) continue;
                List<string> codes = part.Substring(index + 1)
                    .Split(new char[] { CODE_SEPARATOR }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(o => o.Trim()).Where(IsSafeCode).Distinct().ToList();
                if (codes.Count > 0) result[serviceId] = codes;
            }
            return result;
        }

        public static string BuildFlag(string serviceIdsCsv)
        {
            try
            {
                if (!Config.HisConfigCFG.IsSelectTestIndex || string.IsNullOrEmpty(serviceIdsCsv)) return null;
                HashSet<long> serviceIds = new HashSet<long>();
                foreach (string text in serviceIdsCsv.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    long id;
                    if (long.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out id)) serviceIds.Add(id);
                }
                string raw = Build(Load(), serviceIds);
                return string.IsNullOrEmpty(raw) ? null : FLAG_PREFIX + raw;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
        }

        public static Newtonsoft.Json.Linq.JArray BuildJson(List<KskTestIndexSettingADO> settings)
        {
            Newtonsoft.Json.Linq.JArray result = new Newtonsoft.Json.Linq.JArray();
            if (settings == null) return result;
            foreach (KskTestIndexSettingADO setting in settings)
            {
                if (setting == null || setting.TEST_INDEX_CODES == null || setting.TEST_INDEX_CODES.Count == 0) continue;
                Newtonsoft.Json.Linq.JObject item = new Newtonsoft.Json.Linq.JObject();
                item["SERVICE_ID"] = setting.SERVICE_ID;
                item["SERVICE_CODE"] = setting.SERVICE_CODE ?? "";
                item["SERVICE_NAME"] = setting.SERVICE_NAME ?? "";
                item["TEST_INDEX_CODES"] = new Newtonsoft.Json.Linq.JArray(setting.TEST_INDEX_CODES.ToArray());
                result.Add(item);
            }
            return result;
        }

        public static List<KskTestIndexSettingADO> ParseJson(Newtonsoft.Json.Linq.JArray array)
        {
            List<KskTestIndexSettingADO> result = new List<KskTestIndexSettingADO>();
            if (array == null) return result;
            foreach (Newtonsoft.Json.Linq.JToken token in array)
            {
                Newtonsoft.Json.Linq.JObject item = token as Newtonsoft.Json.Linq.JObject;
                if (item == null) continue;
                Newtonsoft.Json.Linq.JArray codes = item["TEST_INDEX_CODES"] as Newtonsoft.Json.Linq.JArray;
                if (codes == null) continue;

                KskTestIndexSettingADO setting = new KskTestIndexSettingADO();
                long serviceId;
                if (item["SERVICE_ID"] != null && long.TryParse(item["SERVICE_ID"].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out serviceId))
                    setting.SERVICE_ID = serviceId;
                setting.SERVICE_CODE = item["SERVICE_CODE"] == null ? "" : item["SERVICE_CODE"].ToString().Trim();
                setting.SERVICE_NAME = item["SERVICE_NAME"] == null ? "" : item["SERVICE_NAME"].ToString();
                setting.TEST_INDEX_CODES = codes.Select(o => o == null ? "" : o.ToString().Trim()).Where(IsSafeCode).Distinct().ToList();
                if (setting.TEST_INDEX_CODES.Count == 0) continue;
                if (setting.SERVICE_ID <= 0 && string.IsNullOrEmpty(setting.SERVICE_CODE)) continue;
                result.Add(setting);
            }
            return result;
        }

        private static Dictionary<long, List<string>> Clone(Dictionary<long, List<string>> source)
        {
            Dictionary<long, List<string>> result = new Dictionary<long, List<string>>();
            foreach (KeyValuePair<long, List<string>> pair in source)
            {
                result[pair.Key] = pair.Value == null ? new List<string>() : pair.Value.ToList();
            }
            return result;
        }
    }
}
