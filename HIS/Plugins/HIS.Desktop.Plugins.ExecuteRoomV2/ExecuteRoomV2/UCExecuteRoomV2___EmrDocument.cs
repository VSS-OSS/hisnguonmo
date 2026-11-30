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

        private void tabRightBottom_SelectedPageChanged(object sender, DevExpress.XtraLayout.LayoutTabPageChangedEventArgs e)
        {
            try
            {
                if (!isNotLoadWhileChangeControlStateInFirst)
                {
                    SaveControlState(tabRightBottom.Name, tabRightBottom.SelectedTabPageIndex.ToString());
                }
                LoadEmrDocumentOfRow(GetFocusedRow());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Selected tab restored from ControlState.</summary>
        private void RestoreRightBottomTab(string value)
        {
            try
            {
                int index;
                if (int.TryParse(value, out index) && index >= 0 && index < tabRightBottom.TabPages.Count)
                {
                    tabRightBottom.SelectedTabPageIndex = index;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Documents of the request of the row on the selected tab (api/EmrDocument/DownloadFile, merged),
        /// by treatment code and HIS code "SERVICE_REQ_CODE:..." like the old screen.
        /// </summary>
        private void LoadEmrDocumentOfRow(SereServRowADO row)
        {
            bool isWaiting = false;
            try
            {
                bool isReq = tabRightBottom.SelectedTabPage == lcgDocumentReq;
                bool isResult = tabRightBottom.SelectedTabPage == lcgDocumentResult;
                if ((!isReq && !isResult) || !HisConfigCFG.IsHasConnectionEmr) return;
                string key = row != null ? (row.SERVICE_REQ_CODE + "|" + (isReq ? "REQ" : "RESULT")) : null;
                if (key != null && key == emrDocumentKey) return;
                emrDocumentKey = key;

                List<EmrDocumentFileSDO> documents = new List<EmrDocumentFileSDO>();
                if (row != null && !String.IsNullOrWhiteSpace(row.SERVICE_REQ_CODE))
                {
                    WaitingManager.Show();
                    isWaiting = true;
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
                    V_HIS_ROOM workingRoom = BackendDataWorker.Get<V_HIS_ROOM>().FirstOrDefault(o => o.ID == GetRoomId());
                    if (workingRoom != null)
                    {
                        sdo.RoomCode = workingRoom.ROOM_CODE;
                        sdo.DepartmentCode = workingRoom.DEPARTMENT_CODE;
                    }
                    Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => sdo), sdo));
                    documents = new BackendAdapter(param).Post<List<EmrDocumentFileSDO>>(EMR_DOCUMENT_DOWNLOAD_FILE, ApiConsumers.EmrConsumer, sdo, param)
                        ?? new List<EmrDocumentFileSDO>();
                }

                if (isReq) ucViewEmrDocumentReq.ReloadDocument(documents);
                else ucViewEmrDocumentResult.ReloadDocument(documents);
            }
            catch (Exception ex)
            {
                emrDocumentKey = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            finally
            {
                if (isWaiting) WaitingManager.Hide();
            }
        }
    }
}
