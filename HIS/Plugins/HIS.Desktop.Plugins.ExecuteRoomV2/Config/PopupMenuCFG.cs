using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.HisConfig;
using HIS.Desktop.LocalStorage.LocalData;
using MOS.EFMODEL.DataModels;
using System;
using System.Linq;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.Config
{
    /// <summary>
    /// Configuration keys, API paths and constants used by the right-click menu and its sub-forms
    /// (copied from HIS.Desktop.Plugins.ExecuteRoom\Config\HisConfigCFG.cs).
    /// Every value is read from the HisConfigs cache on access, so no LoadConfig call is needed.
    /// </summary>
    internal class PopupMenuCFG
    {
        private const string KEY__HAS_CONNECTION_EMR = "MOS.HAS_CONNECTION_EMR";
        private const string KEY__AUTO_DELETE_EMR_DOCUMENT_WHEN_EDIT_REQ = "HIS.Desktop.Plugins.ServiceReqList.AutoDeleteEmrDocumentWhenEditReq";
        private const string KEY__UNFINISH_UNSTART_PERMISSION_MODE = "MOS.HIS_SERVICE_REQ.CLS.UNFINISH_UNSTART_PERMISSION_MODE";
        private const string KEY__SET_PRIMARY_PATIENT_TYPE = "MOS.HIS_SERE_SERV.IS_SET_PRIMARY_PATIENT_TYPE";
        private const string KEY__SERVICE_HAS_PAYMENT_LIMIT_BHYT = "HIS.Desktop.Plugins.AssignService.ServiceHasPaymentLimitBHYT";
        private const string KEY__PATIENT_TYPE_CODE__BHYT = "MOS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.BHYT";
        private const string KEY__PATIENT_TYPE_CODE__VP = "MOS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.HOSPITAL_FEE";
        private const string KEY__AI_CONNECTION_INFO = "HIS.Desktop.AI.ConnectionInfo";

        /// <summary>Value "2" of UnfinishUnstartPermissionMode: only granted accounts may unfinish/unstart subclinical requests.</summary>
        internal const string UNFINISH_UNSTART_PERMISSION_MODE__GRANTED_ONLY = "2";
        /// <summary>Print type code of the outpatient medical record.</summary>
        internal const string PRINT_TYPE_CODE__MPS000174 = "Mps000174";
        /// <summary>HIS_SERVICE_REQ.PRESCRIPTION_TYPE_ID of a subclinical prescription.</summary>
        internal const long PRESCRIPTION_TYPE_ID__CLS = 3;
        /// <summary>V_HIS_SPECIALIST_EXAM.INVITE_TYPE of a consultation invitation.</summary>
        internal const short INVITE_TYPE__CONSULTATION = 2;
        /// <summary>Value of a flag column (IS_ADMIN, IS_EXAM, ...) that is set.</summary>
        internal const short FLAG__TRUE = 1;
        /// <summary>V_HIS_SPECIALIST_EXAM.IS_APPROVAL of a finished invitation.</summary>
        internal const short IS_APPROVAL__TRUE = 1;

        internal const string URI__SERVICE_REQ_GET_VIEW = "api/HisServiceReq/GetView";
        internal const string URI__SERVICE_REQ_GET = "api/HisServiceReq/Get";
        internal const string URI__SERE_SERV_GET = "api/HisSereServ/Get";
        internal const string URI__SERE_SERV_GET_VIEW = "api/HisSereServ/GetView";
        internal const string URI__SPECIALIST_EXAM_GET_VIEW = "api/HisSpecialistExam/GetView";
        internal const string URI__EMPLOYEE_GET = "api/HisEmployee/Get";
        internal const string URI__EXP_MEST_GET = "api/HisExpMest/Get";
        internal const string URI__EXP_MEST_MEDICINE_GET_VIEW = "api/HisExpMestMedicine/GetView";
        internal const string URI__PATIENT_GET_VIEW = "api/HisPatient/GetView";
        internal const string URI__PATIENT_TYPE_ALTER_GET_VIEW = "api/HisPatientTypeAlter/GetView";
        internal const string URI__DEPARTMENT_TRAN_GET_VIEW = "api/HisDepartmentTran/GetView";
        internal const string URI__DHST_GET = "api/HisDHST/Get";
        internal const string URI__EMR_DOCUMENT_GET = "api/EmrDocument/Get";
        internal const string URI__EMR_DOCUMENT_GET_VIEW = "api/EmrDocument/GetView";
        internal const string URI__EMR_DOCUMENT_DELETE = "api/EmrDocument/Delete";
        internal const string URI__EMR_VERSION_GET = "api/EmrVersion/Get";

        internal static bool IsHasConnectionEmr
        {
            get { return GetValue(KEY__HAS_CONNECTION_EMR) == GlobalVariables.CommonStringTrue; }
        }

        internal static string AutoDeleteEmrDocumentWhenEditReq
        {
            get { return GetValue(KEY__AUTO_DELETE_EMR_DOCUMENT_WHEN_EDIT_REQ); }
        }

        internal static string UnfinishUnstartPermissionMode
        {
            get { return GetValue(KEY__UNFINISH_UNSTART_PERMISSION_MODE); }
        }

        internal static string IsSetPrimaryPatientType
        {
            get { return GetValue(KEY__SET_PRIMARY_PATIENT_TYPE); }
        }

        internal static string ServiceHasPaymentLimitBHYT
        {
            get { return GetValue(KEY__SERVICE_HAS_PAYMENT_LIMIT_BHYT) ?? ""; }
        }

        internal static string AiConnectionInfo
        {
            get { return GetValue(KEY__AI_CONNECTION_INFO); }
        }

        internal static long PatientTypeId__BHYT
        {
            get { return GetPatientTypeIdByCode(GetValue(KEY__PATIENT_TYPE_CODE__BHYT)); }
        }

        internal static long PatientTypeId__VP
        {
            get { return GetPatientTypeIdByCode(GetValue(KEY__PATIENT_TYPE_CODE__VP)); }
        }

        private static long GetPatientTypeIdByCode(string code)
        {
            try
            {
                HIS_PATIENT_TYPE patientType = BackendDataWorker.Get<HIS_PATIENT_TYPE>().FirstOrDefault(o => o.PATIENT_TYPE_CODE == code);
                return patientType != null ? patientType.ID : 0;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return 0;
        }

        private static string GetValue(string key)
        {
            try
            {
                return HisConfigs.Get<string>(key);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return null;
        }
    }
}
