# Cache dữ liệu danh mục

> Phạm vi: cache dữ liệu danh mục nhiều tầng (RAM, kho cục bộ, kho chia sẻ), khóa cache, nạp, đồng bộ định kỳ, kênh thông báo thay đổi, vô hiệu hóa, đồng thời · Nguồn chính: `HIS/HIS.Desktop.LocalStorage.BackendData/`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/`, `HIS/HIS.Desktop/Modules/Main/`, `HIS/HIS.Desktop.LocalStorage.PubSub/` · Mức xác minh: Một phần (tệp khai báo `CacheMonitorConfig.xml`/`RamMonitorConfig.xml` và tiến trình đồng bộ ngoài `HLS.WCFClient.exe` không có trong repo; URI của kho chia sẻ nằm trong DLL ở `lib/`)

## 1. Mục đích và phạm vi

File này đặc tả cách client giữ dữ liệu danh mục (phòng, khoa, đối tượng bệnh nhân, loại thuốc, dịch vụ, giá dịch vụ, địa giới hành chính...) để màn hình không phải gọi backend mỗi lần cần. Bản viết lại phải giữ đúng thứ tự tra cứu, điều kiện ghi, điều kiện vô hiệu hóa và các bất biến ở section 3–5, vì rất nhiều điểm gọi trong module dựa vào chúng (lệnh tra cứu ở 4.8).

Không thuộc phạm vi:

- Cách gửi request và giải mã response: xem [04-backend-communication.md](04-backend-communication.md).
- Cách nạp các lớp cấu hình (HisConfig, ConfigApplication, `App.config`): xem [07-configuration.md](07-configuration.md).
- Danh sách URI cụ thể của từng backend: xem [05-api-catalog-his.md](05-api-catalog-his.md) và [05-api-catalog-others.md](05-api-catalog-others.md).
- Trạng thái control ghi nhớ (`ControlStateWorker`), dù nằm cùng thư viện với kho cục bộ.
- Đồng bộ giờ hệ thống (`His.Desktop.TimeSyncConfig`), không liên quan cache.

## 2. Khái niệm

Thuật ngữ nền (Cache danh mục, Cấu hình toàn viện, Cấu hình theo người dùng, Cấu hình máy trạm, Token phiên, Thực thể backend) định nghĩa ở [00-index.md mục 5](00-index.md#5-thuật-ngữ). Các kiểu gọi (Lời gọi đọc, Lời gọi đọc phiên bản đọc luồng, Biến thể nén, Phiên bản bất đồng bộ) định nghĩa ở [04-backend-communication.md mục 3.2](04-backend-communication.md#32-các-kiểu-gọi). Các khái niệm dưới đây là riêng của file này.

| Thuật ngữ | Tên trong code | Định nghĩa |
|-----------|----------------|------------|
| Tầng RAM | `BackendDataWorker.dic` | Bảng băm trong bộ nhớ tiến trình, khóa là kiểu thực thể, giá trị là danh sách bản ghi. Sống đến khi tiến trình thoát hoặc bị xóa |
| Thời điểm nạp RAM | `dicTimeSync` | Thời điểm (chuỗi `yyyyMMddHHmmss`) mỗi khóa được nạp hoặc thay thế trong tầng RAM. Chỉ dùng để hiển thị |
| Kho cục bộ | `CacheWorker` | Kho bền trên máy trạm, giữ dữ liệu qua các lần mở ứng dụng. Có hai biến thể, chọn bằng cấu hình theo người dùng: biến thể 1 là tệp cơ sở dữ liệu nhúng, biến thể 2 là dịch vụ lưu khóa–giá trị chạy trên chính máy trạm |
| Kho chia sẻ | `RdCacheConsumer` (backend RDCACHE) | Backend đọc nhanh dùng chung giữa các máy trạm. Client chỉ đọc, không ghi. Chỉ áp dụng cho vài loại dữ liệu |
| Danh sách khai báo kho cục bộ | `CacheMonitorConfig.xml` / `CacheMonitorKeyStore` | Danh sách khóa được phép lưu vào kho cục bộ. Khóa không có trong danh sách thì chỉ cache ở RAM |
| Bản ghi theo dõi thay đổi | `HIS_CACHE_MONITOR` | Bản ghi phía server đánh dấu một loại dữ liệu vừa đổi, để tiến trình đồng bộ ngoài biết cần tải lại |
| Bảng trạng thái đồng bộ | `SHC_SYNC` (biến thể 1) / `CacheStoreStateRDO` (biến thể 2) | Một dòng cho mỗi khóa trong kho cục bộ: thời điểm sửa lớn nhất của dữ liệu và cờ "chờ nạp lên RAM" |
| Tiến trình đồng bộ ngoài | `HLS.WCFClient.exe` | Chương trình riêng, client khởi chạy định kỳ để tải dữ liệu mới từ server vào kho cục bộ |
| Đồng bộ lên RAM | `ProcessSyncToRAM` | Tác vụ định kỳ đọc các khóa có cờ "chờ nạp" trong kho cục bộ và thay thế dữ liệu trong tầng RAM |
| Kênh lệnh | kênh `HISPROCHANEL` | Kênh nhận lệnh quản trị dạng văn bản từ máy chủ phát tin (xóa cache, khởi động lại, tải log) |
| Kênh đẩy hai chiều | hub `HisProHub`, kênh `HisProChanel` | Kết nối giữ lâu tới máy chủ phát tin, nhận thông điệp có cấu trúc (khởi động lại, làm mới cache, cảnh báo) |
| Cache dẫn xuất | `ServiceComboDataWorker`, `BranchDataWorker`, `MedicineMaterialTypeComboADO`... | Cấu trúc tính từ dữ liệu trong tầng RAM (từ điển theo chi nhánh, danh sách gộp thuốc–vật tư). Phải tính lại khi dữ liệu gốc đổi |
| Bản dịch danh mục | `SDA_TRANSLATE` | Bản dịch tên danh mục theo ngôn ngữ, áp vào dữ liệu ngay khi nạp |

## 3. Đặc tả hành vi

### 3.1 Luồng đọc một loại dữ liệu

Màn hình gọi "lấy danh sách loại X" (không filter). Cache trả về danh sách dùng chung, không sao chép.

```mermaid
flowchart TD
    A["Màn hình yêu cầu danh sách loại X"] --> B{"Tầng RAM đã có khóa X?"}
    B -->|"Có"| R1["Trả đúng danh sách đang giữ, kể cả khi rỗng hoặc không có giá trị"]
    B -->|"Chưa"| C{"Bỏ qua kho cục bộ? Hoặc X không có trong danh sách khai báo?"}
    C -->|"Không bỏ qua và X có khai báo"| D["Đọc kho cục bộ theo khóa X"]
    D --> E{"Kho cục bộ có bản ghi?"}
    E -->|"Có"| T["Áp bản dịch danh mục"]
    E -->|"Không"| F
    C -->|"Bỏ qua hoặc không khai báo"| F["Gắn filter bắt buộc theo loại, chọn đường tải theo loại và tiền tố backend"]
    F --> G{"Loại có đường tải riêng?"}
    G -->|"Có, và bật kho chia sẻ"| H["Đọc kho chia sẻ"]
    H -->|"Rỗng"| I["Gọi API thật của backend"]
    H -->|"Có dữ liệu"| J
    G -->|"Không"| I
    I --> J{"Không có filter, kết quả khác rỗng, X có khai báo?"}
    J -->|"Đúng"| K["Xóa khóa X trong kho cục bộ rồi ghi lại, cờ chờ nạp lên RAM tắt"]
    J -->|"Sai"| T
    K --> T
    T --> L["Ghi vào tầng RAM dưới khóa X nếu khóa chưa có, ghi thời điểm nạp"]
    L --> R2["Trả danh sách"]
