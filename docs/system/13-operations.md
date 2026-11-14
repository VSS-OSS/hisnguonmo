# Luồng vận hành

> Phạm vi: build và đóng gói, bố cục thư mục cài đặt máy trạm, tự cập nhật phiên bản, khởi động lại ứng dụng, log cục bộ, nhật ký hành động và sự kiện, giám sát kết nối và người dùng, kênh lệnh vận hành từ xa, hỗ trợ từ xa, xử lý sự cố, phân phối bản phát hành, sao lưu và hoàn tác, gỡ cài đặt · Nguồn chính: `README.md`, `HIS/HIS.Desktop/Program.cs`, `HIS/HIS.Desktop/Modules/WaitingForm/`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__*.cs`, `HIS/HIS.Desktop/App.config`, `Common/Inventec.Aup.Client/`, `Common/Inventec.Common/Inventec.Common.Logging/`, `HIS/HIS.Desktop.Utility/RemoteSupport/`, `HIS/Plugins/HIS.Desktop.Plugins.UploadFileAUP/` · Mức xác minh: Một phần (mã của hai tiến trình cập nhật ngoài, tiến trình đẩy log, thư viện nhật ký sự kiện và bộ cài không có trong repo; các điểm phụ thuộc chúng gắn `[Suy luận]`)

## 1. Mục đích và phạm vi

Tài liệu mô tả những gì một bản client phải làm để được build, cài, cập nhật, theo dõi và hỗ trợ khi chạy ở bệnh viện. Người đọc là nhóm viết lại client bằng ngôn ngữ khác và người vận hành cần biết client đang làm gì.

Phạm vi "luồng vận hành" đã được chủ dự án xác nhận (28/10/2026): build và đóng gói, cài đặt máy trạm, tự cập nhật, cấu hình máy trạm, log và audit, giám sát, hỗ trợ từ xa, xử lý sự cố, cộng thêm phân phối bản phát hành (3.15), sao lưu và hoàn tác (3.16), gỡ cài đặt (3.17).

Không thuộc phạm vi:

- Ý nghĩa và thứ tự ưu tiên của từng lớp cấu hình, bảng khóa tệp tham số chạy: [07-configuration.md](07-configuration.md). Tài liệu này chỉ dùng thuật ngữ L1…L8 của file đó.
- Khởi động, đăng nhập, kết thúc phiên, tác vụ nền: [02-bootstrap-login-session.md](02-bootstrap-login-session.md).
- Xử lý lỗi gọi backend, mất phiên: [04-backend-communication.md](04-backend-communication.md).
- Cache dữ liệu: [06-data-cache.md](06-data-cache.md). Pipeline in: [08-print-pipeline.md](08-print-pipeline.md).
- Các tiến trình phụ đi kèm (dịch vụ liên tiến trình, ký số, thông báo) và giao thức với hệ thống ngoài: [12-integrations.md](12-integrations.md).

## 2. Khái niệm

| Thuật ngữ | Nghĩa trong tài liệu |
|-----------|----------------------|
| Dịch vụ cập nhật (AUP) | Backend so sánh bản cài trên máy trạm với bản phát hành, trả về gói cần tải và danh sách file cần xóa. Địa chỉ lấy từ L5 `HIS.Aup.BaseUri`, nếu rỗng thì lấy từ L2 `Aup.uri.base`. |
| Giao thức cập nhật v1 / v2 | Hai cách làm việc với dịch vụ cập nhật. v1: client tự hỏi dịch vụ rồi giao kết quả cho tiến trình cập nhật ngoài v1. v2: client chỉ khởi chạy tiến trình cập nhật ngoài v2 với tham số, tiến trình đó tự làm phần còn lại. |
| Tiến trình cập nhật ngoài | Chương trình riêng nằm trong thư mục cài, nhận tham số dòng lệnh, tải và thay file khi ứng dụng đã thoát. Mã nguồn không có trong repo. |
| Hai tầng cập nhật | Tầng 1 cập nhật chính bộ cập nhật (thư mục `Integrate/Aup`), tầng 2 cập nhật ứng dụng (thư mục cài). Mỗi tầng có tệp phiên bản và tệp checksum riêng. |
| Tệp phiên bản | `readme.txt` trong thư mục cài. Nội dung tệp chính là chuỗi phiên bản hiển thị và gửi đi. |
| Tệp checksum | `versionlog.txt` (tầng ứng dụng) và `Integrate/Aup/versionAUPlog.txt` (tầng bộ cập nhật). Mỗi dòng là một file và mã băm MD5. |
| Kênh log | Một luồng ghi log có tên. Có năm tên kênh trong thư viện log; chỉ hai kênh có đích ghi trong cấu hình phát hành (mục 3.6). |
| Nhật ký hành động | Dòng log 8 trường ghi việc mở/đóng module, đăng xuất, thoát, thời gian nạp. Ghi cục bộ. |
| Nhật ký sự kiện | Bản ghi nghiệp vụ gửi về backend (đăng nhập, đổi mật khẩu, thao tác dữ liệu), xem lại được trong module "Lịch sử sử dụng". |
| Kênh lệnh vận hành | Kênh đẩy tin mà quản trị dùng để ra lệnh cho mọi máy trạm: xóa cache, khởi động lại, tải log lên. |
| Tiến trình đẩy log | Chương trình riêng được client khởi chạy định kỳ để gửi log cục bộ về dịch vụ giám sát. Mã nguồn không có trong repo. |
| Bản phát hành | Tập file build mà người phát hành tải lên dịch vụ cập nhật theo mã ứng dụng; máy trạm nhận qua luồng tự cập nhật. |
| Dấu vết máy trạm | Những gì client để lại ngoài thư mục cài (khóa sổ đăng ký, thư mục dữ liệu dùng chung, dịch vụ hệ thống). Phải dọn khi gỡ cài đặt. |
| Yêu cầu hỗ trợ | Phiếu người dùng gửi kèm ảnh chụp màn hình, log, mã phiên điều khiển từ xa; đi tới bộ phận hỗ trợ nội bộ hoặc hệ thống CRM của nhà cung cấp. |

## 3. Đặc tả hành vi

### 3.1 Build và đóng gói

1. Ba kho mã phải nằm cùng cấp: mã chính, thư viện dựng sẵn (`lib`), thư viện dùng chung (`common`). Một phần thư viện dựng sẵn được tải riêng dưới dạng gói nén từ `<địa chỉ lưu trữ nội bộ>` và giải nén vào `lib` (E1).
2. Build bằng công cụ build của nền tảng trên dự án shell, cấu hình Release, nền tảng AnyCPU (E1).
3. Để chạy thử cần thêm một gói thành phần dựng sẵn tải riêng từ `<địa chỉ lưu trữ nội bộ>` (E1). Repo không có kịch bản đóng gói bộ cài [Suy luận: bộ cài được tạo ngoài repo, xem mục 8].
4. Tên tệp chương trình là `HIS`, nên tệp tham số chạy L2 sau khi build mang tên `HIS.exe.config` (E2).

### 3.2 Bố cục thư mục trên máy trạm

Những đường dẫn tương đối mà client đọc hoặc ghi khi vận hành (E3–E8):

| Đường dẫn trong thư mục cài | Vai trò |
|-----------------------------|---------|
| `readme.txt`, `versionlog.txt` | Tệp phiên bản và tệp checksum tầng ứng dụng |
| `readmebk.txt`, `AutoUpdater.config` | Tệp phụ của bộ cập nhật; bị xóa khi người dùng chọn nâng cấp thủ công |
| `Integrate/Aup/` | Tiến trình cập nhật ngoài v1 và v2 cho ứng dụng; chứa `versionAUPlog.txt` nếu tầng bộ cập nhật đã được quản lý |
| `Integrate/UpdateAup/` | Tiến trình cập nhật ngoài dùng để cập nhật chính thư mục `Integrate/Aup/` |
| Thư mục tiến trình đẩy log trong `Integrate/` | Tiến trình đẩy log (tên thư mục ở mục 6.2) |
| Thư mục công cụ trong `Tool/` | Phần mềm điều khiển từ xa và công cụ đặt mật khẩu cho nó (tên thư mục ở mục 6.2) |
| `Logs/` | Tệp log cục bộ |
| `temp/` | Tệp tạm của phiên; bị xóa khi đăng xuất hoặc thoát |
| `DB/HIS/` | Tệp cache cục bộ khi cache dùng kiểu tệp (xem 06) |
| `ConfigSystem.xml`, `HIS.exe.config` | L1 và L2 (xem 07) |

### 3.3 Tự cập nhật khi khởi động

Đây là bước B4 trong [02-bootstrap-login-session.md](02-bootstrap-login-session.md). Diễn ra sau khi nạp L1 và L5, trước khi hiện màn hình đăng nhập (E3).

1. Nếu đang chạy chế độ kiểm thử (L2 `HIS.Desktop.IsRunUnitTest` = `1`), hoặc cả L5 `HIS.Aup.BaseUri` lẫn L2 `Aup.uri.base` đều rỗng, thì bỏ qua cập nhật và ghi một dòng thông tin vào log (E3).
2. Hỏi phiên bản giao thức: gọi `GET /api/AupVersion/GetApiVersion`, chờ tối đa 6 giây. Response có dữ liệu thì dùng v2, còn lại (rỗng, lỗi, hết giờ) thì dùng v1 (E3).
3. Đọc dòng lệnh khởi chạy. Nếu có `command` = `updated` thì bỏ qua cả hai tầng; nếu `command` = `updatedAUS` thì bỏ qua tầng 1. Khi có `fileZipName` thì báo dịch vụ dọn gói nén cũ (E3).
4. Tầng 1, cập nhật bộ cập nhật:
   - v2: nếu tiến trình cập nhật v2 chưa chạy thì khởi chạy tiến trình trong `Integrate/UpdateAup/` với tham số trỏ vào `Integrate/Aup/`. Client không chờ và đi tiếp (E3).
   - v1: hiện cửa sổ chờ "Đang kiểm tra phiên bản cập nhật", gọi `UpdateSpecify` với tệp checksum tầng bộ cập nhật. Nếu cần cập nhật thì khởi chạy tiến trình cập nhật v1 trong `Integrate/UpdateAup/`, đóng các tiến trình phụ và thoát ứng dụng (E4).
5. Tầng 2, cập nhật ứng dụng: chờ các tiến trình cập nhật ngoài kết thúc, tối đa 10 giây, kiểm tra mỗi 0,5 giây; hết thời gian thì ghi cảnh báo và vẫn đi tiếp; sau đó chờ thêm 1 giây (E3).
   - v2: khởi chạy tiến trình cập nhật v2 trong `Integrate/Aup/` với tham số trỏ vào thư mục cài, rồi đi tiếp tới đăng nhập (E3).
   - v1: hiện cửa sổ chờ, gửi trạng thái bản cài lên dịch vụ (`Update`). Không có bản mới thì đóng cửa sổ và đi tiếp. Có bản mới thì khởi chạy tiến trình cập nhật v1 trong `Integrate/Aup/`, đóng các tiến trình phụ và thoát ứng dụng (E4).
6. Sau khi tiến trình cập nhật ngoài làm xong, nó khởi chạy lại ứng dụng với `command` = `updated` (hoặc `updatedAUS`), nên bước 3 chặn vòng lặp cập nhật [Suy luận: suy từ tham số `postProcess` và cách client đọc `command`].

Trạng thái bản cài gửi lên dịch vụ (v1, E5, E6):

- Mã ứng dụng, phiên bản hệ điều hành, nội dung `readme.txt`.
- Nội dung tệp checksum. Nếu tệp chưa có thì client tự tạo: liệt kê mọi file trong thư mục, bỏ thư mục `Logs` và `.svn`, tính MD5 từng file. Mục đích ghi trong mã là tránh để client tải quá nhiều file gây nghẽn băng thông.
- Danh sách file có đuôi `.dll .doc .docx .xls .xlsx .repx .exe .config`, đường dẫn tương đối, kèm kích thước và thời điểm sửa.

Dịch vụ quyết định có cập nhật hay không và trả gói nén, danh sách file cần xóa, phiên bản đích (mục 4.3).

```mermaid
sequenceDiagram
    participant App as Client
    participant Aup as Dịch vụ cập nhật
    participant Upd as Tiến trình cập nhật ngoài
    App->>Aup: GET GetApiVersion, chờ 6 giây
    Aup-->>App: có dữ liệu thì v2, còn lại v1
    alt command updated có trên dòng lệnh
        App->>Aup: CleanZipFile fileZip
        Note over App: bỏ qua cập nhật
    else v2
        App->>Upd: chạy bộ cập nhật tầng 1, không chờ
        App->>App: chờ tối đa 10 giây
        App->>Upd: chạy bộ cập nhật tầng 2, không chờ
        Note over App: đi tiếp tới đăng nhập
    else v1
        App->>Aup: UpdateSpecify rồi Update, gửi trạng thái bản cài
        Aup-->>App: IsUpdate, gói nén, file cần xóa, phiên bản
        App->>Upd: chạy với tham số, rồi thoát ứng dụng
        Upd->>App: khởi chạy lại với command updated
    end
