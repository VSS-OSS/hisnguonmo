# 14 — Hướng dẫn chuyển đổi

> Mức xác minh: **Tổng hợp.** File này không đưa ra bằng chứng mới. Mọi khẳng định dẫn về file chủ đề 01–13; bằng chứng `path:line` nằm ở section 6 của file đó. Thứ tự và khuyến nghị trong file là **gợi ý cho đội viết lại**, không phải quyết định đã duyệt.

## 1. Mục đích và phạm vi

File gom section 7 (điểm gắn nền tảng) và section 8 (câu hỏi mở) của mọi file chủ đề thành một hướng dẫn duy nhất cho đội viết lại client bằng ngôn ngữ hoặc nền tảng khác. Nội dung gồm:

- thứ tự chuyển đổi gợi ý theo phụ thuộc giữa các phân hệ (section 3);
- danh sách những thứ phải giữ nguyên để bản mới dùng chung được backend, dữ liệu và cấu hình đang triển khai (section 4);
- bảng ánh xạ khái niệm hiện tại sang vai trò trung lập (section 6);
- phụ thuộc thư viện đóng và phụ thuộc Windows, xếp theo mức rủi ro, kèm lỗi và rủi ro bảo mật không nên chép sang bản mới (section 7);
- danh sách câu hỏi mở hợp nhất (section 8).

Ngoài phạm vi: thiết kế kiến trúc đích, chọn ngôn ngữ hay framework, ước lượng công sức, và đặc tả từng module nghiệp vụ (xem `docs/{ModuleLink}.md`).

## 2. Cách dùng file này

| Câu hỏi của đội viết lại | Đọc ở đâu |
|--------------------------|-----------|
| Bắt đầu từ phân hệ nào? | Section 3 |
| Cái gì đổi được, cái gì không? | Section 4, rồi section 5 của file chủ đề tương ứng |
| Khái niệm X của code hiện tại tương ứng với gì? | Section 6 |
| Thư viện nào phải tìm thay thế, cái nào chưa có contract? | Section 7.1–7.3 |
| Hành vi nào là lỗi, không nên tái hiện? | Section 7.4–7.5 |
| Cần hỏi ai, hỏi gì trước khi viết? | Section 8 |

Ký hiệu nguồn `[02, 04]` nghĩa là nội dung gom từ file `02-…` và `04-…`. Mã `S1…`, `K1…` là mã cục bộ trong file này.

## 3. Thứ tự chuyển đổi gợi ý

Thứ tự dưới đây đi theo phụ thuộc dữ liệu lúc chạy: phân hệ ở bước sau dùng kết quả của bước trước. Đây là gợi ý; đội viết lại có thể chia lát dọc (một module nghiệp vụ chạy xuyên mọi tầng) miễn tôn trọng các phụ thuộc này.

```mermaid
flowchart TD
    X1["Nền dùng chung: quy ước dữ liệu (11) và đa ngôn ngữ (09)"]
    S0["Bước 0: cấu hình máy trạm L1, L2 (07)"]
    S1["Bước 1: giao tiếp backend (04, 05) và phiên (02)"]
    S2["Bước 2: cache danh mục (06) và cấu hình L4 đến L8 (07)"]
    S3["Bước 3: khung module (03) và quy ước giao diện (10)"]
    S4["Bước 4: in ấn (08)"]
    S5["Bước 5: tích hợp ngoài (12)"]
    S6["Song song: vận hành (13)"]
    M["Module nghiệp vụ"]
    S0 --> S1 --> S2 --> S3
    S3 --> S4
    S3 --> S5
    S4 --> M
    S5 --> M
    S3 --> M
    X1 -.-> S1
    X1 -.-> S3
    X1 -.-> S4
    S6 -.-> M
```

