# Đối chiếu mã: vòng đời đơn vị máu (HIS_BLOOD) và chỉ định máu

Ngày lần mã: 14/11/2026. Chỉ ghi điều đọc được trong mã nguồn ở `D:\linksoft\code`.

Viết tắt đường dẫn:

- `MOS/...` = `backend\mos\MOS.MANAGER\...`
- `API/...` = `backend\mos\MOS.API\Controllers\...`
- `EF/...` = `backend\mos\MOS.EFMODEL\DataModels\...`
- `FE/<Tên>/...` = `frontend\hisnguonmo\HIS\Plugins\HIS.Desktop.Plugins.<Tên>\...`
- `URI` = `frontend\hisnguonmo\HIS\HIS.Desktop.ApiConsumer\HisRequestUriStore.cs`

Giá trị số của hằng được đọc bằng reflection từ DLL `frontend\lib\MOS\IMSys.DbConfig.HIS_RS.dll` (mã nguồn chỉ có tên hằng):

| Nhóm hằng | Giá trị (đọc từ DLL) |
|---|---|
| HIS_IMP_MEST_TYPE | CK=1, NCC=2, TH=3, THT=4, KK=5, DK=6, KHAC=7, BCS=8, BL=9, DNTTL=10, DTTTL=11, DMTL=12, HPTL=13, BCT=14, BTL=15, DONKTL=16, TSD=17, HM=18 |
| HIS_EXP_MEST_TYPE | DPK=1, HPKP=2, CK=3, TNCC=4, BCS=5, PL=7, BAN=8, DDT=9, KHAC=10, DTT=11, DM=12, BL=13, BCT=14, THPK=15, VITAMINA=16, VACCIN=17, TEST=18 |
| HIS_IMP_MEST_STT | DRAFT=1, REQUEST=2, REJECT=3, APPROVAL=4, IMPORT=5 |
| HIS_EXP_MEST_STT | DRAFT=1, REQUEST=2, REJECT=3, EXECUTE=4, DONE=5 |
| HIS_SERVICE_REQ_STT | CXL=1, DXL=2, HT=3 |
| HIS_SERVICE_REQ_TYPE | DONM=16 |
| COMMON | IS_ACTIVE__TRUE=1, IS_ACTIVE__FALSE=0 |

---

## 0. Ba cột quyết định "túi máu đang ở đâu"

Mã không có bảng tồn cho máu. Vị trí của một túi được suy ra từ chính dòng `HIS_BLOOD` (`EF/HIS_BLOOD.cs`):

| Cột | Ý nghĩa đọc được từ mã | Bằng chứng |
|---|---|---|
| `MEDI_STOCK_ID` | Kho đang giữ túi. Gán khi thực nhập, gán `NULL` khi thực xuất | gán: `MOS/HisImpMest/Common/Import/BloodProcessor.cs:45`; xóa: `MOS/HisExpMest/Common/Export/BloodProcessor.cs:93` |
| `IS_ACTIVE` | 1 = túi dùng được; 0 = "tạm khóa" (đã gắn vào một phiếu xuất chưa thực xuất). Lập phiếu/duyệt từ chối túi có `IS_ACTIVE != 1` với thông báo `HisBlood_CacTuiMauSauDangTamKhoa`; thực xuất lại đòi túi phải đang khóa | `MOS/HisExpMestBlood/HisExpMestBloodMaker.cs:65-73`; `MOS/HisExpMest/Common/Export/BloodProcessor.cs:84-90`; lọc "khả dụng" = `IS_ACTIVE = 1`: `MOS/HisBloodType/HisBloodTypeGetSdo.cs:30-37` |
| `LAST_EXP_MEST_BLOOD_ID` | Dòng xuất gần nhất của túi | gán lúc duyệt: `MOS/HisExpMest/Common/Approve/BloodProcessor.cs:102-120`; lúc lập phiếu xuất khác: `MOS/HisExpMest/Other/Create/BloodProcessor.cs:99-106` |

Các cột định danh túi (`EF/HIS_BLOOD.cs:24-58`): `BLOOD_CODE` (mã túi, :34), `BLOOD_TYPE_ID` (:35), `BLOOD_ABO_ID` (:36), `BLOOD_RH_ID` (:37), `EXPIRED_DATE` (:49), `PACKAGE_NUMBER` (:48), `PACKING_TIME` (:47), `IMP_TIME` (:46), `IMP_PRICE`/`IMP_VAT_RATIO` (:43-44), `SUPPLIER_ID` (:39), `GIVE_CODE`/`GIVE_NAME` (:51-52), `BLOOD_GIVE_ID` (:55), `TDL_IMP_MEST_CODE` (:57), `IS_INFECT` (:50), `IS_PREGNANT` (:53). Quan hệ: `HIS_IMP_MEST_BLOOD`, `HIS_EXP_MEST_BLOOD`, `HIS_MEST_PERIOD_BLOOD` (:68-70).

---

## 1. Chặng tạo túi máu (lập phiếu nhập)

`HIS_BLOOD` chỉ được tạo (`HisBloodCreate.CreateList`) trong các BloodProcessor của phiếu nhập, ngoài ra có API danh mục `HisBlood/Create` (`MOS/HisBlood/HisBloodManager.cs:61`). Danh sách nơi gọi lấy bằng grep `new HisBloodCreate(`.

