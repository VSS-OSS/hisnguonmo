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
using HIS.Desktop.LocalStorage.ConfigApplication;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using Inventec.Common.Controls.EditorLoader;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Client side: filters (status, machine, secretary, gender), the four cards, sorting and paging.
    /// Everything here works on the list already loaded (listAll), no API call.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        /// <summary>
        /// Filter listAll by the client filters, count the cards, sort, and show the first page.
        /// </summary>
        private void ApplyLocalFilter()
        {
            try
            {
                long? machineId = GetComboValue(cboMachine);
                string gender = cboGender.EditValue != null ? cboGender.EditValue.ToString() : null;
                HashSet<long> serviceIds = GetSelectedServiceIds();

                List<SereServRowADO> baseList = (this.listAll ?? new List<SereServRowADO>()).Where(o =>
                    (!machineId.HasValue || (o.MachineIds != null && o.MachineIds.Contains(machineId.Value)))
                    && (String.IsNullOrEmpty(gender) || o.TDL_PATIENT_GENDER_NAME == gender)
                    && IsMatchServiceFilter(o, serviceIds)).ToList();

                SetCardCount(baseList);

                StatusFilter status = GetStatusFilter();
                IEnumerable<SereServRowADO> filtered = baseList;
                switch (status)
                {
                    case StatusFilter.NotFinished:
                        filtered = baseList.Where(o => o.ROW_STATUS == (int)RowStatus.Wait || o.ROW_STATUS == (int)RowStatus.Doing);
                        break;
                    case StatusFilter.Wait:
                        filtered = baseList.Where(o => o.ROW_STATUS == (int)RowStatus.Wait);
                        break;
                    case StatusFilter.Doing:
                        filtered = baseList.Where(o => o.ROW_STATUS == (int)RowStatus.Doing);
                        break;
                    case StatusFilter.Done:
                        filtered = baseList.Where(o => o.ROW_STATUS == (int)RowStatus.Done);
                        break;
                    case StatusFilter.MissCall:
                        filtered = baseList.Where(o => IsMissCall(o));
                        break;
                    default:
                        break;
                }
                this.listFiltered = SortRows(filtered);
                InitPaging();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Texts of the status cards: number of rows by status, before the status filter.
        /// </summary>
        /// <summary>Missed call: request not processed yet and already called at least once.</summary>
        private static bool IsMissCall(SereServRowADO row)
        {
            return row.REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL && row.CALL_COUNT.HasValue && row.CALL_COUNT.Value > 0;
        }

        private void SetCardCount(List<SereServRowADO> baseList)
        {
            int wait = 0, doing = 0, done = 0, missCall = 0;
            foreach (SereServRowADO row in baseList)
            {
                if (row.ROW_STATUS == (int)RowStatus.Wait) wait++;
                else if (row.ROW_STATUS == (int)RowStatus.Doing) doing++;
                else if (row.ROW_STATUS == (int)RowStatus.Done) done++;
                if (IsMissCall(row)) missCall++;
            }
            btnCardNotFinished.Text = String.Format(GetLang("Card.NotFinished"), (wait + doing).ToString("#,##0"));
            btnCardMissCall.Text = String.Format(GetLang("Card.MissCall"), missCall.ToString("#,##0"));
            btnCardAll.Text = String.Format(GetLang("Card.All"), baseList.Count.ToString("#,##0"));
            btnCardWait.Text = String.Format(GetLang("Card.Wait"), wait.ToString("#,##0"));
            btnCardDoing.Text = String.Format(GetLang("Card.Doing"), doing.ToString("#,##0"));
            btnCardDone.Text = String.Format(GetLang("Card.Done"), done.ToString("#,##0"));
            // cards as wide as their text: the row of cards does not hold the list column wide
            FitCardWidths();
        }

        /// <summary>
        /// Sort like the screen "Xu ly yeu cau": instruction date (newest first), request status,
        /// priority, order number. With "Uu tien TG xu ly" the order time goes before the status.
        /// Rows of one request stay together.
        /// </summary>
        private List<SereServRowADO> SortRows(IEnumerable<SereServRowADO> rows)
        {
            IOrderedEnumerable<SereServRowADO> sorted = rows.OrderByDescending(o => o.INTRUCTION_DATE);
            if (chkPriorityTime.Checked)
            {
                sorted = sorted.ThenBy(o => o.ORDER_TIME ?? decimal.MaxValue);
            }
            return sorted.ThenBy(o => o.REQ_STT_ID)
                .ThenByDescending(o => o.PRIORITY ?? 0)
                .ThenBy(o => o.NUM_ORDER ?? long.MaxValue)
                .ThenBy(o => o.SERVICE_REQ_ID ?? 0)
                .ThenBy(o => o.ID).ToList();
        }

        #region Paging
        /// <summary>
        /// Show the first page of listFiltered and set up the paging control.
        /// </summary>
        private void InitPaging()
        {
            try
            {
                int pageSize = (int)ConfigApplications.NumPageSize;
                LoadPage(new CommonParam(0, pageSize));
                CommonParam param = new CommonParam();
                param.Limit = rowCount;
                param.Count = dataTotal;
                ucPaging1.Init(LoadPage, param, pageSize, this.gridControlSereServ);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Bind one page of listFiltered to the grid. Called by the paging control.
        /// </summary>
        private void LoadPage(object param)
        {
            try
            {
                startPage = ((CommonParam)param).Start ?? 0;
                limit = ((CommonParam)param).Limit ?? 0;
                List<SereServRowADO> source = this.listFiltered ?? new List<SereServRowADO>();
                this.currentData = (limit > 0 ? source.Skip(startPage).Take(limit) : source.Skip(startPage)).ToList();
                rowCount = currentData.Count;
                dataTotal = source.Count;

                gridViewSereServ.BeginUpdate();
                try
                {
                    FitServiceCodeColumn(currentData);
                    gridControlSereServ.DataSource = currentData;
                }
                finally
                {
                    gridViewSereServ.EndUpdate();
                }
                FitTextColumns(currentData);
                gridViewSereServ.ClearSelection();
                // the order of the columns once more with the first data (a column was seen at the end on some machines)
                if (!isColumnOrderAppliedAfterBind)
                {
                    isColumnOrderAppliedAfterBind = true;
                    SetGridColumnOrder();
                }

                int patientCount = source.Select(o => o.TDL_PATIENT_ID).Distinct().Count();
                lblPageInfo.Text = String.Format(GetLang("PageInfo"),
                    rowCount > 0 ? startPage + 1 : 0, startPage + rowCount, dataTotal, patientCount);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            finally
            {
                // the focused row handle may stay 0 after a reload: DevExpress then does not raise
                // FocusedRowChanged, so the buttons and the right panels are refreshed here
                InitEnableControl();
                RequestLoadRowDetail();
            }
        }
        #endregion

    }
}