```

Các biến thể của lời gọi đọc:

| Biến thể | Đọc/ghi tầng RAM | Đọc/ghi kho cục bộ | Áp bản dịch | Khóa loại trừ |
|----------|------------------|--------------------|-------------|---------------|
| Lấy danh sách (mặc định) | Đọc và ghi | Đọc và ghi | Có | Không |
| Lấy danh sách có filter | Đọc và ghi **dưới cùng khóa X** | Chỉ đọc khi tầng RAM chưa có, không bao giờ ghi | Có | Không |
| Lấy danh sách "không lưu RAM" | Không | Đọc và ghi | Có | Không |
| Lấy danh sách "bỏ qua kho cục bộ" | Đọc và ghi | Không | Có | Không |
| Lấy danh sách bằng hàm "đặt" | Đọc và ghi | Đọc và ghi | Có | Tùy tham số, mặc định không |
| Lấy danh sách bất đồng bộ | Đọc và ghi | Đọc và ghi, **cờ chờ nạp lên RAM bật** | Không | Không |

Ghi chú:

- Tham số "có dịch" tồn tại trong chữ ký nhưng không có tác dụng: bản đồng bộ luôn áp bản dịch, bản bất đồng bộ không bao giờ áp.
- Khi tầng RAM đã có khóa X, lời gọi có filter vẫn trả danh sách đang giữ, **filter bị bỏ qua**. Khi tầng RAM chưa có, kết quả đã lọc được ghi vào RAM dưới khóa X và từ đó mọi lời gọi không filter nhận lại tập đã lọc. Đây là hành vi hiện tại, xem bất biến ở mục 5.

### 3.2 Khóa cache và cách suy ra đường tải

| Đại lượng | Quy tắc |
|-----------|---------|
| Khóa tầng RAM | Kiểu thực thể (tên đầy đủ có namespace) |
| Khóa kho cục bộ | Chuỗi tên đầy đủ của kiểu, ví dụ `MOS.EFMODEL.DataModels.V_HIS_ROOM` |
| Bảng trong kho cục bộ biến thể 1 | Đoạn cuối của khóa, ví dụ `V_HIS_ROOM` |
| Khóa trong kho cục bộ biến thể 2 | Khóa kho, đặt trong namespace riêng của thư mục cài (xem 3.3) |
| Backend đích | Theo tiền tố namespace của kiểu: `MOS`, `SDA`, `SAR`, `HTC`, `LIS`, `ACS`, `EMR` |
| URI tải | Lấy đoạn thứ tư của tên đầy đủ (tên thực thể). Bỏ tiền tố `V_` nếu có. Đổi sang dạng PascalCase. Phương thức là `GetView` nếu là view, ngược lại `Get`. Ghép thành `/api/{Tên}/{Phương thức}` |
| Kiểu gọi theo backend | `MOS`, `SDA`, `SAR`, `ACS`, `EMR`: lời gọi đọc phiên bản đọc luồng. `LIS`, `HTC`: lời gọi đọc thường. Bản bất đồng bộ: phiên bản bất đồng bộ của lời gọi đọc, không hỗ trợ `EMR` |
| Biến thể nén | Bật theo cấu hình toàn viện cho một số loại có đường tải riêng (xem 4.8) |

Loại dữ liệu phía client (ADO tổng hợp) không theo quy tắc namespace; mỗi loại có đường tải riêng, xem 4.8.

### 3.3 Nạp lúc đăng nhập

| Bước | Hành vi |
|------|---------|
| 1 | Đọc cấu hình theo người dùng "dùng kho cục bộ". Giá trị 1 chọn biến thể 1, 2 chọn biến thể 2, giá trị khác tắt kho cục bộ |
| 2 | Cấp cho thư viện kho cục bộ địa chỉ backend MOS và token phiên (để gọi API bản ghi theo dõi thay đổi) |
| 3 | Với biến thể 2: namespace = thư mục ứng dụng mã hóa Base64. Nếu dịch vụ lưu khóa–giá trị chưa chạy thì tự cài và khởi động |
| 4 | Xóa khóa phòng làm việc của người dùng (`V_HIS_USER_ROOM`) khỏi cache. Các khóa khác **giữ nguyên** qua lần đăng nhập lại trong cùng tiến trình |
| 5 | Nạp trước song song một nhóm loại dữ liệu nặng (giá dịch vụ, dịch vụ, dịch vụ–phòng, ICD, phòng của người dùng, nơi đăng ký khám...) bằng hàm "đặt" |
| 6 | Song song với bước 5, khởi tạo cấu trúc kho cục bộ biến thể 1 (tạo tệp và bảng trạng thái đồng bộ nếu thiếu) |
| 7 | Sau khi vào màn hình chính, nếu cấu hình toàn viện bật "nạp nền sau đăng nhập", nạp bất đồng bộ đối tượng bệnh nhân, loại dịch vụ, loại điều trị, phòng, người dùng thẳng vào tầng RAM, **không qua kho cục bộ** |

Không có bước nạp bản dịch danh mục theo ngôn ngữ lúc đăng nhập (xem mục 8).

### 3.4 Đồng bộ định kỳ

Chỉ chạy khi kho cục bộ bật (biến thể 1 hoặc 2). Có ba bộ hẹn giờ, tạo một lần khi vào màn hình chính:

| Bộ hẹn giờ | Chu kỳ | Hành động mỗi lần |
|------------|--------|-------------------|
| Đồng bộ toàn bộ | Ngẫu nhiên trong [2/3·T, T) với T là cấu hình "chu kỳ đồng bộ toàn bộ". Không tạo nếu T ≤ 0 | Khởi chạy tiến trình đồng bộ ngoài với cờ tải lại toàn bộ = 1 |
| Đồng bộ theo bản ghi theo dõi | Ngẫu nhiên trong [2/3·T, T) với T là cấu hình "chu kỳ đồng bộ theo bản ghi theo dõi". Không tạo nếu T ≤ 0 | Khởi chạy tiến trình đồng bộ ngoài với cờ tải lại toàn bộ = 0 |
| Đồng bộ lên RAM | Cấu hình "chu kỳ đồng bộ lên RAM", mặc định 180 000 ms khi bằng 0 | Đọc bảng trạng thái, nạp các khóa có cờ chờ lên RAM |

Khoảng ngẫu nhiên được chọn một lần cho cả phiên, mục đích là để các máy trạm không gọi server cùng lúc.

Các bộ hẹn giờ tạo lại mỗi lần mở phần mềm, nên với chu kỳ đồng bộ toàn bộ dài (vd 8 ngày) thì đồng bộ toàn bộ gần như không bao giờ chạy. Từ việc 57984, nếu cấu hình "đồng bộ toàn bộ khi mở phần mềm" = 1 thì ngay sau khi tạo các bộ hẹn giờ, client khởi chạy tiến trình đồng bộ ngoài **một lần** với cờ tải lại toàn bộ = 1 (chạy nền, không chặn người dùng; vẫn theo quy tắc chỉ một tiến trình tại một thời điểm). Dữ liệu mới lên RAM ở lần đồng bộ lên RAM kế tiếp. Giá trị khác 1: như cũ. Không xóa kho cục bộ khi tắt phần mềm vì tắt đột ngột dễ hỏng tệp và lần mở sau phải nạp lại toàn bộ.

Tiến trình đồng bộ ngoài chỉ được khởi chạy khi chưa có bản nào đang chạy. Client truyền cho nó địa chỉ các backend, mã ứng dụng, token phiên, biến thể kho, kiểu lưu, namespace và cờ tải lại toàn bộ (xem 4.6). Client không chờ kết quả.

```mermaid
sequenceDiagram
    autonumber
    participant HG as Bộ hẹn giờ
    participant CL as Client
    participant TN as Tiến trình đồng bộ ngoài
    participant SV as Backend
    participant KC as Kho cục bộ
    participant RAM as Tầng RAM
    HG->>CL: Đến chu kỳ đồng bộ
    CL->>CL: Kiểm tra tiến trình ngoài đã chạy chưa
    CL->>TN: Khởi chạy với tham số dòng lệnh
    TN->>SV: Đọc bản ghi theo dõi thay đổi và dữ liệu mới
    TN->>KC: Ghi dữ liệu, bật cờ chờ nạp lên RAM
    HG->>CL: Đến chu kỳ đồng bộ lên RAM
    CL->>KC: Lấy các khóa có cờ chờ
    loop Mỗi khóa được hỗ trợ
        CL->>KC: Đọc dữ liệu của khóa
        CL->>RAM: Thay thế danh sách dưới khóa
        CL->>CL: Xóa và tính lại cache dẫn xuất liên quan
        CL->>KC: Tắt cờ chờ
    end