```

### 3.4 Cập nhật thủ công

Từ nút thông tin phiên bản trên shell, người dùng mở hộp thoại hiện nội dung `readme.txt` (hoặc `readmebk.txt`) và nút nâng cấp (E7):

1. Xóa `readmebk.txt`, làm rỗng `versionlog.txt`, xóa `AutoUpdater.config`. Việc này buộc dịch vụ coi bản cài là chưa biết trạng thái [Suy luận].
2. Không có địa chỉ dịch vụ cập nhật thì báo "Không có cấu hình địa chỉ backend AUP, không thể thực hiện kiểm tra phiên bản mới" và dừng.
3. Chọn giao thức theo L5 `HIS.Desktop.AupVersion` hoặc L2 `HIS.Desktop.AupVersion` bằng `v2`, **không** hỏi `GetApiVersion` như lúc khởi động. Sau đó chạy tầng 2 như mục 3.3.

### 3.5 Khởi động lại ứng dụng

Client không có lệnh "khởi động lại" chung. Có năm nơi tự chạy lại tệp chương trình rồi kết thúc tiến trình hiện tại:

| Nguồn | Hành vi | Bằng chứng |
|-------|---------|------------|
| Sau khi cập nhật v1 | Thoát; tiến trình cập nhật ngoài chạy lại ứng dụng | E4 |
| Mất phiên (401) | Xem [04-backend-communication.md](04-backend-communication.md) mục 3.6 | E21 |
| Đăng xuất | Xóa `temp/`, đăng xuất token, chạy lại tệp chương trình, kết thúc tiến trình | E21 |
| Lệnh `RestartApp` từ kênh lệnh vận hành | Báo người dùng thoát ra vào lại, chạy lại, kết thúc tiến trình | E17 |
| Lệnh `TruncateCache` | Xóa cache, báo đăng nhập lại, đăng xuất và khởi động lại | E17 |

Trước khi cập nhật và lúc khởi động, client đóng các tiến trình phụ đi kèm (tiến trình đẩy log, dịch vụ liên tiến trình, ký số, thông báo…) để không bị khóa file (E8).

### 3.6 Log cục bộ

Thư viện log có năm kênh: hệ thống, hành động, phiên, lọc, thời gian. Cấu hình phát hành chỉ khai báo đích ghi cho hai kênh (E9):

| Kênh | Tệp | Cuộn tệp | Dùng cho |
|------|-----|----------|----------|
| Hệ thống | `Logs/LogSystem.txt` | 5 MB mỗi tệp, giữ 30 bản, UTF-8, ghi nối | Lỗi, cảnh báo, trace dữ liệu, kết quả thao tác |
| Hành động | `Logs/LogAction.txt` | Như trên | Nhật ký hành động (mục 3.7) |
| Phiên, lọc, thời gian | Không có đích | — | Kênh phiên nhận số liệu bộ nhớ định kỳ (mục 3.8) |

Định dạng dòng: `<mức> <thời điểm> [<luồng>] - <thông điệp>`, xuống dòng, rồi stack trace nếu có (E9).

Khung log được cấu hình một lần ở đầu chương trình. Mỗi kênh tự cấu hình lại nếu chưa có cấu hình (E10).

Hàm tiện ích ghi "thao tác thành công/thất bại" ghi vào kênh **hệ thống**, mức thông tin, không phải kênh hành động (E11).

### 3.7 Nhật ký hành động

Mỗi dòng có 8 trường, phân cách bằng `____` (mục 4.5). Các điểm ghi (E12):

- Mở module (dạng cửa sổ và dạng nhúng), kèm thời gian mở tính bằng giây.
- Đóng module.
- Đăng xuất và thoát ứng dụng.
- Thời gian từng bước nạp lúc khởi động. Trước khi đăng nhập, tài khoản ghi là giá trị cố định.

### 3.8 Ghi số liệu bộ nhớ định kỳ

1. Đọc L7 `CONFIG_KEY__HIS_DESKTOP__TIME_LOG_ACTION`. Giá trị `0` tắt tác vụ. Giá trị rỗng, không phải số hoặc nhỏ hơn hoặc bằng 120000 đều được thay bằng 60000 mili giây (E13).
2. Mỗi chu kỳ: giải phóng bộ nhớ, ghi một dòng số liệu RAM và tài nguyên đồ họa vào kênh **phiên**; nếu L7 `HIS.Desktop.DisposeAfterProcessAndClose` khác rỗng thì nén thêm vùng đối tượng lớn (E13, E14).
3. Kênh phiên không có đích ghi (mục 3.6), nên với cấu hình phát hành các dòng này không xuất hiện ở đâu [Suy luận].

### 3.9 Nhật ký sự kiện nghiệp vụ

1. Đăng nhập, đổi mật khẩu và các thao tác dữ liệu trong module gọi thư viện nhật ký sự kiện với: mã ứng dụng, tài khoản, thông điệp, địa chỉ máy, mã nhóm (E15).
2. Thông điệp lấy từ bảng thông điệp tiếng Việt của thư viện theo khóa. Thiếu khóa thì ghi lỗi vào log hệ thống (E15).
3. Module "Lịch sử sử dụng" đọc lại các bản ghi này từ SDA, lọc theo mã điều trị, bệnh nhân, yêu cầu dịch vụ, phiếu nhập, phiếu xuất; mặc định 100 dòng mỗi trang (E16).
4. Cách thư viện chuyển bản ghi tới backend không có trong repo [Suy luận: gửi tới SDA qua khóa L2 `His.EventLog.Sda`].

### 3.10 Giám sát

**Kiểm tra kết nối máy chủ** (E18):

1. Đọc L5 `HIS.Desktop.TimerAutoCheckConnectServer` (phút). Lớn hơn 0 thì chạy.
2. Lập danh sách máy chủ: lấy địa chỉ của MOS, SDA, SAR, MRS, ACS, FSS, LIS, SCN, MCH từ L1 và địa chỉ xác thực, lưu trữ tệp, cập nhật, nhật ký sự kiện từ L2; chỉ giữ tên máy, loại trùng.
3. Kiểm tra khả năng tới từng máy chủ ngay khi mở shell, rồi lặp theo chu kỳ. Đây là kiểm tra tầng mạng tới máy, không phải gọi API kiểm tra sức khỏe.
4. Kết quả ghi vào từng dòng: "kết nối ổn định", "kết nối không ổn định", "mất kết nối". Thanh trạng thái chuyển chữ đỏ đậm nếu có máy chủ lỗi. Bấm vào thanh trạng thái mở bảng chi tiết.

**Giám sát người dùng** (E19): module "Giám sát người dùng hệ thống" lấy danh sách phiên đăng nhập từ ACS (`api/Token/GetCredentialTracking`), tự làm mới mỗi 10 phút, giữ bản ghi mới nhất theo cặp (tài khoản, tên máy), lọc theo email, địa chỉ, tài khoản, tên máy, điện thoại, tên người dùng, phiên bản.

**Đẩy log định kỳ** (E20):

1. Đọc L5 `HIS.Desktop.Plugins.Log.Timer` (mili giây). Rỗng thì không chạy. Thiếu thư mục tiến trình đẩy log thì không chạy.
2. Mỗi chu kỳ, nếu tiến trình đẩy log chưa chạy thì khởi chạy với tham số: mã và tên khách hàng, số thứ tự sản phẩm và phần mềm (từ L5 `HIS.Desktop.VPLUS_CUSTOMER_INFO`), phiên bản, IP, tài khoản, đường dẫn thư mục `Logs`, mã cơ sở khám chữa bệnh (`00000` nếu L5 `HIS.Desktop.SyncVlog.IsUAT` = `1`).

### 3.11 Kênh lệnh vận hành từ xa

1. Đọc L5 `HIS.Desktop.PubSubServerInfo` dạng `<máy>:<cổng>:<x>`, đúng ba phần. Đăng ký kênh `HISPROCHANEL` qua giao thức gói tin không kết nối, rồi nghe trên luồng riêng (E17).
2. `TruncateCache` và `RestartApp` bị bỏ qua trên chính máy đã phát lệnh (so địa chỉ IP) (E17).
3. `TruncateCache`: xóa toàn bộ cache (tệp cache cục bộ, hoặc từng khóa nếu cache dùng máy chủ cache), hiện "Bạn cần thực hiện đăng nhập lại để tải lại dữ liệu cache", đăng xuất và khởi động lại (E17, E22).
4. `RestartApp`: báo người dùng thoát ra vào lại để cập nhật, chạy lại tệp chương trình, kết thúc tiến trình (E17).
5. `UploadLog__<ip>`: chỉ chạy khi `<ip>` là địa chỉ của máy này. Gom các tệp log hệ thống, hành động, phiên, thời gian và các mục nhật ký sự kiện của hệ điều hành có tên chương trình trong ngày hôm nay, tải lên dịch vụ lưu trữ tệp vào thư mục `LogClient__<tên máy>`, rồi xóa tệp tạm (E17).

Kênh này không có bước xác thực người phát lệnh trong mã client (E17) [Suy luận: bất kỳ ai gửi được gói tin tới máy chủ kênh đều ra lệnh được].

### 3.12 Hỗ trợ từ xa

Người dùng mở phiếu yêu cầu hỗ trợ bằng nút trên shell, phím `Ctrl+F2` hoặc `Ctrl+Shift+1` (E23).

1. Khi mở: hiện thông tin liên hệ (IP, tài khoản, điện thoại, phiên bản), lấy mã phiên của phần mềm điều khiển từ xa, khởi chạy phần mềm nếu chưa chạy. Nếu L5 `HIS.Desktop.DefaultAnydeskPassword` có giá trị thì đặt mật khẩu truy cập không giám sát cho phần mềm đó (E24).
2. Nếu thiếu L5 `HIS.Desktop.VPLUS_CUSTOMER_INFO` hoặc nhân viên đăng nhập chưa có tài khoản CRM thì đóng phiếu (E24).
3. Người dùng nhập tiêu đề (tối đa 150 ký tự), nội dung, liên hệ (tối đa 400 ký tự), chọn đính kèm: ảnh chụp màn hình, tệp `LogSystem.txt` hiện tại, tệp tự chọn (mỗi tệp tối đa 20 MB) (E24).
4. Nơi gửi:
   - Nội bộ (chỉ hiện khi L5 `MOS.HIS_SUPPORT_REQUEST.ENABLE` = `1`): tải tệp lên dịch vụ lưu trữ tệp, tạo yêu cầu qua MOS `api/HisSupportRequest/Create`, gửi tới nhân viên quản trị; thành công thì hiện mã yêu cầu (E24, E25).
   - CRM của nhà cung cấp: tải tệp lên dịch vụ lưu trữ tệp dành cho CRM, gửi tiêu đề, nội dung kèm liên kết tệp, mã khách hàng, tài khoản CRM, mã phiên điều khiển từ xa, liên hệ. Response khác rỗng nghĩa là lỗi (E24).

### 3.13 Lỗi không được bắt

Không có trình xử lý lỗi toàn cục nào đang hoạt động (E26):

- Hai dòng đăng ký trình xử lý lỗi luồng giao diện và lỗi miền ứng dụng trong hàm khởi động đều bị vô hiệu.
- Thư viện nền có cơ chế xử lý lỗi nghiêm trọng, nhưng hàm đăng ký chỉ được gọi từ một tệp không nằm trong danh sách biên dịch, và không có lớp nào hiện thực giao diện xử lý.
- Hàm khởi động có một khối bắt lỗi ghi "Application_Start error" vào log hệ thống.

Hệ quả [Suy luận]: lỗi không bắt ở luồng giao diện làm thoát vòng lặp giao diện và chỉ để lại một dòng log; lỗi ở luồng nền kết thúc tiến trình. Quy ước "mọi hàm có khối bắt lỗi" của dự án (`.claude/rules/logging_guidelines.md`) là lớp bảo vệ duy nhất.

### 3.14 Xử lý sự cố

Chỉ gồm các tình huống suy ra được từ mã.

```mermaid
flowchart TD
    S["Sự cố trên máy trạm"] --> Q1{"Thanh trạng thái máy chủ đỏ?"}
    Q1 -- "Có" --> R1["Mất kết nối: mở bảng máy chủ, xem 04 mục 3.5"]
    Q1 -- "Không" --> Q2{"Ứng dụng tự khởi động lại?"}
    Q2 -- "Có" --> R2["Hết phiên hoặc lệnh vận hành: xem 04 mục 3.6"]
    Q2 -- "Không" --> Q3{"Dữ liệu danh mục sai hoặc cũ?"}
    Q3 -- "Có" --> R3["Xóa cache rồi đăng nhập lại"]
    Q3 -- "Không" --> Q4{"Không lên bản mới?"}
    Q4 -- "Có" --> R4["Kiểm tra địa chỉ dịch vụ cập nhật, nâng cấp thủ công"]
    Q4 -- "Không" --> R5["Gửi yêu cầu hỗ trợ kèm log và ảnh chụp"]
