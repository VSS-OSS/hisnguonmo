# Import dịch vụ — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.HisImportService |
| Loại | Form (`frmService`) |
| Mục đích | Import dịch vụ từ file Excel mẫu vào danh mục `HIS_SERVICE`. |
| Người tạo | Chưa xác định |
| Ngày tạo | Chưa xác định |
| Trạng thái | Bảo trì |

## 2. Quy Trình Nghiệp Vụ

### Luồng chính
1. "Tải file mẫu" → lưu file mẫu `IMPORT_SERVICE.xlsx`.
2. "Import" → chọn file Excel đã điền → đọc dữ liệu, kiểm tra từng dòng, hiển thị lên grid; dòng lỗi có nội dung lỗi.
3. "Dòng lỗi" → lọc các dòng lỗi. Form có 2 tab: "Dịch vụ" và "Thuốc phóng xạ" (HIS_SERVICE_METY, tạo/cập nhật qua `api/HisServiceMety/CreateList`/`UpdateList`).
4. "Lưu (Ctrl S)" → gọi API tạo danh sách (`api/HisService/CreateList`).
5. Lưu thành công → `MarkCacheMonitorChanged()` gọi `BackendDataWorker.CacheMonitorSyncExecute(type, false)` cho `V_HIS_SERVICE`, `V_HIS_SERVICE_PATY`, `V_HIS_SERVICE_ROOM` — để các máy trạm khác tải lại cache (Việc 57984). Lỗi ở bước này chỉ ghi log, không ảnh hưởng kết quả import.

### Điều kiện nghiệp vụ (kiểm tra dữ liệu)
- Thiếu trường bắt buộc (`ThieuTruongDL`), vượt độ dài (`Maxlength`), giá trị không hợp lệ (`KhongHopLe`), trùng trong file, cha và con trùng nhau (`ChaVaConTrungNhau`), chỉ cho phép với loại dịch vụ PTTT (`ChiChoPhepNhapVoiLoaiDichVuLaPTTT`), không tồn tại / đã tồn tại.
- Danh sách cột chi tiết của file mẫu: Chưa xác định trong tài liệu này (xem file mẫu `IMPORT_SERVICE.xlsx` và `frmService.cs`).

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| HIS_SERVICE | Table | Dữ liệu tạo mới |
| HIS_SERVICE_METY / V_HIS_SERVICE_METY | Table/View | Thuốc phóng xạ của dịch vụ (tab 2) |
| V_HIS_SERVICE, V_HIS_MEDICINE_TYPE | View | Kiểm tra mã, dịch vụ cha, thuốc |
| HIS_SERVICE_TYPE, HIS_SERVICE_UNIT, HIS_PATIENT_TYPE, HIS_PTTT_GROUP, HIS_PTTT_METHOD, HIS_ICD_CM, HIS_PACKAGE, HIS_EMR_FORM, HIS_HEIN_SERVICE_TYPE, HIS_GENDER | Table | Danh mục tham chiếu (cache) |
| ServiceImportADO, ServiceMetyImportADO | ADO | Dòng dữ liệu import |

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
| Tạo dịch vụ | `api/HisService/CreateList` | MosConsumer |
| Lấy thuốc phóng xạ | `api/HisServiceMety/GetView` | MosConsumer |
| Tạo/sửa thuốc phóng xạ | `api/HisServiceMety/CreateList`, `api/HisServiceMety/UpdateList` | MosConsumer |

## 6. Dependencies

- Library plugin / inter-plugin: không có.
- Cache: `BackendDataWorker` (đọc danh mục để kiểm tra; `CacheMonitorSyncExecute` báo thay đổi).

## 7. Print

Không có.

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 26/11/2026 | thongdq | Việc 57984 (TK-19): sau khi import thành công gọi `MarkCacheMonitorChanged()` → `BackendDataWorker.CacheMonitorSyncExecute` cho `V_HIS_SERVICE`, `V_HIS_SERVICE_PATY`, `V_HIS_SERVICE_ROOM`, để các máy trạm khác làm mới cache. Lỗi chỉ ghi log. Tạo tài liệu module. |
| 15/12/2026 | thongdq | TK-609: thêm cột **Nhóm dv** (`BED_AMOUNT_GROUP_STR`, cột AO file mẫu IMPORT_SERVICE.xlsx) và cột lưới `gcBedAmountGroup`. Chỉ nhận 1/2/3 với dịch vụ loại Giường, sai thì báo "Nhóm dv không hợp lệ". |

## 9. Test Cases

### Chung
- [ ] Tải file mẫu → file `IMPORT_SERVICE.xlsx` mở được
- [ ] Import file hợp lệ → grid hiện đủ dòng, không lỗi → Lưu thành công
- [ ] File có dòng thiếu trường bắt buộc / sai định dạng / trùng → hiện lỗi đúng dòng

### Việc 57984
- [ ] Import thành công → `HIS_CACHE_MONITOR` có bản ghi `IS_RELOAD = 0` cho `V_HIS_SERVICE`, `V_HIS_SERVICE_PATY`, `V_HIS_SERVICE_ROOM`
- [ ] Máy trạm khác đang mở HIS → dữ liệu mới import xuất hiện sau khi đồng bộ cache
- [ ] Import thất bại (API lỗi) → KHÔNG đánh dấu cache
- [ ] Lỗi khi đánh dấu cache → import vẫn báo thành công, LogSystem có log lỗi

### TK-609 — Nhóm dịch vụ giường theo block 12 giờ
- [ ] Import dịch vụ Giường có Nhóm dv = 1/2/3 → lưu đúng BED_AMOUNT_GROUP
- [ ] Nhóm dv = 4, chữ, hoặc dịch vụ không phải Giường → báo lỗi dòng
