# Vòng đời một chỉ định dịch vụ (HIS_SERVICE_REQ + HIS_SERE_SERV) theo mã nguồn

Ngày lần theo: 14/11/2026. Nguồn: `D:\linksoft\code` (không dùng `D:\inventec`).

Viết tắt đường dẫn:
- `MOS/...` = `backend\mos\MOS.MANAGER\...`
- `API/...` = `backend\mos\MOS.API\Controllers\...`
- `DAO/...` = `backend\mos\MOS.DAO\...`
- `EF/...` = `backend\mos\MOS.EFMODEL\DataModels\...`
- `FE/<Tên>/...` = `frontend\hisnguonmo\HIS\Plugins\HIS.Desktop.Plugins.<Tên>\...`
- `URI` = `frontend\hisnguonmo\HIS\HIS.Desktop.ApiConsumer\HisRequestUriStore.cs`

Đường dẫn API theo quy ước Web API: `api/<Controller bỏ hậu tố>/<ActionName>` (ví dụ lớp `HisTestServiceReqController` → `api/HisTestServiceReq/...`). Các hằng URI ở phía máy trạm xác nhận quy ước này (ví dụ `URI:336` `"api/HisServiceReq/Start"` ứng với `API/HisServiceReqController.cs:341`).

Phạm vi: đi theo một chỉ định CLS/khám/PTTT/giường điển hình. Đơn thuốc, suất ăn, máu chỉ ghi khi chúng đụng vào cùng hàm trạng thái.

Tài liệu cũ `doi-chieu-code/buoc-01-03.md` và `buoc-13-15.md` ghi số dòng theo cây `D:\inventec`; số dòng trong file này là của `D:\linksoft\code` nên có thể lệch so với hai file đó.

---

## 0. Hằng số trạng thái y lệnh

Đọc bằng reflection từ `frontend\lib\MOS\IMSys.DbConfig.HIS_RS.dll` (không có mã nguồn của DLL này):

| Hằng | Giá trị | Nghĩa dùng trong báo cáo |
|---|---|---|
| `HIS_SERVICE_REQ_STT.ID__CXL` | 1 | Chưa xử lý |
| `HIS_SERVICE_REQ_STT.ID__DXL` | 2 | Đang xử lý |
| `HIS_SERVICE_REQ_STT.ID__HT` | 3 | Hoàn thành |
| `COMMON.IS_ACTIVE__TRUE` / `__FALSE` | 1 / 0 | dùng cho khóa viện phí `HIS_TREATMENT.IS_ACTIVE` |

Chỉ có ba trạng thái này; không thấy hằng trạng thái "đã hủy". Hủy y lệnh được thể hiện bằng `IS_DELETE` hoặc `IS_NO_EXECUTE` (mục 4).

Cột của `HIS_SERE_SERV` dùng trong báo cáo (`EF/HIS_SERE_SERV.cs`): `IS_ACTIVE` :48, `IS_DELETE` :49, `PATIENT_TYPE_ID` :53, `PRIMARY_PATIENT_TYPE_ID` :54, `HEIN_APPROVAL_ID` :58, `AMOUNT` :60, `PRICE` :61, `IS_EXPEND` :74, `IS_NO_EXECUTE` :76, các cột `VIR_*` :141-152 và :180-181, `IS_ACCEPTING_NO_EXECUTE` :159, `IS_CONFIRM_NO_EXCUTE` :169.

---

## Chặng 1. Tạo chỉ định

### 1.1 Chỉ định dịch vụ (đường chính)

| Thành phần | Nội dung | Dẫn chứng |
|---|---|---|
| Màn hình | AssignService, hằng `HIS_SERVICE_REQ__ASSIGN_SERVICE = "api/HisServiceReq/AssignServiceByInstructionTimes"` | `FE/AssignService/RequestUriStore.cs:42`; gọi ở `FE/AssignService/AssignService/frmAssignService__Save.cs:2125`, `:2138` |
| API | `AssignService` và `AssignServiceByInstructionTimes` | `API/HisServiceReqControllerAssignService.cs:43`, `:64` |
| Nghiệp vụ | cả hai cùng gọi `HisServiceReqAssignServiceCreate.Create(data, true, …)` | `MOS/HisServiceReq/HisServiceReqManagerAssignService.cs:70`, `:113` |

Điều kiện chặn trước khi tạo (`MOS/HisServiceReq/AssignService/HisServiceReqAssignServiceCreate.cs`):
- Hồ sơ chưa khóa viện phí `IsUnLock` :155, chưa tạm khóa :156, chưa kết thúc điều trị `IsUnpause` :157, chưa khóa BHYT `IsUnLockHein` :158.
- Kiểm tra dịch vụ, giường, oxy, BHYT, quota PTTT :159-164; diện đối tượng tại thời điểm y lệnh :268; mã phiên (sửa chỉ định cũ) :269-270; cảnh báo công nợ :285; dịch vụ cấm chỉ định đồng thời :296.

Ghi dữ liệu (cùng file):
- `HIS_SERVICE_REQ`: dựng y lệnh với `SERVICE_REQ_STT_ID = ID__CXL` :773, rồi `hisServiceReqCreate.CreateList` :416 (→ `DAOWorker.HisServiceReqDAO.CreateList`, `MOS/HisServiceReq/Common/Create/HisServiceReqCreate.cs:199`). Y lệnh khám được cấp số thứ tự :406-413.
- Trường hợp gắn dòng dịch vụ khám vào y lệnh cha chưa có dịch vụ: Update y lệnh cha, không tạo mới :378-388, :425-436.
- `HIS_SERE_SERV`: nạp giá `SereServPriceUtil.ReloadPrice` :622, áp gói (3 ngày 7 ngày, gói đẻ, PT thẩm mỹ) :680-694, `hisSereServCreate.CreateList` :633 (→ `MOS/HisSereServ/Create/HisSereServCreate.cs:74`). Dòng dịch vụ cũ bị đổi giá/BHYT được cập nhật trong thread :639-650.
- `HIS_SERE_SERV_EXT` (khi có): :654-672.
- Y lệnh xét nghiệm: tạo sẵn dòng chỉ số `HIS_SERE_SERV_TEIN` qua `CreateTestServiceReq` :450 → `MOS/HisServiceReq/Test/HisServiceReqTestCreate.cs:68`.
- Giường: `HIS_BED_LOG` và gán `BED_LOG_ID` vào y lệnh :517-581.
- Yêu cầu thanh toán `HIS_TRANS_REQ` khi có dòng cần thu :461-471.
- Tạm thu tại phòng thực hiện: `DepositProcessor.Run` :481 → `HIS_TRANSACTION` (`MOS/HisServiceReq/AssignService/Deposit/DepositProcessor.cs:98`) và `HIS_SERE_SERV_DEPOSIT` (`:120`), chỉ khi `EpaymentCFG.IS_USING_EXECUTE_ROOM_PAYMENT` (`.../Deposit/PrepareProcessor.cs:38`).
- Sửa chỉ định cũ (có `SessionCode`): xóa y lệnh cũ trước khi tạo mới `serviceReqTruncate.Run` :343-349; điều kiện xóa ở `MOS/HisServiceReq/AssignService/TruncateReq/ServiceReqTruncateCheck.cs:28-51` (giống mục 4.1: phải `CXL`, chưa thu tiền, chưa giám định…).

### 1.2 Các lệnh khác cũng tạo `HIS_SERVICE_REQ` với trạng thái ban đầu `CXL`

