# Phụ lục URI ngoài danh mục — controller khác

> Phạm vi: 603 URI, từ `api/Account/Login` đến `api/VvaVoiceCommand/Update` · Nguồn: kho URI riêng của module và chuỗi URI viết thẳng tại chỗ gọi · Mức xác minh: Sinh tự động từ nguồn ngày 28/10/2026; cột Kênh và Lời gọi chỉ lấy từ những chỗ gọi khớp mẫu tìm kiếm

Đây là phụ lục dữ liệu của [05-api-extra.md](05-api-extra.md). Ý nghĩa các cột, cách sinh lại và giới hạn xem ở file đó. Sắp theo URI, không phân biệt hoa thường.

## Danh sách

| URI | Nguồn | Kênh | Lời gọi | Số file | Vị trí tiêu biểu | Hằng | Ghi chú |
|---|---|---|---|---|---|---|---|
| `api/Account/Login` | K | ? | — | 3 | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ProviderBehavior/MOBIFONE/MIBIFONEBehavior.cs:660` | `MobifoneLogin` |  |
| `api/AcsApplication/ChangeLock` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsApplication/AcsApplication/frmAcsApplication.cs:1187` | `ACS_APPLICATION_CHANGELOCK` |  |
| `api/AcsApplication/Create` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsApplication/AcsApplication/frmAcsApplication.cs:822` | `ACS_APPLICATION_CREATE` |  |
| `api/AcsApplication/Delete` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsApplication/AcsApplication/frmAcsApplication.cs:737` | `ACS_APPLICATION_DELETE` |  |
| `api/AcsApplication/Get` | K+T | Acs | Get, GetRO | 7 | `HIS/Plugins/ACS.Desktop.Plugins.AcsApplicationRole/UCAcsApplicationRole.cs:356` | `ACS_APPLICATION_GET` |  |
| `api/AcsApplication/Update` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsApplication/AcsApplication/frmAcsApplication.cs:833` | `ACS_APPLICATION_UPDATE` |  |
| `api/AcsApplicationRole/CreateList` | T | Acs | Post | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsApplicationRole/UCAcsApplicationRole.cs:591` |  |  |
| `api/AcsApplicationRole/DeleteList` | T | Acs | Post | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsApplicationRole/UCAcsApplicationRole.cs:600` |  |  |
| `api/AcsApplicationRole/Get` | T | Acs | Get | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsApplicationRole/UCAcsApplicationRole.cs:145` |  |  |
| `api/AcsControl/ChangeLock` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsControl/AcsControl/frmAcsControl.cs:1145` | `ACS_CONTROL_CHANGELOCK` |  |
| `api/AcsControl/Create` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsControl/AcsControl/frmAcsControl.cs:860` | `ACS_CONTROL_CREATE` |  |
| `api/AcsControl/Delete` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsControl/AcsControl/frmAcsControl.cs:771` | `ACS_CONTROL_DELETE` |  |
| `api/AcsControl/Get` | K+T | Acs | Get, GetRO | 3 | `HIS/Plugins/ACS.Desktop.Plugins.AcsControlRole/UCAcsControlRole.cs:312` | `ACS_CONTROL_GET` |  |
| `api/AcsControl/Update` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsControl/AcsControl/frmAcsControl.cs:871` | `ACS_CONTROL_UPDATE` |  |
| `api/AcsControlRole/CreateList` | T | Acs | Post | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsControlRole/UCAcsControlRole.cs:523` |  |  |
| `api/AcsControlRole/DeleteList` | T | Acs | Post | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsControlRole/UCAcsControlRole.cs:529` |  |  |
| `api/AcsControlRole/Get` | T | Acs | Get | 3 | `HIS/Plugins/ACS.Desktop.Plugins.AcsControlRole/UCAcsControlRole.cs:144` |  |  |
| `api/AcsModule/ChangeLock` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsModule/AcsModule/frmAcsModule.cs:1025` | `ACS_MODULE_CHANGELOCK` |  |
| `api/AcsModule/Create` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsModule/AcsModule/frmAcsModule.cs:741` | `ACS_MODULE_CREATE` |  |
| `api/AcsModule/Delete` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsModule/AcsModule/frmAcsModule.cs:1453` | `ACS_MODULE_DELETE` |  |
| `api/AcsModule/Get` | K+T | Acs | Get, GetRO | 8 | `HIS/Plugins/ACS.Desktop.Plugins.AcsModule/AcsModule/frmAcsModule.cs:299` | `ACS_CUSTOMIZE_MODULE` (+1) |  |
| `api/AcsModule/GetView` | K+T | Acs | Get, GetRO | 7 | `HIS/Plugins/ACS.Desktop.Plugins.AcsModuleRole/UCAcsModuleRole.cs:337` | `ACS_MODULE_GET_VIEW` |  |
| `api/AcsModule/Update` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsModule/AcsModule/frmAcsModule.cs:751` | `ACS_MODULE_UPDATE` |  |
| `api/AcsModuleGroup/ChangeLock` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsModuleGroup/AcsModuleGroup/frmAcsModuleGroup.cs:1100` | `ACS_MODULE_GROUP_CHANGELOCK` |  |
| `api/AcsModuleGroup/Create` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsModuleGroup/AcsModuleGroup/frmAcsModuleGroup.cs:810` | `ACS_MODULE_GROUP_CREATE` |  |
| `api/AcsModuleGroup/Delete` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsModuleGroup/AcsModuleGroup/frmAcsModuleGroup.cs:724` | `ACS_MODULE_GROUP_DELETE` |  |
| `api/AcsModuleGroup/Update` | K | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsModuleGroup/AcsModuleGroup/frmAcsModuleGroup.cs:821` | `ACS_MODULE_GROUP_UPDATE` |  |
| `api/AcsModuleRole/CreateList` | T | Acs | Post | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsModuleRole/UCAcsModuleRole.cs:549` |  |  |
| `api/AcsModuleRole/DeleteList` | T | Acs | Post | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsModuleRole/UCAcsModuleRole.cs:558` |  |  |
| `api/AcsModuleRole/Get` | T | Acs | Get | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsModuleRole/UCAcsModuleRole.cs:148` |  |  |
| `api/AcsRole/ChangeLock` | K | Acs | Post | 3 | `HIS/Plugins/ACS.Desktop.Plugins.AcsRole/AcsRole/frmAcsRole.cs:1130` | `ACS_ROLE_CHANGELOCK` |  |
| `api/AcsRole/Create` | K | Acs | Post | 3 | `HIS/Plugins/ACS.Desktop.Plugins.AcsRole/AcsRole/frmAcsRole.cs:841` | `ACS_ROLE_CREATE` |  |
| `api/AcsRole/Delete` | K | Acs | Post | 3 | `HIS/Plugins/ACS.Desktop.Plugins.AcsRole/AcsRole/frmAcsRole.cs:750` | `ACS_ROLE_DELETE` |  |
| `api/AcsRole/Get` | K+T | Acs | Get, GetRO | 14 | `HIS/Plugins/ACS.Desktop.Plugins.AcsApplicationRole/UCAcsApplicationRole.cs:216` | `ACS_ROLE_GET` |  |
| `api/AcsRole/Update` | K | Acs | Post | 3 | `HIS/Plugins/ACS.Desktop.Plugins.AcsRole/AcsRole/frmAcsRole.cs:852` | `ACS_ROLE_UPDATE` |  |
| `api/AcsRoleBase/CreateList` | T | Acs | Post | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsRoleBase/AcsRoleBase/frmAcsRoleBase.cs:907` |  |  |
| `api/AcsRoleBase/DeleteList` | T | Acs | Post | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsRoleBase/AcsRoleBase/frmAcsRoleBase.cs:923` |  |  |
| `api/AcsRoleBase/Get` | T | Acs | Get | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsRoleBase/AcsRoleBase/frmAcsRoleBase.cs:294` |  |  |
| `api/AcsRoleUser/ChangeLock` | K | — | — | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsRoleBase/AcsRequestUriStore.cs:32` | `ACS_ROLE_USER_CHANGELOCK` | hằng chưa thấy dùng |
| `api/AcsRoleUser/Create` | K | — | — | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsRoleBase/AcsRequestUriStore.cs:28` | `ACS_ROLE_USER_CREATE` | hằng chưa thấy dùng |
| `api/AcsRoleUser/CreateList` | T | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.ImportAcsRoleUser/frmImport.cs:545` |  |  |
| `api/AcsRoleUser/Delete` | K | — | — | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsRoleBase/AcsRequestUriStore.cs:29` | `ACS_ROLE_USER_DELETE` | hằng chưa thấy dùng |
| `api/AcsRoleUser/DeleteList` | T | — | — | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsRoleUser/AcsRoleUser/frmAcsRoleUser.cs:877` |  | chỉ có trong dòng chú thích |
| `api/AcsRoleUser/Get` | K+T | Acs | Get | 9 | `HIS/Plugins/ACS.Desktop.Plugins.AcsRoleUser/AcsRoleUser/frmAcsRoleUser.cs:322` | `ACS_ROLE_USER_GET` |  |
| `api/AcsRoleUser/GetForTree` | K | Acs | Get | 10 | `HIS/Plugins/ACS.Desktop.Plugins.AcsUser/RoleUsers/frmRoleUsers.cs:116` | `ACS_ROLE_USER_GET_VIEW` |  |
| `api/AcsRoleUser/Update` | K | — | — | 1 | `HIS/Plugins/ACS.Desktop.Plugins.AcsRoleBase/AcsRequestUriStore.cs:30` | `ACS_ROLE_USER_UPDATE` | hằng chưa thấy dùng |
| `api/AcsRoleUser/UpdateWithRole` | K | Acs | Post | 10 | `HIS/Plugins/ACS.Desktop.Plugins.AcsUser/RoleUsers/frmRoleUsers.cs:254` | `ACS_ROLE_USER_UPDATE` |  |
| `api/AcsUser/ChangeLock` | K | Acs | Post | 6 | `HIS/Plugins/ACS.Desktop.Plugins.AcsUser/frmAcsUser.cs:583` | `ACS_USER_CHANGELOCK` |  |
| `api/AcsUser/CopyRole` | T | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsUser/frmAcsUser.cs:964` |  |  |
| `api/AcsUser/Create` | K | Acs | Post | 6 | `HIS/Plugins/ACS.Desktop.Plugins.AcsUser/frmAcsUser.cs:156` | `ACS_USER_CREATE` |  |
| `api/AcsUser/CreateList` | T | Acs | Post | 2 | `HIS/Plugins/ACS.Desktop.Plugins.AcsUserImport/frmAcsUserImport.cs:447` |  |  |
| `api/AcsUser/Delete` | K | — | — | 4 | `HIS/Plugins/ACS.Desktop.Plugins.AcsUser/HisRequestUriStore.cs:29` | `ACS_USER_DELETE` | hằng chưa thấy dùng |
| `api/AcsUser/GetDynamic` | T | Acs | Get, GetAsync | 2 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:1145` |  |  |
| `api/AcsUser/GetView` | K | — | — | 4 | `HIS/Plugins/ACS.Desktop.Plugins.AcsUser/HisRequestUriStore.cs:28` | `ACS_USER_GET_VIEW` | hằng chưa thấy dùng |
| `api/AcsUser/ResetPassword` | K | Acs | Post | 7 | `HIS/Plugins/ACS.Desktop.Plugins.AcsUser/frmAcsUser.cs:327` | `ACS_USER_RESET` |  |
| `api/AcsUser/Update` | K | Acs | Post | 7 | `HIS/Plugins/ACS.Desktop.Plugins.AcsUser/frmAcsUser.cs:174` | `ACS_RS_UPDATE` (+1) |  |
| `api/AcsUser/UpdateSubLoginname` | T | Acs | Post | 1 | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2275` |  |  |
| `api/AosAccount/Get` | K | — | — | 1 | `UC/HIS.UC.FormType/RequestUriStore.cs:606` | `AOS_ACCOUNT_GET` | hằng chưa thấy dùng |
| `api/AosAccountType/Get` | T | Aos | Get | 1 | `UC/HIS.UC.FormType/Config/AosFormTypeConfig.cs:45` |  |  |
| `api/AttachFileViewer/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AttachFileViewer/HIS.Desktop.Plugins.AttachFileViewer/HisRequestUriStore.cs:33` | `MOSHIS_BLOOD_TYPE_CHANGE_LOCK` | hằng chưa thấy dùng |
| `api/AttachFileViewer/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AttachFileViewer/HIS.Desktop.Plugins.AttachFileViewer/HisRequestUriStore.cs:28` | `MOSHIS_BLOOD_TYPE_CREATE` | hằng chưa thấy dùng |
| `api/AttachFileViewer/Delete` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AttachFileViewer/HIS.Desktop.Plugins.AttachFileViewer/HisRequestUriStore.cs:29` | `MOSHIS_BLOOD_TYPE_DELETE` | hằng chưa thấy dùng |
| `api/AttachFileViewer/Get` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AttachFileViewer/HIS.Desktop.Plugins.AttachFileViewer/HisRequestUriStore.cs:31` | `MOSHIS_BLOOD_TYPE_GET` | hằng chưa thấy dùng |
| `api/AttachFileViewer/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AttachFileViewer/HIS.Desktop.Plugins.AttachFileViewer/HisRequestUriStore.cs:32` | `MOSHIS_BLOOD_TYPE_GETVIEW` | hằng chưa thấy dùng |
| `api/AttachFileViewer/GetView1` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AttachFileViewer/HIS.Desktop.Plugins.AttachFileViewer/HisRequestUriStore.cs:34` | `MOSHIS_BLOOD_TYPE_GETVIEW1` | hằng chưa thấy dùng |
| `api/AttachFileViewer/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AttachFileViewer/HIS.Desktop.Plugins.AttachFileViewer/HisRequestUriStore.cs:30` | `MOSHIS_BLOOD_TYPE_UPDATE` | hằng chưa thấy dùng |
| `api/AupVersion/GetApiVersion` | T | ? | Get | 1 | `HIS/HIS.Desktop/Program.cs:213` |  |  |
| `api/auth/dang` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InterconnectionPrescription/RequestUriStore.cs:30` | `AUTH_DANG_NHAP_BAC_SI` | hằng chưa thấy dùng; mẫu đếm cắt ngắn; chuỗi thật `/api/auth/dang-nhap-bac-si` |
| `api/business/cancelinv` | K | ? | — | 2 | `Common/Inventec.Common/Inventec.Common.ElectronicBill/Inventec.Common.ElectronicBillMoit/BillMoitManager.cs:159` | `CancelInvoice` |  |
| `api/business/cancelInvoice` | K | — | — | 1 | `Common/Inventec.Common/Inventec.Common.ElectronicBill/Inventec.Common.EBillSoftDreams/Base/RequestUriStore.cs:31` | `CancelInvoice` | hằng chưa thấy dùng |
| `api/EmrAttachment/Get` | T | Emr | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocument/EmrDocumentForm.cs:4133` |  |  |
| `api/EmrConfig/Get` | T | Emr | Get | 3 | `HIS/Plugins/EMR.Desktop.Plugins.EmrImportConfig/frmImportConfig.cs:136` |  |  |
| `api/EmrConfig/ResetAll` | T | Emr | Post | 1 | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2959` |  |  |
| `api/EmrConfig/UpdateList` | T | Emr | Post | 1 | `HIS/Plugins/EMR.Desktop.Plugins.EmrImportConfig/frmImportConfig.cs:452` |  |  |
| `api/EmrDocument/CountByHisCode` | T | Emr | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:1125` |  |  |
| `api/EmrDocument/Delete` | K+T | Emr | Post | 10 | `HIS/Plugins/EMR.Desktop.Plugins.EmrDocumentList/UCEmrDocumentList.cs:617` | `EMR_DOCUMENT_DELETE` |  |
| `api/EmrDocument/DeleteByCode` | T | Emr | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed.cs:7189` |  |  |
| `api/EmrDocument/DeleteList` | T | Emr | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:2512` |  |  |
| `api/EmrDocument/Disissued` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PatientDocumentIssued/RequestUriStore.cs:36` | `EMR_DOCUMENT_DISISSUED_UPDATE` | hằng chưa thấy dùng |
| `api/EmrDocument/DownloadFile` | T | Emr | Post | 23 | `HIS/Plugins/EMR.Desktop.Plugins.EmrDocumentList/UCEmrDocumentList.cs:1191` |  |  |
| `api/EmrDocument/Get` | K+T | Emr | Get | 12 | `HIS/Plugins/EMR.Desktop.Plugins.DocumentEdit/frmDocumentEdit.cs:108` | `EMR_DOCUMENT_GET` |  |
| `api/EmrDocument/GetView` | K+T | Emr | Get, GetRO | 31 | `HIS/Plugins/HIS.Desktop.Plugins.AnalyzeMedicalImage/Run/frmAnalyzeImage.cs:254` | `EMR_DOCUMENT_GET_VIEW` (+1) |  |
| `api/EmrDocument/GetViewMerge` | K | Emr | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocument/EmrDocumentForm.cs:759` | `EMR_DOCUMENT_GET_MERGE_VIEW` |  |
| `api/EmrDocument/Issued` | K | Emr | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.PatientDocumentIssued/Form/frmViewEmrDocument.cs:214` | `EMR_DOCUMENT_ISSUED_UPDATE` |  |
| `api/EmrDocument/MakeDocumentMergeBySdo` | T | Emr | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Debate/frmDebate.cs:1359` |  |  |
| `api/EmrDocument/MediRecordChecking` | T | Emr | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.TransDepartment/TransDepartment/frmDepartmentTran.cs:1076` |  |  |
| `api/EmrDocument/UpdateInfoSdo` | T | Emr | Post | 1 | `HIS/Plugins/EMR.Desktop.Plugins.DocumentEdit/frmDocumentEdit.cs:194` |  |  |
| `api/EmrDocumentGroup/Create` | K | Emr | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocumentGroup/EmrDocumentGroupForm.cs:435` | `EMR_DOCUMENT_GROUP_CREATE` |  |
| `api/EmrDocumentGroup/Delete` | K | Emr | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocumentGroup/EmrDocumentGroupForm.cs:877` | `EMR_DOCUMENT_GROUP_DELETE` |  |
| `api/EmrDocumentGroup/Get` | K+T | Emr | Get | 8 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocument/frmAttackFile.cs:174` | `EMR_DOCUMENT_GROUP_GET` |  |
| `api/EmrDocumentGroup/LOCK` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocumentGroup/HisRequestUriStore.cs:32` | `EMR_DOCUMENT_GROUP_LOCK` | hằng chưa thấy dùng |
| `api/EmrDocumentGroup/UNLOCK` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocumentGroup/HisRequestUriStore.cs:33` | `EMR_DOCUMENT_GROUP_UNLOCK` | hằng chưa thấy dùng |
| `api/EmrDocumentGroup/Update` | K | Emr | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocumentGroup/EmrDocumentGroupForm.cs:453` | `EMR_DOCUMENT_GROUP_UPDATE` |  |
| `api/EmrDocumentPairRule/Create` | K | — | — | 1 | `HIS/Plugins/EMR.Desktop.Plugins.EmrExamCategory/EmrRequestUriStore.cs:37` | `EMR_DOCUMENT_PAIR_RULE_CREATE` | hằng chưa thấy dùng |
| `api/EmrDocumentPairRule/Delete` | K | Emr | Post | 2 | `HIS/Plugins/EMR.Desktop.Plugins.EmrExamCategory/EmrExamCategoryForm.cs:780` | `EMR_DOCUMENT_PAIR_RULE_DELETE` |  |
| `api/EmrDocumentPairRule/Get` | K | Emr | Get | 2 | `HIS/Plugins/EMR.Desktop.Plugins.EmrExamCategory/EmrExamCategoryForm.cs:586` | `EMR_DOCUMENT_PAIR_RULE_GET` |  |
| `api/EmrDocumentPairRule/TestRule` | K | — | — | 1 | `HIS/Plugins/EMR.Desktop.Plugins.EmrExamCategory/EmrRequestUriStore.cs:40` | `EMR_DOCUMENT_PAIR_RULE_TEST` | hằng chưa thấy dùng |
| `api/EmrDocumentPairRule/Update` | K | — | — | 1 | `HIS/Plugins/EMR.Desktop.Plugins.EmrExamCategory/EmrRequestUriStore.cs:38` | `EMR_DOCUMENT_PAIR_RULE_UPDATE` | hằng chưa thấy dùng |
| `api/EmrDocumentScaned/Create` | K | Emr | Post | 2 | `HIS/Plugins/EMR.Desktop.Plugins.ListEmrDocumentScaned/ListEmrDocumentScaned/frmListEmrDocumentScaned.cs:421` | `EMR_CREATE` |  |
| `api/EmrDocumentScaned/Delete` | K | — | — | 1 | `HIS/Plugins/EMR.Desktop.Plugins.ListEmrDocumentScaned/RequestUriStore.cs:14` | `EMR_DELETE` | hằng chưa thấy dùng |
| `api/EmrDocumentScaned/Get` | K | Emr | Get, GetRO | 2 | `HIS/Plugins/EMR.Desktop.Plugins.ListEmrDocumentScaned/ListEmrDocumentScaned/frmListEmrDocumentScaned.cs:249` | `EMR_GET` |  |
| `api/EmrDocumentScaned/ScanByTreatment` | K | Emr | Post | 2 | `HIS/Plugins/EMR.Desktop.Plugins.ListEmrDocumentScaned/ListEmrDocumentScaned/frmListEmrDocumentScaned.cs:645` | `EMR_SCAN` |  |
| `api/EmrDocumentScaned/Update` | K | Emr | Post | 2 | `HIS/Plugins/EMR.Desktop.Plugins.ListEmrDocumentScaned/ListEmrDocumentScaned/frmListEmrDocumentScaned.cs:431` | `EMR_UPDATE` |  |
| `api/EmrDocumentType/ChangeLock` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocumentType/EmrRequestUriStore.cs:32` | `EMR_DOCUMENT_TYPE_CHANGE_LOCK` | hằng chưa thấy dùng |
| `api/EmrDocumentType/Create` | K | Emr | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocumentType/EmrDocumentTypeForm.cs:482` | `EMR_DOCUMENT_TYPE_CREATE` |  |
| `api/EmrDocumentType/Delete` | K | Emr | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocumentType/EmrDocumentTypeForm.cs:1018` | `EMR_DOCUMENT_TYPE_DELETE` |  |
| `api/EmrDocumentTYpe/Get` | K | Emr | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocument/EmrDocumentForm.cs:469` | `EMR_DOCUMENT_TYPE_GET` |  |
| `api/EmrDocumentType/Get` | K+T | Emr | Get, GetRO | 18 | `HIS/Plugins/EMR.Desktop.Plugins.EmrDocumentList/UCEmrDocumentList.cs:141` | `EMR_DOCUMENT_TYPE_GET` |  |
| `api/EmrDocumentType/Update` | K | Emr | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocumentType/EmrDocumentTypeForm.cs:494` | `EMR_DOCUMENT_TYPE_UPDATE` |  |
| `api/EmrExamCategory/Create` | K | — | — | 1 | `HIS/Plugins/EMR.Desktop.Plugins.EmrExamCategory/EmrRequestUriStore.cs:30` | `EMR_EXAM_CATEGORY_CREATE` | hằng chưa thấy dùng |
| `api/EmrExamCategory/Delete` | K | Emr | Post | 2 | `HIS/Plugins/EMR.Desktop.Plugins.EmrExamCategory/EmrExamCategoryForm.cs:441` | `EMR_EXAM_CATEGORY_DELETE` |  |
| `api/EmrExamCategory/Get` | K | Emr | Get | 2 | `HIS/Plugins/EMR.Desktop.Plugins.EmrExamCategory/EmrExamCategoryForm.cs:277` | `EMR_EXAM_CATEGORY_GET` |  |
| `api/EmrExamCategory/SaveAll` | K | Emr | Post | 2 | `HIS/Plugins/EMR.Desktop.Plugins.EmrExamCategory/EmrExamCategoryForm__Save.cs:101` | `EMR_EXAM_CATEGORY_SAVE_ALL` |  |
| `api/EmrExamCategory/Update` | K | — | — | 1 | `HIS/Plugins/EMR.Desktop.Plugins.EmrExamCategory/EmrRequestUriStore.cs:31` | `EMR_EXAM_CATEGORY_UPDATE` | hằng chưa thấy dùng |
| `api/EmrPatientCertificate/Register` | T | Emr | Post | 1 | `HIS/Plugins/EMR.Desktop.Plugins.EmrPatientCertificateRegister/frmEmrPatientCertificateRegister.cs:855` |  |  |
| `api/EmrRelation/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EmrRelationList/HIS.Desktop.Plugins.EmrRelationList/HisRequestUriStore.cs:32` | `EMR_RELATION_CHANGE_LOCK` | hằng chưa thấy dùng |
| `api/EmrRelation/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EmrRelationList/HIS.Desktop.Plugins.EmrRelationList/HisRequestUriStore.cs:28` | `EMR_RELATION_CREATE` | hằng chưa thấy dùng |
| `api/EmrRelation/Delete` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EmrRelationList/HIS.Desktop.Plugins.EmrRelationList/HisRequestUriStore.cs:29` | `EMR_RELATION_DELETE` | hằng chưa thấy dùng |
| `api/EmrRelation/Get` | K+T | Emr | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocument/EmrDocumentForm.cs:6290` | `EMR_RELATION_GET` |  |
| `api/EmrRelation/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EmrRelationList/HIS.Desktop.Plugins.EmrRelationList/HisRequestUriStore.cs:30` | `EMR_RELATION_UPDATE` | hằng chưa thấy dùng |
| `api/EmrSign/Cancel` | T | Emr | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocument/EmrDocumentForm.cs:6144` |  |  |
| `api/EmrSign/Get` | T | Emr | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocument/EmrDocumentForm.cs:1562` |  |  |
| `api/EmrSign/GetView` | T | Emr | Get | 3 | `HIS/Plugins/EMR.Desktop.Plugins.EmrSignDocumentList/UcEmrSignDocumentList.cs:357` |  |  |
| `api/EmrSign/SignXml09Bh` | T | Emr | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportXmlAdjust/frmImportXmlAdjust.cs:1855` |  |  |
| `api/EmrSign/SignXmlBhyt` | T | Emr | Post | 12 | `HIS/Plugins/HIS.Desktop.Plugins.BidDetail/FormBidDetail.cs:1612` |  |  |
| `api/EmrSigner/Create` | K | Emr | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EmrSigner/EmrSignerForm.cs:586` | `EMR_SIGNER_CREATE` |  |
| `api/EmrSigner/CreateList` | K | — | — | 1 | `HIS/Plugins/EMR.Desktop.Plugins.ImportEmrSigner/HisRequestUriStore.cs:28` | `EMR_SIGNER_CREATE_LIST` | hằng chưa thấy dùng |
| `api/EmrSigner/Delete` | K | Emr | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.EmrSigner/EmrSignerForm.cs:1079` | `EMR_SIGNER_DELETE` |  |
| `api/EmrSigner/Get` | K+T | Emr | Get, GetRO | 9 | `HIS/Plugins/EMR.Desktop.Plugins.ImportEmrSigner/frmImport.cs:114` | `EMR_SIGNER_GET` |  |
| `api/EmrSigner/Lock` | K | Emr | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.EmrSigner/EmrSignerForm.cs:1040` | `EMR_SIGNER_LOCK` |  |
| `api/EmrSigner/UnLock` | K | Emr | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.EmrSigner/EmrSignerForm.cs:1000` | `EMR_SIGNER_UNLOCK` |  |
| `api/EmrSigner/Update` | K | Emr | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.EmrSigner/EmrSignerForm.cs:605` | `EMR_SIGNER_UPDATE` |  |
| `api/EmrSignFlowUser/Get` | T | Emr | Get | 1 | `HIS/Plugins/EMR.Desktop.Plugins.EmrSignDocumentList/UcEmrSignDocumentList.cs:361` |  |  |
| `api/EmrSignOrder/Get` | K+T | Emr | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/AddSigner/frmSignerAdd.cs:542` | `EMR_SIGN_ORDER_GET` |  |
| `api/EmrSignTemp/CreateBySdo` | K | Emr | Post | 2 | `HIS/Plugins/EMR.Desktop.Plugins.EmrSignTemplate/EmrSignTemplate/frmEmrSignTemplate.cs:904` | `EMR_SIGN_TEMP_CREATE_BY_SDO` |  |
| `api/EmrSignTemp/Delete` | K | Emr | Post | 2 | `HIS/Plugins/EMR.Desktop.Plugins.EmrSignTemplate/EmrSignTemplate/frmEmrSignTemplate.cs:835` | `EMR_SIGN_TEMP_DELETE` |  |
| `api/EmrSignTemp/Get` | K+T | Emr | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/AddSigner/frmSignerAdd.cs:129` | `EMR_SIGN_TEMP_GET` |  |
| `api/EmrSignTemp/Lock` | K | Emr | Post | 2 | `HIS/Plugins/EMR.Desktop.Plugins.EmrSignTemplate/EmrSignTemplate/frmEmrSignTemplate.cs:805` | `EMR_SIGN_TEMP_LOCK` |  |
| `api/EmrSignTemp/UnLock` | K | Emr | Post | 2 | `HIS/Plugins/EMR.Desktop.Plugins.EmrSignTemplate/EmrSignTemplate/frmEmrSignTemplate.cs:774` | `EMR_SIGN_TEMP_UN_LOCK` |  |
| `api/EmrSignTemp/UpdateBySdo` | K | Emr | Post | 2 | `HIS/Plugins/EMR.Desktop.Plugins.EmrSignTemplate/EmrSignTemplate/frmEmrSignTemplate.cs:914` | `EMR_SIGN_TEMP_UPDATE_BY_SDO` |  |
| `api/EmrTreatment/CheckViewer` | T | Emr | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocument/EmrDocumentForm.cs:717` |  |  |
| `api/EmrTreatment/Get` | K+T | Emr | Get | 8 | `HIS/Plugins/EMR.Desktop.Plugins.ImportEmrViewer/frmImportViewer.cs:209` | `EMR_TREATMENT_GET` |  |
| `api/EmrVersion/Get` | T | Emr | Get | 5 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom___Popup_Menu_Showing.cs:769` |  |  |
| `api/EmrViewer/Approve` | T | Emr | Post | 1 | `HIS/Plugins/EMR.Desktop.Plugins.EmrApproveViewer/frmEmrApproveViewer.cs:129` |  |  |
| `api/EmrViewer/CreateList` | K | — | — | 1 | `HIS/Plugins/EMR.Desktop.Plugins.ImportEmrViewer/HisRequestUriStore.cs:11` | `EMR_VIEWER_CREATE_LIST` | hằng chưa thấy dùng |
| `api/EmrViewer/Delete` | K | — | — | 1 | `HIS/Plugins/EMR.Desktop.Plugins.ImportEmrViewer/HisRequestUriStore.cs:12` | `EMR_VIEWER_DELETE` | hằng chưa thấy dùng |
| `api/EmrViewer/Get` | K+T | Emr | Get | 2 | `HIS/Plugins/EMR.Desktop.Plugins.ImportEmrViewer/frmImportViewer.cs:203` | `EMR_VIEWER_GET` |  |
| `api/EmrViewer/Lock` | K | — | — | 1 | `HIS/Plugins/EMR.Desktop.Plugins.ImportEmrViewer/HisRequestUriStore.cs:15` | `EMR_VIEWER_LOCK` | hằng chưa thấy dùng |
| `api/EmrViewer/Reject` | T | Emr | Post | 1 | `HIS/Plugins/EMR.Desktop.Plugins.EmrApproveViewer/frmEmrApproveViewer.cs:162` |  |  |
| `api/EmrViewer/UnLock` | K | — | — | 1 | `HIS/Plugins/EMR.Desktop.Plugins.ImportEmrViewer/HisRequestUriStore.cs:16` | `EMR_VIEWER_UNLOCK` | hằng chưa thấy dùng |
| `api/EmrViewer/Update` | K | — | — | 1 | `HIS/Plugins/EMR.Desktop.Plugins.ImportEmrViewer/HisRequestUriStore.cs:13` | `EMR_VIEWER_UPDATE` | hằng chưa thấy dùng |
| `api/GrantPermission/GrantUpdate` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisUserEditableData/frmHisUserEditableData.cs:141` | `GRANT_PERMISSION_UPDATE` |  |
| `api/HidGender/Get` | T | Hid | Get | 4 | `HIS/Plugins/SCN.Desktop.Plugins.ScnNutrition/ScnNutrition/frmScnNutrition.cs:223` |  |  |
| `api/HidHouseHoldRelation/Get` | K+T | ?, Hid | Get | 5 | `HIS/Plugins/HIS.Desktop.Plugins.PatientInfo/frmPatientInfo.cs:224` | `HID_HOUSEHOLD_RELATION_GET` |  |
| `api/HidPerson/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HID.Desktop.Plugins.FamilyInformation/HID.Desktop.Plugins.FamilyInformation/HidRequestUriStore.cs:32` | `MOSHIS_ICD_CHANGELOCK` | hằng chưa thấy dùng |
| `api/HidPerson/Create` | K+T | — | — | 6 | `HIS/Plugins/HID.Desktop.Plugins.FamilyInformation/HID.Desktop.Plugins.FamilyInformation/HidRequestUriStore.cs:28` | `MOSHIS_ICD_CREATE` | hằng chưa thấy dùng |
| `api/HidPerson/Delete` | K | — | — | 1 | `HIS/Plugins/HID.Desktop.Plugins.FamilyInformation/HID.Desktop.Plugins.FamilyInformation/HidRequestUriStore.cs:29` | `MOSHIS_ICD_DELETE` | hằng chưa thấy dùng |
| `api/HidPerson/Get` | K+T | ?, Hid, HidWrap | Get, GetRO, Post | 12 | `HIS/Plugins/HID.Desktop.Plugins.FamilyInformation/HID.Desktop.Plugins.FamilyInformation/HID.Desktop.Plugins.FamilyInformation/frmFamilyInformation.cs:118` | `HID_PERSON_GET` (+1) |  |
| `api/HidPerson/Update` | K+T | Hid | Post | 2 | `HIS/Plugins/HID.Desktop.Plugins.FamilyInformation/HID.Desktop.Plugins.FamilyInformation/HID.Desktop.Plugins.FamilyInformation/frmFamilyInformation.cs:348` | `MOSHIS_ICD_UPDATE` |  |
| `api/His/LayThongTinHinhAnh` | K | Pacs | — | 13 | `HIS/Plugins/HIS.Desktop.Plugins.DiimRoom/DiimRoom/UCPacsView.cs:143` | `PACS_SERIVCE__LAY_THONG_TIN_ANH` |  |
| `api/HiscarerCard/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCard/frmHisCarerCard.cs:444` |  |  |
| `api/hisContact/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDeclaration/ContactDeclaration/frmContactDeclaration.cs:1155` |  |  |
| `api/HIsEmployee/Get` | T | Mos | GetAsync | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportEmployee/frmImport.cs:125` |  |  |
| `api/HistoryMaterial/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HistoryMaterial/HisRequestUriStore.cs:33` | `MOSHIS_PATIENT_PROGRAM_CHANGE_LOCK` | hằng chưa thấy dùng |
| `api/HistoryMaterial/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HistoryMaterial/HisRequestUriStore.cs:28` | `MOSHIS_PATIENT_PROGRAM_CREATE` | hằng chưa thấy dùng |
| `api/HistoryMaterial/Delete` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HistoryMaterial/HisRequestUriStore.cs:29` | `MOSHIS_PATIENT_PROGRAM_DELETE` | hằng chưa thấy dùng |
| `api/HistoryMaterial/Get` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HistoryMaterial/HisRequestUriStore.cs:31` | `MOSHIS_PATIENT_PROGRAM_GET` | hằng chưa thấy dùng |
| `api/HistoryMaterial/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HistoryMaterial/HisRequestUriStore.cs:32` | `MOSHIS_PATIENT_PROGRAM_GETVIEW` | hằng chưa thấy dùng |
| `api/HistoryMaterial/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HistoryMaterial/HisRequestUriStore.cs:30` | `MOSHIS_PATIENT_PROGRAM_UPDATE` | hằng chưa thấy dùng |
| `api/HistoryMedicine/ChangeLock` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestMediMate/HisRequestUriStore.cs:33` | `MOSHIS_PATIENT_PROGRAM_CHANGE_LOCK` | hằng chưa thấy dùng |
| `api/HistoryMedicine/Create` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestMediMate/HisRequestUriStore.cs:28` | `MOSHIS_PATIENT_PROGRAM_CREATE` | hằng chưa thấy dùng |
| `api/HistoryMedicine/Delete` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestMediMate/HisRequestUriStore.cs:29` | `MOSHIS_PATIENT_PROGRAM_DELETE` | hằng chưa thấy dùng |
| `api/HistoryMedicine/Get` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestMediMate/HisRequestUriStore.cs:31` | `MOSHIS_PATIENT_PROGRAM_GET` | hằng chưa thấy dùng |
| `api/HistoryMedicine/GetView` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestMediMate/HisRequestUriStore.cs:32` | `MOSHIS_PATIENT_PROGRAM_GETVIEW` | hằng chưa thấy dùng |
| `api/HistoryMedicine/Update` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisExpMestMediMate/HisRequestUriStore.cs:30` | `MOSHIS_PATIENT_PROGRAM_UPDATE` | hằng chưa thấy dùng |
| `api/Histreatment/ExportXML4210` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD4210/UCExportXml.cs:3371` |  |  |
| `api/Histreatment/ExportXmlCheckIn` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD130/UCExportXml.cs:6192` |  |  |
| `api/Histreatment/UploadYdt` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentHistory/frmTreatmentHistory.cs:1559` |  | chỉ có trong dòng chú thích |
| `api/hoadon/chuyendoihoadon` | K | ? | — | 2 | `Common/Inventec.Common/Inventec.Common.ElectronicBill/Inventec.Common.ElectronicBillMoit/BillMoitManager.cs:203` | `GetFileInvoice` |  |
| `api/hoadon/xuathoadon` | K | ? | — | 2 | `Common/Inventec.Common/Inventec.Common.ElectronicBill/Inventec.Common.ElectronicBillMoit/BillMoitManager.cs:87` | `CreateInvoice` |  |
| `api/HtcExpense/GetSdoByPeriod` | T | Htc | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpenseByPeriod/UCExpenseByPeriod.cs:336` |  |  |
| `api/HtcExpenseType/Delete` | T | Htc | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExpenseTypeList/frmExpenseTypeList.cs:607` |  |  |
| `api/HtcPeriod/GetPrevious` | T | Htc | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RepartitionRatioCreate/frmRepartitionRatioCreate.cs:273` |  |  |
| `api/HtcRepartitionRatio/CreateList` | T | Htc | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RepartitionRatioCreate/frmRepartitionRatioCreate.cs:397` |  |  |
| `api/HtcRepartitionRatio/GetView` | T | Htc | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RepartitionRatioCreate/frmRepartitionRatioCreate.cs:135` |  |  |
| `api/HtcRepartitionRatio/UpdateList` | T | Htc | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RepartitionRatioCreate/frmRepartitionRatioCreate.cs:364` |  |  |
| `api/HtcRepartitionType/Get` | T | Htc | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RepartitionRatioCreate/frmRepartitionRatioCreate.cs:172` |  |  |
| `api/HtcRevenue/DeleteByPeriod` | T | Htc | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RevenueDeleteByPeriod/frmRevenueDeleteByPeriod.cs:254` |  |  |
| `api/Import/ChangeLock` | K | — | — | 16 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportExecuteRoom/HisRequestUriStore.cs:32` | `LISHIS_PROGRAM_CHANGE_LOCK` (+1) | hằng chưa thấy dùng |
| `api/Import/Create` | K | — | — | 16 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportExecuteRoom/HisRequestUriStore.cs:28` | `LISHIS_PROGRAM_CREATE` (+1) | hằng chưa thấy dùng |
| `api/Import/Delete` | K | — | — | 16 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportExecuteRoom/HisRequestUriStore.cs:29` | `LISHIS_PROGRAM_DELETE` (+1) | hằng chưa thấy dùng |
| `api/Import/Get` | K | — | — | 16 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportExecuteRoom/HisRequestUriStore.cs:31` | `LISHIS_PROGRAM_GET` (+1) | hằng chưa thấy dùng |
| `api/Import/Update` | K | — | — | 16 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportExecuteRoom/HisRequestUriStore.cs:30` | `LISHIS_PROGRAM_UPDATE` (+1) | hằng chưa thấy dùng |
| `api/Invoice68/inHoadon` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ProviderBehavior/MOBIFONE/MIBIFONEBehavior.cs:159` | `MobifoneInHoadon` |  |
| `api/Invoice68/SaveListHoadon78` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ProviderBehavior/MOBIFONE/MIBIFONEBehavior.cs:242` | `MobifoneSaveListHoadon78` |  |
| `api/Invoice68/SignInvoiceCertFile68` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ProviderBehavior/MOBIFONE/MIBIFONEBehavior.cs:189` | `MobifoneSignInvoiceCertFile68` |  |
| `api/Invoice68/uploadCanceledInv` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ProviderBehavior/MOBIFONE/MIBIFONEBehavior.cs:134` | `MobifoneuploadCanceledInv` |  |
| `api/LisAntibiotic/ChangeLock` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisAntibiotic/LisAntibiotic/frmLisAntibiotic.cs:1072` | `LIS_ANTIBIOTIC_CHANGE_LOCK` |  |
| `api/LisAntibiotic/Create` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisAntibiotic/LisAntibiotic/frmLisAntibiotic.cs:784` | `LIS_ANTIBIOTIC_CREATE` |  |
| `api/LisAntibiotic/CreateList` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportLisAntibiotic/frmImport.cs:473` |  |  |
| `api/LisAntibiotic/Delete` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisAntibiotic/LisAntibiotic/frmLisAntibiotic.cs:699` | `LIS_ANTIBIOTIC_DELETE` |  |
| `api/LisAntibiotic/Get` | K+T | Lis | Get, GetRO | 7 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportLisAntibiotic/frmImport.cs:110` | `LIS_ANTIBIOTIC_GET` |  |
| `api/LisAntibiotic/Update` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisAntibiotic/LisAntibiotic/frmLisAntibiotic.cs:796` | `LIS_ANTIBIOTIC_UPDATE` |  |
| `api/LisAntibioticRange/ChangeLock` | T | Lis | Post | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisAntibioticRange/Run/frmLisAntibioticRange.cs:680` |  |  |
| `api/LisAntibioticRange/Create` | T | Lis | Post | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisAntibioticRange/Run/frmLisAntibioticRange.cs:613` |  |  |
| `api/LisAntibioticRange/Delete` | T | Lis | Post | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisAntibioticRange/Run/frmLisAntibioticRange.cs:776` |  |  |
| `api/LisAntibioticRange/Get` | T | Lis | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ReturnMicrobiologicalResults/UC_ReturnMicrobiologicalResults.cs:2816` |  |  |
| `api/LisAntibioticRange/GetView` | T | Lis | GetRO | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisAntibioticRange/Run/frmLisAntibioticRange.cs:208` |  |  |
| `api/LisAntibioticRange/Update` | T | Lis | Post | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisAntibioticRange/Run/frmLisAntibioticRange.cs:621` |  |  |
| `api/LisBacAntibiotic/CreateList` | T | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportLisBacAntibiotic/FormLoad/frmBacAntibiotic.cs:434` |  |  |
| `api/LisBacAntibiotic/Get` | T | Lis | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportLisBacAntibiotic/FormLoad/frmBacAntibiotic.cs:636` |  |  |
| `api/LisBacterium/ChangeLock` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisBacteriumFamily/HisRequestUriStores.cs:37` | `LisBacterium_ChangeLock` | hằng chưa thấy dùng |
| `api/LisBacterium/Create` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisBacteriumFamily/HisRequestUriStores.cs:34` | `LisBacterium_Create` | hằng chưa thấy dùng |
| `api/LisBacterium/CreateList` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportLisBacterium/frmImportBacterium.cs:477` |  |  |
| `api/LisBacterium/Delete` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisBacteriumFamily/HisRequestUriStores.cs:35` | `LisBacterium_Delete` | hằng chưa thấy dùng |
| `api/LisBacterium/Get` | K+T | Lis | Get | 6 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportLisBacAntibiotic/FormLoad/frmBacAntibiotic.cs:644` | `LisBacterium_Get` |  |
| `api/LisBacterium/Update` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisBacteriumFamily/HisRequestUriStores.cs:36` | `LisBacterium_Update` | hằng chưa thấy dùng |
| `api/LisBacteriumFamily/ChangeLock` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisBacteriumFamily/HisRequestUriStores.cs:33` | `LisBacteriumFamily_ChangeLock` | hằng chưa thấy dùng |
| `api/LisBacteriumFamily/Create` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisBacteriumFamily/HisRequestUriStores.cs:30` | `LisBacteriumFamily_Create` | hằng chưa thấy dùng |
| `api/LisBacteriumFamily/Delete` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisBacteriumFamily/HisRequestUriStores.cs:31` | `LisBacteriumFamily_Delete` | hằng chưa thấy dùng |
| `api/LisBacteriumFamily/Get` | K+T | Lis | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisBacAntibiotic/UCLisBacAntibiotic.cs:1285` | `LisBacteriumFamily_Get` |  |
| `api/LisBacteriumFamily/Update` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisBacteriumFamily/HisRequestUriStores.cs:32` | `LisBacteriumFamily_Update` | hằng chưa thấy dùng |
| `api/LisConfig/ChangeLock` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisConfig/LisConfig/frmLisConfig.cs:923` |  |  |
| `api/LisConfig/Create` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisConfig/LisConfig/frmLisConfig.cs:714` |  |  |
| `api/LisConfig/Delete` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisConfig/LisConfig/frmLisConfig.cs:633` |  |  |
| `api/LisConfig/Get` | T | Lis | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.LisConfig/LisConfig/frmLisConfig.cs:215` |  |  |
| `api/LisConfig/Update` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisConfig/LisConfig/frmLisConfig.cs:729` |  |  |
| `api/LisConnectionType/Get` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportMachine/FormLoad/frmMachine.cs:606` |  | chỉ có trong dòng chú thích |
| `api/LisDeliveryNote/Delete` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisDeliveryNoteList/Run/UCLisDeliveryNoteList.cs:586` |  |  |
| `api/LisDeliveryNote/Get` | T | Lis | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisDeliveryNoteCreateUpdate/LisDeliveryNoteCreateUpdate/UCLisDeliveryNoteCreateUpdate.cs:779` |  |  |
| `api/LisDeliveryNote/GetView` | T | Lis | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisDeliveryNoteList/Run/UCLisDeliveryNoteList.cs:319` |  |  |
| `api/LisMachine/ChangeLock` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisMachine/LisMachine/frmLisMachine.cs:1112` | `LIS_MACHINE_CHANGE_LOCK` |  |
| `api/LisMachine/Create` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisMachine/LisMachine/frmLisMachine.cs:840` | `LIS_MACHINE_CREATE` |  |
| `api/LisMachine/CreateList` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportMachine/FormLoad/frmMachine.cs:401` |  |  |
| `api/LisMachine/Delete` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisMachine/LisMachine/frmLisMachine.cs:718` | `LIS_MACHINE_DELETE` |  |
| `api/LisMachine/Get` | K+T | Lis | Get, GetRO | 11 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:5126` | `LIS_MACHINE_GET` |  |
| `api/LisMachine/GetView` | T | Lis | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportMachine/FormLoad/frmMachine.cs:603` |  |  |
| `api/LisMachine/Update` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisMachine/LisMachine/frmLisMachine.cs:850` | `LIS_MACHINE_UPDATE` |  |
| `api/LisMachineIndex/ChangeLock` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisMachineIndex/LisMachineIndex/frmLisMachineIndex.cs:1245` | `LIS_MACHINE_INDEX_CHANGE_LOCK` |  |
| `api/LisMachineIndex/Create` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisMachineIndex/LisMachineIndex/frmLisMachineIndex.cs:886` | `LIS_MACHINE_INDEX_CREATE` |  |
| `api/LisMachineIndex/CreateList` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportMachineIndex/FormLoad/frmMachineIndex.cs:436` |  |  |
| `api/LisMachineIndex/Delete` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisMachineIndex/LisMachineIndex/frmLisMachineIndex.cs:806` | `LIS_MACHINE_INDEX_DELETE` |  |
| `api/LisMachineIndex/Get` | K+T | Lis | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportMachineIndex/FormLoad/frmMachineIndex.cs:638` | `LIS_MACHINE_INDEX_GET` |  |
| `api/LisMachineIndex/Update` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisMachineIndex/LisMachineIndex/frmLisMachineIndex.cs:896` | `LIS_MACHINE_INDEX_UPDATE` |  |
| `api/LisMachineIndexResult/GetView` | T | Lis | Get | 2 | `HIS/Plugins/LIS.Desktop.Plugins.LisMachineResult/LisMachineResult/UcLisMachineResult.cs:284` |  |  |
| `api/LisMachineResult/GetView` | T | Lis | GetRO | 2 | `HIS/Plugins/LIS.Desktop.Plugins.LisMachineResult/LisMachineResult/UcLisMachineResult.cs:354` |  |  |
| `api/LisMachineResult/ReturnResult` | T | Lis | Post | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisMachineResult/LisMachineResult/UcLisMachineResult.cs:657` |  |  |
| `api/LisMachineResult/UpdateBarcode` | T | Lis | Post | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisMachineResult/LisMachineResult/UcLisMachineResult.cs:609` |  |  |
| `api/LisMachineType/ChangeLock` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisMachineType/LisMachineType/frmLisMachineType.cs:1075` | `LIS_MACHINE_TYPE_CHANGE_LOCK` |  |
| `api/LisMachineType/Create` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisMachineType/LisMachineType/frmLisMachineType.cs:782` | `LIS_MACHINE_TYPE_CREATE` |  |
| `api/LisMachineType/Delete` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisMachineType/LisMachineType/frmLisMachineType.cs:702` | `LIS_MACHINE_TYPE_DELETE` |  |
| `api/LisMachineType/Get` | K | Lis | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisMachineType/LisMachineType/frmLisMachineType.cs:328` | `LIS_MACHINE_TYPE_GET` |  |
| `api/LisMachineType/Update` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisMachineType/LisMachineType/frmLisMachineType.cs:792` | `LIS_MACHINE_TYPE_UPDATE` |  |
| `api/LisPatientCondition/Changelock` | K | Lis | Post | 2 | `HIS/Plugins/LIS.Desktop.Plugins.LisPatientCondition/LisPatientCondition/frmLisPatientCondition.cs:684` | `LisPatientCondition_Changelock` |  |
| `api/LisPatientCondition/Create` | K | Lis | Post | 2 | `HIS/Plugins/LIS.Desktop.Plugins.LisPatientCondition/LisPatientCondition/frmLisPatientCondition.cs:280` | `LisPatientCondition_Create` |  |
| `api/LisPatientCondition/Delete` | K | Lis | Post | 2 | `HIS/Plugins/LIS.Desktop.Plugins.LisPatientCondition/LisPatientCondition/frmLisPatientCondition.cs:742` | `LisPatientCondition_Delete` |  |
| `api/LisPatientCondition/Get` | K+T | Lis | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.ReturnMicrobiologicalResults/UC_UC_ReturnMicrobiologicalResults_PlusPrint.cs:482` | `LisPatientCondition_Get` |  |
| `api/LisPatientCondition/GetView` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisPatientCondition/HisRequestUriStore.cs:30` | `LisPatientCondition_GetView` | hằng chưa thấy dùng |
| `api/LisPatientCondition/Update` | K | Lis | Post | 2 | `HIS/Plugins/LIS.Desktop.Plugins.LisPatientCondition/LisPatientCondition/frmLisPatientCondition.cs:294` | `LisPatientCondition_Update` |  |
| `api/LisResult/Delete` | T | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoomPartialKXN/UCExecuteRoomPartialKXN.cs:559` |  |  |
| `api/LisResult/Get` | T | Lis | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ContentSubclinical/frmContentSubclinical__Pluss__Load.cs:206` |  |  |
| `api/LisResult/GetView` | T | Lis | Get | 13 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:1164` |  |  |
| `api/LisResult/Update` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoomPartialKXN/UCExecuteRoomPartialKXN.cs:787` |  |  |
| `api/LisSample/Aggregate` | T | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisSampleAggregation/Run/UCLisSampleAggregation.cs:1283` |  |  |
| `api/LisSample/Approve` | K+T | Lis | Post | 6 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:6703` | `LIS_SAMPLE_APPROVE` |  |
| `api/LisSample/ApproveList` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisDeliveryNoteDetail/Run/UCLisDeliveryNoteDetail.Process.cs:239` | `LIS_SAMPLE_APPROVE_LIST` |  |
| `api/LisSample/ApproveResult` | T | Lis | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:6805` |  |  |
| `api/LisSample/BacteriumResult` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ReturnMicrobiologicalResults/UC_ReturnMicrobiologicalResults.cs:2448` |  |  |
| `api/LisSample/BarcodeCreate` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:7235` |  |  |
| `api/LisSample/Condition` | T | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/frmUpdateCondition.cs:202` |  |  |
| `api/LisSample/CreateResearch` | T | Lis | Post | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisSample/LisSample/frmLisSample.cs:218` |  |  |
| `api/LisSample/Delete` | T | Lis | Post | 5 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoomPartialKXN/UCExecuteRoomPartialKXN.cs:641` |  |  |
| `api/LisSample/Get` | T | Lis | Get, GetRO | 9 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:4671` |  |  |
| `api/LisSample/GetAggregationView` | T | Lis | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisSampleAggregation/Run/UCLisSampleAggregation.cs:295` |  |  |
| `api/LisSample/GetByBarcodeLatest` | T | Lis | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:1646` |  |  |
| `api/LisSample/GetView` | K+T | Lis | Get, GetRO | 22 | `HIS/Plugins/HIS.Desktop.Plugins.CallPatientSample/frmWaitingScreenSample.cs:556` | `LIS_SAMPLE_GETVIEW` |  |
| `api/LisSample/GetView1` | T | Lis | GetRO | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisSampleList/Run/UCLisSampleList.cs:406` |  |  |
| `api/LisSample/GetView2` | T | Lis | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ReturnMicrobiologicalResults/UC_ReturnMicrobiologicalResults.cs:1425` |  |  |
| `api/LisSample/Print` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest_PlusPrint.cs:2164` |  |  |
| `api/LisSample/PutTray` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisSampleAggregation/Run/UCLisSampleAggregation.cs:851` |  |  |
| `api/LisSample/Reject` | K+T | Lis | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/frmReasonReject.cs:125` | `LIS_SAMPLE_REJECT` |  |
| `api/LisSample/RejectList` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisDeliveryNoteDetail/Run/UCLisDeliveryNoteDetail.Process.cs:287` | `LIS_SAMPLE_REJECT_LIST` |  |
| `api/LisSample/RemoveTray` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisSampleAggregation/Run/UCLisSampleAggregation.cs:662` |  |  |
| `api/LisSample/ReturnResult` | T | Lis | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:2293` |  |  |
| `api/LisSample/Sample` | T | Lis | Post | 7 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:2175` |  |  |
| `api/LisSample/SampleList` | T | Lis | Post | 1 | `HIS/Plugins/LIS.Desktop.Plugins.SampleInfo/frmSampleInfo.cs:1127` |  |  |
| `api/LisSample/SyncEmr` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:7153` |  |  |
| `api/LisSample/UnApprove` | K+T | Lis | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:10395` | `LIS_SAMPLE_UNAPPROVE` |  |
| `api/LisSample/UnapproveResult` | T | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:6910` |  |  |
| `api/LisSample/UnReject` | K | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.LisDeliveryNoteDetail/Run/UCLisDeliveryNoteDetail.Process.cs:192` | `LIS_SAMPLE_UNREJECT` |  |
| `api/LisSample/Unsample` | T | Lis | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/frmUnSample.cs:110` |  |  |
| `api/LisSample/Update` | T | Lis | Post | 5 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:9040` |  |  |
| `api/LisSample/UpdateAggregate` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisSampleAggregation/Run/UCLisSampleAggregation.cs:1274` |  |  |
| `api/LisSample/UpdateBarcode` | T | Lis | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:6039` |  |  |
| `api/LisSample/UpdateBarcodeTime` | T | Lis | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:2568` |  |  |
| `api/LisSample/UpdateInfo` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisSampleUpdate/frmUpdateLisSample.cs:508` |  |  |
| `api/LisSample/UpdateNumOrder` | T | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:5082` |  |  |
| `api/LisSample/UpdateResult` | T | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:3868` |  |  |
| `api/LisSample/UpdateResultList` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisWellPlate/Run/UCLisWellPlate.cs:1183` |  |  |
| `api/LisSample/UpdateStt` | T | Lis | Post | 6 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:2073` |  |  |
| `api/LisSampleCondition/Get` | T | Lis | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/frmUpdateCondition.cs:88` |  |  |
| `api/LisSampleService/BacteriumCulture` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ReturnMicrobiologicalResults/UC_ReturnMicrobiologicalResults.cs:3933` |  |  |
| `api/LisSampleService/Get` | T | Lis | Get | 6 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest_PlusPrint.cs:540` |  |  |
| `api/LisSampleService/get` | T | Lis | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ReturnMicrobiologicalResults/UC_UC_ReturnMicrobiologicalResults_PlusPrint.cs:286` |  |  |
| `api/LisSampleService/GetView` | T | Lis | Get | 6 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest___CG300.cs:388` |  |  |
| `api/LisSampleService/ReturnResult` | T | Lis | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:5773` |  |  |
| `api/LisSampleService/Unrunning` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:6301` |  |  |
| `api/LisSampleService/UnrunningList` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:6533` |  |  |
| `api/LisSampleService/UpdateMachine` | T | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:6275` |  |  |
| `api/LisSampleService/UpdateNoExecute` | T | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:6356` |  |  |
| `api/LisSampleService/UpdateRetest` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:5485` |  |  |
| `api/LisSampleService/UpdateServiceResult` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:8102` |  |  |
| `api/LisSampleType/ChangeLock` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisSampleType/LisRequestUriStores.cs:32` | `LIS_SAMPLE_TYPE_CHANGE_LOCK` | hằng chưa thấy dùng |
| `api/LisSampleType/Create` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisSampleType/LisRequestUriStores.cs:28` | `LIS_SAMPLE_TYPE_CREATE` | hằng chưa thấy dùng |
| `api/LisSampleType/Delete` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisSampleType/LisRequestUriStores.cs:29` | `LIS_SAMPLE_TYPE_DELETE` | hằng chưa thấy dùng |
| `api/LisSampleType/Get` | K+T | Lis | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ConnectionTest/UC_ConnectionTest.cs:699` | `LIS_SAMPLE_TYPE_GET` |  |
| `api/LisSampleType/Lock` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisSampleType/LisRequestUriStores.cs:33` | `LIS_SAMPLE_TYPE_LOCK` | chỉ có trong dòng chú thích |
| `api/LisSampleType/UnLock` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisSampleType/LisRequestUriStores.cs:34` | `LIS_SAMPLE_TYPE_UNLOCK` | chỉ có trong dòng chú thích |
| `api/LisSampleType/Update` | K | — | — | 1 | `HIS/Plugins/LIS.Desktop.Plugins.LisSampleType/LisRequestUriStores.cs:30` | `LIS_SAMPLE_TYPE_UPDATE` | hằng chưa thấy dùng |
| `api/LisTechnique/Get` | T | Lis | Get | 2 | `HIS/Plugins/LIS.Desktop.Plugins.LisTechniques/LisTechniques/frmLisTechiques.cs:382` |  |  |
| `api/LisTestIndexMap/CreateList` | T | Lis | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportTestIndexMap/FormLoad/frmTestIndexMap.cs:483` |  |  |
| `api/LisTestIndexMap/GetView` | T | Lis | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportTestIndexMap/FormLoad/frmTestIndexMap.cs:686` |  |  |
| `api/LisTray/GetMaxTrayNumber` | T | Lis | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisSampleAggregation/Run/UCLisSampleAggregation.cs:760` |  |  |
| `api/LisWellPlate/CreateSdo` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisWellPlate/Run/UCLisWellPlate.cs:1292` |  |  |
| `api/LisWellPlate/Delete` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisWellPlate/Run/UCLisWellPlate.cs:394` |  |  |
| `api/LisWellPlate/FinishPutting` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisWellPlate/Run/UCLisWellPlate.cs:1071` |  |  |
| `api/LisWellPlate/FinishResulting` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisWellPlate/Run/UCLisWellPlate.cs:1144` |  |  |
| `api/LisWellPlate/GetView` | T | Lis | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisWellPlate/Run/UCLisWellPlate.cs:238` |  |  |
| `api/LisWellPlate/UnfinishPutting` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisWellPlate/Run/UCLisWellPlate.cs:1103` |  |  |
| `api/LisWellPlate/UnfinishResulting` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisWellPlate/Run/UCLisWellPlate.cs:1250` |  |  |
| `api/LisWellPlate/UpdateSdo` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisWellPlate/Run/UCLisWellPlate.cs:1307` |  |  |
| `api/LisWellPlateDetail/GetView` | T | Lis | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisWellPlate/Run/UCLisWellPlate.cs:590` |  |  |
| `api/LisWellPlateDetail/Set` | T | Lis | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.LisWellPlate/Run/UCLisWellPlate.cs:814` |  |  |
| `api/MchExamService/Delete` | T | Mch | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MchExamServiceList/Uc_MchExamServiceList.cs:431` |  |  |
| `api/MchExamService/GetSyncStatusByTreatmentCodes` | T | Mch | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/Run/UCBedRoomPartial.cs:1409` |  |  |
| `api/MchExamService/SyncData` | T | Mch | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MchExamServiceList/Uc_MchExamServiceList.cs:379` |  |  |
| `api/MchLicense/Check` | T | Mch | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MchTreatmentExamService/MainForm/Init/frmMchTreatmentExamService_License.cs:30` |  |  |
| `api/MrsReport/GetDynamicFilterConfig` | T | Mrs | Post | 2 | `UC/His.UC.CreateReport/Design/CreateReport/CreateReport_Plus_Load.cs:172` |  |  |
| `api/PacImage/Get` | K | — | — | 1 | `UC/HIS.UC.FormType/RequestUriStore.cs:50` | `PAC_IMAGE_GET` | hằng chưa thấy dùng |
| `api/PacImage/Result` | K | — | — | 1 | `UC/HIS.UC.FormType/RequestUriStore.cs:52` | `PAC_IMAGE_RESULT` | hằng chưa thấy dùng |
| `api/PacImage/UnResult` | K | — | — | 1 | `UC/HIS.UC.FormType/RequestUriStore.cs:53` | `PAC_IMAGE_UNRESULT` | hằng chưa thấy dùng |
| `api/PacImage/Update` | K | — | — | 1 | `UC/HIS.UC.FormType/RequestUriStore.cs:51` | `PAC_IMAGE_UPDATE` | hằng chưa thấy dùng |
| `api/publish/getInvoicePdf` | K | — | — | 1 | `Common/Inventec.Common/Inventec.Common.ElectronicBill/Inventec.Common.EBillSoftDreams/Base/RequestUriStore.cs:33` | `GetFileInvoice` | hằng chưa thấy dùng |
| `api/publish/importAndIssueInvoice` | K | — | — | 1 | `Common/Inventec.Common/Inventec.Common.ElectronicBill/Inventec.Common.EBillSoftDreams/Base/RequestUriStore.cs:28` | `CreateInvoice` | hằng chưa thấy dùng |
| `api/publish/importInvoice` | K | ? | — | 2 | `Common/Inventec.Common/Inventec.Common.ElectronicBill/Inventec.Common.EBillSoftDreams/EBillSoftDreamsProcessor.cs:85` | `ImportInvoice` |  |
| `api/QcsQuery/Delete` | T | Qcs | Post | 1 | `HIS/Plugins/QCS.Desktop.Plugins.QcsQuery/Sql/UCSql__Template.cs:458` |  |  |
| `api/QcsQuery/Get` | T | Qcs | Get | 2 | `HIS/Plugins/QCS.Desktop.Plugins.QcsQuery/Sql/UCSql__Template.cs:453` |  |  |
| `api/QcsQueryLog/Delete` | T | Qcs | Post | 1 | `HIS/Plugins/QCS.Desktop.Plugins.QcsQuery/Sql/UCSql__Template.cs:507` |  |  |
| `api/QcsQueryLog/ExeStringCmd` | T | Qcs | Post | 1 | `HIS/Plugins/QCS.Desktop.Plugins.QcsQuery/Sql/UCSql__Template.cs:535` |  |  |
| `api/QcsQueryLog/Get` | T | Qcs | Get | 1 | `HIS/Plugins/QCS.Desktop.Plugins.QcsQuery/Sql/UCSql__Template.cs:502` |  |  |
| `api/SarForm/Get` | T | Sar | Get, GetAsync | 4 | `HIS/Plugins/HIS.Desktop.Plugins.Library.FormOtherSereServ/FormOtherProcessor.cs:174` |  |  |
| `api/SarFormField/ChangeLock` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarFormField/SarFormField/frmSarFormField.cs:1113` | `SARSAR_FORM_FIELD_CHANGE_LOCK` |  |
| `api/SarFormField/Create` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarFormField/SarFormField/frmSarFormField.cs:801` | `SARSAR_FORM_FIELD_CREATE` |  |
| `api/SarFormField/Delete` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarFormField/SarFormField/frmSarFormField.cs:720` | `SARSAR_FORM_FIELD_DELETE` |  |
| `api/SarFormField/Update` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarFormField/SarFormField/frmSarFormField.cs:811` | `SARSAR_FORM_FIELD_UPDATE` |  |
| `api/SarFormType/ChangeLock` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarFormType/frmSarFormType.cs:472` | `SAR_FORMTYPE_CHANGELOCK` |  |
| `api/SarFormType/Create` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarFormType/frmSarFormType.cs:131` | `SAR_FORMTYPE_CREATE` |  |
| `api/SarFormType/Delete` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarFormType/frmSarFormType.cs:538` | `SAR_FORMTYPE_DELETE` |  |
| `api/SarFormType/Get` | K+T | Sar | Get, GetRO | 7 | `HIS/Plugins/HIS.Desktop.Plugins.HisFormTypeCfgData/HisFormTypeCfgData/frmHisFormTypeCfgData.cs:175` | `SAR_FORMTYPE_GET` (+1) |  |
| `api/SarFormType/GetView` | K | — | — | 1 | `HIS/Plugins/SAR.Desktop.Plugins.SarFormType/SarRequestUriStore.cs:28` | `SAR_FORMTYPE_GET_VIEW` | hằng chưa thấy dùng |
| `api/SarFormType/Update` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarFormType/frmSarFormType.cs:137` | `SAR_FORMTYPE_UPDATE` |  |
| `api/SarPaperSize/Get` | T | ? | Get | 2 | `Common/Inventec.UC/Inventec.UC.CreateReport/Sar/SarPaperSize/Get/SarPaperSizeGet.cs:47` |  |  |
| `api/SarPrint/ChangeLock` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarPrint/SarPrint/frmSarPrint.cs:1084` | `SAR_PRINT_CHANGE_LOCK` |  |
| `api/SarPrint/Delete` | K+T | Sar | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.FormAttachedToRoom/frmFormAttachedToRoom.cs:460` | `SAR_PRINT_DELETE` |  |
| `api/SarPrint/GetView` | K | — | — | 1 | `HIS/Plugins/SAR.Desktop.Plugins.SarPrint/HisRequestUriStore.cs:32` | `SAR_PRINT_GETVIEW` | hằng chưa thấy dùng |
| `api/SarPrintLog/Create` | T | ? | Post | 2 | `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1774` |  |  |
| `api/SarPrintLog/Delete` | T | Sar | Post | 1 | `Common/Inventec.Desktop/Inventec.Desktop.Plugins.PrintLog/PrintLog/frmPrintLog.cs:1119` |  |  |
| `api/SarPrintLog/Get` | T | ?, Sar | Get, GetRO, Post | 2 | `Common/Inventec.Desktop/Inventec.Desktop.Plugins.PrintLog/PrintLog/frmPrintLog.cs:448` |  |  |
| `api/SarPrintTemplate/Get` | K | — | — | 1 | `Common/Inventec.Common/Inventec.Common.WordContent/Base/RequestUriStore.cs:38` | `SAR_PRINT_TEMPLATE_GET` | hằng chưa thấy dùng |
| `api/SarPrintTemplate/GetView` | K | — | — | 1 | `Common/Inventec.Common/Inventec.Common.WordContent/Base/RequestUriStore.cs:39` | `SAR_PRINT_TEMPLATE_GETVIEW` | hằng chưa thấy dùng |
| `api/SarPrintType/ChangeLock` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarPrintType/SarPrintType/frmSarPrintType.cs:1232` | `SARSAR_PRINT_TYPE_CHANGE_LOCK` |  |
| `api/SarPrintType/Create` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarPrintType/SarPrintType/frmSarPrintType.cs:924` | `SARSAR_PRINT_TYPE_CREATE` |  |
| `api/SarPrintType/Delete` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarPrintType/SarPrintType/frmSarPrintType.cs:844` | `SARSAR_PRINT_TYPE_DELETE` |  |
| `api/SarPrintType/Update` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarPrintType/SarPrintType/frmSarPrintType.cs:934` | `SARSAR_PRINT_TYPE_UPDATE` |  |
| `api/SarPrintTypeCfg/ChangeLockByControl` | K | Sar | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EstablishButtonPrint/HIS.Desktop.Plugins.EstablishButtonPrint/EstablishButtonPrint/frmEstablishButtonPrint.cs:1355` | `MOSSAR_PRINT_TYPE_CFG_CHANGE_LOCK` |  |
| `api/SarPrintTypeCfg/CreateList` | K | Sar | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EstablishButtonPrint/HIS.Desktop.Plugins.EstablishButtonPrint/EstablishButtonPrint/frmEstablishButtonPrint.cs:830` | `MOSSAR_PRINT_TYPE_CFG_CREATE` |  |
| `api/SarPrintTypeCfg/DeleteList` | K | Sar | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EstablishButtonPrint/HIS.Desktop.Plugins.EstablishButtonPrint/EstablishButtonPrint/frmEstablishButtonPrint.cs:758` | `MOSSAR_PRINT_TYPE_CFG_DELETE` |  |
| `api/SarPrintTypeCfg/Get` | K+T | Sar | Get, GetRO | 3 | `HIS/HIS.Desktop.LocalStorage.ConfigPrintType/SarPrintTypeCfgGet.cs:43` | `MOSSAR_PRINT_TYPE_CFG_GET` |  |
| `api/SarPrintTypeCfg/UpdateList` | K | Sar | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EstablishButtonPrint/HIS.Desktop.Plugins.EstablishButtonPrint/EstablishButtonPrint/frmEstablishButtonPrint.cs:885` | `MOSSAR_PRINT_TYPE_CFG_UPDATE` |  |
| `api/SarReport/ChangeLock` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarReport/SarReport/frmSarReport.cs:1162` | `SAR_REPORT_CHANGE_LOCK` |  |
| `api/SarReport/Delete` | K+T | ?, Sar | Post | 4 | `Common/Inventec.UC/Inventec.UC.CreateReport/Sar/SarReport/Delete/SarReportDeleteBehaviorDefault.cs:52` | `SAR_REPORT_DELETE` |  |
| `api/SarReport/Get` | K+T | Sar | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ReportAll/frmMainReport.cs:222` | `SAR_REPORT_GET` |  |
| `api/SarReport/GetView` | K+T | ?, Sar | Get, GetRO | 6 | `Common/Inventec.UC/Inventec.UC.CreateReport/Sar/SarReport/Get/SarReportGet.cs:57` | `GET_VIEW_SAR_REPORT` (+1) |  |
| `api/SarReport/Lock` | T | ? | Post | 2 | `Common/Inventec.UC/Inventec.UC.CreateReport/Sar/SarReport/Lock/SarReportLockBehaviorDefault.cs:51` |  |  |
| `api/SarReport/Public` | T | ? | Post | 2 | `Common/Inventec.UC/Inventec.UC.CreateReport/Sar/SarReport/Public/SarReportPublicBehaviorDefault.cs:52` |  |  |
| `api/SarReport/Send` | T | ? | Post | 2 | `Common/Inventec.UC/Inventec.UC.CreateReport/Sar/SarReport/Send/SarReportSendBehaviorDefault.cs:52` |  |  |
| `api/SarReport/Update` | K+T | ?, Sar | Post | 3 | `Common/Inventec.UC/Inventec.UC.ListReports/Design/Template3/Template3Plus_Button.cs:310` | `SAR_REPORT_UPDATE` |  |
| `api/SarReport/UpdateNameDescription` | T | ? | Post | 2 | `Common/Inventec.UC/Inventec.UC.CreateReport/Sar/SarReport/Update/SarReportUpdateBehaviorDefault.cs:52` |  |  |
| `api/SarReportCalendar/Create` | T | ? | Post | 1 | `Common/Inventec.UC/Inventec.UC.ScheduleReport/Sar/Calendar/SarReportCalendarCreate.cs:42` |  |  |
| `api/SarReportTemplate/ChangeLock` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarReportTemplate/SarReportTemplate/Form1.cs:803` | `SAR_REPORT_TEMPLATE_CHANGELOCK` |  |
| `api/SarReportTemplate/Create` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarReportTemplate/SarReportTemplate/Form1.cs:650` | `SAR_REPORT_TEMPLATE_CREATE` |  |
| `api/SarReportTemplate/CreateList` | T | Sar | Post | 1 | `HIS/Plugins/SAR.Desktop.Plugins.SarImportReportTemplate/SarImportReportTemplate/frmSarImportReportTemplate.cs:472` |  |  |
| `api/SarReportTemplate/Delete` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarReportTemplate/SarReportTemplate/Form1.cs:770` | `SAR_REPORT_TEMPLATE_DELETE` |  |
| `api/SarReportTemplate/GetView` | K | Sar | Get, GetRO | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarReportTemplate/SarReportTemplate/Form1.cs:299` | `SAR_REPORT_TEMPLATE_GETVIEW` |  |
| `api/SarReportTemplate/Update` | K | Sar | Post | 3 | `HIS/Plugins/SAR.Desktop.Plugins.SarReportTemplate/SarReportTemplate/Form1.cs:660` | `SAR_REPORT_TEMPLATE_UPDATE` |  |
| `api/SarReportTemplate/UpdateList` | T | Sar | Post | 1 | `HIS/Plugins/SAR.Desktop.Plugins.SarImportFileReportTemplate/SarImportFileReportTemplate/frmSarImportFileReportTemplate.cs:191` |  |  |
| `api/SarReportType/ChangeLock` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarReportType/SarReportType/frmSarReportType.cs:1272` | `SARSAR_REPORT_TYPE_CHANGE_LOCK` |  |
| `api/SarReportType/Create` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarReportType/SarReportType/frmSarReportType.cs:910` | `SARSAR_REPORT_TYPE_CREATE` |  |
| `api/SarReportType/Delete` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarReportType/SarReportType/frmSarReportType.cs:789` | `SARSAR_REPORT_TYPE_DELETE` |  |
| `api/SarReportType/MakeFromStore` | T | Sar | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.OpensourceHisStoreReportDetail/frmDetailMarketReport.cs:478` |  |  |
| `api/SarReportType/Update` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarReportType/SarReportType/frmSarReportType.cs:920` | `SARSAR_REPORT_TYPE_UPDATE` |  |
| `api/SarReportTypeGroup/ChangeLock` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarReportTypeGroup/SarReportTypeGroup/frmSarReportTypeGroup.cs:1110` | `SARSAR_REPORT_TYPE_GROUP_CHANGE_LOCK` |  |
| `api/SarReportTypeGroup/Create` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarReportTypeGroup/SarReportTypeGroup/frmSarReportTypeGroup.cs:797` | `SARSAR_REPORT_TYPE_GROUP_CREATE` |  |
| `api/SarReportTypeGroup/Delete` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarReportTypeGroup/SarReportTypeGroup/frmSarReportTypeGroup.cs:717` | `SARSAR_REPORT_TYPE_GROUP_DELETE` |  |
| `api/SarReportTypeGroup/Get` | K+T | Sar | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.ReportAll/UCReportAll.cs:381` | `SARSAR_REPORT_TYPE_GROUP_GET` |  |
| `api/SarReportTypeGroup/Update` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarReportTypeGroup/SarReportTypeGroup/frmSarReportTypeGroup.cs:807` | `SARSAR_REPORT_TYPE_GROUP_UPDATE` |  |
| `api/SarRetyFofi/ChangeLock` | K | Sar | Post | 3 | `HIS/Plugins/SAR.Desktop.Plugins.SarRetyFofi/SarRetyFofi/frmSarRetyFofi.cs:1241` | `SARV_SAR_RETY_FOFI_CHANGE_LOCK` |  |
| `api/SarRetyFofi/Create` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarRetyFofi/SarRetyFofi/frmSarRetyFofi.cs:876` | `SARV_SAR_RETY_FOFI_CREATE` |  |
| `api/SarRetyFofi/CreateList` | T | Sar | Post | 1 | `HIS/Plugins/SAR.Desktop.Plugins.SarImportRetyFofi/frmSarImportRetyFofi.cs:521` |  |  |
| `api/SarRetyFofi/Delete` | K | Sar | Post | 3 | `HIS/Plugins/SAR.Desktop.Plugins.SarRetyFofi/SarRetyFofi/frmSarRetyFofi.cs:795` | `SARV_SAR_RETY_FOFI_DELETE` |  |
| `api/SarRetyFofi/Update` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarRetyFofi/SarRetyFofi/frmSarRetyFofi.cs:886` | `SARV_SAR_RETY_FOFI_UPDATE` |  |
| `api/SarRetyFofi/UpdateList` | K | Sar | Post | 2 | `HIS/Plugins/SAR.Desktop.Plugins.SarRetyFofi/SarRetyFofi/frmSarRetyFofi1.cs:1598` | `SARV_SAR_RETY_FOFI_UPDATELIST` |  |
| `api/SarUserReportType/CopyByReportType` | T | Sar | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SarUserReportTypeList/UCSarUserReportTypeList.cs:1200` |  |  |
| `api/SarUserReportType/CopyByUser` | T | Sar | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SarUserReportTypeList/UCSarUserReportTypeList.cs:1115` |  |  |
| `api/SarUserReportType/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SarUserReportTypeImport/SarUserReportTypeImport/frmSarUserReportTypeImport.cs:444` |  |  |
| `api/SarUserReportType/Get` | K+T | Mos, Sar | Get | 6 | `HIS/Plugins/HIS.Desktop.Plugins.ReportAll/UCReportType.cs:50` | `SAR_USER_REPORT_TYPE_GET` |  |
| `api/ScnAllergic/Create` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnAllergic/ScnAllergic/frmScnAllergic.cs:742` | `SCNSCN_ALLERGIC_CREATE` |  |
| `api/ScnAllergic/Delete` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnAllergic/ScnAllergic/frmScnAllergic.cs:665` | `SCNSCN_ALLERGIC_DELETE` |  |
| `api/ScnAllergic/Get` | K+T | Scn | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ScnPersonalHealth/frmPersonalHealth.cs:324` | `SCNSCN_ALLERGIC_GET` |  |
| `api/ScnAllergic/GetView` | K+T | Scn | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/Print/UCTreatmentList__Print.cs:1264` | `SCNSCN_ALLERGIC_GET_VIEW` |  |
| `api/ScnAllergic/Update` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnAllergic/ScnAllergic/frmScnAllergic.cs:759` | `SCNSCN_ALLERGIC_UPDATE` |  |
| `api/ScnAllergicType/Get` | T | Scn | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnAllergic/ScnAllergic/frmScnAllergic.cs:238` |  |  |
| `api/ScnBorn/Get` | T | Scn | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ScnPersonalHealth/frmPersonalHealth.cs:191` |  |  |
| `api/ScnDisability/Create` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnDisability/HIS.Desktop.Plugins.ScnDisability/ScnDisability/frmScnDisability.cs:744` | `SCNSCN_DISABILITY_CREATE` |  |
| `api/ScnDisability/Delete` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnDisability/HIS.Desktop.Plugins.ScnDisability/ScnDisability/frmScnDisability.cs:667` | `SCNSCN_DISABILITY_DELETE` |  |
| `api/ScnDisability/Get` | K+T | Scn | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ScnPersonalHealth/frmPersonalHealth.cs:369` | `SCNSCN_DISABILITY_GET` |  |
| `api/ScnDisability/GetView` | K+T | Scn | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/Print/UCTreatmentList__Print.cs:1274` | `SCNSCN_DISABILITY_GET_VIEW` |  |
| `api/ScnDisability/Update` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnDisability/HIS.Desktop.Plugins.ScnDisability/ScnDisability/frmScnDisability.cs:762` | `SCNSCN_DISABILITY_UPDATE` |  |
| `api/ScnDisabilityType/Get` | T | Scn | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ScnDisability/HIS.Desktop.Plugins.ScnDisability/ScnDisability/frmScnDisability.cs:238` |  |  |
| `api/ScnDisease/Create` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnDisease/HIS.Desktop.Plugins.ScnDisease/ScnDisease/frmScnDisease.cs:742` | `SCNSCN_DISEASE_CREATE` |  |
| `api/ScnDisease/Delete` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnDisease/HIS.Desktop.Plugins.ScnDisease/ScnDisease/frmScnDisease.cs:663` | `SCNSCN_DISEASE_DELETE` |  |
| `api/ScnDisease/Get` | K+T | Scn | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ScnPersonalHealth/frmPersonalHealth.cs:429` | `SCNSCN_DISEASE_GET` |  |
| `api/ScnDisease/GetView` | K+T | Scn | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/Print/UCTreatmentList__Print.cs:1282` | `SCNSCN_DISEASE_GET_VIEW` |  |
| `api/ScnDisease/Update` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnDisease/HIS.Desktop.Plugins.ScnDisease/ScnDisease/frmScnDisease.cs:756` | `SCNSCN_DISEASE_UPDATE` |  |
| `api/ScnDiseaseType/Get` | T | Scn | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnDisease/HIS.Desktop.Plugins.ScnDisease/ScnDisease/frmScnDisease.cs:238` |  |  |
| `api/ScnHealthRisk/Create` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnHealthRisk/HIS.Desktop.Plugins.ScnHealthRisk/ScnHealthRisk/frmScnHealthRisk.cs:748` | `SCNSCN_HEALTH_RISK_CREATE` |  |
| `api/ScnHealthRisk/Delete` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnHealthRisk/HIS.Desktop.Plugins.ScnHealthRisk/ScnHealthRisk/frmScnHealthRisk.cs:672` | `SCNSCN_HEALTH_RISK_DELETE` |  |
| `api/ScnHealthRisk/Get` | K+T | Scn | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ScnPersonalHealth/frmPersonalHealth.cs:242` | `SCNSCN_HEALTH_RISK_GET` |  |
| `api/ScnHealthRisk/GetView` | K+T | Scn | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/Print/UCTreatmentList__Print.cs:1291` | `SCNSCN_HEALTH_RISK_GET_VIEW` |  |
| `api/ScnHealthRisk/Update` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnHealthRisk/HIS.Desktop.Plugins.ScnHealthRisk/ScnHealthRisk/frmScnHealthRisk.cs:767` | `SCNSCN_HEALTH_RISK_UPDATE` |  |
| `api/ScnHealthRiskType/Get` | T | Scn | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ScnHealthRisk/HIS.Desktop.Plugins.ScnHealthRisk/ScnHealthRisk/frmScnHealthRisk.cs:241` |  |  |
| `api/ScnNutrition/ChangeLock` | K | Scn | Post | 2 | `HIS/Plugins/SCN.Desktop.Plugins.ScnNutrition/ScnNutrition/frmScnNutrition.cs:1251` | `SCNSCN_NUTRITION_CHANGE_LOCK` |  |
| `api/ScnNutrition/Create` | K | Scn | Post | 3 | `HIS/Plugins/SCN.Desktop.Plugins.ScnNutrition/ScnNutrition/frmScnNutrition.cs:917` | `SCNSCN_NUTRITION_CREATE` |  |
| `api/ScnNutrition/Delete` | K | Scn | Post | 3 | `HIS/Plugins/SCN.Desktop.Plugins.ScnNutrition/ScnNutrition/frmScnNutrition.cs:831` | `SCNSCN_NUTRITION_DELETE` |  |
| `api/ScnNutrition/Get` | K+T | Scn | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatient/UCHisPatient.cs:440` | `SCNSCN_NUTRITION_GET` |  |
| `api/ScnNutrition/Update` | K | Scn | Post | 3 | `HIS/Plugins/SCN.Desktop.Plugins.ScnNutrition/ScnNutrition/frmScnNutrition.cs:929` | `SCNSCN_NUTRITION_UPDATE` |  |
| `api/ScnPersonalHealth/Create` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ScnPersonalHealth/frmPersonalHealth.cs:1530` |  | chỉ có trong dòng chú thích |
| `api/ScnReproduction/Get` | T | Scn | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ScnPersonalHealth/frmPersonalHealth.cs:583` |  |  |
| `api/ScnSurgery/ChangeLock` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnSurgery/ScnSurgery/frmScnSurgery.cs:1103` | `MOSHIS_PROGRAM_CHANGE_LOCK` |  |
| `api/ScnSurgery/Create` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnSurgery/ScnSurgery/frmScnSurgery.cs:804` | `MOSHIS_PROGRAM_CREATE` |  |
| `api/ScnSurgery/Delete` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnSurgery/ScnSurgery/frmScnSurgery.cs:724` | `MOSHIS_PROGRAM_DELETE` |  |
| `api/ScnSurgery/Get` | K+T | Mos, Scn | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/Print/UCTreatmentList__Print.cs:1296` | `MOSHIS_PROGRAM_GET` |  |
| `api/ScnSurgery/Update` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnSurgery/ScnSurgery/frmScnSurgery.cs:814` | `MOSHIS_PROGRAM_UPDATE` |  |
| `api/ScnVaccination/Create` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnVaccination/Run/frmScnVaccination.cs:481` | `SCN_VACCINATION_CREATE` |  |
| `api/ScnVaccination/Delete` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnVaccination/Run/frmScnVaccination.cs:744` | `SCN_VACCINATION_DELETE` |  |
| `api/ScnVaccination/Get` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ScnVaccination/HisRequestUriStore.cs:31` | `SCN_VACCINATION_GET` | hằng chưa thấy dùng |
| `api/ScnVaccination/GetView` | K | Scn | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnVaccination/Run/frmScnVaccination.cs:252` | `SCN_VACCINATION_GET_VIEW` |  |
| `api/ScnVaccination/Update` | K | Scn | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ScnVaccination/Run/frmScnVaccination.cs:497` | `SCN_VACCINATION_UPDATE` |  |
| `api/ScnVaccinationGroup/Get` | T | Scn | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ScnVaccination/Run/frmScnVaccination.cs:162` |  |  |
| `api/ScnVaccinationType/Get` | T | Scn | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ScnVaccination/Run/frmScnVaccination.cs:144` |  |  |
| `api/sdaCommune/ChangeLock` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaCommune/SdaCommune/frmSdaCommune.cs:1275` | `SDA_COMMUNE_CHANGE_LOCK` |  |
| `api/sdaCommune/Create` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaCommune/SdaCommune/frmSdaCommune.cs:893` | `SDA_COMMUNE_CREATE` |  |
| `api/sdaCommune/Delete` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaCommune/SdaCommune/frmSdaCommune.cs:799` | `SDA_COMMUNE_DELETE` |  |
| `api/sdaCommune/Get` | K | Sda | Get, GetRO | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaCommune/SdaCommune/frmSdaCommune.cs:387` | `SDA_COMMUNE_GET` | khác hoa thường với `api/SdaCommune/Get` trong kho chung |
| `api/sdaCommune/Update` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaCommune/SdaCommune/frmSdaCommune.cs:909` | `SDA_COMMUNE_UPDATE` |  |
| `api/SdaConfigApp/Delete` | T | Sda | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SdaConfigApp/frmSdaConfigApp.cs:854` |  |  |
| `api/SdaConfigApp/Get` | T | Sda | Get, GetRO | 13 | `HIS/HIS.Desktop.LocalStorage.ConfigApplication/SdaConfigAppGet.cs:41` |  |  |
| `api/SdaConfigAppUser/Get` | T | Sda | Get | 12 | `HIS/HIS.Desktop.LocalStorage.ConfigApplication/SdaConfigAppUserGet.cs:44` |  |  |
| `api/SdaConfigAppUser/GetView` | T | Sda | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ProviderBehavior/VIETTEL/VIETTELBehavior.cs:447` |  |  |
| `api/SdaCustomizeButton/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ModuleButtonCustomiza/SdaRequestUriStore.cs:32` | `SDA_CUSTOMIZE_BUTTON_CHANGE_LOCK` | hằng chưa thấy dùng |
| `api/SdaCustomizeButton/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ModuleButtonCustomiza/SdaRequestUriStore.cs:28` | `SDA_CUSTOMIZE_BUTTON_CREATE` | hằng chưa thấy dùng |
| `api/SdaCustomizeButton/CreateList` | T | Sda | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ModuleButtonCustomiza/ModuleButtonCustomize/frmModuleButtonCustomize.cs:552` |  |  |
| `api/SdaCustomizeButton/Delete` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ModuleButtonCustomiza/SdaRequestUriStore.cs:29` | `SDA_CUSTOMIZE_BUTTON_DELETE` | hằng chưa thấy dùng |
| `api/SdaCustomizeButton/Get` | K+T | Sda | Get | 3 | `HIS/HIS.Desktop.LocalStorage.ConfigCustomizaButton/SdaCustomizaButtonGet.cs:41` | `SDA_CUSTOMIZE_BUTTON_GET` |  |
| `api/SdaCustomizeButton/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ModuleButtonCustomiza/SdaRequestUriStore.cs:30` | `SDA_CUSTOMIZE_BUTTON_UPDATE` | hằng chưa thấy dùng |
| `api/SdaCustomizeButton/UpdateList` | T | Sda | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ModuleButtonCustomiza/ModuleButtonCustomize/frmModuleButtonCustomize.cs:479` |  |  |
| `api/SdaCustomizeUi/Get` | T | Sda | Get | 1 | `HIS/HIS.Desktop.LocalStorage.ConfigCustomizaButton/SdaCustomizeUIGet.cs:41` |  |  |
| `api/sdaDistrict/ChangeLock` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaDistrict/SdaDistrict/frmSdaDistrict.cs:1170` | `SDA_DISTRICT_CHANGE_LOCK` |  |
| `api/sdaDistrict/Create` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaDistrict/SdaDistrict/frmSdaDistrict.cs:839` | `SDA_DISTRICT_CREATE` |  |
| `api/sdaDistrict/Delete` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaDistrict/SdaDistrict/frmSdaDistrict.cs:751` | `SDA_DISTRICT_DELETE` |  |
| `api/sdaDistrict/Get` | K | Sda | Get, GetRO | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaDistrict/SdaDistrict/frmSdaDistrict.cs:344` | `SDA_DISTRICT_GET` | khác hoa thường với `api/SdaDistrict/Get` trong kho chung |
| `api/sdaDistrict/Update` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaDistrict/SdaDistrict/frmSdaDistrict.cs:851` | `SDA_DISTRICT_UPDATE` |  |
| `api/sdaEthnic/ChangeLock` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaEthnic/SdaEthnic/frmSdaEthnic.cs:1084` | `SDA_ETHNIC_CHANGE_LOCK` |  |
| `api/sdaEthnic/Create` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaEthnic/SdaEthnic/frmSdaEthnic.cs:803` | `SDA_ETHNIC_CREATE` |  |
| `api/sdaEthnic/Delete` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaEthnic/SdaEthnic/frmSdaEthnic.cs:717` | `SDA_ETHNIC_DELETE` |  |
| `api/sdaEthnic/Get` | K | Sda | Get, GetRO | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaEthnic/SdaEthnic/frmSdaEthnic.cs:310` | `SDA_ETHNIC_GET` | khác hoa thường với `api/SdaEthnic/Get` trong kho chung |
| `api/sdaEthnic/Update` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaEthnic/SdaEthnic/frmSdaEthnic.cs:815` | `SDA_ETHNIC_UPDATE` |  |
| `api/SdaEventLog/Create` | T | ?, Sda | Post | 20 | `Common/Inventec.UC/Inventec.UC.ChangePassword/Sda/SdaEventLogCreate/SdaEventLogCreate.cs:96` |  |  |
| `api/SdaEventLog/Get` | T | ? | Get | 2 | `Common/Inventec.UC/Inventec.UC.EventLogControl/Sda/EventLog/Get/SdaEventLogGet.cs:63` |  |  |
| `api/SdaFeedback/Create` | T | ? | Post | 1 | `Common/Inventec.UC/Inventec.UC.Feedback/Sda/SdaFeedback/Create/SdaFeedbackCreateBehaviorDefault.cs:45` |  |  |
| `api/SdaHideControl/CreateList` | T | Sda | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ModuleControlVisible/ModuleControlVisible/frmModuleControlVisible.cs:490` |  |  |
| `api/SdaHideControl/DeleteList` | T | Sda | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ModuleControlVisible/ModuleControlVisible/frmModuleControlVisible.cs:502` |  |  |
| `api/sdaHideControl/DeleteList` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaHideControl/SdaHideControl/frmSdaHideControl.cs:667` | `SDA_HIDE_CONTROL_DELETE_LIST` |  |
| `api/SdaHideControl/Get` | K+T | Sda | Get | 3 | `HIS/HIS.Desktop.LocalStorage.ConfigHideControl/SdaHideControlGet.cs:41` | `SDA_HIDE_CONTROL_GET` | khác hoa thường với `api/sdaHideControl/Get` trong kho chung |
| `api/SdaLanguage/ChangeLock` | K | Sda | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.SdaLanguage/SdaLanguageForm/SdaLanguageForm.cs:883` | `SDA_LANGUAGE_CHANGE_LOCK` (+1) |  |
| `api/SdaLanguage/Create` | K | Sda | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.SdaLanguage/SdaLanguageForm/SdaLanguageForm.cs:441` | `SDA_LANGUAGE_CREATE` |  |
| `api/SdaLanguage/Delete` | K | Sda | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.SdaLanguage/SdaLanguageForm/SdaLanguageForm.cs:844` | `SDA_LANGUAGE_DELETE` |  |
| `api/SdaLanguage/Update` | K | Sda | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.SdaLanguage/SdaLanguageForm/SdaLanguageForm.cs:460` | `SDA_LANGUAGE_UPDATE` |  |
| `api/SdaLanguage/UpdateList` | K | Sda | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SdaLanguage/SdaLanguageForm/SdaLanguageForm.cs:508` | `SDA_LANGUAGE_UPDATELIST` |  |
| `api/SdaLicense/Create` | T | Sda | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SdaLicense/frmSdaLicense.cs:428` |  |  |
| `api/SdaLicense/CreateList` | T | Sda | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.OpensourceHisStoreReportDetail/frmDetailMarketReport.cs:517` |  |  |
| `api/SdaLicense/Decode` | T | Sda | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SdaLicense/frmSdaLicense.cs:329` |  |  |
| `api/SdaLicense/Delete` | T | Sda | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SdaLicense/frmSdaLicense.cs:539` |  |  |
| `api/SdaLicense/Get` | T | Sda | Get | 2 | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:243` |  |  |
| `api/SdaLicense/Update` | T | Sda | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SdaLicense/frmSdaLicense.cs:403` |  |  |
| `api/SdaModuleButton/Get` | T | Sda | Get | 2 | `HIS/HIS.Desktop.LocalStorage.ConfigCustomizaButton/SdaConfigButtonGet.cs:41` |  |  |
| `api/SdaModuleButtonUser/Get` | T | Sda | Get | 2 | `HIS/HIS.Desktop.LocalStorage.ConfigCustomizaButton/SdaConfigButtonUserGet.cs:44` |  |  |
| `api/sdaModuleField/ChangeLock` | K | Sda | Post | 11 | `HIS/Plugins/SDA.Desktop.Plugins.SdaField/SdaField/frmField.cs:803` | `SDAHIS_FIELD_CHANGE_LOCK` (+1) |  |
| `api/sdaModuleField/Create` | K | Sda | Post | 12 | `HIS/Plugins/SDA.Desktop.Plugins.SdaModuleField/SdaModuleField/frmSdaModuleField.cs:821` | `SDAHIS_FIELD_CREATE` (+1) |  |
| `api/sdaModuleField/Delete` | K | Sda | Post | 12 | `HIS/Plugins/HIS.Desktop.Plugins.SdaField/SdaField/frmField.cs:422` | `SDAHIS_FIELD_DELETE` (+1) |  |
| `api/sdaModuleField/Get` | K+T | Sda | Get, GetRO | 12 | `HIS/Plugins/HIS.Desktop.Plugins.SdaField/SdaField/frmField.cs:417` | `SDAHIS_FIELD_GET` (+1) | khác hoa thường với `api/SdaModuleField/Get` trong kho chung |
| `api/sdaModuleField/Update` | K | Sda | Post | 12 | `HIS/Plugins/SDA.Desktop.Plugins.SdaModuleField/SdaModuleField/frmSdaModuleField.cs:831` | `SDAHIS_FIELD_UPDATE` (+1) |  |
| `api/sdaNational/ChangeLock` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaNational/SdaNational/frmSdaNational.cs:1114` | `SDA_NATIONAL_CHANGE_LOCK` |  |
| `api/sdaNational/Create` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaNational/SdaNational/frmSdaNational.cs:804` | `SDA_NATIONAL_CREATE` |  |
| `api/sdaNational/Delete` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaNational/SdaNational/frmSdaNational.cs:716` | `SDA_NATIONAL_DELETE` |  |
| `api/sdaNational/Get` | K | Sda | Get, GetRO | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaNational/SdaNational/frmSdaNational.cs:312` | `SDA_NATIONAL_GET` | khác hoa thường với `api/SdaNational/Get` trong kho chung |
| `api/sdaNational/Update` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaNational/SdaNational/frmSdaNational.cs:816` | `SDA_NATIONAL_UPDATE` |  |
| `api/SdaNotify/ChangeLock` | K | Sda | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SdaNotify/SdaNotify/frmSdaNotify.cs:1258` | `SDA_NOFITY_CHANGE_LOCK` |  |
| `api/SdaNotify/Create` | K+T | Sda | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.DebateDiagnostic/FormDebateDiagnostic.cs:3133` | `SDA_NOFITY_CREATE` |  |
| `api/SdaNotify/Delete` | K | Sda | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SdaNotify/SdaNotify/frmSdaNotify.cs:862` | `SDA_NOFITY_DELETE` |  |
| `api/SdaNotify/Get` | K+T | Sda | Get, GetRO | 5 | `HIS/HIS.Desktop.Notify/Alert.cs:74` | `SDA_NOFITY_GET` |  |
| `api/SdaNotify/NotifySeen` | T | Sda | Post | 2 | `HIS/HIS.Desktop.Notify/AlertCustom.cs:55` |  |  |
| `api/SdaNotify/Update` | K | Sda | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SdaNotify/SdaNotify/frmSdaNotify.cs:976` | `SDA_NOFITY_UPDATE` |  |
| `api/sdaProvince/ChangeLock` | K | Sda | Post | 3 | `HIS/Plugins/SDA.Desktop.Plugins.SdaProvince/SdaProvince/frmSdaProvince.cs:1219` | `SDA_PROVINCE_CHANGE_LOCK` |  |
| `api/sdaProvince/Create` | K | Sda | Post | 3 | `HIS/Plugins/SDA.Desktop.Plugins.SdaProvince/SdaProvince/frmSdaProvince.cs:888` | `SDA_PROVINCE_CREATE` |  |
| `api/sdaProvince/Delete` | K | Sda | Post | 3 | `HIS/Plugins/SDA.Desktop.Plugins.SdaProvince/SdaProvince/frmSdaProvince.cs:795` | `SDA_PROVINCE_DELETE` |  |
| `api/sdaProvince/Get` | K | Sda | Get, GetRO | 3 | `HIS/Plugins/SDA.Desktop.Plugins.SdaProvince/SdaProvince/frmSdaProvince.cs:371` | `SDA_PROVINCE_GET` | khác hoa thường với `api/SdaProvince/Get` trong kho chung |
| `api/sdaProvince/Update` | K | Sda | Post | 3 | `HIS/Plugins/SDA.Desktop.Plugins.SdaProvince/SdaProvince/frmSdaProvince.cs:903` | `SDA_PROVINCE_UPDATE` |  |
| `api/sdaReligion/ChangeLock` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaReligion/SdaReligion/frmSdaReligion.cs:1078` | `SDA_RELIGION_CHANGE_LOCK` |  |
| `api/sdaReligion/Create` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaReligion/SdaReligion/frmSdaReligion.cs:798` | `SDA_RELIGION_CREATE` |  |
| `api/sdaReligion/Delete` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaReligion/SdaReligion/frmSdaReligion.cs:712` | `SDA_RELIGION_DELETE` |  |
| `api/sdaReligion/Get` | K | Sda | Get, GetRO | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaReligion/SdaReligion/frmSdaReligion.cs:306` | `SDA_RELIGION_GET` |  |
| `api/sdaReligion/Update` | K | Sda | Post | 2 | `HIS/Plugins/SDA.Desktop.Plugins.SdaReligion/SdaReligion/frmSdaReligion.cs:810` | `SDA_RELIGION_UPDATE` |  |
| `api/SdaSql/Get` | T | Sda | Get | 1 | `HIS/Plugins/SDA.Desktop.Plugins.SdaExecuteSql/SdaExecuteSql/frmSdaExecuteSql.cs:115` |  |  |
| `api/SdaSqlParam/Get` | T | Sda | Get | 1 | `HIS/Plugins/SDA.Desktop.Plugins.SdaExecuteSql/SdaExecuteSql/frmSdaExecuteSql.cs:164` |  |  |
| `api/SdaTranslate/ChangeLock` | K | Sda | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SdaTranslate/SdaTranslateForm/SdaTranslateForm.cs:897` | `SDA_TRANSLATE_GROUP_CHANGE_LOCK` |  |
| `api/SdaTranslate/Create` | K | Sda | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SdaTranslate/SdaTranslateForm/SdaTranslateForm.cs:575` | `SDA_TRANSLATE_CREATE` |  |
| `api/SdaTranslate/Delete` | K | Sda | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SdaTranslate/SdaTranslateForm/SdaTranslateForm.cs:973` | `SDA_TRANSLATE_DELETE` |  |
| `api/SdaTranslate/Update` | K | Sda | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.SdaTranslate/SdaTranslateForm/SdaTranslateForm.cs:598` | `SDA_TRANSLATE_UPDATE` |  |
| `api/services/hddtws` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ProviderBehavior/CYBERBILL/CYBERBILLBehavior.cs:149` | `BDBillChuyenDoiHoaDon` (+15) | mẫu đếm cắt ngắn; chuỗi thật `api/services/hddtws/Authentication/GetToken` (+13) |
| `api/statistic/FinanceReport` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Dashboard/HIS.Desktop.Plugins.Dashboard/UCDashBoard.cs:82` |  |  |
| `api/System/GetDataReferencesByRefId` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ProviderBehavior/MOBIFONE/MIBIFONEBehavior.cs:412` | `MobifoneGetDataReferencesByRefId` |  |
| `api/TheBranch/Get` | K+T | ?, The | Get | 3 | `Common/Inventec.UC/Inventec.UC.Login/Mos/MosBranchGet.cs:51` | `THE_BRANCH_GET` |  |
| `api/Token/RemoveOtherSession` | T | Mos | Post | 1 | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:686` |  |  |
| `api/token/take` | T | ? | PostAsync | 3 | `HIS/Plugins/HIS.Desktop.Plugins.BhxhApiSend/BhxhApiHelper.cs:105` |  |  |
| `api/Token/UpdateLanguage` | T | — | — | 8 | `Common/Inventec.UC/Inventec.UC.ChangePassword/Process/LanguageWorker.cs:37` |  | chỉ có trong dòng chú thích |
| `api/Treatment/Get` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentFundList/FundPay/frmFundPay.cs:248` |  | chỉ có trong dòng chú thích |
| `api/tt78/business` | K | ? | — | 2 | `Common/Inventec.Common/Inventec.Common.ElectronicBill/Inventec.Common.ElectronicBillMoit/BillMoitManager.cs:433` | `DeleteInvoiceTT78` (+1) | mẫu đếm cắt ngắn; chuỗi thật `/api/tt78/business/deleteinv` (+1) |
| `api/tt78/hoadon` | K | ? | — | 2 | `Common/Inventec.Common/Inventec.Common.ElectronicBill/Inventec.Common.ElectronicBillMoit/BillMoitManager.cs:337` | `CreateInvoiceTT78` | mẫu đếm cắt ngắn; chuỗi thật `/api/tt78/hoadon/xuathoadon` |
| `api/TytDeath/Create` | K | Tyt | Post | 2 | `HIS/Plugins/TYT.Desktop.Plugins.TytDeathCreate/frmTytDeathCreate.cs:178` | `TytDeath_Create` |  |
| `api/TytDeath/Delete` | T | Tyt | Post | 2 | `HIS/Plugins/TYT.Desktop.Plugins.TytDeathCreate/frmTytDeathCreate.cs:208` |  |  |
| `api/TytDeath/Get` | T | Tyt | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatient/UCHisPatient.cs:107` |  |  |
| `api/TytDeath/Update` | K | Tyt | Post | 2 | `HIS/Plugins/TYT.Desktop.Plugins.TytDeathCreate/frmTytDeathCreate.cs:174` | `TytDeath_Update` |  |
| `api/TytFetusAbortion/Create` | T | Tyt | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TYTFetusAbortion/frmTYTFetusAbortion.cs:610` |  |  |
| `api/TytFetusAbortion/Delete` | T | Tyt | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TYTFetusAbortion/frmTYTFetusAbortion.cs:644` |  |  |
| `api/TytFetusAbortion/Get` | T | Tyt | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatient/UCHisPatient.cs:233` |  |  |
| `api/TytFetusAbortion/Update` | T | Tyt | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TYTFetusAbortion/frmTYTFetusAbortion.cs:182` |  |  |
| `api/TytFetusBorn/Create` | T | Tyt | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TYTFetusBorn/frmFetusBorn.cs:358` |  |  |
| `api/TytFetusBorn/Delete` | T | Tyt | Post | 3 | `HIS/Plugins/TYT.Desktop.Plugins.TYTFetusBorn/frmFetusBorn.cs:1440` |  |  |
| `api/TytFetusBorn/Get` | T | Tyt | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatient/UCHisPatient.cs:197` |  |  |
| `api/TytFetusBorn/Update` | T | Tyt | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TYTFetusBorn/frmFetusBorn.cs:362` |  |  |
| `api/TytFetusExam/Create` | T | Tyt | Post | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTFetusExam/frm.cs:461` |  |  |
| `api/TytFetusExam/Delete` | T | Tyt | Post | 2 | `HIS/Plugins/TYT.Desktop.Plugins.TYTFetusExam/frm.cs:1019` |  |  |
| `api/TytFetusExam/Get` | T | Tyt | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatient/UCHisPatient.cs:179` |  |  |
| `api/TytFetusExam/Update` | T | Tyt | Post | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTFetusExam/frm.cs:465` |  |  |
| `api/TytGdsk/ChangeLock` | T | Tyt | Post | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTGDSK/frm.cs:963` |  |  |
| `api/TytGdsk/Create` | T | Tyt | Post | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTGDSK/frm.cs:529` |  |  |
| `api/TytGdsk/Delete` | T | Tyt | Post | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTGDSK/frm.cs:1020` |  |  |
| `api/TytGdsk/Get` | T | Tyt | Get, GetRO | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTGDSK/frm.cs:328` |  |  |
| `api/TytGdsk/Update` | T | Tyt | Post | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTGDSK/frm.cs:540` |  |  |
| `api/TytHiv/Create` | K | Tyt | Post | 2 | `HIS/Plugins/TYT.Desktop.Plugins.TytHivCreate/frmTytHivCreate.cs:172` | `TytHiv_Create` |  |
| `api/TytHiv/Delete` | T | Tyt | Post | 2 | `HIS/Plugins/TYT.Desktop.Plugins.TytHivCreate/frmTytHivCreate.cs:563` |  |  |
| `api/TYTHiv/Get` | T | Tyt | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatient/UCHisPatient.cs:161` |  |  |
| `api/TytHiv/Get` | T | Tyt | Get | 2 | `HIS/Plugins/TYT.Desktop.Plugins.TytHivCreate/frmTytHivCreate.cs:77` |  |  |
| `api/TytHiv/Update` | K | Tyt | Post | 2 | `HIS/Plugins/TYT.Desktop.Plugins.TytHivCreate/frmTytHivCreate.cs:168` | `TytHiv_Update` |  |
| `api/TytKhh/ChangeLock` | T | Tyt | Post | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTKhh/frm.cs:590` |  |  |
| `api/TytKhh/Create` | T | Tyt | Post | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTKhh/frm.cs:336` |  |  |
| `api/TytKhh/Delete` | T | Tyt | Post | 2 | `HIS/Plugins/TYT.Desktop.Plugins.TYTKhh/frm.cs:565` |  |  |
| `api/TytKhh/Get` | T | Tyt | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatient/UCHisPatient.cs:215` |  |  |
| `api/TytKhh/Update` | T | Tyt | Post | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTKhh/frm.cs:340` |  |  |
| `api/TytMalaria/Create` | T | Tyt | Post | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTMalaria/frmMalaria.cs:238` |  |  |
| `api/TytMalaria/Update` | T | Tyt | Post | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTMalaria/frmMalaria.cs:242` |  |  |
| `api/TytNerves/Delete` | T | Tyt | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TYTNerves/frmTYTNerves.cs:593` |  |  |
| `api/TYTNerves/Get` | T | Tyt | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatient/UCHisPatient.cs:143` |  |  |
| `api/TytNerves/Get` | T | Tyt | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TYTNerves/frmTYTNerves.cs:329` |  |  |
| `api/TYTTuberculosis/Create` | T | Tyt | Post | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTTuberculosis/frm.cs:517` |  |  |
| `api/TYTTuberculosis/Delete` | T | Mos, Tyt | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisPrepareApprove/frmHisPrepareApprove.cs:378` |  |  |
| `api/TYTTuberculosis/Get` | T | Tyt | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatient/UCHisPatient.cs:125` |  |  |
| `api/TytTuberculosis/Get` | T | Tyt | Get, GetRO | 2 | `HIS/Plugins/TYT.Desktop.Plugins.TYTTuberculosis/frm.cs:212` |  |  |
| `api/TYTTuberculosis/Update` | T | Tyt | Post | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTTuberculosis/frm.cs:521` |  |  |
| `api/TytUninfectIcd/Get` | T | Tyt | Get | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTTreatment/UCTYTTreatment.cs:225` |  |  |
| `api/TytUninfectIcdGroup/Get` | T | Tyt | Get | 1 | `HIS/Plugins/TYT.Desktop.Plugins.TYTTreatment/UCTYTTreatment.cs:239` |  |  |
| `api/UserSchedulerJob/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SchedulerJob/UCSchedulerJob.cs:165` |  |  |
| `api/UserSchedulerJob/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SchedulerJob/UCSchedulerJob__Load.cs:44` |  |  |
| `api/UserSchedulerJob/Run` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SchedulerJob/UCSchedulerJob.cs:228` |  |  |
| `api/v1/gui` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InterconnectionPrescription/RequestUriStore.cs:31` | `V1_GUI_DON_THUOC` | hằng chưa thấy dùng; mẫu đếm cắt ngắn; chuỗi thật `/api/v1/gui-don-thuoc` |
| `api/VvaCommandType/Get` | T | Vva | Get | 1 | `HIS/Plugins/VVA.Desktop.Plugins.VvaVoiceCommand/VvaVoiceCommand/frmVvaVoiceCommand.cs:419` |  |  |
| `api/VvaVoiceCommand/Create` | K | Vva | Post | 2 | `HIS/Plugins/VVA.Desktop.Plugins.VvaVoiceCommand/VvaVoiceCommand/frmVvaVoiceCommand.cs:730` | `VVA_VOICE_COMMAND_CREATE` |  |
| `api/VvaVoiceCommand/Delete` | K | Vva | Post | 2 | `HIS/Plugins/VVA.Desktop.Plugins.VvaVoiceCommand/VvaVoiceCommand/frmVvaVoiceCommand.cs:895` | `VVA_VOICE_COMMAND_DELETE` |  |
| `api/VvaVoiceCommand/Get` | K+T | ?, Vva | Get, GetRO | 3 | `HIS/HIS.Desktop.Utility/VoiceCommandProcess.cs:45` | `VVA_VOICE_COMMAND_GET` |  |
| `api/VvaVoiceCommand/Lock` | K | Vva | Post | 2 | `HIS/Plugins/VVA.Desktop.Plugins.VvaVoiceCommand/VvaVoiceCommand/frmVvaVoiceCommand.cs:867` | `VVA_VOICE_COMMAND_LOCK` |  |
| `api/VvaVoiceCommand/Unlock` | K | Vva | Post | 2 | `HIS/Plugins/VVA.Desktop.Plugins.VvaVoiceCommand/VvaVoiceCommand/frmVvaVoiceCommand.cs:837` | `VVA_VOICE_COMMAND_UNLOCK` |  |
| `api/VvaVoiceCommand/Update` | K | Vva | Post | 2 | `HIS/Plugins/VVA.Desktop.Plugins.VvaVoiceCommand/VvaVoiceCommand/frmVvaVoiceCommand.cs:741` | `VVA_VOICE_COMMAND_UPDATE` |  |
