# HIS.Desktop.Plugins.HisImportBid — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.HisImportBid |
| Loại | Form (FormBase) — `FormImportBid` |
| Mục đích | Màn "Nhập khẩu thầu": tải file mẫu Excel, đọc file thầu (thuốc, vật tư, máu), kiểm lỗi từng dòng, lưu thành các gói thầu (`HIS_BID`) |
| Người tạo | IVT |
| Ngày cập nhật gần nhất | 10/12/2026 |
| Trạng thái | Bảo trì |

## 2. Quy Trình Nghiệp Vụ

### Luồng chính

```
1. Chọn "Loại file" (cboFileType): "Thuốc", "Dùng chung (thuốc, vật tư, máu)" hoặc "Vật tư".
   Mặc định "Dùng chung", nhớ lựa chọn lần trước (ControlStateWorker, KEY = cboFileType).
2. "Tải file mẫu": chép Tmp\Imp\<file mẫu>.xlsx ra nơi người dùng chọn
     - Thuốc      → IMPORT_BID_THUOC.xlsx
     - Dùng chung → IMPORT_BID.xlsx
     - Vật tư     → IMPORT_BID_VATTU.xlsx
3. "Import": đọc sheet 1 (Inventec.Common.ExcelImport, gán cột theo thẻ {%IMPORT%}.{FIELD} ở dòng 3)
     - Thuốc      → mọi dòng có dữ liệu (IsNotNullRow) vào addListMedicineTypeToProcessList(…, true)
     - Vật tư     → mọi dòng có dữ liệu (IsNotNullRow) vào addListMaterialTypeToProcessList
     - Dùng chung → cột "Là thuốc" = x vào addListMedicineTypeToProcessList(…, false),
                    còn lại vào addListMaterialTypeToProcessList
4. Kiểm lỗi từng dòng (CheckDuplicateBatchDivisionCode, CheckValidData → ProcessMessError).
   Có dòng lỗi → khóa nút "Lưu", nút "Dòng lỗi" lọc các dòng lỗi, "Xuất lỗi" ra Excel.
5. "Lưu": nhóm dòng theo (BID_NAME, BID_EXTRA_CODE, BID_NUMBER, BID_TYPE_ID, BID_YEAR),
   mỗi nhóm = 1 HIS_BID kèm HIS_BID_MEDICINE_TYPE / HIS_BID_MATERIAL_TYPE / HIS_BID_BLOOD_TYPE
   → api/HisBid/Create.
```

### File mẫu (repo `test/histest`, `x64/Tmp/Imp/`)

| File | Dùng cho | Cột khác biệt |
|------|----------|---------------|
| `IMPORT_BID.xlsx` | Dùng chung (thuốc, vật tư, máu) | Có "Là thuốc" (`IS_MEDICINE`), "Mã đường dùng" (`MEDICINE_USE_FORM_CODE`), "Mã vật tư tương đương" (`MATERIAL_TYPE_MAP_CODE`), "Tuổi thọ" Tháng/Ngày/Giờ |
| `IMPORT_BID_VATTU.xlsx` | Chỉ vật tư | Bỏ "Là thuốc" và các cột riêng thuốc (hoạt chất, đường dùng, dạng bào chế, mã/tên trúng thầu, mã dự thầu, nồng độ, hiệu lực dòng, mã CSKCB chuyển, tuổi thọ); đổi tên 5 cột (Mã vật tư, Quyết định phê duyệt kết quả trúng thầu, Hiệu lực hợp đồng từ/đến, Số lưu hành); thêm 7 cột mới (xem mục 3). "Tên BHYT", "Quy cách đóng gói", "Số lưu hành" vẫn có trong file nhưng dòng vật tư phải để trống |
| `IMPORT_BID_THUOC.xlsx` | Chỉ thuốc | Bỏ 5 cột trên trừ đường dùng; "Mã thuốc" (`MEDICINE_TYPE_CODE`), "Tên đường dùng" (`MEDICINE_USE_FORM_NAME`). Các cột khác giữ thẻ như `IMPORT_BID.xlsx` |

### Điều kiện nghiệp vụ

- Loại "Thuốc":
  - Mã không có trong `V_HIS_MEDICINE_TYPE` (kể cả mã vật tư, mã máu) → lỗi dòng "Mã thuốc không hợp lệ.".
  - "Tên đường dùng" có giá trị → tìm `HIS_MEDICINE_USE_FORM` đang hoạt động theo tên (bỏ khoảng trắng đầu cuối, không phân biệt hoa thường). Đúng 1 → gán ID/mã/tên; không có → "Tên đường dùng không hợp lệ."; nhiều → "Tên đường dùng trùng nhiều đường dùng.".
  - "Tên đường dùng" để trống → giữ đường dùng của loại thuốc (như file dùng chung khi để trống mã đường dùng).
  - Mã/Tên trúng thầu, Mã dự thầu (cột `BID_MATERIAL_TYPE_CODE/NAME`, `JOIN_BID_MATERIAL_TYPE_CODE`) gán vào `BID_MEDICINE_TYPE_CODE/NAME`, `JOIN_BID_MEDICINE_TYPE_CODE` như dòng thuốc của file dùng chung.