| Lệnh | Gán `ID__CXL` |
|---|---|
| Đăng ký khám (tiếp đón) | `MOS/HisServiceReq/Exam/Register/HisServiceReqCreateOnRegister.cs:389` |
| Khám thêm `ExamAddition` (`API/HisServiceReqControllerExam.cs:18`) | `MOS/HisServiceReq/Exam/Add/HisServiceReqExamAddition.cs:292` |
| Đổi phòng khám `ExamChange` (`API/HisServiceReqControllerExam.cs:38`) | y lệnh mới `MOS/HisServiceReq/Exam/Change/HisServiceReqExamChange.cs:433`; y lệnh cũ bị đánh `IS_NO_EXECUTE = 1` :356, dòng dịch vụ cũ :374 |
| Dịch vụ không phải thuốc `AssignNoneMediService` | `MOS/HisServiceReq/AssignService/HisServiceReqAssignNoneMediService.cs:278` |
| Máu ngoài `AssignServiceExternalBlood` | `MOS/HisServiceReq/AssignService/HisServiceReqAssignServiceExternalBlood.cs:150` |
| Giường từ lịch sử giường `CreateByBedLog` (`API/HisServiceReqControllerBed.cs:17`) | `MOS/HisServiceReq/Bed/CreateByBedLog/HisServiceReqProcessor.cs:78`; giường tạm `.../Bed/CreateTempByBedLog/HisServiceReqCreateTempByBedLogProcessor.cs:96`; giường tạm khám `MOS/HisSereServ/BedTemp/BedTempExamProcessor.cs:176`; tự gán giường khi ra viện `MOS/HisTreatment/Update/Finish/AutoBedAssignProcessor.cs:267` |
| Giải phẫu bệnh `PaanCreate` | `MOS/HisServiceReq/Paan/HisServiceReqPaanCreate.cs:185` |
| Suất ăn | `MOS/HisServiceReq/Ration/HisServiceReqProcessor.cs:140`, `MOS/HisRationSchedule/Execute/HisRationScheduleExecute.cs:179` |
| Kê đơn ngoại trú / nội trú / đơn CLS / máu | `MOS/HisServiceReq/Prescription/OutPatient/Create/HisServiceReqProcessor.cs:150`; `.../InPatient/Create/HisServiceReqProcessor.cs:176`; `.../Subclinical/Create/HisServiceReqProcessor.cs:111`; `.../Blood/Create/HisServiceReqMaker.cs:82` |
| Khám sức khỏe hợp đồng | `MOS/HisKskContract/Import/ServiceReqProcessor.cs:136`, `MOS/HisKskContract/ServiceEdit/HisKskContractServiceEditDetail.cs:475` |
| Mượn thẻ người chăm | `MOS/HisCarerCardBorrow/Borrow/HisCarerCardBorrowSDOProcessor.cs:160` |

Không tìm thấy lệnh tạo y lệnh nào gán trạng thái ban đầu khác `CXL` (tìm `SERVICE_REQ_STT_ID\s*=\s*IMSys` trên toàn `MOS/`).

---

## Chặng 2. Vòng trạng thái y lệnh

### 2.1 Bắt đầu: `CXL → DXL`

| Thành phần | Nội dung | Dẫn chứng |
|---|---|---|
| Màn hình | ExecuteRoom (`HIS_SERVICE_REQ_START`), ServiceExecute (gửi `serviceReqInput.ID`) | `FE/ExecuteRoom/UCExecuteRoom___Process.cs:259`, `:347`; `FE/ServiceExecute/UCServiceExecute.cs:7786`; hằng `URI:336` |
| API | `Start` (`HisServiceReqStartSDO`), `StartWithTime` | `API/HisServiceReqController.cs:341`, `:362`; `MOS/HisServiceReq/HisServiceReqManager.cs:400-424`, `:427-451` |
| Hàm | `HisServiceReqUpdateStart.Start(...)` | `MOS/HisServiceReq/Common/Update/Status/HisServiceReqUpdateStart.cs:193-305` |
| Ghi | SQL `UPDATE HIS_SERVICE_REQ SET START_TIME, SERVICE_REQ_STT_ID, EXECUTE_*, EXE_WORKING_SHIFT_ID, EXE_DESK_ID, SAMPLE_TIME, SECRETARY_* …` | `HisServiceReqUpdateStart.cs:560-561`; gán `ID__DXL` :258 |

Điều kiện chặn:
- `IsAllowedForStart` (`MOS/HisServiceReq/Common/HisServiceReqCheckSql.cs:99-173`): trạng thái phải là `CXL` :104-108; y lệnh khám kiểm tra người được phép :110; nếu bật cấu hình, chỉ tài khoản được giao mới bắt đầu được :115-123; sau đó gọi thủ tục CSDL `PKG_START_SERVICE_REQ.PRO_START` :125-139, trả mã lỗi thiếu viện phí (`FAIL__DEBT`) :153-156 hoặc khoảng cách giữa hai lần khám :148-151.
- Ngoại lệ: y lệnh không phải khám đang `DXL` và gửi `START_TIME` khác thì bỏ qua kiểm tra (dùng để sửa giờ bắt đầu) `HisServiceReqUpdateStart.cs:210-213`, `:247-250`.
- Phạm vi chuyên môn của tài khoản (cấu hình `DO_NOT_EXECUTE_SERVICES_OUTSIDE_SPECIALITY`) :255, :312-379.
- Hồ sơ: chưa khóa viện phí, chưa kết thúc điều trị, chưa tạm khóa, chưa khóa BHYT :546-556, trừ khi `IsNeedToVerifyTreatment` trả `false` (y lệnh "không bắt buộc hoàn thành"; CLS khi bật `IS_ALLOWING_PROCESSING_SUBCLINICAL_AFTER_LOCKING_TREATMENT`; PT/TT khi bật `ALLOW_UPDATE_SURG_INFO_AFTER_LOCKING_TREATMENT`) `MOS/HisServiceReq/Common/Update/Status/HisServiceReqStatusCheck.cs:31-59`.
- Sau khi ghi: có thể tạo ekip từ vai trò người dùng :278 (`HisServiceReqUpdateStartProcessorEkip.cs`), gửi tích hợp, thông báo.

### 2.2 Hủy bắt đầu: `DXL → CXL`

| Thành phần | Nội dung | Dẫn chứng |
|---|---|---|
| Màn hình | ExecuteRoom (`HIS_SERVICE_REQ_UNSTART = "api/HisServiceReq/UnStart"`) | `FE/ExecuteRoom/UCExecuteRoom.cs:2039`, `:2111`; `FE/ExecuteRoom/UCExecuteRoom___Popup_Menu_Showing.cs:1211`; hằng `URI:342` |
| API | `Unstart` | `API/HisServiceReqController.cs:404`; `MOS/HisServiceReq/HisServiceReqManager.cs:479-505` |
| Hàm | `HisServiceReqUpdateStart.Unstart` | `HisServiceReqUpdateStart.cs:392-537` |

