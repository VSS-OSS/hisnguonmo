# verify_B — BƯỚC 4, BƯỚC 5, "Đường đi của thuốc", "Phiếu xuất kho"

Chỉ ghi những gì đọc được trong file. Đường dẫn tương đối so với `D:\inventec`. Viết tắt:

- `P/` = `hisnguonmo/HIS/Plugins/HIS.Desktop.Plugins.`
- `API/` = `mos/mos-develop/MOS.API/Controllers/`
- `M/` = `mos/mos-develop/MOS.MANAGER/`
- `PRES/` = `mos/mos-develop/MOS.MANAGER/HisServiceReq/Prescription/`
- `EF/` = `mos/mos-develop/MOS.EFMODEL/DataModels/`
- `SDO/` = `mos/mos-develop/MOS.SDO/`

## 0. Giới hạn nguồn (đọc trước)

- Các hằng `IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__*`, `HIS_EXP_MEST_STT.ID__*` **không có file .cs** trong `D:\inventec` (không tìm thấy source `IMSys.DbConfig`). MOS source chỉ dùng tên ký hiệu. Giá trị số chỉ đọc được từ DLL đã build `histest/x64/ReferencedAssemblies/IMSys.DbConfig.HIS_RS.dll` (đọc hằng bằng reflection):
  - `HIS_EXP_MEST_TYPE`: `ID__DPK=1, ID__HPKP=2, ID__CK=3, ID__TNCC=4, ID__BCS=5, ID__PL=7, ID__BAN=8, ID__DDT=9, ID__KHAC=10, ID__DTT=11, ID__DM=12, ID__BL=13, ID__BCT=14, ID__THPK=15, ID__VITAMINA=16, ID__VACCIN=17, ID__TEST=18`
  - `HIS_EXP_MEST_STT`: `ID__DRAFT=1, ID__REQUEST=2, ID__REJECT=3, ID__EXECUTE=4, ID__DONE=5`
  - `HIS_SERVICE_REQ_TYPE`: `ID__DONK=6, ID__DONTT=14, ID__DONDT=15` (dùng ở mục 2)
  - Duy nhất một chỗ trong source .cs xác nhận số: `M/HisExpMest/Common/UnexportAndUnapprove/ExpMestProcessor.cs:81` viết SQL `EXP_MEST_STT_ID = 2`, dòng 85 gán cùng đối tượng `ID__REQUEST` ⇒ REQUEST = 2.
- Các verdict "CONFIRMED (số chỉ có trong DLL)" bên dưới nghĩa là: tên ký hiệu có trong source, con số chỉ kiểm được qua DLL.
- Chưa lần theo (ghi rõ để không suy diễn): `HisExpMestAutoProcess`, `HisTransReqCreateByService`, `HisSereServUpdateHein`, `HisTreatmentFinish*`, `HisPatientUpdateInfo`, `HisTreatmentLock`, trigger/stored procedure trong DB.

## 1. Plugin → API (file:line)

| Plugin (thư mục tồn tại) | API ghi trong tài liệu | Kết quả | Bằng chứng |
|---|---|---|---|
| AssignPrescriptionPK | `api/HisServiceReq/OutPatientPresCreateList` | Có gọi | hằng `P/AssignPrescriptionPK/RequestUriStore.cs:45`; gọi tại `P/AssignPrescriptionPK/Save/Create/SaveCreateBehavior__Out.cs:84` (và :101 gửi lại khi xác nhận) |
| AssignPrescriptionPK | `api/HisServiceReq/InPatientPresCreate` | Có gọi | hằng `RequestUriStore.cs:43`; gọi tại `P/AssignPrescriptionPK/Save/Create/SaveCreateBehavior__In.cs:53` (:66 gửi lại) |
| AssignPrescriptionYHCT | `api/HisServiceReq/InPatientPresCreate` | Có gọi | hằng `P/AssignPrescriptionYHCT/RequestUriStore.cs:37`; gọi `P/AssignPrescriptionYHCT/Save/Create/SaveCreateBehavior__In.cs:63` |
| AssignPrescriptionYHCT | `api/HisServiceReq/OutPatientPresCreateList` | **KHÔNG gọi** | `P/AssignPrescriptionYHCT/RequestUriStore.cs:37-40` không có hằng `...CreateList`; nhánh ngoại trú gọi `api/HisServiceReq/OutPatientPresCreate` (hằng :38, gọi tại `Save/Create/SaveCreateBehavior__Out.cs:74`) |
| AssignPrescriptionCLS (nhắc trong bullet) | `api/HisServiceReq/SubclinicalPresCreate` | Có gọi | hằng `P/AssignPrescriptionCLS/RequestUriStore.cs:34` (tên hằng `HIS_SERVICE_REQ__OUTPATIENT_PRES_CREATE`), gọi `P/AssignPrescriptionCLS/Save/Create/SaveCreateBehavior__Out.cs:54`. Nhánh `Run__In` của plugin này gọi `InPatientPresCreate` (`SaveCreateBehavior__In.cs:50`, hằng :33) |
| MobaPrescriptionCreate (nhắc trong bullet) | — | Gọi `api/HisImpMest/MobaPresCreate` | `P/MobaPrescriptionCreate/frmMobaPrescriptionCreate.cs:1000` |
| TransactionBill | `api/HisTransaction/CreateBill` | Có gọi | hằng `P/TransactionBill/Config/UriStores.cs:28`; gọi `P/TransactionBill/frmTransactionBill__Plus__Button.cs:1652` |
| ExpMestSaleCreate | `api/HisExpMest/SaleCreateListSdo` | Có gọi | `P/ExpMestSaleCreate/UCExpMestSaleCreate___Proccess.cs:156` (khi không sửa và `!isTwoPatient`) |
| ExpMestSaleCreate | `api/HisExpMest/SaleCreateBillList` | Có gọi | `UCExpMestSaleCreate___Proccess.cs:162` (khi `isTwoPatient`); chế độ sửa gọi `api/HisExpMest/SaleUpdateListSdo` (:171) |

Cách plugin chọn nhánh nội/ngoại trú (PK, YHCT, CLS giống nhau): `(GlobalStore.IsTreatmentIn && !GlobalStore.IsCabinet) ? Run__In() : Run__Out()` — `P/AssignPrescriptionPK/Save/Create/SaveCreateBehavior.cs:50,57`; `P/AssignPrescriptionYHCT/Save/Create/SaveCreateBehavior.cs:57`; `P/AssignPrescriptionCLS/Save/Create/SaveCreateBehavior.cs:49`. `IsTreatmentIn` gán tại `P/AssignPrescriptionPK/AssignPrescription/frmAssignPrescription.cs:443, 2144, 2156, 2160`; `IsCabinet` tại :442, :2169. ⇒ Kê tủ trực (`IsCabinet`) luôn đi nhánh Out kể cả khi `IsTreatmentIn`.

