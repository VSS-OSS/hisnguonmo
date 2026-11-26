# Thu viện phí (Transaction) — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.Transaction |
| Loại | UC (`UCTransaction` kế thừa `UserControlBase`) |
| Mục đích | Màn Thu viện phí: tìm hồ sơ điều trị, xem cây chi phí theo đối tượng thanh toán và loại dịch vụ, tạm ứng, hoàn ứng, thanh toán, thu trực tiếp, tạm khóa và in biên lai, bảng kê |
| Người tạo | Inventec (mã nguồn gốc) |
| Ngày tạo | — (có trước khi chuyển sang GitLab HKPRO) |
| Trạng thái | Bảo trì |

Entry point: `TransactionProcessor` → `TransactionFactory` → `TransactionBehavior` → `UCTransaction`.

Lớp `UCTransaction` được tách partial theo quy ước UC (`___`/`__`):

| Tệp | Nội dung |
|---|---|
| `UCTransaction.cs` | Khởi tạo, khai báo cột cây chi phí, các delegate của cây |
| `UCTransaction__Plus__Control.cs` | Nạp dữ liệu, gọi API, in ấn |
| `UCTransaction__Plus__Button.cs` | Xử lý nút lệnh |
| `UCTransaction__Plus__SereServTree.cs` | Thao tác trên cây chi phí |
| `UCTransaction__Plus__HeinCardNumber.cs` | Thẻ BHYT |
| `UCTransaction__CallPatient.cs` | Gọi số, cổng tiếp đón |
| `UCTransaction___PayBeforeFinish.cs` | Thanh toán trước khi kết thúc điều trị |

## 2. Quy Trình Nghiệp Vụ

### Luồng chính

1. Thu ngân nhập mã hồ sơ, mã bệnh nhân hoặc chọn từ danh sách bên trái.
2. Hệ thống nạp chi phí của hồ sơ (`Reload` trong `UCTransaction__Plus__Control.cs`) rồi gán `DataSource` cho UC cây chi phí.
3. Cây chi phí dựng theo hai tầng nhóm:
   - Nút gốc **Hao phí** (`LayoutSereServExpend`) → loại dịch vụ → từng dòng dịch vụ.
   - Nút gốc theo **đối tượng thanh toán** (`PATIENT_TYPE_ID`: BHYT, Thu phí…) → **loại dịch vụ** (`TDL_SERVICE_TYPE_ID`: Thuốc, Xét nghiệm, Máu…) → từng dòng dịch vụ.
4. Thu ngân tạm ứng, hoàn ứng, thanh toán (F6), thu trực tiếp (F7) hoặc tạm khóa; sau mỗi thao tác danh sách được nạp lại.
5. In biên lai, bảng kê theo mẫu MPS tương ứng.

### Điều kiện nghiệp vụ

- Dòng lá (`IsLeaf = true`) là dịch vụ thật; dòng nhóm chỉ là tiêu đề cộng gộp, không phải một `HIS_SERE_SERV`.
- Thứ tự dòng trong cây do UC sắp: `OrderBy(PARENT_ID__IN_SETY).ThenByDescending(TDL_SERVICE_CODE)`.
- Ô tìm kiếm của cây: khi từ khóa chỉ trùng tên một dòng dịch vụ (không trùng tên nhóm), UC đưa dòng đó lên gốc mà không kèm nút cha.

### Cột STT trong nhóm (việc 61617)

