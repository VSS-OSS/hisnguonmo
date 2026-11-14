# Vòng đời module

> Phạm vi: phát hiện, đăng ký, gắn menu, mở, truyền tham số, giao tiếp liên module, đóng và giải phóng module · Nguồn chính: `Common/Inventec.Desktop/Inventec.Desktop.Core/`, `HIS/HIS.Desktop/Base/Menu.cs`, `HIS/HIS.Desktop.Utility/PluginInstance.cs`, `HIS/HIS.Desktop.ModuleExt/` · Mức xác minh: Đã đọc code (các điểm chưa chứng minh được gắn `[Suy luận]` và gom ở mục 8)

## 1. Mục đích và phạm vi

Tài liệu đặc tả cách shell quản lý module trong suốt một phiên làm việc:

- dựng **registry module** từ dữ liệu quyền của người dùng;
- dựng menu theo phòng làm việc;
- phát hiện và nạp module khi được mở lần đầu;
- mở module, truyền tham số và hiển thị màn hình dạng cửa sổ hoặc tab;
- cho các module gọi nhau, trả kết quả qua callback, và nhận thông điệp phát từ máy chủ;
- đóng màn hình và giải phóng tài nguyên.

Ngoài phạm vi:

- Trình tự đăng nhập và nạp dữ liệu trước khi dựng registry: xem [02-bootstrap-login-session.md](02-bootstrap-login-session.md).
- Cách gọi API: xem [04-backend-communication.md](04-backend-communication.md).
- Cache danh mục: xem [06-data-cache.md](06-data-cache.md).
- Các lớp cấu hình: xem [07-configuration.md](07-configuration.md).
- Đa ngôn ngữ trong module: xem [09-localization.md](09-localization.md).
- Quy ước giao diện bên trong màn hình: xem [10-ui-conventions.md](10-ui-conventions.md).

## 2. Khái niệm