```

Bước 4–5 là [Suy luận] vì tiến trình ngoài không có mã nguồn trong repo.

Đồng bộ lên RAM:

| Trường hợp | Hành vi |
|------------|---------|
| Khóa thuộc danh sách hỗ trợ (giá dịch vụ, dịch vụ, dịch vụ–phòng, nơi đăng ký khám, loại thuốc, loại vật tư, ICD, bản ghi theo dõi thay đổi, tỉnh, huyện, xã, quốc tịch, dân tộc) | Đọc từ kho cục bộ, thay thế trong tầng RAM, tính lại cache dẫn xuất, tắt cờ |
| Khóa không thuộc danh sách (biến thể 1) | Xóa dòng trạng thái của khóa đó |
| Đọc kho cục bộ biến thể 1 lỗi cấu trúc | Xóa bảng rồi nạp lại từ RAM hoặc API |
| Danh sách cũ đang được màn hình giữ | Không bị đổi; chỉ lời gọi sau mới nhận danh sách mới |

Cache dẫn xuất được tính lại sau đồng bộ lên RAM: tổ hợp dịch vụ (khi đổi dịch vụ, dịch vụ–phòng hoặc giá dịch vụ) và danh sách gộp thuốc–vật tư (khi đổi loại thuốc hoặc loại vật tư).

### 3.5 Báo thay đổi lên server

Khi người dùng sửa một danh mục, màn hình danh mục có thể gọi "đồng bộ bản ghi theo dõi" cho một hoặc nhiều khóa:

| Bước | Hành vi |
|------|---------|
| 1 | Tìm bản ghi theo dõi thay đổi có tên dữ liệu bằng khóa |
| 2 | Nếu có: cập nhật cờ tải lại theo tham số |
| 3 | Nếu chưa có: tạo mới với tên dữ liệu bằng khóa |
| 4 | Nếu khóa không có trong danh sách khai báo kho cục bộ: chỉ ghi log, không báo |

Năm màn import danh mục cũng báo thay đổi ngay sau khi import thành công (việc 57984); lỗi khi báo chỉ ghi log, không ảnh hưởng kết quả import:

| Plugin import | Khóa được báo |
|---|---|
| `HisImportService` | `V_HIS_SERVICE`, `V_HIS_SERVICE_PATY`, `V_HIS_SERVICE_ROOM` |
| `HisImportServicePaty` | `V_HIS_SERVICE_PATY` |
| `HisImportServiceRoom` | `V_HIS_SERVICE_ROOM` |
| `HisImportMedicineType` | `V_HIS_MEDICINE_TYPE`, `V_HIS_SERVICE` |
| `HisImportMaterialType` | `V_HIS_MATERIAL_TYPE`, `V_HIS_SERVICE` |

Các màn import khác chưa báo; danh mục import qua đó chỉ làm mới cache của máy đang import.

Quản trị cũng báo tay được ở màn "Quản lý cache toàn bộ máy trạm" (`HIS.Desktop.Plugins.HisCacheMonitor`): nút làm mới trên từng dòng, hoặc nút "Làm mới tất cả" để báo mọi loại dữ liệu đang hiển thị (đã lọc theo từ khóa) trong một lần. Cột "Lần làm mới gần nhất" lấy `MODIFY_TIME` (chưa sửa lần nào thì `CREATE_TIME`) của bản ghi theo dõi.

[Suy luận] Các máy trạm khác nhận thay đổi ở lần đồng bộ theo bản ghi theo dõi kế tiếp của tiến trình ngoài, sau đó ở lần đồng bộ lên RAM. Độ trễ tối đa xấp xỉ tổng hai chu kỳ.

### 3.6 Vô hiệu hóa cache

Không có thời hạn sống. Dữ liệu chỉ rời cache qua các đường sau:

| Tác nhân | Tầng RAM | Thời điểm nạp | Kho cục bộ | Cache dẫn xuất |
|----------|----------|---------------|------------|----------------|
| Màn hình gọi xóa một loại | Xóa khóa | Xóa | Xóa dữ liệu và dòng trạng thái nếu có khai báo | Định xóa cache liên quan nhưng hiện không chạy (xem 6.6) |
| Xóa toàn bộ (màn hình quản lý cache) | Xóa hết | Xóa hết | Xóa dữ liệu mọi khóa có khai báo, dòng trạng thái giữ lại | Không |
| Làm trống kho cục bộ (màn hình quản lý cache) | Không | Không | Xóa toàn bộ kho | Không |
| Đăng nhập lại trong cùng tiến trình | Chỉ xóa phòng làm việc của người dùng | Như cột trước | Không | Không |
| Đổi chi nhánh | Xóa rồi nạp lại giá dịch vụ | Như cột trước | Như "xóa một loại" | [Suy luận] Từ điển giá theo chi nhánh có thể giữ dữ liệu cũ |
| Đồng bộ lên RAM | Thay thế khóa | Ghi mới | Tắt cờ | Tính lại |
| Kênh lệnh: `TruncateCache` | Không | Không | Xóa toàn bộ kho | Không, sau đó buộc đăng xuất |
| Kênh lệnh: `RestartApp` | Mất do khởi động lại tiến trình | | Giữ | |
| Kênh đẩy hai chiều: khởi động lại | Mất do khởi động lại tiến trình | | Giữ | |
| Kênh đẩy hai chiều: làm mới cache | **Không đổi**. Chỉ hiện thông báo cho người dùng | | | |

Kênh lệnh và kênh đẩy hai chiều:

| Thuộc tính | Kênh lệnh | Kênh đẩy hai chiều |
|------------|-----------|--------------------|
| Thời điểm khởi tạo | Sau khi vào màn hình chính | Sau khi vào màn hình chính |
| Đăng ký | Gửi `Subscribe,HISPROCHANEL` tới máy chủ phát tin | Kết nối hub, gửi kèm token phiên trong header |
| Bỏ qua thông điệp | `TruncateCache`/`RestartApp` từ chính máy phát (so IP) | Thông điệp tới trong 30 giây đầu sau kết nối, hoặc mã định danh đã gặp |
| Lệnh/hành động | `TruncateCache`, `RestartApp`, `UploadLog` | khởi động lại, làm mới cache, cảnh báo |
| Kết nối lại | Không | Bộ hẹn giờ kiểm tra kết nối định kỳ |
| Nơi phát | Màn hình quản lý kênh | Màn hình quản lý kênh |

### 3.7 Đồng thời

| Tình huống | Hành vi hiện tại |
|------------|------------------|
| Hai luồng cùng nạp một khóa chưa có | Cả hai cùng gọi backend. Luồng ghi trước thắng, luồng sau nhận dữ liệu của mình nhưng không ghi được vào RAM (chỉ ghi log). Khóa loại trừ chỉ có khi gọi hàm "đặt" với cờ khóa bật, mặc định tắt |
| Khóa loại trừ khi bật | Một khóa chung cho mọi loại, không theo từng loại |
| Lời gọi bất đồng bộ | Không có khóa loại trừ |
| Đồng bộ lên RAM chạy nền | Thay thế danh sách trong khi màn hình có thể đang đọc danh sách cũ. Không sửa tại chỗ danh sách cũ |
| Áp bản dịch | Sửa tại chỗ các bản ghi trong danh sách trước khi ghi vào RAM |
| Nạp trước lúc đăng nhập | Nhiều loại nạp song song, đồng thời với khởi tạo cấu trúc kho cục bộ biến thể 1. [Suy luận] Lần ghi đầu vào kho cục bộ có thể gặp bảng chưa tạo; lỗi được bắt và ghi log |
| Tiến trình đồng bộ ngoài | Tối đa một bản chạy trên máy trạm, kiểm tra theo tên tiến trình |

## 4. Contract dữ liệu / giao diện

### 4.1 Giao diện đọc/ghi của cache

| Thao tác | Đầu vào | Đầu ra | Ghi chú |
|----------|---------|--------|---------|
| Lấy danh sách | Loại X, tùy chọn: filter, bỏ qua kho cục bộ, khóa loại trừ, lưu RAM | Danh sách X, có thể rỗng hoặc không có giá trị | Danh sách dùng chung, không được sửa |
| Lấy danh sách bất đồng bộ | Loại X, tùy chọn: chỉ RAM | Tác vụ trả danh sách X | Không áp bản dịch |
| Xóa một loại | Loại X | Đúng/sai | Xóa RAM, thời điểm nạp, kho cục bộ |
| Xóa toàn bộ | — | Đúng/sai | |
| Thay thế trong RAM | Loại X, danh sách, thời điểm | Đúng/sai | Dùng bởi đồng bộ lên RAM và nạp nền |
| Kiểm tra có khóa | Loại X | Đúng/sai | |
| Thời điểm nạp | Loại X | Chuỗi `yyyyMMddHHmmss` hoặc rỗng | Chỉ bản theo kiểu thực thể chạy tại thời điểm gọi trả giá trị thật (xem 6.2) |
| Báo thay đổi lên server | Một hoặc nhiều khóa, cờ tải lại | — | Xem 3.5 |

### 4.2 Bảng trạng thái đồng bộ, biến thể 1

Tên bảng `SHC_SYNC`, một dòng mỗi khóa:

| Cột | Kiểu | Ý nghĩa |
|-----|------|---------|
| `KEY` | văn bản | Khóa kho cục bộ |
| `LAST_DB_MODIFY_TIME` | số nguyên lớn | `MODIFY_TIME` lớn nhất trong dữ liệu đã ghi |
| `LAST_SYNC_MODIFY_TIME` | số nguyên lớn | Thời điểm đồng bộ lần cuối |
| `IS_MODIFIED` | số nguyên | 1 = chờ nạp lên RAM |

Mỗi khóa là một bảng cùng tên với đoạn cuối của khóa. Cột suy ra từ thuộc tính của thực thể theo bảng ánh xạ kiểu. Bảng có `ID` trùng bị làm trống. Ghi một khóa luôn làm trống bảng rồi chèn lại toàn bộ.

### 4.3 Bản ghi trạng thái, biến thể 2

| Trường | Ý nghĩa |
|--------|---------|
| `Key` | Khóa kho cục bộ |
| `LastDBModifyTime` | `MODIFY_TIME` lớn nhất trong dữ liệu |
| `LastSyncRamModifyTime` | Thời điểm nạp lên RAM lần cuối |
| `IsWaitingSync` | Đúng = chờ nạp lên RAM |

### 4.4 Danh sách khai báo kho cục bộ

Đọc một lần từ tệp do cấu hình máy trạm chỉ định, giữ suốt tiến trình. Mỗi phần tử:

| Trường | Ý nghĩa |
|--------|---------|
| `CacheMonitorKeyCode` | Khóa kho cục bộ (tên đầy đủ của kiểu) |
| `CacheMonitorKeyName` | Tên hiển thị |
| `IsReload` | Cờ tải lại |
| `Description` | Mô tả |

Tệp thứ hai (`RamMonitorConfig.xml`) cùng cấu trúc, chỉ dùng để hiển thị trong màn hình quản lý cache.

### 4.5 Bản ghi theo dõi thay đổi và các thông điệp

API bản ghi theo dõi thay đổi trên backend MOS: `api/HisCacheMonitor/Get`, `api/HisCacheMonitor/Create`, `api/HisCacheMonitor/Update`. Trường client dùng: `DATA_NAME` (bằng khóa), `IS_RELOAD`.

Thông điệp kênh lệnh (văn bản, phân cách bằng dấu phẩy): `HISPROCHANEL,<lệnh>,<IP máy phát>`.

Thông điệp kênh đẩy hai chiều: vỏ có `CommandCode` và `JsonData`. Với `CommandCode = PubSubADO`, `JsonData` là:

| Trường | Ý nghĩa |
|--------|---------|
| `actionType` | 1 = khởi động lại, 2 = làm mới cache |
| `Message` | Nội dung hiển thị |
| `ExecuteTime` | Thời điểm thực hiện |
| `Uuid` | Mã định danh để chống xử lý trùng |

`CommandCode = HIS_ALERT` mang cảnh báo nghiệp vụ, không liên quan cache.

### 4.6 Tham số dòng lệnh của tiến trình đồng bộ ngoài

Một chuỗi dạng `|Tên|Giá trị|Tên|Giá trị...` gồm các tên: `AcsBaseUri`, `SdaBaseUri`, `SarBaseUri`, `MosBaseUri`, `ApplicationCode`, `TokenCode`, `CacheType`, `RedisSaveType`, `PreNamespaceFolder`, `isReloadAllCache`. Chuỗi chứa token phiên (xem mục 7).

### 4.7 Khóa cấu hình

Cách nạp từng lớp cấu hình: xem [07-configuration.md](07-configuration.md).

| Khóa | Lớp | Ý nghĩa |
|------|-----|---------|
| `CONFIG_KEY__HIS_DESKTOP_IS_USE_CACHE_LOCAL` | Cấu hình theo người dùng | 1 = kho cục bộ biến thể 1, 2 = biến thể 2, khác = tắt |
| `CONFIG_KEY__HIS_DESKTOP__CACHE_LOCAL_TIME_SYNC_ALL` | Cấu hình theo người dùng | Chu kỳ đồng bộ toàn bộ (ms) |
| `CONFIG_KEY__HIS_DESKTOP__CACHE_LOCAL_SYNC_ALL_ON_START` | Cấu hình theo người dùng | 1 = đồng bộ toàn bộ một lần khi vào màn hình chính; khác (mặc định 0) = như cũ (việc 57984) |
| `CONFIG_KEY__HIS_DESKTOP__CACHE_LOCAL_TIME_SYNC_BY_CACHE_MONITOR` | Cấu hình theo người dùng | Chu kỳ đồng bộ theo bản ghi theo dõi (ms) |
| `CONFIG_KEY__HIS_DESKTOP__TIME_CACHE_SYNC_TO_RAM` | Cấu hình theo người dùng | Chu kỳ đồng bộ lên RAM (ms) |
| `HIS__CONFIG_KEY_IS_USE_ZIP_API` | Cấu hình toàn viện | 1 = dùng biến thể nén cho các loại hỗ trợ |
| `HIS.Desktop.IsUseRedisCacheServer` | Cấu hình toàn viện | 1 = đọc kho chia sẻ cho các loại hỗ trợ |
| `HIS.Desktop.IsRunInBackgroundLoadDataToRamAfterLogin` | Cấu hình toàn viện | Bật nạp nền sau đăng nhập |
| `HIS.Desktop.PubSubServerInfo` | Cấu hình toàn viện | Địa chỉ máy chủ phát tin. Kênh lệnh tách bằng `:` thành đúng 3 phần, kênh đẩy hai chiều tách bằng `\|` |
| `HIS.Desktop.PubSub.TimeCheckConnection` | Cấu hình toàn viện | Chu kỳ kiểm tra kết nối kênh đẩy hai chiều |
| `CacheMonitorConfig`, `RamMonitorConfig` (tên khóa xem 6.8) | Cấu hình máy trạm | Đường dẫn tệp danh sách khai báo |

### 4.8 Loại dữ liệu được cache

Bất kỳ loại thực thể nào cũng cache được; không có danh sách cho phép được áp dụng. Danh sách `AcceptTypes` chỉ mang tính tham khảo, nhóm theo backend:

| Nhóm | Nội dung tiêu biểu |
|------|--------------------|
| ADO phía client | Xã đã ghép tên, nhóm tuổi, vùng sống thẻ BHYT, danh sách gộp thuốc–vật tư |
| `ACS` | Người dùng, ứng dụng |
| `SDA` | Tỉnh, huyện, xã, quốc tịch, dân tộc, bản dịch, cấu hình |
| `SAR` | Loại in, mẫu báo cáo |
| `HIS` (`MOS`) | Phòng, khoa, đối tượng bệnh nhân, dịch vụ, giá dịch vụ, loại thuốc, loại vật tư, kho, ICD... |
| `HTC`, `LIS` | Danh mục của hai phân hệ |

Loại có hành vi riêng:

| Loại | Hành vi riêng |
|------|---------------|
| Xã ghép tên (`CommuneADO`) | Dựng từ xã/huyện/tỉnh, mã tìm theo cấu hình toàn viện |
| Danh sách gộp thuốc–vật tư | Dựng từ loại thuốc và loại vật tư |
| `V_SDA_COMMUNE`, `V_SDA_DISTRICT`, `V_SDA_PROVINCE`, `SDA_NATIONAL`, `HIS_MEDI_ORG`, `HIS_MEDICINE_PATY`, `HIS_ICD`, `V_HIS_SERVICE`, `V_HIS_SERVICE_ROOM`, `V_HIS_MEDICINE_TYPE`, `V_HIS_MATERIAL_TYPE` | Đường tải riêng: kho chia sẻ nếu bật, nếu không thì biến thể nén nếu bật, nếu không thì lời gọi đọc |
| `V_HIS_SERVICE_PATY` | Như trên, thêm filter chi nhánh hiện tại |
| `SDA_TRANSLATE` | Chỉ lấy bản ghi đang hoạt động |
| `V_HIS_USER_ROOM`, `HIS_USER_ROOM`, `HIS_MEDICINE_TYPE_TUT` | Luôn gắn filter tên đăng nhập và đang hoạt động, nên không bao giờ ghi kho cục bộ |
| `V_HIS_MEDICINE_TYPE` | Sắp xếp sau khi tải |
| 15 loại có tên cần dịch | Áp bản dịch khi ngôn ngữ hiện tại không phải ngôn ngữ gốc |

Tra cứu đầy đủ các loại đang được màn hình lấy từ cache, kèm số điểm gọi:

```bash
grep -rhoE 'BackendDataWorker\.Get<[A-Za-z0-9_.]+>' --include='*.cs' HIS UC \
  | sed 's/.*Get<//; s/>//; s/.*\.//' | sort | uniq -c | sort -rn