Điều kiện chặn:
- Quyền hủy với y lệnh CLS khi cấu hình `UNFINISH_UNSTART_PERMISSION_MODE = ONLY_PERMITTED` (chỉ ở cổng API) `HisServiceReqManager.cs:490`; `HisServiceReqStatusCheck.cs:69-100`.
- Số liệu công PTTT chưa chốt (`HIS_SERE_SERV_EXT.IS_FEE` hoặc `IS_GATHER_DATA` = 1, chỉ với loại GPBL/CĐHA/TDCN/NS/SA/PT/TT) `HisServiceReqUpdateStart.cs:404`; `HisServiceReqCheckSql.cs:36-68`.
- Chưa hoàn thành (`!= HT`) `HisServiceReqUpdateStart.cs:405`, `:572-588`. Hàm không kiểm tra trạng thái hiện tại có phải `DXL` hay không.
- Y lệnh khám BHYT đã có y lệnh con chưa xóa/chưa "không thực hiện" thì chặn :410-433.
- Kiểm tra hồ sơ như 2.1 `:518` → `:546-556`.

Ghi: `SERVICE_REQ_STT_ID = CXL` :437; xóa `HIS_SERE_SERV_EXT.GPBL_STORE_CODE` :440-458; khi thỏa `IsValidSrTypeCodeAndExeServiceModuleId` thì xóa `HIS_EKIP_USER`, `HIS_EKIP`, bỏ `HIS_SERE_SERV.EKIP_ID` :467-511; xóa `START_TIME`, người thực hiện :512-516; ghi bằng cùng câu SQL :518 → :560.

### 2.3 Kết thúc: `CXL/DXL → HT`

| Thành phần | Nội dung | Dẫn chứng |
|---|---|---|
| Màn hình | ServiceExecute, ExamServiceReqExecute, SurgServiceReqExecute, TestServiceReqExcute gọi `FinishWithTime`; ExamServiceReqExecute còn gọi `HIS_SERVICE_REQ_FINISH` | `FE/ServiceExecute/UCServiceExecute.cs:4751`; `FE/ExamServiceReqExecute/ExamServiceReqExecuteControl.cs:4592`; `FE/ExamServiceReqExecute/ExamServiceReqExecuteControl__Process.cs:1617`; hằng `URI:338` |
| API | `Finish` (id hoặc mã), `FinishWithTime` | `API/HisServiceReqController.cs:425`, `:446`; `HisServiceReqManager.cs:534-607` |
| Hàm | `HisServiceReqUpdateFinish.Finish(raw, verifyTreatment, …)` | `MOS/HisServiceReq/Common/Update/Status/HisServiceReqUpdateFinish.cs:148-202` |
| Ghi | `SetFinishInfo`: `SERVICE_REQ_STT_ID = HT`, `FINISH_TIME` (giờ hệ thống nếu chưa có), `IS_AUTO_FINISHED = 1`, người thực hiện, `BIIN_TEST_RESULT = null` :227-258; lưu bằng `HisServiceReqUpdate.Update` :170 → `DAOWorker.HisServiceReqDAO.Update` (`MOS/HisServiceReq/Common/Update/HisServiceReqUpdate.cs:77`) |

Điều kiện chặn:
- Tài khoản hợp lệ `IsValidAccount` :57, :93, :132; thư ký hợp lệ (bản có giờ) :55.
- `FinishWithTime`: phải có `FINISH_TIME` và không nhỏ hơn `START_TIME` :329-340 (với PT/TT chỉ đặt thông báo, không chặn :346-379).
- Công PTTT chưa chốt :155; y lệnh khám chưa có ICD mà còn dòng BHYT thì chặn :156, :389-411; PTTT thiếu mô tả :165 (`HisServiceReqCheckPttt.cs:24`).
- Hồ sơ (khi `verifyTreatment`): y lệnh `IS_ACTIVE = 1` (`HisServiceReqCheck.cs:133-151`), hồ sơ chưa khóa viện phí, chưa kết thúc điều trị, chưa tạm khóa, chưa khóa BHYT — `HisServiceReqUpdate.cs:48-69`. `verifyTreatment` lấy từ `IsNeedToVerifyTreatment` như 2.1.
- Hàm `Finish` không kiểm tra trạng thái nguồn: gọi khi đang `CXL` vẫn chuyển thẳng sang `HT` (không thấy điều kiện `DXL` trong :148-202).

Các đường khác đưa y lệnh sang `HT`:

| Đường | Dẫn chứng |
|---|---|
| Lưu khám có cờ kết thúc (`ExamUpdate`, `API/HisServiceReqControllerExam.cs:140`) | `MOS/HisServiceReq/Exam/Process/HisServiceReqExamProcess.cs:1099-1102`; đọc lại trạng thái trước khi ghi :1108-1109 |
| Khám thêm kết thúc y lệnh hiện tại | `MOS/HisServiceReq/Exam/Add/HisServiceReqExamAddition.cs:176` |
| Lưu PTTT `SurgUpdate` có `IsFinished` | `MOS/HisServiceReq/Surg/Process/HisServiceReqSurgProcess.cs:483-491` (gán thẳng `HT`, `FINISH_TIME = END_TIME`); bản danh sách `HisServiceReqSurgProcessList.cs:375` |
| Kết thúc điều trị: dịch vụ nằm trong danh sách tự hoàn thành, y lệnh đang `CXL`/`DXL` | `MOS/HisTreatment/Update/Finish/HisTreatmentFinish.cs:758-783` → `SetFinishInfoUsingRequestInfo` (`HisServiceReqUpdateFinish.cs:294-327`) |
| Kê đơn ngoại trú kèm kết thúc điều trị (y lệnh cha) | `MOS/HisServiceReq/Prescription/OutPatient/Create/HisServiceReqOutPatientPresCreate.cs:390`; sửa đơn `.../Update/HisServiceReqOutPatientPresUpdate.cs:341` |
| Nhận kết quả xét nghiệm (mục 3.2) | `MOS/HisServiceReq/Test/HisServiceReqTestUpdate.cs:436`, `:485` |
| Nhận kết quả PACS (mục 3.3) | `MOS/HisServiceReq/Pacs/PacsUpdateResult/PacsServiceReqUpdateResult.cs:280-305` |
| Lấy kết quả từ nguồn ngoài cho dịch vụ | `MOS/HisSereServExt/GetResult/HisSereServExtGetResult.cs:66` (Start), `:70` (Finish) |
| Kháng sinh đồ | `MOS/HisServiceReq/Test/Microbiology/HisServiceReqAntibioticMapResult.cs:181` |
| Xuất kho đơn/máu | `MOS/HisExpMest/Common/Export/HisExpMestExport.cs:197`; `MOS/HisExpMest/Common/Approve/BloodProcessor.cs:204` |

### 2.4 Hủy kết thúc: `HT → DXL`

| Thành phần | Nội dung | Dẫn chứng |
|---|---|---|
| Màn hình | ExecuteRoom (`HIS_SERVICE_REQ_UNFINISH`) | `FE/ExecuteRoom/UCExecuteRoom___Process.cs:149`; hằng `URI:491` |
| API | `Unfinish` | `API/HisServiceReqController.cs:488`; `HisServiceReqManager.cs:610-636` |
| Hàm | `HisServiceReqUpdateUnfinish.Run` | `MOS/HisServiceReq/Common/Update/Status/HisServiceReqUpdateUnfinish.cs:48-130` |
| Ghi | `SERVICE_REQ_STT_ID = DXL`, `FINISH_TIME = null`, `DAOWorker.HisServiceReqDAO.Update` | `:98-107` |

Điều kiện chặn: quyền hủy với CLS (cổng API) `HisServiceReqManager.cs:621`; đang `HT` :80, :162-171; công PTTT chưa chốt :81; y lệnh khám chỉ định trước thời điểm vào viện chỉ quản trị được hủy (khi bật cấu hình) :83, :138-160; hồ sơ chưa khóa viện phí/kết thúc điều trị/tạm khóa/khóa BHYT khi `verifyTreatment` :84-90.