```

| Tình huống | Dấu hiệu | Việc cần làm | Tham chiếu |
|------------|----------|--------------|------------|
| Mất kết nối máy chủ | Thanh trạng thái chữ đỏ; lời gọi báo "Không kết nối được máy chủ" | Mở bảng máy chủ để biết máy nào lỗi; kiểm tra L1 trên máy trạm | Mục 3.10; [04](04-backend-communication.md) mục 3.5; [02](02-bootstrap-login-session.md) mục 3.12 |
| Hết phiên | Hộp thoại "Phiên làm việc đã hết hiệu lực", ứng dụng tự khởi động lại | Đăng nhập lại; nếu lặp lại thì kiểm tra lệch giờ | [04](04-backend-communication.md) mục 3.6; [02](02-bootstrap-login-session.md) mục 3.10, 3.11 |
| Cache hỏng hoặc cũ | Danh mục thiếu, không khớp backend | Quản trị phát `TruncateCache`, hoặc đăng xuất (xóa `temp/`) rồi đăng nhập lại | Mục 3.11; [06](06-data-cache.md) |
| Không cập nhật được | Không thấy bản mới; log có dòng "địa chỉ uri của backend AUP không được cấu hình" | Kiểm tra L5 `HIS.Aup.BaseUri` và L2 `Aup.uri.base`; dùng nâng cấp thủ công (mục 3.4); kiểm tra tiến trình cập nhật ngoài còn treo không | Mục 3.3, 3.4 |
| Sai địa chỉ máy chủ trên máy trạm | Mọi lời gọi tới một backend lỗi | Sửa L1/L2 bằng công cụ sửa cấu hình máy trạm, khởi động lại. Chỉ một trong ba công cụ mở đúng tệp tham số chạy | [07](07-configuration.md) mục 3.6, 6.2 |
| Lỗi in | Lệnh in không ra bản, không có hộp thoại lỗi rõ | Điểm vào in quy mọi lỗi về kết quả thất bại, nên xem log hệ thống; kiểm tra ánh xạ loại in sang máy in | [08](08-print-pipeline.md) mục 5; [07](07-configuration.md) mục 7 |
| Cần chẩn đoán từ xa | Người dùng không tự mô tả được | Người dùng gửi yêu cầu hỗ trợ (`Ctrl+F2`) kèm log và ảnh chụp; hoặc quản trị phát `UploadLog__<ip>` | Mục 3.11, 3.12 |
| Ứng dụng biến mất không báo | Tiến trình kết thúc | Xem dòng cuối `Logs/LogSystem.txt` | Mục 3.13 |

### 3.15 Phân phối bộ cài và bản phát hành

**Cài lần đầu.** Repo không có kịch bản hay dự án tạo bộ cài. Tệp dự án shell có thiết lập xuất bản mặc định của công cụ build: cài từ đĩa, tắt tự cập nhật của cơ chế xuất bản, kèm gói tiên quyết là bộ chạy nền tảng bản 4.5 (E27). Không có bằng chứng bộ cài thật được tạo theo đường này [Suy luận: tự cập nhật thực tế do dịch vụ cập nhật đảm nhiệm, xem 3.3]. Bản cài trên máy trạm là một thư mục theo bố cục 3.2 [Suy luận: client chỉ dùng đường dẫn tương đối với thư mục cài, và dịch vụ cập nhật so file theo đường dẫn tương đối].

**Phát hành bản mới.** Người phát hành dùng module "tải tệp lên dịch vụ cập nhật" (E28):

1. Nhập mã ứng dụng và thư mục gốc chứa bản build. Module nhớ thư mục gốc gần nhất trong sổ đăng ký của người dùng hiện tại.
2. Chọn file hoặc thư mục trên cây thư mục. Mỗi mục được chọn thành một phần tử gồm tên gốc, đường dẫn tương đối so với thư mục gốc, và nội dung file mã hóa Base64. Thư mục không có nội dung.
3. Gửi mọi phần tử trong **một** request tới dịch vụ cập nhật (mục 4.8). Danh sách trả về khác rỗng thì báo thành công, ngược lại báo thất bại. Không chọn gì thì báo "Chưa chọn file/folder cần upload lên AUP!".
4. Máy trạm chỉ nhận bản mới ở lần khởi động sau (3.3) hoặc khi người dùng nâng cấp thủ công (3.4). Client không có cơ chế phát hành theo nhóm máy, phát hành dần hay chọn kênh phát hành [Suy luận: nếu có thì nằm ở dịch vụ cập nhật].

**Thành phần client tự cài thêm.** Khi cấu hình chọn kho cục bộ biến thể 2 ([06](06-data-cache.md)) mà máy chưa có dịch vụ cache, client tự cài dịch vụ đó với quyền quản trị, cửa sổ lệnh ẩn, từ `Integrate/Cache/Setup/Redis` (E29):

- Hệ điều hành 64-bit: chạy gói cài của hệ điều hành ở chế độ im lặng.
- Còn lại: chép bộ cài vào thư mục Tài liệu của người dùng rồi chạy tệp lệnh cài dịch vụ trong đó.
- Không có thư mục nguồn thì bỏ qua, không báo lỗi.

### 3.16 Sao lưu và hoàn tác

1. **Dữ liệu nghiệp vụ** nằm ở backend. Client không sao lưu và không có chức năng sao lưu. Sao lưu cơ sở dữ liệu backend nằm ngoài repo.
2. **Dữ liệu cục bộ** đều tạo lại được: cache tải lại từ backend ([06](06-data-cache.md)), `temp/` bị xóa mỗi lần đăng xuất, log chỉ dùng cho chẩn đoán. Khi cài lại máy trạm, thứ cần giữ là L1 và L2 ([07](07-configuration.md)) [Suy luận: đây là hai lớp cấu hình duy nhất chỉ nằm trên máy trạm và không tải từ backend].
3. **Bản cài cũ không được sao lưu trước khi cập nhật** trong phần mã có trong repo. Thư viện cập nhật có hàm hoàn tác khôi phục từ tệp `<tên>.old`, nhưng bước tạo `.old` đã bị vô hiệu: mã ghi thẳng file mới đè file cũ, kể cả tệp `.config`. Lớp duy nhất gọi hoàn tác cũng không được client dùng. Vì vậy trong phần mã có trong repo, hoàn tác không làm gì (E31). Hai tiến trình cập nhật ngoài có sao lưu hay hoàn tác không thì chưa biết (mục 8).
4. **Phát hiện cập nhật dở dang (v1).** Khi có cả `readme.txt` và `readmebk.txt` mà nội dung khác nhau, thanh trạng thái hiện phiên bản kèm "(nâng cấp lỗi)" màu đỏ. Với v2 thì bỏ qua kiểm tra này (E30) [Suy luận: bộ cập nhật v1 ghi phiên bản đích vào `readmebk.txt`; hai tệp lệch nhau nghĩa là cập nhật chưa hoàn tất].
5. **Khôi phục sau cập nhật lỗi.** Trong client chỉ có một cách là nâng cấp thủ công (3.4). Cách này xóa trạng thái cập nhật cục bộ để dịch vụ so lại toàn bộ và tải lại các file thiếu hoặc khác.

### 3.17 Gỡ cài đặt

Client không có chức năng gỡ cài đặt, và repo không có trình gỡ. Khi gỡ thủ công, phải đóng ứng dụng và các tiến trình phụ (E8), rồi dọn hết các dấu vết sau (E32):

| Dấu vết | Vị trí | Do ai tạo |
|---------|--------|-----------|
| Thư mục cài, gồm `Logs/`, `temp/`, `DB/HIS/`, `Integrate/`, `Tool/`, `ConfigSystem.xml` | Thư mục cài | Cài đặt, client, bộ cập nhật |
| Khóa `SOFTWARE\INVENTEC\<mã ứng dụng>` trong sổ đăng ký của người dùng | Từng tài khoản hệ điều hành đã chạy client | Client (giá trị cài đặt, ví dụ trạng thái mật khẩu điều khiển từ xa); module phát hành (thư mục gốc gần nhất) |
| Thư mục `Inventec_Desktop__DataCache__Inc/pxpx` | Thư mục dữ liệu ứng dụng dùng chung của máy | Bộ nạp module, khi khởi động ([03](03-plugin-lifecycle.md)) |
| Dịch vụ cache biến thể 2 và bản sao bộ cài của nó trong thư mục Tài liệu | Hệ thống và hồ sơ người dùng | Client (3.15) |
| Tệp lệnh chứa mật khẩu điều khiển từ xa ở dạng rõ | `Tool/` trong thư mục cài (3.12) | Client |
| Tệp cấu hình của phần mềm điều khiển từ xa | Thư mục dữ liệu của người dùng hoặc của máy | Phần mềm đó tạo; client chỉ đọc để lấy mã phiên |

Client chỉ đọc các khóa sổ đăng ký cấp máy (hạn mức handle đồ họa) để ghi số liệu bộ nhớ (3.8) và không ghi vào đó, nên không cần dọn.

## 4. Contract dữ liệu / giao diện

### 4.1 Dòng lệnh giữa client và tiến trình cập nhật ngoài

Dạng chung: chuỗi `|khóa|giá trị|khóa|giá trị…`. Client ghép mọi tham số dòng lệnh, tách theo `|`, đọc theo cặp (E3).

| Hướng | Khóa | Nghĩa |
|-------|------|-------|
| Client → v2 | `exePath` | Thư mục cần cập nhật (thư mục cài hoặc `Integrate/Aup`) |
| Client → v2 | `cfgServerConfigUrl` | `Upload/<tên chương trình>/AutoupdateService.xml` (tầng 2) hoặc `Upload/<tên chương trình>/Integrate/Aup/AutoupdateService.xml` (tầng 1) |
| Client → v2 | `cfgAupUri` | Địa chỉ dịch vụ cập nhật |
| Client → v2 | `preThreadName` | Tên tiến trình cần chờ thoát, từ L2 `Inventec.Desktop.Execute` |
| Client → v1 | `downloadFile`, `URL`, `destinationFolder` | Gói nén cần tải, địa chỉ dịch vụ, thư mục đích; khoảng trắng trong đường dẫn được thay bằng `##%%%%##` |
| Client → v1 | `processToEnd`, `postProcess` | Tiến trình cần kết thúc, chương trình chạy lại sau cập nhật |
| Client → v1 | `version`, `UseCompressZip` | Phiên bản đích, cờ gói nén (`1`) |
| Client → v1 | `deleteFiles` | Danh sách file cần xóa nối bằng `;`; tầng 2 nén chuỗi này, tầng 1 không nén |
| Client → v1 tầng 1 | `spacialPath` | Thư mục cần cập nhật |
| Hai chiều | `command` | `updated` (tầng 2) hoặc `updatedAUS` (tầng 1) |
| Cập nhật → client | `fileZipName` | Gói nén vừa dùng, để client báo dọn |