## 2. API → bảng được ghi (theo code)

### 2.1 `api/HisServiceReq/OutPatientPresCreateList`

Đường đi: `API/HisServiceReqControllerPres.cs:17-26` → `HisServiceReqManager.OutPatientPresCreate(List)` → `M/HisServiceReq/HisServiceReqManagerPres.cs:35` `HisServiceReqOutPatientPresCreateList.Run` → mỗi đơn (sau khi tách theo nhóm/thuốc đặc biệt/lý do xuất/kháng sinh, `PRES/OutPatient/Create/HisServiceReqOutPatientPresCreateList.cs:151-153,171`) gọi `HisServiceReqOutPatientPresCreate.RunWithoutValidate` (:187).
`api/HisServiceReq/OutPatientPresCreate` (YHCT gọi) vào cùng manager: `API/HisServiceReqControllerPres.cs:37-46` → `HisServiceReqManagerPres.cs:48-50`.

Thứ tự ghi trong `PRES/OutPatient/Create/HisServiceReqOutPatientPresCreate.cs`:

| # | Bảng | Thao tác | Bằng chứng |
|---|---|---|---|
| 1 | `HIS_SERVICE_REQ` | INSERT, một dòng cho mỗi kho xuất + (tùy trường hợp) một dòng riêng cho đơn ngoài kho | :204 → `PRES/OutPatient/Create/HisServiceReqProcessor.cs:49` `hisServiceReqCreate.CreateList` → `M/HisServiceReq/Common/Create/HisServiceReqCreate.cs:199` `DAOWorker.HisServiceReqDAO.CreateList`. `SERVICE_REQ_TYPE_ID` = `ID__DONTT` nếu kho `IS_CABINET`, ngược lại `ID__DONK` (HisServiceReqProcessor.cs:135-146; đơn ngoài kho :122). `PRESCRIPTION_TYPE_ID = (short)data.PrescriptionTypeId` (:176). `TRACKING_ID = data.TrackingId` (:174) |
| 2 | `HIS_EXP_MEST` | INSERT, chỉ khi có thuốc/vật tư có bean hoặc `SerialNumbers` | :212 → `PRES/OutPatient/Create/HisExpMestProcessor.cs:36-39,124` → `M/HisExpMest/Common/Create/HisExpMestCreate.cs:59` `HisExpMestDAO.CreateList`. `EXP_MEST_STT_ID = ID__REQUEST` (:76); `EXP_MEST_TYPE_ID = mediStock.IS_CABINET ? ID__DTT : ID__DPK` (:79-80); `SERVICE_REQ_ID = sr.ID` (:81) |
| 3 | `HIS_EXP_MEST_MEDICINE` | INSERT, nhóm bean theo `MEDICINE_ID` (mỗi lô một dòng) | :222 → `PRES/OutPatient/Create/MedicineProcessor.cs:125-131,284` → `M/HisExpMestMedicine/HisExpMestMedicineCreate.cs:102` |
| 4 | `HIS_MEDICINE_BEAN` | UPDATE (SQL: `IS_ACTIVE = 0, EXP_MEST_MEDICINE_ID = ...`) | `MedicineProcessor.cs:321,329`; thực thi ở :264 `DAOWorker.SqlDAO.Execute(sqls)` |
| 5 | `HIS_EXP_MEST_MATERIAL` | INSERT, nhóm theo `MATERIAL_ID` | :227 → `PRES/OutPatient/Create/MaterialProcessor.cs:121,204` → `M/HisExpMestMaterial/HisExpMestMaterialCreate.cs:97` |
| 6 | `HIS_MATERIAL_BEAN` | UPDATE (SQL) | `MaterialProcessor.cs:240,248` |
| 7 | `HIS_SERE_SERV` | INSERT, một dòng cho mỗi `HIS_EXP_MEST_MEDICINE` và mỗi `HIS_EXP_MEST_MATERIAL`; chỉ khi có `recentExpMests` | :232 → :413-418 `HisSereServMaker` (`PRES/OutPatient/Create/HisSereServMaker.cs:78-124` thuốc: `MEDICINE_ID` :102, `EXP_MEST_MEDICINE_ID = m.ID` :106; :144-202 vật tư: `MATERIAL_ID` :169, `EXP_MEST_MATERIAL_ID = m.ID` :176; không tạo được thì throw :127-130, :205-208) → :448 `hisSereServCreate.Run` → `M/HisSereServ/Create/HisSereServCreate.cs:74` `HisSereServDAO.CreateList` |
| 8 | `HIS_SERE_SERV` (dòng cũ của hồ sơ) | UPDATE khi tỉ lệ BHYT/đối tượng thay đổi (thread riêng) | :441 `HisSereServUpdateHein.Update`, :455-464 |
| 9 | `HIS_SERVICE_REQ_METY` | INSERT: (a) thuốc ngoài kho `data.ServiceReqMeties`; (b) thuốc "đơn phụ" trong kho không có bean, `IS_SUB_PRES = 1` | :234 → :516-584; (a) :520-566; (b) :571 → `PRES/OutPatient/HisServiceReqOutPatientPresUtil.cs:66-119` (:71 lọc `!MedicineBeanIds`, :112 `IS_SUB_PRES`); ghi :579 → `M/HisServiceReqMety/HisServiceReqMetyCreate.cs:68`. `SERVICE_REQ_ID` = đơn ngoài kho riêng nếu có, không thì đơn trong kho đầu tiên (:523) |
| 10 | `HIS_SERVICE_REQ_MATY` | INSERT, tương tự #9 | :236 → :470-514; ghi :508 → `M/HisServiceReqMaty/HisServiceReqMatyCreate.cs:69` |
| 11 | `HIS_EXP_MEST` (UPDATE `TDL_TOTAL_PRICE`, `HAS_NOT_PRES`) | UPDATE (SQL) | :246 `HisServiceReqPresUtil.SqlUpdateExpMest` (chú thích `//Set TDL_TOTAL_PRICE, HAS_NOT_PRES`) |
| 12 | `HIS_SERVICE_REQ` (y lệnh khám cha) | UPDATE khi có `TreatmentFinishSDO` hoặc đổi khám chính | :249 (:331-366), :252 (:369-389) |
| 13 | `HIS_TREATMENT` (+ các bảng của nghiệp vụ kết thúc điều trị) | khi có `TreatmentFinishSDO` | :260, :586-… (chưa lần theo) |

Nhánh cấu hình đáng chú ý:

