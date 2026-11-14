# Phụ lục ma trận tham chiếu API — phần 7/7

> Phạm vi: 97 URI, từ `api/SdaProvince/GetView` đến `api/VvaVoiceCommand/Update` · Nguồn: toàn bộ tệp mã nguồn trong repo · Mức xác minh: Sinh tự động từ nguồn ngày 29/10/2026; chỉ tính tệp được biên dịch

Đây là phụ lục dữ liệu của [15-api-call-matrix.md](15-api-call-matrix.md). Ý nghĩa các cột, cách tra và cách sinh lại xem ở file đó. Sắp theo URI, không phân biệt hoa thường.

## Danh sách

| URI | Danh mục | Chuỗi | Hằng | Cache | Kiểu cache | Số module | Module (số chỗ) |
|---|---|---|---|---|---|---|---|
| `api/SdaProvince/GetView` | chung | 3 | 0 | 163 | `CommuneADO`, `V_SDA_PROVINCE` | 24 | ImportBlood (15), HIS.UC.AddressCombo (14), LisSampleUpdate (12), Register (12), ExpMestSaleCreate (10), HIS.UC.PlusInfo (10), BloodList (9), HisBranch (9), HisMediOrg (9), ContactDeclaration (8), CreatePatientList (8), ExpMestSaleCreateV2 (7), LocalCacheManager (7), MchTreatmentExamService (7), PatientUpdate (5), HIS.Desktop.LocalStorage.BackendData (4), PatientInfo (4), RegisterExamKiosk (4), HIS.Desktop (3), InfantInformation (3), RegisterV2 (3), HIS.UC.UCPatientRaw (1), HisImportPatient (1), InfectiousDiseaseReport (1) |
| `api/SdaProvince/GetViewZip` | riêng | 1 | 0 | 107 | `V_SDA_PROVINCE` | 23 | HIS.UC.AddressCombo (10), HIS.UC.PlusInfo (10), Register (10), HisBranch (9), HisMediOrg (9), CreatePatientList (8), MchTreatmentExamService (7), PatientUpdate (5), ContactDeclaration (4), ImportBlood (4), PatientInfo (4), RegisterExamKiosk (4), BloodList (3), HIS.Desktop.LocalStorage.BackendData (3), InfantInformation (3), LisSampleUpdate (3), RegisterV2 (3), ExpMestSaleCreate (2), HIS.Desktop (2), LocalCacheManager (2), HIS.UC.UCPatientRaw (1), HisImportPatient (1), InfectiousDiseaseReport (1) |
| `api/sdaProvince/Update` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaProvince (1) |
| `api/sdaReligion/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SDA.Desktop.Plugins.SdaReligion (2) |
| `api/sdaReligion/Create` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaReligion (1) |
| `api/sdaReligion/Delete` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaReligion (1) |
| `api/SdaReligion/Get` | suy từ cache | 0 | 0 | 3 | `SDA_RELIGION` | 1 | PatientUpdate (3) |
| `api/sdaReligion/Get` | riêng | 0 | 3 | 0 | — | 1 | SDA.Desktop.Plugins.SdaReligion (3) |
| `api/sdaReligion/Update` | riêng | 0 | 1 | 0 | — | 1 | SDA.Desktop.Plugins.SdaReligion (1) |
| `api/SdaSql/Get` | riêng | 1 | 0 | 0 | — | 1 | SDA.Desktop.Plugins.SdaExecuteSql (1) |
| `api/SdaSqlParam/Get` | riêng | 1 | 0 | 0 | — | 1 | SDA.Desktop.Plugins.SdaExecuteSql (1) |
| `api/SdaTranslate/ChangeLock` | riêng | 0 | 2 | 0 | — | 1 | SdaTranslate (2) |
| `api/SdaTranslate/Create` | riêng | 0 | 1 | 0 | — | 1 | SdaTranslate (1) |
| `api/SdaTranslate/Delete` | riêng | 0 | 1 | 0 | — | 1 | SdaTranslate (1) |
| `api/SdaTranslate/Get` | chung | 0 | 3 | 2 | `SDA_TRANSLATE` | 3 | HIS.Desktop.LocalStorage.BackendData (2), SdaTranslate (2), HIS.Desktop (1) |
| `api/SdaTranslate/Update` | riêng | 0 | 1 | 0 | — | 1 | SdaTranslate (1) |
| `api/services/hddtws` | riêng | 0 | 8 | 0 | — | 1 | Library.ElectronicBill (8) |
| `api/SqlExecute/Run` | riêng | 3 | 0 | 0 | — | 1 | SDA.Desktop.Plugins.SdaExecuteSql (3) |
| `api/statistic/FinanceReport` | riêng | 1 | 0 | 0 | — | 1 | Dashboard (1) |
| `api/System/GetDataReferencesByRefId` | riêng | 0 | 1 | 0 | — | 1 | Library.ElectronicBill (1) |
| `api/TheBranch/Get` | riêng | 1 | 1 | 0 | — | 2 | HIS.UC.FormType (1), Inventec.UC.Login (1) |
| `api/Timer/Sync` | chung | 1 | 16 | 0 | — | 13 | HIS.Desktop (3), ExamServiceReqExecute (2), ServiceExecute (2), AssignPrescriptionKidney (1), AssignPrescriptionPK (1), BedRoomWithIn (1), ConnectionTest (1), HIS.UC.ExamServiceAdd (1), HIS.UC.Hospitalize (1), InsuranceExpertise (1), Library.PrintTreatmentFinish (1), ReturnMicrobiologicalResults (1), ServiceReqResultView (1) |
| `api/Token/CreateToken` | riêng | 0 | 1 | 0 | — | 1 | Library.EmrToolkitImport (1) |
| `api/Token/GetCredentialTracking` | chung | 0 | 1 | 0 | — | 1 | Inventec.Desktop.Plugins.TrackingUser (1) |
| `api/Token/RemoveOtherSession` | riêng | 1 | 0 | 0 | — | 1 | HIS.Desktop (1) |
| `api/token/take` | riêng | 2 | 2 | 0 | — | 3 | HisImportXmlAdjust (2), BhxhApiSend (1), XMLViewer130 (1) |
| `api/Token/UpdateWorkInfo` | chung | 0 | 3 | 0 | — | 3 | ChooseRoom (1), HIS.Desktop (1), HIS.Desktop.ModuleExt (1) |
| `api/Token/UpdateWorkplace` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/Token/UpdateWorkPlaceList` | chung | 0 | 1 | 0 | — | 1 | HIS.Desktop (1) |
| `api/TosConnector/ConnectTerminal` | chung | 0 | 0 | 0 | — | 0 | — |
| `api/tt78/business` | riêng | 0 | 2 | 0 | — | 1 | Inventec.Common.ElectronicBillMoit (2) |
| `api/tt78/hoadon` | riêng | 0 | 1 | 0 | — | 1 | Inventec.Common.ElectronicBillMoit (1) |
| `api/TytDeath/Create` | riêng | 0 | 1 | 0 | — | 1 | TYT.Desktop.Plugins.TytDeathCreate (1) |
| `api/TytDeath/Delete` | riêng | 1 | 1 | 0 | — | 2 | TYT.Desktop.Plugins.TytDeath (1), TYT.Desktop.Plugins.TytDeathCreate (1) |
| `api/TytDeath/Get` | riêng | 2 | 1 | 0 | — | 3 | HisPatient (1), TYT.Desktop.Plugins.TytDeath (1), TYT.Desktop.Plugins.TytDeathCreate (1) |
| `api/TytDeath/Update` | riêng | 0 | 1 | 0 | — | 1 | TYT.Desktop.Plugins.TytDeathCreate (1) |
| `api/TytFetusAbortion/Create` | riêng | 1 | 0 | 0 | — | 1 | TYTFetusAbortion (1) |
| `api/TytFetusAbortion/Delete` | riêng | 2 | 0 | 0 | — | 2 | TYTFetusAbortion (1), TYTFetusAbortionList (1) |
| `api/TytFetusAbortion/Get` | riêng | 4 | 0 | 0 | — | 3 | TYTFetusAbortion (2), HisPatient (1), TYTFetusAbortionList (1) |
| `api/TytFetusAbortion/Update` | riêng | 1 | 0 | 0 | — | 1 | TYTFetusAbortion (1) |
| `api/TytFetusBorn/Create` | riêng | 2 | 0 | 0 | — | 2 | TYT.Desktop.Plugins.TYTFetusBorn (1), TYTFetusBorn (1) |
| `api/TytFetusBorn/Delete` | riêng | 3 | 0 | 0 | — | 3 | TYT.Desktop.Plugins.TYTFetusBorn (1), TYT.Desktop.Plugins.TYTFetusBornList (1), TYTFetusBornList (1) |
| `api/TytFetusBorn/Get` | riêng | 4 | 0 | 0 | — | 4 | HisPatient (1), TYT.Desktop.Plugins.TYTFetusBorn (1), TYT.Desktop.Plugins.TYTFetusBornList (1), TYTFetusBornList (1) |
| `api/TytFetusBorn/Update` | riêng | 2 | 0 | 0 | — | 2 | TYT.Desktop.Plugins.TYTFetusBorn (1), TYTFetusBorn (1) |
| `api/TytFetusExam/Create` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTFetusExam (1) |
| `api/TytFetusExam/Delete` | riêng | 2 | 0 | 0 | — | 2 | TYT.Desktop.Plugins.TYTFetusExam (1), TYT.Desktop.Plugins.TYTFetusExamList (1) |
| `api/TytFetusExam/Get` | riêng | 3 | 0 | 0 | — | 3 | HisPatient (1), TYT.Desktop.Plugins.TYTFetusExam (1), TYT.Desktop.Plugins.TYTFetusExamList (1) |
| `api/TytFetusExam/Update` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTFetusExam (1) |
| `api/TytGdsk/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTGDSK (2) |
| `api/TytGdsk/Create` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTGDSK (1) |
| `api/TytGdsk/Delete` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTGDSK (1) |
| `api/TytGdsk/Get` | riêng | 2 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTGDSK (2) |
| `api/TytGdsk/Update` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTGDSK (1) |
| `api/TytHiv/Create` | riêng | 0 | 1 | 0 | — | 1 | TYT.Desktop.Plugins.TytHivCreate (1) |
| `api/TytHiv/Delete` | riêng | 1 | 1 | 0 | — | 2 | TYT.Desktop.Plugins.TytHiv (1), TYT.Desktop.Plugins.TytHivCreate (1) |
| `api/TYTHiv/Get` | riêng | 1 | 0 | 0 | — | 1 | HisPatient (1) |
| `api/TytHiv/Get` | riêng | 1 | 1 | 0 | — | 2 | TYT.Desktop.Plugins.TytHiv (1), TYT.Desktop.Plugins.TytHivCreate (1) |
| `api/TytHiv/Update` | riêng | 0 | 1 | 0 | — | 1 | TYT.Desktop.Plugins.TytHivCreate (1) |
| `api/TytKhh/ChangeLock` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTKhh (1) |
| `api/TytKhh/Create` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTKhh (1) |
| `api/TytKhh/Delete` | riêng | 2 | 0 | 0 | — | 2 | TYT.Desktop.Plugins.TYTKhh (1), TYT.Desktop.Plugins.TYTKhhList (1) |
| `api/TytKhh/Get` | riêng | 3 | 0 | 0 | — | 3 | HisPatient (1), TYT.Desktop.Plugins.TYTKhh (1), TYT.Desktop.Plugins.TYTKhhList (1) |
| `api/TytKhh/Update` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTKhh (1) |
| `api/TytMalaria/Create` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTMalaria (1) |
| `api/TytMalaria/Delete` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTMalariaList (1) |
| `api/TytMalaria/Get` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTMalariaList (1) |
| `api/TytMalaria/Update` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTMalaria (1) |
| `api/TytNerves/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | TYTNerves (2) |
| `api/TytNerves/Create` | riêng | 1 | 0 | 0 | — | 1 | TYTNerves (1) |
| `api/TytNerves/Delete` | riêng | 3 | 0 | 0 | — | 2 | TYTNerves (2), TYTNervesList (1) |
| `api/TYTNerves/Get` | riêng | 1 | 0 | 0 | — | 1 | HisPatient (1) |
| `api/TytNerves/Get` | riêng | 4 | 0 | 0 | — | 2 | TYTNerves (3), TYTNervesList (1) |
| `api/TytNerves/Update` | riêng | 1 | 0 | 0 | — | 1 | TYTNerves (1) |
| `api/TytTuberculosis/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTTuberculosis (2) |
| `api/TYTTuberculosis/Create` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTTuberculosis (1) |
| `api/TYTTuberculosis/Delete` | riêng | 5 | 0 | 0 | — | 4 | TYT.Desktop.Plugins.TYTTuberculosis (2), HisPrepareApprove (1), TYT.Desktop.Plugins.TYTTreatment (1), TYT.Desktop.Plugins.TYTTuberculosisList (1) |
| `api/TYTTuberculosis/Get` | riêng | 1 | 0 | 0 | — | 1 | HisPatient (1) |
| `api/TytTuberculosis/Get` | riêng | 3 | 0 | 0 | — | 2 | TYT.Desktop.Plugins.TYTTuberculosis (2), TYT.Desktop.Plugins.TYTTuberculosisList (1) |
| `api/TYTTuberculosis/Update` | riêng | 2 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTTuberculosis (2) |
| `api/TytUninfectIcd/Get` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTTreatment (1) |
| `api/TytUninfectIcdGroup/Get` | riêng | 1 | 0 | 0 | — | 1 | TYT.Desktop.Plugins.TYTTreatment (1) |
| `api/upload/audio` | riêng | 1 | 0 | 0 | — | 1 | Inventec.VoiceCommand (1) |
| `api/UserSchedulerJob/ChangeLock` | riêng | 2 | 0 | 0 | — | 1 | SchedulerJob (2) |
| `api/UserSchedulerJob/Get` | riêng | 1 | 0 | 0 | — | 1 | SchedulerJob (1) |
| `api/UserSchedulerJob/Run` | riêng | 1 | 0 | 0 | — | 1 | SchedulerJob (1) |
| `api/v1/auth` | riêng | 1 | 0 | 0 | — | 1 | Library.ConnectWhoCnd (1) |
| `api/v1/citizens` | riêng | 3 | 0 | 0 | — | 1 | Library.TwoIDStorageIntegration (3) |
| `api/v1/files` | riêng | 4 | 0 | 0 | — | 1 | Library.TwoIDStorageIntegration (4) |
| `api/v1/gui` | riêng | 0 | 0 | 0 | — | 0 | — |
| `api/v1/import` | riêng | 1 | 0 | 0 | — | 1 | Library.ConnectWhoCnd (1) |
| `api/VvaCommandType/Get` | riêng | 1 | 0 | 0 | — | 1 | VVA.Desktop.Plugins.VvaVoiceCommand (1) |
| `api/VvaVoiceCommand/Create` | riêng | 0 | 1 | 0 | — | 1 | VVA.Desktop.Plugins.VvaVoiceCommand (1) |
| `api/VvaVoiceCommand/Delete` | riêng | 0 | 1 | 0 | — | 1 | VVA.Desktop.Plugins.VvaVoiceCommand (1) |
| `api/VvaVoiceCommand/Get` | riêng | 1 | 2 | 0 | — | 2 | VVA.Desktop.Plugins.VvaVoiceCommand (2), HIS.Desktop.Utility (1) |
| `api/VvaVoiceCommand/Lock` | riêng | 0 | 1 | 0 | — | 1 | VVA.Desktop.Plugins.VvaVoiceCommand (1) |
| `api/VvaVoiceCommand/Unlock` | riêng | 0 | 1 | 0 | — | 1 | VVA.Desktop.Plugins.VvaVoiceCommand (1) |
| `api/VvaVoiceCommand/Update` | riêng | 0 | 1 | 0 | — | 1 | VVA.Desktop.Plugins.VvaVoiceCommand (1) |