Y lệnh không về thẳng `CXL` từ `HT`; muốn về `CXL` phải hủy kết thúc rồi hủy bắt đầu.

### 2.5 Chuyển trạng thái tự động từ hệ thống ngoài

| Nguồn | Chuyển | Dẫn chứng |
|---|---|---|
| PACS `api/HisPacsServiceReq/Start` / `Unstart` (theo số accession) | `→ DXL` / `→ CXL` | `API/HisServiceReqControllerPacs.cs:18`, `:39`; `MOS/HisServiceReq/Pacs/Start/HisServiceReqPacsStart.cs:129`; `.../HisServiceReqPacsUnstart.cs:135` |
| LIS Labconn | Start / Unstart | `MOS/HisServiceReq/Test/HisServiceReqTestUpdateLabconn.cs:167`, `:175` |
| Duyệt mẫu GPBL | `→ DXL` | `MOS/HisServiceReq/Common/Update/Paan/HisServiceReqUpdatePaanSample.cs:62` |
| Kết quả cấy vi sinh | Start | `MOS/HisServiceReq/Test/Microbiology/HisServiceReqCultureResult.cs:111` |

---

## Chặng 3. Ghi kết quả

### 3.1 Nhập tay trên màn hình xử lý dịch vụ: `HIS_SERE_SERV_EXT`

| Thành phần | Nội dung | Dẫn chứng |
|---|---|---|
| Màn hình | ServiceExecute: `HisSereServExt/CreateSdo`, `UpdateSdo` | `FE/ServiceExecute/RequestUriStore.cs:33-34` |
| API | `CreateSdo`, `UpdateSdo`, `Update`, `Create` | `API/HisSereServExtController.cs:171`, `:213`, `:192`, `:44` |
| Hàm | `HisSereServExtCreate.Create(HisSereServExtSDO…)` | `MOS/HisSereServExt/HisSereServExtCreate.cs:102` |
| Ghi | xóa bản ghi cũ `Truncate` :305, tạo mới `DAOWorker.HisSereServExtDAO.Create` :320; cập nhật dòng dịch vụ `hisSereServUpdate.UpdateResult` :417-429; cập nhật y lệnh (máy, thông tin kết quả) :176-177, :213 | cùng file |

Điều kiện: dòng dịch vụ tồn tại :117; kiểm tra "giám định hồ sơ" `CheckRecordInspection` :118 (`MOS/HisTreatment/HisTreatmentCheck.cs:1329-1358`); quota PTTT :122; trùng giờ PTTT :133; số lần thực hiện :163. Bản Update chặn khi bản ghi bị khóa `IsUnLock` và khi công PTTT đã chốt (`MOS/HisSereServExt/HisSereServExtUpdate.cs:64-65`).

Không thấy `HisSereServExtCreate` kiểm tra trạng thái y lệnh hay khóa viện phí trong đoạn :102-163.

### 3.2 Kết quả xét nghiệm từ máy/LIS: `HIS_SERE_SERV_TEIN`

| Thành phần | Nội dung | Dẫn chứng |
|---|---|---|
| API | `api/HisTestServiceReq/UpdateResult` (tên lớp giữ nguyên vì tích hợp Labconn — chú thích trong mã) | `API/HisServiceReqControllerTest.cs:15-16`, `:134-144`; hằng phía máy trạm `URI:391` |
| Hàm | `HisServiceReqTestUpdate.UpdateResult` | `MOS/HisServiceReq/Test/HisServiceReqTestUpdate.cs:296` |
| Ghi | `HIS_SERE_SERV_EXT` Update/Create :900, :906; `HIS_SERE_SERV_TEIN` UpdateList :912, CreateList :918; `HIS_SERE_SERV_PTTT` :924; `HIS_EKIP` :58, `HIS_SERE_SERV.EKIP_ID` :381; `HIS_SERVICE_REQ` (`IS_RESULTED = 1`, `SAMPLE_TIME`, người duyệt…) :392-393, :510-529 | cùng file |

Điều kiện: tìm thấy y lệnh :321; y lệnh không "không thực hiện" `HasExecute` :323 (`HisServiceReqCheck.cs:948-966`). Không kiểm tra hồ sơ (`Finish(serviceReq, false, …)`, chú thích "tra ket qua xet nghiem ko can verify treatment" :435).

Trạng thái y lệnh sau khi nhận kết quả (:389-508):
- Chưa `HT`, không phải lệnh hủy:
  - Cấu hình `OPTION2`: luôn kết thúc `→ HT` :414-441.
  - Cấu hình `OPTION1`, hoặc LIS Labconn, hoặc còn dòng chưa có kết quả: chỉ chuyển `CXL → DXL` và Update :442-462.
  - Còn lại: kết thúc `→ HT` :463-490.
- Đang `HT` và `IsCancel = true`: hủy kết thúc `→ DXL` :492-499.
- Các trường hợp còn lại khi đang `CXL`: bắt đầu `→ DXL` :500-508.

Sửa tay chỉ số: `api/HisSereServTein/Update` (`API/HisSereServTeinController.cs:104`), chỉ chặn khi bản ghi bị khóa (`MOS/HisSereServTein/HisSereServTeinUpdate.cs:39`).

### 3.3 Kết quả CĐHA từ PACS

| Thành phần | Nội dung | Dẫn chứng |
|---|---|---|
| API | `api/HisPacsServiceReq/UpdateResult` | `API/HisServiceReqControllerPacs.cs:60`; `MOS/HisServiceReq/HisServiceReqManagerPacs.cs:90` |
| Hàm | `PacsServiceReqUpdateResult.Run` | `MOS/HisServiceReq/Pacs/PacsUpdateResult/PacsServiceReqUpdateResult.cs:56` |
| Ghi | `HIS_SERE_SERV_EXT` Update :188 hoặc Create :240; `HIS_SERVICE_REQ.SERVICE_REQ_STT_ID = HT` bằng SQL :280-294, rồi `FinishWithTime` :295-305 | cùng file |
| Hủy kết quả | `IsCancel`: nếu đang `HT` thì gọi `HisServiceReqUpdateUnfinish.Run` (biến `finishServiceReq` khai báo kiểu Unfinish ở :49) :76-86; xóa các cột kết quả của `HIS_SERE_SERV_EXT` :87-103 | cùng file |

Điều kiện: số accession hợp lệ :71; dòng dịch vụ không "không thực hiện" :72.

### 3.4 Tệp đính kèm

`HIS_SERE_SERV_FILE` được ghi qua `HisSereServExtCreateFile.Create` (`MOS/HisSereServExt/HisSereServExtManager.cs:93`); `HIS_SERVICE_REQ.ATTACHMENT_FILE_URL` được ghi khi nhận kết quả xét nghiệm (`HisServiceReqTestUpdate.cs:392`).

---

## Chặng 4. Đường hủy

### 4.1 Xóa y lệnh: `api/HisServiceReq/Delete`

| Thành phần | Nội dung | Dẫn chứng |
|---|---|---|
| Màn hình | ServiceReqList (`RequestUriStore.HIS_SERVICE_REQ_DELETE`); ServiceExecute; BedHistory; ExpMestAggregate… | `FE/ServiceReqList/RequestUriStore.cs:49`; `FE/ServiceReqList/frmServiceReqList.cs:3500`, `:4113`, `:4161`, `:4197`; hằng chung `URI:477` |
| API | `Delete(HisServiceReqSDO)` | `API/HisServiceReqController.cs:551`; `HisServiceReqManager.cs:658-679` |
| Hàm | `HisServiceReqTruncate.Truncate` | `MOS/HisServiceReq/Common/Truncate/HisServiceReqTruncate.cs:89-226` |

