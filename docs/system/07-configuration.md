# Cấu hình

> Phạm vi: các lớp cấu hình phía client (máy trạm, toàn viện, theo người dùng, theo module, tùy biến giao diện), thứ tự nạp, thứ tự ưu tiên và cách module đọc khóa · Nguồn chính: `HIS/HIS.Desktop.LocalStorage.*`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs`, `HIS/HIS.Desktop/App.config`, `Common/Inventec.Common/Inventec.Common.XmlConfig/` · Mức xác minh: Một phần (khẳng định trong section 3–5 đều có nguồn ở section 6; điểm chưa xác minh gắn `[Suy luận]` và gom ở section 8)

## 1. Mục đích và phạm vi

File này đặc tả **cấu hình được nạp từ đâu, khi nào, và module đọc nó ra sao**. Một bản viết lại cần giữ đúng các nguồn cấu hình, thời điểm nạp, quy tắc lấy giá trị khi thiếu khóa và cách dữ liệu tùy biến điều khiển giao diện.

Ngoài phạm vi:

- Ý nghĩa nghiệp vụ của từng khóa toàn viện. Có hàng nghìn khóa, mỗi module tự khai báo; xem tài liệu từng module `docs/{ModuleLink}.md`.
- Cache dữ liệu danh mục: xem [06-data-cache.md](06-data-cache.md).
- Trạng thái control ghi nhớ (ControlState): xem [10-ui-conventions.md](10-ui-conventions.md).
- Quy trình cài đặt, sửa cấu hình máy trạm khi vận hành: xem [13-operations.md](13-operations.md). File đó dẫn chiếu bảng khóa ở mục 4.4 của file này.

## 2. Khái niệm

Thuật ngữ chung (Shell, Module, Định danh module, Cấu hình toàn viện, Cấu hình theo người dùng, Cấu hình máy trạm) xem [00-index.md mục 5](00-index.md#5-thuật-ngữ). File này dùng thêm:

| Thuật ngữ trung lập | Tên trong code | Định nghĩa |
|---------------------|----------------|------------|
| Lớp cấu hình | `*ConfigLoader`, `*Worker` | Một nguồn cấu hình có kho riêng, cách nạp riêng, hàm đọc riêng. Mỗi lớp có không gian tên khóa riêng |
| Tệp địa chỉ backend | `ConfigSystem.xml` | Tệp cục bộ cạnh chương trình, chứa địa chỉ gốc của từng backend |
| Tệp tham số chạy | `App.config` (khi chạy là `HIS.exe.config`) | Tệp cục bộ dạng khóa–giá trị: thời gian chờ, đường dẫn, thiết bị, tài khoản tích hợp |
| Kho cục bộ hệ điều hành | Registry nhánh `SOFTWARE\INVENTEC\<mã ứng dụng>` | Lưu chi nhánh đang chọn và ngôn ngữ cho từng bản cài |
| Cấu hình dùng chung SDA | `SDA_CONFIG` | Khóa cấu hình chung của backend SDA, phần lớn ánh xạ "khóa → mã danh mục" (tiền tố `DBCODE.*`) |
| Cấu hình phân hệ | `LIS_CONFIG`, `EMR_CONFIG` | Khóa cấu hình riêng của backend xét nghiệm và bệnh án điện tử |
| Khóa ứng dụng mặc định | `SDA_CONFIG_APP` | Khai báo khóa cấu hình ứng dụng kèm giá trị mặc định |
| Giá trị theo người dùng | `SDA_CONFIG_APP_USER` | Giá trị một người dùng đặt riêng cho một khóa ứng dụng |
| Quy tắc ẩn thành phần | `SDA_HIDE_CONTROL` | Bản ghi ẩn một thành phần giao diện của một module |
| Quy tắc tùy biến nút | `SDA_CUSTOMIZE_BUTTON` | Bản ghi đổi nhãn hoặc phím tắt của một thành phần trong module |
| Quy tắc tùy biến giao diện | `SDA_CUSTOMIZE_UI` | Bản ghi chọn thành phần nhận con trỏ nhập mặc định |
| Đường dẫn thành phần | `CONTROL_PATH`, `BUTTON_PATH` | Chuỗi tên các thành phần giao diện từ ngoài vào trong, nối bằng dấu `.` |
| Mã ứng dụng | `Inventec.Desktop.ApplicationCode` / `APP_CODE` | Mã định danh ứng dụng client, dùng để lọc cấu hình theo ứng dụng |
| Chi nhánh làm việc | `BRANCH_ID`, `BRANCH_CODE` | Cơ sở của bệnh viện mà phiên đang làm việc |

## 3. Đặc tả hành vi

### 3.1 Bảng các lớp cấu hình

| # | Lớp (tên trung lập) | Nguồn | Phạm vi | Thời điểm nạp | Cách đọc | Bằng chứng |
|---|---------------------|-------|---------|---------------|----------|------------|
| L1 | Địa chỉ backend | Tệp `ConfigSystem.xml` cục bộ | Máy trạm | Trước khi gọi bất kỳ backend nào | Biến địa chỉ `URI_API_*` | E1–E4 |
| L2 | Tham số chạy | Tệp `App.config` cục bộ | Máy trạm | Khi thành phần dùng khóa được khởi tạo lần đầu | Đọc trực tiếp theo tên khóa | E5, mục 4.4 |
| L3 | Trạng thái bản cài | Kho cục bộ hệ điều hành | Máy trạm + tài khoản hệ điều hành + thư mục cài | Khi cần chi nhánh hoặc ngôn ngữ | Đọc theo tên giá trị | E6, E7 |
| L4 | Cấu hình dùng chung SDA | Backend SDA (`SDA_CONFIG`) | Toàn hệ thống, không lọc chi nhánh | Trước đăng nhập, song song với L5 | Theo khóa | E8–E11 |
| L5 | Cấu hình toàn viện | Backend MOS (`HIS_CONFIG`) | Toàn viện, lọc theo chi nhánh | Trước đăng nhập; nạp lại sau đăng nhập khi đổi chi nhánh | Theo khóa, có ép kiểu | E12–E17 |
| L6a | Cấu hình xét nghiệm | Backend LIS (`LIS_CONFIG`) | Toàn viện | Cùng lúc nạp lại L5 sau đăng nhập, chỉ khi viện bật tích hợp LIS | Theo khóa | E18 |
| L6b | Cấu hình bệnh án điện tử | Backend EMR (`EMR_CONFIG`) | Toàn viện | Khi một module cần, module tự yêu cầu nạp | Theo khóa | E19 |
| L7 | Cấu hình ứng dụng theo người dùng | Backend SDA (`SDA_CONFIG_APP` + `SDA_CONFIG_APP_USER`) | Ứng dụng + người dùng | Sau đăng nhập; nạp lại khi đổi người dùng/chi nhánh hoặc sau khi người dùng sửa | Theo khóa, có ép kiểu | E20–E25 |
| L8 | Tùy biến giao diện | Backend SDA (`SDA_HIDE_CONTROL`, `SDA_CUSTOMIZE_BUTTON`, `SDA_CUSTOMIZE_UI`) | Ứng dụng (+ chi nhánh với quy tắc ẩn) | Sau đăng nhập, cùng lúc với L7 | Theo định danh module | E26–E33 |
| L9 | Cấu hình loại in theo module | Backend SAR (`SAR_PRINT_TYPE_CFG`) | Chi nhánh | **Hiện không nạp**: lời gọi nạp bị vô hiệu ở mọi điểm | Theo định danh module | E34 |
| L10 | Hằng cấu hình của module | Mã của từng module (thư mục `Config/`) | Module | Khi màn hình module nạp | Đọc từ L5/L7/L6 rồi giữ trong biến của module | E35–E37 |

Lớp L1–L3 không cần đăng nhập. L4, L5 gọi backend trước đăng nhập. L7, L8 cần tên đăng nhập nên chỉ nạp được sau xác thực (E22).

### 3.2 Thứ tự nạp

Phần đăng nhập, chọn phòng và phiên thuộc [02-bootstrap-login-session.md](02-bootstrap-login-session.md); vòng đời màn hình module thuộc [03-plugin-lifecycle.md](03-plugin-lifecycle.md). Mục này chỉ mô tả các bước liên quan đến cấu hình.

Có hai đường nạp sau đăng nhập. Đăng nhập thường đi đường "nạp tăng dần", chỉ nạp lại những gì thay đổi. Tự đăng nhập bằng token đã lưu đi đường "nạp đầy đủ" (E38–E41).

```mermaid
flowchart TD
    A["Khởi động shell"] --> B["Đọc tệp địa chỉ backend (L1)"]
    B --> C["Song song: nạp cấu hình dùng chung SDA (L4) và cấu hình toàn viện (L5)"]
    C --> D["Đọc khóa máy chủ cập nhật từ L5, ghi đè địa chỉ cập nhật của L2"]
    D --> E{"Có token đã lưu và còn hiệu lực?"}
    E -- "Có" --> F["Nạp đầy đủ"]
    E -- "Không" --> G["Màn hình đăng nhập"]
    G --> H["Xác thực thành công"]
    H --> I["Nạp lại L5 để đọc chính sách mật khẩu"]
    I --> J["Nạp tăng dần"]
    F --> K["Nạp L7 và L8"]
    K --> L["Nạp lại L5 và L6a"]
    J --> M{"Đổi chi nhánh, đổi người dùng hoặc L7 đang rỗng?"}
    M -- "Có" --> K2["Nạp L7 và L8"]
    M -- "Không" --> N{"Đổi chi nhánh hoặc chưa có menu?"}
    K2 --> N
    N -- "Có" --> L
    N -- "Không" --> P["Dựng menu, nạp module"]
    L --> Q["Nạp cache danh mục, dựng menu"]
    Q --> P
    P --> R["Người dùng mở module"]
    R --> S["Module đọc khóa của mình (L10), có thể tự nạp L6b"]
    R --> T["Áp dụng L8 lên màn hình module"]
