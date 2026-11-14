# Phụ lục URI ngoài danh mục — HIS phần 3/4

> Phạm vi: 573 URI, từ `api/HisMediRecordBorrow/Create` đến `api/HisServiceHein/Update` · Nguồn: kho URI riêng của module và chuỗi URI viết thẳng tại chỗ gọi · Mức xác minh: Sinh tự động từ nguồn ngày 28/10/2026; cột Kênh và Lời gọi chỉ lấy từ những chỗ gọi khớp mẫu tìm kiếm

Đây là phụ lục dữ liệu của [05-api-extra.md](05-api-extra.md). Ý nghĩa các cột, cách sinh lại và giới hạn xem ở file đó. Sắp theo URI, không phân biệt hoa thường.

## Danh sách

| URI | Nguồn | Kênh | Lời gọi | Số file | Vị trí tiêu biểu | Hằng | Ghi chú |
|---|---|---|---|---|---|---|---|
| `api/HisMediRecordBorrow/Create` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStoreV2/Popup/TreatmentBorrow.cs:131` |  |  |
| `api/HisMediRecordBorrow/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStoreV2/UCMedicalStoreV2.cs:2521` |  |  |
| `api/HisMediRecordBorrow/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediRecordBorrow/UCHisMediRecordBorrow.cs:552` |  |  |
| `api/HisMediRecordBorrow/Receive` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediRecordBorrow/UCHisMediRecordBorrow.cs:656` |  |  |
| `api/HisMediRecordType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediRecordType/HisMediRecordType/frmHisMediRecordType.cs:682` | `MOSHIS_MEDI_RECORD_TYPE_CHANGELOCK` |  |
| `api/HisMediRecordType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediRecordType/HisMediRecordType/frmHisMediRecordType.cs:307` | `MOSHIS_MEDI_RECORD_TYPE_CRETAE` |  |
| `api/HisMediRecordType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediRecordType/HisMediRecordType/frmHisMediRecordType.cs:739` | `MOSHIS_MEDI_RECORD_TYPE_DELETE` |  |
| `api/HisMediRecordType/Get` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediRecordType/HisMediRecordType/frmHisMediRecordType.cs:216` | `MOSHIS_MEDI_RECORD_TYPE_GET` |  |
| `api/HisMediRecordType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediRecordType/HisMediRecordType/frmHisMediRecordType.cs:323` | `MOSHIS_MEDI_RECORD_TYPE_UPDATE` |  |
| `api/HisMediStock/ChangeLock` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediStock/HIS.Desktop.Plugins.HisMediStock/HisMediStock/frmHisMediStock.cs:2074` |  |  |
| `api/HisMediStock/Create` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediStock/HIS.Desktop.Plugins.HisMediStock/HisMediStock/frmHisMediStock.cs:936` | `MOSHIS_MEDI_STOCK_CREATE` |  |
| `api/HisMediStock/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportMediStock/FormLoad/frmMediStock.cs:698` |  |  |
| `api/HisMediStock/Delete` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediStock/HIS.Desktop.Plugins.HisMediStock/HisMediStock/frmHisMediStock.cs:2141` | `MOSHIS_MEDI_STOCK_DELETE` |  |
| `api/HisMediStock/GetDHisMediStock2` | K | Mos | Get, GetAsync | 5 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__MediStockD1SDO.cs:1450` | `HIS_MEDISTOCKDISDO_GET2` (+1) |  |
| `api/HisMediStock/GetReplaceSDO` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ApproveExpMestBCS/frmApproveExpMestBCS.cs:614` |  |  |
| `api/HisMediStock/Update` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediStock/HIS.Desktop.Plugins.HisMediStock/HisMediStock/frmHisMediStock.cs:951` | `MOSHIS_MEDI_STOCK_UPDATE` |  |
| `api/HisMediStockExty/Get` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.BrowseExportTicket/frmBrowseExportTicket.cs:1669` |  |  |
| `api/HisMediStockImty/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediStock/HIS.Desktop.Plugins.HisMediStock/HisMediStock/frmHisMediStock.cs:550` |  |  |
| `api/HisMediStockMaty/CopyByMaty` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockMatyList/UCMediStockMatyList.cs:1324` |  |  |
| `api/HisMediStockMaty/CopyByMediStock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockMatyList/UCMediStockMatyList.cs:1234` |  |  |
| `api/HisMediStockMaty/GetForAnticipate` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AnticipateCreateV2/UCAnticipateCreateV2__ImpExp.cs:463` | `HIS_MEDI_STOCK_MATY_GET_FOR_ANTICIPATE` |  |
| `api/HisMediStockMaty/GetView1` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.CompensationByBaseCreate/UCCompensationByBaseCreate.cs:263` |  |  |
| `api/HisMediStockMaty/Import` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ImpHisMediStockMaty/frmImport.cs:629` |  |  |
| `api/HisMediStockMaty/SetRealBaseAmount` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockMatyList/UCMediStockMatyList.cs:1428` |  |  |
| `api/HisMediStockMaty/UpdateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ImpHisMediStockMaty/frmImport.cs:638` |  |  |
| `api/HisMediStockMety/CopyByMediStock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockMetyList/UCMediStockMetyList.cs:1503` |  |  |
| `api/HisMediStockMety/CopyByMety` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockMetyList/UCMediStockMetyList.cs:1329` |  |  |
| `api/HisMediStockMety/GetForAnticipate` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AnticipateCreateV2/UCAnticipateCreateV2__ImpExp.cs:462` | `HIS_MEDI_STOCK_METY_GET_FOR_ANTICIPATE` |  |
| `api/HisMediStockMety/GetView1` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.CompensationByBaseCreate/UCCompensationByBaseCreate.cs:259` |  |  |
| `api/HisMediStockMety/Import` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ImpHisMediStockMety/frmImport.cs:660` |  |  |
| `api/HisMediStockMety/SetRealBaseAmount` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockMetyList/UCMediStockMetyList.cs:1432` |  |  |
| `api/HisMediStockMety/UpdateList` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ImpHisMediStockMety/frmImport.cs:672` |  |  |
| `api/HisMediStockPeriod/Approve` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockPeriod/Popup/frmApproval.cs:105` |  |  |
| `api/HisMediStockPeriod/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockPeriod/UCMediStockPeriod.cs:1264` |  |  |
| `api/HisMediStockPeriod/Get` | T | Mos | Get | 22 | `HIS/Plugins/HIS.Desktop.Plugins.AnticipateCreateV2/CreateReport/Mps482.cs:241` |  |  |
| `api/HisMediStockPeriod/Unapprove` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockPeriod/Popup/frmApproval.cs:109` |  |  |
| `api/HisMediStockPeriod/Update` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockPeriod/CreatePeriod/frmCreatePeriod.cs:408` | `HIS_MEST_STOCK_PERIOD_UPDATE` |  |
| `api/HisMediStockPeriod/UpdateInventory` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockPeriod/UCMediStockPeriod.cs:1533` | `HIS_MEST_STOCK_PERIOD_INVENTORY` |  |
| `api/HisMestInventory/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestInveUser/Run/frmHisMestInveUser.cs:412` |  |  |
| `api/HisMestInventory/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestInveUser/Run/frmHisMestInveUser.cs:181` |  |  |
| `api/HisMestInveUser/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestInveUser/Run/frmHisMestInveUser.cs:187` |  |  |
| `api/HisMestInveUser/GetView` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestInveUser/Run/frmHisMestInveUser.cs:695` |  |  |
| `api/HisMestMatyDepa/Create` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MaterialTypeCreate/MaterialTypeCreate/frmMaterialTypeCreate.cs:3883` | `MOSHIS_MEST_METY_DEPA_CREATE` |  |
| `api/HisMestMatyDepa/CreateByMaterial` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MaterialTypeCreate/MaterialTypeCreate/frmMaterialTypeCreate.cs:3795` |  |  |
| `api/HisMestMatyDepa/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestMatyDepaList/HIS.Desktop.Plugins.HisMestMatyDepaList/HisMestMatyDepaList/frmHisMestMatyDepaList.cs:650` | `MOSHIS_MEST_METY_DEPA_DELETE` |  |
| `api/HisMestMatyDepa/Get` | K+T | Mos | Get | 5 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestChmsCreate/UCExpMestChmsCreate.cs:1039` | `MOSHIS_MEST_METY_DEPA_GET` |  |
| `api/HisMestMatyDepa/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestMatyDepaList/HIS.Desktop.Plugins.HisMestMatyDepaList/HisMestMatyDepaList/frmHisMestMatyDepaList.cs:308` | `MOSHIS_MEST_METY_DEPA_GETVIEW` |  |
| `api/HisMestMatyDepa/Update` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MaterialTypeCreate/MaterialTypeCreate/frmMaterialTypeCreate.cs:3864` | `MOSHIS_MEST_METY_DEPA_UPDATE` |  |
| `api/HisMestMetyDepa/Create` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineTypeCreate/MedicineTypeCreate/frmMedicineTypeCreate.cs:3575` | `MOSHIS_MEST_METY_DEPA_CREATE` |  |
| `api/HisMestMetyDepa/CreateByMedicine` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineTypeCreate/MedicineTypeCreate/frmMedicineTypeCreate.cs:3475` |  |  |
| `api/HisMestMetyDepa/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestMetyDepa/HIS.Desktop.Plugins.HisMestMetyDepa/HisMestMetyDepa/frmHisMestMetyDepa.cs:650` | `MOSHIS_MEST_METY_DEPA_DELETE` |  |
| `api/HisMestMetyDepa/Update` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineTypeCreate/MedicineTypeCreate/frmMedicineTypeCreate.cs:3571` | `MOSHIS_MEST_METY_DEPA_UPDATE` |  |
| `api/HisMestMetyUnit/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestMetyUnit/HisMestMetyUnit/frmHisMestMetyUnit.cs:639` | `HisMestMetyUnit_ChangeLock` |  |
| `api/HisMestMetyUnit/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestMetyUnit/HisMestMetyUnit/frmHisMestMetyUnit.cs:398` | `HisMestMetyUnit_Create` |  |
| `api/HisMestMetyUnit/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestMetyUnit/HisMestMetyUnit/frmHisMestMetyUnit.cs:713` | `HisMestMetyUnit_Delete` |  |
| `api/HisMestMetyUnit/Get` | K+T | Mos | GetAsync | 2 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:854` | `HisMestMetyUnit_Get` |  |
| `api/HisMestMetyUnit/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestMetyUnit/HisMestMetyUnit/frmHisMestMetyUnit.cs:275` | `HisMestMetyUnit_GetView` |  |
| `api/HisMestMetyUnit/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestMetyUnit/HisMestMetyUnit/frmHisMestMetyUnit.cs:412` | `HisMestMetyUnit_Update` |  |
| `api/HisMestPatientType/CopyByMediStock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MestPatientType/UCPatientTypeMediStock.cs:1553` |  |  |
| `api/HisMestPatientType/CopyByPatientType` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MestPatientType/UCPatientTypeMediStock.cs:1472` |  |  |
| `api/HisMestPatyTrty/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestPatyTrty/frmHisMestPatyTrty.cs:541` |  |  |
| `api/HisMestPatyTrty/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestPatyTrty/frmHisMestPatyTrty.cs:683` |  |  |
| `api/HisMestPatyTrty/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestPatyTrty/frmHisMestPatyTrty.cs:603` |  |  |
| `api/HisMestPatyTrty/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__InitCombo.cs:840` |  |  |
| `api/HisMestPatyTrty/GetView` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestPatyTrty/frmHisMestPatyTrty.cs:197` |  |  |
| `api/HisMestPatyTrty/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestPatyTrty/frmHisMestPatyTrty.cs:650` |  |  |
| `api/HisMestPeriodBlood/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockPeriod/UCMediStockPeriod__Plus__Load.cs:289` | `HIS_MEST_PERIOD_BLOOD_GETVIEW` |  |
| `api/HisMestPeriodBlood/GetView` | T | Mos | Get | 6 | `HIS/Plugins/HIS.Desktop.Plugins.AnticipateCreateV2/CreateReport/Mps482.cs:282` |  |  |
| `api/HisMestPeriodMate/GetView` | K+T | Mos | Get | 10 | `HIS/Plugins/HIS.Desktop.Plugins.AnticipateCreateV2/CreateReport/Mrs00076.cs:293` | `HIS_MEST_PERIOD_MATE_GETVIEW` |  |
| `api/HisMestPeriodMedi/GetView` | K+T | Mos | Get | 10 | `HIS/Plugins/HIS.Desktop.Plugins.AnticipateCreateV2/CreateReport/Mrs00067.cs:693` | `HIS_MEST_PERIOD_MEDI_GETVIEW` |  |
| `api/HisMestRoom/CopyByMediStock` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MestExportRoom/UCMestExportRoom.cs:1110` |  |  |
| `api/HisMestRoom/CopyByRoom` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MestExportRoom/UCMestExportRoom.cs:1194` |  |  |
| `api/HisMetyAvailable/GetView` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestDepaCreate/UCExpMestDepaCreate.cs:789` |  | chỉ có trong dòng chú thích |
| `api/HisMetyMaty/CreateList` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MetyMaty/MetyMatyForm/MetyMatyForm.cs:1301` | `MOSHIS_METY_MATY_CREATELIST` |  |
| `api/HisMetyMaty/DeleteList` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MetyMaty/Change/frmChangePrepa.cs:403` | `MOSHIS_METY_MATY_DELETELIST` |  |
| `api/HisMetyMaty/Get` | K+T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MetyMaty/Change/frmChangePrepa.cs:432` | `MOSHIS_METY_MATY_GET` |  |
| `api/HisMetyMaty/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DispenseMedicine/frmDispenseMedicine.cs:420` |  |  |
| `api/HisMetyMaty/UpdateList` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MetyMaty/Change/frmChangePrepa.cs:407` | `MOSHIS_METY_MATY_UPDATELIST` |  |
| `api/HisMetyMety/CreateList` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MetyMaty/MetyMatyForm/MetyMatyForm.cs:1130` | `MOSHIS_METY_METY_CREATELIST` |  |
| `api/HisMetyMety/DeleteList` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MetyMaty/Change/frmChangePrepa.cs:368` | `MOSHIS_METY_METY_DELETELIST` |  |
| `api/HisMetyMety/Get` | K+T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MetyMaty/Change/frmChangePrepa.cs:449` | `MOSHIS_METY_METY_GET` |  |
| `api/HisMetyMety/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DispenseMedicine/frmDispenseMedicine.cs:464` |  |  |
| `api/HisMetyMety/UpdateList` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MetyMaty/Change/frmChangePrepa.cs:372` | `MOSHIS_METY_METY_UPDATELIST` |  |
| `api/HisMetyProduct/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MetyMaty/MetyMatyForm/MetyMatyForm.cs:1705` | `MOSHIS_METY_PRODUCT_CHANGELOCK` |  |
| `api/HisMetyProduct/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MetyMaty/MetyMatyForm/MetyMatyForm.cs:1637` | `MOSHIS_METY_PRODUCT_CREATE` |  |
| `api/HisMetyProduct/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MetyMaty/MetyMatyForm/MetyMatyForm.cs:1677` | `MOSHIS_METY_PRODUCT_DELETE` |  |
| `api/HisMetyProduct/GetView` | K+T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.DispenseMedicine/Load/frmDispenseMedicine__Load.cs:148` | `MOSHIS_METY_PRODUCT_GET_VIEW` |  |
| `api/HisMetyProduct/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MetyMaty/MetyMatyForm/MetyMatyForm.cs:1775` | `MOSHIS_METY_PRODUCT_UPDATE` |  |
| `api/HisMimsInteractionLog/Create` | T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/AssignPrescription/frmAssignPrescription__Save.cs:451` |  |  |
| `api/HisMisuServiceType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMisuServiceType/HisMisuServiceType/frmHisMisuServiceType.cs:745` | `MOSHIS_MISU_CHANGE_LOCK` |  |
| `api/HisMisuServiceType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMisuServiceType/HisMisuServiceType/frmHisMisuServiceType.cs:932` | `MOSHIS_MISU_CREATE` |  |
| `api/HisMisuServiceType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMisuServiceType/HisMisuServiceType/frmHisMisuServiceType.cs:827` | `MOSHIS_MISU_DELETE` |  |
| `api/HisMisuServiceType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMisuServiceType/HisMisuServiceType/frmHisMisuServiceType.cs:945` | `MOSHIS_MISU_UPDATE` |  |
| `api/HisMixedMedicine/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InfusionList/HIS.Desktop.Plugins.InfusionList/frmInfusionCreate.cs:2508` |  |  |
| `api/HisMoBaImpMest/Get` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AggrImpMestPrintFilter/Run/frmAggregateImpMestPrintFilter.cs:368` |  | chỉ có trong dòng chú thích |
| `api/HisMrCheckItem/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisInventoryContent/HIS.Desktop.Plugins.HisRationGroup/HisInventoryContent/frmHisInventoryContent.cs:1232` | `MOSHIS_MR_CHECK_ITEM_CHANGELOCK` |  |
| `api/HisMrCheckItem/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisInventoryContent/HIS.Desktop.Plugins.HisRationGroup/HisInventoryContent/frmHisInventoryContent.cs:887` | `MOSHIS_MR_CHECK_ITEM_CREATE` |  |
| `api/HisMrCheckItem/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisInventoryContent/HIS.Desktop.Plugins.HisRationGroup/HisInventoryContent/frmHisInventoryContent.cs:794` | `MOSHIS_MR_CHECK_ITEM_DELETE` |  |
| `api/HisMrCheckItem/Get` | K+T | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisInventoryContent/HIS.Desktop.Plugins.HisRationGroup/HisInventoryContent/frmHisInventoryContent.cs:331` | `MOSHIS_MR_CHECK_ITEM_GET` |  |
| `api/HisMrCheckItem/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisInventoryContent/HIS.Desktop.Plugins.HisRationGroup/HisRequestUriStore.cs:33` | `MOSHIS_MR_CHECK_ITEM_GETVIEW` | hằng chưa thấy dùng |
| `api/HisMrCheckItem/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisInventoryContent/HIS.Desktop.Plugins.HisRationGroup/HisInventoryContent/frmHisInventoryContent.cs:903` | `MOSHIS_MR_CHECK_ITEM_UPDATE` |  |
| `api/HisMrCheckItemType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMrCheckItemType/Run/frmHisMrCheckItemType.Process.cs:181` | `MOS_HIS_MR_CHECK_ITEM_TYPE_CHANGELOCK` |  |
| `api/HisMrCheckItemType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMrCheckItemType/Run/frmHisMrCheckItemType.Process.cs:61` | `MOS_HIS_MR_CHECK_ITEM_TYPE_CREATE` |  |
| `api/HisMrCheckItemType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMrCheckItemType/Run/frmHisMrCheckItemType.Process.cs:149` | `MOS_HIS_MR_CHECK_ITEM_TYPE_DELETE` |  |
| `api/HisMrCheckItemType/Get` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.MRSummaryList/frmMRSummaryList.cs:327` | `MOS_HIS_MR_CHECK_ITEM_TYPE_GET` |  |
| `api/HisMrCheckItemType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMrCheckItemType/Run/frmHisMrCheckItemType.Process.cs:71` | `MOS_HIS_MR_CHECK_ITEM_TYPE_UPDATE` |  |
| `api/HisMrCheckList/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MRSummaryDetail/Run/frmMRSummaryDetail.cs:239` |  |  |
| `api/HisMrChecklist/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MRSummaryList/frmMRSummaryList.cs:365` |  |  |
| `api/HisMrCheckSummary/CreateOrUpdate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MRSummaryDetail/Run/frmMRSummaryDetail.cs:755` |  |  |
| `api/HisMrCheckSummary/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MRSummaryList/frmMRSummaryList.cs:422` |  |  |
| `api/HisMrCheckSummary/Get` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.MRSummaryDetail/Run/frmMRSummaryDetail.cs:223` |  |  |
| `api/HisNextTreaIntr/Get` | T | Mos | GetAsync | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl__InitUCNextTreatInst.cs:170` |  |  |
| `api/HisNoneMediService/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisNoneMediService/HisNoneMediService/frmHisNoneMediService.cs:1279` | `HISMOS_NONE_MEDI_SERVICE_CHANGE_LOCK` |  |
| `api/HisNoneMediService/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisNoneMediService/HisNoneMediService/frmHisNoneMediService.cs:928` | `HISMOS_NONE_MEDI_SERVICE_CREATE` |  |
| `api/HisNoneMediService/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisNoneMediService/HisNoneMediService/frmHisNoneMediService.cs:843` | `HISMOS_NONE_MEDI_SERVICE_DELETE` |  |
| `api/HisNoneMediService/Get` | K+T | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.AssignNoneMediService/AssignService/frmAssignService.cs:359` | `HISMOS_NONE_MEDI_SERVICE_GET` |  |
| `api/HisNoneMediService/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBillOther/frmTransactionBillOther.cs:370` |  |  |
| `api/HisNoneMediService/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisNoneMediService/HisNoneMediService/frmHisNoneMediService.cs:942` | `HISMOS_NONE_MEDI_SERVICE_UPDATE` |  |
| `api/HisNumOrderBlock/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisNumOrderBlock/HisNumOrderBlock/HisNumOrderBlock.cs:1117` | `HisNumOrderBlock_CHANGELOCK` |  |
| `api/HisNumOrderBlock/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisNumOrderBlock/HisNumOrderBlock/HisNumOrderBlock.cs:522` | `HisNumOrderBlock_Create` |  |
| `api/HisNumOrderBlock/CreateList` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisNumOrderBlock/HisNumOrderBlock/HisNumOrderBlock.cs:564` | `HisNumOrderBlock_CreateList` |  |
| `api/HisNumOrderBlock/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisNumOrderBlock/HisNumOrderBlock/HisNumOrderBlock.cs:1180` | `HisNumOrderBlock_DELETE` |  |
| `api/HisNumOrderBlock/Get` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisNumOrderBlock/HisNumOrderBlock/HisNumOrderBlock.cs:392` | `HisNumOrderBlock_GET` |  |
| `api/HisNumOrderBlock/GetOccupiedStatus` | T | Mos | Get | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisNumOrderBlockChooser/Run/FormHisNumOrderBlockChooser.cs:460` |  |  |
| `api/HisNumOrderBlock/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisNumOrderBlock/HisRequestUriStore.cs:29` | `HisNumOrderBlock_GETVIEW` | hằng chưa thấy dùng |
| `api/HisNumOrderBlock/Release` | T | Mos | Post | 2 | `UC/HIS.UC.ServiceRoom/UCRoomExamService__Process.cs:842` |  |  |
| `api/HisNumOrderBlock/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisNumOrderBlock/HisNumOrderBlock/HisNumOrderBlock.cs:539` | `HisNumOrderBlock_UPDATE` |  |
| `api/HisObeyContraindi/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__ValidDataForSave.cs:1018` |  |  |
| `api/HisObeyContraindi/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__Edit.cs:243` |  |  |
| `api/HisObeyContraindi/UpdateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__Save.cs:1745` |  |  |
| `api/HisOtherPaySource/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisOtherPaySource/HIS.Desktop.Plugins.HisOtherPaySource/HisOtherPaySource/frmHisOtherPaySource.cs:1012` | `MOSHIS_CASHIER_ROOM_CHANGELOCK` |  |
| `api/HisOtherPaySource/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisOtherPaySource/HIS.Desktop.Plugins.HisOtherPaySource/HisOtherPaySource/frmHisOtherPaySource.cs:822` | `MOSHIS_OTHER_PAY_SOURCE_CREATE` |  |
| `api/HisOtherPaySource/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisOtherPaySource/HIS.Desktop.Plugins.HisOtherPaySource/HisOtherPaySource/frmHisOtherPaySource.cs:744` | `MOSHIS_OTHER_PAY_SOURCE_DELETE` |  |
| `api/HisOtherPaySource/Get` | K+T | Mos | Get, GetAsync, GetRO | 10 | `HIS/Plugins/HIS.Desktop.Plugins.Bordereau/ChooseOtherPaySource/frmChooseOtherPaySource__Load.cs:54` | `MOSHIS_CASHIER_ROOM_GET` |  |
| `api/HisOtherPaySource/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisOtherPaySource/HIS.Desktop.Plugins.HisOtherPaySource/HisRequestUriStore.cs:32` | `MOSHIS_CASHIER_ROOM_GETVIEW` | hằng chưa thấy dùng |
| `api/HisOtherPaySource/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisOtherPaySource/HIS.Desktop.Plugins.HisOtherPaySource/HisOtherPaySource/frmHisOtherPaySource.cs:832` | `MOSHIS_OTHER_PAY_SOURCE_UPDATE` |  |
| `api/HisOtherServiceType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisOtherServiceType/HisOtherServiceType/frmHisOtherServiceType.cs:722` | `MOSHIS_OTHER_SERVICE_TYPE_CHANGE_LOCK` |  |
| `api/HisOtherServiceType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisOtherServiceType/HisOtherServiceType/frmHisOtherServiceType.cs:908` | `MOSHIS_OTHER_SERVICE_TYPE_CREATE` |  |
| `api/HisOtherServiceType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisOtherServiceType/HisOtherServiceType/frmHisOtherServiceType.cs:805` | `MOSHIS_OTHER_SERVICE_TYPE_DELETE` |  |
| `api/HisOtherServiceType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisOtherServiceType/HisOtherServiceType/frmHisOtherServiceType.cs:921` | `MOSHIS_OTHER_SERVICE_TYPE_UPDATE` |  |
| `api/HisOweType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisOweType/frmHisOweType.cs:414` | `HIS_OWE_TYPE_CHANGELOCK` |  |
| `api/HisOweType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisOweType/frmHisOweType.cs:128` | `HIS_OWE_TYPE_CREATE` |  |
| `api/HisOweType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisOweType/frmHisOweType.cs:480` | `HIS_OWE_TYPE_DELETE` |  |
| `api/HisOweType/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisOweType/HisRequestUriStore.cs:28` | `HIS_OWE_TYPE_GET_VIEW` | hằng chưa thấy dùng |
| `api/HisOweType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisOweType/frmHisOweType.cs:139` | `HIS_OWE_TYPE_UPDATE` |  |
| `api/HisPaanLiquid/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPaanLiquid/HIS.Desktop.Plugins.HisPaanLiquid/HisPaanLiquid/frmHisPaanLiquid.cs:765` | `MOSHIS_PAAN_LIQUID_CREATE` |  |
| `api/HisPaanLiquid/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPaanLiquid/HIS.Desktop.Plugins.HisPaanLiquid/HisPaanLiquid/frmHisPaanLiquid.cs:685` | `MOSHIS_PAAN_LIQUID_DELETE` |  |
| `api/HisPaanLiquid/Get` | K | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisPaanLiquid/HIS.Desktop.Plugins.HisPaanLiquid/HisPaanLiquid/frmHisPaanLiquid.cs:308` | `MOSHIS_PAAN_LIQUID_GET` |  |
| `api/HisPaanLiquid/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPaanLiquid/HIS.Desktop.Plugins.HisPaanLiquid/HisPaanLiquid/frmHisPaanLiquid.cs:778` | `MOSHIS_PAAN_LIQUID_UPDATE` |  |
| `api/HisPaanPosition/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPaanPosition/HIS.Desktop.Plugins.HisPaanPosition/HisPaanPosition/frmHisPaanPosition.cs:772` | `MOSHIS_PAAN_POSITION_CREATE` |  |
| `api/HisPaanPosition/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPaanPosition/HIS.Desktop.Plugins.HisPaanPosition/HisPaanPosition/frmHisPaanPosition.cs:692` | `MOSHIS_PAAN_POSITION_DELETE` |  |
| `api/HisPaanPosition/Get` | K | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisPaanPosition/HIS.Desktop.Plugins.HisPaanPosition/HisPaanPosition/frmHisPaanPosition.cs:315` | `MOSHIS_PAAN_POSITION_GET` |  |
| `api/HisPaanPosition/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPaanPosition/HIS.Desktop.Plugins.HisPaanPosition/HisPaanPosition/frmHisPaanPosition.cs:783` | `MOSHIS_PAAN_POSITION_UPDATE` |  |
| `api/HisPaanServiceType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSerPaanSerType/HisSerPaanSerType/frmHisSerPaanSerType.cs:702` | `MOSHIS_PAAN_CHANGE_LOCK` |  |
| `api/HisPaanServiceType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSerPaanSerType/HisSerPaanSerType/frmHisSerPaanSerType.cs:880` | `MOSHIS_PAAN_CREATE` |  |
| `api/HisPaanServiceType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSerPaanSerType/HisSerPaanSerType/frmHisSerPaanSerType.cs:779` | `MOSHIS_PAAN_DELETE` |  |
| `api/HisPaanServiceType/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSerPaanSerType/HisSerPaanSerType/frmHisSerPaanSerType.cs:401` | `MOSHIS_PAAN_GET` |  |
| `api/HisPaanServiceType/GetView` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSerPaanSerType/HisSerPaanSerType/frmHisSerPaanSerType.cs:1501` | `MOSHIS_PAAN_GETVIEW` |  |
| `api/HisPaanServiceType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSerPaanSerType/HisSerPaanSerType/frmHisSerPaanSerType.cs:892` | `MOSHIS_PAAN_UPDATE` |  |
| `api/HisPackage/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPricePolicy/HisPackage/frmHisPackage.cs:1152` | `MOSHIS_PACKAGE_CHANGE_LOCK` |  |
| `api/HisPackage/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPricePolicy/HisPackage/frmHisPackage.cs:838` | `MOSHIS_PACKAGE_CREATE` |  |
| `api/HisPackage/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPricePolicy/HisPackage/frmHisPackage.cs:757` | `MOSHIS_PACKAGE_DELETE` |  |
| `api/HisPackage/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPricePolicy/HisPackage/frmHisPackage.cs:848` | `MOSHIS_PACKAGE_UPDATE` |  |
| `api/HisPackage/UpdateDetail` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPricePolicy/HisPackage/frmAssign.cs:358` |  |  |
| `api/HisPackageDetail/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPricePolicy/HisPackage/frmAssign.cs:158` |  |  |
| `api/HisPackageDetail/GetView` | T | Mos | GetAsync | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignService/AssignService/frmAssignService__InitCombo.cs:1223` |  |  |
| `api/HisPackageService/Get` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PatientPackageRegister/frmPatientPackageRegister.cs:1999` |  | chỉ có trong dòng chú thích |
| `api/HisPackingType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPackingType/HIS.Desktop.Plugins.HisPackingType/HisPackingType/frmHisPackingType.cs:1007` | `MOSHIS_PACKING_TYPE_CHANGE_LOCK` |  |
| `api/HisPackingType/Create` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisPackingType/HIS.Desktop.Plugins.HisPackingType/HisPackingType/frmHisPackingType.cs:709` | `MOSHIS_PACKING_TYPE_CREATE` |  |
| `api/HisPackingType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPackingType/HIS.Desktop.Plugins.HisPackingType/HisPackingType/frmHisPackingType.cs:630` | `MOSHIS_PACKING_TYPE_DELETE` |  |
| `api/HisPackingType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPackingType/HIS.Desktop.Plugins.HisPackingType/HisPackingType/frmHisPackingType.cs:721` | `MOSHIS_PACKING_TYPE_UPDATE` |  |
| `api/HisPatient/Create` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.PatientInfo/frmPatientInfo__Event.cs:93` | `HIS_PATIENT_CREATE` |  |
| `api/HisPatient/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Patient/UCListPatient.cs:1450` |  |  |
| `api/HisPatient/Follow` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Patient/UCListPatient.cs:2072` |  |  |
| `api/HisPatient/GetAdvance` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PatientUpdateCard/frmPatientUpdateCard.cs:482` |  | chỉ có trong dòng chú thích |
| `api/HisPatient/GetCardBalance` | K+T | Mos | Get, GetAsync | 8 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed.cs:896` | `HIS_PATIENT__GET_CARD_BALANCE` |  |
| `api/HisPatient/GetCardBalanceBySpecified` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DepositService/DepositService/frmDepositService.cs:4252` |  |  |
| `api/HisPatient/GetInformationForKiosk` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterExamKiosk/frmWaiting2.cs:978` |  |  |
| `api/HisPatient/GetPreviousPrescription` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl.cs:5118` |  |  |
| `api/HisPatient/GetPreviousPrescriptionDetail` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl.cs:4707` |  |  |
| `api/HisPatient/GetPreviousWarning` | K+T | Mos | Get | 7 | `HIS/Plugins/HIS.Desktop.Plugins.PatientInfo/frmPatientChoice.cs:169` | `HIS_PATIENT_GETSPREVIOUSWARNING` |  |
| `api/HisPatient/GetSdoAdvance` | K+T | Mos | Get, GetAsync | 41 | `HIS/Plugins/EMR.Desktop.Plugins.EmrPatientCertificateRegister/frmEmrPatientCertificateRegister.cs:797` | `HIS_PATIENT_GETSDOADVANCE` |  |
| `api/HisPatient/getView` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/Run/UCBedRoomPartial__Pluss__Popup.cs:1009` |  | khác hoa thường với `api/HisPatient/GetView` trong kho chung |
| `api/HisPatient/GetView1` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDeclaration/ContactDeclaration/frmContactDeclaration.cs:500` |  |  |
| `api/HisPatient/Recognition` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterV2/RunV3/UCRegister__UCImageInfo.cs:98` |  |  |
| `api/HisPatient/RegisterVitaminA` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterV3/RunV3/UCRegister__Save.cs:209` |  |  |
| `api/HisPatient/TakePersonCode` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Patient/UCListPatient.cs:1715` |  |  |
| `api/HisPatient/Unfollow` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Patient/UCListPatient.cs:2108` |  |  |
| `api/HisPatient/UpdateCard` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PatientUpdate/frmPatientUpdate.cs:3336` |  |  |
| `api/HisPatient/UpdateClassify` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.UpdatePatientClassify/frmUpdatePatientClassify.cs:166` |  |  |
| `api/HisPatient/UpdatePersonCode` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Patient/UCListPatient.cs:1888` |  | chỉ có trong dòng chú thích |
| `api/HisPatient/UpdateSdo` | T | Mos | Post | 12 | `HIS/Plugins/HIS.Desktop.Plugins.CallPatientTypeAlter/frmPatientTypeAlter.cs:1530` |  |  |
| `api/HisPatientBankAccount/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientBankAccount/HisRequestUriStore.cs:17` | `CHANGELOCK` | hằng chưa thấy dùng |
| `api/HisPatientBankAccount/CheckBankAccount` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.RefundByTransfer/FormRefundByTransfer.cs:572` | `CheckBank` |  |
| `api/HisPatientBankAccount/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientBankAccount/HisPatientBankAccount/frmHisPatientBankAccount.cs:380` | `CREATE` |  |
| `api/HisPatientBankAccount/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientBankAccount/HisPatientBankAccount/frmHisPatientBankAccount.cs:1114` | `DELETE` |  |
| `api/HisPatientBankAccount/Get` | K+T | Mos | Get | 6 | `HIS/Plugins/HIS.Desktop.Plugins.RefundByTransfer/FormRefundByTransfer.cs:189` | `GET` |  |
| `api/HisPatientBankAccount/GetView` | K | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientBankAccount/HisPatientBankAccount/frmHisPatientBankAccount.cs:315` | `GETVIEW` |  |
| `api/HisPatientBankAccount/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientBankAccount/HisPatientBankAccount/frmHisPatientBankAccount.cs:396` | `UPDATE` |  |
| `api/HisPatientCase/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientCase/HIS.Desktop.Plugins.HisPatientCase/HisPatientCase/frmHisPatientCase.cs:1205` |  |  |
| `api/HisPatientCase/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientCase/HIS.Desktop.Plugins.HisPatientCase/HisPatientCase/frmHisPatientCase.cs:770` | `MOSHIS_PATIENT_CASE_CREATE` |  |
| `api/HisPatientCase/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientCase/HIS.Desktop.Plugins.HisPatientCase/HisPatientCase/frmHisPatientCase.cs:689` | `MOSHIS_PATIENT_CASE_DELETE` |  |
| `api/HisPatientCase/Get` | K+T | Mos | Get, GetAsync, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl__Combo.cs:86` | `MOSHIS_PATIENT_CASE_GET` |  |
| `api/HisPatientCase/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientCase/HIS.Desktop.Plugins.HisPatientCase/HisPatientCase/frmHisPatientCase.cs:783` | `MOSHIS_PATIENT_CASE_UPDATE` |  |
| `api/HisPatientClassify/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientClassify/HisPatientClassify/frmHisPatientClassify.cs:1383` | `HIS_PATIENT_CLASSIFY_CHANGE_LOCK` |  |
| `api/HisPatientClassify/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientClassify/HisPatientClassify/frmHisPatientClassify.cs:660` | `HIS_PATIENT_CLASSIFY_CREATE` |  |
| `api/HisPatientClassify/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientClassify/HisPatientClassify/frmHisPatientClassify.cs:1496` | `HIS_PATIENT_CLASSIFY_DELETE` |  |
| `api/HisPatientClassify/Get` | K+T | Mos | Get, GetAsync, GetRO | 11 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:634` | `HIS_PATIENT_CLASSIFY_GET` |  |
| `api/HisPatientClassify/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientClassify/HisPatientClassify/frmHisPatientClassify.cs:670` | `HIS_PATIENT_CLASSIFY_UPDATE` |  |
| `api/HisPatientHouseHold/GetView` | K | — | — | 4 | `HIS/Plugins/HIS.Desktop.Plugins.Register/RequestUriStore.cs:35` | `HIS_PATIENT_HOUSE_HOLD_GET` | hằng chưa thấy dùng |
| `api/HisPatientPackage/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientPackage/UcHisPatientPackage___Process.cs:367` | `MOSHIS_HIS_PATIENT_PACKAGE_CHANGE_LOCK` |  |
| `api/HisPatientPackage/CreateSdo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PatientPackageRegister/frmPatientPackageRegister.cs:2472` |  |  |
| `api/HisPatientPackage/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientPackage/UcHisPatientPackage___Process.cs:304` | `MOSHIS_HIS_PATIENT_PACKAGE_DELETE` |  |
| `api/HisPatientPackage/Get` | K+T | Mos | Get | 8 | `HIS/Plugins/HIS.Desktop.Plugins.PatientPackageRegister/frmPatientPackageRegister.cs:1716` | `HIS_PATIENT_PACKAGE_GET` (+2) |  |
| `api/HisPatientPackage/GetView` | K | Mos | GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientPackage/UcHisPatientPackage___Grid.cs:86` | `HIS_PATIENT_PACKAGE__GETVIEW` (+1) |  |
| `api/HisPatientPackage/UpdateSdo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PatientPackageRegister/frmPatientPackageRegister.cs:2458` |  |  |
| `api/HisPatientPackageDt/Get` | K+T | Mos | Get | 5 | `HIS/Plugins/HIS.Desktop.Plugins.PatientPackageRegister/frmPatientPackageRegister.cs:2334` | `HIS_PATIENT_PACKAGE_DT__GET` (+1) |  |
| `api/HisPatientPackageDT/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBillOther/frmTransactionBillOther.cs:3465` |  |  |
| `api/HisPatientPackageDt/GetView` | K+T | Mos | Get | 6 | `HIS/Plugins/HIS.Desktop.Plugins.PatientPackageRegister/frmPatientPackageRegister.cs:1594` | `HIS_PATIENT_PACKAGE_DT_GETVIEW` (+2) |  |
| `api/HisPatientProgram/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientProgram/HisPatientProgram/frmHisPatientProgram.cs:1153` | `MOSHIS_PATIENT_PROGRAM_CHANGE_LOCK` |  |
| `api/HisPatientProgram/Create` | K | Mos | Post | 7 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientProgram/HisPatientProgram/frmHisPatientProgram.cs:853` | `HIS_PATIEN_PROGRAM_CREATE` (+1) |  |
| `api/HisPatientProgram/Delete` | K | Mos | Post | 7 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientProgram/HisPatientProgram/frmHisPatientProgram.cs:768` | `HIS_PATIEN_PROGRAM_DELETE` (+1) |  |
| `api/HisPatientProgram/Get` | K+T | Mos | Get | 8 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl.cs:2623` | `MOSHIS_PATIENT_PROGRAM_GET` |  |
| `api/HisPatientProgram/GetView` | K | Mos | Get, GetRO | 10 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientProgram/HisPatientProgram/frmHisPatientProgram.cs:371` | `HIS_PATIEN_PROGRAM_GET_VIEW` (+1) |  |
| `api/HisPatientProgram/GetViewByCode` | K | Mos | Get | 8 | `HIS/Plugins/HIS.Desktop.Plugins.Register/Run/UCRegister.cs:921` | `HIS_PATIEN_PROGRAM_GET` |  |
| `api/HisPatientProgram/Update` | K | Mos | Post | 7 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientProgram/HisPatientProgram/frmHisPatientProgram.cs:863` | `HIS_PATIEN_PROGRAM_UPDATE` (+1) |  |
| `api/HisPatientType/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientType/HIS.Desktop.Plugins.HisPatientType/HisPatientType/frmHisPatientType.cs:1904` |  |  |
| `api/HisPatientType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientType/HIS.Desktop.Plugins.HisPatientType/HisPatientType/frmHisPatientType.cs:1252` | `MOSHIS_PATIENT_TYPE_CREATE` |  |
| `api/HisPatientType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientType/HIS.Desktop.Plugins.HisPatientType/HisPatientType/frmHisPatientType.cs:1146` | `MOSHIS_PATIENT_TYPE_DELETE` |  |
| `api/HisPatientType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientType/HIS.Desktop.Plugins.HisPatientType/HisPatientType/frmHisPatientType.cs:1266` | `MOSHIS_PATIENT_TYPE_UPDATE` |  |
| `api/HisPatientTypeAllow/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.PatientTypeAllow/PatientTypeAllowForm/PatientTypeAllowForm.cs:916` | `MOSHIS_PATIENT_TYPE_ALLOW_CHANGE_LOCK` |  |
| `api/HisPatientTypeAllow/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.PatientTypeAllow/PatientTypeAllowForm/PatientTypeAllowForm.cs:654` | `MOSHIS_PATIENT_TYPE_ALLOW_CREATE` |  |
| `api/HisPatientTypeAllow/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.PatientTypeAllow/PatientTypeAllowForm/PatientTypeAllowForm.cs:880` | `MOSHIS_PATIENT_TYPE_ALLOW_DELETE` |  |
| `api/HisPatientTypeAllow/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.PatientTypeAllow/PatientTypeAllowForm/PatientTypeAllowForm.cs:669` | `MOSHIS_PATIENT_TYPE_ALLOW_UPDATE` |  |
| `api/HisPatientTypeAlter/GetDistinct` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InsuranceExpertise/UCInsuranceExpertise__Plus__Control.cs:685` |  |  |
| `api/HisPatientTypeALter/GetView` | T | Mos | Get | 8 | `HIS/Plugins/HIS.Desktop.Plugins.DepositService/DepositService/DepositServicePrintProcess.cs:122` |  | khác hoa thường với `api/HisPatientTypeAlter/GetView` trong kho chung |
| `api/HisPatientTypeAlter/GetViewLastByTreatmentId` | T | Mos | Get | 25 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction.cs:110` |  |  |
| `api/HisPatientTypeRoom/CopyByPatientType` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PatientTypeRoom/UCPatientTypeRoom.cs:1474` |  | chỉ có trong dòng chú thích |
| `api/HisPatientTypeRoom/CopyByRoom` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PatientTypeRoom/UCPatientTypeRoom.cs:1555` |  |  |
| `api/HisPatientTypeRoom/Get` | T | Mos | Get, GetAsync | 7 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed.cs:1206` |  |  |
| `api/HisPatientTypeSub/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientTypeSub/HIS.Desktop.Plugins.HisPatientTypeSub/HisPatientTypeSub/frmHisPatientTypeSub.cs:1097` |  |  |
| `api/HisPatientTypeSub/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientTypeSub/HIS.Desktop.Plugins.HisPatientTypeSub/HisPatientTypeSub/frmHisPatientTypeSub.cs:790` | `MOSHIS_PATIENT_TYPE_SUB_CREATE` |  |
| `api/HisPatientTypeSub/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientTypeSub/HIS.Desktop.Plugins.HisPatientTypeSub/HisPatientTypeSub/frmHisPatientTypeSub.cs:706` | `MOSHIS_PATIENT_TYPE_SUB_DELETE` |  |
| `api/HisPatientTypeSub/GetView` | K | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientTypeSub/HIS.Desktop.Plugins.HisPatientTypeSub/HisPatientTypeSub/frmHisPatientTypeSub.cs:328` | `MOSHIS_PATIENT_TYPE_SUB_GET` |  |
| `api/HisPatientTypeSub/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatientTypeSub/HIS.Desktop.Plugins.HisPatientTypeSub/HisPatientTypeSub/frmHisPatientTypeSub.cs:801` | `MOSHIS_PATIENT_TYPE_SUB_UPDATE` |  |
| `api/HisPatyAlterBhyt/Get` | T | — | — | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleTransactionList/frmExpMestSaleTransactionList__Plus_Print.cs:2211` |  | chỉ có trong dòng chú thích |
| `api/HisPatyAlterBhyt/GetView` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoomPartialKXN/UCExecuteRoomPartialKXN.cs:1108` |  |  |
| `api/HisPayForm/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPayForm/HIS.Desktop.Plugins.HisPayForm/HisPayForm/HisPayForm.cs:852` |  |  |
| `api/HisPayForm/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPayForm/HIS.Desktop.Plugins.HisPayForm/HisPayForm/HisPayForm.cs:1039` |  |  |
| `api/HisPayFormBankFee/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPayFormBankFee/HisPayFormBankFee/frmHisPayFormBankFee.cs:681` | `HIS_PAY_FORM_BANK_FEE_CHANGE_LOCK` |  |
| `api/HisPayFormBankFee/Create` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPayFormBankFee/HisPayFormBankFee/frmHisPayFormBankFee.cs:574` | `HIS_PAY_FORM_BANK_FEE_CREATE` |  |
| `api/HisPayFormBankFee/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPayFormBankFee/HisPayFormBankFee/frmHisPayFormBankFee.cs:1051` | `HIS_PAY_FORM_BANK_FEE_DELETE` |  |
| `api/HisPayFormBankFee/Get` | K+T | Mos | Get | 3 | `UC/HIS.UC.TransactionPayformGrid/UCTransactionPayformGrid.cs:203` | `HIS_PAY_FORM_BANK_FEE_GET` |  |
| `api/HisPayFormBankFee/Update` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPayFormBankFee/HisPayFormBankFee/frmHisPayFormBankFee.cs:573` | `HIS_PAY_FORM_BANK_FEE_UPDATE` |  |
| `api/HisPeriodDriverDity/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EnterKskInfomantionVer2/Run/frmEnterKskInfomantionVer2___PrintMPS.cs:397` |  |  |
| `api/HisPermission/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPermissionCancelTrans/frmHisPermissionCancelTrans.cs:533` |  |  |
| `api/HisPermission/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPermissionCancelTrans/frmHisPermissionCancelTrans.cs:687` |  |  |
| `api/HisPermission/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPermissionCancelTrans/frmHisPermissionCancelTrans.cs:595` |  |  |
| `api/HisPermission/Get` | T | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPermissionCancelTrans/frmHisPermissionCancelTrans.cs:213` |  |  |
| `api/HisPermission/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPermissionCancelTrans/frmHisPermissionCancelTrans.cs:650` |  |  |
| `api/HisPetroleum/Changelock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPetroleum/HisPetroleum/frmHisPetroleum.cs:699` |  |  |
| `api/HisPetroleum/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPetroleum/HisPetroleum/frmHisPetroleum.cs:495` |  |  |
| `api/HisPetroleum/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPetroleum/HisPetroleum/frmHisPetroleum.cs:767` |  |  |
| `api/HisPetroleum/Get` | T | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPetroleum/HisPetroleum/frmHisPetroleum.cs:252` |  |  |
| `api/HisPetroleum/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPetroleum/HisPetroleum/frmHisPetroleum.cs:505` |  |  |
| `api/HisPosition/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPosition/HisPosition/frmHisPosition.Process.cs:190` | `MOS_HIS_POSITION_CHANGELOCK` |  |
| `api/HisPosition/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPosition/HisPosition/frmHisPosition.Process.cs:61` | `MOS_HIS_POSITION_CREATE` |  |
| `api/HisPosition/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPosition/HisPosition/frmHisPosition.Process.cs:158` | `MOS_HIS_POSITION_DELETE` |  |
| `api/HisPosition/Get` | K+T | Mos | Get, GetAsync, GetRO | 6 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:534` | `MOS_HIS_POSITION_GET` |  |
| `api/HisPosition/GetView` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPosition/HisRequestUriStore.cs:32` | `MOS_HIS_POSITION_GETVIEW` | hằng chưa thấy dùng |
| `api/HisPosition/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPosition/HisPosition/frmHisPosition.Process.cs:71` | `MOS_HIS_POSITION_UPDATE` |  |
| `api/HisPreparationsBlood/Changelock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPreparationsBlood/PreparationsBlood/frmPreparationsBloods.cs:694` |  |  |
| `api/HisPreparationsBlood/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPreparationsBlood/PreparationsBlood/frmPreparationsBloods.cs:490` |  |  |
| `api/HisPreparationsBlood/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPreparationsBlood/PreparationsBlood/frmPreparationsBloods.cs:765` |  |  |
| `api/HisPreparationsBlood/Get` | T | Mos | Get, GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPreparationsBlood/PreparationsBlood/frmPreparationsBloods.cs:251` |  |  |
| `api/HisPreparationsBlood/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPreparationsBlood/PreparationsBlood/frmPreparationsBloods.cs:500` |  |  |
| `api/HisPrepare/Approve` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPrepareApprove/frmHisPrepareApprove.cs:594` |  |  |
| `api/HisPrepare/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Prepare/frmPrepare__Load.cs:67` |  |  |
| `api/HisPrepare/GetView` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisPrepareApprove/frmHisPrepareApprove.cs:137` |  |  |
| `api/HisPrepareMaty/GetView` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisPrepareApprove/frmHisPrepareApprove.cs:190` |  |  |
| `api/HisPrepareMety/GetView` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisPrepareApprove/frmHisPrepareApprove.cs:174` |  |  |
| `api/HisPrescription/GetView2` | K | — | — | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/RequestUriStore.cs:48` | `HIS_PRESCRIPTION_GETVIEW_2` | hằng chưa thấy dùng |
| `api/HisPrescription/GetWithDetail` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalExportPrescription/RequestUriStore.cs:28` | `HIS_PRESCRIPTION_GET_WITH_DETAIL` | hằng chưa thấy dùng |
| `api/HisPrescription/Update` | K | — | — | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/RequestUriStore.cs:59` | `HIS_PRESCRIPTION_UPDATELIST` | hằng chưa thấy dùng |
| `api/HisPriorityType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPriorityType/HisPriorityType/frmHisPriorityType.cs:1150` | `MOSHIS_PRIORITY_TYPE_CHANGE_LOCK` |  |
| `api/HisPriorityType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPriorityType/HisPriorityType/frmHisPriorityType.cs:801` | `MOSHIS_PRIORITY_TYPE_CREATE` |  |
| `api/HisPriorityType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPriorityType/HisPriorityType/frmHisPriorityType.cs:723` | `MOSHIS_PRIORITY_TYPE_DELETE` |  |
| `api/HisPriorityType/Get` | K+T | Mos | Get, GetAsync, GetRO | 3 | `UC/HIS.UC.UCOtherServiceReqInfo/UCOtherServiceReqInfo.cs:486` | `MOSHIS_PRIORITY_TYPE_GET` |  |
| `api/HisPriorityType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPriorityType/HisPriorityType/frmHisPriorityType.cs:817` | `MOSHIS_PRIORITY_TYPE_UPDATE` |  |
| `api/HisProcessingMethod/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisProcessing/HisProcessing/frmHisProcessing.cs:1028` | `MOSHIS_PROCESSING_METHOD_CHANGE_LOCK` |  |
| `api/HisProcessingMethod/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisProcessing/HisProcessing/frmHisProcessing.cs:778` | `MOSHIS_PROCESSING_METHOD_CREATE` |  |
| `api/HisProcessingMethod/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisProcessing/HisProcessing/frmHisProcessing.cs:697` | `MOSHIS_PROCESSING_METHOD_DELETE` |  |
| `api/HisProcessingMethod/Get` | K | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisProcessing/HisProcessing/frmHisProcessing.cs:286` | `MOSHIS_PROCESSING_METHOD_GET` |  |
| `api/HisProcessingMethod/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisProcessing/HisProcessing/frmHisProcessing.cs:788` | `MOSHIS_PROCESSING_METHOD_UPDATE` |  |
| `api/HisProductInfo/Create` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisProductInfo/HisProductInfo.cs:206` |  |  |
| `api/HisProductInfo/Delete` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisProductInfo/HisProductInfo.cs:232` |  |  |
| `api/HisProductInfo/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisProductInfo/HisProductInfo.cs:123` |  |  |
| `api/HisProductInfo/Update` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisProductInfo/HisProductInfo.cs:189` |  |  |
| `api/HisProgram/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisProgram/HisProgram/frmHisProgram.cs:1179` | `MOSHIS_PROGRAM_CHANGE_LOCK` |  |
| `api/HisProgram/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisProgram/HisProgram/frmHisProgram.cs:927` | `MOSHIS_PROGRAM_CREATE` |  |
| `api/HisProgram/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisProgram/HisProgram/frmHisProgram.cs:846` | `MOSHIS_PROGRAM_DELETE` |  |
| `api/HisProgram/Get` | K | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisProgram/HisProgram/frmHisProgram.cs:412` | `HIS_PROGRAM_GET` (+1) |  |
| `api/HisProgram/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisProgram/HisProgram/frmHisProgram.cs:937` | `MOSHIS_PROGRAM_UPDATE` |  |
| `api/HisPtttCalendar/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalSurgery/UCApprovalSurgery.cs:1310` |  |  |
| `api/HisPtttCalendar/GetView` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalSurgery/UCApprovalSurgery__Load.cs:98` |  |  |
| `api/HisPtttCatastrophe/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttCatastrophe/HisPtttCatastrophe/frmHisPtttCatastrophe.cs:1096` | `MOSHIS_PTTT_CATASTROPHE_CHANGE_LOCK` |  |
| `api/HisPtttCatastrophe/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttCatastrophe/HisPtttCatastrophe/frmHisPtttCatastrophe.cs:801` | `MOSHIS_PTTT_CATASTROPHE_CREATE` |  |
| `api/HisPtttCatastrophe/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttCatastrophe/HisPtttCatastrophe/frmHisPtttCatastrophe.cs:720` | `MOSHIS_PTTT_CATASTROPHE_DELETE` |  |
| `api/HisPtttCatastrophe/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttCatastrophe/HisPtttCatastrophe/frmHisPtttCatastrophe.cs:811` | `MOSHIS_PTTT_CATASTROPHE_UPDATE` |  |
| `api/HisPtttCondition/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttCondition/HisPtttCondition/frmHisPtttCondition.cs:1097` | `MOSHIS_PTTT_CONDITION_CHANGE_LOCK` |  |
| `api/HisPtttCondition/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttCondition/HisPtttCondition/frmHisPtttCondition.cs:801` | `MOSHIS_PTTT_CONDITION_CREATE` |  |
| `api/HisPtttCondition/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttCondition/HisPtttCondition/frmHisPtttCondition.cs:721` | `MOSHIS_PTTT_CONDITION_DELETE` |  |
| `api/HisPtttCondition/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttCondition/HisPtttCondition/frmHisPtttCondition.cs:812` | `MOSHIS_PTTT_CONDITION_UPDATE` |  |
| `api/HisPtttGroup/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttGroup/HIS.Desktop.Plugins.HisPtttGroup/HisPtttGroup/frmHisPtttGroup.cs:184` | `MOSHIS_PTTT_GROUP_CHANGE_LOCK` |  |
| `api/HisPtttGroup/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttGroup/HIS.Desktop.Plugins.HisPtttGroup/HisPtttGroup/frmHisPtttGroup.cs:838` | `MOSHIS_PTTT_GROUP_CREATE` |  |
| `api/HisPtttGroup/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttGroup/HIS.Desktop.Plugins.HisPtttGroup/HisPtttGroup/frmHisPtttGroup.cs:746` | `MOSHIS_PTTT_GROUP_DELETE` |  |
| `api/HisPtttGroup/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttGroup/HIS.Desktop.Plugins.HisPtttGroup/HisRequestUriStore.cs:31` | `MOSHIS_PTTT_GROUP_GETVIEW` | hằng chưa thấy dùng |
| `api/HisPtttGroup/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttGroup/HIS.Desktop.Plugins.HisPtttGroup/HisPtttGroup/frmHisPtttGroup.cs:848` | `MOSHIS_PTTT_GROUP_UPDATE` |  |
| `api/HisPtttGroupBest/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.BedHistory/FormBedHistory.cs:797` |  |  |
| `api/HisPtttHighTech/Get` | T | Mos | Get, GetAsync | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisSereServPtttTemp/frmSereServPtttTemp.cs:458` |  |  |
| `api/HisPtttMethod/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttMethod/HIS.Desktop.Plugins.HisPtttMethod/HisPtttMethod/frmHisPtttMethod.cs:1156` |  |  |
| `api/HisPtttMethod/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttMethod/HIS.Desktop.Plugins.HisPtttMethod/HisPtttMethod/frmHisPtttMethod.cs:847` | `MOSHIS_PTTT_METHOD_CREATE` |  |
| `api/HisPtttMethod/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportPtttMethod/FormLoad/frmPtttMethod.cs:415` |  |  |
| `api/HisPtttMethod/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttMethod/HIS.Desktop.Plugins.HisPtttMethod/HisPtttMethod/frmHisPtttMethod.cs:768` | `MOSHIS_PTTT_METHOD_DELETE` |  |
| `api/HisPtttMethod/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttMethod/HIS.Desktop.Plugins.HisPtttMethod/HisPtttMethod/frmHisPtttMethod.cs:857` | `MOSHIS_PTTT_METHOD_UPDATE` |  |
| `api/HisPtttPriority/Get` | T | Mos | Get, GetAsync | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisSereServPtttTemp/frmSereServPtttTemp.cs:444` |  |  |
| `api/HisPtttTable/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttTable/HisPtttTable/frmHisPtttTable.cs:584` | `HisPtttTable_ChangeLock` |  |
| `api/HisPtttTable/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttTable/HisPtttTable/frmHisPtttTable.cs:284` | `HisPtttTable_Create` |  |
| `api/HisPtttTable/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportPtttTable/frmHisImportPtttTable.cs:403` |  |  |
| `api/HisPtttTable/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttTable/HisPtttTable/frmHisPtttTable.cs:637` | `HisPtttTable_Delete` |  |
| `api/HisPtttTable/Get` | T | Mos | Get, GetAsync | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportPtttTable/frmHisImportPtttTable.cs:430` |  |  |
| `api/HisPtttTable/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttTable/HisPtttTable/frmHisPtttTable.cs:191` | `HisPtttTable_Get` |  |
| `api/HisPtttTable/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPtttTable/HisPtttTable/frmHisPtttTable.cs:299` | `HisPtttTable_Update` |  |
| `api/HisQcNormation/CreateSdo` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisQcNormation/HisQcNormation/frmHisQcNormation.cs:641` | `HIS_QC_NORMATION_CREATE_SDO` |  |
| `api/HisQcNormation/Get` | K+T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestLaboratory/HisExpMestLaboratory/FormLaboratory.cs:487` | `HIS_QC_NORMATION_GET` |  |
| `api/HisQcType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisQcType/HisQcType/frmHisQcType.cs:707` | `HIS_QC_TYPE_CHANGELOCK` |  |
| `api/HisQcType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisQcType/HisQcType/frmHisQcType.cs:306` | `HIS_QC_TYPE_CREATE` |  |
| `api/HisQcType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisQcType/HisQcType/frmHisQcType.cs:679` | `HIS_QC_TYPE_DELETE` |  |
| `api/HisQcType/Get` | K | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisQcNormation/HisQcNormation/frmHisQcNormation.cs:208` | `HIS_QC_TYPE_GET` |  |
| `api/HisQcType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisQcType/HisQcType/frmHisQcType.cs:317` | `HIS_QC_TYPE_UPDATE` |  |
| `api/HisRationGroup/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationGroup/HIS.Desktop.Plugins.HisRationGroup/HisRationGroup/frmHisRationGroup.cs:1037` | `MOSHIS_RATION_GROUP_CHANGE_LOCK` |  |
| `api/HisRationGroup/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationGroup/HIS.Desktop.Plugins.HisRationGroup/HisRationGroup/frmHisRationGroup.cs:733` | `MOSHIS_RATION_GROUP_CREATE` |  |
| `api/HisRationGroup/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationGroup/HIS.Desktop.Plugins.HisRationGroup/HisRationGroup/frmHisRationGroup.cs:654` | `MOSHIS_RATION_GROUP_DELETE` |  |
| `api/HisRationGroup/Get` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationSum/UCHisRationSum.cs:2007` | `MOSHIS_RATION_GROUP_GET` |  |
| `api/HisRationGroup/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationGroup/HIS.Desktop.Plugins.HisRationGroup/HisRationGroup/frmHisRationGroup.cs:748` | `MOSHIS_RATION_GROUP_UPDATE` |  |
| `api/HisRationSchedule/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RationSchedule/RationSchedule/frmRationSchedule.cs:494` |  |  |
| `api/HisRationSum/Approve` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationSumList/HisRationSumList/UcHisRationSumList.cs:737` | `Ration_Sum_Approve` |  |
| `api/HisRationSum/Delete` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationSumList/HisRationSumList/UcHisRationSumList.cs:458` | `Ration_Sum_Delete` |  |
| `api/HisRationSum/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmServiceReqList.cs:5067` | `HIS_RATION_SUM_GET` |  |
| `api/HisRationSum/GetView` | K+T | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.RationSumPrint/frmRationSumPrint.cs:616` | `Ration_Sum_GetView` |  |
| `api/HisRationSum/Reject` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationSumList/HisRationSumList/UcHisRationSumList.cs:803` | `Ration_Sum_Reject` |  |
| `api/HisRationSum/Remove` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MealRationDetail/MealRationDetail/frmMealRationDetail.cs:586` | `Ration_Sum_Remove` |  |
| `api/HisRationSum/Unapprove` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationSumList/HisRationSumList/UcHisRationSumList.cs:770` | `Ration_Sum_Unapprove` |  |
| `api/HisRationSum/Unreject` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationSumList/HisRationSumList/UcHisRationSumList.cs:836` | `Ration_Sum_Unreject` |  |
| `api/HisRationTime/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationTime/HisRationTimeForm.cs:748` | `MOSHIS_HIS_RATION_TIME_GROUP_CHANGE_LOCK` |  |
| `api/HisRationTime/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationTime/HisRationTimeForm.cs:441` | `MOSHIS_HIS_RATION_TIME_CREATE` |  |
| `api/HisRationTime/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationTime/HisRationTimeForm.cs:827` | `MOSHIS_HIS_RATION_TIME_DELETE` |  |
| `api/HisRationTime/Get` | K+T | Mos | Get, GetAsync, GetRO | 11 | `HIS/Plugins/HIS.Desktop.Plugins.AssignNutrition/AssignNutrition/frmAssignNutrition.cs:288` | `MOSHIS_HIS_RATION_TIME_GET` |  |
| `api/HisRationTime/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationTime/HisRationTimeForm.cs:455` | `MOSHIS_HIS_RATION_TIME_UPDATE` |  |
| `api/HisReceptionRoom/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisReceptionRoom/HisReceptionRoom/frmHisReceptionRoom.cs:1791` | `MOSHIS_RECEPTION_ROOM_CHANGELOCK` |  |
| `api/HisReceptionRoom/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisReceptionRoom/HisReceptionRoom/frmHisReceptionRoom.cs:1385` | `MOSHIS_RECEPTION_ROOM_CREATE` |  |
| `api/HisReceptionRoom/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisReceptionRoom/HisReceptionRoom/frmHisReceptionRoom.cs:1243` | `MOSHIS_RECEPTION_ROOM_DELETE` |  |
| `api/HisReceptionRoom/Get` | K+T | Mos | Get, GetAsync | 3 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:614` | `MOSHIS_RECEPTION_ROOM_GET` |  |
| `api/HisReceptionRoom/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisReceptionRoom/HisReceptionRoom/frmHisReceptionRoom.cs:760` | `MOSHIS_RECEPTION_ROOM_GETVIEW` |  |
| `api/HisReceptionRoom/Update` | K | Mos | Post | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisReceptionRoom/HisReceptionRoom/frmHisReceptionRoom.cs:1400` | `MOSHIS_RECEPTION_ROOM_UPDATE` |  |
| `api/HisRecordInspectionImp/CreateList` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentInspectionV2/Import/frmImportRecordInspection.cs:999` | `HIS_RECORD_INSPECTION_IMP_CREATE_LIST` |  |
| `api/HisRecordInspectionImp/Get` | K | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentInspectionV2/Import/frmImportRecordInspection.cs:591` | `HIS_RECORD_INSPECTION_IMP_GET` |  |
| `api/HisRefectory/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRefectory/HIS.Desktop.Plugins.HisRefectory/HisRefectory/frmHisRefectory.cs:1179` | `MOSHIS_REFECTORY_CHANGELOCK` |  |
| `api/HisRefectory/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRefectory/HIS.Desktop.Plugins.HisRefectory/HisRefectory/frmHisRefectory.cs:887` | `MOSHIS_REFECTORY_CREATE` |  |
| `api/HisRefectory/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRefectory/HIS.Desktop.Plugins.HisRefectory/HisRefectory/frmHisRefectory.cs:797` | `MOSHIS_REFECTORY_DELETE` |  |
| `api/HisRefectory/Get` | K+T | Mos | Get | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisRationSum/UCHisRationSum.cs:370` | `MOSHIS_REFECTORY_GET` |  |
| `api/HisRefectory/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRefectory/HIS.Desktop.Plugins.HisRefectory/HisRefectory/frmHisRefectory.cs:384` | `MOSHIS_REFECTORY_GETVIEW` |  |
| `api/HisRefectory/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRefectory/HIS.Desktop.Plugins.HisRefectory/HisRefectory/frmHisRefectory.cs:901` | `MOSHIS_REFECTORY_UPDATE` |  |
| `api/HisRegimenHiv/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisRegimenHiv/RegimenHiv/frmRegimenHiv.cs:543` |  |  |
| `api/HisRegimenHiv/Get` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisRegimenHiv/RegimenHiv/frmRegimenHiv.cs:355` |  |  |
| `api/HisRegimenHiv/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisRegimenHiv/RegimenHiv/frmRegimenHiv.cs:555` |  |  |
| `api/HisRegimenTemp/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TrackingCreate/frmAttach.cs:52` |  |  |
| `api/HisRegimenTuberculosis/Changelock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisRegimenTuberclusis/RegimenTuberculosis/frmRegimenTuberculosis.cs:694` |  |  |
| `api/HisRegimenTuberculosis/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisRegimenTuberclusis/RegimenTuberculosis/frmRegimenTuberculosis.cs:490` |  |  |
| `api/HisRegimenTuberculosis/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisRegimenTuberclusis/RegimenTuberculosis/frmRegimenTuberculosis.cs:765` |  |  |
| `api/HisRegimenTuberculosis/Get` | T | Mos | Get, GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisRegimenTuberclusis/RegimenTuberculosis/frmRegimenTuberculosis.cs:251` |  |  |
| `api/HisRegimenTuberculosis/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisRegimenTuberclusis/RegimenTuberculosis/frmRegimenTuberculosis.cs:500` |  |  |
| `api/HisRegisterGate/ChangeLock` | K | Mos | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterGate/RegisterGateForm/RegisterGateForm.cs:378` | `MOSHIS_REGISTER_GATE_CHANGELOCK` |  |
| `api/HisRegisterGate/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterGate/RegisterGateForm/RegisterGateForm.cs:679` | `MOSHIS_REGISTER_GATE_CREATE` |  |
| `api/HisRegisterGate/Delete` | K | Mos | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterGate/RegisterGateForm/RegisterGateForm.cs:456` | `MOSHIS_REGISTER_GATE_DELETE` |  |
| `api/HisRegisterGate/GetCurrentNumOrder` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.GenerateRegisterOrder/frmRegisterOrderConfig.cs:219` |  |  |
| `api/HisRegisterGate/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterGate/RegisterGateForm/RegisterGateForm.cs:692` | `MOSHIS_REGISTER_GATE_UPDATE` |  |
| `api/HisRegisterGate/UpdateNumOrder` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.GenerateRegisterOrder/frmRegisterOrderConfig.cs:321` |  |  |
| `api/HisRegisterReq/CreateSdo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.GenerateRegisterOrder/frmGenerateRegisterNumOrder.cs:264` |  |  |
| `api/HisRegisterReq/CreateWithIdentity` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.GenerateRegisterOrder/frmGenerateRegisterNumOrder.cs:388` |  |  |
| `api/HisRegisterReq/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterV2/RunV3/UCRegister__CallPatient.cs:777` |  |  |
| `api/HisRegisterReq/GetView` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.GenerateRegisterOrder/frmGenerateRegisterNumOrder.cs:648` |  |  |
| `api/HisRehaServiceType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRehaServiceTypeList/HisRehaServiceTypeList/frmHisRehaServiceTypeList.cs:723` | `MOSHIS_REHA_SERVICE_TYPE_CHANGE_LOCK` |  |
| `api/HisRehaServiceType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRehaServiceTypeList/HisRehaServiceTypeList/frmHisRehaServiceTypeList.cs:909` | `MOSHIS_REHA_SERVICE_TYPE_CREATE` |  |
| `api/HisRehaServiceType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRehaServiceTypeList/HisRehaServiceTypeList/frmHisRehaServiceTypeList.cs:806` | `MOSHIS_REHA_SERVICE_TYPE_DELETE` |  |
| `api/HisRehaServiceType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRehaServiceTypeList/HisRehaServiceTypeList/frmHisRehaServiceTypeList.cs:922` | `MOSHIS_REHA_SERVICE_TYPE_UPDATE` |  |
| `api/HisRehaTrain/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RehaServiceReqExecute/RehaServiceReqExecuteControl.cs:1245` |  |  |
| `api/HisRehaTrainUnit/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRehaTrainUnit/HisRehaTrainUnit/frmHisRehaTrainUnit.cs:1095` | `MOSHIS_REHA_TRAIN_UINT_CHANGE_LOCK` |  |
| `api/HisRehaTrainUnit/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRehaTrainUnit/HisRehaTrainUnit/frmHisRehaTrainUnit.cs:801` | `MOSHIS_REHA_TRAIN_UINT_CREATE` |  |
| `api/HisRehaTrainUnit/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRehaTrainUnit/HisRehaTrainUnit/frmHisRehaTrainUnit.cs:721` | `MOSHIS_REHA_TRAIN_UINT_DELETE` |  |
| `api/HisRehaTrainUnit/Get` | K | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRehaTrainUnit/HisRehaTrainUnit/frmHisRehaTrainUnit.cs:328` | `MOSHIS_REHA_TRAIN_UINT_GET` |  |
| `api/HisRehaTrainUnit/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRehaTrainUnit/HisRehaTrainUnit/frmHisRehaTrainUnit.cs:811` | `MOSHIS_REHA_TRAIN_UINT_UPDATE` |  |
| `api/HisRepayReason/Get` | T | Mos | GetAsync | 3 | `HIS/Plugins/HIS.Desktop.Plugins.RepayService/RepayService/frmRepayService.cs:501` |  |  |
| `api/HisReportTypeCat/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisReportTypeCat/HIS.Desktop.Plugins.HisReportTypeCat/HisReportTypeCat/frmHisReportTypeCat.cs:1167` |  |  |
| `api/HisReportTypeCat/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisReportTypeCat/HIS.Desktop.Plugins.HisReportTypeCat/HisReportTypeCat/frmHisReportTypeCat.cs:798` | `MOSHIS_REPORT_TYPE_CAT_CREATE` |  |
| `api/HisReportTypeCat/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisReportTypeCat/HIS.Desktop.Plugins.HisReportTypeCat/HisReportTypeCat/frmHisReportTypeCat.cs:719` | `MOSHIS_REPORT_TYPE_CAT_DELETE` |  |
| `api/HisReportTypeCat/Get` | K+T | Mos | Get, GetRO | 6 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportServiceRetyCat/FormImportServiceRetyCat.cs:123` | `HIS_REPORT_TYPE_CAT_GET` (+1) |  |
| `api/HisReportTypeCat/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisReportTypeCat/HIS.Desktop.Plugins.HisReportTypeCat/HisReportTypeCat/frmHisReportTypeCat.cs:811` | `MOSHIS_REPORT_TYPE_CAT_UPDATE` |  |
| `api/HisRoom/Get` | K+T | Mos | Get | 11 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedRoomList/frmHisBedRoomList.cs:1001` | `HIS_ROOM_GET` (+1) |  |
| `api/HisRoom/GetCounter1View` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterExamKiosk/Popup/RegisterExamKiosk/frmRegisterExamKiosk.cs:620` |  |  |
| `api/HisRoom/GetCounterLView` | T | Mos | Get, GetAsync | 7 | `HIS/Plugins/HIS.Desktop.Plugins.AllocateExecuteRoom/UCAllocateExecuteRoom_Load.cs:481` |  |  |
| `api/HisRoom/GetCounterLView1` | T | Mos | Get, GetAsync | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed.cs:2835` |  |  |
| `api/HisRoom/GetCounterLView2` | T | Mos | Get, GetAsync | 1 | `UC/HIS.UC.UCServiceRoomInfo/ExecuteRoomGet1.cs:77` |  |  |
| `api/HisRoom/GetCounterLView3` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.CallPatientDepartmentV1/FormWaitingScreenV1.cs:140` |  |  |
| `api/HisRoom/UpdateJsonPrintId` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.FormAttachedToRoom/frmFormAttachedToRoom.cs:619` |  |  |
| `api/HisRoom/UpdateResponsibleUser` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.UpdateResponsibilityOfRoom/UpdateResponsibilityOfRoom/frmUpdateResponsibilityOfRoom.cs:386` |  |  |
| `api/HisRoomGroup/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RoomGroup/RoomGroupForm.cs:745` | `MOSHIS_ROOM_GROUP_GROUP_CHANGE_LOCK` |  |
| `api/HisRoomGroup/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RoomGroup/RoomGroupForm.cs:443` | `MOSHIS_ROOM_GROUP_CREATE` |  |
| `api/HisRoomGroup/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RoomGroup/RoomGroupForm.cs:822` | `MOSHIS_ROOM_GROUP_DELETE` |  |
| `api/HisRoomGroup/Get` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisExecuteRoom/HIS.Desktop.Plugins.HisExecuteRoom/HisExecuteRoom/frmHisExecuteRoom.cs:792` | `MOSHIS_ROOM_GROUP_GET` |  |
| `api/HisRoomGroup/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RoomGroup/RoomGroupForm.cs:459` | `MOSHIS_ROOM_GROUP_UPDATE` |  |
| `api/HisRoomTime/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRoomTime/HIS.Desktop.Plugins.HisRoomTime/HisRoomTime/frmHisRoomTime.cs:1611` | `MOSHIS_ROOM_TIME_CHANGELOCK` |  |
| `api/HisRoomTime/Create` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRoomTime/HIS.Desktop.Plugins.HisRoomTime/HisRequestUriStore.cs:28` | `MOSHIS_ROOM_TIME_CREATE` | hằng chưa thấy dùng |
| `api/HisRoomTime/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisRoomTime/HIS.Desktop.Plugins.HisRoomTime/HisRoomTime/frmHisRoomTime.cs:1262` |  |  |
| `api/HisRoomTime/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRoomTime/HIS.Desktop.Plugins.HisRoomTime/HisRoomTime/frmHisRoomTime.cs:1145` | `MOSHIS_ROOM_TIME_DELETE` |  |
| `api/HisRoomTime/Get` | K+T | Mos | Get, GetAsync | 4 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:1193` | `MOSHIS_ROOM_TIME_GET` |  |
| `api/HisRoomTime/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRoomTime/HIS.Desktop.Plugins.HisRoomTime/HisRoomTime/frmHisRoomTime.cs:635` | `MOSHIS_ROOM_TIME_GETVIEW` |  |
| `api/HisRoomTime/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisRoomTime/HIS.Desktop.Plugins.HisRoomTime/HisRoomTime/frmHisRoomTime.cs:1277` | `MOSHIS_ROOM_TIME_UPDATE` |  |
| `api/HisRoomTypeModule/CopyByModule` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RoomTypeModule/UCRoomTypeSerList_InitUC.cs:200` |  |  |
| `api/HisRoomTypeModule/CopyByRoomType` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RoomTypeModule/UCRoomTypeSerList_InitUC.cs:283` |  |  |
| `api/HisRoomView/Get` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.UpdateResponsibilityOfRoom/UpdateResponsibilityOfRoom/frmUpdateResponsibilityOfRoom.cs:202` |  | chỉ có trong dòng chú thích |
| `api/HisSaleExpMest/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleEdit/UCExpMestSaleEdit.cs:451` |  |  |
| `api/HisSaleProfitCfg/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EstablishSaleProfitCFG/HIS.Desktop.Plugins.EstablishSaleProfitCFG/EstablishSaleProfitCFG/frmEstablishSaleProfitCFG.cs:1198` | `MOSHIS_SALE_PROFIT_CFG_CHANGE_LOCK` |  |
| `api/HisSaleProfitCfg/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EstablishSaleProfitCFG/HIS.Desktop.Plugins.EstablishSaleProfitCFG/EstablishSaleProfitCFG/frmEstablishSaleProfitCFG.cs:931` | `MOSHIS_SALE_PROFIT_CFG_CREATE` |  |
| `api/HisSaleProfitCfg/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EstablishSaleProfitCFG/HIS.Desktop.Plugins.EstablishSaleProfitCFG/EstablishSaleProfitCFG/frmEstablishSaleProfitCFG.cs:805` | `MOSHIS_SALE_PROFIT_CFG_DELETE` |  |
| `api/HisSaleProfitCfg/Get` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ExportMediMatePriceList/frmExportPriceList.cs:282` | `MOSHIS_SALE_PROFIT_CFG_GET` |  |
| `api/HisSaleProfitCfg/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EstablishSaleProfitCFG/HIS.Desktop.Plugins.EstablishSaleProfitCFG/EstablishSaleProfitCFG/frmEstablishSaleProfitCFG.cs:941` | `MOSHIS_SALE_PROFIT_CFG_UPDATE` |  |
| `api/HisSampleRoom/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSampleRoom/HIS.Desktop.Plugins.HisSampleRoom/HisSampleRoom/frmHisSampleRoom.cs:1166` | `MOSHIS_SAMPLE_ROOM_CHANGELOCK` |  |
| `api/HisSampleRoom/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSampleRoom/HIS.Desktop.Plugins.HisSampleRoom/HisSampleRoom/frmHisSampleRoom.cs:885` | `MOSHIS_SAMPLE_ROOM_CREATE` |  |
| `api/HisSampleRoom/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSampleRoom/HIS.Desktop.Plugins.HisSampleRoom/HisSampleRoom/frmHisSampleRoom.cs:796` | `MOSHIS_SAMPLE_ROOM_DELETE` |  |
| `api/HisSampleRoom/Get` | K | Mos | Get, GetRO | 8 | `HIS/Plugins/HIS.Desktop.Plugins.HisAssRoomSampleRoom/UC_HisAssRoomSampleRoom.cs:336` | `HIS_SAMPLE_ROOM_GET` (+1) |  |
| `api/HisSampleRoom/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSampleRoom/HIS.Desktop.Plugins.HisSampleRoom/HisSampleRoom/frmHisSampleRoom.cs:383` | `MOSHIS_SAMPLE_ROOM_GETVIEW` |  |
| `api/HisSampleRoom/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSampleRoom/HIS.Desktop.Plugins.HisSampleRoom/HisSampleRoom/frmHisSampleRoom.cs:899` | `MOSHIS_SAMPLE_ROOM_UPDATE` |  |
| `api/HisSaroExro/CreateList` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SaroExro/HisRequestUriStore.cs:29` | `HIS_SARO_EXRO_CREATE_LIST` | hằng chưa thấy dùng |
| `api/HisSaroExro/DeleteList` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SaroExro/HisRequestUriStore.cs:30` | `HIS_SARO_EXRO_DELETE_LIST` | hằng chưa thấy dùng |
| `api/HisSaroExro/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SaroExro/UC_SaroExro.cs:603` | `HIS_SARO_EXRO_GET` |  |
| `api/HisSereNmse/Get` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmServiceReqList.cs:1724` |  |  |
| `api/HisSereServ/AcceptNoExecute` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmReason.cs:224` |  |  |
| `api/HisSereServ/AcceptNoExecuteByServiceReq` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmReason.cs:241` |  |  |
| `api/HisSereServ/CheckExecuteTimes` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/UCServiceExecute.cs:5083` |  |  |
| `api/HisSereServ/ConfirmNoExcute` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/frmMessage.cs:82` |  |  |
| `api/HisSereServ/DeleteConfirmNoExcute` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/UCServiceExecute.cs:3941` |  |  |
| `api/HisSereServ/ExamDelete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmServiceReqList.cs:7651` |  |  |
| `api/HisSereServ/GetCount` | T | Mos | GetAsync | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom___Load.cs:3721` |  |  |
| `api/HisSereServ/GetDHisSereServ2` | T | Mos | Get | 12 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalExamAnesthesia/Run/frmApprovalExamAnesthesia.cs:704` |  |  |
| `api/HisSereServ/GetExceedMinDuration` | T | Mos | Get | 15 | `HIS/Plugins/HIS.Desktop.Plugins.AppointmentService/frmAppointmentService.cs:685` |  |  |
| `api/HisSereServ/GetGpblStoreCode` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/UCServiceExecute.cs:1470` |  |  |
| `api/HisSereServ/GetRecentPttt` | T | Mos | GetAsync | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SurgServiceReqExecute/SurgServiceReqExecuteControl___Load.cs:598` |  |  |
| `api/HisSereServ/GetSereServBhytOutpatientExam` | T | Mos | Get | 7 | `HIS/Plugins/HIS.Desktop.Plugins.ChangeExamRoomProcess/ChangeExamRoomProcess/FormChangeExamRoomProcess.cs:284` |  |  |
| `api/HisSereServ/GetView1` | K+T | Mos | Get, GetAsync | 40 | `HIS/Plugins/HIS.Desktop.Plugins.AllocateExecuteRoom/UCAllocateExecuteRoom_Print.cs:305` | `HIS_SERE_SERV_GETVIEW_1` |  |
| `api/HisSereServ/GetView11` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceAdd/RequestUriStore.cs:30` | `HIS_SERE_SERV_GETVIEW_11` | hằng chưa thấy dùng |
| `api/HisSereServ/GetView12` | K+T | Mos | Get | 14 | `HIS/Plugins/HIS.Desktop.Plugins.DepositService/DepositService/frmDepositServicePlus_Print.cs:159` | `HIS_SERE_SERV_GETVIEW_12` |  |
| `api/HisSereServ/GetView13` | T | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalSurgery/UCApprovalSurgery__Load.cs:216` |  |  |
| `api/HisSereServ/GetView14` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionDebt/frmTransactionDebt.cs:420` |  |  |
| `api/HisSereServ/GetView15` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RationSumPrint/frmRationSumPrint.cs:280` |  |  |
| `api/HisSereServ/GetvIEW15` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MealRationDetail/MealRationDetail/frmMealRationDetail.cs:907` |  |  |
| `api/HisSereServ/GetView17` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__Load.cs:1310` |  |  |
| `api/HisSereServ/GetView3` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MobaExamPresCreate/frmImpMobaCreate.cs:266` |  |  |
| `api/HisSereServ/GetView5` | K+T | Mos | Get, GetAsync | 51 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction.cs:872` | `HIS_SERE_SERV_GETVIEW_5` |  |
| `api/HisSereServ/GetView8` | K+T | Mos | Get | 14 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExcuteControl__Print___Load.cs:174` | `HIS_SERE_SERV_GETVIEW_8` |  |
| `api/HisSereServ/GetViewD1` | K | — | — | 14 | `HIS/Plugins/HIS.Desktop.Plugins.AssignNoneMediService/RequestUriStore.cs:33` | `HIS_SERE_SERV_GETD_1` | hằng chưa thấy dùng |
| `api/HisSereServ/GetViewGpbl` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.PaanExecuteList/PaanExecuteList/UCPaanExecuteList.cs:314` | `HIS_SERE_SERV_GET_VIEW_GPBL` |  |
| `api/HisSereServ/SwapService` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SwapService/frmSwapService.cs:295` |  |  |
| `api/HisSereServ/UnacceptNoExecute` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmServiceReqList.cs:6716` |  |  |
| `api/HisSereServ/UnacceptNoExecuteByServiceReq` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmServiceReqList.cs:6188` |  |  |
| `api/HisSereServ/UpdateDiscountList` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Exemptions/frmExemptions.cs:800` | `HIS_SERE_SERV_UPDATE_DISCOUNT_LIST` |  |
| `api/HisSereServ/UpdateEveryPayslipInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.CallPatientTypeAlter/frmPatientTypeAlter.cs:2005` |  |  |
| `api/HisSereServ/UpdateExpend` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/Run/UCBedRoomPartial.cs:2611` |  |  |
| `api/HisSereServ/UpdateMachine` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/frmMachine.cs:121` |  |  |
| `api/HisSereServ/UpdateNoExecute` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmServiceReqList.cs:6223` |  |  |
| `api/HisSereServ/UpdateNurseExecute` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ClsIsExecutedPatient/ClsIsExecutedPatient/frmClsIsExecutedPatient.cs:934` |  |  |
| `api/HisSereServ/UpdatePayslipInfo` | T | Mos | Post | 7 | `HIS/Plugins/HIS.Desktop.Plugins.AssignServiceEdit/FormAssignServiceEdit.cs:1739` |  |  |
| `api/HisSereServBill/Get` | K+T | Mos | Get, GetAsync | 49 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction__Plus__Button.cs:872` | `HIS_SERE_SERV_BILL_GET` |  |
| `api/HisSereServBill/GetView` | T | Mos | Get | 9 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction.cs:799` |  |  |
| `api/HisSereServBill/GetView1` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction.cs:843` |  |  |
| `api/HisSereServDebt/Get` | T | Mos | Get | 7 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction.cs:900` |  |  |
| `api/HisSereServDebt/GetView` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.DebtManager/Run/UCDebtManager.cs:1090` |  |  |
| `api/HisSereServDeposit/Get` | K+T | Mos | Get, GetAsync | 34 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction__Plus__Button.cs:1062` | `HIS_SERE_SERV_DEPOSIT_GET` |  |
| `api/HisSereServDeposit/GetView` | T | Mos | Get, GetAsync | 3 | `HIS/Plugins/HIS.Desktop.Plugins.RepayService/RepayService/frmRepayService.cs:611` |  |  |
| `api/HisSereServDiscount/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Exemptions/frmExemptions__MultiDiscount.cs:475` | `HIS_SERE_SERV_DISCOUNT_DELETE` |  |
| `api/HisSereServDiscount/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Exemptions/frmExemptions__MultiDiscount.cs:67` | `HIS_SERE_SERV_DISCOUNT_GET` |  |
| `api/HisSereServExt/CheckConflict` | K+T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.SurgServiceReqExecute/SurgServiceReqExecuteControl.cs:516` | `HIS_SERE_SERV_EXT_CHECK_CONFLICT` |  |
| `api/HisSereServExt/CheckData` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/UCServiceExecute.cs:5950` |  |  |
| `api/HisSereServExt/CreateSdo` | K | ? | — | 9 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/UCServiceExecute.cs:5812` | `HIS_SERE_SERV_EXT_CREATE_SDO` |  |
| `api/HisSereServExt/CreateWithFile` | K | — | — | 5 | `HIS/Plugins/EMR.Desktop.Plugins.EmrPatientCertificateRegister/RequestUriStore.cs:13` | `HIS_SERE_SERV_EXT_CREATE` | hằng chưa thấy dùng |
| `api/HisSereServExt/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/UCServiceExecute.cs:3881` |  |  |
| `api/HisSereServExt/Get` | K+T | Mos | Get, GetAsync | 92 | `HIS/Plugins/HIS.Desktop.Plugins.AnalyzeMedicalImage/Run/frmAnalyzeImage.cs:426` | `HIS_SERE_SERV_EXT_GET` (+1) |  |
| `api/HisSereServExt/GetLinkResult` | K+T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqResultView/frmServiceReqResultView.cs:645` | `HIS_SERE_SERV_EXT_GET_LINK_RESULT` |  |
| `api/HisSereServExt/GetResult` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqResultView/frmServiceReqResultView.cs:2962` |  |  |
| `api/HisSereServExt/SetFeeAndGatherData` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SurgTreatmentList/SurgTreatmentListUC.cs:1065` |  |  |
| `api/HisSereServExt/SetInstructionNote` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TrackingCreate/frmGhiChu/frmInstructionNote.cs:151` |  |  |
| `api/HisSereServExt/SetIsFee` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SurgTreatmentList/SurgTreatmentListUC_Load.cs:639` |  |  |
| `api/HisSereServExt/SetIsGatherData` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SurgTreatmentList/SurgTreatmentListUC_Load.cs:655` |  |  |
| `api/HisSereServExt/UpdateJsonForm` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Library.FormOtherSereServ/FormOtherProcessor.cs:343` |  |  |
| `api/HisSereServExt/UpdateSdo` | K | Mos | — | 9 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/UCServiceExecute.cs:5813` | `HIS_SERE_SERV_EXT_UPDATE_SDO` |  |
| `api/HisSereServExt/UpdateWithFile` | K | — | — | 5 | `HIS/Plugins/EMR.Desktop.Plugins.EmrPatientCertificateRegister/RequestUriStore.cs:14` | `HIS_SERE_SERV_EXT_UPDATE` | hằng chưa thấy dùng |
| `api/HisSereServFile/Create` | K | Mos | Post | 6 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/frmClsInfo.cs:4525` | `HIS_SERE_SERV_FILE_CREATE` |  |
| `api/HisSereServFile/Delete` | K+T | Mos | Post | 9 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/frmAttackPdf.cs:130` | `HIS_SERE_SERV_FILE_DELETE` |  |
| `api/HisSereServFile/Update` | K+T | Mos | Post | 7 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/frmAttackPdf.cs:96` | `HIS_SERE_SERV_FILE_UPDATE` |  |
| `api/HisSereServMaty/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceReqMaty/HIS.Desktop.Plugins.HisServiceReqMaty/HisRequestUriStore.cs:28` | `MOSHIS_SERV_SERE_MATY_CREATE` | hằng chưa thấy dùng |
| `api/HisSereServMaty/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceReqMaty/HIS.Desktop.Plugins.HisServiceReqMaty/HisServiceReqMaty/frmHisServiceReqMaty.cs:835` |  |  |
| `api/HisSereServMaty/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceReqMaty/HIS.Desktop.Plugins.HisServiceReqMaty/HisServiceReqMaty/frmHisServiceReqMaty.cs:712` | `MOSHIS_SERV_SERE_MATY_DELETE` |  |
| `api/HisSereServMaty/GetView` | K | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceReqMaty/HIS.Desktop.Plugins.HisServiceReqMaty/HisServiceReqMaty/frmHisServiceReqMaty.cs:292` | `MOSHIS_SERV_SERE_MATY_GETVIEW` |  |
| `api/HisSereServMaty/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceReqMaty/HIS.Desktop.Plugins.HisServiceReqMaty/HisRequestUriStore.cs:30` | `MOSHIS_SERV_SERE_MATY_UPDATE` | hằng chưa thấy dùng |
| `api/HisSereServPttt/Get` | K+T | Mos | Get | 8 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalSurgery/UCApprovalSurgery__Load.cs:455` | `HIS_SERE_SERV_PTTT_GET` (+1) |  |
| `api/HisSereServPttt/GetView1` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BedRoomWithIn/frmBedRoomWithIn.cs:816` |  |  |
| `api/HisSereServPtttTemp/Create` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisSereServPtttTemp/frmSereServPtttTemp.cs:1470` |  |  |
| `api/HisSereServPtttTemp/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSereServPtttTemp/frmSereServPtttTemp.cs:237` |  |  |
| `api/HisSereServPtttTemp/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSereServPtttTemp/frmSereServPtttTemp.cs:1488` |  |  |
| `api/HisSereServPtus/GetView` | K | — | — | 1 | `UC/HIS.UC.FormType/RequestUriStore.cs:531` | `HIS_SERE_SERV_PTUS_GETVIEW` | hằng chưa thấy dùng |
| `api/HisSereServRation/Get` | K+T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignNutritionEdit/Run/frmAssignNutritionEdit.cs:495` | `HIS_SERE_SERV_RATION_GET` |  |
| `api/HisSereServRation/GetView` | K+T | Mos | Get, GetAsync | 12 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalExamSpecialist/Run/frmApprovalExamSpecialist_PrintToDieuTri.cs:310` | `HIS_SERE_SERV_RATION_GETVIEW` |  |
| `api/HisSereServReha/CreateSingle` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RehaServiceReqExecute/RehaServiceReqExecuteControl.cs:1159` |  |  |
| `api/HisSereServReha/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RehaServiceReqExecute/RehaServiceReqExecuteControl.cs:1111` |  |  |
| `api/HisSereServReha/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmServiceReqList__Plus__Print.cs:2086` | `HIS_SERE_SERV_REHA_GET` |  |
| `api/HisSereServSuin/GetView` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD130/UCExportXml.cs:2439` |  |  |
| `api/HisSereServTein/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.EnterKskInfomantion/frmEnterKskInfomantion.PrintProcess.cs:261` |  |  |
| `api/HisSereServTein/GetMaterialAmountByNormation` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestLaboratory/HisExpMestLaboratory/FormLaboratory.cs:540` |  |  |
| `api/HisSereServTein/GetView1` | T | Mos | Get, GetAsync | 6 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionKidney/AssignPrescription/frmAssignPrescription.cs:635` |  |  |
| `api/HisSereServTemp/GetDynamic` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SereServTemplate/FormSereServTemplate.cs:1764` |  |  |
| `api/HisService/ChangeLock` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisService/HisService/frmHisService.cs:1075` | `MOSHIS_SERVICE_CHANGE_LOCK` |  |
| `api/HisService/Create` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisService/HisService/frmHisService.cs:1333` | `MOSHIS_SERVICE_CREATE` |  |
| `api/HisService/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportService/FormLoad/frmService.cs:876` |  |  |
| `api/HisService/Delete` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisService/HisService/frmHisService.cs:1160` | `MOSHIS_SERVICE_DELETE` |  |
| `api/HisService/Getview` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceFollow/HIS.Desktop.Plugins.HisServiceFollow/HisServiceFollow/frmHisServiceFollow.cs:1424` |  | chỉ có trong dòng chú thích; khác hoa thường với `api/HisService/GetView` trong kho chung |
| `api/HisService/UpdateSdo` | K+T | Mos | Post | 5 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineTypeCreate/MedicineTypeCreate/frmMedicineTypeCreate.cs:4501` | `MOSHIS_SERVICE_UPDATE` |  |
| `api/HisServiceChangeReq/Approve` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceChangeReqList/HisServiceChangeReqList/frmHisServiceChangeReqList.cs:572` |  |  |
| `api/HisServiceChangeReq/CashierApprove` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceChangeReqList/ApprovalCashier/FormApprovalCashier.cs:1011` |  |  |
| `api/HisServiceChangeReq/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceChangeReqList/HisRequestUriStore.cs:33` | `HIS_SERVICE_CHANGE_REQ_CHANGELOCK` | hằng chưa thấy dùng |
| `api/HisServiceChangeReq/Create` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/ReqChangeService/SwapService.cs:380` | `HIS_SERVICE_CHANGE_REQ_CREATE` |  |
| `api/HisServiceChangeReq/Delete` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceChangeReqList/HisServiceChangeReqList/frmHisServiceChangeReqList.cs:541` | `HIS_SERVICE_CHANGE_REQ_DELETE` |  |
| `api/HisServiceChangeReq/Get` | K+T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/ReqChangeService/SwapService.cs:173` | `HIS_SERVICE_CHANGE_REQ_GET` |  |
| `api/HisServiceChangeReq/GetView` | K+T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/ReqChangeService/SwapService.cs:1535` | `HIS_SERVICE_CHANGE_REQ_GETVIEW` |  |
| `api/HisServiceChangeReq/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceChangeReqList/HisRequestUriStore.cs:28` | `HIS_SERVICE_CHANGE_REQ_UPDATE` | hằng chưa thấy dùng |
| `api/HisServiceCondition/ChangeLock` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceCondition/HisServiceCondition/frmHisServiceCondition.cs:1108` | `HIS_SERVICE_CONDITION_CHANGELOCK` (+1) |  |
| `api/HisServiceCondition/Create` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceCondition/HisServiceCondition/frmHisServiceCondition.cs:732` | `HIS_SERVICE_CONDITION_IMPORT_CREATE` (+1) |  |
| `api/HisServiceCondition/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceConditionImport/HisServiceConditionImport/frmHisServiceConditionImport.cs:464` |  |  |
| `api/HisServiceCondition/Delete` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceCondition/HisServiceCondition/frmHisServiceCondition.cs:898` | `HIS_SERVICE_CONDITION_IMPORT_DELETE` (+1) |  |
| `api/HisServiceCondition/Get` | K+T | Mos | Get, GetAsync, GetRO | 6 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:594` | `HIS_SERVICE_CONDITION_GET` (+2) |  |
| `api/HisServiceCondition/Update` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceCondition/HisServiceCondition/frmHisServiceCondition.cs:742` | `HIS_SERVICE_CONDITION_IMPORT_UPDATE` (+1) |  |
| `api/HisServiceConsult/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceConsult/frmHisServiceConsult.cs:622` | `MOSHIS_HIS_SERVICE_CONSULT_CREATE` |  |
| `api/HisServiceConsult/GetByTreatment` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceConsult/frmHisServiceConsult.cs:300` | `MOSHIS_HIS_SERVICE_CONSULT_GETBYTREATMENT` |  |
| `api/HisServiceConsult/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceConsult/frmHisServiceConsult.cs:675` | `MOSHIS_HIS_SERVICE_CONSULT_UPDATE` |  |
| `api/HisServiceExclusive/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckServiceExclusive/HisRequestUriStore.cs:32` | `MOSHIS_SERVICE_EXCLUSIVE_CHANGE_LOCK` | hằng chưa thấy dùng |
| `api/HisServiceExclusive/CreateList` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckServiceExclusive/HisRequestUriStore.cs:27` | `MOSHIS_SERVICE_EXCLUSIVE_CREATE_LIST` | hằng chưa thấy dùng |
| `api/HisServiceExclusive/DeleteList` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckServiceExclusive/HisRequestUriStore.cs:29` | `MOSHIS_SERVICE_EXCLUSIVE_DELETE_LIST` | hằng chưa thấy dùng |
| `api/HisServiceExclusive/Get` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckServiceExclusive/HisRequestUriStore.cs:25` | `MOSHIS_SERVICE_EXCLUSIVE_GET` | hằng chưa thấy dùng |
| `api/HisServiceExclusive/GetView` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckServiceExclusive/ServiceExclusiveDataWorker.cs:79` | `MOSHIS_SERVICE_EXCLUSIVE_GET_VIEW` |  |
| `api/HisServiceExclusive/UpdateList` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckServiceExclusive/HisRequestUriStore.cs:28` | `MOSHIS_SERVICE_EXCLUSIVE_UPDATE_LIST` | hằng chưa thấy dùng |
| `api/HisServiceFollow/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceFollow/HIS.Desktop.Plugins.HisServiceFollow/HisServiceFollow/frmHisServiceFollow.cs:1522` |  |  |
| `api/HisServiceFollow/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceFollow/HIS.Desktop.Plugins.HisServiceFollow/HisServiceFollow/frmHisServiceFollow.cs:986` | `MOSV_HIS_SERVICE_FOLLOW_CREATE` |  |
| `api/HisServiceFollow/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceFollow/HIS.Desktop.Plugins.HisServiceFollow/HisServiceFollow/frmHisServiceFollow.cs:902` | `MOSV_HIS_SERVICE_FOLLOW_DELETE` |  |
| `api/HisServiceFollow/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceFollow/HIS.Desktop.Plugins.HisServiceFollow/HisServiceFollow/frmHisServiceFollow.cs:1012` | `MOSV_HIS_SERVICE_FOLLOW_UPDATE` |  |
| `api/HisServiceGroup/ChangeLock` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisServSegr/UCServSegr.cs:304` | `HIS_SERVICE_GROUP_CHANGE_LOCK` |  |
| `api/HisServiceGroup/Create` | K+T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignService/ServiceGroup/FormServiceGroupCreate.cs:154` | `HIS_SERVICE_GROUP_CREATE` |  |
| `api/HisServiceGroup/Delete` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisServSegr/UCServSegr.cs:236` | `HIS_SERVICE_GROUP_DELETE` |  |
| `api/HisServiceGroup/Update` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisServSegr/UCServSegr.cs:2142` | `HIS_SERVICE_GROUP_UPDATE` |  |
| `api/HisServiceHein/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceHein/HisServiceHein/frmHisServiceHein.cs:1585` | `MOS_HIS_SERVICE_HEIN_CHANGE_LOCK` |  |
| `api/HisServiceHein/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceHein/HisServiceHein/frmHisServiceHein.cs:1140` | `MOS_HIS_SERVICE_HEIN_CREATE` |  |
| `api/HisServiceHein/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceHein/HisServiceHein/frmHisServiceHein.cs:1059` | `MOS_HIS_SERVICE_HEIN_DELETE` |  |
| `api/HisServiceHein/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceHein/HisServiceHein/frmHisServiceHein.cs:968` | `MOS_HIS_SERVICE_HEIN_GET` |  |
| `api/HisServiceHein/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceHein/HisServiceHein/frmHisServiceHein.cs:517` | `MOS_HIS_SERVICE_HEIN_GET_VIEW` |  |
| `api/HisServiceHein/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceHein/HisServiceHein/frmHisServiceHein.cs:1151` | `MOS_HIS_SERVICE_HEIN_UPDATE` |  |