Điều kiện chặn (`HisServiceReqTruncate.cs:109-127`):
- y lệnh `IS_ACTIVE = 1` :111.
- `IsAllow` :112 (`HisServiceReqTruncateCheck.cs:183-245`): y lệnh không phải khám thì người xóa phải là người tạo, người chỉ định, quản trị, hoặc (y lệnh giường) có quyền `HIS000053`; nếu bật `ALLOW_DELETE_BY_SAME_REQUEST_DEPARTMENT` thì cùng khoa chỉ định, y lệnh `CXL` và chưa có văn bản EMR đã ký :251-322. Y lệnh khám: phải đang làm việc ở khoa chỉ định :216-231. Suất ăn đã tổng hợp thì chặn :232-236.
- Công PTTT chưa chốt :115.
- Trạng thái: không phải đơn thuốc thì phải `CXL` :116 (`HisServiceReqTruncateCheck.cs:348-367`).
- Hồ sơ chưa khóa viện phí, chưa tạm khóa, chưa kết thúc điều trị, chưa khóa BHYT :117-120.
- Đơn thuốc: phiếu xuất chưa thực xuất, chưa duyệt (đơn điều trị), chưa thanh toán :121 (`HisServiceReqTruncateCheck.cs:140-181`).
- Dòng dịch vụ (`IsValidSereServ` :122 → `HisServiceReqTruncateCheck.cs:35-69`): chưa khóa, chưa có hóa đơn đỏ `INVOICE_ID`, chưa có `HIS_SERE_SERV_BILL` chưa hủy, chưa giám định `HEIN_APPROVAL_ID`, chưa có `HIS_SERE_SERV_DEPOSIT` chưa hủy, chưa chốt nợ. Điều kiện kiểm tra ở `MOS/HisSereServ/HisSereServCheck.cs:164-183` (khóa), `:186-205` (giám định), `:276-300` (thanh toán), `:340-365` (tạm ứng), `:452-474` (nợ), `:495-515` (hóa đơn).
- Giường tạm :126; nếu bật `PAY_BEFORE_FINISH` thì dòng đã có hóa đơn bị chặn :127 (`HisServiceReqTruncateCheck.cs:76-105`).

Ghi dữ liệu:
- `HIS_SERE_SERV` của y lệnh: `IS_DELETE = 1`, `SERVICE_REQ_ID = null`, bỏ liên kết thuốc/vật tư/máu :287-296; bỏ `PARENT_ID` của dịch vụ đính kèm :302-308; tính lại giá công khám/stent :314-330; tính lại BHYT toàn hồ sơ và ghi các dòng thay đổi :333-354.
- `IS_DELETE = 1` cho `HIS_SERE_SERV_TEIN`, `_SUIN`, `_REHA`, `_PTTT`, `_FILE`, `_EXT` :356-385.
- Bỏ `TDL_SERVICE_REQ_ID` ở `HIS_SERE_SERV_BILL`, `HIS_SERE_SERV_DEPOSIT`, `HIS_SESE_DEPO_REPAY`; xóa `HIS_EXAM_SERE_DIRE` :424-437.
- Y lệnh: `DAOWorker.HisServiceReqDAO.DeleteList` :166 (chú thích :154-155 nói là cập nhật `IS_DELETE = 1`; lớp DAO gọi `bridgeDAO.DeleteListRaw` `DAO/HisServiceReq/HisServiceReqDelete.cs:59`, xem mục "Chưa chứng minh được").
- Phụ: y lệnh khám chính bị xóa thì chuyển "khám chính" và ICD hồ sơ :575-656; xóa ICD phụ không còn dùng :228-274; nhả khung giờ khám :182; xóa `HIS_BED_LOG` trong thread khi bật cấu hình :164, :188-200, :709-742; xét nghiệm/PACS gọi thêm `HisServiceReqTestTruncate`/`HisServiceReqPacsTruncate` :501-514.

### 4.2 Xóa một dòng dịch vụ khám: `api/HisSereServ/ExamDelete`

`API/HisSereServController.cs:432` → `MOS/HisSereServ/Truncate/HisSereServExamTruncate.cs`. Điều kiện :51-65: dòng chưa khóa; y lệnh chưa khóa, chưa `HT`; là dịch vụ khám; người tạo hoặc quản trị; phòng cho phép không chọn dịch vụ; hồ sơ chưa khóa viện phí/tạm khóa/kết thúc điều trị/khóa BHYT; chưa có hóa đơn đỏ, chưa thanh toán, chưa giám định.

Không tìm thấy API xóa một dòng dịch vụ CLS lẻ (danh sách action của `API/HisSereServController.cs` :26-604 không có).

### 4.3 Đánh dấu "không thực hiện" (`IS_NO_EXECUTE`)

| Thành phần | Nội dung | Dẫn chứng |
|---|---|---|
| Màn hình | ServiceReqList; TransactionBill (bỏ/đánh dấu trước khi thu); Bordereau (bảng kê, `UpdatePayslipInfo`) | `FE/ServiceReqList/frmServiceReqList.cs:6223`; `FE/TransactionBill/frmTransactionBill__Plus__Control.cs:255`, `:305`; `FE/Bordereau/frmBordereau.cs:3463`, `:3511` |
| API | `UpdateNoExecute` (theo danh sách y lệnh), `UpdatePayslipInfo` (theo trường, có `IS_NO_EXECUTE`) | `API/HisSereServController.cs:154`, `:280` |
| Hàm | `HisSereServUpdateNoExecute.Run` gán `IS_NO_EXECUTE` cho mọi dòng của các y lệnh rồi gọi `HisSereServUpdatePayslipInfo.Run` | `MOS/HisSereServ/Update/HisSereServUpdateNoExecute.cs:37-58` |

Điều kiện chặn:
- `IsAllowUpdateToNoExecute` (`MOS/HisSereServ/HisSereServCheck.cs:721-830`):
  - Bật `MUST_BE_ACCEPTED_BEFORE_SETING_NO_EXECUTE`: dòng (không phải thuốc/vật tư/máu, chỉ định từ phòng khám) phải được bác sĩ đồng ý trước (`IS_ACCEPTING_NO_EXECUTE`) :727-750.
  - Đã tạm ứng (chưa hoàn ứng) thì chặn, trừ khi cấu hình `ALLOW_FOR_DIPOSIT` và người dùng là quản trị hoặc người chỉ định :752-776.
  - Y lệnh đã `HT`, hoặc `DXL` mà dòng chưa được xác nhận `IS_CONFIRM_NO_EXCUTE`, thì chặn :799-819. Với xét nghiệm, khi bật `TEST__IS_ALLOW_CHECK_IS_NO_EXECUTE` chỉ xét các dòng đã có giá trị chỉ số :778-797.
