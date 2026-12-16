# Nghiệp vụ ký — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | EMR.Desktop.Plugins.EmrBusiness |
| Loại | UC (`UC_EmrBusiness`, mở thành một tab trong `tabControlMain`) |
| Mục đích | Danh mục nghiệp vụ ký của bệnh án điện tử (`EMR_BUSINESS`): thêm, sửa, khóa/mở khóa, xóa nghiệp vụ ký; từ mỗi nghiệp vụ mở màn Thứ tự ký (`EMR.Desktop.Plugins.EmrFlow`) để khai các bước ký. |
| Người tạo | (có từ trước, chưa ghi nhận) |
| Ngày tạo | (có từ trước); tài liệu này lập 10/12/2026 |
| Trạng thái | Bảo trì |

Tên chức năng trên menu (ACS_MODULE): **Nghiệp vụ ký** (Khác > Bệnh án điện tử / Nghiệp vụ ký).

## 2. Quy Trình Nghiệp Vụ

### Luồng chính
1. Mở màn: lưới nạp danh sách nghiệp vụ ký, mới sửa trước (`ORDER_FIELD = MODIFY_TIME`, `DESC`), có phân trang.
2. Tìm kiếm: gõ từ khóa (`KEY_WORD`) và/hoặc chọn **Người tạo** (`CREATOR`) rồi bấm Tìm kiếm (Ctrl F). Chọn người tạo trong danh sách thả xuống thì lưới tải lại ngay khi đóng danh sách; nút **x** trên ô Người tạo bỏ lọc và tải lại lưới.
3. Thêm: nhập Mã nghiệp vụ, Tên nghiệp vụ, chọn Khoa (không bắt buộc) → Thêm (Ctrl N).
4. Sửa: bấm một dòng để nạp lên form bên phải → sửa → Sửa (Ctrl S). Làm lại (Ctrl R) xóa form về chế độ thêm.
5. Khóa/Mở khóa: nút ổ khóa trên dòng (đổi `IS_ACTIVE`).
6. Xóa: nút X trên dòng → hộp xác nhận "Bạn có chắc muốn xóa dữ liệu?" → Có.
7. Thứ tự ký: nút trên dòng mở `EMR.Desktop.Plugins.EmrFlow` với nghiệp vụ đang chọn.

### Điều kiện nghiệp vụ
- Mã nghiệp vụ, Tên nghiệp vụ bắt buộc.
- Nút Sửa chỉ bật với nghiệp vụ đang hoạt động.
- **Xóa (TK-328):** nút X chỉ bật khi dòng đang hoạt động **và** `CREATOR` trùng tài khoản đang đăng nhập (so không phân biệt hoa thường); dòng của người khác hiện nút X mờ. Backend cũng chặn: `api/EmrBusiness/Delete`, `DeleteList` từ chối và báo "Dữ liệu do người khác tạo" nếu người gọi không phải người tạo.

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| EMR_BUSINESS | Table | Nghiệp vụ ký (mã, tên, khoa, trạng thái, người tạo/sửa) |
| HIS_DEPARTMENT | Cache (BackendDataWorker) | Danh sách Khoa cho ô Khoa (`DEPARTMENT_CODE`, `DEPARTMENT_NAME` lưu thẳng vào EMR_BUSINESS) |
| ACS_USER | Cache (BackendDataWorker) | Danh sách tài khoản cho ô lọc Người tạo (`LOGINNAME`, `USERNAME`) |

### Quan hệ chính
- EMR_BUSINESS → EMR_FLOW (1-n, qua `BUSINESS_ID`): các bước ký của nghiệp vụ.
- `EMR_BUSINESS.CREATOR` = `ACS_USER.LOGINNAME` của người tạo.

## 4. UI Layout

### Sơ đồ giao diện
```
+--------------------------------------------------------------+----------------------------+
| [Từ khóa tìm kiếm      ] [Người tạo     v x] [Tìm kiếm (Ctrl F)] | Mã nghiệp vụ: [        ]   |
+--------------------------------------------------------------+ Tên nghiệp vụ: [        ]  |
| STT | Khóa | Xóa | Thứ tự ký | Mã nghiệp vụ | Tên nghiệp vụ |  | Khoa: [            v x]    |
|     | Trạng thái | Thời gian tạo | Người tạo | Thời gian sửa  |  |                            |
|     | Người sửa                                              |  | [Sửa] [Thêm] [Làm lại]     |
+--------------------------------------------------------------+----------------------------+
| Phân trang                                                    |
+--------------------------------------------------------------+
```

### UC sử dụng
| UC | Panel | Mục đích |
|----|-------|----------|
| Inventec.UC.Paging (`ucPaging2`) | dưới lưới | Phân trang lưới nghiệp vụ |

### Control chính
| Control | Kiểu | Ghi chú |
|---------|------|---------|
| `txtSearch` | TextEdit | Từ khóa |
| `cboCreator` | GridLookUpEdit | Người tạo (TK-328): value/hiển thị `LOGINNAME`, cột LOGINNAME + USERNAME; nút Delete xóa lọc |
| `grdControlEmrBussiness` / `grdViewEmrBussiness` | GridControl | Cột nút: `LOCK` (btnLock/btnUnLock), `DELETE` (btnDelete/btnEnableDelete), `EmrFlow` (btnEmrFlow/btnEnableEmrFlow) |
| `txtBussinessCode`, `txtBussinessName`, `cboDepartment` | Editor | Form thêm/sửa |

## 5. API Endpoints

