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
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using Inventec.Desktop.Common.Message;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Excel export and keyboard shortcuts (the shortcut methods are called by KeyboardWorker).
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        #region Export
        /// <summary>
        /// Export every row passing the current filters (all pages), not only the page on screen.
        /// </summary>
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.listFiltered == null || this.listFiltered.Count == 0)
                {
                    MessageManager.Show(HIS.Desktop.LibraryMessage.MessageUtil.GetMessage(HIS.Desktop.LibraryMessage.Message.Enum.ThongBaoDuLieuTrong));
                    return;
                }
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.Title = GetLang("Export.Title");
                    dialog.Filter = "Excel (*.xlsx)|*.xlsx";
                    dialog.FileName = GetLang("Export.FileName") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";
                    if (dialog.ShowDialog() != DialogResult.OK) return;
                    ExportRows(dialog.FileName);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// The fields drawn inside a chip are hidden columns on screen; Excel gets them as columns next to the chip column:
        /// call (number of the request), patient (year of birth, gender, patient code, treatment code, patient type),
        /// service (service code, price, accession, note of the ordering doctor, request department and room, instruction time,
        /// service request code), execution (status, end time, machine).
        /// </summary>
        private void ShowChipColumnsForExport(bool show)
        {
            try
            {
                SetChipCaptions(show);
                DevExpress.XtraGrid.Columns.GridColumn[][] groups = new DevExpress.XtraGrid.Columns.GridColumn[][] {
                    new DevExpress.XtraGrid.Columns.GridColumn[] { colCall, colSTT },
                    new DevExpress.XtraGrid.Columns.GridColumn[] { colPatientName, colDob, colGender, colPatientCode, colTreatmentCode, colPatientType },
                    new DevExpress.XtraGrid.Columns.GridColumn[] { colServiceName, colServiceCode, colPrice, colAccessionNumber, colInstructionNote, colDepartment, colRoom, colIntructionTime, colServiceReqCode },
                    new DevExpress.XtraGrid.Columns.GridColumn[] { colBeginTime, colStatus, colEndTime, colMachine } };
                foreach (DevExpress.XtraGrid.Columns.GridColumn[] group in groups)
                {
                    for (int i = 1; i < group.Length; i++)
                    {
                        if (show) group[i].VisibleIndex = group[0].VisibleIndex + i;
                        else group[i].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void ExportRows(string fileName)
        {
            List<SereServRowADO> page = this.currentData;
            string statusCaption = colStatus.Caption;
            bool success = false;
            try
            {
                WaitingManager.Show();
                // the status column shows an icon on screen; Excel gets its text with the name of the column
                colStatus.Caption = colStatus.ToolTip;
                ShowChipColumnsForExport(true);
                colCall.OptionsColumn.Printable = DevExpress.Utils.DefaultBoolean.False;
                colBarcode.OptionsColumn.Printable = DevExpress.Utils.DefaultBoolean.False;
                colPrint.OptionsColumn.Printable = DevExpress.Utils.DefaultBoolean.False;
                gridControlSereServ.DataSource = this.listFiltered;
                gridControlSereServ.ExportToXlsx(fileName);
                success = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            finally
            {
                colStatus.Caption = statusCaption;
                ShowChipColumnsForExport(false);
                gridControlSereServ.DataSource = page;
                WaitingManager.Hide();
            }
            MessageManager.Show(this.ParentForm, new Inventec.Core.CommonParam(), success);
            if (success)
            {
                System.Diagnostics.Process.Start(fileName);
            }
        }
        #endregion

        #region Shortcut
        public void FindShortcut()
        {
            try
            {
                btnSearch_Click(null, null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        public void ExecuteShortcut()
        {
            try
            {
                btnProcess_Click(null, null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        public void CallShortcut()
        {
            try
            {
                btnCallPatient_Click(null, null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        public void RecallShortcut()
        {
            try
            {
                btnRecallPatient_Click(null, null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        public void BordereauShortcut()
        {
            try
            {
                btnBordereau_Click(null, null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        public void FocusKeywordShortcut()
        {
            try
            {
                txtSearchKey.Focus();
                txtSearchKey.SelectAll();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        public void FocusPatientKeyShortcut()
        {
            try
            {
                txtPatientKey.Focus();
                txtPatientKey.SelectAll();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion
    }
}