- Đơn ngoài kho có `HIS_SERVICE_REQ` riêng khi `HisServiceReqCFG.PRESCRIPTION_SPLIT_OUT_MEDISTOCK` (key `MOS.HIS_SERVICE_REQ.PRESCRIPTION_SPLIT_OUT_MEDISTOCK`, `M/Config/CFG/HisServiceReqCFG.cs:185`) hoặc đơn chỉ có thuốc ngoài kho — `HisServiceReqProcessor.cs:82-93`.
- Tự tạo phiếu xuất bán cho thuốc ngoài kho: `AUTO_CREATE_SALE_EXP_MEST` = `OPTION_1`/`OPTION_2` và có `DrugStoreId`… (`PRES/OutPatient/Create/SaleExpMestProcessor.cs:32-41`) → `SaleExpMest/SaleExpMestCreate.cs:70-88` ghi `HIS_EXP_MEST` (`EXP_MEST_TYPE_ID = ID__BAN`, `EXP_MEST_STT_ID = ID__REQUEST`, `PRESCRIPTION_ID = prescription.ID` — `SaleExpMest/HisExpMestProcessor.cs:42-44,65`), `HIS_EXP_MEST_MEDICINE` (`SaleExpMest/MedicineProcessor.cs:116`), `HIS_EXP_MEST_MATERIAL` (SaleExpMestCreate.cs:76).
- Tự duyệt/xuất: `this.ProcessAuto(this.recentExpMests)` (:270) → `AutoProcessor.cs:36-42` `HisExpMestAutoProcess.Run` (chưa lần theo).
- Tạo yêu cầu thanh toán `HisTransReqCreateByService` khi có dòng không BHYT có tiền bệnh nhân trả (:276-278; bảng ghi chưa lần theo).
- Chặn kê kho thường cho bệnh nhân đang nội trú: `HisServiceReqProcessor.cs:141-145` (throw "Benh nhan da va dieu tri khong cho phep tao don phong kham").

### 2.2 `api/HisServiceReq/InPatientPresCreate`

Đường đi: `API/HisServiceReqControllerPres.cs:101-110` → `M/HisServiceReq/HisServiceReqManagerPres.cs:78-89` `HisServiceReqInPatientPresCreateList.Run` → `HisServiceReqInPatientPresCreate.Create` (`PRES/InPatient/Create/HisServiceReqInPatientPresCreateList.cs:95`; trước đó tách theo `UseTimes` :77).

Thứ tự ghi trong `PRES/InPatient/Create/HisServiceReqInPatientPresCreate.cs`:

| # | Bảng | Thao tác | Bằng chứng |
|---|---|---|---|
| 1 | `HIS_SERVICE_REQ` | INSERT; `SERVICE_REQ_TYPE_ID = ID__DONDT`, `PRESCRIPTION_TYPE_ID = (short)data.PrescriptionTypeId` | :119 → `PRES/InPatient/Create/HisServiceReqProcessor.cs:51, 213, 214` |
| 2 | `HIS_EXP_MEST` | INSERT cho mỗi đơn trong kho; `EXP_MEST_STT_ID = ID__REQUEST`, `EXP_MEST_TYPE_ID = ID__DDT`, `SERVICE_REQ_ID = sr.ID` | :125 → `PRES/InPatient/Create/HisExpMestProcessor.cs:59-82` (:64, :65, :67) |
| 3 | `HIS_EXP_MEST_MEDICINE` | INSERT (nhóm bean theo `MEDICINE_ID`, giá nhập, VAT, service) | :137 → `PRES/InPatient/Create/MedicineProcessor.cs:235, 146` |
| 4 | `HIS_MEDICINE_BEAN` | UPDATE (SQL) | `MedicineProcessor.cs:380`; thực thi :184 |
| 5 | `HIS_EXP_MEST_MATERIAL` | INSERT (kể cả vật tư theo serial) | :143 → `MaterialProcessor.cs:130`; :149 → `MaterialBySerialNumberProcessor.cs:68` |
| 6 | `HIS_MATERIAL_BEAN` | UPDATE (SQL) | `MaterialProcessor.cs:296`, `MaterialBySerialNumberProcessor.cs:192` |
| 7 | `HIS_SERVICE_REQ_METY` | INSERT thuốc ngoài kho | :155 → `PRES/InPatient/Create/HisServiceReqMetyProcessor.cs:31-…` (gắn vào đơn ngoài kho riêng, nếu không có thì đơn điều trị đầu tiên cùng ngày y lệnh :39-51) |
| 8 | `HIS_SERVICE_REQ_MATY` | INSERT vật tư ngoài kho | :161 → `HisServiceReqMatyProcessor.cs` |
| 9 | `HIS_SERE_SERV` | INSERT một dòng cho mỗi `HIS_EXP_MEST_MEDICINE`/`HIS_EXP_MEST_MATERIAL` thuộc phiếu `ID__DDT` có `SERVICE_REQ_ID` | :172 → `PRES/InPatient/Create/SereServProcessor.cs:55-72` (:56 lọc `ID__DDT`; :127-163 thuốc, `MEDICINE_ID` :154, `EXP_MEST_MEDICINE_ID` :163; :208-237 vật tư, `MATERIAL_ID` :228, `EXP_MEST_MATERIAL_ID` :237; :131-132 chú thích "chi xu ly voi cac exp_mest_medicine thuoc don thuoc (tranh truong hop phieu xuat bu le thi ko tao ra sere_serv)"); ghi qua `HisSereServCreateBatchUsingThread` (:72) |
| 10 | `HIS_EXP_MEST` | UPDATE (SQL, `SqlUpdateExpMest`) | :180 |
| 11 | `HIS_TREATMENT` | UPDATE có điều kiện (`hasUpdate`) | :309 |

Nhánh cấu hình: tự tạo phiếu bán chỉ khi `AUTO_CREATE_SALE_EXP_MEST == OPTION_2` và `DEFAULT_DRUG_STORE_PATIENT_TYPE_ID > 0` và có đơn ngoài kho và `DrugStoreId` (`PRES/InPatient/Create/SaleExpMestProcessor.cs:35-44`). Tách đơn ngoài kho: `HisServiceReqProcessor.cs:80-90`.

### 2.3 `api/HisServiceReq/SubclinicalPresCreate` (nhắc trong bullet)

`API/HisServiceReqControllerPres.cs:143-152` → `HisServiceReqManagerPres.cs:150-161` → `PRES/Subclinical/Create/HisServiceReqSubclinicalPresCreate.cs`:

- `HIS_SERVICE_REQ` INSERT (:136 → `Subclinical/Create/HisServiceReqProcessor.cs:45`); **`PRESCRIPTION_TYPE_ID = (short) PrescriptionType.SUBCLINICAL` do backend gán cứng** (`HisServiceReqProcessor.cs:129`); `SERVICE_REQ_TYPE_ID` = `ID__DONTT` (:98) hoặc `ID__DONK` (:108).
- `HIS_EXP_MEST` INSERT (:143 → `Subclinical/Create/HisExpMestProcessor.cs:49,57`; loại theo `mediStock.IS_CABINET`).
- `HIS_EXP_MEST_MEDICINE` (:152), `HIS_EXP_MEST_MATERIAL` (:157).
- `HIS_SERE_SERV_EXT` INSERT/UPDATE (:162 → `HisSereServExtProcessor.cs:97`).
- `HIS_SERE_SERV` INSERT (:214 `HisSereServMaker`, :244 `hisSereServCreate.Run`).
- `HIS_SERVICE_REQ` cha UPDATE (:285 `DAOWorker.HisServiceReqDAO.Update(parentServiceReq)`), `HIS_TREATMENT` UPDATE có điều kiện (:464).
- Không ghi `HIS_SERVICE_REQ_METY/MATY` trong lớp này (log truyền `null, null` ở :183).

### 2.4 `api/HisTransaction/CreateBill`

`API/HisTransactionController.cs:125-134` → `M/HisTransaction/HisTransactionManager.cs:261-276` → `M/HisTransaction/Bill/HisTransactionBillCreate.cs` `CreateBill`:

| # | Bảng | Thao tác | Bằng chứng |
|---|---|---|---|
| 1 | `HIS_TREATMENT` | UPDATE cờ `IS_CREATING_TRANSACTION` = 1 rồi NULL (SQL) | :136, :146, :169-182 |
| 2 | `HIS_TRANSACTION` (tạm ứng tự động) | INSERT có điều kiện | :137, :381-408 |
| 3 | `HIS_TRANSACTION` (thanh toán, `TRANSACTION_TYPE_ID = ID__TT`) | INSERT | :130, :138, :303 → `M/HisTransaction/HisTransactionCreate.cs:59` `HisTransactionDAO.Create` |
| 4 | `HIS_TRANSACTION_PAYFORM` | INSERT có điều kiện (nhiều hình thức thanh toán) | :139, :735-772 (`hisTransactionPayformCreate.CreateList`) |
| 5 | `HIS_TRANSACTION_DISCOUNT` | INSERT/UPDATE có điều kiện | :140, :656-682 |
| 6 | `HIS_SERE_SERV_BILL` | INSERT danh sách client gửi (`data.SereServBills`), gán `BILL_ID = transaction.ID` | :141, :310-325 → `M/HisSereServBill/HisSereServBillCreate.cs:68` |
| 7 | `HIS_PATIENT` | UPDATE có điều kiện | :142, :191-223 (`HisPatientUpdateInfo`) |
| 8 | `HIS_TRANSACTION` (hoàn ứng tự động) | INSERT có điều kiện | :143, :329-370 |
| 9 | khóa hồ sơ tự động | có điều kiện | :150, :416-463 `hisTreatmentLock.Run` (chưa lần theo) |

Toàn bộ khối 1-8 chỉ chạy khi `data.Transaction != null || data.RepayAmount.HasValue` (:115-117). Plugin có trường hợp gửi `data.Transaction = null; data.SereServBills = null` (`P/TransactionBill/frmTransactionBill__Plus__Button.cs:1641-1642`).

### 2.5 `api/HisExpMest/SaleCreateListSdo`

`API/HisExpMestControllerSale.cs:101-110` → `M/HisExpMest/HisExpMestManagerSale.cs:123-135` → `M/HisExpMest/Sale/Create/HisExpMestSaleCreateListSdo.cs` `Run`:

| # | Bảng | Thao tác | Bằng chứng |
|---|---|---|---|
| 1 | `HIS_EXP_MEST` | INSERT mỗi phần tử `data.SaleData`; `EXP_MEST_TYPE_ID = ID__BAN`, `EXP_MEST_STT_ID = ID__REQUEST` (hoặc `ID__EXECUTE`/`ID__DONE` khi kho cấu hình tự duyệt/tự xuất), `PRESCRIPTION_ID = data.PrescriptionId` | :95 → `Sale/Create/HisExpMestProcessor.cs:55, 56, 67, 151-174, 178` |
| 2 | `HIS_SERVICE_REQ` (đơn bác sĩ) | UPDATE trạng thái, chỉ khi có `PrescriptionId` và `HisServiceReqCFG.UPDATE_STATUS_ALONG_WITH_SALE_EXP_MEST` | `HisExpMestProcessor.cs:85-118` |
| 3 | `HIS_PATIENT` | INSERT khi `HisExpMestCFG.MANAGE_PATIENT_IN_SALE` (nhánh không có đơn/hồ sơ) | `HisExpMestProcessor.cs:143-146, 192-218` |
| 4 | `HIS_EXP_MEST_MATERIAL` | INSERT | :103 (`Sale/Create/MaterialProcessor.cs`) |
| 5 | `HIS_EXP_MEST_MEDICINE` | INSERT; nếu tự xuất thì `IS_EXPORT = 1` ngay khi tạo | :111 → `Sale/Create/MedicineProcessor.cs:184`, :168-177 |
| 6 | `HIS_MEDICINE_BEAN` / `HIS_MATERIAL_BEAN` | UPDATE (SQL) | `MedicineProcessor.cs:219-236`; thực thi :149 |
| 7 | `HIS_TRANSACTION` | INSERT chỉ khi `data.CreateBill` và có sổ (`TRANSACTION_TYPE_ID = ID__TT`, `SALE_TYPE_ID = ID__SALE_EXP`) | :142, :234-291 |
| 8 | `HIS_BILL_GOODS` | INSERT (`BILL_ID = transaction.ID`) | :144, :378-380 → `M/HisBillGoods/HisBillGoodsCreate.cs:68` |
| 9 | `HIS_EXP_MEST` | UPDATE `TDL_TOTAL_PRICE`, `BILL_ID` (SQL) | :146, :176-206 |

Không có file nào trong `M/HisExpMest/Sale/Create/` chứa chuỗi `SereServ` ⇒ phiếu bán **không tạo `HIS_SERE_SERV`**.
Điều kiện kho: `mediStock.IS_BUSINESS != IS_TRUE` → từ chối, thông báo `HisExpMest_KhongPhaiKhoKinhDoanh` (`M/HisExpMest/Sale/HisExpMestSaleCheck.cs:97-102`, gọi tại `HisExpMestSaleCreateListSdo.cs:66`).

### 2.6 `api/HisExpMest/SaleCreateBillList`