### 4.2 API dịch vụ cập nhật

| API | Dùng khi | Thời gian chờ |
|-----|----------|---------------|
| `GET /api/AupVersion/GetApiVersion` | Chọn v1/v2 lúc khởi động | 6 giây |
| `POST api/AupVersion/UpdateSpecify` | Tầng 1 v1 | Không truyền, dùng mặc định của bộ gọi API |
| `POST api/AupVersion/Update` | Tầng 2 v1 | 360 giây |
| `POST api/AupVersion/CleanZipFile` | Sau khi được khởi chạy lại với `fileZipName` | Không truyền, dùng mặc định của bộ gọi API |
| `api/AupVersion/CheckForUpdate`, `api/AupVersion/UpdateFixFile` | Khai báo nhưng không thấy luồng chính gọi | — |

Mọi request gắn header `aup-client-code` = mã ứng dụng (E5).

### 4.3 Trạng thái bản cài và kết quả

Gửi (E6): `AppCode`, `OSVersion`, `VersionContent` (nội dung `readme.txt`), `VersionLogContent` (nội dung tệp checksum), `FileAppInfos` (mỗi phần tử `FullName`, `Length`, `LastWriteTime`), `AppVersion`.

Nhận (E6): `IsUpdate`, `AppCode`, `ZipFileUpdate`, `ByteFileUpdate`, `FileZipName`, `FileDeletes`, `TotalFileUpdate`, `VersionServer`.

