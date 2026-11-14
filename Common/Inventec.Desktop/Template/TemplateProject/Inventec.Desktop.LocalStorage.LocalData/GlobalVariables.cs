using System;
using System.Collections.Generic;
using System.Configuration;

namespace Inventec.Desktop.LocalStorage.LocalData
{
    public class GlobalVariables
    {
        public static readonly string APPLICATION_CODE = ConfigurationManager.AppSettings["Inventec.Desktop.ApplicationCode"];//Ma ung dung khai bao tren aaa

        private static object syncRoot = new Object();

        public const int ActionAdd = 1;//1 -> Add
        public const int ActionEdit = 2;//2 -> Edit
        public const int ActionView = 3;//3 -> View
        public const int ActionViewForEdit = 4;//4 -> View for edit

        public static string TemnplatePathFolder = "PrintTemplate";
        public static bool isLogouter = false;
        public static bool IsLostToken = false;
        public static string CurrentTabPage { get; set; }
        public static int SelectedTabPageIndex { get; set; }
        public static string ChooseRoomMultiChoseByCode { get; set; }
        public static List<Inventec.Desktop.Common.Modules.Module> currentModules { get; set; }
        public static List<Inventec.Desktop.Common.Modules.Module> currentModuleRaws { get; set; }
        static Inventec.Desktop.Common.Modules.Module currentModule { get; set; }
        public static Inventec.Desktop.Common.Modules.Module CurrentModule
        {
            get
            {
                lock (syncRoot)
                    return currentModule;
            }
            set
            {
                lock (syncRoot)
                    currentModule = value;
            }
        }
        static long currentRoomType { get; set; }
        public static long CurrentRoomType
        {
            get
            {
                lock (syncRoot)
                    return currentRoomType;
            }
            set
            {
                lock (syncRoot)
                    currentRoomType = value;
            }
        }
        public static long NumPageSize { get; set; }
        public static long ExamServiceRequestRequestByRoomAutoLoadTimer { get; set; }//Thời gian tải lại danh sách yêu cầu xử lý dịch vụ                     
        public static string IsUseRoomCounter { get; set; }
        public static long PrintFullTemplate { get; set; }
        public static long ChonManHinhGoiBenhNhan { get; set; }
        public static long HAS_PRIORITY = 1;
        public static string PatientTypeCodeDefault { get; set; }
        public static string IsNotRequireFee { get; set; }
        public static long AlertExpriedTimeHeinCardBhyt { get; set; }
        public static long CheDoTuDongFillDuLieuDiaChiGhiTrenTheVaoODiaChiBenhNhanHayKhong { get; set; }
        public static long CheDoHienThiNoiLamViecManHinhDangKyTiepDon { get; set; }
        //public static ExeTreatmentCommonInfoADOCombo.ModuleType? ExaminationModuleType { get; set; }
        //public static ExeTreatmentCommonInfoADOCombo HisTreatmentProcessing { get; set; }
        //public static ExeTreatmentCommonLogADO HisTreatmentLog { get; set; }
        //public static List<MOS.EFMODEL.DataModels.HIS_EMERGENCY_WTIME> ListEmergency = new List<MOS.EFMODEL.DataModels.HIS_EMERGENCY_WTIME>();
        //public static MOS.EFMODEL.DataModels.V_HIS_PATIENT currentPatientInRegisterForm { get; set; }
        //public static List<MOS.EFMODEL.DataModels.V_HIS_ROOM_COUNTER> RoomCounters = new List<MOS.EFMODEL.DataModels.V_HIS_ROOM_COUNTER>();
        //public static List<MOS.EFMODEL.DataModels.V_HIS_TEST_INDEX> ListTestIndex = new List<MOS.EFMODEL.DataModels.V_HIS_TEST_INDEX>();
        //public static List<MOS.EFMODEL.DataModels.V_HIS_TEST_INDEX_RANGE> ListTestIndexRange = new List<MOS.EFMODEL.DataModels.V_HIS_TEST_INDEX_RANGE>();
        //public static List<MOS.EFMODEL.DataModels.HIS_DEPARTMENT> ListDepartment = new List<MOS.EFMODEL.DataModels.HIS_DEPARTMENT>();
        public static string DIALOG_FILTER_STRING = "Image files (*.jpg, *.jpeg, *.jpe, *.jfif, *.png) | *.jpg; *.jpeg; *.jpe; *.jfif; *.png";
        public static long CheDoInChoCacChucNangTrongPhanMem { get; set; }
        public static string UserDelegateLoginName { get; set; }

    }
}