`API/HisExpMestControllerSale.cs:122-131` → `HisExpMestManagerSale.cs:149-161` → `M/HisExpMest/Sale/Create/HisExpMestSaleCreateBillList.cs:54-58`: lặp từng `HisExpMestSaleListSDO` và gọi đúng `HisExpMestSaleCreateListSdo.Run` ⇒ ghi cùng các bảng như 2.5, mỗi phần tử một lần (mỗi phần tử có thể sinh một `HIS_TRANSACTION` riêng).

### 2.7 Các API phụ dùng để kiểm sơ đồ "Đường đi của thuốc"

- `api/HisExpMest/AggrCreate` (`API/HisExpMestControllerAggr.cs:16-25` → `M/HisExpMest/HisExpMestManagerAggr.cs:34` → `M/HisExpMest/Aggr/Create/HisExpMestAggrCreate.cs`): INSERT `HIS_EXP_MEST` loại `ID__PL`, trạng thái `ID__REQUEST` (:110-111, :131-132, :154-155, :176-177); UPDATE phiếu con `HIS_EXP_MEST SET AGGR_EXP_MEST_ID, TDL_AGGR_EXP_MEST_CODE` (:208); UPDATE `HIS_EXP_MEST_MEDICINE`/`HIS_EXP_MEST_MATERIAL SET TDL_AGGR_EXP_MEST_ID` (:214, :220). Điều kiện phiếu con: chưa thuộc phiếu lĩnh, trạng thái `ID__REQUEST`, loại `ID__DDT` (`HisExpMestAggrCreateCheck.cs:71, 81, 91`).
- Xuất: `UPDATE HIS_EXP_MEST_MEDICINE SET IS_EXPORT = 1 ...` — `M/HisExpMest/Common/Export/MedicineProcessor.cs:75`; vật tư `Common/Export/MaterialProcessor.cs:74`; phiếu lĩnh `M/HisExpMest/Aggr/Export/MedicineProcessor.cs:79-81` (`IS_EXPORT = {0}` với `Constant.IS_TRUE`), `Aggr/Export/MaterialProcessor.cs:79`; đơn nội trú xuất lẻ `InPres/Export/MedicineProcessor.cs:76`.
- `api/HisExpMestMedicine/Used` (`API/HisExpMestMedicineController.cs:104-105`) → `M/HisExpMestMedicine/IsUsed/HisExpMestMedicineUpdateIsUsed.cs`: gán `MORNING_IS_USED`/`NOON_IS_USED`/`AFTERNOON_IS_USED`/`EVENING_IS_USED` theo `PhaseIsUsed` (:72-84) và `IS_USED` (:86, :155); ghi `HisExpMestMedicineDAO.Update` (:184). `api/HisExpMestMaterial/Used` (`API/HisExpMestMaterialController.cs:83-84`) → `M/HisExpMestMaterial/IsUsed/HisExpMestMaterialUpdateIsUsed.cs:46-48` chỉ gán `IS_USED`.
- Bù cơ số theo đơn tủ trực: `M/HisExpMest/Bcs/ByPrescription/ByType/HisExpMestBcsCreate.cs:85` tạo `HIS_EXP_MEST` loại `ID__BCS`; :109, :116 `UPDATE HIS_EXP_MEST SET XBTT_EXP_MEST_ID = {id phiếu bù}, TDL_XBTT_EXP_MEST_CODE` lên các phiếu nguồn; kiểm tra phiếu nguồn phải loại `ID__DTT` và chưa có `XBTT_EXP_MEST_ID` (`ByType/HisExpMestBcsCheck.cs:123, 131`), kho nhập phải `IS_CABINET` (:72). Tương tự `ByPackage/HisExpMestBcsCreate.cs:93, 108, 115`.

## 3. Verdict từng claim

### BƯỚC 4

