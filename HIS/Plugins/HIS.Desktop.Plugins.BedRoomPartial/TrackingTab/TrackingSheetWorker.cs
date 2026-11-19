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
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.HisConfig;
using Inventec.Common.Adapter;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HIS.Desktop.Plugins.BedRoomPartial.TrackingTab
{
    /// <summary>
    /// Task 57970: business calls of the "Tờ điều trị" tab (signed EMR documents of a sheet, delete a sheet).
    /// Same rules as HisTrackingList (keys AutoDeleteEmrDocumentWhenEditOrDeleteTracking, CheckServiceReqWhenDeleteTracking).
    /// Confirmations are shown by the caller.
    /// </summary>
    internal class TrackingSheetWorker
    {
        internal const string CONFIG_KEY__AUTO_DELETE_EMR_DOCUMENT = "HIS.Desktop.Plugins.HisTrackingList.AutoDeleteEmrDocumentWhenEditOrDeleteTracking";
        internal const string CONFIG_KEY__CHECK_SERVICE_REQ_WHEN_DELETE = "HIS.Desktop.Plugins.HisTrackingList.CheckServiceReqWhenDeleteTracking";
        const string URI_EMR_DOCUMENT_GETVIEW = "api/EmrDocument/GetView";
        const string URI_EMR_DOCUMENT_DELETE = "api/EmrDocument/Delete";
        const string HIS_CODE_PREFIX = "HIS_TRACKING:";

        /// <summary>Key AutoDeleteEmrDocumentWhenEditOrDeleteTracking = 1: signed documents are deleted (after confirmation) on edit / delete</summary>
        internal static bool IsAutoDeleteEmrDocument
        {
            get
            {
                try
                {
                    return (HisConfigs.Get<string>(CONFIG_KEY__AUTO_DELETE_EMR_DOCUMENT) ?? "").Trim() == "1";
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return false;
            }
        }

        /// <summary>Key CheckServiceReqWhenDeleteTracking: "1" = block delete of a sheet with orders, "2" = ask, other = no check</summary>
        internal static string CheckServiceReqWhenDelete
        {
            get
            {
                try
                {
                    return (HisConfigs.Get<string>(CONFIG_KEY__CHECK_SERVICE_REQ_WHEN_DELETE) ?? "").Trim();
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return "";
            }
        }

        /// <summary>
        /// Signed EMR documents (type tracking) of the sheet, matched by "HIS_TRACKING:&lt;ID&gt;" in HIS_CODE.
        /// isError = true when EMR cannot be read (caller must not go on).
        /// </summary>
        internal List<V_EMR_DOCUMENT> GetSignedDocuments(V_HIS_TRACKING tracking, out bool isError)
        {
            isError = false;
            List<V_EMR_DOCUMENT> result = new List<V_EMR_DOCUMENT>();
            try
            {
                if (tracking == null)
                    return result;
                CommonParam param = new CommonParam();
                EmrDocumentViewFilter filter = new EmrDocumentViewFilter();
                filter.TREATMENT_CODE__EXACT = tracking.TREATMENT_CODE;
                filter.IS_DELETE = false;
                filter.DOCUMENT_TYPE_ID = IMSys.DbConfig.EMR_RS.EMR_DOCUMENT_TYPE.ID__TRACKING;
                filter.IS_ACTIVE = IMSys.DbConfig.EMR_RS.COMMON.IS_ACTIVE__TRUE;
                List<V_EMR_DOCUMENT> documents = new BackendAdapter(param).Get<List<V_EMR_DOCUMENT>>(URI_EMR_DOCUMENT_GETVIEW, ApiConsumers.EmrConsumer, filter, param);
                if (documents == null && param.HasException)
                {
                    isError = true;
                    return result;
                }
                string hisCode = HIS_CODE_PREFIX + tracking.ID;
                if (documents != null)
                    result = documents.Where(o => !String.IsNullOrEmpty(o.HIS_CODE) && ContainsHisCode(o.HIS_CODE, hisCode)).ToList();
            }
            catch (Exception ex)
            {
                isError = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>Deletes the documents; false when one of them fails (messages in param)</summary>
        internal bool DeleteDocuments(List<V_EMR_DOCUMENT> documents, CommonParam param)
        {
            bool result = true;
            try
            {
                foreach (V_EMR_DOCUMENT document in documents)
                {
                    bool ok = new BackendAdapter(param).Post<bool>(URI_EMR_DOCUMENT_DELETE, ApiConsumers.EmrConsumer, document.ID, param);
                    if (!ok)
                        result = false;
                }
                if (param.Messages != null && param.Messages.Count > 0)
                    param.Messages = param.Messages.Distinct().ToList();
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal bool DeleteTracking(long trackingId, CommonParam param)
        {
            bool result = false;
            try
            {
                result = new BackendAdapter(param).Post<bool>(HisRequestUriStore.HIS_TRACKING_DELETE, ApiConsumers.MosConsumer, trackingId, param);
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>"HIS_TRACKING:12" must not match "HIS_TRACKING:123"</summary>
        static bool ContainsHisCode(string hisCode, string value)
        {
            int index = hisCode.IndexOf(value, StringComparison.Ordinal);
            while (index >= 0)
            {
                int end = index + value.Length;
                if (end >= hisCode.Length || !Char.IsDigit(hisCode[end]))
                    return true;
                index = hisCode.IndexOf(value, end, StringComparison.Ordinal);
            }
            return false;
        }
    }
}
