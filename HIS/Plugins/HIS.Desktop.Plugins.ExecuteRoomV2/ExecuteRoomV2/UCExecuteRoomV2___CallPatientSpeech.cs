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
using HIS.Desktop.Common;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.BackendData.ADO;
using HIS.Desktop.Plugins.ExecuteRoomV2.Config;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Calling patients by the loudspeaker of the workstation (Inventec.Speech).
    /// The spoken sentence follows the template of config HIS.EXECUTE_ROOM.CALL_PATIENT_FORMAT.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        /// <summary>Characters removed from the patient name before it is spoken.</summary>
        private readonly string[] listReplace = new string[] { "(", ")" };
        private readonly string[] callFormatSeparators = new string[] { "<#", ";>" };
        private readonly string[] callWordSeparators = new string[] { ",", ";", ".", "-", ":", "/" };
        private readonly List<string> callFormatKeys = new List<string>()
        {
            CallPatientCFG.FORMAT_KEY__ROOM_NAME, CallPatientCFG.FORMAT_KEY__ROOM_ADDRESS, CallPatientCFG.FORMAT_KEY__PATIENT_NAME,
            CallPatientCFG.FORMAT_KEY__YOB, CallPatientCFG.FORMAT_KEY__NUM_ORDER, CallPatientCFG.FORMAT_KEY__YOB_STR,
            CallPatientCFG.FORMAT_KEY__NUM_ORDER_STR, CallPatientCFG.FORMAT_KEY__ROOM_ADDRESS_SPLIT
        };

        /// <summary>The thread that is speaking; a new call is refused while it is alive.</summary>
        private Thread threadCallPatient;

        /// <summary>
        /// Call the requests one after another by the loudspeaker and count the calls on the server.
        /// UI thread. delayBeforeEach: pause before each patient (group call), 0 for a single row.
        /// </summary>
        private void CallPatientBySpeech(List<L_HIS_SERVICE_REQ> serviceReqs, int delayBeforeEach)
        {
            try
            {
                if (serviceReqs == null || serviceReqs.Count == 0) return;
                if (threadCallPatient != null && threadCallPatient.IsAlive)
                {
                    ShowCallPatientMessage(HIS.Desktop.Plugins.ExecuteRoomV2.Resources.ResourceMessage.DangGoiBenhNhan);
                    return;
                }

                long roomId = GetRoomId();
                V_HIS_EXECUTE_ROOM executeRoom = BackendDataWorker.Get<V_HIS_EXECUTE_ROOM>().FirstOrDefault(o => o.ROOM_ID == roomId);
                string roomName = executeRoom != null ? executeRoom.EXECUTE_ROOM_NAME : (this.room != null ? this.room.ROOM_NAME : null);
                string roomAddress = executeRoom != null ? executeRoom.ADDRESS : null;
                string callPatientFormat = CallPatientCFG.CallPatientFormat;
                Inventec.Speech.SpeechPlayer.TypeSpeechCFG = CallPatientCFG.TypeSpeech;

                UpdateDicCallPatient(roomId, serviceReqs);
                DelegateSelectData callingPatient = null;
                if (CallPatientDataWorker.DicDelegateCallingPatient != null)
                {
                    CallPatientDataWorker.DicDelegateCallingPatient.TryGetValue(roomId, out callingPatient);
                }

                threadCallPatient = StartCallPatientThread(delegate
                {
                    SpeakCallPatients(serviceReqs, roomName, roomAddress, callPatientFormat, callingPatient, delayBeforeEach);
                });
                if (threadCallPatient == null) return;

                List<long> ids = serviceReqs.Select(o => o.ID).ToList();
                StartCallPatientThread(delegate { PostCallServiceReq(ids); });
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Mark the requests being called in the data shared with the waiting screens of the room
        /// (old: UpdateDicCallPatient, CallPatientChkCPA).
        /// </summary>
        private void UpdateDicCallPatient(long roomId, List<L_HIS_SERVICE_REQ> serviceReqs)
        {
            try
            {
                if (!CallPatientDataWorker.DicCallPatient.ContainsKey(roomId))
                {
                    CallPatientDataWorker.DicCallPatient.Add(roomId, new List<ServiceReq1ADO>());
                }
                List<ServiceReq1ADO> roomPatients = CallPatientDataWorker.DicCallPatient[roomId];
                if (roomPatients == null)
                {
                    roomPatients = new List<ServiceReq1ADO>();
                    CallPatientDataWorker.DicCallPatient[roomId] = roomPatients;
                }

                HashSet<long> existIds = new HashSet<long>(roomPatients.Select(o => o.ID));
                foreach (L_HIS_SERVICE_REQ serviceReq in serviceReqs)
                {
                    if (existIds.Contains(serviceReq.ID)) continue;
                    ServiceReq1ADO ado = new ServiceReq1ADO();
                    Inventec.Common.Mapper.DataObjectMapper.Map<ServiceReq1ADO>(ado, serviceReq);
                    roomPatients.Add(ado);
                }

                HashSet<long> callingIds = new HashSet<long>(serviceReqs.Select(o => o.ID));
                foreach (ServiceReq1ADO item in roomPatients)
                {
                    bool isCalling = callingIds.Contains(item.ID);
                    item.CallPatientSTT = isCalling;
                    item.IsCalling = isCalling;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Worker thread: for each request show the name in "Dang goi", make the waiting screen blink, speak.
        /// </summary>
        private void SpeakCallPatients(List<L_HIS_SERVICE_REQ> serviceReqs, string roomName, string roomAddress, string callPatientFormat, DelegateSelectData callingPatient, int delayBeforeEach)
        {
            try
            {
                foreach (L_HIS_SERVICE_REQ item in serviceReqs)
                {
                    L_HIS_SERVICE_REQ serviceReq = item;
                    RunOnUiThread(delegate
                    {
                        ShowCallingPatient(serviceReq.TDL_PATIENT_NAME, false);
                        if (callingPatient != null) callingPatient(serviceReq);
                    });
                    if (delayBeforeEach > 0) Thread.Sleep(delayBeforeEach);
                    SpeakCallPatient(serviceReq, roomName, roomAddress, callPatientFormat);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Speak the call of one request by the template (old: CallPatientByNumOder).
        /// Template: free text mixed with keys written as &lt;#KEY;&gt;.
        /// </summary>
        private void SpeakCallPatient(L_HIS_SERVICE_REQ data, string roomName, string roomAddress, string callPatientFormat)
        {
            try
            {
                if (String.IsNullOrEmpty(callPatientFormat))
                {
                    Inventec.Common.Logging.LogSystem.Warn("Config " + CallPatientCFG.CALL_PATIENT_FORMAT + " has no value: nothing is spoken");
                    return;
                }
                string patientName = data.TDL_PATIENT_NAME ?? "";
                for (int i = 0; i < listReplace.Length; i++)
                {
                    patientName = patientName.Replace(listReplace[i], "");
                }
                Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => callPatientFormat), callPatientFormat));

                string[] parts = callPatientFormat.Split(callFormatSeparators, StringSplitOptions.RemoveEmptyEntries);
                foreach (string word in parts)
                {
                    if (!callFormatKeys.Contains(word.ToUpper()))
                    {
                        foreach (string text in word.Split(callWordSeparators, StringSplitOptions.RemoveEmptyEntries))
                        {
                            Inventec.Speech.SpeechPlayer.SpeakSingle(text.Trim());
                        }
                        continue;
                    }
                    SpeakCallPatientKey(word, data, patientName, roomName, roomAddress);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Speak the value of one key of the template.
        /// </summary>
        private void SpeakCallPatientKey(string key, L_HIS_SERVICE_REQ data, string patientName, string roomName, string roomAddress)
        {
            try
            {
                string yearOfBirth = GetYearOfBirth(data.TDL_PATIENT_DOB);
                switch (key)
                {
                    case CallPatientCFG.FORMAT_KEY__ROOM_NAME:
                        if (!String.IsNullOrEmpty(roomName)) Inventec.Speech.SpeechPlayer.SpeakSingle(roomName);
                        break;
                    case CallPatientCFG.FORMAT_KEY__ROOM_ADDRESS:
                        if (!String.IsNullOrEmpty(roomAddress)) Inventec.Speech.SpeechPlayer.SpeakSingle(roomAddress);
                        break;
                    case CallPatientCFG.FORMAT_KEY__PATIENT_NAME:
                        Inventec.Speech.SpeechPlayer.Speak(patientName);
                        break;
                    case CallPatientCFG.FORMAT_KEY__YOB:
                        if (yearOfBirth != null) Inventec.Speech.SpeechPlayer.Speak(Int64.Parse(yearOfBirth));
                        break;
                    case CallPatientCFG.FORMAT_KEY__NUM_ORDER:
                        if (data.NUM_ORDER.HasValue) Inventec.Speech.SpeechPlayer.Speak(data.NUM_ORDER.Value);
                        break;
                    case CallPatientCFG.FORMAT_KEY__YOB_STR:
                        if (yearOfBirth != null) Inventec.Speech.SpeechPlayer.Speak(Inventec.Common.String.Convert.CurrencyToVneseStringNoUpcase(yearOfBirth));
                        break;
                    case CallPatientCFG.FORMAT_KEY__NUM_ORDER_STR:
                        if (data.NUM_ORDER.HasValue) Inventec.Speech.SpeechPlayer.Speak(Inventec.Common.String.Convert.CurrencyToVneseStringNoUpcase(data.NUM_ORDER.Value.ToString()));
                        break;
                    case CallPatientCFG.FORMAT_KEY__ROOM_ADDRESS_SPLIT:
                        if (!String.IsNullOrEmpty(roomAddress)) Inventec.Speech.SpeechPlayer.Speak(roomAddress);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