| # | Claim | Verdict | Bằng chứng / điều code thực sự cho thấy |
|---|---|---|---|
| 1 | Màn hình AssignPrescriptionPK gọi `OutPatientPresCreateList` và `InPatientPresCreate` | CONFIRMED | mục 1 |
| 2 | Màn hình AssignPrescriptionYHCT gọi `InPatientPresCreate` | CONFIRMED | `P/AssignPrescriptionYHCT/Save/Create/SaveCreateBehavior__In.cs:63` |
| 3 | Màn hình AssignPrescriptionYHCT gọi `OutPatientPresCreateList` | **WRONG** | YHCT gọi `api/HisServiceReq/OutPatientPresCreate` (một đơn), `P/AssignPrescriptionYHCT/RequestUriStore.cs:38`, `Save/Create/SaveCreateBehavior__Out.cs:74`. Backend đưa về cùng lớp xử lý (`HisServiceReqManagerPres.cs:48-50`) |
| 4 | "Ngoại trú dùng `OutPatientPresCreateList`, nội trú dùng `InPatientPresCreate`" | CONFIRMED (cần bổ sung) | Đúng với PK. Điều kiện thật: `IsTreatmentIn && !IsCabinet` → In, còn lại → Out (`SaveCreateBehavior.cs:50`); kê tủ trực luôn đi API Out. Chú thích backend: "Xu ly ke don thuoc ngoai tru (don thuoc phong kham hoac don thuoc ke tu tu truc)" (`HisServiceReqOutPatientPresCreateList.cs:41`) |
| 5 | Loại đơn ở `HIS_SERVICE_REQ.PRESCRIPTION_TYPE_ID`: 1 tân dược, 2 YHCT, 3 đơn CLS | CONFIRMED | cột `EF/HIS_SERVICE_REQ.cs:119`; enum `PrescriptionType { NEW = 1, TRADITIONAL = 2, SUBCLINICAL = 3 }` `SDO/PrescriptionSDO.cs:10-24`; `M/Config/CFG/HisPrescriptionTypeCFG.cs:14,18,22` (`TD=1, YHCT=2, CLS=3`) |
| 6 | Màn kê đơn tự gửi `PrescriptionTypeId` (PK tân dược, YHCT) | CONFIRMED | PK: `Save/Create/SaveCreateBehavior__In.cs:44`, `__Out.cs:175` (`PrescriptionType.NEW`); YHCT: `__In.cs:51`, `__Out.cs:54` (`PrescriptionType.TRADITIONAL`). Backend chỉ chép lại: `PRES/OutPatient/Create/HisServiceReqProcessor.cs:176`, `PRES/InPatient/Create/HisServiceReqProcessor.cs:213` |
| 7 | Đơn CLS (AssignPrescriptionCLS) gọi API riêng `SubclinicalPresCreate` | CONFIRMED (cần bổ sung) | mục 1. Plugin CLS **không** gửi `PrescriptionTypeId` ở nhánh Out (dòng bị comment `Save/Create/SaveCreateBehavior__Out.cs:45`); **backend tự gán** `PrescriptionType.SUBCLINICAL` (`PRES/Subclinical/Create/HisServiceReqProcessor.cs:129`). Nhánh In của plugin CLS gọi `InPatientPresCreate` với `PrescriptionType.NEW` (`SaveCreateBehavior__In.cs:42, 50`) ⇒ khi đó backend ghi giá trị 1, không phải 3 |
| 8 | Màn trả thuốc nội trú (MobaPrescriptionCreate) dựa vào giá trị 2 để xử lý thu hồi theo thang | CONFIRMED | `P/MobaPrescriptionCreate/frmMobaPrescriptionCreate.cs:154, 771` (`PRESCRIPTION_TYPE_ID == 2`, `REMEDY_COUNT`); tên module "Nhập đơn nội trú trả lại" (`MobaPrescriptionCreateProcessor.cs:30-33`); backend `M/HisImpMest/Moba/HisImpMestMobaCheck.cs:283` |
| 9 | Kê trong kho sinh `HIS_EXP_MEST`: đơn phòng khám / đơn điều trị / đơn tủ trực | CONFIRMED | `ID__DPK` hoặc `ID__DTT` theo `IS_CABINET`: `PRES/OutPatient/Create/HisExpMestProcessor.cs:79-80`; `ID__DDT`: `PRES/InPatient/Create/HisExpMestProcessor.cs:65` |
| 10 | Số loại 1, 9, 11 | CONFIRMED (số chỉ có trong DLL) | mục 0: `ID__DPK=1, ID__DDT=9, ID__DTT=11`; không có trong source .cs |
| 11 | Thuốc và vật tư dùng chung phiếu nhưng tách hai bảng chi tiết | CONFIRMED | cùng `this.recentExpMests` truyền cho `medicineProcessor` và `materialProcessor` (`HisServiceReqOutPatientPresCreate.cs:222, 227`), chọn phiếu theo `MEDI_STOCK_ID` (`MedicineProcessor.cs:101`); bảng `HIS_EXP_MEST_MEDICINE` / `HIS_EXP_MEST_MATERIAL` |
| 12 | Mỗi dòng ứng với một lô | CONFIRMED | "Group theo medicine_id de tao ra exp_mest_medicine" `PRES/OutPatient/Create/MedicineProcessor.cs:125-131`; vật tư `MaterialProcessor.cs:121`; nội trú `PRES/InPatient/Create/MedicineProcessor.cs:235`; "Neu ke theo lo (medicine_id)" `MedicineProcessor.cs:109` |
| 13 | Mỗi dòng xuất kèm một dòng chi phí `HIS_SERE_SERV` | CONFIRMED | mục 2.1 #7, 2.2 #9, 2.3. Ngoại lệ trong code: phiếu bán (mục 2.5) không tạo `HIS_SERE_SERV`; nội trú chỉ tạo cho phiếu `ID__DDT` có `SERVICE_REQ_ID` |
| 14 | Bảng: lô trong kho `HIS_MEDICINE` / `HIS_MATERIAL` | CONFIRMED | `EF/HIS_MEDICINE.cs`, `EF/HIS_MATERIAL.cs` tồn tại; `EF/HIS_EXP_MEST_MEDICINE.cs:38` `MEDICINE_ID`, `EF/HIS_EXP_MEST_MATERIAL.cs:38` `MATERIAL_ID` |
| 15 | Bảng: nối sang `HIS_SERE_SERV` qua `EXP_MEST_MEDICINE_ID`, `MEDICINE_ID` / `EXP_MEST_MATERIAL_ID`, `MATERIAL_ID` | CONFIRMED | `EF/HIS_SERE_SERV.cs:84-87`; gán tại `HisSereServMaker.cs:102, 106, 169, 176` |
| 16 | Bảng: kê ngoài kho `HIS_SERVICE_REQ_METY` / `HIS_SERVICE_REQ_MATY` | CONFIRMED | mục 2.1 #9-10, 2.2 #7-8; `SDO/PrescriptionSDO.cs:50-52` ("Don ngoai kho (tu mua)") |
| 17 | Bảng: đánh dấu đã dùng — thuốc cả dòng (`IS_USED`) và theo buổi; vật tư chỉ `IS_USED` | CONFIRMED | `EF/HIS_EXP_MEST_MEDICINE.cs:87, 102-105`; `EF/HIS_EXP_MEST_MATERIAL.cs:80` (không có cột `*_IS_USED` theo buổi); mục 2.7 |
| 18 | Máu đi bảng `HIS_EXP_MEST_BLOOD`; `HIS_SERE_SERV` chỉ nối qua `BLOOD_ID`, không có cột nối dòng xuất máu | CONFIRMED | `EF/HIS_EXP_MEST_BLOOD.cs:32-33`; `EF/HIS_SERE_SERV.cs:88` `BLOOD_ID`, không có cột `EXP_MEST_BLOOD_ID`; gán `ss.BLOOD_ID = blood.BLOOD_ID` tại `M/HisExpMest/Common/Export/BloodProcessor.cs:158` (dòng chi phí máu tạo lúc **xuất**, không phải lúc kê). API kê máu không thuộc phạm vi kiểm |
| 19 | "Kê ngoài kho: chỉ lưu `HIS_SERVICE_REQ_METY` / `HIS_SERVICE_REQ_MATY`" | **WRONG** | Code còn: (a) luôn ghi `HIS_SERVICE_REQ` (đơn riêng hoặc dùng chung đơn trong kho — `HisServiceReqProcessor.cs:82-93`, `HisServiceReqOutPatientPresCreate.cs:523`); (b) khi bật `AUTO_CREATE_SALE_EXP_MEST` thì tạo luôn phiếu bán `HIS_EXP_MEST` (`ID__BAN`, `PRESCRIPTION_ID`) + `HIS_EXP_MEST_MEDICINE/MATERIAL` (`SaleExpMestProcessor.cs:32-41`, `SaleExpMest/HisExpMestProcessor.cs:42-44`); (c) hai bảng này **không chỉ** chứa thuốc ngoài kho: còn chứa dòng "đơn phụ" của thuốc/vật tư trong kho không có bean, `IS_SUB_PRES = 1` (`HisServiceReqOutPatientPresUtil.cs:70-112`). Không tạo `HIS_SERE_SERV` cho dòng ngoài kho (chỉ tạo khi có `recentExpMests`, `HisServiceReqOutPatientPresCreate.cs:413-417`) |
| 20 | "bệnh nhân mua ở nhà thuốc" | NOT IN CODE | Chỉ có chú thích "Don ngoai kho (tu mua)" (`SDO/PrescriptionSDO.cs:50`); code không quy định nơi mua. Có lọc `IS_OUT_HOSPITAL` khi tự tạo phiếu bán (`SaleExpMestProcessor.cs:35-37`) |

