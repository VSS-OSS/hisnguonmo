# Nhập thuốc vật tư (ImpMestCreate) — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.ImpMestCreate |
| Loại | UC (`UCImpMestCreate`) |
| Mục đích | Tạo và sửa phiếu nhập thuốc, vật tư vào kho: nhập từ nhà cung cấp (NCC), nhập khác, nhập kiểm kê, nhập đầu kỳ. Nhập từng dòng thuốc/vật tư với số lượng, giá, VAT, số lô, hạn sử dụng, gói thầu, chính sách giá bán. |
| Người tạo | INVENTEC |
| Ngày tạo | — |
| Trạng thái | Bảo trì |

## 2. Quy Trình Nghiệp Vụ

### Luồng chính
1. Chọn loại nhập, kho nhập, nguồn nhập, nhà cung cấp (với nhập NCC).
2. Chọn thuốc (tab Thuốc) hoặc vật tư (tab Vật tư) trên cây; nhập số lượng, giá, VAT, số lô, hạn sử dụng, gói thầu; bấm **Thêm** để đưa vào lưới chi tiết.
3. Sửa dòng: bấm nút sửa trên lưới → dữ liệu dòng nạp lên ô nhập → **Cập nhật**.
4. **Lưu** → gọi API tạo/cập nhật phiếu theo loại nhập → in phiếu nhập kho (Mps000141) và các phiếu khác.

### Điều kiện nghiệp vụ
- Loại thuốc/vật tư có `IS_REQUIRE_HSD = 1` thì bắt buộc nhập hạn sử dụng, trừ khi loại cho phép thiếu thông tin lô (`ALLOW_MISSING_PKG_INFO`).
- Hạn sử dụng nhỏ hơn ngày hiện tại (nhập NCC) → hỏi xác nhận trước khi thêm.
- Hạn sử dụng còn lại phải đủ theo cấu hình `HIS_EXPIRED_DATE_CFG` với thuốc/vật tư trúng thầu có tuổi thọ.
- **Vô thời hạn (TK-161, chỉ vật tư):** ô tích "Vô thời hạn" cạnh ô Hạn sử dụng. Chỉ bật khi chọn vật tư, mặc định không tích; chọn thuốc thì tắt và bỏ tích. Tích → xóa và khóa ô ngày, gỡ quy tắc bắt buộc HSD; dòng lưu `HIS_MATERIAL.IS_NO_EXPIRED_DATE = 1`, `EXPIRED_DATE = null`. Bỏ tích → mở lại ô ngày, áp lại quy tắc bắt buộc theo `IS_REQUIRE_HSD`. Nhập hạn dùng trực tiếp trên lưới cho dòng vật tư → bỏ cờ.

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| HIS_IMP_MEST / V_HIS_IMP_MEST | Table / View | Phiếu nhập |
| HIS_MEDICINE, HIS_MATERIAL | Table | Lô thuốc, lô vật tư của phiếu |
| V_HIS_IMP_MEST_MEDICINE, V_HIS_IMP_MEST_MATERIAL | View | Chi tiết phiếu khi nạp lại để sửa, khi in |
| V_HIS_MEDICINE_TYPE, V_HIS_MATERIAL_TYPE | View | Danh mục loại thuốc, vật tư (cây chọn) |
| V_HIS_BID_MEDICINE_TYPE, V_HIS_BID_MATERIAL_TYPE | View | Thông tin thầu |
| HIS_MEDICINE_PATY, HIS_MATERIAL_PATY | Table | Chính sách giá bán của lô |
| HIS_EXPIRED_DATE_CFG | Table | Cấu hình hạn dùng tối thiểu theo tuổi thọ |

### Field nghiệp vụ liên quan
- `HIS_MATERIAL.EXPIRED_DATE`, `HIS_MATERIAL.IS_NO_EXPIRED_DATE` (TK-161: `1` = lô vô thời hạn, `EXPIRED_DATE` để trống). View `V_HIS_IMP_MEST_MATERIAL` có cùng cột.

## 4. UI Layout

### Sơ đồ giao diện
```
+-----------------------------------------------------------------+
| Loại nhập | Kho | Nguồn | Nhà cung cấp | Số chứng từ | ...         |
+----------------------+------------------------------------------+
| Tab Thuốc | Vật tư   | Số lượng | Giá | VAT | Số lô               |
| (cây chọn)           | Hạn sử dụng [ngày..] [x] Vô thời hạn      |
|                      | Gói thầu ... | Chính sách giá bán         |
|                      | [Thêm] [Cập nhật] [Hủy]                  |
+----------------------+------------------------------------------+
| Lưới chi tiết: STT | Mã | Tên | SL | Giá | Số lô | Hạn sử dụng ... |
+-----------------------------------------------------------------+
| [Lưu] [In] [Mới]                                                |
+-----------------------------------------------------------------+
```

