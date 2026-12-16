# HIS.Desktop.Plugins.BidDetail — Chi tiết thầu

## 1. Tổng Quan

Màn xem chi tiết một gói thầu: danh sách thuốc, vật tư, máu thuộc gói thầu đó.

| Mục | Giá trị |
|---|---|
| ModuleLink | `HIS.Desktop.Plugins.BidDetail` |
| Loại | Form (`FormBidDetail`, kế thừa `FormBase`) |
| Mở từ | `HIS.Desktop.Plugins.HisBidList` (Danh mục thầu), cột "Xem chi tiết" — `PluginInstanceBehavior.ShowModule` |
| Người dùng | Phòng Vật tư thiết bị, Dược, Kế hoạch |

Form có ba lưới, mỗi lưới một thẻ: **Thuốc** (`gridViewMedicine`), **Vật tư** (`gridViewMaterial`), **Máu** (`gridViewBlood`). Ngoài xem, màn còn cho khóa/mở khóa dòng và điều tiết số lượng.

## 2. Quy Trình Nghiệp Vụ

1. Người dùng mở Danh mục thầu, chọn một gói, bấm "Xem chi tiết".
2. Form nhận `BID_ID` qua args, gọi ba API lấy dữ liệu theo gói thầu.
3. Mỗi lưới hiển thị dữ liệu của loại tương ứng; cột tính (STT, thời gian, số lượng còn lại…) tính trong `CustomUnboundColumnData` của từng lưới.
4. Người dùng có thể khóa/mở khóa một dòng (`ChangeLock`) hoặc nhập số điều tiết.

Lưới Vật tư cho biết mỗi dòng thầu đã mua bao nhiêu và còn được mua bao nhiêu:

| Cột | Nguồn |
|---|---|
| Số lượng | `AMOUNT` — số lượng trúng thầu |
| Số lượng đã mua sắm | `IN_AMOUNT` — tổng số lượng các lô đã nhập kho theo gói thầu đó, tính theo cặp (gói thầu, loại vật tư). **Không trừ phiếu trả nhà cung cấp** |
| Số lượng còn lại có thể mua sắm | `AMOUNT − (IN_AMOUNT ?? 0)`, tính trong `gridViewMaterial_CustomUnboundColumnData` |

Cùng cách tính với số "đã nhập" theo thầu ở màn dự trù (`MediAnticipateSummaryProcessor`). Hai dòng thầu cùng loại vật tư trong một gói sẽ có cùng `IN_AMOUNT`.

## 3. EFMODEL Sử Dụng

| Entity | Dùng để |
|---|---|
| `V_HIS_BID_MEDICINE_TYPE` | Dữ liệu lưới Thuốc |
| `V_HIS_BID_MATERIAL_TYPE` | Dữ liệu lưới Vật tư |
| `V_HIS_BID_BLOOD_TYPE` | Dữ liệu lưới Máu |
| `HIS_BID_MEDICINE_TYPE`, `HIS_BID_MATERIAL_TYPE` | Khóa/mở khóa dòng |

### Các trường của thầu VTYT hiện trên lưới Vật tư

| Cột | Trường | Ghi chú |
|---|---|---|
| Ngày ban hành QĐ | `BID_DECISION_DATE` | Số `yyyyMMddHHmmss`, hiện `dd/MM/yyyy` |
| Mã hiệu sản phẩm trúng thầu | `WINNING_PRODUCT_CODE` | |
| Tên thương mại sản phẩm trúng thầu theo QĐ trúng thầu | `WINNING_COMMERCIAL_NAME` | |
| Số hợp đồng | `CONTRACT_NUMBER` | |
| Ngày hợp đồng | `CONTRACT_DATE` | Số, hiện `dd/MM/yyyy` |
| Hiệu lực hợp đồng từ / đến | `VALID_FROM_TIME`, `VALID_TO_TIME` | Số, hiện `dd/MM/yyyy` |
| DVKT | `TECHNICAL_SERVICE_CODE` | Tên cột giữ nguyên như file của phòng VTTTB |
| Tính năng kỹ thuật | `TECHNICAL_FEATURE` | |
| Quyết định phê duyệt kết quả trúng thầu | `BID_NUMBER` | Trước đây tên "Số thầu", đang ẩn |
| Số lưu hành | `REGISTER_NUMBER` | Trước đây tên "Số đăng ký", đang ẩn và thiếu `FieldName` |