Client chỉ coi là cần cập nhật khi `IsUpdate` đúng **và** có ít nhất một trong ba: file cần xóa đang tồn tại, `FileZipName`, `ZipFileUpdate` (E4).

Tệp checksum: mỗi dòng `<đường dẫn tương đối>||<md5 hex chữ thường>`, UTF-8 (E5).

### 4.4 Dòng log hệ thống

`<MỨC> <yyyy-MM-dd HH:mm:ss,fff> [<luồng>] - <thông điệp>` rồi stack trace. Dữ liệu trace nhúng trong thông điệp dạng `___<tên biến>:<json>___` (E9, E11).

### 4.5 Dòng nhật ký hành động

`<mã ứng dụng>____<phiên bản>____<giây>____<module>____<hành động>____<tài khoản>____<IP>____<mã khách hàng>` (E12).

- `<phiên bản>`: nội dung `readme.txt` (E14).
- `<IP>`: mọi địa chỉ IPv4 của máy, nối bằng `,` (E14).
- `<mã khách hàng>`: phần đầu của L5 `HIS.Desktop.VPLUS_CUSTOMER_INFO` tách theo `;`, cần ít nhất ba phần (E14).
- `<hành động>` thấy trong mã: `OpenModule`, `CloseModule`, `LogoutApp`, `CloseApp` và tên các bước nạp lúc khởi động.

### 4.6 Kênh lệnh vận hành

| Thông điệp | Hướng | Nghĩa |
|------------|-------|-------|
| `Subscribe,HISPROCHANEL` | Client → máy chủ kênh | Đăng ký |
| `TruncateCache` | Máy chủ kênh → client | Xóa cache, đăng nhập lại |
| `RestartApp` | Máy chủ kênh → client | Khởi động lại |
| `UploadLog__<ip>` | Máy chủ kênh → client | Máy có `<ip>` tải log lên |

Định dạng gói tin và cách client nhận ra IP của máy phát lệnh: xem mục 8.

### 4.7 Tham số tiến trình đẩy log

Cùng dạng `|khóa|giá trị`: `customerCode`, `customerName`, `stt_sản_phẩm`, `stt_phần_mềm`, `Version`, `IP`, `Loginname`, `IsRunFromHis`, `PathLogsHis`, `HeinCode` (E20).

### 4.8 Tải bản phát hành lên dịch vụ cập nhật

Request `POST` tới đường dẫn tải lên của dịch vụ cập nhật, với base URL là L2 `Aup.uri.base` và timeout là L2 `Aup.timeout` tính bằng giây (E28). Đường dẫn cụ thể không có trong mã nguồn repo, chỉ có trong thư viện dựng sẵn mà module phát hành tham chiếu (mục 7) [Suy luận].

| Phần | Nội dung |
|------|----------|
| Header | `aup-client-code: <mã ứng dụng>`; không có token |
| Body | Bao tham số chung: `CommonParam` rỗng, `ApiData` = danh sách `{OriginalName, Url, Base64FileData}`; `Url` là đường dẫn tương đối so với thư mục gốc; thư mục thì không có `Base64FileData` |
| Response | Envelope kết quả ([04](04-backend-communication.md) mục 4.3) có `Data` là danh sách phần tử đã nhận; mã HTTP không thành công thì client báo lỗi |

## 5. Quy tắc và bất biến

1. Không có địa chỉ dịch vụ cập nhật thì không bao giờ chặn khởi động; chỉ ghi log rồi đi tiếp.
2. Một lần khởi chạy có `command` = `updated` không bao giờ kiểm tra cập nhật lại.
3. Tầng bộ cập nhật được xử lý trước tầng ứng dụng.
4. Client không tự tải hay thay file của chính nó; việc đó thuộc tiến trình cập nhật ngoài, sau khi client đã thoát (v1) hoặc song song (v2).
5. Dịch vụ cập nhật là nơi quyết định có cập nhật hay không; client chỉ gửi trạng thái.
6. Thư mục `Logs` không tham gia checksum, nên log không làm bản cài bị coi là thay đổi.
7. Thay đổi L1, L2 chỉ có hiệu lực ở lần khởi động sau.
8. Đăng xuất và thoát luôn xóa `temp/`.
9. Lệnh xóa cache và khởi động lại không áp dụng cho chính máy phát lệnh; lệnh tải log chỉ áp dụng cho máy có đúng IP.
10. Tệp đính kèm yêu cầu hỗ trợ không quá 20 MB mỗi tệp.
11. Không ghi mật khẩu, mã PIN, khóa, số giấy tờ hay điện thoại bệnh nhân vào log (quy ước của dự án, xem `.claude/rules/logging_guidelines.md`).
12. Bản cài là một thư mục. Ngoài thư mục đó, client chỉ để lại các dấu vết ở mục 3.17.
13. Phát hành bản mới là tải file lên dịch vụ cập nhật theo mã ứng dụng. Máy trạm chỉ nhận bản mới khi khởi động hoặc khi nâng cấp thủ công.
14. Trong phần mã có trong repo, client không sao lưu bản cũ trước khi cập nhật và không tự hoàn tác khi cập nhật lỗi.

## 6. Hiện thực hiện tại (C#)

### 6.1 Bảng bằng chứng

