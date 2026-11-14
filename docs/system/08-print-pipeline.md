# Pipeline in ấn

> Phạm vi: luồng in từ màn hình nghiệp vụ qua thư viện in, bộ xử lý mẫu in, template đến xem trước, in, xuất file, ký số EMR; contract gói dữ liệu in; nhật ký in · Nguồn chính: `MPS/MPS/`, `MPS/MPS.ProcessorBase/`, `MPS/MPS.Processor/`, `HIS/HIS.Desktop.Print/`, `HIS/Plugins/HIS.Desktop.Plugins.Library.Print*/`, `Common/Inventec.Common/Inventec.Common.{FlexCelExport,TemplaterExport,FlexCelPrint,Print,ChoosePrinter}/` · Mức xác minh: Một phần (bước chọn file template và toàn bộ giao diện ký số nằm trong DLL đóng ở `lib/`, không có trong repo; các điểm này gắn `[Suy luận]`)

## 1. Mục đích và phạm vi

File này đặc tả cách client sinh ra một bản in: module yêu cầu in, thư viện in dựng gói dữ liệu, bộ xử lý mẫu in ghép dữ liệu vào template, rồi đưa kết quả tới xem trước, máy in, file hoặc hệ thống ký số EMR. Bản viết lại phải giữ đúng các hành vi ở section 3–5 để mẫu in cũ dùng lại được.

Không thuộc phạm vi:

- Cách gọi backend, tham số chung và xử lý lỗi: xem [04-backend-communication.md](04-backend-communication.md).
- Cache danh mục (nơi lấy danh mục loại in): xem [06-data-cache.md](06-data-cache.md).
- Các lớp cấu hình và thứ tự ưu tiên: xem [07-configuration.md](07-configuration.md).
- Chi tiết ký số, thiết bị ký, tích hợp hệ thống EMR: xem [12-integrations.md](12-integrations.md).
- Nội dung nghiệp vụ của từng mẫu in. Mỗi mẫu có tài liệu riêng nếu đã viết, ví dụ `docs/MPS.Processor.Mps000044.md`.

## 2. Khái niệm

