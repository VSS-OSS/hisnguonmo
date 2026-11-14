# Đa ngôn ngữ

> Phạm vi: chọn ngôn ngữ, kho chuỗi nhãn và thông báo, dịch dữ liệu danh mục, đổi ngôn ngữ trong phiên · Nguồn chính: `Common/Inventec.Desktop/Inventec.Desktop.Common.LanguageManager/`, `Common/Inventec.Common/Inventec.Common.Resource/`, `HIS/HIS.Desktop.LibraryMessage/`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/` · Mức xác minh: Đã đọc code (các điểm chưa chứng minh được gom ở mục 8)

## 1. Mục đích và phạm vi

File này đặc tả cách client hiển thị chữ theo ngôn ngữ người dùng chọn:

- ngôn ngữ được chọn và ghi nhớ ở đâu, mặc định là gì;
- bốn nguồn chuỗi theo ngôn ngữ: nhãn màn hình, thông báo dùng chung, thông báo riêng của module, bản dịch dữ liệu danh mục lấy từ backend;
- quy ước đặt khóa, cách tra chuỗi, cách xử lý khi tra không được;
- điều gì xảy ra khi đổi ngôn ngữ trong phiên.

Không thuộc phạm vi: nội dung mẫu in (xem [08-print-pipeline.md](08-print-pipeline.md)), cơ chế cache danh mục nói chung (xem [06-data-cache.md](06-data-cache.md)), luồng đăng nhập đầy đủ (xem [02-bootstrap-login-session.md](02-bootstrap-login-session.md)).

## 2. Khái niệm

Thuật ngữ chung xem [00-index.md mục 5](00-index.md#5-thuật-ngữ). Các thuật ngữ riêng của chủ đề này:

| Thuật ngữ | Định nghĩa |
|-----------|------------|
| Ngôn ngữ client | Một trong ba mã cố định mà client tự biết: `vi`, `en`, `my` (Myanmar). Quyết định chuỗi hiển thị và quy ước định dạng |
| Mã ngôn ngữ backend | Mã ngôn ngữ gửi kèm mỗi request, viết hoa (`VI`, `EN`, `MY`) |
| Kho chuỗi | Tập cặp khóa → chuỗi cho **một** ngôn ngữ. Mỗi chủ sở hữu (shell, module, thành phần UI dùng chung) có kho riêng cho từng ngôn ngữ |
| Kho nhãn | Kho chuỗi chứa nhãn giao diện: tiêu đề, nút, cột, gợi ý nhập, tooltip |
| Kho thông báo dùng chung | Kho thông báo của toàn hệ thống, định danh bằng một danh sách mã thông báo cố định |
| Kho thông báo module | Kho thông báo riêng của một module, định danh bằng khóa chuỗi |
| Bộ tra chuỗi | Hàm nhận (khóa, kho, ngôn ngữ) và trả về chuỗi; nuốt mọi lỗi |
| Bảng dịch dữ liệu | Bảng backend (`SDA_TRANSLATE`) ghi đè giá trị một cột của bản ghi danh mục theo ngôn ngữ |
| Ngôn ngữ cơ sở | Ngôn ngữ có `IS_BASE = 1` trong danh mục ngôn ngữ backend (`SDA_LANGUAGE`). Dữ liệu danh mục gốc được lưu bằng ngôn ngữ này nên không cần dịch |
| Kho cài đặt cục bộ | Nơi lưu cài đặt theo người dùng trên máy trạm, tồn tại qua các lần chạy |

## 3. Đặc tả hành vi

### 3.1 Bốn nguồn chuỗi theo ngôn ngữ

| # | Nguồn | Chủ sở hữu | Định danh | Ngôn ngữ áp dụng |
|---|-------|-----------|-----------|------------------|
| N1 | Kho nhãn | Shell, từng module, từng thành phần UI dùng chung | Khóa chuỗi `{Màn hình}.{Thành phần}.{Thuộc tính}` | Ngôn ngữ client |
| N2 | Kho thông báo dùng chung | Thư viện thông báo hệ thống (một bản cho mọi module) | Mã thông báo trong danh sách cố định | Ngôn ngữ client |
| N3 | Kho thông báo module | Shell và từng module | Khóa chuỗi, thường có tiền tố module | Ngôn ngữ client |
| N4 | Bảng dịch dữ liệu | Backend SDA | (ngôn ngữ, bảng, cột tìm, giá trị tìm) → (cột ghi đè, giá trị mới) | Ngôn ngữ backend khớp với ngôn ngữ client |

Ngoài bốn nguồn trên còn hai chỗ chữ theo ngôn ngữ **không** nằm trong kho chuỗi:

- Chữ trên bốn nút của hộp thoại hệ thống (Đồng ý / Hủy bỏ / Có / Không) được gán cứng theo từng ngôn ngữ trong bộ quản lý ngôn ngữ.
- Tiêu đề cửa sổ shell lấy từ cấu hình toàn viện, mỗi ngôn ngữ một khóa cấu hình riêng (xem [07-configuration.md](07-configuration.md)).

### 3.2 Luồng tổng: chọn ngôn ngữ → áp dụng → nạp kho → gán nhãn

```mermaid
flowchart TD
    start(["Khởi động client"]) --> readLocal["Đọc mã ngôn ngữ từ kho cài đặt cục bộ"]
    readLocal --> known{"Mã là vi, en hoặc my?"}
    known -- "Có" --> applyA["Áp dụng ngôn ngữ đó"]
    known -- "Không hoặc rỗng" --> applyVi["Áp dụng vi (mặc định)"]
    applyA --> savedSession
    applyVi --> savedSession{"Có phiên đã lưu và còn hiệu lực?"}
    savedSession -- "Có" --> restoreCode["Khôi phục phiên: đặt mã ngôn ngữ backend từ kho cục bộ"]
    savedSession -- "Không" --> loginUi["Màn hình đăng nhập: tải danh sách ngôn ngữ đang hoạt động từ backend"]
    loginUi --> preselect["Chọn sẵn: mã trong kho cục bộ, nếu không có thì ngôn ngữ cơ sở, nếu không có thì phần tử đầu"]
    preselect --> userPick["Người dùng chọn ngôn ngữ và đăng nhập"]
    userPick --> loginOk{"Đăng nhập thành công?"}
    loginOk -- "Không" --> userPick
    loginOk -- "Có" --> applyLogin["Áp dụng ngôn ngữ đã chọn (mã lạ quy về vi), ghi lại kho cục bộ"]
    applyLogin --> reqCode["Đặt mã ngôn ngữ backend = mã đã chọn, viết hoa"]
    reqCode --> translate
    restoreCode --> translate["Xác định ngôn ngữ backend theo ngôn ngữ client; nếu không phải ngôn ngữ cơ sở thì tải bảng dịch dữ liệu"]
    translate --> menu["Dựng menu: tên module và nhóm module đã dịch"]
    menu --> openScreen["Người dùng mở một màn hình"]
    openScreen --> bindStore["Màn hình gắn với kho nhãn của chủ sở hữu"]
    bindStore --> assign["Với mỗi thành phần: tra khóa theo ngôn ngữ client, gán vào nhãn"]
    assign --> lookupFail{"Tra lỗi?"}
    lookupFail -- "Có" --> empty["Nhãn nhận chuỗi rỗng, ghi cảnh báo"]
    lookupFail -- "Không" --> shown["Hiển thị nhãn đã dịch"]
