# Thứ tự ký (EmrFlow) — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | EMR.Desktop.Plugins.EmrFlow |
| Loại | Form (`EmrFlow/frmEmrFlow.cs`, `frmEmrFlow : FormBase`, tiêu đề "Thứ tự ký") |
| Mục đích | Khai báo các bước ký (Thứ tự ký, bảng `EMR_FLOW`) của một nghiệp vụ ký (`EMR_BUSINESS`): mã, tên, Số thứ tự, phòng ký, mẫu người ký; khóa/mở khóa, xóa bước ký. **Số thứ tự quyết định người ký ký vào ô `$n` nào trong biểu mẫu.** |
| Mở từ | Màn Nghiệp vụ ký (`EMR.Desktop.Plugins.EmrBusiness`), cột nút "Thứ tự ký" trên dòng nghiệp vụ. Form nhận `EMR_BUSINESS` và chỉ hiện thứ tự ký của nghiệp vụ đó. |
| Backend | `backend/emr` — `EmrFlowController` (tài liệu API: `Document/Tài liệu CODE/EmrFlowController.md`) |
| Người tạo | Có sẵn khi đưa mã nguồn lên git (HIS.DESKTOP 2.317.0, 06/2024) |
| Ngày tạo tài liệu | 10/12/2026 (phuongnm, TK-328); bổ sung 11/12/2026 (tungpd, việc 34483) |
| Trạng thái | Bảo trì |

Tên chức năng trên menu (ACS_MODULE): **Thứ tự ký**. Bệnh viện Bạch Mai gọi là "vai trò ký".

## 2. Quy Trình Nghiệp Vụ

### Luồng chính

1. Màn Nghiệp vụ ký → bấm "Thứ tự ký" ở dòng nghiệp vụ → form mở, lưới hiện các thứ tự ký của nghiệp vụ (`GET_VIEW`, lọc `BUSINESS_ID` + từ khóa, mới sửa lên đầu, phân trang). Màn cũng mở được không kèm nghiệp vụ.
2. **Tìm kiếm**: Từ khóa (`KEY_WORD`) và/hoặc **Người tạo** (`CREATOR`, TK-328) → Tìm kiếm (Ctrl F). Chọn người tạo trong danh sách thì lưới tải lại khi đóng danh sách; nút **x** bỏ lọc và tải lại.
3. **Thêm**: nhập Mã thứ tự, Tên thứ tự, Số thứ tự, Phòng ký (không bắt buộc, chỉ hiện phòng thuộc khoa của nghiệp vụ). Tích "Mẫu thứ tự ký" nếu muốn dùng dòng này làm mẫu. "Chọn mẫu" (các thứ tự ký có `IS_TEMP = 1`) để chép người ký của mẫu sang. Lưu → `CREATE_TEMP`.
4. **Sửa**: chọn dòng đang hoạt động → sửa được mọi trường, kể cả Số thứ tự (từ việc 34971) → `UPDATE_TEMP`. Có "Chọn mẫu" thì chỉ thêm người ký mới của mẫu, không xóa người ký cũ.
5. **Khóa / Mở khóa**: cột Khóa → `LOCK` / `UNLOCK`. Dòng đã khóa hiện "Tạm khóa", không sửa, không xóa.
6. **Xóa**: cột Xóa → hỏi xác nhận → `DELETE`. Chỉ người tạo được xóa (TK-328). Từ việc 34483: thứ tự ký đã được dùng thì xóa mềm, chưa dùng thì xóa hẳn (xem bên dưới). Cả hai trường hợp dòng biến mất khỏi lưới.

### Số thứ tự và vị trí ký trong biểu mẫu

