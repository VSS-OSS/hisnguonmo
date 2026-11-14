# Phụ lục URI ngoài danh mục — HIS phần 4/4

> Phạm vi: 560 URI, từ `api/HisServiceMachine/CopyByMachine` đến `api/HisWorkPlace/Update` · Nguồn: kho URI riêng của module và chuỗi URI viết thẳng tại chỗ gọi · Mức xác minh: Sinh tự động từ nguồn ngày 28/10/2026; cột Kênh và Lời gọi chỉ lấy từ những chỗ gọi khớp mẫu tìm kiếm

Đây là phụ lục dữ liệu của [05-api-extra.md](05-api-extra.md). Ý nghĩa các cột, cách sinh lại và giới hạn xem ở file đó. Sắp theo URI, không phân biệt hoa thường.

## Danh sách

| URI | Nguồn | Kênh | Lời gọi | Số file | Vị trí tiêu biểu | Hằng | Ghi chú |
|---|---|---|---|---|---|---|---|
| `api/HisServiceMachine/CopyByMachine` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceMachine/UCServiceMachine.cs:1473` |  |  |
| `api/HisServiceMachine/CopyByService` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceMachine/UCServiceMachine.cs:1391` |  |  |
| `api/HisServiceMachine/Get` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.BrowseExportTicket/frmBrowseExportTicket_Blood.cs:795` |  |  |
| `api/HisServiceMaty/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__Process.cs:2456` | `HIS_SERVICE_MATY__GET` |  |
| `api/HisServiceMety/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__Process.cs:2451` | `HIS_SERVICE_METY__GET` |  |
| `api/HisServiceNumOrder/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk/HisServiceNumOrderExecute/frmHisServiceNumOrderExecute.cs:1171` | `MOSHIS_CASHIER_ROOM_CHANGELOCK` |  |
| `api/HisServiceNumOrder/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk/HisServiceNumOrderExecute/frmHisServiceNumOrderExecute.cs:866` | `MOSHIS_CASHIER_ROOM_CREATE` |  |
| `api/HisServiceNumOrder/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk/HisServiceNumOrderExecute/frmHisServiceNumOrderExecute.cs:793` | `MOSHIS_CASHIER_ROOM_DELETE` |  |
| `api/HisServiceNumOrder/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk/HisServiceNumOrderExecute/frmHisServiceNumOrderExecute.cs:702` | `MOSHIS_CASHIER_ROOM_GET` |  |
| `api/HisServiceNumOrder/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk/HisServiceNumOrderExecute/frmHisServiceNumOrderExecute.cs:390` | `MOSHIS_CASHIER_ROOM_GETVIEW` |  |
| `api/HisServiceNumOrder/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceNumOrderExecute/HIS.Desktop.Plugins.HisDesk/HisServiceNumOrderExecute/frmHisServiceNumOrderExecute.cs:885` | `MOSHIS_CASHIER_ROOM_UPDATE` |  |
| `api/HisServicePaty/CreateList` | T | Mos | Post | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportServicePaty/FormLoad/frmServicePaty.cs:847` |  |  |
| `api/HisServicePaty/Delete` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisServicePatyList/frmHisServicePatyList.cs:2934` |  |  |
| `api/HisServicePaty/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.BrowseExportTicket/frmBrowseExportTicket_Blood.cs:100` |  |  |
| `api/HisServiceRati/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisService/frmServiceRati/frmServiceRati.cs:155` |  |  |
| `api/HisServiceRati/Get` | T | Mos | Get, GetAsync | 3 | `HIS/Plugins/HIS.Desktop.Plugins.AssignNutrition/AssignNutrition/frmAssignNutrition.cs:273` |  |  |
| `api/HisServiceReq/AssignNoneMediService` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignNoneMediService/AssignService/frmAssignService__Save.cs:230` |  |  |
| `api/HisServiceReq/AssignService` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAssignBlood/RequestUriStore.cs:40` | `HIS_SERVICE_REQ__ASSIGN_SERVICE` | hằng chưa thấy dùng |
| `api/HisServiceReq/AssignServiceByInstructionTimes` | K+T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed.cs:7210` | `HIS_SERVICE_REQ__ASSIGN_SERVICE` |  |
| `api/HisServiceReq/AssignTestForBlood` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignServiceTest/AssignService/frmAssignService.cs:2057` | `HIS_TEST_SERVICE_REQ_CREATEFORBLOODEXPORT` (+1) |  |
| `api/HisServiceReq/BloodPresUpdate` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAssignBlood/frmHisAssignBlood.cs:2941` | `HIS_SERVICE_REQ__BLOOD_UPDATE` |  |
| `api/HisServiceReq/ChangeMain` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmServiceReqList.cs:6637` |  |  |
| `api/HisServiceReq/CheckAssignSimultaneity` | T | Mos | Post | 12 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed.cs:2359` |  |  |
| `api/HisServiceReq/CheckPharmacology` | K | Mos | Post | 8 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/AssignPrescription/frmAssignPrescription__Save.cs:242` | `HIS_SERVICE_REQ__CHECK_PHARMACOLOGY` |  |
| `api/HisServiceReq/CheckSereTimes` | T | Mos | Post | 13 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed.cs:2318` |  |  |
| `api/HisServiceReq/CheckSurgSimultaneily` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/UCServiceExecute.cs:5180` |  |  |
| `api/HisServiceReq/CreateByBedLog` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BedHistory/FormBedHistory.cs:4972` |  |  |
| `api/HisServiceReq/CreateCombo` | K | — | — | 1 | `UC/HIS.UC.FormType/RequestUriStore.cs:324` | `HIS_SERVICE_REQ_CREATE_COMBO` | hằng chưa thấy dùng |
| `api/HisServiceReq/ExamAddition` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceAdd/FormExamServiceAdd.cs:739` | `HIS_SERVICE_REQ__EXAM_ADDITION` |  |
| `api/HisServiceReq/ExamChange` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.UpdateExamServiceReq/frmUpdateExamServiceReq.cs:396` |  |  |
| `api/HisServiceReq/ExamRegisterKiosk` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterExamKiosk/Popup/RegisterExamKiosk/frmRegisterExamKiosk.cs:1380` |  |  |
| `api/HisServiceReq/ExamUpdate` | T | Mos | Post, PostAsync | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl.cs:4187` |  |  |
| `api/HisServiceReq/ExpPresCreateByConfig` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/ReqChangeService/FormKeThuoc.cs:143` |  |  |
| `api/HisServiceReq/FinishWithTime` | T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl.cs:4499` |  |  |
| `api/HisServiceReq/GetAttachAssignPrint` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction__Plus__Button.cs:462` |  |  |
| `api/HisServiceReq/GetCount` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom___Load.cs:3491` |  |  |
| `api/HisServiceReq/GetDynamic` | K+T | Mos | Get, GetAsync, GetRO | 10 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed.cs:2809` | `HIS_SERVICE_REQ_GET_DYNAMIC` |  |
| `api/HisServiceReq/GetEstimateWaiting` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintServiceReq/PrintServiceReqProcessor.cs:1479` |  |  |
| `api/HisServiceReq/GetLView` | K+T | Mos | Get, GetAsync, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom___CallPatient.cs:371` | `HIS_SERVICE_REQ_GET_LVIEW` |  |
| `api/HisServiceReq/GetLView1` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AllocateExecuteRoom/UCAllocateExecuteRoom_Load.cs:319` |  |  |
| `api/HisServiceReq/GetMaxNumOrder` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintServiceReq/PrintServiceReqProcessor.cs:1444` |  |  |
| `api/HisServiceReq/GetServiceReqCLS` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.CoordinationServiceReqCLS/UCCoordinationServiceReqCLS.cs:345` | `HIS_SERVICE_REQ_GET_SERVICE_REQ_CLS` |  |
| `api/HisServiceReq/GetSuggestRoom` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AssignService/AssignService/frmAssignService__SuggestRoom.cs:353` | `HIS_SERVICE_REQ__GET_SUGGEST_ROOM` |  |
| `api/HisServiceReq/getView` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom___Popup_Menu_Showing.cs:590` |  | khác hoa thường với `api/HisServiceReq/GetView` trong kho chung |
| `api/HisServiceReq/GetView10` | T | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AssignNutritionRefectory/frmAssign.cs:755` |  |  |
| `api/HisServiceReq/GetView11` | T | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleCreate/FormChoosePrescription/FormPrescription.cs:172` |  |  |
| `api/HisServiceReq/GetView12` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TransDepartment/TransDepartment/frmDepartmentTran.cs:777` |  |  |
| `api/HisServiceReq/GetView3` | K | — | — | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/RequestUriStore.cs:42` | `HIS_SERVICE_REQ_GETVIEW_3` | hằng chưa thấy dùng |
| `api/HisServiceReq/GetView4` | K | — | — | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/RequestUriStore.cs:43` | `HIS_SERVICE_REQ_GETVIEW_4` | hằng chưa thấy dùng |
| `api/HisServiceReq/GetView5` | K | — | — | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/RequestUriStore.cs:44` | `HIS_SERVICE_REQ_GETVIEW_5` | hằng chưa thấy dùng |
| `api/HisServiceReq/GetView6` | K+T | Mos | Get, GetAsync, GetRO | 16 | `HIS/Plugins/HIS.Desktop.Plugins.AppointmentService/frmAppointmentService__Load.cs:112` | `HIS_SERVICE_REQ_GETVIEW_6` |  |
| `api/HisServiceReq/GetView7` | K | Mos | Get, GetRO | 10 | `HIS/Plugins/HIS.Desktop.Plugins.HemodialysisDispensary/UCHemodialysisDispensary.cs:398` | `HIS_SERVICE_REQ_GETVIEW7` (+1) |  |
| `api/HisServiceReq/GetView8` | K+T | Mos | GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.Hemodialysis/UCHemodialysis.cs:313` | `HIS_SERVICE_REQ_GETVIEW_8` |  |
| `api/HisServiceReq/GetView9` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.KidneyShiftSchedule/KidneyShift/UCKidneyShift__Process.cs:55` | `HIS_SERVICE_REQ_GETVIEW_9` |  |
| `api/HisServiceReq/GetViewDynamic` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom___Load.cs:2631` |  |  |
| `api/HisServiceReq/InPatientPresCreate` | K | Mos | Post | 8 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/Save/Create/SaveCreateBehavior__In.cs:50` | `HIS_SERVICE_REQ__IN_PATIENT_PRES_CREATE` |  |
| `api/HisServiceReq/InPatientPresUpdate` | K | Mos | Post | 8 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/Save/Update/SaveUpdateBehavior__In.cs:53` | `HIS_SERVICE_REQ__IN_PATIENT_PRES_UPDATE` |  |
| `api/HisServiceReq/KidneySchedule` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.KidneyShiftSchedule/KidneyShift/UCKidneyShift__Save.cs:75` | `HIS_SERVICE_REQ__KIDNEYS_CHEDULE` |  |
| `api/HisServiceReq/KskExecute` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EnterKskInfomantion/frmEnterKskInfomantion.Process.cs:59` | `MOS_HIS_SERVICE_REQ_KSK_EXECUTE` |  |
| `api/HisServiceReq/KskExecuteV2` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EnterKskInfomantionVer2/Run/frmEnterKskInfomantionVer2.cs:1393` |  |  |
| `api/HisServiceReq/KskOfficials` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.KskInfomantionOfficials/frmKskInfomantionOfficials.Process.cs:58` | `MOS_HIS_SERVICE_REQ_KSK_OFFICIALS` |  |
| `api/HisServiceReq/ListPaanBlock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SamplePathologyReq/SamplePathologyReq/SamplePathologyReqUC.cs:1148` |  |  |
| `api/HisServiceReq/OutPatientPresCreate` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionYHCT/Save/Create/SaveCreateBehavior__Out.cs:74` | `HIS_SERVICE_REQ__OUTPATIENT_PRES_CREATE` |  |
| `api/HisServiceReq/OutPatientPresCreateList` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionKidney/Save/Create/SaveCreateBehavior__Out.cs:62` | `HIS_SERVICE_REQ__OUTPATIENT_PRES_CREATE` (+1) |  |
| `api/HisServiceReq/OutPatientPresUpdate` | K | Mos | Post | 6 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionKidney/Save/Update/SaveUpdateBehavior__Out.cs:59` | `HIS_SERVICE_REQ__OUTPATIENT_PRES_UPDATE` |  |
| `api/HisServiceReq/PaanBlock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SamplePathologyReq/HisRequestUriStore.cs:33` | `HIS_SERVICE_REQ_PAAN_BLOCK` | hằng chưa thấy dùng |
| `api/HisServiceReq/PaanCancelSample` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SamplePathologyReq/SamplePathologyReq/SamplePathologyReqUC.cs:892` | `HIS_SERVICE_REQ_PAAN_CANCEL_SAMPLE` |  |
| `api/HisServiceReq/PaanCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPaan/frmAssignPaan__Plus__Button.cs:263` |  |  |
| `api/HisServiceReq/PaanIntructionNote` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SamplePathologyReq/SamplePathologyReq/SamplePathologyReqUC.cs:1090` | `HIS_SERVICE_REQ_PAAN_INTRUCTION_NOTE` |  |
| `api/HisServiceReq/PaanTakeSample` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SamplePathologyReq/SamplePathologyReq/SamplePathologyReqUC.cs:856` | `HIS_SERVICE_REQ_PAAN_TAKE_SAMPLE` |  |
| `api/HisServiceReq/RationCreate` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.AssignNutrition/AssignNutrition/frmAssignNutrition__Save.cs:458` | `HIS_SERVICE_REQ__ASSIGN_SERVICE` |  |
| `api/HisServiceReq/RehaUpdate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RehaServiceReqExecute/RehaServiceReqExecuteControl.cs:249` |  |  |
| `api/HisServiceReq/RequestOrder` | K+T | Mos | Post | 5 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom___Process.cs:151` | `HIS_SERVICE_REQ_REQUEST_ORDER` |  |
| `api/HisServiceReq/SendToOldSystem` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmServiceReqList.cs:6280` |  |  |
| `api/HisServiceReq/SubclinicalPresCreate` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/Save/Create/SaveCreateBehavior__Out.cs:54` | `HIS_SERVICE_REQ__OUTPATIENT_PRES_CREATE` |  |
| `api/HisServiceReq/SubclinicalPresUpdate` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/Save/Update/SaveUpdateBehavior__Out.cs:53` | `HIS_SERVICE_REQ__OUTPATIENT_PRES_UPDATE` |  |
| `api/HisServiceReq/SurgAssignAndCopy` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.SurgServiceReqExecute/FormSurgAssignAndCopy/frmSurgAssignAndCopy.cs:311` | `HIS_SERVICE_REQ__SURG_ASSIGN_AND_COPY` |  |
| `api/HisServiceReq/SurgPlan` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalSurgery/UCApprovalSurgery.cs:776` |  |  |
| `api/HisServiceReq/SurgUpdate` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.EnterInforBeforeSurgery/frmEnterInforBeforeSurgery.cs:1274` |  |  |
| `api/HisServiceReq/SurgUpdateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SurgServiceReqExecute/SurgServiceReqExecuteControl___Process.cs:1024` |  |  |
| `api/HisServiceReq/Update` | K+T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.TrackingCreate/frmTrackingCreate.cs:1446` | `MOS_HIS_SERVICE_REQ_UPDATE` |  |
| `api/HisServiceReq/UpdateCommonInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqUpdateInstruction/frmServiceReqUpdateInstruction.cs:1443` |  |  |
| `api/HisServiceReq/UpdateCoordination` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.CoordinationServiceReqCLS/UCCoordinationServiceReqCLS___Save.cs:70` | `HIS_SERVICE_REQ_UPDATE_COORDINATION` |  |
| `api/HisServiceReq/UpdateIsNotRequireFee` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ApproveServiceReqCLS/ApproveServiceReqCLS/frmApproveServiceReqCLS.cs:695` |  |  |
| `api/HisServiceReq/UpdateJsonForm` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.FormOtherServiceReq/FormOtherProcessor.cs:339` |  |  |
| `api/HisServiceReq/UpdateSampleInfo` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmServiceReqList.cs:5804` |  |  |
| `api/HisServiceReq/UpdateSampleType` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmDetail.cs:1090` |  |  |
| `api/HisServiceReq/UpdateSentErx` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InterconnectionPrescription/InterconnectionPrescription/frmInterconnectionPrescription.cs:539` |  |  |
| `api/HisServiceReq/UpdateSereServRation` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignNutritionEdit/Run/frmAssignNutritionEdit.cs:848` |  |  |
| `api/HisServiceReq/UpdateToTemporaryPres` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmServiceReqList.cs:5765` |  |  |
| `api/HisServiceReqMaty/Get` | K+T | Mos | Get, GetAsync | 43 | `HIS/Plugins/HIS.Desktop.Plugins.AntibioticRequestList/GetDetailExpMest.cs:418` | `HIS_SERVICE_REQ_MATY_GET` (+1) |  |
| `api/HisServiceReqMaty/GetView` | K | — | — | 6 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/RequestUriStore.cs:29` | `HIS_SERVICE_REQ_MATY__GETVIEW` | hằng chưa thấy dùng |
| `api/HisServiceReqMety/Get` | K+T | Mos | Get, GetAsync | 43 | `HIS/Plugins/HIS.Desktop.Plugins.AntibioticRequestList/GetDetailExpMest.cs:441` | `HIS_SERVICE_REQ_METY_GET` (+1) |  |
| `api/HisServiceReqMety/GetView` | K+T | Mos | Get | 12 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription.cs:3477` | `HIS_SERVICE_REQ_METY_GETVIEW` (+1) |  |
| `api/HisServiceReqMety/UpdateCommonInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmTutorial.cs:265` |  |  |
| `api/HisServiceReqType/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqType/HisRequestUriStore.cs:32` | `MOSHIS_SERVICE_REQ_TYPE_GROUP_CHANGE_LOCK` | hằng chưa thấy dùng |
| `api/HisServiceReqType/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqType/HisRequestUriStore.cs:28` | `MOSHIS_SERVICE_REQ_TYPE_CREATE` | hằng chưa thấy dùng |
| `api/HisServiceReqType/Delete` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqType/HisRequestUriStore.cs:29` | `MOSHIS_SERVICE_REQ_TYPE_DELETE` | hằng chưa thấy dùng |
| `api/HisServiceReqType/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqType/HisRequestUriStore.cs:30` | `MOSHIS_SERVICE_REQ_TYPE_UPDATE` | hằng chưa thấy dùng |
| `api/HisServiceRereTime/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceReReInDiffDay/HisServiceReReInDiffDay/frmHisServiceReReInDiffDay.cs:1415` | `HIS_SERVICE_RERE_TIME_CHANGE_LOCK` |  |
| `api/HisServiceRereTime/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceReReInDiffDay/HisServiceReReInDiffDay/frmHisServiceReReInDiffDay.cs:1262` | `HIS_SERVICE_RERE_TIME_CREATE` |  |
| `api/HisServiceRereTime/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceReReInDiffDay/HisServiceReReInDiffDay/frmHisServiceReReInDiffDay.cs:1479` | `HIS_SERVICE_RERE_TIME_DELETE` |  |
| `api/HisServiceRereTime/GetView` | K | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceReReInDiffDay/HisServiceReReInDiffDay/frmHisServiceReReInDiffDay.cs:356` | `HIS_SERVICE_RERE_TIME_GET` |  |
| `api/HisServiceRereTime/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceReReInDiffDay/HisServiceReReInDiffDay/frmHisServiceReReInDiffDay.cs:1272` | `HIS_SERVICE_RERE_TIME_UPDATE` |  |
| `api/HisServiceRetyCat/CopyByRetyCat` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceRetyCat/UCServiceRetyCat.cs:1456` |  |  |
| `api/HisServiceRetyCat/CopyByService` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceRetyCat/UCServiceRetyCat.cs:1374` |  |  |
| `api/HisServiceRetyCat/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportServiceRetyCat/FormImportServiceRetyCat.cs:534` |  |  |
| `api/HisServiceRetyCat/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportServiceRetyCat/FormImportServiceRetyCat.cs:428` |  |  |
| `api/HisServiceRetyCat/Getview` | K | Mos | Get | 2 | `UC/HIS.UC.FormType/Config/HisFormTypeConfig.cs:2113` | `HIS_SERVICE_RETY_CAT_GETVIEW` |  |
| `api/HisServiceRoom/CopyByRoom` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceSame/UCHisServiceSame.cs:1624` |  |  |
| `api/HisServiceRoom/CopyByService` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceSame/UCHisServiceSame.cs:1543` |  |  |
| `api/HisServiceRoom/CreateList` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportServiceRoom/FormLoad/frmServiceRoom.cs:416` |  |  |
| `api/HisServiceRoom/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignServiceEdit/FormAssignServiceEdit.cs:378` |  |  |
| `api/HisServiceSame/GetView` | T | Mos | Get, GetAsync | 3 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed_InitCombo.cs:251` |  |  |
| `api/HisServiceSpeciality/CreateList` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceSpeciality/UCServiceSpeciality.cs:949` | `MOSHIS_SERVICE_SPECIALITY_CREATE_LIST` |  |
| `api/HisServiceSpeciality/DeleteList` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceSpeciality/UCServiceSpeciality.cs:921` | `MOSHIS_SERVICE_SPECIALITY_DELETE_LIST` |  |
| `api/HisServiceSpeciality/Get` | K | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceSpeciality/UCServiceSpeciality.cs:474` | `MOSHIS_SERVICE_SPECIALITY_GET` |  |
| `api/HisServiceTesa/Get` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPaan/frmAssignPaan.cs:960` |  |  |
| `api/HisServiceType/ChangeLock` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceType/HisServiceTypeUriStore.cs:32` | `MOSHIS_SERVICE_TYPE_TYPE_CHANGE_LOCK` | hằng chưa thấy dùng |
| `api/HisServiceType/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceType/HisServiceTypeUriStore.cs:28` | `MOSHIS_SERVICE_TYPE_CREATE` | hằng chưa thấy dùng |
| `api/HisServiceType/Delete` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceType/HisServiceTypeUriStore.cs:29` | `MOSHIS_SERVICE_TYPE_TYPE_DELETE` | hằng chưa thấy dùng |
| `api/HisServiceType/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceType/HisServiceTypeUriStore.cs:30` | `MOSHIS_SERVICE_TYPE_TYPE_UPDATE` | hằng chưa thấy dùng |
| `api/HisServiceType/UpdateSdo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceType/HisServiceTypeForm/HisServiceTypeForm.cs:947` |  |  |
| `api/HisServiceUnit/ChangeLock` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceUnit/HisServiceUnit/frmHisServiceUnit.cs:1124` | `HIS_TEST_INDEX_UNIT_CHANGE_LOCK` |  |
| `api/HisServiceUnit/Create` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceUnit/HisServiceUnit/frmHisServiceUnit.cs:828` | `HIS_TEST_INDEX_UNIT_CREATE` |  |
| `api/HisServiceUnit/CreateList` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportMaterialType/FormLoad/frmWarning.cs:204` | `MOSHIS_HIS_SERVICE_UNIT_CREATE_LIST` |  |
| `api/HisServiceUnit/Delete` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceUnitEdit/frmHisServiceUnitEdit.cs:723` | `HIS_TEST_INDEX_UNIT_DELETE` |  |
| `api/HisServiceUnit/Update` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceUnit/HisServiceUnit/frmHisServiceUnit.cs:838` | `HIS_TEST_INDEX_UNIT_UPDATE` |  |
| `api/HisServSegr/CreateList` | K | — | — | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineTypeAcin/HisRequestUriStore.cs:30` | `HIS_SERV_SEGR_CREATE_LIST` | hằng chưa thấy dùng |
| `api/HisServSegr/DeleteList` | K | — | — | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineTypeAcin/HisRequestUriStore.cs:29` | `HIS_SERV_SEGR_DELETE_LIST` | hằng chưa thấy dùng |
| `api/HisSeseBillRepay/Get` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ElectronicBillProcessor.cs:312` |  |  |
| `api/HisSeseBillRepay/GetView` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.Bordereau/frmBordereau___Load.cs:676` |  |  |
| `api/HisSeseDepoRepay/Get` | K+T | Mos | Get | 22 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction__Plus__Button.cs:1044` | `HIS_SESE_DEPO_REPAY_GET` |  |
| `api/HisSeseDepoRepay/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Transaction/UCTransaction__Plus__Control.cs:731` |  |  |
| `api/HisSesePtttMethod/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SurgServiceReqExecute/SurgServiceReqExecuteControl.cs:5412` |  |  |
| `api/HisSesePtttMethod/GetView` | T | Mos | Get | 5 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/UCServiceExecute_PlusPrint.cs:355` |  |  |
| `api/HisSeseTransReq/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.AssignService/AssignService/frmAssignService.cs:10526` |  |  |
| `api/HisSevereIllnessInfo/CreateOrUpdate` | T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl__Process.cs:2617` |  |  |
| `api/HisSevereIllnessInfo/DeathCaseSync` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DeathInformationList/UcDeathInformationList.cs:1602` |  |  |
| `api/HisSevereIllnessInfo/Get` | T | Mos | Get | 11 | `HIS/Plugins/HIS.Desktop.Plugins.DeathInformationList/UcDeathInformationList.cs:1410` |  |  |
| `api/HisSkinSurgeryDesc/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmServiceReqList__Plus__Print.cs:1910` |  |  |
| `api/HisSourceMedicine/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSourceMedicine/HisSourceMedicine/frmHisSourceMedicine.cs:299` |  |  |
| `api/HisSpecialistExam/Delete` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovaleDebateList/frmApprovaleDebateList.cs:1239` |  |  |
| `api/HisSpecialistExam/GetView` | T | Mos | Get, GetRO | 12 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalExamSpecialist/Run/frmApprovalExamSpecialist_PrintToDieuTri.cs:383` |  |  |
| `api/HisSpecialistExam/InviteConsultation` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InviteConsultation/InviteConsultation/frmInviteConsultation.cs:1094` | `EXAM_INVITE_CONSULTATION` |  |
| `api/HisSpecialistExam/UnApproval` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovaleDebateList/frmApprovaleDebateList.cs:1311` |  |  |
| `api/HisSpecialistExam/Update` | K+T | Mos | Post | 10 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalExamAnesthesia/Run/frmApprovalExamAnesthesia.cs:505` | `EXAM_UPDATE` |  |
| `api/HisSpeciality/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSpeciality/HisRequestUriStore.cs:33` | `MOSHIS_SPECIALITY_CHANGELOCK` | hằng chưa thấy dùng |
| `api/HisSpeciality/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSpeciality/HisSpeciality/frmHisSpeciality.cs:878` | `MOSHIS_SPECIALITY_CREATE` |  |
| `api/HisSpeciality/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSpeciality/HisSpeciality/frmHisSpeciality.cs:791` | `MOSHIS_SPECIALITY_DELETE` |  |
| `api/HisSpeciality/Get` | K+T | Mos | Get, GetRO | 8 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedRoomList/frmHisBedRoomList.cs:379` | `MOSHIS_SPECIALITY_GET` |  |
| `api/HisSpeciality/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSpeciality/HisRequestUriStore.cs:32` | `MOSHIS_SPECIALITY_GETVIEW` | chỉ có trong dòng chú thích |
| `api/HisSpeciality/Lock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSpeciality/HisSpeciality/frmHisSpeciality.cs:1199` | `MOSHIS_SPECIALITY_LOCK` |  |
| `api/HisSpeciality/Unlock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSpeciality/HisSpeciality/frmHisSpeciality.cs:1169` | `MOSHIS_SPECIALITY_UNLOCK` |  |
| `api/HisSpeciality/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSpeciality/HisSpeciality/frmHisSpeciality.cs:889` | `MOSHIS_SPECIALITY_UPDATE` |  |
| `api/HisSpeedUnit/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InfusionList/HIS.Desktop.Plugins.InfusionList/frmInfusionCreate.cs:555` |  |  |
| `api/HisStation/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisStation/HIS.Desktop.Plugins.HisStation/HisStation/frmHisStation.cs:1167` | `MOSHIS_STATION_CHANGELOCK` |  |
| `api/HisStation/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisStation/HIS.Desktop.Plugins.HisStation/HisStation/frmHisStation.cs:886` | `MOSHIS_STATION_CREATE` |  |
| `api/HisStation/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisStation/HIS.Desktop.Plugins.HisStation/HisStation/frmHisStation.cs:797` | `MOSHIS_STATION_DELETE` |  |
| `api/HisStation/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisStation/HIS.Desktop.Plugins.HisStation/HisStation/frmHisStation.cs:705` | `MOSHIS_STATION_GET` |  |
| `api/HisStation/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisStation/HIS.Desktop.Plugins.HisStation/HisStation/frmHisStation.cs:386` | `MOSHIS_STATION_GETVIEW` |  |
| `api/HisStation/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisStation/HIS.Desktop.Plugins.HisStation/HisStation/frmHisStation.cs:900` | `MOSHIS_STATION_UPDATE` |  |
| `api/HisStentConclude/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SurgServiceReqExecute/SurgServiceReqExecuteControl__Print_Init.cs:1052` |  |  |
| `api/HisStockDataError/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MonitorMediStockDataError/RequestUriStore/RequestUriStore.cs:11` | `HIS_STOCK_DATA_ERROR_GETVIEW` | hằng chưa thấy dùng |
| `api/HisStockDataError/IsProcessed` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MonitorMediStockDataError/RequestUriStore/RequestUriStore.cs:12` | `HIS_STOCK_DATA_ERROR_ISPROCESS` | hằng chưa thấy dùng |
| `api/HisStockDataError/IsUnprocessed` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MonitorMediStockDataError/RequestUriStore/RequestUriStore.cs:13` | `HIS_STOCK_DATA_ERROR_ISUNPROCESS` | hằng chưa thấy dùng |
| `api/HisStockDataError/Scan` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MonitorMediStockDataError/UCMonitorMediStockDataError.cs:412` |  |  |
| `api/HisStorageCondition/Changelock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisStorageCondition/HisStorageCondition/frmHisStorageCondition.cs:742` |  |  |
| `api/HisStorageCondition/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisStorageCondition/HisStorageCondition/frmHisStorageCondition.cs:502` |  |  |
| `api/HisStorageCondition/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisStorageCondition/HisStorageCondition/frmHisStorageCondition.cs:809` |  |  |
| `api/HisStorageCondition/Get` | T | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisStorageCondition/HisStorageCondition/frmHisStorageCondition.cs:210` |  |  |
| `api/HisStorageCondition/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisStorageCondition/HisStorageCondition/frmHisStorageCondition.cs:512` |  |  |
| `api/HisStoreService/ReportCategoryGet` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.OpensourceHisStore/frmHisStore/frmHisStore.cs:203` |  |  |
| `api/HisStoreService/ReportComment` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.OpensourceHisStoreReportDetail/frmListComment.cs:360` |  |  |
| `api/HisStoreService/ReportCommentGetPaging` | T | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.OpensourceHisStoreReportDetail/frmDetailMarketReport.cs:114` |  |  |
| `api/HisStoreService/ReportCommentLike` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.OpensourceHisStoreReportDetail/UCItemComment.cs:151` |  |  |
| `api/HisStoreService/ReportDownload` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.OpensourceHisStoreReportDetail/frmDetailMarketReport.cs:435` |  |  |
| `api/HisStoreService/ReportGet` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.OpensourceHisStore/frmHisStore/frmHisStore.cs:305` |  |  |
| `api/HisStoreService/ReportGetDetail` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.OpensourceHisStoreReportDetail/frmDetailMarketReport.cs:177` |  |  |
| `api/HisStoreService/ReportReview` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.OpensourceHisStoreReportDetail/frmDetailMarketReport.cs:737` |  |  |
| `api/HisSubclinicalRsAdd/ChangeLock` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisSubclinicalRsAdd/HIS.Desktop.Plugins.HisSubclinicalRsAdd/HisSubclinicalRsAdd/frmHisSubclinicalRsAdd.cs:1367` | `MOSHIS_CASHIER_ROOM_CHANGELOCK` |  |
| `api/HisSubclinicalRsAdd/Create` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisSubclinicalRsAdd/HIS.Desktop.Plugins.HisSubclinicalRsAdd/HisSubclinicalRsAdd/frmHisSubclinicalRsAdd.cs:1017` | `MOSHIS_CASHIER_ROOM_CREATE` |  |
| `api/HisSubclinicalRsAdd/Delete` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisSubclinicalRsAdd/HIS.Desktop.Plugins.HisSubclinicalRsAdd/HisSubclinicalRsAdd/frmHisSubclinicalRsAdd.cs:932` | `MOSHIS_CASHIER_ROOM_DELETE` |  |
| `api/HisSubclinicalRsAdd/Get` | K | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisSubclinicalRsAdd/HIS.Desktop.Plugins.HisSubclinicalRsAdd/HisSubclinicalRsAdd/frmHisSubclinicalRsAdd.cs:843` | `MOSHIS_CASHIER_ROOM_GET` |  |
| `api/HisSubclinicalRsAdd/GetView` | K | Mos | GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisSubclinicalRsAdd/HIS.Desktop.Plugins.HisSubclinicalRsAdd/HisSubclinicalRsAdd/frmHisSubclinicalRsAdd.cs:441` | `MOSHIS_CASHIER_ROOM_GETVIEW` |  |
| `api/HisSubclinicalRsAdd/Update` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisSubclinicalRsAdd/HIS.Desktop.Plugins.HisSubclinicalRsAdd/HisSubclinicalRsAdd/frmHisSubclinicalRsAdd.cs:1027` | `MOSHIS_CASHIER_ROOM_UPDATE` |  |
| `api/HisSuimIndex/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuimIndex/HisSuimIndex/frmHisSuimIndex.cs:1172` | `MOSHIS_SUIM_INDEX_CHANGELOCK` |  |
| `api/HisSuimIndex/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuimIndex/HisSuimIndex/frmHisSuimIndex.cs:865` | `MOSHIS_SUIM_INDEX_CREATE` |  |
| `api/HisSuimIndex/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuimIndex/HisSuimIndex/frmHisSuimIndex.cs:783` | `MOSHIS_SUIM_INDEX_DELETE` |  |
| `api/HisSuimIndex/Get` | K+T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisService/UC_HisService.cs:1668` | `MOSHIS_SUIM_INDEX_GET` |  |
| `api/HisSuimIndex/GetView` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisService/frmServiceIndex.cs:157` | `MOSHIS_SUIM_INDEX_GETVIEW` |  |
| `api/HisSuimIndex/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuimIndex/HisSuimIndex/frmHisSuimIndex.cs:875` | `MOSHIS_SUIM_INDEX_UPDATE` |  |
| `api/HisSuimIndexUnit/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuimIndexUnit/HisSuimIndexUnit/frmHisSuimIndexUnit.cs:1098` | `HIS_SUIM_INDEX_UNIT_CHANGE_LOCK` |  |
| `api/HisSuimIndexUnit/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuimIndexUnit/HisSuimIndexUnit/frmHisSuimIndexUnit.cs:804` | `HIS_SUIM_INDEX_UNIT_CREATE` |  |
| `api/HisSuimIndexUnit/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuimIndexUnit/HisSuimIndexUnit/frmHisSuimIndexUnit.cs:724` | `HIS_SUIM_INDEX_UNIT_DELETE` |  |
| `api/HisSuimIndexUnit/Get` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisService/frmServiceIndex.cs:91` | `HIS_SUIM_INDEX_UNIT_GET` |  |
| `api/HisSuimIndexUnit/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuimIndexUnit/HisSuimIndexUnit/frmHisSuimIndexUnit.cs:814` | `HIS_SUIM_INDEX_UNIT_UPDATE` |  |
| `api/HisSuimServiceType/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuimServiceType/HIS.Desktop.Plugins.HisSuimServiceType/HisSuimServiceType/frmHisSuimServiceType.cs:1419` |  |  |
| `api/HisSuimServiceType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuimServiceType/HIS.Desktop.Plugins.HisSuimServiceType/HisSuimServiceType/frmHisSuimServiceType.cs:618` | `MOSHIS_SUIM_SERVICE_TYPE_CREATE` |  |
| `api/HisSuimServiceType/Delete` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuimServiceType/HIS.Desktop.Plugins.HisSuimServiceType/HisSuimServiceType/frmHisSuimServiceType.cs:1486` | `MOSHIS_SUIM_SERVICE_TYPE_DELETE` |  |
| `api/HisSuimServiceType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSuimServiceType/HIS.Desktop.Plugins.HisSuimServiceType/HisSuimServiceType/frmHisSuimServiceType.cs:626` | `MOSHIS_SUIM_SERVICE_TYPE_UPDATE` |  |
| `api/HisSuimSetySuin/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisService/UC_HisService.cs:2266` |  |  |
| `api/HisSupplier/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSupplier/HisSupplier/frmHisSupplier.cs:1193` | `MOSHIS_SUPPLIER_CHANGE_LOCK` |  |
| `api/HisSupplier/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSupplier/HisSupplier/frmHisSupplier.cs:746` | `MOSHIS_SUPPLIER_CREATE` |  |
| `api/HisSupplier/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportSupplier/frmImport.cs:543` |  |  |
| `api/HisSupplier/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSupplier/HisSupplier/frmHisSupplier.cs:671` | `MOSHIS_SUPPLIER_DELETE` |  |
| `api/HisSupplier/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSupplier/HisSupplier/frmHisSupplier.cs:760` | `MOSHIS_SUPPLIER_UPDATE` |  |
| `api/HisSurgQuota/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgQuota/frmHisSurgQuota.cs:570` |  |  |
| `api/HisSurgQuota/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgQuota/frmHisSurgQuota.cs:966` |  |  |
| `api/HisSurgQuota/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgQuota/frmHisSurgQuota.cs:605` |  |  |
| `api/HisSurgQuota/GetView` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgQuota/frmHisSurgQuota.cs:268` |  |  |
| `api/HisSurgQuota/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgQuota/frmHisSurgQuota.cs:978` |  |  |
| `api/HisSurgQuotaDetail/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgQuota/frmHisSurgQuota.cs:1021` |  |  |
| `api/HisSurgQuotaDetail/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgQuota/frmHisSurgQuota.cs:766` |  |  |
| `api/HisSurgQuotaDetail/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgQuota/frmHisSurgQuota.cs:245` |  |  |
| `api/HisSurgQuotaDetail/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgQuota/frmHisSurgQuota.cs:737` |  |  |
| `api/HisSurgRemuDetail/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgRemuneration/HisSurgRemuneration/FrmHisSurgRemuneration.cs:1127` | `HisSurgDetail_Create` |  |
| `api/HisSurgRemuDetail/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgRemuneration/HisSurgRemuneration/FrmHisSurgRemuneration.cs:1224` | `HisSurgDetail_Delete` |  |
| `api/HisSurgRemuDetail/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgRemuneration/HisRequestUriStore.cs:35` | `HisSurgDetail_GetView` | hằng chưa thấy dùng |
| `api/HisSurgRemuDetail/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgRemuneration/HisSurgRemuneration/FrmHisSurgRemuneration.cs:1376` | `HisSurgDetail_Update` |  |
| `api/HisSurgRemuneration/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgRemuneration/HisSurgRemuneration/FrmHisSurgRemuneration.cs:253` | `HisSurgRemuneration_Create` |  |
| `api/HisSurgRemuneration/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgRemuneration/HisSurgRemuneration/FrmHisSurgRemuneration.cs:1194` | `HisSurgRemuneration_Delete` |  |
| `api/HisSurgRemuneration/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgRemuneration/HisSurgRemuneration/FrmHisSurgRemuneration.cs:373` | `HisSurgRemuneration_GetView` |  |
| `api/HisSurgRemuneration/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgRemuneration/HisSurgRemuneration/FrmHisSurgRemuneration.cs:266` | `HisSurgRemuneration_Update` |  |
| `api/HisSurgServiceType/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgServiceType/HIS.Desktop.Plugins.HisSurgServiceType/HisSurgServiceType/frmHisSurgServiceType.cs:1837` |  |  |
| `api/HisSurgServiceType/Create` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgServiceType/HIS.Desktop.Plugins.HisSurgServiceType/HisSurgServiceType/frmHisSurgServiceType.cs:976` | `MOSV_HIS_SURG_SERVICE_TYPE_CREATE` |  |
| `api/HisSurgServiceType/Delete` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgServiceType/HIS.Desktop.Plugins.HisSurgServiceType/HisSurgServiceType/frmHisSurgServiceType.cs:1799` | `MOSV_HIS_SURG_SERVICE_TYPE_DELETE` |  |
| `api/HisSurgServiceType/Update` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSurgServiceType/HIS.Desktop.Plugins.HisSurgServiceType/HisSurgServiceType/frmHisSurgServiceType.cs:985` | `MOSV_HIS_SURG_SERVICE_TYPE_UPDATE` |  |
| `api/HisTestIndex/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndex/HisTestIndex/frmHisTestIndex.cs:1613` | `MOSHIS_TEST_INDEX_CHANGELOCK` |  |
| `api/HisTestIndex/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndex/HisTestIndex/frmHisTestIndex.cs:1100` | `MOSHIS_TEST_INDEX_CREATE` |  |
| `api/HisTestIndex/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportTestIndex/FormLoad/frmTestIndex.cs:482` |  |  |
| `api/HisTestIndex/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndex/HisTestIndex/frmHisTestIndex.cs:993` | `MOSHIS_TEST_INDEX_DELETE` |  |
| `api/HisTestIndex/Get` | K+T | Mos | Get, GetAsync | 7 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:163` | `MOSHIS_TEST_INDEX_GET` |  |
| `api/HisTestIndex/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndex/HisTestIndex/frmHisTestIndex.cs:1110` | `MOSHIS_TEST_INDEX_UPDATE` |  |
| `api/HisTestIndexGroup/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndexGroup/HisTestIndexGroup/frmHisTestIndexGroup.cs:879` | `HIS_TEST_INDEX_GROUP_CHANGE_LOCK` |  |
| `api/HisTestIndexGroup/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndexGroup/HisTestIndexGroup/frmHisTestIndexGroup.cs:405` | `HIS_TEST_INDEX_GROUP_CREATE` |  |
| `api/HisTestIndexGroup/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndexGroup/HisTestIndexGroup/frmHisTestIndexGroup.cs:942` | `HIS_TEST_INDEX_GROUP_DELETE` |  |
| `api/HisTestIndexGroup/Get` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ContentSubclinical/frmContentSubclinical.cs:420` | `HIS_TEST_INDEX_GROUP_GET` |  |
| `api/HisTestIndexGroup/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndexGroup/HisTestIndexGroup/frmHisTestIndexGroup.cs:415` | `HIS_TEST_INDEX_GROUP_UPDATE` |  |
| `api/HisTestIndexRange/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndexRange/HisTestIndexRange/frmHisTestIndexRange.cs:1407` | `MOSHIS_TEST_INDEX_RANGE_CHANGELOCK` |  |
| `api/HisTestIndexRange/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndexRange/HisTestIndexRange/frmHisTestIndexRange.cs:1058` | `MOSHIS_TEST_INDEX_RANGE_CREATE` |  |
| `api/HisTestIndexRange/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportTestIndexRange/frmImportTestIndexRange.cs:593` |  |  |
| `api/HisTestIndexRange/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndexRange/HisTestIndexRange/frmHisTestIndexRange.cs:956` | `MOSHIS_TEST_INDEX_RANGE_DELETE` |  |
| `api/HisTestIndexRange/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndexRange/HisTestIndexRange/frmHisTestIndexRange.cs:865` | `MOSHIS_TEST_INDEX_RANGE_GET` |  |
| `api/HisTestIndexRange/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndexRange/HisTestIndexRange/frmHisTestIndexRange.cs:1069` | `MOSHIS_TEST_INDEX_RANGE_UPDATE` |  |
| `api/HisTestIndexRangeRoom/Get` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndexRange/HisTestIndexRange/frmHisTestIndexRange.cs:355` |  | chỉ có trong dòng chú thích |
| `api/HisTestIndexUnit/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndexUnit/HisTestIndexUnit/frmHisTestIndexUnit.cs:1098` | `HIS_TEST_INDEX_UNIT_CHANGE_LOCK` |  |
| `api/HisTestIndexUnit/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndexUnit/HisTestIndexUnit/frmHisTestIndexUnit.cs:804` | `HIS_TEST_INDEX_UNIT_CREATE` |  |
| `api/HisTestIndexUnit/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndexUnit/HisTestIndexUnit/frmHisTestIndexUnit.cs:724` | `HIS_TEST_INDEX_UNIT_DELETE` |  |
| `api/HisTestIndexUnit/Get` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportTestIndex/FormLoad/frmTestIndex.cs:685` | `HIS_TEST_INDEX_UNIT_GET` |  |
| `api/HisTestIndexUnit/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestIndexUnit/HisTestIndexUnit/frmHisTestIndexUnit.cs:814` | `HIS_TEST_INDEX_UNIT_UPDATE` |  |
| `api/HisTestSampleType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestSampleType/HisTestSampleType/frmHisTestSampleType.cs:1094` | `MOSHIS_TEST_SAMPLE_TYPE_CHANGE_LOCK` |  |
| `api/HisTestSampleType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestSampleType/HisTestSampleType/frmHisTestSampleType.cs:785` | `MOSHIS_TEST_SAMPLE_TYPE_CREATE` |  |
| `api/HisTestSampleType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestSampleType/HisTestSampleType/frmHisTestSampleType.cs:700` | `MOSHIS_TEST_SAMPLE_TYPE_DELETE` |  |
| `api/HisTestSampleType/Get` | K+T | Mos | Get, GetRO | 7 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmDetail.cs:192` | `MOSHIS_TEST_SAMPLE_TYPE_GET` |  |
| `api/HisTestSampleType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestSampleType/HisTestSampleType/frmHisTestSampleType.cs:801` | `MOSHIS_TEST_SAMPLE_TYPE_UPDATE` |  |
| `api/HisTestServiceReq/ConfirmNoExcute` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:6439` |  |  |
| `api/HisTestServiceReq/CreateForBloodExport` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignServiceTestMulti/RequestUriStore.cs:35` | `HIS_TEST_SERVICE_REQ_CREATEFORBLOODEXPORT` | hằng chưa thấy dùng |
| `api/HisTestServiceReq/Get` | K | — | — | 8 | `HIS/Plugins/HIS.Desktop.Plugins.AssignNoneMediService/RequestUriStore.cs:38` | `HIS_TEST_SERVICE_REQ_GET` | hằng chưa thấy dùng |
| `api/HisTestServiceReq/RequestOrder` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmServiceReqList.cs:6398` |  |  |
| `api/HisTestServiceType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestServiceType/HisTestServiceType/frmHisTestServiceType.cs:725` | `MOSHIS_TEST_CHANGE_LOCK` |  |
| `api/HisTestServiceType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestServiceType/HisTestServiceType/frmHisTestServiceType.cs:909` | `MOSHIS_TEST_CREATE` |  |
| `api/HisTestServiceType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestServiceType/HisTestServiceType/frmHisTestServiceType.cs:806` | `MOSHIS_TEST_DELETE` |  |
| `api/HisTestServiceType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTestServiceType/HisTestServiceType/frmHisTestServiceType.cs:922` | `MOSHIS_TEST_UPDATE` |  |
| `api/HisTestType/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisService/UC_HisService.cs:1881` |  |  |
| `api/HisTextLib/Create` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SurgServiceReqExecute/PtttTemp/FormPtttTemp.cs:301` |  |  |
| `api/HisTracking/GetData` | T | Mos | Get, GetAsync | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTrackingList/Run/frmHisTrackingList.cs:260` |  |  |
| `api/HisTracking/UpdateTrackingInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTrackingList/Run/frmHisTrackingList.cs:2228` |  |  |
| `api/HisTrackingTemp/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTrackingTemp/HisTrackingTemp/frmHisTrackingTemp.cs:1048` | `HIS_TRACKING_TEMP_CREATE` |  |
| `api/HisTrackingTemp/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTrackingTemp/HisTrackingTemp/frmHisTrackingTemp.cs:902` | `HIS_TRACKING_TEMP_DELETE` |  |
| `api/HisTrackingTemp/Get` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.TrackingCreate/frmTrackingCreate.cs:497` | `HIS_TRACKING_TEMP_GET` |  |
| `api/HisTrackingTemp/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTrackingTemp/HisTrackingTemp/frmHisTrackingTemp.cs:1062` | `HIS_TRACKING_TEMP_UPDATE` |  |
| `api/HisTranpatiForm/Get` | T | Mos | GetAsync | 1 | `UC/His.UC.UCHein/ControlProcess/TranPatiFormProcess.cs:47` |  | khác hoa thường với `api/HisTranPatiForm/Get` trong kho chung |
| `api/HisTranpatiReason/Get` | T | Mos | GetAsync | 1 | `UC/His.UC.UCHein/ControlProcess/TranPatiReasonProcess.cs:46` |  | khác hoa thường với `api/HisTranPatiReason/Get` trong kho chung |
| `api/HisTranPatiTech/ChangeLock` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TranPatiTech/TranPatiTech/frmTranPatiTech.cs:468` | `TRAN_PATI_TECH_CHANGE_LOCK` |  |
| `api/HisTranPatiTech/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TranPatiTech/TranPatiTech/frmTranPatiTech.cs:573` | `TRAN_PATI_TECH_CREATE` |  |
| `api/HisTranPatiTech/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TranPatiTech/TranPatiTech/frmTranPatiTech.cs:782` | `TRAN_PATI_TECH_DELETE` |  |
| `api/HisTranPatiTech/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TranPatiTech/TranPatiTech/frmTranPatiTech.cs:586` | `TRAN_PATI_TECH_UPDATE` |  |
| `api/HisTranPatiTemp/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTranPatiTemp/frmHisTranPatiTemp.cs:1085` |  |  |
| `api/HisTranPatiTemp/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTranPatiTemp/frmHisTranPatiTemp.cs:895` |  |  |
| `api/HisTranPatiTemp/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTranPatiTemp/frmHisTranPatiTemp.cs:1022` |  |  |
| `api/HisTranPatiTemp/Get` | T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisTranPatiTemp/frmHisTranPatiTemp.cs:415` |  |  |
| `api/HisTranPatiTemp/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTranPatiTemp/frmHisTranPatiTemp.cs:910` |  |  |
| `api/HisTransaction/BillByDeposit` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EInvoiceCreate/FormEInvoiceCreate.cs:1066` |  |  |
| `api/HisTransaction/BillLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionList/frmTransactionList.cs:2304` |  |  |
| `api/HisTransaction/BillUnlock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionList/frmTransactionList.cs:2320` |  |  |
| `api/HisTransaction/Cancel` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.CreateTransReqQR/CreateTransReqQR/frmCreateTransReqQR.cs:1259` |  |  |
| `api/HisTransaction/CancelInvoice` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionCancel/frmTransactionCancel.cs:1442` |  |  |
| `api/HisTransaction/CancelNationalCode` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDrugstore/frmContactDrugstore.cs:700` |  |  |
| `api/HisTransaction/ChangePayForm` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.CreateTransReqQR/CreateTransReqQR/frmCreateTransReqQR.cs:3566` |  |  |
| `api/HisTransaction/CheckBankRepayStatus` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionList/frmTransactionList.cs:4031` |  |  |
| `api/HisTransaction/CheckBill` | T | Mos | Post | 5 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__Button.cs:1413` |  |  |
| `api/HisTransaction/CheckBillTwoBook` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBillTwoInOne/frmTransactionBillTwoInOne__Plus__Button.cs:398` |  |  |
| `api/HisTransaction/CheckCancel` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionCancel/frmTransactionCancel.cs:497` |  |  |
| `api/HisTransaction/CheckDeposit` | T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.DepositService/DepositService/frmDepositService.cs:2529` |  |  |
| `api/HisTransaction/CheckRepay` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RepayService/RepayService/frmRepayService.cs:1302` |  |  |
| `api/HisTransaction/CreateBillTwoBook` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBillTwoInOne/frmTransactionBillTwoInOne__Plus__Button.cs:624` |  |  |
| `api/HisTransaction/CreateBillVaccin` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineVaccinBill/frmMedicineVaccinBill.cs:852` |  |  |
| `api/HisTransaction/CreateBillWithBillGood` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineSaleBill/frmMedicineSaleBill.cs:1886` |  |  |
| `api/HisTransaction/CreateDrugStoreDebt` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DrugStoreDebt/frmDrugStoreDebt.cs:985` |  |  |
| `api/HisTransaction/CreateOtherBill` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBillOther/frmTransactionBillOther.cs:1665` |  |  |
| `api/HisTransaction/DeleteCancellationRequest` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AggrHospitalFees/frmAggrHospitalFees.cs:432` |  |  |
| `api/HisTransaction/DepositLock` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__GridFund.cs:420` |  |  |
| `api/HisTransaction/DepositUnlock` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__GridFund.cs:424` |  |  |
| `api/HisTransaction/EpaymentBill` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl.cs:4268` |  |  |
| `api/HisTransaction/EpaymentDeposit` | T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__Load.cs:1231` |  |  |
| `api/HisTransaction/Get` | K+T | Mos | Get | 42 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction__Plus__Button.cs:1132` | `HIS_TRANSACTION__GET` |  |
| `api/HisTransaction/GetGeneralInfo` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SessionInfo/frmSessionInfo.cs:824` |  |  |
| `api/HisTransaction/GetReplaceTransaction` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicineSaleBill/frmMedicineSaleBill.cs:1121` |  |  |
| `api/HisTransaction/GetTotalPriceSdo` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBillListPrint/FormTransactionBillListPrint.cs:325` |  |  |
| `api/HisTransaction/GetVIew` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestDetailBCS/ExpMestViewDetail/frmExpMestViewDetailPlus_Print.cs:1379` |  | khác hoa thường với `api/HisTransaction/GetView` trong kho chung |
| `api/HisTransaction/GetView5` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleTransactionList/frmExpMestSaleTransactionList__Plus_Print.cs:1407` |  |  |
| `api/HisTransaction/RejectCancellationRequest` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionCancel/frmTransactionCancel.cs:1937` |  |  |
| `api/HisTransaction/RepayLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionList/frmTransactionList.cs:2308` |  |  |
| `api/HisTransaction/RepayUnlock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionList/frmTransactionList.cs:2325` |  |  |
| `api/HisTransaction/RequestCancel` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AggrHospitalFees/frmReCancel.cs:76` |  |  |
| `api/HisTransaction/Uncancel` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleTransactionList/frmExpMestSaleTransactionList__Plus_Print.cs:188` |  |  |
| `api/HisTransaction/Unlock` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionList/frmTransactionList.cs:2324` |  | chỉ có trong dòng chú thích |
| `api/HisTransaction/UnrejectCancellationRequest` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionList/frmTransactionList.cs:3724` |  |  |
| `api/HisTransaction/UpdateBordereauAttachInfo` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__AttachBordereau.cs:150` | `HIS_TRANSACTION_UPDATE_BORDEREAU_ATTACH_INFO` |  |
| `api/HisTransaction/UpdateEInvoiceUrl` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ProviderBehavior/VIETTEL/VIETTELBehavior.cs:547` |  |  |
| `api/HisTransaction/UpdateFile` | T | Mos | Post | 6 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction__Plus__Button.cs:1294` |  |  |
| `api/HisTransaction/UpdateInfo` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionInfoEdit/frmTransactionInfoEdit.cs:984` |  |  |
| `api/HisTransaction/UpdateInvoiceInfo` | K+T | Mos | Post | 13 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction__Plus__Button.cs:297` | `HIS_TRANSACTION_UPDATE_INVOICEINFO` |  |
| `api/HisTransaction/UpdateInvoiceListInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ElectronicBillTotal/FormElectronicBillTotal.cs:1118` |  |  |
| `api/HisTransaction/UpdateNationalCode` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDrugstore/frmContactDrugstore.cs:682` |  |  |
| `api/HisTransaction/UpdateNumOrder` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionList/frmTransactionList.cs:2534` |  |  |
| `api/HisTransaction/UpdatePayformDetails` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBillDetail/frmTransactionBillDetail__Plus__PayformGrid.cs:206` |  |  |
| `api/HisTransactionDiscount/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__GridDiscount.cs:786` | `HIS_TRANSACTION_DISCOUNT_DELETE` |  |
| `api/HisTransactionDiscount/Get` | K | Mos | Post | 7 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__Button.cs:4484` | `HIS_TRANSACTION_DISCOUNT_GET` |  |
| `api/HisTransactionPayform/Get` | T | Mos | Get | 8 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBillDetail/frmTransactionBillDetail__Plus__PayformGrid.cs:133` |  |  |
| `api/HisTransactionReason/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionReason/HisTransactionReason/frmHisTransactionReason.cs:1029` | `HisTransactionReason_CHANGE_LOCK` |  |
| `api/HisTransactionReason/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionReason/HisTransactionReason/frmHisTransactionReason.cs:771` | `HisTransactionReason_CREATE` |  |
| `api/HisTransactionReason/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionReason/HisTransactionReason/frmHisTransactionReason.cs:689` | `HisTransactionReason_DELETE` |  |
| `api/HisTransactionReason/Get` | K | Mos | Get, GetRO | 6 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionReason/HisTransactionReason/frmHisTransactionReason.cs:325` | `HisTransactionReason_GET` |  |
| `api/HisTransactionReason/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionReason/HisTransactionReason/frmHisTransactionReason.cs:781` | `HisTransactionReason_UPDATE` |  |
| `api/HisTransfusion/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BloodTransfusion/frmBloodTransfusion.cs:739` |  |  |
| `api/HisTransfusion/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BloodTransfusion/frmBloodTransfusion.cs:1235` |  |  |
| `api/HisTransfusion/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BloodTransfusion/frmBloodTransfusion.cs:292` |  |  |
| `api/HisTransfusion/GetView` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.BrowseExportTicket/frmBrowseExportTicket.cs:1559` |  |  |
| `api/HisTransfusion/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BloodTransfusion/frmBloodTransfusion.cs:1311` |  |  |
| `api/HisTransfusionSum/CreateOrUpdateSdo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BloodTransfusion/frmBloodTransfusion.cs:1431` |  |  |
| `api/HisTransfusionSum/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BloodTransfusion/frmBloodTransfusion.cs:1154` |  |  |
| `api/HisTransfusionSum/GetView` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.BloodTransfusion/frmBloodTransfusion.cs:171` |  |  |
| `api/HisTransReq/CheckQrStatus` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.CreateTransReqQR/CreateTransReqQR/frmCreateTransReqQR.cs:3652` |  |  |
| `api/HisTransReq/CreateBill` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintBordereau/BankQrCode/CreateBankQrCodeProcessor.cs:179` |  |  |
| `api/HisTransReq/CreateBillTwoBook` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBillTwoInOne/frmTransactionBillTwoInOne__Plus__Button.cs:408` |  |  |
| `api/HisTransReq/CreateByOutStockPrescription` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/OutStockPresQr/OutStockPresQrProcessor.cs:74` | `HIS_TRANS_REQ__CREATE_BY_OUT_STOCK_PRESCRIPTION` |  |
| `api/HisTransReq/CreateRepay` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RefundByTransfer/FormRefundByTransfer.cs:496` |  |  |
| `api/HisTransReq/CreateSDO` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.Bordereau/frmBordereau.cs:3557` |  |  |
| `api/HisTransReq/Get` | T | Mos | Get | 10 | `HIS/Plugins/HIS.Desktop.Plugins.AssignService/AssignService/frmAssignService.cs:10517` |  |  |
| `api/HisTransReq/QrPaymentCancel` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.CreateTransReqQR/CreateTransReqQR/frmCreateTransReqQR.cs:1161` |  |  |
| `api/HisTransReq/QrPaymentGenerate` | T | Mos | Post | 1 | `HIS/HIS.Desktop.Common.BankQrCode/QrCodeProcessor.cs:97` |  |  |
| `api/HisTransReq/QrPaymentGenerateImg` | T | Mos | Post | 1 | `HIS/HIS.Desktop.Common.BankQrCode/QrCodeProcessor.cs:65` |  |  |
| `api/HisTransReq/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.CreateTransReqQR/CreateTransReqQR/frmCreateTransReqQR.cs:1110` |  |  |
| `api/HisTransReq/UpdateBankInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintBordereau/BankQrCode/CreateBankQrCodeProcessor.cs:296` |  |  |
| `api/HisTreatemnt/Get` | K | — | — | 8 | `HIS/Plugins/HIS.Desktop.Plugins.AssignNoneMediService/RequestUriStore.cs:39` | `HIS_TREATMENT_GET` | hằng chưa thấy dùng |
| `api/HisTreatment/AppointmentRemind` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentAppointment/TreatmentAppointment/frmTreatmentAppointment.cs:770` | `MOSHIS_HIS_TREATMENT_APPOINTMENT_REMIND` |  |
| `api/HisTreatment/AppointmentUnremind` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentAppointment/TreatmentAppointment/frmTreatmentAppointment.cs:804` | `MOSHIS_HIS_TREATMENT_APPOINTMENT_UNREMIND` |  |
| `api/HisTreatment/ApprovalStore` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentRecordChecking/RecordChecking/FormHisTreatmentRecordChecking__Approve.cs:111` | `HIS_TREATMENT_APPROVALSTORE` |  |
| `api/HisTreatment/ApproveFinish` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/ApprovalFinish/FormApprovalFinish.cs:106` |  |  |
| `api/HisTreatment/CancelFundPayTime` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentFundList/frmTreatmentList.cs:818` |  |  |
| `api/HisTreatment/CancelTemporaryLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Transaction/UCTransaction.cs:1443` |  |  |
| `api/HisTreatment/CheckDataStore` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStore/ChooseStore/ChooseStore_TIM.cs:116` |  |  |
| `api/HisTreatment/CheckExistsTreatmentOrder` | T | Mos | PostRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterV2/RunV3/UCRegister__Save.cs:1073` |  |  |
| `api/HisTreatment/CheckServiceFollow` | K+T | Mos | Post | 5 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionYHCT/AssignPrescription/frmAssignPrescription__Save.cs:926` | `HIS_TREATHER__CHECKSERVICE_fOLLOW` |  |
| `api/HisTreatment/ClearTranPatiBookInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TranPatiDocumentInfo/UCTranPatiDocumentInfo.cs:867` |  |  |
| `api/HisTreatment/ConfirmUnfinish` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.PrepareAndExport/Popup/frmRequirements .cs:99` |  |  |
| `api/HisTreatment/DeleteEndInfo` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentFinish/FormTreatmentFinish.cs:6710` |  |  |
| `api/HisTreatment/DeleteTestData` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/UCTreatmentList.cs:2412` |  |  |
| `api/HisTreatment/DocumentViewCount` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentInspection/TreatmentInspection/UCTreatmentInspection.cs:701` |  |  |
| `api/HisTreatment/GetByImportView1` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ExpXml4210ObOtherBHYT/UCExportXml.cs:2232` |  |  |
| `api/HisTreatment/GetDynamic` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD4210/UCExportXml.cs:2595` |  |  |
| `api/HisTreatment/GetFeeView1` | K | Mos | GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentGuaranteeList/HIS.Desktop.Plugins.TreatmentGuaranteeList/TreatmentGuaranteeList/UCTreatmentGuaranteeList.cs:697` | `GET_TREATMENT_FEE` |  |
| `api/HisTreatment/GetFeeView2` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentFundList/frmTreatmentList.cs:354` |  |  |
| `api/HisTreatment/GetFeeView3` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EInvoiceCreate/FormEInvoiceCreate.cs:187` |  |  |
| `api/HisTreatment/GetFeeView4` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/Print/ExamServiceReqExcuteControl__Print___Load.cs:227` |  |  |
| `api/HisTreatment/GetForEmr` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.FormMedicalRecord/Process/MediRecordProcessor.cs:110` |  |  |
| `api/HisTreatment/GetInfoForRecordChecking` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentRecordChecking/RecordChecking/FormHisTreatmentRecordChecking.cs:346` |  |  |
| `api/HisTreatment/GetKioskInformation` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.KioskInformation/frmGreetingScreen.cs:188` |  |  |
| `api/HisTreatment/GetLView` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentHistory/frmTreatmentHistory.cs:767` |  |  |
| `api/HisTreatment/GetLView2` | T | Mos | Get, GetAsync | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl__Load.cs:486` |  |  |
| `api/HisTreatment/GetLView3` | K+T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStoreV2/UCMedicalStoreV2.cs:703` | `HIS_TREATMENT_GETVIEW` |  |
| `api/HisTreatment/GetMissingInvoiceInfoMaterialByTreatmentId` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentFinish/FormTreatmentFinish.cs:2265` |  |  |
| `api/HisTreatment/GetNextStoreBordereauCode` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InsuranceExpertise/UCInsuranceExpertise.cs:1207` |  |  |
| `api/HisTreatment/GetPaylaterFeeStatus` | K+T | Mos | Get, GetAsync | 8 | `HIS/Plugins/HIS.Desktop.Plugins.FeeHospitalWarning/UCFeeWarning.cs:630` | `HIS_TREATMENT__GET_PAYLATER_FEE_STATUS` |  |
| `api/HisTreatment/GetRationNotApprove` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentFinish/FormTreatmentFinish_Warning.cs:694` |  |  |
| `api/HisTreatment/GetSdoById` | K | — | — | 1 | `UC/HIS.UC.FormType/RequestUriStore.cs:505` | `HIS_TREATMENT_SDO` | hằng chưa thấy dùng |
| `api/HisTreatment/GetTreatmentWithPatientTypeInfoSdo` | K+T | Mos | Get | 45 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed.cs:1121` | `HIS_TREATMENT_GET_TREATMENT_WITH_PATIENT_TYPE_INFO_SDO` |  |
| `api/HisTreatment/GetVIEW` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/Print/UCTreatmentList__Print.cs:1481` |  | khác hoa thường với `api/HisTreatment/GetView` trong kho chung |
| `api/HisTreatment/GetView10` | T | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXml2076/UCExportXml2076.cs:370` |  |  |
| `api/HisTreatment/GetView11` | K+T | Mos | GetRO | 6 | `HIS/Plugins/HIS.Desktop.Plugins.DeathInformationList/UcDeathInformationList.cs:327` | `HIS_TREATMENT_GETVIEW11` |  |
| `api/HisTreatment/GetView12` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD130/UCExportXml.cs:2558` |  |  |
| `api/HisTreatment/GetView4` | K+T | Mos | Get, GetAsync, GetRO | 28 | `HIS/Plugins/HIS.Desktop.Plugins.ApproveKskTreatment/UCApproveKskTreatment.cs:935` | `HIS_TREATMENT_GETVIEW4` (+4) |  |
| `api/HisTreatment/GetView7` | K | — | — | 12 | `HIS/Plugins/HIS.Desktop.Plugins.AssignNoneMediService/RequestUriStore.cs:34` | `HIS_TREATMENT_GETVIEW_7` | hằng chưa thấy dùng |
| `api/HisTreatment/GetView9` | T | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStore/UCMedicalStore.cs:394` |  |  |
| `api/HisTreatment/GetZaloTemplates` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentAppointment/SelectZaloTemplate/frmSelectZaloTemplate.cs:387` | `MOSHIS_HIS_TREATMENT_GET_ZALO_TEMPLATES` |  |
| `api/HisTreatment/HandledRejectStore` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/UCTreatmentList_Right_Click.cs:836` |  |  |
| `api/HisTreatment/HeinApproval` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InsuranceExpertise/UCInsuranceExpertise__Plus__Button.cs:721` |  |  |
| `api/HisTreatment/Lock` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Bordereau/frmBordereau.cs:3649` |  |  |
| `api/HisTreatment/OutOfMediRecord` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStoreV2/UCMedicalStoreV2.cs:2582` |  |  |
| `api/HisTreatment/OutOfMediRecordList` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentInspection/TreatmentInspection/UCTreatmentInspection.cs:567` | `HIS_TREATMENT_OUT_OF_MEDI_RECORD_LIST` |  |
| `api/HisTreatment/RecordInspectionApprove` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentInspection/TreatmentInspection/UCTreatmentInspection.cs:639` | `HIS_TREATMENT_RECORD_INSPECTION_APPROVE` |  |
| `api/HisTreatment/RecordInspectionReject` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentInspection/frmRefuseApprove.cs:89` | `HIS_TREATMENT_RECORD_INSPECTION_REJECT` |  |
| `api/HisTreatment/RecordInspectionUnapprove` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentInspection/TreatmentInspection/UCTreatmentInspection.cs:791` | `HIS_TREATMENT_RECORD_INSPECTION_UN_APPROVE` |  |
| `api/HisTreatment/RecordInspectionUnreject` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentInspection/TreatmentInspection/UCTreatmentInspection.cs:834` | `HIS_TREATMENT_RECORD_INSPECTION_UN_REJECT` |  |
| `api/HisTreatment/RejectStore` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentRecordChecking/RecordChecking/frmContentFailed.cs:116` |  |  |
| `api/HisTreatment/RequestUnfinish` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/UCTreatmentList_Right_Click.cs:404` |  |  |
| `api/HisTreatment/SendAppointmentZalo` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentAppointment/TreatmentAppointment/frmTreatmentAppointment__SendZalo.cs:250` | `MOSHIS_HIS_TREATMENT_SEND_APPOINTMENT_ZALO` |  |
| `api/HisTreatment/SendOldPatientToOldSystem` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/UCTreatmentList_Right_Click.cs:995` |  |  |
| `api/HisTreatment/SendToOldSystem` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/UCTreatmentList_Right_Click.cs:2940` |  |  |
| `api/HisTreatment/SetEndCode` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentFinish/FormTreatmentFinish.cs:4689` |  |  |
| `api/HisTreatment/SetStoreBordereauCode` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InsuranceExpertise/UCInsuranceExpertise.cs:1252` |  |  |
| `api/HisTreatment/SetTranPatiBookInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TranPatiDocumentInfo/UCTranPatiDocumentInfo.cs:926` |  |  |
| `api/HisTreatment/Store` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStoreV2/Popup/frmSaveStore.cs:719` |  |  |
| `api/HisTreatment/SyncDeath` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DeathInformationList/UcDeathInformationList.cs:1362` |  |  |
| `api/HisTreatment/TemporaryLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Transaction/UCTransaction.cs:1447` |  |  |
| `api/HisTreatment/TransferXml` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/UCTreatmentList.cs:3674` |  |  |
| `api/HisTreatment/TreatmentFinishCheck` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentFinish/FormTreatmentFinish.cs:6096` |  |  |
| `api/HisTreatment/UnapprovalStore` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentRecordChecking/RecordChecking/FormHisTreatmentRecordChecking__Approve.cs:172` | `HIS_TREATMENT_UNAPPROVALSTORE` |  |
| `api/HisTreatment/UnapproveFinish` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/Run/UCBedRoomPartial__Pluss__Popup.cs:3001` |  |  |
| `api/HisTreatment/Unlock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Transaction/UCTransaction__Plus__Button.cs:251` |  |  |
| `api/HisTreatment/UnrejectStore` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStoreV2/UCMedicalStoreV2.cs:3274` |  |  |
| `api/HisTreatment/UpdateAppointmentInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AppointmentInfo/fromAppointmentInfo.cs:786` |  |  |
| `api/HisTreatment/UpdateCareLevel` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/Popup/frmCareLevel.cs:165` |  |  |
| `api/HisTreatment/UpdateCollinearXmlResult` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD4210/UCExportXml.cs:2523` |  |  |
| `api/HisTreatment/UpdateCommonInfoSdo` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentIcdEdit/FormTreatmentIcdEdit.cs:2229` | `HIS_TREATMENT_UPDATE_COMMON_INFO` |  |
| `api/HisTreatment/UpdateCompensation` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/UCTreatmentList_Right_Click.cs:3315` | `HIS_TREATMENT_UPDATE_COMPENSATION` |  |
| `api/HisTreatment/UpdateCsdl4750FinishInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD130/UCExportXml.cs:5316` |  |  |
| `api/HisTreatment/UpdateDataStoreId` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStore/UCMMedicalStore.cs:569` |  |  |
| `api/HisTreatment/UpdateDeathInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisDeathInfo/frmHisDeathInfo.cs:259` |  |  |
| `api/HisTreatment/UpdateDoctorInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/frmDoctorTreatment.cs:115` |  |  |
| `api/HisTreatment/UpdateEmrCover` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.FormMedicalRecord/Process/MediRecordProcessor.cs:1994` |  |  |
| `api/HisTreatment/UpdateEpidemiologyInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EpidemiologyInfo/frmEpidemiologyInfo.cs:165` |  |  |
| `api/HisTreatment/UpdateExportedXml2076` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXml2076/UCExportXml2076.cs:1127` |  |  |
| `api/HisTreatment/UpdateExportedXml3220` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXml3220/UCExportXml3220.cs:1464` |  |  |
| `api/HisTreatment/UpdateExtraEndInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PregnancyRest/FormPregnancyRest.cs:1084` |  |  |
| `api/HisTreatment/UpdateFundInfo` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentFundInfo/FormTreatmentFundInfo.cs:235` | `HIS_TREATMENT_UPDATE_FUND_INFO` |  |
| `api/HisTreatment/UpdateFundPayTime` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentFundList/FundPay/frmFundPay.cs:405` |  |  |
| `api/HisTreatment/UpdateGuaranteeInfo` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentGuaranteeList/HIS.Desktop.Plugins.TreatmentGuaranteeList/TreatmentGuaranteeList/UCTreatmentGuaranteeList.cs:899` | `UPDATE_GUARANTEE_INFO` |  |
| `api/HisTreatment/UpdateJsonForm` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.FormOtherTreatment/FormOtherTreatmentProcessor.cs:623` |  |  |
| `api/HisTreatment/UpdateListDataStoreId` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStore/ChooseStore/ChooseStore_TIM.cs:251` |  |  |
| `api/HisTreatment/UpdateNcdWhoStatus` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.ConnectWhoCnd/ConnectWhoCndProcessor.cs:519` |  |  |
| `api/HisTreatment/UpdateTranPatiInfo` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTranPatiOutInfo/frmHisTranPatiOut.cs:908` |  |  |
| `api/HisTreatment/UpdateTuberculosisIssuedInfo` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/ChooseMediStock/frmTuberCulosis.cs:194` |  |  |
| `api/HisTreatment/UpdateXml130Info` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD130/UCExportXml.cs:4843` |  |  |
| `api/HisTreatment/UpdateXmlResult` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD4210/UCExportXml.cs:2536` |  |  |
| `api/HisTreatment/UploadEmr` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/UCTreatmentList_Right_Click.cs:2771` |  |  |
| `api/HisTreatmentBedRoom/Dashboard` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DashboardTreatmentBedRoom/frmDashboard.cs:300` |  |  |
| `api/HisTreatmentBedRoom/Get` | T | Mos | Get | 9 | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/PrintMps000338.cs:138` |  |  |
| `api/HisTreatmentBedRoom/GetDHisTreatmentBedRoom1` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedRoomIn/RequestUriStore.cs:28` | `HIS_TREATMENT_BED_ROOM_GET_D_HIS_TREATMENT_BED_ROOM_1` | hằng chưa thấy dùng |
| `api/HisTreatmentBedRoom/GetLView` | K+T | Mos | Get, GetRO | 9 | `HIS/Plugins/HIS.Desktop.Plugins.AssignNutritionRefectory/frmAssign.cs:634` | `HIS_TREATMENT_BED_ROOM_GETLVIEW` |  |
| `api/HisTreatmentBedRoom/getLView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/Run/UCBedRoomPartial__Pluss__Popup.cs:454` |  |  |
| `api/HisTreatmentBedRoom/GetView1` | T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentBedRoomList/frmTreatmentBedRoomList.cs:255` |  |  |
| `api/HisTreatmentBedRoom/SetObservedTime` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/FrmFollow.cs:158` |  |  |
| `api/HisTreatmentBedRoom/UpdateTime` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentBedRoomList/frmTreatmentBedRoomList.cs:679` |  |  |
| `api/HisTreatmentBorrow/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStore/Borrow/TreatmentBorrow.cs:120` |  |  |
| `api/HisTreatmentBorrow/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStore/UCMedicalStore.cs:1128` |  |  |
| `api/HisTreatmentBorrow/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentBorrowList/UCTreatmentBorrowList.cs:534` |  |  |
| `api/HisTreatmentBorrow/Receive` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentBorrowList/UCTreatmentBorrowList.cs:638` |  |  |
| `api/HisTreatmentEndType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentEndType/HisTreatmentEndType/frmHisTreatmentEndType.cs:1172` | `MOSHIS_TREATMENT_END_TYPE_CHANGE_LOCK` |  |
| `api/HisTreatmentEndType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentEndType/HisTreatmentEndType/frmHisTreatmentEndType.cs:848` | `MOSHIS_TREATMENT_END_TYPE_CREATE` |  |
| `api/HisTreatmentEndType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentEndType/HisTreatmentEndType/frmHisTreatmentEndType.cs:764` | `MOSHIS_TREATMENT_END_TYPE_DELETE` |  |
| `api/HisTreatmentEndType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentEndType/HisTreatmentEndType/frmHisTreatmentEndType.cs:859` | `MOSHIS_TREATMENT_END_TYPE_UPDATE` |  |
| `api/HisTreatmentEndTypeExt/Get` | T | Mos | Get, GetAsync | 3 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:354` |  |  |
| `api/HisTreatmentExt/Get` | T | Mos | Get | 8 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl.cs:506` |  |  |
| `api/HisTreatmentFile/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentFile/frmTreatmentFile.cs:695` |  |  |
| `api/HisTreatmentFile/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentFile/frmTreatmentFile.cs:1315` |  |  |
| `api/HisTreatmentFile/Get` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentFile/frmTreatmentFile.cs:224` |  |  |
| `api/HisTreatmentFile/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentFile/frmTreatmentFile.cs:1514` |  |  |
| `api/HisTreatmentLog/Get` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransDepartment/HisRequestUriStore.cs:29` | `HIS_TREATMENT_LOG` | hằng chưa thấy dùng |
| `api/HisTreatmentLogging/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentLockList/frmTreatmentLockList.cs:99` |  |  |
| `api/HisTreatmentRoom/Changelock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentRoom/HisTreatmentRoom/frmHisTreatmentRoom.cs:736` | `HisTreatmentRoom_Changelock` |  |
| `api/HisTreatmentRoom/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentRoom/HisTreatmentRoom/frmHisTreatmentRoom.cs:306` | `HisTreatmentRoom_Create` |  |
| `api/HisTreatmentRoom/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportTreatmentRoom/frmHisImportTreatmentRoom.cs:485` |  |  |
| `api/HisTreatmentRoom/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentRoom/HisTreatmentRoom/frmHisTreatmentRoom.cs:794` | `HisTreatmentRoom_Delete` |  |
| `api/HisTreatmentRoom/Get` | K+T | Mos | Get, GetRO | 7 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportTreatmentRoom/frmHisImportTreatmentRoom.cs:110` | `HisTreatmentRoom_Get` |  |
| `api/HisTreatmentRoom/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentRoom/HisRequestUriStore.cs:30` | `HisTreatmentRoom_GetView` | hằng chưa thấy dùng |
| `api/HisTreatmentRoom/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentRoom/HisTreatmentRoom/frmHisTreatmentRoom.cs:320` | `HisTreatmentRoom_Update` |  |
| `api/HisTreatmentType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentType/HisTreatmentTypeForm__AddLock.cs:286` | `MOSHIS_TREATMENT_TYPE_GROUP_CHANGE_LOCK` |  |
| `api/HisTreatmentType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentType/HisTreatmentTypeForm__AddLock.cs:209` | `MOSHIS_TREATMENT_TYPE_CREATE` |  |
| `api/HisTreatmentType/Delete` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentType/HisRequestUriStore.cs:29` | `MOSHIS_TREATMENT_TYPE_DELETE` | hằng chưa thấy dùng |
| `api/HisTreatmentType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisTreatmentType/HisTreatmentTypeForm.cs:1145` | `MOSHIS_TREATMENT_TYPE_UPDATE` |  |
| `api/HisTreatmentXml/UpdateXmlInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXml3220/UCExportXml3220.cs:2227` |  |  |
| `api/HisTuberculosisTreat/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTuberclusisTreatment/frmTuberclusisTreatment.cs:304` |  |  |
| `api/HisTuberculosisTreat/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTuberclusisTreatment/frmTuberclusisTreatment.cs:486` |  |  |
| `api/HisTuberculosisTreat/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD130/UCExportXml.cs:2407` |  |  |
| `api/HisTuberculosisTreat/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisTuberclusisTreatment/frmTuberclusisTreatment.cs:294` |  |  |
| `api/HisTypeAlterBhyt/GetView` | K | — | — | 1 | `UC/HIS.UC.FormType/RequestUriStore.cs:525` | `HIS_PATIENT_TYPE_ALTER_BHYT_GETVIEW` | hằng chưa thấy dùng |
| `api/HisUnlimitReason/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisUnlimitReason/HisRequestUriStore1.cs:32` | `MOSHIS_UNLIMITREASON_CHANGELOCK` | hằng chưa thấy dùng |
| `api/HisUnlimitReason/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisUnlimitReason/HisRequestUriStore1.cs:28` | `MOSHIS_UNLIMITREASON_CREATE` | hằng chưa thấy dùng |
| `api/HisUnlimitReason/Delete` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisUnlimitReason/HisRequestUriStore1.cs:29` | `MOSHIS_UNLIMITREASON_DELETE` | hằng chưa thấy dùng |
| `api/HisUnlimitReason/Get` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisUnlimitReason/HisRequestUriStore1.cs:31` | `MOSHIS_UNLIMITREASON_GET` | hằng chưa thấy dùng |
| `api/HisUnlimitReason/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisUnlimitReason/HisRequestUriStore1.cs:30` | `MOSHIS_UNLIMITREASON_UPDATE` | hằng chưa thấy dùng |
| `api/HisUserAccountBook/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisUserAccountBook/HisRequestUriStore.cs:32` | `HIS_USER_ACCOUNT_BOOK_CHANGELOCK` | hằng chưa thấy dùng |
| `api/HisUserAccountBook/CopyByAccountBook` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisUserAccountBook/Design/frmUserAccountBook/frmUserAccountBook.cs:1591` |  | chỉ có trong dòng chú thích |
| `api/HisUserAccountBook/CopyByUser` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisUserAccountBook/Design/frmUserAccountBook/frmUserAccountBook.cs:1510` |  | chỉ có trong dòng chú thích |
| `api/HisUserAccountBook/Create` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AccountBook/UCHisAccountBookList_Event.cs:124` | `HIS_USER_ACCOUNT_BOOK_CREATE` |  |
| `api/HisUserAccountBook/Delete` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisUserAccountBook/HisRequestUriStore.cs:29` | `HIS_USER_ACCOUNT_BOOK_DELETE` | hằng chưa thấy dùng |
| `api/HisUserAccountBook/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisUserAccountBook/HisRequestUriStore.cs:28` | `HIS_USER_ACCOUNT_BOOK_GET_VIEW` | hằng chưa thấy dùng |
| `api/HisUserAccountBook/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisUserAccountBook/HisRequestUriStore.cs:31` | `HIS_USER_ACCOUNT_BOOK_UPDATE` | hằng chưa thấy dùng |
| `api/HisUserGroupTemp/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestInveUser/Run/frmUserGroupTempCreate.cs:110` |  |  |
| `api/HisUserGroupTemp/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestInveUser/Run/frmHisMestInveUser.cs:143` |  |  |
| `api/HisUserGroupTempDt/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMestInveUser/Run/frmHisMestInveUser.cs:845` |  |  |
| `api/HisUserInvoiceBook/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InvoiceBook/UCInvoiceBook.cs:440` |  |  |
| `api/HisUserRoom/CopyByLoginname` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RoomAccount/UCRoomAccount.cs:1447` |  |  |
| `api/HisUserRoom/CopyByRoom` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RoomAccount/UCRoomAccount.cs:1345` |  |  |
| `api/HisUserRoom/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisUserRoomImport/HisUserRoomImport/frmHisUserRoomImport.cs:482` |  |  |
| `api/HisVaccAppointment/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.VaccinationExam/UCVaccinationExam__Load.cs:779` |  |  |
| `api/HisVaccExamResult/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.VaccinationExam/UCVaccinationExam__Load.cs:185` |  |  |
| `api/HisVaccHealthStt/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Vaccination/UCVaccination.cs:249` |  |  |
| `api/HisVaccination/AssignCreate` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TrackImmunizationHistoryInfor/frmTrackImmunizationHistoryInfor.cs:457` |  |  |
| `api/HisVaccination/ChangeMedicine` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterVaccination/FormEdit/frmMedicine.cs:294` |  |  |
| `api/HisVaccination/Delete` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterVaccination/RunV3/UCRegister.cs:952` |  |  |
| `api/HisVaccination/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterV3/RunV3/UCRegister.cs:456` |  |  |
| `api/HisVaccination/GetView` | T | Mos | Get, GetRO | 7 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatient/UCHisPatient.cs:600` |  |  |
| `api/HisVaccination/Process` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Vaccination/UCVaccination.cs:884` |  |  |
| `api/HisVaccination/UnReact` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Vaccination/UCVaccination.cs:1270` |  |  |
| `api/HisVaccination/UpdateReactInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Vaccination/UCVaccination.cs:981` |  |  |
| `api/HisVaccinationExam/CancelFinish` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.VaccinationExam/UCVaccinationExam__RightClick.cs:83` |  |  |
| `api/HisVaccinationExam/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.VaccinationExamList/frmVaccinationExamList.cs:495` |  |  |
| `api/HisVaccinationExam/Finish` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.VaccinationExam/UCVaccinationExam.cs:2122` |  |  |
| `api/HisVaccinationExam/Get` | K+T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.CallPatientExam/FormWaitingScreen.cs:479` | `MOS_HIS_VACCINATION_EXAM_GET` |  |
| `api/HisVaccinationExam/GetView` | T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterV3/RunV3/UCRegister__Print.cs:284` |  |  |
| `api/HisVaccinationExam/Register` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterVaccination/RunV3/UCRegister__Save.cs:159` |  |  |
| `api/HisVaccinationExam/Treat` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.VaccinationExam/UCVaccinationExam.cs:253` |  |  |
| `api/HisVaccinationExam/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.UpdateVaccinationExam/HisRequestUriStore.cs:29` | `MOS_HIS_VACCINATION_EXAM_UPDATE` | chỉ có trong dòng chú thích |
| `api/HisVaccinationExam/UpdateSdo` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.UpdateVaccinationExam/Run/frmUpdateVaccinationExam.cs:361` | `MOS_HIS_VACCINATION_EXAM_UPDATE` |  |
| `api/HisVaccinationReact/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Vaccination/UCVaccination.cs:241` |  |  |
| `api/HisVaccinationResult/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterVaccination/FormEdit/frmMedicine.cs:162` |  |  |
| `api/HisVaccinationStt/get` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.CallPatientVer7/ChooseRoomForWaitingScreenProcess.cs:140` |  | chỉ có trong dòng chú thích |
| `api/HisVaccinationVrpl/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Vaccination/UCVaccination.cs:623` |  |  |
| `api/HisVaccinationVrty/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Vaccination/UCVaccination.cs:1636` |  |  |
| `api/HisVaccineType/Changelock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisVaccineType/HisVaccineType/frmHisVaccineType.cs:694` | `HisVaccineType_Changelock` |  |
| `api/HisVaccineType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisVaccineType/HisVaccineType/frmHisVaccineType.cs:287` | `HisVaccineType_Create` |  |
| `api/HisVaccineType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisVaccineType/HisVaccineType/frmHisVaccineType.cs:758` | `HisVaccineType_Delete` |  |
| `api/HisVaccineType/Get` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.EnterKskInfomantionVer2/Run/frmEnterKskInfomantionVer2___PrintMPS.cs:352` | `HisVaccineType_Get` |  |
| `api/HisVaccineType/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisVaccineType/HisRequestUriStore.cs:30` | `HisVaccineType_GetView` | hằng chưa thấy dùng |
| `api/HisVaccineType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisVaccineType/HisVaccineType/frmHisVaccineType.cs:303` | `HisVaccineType_Update` |  |
| `api/HisVaccReactPlace/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Vaccination/UCVaccination.cs:253` |  |  |
| `api/HisVaccReactType/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Vaccination/UCVaccination.cs:257` |  |  |
| `api/HisVaexVaer/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.VaccinationExam/UCVaccinationExam__Load.cs:484` |  |  |
| `api/HisVitaminA/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.VitaminAList/UCVitaminA.cs:378` |  |  |
| `api/HisVitaminA/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.VitaminAList/UCVitaminA.cs:535` |  |  |
| `api/HisVitaminA/GetView` | T | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatient/UCHisPatient.cs:524` |  |  |
| `api/HisVitaminA/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.VitaminA/UCVitaminA.cs:494` |  |  |
| `api/HisWarningFeeCfg/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EstablishHisWarningFEECFG/HIS.Desktop.Plugins.EstablishHisWarningFEECFG/EstablishHisWarningFEECFG/frmEstablishHisWarningFEECFG.cs:1118` | `MOSHIS_WARNING_FEE_CFG_CHANGE_LOCK` |  |
| `api/HisWarningFeeCfg/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EstablishHisWarningFEECFG/HIS.Desktop.Plugins.EstablishHisWarningFEECFG/EstablishHisWarningFEECFG/frmEstablishHisWarningFEECFG.cs:838` | `MOSHIS_WARNING_FEE_CFG_CREATE` |  |
| `api/HisWarningFeeCfg/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EstablishHisWarningFEECFG/HIS.Desktop.Plugins.EstablishHisWarningFEECFG/EstablishHisWarningFEECFG/frmEstablishHisWarningFEECFG.cs:756` | `MOSHIS_WARNING_FEE_CFG_DELETE` |  |
| `api/HisWarningFeeCfg/Get` | K | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EstablishHisWarningFEECFG/HIS.Desktop.Plugins.EstablishHisWarningFEECFG/EstablishHisWarningFEECFG/frmEstablishHisWarningFEECFG.cs:332` | `MOSHIS_WARNING_FEE_CFG_GET` |  |
| `api/HisWarningFeeCfg/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EstablishHisWarningFEECFG/HIS.Desktop.Plugins.EstablishHisWarningFEECFG/EstablishHisWarningFEECFG/frmEstablishHisWarningFEECFG.cs:848` | `MOSHIS_WARNING_FEE_CFG_UPDATE` |  |
| `api/HisWorkingShift/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisWorkingShift/HisWorkingShift/frmWorkingShift.cs:739` | `WorkingShift_CHANGELOCK` |  |
| `api/HisWorkingShift/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisWorkingShift/HisWorkingShift/frmWorkingShift.cs:375` | `WorkingShift_Create` |  |
| `api/HisWorkingShift/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisWorkingShift/HisWorkingShift/frmWorkingShift.cs:802` | `WorkingShift_DELETE` |  |
| `api/HisWorkingShift/Get` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccountBookListImport/HisAccountBookListImport/frmHisAccountBookListImport.cs:265` | `WorkingShift_GET` |  |
| `api/HisWorkingShift/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisWorkingShift/HisRequestUriStore.cs:29` | `WorkingShift_GETVIEW` | hằng chưa thấy dùng |
| `api/HisWorkingShift/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisWorkingShift/HisWorkingShift/frmWorkingShift.cs:389` | `WorkingShift_UPDATE` |  |
| `api/HisWorkPlace/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisWorkPlace/HIS.Desktop.Plugins.HisWorkPlace/HisWorkPlace/frmHisWorkPlace.cs:1143` |  |  |
| `api/HisWorkPlace/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisWorkPlace/HIS.Desktop.Plugins.HisWorkPlace/HisWorkPlace/frmHisWorkPlace.cs:721` | `MOSHIS_WORK_PLACE_DELETE` |  |
| `api/HisWorkPlace/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisWorkPlace/HIS.Desktop.Plugins.HisWorkPlace/HisWorkPlace/frmHisWorkPlace.cs:812` | `MOSHIS_WORK_PLACE_UPDATE` |  |