| Loại phiếu nhập | API | Lớp nghiệp vụ | Gán loại phiếu | Tạo HIS_BLOOD |
|---|---|---|---|---|
| Nhập từ nhà cung cấp (NCC) | `api/HisImpMest/ManuCreate` (`API/HisImpMestControllerManu.cs:17`) | `MOS/HisImpMest/Manu/Create/HisImpMestManuCreate.cs:113` | `:166` ID__NCC | `MOS/HisImpMest/Manu/Create/BloodProcessor.cs:49-65` |
| Hiến máu (HM) | `api/HisImpMest/DonationCreate` (`API/HisImpMestControllerOther.cs:143`) | `MOS/HisImpMest/Other/Donation/Create/HisImpMestDonationCreate.cs:87` | `:116` ID__HM | `MOS/HisImpMest/Other/Donation/Create/BloodProcessor.cs:50-66` (bắt buộc có `BLOOD_GIVE_ID`, `:38`) |
| Đầu kỳ (DK) | `api/HisImpMest/InitCreate` (`API/HisImpMestControllerOther.cs:17`) | `MOS/HisImpMest/Other/Init/Create/HisImpMestInitCreate.cs:98` | `:209` ID__DK | `MOS/HisImpMest/Other/Init/Create/BloodProcessor.cs:62` |
| Kiểm kê (KK) | `api/HisImpMest/InveCreate` (`API/HisImpMestControllerOther.cs:38`) | `MOS/HisImpMest/Other/Inve/Create/HisImpMestInveCreate.cs:98` | `:211` ID__KK | `MOS/HisImpMest/Other/Inve/Create/BloodProcessor.cs:62` |
| Nhập khác (KHAC) | `api/HisImpMest/OtherCreate` (`API/HisImpMestControllerOther.cs:59`) | `MOS/HisImpMest/Other/Other/Create/HisImpMestOtherCreate.cs:98` | `:212` ID__KHAC | `MOS/HisImpMest/Other/Other/Create/BloodProcessor.cs:62` |

Các bản `.../Update/BloodProcessor.cs` của năm loại trên cũng gọi `hisBloodCreate.CreateList` khi sửa phiếu (ví dụ `MOS/HisImpMest/Manu/Update/BloodProcessor.cs:132`).

Việc làm khi tạo (lấy Manu làm mẫu, `MOS/HisImpMest/Manu/Create/BloodProcessor.cs`):

- Kiểm hạn dùng: `checker.IsValidBloodExpiredDates` (:38).
- Gán `INTERNAL_PRICE` từ loại máu, `SUPPLIER_ID` từ phiếu, `IS_PREGNANT = 1`, `TDL_IMP_MEST_CODE` (:55-58).
- Ghi `HIS_BLOOD` (:62) rồi ghi `HIS_IMP_MEST_BLOOD` (IMP_MEST_ID, BLOOD_ID, PRICE, VAT_RATIO) (:67-79).
- Lúc này `MEDI_STOCK_ID` chưa được mã gán (không có dòng gán trong processor này); túi chưa vào kho.

Phiếu nhập tạo ra phải ở trạng thái DRAFT hoặc REQUEST (`MOS/HisImpMest/HisImpMestCheck.cs:46-49`, kiểm tại `:313-337`).

Màn hình: `FE/ImportBlood` gọi các URI trên (`FE/ImportBlood/HisRequestUri.cs:28-37`: ManuCreate/Update, InitCreate/Update, InveCreate/Update, OtherCreate/Update, DonationCreate/Update).

Hằng `HisImpMestContanst.TYPE_MUST_CREATE_PACKAGE_IDS` = {DK, KHAC, KK, NCC, HM} (`MOS/HisImpMest/HisImpMestContanst.cs:11-18`) là nhóm phiếu "sinh ra túi mới"; các bước thực nhập, hủy nhập, xóa phiếu xử lý riêng nhóm này.

---

## 2. Vòng trạng thái phiếu nhập và lúc túi vào kho

Bảng chuyển trạng thái cho phép (`MOS/HisImpMest/HisImpMestCheck.cs:62-80`):

- DRAFT → REQUEST, DRAFT
- REQUEST → APPROVAL, REJECT, REQUEST
- APPROVAL → REJECT, REQUEST, APPROVAL
- REJECT → REJECT, REQUEST

Đổi trạng thái qua `api/HisImpMest/UpdateStatus` (`API/HisImpMestController.cs:63`; `MOS/HisImpMest/Common/UpdateStatus/HisImpMestUpdateStatus.cs:62,125`). Khi duyệt (REQUEST → APPROVAL) ghi người/giờ duyệt (`:127-132`).

**Thực nhập** `api/HisImpMest/Import` (`API/HisImpMestController.cs:105`, URI `HIS_IMP_MEST_IMPORT` tại `URI:620`):

- Chỉ cho phép khi phiếu đang APPROVAL (`MOS/HisImpMest/HisImpMestCheck.cs:40-42, 383-403`).
- Phiếu → IMPORT, ghi người/giờ nhập (`MOS/HisImpMest/Common/Import/HisImpMestImport.cs:124-139`).
- Túi máu (`MOS/HisImpMest/Common/Import/BloodProcessor.cs:30-50`): với mọi loại phiếu, `MEDI_STOCK_ID = kho của phiếu` (:45). Riêng nhóm TYPE_MUST_CREATE_PACKAGE_IDS: thêm `IS_ACTIVE = 1`, `IMP_TIME = IMP_TIME phiếu`, `IS_PREGNANT = NULL` (:39-44).
- **Đây là thời điểm túi thực sự vào kho**: cột `HIS_BLOOD.MEDI_STOCK_ID` có giá trị.