- Biểu mẫu đánh dấu ô ký bằng chú thích `$1`, `$2`, `$3`... Khi ký, thư viện ký (`Inventec.Common.SignLibrary`, repo `frontend/common`) tìm ô `$` + `EMR_SIGN.NUM_ORDER` của người đang ký.
- Tạo văn bản theo nghiệp vụ ký trong thư viện ký (form cấu hình người ký `frmCreateEmrBusiness`): `EMR_SIGN.NUM_ORDER` của từng người ký = Số thứ tự của dòng Thứ tự ký (`EMR_FLOW.NUM_ORDER`). Tạo văn bản bằng mã nghiệp vụ ở backend cũng lấy `EMR_FLOW.NUM_ORDER`.
- Ví dụ: nghiệp vụ có Người lập Số thứ tự 1, Thủ kho Số thứ tự 3 → Người lập ký ô `$1`, Thủ kho ký ô `$3`; ô `$2` (nếu biểu mẫu có) không có người ký.
- Trước việc 34483, form trong thư viện ký đánh lại 1, 2, 3 theo thứ tự dòng, nên Thủ kho bị lưu số 2 và ký nhầm vào `$2`.
- Trong form cấu hình người ký: mở lại form giữ số đã chọn; bỏ một dòng thì các dòng còn lại giữ số; người ký thêm tay (không theo thứ tự ký) lấy số lớn nhất + 1; hai dòng trùng số (dữ liệu cũ) hoặc số ≤ 0 thì dòng sau lấy số lớn nhất + 1.
- Đổi Số thứ tự chỉ áp dụng cho văn bản tạo sau khi đổi. Văn bản đã tạo giữ `EMR_SIGN.NUM_ORDER` cũ.

### Xóa thứ tự ký (TK-328, việc 34483)

| Thứ tự ký | Bấm Xóa |
|-----------|---------|
| Do người khác tạo (`CREATOR` khác tài khoản đang đăng nhập, không phân biệt hoa thường) | Nút Xóa mờ, bấm không hiện hộp xác nhận (TK-328). Backend `api/EmrFlow/Delete`, `DeleteList` cũng từ chối, báo "Dữ liệu do người khác tạo" |
| Đang khóa | Nút Xóa mờ. Mở khóa trước rồi mới xóa |
| Do mình tạo, chưa gán người ký, chưa có văn bản ký theo nó | Xóa hẳn bản ghi (như cũ) |
| Do mình tạo, đã gán người ký (`EMR_SIGNER_FLOW`) hoặc đã có văn bản ký theo nó (`EMR_SIGN.FLOW_ID`) | **Xóa mềm**: `IS_DELETE = 1`, `IS_ACTIVE = 0`. Giữ nguyên người ký và lịch sử ký |

Sau khi xóa mềm:

- Không hiện ở lưới Thứ tự ký, ở danh sách nghiệp vụ/người ký của thư viện ký, và không được dùng khi tạo văn bản mới theo mã nghiệp vụ (backend: `EmrFlowFilterQuery`/`EmrFlowViewFilterQuery` mặc định bỏ `IS_DELETE = 1` khi không lọc theo `ID`/`IDs`).
- Văn bản đã tạo trước đó, đang chờ người ở thứ tự này ký, vẫn ký tiếp được (quyền ký đọc người ký theo `FLOW_ID`).
- Lượt ký (`EMR_SIGN`) của văn bản cũ giữ nguyên; API tra theo `ID`/`IDs` vẫn trả bản ghi thứ tự ký đã xóa.
- Số thứ tự và Mã thứ tự của dòng đã xóa dùng lại được cho dòng mới (backend không tính dòng đã xóa khi kiểm tra trùng Số thứ tự; Mã thứ tự không kiểm trùng).

### Điều kiện nghiệp vụ

- Bắt buộc: Mã thứ tự (≤ 6 ký tự), Tên thứ tự (≤ 100 ký tự), Mã nghiệp vụ, Số thứ tự.
- Số thứ tự không trùng trong cùng nghiệp vụ: máy trạm kiểm trước khi lưu ("Xử lý thất bại. Số thứ tự ký đã tồn tại"), backend kiểm lần nữa.
- Phòng ký lấy từ `V_HIS_ROOM`; loại phòng (`ROOM_TYPE_CODE`) lấy theo `HIS_ROOM_TYPE`.
- Dòng đã khóa: nút Sửa tắt, nút Xóa mờ. Dòng người khác tạo: nút Xóa mờ (TK-328).

