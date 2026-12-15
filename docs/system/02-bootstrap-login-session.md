# Khởi động, đăng nhập và phiên làm việc

> Phạm vi: từ lúc mở ứng dụng đến khi Shell sẵn sàng, toàn bộ vòng đời phiên (token, hết hạn, không thao tác, mất token, đăng xuất) và các tác vụ nền chạy sau đăng nhập · Nguồn chính: `HIS/HIS.Desktop/Program.cs`, `HIS/HIS.Desktop/Modules/Login/`, `HIS/HIS.Desktop/Modules/Main/`, `HIS/HIS.Desktop.Control.Session/SessionManager.cs`, `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs` · Mức xác minh: Một phần

## 1. Mục đích và phạm vi

File này đặc tả:

- Trình tự khởi động của Shell: nạp cấu hình, tự cập nhật, đăng nhập, nạp dữ liệu phiên, dựng menu, mở màn hình chính, chọn phòng làm việc.
- Ba lối vào phiên: dùng lại token của phiên trước, token cũ bị từ chối, đăng nhập mới.
- Vòng đời phiên: cách token được gắn vào request, cảnh báo hết hạn, tự đăng xuất khi không thao tác, xử lý khi backend báo mất token, các cách kết thúc phiên.
- Đồng bộ thời gian máy trạm với máy chủ.
- Danh sách tác vụ nền khởi chạy khi Shell mở, kèm chu kỳ.

Ngoài phạm vi:

- Logic xác thực phía backend. Tài liệu chỉ mô tả phía client gọi gì và nhận gì.
- Chi tiết cache dữ liệu: xem [06-data-cache.md](06-data-cache.md).
- Nạp module và dựng menu theo quyền: xem [03-plugin-lifecycle.md](03-plugin-lifecycle.md).
- Contract request/response chung: xem [04-backend-communication.md](04-backend-communication.md).
- Khóa cấu hình máy trạm và thứ tự ưu tiên cấu hình: xem [07-configuration.md](07-configuration.md).
- Tự cập nhật phiên bản, log, tiến trình phụ: xem [13-operations.md](13-operations.md) và [12-integrations.md](12-integrations.md).

## 2. Khái niệm