Thuật ngữ gốc nằm ở [00-index.md mục 5](00-index.md#5-thuật-ngữ): Shell, Module, Định danh module (ModuleLink), Điểm vào module, Bộ dựng module, Màn hình, Thư viện nghiệp vụ dùng chung, HisConfig, ConfigApplication. Tài liệu này dùng thêm các thuật ngữ sau:

| Thuật ngữ | Định nghĩa |
|-----------|------------|
| Registry module | Danh sách phẳng các mô tả module mà người dùng được phép dùng trong phiên. Khóa tra cứu là ModuleLink. Shell dựng registry sau đăng nhập. |
| Mô tả module | Bản ghi cho một module: định danh, tên hiển thị, nhóm, thứ tự, cờ hiển thị, phòng làm việc gắn kèm, siêu dữ liệu sau khi nạp. Xem [mục 4.1](#41-mô-tả-module). |
| Gói module | Đơn vị triển khai chứa một module, đặt trong thư mục module. Tên gói trùng ModuleLink. |
| Siêu dữ liệu khai báo | Thông tin module tự khai báo trong gói: mã (= ModuleLink), tên, nhóm, kiểu màn hình, biểu tượng, danh sách phím tắt. |
| Nạp lười | Gói chỉ được quét và nạp khi module được mở lần đầu, không nạp lúc khởi động. |
| Phòng làm việc | Phòng mà người dùng chọn để làm việc trong phiên. Một người có thể chọn nhiều phòng. Mỗi lần mở, module được gắn `RoomId` và `RoomTypeId`. |
| Module theo loại phòng | Module được cấu hình gắn với một hoặc nhiều loại phòng (bảng `HIS_ROOM_TYPE_MODULE`). Module này chỉ xuất hiện trên trang menu của phòng có loại phù hợp. |
| Danh sách tham số | Danh sách đối tượng không định kiểu mà bên gọi truyền cho module. Module nhận diện từng tham số theo kiểu dữ liệu. |
| Kênh phát–nhận | Kênh thông điệp qua máy chủ trung gian, dùng để phát lệnh tới mọi máy trạm. Đây không phải bus sự kiện giữa các module trong cùng tiến trình. |

## 3. Đặc tả hành vi

### 3.1 Tổng quan

```mermaid
flowchart TD
    A["Đăng nhập thành công"] --> B["Lấy quyền module từ ACS"]
    B --> C["Dựng registry module"]
    C --> D["Dựng menu theo phòng làm việc"]
    D --> E["Người dùng chọn menu hoặc module khác gọi"]
    E --> F{"Module đã nạp?"}
    F -- "Chưa" --> G["Quét thư mục, nạp gói, đọc siêu dữ liệu"]
    F -- "Rồi" --> H["Tạo điểm vào module"]
    G --> H
    H --> I["Bộ dựng phân tích tham số, tạo màn hình"]
    I --> J{"Loại màn hình"}
    J -- "Cửa sổ" --> K["Mở cửa sổ, mặc định dạng hộp thoại"]
    J -- "Nhúng" --> L["Mở trong tab của shell"]
    K --> M["Đóng: dọn dữ liệu, ghi log, giải phóng"]
    L --> M
```

### 3.2 Dựng registry module

Shell dựng registry một lần sau đăng nhập. Registry được dựng lại khi người dùng tải lại dữ liệu từ màn hình nạp cấu hình. Các bước:

1. Gọi API xác thực quyền của ACS. Đầu vào gồm tên đăng nhập, mã ứng dụng và phiên bản ứng dụng (phiên bản đọc từ tệp `readme.txt` trong thư mục cài đặt, nếu tệp tồn tại) [E1].
2. Nếu kết quả có mã lỗi `ACS401`, shell báo phiên hết hạn, xử lý mất token rồi dừng [E2]. Chi tiết xử lý mất token: xem [02-bootstrap-login-session.md](02-bootstrap-login-session.md).
3. Lấy danh sách module được phân quyền (`ModuleInRoles`) và bỏ bản ghi trùng `ID`. Nếu ngôn ngữ hiện tại không phải ngôn ngữ gốc thì dịch tên module [E3].
4. Lấy danh sách nhóm module (`ACS_MODULE_GROUP`) và cũng dịch nếu cần [E3].
5. Với mỗi module có `MODULE_LINK` khác rỗng, tạo một mô tả module. Ánh xạ trường xem [mục 4.3](#43-dữ-liệu-quyền-từ-acs). Module không có `MODULE_LINK` chỉ được ghi log rồi bỏ qua [E4].
6. Mô tả mới tạo mang siêu dữ liệu giữ chỗ (rỗng) và kiểu màn hình mặc định "nhúng". Hai giá trị này chỉ được thay bằng giá trị thật khi module được nạp lần đầu ([mục 3.4](#34-phát-hiện-và-nạp-module-nạp-lười)) [E5].
7. Sắp xếp theo `ParentCode`, `NumberOrder`, `PageGroupName` để được registry phẳng. Từ registry phẳng, shell dựng thêm một cây cha–con theo `ParentCode` = `ModuleCode` của cha. Cây này dùng để gom phím tắt ([mục 3.8](#38-phím-tắt-của-module)) [E6].

Quyền ở cấp control (`ControlInRoles`) cũng nằm trong kết quả xác thực, nhưng không dùng để dựng registry [E1].

### 3.3 Dựng menu theo phòng làm việc

Menu chính được dựng từ registry. Shell dựng lại menu mỗi khi người dùng chọn lại phòng làm việc [E7].

1. Chỉ lấy các mô tả có `Visible = true` và không có module cha (`ParentCode` rỗng hoặc `"0"`). Module có cha nhưng cha không được phân quyền cho người dùng cũng được coi là không có cha [E4][E8].
2. Với mỗi module, tra bảng loại phòng–module (`HIS_ROOM_TYPE_MODULE`, chỉ lấy bản ghi đang hoạt động) để biết các loại phòng mà module gắn vào [E9].
3. **Module không gắn loại phòng** được đưa vào một trang chung. Trong trang, module được gom theo nhóm module. Nhóm sắp giảm dần theo thứ tự của nhóm, sau đó theo tên [E10].
4. **Module gắn loại phòng**: với mỗi phòng làm việc đã chọn, shell tạo một trang mang tên phòng. Trang chứa các module có loại phòng trùng với loại của phòng đó, mỗi module được gắn `RoomId` và `RoomTypeId` của phòng [E11].
   - Nếu cấu hình toàn viện `HIS.Desktop.Plugins.ChooseRoom.GroupRoomOption = "1"`, phòng là buồng bệnh, và người dùng được gán từ hai buồng trở lên trong cùng khoa, thì tên trang là "tên loại phòng + tên khoa" (lấy từ bản ghi có ID phòng nhỏ nhất). Các trường hợp khác dùng tên phòng [E11].
5. Mỗi trang hiển thị tối đa `His.Desktop.MaxTabPageItemCount` mục (mặc định 15, lấy từ cấu hình máy trạm). Khi vượt ngưỡng, trang có thêm một nút mở module `HIS.Desktop.Plugins.MenuAll` liệt kê toàn bộ module của trang [E12].
6. Mỗi nút menu giữ một bản sao mô tả module, kèm phòng làm việc. Thông tin phòng còn được mã hóa trong tên nút theo dạng `barItem__{RoomId}__{RoomTypeId}`. Khi người dùng bấm, shell tách tên nút để lấy lại phòng [E13].

Quy tắc: cờ `Visible` chỉ quyết định module có xuất hiện trên menu hay không. Module ẩn khỏi menu vẫn mở được nếu có trong registry, vì luồng mở chỉ tra registry theo ModuleLink [E8][E19].

### 3.4 Phát hiện và nạp module (nạp lười)

Lúc khởi động, shell không nạp gói module nào. Bộ nạp chỉ quét các gói đã được yêu cầu nạp, và tập yêu cầu này rỗng cho tới khi module đầu tiên được mở. Vì vậy đoạn gắn siêu dữ liệu cho cả registry lúc dựng menu thực tế không có gì để gắn [E14].

Khi một module được mở mà mô tả của nó chưa có siêu dữ liệu thật, shell nạp theo ModuleLink:

1. **Đánh dấu yêu cầu.** Thêm ModuleLink (dạng chữ thường) vào tập "đã yêu cầu nạp". Nếu ModuleLink đã có trong tập, bỏ qua bước 2–4 và chỉ tra kết quả đã nạp trước đó [E15].
2. **Quét gói.** Duyệt đệ quy thư mục module (cấu hình `Inventec.Desktop.Core.PluginPath`, mặc định `Plugins\Module`; nếu thư mục không tồn tại thì dùng thư mục cài đặt). Giữ các tệp có tên (không phần mở rộng, chữ thường) nằm trong tập yêu cầu và trùng đúng ModuleLink. Nếu nhiều tệp trùng tên ở các thư mục con, lấy tệp đầu tiên [E16].
3. **Nhận diện gói.** Nạp gói. Gói là module khi có dấu hiệu "plugin" ở cấp gói. Gói không có dấu hiệu thì bị loại. Mọi lỗi (tệp hỏng, thiếu phụ thuộc, không tìm thấy tệp) được ghi log và gói bị loại [E17].
4. **Đọc siêu dữ liệu.** Trong gói, tìm các lớp tự khai báo là điểm vào của shell. Mỗi khai báo tạo một bản ghi siêu dữ liệu: mã, tên, nhóm, kiểu màn hình, biểu tượng, phím tắt. Khai báo không hợp lệ (lớp trừu tượng, không hiện thực giao diện điểm vào) bị bỏ và ghi log [E18].
5. **Khớp kết quả.** Chọn gói có tên trùng ModuleLink và bản khai báo có mã trùng ModuleLink. Phép so khớp không phân biệt hoa thường [E15].
6. **Cập nhật registry.** Với mọi mô tả trong registry có cùng ModuleLink: gắn siêu dữ liệu, cập nhật kiểu màn hình theo khai báo, dựng danh sách phím tắt và áp phím tắt tùy biến ([mục 3.8](#38-phím-tắt-của-module)). Sau đó yêu cầu shell dựng lại phím tắt toàn cục [E5].

Xử lý lỗi:

| Tình huống | Kết quả | Nguồn |
|------------|---------|-------|
| Không tìm thấy gói, hoặc gói không có dấu hiệu module | Trả "không có module"; bên mở nhận `null` | [E15][E20] |
| Gói nạp được nhưng thiếu khai báo có mã trùng ModuleLink | Trả "không có module"; ghi cảnh báo | [E20] |
| Lần mở sau của module đã nạp hỏng | ModuleLink đã nằm trong tập "đã yêu cầu nạp", bộ nạp không quét lại, nên module tiếp tục không mở được tới hết phiên | [E15] |

### 3.5 Luồng mở module

```mermaid
sequenceDiagram
    participant ND as Người dùng
    participant SH as Shell
    participant REG as Registry module
    participant NAP as Bộ nạp module
    participant DV as Điểm vào module
    participant BD as Bộ dựng module
    participant MH as Màn hình
    ND->>SH: Bấm nút menu
    SH->>SH: Tách RoomId và RoomTypeId từ tên nút
    SH->>SH: Sao chép mô tả module kèm phòng làm việc
    SH->>SH: Lấy tham số shell cấp sẵn theo ModuleLink
    alt Mô tả chưa có siêu dữ liệu thật
        SH->>NAP: Nạp theo ModuleLink
        NAP-->>SH: Siêu dữ liệu hoặc không có
        SH->>REG: Gắn siêu dữ liệu cho mọi mô tả cùng ModuleLink
    end
    SH->>DV: Tạo điểm vào theo tên lớp khai báo
    SH->>DV: Chạy với danh sách tham số, mô tả module ở cuối
    DV->>BD: Tạo bộ dựng với danh sách tham số
    BD->>BD: Nhận diện tham số theo kiểu
    BD->>MH: Tạo màn hình
    MH-->>SH: Trả màn hình hoặc null
    alt Màn hình dạng cửa sổ
        SH->>MH: Mở dạng hộp thoại, hoặc cửa sổ thường nếu IsNotShowDialog
    else Màn hình nhúng
        SH->>SH: Tìm tab theo khóa ModuleLink và phòng
        SH->>MH: Mở tab mới hoặc chuyển tới tab đã có
    end
```

Các bước:

1. **Xác định module và phòng.** Từ nút menu: lấy bản sao mô tả trong nút, ghép với phòng tách từ tên nút [E13]. Khi module khác gọi theo ModuleLink: tra registry, không thấy thì báo lỗi [E19].
2. **Lưu phòng cho mẫu in.** Nếu tìm thấy phòng trong danh mục phòng, shell đặt phòng đó làm phòng làm việc hiện tại của bộ soạn mẫu in [E13].
3. **Tạo bản sao mô tả.** Mỗi lần mở, shell tạo một mô tả mới từ mô tả gốc và gắn `RoomId`, `RoomTypeId`. Mô tả gốc trong registry không bị gắn phòng [E21].
4. **Lấy tham số shell cấp sẵn.** Shell lập danh sách tham số theo ModuleLink. Danh sách chỉ có phần tử với một số module hệ thống ([mục 4.5](#45-tham-số-shell-cấp-sẵn)). Với module nghiệp vụ thông thường, danh sách rỗng [E22].
5. **Nạp nếu cần.** Thực hiện [mục 3.4](#34-phát-hiện-và-nạp-module-nạp-lười) khi mô tả chưa có siêu dữ liệu thật [E5].
6. **Tạo điểm vào.** Tạo đối tượng điểm vào theo tên lớp đầy đủ trong siêu dữ liệu. Shell **thêm mô tả module vào cuối** danh sách tham số rồi gọi lệnh chạy của điểm vào [E23].
7. **Bộ dựng tạo màn hình.** Điểm vào chuyển danh sách tham số cho bộ dựng. Bộ dựng duyệt từng phần tử, nhận diện theo kiểu (mô tả module, ID kiểu số nguyên dài, thực thể nghiệp vụ, callback) rồi chọn cách tạo màn hình phù hợp. Nếu thiếu tham số bắt buộc, bộ dựng trả `null` [E24].
8. **Hiển thị.** Shell chọn cách hiển thị theo **loại đối tượng màn hình trả về**, không theo kiểu màn hình khai báo [E25]:
   - Cửa sổ: mặc định mở dạng hộp thoại (chặn shell). Nếu `IsNotShowDialog = true` thì mở cửa sổ thường.
   - Màn hình nhúng: mở trong tab, xem [mục 3.6](#36-hiển-thị-dạng-tab).
9. **Sau khi mở module chọn phòng** (`HIS.Desktop.Plugins.ChooseRoom`): chạy luồng tự động mở module ([mục 3.7](#37-tự-động-mở-module-và-đổi-phòng-làm-việc)) [E13].

Xử lý lỗi khi mở:

| Tình huống | Thông báo cho người dùng (mã thông điệp) | Nguồn |
|------------|------------------------------------------|-------|
| Thiếu mô tả module, thiếu ModuleLink hoặc thiếu danh sách tham số | `HeThongTBKhongTimThayPluginsCuaChucNangNay` | [E26] |
| ModuleLink không có trong registry (gọi theo ModuleLink) | `HeThongTBKhongTimThayPluginsCuaChucNangNayVoiMa` | [E19] |
| Điểm vào trả `null` (không nạp được hoặc bộ dựng thiếu tham số) | `HeThongTBKhongKhoiTaoDuocPluginsCuaChucNangNayVoiMa` | [E26] |
| Ngoại lệ khác | Không báo, chỉ ghi log cảnh báo | [E26] |

Trong mọi nhánh lỗi, shell ẩn chỉ báo chờ trước khi báo lỗi [E26].

### 3.6 Hiển thị dạng tab

1. **Khóa tab** = `{ModuleLink}_{RoomId}_{RoomTypeId}` khi phòng của module nằm trong danh sách phòng làm việc đã chọn, ngược lại là `{ModuleLink}_0` [E27].
2. **Đã có tab cùng khóa:** hiện lại tab nếu đang ẩn rồi chuyển tới tab đó. Màn hình vừa tạo ở bước 7 của [mục 3.5](#35-luồng-mở-module) không được gắn vào đâu [E27].
3. **Chưa có:** tạo tab mới. Tiêu đề = tên module, cộng ` (Tên phòng)` nếu tìm thấy phòng. Tab lưu một bản sao mô tả module kèm phòng để dùng cho phím tắt. Màn hình được gắn vào tab và lấp đầy vùng tab. Sau đó shell đặt tiêu điểm vào control mà module đã khai báo [E27].
4. Khi số tab từ 5 trở lên, shell hiện nút danh sách tab [E27].
5. Bên mở tab có thể đăng ký một callback "lưu dữ liệu trước khi đóng" gắn với khóa tab. Shell gọi callback này khi tab bị đóng [E28].

### 3.7 Tự động mở module và đổi phòng làm việc

**Tự động mở module.** Chạy sau khi người dùng chọn phòng xong, và chỉ khi đã chọn **đúng một** phòng [E29]:

1. Đọc cấu hình theo người dùng `CONFIG_KEY__HIS_DESKTOP__AUTO_RUN_MODULE_LINKS`, là danh sách ModuleLink cách nhau bằng `;`.
2. Với mỗi ModuleLink: chờ 500 ms; bỏ qua nếu module không gắn với loại phòng đang chọn; bỏ qua và ghi log nếu module không có trong registry.
3. Mở module với phòng đang chọn. Kiểu "cửa sổ" luôn mở dạng cửa sổ thường (không phải hộp thoại), kiểu "nhúng" mở trong tab. Kiểu khác hoặc kiểu hỗn hợp thì quyết định theo loại màn hình trả về.

**Đổi phòng làm việc.** Sau khi chọn lại phòng, shell [E7]:

1. Đóng mọi tab có khóa chứa phòng không còn trong danh sách phòng đã chọn.
2. Dựng lại menu ([mục 3.3](#33-dựng-menu-theo-phòng-làm-việc)) và danh sách tab.
3. Cập nhật mã cơ sở khám chữa bệnh cho cấu hình in.

### 3.8 Phím tắt của module

1. Module khai báo các hành động bàn phím. Mỗi hành động gồm mã hành động, tổ hợp phím và tên phương thức xử lý trên màn hình [E30].
2. Khi nạp module, shell đọc các hành động này. Nếu bảng nút tùy biến (`SDA_CUSTOMIZE_BUTTON`) của module có bản ghi với `CURRENT_SHORTCUT` trùng phím khai báo và `SHORTCUT` khác rỗng, phím khai báo được thay bằng `SHORTCUT` [E5].
3. Shell gom phím từ cây module thành các phím tắt toàn cục. Mỗi tổ hợp phím chỉ đăng ký một lần (lần đầu thắng). `Ctrl+C` và `Ctrl+V` bị bỏ qua [E31].
4. Khi người dùng bấm phím, shell lấy module của **tab đang chọn**, tìm hành động cùng phím trong module đó và gọi phương thức trên màn hình của tab. Tên phương thức là phần sau dấu `:` trong mã hành động đầy đủ [E31].

### 3.9 Giao tiếp liên module

Có bốn kênh:

| Kênh | Chiều | Cách dùng |
|------|-------|-----------|
| Gọi module khác | Module A → shell → module B | A gọi shell theo ModuleLink kèm phòng làm việc và danh sách tham số, shell mở B như [mục 3.5](#35-luồng-mở-module). Hoặc A tự lấy đối tượng màn hình của B qua dịch vụ tạo module rồi tự hiển thị [E19][E32] |
| Callback | Module B → module A | A đưa một callback có kiểu vào danh sách tham số. B nhận diện callback theo kiểu và gọi nó khi có kết quả, ví dụ sau khi lưu [E33] |
| Thư viện nghiệp vụ dùng chung | Module → thư viện | Thư viện là phụ thuộc biên dịch trực tiếp. Gói thư viện không có dấu hiệu "plugin", không có mặt trong registry, không có menu, không qua bộ nạp [E34] |
| Kênh phát–nhận qua máy chủ | Máy trạm ↔ máy chủ trung gian ↔ mọi máy trạm | Phát lệnh "khởi động lại" hoặc "sắp tải lại danh mục", và nhận cảnh báo. Đây không phải kênh giữa các module trong cùng tiến trình [E35] |

Không có bus sự kiện nội bộ giữa các module trong cùng tiến trình [E36].

**Luồng gọi module khác:**

1. Bên gọi xác định ModuleLink đích, nên lấy từ hằng khai báo trong module, không viết chuỗi trực tiếp [E32].
2. Bên gọi đọc bộ dựng của module đích để biết đích nhận những kiểu tham số nào, rồi truyền đúng kiểu ([mục 4.4](#44-danh-sách-tham-số-đầu-vào)) [E32].
3. Bên gọi truyền `RoomId` và `RoomTypeId` của chính nó để module đích chạy trong cùng phòng [E37].
4. Kết quả trả về qua callback, không qua giá trị trả về của luồng mở [E33].

**Kênh phát–nhận:**

1. Shell khởi tạo kênh sau khi màn hình chính sẵn sàng. Địa chỉ máy chủ lấy từ cấu hình toàn viện `HIS.Desktop.PubSubServerInfo`, là phần trước dấu `|`. Nếu cấu hình rỗng, shell ghi lỗi và không kết nối [E35].
2. Shell kết nối bằng token phiên, đăng ký kênh cố định. Nếu `HIS.Desktop.PubSub.TimeCheckConnection > 0` (đơn vị giây), shell định kỳ kiểm tra và kết nối lại [E35].
3. Khi nhận thông điệp, shell xử lý theo mã lệnh [E35]:
   - `PubSubADO`: bỏ qua nếu nhận trong 30 giây đầu sau khi kết nối, hoặc `Uuid` đã thấy (kể cả thông điệp do chính máy này gửi). `RESET`: báo rồi khởi động lại ứng dụng. `REFRESH_CACHE`: báo phần mềm sẽ tải lại danh mục.
   - `HIS_ALERT`: hiển thị cảnh báo.
   - Mã khác: ghi lỗi.
4. Khi đăng xuất hoặc đóng ứng dụng, shell hủy đăng ký kênh và ngắt kết nối [E35].

Chi tiết khởi động lại ứng dụng: xem [13-operations.md](13-operations.md).

### 3.10 Vòng đời màn hình

```mermaid
stateDiagram-v2
    state "Khởi tạo" as KhoiTao
    state "Đã nạp giao diện" as DaNap
    state "Hoạt động" as HoatDong
    state "Ẩn thay vì đóng" as An
    state "Đang đóng" as DangDong
    state "Đã giải phóng" as GiaiPhong
    [*] --> KhoiTao : bộ dựng tạo màn hình
    KhoiTao --> DaNap : shell hiển thị
    DaNap --> HoatDong : chạy nền các bước tùy biến
    HoatDong --> An : đóng và có cấu hình giữ màn hình
    An --> HoatDong : mở lại cùng khóa
    HoatDong --> DangDong : đóng
    DangDong --> HoatDong : màn hình hủy việc đóng
    DangDong --> GiaiPhong : dọn dữ liệu và giải phóng
    GiaiPhong --> [*]
```

| Trạng thái | Việc diễn ra | Nguồn |
|------------|--------------|-------|
| Khởi tạo | Nhận mô tả module, ghi nhớ ModuleLink, bắt đầu đo thời gian mở. Cửa sổ lấy tên module làm tiêu đề và gắn biểu tượng ứng dụng. Mỗi màn hình có một khóa phiên riêng để quản lý bộ hẹn giờ | [E38] |
| Đã nạp giao diện | Nếu có ModuleLink, chạy nền bốn việc: ẩn control theo cấu hình ẩn control của module, áp nút tùy biến và khôi phục bố cục, nạp cấu hình loại in (có thể tắt), đặt cỡ chữ. Ghi log hành động `OpenModule` kèm thời gian mở | [E38][E39] |
| Hoạt động | Module xử lý nghiệp vụ. Màn hình có thể đăng ký bộ hẹn giờ gắn với ModuleLink và khóa phiên | [E38] |
| Ẩn thay vì đóng | Cửa sổ: khi cấu hình theo người dùng `HIS.Desktop.FormClosingOption = "1"` và ModuleLink nằm trong `HIS.Desktop.FormClosingOption.ModuleLinkApply`, cửa sổ thu nhỏ, ẩn khỏi thanh tác vụ và hủy việc đóng. Tab: cùng khóa nhưng đọc từ cấu hình toàn viện, tab bị ẩn thay vì đóng | [E40] |
| Đang đóng | Màn hình được quyền hủy việc đóng, ví dụ khi còn dữ liệu chưa lưu. Khi hệ điều hành tắt máy, shell bỏ qua toàn bộ bước dọn | [E40] |
| Đã giải phóng | Hủy mọi bộ hẹn giờ của màn hình, gọi bước "dọn dữ liệu riêng của module", giải phóng control, xóa tham chiếu, ghi log `CloseModule`. Với tab: gọi callback "lưu trước khi đóng" nếu có, đóng cửa sổ camera đang mở, gỡ tab | [E28][E40] |

## 4. Contract dữ liệu / giao diện

Các trường thực thể ACS/MOS/SDA dưới đây được liệt kê **theo cách client dùng**. Định nghĩa đầy đủ của thực thể nằm ở repo `lib/`, ngoài gốc repo này, nên không trích dẫn được theo `path:line`.

### 4.1 Mô tả module

| Trường | Kiểu | Ý nghĩa | Nguồn giá trị |
|--------|------|---------|---------------|
| `ModuleCode` | chuỗi | Mã module, bằng `ID` của module bên ACS | ACS |
| `ModuleLink` | chuỗi | Định danh module, khóa tra registry | ACS `MODULE_LINK` |
| `text` | chuỗi | Tên hiển thị | ACS `MODULE_NAME` (đã dịch) |
| `ParentCode` | chuỗi | `ModuleCode` của module cha. Rỗng nếu module là gốc, **hoặc nếu module cha không nằm trong danh sách được phân quyền** (khi đó module con được coi là gốc và lên menu) | ACS `PARENT_ID`, tra trong `ModuleInRoles` |
| `leaf` | bool | Là nút lá | ACS `IS_LEAF` |
| `NumberOrder` | số | Thứ tự trong nhóm | ACS `NUM_ORDER` |
| `PageGroupName` / `PageGroupCaption` | chuỗi | Tên / mã nhóm module | ACS `ACS_MODULE_GROUP` |
| `Description` | chuỗi | Thứ tự của nhóm module, dạng chuỗi | ACS `ACS_MODULE_GROUP.NUM_ORDER` |
| `Icon` | chuỗi | Tên tệp biểu tượng | ACS `ICON_LINK` |
| `Visible` | bool | Có hiển thị trên menu | ACS `IS_VISIBLE` |
| `IsNotShowDialog` | bool? | Cửa sổ mở dạng thường thay vì hộp thoại | ACS `IS_NOT_SHOW_DIALOG` |
| `ModuleTypeId` | số | Kiểu màn hình: 1 = nhúng, 2 = cửa sổ, 3 = hỗn hợp | Mặc định 1, cập nhật khi nạp |
| `RoomId` / `RoomTypeId` | số | Phòng làm việc gắn khi mở | Gắn trên bản sao lúc mở |
| `IsPlugin` | bool | Là module nạp động | Shell đặt |
| Siêu dữ liệu, thông tin gói | đối tượng | Kết quả nạp ([mục 4.2](#42-siêu-dữ-liệu-khai-báo-của-module)) | Bộ nạp |
| `Children` | danh sách | Con trong cây module; rỗng trong registry phẳng | Shell |

Nguồn: [E5][E6][E41].

### 4.2 Siêu dữ liệu khai báo của module

Mỗi module khai báo các trường sau trong gói của mình [E18][E42]:

| Trường | Bắt buộc | Ý nghĩa |
|--------|----------|---------|
| Mã | Có | Phải bằng ModuleLink |
| Tên | Có | Tên mặc định. Tên hiển thị thật lấy từ ACS |
| Mô tả | Có | Văn bản tự do |
| Chỉ số ảnh / biểu tượng | Có | Biểu tượng mặc định |
| Nhóm | Có | Nhóm mặc định |
| Kiểu màn hình | Có | 1 = nhúng, 2 = cửa sổ, 3 = hỗn hợp |
| Bật / hiển thị | Có | Cờ khai báo |
| Tên lớp điểm vào | Suy ra | Tên đầy đủ của lớp mang khai báo; shell dùng để tạo điểm vào |
| Phím tắt | Không | Danh sách hành động bàn phím ([mục 3.8](#38-phím-tắt-của-module)) |

Giao diện điểm vào chỉ có một thao tác: `Run(args) → đối tượng màn hình | null` [E23].

### 4.3 Dữ liệu quyền từ ACS

| Thao tác | Đầu vào | Đầu ra được dùng |
|----------|---------|------------------|
| Xác thực quyền theo token | `LOGIN_NAME`, `APPLICATION_CODE`, `APP_VERSION` | `ModuleInRoles` (`ID`, `MODULE_LINK`, `MODULE_NAME`, `PARENT_ID`, `IS_LEAF`, `NUM_ORDER`, `MODULE_GROUP_ID`, `ICON_LINK`, `IS_VISIBLE`, `IS_NOT_SHOW_DIALOG`), `ControlInRoles` (`CONTROL_CODE`) |
| Lấy nhóm module | bộ lọc rỗng | `ID`, `MODULE_GROUP_CODE`, `MODULE_GROUP_NAME`, `NUM_ORDER`, `ICON_LINK` |
| Lấy loại phòng–module (MOS) | `IS_ACTIVE = 1` | `MODULE_LINK`, `ROOM_TYPE_ID` |
| Nút tùy biến (SDA) | theo ModuleLink | `CURRENT_SHORTCUT`, `SHORTCUT` |

URI cụ thể: xem [05-api-catalog-his.md](05-api-catalog-his.md) và [05-api-catalog-others.md](05-api-catalog-others.md). Nguồn: [E1][E3][E9][E5].

### 4.4 Danh sách tham số đầu vào

Quy tắc:

- Danh sách gồm các đối tượng không định kiểu. **Thứ tự không mang nghĩa**: bộ dựng nhận diện từng tham số bằng kiểu dữ liệu [E24].
- Shell luôn thêm mô tả module (kèm phòng) vào **cuối** danh sách. Bên gọi không cần tự thêm [E23].
- Mỗi kiểu chỉ nên xuất hiện một lần. Nếu trùng, bộ dựng mẫu giữ phần tử cuối cùng trùng kiểu [E24].
- Kiểu phải khớp chính xác. Ví dụ, số nguyên 32 bit không khớp với số nguyên dài [E32].

Các kiểu tham số thường gặp (danh sách mở, mỗi module tự quyết định):

| Kiểu | Ý nghĩa thường gặp |
|------|--------------------|
| Mô tả module | Ngữ cảnh module và phòng (luôn có) |
| Số nguyên dài, có thể rỗng | ID thực thể chính, ví dụ ID hồ sơ điều trị |
| Thực thể nghiệp vụ (`V_HIS_*`, `HIS_*`) | Bản ghi đang thao tác |
| Callback có kiểu ([mục 4.6](#46-callback)) | Kênh trả kết quả |
| Danh sách consumer API, danh sách số, danh sách chuỗi, danh sách hành động | Tham số shell cấp cho module hệ thống ([mục 4.5](#45-tham-số-shell-cấp-sẵn)) |

Ví dụ ở module mẫu: nhận `(mô tả module, ID hồ sơ điều trị)` để tạo mới, hoặc `(mô tả module, thực thể thẻ dị ứng)` để sửa. Thiếu cả hai thì trả `null` [E24].

### 4.5 Tham số shell cấp sẵn

Shell chỉ cấp tham số cho những module hệ thống mà ModuleLink chứa một trong các mã đã biết. Module nghiệp vụ nhận danh sách rỗng [E22]. Có các nhóm:

| Nhóm tham số | Ví dụ thành phần |
|--------------|------------------|
| Kết nối backend | consumer SDA, ACS, VVA, CRM |
| Số | kích thước trang (`CONFIG_KEY__NUM_PAGESIZE` theo người dùng, mặc định theo cấu hình ứng dụng) |
| Chuỗi | mã ứng dụng, đường dẫn biểu tượng, định danh khách hàng |
| Hành động của shell | tải lại cấu hình ứng dụng, đặt lại cache theo kiểu, tải lại lệnh giọng nói, xử lý mất token, dựng lại shell sau khi chọn phòng |
| Dữ liệu | danh sách module của registry, danh mục chi nhánh, danh sách ứng dụng |

### 4.6 Callback

Callback là chữ ký hàm có tên. Bên nhận nhận diện callback theo đúng tên kiểu, nên hai chữ ký giống nhau nhưng khác tên không thay thế được cho nhau [E32][E33]. Một số chữ ký dùng chung:

| Tên | Chữ ký | Dùng để |
|-----|--------|---------|
| `DelegateSelectData` | `(object data) → void` | Trả một bản ghi đã chọn hoặc đã lưu |
| `DelegateSelectDatas` | `(object, object) → void` | Trả hai giá trị |
| `DelegateReturnSuccess` | `(bool) → void` | Báo thành công hoặc thất bại |
| `DelegateReturnMutilObject` | `(object[]) → void` | Trả nhiều giá trị |
| `DelegateRefreshData` | `() → void` | Yêu cầu bên gọi tải lại |
| `DelegateRefeshTreatmentPartialData` | `(long treatmentId) → void` | Tải lại một phần hồ sơ điều trị |
| `DelegateCloseForm_Uc` | `(object) → void` | Báo màn hình con đã đóng |
| `RefeshReference` | `() → void` | Shell dựng lại menu và thanh trạng thái sau khi chọn phòng |

Một nhóm callback khác dùng riêng giữa luồng tiếp đón và các thành phần giao diện dùng chung (đặt tiêu điểm, bật/tắt nút lưu, đẩy thông tin thẻ BHYT...). Nhóm này đi kèm hai giao diện đọc cấu hình cho luồng tiếp đón [E33].

### 4.7 Định dạng khóa

| Khóa | Định dạng | Dùng ở |
|------|-----------|--------|
| Tên nút menu | `barItem__{RoomId}__{RoomTypeId}` | Lấy lại phòng khi bấm |
| Mã trang menu theo phòng | `ModuleTypeCode__InRole__{RoomCode}__{RoomTypeId}__[{mã nhóm}]` | Trang và nhóm theo phòng |
| Mã trang menu chung | `ModuleTypeCode__NotInRole[__{mã nhóm}]` | Trang module không gắn loại phòng |
| Khóa tab | `{ModuleLink}_{RoomId}_{RoomTypeId}` hoặc `{ModuleLink}_0` | Chống mở trùng, đóng tab khi đổi phòng |
| Khóa callback lưu trước khi đóng | trùng khóa tab | Gọi khi đóng tab |

Nguồn: [E10][E11][E13][E27][E28].

### 4.8 Thông điệp kênh phát–nhận

| Trường | Kiểu | Ý nghĩa |
|--------|------|---------|
| `CommandCode` | chuỗi | `PubSubADO` hoặc `HIS_ALERT` |
| `JsonData` | chuỗi JSON | Nội dung theo mã lệnh |

Nội dung `PubSubADO` gồm: `actionType` (1 = `RESET`, 2 = `REFRESH_CACHE`), `Message`, `ExecuteTime`, `Uuid`. Nội dung `HIS_ALERT` là thực thể cảnh báo của MOS [E35].

### 4.9 Hợp đồng màn hình với shell

| Điểm móc | Khi nào shell gọi | Module cần làm |
|----------|-------------------|----------------|
| Nhận mô tả module | Lúc tạo | Lưu lại để biết ModuleLink và phòng |
| Dọn dữ liệu riêng | Khi đóng, trước khi giải phóng control | Xóa tham chiếu tới dữ liệu lớn |
| Hủy việc đóng | Trong bước đóng | Tùy chọn, ví dụ khi còn dữ liệu chưa lưu |
| Phương thức phím tắt | Khi bấm phím đã khai báo, nếu màn hình đang ở tab được chọn | Phương thức công khai, không tham số, tên trùng mã hành động |
| Bộ hẹn giờ theo module | Shell hủy khi đóng | Đăng ký qua dịch vụ của shell thay vì tự giữ |

Nguồn: [E31][E38][E40].

## 5. Quy tắc và bất biến

1. **Một chuỗi, ba nơi.** ModuleLink phải trùng nhau ở ba chỗ: `MODULE_LINK` bên ACS, tên tệp gói, và mã trong siêu dữ liệu khai báo. Tên thư mục mã nguồn không quan trọng: module mẫu `AccountBook` có ModuleLink `HIS.Desktop.Plugins.HisAccountBookList` [E15][E16][E43].
2. **Quyền do registry quyết định.** Module chỉ mở được qua shell khi có trong registry, tức là khi được phân quyền. Bộ nạp không tự kiểm tra quyền [E15][E19].
3. **Hiển thị trên menu khác với quyền mở.** `Visible = false` chỉ ẩn khỏi menu [E8][E19].
4. **Nạp lười, một lần mỗi phiên.** Gói chỉ được quét khi mở lần đầu. Kết quả nạp, kể cả thất bại, được giữ tới hết phiên [E14][E15].
5. **Mỗi lần mở dùng bản sao mô tả.** Phòng làm việc được gắn trên bản sao, không sửa mô tả gốc trong registry. Siêu dữ liệu nạp được thì ghi ngược vào mọi mô tả cùng ModuleLink [E5][E21].
6. **Mô tả module luôn là tham số cuối** do shell thêm. Tham số được nhận diện theo kiểu, không theo vị trí [E23][E24].
7. **Cách hiển thị theo loại màn hình trả về.** Kiểu màn hình khai báo chỉ dùng trong luồng tự động mở [E25][E29].
8. **Một tab cho mỗi cặp (module, phòng).** Mở lại thì chuyển tới tab cũ, không tạo tab mới [E27].
9. **Đổi phòng thì đóng tab của phòng bị bỏ** [E7].
10. **Màn hình phải dọn dẹp khi đóng**: hủy bộ hẹn giờ, chạy bước dọn dữ liệu riêng, ghi log mở và đóng module [E38][E40].
11. **Phím tắt chỉ tác động lên tab đang chọn** [E31].
12. **Thư viện nghiệp vụ dùng chung không phải module**: không có trong registry, không có menu, không cần quyền ACS [E34].

## 6. Hiện thực hiện tại (C#)

### 6.1 Thành phần

| Vai trò | Lớp / tệp |
|---------|-----------|
| Bộ nạp gói, registry siêu dữ liệu | `PluginManager`, `PluginLoader`, `PluginInfo`, `ExtensionInfo`, `Platform` trong `Common/Inventec.Desktop/Inventec.Desktop.Core/` |
| Khai báo module | `[assembly: Inventec.Desktop.Core.Plugin]` (`PluginAttribute.cs`) cho gói; `[ExtensionOf(typeof(DesktopRootExtensionPoint), …)]` (`ExtensionOfAttribute.cs`) cho lớp điểm vào |
| Giao diện điểm vào | `IDesktopRoot.Run(object[] args)`; lớp cơ sở `ModuleBase` (`Module/ModuleBase.cs`) |
| Mô tả module | `Inventec.Desktop.Common.Modules.Module` (`Common/Inventec.Desktop/Inventec.Desktop.Common.Module/Module.cs`), cây: `ModuleManager.GenerateListTree` |
| Registry, menu | `HIS.Desktop.Base.Menu`, `ModuleADO`, `DATA`; biến toàn cục `GlobalVariables.currentModuleRaws` (phẳng), `currentModules` (cây) |
| Mở module | `HIS.Desktop.Utility.PluginInstance.GetPluginInstance`; `HIS.Desktop.ModuleExt.PluginInstanceBehavior.ShowModule`; `ButtonMenuProcessor` |
| Tab | `HIS.Desktop.ModuleExt.TabControlBaseProcess` (`TabControlProcess.cs`) |
| Phím tắt | `HIS/HIS.Desktop/Base/ToolStripBuilder.cs`, `frmMainPlus__ShortCut.cs`, `ToolSetActionComponent`, lớp `KeyboardWorker` trong từng module |
| Màn hình cơ sở | `HIS.Desktop.Utility.FormBase`, `UserControlBase` |
| Callback | `HIS/HIS.Desktop.Common/Delegate.cs`, `HIS/HIS.Desktop.DelegateRegister/` |
| Kênh phát–nhận | `HIS/HIS.Desktop.LocalStorage.PubSub/` (`PubSubAction`, `PubSubProcessor`, client `Inventec.Common.WSPubSub`) |

### 6.2 Cấu trúc thư mục chuẩn của một module

Module mẫu đầy đủ vai trò: `HIS/Plugins/HIS.Desktop.Plugins.AllergyCardCreate/`.

```
HIS.Desktop.Plugins.AllergyCardCreate/
├── AllergyCardCreateProcessor.cs        Điểm vào: khai báo ExtensionOf + IDesktopRoot.Run
├── AllergyCardCreate/
│   ├── IAllergyCardCreate.cs            Giao diện bộ dựng: object Run()
│   ├── AllergyCardCreateFactory.cs      Tạo behavior từ (CommonParam, object[] args)
│   └── AllergyCardCreateBehavior.cs     Nhận diện args theo kiểu, tạo màn hình
├── frmAllergyCardCreate.cs (+ .Designer.cs, .resx)   Màn hình cửa sổ
├── UC_AllergyCardCreate.cs (+ .Designer.cs, .resx)   Màn hình nhúng
├── ModuleLinkString.cs                  Hằng ModuleLink và lời gọi ShowModule
├── HisRequestUriStore.cs                URI riêng của module
├── Validate.cs, AllergenicADO.cs        Kiểm tra dữ liệu, ADO
├── Resources/                           Lang.*.resx, Message.Lang.*.resx, ResourceLanguageManager, ResourceMessage
├── Properties/AssemblyInfo.cs           [assembly: Inventec.Desktop.Core.Plugin]
└── HIS.Desktop.Plugins.AllergyCardCreate.csproj   AssemblyName = ModuleLink
```

Biến thể tối giản: `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/` không có Factory/Behavior. Lớp điểm vào nằm trong tệp `HisMachineProcesser.cs` và tự tạo màn hình.

Vai trò trung lập tương ứng: điểm vào → bộ dựng (giao diện + nhà máy + hành vi) → màn hình (cửa sổ hoặc nhúng) → kho chuỗi ngôn ngữ → khai báo gói.

### 6.3 Bảng bằng chứng

| Mã | Khẳng định | Nguồn |
|----|-----------|-------|
| E1 | Gọi ACS authorize với login, app code, version từ `readme.txt`; có `ControlInRoles` | `HIS/HIS.Desktop/Base/Menu.cs:76-81`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:768` |
| E2 | `ACS401` → báo hết phiên, `ActionLostToken`, dừng | `HIS/HIS.Desktop/Base/Menu.cs:82-89` |
| E3 | Bỏ trùng theo `ID`, dịch, lấy `ACS_MODULE_GROUP` | `HIS/HIS.Desktop/Base/Menu.cs:111-134` |
| E4 | Tạo mô tả cho module có `MODULE_LINK`, bỏ qua nếu rỗng; cha tra trong `ModuleInRoles` | `HIS/HIS.Desktop/Base/Menu.cs:136-171`, `HIS/HIS.Desktop/Base/Menu.cs:144-155` |
| E5 | Mô tả mặc định kiểu UC + siêu dữ liệu giữ chỗ; khi nạp thì gắn siêu dữ liệu, kiểu màn hình, phím tắt, áp `SDA_CUSTOMIZE_BUTTON`, gọi `BuildToolStrip` | `HIS/HIS.Desktop/Base/Menu.cs:152`, `HIS/HIS.Desktop/Base/Menu.cs:168`, `HIS/HIS.Desktop.Utility/PluginInstance.cs:42-139` |
| E6 | Sắp xếp, lưu registry phẳng, dựng cây | `HIS/HIS.Desktop/Base/Menu.cs:258-278`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Module/ModuleManager.cs:46-67` |
| E7 | Chọn lại phòng → đóng tab phòng bị bỏ, dựng lại menu | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1188-1200`, `HIS/HIS.Desktop/Base/Menu.cs:447-476` |
| E8 | Menu chỉ lấy `Visible` và không có cha | `HIS/HIS.Desktop/Base/Menu.cs:500` |
| E9 | Loại phòng của module lấy từ `HIS_ROOM_TYPE_MODULE` đang hoạt động | `HIS/HIS.Desktop/Base/ModuleADO.cs:63-72`, `HIS/HIS.Desktop/Base/DATA.cs:36-49` |
| E10 | Trang chung cho module không gắn loại phòng, gom theo nhóm | `HIS/HIS.Desktop/Base/Menu.cs:725-768` |
| E11 | Một trang mỗi phòng làm việc, gắn `RoomId`/`RoomTypeId`, tùy chọn tên trang cho buồng | `HIS/HIS.Desktop/Base/Menu.cs:614-713` |
| E12 | Ngưỡng `His.Desktop.MaxTabPageItemCount`, nút MenuAll | `HIS/HIS.Desktop/Base/Menu.cs:53`, `HIS/HIS.Desktop/Base/Menu.cs:813-816`, `HIS/HIS.Desktop/Base/Menu.cs:936-951`, `HIS/HIS.Desktop.ModuleExt/ButtonMenuProcessor.cs:126-136` |
| E13 | Nút giữ bản sao mô tả, tên nút mã hóa phòng; xử lý bấm, đặt phòng cho mẫu in, gọi tự mở sau ChooseRoom | `HIS/HIS.Desktop/Base/Menu.cs:838-840`, `HIS/HIS.Desktop.ModuleExt/ButtonMenuProcessor.cs:74-122` |
| E14 | Tập yêu cầu nạp chỉ được ghi trong `LoadSinglePluginInfo`; danh sách ứng viên rỗng khi tập rỗng | `Common/Inventec.Desktop/Inventec.Desktop.Core/PluginLoader.cs:171-181`, `Common/Inventec.Desktop/Inventec.Desktop.Core/PluginManager.cs:238-243`, `HIS/HIS.Desktop/Base/Menu.cs:175-183` |
| E15 | Đánh dấu yêu cầu, nạp một lần, khớp không phân biệt hoa thường; lần sau chỉ tra | `Common/Inventec.Desktop/Inventec.Desktop.Core/PluginManager.cs:229-300` |
| E16 | Thư mục module từ cấu hình, quét đệ quy, lọc theo tên tệp = ModuleLink | `Common/Inventec.Desktop/Inventec.Desktop.Core/Platform.cs:274-294`, `HIS/HIS.Desktop/App.config:70`, `Common/Inventec.Desktop/Inventec.Desktop.Core/PluginLoader.cs:118-130`, `Common/Inventec.Desktop/Inventec.Desktop.Core/Utilities/FileProcessor.cs:68-75` |
| E17 | Gói phải có `PluginAttribute`; xử lý lỗi nạp | `Common/Inventec.Desktop/Inventec.Desktop.Core/PluginLoader.cs:239-300` |
| E18 | Tìm lớp có `ExtensionOf`, kiểm tra hợp lệ, tạo `ExtensionInfo`; `FormalName` = tên đầy đủ của lớp | `Common/Inventec.Desktop/Inventec.Desktop.Core/PluginInfo.cs:48-110`, `Common/Inventec.Desktop/Inventec.Desktop.Core/ExtensionInfo.cs:157-160` |
| E19 | `ShowModule(moduleLink, …)` tra `currentModuleRaws`, không thấy → ArgumentException và thông báo | `HIS/HIS.Desktop.ModuleExt/PluginInstanceBehavior.cs:1246-1271` |
| E20 | Không nạp được → ghi cảnh báo, trả `null` | `HIS/HIS.Desktop.Utility/PluginInstance.cs:45-54`, `Common/Inventec.Desktop/Inventec.Desktop.Core/PluginManager.cs:248-253` |
| E21 | Bản sao mô tả kèm phòng | `HIS/HIS.Desktop.ModuleExt/ButtonMenuProcessor.cs:155-189`, `HIS/HIS.Desktop.ModuleExt/PluginInstanceBehavior.cs:1306-1316`, `HIS/HIS.Desktop.Utility/PluginInstance.cs:226-260` |
| E22 | `AddItemIntoListArg` cấp tham số theo mã ModuleLink hệ thống | `HIS/HIS.Desktop.ModuleExt/PluginInstanceBehavior.cs:548-1040` |
| E23 | Tạo điểm vào theo `FormalName`, thêm mô tả vào cuối args, gọi `Run` | `HIS/HIS.Desktop.Utility/PluginInstance.cs:149-173`, `Common/Inventec.Desktop/Inventec.Desktop.Core/IDesktopRoot.cs:41` |
| E24 | Processor → Factory → Behavior nhận diện args theo kiểu | `HIS/Plugins/HIS.Desktop.Plugins.AllergyCardCreate/AllergyCardCreateProcessor.cs:56-70`, `HIS/Plugins/HIS.Desktop.Plugins.AllergyCardCreate/AllergyCardCreate/AllergyCardCreateFactory.cs:29-36`, `HIS/Plugins/HIS.Desktop.Plugins.AllergyCardCreate/AllergyCardCreate/AllergyCardCreateBehavior.cs:38-77` |
| E25 | Hiển thị theo loại đối tượng; nhánh theo `ModuleTypeId` đã bị chú thích | `HIS/HIS.Desktop.ModuleExt/PluginInstanceBehavior.cs:1328-1380` |
| E26 | Kiểm tra đầu vào và các nhánh lỗi của `ShowModule` | `HIS/HIS.Desktop.ModuleExt/PluginInstanceBehavior.cs:1291-1319`, `HIS/HIS.Desktop.ModuleExt/PluginInstanceBehavior.cs:1382-1408` |
| E27 | Khóa tab, chuyển tới tab cũ, tiêu đề kèm phòng, nút danh sách tab, đặt tiêu điểm | `HIS/HIS.Desktop.ModuleExt/TabControlProcess.cs:409-467`, `HIS/HIS.Desktop.ModuleExt/TabControlProcess.cs:548-567`, `HIS/HIS.Desktop.LocalStorage.LocalData/WorkPlace.cs:46-58` |
| E28 | Callback lưu trước khi đóng theo khóa tab; đóng tab | `HIS/HIS.Desktop.ModuleExt/TabControlProcess.cs:33-37`, `HIS/HIS.Desktop.ModuleExt/TabControlProcess.cs:101-124`, `HIS/HIS.Desktop.ModuleExt/TabControlProcess.cs:203-295` |
| E29 | Tự động mở module sau khi chọn phòng | `HIS/HIS.Desktop.ModuleExt/ButtonMenuProcessor.cs:39`, `HIS/HIS.Desktop.ModuleExt/ButtonMenuProcessor.cs:191-268` |
| E30 | Khai báo hành động bàn phím; mã đầy đủ = `{lớp}:{actionID}` | `Common/Inventec.Desktop/Inventec.Desktop.Core/Actions/KeyboardActionAttribute.cs:50`, `Common/Inventec.Desktop/Inventec.Desktop.Core/Actions/ActionAttribute.cs:49-52`, `Common/Inventec.Desktop/Inventec.Desktop.Core/ToolSetActionComponent.cs:36-46` |
| E31 | Gom phím toàn cục, bỏ Ctrl+C/V, gọi phương thức trên tab đang chọn | `HIS/HIS.Desktop/Base/ToolStripBuilder.cs:114-206`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__ShortCut.cs:42-93`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1144-1145` |
| E32 | Quy ước gọi module khác, hằng ModuleLink | `HIS/Plugins/HIS.Desktop.Plugins.AllergyCardCreate/ModuleLinkString.cs:28-37`, `HIS/HIS.Desktop.ModuleExt/PluginInstanceBehavior.cs:1062-1073`, `.claude/rules/inter_plugin.md` |
| E33 | Chữ ký callback dùng chung và nhóm callback của luồng tiếp đón | `HIS/HIS.Desktop.Common/Delegate.cs:26-44`, `HIS/HIS.Desktop.DelegateRegister/DelegateRegister.cs:30-76`, `HIS/HIS.Desktop.DelegateRegister/IRegisterAppConfig.cs:26`, `HIS/HIS.Desktop.DelegateRegister/IRegisterHisConfig.cs:26`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineProcesser.cs:77-88` |
| E34 | Library plugin không có `[assembly: Plugin]`, được tạo trực tiếp | `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/Properties/AssemblyInfo.cs:8`, `HIS/Plugins/HIS.Desktop.Plugins.AllergyCardCreate/UC_AllergyCardCreate.cs:1507` |
| E35 | Kênh phát–nhận: cấu hình, kết nối, xử lý lệnh, hủy | `HIS/HIS.Desktop.LocalStorage.PubSub/Config/HisConfigCFG.cs:31-69`, `HIS/HIS.Desktop.LocalStorage.PubSub/PubSubProcessor.cs:39-62`, `HIS/HIS.Desktop.LocalStorage.PubSub/PubSubAction.cs:62-230`, `HIS/HIS.Desktop.LocalStorage.PubSub/PubSubAction.cs:489-527`, `HIS/HIS.Desktop.LocalStorage.PubSub/ADO/PubSubADO.cs:27-38`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:297-308`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2026-2027` |
| E36 | Không có bus sự kiện trong tiến trình | Tìm `EventAggregator\|MessageBus\|EventBus` trong `HIS/`, `Common/`: không có kết quả |
| E37 | Truyền phòng khi gọi module khác | `HIS/HIS.Desktop.ModuleExt/PluginInstanceBehavior.cs:1062-1066`, `HIS/Plugins/HIS.Desktop.Plugins.AllergyCardCreate/ModuleLinkString.cs:30-37` |
| E38 | Khởi tạo, OnLoad, log OpenModule, bộ hẹn giờ theo module | `HIS/HIS.Desktop.Utility/FormBase.cs:91-130`, `HIS/HIS.Desktop.Utility/FormBase.cs:166-187`, `HIS/HIS.Desktop.Utility/FormBase.cs:386-440`, `HIS/HIS.Desktop.Utility/UserControlBase.cs:73-98`, `HIS/HIS.Desktop.Utility/UserControlBase.cs:226-250` |
| E39 | Ẩn control theo cấu hình theo ModuleLink | `HIS/HIS.Desktop.Utility/UserControlBase.cs:396-482`, `HIS/HIS.Desktop.Utility/HideControlInControlProcess.cs:36-56` |
| E40 | Đóng cửa sổ / tab: tùy chọn ẩn, hủy đóng, dọn dẹp, log CloseModule | `HIS/HIS.Desktop.Utility/FormBase.cs:193-218`, `HIS/HIS.Desktop.Utility/FormBase.cs:249-337`, `HIS/HIS.Desktop.Utility/UserControlBase.cs:100-200`, `HIS/HIS.Desktop.ModuleExt/TabControlProcess.cs:203-272` |
| E41 | Trường của mô tả module, hằng kiểu màn hình | `Common/Inventec.Desktop/Inventec.Desktop.Common.Module/Module.cs:30-32`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Module/Module.cs:95-115` |
| E42 | Tham số khai báo của module | `Common/Inventec.Desktop/Inventec.Desktop.Core/ExtensionOfAttribute.cs:103-127`, `HIS/Plugins/HIS.Desktop.Plugins.AllergyCardCreate/AllergyCardCreateProcessor.cs:33-43`, `HIS/Plugins/HIS.Desktop.Plugins.AllergyCardCreate/Properties/AssemblyInfo.cs:4` |
| E43 | Tên gói = ModuleLink, tên thư mục không quan trọng | `HIS/Plugins/HIS.Desktop.Plugins.AccountBook/AccountBookProcessor.cs:33-43`, `HIS/Plugins/HIS.Desktop.Plugins.AccountBook/HIS.Desktop.Plugins.HisAccountBookList.csproj:11`, `HIS/Plugins/HIS.Desktop.Plugins.AllergyCardCreate/HIS.Desktop.Plugins.AllergyCardCreate.csproj:11` |

### 6.4 Trình tự gọi trong mã

- Sau đăng nhập: `frmLoadConfigSystem` gọi `menu.Init` → `menu.ProcessDataModule` → `menu.SetModuleToGlobalVariables` (`HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1043`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1063-1100`). Sau đó `frmMain` gọi `GenerateMenu` (`HIS/HIS.Desktop/Modules/Main/frmMain.cs:626-631`).
- Mở module: `ButtonMenuProcessor.MenuItemClick` → `ItemClickProcess` → `PluginInstanceBehavior.ShowModule` → `PluginInstance.GetPluginInstance` → `Platform.LoadSingleAssembly` (`Common/Inventec.Desktop/Inventec.Desktop.Core/Platform.cs:396-405`) → `Activator.CreateInstance(type) as IDesktopRoot` → `Run` → `TabControlBaseProcess.TabCreating` hoặc `Form.Show`/`ShowDialog`.

### 6.5 Mã tồn tại nhưng không tham gia luồng

| Mã | Tình trạng | Nguồn |
|----|-----------|-------|
| `Menu.IsVisible`, `Menu.IsEnable` (gọi `ModuleBase.IsEnable` qua reflection) | Có khai báo, không có điểm gọi. Các processor override `IsEnable` nhưng giá trị không ảnh hưởng menu | `HIS/HIS.Desktop/Base/Menu.cs:302-376`, `Common/Inventec.Desktop/Inventec.Desktop.Core/Module/ModuleBase.cs:35-45` |
| `HIS/HIS.Desktop/Base/UserControlWorker.cs` | Toàn bộ nội dung bị chú thích | `HIS/HIS.Desktop/Base/UserControlWorker.cs:25-104` |
| `PluginInstanceInitWorker` (bể màn hình tạo sẵn) | Chỉ được thêm qua `AddPluginPage` (ModuleExt và nhánh lệnh giọng nói). Lệnh lấy ra khỏi bể đã bị chú thích ở `ExecuteRoom` | `HIS/HIS.Desktop.LocalStorage.LocalData/PluginInstanceInitWorker.cs:34-104`, `HIS/HIS.Desktop.ModuleExt/TabControlProcess.cs:73-99`, `HIS/HIS.Desktop.Utility/VoiceCommandTabControlProcess.cs:87` |
| `PluginInstance.InitLoadPluginWithExistsInstance` | Lời gọi `RunInit` bị chú thích | `HIS/HIS.Desktop.Utility/PluginInstance.cs:200-224` |
| Cache siêu dữ liệu gói (`pxpx`, checksum) | `TryLoadCachedMetadata`/`SaveCachedMetadata` không được `LoadPluginInfo`/`LoadSinglePluginInfo` gọi | `Common/Inventec.Desktop/Inventec.Desktop.Core/PluginLoader.cs:199-237`, `Common/Inventec.Desktop/Inventec.Desktop.Core/PluginManager.cs:355-374` |
| Nạp nền các gói còn lại (`BackgroundAssemblyLoader`) | `EnableBackgroundAssemblyLoading` có khai báo nhưng không có điểm gọi trong `HIS/` và `Common/` | `Common/Inventec.Desktop/Inventec.Desktop.Core/PluginManager.cs:43-49`, `Common/Inventec.Desktop/Inventec.Desktop.Core/PluginManager.cs:200-209` |

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

**Phụ thuộc nền tảng:**

- Phát hiện module dựa vào reflection của .NET: nạp gói, đọc attribute cấp gói (`PluginAttribute`), đọc attribute cấp lớp (`ExtensionOf`), rồi tạo đối tượng bằng `Activator.CreateInstance` theo tên lớp. Khi viết lại, có thể thay bằng một **manifest tĩnh** (ModuleLink → hàm tạo) sinh lúc build, hoặc bảng đăng ký tường minh. Bản viết lại vẫn phải giữ bất biến "một chuỗi, ba nơi".
- Cơ chế khai báo extension point (`DesktopRootExtensionPoint`, `Common/Inventec.Desktop/Inventec.Desktop.Core/Platform.cs:89-90`) là framework kiểu plugin của Inventec, không phải MEF chuẩn của .NET.
- Danh sách tham số `object[]` cùng phép nhận diện theo kiểu (`is long?`, `is V_HIS_…`, `is DelegateSelectData`) là contract ngầm, chỉ hiểu được khi đọc Behavior của module đích. Khi viết lại nên chuyển thành **kiểu tham số có tên cho từng module**, ví dụ một bản ghi `{treatmentId?, allergyCard?, onSaved?}`. Có thể sinh contract này bằng cách quét các vòng lặp `entity[i] is …` trong `*Behavior.cs`.
- Callback là `delegate` của C#. Bên nhận phân biệt theo tên kiểu delegate, nên trên nền tảng khác cần một kiểu hàm có nhãn, hoặc trường có tên trong tham số.
- Hiển thị dựa vào lớp cơ sở của WinForms/DevExpress: `Form` cho cửa sổ (`ShowDialog` là modal), `UserControl` gắn vào `XtraTabPage`. Menu dùng `RibbonControl`/`BarButtonItem`. Phím tắt dùng `BarShortcut` cùng reflection `type.GetMethod(actionId)`.
- Giải phóng dựa vào `Dispose`, `ModuleControlDispose.DisposeAllControl` và gọi `GC.Collect()` hai lần. Trên nền tảng có GC khác hoặc không có GC, cần ánh xạ lại bước "dọn dữ liệu riêng" (`ProcessDisposeModuleDataAfterClose`) thành một hook đóng tường minh.
- Các bước nền khi mở (ẩn control, nút tùy biến, cấu hình in, cỡ chữ) chạy trên `Thread` rồi `Invoke` về luồng UI.
- Shell được gọi qua reflection theo tên phương thức (`BuildToolStrip`, `ResetAllTabpageToDefault`, `InitStatusBar`, `LoadGridMenuTabPageExt`). Lý do là `HIS.Desktop.ModuleExt` và `HIS.Desktop.Utility` không tham chiếu tới project của shell. Bản viết lại nên dùng một giao diện dịch vụ shell.

**Hành vi cần quyết định giữ hay sửa:**

- Nạp thất bại thì hỏng tới hết phiên ([mục 5](#5-quy-tắc-và-bất-biến) bất biến 4). Bản viết lại có thể cho phép thử lại.
- Mỗi lần nạp lười, bộ nạp duyệt đệ quy **toàn bộ** tệp `*.dll` trong thư mục module (`Common/Inventec.Desktop/Inventec.Desktop.Core/PluginLoader.cs:176`). Số tệp này tăng theo số module, nên đây là chi phí I/O ở lần mở đầu của mỗi module. Đếm số module hiện có bằng `ls -d HIS/Plugins/HIS.Desktop.Plugins.* | wc -l`.
- Shell tạo màn hình **trước** rồi mới kiểm tra tab trùng khóa. Khi tab đã tồn tại, màn hình mới bị bỏ mà không được giải phóng tường minh (`HIS/HIS.Desktop.ModuleExt/TabControlProcess.cs:420-427`). Bản viết lại nên kiểm tra khóa tab trước khi dựng màn hình.
- Bộ nạp có tên tập là `PluginHasAuthenticates` nhưng không kiểm tra quyền. Quyền chỉ được bảo đảm vì bên mở tra registry. Đường `PluginInstance.GetPluginInstance` nhận thẳng một mô tả, nên module có thể mở module ngoài registry nếu tự dựng mô tả `[Suy luận]`.
- Hai hàm sao chép mô tả gần như trùng nhau (`ButtonMenuProcessor.CreateModuleData`, `PluginInstance.GetModuleWithWorkingRoom`). Nên gộp thành một.
- Biến toàn cục `GlobalVariables.currentModuleRaws` là registry chung, có thể sửa từ mọi nơi. Bản viết lại nên đóng gói registry sau một dịch vụ chỉ đọc.

## 8. Câu hỏi mở / suy luận chưa xác minh

1. `[Suy luận]` Kiểu màn hình 3 ("hỗn hợp", `MODULE_TYPE_ID__COMBO`) chỉ thấy dùng trong luồng tự động mở, và ở đó shell quyết định theo loại đối tượng trả về. Chưa rõ backend hay ACS có dùng giá trị này không.
2. `[Suy luận]` Có thể mở module ngoài registry qua `PluginInstance.GetPluginInstance` với mô tả tự dựng (xem mục 7). Chưa tìm được module nào làm vậy. Cần quét các lời gọi `GetPluginInstance(new Module(...))` để xác nhận.
3. Tùy chọn "ẩn thay vì đóng" đọc cùng khóa `HIS.Desktop.FormClosingOption` nhưng từ hai nguồn: cửa sổ đọc cấu hình theo người dùng (`HIS/HIS.Desktop.Utility/FormBase.cs:198-199`), tab đọc cấu hình toàn viện (`HIS/HIS.Desktop.ModuleExt/TabControlProcess.cs:208-209`). Ngoài ra, tab kiểm tra theo `GlobalVariables.CurrentModuleSelected` chứ không theo module của tab bị đóng. Cần xác nhận đây là ý đồ hay lỗi.
4. `[Suy luận]` Màn hình bị bỏ khi tab đã tồn tại (mục 7) có thể làm rò bộ nhớ, vì cả việc nạp dữ liệu trong hàm khởi tạo cũng đã chạy. Cần đo thực tế.
5. Module cha được tra trong `ModuleInRoles` **gốc** (chưa bỏ trùng). Nếu danh sách này có hai bản ghi cùng `ID` với module cha, phép tra ném ngoại lệ, bị bắt lại, và module con bị coi là gốc (`HIS/HIS.Desktop/Base/Menu.cs:144`, `HIS/HIS.Desktop/Base/Menu.cs:286-300`). Chưa rõ ACS có bao giờ trả bản ghi trùng không. Bước 3 của mục 3.2 chỉ bỏ trùng trên bản sao dùng để duyệt.
6. Module có cha không xuất hiện trên menu chính (mục 3.3 bước 1), nhưng vẫn nằm trong cây dùng cho phím tắt. `[Suy luận]` Module con được mở từ bên trong module cha, hoặc qua MenuAll. Cần đội nghiệp vụ xác nhận vai trò của cây cha–con bên ACS.
7. `[Suy luận]` Lệnh `REFRESH_CACHE` của kênh phát–nhận hiện chỉ hiển thị thông báo, chưa thấy mã thực sự tải lại cache (`HIS/HIS.Desktop.LocalStorage.PubSub/PubSubAction.cs:489-500`). Có thể việc tải lại do cơ chế khác đảm nhận, xem [06-data-cache.md](06-data-cache.md).
8. Phiên bản ứng dụng gửi lên ACS đọc từ `readme.txt`. Định dạng tệp này và vai trò của phiên bản phía ACS chưa được xác minh.