### Hạn chế đã biết

- Máy trạm kiểm trùng Số thứ tự bằng cache `EMR_FLOW`, nhưng sau Xóa/Khóa/Mở khóa màn chỉ làm mới cache `V_EMR_FLOW`. Vì vậy đặt lại đúng Số thứ tự vừa xóa có thể vẫn báo "Số thứ tự ký đã tồn tại" cho đến khi cache `EMR_FLOW` được làm mới (sau một lần Thêm/Sửa thành công ở màn này, hoặc mở lại HIS). Lỗi có từ trước việc 34483.
- API `DeleteList` (xóa nhiều, màn này không dùng) vẫn chỉ xóa hẳn và báo lỗi với thứ tự ký đã được dùng.

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| EMR_FLOW | Table | Thứ tự ký: FLOW_CODE, FLOW_NAME, BUSINESS_ID, NUM_ORDER, ROOM_CODE, ROOM_NAME, ROOM_TYPE_CODE, IS_TEMP, IS_ACTIVE, IS_DELETE, CREATOR |
| V_EMR_FLOW | View | EMR_FLOW + BUSINESS_CODE, BUSINESS_NAME — nguồn dữ liệu lưới và combo "Chọn mẫu" (`IS_TEMP = 1`) |
| EMR_BUSINESS | Table / Cache | Nghiệp vụ ký (combo Mã nghiệp vụ, nghiệp vụ truyền vào) |
| EMR_SIGNER_FLOW | Table | Người ký gán cho thứ tự ký (chép từ mẫu khi Chọn mẫu) |
| EMR_SIGN | Table | Lượt ký của văn bản: FLOW_ID, NUM_ORDER (= vị trí `$n` trong biểu mẫu) |
| V_HIS_ROOM, HIS_ROOM_TYPE | Cache MOS | Phòng ký, loại phòng ký |
| ACS_USER | Cache | Danh sách tài khoản cho ô lọc Người tạo (TK-328) |

### Quan hệ chính

- EMR_BUSINESS → EMR_FLOW (1-n, qua BUSINESS_ID)
- EMR_FLOW → EMR_SIGNER_FLOW (1-n, qua FLOW_ID)
- EMR_FLOW → EMR_SIGN (1-n, qua FLOW_ID); EMR_DOCUMENT.NEXT_FLOW_ID trỏ tới thứ tự ký kế tiếp của văn bản
- `EMR_FLOW.CREATOR` = `ACS_USER.LOGINNAME` của người tạo

## 4. UI Layout

### Sơ đồ giao diện

```
+------------------------------------------------------------------+------------------------------+
| [Từ khóa tìm kiếm   ] [Người tạo    v x] [Tìm kiếm (Ctrl F)]       | Chọn mẫu:     [mẫu ....  v]  |
+------------------------------------------------------------------+ Mã thứ tự:    [......]       |
| STT | Xóa | Khóa | Mã thứ tự | Tên thứ tự | Mã nghiệp vụ |         | Tên thứ tự:   [...........]  |
| Số thứ tự | Mã phòng ký | Tên phòng ký | Loại phòng ký |           | Mã nghiệp vụ: [nghiệp vụ v]  |
| Trạng thái | Thời gian tạo | Người tạo | Thời gian sửa |           | Số thứ tự:    [   ]          |
| Người sửa                                                        | Phòng ký:     [mã] [tên  v]  |
|                                                                  | [ ] Mẫu thứ tự ký            |
|                                                                  | [Sửa] [Thêm] [Làm lại]       |
+------------------------------------------------------------------+                              |
| Phân trang                                                       |                              |
+------------------------------------------------------------------+------------------------------+
```

