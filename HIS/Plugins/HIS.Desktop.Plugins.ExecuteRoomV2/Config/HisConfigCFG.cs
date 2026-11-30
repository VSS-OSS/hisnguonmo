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
using HIS.Desktop.LocalStorage.HisConfig;
using HIS.Desktop.LocalStorage.LocalData;
using MOS.EFMODEL.DataModels;
using System;
using System.Linq;

namespace HIS.Desktop.Plugins.ExecuteRoomV2
{
    /// <summary>
    /// Configuration keys used by the screen (copied from HIS.Desktop.Plugins.ExecuteRoom\Config\HisConfigCFG.cs,
    /// only the keys in use). Every value is read from the HisConfigs cache when it is asked for,
    /// so no LoadConfig() call is required before the first use.
    /// </summary>
    internal class HisConfigCFG
    {
        private const string CONFIG_KEY__ASSIGN_SIMULTANEITY_OPTION = "MOS.HIS_SERVICE_REQ.ASSIGN_SIMULTANEITY_OPTION";
        private const string CONFIG_KEY__ASSIGN_SERVICE_SIMULTANEITY_OPTION = "MOS.HIS_SERVICE_REQ.ASSIGN_SERVICE_SIMULTANEITY_OPTION";
        private const string CONFIG_KEY__IS_ENABLE_EDIT_START_TIME = "HIS.Desktop.Plugins.ExamServiceReqExecute.IsEnableEditStartTime";
        private const string CONFIG_KEY__SEND_TO_EXT_WHEN_START = "HIS.Desktop.Plugins.ExecuteRoom.SendToExtWhenStartOption";
        private const string CONFIG_KEY__PATIENT_TYPE_CODE__BHYT = "MOS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.BHYT";
        private const string CONFIG_KEY__PATIENT_TYPE_CODE__VP = "MOS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.HOSPITAL_FEE";
        private const string CONFIG_KEY__KEEP_CAMERA_CONNECTION = "HIS.Desktop.Plugins.ServiceExecute.IsKeepCameraConnectionOnSwitchPatient";
        private const string CONFIG_KEY__REQUEST_LIMIT_WARNING_OPTION = "HIS.Desktop.Plugins.ExecuteRoom.RequestLimitWarningOption";
        private const string CONFIG_KEY__HIS_SERE_SERV__SET_PRIMARY = "MOS.HIS_SERE_SERV.IS_SET_PRIMARY_PATIENT_TYPE";
        private const string CONFIG_KEY__SERVICE_HAS_PAYMENT_LIMIT_BHYT = "HIS.Desktop.Plugins.AssignService.ServiceHasPaymentLimitBHYT";
        private const string CONFIG_KEY__START_TIME_MUST_BE_GREATER_THAN_INSTRUCTION_TIME = "HIS.Desktop.Plugins.StartTimeMustBeGreaterThanInstructionTime";
        private const string CONFIG_KEY__SIGN_WARNING_OPTION = "HIS.Desktop.Plugins.ExecuteServiceReq.SignWarningOption";
        private const string CONFIG_KEY__UNFINISH_UNSTART_PERMISSION_MODE = "MOS.HIS_SERVICE_REQ.CLS.UNFINISH_UNSTART_PERMISSION_MODE";
        private const string CONFIG_KEY__DISABLE_PART_EXAM_BY_EXECUTOR = "HIS.Desktop.Plugins.ExamServiceReqExecute.DisablePartExamByExecutor";
        private const string CONFIG_KEY__AUTO_FINISH_AFTER_UNFINISH = "HIS.HIS_SERVICE_REQ.EXAM.AUTO_FINISH_AFTER_UNFINISH";
        private const string CONFIG_KEY__IS_USING_EXECUTE_ROOM_PAYMENT = "MOS.EPAYMENT.IS_USING_EXECUTE_ROOM_PAYMENT";
        private const string CONFIG_KEY__HAS_CONNECTION_EMR = "MOS.HAS_CONNECTION_EMR";
        /// <summary>"1": a result opens only for a finished request; "2": as "1" for tests only; other values: always.</summary>
        private const string CONFIG_KEY__SHOW_RESULT_WHEN_REQ_COMPLETE = "HIS.Desktop.Plugins.ContentSubclinical.ShowResultWhenReqComplete";
        private const string CONFIG_KEY__MUST_SIGN_BEFORE_START = "HIS.Desktop.Plugins.ExecuteRoom.MustSignBeforeStart";
        private const string CONFIG_KEY__ALLOW_EARLY_EXAM_FOR_APP_APPOINTMENT = "HIS.Desktop.Plugins.ExecuteRoom.AllowEarlyExamForAppAppointment";
        private const string CONFIG_KEY__PATIENT_TYPE_CODE__KSK = "MOS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.KSK";
        private const string CONFIG_KEY__IS_CHECK_HEIN_CARD = "HIS.Desktop.Plugins.ExamServiceReqExecute.IsCheckHeinCard";
        private const string CONFIG_KEY__EMERGENCY_CLASSIFY = "MOS.HIS_TREATMENT.EMERGENCY_CLASSIFY";
        private const string CONFIG_KEY__MUST_BE_APPROVED_BEFORE_PROCESS_SURGERY = "MUST_BE_APPROVED_BEFORE_PROCESS_SURGERY";
        private const string CONFIG_KEY__MAX_TIME_AUTO_RELOAD = "HIS.EXECUTE_ROOM.MAX_TIME_AUTO_RELOAD";
        private const string CONFIG_KEY__FILTER_BY_PARENT_SERVICE = "HIS.Desktop.Plugins.ExecuteRoom.FilterByParentService";
        /// <summary>
        /// "1": a reserved request (USE_TIME) is listed on its use date, only for requests made after the last change of this key;
        /// "2": every reserved request is listed on its use date; other values: listed on its instruction date.
        /// </summary>
        internal const string CONFIG_KEY__MOVING_TO_EXECUTE_ROOM_BY_USE_TIME = "MOS.HIS_SERVICE_REQ.IS_MOVING_TO_EXECUTE_ROOM_BY_USE_TIME";
        private const string MOVING_TO_EXECUTE_ROOM_BY_USE_TIME__FROM_CONFIG_MODIFY_TIME = "1";
        private const string MOVING_TO_EXECUTE_ROOM_BY_USE_TIME__ALL = "2";

