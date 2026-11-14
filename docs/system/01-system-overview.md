# Tổng quan hệ thống

> Phạm vi: bối cảnh và thành phần của client HIS Desktop, các phân hệ nghiệp vụ · Nguồn chính: `HIS/HIS.Desktop/Program.cs`, `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs`, `HIS/HIS.Desktop.sln`, cây thư mục `HIS/`, `UC/`, `MPS/`, `Common/` · Mức xác minh: Một phần

## 1. Mục đích và phạm vi

File này cho cái nhìn đầu tiên về hệ thống: client nói chuyện với những hệ thống nào, bên trong client gồm những khối nào, và mã nguồn của từng khối nằm ở đâu.

Phạm vi:

- Sơ đồ bối cảnh: người dùng, client, các backend và các hệ thống ngoài.
- Sơ đồ thành phần bên trong client, cùng một luồng xuyên suốt từ lúc khởi động đến lúc gọi backend.
- Bảng ánh xạ thư mục với vai trò, số lượng module, mẫu in và thành phần UI dùng chung.
- Bảng phân hệ nghiệp vụ theo tiền tố module.

Ngoài phạm vi (có file riêng):

| Chủ đề | File |
|--------|------|
| Khởi động, đăng nhập, phiên, token | [02-bootstrap-login-session.md](02-bootstrap-login-session.md) |
| Phát hiện, mở, giải phóng module | [03-plugin-lifecycle.md](03-plugin-lifecycle.md) |
| Contract request/response, xử lý lỗi | [04-backend-communication.md](04-backend-communication.md) |
| Danh mục URI | [05-api-catalog-his.md](05-api-catalog-his.md), [05-api-catalog-others.md](05-api-catalog-others.md) |
| Cache danh mục nhiều tầng | [06-data-cache.md](06-data-cache.md) |
| Cấu hình | [07-configuration.md](07-configuration.md) |
| Luồng in | [08-print-pipeline.md](08-print-pipeline.md) |
| Tích hợp ngoài | [12-integrations.md](12-integrations.md) |
| Cài đặt, cập nhật, vận hành | [13-operations.md](13-operations.md) |

## 2. Khái niệm