```

Các bước chính:

| Bước | Input | Output | Xử lý lỗi |
|------|-------|--------|-----------|
| B1. Khởi tạo ngôn ngữ khi chạy | Mã trong kho cài đặt cục bộ | Ngôn ngữ client hiện hành | Mã lạ hoặc rỗng → `vi`. Lỗi đọc → ghi lỗi, ngôn ngữ chưa đặt; lần tra đầu tiên sẽ tự đặt `vi` |
| B2. Áp dụng một ngôn ngữ | Mã `vi`/`en`/`my` | (a) ghi mã vào kho cục bộ; (b) đặt quy ước định dạng mặc định theo mã; (c) đặt chữ cho bốn nút hộp thoại hệ thống | Lỗi khi đặt quy ước định dạng chỉ ghi cảnh báo, các bước còn lại vẫn giữ |
| B3. Chọn ở màn hình đăng nhập | Danh sách ngôn ngữ `IS_ACTIVE = 1` từ backend, mã trong kho cục bộ | Mã ngôn ngữ người dùng chọn (viết thường) | Không chọn được → `vi` |
| B4. Sau đăng nhập mới | Mã đã chọn | B2 với mã đó; mã ngôn ngữ backend = mã đã chọn viết hoa, **không** quy đổi | Mã ngoài ba mã client → chuỗi client dùng `vi`, nhưng mã backend vẫn là mã gốc |
| B4'. Khôi phục phiên đã lưu (bỏ qua màn hình đăng nhập) | Mã trong kho cục bộ | Mã ngôn ngữ backend = mã trong kho cục bộ viết hoa | — |
| B5. Chuẩn bị dịch dữ liệu (cả hai nhánh trên) | Ngôn ngữ client | Bản ghi ngôn ngữ backend có mã khớp; bảng dịch dữ liệu nếu không phải ngôn ngữ cơ sở; nếu ngôn ngữ backend đổi so với lần trước thì bỏ menu đã dựng | Không tìm thấy ngôn ngữ backend khớp → coi như không dịch dữ liệu |
| B6. Gán nhãn khi mở màn hình | Kho nhãn của chủ sở hữu, ngôn ngữ client | Nhãn của mọi thành phần có chữ | Tra lỗi → chuỗi rỗng, không chặn màn hình |

### 3.3 Tra thông báo dùng chung (N2)

```mermaid
flowchart LR
    caller["Module cần một thông báo"] --> code["Mã thông báo + tham số tùy chọn"]
    code --> cache{"Đã có trong bộ nhớ đệm theo (ngôn ngữ, mã)?"}
    cache -- "Có" --> fmt
    cache -- "Không" --> pick["Chọn bảng thông báo của ngôn ngữ client"]
    pick --> found{"Mã có trong bảng?"}
    found -- "Có" --> text["Lấy chuỗi"]
    found -- "Không" --> dflt["Dùng chuỗi mặc định HIS00001"]
    text --> store["Lưu vào bộ nhớ đệm"]
    dflt --> store
    store --> fmt{"Có tham số?"}
    fmt -- "Không" --> out["Trả chuỗi"]
    fmt -- "Có" --> fill["Thay các chỗ giữ chỗ đánh số bằng tham số"]
    fill --> fillOk{"Thay thành công?"}
    fillOk -- "Có" --> out
    fillOk -- "Không" --> raw["Trả chuỗi gốc chưa thay, ghi lỗi"]