| Action | URI | Consumer | Filter |
|--------|-----|----------|--------|
| Lấy danh sách | EMR.URI.EmrBusiness.GET | EmrConsumer | EmrBusinessFilter (`KEY_WORD`, `CREATOR`, `ORDER_FIELD`, `ORDER_DIRECTION`) |
| Tạo mới | EMR.URI.EmrBusiness.CREATE | EmrConsumer | — |
| Cập nhật | EMR.URI.EmrBusiness.UPDATE | EmrConsumer | — |
| Xóa | EMR.URI.EmrBusiness.DELETE | EmrConsumer | — (backend kiểm người tạo từ TK-328) |
| Khóa / Mở khóa | EMR.URI.EmrBusiness.LOCK / UNLOCK | EmrConsumer | — |

## 6. Dependencies

### Library Plugins
| Library | Mục đích |
|---------|----------|
| HIS.Desktop.LocalStorage.BackendData (BackendDataWorker) | Cache HIS_DEPARTMENT, ACS_USER |
| Inventec.UC.Login (ClientTokenManagerStore) + Inventec.Token.ClientSystem | Lấy loginname đang đăng nhập để bật/tắt nút xóa (TK-328) |
| ACS.EFMODEL | Kiểu ACS_USER (TK-328) |

### Inter-Plugin
| Plugin đích | Khi nào mở | Args truyền |
|-------------|-----------|-------------|
| EMR.Desktop.Plugins.EmrFlow | Bấm nút Thứ tự ký trên dòng | `EMR_BUSINESS` của dòng |

## 7. Print (nếu có)

Không có.

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 10/12/2026 | phuongnm | **TK-328 (BV Bạch Mai)** — Thêm ô lọc **Người tạo** (`cboCreator`, ACS_USER) cạnh ô tìm kiếm, `SetFilter` truyền `filter.CREATOR`; chọn người tạo thì tải lại lưới khi đóng danh sách, nút x xóa lọc và tải lại. Nút **Xóa** chỉ bật khi dòng đang hoạt động và `CREATOR` = tài khoản đăng nhập (`IsCreatedByCurrentUser`). csproj thêm tham chiếu ACS.EFMODEL, Inventec.UC.Login, Inventec.Token.ClientSystem. Đi cùng MR backend/emr cùng nhánh (API xóa chỉ cho người tạo). Lập tài liệu module này. |
| 15/12/2026 | phuongnm | **TK-328 sửa lỗi test lần 1 (Lỗi 3)** — Bấm x ở ô Người tạo rồi bấm Tìm kiếm (hoặc xóa 1 dòng) thì ô tự hiện lại người tạo cũ và lưới lọc lại; xóa trắng chữ trong ô cũng không bỏ được lọc. Nguyên nhân: GridLookUpEdit đứng riêng mặc định không nhận giá trị null — khi rời ô, giá trị null bị trả về `OldEditValue`, chữ rỗng thì hiện lại chữ cũ. Sửa: `cboCreator.Properties.AllowNullInput = True`; bắt `ProcessNewValue` để chữ rỗng = bỏ lọc (null) rồi tải lại; nút x, đóng danh sách, xóa trắng cùng đi qua `ReloadWhenCreatorFilterChanged` (chỉ tải lại khi giá trị lọc khác lần tải trước). Đi cùng MR backend/emr sửa kiểm tra người tạo ở nhánh Truncate và thêm `api/EmrBusiness/DeleteList`. |

## 9. Test Cases

### Tạo mới
- [ ] Nhập Mã, Tên → Thêm → báo thành công, dòng mới có Người tạo = tài khoản đang đăng nhập.
- [ ] Thiếu Mã hoặc Tên → báo trường bắt buộc.

### Sửa
- [ ] Bấm dòng → nạp Mã, Tên, Khoa lên form; sửa → Sửa → lưới cập nhật.

### Xóa (TK-328)
- [ ] Dòng do mình tạo, đang hoạt động → nút X bật → Có → xóa thành công, lưới tải lại.
- [ ] Dòng do người khác tạo → nút X mờ, bấm không hiện hộp xác nhận.
- [ ] Gọi `api/EmrBusiness/Delete` với bản ghi của người khác → báo "Dữ liệu do người khác tạo", không xóa.

### Lọc theo người tạo (TK-328)
- [ ] Có ô Người tạo cùng hàng với ô Từ khóa tìm kiếm.
- [ ] Chọn một người tạo trong danh sách → đóng danh sách → lưới chỉ còn dòng của người đó.
- [ ] Gõ loginname vào ô Người tạo → Tìm kiếm → lưới chỉ còn dòng của người đó.
- [ ] Bấm x trên ô Người tạo → ô trống, lưới hiện lại mọi người tạo.
- [ ] Chọn người tạo → bấm vào lưới → bấm x → bấm Tìm kiếm (Ctrl F): ô vẫn trống, lưới vẫn đủ mọi người tạo (lỗi 3 test lần 1).
- [ ] Bấm x → xóa 1 dòng của mình → lưới tải lại vẫn đủ mọi người tạo, ô Người tạo vẫn trống.
- [ ] Đang lọc theo người tạo → xóa trắng chữ trong ô → bấm ra ngoài (hoặc Tìm kiếm): ô trống, lưới hiện mọi người tạo.
- [ ] Gõ loginname không có trong danh sách → rời ô: ô quay về giá trị trước (hành vi chuẩn của DevExpress).
- [ ] Kết hợp Từ khóa + Người tạo → lọc cả hai điều kiện.

Tự động: testhispro `Tests/HIS.UI.Tests/EmrBusiness/EmrBusinessTests.cs` (NVK-001..004) — PASS 4/4 trên agent CI ngày 10/12/2026 (pipeline 7060).

### Nghiệp vụ đặc biệt
- [ ] Nút Thứ tự ký mở màn Thứ tự ký lọc đúng nghiệp vụ của dòng.