```

Loại nào có lưu kho cục bộ phụ thuộc tệp danh sách khai báo của từng bản cài, không có trong repo.

## 5. Quy tắc và bất biến

| # | Quy tắc |
|---|---------|
| B1 | Không có thời hạn sống. Dữ liệu chỉ đổi qua các đường ở 3.6 |
| B2 | Một khóa đã có trong tầng RAM thì mọi lời gọi trả đúng giá trị đó, kể cả rỗng hoặc không có giá trị. Lỗi tải (trả không có giá trị) cũng bị giữ lại đến khi xóa khóa |
| B3 | Khóa tầng RAM chỉ gồm kiểu thực thể, không gồm filter. Không dùng lời gọi có filter cho loại đã được nạp đầy đủ ở nơi khác, và ngược lại |
| B4 | Danh sách trả về là dùng chung. Màn hình không được thêm, xóa, sửa bản ghi trong đó. Cần sửa thì sao chép trước |
| B5 | Chỉ ghi kho cục bộ khi: không có filter, không bỏ qua kho cục bộ, kết quả khác rỗng, khóa có trong danh sách khai báo |
| B6 | Kho chia sẻ chỉ đọc. Nếu kho chia sẻ rỗng thì gọi API thật |
| B7 | Cache giữ cả bản ghi đã khóa (`IS_ACTIVE = 0`). Màn hình phải tự lọc `IS_ACTIVE` khi hiển thị danh sách chọn. Ngoại lệ: loại có filter bắt buộc ở 4.8 |
| B8 | Không gọi lấy danh sách trong vòng lặp. Lấy một lần, dựng từ điển theo `ID`, rồi tra cứu |
| B9 | Kết quả rỗng là hợp lệ. Màn hình phải xử lý danh sách rỗng hoặc không có giá trị mà không lỗi |
| B10 | Sau khi tạo/sửa/xóa một bản ghi danh mục, màn hình phải xóa loại tương ứng khỏi cache. Nếu muốn máy trạm khác nhận thay đổi, gọi báo thay đổi lên server |
| B11 | Đăng nhập lại không xóa cache danh mục, trừ phòng làm việc của người dùng. Dữ liệu danh mục phải là dữ liệu dùng chung, không phụ thuộc người dùng |
| B12 | Sau khi thay thế dữ liệu gốc phải tính lại cache dẫn xuất |
| B13 | Tối đa một tiến trình đồng bộ ngoài trên một máy trạm |
| B14 | Thông điệp "làm mới cache" của kênh đẩy hai chiều không được hiểu là đã vô hiệu hóa cache |

## 6. Hiện thực hiện tại (C#)

### 6.1 Thành phần

| Thành phần | Vị trí | Vai trò |
|------------|--------|---------|
| `BackendDataWorker` | `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:37` | Tầng RAM, luồng đọc, xóa, thay thế |
| `BackendDataWorkerAsync` | `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorkerAsync.cs:62` | Lời gọi bất đồng bộ |
| `GetDataBehaviorFactory` | `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:39` | Chọn đường tải theo loại và tiền tố. Tệp `GetDataBehaviorFactory__v2-bk.cs` không có trong dự án biên dịch |
| `CacheWorker` | `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:77` | Mặt tiền kho cục bộ, chuyển theo biến thể |
| `SqliteWorker` | `HIS/Plugins/HIS.Desktop.Library.CacheClient/Sqlites/SqliteWorker.cs:41` | Kho cục bộ biến thể 1 |
| `RedisWorker` | `HIS/Plugins/HIS.Desktop.Library.CacheClient/Redis/RedisWorker.cs:36` | Kho cục bộ biến thể 2 |
| `CacheMonitorGet`, `CacheMonitorSync` | `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheMonitor/CacheMonitorGet.cs:57`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheMonitor/CacheMonitorSync.cs:32` | Kiểm tra khai báo, báo thay đổi lên server |
| `CacheMonitorKeyStore` | `HIS/HIS.Desktop.XmlCacheMonitor/CacheMonitorKeyStore.cs:30` | Danh sách khai báo |
| Đồng bộ định kỳ | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:38` | Ba bộ hẹn giờ |
| Đồng bộ lên RAM | `HIS/HIS.Desktop/Modules/Main/SqliteProcess.cs:32`, `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:40` | Theo biến thể |
| Kênh lệnh | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:65` | Socket UDP |
| Kênh đẩy hai chiều | `HIS/HIS.Desktop.LocalStorage.PubSub/PubSubAction.cs:62` | SignalR |
| Màn hình quản lý cache | `HIS/Plugins/HIS.Desktop.Plugins.LocalCacheManager/LocalCacheManager/frmLocalCacheManager.cs:273` | Làm trống, xóa toàn bộ, xem thời điểm nạp |