        /// <summary>"1": a diagnostic imaging request can only be processed when every service has a film number.</summary>
        internal const string LockExecuteCFG = "HIS.Desktop.Plugins.ServiceExecute.MustHavePresBeforeExecuteWithDiagnosticImgServiceReq";
        /// <summary>"1": ask before processing over the daily limit; "2": block.</summary>
        internal const string WarningOverExam = "HIS.Desktop.WarningOverExam";
        /// <summary>1: show "count/limit"; 2: count the finished examination treatments of the day.</summary>
        internal const string NUMBER_EXAM_BHYT_IN_DAY = "HIS.Desktop.Plugins.ExecuteRoom.NumberExamBhytInDay";

        private static long? patientTypeIdBhyt;
        private static long? patientTypeIdVp;
        private static long? patientTypeIdKsk;

        internal static string Simultaneity { get { return GetValue(CONFIG_KEY__ASSIGN_SIMULTANEITY_OPTION); } }
        internal static string ServiceSimultaneity { get { return GetValue(CONFIG_KEY__ASSIGN_SERVICE_SIMULTANEITY_OPTION); } }
        internal static bool IsEnableEditStartTime { get { return GetValue(CONFIG_KEY__IS_ENABLE_EDIT_START_TIME) == GlobalVariables.CommonStringTrue; } }
        internal static string SendToExtWhenStart { get { return GetValue(CONFIG_KEY__SEND_TO_EXT_WHEN_START); } }
        internal static bool IsKeepCameraConnectionOnSwitchPatient { get { return GetValue(CONFIG_KEY__KEEP_CAMERA_CONNECTION) == GlobalVariables.CommonStringTrue; } }
        internal static string RequestLimitWarningOption { get { return GetValue(CONFIG_KEY__REQUEST_LIMIT_WARNING_OPTION); } }
        internal static string IsSetPrimaryPatientType { get { return GetValue(CONFIG_KEY__HIS_SERE_SERV__SET_PRIMARY); } }
        internal static string ServiceHasPaymentLimitBHYT { get { return GetValue(CONFIG_KEY__SERVICE_HAS_PAYMENT_LIMIT_BHYT); } }
        internal static string StartTimeMustBeGreaterThanInstructionTime { get { return GetValue(CONFIG_KEY__START_TIME_MUST_BE_GREATER_THAN_INSTRUCTION_TIME); } }
        internal static string SignWarningOption { get { return GetValue(CONFIG_KEY__SIGN_WARNING_OPTION); } }
        /// <summary>"2": only an administrator or an employee with ALLOW_UNFINISH_UNSTART_SEREREQ can unstart/unfinish a paraclinical request.</summary>
        internal static string UnfinishUnstartPermissionMode { get { return GetValue(CONFIG_KEY__UNFINISH_UNSTART_PERMISSION_MODE); } }
        internal static bool isDisablePartExamByExecutor { get { return GetValue(CONFIG_KEY__DISABLE_PART_EXAM_BY_EXECUTOR) == GlobalVariables.CommonStringTrue; } }
        internal static string AutoFinishAfterUnfinish { get { return GetValue(CONFIG_KEY__AUTO_FINISH_AFTER_UNFINISH); } }
        internal static bool IsUsingExecuteRoomPayment { get { return GetValue(CONFIG_KEY__IS_USING_EXECUTE_ROOM_PAYMENT) == GlobalVariables.CommonStringTrue; } }
        internal static bool IsHasConnectionEmr { get { return GetValue(CONFIG_KEY__HAS_CONNECTION_EMR) == GlobalVariables.CommonStringTrue; } }
        internal static string ShowResultWhenReqComplete { get { return GetValue(CONFIG_KEY__SHOW_RESULT_WHEN_REQ_COMPLETE); } }
        internal static string MustSignBeforeStart { get { return GetValue(CONFIG_KEY__MUST_SIGN_BEFORE_START); } }
        internal static bool AllowEarlyExamForAppAppointment { get { return GetValue(CONFIG_KEY__ALLOW_EARLY_EXAM_FOR_APP_APPOINTMENT) == GlobalVariables.CommonStringTrue; } }

