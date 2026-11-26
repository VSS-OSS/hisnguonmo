# Import chính sách giá dịch vụ — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.HisImportServicePaty |
| Loại | Form (`frmServicePaty`) |
| Mục đích | Import chính sách giá dịch vụ từ file Excel mẫu vào danh mục `HIS_SERVICE_PATY`. |
| Người tạo | Chưa xác định |
| Ngày tạo | Chưa xác định |
| Trạng thái | Bảo trì |

## 2. Quy Trình Nghiệp Vụ

### Luồng chính
1. "Tải file mẫu" → lưu file mẫu `IMPORT_SERVICE_PATY.xlsx`.
2. "Import" → chọn file Excel đã điền → đọc dữ liệu, kiểm tra từng dòng, hiển thị lên grid; dòng lỗi có nội dung lỗi.
3. "Dòng lỗi" → lọc các dòng lỗi.
4. "Lưu (Ctrl S)" → gọi API tạo danh sách (`api/HisServicePaty/CreateList`).
5. Lưu thành công → `MarkCacheMonitorChanged()` gọi `BackendDataWorker.CacheMonitorSyncExecute(type, false)` cho `V_HIS_SERVICE_PATY` — để các máy trạm khác tải lại cache (Việc 57984). Lỗi ở bước này chỉ ghi log, không ảnh hưởng kết quả import.

### Điều kiện nghiệp vụ (kiểm tra dữ liệu)
- Thiếu trường bắt buộc (`ThieuTruongDL`), vượt độ dài (`Maxlength`), giá trị không hợp lệ (`KhongHopLe`), đã bị khóa (`DaBiKhoa`/`TonTaiDaBiKhoa`), phải lớn hơn (`PhaiLonHon`).
- Danh sách cột chi tiết của file mẫu: Chưa xác định trong tài liệu này (xem file mẫu `IMPORT_SERVICE_PATY.xlsx` và `frmServicePaty.cs`).

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| HIS_SERVICE_PATY | Table | Dữ liệu tạo mới |
| V_HIS_SERVICE, HIS_PATIENT_TYPE, HIS_BRANCH, HIS_DEPARTMENT, V_HIS_ROOM, HIS_PACKAGE, HIS_SERVICE_CONDITION | Table/View | Danh mục tham chiếu (cache) |
| ServicePatyImportADO | ADO | Dòng dữ liệu import |

## 4. UI Layout

```
+----------------------------------------------------------------+
| [Tải file mẫu] [Import] [Dòng lỗi] ...          [Lưu (Ctrl S)] |
+----------------------------------------------------------------+
| Grid dữ liệu đọc từ file Excel (kèm nội dung lỗi)              |
+----------------------------------------------------------------+
```

- Cấu hình: `Config/AppConfigs.cs`.

## 5. API Endpoints

| Action | URI | Consumer |
|--------|-----|----------|
| Tạo chính sách giá | `api/HisServicePaty/CreateList` | MosConsumer |

## 6. Dependencies

- Library plugin / inter-plugin: không có.
- Cache: `BackendDataWorker` (đọc danh mục để kiểm tra; `CacheMonitorSyncExecute` báo thay đổi).

## 7. Print

Không có.

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 26/11/2026 | thongdq | Việc 57984 (TK-19): sau khi import thành công gọi `MarkCacheMonitorChanged()` → `BackendDataWorker.CacheMonitorSyncExecute` cho `V_HIS_SERVICE_PATY`, để các máy trạm khác làm mới cache. Lỗi chỉ ghi log. Tạo tài liệu module. |

## 9. Test Cases

### Chung
- [ ] Tải file mẫu → file `IMPORT_SERVICE_PATY.xlsx` mở được
- [ ] Import file hợp lệ → grid hiện đủ dòng, không lỗi → Lưu thành công
- [ ] File có dòng thiếu trường bắt buộc / sai định dạng / trùng → hiện lỗi đúng dòng

### Việc 57984
- [ ] Import thành công → `HIS_CACHE_MONITOR` có bản ghi `IS_RELOAD = 0` cho `V_HIS_SERVICE_PATY`
- [ ] Máy trạm khác đang mở HIS → dữ liệu mới import xuất hiện sau khi đồng bộ cache
- [ ] Import thất bại (API lỗi) → KHÔNG đánh dấu cache
- [ ] Lỗi khi đánh dấu cache → import vẫn báo thành công, LogSystem có log lỗi