- `HisSereServUpdatePayslipInfo.Run` (`MOS/HisSereServ/Update/PayslipInfo/HisSereServUpdatePayslipInfo.cs:81-139`): bật `DO_NOT_ALLOW_TO_EDIT_IF_PAID` thì chặn khi đã thanh toán/hóa đơn/nợ/tạm ứng :102 (`HisSereServUpdatePayslipInfoCheck.cs:369-386`); hồ sơ chưa khóa viện phí/tạm khóa/khóa BHYT :108-110 (chưa kết thúc điều trị chỉ khi bật cấu hình :104-107); chưa thanh toán (trừ dòng đã hoàn ứng theo dịch vụ thanh toán) và chưa có hóa đơn đỏ :111-115; chưa chốt nợ :116; kiểm tra chuyển trạng thái :117 (`HisSereServUpdatePayslipInfoCheck.cs:251-286`; bỏ "không thực hiện" thì chặn khi phiếu xuất bị đánh dấu "không lấy" :340-366).

Ghi dữ liệu:
- `HIS_SERE_SERV` thay đổi: tính lại BHYT rồi ghi SQL `HisSereServUpdatePayslipInfo.cs:156-179`. Các cột `VIR_*` về 0 khi `IS_NO_EXECUTE = 1` (mục 5.1).
- `HIS_SERVICE_REQ.IS_NO_EXECUTE`: đánh dấu → `CHECK_SERE_SERV`: y lệnh thành `IS_NO_EXECUTE = 1` khi không còn dòng nào thực hiện; bỏ đánh dấu → `IS_NO_EXECUTE = NULL`; cập nhật `TDL_SERVICE_IDS`; bỏ/chuyển "khám chính" `HisSereServUpdatePayslipInfo.cs:278-345`; SQL ở `MOS/HisServiceReq/Common/Update/HisServiceReqUpdateNoExecuteUtil.cs:31-86`.
- Y lệnh XN/PACS/GPBL bị đổi trạng thái thực hiện được đánh dấu lại để gửi LIS/PACS :346-350; GPBL đồng bộ PACS Sancy :225.

Đường quay ngược: gửi lại `IsNoExecute = false` (`HisSereServUpdateNoExecute.cs:45`).

Các lệnh liên quan:
- Bác sĩ đồng ý/không đồng ý cho "không thực hiện": `AcceptNoExecute`, `UnacceptNoExecute` (`API/HisSereServController.cs:175`, `:196`) → `IS_ACCEPTING_NO_EXECUTE = 1/null` (`MOS/HisSereServ/Update/AcceptNoExecute/HisSereServAcceptNoExecute.cs:54`, `:95`).
- Phòng thực hiện xác nhận/bỏ xác nhận không thực hiện: `ConfirmNoExcute`, `DeleteConfirmNoExcute` (`API/HisSereServController.cs:520`, `:541`) → `IS_CONFIRM_NO_EXCUTE` (`MOS/HisSereServ/ConfirmNoExcute/HisSereServConfirmNoExcute.cs:63`; `MOS/HisSereServ/DeleteConfirmNoExcute/HisSereServDeleteConfirmNoExcute.cs:63`).
- Lệnh tự đánh dấu "không thực hiện": đổi phòng khám (mục 1.2); duyệt kế hoạch mổ từ chối `MOS/HisServiceReq/Surg/Planning/HisServiceReqSurgPlanApprove.cs:122`, `:133` (bỏ ở :177, :188); đổi dịch vụ `MOS/HisSereServ/Update/HisSereServSwapService.cs:74`; duyệt yêu cầu đổi dịch vụ `MOS/HisServiceChangeReq/Approve/HisServiceChangeReqApprove.cs:93`; hoàn ứng khi bật `AUTO_SET_NO_EXECUTE_FOR_REPAY` `MOS/HisTransaction/Repay/HisTransactionRepayCreate.cs:225-245`; phiếu xuất "không lấy" `MOS/HisExpMest/Common/NotTaken/HisExpMestNotTaken.cs:224`.

### 4.4 Hao phí (`IS_EXPEND`)

`api/HisSereServ/UpdateExpend` (`API/HisSereServController.cs:301`) → `MOS/HisSereServ/Update/Expend/HisSereServUpdateExpend.cs`: chặn khi hồ sơ đã kết thúc điều trị :57, dịch vụ không cho hao phí theo danh mục :58, nằm trong gói cố định :59, đã có giao dịch :60; ghi `IS_EXPEND` :67 qua cùng luồng `UpdatePayslipInfo` :73. Các `VIR_*` về 0 khi `IS_EXPEND = 1` (mục 5.1).

---

## Chặng 5. Tiền của chỉ định

### 5.1 Giá

- Khi tạo: `SereServPriceUtil.ReloadPrice` (`MOS/HisSereServ/Update/SereServPriceUtil.cs:75-141`) gọi `HisSereServSetPrice.AddPrice` cho từng dòng :128-139. Nếu bật `DO_NOT_RECALC_PRICE_WITH_PAID_SERVICE`, các dòng đã có `HIS_SERE_SERV_BILL` chưa hủy không được tính lại :96-108.
- `AddPrice` lấy chính sách giá `V_HIS_SERVICE_PATY` theo đối tượng thanh toán, chi nhánh, thời gian y lệnh, phòng/khoa, gói, điều kiện (`MOS/HisSereServ/Update/HisSereServSetPrice.cs:189`, `:405-408`); gán `PRICE`, `VAT_RATIO`, `ORIGINAL_PRICE`, `HEIN_LIMIT_PRICE`, `LIMIT_PRICE` theo các nhánh: giá người dùng nhập :270-275, :295-300; đối tượng phụ thu `PRIMARY_PATIENT_TYPE_ID` :252, :280-285; giá thường :307-314; thuốc/vật tư theo giá nhập/giá bán :329-384; gói `HIS_PATIENT_PACKAGE_DT` :100-132.
- Đối tượng thanh toán: `PATIENT_TYPE_ID` (người dùng chọn) có thể bị đổi sang đối tượng của bệnh nhân, giữ đối tượng chọn ở `PRIMARY_PATIENT_TYPE_ID` (`SereServPriceUtil.cs:143-176`).
- BHYT: `HisSereServUpdateHeinBhyt` gán `HEIN_RATIO`, `HEIN_PRICE`, `PRICE`, `HEIN_LIMIT_PRICE`, `PATIENT_PRICE_BHYT` (`MOS/HisSereServ/Update/HisSereServUpdateHeinBhyt.cs:182-190`); đối tượng khác BHYT xóa `HEIN_PRICE`/`HEIN_RATIO` (`HisSereServUpdateHeinOther.cs:65-66`).
- Cột `VIR_*` là cột ảo trong CSDL; mã C# chép lại công thức (`MOS/HisSereServ/SereServVirtualColumn.cs:11-17`, chú thích "Tinh toan dua theo cong thuc cac cot virtual trong DB"). Ví dụ `VIR_TOTAL_PATIENT_PRICE_NO_DC = 0` khi `IS_EXPEND = 1` hoặc `IS_NO_EXECUTE = 1`, ngược lại = `AMOUNT × (PRICE + ADD_PRICE) × (1 + VAT_RATIO)` trừ phần BHYT và nguồn khác :20-35; `VIR_TOTAL_PATIENT_PRICE` = trên trừ `DISCOUNT` :37-41; `VIR_HEIN_PRICE` :43-57.

### 5.2 Thanh toán: `HIS_SERE_SERV_BILL`

| Thành phần | Nội dung | Dẫn chứng |
|---|---|---|
| Màn hình | TransactionBill, hằng `HIS_TRANSACTION_CREATE_BILL` | `FE/TransactionBill/Config/UriStores.cs:28`; gọi `FE/TransactionBill/frmTransactionBill__Plus__Button.cs:1672` |
| API | `api/HisTransaction/CreateBill` | `API/HisTransactionController.cs:125` |
| Ghi | `HIS_TRANSACTION` + `HIS_SERE_SERV_BILL` CreateList | `MOS/HisTransaction/Bill/HisTransactionBillCreate.cs:144`, `:314-329` |

