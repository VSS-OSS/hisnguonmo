# HIS Desktop — Bộ tài liệu kiến trúc hệ thống

> Phạm vi: toàn bộ client HIS Desktop ở mức kiến trúc · Nguồn chính: repo `hisnguonmo` · Mức xác minh: từng file ghi riêng

## 1. Mục đích

Bộ tài liệu này mô tả HIS Desktop theo cách **không phụ thuộc ngôn ngữ lập trình**: hệ thống gồm những thành phần nào, các luồng hoạt động chạy ra sao, contract dữ liệu là gì và hệ thống được vận hành thế nào. Mục tiêu là một đội có thể viết lại client bằng ngôn ngữ hoặc nền tảng khác mà vẫn giữ đúng hành vi, không cần đọc mã C# để hiểu.

Bộ tài liệu chỉ mô tả **phía client**. Logic nghiệp vụ phía backend nằm ngoài repo, nên chỉ được mô tả qua contract mà client gọi.

## 2. Mục lục

| # | File | Nội dung |
|---|------|----------|
| 00 | [00-index.md](00-index.md) | Mục lục, cách đọc, thuật ngữ |
| 01 | [01-system-overview.md](01-system-overview.md) | Bối cảnh hệ thống, thành phần, phân hệ nghiệp vụ |
| 02 | [02-bootstrap-login-session.md](02-bootstrap-login-session.md) | Khởi động, đăng nhập, phiên làm việc, token |
| 03 | [03-plugin-lifecycle.md](03-plugin-lifecycle.md) | Phát hiện, đăng ký, mở và giải phóng module; giao tiếp liên module |
| 04 | [04-backend-communication.md](04-backend-communication.md) | Contract request/response, xử lý lỗi, thông báo |
| 05 | Danh mục API: [05-api-catalog-his.md](05-api-catalog-his.md), [05-api-catalog-others.md](05-api-catalog-others.md), URI ngoài kho dùng chung [05-api-extra.md](05-api-extra.md) (5 phụ lục) | Toàn bộ URI client gọi, nhóm theo backend |
| 06 | [06-data-cache.md](06-data-cache.md) | Cache dữ liệu danh mục nhiều tầng, đồng bộ |
| 07 | [07-configuration.md](07-configuration.md) | Các lớp cấu hình và thứ tự ưu tiên |
| 08 | [08-print-pipeline.md](08-print-pipeline.md) | Luồng in, mẫu in, template, ký số |
| 09 | [09-localization.md](09-localization.md) | Đa ngôn ngữ |
| 10 | [10-ui-conventions.md](10-ui-conventions.md) | Quy ước hành vi giao diện dùng chung |
| 11 | [11-data-conventions.md](11-data-conventions.md) | Quy ước dữ liệu, thực thể lõi |
| 12 | [12-integrations.md](12-integrations.md) | Tích hợp ngoài (BHYT, ký số, thiết bị…) |
| 13 | [13-operations.md](13-operations.md) | Luồng vận hành: build, cài đặt, cập nhật, log, sự cố |
| 14 | [14-porting-guide.md](14-porting-guide.md) | Hướng dẫn chuyển đổi sang nền tảng khác |
| 15 | [15-api-call-matrix.md](15-api-call-matrix.md) (7 phụ lục, tệp dữ liệu `data/api-call-matrix.tsv`) | Ma trận tham chiếu API: sửa một URI thì phải kiểm tra module, tệp, dòng nào |

Thứ tự đọc gợi ý: 01 → 02 → 03 → 04 → 06 → 07, sau đó đọc theo nhu cầu, và cuối cùng là 14.

## 3. Cách đọc — cấu trúc hai lớp

Mỗi file chủ đề có cùng một khung:

| Section | Lớp | Nội dung |
|---------|-----|----------|
| 1. Mục đích và phạm vi | — | Chủ đề nói về gì, không nói về gì |
| 2. Khái niệm | — | Thuật ngữ trung lập, liên kết tới [mục 5](#5-thuật-ngữ) |
| 3. Đặc tả hành vi | **Đặc tả** | Luồng, bước, input/output, trạng thái, xử lý lỗi, sơ đồ |
| 4. Contract dữ liệu / giao diện | **Đặc tả** | Cấu trúc dữ liệu trao đổi, tham số, kết quả |
| 5. Quy tắc và bất biến | **Đặc tả** | Điều phải luôn đúng, bản viết lại phải giữ |
| 6. Hiện thực hiện tại | **Hiện thực** | Class, file, `path:line`, cấu hình trong code hiện tại |
| 7. Điểm gắn nền tảng | **Hiện thực** | Phần phụ thuộc nền tảng hiện tại và thư viện đóng, lưu ý khi chuyển đổi |
| 8. Câu hỏi mở | — | Suy luận chưa xác minh, khoảng trống bằng chứng |

- **Lớp đặc tả** (section 3–5) là phần cần giữ khi viết lại. Lớp này không dùng khái niệm riêng của một nền tảng.
- **Lớp hiện thực** (section 6–7) chỉ cho biết hành vi đó đang nằm ở đâu trong code. Bản viết lại không bắt buộc phải giữ cấu trúc này.

## 4. Quy ước bằng chứng

- Dẫn chiếu code có dạng `path:line`, tính từ gốc repo, ví dụ `HIS/HIS.Desktop/Program.cs:12`.
- Đầu mỗi file có dòng **Mức xác minh**:
  - **Đã đọc code**: mọi khẳng định trong lớp đặc tả đều có nguồn ở section 6.
  - **Một phần**: có khẳng định chưa có nguồn, và chúng được gắn nhãn.
- Nhãn `[Suy luận]` đánh dấu nội dung suy ra từ tên gọi, cấu trúc hoặc ngữ cảnh mà chưa thấy code chứng minh. Mọi `[Suy luận]` đều được gom lại ở section 8 của file đó.
- Số lượng như số plugin hay số URI là ảnh chụp tại thời điểm viết. Mỗi số đều kèm lệnh để đếm lại.
- Tài liệu không ghi URL máy chủ thật, tài khoản, mật khẩu, khóa hay chứng thư.

## 5. Thuật ngữ

### 5.1 Thuật ngữ kỹ thuật

| Thuật ngữ trung lập | Tên trong code hiện tại | Định nghĩa |
|---------------------|-------------------------|------------|
| Shell | `HIS.Desktop` (`frmMain`) | Ứng dụng chủ: khởi động, đăng nhập, dựng menu, chứa các module |
| Module | Plugin (`HIS.Desktop.Plugins.*`, `EMR.*`, `LIS.*`, `ACS.*`) | Đơn vị chức năng nghiệp vụ độc lập, nạp động, có định danh duy nhất |
| Định danh module | ModuleLink | Chuỗi định danh duy nhất của module, ví dụ `HIS.Desktop.Plugins.TransactionBill` |
| Điểm vào module | Processor | Thành phần được shell gọi khi người dùng mở module |
| Bộ dựng module | Factory + Behavior | Phân tích tham số đầu vào và dựng màn hình |
| Màn hình | Form / UserControl (UC) | Giao diện của một module; có thể mở dạng cửa sổ hoặc tab |
| Thành phần UI dùng chung | `HIS.UC.*` | Khối giao diện tái sử dụng nhúng trong nhiều module |
| Thư viện nghiệp vụ dùng chung | Library plugin (`HIS.Desktop.Plugins.Library.*`) | Logic hoặc hộp thoại dùng chung giữa module, không có menu riêng |
| Bộ xử lý mẫu in | MPS Processor (`MPS.Processor.MpsXXXXXX`) | Nhận dữ liệu nghiệp vụ, đổ vào template để tạo bản in |
| Gói dữ liệu in | PDO | Dữ liệu đầu vào của một mẫu in |
| Lớp truy cập backend | BackendAdapter / ApiConsumer | Gửi request tới backend, nhận và giải mã response |
| Kho định tuyến URI | `*RequestUriStore` | Danh sách hằng URI theo backend |
| Tham số chung | CommonParam | Đối tượng đi kèm request/response: phân trang, thông báo lỗi |
| Cache danh mục | BackendDataWorker | Bộ nhớ đệm nhiều tầng cho dữ liệu danh mục |
| Cấu hình toàn viện | HisConfig | Khóa cấu hình hệ thống lấy từ backend |
| Cấu hình theo người dùng | ConfigApplication | Cấu hình ứng dụng theo người dùng hoặc máy |
| Cấu hình máy trạm | `App.config` / ConfigSystem | Cấu hình cục bộ: địa chỉ backend, tham số chạy |
| Cấu hình dùng chung SDA | SdaConfig / SdaConfigKey | Khóa cấu hình dùng chung giữa các ứng dụng, lưu ở backend SDA |
| Cấu hình phân hệ | LisConfig / EmrConfig | Khóa cấu hình riêng của phân hệ xét nghiệm và bệnh án điện tử |
| Trạng thái control ghi nhớ | ControlState | Giá trị control (checkbox, toggle…) được lưu lại giữa các lần dùng |
| Token phiên | TokenCode | Chuỗi định danh phiên đăng nhập, gửi kèm mỗi request |
| Kho chuỗi ngôn ngữ | Resource (`Lang.*`, `Message.*`) | Chuỗi hiển thị theo ngôn ngữ |
| Đối tượng truyền dữ liệu | ADO / RDO | Mô hình dữ liệu phía client, mở rộng từ thực thể backend |
| Thực thể backend | EFMODEL (`HIS_*`, `V_HIS_*`) | Mô hình dữ liệu dùng chung với backend; `V_` là view |
| Registry module | `GlobalVariables.currentModuleRaws` | Danh sách module người dùng được phép mở trong phiên, tra theo định danh module. Xem [03](03-plugin-lifecycle.md) |
| Kênh backend | ApiConsumer trong `ApiConsumers` | Kết nối logic tới một backend: địa chỉ gốc, token, mã ngôn ngữ. Xem [04](04-backend-communication.md) |
| Hành động mất phiên | `ActionLostToken` / `SessionManager` | Việc client làm khi backend báo chưa xác thực: kết thúc phiên, về đăng nhập |
| Kho cục bộ | Cache local (SQLite hoặc Redis, `CacheType`) | Kho bền trên máy trạm cho cache danh mục. Xem [06](06-data-cache.md) |
| Kho chia sẻ | RDCACHE | Kho cache đọc chung qua backend, chỉ đọc. Xem [06](06-data-cache.md) |
| Lớp cấu hình L1–L10 | — | Cách đánh số các nguồn cấu hình theo phạm vi và thời điểm nạp, định nghĩa ở [07 mục 3](07-configuration.md) |
| Quy tắc giao diện | `SDA_HIDE_CONTROL`, `SDA_CUSTOMIZE_BUTTON`, `SDA_CUSTOMIZE_UI` | Dữ liệu ẩn control, đổi nhãn, phím tắt nút, khớp theo đường dẫn tên thành phần (lớp L8) |
| Mã mẫu in | Print type code `MpsXXXXXX` | Định danh một mẫu in; mỗi mã có một bộ xử lý và một gói dữ liệu in. Xem [08](08-print-pipeline.md) |
| Key chung / key riêng | `SetCommonKey` / key của bộ xử lý | Giá trị đổ vào template: key chung dùng cho mọi mẫu, key riêng do bộ xử lý ghi |
| Thư viện in | `HIS.Desktop.Plugins.Library.Print*` | Thư viện nghiệp vụ lấy dữ liệu và gọi mẫu in cho một nhóm phiếu |
| Nhật ký in | Print log | Bản ghi mỗi lần in gửi lên backend báo cáo, dùng đếm số lần in |
| Thời gian số | `long` `yyyyMMddHHmmss` | Mốc thời gian dạng số 14 chữ số, không mang múi giờ. Xem [11](11-data-conventions.md) |
| Kênh lệnh vận hành | Subscribe UDP (`frmMainPlus__Subcrib`) | Kênh nhận lệnh từ xa: xóa cache, khởi động lại, tải log. Xem [13](13-operations.md) |

### 5.2 Thuật ngữ nghiệp vụ

| Thuật ngữ | Thực thể | Định nghĩa |
|-----------|----------|------------|
| Bệnh nhân | `HIS_PATIENT` / `V_HIS_PATIENT` | Thông tin hành chính của người bệnh |
| Điều trị (hồ sơ điều trị) | `HIS_TREATMENT` / `V_HIS_TREATMENT` | Một đợt điều trị, từ tiếp nhận đến ra viện |
| Đối tượng thanh toán theo thời gian | `V_HIS_PATIENT_TYPE_ALTER` | Thông tin BHYT hoặc đối tượng áp dụng trong đợt điều trị |
| Yêu cầu dịch vụ | `HIS_SERVICE_REQ` / `V_HIS_SERVICE_REQ` | Một lần chỉ định dịch vụ: khám, xét nghiệm, chẩn đoán hình ảnh, thủ thuật… |
| Dịch vụ thực hiện | `HIS_SERE_SERV` / `V_HIS_SERE_SERV` | Một dịch vụ cụ thể trong yêu cầu, có giá và phần BHYT chi trả |
| Phiếu xuất | `HIS_EXP_MEST` | Phiếu xuất kho, gồm cả đơn thuốc |
| Phiếu nhập | `HIS_IMP_MEST` | Phiếu nhập kho |
| Mã bệnh | `HIS_ICD` | Mã bệnh theo ICD |
| Khoa / Phòng / Giường | `HIS_DEPARTMENT` / `HIS_ROOM` / `HIS_BED` | Cơ cấu tổ chức nơi điều trị |
| Giao dịch | `HIS_TRANSACTION` | Tạm ứng, thanh toán, hoàn tiền |
| Buồng bệnh | `HIS_BED_ROOM` | Buồng điều trị nội trú thuộc một khoa |
| Lượt nằm buồng | `HIS_TREATMENT_BED_ROOM` | Một lần bệnh nhân của một đợt điều trị nằm trong một buồng bệnh |
| Nhật ký giường | `HIS_BED_LOG` | Lịch sử bệnh nhân nằm giường theo thời gian |
| Chuyển khoa | `HIS_DEPARTMENT_TRAN` | Một lần chuyển đợt điều trị sang khoa khác |
| Kho | `HIS_MEDI_STOCK` | Kho thuốc, vật tư |

Nguồn của 5.2: `CLAUDE.md` mục 4. Quan hệ giữa các thực thể được mô tả ở [11-data-conventions.md](11-data-conventions.md).

### 5.3 Các backend client gọi tới

Client giữ một kết nối logic tới mỗi backend. Địa chỉ của từng backend lấy từ cấu hình máy trạm (`HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:130` cho MOS; các backend khác khai báo cùng file).

| Mã | Biến địa chỉ | Có kho URI riêng | Vai trò |
|----|--------------|------------------|---------|
| MOS | `URI_API_MOS` | `HisRequestUriStore` | Backend nghiệp vụ bệnh viện chính. URI có tiền tố `api/His…` |
| ACS | `URI_API_ACS` | `AcsRequestUriStore` | Xác thực, người dùng, phân quyền [Suy luận từ tên module `ACS.Desktop.Plugins.*`] |
| SDA | `URI_API_SDA` | `SdaRequestUriStore` | Danh mục và cấu hình hệ thống dùng chung [Suy luận] |
| SAR | `URI_API_SAR` | `SarRequestUriStore` | Báo cáo [Suy luận] |
| MRS | `URI_API_MRS` | `MrsRequestUriStore` | Báo cáo [Suy luận] |
| HTC | `URI_API_HTC` | `HtcRequestUriStore` | [Suy luận: chưa rõ] |
| LIS | `URI_API_LIS` | `LisRequestUriStore` | Xét nghiệm |
| EMR | `URI_API_EMR` | — | Bệnh án điện tử, ký số |
| PACS | `URI_API_PACS` | `PacRequestUriStore` | Chẩn đoán hình ảnh [Suy luận] |
| TOS | `URI_API_TOS` | `TosRequestUriStore` | Kết nối terminal và thiết bị [Suy luận từ URI `api/TosConnector/ConnectTerminal`, xem [12-integrations.md](12-integrations.md)] |
| FSS | `URI_API_FSS` | — | Lưu trữ file [Suy luận từ `Common/Inventec.Fss.Client`] |
| SCN, HID, TYT, QCS, VVA, CRM, MCH, HSSK, HPS, MPS | `URI_API_*` | — | Chưa xác định vai trò [Suy luận: chưa rõ] |

Danh sách consumer khởi tạo theo token nằm ở `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:27`. Chi tiết xem [04-backend-communication.md](04-backend-communication.md).

## 6. Quan hệ với các tài liệu khác

- `docs/{ModuleLink}.md` là tài liệu hiện thực của **từng module**: UI, API dùng, cấu hình, changelog. Các file này gắn với C# và được cập nhật mỗi khi sửa plugin.
- `docs/system/` (bộ này) là **đặc tả lõi** dùng chung cho mọi module. Khi mô tả một module trong ngữ cảnh chuyển đổi, đọc bộ này trước rồi mới đọc docs module.
- `.claude/rules/*.md` là quy tắc code cho C# hiện tại, không phải đặc tả hành vi.

## 7. Câu hỏi mở

- Tên đầy đủ và vai trò chính xác của các backend có nhãn `[Suy luận]` ở mục 5.3. Cần đội backend xác nhận.
- Định nghĩa EFMODEL và hằng `IMSys.DbConfig` nằm trong repo `lib/`, hiện không có trong workspace.
- Danh sách câu hỏi mở hợp nhất của cả bộ tài liệu nằm ở [14-porting-guide.md mục 8](14-porting-guide.md#8-câu-hỏi-mở-hợp-nhất).