Bảy trường đầu do việc TN-256 thêm vào `HIS_BID_MATERIAL_TYPE` và `V_HIS_BID_MATERIAL_TYPE` (script `database/HIS_RS/0618.0/109.sql`).

## 4. UI Layout

`FormBidDetail` — `XtraTabControl` ba thẻ, mỗi thẻ một `GridControl`.

Thứ tự cột lưới Vật tư (`VisibleIndex`):

| # | Cột | # | Cột |
|---|---|---|---|
| 1 | STT | 20 | Nước sản xuất |
| 3–6 | Mã, Tên vật tư, hoạt chất, hàm lượng | 21 | Quyết định phê duyệt kết quả trúng thầu |
| 7 | Số lượng | 22 | Số lưu hành |
| 8 | Số lượng đã mua sắm | 23 | Ngày ban hành QĐ |
| 9 | Số lượng còn lại có thể mua sắm | 24–25 | Mã hiệu, Tên thương mại sản phẩm trúng thầu |
| 10–15 | Giá nhập, VAT, Điều tiết, Thông tin thầu, Đơn vị, STT thầu | 26–27 | Số hợp đồng, Ngày hợp đồng |
| 16–19 | Gói thầu, Nhóm thầu, Nhà cung cấp, Hãng sản xuất | 28–29 | Hiệu lực hợp đồng từ / đến |
| | | 30–31 | DVKT, Tính năng kỹ thuật |
| | | 32–33 | Thời gian tạo, Thời gian sửa |

Ba cột số lượng căn phải, định dạng `#,##0.00`. Hai cột ngày hợp đồng và hiệu lực là cột tính, đổi số sang chuỗi bằng `Inventec.Common.DateTime.Convert.TimeNumberToDateString`.

### Tiêu đề cột — hai nguồn, nguồn sau ghi đè

`SetCaptionByLanguageKey` đặt tiêu đề ở **hai đoạn**:

1. Theo từng lưới, khóa `FormBidDetail.<tên cột>.Caption` trong `Resources/Lang.vi.resx`, `Lang.en.resx`.
2. Đoạn sau, khóa `IVT_LANGUAGE_KEY__FORM_BID_DETAIL__...` dùng **chung cho cả ba lưới**: `GvBlood_X.Caption = GvMaterial_X.Caption = GvMedicine_X.Caption = ...`

Đoạn 2 chạy sau nên **ghi đè** đoạn 1. Muốn đổi tên một cột chỉ ở một lưới thì phải gỡ lưới đó ra khỏi dãy gán của đoạn 2, nếu không sẽ đổi tên cả ba lưới.

## 5. API Endpoints

| API | Dùng để |
|---|---|
| `HIS_BID_MEDICINE_TYPE_GETVIEW` | Lấy thuốc của gói thầu |
| `HIS_BID_MATERIAL_TYPE_GETVIEW` | Lấy vật tư của gói thầu |
| `HIS_BID_BLOOD_TYPE_GETVIEW` | Lấy máu của gói thầu |
| `api/HisBidMedicineType/ChangeLock` | Khóa/mở khóa dòng thuốc |
| `api/HisBidMaterialType/ChangeLock` | Khóa/mở khóa dòng vật tư |

Tất cả qua `BackendAdapter` + `ApiConsumers.MosConsumer`.

## 6. Dependencies

