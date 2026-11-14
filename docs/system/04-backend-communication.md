# Giao tiếp backend

> Phạm vi: contract truyền thông client ↔ backend (định tuyến, request, response, tham số chung, phân trang, lỗi, thông báo, mất phiên) · Nguồn chính: `Common/Inventec.Common/Inventec.Common.Adapter/`, `Common/Inventec.Common/Inventec.Common.WebApiClient/`, `HIS/HIS.Desktop.ApiConsumer/` · Mức xác minh: Một phần (định nghĩa `CommonParam`, `ApiResultObject`, `HeaderConstants` nằm trong DLL ở `lib/`, không có trong repo; tên trường suy ra từ cách code dùng)

## 1. Mục đích và phạm vi

File này đặc tả cách client gọi backend: chọn backend nào, dựng request ra sao, đọc response thế nào, xử lý lỗi, hiển thị thông báo và xử lý mất phiên. Đây là lớp mọi module dùng chung, nên bản viết lại phải giữ đúng hành vi ở section 3–5.

Không thuộc phạm vi:

- Danh sách URI cụ thể: xem [05-api-catalog-his.md](05-api-catalog-his.md) và [05-api-catalog-others.md](05-api-catalog-others.md).
- Đăng nhập, cấp token, gia hạn phiên: xem [02-bootstrap-login-session.md](02-bootstrap-login-session.md).
- Cache danh mục (gọi qua biến thể nén): xem [06-data-cache.md](06-data-cache.md).
- Cách nạp file cấu hình máy trạm: xem [07-configuration.md](07-configuration.md).
- Kho chuỗi thông báo theo ngôn ngữ: xem [09-localization.md](09-localization.md).
- Vị trí file log, chẩn đoán sự cố: xem [13-operations.md](13-operations.md).
- Logic phía backend.

## 2. Khái niệm

