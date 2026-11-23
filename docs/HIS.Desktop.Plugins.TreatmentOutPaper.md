# Giấy ra viện riêng — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.TreatmentOutPaper |
| Loại | Form (ShowDialog) |
| Mục đích | Sửa, lưu, in giấy ra viện riêng của hồ sơ điều trị (việc 57943, BVNTP). Dữ liệu lưu ở bảng `HIS_TREATMENT_OUT_PAPER`, không ghi `HIS_TREATMENT` / `HIS_TREATMENT_EXT`, nên không ảnh hưởng XML130 và màn Kết thúc điều trị. |
| Người tạo | duydk |
| Ngày tạo | 23/11/2026 |
| Trạng thái | Đang phát triển |

## 2. Quy Trình Nghiệp Vụ

### Luồng chính
1. Buồng bệnh (`HIS.Desktop.Plugins.BedRoomPartial`) → chuột phải một bệnh nhân → **Giấy ra viện** (mục cuối menu). Mọi trạng thái hồ sơ: đang ở buồng, ngoài buồng, đã kết thúc.
2. Mở form: tải `HIS_TREATMENT`, `HIS_TREATMENT_EXT`, `HIS_TREATMENT_OUT_PAPER` của hồ sơ.
   - Đã có giấy ra viện riêng → hiện nội dung đã lưu, dòng trạng thái ghi thời gian và người sửa lần cuối.
   - Chưa có → điền sẵn từ hồ sơ (dữ liệu Kết thúc điều trị), dòng trạng thái báo "chưa có giấy ra viện riêng".
3. Sửa 5 ô → **Lưu (Ctrl S)**: gọi `api/HisTreatmentOutPaper/Save` (tạo mới hoặc cập nhật theo hồ sơ).
4. **In (Ctrl P)**: nếu có thay đổi chưa lưu thì hỏi lưu trước; in `Mps000008` qua `PrintTreatmentFinishProcessor` với móc `OverrideTreatmentForMps000008` chép Phương pháp điều trị, Lời dặn, Giải phẫu bệnh vào bản in.

### Điều kiện nghiệp vụ
- Không đồng bộ qua lại với màn Kết thúc điều trị. Chỉ điền sẵn một lần: bên nào làm sau lấy dữ liệu bên làm trước (xem `HIS.Desktop.Plugins.TreatmentFinish`, `PrefillFromOutPaper`).
- In ở màn Kết thúc điều trị và các màn khác vẫn lấy cột gốc như cũ.
- Mẫu `Mps000008` chưa có chỗ cho Quá trình bệnh lý và Kết quả XN/CLS: hai trường này chỉ sửa/lưu, chưa in.
- Không kiểm tra khóa viện phí / khóa BHYT / trạng thái kết thúc: sửa được ở mọi trạng thái.
- Phân quyền: chỉ tài khoản quản trị hệ thống (HIS_EMPLOYEE.IS_ADMIN = 1, màn Tài khoản nhân viên, ô "Quản trị hệ thống"). Mục menu luôn hiện; bấm mà không phải quản trị thì cảnh báo và không mở màn. Module ACS `HIS.Desktop.Plugins.TreatmentOutPaper` (script `database/ACS_RS/0074.0/1.sql`) vẫn cần có để menu mở được plugin.

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| HIS_TREATMENT_OUT_PAPER | Table | Giấy ra viện riêng (1 hồ sơ - 1 dòng) |
| HIS_TREATMENT | Table | Thông tin hồ sơ, nguồn điền sẵn (TREATMENT_METHOD, ADVISE, SURGERY) |
| HIS_TREATMENT_EXT | Table | Nguồn điền sẵn (CLINICAL_NOTE, SUBCLINICAL_RESULT) |

### Quan hệ chính
- HIS_TREATMENT → HIS_TREATMENT_OUT_PAPER (1-1, UNIQUE TREATMENT_ID, xóa hồ sơ thì xóa theo).

## 4. UI Layout