Tự thực nhập: sau khi duyệt, nếu kho cấu hình `HIS_MEDI_STOCK_IMTY.IS_AUTO_EXECUTE` hoặc `IsAutoStockTransfer`, hệ thống gọi luôn Import (`MOS/HisImpMest/Common/UpdateStatus/HisImpMestUpdateStatus.cs:155-177`).

**Hủy thực nhập** `api/HisImpMest/CancelImport` (`API/HisImpMestController.cs:126`):

- Phiếu phải đang IMPORT (`MOS/HisImpMest/HisImpMestCheck.cs:410`), quay về APPROVAL (`MOS/HisImpMest/Common/UnImport/HisImpMestCancelImport.cs:126`).
- Từ chối nếu túi đã xuất khỏi kho: `MEDI_STOCK_ID` khác kho phiếu → `HisImpMest_TuiMauDaDuocXuat` (`MOS/HisImpMest/Common/UnImport/BloodProcessor.cs:58-62`), và kiểm cân đối nhập/xuất theo thời gian (`:46-50`, `:88-118`).
- Túi: `IS_ACTIVE = 1`, `MEDI_STOCK_ID = NULL` (:64-65); nhóm TYPE_MUST_CREATE_PACKAGE_IDS thêm `IMP_TIME = NULL`, `IS_PREGNANT = 1` (:66-70).

**Xóa phiếu nhập** `api/HisImpMest/Delete` (`API/HisImpMestController.cs:147`):

- Chỉ khi DRAFT/REQUEST/REJECT (`MOS/HisImpMest/HisImpMestCheck.cs:53-57, 361-381`).
- Xóa `HIS_IMP_MEST_BLOOD` (`MOS/HisImpMest/Common/Delete/BloodProcessor.cs:85`). Nhóm TYPE_MUST_CREATE_PACKAGE_IDS: **xóa cứng dòng `HIS_BLOOD`** bằng `DELETE HIS_BLOOD` (`:36-39, 111`). Phiếu HM: xóa luôn `HIS_BLOOD_GIVER` (`:46-49, 68`).

**Khóa/mở khóa túi thủ công**: `api/HisBlood/ChangeLock` (`API/HisBloodController.cs:105-114`) đảo `IS_ACTIVE` 1↔0 (`MOS/HisBlood/HisBloodLock.cs:109-128`). Màn hình `FE/BloodList/UCBloodList.cs:594, 632`.

---

## 3. Chỉ định máu (y lệnh máu)

**API** `api/HisServiceReq/BloodPresCreate` (`API/HisServiceReqControllerPres.cs:185`; `URI:310`). Màn hình `FE/HisAssignBlood` (`FE/HisAssignBlood/RequestUriStore.cs:41`).

Lớp `MOS/HisServiceReq/Prescription/Blood/Create/HisServiceReqBloodPresCreate.cs:57-110`, ghi ba bảng trong một giao dịch:

| Thứ tự | Bảng | Giá trị ban đầu | Bằng chứng |
|---|---|---|---|
| 1 | `HIS_SERVICE_REQ` | `SERVICE_REQ_TYPE_ID = ID__DONM`, `SERVICE_REQ_STT_ID = ID__CXL`, phòng thực hiện = phòng của kho máu | `MOS/HisServiceReq/Prescription/Blood/Create/HisServiceReqMaker.cs:78-99` |
| 2 | `HIS_EXP_MEST` | `EXP_MEST_TYPE_ID = ID__DM` (đơn máu), `EXP_MEST_STT_ID = ID__REQUEST`, `SERVICE_REQ_ID`, `MEDI_STOCK_ID`, `BLOOD_LEVEL` | `MOS/HisServiceReq/Prescription/Blood/Create/HisExpMestMaker.cs:31-38` |
| 3 | `HIS_EXP_MEST_BLTY_REQ` (y lệnh theo loại máu: BLOOD_TYPE_ID, BLOOD_ABO_ID, BLOOD_RH_ID, AMOUNT, PATIENT_TYPE_ID…) | `EXP_MEST_ID`, `TDL_MEDI_STOCK_ID` | `MOS/HisServiceReq/Prescription/Blood/Create/HisExpMestBltyReqMaker.cs:43-54`; cột: `EF/HIS_EXP_MEST_BLTY_REQ.cs:32-55` |

Sau đó tạo y lệnh dịch vụ kỹ thuật đi kèm đơn máu (`HisServiceReqBloodPresCreate.cs:112-119`, gọi `HisServiceReqBloodPresUltil.AssignServiceForTestBlood`). Chưa có túi cụ thể nào được gắn ở chặng này; chưa có `HIS_SERE_SERV` cho máu.

Nhánh liên quan:

