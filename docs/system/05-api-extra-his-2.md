# Phụ lục URI ngoài danh mục — HIS phần 2/4

> Phạm vi: 576 URI, từ `api/HisEquipmentSetMaty/Get` đến `api/HisMediRecord/UnStore` · Nguồn: kho URI riêng của module và chuỗi URI viết thẳng tại chỗ gọi · Mức xác minh: Sinh tự động từ nguồn ngày 28/10/2026; cột Kênh và Lời gọi chỉ lấy từ những chỗ gọi khớp mẫu tìm kiếm

Đây là phụ lục dữ liệu của [05-api-extra.md](05-api-extra.md). Ý nghĩa các cột, cách sinh lại và giới hạn xem ở file đó. Sắp theo URI, không phân biệt hoa thường.

## Danh sách

| URI | Nguồn | Kênh | Lời gọi | Số file | Vị trí tiêu biểu | Hằng | Ghi chú |
|---|---|---|---|---|---|---|---|
| `api/HisEquipmentSetMaty/Get` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EquipmentSet/EquipmentSetForm/EquipmentSetForm.cs:445` |  | chỉ có trong dòng chú thích |
| `api/HisEquipmentSetMaty/GetView` | K+T | Mos | Get | 10 | `HIS/Plugins/HIS.Desktop.Plugins.EquipmentSet/EquipmentSetForm/EquipmentSetForm.cs:772` | `HIS_EQUIPMENT_SET_MATY__GETVIEW` |  |
| `api/HisEventsCausesDeath/Get` | T | Mos | Get | 8 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl.cs:2814` |  |  |
| `api/HisExamSchedule/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExamSchedule/SetupWorkRoom/frmSetupWorkRoom.cs:398` | `HIS_EXAM_SCHEDULE_CREATE` |  |
| `api/HisExamSchedule/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExamSchedule/SetupWorkRoom/frmSetupWorkRoom.cs:720` | `HIS_EXAM_SCHEDULE_DELETE` |  |
| `api/HisExamSchedule/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExamSchedule/SetupWorkRoom/frmSetupWorkRoom.cs:361` | `HIS_EXAM_SCHEDULE_GET` |  |
| `api/HisExamSchedule/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExamSchedule/SetupWorkRoom/frmSetupWorkRoom.cs:408` | `HIS_EXAM_SCHEDULE_UPDATE` |  |
| `api/HisExamServiceTemp/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExamServiceTemp/HIS.Desktop.Plugins.HisExamServiceTemp/HisExamServiceTemp/frmHisExamServiceTemp.cs:1220` | `HIS_EXAM_SERVICE_TEMP_CREATE` |  |
| `api/HisExamServiceTemp/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExamServiceTemp/HIS.Desktop.Plugins.HisExamServiceTemp/HisExamServiceTemp/frmHisExamServiceTemp.cs:1078` | `HIS_EXAM_SERVICE_TEMP_DELETE` |  |
| `api/HisExamServiceTemp/Get` | K | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExamServiceTemp/HIS.Desktop.Plugins.HisExamServiceTemp/HisExamServiceTemp/frmHisExamServiceTemp.cs:458` | `HIS_EXAM_SERVICE_TEMP_GET` |  |
| `api/HisExamServiceTemp/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExamServiceTemp/HIS.Desktop.Plugins.HisExamServiceTemp/HisExamServiceTemp/frmHisExamServiceTemp.cs:1231` | `HIS_EXAM_SERVICE_TEMP_UPDATE` |  |
| `api/HisExamServiceType/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExamServiceTypeList/frmHisExamServiceTypeList.cs:1071` |  |  |
| `api/HisExamServiceType/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExamServiceTypeList/frmHisExamServiceTypeList_Load.cs:141` |  |  |
| `api/HisExamServiceType/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExamServiceTypeList/frmHisExamServiceTypeList.cs:1138` |  |  |
| `api/HisExamServiceType/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExamServiceTypeList/frmHisExamServiceTypeList_Load.cs:151` |  |  |
| `api/HisExecuteGroup/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExecuteGroup/HisExecuteGroup/frmHisExecuteGroup.cs:1094` | `MOSHIS_EXECUTE_GROUP_CHANGE_LOCK` |  |
| `api/HisExecuteGroup/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExecuteGroup/HisExecuteGroup/frmHisExecuteGroup.cs:800` | `MOSHIS_EXECUTE_GROUP_CREATE` |  |
| `api/HisExecuteGroup/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExecuteGroup/HisExecuteGroup/frmHisExecuteGroup.cs:720` | `MOSHIS_EXECUTE_GROUP_DELETE` |  |
| `api/HisExecuteGroup/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExecuteGroup/HisExecuteGroup/frmHisExecuteGroup.cs:810` | `MOSHIS_EXECUTE_GROUP_UPDATE` |  |
| `api/HisExecuteRole/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExecuteRole/HIS.Desktop.Plugins.HisExecuteRole/HisExecuteRole/frmHisExecuteRole.cs:1115` |  |  |
| `api/HisExecuteRole/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExecuteRole/HIS.Desktop.Plugins.HisExecuteRole/HisExecuteRole/frmHisExecuteRole.cs:822` | `MOSHIS_EXECUTE_ROLE_CREATE` |  |
| `api/HisExecuteRole/Delete` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisExecuteRole/HIS.Desktop.Plugins.HisExecuteRole/HisExecuteRole/frmHisExecuteRole.cs:740` | `EXECUTE_ROLE_DELETE` (+1) |  |
| `api/HisExecuteRole/Update` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisExecuteRole/HIS.Desktop.Plugins.HisExecuteRole/HisExecuteRole/frmHisExecuteRole.cs:835` | `EXECUTE_ROLE_UPDATE` (+1) |  |
| `api/HisExecuteRoleUser/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoleUser/HisRequestUriStore.cs:29` | `HIS_EXECUTE_ROLE_USER_CREATE` | hằng chưa thấy dùng |
| `api/HisExecuteRoleUser/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoleUserImport/frmExecuteRoleUserImport.cs:452` |  |  |
| `api/HisExecuteRoleUser/Get` | K+T | Mos | Get, GetAsync | 14 | `HIS/Plugins/HIS.Desktop.Plugins.AllocateLostExpMestCreate/Popup/frmHoiDong.cs:114` | `HIS_EXECUTE_ROLE_USER_GET` |  |
| `api/HisExecuteRoom/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExecuteRoom/HIS.Desktop.Plugins.HisExecuteRoom/HisExecuteRoom/frmHisExecuteRoom.cs:2835` |  |  |
| `api/HisExecuteRoom/Create` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExecuteRoom/HIS.Desktop.Plugins.HisExecuteRoom/HisExecuteRoom/frmHisExecuteRoom.cs:1388` | `MOSV_HIS_EXECUTE_ROOM_CREATE` |  |
| `api/HisExecuteRoom/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportExecuteRoom/FormLoad/frmExecuteRoom.cs:685` |  |  |
| `api/HisExecuteRoom/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExecuteRoom/HIS.Desktop.Plugins.HisExecuteRoom/HisExecuteRoom/frmHisExecuteRoom.cs:2679` | `MOSV_HIS_EXECUTE_ROOM_DELETE` |  |
| `api/HisExecuteRoom/GetCountAppointed` | T | Mos | Get | 6 | `HIS/Plugins/HIS.Desktop.Plugins.AppointmentInfo/fromAppointmentInfo.cs:841` |  |  |
| `api/HisExecuteRoom/GetView1` | T | Mos | Get, GetAsync | 6 | `HIS/Plugins/HIS.Desktop.Plugins.Register/Process/LoadExecuteRoomProcess.cs:96` |  |  |
| `api/HisExecuteRoom/PauseEnclitic` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom.cs:318` |  |  |
| `api/HisExecuteRoom/Update` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExecuteRoom/HIS.Desktop.Plugins.HisExecuteRoom/HisExecuteRoom/frmHisExecuteRoom.cs:1397` | `MOSV_HIS_EXECUTE_ROOM_UPDATE` |  |
| `api/HisExeServiceModule/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExeServiceModule/HisExeServiceModuleForm.cs:781` | `HIS_EXE_SERVICE_MODULE_CHANGE_LOCK` |  |
| `api/HisExeServiceModule/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExeServiceModule/HisExeServiceModuleForm.cs:463` | `HIS_EXE_SERVICE_MODULE_CREATE` |  |
| `api/HisExeServiceModule/Delete` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExeServiceModule/HisRequestUriStore.cs:29` | `HIS_EXE_SERVICE_MODULE_DELETE` | hằng chưa thấy dùng |
| `api/HisExeServiceModule/Get` | K+T | Mos | Get, GetAsync, GetRO | 7 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:314` | `HIS_EXE_SERVICE_MODULE_GET` |  |
| `api/HisExeServiceModule/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExeServiceModule/HisExeServiceModuleForm.cs:477` | `HIS_EXE_SERVICE_MODULE_UPDATE` |  |
| `api/HisExmeReasonCfg/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestReasonCfg/frmExpMestReasonCfg.cs:1033` |  |  |
| `api/HisExmeReasonCfg/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestReasonCfg/frmExpMestReasonCfg.cs:687` |  |  |
| `api/HisExmeReasonCfg/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestReasonCfg/frmExpMestReasonCfg.cs:605` |  |  |
| `api/HisExmeReasonCfg/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestReasonCfg/frmExpMestReasonCfg.cs:516` |  |  |
| `api/HisExmeReasonCfg/GetView` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestReasonCfg/frmExpMestReasonCfg.cs:265` |  |  |
| `api/HisExmeReasonCfg/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestReasonCfg/frmExpMestReasonCfg.cs:698` |  |  |
| `api/HisExpBltyService/GetView` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.BrowseExportTicket/frmBrowseExportTicket.cs:1576` |  |  |
| `api/HisExpBltyService/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCheckBeforeTransfusionBlood/frmHisCheckBeforeTransfusionBlood.cs:1806` |  |  |
| `api/HisExpeExpMest/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AllocateExpeExpMestCreate/UCAllocateExpeExpMestCreate.cs:939` | `MOSHIS_EXPE_EXP_MEST_CREATE` |  |
| `api/HisExpeExpMest/GetView` | K | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AllocateExpeExpMestCreate/UCAllocateExpeExpMestCreate_Print.cs:141` | `MOSHIS_EXPE_EXP_MEST_GETVIEW` |  |
| `api/HisExpiredDateCfg/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpiredDateCFG/frmHisExpiredDateCFG.cs:379` |  |  |
| `api/HisExpiredDateCfg/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpiredDateCFG/frmHisExpiredDateCFG.cs:543` |  |  |
| `api/HisExpiredDateCfg/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpiredDateCFG/frmHisExpiredDateCFG.cs:442` |  |  |
| `api/HisExpiredDateCfg/Get` | T | Mos | Get, GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpiredDateCFG/frmHisExpiredDateCFG.cs:209` |  |  |
| `api/HisExpiredDateCfg/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpiredDateCFG/frmHisExpiredDateCFG.cs:553` |  |  |
| `api/HisExpMedimateUsed/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineIsUsedPatient/MedicineIsUsedPatient/frmMedicineIsUsedPatient.cs:1774` |  |  |
| `api/HisExpMedimateUsed/Get` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD130/UCExportXml.cs:2621` |  |  |
| `api/HisExpMedimateUsed/Used` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineIsUsedPatient/MedicineIsUsedPatient/frmMedicineIsUsedPatient.cs:2083` |  |  |
| `api/HisExpMest/Absent` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.PrepareAndExport/Run/frmPrepareAndExport_Tab3.cs:151` |  |  |
| `api/HisExpMest/AggrCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestAggregate/Run/UCExpMestAggregate.cs:702` |  |  |
| `api/HisExpMest/AggrDelete` | T | Mos | Post | 7 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestAggregate/Run/UCExpMestAggregate.cs:1539` |  |  |
| `api/HisExpMest/AggrExamApprove` | K+T | Mos | Post | 8 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalExportPrescription/UCApprovalExportPrescription.cs:1552` | `HIS_EXP_MEST_AGGR_EXAM_APPROVE` |  |
| `api/HisExpMest/AggrExamByTreatAndStock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AggregateAndIssuePrescriptionOrderNumber/Run/frmAggregateAndIssuePrescriptionOrderNumber.Process.cs:53` | `MOS_HIS_EXP_MEST_AggrExamByTreatAndStock` |  |
| `api/HisExpMest/AggrExamCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestAggrExam/Run/UCExpMestAggrExam.cs:545` |  |  |
| `api/HisExpMest/AggrExamDelete` | T | Mos | Post | 8 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestAggrExam/Run/UCExpMestAggrExam.cs:1271` |  |  |
| `api/HisExpMest/AggrExamExport` | K | Mos | Post | 10 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalPrescriptionPK/UCApprovalPrescriptionPK.cs:2577` | `HIS_EXP_MEST_AGGR_EXAM_EXPORT` |  |
| `api/HisExpMest/AggrExamRemove` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AggrExpMestDetail/AggrExpMestDetail/frmAggrExpMestDetail.cs:1800` |  |  |
| `api/HisExpMest/AggrExamUnapprove` | K+T | Mos | Post | 6 | `HIS/Plugins/HIS.Desktop.Plugins.HisExportMestMedicine/UCHisExportMestMedicine.cs:4153` | `HIS_EXP_MEST_AGGR_EXAM_UNAPPROVE` |  |
| `api/HisExpMest/AggrExamUnapproveList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PrepareAndExportByArea/Run/frmPrepareAndExport_Tab3.cs:670` |  |  |
| `api/HisExpMest/AggrExamUnexport` | K+T | Mos | Post | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisExportMestMedicine/UCHisExportMestMedicine.cs:3207` | `HIS_EXP_MEST_AGGR_EXAM_UNEXPORT` |  |
| `api/HisExpMest/AggrExport` | K | Mos | Post | 10 | `HIS/Plugins/HIS.Desktop.Plugins.AggrExpMestDetail/AggrExpMestDetail/frmAggrExpMestDetail.cs:1680` | `HIS_EXP_MEST_AGGREXPORT` |  |
| `api/HisExpMest/AggrRemove` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AggrExpMestDetail/AggrExpMestDetail/frmAggrExpMestDetail.cs:1804` |  |  |
| `api/HisExpMest/AggrUnapprove` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ApproveKskTreatment/UCApproveKskTreatment_Event.cs:247` |  |  |
| `api/HisExpMest/Approve` | K+T | Mos | Post | 14 | `HIS/Plugins/HIS.Desktop.Plugins.ApproveExpMestBCS/frmApproveExpMestBCS.cs:1805` | `HIS_EXP_MEST_APPROVA` |  |
| `api/HisExpMest/ApproveNotTaken` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.NotTakenApprove/frmNotTakenApprove.cs:595` |  |  |
| `api/HisExpMest/BaseAdditionCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RadixChangeCabinet/UCRadixChangeCabinet.cs:1412` |  |  |
| `api/HisExpMest/BaseAdditionUpdate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RadixChangeCabinet/UCRadixChangeCabinet.cs:1386` |  |  |
| `api/HisExpMest/BaseCompensationCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BaseCompensationCreate/UCBaseCompensationCreate.cs:997` |  |  |
| `api/HisExpMest/BaseCompensationDelete` | T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.BaseCompensationCreate/UCBaseCompensationCreate.cs:1640` |  |  |
| `api/HisExpMest/BaseExport` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.BrowseExportTicket/frmBrowseExportTicket.cs:4629` |  |  |
| `api/HisExpMest/BaseReductionCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RadixChangeCabinet/UCRadixChangeCabinet.cs:1399` |  |  |
| `api/HisExpMest/BaseReductionUpdate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RadixChangeCabinet/UCRadixChangeCabinet.cs:1374` |  |  |
| `api/HisExpMest/BaseUnapprove` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisRadixChangeCabinetList/UCHisRadixChangeCabinet_Event.cs:206` |  |  |
| `api/HisExpMest/BcsCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestBCSCreate/Run/UCExpMestBCSCreate.cs:547` |  |  |
| `api/HisExpMest/Call` | T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.PrepareAndExport/Run/frmPrepareAndExport.cs:1042` |  |  |
| `api/HisExpMest/CancelNationalCode` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDrugstore/frmContactDrugstore.cs:690` |  |  |
| `api/HisExpMest/ChmsUpdate` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestChmsUpdate/frmExpMestChmsUpdate__Plus__Button.cs:289` |  |  |
| `api/HisExpMest/CompensationByBaseCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.CompensationByBaseCreate/UCCompensationByBaseCreate.cs:1071` |  |  |
| `api/HisExpMest/CompensationByBaseDelete` | T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.BaseCompensationCreate/UCBaseCompensationCreate.cs:1649` |  |  |
| `api/HisExpMest/ConfirmAndGetDetail` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PrepareAndExport/Run/frmPrepareAndExport_Tab1.cs:153` |  |  |
| `api/HisExpMest/ConfirmAndGetDetails` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.PrepareAndExportByArea/Run/frmPrepareAndExport.cs:1244` |  |  |
| `api/HisExpMest/Decline` | T | Mos | Post | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisAggrExpMestList/UCHisAggrExpMestList_Event.cs:232` |  |  |
| `api/HisExpMest/DepaCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestDepaCreate/UCExpMestDepaCreate__Plus__Button.cs:261` |  |  |
| `api/HisExpMest/DepaUpdate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestDepaUpdate/frmExpMestDepaUpdate__Plus__Button.cs:212` |  |  |
| `api/HisExpMest/get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction__Plus__Button.cs:2262` |  | khác hoa thường với `api/HisExpMest/Get` trong kho chung |
| `api/HisExpMest/GetBcsMoreInfo` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.BaseCompensationCreate/UCBaseCompensationCreate.cs:1867` |  |  |
| `api/HisExpMest/GetExpMestDetail1` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DrugStoreDebt/frmDrugStoreDebt.cs:464` |  |  |
| `api/HisExpMest/GetExpMestTutorial` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription.cs:11440` |  |  |
| `api/HisExpMest/GetForSale` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleCreate/UCExpMestSaleCreate__Plus_Search.cs:106` |  |  |
| `api/HisExpMest/GetSummary` | T | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExportMestMedicine/UCHisExportMestMedicine.cs:630` |  |  |
| `api/HisExpMest/GetVIew` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.CreateTransReqQR/CreateTransReqQR/frmCreateTransReqQR.cs:1816` |  | khác hoa thường với `api/HisExpMest/GetView` trong kho chung |
| `api/HisExpMest/GetView2` | K+T | Mos | GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisExportMestMedicine/UCHisExportMestMedicine.cs:678` | `V_HIS_EXP_MEST_GETVIEW2` |  |
| `api/HisExpMest/GetView4` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.BrowseExportTicket/frmBrowseExportTicket.cs:282` |  |  |
| `api/HisExpMest/GetView5Dynamic` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.BaseCompensationCreate/UCBaseCompensationCreate.cs:411` |  |  |
| `api/HisExpMest/InPresApprove` | T | Mos | Post | 7 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalExportPrescription/UCApprovalExportPrescription.cs:1543` |  |  |
| `api/HisExpMest/InPresUnapprove` | T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisExportChmsList/UCHisExportChmsList_Event.cs:634` |  |  |
| `api/HisExpMest/InPresUnexport` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisExportMestMedicine/UCHisExportMestMedicine.cs:3254` |  |  |
| `api/HisExpMest/ManuCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ManuExpMestCreate/frmManuExpMestCreate.cs:903` |  |  |
| `api/HisExpMest/ManuUpdate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ManuExpMestCreate/frmManuExpMestCreate.cs:908` |  |  |
| `api/HisExpMest/OtherUpdate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestOtherExport/UCExpMestOtherExport_Plus_Button.cs:267` |  |  |
| `api/HisExpMest/PharmacyCashierExpCancel` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleTransactionList/frmControl/frmExpMest.cs:115` |  |  |
| `api/HisExpMest/PharmacyCashierExpInvoice` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PharmacyCashier/frmPharmacyCashier.cs:2150` |  |  |
| `api/HisExpMest/PharmacyCashierPay` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PharmacyCashier/frmPharmacyCashier.cs:2356` |  |  |
| `api/HisExpMest/PresBloodUnconfirm` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ListPresBloodConfirm/UCListPresBloodConfirm.cs:2231` |  |  |
| `api/HisExpMest/SaleCreate` | K | ? | — | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleCreateV2/UCExpMestSaleCreate___Proccess.cs:111` | `HIS_EXP_MEST__SALE_CREATE` |  |
| `api/HisExpMest/SaleCreateList` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleCreate/Base/RequestUriStore.cs:42` | `HIS_EXP_MEST__SALE_CREATE_LIST` | hằng chưa thấy dùng |
| `api/HisExpMest/SaleUpdate` | K | ? | — | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleCreateV2/UCExpMestSaleCreate___Proccess.cs:111` | `HIS_EXP_MEST__SALE_UPDATE` |  |
| `api/HisExpMest/SaleUpdateList` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleCreate/Base/RequestUriStore.cs:43` | `HIS_EXP_MEST__SALE_UPDATE_LIST` | hằng chưa thấy dùng |
| `api/HisExpMest/TestCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestLaboratory/HisExpMestLaboratory/FormLaboratory.cs:368` |  |  |
| `api/HisExpMest/UnAbsent` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.PrepareAndExportByArea/Run/frmPrepareAndExport.cs:1350` |  |  |
| `api/HisExpMest/Unapprove` | T | Mos | Post | 10 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalPrescriptionPK/UCApprovalPrescriptionPK.cs:1305` |  |  |
| `api/HisExpMest/Unexport` | T | Mos | Post | 9 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalPrescriptionPK/UCApprovalPrescriptionPK.cs:1124` |  |  |
| `api/HisExpMest/UnUsedList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineIsUsedPatient/MedicineIsUsedPatient/frmMedicineIsUsedPatient.cs:979` |  |  |
| `api/HisExpMest/UpdateNationalCode` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDrugstore/frmContactDrugstore.cs:672` |  |  |
| `api/HisExpMest/UpdatePressInApprove` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AggrExpMestDetail/AggrExpMestDetail/frmAggrExpMestDetail.cs:1390` | `HIS_EXP_MEST_UPDATE_PRESS_IN_APPROVE` |  |
| `api/HisExpMest/UpdateReason` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.AggrExpMestDetail/AggrExpMestDetail/frmAggrExpMestDetail.cs:2963` |  |  |
| `api/HisExpMest/UpdateTestInfo` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCheckBeforeTransfusionBlood/frmHisCheckBeforeTransfusionBlood.cs:792` | `MOSHIS_HIS_EXP_MEST_UPDATE_TEST_INFO` |  |
| `api/HisExpMest/UsedList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineIsUsedPatient/MedicineIsUsedPatient/frmMedicineIsUsedPatient.cs:971` |  |  |
| `api/HisExpMest/VitaminACreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestVitaminA/frmExpMestVitaminA.cs:310` |  |  |
| `api/HisExpMestBltyReq/Get` | K+T | Mos | Get, GetAsync | 8 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestChmsCreate/UCExpMestChmsCreate__Plus__Button.cs:1264` | `HIS_EXP_MEST_BLTY_REQ_GET` |  |
| `api/HisExpMestBltyReq/GetView` | T | Mos | Get | 9 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__Save.cs:3008` |  |  |
| `api/HisExpMestBltyReq/GetView1` | K+T | Mos | Get | 12 | `HIS/Plugins/HIS.Desktop.Plugins.AllocateExecuteRoom/UCAllocateExecuteRoom_Print.cs:243` | `HIS_EXP_MEST_BLTY_REQ_GETVIEW_1` (+1) |  |
| `api/HisExpMestBltyReq/GetView2` | T | Mos | Get | 9 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalExamSpecialist/Run/frmApprovalExamSpecialist_PrintToDieuTri.cs:321` |  |  |
| `api/HisExpMestMaterial/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/RequestUriStore.cs:75` | `HIS_EXP_MEST_MATERIAL_CREATE` | hằng chưa thấy dùng |
| `api/HisExpMestMaterial/GetVIew` | T | Mos | Get | 10 | `HIS/Plugins/HIS.Desktop.Plugins.CreateTransReqQR/CreateTransReqQR/frmCreateTransReqQR.cs:1811` |  | khác hoa thường với `api/HisExpMestMaterial/GetView` trong kho chung |
| `api/HisExpMestMaterial/GetView2` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.DispenseMedicine/frmDispenseMedicine__Edit.cs:205` |  |  |
| `api/HisExpMestMaterial/Unused` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineIsUsedPatient/MedicineIsUsedPatient/frmMedicineIsUsedPatient.cs:724` |  |  |
| `api/HisExpMestMaterial/Used` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineIsUsedPatient/MedicineIsUsedPatient/frmMedicineIsUsedPatient.cs:719` |  |  |
| `api/HisExpMestMatyReq/GET` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestViewDetail/ExpMestViewDetail/frmExpMestViewDetailPlus_Print.cs:829` |  |  |
| `api/HisExpMestMatyReq/Get` | K+T | Mos | Get | 32 | `HIS/Plugins/HIS.Desktop.Plugins.AggrApprove/frmAggrApprove__Print.cs:142` | `HIS_EXP_MEST_MATY_REQ_GET` |  |
| `api/HisExpMestMatyReq/get` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.BaseCompensationCreate/UCBaseCompensationCreate.cs:1829` |  |  |
| `api/HisExpMestMatyReq/GetView` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.AggrApprove/frmAggrApprove__Load.cs:151` |  |  |
| `api/HisExpMestMedicine/GetLView1` | T | Mos | GetAsync | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__Load.cs:708` |  |  |
| `api/HisExpMestMedicine/GetVIew` | T | Mos | Get | 11 | `HIS/Plugins/HIS.Desktop.Plugins.CreateTransReqQR/CreateTransReqQR/frmCreateTransReqQR.cs:1806` |  | khác hoa thường với `api/HisExpMestMedicine/GetView` trong kho chung |
| `api/HisExpMestMedicine/getView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestAggregate/Run/UCExpMestAggregate.cs:728` |  | khác hoa thường với `api/HisExpMestMedicine/GetView` trong kho chung |
| `api/HisExpMestMedicine/GetView2` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.DispenseMedicine/frmDispenseMedicine__Edit.cs:182` |  |  |
| `api/HisExpMestMedicine/GetView5` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterV3/RunV3/UCRegister.cs:461` |  |  |
| `api/HisExpMestMedicine/GetView6` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InfusionList/HIS.Desktop.Plugins.InfusionList/frmInfusionCreate.cs:294` |  |  |
| `api/HisExpMestMedicine/Unused` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineIsUsedPatient/MedicineIsUsedPatient/frmMedicineIsUsedPatient.cs:698` |  |  |
| `api/HisExpMestMedicine/UpdateCommonInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmTutorial.cs:232` |  |  |
| `api/HisExpMestMedicine/Used` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineIsUsedPatient/MedicineIsUsedPatient/frmMedicineIsUsedPatient.cs:690` |  |  |
| `api/HisExpMestMetyReq/GET` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestViewDetail/ExpMestViewDetail/frmExpMestViewDetailPlus_Print.cs:825` |  |  |
| `api/HisExpMestMetyReq/Get` | K+T | Mos | Get | 32 | `HIS/Plugins/HIS.Desktop.Plugins.AggrApprove/frmAggrApprove__Print.cs:130` | `HIS_EXP_MEST_METY_REQ_GET` |  |
| `api/HisExpMestMetyReq/get` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.BaseCompensationCreate/UCBaseCompensationCreate.cs:1824` |  |  |
| `api/HisExpMestMetyReq/GetView` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AggrApprove/frmAggrApprove__Load.cs:131` |  |  |
| `api/HisExpMestReason/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestReason/frmHisExpMestReason.cs:835` |  |  |
| `api/HisExpMestReason/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestReason/frmHisExpMestReason.cs:586` |  |  |
| `api/HisExpMestReason/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestReason/frmHisExpMestReason.cs:800` |  |  |
| `api/HisExpMestReason/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestReason/frmHisExpMestReason.cs:603` |  |  |
| `api/HisExpMestTemplate/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestTemplate/HisExpMestTemplate/frmHisExpMestTemplate.cs:1323` | `MOSHIS_EXP_MEST_TEMPLATE_CHANGE_LOCK` |  |
| `api/HisExpMestTemplate/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestTemplate/HisExpMestTemplate/frmHisExpMestTemplate.cs:902` | `MOSHIS_EXP_MEST_TEMPLATE_DELETE` |  |
| `api/HisExpMestTemplate/GetView` | K | — | — | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/RequestUriStore.cs:51` | `HIS_EXP_MEST_TEMPLATE__GETVIEW` | hằng chưa thấy dùng |
| `api/HisExpMestTemplate/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestTemplate/HisExpMestTemplate/frmHisExpMestTemplate.cs:2273` | `MOSHIS_EXP_MEST_TEMPLATE_UPDATE` |  |
| `api/HisExpMestUser/CreateOrReplace` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AllocateLostExpMestCreate/Popup/frmHoiDong.cs:252` |  |  |
| `api/HisExpMestUser/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AllocateLostExpMestCreate/Popup/frmHoiDong.cs:132` |  |  |
| `api/HisExpMestUser/GetView` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AllocateLostExpMestCreate/Popup/frmHoiDong.cs:521` |  |  |
| `api/HisExroRoom/CopyByExecuteRoom` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExroRoom/UCExroRoom.cs:3157` |  |  |
| `api/HisExroRoom/CopyByRoom` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExroRoom/UCExroRoom.cs:3046` |  |  |
| `api/HisExroRoom/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExroRoomImport/frmImportExroRoom.cs:632` |  |  |
| `api/HisExroRoom/Get` | T | Mos | Get | 6 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed.cs:2636` |  |  |
| `api/HisEyeSurgryDesc/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SurgServiceReqExecute/SurgServiceReqExecuteControl___Load.cs:830` |  |  |
| `api/HisFileType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFileType/HisFileType/frmHisFileType.Process.cs:176` | `MOS_HIS_FILE_TYPE_CHANGE_LOCK` |  |
| `api/HisFileType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFileType/HisFileType/frmHisFileType.Process.cs:61` | `MOS_HIS_FILE_TYPE_CREATE` |  |
| `api/HisFileType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFileType/HisFileType/frmHisFileType.Process.cs:147` | `MOS_HIS_FILE_TYPE_DELETE` |  |
| `api/HisFileType/Get` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentFile/frmTreatmentFile.cs:159` | `MOS_HIS_FILE_TYPE_GET` |  |
| `api/HisFileType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFileType/HisFileType/frmHisFileType.Process.cs:71` | `MOS_HIS_FILE_TYPE_UPDATE` |  |
| `api/HisFilmSize/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFilmSize/HisFilmSize/frmHisFilmSize.cs:565` | `HisFilmSize_ChangeLock` |  |
| `api/HisFilmSize/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFilmSize/HisFilmSize/frmHisFilmSize.cs:202` | `HisFilmSize_Create` |  |
| `api/HisFilmSize/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFilmSize/HisFilmSize/frmHisFilmSize.cs:632` | `HisFilmSize_Delete` |  |
| `api/HisFilmSize/Get` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/Design/frmNumberFilmInput.cs:160` | `HisFilmSize_Get` |  |
| `api/HisFilmSize/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisFilmSize/HisRequestUriStore.cs:31` | `HisFilmSize_GetView` | hằng chưa thấy dùng |
| `api/HisFilmSize/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFilmSize/HisFilmSize/frmHisFilmSize.cs:216` | `HisFilmSize_Update` |  |
| `api/HisFinancePeriod/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.FinancePeriod/frmFinancePeriodCreate.cs:89` |  |  |
| `api/HisFinancePeriod/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.FinancePeriod/UCFinancePeriod.cs:209` |  |  |
| `api/HisFinancePeriod/GetView` | T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.FinancePeriod/UCFinancePeriod.cs:235` |  |  |
| `api/HisFormTypeCfg/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisFormTypeCfgData/HisFormTypeCfgData/frmHisFormTypeCfgData.cs:166` |  |  |
| `api/HisFormTypeCfgData/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFormTypeCfgData/HisFormTypeCfgData/frmHisFormTypeCfgData.cs:1247` | `MOSHIS_FORM_TYPE_CFG_DATA_CHANGE_LOCK` |  |
| `api/HisFormTypeCfgData/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFormTypeCfgData/HisFormTypeCfgData/frmHisFormTypeCfgData.cs:1010` | `MOSHIS_FORM_TYPE_CFG_DATA_CREATE` |  |
| `api/HisFormTypeCfgData/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFormTypeCfgData/HisFormTypeCfgData/frmHisFormTypeCfgData.cs:928` | `MOSHIS_FORM_TYPE_CFG_DATA_DELETE` |  |
| `api/HisFormTypeCfgData/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFormTypeCfgData/HisFormTypeCfgData/frmHisFormTypeCfgData.cs:829` | `MOSHIS_FORM_TYPE_CFG_DATA_GET` |  |
| `api/HisFormTypeCfgData/GetView` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.Library.FormOtherSereServPttt/FormOtherProcessor.cs:216` | `MOSHIS_FORM_TYPE_CFG_DATA_GETVIEW` |  |
| `api/HisFormTypeCfgData/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFormTypeCfgData/HisFormTypeCfgData/frmHisFormTypeCfgData.cs:1020` | `MOSHIS_FORM_TYPE_CFG_DATA_UPDATE` |  |
| `api/HisFuexServiceType/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisFuexServiceType/HIS.Desktop.Plugins.HisFuexServiceType/HisFuexServiceType/frmHisFuexServiceType.cs:1416` |  |  |
| `api/HisFuexServiceType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFuexServiceType/HIS.Desktop.Plugins.HisFuexServiceType/HisFuexServiceType/frmHisFuexServiceType.cs:620` | `MOSHIS_SUIM_SERVICE_TYPE_CREATE` |  |
| `api/HisFuexServiceType/Delete` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFuexServiceType/HIS.Desktop.Plugins.HisFuexServiceType/HisFuexServiceType/frmHisFuexServiceType.cs:1483` | `MOSHIS_SUIM_SERVICE_TYPE_DELETE` |  |
| `api/HisFuexServiceType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFuexServiceType/HIS.Desktop.Plugins.HisFuexServiceType/HisFuexServiceType/frmHisFuexServiceType.cs:628` | `MOSHIS_SUIM_SERVICE_TYPE_UPDATE` |  |
| `api/HisFund/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFund/HisFund/frmHisFund.cs:1141` | `MOSHIS_FUND_CHANGE_LOCK` |  |
| `api/HisFund/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFund/HisFund/frmHisFund.cs:808` | `MOSHIS_FUND_CREATE` |  |
| `api/HisFund/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFund/HisFund/frmHisFund.cs:727` | `MOSHIS_FUND_DELETE` |  |
| `api/HisFund/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisFund/HisFund/frmHisFund.cs:818` | `MOSHIS_FUND_UPDATE` |  |
| `api/HisFundAllocation/Cancel` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.FundAllocation/frmFundAllocation__Button.cs:202` | `HIS_FUND_ALLOCATION__CANCEL` |  |
| `api/HisFundAllocation/Finish` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.FundAllocation/frmFundAllocation__Button.cs:164` | `HIS_FUND_ALLOCATION__FINISH` |  |
| `api/HisFundAllocation/GetDetail` | K+T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__FundAllocation.cs:87` | `HIS_FUND_ALLOCATION__GET_DETAIL` |  |
| `api/HisFundAllocation/GetView` | K+T | Mos | Get | 5 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__FundAllocation.cs:65` | `HIS_FUND_ALLOCATION__GET_VIEW` |  |
| `api/HisFundAllocation/Reopen` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.FundAllocation/frmFundAllocation__Button.cs:180` | `HIS_FUND_ALLOCATION__REOPEN` |  |
| `api/HisFundAllocation/Save` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.FundAllocation/frmFundAllocation__Button.cs:130` | `HIS_FUND_ALLOCATION__SAVE` |  |
| `api/HisGoodsType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisGoodsType/HisGoodsType/frmHisGoodsType.cs:879` | `HIS_GOODS_TYPE_CHANGE_LOCK` |  |
| `api/HisGoodsType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisGoodsType/HisGoodsType/frmHisGoodsType.cs:750` | `HIS_GOODS_TYPE_CREATE` |  |
| `api/HisGoodsType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisGoodsType/HisGoodsType/frmHisGoodsType.cs:831` | `HIS_GOODS_TYPE_DELETE` |  |
| `api/HisGoodsType/Get` | K | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisGoodsType/HisGoodsType/frmHisGoodsType.cs:365` | `HISMOS_GOODS_TYPE_GET` (+1) |  |
| `api/HisGoodsType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisGoodsType/HisGoodsType/frmHisGoodsType.cs:762` | `HIS_GOODS_TYPE_UPDATE` |  |
| `api/HisHealthExamRank/Get` | T | Mos | GetAsync | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl__Combo.cs:48` |  |  |
| `api/HisHeinApproval/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InsuranceExpertise/UCInsuranceExpertise__Plus__Button.cs:249` |  |  |
| `api/HisHeinApproval/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InsuranceExpertise/UCInsuranceExpertise__Plus__Button.cs:352` |  |  |
| `api/HisHeinApproval/GetView` | T | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXml/FormExportByCard.cs:187` |  |  |
| `api/HisHeinPatientType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHeinPatientType/frmHisHeinPatientType.cs:737` | `HIS_HEIN_PATIENT_TYPE_LOCK` |  |
| `api/HisHeinPatientType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHeinPatientType/frmHisHeinPatientType.cs:331` | `HIS_HEIN_PATIENT_TYPE_CREATE` |  |
| `api/HisHeinPatientType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHeinPatientType/frmHisHeinPatientType.cs:805` | `HIS_HEIN_PATIENT_TYPE_DELETE` |  |
| `api/HisHeinPatientType/Get` | K+T | Mos | Get, GetRO | 4 | `UC/HIS.UC.ExamTreatmentFinish/Run/UCTreatmentFinish___Load.cs:536` | `HIS_HEIN_PATIENT_TYPE_GET` |  |
| `api/HisHeinPatientType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHeinPatientType/frmHisHeinPatientType.cs:341` | `HIS_HEIN_PATIENT_TYPE_UPDATE` |  |
| `api/HisHeinService/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisHeinServiceBhyt/HIS.Desktop.Plugins.HisHeinServiceBhyt/HisHeinServiceBhyt/frmHisHeinServiceBhyt.cs:297` |  |  |
| `api/HisHeinServiceBhyt/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceHeinBHYT/FormServiceHeinBHYT.cs:312` | `HIS_HEIN_SERVICE_BHYT_CHANGE_LOCK` |  |
| `api/HisHeinServiceBhyt/Delete` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisHeinServiceBhyt/HIS.Desktop.Plugins.HisHeinServiceBhyt/HisHeinServiceBhyt/frmHisHeinServiceBhyt.cs:716` | `HIS_HEIN_SERVICE_BHYT_DELETE` (+1) |  |
| `api/HisHeinServiceBhyt/Get` | K+T | Mos | Get, GetRO | 11 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedServiceType/HisBedServiceType/frmHisBedServiceType.cs:383` | `HIS_HEIN_SERVICE_BHYT_GET` (+1) |  |
| `api/HisHeinServiceBhyt/Update` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisHeinServiceBhyt/HIS.Desktop.Plugins.HisHeinServiceBhyt/HisHeinServiceBhyt/frmHisHeinServiceBhyt.cs:805` | `HIS_HEIN_SERVICE_BHYT_UPDATE` (+1) |  |
| `api/HisHeinServiceType/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisHeinServiceType/HisRequestUriStore.cs:32` | `MOSHIS_HEIN_SERVICE_TYPE_GROUP_CHANGE_LOCK` | hằng chưa thấy dùng |
| `api/HisHeinServiceType/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisHeinServiceType/HisRequestUriStore.cs:28` | `MOSHIS_HEIN_SERVICE_TYPE_CREATE` | hằng chưa thấy dùng |
| `api/HisHeinServiceType/Delete` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisHeinServiceType/HisRequestUriStore.cs:29` | `MOSHIS_HEIN_SERVICE_TYPE_DELETE` | hằng chưa thấy dùng |
| `api/HisHeinServiceType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHeinServiceType/HisHeinServiceTypeForm.cs:769` | `MOSHIS_HEIN_SERVICE_TYPE_UPDATE` |  |
| `api/HisHemodialysisSchedule/CopySchedule` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HemodialysisSchedule/HemodialysisSchedule/ucHemodialysisSchedule.cs:1031` | `HEMODIALYSIS_SCHEDULE_COPY` |  |
| `api/HisHemodialysisSchedule/CreateList` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HemodialysisSchedule/HemodialysisSchedule/ucHemodialysisSchedule.cs:641` | `HEMODIALYSIS_SCHEDULE_CREATE_LIST` |  |
| `api/HisHemodialysisSchedule/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HemodialysisSchedule/HemodialysisSchedule/ucHemodialysisSchedule.cs:780` | `HEMODIALYSIS_SCHEDULE_DELETE` |  |
| `api/HisHemodialysisSchedule/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HemodialysisSchedule/HemodialysisSchedule/ucHemodialysisSchedule.cs:327` | `HEMODIALYSIS_SCHEDULE_GET` |  |
| `api/HisHemodialysisSchedule/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HemodialysisSchedule/HemodialysisSchedule/ucHemodialysisSchedule.cs:848` | `HEMODIALYSIS_SCHEDULE_UPDATE` |  |
| `api/HisHisAssRoomSampleRoom/CreateList` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAssRoomSampleRoom/HisRequestUriStore.cs:29` | `HIS_SARO_EXRO_CREATE_LIST` | hằng chưa thấy dùng |
| `api/HisHisAssRoomSampleRoom/DeleteList` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAssRoomSampleRoom/HisRequestUriStore.cs:30` | `HIS_SARO_EXRO_DELETE_LIST` | hằng chưa thấy dùng |
| `api/HisHisAssRoomSampleRoom/Get` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAssRoomSampleRoom/HisRequestUriStore.cs:31` | `HIS_SARO_EXRO_GET` | hằng chưa thấy dùng |
| `api/HisHivGroupPatient/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHivTreatment/frmHivTreatment.cs:977` |  |  |
| `api/HisHivTreatment/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisHivTreatment/frmHivTreatment.cs:1157` |  |  |
| `api/HisHivTreatment/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisHivTreatment/frmHivTreatment.cs:1469` |  |  |
| `api/HisHivTreatment/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD130/UCExportXml.cs:2871` |  |  |
| `api/HisHivTreatment/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisHivTreatment/frmHivTreatment.cs:763` |  |  |
| `api/HisHivTreatment/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisHivTreatment/frmHivTreatment.cs:1169` |  |  |
| `api/HisHoldReturn/CancelReturn` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HoldReturnList/UCHoldReturnList.cs:668` |  |  |
| `api/HisHoldReturn/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHoldReturn/HoldReturn/UCHoldReturn__Save.cs:65` | `HIS_HOLD_RETURN_CREATE` |  |
| `api/HisHoldReturn/CreateSdo` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisHoldReturn/RequestUriStore.cs:34` | `HIS_HOLD_RETURN_CREATESDO` | hằng chưa thấy dùng |
| `api/HisHoldReturn/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHoldReturn/HoldReturn/UCHoldReturn.cs:427` | `HIS_HOLD_RETURN_DELETE` |  |
| `api/HisHoldReturn/Get` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisHoldReturn/RequestUriStore.cs:31` | `HIS_HOLD_RETURN_GET` | hằng chưa thấy dùng |
| `api/HisHoldReturn/GetView` | K+T | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HoldReturnList/UCHoldReturnList.cs:354` | `HIS_HOLD_RETURN_GETVIEW` |  |
| `api/HisHoldReturn/Return` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HoldReturnList/UCHoldReturnList.cs:629` |  |  |
| `api/HisHoldReturn/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHoldReturn/HoldReturn/UCHoldReturn__Save.cs:73` | `HIS_HOLD_RETURN_UPDATE` |  |
| `api/HisHoldReturn/UpdateSdo` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisHoldReturn/RequestUriStore.cs:35` | `HIS_HOLD_RETURN_UPDATESDO` | hằng chưa thấy dùng |
| `api/HisHolidayPolicies/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHolidayPolicies/frmHisDayPolicies.cs:1246` | `HIS_DAY_POLICIES_CHANGE_LOCK` |  |
| `api/HisHolidayPolicies/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHolidayPolicies/frmHisDayPolicies.cs:726` | `HIS_DAY_POLICIES_CREATE` |  |
| `api/HisHolidayPolicies/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHolidayPolicies/frmHisDayPolicies.cs:925` | `HIS_DAY_POLICIES_DELETE` |  |
| `api/HisHolidayPolicies/Get` | K | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHolidayPolicies/frmHisDayPolicies.cs:624` | `HIS_DAY_POLICIES_GET` |  |
| `api/HisHolidayPolicies/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHolidayPolicies/frmHisDayPolicies.cs:737` | `HIS_DAY_POLICIES_UPDATE` |  |
| `api/HisHoreDhty/Get` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisHoldReturn/RequestUriStore.cs:28` | `HIS_HORE_DHTY_GET` | hằng chưa thấy dùng |
| `api/HisHoreHandover/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HoreHandover/UCHoreHandover.cs:848` |  |  |
| `api/HisHoreHandover/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HoreHandoverList/UCHoreHandoverList.cs:394` |  |  |
| `api/HisHoreHandover/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HoreHandover/UCHoreHandover.cs:121` |  |  |
| `api/HisHoreHandover/GetView` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HoreHandoverList/UCHoreHandoverList.cs:158` |  |  |
| `api/HisHoreHandover/Receive` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HoreHandoverList/UCHoreHandoverList.cs:451` |  |  |
| `api/HisHoreHandover/Unreceive` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HoreHandoverList/UCHoreHandoverList.cs:487` |  |  |
| `api/HisHoreHandover/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HoreHandover/UCHoreHandover.cs:844` |  |  |
| `api/HisHoreHoha/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HoreHandover/UCHoreHandover.cs:158` |  |  |
| `api/HisHoreHoha/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HoreHandoverList/UCHoreHandoverList.cs:596` |  |  |
| `api/HisHospitalizeReason/Changelock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HospitalizeReason/HospitalizeReason/frmHospitalizeReason.cs:692` |  |  |
| `api/HisHospitalizeReason/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HospitalizeReason/HospitalizeReason/frmHospitalizeReason.cs:489` |  |  |
| `api/HisHospitalizeReason/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HospitalizeReason/HospitalizeReason/frmHospitalizeReason.cs:760` |  |  |
| `api/HisHospitalizeReason/Get` | T | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedRoomIn/HisBedRoomIn/FormHisBedRoomIn.cs:135` |  |  |
| `api/HisHospitalizeReason/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HospitalizeReason/HospitalizeReason/frmHospitalizeReason.cs:499` |  |  |
| `api/HisHousehold/GetByCode` | K | — | — | 5 | `HIS/Plugins/HIS.Desktop.Plugins.Register/RequestUriStore.cs:34` | `HIS_HOUSE_HOLD_GET_BY_CODE` | hằng chưa thấy dùng |
| `api/HisHtu/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHtu/HIS.Desktop.Plugins.HisHtu/HisHtu/frmHisHtu.cs:811` | `MOSHIS_HTU_CREATE` |  |
| `api/HisHtu/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHtu/HIS.Desktop.Plugins.HisHtu/HisHtu/frmHisHtu.cs:712` | `MOSHIS_HTU_DELETE` |  |
| `api/HisHtu/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisHtu/HIS.Desktop.Plugins.HisHtu/HisHtu/frmHisHtu.cs:823` | `MOSHIS_HTU_UPDATE` |  |
| `api/HisIcd/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcd/HIS.Desktop.Plugins.HisIcd/HisIcd/frmHisIcd.cs:1542` | `MOSHIS_ICD_CHANGELOCK` |  |
| `api/HisIcd/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcd/HIS.Desktop.Plugins.HisIcd/HisIcd/frmHisIcd.cs:1185` | `MOSHIS_ICD_CREATE` |  |
| `api/HisIcd/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcdImport/frmIcdImport.cs:720` |  |  |
| `api/HisIcd/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcd/HIS.Desktop.Plugins.HisIcd/HisIcd/frmHisIcd.cs:1077` | `MOSHIS_ICD_DELETE` |  |
| `api/HisIcd/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcd/HIS.Desktop.Plugins.HisIcd/HisIcd/frmHisIcd.cs:450` | `MOSHIS_ICD_GETVIEW` |  |
| `api/HisIcd/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcd/HIS.Desktop.Plugins.HisIcd/HisIcd/frmHisIcd.cs:1196` | `MOSHIS_ICD_UPDATE` |  |
| `api/HisIcdCm/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcdCm/HIS.Desktop.Plugins.HisIcdCm/HisIcdCm/frmHisIcdCm.cs:1099` | `MOSHIS_ICD_CHANGELOCK` |  |
| `api/HisIcdCm/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcdCm/HIS.Desktop.Plugins.HisIcdCm/HisIcdCm/frmHisIcdCm.cs:752` | `MOSHIS_ICD_CM_CREATE` |  |
| `api/HisIcdCm/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcdCmImport/frmHisIcdCmImport.cs:413` |  |  |
| `api/HisIcdCm/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcdCm/HIS.Desktop.Plugins.HisIcdCm/HisIcdCm/frmHisIcdCm.cs:669` | `MOSHIS_ICD_CM_DELETE` |  |
| `api/HisIcdCm/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcdCm/HIS.Desktop.Plugins.HisIcdCm/HisIcdCm/frmHisIcdCm.cs:764` | `MOSHIS_ICD_CM_UPDATE` |  |
| `api/HisIcdGroup/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcdGroup/frmIcdGroup.cs:576` | `MOSHIS_ICD_GROUP_CHANGELOCK` |  |
| `api/HisIcdGroup/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcdGroup/frmIcdGroup.cs:234` | `MOSHIS_ICD_GROUP_CREATE` |  |
| `api/HisIcdGroup/Delete` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcdGroup/HisRequestUriStore.cs:12` | `MOSHIS_ICD_GROUP_DELETE` | hằng chưa thấy dùng |
| `api/HisIcdGroup/Get` | K+T | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcd/HIS.Desktop.Plugins.HisIcd/HisIcd/frmHisIcd.cs:304` | `HIS_ICD_GROUP` (+1) |  |
| `api/HisIcdGroup/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcdGroup/frmIcdGroup.cs:245` | `MOSHIS_ICD_GROUP_UPDATE` |  |
| `api/HisIcdService/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportIcdService/HisImportIcdService/frmHisImportIcdService.cs:460` |  |  |
| `api/HisIcdService/Get` | T | Mos | Get | 15 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed.cs:1689` |  |  |
| `api/HisIcdSkinPathology/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisIcdSkinPathology/HisIcdSkinPathology/frmHisIcdSkinpathology.cs:857` | `HIS_ICD_SKIN_PATHOLOGY_CHANGE_LOCK` |  |
| `api/HisImpMest/AggrCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AggrMobaImpMests/frmAggrMobaImpMests.cs:290` |  |  |
| `api/HisImpMest/CancelNationalCode` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDrugstore/frmContactDrugstore.cs:695` |  |  |
| `api/HisImpMest/ChmsCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestChmsCreate/frmImpMestChmsCreate.cs:691` |  |  |
| `api/HisImpMest/GetVIew` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.CreateTransReqQR/CreateTransReqQR/frmCreateTransReqQR.cs:1821` |  | khác hoa thường với `api/HisImpMest/GetView` trong kho chung |
| `api/HisImpMest/GetView1` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisExportChmsList/UCHisExportChmsList.cs:2160` |  |  |
| `api/HisImpMest/GetView2` | T | Mos | Get, GetRO | 9 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalExamSpecialist/Run/frmApprovalExamSpecialist_PrintToDieuTri.cs:684` |  |  |
| `api/HisImpMest/InitCreate` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestCreate/Save/Init/SaveInitBehavior.cs:75` |  |  |
| `api/HisImpMest/InitUpdate` | T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestCreate/Save/Init/SaveInitBehavior.cs:81` |  |  |
| `api/HisImpMest/InveCreate` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestCreate/Save/Inve/SaveInveBehavior.cs:74` |  |  |
| `api/HisImpMest/InveUpdate` | T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestCreate/Save/Inve/SaveInveBehavior.cs:80` |  |  |
| `api/HisImpMest/ManuCreate` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestCreate/Save/Manu/SaveManuBehavior.cs:126` |  |  |
| `api/HisImpMest/ManuUpdate` | T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestCreate/Save/Manu/SaveManuBehavior.cs:132` |  |  |
| `api/HisImpMest/ManuUpdateInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ManuImpMestEdit/FormManuImpMestEdit.cs:277` |  |  |
| `api/HisImpMest/MobaOutPresCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MobaExamPresCreate/frmImpMobaCreate.cs:827` |  |  |
| `api/HisImpMest/MobaPresCabinetCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MobaCabinetCreate/frmMobaCabinetCreate.cs:1065` |  |  |
| `api/HisImpMest/MobaPresCreate` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MobaCabinetCreate/frmMobaCabinetCreate.cs:1087` |  |  |
| `api/HisImpMest/OtherCreate` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestCreate/Save/Other/SaveOtherBehavior.cs:74` |  |  |
| `api/HisImpMest/OtherUpdate` | T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestCreate/Save/Other/SaveOtherBehavior.cs:80` |  |  |
| `api/HisImpMest/ReusableCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MaterialUseCount/frmMaterialUseCount.cs:336` |  |  |
| `api/HisImpMest/UpdateDetail` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestLookup/ImpMestLookup/frmImpMestLookup.cs:2181` |  |  |
| `api/HisImpMest/UpdateIdentityMaterialInformation` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.IdentityMaterialInformation/IdentityMaterialInformation/frmIdentityMaterialInformation.cs:495` |  |  |
| `api/HisImpMest/UpdateNationalCode` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDrugstore/frmContactDrugstore.cs:677` |  |  |
| `api/HisImpMestBlood/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ImportBlood/UCImportBloodPlus.cs:616` |  |  |
| `api/HisImpMestBlood/GetViewWithInStockInfo` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ManuExpMestCreate/frmManuExpMestCreate.cs:315` |  |  |
| `api/HisImpMestMaterial/GetSerialNumberGenerateSequence` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.IdentityMaterialInformation/IdentityMaterialInformation/frmIdentityMaterialInformation.cs:599` |  |  |
| `api/HisImpMestMaterial/GetView4` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PackingMaterial/frmPackingMaterial.cs:580` |  |  |
| `api/HisImpMestMedicine/GetView4` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DispenseMedicine/frmDispenseMedicine__Edit.cs:128` |  |  |
| `api/HisImpMestPay/Create` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestPay/FromDesign/frmImpMestPayPlus.cs:1168` |  |  |
| `api/HisImpMestPay/Delete` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestPay/FromDesign/frmImpMestPayPlus.cs:1133` |  |  |
| `api/HisImpMestPay/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestPay/frmImpMestPay__Load.cs:211` |  |  |
| `api/HisImpMestPay/GetView` | T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuggestedPayment/Run/frmHisSuggestedPayment.cs:313` |  |  |
| `api/HisImpMestPay/Update` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestPay/FromDesign/frmImpMestPayPlus.cs:1207` |  |  |
| `api/HisImpMestPropose/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuggestedPayment/Run/frmHisSuggestedPayment.cs:582` |  |  |
| `api/HisImpMestPropose/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuggestedPaymentList/Run/frmHisSuggestedPaymentList.cs:407` |  |  |
| `api/HisImpMestPropose/GetView` | T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuggestedPaymentList/Run/frmHisSuggestedPaymentList.cs:216` |  |  |
| `api/HisImpMestPropose/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuggestedPayment/Run/frmHisSuggestedPayment.cs:594` |  |  |
| `api/HisImpMestTypeUser/CopyByLoginname` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestTypeUser/UcImpMestTypeUser.cs:1205` |  |  |
| `api/HisImpMestTypeUser/CopyByType` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestTypeUser/UcImpMestTypeUser.cs:1293` |  |  |
| `api/HisImpMestTypeUser/Get` | T | Mos | Get | 6 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestCreate/UCImpMestCreate__Plus__Load.cs:552` |  |  |
| `api/HisImpMestUser/CreateOrReplace` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisRoleUser/Run/frmHisRoleUser.cs:652` |  |  |
| `api/HisImpMestUser/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisRoleUser/Run/frmHisRoleUser.cs:316` |  |  |
| `api/HisImpMestUser/GetView` | T | Mos | Get | 7 | `HIS/Plugins/HIS.Desktop.Plugins.HisRoleUser/Run/frmHisRoleUser.cs:1381` |  |  |
| `api/HisImpSource/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImpSource/frmHisImpSource.cs:298` | `HIS_IMP_SOURCE_CHANGELOCK` |  |
| `api/HisImpSource/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImpSource/frmHisImpSource.cs:534` | `HIS_IMP_SOURCE_CREATE` |  |
| `api/HisImpSource/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImpSource/frmHisImpSource.cs:368` | `HIS_IMP_SOURCE_DELETE` |  |
| `api/HisImpSource/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImpSource/HisRequestUriStore.cs:28` | `HIS_IMP_SOURCE_GET_VIEW` | hằng chưa thấy dùng |
| `api/HisImpSource/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImpSource/frmHisImpSource.cs:545` | `HIS_IMP_SOURCE_UPDATE` |  |
| `api/HisImpUserTemp/Create` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisRoleUser/Run/frmHisImpUserTempCreate.cs:171` | `IMP_USER_TEMP_CREATE` |  |
| `api/HisImpUserTemp/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ImpUserTemp/ImpUserTemp/frmImpUserTemp.cs:472` | `IMP_USER_TEMP_DELETE` |  |
| `api/HisImpUserTemp/Get` | K+T | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisRoleUser/Run/frmHisImpUserTempCreate.cs:215` | `IMP_USER_TEMP_GET` |  |
| `api/HisImpUserTemp/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ImpUserTemp/ImpUserTemp/frmInforImpUserTemp.cs:566` | `IMP_USER_TEMP_UPDATE` |  |
| `api/HisImpUserTempDt/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ImpUserTemp/ImpRequestUriStore.cs:36` | `IMP_USER_TEMP_DT_CREATE` | hằng chưa thấy dùng |
| `api/HisImpUserTempDt/Delete` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ImpUserTemp/ImpRequestUriStore.cs:33` | `IMP_USER_TEMP_DT_DELETE` | hằng chưa thấy dùng |
| `api/HisImpUserTempDt/Get` | K+T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisRoleUser/Run/frmHisRoleUser.cs:1659` | `IMP_USER_TEMP_DT_GET` |  |
| `api/HisImpUserTempDt/GetView` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ImpUserTemp/ImpUserTemp/frmInforImpUserTemp.cs:339` | `IMP_USER_TEMP_DT_GETVIEW` |  |
| `api/HisImpUserTempDt/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ImpUserTemp/ImpRequestUriStore.cs:34` | `IMP_USER_TEMP_DT_UPDATE` | hằng chưa thấy dùng |
| `api/HisInfusion/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InfusionList/HIS.Desktop.Plugins.InfusionList/frmInfusionCreate.cs:1204` |  |  |
| `api/HisInfusionSum/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InfusionList/HIS.Desktop.Plugins.InfusionList/InfusionCreate/InfusionCreateFactory.cs:76` |  |  |
| `api/HisInteractionReason/Changelock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InteractionReason/HisInteractionReason/frmHisInteractionReason.cs:688` | `HisInteractionReason_Changelock` |  |
| `api/HisInteractionReason/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InteractionReason/HisInteractionReason/frmHisInteractionReason.cs:281` | `HisInteractionReason_Create` |  |
| `api/HisInteractionReason/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InteractionReason/HisInteractionReason/frmHisInteractionReason.cs:752` | `HisInteractionReason_Delete` |  |
| `api/HisInteractionReason/Get` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InteractionReason/HisInteractionReason/frmHisInteractionReason.cs:369` | `HisInteractionReason_Get` |  |
| `api/HisInteractionReason/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InteractionReason/HisRequestUriStore.cs:30` | `HisInteractionReason_GetView` | hằng chưa thấy dùng |
| `api/HisInteractionReason/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InteractionReason/HisInteractionReason/frmHisInteractionReason.cs:297` | `HisInteractionReason_Update` |  |
| `api/HisInteractiveGrade/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InteractiveGrade/Run/frmInteractiveGrade.Process.cs:181` | `MOS_HIS_INTERACTIVE_GRADE_CHANGELOCK` |  |
| `api/HisInteractiveGrade/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InteractiveGrade/Run/frmInteractiveGrade.Process.cs:61` | `MOS_HIS_INTERACTIVE_GRADE_CREATE` |  |
| `api/HisInteractiveGrade/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InteractiveGrade/Run/frmInteractiveGrade.Process.cs:149` | `MOS_HIS_INTERACTIVE_GRADE_DELETE` |  |
| `api/HisInteractiveGrade/Get` | K | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.InteractiveGrade/Run/frmInteractiveGrade.GridControl.cs:90` | `MOS_HIS_INTERACTIVE_GRADE_GET` |  |
| `api/HisInteractiveGrade/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InteractiveGrade/Run/frmInteractiveGrade.Process.cs:71` | `MOS_HIS_INTERACTIVE_GRADE_UPDATE` |  |
| `api/HisInvoice/Cancel` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InvoiceBook/Popup/CancelInvoice/frmCancelInvoice.cs:108` | `HIS_INVOICE_CANCEL` |  |
| `api/HisInvoice/Get` | K | Mos | Get | 2 | `UC/HIS.UC.FormType/Config/HisFormTypeConfig.cs:171` | `HIS_INVOICE_GET` |  |
| `api/HisInvoice/UpdateInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBillInfoEdit/frmTransactionBillInfoEdit.cs:258` |  |  |
| `api/HisInvoiceBook/Get` | K | Mos | Get | 2 | `UC/HIS.UC.FormType/Config/HisFormTypeConfig.cs:194` | `HIS_INVOICE_BOOK_GET` |  |
| `api/HisInvoiceBook/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InvoiceBook/UCInvoiceBook_Event.cs:307` | `HIS_INVOICE_BOOK_UPDATE` |  |
| `api/HisInvoicePrint/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InvoiceBook/Popup/LogPrint/LogPrint.cs:148` | `HIS_INVOICE_PRINT_GET` |  |
| `api/HisKsk/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceKsk/UCServiceKsk.cs:420` |  |  |
| `api/HisKsk/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceKsk/UCServiceKsk.cs:2087` |  |  |
| `api/HisKsk/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceKsk/UCServiceKsk.cs:394` |  |  |
| `api/HisKsk/Get` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignService/AssignService/frmAssignService__InitCombo.cs:385` |  |  |
| `api/HisKsk/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceKsk/UCServiceKsk.cs:2095` |  |  |
| `api/HisKskAccess/AssignEmployee` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.KskContract/FormEmployeeAccess/frmEmployeeAccess.cs:246` |  |  |
| `api/HisKskAccess/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.KskContract/FormEmployeeAccess/frmEmployeeAccess.cs:110` |  |  |
| `api/HisKskContract/ChangeLock` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.KskContract/KskContract/frmKskContract.cs:1409` | `MOSHIS_KSK_CONTRACT_CHANGELOCK` |  |
| `api/HisKskContract/Create` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisKskContract/HIS.Desktop.Plugins.HisKskContract/HisKskContract/frmHisKskContract.cs:914` | `MOSHIS_KSK_CONTRACT_CREATE` |  |
| `api/HisKskContract/Delete` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisKskContract/HIS.Desktop.Plugins.HisKskContract/HisKskContract/frmHisKskContract.cs:827` | `MOSHIS_KSK_CONTRACT_DELETE` |  |
| `api/HisKskContract/GetView` | K+T | Mos | Get, GetAsync, GetRO | 12 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:147` | `MOSHIS_KSK_CONTRACT_GETVIEW` |  |
| `api/HisKskContract/Import` | T | Mos | PostRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportKsk/FormLoad/frmKsk.cs:1114` |  |  |
| `api/HisKskContract/ServiceEdit` | K | Mos | PostRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.KskServiceEditList/Worker/KskServiceEditWorker.cs:41` | `HIS_KSK_CONTRACT__SERVICE_EDIT` |  |
| `api/HisKskContract/Update` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisKskContract/HIS.Desktop.Plugins.HisKskContract/HisKskContract/frmHisKskContract.cs:925` | `MOSHIS_KSK_CONTRACT_UPDATE` |  |
| `api/HisKskDriver/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/Print/ExamServiceReqExcuteControl__Print___PhieuKiemTraKhamSucKhoeDinhKy.cs:192` |  |  |
| `api/HisKskDriver/GetView` | T | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisKskDriverCreate/Run/FormKskDriver_Process.cs:673` |  |  |
| `api/HisKskDriver/Sync` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisKskDriverCreate/Run/FormKskDriver_Process.cs:704` |  |  |
| `api/HisKskGeneral/Get` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.EnterKskInfomantion/frmEnterKskInfomantion.PrintProcess.cs:293` |  |  |
| `api/HisKskOccupational/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EnterKskInfomantion/frmEnterKskInfomantion.cs:323` |  |  |
| `api/HisKskOverEighteen/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/UCTreatmentList__Print___KSK.cs:663` |  |  |
| `api/HisKskProfile/GetView` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.KskSyncListQD831/UCKskSyncListQD831.cs:193` |  |  |
| `api/HisKskService/CopyByKsk` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceKsk/UCServiceKsk.cs:2491` |  |  |
| `api/HisKskService/CopyByService` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceKsk/UCServiceKsk.cs:2409` |  |  |
| `api/HisKskService/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImpKskService/frmImport.cs:609` |  |  |
| `api/HisKskService/Get` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignService/AssignService/frmAssignService.cs:10045` |  |  |
| `api/HisKskSync/GetKskData` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/ADO/ExcellDataADO.cs:307` |  |  |
| `api/HisKskSync/GetView` | T | Mos | GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.KskSyncList/UCKskSyncList.cs:350` |  |  |
| `api/HisKskSync/SaveSyncResult` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.KskSyncList/KskSyncProcessor.cs:919` |  |  |
| `api/HisKskUnderEighteen/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/UCTreatmentList__Print___KSK.cs:675` |  |  |
| `api/HisKskUnderSix/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/UCTreatmentList__Print___KSK.cs:687` |  |  |
| `api/HisKskUneiVaty/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EnterKskInfomantionVer2/Run/frmEnterKskInfomantionVer2___PrintMPS.cs:345` |  |  |
| `api/HisLicenseClass/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LicenseClass/LicenseClass/frmLicenseClass.cs:1154` | `MOSHIS_LICENSE_CLASS_CHANGELOCK` |  |
| `api/HisLicenseClass/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LicenseClass/LicenseClass/frmLicenseClass.cs:830` | `MOSHIS_LICENSE_CLASS_CREATE` |  |
| `api/HisLicenseClass/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LicenseClass/LicenseClass/frmLicenseClass.cs:737` | `MOSHIS_LICENSE_CLASS_DELETE` |  |
| `api/HisLicenseClass/Get` | K+T | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LicenseClass/LicenseClass/frmLicenseClass.cs:323` | `MOSHIS_LICENSE_CLASS_GET` |  |
| `api/HisLicenseClass/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LicenseClass/HisRequestUriStore.cs:32` | `MOSHIS_LICENSE_CLASS_GETVIEW` | hằng chưa thấy dùng |
| `api/HisLicenseClass/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LicenseClass/LicenseClass/frmLicenseClass.cs:846` | `MOSHIS_LICENSE_CLASS_UPDATE` |  |
| `api/HisLiquExpMest/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AllocateLiquExpMestCreate/UCAllocateLiquExpMestCreate.cs:883` | `MOSHIS_LIQU_EXP_MEST_CREATE` |  |
| `api/HisLiquExpMest/GetView` | K | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AllocateLiquExpMestCreate/UCAllocateLiquExpMestCreate_Print.cs:131` | `MOSHIS_LIQU_EXP_MEST_GETVIEW` |  |
| `api/HisLocationStore/Changelock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LocationTreatment/LocationTreatment/frmLocationTreatment.cs:950` |  |  |
| `api/HisLocationStore/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LocationTreatment/LocationTreatment/frmLocationTreatment.cs:551` |  |  |
| `api/HisLocationStore/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LocationTreatment/LocationTreatment/frmLocationTreatment.cs:1015` |  |  |
| `api/HisLocationStore/Get` | T | Mos | Get, GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LocationTreatment/LocationTreatment/frmLocationTreatment.cs:256` |  |  |
| `api/HisLocationStore/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LocationTreatment/LocationTreatment/frmLocationTreatment.cs:561` |  |  |
| `api/HisLostExpMest/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AllocateLostExpMestCreate/UCAllocateLostExpMestCreate.cs:891` | `MOSHIS_LOST_EXP_MEST_CREATE` |  |
| `api/HisLostExpMest/GetView` | K | Mos | Get | 5 | `HIS/Plugins/HIS.Desktop.Plugins.AllocateLostExpMestCreate/Popup/frmHoiDong.cs:513` | `MOSHIS_LOST_EXP_MEST_GETVIEW` |  |
| `api/HisMachine/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1408` | `MOSHIS_HIS_MACHINE_GROUP_CHANGE_LOCK` |  |
| `api/HisMachine/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:680` | `MOSHIS_HIS_MACHINE_CREATE` |  |
| `api/HisMachine/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachineImport/HisMachineImport/frmHisMachineImport.cs:575` |  |  |
| `api/HisMachine/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1487` | `MOSHIS_HIS_MACHINE_DELETE` |  |
| `api/HisMachine/Get` | K+T | Mos | Get, GetAsync, GetRO | 13 | `HIS/Plugins/HIS.Desktop.Plugins.BrowseExportTicket/frmBrowseExportTicket.cs:5332` | `MOSHIS_HIS_MACHINE_GET` (+1) |  |
| `api/HisMachine/GetCounter` | T | Mos | Get, GetAsync | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:10210` |  |  |
| `api/HisMachine/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:691` | `MOSHIS_HIS_MACHINE_UPDATE` |  |
| `api/HisMachineInspection/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachineInspection/HisMachineInspection/frmHisMachineInspection.cs:990` | `URI_CHANGE_LOCK` |  |
| `api/HisMachineInspection/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachineInspection/HisMachineInspection/frmHisMachineInspection.cs:862` | `URI_CREATE` |  |
| `api/HisMachineInspection/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachineInspection/HisMachineInspection/frmHisMachineInspection.cs:780` | `URI_DELETE` |  |
| `api/HisMachineInspection/GetView` | K | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachineInspection/HisMachineInspection/frmHisMachineInspection.cs:327` | `URI_GET` |  |
| `api/HisMachineInspection/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachineInspection/HisMachineInspection/frmHisMachineInspection.cs:872` | `URI_UPDATE` |  |
| `api/HisMachineServMaty/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachineServMaty/UCHisMachineServMaty.cs:283` |  |  |
| `api/HisManufacturer/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisManufacturer/HIS.Desktop.Plugins.HisPackingType/HisManufacturer/frmHisManufacturer.cs:1098` | `MOSHIS_MANUFACTURER_CHANGE_LOCK` |  |
| `api/HisManufacturer/CreateList` | K+T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportMedicineType/FormLoad/frmWarning.cs:231` | `MOSHIS_HIS_MANUFACTURER_CREATE_LIST` |  |
| `api/HisManufacturer/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisManufacturer/HIS.Desktop.Plugins.HisPackingType/HisManufacturer/frmHisManufacturer.cs:643` | `MOSHIS_MANUFACTURER_DELETE` |  |
| `api/HisManufacturer/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisManufacturer/HIS.Desktop.Plugins.HisPackingType/HisManufacturer/frmHisManufacturer.cs:733` | `MOSHIS_MANUFACTURER_UPDATE` |  |
| `api/HisMaterial/Get` | K+T | Mos | Get | 36 | `HIS/Plugins/HIS.Desktop.Plugins.AnticipateCreate/UCAnticipateCreate.cs:1696` | `HIS_MATERIAL_GET` |  |
| `api/HisMaterial/GetIn2StockMaterial` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestChmsCreate/UCExpMestChmsCreate.cs:1110` |  |  |
| `api/HisMaterial/GetInStockMaterial` | K+T | Mos | Get | 8 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestChmsUpdate/frmExpMestChmsUpdate.cs:559` | `MOSHIS_MATERIAL_GET_IN_STOCK_MATERIAL` |  |
| `api/HisMaterial/GetView2` | K | — | — | 1 | `UC/HIS.UC.FormType/RequestUriStore.cs:516` | `HIS_MATERIAL_GETVIEW2` | hằng chưa thấy dùng |
| `api/HisMaterial/ReturnAvailable` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockSummary/UCMediStockSummary__Plus__Tree.cs:946` | `RETURN_AVAILABLE_MATERIAL` |  |
| `api/HisMaterial/Unlock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockSummary/UCMediStockSummary__Plus__Tree.cs:1161` |  | khác hoa thường với `api/HisMaterial/UnLock` trong kho chung |
| `api/HisMaterialBean/Get` | K | Mos | Get | 14 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/AssignPrescription/frmAssignPrescription__Load.cs:1317` | `HIS_MATERIAL_BEAN__GET` |  |
| `api/HisMaterialBean/GetView` | K+T | Mos | Get | 8 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/AssignPrescription/frmAssignPrescription__Load.cs:1299` | `HIS_MATERIAL_BEAN_GETVIEW` (+1) |  |
| `api/HisMaterialBean/GetView1` | K+T | Mos | Get | 9 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionKidney/AssignPrescription/frmAssignPrescription__Load.cs:1217` | `HIS_MATERIAL_BEAN__GET_VIEW1` |  |
| `api/HisMaterialBean/Release` | K | Mos | Post | 14 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/Worker/TakeOrReleaseBeanWorker.cs:816` | `HIS_MATERIAL_BEAN__RELEASE` (+1) |  |
| `api/HisMaterialBean/ReleaseAll` | K+T | Mos | Post | 16 | `HIS/Plugins/HIS.Desktop.Plugins.PharmacyCashier/frmPharmacyCashier__Process.cs:476` | `HIS_MATERIAL_BEAN__RELEASEBEANALL` |  |
| `api/HisMaterialBean/ReleaseByMaterial` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/RequestUriStore.cs:86` | `HIS_MATERIAL_BEAN__RELEASEBEAN_BY_MATERIAL` | hằng chưa thấy dùng |
| `api/HisMaterialBean/Take` | K+T | Mos | Post | 13 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleCreate/UCExpMestSaleCreate.cs:829` | `HIS_MATERIAL_BEAN__TAKEBEAN` |  |
| `api/HisMaterialBean/TakeByMaterial` | K | ? | — | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/Worker/TakeOrReleaseBeanWorker.cs:312` | `HIS_MATERIAL_BEAN__TAKEBEAN_BY_MATERIAL` |  |
| `api/HisMaterialBean/TakeBySerialAndPatientType` | K | ? | — | 6 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/Worker/TakeOrReleaseBeanWorker.cs:45` | `HIS_MATERIAL_BEAN__TAKEBEAN_BY_SERIALANDPATIENTTYPE` |  |
| `api/HisMaterialBean/TakeList` | K+T | Mos | Post | 15 | `HIS/Plugins/HIS.Desktop.Plugins.PharmacyCashier/frmPharmacyCashier__Process.cs:571` | `HIS_MATERIAL_BEAN__TAKEBEANLIST` |  |
| `api/HisMaterialPaty/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMaterialPaty/HisMaterialPaty/frmHisMaterialPaty.cs:1457` | `HIS_MATERIAL_PATY_CHANGELOCK` |  |
| `api/HisMaterialPaty/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMaterialPaty/HisMaterialPaty/frmHisMaterialPaty.cs:1069` | `HIS_MATERIAL_PATY_CREATE` |  |
| `api/HisMaterialPaty/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Import/FormLoad/frmMaterialPaty.cs:296` |  |  |
| `api/HisMaterialPaty/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMaterialPaty/HisMaterialPaty/frmHisMaterialPaty.cs:1515` | `HIS_MATERIAL_PATY_DELETE` |  |
| `api/HisMaterialPaty/Get` | K+T | Mos | Get | 12 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestCreate/UCImpMestCreate.cs:1452` | `HIS_MATERIAL_PATY_GET` |  |
| `api/HisMaterialPaty/GetOfLast` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestCreate/UCImpMestCreate__Plus__TreeList.cs:1528` |  |  |
| `api/HisMaterialPaty/GetView` | K+T | Mos | Get, GetRO | 7 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestChmsCreate/UCExpMestChmsCreate__Plus__Button.cs:1226` | `HIS_MATERIAL_PATY_GETVIEW` |  |
| `api/HisMaterialPaty/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMaterialPaty/HisMaterialPaty/frmHisMaterialPaty.cs:1080` | `HIS_MATERIAL_PATY_UPDATE` |  |
| `api/HisMaterialType/ChangeLock` | K | — | — | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MaterialTypeCreateParent/HisRequestUriStore.cs:29` | `ChangeLock` | hằng chưa thấy dùng |
| `api/HisMaterialType/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportMaterialType/FormLoad/frmMaterialType.cs:209` |  |  |
| `api/HisMaterialType/CreateParent` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MaterialTypeCreateParent/MaterialTypeCreateParent/frmMaterialTypeCreateParent.cs:346` | `CreateParent` |  |
| `api/HisMaterialType/Delete` | K | — | — | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MaterialTypeCreateParent/HisRequestUriStore.cs:30` | `Delete` | hằng chưa thấy dùng |
| `api/HisMaterialType/GetInHospitalMaterialType` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleCreate/FormInStock/FormMediMateInStock.cs:123` |  |  |
| `api/HisMaterialType/GetInStockMaterialTypeWithBaseInfo` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RadixChangeCabinet/UCRadixChangeCabinet.cs:240` |  |  |
| `api/HisMaterialType/GetInStockMaterialTypeWithImpStock` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestChmsCreate/UCExpMestChmsCreate__Plus__Button.cs:2904` |  |  |
| `api/HisMaterialType/GetPriceLists` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExportMediMatePriceList/frmExportPriceList.cs:333` |  |  |
| `api/HisMaterialType/GetViewDynamic` | K | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.AnticipateCreateV2/UCAnticipateCreateV2__BhytInfo.cs:199` | `HIS_MATERIAL_TYPE_GET_VIEW_DYNAMIC` |  |
| `api/HisMaterialType/Lock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MaterialType/Form/frmLock.cs:98` |  |  |
| `api/HisMaterialType/Unlock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MaterialType/MaterialTypeList/UCMaterialTypeList.cs:695` |  |  |
| `api/HisMaterialType/UpdateMap` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MaterialTypeCreate/MaterialTypeCreate/frmMaterialTypeCreate.cs:3930` |  |  |
| `api/HisMaterialType/UpdateSdo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MaterialTypeCreate/MaterialTypeCreate/frmMaterialTypeCreate.cs:1690` |  |  |
| `api/HisMaterialTypeMap/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMaterialTypeMap/HisMatarialTypeMap/frmHisMaterialTypeMap.cs:873` | `URI_CHANGE_LOCK` |  |
| `api/HisMaterialTypeMap/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMaterialTypeMap/HisMatarialTypeMap/frmHisMaterialTypeMap.cs:787` | `URI_CREATE` |  |
| `api/HisMaterialTypeMap/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMaterialTypeMap/HisMatarialTypeMap/frmHisMaterialTypeMap.cs:704` | `URI_DELETE` |  |
| `api/HisMaterialTypeMap/Get` | K+T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MaterialTypeCreate/MaterialTypeCreate/frmMaterialTypeCreate.cs:551` | `URI_GET` |  |
| `api/HisMaterialTypeMap/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMaterialTypeMap/HisMatarialTypeMap/frmHisMaterialTypeMap.cs:797` | `URI_UPDATE` |  |
| `api/HisMatyAvailable/GetView` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestDepaCreate/UCExpMestDepaCreate.cs:827` |  | chỉ có trong dòng chú thích |
| `api/HisMatyMaty/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MatyMaty/frmMatyMaty.cs:533` |  |  |
| `api/HisMatyMaty/DeleteList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MatyMaty/Change/frmChangePrepa.cs:315` |  |  |
| `api/HisMatyMaty/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MatyMaty/Change/frmChangePrepa.cs:169` |  |  |
| `api/HisMatyMaty/UpdateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MatyMaty/Change/frmChangePrepa.cs:319` |  |  |
| `api/HisMedicalAssessment/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalAssessment/frmHisMedicalAssessment.cs:1231` |  |  |
| `api/HisMedicalAssessment/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalAssessment/frmHisMedicalAssessment.cs:783` |  |  |
| `api/HisMedicalAssessment/GetView` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD130/UCExportXml.cs:2863` |  |  |
| `api/HisMedicalAssessment/Save` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalAssessment/frmHisMedicalAssessment.cs:1035` |  |  |
| `api/HisMedicalContract/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractList/HisMedicalContractList/UCHisMedicalContractList.cs:508` |  |  |
| `api/HisMedicalContract/CreateSdo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractCreate/Run/FormHisMedicalContractCreate.cs:1382` |  |  |
| `api/HisMedicalContract/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractList/HisMedicalContractList/UCHisMedicalContractList.cs:482` |  |  |
| `api/HisMedicalContract/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractCreate/Run/FormHisMedicalContractCreate_Load.cs:1210` |  |  |
| `api/HisMedicalContract/GetView` | K+T | Mos | Get, GetRO | 9 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractCreate/Run/FormHisMedicalContractCreate_Print.cs:91` | `MOS_HIS_MEDICAL_CONTRACT_GETVIEW` |  |
| `api/HisMedicalContract/Import` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractImport/Run/frmHisMedicalContractImport.Process.cs:195` | `MOS_HIS_MEDICAL_CONTRACT_IMPORT` |  |
| `api/HisMedicalContract/UpdateSdo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractCreate/Run/FormHisMedicalContractCreate.cs:1378` |  |  |
| `api/HisMedicine/Get` | K+T | Mos | Get | 35 | `HIS/Plugins/HIS.Desktop.Plugins.AnticipateCreate/UCAnticipateCreate.cs:1710` | `HIS_MEDICINE_GET` |  |
| `api/HisMedicine/get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestCreate/UCImpMestCreate__Plus__Update.cs:460` |  |  |
| `api/HisMedicine/GetIn2StockMedicine` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestChmsCreate/UCExpMestChmsCreate.cs:814` |  |  |
| `api/HisMedicine/GetInStockMedicine` | K+T | Mos | Get | 12 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestChmsUpdate/frmExpMestChmsUpdate.cs:446` | `MOSHIS_MEDICINE_GET_IN_STOCK_MEDICINE` |  |
| `api/HisMedicine/GetView2` | K | — | — | 1 | `UC/HIS.UC.FormType/RequestUriStore.cs:517` | `HIS_MEDICINE_GETVIEW2` | hằng chưa thấy dùng |
| `api/HisMedicine/ReturnAvailable` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockSummary/UCMediStockSummary__Plus__Tree.cs:831` | `RETURN_AVAILABLE_MEDICINE` |  |
| `api/HisMedicine/Unlock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediStockSummary/UCMediStockSummary__Plus__Tree.cs:1070` |  | khác hoa thường với `api/HisMedicine/UnLock` trong kho chung |
| `api/HisMedicine/UpdateSdo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineUpdate/FormMedicineUpdate.cs:1003` |  |  |
| `api/HisMedicineAcinType/Get` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SetupMedicineTypeWithAcin/HisRequestUriStore.cs:30` | `HIS_MEDICINE_TYPE_ACIN_GET` | hằng chưa thấy dùng |
| `api/HisMedicineBean/Get` | K | Mos | Get | 12 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionKidney/AssignPrescription/frmAssignPrescription__Load.cs:976` | `HIS_MEDICINE_BEAN__GET` |  |
| `api/HisMedicineBean/GetView` | K | Mos | Get | 7 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/AssignPrescription/frmAssignPrescription__Load.cs:1281` | `HIS_MEDICINE_BEAN_GETVIEW` (+1) |  |
| `api/HisMedicineBean/GetView1` | K+T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionKidney/AssignPrescription/frmAssignPrescription__Load.cs:1201` | `HIS_MEDICINE_BEAN__GET_VIEW1` |  |
| `api/HisMedicineBean/Release` | K | Mos | Post | 14 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/Worker/TakeOrReleaseBeanWorker.cs:815` | `HIS_MEDICINE_BEAN__RELEASE` (+1) |  |
| `api/HisMedicineBean/ReleaseAll` | K+T | Mos | Post | 16 | `HIS/Plugins/HIS.Desktop.Plugins.PharmacyCashier/frmPharmacyCashier__Process.cs:470` | `HIS_MEDICINE_BEAN__RELEASEBEANALL` |  |
| `api/HisMedicineBean/ReleaseByMedicine` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/RequestUriStore.cs:85` | `HIS_MEDICINE_BEAN__RELEASEBEAN_BY_MEDICINE` | hằng chưa thấy dùng |
| `api/HisMedicineBean/Take` | K+T | Mos | Post | 13 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleCreate/UCExpMestSaleCreate.cs:771` | `HIS_MEDICINE_BEAN__TAKEBEAN` |  |
| `api/HisMedicineBean/TakeByMedicine` | K | ? | — | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/Worker/TakeOrReleaseBeanWorker.cs:312` | `HIS_MEDICINE_BEAN__TAKEBEAN_BY_MEDICINE` |  |
| `api/HisMedicineBean/TakeList` | K+T | Mos | Post | 15 | `HIS/Plugins/HIS.Desktop.Plugins.PharmacyCashier/frmPharmacyCashier__Process.cs:516` | `HIS_MEDICINE_BEAN__TAKEBEANLIST` |  |
| `api/HisMedicineGroup/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineGroup/HisMedicineGroup/frmHisMedicineGroup.cs:1216` | `MOSHIS_MEDICINE_GROUP_CHANGELOCK` |  |
| `api/HisMedicineGroup/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineGroup/HisMedicineGroup/frmHisMedicineGroup.cs:873` | `MOSHIS_MEDICINE_GROUP_CREATE` |  |
| `api/HisMedicineGroup/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineGroup/HisMedicineGroup/frmHisMedicineGroup.cs:793` | `MOSHIS_MEDICINE_GROUP_DELETE` |  |
| `api/HisMedicineGroup/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineGroup/HisMedicineGroup/frmHisMedicineGroup.cs:883` | `MOSHIS_MEDICINE_GROUP_UPDATE` |  |
| `api/HisMedicineInteractive/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/Worker/ValidAcinInteractiveWorker.cs:434` |  |  |
| `api/HisMedicineLine/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineLine/HIS.Desktop.Plugins.HisMedicineLine/HisMedicineLine/frmHisMedicineLine.cs:645` | `MOSHIS_MEDICINE_LINE_DELETE` |  |
| `api/HisMedicineLine/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineLine/HIS.Desktop.Plugins.HisMedicineLine/HisMedicineLine/frmHisMedicineLine.cs:740` | `MOSHIS_MEDICINE_LINE_UPDATE` |  |
| `api/HisMedicinePaty/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicinePaty/HisMedicinePaty/frmHisMedicinePaty.cs:1466` | `HIS_MEDICINE_PATY_CHANGELOCK` |  |
| `api/HisMedicinePaty/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicinePaty/HisMedicinePaty/frmHisMedicinePaty.cs:1076` | `HIS_MEDICINE_PATY_CREATE` |  |
| `api/HisMedicinePaty/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Import/FormLoad/frmMedicinePaty.cs:300` |  |  |
| `api/HisMedicinePaty/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicinePaty/HisMedicinePaty/frmHisMedicinePaty.cs:1527` | `HIS_MEDICINE_PATY_DELETE` |  |
| `api/HisMedicinePaty/GetOfLast` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ImpMestCreate/UCImpMestCreate__Plus__TreeList.cs:1523` |  |  |
| `api/HisMedicinePaty/GetView` | K+T | Mos | Get, GetRO | 7 | `HIS/Plugins/HIS.Desktop.Plugins.DispenseMedicine/frmDispenseMedicine__Edit.cs:243` | `HIS_MEDICINE_PATY_GETVIEW` |  |
| `api/HisMedicinePaty/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicinePaty/HisMedicinePaty/frmHisMedicinePaty.cs:1088` | `HIS_MEDICINE_PATY_UPDATE` |  |
| `api/HisMedicineService/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineTypeCreate/Popup/frmDieuChinhLieu.cs:732` |  |  |
| `api/HisMedicineService/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription.cs:2809` |  |  |
| `api/HisMedicineType/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportMedicineType/FormLoad/frmMedicineType.cs:390` |  |  |
| `api/HisMedicineType/CreateParent` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineTypeCreateParent/MedicineTypeCreateParent/frmMedicineTypeCreateParent.cs:538` | `CreateParent` |  |
| `api/HisMedicineType/GetInHospitalMedicineType` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleCreate/FormInStock/FormMediMateInStock.cs:151` |  |  |
| `api/HisMedicineType/GetInStockMedicineTypeWithBaseInfo` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RadixChangeCabinet/UCRadixChangeCabinet.cs:233` |  |  |
| `api/HisMedicineType/GetInStockMedicineTypeWithImpStock` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestChmsCreate/UCExpMestChmsCreate__Plus__Button.cs:2854` |  |  |
| `api/HisMedicineType/GetPriceLists` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExportMediMatePriceList/frmExportPriceList.cs:308` |  |  |
| `api/HisMedicineType/GetViewDynamic` | K | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.AnticipateCreateV2/UCAnticipateCreateV2__BhytInfo.cs:190` | `HIS_MEDICINE_TYPE_GET_VIEW_DYNAMIC` |  |
| `api/HisMedicineType/Lock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineType/Form/frmLock.cs:106` |  |  |
| `api/HisMedicineType/Unlock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineType/MedicineTypeList/UCMedicineTypeList.cs:862` |  |  |
| `api/HisMedicineTypeAcin/CreateList` | K+T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineTypeAcin/frmHisMedicineTypeAcin.cs:491` | `HIS_MEDICINE_TYPE_ACIN_CREATE_LIST` |  |
| `api/HisMedicineTypeAcin/DeleteList` | K+T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineTypeAcin/frmHisMedicineTypeAcin.cs:509` | `HIS_MEDICINE_TYPE_ACIN_DELETE_LIST` |  |
| `api/HisMedicineTypeRoom/CopyByMedicineType` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineTypeRoom/UCMedicineTypeRoom.cs:1413` |  |  |
| `api/HisMedicineTypeRoom/CopyByRoom` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineTypeRoom/UCMedicineTypeRoom.cs:1494` |  |  |
| `api/HisMedicineTypeRoom/Get` | T | Mos | GetAsync | 2 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:295` |  |  |
| `api/HisMedicineTypeTut/Create` | K | Mos | Post | 8 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/AssignPrescription/frmAssignPrescription.cs:1011` | `HIS_MEDICINE_TYPE_TUT_CREATE` |  |
| `api/HisMedicineTypeTut/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineTypeTut/frmHisMedicineTypeTut.cs:721` |  |  |
| `api/HisMedicineTypeTut/Update` | K | — | — | 7 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/RequestUriStore.cs:62` | `HIS_MEDICINE_TYPE_TUT_UPDATE` | hằng chưa thấy dùng |
| `api/HisMedicineUseForm/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineUseForm/HIS.Desktop.Plugins.HisMedicineUseForm/HisMedicineUseForm/frmHisMedicineUseForm.cs:1115` | `MOSHIS_MEDICINE_USE_FORM_GROUP_CHANGE_LOCK` |  |
| `api/HisMedicineUseForm/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineUseForm/HIS.Desktop.Plugins.HisMedicineUseForm/HisMedicineUseForm/frmHisMedicineUseForm.cs:690` | `MOSHIS_MEDICINE_USE_FORM_DELETE` |  |
| `api/HisMedicineUseForm/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineUseForm/HIS.Desktop.Plugins.HisMedicineUseForm/HisMedicineUseForm/frmHisMedicineUseForm.cs:788` | `MOSHIS_MEDICINE_USE_FORM_UPDATE` |  |
| `api/HisMediContractMaty/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractList/DetailForm/frmDetail.cs:378` |  |  |
| `api/HisMediContractMaty/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractCreate/Run/FormHisMedicalContractCreate_Load.cs:1230` |  |  |
| `api/HisMediContractMaty/GetView` | T | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractCreate/Run/FormHisMedicalContractCreate_Print.cs:111` |  |  |
| `api/HisMediContractMety/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractList/DetailForm/frmDetail.cs:312` |  |  |
| `api/HisMediContractMety/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractCreate/Run/FormHisMedicalContractCreate_Load.cs:1306` |  |  |
| `api/HisMediContractMety/GetView` | T | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractCreate/Run/FormHisMedicalContractCreate_Print.cs:105` |  |  |
| `api/HisMediOrg/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediOrg/HisMediOrg/frmHisMediOrg.cs:1504` | `MOSHIS_MEDI_ORG_CHANGE_LOCK` |  |
| `api/HisMediOrg/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediOrg/HisMediOrg/frmHisMediOrg.cs:1063` | `MOSHIS_MEDI_ORG_CREATE` |  |
| `api/HisMediOrg/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediOrg/HisMediOrg/frmHisMediOrg.cs:975` | `MOSHIS_MEDI_ORG_DELETE` |  |
| `api/HisMediOrg/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediOrg/HisMediOrg/frmHisMediOrg.cs:1073` | `MOSHIS_MEDI_ORG_UPDATE` |  |
| `api/HisMediPart/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediPartList/HisMediPartList/frmHisMediPartList.cs:268` | `HIS_MEDI_PART_CHANGELOCK` |  |
| `api/HisMediPart/Create` | K | Mos | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediPartList/HisMediPartList/frmHisMediPartList.cs:562` | `HIS_MEDI_PART_CREATE` |  |
| `api/HisMediPart/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediPartList/HisMediPartList/frmHisMediPartList.cs:323` | `HIS_MEDI_PART_DELETE` |  |
| `api/HisMediPart/Get` | K | Mos | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediPartList/HisMediPartList/frmHisMediPartList.cs:614` | `HIS_MEDI_PART_GET` |  |
| `api/HisMediPart/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediPartList/HisMediPartList/frmHisMediPartList.cs:471` | `HIS_MEDI_PART_GET_VIEW` |  |
| `api/HisMediPart/Update` | K | Mos | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediPartList/HisMediPartList/frmHisMediPartList.cs:577` | `HIS_MEDI_PART_UPDATE` |  |
| `api/HisMediReact/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediReactCreate/HIS.Desktop.Plugins.MediReactCreate/frmMediReactCreate.cs:737` |  |  |
| `api/HisMediReactSum/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediReactSum/frmMediReactSum.cs:590` |  |  |
| `api/HisMediReactSum/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediReactSum/frmMediReactSum.cs:708` |  |  |
| `api/HisMediReactSum/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediReactCreate/HIS.Desktop.Plugins.MediReactCreate/MediReactCreate/MediReactCreateFactory.cs:71` |  |  |
| `api/HisMediReactSum/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediReactSum/frmMediReactSum.cs:214` |  |  |
| `api/HisMediReactSum/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MediReactSum/frmMediReactSum.cs:582` |  |  |
| `api/HisMediReactType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediReactType/HisMediReactType/frmHisMediReactType.cs:1098` | `MOSHIS_MEDI_REACT_TYPE_CHANGE_LOCK` |  |
| `api/HisMediReactType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediReactType/HisMediReactType/frmHisMediReactType.cs:803` | `MOSHIS_MEDI_REACT_TYPE_CREATE` |  |
| `api/HisMediReactType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediReactType/HisMediReactType/frmHisMediReactType.cs:721` | `MOSHIS_MEDI_REACT_TYPE_DELETE` |  |
| `api/HisMediReactType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMediReactType/HisMediReactType/frmHisMediReactType.cs:813` | `MOSHIS_MEDI_REACT_TYPE_UPDATE` |  |
| `api/HisMediRecord/Get` | K+T | Mos | Get, GetAsync | 12 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl.cs:2603` | `HIS_MEDI_RECORD_GET` |  |
| `api/HisMediRecord/GetView1` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStoreV2/UCMedicalStoreV2.cs:2201` |  |  |
| `api/HisMediRecord/GetView2` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStoreV2/UCMedicalStoreV2.cs:3408` |  |  |
| `api/HisMediRecord/Store` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStoreV2/UCMedicalStoreV2.cs:2710` |  |  |
| `api/HisMediRecord/StoreList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStoreV2/UCMedicalStoreV2.cs:3005` |  |  |
| `api/HisMediRecord/UnStore` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStoreV2/UCMedicalStoreV2.cs:2747` |  |  |