### 6.2 Nguồn cho 3.1 (luồng đọc)

- Bảng băm RAM và thời điểm nạp: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:37`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:38`; khóa loại trừ dùng chung `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:39`.
- Chuỗi nạp chồng mặc định: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:73` → `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:78` → `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:80`; thân xử lý `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:83`.
- Nhánh không lưu RAM: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:92-104`. Kiểm tra khai báo trước khi lưu RAM bị chú thích bỏ: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:94-97`.
- Khóa chưa có: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:107`; nhánh khóa loại trừ `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:110-126`; ghi RAM kể cả giá trị không có `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:118`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:134`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:158`.
- Khóa đã có: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:150`; trả danh sách dùng chung `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:168`; chỉ ghi log khi rỗng `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:171-174`.
- Tham số dịch không có tác dụng (điều kiện bị chú thích): `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:115`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:131`.
- Lời gọi có filter: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:196` → `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:201`; kết quả lọc ghi dưới khóa kiểu `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:236`.
- Đọc kho cục bộ: điều kiện `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:313`, đọc `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:317`, trả nếu có bản ghi `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:318`.
- Tải từ backend: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:325-326` → `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetData.cs:42` → `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetData.cs:48`.
- Ghi kho cục bộ: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:327` (có filter), điều kiện `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:329`, xóa rồi ghi với cờ chờ tắt `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:334`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:335`.
- Hàm "đặt": `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorkerSet.cs:38`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorkerSet.cs:50`.
- Bất đồng bộ: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorkerAsync.cs:62` (hàm dịch bất đồng bộ `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorkerAsync.cs:125` không có nơi gọi), ghi RAM `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorkerAsync.cs:74`; đọc kho cục bộ `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorkerAsync.cs:196`; ADO dùng tải đồng bộ `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorkerAsync.cs:208`; tải `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorkerAsync.cs:218`; ghi kho cục bộ với cờ chờ bật `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorkerAsync.cs:229` → `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:124`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:126`. Nơi dùng tiêu biểu: `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionYHCT/AssignPrescription/frmAssignPrescription__Load.cs:202`.
- Kho cục bộ đọc theo biến thể: `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:77`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:82`; biến thể 1 `HIS/Plugins/HIS.Desktop.Library.CacheClient/Sqlites/SqliteGet.cs:46`; biến thể 2 `HIS/Plugins/HIS.Desktop.Library.CacheClient/Redis/RedisWorker.cs:36`.
- Kho cục bộ ghi: `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:129`, rỗng thì ném lỗi `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:134`; biến thể 1 `HIS/Plugins/HIS.Desktop.Library.CacheClient/Sqlites/SqliteSet.cs:37`; biến thể 2 `HIS/Plugins/HIS.Desktop.Library.CacheClient/Redis/RedisWorker.cs:136`.
- Kho chia sẻ: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/RdCacheGetListBehavior.cs:58`, quay về API thật khi rỗng `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/RdCacheGetListBehavior.cs:59-62`; kênh `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:311`.
- Bản dịch: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/TranslateWorker.cs:39`, danh sách loại `HIS/HIS.Desktop.LocalStorage.BackendData/Core/TranslateWorker.cs:43-58`, điều kiện ngôn ngữ `HIS/HIS.Desktop.LocalStorage.BackendData/Core/TranslateWorker.cs:59`, sửa tại chỗ `HIS/HIS.Desktop.LocalStorage.BackendData/Core/TranslateWorker.cs:110`.