```

Thông báo dùng chung được dùng theo ba cách:

| Cách dùng | Hành vi |
|-----------|---------|
| Lấy chuỗi | Trả chuỗi theo ngôn ngữ client, có thể kèm tham số |
| Thêm vào danh sách thông báo của tham số chung | Nối vào cuối danh sách thông báo gửi về màn hình (xem [04-backend-communication.md](04-backend-communication.md)) |
| Đặt kết quả xử lý | Chèn "thành công" hoặc "thất bại" vào **đầu** danh sách thông báo |

Khi gộp danh sách thông báo để hiển thị, nếu có mã sự cố thì nối thêm dòng "Mã sự cố: …". Tiền tố "Mã sự cố" này luôn là tiếng Việt, không theo ngôn ngữ client.

### 3.4 Tra thông báo module (N3)

Module khai báo một hàm truy cập cho mỗi thông báo riêng. Mỗi hàm gọi bộ tra chuỗi với (khóa, kho thông báo của module, ngôn ngữ client). Lỗi → chuỗi rỗng, ghi cảnh báo. Không có bộ nhớ đệm riêng ở tầng này. Định dạng tham số do module tự làm.

### 3.5 Dịch dữ liệu danh mục (N4)

```mermaid
flowchart TD
    get["Đọc một danh sách danh mục qua cache danh mục"] --> allowed{"Kiểu thực thể nằm trong danh sách được dịch?"}
    allowed -- "Không" --> keep["Giữ nguyên"]
    allowed -- "Có" --> base{"Ngôn ngữ backend hiện hành là ngôn ngữ cơ sở?"}
    base -- "Có" --> keep
    base -- "Không" --> rows["Lấy các dòng bảng dịch có LANGUAGE_ID và TABLE_NAME khớp"]
    rows --> each["Với mỗi bản ghi danh mục và mỗi dòng dịch"]
    each --> match{"Ít nhất một cặp (cột tìm, giá trị tìm) khớp và cột ghi đè tồn tại?"}
    match -- "Có" --> write["Ghi UPDATE_DATA_VALUE vào cột UPDATE_COLUMN_NAME trên bản ghi trong bộ nhớ"]
    match -- "Không" --> skip["Bỏ qua dòng dịch"]
```

- Việc dịch nằm ngay trong đường đọc của cache danh mục, nên mọi module đọc danh mục được dịch đều nhận dữ liệu đã dịch.
- Danh sách thực thể được dịch là danh sách cố định trong client (bảng ở mục 4.4).
- Bản ghi ngôn ngữ backend hiện hành được xác định một lần, khớp theo mã ngôn ngữ client (không phân biệt hoa thường), rồi giữ trong bộ nhớ. Giá trị này chỉ được xóa và xác định lại ở B5, tức là sau đăng nhập mới hoặc khi khôi phục phiên.

### 3.6 Đổi ngôn ngữ trong phiên

```mermaid
flowchart TD
    pickLang["Người dùng chọn ngôn ngữ trên thanh trạng thái của shell"] --> apply["Áp dụng ngôn ngữ (B2), ghi kho cục bộ"]
    apply --> relabel["Gán lại nhãn shell và tiêu đề cửa sổ theo ngôn ngữ mới"]
    relabel --> menu["Dựng lại menu"]
    menu --> close["Đóng toàn bộ tab module đang mở"]
    close --> reopen["Module mở sau đó gán nhãn theo ngôn ngữ mới"]