### Điều khiển thêm theo TK-161
| Điều khiển | Vị trí | Mục đích |
|------------|--------|----------|
| `chkExpiredUnlimited` | `panelControlExpiredDate`, Dock Right | Ô tích "Vô thời hạn" (chữ: `IVT_LANGUAGE_KEY__UC_IMP_MEST_CREATE__CHK_EXPIRED_UNLIMITED`) |
| `gridViewImpMestDetail_CustomColumnDisplayText` | Cột `EXPIRED_DATE_STR` | Dòng có cờ hiện "Vô thời hạn" (`IVT_LANGUAGE_KEY__UC_IMP_MEST_CREATE__EXPIRED_UNLIMITED`) |

Mã xử lý ô tích: `UCImpMestCreate__Plus__NoExpiredDate.cs`.

## 5. API Endpoints

| Action | URI | Consumer |
|--------|-----|----------|
| Tạo phiếu nhập NCC | api/HisImpMest/ManuCreate | MosConsumer |
| Sửa phiếu nhập NCC | api/HisImpMest/ManuUpdate | MosConsumer |
| Tạo / sửa phiếu nhập khác | api/HisImpMest/OtherCreate, OtherUpdate | MosConsumer |
| Sửa phiếu kiểm kê | api/HisImpMest/InveUpdate | MosConsumer |
| Nạp chi tiết phiếu | HIS_IMP_MEST_MEDICINE_GETVIEW, HIS_IMP_MEST_MATERIAL_GETVIEW | MosConsumer |
| Nạp lô | api/HisMedicine/Get, api/HisMaterial/Get | MosConsumer |

## 6. Dependencies

### Inter-Plugin
| Plugin đích | Khi nào mở |
|-------------|-----------|
| HIS.Desktop.Plugins.HisDosageForm | Thêm dạng bào chế |
| HIS.Desktop.Plugins.HisRoleUser | Hội đồng kiểm nhập |

## 7. Print

| Loại in | PrintTypeCode | Ghi chú |
|---------|--------------|---------|
| Phiếu nhập kho | Mps000141 | TK-161: lô vật tư có `IS_NO_EXPIRED_DATE = 1` in "Vô thời hạn" ở cột hạn dùng; thuốc giữ nguyên |
| Các phiếu khác | Mps000085, Mps000170, Mps000199 | — |

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 26/11/2026 | Lê Nguyễn Xuân Huy (TK-161) | Tạo tài liệu. Thêm ô tích **Vô thời hạn** cho vật tư cạnh ô Hạn sử dụng: chỉ bật với vật tư; tích thì xóa, khóa ô ngày và không báo thiếu HSD (`CheckAllowAdd`); Thêm/Cập nhật dòng lưu `HisMaterial.IS_NO_EXPIRED_DATE = 1`, `EXPIRED_DATE = null`; bấm sửa dòng có cờ thì tích lại ô; lưới hiện "Vô thời hạn"; nhập hạn dùng trên lưới thì bỏ cờ. Nạp lại phiếu giữ cờ do chép nguyên `HIS_MATERIAL`. Thêm `UCImpMestCreate__Plus__NoExpiredDate.cs`, đa ngôn ngữ vi/en. Cần MOS và DB có cột `HIS_MATERIAL.IS_NO_EXPIRED_DATE`. |

## 9. Test Cases

### Nghiệp vụ Vô thời hạn (TK-161)
- [ ] Chọn thuốc → ô "Vô thời hạn" tắt, không tích được.
- [ ] Chọn vật tư → ô bật, mặc định không tích.
- [ ] Vật tư bắt buộc HSD, tích "Vô thời hạn" → ô ngày trống, bị khóa; Thêm không báo thiếu hạn sử dụng.
- [ ] Bỏ tích → ô ngày mở lại, lại bắt buộc nhập HSD.
- [ ] Lưới chi tiết: dòng có cờ hiện "Vô thời hạn" ở cột Hạn sử dụng.
- [ ] Bấm sửa dòng có cờ → ô được tích, ô ngày khóa; dòng không cờ → bỏ tích.
- [ ] Lưu phiếu → DB: `HIS_MATERIAL.IS_NO_EXPIRED_DATE = 1`, `EXPIRED_DATE` trống.
- [ ] Mở sửa lại phiếu, lưu lại không đổi gì → cờ vẫn còn.
- [ ] In phiếu nhập kho (Mps000141) → lô có cờ in "Vô thời hạn"; thuốc in ngày như cũ.