- Loại "Dùng chung": xử lý như trước TN-255.
- Dòng có lỗi (`ERROR`) không được lưu; phải sửa file và import lại.
- Hiệu lực thầu (`VALID_FROM_TIME`, `VALID_TO_TIME`) lấy từ dòng đầu tiên có giá trị của mỗi nhóm, lưu trên `HIS_BID`.

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| V_HIS_MEDICINE_TYPE | View (cache) | Kiểm mã thuốc, lấy thông tin loại thuốc; `ImportADO` kế thừa |
| V_HIS_MATERIAL_TYPE | View (cache) | Kiểm mã vật tư (file dùng chung) |
| HIS_BLOOD_TYPE | Table (cache) | Kiểm mã máu (file dùng chung) |
| HIS_MEDICINE_USE_FORM | Table (cache) | Đường dùng: theo mã (dùng chung) hoặc theo tên (thuốc) |
| HIS_SUPPLIER, HIS_MANUFACTURER | Table (cache) | Nhà thầu, hãng sản xuất |
| HIS_BID_TYPE, HIS_BID_FORM | Table (API) | Loại thầu, hình thức thầu |
| HIS_BID | Table | Gói thầu được tạo |
| HIS_BID_MEDICINE_TYPE / HIS_BID_MATERIAL_TYPE / HIS_BID_BLOOD_TYPE | Table | Dòng thầu thuốc / vật tư / máu |

### 7 cột mới của `HIS_BID_MATERIAL_TYPE` (TN-256)

| Cột trong file | Trường DB | Kiểu | Kiểm |
|---|---|---|---|
| Ngày ban hành QĐ | `BID_DECISION_DATE` | NUMBER(14) | dd/MM/yyyy, để trống được |
| Tên thương mại sản phẩm trúng thầu theo QĐ trúng thầu | `WINNING_COMMERCIAL_NAME` | VARCHAR2(1000) | tối đa 1000 ký tự |
| Mã hiệu sản phẩm trúng thầu | `WINNING_PRODUCT_CODE` | VARCHAR2(500) | tối đa 500 ký tự |
| Số hợp đồng | `CONTRACT_NUMBER` | VARCHAR2(500) | tối đa 500 ký tự |
| Ngày hợp đồng | `CONTRACT_DATE` | NUMBER(14) | dd/MM/yyyy, để trống được |
| DVKT | `TECHNICAL_SERVICE_CODE` | VARCHAR2(4000) | tối đa 4000 ký tự |
| TINHNANG_KT | `TECHNICAL_FEATURE` | VARCHAR2(4000) | tối đa 4000 ký tự |

Lưu theo từng dòng vật tư, khác `VALID_FROM_TIME` / `VALID_TO_TIME` nằm ở `HIS_BID` là theo cả gói.
Script thêm cột: `database/HIS_RS/0618.0/109.sql` (kèm tạo lại view `V_HIS_BID_MATERIAL_TYPE`).

## 4. UI Layout

```
+-------------------------------------------------------------------------------------------+
| Loại file: [Thuốc | Dùng chung ▼] [Tải file mẫu] [Import] [Dòng lỗi] [Lưu] [Xuất lỗi]     |
+-------------------------------------------------------------------------------------------+
| Grid dòng import: STT | Xóa | Lỗi | Mã thuốc/VT | Tên | Nhà thầu | SL | Giá | VAT | ...    |
+-------------------------------------------------------------------------------------------+
```

- Không dùng UC dùng chung. Grid hiển thị dữ liệu đọc từ file (chưa lưu) nên không có 4 cột audit.

## 5. API Endpoints

| Action | URI | Consumer | Filter |
|--------|-----|----------|--------|
| Lấy loại thầu | /api/HisBidType/Get | MosConsumer | HisBidTypeFilter |
| Lấy hình thức thầu | /api/HisBidForm/Get | MosConsumer | HisBidFormFilter |
| Tạo thầu | api/HisBid/Create | MosConsumer | — (HIS_BID kèm danh sách dòng thầu) |

## 6. Dependencies

### Library Plugins
| Library | Mục đích |
|---------|----------|
| HIS.Desktop.Library.CacheClient | ControlStateWorker — nhớ "Loại file" |

### Inter-Plugin
Không mở plugin khác.

## 7. Print

Không có. "Xuất lỗi" xuất danh sách dòng lỗi ra Excel (FlexCel).

## 8. Changelog

### Nâng cấp cho việc TN-256

Làm đủ 3 bước, thiếu bước nào màn nhập thầu cũng hỏng:

1. **DB**: chạy `database/HIS_RS/0618.0/109.sql` (thêm 7 cột + tạo lại view `V_HIS_BID_MATERIAL_TYPE`).
   Chạy lại nhiều lần được. Sau khi chạy, view khác phụ thuộc `HIS_BID_MATERIAL_TYPE` bị đánh dấu
   INVALID là bình thường, Oracle tự biên dịch lại khi dùng.
