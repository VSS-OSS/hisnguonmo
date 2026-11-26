# Import loại thuốc — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.HisImportMedicineType |
| Loại | Form (`frmMedicineType`) |
| Mục đích | Import loại thuốc từ file Excel mẫu vào danh mục `HIS_MEDICINE_TYPE`. |
| Người tạo | Chưa xác định |
| Ngày tạo | Chưa xác định |
| Trạng thái | Bảo trì |

## 2. Quy Trình Nghiệp Vụ

### Luồng chính
1. "Tải file mẫu" → lưu file mẫu `IMPORT_MEDICINE.xlsx`.
2. "Import" → chọn file Excel đã điền → đọc dữ liệu, kiểm tra từng dòng, hiển thị lên grid; dòng lỗi có nội dung lỗi.
3. "Dòng lỗi" → lọc các dòng lỗi; "Xuất dữ liệu lỗi" → xuất `DanhSachLoiImportLoaiThuoc.xlsx`. Nếu hãng sản xuất chưa có → form `frmWarning` cho "Bổ sung vào danh mục" hoặc "Bỏ qua".
4. "Lưu (Ctrl S)" → gọi API tạo danh sách (`api/HisMedicineType/CreateList`).
5. Lưu thành công → `MarkCacheMonitorChanged()` gọi `BackendDataWorker.CacheMonitorSyncExecute(type, false)` cho `V_HIS_MEDICINE_TYPE`, `V_HIS_SERVICE` — để các máy trạm khác tải lại cache (Việc 57984). Lỗi ở bước này chỉ ghi log, không ảnh hưởng kết quả import.

### Điều kiện nghiệp vụ (kiểm tra dữ liệu)
- Thiếu trường bắt buộc (`ThieuTruongDL`), vượt độ dài (`Maxlength`), giá trị không hợp lệ (`KhongHopLe`), trùng trong file (`TonTaiTrungNhauTrongFileImport`), tên không có trong danh mục (`TenKhongCoTrongDanhMuc`).
- Danh sách cột chi tiết của file mẫu: Chưa xác định trong tài liệu này (xem file mẫu `IMPORT_MEDICINE.xlsx` và `frmMedicineType.cs`).

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| HIS_MEDICINE_TYPE | Table | Dữ liệu tạo mới |
| V_HIS_MEDICINE_TYPE | View | Kiểm tra trùng mã |
| HIS_ACTIVE_INGREDIENT | Table | Hoạt chất |
| HIS_SERVICE_UNIT, HIS_MANUFACTURER, HIS_SUPPLIER, HIS_ATC, HIS_HTU, HIS_MEDICINE_GROUP, HIS_MEDICINE_LINE, HIS_MEDICINE_USE_FORM, HIS_PROCESSING_METHOD, HIS_SOURCE_MEDICINE, HIS_HEIN_SERVICE_TYPE, HIS_GENDER, SDA_NATIONAL | Table | Danh mục tham chiếu (cache) |
| MedicineTypeImportADO | ADO | Dòng dữ liệu import |

## 4. UI Layout

```
+----------------------------------------------------------------+
| [Tải file mẫu] [Import] [Dòng lỗi] ...          [Lưu (Ctrl S)] |
+----------------------------------------------------------------+
| Grid dữ liệu đọc từ file Excel (kèm nội dung lỗi)              |
+----------------------------------------------------------------+
```

- Cấu hình: `MOS.HIS_SERVICE.SERVICE_CODE_OPTION`.

## 5. API Endpoints

| Action | URI | Consumer |
|--------|-----|----------|
| Lấy loại thuốc | `/api/HisMedicineType/GetView` | MosConsumer |
| Lấy hoạt chất | `/api/HisActiveIngredient/Get` | MosConsumer |
| Tạo loại thuốc | `api/HisMedicineType/CreateList` | MosConsumer |
| Tạo hãng sản xuất | `api/HisManufacturer/CreateList` | MosConsumer |

## 6. Dependencies

- Library plugin / inter-plugin: không có.
- Cache: `BackendDataWorker` (đọc danh mục để kiểm tra; `CacheMonitorSyncExecute` báo thay đổi).

## 7. Print

Không có.

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 26/11/2026 | thongdq | Việc 57984 (TK-19): sau khi import thành công gọi `MarkCacheMonitorChanged()` → `BackendDataWorker.CacheMonitorSyncExecute` cho `V_HIS_MEDICINE_TYPE`, `V_HIS_SERVICE`, để các máy trạm khác làm mới cache. Lỗi chỉ ghi log. Tạo tài liệu module. |

## 9. Test Cases

### Chung
- [ ] Tải file mẫu → file `IMPORT_MEDICINE.xlsx` mở được
- [ ] Import file hợp lệ → grid hiện đủ dòng, không lỗi → Lưu thành công
- [ ] File có dòng thiếu trường bắt buộc / sai định dạng / trùng → hiện lỗi đúng dòng

### Việc 57984
- [ ] Import thành công → `HIS_CACHE_MONITOR` có bản ghi `IS_RELOAD = 0` cho `V_HIS_MEDICINE_TYPE`, `V_HIS_SERVICE`
- [ ] Máy trạm khác đang mở HIS → dữ liệu mới import xuất hiện sau khi đồng bộ cache
- [ ] Import thất bại (API lỗi) → KHÔNG đánh dấu cache
- [ ] Lỗi khi đánh dấu cache → import vẫn báo thành công, LogSystem có log lỗi