```

- Màn hình đang mở không được gán lại nhãn tại chỗ. Shell đóng hết tab, và người dùng phải mở lại module.
- Luồng này **không** đặt lại mã ngôn ngữ backend và **không** xác định lại ngôn ngữ backend cho bảng dịch dữ liệu. Hai giá trị này giữ như lúc đăng nhập cho tới B4/B4' và B5 của lần đăng nhập sau.
- Kho cục bộ đã được ghi mã mới, nên lần khởi động sau sẽ dùng ngôn ngữ mới.

## 4. Contract dữ liệu / giao diện

### 4.1 Ngôn ngữ client

| Mã client | Mã backend | Tên hiển thị trên menu đổi ngôn ngữ | Chữ nút hộp thoại (OK / Cancel / Yes / No) |
|-----------|-----------|------------------------------------|--------------------------------------------|
| `vi` | `VI` | Lấy từ kho thông báo của shell | Đồng ý / Hủy bỏ / Có / Không |
| `en` | `EN` | Lấy từ kho thông báo của shell | OK / Cancel / Yes / No |
| `my` | `MY` | Lấy từ kho thông báo của shell | Chữ Myanmar gán cứng |

Kho cài đặt cục bộ lưu mã client viết thường dưới khóa `Language`, trong nhánh riêng của công ty và mã ứng dụng (cùng nhánh với các cài đặt người dùng khác, xem [07-configuration.md](07-configuration.md)).

### 4.2 Quy ước khóa kho nhãn (N1)

| Dạng khóa | Ví dụ | Ghi chú |
|-----------|-------|---------|
| `{Màn hình}.{Thành phần}.{Thuộc tính}` | `frmMain.bbtnClose.Caption` | Dạng chính. `{Thuộc tính}` thường là `Text`, `Caption`, `ToolTip`, `NullText`, `NullValuePrompt`, `FindNullPrompt` |
| `{Màn hình}.{Thành phần}.{Nhóm}.{Thuộc tính}` | `frmPatientInfo.cboCareer.Properties.NullText` | Thuộc tính lồng của thành phần |
| `{Màn hình}.Text` | `frmCheckBedRoom.Text` | Tiêu đề màn hình |
| `IVT_LANGUAGE_KEY__{MÀN_HÌNH}__{THÀNH_PHẦN}` | `IVT_LANGUAGE_KEY__FRM_INVOICE_CREATE__BTN_NEW` | Dạng cũ, chữ hoa nối bằng `__` |

- `{Màn hình}` là một chuỗi tiền tố trong kho của chủ sở hữu. Nó không bắt buộc trùng tên màn hình thật (có module dùng tiền tố của màn hình gốc mà nó được sao ra).
- Khóa chỉ cần duy nhất **trong** kho của một chủ sở hữu. Hai module có thể dùng trùng khóa mà không xung đột.

### 4.3 Quy ước khóa thông báo

| Kho | Định danh | Ví dụ |
|-----|-----------|-------|
| N2 thông báo dùng chung | Tên mã thông báo, PascalCase không dấu theo nghĩa tiếng Việt | `TruongDuLieuBatBuoc`, `TieuDeCuaSoThongBaoLaThongBao`, `HeThongTBKQXLYCCuaFrontendThanhCong` |
| N3 thông báo module | Tên ngắn, hoặc `Plugin_{Module}__{TênThôngBáo}` | `Plugin_AssignService__KhongChonPhongXuLyDichVu`, `XuLyThatBai` |
| N3 thông báo của shell | Như trên, hoặc tiền tố `Desktop.Resources.Common.Lang.` | `Desktop.Resources.Common.Lang.Caption.Vi` |

Chuỗi có tham số dùng chỗ giữ chỗ đánh số `{0}`, `{1}`… Ví dụ thông báo dùng chung "Có sự cố xảy ra khi tải chức năng {0}…".

Danh sách mã N2 là danh sách đóng, phiên bản hiện tại có 74 mã. Mỗi ngôn ngữ có một bảng ánh xạ mã → chuỗi riêng. Ba bảng này **không** phủ đủ 74 mã (xem mục 8). Mã không có trong bảng của ngôn ngữ hiện hành trả về chuỗi `HIS00001`.

### 4.4 Bảng dịch dữ liệu (N4)

Danh mục ngôn ngữ backend lấy qua `api/SdaLanguage/Get`, lọc `IS_ACTIVE = 1`.

| Trường `SDA_LANGUAGE` | Vai trò |
|----------------------|---------|
| `ID` | Khóa để lọc bảng dịch |
| `LANGUAGE_CODE` | Khớp với mã ngôn ngữ client (không phân biệt hoa thường) |
| `LANGUAGE_NAME` | Tên hiển thị trên màn hình đăng nhập |
| `IS_BASE` | `1` = ngôn ngữ cơ sở, không dịch |

| Trường `SDA_TRANSLATE` | Vai trò |
|-----------------------|---------|
| `LANGUAGE_ID` | Ngôn ngữ đích |
| `TABLE_NAME` | Tên thực thể danh mục, ví dụ `HIS_GENDER`, `V_HIS_ROOM` |
| `FIND_COLUMN_NAME_ONE`, `FIND_DATA_CODE_ONE` | Cặp điều kiện tìm thứ nhất |
| `FIND_COLUMN_NAME_TWO`, `FIND_DATA_CODE_TWO` | Cặp điều kiện tìm thứ hai |
| `UPDATE_COLUMN_NAME` | Cột bị ghi đè |
| `UPDATE_DATA_VALUE` | Giá trị đã dịch |

Thực thể được dịch: `ACS_MODULE`, `ACS_MODULE_GROUP`, `HIS_ROOM_TYPE`, `V_HIS_ROOM`, `HIS_TRANSACTION_TYPE`, `HIS_TREATMENT_RESULT`, `HIS_DEPARTMENT`, `HIS_TREATMENT_TYPE`, `HIS_EXP_MEST_STT`, `HIS_GENDER`, `HIS_IMP_MEST_STT`, `HIS_PAY_FORM`, `HIS_SERVICE_REQ_STT`, `HIS_EXP_MEST_TYPE`, `HIS_MILITARY_RANK`.

### 4.5 Bộ tra chuỗi

| | |
|---|---|
| Input | khóa (chuỗi), kho chuỗi, ngôn ngữ client |
| Output | chuỗi đã dịch, hoặc rỗng |
| Lỗi | Không ném lỗi ra ngoài. Ghi cảnh báo kèm khóa, trả rỗng |

## 5. Quy tắc và bất biến

| # | Quy tắc |
|---|---------|
| Q1 | Client chỉ hỗ trợ ba ngôn ngữ `vi`, `en`, `my`. Mọi mã khác đều quy về `vi` khi chọn chuỗi client |
| Q2 | Ngôn ngữ mặc định là `vi`, dùng khi kho cục bộ trống, khi mã lạ và khi tra chuỗi lúc ngôn ngữ chưa được đặt |
| Q3 | Ngôn ngữ đã áp dụng luôn được ghi lại vào kho cài đặt cục bộ, nên lần chạy sau dùng lại |
| Q4 | Ngôn ngữ client đồng thời là quy ước định dạng mặc định (số, ngày) của tiến trình |
| Q5 | Bộ tra chuỗi chỉ tra đúng ngôn ngữ đang chọn. Tầng ứng dụng không thử lại bằng ngôn ngữ khác khi tra lỗi |
| Q6 | Tra lỗi không bao giờ chặn màn hình: nhãn hoặc thông báo nhận chuỗi rỗng, lỗi được ghi cảnh báo |
| Q7 | Mã thông báo dùng chung không có trong bảng của ngôn ngữ hiện hành trả `HIS00001`. Kết quả này được giữ trong bộ nhớ đệm như một chuỗi bình thường |
| Q8 | Thay tham số thất bại thì trả chuỗi gốc chưa thay, không trả rỗng |
| Q9 | Mỗi chủ sở hữu (shell, module, thành phần UI dùng chung) có kho nhãn riêng và kho thông báo riêng cho từng ngôn ngữ. Khóa chỉ cần duy nhất trong kho đó |
| Q10 | Nhãn được gán một lần khi màn hình nạp. Đổi ngôn ngữ trong phiên đóng mọi tab module thay vì gán lại nhãn tại chỗ |
| Q11 | Dữ liệu danh mục chỉ được dịch khi ngôn ngữ backend hiện hành không phải ngôn ngữ cơ sở, và chỉ cho các thực thể trong danh sách ở mục 4.4 |
| Q12 | Một dòng dịch được áp dụng khi **ít nhất một** cặp (cột tìm, giá trị tìm) khớp và cột ghi đè tồn tại trên bản ghi |
| Q13 | Mã ngôn ngữ backend gửi kèm request chỉ được đặt khi đăng nhập mới (B4) hoặc khôi phục phiên (B4'), không đổi khi đổi ngôn ngữ trong phiên. Khi đăng nhập mới, mã này là mã người dùng chọn, không bị quy về ba mã client |
| Q14 | Chữ bốn nút hộp thoại hệ thống và tiền tố "Mã sự cố" không nằm trong kho chuỗi. Bản viết lại cần đưa chúng vào kho nếu muốn dịch đầy đủ |

## 6. Hiện thực hiện tại (C#)

### 6.1 Thành phần

| Thành phần | File | Vai trò |
|-----------|------|---------|
| `LanguageManager` | `Common/Inventec.Desktop/Inventec.Desktop.Common.LanguageManager/LanguageManager.cs:26` | Giữ ngôn ngữ client và `CultureInfo`, đọc/ghi registry |
| `RegistryConstant` | `Common/Inventec.Desktop/Inventec.Desktop.Common.LanguageManager/RegistryConstant.cs:22` | Đường dẫn registry `HKCU\SOFTWARE\INVENTEC\{Inventec.Desktop.ApplicationCode}`, khóa `Language` |
| `NewLocalizerDX` | `Common/Inventec.Desktop/Inventec.Desktop.Common.LanguageManager/NewLocalizerDX.cs:27` | Thay chữ 4 nút của `XtraMessageBox` |
| `MessageBoxManager` | `Common/Inventec.Desktop/Inventec.Desktop.Common.LanguageManager/MessageBoxManager.cs:149` | Hook Win32 đổi chữ nút của `MessageBox` chuẩn |
| `Inventec.Common.Resource.Get` | `Common/Inventec.Common/Inventec.Common.Resource/Get.cs:24` | Bộ tra chuỗi bọc `ResourceManager.GetString` |
| `HIS.Desktop.LibraryMessage` | `HIS/HIS.Desktop.LibraryMessage/MessageUtil.cs:26` | Kho thông báo dùng chung (N2) |
| Kho nhãn và thông báo của shell | `HIS/HIS.Desktop/Resources/ResourceLanguageManager.cs:10`, `HIS/HIS.Desktop/Resources/ResourceCommon.cs:11` | Giữ các `ResourceManager` của shell |
| `TranslateDataWorker`, `TranslateWorker` | `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Translate/TranslateDataWorker.cs:32`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/TranslateWorker.cs:26` | Dịch dữ liệu danh mục (N4) |

