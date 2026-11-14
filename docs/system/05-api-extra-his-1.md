# Phụ lục URI ngoài danh mục — HIS phần 1/4

> Phạm vi: 572 URI, từ `api/HisAccidentBodyPart/Changelock` đến `api/HisEquipmentSet/Update` · Nguồn: kho URI riêng của module và chuỗi URI viết thẳng tại chỗ gọi · Mức xác minh: Sinh tự động từ nguồn ngày 28/10/2026; cột Kênh và Lời gọi chỉ lấy từ những chỗ gọi khớp mẫu tìm kiếm

Đây là phụ lục dữ liệu của [05-api-extra.md](05-api-extra.md). Ý nghĩa các cột, cách sinh lại và giới hạn xem ở file đó. Sắp theo URI, không phân biệt hoa thường.

## Danh sách

| URI | Nguồn | Kênh | Lời gọi | Số file | Vị trí tiêu biểu | Hằng | Ghi chú |
|---|---|---|---|---|---|---|---|
| `api/HisAccidentBodyPart/Changelock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentBodyPart/HisAccidentBodyPart/frmHisAccidentBodyPart.cs:673` | `HisAccidentBodyPart_Changelock` |  |
| `api/HisAccidentBodyPart/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentBodyPart/HisAccidentBodyPart/frmHisAccidentBodyPart.cs:278` | `HisAccidentBodyPart_Create` |  |
| `api/HisAccidentBodyPart/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentBodyPart/HisAccidentBodyPart/frmHisAccidentBodyPart.cs:731` | `HisAccidentBodyPart_Delete` |  |
| `api/HisAccidentBodyPart/Get` | K | Mos | GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentBodyPart/HisAccidentBodyPart/frmHisAccidentBodyPart.cs:355` | `HIS_ACCIDENT_BODY_PART_GET` (+1) |  |
| `api/HisAccidentBodyPart/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentBodyPart/HisRequestUriStore.cs:29` | `HisAccidentBodyPart_GetView` | hằng chưa thấy dùng |
| `api/HisAccidentBodyPart/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentBodyPart/HisAccidentBodyPart/frmHisAccidentBodyPart.cs:292` | `HisAccidentBodyPart_Update` |  |
| `api/HisAccidentCare/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentCare/HisAccidentCare/frmHisAccidentCare.cs:1094` | `MOSHIS_ACCIDENT_CARE_CHANGE_LOCK` |  |
| `api/HisAccidentCare/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentCare/HisAccidentCare/frmHisAccidentCare.cs:800` | `MOSHIS_ACCIDENT_CARE_CREATE` |  |
| `api/HisAccidentCare/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentCare/HisAccidentCare/frmHisAccidentCare.cs:719` | `MOSHIS_ACCIDENT_CARE_DELETE` |  |
| `api/HisAccidentCare/Get` | K | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentCare/HisAccidentCare/frmHisAccidentCare.cs:324` | `HIS_ACCIDENT_CARE_GET` (+1) |  |
| `api/HisAccidentCare/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentCare/HisAccidentCare/frmHisAccidentCare.cs:810` | `MOSHIS_ACCIDENT_CARE_UPDATE` |  |
| `api/HisAccidentHelmet/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentHelmet/frmHisAccidentHelmet.cs:461` | `HIS_ACCIDENT_HELMET_CHANGELOCK` |  |
| `api/HisAccidentHelmet/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentHelmet/frmHisAccidentHelmet.cs:145` | `HIS_ACCIDENT_HELMET_CREATE` |  |
| `api/HisAccidentHelmet/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentHelmet/frmHisAccidentHelmet.cs:523` | `HIS_ACCIDENT_HELMET_DELETE` |  |
| `api/HisAccidentHelmet/Get` | K | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentHelmet/frmHisAccidentHelmet.cs:135` | `HIS_ACCIDENT_HELMET_GET` |  |
| `api/HisAccidentHelmet/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentHelmet/HisRequestUriStore.cs:29` | `HIS_ACCIDENT_HELMET_GET_VIEW` | hằng chưa thấy dùng |
| `api/HisAccidentHelmet/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentHelmet/frmHisAccidentHelmet.cs:156` | `HIS_ACCIDENT_HELMET_UPDATE` |  |
| `api/HisAccidentHurtType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentHurtType/frmHisAccidentHurtType.cs:483` | `HIS_ACCIDENT_HURT_TYPE_CHANGELOCK` |  |
| `api/HisAccidentHurtType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentHurtType/frmHisAccidentHurtType.cs:145` | `HIS_ACCIDENT_HURT_TYPE_CREATE` |  |
| `api/HisAccidentHurtType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentHurtType/frmHisAccidentHurtType.cs:543` | `HIS_ACCIDENT_HURT_TYPE_DELETE` |  |
| `api/HisAccidentHurtType/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentHurtType/HisRequestUriStore.cs:28` | `HIS_ACCIDENT_HURT_TYPE_GET_VIEW` | hằng chưa thấy dùng |
| `api/HisAccidentHurtType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentHurtType/frmHisAccidentHurtType.cs:173` | `HIS_ACCIDENT_HURT_TYPE_UPDATE` |  |
| `api/HisAccidentLocation/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentLocation/frmHisAccidentLocation.cs:451` | `HIS_ACCIDENT_LOCATION_CHANGELOCK` |  |
| `api/HisAccidentLocation/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentLocation/frmHisAccidentLocation.cs:139` | `HIS_ACCIDENT_LOCATION_CREATE` |  |
| `api/HisAccidentLocation/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentLocation/frmHisAccidentLocation.cs:511` | `HIS_ACCIDENT_LOCATION_DELETE` |  |
| `api/HisAccidentLocation/Get` | K | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentLocation/frmHisAccidentLocation.cs:129` | `HIS_ACCIDENT_LOCATION_GET` |  |
| `api/HisAccidentLocation/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentLocation/HisRequestUriStore.cs:28` | `HIS_ACCIDENT_LOCATION_GET_VIEW` | hằng chưa thấy dùng |
| `api/HisAccidentLocation/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccidentLocation/frmHisAccidentLocation.cs:150` | `HIS_ACCIDENT_LOCATION_UPDATE` |  |
| `api/HisAccidentPoison/Get` | K | — | — | 3 | `UC/HIS.UC.FormType/RequestUriStore.cs:586` | `HIS_ACCIDENT_POISON_GET` | hằng chưa thấy dùng |
| `api/HisAccidentResult/Get` | K+T | Mos | Get | 4 | `UC/HIS.UC.FormType/Config/HisFormTypeConfig.cs:490` | `HIS_ACCIDENT_RESULT_GET` |  |
| `api/HisAccidentVehicle/Get` | K | — | — | 3 | `UC/HIS.UC.FormType/RequestUriStore.cs:588` | `HIS_ACCIDENT_VEHICLE_GET` | hằng chưa thấy dùng |
| `api/HisAccountBook/Approve` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SessionInfo/frmSessionInfo.cs:1097` |  |  |
| `api/HisAccountBook/Cancel` | T | Mos | Post, PostAsync | 2 | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:919` |  |  |
| `api/HisAccountBook/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccountBookListImport/HisAccountBookListImport/frmHisAccountBookListImport.cs:776` |  |  |
| `api/HisAccountBook/GetGeneralInfo` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SessionInfo/frmSessionInfo.cs:264` |  |  |
| `api/HisAccountBook/MyRequest` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RequestForUsingAccountBook/frmRequestForUsingAccountBook.cs:110` |  |  |
| `api/HisAccountBook/Reject` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SessionInfo/frmSessionInfo.cs:1159` |  |  |
| `api/HisAccountBook/Request` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.RequestForUsingAccountBook/frmRequestForUsingAccountBook.cs:324` |  |  |
| `api/HisAccountBook/RequestToMe` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SessionInfo/frmSessionInfo.cs:847` |  |  |
| `api/HisAccountBook/Unapprove` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.SessionInfo/frmSessionInfo.cs:965` |  |  |
| `api/HisAcinInteractive/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ActiveIngredientAndConflict/HisRequestUriStore.cs:29` | `HIS_ACIN_INTERACTIVE_CREATE` | hằng chưa thấy dùng |
| `api/HisAcinInteractive/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportAcinInteractive/FormImportAcinInteractive.cs:571` |  |  |
| `api/HisActiveIngredient/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicineTypeAcin/frmHisMedicineTypeAcin.cs:434` | `MOSHIS_ACTIVE_INGREDIENT_CHANGE_LOCK` |  |
| `api/HisActiveIngredient/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisActiveIngredient/HisActiveIngredient/frmHisActiveIngredient.cs:840` | `MOSHIS_ACTIVE_INGREDIENT_CREATE` |  |
| `api/HisActiveIngredient/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportActiveIngredient/frmHisImportActiveIngredient.cs:445` |  |  |
| `api/HisActiveIngredient/Delete` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisActiveIngredient/HisActiveIngredient/frmHisActiveIngredient.cs:747` | `HIS_ACTIVE_INGREDIENT_DELETE` (+1) |  |
| `api/HisActiveIngredient/Get` | K+T | Mos | Get, GetRO | 15 | `HIS/Plugins/HIS.Desktop.Plugins.AntibioticRequest/Run/frmAntibioticRequest__GridAntibioticNewReg.cs:103` | `HIS_ACTIVE_GREDIENT_GET` (+2) |  |
| `api/HisActiveIngredient/TruncateAll` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisActiveIngredient/HisActiveIngredient/frmHisActiveIngredient.cs:1243` | `MOSHIS_ACTIVE_INGREDIENT_TRUNCATE_ALL` |  |
| `api/HisActiveIngredient/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisActiveIngredient/HisActiveIngredient/frmHisActiveIngredient.cs:851` | `MOSHIS_ACTIVE_INGREDIENT_UPDATE` |  |
| `api/HisAdr/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAdr/frmHisAdr.cs:1338` |  |  |
| `api/HisAdr/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAdrList/Run/frmHisAdrList.cs:503` |  |  |
| `api/HisAdr/GetView` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAdrList/Run/frmHisAdrList.cs:203` |  |  |
| `api/HisAdr/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAdr/frmHisAdr.cs:1343` |  |  |
| `api/HisAgeType/Get` | T | Mos | GetAsync | 2 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:554` |  |  |
| `api/HisAlert/Create` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisAlertByConfig/HisAlertByConfig/frmHisAlertByConfig.cs:97` | `MOS_HIS_ALERT_CREATE` |  |
| `api/HisAlert/Get` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAlert/HisAlert/frmHisAlert.cs:343` | `MOS_HIS_ALERT_GET` |  |
| `api/HisAlert/Receiver` | T | Mos | Post | 2 | `HIS/HIS.Desktop.LocalStorage.PubSub/AlertTypeForm/frmHisAlertMedicalSecurity.cs:74` |  |  |
| `api/HisAlert/Reject` | T | Mos | Post | 2 | `HIS/HIS.Desktop.LocalStorage.PubSub/AlertTypeForm/frmHisAlertMedicalSecurity.cs:95` |  |  |
| `api/HisAlertDepartment/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAlertDepartment/frmAlert.cs:1460` |  |  |
| `api/HisAlertDepartment/DeleteList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAlertDepartment/frmAlert.cs:1435` |  |  |
| `api/HisAlertDepartment/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAlertByConfig/HisAlertByConfig/frmHisAlertByConfig.cs:76` |  |  |
| `api/HisAlertDepartment/UpdateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAlertDepartment/frmAlert.cs:1452` |  |  |
| `api/HisAllergenic/Get` | K+T | Mos | Get, GetAsync | 7 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/AssignPrescription/frmAssignPrescription__Load.cs:57` | `HIS_ALLERGEIC_GET` |  |
| `api/HisAllergenic/GetView` | K+T | Mos | Get, GetAsync | 5 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl__Load.cs:935` | `HIS_ALLERGEIC_GETVIEW` |  |
| `api/HisAllergyCard/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AllergyCardCreate/UC_AllergyCardCreate.cs:1195` | `HIS_ALLERGY_CARD_CREATE` |  |
| `api/HisAllergyCard/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AllergyCard/UC_AllergyCard.cs:425` | `HIS_ALLERGY_CARD_DELETE` |  |
| `api/HisAllergyCard/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/Run/UCBedRoomPartial.cs:1803` |  |  |
| `api/HisAllergyCard/GetView` | K+T | Mos | Get, GetAsync | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom___Load.cs:1633` | `HIS_ALLERGY_CARD_GETVIEW` |  |
| `api/HisAllergyCard/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AllergyCardCreate/UC_AllergyCardCreate.cs:1185` | `HIS_ALLERGY_CARD_UPDATE` |  |
| `api/HisAncillaryServPaty/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AncillaryServicePaty/frmAncill/frmAncill.cs:703` |  |  |
| `api/HisAncillaryServPaty/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AncillaryServicePaty/frmAncill/frmAncill.cs:587` |  |  |
| `api/HisAncillaryServPaty/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AncillaryServicePaty/frmAncill/frmAncill.cs:768` |  |  |
| `api/HisAncillaryServPaty/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription.cs:1776` |  |  |
| `api/HisAncillaryServPaty/GetView` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AncillaryServicePaty/frmAncill/frmAncill.cs:235` |  |  |
| `api/HisAncillaryServPaty/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AncillaryServicePaty/frmAncill/frmAncill.cs:603` |  |  |
| `api/HisAntibioticMicrobi/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AntibioticRequest/Run/frmAntibioticRequest__GridAntibioticMicrobi.cs:78` |  |  |
| `api/HisAntibioticNewReg/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AntibioticRequest/Run/frmAntibioticRequest__GridAntibioticNewReg.cs:82` |  |  |
| `api/HisAntibioticOldReg/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AntibioticRequest/Run/frmAntibioticRequest__GridAntibioticOldReg.cs:77` |  |  |
| `api/HisAntibioticRequest/Approve` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AntibioticRequest/Run/frmAntibioticRequest.cs:763` |  |  |
| `api/HisAntibioticRequest/GetView` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__Save.cs:2012` |  |  |
| `api/HisAntibioticRequest/Request` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AntibioticRequest/Run/frmAntibioticRequest.cs:720` |  |  |
| `api/HisAnticipate/Update` | K+T | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AnticipateCreate/UCAnticipateCreate_Event.cs:604` | `HIS_ANTICIPATE_UPDATE` |  |
| `api/HisAnticipateMaty/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AnticipateCreateV2/UCAnticipateCreateV2__Print.cs:158` | `HIS_ANTICIPATE_MATY_GET` |  |
| `api/HisAnticipateMety/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AnticipateCreateV2/UCAnticipateCreateV2__Print.cs:119` | `HIS_ANTICIPATE_METY_GET` |  |
| `api/HisAntigenMety/CopyByMediStock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AntigenMety/UCAntigenMetyList.cs:1272` |  |  |
| `api/HisAntigenMety/CopyByMety` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.AntigenMety/UCAntigenMetyList.cs:1187` |  |  |
| `api/HisAntigenMety/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AntigenMety/UCAntigenMetyList.cs:744` | `HIS_ANTIGEN_METY_GET` |  |
| `api/HisAppointment/Cancel` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAppointmentList/frmProcess.cs:82` |  |  |
| `api/HisAppointment/GetViewByCode` | K | — | — | 5 | `HIS/Plugins/HIS.Desktop.Plugins.Register/RequestUriStore.cs:33` | `HIS_APPOINTMENT_GETV` | hằng chưa thấy dùng |
| `api/HisAppointment/Process` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAppointmentList/frmProcess.cs:86` |  |  |
| `api/HisAppointment/Undo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAppointmentList/UCHisAppointmentList.cs:646` |  |  |
| `api/HisAppointmentPeriod/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAppointmentPeriod/HisAppointmentPeriod/frmHisAppointmentPeriod.cs:1041` | `MOSHIS_APPOINTMENT_PERIOD_LOCK` |  |
| `api/HisAppointmentPeriod/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAppointmentPeriod/HisAppointmentPeriod/frmHisAppointmentPeriod.cs:517` | `MOSHIS_APPOINTMENT_PERIOD_CREATE` |  |
| `api/HisAppointmentPeriod/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAppointmentPeriod/HisAppointmentPeriod/frmHisAppointmentPeriod.cs:705` | `MOSHIS_APPOINTMENT_PERIOD_DELETE` |  |
| `api/HisAppointmentPeriod/Get` | K | Mos, Sda | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAppointmentPeriod/HisAppointmentPeriod/frmHisAppointmentPeriod.cs:261` | `MOSHIS_APPOINTMENT_PERIOD_GET` |  |
| `api/HisAppointmentPeriod/GetCountByDate` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.AppointmentInfo/fromAppointmentInfo.cs:161` |  |  |
| `api/HisAppointmentPeriod/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAppointmentPeriod/HisAppointmentPeriod/frmHisAppointmentPeriod.cs:531` | `MOSHIS_APPOINTMENT_PERIOD_UPDATE` |  |
| `api/HisAppointmentServ/Get` | T | Mos | Get, GetAsync | 5 | `HIS/Plugins/HIS.Desktop.Plugins.AppointmentService/frmAppointmentService__Load.cs:324` |  |  |
| `api/HisAppointmentServ/GetView` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintTreatmentFinish/PrintMps000010.cs:177` |  |  |
| `api/HisArea/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisArea/HisArea/frmHisArea.cs:1119` | `MOSHIS_AREA_CHANGE_LOCK` |  |
| `api/HisArea/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisArea/HisArea/frmHisArea.cs:802` | `MOSHIS_AREA_CREATE` |  |
| `api/HisArea/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisArea/HisArea/frmHisArea.cs:717` | `MOSHIS_AREA_DELETE` |  |
| `api/HisArea/Get` | K+T | Mos | Get, GetRO | 13 | `HIS/Plugins/HIS.Desktop.Plugins.HisDesk/HIS.Desktop.Plugins.HisDesk/HisDesk/frmHisDesk.cs:354` | `HIS_AREA_GET` (+1) |  |
| `api/HisArea/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisArea/HisArea/frmHisArea.cs:819` | `MOSHIS_AREA_UPDATE` |  |
| `api/HisAssessmentMember/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalAssessment/frmHisMedicalAssessment.cs:845` |  |  |
| `api/HisAtc/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAtc/HisAtc/frmHisAtc.cs:1128` | `MOSHIS_ATC_CHANGE_LOCK` |  |
| `api/HisAtc/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAtc/HisAtc/frmHisAtc.cs:796` | `MOSHIS_ATC_CREATE` |  |
| `api/HisAtc/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAtc/HisAtc/frmHisAtc.cs:711` | `MOSHIS_ATC_DELETE` |  |
| `api/HisAtc/Get` | K | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisAtc/HisAtc/frmHisAtc.cs:375` | `MOSHIS_ATC_GET` |  |
| `api/HisAtc/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAtc/HisAtc/frmHisAtc.cs:813` | `MOSHIS_ATC_UPDATE` |  |
| `api/HisAtcGroup/Changelock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAtcGroup/HisAtcGroup/frmHisAtcGroup.cs:693` |  |  |
| `api/HisAtcGroup/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAtcGroup/HisAtcGroup/frmHisAtcGroup.cs:489` |  |  |
| `api/HisAtcGroup/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAtcGroup/HisAtcGroup/frmHisAtcGroup.cs:761` |  |  |
| `api/HisAtcGroup/Get` | T | Mos | Get, GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAtcGroup/HisAtcGroup/frmHisAtcGroup.cs:250` |  |  |
| `api/HisAtcGroup/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisAtcGroup/HisAtcGroup/frmHisAtcGroup.cs:500` |  |  |
| `api/HisAwareness/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisAwareness/HisAwareness/frmHisAwareness.cs:1094` | `HIS_AWARENESS_CHANGE_LOCK` |  |
| `api/HisBaby/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InfantInformation/frmInfantInformation.cs:1188` |  |  |
| `api/HisBaby/Get` | T | Mos | Get | 5 | `HIS/Plugins/HIS.Desktop.Plugins.InfantInformation/frmInfantInformation.cs:1492` |  |  |
| `api/HisBank/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBank/HisBank/frmHisBank.cs:838` | `HIS_BANK_CHANGE_LOCK` |  |
| `api/HisBank/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBank/HisBank/frmHisBank.cs:456` | `HIS_BANK_CREATE` |  |
| `api/HisBank/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBank/HisBank/frmHisBank.cs:901` | `HIS_BANK_DELETE` |  |
| `api/HisBank/Get` | K+T | Mos | Get, GetAsync, GetRO | 10 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction.cs:269` | `HIS_BANK_GET` |  |
| `api/HisBank/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBank/HisBank/frmHisBank.cs:466` | `HIS_BANK_UPDATE` |  |
| `api/HisBankOauth/Create` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Library.BankHub/BankHubProcess.cs:93` |  |  |
| `api/HisBankOauth/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.BankHub/BankHubProcess.cs:27` |  |  |
| `api/HisBed/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBed/HisBed/frmHisBed.cs:1303` | `MOSHIS_BED_CHANGELOCK` |  |
| `api/HisBed/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBed/HisBed/frmHisBed.cs:978` | `MOSHIS_BED_CREATE` |  |
| `api/HisBed/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportBed/frmImportBed.cs:601` |  |  |
| `api/HisBed/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBed/HisBed/frmHisBed.cs:860` | `MOSHIS_BED_DELETE` |  |
| `api/HisBed/Get` | K+T | Mos | Get, GetRO | 6 | `HIS/Plugins/HIS.Desktop.Plugins.DashboardTreatmentBedRoom/frmDashboard.cs:454` | `HIS_BED_GET` (+1) |  |
| `api/HisBed/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBed/HisBed/frmHisBed.cs:994` | `MOSHIS_BED_UPDATE` |  |
| `api/HisBed/UpdateMap` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedMapping/UCBedMapping.cs:543` |  |  |
| `api/HisBedBsty/CopyByBed` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BedBsty/UC_BedBsty.cs:1274` |  |  |
| `api/HisBedBsty/CopyByBsty` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BedBsty/UC_BedBsty.cs:1355` |  |  |
| `api/HisBedBsty/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BedBsty/HisRequestUriStore.cs:29` | `HIS_BED_BSTY_CREATE` | hằng chưa thấy dùng |
| `api/HisBedBsty/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ImportHisBedBsty/frmImport.cs:609` |  |  |
| `api/HisBedBsty/Get` | K+T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ImportHisBedBsty/frmImport.cs:271` | `HIS_BED_BSTY_GET` |  |
| `api/HisBedLog/Get` | T | Mos | Get | 6 | `HIS/Plugins/HIS.Desktop.Plugins.AssignService/BedInfo/FormBedInfo.cs:206` |  |  |
| `api/HisBedLog/GetView` | K+T | Mos | Get | 59 | `HIS/Plugins/HIS.Desktop.Plugins.AggrExpMestPrintFilter/Run/PrintNow.cs:2459` | `HIS_BED_LOG_GETVIEW` |  |
| `api/HisBedLog/GetView4` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BedMapView/FormBedMapView.cs:227` |  |  |
| `api/HisBedLog/TakeBedsInUse` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed__GridInitCombo.cs:159` |  |  |
| `api/HisBedLog/UpdateShareCount` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BedHistory/FormBedHistory.cs:3757` |  |  |
| `api/HisBedRoom/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedRoomList/frmHisBedRoomList.cs:735` | `HIS_BED_ROOM_CHANGELOCK` |  |
| `api/HisBedRoom/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedRoomList/frmHisBedRoomList.cs:1160` | `HIS_BED_ROOM_CREATE` |  |
| `api/HisBedRoom/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportBedRoom/frmImportBedRoom.cs:500` |  |  |
| `api/HisBedRoom/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedRoomList/frmHisBedRoomList.cs:701` | `HIS_BED_ROOM_DELETE` |  |
| `api/HisBedRoom/Get` | T | Mos | Get | 5 | `HIS/Plugins/HIS.Desktop.Plugins.CallPatientDepartment/FormWaitingScreen.cs:343` |  |  |
| `api/HisBedRoom/GetView1` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.BedMapView/FormBedMapView.cs:107` |  |  |
| `api/HisBedRoom/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedRoomList/frmHisBedRoomList.cs:1171` | `HIS_BED_ROOM_UPDATE` |  |
| `api/HisBedServiceType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedServiceType/HisBedServiceType/frmHisBedServiceType.cs:723` | `MOSHIS_BED_SERVICE_TYPE_CHANGE_LOCK` |  |
| `api/HisBedServiceType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedServiceType/HisBedServiceType/frmHisBedServiceType.cs:909` | `MOSHIS_BED_SERVICE_TYPE_CREATE` |  |
| `api/HisBedServiceType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedServiceType/HisBedServiceType/frmHisBedServiceType.cs:806` | `MOSHIS_BED_SERVICE_TYPE_DELETE` |  |
| `api/HisBedServiceType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedServiceType/HisBedServiceType/frmHisBedServiceType.cs:922` | `MOSHIS_BED_SERVICE_TYPE_UPDATE` |  |
| `api/HisBedType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedType/HIS.Desktop.Plugins.HisBedType/HisBedType/frmHisBedType.cs:1093` | `MOSHIS_BED_TYPE_CHANGE_LOCK` |  |
| `api/HisBhytBlacklist/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBhytBlacklist/HIS.Desktop.Plugins.HisBhytBlacklist/HisBhytBlacklist/frmHisBhytBlacklist.cs:775` | `MOSHIS_BHYT_BLACKLIST_CREATE` |  |
| `api/HisBhytBlacklist/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBhytBlacklist/HIS.Desktop.Plugins.HisBhytBlacklist/HisBhytBlacklist/frmHisBhytBlacklist.cs:693` | `MOSHIS_BHYT_BLACKLIST_DELETE` |  |
| `api/HisBhytBlackList/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBhytBlacklist/HIS.Desktop.Plugins.HisBhytBlacklist/HisBhytBlacklist/frmHisBhytBlacklist.cs:1007` |  | khác hoa thường với `api/HisBhytBlacklist/Get` trong kho chung |
| `api/HisBhytBlacklist/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBhytBlacklist/HIS.Desktop.Plugins.HisBhytBlacklist/HisBhytBlacklist/frmHisBhytBlacklist.cs:786` | `MOSHIS_BHYT_BLACKLIST_UPDATE` |  |
| `api/HisBhytParam/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBHYTParam/HisRequestUriStores.cs:28` | `HisBHYTParam_Create` | hằng chưa thấy dùng |
| `api/HisBhytParam/Delete` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBHYTParam/HisRequestUriStores.cs:30` | `HisBHYTParam_Delete` | hằng chưa thấy dùng |
| `api/HisBhytParam/Get` | K | — | — | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisBHYTParam/HisRequestUriStores.cs:31` | `HisBHYTParam_Get` | hằng chưa thấy dùng |
| `api/HisBhytParam/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBHYTParam/HisRequestUriStores.cs:29` | `HisBHYTParam_Update` | hằng chưa thấy dùng |
| `api/HisBhytWhitelist/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBhytWhitelist/HIS.Desktop.Plugins.HisBhytWhitelist/HisBhytWhitelist/frmHisBhytWhitelist.cs:850` | `MOSHIS_BHYT_WHITELIST_CREATE` |  |
| `api/HisBhytWhitelist/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBhytWhitelist/HIS.Desktop.Plugins.HisBhytWhitelist/HisBhytWhitelist/frmHisBhytWhitelist.cs:760` | `MOSHIS_BHYT_WHITELIST_DELETE` |  |
| `api/HisBhytWhiteList/Get` | T | Mos | Get, GetAsync | 3 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:434` |  | khác hoa thường với `api/HisBhytWhitelist/Get` trong kho chung |
| `api/HisBhytWhitelist/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBhytWhitelist/HIS.Desktop.Plugins.HisBhytWhitelist/HisBhytWhitelist/frmHisBhytWhitelist.cs:864` | `MOSHIS_BHYT_WHITELIST_UPDATE` |  |
| `api/HisBid/GetView1` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractCreate/Run/FormHisMedicalContractCreate_Load.cs:185` |  |  |
| `api/HisBid/GetViewBySupplier` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ManuImpMestUpdate/frmManuImpMestUpdate__Plus_Control.cs:109` |  |  |
| `api/HisBid/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BidUpdate/frmBidUpdate.cs:3012` |  |  |
| `api/HisBidBloodType/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ImportBlood/UCImportBloodPlus.cs:790` |  |  |
| `api/HisBidForm/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBidForm/HisBidForm/frmHisBidForm.cs:1032` | `HisBidForm_CHANGE_LOCK` |  |
| `api/HisBidForm/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBidForm/HisBidForm/frmHisBidForm.cs:761` | `HisBidForm_CREATE` |  |
| `api/HisBidForm/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBidForm/HisBidForm/frmHisBidForm.cs:677` | `HisBidForm_DELETE` |  |
| `api/HisBidForm/Get` | K+T | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportBid/FormImportBid.cs:118` | `HisBidForm_GET` |  |
| `api/HisBidForm/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBidForm/HisBidForm/frmHisBidForm.cs:771` | `HisBidForm_UPDATE` |  |
| `api/HisBidMaterialType/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BidDetail/FormBidDetail.cs:1213` |  |  |
| `api/HisBidMaterialType/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractCreate/Run/FormHisMedicalContractCreate_Load.cs:1281` |  |  |
| `api/HisBidMaterialType/get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BidCreate/UCBidCreate_Event.cs:298` |  |  |
| `api/HisBidMatyAdjust/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BidRegulation/frmBidRegulation/frmBidRegulation.cs:893` |  |  |
| `api/HisBidMatyAdjust/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BidRegulation/frmBidRegulation/frmBidRegulation.cs:662` |  |  |
| `api/HisBidMatyAdjust/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.BidRegulation/frmBidRegulation/frmBidRegulation.cs:806` |  |  |
| `api/HisBidMatyAdjust/GetView` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BidRegulation/frmBidRegulation/frmBidRegulation.cs:491` |  |  |
| `api/HisBidMatyAdjust/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BidRegulation/frmBidRegulation/frmBidRegulation.cs:811` |  |  |
| `api/HisBidMedicineType/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BidDetail/FormBidDetail.cs:1110` |  |  |
| `api/HisBidMedicineType/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMedicalContractCreate/Run/FormHisMedicalContractCreate_Load.cs:1360` |  |  |
| `api/HisBidMedicineType/get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.BidCreate/UCBidCreate_Event.cs:282` |  |  |
| `api/HisBidMetyAdjust/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BidRegulation/frmBidRegulation/frmBidRegulation.cs:922` |  |  |
| `api/HisBidMetyAdjust/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BidRegulation/frmBidRegulation/frmBidRegulation.cs:634` |  |  |
| `api/HisBidMetyAdjust/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.BidRegulation/frmBidRegulation/frmBidRegulation.cs:841` |  |  |
| `api/HisBidMetyAdjust/GetView` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BidRegulation/frmBidRegulation/frmBidRegulation.cs:466` |  |  |
| `api/HisBidMetyAdjust/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BidRegulation/frmBidRegulation/frmBidRegulation.cs:846` |  |  |
| `api/HisBidType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBidType/HisBidType/frmHisBidType.cs:995` | `HisBidType_CHANGE_LOCK` |  |
| `api/HisBidType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBidType/HisBidType/frmHisBidType.cs:753` | `HisBidType_CREATE` |  |
| `api/HisBidType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBidType/HisBidType/frmHisBidType.cs:672` | `HisBidType_DELETE` |  |
| `api/HisBidType/Get` | K+T | Mos | Get, GetRO | 6 | `HIS/Plugins/HIS.Desktop.Plugins.BidCreate/UCBidCreate_Task.cs:132` | `HisBidType_GET` |  |
| `api/HisBidType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBidType/HisBidType/frmHisBidType.cs:763` | `HisBidType_UPDATE` |  |
| `api/HisBill/Update` | K | — | — | 7 | `HIS/Plugins/HIS.Desktop.Plugins.DepositServiceKiosk/RequestUriStore.cs:28` | `HIS_BILL_UPDATE` | hằng chưa thấy dùng |
| `api/HisBillFund/Get` | T | Mos | Get | 8 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction__Plus__Button.cs:944` |  |  |
| `api/HisBillFund/GetView` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill.cs:2879` |  |  |
| `api/HisBillGoods/Get` | T | Mos | Get | 13 | `HIS/Plugins/HIS.Desktop.Plugins.CreateTransReqQR/CreateTransReqQR/frmCreateTransReqQR.cs:395` |  |  |
| `api/HisBirthCertBook/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBirthCertBook/HisBirthCertBook/frmHisBirthCertBook.cs:1128` | `MOSHIS_BIRTH_CERT_BOOK_CHANGE_LOCK` |  |
| `api/HisBirthCertBook/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBirthCertBook/HisBirthCertBook/frmHisBirthCertBook.cs:810` | `MOSHIS_BIRTH_CERT_BOOK_CREATE` |  |
| `api/HisBirthCertBook/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBirthCertBook/HisBirthCertBook/frmHisBirthCertBook.cs:725` | `MOSHIS_BIRTH_CERT_BOOK_DELETE` |  |
| `api/HisBirthCertBook/Get` | K | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBirthCertBook/HisBirthCertBook/frmHisBirthCertBook.cs:385` | `MOSHIS_BIRTH_CERT_BOOK_GET` |  |
| `api/HisBirthCertBook/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.InfantInformation/Load/frmObstetricPatient___Load.cs:194` |  |  |
| `api/HisBirthCertBook/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBirthCertBook/HisBirthCertBook/frmHisBirthCertBook.cs:825` | `MOSHIS_BIRTH_CERT_BOOK_UPDATE` |  |
| `api/HisBlood/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BloodList/UCBloodList.cs:594` |  |  |
| `api/HisBlood/GetInStockBloodWithTypeTree` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.AnticipateCreateV2/UCAnticipateCreateV2.cs:535` |  |  |
| `api/HisBlood/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BloodList/frmBloodUpdate.cs:863` |  |  |
| `api/HisBloodAbo/Get` | K+T | Mos | Get, GetAsync | 11 | `HIS/Plugins/HIS.Desktop.Plugins.HisSereServPtttTemp/frmSereServPtttTemp.cs:360` | `HIS_BLOOD_ABO__GET` (+1) | khác hoa thường với `api/HisBloodABO/Get` trong kho chung |
| `api/HisBloodGiver/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.BloodList/frmBloodUpdate.cs:500` |  |  |
| `api/HisBloodGiver/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BloodList/frmBloodUpdate.cs:872` |  |  |
| `api/HisBloodGroup/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodGroup/HIS.Desktop.Plugins.HisBloodGroup/HisBloodGroup/frmHisBloodGroup.cs:363` | `MOSHIS_BLOOD_GROUP_CHANGE_LOCK` |  |
| `api/HisBloodGroup/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodGroup/HIS.Desktop.Plugins.HisBloodGroup/HisBloodGroup/frmHisBloodGroup.cs:838` | `MOSHIS_BLOOD_GROUP_CREATE` |  |
| `api/HisBloodGroup/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodGroup/HIS.Desktop.Plugins.HisBloodGroup/HisBloodGroup/frmHisBloodGroup.cs:759` | `MOSHIS_BLOOD_GROUP_DELETE` |  |
| `api/HisBloodGroup/Get` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodType/HIS.Desktop.Plugins.HisBloodType/HisBloodType/frmHisBloodType.cs:430` | `MOSHIS_BLOOD_GROUP_GET` |  |
| `api/HisBloodGroup/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodGroup/HIS.Desktop.Plugins.HisBloodGroup/HisBloodGroup/frmHisBloodGroup.cs:848` | `MOSHIS_BLOOD_GROUP_UPDATE` |  |
| `api/HisBloodPaty/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodPaty/HIS.Desktop.Plugins.HisBloodPaty/HisBloodPaty/frmHisBloodPaty.cs:312` | `MOSHIS_BLOOD_PATY_CHANGE_LOCK` |  |
| `api/HisBloodPaty/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodPaty/HIS.Desktop.Plugins.HisBloodPaty/HisBloodPaty/frmHisBloodPaty.cs:881` | `MOSHIS_BLOOD_PATY_CREATE` |  |
| `api/HisBloodPaty/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodPaty/HIS.Desktop.Plugins.HisBloodPaty/HisBloodPaty/frmHisBloodPaty.cs:802` | `MOSHIS_BLOOD_PATY_DELETE` |  |
| `api/HisBloodPaty/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExportBlood/frmExpMestBlood__Plus__Button.cs:75` |  |  |
| `api/HisBloodPaty/GetView` | K+T | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodPaty/HIS.Desktop.Plugins.HisBloodPaty/HisBloodPaty/frmHisBloodPaty.cs:932` | `MOSHIS_BLOOD_PATY_GETVIEW` |  |
| `api/HisBloodPaty/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodPaty/HIS.Desktop.Plugins.HisBloodPaty/HisBloodPaty/frmHisBloodPaty.cs:891` | `MOSHIS_BLOOD_PATY_UPDATE` |  |
| `api/HisBloodType/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportBloodType/FormImportBloodType.cs:869` |  |  |
| `api/HisBloodType/GetView1` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodType/HIS.Desktop.Plugins.HisBloodType/HisRequestUriStore.cs:34` | `MOSHIS_BLOOD_TYPE_GETVIEW1` | hằng chưa thấy dùng |
| `api/HisBloodVolume/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodVolume/frmBloodVolume.cs:526` | `HIS_BLOOD_VOLUME_CHANGELOCK` |  |
| `api/HisBloodVolume/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodVolume/frmBloodVolume.cs:136` | `HIS_BLOOD_VOLUME_CREATE` |  |
| `api/HisBloodVolume/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodVolume/frmBloodVolume.cs:592` | `HIS_BLOOD_VOLUME_DELETE` |  |
| `api/HisBloodVolume/Get` | K+T | Mos | Get, GetRO | 8 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodType/HIS.Desktop.Plugins.HisBloodType/HisBloodType/frmHisBloodType.cs:449` | `HIS_BLOOD_VOLUME_GET` |  |
| `api/HisBloodVolume/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodVolume/HisRequestUriStore.cs:28` | `HIS_BLOOD_VOLUME_GET_VIEW` | hằng chưa thấy dùng |
| `api/HisBloodVolume/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodVolume/frmBloodVolume.cs:146` | `HIS_BLOOD_VOLUME_UPDATE` |  |
| `api/HisBltyPreparations/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodTypePreparations/Run/frmHisBloodTypePreparations.cs:420` |  |  |
| `api/HisBltyPreparations/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodTypePreparations/Run/frmHisBloodTypePreparations.cs:332` |  |  |
| `api/HisBltyPreparations/Get` | T | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodTypePreparations/Run/frmHisBloodTypePreparations.cs:201` |  |  |
| `api/HisBltyPreparations/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodTypePreparations/Run/frmHisBloodTypePreparations.cs:428` |  |  |
| `api/HisBltyService/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBltyService/HisBltyService/frmHisBltyService.cs:539` | `HIS_BLTY_SERVICE_CREATE` |  |
| `api/HisBltyService/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBltyService/HisBltyService/frmHisBltyService.cs:935` | `HIS_BLTY_SERVICE_DELETE` |  |
| `api/HisBltyService/GetView` | K | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBltyService/HisBltyService/frmHisBltyService.cs:382` | `HIS_BLTY_SERVICE_GETVIEW` |  |
| `api/HisBltyService/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBltyService/HisBltyService/frmHisBltyService.cs:549` | `HIS_BLTY_SERVICE_UPDATE` |  |
| `api/HisBltyVolume/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodTypeVolume/Run/frmBloodTypeVolume.cs:670` |  |  |
| `api/HisBltyVolume/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodTypeVolume/Run/frmBloodTypeVolume.cs:764` |  |  |
| `api/HisBltyVolume/Get` | T | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodTypeVolume/Run/frmBloodTypeVolume.cs:170` |  |  |
| `api/HisBltyVolume/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBloodTypeVolume/Run/frmBloodTypeVolume.cs:678` |  |  |
| `api/HisBodyPart/Changelock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.BodyParts/HisBodyPart/frmHisBodyPart.cs:683` | `HisBodyPart_Changelock` |  |
| `api/HisBodyPart/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.BodyParts/HisBodyPart/frmHisBodyPart.cs:279` | `HisBodyPart_Create` |  |
| `api/HisBodyPart/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.BodyParts/HisBodyPart/frmHisBodyPart.cs:741` | `HisBodyPart_Delete` |  |
| `api/HisBodyPart/Get` | K+T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisService/UC_HisService.cs:968` | `HisBodyPart_Get` |  |
| `api/HisBodyPart/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.BodyParts/HisRequestUriStore.cs:30` | `HisBodyPart_GetView` | hằng chưa thấy dùng |
| `api/HisBodyPart/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.BodyParts/HisBodyPart/frmHisBodyPart.cs:293` | `HisBodyPart_Update` |  |
| `api/HisBornPosition/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBornPosition/frmHisBornPosition.cs:442` | `HIS_BORN_POSITION_CHANGELOCK` |  |
| `api/HisBornPosition/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBornPosition/frmHisBornPosition.cs:128` | `HIS_BORN_POSITION_CREATE` |  |
| `api/HisBornPosition/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBornPosition/frmHisBornPosition.cs:508` | `HIS_BORN_POSITION_DELETE` |  |
| `api/HisBornPosition/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBornPosition/HisRequestUriStore.cs:28` | `HIS_BORN_POSITION_GET_VIEW` | hằng chưa thấy dùng |
| `api/HisBornPosition/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBornPosition/frmHisBornPosition.cs:139` | `HIS_BORN_POSITION_UPDATE` |  |
| `api/HisBornResult/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBornResult/frmHisBornResult.cs:410` | `HIS_BORN_RESULT_CHANGELOCK` |  |
| `api/HisBornResult/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBornResult/frmHisBornResult.cs:126` | `HIS_BORN_RESULT_CREATE` |  |
| `api/HisBornResult/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBornResult/frmHisBornResult.cs:476` | `HIS_BORN_RESULT_DELETE` |  |
| `api/HisBornResult/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBornResult/HisRequestUriStore.cs:28` | `HIS_BORN_RESULT_GET_VIEW` | hằng chưa thấy dùng |
| `api/HisBornResult/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBornResult/frmHisBornResult.cs:137` | `HIS_BORN_RESULT_UPDATE` |  |
| `api/HisBranch/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBranch/HIS.Desktop.Plugins.HisBranch/HisBranch/frmHisBranch.cs:3017` | `MOSHIS_BRANCH_CHANGE_LOCK` |  |
| `api/HisBranch/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBranch/HIS.Desktop.Plugins.HisBranch/HisBranch/frmHisBranch.cs:1326` | `MOSHIS_BRANCH_CREATE` |  |
| `api/HisBranch/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisBranch/HIS.Desktop.Plugins.HisBranch/HisBranch/frmHisBranch.cs:1153` | `MOSHIS_BRANCH_DELETE` |  |
| `api/HisBranch/Update` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisBranch/HIS.Desktop.Plugins.HisBranch/HisBranch/frmHisBranch.cs:1336` | `MOSHIS_BRANCH_UPDATE` |  |
| `api/HisBranchTime/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBranchTime/HisRequestUriStoreBranch.cs:33` | `MOSHIS_BRANCH_TIME_CHANGELOCK` | hằng chưa thấy dùng |
| `api/HisBranchTime/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBranchTime/HisRequestUriStoreBranch.cs:28` | `MOSHIS_BRANCH_TIME_CREATE` | hằng chưa thấy dùng |
| `api/HisBranchTime/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBranchTime/HisBranchTime/frmHisBranchTime.cs:1336` |  |  |
| `api/HisBranchTime/Delete` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBranchTime/HisRequestUriStoreBranch.cs:29` | `MOSHIS_BRANCH_TIME_DELETE` | hằng chưa thấy dùng |
| `api/HisBranchTime/Get` | K+T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.Register/Run/UCRegister__Load.cs:1966` | `MOSHIS_BRANCH_TIME_GET` |  |
| `api/HisBranchTime/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBranchTime/HisRequestUriStoreBranch.cs:32` | `MOSHIS_BRANCH_TIME_GETVIEW` | hằng chưa thấy dùng |
| `api/HisBranchTime/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBranchTime/HisRequestUriStoreBranch.cs:30` | `MOSHIS_BRANCH_TIME_UPDATE` | hằng chưa thấy dùng |
| `api/HisBranchTime/UpdateList` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisBranchTime/HisBranchTime/frmHisBranchTime.cs:1222` |  | chỉ có trong dòng chú thích |
| `api/HisCacheMonitor/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCacheMonitor/HisCacheMonitor/frmHisCacheMonitor.cs:774` | `MOSHIS_CACHE_MONITOR_CHANGE_LOCK` |  |
| `api/HisCancelReason/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCancelReason/HisCancelReason/frmHisCancelReason.cs:823` |  |  |
| `api/HisCancelReason/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCancelReason/HisCancelReason/frmHisCancelReason.cs:509` |  |  |
| `api/HisCancelReason/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCancelReason/HisCancelReason/frmHisCancelReason.cs:890` |  |  |
| `api/HisCancelReason/Get` | T | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCancelReason/HisCancelReason/frmHisCancelReason.cs:217` |  |  |
| `api/HisCancelReason/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCancelReason/HisCancelReason/frmHisCancelReason.cs:519` |  |  |
| `api/HisCard/CreateByMSCode` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterV2/Register/ServiceRequestRegisterBehaviorBase__Check.cs:81` | `HIS_CARD__CREATE_BY_MSCODE` |  |
| `api/HisCard/CreateOrUpdate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PatientUpdateCard/frmPatientUpdateCard.cs:855` |  |  |
| `api/HisCard/Get` | K+T | Mos | Get | 24 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__Load.cs:1195` | `HIS_CARD_GET` |  |
| `api/HisCard/GetCardSdoByCode` | K+T | Mos | Get | 14 | `HIS/Plugins/HIS.Desktop.Plugins.PatientUpdate/frmPatientUpdate.cs:3324` | `HIS_CARD_GETVIEWBYSERVICECODE` |  |
| `api/HisCard/GetCardSdoByMsCode` | K | — | — | 1 | `UC/HIS.UC.UCPatientRaw/Base/RequestUriStore.cs:33` | `HIS_CARD_GETVIEWBYMSCODE` | hằng chưa thấy dùng |
| `api/HisCard/GetCardSdoByPhone` | T | Mos | Get | 1 | `UC/HIS.UC.AddressCombo/UCAddressCombo.cs:1210` |  |  |
| `api/HisCard/GetView` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisPatient/UCHisPatient.cs:391` |  |  |
| `api/HisCare/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.CareSlipList/HisRequestUriStore.cs:28` | `HIS_CARE_GETVIEW` | hằng chưa thấy dùng |
| `api/HisCare/UpdateWithDhst` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.CareCreate/frmHisCareCreate.cs:4323` |  |  |
| `api/HisCareDetail/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.CareCreate/frmHisCareCreate.cs:647` |  |  |
| `api/HisCareer/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCareer/HisCareer/frmHisCareer.cs:1240` | `MOSHIS_CAREER_CHANGE_LOCK` |  |
| `api/HisCareer/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCareer/HisCareer/frmHisCareer.cs:916` | `MOSHIS_CAREER_CREATE` |  |
| `api/HisCareer/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCareer/HisCareer/frmHisCareer.cs:834` | `MOSHIS_CAREER_DELETE` |  |
| `api/HisCareer/ImportList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportCareer/frmImportCareer.cs:570` |  |  |
| `api/HisCareer/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCareer/HisCareer/frmHisCareer.cs:926` | `MOSHIS_CAREER_UPDATE` |  |
| `api/HisCareerTitle/Changelock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.CareerTitle/HisCareerTitle/frmHisCareerTitle.cs:688` | `HisCareerTitle_Changelock` |  |
| `api/HisCareerTitle/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.CareerTitle/HisCareerTitle/frmHisCareerTitle.cs:281` | `HisCareerTitle_Create` |  |
| `api/HisCareerTitle/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.CareerTitle/HisCareerTitle/frmHisCareerTitle.cs:752` | `HisCareerTitle_Delete` |  |
| `api/HisCareerTitle/Get` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.CareerTitle/HisCareerTitle/frmHisCareerTitle.cs:369` | `HisCareerTitle_Get` |  |
| `api/HisCareerTitle/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.CareerTitle/HisRequestUriStore.cs:30` | `HisCareerTitle_GetView` | hằng chưa thấy dùng |
| `api/HisCareerTitle/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.CareerTitle/HisCareerTitle/frmHisCareerTitle.cs:297` | `HisCareerTitle_Update` |  |
| `api/HisCareLevel/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCareLevel/frmCareLevel.cs:981` | `MOSHIS_CARE_LEVEL_CREATE` |  |
| `api/HisCareLevel/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCareLevel/frmCareLevel.cs:1122` | `MOSHIS_CARE_LEVEL_DELETE` |  |
| `api/HisCareLevel/Get` | K | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCareLevel/frmCareLevel.cs:380` | `MOSHIS_CARE_LEVEL_GET` |  |
| `api/HisCareLevel/Lock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCareLevel/frmCareLevel.cs:1055` | `MOSHIS_CARE_LEVEL_LOCK` |  |
| `api/HisCareLevel/Unlock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCareLevel/frmCareLevel.cs:1090` | `MOSHIS_CARE_LEVEL_UNLOCK` |  |
| `api/HisCareLevel/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCareLevel/frmCareLevel.cs:1000` | `MOSHIS_CARE_LEVEL_UPDATE` |  |
| `api/HisCarerCard/CancelLost` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCard/frmHisCarerCard.cs:551` |  |  |
| `api/HisCarerCard/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCard/frmHisCarerCard.cs:327` |  |  |
| `api/HisCarerCard/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCardImport/frmHisCarerCardImport.cs:509` |  |  |
| `api/HisCarerCard/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCard/frmHisCarerCard.cs:236` |  |  |
| `api/HisCarerCard/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCard/frmHisCarerCard.cs:198` |  |  |
| `api/HisCarerCard/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCardBorrow/Popup/frmBorrow.cs:232` |  |  |
| `api/HisCarerCard/Lost` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCard/frmHisCarerCard.cs:516` |  |  |
| `api/HisCarerCard/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCard/frmHisCarerCard.cs:343` |  |  |
| `api/HisCarerCardBorrow/Borrow` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCardBorrow/Popup/frmBorrow.cs:358` |  |  |
| `api/HisCarerCardBorrow/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCardBorrow/Run/UCCarerCardBorrow.cs:456` |  |  |
| `api/HisCarerCardBorrow/GetView` | T | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCard/frmCarerCardBorrow.cs:61` |  |  |
| `api/HisCarerCardBorrow/GiveBack` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCardBorrow/Popup/frmGiveBack.cs:217` |  |  |
| `api/HisCarerCardBorrow/Lost` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCardBorrow/Popup/frmLost.cs:163` |  |  |
| `api/HisCarerCardBorrow/UnGiveBack` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCardBorrow/Run/UCCarerCardBorrow.cs:505` |  |  |
| `api/HisCarerCardBorrow/UnLost` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCarerCardBorrow/Run/UCCarerCardBorrow.cs:553` |  |  |
| `api/HisCareSum/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCareSum/HIS.Desktop.Plugins.HisCareSum/HisCareSum/frmHisCareSum.cs:455` | `MOSV_HIS_CARE_SUM_GET` |  |
| `api/HisCareTemp/Create` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.CareCreate/frmCareTemp.cs:144` |  |  |
| `api/HisCareTemp/Get` | T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.CareCreate/FrmCare/frmCareNew.cs:408` |  |  |
| `api/HisCareTemp/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCareTemp/FormCareTemp.cs:1386` |  |  |
| `api/HisCareTempDetail/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.CareCreate/FrmCare/frmCareNew.cs:1388` |  |  |
| `api/HisCareType/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.CareTypeList/CareTypeList/frmCareTypeList.cs:599` |  |  |
| `api/HisCaroAccountBook/ChangeLock` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCaroAccountBook/HisRequestUriStore.cs:32` | `HIS_CARO_ACCOUNT_BOOK_CHANGELOCK` | hằng chưa thấy dùng |
| `api/HisCaroAccountBook/CopyByAccountBook` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCaroAccountBook/Design/frmCaroAccountBook/frmCaroAccountBook.cs:1562` |  |  |
| `api/HisCaroAccountBook/CopyByCashierRoom` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCaroAccountBook/Design/frmCaroAccountBook/frmCaroAccountBook.cs:1481` |  |  |
| `api/HisCaroAccountBook/Create` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCaroAccountBook/HisRequestUriStore.cs:30` | `HIS_CARO_ACCOUNT_BOOK_CREATE` | hằng chưa thấy dùng |
| `api/HisCaroAccountBook/Delete` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCaroAccountBook/HisRequestUriStore.cs:29` | `HIS_CARO_ACCOUNT_BOOK_DELETE` | hằng chưa thấy dùng |
| `api/HisCaroAccountBook/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCaroAccountBook/HisRequestUriStore.cs:28` | `HIS_CARO_ACCOUNT_BOOK_GET_VIEW` | hằng chưa thấy dùng |
| `api/HisCaroAccountBook/Update` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCaroAccountBook/HisRequestUriStore.cs:31` | `HIS_CARO_ACCOUNT_BOOK_UPDATE` | hằng chưa thấy dùng |
| `api/HisCaroDepartment/Delete` | K | Mos | Post | 3 | `HIS/Plugins/HIS.UC.CashierRoomDepartment/UCCashierRoomDepartment.cs:675` | `HIS_CARO_DEPARTMENT_DELETE` |  |
| `api/HisCaroDepartment/DeleteList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.CashierRoomDepartment/UCCashierRoomDepartment.cs:780` |  |  |
| `api/HisCaroDepartment/Get` | K | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.CashierRoomDepartment/UCCashierRoomDepartment.cs:252` | `HIS_CARO_DEPARTMENT_GET` |  |
| `api/HisCashierAddConfig/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCashierAddConfig/HIS.Desktop.Plugins.HisCashierAddConfig/HisCashierAddConfig/frmHisCashierAddConfig.cs:1363` | `MOSHIS_CASHIER_ROOM_CHANGELOCK` |  |
| `api/HisCashierAddConfig/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCashierAddConfig/HIS.Desktop.Plugins.HisCashierAddConfig/HisCashierAddConfig/frmHisCashierAddConfig.cs:1045` | `MOSHIS_CASHIER_ROOM_CREATE` |  |
| `api/HisCashierAddConfig/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ImportHisCashierAddCfg/FormLoad/frmCashierAddCfg.cs:555` |  |  |
| `api/HisCashierAddConfig/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCashierAddConfig/HIS.Desktop.Plugins.HisCashierAddConfig/HisCashierAddConfig/frmHisCashierAddConfig.cs:967` | `MOSHIS_CASHIER_ROOM_DELETE` |  |
| `api/HisCashierAddConfig/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCashierAddConfig/HIS.Desktop.Plugins.HisCashierAddConfig/HisCashierAddConfig/frmHisCashierAddConfig.cs:878` | `MOSHIS_CASHIER_ROOM_GET` |  |
| `api/HisCashierAddConfig/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCashierAddConfig/HIS.Desktop.Plugins.HisCashierAddConfig/HisCashierAddConfig/frmHisCashierAddConfig.cs:467` | `MOSHIS_CASHIER_ROOM_GETVIEW` |  |
| `api/HisCashierAddConfig/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCashierAddConfig/HIS.Desktop.Plugins.HisCashierAddConfig/HisCashierAddConfig/frmHisCashierAddConfig.cs:1055` | `MOSHIS_CASHIER_ROOM_UPDATE` |  |
| `api/HisCashierRoom/ChangeLock` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisCashierRoom/HIS.Desktop.Plugins.HisCashierRoom/HisCashierRoom/frmHisCashierRoom.cs:1233` | `MOSHIS_CASHIER_ROOM_CHANGELOCK` |  |
| `api/HisCashierRoom/Create` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisCashierRoom/HIS.Desktop.Plugins.HisCashierRoom/HisCashierRoom/frmHisCashierRoom.cs:903` | `MOSHIS_CASHIER_ROOM_CREATE` |  |
| `api/HisCashierRoom/Delete` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisCashierRoom/HIS.Desktop.Plugins.HisCashierRoom/HisCashierRoom/frmHisCashierRoom.cs:812` | `MOSHIS_CASHIER_ROOM_DELETE` |  |
| `api/HisCashierRoom/Update` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisCashierRoom/HIS.Desktop.Plugins.HisCashierRoom/HisCashierRoom/frmHisCashierRoom.cs:914` | `MOSHIS_CASHIER_ROOM_UPDATE` |  |
| `api/HisCashout/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.CashCollect/UCCashCollect.cs:1105` |  |  |
| `api/HisConfig/ChangeLock` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisConfig/HisConfig/frmHisConfig.cs:1428` | `MOSHIS_CONFIG_CHANGE_LOCK` |  |
| `api/HisConfig/Create` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisConfig/HisConfig/frmHisConfig.cs:1070` | `MOSHIS_CONFIG_CREATE` |  |
| `api/HisConfig/Delete` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisConfig/HisConfig/frmHisConfig.cs:986` | `MOSHIS_CONFIG_DELETE` |  |
| `api/HisConfig/Get` | K+T | Mos | Get, GetRO | 13 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom___Load.cs:199` | `MOSHIS_CONFIG_GET` (+1) |  |
| `api/HisConfig/GetView` | K+T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisConfig/HisConfig/frmHisConfig.cs:1831` | `MOSHIS_CONFIG_GET_VIEW` |  |
| `api/HisConfig/Update` | K+T | Mos | Post | 5 | `HIS/Plugins/HIS.Desktop.Plugins.MonitorMediStockDataError/UCMonitorMediStockDataError.cs:386` | `MOSHIS_CONFIG_UPDATE` |  |
| `api/HisConfig/UpdateList` | K+T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportConfig/frmImportConfig.cs:513` | `MOSHIS_CONFIG_UPDATE_LIST` |  |
| `api/HisConsultationReg/GetView` | T | Mos | GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ConsultationRegList/UCConsultationRegList.cs:145` |  |  |
| `api/HisConsultationReg/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ConsultationRegList/UCConsultationRegList.cs:585` |  |  |
| `api/HisConsultResultType/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisServiceConsult/frmHisServiceConsult.cs:218` | `MOSHIS_HIS_CONSULT_RESULT_TYPE_GET` |  |
| `api/HisContact/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDeclaration/ContactDeclaration/frmContactDeclaration.cs:1697` |  |  |
| `api/HisContactPoint/AddContactInfo` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDeclaration/ContactDeclaration/frmContactDeclaration.cs:1469` |  |  |
| `api/HisContactPoint/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisContactPointList/UCHisContactPointList.cs:970` |  |  |
| `api/HisContactPoint/Get` | T | Mos | Get | 4 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDeclaration/ContactDeclaration/frmContactDeclaration.cs:1357` |  |  |
| `api/HisContactPoint/GetView` | K+T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDeclaration/ContactDeclaration/frmContactDeclaration.cs:1229` | `HIS_CONTACT_POINT_GETVIEW` |  |
| `api/HisContactPoint/Save` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDeclaration/ContactDeclaration/frmContactDeclaration.cs:1105` |  |  |
| `api/HisContactPoint/SetContactLevel` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDeclaration/ContactDeclaration/frmContactDeclaration.cs:762` |  |  |
| `api/HisContraindication/Changelock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisContraindication/HisContraindication/frmHisContraindication.cs:617` |  |  |
| `api/HisContraindication/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisContraindication/HisContraindication/frmHisContraindication.cs:747` |  |  |
| `api/HisContraindication/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisContraindication/HisContraindication/frmHisContraindication.cs:684` |  |  |
| `api/HisContraindication/Get` | T | Mos | Get, GetAsync, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl.cs:1123` |  |  |
| `api/HisContraindication/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisContraindication/HisContraindication/frmHisContraindication.cs:757` |  |  |
| `api/HisCoTreatment/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCoTreatmentCreate/HisCoTreatmentCreate/frmHisCoTreatmentCreate.cs:195` | `MOSHIS_CO_TREATMENT_CREATE` |  |
| `api/HisCoTreatment/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentLog/UCTreatmentProcessPartial.cs:843` |  |  |
| `api/HisCoTreatment/Finish` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCoTreatmentFinish/HisCoTreatmentFinish/frmHisCoTreatmentFinish.cs:241` | `MOSHIS_CO_TREATMENT_FINISH` |  |
| `api/HisCoTreatment/Get` | T | Mos | Get, GetAsync | 8 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed.cs:1293` |  |  |
| `api/HisCoTreatment/GetView` | T | Mos | Get, GetAsync, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.CoTreatmentList/UCCoTreatmentList.cs:227` |  |  |
| `api/HisCoTreatment/Receive` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCoTreatmentReceive/HisCoTreatmentReceive/frmHisCoTreatmentReceive.cs:196` | `MOSHIS_CO_TREATMENT_RECEIVE` |  |
| `api/HisCoTreatment/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentLog/Popup/CoTreatment/frmCoTreatment.cs:156` |  |  |
| `api/HisCurrency/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCurrency/HisCurrency/frmHisCurrency.cs:869` | `HIS_CURRENCY_CHANGE_LOCK` |  |
| `api/HisCurrency/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCurrency/HisCurrency/frmHisCurrency.cs:460` | `HIS_CURRENCY_CREATE` |  |
| `api/HisCurrency/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCurrency/HisCurrency/frmHisCurrency.cs:897` | `HIS_CURRENCY_DELETE` |  |
| `api/HisCurrency/Get` | K+T | Mos | Get, GetRO | 3 | `UC/HIS.UC.TransactionPayformGrid/UCTransactionPayformGrid.cs:170` | `HIS_CURRENCY_GET` |  |
| `api/HisCurrency/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCurrency/HisCurrency/frmHisCurrency.cs:470` | `HIS_CURRENCY_UPDATE` |  |
| `api/HisCustomerSource/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCustomerSource/HisCustomerSource/frmHisCustomerSource.cs:746` | `CustomerSource_CHANGELOCK` |  |
| `api/HisCustomerSource/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCustomerSource/HisCustomerSource/frmHisCustomerSource.cs:376` | `CustomerSource_Create` |  |
| `api/HisCustomerSource/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCustomerSource/HisCustomerSource/frmHisCustomerSource.cs:809` | `CustomerSource_DELETE` |  |
| `api/HisCustomerSource/Get` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCustomerSource/HisCustomerSource/frmHisCustomerSource.cs:337` | `CustomerSource_GET` |  |
| `api/HisCustomerSource/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCustomerSource/HisRequestUriStore.cs:30` | `CustomerSource_GETVIEW` | hằng chưa thấy dùng |
| `api/HisCustomerSource/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCustomerSource/HisCustomerSource/frmHisCustomerSource.cs:390` | `CustomerSource_UPDATE` |  |
| `api/HisCustomerSourceDt/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCustomerSourceDetail/HisCustomerSourceDetail/frmHisCustomerSourceDetail.cs:788` | `CustomerSource_CHANGELOCK` |  |
| `api/HisCustomerSourceDt/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCustomerSourceDetail/HisCustomerSourceDetail/frmHisCustomerSourceDetail.cs:377` | `CustomerSource_Create` |  |
| `api/HisCustomerSourceDt/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCustomerSourceDetail/HisCustomerSourceDetail/frmHisCustomerSourceDetail.cs:851` | `CustomerSource_DELETE` |  |
| `api/HisCustomerSourceDt/Get` | K | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisCustomerSource/HisCustomerSource/frmHisCustomerSource.Selection.CustomerSourceDetail.cs:28` | `CustomerSourceDetail_GET` (+1) |  |
| `api/HisCustomerSourceDt/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisCustomerSourceDetail/HisRequestUriStore.cs:29` | `CustomerSource_GETVIEW` | hằng chưa thấy dùng |
| `api/HisCustomerSourceDt/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisCustomerSourceDetail/HisCustomerSourceDetail/frmHisCustomerSourceDetail.cs:391` | `CustomerSource_UPDATE` |  |
| `api/HisDataStore/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDataStore/HIS.Desktop.Plugins.HisDataStore/HisDataStore/frmHisDataStore.cs:1333` | `MOSHIS_DATA_STORE_GROUP_CHANGE_LOCK` |  |
| `api/HisDataStore/Create` | K | Mos | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDataStore/HIS.Desktop.Plugins.HisDataStore/HisDataStore/frmHisDataStore.cs:953` | `MOSHIS_DATA_STORE_CREATE` |  |
| `api/HisDataStore/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDataStore/HIS.Desktop.Plugins.HisDataStore/HisDataStore/frmHisDataStore.cs:1482` | `MOSHIS_DATA_STORE_DELETE` |  |
| `api/HisDataStore/Get` | K+T | Mos | Get | 6 | `HIS/Plugins/HIS.Desktop.Plugins.HisDataStore/HIS.Desktop.Plugins.HisDataStore/HisDataStore/frmHisDataStore.cs:363` | `HIS_DATA_STORE_GET` |  |
| `api/HisDataStore/GetView1` | T | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.MedicalStoreV2/UCMedicalStoreV2.cs:525` |  | chỉ có trong dòng chú thích |
| `api/HisDataStore/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDataStore/HIS.Desktop.Plugins.HisDataStore/HisDataStore/frmHisDataStore.cs:969` | `MOSHIS_DATA_STORE_UPDATE` |  |
| `api/HisDeathCertBook/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisDeathCertBook/frmHisDeathCertBook.cs:688` |  |  |
| `api/HisDeathWithin/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDeathWithin/SdaEthnic/frmSdaEthnic.cs:1075` | `HisDeath_CHANGE_LOCK` |  |
| `api/HisDeathWithin/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDeathWithin/SdaEthnic/frmSdaEthnic.cs:794` | `HisDeath_CREATE` |  |
| `api/HisDeathWithin/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDeathWithin/SdaEthnic/frmSdaEthnic.cs:708` | `HisDeath_DELETE` |  |
| `api/HisDeathWithin/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDeathWithin/SdaEthnic/frmSdaEthnic.cs:806` | `HisDeath_UPDATE` |  |
| `api/HisDebate/GetView` | T | Mos | Get | 6 | `HIS/Plugins/HIS.Desktop.Plugins.Debate/Load/frmDebate___Load.cs:88` |  |  |
| `api/HisDebate/UpdateTelemedicineInfo` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Debate/frmDebate_RightClick.cs:129` |  |  |
| `api/HisDebateEkipUser/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DebateDiagnostic/UcDebateDetail/UcPttt.cs:1366` |  |  |
| `api/HisDebateEkipUser/GetView` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Debate/frmDebate_Print.cs:642` |  |  |
| `api/HisDebateInviteUser/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DebateDiagnostic/FormDebateDiagnostic.cs:1227` |  |  |
| `api/HisDebateInviteUser/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DebateDiagnostic/FormDebateDiagnostic.cs:2966` |  |  |
| `api/HisDebateReason/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDebateReason/HisDebateReason/frmHisDebateReason.Process.cs:187` | `MOS_HIS_DEBATE_REASON_CHANGELOCK` |  |
| `api/HisDebateReason/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDebateReason/HisDebateReason/frmHisDebateReason.Process.cs:61` | `MOS_HIS_DEBATE_REASON_CREATE` |  |
| `api/HisDebateReason/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDebateReason/HisDebateReason/frmHisDebateReason.Process.cs:155` | `MOS_HIS_DEBATE_REASON_DELETE` |  |
| `api/HisDebateReason/Get` | K | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisDebateReason/HisDebateReason/frmHisDebateReason.GridControl.cs:89` | `MOS_HIS_DEBATE_REASON_GET` |  |
| `api/HisDebateReason/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisDebateReason/HisRequestUriStore.cs:32` | `MOS_HIS_DEBATE_REASON_GETVIEW` | hằng chưa thấy dùng |
| `api/HisDebateReason/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDebateReason/HisDebateReason/frmHisDebateReason.Process.cs:71` | `MOS_HIS_DEBATE_REASON_UPDATE` |  |
| `api/HisDebateTemp/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDebateTemp/HisDebateTemp/frmHisDebateTemp.cs:308` | `HisDebateTemp_ChangeLock` |  |
| `api/HisDebateTemp/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDebateTemp/HisDebateTemp/frmHisDebateTemp.cs:735` | `HisDebateTemp_Create` |  |
| `api/HisDebateTemp/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDebateTemp/HisDebateTemp/frmHisDebateTemp.cs:384` | `HisDebateTemp_Delete` |  |
| `api/HisDebateTemp/Get` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDebateTemp/HisDebateTemp/frmHisDebateTemp.cs:509` | `HisDebateTemp_Get` |  |
| `api/HisDebateTemp/GetView` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisDebateTemp/HisRequestUriStore.cs:32` | `HisDebateTemp_GetView` | hằng chưa thấy dùng |
| `api/HisDebateTemp/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDebateTemp/HisDebateTemp/frmHisDebateTemp.cs:757` | `HisDebateTemp_Update` |  |
| `api/HisDebateType/Get` | T | Mos | Get | 1 | `UC/HIS.UC.FormType/Config/HisFormTypeConfig.cs:1195` |  |  |
| `api/HisDebtGoods/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.DebtManager/Run/UCDebtManager.cs:1102` |  |  |
| `api/HisDepaPatientType/CreateList` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MaterialTypeCreate/MaterialTypeCreate/frmMaterialTypeCreate.cs:1675` |  |  |
| `api/HisDepaPatientType/DeleteList` | T | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.MaterialTypeCreate/MaterialTypeCreate/frmMaterialTypeCreate.cs:1696` |  |  |
| `api/HisDepaPatientType/Get` | K+T | Mos | Get | 12 | `HIS/Plugins/HIS.Desktop.Plugins.Bordereau/frmBordereau.cs:569` | `HIS_DEPA_PATIENT_TYPE__GET` |  |
| `api/HisDepartment/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisDepartment/HIS.Desktop.Plugins.HisDepartment/HisDepartment/frmHisDepartment.cs:1810` |  |  |
| `api/HisDepartment/Create` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisDepartment/HIS.Desktop.Plugins.HisDepartment/HisDepartment/frmHisDepartment.cs:1306` | `MOSHIS_DEPARTMENT_CREATE` |  |
| `api/HisDepartment/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.ImportDepartment/frmImportDepartment.cs:224` |  |  |
| `api/HisDepartment/Delete` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisDepartment/HIS.Desktop.Plugins.HisDepartment/HisDepartment/frmHisDepartment.cs:1223` | `MOSHIS_DEPARTMENT_DELETE` |  |
| `api/HisDepartment/GetView` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction__Plus__Button.cs:2095` |  |  |
| `api/HisDepartment/GetView1` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.Hospitalize/Hospitalize/FormHospitalize.cs:313` |  |  |
| `api/HisDepartment/Update` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisDepartment/HIS.Desktop.Plugins.HisDepartment/HisDepartment/frmHisDepartment.cs:1320` | `MOSHIS_DEPARTMENT_UPDATE` |  |
| `api/HisDepartmentExpeMaty/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.DepartmentExpeMaty/DepartmentExpeMaty/frmDepartmentExpeMaty.cs:681` | `CustomerSource_CHANGELOCK` |  |
| `api/HisDepartmentExpeMaty/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.DepartmentExpeMaty/DepartmentExpeMaty/frmDepartmentExpeMaty.cs:306` | `CustomerSource_Create` |  |
| `api/HisDepartmentExpeMaty/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.DepartmentExpeMaty/DepartmentExpeMaty/frmDepartmentExpeMaty.cs:744` | `CustomerSource_DELETE` |  |
| `api/HisDepartmentExpeMaty/Get` | K | — | — | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DepartmentExpeMaty/HisRequestUriStore.cs:28` | `CustomerSource_GET` | hằng chưa thấy dùng |
| `api/HisDepartmentExpeMaty/GetView` | K+T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestViewDetail/ExpMestViewDetail/frmExpMestViewDetail.cs:1089` | `CustomerSource_GETVIEW` |  |
| `api/HisDepartmentExpeMaty/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.DepartmentExpeMaty/DepartmentExpeMaty/frmDepartmentExpeMaty.cs:320` | `CustomerSource_UPDATE` |  |
| `api/HisDepartmentTran/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentLog/UCTreatmentProcessPartial.cs:1141` |  |  |
| `api/HisDepartmentTran/GetLastByTreatmentId` | K+T | Mos | Get, GetAsync | 24 | `HIS/Plugins/HIS.Desktop.Plugins.AdjustmentTransaction/AdjustmentTransactions/frmAdjustmentTransaction__Plus__Button.cs:695` | `HIS_DEPARTMENT_TRAN_GETVIEW` |  |
| `api/HisDepartMentTran/GetView` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestSaleTransactionList/frmExpMestSaleTransactionList__Plus_Print.cs:1531` |  | khác hoa thường với `api/HisDepartmentTran/GetView` trong kho chung |
| `api/HisDepartmentTran/Hospitalize` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Hospitalize/Hospitalize/FormHospitalize.cs:651` |  |  |
| `api/HisDeposit/Cancel` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionDepositCancel/frmTransactionDepositCancel.cs:163` |  |  |
| `api/HisDepositReason/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDepositReason/HisDepositReason/frmHisDepositReason.cs:1154` | `HisDepositReason_CHANGE_LOCK` |  |
| `api/HisDepositReason/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDepositReason/HisDepositReason/frmHisDepositReason.cs:826` | `HisDepositReason_CREATE` |  |
| `api/HisDepositReason/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDepositReason/HisDepositReason/frmHisDepositReason.cs:743` | `HisDepositReason_DELETE` |  |
| `api/HisDepositReason/Get` | K+T | Mos | Get, GetRO | 6 | `HIS/Plugins/HIS.Desktop.Plugins.RequestDeposit/Form_RequestDeposit.cs:176` | `HisDepositReason_GET` |  |
| `api/HisDepositReason/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDepositReason/HisDepositReason/frmHisDepositReason.cs:836` | `HisDepositReason_UPDATE` |  |
| `api/HisDepositReq/Create` | K | Mos | Post | 6 | `HIS/Plugins/HIS.Desktop.Plugins.DepositReq/UC_DepositReq.cs:292` | `HIS_DEPOSIT_REQ_CREATE` |  |
| `api/HisDepositReq/Delete` | K | Mos | Post | 6 | `HIS/Plugins/HIS.Desktop.Plugins.RequestDeposit/Form_RequestDeposit.cs:448` | `HIS_DEPOSIT_REQ_DELETE` |  |
| `api/HisDepositReq/GetView` | K | Mos | Get, GetRO | 17 | `HIS/Plugins/HIS.Desktop.Plugins.DepositReq/UC_DepositReq.cs:249` | `HIS_DEPOSIT_REQ_GETVIEW` |  |
| `api/HisDepositReq/Update` | K | Mos | Post | 6 | `HIS/Plugins/HIS.Desktop.Plugins.DepositReq/UC_DepositReq.cs:343` | `HIS_DEPOSIT_REQ_UPDATE` |  |
| `api/HisDesk/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDesk/HIS.Desktop.Plugins.HisDesk/HisDesk/frmHisDesk.cs:1248` | `MOSHIS_CASHIER_ROOM_CHANGELOCK` |  |
| `api/HisDesk/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDesk/HIS.Desktop.Plugins.HisDesk/HisDesk/frmHisDesk.cs:921` | `MOSHIS_CASHIER_ROOM_CREATE` |  |
| `api/HisDesk/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDesk/HIS.Desktop.Plugins.HisDesk/HisDesk/frmHisDesk.cs:837` | `MOSHIS_CASHIER_ROOM_DELETE` |  |
| `api/HisDesk/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDesk/HIS.Desktop.Plugins.HisDesk/HisDesk/frmHisDesk.cs:748` | `MOSHIS_CASHIER_ROOM_GET` |  |
| `api/HisDesk/GetView` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDesk/HIS.Desktop.Plugins.HisDesk/HisDesk/frmHisDesk.cs:444` | `MOSHIS_CASHIER_ROOM_GETVIEW` |  |
| `api/HisDesk/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDesk/HIS.Desktop.Plugins.HisDesk/HisDesk/frmHisDesk.cs:952` | `MOSHIS_CASHIER_ROOM_UPDATE` |  |
| `api/HisDHST/Get` | T | Mos | Get, GetAsync | 19 | `HIS/Plugins/HIS.Desktop.Plugins.AssignBed/AssignBed/frmAssignBed.cs:2200` |  | khác hoa thường với `api/HisDhst/Get` trong kho chung |
| `api/HisDhst/GetLastByPatient` | T | Mos | GetAsync | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/ExamServiceReqExecuteControl__Load.cs:1219` |  |  |
| `api/HisDhst/GetView` | K+T | Mos | Get, GetRO | 14 | `HIS/Plugins/HIS.Desktop.Plugins.EnterKskInfomantionVer2/Run/frmEnterKskInfomantionVer2___PrintMPS.cs:215` | `MOSHIS_DHST_GETVIEW` |  |
| `api/HisDiet/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDiet/frmHisDiet.cs:917` | `MOSHIS_DIET_CREATE` |  |
| `api/HisDiet/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDiet/frmHisDiet.cs:1058` | `MOSHIS_DIET_DELETE` |  |
| `api/HisDiet/Get` | K+T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.TrackingCreate/frmChonCheDoAn.cs:81` | `MOSHIS_DIET_GET` |  |
| `api/HisDiet/Lock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDiet/frmHisDiet.cs:991` | `MOSHIS_DIET_LOCK` |  |
| `api/HisDiet/Unlock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDiet/frmHisDiet.cs:1026` | `MOSHIS_DIET_UNLOCK` |  |
| `api/HisDiet/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDiet/frmHisDiet.cs:936` | `MOSHIS_DIET_UPDATE` |  |
| `api/HisDiimServiceType/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisDiimServiceType/HIS.Desktop.Plugins.HisDiimServiceType/HisDiimServiceType/frmHisDiimServiceType.cs:1003` |  |  |
| `api/HisDiimServiceType/Create` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDiimServiceType/HIS.Desktop.Plugins.HisDiimServiceType/HisDiimServiceType/frmHisDiimServiceType.cs:587` | `MOSV_HIS_DIIM_SERVICE_TYPE_CREATE` |  |
| `api/HisDiimServiceType/Delete` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDiimServiceType/HIS.Desktop.Plugins.HisDiimServiceType/HisDiimServiceType/frmHisDiimServiceType.cs:1071` | `MOSV_HIS_DIIM_SERVICE_TYPE_DELETE` |  |
| `api/HisDiimServiceType/Update` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDiimServiceType/HIS.Desktop.Plugins.HisDiimServiceType/HisDiimServiceType/frmHisDiimServiceType.cs:600` | `MOSV_HIS_DIIM_SERVICE_TYPE_UPDATE` |  |
| `api/HisDiimType/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintBordereau/MpsBehavior/Mps000279/Mps000279Behavior.cs:129` |  |  |
| `api/HisDiseaseDetail/GetView` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.KskInfomantionOfficials/frmKskInfomantionOfficials.OfficialsDesign.cs:412` | `MOS_V_HIS_DISEASE_DETAIL_GET` |  |
| `api/HisDiseaseDetailResult/Get` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.KskInfomantionOfficials/frmKskInfomantionOfficials.OfficialsDesign.cs:381` | `MOS_HIS_DISEASE_DETAIL_RESULT_GET` |  |
| `api/HisDiseaseRelation/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDiseaseRelation/HisDiseaseRelation/frmHisDiseaseRelation.cs:1095` | `MOSHIS_DISEASE_RELASION_CHANGE_LOCK` |  |
| `api/HisDiseaseRelation/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDiseaseRelation/HisDiseaseRelation/frmHisDiseaseRelation.cs:800` | `MOSHIS_DISEASE_RELASION_CREATE` |  |
| `api/HisDiseaseRelation/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDiseaseRelation/HisDiseaseRelation/frmHisDiseaseRelation.cs:719` | `MOSHIS_DISEASE_RELASION_DELETE` |  |
| `api/HisDiseaseRelation/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDiseaseRelation/HisDiseaseRelation/frmHisDiseaseRelation.cs:810` | `MOSHIS_DISEASE_RELASION_UPDATE` |  |
| `api/HisDiseaseType/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.EnterKskInfomantionVer2/Run/frmEnterKskInfomantionVer2___OverEighteen.cs:411` |  |  |
| `api/HisDispense/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DispenseMedicine/frmDispenseMedicine.cs:243` |  |  |
| `api/HisDispense/PackingCreate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PackingMaterial/frmPackingMaterial.cs:1299` |  |  |
| `api/HisDispense/PackingUpdate` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.PackingMaterial/frmPackingMaterial.cs:1316` |  |  |
| `api/HisDispense/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DispenseMedicine/frmDispenseMedicine.cs:268` |  |  |
| `api/HisDispenseType/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisDispenseList/UCHisDispenseList.cs:370` |  |  |
| `api/HisDocHoldType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDocHoldType/HisDocHoldType/FormHisDocHoldType.cs:612` | `MOSHIS_DOC_HOLD_TYPE_ChangeLock` |  |
| `api/HisDocHoldType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDocHoldType/HisDocHoldType/FormHisDocHoldType.cs:260` | `MOSHIS_DOC_HOLD_TYPE_CREATE` |  |
| `api/HisDocHoldType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDocHoldType/HisDocHoldType/FormHisDocHoldType.cs:666` | `MOSHIS_DOC_HOLD_TYPE_DELETE` |  |
| `api/HisDocHoldType/Get` | K+T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HoldReturnList/UCHoldReturnList.cs:186` | `MOSHIS_DOC_HOLD_TYPE_GET` |  |
| `api/HisDocHoldType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDocHoldType/HisDocHoldType/FormHisDocHoldType.cs:275` | `MOSHIS_DOC_HOLD_TYPE_UPDATE` |  |
| `api/HisDocumentBook/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDocumentBook/HisDocumentBook/frmHisDocumentBook.cs:1156` | `HIS_DOCUMENT_BOOK_CHANGE_LOCK` |  |
| `api/HisDocumentBook/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDocumentBook/HisDocumentBook/frmHisDocumentBook.cs:718` | `HIS_DOCUMENT_BOOK_CREATE` |  |
| `api/HisDocumentBook/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDocumentBook/HisDocumentBook/frmHisDocumentBook.cs:1219` | `HIS_DOCUMENT_BOOK_DELETE` |  |
| `api/HisDocumentBook/GetView` | K+T | Mos | Get, GetRO | 5 | `HIS/Plugins/HIS.Desktop.Plugins.Library.TreatmentEndTypeExt/SickLeave/frmSickLeave__Load.cs:438` | `HIS_DOCUMENT_BOOK_GETVIEW` |  |
| `api/HisDocumentBook/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDocumentBook/HisDocumentBook/frmHisDocumentBook.cs:728` | `HIS_DOCUMENT_BOOK_UPDATE` |  |
| `api/HisDosageForm/ChangeLock` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisDosageForm/HisDosageForm/frmHisDosageForm.cs:710` |  |  |
| `api/HisDosageForm/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisDosageForm/HisDosageForm/frmHisDosageForm.cs:503` |  |  |
| `api/HisDosageForm/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisDosageForm/HisDosageForm/frmHisDosageForm.cs:782` |  |  |
| `api/HisDosageForm/Get` | T | Mos | Get, GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisDosageForm/HisDosageForm/frmHisDosageForm.cs:252` |  |  |
| `api/HisDosageForm/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisDosageForm/HisDosageForm/frmHisDosageForm.cs:515` |  |  |
| `api/HisDrugIntervention/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DrugInterventionInfo/frmDrugInterventionInfo.cs:94` |  |  |
| `api/HisDrugUseAnalysis/Create` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DrugUsageAnalysisDetail/frmDrugUsageAnalysisDetail.cs:224` |  |  |
| `api/HisDrugUseAnalysis/Get` | T | Mos | Get | 3 | `HIS/Plugins/HIS.Desktop.Plugins.DrugUsageAnalysisDetail/frmDrugUsageAnalysisDetail.cs:140` |  |  |
| `api/HisDrugUseAnalysis/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.DrugUsageAnalysisDetail/frmDrugUsageAnalysisDetail.cs:220` |  |  |
| `api/HisEcdsDiseaseCase/Create` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InfectiousDiseaseReport/MainForm/frmInfectiousDiseaseReport__Push.cs:235` | `HIS_ECDS_CREATE` |  |
| `api/HisEcdsDiseaseCase/Get` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InfectiousDiseaseReport/HisRequestUriStore.cs:13` | `HIS_ECDS_GET` | hằng chưa thấy dùng |
| `api/HisEcdsDiseaseCase/GetFull` | K | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InfectiousDiseaseReport/MainForm/frmInfectiousDiseaseReport__Push.cs:376` | `HIS_ECDS_GET_FULL` |  |
| `api/HisEcdsDiseaseCase/GetView` | K | Mos | Get | 5 | `HIS/Plugins/HIS.Desktop.Plugins.InfectiousDiseaseReport/MainForm/frmInfectiousDiseaseReport__FillData.cs:117` | `HIS_ECDS_GET_VIEW` |  |
| `api/HisEcdsDiseaseCase/Update` | K | ? | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InfectiousDiseaseReport/MainForm/frmInfectiousDiseaseReport__Push.cs:234` | `HIS_ECDS_UPDATE` |  |
| `api/HisEcdsDiseaseCase/UpdatePushResultList` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.InfectiousDiseaseSyncList/MainForm/UCInfectiousDiseaseSyncList__Process.cs:673` | `HIS_ECDS_UPDATE_PUSH_RESULT` |  |
| `api/HisEinvoiceType/Get` | K+T | Mos | Get, GetRO | 3 | `HIS/Plugins/HIS.Desktop.Plugins.HisAccountBookListImport/HisAccountBookListImport/frmHisAccountBookListImport.cs:268` | `HIS_EINVOICE_TYPE_GET` |  |
| `api/HisEinvoiceType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEinvoiceType/HisEinvoiceType/frmHisEinvoiceType.cs:473` | `HIS_EINVOICE_TYPE_UPDATE` |  |
| `api/HisEkipPlanUser/GetView` | T | Mos | Get | 9 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalSurgery/UCApprovalSurgery__Load.cs:554` |  |  |
| `api/HisEkipTemp/ChangeLock` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EkipTemp/HisRequestUriStore.cs:32` | `MOSHIS_EKIP_TEMP_GROUP_CHANGE_LOCK` | hằng chưa thấy dùng |
| `api/HisEkipTemp/Create` | K+T | Mos | Post | 7 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalSurgery/EkipTemp/frmEkipTemp.cs:87` | `MOSHIS_EKIP_TEMP_CREATE` |  |
| `api/HisEkipTemp/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EkipTemp/EkipTempForm/EkipTempForm.cs:853` | `MOSHIS_EKIP_TEMP_DELETE` |  |
| `api/HisEkipTemp/Get` | K+T | Mos | Get, GetAsync, GetRO | 10 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalSurgery/UCApprovalSurgery__LoadCombo.cs:140` | `MOSHIS_EKIP_TEMP_GET` |  |
| `api/HisEkipTemp/Update` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EkipTemp/frmEdit/frmEditEkipTemp.cs:528` | `MOSHIS_EKIP_TEMP_UPDATE` |  |
| `api/HisEkipTempUser/Get` | T | Mos | Get | 9 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalSurgery/UCApprovalSurgery__Load.cs:355` |  |  |
| `api/HisEkipTempUser/GetView` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EkipTemp/EkipTempForm/EkipTempForm.cs:814` |  |  |
| `api/HisEkipUser/Get` | T | Mos | Get | 9 | `HIS/Plugins/HIS.Desktop.Plugins.ExpXml4210ObOtherBHYT/UCExportXml.cs:1318` |  |  |
| `api/HisEmergency/GetView` | K | — | — | 1 | `UC/HIS.UC.FormType/RequestUriStore.cs:414` | `HIS_EMERGENCY_GETVIEW` | hằng chưa thấy dùng |
| `api/HisEmotionlessMethod/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmotionlessMethod/HisEmotionlessMethod/frmHisEmotionlessMethod.cs:1155` | `MOSHIS_EMOTIONLESS_METHOD_CHANGE_LOCK` |  |
| `api/HisEmotionlessMethod/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmotionlessMethod/HisEmotionlessMethod/frmHisEmotionlessMethod.cs:830` | `MOSHIS_EMOTIONLESS_METHOD_CREATE` |  |
| `api/HisEmotionlessMethod/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmotionlessMethod/HisEmotionlessMethod/frmHisEmotionlessMethod.cs:748` | `MOSHIS_EMOTIONLESS_METHOD_DELETE` |  |
| `api/HisEmotionLessMethod/Get` | T | Mos | GetAsync | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/frmClsInfo__Combo.cs:346` |  | khác hoa thường với `api/HisEmotionlessMethod/Get` trong kho chung |
| `api/HisEmotionlessMethod/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmotionlessMethod/HisEmotionlessMethod/frmHisEmotionlessMethod.cs:840` | `MOSHIS_EMOTIONLESS_METHOD_UPDATE` |  |
| `api/HisEmotionLessResult/Get` | T | Mos | GetAsync | 2 | `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/frmClsInfo__Combo.cs:393` |  |  |
| `api/HisEmotionlessResult/Get` | T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisSereServPtttTemp/frmSereServPtttTemp.cs:374` |  |  |
| `api/HisEmployee/ChangeLock` | K | Mos | Post | 5 | `HIS/Plugins/HIS.Desktop.Plugins.EmpUser/frmEmpUser.cs:2867` | `HIS_EMPLOYEE_CHANGELOCK` |  |
| `api/HisEmployee/Create` | K | Mos | Post | 4 | `HIS/Plugins/HIS.Desktop.Plugins.EmpUser/frmEmpUser.cs:588` | `HIS_EMPLOYEE_CREATE` |  |
| `api/HisEmployee/CreateList` | T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisImportEmpUser/HisImportEmpUser/frmHisImportEmpUser.cs:979` |  |  |
| `api/HisEmployee/Delete` | K | Mos | Post | 3 | `HIS/Plugins/HIS.Desktop.Plugins.Employee/frmEmployee.cs:896` | `HIS_EMPLOYEE_DELETE` |  |
| `api/HisEmployee/Get` | K+T | Mos | Get, GetAsync, GetRO | 40 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:834` | `HIS_EMPLOYEE_GET` |  |
| `api/HisEmployee/GetView` | K+T | Mos | Get, GetAsync | 13 | `HIS/Plugins/HIS.Desktop.Plugins.AssignService/FormEkipUser.cs:149` | `HIS_EMPLOYEE_GETVIEW` (+1) |  |
| `api/HisEmployee/Update` | K | Mos | Post | 5 | `HIS/Plugins/HIS.Desktop.Plugins.EmpUser/frmEmpUser.cs:600` | `HIS_EMPLOYEE_UPDATE` |  |
| `api/HisEmployeeSchedule/CheckSchedule` | T | Mos | Post | 1 | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:569` |  |  |
| `api/HisEmployeeSchedule/CreateList` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmployeeSchedule/HisEmployeeSchedule/HisEmployeeSchedule.cs:638` |  |  |
| `api/HisEmployeeSchedule/Delete` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmployeeSchedule/HisEmployeeSchedule/HisEmployeeSchedule.cs:912` |  |  |
| `api/HisEmployeeSchedule/Get` | T | Mos | Get, GetRO | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmployeeSchedule/HisEmployeeSchedule/HisEmployeeSchedule.cs:407` |  |  |
| `api/HisEmployeeSchedule/Update` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmployeeSchedule/HisEmployeeSchedule/HisEmployeeSchedule.cs:670` |  |  |
| `api/HisEmrCoverConfig/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrCoverConfig/HisEmrCoverConfig/frmHisEmrCoverConfig.cs:1058` | `HIS_EMR_COVER_CONFIG_CHANGELOCK` |  |
| `api/HisEmrCoverConfig/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrCoverConfig/HisEmrCoverConfig/frmHisEmrCoverConfig.cs:466` | `HIS_EMR_COVER_CONFIG_CREATE` |  |
| `api/HisEmrCoverConfig/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrCoverConfig/HisEmrCoverConfig/frmHisEmrCoverConfig.cs:1132` | `HIS_EMR_COVER_CONFIG_DELETE` |  |
| `api/HisEmrCoverConfig/Get` | K+T | Mos | Get | 2 | `HIS/Plugins/HIS.Desktop.Plugins.TrackingCreate/frmTrackingCreateNew.cs:4277` | `HIS_EMR_COVER_CONFIG_GET` |  |
| `api/HisEmrCoverConfig/GetView` | K | Mos | Get, GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrCoverConfig/HisEmrCoverConfig/frmHisEmrCoverConfig.cs:190` | `HIS_EMR_COVER_CONFIG_GETVIEW` |  |
| `api/HisEmrCoverConfig/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrCoverConfig/HisEmrCoverConfig/frmHisEmrCoverConfig.cs:478` | `HIS_EMR_COVER_CONFIG_UPDATE` |  |
| `api/HisEmrCoverType/ChangeActive` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.FormMedicalRecord/FromConfig/frmConfigHide.cs:179` |  |  |
| `api/HisEmrCoverType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrCoverType/frmHisEmrCoverType.cs:676` | `MOSHIS_EMRCOVER_TYPE_CHANGELOCK` |  |
| `api/HisEmrCoverType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrCoverType/frmHisEmrCoverType.cs:415` | `MOSHIS_EMRCOVER_TYPE_CREATE` |  |
| `api/HisEmrCoverType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrCoverType/frmHisEmrCoverType.cs:743` | `MOSHIS_EMRCOVER_TYPE_DELETE` |  |
| `api/HisEmrCoverType/Get` | K | Mos | GetRO | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrCoverType/frmHisEmrCoverType.cs:224` | `MOSHIS_EMRCOVER_TYPE_GET` |  |
| `api/HisEmrCoverType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrCoverType/frmHisEmrCoverType.cs:428` | `MOSHIS_EMRCOVER_TYPE_UPDATE` |  |
| `api/HisEmrForm/ChangeActive` | T | Mos | Post | 1 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrFormList/HisEmrFormList/frmHisEmrFormList.cs:318` |  |  |
| `api/HisEmrForm/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrForm/frmHisEmrForm.cs:332` | `MOSHIS_EMR_FORM_CHANGELOCK` |  |
| `api/HisEmrForm/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrForm/frmHisEmrForm.cs:733` | `MOSHIS_EMR_FORM_CREATE` |  |
| `api/HisEmrForm/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrForm/frmHisEmrForm.cs:398` | `MOSHIS_EMR_FORM_DELETE` |  |
| `api/HisEmrForm/Get` | K+T | Mos | Get, GetRO | 4 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrFormList/HisEmrFormList/frmHisEmrFormList.cs:124` | `MOSHIS_EMR_FORM_GET` |  |
| `api/HisEmrForm/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEmrForm/frmHisEmrForm.cs:746` | `MOSHIS_EMR_FORM_UPDATE` |  |
| `api/HisEndoServiceType/ChangeLock` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEndoServiceType/HisEndoServiceType/frmHisEndoServiceType.cs:722` | `MOSHIS_EDO_CHANGE_LOCK` |  |
| `api/HisEndoServiceType/Create` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEndoServiceType/HisEndoServiceType/frmHisEndoServiceType.cs:908` | `MOSHIS_EDO_CREATE` |  |
| `api/HisEndoServiceType/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEndoServiceType/HisEndoServiceType/frmHisEndoServiceType.cs:805` | `MOSHIS_EDO_DELETE` |  |
| `api/HisEndoServiceType/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.HisEndoServiceType/HisEndoServiceType/frmHisEndoServiceType.cs:921` | `MOSHIS_EDO_UPDATE` |  |
| `api/HisEpxMest/Get` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionList/frmTransactionList__Plus__Print.cs:4029` |  |  |
| `api/HisEpxMestMaterial/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionList/frmTransactionList__Plus__Print.cs:4041` |  |  |
| `api/HisEpxMestMedicine/GetView` | T | Mos | Get | 1 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionList/frmTransactionList__Plus__Print.cs:4037` |  |  |
| `api/HisEquipmentSet/ChangeLock` | K | — | — | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EquipmentSet/HisRequestUriStore.cs:32` | `MOSHIS_EQUIPMENT_SET_GROUP_CHANGE_LOCK` | hằng chưa thấy dùng |
| `api/HisEquipmentSet/Create` | K+T | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EquipmentSet/frmEdit/frmEquipmentSet.cs:360` | `MOSHIS_EQUIPMENT_SET_CREATE` |  |
| `api/HisEquipmentSet/Delete` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EquipmentSet/EquipmentSetForm/EquipmentSetForm.cs:798` | `MOSHIS_EQUIPMENT_SET_DELETE` |  |
| `api/HisEquipmentSet/Get` | K+T | Mos | Get, GetAsync, GetRO | 7 | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:894` | `MOSHIS_EQUIPMENT_SET_GET` |  |
| `api/HisEquipmentSet/Update` | K | Mos | Post | 2 | `HIS/Plugins/HIS.Desktop.Plugins.EquipmentSet/frmEdit/frmEquipmentSet.cs:324` | `MOSHIS_EQUIPMENT_SET_UPDATE` |  |