- Sửa đơn máu `api/HisServiceReq/BloodPresUpdate` (`API/HisServiceReqControllerPres.cs:206`): yêu cầu y lệnh chưa bắt đầu (`MOS/HisServiceReq/Prescription/Blood/Update/HisServiceReqBloodPresUpdate.cs:77`) và phiếu xuất ở trạng thái cho phép sửa (`MOS/HisServiceReq/Prescription/Blood/HisServiceReqBloodPresCheck.cs:282`).
- Chốt đơn máu `api/HisExpMest/PresBloodConfirm` (`API/HisExpMestController.cs:697`, màn `FE/ConfirmPresBlood/frmConfirmPresBlood.cs:1412`): phiếu phải ở REQUEST (`MOS/HisExpMest/Confirm/PresBloodConfirm/HisExpMestPresBloodConfirm.cs:53`); ghi `IS_CONFIRM`, người/giờ chốt (`.../PresBloodConfirm/ExpMestProcessor.cs:32-35`); lưu giá trị yêu cầu cũ vào `REQ_AMOUNT/REQ_BLOOD_*` rồi thay `BLOOD_TYPE_ID`, `AMOUNT` theo dữ liệu chốt (`.../PresBloodConfirm/ExpMestBltyReqProcessor.cs:40-45`). Bỏ chốt: `api/HisExpMest/PresBloodUnconfirm` (`API/HisExpMestController.cs:718`, `FE/ListPresBloodConfirm/UCListPresBloodConfirm.cs:2231`).
- Chỉ định máu từ kho máu ngoài: `api/HisServiceReq/AssignServiceExternalBlood` (`FE/HisAssignBlood/frmHisAssignBlood.cs:3067`). Tạo `HIS_SERVICE_REQ` loại DONM, trạng thái CXL (`MOS/HisServiceReq/AssignService/HisServiceReqAssignServiceExternalBlood.cs:148-167`) và tạo luôn `HIS_SERE_SERV` theo loại máu, số lượng = `AMOUNT` yêu cầu (`:209-229`), rồi gọi API kho máu ngoài cấu hình ở khóa `HIS.Desktop.Plugins.HisAssignBlood.MediStockExternal_MinhTam.BaseUrl` (`MOS/HisServiceReq/AssignService/ExternalBloodApiProcessor.cs:25, 44-54`). Tệp này không tạo `HIS_EXP_MEST` và không gắn `HIS_BLOOD`.
- Y lệnh máu theo loại cũng được tạo ở phiếu xuất chuyển kho (`MOS/HisExpMest/Chms/CreateChms/HisExpMestChmsCreate.cs:123`; `MOS/HisExpMest/Chms/CreateList/BloodProcessor.cs:35-45`) và phiếu hao phí khoa phòng HPKP (`MOS/HisExpMest/Depa/HisExpMestDepaCreate.cs:79, 105`).

---

## 4. Xuất máu cho bệnh nhân (đơn máu DM)

### 4.1 Duyệt: gắn túi cụ thể

**API** `api/HisExpMest/Approve` (`API/HisExpMestController.cs:106`). Màn hình `FE/BrowseExportTicket/frmBrowseExportTicket.cs:2718-2753` dựng `ExpBloodSDO` (BloodId, ExpMestBltyReqId, kết quả phản ứng chéo, `AttackSereServIds`) và gọi tại `:2920-2921`.

`MOS/HisExpMest/Common/Approve/HisExpMestApprove.cs`:

- Phiếu → EXECUTE, ghi `LAST_APPROVAL_*` (`:308-316`).
- Y lệnh CXL → DXL (`:290-295`).
- Với các loại xuất "tạo lệnh lúc duyệt" `HAS_REQ_EXP_MEST_TYPE_IDs` = {CK, HPKP, BCS, DM} (`MOS/HisExpMest/Common/HisExpMestConstant.cs:12-17`), gọi `HisExpMestBloodMaker` (`MOS/HisExpMest/Common/Approve/BloodProcessor.cs:70-77`).

`MOS/HisExpMestBlood/HisExpMestBloodMaker.cs:36-171`:

- Túi phải thuộc kho xuất (`:57-63`, `HisBlood_KhongThuocKho`) và đang `IS_ACTIVE = 1` (`:65-71`).
- Khóa túi: `UPDATE HIS_BLOOD SET IS_ACTIVE = 0` (`:73`; `MOS/HisBlood/HisBloodLock.cs:144-150`).
- Tạo `HIS_EXP_MEST_BLOOD` (`:98-161`): EXP_MEST_ID, BLOOD_ID, TDL_*, PRICE = giá nhập (hoặc theo chính sách giá khi bật `IS_BLOOD_EXP_PRICE_OPTION`, `:139-157`), APPROVAL_*, kết quả phản ứng chéo, `ATTACH_SERE_SERV_IDS` (`:122`), và từ y lệnh loại máu: `EXP_MEST_BLTY_REQ_ID`, `PATIENT_TYPE_ID`, `SERE_SERV_PARENT_ID` (`:124-136`).
- Ghi `HIS_EXP_MEST.TDL_BLOOD_CODE` (`:170`).

Tiếp theo trong `MOS/HisExpMest/Common/Approve/BloodProcessor.cs`: tăng `HIS_EXP_MEST_BLTY_REQ.DD_AMOUNT` theo số túi đã duyệt (`:80-100`); gán `HIS_BLOOD.LAST_EXP_MEST_BLOOD_ID` (`:102-120`); gắn y lệnh xét nghiệm con vào y lệnh máu (`:123`, `:646-697`).

Tự thực xuất sau duyệt nếu `HIS_MEDI_STOCK_EXTY.IS_AUTO_EXECUTE` hoặc `IsAutoStockTransfer` (`MOS/HisExpMest/Common/Approve/ExportAutoProcessor.cs:45-75`).

### 4.2 Thực xuất: túi rời kho, sinh dòng chi phí