| Mã | Nội dung | Nguồn |
|----|----------|-------|
| E1 | Yêu cầu môi trường, ba kho, build Release AnyCPU, gói thư viện và gói chạy thử tải riêng | `README.md` mục cài đặt và Build |
| E2 | Tên tệp chương trình `HIS` | `HIS/HIS.Desktop/HIS.Desktop.csproj:11` |
| E3 | Khởi động và tự cập nhật | Đường dẫn bộ cập nhật `HIS/HIS.Desktop/Program.cs:42`, `HIS/HIS.Desktop/Program.cs:43`; `Inventec.Desktop.Execute` `HIS/HIS.Desktop/Program.cs:44`; cấu hình log `HIS/HIS.Desktop/Program.cs:146`; đóng tiến trình phụ `HIS/HIS.Desktop/Program.cs:151`; L5 `HIS.Aup.BaseUri` `HIS/HIS.Desktop/Program.cs:164`; điều kiện chạy `HIS/HIS.Desktop/Program.cs:167`; chọn v1/v2 `HIS/HIS.Desktop/Program.cs:170`, `HIS/HIS.Desktop/Program.cs:213`; hai tầng `HIS/HIS.Desktop/Program.cs:173`, `HIS/HIS.Desktop/Program.cs:175`; bỏ qua có log `HIS/HIS.Desktop/Program.cs:180`; tầng 1 v2 `HIS/HIS.Desktop/Program.cs:296`, `HIS/HIS.Desktop/Program.cs:302`, `HIS/HIS.Desktop/Program.cs:310`; tầng 1 v1 `HIS/HIS.Desktop/Program.cs:318`; chờ tiến trình `HIS/HIS.Desktop/Program.cs:334`, `HIS/HIS.Desktop/Program.cs:362`, `HIS/HIS.Desktop/Program.cs:407`, `HIS/HIS.Desktop/Program.cs:414`; tầng 2 `HIS/HIS.Desktop/Program.cs:341`, `HIS/HIS.Desktop/Program.cs:346`; tham số v2 `HIS/HIS.Desktop/Program.cs:433`, `HIS/HIS.Desktop/Program.cs:441`; đọc dòng lệnh `HIS/HIS.Desktop/Program.cs:474`, `HIS/HIS.Desktop/Program.cs:480`; dọn gói nén `HIS/HIS.Desktop/Program.cs:486` |
| E4 | Cập nhật v1 tầng 2 và tầng 1 | Gọi dịch vụ `HIS/HIS.Desktop/Modules/WaitingForm/frmUgrade.cs:82`; điều kiện `HIS/HIS.Desktop/Modules/WaitingForm/frmUgrade.cs:91`; tham số `HIS/HIS.Desktop/Modules/WaitingForm/frmUgrade.cs:96`, `HIS/HIS.Desktop/Modules/WaitingForm/frmUgrade.cs:116`; chạy bộ cập nhật `HIS/HIS.Desktop/Modules/WaitingForm/frmUgrade.cs:119`; thoát `HIS/HIS.Desktop/Modules/WaitingForm/frmUgrade.cs:137`. Tầng 1: `HIS/HIS.Desktop/Modules/WaitingForm/frmUgradeAUS.cs:41`, `HIS/HIS.Desktop/Modules/WaitingForm/frmUgradeAUS.cs:44`, `HIS/HIS.Desktop/Modules/WaitingForm/frmUgradeAUS.cs:77`, `HIS/HIS.Desktop/Modules/WaitingForm/frmUgradeAUS.cs:87`, `HIS/HIS.Desktop/Modules/WaitingForm/frmUgradeAUS.cs:110`, `HIS/HIS.Desktop/Modules/WaitingForm/frmUgradeAUS.cs:115`, `HIS/HIS.Desktop/Modules/WaitingForm/frmUgradeAUS.cs:139` |
| E5 | Thư viện client cập nhật | Hằng số `Common/Inventec.Aup.Client/Inventec.Aup.Utility/AupConstant.cs:30`, `Common/Inventec.Aup.Client/Inventec.Aup.Utility/AupConstant.cs:36`, `Common/Inventec.Aup.Client/Inventec.Aup.Utility/AupConstant.cs:39`, `Common/Inventec.Aup.Client/Inventec.Aup.Utility/AupConstant.cs:44`; gửi trạng thái `Common/Inventec.Aup.Client/Inventec.Aup.Client/VersionV2.cs:58`, `Common/Inventec.Aup.Client/Inventec.Aup.Client/VersionV2.cs:67`; lọc đuôi file `Common/Inventec.Aup.Client/Inventec.Aup.Client/VersionV2.cs:90`; checksum `Common/Inventec.Aup.Client/Inventec.Aup.Client/ChecksumCreate.cs:42`, `Common/Inventec.Aup.Client/Inventec.Aup.Client/ChecksumCreate.cs:65` |
| E6 | Contract trạng thái và kết quả | `Common/Inventec.Aup.Client/Inventec.Aup.Utility/UpdateInfoTransfer.cs:32`, `Common/Inventec.Aup.Client/Inventec.Aup.Utility/FileDataResult.cs:34`, `Common/Inventec.Aup.Client/Inventec.Aup.Utility/FileAppInfo.cs:39` |
| E7 | Nâng cấp thủ công | Nút trên shell `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2118`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2124`; xóa tệp `HIS/HIS.Desktop/Modules/WaitingForm/frmUpgradeOption.cs:55`, `HIS/HIS.Desktop/Modules/WaitingForm/frmUpgradeOption.cs:59`, `HIS/HIS.Desktop/Modules/WaitingForm/frmUpgradeOption.cs:64`; thông báo `HIS/HIS.Desktop/Modules/WaitingForm/frmUpgradeOption.cs:74`; chọn giao thức `HIS/HIS.Desktop/Modules/WaitingForm/frmUpgradeOption.cs:90`, `HIS/HIS.Desktop/Modules/WaitingForm/frmUpgradeOption.cs:92`; khóa `HIS/HIS.Desktop/HisConfigKeys.cs:23`, `HIS/HIS.Desktop/HisConfigKeys.cs:24` |
| E8 | Đóng tiến trình phụ | `HIS/HIS.Desktop/CloseAllApp.cs:39`, `HIS/HIS.Desktop/CloseAllApp.cs:43`, `HIS/HIS.Desktop/CloseAllApp.cs:141` |
| E9 | Cấu hình log phát hành | `HIS/HIS.Desktop/App.config:9`, `HIS/HIS.Desktop/App.config:13`, `HIS/HIS.Desktop/App.config:14`, `HIS/HIS.Desktop/App.config:16`, `HIS/HIS.Desktop/App.config:20`, `HIS/HIS.Desktop/App.config:21`, `HIS/HIS.Desktop/App.config:25` |
| E10 | Kênh log tự cấu hình | `Common/Inventec.Common/Inventec.Common.Logging/LogSystem.cs:31`, `Common/Inventec.Common/Inventec.Common.Logging/LogSystem.cs:38` |
| E11 | Trace dữ liệu, ghi thành công/thất bại vào kênh hệ thống | `Common/Inventec.Common/Inventec.Common.Logging/LogUtil.cs:55`, `Common/Inventec.Common/Inventec.Common.Logging/LogUtil.cs:117`, `Common/Inventec.Common/Inventec.Common.Logging/LogUtil.cs:137` |
| E12 | Điểm ghi nhật ký hành động | `HIS/HIS.Desktop.Utility/FormBase.cs:181`, `HIS/HIS.Desktop.Utility/FormBase.cs:307`, `HIS/HIS.Desktop.Utility/UserControlBase.cs:194`, `HIS/HIS.Desktop.Utility/UserControlBase.cs:244`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:465`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1745`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:733`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:870` |
| E13 | Ghi số liệu bộ nhớ định kỳ | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__LogAction.cs:34`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__LogAction.cs:41`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__LogAction.cs:44`, chuỗi không phải số thành 0 `Common/Inventec.Common/Inventec.Common.TypeConvert/Parse.cs:109`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__LogAction.cs:72`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__LogAction.cs:74`; khởi chạy `HIS/HIS.Desktop/Modules/Main/frmMain.cs:202`; khóa `HIS/HIS.Desktop/AppConfigKeys.cs:54` |
| E14 | Trường dùng chung của log | Số liệu bộ nhớ vào kênh phiên `HIS/HIS.Desktop.Utility/MemoryProcessor.cs:92`; phiên bản `HIS/HIS.Desktop.Utility/MemoryProcessor.cs:311`; IP `HIS/HIS.Desktop.Utility/StringUtil.cs:58`; mã khách hàng `HIS/HIS.Desktop.Utility/StringUtil.cs:91` |
| E15 | Nhật ký sự kiện | `HIS/HIS.Desktop.EventLog/LoginLog.cs:32`, `HIS/HIS.Desktop.EventLog/EventLogUtil.cs:40`, `HIS/HIS.Desktop.Utility/FormBase.cs:918`; thư viện dựng sẵn `HIS/HIS.Desktop/HIS.Desktop.csproj:196` |
| E16 | Module "Lịch sử sử dụng" | `Common/Inventec.Desktop/Inventec.Desktop.Plugins.EventLog/EventLogProcessor.cs:34`, nguồn SDA `Common/Inventec.Desktop/Inventec.Desktop.Plugins.EventLog/EventLogConfig.cs:28`, mặc định 100 dòng `Common/Inventec.Desktop/Inventec.Desktop.Plugins.EventLog/EventLog/EventLogBehavior.cs:60`, bộ lọc `Common/Inventec.Desktop/Inventec.Desktop.Plugins.EventLog/UCEventLog.cs:69`, `HIS/HIS.Desktop/HIS.Desktop.csproj:686` |
| E17 | Kênh lệnh vận hành | Hằng số `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:58`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:61`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:62`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:63`; đọc cấu hình `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:74`; gói tin không kết nối `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:80`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:86`; bỏ qua máy phát `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:147`; xóa cache `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:158`; khởi động lại `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:173`; tải log `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:185`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:196`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:207`; log hệ điều hành `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:258`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:280`; chọn tệp log `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:299`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:432`; khởi chạy `HIS/HIS.Desktop/Modules/Main/frmMain.cs:207` |
| E18 | Kiểm tra kết nối máy chủ | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:52`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:65`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:70`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:106`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:132`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:146`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:170`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:180`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:228`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:239`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:246`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:251`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:306`; mở bảng `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2926`; khóa `HIS/HIS.Desktop/HisConfigKeys.cs:46` |
| E19 | Giám sát người dùng | `Common/Inventec.Desktop/Inventec.Desktop.Plugins.TrackingUser/TrackingMonitorProcessor.cs:33`, `Common/Inventec.Desktop/Inventec.Desktop.Plugins.TrackingUser/AcsRequestUriStore.cs:28`, `Common/Inventec.Desktop/Inventec.Desktop.Plugins.TrackingUser/UCTrackingMonitor.cs:58`, lọc từ khóa `Common/Inventec.Desktop/Inventec.Desktop.Plugins.TrackingUser/UCTrackingMonitor.cs:87`, `Common/Inventec.Desktop/Inventec.Desktop.Plugins.TrackingUser/UCTrackingMonitor.cs:98` |
| E20 | Đẩy log định kỳ | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:203`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:315`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:317`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:319`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:333`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:362`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:378`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:391`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:395`; khóa `HIS/HIS.Desktop/HisConfigKeys.cs:47`, `HIS/HIS.Desktop/HisConfigKeys.cs:48`, `HIS/HIS.Desktop/HisConfigKeys.cs:51` |
| E21 | Đăng xuất, thoát, xóa `temp/` | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:524`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:445`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1736`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2012`; mất phiên: xem 04 mục 6.6 |
| E22 | Xóa toàn bộ cache | Tệp cache `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:361`; máy chủ cache `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:375` |
| E23 | Lối vào hỗ trợ từ xa | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2538`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2844`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2976`; phím tắt `HIS/HIS.Desktop/Modules/Main/frmMain.Designer.cs:492`, `HIS/HIS.Desktop/Modules/Main/frmMain.Designer.cs:498` |
| E24 | Phiếu yêu cầu hỗ trợ | Khóa bật `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:63`; mã phiên `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:149`, `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:151`; mật khẩu `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:166`, `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:174`; ẩn nơi gửi `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:230`; gửi nội bộ `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:390`, `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:429`; điều kiện mở `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:469`; độ dài `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:584`; 20 MB `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:667`; đính kèm log `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:706`; gửi CRM `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:744`, `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:781`, `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:785` |
| E25 | URI và trạng thái yêu cầu hỗ trợ | `HIS/HIS.Desktop.Utility/RemoteSupport/ApiUrl.cs:28`, `HIS/HIS.Desktop.Utility/RemoteSupport/ApiUrl.cs:50` |
| E26 | Không có xử lý lỗi toàn cục | `HIS/HIS.Desktop/Program.cs:186`, `HIS/HIS.Desktop/Program.cs:189`, `HIS/HIS.Desktop/Program.cs:203`; `Common/Inventec.Desktop/Inventec.Desktop.Core/FatalExceptionHandler.cs:108`; chỉ gọi từ `Common/Inventec.Desktop/Inventec.Desktop.Core/Platform.bk.cs:528`, tệp không có trong danh sách biên dịch `Common/Inventec.Desktop/Inventec.Desktop.Core/Inventec.Desktop.Core.csproj:142`, `Common/Inventec.Desktop/Inventec.Desktop.Core/Inventec.Desktop.Core.csproj:160` |
| E27 | Thiết lập xuất bản trong dự án shell | `HIS/HIS.Desktop/HIS.Desktop.csproj:16`, `HIS/HIS.Desktop/HIS.Desktop.csproj:17`, `HIS/HIS.Desktop/HIS.Desktop.csproj:18`, `HIS/HIS.Desktop/HIS.Desktop.csproj:19`, `HIS/HIS.Desktop/HIS.Desktop.csproj:29`, gói tiên quyết `HIS/HIS.Desktop/HIS.Desktop.csproj:764` |
| E28 | Module phát hành | Mã module `HIS/Plugins/HIS.Desktop.Plugins.UploadFileAUP/DisplayDirectoryTreeview/SignAUP/SignAUPProcessor.cs:32`; nút tải lên `HIS/Plugins/HIS.Desktop.Plugins.UploadFileAUP/DisplayDirectoryTreeview/UpdateAUP.cs:233`; Base64 `HIS/Plugins/HIS.Desktop.Plugins.UploadFileAUP/DisplayDirectoryTreeview/UpdateAUP.cs:262`; tên và đường dẫn tương đối `HIS/Plugins/HIS.Desktop.Plugins.UploadFileAUP/DisplayDirectoryTreeview/UpdateAUP.cs:266`, `HIS/Plugins/HIS.Desktop.Plugins.UploadFileAUP/DisplayDirectoryTreeview/UpdateAUP.cs:267`; chưa chọn `HIS/Plugins/HIS.Desktop.Plugins.UploadFileAUP/DisplayDirectoryTreeview/UpdateAUP.cs:275`; gọi tải lên `HIS/Plugins/HIS.Desktop.Plugins.UploadFileAUP/DisplayDirectoryTreeview/UpdateAUP.cs:280`; nhớ thư mục `HIS/Plugins/HIS.Desktop.Plugins.UploadFileAUP/DisplayDirectoryTreeview/PathStoreWorker.cs:29`, `HIS/Plugins/HIS.Desktop.Plugins.UploadFileAUP/DisplayDirectoryTreeview/PathStoreWorker.cs:35`; request `Common/Inventec.Aup.Client/Inventec.Aup.Client/FileUpload.cs:49`, `Common/Inventec.Aup.Client/Inventec.Aup.Client/FileUpload.cs:51`, `Common/Inventec.Aup.Client/Inventec.Aup.Client/FileUpload.cs:52`, `Common/Inventec.Aup.Client/Inventec.Aup.Client/FileUpload.cs:58`, `Common/Inventec.Aup.Client/Inventec.Aup.Client/FileUpload.cs:66`; phần tử `Common/Inventec.Aup.Client/Inventec.Aup.Utility/FileUploadInfo.cs:28`; timeout `HIS/HIS.Desktop/App.config:80` |
| E29 | Tự cài dịch vụ cache | Gọi `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:745`; kiểm tra có sẵn `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:165`; thư mục nguồn `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:171`, `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:172`; quyền quản trị `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:178`; 64-bit `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:185`, `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:187`; còn lại `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:196`, `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:207` |
| E30 | Phát hiện cập nhật dở dang | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1381`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1384`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1394`, bỏ qua với v2 `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1406`, so sánh `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1419` |
| E31 | Hoàn tác không có tác dụng | Đổi tên sang `.old` bị chú thích `Common/Inventec.Aup.Client/Inventec.Aup.Client/AutoUpdater/DownloadProgress.cs:381`; ghi đè, kể cả `.config` `Common/Inventec.Aup.Client/Inventec.Aup.Client/AutoUpdater/DownloadProgress.cs:386`, `Common/Inventec.Aup.Client/Inventec.Aup.Client/AutoUpdater/DownloadProgress.cs:390`; hoàn tác từ `.old` `Common/Inventec.Aup.Client/Inventec.Aup.Client/AutoUpdater/AutoUpdateHelper/AutoUpdater.cs:247`, `Common/Inventec.Aup.Client/Inventec.Aup.Client/AutoUpdater/AutoUpdateHelper/AutoUpdater.cs:267`, `Common/Inventec.Aup.Client/Inventec.Aup.Client/AutoUpdater/AutoUpdateHelper/AutoUpdater.cs:350`; nơi gọi duy nhất `Common/Inventec.Aup.Client/Inventec.Aup.Client/VersionV2_0.cs:77` (lớp không được dùng) |
| E32 | Dấu vết ngoài thư mục cài | Sổ đăng ký người dùng `HIS/HIS.Desktop.Utility/RegistrySettingWorker.cs:35`, ghi giá trị `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:1004`; thư mục dữ liệu dùng chung `Common/Inventec.Desktop/Inventec.Desktop.Core/Platform.cs:409`, `Common/Inventec.Desktop/Inventec.Desktop.Core/Platform.cs:410`, tạo `pxpx` khi khởi tạo bộ nạp `Common/Inventec.Desktop/Inventec.Desktop.Core/PluginManager.cs:116`, `Common/Inventec.Desktop/Inventec.Desktop.Core/PluginManager.cs:369`; tệp cấu hình điều khiển từ xa `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:520`, `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:521`; sổ đăng ký cấp máy chỉ đọc `HIS/HIS.Desktop.Utility/MemoryManagement.cs:66` |