Điều kiện liên quan dòng dịch vụ (`MOS/HisTransaction/Bill/HisTransactionBillCheck.cs`): dòng thuộc đúng hồ sơ :457-487; dòng đã chốt nợ thì chặn (trừ giao dịch thu nợ) :498-509; tổng tiền chứng từ không được vượt `VIR_TOTAL_PATIENT_PRICE` (thiếu thì chặn trừ khi bật `ALLOW_COLLECT_SHORTFALL`) :511-543.

Thanh toán không ghi cột nào trên `HIS_SERE_SERV` trong đoạn đã đọc; liên kết chỉ nằm ở `HIS_SERE_SERV_BILL`. Hệ quả ngược: dòng có `HIS_SERE_SERV_BILL` chưa hủy thì không xóa được (4.1), không đánh dấu "không thực hiện" được (4.3, trừ dòng đã hoàn ứng theo thanh toán), có thể không được tính lại giá (5.1).

### 5.3 Tạm ứng dịch vụ: `HIS_SERE_SERV_DEPOSIT`

- `api/HisTransaction/CreateDeposit` (`API/HisTransactionController.cs:62`; hằng `URI:592`) → `MOS/HisTransaction/Deposit/HisTransactionDepositCreate.cs:238` (CreateList `HIS_SERE_SERV_DEPOSIT`); khi `IsCollected` thì đặt `HIS_SERVICE_REQ.IS_COLLECTED = 1` :245-259.
- Tạm thu ngay lúc chỉ định: mục 1.1.
- Hệ quả: dòng có tạm ứng chưa hủy không xóa được (4.1); không đánh dấu "không thực hiện" được nếu chưa hoàn ứng (4.3).

### 5.4 Hoàn ứng: `HIS_SESE_DEPO_REPAY`, `HIS_SESE_BILL_REPAY`

`api/HisTransaction/CreateRepay` (`API/HisTransactionController.cs:104`; hằng `URI:643`) → `MOS/HisTransaction/Repay/HisTransactionRepayCreate.cs:267` (`HIS_SESE_DEPO_REPAY`), `:294` (`HIS_SESE_BILL_REPAY`); có thể tự đánh dấu "không thực hiện" :225-245.

### 5.5 Hủy giao dịch: dòng dịch vụ thay đổi gì

| Thành phần | Nội dung | Dẫn chứng |
|---|---|---|
| Màn hình | TransactionCancel | `FE/TransactionCancel/frmTransactionCancel.cs:712`, `:724`, `:983` |
| API | `api/HisTransaction/Cancel` | `API/HisTransactionController.cs:167` |
| Ghi | `HIS_TRANSACTION.IS_CANCEL = 1` :474-510; thanh toán: SQL `UPDATE HIS_SERE_SERV_BILL SET IS_CANCEL = 1 WHERE BILL_ID = …` :512-564; tạm ứng: `HIS_SERE_SERV_DEPOSIT.IS_CANCEL = 1` :566-577 và bỏ `HIS_SERVICE_REQ.IS_COLLECTED` :762-784; hoàn ứng: `HIS_SESE_DEPO_REPAY.IS_CANCEL = 1` :579-609, `HIS_SESE_BILL_REPAY.IS_CANCEL = 1` :615-626 | `MOS/HisTransaction/Cancel/HisTransactionCancel.cs` |

Điều kiện: hồ sơ chưa khóa viện phí, chưa tạm khóa, chưa giám định, chưa khóa BHYT :181-191; bật `DO_NOT_ALLOW_CANCEL_BILL_IF_SERVICE_REQ_IS_PROCESSED` thì hồ sơ khám không BHYT có y lệnh đã khác `CXL` bị chặn hủy thanh toán (`MOS/HisTransaction/Cancel/HisTransactionCancelCheck.cs:310-340`); dòng chưa có hóa đơn đỏ :391-394; hủy hoàn ứng khi dòng đang "không thực hiện" bị chặn :433-453.

Hủy giao dịch không cập nhật trực tiếp `HIS_SERE_SERV` trong đoạn đã đọc. Dòng dịch vụ "được giải phóng" vì các kiểm tra ở 4.1, 4.3, 5.1 chỉ đếm bản ghi `HIS_SERE_SERV_BILL`/`_DEPOSIT` chưa hủy (`GetNoCancelBySereServIds`, `HisSereServCheck.cs:284`, `:345`).

---

## Chặng 6. Khóa viện phí, giám định BHYT, khóa BHYT

### 6.1 Khóa viện phí

`api/HisTreatment/Lock` (`API/HisTreatmentController.cs:655`; màn hình `FE/TreatmentLockFee/frmTreatmentLockFee.cs:208`) → `MOS/HisTreatment/Update/Lock/HisTreatmentLock.cs`: yêu cầu hồ sơ đã kết thúc điều trị `IsPause` :84, chưa khóa BHYT :85, không còn nợ :86…; ghi `HIS_TREATMENT.IS_ACTIVE = 0`, `FEE_LOCK_TIME` :108-123; có thể tự giám định BHYT trong thread :131, :243-306.

Mở khóa `api/HisTreatment/Unlock` (`API/HisTreatmentController.cs:676`) → `MOS/HisTreatment/Update/HisTreatmentUnlock.cs`: chặn nếu đã có hồ sơ giám định :41, đã khóa BHYT :42; ghi `IS_ACTIVE = 1`, `FEE_LOCK_TIME = null` :47-48.

### 6.2 Giám định BHYT: gán `HIS_SERE_SERV.HEIN_APPROVAL_ID`

| Thành phần | Nội dung | Dẫn chứng |
|---|---|---|
| Màn hình | InsuranceExpertise | `FE/InsuranceExpertise/UCInsuranceExpertise__Plus__Button.cs:249`, `:308` (Create), `:352` (Delete) |
| API | `api/HisHeinApproval/Create`, `Delete` | `API/HisHeinApprovalController.cs:61`, `:82` |
| Ghi | `HIS_HEIN_APPROVAL` Create :127; SQL `UPDATE HIS_SERE_SERV SET HEIN_APPROVAL_ID = …` cho các dòng `PATIENT_TYPE_ID = BHYT` của hồ sơ khớp hồ sơ giám định :261-284; tự khóa BHYT khi đã giám định hết (cấu hình `AUTO_LOCK_AFTER_HEIN_APPROVAL`) :154-200 | `MOS/HisHeinApproval/HisHeinApprovalCreate.cs` |

Điều kiện tạo: hồ sơ đã khóa viện phí `IsLock` :119, chưa khóa BHYT :120, thời gian hợp lệ, chưa chốt kỳ tài chính :121-122. Đây là chỗ duy nhất gán giá trị khác null cho `HEIN_APPROVAL_ID` (tìm `HEIN_APPROVAL_ID\s*=[^=]` trên `MOS/`; các chỗ còn lại là sao chép trường hoặc lọc).

Hủy giám định: `MOS/HisHeinApproval/HisHeinApprovalDelete.cs`: đặt `HEIN_APPROVAL_ID = null` :51-64, xóa `HIS_HEIN_APPROVAL` :83; chặn khi đã khóa BHYT :80.

### 6.3 Khóa BHYT