**API** `api/HisExpMest/Export` (`API/HisExpMestController.cs:85`, `URI:711`). Màn hình gọi: `FE/BrowseExportTicket/frmBrowseExportTicket.cs:4584, 4640`; `FE/ExpMestViewDetail/ExpMestViewDetail/frmExpMestViewDetail.cs:1441, 1496`.

`MOS/HisExpMest/Common/Export/HisExpMestExport.cs`:

- Phiếu → DONE khi đủ điều kiện `IsDone` (`:232-236`).
- Y lệnh → HT, ghi FINISH_TIME, người thực hiện (`:192-218`).
- Tạo `HIS_EXP_BLTY_SERVICE` theo cấu hình `HIS_BLTY_SERVICE` khi số túi cùng loại khớp `BLTY_AMOUNT` (`:137`; `MOS/HisExpMest/Common/Export/ExpBltyServiceProcessor.cs:40-76`).

`MOS/HisExpMest/Common/Export/BloodProcessor.cs`:

- Túi phải đang ở kho xuất **và đang khóa** (`IS_ACTIVE != 1`) (`:84-90`).
- `UPDATE HIS_BLOOD SET IS_ACTIVE = 1, MEDI_STOCK_ID = NULL` (`:93`) — **túi ra khỏi kho**.
- `HIS_EXP_MEST_BLOOD.IS_EXPORT = 1`, EXP_LOGINNAME/USERNAME/TIME (`:112-118`).
- **Dòng `HIS_SERE_SERV` của máu tạo tại đây**, chỉ khi phiếu loại DM (`:128-193`): mỗi túi một dòng, `SERVICE_ID` = dịch vụ của loại máu, `AMOUNT = 1`, `BLOOD_ID`, `PARENT_ID = SERE_SERV_PARENT_ID`, giá theo `HIS_EXP_MEST_BLOOD`, rồi tính lại BHYT (`:179-184`). Sau đó gắn `PARENT_ID` dịch vụ xét nghiệm con (`:195-197, 219-268`) và đo kết quả hòa hợp nếu đã có (`:199-201, 283-362`).
- Phiếu loại khác (HPKP, CK, KHAC, TNCC…) không tạo `HIS_SERE_SERV` ở bước này (điều kiện `:132`).

---

## 5. Truyền máu

Màn hình `FE/BloodTransfusion/frmBloodTransfusion.cs`: lưu tổng hợp tại `:1431` (`api/HisTransfusionSum/CreateOrUpdateSdo`), ghi từng lần đo tại `:739, 770` (`api/HisTransfusion/Create`), xóa tại `:1154, 1235`.

**HIS_TRANSFUSION_SUM** — một phiên truyền cho một túi đã xuất (`EF/HIS_TRANSFUSION_SUM.cs:32-46`): `TREATMENT_ID`, `DEPARTMENT_ID`, `ROOM_ID`, **`EXP_MEST_BLOOD_ID`**, `START_TIME`, `FINISH_TIME`, `EXECUTE_LOGINNAME/USERNAME`, ICD, `TRANSFUSION_VOLUME`, `NOTE`.

- Liên kết với túi máu: qua `EXP_MEST_BLOOD_ID` → `HIS_EXP_MEST_BLOOD.BLOOD_ID` → `HIS_BLOOD`. Không có cột nối thẳng tới `HIS_BLOOD`.
- `CreateOrUpdateSdo` (`API/HisTransfusionSumController.cs:103`; `MOS/HisTransfusionSum/CreateOrUpdateSdo/HisTransfusionSumCreateOrUpdateSdo.cs:30-117`): kiểm dòng xuất tồn tại và không khóa (`:40-41`); cập nhật `HIS_EXP_MEST_BLOOD.PUC` nếu đổi (`:46-54`); nếu đã có bản ghi theo `EXP_MEST_BLOOD_ID` thì sửa bản đầu tiên, chưa có thì tạo mới (`:56-105`). Đường này **không** gọi kiểm tra `IsExported`.
- `Create` (`API/HisTransfusionSumController.cs:61`; `MOS/HisTransfusionSum/HisTransfusionSumCreate.cs:38-45`): bắt buộc dòng xuất đã thực xuất (`IsExported`, `MOS/HisExpMestBlood/HisExpMestBloodCheck.cs:325-342`, thông báo `HisExpMest_TuiMauChuaDuocThucXuat`), cùng hồ sơ điều trị (`MOS/HisTransfusionSum/HisTransfusionSumCheck.cs:327-341`), mỗi dòng xuất chỉ một bản ghi (`:375-385`, `HisTransfusionSum_TuiMauDaDuocTruyenMau`).

**HIS_TRANSFUSION** — các lần theo dõi trong phiên (`EF/HIS_TRANSFUSION.cs:27-36`): `TRANSFUSION_SUM_ID`, `MEASURE_TIME`, `SPEED`, `SKIN`, nhịp thở, mạch, huyết áp, nhiệt độ, `NOTE`. Bắt buộc `TRANSFUSION_SUM_ID` (`MOS/HisTransfusion/HisTransfusionCheck.cs:33`), kiểm hồ sơ qua phiên truyền (`:352-361`).

Truyền máu không đổi cột nào trên `HIS_BLOOD`. Tác dụng ngược: có `HIS_TRANSFUSION_SUM` thì không cho hủy thực xuất đơn máu (mục 6.2).

---

## 6. Đường quay ngược và kết thúc

### 6.1 Hủy duyệt phiếu xuất