Phím tắt: Ctrl S Sửa, Ctrl N Thêm, Ctrl R Làm lại, Ctrl F Tìm kiếm, F2 về ô nhập đầu.

### Controls chính

| Control | Mục đích |
|---------|----------|
| `txtSearch` | Từ khóa |
| `cboCreator` | Người tạo (TK-328), GridLookUpEdit: value/hiển thị `LOGINNAME`, cột LOGINNAME + USERNAME; nút Delete xóa lọc |
| `grdControlEmrFlow` / `grdViewEmrFlow` | Lưới thứ tự ký; cột Xóa `grdColDelete` (`btnDelete` / `btnEnableDelete` khi khóa hoặc người khác tạo), cột Khóa `grdColLock` (`btnLock` / `btnUnLock`) |
| `spNumOder` | Số thứ tự (bắt buộc); sửa được ở chế độ Sửa từ việc 34971 |
| `cboTemp` | Chọn mẫu thứ tự ký (`IS_TEMP = 1`) để chép người ký |
| `chkIsTemp` | Đánh dấu dòng là mẫu thứ tự ký |
| `txtFlowCode`, `txtFlowName` | Mã thứ tự, Tên thứ tự |
| `cboBusinessID`, `cboRoomCode` + `txtRoomCode` | Nghiệp vụ, phòng ký |
| `ucPaging2` | Phân trang |

## 5. API Endpoints

| Action | URI | Consumer | Filter / Body |
|--------|-----|----------|---------------|
| Lấy danh sách | `EMR.URI.EmrFlow.GET_VIEW` | EmrConsumer | `EmrFlowViewFilter` (BUSINESS_ID, KEY_WORD, CREATOR, ORDER MODIFY_TIME DESC) |
| Danh sách mẫu | `EMR.URI.EmrFlow.GET_VIEW` | EmrConsumer | `EmrFlowViewFilter` (IS_TEMP = 1) |
| Nghiệp vụ ký | `EMR.URI.EmrBusiness.GET` | EmrConsumer | `EmrBusinessFilter` (IS_ACTIVE = 1) |
| Thêm | `EMR.URI.EmrFlow.CREATE_TEMP` | EmrConsumer | `EmrFlowTempSDO` (EmrFlow, flowIdTemp) |
| Sửa | `EMR.URI.EmrFlow.UPDATE_TEMP` | EmrConsumer | `EmrFlowTempSDO` |
| Khóa / Mở khóa | `EMR.URI.EmrFlow.LOCK` / `UNLOCK` | EmrConsumer | `V_EMR_FLOW` của dòng |
| Xóa | `EMR.URI.EmrFlow.DELETE` | EmrConsumer | `long` ID — backend kiểm người tạo (TK-328); `EmrFlowTruncateBehaviorId`: đã dùng thì xóa mềm, chưa dùng thì xóa hẳn (việc 34483) |

Từ việc 34483, `GET` / `GET_VIEW` của EMR_FLOW không lọc theo `ID`/`IDs` thì không trả bản ghi `IS_DELETE = 1`.

## 6. Dependencies

### Library Plugins

| Library | Mục đích |
|---------|----------|
| `Inventec.UC.Paging` (`ucPaging2`) | Phân trang lưới |
| `HIS.Desktop.LocalStorage.BackendData` (`BackendDataWorker`) | Cache `EMR_FLOW`, `V_EMR_FLOW`, `EMR_BUSINESS`, `V_HIS_ROOM`, `HIS_ROOM_TYPE`, `ACS_USER` |
| `Inventec.Desktop.CustomControl` | Control tùy biến (HintPath tới `Common\Inventec.Desktop\Inventec.Desktop.CustomControl\obj\Debug`, build project này trước) |
| `Inventec.UC.Login` (`ClientTokenManagerStore`) + `Inventec.Token.ClientSystem` | Lấy loginname đang đăng nhập để bật/tắt nút xóa (TK-328) |
| `ACS.EFMODEL` | Kiểu ACS_USER (TK-328) |

