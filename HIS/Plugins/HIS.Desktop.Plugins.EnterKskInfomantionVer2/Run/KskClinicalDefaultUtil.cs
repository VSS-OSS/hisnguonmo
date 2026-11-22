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
using System.Text;
using System.Text.RegularExpressions;
using HIS.Desktop.Library.CacheClient;
using HIS.Desktop.Plugins.EnterKskInfomantionVer2.ADO;
using Inventec.Common.Logging;

namespace HIS.Desktop.Plugins.EnterKskInfomantionVer2.Run
{
    public static class KskClinicalDefaultUtil
    {
        public const string TAB_OVER_EIGHTEEN = "OverEighteen";
        public const string TAB_UNDER_EIGHTEEN = "UnderEighteen";
        public const string TAB_PERIOD_DRIVER = "PeriodDriver";

        public const string JSON_KEY = "CLINICAL_DEFAULTS";

        private const string KEY_PREFIX = "ClinicalDefault_";
        private const string KEY_AUTO_SUFFIX = "_Auto";
        private const char ROW_SEPARATOR = ';';
        private const char ROW_ASSIGN = '=';
        private const char PART_SEPARATOR = ':';
        private const int PART_COUNT = 4;

        private static readonly Regex safeFieldName = new Regex("^[A-Za-z_][A-Za-z0-9_]*$");

