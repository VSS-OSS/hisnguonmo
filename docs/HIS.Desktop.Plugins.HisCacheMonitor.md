# Quản lý cache toàn bộ máy trạm — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.HisCacheMonitor |
| Loại | Form (`frmHisCacheMonitor`) |
| Mục đích | Liệt kê các kiểu dữ liệu được cache cục bộ trên máy trạm và đánh dấu "làm mới" (bản ghi `HIS_CACHE_MONITOR`, `IS_RELOAD = 0`) để mọi máy trạm tải lại cache của kiểu dữ liệu đó. |
| Người tạo | Chưa xác định |
| Ngày tạo | Chưa xác định |
| Trạng thái | Bảo trì |

## 2. Quy Trình Nghiệp Vụ

### Luồng chính
1. Mở form → lấy danh sách kiểu dữ liệu cache (`listCache`, mỗi phần tử có `CacheMonitorKeyCode`/`CacheMonitorKeyName`) và gọi `api/HisCacheMonitor/Get` để ghép bản ghi `HIS_CACHE_MONITOR` theo `DATA_NAME`. Sắp xếp theo `MODIFY_TIME` giảm dần rồi `DATA_NAME`. Có ô tìm theo mã/tên dữ liệu.
2. **Làm mới 1 dòng** (nút trên dòng, cột "Làm mới"): gọi `MarkReload` cho dòng đó.
3. **Làm mới tất cả** (`btnRefreshAll`, file `HisCacheMonitor/frmHisCacheMonitor__RefreshAll.cs`, Việc 57984): hỏi xác nhận (kèm số kiểu dữ liệu) → với từng dòng đang hiển thị gọi `MarkReload` → thông báo kết quả `X/Y` (thành công/tổng) → tải lại grid. Ghi log Info số lượng và danh sách `DATA_NAME`.
4. `MarkReload` (dùng chung cho nút từng dòng và nút tất cả):
   - Dòng đã có bản ghi (`ID > 0`): tải bản ghi hiện tại, đặt `IS_RELOAD = 0`, gọi `api/HisCacheMonitor/Update`.
   - Chưa có: tạo `HIS_CACHE_MONITOR` mới với `DATA_NAME`, `IS_RELOAD = 0`, gọi `api/HisCacheMonitor/Create`.
   - Không tự hiện thông báo; lỗi chỉ ghi log Error kèm `DATA_NAME`.
5. Các máy trạm thấy `IS_RELOAD = 0` sẽ tải lại cache cục bộ của kiểu dữ liệu đó (cơ chế trong `BackendDataWorker`, xem `docs/system/06-data-cache.md`).

### Liên quan (Việc 57984)
- Màn hình chính HIS.Desktop đồng bộ toàn bộ cache cục bộ **một lần** khi vào màn hình chính nếu cấu hình SDA `CONFIG_KEY__HIS_DESKTOP__CACHE_LOCAL_SYNC_ALL_ON_START = 1` (mặc định `0`). Script CSDL: `SDA_RS/0039.0_20261126/1.sql`. Code: `HIS/HIS.Desktop/AppConfigKeys.cs`, `frmMainPlus__SyncCacheLocalData.cs`.
- 5 màn import danh mục (HisImportMaterialType, HisImportMedicineType, HisImportService, HisImportServicePaty, HisImportServiceRoom) sau khi import thành công tự báo thay đổi cache (`BackendDataWorker.CacheMonitorSyncExecute`).

### Điều kiện nghiệp vụ
- "Làm mới tất cả" chỉ chạy khi grid có ít nhất 1 dòng có `DATA_NAME`; áp dụng cho các dòng đang hiển thị (sau lọc từ khóa).
- Nút bị khóa trong lúc xử lý để tránh bấm 2 lần.

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| HIS_CACHE_MONITOR | Table | Trạng thái làm mới cache theo kiểu dữ liệu (`DATA_NAME`, `IS_RELOAD`, `IS_ACTIVE`, audit) |
| CacheMonitorADO | ADO | Dòng grid: `DATA_NAME`, `DATA_DISPLAY` + trường của HIS_CACHE_MONITOR |

