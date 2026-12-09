# Duyệt khóa viện phí (TreatmentLockFee) — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.TreatmentLockFee |
| Loại | Form (`frmTreatmentLockFee`) |
| Mục đích | Duyệt khóa viện phí cho một hồ sơ điều trị. Mở từ nút Khóa viện phí (Ctrl L) ở màn Thu viện phí. Sau khi khóa có thể tự in đơn thuốc phòng khám và phiếu số thứ tự phát thuốc. |
| Người tạo | INVENTEC |
| Ngày tạo | — |
| Trạng thái | Bảo trì |

## 2. Quy Trình Nghiệp Vụ

### Luồng chính
1. Mở form với `TREATMENT_ID` → nạp `HIS_TREATMENT`; nút Lưu chỉ bật khi hồ sơ đang hoạt động (`IS_ACTIVE = 1`).
2. Chọn thời gian khóa (ô chỉ sửa được khi cấu hình `HisTreatmentFeeLockTimeCFG.IsEnableControlFeeLockTime` bật).
3. Bấm **Lưu (Ctrl S)**:
   - Lấy `V_HIS_TREATMENT_FEE`, tính số tiền bệnh nhân còn phải nộp (`totalReceiveMore`). Thiếu hoặc thừa viện phí → hỏi xác nhận trước khi khóa.
   - Gọi `api/HisTreatment/Lock` (chỉ khi hồ sơ chưa khóa).
   - Khóa thành công: ô ":In đơn PK" tích → in đơn thuốc phòng khám (`Mps000234`); ô ":In đơn THPK" tích và đủ điều kiện → in phiếu số thứ tự phát thuốc (`Mps000479`).
   - Báo kết quả, đóng form.