        public static KskClinicalDefaultSettingADO Load(string tabKey)
        {
            KskClinicalDefaultSettingADO result = new KskClinicalDefaultSettingADO();
            try
            {
                ControlStateWorker worker = new ControlStateWorker();
                List<ControlStateRDO> states = worker.GetData(KskDefaultSettingUtil.MODULE_LINK) ?? new List<ControlStateRDO>();
                result.ROWS = ParseRaw(GetStateValue(states, KEY_PREFIX + tabKey));
                result.AUTO_APPLY = GetStateValue(states, KEY_PREFIX + tabKey + KEY_AUTO_SUFFIX) == "1";
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
            return result;
        }

        public static void Save(string tabKey, KskClinicalDefaultSettingADO setting)
        {
            try
            {
                if (string.IsNullOrEmpty(tabKey) || setting == null) return;
                ControlStateWorker worker = new ControlStateWorker();
                List<ControlStateRDO> states = worker.GetData(KskDefaultSettingUtil.MODULE_LINK) ?? new List<ControlStateRDO>();
                SetStateValue(states, KEY_PREFIX + tabKey, BuildRawValue(setting.ROWS));
                SetStateValue(states, KEY_PREFIX + tabKey + KEY_AUTO_SUFFIX, setting.AUTO_APPLY ? "1" : "0");
                worker.SetData(states);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        internal static string BuildRawValue(List<KskClinicalDefaultRowADO> rows)
        {
            List<string> parts = new List<string>();
            if (rows == null) return "";
            foreach (KskClinicalDefaultRowADO row in rows)
            {
                if (row == null || !IsSafeFieldName(row.FIELD_NAME) || !row.HasValue) continue;
                parts.Add(row.FIELD_NAME + ROW_ASSIGN
                    + (row.IS_USED ? "1" : "0") + PART_SEPARATOR
                    + (row.RANK_ID.HasValue ? row.RANK_ID.Value.ToString(CultureInfo.InvariantCulture) : "") + PART_SEPARATOR
                    + Encode(row.RESULT) + PART_SEPARATOR
                    + Encode(row.CONCLUDE));
            }
            return string.Join(ROW_SEPARATOR.ToString(), parts.ToArray());
        }

        internal static List<KskClinicalDefaultRowADO> ParseRaw(string raw)
        {
            List<KskClinicalDefaultRowADO> result = new List<KskClinicalDefaultRowADO>();
            if (string.IsNullOrEmpty(raw)) return result;
            foreach (string pair in raw.Split(new char[] { ROW_SEPARATOR }, StringSplitOptions.RemoveEmptyEntries))
            {
                int index = pair.IndexOf(ROW_ASSIGN);
                if (index <= 0) continue;
                string fieldName = pair.Substring(0, index).Trim();
                if (!IsSafeFieldName(fieldName)) continue;
                string[] parts = pair.Substring(index + 1).Split(PART_SEPARATOR);
                if (parts.Length < PART_COUNT) continue;

                KskClinicalDefaultRowADO row = new KskClinicalDefaultRowADO();
                row.FIELD_NAME = fieldName;
                row.IS_USED = parts[0] == "1";
                long rankId;
                if (long.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out rankId)) row.RANK_ID = rankId;
                row.RESULT = Decode(parts[2]);
                row.CONCLUDE = Decode(parts[3]);
                if (row.HasValue && !result.Any(o => o.FIELD_NAME == fieldName)) result.Add(row);
            }
            return result;
        }

        public static Newtonsoft.Json.Linq.JObject BuildJson(Dictionary<string, KskClinicalDefaultSettingADO> clinical)
        {
            Newtonsoft.Json.Linq.JObject root = new Newtonsoft.Json.Linq.JObject();
            if (clinical == null) return root;
            foreach (KeyValuePair<string, KskClinicalDefaultSettingADO> pair in clinical)
            {
                if (string.IsNullOrEmpty(pair.Key) || pair.Value == null) continue;
                Newtonsoft.Json.Linq.JArray rows = new Newtonsoft.Json.Linq.JArray();
                foreach (KskClinicalDefaultRowADO row in pair.Value.ROWS ?? new List<KskClinicalDefaultRowADO>())
                {
                    if (row == null || !IsSafeFieldName(row.FIELD_NAME) || !row.HasValue) continue;
                    Newtonsoft.Json.Linq.JObject item = new Newtonsoft.Json.Linq.JObject();
                    item["IS_USED"] = row.IS_USED;
                    item["FIELD_NAME"] = row.FIELD_NAME;
                    item["FIELD_CAPTION"] = row.FIELD_CAPTION ?? "";
                    item["RESULT"] = row.RESULT ?? "";
                    item["CONCLUDE"] = row.CONCLUDE ?? "";
                    if (row.RANK_ID.HasValue) item["RANK_ID"] = row.RANK_ID.Value;
                    rows.Add(item);
                }
                Newtonsoft.Json.Linq.JObject tab = new Newtonsoft.Json.Linq.JObject();
                tab["AUTO_APPLY"] = pair.Value.AUTO_APPLY;
                tab["ROWS"] = rows;
                root[pair.Key] = tab;
            }
            return root;
        }

        public static Dictionary<string, KskClinicalDefaultSettingADO> ParseJson(Newtonsoft.Json.Linq.JObject node)
        {
            Dictionary<string, KskClinicalDefaultSettingADO> result = new Dictionary<string, KskClinicalDefaultSettingADO>();
            if (node == null) return result;
            foreach (Newtonsoft.Json.Linq.JProperty property in node.Properties())
            {
                Newtonsoft.Json.Linq.JObject tab = property.Value as Newtonsoft.Json.Linq.JObject;
                if (tab == null || string.IsNullOrWhiteSpace(property.Name)) continue;

                KskClinicalDefaultSettingADO setting = new KskClinicalDefaultSettingADO();
                bool autoApply;
                if (tab["AUTO_APPLY"] != null && bool.TryParse(tab["AUTO_APPLY"].ToString(), out autoApply)) setting.AUTO_APPLY = autoApply;

                Newtonsoft.Json.Linq.JArray rows = tab["ROWS"] as Newtonsoft.Json.Linq.JArray;
                if (rows != null)
                {
                    foreach (Newtonsoft.Json.Linq.JToken token in rows)
                    {
                        Newtonsoft.Json.Linq.JObject item = token as Newtonsoft.Json.Linq.JObject;
                        if (item == null || item["FIELD_NAME"] == null) continue;
                        string fieldName = item["FIELD_NAME"].ToString().Trim();
                        if (!IsSafeFieldName(fieldName)) continue;

                        KskClinicalDefaultRowADO row = new KskClinicalDefaultRowADO();
                        row.FIELD_NAME = fieldName;
                        row.IS_USED = true;
                        bool isUsed;
                        if (item["IS_USED"] != null && bool.TryParse(item["IS_USED"].ToString(), out isUsed)) row.IS_USED = isUsed;
                        row.RESULT = item["RESULT"] == null ? null : item["RESULT"].ToString();
                        row.CONCLUDE = item["CONCLUDE"] == null ? null : item["CONCLUDE"].ToString();
                        long rankId;
                        if (item["RANK_ID"] != null && long.TryParse(item["RANK_ID"].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out rankId)) row.RANK_ID = rankId;
                        if (row.HasValue) setting.ROWS.Add(row);
                    }
                }
                result[property.Name.Trim()] = setting;
            }
            return result;
        }

        private static bool IsSafeFieldName(string name)
        {
            return !string.IsNullOrEmpty(name) && safeFieldName.IsMatch(name);
        }

        private static string Encode(string text)
        {
            return string.IsNullOrEmpty(text) ? "" : Convert.ToBase64String(Encoding.UTF8.GetBytes(text));
        }

        private static string Decode(string text)
        {
            try
            {
                return string.IsNullOrEmpty(text) ? null : Encoding.UTF8.GetString(Convert.FromBase64String(text));
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
        }

        private static string GetStateValue(List<ControlStateRDO> states, string key)
        {
            ControlStateRDO item = states.FirstOrDefault(o => o.KEY == key && o.MODULE_LINK == KskDefaultSettingUtil.MODULE_LINK);
            return item != null ? item.VALUE : null;
        }

        private static void SetStateValue(List<ControlStateRDO> states, string key, string value)
        {
            ControlStateRDO item = states.FirstOrDefault(o => o.KEY == key && o.MODULE_LINK == KskDefaultSettingUtil.MODULE_LINK);
            if (item != null) item.VALUE = value;
            else states.Add(new ControlStateRDO() { KEY = key, VALUE = value, MODULE_LINK = KskDefaultSettingUtil.MODULE_LINK });
        }
    }
}