```
+------------------------------------------------------------------+
| Mã điều trị: ...   Bệnh nhân: ...   Đã/Chưa kết thúc điều trị     |
| (trạng thái giấy ra viện riêng: chưa có / sửa lần cuối ...)      |
| Phương pháp điều trị:            [MemoEdit, 3000]                |
| Lời dặn bác sĩ:                  [MemoEdit, 4000]                |
| Quá trình bệnh lý và diễn biến lâm sàng: [MemoEdit]               |
| Giải phẫu bệnh:                  [MemoEdit, 3000]                |
| Kết quả xét nghiệm, cận lâm sàng: [MemoEdit]                     |
|                                     [Lưu (Ctrl S)] [In (Ctrl P)] |
+------------------------------------------------------------------+
```

### UC sử dụng
Không dùng UC.

## 5. API Endpoints

| Action | URI | Consumer | Filter/SDO |
|--------|-----|----------|--------|
| Lấy hồ sơ | api/HisTreatment/Get | MosConsumer | HisTreatmentFilter (ID) |
| Lấy hồ sơ mở rộng | api/HisTreatmentExt/Get | MosConsumer | HisTreatmentExtFilter (TREATMENT_ID) |
| Lấy giấy ra viện | api/HisTreatmentOutPaper/Get | MosConsumer | HisTreatmentOutPaperFilter (TREATMENT_ID) |
| Lưu | api/HisTreatmentOutPaper/Save | MosConsumer | HisTreatmentOutPaperSDO |

Backend: `backend/mos`, nhánh `feature/57943-giay-ra-vien`, tài liệu `docs/57943_B_KyThuat_GiayRaVien.md`.

## 6. Dependencies

### Library Plugins
| Library | Mục đích |
|---------|----------|
| HIS.Desktop.Plugins.Library.PrintTreatmentFinish | In Mps000008, dùng móc `OverrideTreatmentForMps000008` (thêm ở việc 57943) |

### Inter-Plugin
| Plugin gọi | Khi nào mở | Args truyền |
|-------------|-----------|-------------|
| HIS.Desktop.Plugins.BedRoomPartial | Chuột phải → Giấy ra viện | `long` TREATMENT_ID (bắt buộc), `Module` |

Plugin nhận thêm `DelegateRefreshData` (tùy chọn) để báo bên gọi sau khi lưu.

## 7. Print

| Loại in | PrintTypeCode | Library/MPS | Ghi chú |
|---------|--------------|-------------|----------|
| Giấy ra viện | Mps000008 | PrintTreatmentFinishProcessor | In TREATMENT_METHOD, ADVISE, SURGERY của giấy ra viện riêng; các trường khác như in thường |

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 23/11/2026 | duydk | Tạo mới plugin (việc 57943). Bỏ nút "Lấy lại từ hồ sơ" theo yêu cầu; bố cục theo mẫu màn Kết thúc điều trị, hiện thời gian vào/ra chỉ xem. Chỉ tài khoản quản trị hệ thống (HIS_EMPLOYEE.IS_ADMIN = 1) mở được: mục menu luôn hiện, không phải quản trị thì cảnh báo khi bấm |

## 9. Test Cases

### Tạo mới / sửa
- [ ] Hồ sơ chưa có giấy ra viện riêng → mở form thấy dữ liệu từ hồ sơ, dòng trạng thái "chưa có".
- [ ] Sửa → Lưu → thông báo thành công, dòng trạng thái hiện thời gian/người sửa.
- [ ] Mở lại → hiện nội dung đã lưu.
- [ ] Sau khi lưu: `HIS_TREATMENT.ADVISE/TREATMENT_METHOD/SURGERY`, `HIS_TREATMENT_EXT` không đổi.

### In
- [ ] Có thay đổi chưa lưu → hỏi lưu rồi in.
- [ ] Bản in có Phương pháp điều trị, Lời dặn, Giải phẫu bệnh theo giấy ra viện riêng.
- [ ] In giấy ra viện từ màn Kết thúc điều trị vẫn ra nội dung gốc.

### Nghiệp vụ đặc biệt
- [ ] Hồ sơ đã kết thúc, đã khóa viện phí → vẫn lưu được.
- [ ] Hồ sơ chưa kết thúc, đã có giấy ra viện riêng, cột gốc trống → mở Kết thúc điều trị thấy 5 ô điền sẵn từ giấy ra viện.
- [ ] Tài khoản không phải quản trị hệ thống → menu vẫn có "Giấy ra viện", bấm thì hiện cảnh báo, không mở form.