Thuật ngữ dùng đúng như [00-index.md mục 5](00-index.md#5-thuật-ngữ): Shell, Module, Định danh module, Điểm vào module, Thành phần UI dùng chung, Thư viện nghiệp vụ dùng chung, Bộ xử lý mẫu in, Gói dữ liệu in, Lớp truy cập backend, Cache danh mục, Token phiên. Mã và vai trò của từng backend xem [00-index.md mục 5.3](00-index.md#53-các-backend-client-gọi-tới).

Thêm ba khái niệm chỉ dùng trong file này:

| Thuật ngữ | Định nghĩa |
|-----------|------------|
| Phân hệ nghiệp vụ | Nhóm module phục vụ một mảng công việc của bệnh viện: khám bệnh, dược, kho, viện phí… |
| Tiền tố module | Phần đầu định danh module, dùng để nhận ra module thuộc phân hệ nào |
| Kho cục bộ | Nơi lưu dữ liệu danh mục ngay trên máy trạm, giữa bộ nhớ của tiến trình và backend |

## 3. Đặc tả hành vi

### 3.1 Sơ đồ bối cảnh

Client là ứng dụng desktop cài trên máy trạm của bệnh viện. Người dùng là bác sĩ, điều dưỡng, dược sĩ, thu ngân và nhân viên hành chính. Dữ liệu nghiệp vụ được lấy qua các backend HTTP. Những thứ đã xác minh là có lưu trên máy trạm gồm cache danh mục, cấu hình, trạng thái control và log. Client không có cơ sở dữ liệu nghiệp vụ riêng [Suy luận: chưa rà hết module].

```mermaid
flowchart LR
    user(["Người dùng: bác sĩ, điều dưỡng, dược sĩ, thu ngân, hành chính"])
    client["Client HIS Desktop"]

    subgraph backends ["Các backend HTTP"]
        mos["MOS: nghiệp vụ bệnh viện"]
        acs["ACS: người dùng, phân quyền"]
        sda["SDA: danh mục, cấu hình dùng chung"]
        rep["SAR / MRS: báo cáo"]
        lis["LIS: xét nghiệm"]
        emr["EMR: bệnh án điện tử, ký số"]
        fss["FSS: lưu trữ file"]
        other["Các backend khác: HTC, SCN, HID, TYT, QCS, VVA, CRM, MCH, MPS..."]
    end

    rdcache["Máy chủ cache danh mục dùng chung"]
    aup["Máy chủ cập nhật phiên bản"]
    pubsub["Kênh thông báo đẩy"]
    bhyt["Cổng giám định BHYT"]
    localstore[("Kho cục bộ trên máy trạm")]
    printer["Máy in"]
    devices["Thiết bị: cổng nối tiếp, máy đo huyết áp, bảng ký"]

    user --> client
    client -->|"HTTP + token phiên"| backends
    client -->|"đọc danh mục, tùy cấu hình"| rdcache
    client -->|"kiểm tra phiên bản khi khởi động"| aup
    client <-->|"đăng ký kênh"| pubsub
    client -->|"tra cứu thẻ, lịch sử khám"| bhyt
    client <--> localstore
    client --> printer
    client <--> devices
```

Ghi chú:

- Vai trò MOS, LIS, EMR có bằng chứng từ tên URI và module. Vai trò của ACS, SDA, SAR, MRS, FSS là suy luận từ tên, xem [00-index.md mục 5.3](00-index.md#53-các-backend-client-gọi-tới).
- Máy chủ cache dùng chung chỉ được dùng khi bật cấu hình toàn viện tương ứng. Khi tắt, client gọi thẳng backend.
- Khi tra cứu thẻ BHYT, client truyền địa chỉ cổng và tài khoản lấy từ cấu hình toàn viện cho thư viện giám định. Thư viện này nằm ngoài repo, nên việc request có đi thẳng tới cổng mà không qua MOS hay không vẫn là [Suy luận].

### 3.2 Sơ đồ thành phần bên trong client

```mermaid
flowchart TB
    shell["Shell: khởi động, đăng nhập, chọn phòng, menu, tab"]

    subgraph modules ["Module nghiệp vụ"]
        mod["Module: điểm vào, bộ dựng, màn hình"]
        libmod["Thư viện nghiệp vụ dùng chung"]
    end

    uc["Thành phần UI dùng chung"]

    subgraph printing ["Khối in"]
        printlib["Thư viện in theo nghiệp vụ"]
        mps["Bộ xử lý mẫu in + template"]
    end

    subgraph infra ["Hạ tầng dùng chung"]
        access["Lớp truy cập backend"]
        cache["Cache danh mục: bộ nhớ, kho cục bộ"]
        cfg["Cấu hình: máy trạm, toàn viện, theo người dùng"]
        session["Phiên và token"]
        log["Ghi log"]
    end

    shell -->|"mở theo định danh module"| mod
    mod --> libmod
    mod --> uc
    mod --> printlib
    libmod --> printlib
    printlib --> mps
    mod --> access
    mod --> cache
    cache -->|"thiếu dữ liệu"| access
    mod --> cfg
    access --> session
    shell --> session
    shell --> cfg
    mps -->|"bản in, file ký"| out["Máy in / xem trước / EMR"]
    access -->|"HTTP"| be["Backend"]
```

| Khối | Trách nhiệm | Tài liệu chi tiết |
|------|-------------|-------------------|
| Shell | Nạp cấu hình máy trạm, kiểm tra cập nhật, đăng nhập, chọn phòng làm việc, dựng menu, mở module dạng cửa sổ hoặc tab | 02, 03 |
| Module | Một chức năng nghiệp vụ. Nhận định danh module và danh sách tham số, dựng màn hình | 03 |
| Thư viện nghiệp vụ dùng chung | Logic hoặc hộp thoại dùng lại giữa nhiều module, không có mục menu riêng | 03 |
| Thành phần UI dùng chung | Khối giao diện nhúng vào màn hình của module (chọn bệnh nhân, địa chỉ, mã bệnh…) | 10 |
| Thư viện in | Gom dữ liệu nghiệp vụ thành gói dữ liệu in rồi gọi bộ xử lý mẫu in | 08 |
| Bộ xử lý mẫu in | Mỗi mẫu in có một mã. Bộ xử lý đổ dữ liệu vào template, cho xem trước, in, xuất file hoặc gửi ký số | 08 |
| Lớp truy cập backend | Gửi request kèm token phiên và mã ứng dụng, nhận và mở gói kết quả | 04 |
| Cache danh mục | Giữ dữ liệu danh mục theo kiểu dữ liệu, gồm ba tầng: bộ nhớ, kho cục bộ, backend | 06 |
| Cấu hình | Ba lớp: máy trạm, toàn viện, theo người dùng | 07 |

### 3.3 Luồng xuyên suốt: khởi động → mở module → gọi backend

```mermaid
sequenceDiagram
    autonumber
    participant U as Người dùng
    participant S as Shell
    participant UP as Máy chủ cập nhật
    participant M as Module
    participant C as Cache danh mục
    participant A as Lớp truy cập backend
    participant B as Backend

    U->>S: Chạy ứng dụng
    S->>S: Đóng phiên bản cũ đang chạy, khởi tạo ngôn ngữ, giao diện
    S->>S: Nạp cấu hình máy trạm
    alt Có địa chỉ máy chủ cập nhật
        S->>UP: Hỏi phiên bản
        UP-->>S: Phiên bản mới (nếu có)
        S->>S: Chạy chương trình cập nhật
    else Không có địa chỉ
        S->>S: Ghi log, bỏ qua bước cập nhật
    end
    S->>U: Màn hình đăng nhập
    U->>S: Tài khoản, mật khẩu
    S->>A: Phát token phiên cho mọi kết nối backend
    U->>S: Chọn mục menu
    S->>M: Mở module theo định danh, kèm tham số
    M->>C: Lấy danh mục cho combo
    alt Có trong bộ nhớ hoặc kho cục bộ
        C-->>M: Dữ liệu
    else Chưa có
        C->>A: Gọi API danh mục
        A->>B: HTTP
        B-->>A: Kết quả
        A-->>C: Dữ liệu
        C-->>M: Dữ liệu (đồng thời lưu lại)
    end
    M->>A: Gọi API nghiệp vụ
    A->>B: HTTP kèm token phiên
    B-->>A: Dữ liệu + tham số chung
    A-->>M: Kết quả
    M->>U: Hiển thị kết quả, thông báo
```

Xử lý lỗi ở mức tổng quan:

| Tình huống | Hành vi | Chi tiết |
|------------|---------|----------|
| Lỗi bất kỳ trong quá trình khởi động | Bắt chung, ghi log mức lỗi kèm thời điểm, ứng dụng dừng khởi động | 02 |
| Không cấu hình địa chỉ máy chủ cập nhật | Ghi log thông tin, bỏ qua kiểm tra phiên bản, chạy tiếp | 13 |
| Kết quả gọi backend có cờ lỗi | Module chuyển tham số chung cho bộ xử lý phiên. Bộ xử lý này hiện chỉ ghi log cảnh báo | 02, 04 |
| Mất token phiên | Có một đường xử lý tập trung riêng cho mất token. Hành vi cụ thể (thông báo, đăng nhập lại) [Suy luận: chưa đọc] | 02 |
| Lấy danh mục thất bại | Ghi log mức lỗi, module nhận về "không có dữ liệu" | 06 |
| Không tìm thấy module theo định danh | [Suy luận: chưa xác minh] | 03 |

## 4. Contract dữ liệu / giao diện

Mục này chỉ liệt kê ranh giới giữa các khối. Cấu trúc chi tiết nằm ở file chuyên đề.

| Ranh giới | Đầu vào | Đầu ra | Chi tiết |
|-----------|---------|--------|----------|
| Shell → Module | Định danh module (chuỗi duy nhất), thông tin phòng làm việc, danh sách tham số tùy ý (dữ liệu, hàm gọi lại) | Màn hình đã dựng, hoặc rỗng nếu lỗi | 03 |
| Module → Lớp truy cập backend | URI tương đối, backend đích, bộ lọc hoặc thân request, tham số chung | Gói kết quả gồm dữ liệu và tham số chung (phân trang, thông báo lỗi) | 04 |
| Lớp truy cập backend → Backend | Request HTTP với địa chỉ gốc từ cấu hình máy trạm, kèm token phiên và mã ứng dụng ở header | Response HTTP chứa gói kết quả | 04 |
| Module → Cache danh mục | Kiểu dữ liệu danh mục, có thể kèm bộ lọc | Danh sách bản ghi | 06 |
| Module / Thư viện in → Bộ xử lý mẫu in | Mã mẫu in, gói dữ liệu in, thông tin ký số (tùy chọn) | Bản xem trước, lệnh in, file xuất hoặc tài liệu gửi ký | 08 |

Các kết nối backend: client giữ một kết nối logic cho mỗi mã backend. Danh sách mã xem [00-index.md mục 5.3](00-index.md#53-các-backend-client-gọi-tới). Ngoài các mã đó, client còn có:

| Kết nối | Khác biệt |
|---------|-----------|
| Máy chủ cache danh mục dùng chung | Địa chỉ riêng trong cấu hình máy trạm. Chỉ dùng cho một số danh mục khi bật cấu hình toàn viện |
| Kết nối MOS không lưu trạng thái | Tạo mới mỗi lần dùng, lấy token phiên hiện tại tại thời điểm gọi |
| Kết nối SCN và HID dạng bọc | Tự đăng nhập bằng địa chỉ và tài khoản riêng trong cấu hình máy trạm, không dùng token phiên của người dùng |
| Máy chủ cập nhật | Tạo trước khi đăng nhập, chỉ mang mã ứng dụng |

## 5. Quy tắc và bất biến

1. Địa chỉ gốc của mọi backend lấy từ cấu hình máy trạm, không viết cố định trong mã.
2. Sau khi đăng nhập, cùng một token phiên được gán cho mọi kết nối backend thông thường trong một bước. Ngoại lệ: kết nối máy chủ cache dùng chung, kết nối backend MPS và kết nối bọc SCN/HID không nhận token ở bước này.
3. Mọi request qua lớp truy cập backend mang token phiên và mã ứng dụng ở header.
4. Mỗi module có một định danh duy nhất. Shell tìm và mở module theo định danh đó, không theo vị trí trong menu.
5. Mỗi mẫu in có một mã. Bộ xử lý mẫu in được nạp động từ một thư mục cấu hình và tra theo mã. Thêm mẫu in không cần sửa shell.
6. Dữ liệu danh mục đọc qua cache. Dữ liệu nghiệp vụ (có phân trang) gọi thẳng backend qua lớp truy cập backend. Đây là quy ước dự án, chưa kiểm trên toàn bộ module.
7. Kho cục bộ chỉ lưu những kiểu danh mục có khai báo trong danh sách giám sát cache. Kiểu không khai báo chỉ nằm trong bộ nhớ.
8. Client không giữ dữ liệu nghiệp vụ lâu dài trên máy trạm. Thứ được lưu cục bộ là cache danh mục, cấu hình, trạng thái control và log [Suy luận: chưa rà hết module].

## 6. Hiện thực hiện tại (C#)

### 6.1 Nguồn cho từng khẳng định

| Khẳng định | Mục | Nguồn |
|------------|-----|-------|
| Người dùng mục tiêu | 3.1 | `CLAUDE.md:5` |
| Điểm vào ứng dụng | 3.3 | `HIS/HIS.Desktop/Program.cs:137` |
| Shell đăng ký sự kiện nạp module động | 3.2 | `HIS/HIS.Desktop/Program.cs:143`, `Common/Inventec.Desktop/Inventec.Desktop.Core/PluginManager.cs:39` |
| Đóng phiên bản cũ, khởi tạo ngôn ngữ, giao diện | 3.3 | `HIS/HIS.Desktop/Program.cs:151`, `HIS/HIS.Desktop/Program.cs:155` |
| Nạp cấu hình máy trạm trước đăng nhập | 3.3 | `HIS/HIS.Desktop/Program.cs:161`, `HIS/HIS.Desktop/Program.cs:162` |
| Kiểm tra cập nhật khi có địa chỉ, bỏ qua khi không có | 3.3 | `HIS/HIS.Desktop/Program.cs:167`, `HIS/HIS.Desktop/Program.cs:170`, `HIS/HIS.Desktop/Program.cs:174`, `HIS/HIS.Desktop/Program.cs:180` |
| Chạy vòng đời ứng dụng (đăng nhập → màn hình chính) | 3.3 | `HIS/HIS.Desktop/Program.cs:200`, `HIS/HIS.Desktop/Modules/Main/MyApplicationContext.cs:30` |
| Lỗi khởi động bắt chung và ghi log | 3.3 | `HIS/HIS.Desktop/Program.cs:203`, `HIS/HIS.Desktop/Program.cs:205` |
| Phát token cho mọi kết nối trong một bước | 3.3, 5.2 | `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:27`, `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:31`, `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:45`, `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:47` |
| Kết nối MOS không lưu trạng thái | 4 | `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:261`, `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:266` |
| Kết nối bọc SCN/HID tự đăng nhập bằng tài khoản riêng | 4, 5.2 | `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:271`, `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:282`, `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:291`, `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:302` |
| Kết nối máy chủ cache dùng chung, kết nối MPS | 4, 5.2 | `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:311`, `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:317`, `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:361`, `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:367` |
| Kết nối máy chủ cập nhật chỉ mang mã ứng dụng | 4 | `HIS/HIS.Desktop/Program.cs:169` |
| Địa chỉ backend lấy từ cấu hình máy trạm | 4, 5.1 | `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:74` (cache dùng chung), `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:130` (MOS), `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:170` (FSS), `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:202` (EMR) |
| Header token phiên và mã ứng dụng | 4, 5.3 | `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1075`, `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1079` |
| Gói kết quả gồm dữ liệu + tham số chung | 4 | `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:50`, `Common/Inventec.Common/Inventec.Common.Adapter/AdapterBase.cs:138` |
| Mở module theo định danh | 3.2, 5.4 | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1306`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:1314`, `HIS/HIS.Desktop.ModuleExt/PluginInstanceBehavior.cs:48` |
| Bộ xử lý phiên chỉ ghi log cảnh báo khi có cờ lỗi | 3.3 | `HIS/HIS.Desktop.Control.Session/SessionManager.cs:52`, `HIS/HIS.Desktop.Control.Session/SessionManager.cs:58` |
| Đường xử lý mất token tập trung | 3.3 | `HIS/HIS.Desktop.Control.Session/SessionManager.cs:38`, `HIS/HIS.Desktop.Control.Session/SessionManager.cs:67` |
| Phát token sau đăng nhập | 3.3 | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:251`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:841` |
| Cache tầng bộ nhớ, khóa theo kiểu dữ liệu | 3.2, 4 | `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:37` |
| Đọc kho cục bộ, thiếu thì gọi API rồi ghi lại | 3.3, 5.7 | `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:313`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:317`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:326`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:335` |
| Lỗi lấy danh mục ghi log, trả về không có dữ liệu | 3.3 | `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:341`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:345`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:347` |
| Loại kho cục bộ chọn theo cấu hình người dùng | 3.1 | `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:711`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:714`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:42` |
| Máy chủ cache dùng chung bật theo cấu hình toàn viện | 3.1, 4 | `HIS/HIS.Desktop.LocalStorage.BackendData/Base/HisConfigKeys.cs:31`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:82` |
| Bộ xử lý mẫu in nạp động từ thư mục, tra theo mã | 3.2, 5.5 | `MPS/MPS/MpsPrinter.cs:72`, `MPS/MPS/MpsPrinter.cs:80`, `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:187`, `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:196`, `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:198` |
| Mẫu in gửi ký số EMR | 3.2 | `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:292` |
| In ra máy in | 3.1 | `Common/Inventec.Common/Inventec.Common.FlexCelPrint/frmSetupPrintPreview__Plus_Print.cs:107` |
| Tra cứu BHYT: địa chỉ cổng và tài khoản lấy từ cấu hình toàn viện | 3.1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:172`, `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:191`, `HIS/Plugins/HIS.Desktop.Plugins.Library.RegisterConfig/BHXHLoginCFG.cs:30` |
| Kênh thông báo đẩy | 3.1 | `HIS/HIS.Desktop.LocalStorage.PubSub/PubSubProcessor.cs:53` |
| Thiết bị: cổng nối tiếp | 3.1 | `Common/Inventec.Common/Inventec.Common.Rs232/Connector.cs:30` |
| Thiết bị: máy đo huyết áp qua dịch vụ cục bộ | 3.1 | `HIS/Plugins/HIS.Desktop.Plugins.Library.ConnectBloodPressure/Service References/ConnectService/Reference.cs:48` |
| Thiết bị: bảng ký | 3.1 | `HIS/Plugins/HIS.Desktop.Plugins.EmrSigner/EmrSignerForm.cs:1435` |
| Lưu trữ file FSS | 3.1 | `Common/Inventec.Fss.Client/Inventec.Fss.Client/FileUpload.cs:28` |
| Quy ước danh mục qua cache, nghiệp vụ gọi thẳng | 5.6 | `.claude/rules/coding_rules.md:583` |

### 6.2 Ánh xạ thư mục ↔ vai trò

Ba repo phải nằm cùng cấp: `hisnguonmo/` (repo này), `lib/` (EFMODEL, thư viện đóng đã build) và `common/` (BHYT, ký số, WCF). Nguồn: `CLAUDE.md:18`–`CLAUDE.md:21`. Workspace hiện tại chỉ có `hisnguonmo/`.

| Thư mục | Khối (mục 3.2) | Ghi chú |
|---------|----------------|---------|
| `HIS/HIS.Desktop/` | Shell | `Program.cs`, `Modules/Login`, `Modules/Main`, `App.config` |
| `HIS/HIS.Desktop.ApiConsumer/` | Lớp truy cập backend | `ApiConsumers.cs` và các `*RequestUriStore.cs` |
| `HIS/HIS.Desktop.LocalStorage.BackendData/` | Cache danh mục | `BackendDataWorker` |
| `HIS/Plugins/HIS.Desktop.Library.CacheClient/` | Cache danh mục (kho cục bộ) | SQLite (`Sqlites/`), Redis cục bộ (`Redis/`), ControlState |
| `HIS/HIS.Desktop.LocalStorage.ConfigSystem/`, `.HisConfig/`, `.ConfigApplication/`, `.LisConfig/`, `.EmrConfig/`, `.SdaConfigKey/` | Cấu hình | Ba lớp cấu hình, xem 07 |
| `HIS/HIS.Desktop.LocalStorage.LocalData/`, `.Location/`, `.Branch/`, `.PubSub/`… | Hạ tầng dùng chung | Biến toàn cục, đường dẫn cài đặt, chi nhánh, kênh đẩy |
| `HIS/HIS.Desktop.ModuleExt/` | Shell | Mở module, tab, phòng làm việc (`PluginInstanceBehavior`, `TabWorker`, `WorkPlaceWorker`) |
| `HIS/HIS.Desktop.Utility/` | Hạ tầng dùng chung | Lớp nền màn hình (`HIS/HIS.Desktop.Utility/FormBase.cs:50`, `HIS/HIS.Desktop.Utility/UserControlBase.cs:47`) |
| `HIS/HIS.Desktop.Common/` | Hạ tầng dùng chung | `BusinessBase`, `Delegate.cs` cho giao tiếp liên module |
| `HIS/HIS.Desktop.Control.Session/` | Phiên và token | `SessionManager` |
| `HIS/HIS.Desktop.Print/` | Khối in | Mã loại in, khóa dùng chung |
| `HIS/HIS.Desktop.LibraryMessage/` | Hạ tầng dùng chung | Thông báo dùng chung đa ngôn ngữ, xem 09 |
| `HIS/HIS.Desktop.XmlCacheMonitor/`, `HIS/HIS.Desktop.XmlRamMonitor/` | Cache danh mục | Danh sách kiểu được giám sát cache |
| `HIS/Plugins/` | Module, Thư viện nghiệp vụ dùng chung | Xem 6.3 |
| `UC/` | Thành phần UI dùng chung | `HIS.UC.*` chiếm đa số |
| `MPS/MPS/` | Khối in | `MpsPrinter` là điểm vào in |
| `MPS/MPS.ProcessorBase/` | Khối in | `AbstractProcessor`, `ProcessorFactory`, nghiệp vụ ký EMR |
| `MPS/MPS.Processor/` | Khối in | Mỗi mẫu in một cặp project: bộ xử lý và `.PDO` |
| `Common/Inventec.Common/` | Hạ tầng dùng chung | 48 thư mục: HTTP client (`WebApiClient`), adapter, logging, in FlexCel, SQLite, Redis, QR BHYT, RS232… |
| `Common/Inventec.Desktop/` | Shell, hạ tầng | 27 thư mục: lõi nạp module (`Inventec.Desktop.Core`), token, ngôn ngữ, module hệ thống (đổi mật khẩu, cập nhật…) |
| `Common/Inventec.UC/` | Thành phần UI dùng chung | 24 thư mục, gồm `Inventec.UC.Login` |
| `Common/Inventec.Aup.Client/` | Shell | Kiểm tra và chạy cập nhật phiên bản |
| `Common/Inventec.Fss.Client/` | Lớp truy cập backend | Upload, download, xóa file trên FSS |
| `Common/Inventec.WCF/`, `Common/Inventec.DicomViewer/`, `Common/Inventec.DrawTools/`, `Common/Inventec.Speech/`, `Common/Inventec.VoiceCommand/`, `Common/Inventec.CustomControls/`, `Common/HIS.Common.Treatment/` | Tiện ích riêng | Vai trò suy ra từ tên [Suy luận] |

### 6.3 Số lượng (ảnh chụp lúc viết, chạy ở gốc repo)

| Đối tượng | Số | Lệnh đếm | Diễn giải |
|-----------|----|----------|-----------|
| Mục trong `HIS/Plugins` | 1047 | `ls HIS/Plugins \| wc -l` | Gồm 3 file `.docx` và thư mục `docs/`. `ls` không liệt kê thư mục ẩn `.claude/` |
| Thư mục module thực tế | 1043 | `find HIS/Plugins -mindepth 1 -maxdepth 1 -type d \| wc -l` (ra 1045) trừ `docs` và `.claude` | |
| — `HIS.Desktop.Plugins.*` | 944 | `ls HIS/Plugins \| grep -c '^HIS\.Desktop\.Plugins\.'` | Trong đó 45 thư viện nghiệp vụ dùng chung |
| — `HIS.Desktop.Plugins.Library.*` | 45 | `ls HIS/Plugins \| grep -c '^HIS\.Desktop\.Plugins\.Library\.'` | 12 trong số đó là thư viện in `Library.Print*` |
| — `EMR` / `TYT` / `SAR` / `SDA` / `ACS` / `LIS` `.Desktop.Plugins.*` | 20 / 16 / 15 / 13 / 13 / 12 | `ls HIS/Plugins \| awk -F. '{print $1"."$2"."$3}' \| sort \| uniq -c` | |
| — `VVA` / `SCN` / `QCS` / `HID` `.Desktop.Plugins.*` | 1 mỗi loại | như trên | |
| — Tên lệch quy ước | 6 | `ls HIS/Plugins \| grep -vE '^(HIS\|EMR\|TYT\|SAR\|SDA\|ACS\|LIS\|VVA\|SCN\|QCS\|HID)\.Desktop\.Plugins\.' \| grep -v -e '^docs$' -e '\.docx$' \| wc -l` | `HIS.Desktop.Library.CacheClient`, `HIS.Desktop.Modules.Plugin`, `HIS.Desktop.plugins.EventLog`, `HIS.UC.CashierRoomDepartment`, `HisServiceConsult`, `LisSampleCondition` |
| Mục trong `MPS/MPS.Processor` | 832 | `ls MPS/MPS.Processor \| wc -l` | Toàn bộ là thư mục |
| — Mã mẫu in khác nhau | 416 | `ls MPS/MPS.Processor \| grep -ioE 'mps[0-9]+' \| tr a-z A-Z \| sort -u \| wc -l` | 415 thư mục `.PDO`, 417 thư mục còn lại; có tên lệch hoa thường và tiền tố `MRS.Processor.*` |
| Mục trong `UC` | 138 | `ls UC \| wc -l` | 137 thư mục và 1 file `HIS.UC.sln`. 128 thư mục `HIS.UC.*` |
| Project trong `HIS/HIS.Desktop.sln` | 619 mục | `grep -c '^Project(' HIS/HIS.Desktop.sln` | 569 `.csproj`, 50 thư mục solution. 459 project nằm dưới `Plugins\`, 79 project nằm ngoài `HIS/` |

Solution `HIS/HIS.Desktop.sln` không phải danh sách đầy đủ. Nó chỉ chứa khoảng 459 trong số 1043 thư mục module. Có 13 project trỏ tới đường dẫn không có trên đĩa, phần lớn thuộc repo `common/` (ví dụ `..\..\common\SHAREUTIL\Inventec.Common\Inventec.Common.SignLibrary`, `..\..\common\HISUTIL\His.Bhyt\His.Bhyt.ExportXml`, `..\SAR\Plugins\SAR.Desktop.Plugins.SarReportType`). Muốn biết module nào tồn tại thì xem cây thư mục, không dựa vào solution.

### 6.4 Phân hệ nghiệp vụ theo tiền tố

Các hàng 1–10 lấy từ `CLAUDE.md:107`–`CLAUDE.md:118`. Cột "Số thư mục" đếm thư mục `HIS.Desktop.Plugins.<Tiền tố>*` (không tính `Library.*`), bằng lệnh `ls HIS/Plugins | sed -n 's/^HIS\.Desktop\.Plugins\.//p' | grep -v '^Library\.' | grep -c '^<Tiền tố>'`. Một module có thể phục vụ nhiều phân hệ, và tên chứa tiền tố ở giữa (ví dụ `HisExpMest…`) không được tính, nên đây chỉ là con số định hướng.

| # | Phân hệ | Tiền tố | Số thư mục |
|---|---------|---------|-----------|
| 1 | Khám bệnh | `Treatment*`, `Exam*`, `Execute*` | 17 + 5 + 5 |
| 2 | Dược | `Medicine*`, `Prescription*`, `Dispense*` | 13 + 1 + 2 |
| 3 | Dịch vụ, chỉ định | `Service*`, `Assign*`, `Request*` | 19 + 14 + 2 |
| 4 | Kho | `ExpMest*`, `ImpMest*`, `MediStock*` | 16 + 7 + 7 |
| 5 | Viện phí | `Cashier*`, `Transaction*`, `Bill*` | 1 + 22 + 1 |
| 6 | Giường, khoa, phòng | `Bed*`, `Room*`, `Department*` | 7 + 4 + 2 |
| 7 | Bệnh án điện tử | `EMR.Desktop.Plugins.*` | 20 |
| 8 | Xét nghiệm | `LIS.Desktop.Plugins.*` | 12 |
| 9 | Phân quyền | `ACS.Desktop.Plugins.*` | 13 |
| 10 | In ấn | `MPS.Processor.Mps*` | 416 mã mẫu in |

Tiền tố có trên đĩa nhưng bảng trong `CLAUDE.md` không liệt kê:

| Tiền tố | Số thư mục | Vai trò |
|---------|-----------|---------|
| `His*` | 334 | Nhóm lớn nhất, phần lớn là quản lý danh mục (`HisAccidentBodyPart`, `HisBranch`, `HisMachine`…) [Suy luận từ tên] |
| `CallPatient*` | 23 | Gọi bệnh nhân theo phòng, quầy [Suy luận từ tên] |
| `Lis*` (trong `HIS.Desktop.Plugins`) | 16 | Xét nghiệm phía HIS |
| `Register*` | 8 | Tiếp đón, đăng ký khám |
| `Emr*` (trong `HIS.Desktop.Plugins`) | 7 | Bệnh án điện tử phía HIS |
| `Ksk*` | 6 | Khám sức khỏe [Suy luận từ tên] |
| `Report*` | 5 | Báo cáo |
| `ExportXml*` | 5 | Xuất XML giám định BHYT |
| `Bid*` | 4 | Thầu thuốc, vật tư [Suy luận từ tên] |
| `TYT.Desktop.Plugins.*` | 16 | Trạm y tế [Suy luận từ tên] |
| `SAR.Desktop.Plugins.*` | 15 | Báo cáo |
| `SDA.Desktop.Plugins.*` | 13 | Danh mục và cấu hình dùng chung |
| `VVA`, `SCN`, `QCS`, `HID` `.Desktop.Plugins.*` | 1 mỗi loại | Chưa rõ |

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

### 7.1 Điểm gắn nền tảng

| Thành phần | Cơ chế hiện tại | Lưu ý khi chuyển đổi |
|-----------|-----------------|----------------------|
| Nạp module | MEF qua `Inventec.Desktop.Core.PluginManager`. Mỗi module là một assembly có `[ExtensionOf]` | Cần một cơ chế đăng ký module theo định danh: registry tĩnh, plugin động hoặc route. Giữ nguyên định danh module vì backend ACS phân quyền theo nó [Suy luận] |
| Giao diện | WinForms + DevExpress 15.2.9; màn hình kế thừa `FormBase` / `UserControlBase` | Hành vi dùng chung của lớp nền (icon, phím tắt, giải phóng bộ nhớ, ControlState) phải được dựng lại. Xem 10 |
| Bộ xử lý mẫu in | Mỗi mẫu là một DLL trong thư mục `MPS.Processor.Instance.Dll.Folder`, nạp bằng `Assembly.LoadFrom` | Template Excel (FlexCel) và Word (RichEdit) là tài sản dùng lại được. Bộ xử lý phải viết lại. Xem 08 |
| Kho cục bộ | `CacheType` = 1 thì dùng SQLite, = 2 thì dùng dịch vụ Redis cài trên máy trạm | Có thể chọn một kho nhúng duy nhất. Xem 06 |
| Cấu hình máy trạm | `App.config` (`HIS.exe.config`) | Danh sách khóa xem 07 |
| Kết nối máy đo huyết áp | WCF client tới một dịch vụ cục bộ | Cần contract của dịch vụ đó. Xem 12 |
| Cập nhật phiên bản | `Inventec.AUS.exe` / `Inventec.AutoUpdater.exe` trong `Integrate/` | Xem 13 |
| Thư viện ngoài repo | `lib/` (EFMODEL, `IMSys.DbConfig`, DLL dựng sẵn) và `common/` (`His.Bhyt.*`, `Inventec.Common.SignLibrary`, `CPA.WCFClient.*`) | Contract thực thể và hằng số chỉ suy ra được từ cách code dùng chúng, cho tới khi có `lib/` |

### 7.2 Thư viện bên thứ ba

Nguồn: `README.md:18`–`README.md:39`. Phân loại theo vai trò, mỗi thư viện ghi một lần theo vai trò chính.

| Vai trò | Thư viện | Loại giấy phép |
|---------|----------|----------------|
| Giao diện | DevExpress 15.2.9, Telerik UI 2019.3 | Nguồn đóng |
| In ấn, báo cáo Excel | FlexCel 5.7.6.0 (README ghi "FlexCell") | Nguồn đóng |
| Văn bản Word | Aspose.Words 11.1 | Nguồn đóng |
| PDF | EO.Pdf (chuyển nội dung site tích hợp sang PDF), itextsharp | Đóng / AGPL |
| Hiển thị web nhúng | EO.WebBrowser | Nguồn đóng |
| Barcode | BarTender 10.1.0 | Nguồn đóng |
| Bảng ký | STPadLibNet (signotec) | Nguồn đóng |
| Mật mã, ký số, JWT | BouncyCastle, Microsoft.IdentityModel.JsonWebTokens, System.IdentityModel.Tokens.Jwt | Mở |
| Ảnh, âm thanh | DirectX.Capture, AForge, NAudio | Mở |
| Tuần tự hóa | Newtonsoft.Json, MessagePack | Mở |
| Log | log4net | Apache |
| Mô hình dữ liệu | EntityFramework (client chỉ dùng kiểu EFMODEL) | Mở |
| Thông tin hệ điều hành | Osinfo | Mở |

Khi chuyển đổi, nhóm nguồn đóng (giao diện, FlexCel, Aspose, EO, BarTender, STPad) là nơi phải tìm thay thế. Định dạng template in (Excel, Word) quyết định thư viện thay thế cho FlexCel và Aspose.

## 8. Câu hỏi mở / suy luận chưa xác minh

- **Tên header token.** Code gắn header bằng `HeaderConstants.TOKEN_PARAM` và `HeaderConstants.APPLICATION_CODE_PARAM` (`Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1075`). Lớp `HeaderConstants` không có trong `Common/` mà có lẽ nằm trong `lib/`. `CLAUDE.md` ghi tên header là `TokenCode` nhưng chưa đối chiếu được với code.
- **Vai trò các backend chưa rõ** (HTC, SCN, HID, TYT, QCS, VVA, CRM, MCH, HSSK, HPS, MPS). Xem [00-index.md mục 7](00-index.md#7-câu-hỏi-mở).
- **Nguồn danh sách module của shell.** Shell tra `GlobalVariables.currentModuleRaws` theo định danh (`HIS/HIS.Desktop/Modules/Main/frmMain.cs:1306`), nhưng danh sách này được nạp từ đâu (ACS hay quét DLL) chưa xác minh. Để lại cho [03-plugin-lifecycle.md](03-plugin-lifecycle.md).
- **Hành vi khi mất token.** `SessionManager.ProcessTokenLost` hiện chỉ ghi log cảnh báo (`HIS/HIS.Desktop.Control.Session/SessionManager.cs:52`). Đường `ActionLostToken` → `ProcessTokenLostBase` (`HIS/HIS.Desktop.Control.Session/SessionManager.cs:38`) chưa được đọc, cũng chưa rõ ai gọi nó. Cần xác minh ở [02-bootstrap-login-session.md](02-bootstrap-login-session.md).
- **Hành vi khi không tìm thấy module** theo định danh: chưa đọc.
- **Định danh module và phân quyền ACS.** Mục 7.1 cho rằng ACS phân quyền theo định danh module, nên bản viết lại phải giữ nguyên định danh. Điều này mới suy ra từ tên và chưa xác minh.
- **Đường đi của request giám định BHYT.** `ApiInsuranceExpertise` (`His.Bhyt.InsuranceExpertise`) nằm trong repo `common/`, không có trong workspace. Chưa biết thư viện này gọi thẳng cổng BHXH hay đi qua một proxy.
- **Client không có cơ sở dữ liệu nghiệp vụ riêng** (mục 3.1): chưa rà hết module.
- **Thư mục tên lệch quy ước** (`HisServiceConsult`, `LisSampleCondition`, `HIS.UC.CashierRoomDepartment`, `HIS.Desktop.Modules.Plugin`): chưa rõ còn được build và nạp hay không.
- **Số liệu trong `CLAUDE.md` mục 1 đã cũ.** File ghi 1001 plugin, 802 MPS processor, 134 UC, 41 Library plugin. Đếm thực tế ở mục 6.3: 1043 thư mục module, 832 thư mục MPS (416 mã mẫu in), 137 thư mục UC, 45 thư viện nghiệp vụ dùng chung.
- **Vai trò của `Common/Inventec.WCF`, `Inventec.DicomViewer`, `Inventec.DrawTools`, `Inventec.Speech`, `Inventec.VoiceCommand`, `HIS.Common.Treatment`** chỉ suy ra từ tên.
- **Vai trò phân hệ** của các tiền tố gắn `[Suy luận từ tên]` ở mục 6.4.
- **Phạm vi lưu cục bộ** (quy tắc 5.8) chưa rà hết module: có thể có module ghi file nghiệp vụ ra máy trạm.
- **Thiết bị khác** (camera, máy xét nghiệm) chưa tìm được bằng chứng trong code nên chưa đưa vào sơ đồ bối cảnh.