- Cột **STT** là cột hiển thị đầu tiên (`VisibleIndex = 0`), kiểu unbound (`UnboundColumnType.Integer`), tên trường `STT_IN_GROUP` — không trùng thuộc tính nào của `SereServADO`.
- Giá trị tính trong `sereServTree_CustomUnboundColumnData`: chỉ dòng lá mới có số, bằng `e.Node.ParentNode.Nodes.IndexOf(e.Node) + 1`. Dòng nhóm và dòng lá nổi lên gốc (trường hợp tìm kiếm ở trên) để trống.
- Vì số lấy theo vị trí nút đang hiển thị nên tự đánh lại từ 1 ở mỗi nhóm và tự cập nhật khi nạp lại hồ sơ, sau thanh toán, chuyển hồ sơ hay gõ ô tìm kiếm — không lưu trạng thái riêng.
- DevExpress 15.2 không có `TreeHierarchyColumn`: nút mở/thu nhóm và phần thụt lề cây luôn nằm ở cột hiển thị đầu tiên, nên nay nằm trong cột STT. Độ rộng cột đặt 140: đã thử 90 thì số từ 10 trở đi bị cắt thành `..` vì phần thụt lề 3 tầng cộng icon trạng thái đã chiếm gần hết ô.
- STT chỉ để hiển thị và kiểm đếm: không lưu xuống CSDL, không in, không ảnh hưởng số tiền.

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| V_HIS_TREATMENT_FEE | View | Hồ sơ điều trị kèm số liệu viện phí |
| V_HIS_SERE_SERV_5 | View | Dịch vụ đã thực hiện — nguồn dựng cây chi phí |
| HIS_SERE_SERV_BILL | Table | Dòng dịch vụ đã lên biên lai |
| V_HIS_PATIENT_TYPE_ALTER | View | Đối tượng thanh toán, thẻ BHYT áp dụng |
| V_HIS_TRANSACTION | View | Giao dịch tạm ứng, thanh toán, hoàn ứng |
| V_HIS_CASHIER_ROOM | View | Phòng thu ngân của người đăng nhập |
| HIS_TREATMENT_TYPE, HIS_DEPARTMENT, HIS_PATIENT_TYPE, HIS_TREATMENT_RESULT | Table | Bộ lọc và hiển thị |

`SereServADO` (của UC `HIS.UC.SereServTree`) là lớp trung gian bọc `V_HIS_SERE_SERV_5`, bổ sung `CONCRETE_ID__IN_SETY`, `PARENT_ID__IN_SETY`, `IsLeaf`, `IsFather`, `IsExpend`.

## 4. UI Layout

### Sơ đồ giao diện

```
+---------------------------+--------------------------------------------------+
| Tìm hồ sơ, danh sách BN   | Thông tin bệnh nhân, đối tượng, thẻ BHYT         |
|                           +--------------------------------------------------+
|                           | Cây chi phí (HIS.UC.SereServTree)                |
|                           | STT | Tên dịch vụ | SL | Đơn giá | ... | Mã YC   |
|                           |  -- | BHYT        |    |         |     |         |
|                           |  -- |   Xét nghiệm|    |         |     |         |
|                           |   1 |     CTM     |  1 |  50.000 |     |         |
|                           |   2 |     Đường   |  1 |  30.000 |     |         |
|                           +--------------------------------------------------+
|                           | Tổng tiền (HIS.UC.TotalPriceInfo)                |
|                           +--------------------------------------------------+
|                           | [Tạm ứng][Hoàn ứng][Thanh toán F6][Thu TT F7]... |
+---------------------------+--------------------------------------------------+
```

### Thứ tự cột cây chi phí (sau việc 61617)

| VisibleIndex | Cột | FieldName |
|---|---|---|
| 0 | STT | `STT_IN_GROUP` (unbound) |
| 1 | Tên dịch vụ | `TDL_SERVICE_NAME` |
| 2 | Số lượng | `AMOUNT_PLUS` |
| 3 | Đơn giá | `VIR_PRICE_DISPLAY` (unbound) |
| 4 | Thành tiền | `VIR_TOTAL_PRICE_DISPLAY` (unbound) |
| 5 | Bảo hiểm chi trả | `VIR_TOTAL_HEIN_PRICE_DISPLAY` (unbound) |
| 6 | Bệnh nhân trả | `VIR_TOTAL_PATIENT_PRICE_DISPLAY` (unbound) |
| 7 | VAT (%) | `VAT` |
| 8 | Mã dịch vụ | `TDL_SERVICE_CODE` |
| 9 | Chiết khấu | `DISCOUNT_DISPLAY` (unbound) |
| 10 | Hao phí | `IsExpend` |
| 11 | Mã yêu cầu | `TDL_SERVICE_REQ_CODE` |

### UC sử dụng

| UC | Panel | Mục đích |
|----|-------|----------|
| HIS.UC.SereServTree | `panelControlTreeSereServ` | Cây chi phí theo nhóm |
| HIS.UC.TotalPriceInfo | panel tổng tiền | Hiển thị tổng chi phí, đã thu, còn phải thu |

## 5. API Endpoints

| Action | URI | Consumer | Filter |
|--------|-----|----------|--------|
| Lấy chi phí hồ sơ | `HisRequestUriStore.HIS_TREATMENT_GETFEEVIEW` | MosConsumer | `HisTreatmentFeeViewFilter` |
| Đối tượng thanh toán áp dụng | `HisRequestUriStore.HIS_PATIENT_TYPE_ALTER_GET_APPLIED` | MosConsumer | — |
| Phòng thu ngân | — | MosConsumer | `HisCashierRoomFilter` |
| Tạm ứng dịch vụ | — | MosConsumer | `HisSereServDepositFilter` |
| Hoàn ứng | — | MosConsumer | `HisSeseDepoRepayFilter` |
| Gọi số, cổng tiếp đón | — | MosConsumer | `HisRegisterGateFilter`, `HisRegisterReqFilter` |