Thuật ngữ chung lấy theo [00-index.md mục 5](00-index.md#5-thuật-ngữ). Các khái niệm riêng của file này:

| Thuật ngữ | Nghĩa |
|-----------|-------|
| Mẫu in / loại in | Một biểu mẫu in có mã dạng `MpsNNNNNN` (6 chữ số). Mỗi mã có đúng một bộ xử lý mẫu in và một gói dữ liệu in. |
| Danh mục loại in (`SAR_PRINT_TYPE`) | Bản ghi cấu hình của mỗi mã mẫu in phía backend báo cáo (SAR): tên, cờ cho phép in, cờ ký số, cấu hình số bản, người ký… Client nạp một lần khi đăng nhập. |
| Bộ xử lý mẫu in | Đơn vị code gắn với một mã mẫu in. Nhận gói dữ liệu in, ghi giá trị vào key của template. |
| Gói dữ liệu in (PDO) | Dữ liệu nghiệp vụ mà thư viện in truyền cho bộ xử lý mẫu in. Mỗi mã có kiểu riêng. |
| Yêu cầu in (`PrintData`) | Gói gửi vào điểm vào in: mã mẫu in, đường dẫn template, gói dữ liệu in và tham số in (chế độ, máy in, số bản…). |
| Chế độ in (`PreviewType`) | Điều gì xảy ra với bản in sau khi dựng: xem trước, in ngay, lưu file, hoặc một trong các nhánh EMR. |
| Template | File mẫu thiết kế sẵn. Có ba loại: bảng tính (`.xlsx`), văn bản (`.docx`, `.doc`) và báo cáo thiết kế sẵn (`.repx`). |
| Bộ dựng bảng tính | Thành phần đọc template bảng tính, thay key, mở rộng vùng lặp, xuất luồng kết quả hoặc PDF. |
| Bộ dựng văn bản | Thành phần tương tự cho template văn bản. |
| Key đơn | Một ô/vị trí trong template nhận một giá trị (chuỗi, số, ảnh). |
| Key danh sách | Một tên bảng dữ liệu. Template khai báo vùng lặp theo tên này, mỗi phần tử sinh một dòng. |
| Key chung | Key đơn mà mọi mẫu in đều có (tên đơn vị, thời gian in, người in, logo…). |
| Mã định danh bản in (unique code) | Chuỗi định danh một lần in của một đối tượng nghiệp vụ. Dùng để đếm số lần in và ghi nhật ký in. |
| Nhật ký in (`SAR_PRINT_LOG`) | Bản ghi mỗi lần in thật, lưu ở backend báo cáo. |
| Thư viện in | Thư viện nghiệp vụ dùng chung (Library plugin) gom việc dựng gói dữ liệu in cho một nhóm mẫu in, để nhiều module gọi chung. |

## 3. Đặc tả hành vi

### 3.1 Các tầng của luồng in

```mermaid
flowchart LR
    M["Module nghiệp vụ"] --> L["Thư viện in hoặc code in trong module"]
    L --> T["Chọn template theo mã mẫu in"]
    T --> D["Lấy dữ liệu từ backend, dựng gói dữ liệu in"]
    D --> P["Điểm vào in: kiểm tra yêu cầu, tìm bộ xử lý"]
    P --> X["Bộ xử lý mẫu in: ghi key vào template"]
    X --> B["Bộ dựng bảng tính hoặc văn bản"]
    B --> O["Xem trước, in ngay, lưu file hoặc gửi EMR"]
```

- Module không gọi thẳng bộ xử lý. Nó gọi một thư viện in (12 thư viện, xem 3.14) hoặc tự dựng gói dữ liệu rồi gọi điểm vào in.
- Điểm vào in nhận đúng một yêu cầu in và trả về cờ thành công/thất bại. Mọi lỗi trong quá trình in đều được bắt và quy về thất bại, không ném ra ngoài.

### 3.2 Trình tự từ lúc bấm nút in

```mermaid
sequenceDiagram
    autonumber
    actor ND as Người dùng
    participant MH as Màn hình module
    participant TV as Thư viện in
    participant CT as Bộ chọn template
    participant BE as Backend nghiệp vụ
    participant DV as Điểm vào in
    participant XL as Bộ xử lý mẫu in
    participant BD as Bộ dựng template
    participant XT as Cửa sổ xem trước và in
    participant SAR as Backend báo cáo
    participant EMR as Giao diện ký số EMR

    ND->>MH: Bấm nút in
    MH->>TV: Gọi in với mã mẫu in và dữ liệu khóa
    TV->>CT: Yêu cầu chọn template cho mã mẫu in
    CT-->>TV: Gọi lại với mã mẫu in và đường dẫn template
    TV->>BE: Lấy dữ liệu nghiệp vụ còn thiếu
    BE-->>TV: Dữ liệu
    TV->>TV: Dựng gói dữ liệu in, chọn máy in, chọn chế độ in
    TV->>DV: Yêu cầu in
    DV->>DV: Kiểm tra yêu cầu đủ trường
    DV->>XL: Tạo bộ xử lý theo mã mẫu in
    XL->>XL: Áp cấu hình loại in, có thể ép chế độ in
    XL->>BD: Đọc template, ghi key chung
    XL->>SAR: Đếm số lần đã in theo mã định danh bản in
    SAR-->>XL: Số thứ tự lần in
    XL->>BD: Ghi key đơn (gồm số thứ tự lần in), ảnh, key danh sách
    XL->>XL: Áp cấu hình số bản, chặn in theo key, ánh xạ cột EMR
    alt Lưu file
        XL->>BD: Xuất ra đường dẫn hoặc luồng bộ nhớ
        BD-->>XL: File kết quả
    else Một trong các nhánh EMR
        XL->>BD: Xuất PDF
        XL->>EMR: Mở cửa sổ ký, ký ngay, ký và in, hoặc tạo văn bản
        EMR-->>XL: Kết quả
    else Xem trước hoặc in ngay
        XL->>BD: Xuất luồng kết quả
        XL->>XT: Mở xem trước hoặc in ngay, kèm hàm ghi nhật ký
        ND->>XT: Bấm in (khi đang xem trước)
        XT->>XT: Hỏi lý do in lại nếu loại in yêu cầu
        XT->>XL: Gọi hàm ghi nhật ký kèm lý do
        XL->>XL: Kiểm tra cấm in, cấm in lại
        XL->>SAR: Tạo nhật ký in
        SAR-->>XL: Kết quả
        alt Ghi nhật ký thành công
            XT->>XT: Gửi lệnh in tới máy in
        else Ghi nhật ký thất bại
            XT-->>ND: Báo lỗi, không in
        end
    end
    XL-->>DV: Thành công hoặc thất bại
    DV-->>TV: Cờ kết quả
```

Ghi chú:

- Bước 3–4 nằm trong thành phần đóng; trình tự này suy ra từ cách thư viện in gọi nó `[Suy luận]` (xem 8).
- Ở nhánh xem trước, việc ghi nhật ký xảy ra khi người dùng bấm in trong cửa sổ xem trước, không phải lúc mở cửa sổ.
- Mỗi lần chạy kết thúc bằng một dòng nhật ký hành động: mã ứng dụng, phiên bản, số giây xử lý, mã mẫu in, chế độ in, tài khoản, IP, mã khách hàng.

### 3.3 Khởi tạo khi đăng nhập

Trước khi in được, client làm một lần:

1. Nạp danh sách bộ xử lý mẫu in từ thư mục cấu hình máy trạm. Chỉ nhận gói có tên dạng `MPS.Processor.MpsNNNNNN`; gói dữ liệu in (`…PDO`) bị loại theo quy tắc tên. Có callback báo tiến độ cho màn hình tải.
2. Nạp danh mục loại in từ cache danh mục vào cấu hình in chung. Khi cache tải lại, danh mục này cũng được gán lại.
3. Ghi vào cấu hình in chung: mã cơ sở, tên đơn vị, tên đơn vị cấp trên, địa chỉ, logo, kênh backend báo cáo, ngôn ngữ, thư mục template, mã ứng dụng, phiên bản, IP, mã khách hàng.
4. Nạp danh sách nghiệp vụ và người ký EMR nếu cấu hình toàn viện bật dùng EMR.
5. Xác định người dùng có được mở sửa template không: chỉ khi cấu hình toàn viện cho phép và người dùng có toàn quyền.
6. Nạp bảng gán máy in theo mã mẫu in (xem 3.6).
7. Nạp cấu hình loại in theo module và chi nhánh từ backend báo cáo `[Suy luận]` về cách dùng (xem 8).

### 3.4 Định danh mẫu in và tìm bộ xử lý

- Mã mẫu in có dạng `MpsNNNNNN`. So khớp mã không phân biệt hoa thường.
- Tên gói bộ xử lý quyết định mã: phần sau tiền tố `MPS.Processor.` viết hoa. Hai gói cùng mã là lỗi khởi tạo.
- Khi nhận yêu cầu in, điểm vào in tìm bộ xử lý trong bảng đã nạp. Nếu chưa có, nó tìm trong danh sách file còn lại một file có tên chứa mã, nạp file đó, đăng ký vào bảng rồi tạo bộ xử lý. Không tìm thấy thì ghi cảnh báo và trả thất bại.
- Khi tạo bộ xử lý, mã phải có trong danh mục loại in và đang hoạt động. Không có thì phát sinh mã lỗi `ERR.MPS.01` và in thất bại.

Số lượng hiện tại (ảnh chụp, đếm lại bằng lệnh ở 6.1): thư mục bộ xử lý có 832 mục, ứng với 416 mã mẫu in, mỗi mã gồm một thư mục bộ xử lý và một thư mục gói dữ liệu in.

### 3.5 Chọn template

- Đường dẫn template do thành phần chọn template trả về và được truyền nguyên vào yêu cầu in. Bộ xử lý không tự chọn file.
- Gốc thư mục template lấy từ cấu hình máy trạm (mặc định `Tmp/Mps`, tính từ thư mục chạy ứng dụng).
- Loại template xác định bằng phần mở rộng: `.xlsx` là bảng tính, `.docx`/`.doc` là văn bản, `.repx` là báo cáo thiết kế sẵn; phần mở rộng khác coi như bảng tính.
- Một mã mẫu in có thể có nhiều file template; thành phần chọn template cho người dùng chọn hoặc tự chọn theo cấu hình, và có hành động riêng khi người dùng hủy chọn `[Suy luận]` (xem 8).

### 3.6 Chọn máy in và số bản

Máy in:

- Bảng gán `mã mẫu in → tên máy in` được dựng khi đăng nhập từ hai nguồn: trạng thái lưu của module cấu hình máy in, và khóa cấu hình máy trạm `His.Config.PrintType.Printer` (dạng `mã:máy in;mã:máy in`). Khóa máy trạm ghi đè. Bảng chỉ được dựng khi khóa máy trạm khác rỗng và module cấu hình máy in đã có trạng thái lưu; nếu không, bảng rỗng.
- Thư viện in tra bảng này theo mã mẫu in và gán tên máy in vào yêu cầu in. Không có thì tên máy in rỗng, tức dùng máy in mặc định `[Suy luận]` (xem 8).
- Một số thư viện in mở hộp thoại chọn máy in trước khi in.

Số bản:

- Mặc định 1; giá trị ≤ 0 được nâng lên 1.
- Nếu yêu cầu in để số bản là 1, bộ xử lý xét cấu hình số bản theo key của loại in: lấy quy tắc đầu tiên mà giá trị key trong template khớp, và dùng số bản của quy tắc đó.
- Số bản được chuyển cho cửa sổ in và cho EMR.

Chế độ in do thư viện in chọn. Mẫu dưới đây lấy từ thư viện đơn thuốc; các thư viện khác chưa đọc hết:

- Mặc định là xem trước dạng hộp thoại.
- In ngay khi: người gọi yêu cầu, hoặc cấu hình riêng của chức năng bật, hoặc cấu hình người dùng "chế độ in" bằng 2.
- Các nhánh EMR khi người gọi yêu cầu rõ; khi đó yêu cầu in mang thêm gói thông tin EMR (xem 3.11).

### 3.7 Trình tự trong bộ xử lý

```mermaid
flowchart TD
    A["Tạo bộ xử lý"] --> A1{"Mã có trong danh mục loại in?"}
    A1 -->|"Không"| F["Lỗi ERR.MPS.01, thất bại"]
    A1 -->|"Có"| A2["Áp cấu hình loại in: nghiệp vụ EMR, ép chế độ ký, quyền xuất, bản đơn"]
    A2 --> B["Ghi key chung, gắn hàm template dùng chung"]
    B --> C["Bộ xử lý riêng: đọc template, ghi key đơn, ảnh, key danh sách"]
    C --> C1{"Thành công?"}
    C1 -->|"Không"| F2["Thất bại"]
    C1 -->|"Có"| D["Đồng bộ bảng key, áp số bản theo key"]
    D --> E{"Chặn in theo key?"}
    E -->|"Khớp quy tắc"| E1["Báo thông điệp, thất bại"]
    E -->|"Không"| G["Chuẩn bị gói EMR nếu có: mã nghiệp vụ, mã định danh, nhóm văn bản, ánh xạ cột, người ký"]
    G --> H{"Chế độ in"}
    H -->|"Lưu file"| H1["Xóa file cũ, xuất ra đường dẫn hoặc luồng"]
    H -->|"Nhánh EMR"| H2["Xuất PDF, gọi giao diện ký số"]
    H -->|"Xem trước hoặc in ngay"| H3["Xuất luồng, gắn hàm nhật ký và số thứ tự, mở xem trước hoặc in"]
    H1 --> Z["Ghi nhật ký hành động, giải phóng nếu cấu hình cho phép"]
    H2 --> Z
    H3 --> Z
```

Áp cấu hình loại in khi tạo bộ xử lý:

- Loại in bật ký số mà chế độ in không phải ký ngay, ký và in ngay, hay tạo văn bản: nếu có gói EMR thì chế độ bị ép thành "mở cửa sổ EMR"; nếu không có thì báo "Biểu in chưa tích hợp với hệ thống ký điện tử."
- Loại in cấm in hoặc cấm in lại: tắt quyền xuất file, trừ khi tài khoản hiện tại nằm trong danh sách ngoại lệ tương ứng.
- Quyền xuất file mặc định theo cấu hình chung "cho xuất bảng tính" nếu có.
- Danh sách mã nghiệp vụ EMR tách theo `,` hoặc `;`. Nếu loại in bật tự chọn và chỉ có một mã thì mã đó được dùng.

### 3.8 Ánh xạ dữ liệu vào key

- Bộ xử lý riêng của mỗi mã đọc gói dữ liệu in, rồi:
  1. đọc template;
  2. ghi key đơn từ các trường của thực thể và các giá trị tính toán;
  3. ghi ảnh mã vạch, mã QR;
  4. đăng ký key danh sách cho từng bảng lặp (tên bảng do bộ xử lý đặt, ví dụ `SereServ`, `User`).
- Đổ toàn bộ trường của một thực thể thành key đơn: tên key là tên trường, có thể thêm tiền tố. Trường bắt đầu bằng `TDL_` được ghi hai lần: một key bỏ tiền tố `TDL_` và một key giữ nguyên. Trường điều hướng (tham chiếu tới thực thể khác) bị bỏ qua.
- Ghi key đơn mặc định không ghi đè: key đã có giá trị khác rỗng thì giữ giá trị cũ. Hàm đổ thực thể có tùy chọn ghi đè.
- Bộ xử lý không được viết cứng chuỗi key chung; key chung dùng hằng định nghĩa sẵn, key riêng khai báo trong lớp key mở rộng của mẫu in.
- Một số key đặc biệt dùng chung:
  - mã QR của điều trị, của bệnh nhân, hoặc theo key tùy chọn (mức sửa lỗi Q), ghi dạng ảnh;
  - ảnh chữ ký theo cấu hình loại in: với mỗi cặp `key tài khoản → key ảnh`, lấy giá trị tài khoản trong template, tra người ký EMR và ghi ảnh chữ ký;
  - thông tin nhân viên lấy từ cache danh mục cho hàm template.

### 3.9 Các loại template

Template bảng tính:

- Key đơn được gán giá trị theo tên. Template tham chiếu key bằng cú pháp thẻ của bộ dựng bảng tính `[Suy luận]` về cú pháp cụ thể (xem 8).
- Vùng lặp gắn với tên key danh sách. Có quan hệ chủ–chi tiết giữa hai danh sách.
- Ảnh (mã vạch, QR, logo, chữ ký) được ghi như key đơn mang giá trị ảnh.
- Template gọi được các hàm dùng chung: số thứ tự dòng, cắt chuỗi, đọc số thành chữ, tính tuổi, đổi số thập phân sang phân số, đổi thời gian dạng số sang chuỗi, tạo QR, tạo mã vạch, định dạng mã ICD, tra thông tin nhân viên, ghép dữ liệu (20 hàm).
- Thẻ `<SINGLE_KEY__COMMENT_SIGN…>` trong ô được đổi thành chú thích ô chứa thông tin vị trí ký.
- Trang tính tên `Config_Image` khai báo ảnh cho đầu trang và chân trang.
- Sau khi dựng: công thức được đổi thành giá trị, và một trang tính ẩn `Template_Key` được thêm vào chứa toàn bộ cặp key–giá trị đã ghi.
- Xuất PDF được cho nhánh EMR.

Template văn bản:

- Key đặt trong `[[…]]`. Key không có giá trị được xử lý theo khai báo `missing(...)` trong template hoặc bị xóa.
- File `.doc` được chuyển sang `.docx` trước khi dựng. Template được chép ra thư mục tạm, không sửa file gốc.
- Vùng lặp gắn với tên key danh sách giống bảng tính.
- Mã vạch được mã hóa thành ảnh rồi thay vào key.
- Xem trước dùng một trong hai cửa sổ soạn thảo văn bản, chọn theo cờ trong yêu cầu in (mặc định bật cửa sổ thứ nhất).
- Muốn ra PDF thì xuất file rồi chuyển đổi.
- Hiện chỉ 4 bộ xử lý dùng template văn bản (lệnh ở 6.9). Một bộ xử lý có thể hỗ trợ cả hai loại, rẽ nhánh theo loại template.

Template báo cáo thiết kế sẵn (`.repx`) là loại thứ ba, có trong code nhưng ít dùng (xem 8).

Đầu ra phụ JSON: sau khi xuất file bảng tính, nếu cạnh template có file JSON cùng tên hoặc tên bắt đầu bằng mã mẫu in, bộ xử lý dựng thêm một bản JSON từ cùng dữ liệu. Bản JSON được ghi cạnh file kết quả, ghi vào luồng riêng của yêu cầu in và sao lưu vào thư mục tạm theo ngày. Lỗi ở bước này bị bỏ qua, không làm hỏng bản in.

### 3.10 Nhật ký in

- Mã định danh bản in do bộ xử lý riêng sinh ra. Mặc định rỗng, tức không ghi nhật ký và không đếm số lần in. Ví dụ ở mẫu phiếu khám: `"{mã mẫu in} TREATMENT_CODE:… SERVICE_REQ_CODE:… SERVICE_CODE:… {chữ viết tắt}"`.
- Nội dung nhật ký mặc định là chuỗi mã bệnh nhân, điều trị, yêu cầu dịch vụ, giao dịch, phiếu xuất, phiếu nhập. Bộ xử lý riêng có thể ghi đè.
- Số thứ tự lần in: nếu loại in bật ghi nhật ký, client đọc nhật ký in theo mã mẫu in và mã định danh, lấy số thứ tự lớn nhất cộng 1. Mặc định là 1. Số này được ghi vào key `CURRENT_NUM_ORDER_PRINT` để template hiển thị "in lần thứ n".
- Số thứ tự được tính trong lúc bộ xử lý ghi key, trước khi xuất kết quả. Cửa sổ in nhận thêm một hàm để đọc lại số này.
- Thời điểm ghi: ngay trước khi gửi lệnh in tới máy in. Thứ tự kiểm tra:
  1. Cửa sổ in: nếu loại in yêu cầu lý do in lại và số thứ tự > 1, người dùng phải nhập lý do. Bỏ trống lý do thì hủy in.
  2. Hàm ghi nhật ký: loại in cấm in thì báo "Bạn không được phép in biểu in này", không in.
  3. Nếu loại in bật ghi nhật ký và số thứ tự > 0: loại in cấm in lại mà số thứ tự > 1 thì báo "Biểu in này không cho phép in lại", không in.
  4. Tạo nhật ký in ở backend báo cáo. Thất bại thì báo "Đã có người thực hiện in trước bạn. Vui lòng in lại" (hoặc thông điệp backend trả về) và không in.
  5. Lỗi ngoại lệ trong bước ghi nhật ký không chặn in.
- Nhật ký in còn có đường hàng đợi gửi bất đồng bộ, được đẩy đi khi đóng ứng dụng, nhưng phần gửi định kỳ đã bị tắt và chưa thấy nơi nào thêm vào hàng đợi (xem 8).
- Màn hình xem nhật ký in được mở bằng hàm gọi lại theo mã mẫu in và mã định danh, chỉ khi mã định danh khác rỗng.

### 3.11 Ký số EMR

- Gói thông tin EMR do thư viện nghiệp vụ dùng chung tạo: mã điều trị (hoặc mã mẫu in nếu ngoài điều trị), tên văn bản (tên loại in), mã loại văn bản EMR, mã nghiệp vụ, kiểu ký (thiết bị USB, HSM, mặc định), phòng làm việc, và thông tin kết nối backend của phiên. Tài liệu không ghi giá trị của phần kết nối.
- Trước khi gửi, bộ xử lý bổ sung vào gói:
  - mã nghiệp vụ và cờ tự chọn nghiệp vụ;
  - mã gốc tài liệu: mã định danh bản in, nối thêm `|` và dữ liệu kho dạng `KEY:VALUE|…` nếu có;
  - mã nhóm văn bản (mặc định lấy từ loại in);
  - giá trị cột EMR theo cấu hình ánh xạ cột: mỗi quy tắc `{EmrColumn, Key, Mode}` lấy giá trị key trong template, đổi kiểu theo cột đích (chuỗi ngày `dd/MM/yyyy[ HH:mm]` thành thời gian dạng số). `Mode` là thay thế (mặc định), chèn trước hoặc nối sau giá trị cũ, cách nhau một dấu cách. Lỗi ánh xạ làm hỏng lần in;
  - danh sách người ký theo cấu hình `{Key, Num}`: sắp theo `Num`, bỏ trùng tài khoản, đánh số từ 1.
- Các nhánh:
  - **Mở cửa sổ EMR**: xuất PDF, mở cửa sổ ký với số bản in.
  - **Ký ngay**: nếu người ký hợp lệ thì ký không mở cửa sổ; nếu không thì mở cửa sổ.
  - **Ký và in ngay**, **ký và xem trước**: tương tự, kèm in.
  - **Tạo văn bản**: tạo văn bản EMR không ký. Gói thiếu hoặc không hợp lệ thì thất bại.
- Người ký hợp lệ khi tài khoản tồn tại trong danh sách người ký EMR đang hoạt động. Không có thì báo "Tài khoản {0} chưa được tạo thông tin người ký."

### 3.12 Lưu file và in gộp

- Chế độ lưu file: nếu có đường dẫn thì xóa file cũ rồi ghi; nếu không có đường dẫn mà có luồng bộ nhớ thì ghi vào luồng; không có cả hai thì thất bại.
- In gộp: thư viện in chạy nhiều mẫu ở chế độ lưu vào luồng, gom vào một danh sách tạm theo mã mẫu in, đợi các mẫu chuyển sang trạng thái xong, rồi mở một cửa sổ xem trước chung cho cả nhóm. Danh sách tạm là trạng thái dùng chung toàn ứng dụng.

### 3.13 Giải phóng

Sau mỗi lần chạy, bộ xử lý giải phóng bộ dựng và dữ liệu nếu cấu hình toàn viện cho phép (mặc định có).

### 3.14 Mười hai thư viện in

Mỗi thư viện nhận dữ liệu khóa từ module, tự lấy phần còn lại từ backend, dựng gói dữ liệu in và gọi điểm vào in. Vai trò dưới đây suy từ tên lớp, đầu vào và các mã mẫu in thư viện tham chiếu `[Suy luận]` (xem 8). Danh sách mã mẫu in của từng thư viện lấy bằng lệnh ở 6.12.

| Thư viện | Vai trò | Mã mẫu in tiêu biểu |
|----------|---------|---------------------|
| `PrintAggrExpMest` | Phiếu lĩnh/xuất tổng hợp từ danh sách phiếu xuất | Mps000262, Mps000434 |
| `PrintBordereau` | Bảng kê chi phí khám chữa bệnh của một điều trị | Mps000120–Mps000128 |
| `PrintOtherForm` | Các biểu mẫu khác gắn với điều trị | Mps000227, Mps000242 |
| `PrintPatientUpdate` | In sau khi tiếp nhận/cập nhật bệnh nhân | Mps000001, Mps000178 |
| `PrintPrescription` | Đơn thuốc ngoại trú, nội trú, cận lâm sàng; hỗ trợ in gộp | Mps000044, Mps000050, Mps000338 |
| `PrintPublicMedicines` | Phiếu công khai thuốc | Mps000303 |
| `PrintSarFormData` | Biểu mẫu dữ liệu báo cáo | Mps000288, Mps000289 |
| `PrintServiceReq` | Phiếu chỉ định dịch vụ từ kết quả chỉ định | Mps000001, Mps000026 |
| `PrintServiceReqTreatment` | Phiếu chỉ định theo điều trị | Mps000276 |
| `PrintTestTotal` | Phiếu tổng hợp xét nghiệm | Mps000096, Mps000222, Mps000316 |
| `PrintTreatmentEndTypeExt` | Giấy tờ theo loại ra viện mở rộng | Mps000269, Mps000297 |
| `PrintTreatmentFinish` | Giấy tờ kết thúc điều trị, ra viện | Mps000008, Mps000010 |

## 4. Contract dữ liệu / giao diện

### 4.1 Yêu cầu in (`PrintData`)

| Trường | Ý nghĩa | Mặc định |
|--------|---------|----------|
| `printTypeCode` | Mã mẫu in. Bắt buộc. | — |
| `fileName` | Đường dẫn template. Bắt buộc. | — |
| `data` | Gói dữ liệu in. Bắt buộc. | — |
| `previewType` | Chế độ in (4.2). | Theo thư viện in |
| `callPrintType` | Chọn bộ in phía bảng tính. | Giá trị thứ nhất |
| `printerName` | Tên máy in. | Rỗng |
| `numCopy` | Số bản. | 1 |
| `saveFilePath`, `saveMemoryStream` | Đích khi lưu file. | — |
| `isPreview`, `isAllowExport` | Cờ xem trước, cho phép xuất file. | — |
| `eventLog`, `eventPrint` | Hàm gọi lại sau ghi nhật ký và sau in. | — |
| `ShowPrintLog`, `ShowTutorialModule` | Hàm mở màn hình nhật ký in, hướng dẫn. | — |
| `EmrInputADO` | Gói thông tin EMR (3.11). | Rỗng |
| `PrintMerge` | Trạng thái in gộp: đang chạy / xong. | — |
| `isUserWordContent` | Chọn cửa sổ soạn thảo văn bản khi xem trước. | Bật |
| `saveJsonMemoryStream`, `saveJsonFilePath` | Đích của đầu ra phụ JSON. | — |

Điểm vào in từ chối (trả thất bại, ghi log lỗi) nếu yêu cầu rỗng, `data` rỗng, `fileName` rỗng hoặc `printTypeCode` rỗng.

### 4.2 Chế độ in (`PreviewType`)

| Giá trị | Hành vi |
|---------|---------|
| `Show` | Mở xem trước không chặn |
| `ShowDialog` | Mở xem trước dạng hộp thoại |
| `PrintNow` | In ngay, không xem trước |
| `SaveFile` | Lưu file hoặc luồng (3.12) |
| `EmrShow` | Mở cửa sổ ký EMR |
| `EmrSignNow` | Ký ngay |
| `EmrSignAndPrintNow` | Ký và in ngay |
| `EmrSignAndPrintPreview` | Ký và xem trước |
| `EmrCreateDocument` | Tạo văn bản EMR |

### 4.3 Gói dữ liệu in (PDO)

- Mỗi mã mẫu in có một kiểu gói riêng, kế thừa một kiểu gốc rỗng. Gói nằm ở đơn vị đóng gói riêng `MPS.Processor.MpsNNNNNN.PDO`, tách khỏi bộ xử lý, để thư viện in tham chiếu gói mà không cần tham chiếu bộ xử lý.
- Nội dung: các thực thể nghiệp vụ (bệnh nhân, điều trị, yêu cầu dịch vụ, danh sách dịch vụ…), các đối tượng bổ sung do thư viện in tính sẵn, và có thể có hằng mã mẫu in.
- Gói có nhiều hàm dựng cho các tổ hợp dữ liệu đầu vào khác nhau.
- Bộ xử lý ép kiểu gói về kiểu riêng của mã; sai kiểu là lỗi của lần in.

### 4.4 Key chung

| Key | Giá trị |
|-----|---------|
| `PARENT_ORGANIZATION_NAME`, `ORGANIZATION_NAME`, `ORGANIZATION_ADDRESS` | Thông tin đơn vị |
| `CURRENT_MEDI_ORG_CODE` | Mã cơ sở khám chữa bệnh |
| `CURRENT_TIME_STR` | Thời gian in `dd/MM/yyyy HH:mm:ss` |
| `CURRENT_DATE_STR`, `CURRENT_MONTH_STR` và các key ngày/tháng/năm tách rời | Ngày in |
| `CURRENT_USERNAME`, `CURRENT_LOGINNAME` | Người in |
| `CURRENT_COMPUTER_NAME` | Tên máy trạm |
| `CURRENT_LOGO`, `CURRENT_LOGO_URI` | Logo đơn vị dạng ảnh và đường dẫn |
| `CURRENT_NUM_ORDER_PRINT` | Số thứ tự lần in (chỉ khi > 0) |
| `TREATMENT_QRCODE_COMMON`, `PATIENT_QRCODE_COMMON` | Ảnh QR điều trị, bệnh nhân |

Danh sách đầy đủ là hằng ở nguồn 6.8. Phía module còn một bộ key chung riêng cho các màn hình tự in.

### 4.5 Trường của danh mục loại in mà luồng in dùng

| Trường | Tác dụng |
|--------|----------|
| `PRINT_TYPE_CODE`, `PRINT_TYPE_NAME`, `IS_ACTIVE` | Định danh, tên văn bản EMR, lọc hoạt động |
| `IS_DIGITAL_SIGN` | Ép chế độ EMR (3.7) |
| `BUSINESS_CODES`, `IS_AUTO_CHOOSE_BUSINESS` | Nghiệp vụ EMR |
| `EMR_DOCUMENT_GROUP_CODE`, `EMR_DOCUMENT_TYPE_CODE` | Nhóm và loại văn bản EMR |
| `DO_NOT_ALLOW_PRINT`, `PRINT_EXCEPTION_LOGINNAME` | Cấm in và ngoại lệ |
| `DO_NOT_ALLOW_REPRINT`, `REPRINT_EXCEPTION_LOGINNAME` | Cấm in lại và ngoại lệ |
| `IS_PRINT_LOG` | Bật đếm số lần in và ghi nhật ký |
| `IS_PRINT_EXCEPTION_REASON` | Bắt nhập lý do khi in lại |
| `IS_SINGLE_COPY` | In bản đơn |
| `NUM_COPY_BY_KEY_CFG` | JSON `[{Key, Value, NumCopy}]` |
| `DISABLE_PRINT_BY_KEY_CFG` | JSON `[{Key, Value, Message}]`: giá trị key bằng `Value` thì báo `Message` và chặn in |
| `GEN_SIGNER_BY_KEY_CFG` | JSON `[{Key, Num}]`: người ký lấy từ key |
| `GEN_SIGNATURE_BY_KEY_CFG` | JSON `[{LoginnameKey, SignatureKey}]`: ảnh chữ ký |
| `EMR_COLUMN_MAPPING` | JSON `[{EmrColumn, Key, Mode}]` |

### 4.6 Nhật ký in gửi backend

Gồm thời gian in, mã và tên mẫu in, IP, tài khoản, nội dung nhật ký, mã định danh bản in, số thứ tự lần in, lý do in. Gửi tới backend báo cáo qua hai lời gọi: đọc nhật ký theo mã mẫu in và mã định danh, tạo nhật ký. Cách gọi theo [04-backend-communication.md mục 3.1](04-backend-communication.md#31-luồng-chuẩn-của-một-lời-gọi-từ-màn-hình).

## 5. Quy tắc và bất biến

1. Mỗi mã mẫu in có đúng một bộ xử lý và một gói dữ liệu in. Mã của bộ xử lý suy từ tên đơn vị đóng gói, không khai báo ở nơi khác.
2. Mã mẫu in phải có trong danh mục loại in và đang hoạt động thì mới in được, kể cả khi bộ xử lý tồn tại.
3. Điểm vào in không bao giờ ném lỗi ra ngoài; mọi lỗi quy về kết quả thất bại.
4. Lớp cha của bộ xử lý chỉ gọi backend báo cáo cho nhật ký in. Dữ liệu nghiệp vụ thường do thư viện in lấy sẵn, nhưng đây không phải bất biến: một số bộ xử lý riêng vẫn đọc cache danh mục hoặc tự gọi backend nghiệp vụ (lệnh đếm ở 6.1). Bản viết lại phải giữ được khả năng này hoặc chuyển phần lấy dữ liệu sang thư viện in.
5. Key chung được ghi trước key riêng. Ghi key đơn không ghi đè giá trị đã có, nên giá trị ghi trước thắng nếu khác rỗng.
6. Không viết cứng chuỗi key chung trong bộ xử lý.
7. Nhật ký in phải được tạo thành công trước khi gửi lệnh in tới máy in, trừ khi bước ghi gặp lỗi ngoại lệ. Lưu file và các nhánh EMR không ghi nhật ký in.
8. Không có mã định danh bản in thì không đếm số lần in và không ghi nhật ký.
9. Cấu hình số bản theo key chỉ áp dụng khi người gọi để số bản là 1.
10. Loại in bật ký số luôn đi qua EMR khi có gói EMR; người gọi không chọn được xem trước thường.
11. Template gốc không bị sửa trong lúc dựng; mọi thao tác chạy trên bản tạm hoặc trong bộ nhớ.
12. Đầu ra phụ JSON không bao giờ làm hỏng bản in.

## 6. Hiện thực hiện tại (C#)

### 6.1 Thành phần và số lượng

| Thành phần | Vị trí |
|-----------|--------|
| Điểm vào in | `MPS/MPS/MpsPrinter.cs:72` |
| Nạp danh sách bộ xử lý | `MPS/MPS/MpsPrinter.cs:42`, `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:192` |
| Cấu hình in chung | `MPS/MPS.ProcessorBase/PrintConfig.cs:26` |
| Yêu cầu in | `MPS/MPS.ProcessorBase/Core/PrintData.cs:30` |
| Lớp cha bộ xử lý | `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:64`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:46` |
| Danh sách in gộp | `MPS/MPS/PrintStorage.cs:31` |
| Bộ dựng bảng tính | `Common/Inventec.Common/Inventec.Common.FlexCelExport/Store.cs:83` |
| Bộ dựng văn bản | `Common/Inventec.Common/Inventec.Common.TemplaterExport/Store.cs:51` |
| Xem trước / in bảng tính | `Common/Inventec.Common/Inventec.Common.Print/FlexCelPrintProcessor.cs:298` |
| Phía module | `HIS/HIS.Desktop.Print/PrintGlobalStore.cs:36`, `HIS/HIS.Desktop.Print/PrintTypeCodeStore.cs:26`, `HIS/HIS.Desktop.Print/SetCommonKey.cs:32` |

Lệnh đếm (chạy ở gốc repo):

```sh
ls MPS/MPS.Processor | wc -l                                                    # 832
ls MPS/MPS.Processor | grep -ioE 'mps[0-9]+' | tr a-z A-Z | sort -u | wc -l     # 416
ls MPS/MPS.Processor | grep -ioE 'mps[0-9]+' | tr a-z A-Z | sort | uniq -c | awk '$1!=2'   # rỗng: mỗi mã đúng 2 mục
ls HIS/Plugins | grep -c 'Library.Print'                                        # 12
grep -rl 'BackendDataWorker' MPS/MPS.Processor --include='*.cs' | wc -l         # 47 file đọc cache danh mục
grep -rl 'BackendAdapter' MPS/MPS.Processor --include='*.cs' | wc -l            # 11 file gọi backend
```

Ví dụ bộ xử lý tự gọi backend nghiệp vụ: `MPS/MPS.Processor/MPS.Processor.Mps000096/Mps000096Processor.cs:286`, `MPS/MPS.Processor/MPS.Processor.Mps000517/Mps000517Processor.cs:308`.

Có 415 thư mục kết thúc bằng `.PDO`; thư mục gói thứ 416 là `MPS.Processor.Mps000443PDO` (thiếu dấu chấm). Một số thư mục có tiền tố viết lệch: `MPS.processor.Mps000168.PDO`, `MPS.Processor.MPS000308`, `Mps.Processor.Mps000496`, `MRS.Processor.Mps000506`.

### 6.2 Nguồn cho 3.1–3.2

- Bắt lỗi, trả thất bại: `MPS/MPS/MpsPrinter.cs:72`, gọi bộ xử lý `MPS/MPS/MpsPrinter.cs:80`.
- Thư viện in chọn template rồi gọi lại: `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/PrintPrescriptionProcessor.cs:245`, `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/PrintPrescriptionProcessor.cs:247`, hàm gọi lại `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/PrintPrescriptionProcessor.cs:355`.
- Dựng gói từ dữ liệu API: `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/PrintMps000338.cs:148`, gọi in `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/PrintMps000338.cs:157`.
- Nhật ký hành động cuối lần chạy: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:466`.

### 6.3 Nguồn cho 3.3

- Nạp bộ xử lý lúc đăng nhập: `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1139`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1143`; ở màn hình chính `HIS/HIS.Desktop/Modules/Main/frmMain.cs:592`.
- Thư mục và lọc tên: `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:196`, `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:198`, `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:211`; độ dài tên 27 `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:36`; khóa máy trạm `HIS/HIS.Desktop/App.config:84`.
- Danh mục loại in và cấu hình đơn vị: `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1196`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1202`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1203`; tải lại `HIS/Plugins/HIS.Desktop.Plugins.LocalCacheManager/LocalCacheManager/ProcessData.cs:1146`; gán rỗng thành danh sách rỗng `MPS/MPS.ProcessorBase/PrintConfig.cs:68`.
- EMR: `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1284`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1288`.
- Quyền sửa template: `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1301`, `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1306`.
- Bảng máy in: `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1185`.
- Cấu hình loại in theo module: `HIS/HIS.Desktop.LocalStorage.ConfigPrintType/ConfigPrintTypeWorker.cs:42`, lọc chi nhánh `HIS/HIS.Desktop.LocalStorage.ConfigPrintType/ConfigPrintTypeWorker.cs:50`, tra theo module `HIS/HIS.Desktop.LocalStorage.ConfigPrintType/ConfigPrintTypeWorker.cs:65`, lời gọi `HIS/HIS.Desktop.LocalStorage.ConfigPrintType/SarPrintTypeCfgGet.cs:40`.

### 6.4 Nguồn cho 3.4

- Tra bảng theo mã viết hoa: `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:79`; nạp theo tên file: `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:88`, `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:95`; không thấy: `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:115`.
- Mã từ tên, trùng mã là lỗi: `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:178`, `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:181`.
- Chọn lớp bộ xử lý trong gói: `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:140`, `MPS/MPS.ProcessorBase/Core/ProcessorFactory.cs:256`.
- Kiểm tra danh mục loại in, `ERR.MPS.01`: `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:99`, `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:101`, hằng `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:49`.
- Tên đơn vị đóng gói: `MPS/MPS.Processor/MPS.Processor.Mps000001/MPS.Processor.Mps000001.csproj:11`.

### 6.5 Nguồn cho 3.5

- Loại template theo phần mở rộng: `MPS/MPS.ProcessorBase/FileUtils.cs:52`, gọi khi tạo bộ xử lý `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:237`.
- Gốc thư mục template: `HIS/HIS.Desktop/App.config:66`, `HIS/HIS.Desktop.LocalStorage.Location/PrintStoreLocation.cs:27`, gán vào cấu hình in `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1208`.
- Hành động khi hủy chọn template: `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/PrintPrescriptionProcessor.cs:246`.

### 6.6 Nguồn cho 3.6

- Bảng máy in: `HIS/HIS.Desktop.LocalStorage.LocalData/GlobalVariables.cs:185`, trạng thái module cấu hình máy in `HIS/HIS.Desktop.LocalStorage.LocalData/GlobalVariables.cs:189`, điều kiện dựng `HIS/HIS.Desktop.LocalStorage.LocalData/GlobalVariables.cs:192`, tách chuỗi `HIS/HIS.Desktop.LocalStorage.LocalData/GlobalVariables.cs:202`, ghi đè `HIS/HIS.Desktop.LocalStorage.LocalData/GlobalVariables.cs:244`; giá trị mặc định rỗng `HIS/HIS.Desktop/App.config:67`.
- Thư viện tra máy in: `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/Print.cs:41`.
- Hộp thoại chọn máy in: `Common/Inventec.Common/Inventec.Common.ChoosePrinter/ChoosePrinterProcessor.cs:28`, dùng ở `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintAggrExpMest/PrintMps000262.cs:78`.
- Số bản tối thiểu 1: `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:77`; mặc định `MPS/MPS.ProcessorBase/Core/PrintData.cs:82`. Số bản theo key: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1073`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1077`, khớp đầu tiên `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1092`.
- Chọn chế độ in: mặc định `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/Print.cs:52`, nhánh dùng mặc định `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/Print.cs:96`, nhánh EMR `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/Print.cs:54`, in ngay `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/Print.cs:60`; cấu hình người dùng `HIS/HIS.Desktop.LocalStorage.ConfigApplication/Keys.cs:26`, `HIS/HIS.Desktop.LocalStorage.ConfigApplication/ConfigApplicationWorker.cs:102`.

### 6.7 Nguồn cho 3.7 và 3.13

- Trình tự `Run`: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:265`; key chung `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:278`; hàm template `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:281`; bộ xử lý riêng `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:286`; đồng bộ key, số bản, chặn in `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:287`; chuẩn bị EMR `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:292`.
- Nhánh lưu file `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:337`; EMR `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:371`; xem trước/in ngay `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:440`, gắn hàm nhật ký `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:444`.
- Chặn in theo key: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1018`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1034`.
- Áp cấu hình loại in: ép EMR `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:149`, thông báo `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:188`; cấm in/in lại `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:112`, ngoại lệ `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:115`; quyền xuất `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:84`; bản đơn `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:126`; nghiệp vụ EMR `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:204`, `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:247`.
- Xem trước bảng tính: `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:335`, `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:345`; văn bản `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:283`.
- Giải phóng: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1985`, cờ `MPS/MPS.ProcessorBase/PrintConfig.cs:98`, cấu hình toàn viện `HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1216`.

### 6.8 Nguồn cho 3.8 và 4.4

- Bộ xử lý mẫu: `MPS/MPS.Processor/MPS.Processor.Mps000001/Mps000001Processor.cs:112`; đọc template `MPS/MPS.Processor/MPS.Processor.Mps000001/Mps000001Processor.cs:121`; mã vạch `MPS/MPS.Processor/MPS.Processor.Mps000001/Mps000001Processor.cs:49`; key danh sách `MPS/MPS.Processor/MPS.Processor.Mps000001/Mps000001Processor.cs:133`; đổ thực thể `MPS/MPS.Processor/MPS.Processor.Mps000001/Mps000001Processor.cs:259`.
- Đổ thực thể, `TDL_`, bỏ trường điều hướng: `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:488`, `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:497`, `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:502`, `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:526`.
- Không ghi đè: `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:414`, `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:424`.
- Key chung: `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:379`, định dạng thời gian `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:388`, logo `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:401`; hằng `MPS/MPS.ProcessorBase/CommonKey.cs:29`, `MPS/MPS.ProcessorBase/CommonKey.cs:46`, `MPS/MPS.ProcessorBase/CommonKey.cs:49`; quy ước không viết cứng `MPS/MPS.ProcessorBase/CommonKey.cs:22`; key mở rộng `MPS/MPS.Processor/MPS.Processor.Mps000001/Mps000001ExtendSingleKey.cs:5`; số thứ tự in `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:452`.
- Key chung phía module: `HIS/HIS.Desktop.Print/CommonKey.cs:27`, `HIS/HIS.Desktop.Print/SetCommonKey.cs:32`.
- QR: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:533`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:556`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:579`, mức sửa lỗi `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:597`.
- Ảnh chữ ký: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:621`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:641`.
- Thông tin nhân viên cho hàm template: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1358`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1364`.

### 6.9 Nguồn cho 3.9

- Bảng tính: ghi key đơn `Common/Inventec.Common/Inventec.Common.FlexCelExport/ProcessSingleTag.cs:105`; vùng lặp `Common/Inventec.Common/Inventec.Common.FlexCelExport/ProcessObjectTag.cs:43`; chủ–chi tiết `Common/Inventec.Common/Inventec.Common.FlexCelExport/ProcessObjectTag.cs:114`; ảnh mã vạch `Common/Inventec.Common/Inventec.Common.FlexCelExport/ProcessBarCodeTag.cs:56`; hàm template `Common/Inventec.Common/Inventec.Common.FlexCelExport/Store.cs:40`, `Common/Inventec.Common/Inventec.Common.FlexCelExport/Store.cs:129`; thẻ chú thích `Common/Inventec.Common/Inventec.Common.FlexCelExport/Store.cs:175`; ảnh đầu/chân trang `Common/Inventec.Common/Inventec.Common.FlexCelExport/Store.cs:443`; đổi công thức và trang ẩn `Common/Inventec.Common/Inventec.Common.FlexCelExport/Store.cs:604`, `Common/Inventec.Common/Inventec.Common.FlexCelExport/Store.cs:612`; PDF `Common/Inventec.Common/Inventec.Common.FlexCelExport/Store.cs:660`.
- Văn bản: thẻ `[[…]]` `Common/Inventec.Common/Inventec.Common.TemplaterExport/Store.cs:198`; `.doc` sang `.docx` `Common/Inventec.Common/Inventec.Common.TemplaterExport/Store.cs:58`; chép ra thư mục tạm `Common/Inventec.Common/Inventec.Common.TemplaterExport/Store.cs:68`; `missing(...)` `Common/Inventec.Common/Inventec.Common.TemplaterExport/Store.cs:74`; xóa key thiếu `Common/Inventec.Common/Inventec.Common.TemplaterExport/Store.cs:144`; vùng lặp `Common/Inventec.Common/Inventec.Common.TemplaterExport/ProcessObjectTag.cs:33`; mã vạch `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1313`; PDF `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1295`; cờ cửa sổ soạn thảo `MPS/MPS.ProcessorBase/Core/PrintData.cs:47`, `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:290`.
- Bộ xử lý hai loại template: `MPS/MPS.Processor/MPS.Processor.Mps000204/Mps000204Processor.cs:142`, `MPS/MPS.Processor/MPS.Processor.Mps000204/Mps000204Processor.cs:193`. Đếm bộ xử lý dùng template văn bản: `grep -rl 'templaterExportStore' MPS/MPS.Processor --include='*Processor.cs' | wc -l` (= 4).
- Loại thứ ba: `MPS/MPS.ProcessorBase/PrintConfig.cs:39`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1131`.
- JSON phụ: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:68`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:85`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:117`, ghi file `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:192`, sao lưu `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:205`, gọi sau xuất bảng tính `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1174`.

### 6.10 Nguồn cho 3.10 và 4.6

- Mã định danh mặc định rỗng: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1882`; mẫu: `MPS/MPS.Processor/MPS.Processor.Mps000001/Mps000001Processor.cs:390`, `MPS/MPS.Processor/MPS.Processor.Mps000001/Mps000001Processor.cs:412`.
- Nội dung mặc định: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1808`.
- Số thứ tự tính trong lúc ghi key: `MPS/MPS.Processor/MPS.Processor.Mps000001/Mps000001Processor.cs:126`; hàm đọc lại cho cửa sổ in `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:445`. Hàm đếm: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1694`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1700`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1708`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1711`.
- Ghi nhật ký: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1732`, cấm in `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1740`, cấm in lại `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1755`, bản ghi `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1758`, tạo `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1774`, thất bại `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1789`, ngoại lệ `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1796`.
- Phía cửa sổ in: `Common/Inventec.Common/Inventec.Common.FlexCelPrint/frmSetupPrintPreview.cs:41`, `Common/Inventec.Common/Inventec.Common.FlexCelPrint/frmSetupPrintPreview__Plus_Print.cs:42`, lý do in lại `Common/Inventec.Common/Inventec.Common.FlexCelPrint/frmSetupPrintPreview__Plus_Print.cs:58`, ghi rồi in `Common/Inventec.Common/Inventec.Common.FlexCelPrint/frmSetupPrintPreview__Plus_Print.cs:74`.
- Hàng đợi: `MPS/MPS.ProcessorBase/PrintLog/PrintLogProcess.cs:48`, phần gửi bị tắt `MPS/MPS.ProcessorBase/PrintLog/PrintLogProcess.cs:72`, đẩy khi đóng `MPS/MPS.ProcessorBase/PrintLog/PrintLogProcess.cs:106`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:461`; chu kỳ `HIS/HIS.Desktop/App.config:111`.
- Mở màn hình nhật ký: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:446`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1951`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:596`.

### 6.11 Nguồn cho 3.11 và 3.12

- Gói EMR: `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:183`, `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:194`, kiểu ký `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:207`; gọi từ thư viện in `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/Print.cs:50`.
- Bổ sung trước khi gửi: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:297`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:306`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:313`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:316`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:322`; dữ liệu kho `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1930`.
- Ánh xạ cột: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:804`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:817`, ngày `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:886`; chế độ ghép `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:711`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:746`.
- Người ký: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:477`; kiểm tra `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1663`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1675`.
- Các nhánh: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1390`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1436`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1465`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1490`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1543`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1610`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1649`.
- Lưu file: `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:341`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:356`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:362`.
- In gộp: `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/Print.cs:67`, `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/PrintPrescriptionProcessor.cs:251`; trạng thái `MPS/MPS.ProcessorBase/Core/Enums.cs:27`, `MPS/MPS/PrintStorage.cs:47`; cửa sổ gộp `Common/Inventec.Common/Inventec.Common.Print/FlexCelPrintProcessor.cs:455`, `Common/Inventec.Common/Inventec.Common.Print/FlexCelPrintProcessor.cs:482`.

### 6.12 Nguồn cho 3.14 và 4.1–4.5

Lớp chính của 12 thư viện in:

| Thư viện | Lớp chính |
|----------|-----------|
| `PrintAggrExpMest` | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintAggrExpMest/PrintAggrExpMestProcessor.cs:32` |
| `PrintBordereau` | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintBordereau/PrintBordereauProcessor.cs:57` |
| `PrintOtherForm` | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintOtherForm/PrintOtherFormProcessor.cs:56` |
| `PrintPatientUpdate` | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPatientUpdate/PrintPatientUpdateProcessor.cs:42` |
| `PrintPrescription` | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/PrintPrescriptionProcessor.cs:34` |
| `PrintPublicMedicines` | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPublicMedicines/PrintPublicMedicinesProcessor.cs:35` |
| `PrintSarFormData` | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintSarFormData/PrintSarFormDataProcessor.cs:32` |
| `PrintServiceReq` | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintServiceReq/PrintServiceReqProcessor.cs:39` |
| `PrintServiceReqTreatment` | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintServiceReqTreatment/PrintServiceReqProcessor.cs:40` |
| `PrintTestTotal` | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintTestTotal/PrintTestTotalProcessor.cs:34` |
| `PrintTreatmentEndTypeExt` | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintTreatmentEndTypeExt/PrintTreatmentEndTypeExtProcessor.cs:41` |
| `PrintTreatmentFinish` | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintTreatmentFinish/PrintTreatmentFinishProcessor.cs:36` |

Liệt kê mã mẫu in một thư viện tham chiếu (thay `<Tên>`):

```sh
grep -rhoE 'Mps[0-9]{6}' HIS/Plugins/HIS.Desktop.Plugins.Library.<Tên> --include='*.cs' | sort -u
```

Tài liệu module đã có: `docs/HIS.Desktop.Plugins.Library.PrintPrescription.md`, `docs/HIS.Desktop.Plugins.Library.PrintBordereau.md`.

Contract:

- Yêu cầu in: trường `MPS/MPS.ProcessorBase/Core/PrintData.cs:30`, hàm dựng chính `MPS/MPS.ProcessorBase/Core/PrintData.cs:105`; kiểm tra `MPS/MPS/MpsPrinter.cs:54`.
- Chế độ in: `MPS/MPS.ProcessorBase/PrintConfig.cs:26`; bộ in `MPS/MPS.ProcessorBase/PrintConfig.cs:46`.
- Gói dữ liệu in: kiểu gốc `MPS/MPS.ProcessorBase/Core/RDOBase.cs:22`; mẫu `MPS/MPS.Processor/MPS.Processor.Mps000001.PDO/Mps000001PDO.cs:28`, `MPS/MPS.Processor/MPS.Processor.Mps000001.PDO/Mps000001PDO__PublicKey.cs:31`; hằng mã `MPS/MPS.Processor/MPS.Processor.Mps000044.PDO/Mps000044PDO.cs:40`; ép kiểu `MPS/MPS.Processor/MPS.Processor.Mps000001/Mps000001Processor.cs:43`.
- Trường danh mục loại in: xem các dòng ở 6.7, 6.10, 6.11 và `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:138`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1023`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1081`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:629`. Kiểu cấu hình JSON: `MPS/MPS.ProcessorBase/Core/DisablePrintByCFGADO.cs:1`, `MPS/MPS.ProcessorBase/Core/NumCopyPrintByCFGADO.cs:1`, `MPS/MPS.ProcessorBase/Core/SignerByConfigADO.cs:1`, `MPS/MPS.ProcessorBase/Core/GenSignatureImageKeyADO.cs:1`, `MPS/MPS.ProcessorBase/Core/EmrColumnMappingADO.cs:1`.

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

| Điểm gắn | Hiện tại | Khi chuyển đổi |
|----------|----------|----------------|
| Nạp bộ xử lý | Mỗi mẫu in là một DLL nạp động bằng `Assembly.LoadFrom`, tìm lớp có `BaseType == AbstractProcessor`; ghi log lỗi nếu DLL không build cho .NET 4.0/4.5 (chỉ ghi log). | Nền tảng mới cần cơ chế đăng ký tương đương (bảng mã → bộ xử lý). Có thể biên dịch tĩnh 416 bộ xử lý; giữ quy tắc một mã một bộ xử lý. |
| Bộ dựng bảng tính | FlexCel (`FlexCelReport`, `XlsFile`), dùng cú pháp thẻ của FlexCel trong template, hàm người dùng đăng ký bằng tên `FlFunc…`. | Template bảng tính hiện có phụ thuộc cú pháp FlexCel. Muốn dùng lại nguyên template thì cần thư viện tương thích FlexCel, hoặc chuyển đổi toàn bộ template. |
| Bộ dựng văn bản | NGS Templater (thẻ `[[…]]`); thư viện tự xóa dòng chữ watermark bản chưa cấp phép trong `ProcessLisence`. | Kiểm tra giấy phép trước khi tái sử dụng. Cú pháp `[[…]]` và `missing(...)` là của Templater. |
| Loại báo cáo thứ ba | DevExpress XtraReport (`.repx`) qua `Inventec.Common.XtraReportExport`. | Chỉ vài mẫu dùng; có thể dựng lại riêng. |
| Xem trước, in | Cửa sổ của `Inventec.Common.FlexCelPrint`; nhánh in ngay qua Aspose khi `PrintCFG.IDEPrintType == 2`, nhưng mặc định là 1 và chưa thấy nơi gán 2. `CallPrintType { Flexcel, Devexpress }` chọn bộ in. | Hàm gọi lại ghi nhật ký phải chạy trong cửa sổ in, trước lệnh in thật. |
| Xem trước văn bản | `WordContent` (mặc định) hoặc `RichEditorStore` (DevExpress RichEdit, DLL đóng). | — |
| Chọn template | `RichEditorStore.RunPrintTemplate` trong `Inventec.Common.RichEditor` (DLL đóng ở `lib/`, tham chiếu `MPS/MPS.ProcessorBase/MPS.ProcessorBase.csproj:117`). | Phải dựng lại từ đầu; hành vi chưa xác minh (xem 8). |
| Ký số | `Inventec.Common.SignLibrary` (DLL đóng, `MPS/MPS.ProcessorBase/MPS.ProcessorBase.csproj:120`): `SignLibraryGUIProcessor.ShowPopup`, `SignNow`, `CreateDocument`. | Xem [12-integrations.md](12-integrations.md). |
| Cấu hình máy trạm | `App.config`: `HIS.Desktop.PrintTemplate`, `His.Config.PrintType.Printer`, `MPS.Processor.Instance.Dll.Folder`, `MPS.PrintLog.RepeatTime`. | Xem [07-configuration.md](07-configuration.md). |
| Trạng thái toàn cục | `PrintConfig` (static), `PrintStorage.PrintDatas` (static), `GlobalVariables.dicPrinter` (static). | Có rủi ro khi in song song nhiều luồng; nền tảng mới nên truyền ngữ cảnh in tường minh. |
| Định dạng ngày | Key chung định dạng `dd/MM/yyyy HH:mm:ss`; thời gian trong dữ liệu là số `yyyyMMddHHmmss`. | Xem [11-data-conventions.md](11-data-conventions.md). |
| Mã cũ | Còn lớp `MPS.PrintConfig` cũ ở `MPS/MPS/Old/PrintConfig.cs:1`, một số plugin vẫn gán, ví dụ `HIS/Plugins/HIS.Desktop.Plugins.ExportBlood/frmExportBlood.cs:179`. | Bỏ khi viết lại. |

## 8. Câu hỏi mở / suy luận chưa xác minh

Suy luận:

1. `[Suy luận]` Cách chọn file template cho một mã mẫu in (bước 3–4 ở 3.2, 3.5). Code chọn nằm trong DLL đóng. Dấu hiệu: thư mục gốc template, quy tắc tìm file JSON theo tiền tố mã mẫu in (`MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:59`) gợi ý mỗi mã có một hoặc nhiều file tên bắt đầu bằng mã trong cùng thư mục, và có hành động khi người dùng hủy chọn. Cần mã nguồn `Inventec.Common.RichEditor` để xác minh.
2. `[Suy luận]` Tên máy in rỗng nghĩa là dùng máy in mặc định của hệ điều hành (3.6). Chưa đọc được đoạn xử lý trong cửa sổ in.
3. `[Suy luận]` Cấu hình loại in theo module/chi nhánh (`SAR_PRINT_TYPE_CFG`, 3.3 bước 7) dùng vào việc gì. Đã thấy nơi nạp và tra theo module, chưa đọc nơi dùng kết quả; các trường nằm trong EFMODEL ở `lib/`.
4. `[Suy luận]` Cú pháp thẻ cụ thể trong template bảng tính (3.9). Template không có trong repo.
5. `[Suy luận]` Vai trò của 12 thư viện in (3.14) suy từ tên lớp, đầu vào hàm dựng và mã mẫu in tham chiếu.
6. `[Suy luận]` Thứ tự gọi trong sequenceDiagram ở 3.2 phía cửa sổ ký EMR suy từ tên hàm của DLL đóng.

Câu hỏi mở và điểm lệch:

1. Hàng đợi nhật ký in bất đồng bộ (`PrintLogProcess`) có phần gửi định kỳ bị chú thích bỏ và chưa thấy nơi gọi `Add`. Còn dùng hay đã bỏ?
2. Ở nhánh mở cửa sổ EMR với template văn bản, PDF được đọc từ `saveFilePath` (`MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1407`); nếu đường dẫn rỗng thì có lỗi không?
3. Khi người ký không hợp lệ ở nhánh mở cửa sổ EMR, code vẫn mở cửa sổ (`MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1420` có `TODO`). Hành vi mong muốn là gì?
4. Nhánh in ngay theo cấu hình trong thư viện đơn thuốc không gắn gói EMR (`HIS/Plugins/HIS.Desktop.Plugins.Library.PrintPrescription/Print.cs:65`), nên loại in bật ký số sẽ báo chưa tích hợp. Có chủ ý không?
5. Lỗi ngoại lệ khi ghi nhật ký in vẫn cho in (`MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1796`). Đây có phải chính sách mong muốn khi backend báo cáo không truy cập được?
6. Khi khóa máy trạm có giá trị và module cấu hình máy in có trạng thái lưu nhưng không có mục `His.Config.PrintType.Printer`, giá trị thứ hai rỗng và bước tách chuỗi sẽ lỗi (`HIS/HIS.Desktop.LocalStorage.LocalData/GlobalVariables.cs:203`). Cần xác nhận hành vi mong muốn.
7. `CLAUDE.md` ghi 802 bộ xử lý; số đếm hiện tại là 416 mã mẫu in (832 thư mục). `.claude/rules/print_integration.md` tham chiếu `PrintTypeCodeWorker.PRINT_TYPE_CODE__…`, nhưng lớp này rỗng (`HIS/HIS.Desktop/Base/PrintTypeCodeWorker.cs:26`); hằng mã thực nằm ở `HIS/HIS.Desktop.Print/PrintTypeCodeStore.cs:28`.
8. Loại báo cáo thứ ba (`.repx`) và đầu ra phụ JSON có còn là hướng phát triển, hay chỉ phục vụ vài mẫu riêng?
9. Bộ xử lý nào tự gọi backend hoặc cache, và có nên dời phần lấy dữ liệu đó sang thư viện in khi viết lại không (xem quy tắc 4)?
