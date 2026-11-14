# Phụ lục ma trận tham chiếu API — phần 4/7

> Phạm vi: 624 URI, từ `api/HisMestInventory/Create` đến `api/HisSereServPttt/GetView1` · Nguồn: toàn bộ tệp mã nguồn trong repo · Mức xác minh: Sinh tự động từ nguồn ngày 29/10/2026; chỉ tính tệp được biên dịch

Đây là phụ lục dữ liệu của [15-api-call-matrix.md](15-api-call-matrix.md). Ý nghĩa các cột, cách tra và cách sinh lại xem ở file đó. Sắp theo URI, không phân biệt hoa thường.

## Danh sách

| URI | Danh mục | Chuỗi | Hằng | Cache | Kiểu cache | Số module | Module (số chỗ) |
|---|---|---|---|---|---|---|---|
| `api/HisMestInventory/Create` | riêng | 1 | 0 | 0 | — | 1 | HisMestInveUser (1) |
| `api/HisMestInventory/Get` | riêng | 4 | 0 | 0 | — | 2 | HisMestInveUser (2), MediStockPeriod (2) |
| `api/HisMestInveUser/Get` | riêng | 2 | 0 | 0 | — | 2 | HisMestInveUser (1), MediStockPeriod (1) |
| `api/HisMestInveUser/GetView` | riêng | 2 | 0 | 0 | — | 2 | HisMestInveUser (1), MediStockPeriod (1) |
| `api/HisMestMatyDepa/Create` | riêng | 1 | 1 | 0 | — | 2 | HisMestMatyDepaList (1), MaterialTypeCreate (1) |
| `api/HisMestMatyDepa/CreateByMaterial` | riêng | 1 | 0 | 0 | — | 1 | MaterialTypeCreate (1) |
| `api/HisMestMatyDepa/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMestMatyDepaList (1) |
| `api/HisMestMatyDepa/Get` | riêng | 5 | 1 | 10 | `HIS_MEST_MATY_DEPA` | 10 | MaterialTypeCreate (3), AssignPrescriptionCLS (2), AssignPrescriptionPK (2), ExpMestChmsCreate (2), RadixChangeCabinet (2), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), ExpMestDepaCreate (1), ExpMestDepaUpdate (1), HisMestMatyDepaList (1) |
| `api/HisMestMatyDepa/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisMestMatyDepaList (1) |
| `api/HisMestMatyDepa/Update` | riêng | 2 | 1 | 0 | — | 2 | MaterialTypeCreate (2), HisMestMatyDepaList (1) |
| `api/HisMestMetyDepa/Create` | riêng | 1 | 1 | 0 | — | 2 | HisMestMetyDepa (1), MedicineTypeCreate (1) |
| `api/HisMestMetyDepa/CreateByMedicine` | riêng | 1 | 0 | 0 | — | 1 | MedicineTypeCreate (1) |
| `api/HisMestMetyDepa/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMestMetyDepa (1) |
| `api/HisMestMetyDepa/Get` | chung | 6 | 1 | 12 | `HIS_MEST_METY_DEPA` | 12 | MedicineTypeCreate (3), AssignPrescriptionCLS (2), AssignPrescriptionPK (2), ExpMestChmsCreate (2), LocalCacheManager (2), RadixChangeCabinet (2), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), ExpMestDepaCreate (1), ExpMestDepaUpdate (1), HIS.Desktop (1), HisMestMetyDepa (1) |
| `api/HisMestMetyDepa/GetView` | chung | 0 | 1 | 0 | — | 1 | HisMestMetyDepa (1) |
| `api/HisMestMetyDepa/Update` | riêng | 1 | 1 | 0 | — | 2 | HisMestMetyDepa (1), MedicineTypeCreate (1) |
| `api/HisMestMetyUnit/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisMestMetyUnit (2) |
| `api/HisMestMetyUnit/Create` | riêng | 0 | 1 | 0 | — | 1 | HisMestMetyUnit (1) |
| `api/HisMestMetyUnit/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMestMetyUnit (1) |
| `api/HisMestMetyUnit/Get` | riêng | 1 | 0 | 3 | `HIS_MEST_METY_UNIT` | 3 | AssignPrescriptionCLS (2), AssignPrescriptionPK (1), HIS.Desktop (1) |
| `api/HisMestMetyUnit/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisMestMetyUnit (1) |
| `api/HisMestMetyUnit/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMestMetyUnit (1) |
| `api/HisMestPatientType/CopyByMediStock` | riêng | 1 | 0 | 0 | — | 1 | MestPatientType (1) |
| `api/HisMestPatientType/CopyByPatientType` | riêng | 1 | 0 | 0 | — | 1 | MestPatientType (1) |
| `api/HisMestPatientType/CreateList` | riêng | 2 | 0 | 0 | — | 1 | MestPatientType (2) |
| `api/HisMestPatientType/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | MestPatientType (2) |
| `api/HisMestPatientType/Get` | chung | 3 | 1 | 9 | `HIS_MEST_PATIENT_TYPE` | 9 | AssignPrescriptionKidney (2), AssignPrescriptionYHCT (2), LocalCacheManager (2), MestPatientType (2), AssignPrescriptionCLS (1), AssignPrescriptionPK (1), HIS.Desktop (1), HIS.UC.FormType (1), ReportAll (1) |
| `api/HisMestPatyTrty/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisMestPatyTrty (2) |
| `api/HisMestPatyTrty/Create` | riêng | 1 | 0 | 0 | — | 1 | HisMestPatyTrty (1) |
| `api/HisMestPatyTrty/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisMestPatyTrty (1) |
| `api/HisMestPatyTrty/Get` | riêng | 1 | 0 | 0 | — | 1 | AssignPrescriptionPK (1) |
| `api/HisMestPatyTrty/GetView` | riêng | 1 | 0 | 0 | — | 1 | HisMestPatyTrty (1) |
| `api/HisMestPatyTrty/Update` | riêng | 1 | 0 | 0 | — | 1 | HisMestPatyTrty (1) |
| `api/HisMestPeriodBlood/Get` | riêng | 0 | 1 | 0 | — | 1 | MediStockPeriod (1) |
| `api/HisMestPeriodBlood/GetView` | riêng | 6 | 0 | 0 | — | 3 | AnticipateCreateV2 (2), MediStockSummary (2), MediStockSummaryWithImpExp (2) |
| `api/HisMestPeriodMate/GetView` | riêng | 8 | 1 | 0 | — | 5 | AnticipateCreateV2 (2), MediStockPeriod (2), MediStockSummary (2), MediStockSummaryWithImpExp (2), HisMestInveUser (1) |
| `api/HisMestPeriodMaty/GetView` | chung | 0 | 1 | 0 | — | 1 | HisMestInveUser (1) |
| `api/HisMestPeriodMedi/GetView` | riêng | 8 | 1 | 0 | — | 5 | AnticipateCreateV2 (2), MediStockPeriod (2), MediStockSummary (2), MediStockSummaryWithImpExp (2), HisMestInveUser (1) |
| `api/HisMestPeriodMety/GetView` | chung | 0 | 1 | 0 | — | 1 | HisMestInveUser (1) |
| `api/HisMestRoom/CopyByMediStock` | riêng | 1 | 0 | 0 | — | 1 | MestExportRoom (1) |
| `api/HisMestRoom/CopyByRoom` | riêng | 1 | 0 | 0 | — | 1 | MestExportRoom (1) |
| `api/HisMestRoom/CreateList` | riêng | 4 | 0 | 0 | — | 2 | MestExportRoom (2), MestRoom (2) |
| `api/HisMestRoom/DeleteList` | riêng | 4 | 0 | 0 | — | 2 | MestExportRoom (2), MestRoom (2) |
| `api/HisMestRoom/GetView` | chung | 5 | 4 | 40 | `V_HIS_MEST_ROOM` | 33 | AssignPrescriptionYHCT (4), ExpMestChmsCreate (4), RadixChangeCabinet (4), AssignPrescriptionPK (2), ExpBloodChmsCreate (2), ExpMestAggregate (2), LocalCacheManager (2), MestExportRoom (2), MestRoom (2), VaccinationExam (2), AggrMobaImpMests (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), BaseCompensationBillCreate (1), BaseCompensationCreate (1), CompensationByBaseCreate (1), ExpMestBCSCreate (1), ExpMestDepaCreate (1), ExpMestVitaminA (1), HIS.Desktop (1), HIS.UC.FormType (1), HisAssignBlood (1), HisExpMestLaboratory (1), HisExportChmsList (1), HisExportMestMedicine (1), ImpMestAggregate (1), Library.MediStockExpend (1), MediStockMatyList (1), MediStockMetyList (1), MobaCabinetCreate (1), MobaPrescriptionCreate (1), RegisterVaccination (1), ReportAll (1) |
| `api/HisMetyMaty/CreateList` | riêng | 0 | 1 | 0 | — | 1 | MetyMaty (1) |
| `api/HisMetyMaty/DeleteList` | riêng | 1 | 1 | 0 | — | 1 | MetyMaty (2) |
| `api/HisMetyMaty/Get` | riêng | 1 | 3 | 0 | — | 1 | MetyMaty (4) |
| `api/HisMetyMaty/GetView` | riêng | 1 | 0 | 0 | — | 1 | DispenseMedicine (1) |
| `api/HisMetyMaty/UpdateList` | riêng | 1 | 1 | 0 | — | 1 | MetyMaty (2) |
| `api/HisMetyMety/CreateList` | riêng | 0 | 1 | 0 | — | 1 | MetyMaty (1) |
| `api/HisMetyMety/DeleteList` | riêng | 1 | 1 | 0 | — | 1 | MetyMaty (2) |
| `api/HisMetyMety/Get` | riêng | 1 | 3 | 0 | — | 1 | MetyMaty (4) |
| `api/HisMetyMety/GetView` | riêng | 1 | 0 | 0 | — | 1 | DispenseMedicine (1) |
| `api/HisMetyMety/UpdateList` | riêng | 1 | 1 | 0 | — | 1 | MetyMaty (2) |
| `api/HisMetyProduct/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | MetyMaty (2) |
| `api/HisMetyProduct/Create` | riêng | 0 | 1 | 0 | — | 1 | MetyMaty (1) |
| `api/HisMetyProduct/Delete` | riêng | 0 | 1 | 0 | — | 1 | MetyMaty (1) |
| `api/HisMetyProduct/GetView` | riêng | 1 | 3 | 0 | — | 2 | MetyMaty (3), DispenseMedicine (1) |
| `api/HisMetyProduct/Update` | riêng | 0 | 1 | 0 | — | 1 | MetyMaty (1) |
| `api/HisMilitaryRank/Get` | chung | 5 | 4 | 37 | `HIS_MILITARY_RANK` | 18 | CreatePatientList (9), Register (6), HIS.UC.PlusInfo (5), PatientInfo (5), LocalCacheManager (4), CallPatientTypeAlter (2), HIS.Desktop.Print (2), HIS.UC.UCPatientRaw (2), PatientUpdate (2), BedRoomPartial (1), HIS.Desktop (1), HIS.UC.FormType (1), HisImportKsk (1), HisPatientClassify (1), Library.FormMedicalRecord (1), Patient (1), ReportAll (1), SurgServiceReqExecute (1) |
| `api/HisMimsInteractionLog/Create` | riêng | 4 | 0 | 0 | — | 4 | AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1) |
| `api/HisMimsPatientProfile/Create` | riêng | 0 | 1 | 0 | — | 1 | HIS.Desktop.MIMS.Integration (1) |
| `api/HisMimsPatientProfile/Get` | riêng | 1 | 2 | 0 | — | 1 | HIS.Desktop.MIMS.Integration (2) |
| `api/HisMimsPatientProfile/Update` | riêng | 0 | 1 | 0 | — | 1 | HIS.Desktop.MIMS.Integration (1) |
| `api/HisMisuServiceType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisMisuServiceType (2) |
| `api/HisMisuServiceType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisMisuServiceType (1) |
| `api/HisMisuServiceType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMisuServiceType (1) |
| `api/HisMisuServiceType/Get` | chung | 0 | 4 | 0 | — | 1 | HisMisuServiceType (4) |
| `api/HisMisuServiceType/GetView` | chung | 0 | 1 | 0 | — | 1 | HisMisuServiceType (1) |
| `api/HisMisuServiceType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMisuServiceType (1) |
| `api/HisMixedMedicine/Get` | riêng | 3 | 0 | 0 | — | 2 | InfusionList (2), InfusionSumByTreatment (1) |
| `api/HisMobaImpMest/Create` | chung | 0 | 1 | 0 | — | 1 | MobaImpMestCreate (1) |
| `api/HisMoBaImpMest/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisMobaImpMest/GetView` | chung | 0 | 1 | 0 | — | 1 | HisMobaImpMestList (1) |
| `api/HisMrCheckItem/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisInventoryContent/HIS.Desktop.Plugins.HisRationGroup (2) |
| `api/HisMrCheckItem/Create` | riêng | 0 | 1 | 0 | — | 1 | HisInventoryContent/HIS.Desktop.Plugins.HisRationGroup (1) |
| `api/HisMrCheckItem/Delete` | riêng | 0 | 2 | 0 | — | 1 | HisInventoryContent/HIS.Desktop.Plugins.HisRationGroup (2) |
| `api/HisMrCheckItem/Get` | riêng | 4 | 3 | 0 | — | 3 | HisInventoryContent/HIS.Desktop.Plugins.HisRationGroup (4), MRSummaryDetail (2), MRSummaryList (1) |
| `api/HisMrCheckItem/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisMrCheckItem/Update` | riêng | 0 | 1 | 0 | — | 1 | HisInventoryContent/HIS.Desktop.Plugins.HisRationGroup (1) |
| `api/HisMrCheckItemType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisMrCheckItemType (2) |
| `api/HisMrCheckItemType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisMrCheckItemType (1) |
| `api/HisMrCheckItemType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisMrCheckItemType (1) |
| `api/HisMrCheckItemType/Get` | riêng | 1 | 3 | 2 | `HIS_MR_CHECK_ITEM_TYPE` | 4 | HisMrCheckItemType (3), HisInventoryContent/HIS.Desktop.Plugins.HisRationGroup (1), MRSummaryDetail (1), MRSummaryList (1) |
| `api/HisMrCheckItemType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisMrCheckItemType (1) |
| `api/HisMrCheckList/Get` | riêng | 3 | 0 | 0 | — | 1 | MRSummaryDetail (3) |
| `api/HisMrChecklist/Get` | riêng | 1 | 0 | 0 | — | 1 | MRSummaryList (1) |
| `api/HisMrCheckSummary/CreateOrUpdate` | riêng | 1 | 0 | 0 | — | 1 | MRSummaryDetail (1) |
| `api/HisMrCheckSummary/Delete` | riêng | 1 | 0 | 0 | — | 1 | MRSummaryList (1) |
| `api/HisMrCheckSummary/Get` | riêng | 4 | 0 | 0 | — | 3 | MRSummaryDetail (2), MRSummaryList (1), TreatmentLatchApproveStore (1) |
| `api/HisNextTreaIntr/Get` | riêng | 1 | 0 | 1 | `HIS_NEXT_TREA_INTR` | 1 | ExamServiceReqExecute (2) |
| `api/HisNoneMediService/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisNoneMediService (2) |
| `api/HisNoneMediService/Create` | riêng | 0 | 1 | 0 | — | 1 | HisNoneMediService (1) |
| `api/HisNoneMediService/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisNoneMediService (1) |
| `api/HisNoneMediService/Get` | riêng | 3 | 3 | 1 | `HIS_NONE_MEDI_SERVICE` | 5 | HisNoneMediService (3), AssignNoneMediService (1), HIS.UC.FormType (1), PatientPackageRegister (1), ReportAll (1) |
| `api/HisNoneMediService/GetView` | riêng | 1 | 0 | 1 | `V_HIS_NONE_MEDI_SERVICE` | 2 | Library.ElectronicBill (1), TransactionBillOther (1) |
| `api/HisNoneMediService/Update` | riêng | 0 | 1 | 0 | — | 1 | HisNoneMediService (1) |
| `api/HisNumOrderBlock/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisNumOrderBlock (2) |
| `api/HisNumOrderBlock/Create` | riêng | 0 | 1 | 0 | — | 1 | HisNumOrderBlock (1) |
| `api/HisNumOrderBlock/CreateList` | riêng | 0 | 1 | 0 | — | 1 | HisNumOrderBlock (1) |
| `api/HisNumOrderBlock/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisNumOrderBlock (1) |
| `api/HisNumOrderBlock/Get` | riêng | 0 | 1 | 0 | — | 1 | HisNumOrderBlock (1) |
| `api/HisNumOrderBlock/GetHoldSetting` | riêng | 0 | 1 | 0 | — | 1 | HisNumOrderBlockChooser (1) |
| `api/HisNumOrderBlock/GetOccupiedStatus` | riêng | 11 | 0 | 0 | — | 5 | HIS.UC.ExamTreatmentFinish (3), HIS.UC.TreatmentFinish (3), TreatmentFinish (3), HIS.UC.ExamServiceAdd (1), HisNumOrderBlockChooser (1) |
| `api/HisNumOrderBlock/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisNumOrderBlock/Hold` | riêng | 0 | 1 | 0 | — | 1 | HisNumOrderBlockChooser (1) |
| `api/HisNumOrderBlock/Release` | riêng | 1 | 1 | 0 | — | 2 | HIS.UC.ServiceRoom (1), HisNumOrderBlockChooser (1) |
| `api/HisNumOrderBlock/Update` | riêng | 0 | 2 | 0 | — | 1 | HisNumOrderBlock (2) |
| `api/HisObeyContraindi/Create` | riêng | 1 | 0 | 0 | — | 1 | AssignPrescriptionPK (1) |
| `api/HisObeyContraindi/Get` | riêng | 1 | 0 | 0 | — | 1 | AssignPrescriptionPK (1) |
| `api/HisObeyContraindi/UpdateList` | riêng | 1 | 0 | 0 | — | 1 | AssignPrescriptionPK (1) |
| `api/HisOtherExpMest/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisOtherImpMest/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisOtherImpMest/Get` | chung | 0 | 1 | 0 | — | 1 | OtherImpMestUpdate (1) |
| `api/HisOtherImpMest/GetView` | riêng | 0 | 1 | 0 | — | 1 | OtherImpMestUpdate (1) |
| `api/HisOtherImpMest/Update` | chung | 0 | 1 | 0 | — | 1 | OtherImpMestUpdate (1) |
| `api/HisOtherPaySource/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisOtherPaySource (2) |
| `api/HisOtherPaySource/Create` | riêng | 0 | 1 | 0 | — | 1 | HisOtherPaySource (1) |
| `api/HisOtherPaySource/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisOtherPaySource (1) |
| `api/HisOtherPaySource/Get` | riêng | 8 | 2 | 44 | `HIS_OTHER_PAY_SOURCE` | 20 | Library.PrintBordereau (11), AssignPrescriptionPK (6), AssignPrescriptionYHCT (5), Bordereau (5), AssignService (3), BedHistory (3), HIS.UC.UCOtherServiceReqInfo (3), AssignBed (2), AssignNoneMediService (2), AssignNutrition (2), HisOtherPaySource (2), MaterialTypeCreate (2), ExpMestReasonCfg (1), HIS.UC.FormType (1), HisPatientClassify (1), HisPatientType (1), HisService (1), MedicineTypeCreate (1), ReportAll (1), TreatmentIcdEdit (1) |
| `api/HisOtherPaySource/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisOtherPaySource/Update` | riêng | 0 | 1 | 0 | — | 1 | HisOtherPaySource (1) |
| `api/HisOtherServiceReq/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisOtherServiceType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisOtherServiceType (2) |
| `api/HisOtherServiceType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisOtherServiceType (1) |
| `api/HisOtherServiceType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisOtherServiceType (1) |
| `api/HisOtherServiceType/Get` | chung | 0 | 4 | 0 | — | 1 | HisOtherServiceType (4) |
| `api/HisOtherServiceType/GetView` | chung | 0 | 1 | 0 | — | 1 | HisOtherServiceType (1) |
| `api/HisOtherServiceType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisOtherServiceType (1) |
| `api/HisOverdoseReason/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | OverdoseReason (2) |
| `api/HisOverdoseReason/Create` | riêng | 0 | 1 | 0 | — | 1 | OverdoseReason (1) |
| `api/HisOverdoseReason/Delete` | riêng | 0 | 1 | 0 | — | 1 | OverdoseReason (1) |
| `api/HisOverdoseReason/Get` | riêng | 0 | 3 | 1 | `HIS_OVERDOSE_REASON` | 2 | OverdoseReason (3), AssignPrescriptionPK (1) |
| `api/HisOverdoseReason/Update` | riêng | 0 | 1 | 0 | — | 1 | OverdoseReason (1) |
| `api/HisOweType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisOweType (2) |
| `api/HisOweType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisOweType (1) |
| `api/HisOweType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisOweType (1) |
| `api/HisOweType/Get` | chung | 4 | 2 | 9 | `HIS_OWE_TYPE` | 6 | HIS.UC.UCOtherServiceReqInfo (6), Register (3), HisOweType (2), LocalCacheManager (2), HIS.Desktop (1), TreatmentIcdEdit (1) |
| `api/HisOweType/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisOweType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisOweType (1) |
| `api/HisPaanLiquid/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPaanLiquid (1) |
| `api/HisPaanLiquid/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPaanLiquid (1) |
| `api/HisPaanLiquid/Get` | riêng | 0 | 2 | 5 | `HIS_PAAN_LIQUID` | 4 | AssignPaan (3), HisPaanLiquid (2), Library.PrintServiceReq (1), LocalCacheManager (1) |
| `api/HisPaanLiquid/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPaanLiquid (1) |
| `api/HisPaanPosition/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPaanPosition (1) |
| `api/HisPaanPosition/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPaanPosition (1) |
| `api/HisPaanPosition/Get` | riêng | 0 | 2 | 6 | `HIS_PAAN_POSITION` | 5 | AssignPaan (3), HisPaanPosition (2), Library.PrintServiceReq (1), LocalCacheManager (1), ServiceExecute (1) |
| `api/HisPaanPosition/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPaanPosition (1) |
| `api/HisPaanServiceType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisSerPaanSerType (2) |
| `api/HisPaanServiceType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisSerPaanSerType (1) |
| `api/HisPaanServiceType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisSerPaanSerType (1) |
| `api/HisPaanServiceType/Get` | riêng | 0 | 4 | 0 | — | 1 | HisSerPaanSerType (4) |
| `api/HisPaanServiceType/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisSerPaanSerType (1) |
| `api/HisPaanServiceType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisSerPaanSerType (1) |
| `api/HisPackage/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisPricePolicy (2) |
| `api/HisPackage/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPricePolicy (1) |
| `api/HisPackage/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPricePolicy (1) |
| `api/HisPackage/Get` | chung | 4 | 2 | 23 | `HIS_PACKAGE` | 14 | Bordereau (4), HisService (4), AssignService (3), SurgServiceReqExecute (3), AssignServiceEdit (2), HisImportService (2), HisPricePolicy (2), HisServicePatyList (2), Import (2), HisImportServicePaty (1), HisServiceConsult (1), Library.PrintBordereau (1), MPS.Processor.Mps000102 (1), PatientPackageRegister (1) |
| `api/HisPackage/GetCounter` | riêng | 2 | 0 | 0 | — | 1 | AssignService (2) |
| `api/HisPackage/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPricePolicy (1) |
| `api/HisPackage/UpdateDetail` | riêng | 1 | 0 | 0 | — | 1 | HisPricePolicy (1) |
| `api/HisPackageDetail/Get` | riêng | 1 | 0 | 0 | — | 1 | HisPricePolicy (1) |
| `api/HisPackageDetail/GetView` | riêng | 1 | 0 | 1 | `V_HIS_PACKAGE_DETAIL` | 1 | AssignService (2) |
| `api/HisPackingType/ChangeLock` | riêng | 0 | 1 | 0 | — | 1 | HisPackingType/HIS.Desktop.Plugins.HisPackingType (1) |
| `api/HisPackingType/Create` | chung | 0 | 1 | 0 | — | 1 | HisPackingType/HIS.Desktop.Plugins.HisPackingType (1) |
| `api/HisPackingType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPackingType/HIS.Desktop.Plugins.HisPackingType (1) |
| `api/HisPackingType/Get` | chung | 0 | 2 | 12 | `HIS_PACKING_TYPE` | 11 | HisPackingType/HIS.Desktop.Plugins.HisPackingType (2), Import (2), LocalCacheManager (2), AnticipateCreate (1), AnticipateUpdate (1), BidCreate (1), BidUpdate (1), HisBloodType (1), HisImportBid (1), HisImportBloodType (1), HisServicePatyList (1) |
| `api/HisPackingType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPackingType/HIS.Desktop.Plugins.HisPackingType (1) |
| `api/HisPatient/Create` | riêng | 1 | 1 | 0 | — | 2 | CreatePatientList (1), PatientInfo (1) |
| `api/HisPatient/CreateList` | riêng | 1 | 0 | 0 | — | 1 | Patient (1) |
| `api/HisPatient/Follow` | riêng | 1 | 0 | 0 | — | 1 | Patient (1) |
| `api/HisPatient/Get` | chung | 96 | 19 | 0 | — | 69 | TreatmentList (6), EnterKskInfomantionVer2 (5), CallPatientTypeAlter (4), TransactionList (4), UpdatePatientExt (4), ConnectionTest (3), EnterKskInfomantionQD831 (3), ExamServiceReqExecute (3), ExpMestSaleCreate (3), ExpMestSaleTransactionList (3), InfantInformation (3), PregnancyRest (3), AssignBed (2), AssignService (2), DebtManager (2), HisPatientPackage (2), LIS.Desktop.Plugins.LisSampleList (2), MedicineSaleBill (2), NcdInformationList (2), Register (2), SereServTein (2), SereServTeinBacterium (2), ServiceReqResultView (2), SurgServiceReqExecute (2), TransactionDeposit (2), TreatmentFinish (2),  AccidentHurt (1), AggrImpMestPrintFilter (1), AssignPrescriptionPK (1), BedRoomWithIn (1), BrowseExportTicket (1), CheckInfoBHYT (1), DeathInformationList (1), DebateDiagnostic (1), ExecuteRoom (1), HID.Desktop.Plugins.FamilyInformation (1), HIS.Desktop.Print (1), HIS.UC.Death (1), HIS.UC.Sick (1), HIS.UC.SurgeryAppointment (1), HIS.UC.UCPatientRaw (1), InformationAllowGoHome (1), KskContractTestResultPrint (1), KskSyncList (1), Library.OtherTreatmentHistory (1), Library.PrintServiceReq (1), Library.PrintTreatmentEndTypeExt (1), Library.TreatmentEndTypeExt (1), LIS.Desktop.Plugins.TestHistory (1), MchTreatmentExamService (1), PatientInfo (1), PatientPackageRegister (1), PatientUpdate (1), PharmacyCashier (1), RegisterV2 (1), ReportAll (1), ReturnMicrobiologicalResults (1), SampleCollectionRoom (1), ServiceExecute (1), SwapService (1), TestServiceExecute (1), TestServiceReqExcute (1), TransactionBill (1), TransactionBillKiosk (1), TransactionBillTwoInOne (1), TransactionDebt (1), TransactionDebtCollect (1), TreatmentPatientUpdate (1), VaccinationExam (1) |
| `api/HisPatient/GetCardBalance` | riêng | 3 | 2 | 0 | — | 5 | AssignBed (1), AssignPrescriptionPK (1), AssignService (1), ExamServiceReqExecute (1), SurgServiceReqExecute2 (1) |
| `api/HisPatient/GetCardBalanceBySpecified` | riêng | 1 | 0 | 0 | — | 1 | DepositService (1) |
| `api/HisPatient/GetInformationForKiosk` | riêng | 2 | 0 | 0 | — | 1 | RegisterExamKiosk (2) |
| `api/HisPatient/GetPreviousPrescription` | riêng | 1 | 0 | 0 | — | 1 | ExamServiceReqExecute (1) |
| `api/HisPatient/GetPreviousPrescriptionDetail` | riêng | 1 | 0 | 0 | — | 1 | ExamServiceReqExecute (1) |
| `api/HisPatient/GetPreviousWarning` | riêng | 1 | 3 | 0 | — | 4 | HIS.UC.UCPatientRaw (1), HisHoldReturn (1), PatientInfo (1), Register (1) |
| `api/HisPatient/GetSdoAdvance` | riêng | 11 | 31 | 0 | — | 15 | HIS.UC.UCPatientRaw (10), Register (6), PatientUpdateCard (5), RegisterV2 (5), RegisterV3 (3), His.UC.UCHein (2), HIS.UC.UCHeniInfo (2), PatientInfo (2), CallPatientTypeAlter (1), EMR.Desktop.Plugins.EmrPatientCertificateRegister (1), HisHoldReturn (1), ImportRegisterByXml (1), Patient (1), RegisterVaccination (1), TreatmentPatientUpdate (1) |
| `api/HisPatient/GetView` | chung | 102 | 53 | 3 | `V_HIS_PATIENT` | 74 | TransactionList (11), TransactionBill (9), ExpMestSaleTransactionList (8), Library.PrintOtherForm (8), TreatmentList (8), AdjustmentTransaction (7), RegisterV2 (6), Library.PrintPrescription (5), SurgServiceReqExecute (4), AggrExpMestPrintFilter (3), AssignPrescriptionPK (3), CreateTransReqQR (3), ExamServiceReqExecute (3), PatientUpdate (3), TransactionBillTwoInOne (3), BedRoomPartial (2), BrowseExportTicket (2), CallPatientTypeAlter (2), CreatePatientList (2), DepositService (2), ExecuteRoom (2), ExpMestViewDetail (2), HisServiceChangeReqList (2), InfectiousDiseaseReport (2), Register (2), RegisterV3 (2), ServiceExecute (2), ServiceReqList (2), TrackImmunizationHistoryInfor (2), Transaction (2),  AccidentHurt (1), AggrImpMestPrintFilter (1), AllergyCard (1), AllergyCardCreate (1), AssignBed (1), AssignService (1), ChangeExamRoomProcess (1), Debate (1), DepositServiceKiosk (1), EnterKskInfomantionVer2 (1), ExpMestAggregate (1), HIS.Desktop.Print (1), HisAssignBlood (1), HisCheckBeforeTransfusionBlood (1), HisDhst (1), HisImportMestMedicine (1), HisKskDriverCreate (1), HisPatientBankAccount (1), Library.ElectronicBill (1), Library.PrintBordereau (1), Library.PrintPatientUpdate (1), Library.PrintTestTotal (1), Library.PrintTreatmentFinish (1), MedicineVaccinBill (1), OtherFormAssService (1), OtherFormAssTreatment (1), Patient (1), PayClinicalResult (1), PublicMedicineGeneral (1), RegisterVaccination (1), RehaServiceReqExecute (1), RepayService (1), RequestDeposit (1), SereservInTreatment (1), ServiceReqResultView (1), SurgServiceReqExecute2 (1), TrackingInMediRecord (1), TransactionCancel (1), TYT.Desktop.Plugins.TYTFetusBorn (1), TYT.Desktop.Plugins.TYTFetusExam (1), TYT.Desktop.Plugins.TYTKhh (1), TYTFetusAbortion (1), TYTNerves (1), UpdatePatientExt (1) |
| `api/HisPatient/getView` | riêng | 2 | 0 | 0 | — | 2 | BedRoomPartial (1), SurgServiceReqExecute (1) |
| `api/HisPatient/GetView1` | riêng | 3 | 0 | 0 | — | 1 | ContactDeclaration (3) |
| `api/HisPatient/Recognition` | riêng | 4 | 0 | 0 | — | 1 | RegisterV2 (4) |
| `api/HisPatient/RegisterProfile` | chung | 0 | 4 | 0 | — | 4 | HisImportPatient (1), Register (1), RegisterV2 (1), RegisterV3 (1) |
| `api/HisPatient/RegisterVitaminA` | riêng | 1 | 0 | 0 | — | 1 | RegisterV3 (1) |
| `api/HisPatient/TakePersonCode` | riêng | 1 | 0 | 0 | — | 1 | Patient (1) |
| `api/HisPatient/Unfollow` | riêng | 1 | 0 | 0 | — | 1 | Patient (1) |
| `api/HisPatient/Update` | chung | 3 | 1 | 0 | — | 4 | ExamServiceReqExecute (1), HID.Desktop.Plugins.FamilyInformation (1), PregnancyRest (1), UpdatePatientExt (1) |
| `api/HisPatient/UpdateCard` | riêng | 6 | 0 | 0 | — | 1 | PatientUpdate (6) |
| `api/HisPatient/UpdateClassify` | riêng | 1 | 0 | 0 | — | 1 | UpdatePatientClassify (1) |
| `api/HisPatient/UpdateSdo` | riêng | 12 | 0 | 0 | — | 9 | CallPatientTypeAlter (2), EnterKskInfomantionVer2 (2), RegisterExamKiosk (2), EnterKskInfomantionQD831 (1), HIS.UC.Sick (1), Library.TreatmentEndTypeExt (1), PatientInfo (1), PatientUpdate (1), PregnancyRest (1) |
| `api/HisPatientBankAccount/ChangeLock` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisPatientBankAccount/CheckBankAccount` | riêng | 1 | 1 | 0 | — | 2 | HisPatientBankAccount (1), RefundByTransfer (1) |
| `api/HisPatientBankAccount/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPatientBankAccount (1) |
| `api/HisPatientBankAccount/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPatientBankAccount (1) |
| `api/HisPatientBankAccount/Get` | riêng | 4 | 1 | 0 | — | 5 | HisPatientBankAccount (1), RefundByTransfer (1), RepayService (1), TransactionBill (1), TransactionBillTwoInOne (1) |
| `api/HisPatientBankAccount/GetView` | riêng | 0 | 2 | 0 | — | 1 | HisPatientBankAccount (2) |
| `api/HisPatientBankAccount/Update` | riêng | 0 | 2 | 0 | — | 1 | HisPatientBankAccount (2) |
| `api/HisPatientCase/ChangeLock` | riêng | 1 | 0 | 0 | — | 1 | HisPatientCase (1) |
| `api/HisPatientCase/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPatientCase (1) |
| `api/HisPatientCase/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPatientCase (1) |
| `api/HisPatientCase/Get` | riêng | 1 | 2 | 1 | `HIS_PATIENT_CASE` | 2 | ExamServiceReqExecute (2), HisPatientCase (2) |
| `api/HisPatientCase/Update` | riêng | 0 | 2 | 0 | — | 1 | HisPatientCase (2) |
| `api/HisPatientClassify/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisPatientClassify (2) |
| `api/HisPatientClassify/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPatientClassify (1) |
| `api/HisPatientClassify/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPatientClassify (1) |
| `api/HisPatientClassify/Get` | riêng | 9 | 2 | 34 | `HIS_PATIENT_CLASSIFY` | 27 | HIS.UC.UCPatientRaw (4), BedRoomPartial (3), BedRoomWithIn (3), CallPatientTypeAlter (3), ExecuteRoom (3), ExamServiceReqExecute (2), HIS.UC.ExamTreatmentFinish (2), HIS.UC.Hospitalize (2), HIS.UC.UCOtherServiceReqInfo (2), HisMediStock (2), HisPatientClassify (2), Transaction (2), ExpMestReasonCfg (1), HIS.Desktop (1), HIS.UC.FormType (1), HisImportKsk (1), HisService (1), HisServicePatyList (1), Hospitalize (1), MealRationDetail (1), MPS.Processor.Mps000007 (1), PatientUpdate (1), Register (1), ReportAll (1), ServiceReqList (1), TreatmentFinish (1), UpdatePatientClassify (1) |
| `api/HisPatientClassify/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPatientClassify (1) |
| `api/HisPatientHouseHold/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisPatientPackage/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisPatientPackage (2) |
| `api/HisPatientPackage/CreateSdo` | riêng | 1 | 0 | 0 | — | 1 | PatientPackageRegister (1) |
| `api/HisPatientPackage/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPatientPackage (1) |
| `api/HisPatientPackage/Get` | riêng | 3 | 4 | 0 | — | 5 | AssignPrescriptionPK (2), PatientPackageRegister (2), AssignService (1), Bordereau (1), HisPatientPackage (1) |
| `api/HisPatientPackage/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisPatientPackage (1) |
| `api/HisPatientPackage/UpdateSdo` | riêng | 1 | 0 | 0 | — | 1 | PatientPackageRegister (1) |
| `api/HisPatientPackageDt/Get` | riêng | 1 | 2 | 0 | — | 3 | AssignPrescriptionPK (1), HisPatientPackage (1), PatientPackageRegister (1) |
| `api/HisPatientPackageDT/GetView` | riêng | 1 | 0 | 0 | — | 1 | TransactionBillOther (1) |
| `api/HisPatientPackageDt/GetView` | riêng | 2 | 1 | 0 | — | 3 | AssignService (1), Bordereau (1), PatientPackageRegister (1) |
| `api/HisPatientProgram/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisPatientProgram (2) |
| `api/HisPatientProgram/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPatientProgram (1) |
| `api/HisPatientProgram/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPatientProgram (1) |
| `api/HisPatientProgram/Get` | riêng | 6 | 2 | 0 | — | 7 | HisPatientProgram (2), ExamServiceReqExecute (1), HIS.UC.PlusInfo (1), HIS.UC.TreatmentFinish (1), HIS.UC.UCPatientRaw (1), TreatmentFinish (1), TreatmentIcdEdit (1) |
| `api/HisPatientProgram/GetView` | riêng | 0 | 2 | 1 | `V_HIS_PATIENT_PROGRAM` | 3 | HIS.UC.FormType (1), HIS.UC.PlusInfo (1), HisPatientProgram (1) |
| `api/HisPatientProgram/GetViewByCode` | riêng | 0 | 2 | 0 | — | 2 | HIS.UC.UCPatientRaw (1), Register (1) |
| `api/HisPatientProgram/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPatientProgram (1) |
| `api/HisPatientType/ChangeLock` | riêng | 1 | 0 | 0 | — | 1 | HisPatientType (1) |
| `api/HisPatientType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPatientType (1) |
| `api/HisPatientType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPatientType (1) |
| `api/HisPatientType/Get` | chung | 20 | 5 | 591 | `HIS_PATIENT_TYPE` | 208 | CallPatientTypeAlter (40), BedHistory (21), AssignService (20), ImpMestCreate (18), HIS.UC.UCServiceRoomInfo (14), AssignPrescriptionPK (12), Register (12), Bordereau (11), AssignBed (10), ExportXmlQD130 (10), BedRoomWithIn (9), HisService (9), OtherFormAssTreatment (9), RegisterV2 (9), ServiceReqList (9), AssignPrescriptionCLS (8), HisServicePatyList (8), RegisterExamKiosk (8), AssignNutrition (7), AssignPrescriptionYHCT (7), AssignServiceEdit (7), Library.PrintBordereau (7), HIS.UC.UCPatientRaw (6), HisBedRoomIn (6), RegisterV3 (6), RegisterVaccination (6), Transaction (6), TreatmentFinish (6), AssignNutritionEdit (5), AssignPaan (5), AssignPrescriptionKidney (5), ExpMestSaleEdit (5), Import (5), KidneyShiftSchedule (5), Library.ElectronicBill (5), MedicineTypeCreate (5), UpdateExamServiceReq (5), DepositService (4), ExamServiceReqExecute (4), HIS.UC.ExamServiceAdd (4), HIS.UC.ExamTreatmentFinish (4), HIS.UC.UCHeniInfo (4), Library.RegisterConfig (4), MaterialTypeCreate (4), PharmacyCashier (4), ServiceExecute (4), SurgServiceReqExecute (4), AssignNoneMediService (3), AssignServiceTest (3), AssignServiceTestMulti (3), ExecuteRoom (3), ExpMestSaleCreate (3), ExpMestSaleCreateV2 (3), ExportXml3220 (3), HisAssignBlood (3), HisHolidayPolicies (3), HisReceptionRoom (3), HisServiceChangeReqList (3), InitImpMestEdit (3), InsuranceExpertise (3), InveImpMestEdit (3), Library.PrintPrescription (3), Library.PrintServiceReq (3), ManuImpMestUpdate (3), MediStockSummary (3), OtherImpMestUpdate (3), TransactionBillTwoInOne (3), TreatmentLog (3), AppointmentService (2), BedRoomPartial (2), CreateTransReqQR (2), DepositServiceKiosk (2), DispenseMedicine (2), Exemptions (2), ExpXml4210ObOtherBHYT (2), HIS.UC.ServiceRoom (2), HisDepartment (2), HisImportService (2), HisImportServicePaty (2), HisPatientClassify (2), HisPatientType (2), LocalCacheManager (2), MediStockSummaryWithImpExp (2), MPS.Processor.Mps000111 (2), PackingMaterial (2), PatientTypeAllow (2), PublicMedicineByPhased (2), PublicServices_NT (2), RepayService (2), ReportAll (2), ServicePatyListImport (2), SurgServiceReqExecute2 (2), TestServiceExecute (2), TransactionList (2), TreatmentList (2), AccountBook (1), AdjustmentTransaction (1), AggrExpMestPrintFilter (1), AggrImpMestPrintFilter (1), AllocateExecuteRoom (1), AncillaryServicePaty (1), AnticipateCreateV2 (1), ApprovaleDebate (1), ApprovalExamAnesthesia (1), ApprovalExamSpecialist (1), ApprovalSurgery (1), ApproveServiceReqCLS (1), CallPatientCashierV3 (1), CallPatientSample (1), CheckInfoBHYT (1), ClsIsExecutedPatient (1), ContentSubclinical (1), DrugUsageAnalysis (1), ElectronicBillTotal (1), ExaminationReqEdit (1), ExamServiceAdd (1), ExpMestAggregate (1), ExpMestReasonCfg (1), ExpMestSaleTransactionList (1), ExportXml2076 (1), ExportXmlQD4210 (1), FeeHospitalWarning (1), HIS.Desktop (1), HIS.Desktop.LocalStorage.BackendData (1), HIS.Desktop.Print (1), HIS.UC.FormType (1), HIS.UC.Hospitalize (1), HIS.UC.SereServTree (1), HIS.UC.Sick (1), HIS.UC.TreatmentFinish (1), His.UC.UCHein (1), HIS.UC.UCOtherServiceReqInfo (1), HisBedRoomList (1), HisBedServiceType (1), HisBloodPaty (1), HisCarerCardBorrow (1), HisDepaPatientTypeList (1), HisDiimServiceType (1), HisEndoServiceType (1), HisExamServiceTypeList (1), HisExecuteRoom (1), HisExpMestMediMate (1), HisExportMestMedicine (1), HisFuexServiceType (1), HisHoldReturn (1), HisImportPatient (1), HisMaterialPaty (1), HisMedicinePaty (1), HisMestPatyTrty (1), HisMisuServiceType (1), HisOtherServiceType (1), HisPatientTypeSub (1), HisRehaServiceTypeList (1), HisSerPaanSerType (1), HisSuimServiceType (1), HisSurgServiceType (1), HisTestServiceType (1), HisTreatmentRecordChecking (1), ImpMestLookup (1), ImpMestViewDetail (1), ImportHisMedicinePaty (1), ImportRegisterByXml (1), InfantInformation (1), Inventec.UC.TreeSereServHein (1), Library.AlertHospitalFeeNotBHYT (1), Library.DrugInterventionInfo (1), Library.FormMedicalRecord (1), Library.PrintOtherForm (1), Library.PrintPublicMedicines (1), Library.PrintServiceReqTreatment (1), Library.XmlPrecheck (1), ListPresBloodConfirm (1), MchTreatmentExamService (1), MedicalStore (1), MedicalStoreV2 (1), MedicineIsUsedPatient (1), MestPatientType (1), MobaExamPresCreate (1), MPS.Processor.Mps000421 (1), PaanExecuteList (1), PatientPackageRegister (1), PatientTypeRoom (1), PublicMedicineMultiPatient (1), RationSchedule (1), RationSumPrint (1), Repay (1), ReportCreate (1), ReportTypeList (1), SAR.Desktop.Plugins.SarRetyFofi (1), SereservInTreatment (1), ServiceDefaultPaty (1), ServiceHeinBHYT (1), ServiceReqResultView (1), ServiceReqUpdateInstruction (1), SurgTreatmentList (1), SwapService (1), TestServiceReqExcute (1), TransactionBill (1), TransactionBillDetail (1), TransactionBillKiosk (1), TransactionBillListPrint (1), TransactionDebt (1), TransactionDebtCollect (1), TreatmentHistory (1), TreatmentIcdEdit (1), TreatmentLatchApproveStore (1), UpdatePatientClassify (1), VaccinationExam (1) |
| `api/HisPatientType/Update` | riêng | 0 | 2 | 0 | — | 1 | HisPatientType (2) |
| `api/HisPatientTypeAllow/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | PatientTypeAllow (2) |
| `api/HisPatientTypeAllow/Create` | riêng | 0 | 1 | 0 | — | 1 | PatientTypeAllow (1) |
| `api/HisPatientTypeAllow/Delete` | riêng | 0 | 1 | 0 | — | 1 | PatientTypeAllow (1) |
| `api/HisPatientTypeAllow/Get` | chung | 1 | 3 | 7 | `HIS_PATIENT_TYPE_ALLOW` | 7 | Bordereau (4), LocalCacheManager (2), HIS.UC.FormType (1), PatientTypeAllow (1), Register (1), RegisterV2 (1), UpdateExamServiceReq (1) |
| `api/HisPatientTypeAllow/GetView` | chung | 1 | 2 | 40 | `V_HIS_PATIENT_TYPE_ALLOW` | 31 | AssignNutrition (4), AssignBed (2), AssignNutritionEdit (2), AssignService (2), HIS.UC.ExamServiceAdd (2), HisAssignBlood (2), LocalCacheManager (2), PatientTypeAllow (2), RegisterExamKiosk (2), RegisterV2 (2), AssignPaan (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignPrescriptionYHCT (1), AssignServiceEdit (1), AssignServiceTest (1), AssignServiceTestMulti (1), BedHistory (1), BedRoomWithIn (1), CallPatientTypeAlter (1), ExecuteRoom (1), HIS.Desktop (1), HIS.Desktop.LocalStorage.BackendData (1), HIS.UC.UCPatientRaw (1), HisBedRoomIn (1), KidneyShiftSchedule (1), Register (1), ReportAll (1), SwapService (1), UpdateExamServiceReq (1) |
| `api/HisPatientTypeAllow/Update` | riêng | 0 | 1 | 0 | — | 1 | PatientTypeAllow (1) |
| `api/HisPatientTypeAlter/Create` | chung | 0 | 1 | 0 | — | 1 | CallPatientTypeAlter (1) |
| `api/HisPatientTypeAlter/Delete` | chung | 0 | 1 | 0 | — | 1 | TreatmentLog (1) |
| `api/HisPatientTypeAlter/Get` | chung | 36 | 6 | 0 | — | 18 | Library.PrintBordereau (20), TreatmentList (3), CallPatientTypeAlter (2), His.UC.UCHein (2), InfantInformation (2), AggrExpMestDetail (1), AggrExpMestPrintFilter (1), AggrImpMestPrintFilter (1), ExamServiceReqExecute (1), HIS.UC.PlusInfo (1), HIS.UC.UCHeniInfo (1), InformationAllowGoHome (1), Library.FormMedicalRecord (1), MchTreatmentExamService (1), MedicineSaleBill (1), ServiceReqPatient (1), TransDepartment (1), TreatmentFinish (1) |
| `api/HisPatientTypeAlter/GetApplied` | chung | 7 | 98 | 0 | — | 57 | TransactionList (11), ExpMestSaleTransactionList (8), AdjustmentTransaction (7), TransactionBill (7), Library.PrintPrescription (6), BedRoomPartial (3), ExamServiceReqExecute (3), Transaction (3), TransactionBillTwoInOne (3), AssignPrescriptionYHCT (2), DebtManager (2), Library.OtherForm (2), Library.PrintTestTotal (2), OtherForms (2), TransactionDeposit (2), AllocateExecuteRoom (1), AppointmentService (1), AssignPaan (1), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), AssignServiceEdit (1), AssignServiceTest (1), AssignServiceTestMulti (1), BedHistory (1), BedRoomWithIn (1), ChangeExamRoomProcess (1), CreateTransReqQR (1), ExaminationReqEdit (1), ExamServiceAdd (1), Exemptions (1), HIS.UC.ExamServiceAdd (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.TreatmentFinish (1), HisAssignBlood (1), HisBedRoomIn (1), InvoiceCreateForTreatment (1), Library.PrintBordereau (1), Library.PrintPatientUpdate (1), Library.PrintServiceReqTreatment (1), Library.PrintTreatmentEndTypeExt (1), Library.PrintTreatmentFinish (1), PharmacyCashier (1), RehaServiceReqExecute (1), SereservInTreatment (1), SereServTein (1), SereServTeinBacterium (1), ServiceReqList (1), ServiceReqResultView (1), SummaryInforTreatmentRecords (1), SurgServiceReqExecute (1), SwapService (1), TestServiceReqExcute (1), TransactionBillKiosk (1), TransactionDebt (1), TransactionDebtCollect (1), TreatmentFinish (1), UpdateExamServiceReq (1) |
| `api/HisPatientTypeAlter/GetDistinct` | riêng | 1 | 0 | 0 | — | 1 | InsuranceExpertise (1) |
| `api/HisPatientTypeAlter/GetLastByTreatmentId` | chung | 24 | 2 | 0 | — | 20 | TreatmentFinish (3), ConnectionTest (2), ExamServiceReqExecute (2), HisTrackingList (2), TransactionList (2), AdjustmentTransaction (1), ApprovalExamSpecialist (1), CallPatientTypeAlter (1), ExpMestSaleTransactionList (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.Hospitalize (1), KskContractTestResultPrint (1), LIS.Desktop.Plugins.LisSampleList (1), LIS.Desktop.Plugins.TestHistory (1), SampleCollectionRoom (1), SereServTein (1), ServiceReqList (1), TrackingCreate (1), TransactionBill (1), TransactionRepay (1) |
| `api/HisPatientTypeALter/GetView` | riêng | 8 | 0 | 0 | — | 6 | DepositService (3), DepositServiceKiosk (1), ExpMestSaleTransactionList (1), HisServiceChangeReqList (1), RegisterV2 (1), TransactionList (1) |
| `api/HisPatientTypeAlter/GetView` | chung | 56 | 12 | 0 | — | 43 | AssignPrescriptionPK (4), ExamServiceReqExecute (4), ExecuteRoom (4), OtherFormAssTreatment (4), RegisterExamKiosk (3), AssignPrescriptionYHCT (2), BedRoomPartial (2), Bordereau (2), ExportXml3220 (2), HIS.Desktop.Print (2), His.UC.UCHein (2), PayClinicalResult (2), RepayService (2), SurgServiceReqExecute2 (2), TransactionList (2), TreatmentList (2), AggrImpMestPrintFilter (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), CheckInfoBHYT (1), ContentSubclinical (1), CreateTransReqQR (1), ExecuteRoomPartialKXN (1), ExportXmlQD130 (1), ExpXml4210ObOtherBHYT (1), HIS.UC.PlusInfo (1), HisDhst (1), HisServiceChangeReqList (1), KskSyncList (1), Library.PrintPrescription (1), Library.PrintServiceReqTreatment (1), Library.XmlPrecheck (1), Patient (1), RequestDeposit (1), SereServTein (1), ServiceExecute (1), ServiceReqList (1), SurgServiceReqExecute (1), Transaction (1), TransactionCancel (1), TreatmentFinish (1), TreatmentIcdEdit (1), TreatmentLog (1) |
| `api/HisPatientTypeAlter/GetViewLastByTreatmentId` | riêng | 24 | 0 | 0 | — | 21 | Library.ElectronicBill (2), ServiceReqList (2), TreatmentList (2), AdjustmentTransaction (1), AllocateExecuteRoom (1), ApproveServiceReqCLS (1), ClsIsExecutedPatient (1), DepositServiceKiosk (1), ElectronicBillTotal (1), ExecuteRoom (1), ExportXmlQD4210 (1), HisServiceChangeReqList (1), LIS.Desktop.Plugins.SampleInfo (1), MedicineIsUsedPatient (1), SampleCollectionRoom (1), SurgServiceReqExecute (1), Transaction (1), TransactionBill (1), TransactionBillKiosk (1), TransactionBillOther (1), TransactionDebt (1) |
| `api/HisPatientTypeAlter/Update` | chung | 2 | 0 | 0 | — | 2 | CallPatientTypeAlter (1), CheckInfoBHYT (1) |
| `api/HisPatientTypeRoom/CopyByRoom` | riêng | 1 | 0 | 0 | — | 1 | PatientTypeRoom (1) |
| `api/HisPatientTypeRoom/CreateList` | riêng | 2 | 0 | 0 | — | 1 | PatientTypeRoom (2) |
| `api/HisPatientTypeRoom/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | PatientTypeRoom (2) |
| `api/HisPatientTypeRoom/Get` | riêng | 9 | 0 | 1 | `HIS_PATIENT_TYPE_ROOM` | 8 | HIS.UC.UCServiceRoomInfo (2), PatientTypeRoom (2), AssignBed (1), AssignPaan (1), AssignService (1), HIS.UC.ServiceRoom Edit (1), HisImportPatient (1), Register (1) |
| `api/HisPatientTypeSub/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisPatientTypeSub (2) |
| `api/HisPatientTypeSub/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPatientTypeSub (1) |
| `api/HisPatientTypeSub/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPatientTypeSub (1) |
| `api/HisPatientTypeSub/GetView` | riêng | 0 | 2 | 0 | — | 1 | HisPatientTypeSub (2) |
| `api/HisPatientTypeSub/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPatientTypeSub (1) |
| `api/HisPatyAlterBhyt/GetView` | riêng | 1 | 0 | 0 | — | 1 | ExecuteRoomPartialKXN (1) |
| `api/HisPatyAlterBhyt/GetViewByHeinCardNumber` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisPatyAlterBhyt/GetViewDistinct` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisPayForm/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisPayForm (2) |
| `api/HisPayForm/Get` | chung | 12 | 7 | 121 | `HIS_PAY_FORM` | 38 | Library.ElectronicBill (12), DepositService (9), MedicineSaleBill (9), ExpMestSaleCreate (8), ImpMestPay (8), TransactionBillTwoInOne (8), InvoiceCreate (6), InvoiceCreateForTreatment (6), MedicineVaccinBill (6), BillTransferAccounting (5), TransactionDebtCollect (5), HisServiceChangeReqList (4), InvoiceBook (4), PharmacyCashier (4), RepayService (4), TransactionDeposit (4), TransactionRepay (4), DepositRequest (3), AdjustmentTransaction (2), CreateTransReqQR (2), HisExportMestMedicine (2), HisPayFormBankFee (2), LocalCacheManager (2), MPS.Processor.Mps000111 (2), SessionInfo (2), TransactionBill (2), TransactionBillOther (2), TransactionInfoEdit (2), TransactionList (2), EInvoiceCreate (1), ExpMestSaleCreateV2 (1), ExpMestSaleTransactionList (1), HIS.UC.FormType (1), HIS.UC.TransactionPayformGrid (1), HisPayForm (1), Repay (1), ReportAll (1), RequestForUsingAccountBook (1) |
| `api/HisPayForm/Update` | riêng | 1 | 0 | 0 | — | 1 | HisPayForm (1) |
| `api/HisPayFormBankFee/ChangeLock` | riêng | 0 | 1 | 0 | — | 1 | HisPayFormBankFee (1) |
| `api/HisPayFormBankFee/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPayFormBankFee (1) |
| `api/HisPayFormBankFee/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPayFormBankFee (1) |
| `api/HisPayFormBankFee/Get` | riêng | 1 | 3 | 0 | — | 2 | HisPayFormBankFee (3), HIS.UC.TransactionPayformGrid (1) |
| `api/HisPayFormBankFee/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPayFormBankFee (1) |
| `api/HisPeriodDriverDity/Get` | riêng | 1 | 0 | 0 | — | 1 | EnterKskInfomantionVer2 (1) |
| `api/HisPermission/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisPermissionCancelTrans (2) |
| `api/HisPermission/Create` | riêng | 1 | 0 | 0 | — | 1 | HisPermissionCancelTrans (1) |
| `api/HisPermission/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisPermissionCancelTrans (1) |
| `api/HisPermission/Get` | riêng | 4 | 0 | 4 | `HIS_PERMISSION` | 2 | TransactionList (6), HisPermissionCancelTrans (2) |
| `api/HisPermission/Update` | riêng | 1 | 0 | 0 | — | 1 | HisPermissionCancelTrans (1) |
| `api/HisPetroleum/Changelock` | riêng | 2 | 0 | 0 | — | 1 | HisPetroleum (2) |
| `api/HisPetroleum/Create` | riêng | 1 | 0 | 0 | — | 1 | HisPetroleum (1) |
| `api/HisPetroleum/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisPetroleum (1) |
| `api/HisPetroleum/Get` | riêng | 3 | 0 | 0 | — | 2 | HisPetroleum (2), HisService (1) |
| `api/HisPetroleum/Update` | riêng | 1 | 0 | 0 | — | 1 | HisPetroleum (1) |
| `api/HisPharmacology/ChangeLock` | riêng | 0 | 1 | 0 | — | 1 | Pharmacology (1) |
| `api/HisPharmacology/Create` | riêng | 0 | 1 | 0 | — | 1 | Pharmacology (1) |
| `api/HisPharmacology/Delete` | riêng | 0 | 1 | 0 | — | 1 | Pharmacology (1) |
| `api/HisPharmacology/Get` | riêng | 0 | 1 | 0 | — | 1 | Pharmacology (1) |
| `api/HisPharmacology/Update` | riêng | 0 | 1 | 0 | — | 1 | Pharmacology (1) |
| `api/HisPosition/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisPosition (2) |
| `api/HisPosition/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPosition (1) |
| `api/HisPosition/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPosition (1) |
| `api/HisPosition/Get` | riêng | 3 | 3 | 6 | `HIS_POSITION` | 7 | HisPosition (3), CallPatientTypeAlter (2), HIS.UC.UCPatientRaw (2), TreatmentList (2), HIS.Desktop (1), HisImportKsk (1), PatientUpdate (1) |
| `api/HisPosition/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisPosition/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPosition (1) |
| `api/HisPreparationsBlood/Changelock` | riêng | 2 | 0 | 0 | — | 1 | HisPreparationsBlood (2) |
| `api/HisPreparationsBlood/Create` | riêng | 1 | 0 | 0 | — | 1 | HisPreparationsBlood (1) |
| `api/HisPreparationsBlood/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisPreparationsBlood (1) |
| `api/HisPreparationsBlood/Get` | riêng | 2 | 0 | 2 | `HIS_PREPARATIONS_BLOOD` | 3 | HisPreparationsBlood (2), HisBloodType (1), HisBloodTypePreparations (1) |
| `api/HisPreparationsBlood/Update` | riêng | 1 | 0 | 0 | — | 1 | HisPreparationsBlood (1) |
| `api/HisPrepare/Approve` | riêng | 1 | 0 | 0 | — | 1 | HisPrepareApprove (1) |
| `api/HisPrepare/ApproveList` | riêng | 1 | 0 | 0 | — | 1 | PrepareList (1) |
| `api/HisPrepare/Create` | riêng | 1 | 0 | 0 | — | 1 | Prepare (1) |
| `api/HisPrepare/Delete` | riêng | 1 | 0 | 0 | — | 1 | PrepareList (1) |
| `api/HisPrepare/Get` | riêng | 1 | 0 | 0 | — | 1 | Prepare (1) |
| `api/HisPrepare/GetView` | riêng | 3 | 0 | 0 | — | 3 | HisPrepareApprove (1), HisPrepareDetail (1), PrepareList (1) |
| `api/HisPrepare/Unapprove` | riêng | 1 | 0 | 0 | — | 1 | PrepareList (1) |
| `api/HisPrepare/Update` | riêng | 1 | 0 | 0 | — | 1 | Prepare (1) |
| `api/HisPrepareMaty/GetView` | riêng | 4 | 0 | 0 | — | 3 | HisPrepareApprove (2), HisPrepareDetail (1), Prepare (1) |
| `api/HisPrepareMety/GetView` | riêng | 4 | 0 | 0 | — | 3 | HisPrepareApprove (2), HisPrepareDetail (1), Prepare (1) |
| `api/HisPrescription/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisPrescription/CreateList` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisPrescription/Get` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisPrescription/GetView` | chung | 0 | 2 | 0 | — | 2 | ApproveAggrExpMest (1), ExpMestSaleEdit (1) |
| `api/HisPrescription/GetView1` | chung | 0 | 1 | 0 | — | 1 | HisPrescriptionList (1) |
| `api/HisPrescription/GetView2` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisPrescription/GetView5` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisPrescription/GetWithDetail` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisPrescription/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisPricePolicy/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisPriorityType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisPriorityType (2) |
| `api/HisPriorityType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPriorityType (1) |
| `api/HisPriorityType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPriorityType (1) |
| `api/HisPriorityType/Get` | riêng | 1 | 3 | 11 | `HIS_PRIORITY_TYPE` | 7 | CallPatientVer5 (4), HIS.UC.UCOtherServiceReqInfo (4), HisPriorityType (3), ExecuteRoom (1), HisImportPatient (1), Register (1), RegisterV2 (1) |
| `api/HisPriorityType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPriorityType (1) |
| `api/HisProcessingMethod/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisProcessing (2) |
| `api/HisProcessingMethod/Create` | riêng | 0 | 1 | 0 | — | 1 | HisProcessing (1) |
| `api/HisProcessingMethod/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisProcessing (1) |
| `api/HisProcessingMethod/Get` | riêng | 0 | 2 | 7 | `HIS_PROCESSING_METHOD` | 3 | HisImportMedicineType (4), MedicineTypeCreate (3), HisProcessing (2) |
| `api/HisProcessingMethod/Update` | riêng | 0 | 1 | 0 | — | 1 | HisProcessing (1) |
| `api/HisProductInfo/Create` | riêng | 2 | 0 | 0 | — | 1 | HisProductInfo (2) |
| `api/HisProductInfo/Delete` | riêng | 2 | 0 | 0 | — | 1 | HisProductInfo (2) |
| `api/HisProductInfo/Get` | riêng | 2 | 0 | 0 | — | 1 | HisProductInfo (2) |
| `api/HisProductInfo/Update` | riêng | 2 | 0 | 0 | — | 1 | HisProductInfo (2) |
| `api/HisProgram/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisProgram (2) |
| `api/HisProgram/Create` | riêng | 0 | 1 | 0 | — | 1 | HisProgram (1) |
| `api/HisProgram/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisProgram (1) |
| `api/HisProgram/Get` | riêng | 1 | 4 | 15 | `HIS_PROGRAM` | 11 | HIS.UC.PlusInfo (3), HisProgram (3), ExamServiceReqExecute (2), HIS.UC.ExamTreatmentFinish (2), MedicalStoreV2 (2), PatientInfo (2), TreatmentFinish (2), AssignPrescriptionPK (1), HIS.UC.FormType (1), HIS.UC.TreatmentFinish (1), HisPatientProgram (1) |
| `api/HisProgram/Update` | riêng | 0 | 1 | 0 | — | 1 | HisProgram (1) |
| `api/HisPtttCalendar/Approve` | riêng | 1 | 0 | 0 | — | 1 | ApprovalSurgery (1) |
| `api/HisPtttCalendar/Create` | riêng | 1 | 0 | 0 | — | 1 | ApprovalSurgery (1) |
| `api/HisPtttCalendar/Delete` | riêng | 1 | 0 | 0 | — | 1 | ApprovalSurgery (1) |
| `api/HisPtttCalendar/GetView` | riêng | 1 | 0 | 0 | — | 1 | ApprovalSurgery (1) |
| `api/HisPtttCalendar/Unapprove` | riêng | 1 | 0 | 0 | — | 1 | ApprovalSurgery (1) |
| `api/HisPtttCalendar/UpdateInfo` | riêng | 1 | 0 | 0 | — | 1 | ApprovalSurgery (1) |
| `api/HisPtttCatastrophe/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisPtttCatastrophe (2) |
| `api/HisPtttCatastrophe/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPtttCatastrophe (1) |
| `api/HisPtttCatastrophe/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPtttCatastrophe (1) |
| `api/HisPtttCatastrophe/Get` | chung | 3 | 4 | 10 | `HIS_PTTT_CATASTROPHE` | 7 | SurgServiceReqExecute (5), ServiceExecute (4), HisPtttCatastrophe (3), LocalCacheManager (2), HIS.UC.FormType (1), HisSereServPtttTemp (1), ReportAll (1) |
| `api/HisPtttCatastrophe/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPtttCatastrophe (1) |
| `api/HisPtttCondition/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisPtttCondition (2) |
| `api/HisPtttCondition/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPtttCondition (1) |
| `api/HisPtttCondition/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPtttCondition (1) |
| `api/HisPtttCondition/Get` | chung | 3 | 4 | 10 | `HIS_PTTT_CONDITION` | 7 | SurgServiceReqExecute (5), ServiceExecute (4), HisPtttCondition (3), LocalCacheManager (2), HIS.UC.FormType (1), HisSereServPtttTemp (1), ReportAll (1) |
| `api/HisPtttCondition/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPtttCondition (1) |
| `api/HisPtttGroup/ChangeLock` | riêng | 0 | 1 | 0 | — | 1 | HisPtttGroup (1) |
| `api/HisPtttGroup/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPtttGroup (1) |
| `api/HisPtttGroup/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPtttGroup (1) |
| `api/HisPtttGroup/Get` | chung | 4 | 7 | 40 | `HIS_PTTT_GROUP` | 21 | SurgServiceReqExecute (13), ServiceExecute (7), HisService (4), AssignServiceTest (2), AssignServiceTestMulti (2), HIS.UC.FormType (2), HisImportService (2), HisPtttGroup (2), HisPtttMethod (2), Import (2), LocalCacheManager (2), SurgServiceReqExecute2 (2), BedAssign (1), BedHistory (1), BedLog (1), HisImportPtttMethod (1), HisSereServPtttTemp (1), HisSurgQuota (1), HisSurgRemuneration (1), HisSurgServiceType (1), ReportAll (1) |
| `api/HisPtttGroup/GetView` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisPtttGroup/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPtttGroup (1) |
| `api/HisPtttGroupBest/Get` | riêng | 2 | 0 | 0 | — | 2 | BedHistory (1), HisPtttGroup (1) |
| `api/HisPtttHighTech/Get` | riêng | 3 | 0 | 9 | `HIS_PTTT_HIGH_TECH` | 3 | SurgServiceReqExecute (6), ServiceExecute (5), HisSereServPtttTemp (1) |
| `api/HisPtttMethod/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisPtttMethod (2) |
| `api/HisPtttMethod/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPtttMethod (1) |
| `api/HisPtttMethod/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportPtttMethod (1) |
| `api/HisPtttMethod/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPtttMethod (1) |
| `api/HisPtttMethod/Get` | chung | 9 | 3 | 47 | `HIS_PTTT_METHOD` | 17 | SurgServiceReqExecute (16), ServiceExecute (11), SurgServiceReqExecute2 (5), ApprovalSurgery (4), EnterInforBeforeSurgery (4), HisService (4), HisImportService (2), HisPtttMethod (2), Import (2), LocalCacheManager (2), DebateDiagnostic (1), HIS.UC.FormType (1), HisImportPtttMethod (1), HisMisuServiceType (1), HisSereServPtttTemp (1), HisSurgServiceType (1), ReportAll (1) |
| `api/HisPtttMethod/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPtttMethod (1) |
| `api/HisPtttPriority/Get` | riêng | 2 | 0 | 10 | `HIS_PTTT_PRIORITY` | 4 | SurgServiceReqExecute (6), ServiceExecute (4), HisSereServPtttTemp (1), SurgTreatmentList (1) |
| `api/HisPtttTable/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisPtttTable (2) |
| `api/HisPtttTable/Create` | riêng | 0 | 1 | 0 | — | 1 | HisPtttTable (1) |
| `api/HisPtttTable/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisImportPtttTable (1) |
| `api/HisPtttTable/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisPtttTable (1) |
| `api/HisPtttTable/Get` | riêng | 4 | 0 | 9 | `HIS_PTTT_TABLE` | 4 | SurgServiceReqExecute (6), ServiceExecute (5), HisImportPtttTable (1), HisSereServPtttTemp (1) |
| `api/HisPtttTable/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisPtttTable (1) |
| `api/HisPtttTable/Update` | riêng | 0 | 1 | 0 | — | 1 | HisPtttTable (1) |
| `api/HisQcNormation/CreateSdo` | riêng | 0 | 1 | 0 | — | 1 | HisQcNormation (1) |
| `api/HisQcNormation/Get` | riêng | 1 | 1 | 0 | — | 2 | HisExpMestLaboratory (1), HisQcNormation (1) |
| `api/HisQcNormation/GetView` | suy từ cache | 0 | 0 | 1 | `V_HIS_QC_NORMATION` | 1 | HisExpMestLaboratory (1) |
| `api/HisQcType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisQcType (2) |
| `api/HisQcType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisQcType (1) |
| `api/HisQcType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisQcType (1) |
| `api/HisQcType/Get` | riêng | 0 | 3 | 2 | `HIS_QC_TYPE` | 3 | HisExpMestLaboratory (2), HisQcType (2), HisQcNormation (1) |
| `api/HisQcType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisQcType (1) |
| `api/HisRationGroup/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisRationGroup/HIS.Desktop.Plugins.HisRationGroup (2) |
| `api/HisRationGroup/Create` | riêng | 0 | 1 | 0 | — | 1 | HisRationGroup/HIS.Desktop.Plugins.HisRationGroup (1) |
| `api/HisRationGroup/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisRationGroup/HIS.Desktop.Plugins.HisRationGroup (1) |
| `api/HisRationGroup/Get` | riêng | 2 | 2 | 2 | `HIS_RATION_GROUP` | 5 | HisRationGroup/HIS.Desktop.Plugins.HisRationGroup (2), HisRationSum (1), HisService (1), MealRationDetail (1), RationSumPrint (1) |
| `api/HisRationGroup/Update` | riêng | 0 | 1 | 0 | — | 1 | HisRationGroup/HIS.Desktop.Plugins.HisRationGroup (1) |
| `api/HisRationSchedule/Create` | riêng | 1 | 0 | 0 | — | 1 | RationSchedule (1) |
| `api/HisRationSchedule/Delete` | riêng | 1 | 0 | 0 | — | 1 | RationSchedule (1) |
| `api/HisRationSchedule/Execute` | riêng | 1 | 0 | 0 | — | 1 | HisRationSum (1) |
| `api/HisRationSchedule/GetView` | riêng | 1 | 0 | 0 | — | 1 | RationSchedule (1) |
| `api/HisRationSchedule/Update` | riêng | 1 | 0 | 0 | — | 1 | RationSchedule (1) |
| `api/HisRationSum/Approve` | riêng | 0 | 3 | 0 | — | 2 | HisRationSumList (2), MealRationDetail (1) |
| `api/HisRationSum/Create` | riêng | 1 | 0 | 0 | — | 1 | HisRationSum (1) |
| `api/HisRationSum/Delete` | riêng | 1 | 2 | 0 | — | 2 | HisRationSumList (2), HisRationSum (1) |
| `api/HisRationSum/Get` | riêng | 0 | 1 | 0 | — | 1 | ServiceReqList (1) |
| `api/HisRationSum/GetView` | riêng | 5 | 1 | 0 | — | 3 | RationSumPrint (3), HisRationSum (2), HisRationSumList (1) |
| `api/HisRationSum/Reject` | riêng | 0 | 2 | 0 | — | 1 | HisRationSumList (2) |
| `api/HisRationSum/Remove` | riêng | 1 | 1 | 0 | — | 2 | HisRationSum (1), MealRationDetail (1) |
| `api/HisRationSum/Unapprove` | riêng | 0 | 3 | 0 | — | 2 | HisRationSumList (2), MealRationDetail (1) |
| `api/HisRationSum/Unreject` | riêng | 0 | 2 | 0 | — | 1 | HisRationSumList (2) |
| `api/HisRationTime/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisRationTime (2) |
| `api/HisRationTime/Create` | riêng | 0 | 1 | 0 | — | 1 | HisRationTime (1) |
| `api/HisRationTime/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisRationTime (1) |
| `api/HisRationTime/Get` | riêng | 9 | 2 | 14 | `HIS_RATION_TIME` | 15 | HisServicePatyList (5), MealRationDetail (4), CareCreate (2), HisRationSum (2), HisRationTime (2), AssignNutrition (1), AssignNutritionRefectory (1), HisRationSumList (1), HisService (1), MPS.Processor.Mps000273 (1), MPS.Processor.Mps000329 (1), RationSchedule (1), RationSumPrint (1), ServiceReqList (1), TreatmentFinish (1) |
| `api/HisRationTime/Update` | riêng | 0 | 1 | 0 | — | 1 | HisRationTime (1) |
| `api/HisReceivingDetail/Get` | riêng | 1 | 0 | 0 | — | 1 | HisReceivingReportList (1) |
| `api/HisReceivingReport/Get` | riêng | 1 | 0 | 0 | — | 1 | HisReceivingReportList (1) |
| `api/HisReceptionRoom/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisReceptionRoom (2) |
| `api/HisReceptionRoom/Create` | riêng | 0 | 1 | 0 | — | 1 | HisReceptionRoom (1) |
| `api/HisReceptionRoom/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisReceptionRoom (1) |
| `api/HisReceptionRoom/Get` | riêng | 1 | 2 | 2 | `HIS_RECEPTION_ROOM` | 3 | HIS.UC.UCPatientRaw (2), HisReceptionRoom (2), HIS.Desktop (1) |
| `api/HisReceptionRoom/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisReceptionRoom (1) |
| `api/HisReceptionRoom/Update` | riêng | 0 | 1 | 0 | — | 1 | HisReceptionRoom (1) |
| `api/HisRecordInspectionImp/CreateList` | riêng | 0 | 1 | 0 | — | 1 | TreatmentInspectionV2 (1) |
| `api/HisRecordInspectionImp/Get` | riêng | 0 | 2 | 0 | — | 1 | TreatmentInspectionV2 (2) |
| `api/HisRefectory/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisRefectory (2) |
| `api/HisRefectory/Create` | riêng | 0 | 1 | 0 | — | 1 | HisRefectory (1) |
| `api/HisRefectory/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisRefectory (1) |
| `api/HisRefectory/Get` | riêng | 1 | 1 | 1 | `HIS_REFECTORY` | 3 | HisRationSum (1), HisRefectory (1), RationSchedule (1) |
| `api/HisRefectory/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisRefectory (1) |
| `api/HisRefectory/Update` | riêng | 0 | 1 | 0 | — | 1 | HisRefectory (1) |
| `api/HisRegimenHiv/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisRegimenHiv (2) |
| `api/HisRegimenHiv/Create` | riêng | 1 | 0 | 0 | — | 1 | HisRegimenHiv (1) |
| `api/HisRegimenHiv/Delete` | riêng | 2 | 0 | 0 | — | 1 | HisRegimenHiv (2) |
| `api/HisRegimenHiv/Get` | riêng | 1 | 0 | 2 | `HIS_REGIMEN_HIV` | 2 | HisHivTreatment (2), HisRegimenHiv (1) |
| `api/HisRegimenHiv/Update` | riêng | 1 | 0 | 0 | — | 1 | HisRegimenHiv (1) |
| `api/HisRegimenTemp/Create` | riêng | 0 | 1 | 0 | — | 1 | HisRegimenTemp (1) |
| `api/HisRegimenTemp/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisRegimenTemp (1) |
| `api/HisRegimenTemp/Get` | riêng | 1 | 2 | 0 | — | 2 | HisRegimenTemp (2), TrackingCreate (1) |
| `api/HisRegimenTemp/Update` | riêng | 0 | 1 | 0 | — | 1 | HisRegimenTemp (1) |
| `api/HisRegimenTuberculosis/Changelock` | riêng | 2 | 0 | 0 | — | 1 | HisRegimenTuberclusis (2) |
| `api/HisRegimenTuberculosis/Create` | riêng | 1 | 0 | 0 | — | 1 | HisRegimenTuberclusis (1) |
| `api/HisRegimenTuberculosis/Delete` | riêng | 1 | 0 | 0 | — | 1 | HisRegimenTuberclusis (1) |
| `api/HisRegimenTuberculosis/Get` | riêng | 2 | 0 | 1 | `HIS_REGIMEN_TUBERCULOSIS` | 2 | HisRegimenTuberclusis (2), HisTuberclusisTreatment (1) |
| `api/HisRegimenTuberculosis/Update` | riêng | 1 | 0 | 0 | — | 1 | HisRegimenTuberclusis (1) |
| `api/HisRegisterGate/Call` | riêng | 2 | 0 | 0 | — | 2 | RegisterV2 (1), Transaction (1) |
| `api/HisRegisterGate/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | RegisterGate (2) |
| `api/HisRegisterGate/Create` | riêng | 0 | 1 | 0 | — | 1 | RegisterGate (1) |
| `api/HisRegisterGate/Delete` | riêng | 0 | 1 | 0 | — | 1 | RegisterGate (1) |
| `api/HisRegisterGate/Get` | chung | 4 | 3 | 0 | — | 6 | RegisterGate (2), GenerateRegisterOrder (1), RegisterNumber (1), RegisterReqNumOrder (1), RegisterV2 (1), Transaction (1) |
| `api/HisRegisterGate/GetCurrentNumOrder` | riêng | 1 | 0 | 0 | — | 1 | GenerateRegisterOrder (1) |
| `api/HisRegisterGate/ReCall` | riêng | 2 | 0 | 0 | — | 2 | RegisterV2 (1), Transaction (1) |
| `api/HisRegisterGate/Update` | riêng | 0 | 1 | 0 | — | 1 | RegisterGate (1) |
| `api/HisRegisterGate/UpdateNumOrder` | riêng | 1 | 0 | 0 | — | 1 | GenerateRegisterOrder (1) |
| `api/HisRegisterReq/CallPatient` | riêng | 1 | 0 | 0 | — | 1 | RegisterV2 (1) |
| `api/HisRegisterReq/Create` | chung | 0 | 1 | 0 | — | 1 | RegisterNumber (1) |
| `api/HisRegisterReq/CreateSdo` | riêng | 2 | 0 | 0 | — | 1 | GenerateRegisterOrder (2) |
| `api/HisRegisterReq/CreateWithIdentity` | riêng | 1 | 0 | 0 | — | 1 | GenerateRegisterOrder (1) |
| `api/HisRegisterReq/Get` | riêng | 2 | 0 | 0 | — | 2 | RegisterV2 (1), Transaction (1) |
| `api/HisRegisterReq/GetView` | riêng | 2 | 0 | 0 | — | 2 | GenerateRegisterOrder (1), RegisterReqNumOrder (1) |
| `api/HisRehaServiceReq/Get` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisRehaServiceReq/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisRehaServiceReq/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisRehaServiceType/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisRehaServiceTypeList (2) |
| `api/HisRehaServiceType/Create` | riêng | 0 | 1 | 0 | — | 1 | HisRehaServiceTypeList (1) |
| `api/HisRehaServiceType/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisRehaServiceTypeList (1) |
| `api/HisRehaServiceType/Get` | chung | 0 | 4 | 0 | — | 1 | HisRehaServiceTypeList (4) |
| `api/HisRehaServiceType/GetView` | chung | 0 | 1 | 0 | — | 1 | HisRehaServiceTypeList (1) |
| `api/HisRehaServiceType/Update` | riêng | 0 | 1 | 0 | — | 1 | HisRehaServiceTypeList (1) |
| `api/HisRehaSum/Create` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisRehaSum/Delete` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisRehaSum/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisRehaSum/Update` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisRehaTrain/CreateList` | chung | 0 | 1 | 0 | — | 1 | RehaServiceReqExecute (1) |
| `api/HisRehaTrain/Delete` | chung | 0 | 1 | 0 | — | 1 | RehaServiceReqExecute (1) |
| `api/HisRehaTrain/GetView` | chung | 1 | 4 | 0 | — | 2 | RehaServiceReqExecute (4), ServiceReqList (1) |
| `api/HisRehaTrain/GetViewByRehaSumId` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisRehaTrain/GetViewByServiceReqId` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisRehaTrain/Update` | riêng | 1 | 0 | 0 | — | 1 | RehaServiceReqExecute (1) |
| `api/HisRehaTrainType/Get` | chung | 0 | 0 | 2 | `HIS_REHA_TRAIN_TYPE` | 1 | LocalCacheManager (2) |
| `api/HisRehaTrainType/GetView` | chung | 1 | 3 | 0 | — | 2 | RehaServiceReqExecute (3), RestRetrType (1) |
| `api/HisRehaTrainUnit/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisRehaTrainUnit (2) |
| `api/HisRehaTrainUnit/Create` | riêng | 0 | 1 | 0 | — | 1 | HisRehaTrainUnit (1) |
| `api/HisRehaTrainUnit/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisRehaTrainUnit (1) |
| `api/HisRehaTrainUnit/Get` | riêng | 0 | 3 | 0 | — | 1 | HisRehaTrainUnit (3) |
| `api/HisRehaTrainUnit/Update` | riêng | 0 | 1 | 0 | — | 1 | HisRehaTrainUnit (1) |
| `api/HisRemuneration/CreateList` | riêng | 2 | 0 | 0 | — | 1 | Remuneration (2) |
| `api/HisRemuneration/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | Remuneration (2) |
| `api/HisRemuneration/Get` | riêng | 4 | 0 | 0 | — | 1 | Remuneration (4) |
| `api/HisRemuneration/UpdateList` | riêng | 2 | 0 | 0 | — | 1 | Remuneration (2) |
| `api/HisRepayReason/Get` | riêng | 2 | 0 | 13 | `HIS_REPAY_REASON` | 4 | TransactionRepay (9), RepayService (4), HisServiceChangeReqList (1), TransactionInfoEdit (1) |
| `api/HisReportTypeCat/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | HisReportTypeCat (2) |
| `api/HisReportTypeCat/Create` | riêng | 0 | 1 | 0 | — | 1 | HisReportTypeCat (1) |
| `api/HisReportTypeCat/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisReportTypeCat (1) |
| `api/HisReportTypeCat/Get` | riêng | 2 | 3 | 0 | — | 4 | HisReportTypeCat (2), HIS.UC.FormType (1), HisImportServiceRetyCat (1), HisServiceRetyCat (1) |
| `api/HisReportTypeCat/Update` | riêng | 0 | 1 | 0 | — | 1 | HisReportTypeCat (1) |
| `api/HisRestRetrType/CreateList` | riêng | 2 | 0 | 0 | — | 1 | RestRetrType (2) |
| `api/HisRestRetrType/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | RestRetrType (2) |
| `api/HisRestRetrType/GetView` | chung | 2 | 2 | 0 | — | 2 | RehaServiceReqExecute (2), RestRetrType (2) |
| `api/HisRestRetrType/UpdateList` | riêng | 2 | 0 | 0 | — | 1 | RestRetrType (2) |
| `api/HisRoom/Get` | riêng | 10 | 0 | 37 | `HIS_ROOM` | 30 | HIS.UC.UCServiceRoomInfo (6), BedRoomPartial (5), TreatmentHistory (3), ApprovaleDebate (2), ExamServiceReqExecute (2), HisBedRoomList (2), HisReceptionRoom (2), PrepareAndExportByArea (2), TrackingCreate (2), AggrApprove (1), AntibioticRequest (1), ApprovalExamAnesthesia (1), ApprovalExamSpecialist (1), AssignNutrition (1), BrowseExportTicket (1), HIS.UC.ExamServiceAdd (1), HIS.UC.ExamTreatmentFinish (1), HIS.UC.TreatmentFinish (1), HisCashierRoom (1), HisExamServiceTemp (1), HisExecuteRoom (1), HisImpKskService (1), HisMediStock (1), HisTrackingTemp (1), InviteConsultation (1), InviteSpecialistExam (1), Library.PrintBordereau (1), ServiceReqList (1), TreatmentFinish (1), TreatmentIcdEdit (1) |
| `api/HisRoom/GetCounter1View` | riêng | 1 | 0 | 0 | — | 1 | RegisterExamKiosk (1) |
| `api/HisRoom/GetCounterLView` | riêng | 9 | 0 | 0 | — | 6 | AllocateExecuteRoom (2), HIS.UC.ServiceRoom Edit (2), HIS.UC.UCServiceRoomInfo (2), ExecuteBedRoomSummary (1), HIS.UC.ExamServiceAdd (1), HisImportPatient (1) |
| `api/HisRoom/GetCounterLView1` | riêng | 4 | 0 | 0 | — | 2 | AssignBed (2), AssignService (2) |
| `api/HisRoom/GetCounterLView2` | riêng | 2 | 0 | 0 | — | 1 | HIS.UC.UCServiceRoomInfo (2) |
| `api/HisRoom/GetCounterLView3` | riêng | 1 | 0 | 0 | — | 1 | CallPatientDepartmentV1 (1) |
| `api/HisRoom/GetCounterView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisRoom/GetView` | chung | 14 | 13 | 715 | `V_HIS_ROOM` | 259 | AssignService (20), Library.PrintTreatmentFinish (20), Library.PrintPrescription (17), HisMachine (16), AssignBed (14), AssignPrescriptionPK (12), ServiceReqList (12), ExecuteRoom (11), HIS.UC.UCServiceRoomInfo (11), SurgServiceReqExecute (11), TreatmentList (11), AssignPrescriptionYHCT (10), ExamServiceReqExecute (10), HisSubclinicalRsAdd (9), HisSupclinicalRsAdo (9), AggrImpMestPrintFilter (8), HisHoldReturn (8), CallPatientVer5 (7), HIS.UC.ExamServiceAdd (7), HIS.UC.ExamTreatmentFinish (7), Library.PrintServiceReq (7), ServiceExecute (7), TreatmentFinish (7), AnticipateCreateV2 (6), AssignNoneMediService (6), AssignPrescriptionCLS (6), ExroRoom (6), HisCashierAddConfig (6), HisRoomTime (6), MPS.Processor.Mps000111 (6), Transaction (6), TransactionBill (6), AllocateExecuteRoom (5), BedRoomPartial (5), ExpMestViewDetail (5), HIS.UC.TreatmentFinish (5), HisEmrCoverConfig (5), HisUserRoomImport (5), Library.PrintBordereau (5), Library.PrintOtherForm (5), Library.PrintServiceReqTreatment (5), MediStockSummary (5), MediStockSummaryWithImpExp (5), Register (5), ServiceReqResultView (5), TreatmentLog (5), EMR.Desktop.Plugins.EmrFlow (4), ExaminationReqEdit (4), ExroRoomImport (4), HIS.Desktop (4), HisDesk/HIS.Desktop.Plugins.HisDesk (4), HisServicePatyList (4), HoreHandover (4), Library.ElectronicBill (4), MedicineTypeRoom (4), OtherFormAssTreatment (4), PatientTypeRoom (4), RegisterV2 (4), ServicePatyListImport (4), TrackingCreate (4), TreatmentGuaranteeList (4), AggrExpMestPrintFilter (3), ApprovalSurgery (3), AssignNutrition (3), AssignPrescriptionKidney (3), AssignServiceEdit (3), CallPatient (3), ChangeExamRoomProcess (3), ConnectionTest (3), ExamServiceAdd (3), FormAttachedToRoom (3), HIS.UC.ExamFinish (3), HIS.UC.ServiceRoom Edit (3), HisAssignBlood (3), HisExamSchedule (3), HisExecuteRoom (3), HisImportMestMedicine (3), HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk (3), ListPresBloodConfirm (3), LocalCacheManager (3), MediReactSum (3), MobaImpMestList (3), PaanExecuteList (3), PatientDocumentIssued (3), ReportCountTreatment (3), ReturnMicrobiologicalResults (3), RoomAccount (3), SurgServiceReqExecute2 (3), AggrImpMestList (2), ApprovaleDebateList (2), ApprovalExportPrescription (2), ApprovalPrescriptionPK (2), AssignNutritionEdit (2), AssignPaan (2), BloodTransfusion (2), CallPatientCLS (2), CallPatientSample (2), CallPatientTP (2), CallPatientTypeAlter (2), CallPatientV3 (2), CallPatientV4 (2), CallPatientV5 (2), CallPatientVer7 (2), CareCreate (2), ContentSubclinical (2), DashboardTreatmentBedRoom (2), EMR.Desktop.Plugins.EmrSignDocumentList (2), EMR.Desktop.Plugins.EmrViewerList (2), EMR.Desktop.Plugins.SignedDocument (2), EmrViewerReq (2), EnterKskInfomantionQD831 (2), EnterKskInfomantionVer2 (2), ExamSpecialist (2), ExecuteBedRoomSummary (2), ExpMestChmsCreate (2), ExpMestDetailBCS (2), HIS.Desktop.ModuleExt (2), HIS.UC.ServiceRoom (2), HIS.UC.TreeSereServ7 (2), HIS.UC.TreeSereServ7V2 (2), HisExportMestMedicine (2), HisImportServicePaty (2), HisMachineImport (2), HisRationSum (2), HisTrackingList (2), Import (2), KskServiceEditList (2), Library.EmrGenerate (2), MaterialTypeCreate (2), PayClinicalResult (2), PublicMedicineByPhased (2), RegisterExamKiosk (2), RegisterReqNumOrder (2), RegisterV3 (2), RegisterVaccination (2), RoomService (2), TestServiceExecute (2), TestServiceReqExcute (2), TransactionBillTwoInOne (2), TransactionList (2), TransDepartment (2), TreatmentIcdEdit (2), TreatmentLatchApproveStore (2), AggrHospitalFees (1), AnticipateCreate (1), ApprovalExamAnesthesia (1), ApprovalExamSpecialist (1), ApproveKskTreatment (1), BaseCompensationBillCreate (1), BedMapView (1), BedRoomWithIn (1), Bordereau (1), CallPatientCashier (1), CallPatientCashierTwo (1), CallPatientCashierV3 (1), CallPatientDepartment (1), CallPatientDepartmentV1 (1), CallPatientExam (1), CallPatientNumOrder (1), ChooseRoom (1), CreateTransReqQR (1), Debate (1), DepaExpMestList (1), DepositRequest (1), DepositService (1), EMR.Desktop.Plugins.EmrDocumentList (1), EMR.Desktop.Plugins.EmrDocumentListAll (1), EMR.Desktop.Plugins.EmrTreatmentList (1), EmrDocument (1), ExecuteRoomPartialKXN (1), ExpMestAggregate (1), ExpMestChmsUpdate (1), ExpMestDepaCreate (1), ExpMestSaleTransactionList (1), ExportXmlQD130 (1), ExportXmlQD4210 (1), HemodialysisDispensary (1), HIS.Desktop.LocalStorage.BackendData (1), HIS.UC.FormType (1), HIS.UC.Hospitalize (1), HIS.UC.PeriousExpMestList (1), HisAggrExpMestList (1), HisAlertByConfig (1), HisAssRoomSampleRoom (1), HisBedMapping (1), HisBedRoomList (1), HisCoTreatmentCreate (1), HisCoTreatmentReceive (1), HisDataStore (1), HisExpMestMediMate (1), HisExportChmsList (1), HisImpKskService (1), HisImportPatient (1), HisImportServiceRoom (1), HisRadixChangeCabinetList (1), HistoryMaterial (1), HistoryMedicine (1), HisTreatmentRecordChecking (1), ImpMestAggregate (1), ImportHisCashierAddCfg (1), ImportRegisterByXml (1), InfusionSumByTreatment (1), InviteConsultation (1), InviteSpecialistExam (1), KidneyShiftSchedule (1), Library.DrugInterventionInfo (1), Library.PrintPatientUpdate (1), Library.PrintTestTotal (1), LIS.Desktop.Plugins.LisMachineResult (1), LIS.Desktop.Plugins.LisSample (1), LIS.Desktop.Plugins.LisSampleList (1), LIS.Desktop.Plugins.SampleInfo (1), LisDeliveryNoteCreateUpdate (1), LisDeliveryNoteDetail (1), LisDeliveryNoteList (1), LisSampleUpdate (1), MedicineMediStockSummary (1), MedicineMediStockSummaryVertical (1), MedicineTypeCreate (1), MestExportRoom (1), MestRoom (1), MPS.Processor.Mps000007 (1), MPS.Processor.Mps000047 (1), MPS.Processor.Mps000049 (1), MPS.Processor.Mps000102 (1), MPS.Processor.Mps000169 (1), MPS.Processor.Mps000175 (1), MPS.Processor.Mps000236 (1), MPS.Processor.Mps000239 (1), MPS.Processor.Mps000316 (1), MPS.Processor.Mps000421 (1), PatientUpdate (1), PublicMedicineByDate (1), PublicMedicineGeneral (1), PublicMedicineMultiPatient (1), PublicServices_NT (1), RepayService (1), ReportAll (1), RequestDeposit (1), SampleCollectionRoom (1), SamplePathologyReq (1), SereServTein (1), SereServTeinBacterium (1), SereServTemplate (1), ServiceReqUpdateInstruction (1), SessionInfo (1), TestConnectDeviceSample (1), TrackingInMediRecord (1), TransactionBillOther (1), TransactionDeposit (1), TreatmentAppointment (1), TreatmentBedRoomList (1), TreatmentHistory (1), TYT.Desktop.Plugins.TYTTuberculosis (1), TYTNerves (1), UpdateExamServiceReq (1), UpdateResponsibilityOfRoom (1), VaccinationExamList (1), WaitingScreenPttt (1) |
| `api/HisRoom/UpdateJsonPrintId` | riêng | 1 | 0 | 0 | — | 1 | FormAttachedToRoom (1) |
| `api/HisRoom/UpdateResponsibleUser` | riêng | 1 | 0 | 0 | — | 1 | UpdateResponsibilityOfRoom (1) |
| `api/HisRoomCounter/GetView` | suy từ cache | 0 | 0 | 1 | `V_HIS_ROOM_COUNTER` | 1 | LocalCacheManager (1) |
| `api/HisRoomGroup/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | RoomGroup (2) |
| `api/HisRoomGroup/Create` | riêng | 0 | 1 | 0 | — | 1 | RoomGroup (1) |
| `api/HisRoomGroup/Delete` | riêng | 0 | 1 | 0 | — | 1 | RoomGroup (1) |
| `api/HisRoomGroup/Get` | riêng | 2 | 2 | 0 | — | 3 | RoomGroup (2), HisExecuteRoom (1), HisImportExecuteRoom (1) |
| `api/HisRoomGroup/Update` | riêng | 0 | 1 | 0 | — | 1 | RoomGroup (1) |
| `api/HisRoomSaro/CreateList` | riêng | 2 | 0 | 0 | — | 1 | HisAssRoomSampleRoom (2) |
| `api/HisRoomSaro/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | HisAssRoomSampleRoom (2) |
| `api/HisRoomSaro/Get` | riêng | 4 | 0 | 0 | — | 1 | HisAssRoomSampleRoom (4) |
| `api/HisRoomTime/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisRoomTime (2) |
| `api/HisRoomTime/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisRoomTime/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisRoomTime (1) |
| `api/HisRoomTime/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisRoomTime (1) |
| `api/HisRoomTime/Get` | riêng | 2 | 1 | 4 | `HIS_ROOM_TIME` | 6 | AssignService (2), AssignBed (1), AssignNutrition (1), HIS.Desktop (1), HisNumOrderBlock (1), HisRoomTime (1) |
| `api/HisRoomTime/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisRoomTime (1) |
| `api/HisRoomTime/Update` | riêng | 0 | 1 | 0 | — | 1 | HisRoomTime (1) |
| `api/HisRoomType/Get` | chung | 4 | 5 | 19 | `HIS_ROOM_TYPE` | 24 | FormAttachedToRoom (2), HIS.Desktop (2), HisRoomTime (2), LocalCacheManager (2), ChangeExamRoomProcess (1), ChooseRoom (1), EMR.Desktop.Plugins.EmrFlow (1), ExroRoom (1), HIS.Desktop.ModuleExt (1), HIS.UC.FormType (1), HisImportServiceRoom (1), HisRefectory (1), HisSampleRoom (1), HisServicePatyList (1), HisStation (1), Library.FormMedicalRecord (1), MedicineTypeActiveIngredient (1), MedicineTypeRoom (1), MestExportRoom (1), MestRoom (1), PatientTypeRoom (1), ReportAll (1), RoomAccount (1), RoomTypeModule (1) |
| `api/HisRoomTypeModule/CopyByModule` | riêng | 1 | 0 | 0 | — | 1 | RoomTypeModule (1) |
| `api/HisRoomTypeModule/CopyByRoomType` | riêng | 1 | 0 | 0 | — | 1 | RoomTypeModule (1) |
| `api/HisRoomTypeModule/CreateList` | riêng | 2 | 0 | 0 | — | 1 | RoomTypeModule (2) |
| `api/HisRoomTypeModule/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | RoomTypeModule (2) |
| `api/HisRoomTypeModule/Get` | chung | 2 | 3 | 2 | `HIS_ROOM_TYPE_MODULE` | 4 | RoomTypeModule (4), HIS.Desktop (1), HIS.Desktop.ModuleExt (1), LocalCacheManager (1) |
| `api/HisSaleExpMest/Create` | chung | 0 | 1 | 0 | — | 1 | ExpMestSaleEdit (1) |
| `api/HisSaleExpMest/Get` | riêng | 1 | 0 | 0 | — | 1 | ExpMestSaleEdit (1) |
| `api/HisSaleExpMest/GetView` | chung | 1 | 3 | 0 | — | 3 | ExpMestSaleEdit (2), HisSaleExpMestList (1), MobaImpMestCreate (1) |
| `api/HisSaleExpMest/Update` | chung | 0 | 1 | 0 | — | 1 | ExpMestSaleEdit (1) |
| `api/HisSaleProfitCfg/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | EstablishSaleProfitCFG (2) |
| `api/HisSaleProfitCfg/Create` | riêng | 0 | 1 | 0 | — | 1 | EstablishSaleProfitCFG (1) |
| `api/HisSaleProfitCfg/Delete` | riêng | 0 | 1 | 0 | — | 1 | EstablishSaleProfitCFG (1) |
| `api/HisSaleProfitCfg/Get` | riêng | 2 | 2 | 0 | — | 3 | EstablishSaleProfitCFG (2), ExportMediMatePriceList (1), ImpMestCreate (1) |
| `api/HisSaleProfitCfg/Update` | riêng | 0 | 1 | 0 | — | 1 | EstablishSaleProfitCFG (1) |
| `api/HisSampleRoom/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | HisSampleRoom (2) |
| `api/HisSampleRoom/Create` | riêng | 0 | 1 | 0 | — | 1 | HisSampleRoom (1) |
| `api/HisSampleRoom/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisSampleRoom (1) |
| `api/HisSampleRoom/Get` | riêng | 0 | 4 | 4 | `HIS_SAMPLE_ROOM` | 8 | HisAssRoomSampleRoom (1), HisSampleRoom (1), Library.PrintServiceReq (1), LisDeliveryNoteList (1), LisSampleAggregation (1), SamplePathologyReq (1), SaroExro (1), ServiceReqList (1) |
| `api/HisSampleRoom/GetView` | riêng | 0 | 1 | 0 | — | 1 | HisSampleRoom (1) |
| `api/HisSampleRoom/Update` | riêng | 0 | 1 | 0 | — | 1 | HisSampleRoom (1) |
| `api/HisSaroExro/CreateList` | riêng | 2 | 0 | 0 | — | 1 | SaroExro (2) |
| `api/HisSaroExro/DeleteList` | riêng | 2 | 0 | 0 | — | 1 | SaroExro (2) |
| `api/HisSaroExro/Get` | riêng | 0 | 4 | 0 | — | 1 | SaroExro (4) |
| `api/HisSereNmse/Get` | riêng | 5 | 0 | 0 | — | 2 | ServiceReqList (4), TransactionBillOther (1) |
| `api/HisSereServ/AcceptNoExecute` | riêng | 1 | 0 | 0 | — | 1 | ServiceReqList (1) |
| `api/HisSereServ/AcceptNoExecuteByServiceReq` | riêng | 1 | 0 | 0 | — | 1 | ServiceReqList (1) |
| `api/HisSereServ/CheckExecuteTimes` | riêng | 4 | 0 | 0 | — | 2 | SurgServiceReqExecute (3), ServiceExecute (1) |
| `api/HisSereServ/ConfirmNoExcute` | riêng | 1 | 0 | 0 | — | 1 | ServiceExecute (1) |
| `api/HisSereServ/DeleteConfirmNoExcute` | riêng | 1 | 0 | 0 | — | 1 | ServiceExecute (1) |
| `api/HisSereServ/ExamDelete` | riêng | 1 | 0 | 0 | — | 1 | ServiceReqList (1) |
| `api/HisSereServ/Get` | chung | 110 | 90 | 0 | — | 95 | AssignPrescriptionPK (11), AssignService (8), SurgServiceReqExecute (8), ExamServiceReqExecute (7), ServiceReqList (6), ExecuteRoom (5), TrackingCreate (5), TransactionList (5), AssignPrescriptionCLS (4), AssignPrescriptionYHCT (4), CreateTransReqQR (4), SereServTein (4), TreatmentFinish (4), AssignBed (3), AssignNutrition (3), AssignServiceTest (3), ConnectionTest (3), ContentSubclinical (3), HIS.UC.ExamServiceAdd (3), Library.PrintOtherForm (3), Library.PrintTestTotal (3), TreatmentList (3), ApprovalExamSpecialist (2), AssignServiceEdit (2), AssignServiceTestMulti (2), BedHistory (2), BrowseExportTicket (2), DebtManager (2), ExamServiceAdd (2), ExpMestSaleTransactionList (2), HisAssignBlood (2), HisServiceChangeReqList (2), Library.CheckRequireMediMate (2), Library.ElectronicBill (2), Library.PrintPrescription (2), Library.PrintServiceReqTreatment (2), Library.PrintTreatmentEndTypeExt (2), Library.PrintTreatmentFinish (2), OtherFormAssTreatment (2), PayClinicalResult (2), SereServTeinBacterium (2), ServiceExecute (2), ServiceReqUpdateInstruction (2), TestServiceExecute (2), Transaction (2), TransactionBillKiosk (2), TransDepartment (2), AdjustmentTransaction (1), AllocateExecuteRoom (1), AnalyzeMedicalImage (1), AppointmentService (1), ApprovaleDebate (1), AssignNoneMediService (1), AssignNutritionEdit (1), AssignPrescriptionKidney (1), BedAssign (1), BedRoomPartial (1), BedRoomWithIn (1), BloodTransfusion (1), Bordereau (1), CallPatientTypeAlter (1), ChangeExamRoomProcess (1), CoordinationServiceReqCLS (1), Debate (1), EnterInforBeforeSurgery (1), EnterKskInfomantion (1), ExaminationReqEdit (1), ExamServiceReqResult (1), HisTrackingList (1), Hospitalize (1), InfomationExecute (1), KidneyShiftSchedule (1), KskServiceEditList (1), KskSyncList (1), Library.CheckServiceExclusive (1), Library.PrintBordereau (1), Optometrist (1), PublicMedicineByPhased (1), PublicServices_NT (1), RepayService (1), ReturnMicrobiologicalResults (1), SereservInTreatment (1), ServiceExecuteGroup (1), ServicePackageView (1), ServiceReqResultView (1), SumaryTestResults (1), SurgServiceReqExecute2 (1), TestServiceReqExcute (1), TrackingInMediRecord (1), TransactionBill (1), TransactionBillDetail (1), TransactionBillListPrint (1), TransactionBillTwoInOne (1), TransactionDebt (1), TransactionDebtCollect (1) |
| `api/HisSereServ/GetCount` | riêng | 2 | 0 | 0 | — | 2 | ExecuteRoom (1), PaanExecuteList (1) |
| `api/HisSereServ/GetDHisSereServ2` | riêng | 10 | 4 | 0 | — | 8 | BedRoomPartial (3), TreatmentHistory (3), ApprovalExamAnesthesia (2), ApprovalExamSpecialist (2), ApprovaleDebate (1), ClsIsExecutedPatient (1), MchTreatmentExamService (1), PayClinicalResult (1) |
| `api/HisSereServ/GetExceedMinDuration` | riêng | 17 | 0 | 0 | — | 15 | AssignBed (2), AssignService (2), AppointmentService (1), AssignNutrition (1), AssignServiceEdit (1), AssignServiceTest (1), AssignServiceTestMulti (1), Bordereau (1), ExamServiceReqExecute (1), Register (1), RegisterV2 (1), RegisterV3 (1), ServiceReqUpdateInstruction (1), SwapService (1), UpdateExamServiceReq (1) |
| `api/HisSereServ/GetGpblStoreCode` | riêng | 1 | 0 | 0 | — | 1 | ServiceExecute (1) |
| `api/HisSereServ/GetRecentPttt` | riêng | 2 | 0 | 0 | — | 1 | SurgServiceReqExecute (2) |
| `api/HisSereServ/GetSereServBhytOutpatientExam` | riêng | 6 | 1 | 0 | — | 7 | ChangeExamRoomProcess (1), ExaminationReqEdit (1), ExamServiceReqExecute (1), Register (1), RegisterV2 (1), RegisterV3 (1), UpdateExamServiceReq (1) |
| `api/HisSereServ/GetView` | chung | 43 | 68 | 0 | — | 55 | TransactionList (12), ExpMestSaleTransactionList (9), AdjustmentTransaction (8), TransactionBill (8), ServiceReqList (5), TreatmentList (5), SurgServiceReqExecute (4), AssignService (3), ExamServiceReqExecute (3), CreateTransReqQR (2), Library.PrintBordereau (2), Library.PrintPrescription (2), Library.PrintPublicMedicines (2), PharmacyCashier (2), ServiceExecute (2), TransactionBillTwoInOne (2), TransactionDeposit (2), AssignBed (1), AssignNutrition (1), AssignNutritionRefectory (1), AssignServiceTest (1), AssignServiceTestMulti (1), BedLog (1), BedRoomPartial (1), CallPatientCashierV3 (1), ChangeExamRoomProcess (1), DebateDiagnostic (1), DepositRequest (1), DepositService (1), DepositServiceKiosk (1), ExpMestDetailBCS (1), ExpMestViewDetail (1), HisTreatmentRecordChecking (1), Inventec.UC.TreeSereServHein (1), KskInfomantionOfficials (1), Library.ConnectWhoCnd (1), Library.PrintPatientUpdate (1), Library.PrintServiceReq (1), Library.PrintTreatmentFinish (1), LIS.Desktop.Plugins.SampleInfo (1), PatientUpdate (1), PublicMedicineByPhased (1), PublicMedicineMultiPatient (1), PublicServiceBedRoom (1), PublicServices_NT (1), RegisterExamKiosk (1), Repay (1), SampleCollectionRoom (1), SampleRoomPartialKXN (1), SereServTeinBacterium (1), ServiceExecuteGroup (1), ServicePackageView (1), ServiceReqResultView (1), ServiceReqUpdateSampleType (1), TreatmentFinish (1) |
| `api/HisSereServ/GetView1` | riêng | 19 | 10 | 0 | — | 24 | ServiceReqList (4), HIS.UC.TreatmentFinish (2), HisAssignBlood (2), AllocateExecuteRoom (1), AssignBed (1), AssignNutrition (1), AssignPrescriptionCLS (1), AssignPrescriptionKidney (1), AssignPrescriptionYHCT (1), AssignService (1), AssignServiceTest (1), AssignServiceTestMulti (1), CallPatientV6 (1), CallPatientV8 (1), DrugUsageAnalysis (1), EnterKskInfomantionVer2 (1), ExamServiceReqExecute (1), HisExportMestMedicine (1), HisRationSum (1), ListSurgMisuByTreatment (1), ServiceExecute (1), SurgServiceReqExecute2 (1), TransDepartment (1), WaitingScreenPttt (1) |
| `api/HisSereServ/GetView11` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisSereServ/GetView12` | riêng | 7 | 2 | 0 | — | 9 | DepositService (1), DepositServiceKiosk (1), ExaminationReqEdit (1), ExpMestSaleTransactionList (1), HisServiceChangeReqList (1), Register (1), RegisterV2 (1), RehaServiceReqExecute (1), TransactionList (1) |
| `api/HisSereServ/GetView13` | riêng | 3 | 0 | 0 | — | 1 | ApprovalSurgery (3) |
| `api/HisSereServ/GetView14` | riêng | 1 | 0 | 0 | — | 1 | TransactionDebt (1) |
| `api/HisSereServ/GetView15` | riêng | 1 | 0 | 0 | — | 1 | RationSumPrint (1) |
| `api/HisSereServ/GetvIEW15` | riêng | 1 | 0 | 0 | — | 1 | MealRationDetail (1) |
| `api/HisSereServ/GetView17` | riêng | 1 | 0 | 0 | — | 1 | AssignPrescriptionPK (1) |
| `api/HisSereServ/GetView2` | chung | 5 | 12 | 0 | — | 12 | ExportXmlQD4210 (3), InsuranceExpertise (3), ExportXml (2), ExportXmlQD130 (1), ExpXml4210ObOtherBHYT (1), InterconnectionPrescription (1), KskSyncList (1), KskSyncListQD831 (1), Library.PrintBordereau (1), Library.XmlPrecheck (1), PublicMedicineGeneral (1), SurgServiceReqExecute (1) |
| `api/HisSereServ/GetView3` | riêng | 1 | 0 | 0 | — | 1 | MobaExamPresCreate (1) |
| `api/HisSereServ/GetView4` | chung | 2 | 5 | 0 | — | 6 | CallPatientTypeAlter (2), ContentSubclinical (1), SereServTein (1), SereServTeinBacterium (1), ServiceReqList (1), ServiceReqResultView (1) |
| `api/HisSereServ/GetView5` | riêng | 40 | 1 | 0 | — | 33 | CreateTransReqQR (4), TreatmentList (4), ServiceExecute (2), TransactionBillTwoInOne (2), AdjustmentTransaction (1), ApproveServiceReqCLS (1), AssignBed (1), AssignNutrition (1), AssignPaan (1), AssignService (1), DepositService (1), DepositServiceKiosk (1), EInvoiceCreate (1), ElectronicBillTotal (1), ExamServiceReqExecute (1), Exemptions (1), ExportXml (1), ExportXmlQD130 (1), ExportXmlQD4210 (1), ExpXml4210ObOtherBHYT (1), HIS.UC.PlusInfo (1), InsuranceExpertise (1), InvoiceCreateForTreatment (1), Library.PrintServiceReq (1), Library.PrintTreatmentFinish (1), PharmacyCashier (1), ServiceReqList (1), ServiceReqResultView (1), Transaction (1), TransactionBill (1), TransactionBillDetail (1), TransactionCancel (1), TransactionList (1) |
| `api/HisSereServ/GetView6` | chung | 4 | 0 | 0 | — | 3 | SampleCollectionRoom (2), ExecuteRoom (1), UpdateExamServiceReq (1) |
| `api/HisSereServ/GetView7` | chung | 2 | 10 | 0 | — | 6 | AssignPrescriptionKidney (3), AssignPrescriptionYHCT (3), AssignPrescriptionCLS (2), AssignPrescriptionPK (2), ServiceReqList (1), TreatmentList (1) |
| `api/HisSereServ/GetView8` | riêng | 2 | 0 | 0 | — | 1 | SurgTreatmentList (2) |
| `api/HisSereServ/GetViewD1` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisSereServ/GetViewGpbl` | riêng | 0 | 1 | 0 | — | 1 | PaanExecuteList (1) |
| `api/HisSereServ/SwapService` | riêng | 1 | 0 | 0 | — | 1 | SwapService (1) |
| `api/HisSereServ/UnacceptNoExecute` | riêng | 1 | 0 | 0 | — | 1 | ServiceReqList (1) |
| `api/HisSereServ/UnacceptNoExecuteByServiceReq` | riêng | 1 | 0 | 0 | — | 1 | ServiceReqList (1) |
| `api/HisSereServ/UpdateBedAmount` | riêng | 1 | 0 | 0 | — | 1 | BedHistory (1) |
| `api/HisSereServ/UpdateBedTempAmount` | riêng | 1 | 0 | 0 | — | 1 | BedHistory (1) |
| `api/HisSereServ/UpdateDiscount` | chung | 0 | 1 | 0 | — | 1 | DiscountSereServ (1) |
| `api/HisSereServ/UpdateDiscountList` | riêng | 0 | 1 | 0 | — | 1 | Exemptions (1) |
| `api/HisSereServ/UpdateEveryPayslipInfo` | riêng | 1 | 0 | 0 | — | 1 | CallPatientTypeAlter (1) |
| `api/HisSereServ/UpdateExpend` | riêng | 1 | 0 | 0 | — | 1 | BedRoomPartial (1) |
| `api/HisSereServ/UpdateMachine` | riêng | 2 | 0 | 0 | — | 2 | ExecuteRoom (1), ServiceExecute (1) |
| `api/HisSereServ/UpdateNoExecute` | riêng | 4 | 0 | 0 | — | 3 | TransactionBill (2), ServiceReqList (1), TransactionCancel (1) |
| `api/HisSereServ/UpdateNurseExecute` | riêng | 1 | 0 | 0 | — | 1 | ClsIsExecutedPatient (1) |
| `api/HisSereServ/UpdatePatientTypeInfo` | chung | 0 | 3 | 0 | — | 3 | AssignServiceEdit (1), Bordereau (1), ServicePackageView (1) |
| `api/HisSereServ/UpdatePatientTypeInfoList` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisSereServ/UpdatePayslipInfo` | riêng | 8 | 0 | 0 | — | 6 | Bordereau (3), AssignServiceEdit (1), CallPatientTypeAlter (1), RegisterExamKiosk (1), SereServTein (1), TransactionBillDetail (1) |
| `api/HisSereServ/UpdateWithFile` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisSereServBill/Get` | riêng | 71 | 2 | 0 | — | 39 | CreateTransReqQR (7), TransactionList (7), TransactionBillTwoInOne (5), DepositService (4), ExpMestSaleTransactionList (4), TransactionBill (4), AdjustmentTransaction (3), Transaction (3), CallPatientTypeAlter (2), RepayService (2), ServiceReqList (2), TransactionBillKiosk (2), TransactionCancel (2), AllocateExecuteRoom (1), ApproveServiceReqCLS (1), AssignBed (1), AssignNutrition (1), AssignService (1), AssignServiceEdit (1), Bordereau (1), DepositServiceKiosk (1), EInvoiceCreate (1), ElectronicBillTotal (1), ExamServiceReqExecute (1), ExecuteRoom (1), Exemptions (1), ExpMestViewDetail (1), Library.PrintBordereau (1), LIS.Desktop.Plugins.SampleInfo (1), PayClinicalResult (1), PharmacyCashier (1), RegisterV2 (1), SampleCollectionRoom (1), SurgServiceReqExecute (1), TestServiceExecute (1), TransactionBillDetail (1), TransactionBillListPrint (1), TreatmentList (1), UpdateExamServiceReq (1) |
| `api/HisSereServBill/GetView` | riêng | 12 | 0 | 0 | — | 6 | AdjustmentTransaction (3), TransactionList (3), ExpMestSaleTransactionList (2), TransactionBill (2), InvoiceCreateForTreatment (1), PharmacyCashier (1) |
| `api/HisSereServBill/GetView1` | riêng | 1 | 0 | 0 | — | 1 | AdjustmentTransaction (1) |
| `api/HisSereServDebt/Get` | riêng | 7 | 0 | 0 | — | 7 | AdjustmentTransaction (1), CreateTransReqQR (1), DepositService (1), DepositServiceKiosk (1), TransactionBill (1), TransactionBillKiosk (1), TransactionBillTwoInOne (1) |
| `api/HisSereServDebt/GetView` | riêng | 6 | 0 | 0 | — | 4 | DebtManager (2), TransactionList (2), TransactionDebt (1), TransactionDebtCollect (1) |
| `api/HisSereServDeposit/Get` | riêng | 42 | 1 | 0 | — | 26 | CreateTransReqQR (5), TransactionList (5), DepositService (3), RepayService (3), ServiceReqList (3), DepositServiceKiosk (2), ExpMestSaleTransactionList (2), TransactionDeposit (2), AdjustmentTransaction (1), AllocateExecuteRoom (1), ApproveServiceReqCLS (1), AssignServiceEdit (1), Bordereau (1), DepositRequest (1), ExpMestViewDetail (1), HisServiceChangeReqList (1), Library.PrintBordereau (1), LIS.Desktop.Plugins.SampleInfo (1), SampleCollectionRoom (1), SurgServiceReqExecute (1), TestServiceExecute (1), Transaction (1), TransactionBill (1), TransactionCancel (1), TreatmentList (1), UpdateExamServiceReq (1) |
| `api/HisSereServDeposit/GetView` | riêng | 3 | 0 | 0 | — | 3 | RepayService (1), Transaction (1), TransactionDepositDetail (1) |
| `api/HisSereServDiscount/Delete` | riêng | 0 | 1 | 0 | — | 1 | Exemptions (1) |
| `api/HisSereServDiscount/Get` | riêng | 0 | 1 | 0 | — | 1 | Exemptions (1) |
| `api/HisSereServExt/CheckConflict` | riêng | 2 | 1 | 0 | — | 3 | ServiceExecute (1), SurgServiceReqExecute (1), SurgServiceReqExecute2 (1) |
| `api/HisSereServExt/CheckData` | riêng | 1 | 0 | 0 | — | 1 | ServiceExecute (1) |
| `api/HisSereServExt/Create` | riêng | 1 | 0 | 0 | — | 1 | ExecuteRoom (1) |
| `api/HisSereServExt/CreateSdo` | riêng | 1 | 6 | 0 | — | 3 | ServiceExecute (4), TestServiceExecute (2), ServiceExecuteGroup (1) |
| `api/HisSereServExt/CreateWithFile` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisSereServExt/Delete` | riêng | 1 | 0 | 0 | — | 1 | ServiceExecute (1) |
| `api/HisSereServExt/Get` | riêng | 95 | 6 | 0 | — | 38 | Library.PrintBordereau (25), SurgServiceReqExecute (8), Library.PrintOtherForm (6), TreatmentList (5), ServiceReqList (4), ContentSubclinical (3), ExamServiceReqExecute (3), ExecuteRoom (3), Library.PrintTestTotal (3), SereServTein (3), ServiceReqResultView (3), SurgServiceReqExecute2 (3), ApprovalExamSpecialist (2), ListSurgMisuByTreatment (2), SereServTeinBacterium (2), ServiceExecute (2), ServiceExecuteGroup (2), TrackingCreate (2), AnalyzeMedicalImage (1), ApprovaleDebate (1), AssignService (1), AssignServiceEdit (1), BedRoomPartial (1), Bordereau (1), BrowseExportTicket (1), EnterInforBeforeSurgery (1), EnterKskInfomantion (1), HisTrackingList (1), KskInfomantionOfficials (1), KskSyncList (1), Library.PrintServiceReq (1), Library.PrintServiceReqTreatment (1), OtherFormAssTreatment (1), PublicServices_NT (1), ServiceReqUpdateInstruction (1), TestServiceExecute (1), TestServiceReqExcute (1), TrackingInMediRecord (1) |
| `api/HisSereServExt/GetLinkResult` | riêng | 1 | 1 | 0 | — | 2 | ServiceExecute (1), ServiceReqResultView (1) |
| `api/HisSereServExt/GetResult` | riêng | 1 | 0 | 0 | — | 1 | ServiceReqResultView (1) |
| `api/HisSereServExt/SetFeeAndGatherData` | riêng | 1 | 0 | 0 | — | 1 | SurgTreatmentList (1) |
| `api/HisSereServExt/SetInstructionNote` | riêng | 1 | 0 | 0 | — | 1 | TrackingCreate (1) |
| `api/HisSereServExt/SetIsFee` | riêng | 1 | 0 | 0 | — | 1 | SurgTreatmentList (1) |
| `api/HisSereServExt/SetIsGatherData` | riêng | 1 | 0 | 0 | — | 1 | SurgTreatmentList (1) |
| `api/HisSereServExt/Update` | riêng | 1 | 0 | 0 | — | 1 | ExecuteRoom (1) |
| `api/HisSereServExt/UpdateJsonForm` | riêng | 2 | 0 | 0 | — | 2 | Library.FormOtherSereServ (1), Library.FormOtherSereServPttt (1) |
| `api/HisSereServExt/UpdateSdo` | riêng | 1 | 6 | 0 | — | 3 | ServiceExecute (4), TestServiceExecute (2), ServiceExecuteGroup (1) |
| `api/HisSereServExt/UpdateWithFile` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisSereServFile/Create` | riêng | 0 | 6 | 0 | — | 2 | SurgServiceReqExecute (4), ServiceExecute (2) |
| `api/HisSereServFile/Delete` | riêng | 1 | 4 | 0 | — | 2 | ServiceExecute (4), SurgServiceReqExecute (1) |
| `api/HisSereServFile/Get` | chung | 11 | 5 | 0 | — | 10 | ServiceExecute (4), SurgServiceReqExecute (3), ServiceReqResultView (2), AnalyzeMedicalImage (1), ContentSubclinical (1), Library.PrintOtherForm (1), SereServTein (1), SereServTeinBacterium (1), ServiceReqList (1), TestServiceExecute (1) |
| `api/HisSereServFile/Update` | riêng | 2 | 2 | 0 | — | 2 | ServiceExecute (3), SurgServiceReqExecute (1) |
| `api/HisSereServHein/GetView` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/HisSereServMaty/Create` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisSereServMaty/CreateList` | riêng | 1 | 0 | 0 | — | 1 | HisServiceReqMaty (1) |
| `api/HisSereServMaty/Delete` | riêng | 0 | 1 | 0 | — | 1 | HisServiceReqMaty (1) |
| `api/HisSereServMaty/GetView` | riêng | 0 | 3 | 0 | — | 1 | HisServiceReqMaty (3) |
| `api/HisSereServMaty/Update` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/HisSereServPttt/Get` | riêng | 8 | 0 | 0 | — | 3 | ApprovalSurgery (5), ServiceExecute (2), SurgServiceReqExecute (1) |
| `api/HisSereServPttt/GetView` | chung | 16 | 17 | 0 | — | 17 | SurgServiceReqExecute (9), Library.PrintOtherForm (6), ExportXmlQD4210 (2), ServiceExecute (2), ServiceReqList (2), BedAssign (1), BedHistory (1), BedLog (1), BedRoomPartial (1), EnterInforBeforeSurgery (1), ExportXmlQD130 (1), ExpXml4210ObOtherBHYT (1), InsuranceExpertise (1), Library.XmlPrecheck (1), ListSurgMisuByTreatment (1), ServiceReqResultView (1), SurgServiceReqExecute2 (1) |
| `api/HisSereServPttt/GetView1` | riêng | 1 | 0 | 0 | — | 1 | BedRoomWithIn (1) |