### Inter-Plugin

| Plugin | Quan hệ |
|--------|---------|
| `EMR.Desktop.Plugins.EmrBusiness` | Mở màn này, truyền `EMR_BUSINESS` của dòng nghiệp vụ |
| Thư viện ký `Inventec.Common.SignLibrary` (`frontend/common`) | Đọc `EMR_FLOW` khi chọn nghiệp vụ ký và cấu hình người ký cho văn bản; gán `NUM_ORDER` cho từng người ký |

## 7. Print

Không có.

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 06/2024 | — | Có sẵn khi đưa mã nguồn lên git (HIS.DESKTOP 2.317.0) |
| 12/04/2025 | Tran Dang | Việc 4629: sửa chức năng nghiệp vụ ký, thứ tự ký — bổ sung thông tin khoa |
| 29/01/2026 | Hieu | Việc 34971: sửa chức năng Thứ tự ký — cho sửa Số thứ tự ở chế độ Sửa (bỏ khóa `spNumOder.ReadOnly`, kiểm trùng Số thứ tự cả khi Sửa), thêm cột Khóa trên lưới |
| 10/12/2026 | phuongnm | **TK-328 (BV Bạch Mai)** — Thêm ô lọc **Người tạo** (`cboCreator`, ACS_USER) cạnh ô tìm kiếm, `filter.CREATOR` trong lọc lưới; chọn người tạo thì tải lại lưới khi đóng danh sách, nút x xóa lọc và tải lại. Nút **Xóa** chỉ bật khi dòng đang hoạt động và `CREATOR` = tài khoản đăng nhập. csproj thêm tham chiếu ACS.EFMODEL, Inventec.UC.Login, Inventec.Token.ClientSystem. Đi cùng MR backend/emr cùng nhánh (API xóa chỉ cho người tạo). Lập tài liệu module này. |
| 11/12/2026 | tungpd | Việc 34483: không sửa plugin; sửa ở backend và thư viện ký (nhánh `feature/34483-thu-tu-ky-xoa-va-vi-tri-ky`). (1) `backend/emr`: Xóa thứ tự ký đã được dùng (đã gán người ký hoặc đã có văn bản ký theo nó) thì xóa mềm `IS_DELETE = 1`, `IS_ACTIVE = 0` thay vì báo lỗi; danh sách mặc định ẩn bản ghi đã xóa. (2) `frontend/common` thư viện ký: số thứ tự người ký khi tạo văn bản theo nghiệp vụ lấy đúng Số thứ tự đã thiết lập, không đánh lại 1, 2, 3 — người thứ tự 3 ký vào `$3` (trước đây nhảy vào `$2`). Bổ sung tài liệu (gộp với bản TK-328 khi đưa vào release). |
| 15/12/2026 | phuongnm | **TK-328 sửa lỗi test lần 1** — Ô Người tạo cùng mẫu code với Nghiệp vụ ký nên có cùng lỗi tiềm ẩn: sau khi ô đã giữ giá trị và rời ô một lần (vd bấm vào lưới), bấm x rồi rời ô thì GridLookUpEdit trả lại người tạo cũ (`OldEditValue`); xóa trắng chữ cũng không bỏ được lọc. Sửa giống Nghiệp vụ ký: `AllowNullInput = True`, `ProcessNewValue` cho chữ rỗng = bỏ lọc, gom tải lại vào `ReloadWhenCreatorFilterChanged`. Backend: kiểm tra người tạo chuyển sang `EmrFlowTruncateBehaviorId/ListId` (nhánh `api/EmrFlow/Delete`, `DeleteList` thực sự gọi), đặt trước nhánh xóa mềm của việc 34483. |

## 9. Test Cases

### Tạo mới