### 6.3 Nguồn cho 3.2 (khóa và đường tải)

- Khóa kho cục bộ là tên kiểu: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:307`.
- Tên bảng biến thể 1 là đoạn cuối: `HIS/Plugins/HIS.Desktop.Library.CacheClient/Sqlites/SqliteSet.cs:43`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/Sqlites/SqliteWorker.cs:80`.
- Suy URI: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:350-369`, ghép `/api/...` ở `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:361`; PascalCase `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Util.cs:29`.
- Chọn backend theo tiền tố: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:371`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:379-406`; bản bất đồng bộ không có `EMR` `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:416`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:424-447`.
- Kiểu gọi: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/MosGetListBehavior.cs:46`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/SdaGetListBehavior.cs:46`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/SarGetListBehavior.cs:46`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/AcsGetListBehavior.cs:67`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/EmrGetListBehavior.cs:46` (đọc luồng); `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/LisGetListBehavior.cs:46`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/HtcGetListBehavior.cs:46` (đọc thường); `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/MosGetListAsyncBehavior.cs:46` (bất đồng bộ).
- Biến thể nén: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/MosGetZipListBehavior.cs:44`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/SdaGetListBehavior.cs:56`.
- Loại không khớp tiền tố nào: tạo đối tượng tải không có giá trị, lỗi được bắt và ghi cảnh báo `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:308-314`.

### 6.4 Nguồn cho 3.3 (nạp lúc đăng nhập)

- Chọn biến thể: `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:711-714`; cấp địa chỉ và token cho thư viện kho cục bộ `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:716-721`.
- Biến thể 2: `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:738-748`, namespace `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:741`, tự cài dịch vụ `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:745` → `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:161`.
- Xóa phòng làm việc khi đăng nhập lại: `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:765`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:779` → `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:551`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:556`.
- Nạp trước song song: `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:940-950`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1032-1044`; khởi tạo kho cục bộ song song `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:942`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1035` → `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:40-56`. Các loại nạp trước: `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:448`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:461`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:475`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:502`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:516`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:570`.
- Bản dịch không được nạp: gán ngôn ngữ rỗng rồi mới kiểm tra `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:725-726`.
- Thứ tự khởi động màn hình chính: `HIS/HIS.Desktop/Modules/Main/frmMain.cs:197-207`.
- Nạp nền ghi thẳng RAM: `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:46`, điều kiện `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:50-52`, ví dụ `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:1020`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__DataAsync.cs:1086`.

### 6.5 Nguồn cho 3.4 và 3.5 (đồng bộ, báo thay đổi)

- Ba bộ hẹn giờ: `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:44`, khoảng ngẫu nhiên `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:52`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:63`; mặc định đồng bộ lên RAM `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:36`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:72`.
- Cờ tải lại toàn bộ: `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:91`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:96`.
- Khởi chạy tiến trình ngoài: `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:120`, kiểm tra đang chạy `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:124` → `HIS/HIS.Desktop/CloseAllApp.cs:169`; dòng lệnh `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:127-137`; chạy `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:140-143`.
- Đồng bộ lên RAM: `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:190`. Biến thể 1: đọc dòng chờ `HIS/HIS.Desktop/Modules/Main/SqliteProcess.cs:35`, thay RAM `HIS/HIS.Desktop/Modules/Main/SqliteProcess.cs:51` → `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:476`, tính lại dẫn xuất `HIS/HIS.Desktop/Modules/Main/SqliteProcess.cs:56`, tắt cờ `HIS/HIS.Desktop/Modules/Main/SqliteProcess.cs:64`; danh sách loại hỗ trợ `HIS/HIS.Desktop/Modules/Main/SqliteProcess.cs:101-283`; lỗi cấu trúc `HIS/HIS.Desktop/Modules/Main/SqliteProcess.cs:107-113`; khóa lạ `HIS/HIS.Desktop/Modules/Main/SqliteProcess.cs:284-289`. Biến thể 2: `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:45`, `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:58`, `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:63`, `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:71`, danh sách `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:91-146`.
- Cache dẫn xuất: `HIS/HIS.Desktop/Modules/Main/ProcessBase.cs:29-51`.
- Báo thay đổi: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker__CacheMonitorSync.cs:35` → `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheMonitor/CacheMonitorSync.cs:32`, cập nhật `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheMonitor/CacheMonitorSync.cs:43-46`, tạo mới `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheMonitor/CacheMonitorSync.cs:48-53`, chưa khai báo `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheMonitor/CacheMonitorSync.cs:58`. Nơi gọi tiêu biểu: `HIS/Plugins/HIS.Desktop.Plugins.HisMestMatyDepaList/HIS.Desktop.Plugins.HisMestMatyDepaList/HisMestMatyDepaList/frmHisMestMatyDepaList.cs:1284`.

### 6.6 Nguồn cho 3.6 (vô hiệu hóa)