**API** `api/HisExpMest/Unapprove` (`API/HisExpMestController.cs:148`). Phiếu phải ở EXECUTE (`MOS/HisExpMest/Common/Unapprove/HisExpMestUnapproveCheck.cs:46`).

- Phiếu → REQUEST, xóa `LAST_APPROVAL_*`, `TDL_BLOOD_CODE` — chỉ khi chưa có dòng nào thực xuất (`MOS/HisExpMest/Common/Unapprove/HisExpMestUnapprove.cs:133-157`).
- Y lệnh → CXL (`:160-183`).
- Loại DM/CK/HPKP/BCS: mở khóa túi `IS_ACTIVE = 1` (`MOS/HisExpMest/Common/Unapprove/BloodProcessor.cs:100-101`; `MOS/HisBlood/HisBloodUnlock.cs:32-36`), **xóa cứng `HIS_EXP_MEST_BLOOD`** (`BloodProcessor.cs:103-113`), giảm `DD_AMOUNT` (`:116-139`). Loại khác chỉ xóa thông tin duyệt (`:56-59, 142-158`).
- Y lệnh DVKT đính kèm trả về CXL khi bật `IS_ALLOW_PROCESSING_TEST_SERVICE_REQ_WHEN_APPROVE_BLOOD` (`:72-94`).
- Túi giữ nguyên `MEDI_STOCK_ID` (đã ở kho, chưa thực xuất) và quay về trạng thái dùng được.

### 6.2 Hủy thực xuất

**API** `api/HisExpMest/Unexport` (`API/HisExpMestController.cs:169`). Lớp `MOS/HisExpMest/Common/Unexport/HisExpMestUnexport.cs:75-147`.

Điều kiện:

- Phiếu đang DONE (`MOS/HisExpMest/Common/Unexport/HisExpMestUnexportCheck.cs:60-63`).
- Chưa có phiếu thu hồi (`HasNoMoba`, `HisExpMestUnexport.cs:92`).
- Đơn máu chưa truyền: không có `HIS_TRANSFUSION_SUM` cho các dòng xuất (`HisExpMestUnexportCheck.cs:259-280`, `HisExpMestBlood_TonTaiTuiMauDaDuocTruyenMau`).
- Đơn máu: dòng chi phí chưa thanh toán, chưa tạm ứng (`:134-162`).

Tác dụng:

- Túi: `IS_ACTIVE = 0`, `MEDI_STOCK_ID = kho phiếu` (`MOS/HisExpMest/Common/Unexport/BloodProcessor.cs:52-62`) — túi về lại kho ở trạng thái đã duyệt (đang khóa).
- `HIS_EXP_MEST_BLOOD`: `IS_EXPORT`, `EXP_*` = NULL (`:40-50`).
- `HIS_SERE_SERV` của đơn máu (có `BLOOD_ID`): `IS_DELETE = 1, BLOOD_ID = NULL` (`MOS/HisExpMest/Common/Unexport/SereServProcessor.cs:47-57, 80`); tính lại BHYT dòng còn lại (`:60-63`).
- Xóa `HIS_EXP_BLTY_SERVICE` (`MOS/HisExpMest/Common/Unexport/ExpBltyServiceProcessor.cs:26-31`).
- Y lệnh → DXL, xóa FINISH_TIME/người thực hiện (`MOS/HisExpMest/Common/Unexport/HisExpMestProcessor.cs:75-99`); phiếu xuất được gán `IS_HTX = 1` (`:65`).

### 6.3 Thu hồi máu về kho (nhập thu hồi đơn máu)

**API** `api/HisImpMest/MobaBloodCreate` (`API/HisImpMestControllerMoba.cs:38`). Màn hình `FE/MobaBloodCreate/RequestUri.cs:28`.

`MOS/HisImpMest/Moba/Blood/HisImpMestMobaBloodCreate.cs:54-114`:

- Phiếu xuất gốc phải loại DM (`MOS/HisImpMest/Moba/HisImpMestMobaCheck.cs:204-214`) và đang DONE (`:119-121`); phiếu nhập gán `IMP_MEST_TYPE_ID = ID__DMTL` (`:214`), `MOBA_EXP_MEST_ID` (`:124`), kho nhập = kho chỉ định hoặc kho phiếu xuất (`:127, 131`).
- Phiếu nhập tạo ở REQUEST (`HisImpMestMobaBloodCreate.cs:103`).

`MOS/HisImpMest/Moba/Blood/BloodProcessor.cs:32-115`:

- Chỉ nhận túi nằm trong các dòng đã thực xuất của phiếu gốc (`:43, 60-67`) và chưa thu hồi (`IS_TH`, `:76-80`, `HisImpMest_TuiMauDaDuocThuHoi`).
- Tạo `HIS_IMP_MEST_BLOOD` (`:82-85, 99`), đặt `HIS_EXP_MEST_BLOOD.IS_TH = 1` (`:93-96, 103`), đặt `HIS_BLOOD.IS_ACTIVE = 1` nếu chưa là 1 (`:87-91, 107-112`).

`MOS/HisImpMest/Moba/Blood/SereServProcessor.cs:29-104`: từ chối nếu dòng chi phí đã thanh toán (`:71-76`) hoặc còn tạm ứng chưa hoàn (`:78-91`); đặt `HIS_SERE_SERV.AMOUNT = 0` (`:92-96`), tính lại BHYT (`:99-103`).