### BƯỚC 5

| # | Claim | Verdict | Bằng chứng |
|---|---|---|---|
| 21 | TransactionBill gọi `HisTransaction/CreateBill` | CONFIRMED | mục 1 |
| 22 | ExpMestSaleCreate gọi `SaleCreateListSdo`, `SaleCreateBillList` | CONFIRMED | mục 1 |
| 23 | Thanh toán tạo `HIS_TRANSACTION`, gắn tiền vào từng dòng dịch vụ qua `HIS_SERE_SERV_BILL` | CONFIRMED | mục 2.4 #3, #6 (`o.BILL_ID = this.recentHisTransaction.ID`, `SERE_SERV_ID` — `HisTransactionBillCreate.cs:316-319`). Bảng ghi thêm (tài liệu chưa nêu): `HIS_TRANSACTION_PAYFORM`, `HIS_TRANSACTION_DISCOUNT`, `HIS_PATIENT`, giao dịch tạm ứng/hoàn ứng tự động, cờ `HIS_TREATMENT.IS_CREATING_TRANSACTION` |
| 24 | Nhà thuốc bán theo đơn: phiếu Bán ở kho `IS_BUSINESS = 1`, nối đơn qua `HIS_EXP_MEST.PRESCRIPTION_ID` | CONFIRMED | `ID__BAN` `Sale/Create/HisExpMestProcessor.cs:55`; `IS_BUSINESS` `HisExpMestSaleCheck.cs:98`, cột `EF/HIS_MEDI_STOCK.cs:67`; `PRESCRIPTION_ID` `HisExpMestProcessor.cs:67`, cột `EF/HIS_EXP_MEST.cs:77`. Bổ sung từ code: phiếu bán ghi `HIS_BILL_GOODS` + `HIS_TRANSACTION` khi `CreateBill` (không qua `HIS_SERE_SERV`/`HIS_SERE_SERV_BILL`); `PrescriptionId` là tùy chọn (`HisExpMestProcessor.cs:85, 122`) |
| 25 | Số loại 8 | CONFIRMED (số chỉ có trong DLL) | mục 0: `ID__BAN=8` |

### "Đường đi của thuốc" và "Điểm phải giữ khi viết lại"

| # | Claim | Verdict | Bằng chứng |
|---|---|---|---|
| 26 | Vật tư đi cùng đường, thay `_MEDICINE` bằng `_MATERIAL`, `_METY` bằng `_MATY` | CONFIRMED | các `MaterialProcessor` song song trong mục 2; khác biệt duy nhất thấy trong phạm vi kiểm: đánh dấu đã dùng (claim 17) và vật tư theo serial (`MaterialBySerialNumberProcessor.cs`) |
| 27 | Thuốc không có trong kho → `HIS_SERVICE_REQ_METY` | CONFIRMED | mục 2.1 #9 (xem thêm claim 19) |
| 28 | Nhà thuốc bán, phiếu loại 8 nối đơn qua `PRESCRIPTION_ID` | CONFIRMED | thủ công: mục 2.5; tự động theo cấu hình: `SaleExpMest/HisExpMestProcessor.cs:42-44` |
| 29 | Có trong kho → `HIS_EXP_MEST` + `HIS_EXP_MEST_MEDICINE` (đơn PK, đơn điều trị, tủ trực) → `HIS_SERE_SERV` | CONFIRMED | claim 9, 13 |
| 30 | Nội trú: tổng hợp phiếu lĩnh loại 7, `AggrCreate`, `AGGR_EXP_MEST_ID` | CONFIRMED (số 7 chỉ có trong DLL: `ID__PL=7`) | mục 2.7; cột `EF/HIS_EXP_MEST.cs:70` |
| 31 | Duyệt, xuất → `IS_EXPORT = 1` (phiếu lĩnh) | CONFIRMED | `M/HisExpMest/Aggr/Export/MedicineProcessor.cs:79-81`; duyệt chuyển `ID__EXECUTE` `Aggr/Approve/HisExpMestAggrApprove.cs:168`. Vai "Khoa Dược": không tìm thấy trong code |
| 32 | Điều dưỡng cho dùng, đánh dấu theo buổi | CONFIRMED | mục 2.7 (`HisExpMestMedicineUpdateIsUsed.cs:72-84`). Vai "điều dưỡng": không tìm thấy trong code |
| 33 | Ngoại trú: kho xuất cho bệnh nhân, `IS_EXPORT = 1` | CONFIRMED | `M/HisExpMest/Common/Export/MedicineProcessor.cs:75`; cột `EF/HIS_EXP_MEST_MEDICINE.cs:45` |
| 34 | Đơn tủ trực → bù cơ số tủ trực, phiếu loại 5 | CONFIRMED (số 5 chỉ có trong DLL: `ID__BCS=5`) | mục 2.7. Cột nối (tài liệu chưa nêu): `HIS_EXP_MEST.XBTT_EXP_MEST_ID` trên phiếu đơn tủ trực trỏ về phiếu bù (`EF/HIS_EXP_MEST.cs:73`). Còn hai cách bù khác trong code: `Bcs/ByBase`, `Bcs/ByPrescriptionDetail` (ghi `TDL_XBTT_EXP_MEST_ID` trên dòng yêu cầu, `ByPrescriptionDetail/Create/MedicineProcessor.cs:180`) |
| 35 | Mỗi dòng `HIS_EXP_MEST_MEDICINE` / `HIS_EXP_MEST_MATERIAL` xuất cho bệnh nhân phải đi kèm một dòng `HIS_SERE_SERV` | CONFIRMED | tạo 1-1 trong vòng lặp (`HisSereServMaker.cs:78-124, 144-202`; `InPatient/Create/SereServProcessor.cs:127-163, 208-237`); không tạo được thì throw và rollback (`HisSereServMaker.cs:127-130, 205-208`). Phải ghi rõ phạm vi: đơn `ID__DPK`/`ID__DTT`/`ID__DDT` và đơn CLS; phiếu bán `ID__BAN` không có `HIS_SERE_SERV` |
| 36 | "Bảng kê, viện phí và BHYT chỉ đọc `HIS_SERE_SERV`; thiếu dòng này thì thuốc đã phát nhưng không tính tiền và không lên bảng kê" | NOT IN CODE | Không kiểm được chữ "chỉ" trong phạm vi các file đã đọc. Điều đọc được: thanh toán gắn theo `HIS_SERE_SERV_BILL.SERE_SERV_ID` (`HisTransactionBillCreate.cs:319`); phiếu bán tính tiền qua `HIS_BILL_GOODS` |

### "Phiếu xuất kho" (sơ đồ trạng thái) và ghi chú bên dưới

