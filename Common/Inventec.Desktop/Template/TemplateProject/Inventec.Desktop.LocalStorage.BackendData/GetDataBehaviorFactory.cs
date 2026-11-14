using ACS.Filter;
using Inventec.Core;
using Inventec.Desktop.LocalStorage.BackendData.ADO;
using Inventec.Desktop.LocalStorage.BackendData.Get;
using MOS.Filter;
using SDA.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventec.Desktop.LocalStorage.BackendData
{
    class GetDataBehaviorFactory
    {
        internal static IGetData MakeIGetList(CommonParam param, Type type)
        {
            IGetData result = null;
            try
            {                
                if (type == typeof(ACS.EFMODEL.DataModels.ACS_USER))
                {
                    AcsUserFilter filter = new AcsUserFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.ACS_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new AcsUserGetListBehavior(param, filter);
                }
                else if (type == typeof(SDA.EFMODEL.DataModels.V_SDA_COMMUNE))
                {
                    SdaCommuneViewFilter filter = new SdaCommuneViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SDA_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new SdaCommuneGetListBehavior(param, filter);
                }
                else if (type == typeof(SDA.EFMODEL.DataModels.V_SDA_DISTRICT))
                {
                    SdaDistrictViewFilter filter = new SdaDistrictViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SDA_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new SdaDistrictGetListBehavior(param, filter);
                }
                else if (type == typeof(SDA.EFMODEL.DataModels.SDA_NATIONAL))
                {
                    SdaNationalFilter filter = new SdaNationalFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SDA_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new SdaNationalGetListBehavior(param, filter);
                }
                else if (type == typeof(SDA.EFMODEL.DataModels.SDA_GROUP))
                {
                    SdaGroupFilter filter = new SdaGroupFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SDA_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new SdaGroupGetListBehavior(param, filter);
                }
                else if (type == typeof(SDA.EFMODEL.DataModels.V_SDA_PROVINCE))
                {
                    SdaProvinceViewFilter filter = new SdaProvinceViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SDA_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new SdaProvinceGetListBehavior(param, filter);
                }
                else if (type == typeof(SDA.EFMODEL.DataModels.SDA_ETHNIC))
                {
                    SdaEthnicFilter filter = new SdaEthnicFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SDA_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new SdaEthnicGetListBehavior(param, filter);
                }
                else if (type == typeof(SAR.EFMODEL.DataModels.SAR_REPORT_TEMPLATE))
                {
                    SAR.Filter.SarReportTemplateFilter filter = new SAR.Filter.SarReportTemplateFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new SarReportTemplateGetListBehavior(param, filter);
                }
                else if (type == typeof(SAR.EFMODEL.DataModels.SAR_REPORT_TYPE))
                {
                    SAR.Filter.SarReportTypeFilter filter = new SAR.Filter.SarReportTypeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new SarReportTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(SAR.EFMODEL.DataModels.SAR_REPORT_STT))
                {
                    SAR.Filter.SarReportSttFilter filter = new SAR.Filter.SarReportSttFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new SarReportSttGetListBehavior(param, filter);
                }
                else if (type == typeof(SAR.EFMODEL.DataModels.SAR_PRINT_TYPE))
                {
                    SAR.Filter.SarPrintTypeFilter filter = new SAR.Filter.SarPrintTypeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new SarPrintTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(SAR.EFMODEL.DataModels.V_SAR_RETY_FOFI))
                {
                    SAR.Filter.SarRetyFofiViewFilter filter = new SAR.Filter.SarRetyFofiViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new SarRetyFofiGetListBehavior(param, filter);
                }
                else if (type == typeof(SAR.EFMODEL.DataModels.SAR_FORM_FIELD))
                {
                    SAR.Filter.SarFormFieldFilter filter = new SAR.Filter.SarFormFieldFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new SarFormFieldGetListBehavior(param, filter);
                }

                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_USER_ROOM))
                {
                    HisUserRoomViewFilter filter = new HisUserRoomViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                    //filter.IS_PAUSE = IMSys.DbConfig.HIS_RS.HIS_ROOM.IS_PAUSE__TRUE;
                    result = new HisUserRoomGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_MEST_PATIENT_TYPE))
                {
                    MOS.Filter.HisMestPatientTypeFilter filter = new MOS.Filter.HisMestPatientTypeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisMestPatientTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_BED_ROOM))
                {
                    MOS.Filter.HisBedRoomViewFilter filter = new MOS.Filter.HisBedRoomViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisBedRoomGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_BED))
                {
                    MOS.Filter.HisBedViewFilter filter = new MOS.Filter.HisBedViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisBedGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_EXP_MEST_TEMPLATE))
                {
                    MOS.Filter.HisExpMestTemplateFilter filter = new MOS.Filter.HisExpMestTemplateFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisExpMestTemplateGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_EXECUTE_ROOM))
                {
                    MOS.Filter.HisExecuteRoomViewFilter filter = new MOS.Filter.HisExecuteRoomViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisExecuteRoomGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_DEPARTMENT))
                {
                    MOS.Filter.HisDepartmentFilter filter = new MOS.Filter.HisDepartmentFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisDepartmentGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_KSK_CONTRACT))
                {
                    MOS.Filter.HisKskContractFilter filter = new MOS.Filter.HisKskContractFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisKskContractGetListBehavior(param, filter);
                }
                else if (type == typeof(AgeADO))
                {
                    result = new HisAgeGetListBehavior(param);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_EXAM_SERVICE_TYPE))
                {
                    MOS.Filter.HisExamServiceTypeFilter filter = new MOS.Filter.HisExamServiceTypeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisExamServiceTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_CAREER))
                {
                    MOS.Filter.HisCareerFilter filter = new MOS.Filter.HisCareerFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisCareerGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_DEATH_CAUSE))
                {
                    MOS.Filter.HisDeathCauseFilter filter = new MOS.Filter.HisDeathCauseFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisDeathCauseGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_DEATH_WITHIN))
                {
                    MOS.Filter.HisDeathWithinFilter filter = new MOS.Filter.HisDeathWithinFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisDeathWithinGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_ROOM))
                {
                    MOS.Filter.HisRoomViewFilter filter = new MOS.Filter.HisRoomViewFilter();
                    //filter.IS_PAUSE = IMSys.DbConfig.HIS_RS.HIS_ROOM.IS_PAUSE__TRUE;
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisRoomGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_PATIENT_TYPE))
                {
                    MOS.Filter.HisPatientTypeFilter filter = new MOS.Filter.HisPatientTypeFilter();
                    filter.ORDER_FIELD = "PATIENT_TYPE_CODE";
                    filter.ORDER_DIRECTION = "ASC";
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisPatientTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_IMP_MEST_TYPE))
                {
                    MOS.Filter.HisImpMestTypeFilter filter = new MOS.Filter.HisImpMestTypeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    filter.ORDER_FIELD = "IMP_MEST_TYPE_CODE";
                    filter.ORDER_DIRECTION = "ASC";
                    result = new HisImpMestTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_IMP_MEST_STT))
                {
                    MOS.Filter.HisImpMestSttFilter filter = new MOS.Filter.HisImpMestSttFilter();
                    filter.ORDER_FIELD = "IMP_MEST_STT_CODE";
                    filter.ORDER_DIRECTION = "ASC";
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisImpMestSttGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_ROOM_TYPE))
                {
                    MOS.Filter.HisRoomTypeFilter filter = new MOS.Filter.HisRoomTypeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisRoomTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_PATIENT_TYPE_ALLOW))
                {
                    MOS.Filter.HisPatientTypeAllowFilter filter = new MOS.Filter.HisPatientTypeAllowFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisPatientTypeAllowGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_ICD))
                {
                    MOS.Filter.HisIcdFilter filter = new MOS.Filter.HisIcdFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisIcdGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_EXECUTE_GROUP))
                {
                    MOS.Filter.HisExecuteGroupFilter filter = new MOS.Filter.HisExecuteGroupFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisExecuteGroupGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.LibraryHein.Bhyt.HeinLiveArea.HeinLiveAreaData))
                {
                    result = new HeinLiveAreaGetListBehavior(param);
                }
                else if (type == typeof(MOS.LibraryHein.Bhyt.HeinMediOrg.HeinMediOrgData))
                {
                    result = new HeinMediOrgGetListBehavior(param);
                }
                else if (type == typeof(MOS.LibraryHein.Bhyt.HeinRightRouteType.HeinRightRouteTypeData))
                {
                    result = new HeinRightRouteTypeGetListBehavior(param);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_TRAN_PATI_FORM))
                {
                    MOS.Filter.HisTranPatiFormFilter filter = new MOS.Filter.HisTranPatiFormFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisTranPatiFormGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_TRAN_PATI_TYPE))
                {
                    MOS.Filter.HisTranPatiTypeFilter filter = new MOS.Filter.HisTranPatiTypeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisTranPatiTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_TRAN_PATI_REASON))
                {
                    MOS.Filter.HisTranPatiReasonFilter filter = new MOS.Filter.HisTranPatiReasonFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisTranPatiReasonGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_SERVICE_PATY))
                {
                    MOS.Filter.HisServicePatyViewFilter filter = new MOS.Filter.HisServicePatyViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisServicePatyGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_SERVICE_REQ_STT))
                {
                    MOS.Filter.HisServiceReqSttFilter filter = new MOS.Filter.HisServiceReqSttFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisServiceReqSttGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_SERVICE_REQ_TYPE))
                {
                    MOS.Filter.HisServiceReqTypeFilter filter = new MOS.Filter.HisServiceReqTypeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisServiceReqTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_INFUSION_STT))
                {
                    MOS.Filter.HisInfusionSttFilter filter = new MOS.Filter.HisInfusionSttFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisInfusionSttGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_SERVICE_REPORT))
                {
                    MOS.Filter.HisServiceReportFilter filter = new MOS.Filter.HisServiceReportFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisServiceReportGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_GENDER))
                {
                    MOS.Filter.HisGenderFilter filter = new MOS.Filter.HisGenderFilter();
                    filter.ORDER_FIELD = "GENDER_CODE";
                    filter.ORDER_DIRECTION = "ASC";
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisGenderGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_MEDICINE_USE_FORM))
                {
                    MOS.Filter.HisMedicineUseFormFilter filter = new MOS.Filter.HisMedicineUseFormFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisMedicineUseFormGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_MEDI_REACT_TYPE))
                {
                    MOS.Filter.HisMediReactTypeFilter filter = new MOS.Filter.HisMediReactTypeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisMediReactTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_MEDI_REACT_STT))
                {
                    MOS.Filter.HisMediReactSttFilter filter = new MOS.Filter.HisMediReactSttFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisMediReactSttGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_EXP_MEST_STT))
                {
                    MOS.Filter.HisExpMestSttFilter filter = new MOS.Filter.HisExpMestSttFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    filter.ORDER_FIELD = "EXP_MEST_STT_CODE";
                    filter.ORDER_DIRECTION = "ASC";
                    result = new HisExpMestSttGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_TREATMENT_END_TYPE))
                {
                    MOS.Filter.HisTreatmentEndTypeFilter filter = new MOS.Filter.HisTreatmentEndTypeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisTreatmentEndTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_TREATMENT_RESULT))
                {
                    MOS.Filter.HisTreatmentResultFilter filter = new MOS.Filter.HisTreatmentResultFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisTreatmentResultGetListBehavior(param, filter);
                }
                else if (type == typeof(DiseaseRelationADO))
                {
                    MOS.Filter.HisDiseaseRelationFilter filter = new MOS.Filter.HisDiseaseRelationFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisDiseaseRelationGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_SERVICE_PACKAGE))
                {
                    MOS.Filter.HisServicePackageViewFilter filter = new MOS.Filter.HisServicePackageViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisServicePackageGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_SERVICE))
                {
                    MOS.Filter.HisServiceViewFilter filter = new MOS.Filter.HisServiceViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisServiceGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_SERVICE_ROOM))
                {
                    MOS.Filter.HisServiceRoomViewFilter filter = new MOS.Filter.HisServiceRoomViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisServiceRoomGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_SERVICE_GROUP))
                {
                    MOS.Filter.HisServiceGroupFilter filter = new MOS.Filter.HisServiceGroupFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisServiceGroupGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_SERV_SEGR))
                {
                    MOS.Filter.HisServSegrViewFilter filter = new MOS.Filter.HisServSegrViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisServSegrGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_SERVICE_TYPE))
                {
                    MOS.Filter.HisServiceTypeFilter filter = new MOS.Filter.HisServiceTypeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisServiceTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_MEDI_STOCK))
                {
                    MOS.Filter.HisMediStockViewFilter filter = new MOS.Filter.HisMediStockViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisMediStockGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_EXP_MEST_TYPE))
                {
                    MOS.Filter.HisExpMestTypeFilter filter = new MOS.Filter.HisExpMestTypeFilter();
                    filter.ORDER_FIELD = "EXP_MEST_TYPE_CODE";
                    filter.ORDER_DIRECTION = "ASC";
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisExpMestTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_MEDICINE_TYPE_ACIN))
                {
                    MOS.Filter.HisMedicineTypeAcinViewFilter filter = new MOS.Filter.HisMedicineTypeAcinViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisMedicineTypeAcinGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_TEST_INDEX_RANGE))
                {
                    MOS.Filter.HisTestIndexRangeViewFilter filter = new MOS.Filter.HisTestIndexRangeViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisTestIndexRangeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_TREATMENT_TYPE))
                {
                    MOS.Filter.HisTreatmentTypeFilter filter = new MOS.Filter.HisTreatmentTypeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisTreatmentTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_TREATMENT_LOG_TYPE))
                {
                    MOS.Filter.HisTreatmentLogTypeFilter filter = new MOS.Filter.HisTreatmentLogTypeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisTreatmentLogTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.V_HIS_MATERIAL_TYPE))
                {
                    MOS.Filter.HisMaterialTypeViewFilter filter = new MOS.Filter.HisMaterialTypeViewFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisMaterialTypeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_MILITARY_RANK))
                {
                    MOS.Filter.HisMilitaryRankFilter filter = new MOS.Filter.HisMilitaryRankFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisMilitaryRankGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_WORK_PLACE))
                {
                    MOS.Filter.HisWorkPlaceFilter filter = new MOS.Filter.HisWorkPlaceFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisWorkPlaceGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_ACCOUNT_BOOK))
                {
                    MOS.Filter.HisAccountBookFilter filter = new MOS.Filter.HisAccountBookFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisAccountBookGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_EMERGENCY_WTIME))
                {
                    MOS.Filter.HisEmergencyWtimeFilter filter = new MOS.Filter.HisEmergencyWtimeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisEmergencyWtimeGetListBehavior(param, filter);
                }
                else if (type == typeof(MOS.EFMODEL.DataModels.HIS_REHA_TRAIN_TYPE))
                {
                    MOS.Filter.HisRehaTrainTypeFilter filter = new MOS.Filter.HisRehaTrainTypeFilter();
                    filter.IS_ACTIVE = IMSys.DbConfig.SAR_RS.COMMON.IS_ACTIVE__TRUE;
                    result = new HisRehaTrainTypeGetListBehavior(param, filter);
                }
                if (result == null) throw new NullReferenceException();
            }
            catch (NullReferenceException ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Factory khong khoi tao duoc doi tuong." + type.GetType().ToString() + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => type), type), ex);
                result = null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
