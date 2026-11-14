# Vòng đời một viên thuốc trong HIS: đối chiếu mã nguồn

Ngày lần theo: 2026-11-14. Chỉ ghi những gì đọc được trong mã nguồn ở `D:\linksoft\code`. Phần nào không tìm được bằng chứng thì nằm ở mục **Chưa chứng minh được** cuối tệp.

Tài liệu này bổ sung cho mục "Đường đi của thuốc" và sơ đồ "Phiếu xuất kho" trong `index.html`. Phần kê đơn → phiếu xuất của bệnh nhân → `HIS_SERE_SERV` đã có ở `buoc-04-05-thuoc.md`, ở đây chỉ nối vào, không viết lại.

## Quy ước đường dẫn

| Viết tắt | Thư mục thật |
|---|---|
| `MOS/` | `backend\mos\MOS.MANAGER\` |
| `API/` | `backend\mos\MOS.API\Controllers\` |
| `EF/` | `backend\mos\MOS.EFMODEL\DataModels\` |
| `QZ/` | `backend\mos\MOS.QuartzScheduler\` |
| `FE/<Tên>/` | `frontend\hisnguonmo\HIS\Plugins\HIS.Desktop.Plugins.<Tên>\` |
| `UriStore` | `frontend\hisnguonmo\HIS\HIS.Desktop.ApiConsumer\HisRequestUriStore.cs` |

URL API có dạng `api/<Controller>/<ActionName>`; số dòng ở cột API là dòng `[ActionName(...)]` trong controller.

## 0. Hằng số (đọc từ DLL)

Mã C# chỉ dùng tên hằng. Giá trị số dưới đây **đọc bằng reflection** từ `frontend\lib\MOS\IMSys.DbConfig.HIS_RS.dll` (`[Reflection.Assembly]::LoadFrom`), không có trong tệp .cs nào.

- `HIS_IMP_MEST_STT`: `ID__DRAFT=1, ID__REQUEST=2, ID__REJECT=3, ID__APPROVAL=4, ID__IMPORT=5`
- `HIS_EXP_MEST_STT`: `ID__DRAFT=1, ID__REQUEST=2, ID__REJECT=3, ID__EXECUTE=4, ID__DONE=5`
- `HIS_IMP_MEST_TYPE`: `ID__CK=1, ID__NCC=2, ID__TH=3, ID__THT=4, ID__KK=5, ID__DK=6, ID__KHAC=7, ID__BCS=8, ID__BL=9, ID__DNTTL=10, ID__DTTTL=11, ID__DMTL=12, ID__HPTL=13, ID__BCT=14, ID__BTL=15, ID__DONKTL=16, ID__TSD=17, ID__HM=18`
- `HIS_EXP_MEST_TYPE`: `ID__DPK=1, ID__HPKP=2, ID__CK=3, ID__TNCC=4, ID__BCS=5, ID__PL=7, ID__BAN=8, ID__DDT=9, ID__KHAC=10, ID__DTT=11, ID__DM=12, ID__BL=13, ID__BCT=14, ID__THPK=15, ID__VITAMINA=16, ID__VACCIN=17, ID__TEST=18` (không có 6)

Nghĩa của từng loại phiếu chỉ ghi khi mã có chú thích hoặc lệnh tạo cho biết; tên tiếng Việt trong ngoặc là chú thích gốc trong mã.

### Các nhóm loại phiếu nhập do mã định nghĩa

`MOS/HisImpMest/HisImpMestContanst.cs`:

| Nhóm | Thành viên | Dòng | Dùng để |
|---|---|---|---|
| `TYPE_MUST_CREATE_PACKAGE_IDS` | DK, KHAC, KK, NCC, HM | 11-18 | Khi thực nhập: ghi `IMP_TIME` vào `HIS_MEDICINE`, xóa cờ `IS_PREGNANT` (mục 2.3). Khi xóa phiếu: xóa cả `HIS_MEDICINE`, `HIS_MEDICINE_PATY`, `HIS_MEDICINE_BEAN` (mục 2.6) |
| `TYPE_MOBA_IDS` | DMTL, DNTTL, DTTTL, HPTL, BTL | 20-27 | Bean tạo khi thực nhập có `IS_TH = 1` |
| `TYPE_CHMS_IDS` | CK, BCS, BL | 36-41 | Bean tạo khi thực nhập có `IS_CK = 1` |

---

## Chặng 1. Thuốc ra đời: tạo lô `HIS_MEDICINE`

### 1.1 Lệnh duy nhất ghi bảng

- `HIS_MEDICINE` chỉ được INSERT qua `HisMedicineCreate` → `DAOWorker.HisMedicineDAO.Create/CreateList` (`MOS/HisMedicine/HisMedicineCreate.cs:36, 68`). Tìm `HisMedicineDAO.Create` và `INSERT INTO HIS_MEDICINE` trong toàn bộ `MOS.MANAGER` chỉ ra hai dòng này.
- Nơi khởi tạo `new HisMedicineCreate(...)` (toàn bộ, tìm bằng grep):

| Nơi gọi | Loại phiếu nhập được tạo cùng | Bằng chứng |
|---|---|---|
| Nhập nhà cung cấp | `ID__NCC` | `MOS/HisImpMest/Manu/Create/MedicineProcessor.cs:29, 133`; loại phiếu `MOS/HisImpMest/Manu/Create/HisImpMestManuCreate.cs:166` |
| Sửa phiếu nhập NCC (thêm dòng) | NCC | `MOS/HisImpMest/Manu/Update/MedicineProcessor.cs:40, 183` |
| Nhập đầu kỳ | `ID__DK` | `MOS/HisImpMest/Other/Init/Create/MedicineProcessor.cs:26, 100`; loại `.../Init/Create/HisImpMestInitCreate.cs:209` |
| Nhập kiểm kê | `ID__KK` | `MOS/HisImpMest/Other/Inve/Create/MedicineProcessor.cs:26, 98`; loại `.../Inve/Create/HisImpMestInveCreate.cs:211` |
| Nhập khác | `ID__KHAC` | `MOS/HisImpMest/Other/Other/Create/MedicineProcessor.cs:26, 98`; loại `.../Other/Create/HisImpMestOtherCreate.cs:212` |
| Sửa phiếu DK/KK/KHAC | như trên | `MOS/HisImpMest/Other/{Init,Inve,Other}/Update/MedicineProcessor.cs:37` |
| Duyệt kỳ kiểm kê (thừa so với sổ) | `ID__KK` | `MOS/HisMediStockPeriod/Approve/ImpMedicineProcessor.cs:27`; loại `MOS/HisMediStockPeriod/Approve/ImpMestProcessor.cs:34` |
| Kiểm kê kho trực tiếp | `ID__KK` | `MOS/HisMediStock/Inventory/ImpMedicineProcessor.cs:27`; loại `MOS/HisMediStock/Inventory/ImpMestProcessor.cs:34` |
| Bào chế (phiếu bào chế) | `ID__BCT` | `MOS/HisDispense/Handler/Create/ImpMestProcessor.cs:47, 110`; loại `:80` |
| `HisMedicineManager.Create` | không có phiếu | `MOS/HisMedicine/HisMedicineManager.cs:188-198`. **Không có ActionName nào** trong `API/HisMedicineController.cs` gọi hàm này (controller chỉ có Get*, UpdateSdo :150, Lock :171, Unlock :184, ReturnAvailable :197) |

### 1.2 Nhập nhà cung cấp (đường chính)

- Màn hình: `FE/ImpMestCreate/Save/Manu/SaveManuBehavior.cs:129` gọi `api/HisImpMest/ManuCreate` (sửa: `:135` gọi `ManuUpdate`). Trạng thái gửi lên là `ID__REQUEST` (`FE/ImpMestCreate/Save/SaveAbstract.cs:224`); có một nhánh gửi `ID__DRAFT` (`FE/ImpMestCreate/UCImpMestCreate.cs:3143`).
- API: `API/HisImpMestControllerManu.cs:17` → `MOS/HisImpMest/Manu/Create/HisImpMestManuCreate.cs:65`.
- Thứ tự ghi:

| # | Bảng | Thao tác | Bằng chứng |
|---|---|---|---|
| 1 | `HIS_IMP_MEST` | INSERT, `IMP_MEST_TYPE_ID = ID__NCC`, trạng thái lấy từ client | `HisImpMestManuCreate.cs:162-193` → `MOS/HisImpMest/Common/Create/HisImpMestCreate.cs:49`. Trạng thái chỉ được là DRAFT hoặc REQUEST: `MOS/HisImpMest/HisImpMestCheck.cs:46-49, 313-324` |
| 2 | `HIS_MEDICINE` | INSERT một dòng cho mỗi dòng nhập (mỗi dòng là một lô mới). Gán `SUPPLIER_ID`, `IS_PREGNANT = 1`, quy đổi đơn vị nhập | `MOS/HisImpMest/Manu/Create/MedicineProcessor.cs:67-136` (`IS_PREGNANT` :85, quy đổi :93-99, INSERT :133) |
| 3 | `HIS_MEDICINE_PATY` | INSERT giá bán theo đối tượng, nếu client gửi | `:140-165` |
| 4 | `HIS_IMP_MEST_MEDICINE` | INSERT, `AMOUNT = medicine.AMOUNT` | `:166-186` |
| 5 | `HIS_MEDI_CONTRACT_METY` | UPDATE `IMP_VAT_RATIO` khi lô thuộc hợp đồng | `:107-128, 188-191` |

- **Không** tạo `HIS_MEDICINE_BEAN` ở bước này: không có `HisMedicineBeanCreate` trong `MOS/HisImpMest/Manu/Create/`. Thuốc đã có lô nhưng chưa có tồn kho.
- Cuối lệnh gọi `HisImpMestAutoProcess` (`HisImpMestManuCreate.cs:125-128, 145-150`) để tự duyệt, tự nhập nếu kho cấu hình (xem 2.2).

### 1.3 Bào chế (lô sinh ra từ nguyên liệu)

- Màn hình: `FE/DispenseMedicine/frmDispenseMedicine.cs:243` gọi `api/HisDispense/Create`; xác nhận: `FE/HisDispenseList/UCHisDispenseList.cs:644` gọi `api/HisDispense/Confirm`; hủy xác nhận `:699` gọi `UnConfirm`.
- API: `API/HisDispenseController.cs:62` (Create), `:146` (Confirm), `:167` (UnConfirm).
- Create: phiếu xuất nguyên liệu `ID__BCT` trạng thái REQUEST (`MOS/HisDispense/Handler/Create/ExpMestProcessor.cs:76-77`); phiếu nhập `ID__BCT` trạng thái REQUEST (`MOS/HisDispense/Handler/Create/ImpMestProcessor.cs:79-80`); lô thành phẩm `HIS_MEDICINE` với `IS_PREGNANT = 1` (`:92-113`); `HIS_MEDICINE_PATY` (`:116-123`); `HIS_IMP_MEST_MEDICINE` (`:126-139`).
- Confirm: phiếu xuất sang DONE (`MOS/HisDispense/Handler/Confirm/ExpMestProcessor.cs:38`) và đẩy bean nguyên liệu ra khỏi kho bằng `HisMedicineBeanExport.GenSql` (`.../Confirm/ExpMestMedicineProcessor.cs:65`); phiếu nhập sang IMPORT (`.../Confirm/ImpMestProcessor.cs:67`), xóa cờ `IS_PREGNANT` (`:92`), tạo bean thành phẩm ở kho (`:101-111`). Ghi quan hệ thành phẩm ← nguyên liệu: `HisDispenseHandlerConfirm.cs:100, 105` (`HIS_MEDICINE_MATERIAL`, `HIS_MEDICINE_MEDICINE`).
- Đây là đường duy nhất tạo bean trực tiếp bằng `HisMedicineBeanCreate` (không qua `HisImpMestImport`).

---

## Chặng 2. Phiếu nhập: trạng thái và lúc tồn kho tăng

### 2.1 Bảng chuyển trạng thái `HIS_IMP_MEST.IMP_MEST_STT_ID`

Bảng cho phép trong `MOS/HisImpMest/HisImpMestCheck.cs:62-81` (khóa = trạng thái hiện tại):

| Từ | Được sang | Lệnh |
|---|---|---|
| DRAFT (1) | REQUEST, DRAFT | `api/HisImpMest/UpdateStatus` |
| REQUEST (2) | APPROVAL, REJECT, REQUEST | `UpdateStatus` |
| APPROVAL (4) | REJECT, REQUEST, APPROVAL | `UpdateStatus` (về REQUEST = hủy duyệt, ghi log `HisImpMest_HuyDuyetPhieuNhap`: `MOS/HisImpMest/Common/UpdateStatus/HisImpMestUpdateStatus.cs:117-120, 90-92`) |
| REJECT (3) | REJECT, REQUEST | `UpdateStatus` |
| APPROVAL (4) | IMPORT (5) | `api/HisImpMest/Import`; chỉ nhận phiếu đang APPROVAL (`HisImpMestCheck.cs:40-42`) |
| IMPORT (5) | APPROVAL (4) | `api/HisImpMest/CancelImport` (gán lại APPROVAL, xóa `IMP_TIME`: `MOS/HisImpMest/Common/UnImport/HisImpMestCancelImport.cs:126-130`; chỉ nhận phiếu đang IMPORT: `HisImpMestCheck.cs:410`) |
| DRAFT, REQUEST, REJECT | (xóa) | `api/HisImpMest/Delete`, `HisImpMestCheck.cs:53-57` |

- Trạng thái tạo mới chỉ được DRAFT hoặc REQUEST, trừ loại `ID__BCT` và phiếu có `CHMS_EXP_MEST_ID` (`HisImpMestCheck.cs:313-324`).
- Ngoại lệ tạo thẳng IMPORT: phiếu nhập `ID__CK` sinh ra trong thực xuất cơ số tủ trực (`MOS/HisExpMest/Base/BaseHandler/Export/ImpMestProcessor.cs:38-39`), xem 4.3.
- Loại `ID__TH` (3) không được đổi trạng thái: "phiếu thu hồi cũ" (`HisImpMestCheck.cs:796-799`); không tìm thấy lệnh nào tạo loại này.
- API: `API/HisImpMestController.cs:63` (UpdateStatus), `:105` (Import), `:126` (CancelImport), `:147` (Delete).
- Màn hình: `FE/HisImportMestMedicine/frmMessage.cs:85-88` (duyệt: gửi `ID__APPROVAL` qua UpdateStatus), `FE/HisImportMestMedicine/UCHisImportMestMedicine_Event.cs:318` (Import), `FE/HisImportMestMedicine/UCHisImportMestMedicine.cs:2233` (CancelImport), `FE/HisImportMestMedicine/UCHisImportMestMedicine_Event.cs:164` (Delete). `FE/ImpMestViewDetail/ImpMestViewDetail/frmImpMestViewDetail.cs:1284` (UpdateStatus), `:1454` (Import). Phiếu thu hồi: `FE/MobaImpMestList/UCMobaImpMestList_Event.cs:281` (Import), `FE/MobaImpMestList/UCMobaImpMestList.cs:2295` (CancelImport).

### 2.2 Tự duyệt, tự nhập

`MOS/HisImpMest/HisImpMestAutoProcess.cs`:
- Điều kiện: có cấu hình `HIS_MEDI_STOCK_IMTY` cho cặp (kho, loại nhập) (`:61-62`) hoặc là chuyển kho tự động (`IsAutoStockTransfer`, `:64`).
- Phiếu đang REQUEST → `AutoApprove` gán APPROVAL qua `HisImpMestUpdateStatus` khi `IS_AUTO_APPROVE = 1` và loại khác `ID__DNTTL` (`:120-134`).
- Phiếu đang APPROVAL → `AutoImport` gọi `HisImpMestImport.Import` khi `IS_AUTO_EXECUTE = 1`, trừ `ID__THT` (`:85-98`).
- Duyệt xong (kể cả do AutoApprove) thì `HisImpMestUpdateStatus.ProcessAuto` lại gọi Import nếu `IS_AUTO_EXECUTE = 1` (`HisImpMestUpdateStatus.cs:150-176`). Vậy REQUEST → APPROVAL → IMPORT có thể xảy ra trong cùng một lệnh tạo phiếu.
- `IsAutoStockTransfer`: chỉ cho `ID__CK`, khi cấu hình `MOS.HIS_MEDI_STOCK.IS_AUTO_TRANSFER` bật và người dùng có quyền cả hai kho (`HisImpMestCheck.cs:1208-1228`).

### 2.3 Thực nhập: lúc tồn kho tăng

`MOS/HisImpMest/Common/Import/HisImpMestImport.cs`:

| # | Bảng | Thao tác | Bằng chứng |
|---|---|---|---|
| 1 | `HIS_PROCESSING_LOCK` | INSERT khóa xử lý theo `IMP_MEST_ID`, xóa ở cuối | `:69, 227-243, 105` |
| 2 | `HIS_IMP_MEST` | UPDATE `IMP_MEST_STT_ID = IMPORT`, `IMP_LOGINNAME`, `IMP_TIME` | `:118-146` |
| 3 | `HIS_IMP_MEST` (phiếu con) | Chỉ khi phiếu là `ID__THT`: chép trạng thái nhập sang các phiếu con, lấy dòng thuốc từ phiếu con | `:149-185` |
| 4 | `HIS_MEDICINE` | Chỉ với loại `TYPE_MUST_CREATE_PACKAGE_IDS`: `UPDATE HIS_MEDICINE SET IMP_TIME = ..., IS_PREGNANT = NULL` | `MOS/HisImpMest/Common/Import/MedicineProcessor.cs:51-61` |
| 5 | `HIS_MEDICINE_BEAN` | INSERT **một bean cho mỗi `MEDICINE_ID`**, `AMOUNT` = tổng `HIS_IMP_MEST_MEDICINE.AMOUNT`, `MEDI_STOCK_ID` = kho nhập; `IS_TH = 1` nếu loại thu hồi, `IS_CK = 1` nếu loại chuyển kho | `MedicineProcessor.cs:63-88` (gán kho :71, IS_TH :72-75, IS_CK :76-79). Ghi qua stored procedure `PKG_INSERT_MEDICINE_BEAN.PRO_EXECUTE` (`MOS/HisMedicineBean/Create/HisMedicineBeanCreateSql.cs:73-80`) |
| 6 | (luồng riêng) | Cập nhật giá bán mới nhất theo loại thuốc | `HisImpMestImport.cs:103, 198-225` |

Điều kiện chặn thực nhập: lô bị khóa (`HIS_MEDICINE.IS_ACTIVE` khác 1) thì dừng (`MedicineProcessor.cs:43-48`); kho bị khóa, có kỳ kiểm kê, phiếu thuộc phiếu tổng hợp... (`HisImpMestImport.cs:68-78`).

**Kết luận theo mã:** tồn kho (bean có `MEDI_STOCK_ID`) chỉ xuất hiện ở bước thực nhập; tạo phiếu, duyệt phiếu không ghi `HIS_MEDICINE_BEAN`. Ngoại lệ: bào chế (1.3) và nhập chuyển kho cơ số tủ trực (4.3) tạo bean ngay trong lệnh của chúng.

### 2.4 "Tạo lô mới" và "cộng vào lô cũ"

| Loại nhập | Lô | Bằng chứng |
|---|---|---|
| NCC, DK, KK, KHAC | Lô mới, tạo lúc tạo phiếu | mục 1.1 |
| KK do duyệt kỳ kiểm kê / kiểm kê kho | Lô mới, chép thông tin từ lô cũ (hạn dùng, số lô, giá, giá bán theo đối tượng) với số lượng chênh lệch | `MOS/HisMediStockPeriod/Approve/HisMediStockPeriodApprove.cs:209-260` |
| BCT (bào chế) | Lô mới | mục 1.3 |
| HM | Thuộc nhóm tạo lô, nhưng lệnh `DonationCreate` chỉ có `BloodProcessor` (không tạo thuốc) | `MOS/HisImpMest/Other/Donation/Create/HisImpMestDonationCreate.cs:116`; thư mục `Other/Donation/Create/` chỉ có `BloodProcessor.cs` |
| CK, BCS, BL | Dùng lại `MEDICINE_ID` của dòng xuất chuyển kho | `MOS/HisImpMest/Chms/MedicineProcessor.cs:42`; `MOS/HisExpMest/Base/BaseHandler/Export/ImpMedicineProcessor.cs:48` |
| DNTTL, DTTTL, DMTL, HPTL, BTL, DONKTL | Dùng lại `MEDICINE_ID` của dòng xuất bị trả | `MOS/HisImpMest/Moba/Pres/ImpMestMedicineProcessor.cs:124-128`; `MOS/HisImpMest/Moba/OutPres/ImpMestMedicineProcessor.cs:113-115` |
| THT | Không có dòng riêng, dùng dòng của phiếu con | `HisImpMestImport.cs:182-183` |

Với nhóm dùng lại lô, thực nhập vẫn **tạo bean mới** (không cộng vào bean cũ): mục 2.3 dòng 5.

### 2.5 Hủy thực nhập

`MOS/HisImpMest/Common/UnImport/HisImpMestCancelImport.cs` (API `API/HisImpMestController.cs:126`):
- Chỉ các loại trong `allowedCancelImportType` (`HisImpMestCheck.cs:85-102`): DK, KHAC, KK, NCC, BCS, CK, DTTTL, HPTL, DMTL, DNTTL, BL, BTL, DONKTL, HM, TSD.
- Kiểm tra lô chưa bị xuất đi (`CheckCorrectImpExpMedicine`, `MOS/HisImpMest/Common/UnImport/MedicineProcessor.cs:70-74`), tách đúng số lượng bean trong kho (`:82-87`), rồi `HisMedicineBeanUnimport`: `UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 1, MEDI_STOCK_ID = NULL` (`MOS/HisMedicineBean/Handle/HisMedicineBeanUnimport.cs:37`).
- Với loại tạo lô: trả `HIS_MEDICINE.IMP_TIME = NULL, IS_PREGNANT = 1` (`UnImport/MedicineProcessor.cs:94-110`).
- Phiếu về APPROVAL (`HisImpMestCancelImport.cs:126-130`).
- Phiếu `THT` dùng lệnh riêng `api/HisImpMest/AggrUnimport` (`API/HisImpMestControllerAggr.cs:101`; màn hình `FE/AggrImpMestList/UCAggrImpMestList.cs:1208`).

### 2.6 Xóa phiếu nhập (chưa thực nhập)

`MOS/HisImpMest/Common/Delete/HisImpMestTruncate.cs:89-121`, chỉ khi DRAFT/REQUEST/REJECT. `MOS/HisImpMest/Common/Delete/MedicineProcessor.cs`:
- Luôn `DELETE HIS_IMP_MEST_MEDICINE` (`:103-104`).
- Loại tạo lô: `DELETE HIS_MEDICINE_BEAN WHERE MEDICINE_ID IN ...` (`:107-110`), `DELETE HIS_MEDICINE_PATY` (`:130-131`), `DELETE HIS_MEDICINE` (`:151-152`). Lô biến mất hoàn toàn.
- Loại chuyển kho: bỏ liên kết `HIS_EXP_MEST_MEDICINE.CK_IMP_MEST_MEDICINE_ID` (`:64-88`).
- Loại thu hồi và DONKTL: trả lại `TH_AMOUNT` của dòng xuất (`:49-51, 155+`).

---

## Chặng 3. Tồn kho: `HIS_MEDICINE_BEAN`

### 3.1 Cấu trúc theo mô hình bảng

`EF/HIS_MEDICINE_BEAN.cs:22-56`. Các cột dùng trong luồng:

| Cột | Dòng | Vai trò theo mã |
|---|---|---|
| `MEDICINE_ID` | 32 | Lô |
| `AMOUNT` | 33 | Số lượng của bean |
| `MEDI_STOCK_ID` | 34 | Kho đang giữ. `NULL` = bean đã ra khỏi kho (thực xuất 5.2, hủy nhập 2.5) |
| `IS_ACTIVE` | 29 | 1 = khả dụng; 0 = đã bị giữ chỗ / gắn phiếu / khóa |
| `EXP_MEST_MEDICINE_ID` | 38 | Dòng phiếu xuất đang giữ bean |
| `SESSION_KEY`, `SESSION_TIME` | 44-45 | Giữ chỗ theo phiên kê đơn / bán |
| `DETACH_KEY`, `DETACH_AMOUNT` | 39-40 | Yêu cầu tách bean |
| `IS_TH`, `IS_CK` | 41-42 | Bean sinh ra từ nhập thu hồi / nhập chuyển kho |
| `IS_USE` | 43 | Đặt = 1 trong `HisMedicineBeanLock` (`MOS/HisMedicineBean/Handle/HisMedicineBeanLock.cs:36`) |
| `LOCKING_REASON` | 56 | Lý do khóa lô |
| `TDL_MEDICINE_*` | 46-55 | Dữ liệu chép từ lô (giá, hạn dùng, thời gian nhập) để sắp xếp khi tách |

### 3.2 Các thao tác trên bean

| Thao tác | SQL / cơ chế | Bằng chứng |
|---|---|---|
| Tạo (thực nhập, hủy thực xuất) | `PKG_INSERT_MEDICINE_BEAN.PRO_EXECUTE` | `MOS/HisMedicineBean/Create/HisMedicineBeanCreateSql.cs:73-80` |
| Tạo (bào chế) | `HisMedicineBeanDAO.Create` | `MOS/HisMedicineBean/Create/HisMedicineBeanCreate.cs:36`; gọi từ `MOS/HisDispense/Handler/Confirm/ImpMestProcessor.cs:109` |
| Giữ chỗ khi kê đơn / bán | stored procedure `PKG_TAKE_MEDICINE_BEAN.PRO_EXECUTE` với `P_SESSION_KEY` | `MOS/HisMedicineBean/Handle/HisMedicineBeanTake.cs:69, 87-106`; API `API/HisMedicineBeanController.cs:83` (Take), `:104` (TakeList), `:125` (TakeByMedicine) |
| Nhả giữ chỗ | `SET SESSION_KEY = NULL, IS_ACTIVE = 1 WHERE ... SESSION_KEY = ...` | `MOS/HisMedicineBean/Handle/HisMedicineBeanRelease.cs:53-67, 100-102`; API `API/HisMedicineBeanController.cs:167` (Release), `:188` (ReleaseAll) |
| Tách theo loại thuốc / theo lô | Chọn bean (lọc kho, lô đang hoạt động, hạn dùng nếu có), sắp ưu tiên theo cấu hình `EXPORT_OPTION` (thời gian nhập hoặc hạn dùng), bean lớn hơn phần cần thì ghi `DETACH_KEY/DETACH_AMOUNT`, bean vừa đủ thì khóa | `MOS/HisMedicineBean/Handle/HisMedicineBeanSplit.cs:352-420` (sắp xếp :372-391, tách/khóa :406-415), lọc :507-515, :535-541 |
| Khóa bean | `SET IS_ACTIVE = 0, IS_USE = 1` | `HisMedicineBeanLock.cs:36` |
| Gắn bean vào dòng xuất | `SET SESSION_KEY = NULL, SESSION_TIME = NULL, IS_ACTIVE = 0, EXP_MEST_MEDICINE_ID = :id` | `MOS/HisMedicineBean/Handle/HisMedicineBeanAddToExpMest.cs:40`; cùng câu lệnh ở `MOS/HisExpMestMedicine/HisExpMestMedicineMaker.cs:364`, `MOS/HisExpMest/Other/Create/MedicineProcessor.cs:100` |
| Mở khóa | `SET IS_ACTIVE = 1, EXP_MEST_MEDICINE_ID = NULL` | `MOS/HisMedicineBean/Handle/HisMedicineBeanUnlock.cs:36`; theo dòng xuất `HisMedicineBeanUnlockByExpMest.cs:34` |
| Thực xuất (ra khỏi kho) | `SET IS_ACTIVE = 1, MEDI_STOCK_ID = NULL, EXP_MEST_MEDICINE_ID = NULL WHERE MEDI_STOCK_ID = :kho AND EXP_MEST_MEDICINE_ID IN (...)` | `MOS/HisMedicineBean/Handle/HisMedicineBeanExport.cs:31-32` |
| Hủy thực xuất | Tạo bean **mới** ở kho, `IS_ACTIVE = 0`, `EXP_MEST_MEDICINE_ID` = dòng xuất cũ | `MOS/HisMedicineBean/Handle/HisMedicineBeanUnexport.cs:45-60` |
| Hủy thực nhập | `SET IS_ACTIVE = 1, MEDI_STOCK_ID = NULL` | `HisMedicineBeanUnimport.cs:37` |

Bean không bị xóa khi ra khỏi kho; nó chỉ mất `MEDI_STOCK_ID`. `DELETE HIS_MEDICINE_BEAN` chỉ gặp khi xóa phiếu nhập loại tạo lô (2.6), khi sửa phiếu nhập NCC bỏ dòng (`MOS/HisImpMest/Manu/Update/MedicineProcessor.cs:380`), và trong rollback.

### 3.3 Đối chiếu tồn với sổ nhập-xuất

`api/HisMedicine/ReturnAvailable` (`API/HisMedicineController.cs:197` → `MOS/HisMedicine/HisMedicineReturnAvailable.cs:30`): so tổng bean trong kho (`:176`) với tổng nhập đã thực nhập (`:220`, điều kiện `IMP_MEST_STT_ID = 5`) trừ tổng xuất `IS_EXPORT = 1` (`:198`); nếu bean dư thì giảm `AMOUNT` hoặc đưa bean ra khỏi kho (`MEDI_STOCK_ID = null`) (`:79-110, 141-154`). Màn hình: `FE/MediStockSummary/RequestUriStore.cs:26`.

---

## Chặng 4. Di chuyển giữa các kho

Nguyên tắc chung theo mã: kho xuất đẩy bean ra khỏi kho khi thực xuất (5.2); kho nhập tạo bean mới `IS_CK = 1` cùng `MEDICINE_ID` khi thực nhập (2.3). Dòng xuất và dòng nhập nối qua `HIS_EXP_MEST_MEDICINE.CK_IMP_MEST_MEDICINE_ID` (`EF/HIS_EXP_MEST_MEDICINE.cs:44`).

### 4.1 Chuyển kho thường (`EXP ID__CK` → `IMP ID__CK`)

1. Tạo phiếu xuất: `FE/ExpMestChmsCreate/UCExpMestChmsCreate__Plus__Button.cs:653` gọi `api/HisExpMest/ChmsCreate` (`API/HisExpMestControllerChms.cs:16`). `MOS/HisExpMest/Chms/CreateChms/HisExpMestChmsCreate.cs:85-93`: loại `ID__CK` (chú thích "xuat chuyen kho"), REQUEST, `IMP_MEDI_STOCK_ID` = kho nhận.
   - Yêu cầu theo loại thuốc: chỉ tạo `HIS_EXP_MEST_METY_REQ` (`.../CreateChms/MedicineProcessor.cs:43-49`); bean được tách khi duyệt (5.1).
   - Yêu cầu theo lô cụ thể (`IS_REQUEST_BY_PACKAGE = 1`, `HisExpMestChmsCreate.cs:83, 95-98`): tách bean và tạo `HIS_EXP_MEST_MEDICINE` ngay (`MedicineProcessor.cs:51-99`), gắn bean (`:147-148`).
2. Duyệt, thực xuất ở kho xuất: 5.1, 5.2.
3. Phiếu nhập ở kho nhận:
   - Tự tạo khi thực xuất: `MOS/HisExpMest/Common/Export/ImportAutoProcessor.cs:43-95`, áp cho CK/BCS/BL; với CK/BCS cần kho nhận bật `IS_AUTO_CREATE_CHMS_IMP` (`:60-63`) trừ khi là chuyển kho tự động. Loại nhập theo loại xuất: CK→CK, BCS→BCS, còn lại BL (`:69-80`); REQUEST, `CHMS_EXP_MEST_ID` (`:85-87`).
   - Hoặc tạo tay: `FE/ImpMestChmsCreate/frmImpMestChmsCreate.cs:691` gọi `api/HisImpMest/ChmsCreate` (`API/HisImpMestControllerChms.cs:17`).
   - Cả hai đi qua `MOS/HisImpMest/Chms/HisImpMestChmsCreate.cs`: phiếu xuất phải DONE (trừ BCS) (`MOS/HisImpMest/Chms/HisImpMestChmsCheck.cs:116`); tạo `HIS_IMP_MEST_MEDICINE` theo `MEDICINE_ID` của dòng xuất và ghi `CK_IMP_MEST_MEDICINE_ID` (`MOS/HisImpMest/Chms/MedicineProcessor.cs:42-61`); gọi tự duyệt/tự nhập (`HisImpMestChmsCreate.cs:145`).
4. Thực nhập ở kho nhận: 2.3 (bean `IS_CK = 1`).
5. Quay ngược: không hủy thực xuất được phiếu CK/BCS đã có phiếu nhập (`MOS/HisExpMest/Common/Unexport/HisExpMestUnexportCheck.cs:213-225`). Phải hủy nhập (2.5) rồi xóa phiếu nhập (2.6) trước. Màn hình danh sách xuất chuyển kho có cả các nút này: `FE/HisExportChmsList/UCHisExportChmsList.cs:2017` (CancelImport), `:2218` (Delete), `:2338` (Import), `:1294` (Unexport).

### 4.2 Bù cơ số (`EXP ID__BCS` → `IMP ID__BCS`)

- Tạo: `api/HisExpMest/BcsCreate` (`API/HisExpMestControllerChms.cs:58`; màn hình `FE/ExpMestBCSCreate/Run/UCExpMestBCSCreate.cs:547`), `BaseCompensationCreate` (`FE/BaseCompensationCreate/UCBaseCompensationCreate.cs:997`), `CompensationByBaseCreate` (`FE/CompensationByBaseCreate/UCCompensationByBaseCreate.cs:1071`). Gán loại BCS: `MOS/HisExpMest/Bcs/ByPrescription/ByType/HisExpMestBcsCreate.cs:86`, `.../ByPackage/HisExpMestBcsCreate.cs:94`, `MOS/HisExpMest/Bcs/ByPrescriptionDetail/Create/HisExpMestBaseCompensationCreate.cs:214`, `MOS/HisExpMest/Bcs/ByBase/Create/HisExpMestCompensationByBaseCreate.cs:213`.
- Khi duyệt BCS có thể lọc bỏ thuốc hết hạn (xem 7.3) (`MOS/HisExpMest/Common/Approve/MedicineProcessor.cs:73-75`).
- Phần nhập: cùng cơ chế 4.1 bước 3-4.

### 4.3 Tăng/giảm cơ số tủ trực (`EXP ID__CK` + `IMP ID__CK` tạo thẳng IMPORT)

- Màn hình `FE/RadixChangeCabinet/UCRadixChangeCabinet.cs:1412` (`BaseAdditionCreate`), `:1399` (`BaseReductionCreate`); thực xuất `FE/HisRadixChangeCabinetList/UCHisRadixChangeCabinet_Event.cs:293` (`BaseExport`).
- API `API/HisExpMestController.cs:360, 381, 613`.
- Phiếu xuất loại CK (`MOS/HisExpMest/Base/BaseAddition/Create/ExpMestProcessor.cs:33`, `.../BaseReduction/Create/ExpMestProcessor.cs:33`).
- Khi `BaseExport`: tạo phiếu nhập CK đã ở trạng thái IMPORT, có `IMP_TIME` (`MOS/HisExpMest/Base/BaseHandler/Export/ImpMestProcessor.cs:35-43`), tạo `HIS_IMP_MEST_MEDICINE` và bean `IS_CK = 1` ở kho nhận ngay trong lệnh (`.../Export/ImpMedicineProcessor.cs:47-78, 95-109`; bean ghi qua `HisMedicineBeanCreateSql`, `:28`).
- Hủy: `api/HisExpMest/BaseUnexport` (`API/HisExpMestController.cs:634`; màn hình `FE/HisRadixChangeCabinetList/UCHisRadixChangeCabinet.cs:1908`). Chưa lần theo chi tiết bảng ghi của lệnh này.

### 4.4 Bù lẻ (`EXP ID__BL` → `IMP ID__BL`)

- Phiếu xuất BL sinh ra khi duyệt phiếu lĩnh có phần lẻ: `MOS/HisExpMest/Aggr/Approve/OddMedicineProcessor.cs:137`.
- Phiếu nhập BL sinh ra khi thực xuất phiếu lĩnh: `MOS/HisExpMest/Aggr/Export/AutoProcessor.cs:59`, `.../Aggr/Export/ImportAutoProcessor.cs:53`; hoặc từ thực xuất chung (`MOS/HisExpMest/Common/Export/ImportAutoProcessor.cs:77-80`).
- Chi tiết điều kiện tính phần lẻ chưa lần theo.

---

## Chặng 5. Ra khỏi kho

### 5.1 Duyệt phiếu xuất: bean bị khóa vào phiếu

`api/HisExpMest/Approve` (`API/HisExpMestController.cs:106` → `MOS/HisExpMest/Common/Approve/HisExpMestApprove.cs:80`):
- Trạng thái → EXECUTE (`:303-311`).
- Loại có yêu cầu (`HAS_REQ_EXP_MEST_TYPE_IDs` = CK, HPKP, BCS, DM: `MOS/HisExpMest/Common/HisExpMestConstant.cs:12-17`) và không yêu cầu theo lô: **lúc duyệt mới tách bean** và tạo `HIS_EXP_MEST_MEDICINE` (`MOS/HisExpMest/Common/Approve/MedicineProcessor.cs:48-51, 68-86` → `MOS/HisExpMestMedicine/HisExpMestMedicineMaker.cs:136-210, 338-342`), gắn bean `IS_ACTIVE = 0, EXP_MEST_MEDICINE_ID` (`HisExpMestMedicineMaker.cs:356-364`).
- Các loại còn lại (`NOT_HAS_REQ_EXP_MEST_TYPE_IDs` = BAN, DPK, DTT, KHAC, TNCC, VITAMINA, VACCIN, TEST: `HisExpMestConstant.cs:20-30`): dòng xuất và bean đã gắn từ lúc tạo phiếu; duyệt chỉ ghi thông tin duyệt (`Approve/MedicineProcessor.cs:53-56, 112+`).
- Tự duyệt / tự xuất theo `HIS_MEDI_STOCK_EXTY`: `MOS/HisExpMest/Common/Auto/HisExpMestAutoProcess.cs:91-93, 127-186`; sau duyệt có `ExportAutoProcessor` (`HisExpMestApprove.cs:353-365`).
- Màn hình: `FE/HisExportMestMedicine/UCHisExportMestMedicine.cs:4084`, `FE/ExpMestViewDetail/ExpMestViewDetail/frmExpMestViewDetail.cs:1242`, `FE/HisExportChmsList/UCHisExportChmsList_Event.cs:242`...

### 5.2 Thực xuất: bean rời kho

`api/HisExpMest/Export` (`API/HisExpMestController.cs:85`; hằng `UriStore:711`; màn hình `FE/HisExportMestMedicine/UCHisExportMestMedicine.cs:4492`, `FE/ChmsExpMestList/UCChmsExpMestList_Event.cs:281`, `FE/DepaExpMestList/UCDepaExpMestList_Event.cs:280`) → `MOS/HisExpMest/Common/Export/HisExpMestExport.cs`:

| # | Bảng | Thao tác | Bằng chứng |
|---|---|---|---|
| 1 | `HIS_MEDICINE_BEAN` | `HisMedicineBeanExport.GenSql`: `MEDI_STOCK_ID = NULL, IS_ACTIVE = 1, EXP_MEST_MEDICINE_ID = NULL` | `MOS/HisExpMest/Common/Export/MedicineProcessor.cs:62-67` → `HisMedicineBeanExport.cs:31-32` |
| 2 | `HIS_EXP_MEST_MEDICINE` | `SET IS_EXPORT = 1` | `Export/MedicineProcessor.cs:76` |
| 3 | `HIS_EXP_MEST` | `EXP_MEST_STT_ID = DONE` khi đã xuất đủ, `FINISH_TIME` | `HisExpMestExport.cs:223-240` |
| 4 | `HIS_IMP_MEST` (kho nhận) | Tự tạo phiếu nhập cho CK/BCS/BL | `HisExpMestExport.cs:161` → mục 4.1 bước 3 |

Phiếu bán tự duyệt-xuất khi tạo: bean được đưa thẳng ra khỏi kho bằng `MEDI_STOCK_ID = NULL` mà không qua `HisMedicineBeanExport` (`MOS/HisExpMest/Sale/Create/MedicineProcessor.cs:221-224`).

### 5.3 Các loại phiếu xuất có lệnh tạo trong MOS

| Loại | Chú thích / nghĩa theo mã | Lệnh tạo (gán loại) | API | Màn hình |
|---|---|---|---|---|
| DPK (1), DTT (11), DDT (9), DM (12) | Đơn bệnh nhân. Đã có trong `buoc-04-05-thuoc.md` | `MOS/HisServiceReq/Prescription/...` (`InPatient/Create/HisExpMestProcessor.cs:72` DDT; `Subclinical/CreateByConfig/HisExpMestProcessor.cs:46, 50`; `Blood/Create/HisExpMestMaker.cs:33` DM) | `api/HisServiceReq/...PresCreate` | AssignPrescription* |
| PL (7) | Phiếu lĩnh tổng hợp đơn điều trị | `MOS/HisExpMest/Aggr/Create/HisExpMestAggrCreate.cs:113` | `API/HisExpMestControllerAggr.cs:16` | `FE/ExpMestAggregate/Run/UCExpMestAggregate.cs:702` |
| THPK (15) | Tổng hợp đơn phòng khám | `MOS/HisExpMest/AggrExam/Create/HisExpMestAggrExamCreate.cs:109` | `API/HisExpMestControllerAggrExam.cs:16` | `FE/ExpMestAggrExam/Run/UCExpMestAggrExam.cs:545` |
| HPKP (2) | "hao phi khoa phong" | `MOS/HisExpMest/Depa/HisExpMestDepaCreate.cs:79` | `API/HisExpMestControllerDepa.cs:16` | `FE/ExpMestDepaCreate/UCExpMestDepaCreate__Plus__Button.cs:261` |
| CK (3) | "xuat chuyen kho" | mục 4.1, 4.3 | | |
| BCS (5) | "xuat Bu co so" | mục 4.2 | | |
| BL (13) | Bù lẻ | mục 4.4 | | |
| TNCC (4) | "xuat tra NCC" | `MOS/HisExpMest/Manu/Create/HisExpMestProcessor.cs:32` | `API/HisExpMestControllerManu.cs:16` | `FE/ManuExpMestCreate/frmManuExpMestCreate.cs:903` |
| BAN (8) | "xuat ban" | `MOS/HisExpMest/Sale/Create/HisExpMestProcessor.cs:55`; cũng tạo tự động từ đơn: `MOS/HisServiceReq/Prescription/OutPatient/Create/SaleExpMest/HisExpMestProcessor.cs:42` | `API/HisExpMestControllerSale.cs:17` | `FE/ExpMestSaleCreate/UCExpMestSaleCreate___Proccess.cs:246` |
| KHAC (10) | "Xuat khac (hao phi, kiem ke, thanh ly)"; có `EXP_MEST_REASON_ID` | `MOS/HisExpMest/Other/Create/HisExpMestProcessor.cs:34-37`; chú thích `MOS/HisExpMest/Other/Create/HisExpMestOtherCreate.cs:22` | `API/HisExpMestControllerOther.cs:16` | `FE/ExpMestOtherExport/UCExpMestOtherExport_Plus_Button.cs:279` |
| KHAC (10) do kiểm kê | Phần thiếu khi duyệt kỳ kiểm kê / kiểm kê kho | `MOS/HisMediStockPeriod/Approve/ExpMestProcessor.cs:39-40`; `MOS/HisMediStock/Inventory/ExpMestProcessor.cs:39-40` | `API/HisMediStockPeriodController.cs:145`; `API/HisMediStockController.cs:189` | `FE/MediStockPeriod/Popup/frmApproval.cs:105` |
| BCT (14) | Nguyên liệu bào chế | mục 1.3 | | |
| VITAMINA (16) | | `MOS/HisExpMest/VitaminA/Create/ExpMestProcessor.cs:35` | `API/HisExpMestControllerVitaminA.cs:16` | `FE/ExpMestVitaminA/frmExpMestVitaminA.cs:310` |
| VACCIN (17) | | `MOS/HisVaccination/Assign/Create/HisExpMestProcessor.cs:45` | | |
| TEST (18) | "xuat hoa chat XN" | `MOS/HisExpMest/Test/HisExpMestProcessor.cs:40` | `API/HisExpMestControllerTest.cs:16` | `FE/HisExpMestLaboratory/HisExpMestLaboratory/FormLaboratory.cs:368` |

Với TNCC và KHAC, bean được tách và gắn ngay khi tạo phiếu (`MOS/HisExpMest/Manu/Create/MedicineProcessor.cs:36, 100`; `MOS/HisExpMest/Other/Create/MedicineProcessor.cs:36, 100`); cả hai tạo ở REQUEST rồi gọi tự duyệt (`HisExpMestManuCreate.cs:201`, `HisExpMestOtherCreate.cs:205`).

Kiểm kê: duyệt kỳ kiểm kê so `INVENTORY_AMOUNT` với `VIR_END_AMOUNT` của từng lô: thiếu thì đưa vào phiếu xuất KHAC, thừa thì phiếu nhập KK lô mới (`MOS/HisMediStockPeriod/Approve/HisMediStockPeriodApprove.cs:211-234`). Cả hai phiếu tạo ở REQUEST (`.../Approve/ExpMestProcessor.cs:40`, `.../Approve/ImpMestProcessor.cs:33`); phiếu xuất KHAC tách và gắn bean ngay (`.../Approve/ExpMedicineProcessor.cs:34, 103`). Kiểm kê kho trực tiếp (`HisMediStock/Inventory`) làm tương tự (`MOS/HisMediStock/Inventory/HisMediStockInventory.cs:69-94`).

---

## Chặng 6. Quay ngược

### 6.1 Bệnh nhân trả lại / thu hồi (phiếu nhập thu hồi)

| Lệnh API | Phiếu xuất gốc phải là | Loại nhập | Bằng chứng | Màn hình |
|---|---|---|---|---|
| `MobaPresCreate` (`API/HisImpMestControllerMoba.cs:17`) | DTT → DTTTL; DDT → DNTTL | DTTTL / DNTTL | `MOS/HisImpMest/Moba/HisImpMestMobaCheck.cs:154-193` | `FE/MobaPrescriptionCreate/frmMobaPrescriptionCreate.cs:1000`, `FE/MobaCabinetCreate/frmMobaCabinetCreate.cs:1087` |
| `MobaPresCabinetCreate` (`:122`) | | DTTTL | `MOS/HisImpMest/Moba/PresCabinet/ImpMestProcessor.cs:40` | `FE/MobaCabinetCreate/frmMobaCabinetCreate.cs:1065` |
| `MobaBloodCreate` (`:38`) | DM | DMTL | `HisImpMestMobaCheck.cs:209-214` | |
| `MobaDepaCreate` (`:59`) | HPKP | HPTL | `HisImpMestMobaCheck.cs:229-234` | `FE/MobaDepaCreate/RequestUri.cs:28` |
| `MobaSaleCreate` (`:80`) | BAN | BTL | `HisImpMestMobaCheck.cs:249-254` | `FE/MobaSaleCreate/RequestUri.cs:28` |
| `MobaOutPresCreate` (`:101`) | y lệnh `SERVICE_REQ_TYPE = ID__DONK` | DONKTL | `MOS/HisImpMest/Moba/OutPres/HisImpMestMobaOutPresCheck.cs:90`; loại `.../OutPres/HisImpMestMobaOutPresCreate.cs:117` | `FE/MobaExamPresCreate/frmImpMobaCreate.cs:827` |

Ghi bảng (đơn nội trú/tủ trực, `MOS/HisImpMest/Moba/Pres/`):
- Phiếu xuất gốc phải DONE (`HisImpMestMobaCheck.cs:119-123`); phiếu nhập ghi `MOBA_EXP_MEST_ID` và kho nhận = kho xuất gốc trừ khi client chọn kho khác (`:124-131`).
- `HIS_IMP_MEST` REQUEST (`Pres/HisImpMestMobaPresCreate.cs:141-146`).
- `HIS_EXP_MEST_MEDICINE.TH_AMOUNT += số trả`, không được vượt `AMOUNT - TH_AMOUNT` (`Pres/ImpMestMedicineProcessor.cs:52, 92`).
- `HIS_SERE_SERV.AMOUNT` giảm tương ứng (`Pres/ImpMestMedicineProcessor.cs:109-120`; ghi ở `Pres/SereServProcessor.cs:30+`).
- `HIS_IMP_MEST_MEDICINE` cùng `MEDICINE_ID` với dòng xuất, `TH_EXP_MEST_MEDICINE_ID` (`Pres/ImpMestMedicineProcessor.cs:124-128`).
- Gọi tự duyệt/tự nhập (`HisImpMestMobaPresCreate.cs:161`). Tự duyệt không áp cho DNTTL (`HisImpMestAutoProcess.cs:128`).
- Thuốc **chỉ về lại kho khi thực nhập**: bean mới `IS_TH = 1` tại kho nhận (2.3).
- Phiếu tổng hợp trả `ID__THT`: `api/HisImpMest/AggrCreate` (`MOS/HisImpMest/Aggr/Create/HisImpMestAggrCreate.cs:136, 166`; màn hình `FE/AggrMobaImpMests/frmAggrMobaImpMests.cs:290`), duyệt `AggrApprove` (`FE/ApproveMobaImpMest/frmApproveMobaImpMest.cs:771`), thực nhập qua `Import` chép trạng thái xuống các phiếu con (`HisImpMestImport.cs:149-185`).
- Đã có phiếu thu hồi thì không hủy thực xuất phiếu gốc được (`HisExpMestUnexportCheck.cs:187-196`).

### 6.2 Hủy thực xuất

`api/HisExpMest/Unexport` (`API/HisExpMestController.cs:169`; màn hình `FE/HisExportMestMedicine/ExpMestRestoreStockWorker.cs:138`, `FE/HisExportChmsList/UCHisExportChmsList.cs:1294`) → `MOS/HisExpMest/Common/Unexport/HisExpMestUnexport.cs`:
- Phiếu phải DONE (`HisExpMestUnexportCheck.cs:60`); không có phiếu thu hồi (`:92`), không có phiếu nhập chuyển kho cho CK/BCS (`:93`), không có kỳ kiểm kê, chưa có biên lai... (`HisExpMestUnexport.cs:89-105`).
- `HisMedicineBeanUnexport` tạo bean **mới** ở kho xuất, `IS_ACTIVE = 0`, gắn lại vào dòng xuất cũ (`Unexport/MedicineProcessor.cs:64-68` → `HisMedicineBeanUnexport.cs:45-60`). Bean cũ (đã `MEDI_STOCK_ID = NULL`) không được dùng lại.
- `HIS_EXP_MEST_MEDICINE.IS_EXPORT = NULL` (`Unexport/MedicineProcessor.cs:91`).
- Trạng thái phiếu sau hủy: xem `buoc-04-05-thuoc.md` (mã chung không gán trạng thái đích).

### 6.3 Hủy duyệt, từ chối, xóa phiếu xuất, "không lấy"

| Lệnh | Bean | Bằng chứng |
|---|---|---|
| `Unapprove` (`API/HisExpMestController.cs:148`) | Loại có yêu cầu: mở khóa bean, xóa mềm dòng xuất (`IS_DELETE = 1, EXP_MEST_ID = NULL, MEDICINE_ID = NULL`) | `MOS/HisExpMest/Common/Unapprove/MedicineProcessor.cs:51, 82-86` |
| `Delete` (`API/HisExpMestController.cs:274`; hằng `UriStore:312`) | `SET IS_ACTIVE = 1, EXP_MEST_MEDICINE_ID = NULL`, xóa mềm dòng xuất. Chỉ khi DRAFT/REQUEST/REJECT | `MOS/HisExpMest/Common/Delete/MedicineProcessor.cs:53-55`; `MOS/HisExpMest/Common/HisExpMestCheck.cs:34-37` |
| `NotTaken` (`API/HisExpMestControllerSale.cs:59`; màn hình `FE/HisExportMestMedicine/UCHisExportMestMedicine.cs:5274`) | `SET IS_ACTIVE = 1, EXP_MEST_MEDICINE_ID = NULL`, phiếu `IS_NOT_TAKEN = 1` | `MOS/HisExpMest/Common/NotTaken/MedicineProcessor.cs:28`; `.../NotTaken/HisExpMestNotTaken.cs:126` |
| Job tự đặt "không lấy" | Đánh dấu theo cấu hình `EXP_MEST_TYPE_CODES_WHEN_AUTO_SET_IS_NOT_TAKEN` | `QZ/MediStock/AutoSetIsNotTakenJob.cs:20` → `MOS/HisExpMest/Common/Auto/HisExpMestAutoSetIsNotTaken.cs:57-89` |
| `ApproveNotTaken` (`API/HisExpMestController.cs:338`) | `SET IS_ACTIVE = 1, EXP_MEST_MEDICINE_ID = NULL` | `MOS/HisExpMest/Common/ApproveNotTaken/MedicineProcessor.cs:27` |
| Nhả giữ chỗ kê đơn | `Release`, `ReleaseAll` | 3.2 |

### 6.4 Hủy thực nhập, xóa phiếu nhập

Mục 2.5 và 2.6.

---

## Chặng 7. Điểm kết thúc

### 7.1 Dùng cho bệnh nhân (`IS_USED`)

- Cột ở dòng xuất, không ở lô hay bean: `HIS_EXP_MEST_MEDICINE.IS_USED`, `USED_TIME`, và theo buổi `MORNING_IS_USED`... (`EF/HIS_EXP_MEST_MEDICINE.cs:87, 102-105`).
- `api/HisExpMestMedicine/Used` (`API/HisExpMestMedicineController.cs:104`) → `MOS/HisExpMestMedicine/IsUsed/HisExpMestMedicineUpdateIsUsed.cs:32-62`: chỉ khi dòng đã thực xuất `IS_EXPORT = 1` (`MOS/HisExpMestMedicine/IsUsed/HisExpMestMedicineUpdateIsUsedCheck.cs:28-36`); đặt `IS_USED = 1` khi mọi buổi có liều đã dùng (`HisExpMestMedicineUpdateIsUsed.cs:65-165`). `Unused` (`API/...:125`) đặt lại `NULL` (`:200-210`).
- Theo phiếu: `api/HisExpMest/UsedList`, `UnUsedList` (`API/HisExpMestController.cs:844, 865` → `MOS/HisExpMest/Common/IsUsed/HisExpMestUsedUpdate.cs:105, 129`).
- Kê đơn nội trú có `UsedTime` thì đặt luôn `IS_USED = 1` lúc tạo (`MOS/HisServiceReq/Prescription/InPatient/Create/MedicineProcessor.cs:355-358`).
- Màn hình: `FE/MedicineIsUsedPatient/MedicineIsUsedPatient/frmMedicineIsUsedPatient.cs:690` (Used), `:698` (Unused), `:971` (UsedList), `:979` (UnUsedList).
- `IS_USED` không chạm `HIS_MEDICINE_BEAN`: bean đã rời kho từ lúc thực xuất (5.2).

### 7.2 Xuất ra khỏi hệ thống kho

Theo mã, thuốc rời kho vĩnh viễn khi thực xuất một phiếu không sinh phiếu nhập ở kho khác: đơn bệnh nhân, phiếu lĩnh, HPKP, BAN, TNCC, KHAC (gồm hao phí, kiểm kê thiếu, thanh lý theo chú thích), VITAMINA, VACCIN, TEST, BCT. Trạng thái cuối là bean `MEDI_STOCK_ID = NULL` (`HisMedicineBeanExport.cs:31`) và `HIS_EXP_MEST_MEDICINE.IS_EXPORT = 1`.

**Không có loại phiếu xuất riêng cho "hủy" hay "thanh lý"**: danh mục `HIS_EXP_MEST_TYPE` trong DLL không có tên như vậy; lần duy nhất chữ "thanh ly" xuất hiện trong MOS.MANAGER là chú thích của xuất khác (`MOS/HisExpMest/Other/Create/HisExpMestOtherCreate.cs:22`, `.../Other/Update/HisExpMestOtherUpdate.cs:23`). Phân biệt hủy / thanh lý / hao phí chỉ có thể qua `HIS_EXP_MEST.EXP_MEST_REASON_ID` (`MOS/HisExpMest/Other/Create/HisExpMestProcessor.cs:34`); bảng lý do có cột `IS_DEPA`, `IS_ODD` (`EF/HIS_EXP_MEST_REASON.cs:35-36`), không có cột đánh dấu hủy.

### 7.3 Hết hạn dùng

- Không có job nào xử lý thuốc hết hạn: các job kho trong `QZ/MediStock/` chỉ là `AutoSetIsNotTakenJob`, `MediStockPeriodJob` (`HisMediStockPeriodAutoCreate`), `RefreshStatusJob` (nạp lại cấu hình kho, `QZ/MediStock/RefreshStatusJob.cs:17`).
- Hạn dùng chỉ là **bộ lọc khi tách bean**: cấu hình `MOS.HIS_MEDI_STOCK.DONT_PRES_EXPIRED_ITEM` ("Ko ke thuoc/vat tu het han su dung", `MOS/Config/CFG/HisMediStockCFG.cs:45-46, 90-98`); khi bật, bean có `TDL_MEDICINE_EXPIRED_DATE` nhỏ hơn thời điểm (đầu ngày) bị loại (`HisMedicineBeanSplit.cs:494-513`). Áp dụng ở: kê đơn nội trú (`MOS/HisServiceReq/Prescription/InPatient/Create/MedicineProcessor.cs:57`), duyệt BCS (`MOS/HisExpMest/Common/Approve/MedicineProcessor.cs:73-75`), duyệt phiếu lĩnh phần lẻ (`MOS/HisExpMest/Aggr/Approve/OddMedicineProcessor.cs:173, 384`), cơ số tủ trực (`MOS/HisExpMest/Base/BaseHandler/Approve/MedicineProcessor.cs:50`), VitaminA (`MOS/HisExpMest/VitaminA/Create/MedicineProcessor.cs:60`), đơn bán từ đơn thuốc (`.../InPatient/Create/SaleExpMest/MedicineProcessor.cs:61`, `.../OutPatient/Create/SaleExpMest/...`), lấy lại phiếu "không lấy" (`MOS/HisExpMest/Common/RecoverNotTaken/MedicineProcessor.cs:199`).
- Khi tách, bean không có hạn dùng được ưu tiên trước, sau đó theo hạn dùng tăng dần (`HisMedicineBeanSplit.cs:372-391`).
- Thuốc hết hạn vẫn nằm trong kho (bean không đổi) cho tới khi người dùng xuất bằng một phiếu (thường là KHAC) hoặc khóa lô.

### 7.4 Khóa lô

`api/HisMedicine/Lock` / `Unlock` (`API/HisMedicineController.cs:171, 184`; hằng `UriStore:726-727`; màn hình `FE/MedicineList/Form/frmLock.cs:104`, `FE/MedicineList/UCMedicineList.cs:728`) → `MOS/HisMedicine/HisMedicineLock.cs`:
- Có chọn kho: chỉ khóa bean khả dụng trong kho đó, `SET IS_ACTIVE = 0, LOCKING_REASON` (`:64-72`); kho không còn khả dụng thì báo lỗi (`:66-70`).
- Không chọn kho: `UPDATE HIS_MEDICINE SET IS_ACTIVE = 0` và khóa mọi bean đang trong kho (`:74-78`).
- Mở khóa chỉ trả `IS_ACTIVE = 1` cho bean chưa gắn phiếu và không bị giữ chỗ (`:174, 189-190`).
- Hậu quả: lô bị khóa không được tách (lọc `MEDICINE_IS_ACTIVE`, `HisMedicineBeanSplit.cs:511, 539`), không thực nhập được (`MOS/HisImpMest/Common/Import/MedicineProcessor.cs:43-48`), không hủy nhập được với loại tạo lô (`MOS/HisImpMest/Common/UnImport/MedicineProcessor.cs:62-66`).

---

## Chưa chứng minh được

| Nội dung | Đã tìm ở đâu | Vì sao chưa chứng minh |
|---|---|---|
| Cách bean thực sự được tách khi ghi `DETACH_KEY/DETACH_AMOUNT` | `HisMedicineBeanSplit.cs:426-450` chỉ UPDATE bean qua `HisMedicineBeanDAO.UpdateList` (`MOS/HisMedicineBean/Update/HisMedicineBeanUpdate.cs:109`) rồi đọc lại theo `DETACH_KEY`; grep `DETACH` trong `MOS.DAO` không có kết quả | Phần sinh bean mới nằm trong CSDL (trigger hoặc thủ tục), không có trong mã nguồn |
| Logic của `PKG_TAKE_MEDICINE_BEAN`, `PKG_INSERT_MEDICINE_BEAN` | Chỉ thấy tên thủ tục ở `HisMedicineBeanTake.cs:87`, `HisMedicineBeanCreateSql.cs:73` | Thân thủ tục ở CSDL |
| Nghĩa nghiệp vụ của cờ `HIS_MEDICINE.IS_PREGNANT` trong luồng nhập | Mã chỉ cho thấy: tạo lô đặt 1, thực nhập đặt NULL, hủy nhập đặt lại 1 (1.2, 2.3, 2.5) | Không có chú thích; tên cột không khớp cách dùng nên không suy diễn |
| Nghĩa của cột `HIS_MEDICINE_BEAN.IS_USE`, `SOURCE_ID`, `BK_MEDI_STOCK_ID`, `BK_DECREASE_AMOUNT` | `EF/HIS_MEDICINE_BEAN.cs:35-37, 43`; `IS_USE` chỉ thấy ở `HisMedicineBeanLock.cs:36` | Không có chỗ đọc các cột này trong luồng đã lần |
| Nhả giữ chỗ tự động khi phiên kê đơn bỏ dở (theo `SESSION_TIME`) | Grep `SESSION_TIME <` trong MOS.MANAGER, MOS.API; danh sách job `QZ/` | Không thấy job nào; chỉ có `Release`/`ReleaseAll` do client gọi |
| Trạng thái đích của phiếu xuất sau `Unexport` (loại khác đơn nội trú) | `MOS/HisExpMest/Common/Unexport/HisExpMestProcessor.cs` | Đã ghi trong `buoc-04-05-thuoc.md`; không lần lại |
| Chi tiết `BaseUnexport`, `BaseUnapprove` (cơ số tủ trực) với phiếu nhập CK đã tạo thẳng IMPORT | Thư mục `MOS/HisExpMest/Base/BaseHandler/Unexport`, `Unapprove` | Chưa đọc |
| Chi tiết phần lẻ của phiếu lĩnh (bù lẻ BL) và phiếu tổng hợp trả THT (`AggrApprove` tạo lại phiếu con khi từ chối) | `MOS/HisExpMest/Aggr/Approve/OddMedicineProcessor.cs`, `MOS/HisImpMest/Aggr/Approve/RejectImpMestProcessor.cs` | Chỉ ghi điểm tạo phiếu, chưa đọc điều kiện |
| Bào chế hủy xác nhận (`UnConfirm`), đóng gói (`Packing*`) | `MOS/HisDispense/Handler/UnConfirm`, `MOS/HisDispense/Packing` | Chưa đọc |
| Kiểm kê kho trực tiếp `api/HisMediStock/Inventory` có màn hình nào gọi | Grep `HisMediStock/Inventory` trong `frontend\hisnguonmo\HIS` | Không có kết quả; chỉ thấy API ở `API/HisMediStockController.cs:189` |
| Phiếu nhập loại `ID__TH` (3) được tạo ở đâu | Grep `IMP_MEST_TYPE_ID = ...ID__TH` | Không có lệnh tạo; chỉ có chặn đổi trạng thái `HisImpMestCheck.cs:796-799` |
| Màn hình gọi `api/HisExpMest/Delete` | Hằng `UriStore:312` có, chưa lần plugin dùng hằng | Chưa tìm |
| `HIS_EXPIRED_DATE_CFG` (thư mục `MOS/HisExpiredDateCfg/`) có ảnh hưởng tồn kho không | Chỉ thấy CRUD danh mục | Không thấy được dùng trong luồng nhập/xuất đã lần |
| Vật tư (`HIS_MATERIAL`, `HIS_MATERIAL_BEAN`) đi cùng đường | Thấy các lớp song song (`MaterialProcessor`, `HisMaterialBean*`) ở hầu hết chỗ đã dẫn | Không đối chiếu từng dòng; tài liệu này chỉ chứng minh cho thuốc |
