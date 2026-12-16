using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.HisConfig;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace HIS.Desktop.Plugins.BedHistory
{
    /// <summary>
    /// TK-609: amount of bed services having HIS_SERVICE.BED_AMOUNT_GROUP,
    /// counted by 12-hour blocks: blocks = ceil(minutes / 720), minimum 1; amount = blocks x ratio of the group.
    /// Same formula as MOS HisBedLogUtil.CalculateBedAmountByGroup.
    /// </summary>
    internal class BedAmountGroupWorker
    {
        private const string CONFIG_KEY__BED_GROUP_AMOUNT_PER_12H = "MOS.HIS_SERE_SERV.BED_GROUP_AMOUNT_PER_12H";
        private const long MINUTES_PER_BLOCK = 720;
        private static readonly decimal[] DEFAULT_RATIOS = new decimal[] { 1m, 0.5m, 0.5m };

        /// <summary>Group (1..3) of the service, null when the service is not counted by group</summary>
        internal static long? GetGroup(long serviceId)
        {
            try
            {
                // read from cache on each call so catalog changes are picked up without restarting
                V_HIS_SERVICE service = BackendDataWorker.Get<V_HIS_SERVICE>().FirstOrDefault(o => o.ID == serviceId);
                if (service != null && service.BED_AMOUNT_GROUP.HasValue
                    && service.BED_AMOUNT_GROUP.Value >= 1 && service.BED_AMOUNT_GROUP.Value <= DEFAULT_RATIOS.Length)
                {
                    return service.BED_AMOUNT_GROUP.Value;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return null;
        }

        internal static bool IsGroupService(long serviceId)
        {
            return GetGroup(serviceId).HasValue;
        }

        /// <summary>Amount by group for the given start/finish time; null when the service has no group or times are missing</summary>
        internal static decimal? Calculate(long serviceId, DateTime? timeFrom, DateTime? timeTo)
        {
            try
            {
                long? group = GetGroup(serviceId);
                if (!group.HasValue || !timeFrom.HasValue || !timeTo.HasValue)
                {
                    return null;
                }
                long minutes = (long)Math.Floor((timeTo.Value - timeFrom.Value).TotalMinutes);
                long blocks = minutes <= 0 ? 1 : (minutes + MINUTES_PER_BLOCK - 1) / MINUTES_PER_BLOCK;
                return blocks * GetRatios()[group.Value - 1];
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return null;
        }

        private static decimal[] GetRatios()
        {
            decimal[] result = (decimal[])DEFAULT_RATIOS.Clone();
            try
            {
                string value = HisConfigs.Get<string>(CONFIG_KEY__BED_GROUP_AMOUNT_PER_12H);
                if (!String.IsNullOrWhiteSpace(value))
                {
                    string[] items = value.Split(';');
                    for (int i = 0; i < result.Length && i < items.Length; i++)
                    {
                        decimal ratio;
                        if (decimal.TryParse(items[i].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out ratio) && ratio > 0)
                        {
                            result[i] = ratio;
                        }
                    }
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