Túi về kho khi phiếu thu hồi được duyệt và thực nhập (mục 2): `MEDI_STOCK_ID = kho phiếu` (`MOS/HisImpMest/Common/Import/BloodProcessor.cs:45`; DMTL không thuộc TYPE_MUST_CREATE_PACKAGE_IDS nên chỉ đổi cột kho). Màn duyệt/thực nhập phiếu thu hồi có gọi `api/HisImpMest/Import`: `FE/ApproveMobaImpMest/frmApproveMobaImpMest.cs` (grep theo URI).

Xóa phiếu thu hồi (DMTL): `HIS_EXP_MEST_BLOOD.IS_TH = NULL` (`MOS/HisImpMest/Common/Delete/BloodProcessor.cs:41-44, 115-135`) và trả `HIS_SERE_SERV.AMOUNT = 1` (`MOS/HisImpMest/Common/Delete/SereServProcessor.cs:103-115`).

Hủy thực nhập phiếu thu hồi: túi `MEDI_STOCK_ID = NULL`, `IS_ACTIVE = 1` (`MOS/HisImpMest/Common/UnImport/BloodProcessor.cs:64-65`).

### 6.4 Xuất máu không cho bệnh nhân

| Nhánh | API | Gắn túi | Trạng thái túi |
|---|---|---|---|
| Xuất khác (KHAC) | `api/HisExpMest/OtherCreate` (`API/HisExpMestControllerOther.cs:16`); màn `FE/ExpMestOtherExport/UCExpMestOtherExport_Plus_Button.cs:202, 279` | Gắn túi ngay khi lập phiếu (`MOS/HisExpMest/Other/Create/BloodProcessor.cs:49-106`), loại phiếu `MOS/HisExpMest/Other/Create/HisExpMestProcessor.cs:36-37` (KHAC, REQUEST) | Khóa `IS_ACTIVE = 0` lúc lập (`:65`); thực xuất → `MEDI_STOCK_ID = NULL` (mục 4.2) |
| Xuất trả nhà cung cấp (TNCC) | `api/HisExpMest/ManuCreate` (`API/HisExpMestControllerManu.cs:16`) | `MOS/HisExpMest/Manu/Create/BloodProcessor.cs:54-62`; loại phiếu `MOS/HisExpMest/Manu/Create/HisExpMestProcessor.cs:32-33` (TNCC, REQUEST) | Như trên |
| Hao phí khoa phòng (HPKP) | tạo phiếu ở `MOS/HisExpMest/Depa/HisExpMestDepaCreate.cs:79, 105` (y lệnh theo loại máu) | Gắn túi lúc duyệt (HPKP thuộc HAS_REQ, mục 4.1) | Thực xuất → `MEDI_STOCK_ID = NULL`; không tạo HIS_SERE_SERV (`Export/BloodProcessor.cs:132`) |
| Chuyển kho (CK) | phiếu xuất CK: `api/HisExpMest/ChmsCreate` (`API/HisExpMestControllerChms.cs:16`) | Gắn túi lúc duyệt (CK thuộc HAS_REQ) | Thực xuất: túi rời kho xuất. Sau thực xuất tự tạo phiếu nhập CK ở REQUEST nếu kho nhận bật `IS_AUTO_CREATE_CHMS_IMP` hoặc `IsAutoStockTransfer` (`MOS/HisExpMest/Common/Export/ImportAutoProcessor.cs:43-91`); phiếu nhập CK chép túi từ dòng xuất (`MOS/HisImpMest/Chms/HisImpMestChmsCreate.cs:65-92`; `MOS/HisImpMest/Chms/BloodProcessor.cs:25-42`); thực nhập → `MEDI_STOCK_ID = kho nhận` |

Sửa phiếu KHAC/TNCC: túi bị bỏ khỏi phiếu được mở khóa (`UPDATE HIS_BLOOD SET IS_ACTIVE = 1`), túi mới được khóa (`MOS/HisExpMest/Other/Update/BloodProcessor.cs:116, 124`; `MOS/HisExpMest/Manu/Update/BloodProcessor.cs:116, 124`).

Xóa phiếu xuất `api/HisExpMest/Delete` (`API/HisExpMestController.cs:274`): chỉ khi REJECT/REQUEST/DRAFT (`MOS/HisExpMest/Common/HisExpMestCheck.cs:34-38, 257`); nếu còn `HIS_EXP_MEST_BLOOD` chưa thực xuất thì xóa cứng các dòng đó và mở khóa túi (`MOS/HisExpMest/Common/Delete/BloodProcessor.cs:36-57`). Xóa y lệnh đơn máu kéo theo xử lý các y lệnh DVKT đính kèm (`MOS/HisServiceReq/Common/Truncate/HisServiceReqTruncateCheck.cs:373-393`).

### 6.5 Trạng thái cuối của túi

Không có cột "trạng thái túi" riêng. Từ mã đọc được, túi kết thúc ở một trong các dạng:

| Kết thúc | Dấu hiệu trên dữ liệu | Bằng chứng |
|---|---|---|
| Đã xuất khỏi kho (cho bệnh nhân, xuất khác, trả NCC, hao phí, đang chuyển kho chưa nhập) | `HIS_BLOOD.MEDI_STOCK_ID = NULL`, `IS_ACTIVE = 1`; `HIS_EXP_MEST_BLOOD.IS_EXPORT = 1` | `Export/BloodProcessor.cs:93, 112-118` |
| Đã truyền | thêm `HIS_TRANSFUSION_SUM` theo `EXP_MEST_BLOOD_ID` | mục 5 |
| Đã thu hồi | `HIS_EXP_MEST_BLOOD.IS_TH = 1`, có `HIS_IMP_MEST_BLOOD` của phiếu DMTL; sau thực nhập túi có lại `MEDI_STOCK_ID` | mục 6.3 |
| Bị xóa | dòng `HIS_BLOOD` bị `DELETE` khi xóa phiếu nhập sinh túi (chỉ phiếu ở DRAFT/REQUEST/REJECT) | `MOS/HisImpMest/Common/Delete/BloodProcessor.cs:111` |