### 6.2 Thành phần

| Thành phần | Vai trò |
|------------|---------|
| `Program` (`HIS/HIS.Desktop/Program.cs`) | Hàm `Main`: cấu hình log4net, chọn v1/v2, điều phối hai tầng cập nhật |
| `frmUgradeAUS`, `frmUgrade`, `frmUpgradeOption` | Cửa sổ chờ cập nhật v1 tầng 1, tầng 2, và hộp thoại nâng cấp thủ công |
| `Inventec.Aup.Client.VersionV2`, `ChecksumCreate` | Gọi dịch vụ cập nhật, tạo `versionlog.txt` |
| `Inventec.AUS.exe`, `Inventec.AutoUpdater.exe` | Tiến trình cập nhật ngoài v1, v2 (dựng sẵn, không có mã) |
| `Inventec.Common.Logging` (`LogSystem`, `LogAction`, `LogSession`, `LogFilter`, `LogTime`, `LogUtil`) | Bọc log4net 1.2.10 |
| `frmMainPlus__LogAction`, `frmMainPlus__CheckConnectServer`, `frmMainPlus__Subcrib`, `frmMainPlus__RemoteSupport` | Các phần của shell cho mục 3.8, 3.10, 3.11, 3.12 |
| `Integrate/LOG.VPlus/LOG.VPlus.exe` | Tiến trình đẩy log (dựng sẵn) |
| `His.EventLog` | Thư viện nhật ký sự kiện (DLL dựng sẵn) |
| `frmRemoteSupportCreate` | Phiếu yêu cầu hỗ trợ, điều khiển AnyDesk đặt trong `Tool/AnyDesk/` |
| `HIS.Desktop.Plugins.UploadFileAUP` (`UpdateAUP`, `PathStoreWorker`) | Module phát hành: chọn file build, tải lên dịch vụ cập nhật |
| `RedisProcess.AutoInstallAndStartService` | Tự cài dịch vụ cache biến thể 2 |

Mã cũ không nằm trong luồng chính: module "Cập nhật phiên bản" trong `Common/Inventec.Desktop/Inventec.Desktop.Plugins.Updater/` gọi lớp `Inventec.Aup.Client.Version` không có trong repo; `VersionV2_0` trong thư viện client cập nhật không được gọi ở đâu.

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

