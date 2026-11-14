# Phụ lục ma trận tham chiếu API — phần 3/7

> Phạm vi: 630 URI, từ `api/HisFuexServiceReq/GetView` đến `api/HisMediStockPeriod/UpdateInventory` · Nguồn: toàn bộ tệp mã nguồn trong repo · Mức xác minh: Sinh tự động từ nguồn ngày 29/10/2026; chỉ tính tệp được biên dịch

Đây là phụ lục dữ liệu của [15-api-call-matrix.md](15-api-call-matrix.md). Ý nghĩa các cột, cách tra và cách sinh lại xem ở file đó. Sắp theo URI, không phân biệt hoa thường.

## Danh sách

| URI | Danh mục | Chuỗi | Hằng | Cache | Kiểu cache | Số module | Module (số chỗ) |
|---|---|---|---|---|---|---|---|
| `api/HisFuexServiceReq/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisFuexServiceType/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisFuexServiceType (2) |
| `api/HisFuexServiceType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisFuexServiceType (1) |
| `api/HisFuexServiceType/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisFuexServiceType (1) |
| `api/HisFuexServiceType/Get` | chung | 0 | 1 | 0 | — | 1 | HisFuexServiceType (1) |
| `api/HisFuexServiceType/GetView` | chung | 1 | 1 | 0 | — | 1 | HisFuexServiceType (2) |
| `api/HisFuexServiceType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisFuexServiceType (1) |
| `api/HisFuexType/Get` | suy từ cache | 0 | 0 | 3 | `HIS_FUEX_TYPE` | 2 | HisService (2), Library.PrintTestTotal (1) |
| `api/HisFund/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisFund (2) |
| `api/HisFund/Create` | riêng | 0 | 1 | 0 | — | 1 | HisFund (1) |
| `api/HisFund/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisFund (1) |
| `api/HisFund/Get` | chung | 7 | 4 | 14 | `HIS_FUND` | 13 | TransactionBill (5), TransactionBillTwoInOne (5), HisFund (3), HIS.UC.UCOtherServiceReqInfo (2), LocalCacheManager (2), Bordereau (1), FundAllocation (1), HIS.UC.FormType (1), Library.PrintBordereau (1), ReportAll (1), TreatmentFundInfo (1), TreatmentFundList (1), TreatmentIcdEdit (1) |
| `api/HisFund/Update` | riêng | 0 | 1 | 0 | — | 1 | HisFund (1) |
| `api/HisFundAllocation/Cancel` | riêng | 0 | 1 | 0 | — | 1 | FundAllocation (1) |
| `api/HisFundAllocation/Finish` | riêng | 0 | 1 | 0 | — | 1 | FundAllocation (1) |
| `api/HisFundAllocation/GetDetail` | riêng | 2 | 1 | 0 | — | 3 | FundAllocation (1), TransactionBill (1), TransactionBillTwoInOne (1) |
| `api/HisFundAllocation/GetView` | riêng | 2 | 3 | 0 | — | 4 | TreatmentFundList (2), FundAllocation (1), TransactionBill (1), TransactionBillTwoInOne (1) |
| `api/HisFundAllocation/Reopen` | riêng | 0 | 1 | 0 | — | 1 | FundAllocation (1) |
| `api/HisFundAllocation/Save` | riêng | 0 | 1 | 0 | — | 1 | FundAllocation (1) |
| `api/HisGender/Get` | chung | 1 | 3 | 153 | `HIS_GENDER` | 71 | Register (16), RegisterV2 (11), HIS.UC.UCPatientRaw (10), MchTreatmentExamService (6), PatientInfo (6), ImportBlood (5), PatientUpdateCard (5), Debate (4), DebateDiagnostic (4), PatientUpdate (4), RegisterV3 (4), CallPatientTypeAlter (3), CheckInfoBHYT (3), CreatePatientList (3), MedicineTypeCreate (3), ContactDeclaration (2), EmpUser (2), ExpMestSaleCreate (2), HIS.Desktop.Print (2), HIS.UC.UCHeniInfo (2), HisCareSum (2), HisHoldReturn (2), HisImportKsk (2), HisService (2), InfantInformation (2), LisSampleUpdate (2), LocalCacheManager (2), MaterialTypeCreate (2), RegisterVaccination (2), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignServiceEdit (1), BloodList (1), ConnectionTest (1), ContentSubclinical (1), ExpMestSaleCreateV2 (1), ExpMestSaleEdit (1), HIS.Desktop (1), HIS.UC.FormType (1), HIS.UC.Sick (1), HisAppointmentList (1), HisContactPointList (1), HisIcd (1), HisIcdImport (1), HisImportEmpUser (1), HisImportMaterialType (1), HisImportMedicineType (1), HisImportPatient (1), HisImportService (1), HisPatientPackage (1), KskSyncList (1), Library.CheckIcd (1), Library.HisSyncToHid (1), Library.PrintServiceReq (1), Library.RegisterConfig (1), LIS.Desktop.Plugins.LisSample (1), LIS.Desktop.Plugins.TestHistory (1), LisDeliveryNoteCreateUpdate (1), OtherFormAssTreatment (1), Patient (1), PatientPackageRegister (1), PharmacyCashier (1), PregnancyRest (1), RegisterExamKiosk (1), ReportAll (1), SampleCollectionRoom (1), SereServTemplate (1), ServiceReqSampleInfo (1), SwapService (1), TrackingInMediRecord (1) |
| `api/HisGibaImpMest/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisGoodsType/ChangeLock` | riêng | 0 | 1 | 0 | — | 1 | HisGoodsType (1) |
| `api/HisGoodsType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisGoodsType (1) |
| `api/HisGoodsType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisGoodsType (1) |
| `api/HisGoodsType/Get` | riêng | 0 | 3 | 1 | `HIS_GOODS_TYPE` | 3 | HisGoodsType (2), HisNoneMediService (1), PatientPackageRegister (1) |
| `api/HisGoodsType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisGoodsType (1) |
| `api/HisHealthExamRank/Get` | riêng | 1 | 0 | 26 | `HIS_HEALTH_EXAM_RANK` | 6 | EnterKskInfomantionVer2 (12), KskInfomantionOfficials (5), TreatmentList (4), EnterKskInfomantion (3), ExamServiceReqExecute (2), KskSyncList (1) |
| `api/HisHeinApproval/Create` | riêng | 2 | 0 | 0 | — | 1 | InsuranceExpertise (2) |
| `api/HisHeinApproval/Delete` | riêng | 1 | 0 | 0 | — | 1 | InsuranceExpertise (1) |
| `api/HisHeinApproval/Get` | chung | 0 | 2 | 0 | — | 2 | InsuranceExpertise (1), Inventec.UC.TreatmentRecord (1) |
| `api/HisHeinApproval/GetView` | riêng | 6 | 0 | 0 | — | 3 | ExportXml (2), ExportXmlQD4210 (2), InsuranceExpertise (2) |
| `api/HisHeinApprovalBhyt/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisHeinApprovalBhyt/CreateNew` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisHeinPatientType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisHeinPatientType (2) |
| `api/HisHeinPatientType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisHeinPatientType (1) |
| `api/HisHeinPatientType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisHeinPatientType (1) |
| `api/HisHeinPatientType/Get` | riêng | 3 | 2 | 13 | `HIS_HEIN_PATIENT_TYPE` | 9 | HIS.UC.TreatmentFinish (4), HIS.UC.Hospitalize (3), HIS.UC.ExamTreatmentFinish (2), His.UC.UCHein (2), HIS.UC.UCHeniInfo (2), HisHeinPatientType (2), ExecuteRoom (1), TreatmentFinish (1), TreatmentIcdEdit (1) |
| `api/HisHeinPatientType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisHeinPatientType (1) |
| `api/HisHeinService/Get` | chung | 0 | 0 | 4 | `HIS_HEIN_SERVICE` | 4 | HisDiimServiceType (1), HisFuexServiceType (1), HisSuimServiceType (1), HisSurgServiceType (1) |
| `api/HisHeinService/GetView` | riêng | 1 | 0 | 0 | — | 1 | HisHeinServiceBhyt (1) |
| `api/HisHeinServiceBhyt/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | ServiceHeinBHYT (2) |
| `api/HisHeinServiceBhyt/Create` | chung | 0 | 2 | 0 | — | 2 | HisHeinServiceBhyt (1), ServiceHeinBHYT (1) |
| `api/HisHeinServiceBhyt/Delete` | riêng | 0 | 2 | 0 | — | 2 | HisHeinServiceBhyt (1), ServiceHeinBHYT (1) |
| `api/HisHeinServiceBhyt/Get` | riêng | 7 | 3 | 1 | `HIS_HEIN_SERVICE_BHYT` | 10 | HisHeinServiceBhyt (2), HisBedServiceType (1), HisEndoServiceType (1), HisExamServiceTypeList (1), HisMisuServiceType (1), HisOtherServiceType (1), HisRehaServiceTypeList (1), HisSerPaanSerType (1), HisTestServiceType (1), ServiceHeinBHYT (1) |
| `api/HisHeinServiceBhyt/GetView` | chung | 0 | 1 | 0 | — | 1 | ServiceHeinBHYT (1) |
| `api/HisHeinServiceBhyt/Update` | riêng | 0 | 2 | 0 | — | 2 | HisHeinServiceBhyt (1), ServiceHeinBHYT (1) |
| `api/HisHeinServicePrice/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisHeinServiceType/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisHeinServiceType/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisHeinServiceType/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisHeinServiceType/Get` | chung | 10 | 7 | 46 | `HIS_HEIN_SERVICE_TYPE` | 46 | Library.PrintBordereau (6), MedicineTypeCreate (4), Import (3), ExportXmlQD4210 (2), HisHeinServiceType (2), HisService (2), Library.ElectronicBill (2), LocalCacheManager (2), MaterialTypeCreate (2), TransactionList (2), AggrExpMestDetail (1), ApproveAggrExpMest (1), AssignBed (1), AssignPrescriptionPK (1), AssignService (1), CreateTransReqQR (1), DepositService (1), DepositServiceKiosk (1), ExecuteRoom (1), ExpMestSaleTransactionList (1), HisBedServiceType (1), HisBloodType (1), HisDiimServiceType (1), HisEndoServiceType (1), HisExamServiceTypeList (1), HisFuexServiceType (1), HisImportBloodType (1), HisImportMaterialType (1), HisImportMedicineType (1), HisImportService (1), HisMisuServiceType (1), HisOtherServiceType (1), HisRehaServiceTypeList (1), HisSerPaanSerType (1), HisServiceChangeReqList (1), HisSuimServiceType (1), HisSurgServiceType (1), HisTestServiceType (1), HisTreatmentDetailGOV (1), MealRationDetail (1), MPS.Processor.Mps000037 (1), Register (1), RegisterV2 (1), RepayService (1), SurgServiceReqExecute2 (1), Transaction (1) |
| `api/HisHeinServiceType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisHeinServiceType (1) |
| `api/HisHemodialysisSchedule/CopySchedule` | riêng | 0 | 1 | 0 | — | 1 | HemodialysisSchedule (1) |
| `api/HisHemodialysisSchedule/CreateList` | riêng | 0 | 2 | 0 | — | 1 | HemodialysisSchedule (2) |
| `api/HisHemodialysisSchedule/Delete` | riêng | 0 | 3 | 0 | — | 1 | HemodialysisSchedule (3) |
| `api/HisHemodialysisSchedule/Get` | riêng | 0 | 2 | 0 | — | 1 | HemodialysisSchedule (2) |
| `api/HisHemodialysisSchedule/Update` | riêng | 0 | 1 | 0 | — | 1 | HemodialysisSchedule (1) |
| `api/HisHisAssRoomSampleRoom/CreateList` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisHisAssRoomSampleRoom/DeleteList` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisHisAssRoomSampleRoom/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisHivGroupPatient/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisHivGroupPatient (2) |
| `api/HisHivGroupPatient/Create` | riêng | 0 | 1 | 0 | — | 1 | HisHivGroupPatient (1) |
| `api/HisHivGroupPatient/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisHivGroupPatient (1) |
| `api/HisHivGroupPatient/Get` | riêng | 1 | 2 | 0 | — | 2 | HisHivGroupPatient (2), HisHivTreatment (1) |
| `api/HisHivGroupPatient/Update` | riêng | 0 | 1 | 0 | — | 1 | HisHivGroupPatient (1) |
| `api/HisHivTreatment/Create` | riêng | 1 | 0 | 0 | — | 1 | HisHivTreatment (1) |
| `api/HisHivTreatment/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisHivTreatment (1) |
| `api/HisHivTreatment/Get` | riêng | 4 | 0 | 0 | — | 3 | HisHivTreatment (2), ExportXmlQD130 (1), Library.XmlPrecheck (1) |
| `api/HisHivTreatment/GetView` | riêng | 1 | 0 | 0 | — | 1 | HisHivTreatment (1) |
| `api/HisHivTreatment/Update` | riêng | 1 | 0 | 0 | — | 1 | HisHivTreatment (1) |
| `api/HisHoldReturn/CancelReturn` | riêng | 1 | 0 | 0 | — | 1 | HoldReturnList (1) |
| `api/HisHoldReturn/Create` | riêng | 0 | 1 | 0 | — | 1 | HisHoldReturn (1) |
| `api/HisHoldReturn/CreateSdo` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisHoldReturn/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisHoldReturn (1) |
| `api/HisHoldReturn/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisHoldReturn/GetView` | riêng | 4 | 4 | 0 | — | 3 | HisHoldReturn (4), HoreHandover (3), HoldReturnList (1) |
| `api/HisHoldReturn/Return` | riêng | 1 | 0 | 0 | — | 1 | HoldReturnList (1) |
| `api/HisHoldReturn/Update` | riêng | 0 | 1 | 0 | — | 1 | HisHoldReturn (1) |
| `api/HisHoldReturn/UpdateSdo` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisHolidayPolicies/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisHolidayPolicies (2) |
| `api/HisHolidayPolicies/Create` | riêng | 0 | 1 | 0 | — | 1 | HisHolidayPolicies (1) |
| `api/HisHolidayPolicies/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisHolidayPolicies (1) |
| `api/HisHolidayPolicies/Get` | riêng | 0 | 2 | 7 | `HIS_HOLIDAY_POLICIES` | 7 | HIS.UC.TreatmentFinish (2), HisHolidayPolicies (2), AppointmentInfo (1), AssignPrescriptionPK (1), DepositService (1), ServiceReqUpdateInstruction (1), TreatmentFinish (1) |
| `api/HisHolidayPolicies/GetView` | suy từ cache | 0 | 0 | 4 | `V_HIS_HOLIDAY_POLICIES` | 4 | AssignService (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.ServiceRoom (1), HIS.UC.UCServiceRoomInfo (1) |
| `api/HisHolidayPolicies/Update` | riêng | 0 | 1 | 0 | — | 1 | HisHolidayPolicies (1) |
| `api/HisHoreDhty/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisHoreHandover/Create` | riêng | 1 | 0 | 0 | — | 1 | HoreHandover (1) |
| `api/HisHoreHandover/Delete` | riêng | 1 | 0 | 0 | — | 1 | HoreHandoverList (1) |
| `api/HisHoreHandover/Get` | riêng | 1 | 0 | 0 | — | 1 | HoreHandover (1) |
| `api/HisHoreHandover/GetView` | riêng | 1 | 0 | 0 | — | 1 | HoreHandoverList (1) |
| `api/HisHoreHandover/Receive` | riêng | 1 | 0 | 0 | — | 1 | HoreHandoverList (1) |
| `api/HisHoreHandover/Unreceive` | riêng | 1 | 0 | 0 | — | 1 | HoreHandoverList (1) |
| `api/HisHoreHandover/Update` | riêng | 1 | 0 | 0 | — | 1 | HoreHandover (1) |
| `api/HisHoreHoha/Get` | riêng | 1 | 0 | 0 | — | 1 | HoreHandover (1) |
| `api/HisHoreHoha/GetView` | riêng | 1 | 0 | 0 | — | 1 | HoreHandoverList (1) |
| `api/HisHospitalizeReason/Changelock` | riêng | 2 | 0 | 0 | — | 1 | HospitalizeReason (2) |
| `api/HisHospitalizeReason/Create` | riêng | 1 | 0 | 0 | — | 1 | HospitalizeReason (1) |
| `api/HisHospitalizeReason/Delete` | riêng | 1 | 0 | 0 | — | 1 | HospitalizeReason (1) |
| `api/HisHospitalizeReason/Get` | riêng | 6 | 0 | 8 | `HIS_HOSPITALIZE_REASON` | 8 | Register (3), HIS.UC.Hospitalize (2), HIS.UC.UCOtherServiceReqInfo (2), HospitalizeReason (2), TreatmentFinish (2), BedRoomWithIn (1), HisBedRoomIn (1), TreatmentIcdEdit (1) |
| `api/HisHospitalizeReason/Update` | riêng | 1 | 0 | 0 | — | 1 | HospitalizeReason (1) |
| `api/HisHousehold/GetByCode` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisHtu/Create` | riêng | 0 | 1 | 0 | — | 1 | HisHtu (1) |
| `api/HisHtu/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisHtu (1) |
| `api/HisHtu/Get` | chung | 4 | 3 | 17 | `HIS_HTU` | 12 | AssignPrescriptionPK (4), HisHtu (3), HisMedicineTypeTut (3), MedicineTypeCreate (3), AssignPrescriptionKidney (2), Library.PrintPrescription (2), LocalCacheManager (2), AssignPrescriptionYHCT (1), HIS.Desktop (1), HisExpMestTemplate (1), HisImportMedicineType (1), HTU (1) |
| `api/HisHtu/Update` | riêng | 0 | 1 | 0 | — | 1 | HisHtu (1) |
| `api/HisIcd/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisIcd (2) |
| `api/HisIcd/Create` | riêng | 0 | 1 | 0 | — | 1 | HisIcd (1) |
| `api/HisIcd/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisIcdImport (1) |
| `api/HisIcd/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisIcd (1) |
| `api/HisIcd/Get` | chung | 10 | 3 | 252 | `HIS_ICD` | 85 | ExamServiceReqExecute (13), TreatmentFinish (9), AssignPrescriptionYHCT (8), TrackingCreate (8), AssignPrescriptionPK (7), HIS.UC.ExamTreatmentFinish (7), RehaServiceReqExecute (7), AssignBed (6), AssignPrescriptionKidney (6), AssignService (6), EnterKskInfomantionVer2 (6), RegisterExamKiosk (6),  AccidentHurt (5), ApprovalExamSpecialist (5), BedRoomWithIn (5), EnterInforBeforeSurgery (5), ExpMestSaleCreate (5), ExportXmlQD130 (5), Hospitalize (5), ServiceReqUpdateInstruction (5), SurgServiceReqExecute (5), ApprovaleDebate (4), AssignNutrition (4), HIS.UC.Hospitalize (4), HisIcd (4), SurgServiceReqExecute2 (4), TreatmentList (4), AntibioticRequest (3), ApprovalExamAnesthesia (3), EnterKskInfomantionQD831 (3), ExportXmlQD4210 (3), HIS.UC.UCTransPati (3), HisCareSum (3), HisTranPatiOutInfo (3), HisTranPatiToInfo (3), MediReactSum (3), Optometrist (3), RegisterV2 (3), ServiceIcd (3), TreatmentIcdEdit (3), AssignNoneMediService (2), AssignPaan (2), AssignPrescriptionCLS (2), AssignServiceEdit (2), BloodTransfusion (2), CareCreate (2), CareSlipList (2), HIS.Desktop.LocalStorage.BackendData (2), HIS.UC.TreatmentFinish (2), HisAssignBlood (2), HisDepartment (2), HisIcdImport (2), HisImportIcdService (2), HisImportKsk (2), HisServiceHein (2), HisTrackingList (2), InformationAllowGoHome (2), InfusionSumByTreatment (2), InviteConsultation (2), InviteSpecialistExam (2), LocalCacheManager (2), ServiceExecute (2), TransDepartment (2), ApproveAggrExpMest (1), CallPatientTypeAlter (1), Debate (1), DebateDiagnostic (1), ExamServiceAdd (1), ExamServiceReqResult (1), ExecuteRoom (1), HIS.Desktop (1), HIS.UC.FormType (1), HIS.UC.UCCauseOfDeath (1), HisCarerCardBorrow (1), HisCoTreatmentFinish (1), Library.XmlPrecheck (1), MchTreatmentExamService (1), MedicineTypeCreate (1), MRSummaryDetail (1), PayClinicalResult (1), Register (1), RegisterV3 (1), ReportAll (1), SecondaryIcd (1), TrackingInMediRecord (1) |
| `api/HisIcd/GetView` | riêng | 0 | 1 | 20 | `V_HIS_ICD` | 10 | AssignNoneMediService (4), AssignPrescriptionPK (4), AssignService (4), HIS.UC.Hospitalize (2), InfectiousDiseaseReport (2), AssignBed (1), ExamServiceReqExecute (1), HIS.UC.SecondaryIcd (1), HisIcd (1), Library.CheckIcd (1) |
| `api/HisIcd/GetZip` | riêng | 1 | 0 | 252 | `HIS_ICD` | 82 | ExamServiceReqExecute (13), TreatmentFinish (9), AssignPrescriptionYHCT (8), TrackingCreate (8), AssignPrescriptionPK (7), HIS.UC.ExamTreatmentFinish (7), RehaServiceReqExecute (7), AssignPrescriptionKidney (6), EnterKskInfomantionVer2 (6), RegisterExamKiosk (6),  AccidentHurt (5), ApprovalExamSpecialist (5), AssignBed (5), AssignService (5), BedRoomWithIn (5), EnterInforBeforeSurgery (5), ExpMestSaleCreate (5), ExportXmlQD130 (5), Hospitalize (5), ServiceReqUpdateInstruction (5), ApprovaleDebate (4), AssignNutrition (4), HIS.UC.Hospitalize (4), SurgServiceReqExecute (4), SurgServiceReqExecute2 (4), TreatmentList (4), AntibioticRequest (3), ApprovalExamAnesthesia (3), EnterKskInfomantionQD831 (3), ExportXmlQD4210 (3), HIS.UC.UCTransPati (3), HisCareSum (3), HisIcd (3), HisTranPatiOutInfo (3), HisTranPatiToInfo (3), MediReactSum (3), Optometrist (3), RegisterV2 (3), TreatmentIcdEdit (3), AssignNoneMediService (2), AssignPaan (2), AssignPrescriptionCLS (2), AssignServiceEdit (2), BloodTransfusion (2), CareCreate (2), HIS.UC.TreatmentFinish (2), HisAssignBlood (2), HisDepartment (2), HisImportIcdService (2), HisImportKsk (2), HisServiceHein (2), HisTrackingList (2), InformationAllowGoHome (2), InfusionSumByTreatment (2), InviteConsultation (2), InviteSpecialistExam (2), LocalCacheManager (2), ServiceExecute (2), TransDepartment (2), CallPatientTypeAlter (1), CareSlipList (1), Debate (1), DebateDiagnostic (1), ExamServiceAdd (1), ExamServiceReqResult (1), ExecuteRoom (1), HIS.Desktop (1), HIS.Desktop.LocalStorage.BackendData (1), HIS.UC.UCCauseOfDeath (1), HisCarerCardBorrow (1), HisCoTreatmentFinish (1), HisIcdImport (1), Library.XmlPrecheck (1), MchTreatmentExamService (1), MedicineTypeCreate (1), MRSummaryDetail (1), PayClinicalResult (1), Register (1), RegisterV3 (1), ReportAll (1), SecondaryIcd (1), TrackingInMediRecord (1) |
| `api/HisIcd/Update` | riêng | 0 | 1 | 0 | — | 1 | HisIcd (1) |
| `api/HisIcdCm/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisIcdCm (2) |
| `api/HisIcdCm/Create` | riêng | 0 | 1 | 0 | — | 1 | HisIcdCm (1) |
| `api/HisIcdCm/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisIcdCmImport (1) |
| `api/HisIcdCm/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisIcdCm (1) |
| `api/HisIcdCm/Get` | chung | 3 | 2 | 28 | `HIS_ICD_CM` | 11 | HisService (7), SurgServiceReqExecute (5), SurgServiceReqExecute2 (5), ServiceExecute (4), HisSurgServiceType (3), HisIcdCm (2), HisImportService (2), Import (2), HisIcdCmImport (1), LocalCacheManager (1), SecondaryIcd (1) |
| `api/HisIcdCm/Update` | riêng | 0 | 1 | 0 | — | 1 | HisIcdCm (1) |
| `api/HisIcdGroup/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisIcdGroup (2) |
| `api/HisIcdGroup/Create` | riêng | 0 | 1 | 0 | — | 1 | HisIcdGroup (1) |
| `api/HisIcdGroup/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisIcdGroup/Get` | riêng | 1 | 3 | 1 | `HIS_ICD_GROUP` | 4 | HisIcdGroup (2), HIS.UC.FormType (1), HisIcd (1), HisIcdImport (1) |
| `api/HisIcdGroup/Update` | riêng | 0 | 1 | 0 | — | 1 | HisIcdGroup (1) |
| `api/HisIcdService/CreateList` | riêng | 3 | 0 | 0 | — | 2 | ServiceIcd (2), HisImportIcdService (1) |
| `api/HisIcdService/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | ServiceIcd (2) |
| `api/HisIcdService/Get` | riêng | 46 | 0 | 1 | `HIS_ICD_SERVICE` | 10 | AssignService (16), AssignBed (11), AssignPrescriptionPK (7), ServiceIcd (3), AssignPrescriptionCLS (2), AssignPrescriptionKidney (2), AssignPrescriptionYHCT (2), AssignServiceEdit (2), AssignNutrition (1), HisImportIcdService (1) |
| `api/HisIcdService/UpdateList` | riêng | 2 | 0 | 0 | — | 1 | ServiceIcd (2) |
| `api/HisIcdSkinPathology/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisIcdSkinPathology (2) |
| `api/HisIcdSkinPathology/Create` | chung | 0 | 1 | 0 | — | 1 | HisIcdSkinPathology (1) |
| `api/HisIcdSkinPathology/Delete` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisIcdSkinPathology/Get` | chung | 0 | 3 | 1 | `HIS_ICD_SKIN_PATHOLOGY` | 2 | HisIcdSkinPathology (2), ServiceExecute (2) |
| `api/HisIcdSkinPathology/Update` | chung | 0 | 1 | 0 | — | 1 | HisIcdSkinPathology (1) |
| `api/HisImpMest/AggrApprove` | riêng | 1 | 0 | 0 | — | 1 | ApproveMobaImpMest (1) |
| `api/HisImpMest/AggrCreate` | riêng | 1 | 0 | 0 | — | 1 | AggrMobaImpMests (1) |
| `api/HisImpMest/AggrUnapprove` | riêng | 1 | 0 | 0 | — | 1 | AggrImpMestList (1) |
| `api/HisImpMest/AggrUnimport` | riêng | 1 | 0 | 0 | — | 1 | AggrImpMestList (1) |
| `api/HisImpMest/CancelImport` | riêng | 4 | 0 | 0 | — | 4 | HisExportChmsList (1), HisImportMestMedicine (1), ListPresBloodConfirm (1), MobaImpMestList (1) |
| `api/HisImpMest/CancelNationalCode` | riêng | 1 | 0 | 0 | — | 1 | ContactDrugstore (1) |
| `api/HisImpMest/CheckCongMuaSam` | riêng | 0 | 4 | 0 | — | 4 | HisExportMestMedicine (1), HisImportMestMedicine (1), ImpMestViewDetail (1), ManuImpMestEdit (1) |
| `api/HisImpMest/ChmsCreate` | riêng | 1 | 0 | 0 | — | 1 | ImpMestChmsCreate (1) |
| `api/HisImpMest/Delete` | chung | 4 | 5 | 0 | — | 9 | AggrImpMestList (1), ChmsImpMestList (1), HisExportChmsList (1), HisImportMestMedicine (1), HisManuImportMestMedicine (1), HisMobaImpMestList (1), ImpMestAggregate (1), ListPresBloodConfirm (1), MobaImpMestList (1) |
| `api/HisImpMest/DonationCreate` | riêng | 0 | 1 | 0 | — | 1 | ImportBlood (1) |
| `api/HisImpMest/DonationUpdate` | riêng | 0 | 1 | 0 | — | 1 | ImportBlood (1) |
| `api/HisImpMest/Get` | chung | 24 | 14 | 0 | — | 24 | AggrImpMestPrintFilter (4), ImpMestCreate (4), ImpMestLookup (3), ImpMestViewDetail (3), ManuImpMestEdit (3), HisRoleUser (2), ManuImpMestUpdate (2), ContactDrugstore (1), DispenseDetail (1), DispenseMedicine (1), ExamServiceReqExecute (1), HisExportChmsList (1), HisExportMestMedicine (1), HisRadixChangeCabinetList (1), HisTrackingList (1), IdentityMaterialInformation (1), ImpMestPay (1), ImportBlood (1), InitImpMestEdit (1), InveImpMestEdit (1), OtherImpMestUpdate (1), PackingMaterial (1), ServiceReqPatient (1), TrackingInMediRecord (1) |
| `api/HisImpMest/GetVIew` | riêng | 3 | 0 | 0 | — | 3 | CreateTransReqQR (1), MedicineSaleBill (1), TransactionList (1) |
| `api/HisImpMest/GetView` | chung | 44 | 32 | 0 | — | 29 | ImpMestCreate (7), ImpMestLookup (7), AnticipateCreateV2 (6), MediStockSummary (6), MediStockSummaryWithImpExp (6), ImpMestViewDetail (5), ManuImpMestUpdate (5), HisRoleUser (4), ImportBlood (4), ExpMestViewDetail (3), HisExportChmsList (3), AggrImpMestList (2), HisImportMestMedicine (2), ApproveAggrImpMest (1), DispenseMedicine (1), ExpMestDetailBCS (1), ExpMestSaleCreateV2 (1), HisImpMestMediMate (1), HisSuggestedPayment (1), HisSuggestedPaymentList (1), HistoryMaterial (1), HistoryMedicine (1), ImpMestAggregate (1), ImpMestPay (1), ListPresBloodConfirm (1), MedicineSaleBill (1), MobaImpMestList (1), MobaSaleCreate (1), PharmacyCashier (1) |
| `api/HisImpMest/GetView1` | riêng | 4 | 0 | 0 | — | 4 | HisExportChmsList (1), HisImportMestMedicine (1), ListPresBloodConfirm (1), MobaImpMestList (1) |
| `api/HisImpMest/GetView2` | riêng | 9 | 0 | 0 | — | 8 | ImpMestAggregate (2), ApprovalExamSpecialist (1), ApproveAggrImpMest (1), ExamServiceReqExecute (1), HisTrackingList (1), MobaImpMestList (1), TrackingCreate (1), TrackingInMediRecord (1) |
| `api/HisImpMest/GetViewByDetail` | riêng | 3 | 0 | 0 | — | 3 | HisImportMestMedicine (1), ListPresBloodConfirm (1), MobaImpMestList (1) |
| `api/HisImpMest/GetViewWithoutDataDomainFilter` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisImpMest/GetWithoutDataDomainFilter` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisImpMest/Import` | chung | 9 | 6 | 0 | — | 12 | HisImportMestMedicine (2), ImpMestLookup (2), ImpMestViewDetail (2), AggrImpMestList (1), ApproveAggrImpMest (1), ApproveMobaImpMest (1), ChmsImpMestList (1), HisExportChmsList (1), HisManuImportMestMedicine (1), HisMobaImpMestList (1), ListPresBloodConfirm (1), MobaImpMestList (1) |
| `api/HisImpMest/InitCreate` | riêng | 2 | 2 | 0 | — | 2 | ImpMestCreate (2), ImportBlood (2) |
| `api/HisImpMest/InitUpdate` | riêng | 3 | 2 | 0 | — | 3 | ImpMestCreate (2), ImportBlood (2), ManuImpMestUpdate (1) |
| `api/HisImpMest/InveCreate` | riêng | 2 | 2 | 0 | — | 2 | ImpMestCreate (2), ImportBlood (2) |
| `api/HisImpMest/InveUpdate` | riêng | 3 | 2 | 0 | — | 3 | ImpMestCreate (2), ImportBlood (2), ManuImpMestUpdate (1) |
| `api/HisImpMest/ManuCreate` | riêng | 2 | 2 | 0 | — | 2 | ImpMestCreate (2), ImportBlood (2) |
| `api/HisImpMest/ManuUpdate` | riêng | 3 | 2 | 0 | — | 3 | ImpMestCreate (2), ImportBlood (2), ManuImpMestUpdate (1) |
| `api/HisImpMest/ManuUpdateInfo` | riêng | 1 | 0 | 0 | — | 1 | ManuImpMestEdit (1) |
| `api/HisImpMest/MobaBloodCreate` | riêng | 0 | 1 | 0 | — | 1 | MobaBloodCreate (1) |
| `api/HisImpMest/MobaDepaCreate` | riêng | 0 | 1 | 0 | — | 1 | MobaDepaCreate (1) |
| `api/HisImpMest/MobaOutPresCreate` | riêng | 1 | 0 | 0 | — | 1 | MobaExamPresCreate (1) |
| `api/HisImpMest/MobaPresCabinetCreate` | riêng | 1 | 0 | 0 | — | 1 | MobaCabinetCreate (1) |
| `api/HisImpMest/MobaPresCreate` | riêng | 2 | 0 | 0 | — | 2 | MobaCabinetCreate (1), MobaPrescriptionCreate (1) |
| `api/HisImpMest/MobaSaleCreate` | riêng | 0 | 1 | 0 | — | 1 | MobaSaleCreate (1) |
| `api/HisImpMest/OtherCreate` | riêng | 2 | 2 | 0 | — | 2 | ImpMestCreate (2), ImportBlood (2) |
| `api/HisImpMest/OtherUpdate` | riêng | 3 | 2 | 0 | — | 3 | ImpMestCreate (2), ImportBlood (2), ManuImpMestUpdate (1) |
| `api/HisImpMest/RemoveAggr` | riêng | 0 | 1 | 0 | — | 1 | ApproveAggrImpMest (1) |
| `api/HisImpmest/RemoveAggr` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisImpMest/ReusableCreate` | riêng | 1 | 0 | 0 | — | 1 | MaterialUseCount (1) |
| `api/HisImpMest/UpdateDetail` | riêng | 4 | 0 | 0 | — | 2 | ImpMestLookup (2), ImpMestViewDetail (2) |
| `api/HisImpMest/UpdateIdentityMaterialInformation` | riêng | 1 | 0 | 0 | — | 1 | IdentityMaterialInformation (1) |
| `api/HisImpMest/UpdateNationalCode` | riêng | 1 | 0 | 0 | — | 1 | ContactDrugstore (1) |
| `api/HisImpMest/UpdateStatus` | chung | 19 | 13 | 0 | — | 11 | HisImportMestMedicine (5), HisExportChmsList (4), ListPresBloodConfirm (4), MobaImpMestList (4), AggrImpMestList (3), ChmsImpMestList (3), HisManuImportMestMedicine (3), HisMobaImpMestList (3), ApproveAggrImpMest (1), ImpMestLookup (1), ImpMestViewDetail (1) |
| `api/HisImpMestBlood/Get` | riêng | 2 | 0 | 0 | — | 1 | ImportBlood (2) |
| `api/HisImpMestBlood/GetView` | chung | 31 | 4 | 0 | — | 13 | AnticipateCreateV2 (6), MediStockSummary (6), MediStockSummaryWithImpExp (6), ImportBlood (4), HisRoleUser (2), HisTrackingList (2), ImpMestLookup (2), ImpMestViewDetail (2), ApprovalExamSpecialist (1), BidUpdate (1), ExamServiceReqExecute (1), HisImportMestMedicine (1), TrackingCreate (1) |
| `api/HisImpMestBlood/GetViewWithInStockInfo` | riêng | 1 | 0 | 0 | — | 1 | ManuExpMestCreate (1) |
| `api/HisImpMestMaterial/Get` | chung | 1 | 0 | 0 | — | 1 | ServiceReqPatient (1) |
| `api/HisImpMestMaterial/GetSerialNumberGenerateSequence` | riêng | 1 | 0 | 0 | — | 1 | IdentityMaterialInformation (1) |
| `api/HisImpMestMaterial/GetVIew` | riêng | 0 | 1 | 0 | — | 1 | ApproveAggrImpMest (1) |
| `api/HisImpMestMaterial/GetView` | chung | 35 | 43 | 0 | — | 28 | ImpMestLookup (7), ImpMestViewDetail (7), AnticipateCreateV2 (6), ImpMestCreate (6), MediStockSummary (6), MediStockSummaryWithImpExp (6), ManuImpMestUpdate (5), AggrImpMestPrintFilter (3), HisImportMestMedicine (3), HisRoleUser (3), AggrMobaImpMests (2), ExamServiceReqExecute (2), HisTrackingList (2), ImpMestAggregate (2), InitImpMestEdit (2), InveImpMestEdit (2), OtherImpMestUpdate (2), TrackingInMediRecord (2), ApprovalExamSpecialist (1), ApproveMobaImpMest (1), BidUpdate (1), DispenseDetail (1), HisImpMestMediMate (1), HisSuggestedPayment (1), HistoryMaterial (1), IdentityMaterialInformation (1), PackingMaterial (1), TrackingCreate (1) |
| `api/HisImpMestMaterial/GetView4` | riêng | 1 | 0 | 0 | — | 1 | PackingMaterial (1) |
| `api/HisImpMestMaterial/GetViewAndIncludeChildrenByImpMestId` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisImpMestMaterial/GetViewByAggrImpMestIdAndGroupByMaterial` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisImpMestMaterial/GetViewWithInStockAmount` | chung | 0 | 1 | 0 | — | 1 | ManuExpMestCreate (1) |
| `api/HisImpMestMedicine/Get` | chung | 2 | 0 | 0 | — | 2 | ContactDrugstore (1), ServiceReqPatient (1) |
| `api/HisImpMestMedicine/GetView` | chung | 30 | 48 | 0 | — | 30 | AnticipateCreateV2 (6), ImpMestCreate (6), ImpMestLookup (6), ImpMestViewDetail (6), MediStockSummary (6), MediStockSummaryWithImpExp (6), ManuImpMestUpdate (5), AggrImpMestPrintFilter (3), HisImportMestMedicine (3), HisRoleUser (3), AggrMobaImpMests (2), ExamServiceReqExecute (2), HisTrackingList (2), ImpMestAggregate (2), InitImpMestEdit (2), InveImpMestEdit (2), OtherImpMestUpdate (2), TrackingInMediRecord (2), ApprovalExamSpecialist (1), ApproveAggrImpMest (1), ApproveMobaImpMest (1), BidUpdate (1), DispenseDetail (1), DispenseMedicine (1), ExpMestDetailBCS (1), ExpMestViewDetail (1), HisImpMestMediMate (1), HisSuggestedPayment (1), HistoryMedicine (1), TrackingCreate (1) |
| `api/HisImpMestMedicine/GetView4` | riêng | 1 | 0 | 0 | — | 1 | DispenseMedicine (1) |
| `api/HisImpMestMedicine/GetViewAndIncludeChildrenByImpMestId` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisImpMestMedicine/GetViewByAggrImpMestIdAndGroupByMedicine` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisImpMestMedicine/GetViewWithInStockAmount` | chung | 0 | 1 | 0 | — | 1 | ManuExpMestCreate (1) |
| `api/HisImpMestPay/Create` | riêng | 2 | 0 | 0 | — | 1 | ImpMestPay (2) |
| `api/HisImpMestPay/Delete` | riêng | 2 | 0 | 0 | — | 1 | ImpMestPay (2) |
| `api/HisImpMestPay/Get` | riêng | 1 | 0 | 0 | — | 1 | ImpMestPay (1) |
| `api/HisImpMestPay/GetView` | riêng | 4 | 0 | 0 | — | 3 | ImpMestPay (2), HisSuggestedPayment (1), HisSuggestedPaymentList (1) |
| `api/HisImpMestPay/Update` | riêng | 2 | 0 | 0 | — | 1 | ImpMestPay (2) |
| `api/HisImpMestPropose/Create` | riêng | 1 | 0 | 0 | — | 1 | HisSuggestedPayment (1) |
| `api/HisImpMestPropose/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisSuggestedPaymentList (1) |
| `api/HisImpMestPropose/GetView` | riêng | 6 | 0 | 0 | — | 2 | ImpMestPay (5), HisSuggestedPaymentList (1) |
| `api/HisImpMestPropose/Update` | riêng | 1 | 0 | 0 | — | 1 | HisSuggestedPayment (1) |
| `api/HisImpMestStt/Get` | chung | 0 | 1 | 18 | `HIS_IMP_MEST_STT` | 16 | HisImportMestMedicine (2), LocalCacheManager (2), MobaImpMestList (2), AggrImpMestList (1), ChmsImpMestList (1), DispenseDetail (1), HIS.UC.FormType (1), HisExpMestMediMate (1), HisManuImportMestMedicine (1), HisMobaImpMestList (1), HisRoleUser (1), HistoryMaterial (1), HistoryMedicine (1), ImpMestLookup (1), ImpMestViewDetail (1), ReportAll (1) |
| `api/HisImpMestType/Get` | chung | 0 | 1 | 53 | `HIS_IMP_MEST_TYPE` | 25 | MobaImpMestList (7), ImportBlood (5), HisImportMestMedicine (4), AnticipateCreateV2 (3), ManuImpMestUpdate (3), MediStockSummary (3), MediStockSummaryWithImpExp (3), HisMediStock (2), HistoryMaterial (2), HistoryMedicine (2), ImpMestCreate (2), InitImpMestEdit (2), InveImpMestEdit (2), LocalCacheManager (2), OtherImpMestUpdate (2), ChmsImpMestList (1), HIS.UC.FormType (1), HisImportMediStock (1), HisManuImportMestMedicine (1), HisMobaImpMestList (1), HisRoleUser (1), ImpMestLookup (1), ImpMestViewDetail (1), ListPresBloodConfirm (1), ReportAll (1) |
| `api/HisImpMestTypeUser/CopyByLoginname` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisImpMestTypeUser/CopyByType` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisImpMestTypeUser/CreateList` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisImpMestTypeUser/DeleteList` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisImpMestTypeUser/Get` | riêng | 3 | 0 | 0 | — | 3 | ImpMestCreate (1), ManuImpMestUpdate (1), OtherImpMestUpdate (1) |
| `api/HisImpMestUser/CreateOrReplace` | riêng | 1 | 0 | 0 | — | 1 | HisRoleUser (1) |
| `api/HisImpMestUser/Get` | riêng | 1 | 0 | 0 | — | 1 | HisRoleUser (1) |
| `api/HisImpMestUser/GetView` | riêng | 21 | 0 | 0 | — | 7 | ImpMestCreate (4), ImpMestLookup (4), ImpMestViewDetail (4), ManuImpMestUpdate (4), HisRoleUser (3), HisImportMestMedicine (1), ImportBlood (1) |
| `api/HisImpSource/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisImpSource (2) |
| `api/HisImpSource/Create` | riêng | 0 | 1 | 0 | — | 1 | HisImpSource (1) |
| `api/HisImpSource/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisImpSource (1) |
| `api/HisImpSource/Get` | chung | 0 | 4 | 33 | `HIS_IMP_SOURCE` | 18 | ImportBlood (8), ImpMestCreate (7), HisImpSource (2), InitImpMestEdit (2), InveImpMestEdit (2), LocalCacheManager (2), ManuImpMestUpdate (2), OtherImpMestUpdate (2), BloodList (1), HIS.UC.FormType (1), HisImpMestMediMate (1), HisImportMestMedicine (1), HisRoleUser (1), ImpMestLookup (1), ImpMestViewDetail (1), MaterialUpdate (1), MedicineUpdate (1), ReportAll (1) |
| `api/HisImpSource/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisImpSource/Update` | riêng | 0 | 1 | 0 | — | 1 | HisImpSource (1) |
| `api/HisImpUserTemp/Create` | riêng | 2 | 2 | 0 | — | 2 | HisRoleUser (2), ImpUserTemp (2) |
| `api/HisImpUserTemp/Delete` | riêng | 0 | 1 | 0 | — | 1 | ImpUserTemp (1) |
| `api/HisImpUserTemp/Get` | riêng | 3 | 1 | 0 | — | 2 | HisRoleUser (2), ImpUserTemp (2) |
| `api/HisImpUserTemp/Update` | riêng | 0 | 3 | 0 | — | 1 | ImpUserTemp (3) |
| `api/HisImpUserTempDt/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisImpUserTempDt/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisImpUserTempDt/Get` | riêng | 1 | 1 | 0 | — | 2 | HisRoleUser (1), ImpUserTemp (1) |
| `api/HisImpUserTempDt/GetView` | riêng | 0 | 2 | 0 | — | 1 | ImpUserTemp (2) |
| `api/HisImpUserTempDt/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisInfusion/Create` | chung | 0 | 1 | 0 | — | 1 | InfusionList (1) |
| `api/HisInfusion/Delete` | chung | 0 | 1 | 0 | — | 1 | InfusionList (1) |
| `api/HisInfusion/Finish` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisInfusion/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisInfusion/GetCommonInfo` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisInfusion/GetFeeView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisInfusion/GetSdoWasInDepartment` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisInfusion/GetView` | chung | 2 | 1 | 0 | — | 2 | InfusionList (2), InfusionSumByTreatment (1) |
| `api/HisInfusion/Unfinish` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisInfusion/Update` | riêng | 1 | 0 | 0 | — | 1 | InfusionList (1) |
| `api/HisInfusionDetail/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisInfusionStt/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisInfusionSum/Create` | chung | 1 | 0 | 0 | — | 1 | InfusionSumByTreatment (1) |
| `api/HisInfusionSum/Delete` | chung | 1 | 0 | 0 | — | 1 | InfusionSumByTreatment (1) |
| `api/HisInfusionSum/Get` | riêng | 1 | 0 | 0 | — | 1 | InfusionList (1) |
| `api/HisInfusionSum/GetView` | chung | 3 | 0 | 0 | — | 2 | InfusionList (2), InfusionSumByTreatment (1) |
| `api/HisInfusionSum/Update` | chung | 1 | 0 | 0 | — | 1 | InfusionSumByTreatment (1) |
| `api/HisInitImpMest/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisInitImpMest/Get` | chung | 0 | 1 | 0 | — | 1 | InitImpMestEdit (1) |
| `api/HisInitImpMest/GetView` | riêng | 0 | 1 | 0 | — | 1 | InitImpMestEdit (1) |
| `api/HisInitImpMest/Update` | chung | 0 | 1 | 0 | — | 1 | InitImpMestEdit (1) |
| `api/HisInteractionReason/Changelock` | riêng | 0 | 2 | 0 | — | 1 | InteractionReason (2) |
| `api/HisInteractionReason/Create` | riêng | 0 | 1 | 0 | — | 1 | InteractionReason (1) |
| `api/HisInteractionReason/Delete` | riêng | 0 | 1 | 0 | — | 1 | InteractionReason (1) |
| `api/HisInteractionReason/Get` | riêng | 0 | 1 | 1 | `HIS_INTERACTION_REASON` | 2 | AssignPrescriptionPK (1), InteractionReason (1) |
| `api/HisInteractionReason/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisInteractionReason/Update` | riêng | 0 | 1 | 0 | — | 1 | InteractionReason (1) |
| `api/HisInteractiveGrade/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | InteractiveGrade (2) |
| `api/HisInteractiveGrade/Create` | riêng | 0 | 1 | 0 | — | 1 | InteractiveGrade (1) |
| `api/HisInteractiveGrade/Delete` | riêng | 0 | 1 | 0 | — | 1 | InteractiveGrade (1) |
| `api/HisInteractiveGrade/Get` | riêng | 0 | 3 | 2 | `HIS_INTERACTIVE_GRADE` | 3 | InteractiveGrade (3), HIS.UC.ConflictActiveIngredent (1), HisImportAcinInteractive (1) |
| `api/HisInteractiveGrade/Update` | riêng | 0 | 1 | 0 | — | 1 | InteractiveGrade (1) |
| `api/HisInveImpMest/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisInveImpMest/Get` | chung | 0 | 1 | 0 | — | 1 | InveImpMestEdit (1) |
| `api/HisInveImpMest/GetView` | riêng | 0 | 1 | 0 | — | 1 | InveImpMestEdit (1) |
| `api/HisInveImpMest/Update` | chung | 0 | 1 | 0 | — | 1 | InveImpMestEdit (1) |
| `api/HisInvoice/Cancel` | riêng | 1 | 0 | 0 | — | 1 | InvoiceBook (1) |
| `api/HisInvoice/Create` | chung | 0 | 4 | 0 | — | 3 | InvoiceBook (2), InvoiceCreate (1), InvoiceCreateForTreatment (1) |
| `api/HisInvoice/Get` | riêng | 0 | 1 | 0 | — | 1 | HIS.UC.FormType (1) |
| `api/HisInvoice/GetView` | chung | 0 | 4 | 0 | — | 3 | InvoiceBook (2), InvoiceCreate (1), InvoiceCreateForTreatment (1) |
| `api/HisInvoice/UpdateInfo` | riêng | 1 | 0 | 0 | — | 1 | TransactionBillInfoEdit (1) |
| `api/HisInvoiceBook/Create` | chung | 0 | 2 | 0 | — | 1 | InvoiceBook (2) |
| `api/HisInvoiceBook/Delete` | chung | 0 | 2 | 0 | — | 1 | InvoiceBook (2) |
| `api/HisInvoiceBook/Get` | riêng | 0 | 1 | 0 | — | 1 | HIS.UC.FormType (1) |
| `api/HisInvoiceBook/GetView` | chung | 0 | 4 | 0 | — | 1 | InvoiceBook (4) |
| `api/HisInvoiceBook/Update` | riêng | 0 | 1 | 0 | — | 1 | InvoiceBook (1) |
| `api/HisInvoiceDetail/Get` | chung | 0 | 7 | 0 | — | 3 | InvoiceBook (5), InvoiceCreate (1), InvoiceCreateForTreatment (1) |
| `api/HisInvoicePrint/Create` | chung | 0 | 5 | 0 | — | 3 | InvoiceBook (3), InvoiceCreate (1), InvoiceCreateForTreatment (1) |
| `api/HisInvoicePrint/Get` | riêng | 0 | 1 | 0 | — | 1 | InvoiceBook (1) |
| `api/HisKsk/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | ServiceKsk (2) |
| `api/HisKsk/Create` | riêng | 1 | 0 | 0 | — | 1 | ServiceKsk (1) |
| `api/HisKsk/Delete` | riêng | 1 | 0 | 0 | — | 1 | ServiceKsk (1) |
| `api/HisKsk/Get` | riêng | 4 | 0 | 4 | `HIS_KSK` | 6 | AssignService (2), HisImportKsk (2), HisImpKskService (1), KskServiceEditList (1), Library.PrintServiceReqTreatment (1), ServiceKsk (1) |
| `api/HisKsk/Update` | riêng | 1 | 0 | 0 | — | 1 | ServiceKsk (1) |
| `api/HisKskAccess/AssignEmployee` | riêng | 1 | 0 | 0 | — | 1 | KskContract (1) |
| `api/HisKskAccess/Get` | riêng | 1 | 0 | 0 | — | 1 | KskContract (1) |
| `api/HisKskContract/ChangeLock` | riêng | 2 | 2 | 0 | — | 2 | HisKskContract (2), KskContract (2) |
| `api/HisKskContract/Create` | riêng | 0 | 2 | 0 | — | 2 | HisKskContract (1), KskContract (1) |
| `api/HisKskContract/Delete` | riêng | 0 | 2 | 0 | — | 2 | HisKskContract (1), KskContract (1) |
| `api/HisKskContract/Get` | chung | 3 | 4 | 12 | `HIS_KSK_CONTRACT` | 13 | HisKskContract (3), KskInfomantionOfficials (3), EnterKskInfomantion (2), ReportAll (2), ConnectionTest (1), EnterKskInfomantionQD831 (1), EnterKskInfomantionVer2 (1), HIS.UC.FormType (1), Library.PrintServiceReqTreatment (1), LocalCacheManager (1), ReportCreate (1), ReportTypeList (1), SAR.Desktop.Plugins.SarRetyFofi (1) |
| `api/HisKskContract/GetView` | riêng | 10 | 2 | 1 | `V_HIS_KSK_CONTRACT` | 10 | HIS.UC.KskContract (2), KskContract (2), TreatmentList (2), ApproveKskTreatment (1), CallPatientTypeAlter (1), ExecuteRoom (1), HIS.Desktop (1), HisImportKsk (1), KskContractTestResultPrint (1), ServiceKsk (1) |
| `api/HisKskContract/Import` | riêng | 1 | 0 | 0 | — | 1 | HisImportKsk (1) |
| `api/HisKskContract/ServiceEdit` | riêng | 0 | 1 | 0 | — | 1 | KskServiceEditList (1) |
| `api/HisKskContract/Update` | riêng | 0 | 2 | 0 | — | 2 | HisKskContract (1), KskContract (1) |
| `api/HisKskDriver/Create` | riêng | 1 | 0 | 0 | — | 1 | HisKskDriverCreate (1) |
| `api/HisKskDriver/Get` | riêng | 4 | 0 | 0 | — | 3 | HisKskDriverCreate (2), ExamServiceReqExecute (1), TreatmentList (1) |
| `api/HisKskDriver/GetView` | riêng | 2 | 0 | 0 | — | 2 | HisKskDriverCreate (1), HisKskDriverList (1) |
| `api/HisKskDriver/Sync` | riêng | 3 | 0 | 0 | — | 2 | HisKskDriverList (2), HisKskDriverCreate (1) |
| `api/HisKskDriver/Update` | riêng | 1 | 0 | 0 | — | 1 | HisKskDriverCreate (1) |
| `api/HisKskGeneral/Get` | riêng | 4 | 0 | 0 | — | 3 | EnterKskInfomantion (2), KskInfomantionOfficials (1), TreatmentList (1) |
| `api/HisKskOccupational/Get` | riêng | 1 | 0 | 0 | — | 1 | EnterKskInfomantion (1) |
| `api/HisKskOverEighteen/Get` | riêng | 1 | 0 | 0 | — | 1 | TreatmentList (1) |
| `api/HisKskProfile/GetFull` | riêng | 3 | 0 | 0 | — | 2 | EnterKskInfomantionQD831 (2), KskSyncListQD831 (1) |
| `api/HisKskProfile/GetView` | riêng | 2 | 0 | 0 | — | 1 | KskSyncListQD831 (2) |
| `api/HisKskProfile/SaveExam` | riêng | 1 | 0 | 0 | — | 1 | EnterKskInfomantionQD831 (1) |
| `api/HisKskProfile/SaveSyncResult` | riêng | 1 | 0 | 0 | — | 1 | KskSyncListQD831 (1) |
| `api/HisKskService/CopyByKsk` | riêng | 1 | 0 | 0 | — | 1 | ServiceKsk (1) |
| `api/HisKskService/CopyByService` | riêng | 1 | 0 | 0 | — | 1 | ServiceKsk (1) |
| `api/HisKskService/CreateList` | riêng | 3 | 0 | 0 | — | 2 | ServiceKsk (2), HisImpKskService (1) |
| `api/HisKskService/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | ServiceKsk (2) |
| `api/HisKskService/Get` | riêng | 5 | 0 | 4 | `HIS_KSK_SERVICE` | 6 | ServiceKsk (4), AssignService (1), HisImpKskService (1), HisImportKsk (1), KskServiceEditList (1), Library.PrintServiceReqTreatment (1) |
| `api/HisKskService/UpdateList` | riêng | 2 | 0 | 0 | — | 1 | ServiceKsk (2) |
| `api/HisKskSync/GetKskData` | riêng | 4 | 0 | 0 | — | 4 | EnterKskInfomantionQD831 (1), EnterKskInfomantionVer2 (1), KskSyncList (1), TreatmentList (1) |
| `api/HisKskSync/GetView` | riêng | 4 | 0 | 0 | — | 2 | KskSyncList (3), VlgPortalLookup (1) |
| `api/HisKskSync/SaveSyncResult` | riêng | 1 | 0 | 0 | — | 1 | KskSyncList (1) |
| `api/HisKskSytHcm/Create` | riêng | 0 | 1 | 0 | — | 1 | EnterKskInfomantionVer2 (1) |
| `api/HisKskSytHcm/Get` | riêng | 1 | 1 | 0 | — | 2 | EnterKskInfomantionVer2 (1), KskSyncList (1) |
| `api/HisKskSytHcm/Update` | riêng | 0 | 1 | 0 | — | 1 | EnterKskInfomantionVer2 (1) |
| `api/HisKskUnderEighteen/Get` | riêng | 1 | 0 | 0 | — | 1 | TreatmentList (1) |
| `api/HisKskUnderSix/Get` | riêng | 1 | 0 | 0 | — | 1 | TreatmentList (1) |
| `api/HisKskUneiVaty/Get` | riêng | 1 | 0 | 0 | — | 1 | EnterKskInfomantionVer2 (1) |
| `api/HisLicenseClass/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | LicenseClass (2) |
| `api/HisLicenseClass/Create` | riêng | 0 | 1 | 0 | — | 1 | LicenseClass (1) |
| `api/HisLicenseClass/Delete` | riêng | 0 | 1 | 0 | — | 1 | LicenseClass (1) |
| `api/HisLicenseClass/Get` | riêng | 1 | 3 | 3 | `HIS_LICENSE_CLASS` | 3 | LicenseClass (4), EnterKskInfomantionVer2 (2), HisKskDriverCreate (1) |
| `api/HisLicenseClass/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisLicenseClass/Update` | riêng | 0 | 1 | 0 | — | 1 | LicenseClass (1) |
| `api/HisLiquExpMest/Create` | riêng | 0 | 1 | 0 | — | 1 | AllocateLiquExpMestCreate (1) |
| `api/HisLiquExpMest/GetView` | riêng | 0 | 1 | 0 | — | 1 | AllocateLiquExpMestCreate (1) |
| `api/HisLocationStore/Changelock` | riêng | 2 | 0 | 0 | — | 1 | LocationTreatment (2) |
| `api/HisLocationStore/Create` | riêng | 1 | 0 | 0 | — | 1 | LocationTreatment (1) |
| `api/HisLocationStore/Delete` | riêng | 1 | 0 | 0 | — | 1 | LocationTreatment (1) |
| `api/HisLocationStore/Get` | riêng | 2 | 0 | 4 | `HIS_LOCATION_STORE` | 3 | MedicalStoreV2 (3), LocationTreatment (2), HisDataStore (1) |
| `api/HisLocationStore/Update` | riêng | 1 | 0 | 0 | — | 1 | LocationTreatment (1) |
| `api/HisLostExpMest/Create` | riêng | 0 | 1 | 0 | — | 1 | AllocateLostExpMestCreate (1) |
| `api/HisLostExpMest/GetView` | riêng | 0 | 3 | 0 | — | 1 | AllocateLostExpMestCreate (3) |
| `api/HisMachine/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisMachine (2) |
| `api/HisMachine/Create` | riêng | 0 | 1 | 0 | — | 1 | HisMachine (1) |
| `api/HisMachine/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisMachineImport (1) |
| `api/HisMachine/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMachine (1) |
| `api/HisMachine/Get` | riêng | 8 | 5 | 39 | `HIS_MACHINE` | 22 | ServiceExecute (10), KidneyShiftSchedule (6), SurgServiceReqExecute (6), HisMachine (4), ExportXmlQD130 (3), HisMachineImport (3), SurgServiceReqExecute2 (3), ExecuteRoom (2), HisExpMestLaboratory (2), BrowseExportTicket (1), ConnectionTest (1), ContentSubclinical (1), ExpMestViewDetail (1), HIS.UC.FormType (1), HisMachineInspection (1), HisMachineServMaty (1), Library.XmlPrecheck (1), ReportAll (1), ServiceMachine (1), ServiceReqList (1), ServiceReqResultView (1), TestServiceReqExcute (1) |
| `api/HisMachine/GetCounter` | riêng | 3 | 0 | 0 | — | 3 | ConnectionTest (1), ExecuteRoom (1), TestServiceReqExcute (1) |
| `api/HisMachine/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMachine (1) |
| `api/HisMachineInspection/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisMachineInspection (2) |
| `api/HisMachineInspection/Create` | riêng | 0 | 1 | 0 | — | 1 | HisMachineInspection (1) |
| `api/HisMachineInspection/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMachineInspection (1) |
| `api/HisMachineInspection/Get` | suy từ cache | 0 | 0 | 3 | `HIS_MACHINE_INSPECTION` | 1 | HisMachine (3) |
| `api/HisMachineInspection/GetView` | riêng | 0 | 2 | 0 | — | 1 | HisMachineInspection (2) |
| `api/HisMachineInspection/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMachineInspection (1) |
| `api/HisMachineServMaty/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisMachineServMaty (1) |
| `api/HisMachineServMaty/DeleteList` | riêng | 1 | 0 | 0 | — | 1 | HisMachineServMaty (1) |
| `api/HisMachineServMaty/Get` | riêng | 2 | 0 | 0 | — | 1 | HisMachineServMaty (2) |
| `api/HisMachineServMaty/UpdateList` | riêng | 1 | 0 | 0 | — | 1 | HisMachineServMaty (1) |
| `api/HisManuExpMest/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisManuExpMest/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisManufacturer/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisManufacturer/HIS.Desktop.Plugins.HisPackingType (2) |
| `api/HisManufacturer/Create` | chung | 0 | 1 | 0 | — | 1 | HisManufacturer/HIS.Desktop.Plugins.HisPackingType (1) |
| `api/HisManufacturer/CreateList` | riêng | 2 | 1 | 0 | — | 3 | HisImportMaterialType (1), HisImportMedicineType (1), ImportHisManufacturer (1) |
| `api/HisManufacturer/Delete` | riêng | 0 | 2 | 0 | — | 1 | HisManufacturer/HIS.Desktop.Plugins.HisPackingType (2) |
| `api/HisManufacturer/Get` | chung | 1 | 4 | 53 | `HIS_MANUFACTURER` | 17 | HisMedicalContractCreate (10), BidCreate (5), BidUpdate (5), MaterialTypeCreate (5), MedicineTypeCreate (5), HisImportMaterialType (4), ImpMestCreate (4), HisImportMedicineType (3), HisMedicalContractImport (3), HisImportBid (2), HisManufacturer/HIS.Desktop.Plugins.HisPackingType (2), Import (2), LocalCacheManager (2), MediStockSummary (2), MediStockSummaryByExpireDate (2), ExportMediMatePriceList (1), ImportHisManufacturer (1) |
| `api/HisManufacturer/Update` | riêng | 0 | 1 | 0 | — | 1 | HisManufacturer/HIS.Desktop.Plugins.HisPackingType (1) |
| `api/HisManuImpMest/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisManuImpMest/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisManuImpMest/GetView` | chung | 0 | 2 | 0 | — | 1 | HisManuImportMestMedicine (2) |
| `api/HisManuImpMest/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisManuImpMest/UpdateInfo` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMaterial/Get` | riêng | 49 | 4 | 2 | `HIS_MATERIAL` | 27 | ImpMestCreate (7), ImpMestLookup (7), ImpMestViewDetail (7), ExpMestViewDetail (4), Bordereau (2), BrowseExportTicket (2), CallPatientTypeAlter (2), ConfirmPresBlood (2), HisImportMestMedicine (2), HisRoleUser (2), ManuImpMestUpdate (2), AnticipateCreate (1), AssignPrescriptionPK (1), ExpMestChmsCreate (1), ExpMestChmsUpdate (1), ExpMestSaleCreate (1), ExportMediMatePriceList (1), IdentityMaterialInformation (1), InitImpMestEdit (1), InveImpMestEdit (1), MaterialUseCount (1), MobaSaleCreate (1), OtherImpMestUpdate (1), PackingMaterial (1), PatientPackageRegister (1), RadixChangeCabinet (1), ServiceReqList (1) |
| `api/HisMaterial/GetIn2StockMaterial` | riêng | 1 | 0 | 0 | — | 1 | ExpMestChmsCreate (1) |
| `api/HisMaterial/GetInStockMaterial` | riêng | 2 | 3 | 0 | — | 5 | AllocateExpeExpMestCreate (1), AllocateLiquExpMestCreate (1), AllocateLostExpMestCreate (1), ExpMestChmsUpdate (1), ExpMestOtherExport (1) |
| `api/HisMaterial/GetInStockMaterialWithTypeTree` | chung | 2 | 11 | 0 | — | 9 | MediStockSummary (3), AnticipateCreate (2), AnticipateCreateV2 (2), AnticipateUpdate (1), ExportMediMatePriceList (1), MedicineMediStockSummary (1), MediStockInventory (1), MediStockSummaryByExpireDate (1), MediStockSummaryWithImpExp (1) |
| `api/HisMaterial/GetInStockMaterialWithTypeTreeOrderByExpiredDate` | chung | 0 | 1 | 0 | — | 1 | MediStockSummaryByExpireDate (1) |
| `api/HisMaterial/GetView` | chung | 5 | 3 | 1 | `V_HIS_MATERIAL` | 9 | BrowseExportTicket (1), HisImpMestMediMate (1), HisMaterialPaty (1), ImpMestCreate (1), ImpMestLookup (1), ImpMestViewDetail (1), MedicineSaleBill (1), MediStockSummary (1), MediStockSummaryByExpireDate (1) |
| `api/HisMaterial/GetView1` | chung | 2 | 3 | 0 | — | 4 | MaterialList (2), HIS.UC.FormType (1), MaterialUpdate (1), ReportAll (1) |
| `api/HisMaterial/GetView2` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisMaterial/Lock` | chung | 3 | 1 | 0 | — | 4 | AnticipateCreateV2 (1), MaterialList (1), MediStockSummary (1), MediStockSummaryWithImpExp (1) |
| `api/HisMaterial/ReturnAvailable` | riêng | 0 | 1 | 0 | — | 1 | MediStockSummary (1) |
| `api/HisMaterial/UnLock` | chung | 0 | 1 | 0 | — | 1 | MaterialList (1) |
| `api/HisMaterial/Unlock` | riêng | 1 | 0 | 0 | — | 1 | MediStockSummary (1) |
| `api/HisMaterial/Update` | chung | 0 | 1 | 0 | — | 1 | MaterialUpdate (1) |
| `api/HisMaterialBean/Get` | riêng | 0 | 8 | 0 | — | 6 | ExpMestSaleCreate (3), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), ExpMestSaleCreateV2 (1) |
| `api/HisMaterialBean/GetView` | riêng | 1 | 4 | 0 | — | 4 | HIS.UC.FormType (2), ApproveExpMestBCS (1), AssignPrescriptionCLS (1), AssignPrescriptionPK (1) |
| `api/HisMaterialBean/GetView1` | riêng | 4 | 3 | 0 | — | 6 | AssignPrescriptionPK (2), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), BrowseExportTicket (1), ExpMestOtherExport (1) |
| `api/HisMaterialBean/Release` | riêng | 0 | 6 | 0 | — | 6 | AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), ExpMestSaleCreate (1), ExpMestSaleCreateV2 (1) |
| `api/HisMaterialBean/ReleaseAll` | riêng | 1 | 16 | 0 | — | 7 | AssignPrescriptionCLS (3), AssignPrescriptionKidney (3), AssignPrescriptionPK (3), AssignPrescriptionYHCT (3), ExpMestSaleCreate (3), ExpMestSaleCreateV2 (1), PharmacyCashier (1) |
| `api/HisMaterialBean/ReleaseByMaterial` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisMaterialBean/Take` | riêng | 6 | 6 | 0 | — | 7 | AssignPrescriptionKidney (2), AssignPrescriptionYHCT (2), ExpMestSaleCreate (2), ExpMestSaleCreateV2 (2), PharmacyCashier (2), AssignPrescriptionCLS (1), AssignPrescriptionPK (1) |
| `api/HisMaterialBean/TakeByMaterial` | riêng | 0 | 2 | 0 | — | 2 | AssignPrescriptionCLS (1), AssignPrescriptionPK (1) |
| `api/HisMaterialBean/TakeBySerialAndPatientType` | riêng | 0 | 6 | 0 | — | 3 | AssignPrescriptionCLS (2), AssignPrescriptionKidney (2), AssignPrescriptionPK (2) |
| `api/HisMaterialBean/TakeList` | riêng | 1 | 11 | 0 | — | 7 | AssignPrescriptionYHCT (3), AssignPrescriptionCLS (2), AssignPrescriptionKidney (2), AssignPrescriptionPK (2), ExpMestSaleCreate (1), ExpMestSaleCreateV2 (1), PharmacyCashier (1) |
| `api/HisMaterialPaty/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisMaterialPaty (2) |
| `api/HisMaterialPaty/Create` | riêng | 0 | 1 | 0 | — | 1 | HisMaterialPaty (1) |
| `api/HisMaterialPaty/CreateList` | riêng | 1 | 0 | 0 | — | 1 | Import (1) |
| `api/HisMaterialPaty/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMaterialPaty (1) |
| `api/HisMaterialPaty/Get` | riêng | 6 | 5 | 3 | `HIS_MATERIAL_PATY` | 12 | HisMaterialPaty (2), ImpMestCreate (2), ExpMestSaleCreate (1), ExpMestSaleCreateV2 (1), ImpMestLookup (1), ImpMestViewDetail (1), InitImpMestEdit (1), InveImpMestEdit (1), ManuImpMestUpdate (1), MediStockSummary (1), OtherImpMestUpdate (1), PharmacyCashier (1) |
| `api/HisMaterialPaty/GetOfLast` | riêng | 2 | 0 | 0 | — | 1 | ImpMestCreate (2) |
| `api/HisMaterialPaty/GetView` | riêng | 5 | 1 | 2 | `V_HIS_MATERIAL_PATY` | 8 | ExpMestChmsCreate (1), ExpMestViewDetail (1), ExportMediMatePriceList (1), HisImportMestMedicine (1), HisMaterialPaty (1), ImpMestLookup (1), ImpMestViewDetail (1), PackingMaterial (1) |
| `api/HisMaterialPaty/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMaterialPaty (1) |
| `api/HisMaterialType/ChangeLock` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMaterialType/Create` | chung | 0 | 1 | 0 | — | 1 | MaterialTypeCreate (1) |
| `api/HisMaterialType/CreateList` | riêng | 2 | 0 | 0 | — | 2 | HisImportMaterialType (1), Import (1) |
| `api/HisMaterialType/CreateParent` | riêng | 0 | 1 | 0 | — | 1 | MaterialTypeCreateParent (1) |
| `api/HisMaterialType/Delete` | chung | 1 | 1 | 0 | — | 1 | MaterialType (1) |
| `api/HisMaterialType/Get` | chung | 10 | 4 | 99 | `HIS_MATERIAL_TYPE` | 35 | Library.PrintBordereau (33), MaterialTypeCreate (14), MatyMaty (6), ExpMestChmsCreate (5), ExportXmlQD130 (5), MetyMaty (4), AnticipateCreateV2 (3), ExpMestDepaCreate (3), ExportXmlQD4210 (3), MediStockSummary (3), MediStockSummaryByExpireDate (3), MediStockSummaryWithImpExp (3), Bordereau (2), ExpMestDepaUpdate (2), HisMedicalContractImport (2), LocalCacheManager (2), MediStockInventory (2), BaseCompensationCreate (1), BedRoomPartial (1), DepartmentExpeMaty (1), DispenseMedicine (1), EquipmentSet (1), ExpMestChmsUpdate (1), ExpMestOtherExport (1), ExpMestViewDetail (1), HisMestMatyDepaList (1), HisQcNormation (1), HisServiceReqMaty (1), IdentityMaterialInformation (1), ImpMestCreate (1), Library.PrintTestTotal (1), Library.XmlPrecheck (1), PublicMedicineByPhased (1), RadixChangeCabinet (1), SurgServiceReqExecute (1) |
| `api/HisMaterialType/GetInHospitalMaterialType` | riêng | 2 | 0 | 0 | — | 2 | ExpMestSaleCreate (1), MedicineMediStockSummary (1) |
| `api/HisMaterialType/GetInStockMaterialType` | chung | 5 | 13 | 0 | — | 15 | ApproveExpMestBCS (2), BrowseExportTicket (2), CompensationByBaseCreate (2), AggrApprove (1), BaseCompensationBillCreate (1), ExpMestChmsCreate (1), ExpMestDepaCreate (1), ExpMestDepaUpdate (1), ExpMestSaleCreate (1), ExpMestSaleCreateV2 (1), ExpMestSaleEdit (1), HisExpMestLaboratory (1), MedicineMediStockSummaryVertical (1), PharmacyCashier (1), RadixChangeCabinet (1) |
| `api/HisMaterialType/GetInStockMaterialTypeWithBaseInfo` | riêng | 1 | 0 | 0 | — | 1 | RadixChangeCabinet (1) |
| `api/HisMaterialType/GetInStockMaterialTypeWithImpStock` | riêng | 1 | 0 | 0 | — | 1 | ExpMestChmsCreate (1) |
| `api/HisMaterialType/GetPriceLists` | riêng | 1 | 0 | 0 | — | 1 | ExportMediMatePriceList (1) |
| `api/HisMaterialType/GetStockByWarehouseVertical` | riêng | 1 | 0 | 0 | — | 1 | MedicineMediStockSummaryVertical (1) |
| `api/HisMaterialType/GetView` | chung | 11 | 6 | 396 | `MedicineMaterialTypeComboADO`, `V_HIS_MATERIAL_TYPE` | 99 | ExpMestViewDetail (30), AssignPrescriptionPK (24), ExpMestDepaCreate (18), ExpMestDepaUpdate (17), AssignPrescriptionCLS (16), AssignPrescriptionYHCT (16), ImpMestCreate (12), LocalCacheManager (12), AggrExpMestPrintFilter (11), AggrImpMestPrintFilter (11), BrowseExportTicket (10), AssignPrescriptionKidney (9), ExportMediMatePriceList (9), ImpMestViewDetail (9), ConfirmPresBlood (8), ImpMestLookup (8), RadixChangeCabinet (8), TrackingCreate (7), BaseCompensationCreate (6), CompensationByBaseCreate (6), ExpMestChmsCreate (6), ExpMestChmsUpdate (6), BidUpdate (5), ExpMestDetailBCS (5), PackingMaterial (5), AnticipateCreate (4), AnticipateCreateV2 (4), ExpMestBCSCreate (4), HisMedicalContractCreate (4), Import (4), ManuImpMestUpdate (4), MaterialType (4), MediStockSummary (4), ApproveExpMestBCS (3), BidCreate (3), Bordereau (3), ExpMestSaleCreate (3), HIS.Desktop (3), HIS.Desktop.LocalStorage.BackendData (3), HisImportMaterialType (3), HisMestMatyDepaList (3), MediStockSummaryWithImpExp (3), PublicMedicineByDate (3), ServiceReqList (3), AntibioticRequestList (2), AnticipateUpdate (2), CallPatientTypeAlter (2), DispenseMedicine (2), ExamServiceReqExecute (2), ExpMestOtherExport (2), HisExpMestLaboratory (2), HisExpMestTemplate (2), HisExportMestMedicine (2), HisTrackingList (2), ImpHisMediStockMaty (2), InitImpMestEdit (2), InveImpMestEdit (2), Library.DrugInterventionInfo (2), Library.PrintPrescription (2), MaterialTypeCreate (2), OtherImpMestUpdate (2), PatientPackageRegister (2), PublicMedicineGeneral (2), AggrApprove (1), AggrMobaImpMests (1), ApprovalExamSpecialist (1), ApproveAggrImpMest (1), BidDetail (1), CreateTransReqQR (1), ElectronicBillTotal (1), ExpMestAggregate (1), ExpMestAggrExam (1), HIS.UC.FormType (1), HisImpMestMediMate (1), HisImportBid (1), HisMachineServMaty (1), HisMedicalContractList (1), HisServicePatyList (1), HisTestIndex (1), HistoryMaterial (1), Library.ElectronicBill (1), Library.IntegrateAssignPrescription (1), Library.PrintBordereau (1), Library.PrintPublicMedicines (1), MaterialUseCount (1), MedicineMediStockSummaryVertical (1), MediStockMatyList (1), MPS.Processor.Mps000049 (1), MPS.Processor.Mps000132 (1), MPS.Processor.Mps000132.PDO (1), MPS.Processor.Mps000201 (1), PharmacyCashier (1), Prepare (1), PublicServiceBedRoom (1), PublicServices_NT (1), ReportAll (1), ServiceMaty (1), ServiceReqPatient (1), TrackingInMediRecord (1) |
| `api/HisMaterialType/GetViewDynamic` | riêng | 0 | 2 | 0 | — | 2 | AnticipateCreateV2 (1), MaterialType (1) |
| `api/HisMaterialType/GetViewZip` | riêng | 1 | 0 | 381 | `V_HIS_MATERIAL_TYPE` | 93 | ExpMestViewDetail (30), AssignPrescriptionPK (23), ExpMestDepaCreate (18), ExpMestDepaUpdate (17), AssignPrescriptionCLS (15), AssignPrescriptionYHCT (14), ImpMestCreate (12), AggrExpMestPrintFilter (11), AggrImpMestPrintFilter (11), BrowseExportTicket (10), AssignPrescriptionKidney (9), ConfirmPresBlood (8), ExportMediMatePriceList (8), RadixChangeCabinet (8), ImpMestViewDetail (7), TrackingCreate (7), BaseCompensationCreate (6), CompensationByBaseCreate (6), ExpMestChmsCreate (6), ExpMestChmsUpdate (6), ImpMestLookup (6), BidUpdate (5), ExpMestDetailBCS (5), PackingMaterial (5), AnticipateCreateV2 (4), ExpMestBCSCreate (4), HisMedicalContractCreate (4), Import (4), ManuImpMestUpdate (4), MediStockSummary (4), AnticipateCreate (3), ApproveExpMestBCS (3), BidCreate (3), Bordereau (3), ExpMestSaleCreate (3), HisImportMaterialType (3), HisMestMatyDepaList (3), MaterialType (3), MediStockSummaryWithImpExp (3), PublicMedicineByDate (3), ServiceReqList (3), AntibioticRequestList (2), CallPatientTypeAlter (2), DispenseMedicine (2), ExamServiceReqExecute (2), ExpMestOtherExport (2), HIS.Desktop (2), HIS.Desktop.LocalStorage.BackendData (2), HisExpMestLaboratory (2), HisExpMestTemplate (2), HisExportMestMedicine (2), HisTrackingList (2), ImpHisMediStockMaty (2), InitImpMestEdit (2), InveImpMestEdit (2), Library.DrugInterventionInfo (2), Library.PrintPrescription (2), LocalCacheManager (2), OtherImpMestUpdate (2), PatientPackageRegister (2), PublicMedicineGeneral (2), AggrApprove (1), AggrMobaImpMests (1), AnticipateUpdate (1), ApprovalExamSpecialist (1), ApproveAggrImpMest (1), BidDetail (1), CreateTransReqQR (1), ElectronicBillTotal (1), ExpMestAggregate (1), ExpMestAggrExam (1), HisImpMestMediMate (1), HisImportBid (1), HisMedicalContractList (1), HisServicePatyList (1), HisTestIndex (1), HistoryMaterial (1), Library.ElectronicBill (1), Library.IntegrateAssignPrescription (1), Library.PrintBordereau (1), Library.PrintPublicMedicines (1), MaterialUseCount (1), MedicineMediStockSummaryVertical (1), MPS.Processor.Mps000049 (1), MPS.Processor.Mps000132 (1), MPS.Processor.Mps000132.PDO (1), MPS.Processor.Mps000201 (1), PharmacyCashier (1), PublicServiceBedRoom (1), PublicServices_NT (1), ReportAll (1), ServiceReqPatient (1), TrackingInMediRecord (1) |
| `api/HisMaterialType/Lock` | riêng | 1 | 0 | 0 | — | 1 | MaterialType (1) |
| `api/HisMaterialType/Unlock` | riêng | 1 | 0 | 0 | — | 1 | MaterialType (1) |
| `api/HisMaterialType/update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMaterialType/UpdateMap` | riêng | 1 | 0 | 0 | — | 1 | MaterialTypeCreate (1) |
| `api/HisMaterialType/UpdateSdo` | riêng | 1 | 0 | 0 | — | 1 | MaterialTypeCreate (1) |
| `api/HisMaterialTypeMap/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisMaterialTypeMap (2) |
| `api/HisMaterialTypeMap/Create` | riêng | 0 | 1 | 0 | — | 1 | HisMaterialTypeMap (1) |
| `api/HisMaterialTypeMap/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMaterialTypeMap (1) |
| `api/HisMaterialTypeMap/Get` | riêng | 1 | 3 | 3 | `HIS_MATERIAL_TYPE_MAP` | 3 | HisMaterialTypeMap (3), HisImportBid (2), MaterialTypeCreate (2) |
| `api/HisMaterialTypeMap/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMaterialTypeMap (1) |
| `api/HisMatyMaty/CreateList` | riêng | 1 | 0 | 0 | — | 1 | MatyMaty (1) |
| `api/HisMatyMaty/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | MatyMaty (2) |
| `api/HisMatyMaty/Get` | riêng | 4 | 0 | 0 | — | 2 | MatyMaty (3), PackingMaterial (1) |
| `api/HisMatyMaty/UpdateList` | riêng | 2 | 0 | 0 | — | 1 | MatyMaty (2) |
| `api/HisMedicalAssessment/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisMedicalAssessment (1) |
| `api/HisMedicalAssessment/Get` | riêng | 1 | 0 | 0 | — | 1 | HisMedicalAssessment (1) |
| `api/HisMedicalAssessment/GetView` | riêng | 4 | 0 | 0 | — | 3 | ExportXmlQD130 (2), HisMedicalAssessment (1), Library.XmlPrecheck (1) |
| `api/HisMedicalAssessment/Save` | riêng | 1 | 0 | 0 | — | 1 | HisMedicalAssessment (1) |
| `api/HisMedicalContract/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisMedicalContractList (2) |
| `api/HisMedicalContract/CreateSdo` | riêng | 1 | 0 | 0 | — | 1 | HisMedicalContractCreate (1) |
| `api/HisMedicalContract/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisMedicalContractList (1) |
| `api/HisMedicalContract/Get` | riêng | 3 | 0 | 3 | `HIS_MEDICAL_CONTRACT` | 3 | HisSuggestedPayment (4), HisMedicalContractCreate (1), ImpMestCreate (1) |
| `api/HisMedicalContract/GetView` | riêng | 18 | 1 | 0 | — | 6 | ImpMestCreate (5), ImpMestLookup (5), ImpMestViewDetail (5), HisMedicalContractList (2), HisMedicalContractCreate (1), HisMedicalContractImport (1) |
| `api/HisMedicalContract/Import` | riêng | 0 | 1 | 0 | — | 1 | HisMedicalContractImport (1) |
| `api/HisMedicalContract/UpdateSdo` | riêng | 1 | 0 | 0 | — | 1 | HisMedicalContractCreate (1) |
| `api/HisMedicine/Get` | riêng | 48 | 4 | 2 | `HIS_MEDICINE` | 27 | ImpMestCreate (6), ImpMestLookup (6), ImpMestViewDetail (6), ContactDrugstore (4), ExpMestViewDetail (3), Bordereau (2), BrowseExportTicket (2), CallPatientTypeAlter (2), ConfirmPresBlood (2), HisImportMestMedicine (2), HisRoleUser (2), ManuImpMestUpdate (2), AnticipateCreate (1), DispenseMedicine (1), ExpMestChmsCreate (1), ExpMestChmsUpdate (1), ExportMediMatePriceList (1), HisAdr (1), InitImpMestEdit (1), InveImpMestEdit (1), MedicineUpdate (1), MobaSaleCreate (1), MPS.Processor.Mps000146 (1), OtherImpMestUpdate (1), PatientPackageRegister (1), RadixChangeCabinet (1), TrackImmunizationHistoryInfor (1) |
| `api/HisMedicine/get` | riêng | 1 | 0 | 0 | — | 1 | ImpMestCreate (1) |
| `api/HisMedicine/GetIn2StockMedicine` | riêng | 1 | 0 | 0 | — | 1 | ExpMestChmsCreate (1) |
| `api/HisMedicine/GetInStockMedicine` | riêng | 8 | 3 | 0 | — | 8 | ExpMestOtherExport (2), RegisterVaccination (2), Vaccination (2), AllocateExpeExpMestCreate (1), AllocateLiquExpMestCreate (1), AllocateLostExpMestCreate (1), ExpMestChmsUpdate (1), ExpMestVitaminA (1) |
| `api/HisMedicine/GetInStockMedicineWithTypeTree` | chung | 2 | 11 | 0 | — | 9 | MediStockSummary (3), AnticipateCreate (2), AnticipateCreateV2 (2), AnticipateUpdate (1), ExportMediMatePriceList (1), MedicineMediStockSummary (1), MediStockInventory (1), MediStockSummaryByExpireDate (1), MediStockSummaryWithImpExp (1) |
| `api/HisMedicine/GetInStockMedicineWithTypeTreeOrderByExpiredDate` | chung | 0 | 1 | 0 | — | 1 | MediStockSummaryByExpireDate (1) |
| `api/HisMedicine/GetView` | chung | 7 | 3 | 0 | — | 10 | HisImpMestMediMate (1), HisMedicinePaty (1), HisTreatmentRecordChecking (1), ImpMestCreate (1), ImportHisMedicinePaty (1), InfusionList (1), MedicineSaleBill (1), MediReactCreate (1), MediStockSummary (1), MediStockSummaryByExpireDate (1) |
| `api/HisMedicine/GetView1` | chung | 2 | 3 | 0 | — | 4 | MedicineList (2), HIS.UC.FormType (1), MedicineUpdate (1), ReportAll (1) |
| `api/HisMedicine/GetView2` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisMedicine/Lock` | chung | 3 | 1 | 0 | — | 4 | AnticipateCreateV2 (1), MedicineList (1), MediStockSummary (1), MediStockSummaryWithImpExp (1) |
| `api/HisMedicine/ReturnAvailable` | riêng | 0 | 1 | 0 | — | 1 | MediStockSummary (1) |
| `api/HisMedicine/UnLock` | chung | 0 | 1 | 0 | — | 1 | MedicineList (1) |
| `api/HisMedicine/Unlock` | riêng | 1 | 0 | 0 | — | 1 | MediStockSummary (1) |
| `api/HisMedicine/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMedicine/UpdateSdo` | riêng | 2 | 0 | 0 | — | 1 | MedicineUpdate (2) |
| `api/HisMedicineAcinType/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisMedicineBean/Get` | riêng | 0 | 6 | 0 | — | 4 | ExpMestSaleCreate (3), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), ExpMestSaleCreateV2 (1) |
| `api/HisMedicineBean/GetView` | riêng | 1 | 4 | 0 | — | 4 | HIS.UC.FormType (2), ApproveExpMestBCS (1), AssignPrescriptionCLS (1), AssignPrescriptionPK (1) |
| `api/HisMedicineBean/GetView1` | riêng | 2 | 1 | 0 | — | 3 | AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1) |
| `api/HisMedicineBean/Release` | riêng | 0 | 6 | 0 | — | 6 | AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), ExpMestSaleCreate (1), ExpMestSaleCreateV2 (1) |
| `api/HisMedicineBean/ReleaseAll` | riêng | 1 | 16 | 0 | — | 7 | AssignPrescriptionCLS (3), AssignPrescriptionKidney (3), AssignPrescriptionPK (3), AssignPrescriptionYHCT (3), ExpMestSaleCreate (3), ExpMestSaleCreateV2 (1), PharmacyCashier (1) |
| `api/HisMedicineBean/ReleaseByMedicine` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisMedicineBean/Take` | riêng | 6 | 6 | 0 | — | 7 | AssignPrescriptionKidney (2), AssignPrescriptionYHCT (2), ExpMestSaleCreate (2), ExpMestSaleCreateV2 (2), PharmacyCashier (2), AssignPrescriptionCLS (1), AssignPrescriptionPK (1) |
| `api/HisMedicineBean/TakeByMedicine` | riêng | 0 | 2 | 0 | — | 2 | AssignPrescriptionCLS (1), AssignPrescriptionPK (1) |
| `api/HisMedicineBean/TakeList` | riêng | 1 | 11 | 0 | — | 7 | AssignPrescriptionYHCT (3), AssignPrescriptionCLS (2), AssignPrescriptionKidney (2), AssignPrescriptionPK (2), ExpMestSaleCreate (1), ExpMestSaleCreateV2 (1), PharmacyCashier (1) |
| `api/HisMedicineGroup/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisMedicineGroup (2) |
| `api/HisMedicineGroup/Create` | riêng | 0 | 1 | 0 | — | 1 | HisMedicineGroup (1) |
| `api/HisMedicineGroup/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMedicineGroup (1) |
| `api/HisMedicineGroup/Get` | chung | 0 | 4 | 69 | `HIS_MEDICINE_GROUP` | 31 | ExpMestViewDetail (11), Library.PrintPrescription (8), MPS.Processor.Mps000062 (7), AggrImpMestPrintFilter (6), MedicineTypeCreate (4), BaseCompensationCreate (3), ExpMestDetailBCS (3), HisMedicineGroup (3), AggrExpMestPrintFilter (2), AssignPrescriptionPK (2), BrowseExportTicket (2), ConfirmPresBlood (2), MPS.Processor.Mps000429 (2), CompensationByBaseCreate (1), ExpMestBCSCreate (1), ExpMestChmsCreate (1), ExpMestChmsUpdate (1), ExpMestDepaCreate (1), ExpMestDepaUpdate (1), HIS.UC.FormType (1), HisImportMedicineType (1), HisMestInveUser (1), HisRoleUser (1), ImpMestChmsCreate (1), ImpMestLookup (1), ImpMestViewDetail (1), MediStockPeriod (1), MPS.Processor.Mps000049 (1), MPS.Processor.Mps000254 (1), RadixChangeCabinet (1), ReportAll (1) |
| `api/HisMedicineGroup/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMedicineGroup (1) |
| `api/HisMedicineInteractive/Create` | riêng | 1 | 0 | 0 | — | 1 | AssignPrescriptionPK (1) |
| `api/HisMedicineLine/Create` | chung | 0 | 1 | 0 | — | 1 | HisMedicineLine (1) |
| `api/HisMedicineLine/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMedicineLine (1) |
| `api/HisMedicineLine/Get` | chung | 1 | 4 | 36 | `HIS_MEDICINE_LINE` | 13 | Library.PrintBordereau (16), MedicineTypeCreate (7), MedicineTypeCreateParent (5), HisMedicineLine (2), HisTrackingList (2), LocalCacheManager (2), ApprovalExamSpecialist (1), ExamServiceReqExecute (1), HIS.UC.FormType (1), HisImportMedicineType (1), Import (1), MetyMaty (1), TrackingCreate (1) |
| `api/HisMedicineLine/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMedicineLine (1) |
| `api/HisMedicinePaty/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisMedicinePaty (2) |
| `api/HisMedicinePaty/Create` | riêng | 0 | 1 | 0 | — | 1 | HisMedicinePaty (1) |
| `api/HisMedicinePaty/CreateList` | riêng | 2 | 0 | 0 | — | 2 | Import (1), ImportHisMedicinePaty (1) |
| `api/HisMedicinePaty/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMedicinePaty (1) |
| `api/HisMedicinePaty/Get` | chung | 9 | 5 | 5 | `HIS_MEDICINE_PATY` | 16 | HisMedicinePaty (2), ImpMestCreate (2), ImportHisMedicinePaty (2), ExpMestSaleCreate (1), ExpMestSaleCreateV2 (1), HIS.Desktop (1), HIS.Desktop.LocalStorage.BackendData (1), ImpMestLookup (1), ImpMestViewDetail (1), InitImpMestEdit (1), InveImpMestEdit (1), LocalCacheManager (1), ManuImpMestUpdate (1), MediStockSummary (1), OtherImpMestUpdate (1), PharmacyCashier (1) |
| `api/HisMedicinePaty/GetOfLast` | riêng | 2 | 0 | 0 | — | 1 | ImpMestCreate (2) |
| `api/HisMedicinePaty/GetView` | riêng | 5 | 1 | 23 | `V_HIS_MEDICINE_PATY` | 26 | HisImportMestMedicine (2), ImpMestLookup (2), ImpMestViewDetail (2), AggrExpMestDetail (1), AntibioticRequestList (1), ApproveAggrExpMest (1), ChmsExpMestList (1), ChmsImpMestList (1), DepaExpMestList (1), DispenseMedicine (1), ExpMestChmsCreate (1), ExpMestViewDetail (1), ExportMediMatePriceList (1), HisAggrExpMestList (1), HisExportChmsList (1), HisExportMestMedicine (1), HisManuImportMestMedicine (1), HisMedicinePaty (1), HisMobaImpMestList (1), HisPrescriptionList (1), HisRadixChangeCabinetList (1), HisRoleUser (1), HisSaleExpMestList (1), ListPresBloodConfirm (1), MealRationDetail (1), MobaImpMestList (1) |
| `api/HisMedicinePaty/GetZip` | riêng | 1 | 0 | 5 | `HIS_MEDICINE_PATY` | 6 | ExpMestSaleCreate (1), ExpMestSaleCreateV2 (1), HIS.Desktop.LocalStorage.BackendData (1), ImportHisMedicinePaty (1), LocalCacheManager (1), PharmacyCashier (1) |
| `api/HisMedicinePaty/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMedicinePaty (1) |
| `api/HisMedicineService/CreateOrUpdate` | riêng | 1 | 0 | 0 | — | 1 | MedicineTypeCreate (1) |
| `api/HisMedicineService/Delete` | riêng | 2 | 0 | 0 | — | 1 | MedicineTypeCreate (2) |
| `api/HisMedicineService/Get` | riêng | 3 | 0 | 0 | — | 2 | AssignPrescriptionPK (2), MedicineTypeCreate (1) |
| `api/HisMedicineType/ChangeLock` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMedicineType/Create` | chung | 0 | 1 | 0 | — | 1 | MedicineTypeCreate (1) |
| `api/HisMedicineType/CreateList` | riêng | 2 | 0 | 0 | — | 2 | HisImportMedicineType (1), Import (1) |
| `api/HisMedicineType/CreateParent` | riêng | 0 | 1 | 0 | — | 1 | MedicineTypeCreateParent (1) |
| `api/HisMedicineType/Delete` | chung | 0 | 1 | 0 | — | 1 | MedicineType (1) |
| `api/HisMedicineType/Get` | chung | 11 | 4 | 76 | `HIS_MEDICINE_TYPE` | 33 | Library.PrintBordereau (16), MedicineTypeCreate (13), MetyMaty (6), ExpMestChmsCreate (5), InfusionList (5), AnticipateCreateV2 (3), ExpMestDepaCreate (3), MediStockSummary (3), MediStockSummaryByExpireDate (3), MediStockSummaryWithImpExp (3), DispenseMedicine (2), ExpMestDepaUpdate (2), HisMedicalContractImport (2), HisMedicineTypeTut (2), ImpMestCreate (2), InterconnectionPrescription (2), LocalCacheManager (2), MediStockInventory (2), BaseCompensationCreate (1), EpidemiologyInfo (1), ExpMestChmsUpdate (1), ExpMestOtherExport (1), HisMestMetyDepa (1), Library.PrintTestTotal (1), MediReactCreate (1), MPS.Processor.Mps000014 (1), MPS.Processor.Mps000096 (1), MPS.Processor.Mps000468 (1), MPS.Processor.Mps000469 (1), MPS.Processor.Mps000470 (1), MPS.Processor.Mps000517 (1), RadixChangeCabinet (1), SetupMedicineTypeWithAcin (1) |
| `api/HisMedicineType/GetInHospitalMedicineType` | riêng | 2 | 0 | 0 | — | 2 | ExpMestSaleCreate (1), MedicineMediStockSummary (1) |
| `api/HisMedicineType/GetInStockMedicineType` | chung | 4 | 13 | 0 | — | 14 | ApproveExpMestBCS (2), BrowseExportTicket (2), CompensationByBaseCreate (2), AggrApprove (1), BaseCompensationBillCreate (1), ExpMestChmsCreate (1), ExpMestDepaCreate (1), ExpMestDepaUpdate (1), ExpMestSaleCreate (1), ExpMestSaleCreateV2 (1), ExpMestSaleEdit (1), MedicineMediStockSummaryVertical (1), PharmacyCashier (1), RadixChangeCabinet (1) |
| `api/HisMedicineType/GetInStockMedicineTypeWithBaseInfo` | riêng | 1 | 0 | 0 | — | 1 | RadixChangeCabinet (1) |
| `api/HisMedicineType/GetInStockMedicineTypeWithImpStock` | riêng | 1 | 0 | 0 | — | 1 | ExpMestChmsCreate (1) |
| `api/HisMedicineType/GetPriceLists` | riêng | 1 | 0 | 0 | — | 1 | ExportMediMatePriceList (1) |
| `api/HisMedicineType/GetStockByWarehouseVertical` | riêng | 1 | 0 | 0 | — | 1 | MedicineMediStockSummaryVertical (1) |
| `api/HisMedicineType/GetView` | chung | 20 | 9 | 670 | `MedicineMaterialTypeComboADO`, `V_HIS_MEDICINE_TYPE` | 115 | ExpMestViewDetail (74), AggrImpMestPrintFilter (37), AggrExpMestPrintFilter (34), AssignPrescriptionPK (34), AssignPrescriptionYHCT (27), BrowseExportTicket (27), ConfirmPresBlood (26), AssignPrescriptionCLS (25), RadixChangeCabinet (25), ExpMestDetailBCS (22), AssignPrescriptionKidney (19), BaseCompensationCreate (19), CompensationByBaseCreate (19), ExpMestChmsCreate (16), ExpMestChmsUpdate (16), ExpMestDepaCreate (16), ExpMestDepaUpdate (15), ExpMestBCSCreate (14), LocalCacheManager (12), ImpMestViewDetail (11), ImpMestLookup (10), ExportMediMatePriceList (9), ExpMestSaleCreate (8), ImpMestCreate (8), TrackingCreate (7), BidUpdate (5), MedicineType (5), AnticipateCreate (4), AnticipateCreateV2 (4), ContactDrugstore (4), HisExpMestTemplate (4), HisMedicalContractCreate (4), ManuImpMestUpdate (4), MediStockSummary (4), DispenseMedicine (3), ExpMestAggregate (3), Hemodialysis (3), HIS.Desktop (3), HIS.Desktop.LocalStorage.BackendData (3), HisMedicineTypeTut (3), HisMestMetyDepa (3), MediStockSummaryWithImpExp (3), PharmacyCashier (3), PublicMedicineByDate (3), ServiceReqList (3), AntibioticRequestList (2), AnticipateUpdate (2), ApproveExpMestBCS (2), BidCreate (2), Bordereau (2), CallPatientTypeAlter (2), DebateDiagnostic (2), ExamServiceReqExecute (2), ExpMestOtherExport (2), HIS.Desktop.MIMS.Integration (2), HisExportMestMedicine (2), HisImportMedicineType (2), HisTrackingList (2), ImpHisMediStockMety (2), Import (2), InfusionList (2), InitImpMestEdit (2), InveImpMestEdit (2), Library.DrugInterventionInfo (2), Library.PrintPrescription (2), MedicineTypeCreate (2), MPS.Processor.Mps000200 (2), OtherImpMestUpdate (2), PatientPackageRegister (2), PublicMedicineGeneral (2), AggrApprove (1), AggrExpMestDetail (1), AggrMobaImpMests (1), AllergyCardCreate (1), AntigenMety (1), ApprovalExamSpecialist (1), ApproveAggrImpMest (1), AssignService (1), BidDetail (1), CreateTransReqQR (1), ElectronicBillTotal (1), ExpMestAggrExam (1), HemodialysisDispensary (1), HIS.MIMS.WinFormsDemo (1), HIS.UC.FormType (1), HisAdr (1), HisAggrExpMestList (1), HisImpMestMediMate (1), HisImportBid (1), HisImportService (1), HisMedicalContractList (1), HisMedicineTypeAcin (1), HisMestMetyUnit (1), HisService (1), HistoryMedicine (1), InfusionSumByTreatment (1), Library.ElectronicBill (1), Library.FormMedicalRecord (1), Library.IntegrateAssignPrescription (1), MedicineMediStockSummary (1), MedicineMediStockSummaryVertical (1), MedicineTypeAcin (1), MedicineTypeActiveIngredient (1), MedicineTypeRoom (1), MediStockMetyList (1), MetyMaty (1), MPS.Processor.Mps000132 (1), MPS.Processor.Mps000132.PDO (1), Prepare (1), PublicServices_NT (1), ReportAll (1), ServiceMety (1), ServiceReqPatient (1), SetupMedicineTypeWithAcin (1), TrackingInMediRecord (1) |
| `api/HisMedicineType/GetViewDynamic` | riêng | 0 | 3 | 0 | — | 2 | MedicineType (2), AnticipateCreateV2 (1) |
| `api/HisMedicineType/GetViewZip` | riêng | 1 | 0 | 655 | `V_HIS_MEDICINE_TYPE` | 103 | ExpMestViewDetail (74), AggrImpMestPrintFilter (37), AggrExpMestPrintFilter (34), AssignPrescriptionPK (33), BrowseExportTicket (27), ConfirmPresBlood (26), AssignPrescriptionYHCT (25), RadixChangeCabinet (25), AssignPrescriptionCLS (24), ExpMestDetailBCS (22), AssignPrescriptionKidney (19), BaseCompensationCreate (19), CompensationByBaseCreate (19), ExpMestChmsCreate (16), ExpMestChmsUpdate (16), ExpMestDepaCreate (16), ExpMestDepaUpdate (15), ExpMestBCSCreate (14), ExpMestSaleCreate (8), ExportMediMatePriceList (8), ImpMestCreate (8), ImpMestViewDetail (8), ImpMestLookup (7), TrackingCreate (7), BidUpdate (5), AnticipateCreateV2 (4), ContactDrugstore (4), HisExpMestTemplate (4), HisMedicalContractCreate (4), ManuImpMestUpdate (4), MedicineType (4), MediStockSummary (4), AnticipateCreate (3), DispenseMedicine (3), ExpMestAggregate (3), Hemodialysis (3), HisMedicineTypeTut (3), HisMestMetyDepa (3), MediStockSummaryWithImpExp (3), PharmacyCashier (3), PublicMedicineByDate (3), ServiceReqList (3), AntibioticRequestList (2), ApproveExpMestBCS (2), BidCreate (2), Bordereau (2), CallPatientTypeAlter (2), DebateDiagnostic (2), ExamServiceReqExecute (2), ExpMestOtherExport (2), HIS.Desktop (2), HIS.Desktop.LocalStorage.BackendData (2), HIS.Desktop.MIMS.Integration (2), HisExportMestMedicine (2), HisTrackingList (2), ImpHisMediStockMety (2), Import (2), InfusionList (2), InitImpMestEdit (2), InveImpMestEdit (2), Library.DrugInterventionInfo (2), Library.PrintPrescription (2), LocalCacheManager (2), MPS.Processor.Mps000200 (2), OtherImpMestUpdate (2), PatientPackageRegister (2), PublicMedicineGeneral (2), AggrApprove (1), AggrExpMestDetail (1), AggrMobaImpMests (1), AllergyCardCreate (1), AnticipateUpdate (1), ApprovalExamSpecialist (1), ApproveAggrImpMest (1), AssignService (1), BidDetail (1), CreateTransReqQR (1), ElectronicBillTotal (1), ExpMestAggrExam (1), HemodialysisDispensary (1), HIS.MIMS.WinFormsDemo (1), HisAdr (1), HisAggrExpMestList (1), HisImpMestMediMate (1), HisImportBid (1), HisImportMedicineType (1), HisImportService (1), HisMedicalContractList (1), HisMestMetyUnit (1), HisService (1), HistoryMedicine (1), InfusionSumByTreatment (1), Library.ElectronicBill (1), Library.FormMedicalRecord (1), Library.IntegrateAssignPrescription (1), MedicineMediStockSummaryVertical (1), MetyMaty (1), MPS.Processor.Mps000132 (1), MPS.Processor.Mps000132.PDO (1), PublicServices_NT (1), ReportAll (1), ServiceReqPatient (1), TrackingInMediRecord (1) |
| `api/HisMedicineType/Lock` | riêng | 1 | 0 | 0 | — | 1 | MedicineType (1) |
| `api/HisMedicineType/Unlock` | riêng | 1 | 0 | 0 | — | 1 | MedicineType (1) |
| `api/HisMedicineType/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMedicineType/UpdateSdo` | riêng | 0 | 1 | 0 | — | 1 | MedicineTypeCreate (1) |
| `api/HisMedicineTypeAcin/CreateList` | riêng | 3 | 1 | 0 | — | 3 | MedicineTypeActiveIngredient (2), HisMedicineTypeAcin (1), MedicineTypeAcin (1) |
| `api/HisMedicineTypeAcin/DeleteList` | riêng | 3 | 1 | 0 | — | 3 | MedicineTypeActiveIngredient (2), HisMedicineTypeAcin (1), MedicineTypeAcin (1) |
| `api/HisMedicineTypeAcin/Get` | chung | 4 | 0 | 3 | `HIS_MEDICINE_TYPE_ACIN` | 5 | AssignPrescriptionCLS (3), AssignPrescriptionKidney (1), HIS.Desktop.MIMS.Integration (1), HIS.UC.Service (1), ServiceReqList (1) |
| `api/HisMedicineTypeAcin/GetView` | chung | 4 | 9 | 45 | `V_HIS_MEDICINE_TYPE_ACIN` | 19 | AssignPrescriptionPK (16), AssignPrescriptionYHCT (9), AssignPrescriptionCLS (8), AssignPrescriptionKidney (8), LocalCacheManager (2), MedicineTypeActiveIngredient (2), ApproveExpMestBCS (1), DebateDiagnostic (1), HIS.UC.FormType (1), HisMedicineTypeAcin (1), MedicineTypeAcin (1), MedicineTypeCreate (1), MPS.Processor.Mps000200 (1), PublicMedicineByDate (1), PublicMedicineByPhased (1), PublicMedicineMultiPatient (1), ReportAll (1), ServiceReqList (1), SetupMedicineTypeWithAcin (1) |
| `api/HisMedicineTypeRoom/CopyByMedicineType` | riêng | 1 | 0 | 0 | — | 1 | MedicineTypeRoom (1) |
| `api/HisMedicineTypeRoom/CopyByRoom` | riêng | 1 | 0 | 0 | — | 1 | MedicineTypeRoom (1) |
| `api/HisMedicineTypeRoom/CreateList` | riêng | 2 | 0 | 0 | — | 1 | MedicineTypeRoom (2) |
| `api/HisMedicineTypeRoom/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | MedicineTypeRoom (2) |
| `api/HisMedicineTypeRoom/Get` | riêng | 1 | 0 | 7 | `HIS_MEDICINE_TYPE_ROOM` | 5 | AssignPrescriptionCLS (2), AssignPrescriptionPK (2), AssignPrescriptionYHCT (2), AssignPrescriptionKidney (1), HIS.Desktop (1) |
| `api/HisMedicineTypeRoom/GetView` | riêng | 2 | 0 | 0 | — | 1 | MedicineTypeRoom (2) |
| `api/HisMedicineTypeTut/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisMedicineTypeTut (2) |
| `api/HisMedicineTypeTut/Create` | riêng | 1 | 3 | 0 | — | 4 | AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), HisMedicineTypeTut (1) |
| `api/HisMedicineTypeTut/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisMedicineTypeTut (1) |
| `api/HisMedicineTypeTut/Get` | chung | 0 | 0 | 17 | `HIS_MEDICINE_TYPE_TUT` | 5 | AssignPrescriptionCLS (4), AssignPrescriptionKidney (4), AssignPrescriptionPK (4), AssignPrescriptionYHCT (3), LocalCacheManager (2) |
| `api/HisMedicineTypeTut/GetView` | riêng | 2 | 0 | 0 | — | 1 | HisMedicineTypeTut (2) |
| `api/HisMedicineTypeTut/Update` | riêng | 1 | 0 | 0 | — | 1 | HisMedicineTypeTut (1) |
| `api/HisMedicineUseForm/ChangeLock` | riêng | 0 | 1 | 0 | — | 1 | HisMedicineUseForm (1) |
| `api/HisMedicineUseForm/Create` | chung | 0 | 1 | 0 | — | 1 | HisMedicineUseForm (1) |
| `api/HisMedicineUseForm/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMedicineUseForm (1) |
| `api/HisMedicineUseForm/Get` | chung | 4 | 7 | 68 | `HIS_MEDICINE_USE_FORM` | 32 | AssignPrescriptionPK (7), AssignPrescriptionCLS (6), AssignPrescriptionKidney (6), AssignPrescriptionYHCT (6), MedicineTypeCreate (6), MedicineTypeCreateParent (6), ImpMestCreate (4), BidCreate (3), BidUpdate (3), ExpMestChmsCreate (3), Library.PrintPrescription (3), ExamServiceReqExecute (2), HisMedicalContractImport (2), HisMedicineUseForm (2), HisTrackingList (2), LocalCacheManager (2), AggrExpMestPrintFilter (1), AggrImpMestPrintFilter (1), ApprovalExamSpecialist (1), ExpMestChmsUpdate (1), ExpMestViewDetail (1), HIS.Desktop (1), HIS.UC.FormType (1), HisExpMestTemplate (1), HisImportBid (1), HisImportMedicineType (1), Import (1), Library.DrugInterventionInfo (1), RadixChangeCabinet (1), ReportAll (1), TrackingCreate (1), TrackingInMediRecord (1) |
| `api/HisMedicineUseForm/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMedicineUseForm (1) |
| `api/HisMediContractMaty/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisMedicalContractList (2) |
| `api/HisMediContractMaty/Get` | riêng | 1 | 0 | 0 | — | 1 | HisMedicalContractCreate (1) |
| `api/HisMediContractMaty/GetView` | riêng | 5 | 0 | 0 | — | 3 | HisMedicalContractList (2), ImpMestCreate (2), HisMedicalContractCreate (1) |
| `api/HisMediContractMety/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisMedicalContractList (2) |
| `api/HisMediContractMety/Get` | riêng | 1 | 0 | 0 | — | 1 | HisMedicalContractCreate (1) |
| `api/HisMediContractMety/GetView` | riêng | 5 | 0 | 0 | — | 3 | HisMedicalContractList (2), ImpMestCreate (2), HisMedicalContractCreate (1) |
| `api/HisMediOrg/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisMediOrg (2) |
| `api/HisMediOrg/Create` | riêng | 0 | 1 | 0 | — | 1 | HisMediOrg (1) |
| `api/HisMediOrg/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMediOrg (1) |
| `api/HisMediOrg/Get` | chung | 7 | 3 | 118 | `HIS_MEDI_ORG` | 46 | Library.PrintBordereau (19), RegisterExamKiosk (17), EmpUser (10), HisTranPatiOutInfo (5), HisTranPatiToInfo (5), Library.CheckHeinGOV (5), ExportXmlQD130 (4), Register (4), CallPatientTypeAlter (3), ExportXmlQD4210 (3), HIS.Desktop.LocalStorage.BackendData (3), HisHivTreatment (3), HisMediOrg (3), RegisterV2 (3), AssignPrescriptionPK (2), CheckInfoBHYT (2), HIS.UC.UCCheckTT (2), His.UC.UCHein (2), ImportRegisterByXml (2), Library.FormMedicalRecord (2), LocalCacheManager (2), TreatmentFinish (2), TreatmentList (2), BidCreate (1), ContactDrugstore (1), HIS.Desktop (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.FormType (1), HIS.UC.TranPati (1), HIS.UC.TreatmentFinish (1), HIS.UC.UCHeniInfo (1), HIS.UC.UCTransPati (1), HisHeinPatientType (1), HisImportEmpUser (1), HisService (1), HisTranPatiTemp (1), HisTreatmentDetailGOV (1), InfantInformation (1), Library.PrintServiceReq (1), Library.PrintTreatmentFinish (1), Library.XmlPrecheck (1), LIS.Desktop.Plugins.SampleInfo (1), LisSampleUpdate (1), MchTreatmentExamService (1), RegisterV3 (1), ReportAll (1) |
| `api/HisMediOrg/GetZip` | riêng | 1 | 0 | 118 | `HIS_MEDI_ORG` | 40 | Library.PrintBordereau (19), RegisterExamKiosk (17), EmpUser (10), HisTranPatiOutInfo (5), HisTranPatiToInfo (5), Library.CheckHeinGOV (5), ExportXmlQD130 (4), Register (4), CallPatientTypeAlter (3), ExportXmlQD4210 (3), HisHivTreatment (3), RegisterV2 (3), AssignPrescriptionPK (2), CheckInfoBHYT (2), HIS.Desktop.LocalStorage.BackendData (2), HIS.UC.UCCheckTT (2), His.UC.UCHein (2), ImportRegisterByXml (2), Library.FormMedicalRecord (2), LocalCacheManager (2), TreatmentFinish (2), TreatmentList (2), BidCreate (1), ContactDrugstore (1), HIS.Desktop (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.TranPati (1), HIS.UC.TreatmentFinish (1), HIS.UC.UCHeniInfo (1), HIS.UC.UCTransPati (1), HisHeinPatientType (1), HisImportEmpUser (1), HisTreatmentDetailGOV (1), InfantInformation (1), Library.PrintServiceReq (1), Library.PrintTreatmentFinish (1), Library.XmlPrecheck (1), MchTreatmentExamService (1), RegisterV3 (1), ReportAll (1) |
| `api/HisMediOrg/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMediOrg (1) |
| `api/HisMediPart/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisMediPartList (2) |
| `api/HisMediPart/Create` | riêng | 0 | 1 | 0 | — | 1 | HisMediPartList (1) |
| `api/HisMediPart/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMediPartList (1) |
| `api/HisMediPart/Get` | riêng | 0 | 1 | 0 | — | 1 | HisMediPartList (1) |
| `api/HisMediPart/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisMediPartList (1) |
| `api/HisMediPart/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMediPartList (1) |
| `api/HisMediReact/Check` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMediReact/Create` | chung | 0 | 1 | 0 | — | 1 | MediReactCreate (1) |
| `api/HisMediReact/Delete` | chung | 0 | 1 | 0 | — | 1 | MediReactCreate (1) |
| `api/HisMediReact/Execute` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMediReact/Finish` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMediReact/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMediReact/GetCommonInfo` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMediReact/GetFeeView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMediReact/GetSdoWasInDepartment` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMediReact/GetView` | chung | 1 | 1 | 0 | — | 2 | MediReactCreate (1), MediReactSum (1) |
| `api/HisMediReact/UnCheck` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMediReact/UnExecute` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMediReact/Unfinish` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMediReact/Update` | riêng | 1 | 0 | 0 | — | 1 | MediReactCreate (1) |
| `api/HisMediReactDetail/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMediReactStt/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMediReactSum/Create` | riêng | 1 | 0 | 0 | — | 1 | MediReactSum (1) |
| `api/HisMediReactSum/Delete` | riêng | 1 | 0 | 0 | — | 1 | MediReactSum (1) |
| `api/HisMediReactSum/Get` | riêng | 1 | 0 | 0 | — | 1 | MediReactCreate (1) |
| `api/HisMediReactSum/GetView` | riêng | 1 | 0 | 0 | — | 1 | MediReactSum (1) |
| `api/HisMediReactSum/Update` | riêng | 1 | 0 | 0 | — | 1 | MediReactSum (1) |
| `api/HisMediReactType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisMediReactType (2) |
| `api/HisMediReactType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisMediReactType (1) |
| `api/HisMediReactType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMediReactType (1) |
| `api/HisMediReactType/Get` | chung | 0 | 4 | 8 | `HIS_MEDI_REACT_TYPE` | 5 | MediReactCreate (5), HisMediReactType (3), LocalCacheManager (2), HIS.UC.FormType (1), ReportAll (1) |
| `api/HisMediReactType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMediReactType (1) |
| `api/HisMediRecord/Create` | chung | 1 | 0 | 0 | — | 1 | SummaryInforTreatmentRecordsUpdate (1) |
| `api/HisMediRecord/Delete` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMediRecord/Get` | riêng | 8 | 4 | 0 | — | 9 | HIS.UC.TreatmentFinish (4), ExamServiceReqExecute (1), HIS.UC.ExamTreatmentFinish (1), HisImportMediRecordBorrow (1), Library.PrintPrescription (1), Library.PrintTreatmentFinish (1), MedicalStoreV2 (1), ServiceReqList (1), TreatmentFinish (1) |
| `api/HisMediRecord/GetView` | chung | 1 | 2 | 0 | — | 2 | MedicalWarehouse (2), SummaryInforTreatmentRecordsUpdate (1) |
| `api/HisMediRecord/GetView1` | riêng | 1 | 0 | 0 | — | 1 | MedicalStoreV2 (1) |
| `api/HisMediRecord/GetView2` | riêng | 1 | 0 | 0 | — | 1 | MedicalStoreV2 (1) |
| `api/HisMediRecord/Store` | riêng | 1 | 0 | 0 | — | 1 | MedicalStoreV2 (1) |
| `api/HisMediRecord/StoreList` | riêng | 1 | 0 | 0 | — | 1 | MedicalStoreV2 (1) |
| `api/HisMediRecord/UnStore` | riêng | 1 | 0 | 0 | — | 1 | MedicalStoreV2 (1) |
| `api/HisMediRecord/Update` | chung | 2 | 0 | 0 | — | 2 | MedicalStoreV2 (1), SummaryInforTreatmentRecordsUpdate (1) |
| `api/HisMediRecord/UpdateDataStoreId` | chung | 0 | 2 | 0 | — | 1 | MedicalWarehouse (2) |
| `api/HisMediRecord/UpdateListDataStoreId` | chung | 0 | 1 | 0 | — | 1 | MedicalWarehouse (1) |
| `api/HisMediRecordBorrow/Create` | riêng | 2 | 0 | 0 | — | 2 | HisImportMediRecordBorrow (1), MedicalStoreV2 (1) |
| `api/HisMediRecordBorrow/Get` | riêng | 1 | 0 | 0 | — | 1 | MedicalStoreV2 (1) |
| `api/HisMediRecordBorrow/GetView` | riêng | 2 | 0 | 0 | — | 1 | HisMediRecordBorrow (2) |
| `api/HisMediRecordBorrow/Receive` | riêng | 2 | 0 | 0 | — | 2 | HisMediRecordBorrow (1), MedicalStoreV2 (1) |
| `api/HisMediRecordType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisMediRecordType (2) |
| `api/HisMediRecordType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisMediRecordType (1) |
| `api/HisMediRecordType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMediRecordType (1) |
| `api/HisMediRecordType/Get` | riêng | 0 | 1 | 2 | `HIS_MEDI_RECORD_TYPE` | 2 | MedicalStoreV2 (2), HisMediRecordType (1) |
| `api/HisMediRecordType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMediRecordType (1) |
| `api/HisMediStock/ChangeLock` | riêng | 4 | 0 | 0 | — | 2 | HisMediStock (2), ListMediStock (2) |
| `api/HisMediStock/Create` | riêng | 2 | 0 | 0 | — | 2 | HisMediStock (1), ListMediStock (1) |
| `api/HisMediStock/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportMediStock (1) |
| `api/HisMediStock/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisMediStock (1) |
| `api/HisMediStock/Get` | chung | 6 | 2 | 95 | `HIS_MEDI_STOCK` | 40 | AnticipateCreateV2 (12), EmpUser (12), MediStockSummary (10), MediStockSummaryWithImpExp (10), MedicineMediStockSummary (6), AggrExpMestDetail (4), DispenseDetail (3), DispenseMedicine (3), AnticipateCreate (2), ExpMestDetailBCS (2), ExpMestViewDetail (2), HisExecuteRoom (2), ImpMestLookup (2), ImpMestViewDetail (2), MaterialTypeCreate (2), MedicineMediStockSummaryVertical (2), MedicineTypeCreate (2), PrepareAndExportByArea (2), ReportAll (2), AggrExpMestPrintFilter (1), ApprovalExportPrescription (1), ApprovalPrescriptionPK (1), ApproveAggrImpMest (1), DepartmentExpeMaty (1), Employee (1), ExpMestChmsCreate (1), ExpMestSaleCreateV2 (1), HIS.UC.FormType (1), HisDispenseList (1), HisExpMestLaboratory (1), HisMediStock (1), HisMestMatyDepaList (1), HisMestMetyDepa (1), ImportBlood (1), Library.PrintBordereau (1), ListMediStock (1), MonitorMediStockDataError (1), PackingMaterial (1), PrepareAndExport (1), PrepareList (1) |
| `api/HisMediStock/GetDHisMediStock1` | chung | 0 | 14 | 0 | — | 9 | AssignPrescriptionPK (5), AssignPrescriptionCLS (2), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), DispenseMedicine (1), PackingMaterial (1), RegisterVaccination (1), TrackImmunizationHistoryInfor (1), VaccinationExam (1) |
| `api/HisMediStock/GetDHisMediStock2` | riêng | 0 | 2 | 0 | — | 1 | AssignPrescriptionPK (2) |
| `api/HisMediStock/GetInStockSdo` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMediStock/GetReplaceSDO` | riêng | 2 | 0 | 0 | — | 2 | ApproveExpMestBCS (1), BrowseExportTicket (1) |
| `api/HisMediStock/GetView` | chung | 10 | 7 | 521 | `V_HIS_MEDI_STOCK` | 129 | ExpMestViewDetail (38), AssignPrescriptionPK (30), ExpMestChmsCreate (30), AssignPrescriptionYHCT (27), ExpMestDetailBCS (21), AssignPrescriptionCLS (19), ExpMestChmsUpdate (19), BaseCompensationCreate (18), CompensationByBaseCreate (18), BaseCompensationBillCreate (17), AssignPrescriptionKidney (16), ExpMestBCSCreate (15), MediStockSummary (12), AggrExpMestPrintFilter (9), ManuImpMestUpdate (9), RadixChangeCabinet (9), MediStockSummaryByExpireDate (8), ExpBloodChmsCreate (7), AnticipateCreateV2 (6), ExportMediMatePriceList (6), HisAssignBlood (6), ImpMestCreate (6), MediStockPeriod (6), MediStockSummaryWithImpExp (6), MobaCabinetCreate (6), AggrMobaImpMests (5), BrowseExportTicket (5), Library.PrintPrescription (5), MediStockInventory (5), ExpMestDepaCreate (4), ExpMestDepaUpdate (4), MestPatientType (4), OtherImpMestUpdate (4), VaccinationExam (4), AggrExpMestDetail (3), AllocateExpeExpMestCreate (3), AllocateLiquExpMestCreate (3), AllocateLostExpMestCreate (3), ApproveExpMestBCS (3), ExpMestOtherExport (3), HisExportMestMedicine (3), HisMestPatyTrty (3), ImpHisMediStockMaty (3), ImpHisMediStockMety (3), ImportBlood (3), MPS.Processor.Mps000346 (3), MPS.Processor.Mps000347 (3), AggrApprove (2), CallPatientExpMest (2), EMR.Desktop.Plugins.EmrDocumentListAll (2), ExpMestVitaminA (2), HisExportChmsList (2), HisMediStock (2), HisRadixChangeCabinetList (2), InitImpMestEdit (2), InveImpMestEdit (2), LocalCacheManager (2), MaterialUseCount (2), MobaPrescriptionCreate (2), ServiceReqPatient (2), AggrImpMestList (1), AntibioticRequestList (1), ApproveAggrExpMest (1), ApproveMobaImpMest (1), BidCreate (1), BidUpdate (1), BloodTypeInStock (1), CallPatientDrugStoreCashier (1), CallPatientDrugStoreDispense (1), ChmsExpMestList (1), ChmsImpMestList (1), CompensationCreateSelect (1), ContactDrugstore (1), DepaExpMestList (1), DrugStoreDebt (1), ExpMestAggregate (1), ExpMestSaleCreate (1), ExpMestSaleEdit (1), ExpMestSaleTransactionList (1), ExportBlood (1), HIS.Desktop (1), HIS.UC.FormType (1), HisAggrExpMestList (1), HisExpMestMediMate (1), HisImpMestMediMate (1), HisImportMediStock (1), HisImportMestMedicine (1), HisManuImportMestMedicine (1), HisMedicalContractCreate (1), HisMediPartList (1), HisMestMetyUnit (1), HisMobaImpMestList (1), HisPrescriptionList (1), HisRoleUser (1), HisSaleExpMestList (1), HisSuggestedPayment (1), HistoryMaterial (1), HistoryMedicine (1), ImpMestAggregate (1), ImpMestChmsCreate (1), ImpMestLookup (1), ImpMestViewDetail (1), ListMediStock (1), ListPresBloodConfirm (1), ManuExpMestCreate (1), MaterialList (1), MaterialType (1), MealRationDetail (1), MedicineList (1), MedicineSaleBill (1), MedicineType (1), MediStockMatyList (1), MediStockMetyList (1), MestExportRoom (1), MestRoom (1), MobaImpMestList (1), MPS.Processor.Mps000132 (1), MPS.Processor.Mps000234 (1), MPS.ProcessorBase (1), NotTakenApprove (1), PharmacyCashier (1), RegisterVaccination (1), ReportAll (1), ReportCreate (1), ReportTypeList (1), SAR.Desktop.Plugins.SarRetyFofi (1), ServiceReqList (1), UserInfo (1), Vaccination (1) |
| `api/HisMediStock/Update` | riêng | 2 | 0 | 0 | — | 2 | HisMediStock (1), ListMediStock (1) |
| `api/HisMediStockExty/Get` | riêng | 4 | 0 | 0 | — | 4 | BrowseExportTicket (1), ExpMestViewDetail (1), HisExportMestMedicine (1), HisMediStock (1) |
| `api/HisMediStockImty/Get` | riêng | 1 | 0 | 0 | — | 1 | HisMediStock (1) |
| `api/HisMediStockMaty/CopyByMaty` | riêng | 1 | 0 | 0 | — | 1 | MediStockMatyList (1) |
| `api/HisMediStockMaty/CopyByMediStock` | riêng | 1 | 0 | 0 | — | 1 | MediStockMatyList (1) |
| `api/HisMediStockMaty/CreateList` | riêng | 2 | 0 | 0 | — | 1 | MediStockMatyList (2) |
| `api/HisMediStockMaty/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | MediStockMatyList (2) |
| `api/HisMediStockMaty/Get` | chung | 7 | 2 | 2 | `HIS_MEDI_STOCK_MATY` | 9 | LocalCacheManager (2), MediStockMatyList (2), AnticipateCreateV2 (1), HisMestInveUser (1), ImpHisMediStockMaty (1), MediStockPeriod (1), MediStockSummary (1), MediStockSummaryWithImpExp (1), MobaCabinetCreate (1) |
| `api/HisMediStockMaty/GetForAnticipate` | riêng | 0 | 1 | 0 | — | 1 | AnticipateCreateV2 (1) |
| `api/HisMediStockMaty/GetView` | chung | 3 | 0 | 3 | `V_HIS_MEDI_STOCK_MATY` | 5 | LocalCacheManager (2), BaseCompensationCreate (1), BrowseExportTicket (1), ExpMestChmsCreate (1), ExpMestChmsUpdate (1) |
| `api/HisMediStockMaty/GetView1` | riêng | 1 | 0 | 0 | — | 1 | CompensationByBaseCreate (1) |
| `api/HisMediStockMaty/GetWithImpExp` | riêng | 2 | 0 | 0 | — | 2 | AnticipateCreateV2 (1), MediStockSummaryWithImpExp (1) |
| `api/HisMediStockMaty/Import` | riêng | 1 | 0 | 0 | — | 1 | ImpHisMediStockMaty (1) |
| `api/HisMediStockMaty/SetRealBaseAmount` | riêng | 1 | 0 | 0 | — | 1 | MediStockMatyList (1) |
| `api/HisMediStockMaty/UpdateList` | riêng | 3 | 0 | 0 | — | 2 | MediStockMatyList (2), ImpHisMediStockMaty (1) |
| `api/HisMediStockMety/CopyByMediStock` | riêng | 1 | 0 | 0 | — | 1 | MediStockMetyList (1) |
| `api/HisMediStockMety/CopyByMety` | riêng | 1 | 0 | 0 | — | 1 | MediStockMetyList (1) |
| `api/HisMediStockMety/CreateList` | riêng | 2 | 0 | 0 | — | 1 | MediStockMetyList (2) |
| `api/HisMediStockMety/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | MediStockMetyList (2) |
| `api/HisMediStockMety/Get` | chung | 7 | 2 | 2 | `HIS_MEDI_STOCK_METY` | 9 | LocalCacheManager (2), MediStockMetyList (2), AnticipateCreateV2 (1), HisMestInveUser (1), ImpHisMediStockMety (1), MediStockPeriod (1), MediStockSummary (1), MediStockSummaryWithImpExp (1), MobaCabinetCreate (1) |
| `api/HisMediStockMety/GetForAnticipate` | riêng | 0 | 1 | 0 | — | 1 | AnticipateCreateV2 (1) |
| `api/HisMediStockMety/GetView` | chung | 4 | 0 | 9 | `V_HIS_MEDI_STOCK_METY` | 10 | AssignPrescriptionCLS (2), AssignPrescriptionPK (2), LocalCacheManager (2), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), BaseCompensationCreate (1), BrowseExportTicket (1), ExpMestChmsCreate (1), ExpMestChmsUpdate (1), HIS.Desktop (1) |
| `api/HisMediStockMety/GetView1` | riêng | 1 | 0 | 0 | — | 1 | CompensationByBaseCreate (1) |
| `api/HisMediStockMety/GetWithImpExp` | riêng | 2 | 0 | 0 | — | 2 | AnticipateCreateV2 (1), MediStockSummaryWithImpExp (1) |
| `api/HisMediStockMety/Import` | riêng | 1 | 0 | 0 | — | 1 | ImpHisMediStockMety (1) |
| `api/HisMediStockMety/SetRealBaseAmount` | riêng | 1 | 0 | 0 | — | 1 | MediStockMetyList (1) |
| `api/HisMediStockMety/UpdateList` | riêng | 3 | 0 | 0 | — | 2 | MediStockMetyList (2), ImpHisMediStockMety (1) |
| `api/HisMediStockPeriod/Approve` | riêng | 1 | 0 | 0 | — | 1 | MediStockPeriod (1) |
| `api/HisMediStockPeriod/Create` | chung | 0 | 2 | 0 | — | 1 | MediStockPeriod (2) |
| `api/HisMediStockPeriod/Delete` | riêng | 2 | 0 | 0 | — | 1 | MediStockPeriod (2) |
| `api/HisMediStockPeriod/Get` | riêng | 22 | 0 | 0 | — | 6 | AnticipateCreateV2 (6), MediStockSummary (6), MediStockSummaryWithImpExp (6), HisExpMestMediMate (2), HistoryMaterial (1), HistoryMedicine (1) |
| `api/HisMediStockPeriod/GetView` | chung | 0 | 2 | 0 | — | 2 | HIS.UC.FormType (1), MediStockPeriod (1) |
| `api/HisMediStockPeriod/Unapprove` | riêng | 1 | 0 | 0 | — | 1 | MediStockPeriod (1) |
| `api/HisMediStockPeriod/Update` | riêng | 1 | 1 | 0 | — | 1 | MediStockPeriod (2) |
| `api/HisMediStockPeriod/UpdateInventory` | riêng | 0 | 1 | 0 | — | 1 | MediStockPeriod (1) |