- Xóa một loại: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:446` → `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:466` → `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Reset/BackendDataReset.cs:39`; xóa RAM `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Reset/BackendDataReset.cs:45-57`, thời điểm nạp `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Reset/BackendDataReset.cs:59-66`, kho cục bộ `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Reset/BackendDataReset.cs:68-70`; xóa kho chia sẻ bị chú thích bỏ `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Reset/BackendDataReset.cs:72-88`.
- Xóa cache liên quan không chạy: phép `is` trên đối tượng kiểu luôn sai `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Reset/BackendDataReset.cs:107`. Cùng lỗi ở `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:354` và `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorkerAsync.cs:250`.
- Xóa toàn bộ: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:523`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:528-538`, xóa dữ liệu không xóa dòng trạng thái `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:161` (khác `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:186`); gọi từ `HIS/Plugins/HIS.Desktop.Plugins.LocalCacheManager/LocalCacheManager/ProcessData.cs:93`.
- Làm trống kho cục bộ: `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:353`, xóa tệp `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:361-366`, biến thể 2 theo danh sách khai báo `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:369-379`.
- Đổi chi nhánh: `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:921` → `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Branch/BranchDataWorker.cs:169`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Branch/BranchDataWorker.cs:176`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Branch/BranchDataWorker.cs:179`; từ điển giá theo chi nhánh chỉ dựng khi rỗng `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Branch/BranchDataWorker.cs:58-81`.
- Kênh lệnh: hằng `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:58-63`, cấu hình `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:70`, tách 3 phần `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:74-75`, đăng ký `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:86-87`, bỏ qua máy phát `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:147-156`, `TruncateCache` `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:158-172`, `RestartApp` `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:173-184`.
- Kênh đẩy hai chiều: hub và kênh `HIS/HIS.Desktop.LocalStorage.PubSub/PubSubProcessor.cs:39`, `HIS/HIS.Desktop.LocalStorage.PubSub/PubSubProcessor.cs:40`; kết nối lại `HIS/HIS.Desktop.LocalStorage.PubSub/PubSubAction.cs:76-83`; nhận `HIS/HIS.Desktop.LocalStorage.PubSub/PubSubAction.cs:190`, lọc 30 giây và mã trùng `HIS/HIS.Desktop.LocalStorage.PubSub/PubSubAction.cs:209`; làm mới cache chỉ hiện thông báo `HIS/HIS.Desktop.LocalStorage.PubSub/PubSubAction.cs:489-500`; khởi động lại `HIS/HIS.Desktop.LocalStorage.PubSub/PubSubAction.cs:501`. Header token `Common/Inventec.Common/Inventec.Common.WSPubSub/PubSubClient.cs:122`. Nơi phát: `HIS/Plugins/HIS.Desktop.Plugins.ChanelManager/Run/frmChanelManager.cs:201`.
- Xóa sau khi sửa danh mục: `HIS/Plugins/HIS.Desktop.Plugins.HisMestMatyDepaList/HIS.Desktop.Plugins.HisMestMatyDepaList/HisMestMatyDepaList/frmHisMestMatyDepaList.cs:653`. Báo thay đổi từ màn hình danh mục: `HIS/Plugins/HIS.Desktop.Plugins.HisMediOrg/HisMediOrg/frmHisMediOrg.cs:1628`.

### 6.7 Nguồn cho 3.7 (đồng thời)

- Bảng băm an toàn đa luồng nhưng kiểm tra rồi thêm không nguyên tử: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:107`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:134`.
- Khóa loại trừ mặc định tắt: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorkerSet.cs:38`; lời gọi mặc định truyền tắt `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:78`.
- Thay thế RAM: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:484-508`. Đồng bộ lên RAM chạy trên tác vụ nền: `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:165`.

### 6.8 Nguồn cho section 4

- Thao tác: kiểm tra có khóa `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:568`; thời điểm nạp theo kiểu chạy `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker__SyncTime.cs:142`, dùng ở `HIS/Plugins/HIS.Desktop.Plugins.LocalCacheManager/LocalCacheManager/frmLocalCacheManager__Load.cs:133`.
- Bảng trạng thái biến thể 1: `HIS/Plugins/HIS.Desktop.Library.CacheClient/Sqlites/SqliteDataBaseCreate.cs:65-78`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/Sqlites/SHC_SYNC.cs:26`, tên cột `HIS/Plugins/HIS.Desktop.Library.CacheClient/SerivceConfig.cs:38-46`; ghi `LAST_DB_MODIFY_TIME` `HIS/Plugins/HIS.Desktop.Library.CacheClient/Sqlites/SqliteSet.cs:85-91`; ánh xạ kiểu `HIS/Plugins/HIS.Desktop.Library.CacheClient/Sqlites/SqliteDataBaseCreate.cs:33-53`; làm trống khi trùng `ID` `HIS/Plugins/HIS.Desktop.Library.CacheClient/Sqlites/Checker.cs:39-44`; làm trống trước khi ghi `HIS/Plugins/HIS.Desktop.Library.CacheClient/Sqlites/SqliteSet.cs:50`.
- Bản ghi trạng thái biến thể 2: `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheStoreStateRDO.cs:26-33`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/Redis/RedisWorker.cs:176`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/Redis/RedisWorker.cs:194`.
- Danh sách khai báo: `HIS/HIS.Desktop.XmlCacheMonitor/CacheMonitorKeyData.cs:24-33`, `HIS/HIS.Desktop.XmlCacheMonitor/CacheMonitorKeyStore.cs:79-93`, `HIS/HIS.Desktop.XmlCacheMonitor/XmlCacheMonitorConfig.cs:39`; khóa tệp `HIS/HIS.Desktop/App.config:73`, `HIS/HIS.Desktop/App.config:74`; tệp thứ hai chỉ để hiển thị `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheMonitor/RamMonitorGet.cs:27`.
- API bản ghi theo dõi: `HIS/Plugins/HIS.Desktop.Library.CacheClient/RequestUriStore.cs:27-30`.
- Thông điệp: `HIS/HIS.Desktop.LocalStorage.PubSub/ADO/PubSubADO.cs:27-38`; định dạng kênh lệnh `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:133`.

### 6.9 Nguồn cho khóa cấu hình và loại dữ liệu

- Khóa cấu hình theo người dùng: `HIS/HIS.Desktop/AppConfigKeys.cs:27`, `HIS/HIS.Desktop/AppConfigKeys.cs:30`, `HIS/HIS.Desktop/AppConfigKeys.cs:33`, `HIS/HIS.Desktop/AppConfigKeys.cs:36`.
- Khóa toàn viện: `HIS/HIS.Desktop.LocalStorage.BackendData/Base/HisConfigKeys.cs:29`, `HIS/HIS.Desktop.LocalStorage.BackendData/Base/HisConfigKeys.cs:31`, đọc ở `HIS/HIS.Desktop.LocalStorage.BackendData/Core/CFG/HisConfigCFG.cs:31`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/CFG/HisConfigCFG.cs:49`; nạp nền `HIS/HIS.Desktop/HisConfigKeys.cs:37`; máy chủ phát tin `HIS/HIS.Desktop.LocalStorage.PubSub/Config/HisConfigCFG.cs:31`, `HIS/HIS.Desktop.LocalStorage.PubSub/Config/HisConfigCFG.cs:32`, tách `|` `HIS/HIS.Desktop.LocalStorage.PubSub/Config/HisConfigCFG.cs:56`.
- `AcceptTypes`: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/TypeCollection.cs:33-183`; không được áp dụng `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:44`.
- Đường tải riêng: xã ghép tên `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:50-61`; gộp thuốc–vật tư `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:70`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/MedicineMaterialTypeComboGetBehavior.cs:48`; mẫu ba nhánh kho chia sẻ/nén/thường `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:77-94`; `SDA_TRANSLATE` `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:135-148`; `V_HIS_USER_ROOM` `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:180-196`; giá dịch vụ theo chi nhánh `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:219`; loại thuốc sắp xếp `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:267-286`.
- Filter bắt buộc theo người dùng: `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:406-438`.

### 6.10 Nguồn cho section 5 (mẫu dùng ở module)

- Lọc `IS_ACTIVE` ở phía gọi: `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:198`.
- Lấy danh sách trong vòng lặp (mẫu cần tránh): `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:668`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:835`.
- Báo thay đổi cho nhiều khóa liên quan cùng lúc: `HIS/Plugins/HIS.Desktop.Plugins.MedicineTypeCreate/MedicineTypeCreate/frmMedicineTypeCreate.cs:4802`.

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

