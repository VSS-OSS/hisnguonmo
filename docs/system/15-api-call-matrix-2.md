# Phụ lục ma trận tham chiếu API — phần 2/7

> Phạm vi: 625 URI, từ `api/HisCarerCard/CancelLost` đến `api/HisFormTypeCfgData/Update` · Nguồn: toàn bộ tệp mã nguồn trong repo · Mức xác minh: Sinh tự động từ nguồn ngày 29/10/2026; chỉ tính tệp được biên dịch

Đây là phụ lục dữ liệu của [15-api-call-matrix.md](15-api-call-matrix.md). Ý nghĩa các cột, cách tra và cách sinh lại xem ở file đó. Sắp theo URI, không phân biệt hoa thường.

## Danh sách

| URI | Danh mục | Chuỗi | Hằng | Cache | Kiểu cache | Số module | Module (số chỗ) |
|---|---|---|---|---|---|---|---|
| `api/HisCarerCard/CancelLost` | riêng | 1 | 0 | 0 | — | 1 | HisCarerCard (1) |
| `api/HiscarerCard/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisCarerCard (2) |
| `api/HisCarerCard/Create` | riêng | 1 | 0 | 0 | — | 1 | HisCarerCard (1) |
| `api/HisCarerCard/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisCarerCardImport (1) |
| `api/HisCarerCard/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisCarerCard (1) |
| `api/HisCarerCard/Get` | riêng | 3 | 0 | 0 | — | 2 | HisCarerCard (2), HisCarerCardImport (1) |
| `api/HisCarerCard/GetView` | riêng | 1 | 0 | 0 | — | 1 | HisCarerCardBorrow (1) |
| `api/HisCarerCard/Lost` | riêng | 1 | 0 | 0 | — | 1 | HisCarerCard (1) |
| `api/HisCarerCard/Update` | riêng | 1 | 0 | 0 | — | 1 | HisCarerCard (1) |
| `api/HisCarerCardBorrow/Borrow` | riêng | 1 | 0 | 0 | — | 1 | HisCarerCardBorrow (1) |
| `api/HisCarerCardBorrow/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisCarerCardBorrow (1) |
| `api/HisCarerCardBorrow/GetView` | riêng | 2 | 0 | 0 | — | 2 | HisCarerCard (1), HisCarerCardBorrow (1) |
| `api/HisCarerCardBorrow/GiveBack` | riêng | 1 | 0 | 0 | — | 1 | HisCarerCardBorrow (1) |
| `api/HisCarerCardBorrow/Lost` | riêng | 1 | 0 | 0 | — | 1 | HisCarerCardBorrow (1) |
| `api/HisCarerCardBorrow/UnGiveBack` | riêng | 1 | 0 | 0 | — | 1 | HisCarerCardBorrow (1) |
| `api/HisCarerCardBorrow/UnLost` | riêng | 1 | 0 | 0 | — | 1 | HisCarerCardBorrow (1) |
| `api/HisCareSum/Create` | chung | 0 | 3 | 0 | — | 2 | CareSlipList (2), HisCareSum (1) |
| `api/HisCareSum/Delete` | chung | 0 | 2 | 0 | — | 2 | CareSlipList (1), HisCareSum (1) |
| `api/HisCareSum/Get` | riêng | 0 | 2 | 0 | — | 1 | HisCareSum (2) |
| `api/HisCareSum/GetView` | chung | 0 | 1 | 0 | — | 1 | CareSlipList (1) |
| `api/HisCareSum/Update` | chung | 0 | 3 | 0 | — | 2 | CareSlipList (2), HisCareSum (1) |
| `api/HisCareTemp/ChangeLock` | riêng | 1 | 0 | 0 | — | 1 | HisCareTemp (1) |
| `api/HisCareTemp/Create` | riêng | 2 | 0 | 0 | — | 2 | CareCreate (1), HisCareTemp (1) |
| `api/HisCareTemp/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisCareTemp (1) |
| `api/HisCareTemp/Get` | riêng | 3 | 0 | 0 | — | 2 | CareCreate (2), HisCareTemp (1) |
| `api/HisCareTemp/Update` | riêng | 1 | 0 | 0 | — | 1 | HisCareTemp (1) |
| `api/HisCareTempDetail/Get` | riêng | 3 | 0 | 0 | — | 2 | CareCreate (2), HisCareTemp (1) |
| `api/HisCareType/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | CareTypeList (2) |
| `api/HisCareType/Create` | chung | 1 | 1 | 0 | — | 2 | CareTypeAdd (1), CareTypeList (1) |
| `api/HisCareType/Delete` | riêng | 2 | 0 | 0 | — | 1 | CareTypeList (2) |
| `api/HisCareType/Get` | chung | 5 | 6 | 0 | — | 6 | CareTypeList (4), CareCreate (3), CareSlipList (1), HisCareSum (1), HisCareTemp (1), TrackingCreate (1) |
| `api/HisCareType/Update` | riêng | 1 | 0 | 0 | — | 1 | CareTypeList (1) |
| `api/HisCaroAccountBook/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisCaroAccountBook/CopyByAccountBook` | riêng | 1 | 0 | 0 | — | 1 | HisCaroAccountBook (1) |
| `api/HisCaroAccountBook/CopyByCashierRoom` | riêng | 1 | 0 | 0 | — | 1 | HisCaroAccountBook (1) |
| `api/HisCaroAccountBook/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisCaroAccountBook/CreateList` | riêng | 2 | 0 | 0 | — | 1 | HisCaroAccountBook (2) |
| `api/HisCaroAccountBook/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisCaroAccountBook/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | HisCaroAccountBook (2) |
| `api/HisCaroAccountBook/Get` | chung | 11 | 1 | 0 | — | 11 | HisCaroAccountBook (2), AccountBook (1), AdjustmentTransaction (1), DepositRequest (1), DrugStoreDebt (1), ExpMestSaleCreateV2 (1), MedicineSaleBill (1), MedicineVaccinBill (1), TransactionBill (1), TransactionBillOther (1), TransactionInfoEdit (1) |
| `api/HisCaroAccountBook/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisCaroAccountBook/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisCaroDepartment/CreateList` | riêng | 4 | 0 | 0 | — | 2 | CashierRoomDepartment (2), HIS.UC.CashierRoomDepartment (2) |
| `api/HisCaroDepartment/Delete` | riêng | 0 | 1 | 0 | — | 1 | HIS.UC.CashierRoomDepartment (1) |
| `api/HisCaroDepartment/DeleteList` | riêng | 3 | 0 | 0 | — | 2 | CashierRoomDepartment (2), HIS.UC.CashierRoomDepartment (1) |
| `api/HisCaroDepartment/Get` | riêng | 0 | 4 | 0 | — | 2 | CashierRoomDepartment (2), HIS.UC.CashierRoomDepartment (2) |
| `api/HisCashierAddConfig/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisCashierAddConfig (2) |
| `api/HisCashierAddConfig/Create` | riêng | 0 | 1 | 0 | — | 1 | HisCashierAddConfig (1) |
| `api/HisCashierAddConfig/CreateList` | riêng | 1 | 0 | 0 | — | 1 | ImportHisCashierAddCfg (1) |
| `api/HisCashierAddConfig/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisCashierAddConfig (1) |
| `api/HisCashierAddConfig/Get` | riêng | 0 | 1 | 1 | `HIS_CASHIER_ADD_CONFIG` | 2 | HisCashierAddConfig (1), ImportHisCashierAddCfg (1) |
| `api/HisCashierAddConfig/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisCashierAddConfig (1) |
| `api/HisCashierAddConfig/Update` | riêng | 0 | 1 | 0 | — | 1 | HisCashierAddConfig (1) |
| `api/HisCashierRoom/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisCashierRoom (2) |
| `api/HisCashierRoom/Create` | riêng | 0 | 1 | 0 | — | 1 | HisCashierRoom (1) |
| `api/HisCashierRoom/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisCashierRoom (1) |
| `api/HisCashierRoom/Get` | chung | 7 | 8 | 12 | `HIS_CASHIER_ROOM` | 21 | RegisterV2 (3), HisCashierRoom (2), Register (2), RegisterExamKiosk (2), TransactionList (2), CashierRoomDepartment (1), CreateTransReqQR (1), ExpMestSaleCreateV2 (1), HIS.Desktop (1), HIS.UC.CashierRoomDepartment (1), HisCaroAccountBook (1), HisMediStock (1), HisPayForm (1), HisServiceChangeReqList (1), ImportHisCashierAddCfg (1), LocalCacheManager (1), MPS.Processor.Mps000352 (1), RegisterV3 (1), RegisterVaccination (1), ReportAll (1), SessionInfo (1) |
| `api/HisCashierRoom/GetView` | chung | 9 | 2 | 79 | `V_HIS_CASHIER_ROOM` | 50 | ExpMestSaleTransactionList (6), TransactionDeposit (6), MedicineSaleBill (5), MedicineVaccinBill (5), AssignService (4), HisCashierAddConfig (4), AssignBed (3), AssignNutrition (3), HisMediStock (3), HisPatientPackage (3), TransactionList (3), DepositRequest (2), ExpMestSaleCreate (2), ExportXmlQD4210 (2), Library.ElectronicBill (2), Library.PrintServiceReqTreatment (2), Transaction (2), AccountBook (1), AdjustmentTransaction (1), CallPatientCashierV3 (1), CashCollect (1), DepositService (1), DrugStoreDebt (1), EInvoiceCreate (1), ExpMestSaleCreateV2 (1), ExpMestViewDetail (1), ExpXml4210ObOtherBHYT (1), HIS.Desktop (1), HIS.UC.FormType (1), HisBedRoomList (1), HisCashierRoom (1), HisExecuteRoom (1), HisImportMestMedicine (1), HisReceptionRoom (1), ImpMestLookup (1), ImpMestViewDetail (1), InsuranceExpertise (1), LocalCacheManager (1), PharmacyCashier (1), RegisterV2 (1), RepayService (1), ReportAll (1), SessionInfo (1), TransactionBill (1), TransactionBillDetail (1), TransactionBillOther (1), TransactionBillTwoInOne (1), TransactionCancel (1), TransactionDebt (1), TransactionDebtCollect (1) |
| `api/HisCashierRoom/Update` | riêng | 0 | 1 | 0 | — | 1 | HisCashierRoom (1) |
| `api/HisCashout/Create` | riêng | 1 | 0 | 0 | — | 1 | CashCollect (1) |
| `api/HisCashout/Delete` | riêng | 2 | 0 | 0 | — | 1 | CashCollect (2) |
| `api/HisCashout/Get` | riêng | 1 | 0 | 0 | — | 1 | CashCollect (1) |
| `api/HisCashout/Update` | riêng | 1 | 0 | 0 | — | 1 | CashCollect (1) |
| `api/HisChmsExpMest/Create` | chung | 1 | 1 | 0 | — | 2 | BaseCompensationBillCreate (1), ExpBloodChmsCreate (1) |
| `api/HisChmsExpMest/GetView` | chung | 0 | 3 | 0 | — | 1 | BaseCompensationBillCreate (3) |
| `api/HisChmsExpMest/GetView1` | chung | 0 | 2 | 0 | — | 2 | ApproveAggrExpMest (1), ChmsExpMestList (1) |
| `api/HisChmsExpMest/Update` | chung | 0 | 1 | 0 | — | 1 | ExpBloodChmsCreate (1) |
| `api/HisChmsImpMest/Create` | chung | 0 | 2 | 0 | — | 2 | ChmsExpMestList (1), ChmsImpMestList (1) |
| `api/HisChmsImpMest/GetView` | chung | 0 | 1 | 0 | — | 1 | ChmsImpMestList (1) |
| `api/HisConfig/ChangeLock` | riêng | 0 | 4 | 0 | — | 2 | HisConfig (2), HisConfigCode (2) |
| `api/HisConfig/Create` | riêng | 0 | 2 | 0 | — | 2 | HisConfig (1), HisConfigCode (1) |
| `api/HisConfig/Delete` | riêng | 0 | 2 | 0 | — | 2 | HisConfig (1), HisConfigCode (1) |
| `api/HisConfig/Get` | riêng | 8 | 6 | 60 | `HIS_CONFIG` | 52 | HisConfigCode (4), EnterKskInfomantionVer2 (3), ExportXml3220 (3), ExportXmlQD4210 (3), KskSyncList (3), AssignPaan (2), AssignServiceEdit (2), ExamServiceReqExecute (2), HisAssignBlood (2), HisImportConfig (2), RegisterExamKiosk (2), RequestDeposit (2), ServiceReqUpdateInstruction (2), TransactionBill (2), TransactionBillTwoInOne (2), TransactionList (2), AssignBed (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), AssignService (1), BedRoomPartial (1), DepositRequest (1), DepositService (1), ExecuteRoom (1), ExpMestChmsCreate (1), ExpMestSaleCreate (1), ExpMestViewDetail (1), ExportXml2076 (1), ExportXmlQD130 (1), HIS.Desktop.LocalStorage.HisConfig (1), HIS.UC.FormType (1), HIS.UC.ListDepositRequest (1), HisBedRoomList (1), HisCashierRoom (1), HisConfig (1), HisExecuteRoom (1), HisMediStock (1), HisPatientBankAccount (1), HisReceptionRoom (1), KskSyncListQD831 (1), Library.PrintBordereau (1), Library.PrintPrescription (1), Library.PrintServiceReq (1), Library.PrintServiceReqTreatment (1), Library.XmlPrecheck (1), MedicineSaleBill (1), MonitorMediStockDataError (1), MPS.Processor.Mps000276 (1), TransactionBillOther (1), TransactionDeposit (1), TreatmentFinish (1), VlgPortalLookup (1) |
| `api/HisConfig/GetView` | riêng | 1 | 1 | 1 | `V_HIS_CONFIG` | 1 | HisConfig (3) |
| `api/HisConfig/ResetAll` | chung | 0 | 2 | 0 | — | 1 | HIS.Desktop (2) |
| `api/HisConfig/Update` | riêng | 1 | 4 | 0 | — | 3 | HisConfig (3), HisConfigCode (1), MonitorMediStockDataError (1) |
| `api/HisConfig/UpdateList` | riêng | 1 | 2 | 0 | — | 2 | HisConfig (2), HisImportConfig (1) |
| `api/HisConfigGroup/Changelock` | riêng | 0 | 2 | 0 | — | 1 | HisConfigGroup (2) |
| `api/HisConfigGroup/Create` | riêng | 0 | 1 | 0 | — | 1 | HisConfigGroup (1) |
| `api/HisConfigGroup/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisConfigGroup (1) |
| `api/HisConfigGroup/Get` | riêng | 0 | 2 | 4 | `HIS_CONFIG_GROUP` | 3 | HisConfig (2), HisConfigGroup (2), HisImportConfig (2) |
| `api/HisConfigGroup/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisConfigGroup/Update` | riêng | 0 | 1 | 0 | — | 1 | HisConfigGroup (1) |
| `api/HisConsultationReg/GetView` | riêng | 1 | 0 | 0 | — | 1 | ConsultationRegList (1) |
| `api/HisConsultationReg/Update` | riêng | 3 | 0 | 0 | — | 1 | ConsultationRegList (3) |
| `api/HisConsultResultType/Get` | riêng | 0 | 1 | 0 | — | 1 | HisServiceConsult (1) |
| `api/HisContact/Delete` | riêng | 1 | 0 | 0 | — | 1 | ContactDeclaration (1) |
| `api/hisContact/Get` | riêng | 1 | 0 | 0 | — | 1 | ContactDeclaration (1) |
| `api/HisContactPoint/AddContactInfo` | riêng | 1 | 0 | 0 | — | 1 | ContactDeclaration (1) |
| `api/HisContactPoint/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisContactPointList (1) |
| `api/HisContactPoint/Get` | riêng | 5 | 0 | 0 | — | 1 | ContactDeclaration (5) |
| `api/HisContactPoint/GetView` | riêng | 1 | 1 | 0 | — | 2 | ContactDeclaration (1), HisContactPointList (1) |
| `api/HisContactPoint/Save` | riêng | 1 | 0 | 0 | — | 1 | ContactDeclaration (1) |
| `api/HisContactPoint/SetContactLevel` | riêng | 2 | 0 | 0 | — | 2 | ContactDeclaration (1), HisContactPointList (1) |
| `api/HisContraindication/Changelock` | riêng | 2 | 0 | 0 | — | 1 | HisContraindication (2) |
| `api/HisContraindication/Create` | riêng | 1 | 0 | 0 | — | 1 | HisContraindication (1) |
| `api/HisContraindication/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisContraindication (1) |
| `api/HisContraindication/Get` | riêng | 4 | 0 | 3 | `HIS_CONTRAINDICATION` | 5 | AssignPrescriptionPK (2), HisContraindication (2), ExamServiceReqExecute (1), MedicineTypeCreate (1), MPS.Processor.Mps000200 (1) |
| `api/HisContraindication/Update` | riêng | 1 | 0 | 0 | — | 1 | HisContraindication (1) |
| `api/HisCoTreatment/Create` | riêng | 0 | 1 | 0 | — | 1 | HisCoTreatmentCreate (1) |
| `api/HisCoTreatment/Delete` | riêng | 1 | 0 | 0 | — | 1 | TreatmentLog (1) |
| `api/HisCoTreatment/Finish` | riêng | 0 | 1 | 0 | — | 1 | HisCoTreatmentFinish (1) |
| `api/HisCoTreatment/Get` | riêng | 8 | 0 | 0 | — | 8 | AssignBed (1), AssignNoneMediService (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignService (1), AssignServiceEdit (1), SurgServiceReqExecute (1), TreatmentFinish (1) |
| `api/HisCoTreatment/GetView` | riêng | 4 | 0 | 0 | — | 4 | CoTreatmentList (1), HisCoTreatmentCreate (1), HisCoTreatmentFinish (1), TreatmentLog (1) |
| `api/HisCoTreatment/Receive` | riêng | 0 | 1 | 0 | — | 1 | HisCoTreatmentReceive (1) |
| `api/HisCoTreatment/Update` | riêng | 1 | 0 | 0 | — | 1 | TreatmentLog (1) |
| `api/HisCurrency/ChangeLock` | riêng | 0 | 1 | 0 | — | 1 | HisCurrency (1) |
| `api/HisCurrency/Create` | riêng | 0 | 1 | 0 | — | 1 | HisCurrency (1) |
| `api/HisCurrency/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisCurrency (1) |
| `api/HisCurrency/Get` | riêng | 1 | 3 | 0 | — | 2 | HisCurrency (3), HIS.UC.TransactionPayformGrid (1) |
| `api/HisCurrency/Update` | riêng | 0 | 1 | 0 | — | 1 | HisCurrency (1) |
| `api/HisCustomerSource/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisCustomerSource (2) |
| `api/HisCustomerSource/Create` | riêng | 0 | 1 | 0 | — | 1 | HisCustomerSource (1) |
| `api/HisCustomerSource/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisCustomerSource (1) |
| `api/HisCustomerSource/Get` | riêng | 0 | 1 | 7 | `HIS_CUSTOMER_SOURCE` | 5 | Register (3), HIS.UC.UCOtherServiceReqInfo (2), HisCustomerSource (1), HisCustomerSourceDetail (1), TreatmentIcdEdit (1) |
| `api/HisCustomerSource/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisCustomerSource/Update` | riêng | 0 | 1 | 0 | — | 1 | HisCustomerSource (1) |
| `api/HisCustomerSourceDt/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisCustomerSourceDetail (2) |
| `api/HisCustomerSourceDt/Create` | riêng | 0 | 1 | 0 | — | 1 | HisCustomerSourceDetail (1) |
| `api/HisCustomerSourceDt/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisCustomerSourceDetail (1) |
| `api/HisCustomerSourceDt/Get` | riêng | 0 | 2 | 9 | `HIS_CUSTOMER_SOURCE_DT` | 5 | HIS.UC.UCOtherServiceReqInfo (4), Register (4), HisCustomerSource (1), HisCustomerSourceDetail (1), TreatmentIcdEdit (1) |
| `api/HisCustomerSourceDt/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisCustomerSourceDt/Update` | riêng | 0 | 1 | 0 | — | 1 | HisCustomerSourceDetail (1) |
| `api/HisDataStore/ChangeLock` | riêng | 0 | 1 | 0 | — | 1 | HisDataStore (1) |
| `api/HisDataStore/Create` | riêng | 0 | 1 | 0 | — | 1 | HisDataStore (1) |
| `api/HisDataStore/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisDataStore (1) |
| `api/HisDataStore/Get` | riêng | 5 | 1 | 3 | `HIS_DATA_STORE` | 8 | HisDataStore (2), HIS.UC.FormType (1), HisMediRecordBorrow (1), LocationTreatment (1), MedicalStoreV2 (1), ReportAll (1), TrackingInMediRecord (1), TreatmentBorrowList (1) |
| `api/HisDataStore/GetView` | chung | 6 | 7 | 3 | `V_HIS_DATA_STORE` | 9 | HisProgram (4), MedicalStore (3), HisDataStore (2), MedicalWarehouse (2), ExamServiceReqExecute (1), HIS.UC.TreatmentFinish (1), RoomAccount (1), TreatmentFinish (1), TreatmentIcdEdit (1) |
| `api/HisDataStore/GetView1` | riêng | 1 | 0 | 0 | — | 1 | MedicalStoreV2 (1) |
| `api/HisDataStore/Update` | riêng | 0 | 1 | 0 | — | 1 | HisDataStore (1) |
| `api/HisDeath/Delete` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisDeath/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisDeath/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisDeathCause/Get` | chung | 0 | 1 | 29 | `HIS_DEATH_CAUSE` | 14 | HIS.UC.TreatmentFinish (6), Library.PrintTreatmentFinish (6), ServiceExecute (3), SurgServiceReqExecute (3), HisDeathInfo (2), LocalCacheManager (2), BedRoomPartial (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.FormType (1), Library.FormMedicalRecord (1), ReportAll (1), ServiceReqList (1), TreatmentFinish (1), TreatmentList (1) |
| `api/HisDeathCertBook/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisDeathCertBook (2) |
| `api/HisDeathCertBook/Create` | riêng | 1 | 0 | 0 | — | 1 | HisDeathCertBook (1) |
| `api/HisDeathCertBook/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisDeathCertBook (1) |
| `api/HisDeathCertBook/Get` | riêng | 1 | 0 | 1 | `HIS_DEATH_CERT_BOOK` | 2 | HIS.UC.Death (1), HisDeathCertBook (1) |
| `api/HisDeathCertBook/GetView` | riêng | 1 | 0 | 3 | `V_HIS_DEATH_CERT_BOOK` | 4 | HIS.UC.ExamTreatmentFinish (1), HisDeathCertBook (1), HisDeathInfo (1), TreatmentFinish (1) |
| `api/HisDeathCertBook/Update` | riêng | 1 | 0 | 0 | — | 1 | HisDeathCertBook (1) |
| `api/HisDeathWithin/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisDeathWithin (2) |
| `api/HisDeathWithin/Create` | riêng | 0 | 1 | 0 | — | 1 | HisDeathWithin (1) |
| `api/HisDeathWithin/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisDeathWithin (1) |
| `api/HisDeathWithin/Get` | chung | 3 | 4 | 25 | `HIS_DEATH_WITHIN` | 14 | HIS.UC.TreatmentFinish (7), Library.PrintTreatmentFinish (6), HisDeathWithin (3), SurgServiceReqExecute (3), HisDeathInfo (2), LocalCacheManager (2), ServiceExecute (2), HIS.UC.ExamTreatmentFinish (1), HIS.UC.FormType (1), HisSereServPtttTemp (1), ReportAll (1), ServiceReqList (1), TreatmentFinish (1), TreatmentList (1) |
| `api/HisDeathWithin/Update` | riêng | 0 | 1 | 0 | — | 1 | HisDeathWithin (1) |
| `api/HisDebate/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisDebate/CreateAutoTracking` | chung | 0 | 1 | 0 | — | 1 | DebateDiagnostic (1) |
| `api/HisDebate/Delete` | chung | 0 | 1 | 0 | — | 1 | Debate (1) |
| `api/HisDebate/Get` | chung | 9 | 4 | 0 | — | 10 | Debate (4), AssignBed (1), AssignPrescriptionCLS (1), AssignPrescriptionPK (1), AssignService (1), DebateDiagnostic (1), ExportXmlQD130 (1), ExportXmlQD4210 (1), HisAssignBlood (1), Library.XmlPrecheck (1) |
| `api/HisDebate/GetView` | riêng | 10 | 0 | 0 | — | 3 | Debate (5), DebateDiagnostic (4), TrackingCreate (1) |
| `api/HisDebate/Update` | chung | 0 | 1 | 0 | — | 1 | DebateDiagnostic (1) |
| `api/HisDebate/UpdateTelemedicineInfo` | riêng | 2 | 0 | 0 | — | 2 | Debate (1), DebateDiagnostic (1) |
| `api/HisDebate/UpdateWithTracking` | chung | 0 | 1 | 0 | — | 1 | DebateDiagnostic (1) |
| `api/HisDebateEkipUser/Get` | riêng | 1 | 0 | 0 | — | 1 | DebateDiagnostic (1) |
| `api/HisDebateEkipUser/GetView` | riêng | 2 | 0 | 0 | — | 2 | Debate (1), DebateDiagnostic (1) |
| `api/HisDebateInviteUser/Get` | riêng | 2 | 0 | 0 | — | 1 | DebateDiagnostic (2) |
| `api/HisDebateInviteUser/Update` | riêng | 2 | 0 | 0 | — | 1 | DebateDiagnostic (2) |
| `api/HisDebateReason/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisDebateReason (2) |
| `api/HisDebateReason/Create` | riêng | 0 | 1 | 0 | — | 1 | HisDebateReason (1) |
| `api/HisDebateReason/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisDebateReason (1) |
| `api/HisDebateReason/Get` | riêng | 0 | 3 | 1 | `HIS_DEBATE_REASON` | 2 | HisDebateReason (3), DebateDiagnostic (1) |
| `api/HisDebateReason/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisDebateReason/Update` | riêng | 0 | 1 | 0 | — | 1 | HisDebateReason (1) |
| `api/HisDebateTemp/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisDebateTemp (2) |
| `api/HisDebateTemp/Create` | riêng | 0 | 1 | 0 | — | 1 | HisDebateTemp (1) |
| `api/HisDebateTemp/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisDebateTemp (1) |
| `api/HisDebateTemp/Get` | riêng | 0 | 1 | 10 | `HIS_DEBATE_TEMP` | 2 | DebateDiagnostic (7), HisDebateTemp (4) |
| `api/HisDebateTemp/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisDebateTemp/Update` | riêng | 0 | 1 | 0 | — | 1 | HisDebateTemp (1) |
| `api/HisDebateType/Get` | riêng | 1 | 0 | 3 | `HIS_DEBATE_TYPE` | 3 | DebateDiagnostic (2), HIS.UC.FormType (1), ReportAll (1) |
| `api/HisDebateUser/Get` | chung | 0 | 12 | 0 | — | 2 | DebateDiagnostic (7), Debate (5) |
| `api/HisDebtGoods/Get` | riêng | 3 | 0 | 0 | — | 3 | DebtManager (1), TransactionDebtCollect (1), TransactionList (1) |
| `api/HisDepaExpMest/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisDepaExpMest/GetView` | chung | 0 | 1 | 0 | — | 1 | DepaExpMestList (1) |
| `api/HisDepaExpMest/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisDepaPatientType/CreateList` | riêng | 5 | 0 | 0 | — | 3 | MaterialTypeCreate (2), MedicineTypeCreate (2), HisDepaPatientTypeList (1) |
| `api/HisDepaPatientType/DeleteList` | riêng | 3 | 0 | 0 | — | 3 | HisDepaPatientTypeList (1), MaterialTypeCreate (1), MedicineTypeCreate (1) |
| `api/HisDepaPatientType/Get` | riêng | 5 | 8 | 4 | `HIS_DEPA_PATIENT_TYPE` | 7 | AssignPrescriptionCLS (3), AssignPrescriptionPK (3), MaterialTypeCreate (3), MedicineTypeCreate (3), AssignPrescriptionYHCT (2), HisDepaPatientTypeList (2), Bordereau (1) |
| `api/HisDepartment/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisDepartment (2) |
| `api/HisDepartment/Create` | riêng | 0 | 1 | 0 | — | 1 | HisDepartment (1) |
| `api/HisDepartment/CreateList` | riêng | 1 | 0 | 0 | — | 1 | ImportDepartment (1) |
| `api/HisDepartment/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisDepartment (1) |
| `api/HisDepartment/Get` | chung | 33 | 7 | 479 | `HIS_DEPARTMENT` | 217 | Library.PrintPrescription (28), Library.PrintBordereau (24), RevenueList (14), SurgServiceReqExecute (13), ExamServiceReqExecute (12), TreatmentList (10), ServiceExecute (8), AssignPrescriptionPK (7), BedRoomPartial (7), CallOutInputTreatment (7), ExportXmlQD130 (7), ExecuteRoom (6), ExpenseList (6), KidneyShiftSchedule (6), PeriodDepartmentList (6), TransDepartment (6), AnticipateCreateV2 (5), HisDataStore (5), HisEmrCoverConfig (5), MaterialTypeCreate (5), MedicalStoreV2 (5), MedicineTypeCreate (5), MediStockSummary (5), MediStockSummaryWithImpExp (5), OtherFormAssTreatment (5), TreatmentFinish (5), ApprovalSurgery (4), AssignPrescriptionCLS (4), AssignPrescriptionYHCT (4), EmpUser (4), EMR.Desktop.Plugins.EmrSign (4), ExpMestViewDetail (4), HisRationSum (4), MedicalStore (4), PayClinicalResult (4), ServiceReqUpdateInstruction (4), Transaction (4), TreatmentGuaranteeList (4), AggrImpMestPrintFilter (3), ApprovaleDebate (3), BedHistory (3), BedRoomWithIn (3), Bordereau (3), HemodialysisSchedule (3), HisCoTreatmentCreate (3), Library.PrintOtherForm (3), Library.PrintPublicMedicines (3), PeriodList (3), ReportCountTreatment (3), TransactionList (3), TreatmentHistory (3), VaccinationExam (3), AdjustmentTransaction (2), AggrExpMestPrintFilter (2), ApprovalExamSpecialist (2), AssignPrescriptionKidney (2), AssignService (2), ChangeExamRoomProcess (2), ChooseRoom (2), EMR.Desktop.Plugins.EmrDocumentListAll (2), EMR.Desktop.Plugins.ImportEmrViewer (2), ExecuteBedRoomSummary (2), ExpMestSaleTransactionList (2), ExportXmlQD4210 (2), FeeHospitalWarning (2), HIS.UC.CashierRoomDepartment (2), HIS.UC.FormType (2), HIS.UC.TreatmentFinish (2), HIS.UC.TreeSereServ7 (2), HIS.UC.TreeSereServ7V2 (2), HisAlertDepartment (2), HisAssignBlood (2), HisBedRoomList (2), HisDepartment (2), HisExecuteRoom (2), HisImportEmpUser (2), HisMediStock (2), HisReceptionRoom (2), HisServicePatyList (2), HisTrackingList (2), InviteConsultation (2), KskInfomantionOfficials (2), Library.ElectronicBill (2), Library.FormMedicalRecord (2), Library.PrintServiceReq (2), Library.PrintTreatmentFinish (2), LocalCacheManager (2), PublicMedicineByPhased (2), PublicMedicineMultiPatient (2), RegisterExamKiosk (2), ReportAll (2), ServicePatyListImport (2), ServiceReqList (2), ServiceReqResultView (2), TestServiceReqExcute (2), TransactionBill (2), TransactionBillTwoInOne (2), TreatmentInspectionV2 (2), UpdateResponsibilityOfRoom (2), AggrImpMestList (1), AntibioticRequest (1), AntibioticRequestList (1), ApprovaleDebateList (1), ApprovalExamAnesthesia (1), AssignBed (1), AssignNoneMediService (1), AssignNutritionRefectory (1), AssignServiceEdit (1), BaseCompensationBillCreate (1), BedAssign (1), BedLog (1), CallPatientCashierV3 (1), CashierRoomDepartment (1), ConfirmPresBlood (1), ConnectionTest (1), DeathInformationList (1), Debate (1), DebateDiagnostic (1), DepartmentExpeMaty (1), DrugUsageAnalysis (1), EInvoiceCreate (1), Employee (1), EMR.Desktop.Plugins.EmrBusiness (1), EMR.Desktop.Plugins.EmrSignDocumentList (1), EMR.Desktop.Plugins.EmrTreatmentList (1), EMR.Desktop.Plugins.ImportEmrSigner (1), EmrSigner (1), EmrViewerReq (1), EnterKskInfomantion (1), ExamSpecialist (1), ExpenseCreate (1), ExpMestAggregate (1), ExpMestChmsCreate (1), ExpMestChmsUpdate (1), ExpMestDetailBCS (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.Icd (1), HIS.UC.UCServiceRoomInfo (1), HisAggrExpMestList (1), HisAlert (1), HisArea (1), HisBed (1), HisBedRoomIn (1), HisBranch (1), HisCashierRoom (1), HisContactPointList (1), HisCoTreatmentReceive (1), HisDepaPatientTypeList (1), HisExamSchedule (1), HisExpMestMediMate (1), HisHoldReturn (1), HisImportBedRoom (1), HisImportExecuteRoom (1), HisImportMediRecordBorrow (1), HisImportMediStock (1), HisImportServicePaty (1), HisMachine (1), HisMediRecordBorrow (1), HisMestMatyDepaList (1), HisMestMetyDepa (1), HisRefectory (1), HisRegimenTemp (1), HisSampleRoom (1), HisSpeciality (1), HisStation (1), HistoryMaterial (1), HistoryMedicine (1), HisTreatmentRecordChecking (1), HisTreatmentRoom (1), Import (1), ImportDepartment (1), ImportHisBedBsty (1), InfantInformationList (1), InfectiousDiseaseReport (1), InformationAllowGoHome (1), InterconnectionPrescription (1), InviteSpecialistExam (1), KskContract (1), Library.DrugInterventionInfo (1), Library.XmlPrecheck (1), ListMediStock (1), MobaPrescriptionCreate (1), MPS.Processor.Mps000044 (1), MPS.Processor.Mps000346 (1), MPS.Processor.Mps000347 (1), MPS.Processor.Mps000421 (1), NcdInformationList (1), PaanExecuteList (1), PatientDocumentIssued (1), PharmacyCashier (1), PublicMedicineByDate (1), PublicServices_NT (1), RationSumPrint (1), Register (1), RegisterV2 (1), RepartitionRatioCreate (1), ReportCreate (1), ReportTypeList (1), ReturnMicrobiologicalResults (1), SamplePathologyReq (1), SAR.Desktop.Plugins.SarRetyFofi (1), SdaNotify (1), SereServTein (1), SereServTeinBacterium (1), SupportRequestManagement (1), SurgServiceReqExecute2 (1), SurgTreatmentList (1), TextLibrary (1), TrackingCreate (1), TrackingInMediRecord (1), TreatmentAppointment (1), TreatmentBedRoomList (1), TreatmentBorrowList (1), TreatmentInspection (1), TreatmentLatchApproveStore (1), TreatmentLog (1), UserInfo (1) |
| `api/HisDepartment/GetView` | riêng | 2 | 0 | 21 | `V_HIS_DEPARTMENT` | 7 | CallPatientV4 (8), Library.PrintOtherForm (6), HisMestMatyDepaList (3), HisMestMetyDepa (3), AdjustmentTransaction (1), Transaction (1), TransactionBill (1) |
| `api/HisDepartment/GetView1` | riêng | 3 | 0 | 0 | — | 2 | Hospitalize (2), HIS.UC.Hospitalize (1) |
| `api/HisDepartment/Update` | riêng | 0 | 1 | 0 | — | 1 | HisDepartment (1) |
| `api/HisDepartmentExpeMaty/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | DepartmentExpeMaty (2) |
| `api/HisDepartmentExpeMaty/Create` | riêng | 0 | 1 | 0 | — | 1 | DepartmentExpeMaty (1) |
| `api/HisDepartmentExpeMaty/Delete` | riêng | 0 | 1 | 0 | — | 1 | DepartmentExpeMaty (1) |
| `api/HisDepartmentExpeMaty/Get` | riêng | 0 | 0 | 1 | `HIS_DEPARTMENT_EXPE_MATY` | 1 | ExpMestDepaCreate (1) |
| `api/HisDepartmentExpeMaty/GetView` | riêng | 1 | 1 | 1 | `V_HIS_DEPARTMENT_EXPE_MATY` | 3 | BrowseExportTicket (1), DepartmentExpeMaty (1), ExpMestViewDetail (1) |
| `api/HisDepartmentExpeMaty/Update` | riêng | 0 | 1 | 0 | — | 1 | DepartmentExpeMaty (1) |
| `api/HisDepartmentTran/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | TreatmentLog (2) |
| `api/HisDepartmentTran/Create` | chung | 0 | 2 | 0 | — | 2 | CallOutInputTreatment (1), TransDepartment (1) |
| `api/HisDepartmentTran/Delete` | chung | 0 | 1 | 0 | — | 1 | TreatmentLog (1) |
| `api/HisDepartmentTran/Get` | chung | 28 | 1 | 0 | — | 21 | ServiceReqUpdateInstruction (3), ApprovaleDebate (2), BedRoomPartial (2), ExamServiceReqExecute (2), TransDepartment (2), TreatmentFinish (2), TreatmentList (2), ApprovalExamAnesthesia (1), ApprovalExamSpecialist (1), AssignBed (1), AssignNoneMediService (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignService (1), AssignServiceEdit (1), CallPatientTypeAlter (1), DepartmentTranReceive (1), InformationAllowGoHome (1), SurgServiceReqExecute (1), Transaction (1), TreatmentHistory (1) |
| `api/HisDepartmentTran/GetHospitalInOut` | chung | 2 | 8 | 0 | — | 9 | HisServiceChangeReqList (2), DepositService (1), DepositServiceKiosk (1), ExpMestSaleTransactionList (1), HIS.Desktop.Print (1), RegisterV2 (1), Repay (1), RepayService (1), TransactionList (1) |
| `api/HisDepartmentTran/GetLastByTreatmentId` | riêng | 39 | 0 | 0 | — | 20 | TransactionList (6), ExpMestSaleTransactionList (4), Transaction (4), Library.ElectronicBill (3), TransactionBill (3), AdjustmentTransaction (2), BedRoomPartial (2), DebtManager (2), TransactionRepay (2), BedRoomWithIn (1), CreateTransReqQR (1), HisImportMestMedicine (1), HisServiceChangeReqList (1), Library.PrintOtherForm (1), RegisterV2 (1), RepayService (1), TransactionBillKiosk (1), TransactionDebt (1), TransactionDebtCollect (1), TransactionDeposit (1) |
| `api/HisDepartMentTran/GetView` | riêng | 2 | 0 | 0 | — | 2 | ExpMestSaleTransactionList (1), TransactionList (1) |
| `api/HisDepartmentTran/GetView` | chung | 31 | 13 | 0 | — | 28 | TreatmentList (5), BedRoomPartial (3), Library.OtherForm (3), OtherForms (3), TransactionDeposit (3), ExamServiceReqExecute (2), ExpMestSaleTransactionList (2), RegisterV2 (2), TransactionList (2), AssignPrescriptionPK (1), CreateTransReqQR (1), DepartmentTranReceive (1), ExecuteRoom (1), ExportXmlQD4210 (1), HIS.Desktop.Print (1), Library.FormMedicalRecord (1), Library.PrintBordereau (1), Library.PrintTreatmentFinish (1), OtherFormAssService (1), PayClinicalResult (1), RehaServiceReqExecute (1), ReportCountTreatment (1), ServiceReqList (1), SummaryInforTreatmentRecords (1), SurgServiceReqExecute (1), TreatmentFinish (1), TreatmentHistory (1), TreatmentLog (1) |
| `api/HisDepartmentTran/Hospitalize` | riêng | 1 | 0 | 0 | — | 1 | Hospitalize (1) |
| `api/HisDepartmentTran/Receive` | chung | 0 | 1 | 0 | — | 1 | BedRoomWithIn (1) |
| `api/HisDepartmentTran/Update` | chung | 0 | 2 | 0 | — | 2 | CallOutInputTreatment (1), TransDepartment (1) |
| `api/HisDeposit/Cancel` | riêng | 1 | 0 | 0 | — | 1 | TransactionDepositCancel (1) |
| `api/HisDeposit/Delete` | chung | 0 | 3 | 0 | — | 3 | DepositService (1), Repay (1), RepayService (1) |
| `api/HisDepositReason/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisDepositReason (2) |
| `api/HisDepositReason/Create` | riêng | 0 | 1 | 0 | — | 1 | HisDepositReason (1) |
| `api/HisDepositReason/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisDepositReason (1) |
| `api/HisDepositReason/Get` | riêng | 5 | 3 | 0 | — | 3 | HisDepositReason (3), RequestDeposit (3), TransactionDeposit (2) |
| `api/HisDepositReason/Update` | riêng | 0 | 1 | 0 | — | 1 | HisDepositReason (1) |
| `api/HisDepositReq/Create` | riêng | 0 | 2 | 0 | — | 2 | DepositReq (1), RequestDeposit (1) |
| `api/HisDepositReq/Delete` | riêng | 0 | 1 | 0 | — | 1 | RequestDeposit (1) |
| `api/HisDepositReq/GetView` | riêng | 4 | 7 | 0 | — | 9 | DepositReq (2), TransactionDeposit (2), CreateTransReqQR (1), DepositRequest (1), ExpMestSaleTransactionList (1), HIS.UC.DepositRequestList (1), HIS.UC.ListDepositRequest (1), RequestDeposit (1), TransactionList (1) |
| `api/HisDepositReq/Update` | riêng | 0 | 2 | 0 | — | 2 | DepositReq (1), RequestDeposit (1) |
| `api/HisDereDetail/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisDereDetail/GetView` | chung | 0 | 2 | 0 | — | 1 | Repay (2) |
| `api/HisDereDetail/GetView1` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisDesk/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisDesk/HIS.Desktop.Plugins.HisDesk (2) |
| `api/HisDesk/Create` | riêng | 0 | 1 | 0 | — | 1 | HisDesk/HIS.Desktop.Plugins.HisDesk (1) |
| `api/HisDesk/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisDesk/HIS.Desktop.Plugins.HisDesk (1) |
| `api/HisDesk/Get` | riêng | 0 | 1 | 8 | `HIS_DESK` | 5 | HisSubclinicalRsAdd (3), HisSupclinicalRsAdo (3), ChooseRoom (1), ExecuteRoom (1), HisDesk/HIS.Desktop.Plugins.HisDesk (1) |
| `api/HisDesk/GetView` | riêng | 0 | 1 | 2 | `V_HIS_DESK` | 2 | Library.PrintServiceReqTreatment (2), HisDesk/HIS.Desktop.Plugins.HisDesk (1) |
| `api/HisDesk/Update` | riêng | 0 | 1 | 0 | — | 1 | HisDesk/HIS.Desktop.Plugins.HisDesk (1) |
| `api/HisDhst/Create` | chung | 1 | 3 | 0 | — | 3 | CareCreate (2), HisDhst (1), TreatmentFinish (1) |
| `api/HisDhst/Delete` | chung | 0 | 1 | 0 | — | 1 | HisDhst (1) |
| `api/HisDHST/Get` | riêng | 20 | 0 | 0 | — | 16 | ExamServiceReqExecute (3), AssignPrescriptionKidney (2), AssignPrescriptionPK (2), AssignBed (1), AssignService (1), ExecuteRoom (1), Library.ConnectWhoCnd (1), Library.PrintPatientUpdate (1), Library.PrintServiceReq (1), NcdInformationList (1), PatientUpdate (1), PayClinicalResult (1), Register (1), RegisterV2 (1), TreatmentHistory (1), VaccinationExam (1) |
| `api/HisDhst/Get` | chung | 64 | 40 | 0 | — | 52 | CareCreate (9), EnterKskInfomantionVer2 (9), Library.PrintOtherForm (8), TreatmentList (7), Library.PrintPrescription (5), TrackingCreate (4), ExamServiceReqExecute (3), InsuranceExpertise (3), AntibioticRequest (2), BedRoomPartial (2), EnterKskInfomantion (2), ExportXml (2), ExportXmlQD4210 (2), HisCareSum (2), Library.OtherForm (2), Library.PrintTestTotal (2), Library.PrintTreatmentFinish (2), OtherForms (2), SereServTein (2), VaccinationExam (2), AggrExpMestDetail (1), ApprovalExamSpecialist (1), CareSlipList (1), ConnectionTest (1), EnterKskInfomantionQD831 (1), ExamServiceReqResult (1), ExecuteRoom (1), ExportXmlQD130 (1), ExpXml4210ObOtherBHYT (1), HIS.Desktop.Print (1), HIS.UC.PlusInfo (1), HisAdr (1), HisDhst (1), HisDhstChart (1), HisServiceReqByTracking (1), HisTrackingList (1), Hospitalize (1), InterconnectionPrescription (1), KskInfomantionOfficials (1), KskSyncListQD831 (1), Library.FormMedicalRecord (1), Library.PrintServiceReq (1), Library.PrintServiceReqTreatment (1), Library.XmlPrecheck (1), MchTreatmentExamService (1), ServiceExecute (1), ServiceReqList (1), ServiceReqPatient (1), SurgServiceReqExecute (1), TestServiceReqExcute (1), TrackingInMediRecord (1), TreatmentFinish (1) |
| `api/HisDhst/GetLastByPatient` | riêng | 2 | 0 | 0 | — | 2 | ExamServiceReqExecute (1), TrackingCreate (1) |
| `api/HisDhst/GetView` | riêng | 9 | 1 | 0 | — | 6 | OtherFormAssTreatment (4), EnterKskInfomantionVer2 (2), ExamServiceReqExecute (1), HisDhst (1), Library.PrintOtherForm (1), TreatmentList (1) |
| `api/HisDhst/Update` | chung | 1 | 3 | 0 | — | 3 | CareCreate (2), HisDhst (1), TreatmentFinish (1) |
| `api/HisDiet/Create` | riêng | 0 | 1 | 0 | — | 1 | HisDiet (1) |
| `api/HisDiet/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisDiet (1) |
| `api/HisDiet/Get` | riêng | 1 | 2 | 0 | — | 2 | HisDiet (2), TrackingCreate (1) |
| `api/HisDiet/Lock` | riêng | 0 | 1 | 0 | — | 1 | HisDiet (1) |
| `api/HisDiet/Unlock` | riêng | 0 | 1 | 0 | — | 1 | HisDiet (1) |
| `api/HisDiet/Update` | riêng | 0 | 1 | 0 | — | 1 | HisDiet (1) |
| `api/HisDiimServiceReq/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisDiimServiceType/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisDiimServiceType (2) |
| `api/HisDiimServiceType/Create` | riêng | 1 | 0 | 0 | — | 1 | HisDiimServiceType (1) |
| `api/HisDiimServiceType/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisDiimServiceType (1) |
| `api/HisDiimServiceType/Get` | chung | 0 | 1 | 0 | — | 1 | HisDiimServiceType (1) |
| `api/HisDiimServiceType/GetView` | chung | 2 | 0 | 0 | — | 1 | HisDiimServiceType (2) |
| `api/HisDiimServiceType/Update` | riêng | 1 | 0 | 0 | — | 1 | HisDiimServiceType (1) |
| `api/HisDiimType/Get` | riêng | 3 | 0 | 4 | `HIS_DIIM_TYPE` | 3 | Library.PrintBordereau (4), HisService (2), Library.PrintTestTotal (1) |
| `api/HisDiseaseDetail/Get` | suy từ cache | 0 | 0 | 3 | `HIS_DISEASE_DETAIL` | 2 | EnterKskInfomantionQD831 (2), KskSyncListQD831 (1) |
| `api/HisDiseaseDetail/GetView` | riêng | 0 | 1 | 0 | — | 1 | KskInfomantionOfficials (1) |
| `api/HisDiseaseDetailResult/Get` | riêng | 0 | 1 | 0 | — | 1 | KskInfomantionOfficials (1) |
| `api/HisDiseaseRelation/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisDiseaseRelation (2) |
| `api/HisDiseaseRelation/Create` | riêng | 0 | 1 | 0 | — | 1 | HisDiseaseRelation (1) |
| `api/HisDiseaseRelation/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisDiseaseRelation (1) |
| `api/HisDiseaseRelation/Get` | chung | 0 | 3 | 0 | — | 1 | HisDiseaseRelation (3) |
| `api/HisDiseaseRelation/Update` | riêng | 0 | 1 | 0 | — | 1 | HisDiseaseRelation (1) |
| `api/HisDiseaseType/Get` | riêng | 4 | 0 | 2 | `HIS_DISEASE_TYPE` | 2 | EnterKskInfomantionVer2 (4), EnterKskInfomantionQD831 (2) |
| `api/HisDispense/Confirm` | riêng | 3 | 0 | 0 | — | 3 | EMR.Desktop.Plugins.EmrDocumentList (1), HisDispenseList (1), HisRationSum (1) |
| `api/HisDispense/Create` | riêng | 1 | 0 | 0 | — | 1 | DispenseMedicine (1) |
| `api/HisDispense/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisDispenseList (1) |
| `api/HisDispense/GetView` | riêng | 1 | 0 | 0 | — | 1 | HisDispenseList (1) |
| `api/HisDispense/PackingConfirm` | riêng | 1 | 0 | 0 | — | 1 | HisDispenseList (1) |
| `api/HisDispense/PackingCreate` | riêng | 1 | 0 | 0 | — | 1 | PackingMaterial (1) |
| `api/HisDispense/PackingDelete` | riêng | 1 | 0 | 0 | — | 1 | HisDispenseList (1) |
| `api/HisDispense/PackingUnconfirm` | riêng | 1 | 0 | 0 | — | 1 | HisDispenseList (1) |
| `api/HisDispense/PackingUpdate` | riêng | 1 | 0 | 0 | — | 1 | PackingMaterial (1) |
| `api/HisDispense/UnConfirm` | riêng | 3 | 0 | 0 | — | 3 | EMR.Desktop.Plugins.EmrDocumentList (1), HisDispenseList (1), HisRationSum (1) |
| `api/HisDispense/Update` | riêng | 1 | 0 | 0 | — | 1 | DispenseMedicine (1) |
| `api/HisDispenseType/Get` | riêng | 1 | 0 | 0 | — | 1 | HisDispenseList (1) |
| `api/HisDocHoldType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisDocHoldType (2) |
| `api/HisDocHoldType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisDocHoldType (1) |
| `api/HisDocHoldType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisDocHoldType (1) |
| `api/HisDocHoldType/Get` | riêng | 1 | 1 | 5 | `HIS_DOC_HOLD_TYPE` | 3 | HisHoldReturn (5), HisDocHoldType (1), HoldReturnList (1) |
| `api/HisDocHoldType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisDocHoldType (1) |
| `api/HisDocumentBook/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisDocumentBook (2) |
| `api/HisDocumentBook/Create` | riêng | 0 | 1 | 0 | — | 1 | HisDocumentBook (1) |
| `api/HisDocumentBook/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisDocumentBook (1) |
| `api/HisDocumentBook/GetView` | riêng | 3 | 2 | 0 | — | 4 | HisDocumentBook (2), HIS.UC.ExamTreatmentFinish (1), Library.TreatmentEndTypeExt (1), PregnancyRest (1) |
| `api/HisDocumentBook/Update` | riêng | 0 | 1 | 0 | — | 1 | HisDocumentBook (1) |
| `api/HisDosageForm/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisDosageForm (2) |
| `api/HisDosageForm/Create` | riêng | 1 | 0 | 0 | — | 1 | HisDosageForm (1) |
| `api/HisDosageForm/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisDosageForm (1) |
| `api/HisDosageForm/Get` | riêng | 2 | 0 | 14 | `HIS_DOSAGE_FORM` | 9 | BidUpdate (3), HisDosageForm (3), MedicineTypeCreate (3), HisTrackingList (2), ApprovalExamSpecialist (1), BidCreate (1), ExamServiceReqExecute (1), ImpMestCreate (1), TrackingCreate (1) |
| `api/HisDosageForm/Update` | riêng | 1 | 0 | 0 | — | 1 | HisDosageForm (1) |
| `api/HisDrugIntervention/Get` | riêng | 1 | 0 | 0 | — | 1 | DrugInterventionInfo (1) |
| `api/HisDrugUseAnalysis/Create` | riêng | 1 | 0 | 0 | — | 1 | DrugUsageAnalysisDetail (1) |
| `api/HisDrugUseAnalysis/Get` | riêng | 3 | 0 | 0 | — | 3 | DrugUsageAnalysis (1), DrugUsageAnalysisDetail (1), HisTrackingList (1) |
| `api/HisDrugUseAnalysis/Update` | riêng | 1 | 0 | 0 | — | 1 | DrugUsageAnalysisDetail (1) |
| `api/HisEcdsDiseaseCase/Create` | riêng | 0 | 2 | 0 | — | 1 | InfectiousDiseaseReport (2) |
| `api/HisEcdsDiseaseCase/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisEcdsDiseaseCase/GetFull` | riêng | 0 | 1 | 0 | — | 1 | InfectiousDiseaseReport (1) |
| `api/HisEcdsDiseaseCase/GetView` | riêng | 0 | 3 | 0 | — | 2 | InfectiousDiseaseReport (2), InfectiousDiseaseSyncList (1) |
| `api/HisEcdsDiseaseCase/Update` | riêng | 0 | 2 | 0 | — | 1 | InfectiousDiseaseReport (2) |
| `api/HisEcdsDiseaseCase/UpdatePushResultList` | riêng | 0 | 1 | 0 | — | 1 | InfectiousDiseaseSyncList (1) |
| `api/HisEinvoiceType/Get` | riêng | 1 | 2 | 20 | `HIS_EINVOICE_TYPE` | 4 | Library.ElectronicBill (18), AccountBook (2), HisEinvoiceType (2), HisAccountBookListImport (1) |
| `api/HisEinvoiceType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisEinvoiceType (1) |
| `api/HisEkipPlanUser/GetView` | riêng | 10 | 0 | 0 | — | 6 | ApprovalSurgery (3), ServiceExecute (2), SurgServiceReqExecute (2), BedRoomPartial (1), EnterInforBeforeSurgery (1), ServiceReqList (1) |
| `api/HisEkipTemp/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisEkipTemp/Create` | riêng | 6 | 0 | 0 | — | 6 | ApprovalSurgery (1), DebateDiagnostic (1), EkipTemp (1), ServiceExecute (1), SurgServiceReqExecute (1), SurgServiceReqExecute2 (1) |
| `api/HisEkipTemp/Delete` | riêng | 0 | 1 | 0 | — | 1 | EkipTemp (1) |
| `api/HisEkipTemp/Get` | riêng | 8 | 2 | 0 | — | 7 | EkipTemp (2), ServiceExecute (2), SurgServiceReqExecute (2), ApprovalSurgery (1), AssignService (1), DebateDiagnostic (1), SurgServiceReqExecute2 (1) |
| `api/HisEkipTemp/Update` | riêng | 1 | 0 | 0 | — | 1 | EkipTemp (1) |
| `api/HisEkipTempUser/Get` | riêng | 9 | 0 | 0 | — | 7 | ServiceExecute (2), SurgServiceReqExecute (2), ApprovalSurgery (1), AssignService (1), DebateDiagnostic (1), EkipTemp (1), SurgServiceReqExecute2 (1) |
| `api/HisEkipTempUser/GetView` | riêng | 2 | 0 | 0 | — | 1 | EkipTemp (2) |
| `api/HisEkipUser/Get` | riêng | 9 | 0 | 0 | — | 8 | ExportXmlQD4210 (2), ExportXmlQD130 (1), ExpXml4210ObOtherBHYT (1), InsuranceExpertise (1), Library.XmlPrecheck (1), SurgServiceReqExecute (1), SurgServiceReqExecute2 (1), SurgTreatmentList (1) |
| `api/HisEkipUser/GetView` | chung | 15 | 14 | 0 | — | 12 | SurgServiceReqExecute (7), Library.PrintOtherForm (6), ServiceExecute (5), ServiceReqList (3), BedRoomPartial (1), EnterInforBeforeSurgery (1), Library.PrintBordereau (1), Library.PrintTreatmentFinish (1), ListSurgMisuByTreatment (1), ServiceReqResultView (1), TreatmentList (1), WaitingScreenPttt (1) |
| `api/HisEmergency/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisEmergencyWTime/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisEmergencyWtime/Get` | chung | 3 | 0 | 8 | `HIS_EMERGENCY_WTIME` | 4 | Register (5), HIS.UC.UCOtherServiceReqInfo (3), LocalCacheManager (2), HIS.Desktop (1) |
| `api/HisEmotionlessMethod/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisEmotionlessMethod (2) |
| `api/HisEmotionlessMethod/Create` | riêng | 0 | 1 | 0 | — | 1 | HisEmotionlessMethod (1) |
| `api/HisEmotionlessMethod/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisEmotionlessMethod (1) |
| `api/HisEmotionLessMethod/Get` | riêng | 3 | 0 | 0 | — | 2 | SurgServiceReqExecute (2), ServiceExecute (1) |
| `api/HisEmotionlessMethod/Get` | chung | 1 | 3 | 41 | `HIS_EMOTIONLESS_METHOD` | 12 | EnterInforBeforeSurgery (9), SurgServiceReqExecute (9), ServiceExecute (7), ApprovalSurgery (6), SurgServiceReqExecute2 (5), HisEmotionlessMethod (2), LocalCacheManager (2), DebateDiagnostic (1), HIS.UC.FormType (1), HisSereServPtttTemp (1), HisSurgRemuneration (1), ReportAll (1) |
| `api/HisEmotionlessMethod/Update` | riêng | 0 | 1 | 0 | — | 1 | HisEmotionlessMethod (1) |
| `api/HisEmotionLessResult/Get` | riêng | 2 | 0 | 0 | — | 2 | ServiceExecute (1), SurgServiceReqExecute (1) |
| `api/HisEmotionlessResult/Get` | riêng | 1 | 0 | 9 | `HIS_EMOTIONLESS_RESULT` | 3 | SurgServiceReqExecute (5), ServiceExecute (4), HisSereServPtttTemp (1) |
| `api/HisEmployee/ChangeLock` | riêng | 0 | 4 | 0 | — | 2 | Employee (2), EmpUser (2) |
| `api/HisEmployee/Create` | riêng | 0 | 2 | 0 | — | 2 | Employee (1), EmpUser (1) |
| `api/HisEmployee/CreateList` | riêng | 2 | 0 | 0 | — | 2 | HisImportEmployee (1), HisImportEmpUser (1) |
| `api/HisEmployee/Delete` | riêng | 0 | 1 | 0 | — | 1 | Employee (1) |
| `api/HIsEmployee/Get` | riêng | 1 | 0 | 0 | — | 1 | HisImportEmployee (1) |
| `api/HisEmployee/Get` | riêng | 32 | 6 | 97 | `HIS_EMPLOYEE` | 84 | SurgServiceReqExecute (7), ExportXmlQD130 (6), BedHistory (4), HIS.UC.Death (4), AssignPrescriptionPK (3), AssignPrescriptionYHCT (3), CallPatientVer5 (3), ConnectionTest (3), HisTrackingList (3), RegisterExamKiosk (3), ReturnMicrobiologicalResults (3), ServiceReqUpdateInstruction (3), SupportRequestManagement (3), AssignPrescriptionCLS (2), AssignServiceEdit (2), CallPatient (2), CallPatientSample (2), CallPatientV4 (2), Employee (2), ExecuteRoom (2), ExportXml3220 (2), ExportXmlQD4210 (2), HIS.Desktop.Utility (2), HisImportEmpUser (2), InterconnectionPrescription (2), InviteSpecialistExam (2), LocalCacheManager (2), ReportAll (2), TextLibrary (2), ApprovaleDebate (1), AssignPrescriptionKidney (1), BedRoomPartial (1), BedRoomWithIn (1), Bordereau (1), CallPatientCLS (1), CallPatientExpMest (1), CallPatientV5 (1), CallPatientVer7 (1), CheckInfoBHYT (1), ChooseRoom (1), EmpUser (1), EMR.Desktop.Plugins.ImportEmrViewer (1), EmrDocument (1), EnterKskInfomantionQD831 (1), EnterKskInfomantionVer2 (1), ExportXml (1), ExportXml2076 (1), ExpXml4210ObOtherBHYT (1), HIS.Desktop (1), HIS.Desktop.IsAdmin (1), HIS.UC.FormType (1), HIS.UC.Sick (1), HisAdr (1), HisBranch (1), HisEmployeeSchedule (1), HisExamSchedule (1), HisImportMediRecordBorrow (1), HisRationSum (1), HisTrackingTemp (1), HisTreatmentRecordChecking (1), ImpMestLookup (1), ImpMestViewDetail (1), InfantInformation (1), InfectiousDiseaseReport (1), InsuranceExpertise (1), InviteConsultation (1), Library.PrintServiceReqTreatment (1), Library.TreatmentEndTypeExt (1), Library.XmlPrecheck (1), Optometrist (1), OtherFormAssTreatment (1), PaanExecuteList (1), PatientUpdate (1), PayClinicalResult (1), PregnancyRest (1), ServiceExecute (1), TreatmentIcdEdit (1), TreatmentLog (1), TYT.Desktop.Plugins.TYTFetusBornList (1), TYT.Desktop.Plugins.TYTMalariaList (1), TYTFetusBornList (1), UpdateResponsibilityOfRoom (1), UserInfo (1), VaccinationExam (1) |
| `api/HisEmployee/GetView` | riêng | 9 | 1 | 86 | `V_HIS_EMPLOYEE` | 42 | EnterKskInfomantionVer2 (11), ServiceExecute (9), SurgServiceReqExecute (8), HIS.UC.TreatmentFinish (7), TreatmentFinish (6), HIS.UC.ExamTreatmentFinish (5), AssignService (3), ApprovalExamAnesthesia (2), ApprovalExamSpecialist (2), BedRoomPartial (2), DrugUsageAnalysisDetail (2), ExpMestSaleCreate (2), HisAdr (2), HisCarerCardBorrow (2), HisTranPatiOutInfo (2), Library.CheckHeinGOV (2), MchTreatmentExamService (2), SurgServiceReqExecute2 (2), TextLibrary (2), ApprovaleDebate (1), AssignBed (1), AssignNoneMediService (1), BedHistory (1), ContactDeclaration (1), DebateDiagnostic (1), EnterKskInfomantionQD831 (1), ExecuteRoleUser (1), HIS.Desktop (1), HIS.Desktop.LocalStorage.PubSub (1), HIS.Desktop.Utility (1), HIS.UC.PatientPackagePicker (1), HisContactPointList (1), InfantInformation (1), InfoUser (1), KskContract (1), KskInfomantionOfficials (1), MPS.ProcessorBase (1), MRSummaryDetail (1), RoomAccount (1), SarUserReportTypeList (1), SdaNotify (1), TestServiceReqExcute (1) |
| `api/HisEmployee/Update` | riêng | 1 | 2 | 0 | — | 3 | Employee (1), EmpUser (1), UserInfo (1) |
| `api/HisEmployeeSchedule/CheckSchedule` | riêng | 1 | 0 | 0 | — | 1 | HIS.Desktop (1) |
| `api/HisEmployeeSchedule/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisEmployeeSchedule (1) |
| `api/HisEmployeeSchedule/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisEmployeeSchedule (1) |
| `api/HisEmployeeSchedule/Get` | riêng | 2 | 0 | 0 | — | 1 | HisEmployeeSchedule (2) |
| `api/HisEmployeeSchedule/Update` | riêng | 1 | 0 | 0 | — | 1 | HisEmployeeSchedule (1) |
| `api/HisEmrCoverConfig/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisEmrCoverConfig (2) |
| `api/HisEmrCoverConfig/Create` | riêng | 0 | 1 | 0 | — | 1 | HisEmrCoverConfig (1) |
| `api/HisEmrCoverConfig/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisEmrCoverConfig (1) |
| `api/HisEmrCoverConfig/Get` | riêng | 2 | 0 | 34 | `HIS_EMR_COVER_CONFIG` | 12 | AssignBed (4), AssignService (4), BedRoomPartial (4), ExamServiceReqExecute (4), ExecuteRoom (4), Library.FormMedicalRecord (4), ApprovalExamAnesthesia (2), AssignPrescriptionPK (2), AssignPrescriptionYHCT (2), ExamSpecialist (2), TrackingCreate (2), TreatmentList (2) |
| `api/HisEmrCoverConfig/GetView` | riêng | 0 | 2 | 0 | — | 1 | HisEmrCoverConfig (2) |
| `api/HisEmrCoverConfig/Update` | riêng | 0 | 1 | 0 | — | 1 | HisEmrCoverConfig (1) |
| `api/HisEmrCoverType/ChangeActive` | riêng | 1 | 0 | 0 | — | 1 | Library.FormMedicalRecord (1) |
| `api/HisEmrCoverType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisEmrCoverType (2) |
| `api/HisEmrCoverType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisEmrCoverType (1) |
| `api/HisEmrCoverType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisEmrCoverType (1) |
| `api/HisEmrCoverType/Get` | riêng | 0 | 1 | 15 | `HIS_EMR_COVER_TYPE` | 5 | Library.FormMedicalRecord (6), HisEmrCoverConfig (5), HisInventoryContent/HIS.Desktop.Plugins.HisRationGroup (3), HisEmrCoverType (1), MRSummaryDetail (1) |
| `api/HisEmrCoverType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisEmrCoverType (1) |
| `api/HisEmrForm/ChangeActive` | riêng | 1 | 0 | 0 | — | 1 | HisEmrFormList (1) |
| `api/HisEmrForm/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisEmrForm (2) |
| `api/HisEmrForm/Create` | riêng | 0 | 1 | 0 | — | 1 | HisEmrForm (1) |
| `api/HisEmrForm/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisEmrForm (1) |
| `api/HisEmrForm/Get` | riêng | 2 | 1 | 7 | `HIS_EMR_FORM` | 7 | Library.FormMedicalRecord (3), HisService (2), ApprovalExamAnesthesia (1), HisEmrForm (1), HisEmrFormList (1), HisImportService (1), TreatmentFinish (1) |
| `api/HisEmrForm/Update` | riêng | 0 | 1 | 0 | — | 1 | HisEmrForm (1) |
| `api/HisEmteMaterialType/GetView` | chung | 1 | 7 | 0 | — | 8 | AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), ExpMestOtherExport (1), ExpMestSaleCreateV2 (1), ExpMestSaleEdit (1), HisExpMestTemplate (1) |
| `api/HisEmteMedicineType/GetView` | chung | 1 | 7 | 0 | — | 8 | AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), ExpMestOtherExport (1), ExpMestSaleCreateV2 (1), ExpMestSaleEdit (1), HisExpMestTemplate (1) |
| `api/HisEndoServiceReq/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisEndoServiceType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisEndoServiceType (2) |
| `api/HisEndoServiceType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisEndoServiceType (1) |
| `api/HisEndoServiceType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisEndoServiceType (1) |
| `api/HisEndoServiceType/Get` | chung | 0 | 4 | 0 | — | 1 | HisEndoServiceType (4) |
| `api/HisEndoServiceType/GetView` | chung | 0 | 1 | 0 | — | 1 | HisEndoServiceType (1) |
| `api/HisEndoServiceType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisEndoServiceType (1) |
| `api/HisEpxMest/Get` | riêng | 1 | 0 | 0 | — | 1 | TransactionList (1) |
| `api/HisEpxMestMaterial/GetView` | riêng | 1 | 0 | 0 | — | 1 | TransactionList (1) |
| `api/HisEpxMestMedicine/GetView` | riêng | 1 | 0 | 0 | — | 1 | TransactionList (1) |
| `api/HisEquipmentSet/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisEquipmentSet/Create` | riêng | 1 | 0 | 0 | — | 1 | EquipmentSet (1) |
| `api/HisEquipmentSet/Delete` | riêng | 0 | 1 | 0 | — | 1 | EquipmentSet (1) |
| `api/HisEquipmentSet/Get` | riêng | 3 | 2 | 7 | `HIS_EQUIPMENT_SET` | 5 | Bordereau (5), AssignPrescriptionKidney (2), AssignPrescriptionPK (2), EquipmentSet (2), HIS.Desktop (1) |
| `api/HisEquipmentSet/Update` | riêng | 0 | 1 | 0 | — | 1 | EquipmentSet (1) |
| `api/HisEquipmentSetMaty/GetView` | riêng | 2 | 4 | 0 | — | 5 | EquipmentSet (2), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1) |
| `api/HisEventsCausesDeath/Get` | riêng | 10 | 0 | 0 | — | 5 | TreatmentList (3), ExamServiceReqExecute (2), InformationAllowGoHome (2), TreatmentFinish (2), HisDeathInfo (1) |
| `api/HisExamSchedule/Create` | riêng | 0 | 1 | 0 | — | 1 | HisExamSchedule (1) |
| `api/HisExamSchedule/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisExamSchedule (1) |
| `api/HisExamSchedule/Get` | riêng | 0 | 2 | 1 | `HIS_EXAM_SCHEDULE` | 1 | HisExamSchedule (3) |
| `api/HisExamSchedule/Update` | riêng | 0 | 1 | 0 | — | 1 | HisExamSchedule (1) |
| `api/HisExamSereDire/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExamServiceReq/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExamServiceReq/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExamServiceReq/Register` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExamServiceReq/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExamServiceTemp/Create` | riêng | 0 | 1 | 0 | — | 1 | HisExamServiceTemp (1) |
| `api/HisExamServiceTemp/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisExamServiceTemp (1) |
| `api/HisExamServiceTemp/Get` | riêng | 0 | 2 | 0 | — | 1 | HisExamServiceTemp (2) |
| `api/HisExamServiceTemp/Update` | riêng | 0 | 1 | 0 | — | 1 | HisExamServiceTemp (1) |
| `api/HisExamServiceType/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisExamServiceTypeList (2) |
| `api/HisExamServiceType/Create` | riêng | 1 | 0 | 0 | — | 1 | HisExamServiceTypeList (1) |
| `api/HisExamServiceType/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisExamServiceTypeList (1) |
| `api/HisExamServiceType/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExamServiceType/GetView` | chung | 2 | 0 | 0 | — | 1 | HisExamServiceTypeList (2) |
| `api/HisExamServiceType/Update` | riêng | 1 | 0 | 0 | — | 1 | HisExamServiceTypeList (1) |
| `api/HisExecuteGroup/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisExecuteGroup (2) |
| `api/HisExecuteGroup/Create` | riêng | 0 | 1 | 0 | — | 1 | HisExecuteGroup (1) |
| `api/HisExecuteGroup/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisExecuteGroup (1) |
| `api/HisExecuteGroup/Get` | chung | 4 | 4 | 9 | `HIS_EXECUTE_GROUP` | 10 | AssignService (4), HisExecuteGroup (3), Library.PrintBordereau (2), LocalCacheManager (2), CallPatientCashierV3 (1), HIS.Desktop (1), HIS.UC.FormType (1), HisAssignBlood (1), ReportAll (1), ServicePackageView (1) |
| `api/HisExecuteGroup/Update` | riêng | 0 | 1 | 0 | — | 1 | HisExecuteGroup (1) |
| `api/HisExecuteRole/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisExecuteRole (2) |
| `api/HisExecuteRole/Create` | riêng | 0 | 1 | 0 | — | 1 | HisExecuteRole (1) |
| `api/HisExecuteRole/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisExecuteRole (1) |
| `api/HisExecuteRole/Get` | chung | 13 | 9 | 73 | `HIS_EXECUTE_ROLE` | 29 | SurgServiceReqExecute (26), ServiceExecute (8), SurgServiceReqExecute2 (7), AssignService (6), Library.PrintOtherForm (6), ApprovalSurgery (5), DebateDiagnostic (4), HisSurgRemuneration (4), ImpUserTemp (3), ServiceReqList (3), EkipTemp (2), EnterInforBeforeSurgery (2), HisExecuteRole (2), LocalCacheManager (2), AllocateLostExpMestCreate (1), EquipmentSet (1), ExecuteRoleUser (1), ExecuteRoleUserImport (1), HIS.Desktop (1), HIS.UC.FormType (1), HisMestInveUser (1), HisRoleUser (1), HisSurgQuota (1), ListSurgMisuByTreatment (1), MediStockPeriod (1), Remuneration (1), ReportAll (1), SurgTreatmentList (1), TestServiceExecute (1) |
| `api/HisExecuteRole/Update` | riêng | 0 | 1 | 0 | — | 1 | HisExecuteRole (1) |
| `api/HisExecuteRoleUser/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisExecuteRoleUser/CreateList` | riêng | 3 | 0 | 0 | — | 2 | ExecuteRoleUser (2), ExecuteRoleUserImport (1) |
| `api/HisExecuteRoleUser/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | ExecuteRoleUser (2) |
| `api/HisExecuteRoleUser/Get` | riêng | 11 | 4 | 3 | `HIS_EXECUTE_ROLE_USER` | 11 | ExecuteRoleUser (4), SurgServiceReqExecute (4), ServiceExecute (2), AllocateLostExpMestCreate (1), AssignService (1), ExecuteRoleUserImport (1), HIS.UC.FormType (1), HisMestInveUser (1), HisRoleUser (1), MediStockPeriod (1), SurgServiceReqExecute2 (1) |
| `api/HisExecuteRoom/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisExecuteRoom (2) |
| `api/HisExecuteRoom/Create` | riêng | 1 | 0 | 0 | — | 1 | HisExecuteRoom (1) |
| `api/HisExecuteRoom/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportExecuteRoom (1) |
| `api/HisExecuteRoom/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisExecuteRoom (1) |
| `api/HisExecuteRoom/Get` | chung | 14 | 1 | 53 | `HIS_EXECUTE_ROOM` | 38 | ServiceReqList (6), ExroRoomImport (5), UpdateVaccinationExam (4), ExamServiceReqExecute (3), HIS.UC.ExamTreatmentFinish (3), HisPtttTable (3), RegisterV2 (3), TreatmentFinish (3), ChangeExamRoomProcess (2), HIS.UC.TreatmentFinish (2), HisServiceChangeReqList (2), Library.AlertHospitalFeeNotBHYT (2), Library.PrintTreatmentFinish (2), LocalCacheManager (2), PayClinicalResult (2), SurgTreatmentList (2), AppointmentInfo (1), AssignBed (1), AssignPaan (1), AssignPrescriptionPK (1), AssignService (1), CallPatientExam (1), HIS.Desktop (1), HIS.UC.PlusInfo (1), HisImportExecuteRoom (1), HisImportPtttTable (1), HisKskDriverList (1), LisDeliveryNoteCreateUpdate (1), MPS.Processor.Mps000427 (1), Register (1), RegisterV3 (1), SaroExro (1), ServiceReqResultView (1), SurgServiceReqExecute (1), TreatmentList (1), UpdateExamServiceReq (1), VaccinationExam (1), VaccinationExamList (1) |
| `api/HisExecuteRoom/GetCountAppointed` | riêng | 6 | 0 | 0 | — | 6 | AppointmentInfo (1), AssignPrescriptionPK (1), ExamServiceReqExecute (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.TreatmentFinish (1), TreatmentFinish (1) |
| `api/HisExecuteRoom/GetView` | chung | 4 | 5 | 111 | `V_HIS_EXECUTE_ROOM` | 57 | ExecuteRoom (10), CallPatientV6 (5), ExamServiceReqExecute (5), KidneyShiftSchedule (5), RegisterVaccination (5), AssignNutrition (4), AssignPrescriptionPK (4), CallPatientV8 (4), RegisterV3 (4), AssignServiceTest (3), AssignServiceTestMulti (3), ExroRoom (3), HemodialysisSchedule (3), HIS.UC.ExamServiceAdd (3), UpdateExamServiceReq (3), AssignBed (2), AssignNutritionEdit (2), AssignPrescriptionYHCT (2), AssignService (2), CallPatientExamV2 (2), ExaminationReqEdit (2), HisExecuteRoom (2), KskInfomantionOfficials (2), LisMachine (2), LocalCacheManager (2), Register (2), RegisterV2 (2), TreatmentAppointment (2), TreatmentList (2), ApprovalSurgery (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), CallPatientDepartment (1), CallPatientDepartmentV1 (1), CallPatientExam (1), ChangeExamRoomProcess (1), EnterKskInfomantion (1), EnterKskInfomantionQD831 (1), EnterKskInfomantionVer2 (1), ExamServiceAdd (1), HIS.Desktop (1), HIS.UC.FormType (1), HIS.UC.ServiceRoom (1), HIS.UC.ServiceRoom Edit (1), HisAssignBlood (1), Library.PrintTestTotal (1), Library.PrintTreatmentFinish (1), LisBacAntibiotic (1), Optometrist (1), PayClinicalResult (1), ReportAll (1), ReportCreate (1), ReportTypeList (1), SampleCollectionRoom (1), SAR.Desktop.Plugins.SarRetyFofi (1), TestConnectDeviceSample (1), TreatmentFinish (1) |
| `api/HisExecuteRoom/GetView1` | riêng | 6 | 0 | 0 | — | 6 | HIS.UC.ServiceRoom Edit (1), HIS.UC.UCServiceRoomInfo (1), Register (1), RegisterExamKiosk (1), RegisterV2 (1), RegisterV3 (1) |
| `api/HisExecuteRoom/PauseEnclitic` | riêng | 1 | 0 | 0 | — | 1 | ExecuteRoom (1) |
| `api/HisExecuteRoom/Update` | riêng | 1 | 0 | 0 | — | 1 | HisExecuteRoom (1) |
| `api/HisExeServiceModule/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisExeServiceModule (2) |
| `api/HisExeServiceModule/Create` | riêng | 0 | 1 | 0 | — | 1 | HisExeServiceModule (1) |
| `api/HisExeServiceModule/Delete` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisExeServiceModule/Get` | riêng | 5 | 2 | 5 | `HIS_EXE_SERVICE_MODULE` | 10 | HisExeServiceModule (2), HisServiceType (2), ContentSubclinical (1), ExecuteRoom (1), HIS.Desktop (1), HisService (1), OtherFormAssTreatment (1), PaanExecuteList (1), PayClinicalResult (1), SereServTein (1) |
| `api/HisExeServiceModule/Update` | riêng | 0 | 1 | 0 | — | 1 | HisExeServiceModule (1) |
| `api/HisExmeReasonCfg/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | ExpMestReasonCfg (2) |
| `api/HisExmeReasonCfg/Create` | riêng | 1 | 0 | 0 | — | 1 | ExpMestReasonCfg (1) |
| `api/HisExmeReasonCfg/Delete` | riêng | 1 | 0 | 0 | — | 1 | ExpMestReasonCfg (1) |
| `api/HisExmeReasonCfg/Get` | riêng | 1 | 0 | 7 | `HIS_EXME_REASON_CFG` | 4 | AssignPrescriptionPK (3), AssignPrescriptionYHCT (3), AssignPrescriptionCLS (1), ExpMestReasonCfg (1) |
| `api/HisExmeReasonCfg/GetView` | riêng | 1 | 0 | 0 | — | 1 | ExpMestReasonCfg (1) |
| `api/HisExmeReasonCfg/Update` | riêng | 1 | 0 | 0 | — | 1 | ExpMestReasonCfg (1) |
| `api/HisExpBltyService/GetView` | riêng | 6 | 0 | 0 | — | 3 | HisCheckBeforeTransfusionBlood (3), BrowseExportTicket (2), ExpMestViewDetail (1) |
| `api/HisExpBltyService/Update` | riêng | 1 | 0 | 0 | — | 1 | HisCheckBeforeTransfusionBlood (1) |
| `api/HisExpeExpMest/Create` | riêng | 0 | 1 | 0 | — | 1 | AllocateExpeExpMestCreate (1) |
| `api/HisExpeExpMest/GetView` | riêng | 0 | 2 | 0 | — | 1 | AllocateExpeExpMestCreate (2) |
| `api/HisExpiredDateCfg/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisExpiredDateCFG (2) |
| `api/HisExpiredDateCfg/Create` | riêng | 1 | 0 | 0 | — | 1 | HisExpiredDateCFG (1) |
| `api/HisExpiredDateCfg/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisExpiredDateCFG (1) |
| `api/HisExpiredDateCfg/Get` | riêng | 2 | 0 | 2 | `HIS_EXPIRED_DATE_CFG` | 2 | HisExpiredDateCFG (2), ImpMestCreate (2) |
| `api/HisExpiredDateCfg/Update` | riêng | 1 | 0 | 0 | — | 1 | HisExpiredDateCFG (1) |
| `api/HisExpMedimateUsed/Delete` | riêng | 1 | 0 | 0 | — | 1 | MedicineIsUsedPatient (1) |
| `api/HisExpMedimateUsed/Get` | riêng | 5 | 0 | 0 | — | 4 | Library.XmlPrecheck (2), ExportXmlQD130 (1), MedicineIsUsedPatient (1), TreatmentFinish (1) |
| `api/HisExpMedimateUsed/Used` | riêng | 1 | 0 | 0 | — | 1 | MedicineIsUsedPatient (1) |
| `api/HisExpMest/Absent` | riêng | 2 | 0 | 0 | — | 2 | PrepareAndExport (1), PrepareAndExportByArea (1) |
| `api/HisExpMest/AggrApprove` | riêng | 5 | 0 | 0 | — | 4 | HisAggrExpMestList (2), AggrApprove (1), AggrExpMestDetail (1), PrepareAndExport (1) |
| `api/HisExpMest/AggrCreate` | riêng | 1 | 0 | 0 | — | 1 | ExpMestAggregate (1) |
| `api/HisExpMest/AggrDelete` | riêng | 6 | 0 | 0 | — | 4 | HisAggrExpMestList (2), PrepareAndExport (2), ApproveKskTreatment (1), ExpMestAggregate (1) |
| `api/HisExpMest/AggrExamApprove` | riêng | 6 | 1 | 0 | — | 6 | HisExportMestMedicine (2), AggrExpMestDetail (1), ApprovalExportPrescription (1), ApprovalPrescriptionPK (1), HisRadixChangeCabinetList (1), PrepareAndExport (1) |
| `api/HisExpMest/AggrExamApproveList` | riêng | 1 | 0 | 0 | — | 1 | PrepareAndExportByArea (1) |
| `api/HisExpMest/AggrExamByTreatAndStock` | riêng | 0 | 1 | 0 | — | 1 | AggregateAndIssuePrescriptionOrderNumber (1) |
| `api/HisExpMest/AggrExamCreate` | riêng | 1 | 0 | 0 | — | 1 | ExpMestAggrExam (1) |
| `api/HisExpMest/AggrExamDelete` | riêng | 8 | 0 | 0 | — | 5 | HisExportMestMedicine (2), PrepareAndExport (2), PrepareAndExportByArea (2), ExpMestAggrExam (1), HisRadixChangeCabinetList (1) |
| `api/HisExpMest/AggrExamExport` | riêng | 8 | 1 | 0 | — | 7 | HisExportMestMedicine (2), PrepareAndExport (2), AggrExpMestDetail (1), ApprovalExportPrescription (1), ApprovalPrescriptionPK (1), BrowseExportTicket (1), HisRadixChangeCabinetList (1) |
| `api/HisExpMest/AggrExamExportList` | riêng | 2 | 0 | 0 | — | 1 | PrepareAndExportByArea (2) |
| `api/HisExpMest/AggrExamRemove` | riêng | 2 | 0 | 0 | — | 2 | AggrExpMestDetail (1), ExpMestDetailBCS (1) |
| `api/HisExpMest/AggrExamUnapprove` | riêng | 4 | 1 | 0 | — | 4 | HisExportMestMedicine (2), ApprovalPrescriptionPK (1), HisRadixChangeCabinetList (1), PrepareAndExport (1) |
| `api/HisExpMest/AggrExamUnapproveList` | riêng | 1 | 0 | 0 | — | 1 | PrepareAndExportByArea (1) |
| `api/HisExpMest/AggrExamUnexport` | riêng | 4 | 1 | 0 | — | 4 | HisExportMestMedicine (2), ApprovalPrescriptionPK (1), HisRadixChangeCabinetList (1), PrepareAndExport (1) |
| `api/HisExpMest/AggrExamUnExportList` | riêng | 1 | 0 | 0 | — | 1 | PrepareAndExportByArea (1) |
| `api/HisExpMest/AggrExport` | riêng | 2 | 4 | 0 | — | 4 | HisAggrExpMestList (2), PrepareAndExport (2), AggrExpMestDetail (1), ApproveKskTreatment (1) |
| `api/HisExpMest/AggrRemove` | riêng | 2 | 0 | 0 | — | 2 | AggrExpMestDetail (1), ExpMestDetailBCS (1) |
| `api/HisExpMest/AggrUnapprove` | riêng | 3 | 0 | 0 | — | 2 | HisAggrExpMestList (2), ApproveKskTreatment (1) |
| `api/HisExpMest/AggrUnexport` | riêng | 4 | 0 | 0 | — | 3 | HisAggrExpMestList (2), ApproveKskTreatment (1), PrepareAndExport (1) |
| `api/HisExpMest/Approve` | riêng | 13 | 2 | 0 | — | 11 | ExpMestViewDetail (4), HisExportMestMedicine (2), ApprovalExportPrescription (1), ApprovalPrescriptionPK (1), ApproveExpMestBCS (1), BrowseExportTicket (1), ExpMestDetailBCS (1), HisExportChmsList (1), HisRadixChangeCabinetList (1), MedicineSaleBill (1), Vaccination (1) |
| `api/HisExpMest/ApproveNotTaken` | riêng | 1 | 0 | 0 | — | 1 | NotTakenApprove (1) |
| `api/HisExpMest/BaseAdditionCreate` | riêng | 2 | 0 | 0 | — | 1 | RadixChangeCabinet (2) |
| `api/HisExpMest/BaseAdditionUpdate` | riêng | 2 | 0 | 0 | — | 1 | RadixChangeCabinet (2) |
| `api/HisExpMest/BaseApprove` | riêng | 1 | 0 | 0 | — | 1 | BrowseExportTicket (1) |
| `api/HisExpMest/BaseCompensationCreate` | riêng | 1 | 0 | 0 | — | 1 | BaseCompensationCreate (1) |
| `api/HisExpMest/BaseCompensationDelete` | riêng | 4 | 0 | 0 | — | 4 | BaseCompensationCreate (1), CompensationByBaseCreate (1), ExpMestBCSCreate (1), HisExportMestMedicine (1) |
| `api/HisExpMest/BaseDelete` | riêng | 1 | 0 | 0 | — | 1 | HisRadixChangeCabinetList (1) |
| `api/HisExpMest/BaseExport` | riêng | 3 | 0 | 0 | — | 3 | BrowseExportTicket (1), ExpMestViewDetail (1), HisRadixChangeCabinetList (1) |
| `api/HisExpMest/BaseReductionCreate` | riêng | 2 | 0 | 0 | — | 1 | RadixChangeCabinet (2) |
| `api/HisExpMest/BaseReductionUpdate` | riêng | 2 | 0 | 0 | — | 1 | RadixChangeCabinet (2) |
| `api/HisExpMest/BaseUnapprove` | riêng | 2 | 0 | 0 | — | 1 | HisRadixChangeCabinetList (2) |
| `api/HisExpMest/BaseUnexport` | riêng | 1 | 0 | 0 | — | 1 | HisRadixChangeCabinetList (1) |
| `api/HisExpMest/BcsCreate` | riêng | 1 | 0 | 0 | — | 1 | ExpMestBCSCreate (1) |
| `api/HisExpMest/Call` | riêng | 4 | 0 | 0 | — | 2 | PrepareAndExport (2), PrepareAndExportByArea (2) |
| `api/HisExpMest/CancelExport` | riêng | 0 | 2 | 0 | — | 2 | HisPrescriptionList (1), HisSaleExpMestList (1) |
| `api/HisExpMest/CancelNationalCode` | riêng | 1 | 0 | 0 | — | 1 | ContactDrugstore (1) |
| `api/HisExpMest/CheckCongMuaSam` | riêng | 0 | 4 | 0 | — | 4 | HisExportMestMedicine (1), HisImportMestMedicine (1), ImpMestViewDetail (1), ManuImpMestEdit (1) |
| `api/HisExpMest/ChmsCreate` | riêng | 1 | 0 | 0 | — | 1 | ExpMestChmsCreate (1) |
| `api/HisExpMest/ChmsCreateList` | riêng | 1 | 0 | 0 | — | 1 | ExpMestChmsCreate (1) |
| `api/HisExpMest/ChmsUpdate` | riêng | 2 | 0 | 0 | — | 2 | ExpMestChmsCreate (1), ExpMestChmsUpdate (1) |
| `api/HisExpMest/CompensationByBaseCreate` | riêng | 1 | 0 | 0 | — | 1 | CompensationByBaseCreate (1) |
| `api/HisExpMest/CompensationByBaseDelete` | riêng | 4 | 0 | 0 | — | 4 | BaseCompensationCreate (1), CompensationByBaseCreate (1), ExpMestBCSCreate (1), HisExportMestMedicine (1) |
| `api/HisExpMest/ConfirmAndGetDetail` | riêng | 2 | 0 | 0 | — | 1 | PrepareAndExport (2) |
| `api/HisExpMest/ConfirmAndGetDetails` | riêng | 3 | 0 | 0 | — | 1 | PrepareAndExportByArea (3) |
| `api/HisExpMest/Decline` | riêng | 5 | 0 | 0 | — | 4 | HisExportMestMedicine (2), HisAggrExpMestList (1), HisExportChmsList (1), HisRadixChangeCabinetList (1) |
| `api/HisExpMest/Delete` | chung | 0 | 12 | 0 | — | 10 | HisExportMestMedicine (3), BaseCompensationCreate (1), ChmsExpMestList (1), CompensationByBaseCreate (1), DepaExpMestList (1), ExpMestBCSCreate (1), HisExportChmsList (1), HisPrescriptionList (1), HisRadixChangeCabinetList (1), HisSaleExpMestList (1) |
| `api/HisExpMest/DepaCreate` | riêng | 1 | 0 | 0 | — | 1 | ExpMestDepaCreate (1) |
| `api/HisExpMest/DepaUpdate` | riêng | 2 | 0 | 0 | — | 1 | ExpMestDepaUpdate (2) |
| `api/HisExpMest/Export` | chung | 0 | 23 | 0 | — | 15 | HisExportMestMedicine (4), BrowseExportTicket (2), ExpMestDetailBCS (2), ExpMestViewDetail (2), HisExportChmsList (2), HisRadixChangeCabinetList (2), ApprovalExportPrescription (1), ApprovalPrescriptionPK (1), ApproveAggrExpMest (1), ChmsExpMestList (1), DepaExpMestList (1), HisPrescriptionList (1), HisSaleExpMestList (1), MedicineSaleBill (1), Vaccination (1) |
| `api/HisExpMest/ExportBlood` | chung | 0 | 1 | 0 | — | 1 | ExportBlood (1) |
| `api/HisExpMest/Finish` | riêng | 4 | 0 | 0 | — | 2 | HisExportMestMedicine (2), HisRadixChangeCabinetList (2) |
| `api/HisExpMest/Get` | chung | 92 | 52 | 1 | `HIS_EXP_MEST` | 80 | ExamServiceReqExecute (9), ServiceReqList (9), AntibioticRequestList (7), TrackingCreate (7), AggrImpMestPrintFilter (6), AssignPrescriptionPK (5), TreatmentList (5), AggrExpMestPrintFilter (3), ApproveAggrExpMest (3), BrowseExportTicket (3), ExpMestViewDetail (3), Library.PrintPrescription (3), PublicMedicineGeneral (3), AllocateExecuteRoom (2), ApprovalExamSpecialist (2), BedRoomPartial (2), ContactDrugstore (2), ExecuteRoom (2), Hemodialysis (2), HisAssignBlood (2), HisCheckBeforeTransfusionBlood (2), HisExportMestMedicine (2), NotTakenApprove (2), PharmacyCashier (2), TransactionList (2), AggrApprove (1), AggrExpMestDetail (1), ApprovalExamAnesthesia (1), ApproveExpMestBCS (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), BaseCompensationCreate (1), CallPatientDrugStoreCashier (1), CallPatientDrugStoreDispense (1), CallPatientExpMest (1), CompensationByBaseCreate (1), CreateTransReqQR (1), DispenseDetail (1), DispenseMedicine (1), ExpMestAggrExam (1), ExpMestBCSCreate (1), ExpMestDepaUpdate (1), ExpMestOtherExport (1), ExpMestSaleCreate (1), ExpMestSaleEdit (1), HIS.UC.PatientSelect (1), HistoryMaterial (1), HistoryMedicine (1), HisTrackingList (1), ImpMestCreate (1), ImpMestLookup (1), ImpMestViewDetail (1), InterconnectionPrescription (1), Library.PrintPublicMedicines (1), Library.PrintTreatmentFinish (1), MedicineIsUsedPatient (1), MediStockInventory (1), MobaDepaCreate (1), MobaSaleCreate (1), MPS.Processor.Mps000442 (1), PackingMaterial (1), PayClinicalResult (1), PrepareAndExport (1), PrepareAndExportByArea (1), PrescriptionAbsentList (1), PublicMedicineByDate (1), PublicMedicineByPhased (1), PublicMedicineMultiPatient (1), PublicServiceBedRoom (1), PublicServices_NT (1), ServiceReqUpdateInstruction (1), SurgServiceReqExecute (1), TrackingInMediRecord (1), TransactionBill (1), TransactionCancel (1), TreatmentFinish (1), TreatmentHistory (1), TreatmentLockFee (1), Vaccination (1) |
| `api/HisExpMest/get` | riêng | 3 | 0 | 0 | — | 3 | AdjustmentTransaction (1), TransactionBill (1), TransactionBillTwoInOne (1) |
| `api/HisExpMest/GetBcsMoreInfo` | riêng | 4 | 0 | 0 | — | 4 | BaseCompensationCreate (1), ExpMestBCSCreate (1), ExpMestDetailBCS (1), ExpMestViewDetail (1) |
| `api/HisExpMest/GetExpMestDetail1` | riêng | 2 | 0 | 0 | — | 1 | DrugStoreDebt (2) |
| `api/HisExpMest/GetExpMestGroupByTreatment` | riêng | 1 | 0 | 0 | — | 1 | ApprovalPrescriptionPK (1) |
| `api/HisExpMest/GetExpMestTutorial` | riêng | 1 | 0 | 0 | — | 1 | AssignPrescriptionPK (1) |
| `api/HisExpMest/GetForSale` | riêng | 1 | 0 | 0 | — | 1 | ExpMestSaleCreate (1) |
| `api/HisExpMest/GetSummary` | riêng | 1 | 0 | 0 | — | 1 | HisExportMestMedicine (1) |
| `api/HisExpMest/GetVIew` | riêng | 2 | 0 | 0 | — | 2 | CreateTransReqQR (1), TransactionList (1) |
| `api/HisExpMest/GetView` | chung | 89 | 63 | 0 | — | 66 | ApprovalPrescriptionPK (8), ExpMestViewDetail (8), AnticipateCreateV2 (6), ImpMestLookup (6), ImpMestViewDetail (6), MediStockSummary (6), MediStockSummaryWithImpExp (6), ExpMestAggregate (5), HisExportMestMedicine (5), MedicineSaleBill (5), TransactionList (4), ConfirmPresBlood (3), ExpMestAggrExam (3), ExpMestSaleCreate (3), ExpMestSaleCreateV2 (3), ExpMestSaleTransactionList (3), HisAggrExpMestList (3), HisCheckBeforeTransfusionBlood (3), HisRadixChangeCabinetList (3), ImpMestChmsCreate (3), AggrExpMestDetail (2), ApprovalExportPrescription (2), BaseCompensationCreate (2), BrowseExportTicket (2), ExpMestBCSCreate (2), ExpMestDepaCreate (2), ExpMestDetailBCS (2), ExpMestOtherExport (2), ExportBlood (2), HisExpMestMediMate (2), HisExportChmsList (2), Library.PrintBordereau (2), MobaSaleCreate (2), TreatmentList (2), AggrApprove (1), AggrExpMestPrintFilter (1), ApproveAggrExpMest (1), ApproveKskTreatment (1), CompensationByBaseCreate (1), CreateTransReqQR (1), DispenseDetail (1), DispenseMedicine (1), ExpBloodChmsCreate (1), ExpMestChmsCreate (1), ExpMestChmsUpdate (1), ExpMestDepaUpdate (1), HisImportMestMedicine (1), HisRoleUser (1), HistoryMaterial (1), HistoryMedicine (1), ImpMestCreate (1), Library.PrintAggrExpMest (1), Library.PrintTestTotal (1), ListPresBloodConfirm (1), MobaBloodCreate (1), MobaCabinetCreate (1), MobaDepaCreate (1), MobaExamPresCreate (1), MobaImpMestCreate (1), MobaPrescriptionCreate (1), PharmacyCashier (1), PrepareAndExportByArea (1), RadixChangeCabinet (1), ServiceReqSessionDetail (1), Transaction (1), TransactionBillListPrint (1) |
| `api/HisExpMest/GetView1` | chung | 6 | 2 | 0 | — | 6 | AllocateLostExpMestCreate (3), AllocateLiquExpMestCreate (1), ChmsExpMestList (1), DepaExpMestList (1), ExpMestViewDetail (1), HisExportChmsList (1) |
| `api/HisExpMest/GetView2` | riêng | 2 | 0 | 0 | — | 2 | HisExportMestMedicine (1), ListPresBloodConfirm (1) |
| `api/HisExpMest/GetView3` | riêng | 1 | 0 | 0 | — | 1 | HisAggrExpMestList (1) |
| `api/HisExpMest/GetView4` | riêng | 2 | 0 | 0 | — | 2 | BrowseExportTicket (1), HisRadixChangeCabinetList (1) |
| `api/HisExpMest/GetView5Dynamic` | riêng | 4 | 0 | 0 | — | 2 | BaseCompensationCreate (2), ExpMestBCSCreate (2) |
| `api/HisExpMest/GetViewWithoutDataDomainFilter` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExpMest/GetWithoutDataDomainFilter` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExpMest/InPresApprove` | riêng | 7 | 0 | 0 | — | 6 | HisExportMestMedicine (2), ApprovalExportPrescription (1), ExpMestDetailBCS (1), ExpMestViewDetail (1), HisExportChmsList (1), HisRadixChangeCabinetList (1) |
| `api/HisExpMest/InPresExport` | riêng | 8 | 0 | 0 | — | 7 | HisExportMestMedicine (2), ApprovalExportPrescription (1), BrowseExportTicket (1), ExpMestDetailBCS (1), ExpMestViewDetail (1), HisExportChmsList (1), HisRadixChangeCabinetList (1) |
| `api/HisExpMest/InPresUnapprove` | riêng | 4 | 0 | 0 | — | 3 | HisExportMestMedicine (2), HisExportChmsList (1), HisRadixChangeCabinetList (1) |
| `api/HisExpMest/InPresUnexport` | riêng | 4 | 0 | 0 | — | 3 | HisExportMestMedicine (2), HisExportChmsList (1), HisRadixChangeCabinetList (1) |
| `api/HisExpMest/ManuCreate` | riêng | 1 | 0 | 0 | — | 1 | ManuExpMestCreate (1) |
| `api/HisExpMest/ManuUpdate` | riêng | 1 | 0 | 0 | — | 1 | ManuExpMestCreate (1) |
| `api/HisExpMest/NotTaken` | riêng | 2 | 0 | 0 | — | 2 | HisExportMestMedicine (1), HisRadixChangeCabinetList (1) |
| `api/HisExpMest/OtherCreate` | riêng | 1 | 0 | 0 | — | 1 | ExpMestOtherExport (1) |
| `api/HisExpMest/OtherUpdate` | riêng | 1 | 0 | 0 | — | 1 | ExpMestOtherExport (1) |
| `api/HisExpMest/PharmacyCashierExpCancel` | riêng | 2 | 0 | 0 | — | 1 | ExpMestSaleTransactionList (2) |
| `api/HisExpMest/PharmacyCashierExpInvoice` | riêng | 1 | 0 | 0 | — | 1 | PharmacyCashier (1) |
| `api/HisExpMest/PharmacyCashierGet` | riêng | 1 | 0 | 0 | — | 1 | ExpMestSaleTransactionList (1) |
| `api/HisExpMest/PharmacyCashierPay` | riêng | 1 | 0 | 0 | — | 1 | PharmacyCashier (1) |
| `api/HisExpMest/PresBloodConfirm` | riêng | 1 | 0 | 0 | — | 1 | ConfirmPresBlood (1) |
| `api/HisExpMest/PresBloodUnconfirm` | riêng | 1 | 0 | 0 | — | 1 | ListPresBloodConfirm (1) |
| `api/HisExpMest/RecoverNotTaken` | riêng | 1 | 0 | 0 | — | 1 | HisExportMestMedicine (1) |
| `api/HisExpmest/RemoveAggr` | chung | 0 | 1 | 0 | — | 1 | ApproveAggrExpMest (1) |
| `api/HisExpMest/SaleCreate` | riêng | 0 | 1 | 0 | — | 1 | ExpMestSaleCreateV2 (1) |
| `api/HisExpMest/SaleCreateBillList` | riêng | 1 | 0 | 0 | — | 1 | ExpMestSaleCreate (1) |
| `api/HisExpMest/SaleCreateList` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisExpMest/SaleCreateListSdo` | riêng | 1 | 0 | 0 | — | 1 | ExpMestSaleCreate (1) |
| `api/HisExpMest/SaleUpdate` | riêng | 0 | 1 | 0 | — | 1 | ExpMestSaleCreateV2 (1) |
| `api/HisExpMest/SaleUpdateList` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisExpMest/SaleUpdateListSdo` | riêng | 1 | 0 | 0 | — | 1 | ExpMestSaleCreate (1) |
| `api/HisExpMest/TestCreate` | riêng | 1 | 0 | 0 | — | 1 | HisExpMestLaboratory (1) |
| `api/HisExpMest/UnAbsent` | riêng | 2 | 0 | 0 | — | 1 | PrepareAndExportByArea (2) |
| `api/HisExpMest/Unapprove` | riêng | 10 | 0 | 0 | — | 8 | HisExportMestMedicine (3), ApprovalPrescriptionPK (1), ExpMestSaleCreate (1), ExpMestSaleTransactionList (1), HisExportChmsList (1), HisRadixChangeCabinetList (1), TransactionList (1), Vaccination (1) |
| `api/HisExpMest/Undecline` | riêng | 5 | 0 | 0 | — | 3 | HisExportMestMedicine (2), HisRadixChangeCabinetList (2), HisExportChmsList (1) |
| `api/HisExpMest/Unexport` | riêng | 10 | 0 | 0 | — | 8 | HisExportMestMedicine (3), ApprovalPrescriptionPK (1), ExpMestSaleCreate (1), ExpMestSaleTransactionList (1), HisExportChmsList (1), HisRadixChangeCabinetList (1), TransactionList (1), Vaccination (1) |
| `api/HisExpMest/UnUsedList` | riêng | 1 | 0 | 0 | — | 1 | MedicineIsUsedPatient (1) |
| `api/HisExpMest/UpdateNationalCode` | riêng | 1 | 0 | 0 | — | 1 | ContactDrugstore (1) |
| `api/HisExpMest/UpdatePressInApprove` | riêng | 0 | 1 | 0 | — | 1 | AggrExpMestDetail (1) |
| `api/HisExpMest/UpdateReason` | riêng | 4 | 0 | 0 | — | 3 | AggrExpMestDetail (2), ExpMestViewDetail (1), HisExportMestMedicine (1) |
| `api/HisExpMest/UpdateSentErx` | riêng | 1 | 0 | 0 | — | 1 | InterconnectionPrescription (1) |
| `api/HisExpMest/UpdateStatus` | chung | 0 | 11 | 0 | — | 5 | ChmsExpMestList (3), HisPrescriptionList (3), DepaExpMestList (2), HisSaleExpMestList (2), ApproveAggrExpMest (1) |
| `api/HisExpMest/UpdateTestInfo` | riêng | 1 | 0 | 0 | — | 1 | HisCheckBeforeTransfusionBlood (1) |
| `api/HisExpMest/UsedList` | riêng | 1 | 0 | 0 | — | 1 | MedicineIsUsedPatient (1) |
| `api/HisExpMest/VitaminACreate` | riêng | 1 | 0 | 0 | — | 1 | ExpMestVitaminA (1) |
| `api/HisExpMestBlood/Get` | chung | 0 | 1 | 0 | — | 1 | ManuExpMestCreate (1) |
| `api/HisExpMestBlood/GetView` | chung | 33 | 22 | 0 | — | 33 | AnticipateCreateV2 (6), MediStockSummary (6), MediStockSummaryWithImpExp (6), HisCheckBeforeTransfusionBlood (3), BrowseExportTicket (2), ExamServiceReqExecute (2), ExpMestOtherExport (2), ExpMestViewDetail (2), HisExportMestMedicine (2), AllocateExecuteRoom (1), AntibioticRequestList (1), AssignPrescriptionPK (1), BidUpdate (1), BloodTransfusion (1), ExpMestChmsCreate (1), ExpMestChmsUpdate (1), ExpMestDepaCreate (1), ExpMestDetailBCS (1), ExportBlood (1), HisAssignBlood (1), ImpMestChmsCreate (1), InfomationExecute (1), Library.PrintPublicMedicines (1), ManuExpMestCreate (1), MobaBloodCreate (1), PublicMedicineByPhased (1), PublicMedicineGeneral (1), PublicMedicineMultiPatient (1), PublicServiceBedRoom (1), PublicServices_NT (1), ServiceReqList (1), ServiceReqSessionDetail (1), TreatmentList (1) |
| `api/HisExpMestBlty/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExpMestBlty/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExpMestBlty/GetView` | chung | 1 | 2 | 0 | — | 3 | ExportBlood (1), HisPrescriptionList (1), HisSaleExpMestList (1) |
| `api/HisExpMestBltyReq/Get` | riêng | 6 | 1 | 0 | — | 6 | ExpMestChmsUpdate (2), ExpMestChmsCreate (1), ExpMestDepaCreate (1), ExpMestViewDetail (1), HisAssignBlood (1), ServiceReqList (1) |
| `api/HisExpMestBltyReq/GetView` | riêng | 11 | 2 | 0 | — | 8 | ExpMestViewDetail (3), ExamServiceReqExecute (2), AssignPrescriptionPK (1), ConfirmPresBlood (1), ExpMestDetailBCS (1), HisAssignBlood (1), ListPresBloodConfirm (1), TreatmentList (1) |
| `api/HisExpMestBltyReq/GetView1` | riêng | 6 | 4 | 0 | — | 9 | HisExportMestMedicine (2), AllocateExecuteRoom (1), AntibioticRequestList (1), BrowseExportTicket (1), ConfirmPresBlood (1), ExpMestDetailBCS (1), ExpMestViewDetail (1), HisAssignBlood (1), ServiceReqList (1) |
| `api/HisExpMestBltyReq/GetView2` | riêng | 11 | 0 | 0 | — | 5 | Bordereau (4), TrackingCreate (4), ApprovalExamSpecialist (1), ExamServiceReqExecute (1), HisTrackingList (1) |
| `api/HisExpMestMaterial/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisExpMestMaterial/Get` | chung | 30 | 6 | 0 | — | 28 | ExamServiceReqExecute (3), ServiceReqList (3), TrackingCreate (3), AssignPrescriptionPK (2), ExpMestViewDetail (2), AggrApprove (1), AggrExpMestDetail (1), ApprovalExamSpecialist (1), ApproveExpMestBCS (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), BaseCompensationCreate (1), BrowseExportTicket (1), ExecuteRoom (1), ExpMestAggrExam (1), ExpMestChmsUpdate (1), HisTrackingList (1), Library.PrintPrescription (1), Library.PrintTestTotal (1), ManuExpMestCreate (1), MaterialUpdate (1), ServiceReqPatient (1), SurgServiceReqExecute (1), TrackingInMediRecord (1), TransactionBill (1), TreatmentList (1), TreatmentLockFee (1) |
| `api/HisExpMestMaterial/GetVIew` | riêng | 9 | 0 | 0 | — | 8 | ExpMestSaleCreateV2 (2), CreateTransReqQR (1), ImpMestLookup (1), ImpMestViewDetail (1), MedicineSaleBill (1), MobaSaleCreate (1), PharmacyCashier (1), TransactionList (1) |
| `api/HisExpMestMaterial/GetView` | chung | 65 | 62 | 0 | — | 80 | AnticipateCreateV2 (6), MediStockSummary (6), MediStockSummaryWithImpExp (6), AggrExpMestPrintFilter (4), ExpMestBCSCreate (3), ExpMestViewDetail (3), ImpMestLookup (3), ImpMestViewDetail (3), MobaCabinetCreate (3), ApprovalPrescriptionPK (2), ApproveAggrExpMest (2), AssignPrescriptionPK (2), BrowseExportTicket (2), ConfirmPresBlood (2), DispenseDetail (2), ExamServiceReqExecute (2), ExpMestAggrExam (2), ExpMestDepaCreate (2), ExpMestOtherExport (2), ExpMestSaleCreate (2), Library.PrintTestTotal (2), MedicineSaleBill (2), MobaDepaCreate (2), MobaExamPresCreate (2), MobaImpMestCreate (2), MobaPrescriptionCreate (2), MobaSaleCreate (2), TreatmentList (2), AggrApprove (1), AggrExpMestDetail (1), AnticipateCreate (1), ApprovalExportPrescription (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), BaseCompensationBillCreate (1), BaseCompensationCreate (1), BidUpdate (1), CompensationByBaseCreate (1), CreateTransReqQR (1), DispenseMedicine (1), ExpMestAggregate (1), ExpMestChmsCreate (1), ExpMestChmsUpdate (1), ExpMestDepaUpdate (1), ExpMestDetailBCS (1), ExpMestSaleCreateV2 (1), ExpMestSaleEdit (1), ExpMestSaleTransactionList (1), HIS.UC.FormType (1), HIS.UC.PeriousExpMestList (1), HisExpMestMediMate (1), HisImportMestMedicine (1), HisRoleUser (1), HistoryMaterial (1), ImpMestChmsCreate (1), ImpMestCreate (1), InfomationExecute (1), Library.PrintAggrExpMest (1), Library.PrintPrescription (1), Library.PrintPublicMedicines (1), ManuExpMestCreate (1), MaterialUseCount (1), MedicineIsUsedPatient (1), MediStockInventory (1), PackingMaterial (1), PharmacyCashier (1), PrepareAndExport (1), PrepareAndExportByArea (1), PublicMedicineByDate (1), PublicMedicineByPhased (1), PublicMedicineGeneral (1), PublicMedicineMultiPatient (1), PublicServiceBedRoom (1), PublicServices_NT (1), RadixChangeCabinet (1), ServiceReqSessionDetail (1), SurgServiceReqExecute (1), TransactionBillListPrint (1), TransactionList (1) |
| `api/HisExpMestMaterial/GetView1` | chung | 0 | 4 | 0 | — | 4 | AntibioticRequestList (1), ExpMestDetailBCS (1), ExpMestViewDetail (1), HisExportMestMedicine (1) |
| `api/HisExpMestMaterial/GetView2` | riêng | 3 | 0 | 0 | — | 3 | DispenseMedicine (1), ExpMestSaleCreate (1), PackingMaterial (1) |
| `api/HisExpMestMaterial/GetViewByAggrExpMestIdAndGroupByMaterial` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExpMestMaterial/Unused` | riêng | 1 | 0 | 0 | — | 1 | MedicineIsUsedPatient (1) |
| `api/HisExpMestMaterial/Used` | riêng | 1 | 0 | 0 | — | 1 | MedicineIsUsedPatient (1) |
| `api/HisExpMestMaty/GetView` | chung | 0 | 1 | 0 | — | 1 | ExpMestSaleEdit (1) |
| `api/HisExpMestMatyReq/GET` | riêng | 1 | 0 | 0 | — | 1 | ExpMestViewDetail (1) |
| `api/HisExpMestMatyReq/Get` | riêng | 33 | 0 | 0 | — | 23 | HisExportMestMedicine (3), BaseCompensationCreate (2), BrowseExportTicket (2), ExpMestChmsUpdate (2), ExpMestDepaCreate (2), ExpMestDepaUpdate (2), HisRadixChangeCabinetList (2), RadixChangeCabinet (2), TrackingCreate (2), AggrApprove (1), AggrExpMestPrintFilter (1), AntibioticRequestList (1), ApproveExpMestBCS (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), CompensationByBaseCreate (1), ConfirmPresBlood (1), ExpMestChmsCreate (1), ExpMestDetailBCS (1), ExpMestViewDetail (1), HisExportChmsList (1) |
| `api/HisExpMestMatyReq/get` | riêng | 4 | 0 | 0 | — | 3 | ExpMestBCSCreate (2), BaseCompensationCreate (1), CompensationByBaseCreate (1) |
| `api/HisExpMestMatyReq/GetView` | riêng | 3 | 0 | 0 | — | 3 | AggrApprove (1), BrowseExportTicket (1), ExpMestViewDetail (1) |
| `api/HisExpMestMedicine/Get` | chung | 34 | 7 | 0 | — | 31 | AssignPrescriptionPK (3), ContactDrugstore (3), ExamServiceReqExecute (3), ServiceReqList (3), TrackingCreate (3), AggrApprove (1), AggrExpMestDetail (1), ApprovalExamSpecialist (1), ApproveExpMestBCS (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), BaseCompensationCreate (1), BrowseExportTicket (1), ExecuteRoom (1), ExpMestAggrExam (1), ExpMestChmsUpdate (1), ExpMestViewDetail (1), Hemodialysis (1), HisAdr (1), HisAggrExpMestList (1), HisTrackingList (1), Library.PrintPrescription (1), Library.PrintTestTotal (1), ManuExpMestCreate (1), MedicineUpdate (1), ServiceReqPatient (1), TrackingInMediRecord (1), TransactionBill (1), TreatmentList (1), TreatmentLockFee (1) |
| `api/HisExpMestMedicine/GetLView1` | riêng | 1 | 0 | 0 | — | 1 | AssignPrescriptionPK (1) |
| `api/HisExpMestMedicine/GetSdoByTreatmentId` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExpMestMedicine/GetVIew` | riêng | 12 | 0 | 0 | — | 11 | ExpMestSaleCreateV2 (2), CreateTransReqQR (1), ExpMestSaleCreate (1), ExpMestViewDetail (1), HisExportMestMedicine (1), ImpMestLookup (1), ImpMestViewDetail (1), MedicineSaleBill (1), MobaSaleCreate (1), PharmacyCashier (1), TransactionList (1) |
| `api/HisExpMestMedicine/GetView` | chung | 80 | 77 | 0 | — | 93 | AnticipateCreateV2 (6), MediStockSummary (6), MediStockSummaryWithImpExp (6), TreatmentList (6), AssignPrescriptionPK (5), AggrExpMestPrintFilter (4), AssignPrescriptionYHCT (4), ExamServiceReqExecute (4), ExpMestBCSCreate (3), ExpMestViewDetail (3), ImpMestLookup (3), ImpMestViewDetail (3), MobaCabinetCreate (3), ApprovalPrescriptionPK (2), ApproveAggrExpMest (2), AssignPrescriptionCLS (2), AssignPrescriptionKidney (2), BrowseExportTicket (2), ConfirmPresBlood (2), ExpMestAggregate (2), ExpMestAggrExam (2), ExpMestDepaCreate (2), ExpMestOtherExport (2), ExpMestSaleCreate (2), Library.PrintTestTotal (2), Library.PrintTreatmentFinish (2), MedicineSaleBill (2), MobaDepaCreate (2), MobaExamPresCreate (2), MobaImpMestCreate (2), MobaPrescriptionCreate (2), MobaSaleCreate (2), ServiceReqList (2), TreatmentFinish (2), AggrApprove (1), AggrExpMestDetail (1), AnticipateCreate (1), ApprovalExportPrescription (1), BaseCompensationBillCreate (1), BaseCompensationCreate (1), BidUpdate (1), CompensationByBaseCreate (1), CreateTransReqQR (1), DispenseDetail (1), DispenseMedicine (1), ExecuteRoom (1), ExpMestChmsCreate (1), ExpMestChmsUpdate (1), ExpMestDepaUpdate (1), ExpMestDetailBCS (1), ExpMestSaleCreateV2 (1), ExpMestSaleEdit (1), ExpMestSaleTransactionList (1), Hemodialysis (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.FormType (1), HIS.UC.PeriousExpMestList (1), HIS.UC.TranPati (1), HIS.UC.TreatmentFinish (1), HisExpMestMediMate (1), HisImportMestMedicine (1), HisRoleUser (1), HistoryMedicine (1), ImpMestChmsCreate (1), ImpMestCreate (1), InfomationExecute (1), Library.ConnectWhoCnd (1), Library.PrintAggrExpMest (1), Library.PrintOtherForm (1), Library.PrintPrescription (1), Library.PrintPublicMedicines (1), ManuExpMestCreate (1), MedicineIsUsedPatient (1), MedicineVaccinBill (1), MediStockInventory (1), NcdInformationList (1), PayClinicalResult (1), PharmacyCashier (1), PrepareAndExport (1), PrepareAndExportByArea (1), PublicMedicineByDate (1), PublicMedicineByPhased (1), PublicMedicineGeneral (1), PublicMedicineMultiPatient (1), PublicServiceBedRoom (1), PublicServices_NT (1), RadixChangeCabinet (1), RegisterVaccination (1), ServiceReqSessionDetail (1), TransactionBillListPrint (1), TransactionList (1), Vaccination (1), VaccinationExam (1) |
| `api/HisExpMestMedicine/getView` | riêng | 1 | 0 | 0 | — | 1 | ExpMestAggregate (1) |
| `api/HisExpMestMedicine/GetView1` | chung | 0 | 4 | 0 | — | 4 | AntibioticRequestList (1), ExpMestDetailBCS (1), ExpMestViewDetail (1), HisExportMestMedicine (1) |
| `api/HisExpMestMedicine/GetView2` | riêng | 2 | 0 | 0 | — | 2 | DispenseMedicine (1), ExpMestSaleCreate (1) |
| `api/HisExpMestMedicine/GetView5` | riêng | 3 | 0 | 0 | — | 3 | RegisterV3 (1), TrackImmunizationHistoryInfor (1), VaccinationExam (1) |
| `api/HisExpMestMedicine/GetView6` | riêng | 5 | 0 | 0 | — | 2 | InfusionList (3), MediReactCreate (2) |
| `api/HisExpMestMedicine/GetViewAndIncludeChildrenByExpMestId` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExpMestMedicine/GetViewByAggrExpMestIdAndGroupByMedicine` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExpMestMedicine/Unused` | riêng | 1 | 0 | 0 | — | 1 | MedicineIsUsedPatient (1) |
| `api/HisExpMestMedicine/UpdateCommonInfo` | riêng | 1 | 0 | 0 | — | 1 | ServiceReqList (1) |
| `api/HisExpMestMedicine/Used` | riêng | 1 | 0 | 0 | — | 1 | MedicineIsUsedPatient (1) |
| `api/HisExpMestMety/GetView` | chung | 0 | 1 | 0 | — | 1 | ExpMestSaleEdit (1) |
| `api/HisExpMestMetyReq/GET` | riêng | 1 | 0 | 0 | — | 1 | ExpMestViewDetail (1) |
| `api/HisExpMestMetyReq/Get` | riêng | 33 | 0 | 0 | — | 23 | HisExportMestMedicine (3), BaseCompensationCreate (2), BrowseExportTicket (2), ExpMestChmsUpdate (2), ExpMestDepaCreate (2), ExpMestDepaUpdate (2), HisRadixChangeCabinetList (2), RadixChangeCabinet (2), TrackingCreate (2), AggrApprove (1), AggrExpMestPrintFilter (1), AntibioticRequestList (1), ApproveExpMestBCS (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), CompensationByBaseCreate (1), ConfirmPresBlood (1), ExpMestChmsCreate (1), ExpMestDetailBCS (1), ExpMestViewDetail (1), HisExportChmsList (1) |
| `api/HisExpMestMetyReq/get` | riêng | 4 | 0 | 0 | — | 3 | ExpMestBCSCreate (2), BaseCompensationCreate (1), CompensationByBaseCreate (1) |
| `api/HisExpMestMetyReq/GetView` | riêng | 2 | 0 | 0 | — | 2 | AggrApprove (1), BrowseExportTicket (1) |
| `api/HisExpMestOther/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisExpMestReason/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisExpMestReason (2) |
| `api/HisExpMestReason/Create` | riêng | 1 | 0 | 0 | — | 1 | HisExpMestReason (1) |
| `api/HisExpMestReason/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisExpMestReason (1) |
| `api/HisExpMestReason/Get` | chung | 4 | 1 | 27 | `HIS_EXP_MEST_REASON` | 22 | ExpMestOtherExport (5), ExpMestViewDetail (3), AssignPrescriptionPK (2), HisExpMestReason (2), HisExportMestMedicine (2), LocalCacheManager (2), AggrExpMestDetail (1), AssignPrescriptionCLS (1), AssignPrescriptionYHCT (1), BaseCompensationCreate (1), CompensationByBaseCreate (1), ContactDrugstore (1), ExpMestBCSCreate (1), ExpMestChmsCreate (1), ExpMestDepaCreate (1), ExpMestDepaUpdate (1), ExpMestDetailBCS (1), ExpMestReasonCfg (1), HIS.Desktop (1), HIS.UC.FormType (1), InterconnectionPrescription (1), ManuExpMestCreate (1) |
| `api/HisExpMestReason/Update` | riêng | 1 | 0 | 0 | — | 1 | HisExpMestReason (1) |
| `api/HisExpMestStt/Get` | chung | 0 | 1 | 87 | `HIS_EXP_MEST_STT` | 32 | HisExportMestMedicine (33), HisRadixChangeCabinetList (23), CallPatientExpMest (2), LocalCacheManager (2), AggrExpMestDetail (1), AntibioticRequestList (1), ApprovalPrescriptionPK (1), ApproveAggrExpMest (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), BaseCompensationCreate (1), ChmsExpMestList (1), CompensationByBaseCreate (1), DepaExpMestList (1), DispenseDetail (1), ExpMestBCSCreate (1), HIS.UC.FormType (1), HisAggrExpMestList (1), HisExpMestMediMate (1), HisExportChmsList (1), HisPrescriptionList (1), HisSaleExpMestList (1), HistoryMaterial (1), HistoryMedicine (1), ListPresBloodConfirm (1), MealRationDetail (1), PrepareAndExport (1), PrepareAndExportByArea (1), ReportAll (1), ServiceReqList (1) |
| `api/HisExpMestTemplate/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisExpMestTemplate (2) |
| `api/HisExpMestTemplate/Create` | chung | 0 | 5 | 0 | — | 5 | AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), HisExpMestTemplate (1) |
| `api/HisExpMestTemplate/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisExpMestTemplate (1) |
| `api/HisExpMestTemplate/Get` | chung | 5 | 5 | 27 | `HIS_EXP_MEST_TEMPLATE` | 14 | KidneyShiftSchedule (5), AssignPrescriptionCLS (4), AssignPrescriptionKidney (4), AssignPrescriptionPK (4), ExpMestSaleCreateV2 (4), ExpMestSaleEdit (3), HisExpMestTemplate (3), AssignPrescriptionYHCT (2), HemodialysisSchedule (2), LocalCacheManager (2), HIS.Desktop (1), HIS.UC.FormType (1), HisHoldReturn (1), ReportAll (1) |
| `api/HisExpMestTemplate/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisExpMestTemplate/Update` | riêng | 0 | 1 | 0 | — | 1 | HisExpMestTemplate (1) |
| `api/HisExpMestType/Get` | chung | 1 | 1 | 52 | `HIS_EXP_MEST_TYPE` | 35 | AnticipateCreateV2 (3), HisExpMestMediMate (3), MediStockSummary (3), MediStockSummaryWithImpExp (3), AggrExpMestDetail (2), AssignPrescriptionPK (2), HisExportChmsList (2), HisExportMestMedicine (2), HistoryMaterial (2), HistoryMedicine (2), LocalCacheManager (2), MaterialTypeCreate (2), MedicineTypeCreate (2), NotTakenApprove (2), ReportAll (2), AntibioticRequestList (1), ApproveAggrExpMest (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), CallPatientExpMest (1), ChmsExpMestList (1), DepaExpMestList (1), ExpMestDepaCreate (1), HIS.UC.FormType (1), HisAggrExpMestList (1), HisImportMediStock (1), HisMediStock (1), HisPrescriptionList (1), HisRadixChangeCabinetList (1), HisSaleExpMestList (1), MealRationDetail (1), ReportCreate (1), ReportTypeList (1), SAR.Desktop.Plugins.SarRetyFofi (1) |
| `api/HisExpMestUser/CreateOrReplace` | riêng | 1 | 0 | 0 | — | 1 | AllocateLostExpMestCreate (1) |
| `api/HisExpMestUser/Get` | riêng | 1 | 0 | 0 | — | 1 | AllocateLostExpMestCreate (1) |
| `api/HisExpMestUser/GetView` | riêng | 3 | 0 | 0 | — | 1 | AllocateLostExpMestCreate (3) |
| `api/HisExroRoom/CopyByExecuteRoom` | riêng | 2 | 0 | 0 | — | 2 | ExroRoom (1), LisBacAntibiotic (1) |
| `api/HisExroRoom/CopyByRoom` | riêng | 2 | 0 | 0 | — | 2 | ExroRoom (1), LisBacAntibiotic (1) |
| `api/HisExroRoom/CreateList` | riêng | 3 | 0 | 0 | — | 2 | ExroRoom (2), ExroRoomImport (1) |
| `api/HisExroRoom/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | ExroRoom (2) |
| `api/HisExroRoom/Get` | riêng | 8 | 0 | 0 | — | 4 | ExroRoomImport (3), AssignBed (2), AssignService (2), AssignNoneMediService (1) |
| `api/HisExroRoom/GetView` | riêng | 3 | 0 | 0 | — | 1 | ExroRoom (3) |
| `api/HisExroRoom/UpdateList` | riêng | 2 | 0 | 0 | — | 1 | ExroRoom (2) |
| `api/HisEyeSurgryDesc/Get` | riêng | 1 | 0 | 0 | — | 1 | SurgServiceReqExecute (1) |
| `api/HisFileType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisFileType (2) |
| `api/HisFileType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisFileType (1) |
| `api/HisFileType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisFileType (1) |
| `api/HisFileType/Get` | riêng | 1 | 3 | 0 | — | 2 | HisFileType (3), HisTreatmentFile (1) |
| `api/HisFileType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisFileType (1) |
| `api/HisFilmSize/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisFilmSize (2) |
| `api/HisFilmSize/Create` | riêng | 0 | 1 | 0 | — | 1 | HisFilmSize (1) |
| `api/HisFilmSize/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisFilmSize (1) |
| `api/HisFilmSize/Get` | riêng | 2 | 1 | 5 | `HIS_FILM_SIZE` | 7 | MaterialTypeCreate (2), ExecuteRoom (1), HisFilmSize (1), HisService (1), MPS.Processor.Mps000201 (1), ServiceExecute (1), ServiceReqResultView (1) |
| `api/HisFilmSize/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisFilmSize/Update` | riêng | 0 | 1 | 0 | — | 1 | HisFilmSize (1) |
| `api/HisFinancePeriod/Create` | riêng | 1 | 0 | 0 | — | 1 | FinancePeriod (1) |
| `api/HisFinancePeriod/Delete` | riêng | 1 | 0 | 0 | — | 1 | FinancePeriod (1) |
| `api/HisFinancePeriod/GetView` | riêng | 3 | 0 | 0 | — | 1 | FinancePeriod (3) |
| `api/HisFormTypeCfg/Get` | riêng | 1 | 0 | 0 | — | 1 | HisFormTypeCfgData (1) |
| `api/HisFormTypeCfgData/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisFormTypeCfgData (2) |
| `api/HisFormTypeCfgData/Create` | riêng | 0 | 1 | 0 | — | 1 | HisFormTypeCfgData (1) |
| `api/HisFormTypeCfgData/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisFormTypeCfgData (1) |
| `api/HisFormTypeCfgData/Get` | riêng | 0 | 2 | 0 | — | 1 | HisFormTypeCfgData (2) |
| `api/HisFormTypeCfgData/GetView` | riêng | 1 | 1 | 5 | `V_HIS_FORM_TYPE_CFG_DATA` | 5 | Library.FormOtherTreatment (3), HisFormTypeCfgData (1), Library.FormOtherSereServ (1), Library.FormOtherSereServPttt (1), Library.FormOtherServiceReq (1) |
| `api/HisFormTypeCfgData/Update` | riêng | 0 | 1 | 0 | — | 1 | HisFormTypeCfgData (1) |
