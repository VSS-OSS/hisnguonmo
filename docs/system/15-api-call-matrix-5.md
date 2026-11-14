# Phụ lục ma trận tham chiếu API — phần 5/7

> Phạm vi: 693 URI, từ `api/HisSereServPtttTemp/Create` đến `api/HisTreatment/UpdateExtraEndInfo` · Nguồn: toàn bộ tệp mã nguồn trong repo · Mức xác minh: Sinh tự động từ nguồn ngày 29/10/2026; chỉ tính tệp được biên dịch

Đây là phụ lục dữ liệu của [15-api-call-matrix.md](15-api-call-matrix.md). Ý nghĩa các cột, cách tra và cách sinh lại xem ở file đó. Sắp theo URI, không phân biệt hoa thường.

## Danh sách

| URI | Danh mục | Chuỗi | Hằng | Cache | Kiểu cache | Số module | Module (số chỗ) |
|---|---|---|---|---|---|---|---|
| `api/HisSereServPtttTemp/Create` | riêng | 3 | 0 | 0 | — | 3 | HisSereServPtttTemp (1), ServiceExecute (1), SurgServiceReqExecute (1) |
| `api/HisSereServPtttTemp/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisSereServPtttTemp (1) |
| `api/HisSereServPtttTemp/Get` | riêng | 1 | 0 | 5 | `HIS_SERE_SERV_PTTT_TEMP` | 4 | ServiceExecute (2), SurgServiceReqExecute2 (2), HisSereServPtttTemp (1), SurgServiceReqExecute (1) |
| `api/HisSereServPtttTemp/Update` | riêng | 1 | 0 | 0 | — | 1 | HisSereServPtttTemp (1) |
| `api/HisSereServPtus/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisSereServRation/Get` | riêng | 3 | 0 | 0 | — | 3 | AssignNutritionEdit (1), AssignNutritionRefectory (1), ServiceReqList (1) |
| `api/HisSereServRation/GetView` | riêng | 12 | 1 | 0 | — | 9 | CareCreate (3), TrackingCreate (3), ApprovalExamSpecialist (1), ExamServiceReqExecute (1), HisRationSum (1), HisTrackingList (1), MealRationDetail (1), RationSumPrint (1), ServiceReqList (1) |
| `api/HisSereServReha/Create` | chung | 0 | 2 | 0 | — | 1 | RehaServiceReqExecute (2) |
| `api/HisSereServReha/CreateSingle` | riêng | 1 | 0 | 0 | — | 1 | RehaServiceReqExecute (1) |
| `api/HisSereServReha/Delete` | riêng | 1 | 0 | 0 | — | 1 | RehaServiceReqExecute (1) |
| `api/HisSereServReha/Get` | riêng | 0 | 1 | 0 | — | 1 | ServiceReqList (1) |
| `api/HisSereServReha/GetView` | chung | 1 | 1 | 0 | — | 2 | Library.PrintOtherForm (1), RehaServiceReqExecute (1) |
| `api/HisSereServSuin/GetView` | riêng | 4 | 0 | 0 | — | 4 | ExportXmlQD130 (1), KskSyncList (1), Library.XmlPrecheck (1), ServiceExecute (1) |
| `api/HisSereServTein/Get` | riêng | 4 | 0 | 0 | — | 3 | Library.ConnectWhoCnd (2), EnterKskInfomantion (1), PatientUpdate (1) |
| `api/HisSereServTein/GetMaterialAmountByNormation` | riêng | 1 | 0 | 0 | — | 1 | HisExpMestLaboratory (1) |
| `api/HisSereServTein/GetView` | chung | 23 | 10 | 0 | — | 26 | Library.PrintTestTotal (3), TreatmentList (3), ContentSubclinical (2), ExportXmlQD4210 (2), TestServiceReqExcute (2), ApprovaleDebate (1), ApprovalExamSpecialist (1), BrowseExportTicket (1), Debate (1), DebateDiagnostic (1), ExamServiceReqExecute (1), ExportXmlQD130 (1), ExpXml4210ObOtherBHYT (1), HIS.UC.TreeSereServ7 (1), HisCheckBeforeTransfusionBlood (1), InsuranceExpertise (1), KskInfomantionOfficials (1), KskSyncList (1), KskSyncListQD831 (1), Library.XmlPrecheck (1), OtherFormAssTreatment (1), SereServTein (1), SereServTeinBacterium (1), ServiceReqList (1), SumaryTestResults (1), TestServiceExecute (1) |
| `api/HisSereServTein/GetView1` | riêng | 9 | 0 | 0 | — | 6 | AssignPrescriptionPK (4), AssignPrescriptionKidney (1), ConnectionTest (1), ExamServiceReqExecute (1), SereServTein (1), TestServiceReqExcute (1) |
| `api/HisSereServTemp/Create` | chung | 0 | 2 | 0 | — | 1 | SereServTemplate (2) |
| `api/HisSereServTemp/Delete` | chung | 0 | 1 | 0 | — | 1 | SereServTemplate (1) |
| `api/HisSereServTemp/Get` | chung | 3 | 0 | 3 | `HIS_SERE_SERV_TEMP` | 4 | ServiceExecute (2), ServiceReqResultView (2), SereServTemplate (1), TestServiceExecute (1) |
| `api/HisSereServTemp/GetDynamic` | riêng | 3 | 0 | 0 | — | 2 | SereServTemplate (2), ServiceExecute (1) |
| `api/HisSereServTemp/Update` | chung | 0 | 1 | 0 | — | 1 | SereServTemplate (1) |
| `api/HisSereServViex/Create` | chung | 0 | 1 | 0 | — | 1 | Optometrist (1) |
| `api/HisSereServViex/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisSereServViex/GetView` | chung | 1 | 5 | 0 | — | 5 | Library.PrintPrescription (2), AssignPrescriptionPK (1), ExamServiceReqExecute (1), Optometrist (1), TreatmentList (1) |
| `api/HisSereServViex/Update` | chung | 0 | 1 | 0 | — | 1 | Optometrist (1) |
| `api/HisService/ChangeLock` | riêng | 0 | 4 | 0 | — | 1 | HisService (4) |
| `api/HisService/Create` | riêng | 0 | 2 | 0 | — | 1 | HisService (2) |
| `api/HisService/CreateList` | riêng | 2 | 0 | 0 | — | 2 | HisImportService (1), Import (1) |
| `api/HisService/Delete` | riêng | 0 | 2 | 0 | — | 1 | HisService (2) |
| `api/HisService/Get` | chung | 14 | 6 | 32 | `HIS_SERVICE` | 33 | ServiceReqList (4), SurgServiceReqExecute2 (4), ConnectionTest (3), HisImportIcdService (3), AssignService (2), AssignServiceEdit (2), CallPatientTypeAlter (2), EmpUser (2), HisAssignBlood (2), HisPricePolicy (2), HisService (2), Library.PrintTreatmentFinish (2), ServiceExecute (2), ApprovalSurgery (1), AssignPaan (1), BedBsty (1), ContentSubclinical (1), DebateDiagnostic (1), HIS.UC.FormType (1), HisCarerCard (1), HisCarerCardImport (1), HisImpKskService (1), HisImportKsk (1), HisImportPatient (1), HisServiceConditionImport (1), HisServiceReReInDiffDay (1), ImportHisBedBsty (1), KskInfomantionOfficials (1), Library.CheckRequireMediMate (1), LIS.Desktop.Plugins.SampleInfo (1), MaterialTypeCreate (1), MedicineTypeCreate (1), TreatmentList (1) |
| `api/HisService/GetView` | chung | 33 | 12 | 429 | `V_HIS_SERVICE` | 143 | Library.PrintServiceReq (61), ConnectionTest (37), Bordereau (10), SereServTein (10), HisServiceFollow (9), AssignPrescriptionCLS (8), AssignService (8), HisService (8), Library.ElectronicBill (8), ServiceReqList (8), ContentSubclinical (7), SurgServiceReqExecute2 (7), AssignPrescriptionYHCT (6), AssignServiceTest (6), AssignServiceTestMulti (6), ExportXmlQD130 (6), HisServiceCondition (6), KidneyShiftSchedule (6), SampleCollectionRoom (6), AssignNutrition (5), AssignPrescriptionPK (5), BedHistory (5), HIS.Desktop.LocalStorage.BackendData (5), Register (5), RegisterExamKiosk (5), TreatmentList (5), AssignPrescriptionKidney (4), ExamServiceReqExecute (4), HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk (4), Import (4), KskContractTestResultPrint (4), MedicineTypeCreate (4), MPS.Processor.Mps000106 (4), MPS.Processor.Mps000111 (4), TestServiceReqExcute (4), AssignBed (3), AssignNutritionEdit (3), CreateTransReqQR (3), ExportXmlQD4210 (3), HisImportServicePaty (3), HisServiceExclusive (3), HisServicePatyList (3), HisServiceSame (3), HisTestIndex (3), HisTrackingList (3), Library.PrintBordereau (3), RegisterV2 (3), RegisterV3 (3), ReturnMicrobiologicalResults (3), ServiceIcd (3), SwapService (3), TransactionList (3), UpdateExamServiceReq (3), AdjustmentTransaction (2), ApprovalExamSpecialist (2), AssignPaan (2), AssignServiceEdit (2), BedRoomPartial (2), BedRoomWithIn (2), ExaminationReqEdit (2), ExamServiceAdd (2), ExecuteRoom (2), HIS.UC.ExamServiceAdd (2), HIS.UC.FormType (2), HIS.UC.UCServiceRoomInfo (2), HisBedRoomIn (2), HisImportService (2), HisPtttGroup (2), HisServiceRetyCat (2), HisServiceSpeciality (2), HisServiceTestSample (2), ImportRegisterByXml (2), Library.PrintPatientUpdate (2), Library.PrintServiceReqTreatment (2), Library.PrintTestTotal (2), LIS.Desktop.Plugins.LisSampleList (2), LocalCacheManager (2), MPS.Processor.Mps000062 (2), MPS.Processor.Mps000102 (2), MPS.Processor.Mps000329 (2), MPS.Processor.Mps000430 (2), PatientUpdate (2), RoomService (2), ServiceMachine (2), ServicePatyListImport (2), ServiceReqResultView (2), SurgServiceReqExecute (2), TrackingCreate (2), TransactionBill (2), AllocateExecuteRoom (1), AncillaryServicePaty (1), AssignNoneMediService (1), BedAssign (1), EnterKskInfomantionQD831 (1), EnterKskInfomantionVer2 (1), ExpMestSaleTransactionList (1), HIS.Desktop (1), HIS.UC.ServiceRoom (1), HIS.UC.ServiceRoom Edit (1), HisBloodType (1), HisBltyService (1), HisImportServiceRetyCat (1), HisImportServiceRoom (1), HisImportTestIndex (1), HisMachineServMaty (1), HisServiceHein (1), HisTreatmentType (1), KskServiceEditList (1), KskSyncList (1), Library.CheckServiceExclusive (1), Library.FormMedicalRecord (1), Library.PrintTreatmentFinish (1), Library.XmlPrecheck (1), LIS.Desktop.Plugins.LisSample (1), LIS.Desktop.Plugins.SampleInfo (1), LIS.Desktop.Plugins.TestHistory (1), LisSampleUpdate (1), MaterialTypeCreate (1), MedicineSaleBill (1), MedicineVaccinBill (1), MediStockPeriod (1), MPS.Processor.Mps000096 (1), MPS.Processor.Mps000275 (1), MPS.Processor.Mps000517 (1), PayClinicalResult (1), RationSchedule (1), RationSumPrint (1), RehaServiceReqExecute (1), Remuneration (1), ReportAll (1), RestRetrType (1), SereServTeinBacterium (1), SereServTemplate (1), ServiceDefaultPaty (1), ServiceExecute (1), ServiceKsk (1), ServiceMaty (1), ServiceMety (1), ServiceReqSampleInfo (1), ServiceReqUpdateInstruction (1), ServSegrList (1), TransactionBillTwoInOne (1), TreatmentFinish (1) |
| `api/HisService/GetViewZip` | riêng | 1 | 0 | 429 | `V_HIS_SERVICE` | 123 | Library.PrintServiceReq (61), ConnectionTest (37), Bordereau (10), SereServTein (10), HisServiceFollow (9), AssignPrescriptionCLS (8), Library.ElectronicBill (8), ServiceReqList (8), AssignService (7), ContentSubclinical (7), SurgServiceReqExecute2 (7), AssignPrescriptionYHCT (6), ExportXmlQD130 (6), HisServiceCondition (6), KidneyShiftSchedule (6), SampleCollectionRoom (6), AssignPrescriptionPK (5), AssignServiceTest (5), AssignServiceTestMulti (5), BedHistory (5), HisService (5), Register (5), RegisterExamKiosk (5), TreatmentList (5), AssignNutrition (4), AssignPrescriptionKidney (4), ExamServiceReqExecute (4), HIS.Desktop.LocalStorage.BackendData (4), HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk (4), Import (4), KskContractTestResultPrint (4), MPS.Processor.Mps000106 (4), MPS.Processor.Mps000111 (4), TestServiceReqExcute (4), AssignBed (3), AssignNutritionEdit (3), CreateTransReqQR (3), ExportXmlQD4210 (3), HisImportServicePaty (3), HisTestIndex (3), HisTrackingList (3), Library.PrintBordereau (3), RegisterV2 (3), RegisterV3 (3), ReturnMicrobiologicalResults (3), SwapService (3), TransactionList (3), UpdateExamServiceReq (3), AdjustmentTransaction (2), ApprovalExamSpecialist (2), AssignPaan (2), AssignServiceEdit (2), BedRoomPartial (2), BedRoomWithIn (2), ExaminationReqEdit (2), ExamServiceAdd (2), ExecuteRoom (2), HIS.UC.ExamServiceAdd (2), HIS.UC.UCServiceRoomInfo (2), HisBedRoomIn (2), HisImportService (2), HisPtttGroup (2), HisServicePatyList (2), ImportRegisterByXml (2), Library.PrintPatientUpdate (2), Library.PrintServiceReqTreatment (2), Library.PrintTestTotal (2), LIS.Desktop.Plugins.LisSampleList (2), LocalCacheManager (2), MPS.Processor.Mps000062 (2), MPS.Processor.Mps000102 (2), MPS.Processor.Mps000329 (2), MPS.Processor.Mps000430 (2), PatientUpdate (2), ServicePatyListImport (2), ServiceReqResultView (2), SurgServiceReqExecute (2), TrackingCreate (2), TransactionBill (2), AllocateExecuteRoom (1), AssignNoneMediService (1), EnterKskInfomantionQD831 (1), EnterKskInfomantionVer2 (1), ExpMestSaleTransactionList (1), HIS.Desktop (1), HIS.UC.ServiceRoom (1), HIS.UC.ServiceRoom Edit (1), HisBltyService (1), HisImportServiceRetyCat (1), HisImportServiceRoom (1), HisImportTestIndex (1), HisServiceHein (1), HisTreatmentType (1), KskServiceEditList (1), KskSyncList (1), Library.CheckServiceExclusive (1), Library.FormMedicalRecord (1), Library.PrintTreatmentFinish (1), Library.XmlPrecheck (1), LIS.Desktop.Plugins.LisSample (1), LIS.Desktop.Plugins.SampleInfo (1), LIS.Desktop.Plugins.TestHistory (1), LisSampleUpdate (1), MedicineSaleBill (1), MedicineVaccinBill (1), MediStockPeriod (1), MPS.Processor.Mps000096 (1), MPS.Processor.Mps000275 (1), MPS.Processor.Mps000517 (1), PayClinicalResult (1), RationSchedule (1), RationSumPrint (1), RehaServiceReqExecute (1), ReportAll (1), SereServTeinBacterium (1), SereServTemplate (1), ServiceDefaultPaty (1), ServiceExecute (1), ServiceKsk (1), ServiceReqSampleInfo (1), ServiceReqUpdateInstruction (1), TransactionBillTwoInOne (1), TreatmentFinish (1) |
| `api/HisService/UpdateSdo` | riêng | 1 | 2 | 0 | — | 2 | HisService (2), MedicineTypeCreate (1) |
| `api/HisServiceChangeReq/Approve` | riêng | 1 | 0 | 0 | — | 1 | HisServiceChangeReqList (1) |
| `api/HisServiceChangeReq/CashierApprove` | riêng | 1 | 0 | 0 | — | 1 | HisServiceChangeReqList (1) |
| `api/HisServiceChangeReq/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceChangeReq/Create` | riêng | 1 | 0 | 0 | — | 1 | ExecuteRoom (1) |
| `api/HisServiceChangeReq/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisServiceChangeReqList (1) |
| `api/HisServiceChangeReq/Get` | riêng | 1 | 0 | 0 | — | 1 | ExecuteRoom (1) |
| `api/HisServiceChangeReq/GetView` | riêng | 1 | 1 | 0 | — | 2 | ExecuteRoom (1), HisServiceChangeReqList (1) |
| `api/HisServiceChangeReq/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceCondition/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisServiceCondition (2) |
| `api/HisServiceCondition/Create` | riêng | 0 | 1 | 0 | — | 1 | HisServiceCondition (1) |
| `api/HisServiceCondition/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisServiceConditionImport (1) |
| `api/HisServiceCondition/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisServiceCondition (1) |
| `api/HisServiceCondition/Get` | riêng | 2 | 2 | 33 | `HIS_SERVICE_CONDITION` | 14 | Library.PrintServiceReq (16), Bordereau (8), HisServiceCondition (2), AssignBed (1), AssignPrescriptionPK (1), AssignService (1), BedHistory (1), BedRoomWithIn (1), CallPatientTypeAlter (1), HIS.Desktop (1), HisImportServicePaty (1), HisServiceConditionImport (1), HisServicePatyList (1), TreatmentList (1) |
| `api/HisServiceCondition/Update` | riêng | 0 | 1 | 0 | — | 1 | HisServiceCondition (1) |
| `api/HisServiceConsult/Create` | riêng | 0 | 1 | 0 | — | 1 | HisServiceConsult (1) |
| `api/HisServiceConsult/GetByTreatment` | riêng | 0 | 1 | 0 | — | 1 | HisServiceConsult (1) |
| `api/HisServiceConsult/Update` | riêng | 0 | 1 | 0 | — | 1 | HisServiceConsult (1) |
| `api/HisServiceDefaultPaty/ChangeLock` | riêng | 0 | 1 | 0 | — | 1 | ServiceDefaultPaty (1) |
| `api/HisServiceDefaultPaty/Create` | riêng | 0 | 1 | 0 | — | 1 | ServiceDefaultPaty (1) |
| `api/HisServiceDefaultPaty/Delete` | riêng | 0 | 1 | 0 | — | 1 | ServiceDefaultPaty (1) |
| `api/HisServiceDefaultPaty/Get` | riêng | 0 | 1 | 0 | — | 1 | Library.ServiceDefaultPaty (1) |
| `api/HisServiceDefaultPaty/GetView` | riêng | 0 | 1 | 0 | — | 1 | ServiceDefaultPaty (1) |
| `api/HisServiceDefaultPaty/Update` | riêng | 0 | 1 | 0 | — | 1 | ServiceDefaultPaty (1) |
| `api/HisServiceExclusive/ChangeLock` | riêng | 0 | 1 | 0 | — | 1 | HisServiceExclusive (1) |
| `api/HisServiceExclusive/CreateList` | riêng | 0 | 1 | 0 | — | 1 | HisServiceExclusive (1) |
| `api/HisServiceExclusive/DeleteList` | riêng | 0 | 1 | 0 | — | 1 | HisServiceExclusive (1) |
| `api/HisServiceExclusive/Get` | riêng | 0 | 2 | 0 | — | 1 | HisServiceExclusive (2) |
| `api/HisServiceExclusive/GetView` | riêng | 0 | 1 | 0 | — | 1 | Library.CheckServiceExclusive (1) |
| `api/HisServiceExclusive/UpdateList` | riêng | 0 | 1 | 0 | — | 1 | HisServiceExclusive (1) |
| `api/HisServiceFollow/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisServiceFollow (2) |
| `api/HisServiceFollow/Create` | riêng | 0 | 1 | 0 | — | 1 | HisServiceFollow (1) |
| `api/HisServiceFollow/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisServiceFollow (1) |
| `api/HisServiceFollow/Get` | chung | 0 | 0 | 6 | `HIS_SERVICE_FOLLOW` | 5 | LocalCacheManager (2), Library.RegisterConfig (1), Register (1), RegisterV2 (1), RegisterV3 (1) |
| `api/HisServiceFollow/GetView` | chung | 1 | 2 | 6 | `V_HIS_SERVICE_FOLLOW` | 6 | AssignService (2), HisServiceFollow (2), LocalCacheManager (2), AssignBed (1), AssignNutrition (1), BrowseExportTicket (1) |
| `api/HisServiceFollow/Update` | riêng | 0 | 1 | 0 | — | 1 | HisServiceFollow (1) |
| `api/HisServiceGroup/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceGroup/Create` | riêng | 1 | 0 | 0 | — | 1 | AssignService (1) |
| `api/HisServiceGroup/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceGroup/Get` | chung | 3 | 1 | 14 | `HIS_SERVICE_GROUP` | 10 | AssignService (4), AssignServiceTest (3), AssignServiceTestMulti (3), LocalCacheManager (2), AppointmentService (1), AssignNutrition (1), HIS.Desktop (1), HIS.UC.FormType (1), ReportAll (1), ServSegrList (1) |
| `api/HisServiceGroup/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceHein/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisServiceHein (2) |
| `api/HisServiceHein/Create` | riêng | 0 | 1 | 0 | — | 1 | HisServiceHein (1) |
| `api/HisServiceHein/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisServiceHein (1) |
| `api/HisServiceHein/Get` | riêng | 0 | 1 | 0 | — | 1 | HisServiceHein (1) |
| `api/HisServiceHein/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisServiceHein (1) |
| `api/HisServiceHein/Update` | riêng | 0 | 1 | 0 | — | 1 | HisServiceHein (1) |
| `api/HisServiceMachine/CopyByMachine` | riêng | 1 | 0 | 0 | — | 1 | ServiceMachine (1) |
| `api/HisServiceMachine/CopyByService` | riêng | 1 | 0 | 0 | — | 1 | ServiceMachine (1) |
| `api/HisServiceMachine/CreateList` | riêng | 2 | 0 | 0 | — | 1 | ServiceMachine (2) |
| `api/HisServiceMachine/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | ServiceMachine (2) |
| `api/HisServiceMachine/Get` | riêng | 4 | 0 | 6 | `HIS_SERVICE_MACHINE` | 7 | ServiceExecute (2), ServiceMachine (2), SurgServiceReqExecute (2), BrowseExportTicket (1), ConnectionTest (1), SurgServiceReqExecute2 (1), TestServiceReqExcute (1) |
| `api/HisServiceMaty/CreateList` | riêng | 2 | 0 | 0 | — | 1 | ServiceMaty (2) |
| `api/HisServiceMaty/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | ServiceMaty (2) |
| `api/HisServiceMaty/Get` | riêng | 0 | 1 | 4 | `HIS_SERVICE_MATY` | 2 | AssignPrescriptionCLS (4), AssignPrescriptionPK (1) |
| `api/HisServiceMaty/GetView` | riêng | 2 | 0 | 0 | — | 1 | ServiceMaty (2) |
| `api/HisServiceMaty/UpdateList` | riêng | 2 | 0 | 0 | — | 1 | ServiceMaty (2) |
| `api/HisServiceMety/CreateList` | riêng | 3 | 0 | 0 | — | 2 | ServiceMety (2), HisImportService (1) |
| `api/HisServiceMety/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | ServiceMety (2) |
| `api/HisServiceMety/Get` | riêng | 0 | 1 | 4 | `HIS_SERVICE_METY` | 2 | AssignPrescriptionCLS (4), AssignPrescriptionPK (1) |
| `api/HisServiceMety/GetView` | riêng | 4 | 0 | 0 | — | 3 | ServiceMety (2), HisImportService (1), HisService (1) |
| `api/HisServiceMety/UpdateList` | riêng | 3 | 0 | 0 | — | 2 | ServiceMety (2), HisImportService (1) |
| `api/HisServiceNumOrder/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk (2) |
| `api/HisServiceNumOrder/Create` | riêng | 0 | 1 | 0 | — | 1 | HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk (1) |
| `api/HisServiceNumOrder/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk (1) |
| `api/HisServiceNumOrder/Get` | riêng | 0 | 1 | 2 | `HIS_SERVICE_NUM_ORDER` | 2 | Library.PrintServiceReqTreatment (2), HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk (1) |
| `api/HisServiceNumOrder/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk (1) |
| `api/HisServiceNumOrder/Update` | riêng | 0 | 1 | 0 | — | 1 | HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk (1) |
| `api/HisServicePackage/GetView` | chung | 0 | 8 | 3 | `V_HIS_SERVICE_PACKAGE` | 10 | LocalCacheManager (2), AssignNutrition (1), AssignPrescriptionCLS (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), AssignService (1), AssignServiceTest (1), AssignServiceTestMulti (1), HIS.UC.FormType (1), ReportAll (1) |
| `api/HisServicePaty/CreateList` | riêng | 6 | 0 | 0 | — | 5 | HisServicePatyList (2), HisImportServicePaty (1), Import (1), MaterialTypeCreate (1), MedicineTypeCreate (1) |
| `api/HisServicePaty/Delete` | riêng | 3 | 0 | 0 | — | 3 | HisServicePatyList (1), MaterialTypeCreate (1), MedicineTypeCreate (1) |
| `api/HisServicePaty/Get` | riêng | 3 | 0 | 1 | `HIS_SERVICE_PATY` | 4 | BrowseExportTicket (1), ConfirmPresBlood (1), HIS.UC.RoomExamService (1), HisServicePatyList (1) |
| `api/HisServicePaty/GetAppliedView` | chung | 1 | 7 | 0 | — | 6 | ExpMestSaleEdit (3), ImpMestCreate (1), InitImpMestEdit (1), InveImpMestEdit (1), ManuImpMestUpdate (1), OtherImpMestUpdate (1) |
| `api/HisServicePaty/GetView` | chung | 9 | 1 | 74 | `V_HIS_SERVICE_PATY` | 44 | HIS.Desktop.LocalStorage.BackendData (6), ExpMestSaleCreateV2 (5), AssignService (4), AssignServiceTest (4), ServiceKsk (4), AssignBed (3), CallPatientTypeAlter (3), HisAssignBlood (3), HisServicePatyList (3), RegisterExamKiosk (3), AssignNutrition (2), AssignNutritionEdit (2), AssignServiceEdit (2), AssignServiceTestMulti (2), BedRoomWithIn (2), Bordereau (2), HIS.UC.Service (2), HIS.UC.ServiceRoom (2), HisService (2), LocalCacheManager (2), MaterialTypeCreate (2), MedicineTypeCreate (2), AssignPaan (1), AssignPrescriptionYHCT (1), BedHistory (1), ChooseRoom (1), DispenseMedicine (1), ExamServiceAdd (1), ExpMestSaleCreate (1), HIS.Desktop (1), HIS.UC.ExamServiceAdd (1), HIS.UC.FormType (1), HisBedRoomIn (1), HisRationSum (1), ImpMestCreate (1), KidneyShiftSchedule (1), PackingMaterial (1), PharmacyCashier (1), RationSchedule (1), RegisterV3 (1), RegisterVaccination (1), ReportAll (1), SwapService (1), UpdateExamServiceReq (1) |
| `api/HisServicePaty/GetViewZip` | riêng | 1 | 0 | 74 | `V_HIS_SERVICE_PATY` | 41 | ExpMestSaleCreateV2 (5), HIS.Desktop.LocalStorage.BackendData (5), AssignService (4), AssignServiceTest (4), ServiceKsk (4), AssignBed (3), CallPatientTypeAlter (3), HisAssignBlood (3), RegisterExamKiosk (3), AssignNutrition (2), AssignNutritionEdit (2), AssignServiceEdit (2), AssignServiceTestMulti (2), BedRoomWithIn (2), Bordereau (2), HIS.UC.Service (2), HIS.UC.ServiceRoom (2), LocalCacheManager (2), AssignPaan (1), AssignPrescriptionYHCT (1), BedHistory (1), ChooseRoom (1), DispenseMedicine (1), ExamServiceAdd (1), ExpMestSaleCreate (1), HIS.Desktop (1), HIS.UC.ExamServiceAdd (1), HisBedRoomIn (1), HisRationSum (1), HisService (1), HisServicePatyList (1), ImpMestCreate (1), KidneyShiftSchedule (1), PackingMaterial (1), PharmacyCashier (1), RationSchedule (1), RegisterV3 (1), RegisterVaccination (1), ReportAll (1), SwapService (1), UpdateExamServiceReq (1) |
| `api/HisServicePaty/Update` | riêng | 1 | 0 | 0 | — | 1 | HisServicePatyList (1) |
| `api/HisServicePaty/UpdateList` | riêng | 2 | 0 | 0 | — | 2 | MaterialTypeCreate (1), MedicineTypeCreate (1) |
| `api/HisServicePatyPrPo/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisServicePatyPrpo/GetView` | suy từ cache | 0 | 0 | 1 | `V_HIS_SERVICE_PATY_PRPO` | 1 | ServicePackageView (1) |
| `api/HisServiceRati/Create` | riêng | 1 | 0 | 0 | — | 1 | HisService (1) |
| `api/HisServiceRati/Get` | riêng | 3 | 0 | 1 | `HIS_SERVICE_RATI` | 4 | AssignNutrition (1), AssignNutritionEdit (1), HisService (1), RationSchedule (1) |
| `api/HisServiceReport/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceReq/AssignNoneMediService` | riêng | 1 | 0 | 0 | — | 1 | AssignNoneMediService (1) |
| `api/HisServiceReq/AssignService` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceReq/AssignServiceByInstructionTimes` | riêng | 1 | 1 | 0 | — | 2 | AssignBed (1), AssignService (1) |
| `api/HisServiceReq/AssignServiceExternalBlood` | riêng | 1 | 0 | 0 | — | 1 | HisAssignBlood (1) |
| `api/HisServiceReq/AssignTestForBlood` | riêng | 0 | 2 | 0 | — | 2 | AssignServiceTest (1), AssignServiceTestMulti (1) |
| `api/HisServiceReq/BloodPresCreate` | chung | 0 | 1 | 0 | — | 1 | HisAssignBlood (1) |
| `api/HisServiceReq/BloodPresUpdate` | riêng | 0 | 1 | 0 | — | 1 | HisAssignBlood (1) |
| `api/HisServiceReq/Call` | chung | 0 | 4 | 0 | — | 2 | ExecuteRoom (3), PaanExecuteList (1) |
| `api/HisServiceReq/ChangeMain` | riêng | 1 | 0 | 0 | — | 1 | ServiceReqList (1) |
| `api/HisServiceReq/ChangeRoom` | chung | 1 | 2 | 0 | — | 3 | AllocateExecuteRoom (1), ChangeExamRoomProcess (1), ExaminationReqEdit (1) |
| `api/HisServiceReq/ChangeRoomList` | chung | 0 | 1 | 0 | — | 1 | ServiceReqList (1) |
| `api/HisServiceReq/CheckAssignSimultaneity` | riêng | 14 | 0 | 0 | — | 12 | AssignPrescriptionPK (2), AssignPrescriptionYHCT (2), AssignBed (1), AssignPaan (1), AssignService (1), AssignServiceEdit (1), BedHistory (1), ExamServiceReqExecute (1), ExecuteRoom (1), HisAssignBlood (1), ServiceReqUpdateInstruction (1), TrackingCreate (1) |
| `api/HisServiceReq/CheckPharmacology` | riêng | 0 | 4 | 0 | — | 4 | AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1) |
| `api/HisServiceReq/CheckSereTimes` | riêng | 17 | 0 | 0 | — | 13 | AssignPrescriptionPK (4), SurgServiceReqExecute (2), AssignBed (1), AssignPaan (1), AssignPrescriptionYHCT (1), AssignService (1), AssignServiceEdit (1), BedHistory (1), ExamServiceReqExecute (1), ExecuteRoom (1), HisAssignBlood (1), ServiceReqUpdateInstruction (1), TrackingCreate (1) |
| `api/HisServiceReq/CheckSurgSimultaneily` | riêng | 6 | 0 | 0 | — | 2 | SurgServiceReqExecute (5), ServiceExecute (1) |
| `api/HisServiceReq/CreateByBedLog` | riêng | 1 | 0 | 0 | — | 1 | BedHistory (1) |
| `api/HisServiceReq/CreateCombo` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceReq/CreateList` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceReq/Delete` | chung | 7 | 7 | 0 | — | 9 | ServiceReqList (4), BedRoomPartial (2), TrackingCreate (2), AssignNutritionRefectory (1), BedHistory (1), ExpMestAggregate (1), ExpMestAggrExam (1), KidneyShiftSchedule (1), ServiceExecute (1) |
| `api/HisServiceReq/ExamAddition` | riêng | 0 | 1 | 0 | — | 1 | ExamServiceAdd (1) |
| `api/HisServiceReq/ExamChange` | riêng | 1 | 0 | 0 | — | 1 | UpdateExamServiceReq (1) |
| `api/HisServiceReq/ExamRegister` | chung | 2 | 6 | 0 | — | 5 | RegisterV2 (3), Register (2), HisImportPatient (1), ImportRegisterByXml (1), RegisterV3 (1) |
| `api/HisServiceReq/ExamRegisterKiosk` | riêng | 2 | 0 | 0 | — | 1 | RegisterExamKiosk (2) |
| `api/HisServiceReq/ExamUpdate` | riêng | 3 | 0 | 0 | — | 1 | ExamServiceReqExecute (3) |
| `api/HisServiceReq/ExpPresCreateByConfig` | riêng | 2 | 0 | 0 | — | 2 | ExecuteRoom (1), ServiceExecute (1) |
| `api/HisServiceReq/Finish` | chung | 3 | 7 | 0 | — | 10 | EnterKskInfomantion (1), EnterKskInfomantionQD831 (1), EnterKskInfomantionVer2 (1), ExamServiceReqExecute (1), Hemodialysis (1), KskInfomantionOfficials (1), Optometrist (1), RehaServiceReqExecute (1), ServiceExecuteGroup (1), TestServiceExecute (1) |
| `api/HisServiceReq/FinishWithTime` | riêng | 4 | 0 | 0 | — | 4 | ExamServiceReqExecute (1), ServiceExecute (1), SurgServiceReqExecute (1), TestServiceReqExcute (1) |
| `api/HisServiceReq/Get` | chung | 201 | 102 | 1 | `HIS_SERVICE_REQ` | 122 | ExamServiceReqExecute (22), Library.PrintBordereau (22), TreatmentFinish (12), AssignPrescriptionPK (11), Library.PrintPrescription (10), TrackingCreate (10), ServiceReqList (8), BedRoomPartial (7), ConnectionTest (7), ExpMestViewDetail (6), SereServTein (6), ExpMestSaleCreate (5), OtherFormAssTreatment (5), TreatmentList (5), ApprovalExamSpecialist (4), CallPatientVer5 (4), CareCreate (4), ReportCountTreatment (4), ServiceExecute (4), TreatmentHistory (4), BedHistory (3), CallPatientTypeAlter (3), ExecuteRoom (3), Hemodialysis (3), HIS.UC.ExamTreatmentFinish (3), HIS.UC.TreatmentFinish (3), InterconnectionPrescription (3), SereServTeinBacterium (3), ServiceReqResultView (3), TestServiceExecute (3), AggrExpMestDetail (2), ApprovaleDebate (2), ApprovalPrescriptionPK (2), AssignPrescriptionCLS (2), AssignPrescriptionYHCT (2), Bordereau (2), CallPatientV4 (2), ContentSubclinical (2), ExpMestAggrExam (2), ExpMestDetailBCS (2), HisKskDriverCreate (2), HisTrackingList (2), Library.PrintTestTotal (2), Library.PrintTreatmentFinish (2), LIS.Desktop.Plugins.SampleInfo (2), PayClinicalResult (2), PharmacyCashier (2), PublicMedicineByPhased (2), SamplePathologyReq (2), SurgServiceReqExecute (2), TransDepartment (2), UpdateExamServiceReq (2),  AccidentHurt (1), AggrExpMestPrintFilter (1), AppointmentInfo (1), ApprovaleDebateList (1), ApprovalExamAnesthesia (1), ApprovalExportPrescription (1), ApprovalSurgery (1), ApproveServiceReqCLS (1), AssignNutritionEdit (1), AssignPrescriptionKidney (1), AssignServiceEdit (1), BedAssign (1), BloodTransfusion (1), CallPatient (1), CallPatientCLS (1), CallPatientDepartment (1), CallPatientExam (1), CallPatientExamV2 (1), CallPatientTP (1), CallPatientV3 (1), CallPatientV5 (1), ChangeExamRoomProcess (1), DebateDiagnostic (1), DrugInterventionInfo (1), EnterKskInfomantionQD831 (1), EnterKskInfomantionVer2 (1), ExaminationReqEdit (1), ExamServiceAdd (1), ExamServiceReqResult (1), ExpMestAggregate (1), ExpMestSaleCreateV2 (1), HemodialysisDispensary (1), HIS.UC.Hospitalize (1), HIS.UC.PlusInfo (1), HisAssignBlood (1), Hospitalize (1), InfusionList (1), KskContractTestResultPrint (1), KskSyncList (1), KskSyncListQD831 (1), Library.ConnectWhoCnd (1), Library.PrintAggrExpMest (1), Library.PrintPublicMedicines (1), Library.PrintServiceReq (1), LIS.Desktop.Plugins.LisSampleList (1), LIS.Desktop.Plugins.TestHistory (1), ListSurgMisuByTreatment (1), MealRationDetail (1), MedicineIsUsedPatient (1), MobaPrescriptionCreate (1), Optometrist (1), OtherFormAssService (1), OtherFormAssServiceReq (1), PublicMedicineByDate (1), PublicMedicineGeneral (1), PublicMedicineMultiPatient (1), PublicServiceBedRoom (1), PublicServices_NT (1), Repay (1), ReportAll (1), ReturnMicrobiologicalResults (1), SampleCollectionRoom (1), ServiceReqPatient (1), ServiceReqSampleInfo (1), ServiceReqSessionDetail (1), SumaryTestResults (1), TrackingInMediRecord (1), TransactionBill (1), TreatmentIcdEdit (1), TreatmentLockFee (1) |
| `api/HisServiceReq/GetAttachAssignPrint` | riêng | 4 | 0 | 0 | — | 2 | TransactionBill (3), AdjustmentTransaction (1) |
| `api/HisServiceReq/GetCount` | riêng | 4 | 0 | 0 | — | 3 | ExecuteRoom (2), PaanExecuteList (1), PayClinicalResult (1) |
| `api/HisServiceReq/GetDHisServiceReq2` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceReq/GetDynamic` | riêng | 4 | 4 | 0 | — | 6 | AssignPrescriptionPK (2), HIS.UC.TreeSereServ7 (2), AssignBed (1), AssignService (1), ExecuteRoom (1), ServiceReqList (1) |
| `api/HisServiceReq/GetEstimateWaiting` | riêng | 1 | 0 | 0 | — | 1 | Library.PrintServiceReq (1) |
| `api/HisServiceReq/GetGroupByDate` | chung | 0 | 1 | 0 | — | 1 | BedRoomPartial (1) |
| `api/HisServiceReq/GetLView` | riêng | 3 | 1 | 0 | — | 2 | ExecuteRoom (3), PaanExecuteList (1) |
| `api/HisServiceReq/GetLView1` | riêng | 1 | 0 | 0 | — | 1 | AllocateExecuteRoom (1) |
| `api/HisServiceReq/GetMaxNumOrder` | riêng | 2 | 0 | 0 | — | 2 | Library.PrintServiceReq (1), MPS.Processor.Mps000276 (1) |
| `api/HisServiceReq/GetServiceReqCLS` | riêng | 0 | 1 | 0 | — | 1 | CoordinationServiceReqCLS (1) |
| `api/HisServiceReq/GetServicesNotComplete` | riêng | 1 | 0 | 0 | — | 1 | ExamServiceReqExecute (1) |
| `api/HisServiceReq/GetSuggestRoom` | riêng | 0 | 1 | 0 | — | 1 | AssignService (1) |
| `api/HisServiceReq/GetView` | chung | 89 | 43 | 0 | — | 70 | Library.PrintOtherForm (9), ServiceReqList (9), TreatmentList (8), ExamServiceReqExecute (5), SampleCollectionRoom (5), ExpMestViewDetail (4), ServiceReqUpdateInstruction (4), AllocateExecuteRoom (3), EnterKskInfomantionQD831 (3), SurgServiceReqExecute (3), AssignPrescriptionYHCT (2), BrowseExportTicket (2), CreateTransReqQR (2), DebateDiagnostic (2), EmrDocument (2), EnterKskInfomantionVer2 (2), ExecuteRoom (2), ExpMestSaleTransactionList (2), ExportBlood (2), Library.OtherForm (2), Library.PrintTestTotal (2), LIS.Desktop.Plugins.SampleInfo (2), OtherForms (2), PatientUpdate (2), SereServTein (2), ServiceExecute (2), ServiceReqResultView (2), TestServiceReqExcute (2), TransactionList (2), AdjustmentTransaction (1), AssignBed (1), AssignNutritionEdit (1), AssignPaan (1), AssignPrescriptionPK (1), AssignService (1), AssignServiceTest (1), AssignServiceTestMulti (1), BedLog (1), BedRoomPartial (1), ChangeExamRoomProcess (1), ContentSubclinical (1), CoordinationServiceReqCLS (1), Debate (1), DepositService (1), DepositServiceKiosk (1), EnterKskInfomantion (1), ExaminationReqEdit (1), ExecuteRoomPartialKXN (1), HisAssignBlood (1), HisExportMestMedicine (1), HisServiceChangeReqList (1), HisTreatmentRecordChecking (1), KskInfomantionOfficials (1), Library.PrintPatientUpdate (1), Library.PrintServiceReq (1), Library.PrintServiceReqTreatment (1), Library.PrintTreatmentFinish (1), MobaPrescriptionCreate (1), OtherFormAssService (1), PaanExecuteList (1), RegisterExamKiosk (1), RehaServiceReqExecute (1), ReturnMicrobiologicalResults (1), SamplePathologyReq (1), ServiceExecuteGroup (1), ServiceReqUpdateSampleType (1), SurgServiceReqExecute2 (1), TrackingCreate (1), Transaction (1), TransactionBill (1) |
| `api/HisServiceReq/getView` | riêng | 3 | 0 | 0 | — | 1 | ExecuteRoom (3) |
| `api/HisServiceReq/GetView1` | chung | 2 | 0 | 0 | — | 2 | HisRationSum (1), RationSumPrint (1) |
| `api/HisServiceReq/GetView10` | riêng | 2 | 0 | 0 | — | 2 | AssignNutritionRefectory (1), HisRationSum (1) |
| `api/HisServiceReq/GetView11` | riêng | 2 | 0 | 0 | — | 1 | ExpMestSaleCreate (2) |
| `api/HisServiceReq/GetView12` | riêng | 3 | 0 | 0 | — | 2 | TransDepartment (2), TreatmentFinish (1) |
| `api/HisServiceReq/GetView2` | chung | 0 | 4 | 0 | — | 3 | KskInfomantionOfficials (2), EnterKskInfomantion (1), HisServiceReqByTracking (1) |
| `api/HisServiceReq/GetView3` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceReq/GetView4` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceReq/GetView5` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceReq/GetView6` | riêng | 1 | 4 | 0 | — | 5 | AppointmentService (1), AssignNutrition (1), AssignService (1), AssignServiceTest (1), AssignServiceTestMulti (1) |
| `api/HisServiceReq/GetView7` | riêng | 1 | 2 | 0 | — | 3 | AssignPrescriptionKidney (1), HemodialysisDispensary (1), HIS.UC.PeriousExpMestList (1) |
| `api/HisServiceReq/GetView8` | riêng | 1 | 1 | 0 | — | 2 | Hemodialysis (1), HemodialysisDispensary (1) |
| `api/HisServiceReq/GetView9` | riêng | 0 | 1 | 0 | — | 1 | KidneyShiftSchedule (1) |
| `api/HisServiceReq/GetViewDynamic` | riêng | 1 | 0 | 0 | — | 1 | ExecuteRoom (1) |
| `api/HisServiceReq/GetViewUsingOrder` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceReq/GetViewWithHospitalFeeInfo` | chung | 0 | 2 | 0 | — | 2 | CallPatient (1), CallPatientVer5 (1) |
| `api/HisServiceReq/InPatientPresCreate` | riêng | 0 | 4 | 0 | — | 4 | AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1) |
| `api/HisServiceReq/InPatientPresUpdate` | riêng | 0 | 4 | 0 | — | 4 | AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1) |
| `api/HisServiceReq/KidneySchedule` | riêng | 0 | 1 | 0 | — | 1 | KidneyShiftSchedule (1) |
| `api/HisServiceReq/KskExecute` | riêng | 0 | 1 | 0 | — | 1 | EnterKskInfomantion (1) |
| `api/HisServiceReq/KskExecuteV2` | riêng | 1 | 0 | 0 | — | 1 | EnterKskInfomantionVer2 (1) |
| `api/HisServiceReq/KskOfficials` | riêng | 0 | 1 | 0 | — | 1 | KskInfomantionOfficials (1) |
| `api/HisServiceReq/ListPaanBlock` | riêng | 1 | 0 | 0 | — | 1 | SamplePathologyReq (1) |
| `api/HisServiceReq/OutPatientPresCreate` | riêng | 0 | 1 | 0 | — | 1 | AssignPrescriptionYHCT (1) |
| `api/HisServiceReq/OutPatientPresCreateList` | riêng | 0 | 2 | 0 | — | 2 | AssignPrescriptionKidney (1), AssignPrescriptionPK (1) |
| `api/HisServiceReq/OutPatientPresUpdate` | riêng | 0 | 3 | 0 | — | 3 | AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1) |
| `api/HisServiceReq/PaanBlock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceReq/PaanCancelSample` | riêng | 0 | 1 | 0 | — | 1 | SamplePathologyReq (1) |
| `api/HisServiceReq/PaanCreate` | riêng | 1 | 0 | 0 | — | 1 | AssignPaan (1) |
| `api/HisServiceReq/PaanIntructionNote` | riêng | 0 | 1 | 0 | — | 1 | SamplePathologyReq (1) |
| `api/HisServiceReq/PaanTakeSample` | riêng | 0 | 1 | 0 | — | 1 | SamplePathologyReq (1) |
| `api/HisServiceReq/RationCreate` | riêng | 0 | 1 | 0 | — | 1 | AssignNutrition (1) |
| `api/HisServiceReq/RehaUpdate` | riêng | 1 | 0 | 0 | — | 1 | RehaServiceReqExecute (1) |
| `api/HisServiceReq/RequestOrder` | riêng | 2 | 1 | 0 | — | 3 | ExecuteRoom (1), SamplePathologyReq (1), ServiceReqList (1) |
| `api/HisServiceReq/SendToOldSystem` | riêng | 1 | 0 | 0 | — | 1 | ServiceReqList (1) |
| `api/HisServiceReq/Start` | chung | 0 | 9 | 0 | — | 7 | ExecuteRoom (2), SurgServiceReqExecute2 (2), Hemodialysis (1), PaanExecuteList (1), PayClinicalResult (1), ServiceExecute (1), ServiceExecuteGroup (1) |
| `api/HisServiceReq/SubclinicalPresCreate` | riêng | 0 | 1 | 0 | — | 1 | AssignPrescriptionCLS (1) |
| `api/HisServiceReq/SubclinicalPresUpdate` | riêng | 0 | 1 | 0 | — | 1 | AssignPrescriptionCLS (1) |
| `api/HisServiceReq/SurgAssignAndCopy` | riêng | 0 | 1 | 0 | — | 1 | SurgServiceReqExecute (1) |
| `api/HisServiceReq/SurgCalendarAdd` | riêng | 1 | 0 | 0 | — | 1 | ApprovalSurgery (1) |
| `api/HisServiceReq/SurgCalendarRemove` | riêng | 1 | 0 | 0 | — | 1 | ApprovalSurgery (1) |
| `api/HisServiceReq/SurgPlan` | riêng | 1 | 0 | 0 | — | 1 | ApprovalSurgery (1) |
| `api/HisServiceReq/SurgPlanApprove` | riêng | 1 | 0 | 0 | — | 1 | ApprovalSurgery (1) |
| `api/HisServiceReq/SurgPlanReject` | riêng | 1 | 0 | 0 | — | 1 | ApprovalSurgery (1) |
| `api/HisServiceReq/SurgPlanUnapprove` | riêng | 1 | 0 | 0 | — | 1 | ApprovalSurgery (1) |
| `api/HisServiceReq/SurgPlanUnreject` | riêng | 1 | 0 | 0 | — | 1 | ApprovalSurgery (1) |
| `api/HisServiceReq/SurgUpdate` | riêng | 3 | 0 | 0 | — | 3 | EnterInforBeforeSurgery (1), SurgServiceReqExecute (1), SurgServiceReqExecute2 (1) |
| `api/HisServiceReq/SurgUpdateList` | riêng | 1 | 0 | 0 | — | 1 | SurgServiceReqExecute (1) |
| `api/HisServiceReq/Unfinish` | chung | 0 | 7 | 0 | — | 7 | EnterKskInfomantion (1), ExecuteRoom (1), Hemodialysis (1), KskInfomantionOfficials (1), PaanExecuteList (1), PayClinicalResult (1), SurgServiceReqExecute2 (1) |
| `api/HisServiceReq/UnStart` | chung | 0 | 10 | 0 | — | 5 | ExecuteRoom (3), PayClinicalResult (3), PaanExecuteList (2), Hemodialysis (1), SurgServiceReqExecute2 (1) |
| `api/HisServiceReq/Update` | riêng | 1 | 0 | 0 | — | 1 | TrackingCreate (1) |
| `api/HisServiceReq/UpdateCommonInfo` | riêng | 1 | 0 | 0 | — | 1 | ServiceReqUpdateInstruction (1) |
| `api/HisServiceReq/UpdateCoordination` | riêng | 0 | 1 | 0 | — | 1 | CoordinationServiceReqCLS (1) |
| `api/HisServiceReq/UpdateIsNotRequireFee` | riêng | 1 | 0 | 0 | — | 1 | ApproveServiceReqCLS (1) |
| `api/HisServiceReq/UpdateJsonForm` | riêng | 1 | 0 | 0 | — | 1 | Library.FormOtherServiceReq (1) |
| `api/HisServiceReq/UpdateJsonPrintId` | chung | 0 | 9 | 0 | — | 9 | AssignBed (1), AssignNutrition (1), AssignService (1), AssignServiceTest (1), AssignServiceTestMulti (1), Library.PrintOtherForm (1), OtherFormAssService (1), OtherFormAssServiceReq (1), ServiceReqList (1) |
| `api/HisServiceReq/UpdateSampleInfo` | riêng | 2 | 0 | 0 | — | 2 | ServiceReqList (1), ServiceReqSampleInfo (1) |
| `api/HisServiceReq/UpdateSampleType` | riêng | 5 | 0 | 0 | — | 3 | AssignBed (2), AssignService (2), ServiceReqUpdateSampleType (1) |
| `api/HisServiceReq/UpdateSentErx` | riêng | 1 | 0 | 0 | — | 1 | InterconnectionPrescription (1) |
| `api/HisServiceReq/UpdateSereServ` | chung | 0 | 1 | 0 | — | 1 | AssignServiceEdit (1) |
| `api/HisServiceReq/UpdateSereServRation` | riêng | 1 | 0 | 0 | — | 1 | AssignNutritionEdit (1) |
| `api/HisServiceReq/UpdateTemporaryPres` | riêng | 0 | 1 | 0 | — | 1 | TrackingCreate (1) |
| `api/HisServiceReq/UpdateToTemporaryPres` | riêng | 1 | 0 | 0 | — | 1 | ServiceReqList (1) |
| `api/HisServiceReqMaty/Get` | riêng | 19 | 14 | 0 | — | 26 | AssignPrescriptionPK (4), TrackingCreate (3), Library.PrintTestTotal (2), ServiceReqList (2), AntibioticRequestList (1), ApprovalExamSpecialist (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), ExamServiceReqExecute (1), ExpMestDetailBCS (1), ExpMestSaleCreate (1), ExpMestSaleCreateV2 (1), ExpMestViewDetail (1), HIS.UC.PeriousExpMestList (1), HisExportMestMedicine (1), HisTrackingList (1), Library.PrintPrescription (1), PharmacyCashier (1), PublicMedicineByDate (1), PublicMedicineGeneral (1), PublicServices_NT (1), SurgServiceReqExecute (1), TrackingInMediRecord (1), TransactionBill (1), TreatmentLockFee (1) |
| `api/HisServiceReqMaty/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceReqMety/Get` | riêng | 23 | 14 | 0 | — | 26 | AssignPrescriptionPK (6), TrackingCreate (3), InterconnectionPrescription (2), Library.PrintPrescription (2), Library.PrintTestTotal (2), ServiceReqList (2), AntibioticRequestList (1), ApprovalExamSpecialist (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), ExamServiceReqExecute (1), ExpMestDetailBCS (1), ExpMestSaleCreate (1), ExpMestSaleCreateV2 (1), ExpMestViewDetail (1), HIS.UC.PeriousExpMestList (1), HisExportMestMedicine (1), HisTrackingList (1), PharmacyCashier (1), PublicMedicineByDate (1), PublicMedicineGeneral (1), PublicServices_NT (1), TrackingInMediRecord (1), TransactionBill (1), TreatmentLockFee (1) |
| `api/HisServiceReqMety/GetView` | riêng | 5 | 1 | 0 | — | 5 | InfusionList (2), AssignPrescriptionPK (1), Hemodialysis (1), HemodialysisDispensary (1), MediReactCreate (1) |
| `api/HisServiceReqMety/UpdateCommonInfo` | riêng | 1 | 0 | 0 | — | 1 | ServiceReqList (1) |
| `api/HisServiceReqStt/Get` | chung | 0 | 10 | 22 | `HIS_SERVICE_REQ_STT` | 22 | Hemodialysis (4), KskInfomantionOfficials (4), EnterKskInfomantion (3), LocalCacheManager (2), ServiceReqList (2), AllocateExecuteRoom (1), CallPatient (1), CallPatientCLS (1), CallPatientTP (1), CallPatientV3 (1), CallPatientV4 (1), CallPatientV5 (1), CallPatientV6 (1), CallPatientV8 (1), CallPatientVer5 (1), ExaminationReqEdit (1), HIS.UC.FormType (1), InterconnectionPrescription (1), KidneyShiftSchedule (1), Library.PrintServiceReq (1), ReportAll (1), UpdateExamServiceReq (1) |
| `api/HisServiceReqType/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceReqType/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceReqType/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceReqType/Get` | chung | 0 | 4 | 82 | `HIS_SERVICE_REQ_TYPE` | 25 | AssignBed (12), AssignService (12), AssignServiceTest (11), AssignServiceTestMulti (11), BedRoomPartial (4), Library.PrintServiceReq (4), TreatmentHistory (4), ApprovaleDebate (2), ApprovalExamAnesthesia (2), ApprovalExamSpecialist (2), ExamServiceReqExecute (2), HIS.UC.FormType (2), KskInfomantionOfficials (2), LocalCacheManager (2), ServiceExecute (2), ServiceReqList (2), ServiceReqType (2), AllocateExecuteRoom (1), AssignNoneMediService (1), EnterKskInfomantion (1), ExecuteRoom (1), HisTreatmentRecordChecking (1), InterconnectionPrescription (1), ReportAll (1), TreatmentList (1) |
| `api/HisServiceReqType/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceRereTime/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisServiceReReInDiffDay (2) |
| `api/HisServiceRereTime/Create` | riêng | 0 | 1 | 0 | — | 1 | HisServiceReReInDiffDay (1) |
| `api/HisServiceRereTime/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisServiceReReInDiffDay (1) |
| `api/HisServiceRereTime/GetView` | riêng | 0 | 2 | 0 | — | 1 | HisServiceReReInDiffDay (2) |
| `api/HisServiceRereTime/Update` | riêng | 0 | 1 | 0 | — | 1 | HisServiceReReInDiffDay (1) |
| `api/HisServiceRetyCat/CopyByRetyCat` | riêng | 1 | 0 | 0 | — | 1 | HisServiceRetyCat (1) |
| `api/HisServiceRetyCat/CopyByService` | riêng | 1 | 0 | 0 | — | 1 | HisServiceRetyCat (1) |
| `api/HisServiceRetyCat/CreateList` | riêng | 3 | 0 | 0 | — | 2 | HisServiceRetyCat (2), HisImportServiceRetyCat (1) |
| `api/HisServiceRetyCat/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | HisServiceRetyCat (2) |
| `api/HisServiceRetyCat/Get` | riêng | 3 | 0 | 0 | — | 2 | HisServiceRetyCat (2), HisImportServiceRetyCat (1) |
| `api/HisServiceRetyCat/Getview` | riêng | 0 | 1 | 0 | — | 1 | HIS.UC.FormType (1) |
| `api/HisServiceRoom/CopyByRoom` | riêng | 2 | 0 | 0 | — | 2 | HisServiceSame (1), RoomService (1) |
| `api/HisServiceRoom/CopyByService` | riêng | 2 | 0 | 0 | — | 2 | HisServiceSame (1), RoomService (1) |
| `api/HisServiceRoom/CreateList` | riêng | 4 | 0 | 0 | — | 3 | RoomService (2), HisImportServiceRoom (1), HisServiceSame (1) |
| `api/HisServiceRoom/DeleteList` | riêng | 3 | 0 | 0 | — | 2 | RoomService (2), HisServiceSame (1) |
| `api/HisServiceRoom/Get` | riêng | 1 | 0 | 2 | `HIS_SERVICE_ROOM` | 3 | AssignServiceEdit (1), ExecuteRoom (1), RationSchedule (1) |
| `api/HisServiceRoom/GetView` | chung | 8 | 3 | 76 | `V_HIS_SERVICE_ROOM` | 45 | AssignNutrition (8), AssignService (7), AssignNutritionEdit (4), HIS.UC.ExamServiceAdd (4), AssignBed (3), AssignServiceTest (3), AssignServiceTestMulti (3), BedHistory (3), HIS.Desktop.LocalStorage.BackendData (3), HIS.UC.ExamFinish (3), HIS.UC.Service (3), RoomService (3), AssignServiceEdit (2), BedLog (2), ExaminationReqEdit (2), ExecuteRoom (2), HIS.UC.UCServiceRoomInfo (2), LocalCacheManager (2), ServiceKsk (2), ApprovalSurgery (1), AssignNoneMediService (1), AssignPaan (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), BedAssign (1), BedRoomWithIn (1), ChangeExamRoomProcess (1), ExamServiceAdd (1), HIS.Desktop (1), HIS.UC.FormType (1), HIS.UC.ServiceRoom Edit (1), HisAssignBlood (1), HisBedRoomIn (1), HisExecuteRoom (1), HisImportServiceRoom (1), ImportRegisterByXml (1), KskServiceEditList (1), Register (1), RegisterExamKiosk (1), ReportAll (1), SurgServiceReqExecute2 (1), SwapService (1), UpdateExamServiceReq (1) |
| `api/HisServiceRoom/GetViewZip` | riêng | 1 | 0 | 76 | `V_HIS_SERVICE_ROOM` | 39 | AssignNutrition (8), AssignService (7), AssignNutritionEdit (4), HIS.UC.ExamServiceAdd (4), AssignBed (3), AssignServiceTest (3), AssignServiceTestMulti (3), BedHistory (3), HIS.UC.ExamFinish (3), HIS.UC.Service (3), BedLog (2), ExaminationReqEdit (2), ExecuteRoom (2), HIS.Desktop.LocalStorage.BackendData (2), HIS.UC.UCServiceRoomInfo (2), LocalCacheManager (2), ServiceKsk (2), AssignNoneMediService (1), AssignPaan (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), BedAssign (1), BedRoomWithIn (1), ChangeExamRoomProcess (1), ExamServiceAdd (1), HIS.Desktop (1), HIS.UC.ServiceRoom Edit (1), HisAssignBlood (1), HisBedRoomIn (1), ImportRegisterByXml (1), KskServiceEditList (1), Register (1), RegisterExamKiosk (1), ReportAll (1), SurgServiceReqExecute2 (1), SwapService (1), UpdateExamServiceReq (1) |
| `api/HisServiceRoom/UpdateList` | riêng | 2 | 0 | 0 | — | 1 | RoomService (2) |
| `api/HisServiceSame/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisServiceSame (1) |
| `api/HisServiceSame/DeleteList` | riêng | 1 | 0 | 0 | — | 1 | HisServiceSame (1) |
| `api/HisServiceSame/Get` | riêng | 2 | 0 | 0 | — | 1 | HisServiceSame (2) |
| `api/HisServiceSame/GetView` | riêng | 3 | 0 | 2 | `V_HIS_SERVICE_SAME` | 3 | AssignBed (2), AssignService (2), AssignServiceEdit (1) |
| `api/HisServiceSpeciality/CreateList` | riêng | 0 | 2 | 0 | — | 1 | HisServiceSpeciality (2) |
| `api/HisServiceSpeciality/DeleteList` | riêng | 0 | 2 | 0 | — | 1 | HisServiceSpeciality (2) |
| `api/HisServiceSpeciality/Get` | riêng | 2 | 2 | 0 | — | 2 | ExportXmlQD130 (2), HisServiceSpeciality (2) |
| `api/HisServiceTesa/CreateList` | riêng | 2 | 0 | 0 | — | 1 | HisServiceTestSample (2) |
| `api/HisServiceTesa/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | HisServiceTestSample (2) |
| `api/HisServiceTesa/Get` | riêng | 5 | 0 | 0 | — | 4 | HisServiceTestSample (2), AssignPaan (1), AssignService (1), ConnectionTest (1) |
| `api/HisServiceType/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceType/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceType/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceType/Get` | chung | 9 | 3 | 124 | `HIS_SERVICE_TYPE` | 84 | MPS.Processor.Mps000111 (7), HisService (6), AssignService (5), TrackingCreate (5), ApprovalExamSpecialist (4), InfomationExecute (4), Library.PrintServiceReq (4), ApprovaleDebate (3), AssignBed (3), ExamServiceReqExecute (3), Library.ElectronicBill (3), TreatmentHistory (3), BedRoomPartial (2), ContentSubclinical (2), DebtManager (2), HisServiceFollow (2), HisServicePatyList (2), HisServiceTestSample (2), HisServiceType (2), HisTrackingList (2), LocalCacheManager (2), MPS.Processor.Mps000102 (2), MPS.Processor.Mps000106 (2), ReportAll (2), ServiceMachine (2), TransactionList (2), ApprovalExamAnesthesia (1), AssignNutrition (1), AssignNutritionEdit (1), AssignServiceTest (1), AssignServiceTestMulti (1), Bordereau (1), CallPatientCashierV3 (1), ExecuteRoom (1), HIS.Desktop (1), HIS.Desktop.LocalStorage.BackendData (1), HIS.UC.FormType (1), HIS.UC.TreeSereServ7 (1), HIS.UC.TreeSereServ7V2 (1), HisImportService (1), HisImportServiceRoom (1), HisPricePolicy (1), HisServiceExclusive (1), HisServiceHein (1), HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk (1), HisServiceReReInDiffDay (1), HisServiceRetyCat (1), HisServiceSame (1), HisServiceSpeciality (1), HisSurgQuota (1), HisSurgRemuneration (1), Import (1), Library.PrintBordereau (1), Library.PrintTestTotal (1), MchTreatmentExamService (1), MPS.Processor.Mps000037 (1), MPS.Processor.Mps000147 (1), MPS.Processor.Mps000148 (1), MPS.Processor.Mps000276 (1), MPS.Processor.Mps000317 (1), MPS.Processor.Mps000318 (1), MPS.Processor.Mps000430 (1), OtherFormAssTreatment (1), PatientPackageRegister (1), PayClinicalResult (1), PublicServices_NT (1), ReportCreate (1), ReportTypeList (1), RoomService (1), SAR.Desktop.Plugins.SarRetyFofi (1), SereservInTreatment (1), SereServTein (1), SereServTeinBacterium (1), SereServTemplate (1), ServiceIcd (1), ServiceKsk (1), ServiceMaty (1), ServiceReqResultView (1), ServSegrList (1), SurgServiceReqExecute (1), TrackingInMediRecord (1), TransactionDebt (1), TransactionDebtCollect (1), TransDepartment (1) |
| `api/HisServiceType/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServiceType/UpdateSdo` | riêng | 1 | 0 | 0 | — | 1 | HisServiceType (1) |
| `api/HisServiceUnit/ChangeLock` | riêng | 1 | 2 | 0 | — | 2 | HisServiceUnit (2), HisServiceUnitEdit (1) |
| `api/HisServiceUnit/Create` | riêng | 1 | 1 | 0 | — | 2 | HisServiceUnit (1), HisServiceUnitEdit (1) |
| `api/HisServiceUnit/CreateList` | riêng | 0 | 1 | 0 | — | 1 | HisImportMaterialType (1) |
| `api/HisServiceUnit/Delete` | riêng | 1 | 1 | 0 | — | 2 | HisServiceUnit (1), HisServiceUnitEdit (1) |
| `api/HisServiceUnit/Get` | chung | 19 | 4 | 133 | `HIS_SERVICE_UNIT` | 74 | Library.PrintBordereau (18), Library.ElectronicBill (11), MaterialTypeCreate (6), ServiceReqList (6), MaterialTypeCreateParent (5), MedicineTypeCreate (5), MedicineTypeCreateParent (5), TrackingCreate (4), AssignPrescriptionPK (3), DispenseMedicine (3), HisImportMaterialType (3), Import (3), SurgServiceReqExecute (3), TransactionBillOther (3), AggrImpMestPrintFilter (2), ExecuteRoom (2), ExpMestSaleTransactionList (2), HisMedicalContractCreate (2), HisMedicalContractImport (2), HisMedicalContractList (2), HisNoneMediService (2), HisQcNormation (2), HisService (2), HisServiceUnit (2), HisServiceUnitEdit (2), ImpMestCreate (2), LocalCacheManager (2), MatyMaty (2), MPS.Processor.Mps000062 (2), PackingMaterial (2), PublicMedicineByPhased (2), TransactionList (2), AggrExpMestPrintFilter (1), AnticipateCreate (1), AnticipateUpdate (1), AssignBed (1), AssignNoneMediService (1), AssignService (1), BidCreate (1), BidUpdate (1), ContentSubclinical (1), CreateTransReqQR (1), HIS.UC.FormType (1), HIS.UC.UCCauseOfDeath (1), HisBedServiceType (1), HisBloodType (1), HisDiimServiceType (1), HisEndoServiceType (1), HisExamServiceTypeList (1), HisFuexServiceType (1), HisImportBid (1), HisImportBloodType (1), HisImportMedicineType (1), HisImportService (1), HisMisuServiceType (1), HisOtherServiceType (1), HisRehaServiceTypeList (1), HisSerPaanSerType (1), HisServicePatyList (1), HisSuimServiceType (1), HisSurgServiceType (1), HisTestServiceType (1), InformationAllowGoHome (1), InfusionList (1), InterconnectionPrescription (1), MealRationDetail (1), MetyMaty (1), MPS.Processor.Mps000111 (1), OtherFormAssTreatment (1), PatientPackageRegister (1), PayClinicalResult (1), PharmacyCashier (1), RationSumPrint (1), SurgServiceReqExecute2 (1) |
| `api/HisServiceUnit/Update` | riêng | 2 | 1 | 0 | — | 2 | HisServiceUnitEdit (2), HisServiceUnit (1) |
| `api/HisServSegr/CreateList` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServSegr/DeleteList` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServSegr/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisServSegr/GetView` | chung | 1 | 1 | 8 | `V_HIS_SERV_SEGR` | 9 | LocalCacheManager (2), AppointmentService (1), AssignNutrition (1), AssignService (1), AssignServiceTest (1), AssignServiceTestMulti (1), HIS.UC.FormType (1), ReportAll (1), ServSegrList (1) |
| `api/HisServSegr/UpdateList` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisServSerg/GetView` | riêng | 1 | 0 | 0 | — | 1 | ServSegrList (1) |
| `api/HisSeseBillRepay/Get` | riêng | 2 | 2 | 0 | — | 4 | Library.ElectronicBill (1), TransactionCancel (1), TransactionList (1), TransactionRepay (1) |
| `api/HisSeseBillRepay/GetView` | riêng | 3 | 0 | 0 | — | 3 | Bordereau (1), TransactionBillDetail (1), TransactionCancel (1) |
| `api/HisSeseDepoRepay/Get` | riêng | 18 | 2 | 0 | — | 14 | RepayService (3), TransactionList (3), CreateTransReqQR (2), Transaction (2), AdjustmentTransaction (1), AllocateExecuteRoom (1), DepositService (1), DepositServiceKiosk (1), ExpMestSaleTransactionList (1), Library.PrintBordereau (1), ServiceReqList (1), SurgServiceReqExecute (1), TestServiceExecute (1), TransactionBill (1) |
| `api/HisSeseDepoRepay/GetView` | riêng | 1 | 0 | 0 | — | 1 | Transaction (1) |
| `api/HisSesePtttMethod/Get` | riêng | 2 | 0 | 0 | — | 1 | SurgServiceReqExecute (2) |
| `api/HisSesePtttMethod/GetView` | riêng | 5 | 0 | 0 | — | 4 | ServiceExecute (2), ServiceReqList (1), ServiceReqResultView (1), SurgServiceReqExecute (1) |
| `api/HisSeseTransReq/Get` | riêng | 2 | 0 | 0 | — | 2 | AssignService (1), Library.PrintBordereau (1) |
| `api/HisSevereIllnessInfo/CreateOrUpdate` | riêng | 4 | 0 | 0 | — | 4 | ExamServiceReqExecute (1), HisDeathInfo (1), InformationAllowGoHome (1), TreatmentFinish (1) |
| `api/HisSevereIllnessInfo/DeathCaseSync` | riêng | 1 | 0 | 0 | — | 1 | DeathInformationList (1) |
| `api/HisSevereIllnessInfo/Get` | riêng | 14 | 0 | 0 | — | 6 | TreatmentList (4), ExamServiceReqExecute (3), TreatmentFinish (3), InformationAllowGoHome (2), DeathInformationList (1), HisDeathInfo (1) |
| `api/HisSkinSurgeryDesc/Get` | riêng | 3 | 0 | 0 | — | 3 | ServiceReqList (1), ServiceReqResultView (1), SurgServiceReqExecute (1) |
| `api/HisSourceMedicine/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisSourceMedicine (2) |
| `api/HisSourceMedicine/Create` | riêng | 0 | 1 | 0 | — | 1 | HisSourceMedicine (1) |
| `api/HisSourceMedicine/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisSourceMedicine (1) |
| `api/HisSourceMedicine/Get` | riêng | 1 | 1 | 2 | `HIS_SOURCE_MEDICINE` | 3 | HisSourceMedicine (2), HisImportMedicineType (1), MedicineTypeCreate (1) |
| `api/HisSourceMedicine/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisSourceMedicine/Update` | riêng | 0 | 1 | 0 | — | 1 | HisSourceMedicine (1) |
| `api/HisSpecialistExam/Create` | chung | 0 | 3 | 0 | — | 2 | BedRoomPartial (2), InviteSpecialistExam (1) |
| `api/HisSpecialistExam/Delete` | riêng | 2 | 0 | 0 | — | 2 | ApprovaleDebateList (1), ExamSpecialist (1) |
| `api/HisSpecialistExam/Get` | riêng | 1 | 0 | 0 | — | 1 | DebateDiagnostic (1) |
| `api/HisSpecialistExam/GetView` | riêng | 11 | 2 | 0 | — | 9 | ApprovaleDebateList (3), ApprovalExamSpecialist (2), HisTrackingList (2), ApprovaleDebate (1), ApprovalExamAnesthesia (1), ExamServiceReqExecute (1), ExamSpecialist (1), ExecuteRoom (1), TrackingCreate (1) |
| `api/HisSpecialistExam/InviteConsultation` | riêng | 0 | 1 | 0 | — | 1 | InviteConsultation (1) |
| `api/HisSpecialistExam/MarkOperated` | riêng | 1 | 0 | 0 | — | 1 | ExamSpecialist (1) |
| `api/HisSpecialistExam/UnApproval` | riêng | 2 | 0 | 0 | — | 2 | ApprovaleDebateList (1), ExamSpecialist (1) |
| `api/HisSpecialistExam/Update` | riêng | 5 | 2 | 0 | — | 7 | ApprovaleDebate (1), ApprovaleDebateList (1), ApprovalExamAnesthesia (1), ApprovalExamSpecialist (1), ExamSpecialist (1), InviteConsultation (1), InviteSpecialistExam (1) |
| `api/HisSpeciality/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisSpeciality/Create` | riêng | 0 | 1 | 0 | — | 1 | HisSpeciality (1) |
| `api/HisSpeciality/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisSpeciality (1) |
| `api/HisSpeciality/Get` | riêng | 4 | 3 | 9 | `HIS_SPECIALITY` | 9 | EmpUser (7), HisSpeciality (2), ExportXmlQD130 (1), HisBedRoomList (1), HisExecuteRoom (1), HisImportEmpUser (1), HisImportExecuteRoom (1), HisServiceSpeciality (1), KskContract (1) |
| `api/HisSpeciality/Lock` | riêng | 0 | 1 | 0 | — | 1 | HisSpeciality (1) |
| `api/HisSpeciality/Unlock` | riêng | 0 | 1 | 0 | — | 1 | HisSpeciality (1) |
| `api/HisSpeciality/Update` | riêng | 0 | 1 | 0 | — | 1 | HisSpeciality (1) |
| `api/HisSpeedUnit/Get` | riêng | 1 | 0 | 0 | — | 1 | InfusionList (1) |
| `api/HisStation/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisStation (2) |
| `api/HisStation/Create` | riêng | 0 | 1 | 0 | — | 1 | HisStation (1) |
| `api/HisStation/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisStation (1) |
| `api/HisStation/Get` | riêng | 0 | 1 | 0 | — | 1 | HisStation (1) |
| `api/HisStation/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisStation (1) |
| `api/HisStation/Update` | riêng | 0 | 1 | 0 | — | 1 | HisStation (1) |
| `api/HisStentConclude/Get` | riêng | 2 | 0 | 0 | — | 1 | SurgServiceReqExecute (2) |
| `api/HisStockDataError/GetView` | riêng | 0 | 1 | 0 | — | 1 | MonitorMediStockDataError (1) |
| `api/HisStockDataError/IsProcessed` | riêng | 0 | 1 | 0 | — | 1 | MonitorMediStockDataError (1) |
| `api/HisStockDataError/IsUnprocessed` | riêng | 0 | 1 | 0 | — | 1 | MonitorMediStockDataError (1) |
| `api/HisStockDataError/Scan` | riêng | 1 | 0 | 0 | — | 1 | MonitorMediStockDataError (1) |
| `api/HisStorageCondition/Changelock` | riêng | 2 | 0 | 0 | — | 1 | HisStorageCondition (2) |
| `api/HisStorageCondition/Create` | riêng | 1 | 0 | 0 | — | 1 | HisStorageCondition (1) |
| `api/HisStorageCondition/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisStorageCondition (1) |
| `api/HisStorageCondition/Get` | riêng | 3 | 0 | 3 | `HIS_STORAGE_CONDITION` | 3 | HisStorageCondition (2), ImpMestCreate (2), MedicineTypeCreate (2) |
| `api/HisStorageCondition/Update` | riêng | 1 | 0 | 0 | — | 1 | HisStorageCondition (1) |
| `api/HisStoreService/ReportCategoryGet` | riêng | 1 | 0 | 0 | — | 1 | OpensourceHisStore (1) |
| `api/HisStoreService/ReportComment` | riêng | 2 | 0 | 0 | — | 1 | OpensourceHisStoreReportDetail (2) |
| `api/HisStoreService/ReportCommentGetPaging` | riêng | 3 | 0 | 0 | — | 1 | OpensourceHisStoreReportDetail (3) |
| `api/HisStoreService/ReportCommentLike` | riêng | 1 | 0 | 0 | — | 1 | OpensourceHisStoreReportDetail (1) |
| `api/HisStoreService/ReportDownload` | riêng | 1 | 0 | 0 | — | 1 | OpensourceHisStoreReportDetail (1) |
| `api/HisStoreService/ReportGet` | riêng | 1 | 0 | 0 | — | 1 | OpensourceHisStore (1) |
| `api/HisStoreService/ReportGetDetail` | riêng | 1 | 0 | 0 | — | 1 | OpensourceHisStoreReportDetail (1) |
| `api/HisStoreService/ReportReview` | riêng | 1 | 0 | 0 | — | 1 | OpensourceHisStoreReportDetail (1) |
| `api/HisSubclinicalRsAdd/ChangeLock` | riêng | 0 | 4 | 0 | — | 2 | HisSubclinicalRsAdd (2), HisSupclinicalRsAdo (2) |
| `api/HisSubclinicalRsAdd/Create` | riêng | 0 | 2 | 0 | — | 2 | HisSubclinicalRsAdd (1), HisSupclinicalRsAdo (1) |
| `api/HisSubclinicalRsAdd/Delete` | riêng | 0 | 2 | 0 | — | 2 | HisSubclinicalRsAdd (1), HisSupclinicalRsAdo (1) |
| `api/HisSubclinicalRsAdd/Get` | riêng | 0 | 2 | 0 | — | 2 | HisSubclinicalRsAdd (1), HisSupclinicalRsAdo (1) |
| `api/HisSubclinicalRsAdd/GetView` | riêng | 0 | 2 | 0 | — | 2 | HisSubclinicalRsAdd (1), HisSupclinicalRsAdo (1) |
| `api/HisSubclinicalRsAdd/Update` | riêng | 0 | 2 | 0 | — | 2 | HisSubclinicalRsAdd (1), HisSupclinicalRsAdo (1) |
| `api/HisSuimIndex/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisSuimIndex (2) |
| `api/HisSuimIndex/Create` | riêng | 0 | 1 | 0 | — | 1 | HisSuimIndex (1) |
| `api/HisSuimIndex/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisSuimIndex (1) |
| `api/HisSuimIndex/Get` | riêng | 1 | 2 | 1 | `HIS_SUIM_INDEX` | 2 | HisService (2), HisSuimIndex (2) |
| `api/HisSuimIndex/GetView` | riêng | 2 | 1 | 0 | — | 3 | HisService (1), HisSuimIndex (1), ServiceExecute (1) |
| `api/HisSuimIndex/Update` | riêng | 0 | 1 | 0 | — | 1 | HisSuimIndex (1) |
| `api/HisSuimIndexUnit/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisSuimIndexUnit (2) |
| `api/HisSuimIndexUnit/Create` | riêng | 0 | 1 | 0 | — | 1 | HisSuimIndexUnit (1) |
| `api/HisSuimIndexUnit/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisSuimIndexUnit (1) |
| `api/HisSuimIndexUnit/Get` | riêng | 2 | 3 | 0 | — | 3 | HisSuimIndexUnit (3), HisService (1), HisSuimIndex (1) |
| `api/HisSuimIndexUnit/Update` | riêng | 0 | 1 | 0 | — | 1 | HisSuimIndexUnit (1) |
| `api/HisSuimServiceReq/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisSuimServiceType/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisSuimServiceType (2) |
| `api/HisSuimServiceType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisSuimServiceType (1) |
| `api/HisSuimServiceType/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisSuimServiceType (1) |
| `api/HisSuimServiceType/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisSuimServiceType/GetView` | chung | 1 | 2 | 0 | — | 1 | HisSuimServiceType (3) |
| `api/HisSuimServiceType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisSuimServiceType (1) |
| `api/HisSuimSetySuin/Get` | riêng | 2 | 0 | 0 | — | 2 | HisService (1), ServiceExecute (1) |
| `api/HisSupplier/ChangeLock` | riêng | 0 | 3 | 0 | — | 1 | HisSupplier (3) |
| `api/HisSupplier/Create` | riêng | 0 | 1 | 0 | — | 1 | HisSupplier (1) |
| `api/HisSupplier/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportSupplier (1) |
| `api/HisSupplier/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisSupplier (1) |
| `api/HisSupplier/Get` | chung | 9 | 4 | 92 | `HIS_SUPPLIER` | 38 | AnticipateCreate (24), AnticipateUpdate (8), HisSuggestedPayment (6), ImportBlood (6), HisMedicalContractCreate (5), BidCreate (4), BidUpdate (4), HisImportBid (3), ImpMestCreate (3), ManuExpMestCreate (3), MaterialTypeCreate (3), ContactDrugstore (2), HisImportMestMedicine (2), HisMedicalContractImport (2), HisMedicalContractList (2), HisSuggestedPaymentList (2), HisSupplier (2), LocalCacheManager (2), ManuImpMestUpdate (2), MedicineTypeCreate (2), AnticipateCreateV2 (1), BidRegulation (1), BloodList (1), ExpMestViewDetail (1), ExportMediMatePriceList (1), HIS.UC.FormType (1), HisExportMestMedicine (1), HisImportMaterialType (1), HisImportMedicineType (1), HisImportSupplier (1), HisRoleUser (1), HisServicePatyList (1), ImpMestLookup (1), ImpMestViewDetail (1), ManuImpMestEdit (1), MPS.Processor.Mps000200 (1), MPS.Processor.Mps000201 (1), ReportAll (1) |
| `api/HisSupplier/Update` | riêng | 0 | 1 | 0 | — | 1 | HisSupplier (1) |
| `api/HisSupportRequest/Create` | riêng | 1 | 1 | 0 | — | 1 | HIS.Desktop.Utility (1) |
| `api/HisSupportRequest/Delete` | riêng | 0 | 1 | 0 | — | 1 | SupportRequestManagement (1) |
| `api/HisSupportRequest/Finish` | riêng | 0 | 1 | 0 | — | 1 | SupportRequestManagement (1) |
| `api/HisSupportRequest/Forward` | riêng | 0 | 1 | 0 | — | 1 | SupportRequestManagement (1) |
| `api/HisSupportRequest/GetView` | riêng | 0 | 1 | 0 | — | 1 | SupportRequestManagement (1) |
| `api/HisSupportRequest/Receive` | riêng | 0 | 1 | 0 | — | 1 | SupportRequestManagement (1) |
| `api/HisSupportRequest/Transfer` | riêng | 0 | 1 | 0 | — | 1 | SupportRequestManagement (1) |
| `api/HisSupportRequest/Update` | riêng | 0 | 1 | 0 | — | 1 | SupportRequestManagement (1) |
| `api/HisSupportRequestCmt/Create` | riêng | 0 | 1 | 0 | — | 1 | SupportRequestManagement (1) |
| `api/HisSupportRequestCmt/Delete` | riêng | 0 | 1 | 0 | — | 1 | SupportRequestManagement (1) |
| `api/HisSupportRequestCmt/GetView` | riêng | 0 | 1 | 0 | — | 1 | SupportRequestManagement (1) |
| `api/HisSupportRequestCmt/Update` | riêng | 0 | 1 | 0 | — | 1 | SupportRequestManagement (1) |
| `api/HisSupportRequestFile/Get` | riêng | 0 | 2 | 0 | — | 1 | SupportRequestManagement (2) |
| `api/HisSurgQuota/ChangeLock` | riêng | 1 | 0 | 0 | — | 1 | HisSurgQuota (1) |
| `api/HisSurgQuota/Create` | riêng | 1 | 0 | 0 | — | 1 | HisSurgQuota (1) |
| `api/HisSurgQuota/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisSurgQuota (1) |
| `api/HisSurgQuota/GetView` | riêng | 1 | 0 | 0 | — | 1 | HisSurgQuota (1) |
| `api/HisSurgQuota/Update` | riêng | 1 | 0 | 0 | — | 1 | HisSurgQuota (1) |
| `api/HisSurgQuotaDetail/Create` | riêng | 1 | 0 | 0 | — | 1 | HisSurgQuota (1) |
| `api/HisSurgQuotaDetail/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisSurgQuota (1) |
| `api/HisSurgQuotaDetail/Get` | riêng | 1 | 0 | 0 | — | 1 | HisSurgQuota (1) |
| `api/HisSurgQuotaDetail/Update` | riêng | 1 | 0 | 0 | — | 1 | HisSurgQuota (1) |
| `api/HisSurgRemuDetail/Create` | riêng | 0 | 1 | 0 | — | 1 | HisSurgRemuneration (1) |
| `api/HisSurgRemuDetail/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisSurgRemuneration (1) |
| `api/HisSurgRemuDetail/Get` | suy từ cache | 0 | 0 | 1 | `HIS_SURG_REMU_DETAIL` | 1 | HisSurgRemuneration (1) |
| `api/HisSurgRemuDetail/GetView` | riêng | 0 | 0 | 1 | `V_HIS_SURG_REMU_DETAIL` | 1 | HisSurgRemuneration (1) |
| `api/HisSurgRemuDetail/Update` | riêng | 0 | 1 | 0 | — | 1 | HisSurgRemuneration (1) |
| `api/HisSurgRemuneration/Create` | riêng | 0 | 1 | 0 | — | 1 | HisSurgRemuneration (1) |
| `api/HisSurgRemuneration/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisSurgRemuneration (1) |
| `api/HisSurgRemuneration/Get` | suy từ cache | 0 | 0 | 1 | `HIS_SURG_REMUNERATION` | 1 | HisSurgRemuneration (1) |
| `api/HisSurgRemuneration/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisSurgRemuneration (1) |
| `api/HisSurgRemuneration/Update` | riêng | 0 | 1 | 0 | — | 1 | HisSurgRemuneration (1) |
| `api/HisSurgServiceReq/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisSurgServiceType/ChangeLock` | riêng | 3 | 0 | 0 | — | 1 | HisSurgServiceType (3) |
| `api/HisSurgServiceType/Create` | riêng | 1 | 0 | 0 | — | 1 | HisSurgServiceType (1) |
| `api/HisSurgServiceType/Delete` | riêng | 2 | 0 | 0 | — | 1 | HisSurgServiceType (2) |
| `api/HisSurgServiceType/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisSurgServiceType/GetView` | chung | 1 | 1 | 1 | `V_HIS_SURG_SERVICE_TYPE` | 1 | HisSurgServiceType (3) |
| `api/HisSurgServiceType/Update` | riêng | 1 | 0 | 0 | — | 1 | HisSurgServiceType (1) |
| `api/HisTestIndex/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisTestIndex (2) |
| `api/HisTestIndex/Create` | riêng | 0 | 1 | 0 | — | 1 | HisTestIndex (1) |
| `api/HisTestIndex/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportTestIndex (1) |
| `api/HisTestIndex/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisTestIndex (1) |
| `api/HisTestIndex/Get` | riêng | 5 | 2 | 11 | `HIS_TEST_INDEX` | 15 | ConnectionTest (2), HisTestIndex (2), PatientUpdate (2), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), EnterKskInfomantion (1), ExamServiceReqExecute (1), HIS.Desktop (1), HisImportTestIndex (1), HisImportTestIndexRange (1), HisTestIndexRange (1), Library.PrintTestTotal (1), MedicineTypeCreate (1), SereServTein (1), TestServiceReqExcute (1) |
| `api/HisTestIndex/GetView` | chung | 6 | 1 | 20 | `V_HIS_TEST_INDEX` | 18 | ConnectionTest (6), LIS.Desktop.Plugins.LisSampleList (2), LIS.Desktop.Plugins.TestHistory (2), LocalCacheManager (2), SampleCollectionRoom (2), BrowseExportTicket (1), ContentSubclinical (1), HisTestIndex (1), KskContractTestResultPrint (1), KskInfomantionOfficials (1), KskSyncList (1), ListTestIndexMap (1), LisWellPlate (1), SereServTein (1), ServiceReqList (1), TestServiceExecute (1), TestServiceReqExcute (1), TreatmentList (1) |
| `api/HisTestIndex/Update` | riêng | 0 | 1 | 0 | — | 1 | HisTestIndex (1) |
| `api/HisTestIndexGroup/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisTestIndexGroup (2) |
| `api/HisTestIndexGroup/Create` | riêng | 0 | 1 | 0 | — | 1 | HisTestIndexGroup (1) |
| `api/HisTestIndexGroup/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisTestIndexGroup (1) |
| `api/HisTestIndexGroup/Get` | riêng | 2 | 2 | 0 | — | 3 | HisTestIndexGroup (2), ContentSubclinical (1), HisTestIndex (1) |
| `api/HisTestIndexGroup/Update` | riêng | 0 | 1 | 0 | — | 1 | HisTestIndexGroup (1) |
| `api/HisTestIndexRange/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisTestIndexRange (2) |
| `api/HisTestIndexRange/Create` | riêng | 0 | 1 | 0 | — | 1 | HisTestIndexRange (1) |
| `api/HisTestIndexRange/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportTestIndexRange (1) |
| `api/HisTestIndexRange/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisTestIndexRange (1) |
| `api/HisTestIndexRange/Get` | riêng | 0 | 2 | 0 | — | 1 | HisTestIndexRange (2) |
| `api/HisTestIndexRange/GetView` | chung | 0 | 2 | 57 | `V_HIS_TEST_INDEX_RANGE` | 17 | ConnectionTest (27), Library.PrintTestTotal (3), LIS.Desktop.Plugins.TestHistory (3), SampleCollectionRoom (3), SereServTein (3), TestServiceReqExcute (3), ContentSubclinical (2), KskContractTestResultPrint (2), LIS.Desktop.Plugins.LisSampleList (2), LocalCacheManager (2), ServiceReqList (2), TestServiceExecute (2), BrowseExportTicket (1), HIS.UC.FormType (1), HisTestIndexRange (1), OtherFormAssTreatment (1), ReportAll (1) |
| `api/HisTestIndexRange/Update` | riêng | 0 | 1 | 0 | — | 1 | HisTestIndexRange (1) |
| `api/HisTestIndexUnit/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisTestIndexUnit (2) |
| `api/HisTestIndexUnit/Create` | riêng | 0 | 1 | 0 | — | 1 | HisTestIndexUnit (1) |
| `api/HisTestIndexUnit/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisTestIndexUnit (1) |
| `api/HisTestIndexUnit/Get` | riêng | 2 | 3 | 0 | — | 3 | HisTestIndexUnit (3), HisImportTestIndex (1), HisTestIndex (1) |
| `api/HisTestIndexUnit/Update` | riêng | 0 | 1 | 0 | — | 1 | HisTestIndexUnit (1) |
| `api/HisTestSampleType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisTestSampleType (2) |
| `api/HisTestSampleType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisTestSampleType (1) |
| `api/HisTestSampleType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisTestSampleType (1) |
| `api/HisTestSampleType/Get` | riêng | 5 | 3 | 31 | `HIS_TEST_SAMPLE_TYPE` | 13 | AssignService (8), ConnectionTest (6), AssignBed (4), AssignPaan (4), ServiceReqSampleInfo (4), HisTestSampleType (3), AssignNoneMediService (2), SereServTein (2), ServiceReqList (2), HisService (1), HisServiceTestSample (1), MPS.Processor.Mps000026 (1), ServiceReqUpdateSampleType (1) |
| `api/HisTestSampleType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisTestSampleType (1) |
| `api/HisTestServiceReq/ConfirmNoExcute` | riêng | 2 | 0 | 0 | — | 1 | ConnectionTest (2) |
| `api/HisTestServiceReq/CreateForBloodExport` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisTestServiceReq/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisTestServiceReq/GetView` | chung | 1 | 0 | 0 | — | 1 | SampleRoomPartialKXN (1) |
| `api/HisTestServiceReq/RequestOrder` | riêng | 2 | 0 | 0 | — | 1 | ServiceReqList (2) |
| `api/HisTestServiceReq/ResendOrderToRoche` | chung | 0 | 7 | 0 | — | 6 | TreatmentHistory (2), ApprovalExamAnesthesia (1), ApprovalExamSpecialist (1), BedRoomPartial (1), ExecuteRoom (1), PayClinicalResult (1) |
| `api/HisTestServiceReq/UpdateResult` | chung | 1 | 0 | 0 | — | 1 | TestServiceReqExcute (1) |
| `api/HisTestServiceType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisTestServiceType (2) |
| `api/HisTestServiceType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisTestServiceType (1) |
| `api/HisTestServiceType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisTestServiceType (1) |
| `api/HisTestServiceType/Get` | chung | 0 | 4 | 0 | — | 1 | HisTestServiceType (4) |
| `api/HisTestServiceType/GetView` | chung | 0 | 1 | 0 | — | 1 | HisTestServiceType (1) |
| `api/HisTestServiceType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisTestServiceType (1) |
| `api/HisTestType/Get` | riêng | 1 | 0 | 0 | — | 1 | HisService (1) |
| `api/HisTextLib/Create` | riêng | 1 | 1 | 0 | — | 2 | SurgServiceReqExecute (1), TextLibrary (1) |
| `api/HisTextLib/Delete` | riêng | 0 | 1 | 0 | — | 1 | TextLibrary (1) |
| `api/HisTextLib/Get` | chung | 4 | 2 | 4 | `HIS_TEXT_LIB` | 6 | HIS.Desktop.Utility (3), ServiceExecute (2), SurgServiceReqExecute (2), HIS.Desktop (1), HIS.UC.FormType (1), TextLibrary (1) |
| `api/HisTextLib/Update` | riêng | 0 | 1 | 0 | — | 1 | TextLibrary (1) |
| `api/HistoryMaterial/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HistoryMaterial/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HistoryMaterial/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HistoryMaterial/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HistoryMaterial/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HistoryMaterial/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HistoryMedicine/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HistoryMedicine/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HistoryMedicine/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HistoryMedicine/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HistoryMedicine/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HistoryMedicine/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisTracking/Create` | chung | 1 | 2 | 0 | — | 2 | TrackingCreate (2), ExamServiceReqExecute (1) |
| `api/HisTracking/Delete` | chung | 0 | 2 | 0 | — | 1 | HisTrackingList (2) |
| `api/HisTracking/Get` | chung | 29 | 13 | 0 | — | 30 | ApprovalExamSpecialist (3), ApprovaleDebate (2), ApprovalExamAnesthesia (2), AssignPrescriptionYHCT (2), BedRoomPartial (2), CareCreate (2), DebateDiagnostic (2), ExamServiceReqExecute (2), ExportXmlQD4210 (2), TrackingCreate (2), TreatmentFinish (2), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignService (1), ExportXmlQD130 (1), ExpXml4210ObOtherBHYT (1), HisServiceReqByTracking (1), InsuranceExpertise (1), InviteSpecialistExam (1), Library.PrintTreatmentFinish (1), Library.XmlPrecheck (1), MobaBloodCreate (1), MobaCabinetCreate (1), MobaExamPresCreate (1), MobaPrescriptionCreate (1), OtherFormAssTreatment (1), PublicMedicineByDate (1), TrackingInMediRecord (1), TreatmentList (1) |
| `api/HisTracking/GetData` | riêng | 2 | 0 | 0 | — | 1 | HisTrackingList (2) |
| `api/HisTracking/GetView` | chung | 4 | 6 | 0 | — | 8 | ExamServiceReqExecute (2), HisTrackingList (2), ApprovalExamSpecialist (1), AssignNutrition (1), AssignPaan (1), DrugUsageAnalysis (1), HisAssignBlood (1), TrackingCreate (1) |
| `api/HisTracking/Update` | chung | 1 | 3 | 0 | — | 3 | TrackingCreate (2), ExamServiceReqExecute (1), HisServiceReqByTracking (1) |
| `api/HisTracking/UpdateTrackingInfo` | riêng | 1 | 0 | 0 | — | 1 | HisTrackingList (1) |
| `api/HisTrackingSum/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTrackingSum/Delete` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTrackingSum/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTrackingSum/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTrackingTemp/ChangeLock` | riêng | 1 | 0 | 0 | — | 1 | HisTrackingTemp (1) |
| `api/HisTrackingTemp/Create` | riêng | 0 | 1 | 0 | — | 1 | HisTrackingTemp (1) |
| `api/HisTrackingTemp/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisTrackingTemp (1) |
| `api/HisTrackingTemp/Get` | riêng | 1 | 2 | 0 | — | 2 | HisTrackingTemp (2), TrackingCreate (1) |
| `api/HisTrackingTemp/Update` | riêng | 0 | 1 | 0 | — | 1 | HisTrackingTemp (1) |
| `api/HisTranPati/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTranPati/Delete` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTranPati/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTranPati/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTranPati/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTranPatiForm/Get` | chung | 2 | 3 | 52 | `HIS_TRAN_PATI_FORM` | 24 | HIS.UC.TreatmentFinish (10), Library.PrintTreatmentFinish (7), RegisterExamKiosk (5), HIS.UC.TranPati (4), HisTranPatiOutInfo (4), HisTranPatiToInfo (4), HIS.UC.UCTransPati (2), LocalCacheManager (2), Register (2), RegisterV2 (2), TreatmentList (2), CallPatientTypeAlter (1), HIS.Desktop (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.FormType (1), HIS.UC.PlusInfo (1), His.UC.UCHein (1), HisTranPatiTemp (1), Library.OtherForm (1), OtherForms (1), ReportAll (1), ServiceReqList (1), SurgServiceReqExecute (1), TreatmentFinish (1) |
| `api/HisTranpatiForm/Get` | riêng | 1 | 0 | 0 | — | 1 | His.UC.UCHein (1) |
| `api/HisTranPatiReason/Get` | chung | 2 | 3 | 53 | `HIS_TRAN_PATI_REASON` | 29 | Library.PrintTreatmentFinish (7), HIS.UC.TreatmentFinish (6), HisTranPatiOutInfo (5), HisTranPatiToInfo (5), RegisterExamKiosk (5), ChangeExamRoomProcess (2), HIS.UC.UCTransPati (2), LocalCacheManager (2), Register (2), RegisterV2 (2), TreatmentList (2), CallPatientTypeAlter (1), ExaminationReqEdit (1), HIS.Desktop (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.FormType (1), HIS.UC.PlusInfo (1), His.UC.UCHein (1), HisTranPatiTemp (1), Library.OtherForm (1), Library.PrintPatientUpdate (1), Library.PrintServiceReq (1), OtherForms (1), PatientUpdate (1), RegisterV3 (1), RegisterVaccination (1), ReportAll (1), ServiceReqList (1), TreatmentFinish (1) |
| `api/HisTranpatiReason/Get` | riêng | 1 | 0 | 0 | — | 1 | His.UC.UCHein (1) |
| `api/HisTranPatiTech/ChangeLock` | riêng | 1 | 0 | 0 | — | 1 | TranPatiTech (1) |
| `api/HisTranPatiTech/Create` | riêng | 0 | 1 | 0 | — | 1 | TranPatiTech (1) |
| `api/HisTranPatiTech/Delete` | riêng | 0 | 1 | 0 | — | 1 | TranPatiTech (1) |
| `api/HisTranPatiTech/Get` | chung | 4 | 2 | 7 | `HIS_TRAN_PATI_TECH` | 7 | HIS.UC.TreatmentFinish (5), Library.PrintTreatmentFinish (2), TranPatiTech (2), HIS.UC.ExamTreatmentFinish (1), HisTranPatiTemp (1), TreatmentFinish (1), TreatmentList (1) |
| `api/HisTranPatiTech/Update` | riêng | 0 | 2 | 0 | — | 1 | TranPatiTech (2) |
| `api/HisTranPatiTemp/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisTranPatiTemp (2) |
| `api/HisTranPatiTemp/Create` | riêng | 1 | 0 | 0 | — | 1 | HisTranPatiTemp (1) |
| `api/HisTranPatiTemp/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisTranPatiTemp (1) |
| `api/HisTranPatiTemp/Get` | riêng | 4 | 0 | 0 | — | 4 | HIS.UC.ExamTreatmentFinish (1), HIS.UC.TreatmentFinish (1), HisTranPatiTemp (1), TreatmentFinish (1) |
| `api/HisTranPatiTemp/Update` | riêng | 1 | 0 | 0 | — | 1 | HisTranPatiTemp (1) |
| `api/HisTranPatiType/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTransaction/AdjustmentBill` | riêng | 1 | 0 | 0 | — | 1 | AdjustmentTransaction (1) |
| `api/HisTransaction/BillByDeposit` | riêng | 2 | 0 | 0 | — | 2 | EInvoiceCreate (1), ExamServiceReqExecute (1) |
| `api/HisTransaction/BillLock` | riêng | 1 | 0 | 0 | — | 1 | TransactionList (1) |
| `api/HisTransaction/BillUnlock` | riêng | 1 | 0 | 0 | — | 1 | TransactionList (1) |
| `api/HisTransaction/Cancel` | riêng | 5 | 0 | 0 | — | 2 | TransactionCancel (4), CreateTransReqQR (1) |
| `api/HisTransaction/CancelInvoice` | riêng | 2 | 0 | 0 | — | 2 | TransactionCancel (1), TransactionList (1) |
| `api/HisTransaction/CancelNationalCode` | riêng | 1 | 0 | 0 | — | 1 | ContactDrugstore (1) |
| `api/HisTransaction/ChangeLock` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTransaction/ChangePayForm` | riêng | 2 | 0 | 0 | — | 2 | CreateTransReqQR (1), TransactionList (1) |
| `api/HisTransaction/CheckBankRepayStatus` | riêng | 1 | 0 | 0 | — | 1 | TransactionList (1) |
| `api/HisTransaction/CheckBill` | riêng | 2 | 2 | 0 | — | 2 | TransactionBill (3), TransactionBillKiosk (1) |
| `api/HisTransaction/CheckBillTwoBook` | riêng | 3 | 0 | 0 | — | 1 | TransactionBillTwoInOne (3) |
| `api/HisTransaction/CheckCancel` | riêng | 1 | 0 | 0 | — | 1 | TransactionCancel (1) |
| `api/HisTransaction/CheckDeposit` | riêng | 2 | 3 | 0 | — | 4 | TransactionDeposit (2), DepositService (1), DepositServiceKiosk (1), HisServiceChangeReqList (1) |
| `api/HisTransaction/CheckRepay` | riêng | 1 | 1 | 0 | — | 2 | RepayService (1), TransactionRepay (1) |
| `api/HisTransaction/CreateBill` | riêng | 0 | 2 | 0 | — | 2 | TransactionBill (1), TransactionBillKiosk (1) |
| `api/HisTransaction/CreateBillTwoBook` | riêng | 1 | 0 | 0 | — | 1 | TransactionBillTwoInOne (1) |
| `api/HisTransaction/CreateBillVaccin` | riêng | 1 | 0 | 0 | — | 1 | MedicineVaccinBill (1) |
| `api/HisTransaction/CreateBillWithBillGood` | riêng | 1 | 0 | 0 | — | 1 | MedicineSaleBill (1) |
| `api/HisTransaction/CreateDebt` | riêng | 0 | 1 | 0 | — | 1 | TransactionDebt (1) |
| `api/HisTransaction/CreateDeposit` | chung | 0 | 5 | 0 | — | 4 | TransactionDeposit (2), DepositRequest (1), DepositService (1), DepositServiceKiosk (1) |
| `api/HisTransaction/CreateDrugStoreDebt` | riêng | 1 | 0 | 0 | — | 1 | DrugStoreDebt (1) |
| `api/HisTransaction/CreateOtherBill` | riêng | 1 | 0 | 0 | — | 1 | TransactionBillOther (1) |
| `api/HisTransaction/CreateRepay` | chung | 0 | 3 | 0 | — | 3 | Repay (1), RepayService (1), TransactionRepay (1) |
| `api/HisTransaction/DebtCollect` | riêng | 0 | 1 | 0 | — | 1 | TransactionDebtCollect (1) |
| `api/HisTransaction/Delete` | riêng | 0 | 1 | 0 | — | 1 | TransactionList (1) |
| `api/HisTransaction/DeleteCancellationRequest` | riêng | 1 | 0 | 0 | — | 1 | AggrHospitalFees (1) |
| `api/HisTransaction/DepositLock` | riêng | 3 | 0 | 0 | — | 3 | TransactionBill (1), TransactionBillTwoInOne (1), TransactionList (1) |
| `api/HisTransaction/DepositUnlock` | riêng | 3 | 0 | 0 | — | 3 | TransactionBill (1), TransactionBillTwoInOne (1), TransactionList (1) |
| `api/HisTransaction/EpaymentBill` | riêng | 1 | 0 | 0 | — | 1 | ExamServiceReqExecute (1) |
| `api/HisTransaction/EpaymentDeposit` | riêng | 4 | 0 | 0 | — | 4 | AssignPrescriptionPK (1), ExecuteRoom (1), RegisterExamKiosk (1), SurgServiceReqExecute2 (1) |
| `api/HisTransaction/Get` | riêng | 48 | 1 | 0 | — | 24 | Library.PrintBordereau (13), ExpMestSaleTransactionList (3), TransactionBill (3), TransactionBillTwoInOne (3), TransactionDebtCollect (3), TransactionList (3), AdjustmentTransaction (2), ImpMestCreate (2), TransactionDeposit (2), ContactDrugstore (1), CreateTransReqQR (1), DebtManager (1), DepositServiceKiosk (1), ExpMestSaleCreate (1), FundAllocation (1), HisExportMestMedicine (1), InterconnectionPrescription (1), Library.ElectronicBill (1), PharmacyCashier (1), RefundByTransfer (1), Transaction (1), TransactionBillKiosk (1), TransactionCancel (1), TransactionDebt (1) |
| `api/HisTransaction/GetGeneralInfo` | riêng | 1 | 0 | 0 | — | 1 | SessionInfo (1) |
| `api/HisTransaction/GetReplaceTransaction` | riêng | 1 | 0 | 0 | — | 1 | MedicineSaleBill (1) |
| `api/HisTransaction/GetTotalPriceSdo` | riêng | 2 | 0 | 0 | — | 2 | TransactionBillListPrint (1), TransactionList (1) |
| `api/HisTransaction/GetVIew` | riêng | 3 | 0 | 0 | — | 3 | ExpMestDetailBCS (1), ExpMestSaleCreateV2 (1), ExpMestViewDetail (1) |
| `api/HisTransaction/GetView` | chung | 79 | 6 | 0 | — | 31 | TransactionList (15), ExpMestSaleTransactionList (8), TransactionBill (6), CreateTransReqQR (5), Transaction (5), TransactionCancel (4), AdjustmentTransaction (3), CashCollect (3), HisImportMestMedicine (3), TransactionBillTwoInOne (3), TransactionRepay (3), ElectronicBillTotal (2), ExpMestSaleCreate (2), ExpMestViewDetail (2), HisServiceChangeReqList (2), PharmacyCashier (2), RepayService (2), TransactionBillDetail (2), AccountBook (1), AggrHospitalFees (1), DebtManager (1), EInvoiceCreate (1), ImpMestLookup (1), ImpMestViewDetail (1), Library.PrintBordereau (1), Library.PrintServiceReq (1), MedicineSaleBill (1), MobaSaleCreate (1), RefundByTransfer (1), ServiceReqList (1), TransactionBillListPrint (1) |
| `api/HisTransaction/GetView1` | riêng | 1 | 0 | 0 | — | 1 | DebtManager (1) |
| `api/HisTransaction/GetView5` | riêng | 2 | 0 | 0 | — | 2 | ExpMestSaleTransactionList (1), TransactionList (1) |
| `api/HisTransaction/RejectCancellationRequest` | riêng | 1 | 0 | 0 | — | 1 | TransactionCancel (1) |
| `api/HisTransaction/RepayLock` | riêng | 1 | 0 | 0 | — | 1 | TransactionList (1) |
| `api/HisTransaction/RepayUnlock` | riêng | 1 | 0 | 0 | — | 1 | TransactionList (1) |
| `api/HisTransaction/RequestCancel` | riêng | 1 | 0 | 0 | — | 1 | AggrHospitalFees (1) |
| `api/HisTransaction/SendInvoiceZalo` | riêng | 1 | 0 | 0 | — | 1 | Library.ElectronicBill (1) |
| `api/HisTransaction/Uncancel` | riêng | 2 | 0 | 0 | — | 2 | ExpMestSaleTransactionList (1), TransactionList (1) |
| `api/HisTransaction/UnrejectCancellationRequest` | riêng | 1 | 0 | 0 | — | 1 | TransactionList (1) |
| `api/HisTransaction/UpdateBordereauAttachInfo` | riêng | 0 | 2 | 0 | — | 2 | TransactionBill (1), TransactionList (1) |
| `api/HisTransaction/UpdateEInvoiceUrl` | riêng | 2 | 0 | 0 | — | 1 | Library.ElectronicBill (2) |
| `api/HisTransaction/UpdateFile` | riêng | 1 | 1 | 0 | — | 2 | AdjustmentTransaction (1), TransactionBill (1) |
| `api/HisTransaction/UpdateInfo` | riêng | 2 | 0 | 0 | — | 2 | TransactionInfoEdit (1), TransactionList (1) |
| `api/HisTransaction/UpdateInvoiceInfo` | riêng | 14 | 1 | 0 | — | 12 | CreateTransReqQR (2), MedicineSaleBill (2), TransactionBill (2), AdjustmentTransaction (1), EInvoiceCreate (1), ExamServiceReqExecute (1), MedicineVaccinBill (1), Transaction (1), TransactionBillOther (1), TransactionBillTwoInOne (1), TransactionEInvoice (1), TransactionList (1) |
| `api/HisTransaction/UpdateInvoiceListInfo` | riêng | 1 | 0 | 0 | — | 1 | ElectronicBillTotal (1) |
| `api/HisTransaction/UpdateNationalCode` | riêng | 1 | 0 | 0 | — | 1 | ContactDrugstore (1) |
| `api/HisTransaction/UpdateNumOrder` | riêng | 2 | 0 | 0 | — | 2 | TransactionList (1), TransactionNumOrderUpdate (1) |
| `api/HisTransaction/UpdatePayformDetails` | riêng | 2 | 0 | 0 | — | 2 | TransactionBillDetail (1), TransactionDepositDetail (1) |
| `api/HisTransactionDiscount/Delete` | riêng | 0 | 1 | 0 | — | 1 | TransactionBill (1) |
| `api/HisTransactionDiscount/Get` | riêng | 4 | 2 | 0 | — | 5 | TransactionBill (2), CreateTransReqQR (1), ExpMestSaleTransactionList (1), TransactionDeposit (1), TransactionList (1) |
| `api/HisTransactionPayform/Get` | riêng | 8 | 0 | 0 | — | 8 | CreateTransReqQR (1), ExpMestSaleTransactionList (1), Library.PrintBordereau (1), TransactionBill (1), TransactionBillDetail (1), TransactionDeposit (1), TransactionDepositDetail (1), TransactionList (1) |
| `api/HisTransactionReason/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | TransactionReason (2) |
| `api/HisTransactionReason/Create` | riêng | 0 | 1 | 0 | — | 1 | TransactionReason (1) |
| `api/HisTransactionReason/Delete` | riêng | 0 | 1 | 0 | — | 1 | TransactionReason (1) |
| `api/HisTransactionReason/Get` | riêng | 4 | 3 | 2 | `HIS_TRANSACTION_REASON` | 7 | TransactionReason (3), DepositService (1), TransactionBill (1), TransactionBillTwoInOne (1), TransactionDeposit (1), TransactionInfoEdit (1), TransactionList (1) |
| `api/HisTransactionReason/Update` | riêng | 0 | 1 | 0 | — | 1 | TransactionReason (1) |
| `api/HisTransactionType/Get` | chung | 1 | 1 | 8 | `HIS_TRANSACTION_TYPE` | 8 | LocalCacheManager (2), TransactionList (2), AccountBook (1), Bordereau (1), ExamServiceReqExecute (1), ExpMestSaleTransactionList (1), HIS.UC.FormType (1), Library.PrintBordereau (1) |
| `api/HisTransfusion/Create` | riêng | 2 | 0 | 0 | — | 1 | BloodTransfusion (2) |
| `api/HisTransfusion/Delete` | riêng | 1 | 0 | 0 | — | 1 | BloodTransfusion (1) |
| `api/HisTransfusion/Get` | riêng | 1 | 0 | 0 | — | 1 | BloodTransfusion (1) |
| `api/HisTransfusion/GetView` | riêng | 5 | 0 | 0 | — | 3 | BrowseExportTicket (2), HisCheckBeforeTransfusionBlood (2), ExpMestViewDetail (1) |
| `api/HisTransfusion/Update` | riêng | 1 | 0 | 0 | — | 1 | BloodTransfusion (1) |
| `api/HisTransfusionSum/CreateOrUpdateSdo` | riêng | 1 | 0 | 0 | — | 1 | BloodTransfusion (1) |
| `api/HisTransfusionSum/Delete` | riêng | 1 | 0 | 0 | — | 1 | BloodTransfusion (1) |
| `api/HisTransfusionSum/GetView` | riêng | 6 | 0 | 0 | — | 4 | BrowseExportTicket (2), HisCheckBeforeTransfusionBlood (2), BloodTransfusion (1), ExpMestViewDetail (1) |
| `api/HisTransReq/CheckQrStatus` | riêng | 1 | 1 | 0 | — | 2 | CreateTransReqQR (1), HisTransReqList (1) |
| `api/HisTransReq/CreateBill` | riêng | 1 | 0 | 0 | — | 1 | TransactionBill (1) |
| `api/HisTransReq/CreateBillTwoBook` | riêng | 2 | 0 | 0 | — | 1 | TransactionBillTwoInOne (2) |
| `api/HisTransReq/CreateByOutStockPrescription` | riêng | 0 | 1 | 0 | — | 1 | AssignPrescriptionPK (1) |
| `api/HisTransReq/CreateRepay` | riêng | 1 | 0 | 0 | — | 1 | RefundByTransfer (1) |
| `api/HisTransReq/CreateSDO` | riêng | 3 | 0 | 0 | — | 3 | Bordereau (1), CreateTransReqQR (1), ServiceReqList (1) |
| `api/HisTransReq/Get` | riêng | 14 | 0 | 0 | — | 9 | RegisterExamKiosk (4), AssignService (2), Library.PrintServiceReq (2), CreateTransReqQR (1), Library.PrintBordereau (1), Library.PrintPrescription (1), Library.PrintServiceReqTreatment (1), RefundByTransfer (1), RequestDeposit (1) |
| `api/HisTransReq/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisTransReqList (1) |
| `api/HisTransReq/QrPaymentCancel` | riêng | 1 | 0 | 0 | — | 1 | CreateTransReqQR (1) |
| `api/HisTransReq/QrPaymentGenerate` | riêng | 2 | 0 | 0 | — | 1 | HIS.Desktop.Common.BankQrCode (2) |
| `api/HisTransReq/QrPaymentGenerateImg` | riêng | 1 | 0 | 0 | — | 1 | HIS.Desktop.Common.BankQrCode (1) |
| `api/HisTransReq/Update` | riêng | 1 | 0 | 0 | — | 1 | CreateTransReqQR (1) |
| `api/HisTransReq/UpdateBankInfo` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatemnt/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatment/AppointmentRemind` | riêng | 0 | 1 | 0 | — | 1 | TreatmentAppointment (1) |
| `api/HisTreatment/AppointmentUnremind` | riêng | 0 | 1 | 0 | — | 1 | TreatmentAppointment (1) |
| `api/HisTreatment/ApprovalStore` | riêng | 2 | 3 | 0 | — | 2 | TreatmentLatchApproveStore (3), HisTreatmentRecordChecking (2) |
| `api/HisTreatment/ApproveFinish` | riêng | 1 | 0 | 0 | — | 1 | BedRoomPartial (1) |
| `api/HisTreatment/CancelFundPayTime` | riêng | 1 | 0 | 0 | — | 1 | TreatmentFundList (1) |
| `api/HisTreatment/CancelTemporaryLock` | riêng | 1 | 0 | 0 | — | 1 | Transaction (1) |
| `api/HisTreatment/ChangeLock` | chung | 0 | 2 | 0 | — | 1 | FeeLock/HIS.Desktop.Plugins.FeeLock (2) |
| `api/HisTreatment/CheckDataStore` | riêng | 1 | 0 | 0 | — | 1 | MedicalStore (1) |
| `api/HisTreatment/CheckExistsTreatmentOrder` | riêng | 2 | 0 | 0 | — | 2 | RegisterV2 (1), TreatmentIcdEdit (1) |
| `api/HisTreatment/CheckServiceFollow` | riêng | 3 | 1 | 0 | — | 4 | AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), ExamServiceReqExecute (1), TreatmentFinish (1) |
| `api/HisTreatment/CheckStore` | riêng | 0 | 1 | 0 | — | 1 | MedicalStoreV2 (1) |
| `api/HisTreatment/ClearTranPatiBookInfo` | riêng | 1 | 0 | 0 | — | 1 | TranPatiDocumentInfo (1) |
| `api/HisTreatment/ConfirmUnfinish` | riêng | 2 | 0 | 0 | — | 2 | PrepareAndExport (1), PrepareAndExportByArea (1) |
| `api/HisTreatment/DeleteEndInfo` | riêng | 2 | 0 | 0 | — | 2 | TreatmentFinish (1), TreatmentList (1) |
| `api/HisTreatment/DeleteTestData` | riêng | 2 | 0 | 0 | — | 1 | TreatmentList (2) |
| `api/HisTreatment/DocumentViewCount` | riêng | 2 | 0 | 0 | — | 2 | TreatmentInspection (1), TreatmentInspectionV2 (1) |
| `api/Histreatment/ExportXML4210` | riêng | 1 | 0 | 0 | — | 1 | ExportXmlQD4210 (1) |
| `api/Histreatment/ExportXmlCheckIn` | riêng | 1 | 0 | 0 | — | 1 | ExportXmlQD130 (1) |
| `api/HisTreatment/Finish` | chung | 0 | 1 | 0 | — | 1 | TreatmentFinish (1) |
| `api/HisTreatment/Get` | chung | 186 | 101 | 0 | — | 145 | TreatmentList (15), ExamServiceReqExecute (13), ServiceReqList (12), CareCreate (7), PatientUpdate (7), ExecuteRoom (6), Library.PrintPrescription (5), PrepareAndExportByArea (5), RegisterExamKiosk (5), SereServTein (5), TrackingCreate (5), AssignPrescriptionPK (4), BedRoomPartial (4), HIS.UC.TreatmentFinish (4), Library.TreatmentEndTypeExt (4), PrepareAndExport (4), TreatmentFinish (4), ApprovalExamSpecialist (3), AssignPrescriptionYHCT (3), BedRoomWithIn (3), CallPatientTypeAlter (3), ConnectionTest (3), ContentSubclinical (3), HIS.UC.ExamTreatmentFinish (3), HIS.UC.UCPatientRaw (3), HisDhst (3), HisHoldReturn (3), PharmacyCashier (3), SampleCollectionRoom (3), SurgServiceReqExecute (3), TransDepartment (3), AggrExpMestPrintFilter (2), ApprovaleDebate (2), ApprovalExamAnesthesia (2), AssignBed (2), AssignPrescriptionCLS (2), AssignService (2), ChangeExamRoomProcess (2), ExaminationReqEdit (2), ExamServiceAdd (2), ExamSpecialist (2), ExpMestSaleTransactionList (2), HemodialysisSchedule (2), HIS.UC.UCHeniInfo (2), HisTrackingList (2), InformationAllowGoHome (2), Register (2), RegisterV2 (2), ReturnMicrobiologicalResults (2), TransactionBill (2), TransactionBillOther (2), TransactionBillTwoInOne (2), TransactionList (2),  AccidentHurt (1), AdjustmentTransaction (1), AggrExpMestDetail (1), AggrImpMestPrintFilter (1), AllergyCard (1), AllocateExecuteRoom (1), AnalyzeMedicalImage (1), AppointmentService (1), ApprovalExportPrescription (1), ApprovalSurgery (1), AssignNoneMediService (1), AssignPaan (1), AssignPrescriptionKidney (1), BaseCompensationCreate (1), BedHistory (1), CheckInfoBHYT (1), ClsIsExecutedPatient (1), CompensationByBaseCreate (1), ContactDrugstore (1), DepartmentTranReceive (1), DepositServiceKiosk (1), EpidemiologyInfo (1), Exemptions (1), ExpMestAggrExam (1), ExpMestBCSCreate (1), ExpMestDetailBCS (1), ExpMestSaleCreateV2 (1), ExpMestViewDetail (1), FundAllocation (1), HIS.UC.ExamServiceAdd (1), HIS.UC.PatientSelect (1), His.UC.UCHein (1), HIS.UC.UCOtherServiceReqInfo (1), HisAdr (1), HisAdrList (1), HisCarerCardBorrow (1), HisCareSum (1), HisDeathInfo (1), HisExportMestMedicine (1), HisMedicalAssessment (1), HisTranPatiToInfo (1), HisTreatmentFile (1), HisTreatmentRecordChecking (1), HisTuberclusisTreatment (1), InfantInformation (1), IntegrateAssignPrescription (1), InterconnectionPrescription (1), KskContractTestResultPrint (1), Library.FormOtherTreatment (1), Library.IntegrateAssignPrescription (1), Library.OtherForm (1), Library.PrintServiceReq (1), Library.PrintServiceReqTreatment (1), Library.PrintTreatmentEndTypeExt (1), Library.PrintTreatmentFinish (1), LIS.Desktop.Plugins.LisSampleList (1), LIS.Desktop.Plugins.SampleInfo (1), LIS.Desktop.Plugins.TestHistory (1), MchTreatmentExamService (1), MedicineIsUsedPatient (1), OtherFormAssServiceReq (1), OtherForms (1), PaanExecuteList (1), PayClinicalResult (1), PregnancyRest (1), Prepare (1), RegisterV3 (1), RehaServiceReqExecute (1), RepayService (1), ReportAll (1), RequestDeposit (1), SereServTeinBacterium (1), ServiceReqPatient (1), ServiceReqUpdateInstruction (1), SummaryInforTreatmentRecords (1), TestConnectDeviceSample (1), TestServiceExecute (1), TestServiceReqExcute (1), TrackingInMediRecord (1), TranPatiDocumentInfo (1), TransactionBillDetail (1), TransactionBillKiosk (1), TransactionBillListPrint (1), TransactionDebt (1), TransactionDebtCollect (1), TransactionRepay (1), TreatmentAppointment (1), TreatmentFundList (1), TreatmentIcdEdit (1), TreatmentLockFee (1), TreatmentPatientUpdate (1), UpdateExamServiceReq (1) |
| `api/HisTreatment/GetByImportView1` | riêng | 4 | 0 | 0 | — | 4 | ExportXmlQD130 (1), ExportXmlQD4210 (1), ExpXml4210ObOtherBHYT (1), InsuranceExpertise (1) |
| `api/HisTreatment/GetCommonInfo` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatment/GetCommonInfoWithoutProfile` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatment/GetDynamic` | riêng | 1 | 0 | 0 | — | 1 | ExportXmlQD4210 (1) |
| `api/HisTreatment/GetFeeView` | chung | 80 | 23 | 0 | — | 50 | TransactionList (12), CreateTransReqQR (6), ExpMestSaleTransactionList (6), AssignPrescriptionPK (5), AssignService (5), TransactionRepay (5), AssignBed (4), AssignPrescriptionCLS (3), Bordereau (3), TransactionBill (3), AdjustmentTransaction (2), AssignNutrition (2), AssignPrescriptionKidney (2), AssignPrescriptionYHCT (2), RegisterV2 (2), SurgServiceReqExecute (2), Transaction (2), TransactionBillTwoInOne (2), TransactionCancel (2), TransactionDebtCollect (2), TransactionDeposit (2), AggrHospitalFees (1), ApproveServiceReqCLS (1), AssignServiceEdit (1), BedHistory (1), CallPatientCashierV3 (1), DepositService (1), DepositServiceKiosk (1), ElectronicBillTotal (1), ExamServiceReqExecute (1), ExecuteRoom (1), HisAssignBlood (1), HisExportMestMedicine (1), HisImportMestMedicine (1), HisServiceChangeReqList (1), Library.AlertHospitalFeeNotBHYT (1), Library.AlertWarningFee (1), Library.PrintBordereau (1), Library.PrintPrescription (1), MedicineSaleBill (1), RefundByTransfer (1), Register (1), RegisterVaccination (1), RequestDeposit (1), ServiceExecute (1), SurgServiceReqExecute2 (1), TransactionBillKiosk (1), TransactionDebt (1), TreatmentFinish (1), TreatmentLockFee (1) |
| `api/HisTreatment/GetFeeView1` | riêng | 0 | 2 | 0 | — | 1 | TreatmentGuaranteeList (2) |
| `api/HisTreatment/GetFeeView2` | riêng | 1 | 0 | 0 | — | 1 | TreatmentFundList (1) |
| `api/HisTreatment/GetFeeView3` | riêng | 1 | 0 | 0 | — | 1 | EInvoiceCreate (1) |
| `api/HisTreatment/GetFeeView4` | riêng | 1 | 0 | 0 | — | 1 | ExamServiceReqExecute (1) |
| `api/HisTreatment/GetFeeView5` | riêng | 1 | 0 | 0 | — | 1 | Transaction (1) |
| `api/HisTreatment/GetForEmr` | riêng | 1 | 0 | 0 | — | 1 | Library.FormMedicalRecord (1) |
| `api/HisTreatment/GetInfoForRecordChecking` | riêng | 2 | 0 | 0 | — | 1 | HisTreatmentRecordChecking (2) |
| `api/HisTreatment/GetKioskInformation` | riêng | 1 | 0 | 0 | — | 1 | KioskInformation (1) |
| `api/HisTreatment/GetLView` | riêng | 1 | 0 | 0 | — | 1 | TreatmentHistory (1) |
| `api/HisTreatment/GetLView1` | riêng | 1 | 0 | 0 | — | 1 | FeeHospitalWarning (1) |
| `api/HisTreatment/GetLView2` | riêng | 2 | 0 | 0 | — | 2 | ExamServiceReqExecute (1), HIS.UC.PlusInfo (1) |
| `api/HisTreatment/GetLView3` | riêng | 2 | 1 | 0 | — | 2 | MedicalStoreV2 (2), TreatmentLatchApproveStore (1) |
| `api/HisTreatment/GetMissingInvoiceInfoMaterialByTreatmentId` | riêng | 1 | 0 | 0 | — | 1 | TreatmentFinish (1) |
| `api/HisTreatment/GetNextStoreBordereauCode` | riêng | 1 | 0 | 0 | — | 1 | InsuranceExpertise (1) |
| `api/HisTreatment/GetPaylaterFeeStatus` | riêng | 4 | 2 | 0 | — | 6 | AssignPrescriptionPK (1), AssignService (1), FeeHospitalWarning (1), ServiceReqUpdateInstruction (1), TreatmentFinish (1), UpdateExamServiceReq (1) |
| `api/HisTreatment/GetProfileInfo` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatment/GetRationNotApprove` | riêng | 1 | 0 | 0 | — | 1 | TreatmentFinish (1) |
| `api/HisTreatment/GetSdoById` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatment/GetSdoWasInDepartment` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatment/GetServiceReqForRecordChecking` | riêng | 1 | 1 | 0 | — | 1 | HisTreatmentRecordChecking (2) |
| `api/HisTreatment/GetSummaryView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatment/GetTreatmentWithPatientTypeInfoSdo` | riêng | 15 | 14 | 0 | — | 28 | ServiceReqList (2), AssignBed (1), AssignNoneMediService (1), AssignNutrition (1), AssignNutritionEdit (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), AssignService (1), AssignServiceEdit (1), AssignServiceTest (1), AssignServiceTestMulti (1), BedHistory (1), BedRoomWithIn (1), ContentSubclinical (1), ExamServiceReqExecute (1), ExecuteRoom (1), HIS.UC.TreatmentFinish (1), HisAssignBlood (1), HisBedRoomIn (1), KidneyShiftSchedule (1), Library.PrintOtherForm (1), RegisterV2 (1), ServiceExecute (1), ServiceReqResultView (1), ServiceReqUpdateSampleType (1), TestServiceExecute (1) |
| `api/HisTreatment/GetVIEW` | riêng | 1 | 0 | 0 | — | 1 | TreatmentList (1) |
| `api/HisTreatment/GetView` | chung | 116 | 64 | 1 | `V_HIS_TREATMENT` | 100 | Library.PrintOtherForm (18), ExpMestSaleCreate (14), ExecuteRoom (7), Debate (4), ExamServiceReqExecute (4), PayClinicalResult (4), ServiceReqList (4), BedRoomPartial (3), Bordereau (3), CreateTransReqQR (3), ExpMestViewDetail (3), HisTranPatiOutInfo (3), Library.OtherForm (3), OtherForms (3), ServiceExecute (3), TreatmentList (3), BrowseExportTicket (2), CareSlipList (2), DebateDiagnostic (2), HIS.Desktop.Print (2), HisCareSum (2), HisCheckBeforeTransfusionBlood (2), ImpMestLookup (2), ImpMestViewDetail (2), InfectiousDiseaseReport (2), Library.PrintAggrExpMest (2), Library.PrintTreatmentFinish (2), Register (2), ServiceReqResultView (2), TransactionDeposit (2), TreatmentFinish (2),  AccidentHurt (1), AllergyCard (1), AllergyCardCreate (1), AllocateExecuteRoom (1), AnticipateCreateV2 (1), ApprovalSurgery (1), ApproveExpMestBCS (1), AssignPaan (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignService (1), BloodTransfusion (1), Camera (1), ContentSubclinical (1), DepositService (1), DrugUsageAnalysisDetail (1), ExpMestSaleCreateV2 (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.FormType (1), HIS.UC.TreatmentFinish (1), HisAssignBlood (1), HisContactPointList (1), HisCoTreatmentFinish (1), HisDhst (1), HisExportMestMedicine (1), HisImportMestMedicine (1), HisPatient (1), HisServiceChangeReqList (1), HisTreatmentRecordChecking (1), Hospitalize (1), InfantInformation (1), InfantInformationList (1), InfectiousDiseaseSyncList (1), Library.PrintBordereau (1), Library.PrintPrescription (1), Library.PrintPublicMedicines (1), Library.PrintTestTotal (1), Library.PrintTreatmentEndTypeExt (1), ListSurgMisuByTreatment (1), MediStockSummary (1), MediStockSummaryWithImpExp (1), MRSummaryDetail (1), MRSummaryList (1), NcdInformationList (1), OtherFormAssService (1), OtherFormAssTreatment (1), PaanExecuteList (1), PatientUpdate (1), PregnancyRest (1), PublicMedicineByDate (1), PublicMedicineByPhased (1), PublicMedicineGeneral (1), PublicMedicineMultiPatient (1), PublicServiceBedRoom (1), PublicServices_NT (1), RationSumPrint (1), RegisterV2 (1), RegisterV3 (1), RepayService (1), RequestDeposit (1), SereservInTreatment (1), SereServTeinBacterium (1), ServiceReqPatient (1), SurgServiceReqExecute (1), TestServiceReqExcute (1), TransactionBill (1), TransactionList (1), TreatmentHistory (1), TreatmentPatientUpdate (1) |
| `api/HisTreatment/GetView1` | chung | 17 | 1 | 0 | — | 10 | ExportXmlQD130 (4), AssignBed (2), AssignNutrition (2), AssignService (2), ExportXmlQD4210 (2), TransactionDeposit (2), ExpXml4210ObOtherBHYT (1), HisServiceChangeReqList (1), InsuranceExpertise (1), RepayService (1) |
| `api/HisTreatment/GetView10` | riêng | 4 | 0 | 0 | — | 2 | ExportXml3220 (3), ExportXml2076 (1) |
| `api/HisTreatment/GetView11` | riêng | 1 | 3 | 0 | — | 3 | TreatmentInspectionV2 (2), DeathInformationList (1), TreatmentInspection (1) |
| `api/HisTreatment/GetView12` | riêng | 3 | 0 | 0 | — | 2 | ExportXmlQD130 (2), Library.XmlPrecheck (1) |
| `api/HisTreatment/GetView2` | chung | 9 | 5 | 0 | — | 12 | InfusionList (2), MediReactSum (2), AdjustmentTransaction (1), ExportBlood (1), HisExportChmsList (1), HisExportMestMedicine (1), HisRadixChangeCabinetList (1), InfusionSumByTreatment (1), InvoiceCreateForTreatment (1), TransactionBill (1), TransactionDebt (1), TransactionDebtCollect (1) |
| `api/HisTreatment/GetView3` | chung | 1 | 10 | 0 | — | 6 | InsuranceExpertise (4), ExportXml (2), ExportXmlQD4210 (2), ExpXml4210ObOtherBHYT (1), HIS.UC.PlusInfo (1), TreatmentList (1) |
| `api/HisTreatment/GetView4` | riêng | 28 | 5 | 0 | — | 20 | EnterKskInfomantionVer2 (6), ReportCountTreatment (5), ApproveKskTreatment (2), ExamServiceReqExecute (2), PatientUpdate (2), RegisterV2 (2), CallPatientTypeAlter (1), EnterKskInfomantionQD831 (1), ExecuteRoom (1), HemodialysisSchedule (1), His.UC.UCHein (1), KidneyShiftSchedule (1), KskInfomantionOfficials (1), Library.PrintPatientUpdate (1), RegisterV3 (1), RegisterVaccination (1), ServiceReqList (1), TreatmentAppointment (1), TreatmentList (1), TreatmentLog (1) |
| `api/HisTreatment/GetView5` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatment/GetView7` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatment/GetView9` | riêng | 2 | 0 | 0 | — | 2 | MedicalStore (1), TYT.Desktop.Plugins.TYTTreatment (1) |
| `api/HisTreatment/GetViewByPatientTypeId` | chung | 0 | 1 | 0 | — | 1 | Inventec.UC.TreatmentRecord (1) |
| `api/HisTreatment/GetXmlPrecheckDetail` | riêng | 0 | 6 | 0 | — | 2 | ExportXmlQD130 (3), Library.XmlPrecheck (3) |
| `api/HisTreatment/GetZaloTemplates` | riêng | 0 | 1 | 0 | — | 1 | TreatmentAppointment (1) |
| `api/HisTreatment/HandledRejectStore` | riêng | 1 | 0 | 0 | — | 1 | TreatmentList (1) |
| `api/HisTreatment/HeinApproval` | riêng | 1 | 0 | 0 | — | 1 | InsuranceExpertise (1) |
| `api/HisTreatment/KskApprove` | riêng | 2 | 0 | 0 | — | 1 | ApproveKskTreatment (2) |
| `api/HisTreatment/KskUnapprove` | riêng | 2 | 0 | 0 | — | 1 | ApproveKskTreatment (2) |
| `api/HisTreatment/Lock` | riêng | 2 | 0 | 0 | — | 2 | Bordereau (1), TreatmentLockFee (1) |
| `api/HisTreatment/LockHein` | chung | 0 | 2 | 0 | — | 2 | ExportXmlQD130 (1), InsuranceExpertise (1) |
| `api/HisTreatment/OutOfMediRecord` | riêng | 1 | 0 | 0 | — | 1 | MedicalStoreV2 (1) |
| `api/HisTreatment/OutOfMediRecordList` | riêng | 0 | 4 | 0 | — | 2 | TreatmentInspection (2), TreatmentInspectionV2 (2) |
| `api/HisTreatment/RecordInspectionApprove` | riêng | 0 | 4 | 0 | — | 2 | TreatmentInspection (2), TreatmentInspectionV2 (2) |
| `api/HisTreatment/RecordInspectionReject` | riêng | 0 | 2 | 0 | — | 2 | TreatmentInspection (1), TreatmentInspectionV2 (1) |
| `api/HisTreatment/RecordInspectionUnapprove` | riêng | 0 | 2 | 0 | — | 2 | TreatmentInspection (1), TreatmentInspectionV2 (1) |
| `api/HisTreatment/RecordInspectionUnreject` | riêng | 0 | 2 | 0 | — | 2 | TreatmentInspection (1), TreatmentInspectionV2 (1) |
| `api/HisTreatment/RejectStore` | riêng | 2 | 0 | 0 | — | 2 | HisTreatmentRecordChecking (1), MedicalStoreV2 (1) |
| `api/HisTreatment/RequestUnfinish` | riêng | 1 | 0 | 0 | — | 1 | TreatmentList (1) |
| `api/HisTreatment/SendAppointmentZalo` | riêng | 0 | 1 | 0 | — | 1 | TreatmentAppointment (1) |
| `api/HisTreatment/SendOldPatientToOldSystem` | riêng | 1 | 0 | 0 | — | 1 | TreatmentList (1) |
| `api/HisTreatment/SendToOldSystem` | riêng | 1 | 0 | 0 | — | 1 | TreatmentList (1) |
| `api/HisTreatment/SetChronic` | riêng | 0 | 2 | 0 | — | 1 | HIS.UC.ExamTreatmentFinish (2) |
| `api/HisTreatment/SetEndCode` | riêng | 1 | 0 | 0 | — | 1 | TreatmentFinish (1) |
| `api/HisTreatment/SetStoreBordereauCode` | riêng | 3 | 0 | 0 | — | 1 | InsuranceExpertise (3) |
| `api/HisTreatment/SetTranPatiBookInfo` | riêng | 1 | 0 | 0 | — | 1 | TranPatiDocumentInfo (1) |
| `api/HisTreatment/Store` | riêng | 1 | 0 | 0 | — | 1 | MedicalStoreV2 (1) |
| `api/HisTreatment/SyncDeath` | riêng | 1 | 0 | 0 | — | 1 | DeathInformationList (1) |
| `api/HisTreatment/TemporaryLock` | riêng | 1 | 0 | 0 | — | 1 | Transaction (1) |
| `api/HisTreatment/TransferXml` | riêng | 1 | 0 | 0 | — | 1 | TreatmentList (1) |
| `api/HisTreatment/TreatmentFinishCheck` | riêng | 1 | 0 | 0 | — | 1 | TreatmentFinish (1) |
| `api/HisTreatment/UnapprovalStore` | riêng | 1 | 2 | 0 | — | 2 | TreatmentLatchApproveStore (2), HisTreatmentRecordChecking (1) |
| `api/HisTreatment/UnapproveFinish` | riêng | 1 | 0 | 0 | — | 1 | BedRoomPartial (1) |
| `api/HisTreatment/Unfinish` | chung | 3 | 0 | 0 | — | 1 | TreatmentList (3) |
| `api/HisTreatment/Unlock` | riêng | 1 | 0 | 0 | — | 1 | Transaction (1) |
| `api/HisTreatment/UnlockHein` | chung | 1 | 1 | 0 | — | 2 | ExportXmlQD130 (1), InsuranceExpertise (1) |
| `api/HisTreatment/UnrejectStore` | riêng | 1 | 0 | 0 | — | 1 | MedicalStoreV2 (1) |
| `api/HisTreatment/UpdateAppointmentInfo` | riêng | 1 | 0 | 0 | — | 1 | AppointmentInfo (1) |
| `api/HisTreatment/UpdateCareLevel` | riêng | 1 | 0 | 0 | — | 1 | BedRoomPartial (1) |
| `api/HisTreatment/UpdateCollinearXmlResult` | riêng | 1 | 0 | 0 | — | 1 | ExportXmlQD4210 (1) |
| `api/HisTreatment/UpdateCommonInfoSdo` | riêng | 0 | 1 | 0 | — | 1 | TreatmentIcdEdit (1) |
| `api/HisTreatment/UpdateCompensation` | riêng | 0 | 1 | 0 | — | 1 | TreatmentList (1) |
| `api/HisTreatment/UpdateCsdl4750FinishInfo` | riêng | 1 | 0 | 0 | — | 1 | ExportXmlQD130 (1) |
| `api/HisTreatment/UpdateDataStoreId` | riêng | 2 | 0 | 0 | — | 2 | MedicalStore (1), MedicalStoreV2 (1) |
| `api/HisTreatment/UpdateDeathInfo` | riêng | 1 | 0 | 0 | — | 1 | HisDeathInfo (1) |
| `api/HisTreatment/UpdateDoctorInfo` | riêng | 1 | 0 | 0 | — | 1 | BedRoomPartial (1) |
| `api/HisTreatment/UpdateEmrCover` | riêng | 1 | 0 | 0 | — | 1 | Library.FormMedicalRecord (1) |
| `api/HisTreatment/UpdateEpidemiologyInfo` | riêng | 1 | 0 | 0 | — | 1 | EpidemiologyInfo (1) |
| `api/HisTreatment/UpdateExportedXml2076` | riêng | 1 | 0 | 0 | — | 1 | ExportXml2076 (1) |
| `api/HisTreatment/UpdateExportedXml3220` | riêng | 1 | 0 | 0 | — | 1 | ExportXml3220 (1) |
| `api/HisTreatment/UpdateExtraEndInfo` | riêng | 1 | 0 | 0 | — | 1 | PregnancyRest (1) |