```

Chi tiết từng bước:

| Bước | Input | Output | Xử lý lỗi | Bằng chứng |
|------|-------|--------|-----------|------------|
| Đọc L1 | Tệp `ConfigSystem.xml`, ngôn ngữ hiện tại (Vi/En) | Địa chỉ gốc của từng backend | Từng khóa đọc độc lập; khóa lỗi để chuỗi rỗng, ghi log mức Debug và đi tiếp | E1, E3 |
| Nạp L4, L5 trước đăng nhập | Địa chỉ SDA, MOS; chưa có token phiên | Từ điển khóa → bản ghi cấu hình | Lỗi mạng hoặc backend: ghi log, từ điển giữ nguyên nội dung cũ | E8, E12, E38 |
| Ghi đè địa chỉ cập nhật | Khóa toàn viện `HIS.Aup.BaseUri`, khóa máy trạm `Aup.uri.base` | Địa chỉ máy chủ cập nhật | Cả hai rỗng thì bỏ qua bước cập nhật | E42 |
| Nạp lại L5 sau xác thực | Token vừa cấp | Khóa chính sách mật khẩu | Lỗi thì coi như không bắt buộc độ phức tạp | E43 |
| Nạp L7 | Tên đăng nhập, mã ứng dụng | Từ điển khóa ứng dụng đã áp giá trị người dùng | Không có khóa ứng dụng nào: kho L7 thành rỗng, mọi lần đọc trả giá trị mặc định kiểu | E20–E23 |
| Nạp L8 | Mã ứng dụng, chi nhánh hiện tại | Danh sách quy tắc ẩn, tùy biến nút, tùy biến giao diện | Danh sách rỗng hoặc lỗi: không áp dụng tùy biến nào | E26–E29 |
| Nạp lại L5, L6a | Chi nhánh mới | Từ điển cập nhật | L6a bỏ qua khi viện không bật tích hợp LIS | E17, E18, E40 |

### 3.3 Thứ tự ưu tiên khi cùng một ý nghĩa có ở nhiều nơi

Không có bộ phân giải chung. **Mỗi lần đọc nhắm vào đúng một lớp** qua tên khóa của lớp đó. Thứ tự ưu tiên vì vậy chỉ tồn tại ở các điểm sau.

```mermaid
flowchart TD
    subgraph TrongLop["Trong một lớp backend (L4, L5, L6)"]
        A1["Lọc bản ghi: đang hoạt động, đúng chi nhánh hoặc không gắn chi nhánh (L5)"] --> A2["Trùng khóa: bản ghi xuất hiện sau trong danh sách thắng"]
        A2 --> A3{"VALUE khác rỗng?"}
        A3 -- "Có" --> A4["Dùng VALUE"]
        A3 -- "Không" --> A5{"DEFAULT_VALUE khác rỗng?"}
        A5 -- "Có" --> A6["Dùng DEFAULT_VALUE"]
        A5 -- "Không" --> A7["Chuỗi rỗng"]
    end
    subgraph LopNguoiDung["Lớp theo người dùng (L7)"]
        B1["Giá trị mặc định của khóa ứng dụng"] --> B2{"Người dùng có bản ghi riêng cho khóa?"}
        B2 -- "Có" --> B3["Dùng giá trị người dùng, kể cả khi rỗng"]
        B2 -- "Không" --> B4["Dùng giá trị mặc định"]
    end
    subgraph LienLop["Liên lớp (điểm duy nhất quan sát được)"]
        C1{"Khóa toàn viện HIS.Aup.BaseUri khác rỗng?"} -- "Có" --> C2["Dùng giá trị toàn viện"]
        C1 -- "Không" --> C3["Dùng khóa máy trạm Aup.uri.base"]
    end