- **Biến thể 1 là SQLite** trong tệp `DB\HIS\HIS.SqliteDBLocal.db` dưới thư mục ứng dụng (`HIS/Plugins/HIS.Desktop.Library.CacheClient/Sqlites/SQLiteDatabaseWorker.cs:41`), qua thư viện `Common/Inventec.Common/Inventec.Common.Sqlite/Inventec.Common.Sqlite/SQLiteDatabase.cs:29`. Tham số khóa của thao tác đọc bị bỏ qua, tên bảng lấy theo kiểu (`HIS/Plugins/HIS.Desktop.Library.CacheClient/Sqlites/SqliteWorker.cs:41`).
- **Biến thể 2 là Redis** chạy như dịch vụ Windows tên `Redis` trên chính máy trạm (`HIS/Plugins/HIS.Desktop.Library.CacheClient/Redis/RedisConstans.cs:28`). Client tự khởi động dịch vụ bằng `sc start` (`HIS/Plugins/HIS.Desktop.Library.CacheClient/Redis/RedisWorker.cs:265`) và tự cài từ thư mục `Integrate\Cache\Setup\Redis` (`HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:171`), cần quyền quản trị. Thư viện tạo kết nối mặc định khi không truyền máy chủ (`Common/Inventec.Common/Inventec.Common.RedisCache/Inventec.Common.RedisCache/RedisCacheBase.cs:62`). Bản viết lại nên chọn một kho nhúng trong tiến trình thay vì phụ thuộc dịch vụ hệ điều hành.
- **Kho chia sẻ là backend RDCACHE**, base URI lấy từ khóa `KEY__RDCACHE_BASE_URI` (`HIS/HIS.Desktop.LocalStorage.ConfigSystem/Keys.cs:43`, `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:74`). URI cụ thể nằm trong DLL ở `lib/`.
- **Kênh lệnh là socket UDP** với bộ đệm nhận 1024 byte (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:80`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:89-95`), xử lý trên luồng giao diện qua `Invoke` (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:123`). Không có xác thực người phát. Lệnh `TruncateCache` hiện `MessageBox` thường.
- **Kênh đẩy hai chiều là SignalR** (`Common/Inventec.Common/Inventec.Common.WSPubSub/PubSubClient.cs:121`).
- **Bộ hẹn giờ là `System.Windows.Forms.Timer`**, chạy trên luồng giao diện, việc nặng đẩy sang `Thread`/`Task` (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:103`).
- **Token phiên trên dòng lệnh và trong log.** Chuỗi dòng lệnh chứa `TokenCode` (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:133`) và được ghi nguyên văn vào log mức Info (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:138`). Dòng lệnh tiến trình đọc được bởi người dùng khác trên cùng máy. Bản viết lại không nên truyền token qua dòng lệnh, và không ghi token vào log.
- **Kiểm tra tiến trình theo chuỗi con tên** (`HIS/HIS.Desktop/CloseAllApp.cs:169`), không theo phiên người dùng. Trên máy nhiều phiên đăng nhập, tiến trình của phiên khác chặn phiên này.
- **Câu lệnh SQL ghép chuỗi không bao nháy** khi xóa dòng trạng thái: `KEY = ` + khóa (`HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:195`, `HIS/HIS.Desktop/Modules/Main/SqliteProcess.cs:284-289`).
- **Hàm thời điểm nạp theo tham số kiểu luôn trả rỗng** (`HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker__SyncTime.cs:83`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker__SyncTime.cs:139`); nhánh cập nhật ghi biến tạm thay vì kết quả (`HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker__SyncTime.cs:48`).
- **Kiểm tra `typeof(T) is X` luôn sai** (ba chỗ ở 6.6). Hệ quả: việc gắn filter chi nhánh ở `SetOtherFilterQuery` và xóa cache liên quan không chạy. Filter chi nhánh vẫn có nhờ đường tải riêng ở 6.9.
- **Lỗi tải bị nuốt.** Loại không khớp tiền tố tạo `NullReferenceException` rồi chỉ ghi cảnh báo (6.3); kết quả không có giá trị được lưu RAM vĩnh viễn (B2).
- **Bảng băm RAM là `ConcurrentDictionary<Type, object>`**; khóa loại trừ là một `object` tĩnh dùng chung.
- **Hàm đồng bộ lên RAM gọi `GetAll()` hai lần chỉ để ghi log** (`HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:208`).

## 8. Câu hỏi mở / suy luận chưa xác minh

- [Suy luận] Tiến trình đồng bộ ngoài đọc bản ghi theo dõi thay đổi và dữ liệu mới từ backend, ghi vào kho cục bộ và bật cờ chờ nạp (`IS_MODIFIED = 1` / `IsWaitingSync = true`). Không có mã nguồn trong repo. Cách xác minh: lấy mã hoặc theo dõi tệp CSDL khi tiến trình chạy.
- [Suy luận] Độ trễ để một thay đổi danh mục tới máy trạm khác xấp xỉ chu kỳ đồng bộ theo bản ghi theo dõi cộng chu kỳ đồng bộ lên RAM.
- [Suy luận] Câu lệnh xóa dòng trạng thái không bao nháy khiến điều kiện `KEY = MOS.EFMODEL...` sai cú pháp, nên dòng trạng thái không bị xóa. Cần chạy thử trên tệp CSDL thật.
- [Suy luận] Sau khi đổi chi nhánh, từ điển giá dịch vụ theo chi nhánh vẫn giữ dữ liệu chi nhánh cũ vì việc xóa cache liên quan không chạy (lỗi `is`). Cần xác nhận `ChangeBranch` có gọi `ResetServicePaty` ở chỗ khác hay không.
- [Suy luận] Khởi tạo cấu trúc kho cục bộ biến thể 1 chạy song song với nạp trước, nên lần ghi đầu có thể gặp bảng trạng thái chưa tạo. Lỗi được bắt, nhưng dòng trạng thái có thể thiếu.
- [Suy luận] Ở `SetOtherFilterQuery`, khi màn hình truyền filter cho phòng của người dùng, code lấy thuộc tính từ kiểu thực thể rồi gán vào đối tượng filter khác kiểu, nên phép gán ném lỗi và bị nuốt. Filter tên đăng nhập vẫn có nhờ đường tải riêng.
- [Suy luận] Biến thể 2 kết nối tới máy chủ mặc định của thư viện (máy cục bộ) vì không truyền địa chỉ.
- Bản dịch danh mục theo ngôn ngữ không bao giờ được áp vì ngôn ngữ bị gán rỗng trước khi kiểm tra lúc đăng nhập. Chưa rõ đây là cố ý tắt hay lỗi. Cần quyết định khi viết lại.
- Thông điệp "làm mới cache" của kênh đẩy hai chiều không vô hiệu hóa gì. Chưa rõ backend kỳ vọng client làm gì.
- Hai kênh đọc cùng khóa `HIS.Desktop.PubSubServerInfo` nhưng tách bằng ký tự khác nhau (`:` và `|`). Chưa rõ một bản cài thực tế bật được cả hai cùng lúc hay không.
- Nội dung tệp danh sách khai báo kho cục bộ của từng bản cài chưa biết, nên chưa biết loại nào thực sự được lưu bền.
- URI và contract của backend RDCACHE nằm trong DLL ở `lib/`, chưa xác minh.
- Chưa rõ vì sao `LIS` và `HTC` dùng lời gọi đọc thường còn các backend khác dùng phiên bản đọc luồng. Khác biệt này ảnh hưởng cách xử lý HTTP 401 (xem [04-backend-communication.md mục 8](04-backend-communication.md#8-câu-hỏi-mở--suy-luận-chưa-xác-minh)).