Thuật ngữ chung (Shell, Token phiên, Cấu hình toàn viện, Cấu hình theo người dùng, Cấu hình máy trạm, Lớp truy cập backend, Tham số chung, Cache danh mục) dùng theo [glossary](00-index.md#5-thuật-ngữ). Bảng dưới chỉ thêm các khái niệm riêng của chủ đề này.

| Khái niệm | Định nghĩa |
|-----------|------------|
| Phiên | Khoảng thời gian từ khi client có token hợp lệ đến khi token bị thu hồi, hết hạn hoặc ứng dụng thoát |
| Dữ liệu token | Gói client nhận khi đăng nhập: mã token, thời điểm hết hạn, tài khoản và tên người dùng |
| Máy chủ token | Thành phần cấp, kiểm tra và thu hồi token. Client gọi qua thư viện quản lý token, không gọi URI trực tiếp. [Suy luận] Đây là ACS |
| Token lưu cục bộ | Token của phiên trước được lưu trên máy trạm để lần mở sau vào thẳng, chỉ khi cấu hình cho phép |
| Thu hồi token | Gọi máy chủ token để hủy token và xóa bản lưu cục bộ |
| Kết quả phân quyền | Danh sách module và control người dùng được phép dùng, lấy từ ACS sau đăng nhập |
| Chi nhánh | Cơ sở của bệnh viện. Người dùng chọn chi nhánh lúc đăng nhập, client ghi nhớ chi nhánh đang dùng |
| Phòng làm việc | Phòng người dùng làm việc trong phiên. Client báo cho backend để gắn phòng vào phiên |
| Bộ xử lý mất phiên | Hành động client chạy khi một request bất kỳ nhận phản hồi "chưa xác thực" |
| Khởi động lại về đăng nhập | Kết thúc toàn bộ trạng thái trong bộ nhớ và mở lại ứng dụng từ đầu, quay về màn hình đăng nhập |

## 3. Đặc tả hành vi

### 3.1 Tổng quan luồng khởi động

```mermaid
sequenceDiagram
    autonumber
    participant ND as Người dùng
    participant APP as Tiến trình ứng dụng
    participant NAP as Màn hình nạp dữ liệu
    participant DN as Màn hình đăng nhập
    participant TK as Máy chủ token
    participant ACS as ACS
    participant MOS as MOS
    participant SDA as SDA
    participant SH as Shell
    ND->>APP: Mở ứng dụng
    APP->>APP: Dừng tiến trình phụ còn sót, khởi tạo ngôn ngữ, cỡ chữ, IP máy trạm
    APP->>NAP: Nạp trước đăng nhập
    NAP->>NAP: Đọc cấu hình máy trạm (địa chỉ các backend)
    par Song song
        NAP->>SDA: Nạp cấu hình hệ thống dùng chung
    and
        NAP->>MOS: Nạp cấu hình toàn viện
    end
    APP->>APP: Kiểm tra và chạy tự cập nhật nếu có địa chỉ dịch vụ cập nhật
    APP->>DN: Mở màn hình đăng nhập
    alt Có token lưu cục bộ và cấu hình cho phép
        DN->>TK: Đọc và kiểm tra token đã lưu
        DN->>ACS: Gọi authorize với token đã lưu
        ACS-->>DN: Kết quả phân quyền hoặc lỗi
    else Đăng nhập mới
        ND->>DN: Tài khoản, mật khẩu, chi nhánh, ngôn ngữ
        DN->>TK: Đăng nhập
        TK-->>DN: Dữ liệu token
        DN->>ACS: Đồng bộ thời gian
        DN->>MOS: Kiểm tra lịch làm việc
    end
    DN->>DN: Đăng ký bộ xử lý mất phiên
    DN->>NAP: Nạp dữ liệu phiên
    NAP->>MOS: Cấu hình theo người dùng, cấu hình toàn viện, danh mục
    NAP->>ACS: Authorize để lấy kết quả phân quyền
    NAP->>NAP: Nạp module, mẫu in, tham số hệ thống
    DN->>MOS: Xóa phiên khác nếu bật chế độ một phiên
    DN->>SH: Mở Shell
    SH->>SH: Dựng menu, thanh trạng thái
    SH->>SH: Khởi chạy tác vụ nền
    SH->>MOS: Lấy phòng của người dùng theo chi nhánh
    SH->>MOS: Gắn phòng làm việc vào phiên
    SH-->>ND: Màn hình chính sẵn sàng
```

| Bước | Hành động | Input | Output | Lỗi và cách xử lý |
|------|-----------|-------|--------|-------------------|
| B1 | Dừng các tiến trình phụ còn chạy từ lần trước | — | — | Lỗi chỉ ghi log |
| B2 | Khởi tạo ngôn ngữ, cỡ chữ, kho chuỗi, IP máy trạm | Cấu hình máy trạm | Trạng thái giao diện ban đầu | Lỗi ở bất kỳ bước nào trong khối khởi động sẽ dừng khởi động và chỉ ghi log |
| B3 | Nạp trước đăng nhập: đọc cấu hình máy trạm, nạp song song cấu hình hệ thống dùng chung và cấu hình toàn viện | Tệp cấu hình máy trạm | Địa chỉ các backend, cấu hình toàn viện trong bộ nhớ | Lỗi được ghi log, luồng vẫn tiếp tục với giá trị rỗng |
| B4 | Tự cập nhật phiên bản (xem [13-operations.md](13-operations.md)) | Địa chỉ dịch vụ cập nhật từ cấu hình toàn viện, nếu không có thì dùng địa chỉ mặc định của thư viện cập nhật | Có thể chạy trình cập nhật | Không có địa chỉ thì bỏ qua và ghi log |
| B5 | Đánh dấu "chưa có phiên" rồi mở màn hình đăng nhập | — | — | — |
| B6 | Chọn lối vào phiên (mục 3.3) | Token lưu cục bộ hoặc thông tin người dùng nhập | Dữ liệu token | Xem mục 3.3 |
| B7 | Đăng ký bộ xử lý mất phiên **trước** khi nạp dữ liệu | — | — | — |
| B8 | Nạp dữ liệu phiên (mục 3.4) | Dữ liệu token, chi nhánh | Cấu hình, cache, kết quả phân quyền, danh sách module | Phản hồi "chưa xác thực" kích hoạt bộ xử lý mất phiên |
| B9 | Xóa phiên khác của cùng tài khoản nếu bật chế độ một phiên | Cấu hình toàn viện | — | Chạy nền. Lỗi chỉ ghi log |
| B10 | Mở Shell, dựng menu, khởi chạy tác vụ nền, kiểm tra hạn mật khẩu, chọn phòng (mục 3.5) | Kết quả phân quyền, cấu hình | Màn hình chính | Xem mục 3.5 |

Client **không** kiểm tra kết nối riêng trước khi đăng nhập. Lời gọi mạng đầu tiên là nạp cấu hình (B3) và kiểm tra phiên bản cập nhật (B4). Nếu backend không phản hồi lúc đăng nhập, người dùng nhận thông báo "không kết nối được tới máy chủ hệ thống" (mục 3.3). Việc kiểm tra kết nối định kỳ chỉ bắt đầu khi Shell đã mở (mục 3.12).

### 3.2 Nạp trước đăng nhập

- Cấu hình toàn viện được nạp **trước** khi có token. Ở bước này client chưa gắn token vào kết nối nào.
- Màn hình nạp dữ liệu hiển thị thanh tiến độ (0 đến 100), tăng dần sau mỗi nhóm việc, và tự đóng khi xong.
- Kết quả nạp ở bước này dùng cho: địa chỉ dịch vụ cập nhật (B4), cờ cho phép dùng token lưu cục bộ (mục 3.3).

### 3.3 Đăng nhập — ba lối vào phiên

```mermaid
flowchart TD
    S["Mở màn hình đăng nhập"] --> C1{"Cấu hình cho phép dùng token lưu cục bộ?"}
    C1 -- Không --> F["Hiển thị form đăng nhập"]
    C1 -- Có --> R["Đọc token đã lưu"]
    R --> C2{"Có token và thông tin người dùng?"}
    C2 -- Không --> F
    C2 -- Có --> A["Gắn token vào mọi kết nối, gọi authorize tới ACS"]
    A --> C3{"ACS chấp nhận?"}
    C3 -- Có --> L1["Nạp dữ liệu phiên dạng dùng lại token"]
    C3 -- Không --> X["Thu hồi và xóa token đã lưu"]
    X --> F
    F --> V{"Tài khoản, mật khẩu, chi nhánh đều có giá trị?"}
    V -- Không --> F
    V -- Có --> T["Gọi máy chủ token để đăng nhập"]
    T --> C4{"Thành công?"}
    C4 -- Không --> M["Hiển thị thông báo lỗi"] --> F
    C4 -- Có --> P{"Bật yêu cầu độ phức tạp và mật khẩu chưa đạt?"}
    P -- Có --> PW["Thông báo, mở màn đổi mật khẩu, thu hồi token"] --> F
    P -- Không --> SY["Đồng bộ thời gian, đặt ngôn ngữ"]
    SY --> SC{"Lịch làm việc hợp lệ?"}
    SC -- Không --> SX["Hiển thị thông báo từ backend, thu hồi token"] --> F
    SC -- Có --> L2["Nạp dữ liệu phiên dạng đăng nhập mới"]
    L1 --> MAIN["Xóa phiên khác nếu cần, mở Shell"]
    L2 --> MAIN
```

**Lối 1 — Dùng lại token của phiên trước.** Chỉ chạy khi cấu hình toàn viện `HIS.Desktop.IsUseRegistryToken` bằng `"1"`. Client đọc token đã lưu, rồi gọi authorize tới ACS để xác nhận. Lý do: thư viện token chỉ hỏi máy chủ token, nên một token đã bị hủy phía MOS/SDA/LIS vẫn được coi là hợp lệ. Khi đó client sẽ vào Shell nhưng mọi API đều trả về "chưa xác thực" và cache rỗng. Bước authorize chặn tình huống này.

**Lối 2 — Token cũ bị từ chối.** Client thu hồi token, xóa bản lưu cục bộ và hiển thị form đăng nhập. Nếu không có token cũ, client chỉ ghi log rồi hiển thị form.

**Lối 3 — Đăng nhập mới.**

1. Form đăng nhập được khởi tạo với:
   - danh sách chi nhánh đang hoạt động, lấy từ MOS;
   - chi nhánh mặc định: ưu tiên mã chi nhánh khai báo trong cấu hình máy trạm, sau đó đến chi nhánh đã dùng lần trước, cuối cùng là chi nhánh đầu danh sách;
   - tài khoản đăng nhập lần trước, đọc từ trạng thái ghi nhớ.
2. Khi người dùng nhập xong tài khoản, client lấy danh sách phòng của tài khoản đó và lọc danh sách chi nhánh, chỉ giữ chi nhánh có phòng. Nếu tài khoản chưa có phòng nào, client giữ nguyên toàn bộ danh sách chi nhánh.
3. Kiểm tra trên client theo thứ tự: tài khoản rỗng, mật khẩu rỗng, chưa chọn chi nhánh. Gặp lỗi đầu tiên thì báo lỗi và đưa con trỏ về ô tương ứng.
4. Gọi máy chủ token để đăng nhập. Request gửi tài khoản, mật khẩu và nội dung tệp phiên bản ứng dụng. Thành công thì client gắn token vào kết nối SDA/MOS của thành phần đăng nhập.
5. Nếu cấu hình `MOS.ACS_USER.PasswordComplexity.Require` bằng `"1"` mà mật khẩu vừa nhập chưa đạt độ phức tạp (mục 5), client:
   - báo cho người dùng;
   - mở màn đổi mật khẩu;
   - thu hồi token;
   - ở lại form đăng nhập để người dùng đăng nhập lại bằng mật khẩu mới.
6. Đồng bộ thời gian (mục 3.11). Đổi ngôn ngữ giao diện theo lựa chọn trên form và đặt mã ngôn ngữ cho lớp truy cập backend.
7. Gắn token vào mọi kết nối backend. Gọi `api/HisEmployeeSchedule/CheckSchedule`:
   - kết quả `false`: hiển thị thông báo backend trả về, thu hồi token, ở lại form đăng nhập;
   - kết quả `true`: sang bước 8.
8. Giới hạn một phiên trên một máy (TN-357). Chỉ chạy khi khóa `HIS.Desktop.SingleSessionPerMachine.RoleCodes` có giá trị và `RoleDatas` của token (gồm vai trò kế thừa) có mã vai trò trùng với một mã trong khóa. Gọi ACS `api/Token/GetOtherSessionInMachine` lấy các phiên `IS_ACTIVE = 1` khác cùng `MACHINE_NAME` (tên máy lấy từ bản ghi ACS_TOKEN của phiên vừa tạo):
   - không có phiên khác: sang bước 9;
   - có: hộp hỏi nêu tài khoản, tên và giờ đăng nhập của từng phiên. Đồng ý thì gọi `api/Token/RemoveOtherSessionInMachine` (khóa bản ghi ACS_TOKEN, xóa RAM ACS, xóa credential ở các resource backend) rồi sang bước 9; Không thì thu hồi token vừa cấp, ở lại form đăng nhập;
   - gọi API lỗi hoặc thu hồi thất bại: báo lỗi, ghi log, thu hồi token vừa cấp, ở lại form đăng nhập.
9. Ẩn form đăng nhập và nạp dữ liệu phiên.

Lỗi trong lúc đăng nhập:

| Tình huống | Thông báo cho người dùng |
|------------|--------------------------|
| Lỗi kết nối hoặc lỗi giao thức từ backend | Thông báo chung `PhanMemKhongKetNoiDuocToiMayChuHeThong` |
| Máy chủ token từ chối đăng nhập | Thông báo lỗi trong tham số chung trả về |
| Ngoại lệ chưa kiểm soát | Thông báo chung `HeThongTBXuatHienExceptionChuaKiemDuocSoat` |

Nút **Thoát** trên form đăng nhập thu hồi token rồi thoát ứng dụng. Nút **Cấu hình** mở công cụ cấu hình máy trạm riêng.

### 3.4 Nạp dữ liệu phiên

Hai lối vào phiên dùng hai biến thể nạp dữ liệu. Cả hai đều chạy trên màn hình nạp dữ liệu có thanh tiến độ.

| Bước | Dùng lại token (lối 1) | Đăng nhập mới (lối 3) |
|------|------------------------|-----------------------|
| N1 | Đọc mã ngôn ngữ đã lưu, đặt cho lớp truy cập backend | — (ngôn ngữ đã đặt ở 3.3) |
| N2 | Gắn token vào mọi kết nối, **rồi** đồng bộ thời gian | — (đã đồng bộ ở 3.3) |
| N3 | Nếu chưa có chi nhánh hiện tại: lấy phòng của người dùng, suy ra chi nhánh. Nếu chỉ có đúng một chi nhánh thì chọn chi nhánh đó | Nếu chi nhánh chọn trên form khác chi nhánh đang ghi nhớ thì ghi nhớ chi nhánh mới và đánh dấu "đổi chi nhánh" |
| N4 | Ghi sự kiện đăng nhập thành công, ghi nhớ tài khoản | Ghi nhớ tài khoản, đánh dấu "đổi tài khoản" nếu khác lần trước |
| N5 | Nạp các nhóm cấu hình theo người dùng: cấu hình ứng dụng, ẩn control, tùy biến nút, tùy biến giao diện | Chỉ nạp lại khi đổi chi nhánh, đổi tài khoản hoặc chưa có cấu hình |
| N6 | Chuẩn bị phiên: chọn loại cache cục bộ theo cấu hình theo người dùng; nếu cache loại 2 thì cài đặt và khởi động dịch vụ cache; nạp lại cấu hình toàn viện và cấu hình LIS; xóa phòng làm việc, sổ thu chi đang dùng và cache dữ liệu của phiên cũ | Như cột trái, nhưng mức xóa phụ thuộc cờ "đổi chi nhánh" hoặc "đổi tài khoản" |
| N7 | Song song: khởi tạo cache cục bộ; nạp các danh mục lõi (phòng dịch vụ, phòng sử dụng, dịch vụ, giá dịch vụ, mã bệnh, nơi đăng ký khám chữa bệnh); gọi authorize tới ACS để lấy kết quả phân quyền | Chỉ chạy khi đổi chi nhánh hoặc chưa có danh sách module |
| N8 | Song song: nạp tham số in và tham số hệ thống vào bộ nhớ; dựng danh sách module theo quyền, nạp module báo cáo và bộ xử lý mẫu in | Như cột trái |

Kết thúc nạp dữ liệu, màn hình nạp tự đóng. Nếu authorize ở N7 trả mã lỗi nghiệp vụ `ACS401`, client hiển thị "Người dùng đã hết phiên làm việc, vui lòng đăng nhập lại" và chạy bộ xử lý mất phiên.

Danh sách danh mục lõi và cơ chế cache: xem [06-data-cache.md](06-data-cache.md). Dựng module theo quyền: xem [03-plugin-lifecycle.md](03-plugin-lifecycle.md).

### 3.5 Dựng Shell và chọn phòng làm việc

1. Khi khởi tạo, Shell chạy song song: nạp nhãn theo ngôn ngữ, menu cỡ chữ, menu trên cùng, nút theo quyền, thanh trạng thái, menu ngôn ngữ, bộ xử lý mẫu in. Sau đó Shell dựng thanh lối tắt từ danh sách module.
2. Thanh trạng thái hiển thị: tài khoản kèm tên người dùng, IP máy trạm, chi nhánh, phiên bản ứng dụng, và dòng "Phiên làm việc còn hiệu lực đến" kèm thời điểm hết hạn của token.
3. Khi Shell hiển thị, client lần lượt:
   1. kiểm tra giấy phép tính năng;
   2. khởi chạy các tác vụ nền (mục 3.12);
   3. kiểm tra hạn mật khẩu;
   4. chọn phòng làm việc.

**Kiểm tra hạn mật khẩu.** Chỉ chạy khi cấu hình `MOS.ACS_USER.PasswordExpire.WarningDays` là số nguyên lớn hơn 0. Client lấy thông tin tài khoản từ ACS rồi xét:

| Điều kiện | Hành động |
|-----------|-----------|
| Tài khoản chưa từng đổi mật khẩu | Hỏi người dùng có muốn đổi ngay không |
| Số ngày từ lần đổi gần nhất (chỉ tính ngày) lớn hơn hoặc bằng ngưỡng | Hỏi người dùng có muốn đổi ngay không |
| Không lấy được tài khoản, hoặc mốc đổi mật khẩu không đọc được | Bỏ qua và ghi cảnh báo |
| Người dùng chọn **Có** | Mở màn đổi mật khẩu bắt buộc. Màn này không đóng được cho đến khi đổi thành công. Đổi xong thì khởi động lại về đăng nhập |
| Người dùng chọn **Không** hoặc đóng hộp thoại | Thoát ứng dụng (mục 3.10) |

Kiểm tra này chạy **trước** bước chọn phòng, vì bước chọn phòng có thể mở hộp thoại riêng.

**Chọn phòng làm việc.**

| Số phòng của người dùng trong chi nhánh hiện tại | Hành động |
|--------------------------------------------------|-----------|
| 0 | Báo "Tài khoản chưa được cấu hình tài khoản phòng của chi nhánh". Shell vẫn mở nhưng không có phòng làm việc |
| 1 | Tự chọn phòng đó: gửi danh sách phòng tới `api/Token/UpdateWorkPlaceList` để gắn phòng vào phiên, rồi mở module mặc định của phòng |
| Nhiều hơn 1 | Mở module chọn phòng, rồi mở module mặc định của phòng |

Gắn phòng thành công thì client ghi nhớ loại phòng và cập nhật chi nhánh nếu phòng thuộc chi nhánh khác. Gắn phòng thất bại thì client hiển thị thông báo lỗi và xóa trạng thái phòng. Lời gọi gắn phòng dùng bộ xử lý mất phiên riêng cho request này.

### 3.6 Vòng đời phiên

```mermaid
stateDiagram-v2
    state "Chưa đăng nhập" as ChuaDangNhap
    state "Kiểm tra token đã lưu" as KiemTraToken
    state "Nạp dữ liệu phiên" as NapDuLieu
    state "Hoạt động" as HoatDong
    state "Sắp hết hạn" as SapHetHan
    state "Hết hạn" as HetHan
    state "Mất token" as MatToken
    state "Khởi động lại về đăng nhập" as KhoiDongLai
    state "Thoát" as Thoat
    [*] --> ChuaDangNhap
    ChuaDangNhap --> KiemTraToken : Cho phép dùng token lưu cục bộ
    KiemTraToken --> NapDuLieu : ACS chấp nhận
    KiemTraToken --> ChuaDangNhap : Bị từ chối, thu hồi token
    ChuaDangNhap --> NapDuLieu : Đăng nhập mới thành công
    ChuaDangNhap --> Thoat : Nút Thoát
    NapDuLieu --> HoatDong : Nạp xong, mở Shell
    NapDuLieu --> MatToken : Phản hồi chưa xác thực
    HoatDong --> SapHetHan : Thời gian còn lại nhỏ hơn hoặc bằng ngưỡng cảnh báo
    SapHetHan --> HetHan : Quá thời điểm hết hạn
    HetHan --> KhoiDongLai : Người dùng đồng ý thoát
    HetHan --> HetHan : Người dùng từ chối, hỏi lại ở chu kỳ sau
    HoatDong --> MatToken : Phản hồi chưa xác thực
    SapHetHan --> MatToken : Phản hồi chưa xác thực
    HetHan --> MatToken : Phản hồi chưa xác thực
    MatToken --> KhoiDongLai : Thông báo hết phiên, thu hồi token
    HoatDong --> KhoiDongLai : Đăng xuất, không thao tác quá ngưỡng, đổi mật khẩu
    HoatDong --> Thoat : Đóng cửa sổ chính hoặc từ chối đổi mật khẩu
    KhoiDongLai --> ChuaDangNhap : Tiến trình mới
    Thoat --> [*]
```

| Trạng thái | Nguồn ngưỡng và chu kỳ | Ghi chú |
|------------|------------------------|---------|
| Sắp hết hạn | Cấu hình toàn viện `HIS.Desktop.TimeApplicationCheckTokenTimeout`, dạng `"A\|B"`: A là chu kỳ kiểm tra (phút), B là ngưỡng cảnh báo (mặc định 5) | Chỉ đổi màu và in đậm dòng hạn phiên trên thanh trạng thái |
| Hết hạn | Cùng cấu hình trên | Hỏi người dùng có muốn thoát không. Chọn **Không** thì phiên vẫn chạy cho đến khi backend trả về "chưa xác thực" |
| Không thao tác | Cấu hình toàn viện `HIS.Desktop.SessionTimeout` (phút) | Không phải một trạng thái riêng. Vượt ngưỡng thì khởi động lại về đăng nhập |
| Mất token | Phản hồi "chưa xác thực" từ bất kỳ request nào | Xem mục 3.7 |

**Không có cơ chế gia hạn token đang chạy.** Phiên kết thúc khi token hết hạn phía backend. Xem mục 8.

### 3.7 Gắn token vào request và xử lý mất token

**Gắn token.**

- Mỗi kết nối backend giữ một mã token. Client gán mã token cho mọi kết nối cùng lúc ở các thời điểm sau:
  - khi kiểm tra token đã lưu;
  - sau khi đăng nhập thành công;
  - đầu bước nạp dữ liệu phiên của lối 1;
  - trước khi đọc cấu hình độ phức tạp mật khẩu.
- Mỗi request mang các header ở mục 4.5: token, mã ứng dụng, IP máy trạm. Header token và mã ứng dụng chỉ được thêm khi có giá trị.

**Mất token.** Khi một request nhận phản hồi "chưa xác thực" (HTTP 401), lớp truy cập backend:

1. thêm thông báo "hết phiên" vào tham số chung và đặt cờ có lỗi;
2. gọi bộ xử lý mất phiên riêng của request đó nếu có, nếu không thì gọi bộ xử lý mất phiên toàn cục đã đăng ký ở B7.

Bộ xử lý mất phiên toàn cục:

1. ẩn biểu tượng chờ;
2. hiển thị "Người dùng đã hết phiên làm việc, vui lòng đăng nhập lại";
3. thu hồi token;
4. khởi động lại về đăng nhập.

Hàm "xử lý mất token" mà các module gọi sau mỗi API chỉ **ghi log** khi tham số chung có cờ lỗi. Phản ứng thật trước việc mất token nằm tập trung ở lớp truy cập backend. Các phản hồi lỗi khác: xem [04-backend-communication.md](04-backend-communication.md).

### 3.8 Theo dõi hết hạn token

- Bộ đếm chỉ được bật khi A lớn hơn 0. Mỗi chu kỳ A phút, client so thời điểm hết hạn của token với giờ máy trạm. Cả hai giá trị được mã hóa thành số dạng `yyyyMMddHHmm`, rồi lấy hiệu.
- Hiệu lớn hơn 0 và nhỏ hơn hoặc bằng B: chuyển dòng hạn phiên sang màu đỏ, in đậm.
- Hiệu nhỏ hơn hoặc bằng 0: chuyển dòng hạn phiên sang màu đỏ và hỏi người dùng có muốn thoát không. Câu hỏi ghép từ chuỗi `PhienLamViecConHieuLucDen` (kèm thời điểm hết hạn) và `ThongBaoBanCoMuonThoatPhanMem`. Chọn **Có** thì thu hồi token và khởi động lại về đăng nhập.
- Hiệu là khoảng cách giữa hai số mã hóa, không phải số phút thật. Kết quả chỉ đúng khi hai mốc nằm trong cùng một giờ (xem mục 8).

### 3.9 Tự đăng xuất khi không thao tác

- Bộ đếm chỉ được bật khi `HIS.Desktop.SessionTimeout` là số nguyên lớn hơn 0. Client kiểm tra mỗi 60 giây.
- Thời gian không thao tác được tính từ lần nhập chuột hoặc bàn phím cuối cùng trên **toàn máy trạm**, không riêng trong ứng dụng.
- Khi số phút không thao tác lớn hơn hoặc bằng ngưỡng, client:
  1. dừng bộ đếm;
  2. ghi cảnh báo kèm tài khoản;
  3. hiển thị "Bạn đã không thao tác trong N phút. Phần mềm sẽ đăng xuất và quay về màn hình đăng nhập.";
  4. thu hồi token và khởi động lại về đăng nhập.
- Có cờ chặn để bộ đếm không xử lý lặp trong lúc hộp thoại đang mở.
- Vì client chỉ kiểm tra mỗi phút, thời điểm phát hiện có thể trễ tối đa khoảng một phút so với ngưỡng.

### 3.10 Các cách kết thúc phiên

| Tác nhân | Xác nhận | Thu hồi token | Kết quả |
|----------|----------|---------------|---------|
| Nút đăng xuất trên Shell | Có | Có | Khởi động lại về đăng nhập |
| Đóng cửa sổ chính | Có (chọn Không thì hủy đóng) | Chỉ khi cấu hình theo người dùng `CONFIG_KEY__HIS_DESKTOP__AUTO_TOKEN_LOGOUT_WHILE_CLOSE_APPLICATION` = 1. Nếu không, client chỉ gọi `api/HisAccountBook/Cancel` để hủy yêu cầu dùng sổ thu chi, token vẫn còn hiệu lực | Thoát |
| Token hết hạn, người dùng chọn thoát | Có | Có | Khởi động lại về đăng nhập |
| Không thao tác quá ngưỡng | Chỉ thông báo | Có | Khởi động lại về đăng nhập |
| Đổi mật khẩu thành công | — | Có | Khởi động lại về đăng nhập |
| Từ chối đổi mật khẩu đã đến hạn | Có | Như dòng "Đóng cửa sổ chính" | Thoát |
| Mất token (phản hồi 401) | Chỉ thông báo | Có | Khởi động lại về đăng nhập |
| Lệnh xóa cache từ máy chủ đẩy tin | Chỉ thông báo | Có | Khởi động lại về đăng nhập |
| Lệnh khởi động lại từ máy chủ đẩy tin | Chỉ thông báo | Không | Khởi động lại về đăng nhập |
| Nút Thoát trên form đăng nhập | — | Có | Thoát |

Trước khi kết thúc, nút đăng xuất, đóng cửa sổ chính và từ chối đổi mật khẩu đều xóa tệp cache phía client. Đóng cửa sổ chính và từ chối đổi mật khẩu còn hủy đăng ký kênh đẩy tin và dừng các tiến trình phụ. Chỉ đóng cửa sổ chính ghi thêm log in.

### 3.11 Đồng bộ thời gian với máy chủ

- Client gọi `api/Timer/Sync` tới ACS ở hai thời điểm: ngay sau khi đăng nhập mới thành công, và đầu bước nạp dữ liệu phiên của lối 1.
- Phản hồi gồm: múi giờ, ngày hiện tại, giờ địa phương mã hóa `yyyyMMddHHmmss`, giờ quốc tế.

| So sánh | Hành động |
|---------|-----------|
| Múi giờ máy chủ khác múi giờ máy trạm | Đổi múi giờ hệ điều hành, rồi khởi động lại ứng dụng |
| Ngày máy chủ khác ngày máy trạm | Đổi ngày hệ điều hành |
| Độ lệch giữa giờ máy trạm và giờ máy chủ (hiệu hai số `yyyyMMddHHmmss`) lớn hơn ngưỡng | Đổi giờ hệ điều hành |

- Ngưỡng lấy từ cấu hình máy trạm `His.Desktop.TimeSyncConfig`, mặc định 300. Ngưỡng này so trên số mã hóa, không phải số giây (xem mục 8).
- Không nhận được phản hồi thì bỏ qua đồng bộ. Đổi giờ thất bại chỉ ghi log.

### 3.12 Tác vụ nền khởi chạy khi Shell mở

Mỗi tác vụ đọc cấu hình **một lần** khi Shell mở. Giá trị 0 hoặc rỗng nghĩa là tắt tác vụ.

| Tác vụ | Khóa cấu hình | Đơn vị chu kỳ | Hành vi | Chi tiết |
|--------|---------------|---------------|---------|----------|
| Theo dõi hết hạn token | `HIS.Desktop.TimeApplicationCheckTokenTimeout` (toàn viện) | phút | Mục 3.8 | — |
| Tự đăng xuất khi không thao tác | `HIS.Desktop.SessionTimeout` (toàn viện) | kiểm tra mỗi 60 giây, ngưỡng tính bằng phút | Mục 3.9 | — |
| Kiểm tra kết nối máy chủ | `HIS.Desktop.TimerAutoCheckConnectServer` (toàn viện) | phút | Lấy danh sách địa chỉ backend từ cấu hình máy trạm, bỏ phần cổng. Ping từng máy chủ ngay khi Shell mở và sau mỗi chu kỳ. Thanh trạng thái hiện "Kết nối server ổn định" hoặc thông báo lỗi tô đỏ. Bấm vào dòng này sẽ mở bảng trạng thái từng máy chủ | Mục này |
| Đồng bộ cache cục bộ | `CONFIG_KEY__HIS_DESKTOP_IS_USE_CACHE_LOCAL`, `..._CACHE_LOCAL_TIME_SYNC_ALL`, `..._CACHE_LOCAL_TIME_SYNC_BY_CACHE_MONITOR`, `..._TIME_CACHE_SYNC_TO_RAM` (theo người dùng) | mili giây | Chỉ chạy khi loại cache là 1 hoặc 2. Hai chu kỳ đồng bộ được chọn ngẫu nhiên trong khoảng [2/3·T, T) để các máy trạm không gọi máy chủ cùng lúc. Chu kỳ đẩy từ cache cục bộ lên bộ nhớ mặc định 180000 | [06-data-cache.md](06-data-cache.md) |
| Nạp nền danh mục sau đăng nhập | `HIS.Desktop.IsRunInBackgroundLoadDataToRamAfterLogin` (toàn viện) | chạy một lần | Nạp đối tượng bệnh nhân, loại dịch vụ, loại điều trị, phòng, người dùng | [06-data-cache.md](06-data-cache.md) |
| Ghi log hành động định kỳ | `CONFIG_KEY__HIS_DESKTOP__TIME_LOG_ACTION` (theo người dùng) | mili giây | Giá trị `"0"` tắt tác vụ. Giá trị nhỏ hơn hoặc bằng 120000 bị thay bằng mặc định 60000 | [13-operations.md](13-operations.md) |
| Đẩy log về dịch vụ giám sát | `HIS.Desktop.Plugins.Log.Timer` (toàn viện) | mili giây | Chạy công cụ log ngoài nếu có | [13-operations.md](13-operations.md) |
| Thông báo | `CONFIG_KEY__HIS_DESKTOP__AUTO_SHOW_NOTIFY` (theo người dùng) | mili giây | Chạy công cụ thông báo ngoài | [12-integrations.md](12-integrations.md) |
| Kênh đẩy tin từ máy chủ | `HIS.Desktop.PubSubServerInfo` (toàn viện) | theo sự kiện | Nhận lệnh xóa cache, khởi động lại (mục 3.10), tải log | [12-integrations.md](12-integrations.md) |

## 4. Contract dữ liệu / giao diện

### 4.1 Input đăng nhập

| Trường | Kiểu | Bắt buộc | Nguồn |
|--------|------|----------|-------|
| `LOGINNAME` | chuỗi, đã cắt khoảng trắng | Có | Người dùng nhập. Mặc định là tài khoản lần trước |
| `PASSWORD` | chuỗi, đã cắt khoảng trắng | Có | Người dùng nhập |
| `BranchId` | số nguyên, khác 0 | Có | Người dùng chọn từ danh sách chi nhánh |
| `LANGUAGE` | mã ngôn ngữ chữ thường (ví dụ `vi`, `en`) | Không, mặc định `vi` | Người dùng chọn |

Lời gọi đăng nhập tới máy chủ token còn gửi thêm nội dung tệp phiên bản ứng dụng và mã ứng dụng.

### 4.2 Dữ liệu token client sử dụng

| Trường | Ý nghĩa | Dùng ở |
|--------|---------|--------|
| `TokenCode` | Mã token gắn vào mọi request | Mục 3.7 |
| `ExpireTime` | Thời điểm hết hạn | Thanh trạng thái, mục 3.8 |
| `User.LoginName` | Tài khoản | Ghi nhớ tài khoản, authorize, log |
| `User.UserName` | Tên hiển thị | Thanh trạng thái |

Cấu trúc đầy đủ nằm trong thư viện ngoài repo (mục 8).

### 4.3 Kết quả phân quyền

Lấy bằng authorize tới ACS. Input gồm `LOGIN_NAME` và `APPLICATION_CODE`; khi tạo menu client gửi thêm `APP_VERSION`. Các trường client dùng:

| Trường | Ý nghĩa |
|--------|---------|
| `ModuleInRoles` | Danh sách module được phép, dùng để dựng menu |
| `ControlInRoles` | Danh sách control được phép, dùng để ẩn hoặc hiện nút |
| `IsFull` | Quyền đầy đủ, ví dụ quyền mở template in khi bật cấu hình tương ứng |

### 4.4 API dùng trong luồng

| URI | Backend | Kiểu gọi | Input | Output | Thời điểm |
|-----|---------|----------|-------|--------|-----------|
| `/api/AupVersion/GetApiVersion` | Dịch vụ cập nhật | Get | — | Chọn phiên bản giao thức cập nhật `v1` (mặc định) hoặc `v2` | B4 |
| `api/AcsToken/Authorize` | ACS | Get | `LOGIN_NAME`, `APPLICATION_CODE` (`APP_VERSION` khi tạo menu) | Kết quả phân quyền | Lối 1, N7 |
| `api/Timer/Sync` | ACS | Get | — | Thời gian máy chủ | Mục 3.11 |
| `/api/HisBranch/Get` | MOS | Get | `IS_ACTIVE` hoặc `IDs` | Danh sách chi nhánh | Form đăng nhập, N3 |
| `api/HisUserRoom/GetView` | MOS | Get | `LOGINNAME`, `IS_ACTIVE` | Danh sách phòng của người dùng | Form đăng nhập, N3, mục 3.5 |
| `api/HisEmployeeSchedule/CheckSchedule` | MOS | Post | — | `true`/`false`, kèm thông báo trong tham số chung | Lối 3 bước 7 |
| `api/Token/RemoveOtherSession` | MOS | Post | — | `true`/`false` | B9 |
| `api/Token/GetOtherSessionInMachine` | ACS | Get | — | Danh sách `AcsCredentialTrackingSDO` (LoginName, UserName, LoginTime, MachineName, LoginAddress; không có mã token) | Lối 3 bước 8 |
| `api/Token/RemoveOtherSessionInMachine` | ACS | Post | — | `true`/`false` | Lối 3 bước 8 |
| `api/Token/UpdateWorkPlaceList` | MOS | Post | Danh sách id phòng | Danh sách nơi làm việc (phòng, loại phòng, chi nhánh) | Mục 3.5 |
| `api/AcsUser/Get` | ACS | Get | `LOGINNAME` | Thông tin tài khoản, có mốc đổi mật khẩu | Mục 3.5 |
| `api/HisAccountBook/Cancel` | MOS | Post | — | `true`/`false` | Mục 3.10 |
| `api/SdaLicense/Get` | SDA | Get | `IS_ACTIVE` | Danh sách giấy phép tính năng | Mục 3.5 |

Đăng nhập, kiểm tra, thu hồi token và đổi mật khẩu được gọi qua thư viện quản lý token. URI của các lời gọi này không có trong repo. Danh mục API đầy đủ: [05-api-catalog-his.md](05-api-catalog-his.md), [05-api-catalog-others.md](05-api-catalog-others.md).

### 4.5 Header gửi kèm mỗi request

| Header | Giá trị | Điều kiện |
|--------|---------|-----------|
| `TokenCode` | Mã token của phiên | Khi kết nối đã có token |
| `ApplicationCode` | Mã ứng dụng | Khi có mã ứng dụng |
| `ClientIpAddress` | IP máy trạm | Khi lấy được IP |

Tên của hai header đầu chưa đọc được trực tiếp từ hằng gốc (mục 8).

### 4.6 Khóa cấu hình chi phối luồng

| Khóa | Lớp cấu hình | Giá trị | Tác dụng |
|------|--------------|---------|----------|
| `HIS.Desktop.IsUseRegistryToken` | Toàn viện | `"1"` bật | Cho phép dùng token lưu cục bộ (lối 1) |
| `HIS.Desktop.IsUsingSingleSession` | Toàn viện | `"1"` bật | Xóa các phiên khác của tài khoản sau khi nạp xong |
| `HIS.Desktop.SingleSessionPerMachine.RoleCodes` | Toàn viện | Mã vai trò ACS cách nhau bởi `;`, để trống thì tắt | Tài khoản có vai trò này chỉ có một phiên trên mỗi máy (lối 3 bước 8, TN-357). Độc lập với `IsUsingSingleSession` |
| `MOS.ACS_USER.PasswordComplexity.Require` | Toàn viện | `"1"` bật | Kiểm tra độ phức tạp mật khẩu lúc đăng nhập và lúc đổi mật khẩu |
| `MOS.ACS_USER.PasswordExpire.WarningDays` | Toàn viện | số ngày, lớn hơn 0 thì bật | Ngưỡng nhắc đổi mật khẩu |
| `HIS.Desktop.TimeApplicationCheckTokenTimeout` | Toàn viện | `"A\|B"` | Mục 3.8 |
| `HIS.Desktop.SessionTimeout` | Toàn viện | số phút | Mục 3.9 |
| `HIS.Desktop.TimerAutoCheckConnectServer` | Toàn viện | số phút | Mục 3.12 |
| `HIS.Aup.BaseUri` | Toàn viện | địa chỉ | Địa chỉ dịch vụ cập nhật. Có giá trị thì ưu tiên hơn cấu hình máy trạm |
| `CONFIG_KEY__HIS_DESKTOP__AUTO_TOKEN_LOGOUT_WHILE_CLOSE_APPLICATION` | Theo người dùng | `1` bật | Thu hồi token khi đóng cửa sổ chính |
| `CONFIG_KEY__HIS_DESKTOP_IS_USE_CACHE_LOCAL` | Theo người dùng | 0, 1, 2 | Loại cache cục bộ |
| `His.Desktop.TimeSyncConfig` | Máy trạm | số, mặc định 300 | Ngưỡng lệch giờ |
| `HIS.Config.BranchCodeDefault` | Máy trạm | mã chi nhánh | Chi nhánh mặc định trên form đăng nhập |

## 5. Quy tắc và bất biến

1. **Đăng ký bộ xử lý mất phiên trước khi nạp dữ liệu phiên.** Nhờ vậy, phản hồi "chưa xác thực" trong lúc nạp sẽ đưa người dùng về đăng nhập, thay vì vào Shell với cache rỗng.
2. **Gắn token cho mọi kết nối trước khi gọi đồng bộ thời gian.** Nếu không, lời gọi đồng bộ luôn nhận "chưa xác thực".
3. **Token lưu cục bộ chỉ được dùng sau khi ACS xác nhận qua authorize.** Bị từ chối thì phải thu hồi, xóa bản lưu và yêu cầu đăng nhập.
4. **Phản hồi "chưa xác thực" ở bất kỳ request nào đều kết thúc phiên trên toàn ứng dụng.** Client không thử lại và không gia hạn token.
5. **Mọi lần kết thúc phiên đều bỏ toàn bộ trạng thái trong bộ nhớ.** Phiên mới luôn bắt đầu từ trạng thái sạch, không dùng lại menu, cache hay phòng của phiên cũ.
6. **Đóng cửa sổ chính chỉ thu hồi token khi cấu hình theo người dùng cho phép.** Nếu không thu hồi mà `HIS.Desktop.IsUseRegistryToken` = `"1"`, lần mở ứng dụng sau sẽ vào thẳng bằng token cũ, không cần nhập mật khẩu, miễn token còn hiệu lực phía backend.
7. **Form đăng nhập bắt buộc có tài khoản, mật khẩu và chi nhánh.** Client kiểm tra theo đúng thứ tự đó.
8. **Mật khẩu đạt độ phức tạp** khi có ít nhất 8 ký tự, gồm chữ thường, chữ hoa, chữ số và ký tự không phải chữ hoặc số. Nếu bước kiểm tra gặp lỗi, client không chặn người dùng.
9. **Người dùng không vượt qua kiểm tra lịch làm việc thì không vào được Shell.** Token vừa cấp bị thu hồi ngay.
10. **Người dùng có mật khẩu đến hạn đổi thì phải đổi hoặc thoát.** Màn đổi mật khẩu bắt buộc không cho đóng khi chưa đổi xong.
11. **Kiểm tra hạn mật khẩu chạy trước bước chọn phòng.**
12. **Chọn phòng:** có đúng một phòng thì tự chọn; nhiều phòng thì người dùng chọn; không có phòng thì báo lỗi và không gắn phòng vào phiên.
13. **Ngưỡng và chu kỳ của các tác vụ nền chỉ đọc một lần khi Shell mở.** Đổi cấu hình chỉ có hiệu lực ở phiên sau.
14. **Cấu hình toàn viện được nạp hai lần:** lần đầu trước đăng nhập (chưa có token), lần sau trong bước nạp dữ liệu phiên.

## 6. Hiện thực hiện tại (C#)

### 6.1 Khởi động (mục 3.1, 3.2)

| Bước | Vị trí |
|------|--------|
| B1 điểm vào, dừng tiến trình phụ | `HIS/HIS.Desktop/Program.cs:137`, `HIS/HIS.Desktop/Program.cs:151`, `HIS/HIS.Desktop/CloseAllApp.cs:39` |
| B2 ngôn ngữ, cỡ chữ, IP | `HIS/HIS.Desktop/Program.cs:152`, `HIS/HIS.Desktop/Program.cs:155`, `HIS/HIS.Desktop/Program.cs:159`, `HIS/HIS.Desktop/Program.cs:160` |
| B2 lỗi khởi động chỉ ghi log | `HIS/HIS.Desktop/Program.cs:203` |
| B3 mở màn nạp trước đăng nhập | `HIS/HIS.Desktop/Program.cs:161`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:98`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:180` |
| B3 đọc cấu hình máy trạm | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:864`, `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:30`, `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:33` |
| B3 nạp song song cấu hình SDA, HIS | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:865`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:881`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:894` |
| Nhãn giai đoạn, thanh tiến độ | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:216`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:862`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1166` |
| B4 tự cập nhật | `HIS/HIS.Desktop/Program.cs:164`, `HIS/HIS.Desktop/Program.cs:167`, `HIS/HIS.Desktop/Program.cs:180`, `HIS/HIS.Desktop/Program.cs:213`, `HIS/HIS.Desktop/Program.cs:52` |
| B5 cờ chưa có phiên, mở form đăng nhập | `HIS/HIS.Desktop/Program.cs:191`, `HIS/HIS.Desktop/Program.cs:200`, `HIS/HIS.Desktop/Modules/Main/MyApplicationContext.cs:43` |
| B7 đăng ký bộ xử lý mất phiên | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:187`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:587` |
| B9 xóa phiên khác | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:592`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:673`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:679`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:686` |
| B10 mở Shell | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:196`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:595` |

### 6.2 Đăng nhập (mục 3.3)

| Hành vi | Vị trí |
|---------|--------|
| Cờ dùng token lưu cục bộ | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:172`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:175`, `HIS/HIS.Desktop/HisConfigKeys.cs:41` |
| Đọc token đã lưu, rẽ nhánh lối 1/2 | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:179`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:180` |
| Authorize kiểm tra token đã lưu, lý do | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:238`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:251`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:258` |
| Lối 1 nạp dữ liệu | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:190` |
| Lối 2 thu hồi token cũ | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:208`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:215`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:224` |
| Khởi tạo form, chi nhánh, tài khoản mặc định | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:375`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:467`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:474`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:491`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:457`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:287` |
| Lọc chi nhánh theo phòng của tài khoản | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:402`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:414`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:433` |
| Kiểm tra input, gọi đăng nhập | `Common/Inventec.UC/Inventec.UC.Login/Design/Template3/Template3Plus_ButtonsEvent.cs:39`, `Common/Inventec.UC/Inventec.UC.Login/Design/Template3/Template3Plus_ButtonsEvent.cs:50`, `Common/Inventec.UC/Inventec.UC.Login/Design/Template3/Template3Plus_ButtonsEvent.cs:70` |
| Gửi phiên bản ứng dụng, gắn token SDA/MOS | `Common/Inventec.UC/Inventec.UC.Login/Base/TokenManager.cs:66`, `Common/Inventec.UC/Inventec.UC.Login/Base/TokenManager.cs:72`, `Common/Inventec.UC/Inventec.UC.Login/Base/TokenManager.cs:75` |
| Độ phức tạp mật khẩu | `Common/Inventec.UC/Inventec.UC.Login/Design/Template3/Template3Plus_ButtonsEvent.cs:76`, `Common/Inventec.UC/Inventec.UC.Login/Design/Template3/Template3Plus_ButtonsEvent.cs:178`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:616` |
| Lỗi đăng nhập | `Common/Inventec.UC/Inventec.UC.Login/Design/Template3/Template3Plus_ButtonsEvent.cs:97`, `Common/Inventec.UC/Inventec.UC.Login/Design/Template3/Template3Plus_ButtonsEvent.cs:103`, `Common/Inventec.UC/Inventec.UC.Login/Design/Template3/Template3Plus_ButtonsEvent.cs:120` |
| Nút Thoát, nút Cấu hình | `Common/Inventec.UC/Inventec.UC.Login/Design/Template3/Template3Plus_ButtonsEvent.cs:130`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:841` |
| Input đăng nhập, ngôn ngữ mặc định | `Common/Inventec.UC/Inventec.UC.Login/UCD/LoginSuccessUCD.cs:29`, `Common/Inventec.UC/Inventec.UC.Login/Design/Template3/Template3Plus_ButtonsEvent.cs:41` |
| Sau đăng nhập: đồng bộ giờ, ngôn ngữ | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:557`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:558`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:560` |
| Gắn token, kiểm tra lịch làm việc | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:567`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:569`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:576` |
| Giới hạn một phiên trên một máy (TN-357) | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:580`, `HIS/HIS.Desktop/Modules/Login/frmLogin__SingleSessionPerMachine.cs`; ACS `ACS.MANAGER/Token/TokenManager.cs` (`GetOtherSessionInMachine`, `RemoveOtherSessionInMachine`) |
| Ẩn form, nạp dữ liệu lối 3 | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:583`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:589` |

### 6.3 Nạp dữ liệu phiên (mục 3.4)

| Bước | Lối 1 (`DoWork`) | Lối 3 (`DoWorkLoginSuccess`) |
|------|------------------|------------------------------|
| Điểm vào | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1020` | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:907` |
| N1 ngôn ngữ | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:836` | — |
| N2 gắn token rồi đồng bộ giờ | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:840`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:842` | — |
| N3 chi nhánh | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:611` | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:918` |
| N4 ghi nhớ tài khoản | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:845`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:847` | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:915`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:929` |
| N5 cấu hình theo người dùng | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1029`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:643` | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:930` |
| N6 chuẩn bị phiên | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1031`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:703`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:711`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:738`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:750` | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:939`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:770` |
| N7 cache, danh mục, authorize | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1034` | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:935` |
| N7 authorize, `ACS401` | `HIS/HIS.Desktop/Base/Menu.cs:60`, `HIS/HIS.Desktop/Base/Menu.cs:81`, `HIS/HIS.Desktop/Base/Menu.cs:82` | như cột trái |
| N8 tham số, module, mẫu in | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:976`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1092` | như cột trái |

### 6.4 Shell và chọn phòng (mục 3.5)

| Hành vi | Vị trí |
|---------|--------|
| Khởi tạo song song khi dựng Shell | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:115`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1129` |
| Thanh trạng thái, hạn phiên | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1368`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1386` |
| Trình tự khi Shell hiển thị | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:182`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:196`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:210`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:211` |
| Giấy phép tính năng | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:226`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:243` |
| Hạn mật khẩu | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1861`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1866`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1883`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1914`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1931`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1933` |
| Màn đổi mật khẩu bắt buộc | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1946`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1960`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1983`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1988` |
| Chọn phòng | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:668`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:678`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:680`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:686`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:692`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:697` |
| Gắn phòng vào phiên | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:707`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:717`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:731` |

### 6.5 Token, mất phiên, hết hạn, không thao tác (mục 3.7–3.9)

| Hành vi | Vị trí |
|---------|--------|
| Gán token cho mọi kết nối | `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:27` |
| Thêm header token, mã ứng dụng, IP | `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1073`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1077`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:44`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1137` |
| Đối chiếu tên header `TokenCode` | `Common/Inventec.Common/Inventec.Common.WSPubSub/PubSubClient.cs:122`, `HIS/Plugins/HIS.Desktop.Plugins.Library.MedicalExpenseGuarantee/Base/ApiConsumer.cs:75` |
| Xử lý 401 | `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:44`, `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:165` |
| Bộ xử lý mất phiên toàn cục | `HIS/HIS.Desktop.Control.Session/SessionManager.cs:38`, `HIS/HIS.Desktop.Control.Session/SessionManager.cs:67` |
| Hàm xử lý mất token chỉ ghi log | `HIS/HIS.Desktop.Control.Session/SessionManager.cs:52` |
| Theo dõi hết hạn token | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckTokenTimeout.cs:45`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckTokenTimeout.cs:53`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckTokenTimeout.cs:64`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckTokenTimeout.cs:68`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckTokenTimeout.cs:88`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckTokenTimeout.cs:93`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckTokenTimeout.cs:108`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckTokenTimeout.cs:114` |
| Tự đăng xuất khi không thao tác | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckSessionTimeout.cs:55`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckSessionTimeout.cs:79`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckSessionTimeout.cs:105`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckSessionTimeout.cs:117`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckSessionTimeout.cs:136`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckSessionTimeout.cs:145` |
| Gia hạn token (không có nơi gọi) | `Common/Inventec.Desktop/Inventec.Desktop.Common.Token/TokenManager.cs:117`, `HIS/HIS.Desktop.Common/BusinessBase.cs:85`, `HIS/HIS.Desktop.Common/BusinessBase.cs:91` |

### 6.6 Kết thúc phiên (mục 3.10)

| Tác nhân | Vị trí |
|----------|--------|
| Nút đăng xuất | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1728`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1736`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1748` |
| Đóng cửa sổ chính | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:426`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:451`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:459`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:485`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:914` |
| Đăng xuất và khởi động lại dùng chung | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:877`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:882`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:885`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:890` |
| Sau đổi mật khẩu | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:935` |
| Thoát khi từ chối đổi mật khẩu | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2001`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2012` |
| Lệnh từ kênh đẩy tin | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:147`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:167`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:173` |
| Thoát khi đóng form đăng nhập ở trạng thái mất phiên | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:92`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:98` |
| Thu hồi token qua thư viện | `Common/Inventec.Desktop/Inventec.Desktop.Common.Token/TokenManager.cs:99` |

### 6.7 Đồng bộ thời gian và tác vụ nền (mục 3.11, 3.12)

| Hành vi | Vị trí |
|---------|--------|
| Gọi đồng bộ | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:700`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:594`, `HIS/HIS.Desktop.ApiConsumer/AcsRequestUriStore.cs:31` |
| Ngưỡng, so sánh | `HIS/HIS.Desktop/Base/SystemTimeManager.cs:41`, `HIS/HIS.Desktop/Base/SystemTimeManager.cs:56`, `HIS/HIS.Desktop/Base/SystemTimeManager.cs:77`, `HIS/HIS.Desktop/Base/SystemTimeManager.cs:82`, `HIS/HIS.Desktop/Base/SystemTimeManager.cs:88` |
| Đổi múi giờ, ngày, giờ hệ điều hành | `HIS/HIS.Desktop/Base/SystemTimeManager.cs:126`, `HIS/HIS.Desktop/Base/SystemTimeManager.cs:156`, `HIS/HIS.Desktop/Base/SystemTimeManager.cs:180` |
| Danh sách tác vụ nền | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:197`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:207` |
| Kiểm tra kết nối | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:48`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:65`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:99`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:132`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:146`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:180`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:220`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:301` |
| Bảng trạng thái máy chủ | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2926`, `HIS/HIS.Desktop/Modules/CheckServerConnect/frmCheckServerConnect.cs:52`, `HIS/HIS.Desktop/Modules/CheckServerConnect/frmCheckServerConnect.cs:130` |
| Đồng bộ cache cục bộ | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:36`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:38`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:52`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:63`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:72` |
| Nạp nền sau đăng nhập | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:46`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:50` |
| Log hành động, log dịch vụ, thông báo, đẩy tin | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__LogAction.cs:34`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__LogAction.cs:37`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__LogAction.cs:45`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:310`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus_Notify.cs:63`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:65` |

### 6.8 Khóa cấu hình và URI

| Nhóm | Vị trí |
|------|--------|
| Khóa cấu hình toàn viện | `HIS/HIS.Desktop/HisConfigKeys.cs:24`, `HIS/HIS.Desktop/HisConfigKeys.cs:36`, `HIS/HIS.Desktop/HisConfigKeys.cs:37`, `HIS/HIS.Desktop/HisConfigKeys.cs:41`, `HIS/HIS.Desktop/HisConfigKeys.cs:42`, `HIS/HIS.Desktop/HisConfigKeys.cs:43`, `HIS/HIS.Desktop/HisConfigKeys.cs:44`, `HIS/HIS.Desktop/HisConfigKeys.cs:46`, `HIS/HIS.Desktop/HisConfigKeys.cs:48`, `HIS/HIS.Desktop/HisConfigKeys.cs:50` |
| Khóa cấu hình theo người dùng | `HIS/HIS.Desktop/AppConfigKeys.cs:24`, `HIS/HIS.Desktop/AppConfigKeys.cs:27`, `HIS/HIS.Desktop/AppConfigKeys.cs:30`, `HIS/HIS.Desktop/AppConfigKeys.cs:33`, `HIS/HIS.Desktop/AppConfigKeys.cs:36`, `HIS/HIS.Desktop/AppConfigKeys.cs:39`, `HIS/HIS.Desktop/AppConfigKeys.cs:54` |
| URI | `HIS/HIS.Desktop.ApiConsumer/AcsRequestUriStore.cs:30`, `HIS/HIS.Desktop.ApiConsumer/AcsRequestUriStore.cs:31`, `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:55`, `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:225`, `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:745` |
| URI viết trực tiếp, không qua kho URI | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:569`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:686`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:919`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:243`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1883`, `HIS/HIS.Desktop/Program.cs:213` |

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

| Điểm gắn | Hiện thực | Lưu ý khi chuyển đổi |
|----------|-----------|----------------------|
| Thư viện token đóng | `Inventec.Token.ClientSystem.ClientTokenManager`, `Inventec.Token.Core.TokenData`, `HeaderConstants` nằm trong repo `lib/`, không có trong workspace | Bản viết lại phải tự hiện thực đăng nhập, kiểm tra, thu hồi, lưu token. Cần lấy URI và payload từ đội backend |
| Lưu token và ngôn ngữ trên máy trạm | Windows registry: `UseRegistry(true)` (`HIS/HIS.Desktop/Modules/Login/frmLogin.cs:175`), khóa ngôn ngữ (`HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:836`) | Chọn kho bí mật của nền tảng mới. Token là bí mật, không lưu dạng rõ |
| "Khởi động lại về đăng nhập" | Chạy lại tệp thực thi rồi kill tiến trình hiện tại (`HIS/HIS.Desktop.Control.Session/SessionManager.cs:78`, `HIS/HIS.Desktop.Control.Session/SessionManager.cs:85`) | Có thể thay bằng việc reset trạng thái trong tiến trình. Phải giữ bất biến 5: không sót trạng thái phiên cũ |
| Lồng form theo kiểu modal | Form đăng nhập bị ẩn, Shell chạy modal bên trong handler đăng nhập (`HIS/HIS.Desktop/Modules/Login/frmLogin.cs:583`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:596`). Ứng dụng thoát khi form đăng nhập đóng với cờ mất phiên (`HIS/HIS.Desktop/Modules/Login/frmLogin.cs:98`) | Không cần giữ. Dùng điều hướng màn hình thông thường |
| Đổi giờ hệ điều hành | Gọi `cmd` với quyền quản trị để chạy `tzutil`, `date`, `time` (`HIS/HIS.Desktop/Base/SystemTimeManager.cs:135`, `HIS/HIS.Desktop/Base/SystemTimeManager.cs:168`, `HIS/HIS.Desktop/Base/SystemTimeManager.cs:192`) | Hành vi can thiệp hệ điều hành. Bản viết lại cần quyết định giữ lại, chỉ cảnh báo, hay chuyển sang dùng giờ máy chủ cho dữ liệu nghiệp vụ |
| Đo thời gian không thao tác | Win32 `GetLastInputInfo` (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckSessionTimeout.cs:48`) | Cần API tương đương trên nền tảng mới. Hành vi hiện tại đo trên toàn máy |
| Bộ đếm định kỳ | `System.Windows.Forms.Timer` chạy trên luồng giao diện | Hộp thoại trong tick có thể chặn tick kế tiếp. Có cờ chặn tick lặp (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckSessionTimeout.cs:36`) |
| Kiểm tra kết nối | ICMP ping tới host (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:231`). Danh sách lấy từ `ConfigSystem.xml` và `HIS.exe.config` | Ping không chứng minh dịch vụ HTTP còn sống. Có thể thay bằng health check |
| Chạy song song có chờ | `ThreadCustomManager.MultipleThreadWithJoin` (`HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:868`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:950`) | Thay bằng cơ chế song song có chờ của nền tảng mới |
| Bỏ qua kiểm tra chứng chỉ HTTPS | `ServerCertificateValidationCallback` luôn trả `true` (`Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1118`) | Rủi ro bảo mật. Bản viết lại không nên giữ |
| Token truyền qua dòng lệnh cho tiến trình phụ | Đồng bộ cache cục bộ (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:133`) | Dòng lệnh có thể bị tiến trình khác đọc. Cân nhắc kênh truyền an toàn hơn |
| Mật khẩu trong gói dữ liệu gửi cho host | `LoginSuccessUCD.PASSWORD` (`Common/Inventec.UC/Inventec.UC.Login/UCD/LoginSuccessUCD.cs:30`) | Host chỉ cần tài khoản, chi nhánh, ngôn ngữ. Không cần truyền mật khẩu ra ngoài thành phần đăng nhập |

## 8. Câu hỏi mở / suy luận chưa xác minh

1. **Tên header token.** Hằng `HeaderConstants.TOKEN_PARAM` và `APPLICATION_CODE_PARAM` nằm trong `Inventec.Token.Core` (repo `lib/`, không có trong workspace). Tên `TokenCode` khớp với `CLAUDE.md` mục 4 và với hai chỗ code gửi header bằng chuỗi trực tiếp (mục 6.5). Tên `ApplicationCode` chỉ khớp với một bản sao hằng trong plugin (`HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/PACS/ApiConsumerRaw.cs:83`). [Suy luận] Hai tên này đúng với thư viện gốc.
2. **Gia hạn token không được nối vào luồng.** `TokenManager.Renew` và `BusinessBase.TokenCheck` có tồn tại, nhưng không có nơi nào gọi `TokenCheck`, và cũng không có nơi gọi `TokenManager.SetDelegate`. Vì vậy nếu có gia hạn thì token mới cũng không được gán lại cho các kết nối. Điều kiện ở `HIS/HIS.Desktop.Common/BusinessBase.cs:91` (`ExpireTime <= Now - 1 phút`) chỉ đúng khi token đã hết hạn quá một phút. Quy tắc code (`.claude/rules/coding_rules.md` mục 11) ghi "token tự động renew khi còn < 1 phút", mâu thuẫn với code. [Suy luận] Phiên chỉ sống đến `ExpireTime`. Cần xác nhận ý định gốc.
3. **So sánh thời gian trên số mã hóa.** Theo dõi hết hạn token (mã `yyyyMMddHHmm`) và đồng bộ giờ (mã `yyyyMMddHHmmss`) đều lấy hiệu của hai số mã hóa. Ví dụ, 10:59 và 11:00 cách nhau 1 phút nhưng hiệu là 41. [Suy luận] Ngưỡng mặc định 300 ở đồng bộ giờ tương đương khoảng 3 phút khi hai mốc cùng giờ. Ngưỡng B ở theo dõi hết hạn chỉ đúng với nghĩa "phút" khi hai mốc cùng giờ. Bản viết lại nên so sánh trên kiểu thời gian thật, nhưng cần xác nhận ngưỡng mong muốn.
4. **Lưu token cục bộ.** Thông tin token được lưu ở registry chỉ suy ra từ `UseRegistry(true)` và comment ở `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:210`. `ClientTokenManager` là thư viện build sẵn. [Suy luận] `Logout` có xóa bản lưu cục bộ.
5. **Máy chủ token là ACS.** [Suy luận] Dựa trên khóa `Inventec.Token.ClientSystem.Acs.Base.Uri` trong `HIS.exe.config` (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:180`). URI đăng nhập, thu hồi, đổi mật khẩu không có trong repo.
6. **Nhánh "dùng lại dữ liệu" trong lối 3 gần như không bao giờ chạy.** Mọi lần kết thúc phiên đều khởi động lại tiến trình, nên khi đăng nhập danh sách module luôn rỗng và cờ "đổi chi nhánh" luôn bật (`HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:924`). [Suy luận] Các nhánh `isChangeLoginname` và "đổi ngôn ngữ" trong `ChoiceRoomForSessionLogin` là mã còn lại từ thiết kế cũ. Ngoài ra `TranslateDataWorker.Language` bị gán `null` ngay trước khi kiểm tra (`HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:725`), nên khối nạp bản dịch ở dòng 726–734 không bao giờ chạy.
7. **Thứ tự gắn token trước đồng bộ giờ ở lối 3.** Ở `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:557`, đồng bộ giờ chạy trước `SetConsunmer` ở dòng 567. Kết nối ACS đã có token trước đó chỉ vì hàm đọc cấu hình độ phức tạp mật khẩu (dòng 623) gọi `SetConsunmer`. Hàm này chỉ được gọi khi thành phần đăng nhập kiểm tra độ phức tạp. Bộ xử lý mất phiên toàn cục chỉ được đăng ký ở dòng 587, và khi chưa đăng ký thì lớp truy cập backend chỉ ghi lỗi vào tham số chung (`Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:169`). [Suy luận] Nếu đường kiểm tra độ phức tạp thay đổi, đồng bộ giờ ở lối 3 sẽ âm thầm nhận 401 và bỏ qua, không báo lỗi. Cần kiểm thử.
8. **Hộp thoại hết hạn token tự đóng.** Code tạo một form chủ rỗng rồi đóng nó sau 10 giây (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckTokenTimeout.cs:104`). [Suy luận] Hộp thoại hỏi thoát sẽ tự đóng sau 10 giây và được coi như chọn "Không". Chưa kiểm thử.
9. **Kết quả authorize rỗng nhưng không có `ACS401`.** Client vẫn mở Shell. [Suy luận] Khi đó menu không có module. Chưa thấy thông báo riêng cho trường hợp này.
10. **Cấu trúc đầy đủ** của `TokenData`, `AcsAuthorizeSDO`, `TimerSDO`, `WorkPlaceSDO` nằm trong `lib/`. Mục 4 chỉ liệt kê các trường client đang dùng.
