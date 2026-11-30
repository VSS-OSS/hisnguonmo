# Duyệt Hồ Sơ BHYT — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.InsuranceExpertise |
| Loại | UC (UCInsuranceExpertise) |
| Mục đích | Giám định, duyệt hồ sơ BHYT; khóa/mở khóa BHYT; cấp và lưu số lưu trữ bảng kê; xuất XML. |
| Người tạo | (kế thừa codebase, việc 34466) |
| Trạng thái | Bảo trì |

## 2. Quy Trình Nghiệp Vụ

### Luồng chính
Lọc hồ sơ (thời gian khóa viện phí / ra viện / duyệt / lưu trữ, trạng thái) → lưới hồ sơ (`V_HIS_TREATMENT_1`) → chọn hồ sơ → xem dịch vụ BHYT, thẻ, duyệt → Duyệt / Khóa (Ctrl L) / Mở khóa (Ctrl O) / Lưu trữ (F5).

### Số lưu trữ bảng kê
Theo `MOS.HIS_TREATMENT.GENERATE_STORE_BORDEREAU_CODE_WHEN_LOCK_HEIN` và kiểu số `MOS.HIS_TREATMENT.STORE_BORDEREAU_CODE_OPTION` (1 = `XXXXX` theo ngày khóa BHYT và diện điều trị; 2, 3 dùng ô và nút riêng).

| Giá trị | Ô "Số LT" | Khi khóa BHYT | Nút Lưu trữ (F5) |
|---|---|---|---|
| 1 | Hiện, gợi ý số tiếp theo, bắt buộc khi khóa | Lưu số trong ô cùng lúc khóa | Bật khi đã khóa và chưa có số |
| 2 | Như 1 | Như 1; backend tự sinh số khi tự khóa sau duyệt (`AUTO_LOCK_AFTER_HEIN_APPROVAL`) | Như 1 |
| 3 (TK-160) | Hiện, gợi ý số tiếp theo, **không bắt buộc** | **Không lưu số** (kể cả tự khóa sau duyệt) | Bật khi hồ sơ đang khóa BHYT, **kể cả đã có số** (để sửa số) |
| Khác | Ẩn | Không dùng số | Ẩn |

Giá trị 3:
- Chọn hồ sơ chưa có số: ô gợi ý số tiếp theo (MAX + 1 cùng dãy ngày khóa và diện điều trị).
- Hồ sơ đã có số: ô hiện số đã lưu; sửa số rồi bấm Lưu trữ để ghi đè.
- Bấm Lưu trữ: kiểm ô trống, quá 5 ký tự (báo tại ô); backend báo nếu số đã dùng cho hồ sơ khác. Lưu lỗi thì giữ số người dùng đã nhập.
- Số gợi ý không giữ chỗ: hai người cùng được gợi ý một số, người lưu sau bị báo trùng.
- Backend không sửa: `HisHeinApprovalCreate` chỉ tự sinh khi = 2; `HisTreatmentLockHein` chỉ nhận số khi = 1, 2; `SetStoreBordereauCode` cho ghi đè và bỏ qua chính hồ sơ khi kiểm trùng.

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| V_HIS_TREATMENT_1 | View | Lưới hồ sơ (có `END_DEPARTMENT_NAME`, `STORE_BORDEREAU_*`) |
| V_HIS_SERE_SERV_5 | View | Dịch vụ BHYT của hồ sơ |
| HIS_PATIENT_TYPE_ALTER | Table | Thẻ BHYT |
| HIS_HEIN_APPROVAL | Table | Lần duyệt |

## 4. UI Layout

Bộ lọc (loại thời gian, từ/đến, trạng thái, mã điều trị) + lưới hồ sơ bên trái; thẻ, duyệt, cây dịch vụ bên phải; thanh dưới: Thời gian duyệt, Thời gian khóa, Số LT, Khóa, Mở khóa, Lưu trữ.

Lưới hồ sơ có cột "Khoa kết thúc" (`END_DEPARTMENT_NAME`, sau "Thời gian ra viện"; hồ sơ chưa kết thúc để trống).

## 5. API Endpoints

| Action | URI | Consumer |
|--------|-----|----------|
| Lưới hồ sơ | HIS_TREATMENT_GETVIEW_1 | MosConsumer |
| Khóa / mở khóa BHYT | HIS_TREATMENT_LOCK_HEIN / HIS_TREATMENT_UNLOCK_HEIN | MosConsumer |
| Số lưu trữ gợi ý | api/HisTreatment/GetNextStoreBordereauCode | MosConsumer |
| Lưu số lưu trữ | api/HisTreatment/SetStoreBordereauCode | MosConsumer |

## 6. Dependencies

Không thay đổi trong TK-160.

## 7. Print

Không thay đổi trong TK-160.

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 30/11/2026 | thongdq (Claude) | TK-160 (NTP): thêm cột "Khoa kết thúc"; thêm giá trị 3 cho `GENERATE_STORE_BORDEREAU_CODE_WHEN_LOCK_HEIN`: khóa không lưu số, ô Số LT gợi ý số và không bắt buộc, nút Lưu trữ bật cho hồ sơ đã khóa kể cả đã có số. Script DB `HIS_RS/0618.0/102.sql` cập nhật mô tả khóa. |
| (trước 2026) | team | Tạo plugin (việc 34466). |

## 9. Test Cases

- [ ] Lưới có cột Khoa kết thúc, đúng khoa với hồ sơ đã ra viện; chưa kết thúc để trống.
- [ ] Giá trị 3, tự khóa sau duyệt: duyệt → hồ sơ khóa, `STORE_BORDEREAU_CODE` trống.
- [ ] Giá trị 3: hồ sơ chưa khóa, xóa ô Số LT, bấm Khóa không bị bắt nhập; sau khóa số vẫn trống.
- [ ] Giá trị 3: ô gợi ý số → Lưu trữ → lưu được, cột Mã lưu trữ hiện số, nút vẫn bật.
- [ ] Giá trị 3: hồ sơ đã có số → sửa số → Lưu trữ → ghi đè; lưu lại cùng số không báo trùng; số của hồ sơ khác → báo trùng.
- [ ] Giá trị 3: ô trống / quá 5 ký tự → cảnh báo tại ô, không gọi API; sau đó bấm Khóa hồ sơ khác không bị bắt nhập.
- [ ] Giá trị 1, 2: như trước.
