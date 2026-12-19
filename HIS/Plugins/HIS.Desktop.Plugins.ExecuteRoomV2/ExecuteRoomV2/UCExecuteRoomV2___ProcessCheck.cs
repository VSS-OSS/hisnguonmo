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
using DevExpress.XtraEditors;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.HisConfig;
using HIS.Desktop.Plugins.ExecuteRoomV2.Resources;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Checks done before a service request is started and its execute module is opened.
    /// Copied from HIS.Desktop.Plugins.ExecuteRoom\UCExecuteRoom___Load.cs (LoadModuleExecuteService_ActionAsync).
    /// Every check returns false when the processing must stop.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private const string OPTION__ONE = "1";
        private const string OPTION__TWO = "2";
        private const string HIS_SERVICE_REQ_CHECK_SERE_TIMES = "api/HisServiceReq/CheckSereTimes";
        private const string HIS_SERVICE_REQ_CHECK_ASSIGN_SIMULTANEITY = "api/HisServiceReq/CheckAssignSimultaneity";

        /// <summary>Show the note of the service request, when it has one.</summary>
        private void ShowServiceReqNote(L_HIS_SERVICE_REQ serviceReqInput)
        {
            try
            {
                if (!String.IsNullOrEmpty(serviceReqInput.NOTE))
                {
                    XtraMessageBox.Show(serviceReqInput.NOTE, GetProcessMessageCaption());
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Configuration StartTimeMustBeGreaterThanInstructionTime:
        /// "1" blocks every request whose instruction time is in the future, "2" blocks examination requests only.
        /// A patient registered by the app can be examined early when the configuration allows it.
        /// </summary>
        private bool CheckInstructionTimeBeforeStart(L_HIS_SERVICE_REQ serviceReqInput)
        {
            try
            {
                long dtNow = (long)Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
                string option = HisConfigCFG.StartTimeMustBeGreaterThanInstructionTime;

                bool blockByInstructionTime =
                    (option == OPTION__ONE && dtNow < serviceReqInput.INTRUCTION_TIME)
                    || (option == OPTION__TWO
                        && serviceReqInput.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH
                        && dtNow < serviceReqInput.INTRUCTION_TIME);

                if (!blockByInstructionTime) return true;

                if (HisConfigCFG.AllowEarlyExamForAppAppointment && serviceReqInput.IS_REGISTER_BY_APP == 1)
                {
                    DateTime? appointmentTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(serviceReqInput.INTRUCTION_TIME);
                    int minutesEarly = appointmentTime.HasValue
                        ? (int)Math.Round((appointmentTime.Value - DateTime.Now).TotalMinutes)
                        : 0;
                    string confirmMessage = String.Format(
                        ResourceMessage.XacNhanKhamSomLichHenApp,
                        Inventec.Common.DateTime.Convert.TimeNumberToTimeString(serviceReqInput.INTRUCTION_TIME),
                        minutesEarly);
                    // Same as the source screen: the answer is asked but does not stop the processing.
                    XtraMessageBox.Show(confirmMessage, GetProcessMessageCaption(), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    return true;
                }

                MessageBox.Show(ResourceMessage.ThoiGianBatDauKhongDuocNhoHonThoiGianYLenh, GetProcessMessageCaption());
                return false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// A request of today that is not started: warn (WarningOverExam = 1) or block (= 2)
        /// when the daily limit of the desk or of the employee is reached.
        /// </summary>
        private bool CheckRequestLimitBeforeStart(L_HIS_SERVICE_REQ serviceReqInput)
        {
            try
            {
                long dtFrom = Inventec.Common.TypeConvert.Parse.ToInt64(DateTime.Now.ToString("yyyyMMdd") + "000000");
                long dtTo = Inventec.Common.TypeConvert.Parse.ToInt64(DateTime.Now.ToString("yyyyMMdd") + "232359");
                if (serviceReqInput.INTRUCTION_TIME < dtFrom || serviceReqInput.INTRUCTION_TIME > dtTo) return true;

                bool isByDesk = HisConfigCFG.RequestLimitWarningOption == OPTION__TWO;
                bool isOverLimit = isByDesk ? IsOverServiceReqLimitByDesk() : IsOverServiceReqLimitByEmployee(serviceReqInput);

                if (serviceReqInput.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL || !isOverLimit) return true;

                string warningOverExam = HisConfigs.Get<string>(HisConfigCFG.WarningOverExam);
                V_HIS_EXECUTE_ROOM executeRoom = GetWorkingExecuteRoom();
                bool isExamRoom = executeRoom != null && executeRoom.IS_EXAM == 1;
                bool isBhyt = serviceReqInput.TDL_PATIENT_TYPE_ID == HisConfigCFG.PatientTypeId__BHYT;
                long deskCount = this.desk != null && this.desk.MAX_REQ_PER_DAY.HasValue ? this.desk.MAX_REQ_PER_DAY.Value : 0;

                if (warningOverExam == OPTION__ONE)
                {
                    string warning = "";
                    if (isByDesk)
                    {
                        if (this.desk != null && isBhyt)
                        {
                            warning = String.Format(ResourceMessage.BanDaKhamQuaSoBenhNhanBanCoMuonTiepTuc, deskCount);
                        }
                    }
                    else if (this.employee != null && this.employee.MAX_SERVICE_REQ_PER_DAY.HasValue)
                    {
                        warning = ResourceMessage.DaKhamDuSoLuongBNChoPhepTrongNgay;
                    }
                    else
                    {
                        warning = ResourceMessage.DaKhamDuSoLuongBNBHYTChoPhepTrongNgay;
                    }

                    if (!String.IsNullOrWhiteSpace(warning)
                        && MessageBox.Show(warning, GetProcessMessageCaption(), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                    {
                        return false;
                    }
                }

                if (warningOverExam == OPTION__TWO)
                {
                    string warning = "";
                    if (isByDesk)
                    {
                        if (this.desk != null && isBhyt)
                        {
                            warning = String.Format(ResourceMessage.BanDaKhamQuaSoBenhNhanTrongNgay, deskCount);
                        }
                    }
                    else if (this.employee != null && this.employee.MAX_SERVICE_REQ_PER_DAY.HasValue)
                    {
                        warning = String.Format(ResourceMessage.BanDaXuLyQuaSoYeuCauTrongNgay, this.employee.MAX_SERVICE_REQ_PER_DAY);
                    }
                    else if (this.employee != null
                        && (!isExamRoom || serviceReqInput.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH))
                    {
                        warning = String.Format(ResourceMessage.BanDaXuLyQuaSoYeuCauBhytTrongNgay, this.employee.MAX_BHYT_SERVICE_REQ_PER_DAY);
                    }

                    if (!String.IsNullOrWhiteSpace(warning))
                    {
                        MessageBox.Show(warning, GetProcessMessageCaption(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Configuration MustHavePresBeforeExecuteWithDiagnosticImgServiceReq = 1:
        /// every diagnostic imaging service of the request must have a film number.
        /// The services of the treatment are returned for the examination module.
        /// </summary>
        private bool CheckFilmBeforeExecute(L_HIS_SERVICE_REQ serviceReqInput, ref List<HIS_SERE_SERV> sereServCurrentTreatment)
        {
            try
            {
                if (HisConfigs.Get<string>(HisConfigCFG.LockExecuteCFG) != OPTION__ONE
                    || serviceReqInput.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__CDHA)
                {
                    return true;
                }

                HisSereServFilter sereServFilter = new HisSereServFilter();
                sereServFilter.ORDER_FIELD = "SERVICE_NUM_ORDER";
                sereServFilter.ORDER_DIRECTION = "DESC";
                sereServFilter.TREATMENT_ID = serviceReqInput.TREATMENT_ID;
                sereServFilter.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                sereServCurrentTreatment = new BackendAdapter(new CommonParam())
                    .Get<List<HIS_SERE_SERV>>(ExecuteRoomV2UriStore.HIS_SERE_SERV_GET, ApiConsumers.MosConsumer, sereServFilter, null);

                List<HIS_SERE_SERV> sereServInServiceReqs = sereServCurrentTreatment != null
                    ? sereServCurrentTreatment.Where(o => o.SERVICE_REQ_ID == serviceReqInput.ID
                        && o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__CDHA).ToList()
                    : new List<HIS_SERE_SERV>();
                if (sereServInServiceReqs.Count == 0) return true;

                HisSereServExtFilter sereServExtFilter = new HisSereServExtFilter();
                sereServExtFilter.SERE_SERV_IDs = sereServInServiceReqs.Select(o => o.ID).ToList();
                sereServExtFilter.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                List<HIS_SERE_SERV_EXT> sereServExts = new BackendAdapter(new CommonParam())
                    .Get<List<HIS_SERE_SERV_EXT>>(ExecuteRoomV2UriStore.HIS_SERE_SERV_EXT_GET, ApiConsumers.MosConsumer, sereServExtFilter, null);

                HashSet<long> sereServIdHasFilms = new HashSet<long>(
                    (sereServExts ?? new List<HIS_SERE_SERV_EXT>()).Where(o => (o.NUMBER_OF_FILM ?? 0) > 0).Select(o => o.SERE_SERV_ID));
                List<string> serviceNames = sereServInServiceReqs.Where(o => !sereServIdHasFilms.Contains(o.ID)).Select(o => o.TDL_SERVICE_NAME).ToList();

                if (serviceNames.Count > 0)
                {
                    XtraMessageBox.Show(String.Format(ResourceMessage.DichVuChuaKeThuocVatTu, String.Join(",", serviceNames)));
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Examination request not started: the executor must not process two services at the same time
        /// (MOS.HIS_SERVICE_REQ.ASSIGN_SERVICE_SIMULTANEITY_OPTION: 1 blocks, 2 asks).
        /// </summary>
        private bool CheckServiceSimultaneity(L_HIS_SERVICE_REQ serviceReqInput)
        {
            try
            {
                string option = HisConfigCFG.ServiceSimultaneity;
                if (HisConfigCFG.IsEnableEditStartTime
                    || (option != OPTION__ONE && option != OPTION__TWO)
                    || serviceReqInput.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL
                    || serviceReqInput.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH)
                {
                    return true;
                }

                CommonParam param = new CommonParam();
                HisServiceReqCheckSereTimesSDO sdo = new HisServiceReqCheckSereTimesSDO();
                sdo.TreatmentId = serviceReqInput.TREATMENT_ID;
                sdo.Loginnames = new List<string> { Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginName() };
                sdo.SereTimes = new List<long> { long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss")) };

                bool isValid = new BackendAdapter(param).Post<bool>(HIS_SERVICE_REQ_CHECK_SERE_TIMES, ApiConsumers.MosConsumer, sdo, param);
                return ConfirmSimultaneityResult(option, isValid, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Examination request not started: the executor must not be assigning at the same time
        /// (MOS.HIS_SERVICE_REQ.ASSIGN_SIMULTANEITY_OPTION: 1 blocks, 2 asks).
        /// </summary>
        private bool CheckAssignSimultaneity(L_HIS_SERVICE_REQ serviceReqInput)
        {
            try
            {
                string option = HisConfigCFG.Simultaneity;
                if (HisConfigCFG.IsEnableEditStartTime
                    || (option != OPTION__ONE && option != OPTION__TWO)
                    || serviceReqInput.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL
                    || serviceReqInput.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH)
                {
                    return true;
                }

                CommonParam param = new CommonParam();
                HisServiceReqCheckAssignSimultaneityCheckInfosSDO checkInfo = new HisServiceReqCheckAssignSimultaneityCheckInfosSDO();
                checkInfo.LoginName = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginName();
                checkInfo.CheckTimes = new List<long> { long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss")) };
                HisServiceReqCheckAssignSimultaneitySDO sdo = new HisServiceReqCheckAssignSimultaneitySDO();
                sdo.TreatmentId = serviceReqInput.TREATMENT_ID;
                sdo.CheckInfos = new List<HisServiceReqCheckAssignSimultaneityCheckInfosSDO> { checkInfo };

                bool isValid = new BackendAdapter(param).Post<bool>(HIS_SERVICE_REQ_CHECK_ASSIGN_SIMULTANEITY, ApiConsumers.MosConsumer, sdo, param);
                return ConfirmSimultaneityResult(option, isValid, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>Option 1: show the message and stop. Option 2: ask to continue.</summary>
        private bool ConfirmSimultaneityResult(string option, bool isValid, CommonParam param)
        {
            try
            {
                if (isValid) return true;

                if (option == OPTION__ONE)
                {
                    MessageManager.Show(param, isValid);
                    return false;
                }

                return XtraMessageBox.Show(
                    String.Format(ResourceMessage.BanCoMuonTiepTuc, param.GetMessage()),
                    GetProcessMessageCaption(),
                    MessageBoxButtons.YesNo) == DialogResult.Yes;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }

        private const string HIS_EXECUTE_ROOM_GET = "api/HisExecuteRoom/Get";
        private const string HIS_EXECUTE_ROOM_GET_VIEW = "api/HisExecuteRoom/GetView";
        /// <summary>Execute room of the working room read once by GetWorkingExecuteRoom().</summary>
        private V_HIS_EXECUTE_ROOM workingExecuteRoom = null;
        private bool isWorkingExecuteRoomLoaded = false;

        /// <summary>
        /// Execute room record of the working room, null when the room is not an execute room.
        /// From the V_HIS_EXECUTE_ROOM cache when it is already loaded, else asked by ROOM_ID
        /// (api/HisExecuteRoom/Get, then api/HisExecuteRoom/GetView by ID) instead of the whole table. Read once per screen.
        /// </summary>
        private V_HIS_EXECUTE_ROOM GetWorkingExecuteRoom()
        {
            try
            {
                if (isWorkingExecuteRoomLoaded) return workingExecuteRoom;
                long roomId = GetRoomId();
                if (BackendDataWorker.IsExistsKey<V_HIS_EXECUTE_ROOM>())
                {
                    workingExecuteRoom = BackendDataWorker.Get<V_HIS_EXECUTE_ROOM>().FirstOrDefault(o => o.ROOM_ID == roomId);
                    isWorkingExecuteRoomLoaded = true;
                    return workingExecuteRoom;
                }

                HisExecuteRoomFilter filter = new HisExecuteRoomFilter();
                filter.ROOM_ID = roomId;
                List<HIS_EXECUTE_ROOM> executeRooms = new BackendAdapter(new CommonParam()).Get<List<HIS_EXECUTE_ROOM>>(HIS_EXECUTE_ROOM_GET, ApiConsumers.MosConsumer, filter, null);
                // a failed call (null) is asked again next time
                if (executeRooms == null) return null;
                HIS_EXECUTE_ROOM executeRoom = executeRooms.FirstOrDefault(o => o.ROOM_ID == roomId);
                if (executeRoom == null)
                {
                    workingExecuteRoom = null;
                    isWorkingExecuteRoomLoaded = true;
                    return null;
                }

                HisExecuteRoomViewFilter viewFilter = new HisExecuteRoomViewFilter();
                viewFilter.ID = executeRoom.ID;
                List<V_HIS_EXECUTE_ROOM> views = new BackendAdapter(new CommonParam()).Get<List<V_HIS_EXECUTE_ROOM>>(HIS_EXECUTE_ROOM_GET_VIEW, ApiConsumers.MosConsumer, viewFilter, null);
                if (views == null) return null;
                workingExecuteRoom = views.FirstOrDefault(o => o.ROOM_ID == roomId);
                isWorkingExecuteRoomLoaded = true;
                return workingExecuteRoom;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// True when processing one more request passes the daily limit of the employee.
        /// Uses the count loaded by LoadServiceReqCount().
        /// </summary>
        private bool IsOverServiceReqLimitByEmployee(L_HIS_SERVICE_REQ serviceReq)
        {
            bool result = false;
            try
            {
                this.employee = GetLoginEmployee();
                if (this.employee == null || this.employee.ID <= 0 || serviceReq == null) return result;

                V_HIS_EXECUTE_ROOM executeRoom = GetWorkingExecuteRoom();
                bool isExamRoom = executeRoom != null && executeRoom.IS_EXAM == 1;
                bool isExamReq = serviceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH;
                bool hasBhytLimit = this.employee.MAX_BHYT_SERVICE_REQ_PER_DAY.HasValue;

                if (hasBhytLimit && serviceReq.TDL_PATIENT_TYPE_ID != HisConfigCFG.PatientTypeId__BHYT) return result;
                if (hasBhytLimit && isExamRoom && !isExamReq) return result;
                if ((this.employee.IS_SERVICE_REQ_EXAM == 1 || isExamRoom) && !isExamReq) return result;

                if (hasBhytLimit)
                {
                    result = this.serviceReqCount + 1 > this.employee.MAX_BHYT_SERVICE_REQ_PER_DAY;
                }
                else if (this.employee.MAX_SERVICE_REQ_PER_DAY.HasValue)
                {
                    result = this.serviceReqCount + 1 > this.employee.MAX_SERVICE_REQ_PER_DAY;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        /// <summary>
        /// True when processing one more request passes the daily limit of the working desk.
        /// Uses the count loaded by LoadServiceReqCount().
        /// </summary>
        private bool IsOverServiceReqLimitByDesk()
        {
            bool result = false;
            try
            {
                HIS_DESK workingDesk = GetWorkingDesk();
                if (workingDesk == null || workingDesk.ID <= 0) return result;

                if (workingDesk.MAX_REQ_PER_DAY.HasValue)
                {
                    result = this.serviceReqCount + 1 > workingDesk.MAX_REQ_PER_DAY;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        /// <summary>Desk chosen for the working room at login, null when there is none.</summary>
        private HIS_DESK GetWorkingDesk()
        {
            try
            {
                long roomId = GetRoomId();
                var workPlace = HIS.Desktop.LocalStorage.LocalData.WorkPlace.WorkPlaceSDO.FirstOrDefault(o => o.RoomId == roomId);
                List<HIS_DESK> desks = BackendDataWorker.Get<HIS_DESK>();
                if (workPlace == null || desks == null) return null;
                return desks.FirstOrDefault(o => o.ID == workPlace.DeskId);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }
    }
}
