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
using HIS.Desktop.LocalStorage.BackendData;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Dictionaries of the cached lists (services, rooms, departments...) used to join the rows and the right panels.
    /// Built once for the screen on the UI thread (BackendDataWorker is read on the UI thread only), then only read,
    /// also by the loads that run in the background.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private class ScreenLookups
        {
            internal Dictionary<long, V_HIS_SERVICE> Services = new Dictionary<long, V_HIS_SERVICE>();
            internal Dictionary<long, V_HIS_ROOM> Rooms = new Dictionary<long, V_HIS_ROOM>();
            internal Dictionary<long, HIS_DEPARTMENT> Departments = new Dictionary<long, HIS_DEPARTMENT>();
            internal Dictionary<long, string> PatientTypeNames = new Dictionary<long, string>();
            internal Dictionary<long, string> MachineNames = new Dictionary<long, string>();
            internal Dictionary<long, HIS_PATIENT_CLASSIFY> Classifies = new Dictionary<long, HIS_PATIENT_CLASSIFY>();
            internal Dictionary<long, string> ModuleLinks = new Dictionary<long, string>();
        }

        private ScreenLookups screenLookups = null;

        /// <summary>Dictionaries of the screen, built on the first call. Must be called on the UI thread.</summary>
        private ScreenLookups GetScreenLookups()
        {
            try
            {
                if (screenLookups != null) return screenLookups;
                System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
                ScreenLookups lookups = new ScreenLookups();
                lookups.Services = ToDictionary(BackendDataWorker.Get<V_HIS_SERVICE>(), o => o.ID);
                lookups.Rooms = ToDictionary(BackendDataWorker.Get<V_HIS_ROOM>(), o => o.ID);
                lookups.Departments = ToDictionary(BackendDataWorker.Get<HIS_DEPARTMENT>(), o => o.ID);
                lookups.PatientTypeNames = ToDictionary(BackendDataWorker.Get<HIS_PATIENT_TYPE>(), o => o.ID).ToDictionary(o => o.Key, o => o.Value.PATIENT_TYPE_NAME);
                lookups.MachineNames = ToDictionary(BackendDataWorker.Get<HIS_MACHINE>(), o => o.ID).ToDictionary(o => o.Key, o => o.Value.MACHINE_NAME);
                lookups.Classifies = ToDictionary(BackendDataWorker.Get<HIS_PATIENT_CLASSIFY>(), o => o.ID);
                lookups.ModuleLinks = ToDictionary(BackendDataWorker.Get<HIS_EXE_SERVICE_MODULE>(), o => o.ID).ToDictionary(o => o.Key, o => o.Value.MODULE_LINK);
                screenLookups = lookups;
                Inventec.Common.Logging.LogSystem.Info("UCExecuteRoomV2: lookups built, " + lookups.Services.Count + " services, " + watch.ElapsedMilliseconds + " ms");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (screenLookups == null) return new ScreenLookups();
            }
            return screenLookups;
        }

        private static Dictionary<long, T> ToDictionary<T>(List<T> data, Func<T, long> key)
        {
            Dictionary<long, T> result = new Dictionary<long, T>();
            if (data == null) return result;
            foreach (T item in data)
            {
                if (item == null) continue;
                long id = key(item);
                if (!result.ContainsKey(id)) result[id] = item;
            }
            return result;
        }

        /// <summary>Messages and session state of one call added to the param of the whole load (calls may run at the same time).</summary>
        private static void MergeParam(CommonParam target, CommonParam source)
        {
            try
            {
                if (target == null || source == null) return;
                lock (target)
                {
                    if (source.HasException) target.HasException = true;
                    if (target.Messages != null && source.Messages != null && source.Messages.Count > 0) target.Messages.AddRange(source.Messages);
                    if (target.BugCodes != null && source.BugCodes != null && source.BugCodes.Count > 0) target.BugCodes.AddRange(source.BugCodes);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
