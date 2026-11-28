# MPS000529 — Phiếu Dự Trù Cung Ứng — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Processor | `MPS.Processor.Mps000529` (+ `MPS.Processor.Mps000529.PDO`) |
| Mẫu in | Phiếu dự trù cung ứng đã duyệt, nhóm theo nhà cung cấp (A4 ngang) |
| Engine | Excel FlexCel (`Inventec.Common.FlexCellExport`) |
| Gọi từ | `HIS.Desktop.Plugins.SupplyAnticipateCreate`: nút "In phiếu", chỉ hiện khi phiếu ở trạng thái Đã duyệt (`SUPPLY_STT` = 5) |
| Nguồn mã | Đồng bộ từ DLL Inventec (việc 39336 cung ứng hàng hóa), mã dịch ngược |

Inventec lúc đầu đặt mã Mps000527, sau đổi thành Mps000529. Ở git mới Mps000527 đã dùng cho mẫu khác nên giữ 529.

## 2. Dữ Liệu Đầu Vào (PDO)

`Mps000529PDO(V_HIS_ANTICIPATE anticipate, List<Mps000529LineADO> lines)`.

`Mps000529LineADO`: `SUPPLIER_ID`, `SUPPLIER_CODE`, `SUPPLIER_NAME`, `IS_MATERIAL`, `KIND_NAME`, `TYPE_CODE`, `TYPE_NAME`, `SERVICE_UNIT_NAME`, `PACKING`, `AMOUNT` (dự trù), `APPROVAL_AMOUNT` (duyệt), `IMP_PRICE`, `IMP_VAT_RATIO`, `NOTE`. Thuộc tính tính sẵn: `VAT_PERCENT`, `TOTAL_PRICE` = SL duyệt × giá nhập, `VAT_PRICE`, `TOTAL_PRICE_WITH_VAT`. `SUPPLIER_KEY`, `STT` do processor gán.

## 3. Key / Bảng Đổ Vào Template

| Key | Nguồn |
|-----|-------|
| Cột của `V_HIS_ANTICIPATE` | `AddObjectKeyIntoListkey(Anticipate)` |
| `SUPPLY_PERIOD_STR` | Kỳ cung ứng "MM/yyyy" |
| `SUBMIT_TIME_STR`, `PHARMACY_CONFIRM_TIME_STR`, `SUPPLY_APPROVE_TIME_STR` | Giờ gửi, giờ khoa dược xác nhận, giờ duyệt |
| `SUPPLY_APPROVE_DATE_SEPARATE_STR` | "Ngày dd tháng MM năm yyyy" theo giờ duyệt |
| `SUM_TOTAL_PRICE`, `SUM_VAT_PRICE`, `SUM_TOTAL_PRICE_WITH_VAT`, `SUM_TOTAL_PRICE_WITH_VAT_TEXT` | Tổng cả phiếu, bằng chữ làm tròn đồng |
| `LINE_COUNT`, `SUPPLIER_COUNT` | Số dòng, số nhà cung cấp |
| Bảng `Suppliers` | Mỗi nhà cung cấp một nhóm: `STT`, `SUPPLIER_CODE`, `SUPPLIER_NAME`, `LINE_COUNT`, `SUM_TOTAL_PRICE`, `SUM_VAT_PRICE`, `SUM_TOTAL_PRICE_WITH_VAT` |
| Bảng `Lines` | Quan hệ `Suppliers` → `Lines` theo `SUPPLIER_KEY` |

Thứ tự: nhà cung cấp theo tên, dòng chưa chọn nhà cung cấp gom cuối với tên "(Chưa chọn nhà cung cấp)"; trong nhóm thuốc trước vật tư, rồi theo tên; `STT` đánh lại từ 1 trong từng nhóm. Nhật ký in: `ANTICIPATE_CODE: <mã>`.

## 4. Mẫu Và Cấu Hình

- Mẫu: `x64\Tmp\Mps\Mps000529\Mps000529_PhieuDuTruCungUng__A4L_01.xlsx` (có trong histest Inventec, commit 441b2a6da).
- Cần 1 dòng SAR_PRINT_TYPE mã `Mps000529` (tên "Phiếu dự trù cung ứng"), đăng nhập lại HIS sau khi thêm.

## 5. Build & Deploy

- Build PDO trước, rồi processor (ProjectReference PDO). Plugin `SupplyAnticipateCreate` tham chiếu `MPS.Processor.Mps000529.PDO.dll` theo tên (`lib\MPSv2\MPS.PDO` hoặc `x64\ReferencedAssemblies`).
- Deploy: processor → `x64\Plugins\MpsProcessor\MPS.Processor.Mps000529.dll`; PDO → `x64\ReferencedAssemblies\MPS.Processor.Mps000529.PDO.dll`; mẫu như mục 4.

## 6. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 28/11/2026 | huannh | Tạo mới (việc 39336). Đưa vào mã nguồn từ DLL Inventec dịch ngược. |

## 7. Test Cases

- [ ] Phiếu đã duyệt có nhiều nhà cung cấp: mỗi nhà cung cấp một nhóm, tổng nhóm và tổng phiếu đúng
- [ ] Dòng chưa chọn nhà cung cấp: nằm nhóm cuối "(Chưa chọn nhà cung cấp)"
- [ ] Phiếu chưa duyệt: không thấy nút In phiếu
