# Phụ lục ma trận tham chiếu API — phần 1/7

> Phạm vi: 626 URI, từ `api/Account/Login` đến `api/HisCareLevel/Update` · Nguồn: toàn bộ tệp mã nguồn trong repo · Mức xác minh: Sinh tự động từ nguồn ngày 29/10/2026; chỉ tính tệp được biên dịch

Đây là phụ lục dữ liệu của [15-api-call-matrix.md](15-api-call-matrix.md). Ý nghĩa các cột, cách tra và cách sinh lại xem ở file đó. Sắp theo URI, không phân biệt hoa thường.

## Danh sách

| URI | Danh mục | Chuỗi | Hằng | Cache | Kiểu cache | Số module | Module (số chỗ) |
|---|---|---|---|---|---|---|---|
| `api/Account/Login` | riêng | 1 | 1 | 0 | — | 1 | Library.ElectronicBill (2) |
| `api/AcsApplication/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | ACS.Desktop.Plugins.AcsApplication (2) |
| `api/AcsApplication/Create` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsApplication (1) |
| `api/AcsApplication/Delete` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsApplication (1) |
| `api/AcsApplication/Get` | riêng | 3 | 2 | 11 | `ACS_APPLICATION` | 8 | HIS.Desktop.ModuleExt (6), HIS.Desktop.Utility (3), ACS.Desktop.Plugins.AcsApplication (2), ACS.Desktop.Plugins.AcsApplicationRole (1), ACS.Desktop.Plugins.AcsControl (1), EstablishButtonPrint (1), SdaLicense (1), VVA.Desktop.Plugins.VvaVoiceCommand (1) |
| `api/AcsApplication/Update` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsApplication (1) |
| `api/AcsApplicationRole/CreateList` | riêng | 2 | 0 | 0 | — | 1 | ACS.Desktop.Plugins.AcsApplicationRole (2) |
| `api/AcsApplicationRole/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | ACS.Desktop.Plugins.AcsApplicationRole (2) |
| `api/AcsApplicationRole/Get` | riêng | 1 | 0 | 0 | — | 1 | ACS.Desktop.Plugins.AcsApplicationRole (1) |
| `api/AcsControl/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | ACS.Desktop.Plugins.AcsControl (2) |
| `api/AcsControl/Create` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsControl (1) |
| `api/AcsControl/Delete` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsControl (1) |
| `api/AcsControl/Get` | riêng | 1 | 2 | 3 | `ACS_CONTROL` | 4 | ACS.Desktop.Plugins.AcsControl (2), TreatmentList (2), ACS.Desktop.Plugins.AcsControlRole (1), TransactionList (1) |
| `api/AcsControl/Update` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsControl (1) |
| `api/AcsControlRole/CreateList` | riêng | 2 | 0 | 0 | — | 1 | ACS.Desktop.Plugins.AcsControlRole (2) |
| `api/AcsControlRole/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | ACS.Desktop.Plugins.AcsControlRole (2) |
| `api/AcsControlRole/Get` | riêng | 3 | 0 | 0 | — | 3 | ACS.Desktop.Plugins.AcsControlRole (1), TransactionList (1), TreatmentList (1) |
| `api/AcsModule/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | ACS.Desktop.Plugins.AcsModule (2) |
| `api/AcsModule/Create` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsModule (1) |
| `api/AcsModule/Delete` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsModule (1) |
| `api/AcsModule/Get` | riêng | 5 | 4 | 2 | `ACS_MODULE` | 7 | ACS.Desktop.Plugins.AcsModule (3), EstablishButtonPrint (2), ModuleButtonCustomiza (2), HisExecuteRoom (1), HisReceptionRoom (1), RoomTypeModule (1), VVA.Desktop.Plugins.VvaVoiceCommand (1) |
| `api/AcsModule/GetView` | riêng | 5 | 0 | 0 | — | 5 | ACS.Desktop.Plugins.AcsModuleRole (1), HisTutorial (1), SDA.Desktop.Plugins.SdaHideControl (1), SDA.Desktop.Plugins.SdaModuleField (1), SDA.Desktop.Plugins.SdaModuleFieldCode (1) |
| `api/AcsModule/Update` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsModule (1) |
| `api/AcsModuleGroup/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | ACS.Desktop.Plugins.AcsModuleGroup (2) |
| `api/AcsModuleGroup/Create` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsModuleGroup (1) |
| `api/AcsModuleGroup/Delete` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsModuleGroup (1) |
| `api/AcsModuleGroup/Get` | chung | 2 | 3 | 1 | `ACS_MODULE_GROUP` | 5 | ACS.Desktop.Plugins.AcsModuleGroup (2), ACS.Desktop.Plugins.AcsModule (1), HIS.Desktop (1), HisExecuteRoom (1), HisReceptionRoom (1) |
| `api/AcsModuleGroup/Update` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsModuleGroup (1) |
| `api/AcsModuleRole/CreateList` | riêng | 2 | 0 | 0 | — | 1 | ACS.Desktop.Plugins.AcsModuleRole (2) |
| `api/AcsModuleRole/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | ACS.Desktop.Plugins.AcsModuleRole (2) |
| `api/AcsModuleRole/Get` | riêng | 1 | 0 | 0 | — | 1 | ACS.Desktop.Plugins.AcsModuleRole (1) |
| `api/AcsRole/ChangeLock` | riêng | 0 | 4 | 0 | — | 2 | ACS.Desktop.Plugins.AcsRole (2), ACS.Desktop.Plugins.AcsRoleBase (2) |
| `api/AcsRole/Create` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsRole (1) |
| `api/AcsRole/Delete` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsRole (1) |
| `api/AcsRole/Get` | riêng | 5 | 4 | 0 | — | 7 | ACS.Desktop.Plugins.AcsRole (2), ACS.Desktop.Plugins.AcsRoleBase (2), ACS.Desktop.Plugins.AcsApplicationRole (1), ACS.Desktop.Plugins.AcsControlRole (1), ACS.Desktop.Plugins.AcsModuleRole (1), ACS.Desktop.Plugins.ImportAcsRoleUser (1), HisConfigGroup (1) |
| `api/AcsRole/Update` | riêng | 0 | 1 | 0 | — | 1 | ACS.Desktop.Plugins.AcsRole (1) |
| `api/AcsRoleBase/CreateList` | riêng | 1 | 0 | 0 | — | 1 | ACS.Desktop.Plugins.AcsRoleBase (1) |
| `api/AcsRoleBase/DeleteList` | riêng | 1 | 0 | 0 | — | 1 | ACS.Desktop.Plugins.AcsRoleBase (1) |
| `api/AcsRoleBase/Get` | riêng | 1 | 0 | 0 | — | 1 | ACS.Desktop.Plugins.AcsRoleBase (1) |
| `api/AcsRoleUser/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AcsRoleUser/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AcsRoleUser/CreateList` | riêng | 1 | 0 | 0 | — | 1 | ACS.Desktop.Plugins.ImportAcsRoleUser (1) |
| `api/AcsRoleUser/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AcsRoleUser/Get` | riêng | 4 | 1 | 0 | — | 4 | ACS.Desktop.Plugins.AcsRoleUser (2), ACS.Desktop.Plugins.ImportAcsRoleUser (1), TransactionList (1), TreatmentList (1) |
| `api/AcsRoleUser/GetForTree` | riêng | 0 | 4 | 0 | — | 4 | ACS.Desktop.Plugins.AcsUser (1), AcsUser (1), EmpUser (1), HisUserEditableData (1) |
| `api/AcsRoleUser/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AcsRoleUser/UpdateWithRole` | riêng | 0 | 4 | 0 | — | 4 | ACS.Desktop.Plugins.AcsUser (1), AcsUser (1), EmpUser (1), HisUserEditableData (1) |
| `api/AcsToken/Authorize` | chung | 0 | 13 | 0 | — | 12 | HIS.Desktop (2), AggrExpMestDetail (1), ConnectionTest (1), EMR.Desktop.Plugins.EmrTreatmentList (1), EmrDocument (1), ExpMestViewDetail (1), HisTreatmentRecordChecking (1), ImpMestLookup (1), ImpMestViewDetail (1), ReturnMicrobiologicalResults (1), TransactionList (1), TreatmentLog (1) |
| `api/AcsUser/ChangeLock` | riêng | 0 | 4 | 0 | — | 2 | ACS.Desktop.Plugins.AcsUser (2), AcsUser (2) |
| `api/AcsUser/CopyRole` | riêng | 2 | 0 | 0 | — | 2 | ACS.Desktop.Plugins.AcsUser (1), AcsUser (1) |
| `api/AcsUser/Create` | riêng | 0 | 7 | 0 | — | 3 | EmpUser (5), ACS.Desktop.Plugins.AcsUser (1), AcsUser (1) |
| `api/AcsUser/CreateList` | riêng | 2 | 0 | 0 | — | 2 | ACS.Desktop.Plugins.AcsUserImport (1), HisImportAcsUser (1) |
| `api/AcsUser/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AcsUser/Get` | chung | 32 | 20 | 420 | `ACS_USER` | 129 | Library.PrintPrescription (23), ServiceReqUpdateInstruction (22), AssignService (20), SurgServiceReqExecute (12), TranPatiDocumentInfo (10), ApprovalSurgery (9), ImpMestCreate (9), ImpMestPay (9), ServiceExecute (9), AssignNoneMediService (8), AssignPaan (8), EnterInforBeforeSurgery (8), ImportBlood (8), AssignBed (7), AssignPrescriptionCLS (7), AssignPrescriptionKidney (7), AssignPrescriptionPK (7), KidneyShiftSchedule (7), MediReactCreate (7), AssignPrescriptionYHCT (6), ExecuteRoom (6), HisAssignBlood (6), LIS.Desktop.Plugins.SampleInfo (6), PharmacyCashier (6), AllergyCardCreate (5), AssignNutrition (5), CareCreate (5), EkipTemp (5), EmpUser (5), HIS.UC.Sick (5), HIS.UC.UCOtherServiceReqInfo (5), HisMestInveUser (5), HisPermissionCancelTrans (5), InfantInformation (5), Library.PrintServiceReq (5), Library.TreatmentEndTypeExt (5), ServiceReqSampleInfo (5), TestServiceReqExcute (5), BloodList (4), Bordereau (4), ConnectionTest (4), DebateDiagnostic (4), HisExecuteRoom (4), HisRoleUser (4), MedicalStore (4), MedicalStoreV2 (4), MediStockPeriod (4), PregnancyRest (4), ReturnMicrobiologicalResults (4), UpdateResponsibilityOfRoom (4), AllocateLostExpMestCreate (3), ChooseRoom (3), EnterKskInfomantion (3), ExpMestSaleCreateV2 (3), ExportXml3220 (3), HisDepartment (3), HisKskDriverCreate (3), ImpUserTemp (3), InvoiceBook (3), ReportAll (3), SurgServiceReqExecute2 (3), TransactionList (3), Vaccination (3), VaccinationExam (3), ACS.Desktop.Plugins.AcsUser (2), AcsUser (2), ExpMestSaleCreate (2), ExportXml2076 (2), HIS.UC.ExamTreatmentFinish (2), HIS.UC.TreatmentFinish (2), HisImportEmpUser (2), HisTreatmentRecordChecking (2), HisUserEditableData (2), KskInfomantionOfficials (2), LocalCacheManager (2), MPS.Processor.Mps000062 (2), MPS.Processor.Mps000429 (2), Optometrist (2), RequestForUsingAccountBook (2), TestConnectDeviceSample (2), TrackingCreate (2), TreatmentFinish (2), TreatmentIcdEdit (2), TreatmentList (2), ACS.Desktop.Plugins.AcsRoleUser (1), ACS.Desktop.Plugins.AcsUserImport (1), ACS.Desktop.Plugins.ImportAcsRoleUser (1), BloodTransfusion (1), CashCollect (1), ContactDeclaration (1), Employee (1), EMR.Desktop.Plugins.ImportEmrSigner (1), EmrDocumentType (1), EmrSigner (1), EquipmentSet (1), ExecuteRoleUser (1), ExecuteRoleUserImport (1), HIS.Desktop (1), HisBranch (1), HisCarerCardBorrow (1), HisCareSum (1), HisContactPointList (1), HisExamSchedule (1), HisImportAcsUser (1), HisImportEmployee (1), HisImportKsk (1), HisImportPatient (1), HisMedicalAssessment (1), HisServiceConsult (1), HisSuggestedPayment (1), HisUserAccountBook (1), HisUserRoomImport (1), InfoUser (1), InfusionList (1), Inventec.UC.CreateReport (1), Inventec.UC.ListReports (1), InvoiceCreate (1), InvoiceCreateForTreatment (1), KskContract (1), KskServiceEditList (1), LisDeliveryNoteCreateUpdate (1), MPS.Processor.Mps000374 (1), MRSummaryDetail (1), ReportTypeList (1), RoomAccount (1), SAR.Desktop.Plugins.SarPrintType (1), SarUserReportTypeList (1), SdaConfigAppUser (1), TestServiceExecute (1) |
| `api/AcsUser/GetDynamic` | riêng | 2 | 0 | 0 | — | 2 | HIS.Desktop (1), ReportAll (1) |
| `api/AcsUser/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AcsUser/ResetPassword` | riêng | 0 | 3 | 0 | — | 3 | ACS.Desktop.Plugins.AcsUser (1), AcsUser (1), EmpUser (1) |
| `api/AcsUser/Update` | riêng | 0 | 2 | 0 | — | 2 | ACS.Desktop.Plugins.AcsUser (1), AcsUser (1) |
| `api/AcsUser/UpdateSubLoginname` | riêng | 1 | 0 | 0 | — | 1 | HIS.Desktop (1) |
| `api/AosAccount/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AosAccountType/Get` | riêng | 1 | 0 | 0 | — | 1 | HIS.UC.FormType (1) |
| `api/AttachFileViewer/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AttachFileViewer/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AttachFileViewer/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AttachFileViewer/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AttachFileViewer/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AttachFileViewer/GetView1` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AttachFileViewer/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AupVersion/CheckForUpdate` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AupVersion/CleanZipFile` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AupVersion/GetApiVersion` | riêng | 1 | 0 | 0 | — | 1 | HIS.Desktop (1) |
| `api/AupVersion/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AupVersion/UpdateFixFile` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/AupVersion/UpdateSpecify` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/auth/dang` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/auth/login` | riêng | 1 | 0 | 0 | — | 1 | KskSyncList (1) |
| `api/business/cancelinv` | riêng | 0 | 1 | 0 | — | 1 | Inventec.Common.ElectronicBillMoit (1) |
| `api/business/cancelInvoice` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/DanhMucGW/GuiDanhMuc01` | riêng | 2 | 0 | 0 | — | 2 | BhxhApiSend (1), XMLViewer130 (1) |
| `api/DanhMucGW/GuiDanhMuc02` | riêng | 2 | 0 | 0 | — | 2 | BhxhApiSend (1), XMLViewer130 (1) |
| `api/DanhMucGW/GuiDanhMuc03` | riêng | 2 | 0 | 0 | — | 2 | BhxhApiSend (1), XMLViewer130 (1) |
| `api/DanhMucGW/GuiDanhMuc04` | riêng | 2 | 0 | 0 | — | 2 | BhxhApiSend (1), XMLViewer130 (1) |
| `api/DanhMucGW/GuiDanhMuc05` | riêng | 2 | 0 | 0 | — | 2 | BhxhApiSend (1), XMLViewer130 (1) |
| `api/DanhMucGW/GuiDanhMuc06` | riêng | 2 | 0 | 0 | — | 2 | BhxhApiSend (1), XMLViewer130 (1) |
| `api/einvoice/cancel` | riêng | 0 | 1 | 0 | — | 1 | Library.ElectronicBill (1) |
| `api/einvoice/download` | riêng | 0 | 1 | 0 | — | 1 | Library.ElectronicBill (1) |
| `api/einvoice/issue` | riêng | 0 | 1 | 0 | — | 1 | Library.ElectronicBill (1) |
| `api/einvoice/replace` | riêng | 0 | 1 | 0 | — | 1 | Library.ElectronicBill (1) |
| `api/EMR/MaHoaJson` | riêng | 0 | 1 | 0 | — | 1 | Library.EmrToolkitImport (1) |
| `api/EMR/v2` | riêng | 0 | 1 | 0 | — | 1 | Library.EmrToolkitImport (1) |
| `api/EmrAttachment/Get` | riêng | 3 | 0 | 0 | — | 2 | EmrDocument (2), PatientDocumentIssued (1) |
| `api/EmrBusiness/Get` | suy từ cache | 0 | 0 | 17 | `EMR_BUSINESS` | 7 | SAR.Desktop.Plugins.SarPrintType (9), HIS.Desktop (3), ContentSubclinical (1), EMR.Desktop.Plugins.EmrFlow (1), SereServTemplate (1), ServiceExecute (1), ServiceReqResultView (1) |
| `api/EmrConfig/Get` | riêng | 2 | 1 | 5 | `EMR_CONFIG` | 5 | EMR.Desktop.Plugins.EmrConfig (3), EMR.Desktop.Plugins.EmrImportConfig (2), HIS.Desktop.LocalStorage.EmrConfig (1), HIS.UC.SettingSignInfo (1), Library.FormMedicalRecord (1) |
| `api/EmrConfig/ResetAll` | riêng | 1 | 0 | 0 | — | 1 | HIS.Desktop (1) |
| `api/EmrConfig/UpdateList` | riêng | 1 | 0 | 0 | — | 1 | EMR.Desktop.Plugins.EmrImportConfig (1) |
| `api/EmrDocument/CountByHisCode` | riêng | 2 | 0 | 0 | — | 2 | ConnectionTest (1), ExecuteRoom (1) |
| `api/EmrDocument/Delete` | riêng | 10 | 1 | 0 | — | 8 | ServiceReqList (4), ApprovalExamSpecialist (1), BedRoomPartial (1), EMR.Desktop.Plugins.EmrDocumentList (1), ExamServiceReqExecute (1), ExecuteRoom (1), HisTrackingList (1), SurgServiceReqExecute2 (1) |
| `api/EmrDocument/DeleteByCode` | riêng | 2 | 0 | 0 | — | 2 | AssignBed (1), AssignService (1) |
| `api/EmrDocument/DeleteList` | riêng | 3 | 0 | 0 | — | 3 | ConnectionTest (1), EmrDocument (1), ServiceReqList (1) |
| `api/EmrDocument/Disissued` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrDocument/DownloadFile` | riêng | 22 | 1 | 0 | — | 20 | PatientDocumentIssued (3), HisTrackingList (2), ApprovalExamAnesthesia (1), ApprovalExamSpecialist (1), BedRoomPartial (1), ConnectionTest (1), Debate (1), EMR.Desktop.Plugins.EmrDocumentList (1), EMR.Desktop.Plugins.EmrDocumentListAll (1), EMR.Desktop.Plugins.EmrSignDocumentList (1), EMR.Desktop.Plugins.SignedDocument (1), EmrDocument (1), ExecuteRoom (1), HisExportMestMedicine (1), HisImportMestMedicine (1), HisTreatmentRecordChecking (1), Library.ExpMestAttachFile (1), LIS.Desktop.Plugins.LisSampleList (1), ServiceReqList (1), ServiceReqResultView (1) |
| `api/EmrDocument/Get` | riêng | 9 | 2 | 0 | — | 5 | ServiceReqList (4), ExecuteRoom (3), BedRoomPartial (2), AttackFile (1), EMR.Desktop.Plugins.DocumentEdit (1) |
| `api/EmrDocument/GetView` | riêng | 27 | 16 | 0 | — | 22 | ExamServiceReqExecute (5), BedRoomPartial (4), EmrDocument (4), HisTrackingList (3), PatientDocumentIssued (3), ServiceReqList (3), ServiceReqResultView (3), ConnectionTest (2), Debate (2), HisTreatmentRecordChecking (2), AnalyzeMedicalImage (1), ApprovalExamSpecialist (1), EMR.Desktop.Plugins.EmrDocumentList (1), EMR.Desktop.Plugins.EmrDocumentListAll (1), ExecuteRoom (1), ExpMestViewDetail (1), HisExportMestMedicine (1), HisImportMestMedicine (1), InfusionList (1), Library.ExpMestAttachFile (1), Library.FormMedicalRecord (1), SurgServiceReqExecute2 (1) |
| `api/EmrDocument/GetViewMerge` | riêng | 0 | 1 | 0 | — | 1 | EmrDocument (1) |
| `api/EmrDocument/Issued` | riêng | 0 | 2 | 0 | — | 1 | PatientDocumentIssued (2) |
| `api/EmrDocument/MakeDocumentMergeBySdo` | riêng | 1 | 0 | 0 | — | 1 | Debate (1) |
| `api/EmrDocument/MediRecordChecking` | riêng | 2 | 4 | 0 | — | 3 | ExamServiceReqExecute (4), TransDepartment (1), TreatmentFinish (1) |
| `api/EmrDocument/UpdateInfoSdo` | riêng | 1 | 0 | 0 | — | 1 | EMR.Desktop.Plugins.DocumentEdit (1) |
| `api/EmrDocumentGroup/Create` | riêng | 0 | 1 | 0 | — | 1 | EmrDocumentGroup (1) |
| `api/EmrDocumentGroup/Delete` | riêng | 0 | 1 | 0 | — | 1 | EmrDocumentGroup (1) |
| `api/EmrDocumentGroup/Get` | riêng | 4 | 3 | 3 | `EMR_DOCUMENT_GROUP` | 8 | EmrDocument (2), EmrDocumentGroup (2), EMR.Desktop.Plugins.DocumentEdit (1), HisImportMestMedicine (1), HisTreatmentFile (1), Library.FormMedicalRecord (1), SAR.Desktop.Plugins.SarPrintType (1), SereServTemplate (1) |
| `api/EmrDocumentGroup/LOCK` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrDocumentGroup/UNLOCK` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrDocumentGroup/Update` | riêng | 0 | 1 | 0 | — | 1 | EmrDocumentGroup (1) |
| `api/EmrDocumentPairRule/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrDocumentPairRule/Delete` | riêng | 0 | 1 | 0 | — | 1 | EMR.Desktop.Plugins.EmrExamCategory (1) |
| `api/EmrDocumentPairRule/Get` | riêng | 0 | 1 | 0 | — | 1 | EMR.Desktop.Plugins.EmrExamCategory (1) |
| `api/EmrDocumentPairRule/TestRule` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrDocumentPairRule/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrDocumentScaned/Create` | riêng | 0 | 1 | 0 | — | 1 | EMR.Desktop.Plugins.ListEmrDocumentScaned (1) |
| `api/EmrDocumentScaned/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrDocumentScaned/Get` | riêng | 0 | 2 | 0 | — | 1 | EMR.Desktop.Plugins.ListEmrDocumentScaned (2) |
| `api/EmrDocumentScaned/ScanByTreatment` | riêng | 0 | 1 | 0 | — | 1 | EMR.Desktop.Plugins.ListEmrDocumentScaned (1) |
| `api/EmrDocumentScaned/Update` | riêng | 0 | 1 | 0 | — | 1 | EMR.Desktop.Plugins.ListEmrDocumentScaned (1) |
| `api/EmrDocumentType/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrDocumentType/Create` | riêng | 0 | 1 | 0 | — | 1 | EmrDocumentType (1) |
| `api/EmrDocumentType/Delete` | riêng | 0 | 1 | 0 | — | 1 | EmrDocumentType (1) |
| `api/EmrDocumentTYpe/Get` | riêng | 0 | 1 | 0 | — | 1 | EmrDocument (1) |
| `api/EmrDocumentType/Get` | riêng | 9 | 8 | 7 | `EMR_DOCUMENT_TYPE` | 19 | BedRoomPartial (2), EmrDocumentType (2), ExamServiceReqExecute (2), HisImportMestMedicine (2), PatientDocumentIssued (2), AttackFile (1), ConnectionTest (1), EMR.Desktop.Plugins.DocumentEdit (1), EMR.Desktop.Plugins.EmrDocumentList (1), EMR.Desktop.Plugins.EmrDocumentListAll (1), EMR.Desktop.Plugins.EmrSign (1), EMR.Desktop.Plugins.EmrSignDocumentList (1), EmrDocument (1), HisTreatmentFile (1), HisTreatmentRecordChecking (1), Library.ExpMestAttachFile (1), ReturnMicrobiologicalResults (1), SAR.Desktop.Plugins.SarPrintType (1), SereServTemplate (1) |
| `api/EmrDocumentType/Update` | riêng | 0 | 1 | 0 | — | 1 | EmrDocumentType (1) |
| `api/EmrExamCategory/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrExamCategory/Delete` | riêng | 0 | 1 | 0 | — | 1 | EMR.Desktop.Plugins.EmrExamCategory (1) |
| `api/EmrExamCategory/Get` | riêng | 0 | 1 | 0 | — | 1 | EMR.Desktop.Plugins.EmrExamCategory (1) |
| `api/EmrExamCategory/SaveAll` | riêng | 0 | 1 | 0 | — | 1 | EMR.Desktop.Plugins.EmrExamCategory (1) |
| `api/EmrExamCategory/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrFlow/Get` | suy từ cache | 0 | 0 | 1 | `EMR_FLOW` | 1 | EMR.Desktop.Plugins.EmrFlow (1) |
| `api/EmrFlow/GetView` | riêng | 1 | 0 | 2 | `V_EMR_FLOW` | 2 | EMR.Desktop.Plugins.EmrFlow (2), EMR.Desktop.Plugins.EmrSignerFlow (1) |
| `api/EmrMediaDocType/Get` | suy từ cache | 0 | 0 | 2 | `EMR_MEDIA_DOC_TYPE` | 2 | EmrDocumentGroup (1), Library.FormMedicalRecord (1) |
| `api/EmrPatientCertificate/Check` | riêng | 1 | 0 | 0 | — | 1 | EMR.Desktop.Plugins.EmrPatientCertificateRegister (1) |
| `api/EmrPatientCertificate/Register` | riêng | 1 | 0 | 0 | — | 1 | EMR.Desktop.Plugins.EmrPatientCertificateRegister (1) |
| `api/EmrRelation/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrRelation/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrRelation/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrRelation/Get` | riêng | 1 | 1 | 0 | — | 2 | EmrDocument (1), EmrRelationList (1) |
| `api/EmrRelation/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrSign/Cancel` | riêng | 1 | 0 | 0 | — | 1 | EmrDocument (1) |
| `api/EmrSign/Get` | riêng | 4 | 0 | 0 | — | 1 | EmrDocument (4) |
| `api/EmrSign/GetView` | riêng | 2 | 0 | 0 | — | 2 | EMR.Desktop.Plugins.EmrSignDocumentList (1), HisTreatmentRecordChecking (1) |
| `api/EmrSign/SignXml09Bh` | riêng | 1 | 0 | 0 | — | 1 | HisImportXmlAdjust (1) |
| `api/EmrSign/SignXmlBhyt` | riêng | 14 | 0 | 0 | — | 12 | HisKskDriverList (2), KskSyncList (2), BidDetail (1), DeathInformationList (1), EmpUser (1), ExportXml3220 (1), ExportXmlQD130 (1), HisDepartment (1), HisKskDriverCreate (1), HisMachine (1), HisService (1), InfantInformationList (1) |
| `api/EmrSigner/Create` | riêng | 0 | 1 | 0 | — | 1 | EmrSigner (1) |
| `api/EmrSigner/CreateList` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrSigner/Delete` | riêng | 0 | 1 | 0 | — | 1 | EmrSigner (1) |
| `api/EmrSigner/Get` | riêng | 5 | 3 | 7 | `EMR_SIGNER` | 11 | EmrSigner (2), HIS.Desktop (2), KskSyncList (2), ServiceExecute (2), ConnectionTest (1), DebateDiagnostic (1), EMR.Desktop.Plugins.EmrSignerFlow (1), EMR.Desktop.Plugins.EmrSignTemplate (1), EMR.Desktop.Plugins.ImportEmrSigner (1), ReturnMicrobiologicalResults (1), ServiceReqResultView (1) |
| `api/EmrSigner/Lock` | riêng | 0 | 1 | 0 | — | 1 | EmrSigner (1) |
| `api/EmrSigner/UnLock` | riêng | 0 | 1 | 0 | — | 1 | EmrSigner (1) |
| `api/EmrSigner/Update` | riêng | 0 | 1 | 0 | — | 1 | EmrSigner (1) |
| `api/EmrSignerFlow/CreateList` | riêng | 2 | 0 | 0 | — | 1 | EMR.Desktop.Plugins.EmrSignerFlow (2) |
| `api/EmrSignerFlow/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | EMR.Desktop.Plugins.EmrSignerFlow (2) |
| `api/EmrSignerFlow/Get` | riêng | 4 | 0 | 0 | — | 1 | EMR.Desktop.Plugins.EmrSignerFlow (4) |
| `api/EmrSignFlowUser/Get` | riêng | 1 | 0 | 0 | — | 1 | EMR.Desktop.Plugins.EmrSignDocumentList (1) |
| `api/EmrSignOrder/Get` | riêng | 2 | 1 | 0 | — | 3 | ConnectionTest (1), EMR.Desktop.Plugins.EmrSignTemplate (1), ReturnMicrobiologicalResults (1) |
| `api/EmrSignTemp/CreateBySdo` | riêng | 0 | 1 | 0 | — | 1 | EMR.Desktop.Plugins.EmrSignTemplate (1) |
| `api/EmrSignTemp/Delete` | riêng | 0 | 1 | 0 | — | 1 | EMR.Desktop.Plugins.EmrSignTemplate (1) |
| `api/EmrSignTemp/Get` | riêng | 2 | 1 | 0 | — | 3 | ConnectionTest (1), EMR.Desktop.Plugins.EmrSignTemplate (1), ReturnMicrobiologicalResults (1) |
| `api/EmrSignTemp/Lock` | riêng | 0 | 1 | 0 | — | 1 | EMR.Desktop.Plugins.EmrSignTemplate (1) |
| `api/EmrSignTemp/UnLock` | riêng | 0 | 1 | 0 | — | 1 | EMR.Desktop.Plugins.EmrSignTemplate (1) |
| `api/EmrSignTemp/UpdateBySdo` | riêng | 0 | 1 | 0 | — | 1 | EMR.Desktop.Plugins.EmrSignTemplate (1) |
| `api/EmrTreatment/ApproveSign` | riêng | 2 | 0 | 0 | — | 1 | EMR.Desktop.Plugins.EmrTreatmentList (2) |
| `api/EmrTreatment/CheckViewer` | riêng | 1 | 0 | 0 | — | 1 | EmrDocument (1) |
| `api/EmrTreatment/Get` | riêng | 10 | 1 | 0 | — | 6 | EmrDocument (6), AttackFile (1), EMR.Desktop.Plugins.ImportEmrViewer (1), HisTreatmentFile (1), Library.FormMedicalRecord (1), ServiceReqList (1) |
| `api/EmrTreatment/GetView` | riêng | 0 | 2 | 0 | — | 2 | EMR.Desktop.Plugins.EmrTreatmentList (1), EmrViewerReq (1) |
| `api/EmrTreatment/UnapproveSign` | riêng | 1 | 0 | 0 | — | 1 | EMR.Desktop.Plugins.EmrTreatmentList (1) |
| `api/EmrVersion/Get` | riêng | 3 | 0 | 0 | — | 3 | ExecuteRoom (1), HIS.UC.ViewEmrDocument (1), ServiceReqResultView (1) |
| `api/EmrViewer/Approve` | riêng | 1 | 0 | 0 | — | 1 | EMR.Desktop.Plugins.EmrApproveViewer (1) |
| `api/EmrViewer/CreateList` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrViewer/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrViewer/Get` | riêng | 1 | 0 | 0 | — | 1 | EMR.Desktop.Plugins.ImportEmrViewer (1) |
| `api/EmrViewer/Lock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrViewer/Reject` | riêng | 1 | 0 | 0 | — | 1 | EMR.Desktop.Plugins.EmrApproveViewer (1) |
| `api/EmrViewer/UnLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/EmrViewer/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/fast/v1` | riêng | 0 | 10 | 0 | — | 2 | InfectiousDiseaseReport (5), InfectiousDiseaseSyncList (5) |
| `api/File/Delete` | riêng | 1 | 0 | 0 | — | 1 | Inventec.Fss.Utility (1) |
| `api/File/Download` | riêng | 1 | 0 | 0 | — | 1 | Inventec.Fss.Utility (1) |
| `api/FinCrateType/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/FinCrtyCrty/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/FinCrtyCrty/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/FinCrtyCrty/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/GrantPermission/GrantUpdate` | riêng | 0 | 1 | 0 | — | 1 | HisUserEditableData (1) |
| `api/Guarantee/AvailableBalanceInfo` | riêng | 0 | 1 | 0 | — | 1 | Library.MedicalExpenseGuarantee (1) |
| `api/Guarantee/CancelRegisterUse` | riêng | 0 | 1 | 0 | — | 1 | Library.MedicalExpenseGuarantee (1) |
| `api/Guarantee/Inquiry` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/Guarantee/Modify` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/Guarantee/RegisterUse` | riêng | 0 | 1 | 0 | — | 1 | Library.MedicalExpenseGuarantee (1) |
| `api/Guarantee/Use` | riêng | 0 | 1 | 0 | — | 1 | Library.MedicalExpenseGuarantee (1) |
| `api/Guarantee/Verify` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HidGender/Get` | riêng | 4 | 0 | 0 | — | 4 | SCN.Desktop.Plugins.ScnNutrition (1), ScnAccidentHurt (1), ScnDeath (1), ScnPersonalHealth (1) |
| `api/HidHouseHoldRelation/Get` | riêng | 1 | 3 | 0 | — | 3 | HIS.UC.PlusInfo (2), PatientInfo (1), Register (1) |
| `api/HidPerson/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HidPerson/Create` | riêng | 4 | 0 | 0 | — | 4 | Register (1), RegisterV2 (1), RegisterV3 (1), RegisterVaccination (1) |
| `api/HidPerson/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HidPerson/Get` | riêng | 5 | 1 | 0 | — | 3 | HID.Desktop.Plugins.FamilyInformation (4), RegisterV3 (1), SCN.Desktop.Plugins.ScnNutrition (1) |
| `api/HidPerson/GetByPersonCode` | riêng | 3 | 0 | 0 | — | 3 | ScnAccidentHurt (1), ScnDeath (1), ScnPersonalHealth (1) |
| `api/HidPerson/Take` | riêng | 4 | 0 | 0 | — | 4 | Register (1), RegisterV2 (1), RegisterV3 (1), RegisterVaccination (1) |
| `api/HidPerson/Update` | riêng | 1 | 0 | 0 | — | 1 | HID.Desktop.Plugins.FamilyInformation (1) |
| `api/HIS/CheckDrug` | riêng | 0 | 2 | 0 | — | 1 | Library.DrugInterventionInfo (2) |
| `api/His/LayThongTinHinhAnh` | riêng | 0 | 5 | 0 | — | 5 | DiimRoom (1), ExecuteRoom (1), PayClinicalResult (1), ServiceExecute (1), TestServiceExecute (1) |
| `api/HisAccidentBodyPart/Changelock` | riêng | 0 | 2 | 0 | — | 1 | HisAccidentBodyPart (2) |
| `api/HisAccidentBodyPart/Create` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentBodyPart (1) |
| `api/HisAccidentBodyPart/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentBodyPart (1) |
| `api/HisAccidentBodyPart/Get` | riêng | 2 | 1 | 0 | — | 3 |  AccidentHurt (1), HisAccidentBodyPart (1), ScnAccidentHurt (1) |
| `api/HisAccidentBodyPart/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisAccidentBodyPart/Update` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentBodyPart (1) |
| `api/HisAccidentCare/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisAccidentCare (2) |
| `api/HisAccidentCare/Create` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentCare (1) |
| `api/HisAccidentCare/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentCare (1) |
| `api/HisAccidentCare/Get` | riêng | 2 | 3 | 0 | — | 3 | HisAccidentCare (3),  AccidentHurt (1), ScnAccidentHurt (1) |
| `api/HisAccidentCare/Update` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentCare (1) |
| `api/HisAccidentHelmet/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisAccidentHelmet (2) |
| `api/HisAccidentHelmet/Create` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentHelmet (1) |
| `api/HisAccidentHelmet/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentHelmet (1) |
| `api/HisAccidentHelmet/Get` | riêng | 2 | 2 | 0 | — | 3 | HisAccidentHelmet (2),  AccidentHurt (1), ScnAccidentHurt (1) |
| `api/HisAccidentHelmet/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisAccidentHelmet/Update` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentHelmet (1) |
| `api/HisAccidentHurt/ChangeLock` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisAccidentHurt/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisAccidentHurt/CreateSdo` | riêng | 1 | 0 | 0 | — | 1 |  AccidentHurt (1) |
| `api/HisAccidentHurt/Delete` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisAccidentHurt/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisAccidentHurt/GetView` | chung | 1 | 1 | 0 | — | 1 |  AccidentHurt (2) |
| `api/HisAccidentHurt/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisAccidentHurt/UpdateSdo` | riêng | 1 | 0 | 0 | — | 1 |  AccidentHurt (1) |
| `api/HisAccidentHurtType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisAccidentHurtType (2) |
| `api/HisAccidentHurtType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentHurtType (1) |
| `api/HisAccidentHurtType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentHurtType (1) |
| `api/HisAccidentHurtType/Get` | chung | 1 | 6 | 5 | `HIS_ACCIDENT_HURT_TYPE` | 8 | HisAccidentHurtType (4), LocalCacheManager (2),  AccidentHurt (1), ExportXml (1), ExportXmlQD4210 (1), HIS.UC.FormType (1), ReportAll (1), ScnAccidentHurt (1) |
| `api/HisAccidentHurtType/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisAccidentHurtType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentHurtType (1) |
| `api/HisAccidentLocation/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisAccidentLocation (2) |
| `api/HisAccidentLocation/Create` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentLocation (1) |
| `api/HisAccidentLocation/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentLocation (1) |
| `api/HisAccidentLocation/Get` | riêng | 2 | 2 | 0 | — | 3 | HisAccidentLocation (2),  AccidentHurt (1), ScnAccidentHurt (1) |
| `api/HisAccidentLocation/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisAccidentLocation/Update` | riêng | 0 | 1 | 0 | — | 1 | HisAccidentLocation (1) |
| `api/HisAccidentPoison/Get` | riêng | 2 | 0 | 0 | — | 2 |  AccidentHurt (1), ScnAccidentHurt (1) |
| `api/HisAccidentResult/Get` | riêng | 3 | 0 | 1 | `HIS_ACCIDENT_RESULT` | 4 |  AccidentHurt (1), HIS.UC.FormType (1), ReportAll (1), ScnAccidentHurt (1) |
| `api/HisAccidentVehicle/Get` | riêng | 2 | 0 | 0 | — | 2 |  AccidentHurt (1), ScnAccidentHurt (1) |
| `api/HisAccountBook/Approve` | riêng | 1 | 0 | 0 | — | 1 | SessionInfo (1) |
| `api/HisAccountBook/Cancel` | riêng | 2 | 0 | 0 | — | 2 | HIS.Desktop (1), RequestForUsingAccountBook (1) |
| `api/HisAccountBook/ChangeLock` | chung | 0 | 1 | 0 | — | 1 | AccountBook (1) |
| `api/HisAccountBook/Create` | chung | 0 | 1 | 0 | — | 1 | AccountBook (1) |
| `api/HisAccountBook/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisAccountBookListImport (1) |
| `api/HisAccountBook/Delete` | chung | 0 | 1 | 0 | — | 1 | AccountBook (1) |
| `api/HisAccountBook/Get` | chung | 11 | 5 | 14 | `HIS_ACCOUNT_BOOK` | 13 | HisCaroAccountBook (6), HisUserAccountBook (6), HisAccountBookListImport (4), HisExecuteRoom (3), AccountBook (2), HisReceptionRoom (2), CashCollect (1), EInvoiceCreate (1), ExamServiceReqExecute (1), HIS.UC.FormType (1), HisBedRoomList (1), LocalCacheManager (1), TransactionList (1) |
| `api/HisAccountBook/GetGeneralInfo` | riêng | 1 | 0 | 0 | — | 1 | SessionInfo (1) |
| `api/HisAccountBook/GetView` | chung | 29 | 24 | 3 | `V_HIS_ACCOUNT_BOOK` | 29 | TransactionBill (5), AdjustmentTransaction (3), TransactionBillTwoInOne (3), AccountBook (2), DepositRequest (2), DepositService (2), DepositServiceKiosk (2), DrugStoreDebt (2), EInvoiceCreate (2), ExamServiceReqExecute (2), ExpMestSaleCreate (2), HisServiceChangeReqList (2), PharmacyCashier (2), RepayService (2), SessionInfo (2), TransactionBillKiosk (2), TransactionBillOther (2), TransactionDebt (2), TransactionDebtCollect (2), TransactionDeposit (2), TransactionInfoEdit (2), TransactionRepay (2), BillTransferAccounting (1), ExpMestSaleCreateV2 (1), LocalCacheManager (1), MedicineSaleBill (1), MedicineVaccinBill (1), Repay (1), RequestForUsingAccountBook (1) |
| `api/HisAccountBook/MyRequest` | riêng | 1 | 0 | 0 | — | 1 | RequestForUsingAccountBook (1) |
| `api/HisAccountBook/Reject` | riêng | 1 | 0 | 0 | — | 1 | SessionInfo (1) |
| `api/HisAccountBook/Request` | riêng | 1 | 0 | 0 | — | 1 | RequestForUsingAccountBook (1) |
| `api/HisAccountBook/RequestToMe` | riêng | 1 | 0 | 0 | — | 1 | SessionInfo (1) |
| `api/HisAccountBook/Unapprove` | riêng | 2 | 0 | 0 | — | 1 | SessionInfo (2) |
| `api/HisAccountBook/Update` | chung | 0 | 2 | 0 | — | 1 | AccountBook (2) |
| `api/HisAcinInteractive/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisAcinInteractive/CreateList` | riêng | 3 | 0 | 0 | — | 2 | ActiveIngredientAndConflict (2), HisImportAcinInteractive (1) |
| `api/HisAcinInteractive/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | ActiveIngredientAndConflict (2) |
| `api/HisAcinInteractive/Get` | chung | 0 | 5 | 2 | `HIS_ACIN_INTERACTIVE` | 2 | ActiveIngredientAndConflict (5), LocalCacheManager (2) |
| `api/HisAcinInteractive/GetView` | chung | 1 | 0 | 10 | `V_HIS_ACIN_INTERACTIVE` | 6 | AssignPrescriptionCLS (2), AssignPrescriptionKidney (2), AssignPrescriptionPK (2), AssignPrescriptionYHCT (2), LocalCacheManager (2), HisImportAcinInteractive (1) |
| `api/HisAcinInteractive/UpdateList` | riêng | 2 | 0 | 0 | — | 1 | ActiveIngredientAndConflict (2) |
| `api/HisActiveIngrBhyt/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisActiveIngredient/ChangeLock` | riêng | 0 | 1 | 0 | — | 1 | HisMedicineTypeAcin (1) |
| `api/HisActiveIngredient/Create` | riêng | 0 | 1 | 0 | — | 1 | HisActiveIngredient (1) |
| `api/HisActiveIngredient/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportActiveIngredient (1) |
| `api/HisActiveIngredient/Delete` | riêng | 0 | 2 | 0 | — | 2 | HisActiveIngredient (1), HisMedicineTypeAcin (1) |
| `api/HisActiveIngredient/Get` | riêng | 13 | 9 | 13 | `HIS_ACTIVE_INGREDIENT` | 19 | ActiveIngredientAndConflict (4), AssignPrescriptionPK (3), HisImportIcdService (3), HisMedicineTypeAcin (3), ServiceIcd (3), AssignPrescriptionCLS (2), DebateDiagnostic (2), HisActiveIngredient (2), HisImportMedicineType (2), Pharmacology (2), AllergyCardCreate (1), AntibioticRequest (1), AssignPrescriptionKidney (1), HIS.Desktop.MIMS.Integration (1), HIS.UC.Service (1), HisImportAcinInteractive (1), HisImportActiveIngredient (1), MedicineTypeAcin (1), MedicineTypeActiveIngredient (1) |
| `api/HisActiveIngredient/TruncateAll` | riêng | 0 | 1 | 0 | — | 1 | HisActiveIngredient (1) |
| `api/HisActiveIngredient/Update` | riêng | 0 | 1 | 0 | — | 1 | HisActiveIngredient (1) |
| `api/HisActiveIngredient/UpdateList` | riêng | 0 | 1 | 0 | — | 1 | Pharmacology (1) |
| `api/HisAdr/Create` | riêng | 1 | 0 | 0 | — | 1 | HisAdr (1) |
| `api/HisAdr/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisAdrList (1) |
| `api/HisAdr/GetView` | riêng | 1 | 0 | 0 | — | 1 | HisAdrList (1) |
| `api/HisAdr/Update` | riêng | 1 | 0 | 0 | — | 1 | HisAdr (1) |
| `api/HisAdrMedicineType/GetView` | riêng | 2 | 0 | 0 | — | 2 | HisAdr (1), HisAdrList (1) |
| `api/HisAgeType/Get` | riêng | 2 | 0 | 4 | `HIS_AGE_TYPE` | 6 | HIS.Desktop (1), HIS.UC.UCPatientRaw (1), HisIcd (1), HisIcdImport (1), HisTestIndexRange (1), Library.CheckIcd (1) |
| `api/HisAggrExpMest/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisAggrExpMest/CreateSdo` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisAggrExpMest/GetView` | chung | 0 | 1 | 0 | — | 1 | ApproveAggrExpMest (1) |
| `api/HisAggrImpMest/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisAggrImpMest/CreateOdd` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisAggrImpMest/GetView` | chung | 3 | 3 | 0 | — | 3 | AggrExpMestDetail (1), ApproveAggrExpMest (1), MealRationDetail (1) |
| `api/HisAlert/Create` | riêng | 1 | 1 | 0 | — | 2 | HisAlert (1), HisAlertByConfig (1) |
| `api/HisAlert/Get` | riêng | 0 | 1 | 0 | — | 1 | HisAlert (1) |
| `api/HisAlert/Receiver` | riêng | 2 | 0 | 0 | — | 1 | HIS.Desktop.LocalStorage.PubSub (2) |
| `api/HisAlert/Reject` | riêng | 2 | 0 | 0 | — | 1 | HIS.Desktop.LocalStorage.PubSub (2) |
| `api/HisAlertDepartment/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisAlertDepartment (1) |
| `api/HisAlertDepartment/DeleteList` | riêng | 1 | 0 | 0 | — | 1 | HisAlertDepartment (1) |
| `api/HisAlertDepartment/Get` | riêng | 3 | 0 | 0 | — | 2 | HisAlertDepartment (2), HisAlertByConfig (1) |
| `api/HisAlertDepartment/UpdateList` | riêng | 1 | 0 | 0 | — | 1 | HisAlertDepartment (1) |
| `api/HisAllergenic/Get` | riêng | 4 | 1 | 0 | — | 5 | AllergyCardCreate (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1) |
| `api/HisAllergenic/GetView` | riêng | 1 | 3 | 0 | — | 3 | AllergyCard (2), AllergyCardCreate (1), ExamServiceReqExecute (1) |
| `api/HisAllergyCard/Create` | riêng | 0 | 1 | 0 | — | 1 | AllergyCardCreate (1) |
| `api/HisAllergyCard/Delete` | riêng | 0 | 1 | 0 | — | 1 | AllergyCard (1) |
| `api/HisAllergyCard/Get` | riêng | 1 | 0 | 0 | — | 1 | BedRoomPartial (1) |
| `api/HisAllergyCard/GetView` | riêng | 1 | 1 | 0 | — | 2 | AllergyCard (1), ExecuteRoom (1) |
| `api/HisAllergyCard/Update` | riêng | 0 | 1 | 0 | — | 1 | AllergyCardCreate (1) |
| `api/HisAncillaryServPaty/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | AncillaryServicePaty (2) |
| `api/HisAncillaryServPaty/Create` | riêng | 1 | 0 | 0 | — | 1 | AncillaryServicePaty (1) |
| `api/HisAncillaryServPaty/Delete` | riêng | 1 | 0 | 0 | — | 1 | AncillaryServicePaty (1) |
| `api/HisAncillaryServPaty/Get` | riêng | 1 | 0 | 0 | — | 1 | AssignPrescriptionPK (1) |
| `api/HisAncillaryServPaty/GetView` | riêng | 1 | 0 | 0 | — | 1 | AncillaryServicePaty (1) |
| `api/HisAncillaryServPaty/Update` | riêng | 1 | 0 | 0 | — | 1 | AncillaryServicePaty (1) |
| `api/HisAntibioticMicrobi/Get` | riêng | 1 | 0 | 0 | — | 1 | AntibioticRequest (1) |
| `api/HisAntibioticNewReg/GetView` | riêng | 1 | 0 | 0 | — | 1 | AntibioticRequest (1) |
| `api/HisAntibioticOldReg/Get` | riêng | 1 | 0 | 0 | — | 1 | AntibioticRequest (1) |
| `api/HisAntibioticRequest/Approve` | riêng | 1 | 0 | 0 | — | 1 | AntibioticRequest (1) |
| `api/HisAntibioticRequest/Delete` | riêng | 1 | 0 | 0 | — | 1 | AntibioticRequestList (1) |
| `api/HisAntibioticRequest/GetView` | riêng | 3 | 0 | 0 | — | 3 | AntibioticRequestList (1), AssignPrescriptionPK (1), ServiceReqList (1) |
| `api/HisAntibioticRequest/Request` | riêng | 1 | 0 | 0 | — | 1 | AntibioticRequest (1) |
| `api/HisAnticipate/Create` | chung | 0 | 3 | 0 | — | 3 | AnticipateCreate (1), AnticipateCreateV2 (1), AnticipateUpdate (1) |
| `api/HisAnticipate/Delete` | chung | 0 | 1 | 0 | — | 1 | AnticipateList (1) |
| `api/HisAnticipate/Get` | chung | 0 | 0 | 2 | `HIS_ANTICIPATE` | 1 | LocalCacheManager (2) |
| `api/HisAnticipate/GetView` | chung | 0 | 4 | 0 | — | 4 | AnticipateCreate (1), AnticipateCreateV2 (1), AnticipateList (1), AnticipateUpdate (1) |
| `api/HisAnticipate/Update` | riêng | 2 | 1 | 0 | — | 3 | AnticipateCreate (1), AnticipateCreateV2 (1), AnticipateUpdate (1) |
| `api/HisAnticipateBlty/GetView` | chung | 2 | 3 | 0 | — | 4 | AnticipateList (2), AnticipateCreate (1), AnticipateCreateV2 (1), AnticipateUpdate (1) |
| `api/HisAnticipateMaty/Get` | riêng | 0 | 1 | 0 | — | 1 | AnticipateCreateV2 (1) |
| `api/HisAnticipateMaty/GetView` | chung | 4 | 4 | 0 | — | 4 | AnticipateCreate (2), AnticipateCreateV2 (2), AnticipateList (2), AnticipateUpdate (2) |
| `api/HisAnticipateMety/Get` | riêng | 0 | 1 | 1 | `HIS_ANTICIPATE_METY` | 2 | AnticipateCreateV2 (1), AnticipateDetail (1) |
| `api/HisAnticipateMety/GetView` | chung | 4 | 4 | 0 | — | 4 | AnticipateCreate (2), AnticipateCreateV2 (2), AnticipateList (2), AnticipateUpdate (2) |
| `api/HisAnticipateType/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisAntigen/Get` | riêng | 1 | 0 | 0 | — | 1 | AntigenMety (1) |
| `api/HisAntigenMety/CopyByMediStock` | riêng | 1 | 0 | 0 | — | 1 | AntigenMety (1) |
| `api/HisAntigenMety/CopyByMety` | riêng | 1 | 0 | 0 | — | 1 | AntigenMety (1) |
| `api/HisAntigenMety/CreateList` | riêng | 2 | 0 | 0 | — | 1 | AntigenMety (2) |
| `api/HisAntigenMety/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | AntigenMety (2) |
| `api/HisAntigenMety/Get` | riêng | 0 | 2 | 0 | — | 1 | AntigenMety (2) |
| `api/HisAntigenMety/UpdateList` | riêng | 2 | 0 | 0 | — | 1 | AntigenMety (2) |
| `api/HisAppointment/Cancel` | riêng | 1 | 0 | 0 | — | 1 | HisAppointmentList (1) |
| `api/HisAppointment/Get` | chung | 1 | 0 | 0 | — | 1 | HisAppointmentList (1) |
| `api/HisAppointment/GetViewByCode` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisAppointment/Process` | riêng | 1 | 0 | 0 | — | 1 | HisAppointmentList (1) |
| `api/HisAppointment/Undo` | riêng | 1 | 0 | 0 | — | 1 | HisAppointmentList (1) |
| `api/HisAppointmentPeriod/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisAppointmentPeriod (2) |
| `api/HisAppointmentPeriod/Create` | riêng | 0 | 1 | 0 | — | 1 | HisAppointmentPeriod (1) |
| `api/HisAppointmentPeriod/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisAppointmentPeriod (1) |
| `api/HisAppointmentPeriod/Get` | riêng | 0 | 2 | 4 | `HIS_APPOINTMENT_PERIOD` | 3 | Library.PrintTreatmentFinish (3), HisAppointmentPeriod (2), ServiceReqList (1) |
| `api/HisAppointmentPeriod/GetCountByDate` | riêng | 4 | 0 | 0 | — | 4 | AppointmentInfo (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.TreatmentFinish (1), TreatmentFinish (1) |
| `api/HisAppointmentPeriod/Update` | riêng | 0 | 1 | 0 | — | 1 | HisAppointmentPeriod (1) |
| `api/HisAppointmentServ/Create` | riêng | 1 | 0 | 0 | — | 1 | AppointmentService (1) |
| `api/HisAppointmentServ/Get` | riêng | 5 | 0 | 0 | — | 5 | AppointmentService (1), AssignService (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.TreatmentFinish (1), TreatmentFinish (1) |
| `api/HisAppointmentServ/GetView` | riêng | 3 | 0 | 0 | — | 2 | Library.PrintTreatmentFinish (2), ServiceReqList (1) |
| `api/HisAppointmentServ/Update` | riêng | 1 | 0 | 0 | — | 1 | AppointmentService (1) |
| `api/HisArea/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisArea (2) |
| `api/HisArea/Create` | riêng | 0 | 1 | 0 | — | 1 | HisArea (1) |
| `api/HisArea/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisArea (1) |
| `api/HisArea/Get` | riêng | 5 | 5 | 3 | `HIS_AREA` | 11 | HisArea (3), ExpMestAggregate (1), HIS.UC.FormType (1), HisBedRoomList (1), HisCashierRoom (1), HisDesk/HIS.Desktop.Plugins.HisDesk (1), HisExamSchedule (1), HisExecuteRoom (1), HisMediStock (1), HisReceptionRoom (1), ReportAll (1) |
| `api/HisArea/Update` | riêng | 0 | 1 | 0 | — | 1 | HisArea (1) |
| `api/HisAssessmentMember/Get` | riêng | 1 | 0 | 0 | — | 1 | HisMedicalAssessment (1) |
| `api/HisAssessmentObject/Get` | suy từ cache | 0 | 0 | 1 | `HIS_ASSESSMENT_OBJECT` | 1 | HisMedicalAssessment (1) |
| `api/HisAssignReason/Get` | suy từ cache | 0 | 0 | 1 | `HIS_ASSIGN_REASON` | 1 | Library.PrintServiceReq (1) |
| `api/HisAtc/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisAtc (2) |
| `api/HisAtc/Create` | riêng | 0 | 1 | 0 | — | 1 | HisAtc (1) |
| `api/HisAtc/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisAtc (1) |
| `api/HisAtc/Get` | riêng | 1 | 3 | 12 | `HIS_ATC` | 10 | HisAtc (3), AssignPrescriptionCLS (2), AssignPrescriptionPK (2), AssignPrescriptionYHCT (2), MedicineTypeCreate (2), HIS.Desktop.MIMS.Integration (1), HIS.MIMS.WinFormsDemo (1), HisATCSetUp (1), HisImportMedicineType (1), MPS.Processor.Mps000200 (1) |
| `api/HisAtc/Update` | riêng | 0 | 1 | 0 | — | 1 | HisAtc (1) |
| `api/HisAtcGroup/Changelock` | riêng | 2 | 0 | 0 | — | 1 | HisAtcGroup (2) |
| `api/HisAtcGroup/Create` | riêng | 1 | 0 | 0 | — | 1 | HisAtcGroup (1) |
| `api/HisAtcGroup/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisAtcGroup (1) |
| `api/HisAtcGroup/Get` | riêng | 2 | 0 | 13 | `HIS_ATC_GROUP` | 5 | MedicineTypeCreate (7), AssignPrescriptionCLS (2), AssignPrescriptionPK (2), AssignPrescriptionYHCT (2), HisAtcGroup (2) |
| `api/HisAtcGroup/Update` | riêng | 1 | 0 | 0 | — | 1 | HisAtcGroup (1) |
| `api/HisAwareness/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisAwareness (2) |
| `api/HisAwareness/Create` | chung | 0 | 1 | 0 | — | 1 | HisAwareness (1) |
| `api/HisAwareness/Delete` | chung | 0 | 1 | 0 | — | 1 | HisAwareness (1) |
| `api/HisAwareness/Get` | chung | 0 | 7 | 0 | — | 4 | HisAwareness (3), CareCreate (2), CareSlipList (1), HisCareSum (1) |
| `api/HisAwareness/Update` | chung | 0 | 1 | 0 | — | 1 | HisAwareness (1) |
| `api/HisBaby/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | InfantInformation (2) |
| `api/HisBaby/Create` | chung | 1 | 0 | 0 | — | 1 | InfantInformation (1) |
| `api/HisBaby/Delete` | chung | 1 | 0 | 0 | — | 1 | InfantInformation (1) |
| `api/HisBaby/Get` | riêng | 5 | 0 | 1 | `HIS_BABY` | 4 | InfantInformation (3), HIS.UC.TreeSereServ7 (1), MchTreatmentExamService (1), PregnancyRest (1) |
| `api/HisBaby/GetView` | chung | 18 | 0 | 2 | `V_HIS_BABY` | 14 | ExportXml3220 (4), InfantInformation (3), ExportXml2076 (2), BedRoomPartial (1), EnterKskInfomantionQD831 (1), EnterKskInfomantionVer2 (1), ExportXmlQD130 (1), HIS.UC.Sick (1), InfantInformationList (1), Library.OtherForm (1), Library.TreatmentEndTypeExt (1), Library.XmlPrecheck (1), OtherForms (1), SurgServiceReqExecute (1) |
| `api/HisBaby/Sync` | riêng | 1 | 0 | 0 | — | 1 | InfantInformationList (1) |
| `api/HisBaby/Update` | chung | 1 | 0 | 0 | — | 1 | InfantInformation (1) |
| `api/HisBank/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisBank (2) |
| `api/HisBank/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBank (1) |
| `api/HisBank/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBank (1) |
| `api/HisBank/Get` | riêng | 8 | 2 | 28 | `HIS_BANK` | 20 | HisPatientBankAccount (4), DepositService (3), RefundByTransfer (3), TransactionBill (3), TransactionBillTwoInOne (3), TransactionDeposit (3), TransactionInfoEdit (3), AdjustmentTransaction (2), HisBank (2), HisPayFormBankFee (2), CreateTransReqQR (1), ExpMestSaleTransactionList (1), HIS.UC.TransactionPayformGrid (1), HisBedRoomList (1), HisCashierRoom (1), HisExecuteRoom (1), HisMediStock (1), HisReceptionRoom (1), MPS.Processor.Mps000111 (1), TransactionList (1) |
| `api/HisBank/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBank (1) |
| `api/HisBankOauth/Create` | riêng | 2 | 0 | 0 | — | 1 | Library.BankHub (2) |
| `api/HisBankOauth/Get` | riêng | 2 | 0 | 0 | — | 1 | Library.BankHub (2) |
| `api/HisBed/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisBed (2) |
| `api/HisBed/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBed (1) |
| `api/HisBed/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportBed (1) |
| `api/HisBed/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBed (1) |
| `api/HisBed/Get` | riêng | 2 | 4 | 6 | `HIS_BED` | 8 | HisBed (4), ReportCountTreatment (2), BedBsty (1), DashboardTreatmentBedRoom (1), HisImportBed (1), SereServTein (1), SereServTeinBacterium (1), ServiceReqResultView (1) |
| `api/HisBed/GetView` | chung | 3 | 4 | 20 | `V_HIS_BED` | 18 | Debate (3), DebateDiagnostic (3), BedAssign (2), BedHistory (2), BedLog (2), HisBedRoomIn (2), LocalCacheManager (2), AssignBed (1), AssignService (1), BedMapView (1), BedRoomWithIn (1), ExpMestAggregate (1), HIS.UC.FormType (1), HisBed (1), HisBedMapping (1), HisCareSum (1), ImportHisBedBsty (1), ReportAll (1) |
| `api/HisBed/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBed (1) |
| `api/HisBed/UpdateMap` | riêng | 1 | 0 | 0 | — | 1 | HisBedMapping (1) |
| `api/HisBedBsty/CopyByBed` | riêng | 1 | 0 | 0 | — | 1 | BedBsty (1) |
| `api/HisBedBsty/CopyByBsty` | riêng | 1 | 0 | 0 | — | 1 | BedBsty (1) |
| `api/HisBedBsty/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisBedBsty/CreateList` | riêng | 3 | 0 | 0 | — | 2 | BedBsty (2), ImportHisBedBsty (1) |
| `api/HisBedBsty/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | BedBsty (2) |
| `api/HisBedBsty/Get` | riêng | 1 | 4 | 4 | `HIS_BED_BSTY` | 6 | BedBsty (4), AssignBed (1), AssignService (1), BedHistory (1), BedRoomWithIn (1), ImportHisBedBsty (1) |
| `api/HisBedBsty/GetView` | chung | 0 | 4 | 1 | `V_HIS_BED_BSTY` | 3 | BedAssign (2), BedLog (2), HisBedRoomIn (1) |
| `api/HisBedLog/Create` | chung | 0 | 3 | 0 | — | 3 | BedAssign (1), BedHistory (1), BedLog (1) |
| `api/HisBedLog/Delete` | riêng | 0 | 2 | 0 | — | 1 | BedHistory (2) |
| `api/HisBedLog/Get` | riêng | 5 | 0 | 0 | — | 5 | AssignService (1), BedAssign (1), BedRoomWithIn (1), HisBedRoomIn (1), ServiceReqList (1) |
| `api/HisBedLog/GetView` | riêng | 66 | 3 | 0 | — | 42 | AssignService (4), ServiceReqList (4), SurgServiceReqExecute (4), TreatmentList (4), AggrExpMestPrintFilter (3), AssignBed (3), AssignServiceTest (3), AssignServiceTestMulti (3), BedHistory (3), ExamServiceReqExecute (2), ExportXmlQD4210 (2), HisTrackingList (2), RegisterExamKiosk (2), TreatmentFinish (2), AllocateExecuteRoom (1), ApprovalExamSpecialist (1), AssignPaan (1), AssignPrescriptionYHCT (1), AssignServiceEdit (1), CallPatientTypeAlter (1), ExpMestAggregate (1), ExpMestViewDetail (1), ExportXmlQD130 (1), ExpXml4210ObOtherBHYT (1), HisTreatmentRecordChecking (1), InsuranceExpertise (1), Library.PrintPrescription (1), Library.XmlPrecheck (1), LIS.Desktop.Plugins.SampleInfo (1), MealRationDetail (1), MediReactSum (1), PublicMedicineByDate (1), PublicMedicineByPhased (1), PublicMedicineMultiPatient (1), RationSumPrint (1), SampleCollectionRoom (1), ServiceExecute (1), ServiceReqResultView (1), ServiceReqUpdateSampleType (1), TrackingCreate (1), TransDepartment (1), UpdateExamServiceReq (1) |
| `api/HisBedLog/GetView4` | riêng | 1 | 0 | 0 | — | 1 | BedMapView (1) |
| `api/HisBedLog/TakeBedsInUse` | riêng | 2 | 0 | 0 | — | 2 | AssignBed (1), BedHistory (1) |
| `api/HisBedLog/Update` | chung | 0 | 4 | 0 | — | 3 | BedHistory (2), BedAssign (1), BedLog (1) |
| `api/HisBedLog/UpdateShareCount` | riêng | 3 | 0 | 0 | — | 1 | BedHistory (3) |
| `api/HisBedRoom/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisBedRoomList (2) |
| `api/HisBedRoom/Create` | riêng | 0 | 2 | 0 | — | 1 | HisBedRoomList (2) |
| `api/HisBedRoom/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportBedRoom (1) |
| `api/HisBedRoom/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBedRoomList (1) |
| `api/HisBedRoom/Get` | riêng | 5 | 0 | 5 | `HIS_BED_ROOM` | 8 | HisImportBed (3), CallPatientDepartment (1), CallPatientExam (1), DashboardTreatmentBedRoom (1), ExpMestAggregate (1), HisImportBedRoom (1), HisImportTreatmentRoom (1), HisServiceChangeReqList (1) |
| `api/HisBedRoom/GetView` | chung | 6 | 9 | 56 | `V_HIS_BED_ROOM` | 37 | BedHistory (10), ExroRoomImport (5), AssignService (4), BedRoomPartial (4), BedRoomWithIn (3), ExroRoom (3), HisBedMapping (3), AssignBed (2), BedBsty (2), DrugUsageAnalysis (2), HIS.UC.Hospitalize (2), HisBedRoomIn (2), HisCoTreatmentReceive (2), LocalCacheManager (2), PublicMedicineGeneral (2), TreatmentFinish (2), AssignNoneMediService (1), AssignNutrition (1), AssignNutritionRefectory (1), CallPatientDepartment (1), ExecuteBedRoomSummary (1), HIS.UC.FormType (1), HIS.UC.PatientSelect (1), HisBed (1), HisBedRoomList (1), HisTreatmentRoom (1), Hospitalize (1), Library.FormMedicalRecord (1), PublicServiceBedRoom (1), ReportAll (1), ReportCountTreatment (1), ReportCreate (1), ReportTypeList (1), SAR.Desktop.Plugins.SarRetyFofi (1), TreatmentBedRoomList (1), TreatmentHistory (1), WaitingScreenPttt (1) |
| `api/HisBedRoom/GetView1` | riêng | 4 | 0 | 0 | — | 2 | BedRoomWithIn (3), BedMapView (1) |
| `api/HisBedRoom/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBedRoomList (1) |
| `api/HisBedServiceReq/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisBedServiceReq/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisBedServiceType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisBedServiceType (2) |
| `api/HisBedServiceType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBedServiceType (1) |
| `api/HisBedServiceType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBedServiceType (1) |
| `api/HisBedServiceType/Get` | chung | 0 | 4 | 0 | — | 1 | HisBedServiceType (4) |
| `api/HisBedServiceType/GetView` | chung | 0 | 2 | 0 | — | 2 | BedLog (1), HisBedServiceType (1) |
| `api/HisBedServiceType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBedServiceType (1) |
| `api/HisBedType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisBedType (2) |
| `api/HisBedType/Create` | chung | 0 | 1 | 0 | — | 1 | HisBedType (1) |
| `api/HisBedType/Delete` | chung | 0 | 1 | 0 | — | 1 | HisBedType (1) |
| `api/HisBedType/Get` | chung | 2 | 3 | 2 | `HIS_BED_TYPE` | 5 | HisBedType (2), HisImportBed (2), BedBsty (1), HisBed (1), HisPtttGroup (1) |
| `api/HisBedType/Update` | chung | 0 | 1 | 0 | — | 1 | HisBedType (1) |
| `api/HisBhytBlacklist/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBhytBlacklist (1) |
| `api/HisBhytBlacklist/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBhytBlacklist (1) |
| `api/HisBhytBlackList/Get` | riêng | 1 | 0 | 0 | — | 1 | HisBhytBlacklist (1) |
| `api/HisBhytBlacklist/Get` | chung | 0 | 2 | 6 | `HIS_BHYT_BLACKLIST` | 6 | HisBhytBlacklist (2), LocalCacheManager (2), CallPatientTypeAlter (1), HIS.UC.UCHeniInfo (1), Register (1), RegisterV2 (1) |
| `api/HisBhytBlacklist/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBhytBlacklist (1) |
| `api/HisBhytParam/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBHYTParam (1) |
| `api/HisBhytParam/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBHYTParam (1) |
| `api/HisBhytParam/Get` | riêng | 2 | 1 | 5 | `HIS_BHYT_PARAM` | 8 | AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), AssignService (1), His.UC.UCHein (1), HIS.UC.UCHeniInfo (1), HisBHYTParam (1) |
| `api/HisBhytParam/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBHYTParam (1) |
| `api/HisBhytWhitelist/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBhytWhitelist (1) |
| `api/HisBhytWhitelist/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBhytWhitelist (1) |
| `api/HisBhytWhiteList/Get` | riêng | 3 | 0 | 0 | — | 3 | HIS.Desktop (1), HIS.UC.UCPatientRaw (1), HisBhytBlacklist (1) |
| `api/HisBhytWhitelist/Get` | chung | 1 | 2 | 16 | `HIS_BHYT_WHITELIST` | 11 | HisBhytWhitelist (3), Register (3), RegisterV2 (3), HIS.UC.UCPatientRaw (2), LocalCacheManager (2), CallPatientTypeAlter (1), HIS.UC.UCHeniInfo (1), HisPatientClassify (1), Library.CheckHeinGOV (1), RegisterV3 (1), RegisterVaccination (1) |
| `api/HisBhytWhitelist/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBhytWhitelist (1) |
| `api/HisBid/Approve` | riêng | 1 | 0 | 0 | — | 1 | HisBidList (1) |
| `api/HisBid/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisBidList (2) |
| `api/HisBid/Create` | chung | 1 | 1 | 0 | — | 2 | BidCreate (1), HisImportBid (1) |
| `api/HisBid/Delete` | chung | 0 | 1 | 0 | — | 1 | HisBidList (1) |
| `api/HisBid/Get` | chung | 8 | 4 | 4 | `HIS_BID` | 14 | AnticipateCreate (2), MediStockSummary (2), AnticipateCreateV2 (1), AnticipateUpdate (1), BidCreate (1), BidRegulation (1), BidUpdate (1), BloodList (1), HIS.UC.FormType (1), HisMedicalContractImport (1), HisMedicalContractList (1), ManuImpMestUpdate (1), MaterialList (1), MedicineList (1) |
| `api/HisBid/GetView` | chung | 4 | 1 | 0 | — | 5 | HisBidList (1), HisImportMestMedicine (1), ListPresBloodConfirm (1), ManuImpMestUpdate (1), MobaImpMestList (1) |
| `api/HisBid/GetView1` | riêng | 2 | 0 | 0 | — | 2 | HisMedicalContractCreate (1), ImpMestCreate (1) |
| `api/HisBid/GetViewBySupplier` | riêng | 2 | 0 | 0 | — | 1 | ManuImpMestUpdate (2) |
| `api/HisBid/Unapprove` | riêng | 1 | 0 | 0 | — | 1 | HisBidList (1) |
| `api/HisBid/Update` | riêng | 1 | 0 | 0 | — | 1 | BidUpdate (1) |
| `api/HisBidBloodType/Get` | riêng | 1 | 0 | 0 | — | 1 | ImportBlood (1) |
| `api/HisBidBloodType/GetView` | chung | 2 | 2 | 0 | — | 4 | AnticipateCreate (1), BidCreate (1), BidDetail (1), BidUpdate (1) |
| `api/HisBidForm/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisBidForm (2) |
| `api/HisBidForm/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBidForm (1) |
| `api/HisBidForm/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBidForm (1) |
| `api/HisBidForm/Get` | riêng | 3 | 2 | 0 | — | 4 | HisBidForm (2), BidCreate (1), BidUpdate (1), HisImportBid (1) |
| `api/HisBidForm/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBidForm (1) |
| `api/HisBidMaterialType/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | BidDetail (2) |
| `api/HisBidMaterialType/Get` | riêng | 1 | 0 | 2 | `HIS_BID_MATERIAL_TYPE` | 2 | ImpMestCreate (2), HisMedicalContractCreate (1) |
| `api/HisBidMaterialType/get` | riêng | 1 | 0 | 0 | — | 1 | BidCreate (1) |
| `api/HisBidMaterialType/GetView` | chung | 11 | 10 | 0 | — | 12 | ImpMestCreate (6), AnticipateCreate (2), BidCreate (2), BidUpdate (2), ManuImpMestUpdate (2), AnticipateCreateV2 (1), AnticipateUpdate (1), BidDetail (1), HisMedicalContractCreate (1), HisMedicalContractImport (1), ImpMestLookup (1), ImpMestViewDetail (1) |
| `api/HisBidMatyAdjust/Create` | riêng | 1 | 0 | 0 | — | 1 | BidRegulation (1) |
| `api/HisBidMatyAdjust/Delete` | riêng | 1 | 0 | 0 | — | 1 | BidRegulation (1) |
| `api/HisBidMatyAdjust/Get` | riêng | 2 | 0 | 0 | — | 2 | BidRegulation (1), BidUpdate (1) |
| `api/HisBidMatyAdjust/GetView` | riêng | 1 | 0 | 0 | — | 1 | BidRegulation (1) |
| `api/HisBidMatyAdjust/Update` | riêng | 1 | 0 | 0 | — | 1 | BidRegulation (1) |
| `api/HisBidMedicineType/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | BidDetail (2) |
| `api/HisBidMedicineType/Get` | riêng | 1 | 0 | 2 | `HIS_BID_MEDICINE_TYPE` | 2 | ImpMestCreate (2), HisMedicalContractCreate (1) |
| `api/HisBidMedicineType/get` | riêng | 1 | 0 | 0 | — | 1 | BidCreate (1) |
| `api/HisBidMedicineType/GetView` | chung | 11 | 9 | 0 | — | 12 | ImpMestCreate (6), AnticipateCreate (2), BidUpdate (2), ManuImpMestUpdate (2), AnticipateCreateV2 (1), AnticipateUpdate (1), BidCreate (1), BidDetail (1), HisMedicalContractCreate (1), HisMedicalContractImport (1), ImpMestLookup (1), ImpMestViewDetail (1) |
| `api/HisBidMetyAdjust/Create` | riêng | 1 | 0 | 0 | — | 1 | BidRegulation (1) |
| `api/HisBidMetyAdjust/Delete` | riêng | 1 | 0 | 0 | — | 1 | BidRegulation (1) |
| `api/HisBidMetyAdjust/Get` | riêng | 2 | 0 | 0 | — | 2 | BidRegulation (1), BidUpdate (1) |
| `api/HisBidMetyAdjust/GetView` | riêng | 1 | 0 | 0 | — | 1 | BidRegulation (1) |
| `api/HisBidMetyAdjust/Update` | riêng | 1 | 0 | 0 | — | 1 | BidRegulation (1) |
| `api/HisBidType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisBidType (2) |
| `api/HisBidType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBidType (1) |
| `api/HisBidType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBidType (1) |
| `api/HisBidType/Get` | riêng | 4 | 2 | 1 | `HIS_BID_TYPE` | 6 | HisBidType (2), BidCreate (1), BidUpdate (1), HIS.UC.FormType (1), HisImportBid (1), ReportAll (1) |
| `api/HisBidType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBidType (1) |
| `api/HisBill/Cancel` | chung | 1 | 0 | 0 | — | 1 | TransactionBillCancel (1) |
| `api/HisBill/Create` | chung | 0 | 1 | 0 | — | 1 | BillTransferAccounting (1) |
| `api/HisBill/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisBill/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisBill/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisBillFund/Get` | riêng | 7 | 0 | 0 | — | 7 | AdjustmentTransaction (1), CreateTransReqQR (1), ExpMestSaleTransactionList (1), Transaction (1), TransactionBill (1), TransactionBillKiosk (1), TransactionList (1) |
| `api/HisBillFund/GetView` | riêng | 2 | 0 | 0 | — | 2 | TransactionBill (1), TransactionBillTwoInOne (1) |
| `api/HisBillGoods/Get` | riêng | 26 | 0 | 0 | — | 13 | TransactionList (8), CreateTransReqQR (4), TransactionBillOther (3), ExpMestSaleTransactionList (2), ElectronicBillTotal (1), ExpMestSaleCreate (1), ExpMestViewDetail (1), ImpMestLookup (1), ImpMestViewDetail (1), MedicineSaleBill (1), PharmacyCashier (1), TransactionBillListPrint (1), TransactionBillTwoInOne (1) |
| `api/HisBirthCertBook/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisBirthCertBook (2) |
| `api/HisBirthCertBook/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBirthCertBook (1) |
| `api/HisBirthCertBook/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBirthCertBook (1) |
| `api/HisBirthCertBook/Get` | riêng | 0 | 3 | 0 | — | 1 | HisBirthCertBook (3) |
| `api/HisBirthCertBook/GetView` | riêng | 1 | 0 | 0 | — | 1 | InfantInformation (1) |
| `api/HisBirthCertBook/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBirthCertBook (1) |
| `api/HisBlood/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | BloodList (2) |
| `api/HisBlood/Get` | chung | 7 | 1 | 0 | — | 6 | ExpMestViewDetail (3), BloodList (1), ExpMestChmsCreate (1), ExpMestChmsUpdate (1), HIS.UC.FormType (1), ImportBlood (1) |
| `api/HisBlood/GetInStockBloodWithTypeTree` | riêng | 4 | 0 | 0 | — | 3 | MediStockSummary (2), AnticipateCreateV2 (1), MediStockSummaryWithImpExp (1) |
| `api/HisBlood/GetView` | chung | 7 | 3 | 1 | `V_HIS_BLOOD` | 9 | BloodList (2), ExportBlood (2), BrowseExportTicket (1), ConfirmPresBlood (1), ExpMestOtherExport (1), HisAssignBlood (1), HisBloodPaty (1), ImportBlood (1), MediStockPeriod (1) |
| `api/HisBlood/Update` | riêng | 1 | 0 | 0 | — | 1 | BloodList (1) |
| `api/HisBloodABO/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisBloodAbo/Get` | riêng | 7 | 2 | 59 | `HIS_BLOOD_ABO` | 25 | ImportBlood (15), HisAssignBlood (7), CreatePatientList (4), ServiceExecute (4), SurgServiceReqExecute (4), ExpMestChmsCreate (3), ExpMestChmsUpdate (3), HIS.UC.PlusInfo (3), PatientUpdate (3), BloodList (2), ExpBloodChmsCreate (2), ExpMestViewDetail (2), LocalCacheManager (2), PatientInfo (2), Register (2), BrowseExportTicket (1), ConfirmPresBlood (1), ExpMestDepaCreate (1), ExpMestDetailBCS (1), ExportBlood (1), HisBloodTypePreparations (1), HisCheckBeforeTransfusionBlood (1), HisSereServPtttTemp (1), Patient (1), ScnPersonalHealth (1) |
| `api/HisBloodGiver/Get` | riêng | 2 | 0 | 2 | `HIS_BLOOD_GIVER` | 4 | BloodList (1), ExpMestOtherExport (1), ExpMestViewDetail (1), ImportBlood (1) |
| `api/HisBloodGiver/Update` | riêng | 1 | 0 | 0 | — | 1 | BloodList (1) |
| `api/HisBloodGroup/ChangeLock` | riêng | 0 | 1 | 0 | — | 1 | HisBloodGroup (1) |
| `api/HisBloodGroup/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBloodGroup (1) |
| `api/HisBloodGroup/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBloodGroup (1) |
| `api/HisBloodGroup/Get` | riêng | 2 | 2 | 1 | `HIS_BLOOD_GROUP` | 4 | HisBloodGroup (2), HisBloodType (1), HisCheckBeforeTransfusionBlood (1), HisImportBloodType (1) |
| `api/HisBloodGroup/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBloodGroup (1) |
| `api/HisBloodPaty/ChangeLock` | riêng | 0 | 1 | 0 | — | 1 | HisBloodPaty (1) |
| `api/HisBloodPaty/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBloodPaty (1) |
| `api/HisBloodPaty/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBloodPaty (1) |
| `api/HisBloodPaty/Get` | riêng | 2 | 0 | 0 | — | 1 | ExportBlood (2) |
| `api/HisBloodPaty/GetView` | riêng | 1 | 2 | 0 | — | 1 | HisBloodPaty (3) |
| `api/HisBloodPaty/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBloodPaty (1) |
| `api/HisBloodRh/Get` | chung | 7 | 3 | 56 | `HIS_BLOOD_RH` | 27 | ImportBlood (13), HisAssignBlood (7), ServiceExecute (4), CreatePatientList (3), ExpMestChmsCreate (3), ExpMestChmsUpdate (3), HIS.UC.PlusInfo (3), PatientUpdate (3), SurgServiceReqExecute (3), BloodList (2), ExpBloodChmsCreate (2), ExpMestViewDetail (2), LocalCacheManager (2), PatientInfo (2), Register (2), BrowseExportTicket (1), ConfirmPresBlood (1), ExpMestDepaCreate (1), ExpMestDetailBCS (1), ExportBlood (1), HIS.UC.FormType (1), HisBloodTypePreparations (1), HisCheckBeforeTransfusionBlood (1), HisSereServPtttTemp (1), Patient (1), ReportAll (1), ScnPersonalHealth (1) |
| `api/HisBloodType/ChangeLock` | chung | 0 | 2 | 0 | — | 1 | HisBloodType (2) |
| `api/HisBloodType/Create` | chung | 0 | 1 | 0 | — | 1 | HisBloodType (1) |
| `api/HisBloodType/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportBloodType (1) |
| `api/HisBloodType/Delete` | chung | 0 | 1 | 0 | — | 1 | HisBloodType (1) |
| `api/HisBloodType/Get` | chung | 11 | 6 | 21 | `HIS_BLOOD_TYPE` | 16 | BrowseExportTicket (6), HisAssignBlood (6), HisBloodType (5), ConfirmPresBlood (4), ImportBlood (4), BloodList (2), LocalCacheManager (2), ExpMestDepaCreate (1), ExportBlood (1), HIS.UC.FormType (1), HisBloodPaty (1), HisBloodTypeVolume (1), HisBltyService (1), HisCheckBeforeTransfusionBlood (1), HisImportBid (1), ReportAll (1) |
| `api/HisBloodType/GetInStockBloodType` | chung | 5 | 3 | 0 | — | 7 | ExpMestChmsCreate (2), AnticipateCreate (1), AnticipateUpdate (1), BloodTypeInStock (1), ExpBloodChmsCreate (1), ExpMestChmsUpdate (1), ExpMestDepaCreate (1) |
| `api/HisBloodType/GetView` | chung | 1 | 3 | 52 | `V_HIS_BLOOD_TYPE` | 22 | ExpMestViewDetail (6), ImportBlood (6), ExpMestChmsCreate (4), ExpMestChmsUpdate (4), BidUpdate (3), HisImportBloodType (3), ImpMestLookup (3), ImpMestViewDetail (3), AnticipateCreate (2), AnticipateCreateV2 (2), AnticipateUpdate (2), BidCreate (2), ExpMestDepaCreate (2), ExpMestDetailBCS (2), HisBloodType (2), LocalCacheManager (2), MediStockSummary (2), MediStockSummaryWithImpExp (2), AntibioticRequestList (1), HisExportMestMedicine (1), HisServicePatyList (1), ServiceReqList (1) |
| `api/HisBloodType/GetView1` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisBloodType/Update` | chung | 0 | 1 | 0 | — | 1 | HisBloodType (1) |
| `api/HisBloodVolume/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisBloodVolume (2) |
| `api/HisBloodVolume/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBloodVolume (1) |
| `api/HisBloodVolume/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBloodVolume (1) |
| `api/HisBloodVolume/Get` | riêng | 6 | 3 | 7 | `HIS_BLOOD_VOLUME` | 10 | ImportBlood (4), HisBloodVolume (3), HisAssignBlood (2), BloodList (1), BrowseExportTicket (1), ConfirmPresBlood (1), ExportBlood (1), HisBloodType (1), HisBloodTypeVolume (1), HisImportBloodType (1) |
| `api/HisBloodVolume/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisBloodVolume/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBloodVolume (1) |
| `api/HisBltyPreparations/Create` | riêng | 1 | 0 | 0 | — | 1 | HisBloodTypePreparations (1) |
| `api/HisBltyPreparations/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisBloodTypePreparations (1) |
| `api/HisBltyPreparations/Get` | riêng | 3 | 0 | 0 | — | 2 | BrowseExportTicket (2), HisBloodTypePreparations (1) |
| `api/HisBltyPreparations/Update` | riêng | 1 | 0 | 0 | — | 1 | HisBloodTypePreparations (1) |
| `api/HisBltyService/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBltyService (1) |
| `api/HisBltyService/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBltyService (1) |
| `api/HisBltyService/GetView` | riêng | 0 | 2 | 0 | — | 1 | HisBltyService (2) |
| `api/HisBltyService/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBltyService (1) |
| `api/HisBltyVolume/Create` | riêng | 1 | 0 | 0 | — | 1 | HisBloodTypeVolume (1) |
| `api/HisBltyVolume/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisBloodTypeVolume (1) |
| `api/HisBltyVolume/Get` | riêng | 1 | 1 | 0 | — | 2 | HisBloodTypeVolume (1), ImportBlood (1) |
| `api/HisBltyVolume/Update` | riêng | 1 | 0 | 0 | — | 1 | HisBloodTypeVolume (1) |
| `api/HisBodyPart/Changelock` | riêng | 0 | 2 | 0 | — | 1 | BodyParts (2) |
| `api/HisBodyPart/Create` | riêng | 0 | 1 | 0 | — | 1 | BodyParts (1) |
| `api/HisBodyPart/Delete` | riêng | 0 | 1 | 0 | — | 1 | BodyParts (1) |
| `api/HisBodyPart/Get` | riêng | 1 | 1 | 2 | `HIS_BODY_PART` | 3 | ServiceExecute (2), BodyParts (1), HisService (1) |
| `api/HisBodyPart/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisBodyPart/Update` | riêng | 0 | 1 | 0 | — | 1 | BodyParts (1) |
| `api/HisBornPosition/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisBornPosition (2) |
| `api/HisBornPosition/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBornPosition (1) |
| `api/HisBornPosition/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBornPosition (1) |
| `api/HisBornPosition/Get` | chung | 0 | 2 | 3 | `HIS_BORN_POSITION` | 3 | HisBornPosition (2), LocalCacheManager (2), InfantInformation (1) |
| `api/HisBornPosition/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisBornPosition/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBornPosition (1) |
| `api/HisBornResult/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisBornResult (2) |
| `api/HisBornResult/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBornResult (1) |
| `api/HisBornResult/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBornResult (1) |
| `api/HisBornResult/Get` | chung | 0 | 2 | 4 | `HIS_BORN_RESULT` | 4 | HisBornResult (2), LocalCacheManager (2), InfantInformation (1), MchTreatmentExamService (1) |
| `api/HisBornResult/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisBornResult/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBornResult (1) |
| `api/HisBornType/Get` | chung | 0 | 0 | 4 | `HIS_BORN_TYPE` | 3 | LocalCacheManager (2), InfantInformation (1), Patient (1) |
| `api/HisBranch/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisBranch (2) |
| `api/HisBranch/Create` | riêng | 0 | 1 | 0 | — | 1 | HisBranch (1) |
| `api/HisBranch/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBranch (1) |
| `api/HisBranch/Get` | chung | 10 | 8 | 230 | `HIS_BRANCH` | 115 | Library.PrintBordereau (28), TransactionList (7), HisServicePatyList (6), TransactionBill (6), AdjustmentTransaction (5), ChooseRoom (5), CreateTransReqQR (5), ExamServiceReqExecute (5), ExportXml3220 (5), ExportXmlQD4210 (5), SurgServiceReqExecute (5), TreatmentList (5), His.UC.UCHein (4), TransactionBillTwoInOne (4), TYT.Desktop.Plugins.TYTGDSK (4), BedRoomPartial (3), EmpUser (3), EnterKskInfomantionVer2 (3), ExportXml2076 (3), ExportXmlQD130 (3), HIS.Desktop (3), HIS.Desktop.ModuleExt (3), HisBranch (3), HisBranchTime (3), Library.FormMedicalRecord (3), MchTreatmentExamService (3), MedicineSaleBill (3), RegisterExamKiosk (3), DebtManager (2), EInvoiceCreate (2), ElectronicBillTotal (2), ExportXml (2), ExpXml4210ObOtherBHYT (2), HIS.Desktop.Utility (2), HIS.UC.ExamTreatmentFinish (2), HisDepartment (2), HisImportConfig (2), HisMachine (2), InsuranceExpertise (2), InvoiceBook (2), InvoiceCreate (2), InvoiceCreateForTreatment (2), KskContract (2), KskSyncList (2), LocalCacheManager (2), MedicineVaccinBill (2), ModuleControlVisible (2), ServicePatyListImport (2), ServiceReqList (2), TransactionBillOther (2), TreatmentFinish (2), AggregateAndIssuePrescriptionOrderNumber (1), AnalyzeMedicalImage (1), AssignPrescriptionPK (1), CallPatientExam (1), CallPatientTypeAlter (1), ContentSubclinical (1), DeathInformationList (1), Debate (1), DepartmentExpeMaty (1), EnterKskInfomantion (1), EstablishButtonPrint (1), ExaminationReqEdit (1), ExpMestSaleTransactionList (1), FinancePeriod (1), HIS.Desktop.LocalStorage.BackendData (1), HIS.Desktop.LocalStorage.ConfigHideControl (1), HIS.Desktop.LocalStorage.HisConfig (1), HIS.UC.FormType (1), HIS.UC.TreatmentFinish (1), HIS.UC.UCPatientRaw (1), HisAppointmentPeriod (1), HisConfig (1), HisConfigCode (1), HisDeathCertBook (1), HisDocumentBook (1), HisExportMestMedicine (1), HisImportServicePaty (1), HisImportXmlAdjust (1), HisProgram (1), HisService (1), HisServiceHein (1), HisTranPatiOutInfo (1), HisTranPatiToInfo (1), Hospitalize (1), Import (1), ImportDepartment (1), InfantInformationList (1), InfectiousDiseaseReport (1), InformationAllowGoHome (1), InterconnectionPrescription (1), KioskInformation (1), KskSyncListQD831 (1), Library.ConnectWhoCnd (1), Library.EmrGenerate (1), Library.XmlPrecheck (1), MedicineMediStockSummaryVertical (1), PrescriptionAbsentList (1), RegisterReqNumOrder (1), ReportAll (1), ReportCountTreatment (1), SdaLicense (1), SereServTein (1), SessionInfo (1), SupportRequestManagement (1), TestServiceReqExcute (1), Transaction (1), TransactionCancel (1), TransactionDebt (1), TransactionDebtCollect (1), TYT.Desktop.Plugins.TytDeathCreate (1), TYT.Desktop.Plugins.TytHivCreate (1), TYTFetusAbortion (1), TYTNerves (1), XMLViewer130 (1) |
| `api/HisBranch/Update` | riêng | 0 | 2 | 0 | — | 1 | HisBranch (2) |
| `api/HisBranchTime/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisBranchTime (2) |
| `api/HisBranchTime/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisBranchTime/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisBranchTime (1) |
| `api/HisBranchTime/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisBranchTime (1) |
| `api/HisBranchTime/Get` | riêng | 2 | 1 | 0 | — | 3 | HIS.UC.UCOtherServiceReqInfo (1), HisBranchTime (1), Register (1) |
| `api/HisBranchTime/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisBranchTime (1) |
| `api/HisBranchTime/Update` | riêng | 0 | 1 | 0 | — | 1 | HisBranchTime (1) |
| `api/HisCacheMonitor/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisCacheMonitor (2) |
| `api/HisCacheMonitor/Create` | chung | 1 | 3 | 0 | — | 3 | HisCacheMonitor (2), ChanelManager (1), HIS.Desktop.Library.CacheClient (1) |
| `api/HisCacheMonitor/Delete` | chung | 0 | 1 | 0 | — | 1 | HisCacheMonitor (1) |
| `api/HisCacheMonitor/Get` | chung | 1 | 5 | 1 | `HIS_CACHE_MONITOR` | 4 | HisCacheMonitor (4), ChanelManager (1), HIS.Desktop (1), HIS.Desktop.Library.CacheClient (1) |
| `api/HisCacheMonitor/Update` | chung | 1 | 3 | 0 | — | 3 | HisCacheMonitor (2), ChanelManager (1), HIS.Desktop.Library.CacheClient (1) |
| `api/HisCancelReason/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisCancelReason (2) |
| `api/HisCancelReason/Create` | riêng | 1 | 0 | 0 | — | 1 | HisCancelReason (1) |
| `api/HisCancelReason/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisCancelReason (1) |
| `api/HisCancelReason/Get` | riêng | 3 | 0 | 1 | `HIS_CANCEL_REASON` | 2 | HisCancelReason (2), TransactionCancel (2) |
| `api/HisCancelReason/Update` | riêng | 1 | 0 | 0 | — | 1 | HisCancelReason (1) |
| `api/HisCard/CreateByMSCode` | riêng | 0 | 1 | 0 | — | 1 | RegisterV2 (1) |
| `api/HisCard/CreateOrUpdate` | riêng | 1 | 0 | 0 | — | 1 | PatientUpdateCard (1) |
| `api/HisCard/Get` | riêng | 21 | 2 | 0 | — | 17 | RegisterExamKiosk (3), TransactionBill (3), PatientUpdate (2), TransactionBillTwoInOne (2), AssignPrescriptionPK (1), DepositService (1), DepositServiceKiosk (1), ExecuteRoom (1), HisServiceChangeReqList (1), Library.PrintServiceReq (1), RepayService (1), ServiceReqList (1), SurgServiceReqExecute2 (1), TransactionBillKiosk (1), TransactionDeposit (1), TransactionRepay (1), TreatmentList (1) |
| `api/HisCard/GetCardSdoByCode` | riêng | 6 | 4 | 0 | — | 5 | RegisterExamKiosk (4), PatientUpdate (2), Register (2), HIS.UC.UCPatientRaw (1), RegisterV2 (1) |
| `api/HisCard/GetCardSdoByMsCode` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisCard/GetCardSdoByPhone` | riêng | 1 | 0 | 0 | — | 1 | HIS.UC.AddressCombo (1) |
| `api/HisCard/GetView` | riêng | 1 | 0 | 0 | — | 1 | HisPatient (1) |
| `api/HisCard/GetViewByCode` | chung | 1 | 1 | 0 | — | 2 | PatientUpdateCard (1), RegisterNumber (1) |
| `api/HisCare/Create` | chung | 0 | 2 | 0 | — | 1 | CareCreate (2) |
| `api/HisCare/Delete` | chung | 0 | 2 | 0 | — | 2 | CareSlipList (1), HisCareSum (1) |
| `api/HisCare/Get` | chung | 0 | 11 | 0 | — | 8 | CareCreate (2), CareSlipList (2), ExamServiceReqExecute (2), ApprovalExamSpecialist (1), HisCareSum (1), HisTrackingList (1), TrackingCreate (1), TrackingInMediRecord (1) |
| `api/HisCare/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisCare/Update` | chung | 0 | 1 | 0 | — | 1 | CareCreate (1) |
| `api/HisCare/UpdateWithDhst` | riêng | 1 | 0 | 0 | — | 1 | CareCreate (1) |
| `api/HisCareDetail/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisCareDetail/Delete` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisCareDetail/Get` | riêng | 1 | 0 | 0 | — | 1 | CareCreate (1) |
| `api/HisCareDetail/GetView` | chung | 0 | 11 | 0 | — | 8 | CareCreate (3), ExamServiceReqExecute (2), ApprovalExamSpecialist (1), CareSlipList (1), HisCareSum (1), HisTrackingList (1), TrackingCreate (1), TrackingInMediRecord (1) |
| `api/HisCareDetail/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisCareer/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisCareer (2) |
| `api/HisCareer/Create` | riêng | 0 | 1 | 0 | — | 1 | HisCareer (1) |
| `api/HisCareer/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisCareer (1) |
| `api/HisCareer/Get` | chung | 3 | 5 | 65 | `HIS_CAREER` | 29 | HIS.UC.UCPatientRaw (9), Register (8), PatientInfo (6), PatientUpdate (5), HisCareer (4), ImportBlood (4), RegisterV2 (4), CreatePatientList (3), RegisterExamKiosk (3), RegisterV3 (3), BloodList (2), HIS.Desktop.Print (2), InfectiousDiseaseReport (2), LocalCacheManager (2), RegisterVaccination (2), CallPatientTypeAlter (1), HIS.Desktop (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.FormType (1), HIS.UC.Hospitalize (1), HIS.UC.TreatmentFinish (1), HisBhytWhitelist (1), HisImportCareer (1), HisImportKsk (1), HisImportPatient (1), Library.RegisterConfig (1), Patient (1), ReportAll (1), TreatmentFinish (1) |
| `api/HisCareer/ImportList` | riêng | 1 | 0 | 0 | — | 1 | HisImportCareer (1) |
| `api/HisCareer/Update` | riêng | 0 | 1 | 0 | — | 1 | HisCareer (1) |
| `api/HisCareerTitle/Changelock` | riêng | 0 | 2 | 0 | — | 1 | CareerTitle (2) |
| `api/HisCareerTitle/Create` | riêng | 0 | 1 | 0 | — | 1 | CareerTitle (1) |
| `api/HisCareerTitle/Delete` | riêng | 0 | 1 | 0 | — | 1 | CareerTitle (1) |
| `api/HisCareerTitle/Get` | riêng | 0 | 1 | 4 | `HIS_CAREER_TITLE` | 4 | EmpUser (2), CareerTitle (1), HisAdr (1), HisImportEmpUser (1) |
| `api/HisCareerTitle/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisCareerTitle/Update` | riêng | 0 | 1 | 0 | — | 1 | CareerTitle (1) |
| `api/HisCareLevel/Create` | riêng | 0 | 1 | 0 | — | 1 | HisCareLevel (1) |
| `api/HisCareLevel/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisCareLevel (1) |
| `api/HisCareLevel/Get` | riêng | 0 | 2 | 4 | `HIS_CARE_LEVEL` | 4 | BedRoomPartial (2), HisCareLevel (2), BedRoomWithIn (1), DashboardTreatmentBedRoom (1) |
| `api/HisCareLevel/Lock` | riêng | 0 | 1 | 0 | — | 1 | HisCareLevel (1) |
| `api/HisCareLevel/Unlock` | riêng | 0 | 1 | 0 | — | 1 | HisCareLevel (1) |
| `api/HisCareLevel/Update` | riêng | 0 | 1 | 0 | — | 1 | HisCareLevel (1) |
