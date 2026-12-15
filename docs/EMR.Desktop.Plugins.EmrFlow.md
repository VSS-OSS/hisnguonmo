# Thứ tự ký — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | EMR.Desktop.Plugins.EmrFlow |
| Loại | Form (`frmEmrFlow : FormBase`, tiêu đề "Thứ tự ký") |
| Mục đích | Khai các bước ký (`EMR_FLOW`) của một nghiệp vụ ký: mã/tên thứ tự, số thứ tự, phòng ký; lưu và dùng lại theo **mẫu thứ tự ký**; khóa/mở khóa, xóa bước ký. |
| Người tạo | (có từ trước, chưa ghi nhận) |
| Ngày tạo | (có từ trước); tài liệu này lập 10/12/2026 |
| Trạng thái | Bảo trì |

Tên chức năng trên menu (ACS_MODULE): **Thứ tự ký**. Bệnh viện Bạch Mai gọi là "vai trò ký". Thường mở từ nút Thứ tự ký trên màn Nghiệp vụ ký (`EMR.Desktop.Plugins.EmrBusiness`).

## 2. Quy Trình Nghiệp Vụ

### Luồng chính
1. Mở màn (có hoặc không kèm nghiệp vụ): lưới nạp `V_EMR_FLOW` theo `BUSINESS_ID` của nghiệp vụ được truyền vào, mới sửa trước.
2. Tìm kiếm: Từ khóa (`KEY_WORD`) và/hoặc **Người tạo** (`CREATOR`) → Tìm kiếm (Ctrl F). Chọn người tạo trong danh sách thì lưới tải lại khi đóng danh sách; nút **x** bỏ lọc và tải lại.
3. Thêm/Sửa bước ký: Mã thứ tự, Tên thứ tự, Mã nghiệp vụ, Số thứ tự, Phòng ký; tích "Mẫu thứ tự ký" để lưu thành mẫu (`IS_TEMP = 1`) qua `CREATE_TEMP` / `UPDATE_TEMP`; "Chọn mẫu" nạp mẫu đã có.
4. Khóa/Mở khóa, Xóa bước ký bằng nút trên dòng.

### Điều kiện nghiệp vụ
- Phòng ký lấy từ `V_HIS_ROOM`; loại phòng (`ROOM_TYPE_CODE`) lấy theo `HIS_ROOM_TYPE`.
- **Xóa (TK-328):** nút X chỉ bật khi dòng đang hoạt động **và** `CREATOR` trùng tài khoản đang đăng nhập (không phân biệt hoa thường); dòng người khác tạo hoặc đang khóa hiện nút X mờ. Backend: `api/EmrFlow/Delete`, `DeleteList` từ chối với người không phải người tạo, báo "Dữ liệu do người khác tạo".

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| V_EMR_FLOW | View | Lưới thứ tự ký, danh sách mẫu (`IS_TEMP = 1`) |
| EMR_FLOW | Table | Bản ghi gửi tạo/sửa/xóa |
| EMR_BUSINESS | Table / Cache | Nghiệp vụ ký (ô Mã nghiệp vụ, nghiệp vụ truyền vào) |
| V_HIS_ROOM, HIS_ROOM_TYPE | Cache | Phòng ký, loại phòng |
| ACS_USER | Cache | Danh sách tài khoản cho ô lọc Người tạo (TK-328) |

### Quan hệ chính
- EMR_BUSINESS → EMR_FLOW (1-n, qua `BUSINESS_ID`).
- `EMR_FLOW.CREATOR` = `ACS_USER.LOGINNAME` của người tạo.

## 4. UI Layout

### Sơ đồ giao diện
```
+------------------------------------------------------------------+---------------------------+
| [Từ khóa tìm kiếm   ] [Người tạo    v x] [Tìm kiếm (Ctrl F)]       | Mã thứ tự: [       ]      |
+------------------------------------------------------------------+ Tên thứ tự: [       ]     |
| STT | Xóa | Khóa | Mã thứ tự | Tên thứ tự | Mã nghiệp vụ | Số thứ tự | Mã nghiệp vụ: [     v]   |
| Mã phòng ký | Tên phòng ký | Loại phòng ký | Trạng thái | Thời gian  | Số thứ tự: [ ]  Phòng ký   |
| tạo | Người tạo | Thời gian sửa | Người sửa                          | [x] Mẫu thứ tự ký          |
|                                                                    | Chọn mẫu: [        v]     |
|                                                                    | [Sửa] [Thêm] [Làm lại]    |
+------------------------------------------------------------------+---------------------------+
```