Thuật ngữ nền (Lớp truy cập backend, Kho định tuyến URI, Tham số chung, Token phiên, Cấu hình máy trạm) định nghĩa ở [00-index.md mục 5](00-index.md#5-thuật-ngữ). Các khái niệm dưới đây là riêng của file này. Phase sau dùng đúng các tên ở cột đầu.

| Thuật ngữ | Tên trong code | Định nghĩa |
|-----------|----------------|------------|
| Kênh backend | `ApiConsumer` (các thuộc tính `*Consumer` trong `ApiConsumers`) | Một đối tượng giữ base URL, token phiên, mã ứng dụng cho một backend. Mọi request tới backend đó đi qua kênh này |
| Lời gọi đọc | `Get` | Gửi filter, nhận về phần dữ liệu đã bóc khỏi envelope |
| Lời gọi đọc kèm envelope | `GetRO` | Như lời gọi đọc nhưng trả nguyên envelope để màn hình lấy được tổng số bản ghi |
| Lời gọi ghi | `Post` | Gửi dữ liệu để tạo, sửa, xóa hoặc thực thi nghiệp vụ, nhận về phần dữ liệu |
| Lời gọi ghi kèm envelope | `PostRO` | Như lời gọi ghi nhưng trả nguyên envelope |
| Gói tham số gửi | `ApiParam` | Đối tượng gồm tham số chung và dữ liệu nghiệp vụ, là thứ thực sự được gửi đi |
| Envelope kết quả | `ApiResultObject<T>` | Đối tượng backend trả về: dữ liệu, cờ thành công, tham số chung |
| Mã hóa truy vấn | — | Cách gửi gói tham số của lời gọi đọc: JSON → Base64 → tham số `param` trên URL |
| Mã hóa thân JSON | — | Cách gửi gói tham số của lời gọi ghi: JSON trong thân request |
| Biến thể đa phần | `PostWithFile` | Lời gọi ghi kèm file, thân request dạng multipart |
| Biến thể thô | `PostWithouApiParam` | Lời gọi ghi gửi dữ liệu trực tiếp, không bọc gói tham số, response không phải envelope |
| Biến thể nén | `GetZip` | Lời gọi đọc có response mã hóa nhị phân MessagePack thay cho JSON |
| Hành động mất phiên | `actProcessSessionLogout` / `action` | Hành động chạy khi backend trả HTTP 401 |
| Chỉ báo chờ | `WaitingManager` | Dấu hiệu "đang xử lý" hiện khi lời gọi kéo dài quá một ngưỡng |
| Thông báo kết quả | `MessageManager` | Hiển thị kết quả thành công/thất bại và thông điệp lỗi sau lời gọi |
| Mã sự cố | `BugCodes` | Danh sách mã lỗi kỹ thuật, hiển thị kèm thông báo để tra cứu |

## 3. Đặc tả hành vi

### 3.1 Luồng chuẩn của một lời gọi từ màn hình

```mermaid
sequenceDiagram
    autonumber
    actor ND as Người dùng
    participant MH as Màn hình module
    participant CB as Chỉ báo chờ
    participant AD as Lớp truy cập backend
    participant KB as Kênh backend
    participant BE as Backend
    participant TB as Thông báo kết quả
    participant PH as Xử lý phiên

    ND->>MH: Thao tác lưu hoặc tìm
    MH->>CB: Bật chờ
    Note over CB: Chỉ hiện nếu chưa tắt sau ngưỡng trễ
    MH->>AD: Gọi với URI, kênh, dữ liệu, tham số chung
    AD->>AD: Ghi mã ngôn ngữ vào tham số chung
    AD->>KB: Dựng request
    KB->>BE: HTTP GET hoặc POST kèm header token và ứng dụng
    alt HTTP 2xx
        BE-->>KB: Envelope JSON
        KB-->>AD: Envelope đã giải mã
        AD->>AD: Gộp thông điệp và mã sự cố từ backend vào tham số chung
        AD-->>MH: Dữ liệu hoặc envelope
    else HTTP 401
        BE-->>KB: 401
        AD->>AD: Thêm thông điệp hết phiên và bật cờ lỗi phiên
        AD->>PH: Chạy hành động mất phiên
        PH->>CB: Tắt chờ
        PH->>ND: Thông báo hết phiên rồi đăng xuất và khởi động lại ứng dụng
    else HTTP 404 hoặc lỗi kết nối hoặc hết thời gian
        AD->>AD: Thêm thông điệp không kết nối được máy chủ
        AD-->>MH: Giá trị rỗng
    else HTTP lỗi khác
        AD->>AD: Chỉ ghi log
        AD-->>MH: Giá trị rỗng
    end
    Note over MH,PH: Các bước dưới chỉ chạy khi tiến trình chưa bị kết thúc ở nhánh 401
    MH->>CB: Tắt chờ
    MH->>TB: Hiển thị theo tham số chung và cờ thành công
    MH->>PH: Kiểm tra cờ lỗi phiên
```

| Bước | Ai làm | Input | Output | Ghi chú |
|------|--------|-------|--------|---------|
| 1 | Màn hình | — | Tham số chung mới | Màn hình tạo một tham số chung và truyền **cùng một đối tượng** cho lớp truy cập (vừa làm nơi nhận lỗi, vừa làm tham số gửi đi) |
| 2 | Màn hình | — | Bật chờ | Trước lời gọi |
| 3 | Lớp truy cập | URI, kênh, dữ liệu, tham số chung, timeout tùy chọn, hành động mất phiên tùy chọn | Request HTTP | Xem 3.3 |
| 4 | Lớp truy cập | Response | Dữ liệu hoặc envelope | Xem 3.4. Không bao giờ ném lỗi ra màn hình; khi lỗi trả giá trị rỗng |
| 5 | Màn hình | Kết quả | Cờ thành công | Màn hình tự quyết định: kết quả khác rỗng (hoặc giá trị đúng/sai khi kiểu trả về là đúng/sai) |
| 6 | Màn hình | — | Tắt chờ | Kể cả khi có lỗi bất ngờ trong màn hình |
| 7 | Màn hình | Tham số chung, cờ thành công | Thông báo | Xem 3.7 |
| 8 | Màn hình | Tham số chung | Ghi log nếu cờ lỗi phiên bật | Xem 3.6. Bước này không đăng xuất |

### 3.2 Các kiểu gọi

| Kiểu | Phương thức HTTP | Request | Trả về cho màn hình | Ghi chú |
|------|------------------|---------|---------------------|---------|
| Lời gọi đọc | GET | Mã hóa truy vấn | Phần dữ liệu của envelope | Dùng khi không cần tổng số bản ghi |
| Lời gọi đọc kèm envelope | GET | Mã hóa truy vấn | Cả envelope | Dùng cho danh sách có phân trang |
| Lời gọi đọc, phiên bản đọc luồng | GET | Mã hóa truy vấn, **giữ cả trường rỗng** | Phần dữ liệu | Đọc response theo luồng; không tự kiểm tra mã HTTP. [Suy luận] Mọi mã HTTP lỗi, kể cả 401, bị xử lý như lỗi kết nối và không kích hoạt hành động mất phiên |
| Biến thể nén | GET | Mã hóa truy vấn | Phần dữ liệu | Response là MessagePack. Dùng cho nạp danh mục |
| Lời gọi ghi | POST | Mã hóa thân JSON | Phần dữ liệu của envelope | Tạo, sửa, xóa, khóa/mở khóa đều là POST |
| Lời gọi ghi kèm envelope | POST | Mã hóa thân JSON | Cả envelope | |
| Biến thể đa phần | POST | multipart: các phần `File` + một phần `Data` chứa gói tham số JSON | Phần dữ liệu | Tải file lên |
| Biến thể thô | POST | Thân JSON là dữ liệu trần, không có gói tham số | Đối tượng giải mã trực tiếp từ response | Không gộp tham số chung |
| Phiên bản "có mã sự cố" của đọc và ghi | GET / POST | Như bản thường | Như bản thường | Khác duy nhất: lỗi kết nối thêm mã sự cố `ERR99` |
| Phiên bản bất đồng bộ của đọc và ghi | GET / POST | Như bản thường | Như bản thường | Lỗi kết nối, hết thời gian xử lý khác bản đồng bộ, xem 3.5 |

Xóa bản ghi không dùng HTTP DELETE. Màn hình gửi POST tới URI xóa với dữ liệu là **giá trị ID trần** (không bọc trong đối tượng), kiểu trả về đúng/sai.

### 3.3 Dựng request

1. **URL** = base URL của kênh + URI tương đối (ví dụ `api/HisMachine/Get`) + `?`.
2. Nếu có cặp tham số phụ (khóa, giá trị), mỗi cặp được mã hóa URL và nối dạng `khóa=giá trị&`. Số phần tử phải chẵn, nếu lẻ thì lời gọi thất bại trước khi gửi.
3. **Mã hóa truy vấn** (lời gọi đọc): nếu filter hoặc tham số chung khác rỗng, dựng gói tham số `{CommonParam, ApiData}`, chuyển JSON (bỏ trường rỗng, trừ phiên bản đọc luồng), mã hóa UTF-8, rồi Base64, rồi nối `param=<chuỗi Base64>`. Client **không** mã hóa URL cho chuỗi Base64 này.
4. **Mã hóa thân JSON** (lời gọi ghi): thân request là JSON của gói tham số `{CommonParam, ApiData}`. Gói luôn được gửi, kể cả khi cả hai trường rỗng.
5. **Header** (xem 4.4): token phiên nếu kênh có token, mã ứng dụng nếu có, header tùy chỉnh của kênh, địa chỉ IP máy trạm. Không đặt header `Accept`.
6. **Timeout** tính bằng giây: giá trị truyền theo từng lời gọi nếu lớn hơn 0, ngược lại lấy giá trị cấu hình máy trạm.
7. Mỗi lời gọi tạo một kết nối HTTP mới và giải phóng ngay sau khi xong.

### 3.4 Giải mã response và hợp nhất tham số chung

1. Mã HTTP không thuộc 2xx thì chuyển sang xử lý lỗi (3.5). Phiên bản đọc luồng là ngoại lệ, xem bảng 3.2.
2. Thân response được giải mã JSON thành envelope. Nếu giải mã thất bại thì envelope rỗng, chỉ ghi log cảnh báo, không có thông điệp cho người dùng.
3. Nếu envelope có tham số chung, lớp truy cập **nối thêm** `Messages`, `BugCodes`, `MessageCodes` của backend vào tham số chung của màn hình và **ghi đè** `Now`.
4. Lời gọi đọc và lời gọi ghi trả `Data` của envelope. Cờ `Success` **không** ảnh hưởng giá trị trả về; nó chỉ quyết định có ghi log hay không (3.10).
5. Lời gọi kèm envelope trả nguyên envelope. Màn hình đọc `Data` và `Param.Count`.

### 3.5 Xử lý lỗi

```mermaid
flowchart TD
    S["Gửi request"] --> R{"Kết quả"}
    R -->|"HTTP 2xx"| OK["Giải mã envelope, gộp tham số chung, trả dữ liệu"]
    R -->|"HTTP 404"| E404["Thêm thông điệp: Không kết nối được máy chủ"]
    R -->|"HTTP 401"| E401["Thêm thông điệp: Phiên làm việc đã hết hiệu lực. Bật HasException"]
    E401 --> A{"Có hành động mất phiên riêng cho lời gọi?"}
    A -->|"Có"| A1["Chạy hành động riêng"]
    A -->|"Không"| A2["Chạy hành động mất phiên toàn cục nếu đã đăng ký"]
    R -->|"HTTP lỗi khác"| EO["Chỉ ghi log mức lỗi"]
    R -->|"Lỗi kết nối hoặc hết thời gian, bản đồng bộ"| EN["Thêm thông điệp: Không kết nối được máy chủ. Bản có mã sự cố thêm ERR99"]
    R -->|"Lỗi khác hoặc lỗi mạng ở bản bất đồng bộ"| EX["Chỉ ghi log mức lỗi"]
    E404 --> Z["Trả giá trị rỗng"]
    A1 --> Z
    A2 --> Z
    EO --> Z
    EN --> Z
    EX --> Z
```

| Tình huống | Thông điệp thêm vào tham số chung | Cờ / mã | Người dùng thấy (khi màn hình gọi thông báo kết quả với cờ thất bại) |
|------------|-----------------------------------|---------|-----------------------------------------------------------------------|
| HTTP 404 | "Không kết nối được máy chủ" | — | "Xử lý thất bại" + thông điệp |
| HTTP 401 | "Phiên làm việc đã hết hiệu lực" | `HasException = true` | Hộp thoại hết phiên, sau đó ứng dụng khởi động lại (3.6) |
| HTTP khác (400, 500…) | Không | — | Chỉ "Xử lý thất bại" |
| Lỗi kết nối hoặc hết thời gian (bản đồng bộ) | "Không kết nối được máy chủ" | `ERR99` ở bản có mã sự cố | "Xử lý thất bại" + thông điệp (+ mã sự cố) |
| Lỗi kết nối hoặc hết thời gian (bản bất đồng bộ) [Suy luận] | Không | — | Chỉ "Xử lý thất bại" |
| HTTP 2xx, backend báo lỗi nghiệp vụ | Thông điệp và mã sự cố do backend trả | Theo backend | "Xử lý thất bại" + thông điệp backend + "Mã sự cố: …" |
| Response không giải mã được | Không | — | Chỉ "Xử lý thất bại" |

Hai chuỗi "Không kết nối được máy chủ" và "Phiên làm việc đã hết hiệu lực" là chuỗi cố định tiếng Việt, không đổi theo ngôn ngữ người dùng.

### 3.6 Mất phiên

Có hai cơ chế, cần phân biệt:

1. **Hành động mất phiên (cơ chế thực sự đăng xuất).** Shell đăng ký hành động toàn cục ngay sau khi đăng nhập thành công, **trước** khi nạp dữ liệu, để mọi 401 trong lúc nạp cũng dẫn tới đăng xuất. Một lời gọi có thể truyền hành động riêng; khi có, hành động riêng thay cho hành động toàn cục. Hành động chuẩn chạy theo thứ tự:
   1. Tắt chỉ báo chờ.
   2. Hiện hộp thoại chặn: "Phiên làm việc bị hết hiệu lực…" (chuỗi lấy từ kho chuỗi ngôn ngữ).
   3. Đăng xuất token.
   4. Khởi chạy một phiên bản mới của ứng dụng.
   5. Đánh dấu trạng thái mất token và đã đăng xuất.
   6. Kết thúc tiến trình hiện tại. Vì vậy các bước sau lời gọi (thông báo kết quả, kiểm tra phiên) không chạy.
2. **Kiểm tra phiên sau lời gọi.** Màn hình gọi bước kiểm tra với tham số chung. Bước này chỉ ghi log cảnh báo khi `HasException = true`, không đăng xuất. Trước khi hành động toàn cục được đăng ký (trước đăng nhập), 401 chỉ thêm thông điệp và bật cờ.

Quy ước code ghi "tắt chờ → thông báo → xử lý phiên" (`CLAUDE.md`) mô tả thứ tự ở màn hình. Thực tế việc đăng xuất xảy ra **bên trong** lời gọi, trước khi màn hình nhận kết quả.

### 3.7 Thông báo kết quả

```mermaid
flowchart TD
    I["Màn hình gọi thông báo với tham số chung và cờ thành công"] --> C{"Có cờ thành công?"}
    C -->|"Không truyền"| M["Ghép thông điệp hiện có"]
    C -->|"Có"| P["Chèn lên đầu: Xử lý thành công hoặc Xử lý thất bại"]
    P --> M
    M --> B{"Có mã sự cố?"}
    B -->|"Có"| B1["Nối dòng mới: Mã sự cố và danh sách mã"]
    B -->|"Không"| D
    B1 --> D{"Thành công và tham số chung ban đầu không có thông điệp?"}
    D -->|"Có"| T["Thông báo nổi tự đóng sau khoảng 1 giây, giữa màn hình"]
    D -->|"Không"| H["Hộp thoại chặn, người dùng phải đóng"]
```

Quy tắc:

- Nội dung rỗng thì không hiển thị gì.
- Thông điệp có ba nguồn: (a) backend qua `Param.Messages`; (b) lớp truy cập (hai chuỗi cố định ở 3.5); (c) màn hình tự thêm từ kho chuỗi ngôn ngữ trước khi gọi thông báo.
- Dòng "Xử lý thành công" / "Xử lý thất bại" lấy từ kho chuỗi ngôn ngữ của client theo ngôn ngữ hiện tại.
- Thành công mà backend vẫn trả thông điệp thì hiện hộp thoại chặn, không hiện thông báo nổi.

### 3.8 Chỉ báo chờ

- Bật chờ khởi động bộ đếm. Sau ngưỡng trễ (cấu hình máy trạm, mặc định trong code 2000 ms, cấu hình phát hành 1000 ms), nếu chưa có lệnh tắt thì hiện cửa sổ chờ.
- Tắt chờ đóng cửa sổ nếu đang hiện và chặn lần hiện đang đợi. Sau gấp đôi ngưỡng trễ, client kiểm tra lại và đóng nếu cửa sổ vẫn còn.
- Hệ quả: lời gọi ngắn hơn ngưỡng trễ không làm chỉ báo xuất hiện.

### 3.9 Phân trang

- Request: `Start` = vị trí bản ghi bắt đầu (bắt đầu từ 0) = cỡ trang × (số trang − 1); `Limit` = cỡ trang.
- Response: `Param.Count` = tổng số bản ghi khớp filter. Màn hình phải dùng lời gọi kèm envelope để đọc được giá trị này.
- Cỡ trang mặc định lấy từ cấu hình theo người dùng `CONFIG_KEY__NUM_PAGESIZE`; sau đó lấy theo lựa chọn trên thanh phân trang.
- Sắp xếp truyền trong filter qua `ORDER_FIELD` và `ORDER_DIRECTION`, không thuộc tham số chung.
- Luồng mẫu: tải trang đầu với `(Start = 0, Limit = cỡ trang)` → nhận số dòng và tổng → khởi tạo thanh phân trang → mỗi lần chuyển trang, thanh phân trang gọi lại hàm tải với `Start`, `Limit` mới.

### 3.10 Timeout, retry và log

**Timeout.** Theo 3.3 bước 6. Khóa cấu hình máy trạm `Inventec.Common.WebApiClient.Timeout`; mặc định trong code 60 giây, cấu hình phát hành đặt 300 giây.

**Retry.** Đường gọi chuẩn **không** thử lại. Ngoại lệ duy nhất là hai kênh dùng tài khoản dịch vụ (SCN, HID cho đăng ký khám): khi gặp 401 ở lần đầu, kênh đăng nhập lại bằng tài khoản cấu hình rồi gọi lại đúng một lần.

**Log** (mọi lời gọi qua lớp truy cập):

| Thời điểm | Mức | Nội dung |
|-----------|-----|----------|
| Bắt đầu, kết thúc mỗi request | Info | Kiểu gọi và URI |
| Trước khi gửi | Debug | URL đầy đủ, gồm cả chuỗi Base64 của gói tham số |
| HTTP không thành công | Error | Base URL, URL, mã HTTP, filter và tham số chung dạng JSON |
| Envelope rỗng, `Success = false`, `Data` rỗng hoặc có mã sự cố | Warn, hoặc Error nếu có mã sự cố | URI, lớp và hàm gọi, tên người dùng, mã HTTP, mã sự cố, input và output JSON |
| HTTP lỗi khác 401/404 | Error | Như trên, với mã sự cố ghi log `HIS00000` |
| Lỗi kết nối, lỗi khác | Error | Chi tiết lỗi, kèm URI, filter, tham số chung ở mức Debug |

Lời gọi thành công không ghi dữ liệu response.

## 4. Contract dữ liệu / giao diện

### 4.1 Gói tham số gửi (`ApiParam`)

| Trường | Kiểu | Ý nghĩa |
|--------|------|---------|
| `CommonParam` | object (tham số chung, 4.2) | Phân trang, mã ngôn ngữ… |
| `ApiData` | object | Filter (đọc) hoặc dữ liệu nghiệp vụ (ghi). Có thể là đối tượng, danh sách hoặc giá trị trần như ID |

Ví dụ minh họa lời gọi đọc (giá trị là ví dụ, không phải dữ liệu thật):

```text
GET <base URL MOS>api/HisMachine/Get?param=<Base64 của {"CommonParam":{"Start":0,"Limit":100,"LanguageCode":"VI"},"ApiData":{"KEY_WORD":"abc","ORDER_FIELD":"MODIFY_TIME","ORDER_DIRECTION":"DESC"}}>
```

Ví dụ minh họa lời gọi ghi xóa:

```text
POST <base URL MOS>api/HisMachine/Delete
{"CommonParam":{"LanguageCode":"VI", ...},"ApiData":123}
```

Tên trường của `CommonParam` trong ví dụ là tên thuộc tính trong code. Chưa có bằng chứng về tên khóa JSON thực tế khi serialize ([Suy luận]: trùng tên thuộc tính vì client dùng serialize mặc định).

### 4.2 Tham số chung (`CommonParam`)

| Trường | Kiểu (suy từ cách dùng) | Chiều | Ý nghĩa |
|--------|-------------------------|-------|---------|
| `Start` | số nguyên, cho phép rỗng | gửi | Vị trí bản ghi bắt đầu của trang |
| `Limit` | số nguyên, cho phép rỗng | gửi | Cỡ trang |
| `Count` | số nguyên, cho phép rỗng | nhận | Tổng số bản ghi khớp filter |
| `LanguageCode` | chuỗi | gửi | Mã ngôn ngữ, ghi đè ở mọi lời gọi. Mặc định `VI`; sau đăng nhập lấy theo ngôn ngữ người dùng, viết hoa |
| `Messages` | danh sách chuỗi | nhận + client | Thông điệp hiển thị cho người dùng |
| `BugCodes` | danh sách chuỗi | nhận + client | Mã sự cố |
| `MessageCodes` | danh sách chuỗi | nhận | Mã thông điệp; client chỉ gộp, không thấy dùng để hiển thị |
| `HasException` | đúng/sai | client | Đánh dấu lời gọi gặp 401 |
| `Now` | (chưa rõ kiểu) | nhận | Giá trị thời gian backend trả về [Suy luận: thời gian máy chủ] |

Hàm tiện ích của tham số chung: ghép `Messages` thành một chuỗi, ghép `BugCodes` thành một chuỗi. Định dạng ghép (dấu phân cách) chưa xác minh.

Khởi tạo có phân trang: `CommonParam(start, limit)`.

### 4.3 Envelope kết quả (`ApiResultObject<T>`)

| Trường | Kiểu | Ý nghĩa |
|--------|------|---------|
| `Data` | `T` | Dữ liệu nghiệp vụ: một thực thể, danh sách, đúng/sai, hoặc đối tượng kết quả nghiệp vụ |
| `Success` | đúng/sai | Backend báo xử lý thành công |
| `Param` | tham số chung | Thông điệp, mã sự cố, tổng số bản ghi, thời gian |

### 4.4 Header request

| Header | Giá trị | Điều kiện |
|--------|---------|-----------|
| Token phiên (tên header `TokenCode` [Suy luận]) | Token của phiên đăng nhập | Kênh đã được gán token |
| `ApplicationCode` [Suy luận về tên, xem section 6] | Mã ứng dụng của client | Kênh có mã ứng dụng |
| `ClientIpAddress` | IP máy trạm | Luôn gửi khi xác định được IP |
| Header tùy chỉnh | Theo kênh | Khi kênh được thêm header riêng |

Request không gửi header ngôn ngữ; ngôn ngữ đi trong `CommonParam.LanguageCode`.

### 4.5 Ánh xạ backend → base URL

Base URL đọc từ file cấu hình máy trạm `ConfigSystem.xml` ở thư mục chạy ứng dụng, theo khóa trong cột 2. Vai trò từng backend xem [00-index.md mục 5.3](00-index.md#53-các-backend-client-gọi-tới).

| Backend | Khóa cấu hình | Kênh dùng chung | Được gán token khi đăng nhập |
|---------|---------------|-----------------|------------------------------|
| MOS | `KEY__MOS_BASE_URI` | `MosConsumer` | Có |
| SDA | `KEY__SDA_BASE_URI` | `SdaConsumer` (thêm một kênh SDA thứ hai trong thư viện cấu hình dùng chung) | Có (cả hai) |
| SAR | `KEY__SAR_BASE_URI` | `SarConsumer` | Có |
| MRS | `KEY__MRS_BASE_URI` | `MrsConsumer` | Có |
| ACS | `KEY__ACS_BASE_URI` | `AcsConsumer` | Có |
| HTC | `KEY__HTC_BASE_URI` | `HtcConsumer` | Có |
| LIS | `KEY__LIS_BASE_URI` | `LisConsumer` | Có |
| SCN | `KEY__SCN_BASE_URI` | `ScnConsumer`; ngoài ra `ScnWrapConsumer` dùng tài khoản dịch vụ | Có (kênh thường) |
| HID | `KEY__HID_BASE_URI` | `HidConsumer`; ngoài ra `HidWrapConsumer` dùng tài khoản dịch vụ | Có (kênh thường) |
| TYT | `KEY__TYT_BASE_URI` | `TytConsumer` | Có |
| EMR | `KEY__EMR_BASE_URI` | `EmrConsumer` | Có |
| QCS | `KEY__QCS_BASE_URI` | `QcsConsumer` | Có |
| VVA | `KEY__VVA_BASE_URI` | `VvaConsumer` | Có |
| CRM | `KEY__CRM_BASE_URI` | `CrmConsumer` | Có |
| MCH | `KEY__MCH_BASE_URI` | `MchConsumer` | Có |
| MPS | `KEY__MPS_BASE_URI` | `MpsConsumer` | Không |
| RDCACHE | `KEY__RDCACHE_BASE_URI` | `RdCacheConsumer` | Không |
| PACS | `KEY__PACS_BASE_URI` | Không; mỗi module PACS tự tạo kênh riêng | Theo module |
| TOS | `KEY__TOS_BASE_URI` | Không; thành phần UI dùng chung về biểu mẫu tự đọc cấu hình và tạo kênh | Theo thành phần |
| FSS | `KEY__FSS_BASE_URI` (và `KEY__FSS_FOR_PACS_BASE_URI`, `KEY__FSS_FOR_CRM_BASE_URI`) | Không; thư viện lưu file nhận base URL trực tiếp | Xem [12-integrations.md](12-integrations.md) |
| HSSK, HPS | `KEY__HSSK_BASE_URI`, `KEY__HPS_BASE_URI` | Không có trong danh sách kênh dùng chung | Chưa xác định |

Ngoài ra còn kênh MOS "không lưu" (`MosConsumerNoStore`): mỗi lần truy cập tạo kênh mới lấy token hiện tại từ bộ quản lý token.

## 5. Quy tắc và bất biến

1. Mọi lời gọi nghiệp vụ dùng một trong hai phương thức HTTP: GET cho đọc, POST cho ghi (kể cả xóa). Lớp truy cập chuẩn không dùng PUT hay DELETE.
2. Lời gọi đọc gửi gói tham số qua tham số URL `param` theo mã hóa truy vấn (JSON → UTF-8 → Base64). Lời gọi ghi gửi gói tham số dạng JSON trong thân request.
3. Mọi request mang `LanguageCode` hiện tại trong tham số chung.
4. Mọi request trên kênh đã đăng nhập mang token phiên trong header. Token được gán lại cho các kênh trong danh sách gán token (cột cuối bảng 4.5) mỗi khi đăng nhập hoặc nạp lại phiên.
5. Lớp truy cập không ném lỗi ra màn hình. Mọi lỗi chuyển thành: giá trị rỗng + (tùy loại) thông điệp trong tham số chung + log.
6. Thành công do màn hình quyết định dựa trên kết quả khác rỗng (hoặc giá trị đúng/sai). Cờ `Success` của envelope không được dùng để quyết định thành công.
7. Thông điệp và mã sự cố từ backend được **nối thêm** vào tham số chung của màn hình, không thay thế thông điệp đã có.
8. HTTP 401 luôn bật `HasException` và kích hoạt hành động mất phiên (riêng của lời gọi hoặc toàn cục). Hành động toàn cục phải được đăng ký trước lời gọi đầu tiên sau đăng nhập.
9. Hành động mất phiên chuẩn kết thúc phiên làm việc hiện tại và đưa người dùng về đăng nhập; không có cơ chế tự gia hạn token trên kênh dùng chung.
10. Chỉ báo chờ luôn phải được tắt, kể cả khi màn hình gặp lỗi bất ngờ.
11. Thông báo nổi chỉ dùng khi thành công và không có thông điệp nào khác; mọi trường hợp còn lại dùng hộp thoại chặn.
12. Phân trang dùng `Start` là vị trí bản ghi (không phải số trang) và `Limit` là cỡ trang. Tổng số bản ghi lấy ở `Param.Count` của envelope.
13. Không thử lại tự động, trừ kênh tài khoản dịch vụ (thử lại đúng một lần sau khi đăng nhập lại khi gặp 401).

## 6. Hiện thực hiện tại (C#)

### 6.1 Thành phần

| Thành phần | File | Vai trò |
|------------|------|---------|
| `BackendAdapter` | `Common/Inventec.Common/Inventec.Common.Adapter/BackendAdapter.cs:27` | Lớp rỗng kế thừa `AdapterBase`, là điểm module dùng |
| `AdapterBase` | `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:29` | Toàn bộ kiểu gọi và xử lý lỗi |
| `EntityBaseAdapter` | `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:30` | Log và gộp tham số chung |
| `AdapterConfig` | `Common/Inventec.Common/Inventec.Common.Adapter/AdapterConfig.cs:26` | Chuỗi lỗi cố định, mã ngôn ngữ, `ERR99` |
| `ApiConsumer` | `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:41` | Kênh backend: dựng và gửi HTTP |
| `ApiConsumerWrapper` | `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumerWrapper.cs:32` | Kênh tài khoản dịch vụ có thử lại |
| `ApiParam` | `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiParam.cs:24` | Gói tham số gửi |
| `ApiException` | `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiException.cs:26` | Lỗi mang mã HTTP |
| `ApiConsumers` | `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:25` | Danh sách kênh dùng chung |
| `TokenCodeStore` | `HIS/HIS.Desktop.ApiConsumer/TokenCodeStore.cs:27` | Ô lưu token theo luồng (xem 6.9) |
| `MessageManager` | `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/MessageManager.cs:28` | Thông báo kết quả |
| `MessageUtil` | `Common/Inventec.Desktop/Inventec.Desktop.Common.LibraryMessage/MessageUtil.cs:25` | Ghép thông điệp, chèn dòng kết quả |
| `WaitingManager` | `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:32` | Chỉ báo chờ |
| `SessionManager` | `HIS/HIS.Desktop.Control.Session/SessionManager.cs:31` | Hành động mất phiên, kiểm tra phiên |

### 6.2 Nguồn cho 3.1 (luồng chuẩn)

- Màn hình mẫu ghi (HisMachine): tạo tham số chung `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:630`; bật chờ `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:654`; tạo `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:680`; quyết định thành công theo kết quả khác rỗng `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:681`; sửa `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:691`; tắt chờ `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:705`; thông báo `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:708`; kiểm tra phiên `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:712`; tắt chờ trong nhánh lỗi `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:717`.
- Màn hình mẫu thứ hai (TextLibrary): đọc kèm envelope truyền hành động mất phiên riêng `HIS/Plugins/HIS.Desktop.Plugins.TextLibrary/FormTextLibrary.cs:518`; ghi tạo/sửa `HIS/Plugins/HIS.Desktop.Plugins.TextLibrary/FormTextLibrary.cs:828`.
- Cùng một tham số chung truyền vào constructor và tham số: `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:38`, lỗi ghi vào `param` của constructor `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:163`.
- Không ném lỗi ra ngoài, trả mặc định: `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:190`, `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:196`.

### 6.3 Nguồn cho 3.2 (kiểu gọi)

- `Get` lõi `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:125`, trả `rs.Data` `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:150`.
- `GetRO` lõi `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:740`, trả envelope `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:803`.
- `GetStrong` (đọc luồng): adapter `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:477`; kênh không bỏ trường rỗng `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:226`, đọc luồng không kiểm tra mã HTTP `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:230`.
- `GetZip`: adapter `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:839`; giải mã MessagePack `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1243`; dùng cho cache `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/MosGetZipListBehavior.cs:44`.
- `Post` lõi `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:983`; `PostRO` `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:1108`.
- `PostWithFile`: adapter `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:1521`; multipart phần `File` `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:648`, phần `Data` `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:651`; ví dụ dùng `HIS/Plugins/HIS.Desktop.Plugins.EmrDocument/frmAttackFile.cs:986`.
- `PostWithouApiParam`: adapter `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:1398`; gửi dữ liệu trần `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:481`.
- `GetWithBug` `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:199`, thêm `ERR99` `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:252`; `PostWithBug` `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:1051`, `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:1096`.
- Bản bất đồng bộ: `GetAsync` `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:341`; nhánh lỗi chung chỉ log `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:402`.
- Xóa bằng POST với ID trần: `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1487`; URI `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisRequestUriStore.cs:29`. Khóa/mở khóa: `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1408`.
- Kênh có `Put`, `DeleteWithouApiParam`, `GetFile` nhưng adapter không bọc: `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:957`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1027`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:368`.

### 6.4 Nguồn cho 3.3 (dựng request)

- Hằng tên tham số `param`, `ClientIpAddress`: `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:43`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:44`.
- Dựng URL, tham số phụ, kiểm tra số chẵn: `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1096`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1099`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1105`.
- Mã hóa truy vấn: `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:168`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:173`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:174` (không mã hóa URL); bỏ trường rỗng `Common/Inventec.Common/Inventec.Common.WebApiClient/Utils.cs:50`.
- Mã hóa thân JSON: `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:433`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:439`.
- Header token và mã ứng dụng: `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1073`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1077`; header tùy chỉnh `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1082`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:117`; xóa `Accept` `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1093`; IP `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1110`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1144`, nguồn IP `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1177`.
- Timeout: `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:45`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1094`.
- Kết nối mới mỗi lời gọi: `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:165`.

### 6.5 Nguồn cho 3.4 (giải mã, hợp nhất)

- Mã HTTP không thành công: `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:179`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:182`.
- Giải mã JSON nuốt lỗi: `Common/Inventec.Common/Inventec.Common.WebApiClient/Utils.cs:37`, `Common/Inventec.Common/Inventec.Common.WebApiClient/Utils.cs:41`.
- Gộp tham số chung: `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:318`, `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:322`, `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:325`; gọi tại `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:148`.
- `Success` chỉ dùng cho log: `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:88`.
- Màn hình đọc `Data`, `Param.Count`: `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:538`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:545`.

### 6.6 Nguồn cho 3.5 và 3.6 (lỗi, mất phiên)

- 404: `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:161`, `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:163`. 401: `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:165` đến `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:175`. Lỗi khác: `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:180`. Lỗi kết nối (bản đồng bộ): `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:183`, `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:188`. Bản bất đồng bộ: `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:397`, `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:402`.
- Chuỗi cố định và mặc định: `Common/Inventec.Common/Inventec.Common.Adapter/AdapterConfig.cs:28`, `Common/Inventec.Common/Inventec.Common.Adapter/AdapterConfig.cs:29`, `Common/Inventec.Common/Inventec.Common.Adapter/AdapterConfig.cs:30`, `Common/Inventec.Common/Inventec.Common.Adapter/AdapterConfig.cs:31`.
- Đăng ký hành động toàn cục: `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:44`; tại đăng nhập `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:187`, `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:587`.
- Hành động mất phiên: `HIS/HIS.Desktop.Control.Session/SessionManager.cs:38`, `HIS/HIS.Desktop.Control.Session/SessionManager.cs:67`; tắt chờ `HIS/HIS.Desktop.Control.Session/SessionManager.cs:72`; hộp thoại `HIS/HIS.Desktop.Control.Session/SessionManager.cs:73`; đăng xuất token `HIS/HIS.Desktop.Control.Session/SessionManager.cs:75`; khởi chạy lại `HIS/HIS.Desktop.Control.Session/SessionManager.cs:78`; cờ `HIS/HIS.Desktop.Control.Session/SessionManager.cs:79`; kết thúc tiến trình `HIS/HIS.Desktop.Control.Session/SessionManager.cs:85`.
- Kiểm tra phiên chỉ ghi log: `HIS/HIS.Desktop.Control.Session/SessionManager.cs:52`, `HIS/HIS.Desktop.Control.Session/SessionManager.cs:58`.
- Chuỗi hết phiên (vi): `Common/Inventec.Desktop/Inventec.Desktop.Common.LibraryMessage/MessageViResource.resx:181`.

### 6.7 Nguồn cho 3.7, 3.8, 3.9

- Thông báo: chọn nổi hay chặn `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/MessageManager.cs:71`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/MessageManager.cs:79`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/MessageManager.cs:87`; thời gian tự đóng `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/MessageManager.cs:30`; giữa màn hình `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/MessageManager.cs:224`.
- Chèn dòng kết quả `Common/Inventec.Desktop/Inventec.Desktop.Common.LibraryMessage/MessageUtil.cs:212`, `Common/Inventec.Desktop/Inventec.Desktop.Common.LibraryMessage/MessageUtil.cs:217`, `Common/Inventec.Desktop/Inventec.Desktop.Common.LibraryMessage/MessageUtil.cs:219`, chèn lên đầu `Common/Inventec.Desktop/Inventec.Desktop.Common.LibraryMessage/MessageUtil.cs:158`; ghép thông điệp và mã sự cố `Common/Inventec.Desktop/Inventec.Desktop.Common.LibraryMessage/MessageUtil.cs:198`, `Common/Inventec.Desktop/Inventec.Desktop.Common.LibraryMessage/MessageUtil.cs:202`.
- Chuỗi "Xử lý thành công"/"Xử lý thất bại": `Common/Inventec.Desktop/Inventec.Desktop.Common.LibraryMessage/MessageViResource.resx:175`, `Common/Inventec.Desktop/Inventec.Desktop.Common.LibraryMessage/MessageViResource.resx:178`.
- Chỉ báo chờ: ngưỡng `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:35`; hiện sau trễ `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:79`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:83`; tắt `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:193`; kiểm tra lại `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:240`. Cấu hình phát hành `HIS/HIS.Desktop/App.config:114`.
- Phân trang: `Start` = cỡ trang × (trang − 1) `Common/Inventec.UC/Inventec.UC.Pagging/PagingGrid.cs:185`; dựng tham số `Common/Inventec.UC/Inventec.UC.Pagging/UcPaging.cs:582`, `Common/Inventec.UC/Inventec.UC.Pagging/UcPaging.cs:583`, `Common/Inventec.UC/Inventec.UC.Pagging/UcPaging.cs:584`; cỡ trang mặc định `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:504`; luồng tải `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:507`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:512`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:528`; sắp xếp `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:532`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:533`; gọi kèm envelope `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:535`.

### 6.8 Nguồn cho 3.10 (timeout, retry, log)

- Timeout phát hành: `HIS/HIS.Desktop/App.config:59`.
- Thử lại một lần ở kênh tài khoản dịch vụ: `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumerWrapper.cs:193`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumerWrapper.cs:197`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumerWrapper.cs:205`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumerWrapper.cs:124`; khởi tạo SCN/HID `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:277`, `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:297`; dùng trong đăng ký khám `HIS/Plugins/HIS.Desktop.Plugins.Register/Register/ServiceRequestRegisterBehaviorBase.cs:809` (danh sách file dùng: `grep -rln --include='*.cs' -E 'ScnWrapConsumer|HidWrapConsumer' HIS UC`).
- Log: begin/end `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:164`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:191`; URL đầy đủ `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:176`; HTTP lỗi `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:181`; envelope bất thường `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:88`, `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:91`; `HIS00000` `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:111`; định dạng dòng log có tên người dùng `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:146`; tên người dùng gán khi nạp phiên `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:709`.

### 6.9 Nguồn cho section 4

- `ApiParam`: `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiParam.cs:29`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiParam.cs:33`.
- Trường `CommonParam` (suy từ cách dùng, định nghĩa ở DLL `Inventec.Core` trong `lib/`): `Start`/`Limit` `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:526`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:527`; `Count` `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:545`; `LanguageCode` `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:132`; `Messages`, `BugCodes`, `MessageCodes`, `Now` `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:322`, `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:323`, `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:324`, `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:325`; `HasException` `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:168`; hàm ghép `Common/Inventec.Desktop/Inventec.Desktop.Common.LibraryMessage/MessageUtil.cs:198`, `Common/Inventec.Desktop/Inventec.Desktop.Common.LibraryMessage/MessageUtil.cs:202`; constructor phân trang `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:528`.
- Mã ngôn ngữ sau đăng nhập: `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:560`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:838`.
- `ApiResultObject`: `Success` `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:88`; `Data`, `Param` `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:538`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:545`.
- Header token: dùng hằng `HeaderConstants.TOKEN_PARAM` của DLL `Inventec.Token.Core` (`Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1075`), giá trị hằng không có trong repo. Bằng chứng gián tiếp tên `TokenCode`: `HIS/Plugins/HIS.Desktop.Plugins.Library.MedicalExpenseGuarantee/Base/ApiConsumer.cs:75`, `Common/Inventec.Common/Inventec.Common.WSPubSub/PubSubClient.cs:122`.
- Header mã ứng dụng: `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1079`; bản sao hằng `ApplicationCode` trong module PACS `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/PACS/ApiConsumerRaw.cs:83`.
- Gán token cho kênh: `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:27` đến `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:45`; kênh SDA thứ hai `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:47`; gọi tại `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:567`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:841`.
- Kênh lười khởi tạo theo base URL: MOS `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:81`, EMR `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:64`, SDA `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:98`, ACS `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:115`, SAR `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:132`, MRS `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:149`, HTC `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:166`, LIS `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:183`, SCN `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:200`, HID `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:217`, TYT `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:234`, MCH `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:251`, RDCACHE `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:317`, QCS `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:334`, VVA `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:350`, MPS `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:367`, CRM `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:384`; `MosConsumerNoStore` `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:266`.
- Đọc cấu hình: file `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:33`, giá trị theo ngôn ngữ `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:35`; MOS `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:130`, SDA `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:138`, SAR `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:146`, MRS `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:154`, ACS `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:162`, FSS `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:170`, HTC `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:178`, LIS `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:186`, SCN `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:194`, EMR `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:202`, QCS `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:210`, HSSK `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:218`, HPS `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:226`, MCH `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:234`, CRM `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:49`, MPS `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:58`, VVA `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:66`, RDCACHE `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:74`, HID `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:98`, TYT `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:106`, PACS `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:114`. Tên khóa `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Keys.cs:28` đến `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Keys.cs:52`.
- PACS tự tạo kênh: `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/PACS/PacsApiConsumer.cs:37`. TOS: `UC/HIS.UC.FormType/ApiConsumerStore.cs:121`, khóa `UC/HIS.UC.FormType/Base/ConfigSystemStore.cs:35`. FSS truyền base URL trực tiếp: `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:207`.
- `TokenCodeStore`: ô lưu theo luồng `HIS/HIS.Desktop.ApiConsumer/TokenCodeStore.cs:29`, đọc `HIS/HIS.Desktop.ApiConsumer/TokenCodeStore.cs:34`. Chỉ tìm thấy một nơi ghi `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionYHCT/AssignPrescription/frmAssignPrescription__Process.cs:1866` và không thấy nơi đọc. Kênh dùng chung không lấy token từ đây.

Đếm lại số kênh dùng chung: `grep -c 'new Inventec.Common.WebApiClient.ApiConsumer(' HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs`.

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

- **Gọi đồng bộ trên tác vụ bất đồng bộ.** Bản đồng bộ chờ kết quả bằng `.Result` (`Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:177`). Nhờ vậy lỗi mạng và hết thời gian bị gói thành `AggregateException`, tạo ra thông điệp "Không kết nối được máy chủ". Bản bất đồng bộ dùng `await`, lỗi không bị gói nên rơi vào nhánh `Exception` và chỉ được log. Bản viết lại nên hợp nhất: mọi lỗi mạng và hết thời gian đều sinh cùng một thông điệp.
- **Base URL và URI tương đối.** `HttpClient.BaseAddress` ghép với URI tương đối theo quy tắc của `System.Uri`. Base URL cần kết thúc bằng `/` để không mất đoạn đường dẫn cuối ([Suy luận] theo hành vi chuẩn của `System.Uri`).
- **Chuỗi Base64 trên URL.** Client ghép chuỗi Base64 thô vào query (`Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:174`). Với `System.Uri`, các ký tự `+`, `/`, `=` được giữ nguyên ([Suy luận]). Thư viện HTTP khác có thể mã hóa thành `%2B`, `%2F`, `%3D`; cần thử với backend thật. Độ dài URL bị giới hạn bởi máy chủ web, nên filter lớn có thể thất bại.
- **Serializer.** Lời gọi đọc dùng Newtonsoft.Json qua `Utils.SerializeObject` (`Common/Inventec.Common/Inventec.Common.WebApiClient/Utils.cs:46`); lời gọi ghi dùng `PostAsJsonAsync` với formatter mặc định (`Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:439`). Cấu hình `JsonConvert.DefaultSettings` ở `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:82` bỏ qua vòng tham chiếu. Định dạng ngày giờ nghiệp vụ là số `long` (xem [11-data-conventions.md](11-data-conventions.md)), nên ít phụ thuộc serializer.
- **Không kiểm tra chứng thư HTTPS.** Khi base URL bắt đầu bằng `https://`, client gắn callback chấp nhận mọi chứng thư (`Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1120`). Khóa `Inventec.Common.WebApiClient.IsFixtWebException = 1` bật thêm TLS 1.1/1.2 (`Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1124`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1128`). Bản viết lại không nên giữ việc bỏ qua chứng thư. Đây là quyết định bảo mật cần đội vận hành xác nhận.
- **Lấy IP.** `GetIpLocal` thử đọc `HttpContext` (chỉ có ý nghĩa khi chạy trên web) rồi mới lấy IP card mạng (`Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1159`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1177`). Trên desktop chỉ nhánh cuối có tác dụng.
- **Trạng thái tĩnh.** Kênh dùng chung, mã ngôn ngữ, hành động mất phiên và tên người dùng cho log đều là biến `static`. Chúng là trạng thái toàn cục trong tiến trình, dùng chung giữa mọi module.
- **Đăng xuất bằng khởi động lại tiến trình.** `Process.Start(Application.ExecutablePath)` rồi `Process.GetCurrentProcess().Kill()` (`HIS/HIS.Desktop.Control.Session/SessionManager.cs:78`, `HIS/HIS.Desktop.Control.Session/SessionManager.cs:85`). Bản viết lại có thể quay về màn hình đăng nhập trong cùng tiến trình, miễn bảo đảm xóa sạch trạng thái phiên và cache.
- **Thông báo.** Thông báo nổi dùng `DevExpress.XtraBars.Alerter.AlertControl` (`Common/Inventec.Desktop/Inventec.Desktop.Common.Message/MessageManager.cs:215`); hộp thoại chặn dùng `XtraMessageBox` (`Common/Inventec.Desktop/Inventec.Desktop.Common.Message/MessageManager.cs:87`). Chuỗi thông báo hệ thống nằm trong `MessageViResource.resx` / `MessageEnResource.resx` / `MessageMyResource.resx` (vi, en, my).
- **Chỉ báo chờ.** Dùng `SplashScreenManager` với `frmWaitForm` (`Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:173`). Thư mục có thêm `Copy of WaitingManager.cs` và `Copy (2) of WaitingManager.cs`; tài liệu này chỉ dựa vào `WaitingManager.cs`.
- **Log lộ dữ liệu.** Mức Debug ghi URL đầy đủ chứa filter dạng Base64 (`Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:176`); dòng log có tên đăng nhập và họ tên (`Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:146`). Bản viết lại cần xem lại mức log để không ghi dữ liệu bệnh nhân.
- **Phụ thuộc DLL ngoài repo.** `Inventec.Core` (`CommonParam`, `ApiResultObject`, `FileHolder`) và `Inventec.Token.Core` (`HeaderConstants`, `TokenData`) là DLL dựng sẵn trong `lib/`. Bản viết lại cần lấy contract chính xác từ đội backend hoặc từ `lib/`.

## 8. Câu hỏi mở / suy luận chưa xác minh

- [Suy luận] Tên header token là `TokenCode`. Hằng `HeaderConstants.TOKEN_PARAM` nằm trong DLL `Inventec.Token.Core`. Cách xác minh: mở `lib/` hoặc bắt gói tin.
- [Suy luận] Tên header mã ứng dụng là `ApplicationCode`, dựa vào bản sao hằng trong module PACS. Bản gốc dùng hằng của DLL.
- [Suy luận] Tên khóa JSON của `CommonParam` và `ApiResultObject` trùng tên thuộc tính (`Start`, `Limit`, `Count`, `LanguageCode`, `Messages`, `BugCodes`, `MessageCodes`, `HasException`, `Now`, `Data`, `Success`, `Param`). Có thể còn trường khác mà client không dùng. Cần định nghĩa từ `lib/Inventec.Core`.
- [Suy luận] `Param.Now` là thời gian máy chủ; chưa rõ kiểu dữ liệu.
- Định dạng ghép của `GetMessage()` và `GetBugCode()` (dấu phân cách) chưa xác minh vì nằm trong DLL.
- [Suy luận] Base URL phải kết thúc bằng `/` để ghép đúng với URI tương đối (theo quy tắc ghép URL chuẩn của thư viện HTTP hiện tại).
- [Suy luận] Thư viện HTTP hiện tại giữ nguyên các ký tự `+`, `/`, `=` của chuỗi Base64 trên URL.
- [Suy luận] Ở bản bất đồng bộ, lỗi mạng và hết thời gian không bị gói lại nên chỉ được ghi log, không sinh thông điệp (suy từ ngữ nghĩa chờ bất đồng bộ của nền tảng; code chỉ cho thấy nhánh bắt lỗi).
- [Suy luận] Backend chấp nhận chuỗi Base64 không mã hóa URL trong tham số `param`, và có thể cũng chấp nhận bản đã mã hóa. Cần thử với backend.
- [Suy luận] Lời gọi ghi qua `PostAsJsonAsync` giữ cả trường rỗng (formatter mặc định), khác lời gọi đọc vốn bỏ trường rỗng.
- Kênh MPS và RDCACHE không được gán token trong `SetConsunmer`. Chưa rõ hai backend này có yêu cầu token hay không.
- HSSK và HPS có khóa base URL nhưng không có kênh trong `ApiConsumers`. Chưa tìm nơi dùng.
- `TokenCodeStore` có nơi ghi nhưng không thấy nơi đọc trong repo. Có thể là mã còn sót lại.
- [Suy luận] Phiên bản đọc luồng (`GetStrong`) dựa vào thư viện HTTP tự báo lỗi khi mã HTTP không thành công, nên 401 ở đây đi vào nhánh lỗi kết nối thay vì nhánh mất phiên. Cần thử thực tế.
- HTTP 404 được hiểu là "không kết nối được máy chủ". Một URI sai hoặc backend thiếu route cũng cho cùng thông điệp này, nên người dùng không phân biệt được. Cần quyết định có giữ hành vi này khi viết lại không.
- Lỗi HTTP 400/500 chỉ ghi log, người dùng chỉ thấy "Xử lý thất bại". Chưa rõ backend có trả thông điệp trong thân response lỗi hay không.
