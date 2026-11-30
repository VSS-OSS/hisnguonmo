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
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.Controls.Session;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using HIS.Desktop.Plugins.ExecuteRoomV2.Config;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Calling patients: "Goi (F6)", "Goi lai (F7)", "Goi BN nho", "BN khong vao", the "Goi" column.
    /// Ported from HIS.Desktop.Plugins.ExecuteRoom (UCExecuteRoom___CallPatient.cs, UCExecuteRoom.cs).
    /// Calling works on service requests: a row stands for the request it belongs to.
    /// CPA mode: UCExecuteRoomV2___CallPatientCPA.cs, loudspeaker: ___CallPatientSpeech.cs.
    /// UI controls are read and written on the UI thread only; the worker threads get snapshots.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private bool isInitCallPatientControl = false;

        #region Init
        /// <summary>
        /// Enable the CPA controls by the call mode and wire the gate / step boxes.
        /// To be called in Load after InitControlState(); every call action also runs it (once).
        /// </summary>
        private void InitCallPatientControl()
        {
            try
            {
                if (isInitCallPatientControl) return;
                isInitCallPatientControl = true;
                bool isCpa = CallPatientCFG.IsCallByCpa;
                txtGateNumber.Enabled = isCpa;
                txtStepNumber.Enabled = isCpa;
                btnRecallPatient.Enabled = isCpa;
                txtGateNumber.Leave += new EventHandler(this.txtCallPatient_Leave);
                txtStepNumber.Leave += new EventHandler(this.txtCallPatient_Leave);
                txtGateNumber.PreviewKeyDown += new PreviewKeyDownEventHandler(this.txtGateNumber_PreviewKeyDown);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Remember the gate and the step of this workstation.
        /// </summary>
        private void txtCallPatient_Leave(object sender, EventArgs e)
        {
            try
            {
                if (isNotLoadWhileChangeControlStateInFirst) return;
                DevExpress.XtraEditors.TextEdit edit = sender as DevExpress.XtraEditors.TextEdit;
                if (edit == null) return;
                SaveControlState(edit.Name, edit.Text);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void txtGateNumber_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    txtStepNumber.Focus();
                    txtStepNumber.SelectAll();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        #region Buttons
        /// <summary>
        /// "Goi (F6)". CPA mode: the queue software calls the next patients of the gate.
        /// Otherwise the loudspeaker calls the requests of the ticked rows
        /// (the old screen needs its "chkCPA" box for this branch; this screen has no such box).
        /// </summary>
        private void btnCallPatient_Click(object sender, EventArgs e)
        {
            try
            {
                InitCallPatientControl();
                if (!btnCallPatient.Enabled) return;
                if (CallPatientCFG.IsCallByCpa)
                {
                    CallNumOrderByCpa(false);
                }
                else
                {
                    CallPatientBySpeech(GetCallServiceReqsOfSelectedRows(), CallPatientCFG.SPEECH_GROUP_DELAY);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// "Goi lai (F7)": CPA mode only, the queue software calls the current patients again.
        /// </summary>
        private void btnRecallPatient_Click(object sender, EventArgs e)
        {
            try
            {
                InitCallPatientControl();
                if (!btnCallPatient.Enabled || !btnRecallPatient.Enabled) return;
                if (!CallPatientCFG.IsCallByCpa) return;
                CallNumOrderByCpa(true);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// "Goi BN nho": CPA mode only, the missed patients the queue software is calling.
        /// </summary>
        private void btnMissCall_Click(object sender, EventArgs e)
        {
            try
            {
                InitCallPatientControl();
                if (!CallPatientCFG.IsCallByCpa) return;
                CallMissedPatientByCpa();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// "BN khong vao": CPA mode only, the patients being called go to the missed list.
        /// </summary>
        private void btnNotEnter_Click(object sender, EventArgs e)
        {
            try
            {
                InitCallPatientControl();
                if (!CallPatientCFG.IsCallByCpa) return;
                SetPatientNotEnterByCpa();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Column "Goi": call the turn of the service request of the row.
        /// No row ticked: the loudspeaker calls the request of the row.
        /// Rows ticked: the row must be one of them and the ticked requests are called together
        /// (CPA mode: by the queue software, otherwise by the loudspeaker).
        /// </summary>
        private void CallPatientOfRow(SereServRowADO row)
        {
            try
            {
                InitCallPatientControl();
                if (row == null || row.ServiceReq == null)
                {
                    Inventec.Common.Logging.LogSystem.Warn("CallPatientOfRow: the row has no service request");
                    return;
                }
                long serviceReqId = row.ServiceReq.ID;
                List<L_HIS_SERVICE_REQ> selected = GetCallServiceReqsOfSelectedRows();
                if (selected.Count == 0)
                {
                    CallPatientBySpeech(new List<L_HIS_SERVICE_REQ>() { row.ServiceReq }, 0);
                }
                else if (selected.Any(o => o.ID == serviceReqId))
                {
                    if (CallPatientCFG.IsCallByCpa)
                    {
                        CallPatientGroupByCpa(selected);
                    }
                    else
                    {
                        CallPatientBySpeech(selected, CallPatientCFG.SPEECH_GROUP_DELAY);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Put the request of a row in the missed list of the CPA software
        /// (old screen: column "PatientMissed"). This screen has no such column, the method is not wired.
        /// </summary>
        private void PatientMissedOfRow(SereServRowADO row)
        {
            try
            {
                InitCallPatientControl();
                if (row == null || row.ServiceReq == null) return;
                if (!CallPatientCFG.IsCallByCpa) return;
                SetPatientMissedByCpa(row.ServiceReq);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        #region Data of the list
        /// <summary>
        /// Distinct service requests of the visible list (all pages), in visible order.
        /// </summary>
        private List<L_HIS_SERVICE_REQ> GetCallServiceReqs()
        {
            List<L_HIS_SERVICE_REQ> result = new List<L_HIS_SERVICE_REQ>();
            try
            {
                AddDistinctServiceReq(result, this.listFiltered);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Distinct service requests of the ticked rows, in grid order.
        /// </summary>
        private List<L_HIS_SERVICE_REQ> GetCallServiceReqsOfSelectedRows()
        {
            List<L_HIS_SERVICE_REQ> result = new List<L_HIS_SERVICE_REQ>();
            try
            {
                int[] handles = gridViewSereServ.GetSelectedRows();
                if (handles == null || handles.Length == 0) return result;
                List<SereServRowADO> rows = new List<SereServRowADO>();
                foreach (int handle in handles.OrderBy(o => o))
                {
                    if (handle < 0) continue;
                    rows.Add(gridViewSereServ.GetRow(handle) as SereServRowADO);
                }
                AddDistinctServiceReq(result, rows);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private void AddDistinctServiceReq(List<L_HIS_SERVICE_REQ> result, List<SereServRowADO> rows)
        {
            try
            {
                if (rows == null) return;
                HashSet<long> seen = new HashSet<long>();
                foreach (SereServRowADO row in rows)
                {
                    if (row == null || row.ServiceReq == null) continue;
                    if (seen.Add(row.ServiceReq.ID)) result.Add(row.ServiceReq);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Service requests of every loaded row by ID (snapshot for the worker threads).
        /// </summary>
        private Dictionary<long, L_HIS_SERVICE_REQ> GetCallServiceReqDic()
        {
            Dictionary<long, L_HIS_SERVICE_REQ> result = new Dictionary<long, L_HIS_SERVICE_REQ>();
            try
            {
                if (this.listAll == null) return result;
                foreach (SereServRowADO row in this.listAll)
                {
                    if (row == null || row.ServiceReq == null) continue;
                    result[row.ServiceReq.ID] = row.ServiceReq;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
        #endregion

        #region Thread and UI helpers
        /// <summary>
        /// Start a background worker. Returns null when the thread could not be started.
        /// </summary>
        private Thread StartCallPatientThread(ThreadStart action)
        {
            try
            {
                Thread thread = new Thread(action);
                thread.IsBackground = true;
                thread.Start();
                return thread;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        /// <summary>
        /// Run an action on the UI thread without blocking the caller.
        /// </summary>
        private void RunOnUiThread(MethodInvoker action)
        {
            try
            {
                if (this.IsDisposed || !this.IsHandleCreated) return;
                MethodInvoker safeAction = delegate
                {
                    try
                    {
                        if (!this.IsDisposed) action();
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Warn(ex);
                    }
                };
                if (this.InvokeRequired)
                {
                    this.BeginInvoke(safeAction);
                }
                else
                {
                    safeAction();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// "Dang goi": name of the called patient, red for a missed call. UI thread only.
        /// An empty name keeps the text and only sets the color.
        /// </summary>
        private void ShowCallingPatient(string patientName, bool isMissed)
        {
            try
            {
                Color color = isMissed ? Color.Red : Color.Black;
                txtCallPatientCPA.ForeColor = color;
                lciTxtCallPatientCPA.AppearanceItemCaption.ForeColor = color;
                if (!String.IsNullOrEmpty(patientName))
                {
                    txtCallPatientCPA.Text = patientName;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void ShowCallPatientMessage(string message)
        {
            try
            {
                if (String.IsNullOrEmpty(message)) return;
                DevExpress.XtraEditors.XtraMessageBox.Show(message,
                    HIS.Desktop.LibraryMessage.MessageUtil.GetMessage(HIS.Desktop.LibraryMessage.Message.Enum.TieuDeCuaSoThongBaoLaThongBao),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        #region api/HisServiceReq/Call
        /// <summary>
        /// Worker thread: count the call of every called request on the server
        /// (old: CallPatientCountService), then refresh the screen on the UI thread.
        /// </summary>
        private void PostCallServiceReq(List<long> serviceReqIds)
        {
            CommonParam param = new CommonParam();
            bool success = false;
            try
            {
                Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => serviceReqIds), serviceReqIds));
                foreach (long id in serviceReqIds)
                {
                    HIS_SERVICE_REQ called = new BackendAdapter(param).Post<HIS_SERVICE_REQ>(
                        HIS.Desktop.ApiConsumer.HisRequestUriStore.HIS_SERVICE_REQ_CALL, ApiConsumers.MosConsumer, id, param);
                    if (called != null) success = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            RunOnUiThread(delegate { RefreshAfterCallPatient(param, success); });
        }

        /// <summary>
        /// UI thread: message when no call was counted, reload the list, push it to the CPA software.
        /// </summary>
        private void RefreshAfterCallPatient(CommonParam param, bool success)
        {
            try
            {
                if (success)
                {
                    FillDataToGridControl();
                }
                else
                {
                    MessageManager.Show(this.ParentForm, param, false);
                    SessionManager.ProcessTokenLost(param);
                }
                CreateThreadCallPatientRefresh();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
        #endregion
    }
}
