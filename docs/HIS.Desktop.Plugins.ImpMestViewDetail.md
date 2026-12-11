# Chi Tiết Nhập — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.ImpMestViewDetail |
| Loại | Form (frmImpMestViewDetail) |
| Mục đích | Xem chi tiết một phiếu nhập: thông tin chung, thuốc, vật tư, máu; in phiếu nhập. |
| Người tạo | (kế thừa codebase) |
| Trạng thái | Bảo trì |

## 2. Quy Trình Nghiệp Vụ

Mở từ Danh sách nhập → nạp phiếu nhập và các dòng thuốc / vật tư / máu → hiển thị 3 tab.

Tab Thuốc, Vật tư: các dòng cùng thuốc (vật tư), cùng lô, cùng giá được gộp thành 1 dòng (cộng số lượng). Từ TN-184, các lô cùng thuốc nằm liền nhau: sắp theo tên thuốc (vật tư), hạn dùng (gần trước), số lô.

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| V_HIS_IMP_MEST_MEDICINE | View | Dòng thuốc (`ImpMestMedicineSDODetail`) |
| V_HIS_IMP_MEST_MATERIAL | View | Dòng vật tư (`ImpMestMaterialSDODetail`) |

## 4. UI Layout

Thông tin chung + tab Thuốc / Vật tư / Máu (lưới `gridControlMedicine`, `gridControlMaterial`).

## 5. API Endpoints

| Action | URI | Consumer |
|--------|-----|----------|
| Dòng thuốc | HIS_IMP_MEST_MEDICINE_GETVIEW | MosConsumer |
| Dòng vật tư | HIS_IMP_MEST_MATERIAL_GETVIEW | MosConsumer |

## 6. Dependencies

Không thay đổi trong TN-184.

## 7. Print

Không thay đổi trong TN-184.

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 07/12/2026 | thongdq (Claude) | TN-184 (NTP): tab Thuốc, Vật tư sắp các lô cùng thuốc (vật tư) liền nhau, theo tên, hạn dùng, số lô (`loadDataToGridMedicine`, `loadDataToGridMaterial`). Chỉ đổi thứ tự dòng, không đổi dữ liệu. |
| (trước 2026) | team | Tạo plugin. |

## 9. Test Cases

- [ ] Phiếu nhập có 1 thuốc 2 lô (VD 000000025697: Zodalan 490926 + 390726, Fentanyl 018110326 + 018210326) → các lô nằm liền nhau, hạn gần trước.
- [ ] Thuốc 1 lô vẫn 1 dòng; số lượng, thành tiền không đổi.
