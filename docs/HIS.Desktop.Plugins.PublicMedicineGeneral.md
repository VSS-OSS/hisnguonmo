# Công Khai Thuốc (Tổng Hợp) — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.PublicMedicineGeneral |
| Loại | Form (menu "Công khai thuốc") |
| Mục đích | Chọn nhiều hồ sơ điều trị trong khoa + khoảng thời gian, in một loạt phiếu công khai thuốc (Mps000177) hoặc phiếu công khai theo y lệnh (Mps000486) |
| Trạng thái | Bảo trì |

## 2. Quy Trình Nghiệp Vụ

1. Load danh sách bệnh nhân đang điều trị, người dùng tích chọn nhiều hồ sơ, chọn thời gian (theo ngày y lệnh / ngày dùng), loại: thuốc, vật tư, máu.
2. **Mps000177**: lấy phiếu xuất (`HisExpMestFilter`) rồi phiếu con của phiếu tổng hợp (`AGGR_EXP_MEST_IDs`) trong `CallApiExpMest`, sau đó lấy dòng thuốc/vật tư của phiếu.
3. **Mps000486**: lấy y lệnh đơn (DONDT/DONTT/DONK), dịch vụ (`HisSereServ/GetView2`), thuốc/vật tư ngoài kho (`HisServiceReqMety/Maty`), lọc theo checkbox, dựng `Mps000486PDO`.

### Khóa cấu hình (việc 57972)

`HIS.Desktop.Plugins.PublicMedicine.OnlyApprovedExpMest` (HIS_CONFIG, đọc ở `Base/HisConfigCFG.cs` khi Load form):
- `1`: chỉ in **thuốc** thuộc phiếu xuất trạng thái `ID__EXECUTE` (kho đã duyệt) hoặc `ID__DONE`; không in thuốc tự mua / ngoài kho. Vật tư, máu in như cũ.
  - Mps000177: dòng thuốc (`HisExpMestMedicineViewFilter`) lọc `EXP_MEST_STT_IDs`.
  - Mps000486: bỏ thuốc ngoài kho (`HisServiceReqMety`); dòng dịch vụ thuốc chỉ giữ khi `EXP_MEST_MEDICINE_ID` thuộc phiếu xuất đã duyệt (`FilterApprovedMedicineSereServs`). Vật tư ngoài kho (`HisServiceReqMaty`) giữ như cũ. Số lượng lấy `SERE_SERV.AMOUNT`: backend cập nhật cùng dòng phiếu xuất khi kho sửa số trước lúc duyệt (`HisExpMestUpdatePresInApprove`), nên đúng số kho duyệt.
- `0` / trống: như cũ.

Dòng bù thuốc lẻ (`IS_NOT_PRES = 1`): với `MOS.HIS_MEDI_STOCK.ODD_MEDICINE_MANAGEMENT_OPTION` = 3/4 dòng bù gắn vào phiếu con của bệnh nhân nên được in cùng phiếu; = 1/2 dòng bù nằm ở phiếu tổng / phiếu bù lẻ, không thuộc bệnh nhân nên không in. DB HKPRO (26/11/2026): khóa để trống (mặc định 1), không có kho lẻ, không có dòng `IS_NOT_PRES = 1`.

## 3. EFMODEL Sử Dụng

| Entity | Mục đích |
|--------|----------|
| HIS_EXP_MEST | Phiếu xuất / phiếu tổng hợp |
| HIS_SERVICE_REQ | Y lệnh đơn |
| V_HIS_SERE_SERV_2 | Dịch vụ của y lệnh (Mps000486) |
| HIS_SERVICE_REQ_METY / MATY | Thuốc, vật tư ngoài kho (Mps000486) |

## 4. UI Layout

Bộ lọc thời gian, khoa, mã phiếu, mã bệnh nhân; grid bệnh nhân có checkbox chọn nhiều; checkbox Thuốc / Vật tư / Máu; nút In.

## 5. API Endpoints

| Action | URI |
|--------|-----|
| Phiếu xuất | `Base.GlobaStore.HisExpMestGet` |
| Dòng thuốc | api/HisExpMestMedicine/GetView (`EXP_MEST_STT_IDs` khi bật khóa 57972; Mps000486 lọc theo `IDs`) |
| Y lệnh | api/HisServiceReq/Get |
| Dịch vụ | api/HisSereServ/GetView2 |
| Ngoài kho | api/HisServiceReqMety/Get (không dùng khi bật khóa 57972), api/HisServiceReqMaty/Get |

## 6. Dependencies

Không mở plugin khác.

## 7. Print

| Loại in | PrintTypeCode |
|---------|--------------|
| Phiếu công khai thuốc | Mps000177 |
| Phiếu công khai thuốc theo y lệnh | Mps000486 |

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 26/11/2026 | thongdq (Claude) | Tạo tài liệu. Việc 57972 (NTP): khóa `HIS.Desktop.Plugins.PublicMedicine.OnlyApprovedExpMest` = 1 thì chỉ in thuốc của phiếu xuất đã được kho duyệt (EXECUTE/DONE), không in thuốc tự mua/ngoài kho; vật tư, máu như cũ. Mặc định 0 = như cũ |

## 9. Test Cases

- [ ] Khóa = 0 → in như cũ (cả phiếu chưa duyệt, cả thuốc ngoài kho ở Mps000486)
- [ ] Khóa = 1, Mps000177 → thuốc của phiếu lĩnh chưa duyệt không lên; vật tư, máu vẫn in như cũ
- [ ] Khóa = 1, Mps000486 → không có thuốc tự mua/ngoài kho, không có thuốc chưa duyệt; vật tư (kể cả vật tư ngoài kho) như cũ
- [ ] Chọn nhiều bệnh nhân → in một loạt
