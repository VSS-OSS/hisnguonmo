# MPS000048 — Phiếu Lĩnh / Xuất Chuyển Kho Thuốc Gây Nghiện, Hướng Thần

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Processor | MPS.Processor.Mps000048 |
| PDO | MPS.Processor.Mps000048.PDO (`Mps000048PDO`, `Mps000048ADO`) |
| Gọi từ | ExpMestViewDetail, ExpMestDetailBCS, ExpMestChmsCreate, ExpMestChmsUpdate, BaseCompensationBillCreate |
| Trạng thái | Bảo trì |

## 2. Dữ Liệu Đưa Ra Mẫu

| Danh sách | Nội dung |
|---|---|
| `ListMediMate1..3` | `listAdoPrint`. Khi `keyMert == 0` (khóa `HIS.DESKTOP.MPS.AGGR_EXP_MEST_MEDICINE.MERGER_DATA`): gộp theo thuốc + giá, `PACKAGE_NUMBER` là lô đầu, `PACKAGE_NUMBER_TOTAL` nối các lô, số lượng cộng các lô. Khác 0: theo lô. Sắp theo `TYPE_ID`, `MEDI_MATE_NUM_ORDER`, `MEDI_MATE_TYPE_NAME`. |
| `ListMediMatePackage1..3` | `rdo.listAdo`: mỗi lô 1 dòng (`PACKAGE_NUMBER`, `EXPIRED_DATE_STR`, `IMP_PRICE`, `TOTAL_AMOUNT_IN_EXECUTE`, `TOTAL_AMOUNT_IN_EXPORT`). Từ TN-184 sắp các lô cùng thuốc liền nhau: `TYPE_ID`, `MEDI_MATE_NUM_ORDER`, `MEDI_MATE_TYPE_NAME`, hạn dùng (gần trước), số lô (`SortListAdoByPackage`). |

Lưu ý mẫu theo lô: `TOTAL_AMOUNT_IN_REQUEST` (Số lượng Y/C) là số yêu cầu của **cả thuốc**, lặp lại ở mỗi dòng lô. Mẫu không cộng cột này; nên bỏ cột hoặc gộp ô.

## 7. Mẫu In

| Viện | Tệp | Ghi chú |
|---|---|---|
| BV Nguyễn Tri Phương | `Tmp\Mps\Mps000048\Mps000086_PhieuXuatChuyenKho_A4D_001.xlsx` (C20-HD) | TN-184: vận hành đổi vùng lặp `ListMediMate1` → `ListMediMatePackage1`; LOSX = `PACKAGE_NUMBER`, Hạn dùng = `EXPIRED_DATE_STR`, Số lượng = `TOTAL_AMOUNT_IN_EXECUTE` (hoặc `TOTAL_AMOUNT_IN_EXPORT`), Giá = `IMP_PRICE`. |

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 07/12/2026 | thongdq (Claude) | TN-184 (NTP): sắp `rdo.listAdo` (`ListMediMatePackage1..3`) để các lô cùng thuốc liền nhau. Không đổi `listAdoPrint` (`ListMediMate1..3`), không đổi PDO; mẫu đang dùng `ListMediMate` in như cũ. |

## 9. Test Cases

- [ ] Mẫu dùng `ListMediMatePackage1`, phiếu 1 thuốc 2 lô: 2 dòng liền nhau, đúng lô, hạn, số lượng từng lô; cộng các lô bằng tổng xuất; tổng tiền không đổi.
- [ ] Mẫu dùng `ListMediMate1`: bản in không đổi.
- [ ] Thuốc 1 lô: 1 dòng.
