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
using HIS.Desktop.Plugins.ExecuteRoomV2.Config;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CpaManager = CPA.WCFClient.CallPatientClient.CallPatientClientManager;
using CpaPatientInfo = CPA.WCFClient.CallPatientClient.ADO.CallPatientInfoADO;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Calling patients through the CPA queue software (CPA.WCFClient.CallPatientClient).
    /// Every call to the CPA service runs in a worker thread, one at a time.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        /// <summary>Connection to the CPA software, created when first used.</summary>
        private CpaManager clienttManager = null;
        /// <summary>Serializes the calls to the CPA service.</summary>
        private readonly object callPatientCpaLock = new object();
        /// <summary>1 while a call action is running in the CPA software.</summary>
        private int isCallingByCpa = 0;
        /// <summary>The visible list (listFiltered instance) pushed last to the CPA software.</summary>
        private object callPatientCpaSyncedList = null;

        #region Actions (UI thread)
        /// <summary>
        /// "Goi (F6)" / "Goi lai (F7)": the queue software calls the next patients of the gate
        /// (or the current ones again), then tells which requests it is calling.
        /// </summary>
        private void CallNumOrderByCpa(bool isRecall)
        {
            try
            {
                string gate = (txtGateNumber.Text ?? "").Trim();
                string stepText = (txtStepNumber.Text ?? "").Trim();
                if (String.IsNullOrEmpty(gate) || String.IsNullOrEmpty(stepText)) return;
                int step;
                if (!int.TryParse(stepText, out step))
                {
                    Inventec.Common.Logging.LogSystem.Warn("CallNumOrderByCpa: the step is not a number: " + stepText);
                    return;
                }
                // the queue software calls from the list it was given: give it the visible list when it changed
                List<CpaPatientInfo> listToSync = TakeCpaPatientListWhenChanged();
                StartCpaCall(gate, false, listToSync, delegate(CpaManager manager)
                {
                    bool called = isRecall ? manager.RecallNumOrderString(gate, step) : manager.CallNumOrderString(gate, step);
                    if (!called) ShowCpaCallError(manager.LastErrorMessage);
                    return manager.GetCurrentPatientCall(gate, false);
                });
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// "Goi BN nho": the missed patients the queue software is calling.
        /// </summary>
        private void CallMissedPatientByCpa()
        {
            try
            {
                string gate = (txtGateNumber.Text ?? "").Trim();
                StartCpaCall(gate, true, null, delegate(CpaManager manager)
                {
                    return manager.GetCurrentPatientCall(gate, true);
                });
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// "BN khong vao": the patients being called go to the missed list of the queue software.
        /// </summary>
        private void SetPatientNotEnterByCpa()
        {
            try
            {
                string gate = (txtGateNumber.Text ?? "").Trim();
                Dictionary<long, L_HIS_SERVICE_REQ> serviceReqDic = GetCallServiceReqDic();
                StartCpaCall(gate, false, null, delegate(CpaManager manager)
                {
                    long[] ids = manager.GetCurrentPatientCall(gate, false);
                    if (ids == null) return null;
                    foreach (long id in ids)
                    {
                        L_HIS_SERVICE_REQ serviceReq;
                        if (!serviceReqDic.TryGetValue(id, out serviceReq)) continue;
                        if (!manager.UpdatePatientToMissingCall(gate, CreateCpaMissingInfo(serviceReq)))
                            ShowCpaCallError(manager.LastErrorMessage);
                    }
                    return ids;
                });
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// One request goes to the missed list of the queue software (old: column "PatientMissed").
        /// </summary>
        private void SetPatientMissedByCpa(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                string gate = (txtGateNumber.Text ?? "").Trim();
                CpaPatientInfo info = CreateCpaMissingInfo(serviceReq);
                StartCpaCall(gate, false, null, delegate(CpaManager manager)
                {
                    if (!manager.UpdatePatientToMissingCall(gate, info))
                        ShowCpaCallError(manager.LastErrorMessage);
                    return new long[] { info.ServiceReqId };
                });
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Column "Goi" with ticked rows: the queue software calls the ticked requests together
        /// (old: CallPatientCPA).
        /// </summary>
        private void CallPatientGroupByCpa(List<L_HIS_SERVICE_REQ> serviceReqs)
        {
            try
            {
                if (serviceReqs == null || serviceReqs.Count == 0) return;
                string gate = (txtGateNumber.Text ?? "").Trim();
                int gateNumber;
                if (!int.TryParse(gate, out gateNumber))
                {
                    Inventec.Common.Logging.LogSystem.Warn("CallPatientGroupByCpa: the gate is not a number: " + gate);
                    return;
                }
                Dictionary<long, string> priorityNames = GetPriorityTypeNames();
                List<string> patientTexts = serviceReqs.Select(o => CreateCpaPatientText(o, priorityNames)).ToList();
                long[] ids = serviceReqs.Select(o => o.ID).ToArray();
                StartCpaCall(gate, false, null, delegate(CpaManager manager)
                {
                    if (!manager.CallPatientAndExecuteRoom(gateNumber, patientTexts))
                        ShowCpaCallError(manager.LastErrorMessage);
                    return ids;
                });
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Push the visible list to the queue software in a worker thread (old: CreateThreadCallPatientRefresh).
        /// The old screen does this after every load of the list and after every call.
        /// </summary>
        private void CreateThreadCallPatientRefresh()
        {
            try
            {
                if (!CallPatientCFG.IsCallByCpa) return;
                string gate = (txtGateNumber.Text ?? "").Trim();
                List<CpaPatientInfo> listToSync = TakeCpaPatientListWhenChanged();
                if (listToSync == null) return;
                StartCallPatientThread(delegate { PushCpaPatientList(gate, listToSync); });
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
        #endregion

        #region Worker
        /// <summary>
        /// Run one call action in a worker thread. The action returns the IDs of the called requests.
        /// A second action is refused while one is running.
        /// </summary>
        private void StartCpaCall(string gate, bool isMissed, List<CpaPatientInfo> listToSync, Func<CpaManager, long[]> cpaAction)
        {
            try
            {
                if (Interlocked.CompareExchange(ref isCallingByCpa, 1, 0) != 0)
                {
                    ShowCallPatientMessage(HIS.Desktop.Plugins.ExecuteRoomV2.Resources.ResourceMessage.DangGoiBenhNhan);
                    return;
                }
                Dictionary<long, L_HIS_SERVICE_REQ> serviceReqDic = GetCallServiceReqDic();
                Thread thread = StartCallPatientThread(delegate { ProcessCpaCall(gate, isMissed, listToSync, serviceReqDic, cpaAction); });
                if (thread == null)
                {
                    Interlocked.Exchange(ref isCallingByCpa, 0);
                }
            }
            catch (Exception ex)
            {
                Interlocked.Exchange(ref isCallingByCpa, 0);
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void ProcessCpaCall(string gate, bool isMissed, List<CpaPatientInfo> listToSync, Dictionary<long, L_HIS_SERVICE_REQ> serviceReqDic, Func<CpaManager, long[]> cpaAction)
        {
            try
            {
                long[] ids = null;
                lock (callPatientCpaLock)
                {
                    CpaManager manager = GetCallPatientClient();
                    if (manager == null) return;
                    if (listToSync != null) manager.UpdateListPatientInfoCalling(gate, listToSync);
                    ids = cpaAction(manager);
                }
                Inventec.Common.Logging.LogSystem.Info("CPA called service requests: " + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => ids), ids));

                List<long> calledIds = (ids != null) ? ids.ToList() : new List<long>();
                List<string> names = new List<string>();
                foreach (long id in calledIds)
                {
                    L_HIS_SERVICE_REQ serviceReq;
                    if (serviceReqDic.TryGetValue(id, out serviceReq)) names.Add(serviceReq.TDL_PATIENT_NAME);
                }
                string calling = String.Join(", ", names);
                RunOnUiThread(delegate { ShowCallingPatient(calling, isMissed); });
                PostCallServiceReq(calledIds);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            finally
            {
                Interlocked.Exchange(ref isCallingByCpa, 0);
            }
        }

        private void PushCpaPatientList(string gate, List<CpaPatientInfo> listToSync)
        {
            try
            {
                lock (callPatientCpaLock)
                {
                    CpaManager manager = GetCallPatientClient();
                    if (manager == null) return;
                    manager.UpdateListPatientInfoCalling(gate, listToSync);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// The connection to the CPA software. Call inside callPatientCpaLock.
        /// </summary>
        private CpaManager GetCallPatientClient()
        {
            try
            {
                if (this.clienttManager == null)
                {
                    this.clienttManager = new CpaManager();
                }
            }
            catch (Exception ex)
            {
                this.clienttManager = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return this.clienttManager;
        }

        /// <summary>
        /// Error of a call to the CPA service (the text comes from the CPA client, already classified).
        /// </summary>
        private void ShowCpaCallError(string message)
        {
            try
            {
                if (String.IsNullOrEmpty(message)) return;
                RunOnUiThread(delegate { ShowCallPatientMessage(message); });
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion

        #region Data sent to the CPA software
        /// <summary>
        /// The visible list as the queue software wants it, or null when this list was already pushed.
        /// UI thread only.
        /// </summary>
        private List<CpaPatientInfo> TakeCpaPatientListWhenChanged()
        {
            try
            {
                if (Object.ReferenceEquals(callPatientCpaSyncedList, this.listFiltered)) return null;
                callPatientCpaSyncedList = this.listFiltered;
                Dictionary<long, string> priorityNames = GetPriorityTypeNames();
                return GetCallServiceReqs().Select(o => CreateCpaPatientInfo(o, priorityNames)).ToList();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        private Dictionary<long, string> GetPriorityTypeNames()
        {
            Dictionary<long, string> result = new Dictionary<long, string>();
            try
            {
                foreach (HIS_PRIORITY_TYPE item in BackendDataWorker.Get<HIS_PRIORITY_TYPE>())
                {
                    result[item.ID] = item.PRIORITY_TYPE_NAME;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        /// <summary>True when the child requests of the request have results (old: IS_WAIT_CHILD == null and HAS_CHILD == 1).</summary>
        private bool HasChildResult(L_HIS_SERVICE_REQ serviceReq)
        {
            return serviceReq.IS_WAIT_CHILD == null && serviceReq.HAS_CHILD == CallPatientCFG.FLAG__TRUE;
        }

        private string GetPriorityNote(L_HIS_SERVICE_REQ serviceReq, Dictionary<long, string> priorityNames)
        {
            string name;
            if (serviceReq.PRIORITY_TYPE_ID.HasValue && priorityNames.TryGetValue(serviceReq.PRIORITY_TYPE_ID.Value, out name)) return name;
            return null;
        }

        /// <summary>
        /// One request of the waiting list (old: Refesh_).
        /// Waiting: request not processed, or being processed with all child results back.
        /// </summary>
        private CpaPatientInfo CreateCpaPatientInfo(L_HIS_SERVICE_REQ serviceReq, Dictionary<long, string> priorityNames)
        {
            CpaPatientInfo info = new CpaPatientInfo();
            try
            {
                info.Dob = serviceReq.TDL_PATIENT_DOB;
                info.NumOrder = serviceReq.NUM_ORDER ?? 0;
                info.ServiceReqId = serviceReq.ID;
                info.PatientName = serviceReq.TDL_PATIENT_NAME;
                bool isWaiting = serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL
                    || (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL
                        && serviceReq.IS_WAIT_CHILD != CallPatientCFG.FLAG__TRUE
                        && serviceReq.HAS_CHILD == CallPatientCFG.FLAG__TRUE);
                if (!isWaiting)
                {
                    info.PatientType = CallPatientCFG.CPA_PATIENT_TYPE__OTHER;
                }
                else if (serviceReq.CALL_COUNT > 0)
                {
                    info.PatientType = CallPatientCFG.CPA_PATIENT_TYPE__MISSED;
                }
                else
                {
                    info.PatientType = CallPatientCFG.CPA_PATIENT_TYPE__WAITING;
                }
                if (HasChildResult(serviceReq))
                {
                    info.Note = CallPatientCFG.CPA_NOTE__HAS_RESULT;
                    info.ExecuteTime = serviceReq.RESULTING_TIME ?? 0;
                }
                else
                {
                    info.Note = "";
                    info.ExecuteTime = serviceReq.INTRUCTION_TIME;
                }
                info.PriorityNote = GetPriorityNote(serviceReq, priorityNames);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return info;
        }

        /// <summary>
        /// A request moved to the missed list (old: only these four fields are sent).
        /// </summary>
        private CpaPatientInfo CreateCpaMissingInfo(L_HIS_SERVICE_REQ serviceReq)
        {
            CpaPatientInfo info = new CpaPatientInfo();
            info.Dob = serviceReq.TDL_PATIENT_DOB;
            info.NumOrder = serviceReq.NUM_ORDER ?? 0;
            info.ServiceReqId = serviceReq.ID;
            info.PatientName = serviceReq.TDL_PATIENT_NAME;
            return info;
        }

        /// <summary>
        /// One request of a group call: name/year of birth/order number/request id/note/time/priority.
        /// </summary>
        private string CreateCpaPatientText(L_HIS_SERVICE_REQ serviceReq, Dictionary<long, string> priorityNames)
        {
            try
            {
                string yearOfBirth = GetYearOfBirth(serviceReq.TDL_PATIENT_DOB) ?? "";
                string note = "";
                string executeTime = serviceReq.INTRUCTION_TIME.ToString();
                if (HasChildResult(serviceReq))
                {
                    note = CallPatientCFG.CPA_NOTE__HAS_RESULT;
                    executeTime = serviceReq.RESULTING_TIME.HasValue ? serviceReq.RESULTING_TIME.Value.ToString() : "";
                }
                return String.Format(CallPatientCFG.CPA_PATIENT_TEXT_FORMAT, serviceReq.TDL_PATIENT_NAME, yearOfBirth, serviceReq.NUM_ORDER,
                    serviceReq.ID, note, executeTime, GetPriorityNote(serviceReq, priorityNames) ?? "");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return "";
        }

        /// <summary>
        /// First four digits of a yyyyMMdd... number, null when the number is not a date.
        /// </summary>
        private string GetYearOfBirth(long dob)
        {
            string raw = dob > 0 ? dob.ToString() : "";
            return raw.Length >= 4 ? raw.Substring(0, 4) : null;
        }
        #endregion
    }
}