        /// <summary>"1": check the health insurance card on the portal before an examination request of a previous day is started.</summary>
        internal static bool IsCheckHeinCard { get { return GetValue(CONFIG_KEY__IS_CHECK_HEIN_CARD) == GlobalVariables.CommonStringTrue; } }
        /// <summary>"1": rows are coloured by the emergency classification of the treatment.</summary>
        internal static bool IsEmergencyClassifyEnabled { get { return GetValue(CONFIG_KEY__EMERGENCY_CLASSIFY) == GlobalVariables.CommonStringTrue; } }
        /// <summary>"1": a surgery request is listed only when it is approved or is an emergency.</summary>
        internal static bool MustBeApprovedBeforeProcessSurgery { get { return GetValue(CONFIG_KEY__MUST_BE_APPROVED_BEFORE_PROCESS_SURGERY) == GlobalVariables.CommonStringTrue; } }
        /// <summary>"1": the service filter lists the parent services (groups) instead of the services of the room.</summary>
        internal static bool FilterByParentService { get { return GetValue(CONFIG_KEY__FILTER_BY_PARENT_SERVICE) == GlobalVariables.CommonStringTrue; } }
        internal static string MovingToExecuteRoomByUseTimeOption { get { return GetValue(CONFIG_KEY__MOVING_TO_EXECUTE_ROOM_BY_USE_TIME); } }
        /// <summary>Reserved requests are listed on their use date (option "1" or "2").</summary>
        internal static bool IsMovingToExecuteRoomByUseTime
        {
            get
            {
                string option = MovingToExecuteRoomByUseTimeOption;
                return option == MOVING_TO_EXECUTE_ROOM_BY_USE_TIME__FROM_CONFIG_MODIFY_TIME || option == MOVING_TO_EXECUTE_ROOM_BY_USE_TIME__ALL;
            }
        }

        /// <summary>Time between two automatic reloads of the list, in milliseconds (0: no automatic reload).</summary>
        internal static long MaxTimeAutoReload
        {
            get
            {
                long value = 0;
                string text = GetValue(CONFIG_KEY__MAX_TIME_AUTO_RELOAD);
                if (!String.IsNullOrWhiteSpace(text) && long.TryParse(text.Trim(), out value) && value > 0) return value;
                return 0;
            }
        }

        internal static string PatientTypeCode__BHYT { get { return GetValue(CONFIG_KEY__PATIENT_TYPE_CODE__BHYT); } }
        internal static string PatientTypeCode__VP { get { return GetValue(CONFIG_KEY__PATIENT_TYPE_CODE__VP); } }

        /// <summary>ID of the health insurance patient type (0 when the configuration is missing).</summary>
        internal static long PatientTypeId__BHYT
        {
            get
            {
                if (!patientTypeIdBhyt.HasValue)
                {
                    patientTypeIdBhyt = GetPatientTypeIdByCode(PatientTypeCode__BHYT);
                }
                return patientTypeIdBhyt.Value;
            }
        }

        /// <summary>ID of the hospital fee patient type (0 when the configuration is missing).</summary>
        internal static long PatientTypeId__VP
        {
            get
            {
                if (!patientTypeIdVp.HasValue)
                {
                    patientTypeIdVp = GetPatientTypeIdByCode(PatientTypeCode__VP);
                }
                return patientTypeIdVp.Value;
            }
        }

        /// <summary>ID of the health examination (KSK) patient type (0 when the configuration is missing).</summary>
        internal static long PatientTypeId__KSK
        {
            get
            {
                if (!patientTypeIdKsk.HasValue)
                {
                    patientTypeIdKsk = GetPatientTypeIdByCode(GetValue(CONFIG_KEY__PATIENT_TYPE_CODE__KSK));
                }
                return patientTypeIdKsk.Value;
            }
        }

        /// <summary>
        /// Clear the cached patient type IDs. The other values are never cached.
        /// </summary>
        internal static void LoadConfig()
        {
            try
            {
                patientTypeIdBhyt = null;
                patientTypeIdVp = null;
                patientTypeIdKsk = null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private static long GetPatientTypeIdByCode(string code)
        {
            long result = 0;
            try
            {
                if (!String.IsNullOrEmpty(code))
                {
                    HIS_PATIENT_TYPE patientType = BackendDataWorker.Get<HIS_PATIENT_TYPE>().FirstOrDefault(o => o.PATIENT_TYPE_CODE == code);
                    result = patientType != null ? patientType.ID : 0;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private static string GetValue(string code)
        {
            try
            {
                return HisConfigs.Get<string>(code);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return null;
        }
    }
}