- **Cập nhật dựa vào tiến trình ngoài và việc thoát tiến trình.** Trên Windows, file đang chạy bị khóa nên ứng dụng phải thoát để bộ cập nhật thay file. Nền tảng khác có thể dùng cơ chế cập nhật có sẵn của hệ điều hành hoặc kho ứng dụng; khi đó cần giữ contract với dịch vụ AUP (mục 4.2, 4.3) hoặc thương lượng contract mới với backend.
- **Đường dẫn dùng `\` và ghép chuỗi.** Ví dụ `Application.StartupPath + @"\Integrate\Aup\Inventec.AUS.exe"` (`HIS/HIS.Desktop/Program.cs:42`). Bản viết lại cần ghép đường dẫn theo nền tảng.
- **Dòng lệnh phân cách bằng `|` và thay khoảng trắng bằng `##%%%%##`.** Đây là quy ước riêng với tiến trình cập nhật ngoài, phải giữ nguyên nếu vẫn dùng các tiến trình đó (`HIS/HIS.Desktop/Modules/WaitingForm/frmUgrade.cs:45`).
- **Hai cách chọn v1/v2 không nhất quán.** Khởi động hỏi `GetApiVersion`, nâng cấp thủ công đọc khóa cấu hình (`HIS/HIS.Desktop/Modules/WaitingForm/frmUpgradeOption.cs:92`). Bản viết lại nên dùng một nguồn.
- **Chờ cập nhật 10 giây rồi vẫn đi tiếp** (`HIS/HIS.Desktop/Program.cs:407`). Nếu bộ cập nhật tầng 1 chậm, tầng 2 có thể chạy khi tầng 1 chưa xong.
- **log4net cấu hình trong `App.config`.** Chỉ `LogSystem` và `LogAction` có appender (`HIS/HIS.Desktop/App.config:8`, `HIS/HIS.Desktop/App.config:24`). `LogSession`, `LogFilter`, `LogTime` được gọi trong mã nhưng không ghi ra đâu, trong khi lệnh `UploadLog` vẫn tìm `LogSession.txt`, `LogTime.txt` (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:342`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:363`). Bản viết lại nên quyết định rõ kênh nào tồn tại.
- **Tài liệu quy ước lệch với cấu hình.** `.claude/rules/logging_guidelines.md` nói có năm tệp log và `LogActionSuccess` ghi vào nhật ký hành động; cấu hình chỉ có hai tệp và hàm đó ghi vào `LogSystem` (`Common/Inventec.Common/Inventec.Common.Logging/LogUtil.cs:117`).
- **`Threshold=ERROR` trên logger** (`HIS/HIS.Desktop/App.config:21`) đặt cùng `level DEBUG`. Tác dụng thực tế phụ thuộc cách log4net xử lý `param` trên logger, chưa kiểm chứng (mục 8).
- **Kiểm tra kết nối bằng ICMP ping** (`System.Net.NetworkInformation.Ping`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:239`). Mạng bệnh viện chặn ICMP sẽ báo mất kết nối dù HTTP vẫn chạy. Bản viết lại nên gọi một API kiểm tra sức khỏe.
- **Đường dẫn `HIS.exe.config` tương đối** trong kiểm tra kết nối (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:170`), phụ thuộc thư mục làm việc hiện tại.
- **Lỗi chỉ số khi khởi chạy tiến trình đẩy log.** Điều kiện là có hơn 2 phần nhưng đọc phần thứ tư (`HIS/HIS.Desktop/Modules/Main/frmMain.cs:378`). Nếu L5 `HIS.Desktop.VPLUS_CUSTOMER_INFO` chỉ có ba phần thì ném lỗi, tiến trình đẩy log không chạy.
- **Kênh lệnh vận hành là UDP không xác thực** (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:80`). Bản viết lại cần kênh có xác thực trước khi cho phép xóa cache, khởi động lại hoặc tải log lên.
- **Log sự kiện Windows** đọc qua `EventLog` (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:258`) và đoạn đó có `Console.WriteLine` (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:253`). Nền tảng khác cần nguồn log hệ thống tương ứng.
- **Mật khẩu điều khiển từ xa ghi dạng rõ ra tệp.** Giá trị L5 `HIS.Desktop.DefaultAnydeskPassword` được ghi vào tệp lệnh `Tool\AnyDesk\testbat.bat` rồi chạy `Inventec.AnydeskSetting.exe` (`HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:174`). Bản viết lại không nên lưu mật khẩu này trong cấu hình toàn viện hay ra tệp.
- **AnyDesk là phụ thuộc cứng** của hỗ trợ từ xa (`HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:151`, đường dẫn `system.conf` ở `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:520`).
- **Không có xử lý lỗi toàn cục** (E26). Bản viết lại nên có một điểm bắt lỗi chưa xử lý, ghi log có ngữ cảnh và báo người dùng.
- **Các tác vụ định kỳ dùng `System.Windows.Forms.Timer`** chạy trên luồng giao diện: kiểm tra kết nối (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__CheckConnectServer.cs:64`), ghi số liệu bộ nhớ (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__LogAction.cs:53`), đẩy log (`HIS/HIS.Desktop/Modules/Main/frmMain.cs:333`; tick này chuyển việc sang `Task` ở `HIS/HIS.Desktop/Modules/Main/frmMain.cs:350`). Kênh lệnh vận hành nghe trên `Thread` riêng (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:93`). Việc nặng trong tick chạy trên luồng giao diện sẽ làm treo giao diện.
- **Mã nguồn thư viện cập nhật trong repo không dựng được module phát hành.** `FileUpload.cs` không có trong danh sách biên dịch (`Common/Inventec.Aup.Client/Inventec.Aup.Client/Inventec.Aup.Client.csproj:55`–`Common/Inventec.Aup.Client/Inventec.Aup.Client/Inventec.Aup.Client.csproj:84`) và dùng hằng `UPLOAD_URI` không có trong `AupConstant.cs`. Module phát hành tham chiếu DLL dựng sẵn ở một thư mục `LIB` ngoài repo (`HIS/Plugins/HIS.Desktop.Plugins.UploadFileAUP/DisplayDirectoryTreeview/HIS.Desktop.Plugins.UploadFileAUP.csproj:60`), còn shell biên dịch thư viện từ mã nguồn (`HIS/HIS.Desktop/HIS.Desktop.csproj:542`). Hai bản có thể khác nhau.
- **Tải bản phát hành chỉ kèm mã ứng dụng, không có token** (`Common/Inventec.Aup.Client/Inventec.Aup.Client/FileUpload.cs:52`). Nếu dịch vụ cập nhật không kiểm tra gì thêm, ai biết địa chỉ cũng có thể đẩy file xuống mọi máy trạm. Toàn bộ file được mã hóa Base64 và gửi trong một request, nên bản build lớn dễ hết thời gian chờ.
- **Không sao lưu trước khi ghi đè** (E31). Bộ cập nhật trong repo ghi đè cả tệp `.config`, nên L2 trên máy trạm có thể bị thay bằng bản trong gói. Bản viết lại nên giữ bản cũ đến khi cập nhật xong, và loại tệp cấu hình máy trạm khỏi gói.
- **Dữ liệu ghi được nằm trong thư mục cài** (`Logs/`, `temp/`, `DB/HIS/`, tệp checksum). Người dùng cần quyền ghi vào thư mục cài [Suy luận: cài vào thư mục chương trình được hệ điều hành bảo vệ sẽ lỗi khi không có quyền quản trị]. Bản viết lại nên tách dữ liệu ra thư mục dữ liệu của người dùng.
- **Client tự cài dịch vụ hệ thống với quyền quản trị** (E29), và lỗi bị bỏ qua khi thiếu thư mục nguồn. Việc này nên chuyển vào bộ cài.
- **Không có trình gỡ cài đặt** (3.17). Bản viết lại nên có trình gỡ, hoặc ghi rõ danh sách dấu vết cần dọn.
- **Build bằng MSBuild trên .NET Framework 4.5** (E1, `HIS/HIS.Desktop/App.config:42`); thư mục `ReferencedAssemblies` và `Integrate\MEDISOFT` được thêm vào đường dò assembly (`HIS/HIS.Desktop/App.config:46`).

## 8. Câu hỏi mở / suy luận chưa xác minh

**Phạm vi**

- Đã xác nhận (28/10/2026): phạm vi ở mục 1, gồm cả phân phối bản phát hành, sao lưu và hoàn tác, gỡ cài đặt.

**Suy luận**

- [Suy luận] Bộ cài và cách phân phối lần đầu được tạo ngoài repo; repo không có kịch bản đóng gói. Thiết lập xuất bản trong dự án shell (E27) là mặc định của công cụ build, không phải kênh phân phối thật.
- [Suy luận] `readmebk.txt` do bộ cập nhật v1 ghi với phiên bản đích; client chỉ đọc, so sánh và xóa tệp này.
- [Suy luận] Sau khi client thoát, tiến trình cập nhật ngoài tải gói, xóa file, giải nén, rồi chạy lại ứng dụng với `command` = `updated`. Có xác minh checksum sau khi tải và có hoàn tác khi lỗi hay không thì chưa biết; `VersionV2_0` có gọi `RollBack` nhưng chính lớp này không được dùng, và `RollBack` không có tác dụng vì tệp `.old` không bao giờ được tạo (3.16).
- [Suy luận] Xóa `readmebk.txt`, làm rỗng `versionlog.txt`, xóa `AutoUpdater.config` khi nâng cấp thủ công nhằm buộc dịch vụ so sánh lại toàn bộ.
- [Suy luận] Kênh phiên, lọc, thời gian không có đích ghi nên số liệu bộ nhớ không được lưu.
- [Suy luận] `CheckFileLogNameInDay` chọn tệp log hiện tại và các bản cuộn có hậu tố ngắn, không thực sự lọc theo ngày như tên hàm.
- [Suy luận] Lỗi chưa bắt ở luồng giao diện rơi vào khối bắt lỗi của `Main` rồi ứng dụng kết thúc; lỗi ở luồng nền kết thúc tiến trình.
- [Suy luận] Thư viện `His.EventLog` gửi bản ghi tới SDA qua khóa L2 `His.EventLog.Sda`.
- [Suy luận] Kênh lệnh vận hành chấp nhận lệnh từ bất kỳ ai gửi được gói tin tới máy chủ kênh.
- [Suy luận] Định dạng gói tin của kênh lệnh (cách client tách IP máy phát lệnh) chỉ suy từ mã nhận; chưa có tài liệu phía máy chủ kênh.

**Câu hỏi mở**

- Dịch vụ cập nhật dựa vào gì để quyết định `IsUpdate`: checksum, phiên bản trong `readme.txt`, hay cả hai?
- `CheckForUpdate` và `UpdateFixFile` còn được dịch vụ hỗ trợ không, có cần giữ trong bản viết lại không?
- Ý nghĩa của `param Threshold=ERROR` trên logger trong cấu hình log: có làm mất các dòng mức thấp hơn ERROR không? Cần chạy thử để xác nhận.
- Tiến trình đẩy log gửi gì, tới đâu, có xóa log cục bộ sau khi gửi không?
- Ai vận hành máy chủ kênh lệnh và quy trình phát `TruncateCache`, `RestartApp`, `UploadLog`?
- Có quy trình hỗ trợ nào ngoài phiếu yêu cầu (đường dây nóng, tài liệu nội bộ) cần đưa vào runbook không?
- Bộ cài lần đầu được tạo và đưa tới máy trạm bằng cách nào (sao chép thư mục, gói nén, công cụ triển khai)? Cài vào đâu, cần quyền gì?
- Hai tiến trình cập nhật ngoài có sao lưu bản cũ và hoàn tác khi lỗi không? Có giữ lại tệp cấu hình máy trạm không?
- Đường dẫn tải lên của dịch vụ cập nhật là gì, và ngoài mã ứng dụng dịch vụ có xác thực người phát hành không? Ai được phép dùng module phát hành?
- Có quy trình gỡ cài đặt chính thức không, có cần dọn dịch vụ cache và khóa sổ đăng ký không?