### Điều kiện nghiệp vụ
- **In đơn THPK (#56293)** — in khi đủ cả năm điều kiện, thiếu một điều kiện thì không in và không báo:
  1. Ô ":In đơn THPK" đang tích.
  2. `api/HisTreatment/Lock` thành công.
  3. Hồ sơ đã kết thúc điều trị (`IS_PAUSE = 1`).
  4. Bệnh nhân không còn thiếu viện phí: `totalReceiveMore <= MinRound`. Không lấy được số liệu viện phí thì coi như không đủ điều kiện.
  5. Hồ sơ có phiếu tổng hợp phòng khám (`HIS_EXP_MEST`, `EXP_MEST_TYPE_ID = ID__THPK`).
- Mỗi phiếu tổng hợp in một bản `Mps000479`. Hai ô cùng tích thì in đơn phòng khám trước, phiếu số thứ tự phát thuốc sau.
- In lỗi chỉ ghi log; việc khóa viện phí vẫn báo thành công.

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| HIS_TREATMENT | Table | Hồ sơ điều trị (`IS_ACTIVE`, `IS_LOCK_FEE`, `IS_PAUSE`) |
| V_HIS_TREATMENT_FEE | View | Số liệu viện phí để tính số tiền còn thiếu/thừa |
| HIS_SERVICE_REQ, HIS_SERVICE_REQ_METY, HIS_SERVICE_REQ_MATY | Table | Đơn thuốc phòng khám (in Mps000234) |
| HIS_EXP_MEST | Table | Phiếu xuất của đơn; phiếu tổng hợp phòng khám (`ID__THPK`) để in Mps000479 |
| HIS_EXP_MEST_MEDICINE, HIS_EXP_MEST_MATERIAL | Table | Chi tiết đơn phòng khám |

## 4. UI Layout

### Sơ đồ giao diện
```
+------------------------------------------+
| Thời gian khóa: [dd/MM/yyyy HH:mm:ss  v] |
| :In đơn PK [ ]      [   Lưu (Ctrl S)   ] |
| :In đơn THPK [ ]                         |
+------------------------------------------+
```

### Điều khiển
| Điều khiển | Mục đích |
|------------|----------|
| `dtFeeLockTime` | Thời gian khóa viện phí |
| `chkPrintPrescription` | Tự in đơn thuốc phòng khám; nhớ theo máy (ControlState) |
| `chkPrintTHPK` | Tự in phiếu số thứ tự phát thuốc (đơn tổng hợp phòng khám); nhớ theo máy (ControlState); mặc định không tích |
| `btnSave` / `bbtnRCSave` | Lưu (Ctrl S) |

Chữ hiển thị và chú thích nạp trong `LoadKeyFrmLanguage()` từ `Resources/Lang.vi.resx`, `Lang.en.resx`, `Lang.my.resx`.

## 5. API Endpoints

| Action | URI | Consumer |
|--------|-----|----------|
| Lấy hồ sơ | HisRequestUriStore.HIS_TREATMENT_GET | MosConsumer |
| Lấy viện phí | api/HisTreatment/GetFeeView | MosConsumer |
| Khóa viện phí | api/HisTreatment/Lock | MosConsumer |
| Đơn phòng khám | api/HisServiceReq/Get, HisServiceReqMety/Get, HisServiceReqMaty/Get, HisExpMestMedicine/Get, HisExpMestMaterial/Get | MosConsumer |
| Phiếu xuất / phiếu tổng hợp | api/HisExpMest/Get | MosConsumer |

## 6. Dependencies

### Library Plugins
| Library | Mục đích |
|---------|----------|
| HIS.Desktop.Plugins.Library.PrintPrescription | In đơn thuốc phòng khám (Mps000234) |
| HIS.Desktop.Plugins.Library.EmrGenerate | Tạo `EmrInputADO` cho bản in Mps000479 |
| HIS.Desktop.Library.CacheClient | Lưu trạng thái ô tích (ControlState) |

### Inter-Plugin
| Plugin | Ghi chú |
|--------|---------|
| HIS.Desktop.Plugins.Transaction | Màn gọi (nút Khóa viện phí). Menu chuột phải "In đơn tổng hợp phòng khám" ở đây giữ nguyên |
| HIS.Desktop.Plugins.TransactionBillTwoInOne | Ô "In đơn THPK" ở màn Thanh toán hai sổ — cách in Mps000479 được làm theo |

## 7. Print

| Loại in | PrintTypeCode | Library/MPS | Ghi chú |
|---------|--------------|-------------|---------|
| Đơn thuốc phòng khám | Mps000234 | PrintPrescription | Khi tích ":In đơn PK" |
| Phiếu số thứ tự phát thuốc | Mps000479 | `Mps000479PDO(HIS_EXP_MEST)` | Khi tích ":In đơn THPK" và đủ điều kiện; `CheDoInChoCacChucNangTrongPhanMem = 2` in thẳng, khác thì xem trước; máy in theo `GlobalVariables.dicPrinter` |

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 01/12/2026 | Lê Nguyễn Xuân Huy (#56293) | Tạo tài liệu. Thêm ô tích ":In đơn THPK" (`chkPrintTHPK`) dưới ô ":In đơn PK", nhớ theo máy bằng ControlState. Khóa viện phí thành công, hồ sơ đã kết thúc điều trị, không còn thiếu viện phí và có phiếu tổng hợp phòng khám thì tự in phiếu số thứ tự phát thuốc (`Mps000479`), làm theo màn Thanh toán hai sổ. Form cao thêm một hàng. Thêm tham chiếu `MPS`, `MPS.Processor.Mps000479.PDO`, `Inventec.Common.RichEditor`, `Inventec.Common.SignLibrary`, `HIS.Desktop.Plugins.Library.EmrGenerate`; đa ngôn ngữ vi/en/my. |

## 9. Test Cases

### Khóa viện phí
- [ ] Hồ sơ đang hoạt động → nút Lưu bật; khóa thành công → báo thành công, đóng form.
- [ ] Bệnh nhân còn thiếu/thừa viện phí → hỏi xác nhận; chọn Không → không khóa.

### In đơn THPK (#56293)
- [ ] Form có ô ":In đơn THPK" dưới ":In đơn PK", không che chữ; đổi ngôn ngữ thì chữ đổi theo.
- [ ] Tích / bỏ tích, đóng mở lại form (kể cả đăng nhập lại) → trạng thái được nhớ.
- [ ] BHYT đã kết thúc điều trị, có đơn kho, cần nộp thêm = 0, ô tích → khóa thành công và in phiếu số thứ tự phát thuốc, trùng bản in từ menu chuột phải.
- [ ] Phiếu tổng hợp ở hai kho → in đủ hai phiếu.
- [ ] Ô không tích → khóa, không in.
- [ ] Không có phiếu tổng hợp → khóa, không in, không thông báo thêm.
- [ ] Còn thiếu viện phí, chọn vẫn khóa → khóa, không in.
- [ ] Chưa kết thúc điều trị → khóa, không in.
- [ ] Tích cả hai ô → in đơn phòng khám trước, phiếu số thứ tự sau.
- [ ] Chế độ in thẳng → ra máy in gán cho Mps000479; chế độ khác → mở xem trước.