## 4. UI Layout

```
+------------------------------------------------------------------------------+
| [Từ khóa] [Tìm (Ctrl F)]                                  [Làm mới tất cả]   |
+------------------------------------------------------------------------------+
| STT | Khóa | Sửa | Mã dữ liệu | Tên dữ liệu | Làm mới | Trạng thái |          |
| Thời gian tạo | Người tạo | Lần làm mới gần nhất | Thời gian sửa | Người sửa   |
+------------------------------------------------------------------------------+
```

- Cột mới "Lần làm mới gần nhất" (`LAST_REFRESH_TIME_STR`, unbound) = `MODIFY_TIME ?? CREATE_TIME`.
- Phím tắt (BarManager): Tìm (Ctrl F), Sửa (Ctrl S), Thêm (Ctrl N), Làm lại (Ctrl R), F2.
- Form phụ: `frmRefeshOne`.
- Đa ngôn ngữ: `Resources/Lang.vi/en.resx`, `Message.Lang.vi/en.resx` (`BanCoMuonLamMoiTatCaKhong`, `KetQuaLamMoiTatCa`).

## 5. API Endpoints

| Action | URI | Consumer | Ghi chú |
|--------|-----|----------|---------|
| Lấy danh sách | `api/HisCacheMonitor/Get` | MosConsumer | ORDER_FIELD = MODIFY_TIME |
| Tạo mới | `api/HisCacheMonitor/Create` | MosConsumer | Dùng trong `MarkReload` |
| Cập nhật | `api/HisCacheMonitor/Update` | MosConsumer | Dùng trong `MarkReload` |
| Xóa | `api/HisCacheMonitor/Delete` | MosConsumer | |
| Khóa/mở khóa | `api/HisCacheMonitor/ChangeLock` | MosConsumer | |

## 6. Dependencies

- Library plugin: không có.
- Inter-plugin: không có.

## 7. Print

Không có.

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 26/11/2026 | thongdq | Việc 57984 (TK-19): thêm nút "Làm mới tất cả" (`btnRefreshAll`) đánh dấu `IS_RELOAD = 0` cho mọi kiểu dữ liệu, báo kết quả X/Y; tách `MarkReload` dùng chung với nút từng dòng; thêm cột "Lần làm mới gần nhất". Tạo tài liệu module. |

## 9. Test Cases

### Chung
- [ ] Mở form → grid hiện đủ kiểu dữ liệu cache, đúng trạng thái
- [ ] Tìm theo mã/tên dữ liệu → lọc đúng
- [ ] Làm mới 1 dòng → bản ghi có `IS_RELOAD = 0`, grid cập nhật

### Việc 57984
- [ ] Bấm "Làm mới tất cả" → hỏi xác nhận có số kiểu dữ liệu; chọn Không → không gọi API
- [ ] Chọn Có → mọi dòng được tạo/cập nhật `HIS_CACHE_MONITOR` với `IS_RELOAD = 0`; thông báo "X/Y" với X = Y
- [ ] Dòng chưa có bản ghi → Create; dòng đã có → Update
- [ ] Một số dòng lỗi API → thông báo X < Y, LogSystem ghi `DATA_NAME` dòng lỗi
- [ ] Đang lọc từ khóa → chỉ làm mới các dòng đang hiển thị
- [ ] Cột "Lần làm mới gần nhất" = Thời gian sửa (hoặc Thời gian tạo nếu chưa sửa); cập nhật sau khi làm mới
- [ ] Máy trạm khác đang mở HIS tải lại cache các kiểu dữ liệu đã đánh dấu
- [ ] `CONFIG_KEY__HIS_DESKTOP__CACHE_LOCAL_SYNC_ALL_ON_START = 1` → vào màn hình chính đồng bộ toàn bộ cache một lần; `= 0` (mặc định) → không
- [ ] Giao diện tiếng Anh → nút/cột/thông báo hiển thị tiếng Anh
