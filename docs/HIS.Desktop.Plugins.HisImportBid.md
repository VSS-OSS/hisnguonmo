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
1. Chọn "Loại file" (cboFileType): "Thuốc" hoặc "Dùng chung (thuốc, vật tư, máu)".
   Mặc định "Dùng chung", nhớ lựa chọn lần trước (ControlStateWorker, KEY = cboFileType).
2. "Tải file mẫu": chép Tmp\Imp\<file mẫu>.xlsx ra nơi người dùng chọn
     - Thuốc      → IMPORT_BID_THUOC.xlsx
     - Dùng chung → IMPORT_BID.xlsx
3. "Import": đọc sheet 1 (Inventec.Common.ExcelImport, gán cột theo thẻ {%IMPORT%}.{FIELD} ở dòng 3)
     - Thuốc      → mọi dòng có dữ liệu (IsNotNullRow) vào addListMedicineTypeToProcessList(…, true)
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

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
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