`api/HisTreatment/LockHein`, `UnlockHein` (`API/HisTreatmentController.cs:592`, `:571`; màn hình `FE/InsuranceExpertise/UCInsuranceExpertise__Plus__Button.cs:111`, hằng `URI:652-653`) → `MOS/HisTreatment/Update/HisTreatmentLockHein.cs`: khóa yêu cầu đã khóa viện phí :43 và chưa khóa BHYT :44, ghi `IS_LOCK_HEIN = 1` :104; mở ghi `IS_LOCK_HEIN = null` :149.

### 6.4 Khóa chặn sửa chỉ định thế nào

| Lệnh | Khóa viện phí `IS_ACTIVE = 0` | Khóa BHYT `IS_LOCK_HEIN = 1` | Đã giám định `HEIN_APPROVAL_ID` |
|---|---|---|---|
| Chỉ định mới | chặn `AssignServiceCreate.cs:155` | chặn :158 | — |
| Bắt đầu / hủy bắt đầu | chặn `HisServiceReqUpdateStart.cs:552` (trừ ngoại lệ 2.1) | chặn :555 | — |
| Kết thúc | chặn `HisServiceReqUpdate.cs:63` (trừ ngoại lệ, và trừ các đường gọi `verifyTreatment = false`: LIS, PACS) | chặn :66 | — |
| Hủy kết thúc | chặn `HisServiceReqUpdateUnfinish.cs:86` | chặn :89 | — |
| Xóa y lệnh | chặn `HisServiceReqTruncate.cs:117` | chặn :120 | chặn qua `HasNoHeinApproval` `HisServiceReqTruncateCheck.cs:49` |
| "Không thực hiện"/bảng kê | chặn `HisSereServUpdatePayslipInfo.cs:108` | chặn :110 | không thấy kiểm tra `HEIN_APPROVAL_ID` trực tiếp; giám định chỉ tạo được khi hồ sơ đã khóa viện phí (6.2) nên bị chặn gián tiếp |
| Hủy giao dịch | chặn `HisTransactionCancel.cs:185` | chặn :188 | chặn :187 |
| Mở khóa viện phí | — | chặn `HisTreatmentUnlock.cs:42` | chặn :41 |

---

## Chặng 7. Điểm kết thúc theo mã

Theo các thao tác đã lần, một chỉ định dừng ở một trong các trạng thái sau (không có cột "trạng thái cuối" riêng):

1. **Hoàn thành và đóng hồ sơ**: `HIS_SERVICE_REQ.SERVICE_REQ_STT_ID = HT` (2.3) → dòng dịch vụ có `HIS_SERE_SERV_BILL` chưa hủy (5.2) → hồ sơ khóa viện phí (6.1) → dòng BHYT có `HEIN_APPROVAL_ID` (6.2) → hồ sơ `IS_LOCK_HEIN = 1` (6.3). Đến đây mọi lệnh ở bảng 6.4 bị chặn.
2. **Xóa**: `HIS_SERVICE_REQ` bị `DeleteList`, `HIS_SERE_SERV.IS_DELETE = 1`, `SERVICE_REQ_ID = null` (4.1). Không thấy API khôi phục y lệnh đã xóa (danh sách action `API/HisServiceReqController.cs` không có).
3. **Không thực hiện**: `HIS_SERE_SERV.IS_NO_EXECUTE = 1`, tiền `VIR_*` = 0; y lệnh `IS_NO_EXECUTE = 1` khi mọi dòng đều không thực hiện (4.3). Có đường quay lại (bỏ đánh dấu).

Lưu ý thêm: y lệnh đã `HT` không đánh dấu "không thực hiện" được — `IsAllowUpdateToNoExecute` chặn y lệnh `HT` (`HisSereServCheck.cs:810-819`).

Định nghĩa hai kiểm tra hồ sơ dùng ở chặng 6: `IsLock` = hồ sơ có `IS_ACTIVE` khác 1 (`MOS/HisTreatment/HisTreatmentCheck.cs:355-360`); `IsPause` = hồ sơ có `IS_PAUSE = 1`, tức đã kết thúc điều trị (`MOS/HisTreatment/HisTreatmentCheckPlus.cs:78-83`). Y lệnh `HT` cũng không xóa được (phải `CXL`, 4.1). Muốn hủy phải hủy kết thúc → hủy bắt đầu trước.

---

## Chưa chứng minh được

| Nội dung | Đã tìm ở đâu |
|---|---|
| Điều kiện bên trong thủ tục CSDL `PKG_START_SERVICE_REQ.PRO_START` (thiếu viện phí, khoảng cách giữa hai lần khám) | Chỉ thấy lời gọi ở `HisServiceReqCheckSql.cs:125-139`; tìm `PKG_START_SERVICE_REQ` trong `*.sql`, `*.pkb`, `*.pks`, `*.txt` dưới `D:\linksoft\code` không có |
| `DAOWorker.HisServiceReqDAO.DeleteList` thực sự là cập nhật `IS_DELETE = 1` hay xóa vật lý | Chú thích `HisServiceReqTruncate.cs:154-155` nói là `IS_DELETE = 1`; DAO gọi `bridgeDAO.DeleteListRaw` (`DAO/HisServiceReq/HisServiceReqDelete.cs:59`), lớp này nằm trong thư viện dựng sẵn, chưa đọc |
| Công thức thật của các cột `VIR_*` trong CSDL | Chỉ có bản chép trong `SereServVirtualColumn.cs`; không có DDL trong repo |
| `HIS_SERE_SERV.IS_ACTIVE` bị đặt 0 bởi nghiệp vụ nào (ảnh hưởng `IsUnLock` dòng dịch vụ ở 4.1) | Chỉ thấy `HisSereServLock.ChangeLock` (`MOS/HisSereServ/Update/HisSereServLock.cs:23-80`); không thấy action tương ứng trong `API/HisSereServController.cs`, không thấy khóa viện phí gọi tới nó |
| `HIS_SERVICE_REQ.IS_ACTIVE` (điều kiện `HisServiceReqCheck.IsUnLock`) bị đặt 0 ở đâu | Chưa lần |
| Màn hình nào gọi `Unstart`/`Unfinish` ngoài ExecuteRoom; màn hình nào của HIS gọi `api/HisTestServiceReq/UpdateResult` | Grep toàn thư mục Plugins bị quá thời gian; chỉ xác nhận được các lời gọi đã ghi. Với `UpdateResult`, chú thích ở `API/HisServiceReqControllerTest.cs:15` cho thấy đây là API cho Labconn |
| Màn hình gọi `CreateDeposit`/`CreateRepay` | Chỉ thấy hằng `URI:592`, `:643`, `FE/DepositRequest/HisRequestUriStore.cs:29`; chưa mở nơi gọi |
| Hằng `URI:342` là `"api/HisServiceReq/UnStart"` (chữ S hoa) trong khi action là `Unstart`; Web API có phân biệt hoa thường hay không | Không kiểm chứng khi chạy |
| ServiceExecute gửi `long` lên `Start` trong khi action nhận `HisServiceReqStartSDO` (`FE/ServiceExecute/UCServiceExecute.cs:7786`; `API/HisServiceReqController.cs:341`) | Chỉ ghi nhận, chưa kiểm chứng khi chạy |
| Chi tiết `HisServiceReqTestTruncate`, `HisServiceReqPacsTruncate` (hủy phiếu bên LIS/PACS khi xóa y lệnh) | Chỉ thấy lời gọi `HisServiceReqTruncate.cs:501-514` |