### Control chính
| Control | Kiểu | Ghi chú |
|---------|------|---------|
| `txtSearch` | TextEdit | Từ khóa |
| `cboCreator` | GridLookUpEdit | Người tạo (TK-328): value/hiển thị `LOGINNAME`, cột LOGINNAME + USERNAME; nút Delete xóa lọc |
| `grdControlEmrFlow` / `grdViewEmrFlow` | GridControl | Cột nút `grdColDelete` (btnDelete/btnEnableDelete), `grdColLock` |
| `txtFlowCode`, `txtFlowName`, `cboBusinessID`, `spNumOder`, `cboRoomCode`/`txtRoomCode`, `chkIsTemp`, `cboTemp` | Editor | Form thêm/sửa, mẫu |

## 5. API Endpoints

| Action | URI | Consumer | Filter |
|--------|-----|----------|--------|
| Lấy danh sách | EMR.URI.EmrFlow.GET_VIEW | EmrConsumer | EmrFlowViewFilter (`BUSINESS_ID`, `KEY_WORD`, `CREATOR`, `IS_TEMP`) |
| Nghiệp vụ ký | EMR.URI.EmrBusiness.GET | EmrConsumer | EmrBusinessFilter (`IS_ACTIVE = 1`) |
| Tạo mới (kèm mẫu) | EMR.URI.EmrFlow.CREATE_TEMP | EmrConsumer | — |
| Cập nhật (kèm mẫu) | EMR.URI.EmrFlow.UPDATE_TEMP | EmrConsumer | — |
| Xóa | EMR.URI.EmrFlow.DELETE | EmrConsumer | — (backend kiểm người tạo từ TK-328) |
| Khóa / Mở khóa | EMR.URI.EmrFlow.LOCK / UNLOCK | EmrConsumer | — |

## 6. Dependencies

### Library Plugins
| Library | Mục đích |
|---------|----------|
| HIS.Desktop.LocalStorage.BackendData (BackendDataWorker) | Cache EMR_BUSINESS, V_HIS_ROOM, HIS_ROOM_TYPE, ACS_USER |
| Inventec.Desktop.CustomControl | Control tùy biến (HintPath tới `Common\Inventec.Desktop\Inventec.Desktop.CustomControl\obj\Debug`, build project này trước) |
| Inventec.UC.Login (ClientTokenManagerStore) + Inventec.Token.ClientSystem | Lấy loginname đang đăng nhập để bật/tắt nút xóa (TK-328) |
| ACS.EFMODEL | Kiểu ACS_USER (TK-328) |

### Inter-Plugin
| Plugin đích | Khi nào mở | Args truyền |
|-------------|-----------|-------------|
| (được mở từ) EMR.Desktop.Plugins.EmrBusiness | Nút Thứ tự ký trên màn Nghiệp vụ ký | `EMR_BUSINESS` |

## 7. Print (nếu có)

Không có.

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 10/12/2026 | phuongnm | **TK-328 (BV Bạch Mai)** — Thêm ô lọc **Người tạo** (`cboCreator`, ACS_USER) cạnh ô tìm kiếm, `filter.CREATOR` trong lọc lưới; chọn người tạo thì tải lại lưới khi đóng danh sách, nút x xóa lọc và tải lại. Nút **Xóa** chỉ bật khi dòng đang hoạt động và `CREATOR` = tài khoản đăng nhập. csproj thêm tham chiếu ACS.EFMODEL, Inventec.UC.Login, Inventec.Token.ClientSystem. Đi cùng MR backend/emr cùng nhánh (API xóa chỉ cho người tạo). Lập tài liệu module này. |

## 9. Test Cases

### Tạo mới
- [ ] Nhập Mã thứ tự, Tên thứ tự, Mã nghiệp vụ, Số thứ tự, Phòng ký → Thêm → dòng mới có Người tạo = tài khoản đang đăng nhập.
- [ ] Tích Mẫu thứ tự ký → Thêm → mẫu xuất hiện trong ô Chọn mẫu.

### Sửa
- [ ] Bấm dòng → nạp dữ liệu lên form; sửa → Sửa → lưới cập nhật.

### Xóa (TK-328)
- [ ] Dòng do mình tạo, đang hoạt động → nút X bật → Có → xóa thành công.
- [ ] Dòng do người khác tạo → nút X mờ, bấm không hiện hộp xác nhận.
- [ ] Dòng đang khóa → nút X mờ.
- [ ] Gọi `api/EmrFlow/Delete` với bản ghi của người khác → báo "Dữ liệu do người khác tạo", không xóa.

### Lọc theo người tạo (TK-328)
- [ ] Mở từ Nghiệp vụ ký → chọn Người tạo → lưới chỉ còn bước ký của nghiệp vụ đó do người đó tạo.
- [ ] Bấm x trên ô Người tạo → hiện lại mọi người tạo.

### Nghiệp vụ đặc biệt
- [ ] Chọn mẫu → nạp đúng các bước ký của mẫu.
