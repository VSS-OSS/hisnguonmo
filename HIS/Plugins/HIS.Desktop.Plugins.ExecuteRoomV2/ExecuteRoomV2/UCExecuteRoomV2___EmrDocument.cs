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
using EMR.SDO;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Tabs "Phieu chi dinh" and "Phieu tra ket qua" of the bottom right panel (next to "Chi dinh them"):
    /// the signed assignment form and result form of the request of the focused row. Documents are loaded only while
    /// one of these tabs is selected, again when the focused row changes. The selected tab is kept with ControlState.
    /// Copied from HIS.Desktop.Plugins.ExecuteRoom (UCExecuteRoom___Load.cs: ProcessLoadDocumentBySereServ;
    /// UCExecuteRoom.cs: xtraTabDocument_SelectedPageChanged, layoutControl3_GroupExpandChanged).
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private const string EMR_DOCUMENT_DOWNLOAD_FILE = "api/EmrDocument/DownloadFile";

        /// <summary>Request and tab whose documents are shown, to avoid loading the same documents again.</summary>
        private string emrDocumentKey = null;
        /// <summary>Number of the last documents load: an older load that ends later is not shown.</summary>
        private int emrDocumentVersion = 0;

        private void tabRightBottom_SelectedPageChanged(object sender, DevExpress.XtraLayout.LayoutTabPageChangedEventArgs e)
        {
            try
            {
                LoadEmrDocumentOfRow(GetFocusedRow());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Documents of the request of the row on the selected tab (api/EmrDocument/DownloadFile, merged),
        /// by treatment code and HIS code "SERVICE_REQ_CODE:..." like the old screen. The file is downloaded without
        /// blocking the screen; it is shown only when it is still the last load, the tab is still selected and the
        /// focused row still has the request.
        /// </summary>
        private async void LoadEmrDocumentOfRow(SereServRowADO row)
        {
            try
            {
                bool isReq = tabRightBottom.SelectedTabPage == lcgDocumentReq;
                bool isResult = tabRightBottom.SelectedTabPage == lcgDocumentResult;
                if ((!isReq && !isResult) || !HisConfigCFG.IsHasConnectionEmr) return;
                string key = row != null ? (row.SERVICE_REQ_CODE + "|" + (isReq ? "REQ" : "RESULT")) : null;
                if (key != null && key == emrDocumentKey) return;
                emrDocumentKey = key;
                int version = ++emrDocumentVersion;
                HIS.UC.ViewEmrDocument.UcEmrDocument.UcViewEmrDocument viewer = isReq ? ucViewEmrDocumentReq : ucViewEmrDocumentResult;

                List<EmrDocumentFileSDO> documents = new List<EmrDocumentFileSDO>();
                if (row != null && !String.IsNullOrWhiteSpace(row.SERVICE_REQ_CODE))
                {
                    // the documents of the row shown before are not left while the new ones are downloaded
                    viewer.ReloadDocument(new List<EmrDocumentFileSDO>());
                    CommonParam param = new CommonParam();
                    EMR.Filter.EmrDocumentViewFilter emrFilter = new EMR.Filter.EmrDocumentViewFilter();
                    emrFilter.TREATMENT_CODE__EXACT = row.TDL_TREATMENT_CODE;
                    emrFilter.IS_DELETE = false;
                    emrFilter.DOCUMENT_TYPE_ID = isReq
                        ? IMSys.DbConfig.EMR_RS.EMR_DOCUMENT_TYPE.ID__SERVICE_ASSIGN
                        : IMSys.DbConfig.EMR_RS.EMR_DOCUMENT_TYPE.ID__SERVICE_RESULT;

                    EmrDocumentDownloadFileSDO sdo = new EmrDocumentDownloadFileSDO();
                    sdo.EmrDocumentViewFilter = emrFilter;
                    sdo.HisCode = HIS_CODE__SERVICE_REQ_CODE_PREFIX + row.SERVICE_REQ_CODE;
                    sdo.IsMerge = true;
                    sdo.IsShowPatientSign = false;
                    sdo.IsShowWatermark = false;
                    V_HIS_ROOM workingRoom;
                    if (GetScreenLookups().Rooms.TryGetValue(GetRoomId(), out workingRoom) && workingRoom != null)
                    {
                        sdo.RoomCode = workingRoom.ROOM_CODE;
                        sdo.DepartmentCode = workingRoom.DEPARTMENT_CODE;
                    }
                    Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => sdo), sdo));
                    documents = await Task.Run(() => new BackendAdapter(param).PostAsync<List<EmrDocumentFileSDO>>(EMR_DOCUMENT_DOWNLOAD_FILE, ApiConsumers.EmrConsumer, sdo, param))
                        ?? new List<EmrDocumentFileSDO>();
                    if (version != emrDocumentVersion || this.IsDisposed) return;
                    bool isStillSelected = tabRightBottom.SelectedTabPage == (isReq ? lcgDocumentReq : lcgDocumentResult);
                    SereServRowADO focused = GetFocusedRow();
                    if (!isStillSelected || focused == null || focused.SERVICE_REQ_CODE != row.SERVICE_REQ_CODE)
                    {
                        // dropped: the documents are asked again when the tab or the row comes back
                        if (emrDocumentKey == key) emrDocumentKey = null;
                        return;
                    }
                }

                viewer.ReloadDocument(documents);
            }
            catch (Exception ex)
            {
                emrDocumentKey = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
