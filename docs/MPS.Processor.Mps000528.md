# MPS000528 — Đơn Đặt Hàng — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Processor | `MPS.Processor.Mps000528` (+ `MPS.Processor.Mps000528.PDO`) |
| Mẫu in | Đơn đặt hàng gửi nhà cung cấp (A4 dọc) |
| Engine | Excel FlexCel (`Inventec.Common.FlexCellExport`) |
| Gọi từ | `HIS.Desktop.Plugins.SupplyOrderList`: nút "In đơn" (xem trước, in) và khi gửi thư có tích "Đính kèm đơn đặt hàng" (sinh xlsx trong bộ nhớ, chuyển PDF `DonDatHang_<mã đơn>.pdf`) |
| Nguồn mã | Đồng bộ từ DLL Inventec (việc 39336 cung ứng hàng hóa), mã dịch ngược |

## 2. Dữ Liệu Đầu Vào (PDO)

`Mps000528PDO(V_HIS_SUPPLY_ORDER supplyOrder, List<Mps000528DetailADO> details)`.

`Mps000528DetailADO`: `IS_MATERIAL`, `KIND_NAME` (Thuốc / Vật tư), `TYPE_CODE`, `TYPE_NAME`, `SERVICE_UNIT_NAME`, `CONCENTRA`, `PACKING_TYPE_NAME`, `AMOUNT`, `IMP_UNIT_NAME`, `IMP_UNIT_AMOUNT`, `IMP_PRICE`, `IMP_VAT_RATIO`. Thuộc tính tính sẵn: `PACKING` (quy cách đóng gói, trống thì hàm lượng), `AMOUNT_DISPLAY` ("SL đơn vị nhập (SL đơn vị cơ sở)" khi có đơn vị nhập), `VAT_PERCENT`, `TOTAL_PRICE` = SL × giá nhập, `VAT_PRICE`, `TOTAL_PRICE_WITH_VAT`.

## 3. Key / Bảng Đổ Vào Template

| Key | Nguồn |
|-----|-------|
| Cột của `V_HIS_SUPPLY_ORDER` (`SUPPLY_ORDER_CODE`, `SUPPLIER_NAME`, `MEDI_STOCK_NAME`...) | `AddObjectKeyIntoListkey(SupplyOrder)` |
| `ORDER_TIME_STR` | Giờ đặt hàng dạng chuỗi |
| `ORDER_DATE_SEPARATE_STR` | "Ngày dd tháng MM năm yyyy" theo `ORDER_TIME` |
| `SUM_TOTAL_PRICE`, `SUM_VAT_PRICE`, `SUM_TOTAL_PRICE_WITH_VAT` | Tổng các dòng |
| `SUM_TOTAL_PRICE_WITH_VAT_TEXT` | Tổng sau VAT bằng chữ (làm tròn đồng) |
| `LINE_COUNT` | Số dòng |
| Bảng `Details` | Các dòng, thuốc trước vật tư, rồi theo tên; `STT` đánh lại từ 1 |

Nhật ký in: `SUPPLY_ORDER_CODE: <mã>`.

## 4. Mẫu Và Cấu Hình

- Mẫu: `x64\Tmp\Mps\Mps000528\Mps000528_DonDatHang__A4P_01.xlsx` (có trong histest Inventec, commit a7b6cd028).
- Cần 1 dòng SAR_PRINT_TYPE mã `Mps000528` (tên "Đơn đặt hàng"), đăng nhập lại HIS sau khi thêm. Thiếu dòng này hoặc thiếu mẫu thì nút In không ra gì, còn gửi thư hỏi "Vẫn gửi thư không kèm tệp?".

## 5. Build & Deploy

- Build PDO trước, rồi processor (ProjectReference PDO). Plugin `SupplyOrderList` tham chiếu `MPS.Processor.Mps000528.PDO.dll` theo tên (`lib\MPSv2\MPS.PDO` hoặc `x64\ReferencedAssemblies`).
- Deploy: processor → `x64\Plugins\MpsProcessor\MPS.Processor.Mps000528.dll`; PDO → `x64\ReferencedAssemblies\MPS.Processor.Mps000528.PDO.dll`; mẫu như mục 4.

## 6. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 28/11/2026 | huannh | Tạo mới (việc 39336). Đưa vào mã nguồn từ DLL Inventec dịch ngược. |

## 7. Test Cases

- [ ] In đơn có cả thuốc và vật tư: thuốc trước, vật tư sau; tổng tiền, VAT, bằng chữ đúng
- [ ] Dòng có đơn vị nhập: cột số lượng hiện "x đơn vị nhập (y đơn vị cơ sở)"
- [ ] Gửi thư có tích đính kèm: thư nhận được tệp `DonDatHang_<mã>.pdf`