### 6.2 Nguồn cho từng khẳng định ở mục 3–5

| Khẳng định | Nguồn |
|-----------|-------|
| Ba ngôn ngữ `vi`/`en`/`my`, tên "Myanmar" (Q1, 4.1) | `Common/Inventec.Desktop/Inventec.Desktop.Common.LanguageManager/LanguageManager.cs:28`, `:35`–`:40` |
| B1: đọc registry, mã lạ → `vi` (Q2) | `Common/Inventec.Desktop/Inventec.Desktop.Common.LanguageManager/LanguageManager.cs:45`, `:50`, `:63`–`:66` |
| Tra lúc chưa có ngôn ngữ thì tự đặt `vi` (Q2) | `Common/Inventec.Desktop/Inventec.Desktop.Common.LanguageManager/LanguageManager.cs:161`–`:163`, `:226`–`:228` |
| B2 (a): ghi registry (Q3) | `Common/Inventec.Desktop/Inventec.Desktop.Common.LanguageManager/LanguageManager.cs:120`, `:133`, `:146` |
| B2 (b): đặt `CurrentCulture` và `DefaultThreadCurrentCulture`; `CurrentUICulture` bị comment (Q4) | `Common/Inventec.Desktop/Inventec.Desktop.Common.LanguageManager/LanguageManager.cs:99`–`:102`, lỗi chỉ Warn ở `:106` |
| B2 (c): chữ nút hộp thoại gán cứng (4.1, Q14) | `Common/Inventec.Desktop/Inventec.Desktop.Common.LanguageManager/LanguageManager.cs:122`–`:127`, `:135`–`:140`, `:148`–`:153`; `Common/Inventec.Desktop/Inventec.Desktop.Common.LanguageManager/NewLocalizerDX.cs:29`–`:39` |
| Khóa registry `Language`, nhánh `INVENTEC` + mã ứng dụng (4.1) | `Common/Inventec.Desktop/Inventec.Desktop.Common.LanguageManager/RegistryConstant.cs:24`–`:29` |
| Thứ tự khởi động: hook hộp thoại, `LanguageManager.Init`, kho của shell | `HIS/HIS.Desktop/Program.cs:154`, `:155`, `:159`; `HIS/HIS.Desktop/Base/ResouceManager.cs:30`–`:31` |
| B3: danh sách ngôn ngữ `IS_ACTIVE = 1` từ `api/SdaLanguage/Get` | `Common/Inventec.UC/Inventec.UC.Login/Sda/SdaLanguageGet.cs:50`–`:51`; `HIS/HIS.Desktop.ApiConsumer/SdaRequestUriStore.cs:43` |
| B3: hiển thị `LANGUAGE_NAME`, giá trị `LANGUAGE_CODE` | `Common/Inventec.UC/Inventec.UC.Login/Design/Template3/Template3.cs:138`–`:145` |
| B3: chọn sẵn theo registry, rồi `IS_BASE = 1`, rồi phần tử đầu | `Common/Inventec.UC/Inventec.UC.Login/Design/Template3/Template3.cs:188`–`:204` |
| B3: mã gửi đi viết thường, mặc định `vi` | `Common/Inventec.UC/Inventec.UC.Login/Design/Template3/Template3Plus_ButtonsEvent.cs:41` |
| Shell dùng mẫu đăng nhập `TEMPLATE3` | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:276` |
| B4: mã lạ → `vi`, áp dụng, đặt mã backend viết hoa (Q1, Q13) | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:529`–`:549`, `:558`, `:560` |
| Mã backend gửi kèm mọi request | `Common/Inventec.Common/Inventec.Common.Adapter/AdapterConfig.cs:30`; `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:131`–`:132` |
| B4: sau đăng nhập mới mở màn hình tải cấu hình với `SuccessData` → `DoWorkLoginSuccess` (không gọi `ConnectToSever`) | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:589`; `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:135`, `:171`, `:907` |
| B4': phiên đã lưu hợp lệ → `DoWork` → `ConnectToSever` đọc registry, đặt mã backend (Q13) | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:179`–`:191`; `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:80`, `:197`, `:1028`, `:836`–`:838` |
| B5: `ChoiceRoomForSessionLogin` xóa và xác định lại ngôn ngữ backend, tải bảng dịch, đánh dấu đổi ngôn ngữ; gọi từ cả hai nhánh | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:703`, `:723`–`:735`, gọi từ `:939` và `:1031`; khi đổi ngôn ngữ thì xóa menu đã dựng ở `:809`–`:813` |
| B6: gán nhãn trong sự kiện Load, mẫu module | `HIS/Plugins/HIS.Desktop.Plugins.ExroRoom/UCExroRoom.cs:154`, `:576`–`:590` |
| Bộ tra chuỗi: chỉ truyền culture đang chọn, lỗi → rỗng + Warn (Q5, Q6, 4.5) | `Common/Inventec.Common/Inventec.Common.Resource/Get.cs:24`–`:36` |
| Khóa dạng `{Màn hình}.{Thành phần}.{Thuộc tính}` của shell (4.2) | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:809`–`:816` |
| Tiền tố khóa không trùng tên màn hình thật (4.2) | `HIS/Plugins/HIS.Desktop.Plugins.ExroRoom/UCExroRoom.cs:583` (màn hình `UCExroRoom`, khóa `UCMedicineTypeRoom.*`) |
| Ví dụ khóa ở 4.2 và 4.3 | `HIS/HIS.Desktop/Resources/Lang.vi.resx:237`; `HIS/Plugins/HIS.Desktop.Plugins.PatientInfo/Resources/Lang.vi.resx:159`; `HIS/Plugins/HIS.Desktop.Plugins.TreatmentFinish/Resources/Lang.vi.resx:723`; `HIS/Plugins/HIS.Desktop.Plugins.InvoiceCreate/Resources/Lang.vi.resx:123`; `HIS/Plugins/HIS.Desktop.Plugins.AssignServiceTest/Resources/Message.Lang.vi.resx:138`; `HIS/Plugins/HIS.Desktop.Plugins.AggrImpMestList/Resources/Message.Lang.vi.resx:147` |
| Tiêu đề cửa sổ shell theo khóa cấu hình từng ngôn ngữ (3.1) | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:797`–`:808`; `HIS/HIS.Desktop/HisConfigKeys.cs:33`–`:35` |
| Tên ngôn ngữ trên menu lấy từ kho thông báo của shell (4.1, 4.3) | `HIS/HIS.Desktop/Resources/ResourceCommon.cs:144`; `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1609`–`:1634` |
| N2: danh sách mã đóng, 74 mã (4.3) | `HIS/HIS.Desktop.LibraryMessage/MessagePartialEnum.cs:22`–`:97` |
| N2: một bảng cho mỗi ngôn ngữ, mã thiếu → `HIS00001` (Q7) | `HIS/HIS.Desktop.LibraryMessage/MessagePartialGetMessage.cs:26`, `:93`, `:96`, `:160`, `:163`, `:230`; `HIS/HIS.Desktop.LibraryMessage/Message.cs:27`–`:28` |
| N2: tên ngôn ngữ lạ → tiếng Việt | `HIS/HIS.Desktop.LibraryMessage/Message.cs:71`–`:89` |
| N2: bộ nhớ đệm theo (ngôn ngữ, mã) | `HIS/HIS.Desktop.LibraryMessage/FontendMessage.cs:25`, `:29`–`:56` |
| N2: thay tham số, lỗi thì trả chuỗi gốc (Q8) | `HIS/HIS.Desktop.LibraryMessage/MessageUtil.cs:46`–`:62`, `:88`–`:103` |
| N2: ba cách dùng (3.3) | `HIS/HIS.Desktop.LibraryMessage/MessageUtil.cs:28`, `:72`, `:152`–`:159`, `:213`–`:220` |
| "Mã sự cố" gán cứng tiếng Việt (3.3, Q14) | `HIS/HIS.Desktop.LibraryMessage/MessageUtil.cs:203` |
| Ví dụ thông báo có `{0}` (4.3) | `HIS/HIS.Desktop.LibraryMessage/MessageViResource.resx:304` |
| N3: một accessor cho mỗi thông báo, lỗi → rỗng (3.4) | `HIS/Plugins/HIS.Desktop.Plugins.ExroRoom/Resources/ResourceMessage.cs:10`–`:22` |
| N3: kho thông báo của shell, khóa tiền tố `Desktop.Resources.Common.Lang.` | `HIS/HIS.Desktop/Resources/ResourceCommon.cs:11`, `:144` |
| N4: xác định ngôn ngữ backend một lần, khớp không phân biệt hoa thường, không thấy → bản ghi rỗng | `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Translate/TranslateDataWorker.cs:41`–`:49` |
| N4: danh sách thực thể, điều kiện `IS_BASE != 1` (Q11, 4.4) | `HIS/HIS.Desktop.LocalStorage.BackendData/Core/TranslateWorker.cs:43`–`:59` |
| N4: lọc theo `LANGUAGE_ID` và `TABLE_NAME` | `HIS/HIS.Desktop.LocalStorage.BackendData/Core/TranslateWorker.cs:72`–`:75` |
| N4: điều kiện khớp và ghi đè (Q12) | `HIS/HIS.Desktop.LocalStorage.BackendData/Core/TranslateWorker.cs:100`–`:110` |
| N4: chạy trong đường đọc cache | `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:102` |
| N4: dịch tên module và nhóm module khi dựng menu | `HIS/HIS.Desktop/Base/Menu.cs:122`–`:134` |
| 3.6: chọn ngôn ngữ → `Change` → `ChooseRoomType` | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1642`–`:1654` |
| 3.6: gán lại nhãn shell, dựng menu, đóng mọi tab (Q10) | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1161`, `:1166`, `:1169`; `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1253`–`:1256` |
| 3.6: không đặt lại mã backend, không xóa ngôn ngữ backend (Q13) | Chỉ có ba chỗ gán `AdapterConfig.LanguageCode`: `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:560`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:838`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__UnitTest.cs:165`; chỉ có một chỗ đặt `TranslateDataWorker.Language = null`: `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:725` |

### 6.3 Cách tổ chức file kho chuỗi

| Kho | Cách lưu trong code hiện tại |
|-----|------------------------------|
| Kho nhãn, kho thông báo của shell và module | `Lang.{vi,en,my}.resx`, `Message.Lang.{vi,en,my}.resx` trong thư mục `Resources/` (có module dùng `Resource/`), nhúng làm `EmbeddedResource` (`HIS/HIS.Desktop/HIS.Desktop.csproj:512`–`:525`). Base name dạng `{Namespace}.Resources.Lang` (`HIS/HIS.Desktop/Base/ResouceManager.cs:30`) |
| Kho thông báo dùng chung | Ba file độc lập `MessageViResource.resx`, `MessageEnResource.resx`, `MessageMyResource.resx` sinh class bằng `ResXFileCodeGenerator` (`HIS/HIS.Desktop.LibraryMessage/HIS.Desktop.LibraryMessage.csproj:68`–`:79`). Việc chọn ngôn ngữ là `switch` trong code, không dùng cơ chế culture |
| Mẫu module đầy đủ | `HIS/Plugins/HIS.Desktop.Plugins.ExroRoom/Resources/` có đủ 6 file theo `.claude/rules/ui_rules.md` mục 13 (không có bản `my`) |

`HIS/HIS.Desktop/Resources/ContentResourceCodeCSharpIntegrate.cs:37` chứa các hàm `SetCaptionByLanguageKey` nhưng không được khai báo `Compile` trong `HIS/HIS.Desktop/HIS.Desktop.csproj`, nên không được biên dịch.

### 6.4 Số liệu (ảnh chụp tại thời điểm viết)

| Số liệu | Giá trị | Lệnh đếm lại (ở gốc repo) |
|---------|--------|---------------------------|
| Số file `Lang.vi` / `Lang.en` / `Lang.my` | 939 / 927 / 126 | `for l in vi en my; do find . -name "Lang.$l.resx" -not -path './docs/*' \| wc -l; done` |
| Số file `Message.Lang.vi` / `en` / `my` | 524 / 524 / 74 | `for l in vi en my; do find . -name "Message.Lang.$l.resx" \| wc -l; done` |
| Số file `Lang.resx` trung lập | 6 | `find . -name 'Lang.resx' -not -path './docs/*' \| wc -l` |
| Tổng khóa trong mọi `Lang.vi.resx` | 42 038, trong đó 5 763 khóa dạng `IVT_LANGUAGE_KEY*` | `find . -name 'Lang.vi.resx' -not -path './docs/*' -print0 \| xargs -0 grep -ho '<data name="[^"]*" xml:space' \| wc -l` |
| Số mã thông báo dùng chung | 74 | `sed -n 23,97p HIS/HIS.Desktop.LibraryMessage/MessagePartialEnum.cs \| grep -cE '^\s*[A-Za-z_]+,?\s*$'` |
| Số mã có ánh xạ ở bảng vi / en / my | 62 / 59 / 62 | `sed -n 26,95p HIS/HIS.Desktop.LibraryMessage/MessagePartialGetMessage.cs \| grep -c 'case Enum'` (đổi khoảng dòng thành `96,162` và `163,232`) |

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

**Phụ thuộc nền tảng cần thay thế:**

| Hiện tại | Phụ thuộc | Gợi ý thay thế |
|----------|-----------|----------------|
| Ghi ngôn ngữ vào Windows Registry (`HKCU`) | Windows | File cài đặt người dùng (JSON) trong thư mục dữ liệu ứng dụng, giữ khóa `Language` |
| `.resx` + `ResourceManager` + satellite assembly | .NET | Một file JSON cho mỗi (chủ sở hữu, ngôn ngữ), ví dụ `i18n/{ModuleLink}/vi.json`; hoặc gettext PO nếu đội dịch quen công cụ PO |
| `CultureInfo` gán vào `CurrentCulture` | .NET | Tách rõ hai giá trị: ngôn ngữ giao diện và locale định dạng. Hiện tại chúng trùng nhau (Q4), nên bản viết lại phải giữ hành vi này hoặc ghi rõ nếu đổi |
| `NewLocalizerDX` (DevExpress `Localizer`) | DevExpress | Đưa chữ nút hộp thoại vào kho chuỗi dùng chung |
| `MessageBoxManager` hook `SetWindowsHookEx` | Win32 | Không cần nếu hộp thoại tự vẽ và lấy chữ từ kho chuỗi |
| `switch` trong `MessagePartialGetMessage.cs` | Code sinh tay | Bảng JSON `mã → chuỗi` theo ngôn ngữ. Giữ nguyên tên mã để module không phải đổi |
| `SetCaptionByLanguageKey` gán từng control bằng tay | WinForms | Ràng buộc nhãn theo khóa khai báo trong template giao diện, tự gán lại khi đổi ngôn ngữ. Nếu gán lại được tại chỗ thì có thể bỏ việc đóng tab (Q10), nhưng đó là thay đổi hành vi cần được duyệt |

**Gợi ý định dạng trung lập:**

- Chuyển nguyên khóa hiện có, không đổi tên, để đối chiếu được với code cũ. Có thể sinh JSON tự động từ các file `.resx` (XML `<data name><value>`).
- Giữ cú pháp giữ chỗ `{0}`, `{1}`. Nếu dùng ICU MessageFormat thì cú pháp này vẫn tương thích cho trường hợp đơn giản.
- Khi trích khóa từ file hiện có, bỏ khối chú thích mẫu ở đầu mỗi file (chứa `Name1`, `Color1`, `Bitmap1`, `Icon1`, ví dụ `HIS/HIS.Desktop/Resources/Lang.vi.resx:20`), vì đó không phải khóa thật.
- Quyết định rõ chiến lược fallback. Hiện tại không có fallback (Q5), và mã thông báo thiếu trả `HIS00001` (Q7). Phương án đề xuất là fallback về `vi`, ngôn ngữ có độ phủ cao nhất, nhưng đây là thay đổi hành vi.
- Đưa các chuỗi gán cứng (Q14) vào kho.
- Thêm kiểm tra tự động: mọi khóa trong `vi` phải có trong `en`. Độ phủ hiện tại không đều (mục 6.4).

**Bẫy hiện có trong code (đừng sao chép sang bản mới):**

- `HIS/Plugins/HIS.Desktop.Plugins.ExroRoom/Resources/ResourceMessage.cs:9` dùng base name của module khác (`HIS.Desktop.Plugins.ExecuteRoleUser.Resources.Message.Lang`), trong khi `RootNamespace` của project là `HIS.Desktop.Plugins.ExroRoom`. Vì vậy kho thông báo được tra không tồn tại trong assembly, và thông báo riêng của module có thể luôn rỗng [Suy luận, xem mục 8].
- `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:448` dùng lớp giữ kho của namespace `RoomGroup`. Kho của module nằm ở `Resource/` (số ít), không phải `Resources/`.
- `FontendMessage.Get` (`HIS/HIS.Desktop.LibraryMessage/FontendMessage.cs:42`, `:52`) gọi `Dictionary.Add` ngoài `lock`, nên có thể lỗi khi nhiều luồng cùng gọi lần đầu.
- Nhiều thành phần UI dùng chung tự có lớp `LanguageManager` riêng, ví dụ `UC/HIS.UC.FormType/Base/LanguageManager.cs:91`. Màn hình đăng nhập dùng cơ chế nhãn riêng (`Common/Inventec.UC/Inventec.UC.Login/Design/Template3/Template3Plus_ControlEvent.cs:70`).

## 8. Câu hỏi mở / suy luận chưa xác minh

- [Suy luận] Hành vi khi **thiếu khóa** hoặc **thiếu file ngôn ngữ**: chỉ có 6 kho `Lang.resx` trung lập, nên `ResourceManager.GetString` có thể trả `null` hoặc ném `MissingManifestResourceException`. Cả hai trường hợp đều dẫn tới nhãn rỗng (Q6), nhưng chưa chạy thử để xác nhận. Cần chạy client với `my` trên một module không có `Lang.my.resx`.
- [Suy luận] Thông báo riêng của module ExroRoom có thể luôn rỗng vì base name sai (mục 7). Chưa chạy thử để xác nhận.
- [Suy luận] Với các module không có `Lang.my.resx` (chiếm phần lớn, xem 6.4), khi chọn `my` thì nhãn có thể rỗng thay vì hiện tiếng Việt hoặc tiếng Anh. Điều này suy ra từ Q5 và Q6, chưa quan sát trên giao diện thật.
- 12 mã thông báo dùng chung không có trong bảng `vi`, 15 mã không có trong bảng `en`. Ví dụ `HeThongTBTruongDuLieuBatBuocPhaiNhap` không có ở cả ba bảng nhưng được dùng ở `HIS/Plugins/HIS.Desktop.Plugins.HisPtttCatastrophe/Validate.cs:39`, nên người dùng sẽ thấy `HIS00001`. Cần xác nhận đây là lỗi hay chủ ý. Lệnh liệt kê: so `MessagePartialEnum.cs` với từng nhánh `switch` bằng `comm`.
- `.claude/rules/message_localization.md` ghi 76 mã, còn code hiện có 74. Rule cần cập nhật (ngoài phạm vi phase này).
- Hai nhánh B4 và B4' cho mã backend khác nhau với cùng một lựa chọn. Nếu backend có ngôn ngữ thứ tư (ví dụ mã `XX`), đăng nhập mới gửi `XX` trong khi chuỗi client là `vi`. Kho cục bộ chỉ lưu `vi`, nên lần khôi phục phiên sau sẽ gửi `VI`. Cần đội backend xác nhận backend xử lý mã ngôn ngữ thế nào, và bản viết lại có nên quy mã về ba mã client ở cả hai nhánh hay không. Chi tiết luồng đăng nhập xem [02-bootstrap-login-session.md](02-bootstrap-login-session.md).
- Q12: điều kiện ở `HIS/HIS.Desktop.LocalStorage.BackendData/Core/TranslateWorker.cs:104`–`:108` khiến chỉ cần một trong hai cặp tìm khớp là đủ, kể cả khi dòng dịch khai báo cả hai cặp. Cần đội backend xác nhận ý định là AND hay OR trước khi viết lại.
- `HIS/HIS.Desktop/Base/DATA.cs:47` gọi dịch cho `HIS_ROOM_TYPE_MODULE`, nhưng kiểu này không có trong danh sách ở `HIS/HIS.Desktop.LocalStorage.BackendData/Core/TranslateWorker.cs:43`–`:59`, nên lời gọi không có tác dụng. Chưa rõ là bỏ sót hay cố ý.
- [Suy luận] Bản ghi danh mục đã dịch bị ghi đè trực tiếp trên đối tượng trong cache. Khi đăng nhập lại với ngôn ngữ khác, chỉ cache `SDA_TRANSLATE` và menu được làm mới (`HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:729`, `:812`–`:813`). Chưa xác minh các danh mục khác (`HIS_GENDER`…) có được tải lại hay vẫn giữ bản dịch cũ. Liên quan [06-data-cache.md](06-data-cache.md).
- [Suy luận] `CurrentUICulture` không được đặt (`Common/Inventec.Desktop/Inventec.Desktop.Common.LanguageManager/LanguageManager.cs:100`, `:102` bị comment), nên các chuỗi dựng sẵn khác của DevExpress và .NET có thể theo ngôn ngữ của hệ điều hành chứ không theo ngôn ngữ client.
- [Suy luận] Kho chuỗi `my` có thể chưa đầy đủ về nội dung. Đã thấy chữ Myanmar thật trong `HIS/HIS.Desktop/Resources/Lang.my.resx:238`, nhưng chưa rà các file `Lang.my.resx` khác xem có còn bản sao tiếng Việt hay không.
