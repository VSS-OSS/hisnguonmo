# Phụ lục ma trận tham chiếu API — phần 6/7

> Phạm vi: 623 URI, từ `api/HisTreatment/UpdateFundInfo` đến `api/sdaProvince/Get` · Nguồn: toàn bộ tệp mã nguồn trong repo · Mức xác minh: Sinh tự động từ nguồn ngày 29/10/2026; chỉ tính tệp được biên dịch

Đây là phụ lục dữ liệu của [15-api-call-matrix.md](15-api-call-matrix.md). Ý nghĩa các cột, cách tra và cách sinh lại xem ở file đó. Sắp theo URI, không phân biệt hoa thường.

## Danh sách

| URI | Danh mục | Chuỗi | Hằng | Cache | Kiểu cache | Số module | Module (số chỗ) |
|---|---|---|---|---|---|---|---|
| `api/HisTreatment/UpdateFundInfo` | riêng | 1 | 0 | 0 | — | 1 | TreatmentFundInfo (1) |
| `api/HisTreatment/UpdateFundPayTime` | riêng | 1 | 0 | 0 | — | 1 | TreatmentFundList (1) |
| `api/HisTreatment/UpdateGuaranteeInfo` | riêng | 0 | 2 | 0 | — | 1 | TreatmentGuaranteeList (2) |
| `api/HisTreatment/UpdateIncode` | riêng | 1 | 0 | 0 | — | 1 | TreatmentIcdEdit (1) |
| `api/HisTreatment/UpdateJsonForm` | riêng | 2 | 0 | 0 | — | 1 | Library.FormOtherTreatment (2) |
| `api/HisTreatment/UpdateJsonPrintId` | chung | 1 | 4 | 0 | — | 5 | Library.OtherForm (1), Library.PrintOtherForm (1), OtherFormAssTreatment (1), OtherForms (1), TreatmentList (1) |
| `api/HisTreatment/UpdateListDataStoreId` | riêng | 2 | 0 | 0 | — | 1 | MedicalStore (2) |
| `api/HisTreatment/UpdateNcdWhoStatus` | riêng | 1 | 0 | 0 | — | 1 | Library.ConnectWhoCnd (1) |
| `api/HisTreatment/UpdatePatient` | chung | 0 | 1 | 0 | — | 1 | TreatmentPatientUpdate (1) |
| `api/HisTreatment/UpdateTranPatiInfo` | riêng | 2 | 0 | 0 | — | 2 | HisTranPatiOutInfo (1), HisTranPatiToInfo (1) |
| `api/HisTreatment/UpdateTuberculosisIssuedInfo` | riêng | 2 | 0 | 0 | — | 2 | AssignPrescriptionPK (1), TreatmentList (1) |
| `api/HisTreatment/UpdateXml130Info` | riêng | 3 | 0 | 0 | — | 1 | ExportXmlQD130 (3) |
| `api/HisTreatment/UpdateXml48hResult` | riêng | 0 | 1 | 0 | — | 1 | ExportXmlQD130 (1) |
| `api/HisTreatment/UpdateXmlPrecheckResult` | riêng | 2 | 8 | 0 | — | 2 | ExportXmlQD130 (4), Library.XmlPrecheck (4) |
| `api/HisTreatment/UpdateXmlResult` | riêng | 1 | 0 | 0 | — | 1 | ExportXmlQD4210 (1) |
| `api/HisTreatment/UploadEmr` | riêng | 1 | 0 | 0 | — | 1 | TreatmentList (1) |
| `api/HisTreatmentBedRoom/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatmentBedRoom/CreateSdo` | chung | 1 | 1 | 0 | — | 2 | BedRoomWithIn (1), HisBedRoomIn (1) |
| `api/HisTreatmentBedRoom/Dashboard` | riêng | 1 | 0 | 0 | — | 1 | DashboardTreatmentBedRoom (1) |
| `api/HisTreatmentBedRoom/Get` | riêng | 10 | 0 | 0 | — | 9 | SurgServiceReqExecute (2), Library.PrintPrescription (1), MealRationDetail (1), RationSumPrint (1), ReportCountTreatment (1), SereServTein (1), SereServTeinBacterium (1), ServiceExecute (1), ServiceReqResultView (1) |
| `api/HisTreatmentBedRoom/GetDHisTreatmentBedRoom1` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatmentBedRoom/GetLView` | riêng | 8 | 4 | 0 | — | 8 | BedRoomPartial (2), CallPatientDepartment (2), PublicMedicineMultiPatient (2), PublicServices_NT (2), AssignNutritionRefectory (1), BedHistory (1), CallPatientExam (1), DrugUsageAnalysis (1) |
| `api/HisTreatmentBedRoom/getLView` | riêng | 1 | 0 | 0 | — | 1 | BedRoomPartial (1) |
| `api/HisTreatmentBedRoom/GetView` | chung | 42 | 32 | 2 | `V_HIS_TREATMENT_BED_ROOM` | 44 | Library.PrintOtherForm (9), AggrExpMestPrintFilter (4), BedHistory (4), CareCreate (4), Debate (4), DebateDiagnostic (4), PublicMedicineGeneral (3), ConnectionTest (2), ExamServiceReqExecute (2), HisCareSum (2), InfusionList (2), Library.OtherForm (2), OtherForms (2), TreatmentFinish (2), AggrExpMestDetail (1), AggrImpMestPrintFilter (1), ApprovalExamSpecialist (1), AssignNutrition (1), AssignService (1), BedRoomPartial (1), DepositRequest (1), ExecuteBedRoomSummary (1), ExpMestAggregate (1), HIS.UC.PatientSelect (1), HisAssignBlood (1), HisDhst (1), HisExportMestMedicine (1), HisTrackingList (1), InfusionSumByTreatment (1), Library.PrintAggrExpMest (1), Library.PrintServiceReq (1), LocalCacheManager (1), MPS.Processor.Mps000329 (1), MPS.Processor.Mps000427 (1), OtherFormAssTreatment (1), PublicServiceBedRoom (1), RationSumPrint (1), RequestDeposit (1), SereServTein (1), ServiceReqList (1), ServiceReqPatient (1), SurgServiceReqExecute (1), TrackingCreate (1), Transaction (1) |
| `api/HisTreatmentBedRoom/GetView1` | riêng | 3 | 0 | 0 | — | 3 | ReportAll (1), TreatmentBedRoomList (1), WaitingScreenPttt (1) |
| `api/HisTreatmentBedRoom/GetViewCurrentIn` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatmentBedRoom/GetViewSdoCurrentInByBedRoomId` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatmentBedRoom/Remove` | chung | 0 | 1 | 0 | — | 1 | HisBedRoomOut (1) |
| `api/HisTreatmentBedRoom/SetObservedTime` | riêng | 2 | 0 | 0 | — | 1 | BedRoomPartial (2) |
| `api/HisTreatmentBedRoom/UpdateTime` | riêng | 1 | 0 | 0 | — | 1 | TreatmentBedRoomList (1) |
| `api/HisTreatmentBorrow/Create` | riêng | 1 | 0 | 0 | — | 1 | MedicalStore (1) |
| `api/HisTreatmentBorrow/Get` | riêng | 1 | 0 | 0 | — | 1 | MedicalStore (1) |
| `api/HisTreatmentBorrow/GetView` | riêng | 2 | 0 | 0 | — | 1 | TreatmentBorrowList (2) |
| `api/HisTreatmentBorrow/Receive` | riêng | 1 | 0 | 0 | — | 1 | TreatmentBorrowList (1) |
| `api/HisTreatmentEndType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisTreatmentEndType (2) |
| `api/HisTreatmentEndType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisTreatmentEndType (1) |
| `api/HisTreatmentEndType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisTreatmentEndType (1) |
| `api/HisTreatmentEndType/Get` | chung | 1 | 4 | 40 | `HIS_TREATMENT_END_TYPE` | 19 | HIS.UC.TreatmentFinish (9), TreatmentList (6), BedHistory (4), TreatmentFinish (4), HIS.UC.ExamTreatmentFinish (3), HisTreatmentEndType (3), ExamServiceReqExecute (2), HisDataStore (2), LocalCacheManager (2), BedRoomPartial (1), DeathInformationList (1), ExecuteRoom (1), HIS.Desktop (1), HIS.UC.FormType (1), HIS.UC.PlusInfo (1), InfectiousDiseaseReport (1), InformationAllowGoHome (1), ReportAll (1), Transaction (1) |
| `api/HisTreatmentEndType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisTreatmentEndType (1) |
| `api/HisTreatmentEndTypeExt/Get` | riêng | 2 | 0 | 7 | `HIS_TREATMENT_END_TYPE_EXT` | 7 | Library.TreatmentEndTypeExt (3), ExamServiceReqExecute (1), HIS.Desktop (1), HIS.UC.TreatmentFinish (1), PregnancyRest (1), TreatmentFinish (1), TreatmentList (1) |
| `api/HisTreatmentExt/Get` | riêng | 8 | 0 | 0 | — | 7 | HIS.UC.TreatmentFinish (2), ExamServiceReqExecute (1), HIS.UC.ExamTreatmentFinish (1), HisTranPatiToInfo (1), Library.PrintTreatmentFinish (1), TreatmentFinish (1), TreatmentIcdEdit (1) |
| `api/HisTreatmentFile/Create` | riêng | 1 | 0 | 0 | — | 1 | HisTreatmentFile (1) |
| `api/HisTreatmentFile/Delete` | riêng | 2 | 0 | 0 | — | 1 | HisTreatmentFile (2) |
| `api/HisTreatmentFile/Get` | riêng | 1 | 0 | 0 | — | 1 | HisTreatmentFile (1) |
| `api/HisTreatmentFile/Update` | riêng | 1 | 0 | 0 | — | 1 | HisTreatmentFile (1) |
| `api/HisTreatmentLock/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatmentLog/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatmentLog/GetCombo` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatmentLogging/GetView` | riêng | 1 | 0 | 0 | — | 1 | TreatmentLockList (1) |
| `api/HisTreatmentLogType/Get` | chung | 0 | 0 | 2 | `HIS_TREATMENT_LOG_TYPE` | 1 | LocalCacheManager (2) |
| `api/HisTreatmentOut/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatmentOut/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatmentResult/Get` | chung | 2 | 1 | 30 | `HIS_TREATMENT_RESULT` | 15 | Library.PrintTreatmentFinish (7), TreatmentList (4), BedHistory (3), HIS.UC.ExamTreatmentFinish (3), ExamServiceReqExecute (2), ExecuteRoom (2), LocalCacheManager (2), Transaction (2), TreatmentFinish (2), HIS.Desktop (1), HIS.UC.FormType (1), InformationAllowGoHome (1), PayClinicalResult (1), ReportAll (1), ServiceReqList (1) |
| `api/HisTreatmentRoom/Changelock` | riêng | 0 | 2 | 0 | — | 1 | HisTreatmentRoom (2) |
| `api/HisTreatmentRoom/Create` | riêng | 0 | 1 | 0 | — | 1 | HisTreatmentRoom (1) |
| `api/HisTreatmentRoom/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportTreatmentRoom (1) |
| `api/HisTreatmentRoom/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisTreatmentRoom (1) |
| `api/HisTreatmentRoom/Get` | riêng | 1 | 1 | 1 | `HIS_TREATMENT_ROOM` | 3 | HisImportBed (1), HisImportTreatmentRoom (1), HisTreatmentRoom (1) |
| `api/HisTreatmentRoom/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatmentRoom/Update` | riêng | 0 | 1 | 0 | — | 1 | HisTreatmentRoom (1) |
| `api/HisTreatmentType/ChangeLock` | riêng | 0 | 1 | 0 | — | 1 | HisTreatmentType (1) |
| `api/HisTreatmentType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisTreatmentType (1) |
| `api/HisTreatmentType/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisTreatmentType/Get` | chung | 7 | 4 | 178 | `HIS_TREATMENT_TYPE` | 84 | Library.PrintBordereau (26), BedRoomWithIn (8), CallPatientTypeAlter (8), AssignPrescriptionPK (7), AssignPrescriptionCLS (5), AssignPrescriptionYHCT (5), HisEmrCoverConfig (5), OtherFormAssTreatment (5), Register (5), AssignService (4), HIS.UC.UCOtherServiceReqInfo (4), AssignNoneMediService (3), AssignNutrition (3), AssignPrescriptionKidney (3), BedRoomPartial (3), HisServiceFollow (3), RegisterV2 (3), Transaction (3), AssignBed (2), AssignNutritionEdit (2), BedHistory (2), EstablishHisWarningFEECFG (2), ExamServiceReqExecute (2), ExportXml3220 (2), ExportXmlQD130 (2), FeeHospitalWarning (2), HisDepartment (2), HisImportKsk (2), HisTreatmentType (2), Library.ElectronicBill (2), LocalCacheManager (2), RegisterExamKiosk (2), ReportAll (2), ServiceExecute (2), TransactionDeposit (2), TransDepartment (2), TreatmentGuaranteeList (2), TreatmentList (2), AdjustmentTransaction (1), AppointmentService (1), AssignServiceEdit (1), CallPatientCashierV3 (1), ContentSubclinical (1), CreateTransReqQR (1), EInvoiceCreate (1), ExpMestReasonCfg (1), ExportXml2076 (1), ExportXmlQD4210 (1), HIS.Desktop (1), HIS.Desktop.Print (1), HIS.UC.FormType (1), HIS.UC.Hospitalize (1), HIS.UC.UCHeniInfo (1), HisAssignBlood (1), HisBedRoomIn (1), HisBedRoomList (1), HisDataStore (1), HisDhst (1), HisHeinPatientType (1), HisMestPatyTrty (1), HisPatientType (1), HisProgram (1), Hospitalize (1), ImportDepartment (1), InsuranceExpertise (1), KidneyShiftSchedule (1), KskSyncList (1), MedicalStore (1), MedicalStoreV2 (1), RegisterV3 (1), RegisterVaccination (1), ReportCreate (1), ReportTypeList (1), SampleCollectionRoom (1), SAR.Desktop.Plugins.SarRetyFofi (1), ServiceReqList (1), ServiceReqResultView (1), TestServiceExecute (1), TransactionBill (1), TransactionList (1), TreatmentFinish (1), TreatmentHistory (1), TreatmentLatchApproveStore (1), TYT.Desktop.Plugins.TYTTreatment (1) |
| `api/HisTreatmentType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisTreatmentType (1) |
| `api/HisTreatmentXml/UpdateXmlInfo` | riêng | 1 | 0 | 0 | — | 1 | ExportXml3220 (1) |
| `api/HisTuberculosisTreat/Create` | riêng | 1 | 0 | 0 | — | 1 | HisTuberclusisTreatment (1) |
| `api/HisTuberculosisTreat/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisTuberclusisTreatment (1) |
| `api/HisTuberculosisTreat/Get` | riêng | 4 | 0 | 0 | — | 3 | HisTuberclusisTreatment (2), ExportXmlQD130 (1), Library.XmlPrecheck (1) |
| `api/HisTuberculosisTreat/Update` | riêng | 1 | 0 | 0 | — | 1 | HisTuberclusisTreatment (1) |
| `api/HisTypeAlterBhyt/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisUnlimitReason/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisUnlimitReason (2) |
| `api/HisUnlimitReason/Create` | riêng | 0 | 1 | 0 | — | 1 | HisUnlimitReason (1) |
| `api/HisUnlimitReason/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisUnlimitReason (1) |
| `api/HisUnlimitReason/Get` | riêng | 0 | 3 | 0 | — | 1 | HisUnlimitReason (3) |
| `api/HisUnlimitReason/Update` | riêng | 0 | 1 | 0 | — | 1 | HisUnlimitReason (1) |
| `api/HisUserAccountBook/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisUserAccountBook/Create` | riêng | 1 | 0 | 0 | — | 1 | AccountBook (1) |
| `api/HisUserAccountBook/CreateList` | riêng | 2 | 0 | 0 | — | 1 | HisUserAccountBook (2) |
| `api/HisUserAccountBook/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisUserAccountBook/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | HisUserAccountBook (2) |
| `api/HisUserAccountBook/Get` | chung | 13 | 1 | 0 | — | 12 | HisUserAccountBook (3), AccountBook (1), AdjustmentTransaction (1), DepositRequest (1), DrugStoreDebt (1), ExpMestSaleCreateV2 (1), MedicineSaleBill (1), MedicineVaccinBill (1), TransactionBill (1), TransactionBillOther (1), TransactionDebt (1), TransactionInfoEdit (1) |
| `api/HisUserAccountBook/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisUserAccountBook/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisUserGroupTemp/Create` | riêng | 1 | 0 | 0 | — | 1 | HisMestInveUser (1) |
| `api/HisUserGroupTemp/Get` | riêng | 1 | 0 | 0 | — | 1 | HisMestInveUser (1) |
| `api/HisUserGroupTempDt/Get` | riêng | 1 | 0 | 0 | — | 1 | HisMestInveUser (1) |
| `api/HisUserInvoiceBook/Create` | chung | 0 | 1 | 0 | — | 1 | InvoiceBook (1) |
| `api/HisUserInvoiceBook/Get` | riêng | 1 | 0 | 0 | — | 1 | InvoiceBook (1) |
| `api/HisUserInvoiceBook/GetView` | chung | 0 | 4 | 0 | — | 3 | InvoiceBook (2), InvoiceCreate (1), InvoiceCreateForTreatment (1) |
| `api/HisUserRoom/CopyByLoginname` | riêng | 1 | 0 | 0 | — | 1 | RoomAccount (1) |
| `api/HisUserRoom/CopyByRoom` | riêng | 1 | 0 | 0 | — | 1 | RoomAccount (1) |
| `api/HisUserRoom/CreateList` | riêng | 3 | 0 | 0 | — | 2 | RoomAccount (2), HisUserRoomImport (1) |
| `api/HisUserRoom/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | RoomAccount (2) |
| `api/HisUserRoom/Get` | chung | 6 | 2 | 1 | `HIS_USER_ROOM` | 7 | HisUserRoomImport (2), UpdateResponsibilityOfRoom (2), ExpMestSaleCreateV2 (1), HisExamSchedule (1), LisDeliveryNoteCreateUpdate (1), RoomAccount (1), ServiceReqUpdateInstruction (1) |
| `api/HisUserRoom/GetView` | chung | 3 | 11 | 27 | `V_HIS_USER_ROOM` | 31 | HIS.Desktop (5), ReportAll (3), LocalCacheManager (2), MedicineMediStockSummary (2), MediStockPeriod (2), RequestForUsingAccountBook (2), AnticipateCreateV2 (1), BedRoomPartial (1), ChooseRoom (1), DashboardTreatmentBedRoom (1), DepositService (1), DrugStoreDebt (1), ExpMestChmsCreate (1), ExpMestSaleCreate (1), ExpMestSaleTransactionList (1), ExportMediMatePriceList (1), HIS.Desktop.LocalStorage.BackendData (1), HIS.UC.FormType (1), HisPermissionCancelTrans (1), InfusionList (1), MedicalStoreV2 (1), MedicineSaleBill (1), MedicineVaccinBill (1), MediReactCreate (1), MediStockSummary (1), MediStockSummaryByExpireDate (1), MediStockSummaryWithImpExp (1), PharmacyCashier (1), RepayService (1), RoomAccount (1), SessionInfo (1) |
| `api/HisUserRoom/GetViewZip` | riêng | 1 | 0 | 27 | `V_HIS_USER_ROOM` | 25 | LocalCacheManager (2), MedicineMediStockSummary (2), MediStockPeriod (2), AnticipateCreateV2 (1), BedRoomPartial (1), ChooseRoom (1), DashboardTreatmentBedRoom (1), DepositService (1), DrugStoreDebt (1), ExpMestChmsCreate (1), ExpMestSaleCreate (1), ExpMestSaleTransactionList (1), ExportMediMatePriceList (1), HIS.Desktop (1), HIS.Desktop.LocalStorage.BackendData (1), MedicalStoreV2 (1), MedicineSaleBill (1), MedicineVaccinBill (1), MediStockSummary (1), MediStockSummaryByExpireDate (1), MediStockSummaryWithImpExp (1), PharmacyCashier (1), RepayService (1), ReportAll (1), RequestForUsingAccountBook (1) |
| `api/HisVaccAppointment/GetView` | riêng | 1 | 0 | 0 | — | 1 | VaccinationExam (1) |
| `api/HisVaccExamResult/Get` | riêng | 1 | 0 | 0 | — | 1 | VaccinationExam (1) |
| `api/HisVaccHealthStt/Get` | riêng | 1 | 0 | 0 | — | 1 | Vaccination (1) |
| `api/HisVaccination/AssignCreate` | riêng | 2 | 0 | 0 | — | 2 | TrackImmunizationHistoryInfor (1), VaccinationExam (1) |
| `api/HisVaccination/AssignUpdate` | riêng | 1 | 0 | 0 | — | 1 | VaccinationExam (1) |
| `api/HisVaccination/ChangeMedicine` | riêng | 2 | 0 | 0 | — | 2 | RegisterVaccination (1), Vaccination (1) |
| `api/HisVaccination/Delete` | riêng | 3 | 0 | 0 | — | 3 | RegisterVaccination (1), Vaccination (1), VaccinationExam (1) |
| `api/HisVaccination/Get` | riêng | 3 | 0 | 0 | — | 3 | RegisterV3 (1), TrackImmunizationHistoryInfor (1), VaccinationExam (1) |
| `api/HisVaccination/GetView` | riêng | 10 | 0 | 0 | — | 6 | VaccinationExam (3), MedicineVaccinBill (2), Vaccination (2), HisPatient (1), RegisterVaccination (1), TrackImmunizationHistoryInfor (1) |
| `api/HisVaccination/Process` | riêng | 1 | 0 | 0 | — | 1 | Vaccination (1) |
| `api/HisVaccination/UnReact` | riêng | 1 | 0 | 0 | — | 1 | Vaccination (1) |
| `api/HisVaccination/UpdateReactInfo` | riêng | 1 | 0 | 0 | — | 1 | Vaccination (1) |
| `api/HisVaccinationExam/Appointment` | riêng | 1 | 0 | 0 | — | 1 | VaccinationExam (1) |
| `api/HisVaccinationExam/CancelFinish` | riêng | 1 | 0 | 0 | — | 1 | VaccinationExam (1) |
| `api/HisVaccinationExam/Delete` | riêng | 1 | 0 | 0 | — | 1 | VaccinationExamList (1) |
| `api/HisVaccinationExam/Finish` | riêng | 1 | 0 | 0 | — | 1 | VaccinationExam (1) |
| `api/HisVaccinationExam/Get` | riêng | 2 | 1 | 0 | — | 3 | CallPatientExam (1), CallPatientVer7 (1), UpdateVaccinationExam (1) |
| `api/HisVaccinationExam/GetView` | riêng | 5 | 0 | 0 | — | 4 | VaccinationExam (2), RegisterV3 (1), TrackImmunizationHistoryInfor (1), VaccinationExamList (1) |
| `api/HisVaccinationExam/Register` | riêng | 1 | 0 | 0 | — | 1 | RegisterVaccination (1) |
| `api/HisVaccinationExam/Treat` | riêng | 1 | 0 | 0 | — | 1 | VaccinationExam (1) |
| `api/HisVaccinationExam/UpdateSdo` | riêng | 1 | 0 | 0 | — | 1 | UpdateVaccinationExam (1) |
| `api/HisVaccinationReact/Get` | riêng | 1 | 0 | 0 | — | 1 | Vaccination (1) |
| `api/HisVaccinationResult/Get` | riêng | 2 | 0 | 0 | — | 2 | RegisterVaccination (1), Vaccination (1) |
| `api/HisVaccinationVrpl/Get` | riêng | 1 | 0 | 0 | — | 1 | Vaccination (1) |
| `api/HisVaccinationVrty/Get` | riêng | 1 | 0 | 0 | — | 1 | Vaccination (1) |
| `api/HisVaccineType/Changelock` | riêng | 0 | 2 | 0 | — | 1 | HisVaccineType (2) |
| `api/HisVaccineType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisVaccineType (1) |
| `api/HisVaccineType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisVaccineType (1) |
| `api/HisVaccineType/Get` | riêng | 2 | 1 | 3 | `HIS_VACCINE_TYPE` | 4 | EnterKskInfomantionQD831 (2), EnterKskInfomantionVer2 (2), HisVaccineType (1), VaccinationExam (1) |
| `api/HisVaccineType/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisVaccineType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisVaccineType (1) |
| `api/HisVaccReactPlace/Get` | riêng | 1 | 0 | 0 | — | 1 | Vaccination (1) |
| `api/HisVaccReactType/Get` | riêng | 1 | 0 | 0 | — | 1 | Vaccination (1) |
| `api/HisVaexVaer/Get` | riêng | 2 | 0 | 0 | — | 1 | VaccinationExam (2) |
| `api/HisVitaminA/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | VitaminAList (2) |
| `api/HisVitaminA/Delete` | riêng | 1 | 0 | 0 | — | 1 | VitaminAList (1) |
| `api/HisVitaminA/GetView` | riêng | 7 | 0 | 0 | — | 4 | RegisterV3 (2), VitaminA (2), VitaminAList (2), HisPatient (1) |
| `api/HisVitaminA/Update` | riêng | 1 | 0 | 0 | — | 1 | VitaminA (1) |
| `api/HisWarningFeeCfg/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | EstablishHisWarningFEECFG (2) |
| `api/HisWarningFeeCfg/Create` | riêng | 0 | 1 | 0 | — | 1 | EstablishHisWarningFEECFG (1) |
| `api/HisWarningFeeCfg/Delete` | riêng | 0 | 1 | 0 | — | 1 | EstablishHisWarningFEECFG (1) |
| `api/HisWarningFeeCfg/Get` | riêng | 0 | 2 | 2 | `HIS_WARNING_FEE_CFG` | 3 | EstablishHisWarningFEECFG (2), FeeHospitalWarning (1), Library.AlertWarningFee (1) |
| `api/HisWarningFeeCfg/Update` | riêng | 0 | 1 | 0 | — | 1 | EstablishHisWarningFEECFG (1) |
| `api/HisWelfareType/Get` | suy từ cache | 0 | 0 | 1 | `HIS_WELFARE_TYPE` | 1 | HisMedicalAssessment (1) |
| `api/HisWorkingShift/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisWorkingShift (2) |
| `api/HisWorkingShift/Create` | riêng | 0 | 1 | 0 | — | 1 | HisWorkingShift (1) |
| `api/HisWorkingShift/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisWorkingShift (1) |
| `api/HisWorkingShift/Get` | riêng | 2 | 1 | 8 | `HIS_WORKING_SHIFT` | 9 | AccountBook (2), SessionInfo (2), ChooseRoom (1), ExecuteRoom (1), HIS.UC.FormType (1), HisAccountBookListImport (1), HisWorkingShift (1), ReportAll (1), TransactionInfoEdit (1) |
| `api/HisWorkingShift/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisWorkingShift/Update` | riêng | 0 | 1 | 0 | — | 1 | HisWorkingShift (1) |
| `api/HisWorkPlace/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisWorkPlace (2) |
| `api/HisWorkPlace/Create` | chung | 0 | 1 | 0 | — | 1 | HisWorkPlace (1) |
| `api/HisWorkPlace/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisWorkPlace (1) |
| `api/HisWorkPlace/Get` | chung | 8 | 3 | 48 | `HIS_WORK_PLACE` | 31 | HIS.UC.PlusInfo (5), ImportBlood (4), PregnancyRest (4), HIS.UC.UCPatientRaw (3), MedicineSaleBill (3), PatientInfo (3), PatientUpdate (3), Register (3), BloodList (2), CallPatientTypeAlter (2), HIS.Desktop.Print (2), HisWorkPlace (2), KskInfomantionOfficials (2), Library.TreatmentEndTypeExt (2), LocalCacheManager (2), TransactionBill (2), CreatePatientList (1), EnterKskInfomantion (1), HIS.Desktop (1), HIS.UC.FormType (1), HIS.UC.Sick (1), HIS.UC.TreatmentFinish (1), HIS.UC.WorkPlace (1), KskContract (1), Library.PrintPatientUpdate (1), Library.PrintServiceReq (1), Patient (1), RegisterV2 (1), ReportAll (1), TransactionBillTwoInOne (1), TreatmentFinish (1) |
| `api/HisWorkPlace/Update` | riêng | 0 | 1 | 0 | — | 1 | HisWorkPlace (1) |
| `api/hoadon/chuyendoihoadon` | riêng | 0 | 1 | 0 | — | 1 | Inventec.Common.ElectronicBillMoit (1) |
| `api/hoadon/xuathoadon` | riêng | 0 | 1 | 0 | — | 1 | Inventec.Common.ElectronicBillMoit (1) |
| `api/HoSoTongHop7980/GuiHoSoTongHop01BH` | riêng | 2 | 0 | 0 | — | 2 | BhxhApiSend (1), XMLViewer130 (1) |
| `api/HSDCTT12/GuiHoSoDieuChinh09BH` | riêng | 0 | 2 | 0 | — | 1 | HisImportXmlAdjust (2) |
| `api/HtcExpense/ChangeLock` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HtcExpense/Create` | chung | 1 | 1 | 0 | — | 2 | ExpenseCreate (1), ExpenseList (1) |
| `api/HtcExpense/Delete` | chung | 0 | 1 | 0 | — | 1 | ExpenseList (1) |
| `api/HtcExpense/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HtcExpense/GetSdoByPeriod` | riêng | 1 | 0 | 0 | — | 1 | ExpenseByPeriod (1) |
| `api/HtcExpense/GetView` | chung | 0 | 1 | 0 | — | 1 | ExpenseList (1) |
| `api/HtcExpense/Update` | chung | 0 | 1 | 0 | — | 1 | ExpenseList (1) |
| `api/HtcExpenseType/Create` | chung | 2 | 0 | 0 | — | 1 | ExpenseTypeList (2) |
| `api/HtcExpenseType/Delete` | riêng | 1 | 0 | 0 | — | 1 | ExpenseTypeList (1) |
| `api/HtcExpenseType/Get` | chung | 1 | 3 | 11 | `HTC_EXPENSE_TYPE` | 4 | ExpenseList (7), ExpenseCreate (3), LocalCacheManager (3), ExpenseTypeList (2) |
| `api/HtcExpenseType/Update` | chung | 2 | 0 | 0 | — | 1 | ExpenseTypeList (2) |
| `api/HtcPeriod/AllocationIndrectFee` | chung | 1 | 0 | 0 | — | 1 | AllocationIndrectFee (1) |
| `api/HtcPeriod/ChangeLock` | chung | 0 | 1 | 0 | — | 1 | PeriodList (1) |
| `api/HtcPeriod/Create` | chung | 0 | 1 | 0 | — | 1 | PeriodList (1) |
| `api/HtcPeriod/Delete` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HtcPeriod/Get` | chung | 1 | 0 | 30 | `HTC_PERIOD` | 8 | ExpenseList (8), PeriodDepartmentList (7), ExpenseCreate (5), ExpenseByPeriod (4), RevenueList (4), LocalCacheManager (1), PeriodList (1), RevenueDeleteByPeriod (1) |
| `api/HtcPeriod/GetPrevious` | riêng | 1 | 0 | 0 | — | 1 | RepartitionRatioCreate (1) |
| `api/HtcPeriod/Update` | chung | 0 | 1 | 0 | — | 1 | PeriodList (1) |
| `api/HtcPeriodDepartment/ChangeLock` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HtcPeriodDepartment/Create` | chung | 0 | 1 | 0 | — | 1 | PeriodDepartmentList (1) |
| `api/HtcPeriodDepartment/Delete` | chung | 0 | 1 | 0 | — | 1 | PeriodDepartmentList (1) |
| `api/HtcPeriodDepartment/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HtcPeriodDepartment/GetView` | chung | 0 | 1 | 0 | — | 1 | PeriodDepartmentList (1) |
| `api/HtcPeriodDepartment/Update` | chung | 0 | 1 | 0 | — | 1 | PeriodDepartmentList (1) |
| `api/HtcRepartitionRatio/CreateList` | riêng | 1 | 0 | 0 | — | 1 | RepartitionRatioCreate (1) |
| `api/HtcRepartitionRatio/GetView` | riêng | 2 | 0 | 0 | — | 1 | RepartitionRatioCreate (2) |
| `api/HtcRepartitionRatio/UpdateList` | riêng | 1 | 0 | 0 | — | 1 | RepartitionRatioCreate (1) |
| `api/HtcRepartitionType/Get` | riêng | 1 | 0 | 0 | — | 1 | RepartitionRatioCreate (1) |
| `api/HtcRevenue/ChangeLock` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HtcRevenue/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HtcRevenue/CreateT` | chung | 0 | 1 | 0 | — | 1 | ImportRevenue (1) |
| `api/HtcRevenue/Delete` | chung | 1 | 0 | 0 | — | 1 | RevenueList (1) |
| `api/HtcRevenue/DeleteByPeriod` | riêng | 1 | 0 | 0 | — | 1 | RevenueDeleteByPeriod (1) |
| `api/HtcRevenue/Get` | chung | 0 | 1 | 0 | — | 1 | RevenueList (1) |
| `api/HtcRevenue/Update` | chung | 1 | 0 | 0 | — | 1 | RevenueList (1) |
| `api/Import/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/Import/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/Import/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/Import/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/Import/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/Invoice68/inHoadon` | riêng | 0 | 1 | 0 | — | 1 | Library.ElectronicBill (1) |
| `api/Invoice68/SaveListHoadon78` | riêng | 0 | 1 | 0 | — | 1 | Library.ElectronicBill (1) |
| `api/Invoice68/SignInvoiceCertFile68` | riêng | 0 | 1 | 0 | — | 1 | Library.ElectronicBill (1) |
| `api/Invoice68/uploadCanceledInv` | riêng | 0 | 1 | 0 | — | 1 | Library.ElectronicBill (1) |
| `api/InvoiceApi78/PrintInvoice` | riêng | 1 | 0 | 0 | — | 1 | Library.ElectronicBill (1) |
| `api/InvoiceApi78/SaveV2` | riêng | 2 | 0 | 0 | — | 1 | Library.ElectronicBill (2) |
| `api/InvoiceApi78/Sign` | riêng | 1 | 0 | 0 | — | 1 | Library.ElectronicBill (1) |
| `api/InvoiceApi78/ThayTheSaveSign` | riêng | 1 | 0 | 0 | — | 1 | Library.ElectronicBill (1) |
| `api/LisAntibiotic/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | LisAntibiotic (2) |
| `api/LisAntibiotic/Create` | riêng | 0 | 1 | 0 | — | 1 | LisAntibiotic (1) |
| `api/LisAntibiotic/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportLisAntibiotic (1) |
| `api/LisAntibiotic/Delete` | riêng | 0 | 1 | 0 | — | 1 | LisAntibiotic (1) |
| `api/LisAntibiotic/Get` | riêng | 6 | 3 | 6 | `LIS_ANTIBIOTIC` | 6 | LisAntibiotic (6), ReturnMicrobiologicalResults (4), LisBacAntibiotic (2), HisImportLisAntibiotic (1), HisImportLisBacAntibiotic (1), LIS.Desktop.Plugins.LisAntibioticRange (1) |
| `api/LisAntibiotic/Update` | riêng | 0 | 1 | 0 | — | 1 | LisAntibiotic (1) |
| `api/LisAntibioticRange/ChangeLock` | riêng | 3 | 0 | 0 | — | 1 | LIS.Desktop.Plugins.LisAntibioticRange (3) |
| `api/LisAntibioticRange/Create` | riêng | 1 | 0 | 0 | — | 1 | LIS.Desktop.Plugins.LisAntibioticRange (1) |
| `api/LisAntibioticRange/Delete` | riêng | 1 | 0 | 0 | — | 1 | LIS.Desktop.Plugins.LisAntibioticRange (1) |
| `api/LisAntibioticRange/Get` | riêng | 1 | 0 | 0 | — | 1 | ReturnMicrobiologicalResults (1) |
| `api/LisAntibioticRange/GetView` | riêng | 1 | 0 | 0 | — | 1 | LIS.Desktop.Plugins.LisAntibioticRange (1) |
| `api/LisAntibioticRange/Update` | riêng | 1 | 0 | 0 | — | 1 | LIS.Desktop.Plugins.LisAntibioticRange (1) |
| `api/LisBacAntibiotic/CreateList` | riêng | 3 | 0 | 0 | — | 2 | LisBacAntibiotic (2), HisImportLisBacAntibiotic (1) |
| `api/LisBacAntibiotic/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | LisBacAntibiotic (2) |
| `api/LisBacAntibiotic/Get` | riêng | 5 | 0 | 1 | `LIS_BAC_ANTIBIOTIC` | 4 | LIS.Desktop.Plugins.LisAntibioticRange (2), LisBacAntibiotic (2), HisImportLisBacAntibiotic (1), ReturnMicrobiologicalResults (1) |
| `api/LisBacAntibiotic/UpdateList` | riêng | 2 | 0 | 0 | — | 1 | LisBacAntibiotic (2) |
| `api/LisBacterium/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | LIS.Desktop.Plugins.LisBacteriumFamily (2) |
| `api/LisBacterium/Create` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisBacteriumFamily (1) |
| `api/LisBacterium/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportLisBacterium (1) |
| `api/LisBacterium/Delete` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisBacteriumFamily (1) |
| `api/LisBacterium/Get` | riêng | 7 | 1 | 3 | `LIS_BACTERIUM` | 6 | LisBacAntibiotic (4), ReturnMicrobiologicalResults (3), HisImportLisBacAntibiotic (1), HisImportLisBacterium (1), LIS.Desktop.Plugins.LisAntibioticRange (1), LIS.Desktop.Plugins.LisBacteriumFamily (1) |
| `api/LisBacterium/Update` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisBacteriumFamily (1) |
| `api/LisBacteriumFamily/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | LIS.Desktop.Plugins.LisBacteriumFamily (2) |
| `api/LisBacteriumFamily/Create` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisBacteriumFamily (1) |
| `api/LisBacteriumFamily/Delete` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisBacteriumFamily (1) |
| `api/LisBacteriumFamily/Get` | riêng | 1 | 1 | 5 | `LIS_BACTERIUM_FAMILY` | 4 | LIS.Desktop.Plugins.LisBacteriumFamily (4), HisImportLisBacterium (1), LisBacAntibiotic (1), ReturnMicrobiologicalResults (1) |
| `api/LisBacteriumFamily/Update` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisBacteriumFamily (1) |
| `api/LisConfig/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | LisConfig (2) |
| `api/LisConfig/Create` | riêng | 1 | 0 | 0 | — | 1 | LisConfig (1) |
| `api/LisConfig/Delete` | riêng | 1 | 0 | 0 | — | 1 | LisConfig (1) |
| `api/LisConfig/Get` | riêng | 5 | 1 | 0 | — | 3 | LisConfig (4), HIS.Desktop.LocalStorage.LisConfig (1), SampleCollectionRoom (1) |
| `api/LisConfig/ResetAll` | chung | 0 | 2 | 0 | — | 2 | HIS.Desktop (1), LisConfig (1) |
| `api/LisConfig/Update` | riêng | 2 | 0 | 0 | — | 1 | LisConfig (2) |
| `api/LisDeliveryNote/CreateSDO` | riêng | 1 | 0 | 0 | — | 1 | LisDeliveryNoteCreateUpdate (1) |
| `api/LisDeliveryNote/Delete` | riêng | 1 | 0 | 0 | — | 1 | LisDeliveryNoteList (1) |
| `api/LisDeliveryNote/Get` | riêng | 2 | 0 | 0 | — | 2 | LisDeliveryNoteCreateUpdate (1), LisSampleAggregation (1) |
| `api/LisDeliveryNote/GetView` | riêng | 1 | 0 | 0 | — | 1 | LisDeliveryNoteList (1) |
| `api/LisDeliveryNote/UpdateSDO` | riêng | 1 | 0 | 0 | — | 1 | LisDeliveryNoteCreateUpdate (1) |
| `api/LisMachine/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | LisMachine (2) |
| `api/LisMachine/Create` | riêng | 0 | 1 | 0 | — | 1 | LisMachine (1) |
| `api/LisMachine/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportMachine (1) |
| `api/LisMachine/Delete` | riêng | 0 | 1 | 0 | — | 1 | LisMachine (1) |
| `api/LisMachine/Get` | riêng | 9 | 3 | 4 | `LIS_MACHINE` | 11 | LisMachine (3), ReturnMicrobiologicalResults (3), LisMachineIndex (2), ConnectionTest (1), HIS.UC.MachineIndex (1), HisImportMachineIndex (1), HisImportTestIndexMap (1), LIS.Desktop.Plugins.LisMachineResult (1), ListTestIndexMap (1), SampleCollectionRoom (1), SereServTeinBacterium (1) |
| `api/LisMachine/GetView` | riêng | 1 | 0 | 0 | — | 1 | HisImportMachine (1) |
| `api/LisMachine/Update` | riêng | 0 | 1 | 0 | — | 1 | LisMachine (1) |
| `api/LisMachineIndex/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | LisMachineIndex (2) |
| `api/LisMachineIndex/Create` | riêng | 0 | 1 | 0 | — | 1 | LisMachineIndex (1) |
| `api/LisMachineIndex/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportMachineIndex (1) |
| `api/LisMachineIndex/Delete` | riêng | 0 | 1 | 0 | — | 1 | LisMachineIndex (1) |
| `api/LisMachineIndex/Get` | riêng | 3 | 3 | 0 | — | 4 | LisMachineIndex (3), HisImportMachineIndex (1), HisImportTestIndexMap (1), ListTestIndexMap (1) |
| `api/LisMachineIndex/Update` | riêng | 0 | 1 | 0 | — | 1 | LisMachineIndex (1) |
| `api/LisMachineIndexResult/GetView` | riêng | 2 | 0 | 0 | — | 2 | ConnectionTest (1), LIS.Desktop.Plugins.LisMachineResult (1) |
| `api/LisMachineResult/GetView` | riêng | 2 | 0 | 0 | — | 2 | ConnectionTest (1), LIS.Desktop.Plugins.LisMachineResult (1) |
| `api/LisMachineResult/ReturnResult` | riêng | 1 | 0 | 0 | — | 1 | LIS.Desktop.Plugins.LisMachineResult (1) |
| `api/LisMachineResult/UpdateBarcode` | riêng | 1 | 0 | 0 | — | 1 | LIS.Desktop.Plugins.LisMachineResult (1) |
| `api/LisMachineType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | LisMachineType (2) |
| `api/LisMachineType/Create` | riêng | 0 | 1 | 0 | — | 1 | LisMachineType (1) |
| `api/LisMachineType/Delete` | riêng | 0 | 1 | 0 | — | 1 | LisMachineType (1) |
| `api/LisMachineType/Get` | riêng | 0 | 3 | 0 | — | 1 | LisMachineType (3) |
| `api/LisMachineType/Update` | riêng | 0 | 1 | 0 | — | 1 | LisMachineType (1) |
| `api/LisPatientCondition/Changelock` | riêng | 0 | 2 | 0 | — | 1 | LIS.Desktop.Plugins.LisPatientCondition (2) |
| `api/LisPatientCondition/Create` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisPatientCondition (1) |
| `api/LisPatientCondition/Delete` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisPatientCondition (1) |
| `api/LisPatientCondition/Get` | riêng | 3 | 1 | 0 | — | 4 | LIS.Desktop.Plugins.LisPatientCondition (1), LIS.Desktop.Plugins.SampleInfo (1), ReturnMicrobiologicalResults (1), SereServTeinBacterium (1) |
| `api/LisPatientCondition/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/LisPatientCondition/Update` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisPatientCondition (1) |
| `api/LisResult/Delete` | riêng | 7 | 0 | 0 | — | 2 | ReturnMicrobiologicalResults (6), ExecuteRoomPartialKXN (1) |
| `api/LisResult/Get` | riêng | 1 | 0 | 0 | — | 1 | ContentSubclinical (1) |
| `api/LisResult/GetView` | riêng | 17 | 0 | 0 | — | 12 | ConnectionTest (3), ExecuteRoomPartialKXN (2), LIS.Desktop.Plugins.LisSampleList (2), LIS.Desktop.Plugins.TestHistory (2), KskContractTestResultPrint (1), LisWellPlate (1), ReturnMicrobiologicalResults (1), SampleCollectionRoom (1), SereServTein (1), SereServTeinBacterium (1), ServiceReqList (1), TestServiceExecute (1) |
| `api/LisResult/Update` | riêng | 1 | 0 | 0 | — | 1 | ExecuteRoomPartialKXN (1) |
| `api/LisSample/Aggregate` | riêng | 2 | 0 | 0 | — | 1 | LisSampleAggregation (2) |
| `api/LisSample/Approve` | riêng | 4 | 1 | 0 | — | 3 | ConnectionTest (2), ReturnMicrobiologicalResults (2), LisDeliveryNoteDetail (1) |
| `api/LisSample/ApproveList` | riêng | 0 | 1 | 0 | — | 1 | LisDeliveryNoteDetail (1) |
| `api/LisSample/ApproveResult` | riêng | 4 | 0 | 0 | — | 2 | ConnectionTest (2), ReturnMicrobiologicalResults (2) |
| `api/LisSample/BacteriumResult` | riêng | 1 | 0 | 0 | — | 1 | ReturnMicrobiologicalResults (1) |
| `api/LisSample/BarcodeCreate` | riêng | 1 | 0 | 0 | — | 1 | ConnectionTest (1) |
| `api/LisSample/Condition` | riêng | 2 | 0 | 0 | — | 2 | ConnectionTest (1), ReturnMicrobiologicalResults (1) |
| `api/LisSample/Create` | riêng | 1 | 0 | 0 | — | 1 | SampleRoomPartialKXN (1) |
| `api/LisSample/CreateResearch` | riêng | 1 | 0 | 0 | — | 1 | LIS.Desktop.Plugins.LisSample (1) |
| `api/LisSample/Delete` | riêng | 4 | 0 | 0 | — | 4 | ExecuteRoomPartialKXN (1), LisDeliveryNoteCreateUpdate (1), LisSampleAggregation (1), SampleRoomPartialKXN (1) |
| `api/LisSample/Get` | riêng | 12 | 0 | 1 | `LIS_SAMPLE` | 10 | LisSampleAggregation (3), ConnectionTest (2), ContentSubclinical (1), ExecuteRoomPartialKXN (1), LIS.Desktop.Plugins.LisSample (1), LisSampleUpdate (1), LisWellPlate (1), ReturnMicrobiologicalResults (1), SampleCollectionRoom (1), SampleRoomPartialKXN (1) |
| `api/LisSample/GetAggregationView` | riêng | 1 | 0 | 0 | — | 1 | LisSampleAggregation (1) |
| `api/LisSample/GetByBarcodeLatest` | riêng | 2 | 0 | 0 | — | 2 | ConnectionTest (1), ReturnMicrobiologicalResults (1) |
| `api/LisSample/GetView` | riêng | 24 | 4 | 0 | — | 18 | ConnectionTest (4), CallPatientSample (2), LIS.Desktop.Plugins.SampleInfo (2), LisDeliveryNoteCreateUpdate (2), SampleCollectionRoom (2), ServiceReqList (2), TestConnectDeviceSample (2), KskContractTestResultPrint (1), Library.PrintServiceReq (1), LIS.Desktop.Plugins.LisSample (1), LIS.Desktop.Plugins.SampleWarning (1), LIS.Desktop.Plugins.TestHistory (1), LisDeliveryNoteDetail (1), ReturnMicrobiologicalResults (1), SereServTein (1), SereServTeinBacterium (1), TestServiceExecute (1), TreatmentList (1) |
| `api/LisSample/GetView1` | riêng | 1 | 0 | 0 | — | 1 | LIS.Desktop.Plugins.LisSampleList (1) |
| `api/LisSample/GetView2` | riêng | 1 | 0 | 0 | — | 1 | ReturnMicrobiologicalResults (1) |
| `api/LisSample/Print` | riêng | 1 | 0 | 0 | — | 1 | ConnectionTest (1) |
| `api/LisSample/PutTray` | riêng | 2 | 0 | 0 | — | 1 | LisSampleAggregation (2) |
| `api/LisSample/Reject` | riêng | 2 | 1 | 0 | — | 3 | ConnectionTest (1), LisDeliveryNoteDetail (1), ReturnMicrobiologicalResults (1) |
| `api/LisSample/RejectList` | riêng | 0 | 1 | 0 | — | 1 | LisDeliveryNoteDetail (1) |
| `api/LisSample/RemoveTray` | riêng | 1 | 0 | 0 | — | 1 | LisSampleAggregation (1) |
| `api/LisSample/ReturnResult` | riêng | 4 | 0 | 0 | — | 3 | ConnectionTest (2), ExecuteRoomPartialKXN (1), ReturnMicrobiologicalResults (1) |
| `api/LisSample/Sample` | riêng | 16 | 0 | 0 | — | 4 | SampleCollectionRoom (8), ReturnMicrobiologicalResults (4), ConnectionTest (3), LIS.Desktop.Plugins.SampleInfo (1) |
| `api/LisSample/SampleList` | riêng | 1 | 0 | 0 | — | 1 | LIS.Desktop.Plugins.SampleInfo (1) |
| `api/LisSample/SyncEmr` | riêng | 1 | 0 | 0 | — | 1 | ConnectionTest (1) |
| `api/LisSample/UnApprove` | riêng | 2 | 1 | 0 | — | 3 | ConnectionTest (1), LisDeliveryNoteDetail (1), ReturnMicrobiologicalResults (1) |
| `api/LisSample/UnapproveResult` | riêng | 2 | 0 | 0 | — | 2 | ConnectionTest (1), ReturnMicrobiologicalResults (1) |
| `api/LisSample/UnReject` | riêng | 0 | 1 | 0 | — | 1 | LisDeliveryNoteDetail (1) |
| `api/LisSample/Unsample` | riêng | 3 | 0 | 0 | — | 3 | ConnectionTest (1), ReturnMicrobiologicalResults (1), SampleCollectionRoom (1) |
| `api/LisSample/Update` | riêng | 12 | 0 | 0 | — | 3 | ConnectionTest (7), ExecuteRoomPartialKXN (3), ReturnMicrobiologicalResults (2) |
| `api/LisSample/UpdateAggregate` | riêng | 1 | 0 | 0 | — | 1 | LisSampleAggregation (1) |
| `api/LisSample/UpdateBarcode` | riêng | 3 | 0 | 0 | — | 3 | ConnectionTest (1), ReturnMicrobiologicalResults (1), SampleCollectionRoom (1) |
| `api/LisSample/UpdateBarcodeTime` | riêng | 3 | 0 | 0 | — | 3 | ConnectionTest (1), ReturnMicrobiologicalResults (1), SampleCollectionRoom (1) |
| `api/LisSample/UpdateInfo` | riêng | 1 | 0 | 0 | — | 1 | LisSampleUpdate (1) |
| `api/LisSample/UpdateNumOrder` | riêng | 2 | 0 | 0 | — | 2 | ConnectionTest (1), ReturnMicrobiologicalResults (1) |
| `api/LisSample/UpdateResult` | riêng | 7 | 0 | 0 | — | 2 | ConnectionTest (6), LisWellPlate (1) |
| `api/LisSample/UpdateResultList` | riêng | 1 | 0 | 0 | — | 1 | LisWellPlate (1) |
| `api/LisSample/UpdateStt` | riêng | 5 | 0 | 0 | — | 5 | ConnectionTest (1), ExecuteRoomPartialKXN (1), ReturnMicrobiologicalResults (1), SampleCollectionRoom (1), SampleRoomPartialKXN (1) |
| `api/LisSampleCondition/ChangeLock` | riêng | 0 | 4 | 0 | — | 2 | LIS.Desktop.Plugins.LisSampleCondition (2), LisSampleCondition (2) |
| `api/LisSampleCondition/Create` | riêng | 0 | 2 | 0 | — | 2 | LIS.Desktop.Plugins.LisSampleCondition (1), LisSampleCondition (1) |
| `api/LisSampleCondition/Delete` | riêng | 0 | 2 | 0 | — | 2 | LIS.Desktop.Plugins.LisSampleCondition (1), LisSampleCondition (1) |
| `api/LisSampleCondition/Get` | riêng | 2 | 4 | 0 | — | 4 | LIS.Desktop.Plugins.LisSampleCondition (2), LisSampleCondition (2), ConnectionTest (1), ReturnMicrobiologicalResults (1) |
| `api/LisSampleCondition/Update` | riêng | 0 | 2 | 0 | — | 2 | LIS.Desktop.Plugins.LisSampleCondition (1), LisSampleCondition (1) |
| `api/LisSampleService/ApproveResult` | riêng | 0 | 1 | 0 | — | 1 | ConnectionTest (1) |
| `api/LisSampleService/BacteriumCulture` | riêng | 3 | 0 | 0 | — | 1 | ReturnMicrobiologicalResults (3) |
| `api/LisSampleService/Get` | riêng | 3 | 3 | 0 | — | 5 | ConnectionTest (2), ContentSubclinical (1), ExecuteRoomPartialKXN (1), MPS.Processor.Mps000096 (1), MPS.Processor.Mps000517 (1) |
| `api/LisSampleService/get` | riêng | 2 | 0 | 0 | — | 2 | ReturnMicrobiologicalResults (1), SampleCollectionRoom (1) |
| `api/LisSampleService/GetView` | riêng | 7 | 0 | 0 | — | 4 | ReturnMicrobiologicalResults (3), ConnectionTest (2), LIS.Desktop.Plugins.SampleInfo (1), SereServTeinBacterium (1) |
| `api/LisSampleService/ReturnResult` | riêng | 3 | 0 | 0 | — | 3 | ConnectionTest (1), ReturnMicrobiologicalResults (1), SampleCollectionRoom (1) |
| `api/LisSampleService/UnapproveResult` | riêng | 0 | 1 | 0 | — | 1 | ConnectionTest (1) |
| `api/LisSampleService/Unrunning` | riêng | 1 | 0 | 0 | — | 1 | ConnectionTest (1) |
| `api/LisSampleService/UnrunningList` | riêng | 1 | 0 | 0 | — | 1 | ConnectionTest (1) |
| `api/LisSampleService/UpdateMachine` | riêng | 3 | 0 | 0 | — | 2 | ConnectionTest (2), ReturnMicrobiologicalResults (1) |
| `api/LisSampleService/UpdateNoExecute` | riêng | 5 | 0 | 0 | — | 2 | ConnectionTest (3), ReturnMicrobiologicalResults (2) |
| `api/LisSampleService/UpdateRetest` | riêng | 1 | 0 | 0 | — | 1 | ConnectionTest (1) |
| `api/LisSampleService/UpdateServiceResult` | riêng | 1 | 0 | 0 | — | 1 | ConnectionTest (1) |
| `api/LisSampleStt/Get` | chung | 0 | 0 | 3 | `LIS_SAMPLE_STT` | 2 | LocalCacheManager (2), SampleRoomPartialKXN (1) |
| `api/LisSampleType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | LIS.Desktop.Plugins.LisSampleType (2) |
| `api/LisSampleType/Create` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisSampleType (1) |
| `api/LisSampleType/Delete` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisSampleType (1) |
| `api/LisSampleType/Get` | riêng | 3 | 3 | 12 | `LIS_SAMPLE_TYPE` | 9 | ConnectionTest (6), LIS.Desktop.Plugins.LisSampleType (3), LIS.Desktop.Plugins.SampleInfo (2), SereServTein (2), HisService (1), LIS.Desktop.Plugins.LisSample (1), LisDeliveryNoteCreateUpdate (1), LisSampleUpdate (1), MPS.Processor.Mps000026 (1) |
| `api/LisSampleType/Update` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisSampleType (1) |
| `api/LisServiceResult/Get` | suy từ cache | 0 | 0 | 4 | `LIS_SERVICE_RESULT` | 3 | ConnectionTest (2), LIS.Desktop.Plugins.LisSampleList (1), LisWellPlate (1) |
| `api/LisTechnique/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | LIS.Desktop.Plugins.LisTechniques (2) |
| `api/LisTechnique/Create` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisTechniques (1) |
| `api/LisTechnique/Delete` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisTechniques (1) |
| `api/LisTechnique/Get` | riêng | 1 | 1 | 2 | `LIS_TECHNIQUE` | 3 | LIS.Desktop.Plugins.LisTechniques (2), LIS.Desktop.Plugins.LisAntibioticRange (1), ReturnMicrobiologicalResults (1) |
| `api/LisTechnique/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/LisTechnique/Update` | riêng | 0 | 1 | 0 | — | 1 | LIS.Desktop.Plugins.LisTechniques (1) |
| `api/LisTestIndexMap/CreateList` | riêng | 3 | 0 | 0 | — | 2 | ListTestIndexMap (2), HisImportTestIndexMap (1) |
| `api/LisTestIndexMap/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | ListTestIndexMap (2) |
| `api/LisTestIndexMap/Get` | riêng | 1 | 0 | 0 | — | 1 | ListTestIndexMap (1) |
| `api/LisTestIndexMap/GetView` | riêng | 3 | 0 | 3 | `V_LIS_TEST_INDEX_MAP` | 4 | ConnectionTest (2), ListTestIndexMap (2), HisImportTestIndexMap (1), LIS.Desktop.Plugins.LisMachineResult (1) |
| `api/LisTray/GetMaxTrayNumber` | riêng | 1 | 0 | 0 | — | 1 | LisSampleAggregation (1) |
| `api/LisWellPlate/CreateSdo` | riêng | 1 | 0 | 0 | — | 1 | LisWellPlate (1) |
| `api/LisWellPlate/Delete` | riêng | 1 | 0 | 0 | — | 1 | LisWellPlate (1) |
| `api/LisWellPlate/FinishPutting` | riêng | 1 | 0 | 0 | — | 1 | LisWellPlate (1) |
| `api/LisWellPlate/FinishResulting` | riêng | 2 | 0 | 0 | — | 1 | LisWellPlate (2) |
| `api/LisWellPlate/GetView` | riêng | 1 | 0 | 0 | — | 1 | LisWellPlate (1) |
| `api/LisWellPlate/UnfinishPutting` | riêng | 1 | 0 | 0 | — | 1 | LisWellPlate (1) |
| `api/LisWellPlate/UnfinishResulting` | riêng | 1 | 0 | 0 | — | 1 | LisWellPlate (1) |
| `api/LisWellPlate/UpdateSdo` | riêng | 1 | 0 | 0 | — | 1 | LisWellPlate (1) |
| `api/LisWellPlateDetail/GetView` | riêng | 2 | 0 | 0 | — | 1 | LisWellPlate (2) |
| `api/LisWellPlateDetail/Set` | riêng | 1 | 0 | 0 | — | 1 | LisWellPlate (1) |
| `api/LisWellPlateType/Get` | suy từ cache | 0 | 0 | 1 | `LIS_WELL_PLATE_TYPE` | 1 | LisWellPlate (1) |
| `api/MchAbortion/Get` | riêng | 2 | 0 | 0 | — | 1 | MchTreatmentExamService (2) |
| `api/MchAntenatalVisit/Get` | riêng | 2 | 0 | 0 | — | 1 | MchTreatmentExamService (2) |
| `api/MchBirthInfo/Get` | riêng | 2 | 0 | 0 | — | 1 | MchTreatmentExamService (2) |
| `api/MchChild/Get` | riêng | 2 | 0 | 0 | — | 1 | MchTreatmentExamService (2) |
| `api/MchContraception/Get` | riêng | 2 | 0 | 0 | — | 1 | MchTreatmentExamService (2) |
| `api/MchExamService/CreateBySdo` | riêng | 1 | 0 | 0 | — | 1 | MchTreatmentExamService (1) |
| `api/MchExamService/Delete` | riêng | 1 | 0 | 0 | — | 1 | MchExamServiceList (1) |
| `api/MchExamService/GetSyncStatusByTreatmentCodes` | riêng | 2 | 0 | 0 | — | 2 | BedRoomPartial (1), ExecuteRoom (1) |
| `api/MchExamService/GetView` | riêng | 2 | 0 | 0 | — | 2 | MchExamServiceList (1), MchTreatmentExamService (1) |
| `api/MchExamService/SyncData` | riêng | 1 | 0 | 0 | — | 1 | MchExamServiceList (1) |
| `api/MchExamService/UpdateBySdo` | riêng | 1 | 0 | 0 | — | 1 | MchTreatmentExamService (1) |
| `api/MchLicense/Check` | riêng | 1 | 0 | 0 | — | 1 | MchTreatmentExamService (1) |
| `api/MchPatient/Get` | riêng | 1 | 0 | 0 | — | 1 | MchTreatmentExamService (1) |
| `api/MchScreening/Get` | riêng | 2 | 0 | 0 | — | 1 | MchTreatmentExamService (2) |
| `api/MchTreatment/Get` | riêng | 1 | 0 | 0 | — | 1 | MchTreatmentExamService (1) |
| `api/MrsReport/Create` | chung | 4 | 4 | 0 | — | 6 | PeriodList (3), AccountBook (1), Inventec.UC.CreateReport (1), ReportAll (1), ReportCreate (1), ReportTypeList (1) |
| `api/MrsReport/CreateReq` | chung | 0 | 2 | 0 | — | 2 | ReportAll (1), SAR.Desktop.Plugins.SarReportTest (1) |
| `api/MrsReport/GetDynamicFilterConfig` | riêng | 2 | 0 | 0 | — | 1 | His.UC.CreateReport (2) |
| `api/MrsReport/GetFile` | riêng | 1 | 0 | 0 | — | 1 | Inventec.UC.CreateReport (1) |
| `api/MrsReport/GetInput` | riêng | 0 | 1 | 0 | — | 1 | HIS.UC.FormType (1) |
| `api/MrsReport/Refresh` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/PacImage/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/PacImage/Result` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/PacImage/UnResult` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/PacImage/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/platform/data` | riêng | 1 | 5 | 0 | — | 1 | KskSyncList (6) |
| `api/publish/getInvoicePdf` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/publish/importAndIssueInvoice` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/publish/importInvoice` | riêng | 0 | 1 | 0 | — | 1 | Inventec.Common.EBillSoftDreams (1) |
| `api/QcsQuery/Create` | riêng | 1 | 0 | 0 | — | 1 | QCS.Desktop.Plugins.QcsQuery (1) |
| `api/QcsQuery/Delete` | riêng | 1 | 0 | 0 | — | 1 | QCS.Desktop.Plugins.QcsQuery (1) |
| `api/QcsQuery/Get` | riêng | 3 | 0 | 0 | — | 1 | QCS.Desktop.Plugins.QcsQuery (3) |
| `api/QcsQuery/Update` | riêng | 1 | 0 | 0 | — | 1 | QCS.Desktop.Plugins.QcsQuery (1) |
| `api/QcsQueryLog/Delete` | riêng | 1 | 0 | 0 | — | 1 | QCS.Desktop.Plugins.QcsQuery (1) |
| `api/QcsQueryLog/ExeStringCmd` | riêng | 2 | 0 | 0 | — | 1 | QCS.Desktop.Plugins.QcsQuery (2) |
| `api/QcsQueryLog/Get` | riêng | 1 | 0 | 0 | — | 1 | QCS.Desktop.Plugins.QcsQuery (1) |
| `api/RdCache/TruncateCommune` | riêng | 1 | 0 | 0 | — | 1 | HIS.Desktop.LocalStorage.BackendData (1) |
| `api/RdCache/TruncateDistrict` | riêng | 1 | 0 | 0 | — | 1 | HIS.Desktop.LocalStorage.BackendData (1) |
| `api/RdCache/TruncateEthnic` | riêng | 1 | 0 | 0 | — | 1 | HIS.Desktop.LocalStorage.BackendData (1) |
| `api/RdCache/TruncateNational` | riêng | 1 | 0 | 0 | — | 1 | HIS.Desktop.LocalStorage.BackendData (1) |
| `api/RdCache/TruncateProvince` | riêng | 1 | 0 | 0 | — | 1 | HIS.Desktop.LocalStorage.BackendData (1) |
| `api/SarForm/Get` | riêng | 7 | 0 | 0 | — | 4 | Library.FormOtherTreatment (4), Library.FormOtherSereServ (1), Library.FormOtherSereServPttt (1), Library.FormOtherServiceReq (1) |
| `api/SarFormField/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SAR.Desktop.Plugins.SarFormField (2) |
| `api/SarFormField/Create` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarFormField (1) |
| `api/SarFormField/Delete` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarFormField (1) |
| `api/SarFormField/Get` | chung | 1 | 3 | 12 | `SAR_FORM_FIELD` | 7 | ReportAll (3), SAR.Desktop.Plugins.SarFormField (3), SAR.Desktop.Plugins.SarRetyFofi (3), ReportCreate (2), ReportTypeList (2), SAR.Desktop.Plugins.SarImportRetyFofi (2), LocalCacheManager (1) |
| `api/SarFormField/Update` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarFormField (1) |
| `api/SarFormType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SAR.Desktop.Plugins.SarFormType (2) |
| `api/SarFormType/Create` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarFormType (1) |
| `api/SarFormType/Delete` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarFormType (1) |
| `api/SarFormType/Get` | riêng | 2 | 3 | 6 | `SAR_FORM_TYPE` | 8 | Library.FormOtherTreatment (3), SAR.Desktop.Plugins.SarFormType (2), HIS.UC.FormType (1), HisFormTypeCfgData (1), Library.FormOtherSereServ (1), Library.FormOtherSereServPttt (1), Library.FormOtherServiceReq (1), ReportAll (1) |
| `api/SarFormType/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/SarFormType/Update` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarFormType (1) |
| `api/SarPaperSize/Get` | riêng | 1 | 0 | 0 | — | 1 | Inventec.UC.CreateReport (1) |
| `api/SarPrint/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SAR.Desktop.Plugins.SarPrint (2) |
| `api/SarPrint/Create` | chung | 0 | 6 | 0 | — | 4 | ServiceExecute (2), TestServiceExecute (2), Inventec.Common.WordContent (1), SAR.Desktop.Plugins.SarPrint (1) |
| `api/SarPrint/Delete` | riêng | 1 | 1 | 0 | — | 2 | FormAttachedToRoom (1), SAR.Desktop.Plugins.SarPrint (1) |
| `api/SarPrint/Get` | chung | 4 | 13 | 0 | — | 15 | SAR.Desktop.Plugins.SarPrint (3), AnalyzeMedicalImage (1), ContentSubclinical (1), FormAttachedToRoom (1), Inventec.Common.WordContent (1), OtherFormAssService (1), OtherFormAssServiceReq (1), OtherFormAssTreatment (1), SAR.Desktop.Plugins.SarPrintList (1), SereServTein (1), SereServTeinBacterium (1), ServiceExecute (1), ServiceReqList (1), ServiceReqResultView (1), TestServiceExecute (1) |
| `api/SarPrint/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/SarPrint/Update` | chung | 0 | 9 | 0 | — | 6 | ServiceExecute (3), TestServiceExecute (2), ContentSubclinical (1), Inventec.Common.WordContent (1), SAR.Desktop.Plugins.SarPrint (1), ServiceReqResultView (1) |
| `api/SarPrintLog/Create` | riêng | 2 | 0 | 0 | — | 1 | MPS.ProcessorBase (2) |
| `api/SarPrintLog/Delete` | riêng | 1 | 0 | 0 | — | 1 | Inventec.Desktop.Plugins.PrintLog (1) |
| `api/SarPrintLog/Get` | riêng | 4 | 0 | 0 | — | 2 | Inventec.Desktop.Plugins.PrintLog (3), MPS.ProcessorBase (1) |
| `api/SarPrintTemplate/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/SarPrintTemplate/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/SarPrintType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SAR.Desktop.Plugins.SarPrintType (2) |
| `api/SarPrintType/Create` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarPrintType (1) |
| `api/SarPrintType/Delete` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarPrintType (1) |
| `api/SarPrintType/Get` | chung | 3 | 4 | 108 | `SAR_PRINT_TYPE` | 46 | Library.PrintOtherForm (21), Library.PrintBordereau (20), TransactionBill (9), LocalCacheManager (4), SAR.Desktop.Plugins.SarPrintType (4), AssignService (3), AssignServiceTest (3), AssignServiceTestMulti (3), HIS.Desktop (3), ServiceReqList (3), AssignBed (2), AssignNutrition (2), AssignPrescriptionCLS (2), AssignPrescriptionPK (2), CareCreate (2), EstablishButtonPrint (2), AdjustmentTransaction (1), AnticipateCreate (1), AnticipateUpdate (1), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), BidCreate (1), BidDetail (1), Bordereau (1), ConfigPrinter (1), ConnectionTest (1), DepositServiceKiosk (1), DispenseDetail (1), ExaminationReqEdit (1), HisCareSum (1), HisTreatmentRecordChecking (1), Inventec.Common.WordContent (1), Library.EmrGenerate (1), Library.OtherForm (1), OtherForms (1), PublicMedicineGeneral (1), RationSumPrint (1), RepayService (1), ReturnMicrobiologicalResults (1), ServiceExecute (1), ServiceReqResultView (1), ServiceReqSessionDetail (1), TransactionBillTwoInOne (1), TransactionDebt (1), TransactionDebtCollect (1), TransactionList (1) |
| `api/SarPrintType/Update` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarPrintType (1) |
| `api/SarPrintTypeCfg/ChangeLockByControl` | riêng | 0 | 2 | 0 | — | 1 | EstablishButtonPrint (2) |
| `api/SarPrintTypeCfg/CreateList` | riêng | 0 | 2 | 0 | — | 1 | EstablishButtonPrint (2) |
| `api/SarPrintTypeCfg/DeleteList` | riêng | 0 | 2 | 0 | — | 1 | EstablishButtonPrint (2) |
| `api/SarPrintTypeCfg/Get` | riêng | 1 | 2 | 7 | `SAR_PRINT_TYPE_CFG` | 2 | EstablishButtonPrint (9), HIS.Desktop.LocalStorage.ConfigPrintType (1) |
| `api/SarPrintTypeCfg/UpdateList` | riêng | 0 | 1 | 0 | — | 1 | EstablishButtonPrint (1) |
| `api/SarReport/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SAR.Desktop.Plugins.SarReport (2) |
| `api/SarReport/Create` | chung | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarReport (1) |
| `api/SarReport/Delete` | riêng | 2 | 1 | 0 | — | 3 | Inventec.UC.CreateReport (1), Inventec.UC.ListReports (1), SAR.Desktop.Plugins.SarReport (1) |
| `api/SarReport/Get` | riêng | 1 | 2 | 0 | — | 2 | SAR.Desktop.Plugins.SarReport (2), ReportAll (1) |
| `api/SarReport/GetView` | riêng | 2 | 4 | 0 | — | 4 | SAR.Desktop.Plugins.SarReportTest (3), Inventec.UC.CreateReport (1), Inventec.UC.ListReports (1), SAR.Desktop.Plugins.SarReport (1) |
| `api/SarReport/Lock` | riêng | 2 | 0 | 0 | — | 2 | Inventec.UC.CreateReport (1), Inventec.UC.ListReports (1) |
| `api/SarReport/Public` | riêng | 2 | 0 | 0 | — | 2 | Inventec.UC.CreateReport (1), Inventec.UC.ListReports (1) |
| `api/SarReport/Send` | riêng | 2 | 0 | 0 | — | 2 | Inventec.UC.CreateReport (1), Inventec.UC.ListReports (1) |
| `api/SarReport/Update` | riêng | 1 | 1 | 0 | — | 2 | Inventec.UC.ListReports (1), SAR.Desktop.Plugins.SarReport (1) |
| `api/SarReport/UpdateNameDescription` | riêng | 2 | 0 | 0 | — | 2 | Inventec.UC.CreateReport (1), Inventec.UC.ListReports (1) |
| `api/SarReportCalendar/Create` | riêng | 1 | 0 | 0 | — | 1 | Inventec.UC.ScheduleReport (1) |
| `api/SarReportStt/Get` | chung | 2 | 0 | 1 | `SAR_REPORT_STT` | 3 | Inventec.UC.CreateReport (1), Inventec.UC.ListReports (1), LocalCacheManager (1) |
| `api/SarReportTemplate/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SAR.Desktop.Plugins.SarReportTemplate (2) |
| `api/SarReportTemplate/Create` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarReportTemplate (1) |
| `api/SarReportTemplate/CreateList` | riêng | 1 | 0 | 0 | — | 1 | SAR.Desktop.Plugins.SarImportReportTemplate (1) |
| `api/SarReportTemplate/Delete` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarReportTemplate (1) |
| `api/SarReportTemplate/Get` | chung | 4 | 3 | 4 | `SAR_REPORT_TEMPLATE` | 9 | ReportAll (2), SAR.Desktop.Plugins.SarReportTemplate (2), AccountBook (1), Inventec.UC.CreateReport (1), LocalCacheManager (1), ReportCreate (1), ReportTypeList (1), SAR.Desktop.Plugins.SarImportFileReportTemplate (1), SAR.Desktop.Plugins.SarImportReportTemplate (1) |
| `api/SarReportTemplate/GetView` | riêng | 0 | 2 | 0 | — | 1 | SAR.Desktop.Plugins.SarReportTemplate (2) |
| `api/SarReportTemplate/Update` | riêng | 0 | 3 | 0 | — | 1 | SAR.Desktop.Plugins.SarReportTemplate (3) |
| `api/SarReportTemplate/UpdateList` | riêng | 1 | 0 | 0 | — | 1 | SAR.Desktop.Plugins.SarImportFileReportTemplate (1) |
| `api/SarReportType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SAR.Desktop.Plugins.SarReportType (2) |
| `api/SarReportType/Create` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarReportType (1) |
| `api/SarReportType/Delete` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarReportType (1) |
| `api/SarReportType/Get` | chung | 11 | 6 | 12 | `SAR_REPORT_TYPE` | 16 | ReportTypeList (4), ReportAll (3), SAR.Desktop.Plugins.SarReportTemplate (3), SAR.Desktop.Plugins.SarReportType (3), ReportCreate (2), SAR.Desktop.Plugins.SarImportRetyFofi (2), SAR.Desktop.Plugins.SarRetyFofi (2), SarUserReportTypeList (2), AccountBook (1), HIS.UC.FormType (1), HisImportServiceRetyCat (1), HisReportTypeCat (1), Inventec.UC.CreateReport (1), LocalCacheManager (1), SAR.Desktop.Plugins.SarImportReportTemplate (1), SarUserReportTypeImport (1) |
| `api/SarReportType/MakeFromStore` | riêng | 1 | 0 | 0 | — | 1 | OpensourceHisStoreReportDetail (1) |
| `api/SarReportType/Update` | riêng | 0 | 2 | 0 | — | 1 | SAR.Desktop.Plugins.SarReportType (2) |
| `api/SarReportTypeGroup/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SAR.Desktop.Plugins.SarReportTypeGroup (2) |
| `api/SarReportTypeGroup/Create` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarReportTypeGroup (1) |
| `api/SarReportTypeGroup/Delete` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarReportTypeGroup (1) |
| `api/SarReportTypeGroup/Get` | riêng | 3 | 2 | 0 | — | 4 | SAR.Desktop.Plugins.SarReportTypeGroup (2), ReportAll (1), SAR.Desktop.Plugins.SarReportType (1), SarUserReportTypeList (1) |
| `api/SarReportTypeGroup/Update` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarReportTypeGroup (1) |
| `api/SarRetyFofi/ChangeLock` | riêng | 0 | 4 | 0 | — | 1 | SAR.Desktop.Plugins.SarRetyFofi (4) |
| `api/SarRetyFofi/Create` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarRetyFofi (1) |
| `api/SarRetyFofi/CreateList` | riêng | 1 | 0 | 0 | — | 1 | SAR.Desktop.Plugins.SarImportRetyFofi (1) |
| `api/SarRetyFofi/Delete` | riêng | 0 | 3 | 0 | — | 1 | SAR.Desktop.Plugins.SarRetyFofi (3) |
| `api/SarRetyFofi/Get` | chung | 1 | 7 | 0 | — | 3 | SAR.Desktop.Plugins.SarRetyFofi (5), SAR.Desktop.Plugins.SarRetyFofiCommon (2), SAR.Desktop.Plugins.SarImportRetyFofi (1) |
| `api/SarRetyFofi/GetView` | chung | 2 | 4 | 3 | `V_SAR_RETY_FOFI` | 5 | SAR.Desktop.Plugins.SarRetyFofi (5), LocalCacheManager (1), ReportAll (1), ReportCreate (1), ReportTypeList (1) |
| `api/SarRetyFofi/Update` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarRetyFofi (1) |
| `api/SarRetyFofi/UpdateList` | riêng | 0 | 1 | 0 | — | 1 | SAR.Desktop.Plugins.SarRetyFofi (1) |
| `api/SarUserReportType/CopyByReportType` | riêng | 1 | 0 | 0 | — | 1 | SarUserReportTypeList (1) |
| `api/SarUserReportType/CopyByUser` | riêng | 1 | 0 | 0 | — | 1 | SarUserReportTypeList (1) |
| `api/SarUserReportType/CreateList` | riêng | 3 | 0 | 0 | — | 2 | SarUserReportTypeList (2), SarUserReportTypeImport (1) |
| `api/SarUserReportType/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | SarUserReportTypeList (2) |
| `api/SarUserReportType/Get` | riêng | 4 | 0 | 1 | `SAR_USER_REPORT_TYPE` | 3 | SarUserReportTypeImport (2), SarUserReportTypeList (2), ReportTypeList (1) |
| `api/SarUserReportType/GetView` | riêng | 1 | 0 | 0 | — | 1 | ReportAll (1) |
| `api/ScnAccidentHurt/Create` | riêng | 1 | 0 | 0 | — | 1 | ScnAccidentHurt (1) |
| `api/ScnAccidentHurt/Get` | riêng | 1 | 0 | 0 | — | 1 | ScnAccidentHurt (1) |
| `api/ScnAccidentHurt/Update` | riêng | 1 | 0 | 0 | — | 1 | ScnAccidentHurt (1) |
| `api/ScnAllergic/Create` | riêng | 0 | 1 | 0 | — | 1 | ScnAllergic (1) |
| `api/ScnAllergic/Delete` | riêng | 0 | 1 | 0 | — | 1 | ScnAllergic (1) |
| `api/ScnAllergic/Get` | riêng | 1 | 1 | 0 | — | 2 | ScnAllergic (1), ScnPersonalHealth (1) |
| `api/ScnAllergic/GetView` | riêng | 1 | 1 | 0 | — | 2 | ScnAllergic (1), TreatmentList (1) |
| `api/ScnAllergic/Update` | riêng | 0 | 1 | 0 | — | 1 | ScnAllergic (1) |
| `api/ScnAllergicType/Get` | riêng | 2 | 0 | 0 | — | 2 | ScnAllergic (1), TreatmentList (1) |
| `api/ScnBorn/Get` | riêng | 1 | 0 | 0 | — | 1 | ScnPersonalHealth (1) |
| `api/ScnDeath/Create` | riêng | 1 | 0 | 0 | — | 1 | ScnDeath (1) |
| `api/ScnDeath/Get` | riêng | 1 | 0 | 0 | — | 1 | ScnDeath (1) |
| `api/ScnDeath/Update` | riêng | 1 | 0 | 0 | — | 1 | ScnDeath (1) |
| `api/ScnDisability/Create` | riêng | 0 | 1 | 0 | — | 1 | ScnDisability (1) |
| `api/ScnDisability/Delete` | riêng | 0 | 1 | 0 | — | 1 | ScnDisability (1) |
| `api/ScnDisability/Get` | riêng | 1 | 1 | 0 | — | 2 | ScnDisability (1), ScnPersonalHealth (1) |
| `api/ScnDisability/GetView` | riêng | 1 | 1 | 0 | — | 2 | ScnDisability (1), TreatmentList (1) |
| `api/ScnDisability/Update` | riêng | 0 | 1 | 0 | — | 1 | ScnDisability (1) |
| `api/ScnDisabilityType/Get` | riêng | 1 | 0 | 0 | — | 1 | ScnDisability (1) |
| `api/ScnDisease/Create` | riêng | 0 | 1 | 0 | — | 1 | ScnDisease (1) |
| `api/ScnDisease/Delete` | riêng | 0 | 1 | 0 | — | 1 | ScnDisease (1) |
| `api/ScnDisease/Get` | riêng | 1 | 1 | 0 | — | 2 | ScnDisease (1), ScnPersonalHealth (1) |
| `api/ScnDisease/GetView` | riêng | 1 | 1 | 0 | — | 2 | ScnDisease (1), TreatmentList (1) |
| `api/ScnDisease/Update` | riêng | 0 | 1 | 0 | — | 1 | ScnDisease (1) |
| `api/ScnDiseaseType/Get` | riêng | 2 | 0 | 0 | — | 2 | ScnDisease (1), TreatmentList (1) |
| `api/ScnHealthRisk/Create` | riêng | 0 | 1 | 0 | — | 1 | ScnHealthRisk (1) |
| `api/ScnHealthRisk/Delete` | riêng | 0 | 1 | 0 | — | 1 | ScnHealthRisk (1) |
| `api/ScnHealthRisk/Get` | riêng | 1 | 1 | 0 | — | 2 | ScnHealthRisk (1), ScnPersonalHealth (1) |
| `api/ScnHealthRisk/GetView` | riêng | 1 | 1 | 0 | — | 2 | ScnHealthRisk (1), TreatmentList (1) |
| `api/ScnHealthRisk/Update` | riêng | 0 | 1 | 0 | — | 1 | ScnHealthRisk (1) |
| `api/ScnHealthRiskType/Get` | riêng | 1 | 0 | 0 | — | 1 | ScnHealthRisk (1) |
| `api/ScnNutrition/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SCN.Desktop.Plugins.ScnNutrition (2) |
| `api/ScnNutrition/Create` | riêng | 1 | 1 | 0 | — | 2 | SCN.Desktop.Plugins.ScnNutrition (1), ScnNutrition (1) |
| `api/ScnNutrition/Delete` | riêng | 1 | 1 | 0 | — | 2 | SCN.Desktop.Plugins.ScnNutrition (1), ScnNutrition (1) |
| `api/ScnNutrition/Get` | riêng | 5 | 0 | 0 | — | 3 | SCN.Desktop.Plugins.ScnNutrition (3), HisPatient (1), ScnNutrition (1) |
| `api/ScnNutrition/Update` | riêng | 1 | 1 | 0 | — | 2 | SCN.Desktop.Plugins.ScnNutrition (1), ScnNutrition (1) |
| `api/ScnPersonalHealth/Create` | riêng | 1 | 0 | 0 | — | 1 | ScnPersonalHealth (1) |
| `api/ScnReproduction/Get` | riêng | 1 | 0 | 0 | — | 1 | ScnPersonalHealth (1) |
| `api/ScnSurgery/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | ScnSurgery (2) |
| `api/ScnSurgery/Create` | riêng | 0 | 1 | 0 | — | 1 | ScnSurgery (1) |
| `api/ScnSurgery/Delete` | riêng | 0 | 1 | 0 | — | 1 | ScnSurgery (1) |
| `api/ScnSurgery/Get` | riêng | 2 | 3 | 0 | — | 3 | ScnSurgery (3), ScnPersonalHealth (1), TreatmentList (1) |
| `api/ScnSurgery/Update` | riêng | 0 | 1 | 0 | — | 1 | ScnSurgery (1) |
| `api/ScnVaccination/Create` | riêng | 0 | 1 | 0 | — | 1 | ScnVaccination (1) |
| `api/ScnVaccination/Delete` | riêng | 0 | 1 | 0 | — | 1 | ScnVaccination (1) |
| `api/ScnVaccination/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/ScnVaccination/GetView` | riêng | 0 | 1 | 0 | — | 1 | ScnVaccination (1) |
| `api/ScnVaccination/Update` | riêng | 0 | 1 | 0 | — | 1 | ScnVaccination (1) |
| `api/ScnVaccinationGroup/Get` | riêng | 1 | 0 | 0 | — | 1 | ScnVaccination (1) |
| `api/ScnVaccinationType/Get` | riêng | 1 | 0 | 0 | — | 1 | ScnVaccination (1) |
| `api/sdaCommune/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SDA.Desktop.Plugins.SdaCommune (2) |
| `api/sdaCommune/Create` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaCommune (1) |
| `api/sdaCommune/Delete` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaCommune (1) |
| `api/SdaCommune/Get` | chung | 1 | 0 | 12 | `SDA_COMMUNE` | 6 | ImportBlood (7), BloodList (2), HIS.UC.FormType (1), ImportRegisterByXml (1), LisDeliveryNoteCreateUpdate (1), ReportAll (1) |
| `api/sdaCommune/Get` | riêng | 0 | 3 | 0 | — | 1 | SDA.Desktop.Plugins.SdaCommune (3) |
| `api/SdaCommune/GetView` | chung | 3 | 0 | 162 | `CommuneADO`, `V_SDA_COMMUNE` | 25 | HIS.UC.AddressCombo (19), ImportBlood (13), HIS.UC.PlusInfo (12), LisSampleUpdate (11), MchTreatmentExamService (11), Register (11), ExpMestSaleCreate (9), HisBranch (9), BloodList (8), ContactDeclaration (8), HisMediOrg (8), ExpMestSaleCreateV2 (7), LocalCacheManager (7), PatientUpdate (6), HIS.Desktop.LocalStorage.BackendData (4), RegisterExamKiosk (4), CreatePatientList (3), HIS.Desktop (3), PatientInfo (3), RegisterV2 (3), InfantInformation (2), HIS.UC.UCPatientRaw (1), HisImportKsk (1), HisImportPatient (1), InfectiousDiseaseReport (1) |
| `api/SdaCommune/GetViewZip` | riêng | 1 | 0 | 106 | `V_SDA_COMMUNE` | 24 | HIS.UC.AddressCombo (15), HIS.UC.PlusInfo (12), MchTreatmentExamService (11), HisBranch (9), Register (9), HisMediOrg (8), PatientUpdate (6), ContactDeclaration (4), RegisterExamKiosk (4), CreatePatientList (3), HIS.Desktop.LocalStorage.BackendData (3), PatientInfo (3), RegisterV2 (3), BloodList (2), HIS.Desktop (2), ImportBlood (2), InfantInformation (2), LisSampleUpdate (2), LocalCacheManager (2), ExpMestSaleCreate (1), HIS.UC.UCPatientRaw (1), HisImportKsk (1), HisImportPatient (1), InfectiousDiseaseReport (1) |
| `api/sdaCommune/Update` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaCommune (1) |
| `api/SdaConfig/Get` | chung | 2 | 1 | 0 | — | 3 | Inventec.Common.LocalStorage.SdaConfig (1), Inventec.UC.CreateReport (1), TransDepartment (1) |
| `api/SdaConfigApp/ChangeLock` | riêng | 1 | 0 | 0 | — | 1 | SdaConfigApp (1) |
| `api/SdaConfigApp/Create` | riêng | 1 | 0 | 0 | — | 1 | SdaConfigApp (1) |
| `api/SdaConfigApp/Delete` | riêng | 1 | 0 | 0 | — | 1 | SdaConfigApp (1) |
| `api/SdaConfigApp/Get` | riêng | 12 | 0 | 0 | — | 11 | TrackingCreate (2), ConfigAppUser (1), HIS.Desktop.LocalStorage.ConfigApplication (1), HisCareSum (1), HisTrackingList (1), InfusionList (1), Library.PrintPatientUpdate (1), PatientUpdate (1), SarUserReportTypeList (1), SdaConfigApp (1), SdaConfigAppUser (1) |
| `api/SdaConfigApp/Update` | riêng | 1 | 0 | 0 | — | 1 | SdaConfigApp (1) |
| `api/SdaConfigAppUser/Create` | riêng | 5 | 0 | 0 | — | 5 | HisCareSum (1), HisTrackingList (1), InfusionList (1), PatientUpdate (1), TrackingCreate (1) |
| `api/SdaConfigAppUser/CreateList` | riêng | 7 | 0 | 0 | — | 3 | ConfigAppUser (4), SdaConfigAppUser (2), AssignService (1) |
| `api/SdaConfigAppUser/DeleteList` | riêng | 10 | 0 | 0 | — | 2 | SdaConfigAppUser (6), ConfigAppUser (4) |
| `api/SdaConfigAppUser/Get` | riêng | 12 | 0 | 0 | — | 10 | SdaConfigAppUser (2), TrackingCreate (2), ConfigAppUser (1), HIS.Desktop.LocalStorage.ConfigApplication (1), HisCareSum (1), HisTrackingList (1), InfusionList (1), Library.PrintPatientUpdate (1), PatientUpdate (1), SarUserReportTypeList (1) |
| `api/SdaConfigAppUser/GetView` | riêng | 1 | 0 | 0 | — | 1 | Library.ElectronicBill (1) |
| `api/SdaConfigAppUser/Update` | riêng | 5 | 0 | 0 | — | 5 | HisCareSum (1), HisTrackingList (1), InfusionList (1), PatientUpdate (1), TrackingCreate (1) |
| `api/SdaConfigAppUser/UpdateList` | riêng | 7 | 0 | 0 | — | 3 | ConfigAppUser (4), SdaConfigAppUser (2), AssignService (1) |
| `api/SdaCustomizeButton/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/SdaCustomizeButton/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/SdaCustomizeButton/CreateList` | riêng | 1 | 0 | 0 | — | 1 | ModuleButtonCustomiza (1) |
| `api/SdaCustomizeButton/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/SdaCustomizeButton/Get` | riêng | 1 | 2 | 0 | — | 2 | ModuleButtonCustomiza (2), HIS.Desktop.LocalStorage.ConfigCustomizaButton (1) |
| `api/SdaCustomizeButton/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/SdaCustomizeButton/UpdateList` | riêng | 2 | 0 | 0 | — | 1 | ModuleButtonCustomiza (2) |
| `api/SdaCustomizeUi/Get` | riêng | 1 | 0 | 0 | — | 1 | HIS.Desktop.LocalStorage.ConfigCustomizaButton (1) |
| `api/sdaDistrict/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SDA.Desktop.Plugins.SdaDistrict (2) |
| `api/sdaDistrict/Create` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaDistrict (1) |
| `api/sdaDistrict/Delete` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaDistrict (1) |
| `api/SdaDistrict/Get` | chung | 1 | 0 | 24 | `SDA_DISTRICT` | 9 | ImportBlood (15), BloodList (3), ContactDeclaration (1), HIS.UC.FormType (1), HisImportKsk (1), ImportRegisterByXml (1), LisDeliveryNoteCreateUpdate (1), ReportAll (1), SDA.Desktop.Plugins.SdaCommune (1) |
| `api/sdaDistrict/Get` | riêng | 0 | 3 | 0 | — | 1 | SDA.Desktop.Plugins.SdaDistrict (3) |
| `api/SdaDistrict/GetView` | chung | 3 | 0 | 213 | `CommuneADO`, `V_SDA_DISTRICT` | 23 | LisSampleUpdate (28), Register (23), HIS.UC.AddressCombo (19), ContactDeclaration (18), HIS.UC.PlusInfo (16), PatientUpdate (16), ImportBlood (11), PatientInfo (11), ExpMestSaleCreate (10), MchTreatmentExamService (9), BloodList (8), ExpMestSaleCreateV2 (7), LocalCacheManager (7), HisBranch (6), HisMediOrg (6), CreatePatientList (4), HIS.Desktop.LocalStorage.BackendData (4), RegisterExamKiosk (4), HIS.Desktop (3), RegisterV2 (3), HIS.UC.UCPatientRaw (1), HisImportPatient (1), InfantInformation (1) |
| `api/SdaDistrict/GetViewZip` | riêng | 1 | 0 | 157 | `V_SDA_DISTRICT` | 21 | Register (21), LisSampleUpdate (19), HIS.UC.PlusInfo (16), PatientUpdate (16), HIS.UC.AddressCombo (15), ContactDeclaration (14), PatientInfo (11), MchTreatmentExamService (9), HisBranch (6), HisMediOrg (6), CreatePatientList (4), RegisterExamKiosk (4), HIS.Desktop.LocalStorage.BackendData (3), RegisterV2 (3), BloodList (2), ExpMestSaleCreate (2), HIS.Desktop (2), LocalCacheManager (2), HIS.UC.UCPatientRaw (1), HisImportPatient (1), InfantInformation (1) |
| `api/sdaDistrict/Update` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaDistrict (1) |
| `api/sdaEthnic/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SDA.Desktop.Plugins.SdaEthnic (2) |
| `api/sdaEthnic/Create` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaEthnic (1) |
| `api/sdaEthnic/Delete` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaEthnic (1) |
| `api/SdaEthnic/Get` | chung | 3 | 0 | 55 | `SDA_ETHNIC` | 20 | HIS.UC.PlusInfo (7), HIS.UC.UCPatientRaw (7), Register (6), PatientInfo (5), PatientUpdate (5), RegisterExamKiosk (5), CreatePatientList (3), HIS.Desktop (3), InfantInformation (2), LocalCacheManager (2), MchTreatmentExamService (2), PregnancyRest (2), RegisterVaccination (2), EmpUser (1), HIS.UC.Sick (1), HisImportKsk (1), HisImportPatient (1), InfectiousDiseaseReport (1), Library.RegisterConfig (1), RegisterV2 (1) |
| `api/sdaEthnic/Get` | riêng | 0 | 3 | 0 | — | 1 | SDA.Desktop.Plugins.SdaEthnic (3) |
| `api/sdaEthnic/Update` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaEthnic (1) |
| `api/SdaEventLog/Create` | riêng | 17 | 2 | 0 | — | 19 | AppointmentInfo (1), BhxhApiSend (1), ConnectionTest (1), EmpUser (1), EmrDocument (1), ExamServiceReqExecute (1), HisAssignBlood (1), HisDeathInfo (1), InformationAllowGoHome (1), Inventec.UC.ChangePassword (1), Inventec.UC.Login (1), LisSampleUpdate (1), RegisterV2 (1), ReturnMicrobiologicalResults (1), TestConnectDeviceSample (1), TestDeviceSample (1), TreatmentFinish (1), UserInfo (1), XMLViewer130 (1) |
| `api/SdaEventLog/Get` | riêng | 2 | 0 | 0 | — | 1 | Inventec.UC.EventLogControl (2) |
| `api/SdaFeedback/Create` | riêng | 1 | 0 | 0 | — | 1 | Inventec.UC.Feedback (1) |
| `api/SdaGroup/Get` | chung | 1 | 2 | 5 | `SDA_GROUP` | 7 | HisDepartment (2), ACS.Desktop.Plugins.AcsUser (1), AcsUser (1), HisImportAcsUser (1), HisImportEmpUser (1), ImportDepartment (1), LocalCacheManager (1) |
| `api/sdaHideControl/ChangeLock` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/sdaHideControl/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/SdaHideControl/CreateList` | riêng | 1 | 0 | 0 | — | 1 | ModuleControlVisible (1) |
| `api/sdaHideControl/Delete` | chung | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaHideControl (1) |
| `api/SdaHideControl/DeleteList` | riêng | 1 | 0 | 0 | — | 1 | ModuleControlVisible (1) |
| `api/sdaHideControl/DeleteList` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaHideControl (1) |
| `api/SdaHideControl/Get` | riêng | 1 | 1 | 0 | — | 2 | HIS.Desktop.LocalStorage.ConfigHideControl (1), ModuleButtonCustomiza (1) |
| `api/sdaHideControl/Get` | chung | 2 | 4 | 0 | — | 4 | SDA.Desktop.Plugins.SdaHideControl (3), CallPatientTypeAlter (1), HIS.UC.UCPatientRaw (1), ModuleControlVisible (1) |
| `api/sdaHideControl/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/SdaLanguage/ChangeLock` | riêng | 0 | 4 | 0 | — | 2 | SDA.Desktop.Plugins.SdaLanguage (2), SdaLanguage (2) |
| `api/SdaLanguage/Create` | riêng | 0 | 2 | 0 | — | 2 | SDA.Desktop.Plugins.SdaLanguage (1), SdaLanguage (1) |
| `api/SdaLanguage/Delete` | riêng | 0 | 2 | 0 | — | 2 | SDA.Desktop.Plugins.SdaLanguage (1), SdaLanguage (1) |
| `api/SdaLanguage/Get` | chung | 2 | 7 | 0 | — | 5 | SdaLanguage (3), SDA.Desktop.Plugins.SdaLanguage (2), SdaTranslate (2), HIS.Desktop.LocalStorage.BackendData (1), Inventec.UC.Login (1) |
| `api/SdaLanguage/Update` | riêng | 0 | 2 | 0 | — | 2 | SDA.Desktop.Plugins.SdaLanguage (1), SdaLanguage (1) |
| `api/SdaLanguage/UpdateList` | riêng | 0 | 1 | 0 | — | 1 | SdaLanguage (1) |
| `api/SdaLicense/Create` | riêng | 2 | 0 | 0 | — | 1 | SdaLicense (2) |
| `api/SdaLicense/CreateList` | riêng | 1 | 0 | 0 | — | 1 | OpensourceHisStoreReportDetail (1) |
| `api/SdaLicense/Decode` | riêng | 2 | 0 | 0 | — | 1 | SdaLicense (2) |
| `api/SdaLicense/Delete` | riêng | 1 | 0 | 0 | — | 1 | SdaLicense (1) |
| `api/SdaLicense/Get` | riêng | 2 | 0 | 0 | — | 2 | HIS.Desktop (1), SdaLicense (1) |
| `api/SdaLicense/Update` | riêng | 2 | 0 | 0 | — | 1 | SdaLicense (2) |
| `api/SdaModuleButton/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/SdaModuleButtonUser/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/sdaModuleField/ChangeLock` | riêng | 0 | 6 | 0 | — | 3 | SDA.Desktop.Plugins.SdaField (2), SDA.Desktop.Plugins.SdaModuleField (2), SDA.Desktop.Plugins.SdaModuleFieldCode (2) |
| `api/sdaModuleField/Create` | riêng | 3 | 2 | 0 | — | 5 | SDA.Desktop.Plugins.SdaField (1), SDA.Desktop.Plugins.SdaField_code (1), SDA.Desktop.Plugins.SdaModuleField (1), SDA.Desktop.Plugins.SdaModuleFieldCode (1), SdaField (1) |
| `api/sdaModuleField/Delete` | riêng | 0 | 4 | 0 | — | 4 | SDA.Desktop.Plugins.SdaField (1), SDA.Desktop.Plugins.SdaModuleField (1), SDA.Desktop.Plugins.SdaModuleFieldCode (1), SdaField (1) |
| `api/SdaModuleField/Get` | chung | 5 | 0 | 1 | `SDA_MODULE_FIELD` | 4 | HIS.UC.PlusInfo (3), SDA.Desktop.Plugins.SdaField (1), SDA.Desktop.Plugins.SdaField_code (1), SdaField (1) |
| `api/sdaModuleField/Get` | riêng | 0 | 8 | 0 | — | 4 | SDA.Desktop.Plugins.SdaModuleField (3), SDA.Desktop.Plugins.SdaModuleFieldCode (3), SDA.Desktop.Plugins.SdaField (1), SdaField (1) |
| `api/SdaModuleField/Update` | riêng | 3 | 0 | 0 | — | 3 | SDA.Desktop.Plugins.SdaField (1), SDA.Desktop.Plugins.SdaField_code (1), SdaField (1) |
| `api/sdaModuleField/Update` | riêng | 3 | 2 | 0 | — | 5 | SDA.Desktop.Plugins.SdaField (1), SDA.Desktop.Plugins.SdaField_code (1), SDA.Desktop.Plugins.SdaModuleField (1), SDA.Desktop.Plugins.SdaModuleFieldCode (1), SdaField (1) |
| `api/sdaNational/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SDA.Desktop.Plugins.SdaNational (2) |
| `api/sdaNational/Create` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaNational (1) |
| `api/sdaNational/Delete` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaNational (1) |
| `api/SdaNational/Get` | chung | 5 | 0 | 91 | `SDA_NATIONAL` | 25 | ImpMestCreate (11), BidCreate (8), HIS.UC.PlusInfo (8), BidUpdate (7), HisMedicalContractCreate (7), ImportBlood (7), Register (6), PatientInfo (5), PatientUpdate (5), RegisterExamKiosk (4), CreatePatientList (3), HIS.Desktop (3), MedicineTypeCreate (3), BloodList (2), HIS.Desktop.LocalStorage.BackendData (2), HisImportKsk (2), Import (2), LocalCacheManager (2), MaterialTypeCreate (2), RegisterV2 (2), HIS.UC.FormType (1), HisImportMedicineType (1), HisImportPatient (1), Library.RegisterConfig (1), SDA.Desktop.Plugins.SdaProvince (1) |
| `api/sdaNational/Get` | riêng | 0 | 3 | 0 | — | 1 | SDA.Desktop.Plugins.SdaNational (3) |
| `api/sdaNational/Update` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaNational (1) |
| `api/SdaNotify/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SdaNotify (2) |
| `api/SdaNotify/Create` | riêng | 2 | 1 | 0 | — | 2 | DebateDiagnostic (2), SdaNotify (1) |
| `api/SdaNotify/Delete` | riêng | 0 | 1 | 0 | — | 1 | SdaNotify (1) |
| `api/SdaNotify/Get` | riêng | 3 | 3 | 0 | — | 2 | HIS.Desktop.Notify (3), SdaNotify (3) |
| `api/SdaNotify/NotifySeen` | riêng | 2 | 0 | 0 | — | 1 | HIS.Desktop.Notify (2) |
| `api/SdaNotify/Update` | riêng | 0 | 1 | 0 | — | 1 | SdaNotify (1) |
| `api/sdaProvince/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SDA.Desktop.Plugins.SdaProvince (2) |
| `api/sdaProvince/Create` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaProvince (1) |
| `api/sdaProvince/Delete` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaProvince (1) |
| `api/SdaProvince/Get` | chung | 1 | 0 | 33 | `SDA_PROVINCE` | 11 | ImportBlood (17), BloodList (6), ContactDeclaration (2), HisImportKsk (2), HIS.UC.FormType (1), ImportRegisterByXml (1), LisDeliveryNoteCreateUpdate (1), PatientInfo (1), ReportAll (1), SDA.Desktop.Plugins.SdaCommune (1), SDA.Desktop.Plugins.SdaDistrict (1) |
| `api/sdaProvince/Get` | riêng | 0 | 2 | 0 | — | 1 | SDA.Desktop.Plugins.SdaProvince (2) |