---

## 7. Phát hiện cần lưu ý

1. `FE/ExportBlood` gọi `api/HisExpMest/ExportBlood` (`URI:580`; `FE/ExportBlood/frmExpMestBlood__Plus__Button.cs:155`, `FE/ExportBlood/frmExportBlood__Plus__Button.cs:218`), nhưng action này đã bị chú thích bỏ trong `API/HisExpMestController.cs:252-271`. Màn hình đang gắn túi cho đơn máu là `FE/BrowseExportTicket` qua `api/HisExpMest/Approve`.
2. `FE/ExpBloodChmsCreate` gọi `HisRequestUriStore.HIS_CHMS_EXP_MEST_CREATE` = `api/HisChmsExpMest/Create` (`URI:687`; `FE/ExpBloodChmsCreate/UCExpBloodChmsCreate__Plus__Button.cs:206`). Trong `backend\mos\MOS.API\Controllers` không có tệp controller nào tên `HisChmsExpMest*`; action chuyển kho có thật là `api/HisExpMest/ChmsCreate`.
3. Lớp `MOS/HisExpMest/Common/UnexportAndUnapprove/*` (có xử lý máu, `BloodProcessor.cs:56-57`) không được gọi ở đâu trong MOS.MANAGER và MOS.API (grep `UnexportAndUnapprove` không có kết quả ngoài thư mục của chính nó).
4. `HisTransfusionSum/CreateOrUpdateSdo` (đường màn hình đang dùng) không kiểm túi đã thực xuất và không kiểm hồ sơ điều trị như `HisTransfusionSum/Create` (so `HisTransfusionSumCreateOrUpdateSdo.cs:39-41` với `HisTransfusionSumCreate.cs:38-45`).

---

## Chưa chứng minh được

| Nội dung | Đã tìm ở đâu |
|---|---|
| Giá trị `IS_ACTIVE` của `HIS_BLOOD` ngay lúc tạo (trước thực nhập) | Các `.../Create/BloodProcessor.cs` của phiếu nhập và `MOS/HisBlood/HisBloodCreate.cs` không gán cột này; có thể do client gửi lên hoặc mặc định DB — không có DDL trong repo |
| Ý nghĩa nghiệp vụ của `HIS_BLOOD.IS_PREGNANT` (mã dùng như cờ: 1 khi lập phiếu, NULL khi thực nhập) | Chỉ thấy phép gán ở Manu/Donation Create `:57-58`, Import `:43`, UnImport `:69`; không có chú thích |
| Trạng thái `HIS_EXP_MEST.EXP_MEST_STT_ID` sau hủy thực xuất | `MOS/HisExpMest/Common/Unexport/*` chỉ gán `IS_HTX = 1` (`HisExpMestProcessor.cs:65`), không gán `EXP_MEST_STT_ID`; nếu đổi trạng thái thì nằm ở trigger DB, không có trong repo |
| Có chặn thu hồi túi đã truyền hay không | `MOS/HisImpMest/Moba/Blood/*` và `HisImpMestMobaCheck.CheckValidMobaBlood` (`:204-222`) không truy vấn `HIS_TRANSFUSION_SUM`; chưa lần các lớp kiểm chung khác |
| `HIS_BLOOD.LAST_EXP_MEST_BLOOD_ID` có được trả lại khi hủy duyệt/xóa dòng xuất | Không thấy phép gán trong `Unapprove/BloodProcessor.cs`, `Delete/BloodProcessor.cs`, `HisBloodUnlock.cs` |
| Xuất hủy / thanh lý máu | Không có BloodProcessor nào cho loại PL (7) hay loại "hủy"; các loại xuất có xử lý máu là DM, KHAC, TNCC, HPKP, CK (và BCS trong HAS_REQ); tên nghiệp vụ của PL không có trong mã |
| Màn hình nào gọi hủy thực xuất, hủy duyệt, hủy thực nhập cho phiếu máu cụ thể | Grep URI `api/HisExpMest/Unexport` cho ra các màn kho chung (ví dụ `FE/HisExportChmsList`), chưa đối chiếu màn nào mở cho đơn máu |
| `HIS_EXP_MEST_STT` cho phiếu thu hồi sau thực nhập và tác động lên phiếu xuất gốc | Chưa lần ngoài `HisImpMestImport` và `Moba/Blood/*` |
| Kỳ chốt kho (`HIS_MEST_PERIOD_BLOOD`, `MOS/HisMediStockPeriod/HisMediStockPeriodCreateBlood.cs`) | Chỉ thấy truy vấn; không lần vì không đổi cột của túi |
| Nghiệp vụ bên ngoài của kho máu Minh Tâm sau khi gọi API | Chỉ có lời gọi HTTP `.../LisReceiver/web/SavePatient` (`ExternalBloodApiProcessor.cs:54`); mã phía kho máu ngoài không có trong repo |