| Bước | Phân hệ | Vì sao ở vị trí này | Điều kiện coi là xong (gợi ý) |
|------|---------|---------------------|-------------------------------|
| Nền | Quy ước dữ liệu [11], đa ngôn ngữ [09] | Mọi tầng đều đọc thời gian số, cờ `1`, mã ngôn ngữ và kho chuỗi | Bộ chuyển đổi thời gian số và bộ tra chuỗi chạy đúng các bất biến ở [11 §5](11-data-conventions.md#5-quy-tắc-và-bất-biến) và [09 §5](09-localization.md#5-quy-tắc-và-bất-biến) |
| 0 | Cấu hình máy trạm L1, L2 [07] | Địa chỉ mọi backend lấy từ đây; kết nối tạo trước khi nạp L1 mang địa chỉ rỗng (bất biến 07-1) | Đọc được tệp cấu hình đang triển khai mà không đổi tên khóa |
| 1 | Giao tiếp backend [04], danh mục URI [05], phiên [02] | Cấu hình toàn viện L4, L5 được nạp **trước** đăng nhập qua chính lớp truy cập này (bất biến 02-14); sau đăng nhập mọi lời gọi cần token | Đăng nhập, chọn phòng, mất phiên, đăng xuất chạy đúng [02 §5](02-bootstrap-login-session.md#5-quy-tắc-và-bất-biến) và [04 §5](04-backend-communication.md#5-quy-tắc-và-bất-biến) |
| 2 | Cache danh mục [06], cấu hình L4–L8 [07] | Menu, ô chọn và quy tắc giao diện đều đọc từ đây | Nạp lúc đăng nhập, đồng bộ, vô hiệu hóa theo [06 §5](06-data-cache.md#5-quy-tắc-và-bất-biến) |
| 3 | Khung module [03], quy ước giao diện [10] | Module nghiệp vụ chỉ chạy được khi có registry, cơ chế mở, tab, phím tắt, trạng thái control | Mở một module mẫu bằng định danh, đóng và dọn dẹp đúng [03 §5](03-plugin-lifecycle.md#5-quy-tắc-và-bất-biến) |
| 4 | In ấn [08] | Cần cache, cấu hình máy in và khung module; 416 mã mẫu in là khối lượng lớn nhất sau module | In một mẫu bảng tính và một mẫu văn bản với template hiện có, có nhật ký in |
| 5 | Tích hợp ngoài [12] | Mỗi tích hợp gắn vào một nhóm module; nhiều tích hợp phụ thuộc thư viện chưa có contract (section 7.2) | Từng tích hợp có contract xác nhận trước khi viết |
| Song song | Vận hành [13] | Cập nhật, log, giám sát không chặn chức năng nhưng phải có trước khi triển khai thử | Cơ chế cập nhật và log được duyệt bởi đội vận hành |

Hai điểm cần lưu ý khi lập kế hoạch:

- **Bước 1 và bước 2 đan nhau.** Cấu hình toàn viện được nạp hai lần, trước và sau đăng nhập (bất biến 02-14). Lần đầu chạy khi chưa có token ([07 §8](07-configuration.md#8-câu-hỏi-mở--suy-luận-chưa-xác-minh)).
- **Khung module nên xong trước khi chuyển module hàng loạt.** Hiện có khoảng 1043 thư mục module ([01](01-system-overview.md)); mọi module phụ thuộc cách nhận tham số, cách mở module khác và lớp nền màn hình.

## 4. Những thứ phải giữ nguyên để tương thích

Danh sách này áp dụng khi bản viết lại phải chạy cùng backend, dữ liệu cấu hình và template đang triển khai. Mỗi dòng dẫn về bất biến gốc.

| # | Phải giữ | Vì sao | Nguồn |
|---|----------|--------|-------|
| G1 | Định danh module (ModuleLink), đúng từng ký tự | Registry, menu và phân quyền tra theo chuỗi này; "một chuỗi, ba nơi" | [03 §5](03-plugin-lifecycle.md#5-quy-tắc-và-bất-biến) bất biến 1; [01 §5](01-system-overview.md#5-quy-tắc-và-bất-biến) bất biến 4 |
| G2 | Chuỗi URI gửi đi, kể cả hoa thường, `/` đầu và khoảng trắng lạ | Chưa xác nhận backend chấp nhận dạng chuẩn hóa | [05 §5](05-api-catalog-his.md#5-quy-tắc-và-bất-biến), [05 §7](05-api-catalog-his.md#7-điểm-gắn-nền-tảng-và-lưu-ý-khi-chuyển-đổi) |
| G3 | Cách gửi tham số: đọc bằng GET với `param` = Base64 của JSON UTF-8; ghi bằng POST với JSON trong thân | Contract với mọi backend | [04 §5](04-backend-communication.md#5-quy-tắc-và-bất-biến) bất biến 1–2 |
| G4 | Header token phiên và mã ứng dụng | Backend xác thực theo header; tên header còn chờ xác minh (section 8, A1) | [04 §5](04-backend-communication.md#5-quy-tắc-và-bất-biến) bất biến 4 |
| G5 | Envelope kết quả và phân trang `Start` = vị trí bản ghi, `Limit` = cỡ trang, tổng ở `Param.Count` | Contract đọc danh sách | [04 §5](04-backend-communication.md#5-quy-tắc-và-bất-biến) bất biến 12 |
| G6 | Thời gian số `yyyyMMddHHmmss`, không múi giờ, số nguyên 64 bit | Dữ liệu lưu và trao đổi | [11 §5](11-data-conventions.md#5-quy-tắc-và-bất-biến) bất biến 1–3 |
| G7 | Cờ đúng khi và chỉ khi bằng `1`; `IS_ACTIVE` ba giá trị khi lọc; cờ cấu hình là chuỗi `"1"` | Đọc rỗng hoặc `0` là sai; serializer phải giữ được giá trị rỗng | [11 §5](11-data-conventions.md#5-quy-tắc-và-bất-biến) bất biến 4–5; [07 §5](07-configuration.md#5-quy-tắc-và-bất-biến) bất biến 6 |
| G8 | Tên khóa cấu hình máy trạm và toàn viện | Dùng lại tệp và bảng cấu hình đang có | [07 §5](07-configuration.md#5-quy-tắc-và-bất-biến) bất biến 4 |
| G9 | Đường dẫn tên thành phần giao diện mà dữ liệu ẩn control, tùy biến nút, tùy biến giao diện đang lưu | Cấu hình của bệnh viện mất tác dụng nếu đường dẫn đổi | [07 §5](07-configuration.md#5-quy-tắc-và-bất-biến) bất biến 8; [10 §7](10-ui-conventions.md#7-điểm-gắn-nền-tảng-và-lưu-ý-khi-chuyển-đổi) |
| G10 | Mã mẫu in, tên key trong template, thứ tự key chung trước key riêng | Template hiện có là tài sản dùng lại | [08 §5](08-print-pipeline.md#5-quy-tắc-và-bất-biến) bất biến 1, 5, 6 |
| G11 | Cú pháp thẻ trong template bảng tính và văn bản | Muốn dùng nguyên template thì bộ dựng mới phải hiểu cú pháp cũ, hoặc phải chuyển đổi toàn bộ template | [08 §7](08-print-pipeline.md#7-điểm-gắn-nền-tảng-và-lưu-ý-khi-chuyển-đổi) |
| G12 | Khóa chuỗi giao diện, tên mã thông báo dùng chung, cú pháp giữ chỗ `{0}` | Đối chiếu được với kho chuỗi và module cũ | [09 §7](09-localization.md#7-điểm-gắn-nền-tảng-và-lưu-ý-khi-chuyển-đổi) |
| G13 | Ba mã ngôn ngữ client `vi`, `en`, `my`, mặc định `vi` | Kho cài đặt cục bộ và backend đang dùng | [09 §5](09-localization.md#5-quy-tắc-và-bất-biến) Q1–Q2 |
| G14 | Trạng thái control gắn với máy trạm, khóa là tên control, ghi gửi đủ danh sách module | Đổi sang gắn theo người dùng là thay đổi hành vi | [10 §5](10-ui-conventions.md#5-quy-tắc-và-bất-biến) bất biến 1, 3 |
| G15 | Phép tính tuổi và số tháng tuổi đang dùng trên phiếu in | Số liệu trên phiếu mới phải khớp phiếu cũ | [11 §7](11-data-conventions.md#7-điểm-gắn-nền-tảng-và-lưu-ý-khi-chuyển-đổi) |
| G16 | Mã khoa gửi BHYT là mã BHYT của khoa, không phải mã khoa nội bộ | Quy định BHXH | [11 §5](11-data-conventions.md#5-quy-tắc-và-bất-biến) bất biến 12 |
| G17 | Mã `9999`, `8888` do client gán trong luồng tra cổng BHYT không được gửi đi | Không phải mã của cổng | [12 §5](12-integrations.md#5-quy-tắc-và-bất-biến) R4 |
| G18 | Contract với dịch vụ cập nhật và quy ước dòng lệnh của tiến trình cập nhật, nếu còn dùng tiến trình đó | Tương thích hạ tầng cập nhật đang chạy | [13 §7](13-operations.md#7-điểm-gắn-nền-tảng-và-lưu-ý-khi-chuyển-đổi) |

Những thứ **không** cần giữ (đổi được mà không ảnh hưởng dữ liệu): kiểu hiển thị cửa sổ lồng nhau khi đăng nhập, cách đăng xuất bằng khởi động lại tiến trình (miễn xóa sạch trạng thái, bất biến 02-5), cách phát hiện module lúc chạy, cách gọi hàm theo tên của phím tắt, định dạng lưu bố cục lưới (người dùng sẽ mất bố cục đã chỉnh nếu không viết bộ chuyển đổi).

## 5. Quy tắc dùng file

1. **File chủ đề là nguồn đúng.** Khi file này và file 01–13 nói khác nhau, theo file chủ đề rồi sửa file này.
2. **Gợi ý không phải quyết định.** Thứ tự ở section 3 và khuyến nghị "nên bỏ, nên đổi" ở section 7 cần đội viết lại duyệt. Mọi thay đổi hành vi so với bản hiện tại phải ghi lại như một quyết định.
3. **Không tái hiện lỗi đã biết một cách vô tình.** Mỗi mục ở 7.5 cần được chọn rõ: sửa, hay giữ để tương thích.
4. **Câu hỏi mở chặn phần liên quan.** Không viết phần phụ thuộc một câu hỏi nhóm A ở section 8 trước khi có contract.
5. **Cập nhật khi file chủ đề đổi.** Khi section 7 hoặc 8 của file 01–13 thay đổi, cập nhật bảng tương ứng ở đây trong cùng lần sửa.
6. **Không chép giá trị bí mật.** Mục bảo mật chỉ ghi vị trí.

## 6. Ánh xạ khái niệm hiện tại sang vai trò trung lập

| Khái niệm hiện tại | Vai trò trung lập | Bắt buộc giữ | Ghi chú khi chuyển đổi | Tài liệu |
|--------------------|-------------------|--------------|------------------------|----------|
| MEF/`Inventec.Desktop.Core.PluginManager`, `[ExtensionOf]`, `[assembly: Plugin]` | Đăng ký và phát hiện module theo định danh | G1 | Thay bằng manifest tĩnh sinh lúc build hoặc bảng đăng ký tường minh | [03](03-plugin-lifecycle.md) |
| Processor → Factory → Behavior → Form/UC | Điểm vào module và dựng màn hình | Mô tả module là tham số cuối; tham số nhận theo kiểu | Đổi `object[]` sang kiểu tham số có tên cho từng module | [03](03-plugin-lifecycle.md) |
| `PluginInstance`, delegate callback | Mở module khác và nhận kết quả trả về | Định danh module đích | Callback cần kiểu hàm có nhãn hoặc trường có tên | [03](03-plugin-lifecycle.md) |
| `GlobalVariables.currentModuleRaws` | Registry module của phiên (đã phân quyền) | Quyền do registry quyết định | Đóng gói sau dịch vụ chỉ đọc; bộ nạp hiện không tự kiểm quyền | [03](03-plugin-lifecycle.md) |
| Shell tab, Ribbon/menu | Vỏ ứng dụng: menu, tab, thanh trạng thái | Một tab cho mỗi cặp (module, phòng) | Gọi shell qua giao diện dịch vụ thay vì reflection theo tên | [03](03-plugin-lifecycle.md) |
| `FormBase`, `UserControlBase` | Lớp nền màn hình: icon, phím tắt, dọn dẹp, tùy biến sau nạp | Dọn dẹp khi đóng; tùy biến chạy sau phần nạp | Chạy tùy biến ở bước "sau nạp" xác định | [10](10-ui-conventions.md), [03](03-plugin-lifecycle.md) |
| `Inventec.Token.ClientSystem.ClientTokenManager` | Quản lý token: đăng nhập, authorize, thu hồi, lưu | G4 | Thư viện đóng; phải tự hiện thực theo contract backend | [02](02-bootstrap-login-session.md) |
| `SessionManager`, khởi động lại tiến trình | Kết thúc phiên và về đăng nhập | Xóa sạch trạng thái phiên | Có thể reset trong tiến trình | [02](02-bootstrap-login-session.md), [04](04-backend-communication.md) |
| `ApiConsumer`, `BackendAdapter`, `CommonParam` | Lớp truy cập backend và tham số chung | G3, G5 | Hợp nhất xử lý lỗi mạng giữa gọi đồng bộ và bất đồng bộ | [04](04-backend-communication.md) |
| `*RequestUriStore` | Danh mục URI | G2 | Có thể chuyển thành bảng dữ liệu; tách kho trùng tên theo namespace | [05](05-api-catalog-his.md), [05-others](05-api-catalog-others.md) |
| `ApiConsumers` + khóa base URL | Bảng kênh backend | Kênh chọn theo chỗ gọi, không theo kho URI | PACS, TOS do module tự tạo kênh | [04](04-backend-communication.md), [05-others](05-api-catalog-others.md) |
| `BackendDataWorker` | Cache danh mục trong bộ nhớ | B2–B4, B10 ở [06 §5](06-data-cache.md#5-quy-tắc-và-bất-biến) | Khóa chỉ gồm kiểu thực thể; danh sách trả về dùng chung | [06](06-data-cache.md) |
| SQLite / Redis (`CacheType`) | Kho cục bộ bền | Chỉ lưu loại có khai báo | Chọn một kho nhúng trong tiến trình | [06](06-data-cache.md) |
| RDCACHE | Kho chia sẻ chỉ đọc | B6 | URI nằm trong thư viện đóng | [06](06-data-cache.md) |
| `HIS_CACHE_MONITOR`, PubSub, UDP | Báo thay đổi và kênh lệnh | B14 | Kênh lệnh cần xác thực (S8) | [06](06-data-cache.md), [13](13-operations.md) |
| `ConfigSystem.xml` (L1), `App.config` / `HIS.exe.config` (L2) | Cấu hình máy trạm: địa chỉ backend và tham số chạy | G8 | Kiểm tra tệp một lần lúc khởi động, báo lỗi rõ | [07](07-configuration.md) |
| `HisConfigs` | Cấu hình toàn viện L5 | G8 | Sắp xếp bản ghi trùng khóa tường minh | [07](07-configuration.md) |
| `ConfigApplicationWorker` | Cấu hình theo người dùng L7 | Giá trị người dùng ghi đè hoàn toàn | — | [07](07-configuration.md) |
| `SDA_HIDE_CONTROL`, `SDA_CUSTOMIZE_BUTTON`, `SDA_CUSTOMIZE_UI` | Quy tắc giao diện L8 | G9 | Cần lớp ánh xạ đường dẫn cũ sang control mới | [07](07-configuration.md), [10](10-ui-conventions.md) |
| Windows Registry | Kho cài đặt cục bộ theo người dùng (chi nhánh, ngôn ngữ, token) | Khóa `Language` | Token phải vào kho bí mật của hệ điều hành | [02](02-bootstrap-login-session.md), [07](07-configuration.md), [09](09-localization.md) |
| `.resx` + `ResourceManager` | Kho chuỗi theo chủ sở hữu và ngôn ngữ | G12 | Có thể sinh JSON từ `.resx`; bỏ khối chú thích mẫu | [09](09-localization.md) |
| `MessageUtil`, `Message.Enum` | Mã thông báo dùng chung | Tên mã; kết quả thiếu là `HIS00001` | Đưa bảng `mã → chuỗi` ra dữ liệu | [09](09-localization.md) |
| `TranslateWorker`, `SDA_TRANSLATE` | Dịch dữ liệu danh mục | Q11–Q12 ở [09 §5](09-localization.md#5-quy-tắc-và-bất-biến) | Hiện không áp lúc đăng nhập (K20) | [09](09-localization.md) |
| `ControlStateWorker` | Trạng thái control theo máy trạm | G14 | Dùng truy vấn tham số; dữ liệu cũ ở `CSDB.db` | [10](10-ui-conventions.md) |
| `WaitingManager`, `MessageManager` | Chỉ báo chờ và thông báo | Tắt chỉ báo trước khi hiện thông báo | Đổi chỉ báo chờ sang bộ đếm tham chiếu | [04](04-backend-communication.md), [10](10-ui-conventions.md) |
| `SaveLayoutToXml` | Bố cục lưới người dùng chỉnh | — | Định dạng không chuyển được nếu không viết bộ chuyển đổi | [10](10-ui-conventions.md) |
| `ucPaging` | Phân trang phía backend | Bất biến 10-14 | — | [10](10-ui-conventions.md) |
| `MPS.MpsPrinter`, `AbstractProcessor`, PDO, `Assembly.LoadFrom` | Bộ xử lý mẫu in theo mã | G10 | Có thể biên dịch tĩnh 416 bộ xử lý | [08](08-print-pipeline.md) |
| FlexCel (`FlexCelReport`) | Bộ dựng bảng tính | G11 | Cần thư viện tương thích cú pháp hoặc chuyển template | [08](08-print-pipeline.md) |
| NGS Templater, `RichEditorStore` | Bộ dựng văn bản và chọn template | G11 | Kiểm tra giấy phép; bộ chọn template là DLL đóng | [08](08-print-pipeline.md) |
| 12 thư viện in (`HIS.Desktop.Plugins.Library.Print*`) | Thư viện in nghiệp vụ: lấy dữ liệu và gọi mẫu in | — | Một số bộ xử lý tự gọi backend; cân nhắc dời việc lấy dữ liệu | [08](08-print-pipeline.md) |
| `Inventec.Common.SignLibrary`, `EmrGenerate` | Ký số và tạo tài liệu EMR | Bất biến 08-10 | Giao thức chưa biết | [08](08-print-pipeline.md), [12](12-integrations.md) |
| `His.Bhyt.*`, `CheckHeinGOV` | Tra cổng BHYT | G16, G17, R1–R5 ở [12 §5](12-integrations.md#5-quy-tắc-và-bất-biến) | Gom bản sao cấu hình cổng về một nơi | [12](12-integrations.md) |
| Dịch vụ cục bộ WCF net.tcp | Cầu nối thiết bị (thẻ, POS, QR, máy đo) | R15–R16 ở [12 §5](12-integrations.md#5-quy-tắc-và-bất-biến) | Thay bằng giao thức mở hoặc cầu nối | [12](12-integrations.md) |
| log4net (`LogSystem`, `LogAction`) | Log kỹ thuật và nhật ký hành động | Không ghi bí mật (bất biến 13-11) | Quyết định rõ kênh log nào tồn tại | [13](13-operations.md) |
| `Inventec.AUS.exe`, `Inventec.AutoUpdater.exe` | Cập nhật phiên bản | G18 | Có thể dùng cơ chế cập nhật của nền tảng mới | [13](13-operations.md) |
| `System.Windows.Forms.Timer` | Tác vụ định kỳ | Ngưỡng và chu kỳ đọc một lần khi mở shell | Không chạy việc nặng trên luồng giao diện | [02](02-bootstrap-login-session.md), [06](06-data-cache.md), [13](13-operations.md) |
| `IMSys.DbConfig`, EFMODEL `HIS_*`/`V_HIS_*` | Hằng nghiệp vụ và contract thực thể | Không viết số trực tiếp (bất biến 11-11) | Thiếu `lib/`, chưa biết giá trị | [11](11-data-conventions.md) |
| `Inventec.Common.DateTime` | Chuyển đổi thời gian số và tính tuổi | G6, G15 | Tách lỗi khỏi giá trị trả về | [11](11-data-conventions.md) |

Lệnh kiểm tra mọi dòng bảng có link tới file chủ đề:

```bash
awk '/^## 6\./{s=1;next} /^## /{s=0} s' docs/system/14-porting-guide.md |
  grep '^|' | grep -vE '^\|[- |]+\|$|Khái niệm hiện tại' | grep -vE '\]\([01][0-9]-[a-z0-9-]+\.md' || echo "OK"
```

## 7. Phụ thuộc, rủi ro và lỗi không nên chép

### 7.1 Tiêu chí xếp rủi ro

| Mức | Có mã nguồn | Contract đã biết | Có thay thế mở | Hệ quả |
|-----|-------------|------------------|----------------|--------|
| Cao | Không | Không | Không rõ | Không viết được phần liên quan trước khi có tài liệu hoặc mã nguồn |
| Trung bình | Không (thương mại) | Có, API công khai | Có, nhưng gắn với template hoặc dữ liệu đang lưu | Thay được, phải chuyển đổi tài sản đi kèm |
| Thấp | Có hoặc mở | Có | Có | Thay trực tiếp |

### 7.2 Thư viện đóng và thư viện ngoài

| Mức | Thư viện | Vai trò | Tài liệu |
|-----|----------|---------|----------|
| Cao | `Inventec.Token.*` | Đăng nhập, authorize, thu hồi token; tên header | [02](02-bootstrap-login-session.md) |
| Cao | `Inventec.Core` (`CommonParam`, `ApiResultObject`) | Tham số chung và envelope kết quả | [04](04-backend-communication.md) |
| Cao | EFMODEL, `IMSys.DbConfig` (`lib/`) | Contract thực thể và giá trị hằng | [11](11-data-conventions.md) |
| Cao | `Inventec.Common.RichEditor` | Chọn file template theo mã mẫu in | [08](08-print-pipeline.md) |
| Cao | `Inventec.Common.SignLibrary` | Ký USB/HSM, bảng ký, tài liệu EMR | [08](08-print-pipeline.md), [12](12-integrations.md) |
| Cao | `His.Bhyt.InsuranceExpertise` | Gọi cổng BHXH | [12](12-integrations.md) |
| Cao | `CARD.WCF.*`, `POS.WCF`, `IPOS.WCFService.Client`, `mpos_sdk.dll`, `objMic2Wss` | Thẻ, POS, màn hình QR, nhận dạng giọng | [12](12-integrations.md) |
| Cao | URI và contract RDCACHE | Kho chia sẻ | [06](06-data-cache.md) |
| Cao | `HLS.WCFClient.exe` | Tiến trình đồng bộ kho cục bộ | [06](06-data-cache.md) |
| Cao | `Inventec.AUS.exe`, `Inventec.AutoUpdater.exe` | Tải và thay file khi cập nhật | [13](13-operations.md) |
| Trung bình | DevExpress 15.2.9 (control, RichEdit, XtraReport `.repx`, bố cục XML) | Giao diện, xem trước văn bản, vài mẫu báo cáo | [01](01-system-overview.md), [08](08-print-pipeline.md), [10](10-ui-conventions.md) |
| Trung bình | FlexCel 5.7.6.0 | Dựng và in bảng tính; cú pháp template | [08](08-print-pipeline.md) |
| Trung bình | NGS Templater, Aspose.Words 11.1 | Dựng văn bản, in ngay | [08](08-print-pipeline.md) |
| Trung bình | Telerik UI 2019.3 | Ô soạn thảo định dạng | [01](01-system-overview.md), [10](10-ui-conventions.md) |
| Trung bình | EO.Pdf, EO.WebBrowser | PDF, web nhúng | [01](01-system-overview.md), [12](12-integrations.md) |
| Trung bình | BarTender 10.1.0, STPadLibNet | Mã vạch, bảng ký | [01](01-system-overview.md) |
| Trung bình | ClearCanvas | Trình xem DICOM chạy tiến trình riêng | [12](12-integrations.md) |
| Thấp | Newtonsoft.Json, MessagePack, BouncyCastle, thư viện JWT, NAudio, AForge, DirectX.Capture, log4net, SQLite | Tuần tự hóa, mật mã, âm thanh, ảnh, log, kho cục bộ | [01](01-system-overview.md) |
| Thấp (lưu ý giấy phép) | itextsharp (AGPL) | PDF | [01](01-system-overview.md) |

### 7.3 Phụ thuộc Windows

| Điểm | Hiện tại | Tài liệu |
|------|----------|----------|
| Kho cài đặt | Windows Registry giữ token, chi nhánh, ngôn ngữ | [02](02-bootstrap-login-session.md), [07](07-configuration.md), [09](09-localization.md) |
| Dịch vụ cục bộ | WCF net.tcp | [12](12-integrations.md) |
| Dịch vụ hệ điều hành | Redis cài như dịch vụ Windows, khởi động bằng `sc start`, cần quyền quản trị | [06](06-data-cache.md) |
| Đổi giờ máy | `tzutil`, `date`, `time` với quyền quản trị | [02](02-bootstrap-login-session.md) |
| Đo không thao tác | Win32 `GetLastInputInfo`, đo toàn máy | [02](02-bootstrap-login-session.md) |
| Chữ nút hộp thoại | Hook `SetWindowsHookEx` | [09](09-localization.md) |
| Log hệ thống | `EventLog` | [13](13-operations.md) |
| Cổng COM, âm thanh, web view | `System.IO.Ports`, `SoundPlayer`, trình duyệt nhúng | [12](12-integrations.md) |
| Tiến trình ngoài | POS, DICOM, cập nhật, đồng bộ cache chạy bằng đường dẫn exe | [06](06-data-cache.md), [12](12-integrations.md), [13](13-operations.md) |
| Khởi động lại | Đăng xuất và cập nhật đều thoát rồi chạy lại tiến trình; file đang chạy bị khóa | [02](02-bootstrap-login-session.md), [13](13-operations.md) |
| Đường dẫn | Ghép chuỗi với `\` | [13](13-operations.md) |
| Hỗ trợ từ xa | AnyDesk là phụ thuộc cứng | [13](13-operations.md) |
| Kiểm tra kết nối | ICMP ping, mạng chặn ICMP sẽ báo sai | [02](02-bootstrap-login-session.md), [13](13-operations.md) |
| Build | MSBuild trên .NET Framework 4.5 | [13](13-operations.md) |

### 7.4 Rủi ro bảo mật không nên chép

Chỉ ghi vị trí, không chép giá trị.

| # | Vấn đề | Vị trí | Tài liệu |
|---|--------|--------|----------|
| S1 | HTTPS chấp nhận mọi chứng thư; upload FSS dùng cùng cách | `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:1120` | [04](04-backend-communication.md), [12](12-integrations.md) |
| S2 | Token phiên trên dòng lệnh tiến trình phụ và trong log mức Info | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:133`, `HIS/HIS.Desktop/Modules/Main/frmMainPlus__SyncCacheLocalData.cs:138` | [02](02-bootstrap-login-session.md), [06](06-data-cache.md) |
| S3 | Log Debug ghi URL kèm filter; log lỗi ghi tên đăng nhập và họ tên | `Common/Inventec.Common/Inventec.Common.WebApiClient/ApiConsumer.cs:176`, `Common/Inventec.Common/Inventec.Common.Adapter/EntityBaseAdapter.cs:146` | [04](04-backend-communication.md) |
| S4 | Log chứa token phiên, khóa phiên terminal, phản hồi có thông tin cá nhân | `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:119`, `Common/Inventec.Common/Inventec.Common.ConnectDevice/ConnectToDevice.cs:285`, `Common/Inventec.Common/Inventec.Common.ToKhaiYTe/ToKhaiYTeProcessor.cs:73` | [12](12-integrations.md) |
| S5 | Giá trị nhạy cảm viết thẳng trong mã | `Common/Inventec.VoiceCommand/CommandCFG.cs:34`, `Common/Inventec.Common/Inventec.Common.ToKhaiYTe/ToKhaiYTeProcessor.cs:141`, `Common/Inventec.Speech/Inventec.Speech/SpeechServiceConstant.cs:32`, `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ElectronicBillProcessor.cs:140` | [12](12-integrations.md) |
| S6 | Tài khoản dạng rõ trong tệp cấu hình máy trạm (hóa đơn điện tử, SCN, MIMS) | `HIS/HIS.Desktop.MIMS.Integration/Core/MimsConfig.cs:9` | [07](07-configuration.md), [12](12-integrations.md) |
| S7 | Mật khẩu điều khiển từ xa nằm trong cấu hình toàn viện và được ghi ra tệp `.bat` | `HIS/HIS.Desktop.Utility/RemoteSupport/frmRemoteSupportCreate.cs:174` | [13](13-operations.md) |
| S8 | Kênh lệnh UDP không xác thực người phát (xóa cache, khởi động lại, tải log) | `HIS/HIS.Desktop/Modules/Main/frmMainPlus__Subcrib.cs:80` | [06](06-data-cache.md), [13](13-operations.md) |
| S9 | Mật khẩu nằm trong gói dữ liệu đăng nhập gửi cho shell | `Common/Inventec.UC/Inventec.UC.Login/UCD/LoginSuccessUCD.cs:30` | [02](02-bootstrap-login-session.md) |
| S10 | Token lưu cục bộ cho phép vào thẳng không cần mật khẩu khi chưa thu hồi | `HIS/HIS.Desktop/Modules/Login/frmLogin.cs:175` | [02](02-bootstrap-login-session.md) |
| S11 | Câu SQL ghép chuỗi ở kho trạng thái control và kho cache | `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:141`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/CacheWorker.cs:195` | [06](06-data-cache.md), [10](10-ui-conventions.md) |
| S12 | Bộ nạp module không kiểm quyền; quyền chỉ dựa vào registry | Bằng chứng E15, E19 ở [03 §6](03-plugin-lifecycle.md#6-hiện-thực-hiện-tại-c) | [03](03-plugin-lifecycle.md) |
| S13 | Biến đổi XSLT của MIMS chạy với script được bật | xem E37 ở [12 §6](12-integrations.md#6-hiện-thực-hiện-tại-c) | [12](12-integrations.md) |
| S14 | Tải bản phát hành lên dịch vụ cập nhật chỉ kèm mã ứng dụng, không token; client tự cài dịch vụ hệ thống với quyền quản trị | `Common/Inventec.Aup.Client/Inventec.Aup.Client/FileUpload.cs:52`, `HIS/HIS.Desktop/Modules/Main/RedisProcess.cs:178` | [13](13-operations.md) |

### 7.5 Lỗi và hành vi lạ đã biết

Mỗi mục cần quyết định: sửa, hay giữ để tương thích. `[Suy luận]` nghĩa là chưa chạy thử để xác nhận.

| # | Hiện tượng | Tài liệu |
|---|------------|----------|
| K1 | Khi tab đã tồn tại, màn hình mới vẫn được dựng rồi bỏ mà không giải phóng `[Suy luận: rò bộ nhớ]` | [03](03-plugin-lifecycle.md) |
| K2 | Module cha trùng `ID` trong danh sách quyền làm module con bị coi là gốc | [03](03-plugin-lifecycle.md) |
| K3 | Nạp module thất bại được giữ tới hết phiên, không thử lại được | [03](03-plugin-lifecycle.md) |
| K4 | Lời gọi bất đồng bộ gặp lỗi mạng chỉ ghi log, không sinh thông điệp `[Suy luận]` | [04](04-backend-communication.md) |
| K5 | HTTP 404 hiện thông điệp "không kết nối được máy chủ" | [04](04-backend-communication.md) |
| K6 | Phép `typeof(T) is X` luôn sai: filter chi nhánh ở `SetOtherFilterQuery` và xóa cache liên quan không chạy | [06](06-data-cache.md) |
| K7 | Câu SQL xóa dòng trạng thái không bao nháy quanh khóa `[Suy luận: không xóa được]` | [06](06-data-cache.md) |
| K8 | Hàm thời điểm nạp theo kiểu luôn trả rỗng; nhánh cập nhật ghi biến tạm | [06](06-data-cache.md) |
| K9 | Lỗi tải bị nuốt; kết quả không có giá trị được giữ trong RAM tới khi xóa khóa | [06](06-data-cache.md) |
| K10 | Kiểm tra tiến trình theo chuỗi con tên; POS coi là đang chạy nếu có tiến trình bất kỳ chứa "WCF" | [06](06-data-cache.md), [12](12-integrations.md) |
| K11 | Nạp bảng máy in ném lỗi khi thiếu mục `His.Config.PrintType.Printer` | [07](07-configuration.md), [08](08-print-pipeline.md) |
| K12 | Một exception trong `LoadConfig` của module làm các khóa sau giữ giá trị mặc định | [07](07-configuration.md) |
| K13 | Khóa cấu hình đọc trong trường tĩnh bằng phép parse không mặc định; thiếu khóa thì cả lớp lỗi khởi tạo | [07](07-configuration.md) |
| K14 | Module ExroRoom trỏ nhầm kho thông báo; HisMachine dùng lớp giữ kho của namespace khác | [09](09-localization.md) |
| K15 | Bộ đệm thông báo `Dictionary.Add` ngoài `lock` | [09](09-localization.md) |
| K16 | 12 mã thông báo thiếu bản `vi`, 15 mã thiếu bản `en`; người dùng thấy `HIS00001` | [09](09-localization.md) |
| K17 | Gọi dịch cho `HIS_ROOM_TYPE_MODULE` không có tác dụng | [09](09-localization.md) |
| K18 | Plugin mẫu không tắt cờ chặn ghi khi đọc trạng thái lỗi | [10](10-ui-conventions.md) |
| K19 | Đổi kích thước trang khi đang ở trang khác 1 làm số trang lệch dữ liệu `[Suy luận]` | [10](10-ui-conventions.md) |
| K20 | Bung thư viện nội dung thay mọi lần xuất hiện của từ khóa, không chỉ vị trí trước con trỏ | [10](10-ui-conventions.md) |
| K21 | Chỉ báo chờ không đếm lồng nhau | [10](10-ui-conventions.md) |
| K22 | `AgeString` bỏ qua tham số thời điểm; các biến thể tính tuổi cho kết quả khác nhau | [11](11-data-conventions.md) |
| K23 | Hàm chênh lệch thời gian trả `-1` cả khi lỗi lẫn khi hợp lệ; hàm thời gian nuốt exception không log | [11](11-data-conventions.md) |
| K24 | Bản dịch danh mục không bao giờ được áp lúc đăng nhập vì ngôn ngữ bị gán rỗng trước khi kiểm tra | [02](02-bootstrap-login-session.md), [06](06-data-cache.md), [09](09-localization.md) |
| K25 | Gia hạn token có mã nhưng không được nối vào luồng | [02](02-bootstrap-login-session.md) |
| K26 | Ngưỡng hết hạn token và lệch giờ tính bằng hiệu của hai số mã hóa thời gian | [02](02-bootstrap-login-session.md) |
| K27 | Đồng bộ giờ ở lối khôi phục phiên chạy trước bước gắn token; chỉ đúng nhờ một lời gọi phụ `[Suy luận]` | [02](02-bootstrap-login-session.md) |
| K28 | Bộ chọn ngân hàng không có nhánh mặc định, loại lạ gây lỗi tham chiếu rỗng | [12](12-integrations.md) |
| K29 | Dịch vụ cục bộ serialize bằng mã hóa mặc định nhưng deserialize bằng UTF-16 | [12](12-integrations.md) |
| K30 | Khởi chạy tiến trình đẩy log kiểm "hơn 2 phần" nhưng đọc phần thứ tư | [13](13-operations.md) |
| K31 | Chờ cập nhật 10 giây rồi đi tiếp; hai cách chọn phiên bản cập nhật v1/v2 không nhất quán | [13](13-operations.md) |
| K32 | Ba kênh log phiên, lọc, thời gian được gọi nhưng không có đích ghi | [13](13-operations.md) |
| K33 | `HIS_SERE_SERV_REHA_CREATE_SINGLE` thiếu `api/`; 216 hằng URI kho HIS chưa thấy tham chiếu | [05](05-api-catalog-his.md) |
| K34 | Hoàn tác cập nhật không có tác dụng (không tạo `.old`, ghi đè cả `.config`); mã nguồn thư viện cập nhật thiếu `FileUpload` mà module phát hành cần | [13](13-operations.md) |
| K35 | Ba chỗ đọc lại bản ghi qua kênh khác backend sở hữu (lịch hẹn qua SDA, loại báo cáo người dùng và phẫu thuật SCN qua MOS); nút xóa phiếu dự trù gọi route xóa bệnh lao; hai đoạn mã không chạy gọi sai route hoặc sai kênh | [05](05-api-extra.md) mục 6.4 |

## 8. Câu hỏi mở hợp nhất

Câu hỏi trùng giữa nhiều file đã gộp; nguồn ghi trong ngoặc vuông. Chi tiết và cách xác minh xem section 8 của file nguồn.

### A. Cần mã nguồn hoặc contract của thư viện đóng (chặn phần liên quan)

1. Tên header token và mã ứng dụng. Suy luận hiện tại là `TokenCode` và `ApplicationCode` [01, 02, 04].
2. Cấu trúc đầy đủ của `TokenData`, `AcsAuthorizeSDO`, `TimerSDO`, `WorkPlaceSDO`, `CommonParam`, `ApiResultObject`; kiểu của `Param.Now`; dấu phân cách của `GetMessage()` [02, 04].
3. Giá trị số của hằng `IMSys.DbConfig`, danh sách trường và kiểu của thực thể, định nghĩa view `V_HIS_*`, độ chính xác của trường tiền [11].
4. Cách chọn file template theo mã mẫu in; ý nghĩa tên máy in rỗng [08].
5. URI và contract RDCACHE; việc tiến trình đồng bộ ngoài làm với kho cục bộ [06].
6. Giao thức của thư viện BHYT với cổng BHXH (trực tiếp hay qua proxy); ý nghĩa mã `003`, `004` và tình trạng thẻ 1–5 [01, 12].
7. Giao thức của thư viện ký với EMR và FSS; thứ tự gọi trong cửa sổ ký EMR [08, 12].
8. Hợp đồng của 9 dịch vụ cục bộ; nơi khởi tạo bộ kết nối terminal; phạm vi tích hợp vân tay, máy in nhãn, gọi bệnh nhân [12].
9. Tiến trình cập nhật ngoài: tiêu chí `IsUpdate`, có kiểm checksum và hoàn tác không; `CheckForUpdate`, `UpdateFixFile` còn dùng không [13].

### B. Cần đội backend xác nhận

1. Máy chủ token là ACS; URI đăng nhập, thu hồi, đổi mật khẩu [02].
2. Backend cho đọc cấu hình toàn viện khi chưa có token; thứ tự trả về của `/api/HisConfig/Get` khi trùng khóa [07].
3. Chuỗi Base64 trên URL có cần mã hóa URL; base URL có đường dẫn con không (130 URI bắt đầu bằng `/`); route có phân biệt hoa thường không; URI có khoảng trắng đầu [04, 05].
4. Kênh MPS và RDCACHE có cần token không; HSSK, HPS có khóa base URL nhưng không có kênh [04].
5. Thân response lỗi 400/500 có thông điệp không; 401 ở phiên bản đọc luồng đi vào nhánh nào [04, 06].
6. URI gửi qua kênh khác kho (`api/LisConfig/ResetAll` qua LIS, `api/SdaConfig/Get` qua MOS) là đúng hay lỗi chưa lộ [05].
7. Kho PACS chứa thực thể `Fin…` thuộc backend nào; kho TOS và LIS còn dùng không [05].
8. Vai trò của các backend HTC, SCN, HID, TYT, QCS, VVA, CRM, MCH, HSSK, HPS, MPS. TOS đã có bằng chứng là backend kết nối terminal [01, 05, 12].
9. Xóa mềm, tự điền bốn trường audit, `ChangeLock` đảo trạng thái, `ID` do backend sinh [11].
10. Thời gian số lấy giờ máy trạm; backend có ghi đè bằng giờ server không [11].
11. Xử lý mã ngôn ngữ ngoài ba mã client; dòng dịch nhiều cặp tìm là AND hay OR [09].
12. Client cần làm gì khi nhận thông điệp `REFRESH_CACHE` [03, 06].
13. ACS phân quyền theo định danh module; có trả bản ghi trùng trong danh sách quyền không; vai trò cây module cha–con; kiểu màn hình 3; phiên bản đọc từ `readme.txt` dùng vào việc gì [01, 03].

### C. Quyết định giữ hay đổi hành vi khi viết lại

1. Gia hạn token: quy ước dự án nói tự gia hạn, code không gia hạn (K25) [02].
2. Ngưỡng thời gian: so sánh trên kiểu thời gian thật thay vì hiệu số mã hóa, và ngưỡng mong muốn (K26) [02].
3. Đổi giờ hệ điều hành: giữ, chỉ cảnh báo, hay dùng giờ máy chủ [02].
4. Áp bản dịch danh mục lúc đăng nhập (K24) [02, 06, 09].
5. Chiến lược fallback ngôn ngữ; nhãn rỗng khi chọn `my` ở module thiếu bản dịch; đổi ngôn ngữ có cần đóng mọi tab [09].
6. Thứ tự nạp màn hình (trạng thái control trước hay sau giá trị mặc định); trạng thái control gắn máy trạm hay người dùng; `Ctrl+Shift+R` trên tab [10].
7. Tùy chọn "ẩn thay vì đóng" đọc từ hai nguồn khác nhau và theo module đang chọn [03].
8. Cho phép thử lại khi nạp module thất bại (K3) [03].
9. Thông điệp cho HTTP 404 (K5) [04].
10. Biến thể tính tuổi chuẩn cho từng loại phiếu (K22) [11].
11. In khi ghi nhật ký in lỗi; mở cửa sổ EMR khi người ký không hợp lệ; nhánh in ngay đơn thuốc không gắn EMR [08].
12. Hàng đợi nhật ký in, mẫu `.repx`, đầu ra phụ JSON còn là hướng phát triển không; cấu hình loại in `SAR_PRINT_TYPE_CFG` đang tắt có bật lại không [07, 08].
13. Dời việc lấy dữ liệu từ bộ xử lý mẫu in sang thư viện in [08].
14. Kiểm tra kết nối bằng API sức khỏe thay ICMP [02, 13].
15. Kênh log nào tồn tại (K32); ý nghĩa `Threshold=ERROR` [13].
16. Quy tắc ẩn control sửa xong có cần hiệu lực ngay không [07].
17. Bỏ các hằng URI không có tham chiếu. 2884 URI ngoài kho dùng chung đã được liệt kê ở [05-api-extra.md](05-api-extra.md); 13 URI đi qua nhiều kênh đã được rà (K35): gắn mỗi controller với đúng một kênh theo tiền tố. Còn phải thống nhất 29 URI khác hoa thường [05].
18. Trước khi đổi hoặc bỏ một endpoint, tra [15-api-call-matrix.md](15-api-call-matrix.md) để biết các màn hình bị ảnh hưởng, gồm cả chỗ đọc cache danh mục theo kiểu. Bản viết lại nên khai báo tường minh bảng kiểu → URI tải [15].

### D. Cần chạy thử để xác nhận

Các mục `[Suy luận]` ở 7.5: K1, K4, K7, K19, K27. Thêm: hộp thoại hết hạn token tự đóng sau 10 giây [02]; authorize rỗng nhưng không có `ACS401` [02]; giá trị JSON có nháy đơn làm hỏng lưu trạng thái control [10]; độ trễ đồng bộ danh mục giữa hai máy trạm [06]; `CurrentUICulture` không đặt làm chuỗi dựng sẵn theo ngôn ngữ hệ điều hành [09].

### E. Tài liệu dự án lệch code (cần chủ dự án sửa)

| Tài liệu | Nội dung lệch | Thực tế | Nguồn |
|----------|---------------|---------|-------|
| `CLAUDE.md` mục 1 | 1001 plugin, 802 MPS processor, 134 UC, 41 Library | 1043 thư mục module, 416 mã mẫu in (832 thư mục), 137 thư mục UC, 45 thư viện | [01](01-system-overview.md), [08](08-print-pipeline.md) |
| `CLAUDE.md` mục 4 | `MA_KHOA = DEPARTMENT_BHYT_CODE` | Trường của khoa là `BHYT_CODE` | [11](11-data-conventions.md) |
| `.claude/rules/print_integration.md` | `PrintTypeCodeWorker` | Lớp rỗng; hằng ở `PrintTypeCodeStore` | [08](08-print-pipeline.md) |
| `.claude/rules/message_localization.md` | 76 mã | 74 mã | [09](09-localization.md) |
| `.claude/rules/ui_rules.md` | `GetDataBySession()` không tham số; thứ tự nạp | Bắt buộc truyền định danh module; plugin mẫu theo thứ tự khác | [10](10-ui-conventions.md) |
| `.claude/rules/coding_rules.md` mục 11 | Token tự gia hạn | Không có nơi gọi gia hạn | [02](02-bootstrap-login-session.md) |
| `.claude/rules/logging_guidelines.md` | 5 tệp log; `LogActionSuccess` ghi nhật ký hành động | 2 tệp có appender; hàm ghi vào `LogSystem` | [13](13-operations.md) |
| `docs/HIS.Desktop.Plugins.Library.CheckHeinGOV.md` | Đã bỏ ràng buộc lịch sử khám chuẩn cũ | Code vẫn yêu cầu | [12](12-integrations.md) |
| `App.config` | `APP.IsUnitTest` | Code đọc `HIS.Desktop.IsRunUnitTest`; `HIS.Desktop.IsUseRegistryToken` lẫn giữa L2 và L5 | [07](07-configuration.md) |

### F. Vận hành

1. Phạm vi "luồng vận hành" đã được xác nhận (28/10/2026) và đã bổ sung phân phối, sao lưu, gỡ cài đặt. Còn mở: bộ cài lần đầu được tạo và phân phối thế nào; tiến trình cập nhật ngoài có sao lưu và hoàn tác không; dịch vụ cập nhật xác thực người phát hành ra sao [13].
2. Công cụ sửa cấu hình máy trạm nào đang dùng khi triển khai (hai trong ba công cụ mở sai tên tệp) [07].
3. Đơn vị thời gian của các khóa timeout ngoài `Inventec.Common.WebApiClient.Timeout` [07].
4. Tiến trình đẩy log gửi gì, tới đâu; ai vận hành máy chủ kênh lệnh và quy trình phát lệnh [13].
5. Hai kênh thông báo đọc cùng khóa `HIS.Desktop.PubSubServerInfo` nhưng tách bằng ký tự khác nhau; bản cài thực tế bật kênh nào [06].