| # | Claim | Verdict | Bằng chứng |
|---|---|---|---|
| 37 | Năm trạng thái Nháp 1 / Yêu cầu 2 / Không duyệt 3 / Đang thực hiện 4 / Hoàn thành 5 | CONFIRMED (số chỉ có trong DLL, riêng REQUEST=2 có trong source) | tên ký hiệu `ID__DRAFT, ID__REQUEST, ID__REJECT, ID__EXECUTE, ID__DONE` dùng trong `M/HisExpMest/Common/HisExpMestCheck.cs:34-36`, `Common/Decline/HisExpMestDecline.cs:79`, `Common/Approve/HisExpMestApprove.cs:309`, `Common/Export/HisExpMestExport.cs:232`; số: mục 0. Tên tiếng Việt của trạng thái: không tìm thấy trong code (nằm ở dữ liệu bảng) |
| 38 | `[*] --> Nháp` (phiếu bắt đầu ở Nháp) | **WRONG** | Mọi chỗ tạo phiếu đọc được đều gán `ID__REQUEST`: đơn PK/tủ trực `PRES/OutPatient/Create/HisExpMestProcessor.cs:76`; đơn điều trị `PRES/InPatient/Create/HisExpMestProcessor.cs:64`; phiếu lĩnh `Aggr/Create/HisExpMestAggrCreate.cs:110`; bán `Sale/Create/HisExpMestProcessor.cs:56` (có thể tạo thẳng `ID__EXECUTE` :153 hoặc `ID__DONE` :168); bù cơ số `Bcs/ByPrescription/ByType/HisExpMestBcsCreate.cs:86`; chuyển kho, hao phí khoa, khác… (`Chms/CreateChms/HisExpMestChmsCreate.cs:87`, `Depa/HisExpMestDepaCreate.cs:80`, `Other/Create/HisExpMestProcessor.cs:37`). Tìm toàn bộ `mos/mos-develop`: **không tìm thấy** chỗ nào gán `EXP_MEST_STT_ID = ...ID__DRAFT`; `ID__DRAFT` chỉ xuất hiện trong các điều kiện kiểm tra/lọc |
| 39 | `Nháp --> Yêu cầu` | NOT IN CODE | không tìm thấy code chuyển từ `ID__DRAFT` sang `ID__REQUEST` |
| 40 | `Yêu cầu --> Không duyệt` | CONFIRMED | `Common/Decline/HisExpMestDeclineCheck.cs:53` (bắt buộc đang `ID__REQUEST`), `HisExpMestDecline.cs:79` (`ID__REJECT`) |
| 41 | `Yêu cầu --> Đang thực hiện` | CONFIRMED | `Common/Approve/HisExpMestApproveCheck.cs:28-31, 94` (cho phép từ `ID__REQUEST`, `ID__EXECUTE`), `HisExpMestApprove.cs:306-309`; đơn nội trú `InPres/Approve/HisExpMestInPresApprove.cs:121`; phiếu lĩnh `Aggr/Approve/HisExpMestAggrApprove.cs:168` |
| 42 | `Đang thực hiện --> Hoàn thành` | CONFIRMED | `Common/Export/HisExpMestExportCheck.cs:81` + `HisExpMestExport.cs:228-233` (chỉ chuyển `ID__DONE` khi `IsDone(...)`); `Common/Finish/HisExpMestFinishCheck.cs:52` + `HisExpMestFinish.cs:54`; `InPres/Export/HisExpMestInPresExport.cs:96`; `Aggr/Export/ParentProcessor.cs:45` |
| 43 | Ghi chú: "Mã trạng thái phiếu xuất lấy từ bảng `HIS_EXP_MEST_STT`" | CONFIRMED | bảng tồn tại `EF/HIS_EXP_MEST_STT.cs`, backend nạp qua `M/Config/CFG/HisExpMestSttCFG.cs:15-25`; còn giá trị ID code dùng là hằng `IMSys.DbConfig` (mục 0) |
| 44 | Ghi chú: "Diện điều trị … lưu theo thời gian ở `HIS_PATIENT_TYPE_ALTER`, không phải một cờ trên hồ sơ" | **WRONG (nửa sau)** | Nửa đầu đúng: `EF/HIS_PATIENT_TYPE_ALTER.cs:28` `TREATMENT_TYPE_ID`, :30 `LOG_TIME`; backend chọn bản ghi theo `LOG_TIME <= InstructionTime` (`PRES/OutPatient/Create/HisServiceReqProcessor.cs:42, 175`). Nửa sau sai: hồ sơ **có** cột `HIS_TREATMENT.TDL_TREATMENT_TYPE_ID` (`EF/HIS_TREATMENT.cs:195`) và backend dùng nó (`HisServiceReqOutPatientPresCreateList.cs:113-115`) |

Chuyển trạng thái có trong code nhưng sơ đồ không vẽ (không tính vào verdict):

- `Không duyệt → Yêu cầu`: `Common/Undecline/HisExpMestUndeclineCheck.cs:50`, `HisExpMestUndecline.cs:62`.
- `Đang thực hiện → Yêu cầu` (hủy duyệt): `Common/Unapprove/HisExpMestUnapproveCheck.cs:46`, `HisExpMestUnapprove.cs:144`; `InPres/Unapprove/HisExpMestInPresUnapprove.cs:63, 86`; `Aggr/Unapprove/HisExpMestAggrUnapprove.cs:89`.
- `Hoàn thành → Đang thực hiện` (hủy xuất): điều kiện `Common/Unexport/HisExpMestUnexportCheck.cs:59`; gán `InPres/Unexport/HisExpMestInPresUnexport.cs:82`.
- `Hoàn thành → Yêu cầu` (hủy xuất kèm hủy duyệt): `Common/UnexportAndUnapprove/ExpMestProcessor.cs:81, 85`.
- Tạo thẳng ở `Đang thực hiện` / `Hoàn thành`: phiếu bán khi kho tự duyệt/tự xuất `Sale/Create/HisExpMestProcessor.cs:151-174`.
- Duyệt lại khi đang `Đang thực hiện` được phép (`HisExpMestApproveCheck.cs:28-31`).

## 4. Tổng kết

- 44 claim: **CONFIRMED 37** (trong đó #10, #25 và phần số của #30, #34, #37 chỉ kiểm được bằng hằng trong DLL, không có source), **WRONG 4** (#3, #19, #38, #44), **NOT IN CODE 3** (#20, #36, #39).
- Câu trong "Nguồn kiểm chứng" nói bảng ghi được suy từ khóa ngoại: với bước 4-5 nên thay bằng danh sách ở mục 2 (đã đọc từ MOS.MANAGER).
