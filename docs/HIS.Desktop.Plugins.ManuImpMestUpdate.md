# Sửa phiếu nhập NCC (ManuImpMestUpdate) — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.ManuImpMestUpdate |
| Loại | Form (`frmManuImpMestUpdate`) |
| Mục đích | Sửa phiếu nhập đã tạo (nhập NCC, nhập khác, kiểm kê, đầu kỳ): sửa, thêm, xóa dòng thuốc/vật tư rồi lưu lại. Mở từ danh sách phiếu nhập (nút sửa). |
| Người tạo | INVENTEC |
| Ngày tạo | — |
| Trạng thái | Bảo trì |

## 2. Quy Trình Nghiệp Vụ

### Luồng chính
1. Mở form với phiếu nhập cần sửa → nạp phiếu, chi tiết thuốc/vật tư (`V_HIS_IMP_MEST_MEDICINE`, `V_HIS_IMP_MEST_MATERIAL`) và lô (`HIS_MEDICINE`, `HIS_MATERIAL`) vào lưới.
2. Chọn thuốc/vật tư trên cây hoặc bấm sửa một dòng → nhập số lượng, giá, VAT, số lô, hạn sử dụng → Thêm / Cập nhật.
3. **Lưu** → gọi API cập nhật theo loại phiếu.

### Điều kiện nghiệp vụ
- Loại có `IS_REQUIRE_HSD = 1` (và không cho thiếu thông tin lô) thì bắt buộc nhập hạn sử dụng; hạn không được nhỏ hơn ngày hiện tại.
- **Vô thời hạn (TK-161, chỉ vật tư):** giống màn Nhập thuốc vật tư (`HIS.Desktop.Plugins.ImpMestCreate`). Ô tích cạnh ô Hạn sử dụng, chỉ bật với vật tư. Tích → xóa, khóa ô ngày, không bắt buộc HSD; dòng lưu `IS_NO_EXPIRED_DATE = 1`, `EXPIRED_DATE = null`. Nạp phiếu giữ cờ của lô; sửa phiếu ở màn này không làm mất cờ.

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| V_HIS_IMP_MEST, V_HIS_MANU_IMP_MEST | View | Phiếu nhập |
| V_HIS_IMP_MEST_MEDICINE, V_HIS_IMP_MEST_MATERIAL | View | Chi tiết phiếu khi nạp |
| HIS_MEDICINE, HIS_MATERIAL | Table | Lô thuốc, lô vật tư |
| V_HIS_MEDICINE_TYPE, V_HIS_MATERIAL_TYPE | View | Danh mục loại (cây chọn) |
| V_HIS_BID_MEDICINE_TYPE, V_HIS_BID_MATERIAL_TYPE | View | Thông tin thầu |

### Field nghiệp vụ liên quan
- `HIS_MATERIAL.IS_NO_EXPIRED_DATE`, `V_HIS_IMP_MEST_MATERIAL.IS_NO_EXPIRED_DATE` (TK-161).

## 4. UI Layout

### Sơ đồ giao diện
```
+-----------------------------------------------------------------+
| Loại nhập | Kho | Nguồn | Nhà cung cấp | ...                      |
+----------------------+------------------------------------------+
| Tab Thuốc | Vật tư   | Số lượng | Giá nhập | VAT                  |
| (cây chọn)           | Giá có VAT | Hạn sử dụng [ngày] [x] Vô thời hạn | Số lô |
|                      | [Thêm] [Cập nhật] [Hủy]                  |
+----------------------+------------------------------------------+
| Lưới chi tiết: ... | Số lô | Hạn sử dụng | ...                     |
+-----------------------------------------------------------------+
| [Lưu] [In]                                                      |
+-----------------------------------------------------------------+
```

### Điều khiển thêm theo TK-161
| Điều khiển | Vị trí | Mục đích |
|------------|--------|----------|
| `chkExpiredUnlimited` | `panelControl3` (ô Hạn sử dụng), Dock Right | Ô tích "Vô thời hạn" (`IVT_LANGUAGE_KEY__FORM_MANU_IMP_MEST_EDIT__CHK_EXPIRED_UNLIMITED`) |
| `gridViewImpMestDetail_CustomColumnDisplayText` | Cột `EXPIRED_DATE_STR` | Dòng có cờ hiện "Vô thời hạn" (`IVT_LANGUAGE_KEY__FORM_MANU_IMP_MEST_EDIT__EXPIRED_UNLIMITED`) |

Hàng Hạn sử dụng được nới rộng 70px (lấy từ ô Số lô) để chứa ô tích. Mã xử lý: `frmManuImpMestUpdate__Plus_NoExpiredDate.cs`.

## 5. API Endpoints

| Action | URI | Consumer |
|--------|-----|----------|
| Sửa phiếu nhập NCC | api/HisImpMest/ManuUpdate | MosConsumer |
| Sửa phiếu khác / kiểm kê / đầu kỳ | api/HisImpMest/OtherUpdate, InveUpdate, InitUpdate | MosConsumer |
| Nạp chi tiết | HIS_IMP_MEST_MEDICINE_GETVIEW, HIS_IMP_MEST_MATERIAL_GETVIEW | MosConsumer |
| Nạp lô | api/HisMedicine/Get, api/HisMaterial/Get | MosConsumer |

## 6. Dependencies

### Inter-Plugin
| Plugin | Ghi chú |
|--------|---------|
| HIS.Desktop.Plugins.ImpMestCreate | Màn nhập cùng nghiệp vụ; hai màn phải xử lý cờ Vô thời hạn như nhau |

## 7. Print

| Loại in | PrintTypeCode |
|---------|--------------|
| Phiếu in sau khi sửa | Mps000085, Mps000170, Mps000199 |

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 26/11/2026 | Lê Nguyễn Xuân Huy (TK-161) | Tạo tài liệu. Thêm ô tích **Vô thời hạn** cho vật tư như màn Nhập thuốc vật tư: chỉ bật với vật tư; tích thì xóa, khóa ô ngày, không báo thiếu HSD; Thêm/Cập nhật lưu `IS_NO_EXPIRED_DATE = 1`, `EXPIRED_DATE = null`; nạp phiếu chép cờ từ `V_HIS_IMP_MEST_MATERIAL` để lưu lại không mất; sửa dòng có cờ thì tích lại; lưới hiện "Vô thời hạn"; nhập hạn dùng trên lưới thì bỏ cờ. Nới hàng Hạn sử dụng 70px (bớt ô Số lô). Thêm `frmManuImpMestUpdate__Plus_NoExpiredDate.cs`, đa ngôn ngữ vi/en. |

## 9. Test Cases

### Nghiệp vụ Vô thời hạn (TK-161)
- [ ] Mở sửa phiếu có lô vật tư vô thời hạn → lưới hiện "Vô thời hạn".
- [ ] Lưu lại không sửa gì → DB vẫn giữ `IS_NO_EXPIRED_DATE = 1`.
- [ ] Bấm sửa dòng có cờ → ô tích được tích, ô ngày khóa.
- [ ] Bỏ tích, nhập ngày, Cập nhật, Lưu → cờ trống, có `EXPIRED_DATE`.
- [ ] Chọn thuốc → ô tích tắt; chọn vật tư → ô tích bật, chưa tích.
- [ ] Vật tư bắt buộc HSD + tích → Thêm không báo thiếu hạn sử dụng.
- [ ] Hàng Hạn sử dụng / Số lô hiển thị đủ, không bị che chữ.
