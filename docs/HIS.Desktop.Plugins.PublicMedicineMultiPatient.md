# Công Khai Thuốc Nhiều Bệnh Nhân — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.PublicMedicineMultiPatient |
| Loại | Form |
| Mục đích | Chọn nhiều bệnh nhân trong buồng/khoa + khoảng thời gian, in một loạt phiếu công khai thuốc Mps000522 (mỗi bệnh nhân một bộ trang) |
| Trạng thái | Bảo trì |

## 2. Quy Trình Nghiệp Vụ

1. Chọn bệnh nhân, thời gian, khoa/phòng chỉ định, loại (thuốc, vật tư, hóa chất, máu), đối tượng thanh toán.
2. `Base/PublicMedicineDataLoader` lấy theo lô: y lệnh → phiếu xuất (`GetExpMests`) → dòng thuốc/vật tư/máu của phiếu; dịch vụ (`GetSereServs`) dùng để trừ y lệnh không thực hiện.
3. `PublicMedicineRowBuilder` gom dòng theo hồ sơ, `PublicMedicinePageBuilder` chia trang theo số cột ngày (`HIS.PHIEU_CONG_KHAI_THUOC.DAY_SIZE`).

### Khóa cấu hình (việc 57972)

`HIS.Desktop.Plugins.PublicMedicine.OnlyApprovedExpMest` (đọc ở `Config/Config.cs`):
- `1`: `GetExpMests` lọc `EXP_MEST_STT_IDs` = `ID__EXECUTE`, `ID__DONE`, nên chỉ in thuốc/vật tư của phiếu lĩnh đã được kho duyệt.
- `0` / trống: như cũ.

Màn này không in thuốc ngoài kho.

Dòng bù thuốc lẻ (`IS_NOT_PRES = 1`): với `MOS.HIS_MEDI_STOCK.ODD_MEDICINE_MANAGEMENT_OPTION` = 3/4 dòng bù gắn vào phiếu con của bệnh nhân nên được in cùng phiếu; = 1/2 nằm ở phiếu tổng / phiếu bù lẻ, không in. DB HKPRO (26/11/2026): khóa để trống (mặc định 1), không có kho lẻ, không có dòng `IS_NOT_PRES = 1`.

## 3. EFMODEL Sử Dụng

| Entity | Mục đích |
|--------|----------|
| HIS_SERVICE_REQ | Y lệnh đơn |
| HIS_EXP_MEST | Phiếu xuất |
| V_HIS_EXP_MEST_MEDICINE / MATERIAL / BLOOD | Dòng xuất |
| V_HIS_SERE_SERV | Dịch vụ (y lệnh không thực hiện) |

## 4. UI Layout

Bộ lọc thời gian, khoa/phòng chỉ định, loại; grid bệnh nhân chọn nhiều; nút In.

## 5. API Endpoints

| Action | URI |
|--------|-----|
| Phiếu xuất | RequestUriStore.HIS_EXP_MEST_GET (`EXP_MEST_STT_IDs` khi bật khóa 57972) |
| Dòng xuất | HIS_EXP_MEST_MEDICINE_GETVIEW, HIS_EXP_MEST_MATERIAL_GETVIEW |
| Dịch vụ | HIS_SERE_SERV_GETVIEW |

## 6. Dependencies

Không mở plugin khác.

## 7. Print

| Loại in | PrintTypeCode |
|---------|--------------|
| Phiếu công khai thuốc nhiều bệnh nhân | Mps000522 |

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 26/11/2026 | thongdq (Claude) | Tạo tài liệu. Việc 57972 (NTP): khóa `HIS.Desktop.Plugins.PublicMedicine.OnlyApprovedExpMest` = 1 thì chỉ lấy phiếu xuất đã được kho duyệt (EXECUTE/DONE). Mặc định 0 = như cũ |

## 9. Test Cases

- [ ] Khóa = 0 → in như cũ
- [ ] Khóa = 1 → phiếu lĩnh chưa duyệt không lên; bệnh nhân không còn dòng nào → báo không có dữ liệu