- [ ] Nhập Mã thứ tự, Tên thứ tự, Mã nghiệp vụ, Số thứ tự, Phòng ký → Thêm → dòng mới có Người tạo = tài khoản đang đăng nhập.
- [ ] Tích Mẫu thứ tự ký → Thêm → mẫu xuất hiện trong ô Chọn mẫu.
- [ ] Chọn mẫu → nạp đúng các bước ký của mẫu.

### Lọc theo người tạo (TK-328)

- [ ] Mở từ Nghiệp vụ ký → chọn Người tạo → lưới chỉ còn bước ký của nghiệp vụ đó do người đó tạo.
- [ ] Bấm x trên ô Người tạo → hiện lại mọi người tạo.
- [ ] Chọn người tạo → bấm vào lưới → bấm x → bấm Tìm kiếm (Ctrl F): ô vẫn trống, lưới vẫn đủ mọi người tạo.
- [ ] Đang lọc theo người tạo → xóa trắng chữ trong ô → bấm ra ngoài (hoặc Tìm kiếm): ô trống, lưới hiện mọi người tạo.

### Việc 34483 - Ký đúng vị trí theo Số thứ tự

- [ ] Nghiệp vụ có Người lập Số thứ tự 1, Thủ kho Số thứ tự 3; biểu mẫu có `$1`, `$2`, `$3` → tạo văn bản theo nghiệp vụ → Người lập ký vào `$1`, Thủ kho ký vào `$3` (không vào `$2`)
- [ ] Mở lại form cấu hình người ký của văn bản đó → số thứ tự vẫn là 1 và 3
- [ ] Trong form cấu hình người ký, bỏ dòng Người lập → dòng Thủ kho vẫn số 3
- [ ] Thêm người ký tay (ngoài thứ tự ký) → nhận số lớn nhất + 1
- [ ] Nghiệp vụ có Số thứ tự liên tục 1, 2, 3 → ký đúng `$1`, `$2`, `$3` như trước
- [ ] Sửa Số thứ tự của Thủ kho từ 3 thành 2 → văn bản tạo mới ký vào `$2`; văn bản tạo trước khi sửa vẫn chờ ký ở `$3`

### Xóa (TK-328, việc 34483)

- [ ] Dòng do người khác tạo → nút X mờ, bấm không hiện hộp xác nhận.
- [ ] Gọi `api/EmrFlow/Delete` với bản ghi của người khác → báo "Dữ liệu do người khác tạo", không xóa.
- [ ] Thứ tự ký do mình tạo, chưa gán người ký → Xóa → mất khỏi lưới, bản ghi bị xóa hẳn
- [ ] Thứ tự ký do mình tạo, đã gán người ký → Xóa → thành công, mất khỏi lưới; DB: `IS_DELETE = 1`, `IS_ACTIVE = 0`, `EMR_SIGNER_FLOW` giữ nguyên
- [ ] Thứ tự ký đã có văn bản ký → Xóa → thành công; xem lịch sử ký của văn bản cũ vẫn đủ người ký
- [ ] Văn bản đang chờ người ở thứ tự vừa xóa ký → người đó vẫn ký được
- [ ] Tạo văn bản mới theo nghiệp vụ đó → không còn thứ tự ký đã xóa
- [ ] Thứ tự ký đang khóa → nút Xóa mờ, không xóa được
- [ ] Thêm thứ tự ký mới dùng lại Số thứ tự của dòng đã xóa (sau khi mở lại HIS) → lưu được

### Sửa / Khóa

- [ ] Bấm dòng → nạp dữ liệu lên form; sửa → Sửa → lưới cập nhật.
- [ ] Chọn dòng → sửa Số thứ tự sang số chưa dùng → lưu thành công, lưới cập nhật
- [ ] Sửa Số thứ tự trùng dòng khác cùng nghiệp vụ → "Xử lý thất bại. Số thứ tự ký đã tồn tại"
- [ ] Khóa → dòng "Tạm khóa", nút Sửa tắt; Mở khóa → trở lại bình thường