2. **MOS API**: build lại và triển khai bản có `MOS.EFMODEL` mới.
3. **Máy trạm HIS**: chép đè plugin `HIS.Desktop.Plugins.HisImportBid.dll` **và** `MOS.EFMODEL.dll`.
   `MOS.EFMODEL.dll` nằm ở **hai chỗ**: `x64\MOS.EFMODEL.dll` (cạnh `HIS.exe`, là bản .NET thực sự
   nạp) và `x64\ReferencedAssemblies\MOS.EFMODEL.dll`. **Phải thay cả hai.** Nếu chỉ thay
   `ReferencedAssemblies`, bấm Lưu sẽ không phản hồi và log ghi
   `MissingMethodException: ... set_BID_DECISION_DATE`.

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 14/12/2026 | ls_hoangminhduc | TN-256 (BV Nguyễn Tri Phương): thêm loại file "Vật tư" (`EnumImportFileType.Material`), mẫu `IMPORT_BID_VATTU.xlsx`, mọi dòng có dữ liệu là vật tư. Thêm 7 cột vào `HIS_BID_MATERIAL_TYPE` (script `HIS_RS/0618.0/109.sql`, sửa `DataModelTable.edmx` và `DataModelView.edmx` trong `MOS.EFMODEL`). `ImportADO` thêm 7 thuộc tính; `SetBidMaterialExtraFields` đọc và kiểm (ngày `dd/MM/yyyy`, độ dài); `ToTimeNumber` chuyển sang số khi lưu; thêm 7 cột vào lưới xem trước. Chuỗi `...FILE_TYPE__MATERIAL` trong `Lang.vi/en.resx`. Giữ nguyên quy định dòng vật tư không được nhập Tên BHYT / Quy cách đóng gói / Số lưu hành. |
| 10/12/2026 | datht2 | TN-255 (BV Nguyễn Tri Phương, V+ #53507): thêm ô "Loại file" (Thuốc / Dùng chung, mặc định Dùng chung, nhớ bằng ControlStateWorker). Tải mẫu theo loại (`IMPORT_BID_THUOC.xlsx` / `IMPORT_BID.xlsx`). Loại Thuốc: mọi dòng là thuốc, chỉ nhận mã trong `V_HIS_MEDICINE_TYPE`, tìm đường dùng theo tên (0 hoặc nhiều kết quả là lỗi dòng), luôn gán mã/tên trúng thầu, mã dự thầu. `ImportADO.IsNotNullRow` xét thêm `MEDICINE_USE_FORM_NAME`. Thêm kiểm rỗng trước khi đo độ dài mã/tên trúng thầu, mã dự thầu. Thông báo mới trong `Lang.vi/en.resx`. File mới `Base/EnumImportFileType.cs`; tham chiếu thêm `HIS.Desktop.Library.CacheClient`, `IMSys.DbConfig.HIS_RS`. Tạo tài liệu này. |

## 9. Test Cases

### Loại file
- [ ] Mở màn lần đầu → "Loại file" = Dùng chung
- [ ] Chọn Thuốc, đóng mở lại màn → vẫn là Thuốc
- [ ] Thuốc + "Tải file mẫu" → tên gợi ý IMPORT_BID_THUOC, file có "Mã thuốc", "Tên đường dùng", không có Là thuốc / Mã vật tư tương đương / Tuổi thọ
- [ ] Dùng chung + "Tải file mẫu" → IMPORT_BID như cũ

### Import loại Thuốc
- [ ] Tên đường dùng đúng (vd "Uống", "uống ") → lưu đúng mã đường dùng
- [ ] Tên đường dùng sai → lỗi "Tên đường dùng không hợp lệ." đúng dòng, không lưu được
- [ ] Tên đường dùng trùng nhiều đường dùng → lỗi "Tên đường dùng trùng nhiều đường dùng."
- [ ] Mã vật tư hoặc mã máu trong file thuốc → lỗi "Mã thuốc không hợp lệ.", không lưu
- [ ] Mã/Tên trúng thầu, Mã dự thầu, hiệu lực, hình thức thầu… lưu đúng như file dùng chung

### Import loại Dùng chung
- [ ] File IMPORT_BID có thuốc, vật tư, máu → kết quả như trước khi sửa

### Import loại Vật tư (TN-256)
- [ ] Vật tư + "Tải file mẫu" → tên gợi ý IMPORT_BID_VATTU
- [ ] Mã vật tư có trong danh mục → lưới hiện đúng tên và đơn vị tính, không báo lỗi
- [ ] 7 cột mới trong file → hiện đủ trên lưới và lưu đúng vào `HIS_BID_MATERIAL_TYPE`
- [ ] Ngày ban hành QĐ / Ngày hợp đồng sai định dạng → lỗi dòng "… không đúng định dạng dd/MM/yyyy."
- [ ] Hai cột ngày để trống → không báo lỗi, lưu null
- [ ] Số hợp đồng > 500 ký tự → lỗi "Số hợp đồng vượt quá 500 ký tự."
- [ ] Dòng vật tư điền Số lưu hành → vẫn lỗi "Không được nhập số đăng ký" như trước