Việc 61617 **không thêm, không đổi** lời gọi API nào.

## 6. Dependencies

### Inter-Plugin

| Plugin đích | Khi nào mở | Args truyền |
|-------------|-----------|-------------|
| HIS.Desktop.Plugins.TransactionBill | Lập biên lai thanh toán | Hồ sơ và danh sách dịch vụ đã chọn |
| HIS.Desktop.Plugins.TransactionBillTwoInOne | Thanh toán 2 sổ | Hồ sơ và danh sách dịch vụ đã chọn |

### UC dùng chung — lưu ý khi sửa

`HIS.UC.SereServTree` đang được 18 project dùng chung: `AdjustmentTransaction`, `ApprovalExamSpecialist`, `CreateTransReqQR`, `DepositService`, `DepositServiceKiosk`, `ExportXml`, `ExportXmlQD130`, `ExportXmlQD4210`, `ExpXml4210ObOtherBHYT`, `InsuranceExpertise`, `MaterialTypeCreate`, `MedicineTypeCreate`, `Transaction`, `TransactionBillDetail`, `TransactionBillKiosk`, `TransactionDebt`, `TransactionDebtCollect`, `TransactionDepositDetail` và `UC/HIS.UC.PlusInfo`. Mọi thay đổi về cột của màn Thu viện phí phải làm trong plugin này, **không sửa UC**, để 17 màn còn lại giữ nguyên.

## 7. Print

| Loại in | PrintTypeCode | Library/MPS | Ghi chú |
|---------|--------------|-------------|---------|
| Biên lai, bảng kê | Mps000111, Mps000173, Mps000361, Mps000383, Mps000479 | MPS Processor tương ứng | Cột STT của lưới không đi vào mẫu in |

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 25/11/2026 | phuongbh | Tạo tài liệu module. Việc 61617: thêm cột STT (unbound, `STT_IN_GROUP`) ở vị trí đầu cây chi phí, đánh số 1..n theo từng nhóm, dời `VisibleIndex` 10 cột cũ lên 1; thêm khóa ngôn ngữ `IVT_LANGUAGE_KEY__UC_TRANSACTION__TREE_SERE_SERV__COLUMN_STT` cho vi/en/my |

## 9. Test Cases

### Cột STT (việc 61617)

- [ ] Cột STT là cột đầu tiên bên trái; nút mở/thu nhóm vẫn bấm được, số không bị che.
- [ ] Hồ sơ nhiều nhóm (BHYT: Máu 1 dòng, Xét nghiệm 10 dòng; Hao phí 1 dòng): mỗi nhóm đánh 1..n, sang nhóm khác đánh lại từ 1.
- [ ] Dòng nhóm (BHYT, Thu phí, Máu, Xét nghiệm, Hao phí) không có số.
- [ ] Cùng loại dịch vụ ở hai đối tượng (Xét nghiệm BHYT và Xét nghiệm Thu phí): hai nhóm đánh số riêng.
- [ ] Thanh toán xong, tìm lại hồ sơ, chuyển hồ sơ khác: STT đánh lại đúng theo danh sách mới.
- [ ] Gõ tên nhóm vào ô tìm kiếm của cây: nhóm hiện ra đánh số 1..n; xóa ô tìm kiếm thì số trở lại như ban đầu.
- [ ] Gõ trùng tên một dòng dịch vụ (không trùng tên nhóm): dòng nổi lên gốc, cột STT để trống, không lỗi.
- [ ] Đổi ngôn ngữ sang English: tiêu đề cột hiện "No.".

### Không được ảnh hưởng

- [ ] Tổng tiền, chọn dòng, tích hao phí, chuột phải trên cây hoạt động như trước.
- [ ] Tạm ứng, hoàn ứng, thanh toán F6, thu trực tiếp F7 cho kết quả như trước.
- [ ] Biên lai, bảng kê in ra không đổi.
- [ ] Màn khác dùng chung cây chi phí (Chi tiết thanh toán `TransactionBillDetail`, Tạm ứng dịch vụ `DepositService`, duyệt BHYT `InsuranceExpertise`): không có cột STT, không đổi gì.