| Thành phần | Dùng để |
|---|---|
| `MOS.EFMODEL` | Entity của thầu |
| `HIS.Desktop.ApiConsumer` | Gọi API |
| `HIS.Desktop.Controls.Session` | Xử lý mất token |
| `HIS.Desktop.Library.CacheClient` | `ControlStateWorker` nhớ trạng thái |
| `Inventec.Common.DateTime.Convert` | Đổi số thời gian sang chuỗi |
| DevExpress 15.2.9 | `GridControl`, `XtraTabControl` |

Mở từ `HIS.Desktop.Plugins.HisBidList`; dữ liệu do `HIS.Desktop.Plugins.HisImportBid` nhập vào.

## 7. Print

Không có chức năng in.

## 8. Changelog

### Nâng cấp cho việc TN-257

Chỉ cần thay plugin `HIS.Desktop.Plugins.BidDetail.dll` trên máy trạm.

Nhưng để 7 cột của thầu VTYT có dữ liệu thì **phải nâng cấp TN-256 trước** (3 bước: DB, MOS, máy trạm — xem `HIS.Desktop.Plugins.HisImportBid.md`). Chưa nâng TN-256 thì 7 cột đó hiện trống, các cột còn lại vẫn chạy bình thường.

Dựng plugin này cần `MOS.EFMODEL.dll` đã có 7 trường mới (mã ở nhánh `release` của `backend/mos`, bản dựng sẵn ở `frontend/LIB/MOS`). Bản cũ sẽ báo lỗi biên dịch ở `gridViewMaterial_CustomUnboundColumnData`.

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 14/12/2026 | ls_hoangminhduc | TN-257 (BV Nguyễn Tri Phương): lưới Vật tư thêm "Số lượng đã mua sắm" (`IN_AMOUNT`), "Số lượng còn lại có thể mua sắm" (cột tính `AMOUNT − IN_AMOUNT`), "Hiệu lực hợp đồng từ/đến", và 7 cột của thầu VTYT theo TN-256. Đổi "Số thầu" thành "Quyết định phê duyệt kết quả trúng thầu", "Số đăng ký" thành "Số lưu hành" — gỡ `GvMaterial_GcBidNumber` khỏi dãy gán dùng chung để lưới Máu không bị đổi theo. Hai cột này trước đây bị ẩn, nay cho hiện; `GvMaterial_GcRegisterNumber` trước đây thiếu `FieldName` nên dù hiện cũng trống, đã bổ sung. Tạo tài liệu này. |

## 9. Test Cases

### Lưới Vật tư (TN-257)

- [ ] Mở Danh mục thầu → chọn một gói có vật tư → "Xem chi tiết" → thẻ Vật tư
- [ ] Có cột "Số lượng đã mua sắm" ngay sau "Số lượng", số căn phải
- [ ] "Số lượng còn lại có thể mua sắm" = Số lượng − Số lượng đã mua sắm
- [ ] Dòng chưa nhập lần nào: đã mua sắm trống, còn lại bằng Số lượng
- [ ] Số "đã mua sắm" khớp số "đã nhập" theo thầu ở màn dự trù
- [ ] Có cột "Hiệu lực hợp đồng từ", "Hiệu lực hợp đồng đến", hiện `dd/MM/yyyy`
- [ ] Cột trước tên "Số thầu" nay hiện "Quyết định phê duyệt kết quả trúng thầu", có dữ liệu
- [ ] Cột trước tên "Số đăng ký" nay hiện "Số lưu hành", có dữ liệu
- [ ] Sau khi nâng TN-256: gói thầu nhập từ file VTYT hiện đủ 7 cột, hai cột ngày đúng `dd/MM/yyyy`

### Không được đổi

- [ ] Thẻ Thuốc: số cột và tên cột y như trước, "Số thầu" vẫn là "Số thầu"
- [ ] Thẻ Máu: số cột và tên cột y như trước, "Số thầu" vẫn là "Số thầu"
- [ ] Khóa/mở khóa dòng và nhập điều tiết vẫn chạy