```

| Tình huống | Quy tắc | Bằng chứng |
|------------|---------|------------|
| Khóa L5 có cả bản ghi chung và bản ghi gắn chi nhánh hiện tại | Cả hai qua bộ lọc. Bản ghi đến sau trong phản hồi ghi đè bản ghi trước. Client không sắp xếp nên kết quả phụ thuộc thứ tự backend trả về | E13, E14 |
| Khóa L4 trùng | Bản ghi sau ghi đè bản ghi trước | E9 |
| L5/L6 thiếu `VALUE` | Dùng `DEFAULT_VALUE`, nếu cũng rỗng thì chuỗi rỗng | E15 |
| L4 thiếu cả hai giá trị | Coi là lỗi: ghi log mức Error và trả về rỗng | E10 |
| L1 thiếu `Value` | Dùng `DefaultValue` của cùng khóa trong tệp | E2 |
| L7 có giá trị người dùng | Giá trị người dùng thay hẳn giá trị mặc định, kể cả khi giá trị người dùng rỗng | E21 |
| Địa chỉ máy chủ cập nhật | Khóa toàn viện thắng khóa máy trạm | E42 |
| Ánh xạ loại in → máy in | Hai nguồn cùng dạng `mã loại in:tên máy in` phân cách `;`: trạng thái lưu của module cấu hình máy in (áp trước) và khóa L2 `His.Config.PrintType.Printer` (áp sau, thắng khi trùng mã). Chỉ áp dụng khi cả hai nguồn khác rỗng | E44 |
| Nạp lại L4, L5, L6 | Ghi đè theo khóa, **không xóa** khóa cũ. Khóa đã bị xóa trên backend vẫn còn tới khi khởi động lại | E9, E14 |
| Nạp lại L7 | Xóa sạch rồi nạp lại | E25 |

### 3.4 Cách module khai báo và đọc khóa riêng (L10)

Mỗi module có cấu hình đặt các khóa trong thư mục `Config/` của module (đếm lại: `ls -d HIS/Plugins/*/Config | wc -l`; lúc viết là 171). Mẫu chung:

1. Khai báo tên khóa là hằng chuỗi. Tên khóa là khóa của L5 (ví dụ `MOS.*`, `HIS.Desktop.Plugins.<Tên>.*`), của L7 (`CONFIG_KEY__*`) hoặc của L6.
2. Khai báo biến giữ giá trị đã chuyển kiểu cho module.
3. Một hàm nạp đọc lần lượt từng khóa, chuyển kiểu, rồi gán vào biến. Hàm này chạy **một lần khi màn hình module nạp**.
4. Cờ bật/tắt được so sánh với chuỗi `"1"`. Danh sách dùng dấu phẩy `,` làm phân cách.
5. Khóa chứa **mã** danh mục được tra tiếp sang cache danh mục để lấy bản ghi đầy đủ (ví dụ mã đối tượng thanh toán → bản ghi đối tượng thanh toán).
6. Module cần giá trị mới nhất của L6b tự yêu cầu nạp lại L6b trước khi đọc.

Bằng chứng: E35–E37, E19, E11.

Giá trị khi thiếu khóa:

| Hàm đọc | Thiếu khóa hoặc rỗng | Giá trị không chuyển kiểu được |
|---------|----------------------|--------------------------------|
| L5/L6 dạng chuỗi | Chuỗi rỗng nếu bản ghi có mà không có giá trị; giá trị rỗng (null) nếu không có bản ghi | — |
| L5/L6 dạng số | 0 | 0, ghi log mức Debug |
| L5/L6 dạng danh sách chuỗi | Danh sách rỗng | — |
| L5/L6 dạng logic | Sai (false); chuỗi `"1"` cũng không chuyển được sang logic nên các module so sánh chuỗi với `"1"` | Sai |
| L7 bất kỳ kiểu | Chuỗi rỗng / 0 / sai | Giá trị mặc định của kiểu |
| L7 khi kho rỗng | Giá trị mặc định của kiểu, ghi log mức Error | — |
| L1 | Chuỗi rỗng | Giá trị rỗng |

Bằng chứng: E15, E16, E23, E24, E2.

Giá trị mặc định do client tự áp khi L7 trả 0:

| Khóa L7 | Ý nghĩa | Mặc định client | Bằng chứng |
|---------|---------|-----------------|------------|
| `CONFIG_KEY__NUM_PAGESIZE` | Số dòng mỗi trang danh sách | 100 | E24 |
| `CONFIG_KEY__CHE_DO_IN_CHO_CAC_CHUC_NANG_TRONG_PHAN_MEM` | 1: xem trước rồi in; 2: in ngay | 1 | E24 |
| `CONFIG_KEY__DESKTOP_COMMON_NUMBER_SEPERATE` | Số chữ số sau dấu thập phân khi hiển thị tiền | 0 | E24 |

Các mặc định khác nằm rải rác trong từng module. Module tự quyết giá trị dự phòng của mình.

### 3.5 Tùy biến giao diện bằng dữ liệu (L8)

Bốn loại dữ liệu điều khiển giao diện của một module mà không cần sửa mã:

| Loại | Điều kiện áp dụng bản ghi | Hiệu ứng | Thời điểm | Bằng chứng |
|------|---------------------------|----------|-----------|------------|
| Ẩn thành phần | Đang hoạt động; mã ứng dụng trùng hoặc rỗng; mã chi nhánh trùng chi nhánh hiện tại hoặc rỗng; định danh module trùng | Thành phần có đường dẫn trùng `CONTROL_PATH` bị ẩn cùng ô bố cục chứa nó. Ẩn nhóm hoặc trang thì ẩn toàn bộ bên trong | Tự động, ngay khi màn hình module nạp | E26, E27, E30 |
| Đổi nhãn | Đang hoạt động; mã ứng dụng trùng hoặc rỗng; định danh module trùng | Thành phần có đường dẫn trùng `BUTTON_PATH` (nút, ô chọn, trang, nhãn ô bố cục) nhận nhãn `CAPTION`; chú thích nổi cũng đổi theo nếu đang có | Tự động khi màn hình nạp | E28, E31 |
| Đổi phím tắt | Như đổi nhãn, thêm điều kiện có cả `CURRENT_SHORTCUT` và `SHORTCUT` | Mọi lệnh đang gán `CURRENT_SHORTCUT` được gán lại sang `SHORTCUT`. Chỉ áp dụng cho màn hình dạng cửa sổ đã đăng ký danh sách phím tắt | Tự động khi màn hình nạp | E31 |
| Con trỏ nhập mặc định | Đang hoạt động; mã ứng dụng trùng hoặc rỗng; định danh module trùng; `IS_DEFAULT_FOCUS = 1` | Thành phần trùng `CONTROL_PATH` nhận con trỏ nhập, nội dung được chọn sẵn | Chỉ khi module chủ động gọi | E29, E32 |
| Khôi phục bố cục lưới | Định danh module nằm trong danh sách khóa L5 `HIS.Desktop.ApplyRestoreLayout.ModuleLinks` (phân cách `,` hoặc `;`) | Bảng dữ liệu và cây dữ liệu khôi phục bố cục cột đã lưu | Tự động khi màn hình nạp | E31 |

**Cách dựng đường dẫn thành phần.** Duyệt cây thành phần giao diện theo chiều sâu, bắt đầu từ các con trực tiếp của màn hình. Đường dẫn của một thành phần là tên các thành phần chứa nó, từ ngoài vào trong, nối bằng `.`, kết thúc bằng tên chính nó. Nhóm bố cục, ô bố cục, trang và vùng chứa đều góp tên vào đường dẫn. Con trực tiếp của màn hình có đường dẫn là chính tên nó. Ví dụ dạng: `<vùng chứa>.<nhóm gốc>.<ô bố cục>.<thành phần>` (E30).

Hệ quả: đường dẫn phụ thuộc **tên nội bộ** của từng thành phần. Đổi tên hoặc đổi cấu trúc lồng nhau làm quy tắc cũ không còn khớp.

**Sửa quy tắc.** Từ bất kỳ màn hình module nào, người dùng có quyền mở module chỉnh sửa tương ứng bằng phím tắt (E45):

| Phím | Module mở ra | Dữ liệu chỉnh |
|------|--------------|---------------|
| Ctrl+Shift+H | `HIS.Desktop.Plugins.ModuleControlVisible` | Quy tắc ẩn thành phần của module hiện tại |
| Ctrl+Shift+S | `HIS.Desktop.Plugins.ModuleButtonCustomize` | Nhãn, phím tắt của module hiện tại |
| Ctrl+Shift+C | `HIS.Desktop.Plugins.ConfigAppUser` và `HIS.Desktop.Plugins.HisConfig` | Cấu hình L7 của người dùng và cấu hình L5 |

Sau khi người dùng lưu L7 qua Ctrl+Shift+C, shell nạp lại L7 và đưa mọi trang đang mở về trạng thái mặc định (E46).

### 3.6 Sửa cấu hình máy trạm (L1, L2)

Có công cụ riêng hiển thị và sửa L1 và một phần L2 (E47):

1. Đọc mọi khóa trong tệp địa chỉ backend kèm tiêu đề, giá trị mặc định, kiểu, ràng buộc.
2. Đọc một số khóa của tệp tham số chạy: địa chỉ xác thực, địa chỉ lưu trữ tệp, địa chỉ cập nhật, địa chỉ ghi nhật ký sự kiện.
3. Chế độ "địa chỉ dùng chung": người dùng nhập một máy chủ, công cụ dựng lại mọi địa chỉ thành `http://<máy chủ mới>:<cổng cũ>`, tức là giữ cổng nhưng ép giao thức `http`.
4. Lưu tệp địa chỉ backend: cập nhật `Value`, `ModifyTime` (dạng `yyyyMMddHHmmss`), `Modifier`. Lưu tệp tham số chạy theo khóa.

Thay đổi chỉ có hiệu lực ở lần khởi động sau, vì L1 chỉ đọc khi khởi động và địa chỉ đã gắn vào kết nối backend được tạo sẵn (E1, E4).

## 4. Contract dữ liệu / giao diện

### 4.1 Tệp địa chỉ backend (L1)

Cấu trúc một khóa (E2):

```xml
<Key KeyCode="KEY__MOS_BASE_URI" CreateTime="<yyyyMMddHHmmss>" Creator="<tài khoản>"
     ModifyTime="<yyyyMMddHHmmss>" Modifier="<tài khoản>">
  <Title Vi="<tiêu đề tiếng Việt>" En="<tiêu đề tiếng Anh>"/>
  <Value>https://<mos-host>/</Value>
  <DefaultValue>https://<mos-host>/</DefaultValue>
  <ValueType Description="<mô tả kiểu>">string</ValueType>
  <Tutorial Vi="<hướng dẫn>" En="<hướng dẫn>"/>
  <ValueAllow><Min/><Max/><In/></ValueAllow>
</Key>
```

`ValueType` nhận `long`, `short`, `decimal`, `string`. Kiểu khác trả về rỗng (E2).

Các khóa client đọc (E3):

| `KeyCode` | Biến nhận | Ghi chú |
|-----------|-----------|---------|
| `KEY__MOS_BASE_URI` | `URI_API_MOS` | Backend nghiệp vụ chính |
| `KEY__SDA_BASE_URI` | `URI_API_SDA` | |
| `KEY__SAR_BASE_URI` | `URI_API_SAR` | |
| `KEY__MRS_BASE_URI` | `URI_API_MRS` | |
| `KEY__ACS_BASE_URI` | `URI_API_ACS` | |
| `KEY__FSS_BASE_URI` | `URI_API_FSS` | |
| `KEY__FSS_FOR_PACS_BASE_URI` | `URI_API_FSS_FOR_PACS` | Lưu trữ tệp cho chẩn đoán hình ảnh |
| `KEY__FSS_FOR_CRM_BASE_URI` | `URI_API_FSS_FOR_CRM` | |
| `KEY__HTC_BASE_URI` | `URI_API_HTC` | |
| `KEY__LIS_BASE_URI` | `URI_API_LIS` | |
| `KEY__SCN_BASE_URI` | `URI_API_SCN` | |
| `KEY__PACS_BASE_URI` | `URI_API_PACS` | |
| `KEY__HID_BASE_URI` | `URI_API_HID` | |
| `KEY__TYT_BASE_URI` | `URI_API_TYT` | |
| `KEY__EMR_BASE_URI` | `URI_API_EMR` | |
| `KEY__RDCACHE_BASE_URI` | `URI_API_RSCACHE` | Tên khóa và tên biến khác nhau |
| `KEY__QCS_BASE_URI` | `URI_API_QCS` | |
| `KEY__HSSK_BASE_URI` | `URI_API_HSSK` | |
| `KEY__HPS_BASE_URI` | `URI_API_HPS` | |
| `KEY__MCH_BASE_URI` | `URI_API_MCH` | |
| `KEY__MPS_BASE_URI` | `URI_API_MPS` | |
| `KEY__VVA_BASE_URI` | `URI_API_VVA` | |
| `KEY__CRM_BASE_URI` | `URI_API_CRM` | |
| `KEY__HIS_PUBSUB_BASE_URI` | `URI_HIS_PUBSUB_BASE` | Kênh thông báo đẩy |
| `KEY__FOLDER_FONT_BASE` | `FOLDER_FONT_BASE` | Thư mục phông chữ cho ngôn ngữ dân tộc, không phải địa chỉ |

Biến `URI_API_TOS` được khai báo nhưng không có khóa nào nạp vào ở lớp này (E3).

### 4.2 Bản ghi cấu hình từ backend (L4, L5, L6)

| Trường | Ý nghĩa | Lớp dùng |
|--------|---------|----------|
| `KEY` | Tên khóa; rỗng thì bị bỏ qua kèm log | L4, L5, L6 |
| `VALUE` | Giá trị viện đặt | L4, L5, L6 |
| `DEFAULT_VALUE` | Giá trị dự phòng | L4, L5, L6 |
| `IS_ACTIVE` | Client yêu cầu `= 1` | L5, L6 (L4 không lọc) |
| `BRANCH_ID` | Rỗng: áp dụng mọi chi nhánh; khác rỗng: chỉ chi nhánh đó | L5 |

Bằng chứng: E8, E9, E12–E15, E18, E19.

| Lớp | URI | Backend | Bộ lọc gửi đi |
|-----|-----|---------|---------------|
| L4 | Lấy từ khóa L2 `Inventec.Common.LocalStorage.SdaConfig.SdaConfigGet.Uri.Base`, mặc định `/api/SdaConfig/Get` | SDA | Không lọc |
| L5 | `/api/HisConfig/Get` | MOS | `IS_ACTIVE = 1` |
| L6a | `/api/LisConfig/Get` | LIS | `IS_ACTIVE = 1` |
| L6b | `/api/EmrConfig/Get` | EMR | `IS_ACTIVE = 1` |

Điều kiện nạp L6a: một trong hai cặp khóa L5 thỏa (E18):

| `MOS.LIS.INTEGRATION_VERSION` | Khóa thứ hai | Giá trị thứ hai |
|-------------------------------|--------------|-----------------|
| `1` | `MOS.LIS.INTEGRATE_OPTION` | `1` |
| `2` | `MOS.LIS.INTEGRATION_TYPE` | `1` |

### 4.3 Bản ghi cấu hình ứng dụng và tùy biến (L7, L8)

| Thực thể | URI | Bộ lọc gửi đi | Trường client dùng | Bằng chứng |
|----------|-----|---------------|--------------------|------------|
| `SDA_CONFIG_APP` | `/api/SdaConfigApp/Get` | `IS_ACTIVE = 1`, `APP_CODE_ACCEPT = <mã ứng dụng>` | `ID`, `KEY`, `DEFAULT_VALUE` | E20 |
| `SDA_CONFIG_APP_USER` | `/api/SdaConfigAppUser/Get` | `IS_ACTIVE = 1`, `LOGINNAME = <tên đăng nhập>` | `CONFIG_APP_ID`, `VALUE` | E21, E22 |
| `SDA_HIDE_CONTROL` | `api/SdaHideControl/Get` | `IS_ACTIVE = 1` | `APP_CODE`, `BRANCH_CODE`, `MODULE_LINK`, `CONTROL_PATH` | E26, E27 |
| `SDA_CUSTOMIZE_BUTTON` | `api/SdaCustomizeButton/Get` | `IS_ACTIVE = 1` | `APP_CODE`, `MODULE_LINK`, `BUTTON_PATH`, `CAPTION`, `CURRENT_SHORTCUT`, `SHORTCUT` | E28, E31 |
| `SDA_CUSTOMIZE_UI` | `api/SdaCustomizeUi/Get` | `IS_ACTIVE = 1` | `APP_CODE`, `MODULE_LINK`, `CONTROL_PATH`, `CONTROL_CODE`, `IS_DEFAULT_FOCUS` | E29, E32 |
| `SAR_PRINT_TYPE_CFG` (không nạp) | `api/SarPrintTypeCfg/Get` | — | `BRANCH_CODE`, `MODULE_LINK` | E34 |

Lọc `APP_CODE` và `BRANCH_CODE` của L8 diễn ra **phía client** sau khi nhận toàn bộ danh sách (E26–E29).

Phím tắt trong `CURRENT_SHORTCUT`, `SHORTCUT` là chuỗi tổ hợp phím, ví dụ dạng `Control+F` (E31; cú pháp chính xác xem section 6).

Danh mục URI đầy đủ: [05-api-catalog-others.md](05-api-catalog-others.md).

### 4.4 Khóa tệp tham số chạy (L2)

Giá trị trong cột "Ví dụ" là giá trị giả. Đếm lại danh sách khóa: `grep -oE '<add key="[^"]+"' HIS/HIS.Desktop/App.config | wc -l` (lúc viết: 62). Cột "Mặc định khi thiếu" là giá trị client tự dùng khi khóa vắng; "—" nghĩa là không có mặc định. Nơi đọc của từng khóa ghi ở bảng E5 section 6.

| Khóa | Ý nghĩa | Ví dụ | Mặc định khi thiếu |
|------|---------|-------|--------------------|
| `Inventec.Token.ClientSystem.Acs.Base.Uri` | Địa chỉ gốc dịch vụ xác thực | `https://<acs-host>/` | — |
| `Inventec.Token.ClientSystem.Acs.{Renew,Login,ChangePass,Logout,GetAuthenticated}.Uri` | Đường dẫn các thao tác token | `/api/<...>` | — |
| `Inventec.Token.ClientSystem.Timeout` | Thời gian chờ thao tác token | `<số>` | — |
| `Inventec.Common.WebApiClient.Timeout` | Thời gian chờ mỗi request backend, tính bằng giây | `<số giây>` | 60 |
| `Inventec.Common.LocalStorage.SdaConfig.SdaConfigGet.Uri.Base` | URI lấy cấu hình L4 | `/api/<...>/Get` | `/api/SdaConfig/Get` |
| `Inventec.Desktop.Icon` | Đường dẫn tương đối tới biểu tượng ứng dụng | `<tệp biểu tượng>` | — |
| `Inventec.Desktop.ApplicationCode` | Mã ứng dụng: lọc L7, L8; tên nhánh kho cục bộ | `<MÃ_ỨNG_DỤNG>` | — |
| `Inventec.Desktop.Execute` | Tên chương trình chính, dùng khi khởi động lại và cập nhật | `<tên chương trình>` | Chuỗi rỗng |
| `Inventec.Speech.Voice.Folder` | Thư mục tệp giọng đọc | `<thư mục>` | — |
| `Inventec.Speech.Voice.TimeOut` | Thời gian chờ phát giọng đọc | `<số>` | — |
| `HIS.Desktop.PrintTemplate` | Thư mục gốc mẫu in, tương đối với thư mục chương trình | `<thư mục>` | — |
| `His.Config.PrintType.Printer` | Ánh xạ loại in → máy in, dạng cặp phân cách `;` (xem mục 3.3) | `<mã loại in>:<tên máy in>;...` | Rỗng (tắt ánh xạ) |
| `His.Desktop.MaxTabPageItemCount` | Số trang module tối đa mở cùng lúc | `<số>` | 15 |
| `Inventec.Desktop.Common.Message.AutoFormDelay` | Thời gian tự đóng hộp thông báo | `<mili giây>` | 500 |
| `Inventec.Desktop.Core.PluginPath` | Thư mục chứa module | `<thư mục>` | `Plugins\Module` |
| `Inventec.Common.String.SpecialUnicodeText` | Không tìm thấy nơi đọc trong repo | `<chuỗi>` | — |
| `His.Desktop.TimeSyncConfig` | Chu kỳ đồng bộ giờ với máy chủ | `<số>` | 300 |
| `HIS.Desktop.XmlCacheMonitor.XmlCacheMonitorConfig.DataConfigFilePath` | Tệp khai báo theo dõi cache | `<tệp xml>` | — |
| `HIS.Desktop.XmlRamMonitor.XmlRamMonitorConfig.DataConfigFilePath` | Tệp khai báo theo dõi bộ nhớ | `<tệp xml>` | — |
| `fss.uri.base` | Địa chỉ dịch vụ lưu trữ tệp | `https://<fss-host>/` | Chuỗi rỗng |
| `fss.uri.upload` | Đường dẫn tải tệp lên | `/api/<...>` | — |
| `fss.timeout` | Thời gian chờ lưu trữ tệp | `<số>` | — |
| `Aup.uri.base` | Địa chỉ máy chủ cập nhật; bị khóa L5 `HIS.Aup.BaseUri` ghi đè | `https://<aup-host>/` | — |
| `Aup.uri.upload` | Không tìm thấy nơi đọc trong repo | `/api/<...>` | — |
| `Aup.timeout` | Thời gian chờ máy chủ cập nhật | `<số>` | — |
| `Integrate.Aup.Inventec.AUS` | Đường dẫn chương trình cập nhật | `<đường dẫn tương đối>` | `\Integrate\Aup\Inventec.AUS.exe` |
| `Integrate.UpdateOfAup.Inventec.AUS` | Đường dẫn chương trình cập nhật bộ cập nhật | `<đường dẫn tương đối>` | `\Integrate\UpdateAup\Inventec.AUS.exe` |
| `His.EventLog.Sda` | Địa chỉ ghi nhật ký sự kiện (chỉ thấy dùng khi kiểm tra kết nối và trong công cụ sửa) | `https://<sda-host>/` | — |
| `MPS.Processor.Instance.Dll.Folder` | Thư mục chứa bộ xử lý mẫu in | `<thư mục>` | — |
| `FRD.Processor.Instance.Dll.Folder` | Không tìm thấy nơi đọc theo tên khóa trong repo | `<thư mục>` | — |
| `PortConfig.{BaudRate,Parity,StopBits,Handshake,DataBits,PortName}` | Tham số cổng nối tiếp cho thiết bị | `<số>` / `<tên cổng>` | — |
| `Tos.Connector.Code` | Mã bộ kết nối thiết bị | `<mã>` | Chuỗi rỗng |
| `Cos.SendToDevice.TimeOut` | Thời gian chờ gửi lệnh tới thiết bị | `<mili giây>` | 15000 |
| `Inventec.Common.ElectronicBill.{Account,ACPass,Username,Pass}` | Tài khoản dịch vụ hóa đơn điện tử | `<tài khoản>` / `<mật khẩu>` | — |
| `Inventec.Common.ElectronicBill.{Pattern,Serial}` | Mẫu số, ký hiệu hóa đơn điện tử | `<mẫu số>` / `<ký hiệu>` | — |
| `Inventec.Common.ElectronicBill.{Convert,Enum.ServiceTypeTest}` | Không tìm thấy nơi đọc theo tên khóa trong repo | `<...>` | — |
| `Inventec.UC.ListReports.PrintType` | Kiểu in của danh sách báo cáo | `<giá trị>` | Chuỗi rỗng |
| `Inventec.ScnConsumer.{LoginName,Password,Base.Uri,Acs.Uri}` | Tài khoản và địa chỉ SCN; không còn nơi đọc đang hoạt động | `<tài khoản>` / `<mật khẩu>` / `https://<scn-host>/` | — |
| `FingerPrint.TimeOut` | Thời gian chờ đọc vân tay | `<giây>` | Mặc định của module |
| `MPS.PrintLog.RepeatTime` | Chu kỳ lặp ghi nhật ký in | `<số>` | 0 (tắt) |
| `APP.IsUnitTest` | Chú thích trong tệp: `1` là chế độ kiểm thử. Mã đọc một khóa khác tên (xem section 8) | `<0 hoặc 1>` | — |
| `Inventec.Desktop.Common.Message.PendingTime` | Thời gian chờ trước khi hiện màn hình chờ | `<mili giây>` | 2000 |
| `HIS.Service.LocalStorage.DataConfig.DBFileName` | Không tìm thấy nơi đọc trong repo | `<tên tệp>` | — |
| `ClientSettingsProvider.ServiceUri` | Không tìm thấy nơi đọc trong repo | `<rỗng>` | — |
| `VPlus.PathLicense` | Địa chỉ cấp phép VPlus | `https://<vplus-host>/` | Mặc định của module |

Ngoài `appSettings`, tệp còn chứa cấu hình ghi log và cấu hình dịch vụ liên tiến trình. Cấu hình log xem [13-operations.md](13-operations.md). Điểm cuối dịch vụ liên tiến trình xem [12-integrations.md](12-integrations.md).

### 4.5 Khóa của shell

Shell tự khai báo khóa ở hai lớp (E48):

| Lớp | Khóa | Ý nghĩa |
|-----|------|---------|
| L5 | `HIS.Desktop.AupVersion`, `HIS.Aup.BaseUri` | Phiên bản và địa chỉ máy chủ cập nhật |
| L5 | `HIS.Desktop.IsUseRegistryToken` | `1`: lưu token để tự đăng nhập lần sau |
| L5 | `HIS.Desktop.SessionTimeout`, `HIS.Desktop.TimeApplicationCheckTokenTimeout` | Hết hạn phiên, chu kỳ kiểm tra token |
| L5 | `MOS.ACS_USER.PasswordComplexity.Require`, `MOS.ACS_USER.PasswordExpire.WarningDays` | Chính sách mật khẩu |
| L5 | `HIS.Desktop.IsUseRedisCacheServer`, `HIS.Desktop.IsRunInBackgroundLoadDataToRamAfterLogin` | Chế độ cache |
| L5 | `HIS.Desktop.TimerAutoCheckConnectServer`, `HIS.Desktop.IsUsingSingleSession`, `HIS.Desktop.IsAllowOpenMpsTemplate` | Hành vi shell |
| L7 | `CONFIG_KEY__HIS_DESKTOP__AUTO_TOKEN_LOGOUT_WHILE_CLOSE_APPLICATION` | Tự đăng xuất khi đóng ứng dụng |
| L7 | `CONFIG_KEY__HIS_DESKTOP_IS_USE_CACHE_LOCAL`, `CONFIG_KEY__HIS_DESKTOP__CACHE_LOCAL_TIME_SYNC_ALL`, `CONFIG_KEY__HIS_DESKTOP__TIME_CACHE_SYNC_TO_RAM`, `CONFIG_KEY__HIS_DESKTOP__CACHE_LOCAL_TIME_SYNC_BY_CACHE_MONITOR`, `CONFIG_KEY__HIS_DESKTOP__CACHE_LOCAL_SYNC_ALL_ON_START` | Cache cục bộ, chu kỳ đồng bộ và đồng bộ toàn bộ khi mở phần mềm, xem [06-data-cache.md](06-data-cache.md) |
| L7 | `CONFIG_KEY__HIS_DESKTOP__AUTO_SHOW_NOTIFY`, `CONFIG_KEY__HIS_DESKTOP__OPTION_FORM_NOTIFY` | Thông báo tự động |
| L7 | `CONFIG_KEY__HIS_DESKTOP__AUTO_RUN_MODULE_LINKS` | Danh sách định danh module (phân cách `;`) tự mở khi người dùng chỉ chọn một phòng làm việc (`HIS/HIS.Desktop/Modules/Main/frmMain.cs:1283-1296`) |
| L7 | `CONFIG_KEY__HIS_DESKTOP__TIME_LOG_ACTION` | Chu kỳ ghi nhật ký dung lượng bộ nhớ |
| L7 | `HIS.Desktop.FormClosingOption`, `HIS.Desktop.FormClosingOption.ModuleLinkApply` | Hỏi xác nhận khi đóng màn hình, theo danh sách module |
| L5 | `HIS.Desktop.ApplyRestoreLayout.ModuleLinks` | Danh sách module được khôi phục bố cục lưới (khai báo trong bộ áp dụng L8, E31) |

### 4.6 Trạng thái bản cài (L3)

| Giá trị | Vị trí | Ghi bởi | Bằng chứng |
|---------|--------|---------|------------|
| Chi nhánh đang chọn | Nhánh `SOFTWARE\INVENTEC\<mã ứng dụng>`, tên giá trị là **đường dẫn thư mục chương trình** | Khi đăng nhập vào chi nhánh khác | E6 |
| Mã ngôn ngữ | Cùng nhánh, khóa ngôn ngữ | Khi đổi ngôn ngữ | E7 |

Vì tên giá trị là đường dẫn thư mục, hai bản cài ở hai thư mục trên cùng máy giữ chi nhánh riêng.

## 5. Quy tắc và bất biến

1. **L1 phải nạp trước mọi lời gọi backend.** Kết nối tới từng backend được tạo lười một lần từ địa chỉ L1. Kết nối tạo trước khi nạp L1 sẽ mang địa chỉ rỗng (E4).
2. **L7 và L8 chỉ nạp sau xác thực.** Hai lớp này cần tên đăng nhập (E22).
3. **Đổi chi nhánh phải nạp lại L5 và L8.** L5 lọc theo chi nhánh; quy tắc ẩn thành phần lọc theo mã chi nhánh (E14, E27, E40).
4. **Một khóa thuộc đúng một lớp.** Module phải đọc đúng lớp đã khai báo khóa. Không có cơ chế tự tìm khóa ở lớp khác (E35–E37).
5. **Đọc cấu hình không được làm hỏng màn hình.** Mọi hàm đọc trả về giá trị mặc định của kiểu khi thiếu khóa hoặc sai kiểu, không ném lỗi ra ngoài (E15, E16, E23).
6. **Cờ bật là chuỗi `"1"`.** Giá trị khác `"1"` đều là tắt (E35, E43).
7. **Giá trị người dùng ghi đè hoàn toàn giá trị mặc định ở L7**, kể cả giá trị rỗng (E21).
8. **Quy tắc giao diện khớp theo đường dẫn tên thành phần, so sánh chính xác.** Bản viết lại phải đặt tên thành phần ổn định và dựng đường dẫn theo cùng quy tắc nếu muốn dùng lại dữ liệu L8 hiện có (E30, E31).
9. **Quy tắc giao diện không chặn việc mở module.** Thiếu dữ liệu L8 thì màn hình hiển thị như thiết kế gốc (E26–E29).
10. **L1 và L2 có hiệu lực từ lần khởi động sau.** Công cụ sửa chỉ ghi tệp (E47).

## 6. Hiện thực hiện tại (C#)

### 6.1 Bảng bằng chứng

| Mã | Khẳng định | Nguồn |
|----|-----------|-------|
| E1 | L1 đọc `ConfigSystem.xml` ở thư mục chương trình, truyền ngôn ngữ Vi/En; mỗi khóa trong `try/catch` riêng, lỗi thì log Debug | `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:33-35`, `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:128-135` |
| E2 | Lược đồ phần tử `Key`; `GetKeyValue` dùng `Value` rồi `DefaultValue`; ép kiểu theo `ValueType`; `UpdateElements` ghi `ModifyTime`, `Modifier`, `Value` | `Common/Inventec.Common/Inventec.Common.XmlConfig/XmlApplicationConfig.cs:31-46`, `Common/Inventec.Common/Inventec.Common.XmlConfig/XmlApplicationConfig.cs:150-206`, `Common/Inventec.Common/Inventec.Common.XmlConfig/XmlApplicationConfig.cs:113-148` |
| E3 | Danh sách khóa và biến địa chỉ; `URI_API_TOS` không được nạp | `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Keys.cs:28-52`, `HIS/HIS.Desktop.LocalStorage.ConfigSystem/ConfigSystems.cs:28-53`, `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:40-239` |
| E4 | Consumer tạo lười từ `ConfigSystems.URI_API_*` | `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:79-81` |
| E5 | Nơi đọc khóa L2 | Bảng 6.3 |
| E6 | Chi nhánh lưu trong registry `HKCU\SOFTWARE\INVENTEC\<AppCode>`, tên giá trị là thư mục chương trình | `HIS/HIS.Desktop.LocalStorage.Branch/BranchWorker.cs:30-34`, `HIS/HIS.Desktop.LocalStorage.Branch/BranchWorker.cs:48-77`, `HIS/HIS.Desktop.LocalStorage.LocalData/BranchWorker.cs:29-44` |
| E7 | Ngôn ngữ đọc từ registry rồi gán cho adapter | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:836-838` |
| E8 | L4 gọi URI lấy từ App.config (mặc định `/api/SdaConfig/Get`), không lọc | `Common/Inventec.Common/Inventec.Common.LocalStorage.SdaConfig/ConfigLoader.cs:29`, `Common/Inventec.Common/Inventec.Common.LocalStorage.SdaConfig/ConfigLoader.cs:38` |
| E9 | L4 ghi đè theo khóa, không xóa khóa cũ | `Common/Inventec.Common/Inventec.Common.LocalStorage.SdaConfig/ConfigLoader.cs:30`, `Common/Inventec.Common/Inventec.Common.LocalStorage.SdaConfig/ConfigLoader.cs:41-46` |
| E10 | L4 thiếu giá trị thì log Error | `Common/Inventec.Common/Inventec.Common.LocalStorage.SdaConfig/ConfigUtil.cs:77-86` |
| E11 | Mẫu "khóa → mã → bản ghi danh mục" của `SdaConfigKey` | `HIS/HIS.Desktop.LocalStorage.SdaConfigKey/Config/HisCareerCFG.cs:88-101`, `Common/Inventec.Common/Inventec.Common.LocalStorage.SdaConfig/ConfigKeys.cs:28` |
| E12 | L5 gọi `/api/HisConfig/Get`, `IS_ACTIVE = 1` | `HIS/HIS.Desktop.LocalStorage.HisConfig/ConfigLoader.cs:34`, `HIS/HIS.Desktop.LocalStorage.HisConfig/ConfigLoader.cs:43-45` |
| E13 | L5 lọc `BRANCH_ID == null` hoặc chi nhánh hiện tại | `HIS/HIS.Desktop.LocalStorage.HisConfig/ConfigLoader.cs:49` |
| E14 | L5, L6 trùng khóa: gỡ rồi thêm, bản ghi sau thắng; không xóa từ điển trước khi nạp | `HIS/HIS.Desktop.LocalStorage.HisConfig/ConfigLoader.cs:56-83`, `HIS/HIS.Desktop.LocalStorage.HisConfig/HisConfigs.cs:30`, `HIS/HIS.Desktop.LocalStorage.LisConfig/ConfigLoader.cs:63`, `HIS/HIS.Desktop.LocalStorage.EmrConfig/ConfigLoader.cs:63` |
| E15 | `VALUE` → `DEFAULT_VALUE` → rỗng; thiếu bản ghi trả null | `HIS/HIS.Desktop.LocalStorage.HisConfig/ConfigUtil.cs:75-99` |
| E16 | `HisConfigs.Get<T>`: danh sách tách `,`; `ChangeType` lỗi thì trả `default(T)`. `LisConfigs`, `EmrConfigs` và `ConfigUtil` của hai lớp này giống hệt, chỉ khác namespace và kiểu thực thể | `HIS/HIS.Desktop.LocalStorage.HisConfig/HisConfigs.cs:39-62`, `HIS/HIS.Desktop.LocalStorage.HisConfig/ConfigUtil.cs:101-121`, `HIS/HIS.Desktop.LocalStorage.LisConfig/LisConfigs.cs:39-62`, `HIS/HIS.Desktop.LocalStorage.EmrConfig/EmrConfigs.cs:39-62` |
| E17 | Kết quả nạp L5: lỗi log Error, rỗng log Warn | `HIS/HIS.Desktop.LocalStorage.HisConfig/ConfigLoader.cs:95-103` |
| E18 | L6a gọi `/api/LisConfig/Get` khi thỏa điều kiện tích hợp | `HIS/HIS.Desktop.LocalStorage.LisConfig/ConfigLoader.cs:37`, `HIS/HIS.Desktop.LocalStorage.LisConfig/ConfigLoader.cs:44-52`, `HIS/HIS.Desktop.LocalStorage.LisConfig/ConfigLoader.cs:114-126` |
| E19 | L6b gọi `/api/EmrConfig/Get`, điều kiện bị chú thích; module tự gọi `Refresh` | `HIS/HIS.Desktop.LocalStorage.EmrConfig/ConfigLoader.cs:37`, `HIS/HIS.Desktop.LocalStorage.EmrConfig/ConfigLoader.cs:44-52`, `HIS/Plugins/EMR.Desktop.Plugins.EmrDocumentListAll/Config/ConfigKey.cs:36-43` |
| E20 | L7 lấy `SDA_CONFIG_APP` theo mã ứng dụng; giá trị khởi tạo là `DEFAULT_VALUE` | `HIS/HIS.Desktop.LocalStorage.ConfigApplication/SdaConfigAppGet.cs:38-41`, `HIS/HIS.Desktop.LocalStorage.ConfigApplication/ADO/ConfigAppADO.cs:35-41`, `HIS/HIS.Desktop.LocalStorage.ConfigApplication/ConfigApplicationWorker.cs:74-78` |
| E21 | Giá trị người dùng gán thẳng vào `VALUE`, không kiểm tra rỗng | `HIS/HIS.Desktop.LocalStorage.ConfigApplication/ConfigApplicationWorker.cs:80-94` |
| E22 | `SDA_CONFIG_APP_USER` lọc theo `LOGINNAME` của token | `HIS/HIS.Desktop.LocalStorage.ConfigApplication/SdaConfigAppUserGet.cs:38-44` |
| E23 | `Init` không có khóa ứng dụng: kho thành null, log Warn. `Get<T>` khi kho rỗng: log Error, trả mặc định; thiếu khóa trả `""` | `HIS/HIS.Desktop.LocalStorage.ConfigApplication/ConfigApplicationWorker.cs:108-111`, `HIS/HIS.Desktop.LocalStorage.ConfigApplication/ConfigApplicationWorker.cs:119-193` |
| E24 | Mặc định client cho cỡ trang, chế độ in, số chữ số thập phân | `HIS/HIS.Desktop.LocalStorage.ConfigApplication/ConfigApplicationWorker.cs:42-43`, `HIS/HIS.Desktop.LocalStorage.ConfigApplication/ConfigApplicationWorker.cs:98-106`, `HIS/HIS.Desktop.LocalStorage.ConfigApplication/ConfigApplications.cs:28-36`, `HIS/HIS.Desktop.LocalStorage.ConfigApplication/Keys.cs:24-26` |
| E25 | `ReloadAll` xóa từ điển rồi `Init` | `HIS/HIS.Desktop.LocalStorage.ConfigApplication/ConfigApplicationWorker.cs:195-211` |
| E26 | Ẩn thành phần: URI, bộ lọc | `HIS/HIS.Desktop.LocalStorage.ConfigHideControl/SdaHideControlGet.cs:38-41` |
| E27 | Ẩn thành phần: lọc `APP_CODE`, `BRANCH_CODE` phía client; lấy theo `MODULE_LINK` | `HIS/HIS.Desktop.LocalStorage.ConfigHideControl/ConfigHideControlWorker.cs:44-50`, `HIS/HIS.Desktop.LocalStorage.ConfigHideControl/ConfigHideControlWorker.cs:64-73` |
| E28 | Tùy biến nút: URI, lọc `APP_CODE` | `HIS/HIS.Desktop.LocalStorage.ConfigCustomizaButton/SdaCustomizaButtonGet.cs:38-41`, `HIS/HIS.Desktop.LocalStorage.ConfigCustomizaButton/ConfigHideControlWorker.cs:42-45`, `HIS/HIS.Desktop.LocalStorage.ConfigCustomizaButton/ConfigHideControlWorker.cs:60-69` |
| E29 | Tùy biến giao diện: URI, lọc `APP_CODE` | `HIS/HIS.Desktop.LocalStorage.ConfigCustomizaButton/SdaCustomizeUIGet.cs:38-41`, `HIS/HIS.Desktop.LocalStorage.ConfigCustomizaButton/ConfigCustomizeUIWorker.cs:43-46` |
| E30 | Thuật toán dựng đường dẫn và ẩn | `HIS/HIS.Desktop.Utility/HideControlInControlProcess.cs:45-79`, `HIS/HIS.Desktop.Utility/HideControlInControlProcess.cs:89-121`, `HIS/HIS.Desktop.Utility/HideControlInControlProcess.cs:131-145`, `HIS/HIS.Desktop.Utility/HideControlInControlProcess.cs:148-234` |
| E31 | Đổi nhãn, phím tắt, khôi phục bố cục; khóa `HIS.Desktop.ApplyRestoreLayout.ModuleLinks` | `HIS/HIS.Desktop.Utility/CustomizaButtonAndRestoreLayoutInControlProcess.cs:34`, `HIS/HIS.Desktop.Utility/CustomizaButtonAndRestoreLayoutInControlProcess.cs:41-48`, `HIS/HIS.Desktop.Utility/CustomizaButtonAndRestoreLayoutInControlProcess.cs:104-128`, `HIS/HIS.Desktop.Utility/CustomizaButtonAndRestoreLayoutInControlProcess.cs:148-169`, `HIS/HIS.Desktop.Utility/CustomizaButtonAndRestoreLayoutInControlProcess.cs:326-330` |
| E32 | Con trỏ nhập mặc định; module gọi `ProcessCustomizeUI` chủ động | `HIS/HIS.Desktop.Utility/CustomizeUIProcess.cs:47`, `HIS/HIS.Desktop.Utility/CustomizeUIProcess.cs:108-111`, `HIS/HIS.Desktop.Utility/CustomizeUIProcess.cs:123-146`, `HIS/HIS.Desktop.Utility/FormBase.cs:565-570`, `HIS/HIS.Desktop.Utility/UserControlBase.cs:500` |
| E33 | Áp dụng ẩn và tùy biến nút khi màn hình nạp, chạy qua luồng phụ rồi `Invoke` về luồng giao diện | `HIS/HIS.Desktop.Utility/FormBase.cs:166-179`, `HIS/HIS.Desktop.Utility/FormBase.cs:605-644`, `HIS/HIS.Desktop.Utility/UserControlBase.cs:226-236` |
| E34 | `ConfigPrintTypeWorker` tồn tại nhưng `Init` bị chú thích ở mọi điểm gọi | `HIS/HIS.Desktop.LocalStorage.ConfigPrintType/ConfigPrintTypeWorker.cs:47-50`, `HIS/HIS.Desktop.LocalStorage.ConfigPrintType/SarPrintTypeCfgGet.cs:43`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:655`, `HIS/HIS.Desktop.Utility/FormBase.cs:582-583` |
| E35 | Mẫu `Config/`: hằng khóa, biến tĩnh, `LoadConfig()`, so sánh `"1"`, trộn L5 và L7 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/Config/HisConfigCFG.cs:33-65`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/Config/HisConfigCFG.cs:113-150`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/Config/HisConfigCFG.cs:152-163` |
| E36 | Tra mã sang bản ghi danh mục trong cache | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/Config/HisConfigCFG.cs:178-190` |
| E37 | `LoadConfig` gọi khi màn hình nạp | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill.cs:709` |
| E38 | Khởi động: `frmLoadConfigSystem()` → `DoWorkLogin`: L1 rồi song song L4, L5 | `HIS/HIS.Desktop/Program.cs:161-162`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:98-106`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:855-868`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:881-898` |
| E39 | Đăng nhập thường → `DoWorkLoginSuccess`; tự đăng nhập bằng token lưu → `DoWork` | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:179-191`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:589`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:70-80`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:124-135` |
| E40 | Nạp tăng dần: đổi chi nhánh, đổi người dùng, L7 rỗng → `InitConfigWorker`; đổi chi nhánh → nạp lại L5, L6a | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:918-939`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:643-655`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:750-755`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:790-795` |
| E41 | Nạp đầy đủ | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1020-1031` |
| E42 | Khóa L5 `HIS.Aup.BaseUri` thắng `Aup.uri.base` | `HIS/HIS.Desktop/Program.cs:164-169`, `HIS/HIS.Desktop/HisConfigKeys.cs:24`, `Common/Inventec.Aup.Client/Inventec.Aup.Utility/AupConstant.cs:36` |
| E43 | Nạp lại L5 sau xác thực để đọc chính sách mật khẩu | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:391`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:616-635` |
| E44 | Ánh xạ loại in → máy in: trạng thái lưu của `HIS.Desktop.Plugins.ConfigPrinter` áp trước, khóa App.config áp sau | `HIS/HIS.Desktop.LocalStorage.LocalData/GlobalVariables.cs:184-245` |
| E45 | Phím Ctrl+Shift+H / S / C mở module sửa | `HIS/HIS.Desktop.Utility/FormBase.cs:669-691`, `HIS/HIS.Desktop.Utility/FormBase.cs:706-729`, `HIS/HIS.Desktop.Utility/FormBase.cs:744-778` |
| E46 | Sau khi sửa L7: `ReloadAll`, `Init`, `ResetAllTabpageToDefault` | `HIS/HIS.Desktop.Utility/FormBase.cs:757`, `HIS/HIS.Desktop.Utility/FormBase.cs:874-889` |
| E47 | Công cụ sửa L1/L2 độc lập; chế độ địa chỉ dùng chung | `HIS/HIS.Desktop.DesktopConfig/Program.cs:46`, `HIS/HIS.Desktop.DesktopConfig/frmDesktopConfig.cs:43-56`, `HIS/HIS.Desktop.DesktopConfig/frmDesktopConfig.cs:94-200`, `HIS/HIS.Desktop.DesktopConfig/frmDesktopConfig.cs:217-308` |
| E48 | Khóa shell | `HIS/HIS.Desktop/HisConfigKeys.cs:23-51`, `HIS/HIS.Desktop/AppConfigKeys.cs:24-57`, `HIS/HIS.Desktop.Utility/FormBase.cs:198-201` |

### 6.2 Thành phần và vai trò

| Lớp | Project / class | Kho trong RAM | Hàm đọc |
|-----|-----------------|---------------|---------|
| L1 | `HIS.Desktop.LocalStorage.ConfigSystem` · `Load.Init()` | Trường tĩnh `ConfigSystems.URI_API_*` | Đọc trường tĩnh |
| L1 (đọc tệp) | `Inventec.Common.XmlConfig.XmlApplicationConfig` | `XDocument` | `GetKeyValue`, `GetElements`, `UpdateElements` |
| L3 | `HIS.Desktop.LocalStorage.Branch.BranchWorker` | `CurrentBranchId` | `GetBranchId`, `SetBranchId` |
| L4 | `Inventec.Common.LocalStorage.SdaConfig.ConfigLoader` | `Dictionary<string, SDA_CONFIG>` | `SdaConfigs.Get<T>`; truy cập thẳng `ConfigLoader.dictionaryConfig` trong `HIS.Desktop.LocalStorage.SdaConfigKey` |
| L5 | `HIS.Desktop.LocalStorage.HisConfig.ConfigLoader` | `ConcurrentDictionary<string, object>` | `HisConfigs.Get<T>` |
| L6 | `HIS.Desktop.LocalStorage.LisConfig`, `HIS.Desktop.LocalStorage.EmrConfig` | `ConcurrentDictionary` | `LisConfigs.Get<T>`, `EmrConfigs.Get<T>` |
| L7 | `HIS.Desktop.LocalStorage.ConfigApplication.ConfigApplicationWorker` | `Dictionary<string, ConfigAppADO>` | `ConfigApplicationWorker.Get<T>` |
| L8 | `ConfigHideControlWorker`, `ConfigCustomizaButtonWorker`, `ConfigCustomizeUIWorker` | `List<SDA_*>` | `GetByModule(moduleLink)` |
| L8 (áp dụng) | `HIS.Desktop.Utility.HideControlInControlProcess`, `CustomizaButtonAndRestoreLayoutInControlProcess`, `CustomizeUIProcess` | — | Gọi từ `FormBase`, `UserControlBase` |
| L9 | `HIS.Desktop.LocalStorage.ConfigPrintType.ConfigPrintTypeWorker` | `List<SAR_PRINT_TYPE_CFG>` | `GetByModule` (không có dữ liệu vì không nạp) |

Đếm số file đọc từng lớp (ảnh chụp lúc viết; chạy lại để cập nhật):

```bash
grep -rln 'HisConfigs.Get<' --include='*.cs' HIS UC | wc -l              # 801
grep -rln 'ConfigApplicationWorker.Get<' --include='*.cs' HIS UC | wc -l # 501
grep -rln 'SdaConfigs.Get<' --include='*.cs' HIS UC | wc -l              # 130
grep -rln 'EmrConfigs.Get<' --include='*.cs' HIS | wc -l                 # 11
grep -rln 'LisConfigs.Get<' --include='*.cs' HIS | wc -l                 # 6
```

Mã không được biên dịch hoặc không được gọi (đừng dựa vào khi đọc code):

| Thành phần | Lý do | Nguồn |
|-----------|-------|-------|
| `ConfigApplication/Load.cs` (đọc `ConfigApplication.xml`) | Không có trong danh sách biên dịch; phần `Init` đã bị chú thích | `HIS/HIS.Desktop.LocalStorage.ConfigApplication/HIS.Desktop.LocalStorage.ConfigApplication.csproj:62-68`, `HIS/HIS.Desktop.LocalStorage.ConfigApplication/Load.cs:35-91` |
| `ConfigButtonWorker`, `SdaConfigButtonGet`, `SdaConfigButtonUserGet` (bảng `SDA_MODULE_BUTTON*`) | Không có trong danh sách biên dịch của cả hai project | `HIS/HIS.Desktop.LocalStorage.ConfigHideControl/HIS.Desktop.LocalStorage.ConfigHideControl.csproj:66-68`, `HIS/HIS.Desktop.LocalStorage.ConfigCustomizaButton/HIS.Desktop.LocalStorage.ConfigCustomizaButton.csproj:62-66` |
| `Program.InitialConfig()` | Chỉ có định nghĩa, không có lời gọi | `HIS/HIS.Desktop/Program.cs:242-257` |
| `frmLogin.InitConfigWorker()` | Chỉ có định nghĩa, không có lời gọi | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:148-162` |
| `HIS/HIS.Desktop/Modules/Config/frmDesktopConfig.cs` | Không nơi nào khởi tạo; mở tệp `Benh Vien Thong Minh.exe.config` không khớp tên chương trình `HIS` | `HIS/HIS.Desktop/Modules/Config/frmDesktopConfig.cs:148`, `HIS/HIS.Desktop/HIS.Desktop.csproj:11` |
| `IRegisterHisConfig`, `IRegisterAppConfig` | Không tìm thấy lớp hiện thực ngoài project khai báo | `HIS/HIS.Desktop.DelegateRegister/IRegisterHisConfig.cs:26`, `HIS/HIS.Desktop.DelegateRegister/IRegisterAppConfig.cs:26` |

Công cụ sửa cấu hình máy trạm (ba bản):

| Bản | Tệp tham số chạy mở ra | Khớp tên chương trình `HIS`? | Nguồn |
|-----|------------------------|------------------------------|-------|
| Chương trình độc lập `HIS.Desktop.DesktopConfig` | `HIS.exe.config`, thêm `Integrate/EMR/ConnectToEMR.exe.config` | Có | `HIS/HIS.Desktop.DesktopConfig/frmDesktopConfig.cs:49`, `HIS/HIS.Desktop.DesktopConfig/frmDesktopConfig.cs:54` |
| Module `HIS.Desktop.Plugins.DesktopConfig` | `HIS.Desktop.exe.config` | Không | `HIS/Plugins/HIS.Desktop.Plugins.DesktopConfig/UCDesktopConfig.cs:129` |
| Form trong shell (không dùng) | `Benh Vien Thong Minh.exe.config` | Không | `HIS/HIS.Desktop/Modules/Config/frmDesktopConfig.cs:148` |

### 6.3 Nơi đọc khóa tệp tham số chạy (E5)

Định nghĩa khóa: `HIS/HIS.Desktop/App.config:52-117` (khối `appSettings` bắt đầu bằng `<clear/>` ở `HIS/HIS.Desktop/App.config:51`). Lệnh dò nơi đọc: `grep -rn --include='*.cs' -F '"<khóa>"' HIS Common UC MPS`.

| Khóa | Nơi đọc |
|------|---------|
| `Inventec.Token.ClientSystem.*` | Không có trong repo; chỉ thấy ở công cụ sửa và kiểm tra kết nối `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:180` |
| `Inventec.Common.WebApiClient.Timeout` | `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:45` |
| `Inventec.Common.LocalStorage.SdaConfig.SdaConfigGet.Uri.Base` | `Common/Inventec.Common/Inventec.Common.LocalStorage.SdaConfig/ConfigLoader.cs:29` |
| `Inventec.Desktop.Icon`, `Inventec.Desktop.ApplicationCode` | `HIS/HIS.Desktop.LocalStorage.LocalData/GlobalVariables.cs:269`, `HIS/HIS.Desktop.LocalStorage.LocalData/GlobalVariables.cs:31` |
| `Inventec.Desktop.Execute` | `HIS/HIS.Desktop/Program.cs:44-45` |
| `Inventec.Speech.Voice.*` | `Common/Inventec.Speech/Inventec.Speech/SpeechServiceConstant.cs:31`, `Common/Inventec.Speech/Inventec.Speech/SpeechServiceConstant.cs:34` |
| `HIS.Desktop.PrintTemplate` | `HIS/HIS.Desktop.LocalStorage.Location/PrintStoreLocation.cs:25-33` |
| `His.Config.PrintType.Printer` | `HIS/HIS.Desktop.LocalStorage.LocalData/GlobalVariables.cs:184-190` |
| `His.Desktop.MaxTabPageItemCount` | `HIS/HIS.Desktop/Base/Menu.cs:53` |
| `Inventec.Desktop.Common.Message.AutoFormDelay` | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:727`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1187` |
| `Inventec.Desktop.Core.PluginPath` | `Common/Inventec.Desktop/Inventec.Desktop.Core/Platform.cs:284` |
| `His.Desktop.TimeSyncConfig` | `HIS/HIS.Desktop/Base/SystemTimeManager.cs:41` |
| `HIS.Desktop.XmlCacheMonitor.*`, `HIS.Desktop.XmlRamMonitor.*` | `HIS/HIS.Desktop.XmlCacheMonitor/XmlCacheMonitorConfig.cs:39`, `HIS/HIS.Desktop.XmlRamMonitor/XmlCacheMonitorConfig.cs:39` |
| `fss.*` | `Common/Inventec.UC/Inventec.UC.ServerConfig/Data/DataAppConfig.cs:29`, `Common/Inventec.Fss.Client/Inventec.Fss.Utility/FssConstant.cs:13`, `Common/Inventec.Fss.Client/Inventec.Fss.Utility/FssConstant.cs:17` |
| `Aup.uri.base`, `Aup.timeout` | `Common/Inventec.Aup.Client/Inventec.Aup.Utility/AupConstant.cs:36`, `Common/Inventec.Aup.Client/Inventec.Aup.Utility/AupConstant.cs:39` |
| `Integrate.Aup.Inventec.AUS`, `Integrate.UpdateOfAup.Inventec.AUS` | `HIS/HIS.Desktop/Modules/WaitingForm/frmUgrade.cs:41`, `HIS/HIS.Desktop/Modules/WaitingForm/frmUgradeAUS.cs:41` |
| `His.EventLog.Sda` | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:183` |
| `MPS.Processor.Instance.Dll.Folder` | `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:196` |
| `PortConfig.*` | `Common/Inventec.Common/Inventec.Common.Rs232/PortConfig.cs:29-34` |
| `Tos.Connector.Code`, `Cos.SendToDevice.TimeOut` | `Common/Inventec.Common/Inventec.Common.ConnectDevice/Store/Config.cs:28-29` |
| `Inventec.Common.ElectronicBill.*` | `HIS/Plugins/HIS.Desktop.Plugins.InvoiceCreateForTreatment/frmInvoiceCreateForTreatment.cs:70-76` |
| `Inventec.UC.ListReports.PrintType` | `Common/Inventec.UC/Inventec.UC.ListReports/Design/Template3/Template3Plus_Button.cs:262` |
| `Inventec.ScnConsumer.*` | Chỉ còn trong dòng đã chú thích `HIS/HIS.Desktop.DesktopConfig/frmDesktopConfig.cs:153-156` |
| `FingerPrint.TimeOut` | `HIS/Plugins/EMR.Desktop.Plugins.EmrPatientCertificateRegister/frmEmrPatientCertificateRegister.cs:911` |
| `MPS.PrintLog.RepeatTime` | `MPS/MPS.ProcessorBase/PrintLog/PrintLogProcess.cs:38` |
| `Inventec.Desktop.Common.Message.PendingTime` | `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:35` |
| `VPlus.PathLicense` | `HIS/Plugins/HIS.Desktop.Plugins.SdaLicense/frmSdaLicense.cs:93` |
| `APP.IsUnitTest` | Không có; mã đọc `HIS.Desktop.IsRunUnitTest` tại `HIS/HIS.Desktop/Program.cs:50` |

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

- **Tệp `App.config` là cơ chế cấu hình ứng dụng của .NET Framework.** Khi build, tệp được đổi tên theo chương trình (`HIS.exe.config`, theo `AssemblyName` tại `HIS/HIS.Desktop/HIS.Desktop.csproj:11`). Bản viết lại có thể gộp L1 và L2 thành một tệp, nhưng cần giữ tên khóa nếu muốn dùng lại tệp đang triển khai.
- **Đọc khóa L2 trong trường tĩnh.** Nhiều khóa được đọc trong bộ khởi tạo tĩnh bằng `int.Parse` không có mặc định (`fss.timeout`, `Aup.timeout`, `Inventec.Speech.Voice.TimeOut`). Thiếu khóa thì cả lớp chứa nó lỗi khởi tạo. Bản viết lại nên kiểm tra tệp cấu hình một lần lúc khởi động và báo lỗi rõ ràng.
- **Tài khoản nằm dạng rõ trong tệp cục bộ.** Khóa `Inventec.Common.ElectronicBill.*` và `Inventec.ScnConsumer.*` chứa tên đăng nhập, mật khẩu. Bản viết lại nên chuyển sang kho bí mật của hệ điều hành hoặc lấy từ backend.
- **Registry Windows** giữ chi nhánh và ngôn ngữ (L3). Nền tảng khác cần một kho cục bộ theo người dùng tương đương, khóa theo thư mục cài.
- **Kho cấu hình là trường tĩnh toàn cục**, không phân biệt phiên. L5, L6 dùng `ConcurrentDictionary`; L4, L7 dùng `Dictionary` thường. Nạp song song L4 và L5 an toàn vì hai kho tách nhau.
- **Duyệt cây giao diện gắn chặt với loại control DevExpress và WinForms**. Vùng chứa được duyệt: `LayoutControl`, `XtraTabControl`, `UserControl`, `XtraUserControl`, `PanelControl`, `XtraScrollableControl`, `Panel`, `GroupBox`, `NavBarControl` (`HIS/HIS.Desktop.Utility/HideControlInControlProcess.cs:60-78`). Bên trong bố cục: `TabbedControlGroup`, `LayoutControlItem` (`HIS/HIS.Desktop.Utility/HideControlInControlProcess.cs:164-167`). Khôi phục bố cục áp cho `GridControl`, `TreeList` (`HIS/HIS.Desktop.Utility/CustomizaButtonAndRestoreLayoutInControlProcess.cs:131-141`). Bản viết lại cần một quy tắc tương đương: vùng chứa nào góp tên vào đường dẫn, thành phần lá nào được đổi nhãn. Nếu cấu trúc khác thì dữ liệu L8 hiện có phải chuyển đổi.
- **Phím tắt** trong `CURRENT_SHORTCUT`/`SHORTCUT` được phân tích bằng `XKeysConverter.Parse` rồi ép sang `System.Windows.Forms.Keys` (`HIS/HIS.Desktop.Utility/CustomizaButtonAndRestoreLayoutInControlProcess.cs:163-165`). Cú pháp chuỗi phụ thuộc bộ chuyển đổi này.
- **Áp dụng L8 qua luồng phụ rồi `Invoke`**: `FormBase.OnLoad` tạo `Thread` gọi `this.Invoke(...)`. Kết quả là chạy trên luồng giao diện, sau khi `OnLoad` trả về. Bản viết lại chỉ cần đảm bảo áp dụng sau khi dựng xong cây giao diện.
- **Thứ tự bản ghi trùng khóa L5** do backend quyết định. Bản viết lại nên sắp xếp rõ ràng (ví dụ bản ghi gắn chi nhánh thắng bản ghi chung) và xác nhận với backend (xem section 8).
- **Ánh xạ loại in ném lỗi khi dữ liệu lệch.** Nếu khóa App.config khác rỗng, module cấu hình máy in có trạng thái lưu nhưng không có mục `His.Config.PrintType.Printer`, thì `value1` rỗng và `value1.Split` ném `NullReferenceException` (`HIS/HIS.Desktop.LocalStorage.LocalData/GlobalVariables.cs:191-203`), và hàm này không tự bắt lỗi. Bản viết lại nên coi nguồn thiếu là danh sách rỗng.
- **Một exception làm dừng cả hàm `LoadConfig` của module.** Ví dụ `Decimal.Parse` không có kiểm tra ở `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/Config/HisConfigCFG.cs:142-143`. Khóa đứng sau dòng lỗi giữ giá trị mặc định của kiểu.

## 8. Câu hỏi mở / suy luận chưa xác minh

- [Suy luận] Lệnh nạp L4, L5 trước đăng nhập chạy khi consumer chưa có token phiên (`HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:864-868`). Shell vẫn đọc `HIS.Aup.BaseUri` từ kết quả đó (`HIS/HIS.Desktop/Program.cs:164`), nên có thể backend cho phép đọc cấu hình không cần token. Chưa có mã backend để xác nhận.
- [Suy luận] Ý đồ nghiệp vụ có lẽ là "bản ghi gắn chi nhánh thắng bản ghi chung", nhưng client không bảo đảm điều này (E14). Cần backend xác nhận thứ tự trả về của `/api/HisConfig/Get`.
- [Suy luận] Ý nghĩa của các khóa `Inventec.Token.ClientSystem.*` được suy ra từ tên. Thư viện đọc chúng (`Inventec.Token`) là bản dựng sẵn trong `lib/`, không có trên máy.
- [Suy luận] Đơn vị thời gian của `His.Desktop.TimeSyncConfig`, `Inventec.Token.ClientSystem.Timeout`, `fss.timeout`, `Aup.timeout`, `Inventec.Speech.Voice.TimeOut` chưa xác minh; chỉ `Inventec.Common.WebApiClient.Timeout` có chú thích "seconds".
- `HIS.Desktop.IsUseRegistryToken` được đọc như khóa L5 (`HIS/HIS.Desktop/Modules/Login/frmLogin.cs:172`), nhưng hai công cụ sửa lại coi là khóa L2, và `App.config` không có khóa này. Nguồn nào là chuẩn?
- `App.config` khai báo `APP.IsUnitTest` nhưng mã đọc `HIS.Desktop.IsRunUnitTest`. Khóa nào đúng?
- Hai trong ba công cụ sửa cấu hình máy trạm mở sai tên tệp tham số chạy (mục 6.2). Bản nào đang được dùng khi triển khai thực tế? Câu hỏi này cần đội vận hành trả lời; phase 14 cần thông tin này.
- Sau khi sửa quy tắc ẩn hoặc tùy biến nút (Ctrl+Shift+H/S), không thấy lời gọi `ReloadAll` của L8 ngoài project khai báo. [Suy luận] Thay đổi chỉ hiệu lực sau khi đăng nhập lại với chi nhánh/người dùng khác hoặc khởi động lại; cần kiểm tra module `ModuleControlVisible`, `ModuleButtonCustomize`.
- L9 (`SAR_PRINT_TYPE_CFG`) bị tắt với ghi chú `//TODO`. Có kế hoạch bật lại không, hay đã thay bằng cơ chế khác ở [08-print-pipeline.md](08-print-pipeline.md)?
- Khái niệm "cấu hình dùng chung SDA" (L4) và "cấu hình phân hệ" (L6) chưa có trong glossary [00-index.md](00-index.md#5-thuật-ngữ); phase rà soát chéo nên cân nhắc bổ sung.
- Danh sách khóa L5 đầy đủ chỉ có trên backend. Client không có tệp khai báo tập trung; muốn liệt kê cần truy vấn `HIS_CONFIG` hoặc quét hằng chuỗi trong thư mục `Config/` của các module.
