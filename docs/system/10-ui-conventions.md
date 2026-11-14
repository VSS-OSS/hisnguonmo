# Quy ước hành vi giao diện dùng chung

> Phạm vi: hành vi UI xuyên suốt mọi module (ghi nhớ trạng thái control, cột audit, validation, chỉ báo chờ, chống bấm đúp, focus, phím tắt, phân trang, thứ tự nạp màn hình, tùy biến giao diện theo cấu hình) · Nguồn chính: `HIS/HIS.Desktop.Utility/FormBase.cs`, `HIS/HIS.Desktop.Utility/UserControlBase.cs`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs`, `Common/Inventec.UC/Inventec.UC.Pagging/` · Mức xác minh: Một phần (một số mục chỉ có trong quy ước của dự án hoặc chỉ thấy ở plugin mẫu; xem nhãn từng mục)

## 1. Mục đích và phạm vi

File này đặc tả các hành vi giao diện mà người dùng đã quen và bản viết lại phải giữ, bất kể nền tảng UI mới là gì. Mỗi hành vi được phân loại theo nguồn gốc:

| Loại | Ý nghĩa |
|------|---------|
| **Nền tảng** | Lớp nền màn hình hoặc thư viện dùng chung tự làm, mọi module được hưởng. Đã đọc code. |
| **Mẫu phổ biến** | Không có ở lớp nền; từng module tự viết theo cùng một mẫu. Dẫn chứng bằng plugin cụ thể. |
| **Quy ước của dự án** | Chỉ có trong `.claude/rules/ui_rules.md`, chưa thấy code thực thi chung. Đây là mong muốn, không phải bằng chứng hành vi. |

Không thuộc phạm vi:
- Vòng đời mở/đóng module và truyền tham số giữa module: [03-plugin-lifecycle.md](03-plugin-lifecycle.md).
- Hiển thị thông báo kết quả gọi backend và xử lý mất phiên: [04-backend-communication.md](04-backend-communication.md).
- Tầng lưu cấu hình (`HisConfig`, `ConfigApplication`): [07-configuration.md](07-configuration.md).
- Chuỗi hiển thị theo ngôn ngữ: [09-localization.md](09-localization.md).
- Định dạng thời gian `long` và trường audit trong thực thể: [11-data-conventions.md](11-data-conventions.md).
- Ghi log hành động mở/đóng module: [13-operations.md](13-operations.md).
- Bố cục, màu sắc, kích thước control cụ thể (quy tắc trình bày thuần thị giác).

## 2. Khái niệm

Thuật ngữ chung (Module, Định danh module, Màn hình, Thành phần UI dùng chung, ControlState, ConfigApplication, HisConfig) xem [00-index.md mục 5](00-index.md#5-thuật-ngữ). Bổ sung cho file này:

| Thuật ngữ | Định nghĩa |
|-----------|------------|
| Màn hình cửa sổ | Màn hình module mở dạng cửa sổ riêng (popup). |
| Màn hình tab | Màn hình module nhúng vào một tab của shell. |
| Lớp nền màn hình | Hành vi chung mà mọi màn hình kế thừa: nạp tùy biến, phím tắt hệ thống, dọn dẹp khi đóng. |
| Trạng thái control ghi nhớ | Một cặp (khóa, giá trị) gắn với một module, lưu lại lựa chọn của người dùng giữa các lần mở. |
| Đường dẫn control | Chuỗi tên các control từ ngoài vào trong, nối bằng dấu chấm. Dùng để cấu hình ẩn, đổi nhãn, focus mặc định. |
| Chỉ báo chờ | Cửa sổ "đang xử lý" hiển thị khi một thao tác kéo dài. |
| Thư viện nội dung | Các đoạn văn bản mẫu có mã gõ tắt (`HIS_TEXT_LIB.HOT_KEY`), được bung ra khi người dùng gõ mã rồi nhấn Space. |
| Lưới dữ liệu | Bảng nhiều dòng nhiều cột hiển thị danh sách bản ghi. |

## 3. Đặc tả hành vi

Ký hiệu `[Hn]` trỏ tới bảng bằng chứng ở mục 6.1.

### 3.1 Thứ tự nạp màn hình

Khi một màn hình mở, có hai luồng chạy:

1. **Phần của module** chạy trong sự kiện nạp màn hình. Không có thứ tự bắt buộc ở lớp nền. Quy ước của dự án [H50] định thứ tự: nạp danh mục chọn → gán chuỗi ngôn ngữ → khai báo validation → thứ tự tab → giá trị mặc định → đọc trạng thái control ghi nhớ → nạp lưới dữ liệu. Plugin mẫu chạy khác thứ tự này [H51] (xem mục 8).
2. **Phần của lớp nền** [H1] chỉ chạy khi màn hình có định danh module. Các bước được đẩy sang luồng phụ rồi quay về luồng giao diện, nên chạy **sau** phần của module và thứ tự giữa chúng không được bảo đảm:
   - ẩn control theo cấu hình ẩn control [H20];
   - đổi nhãn nút, đổi phím tắt theo cấu hình tùy biến nút, và khôi phục bố cục cột lưới nếu module được bật [H22][H24];
   - đổi phông chữ nếu module nằm trong danh sách áp phông đặc biệt [H2].
3. Lớp nền ghi log hành động `OpenModule` kèm thời gian mở (giây) [H1].

```mermaid
flowchart TD
    A["Shell yêu cầu mở module"] --> B["Dựng màn hình, gán định danh module"]
    B --> C["Sự kiện nạp màn hình"]
    subgraph MOD["Phần của module (quy ước của dự án)"]
        M1["Nạp danh mục chọn từ cache"] --> M2["Gán chuỗi ngôn ngữ"]
        M2 --> M3["Khai báo validation"]
        M3 --> M4["Thứ tự tab"]
        M4 --> M5["Giá trị mặc định"]
        M5 --> M6["Đọc trạng thái control ghi nhớ (bật cờ chặn ghi)"]
        M6 --> M7["Nạp lưới dữ liệu trang đầu (có chỉ báo chờ)"]
    end
    C --> M1
    C --> N0{"Có định danh module?"}
    subgraph BASE["Phần của lớp nền (bất đồng bộ)"]
        N1["Ẩn control theo cấu hình"]
        N2["Đổi nhãn, phím tắt; khôi phục bố cục lưới"]
        N3["Đổi phông nếu được cấu hình"]
    end
    N0 -- "Có" --> N1
    N0 -- "Có" --> N2
    N0 -- "Có" --> N3
    N0 -- "Không" --> L["Ghi log OpenModule"]
    N1 --> L
    N2 --> L
    N3 --> L
    M7 --> R["Màn hình sẵn sàng"]
```

Quy ước của dự án về tốc độ nạp [H52]: dữ liệu danh mục (lấy từ cache) nạp trước, dữ liệu cần gọi backend nạp sau; tab chưa được chọn thì chưa nạp dữ liệu. Mục này chưa có code chung bảo đảm.

### 3.2 Ghi nhớ trạng thái control

Cho phép một màn hình nhớ lựa chọn của người dùng (ví dụ ô "In ngay", "Ký số") giữa các lần mở. Loại: **Nền tảng** cho kho lưu, **Mẫu phổ biến** cho cách màn hình dùng kho.

**Hai phạm vi lưu** [H10]:

| Phạm vi | Nơi lưu | Thời gian sống |
|---------|---------|----------------|
| Bền vững | Cơ sở dữ liệu cục bộ trên máy trạm [H11] | Qua nhiều lần chạy ứng dụng, trên cùng máy |
| Theo phiên | Danh sách trong bộ nhớ của tiến trình | Đến khi tắt ứng dụng |

**Luồng đọc** (khi nạp màn hình) [H12][H51]:
1. Bật cờ chặn ghi.
2. Lấy toàn bộ bản ghi có định danh module trùng màn hình hiện tại.
3. Với mỗi bản ghi, tìm control có tên bằng khóa và gán giá trị cho control đó.
4. Tắt cờ chặn ghi. Quy ước của dự án yêu cầu tắt cả trong nhánh lỗi [H56]; plugin mẫu không làm vậy [H57].

**Luồng ghi** (khi người dùng đổi giá trị) [H13][H53]:
1. Nếu cờ chặn ghi đang bật thì bỏ qua. Nhờ vậy việc gán giá trị ở bước đọc không tự ghi ngược lại.
2. Tìm bản ghi có khóa bằng tên control trong danh sách đang giữ. Có thì cập nhật giá trị, chưa có thì thêm mới.
3. Gửi **toàn bộ danh sách** của module xuống kho. Kho so với dữ liệu đang lưu của module đó:
   - khóa mới thì thêm;
   - khóa đã có thì cập nhật giá trị;
   - khóa đang lưu nhưng không có trong danh sách gửi xuống thì **xóa**.
4. Danh sách rỗng bị từ chối, không có thay đổi nào [H14].

**Xóa toàn bộ trạng thái của module**: người dùng nhấn `Ctrl+Shift+R` trên màn hình cửa sổ. Thao tác này chỉ xóa phạm vi bền vững [H15]. Phạm vi theo phiên có thao tác xóa riêng nhưng không gắn phím tắt nào [H16].

```mermaid
stateDiagram-v2
    [*] --> DangNap: Mở màn hình
    DangNap: Cờ chặn ghi = bật
    DangNap --> SanSang: Đã gán giá trị đã lưu
    SanSang: Cờ chặn ghi = tắt
    SanSang --> Ghi: Người dùng đổi giá trị
    Ghi: Gửi toàn bộ danh sách của module
    Ghi --> SanSang: Thêm, sửa, xóa theo khóa
    SanSang --> DaXoa: Ctrl+Shift+R (màn hình cửa sổ)
    DaXoa --> [*]
```

### 3.3 Bốn cột audit trên lưới dữ liệu

Khi lưới hiển thị bản ghi của **một** bảng hoặc **một** view, lưới có 4 cột audit đặt **cuối cùng**, đúng thứ tự [H30][H54]:

| # | Tiêu đề hiển thị | Trường nguồn | Cách hiển thị |
|---|------------------|--------------|---------------|
| 1 | Thời gian tạo | `CREATE_TIME` | Đổi số thời gian sang chuỗi `dd/MM/yyyy HH:mm:ss` |
| 2 | Người tạo | `CREATOR` | Nguyên văn |
| 3 | Thời gian sửa | `MODIFY_TIME` | Như cột 1 |
| 4 | Người sửa | `MODIFIER` | Nguyên văn |

- Quy tắc đổi thời gian [H31]: số `yyyyMMddHHmmss` có ít nhất 14 chữ số thì đổi thành `dd/MM/yyyy HH:mm:ss`. Ít hơn 14 chữ số (kể cả giá trị rỗng, được coi là 0) thì ô để trống.
- Cột audit chỉ đọc. Lưới ghép dữ liệu từ nhiều bảng thì không bắt buộc có 4 cột này. Hai ý này là quy ước của dự án [H54].
- Plugin mẫu quản trị danh mục sắp danh sách theo thời gian sửa giảm dần [H35].

### 3.4 Validation tại chỗ

Loại: **Nền tảng** cho các luật kiểm tra, **Mẫu phổ biến** cho cách gọi.

**Hiển thị** [H40][H41]: lỗi hiện ngay cạnh control vi phạm, gồm biểu tượng ở mức **cảnh báo** và một câu mô tả. Câu mặc định là "Trường dữ liệu bắt buộc" (tiếng Anh: "Required fields"), lấy từ kho thông báo dùng chung. Không dùng hộp thoại cho từng trường.

**Các luật dựng sẵn**:

| Luật | Điều kiện hợp lệ | Nguồn |
|------|------------------|-------|
| Bắt buộc nhập | Ô văn bản: nội dung sau khi bỏ khoảng trắng hai đầu không rỗng. Ô chọn: đã có giá trị. Ô chọn dạng số: giá trị khác rỗng và khác 0. Ô ngày: có giá trị và không phải ngày nhỏ nhất. Ô số: có giá trị. | [H42] |
| Luật tùy biến | Màn hình truyền vào một hàm kiểm tra (trả đúng/sai) và tùy chọn một hàm trả câu báo lỗi. Có thể chỉ dùng hàm tùy biến, bỏ qua kiểm tra rỗng. | [H42][H43] |
| Độ dài tối đa | Số **byte theo mã hóa UTF-8** của nội dung sau khi bỏ khoảng trắng hai đầu không vượt giới hạn. Câu lỗi: "Trường dữ liệu vượt quá ký tự cho phép". Có thể kèm cờ bắt buộc. | [H44] |
| Cặp mã + ô chọn | Ô nhập mã có nội dung **và** ô chọn tương ứng đã có giá trị. | [H45] |

**Luồng khi lưu** (mẫu phổ biến) [H46]:
1. Chạy toàn bộ luật của màn hình. Có lỗi thì dừng và không gọi backend.
2. Trong các control lỗi, focus vào control có thứ tự tab nhỏ nhất và bôi đen nội dung [H47].
3. Khi người dùng chọn dòng khác trên lưới thì xóa hết biểu tượng và câu lỗi [H48]. Quy ước của dự án yêu cầu xóa cả khi nhấn làm mới [H58]; plugin mẫu chưa làm bước này.

### 3.5 Chỉ báo chờ

Loại: **Nền tảng** [H60].

- Lệnh "bắt đầu chờ" **không** hiện chỉ báo ngay. Hệ thống đợi một khoảng trễ (cấu hình máy trạm, hiện đặt 1000 ms; nếu không cấu hình thì 2000 ms) [H61]. Nếu hết khoảng trễ mà chưa có lệnh "kết thúc chờ" thì mới hiện cửa sổ "đang xử lý".
- Lệnh "kết thúc chờ" đóng chỉ báo ngay. Sau đó một bộ canh chạy thêm một lần, sau hai lần khoảng trễ, và đóng chỉ báo nếu nó vẫn còn hiện [H62].
- Chỉ có **một** chỉ báo cho toàn ứng dụng, không đếm số lần lồng nhau. Một lệnh "kết thúc chờ" bất kỳ sẽ tắt chỉ báo, kể cả khi còn thao tác khác đang chờ [H60].
- Mọi đường thoát của thao tác, kể cả nhánh lỗi, phải gọi "kết thúc chờ" **trước khi** hiển thị thông báo kết quả [H46][H63].

```mermaid
sequenceDiagram
    participant M as Màn hình
    participant W as Chỉ báo chờ
    participant B as Backend
    M->>W: Bắt đầu chờ
    W->>W: Đợi khoảng trễ
    M->>B: Gọi API
    alt Xong trước khoảng trễ
        B-->>M: Kết quả
        M->>W: Kết thúc chờ (không hiện gì)
    else Quá khoảng trễ
        W->>W: Hiện cửa sổ đang xử lý
        B-->>M: Kết quả hoặc lỗi
        M->>W: Kết thúc chờ, đóng cửa sổ
    end
    M->>M: Hiện thông báo kết quả
```

### 3.6 Chống bấm đúp và khóa nút

Lớp nền **không** có cơ chế chung. Hành vi quan sát được:

| Cách làm | Loại | Nguồn |
|----------|------|-------|
| Phím tắt của thao tác ghi hoặc thực hiện (thêm, sửa, làm lại, thực hiện, gọi bệnh nhân) chỉ chạy khi nút đó đang bật. Phím tắt tìm kiếm thì chạy mà không kiểm tra. | Mẫu phổ biến | [H70][H71][H79] |
| Xử lý lưu dừng ngay nếu các nút lưu đều đang tắt. | Mẫu phổ biến | [H72] |
| Sau khi lưu thành công một giao dịch thì tắt các nút lưu (không cho lưu lại cùng bản ghi). Lưu thất bại thì bật lại. | Mẫu phổ biến | [H73] |
| Nút sửa bị tắt khi bản ghi đang chọn đã bị khóa. | Mẫu phổ biến | [H74] |
| Tắt nút ngay khi bấm và bật lại khi xử lý xong. | Quy ước của dự án | [H75] |

### 3.7 Focus sau thao tác

| Thời điểm | Hành vi | Loại | Nguồn |
|-----------|---------|------|-------|
| Lưu thành công | Focus ô nhập đầu tiên của form (ô mã) và bôi đen nội dung. | Mẫu phổ biến | [H76] |
| Enter trong một ô nhập | Chuyển focus sang ô kế tiếp theo thứ tự nhập liệu. | Mẫu phổ biến | [H77] |
| Lưu bị lỗi validation | Focus ô lỗi đầu tiên theo thứ tự tab (mục 3.4). | Mẫu phổ biến | [H47] |
| Mở màn hình | Nếu cấu hình tùy biến giao diện đánh dấu một control là focus mặc định thì focus control đó và bôi đen nội dung. Màn hình phải chủ động gọi bước này. | Nền tảng, tùy chọn | [H23] |
| Sau xóa | Focus dòng kế tiếp trên lưới. | Quy ước của dự án | [H78] |

### 3.8 Phím tắt

Có ba cơ chế độc lập.

**(a) Phím tắt của module trên màn hình cửa sổ.** Mỗi màn hình tự khai báo tổ hợp phím cho các nút của mình. Ví dụ: `Ctrl+N` thêm, `Ctrl+S` sửa, `Ctrl+R` làm lại, `Ctrl+F` tìm [H70]. Nhãn nút thường ghi kèm tổ hợp phím.

**(b) Phím tắt của module trên màn hình tab.** Module khai báo danh sách (tên hành động, tổ hợp phím, tên hàm xử lý) [H80]. Shell giữ thanh phím tắt của module đang chọn. Khi người dùng nhấn tổ hợp phím, shell tìm hành động có tổ hợp đó rồi gọi **hàm cùng tên** trên màn hình tab hiện tại [H81]. Hàm xử lý của thao tác ghi hoặc thực hiện kiểm tra nút tương ứng còn bật hay không trước khi chạy [H71]. Hàm tìm kiếm thì không kiểm tra [H79].

**(c) Phím hệ thống do lớp nền xử lý**:

| Phím | Màn hình cửa sổ | Màn hình tab (shell) | Nguồn |
|------|-----------------|----------------------|-------|
| `Esc` | Đóng cửa sổ ngay, không hỏi | Hỏi xác nhận rồi đóng tab đang chọn | [H82][H83] |
| `Space` | Bung thư viện nội dung (nếu bật) | Như cửa sổ | [H84][H83] |
| `Ctrl+Shift+R` | Xóa trạng thái control ghi nhớ của module | — | [H15] |
| `Shift+F11` | Mở hướng dẫn sử dụng của module | — | [H82] |
| `Ctrl+Shift+H` | Cấu hình ẩn control. Chỉ người có toàn quyền. | — | [H82] |
| `Ctrl+Shift+S` | Cấu hình tùy biến nút. Chỉ người có toàn quyền. | — | [H82] |
| `Ctrl+Shift+C` | Mở cấu hình người dùng và cấu hình hệ thống, lọc theo module | — | [H82] |
| `Ctrl+Shift+G` | Mở trang tra cứu module trên trình duyệt | — | [H82] |
| `Shift+F2` / `Shift+F3` | Bật / tắt lệnh giọng nói | — | [H82] |
| `Ctrl+F2`, `Ctrl+Shift+1` | Mở hỗ trợ từ xa | — | [H82] |

**Bung thư viện nội dung (Space)** [H84]:
1. Chỉ chạy khi cấu hình người dùng `CONFIG_KEY__HIS_IS_USE_SHORTCUT_REPLACE_KEY` bằng `1` hoặc `2`.
2. Lấy "từ" ngay trước con trỏ: phần chữ sau khoảng trắng hoặc xuống dòng gần nhất.
3. Tìm mẫu có mã gõ tắt bằng từ đó trong cache:
   - Chế độ `1`: lấy mẫu do chính người dùng tạo, mẫu công khai toàn viện, mẫu công khai trong khoa của người dùng, và mẫu chia sẻ cho tài khoản (chỉ khi tài khoản nhân viên đang hoạt động).
   - Chế độ `2`: chỉ lấy mẫu do chính người dùng tạo.
   - Module xử lý dịch vụ cận lâm sàng có nhánh riêng nhưng áp cùng hai chế độ trên.
4. Có mẫu thì thay từ đó bằng nội dung mẫu đầu tiên, đặt con trỏ ngay sau phần vừa chèn và **không** chèn dấu cách. Không có mẫu thì Space hoạt động bình thường.

**Đổi phím tắt theo cấu hình** [H22]: cấu hình tùy biến nút có thể ghi "phím hiện tại → phím mới" cho một module. Chỉ áp dụng cho các thanh phím tắt mà màn hình đã đăng ký với lớp nền.

### 3.9 Phân trang lưới dữ liệu

Loại: **Nền tảng** cho thanh phân trang, **Mẫu phổ biến** cho cách nạp [H90][H91].

1. Lần nạp đầu, màn hình lấy kích thước trang theo thứ tự: kích thước đang chọn trên thanh phân trang, nếu chưa có thì lấy cấu hình người dùng `CONFIG_KEY__NUM_PAGESIZE` [H92]. Màn hình gọi backend với vị trí bắt đầu 0.
2. Backend trả dữ liệu của trang và tổng số bản ghi. Màn hình khởi tạo thanh phân trang với tổng số bản ghi và số dòng trang hiện tại.
3. Thanh phân trang tính số trang bằng `ceil(tổng / kích thước trang)`, đặt trang hiện tại là 1. Nhãn hiển thị dạng `từ - đến/tổng`. Không có dữ liệu thì hiển thị `0 - 0/0` [H93].
4. Các nút Trang đầu, Trước, Sau, Cuối, Làm mới và ô nhập số trang (Enter để đi tới) đều gọi lại hàm nạp của màn hình với vị trí bắt đầu mới [H94].
5. Đổi kích thước trang thì nạp lại rồi khởi tạo lại thanh phân trang về trang 1 [H95].
6. Chỉ có 0 hoặc 1 trang thì tắt cả bốn nút điều hướng [H93].

Các kích thước trang chọn được: 10, 20, 50, 100, 500, 1000, 2000 [H96]. Thanh phân trang có nút in nội dung lưới, chỉ bật khi được gắn với một lưới [H90].

### 3.10 Tùy biến giao diện theo cấu hình

Loại: **Nền tảng**. Quản trị viên khai báo trên backend, client áp dụng khi mở màn hình. Mỗi tùy biến khớp control theo **định danh module + đường dẫn control** [H20][H21][H22][H23].

| Tùy biến | Hiệu ứng | Khi nào áp dụng |
|----------|----------|-----------------|
| Ẩn control | Control, nhóm bố cục hoặc trang tab khớp đường dẫn bị ẩn | Tự động khi mở |
| Đổi nhãn nút, ô đánh dấu, trang tab | Thay chữ hiển thị (và chú thích khi rê chuột của nút) | Tự động khi mở |
| Đổi phím tắt | Như mục 3.8 | Tự động khi mở |
| Focus mặc định | Như mục 3.7 | Khi màn hình chủ động gọi |
| Khôi phục bố cục lưới | Nạp lại độ rộng, vị trí cột và thứ tự sắp xếp mà người dùng đã chỉnh trên máy này | Tự động, chỉ với module có trong danh sách cấu hình toàn viện `HIS.Desktop.ApplyRestoreLayout.ModuleLinks` [H24] |

Khi bật khôi phục bố cục, mỗi lần người dùng đổi độ rộng cột, đổi vị trí cột hoặc sắp xếp xong, bố cục được lưu ngay vào tệp cục bộ theo module và tên lưới [H25].

### 3.11 Đóng màn hình

- Cấu hình người dùng có thể biến thao tác đóng thành **thu nhỏ và ẩn khỏi thanh tác vụ**. Điều kiện: `HIS.Desktop.FormClosingOption = 1` và định danh module nằm trong `HIS.Desktop.FormClosingOption.ModuleLinkApply` [H3].
- Ngược lại, lớp nền dọn dẹp theo thứ tự: hủy bộ hẹn giờ của module, gọi hàm dọn dữ liệu riêng của module, giải phóng control, ghi log `CloseModule` [H4]. Chi tiết vòng đời: [03-plugin-lifecycle.md](03-plugin-lifecycle.md).

### 3.12 Thành phần UI dùng chung

Các khối giao diện tái sử dụng được nhúng vào nhiều module. Danh mục ở mức chức năng, không liệt kê API [H100]:

| Nhóm | Chức năng tiêu biểu |
|------|---------------------|
| Chẩn đoán | Chẩn đoán chính, chẩn đoán phụ (luôn đi cặp), bệnh/nghỉ ốm, nguyên nhân tử vong |
| Thuốc, vật tư, kho | Lưới thuốc/vật tư xuất nhập, tồn kho theo loại và theo lô, chọn kho, tương tác hoạt chất, thuốc/vật tư theo thầu |
| Dịch vụ | Cây dịch vụ thanh toán, chọn dịch vụ, cây dịch vụ phân cấp, nhóm và loại dịch vụ |
| Bệnh nhân | Chọn bệnh nhân, nhập thông tin hành chính, địa chỉ tỉnh/huyện/xã, người nhà, nơi làm việc, đối tượng, quốc gia |
| Phòng, khoa, giường | Chọn khoa, chọn phòng (thực hiện, thu ngân, lấy mẫu), giường |
| Điều trị | Ra viện, kết thúc khám, chuyển viện, tử vong, thông tin điều trị, hướng dẫn điều trị tiếp |
| Xét nghiệm | Chỉ số, loại mẫu, máy |
| Ngày giờ | Chọn ngày/giờ |
| Tài chính, in | Sổ thu chi, chọn mẫu in |
| Bệnh án điện tử, phân quyền | Luồng bệnh án, ký bệnh án, người dùng |
| Tiện ích | Ảnh đính kèm, phân trang |

Mỗi thành phần có cùng một bộ thao tác [H101]: khởi tạo với gói tham số đầu vào, lấy giá trị, đặt giá trị, nạp lại, focus, chỉ đọc, kiểm tra hợp lệ, xóa lỗi. Màn hình nhận sự kiện từ thành phần qua callback truyền trong gói khởi tạo.

## 4. Contract dữ liệu / giao diện

### 4.1 Bản ghi trạng thái control [H17][H18]

| Trường | Kiểu | Ý nghĩa |
|--------|------|---------|
| `MODULE_LINK` | chuỗi | Định danh module |
| `KEY` | chuỗi | Tên control trên màn hình |
| `VALUE` | chuỗi | Giá trị. Định dạng do màn hình tự chọn: `"1"`/`""` cho ô đánh dấu theo quy ước [H55], hoặc một chuỗi JSON (ví dụ cài đặt ký số) [H51] |

Kho bền vững là một bảng tên `CTS_CONTROL_STATE` với đúng ba cột trên [H17]. Khóa logic là (`MODULE_LINK`, `KEY`). Khóa không chứa tên đăng nhập, nên mọi người dùng trên cùng máy trạm dùng chung trạng thái [H11].

Các thao tác của kho [H10]:

| Thao tác | Đầu vào | Kết quả |
|----------|---------|---------|
| Đọc bền vững | định danh module | danh sách bản ghi của module, hoặc rỗng |
| Ghi bền vững | danh sách đầy đủ của **một** module (lấy theo bản ghi đầu) | đúng/sai; thêm, sửa, xóa theo khóa |
| Xóa bền vững | định danh module | xóa mọi bản ghi của module |
| Đọc / ghi / xóa theo phiên | như trên | cùng ngữ nghĩa, lưu trong bộ nhớ |

### 4.2 Tham số phân trang [H91][H97]

Đi trong tham số chung `CommonParam` (xem [04-backend-communication.md](04-backend-communication.md)):

| Trường | Chiều gửi lên backend | Chiều backend trả về / khởi tạo thanh phân trang |
|--------|-----------------------|---------------------------------------------------|
| `Start` | Vị trí bản ghi bắt đầu, tính từ 0 | — |
| `Limit` | Kích thước trang | Số dòng của trang hiện tại |
| `Count` | Không gửi. Thanh phân trang truyền tổng đã biết vào hàm nạp, nhưng màn hình dựng tham số mới chỉ gồm `Start`, `Limit` [H98] | **Tổng số bản ghi** khớp bộ lọc |

Bộ lọc danh sách thường kèm `ORDER_FIELD` và `ORDER_DIRECTION`, ví dụ `MODIFY_TIME` / `DESC` [H35].

### 4.3 Cấu hình tùy biến giao diện

Định nghĩa thực thể nằm ngoài repo. Các trường dưới đây suy ra từ cách client dùng.

| Thực thể | Trường client dùng | Nguồn |
|----------|--------------------|-------|
| `SDA_HIDE_CONTROL` | `MODULE_LINK`, `APP_CODE`, `CONTROL_PATH` | [H20][H26] |
| `SDA_CUSTOMIZE_BUTTON` | `MODULE_LINK`, `APP_CODE`, `BUTTON_PATH`, `CAPTION`, `CURRENT_SHORTCUT`, `SHORTCUT` | [H22] |
| `SDA_CUSTOMIZE_UI` | `MODULE_LINK`, `CONTROL_PATH`, `IS_DEFAULT_FOCUS` (1 = focus mặc định) | [H23] |
| `HIS_TEXT_LIB` | `HOT_KEY`, `CONTENT`, `CREATOR`, `IS_PUBLIC`, `IS_PUBLIC_IN_DEPARTMENT`, `DEPARTMENT_ID`, `IS_PUBLIC_IN_ACCOUNT`, `PUBLIC_LOGINNAMES` | [H84] |

**Đường dẫn control**: tên control ngoài cùng, rồi lần lượt tên từng lớp chứa bên trong (nhóm bố cục, trang tab, mục bố cục, control), nối bằng `.` [H21]. Ví dụ dạng: `layoutRoot.groupInfo.itemCode.txtCode`. Đường dẫn phụ thuộc vào tên nội bộ của control, nên bản viết lại muốn dùng lại dữ liệu cấu hình cũ thì phải giữ tên hoặc có bảng ánh xạ.

### 4.4 Khóa cấu hình liên quan

| Khóa | Tầng | Ý nghĩa | Nguồn |
|------|------|---------|-------|
| `Inventec.Desktop.Common.Message.PendingTime` | Máy trạm | Khoảng trễ chỉ báo chờ (ms) | [H61] |
| `CONFIG_KEY__NUM_PAGESIZE` | Người dùng | Kích thước trang mặc định. Giá trị 0 chỉ được thay bằng 100 khi đọc qua giá trị đã nạp sẵn ở cấp ứng dụng; plugin đọc thẳng khóa thì không có giá trị dự phòng | [H92] |
| `CONFIG_KEY__HIS_IS_USE_SHORTCUT_REPLACE_KEY` | Người dùng | `1` / `2` bật bung thư viện nội dung | [H84] |
| `HIS.Desktop.FormClosingOption`, `HIS.Desktop.FormClosingOption.ModuleLinkApply` | Người dùng | Đóng thành thu nhỏ | [H3] |
| `HIS.Desktop.ApplyRestoreLayout.ModuleLinks` | Toàn viện | Danh sách module (phân tách `,` hoặc `;`) được khôi phục bố cục lưới | [H24] |

## 5. Quy tắc và bất biến

1. **Ghi trạng thái control luôn gửi danh sách đầy đủ của module.** Gửi một bản ghi lẻ sẽ xóa các khóa khác của module [H13].
2. **Cờ chặn ghi bật suốt lúc đọc trạng thái và phải được tắt sau đó, kể cả khi lỗi.** Nếu cờ còn bật, mọi thay đổi sau đó của người dùng không được ghi [H53][H56]. Plugin mẫu chưa tuân thủ nhánh lỗi [H57].
3. **Trạng thái control gắn với máy trạm, không gắn với người dùng** [H11]. Bản viết lại muốn đổi sang gắn theo người dùng thì phải coi đó là thay đổi hành vi.
4. **Độ dài tối đa tính theo byte UTF-8, không theo số ký tự.** Chữ tiếng Việt có dấu chiếm 2–3 byte, nên giới hạn ký tự thực tế thấp hơn số khai báo [H44].
5. **Ô chọn dạng số coi 0 là chưa chọn** [H42].
6. **Lỗi validation hiển thị tại control, ở mức cảnh báo, và được xóa khi chọn bản ghi khác** [H40][H48]. Xóa khi làm mới là quy ước của dự án [H58].
7. **Chỉ báo chờ có khoảng trễ và không đếm lồng nhau.** Mọi nhánh thoát phải gọi kết thúc chờ trước khi hiện thông báo [H60][H46].
8. **Thời gian audit hiển thị `dd/MM/yyyy HH:mm:ss`. Giá trị không đủ 14 chữ số thì để trống** [H31].
9. **Bốn cột audit nằm cuối lưới theo thứ tự cố định** (quy ước của dự án) [H54].
10. **Phím tắt của thao tác ghi hoặc thực hiện không được vượt qua trạng thái tắt của nút** [H70][H71]. Phím tắt tìm kiếm hiện không kiểm tra [H79].
11. **`Esc` trên cửa sổ đóng ngay, trên tab thì hỏi xác nhận** [H82][H83].
12. **Các phím cấu hình ẩn control và tùy biến nút chỉ hoạt động với người có toàn quyền** [H82].
13. **Tùy biến giao diện áp dụng sau phần nạp của module.** Module không được giả định control đã bị ẩn hay đã đổi nhãn trong lúc đang nạp [H1].
14. **Phân trang chạy phía backend.** Client chỉ giữ một trang trong bộ nhớ [H91].

## 6. Hiện thực hiện tại (C#)

### 6.1 Bảng bằng chứng

| ID | Hành vi | Nguồn |
|----|---------|-------|
| H1 | Lớp nền khi nạp: chỉ chạy nếu có `ModuleLink`; tạo luồng ẩn control, tùy biến nút + khôi phục bố cục, cấu hình in, phông; ghi `LogAction` `OpenModule` | `HIS/HIS.Desktop.Utility/FormBase.cs:166`, `HIS/HIS.Desktop.Utility/FormBase.cs:172`, `HIS/HIS.Desktop.Utility/FormBase.cs:181`, `HIS/HIS.Desktop.Utility/FormBase.cs:510`, `HIS/HIS.Desktop.Utility/FormBase.cs:529`, `HIS/HIS.Desktop.Utility/UserControlBase.cs:226`, `HIS/HIS.Desktop.Utility/UserControlBase.cs:244` |
| H2 | Đổi phông theo `ChangeFontControl.ModuleLinksApplySpecialFont` | `HIS/HIS.Desktop.Utility/FormBase.cs:446` |
| H3 | Đóng thành thu nhỏ theo cấu hình | `HIS/HIS.Desktop.Utility/FormBase.cs:193`, `HIS/HIS.Desktop.Utility/FormBase.cs:201`, `HIS/HIS.Desktop.Utility/FormBase.cs:265` |
| H4 | Dọn dẹp khi đóng: timer, `ProcessDisposeModuleDataAfterClose`, dispose control, `CloseModule` | `HIS/HIS.Desktop.Utility/FormBase.cs:285`, `HIS/HIS.Desktop.Utility/FormBase.cs:339`, `HIS/HIS.Desktop.Utility/FormBase.cs:307`, `HIS/HIS.Desktop.Utility/UserControlBase.cs:177` |
| H10 | Các thao tác của `ControlStateWorker`: `GetData`, `SetData`, `ResetData`, `GetDataBySession`, `SetDataBySession`, `ResetDataBySession`; danh sách phiên là `static` | `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:30`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:53`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:74`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:195`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:249`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:267`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:364` |
| H11 | File SQLite `{StartupPath}\Integrate\ControlState\DB\CSDB.db`; khóa không có login | `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlState/DatabaseCSWorker.cs:41` |
| H12 | Đọc: lọc theo `MODULE_LINK` | `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:61` |
| H13 | Ghi: diff thêm/sửa/xóa theo `KEY`; khóa vắng mặt bị xóa | `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:96`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:103`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:160` |
| H14 | Danh sách rỗng bị từ chối | `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:79` |
| H15 | `Ctrl+Shift+R` → `ProcessResetControlState` → `ResetData` | `HIS/HIS.Desktop.Utility/FormBase.cs:827`, `HIS/HIS.Desktop.Utility/FormBase.cs:855`, `HIS/HIS.Desktop.Utility/FormBase.cs:862` |
| H16 | `ResetDataBySession` không gắn phím; `UserControlBase` không override `ProcessCmdKey` (kiểm bằng `grep -n 'ProcessCmdKey' HIS/HIS.Desktop.Utility/UserControlBase.cs`, không có kết quả) | `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:364` |
| H17 | Tên bảng và cột | `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlState/ControlStateCFG.cs:28` |
| H18 | `ControlStateRDO` | `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateRDO.cs:29` |
| H20 | Ẩn control: `ConfigHideControlWorker.GetByModule`, so `CONTROL_PATH` | `HIS/HIS.Desktop.Utility/HideControlInControlProcess.cs:45`, `HIS/HIS.Desktop.Utility/HideControlInControlProcess.cs:53` |
| H21 | Dựng đường dẫn control bằng `.` | `HIS/HIS.Desktop.Utility/HideControlInControlProcess.cs:95`, `HIS/HIS.Desktop.Utility/HideControlInControlProcess.cs:135`, `HIS/HIS.Desktop.Utility/HideControlInControlProcess.cs:204` |
| H22 | Tùy biến nút: `BUTTON_PATH`, `CAPTION`, tooltip; đổi phím `CURRENT_SHORTCUT` → `SHORTCUT` cho `barManagerRunning` (đăng ký qua `AddBarManager`) | `HIS/HIS.Desktop.Utility/CustomizaButtonAndRestoreLayoutInControlProcess.cs:70`, `HIS/HIS.Desktop.Utility/CustomizaButtonAndRestoreLayoutInControlProcess.cs:104`, `HIS/HIS.Desktop.Utility/CustomizaButtonAndRestoreLayoutInControlProcess.cs:159`, `HIS/HIS.Desktop.Utility/FormBase.cs:461`, `HIS/HIS.Desktop.Utility/FormBase.cs:547` |
| H23 | Focus mặc định `IS_DEFAULT_FOCUS == 1`; `ProcessCustomizeUI` là hàm protected, không gọi trong `OnLoad` | `HIS/HIS.Desktop.Utility/CustomizeUIProcess.cs:47`, `HIS/HIS.Desktop.Utility/CustomizeUIProcess.cs:70`, `HIS/HIS.Desktop.Utility/CustomizeUIProcess.cs:123`, `HIS/HIS.Desktop.Utility/FormBase.cs:565` |
| H24 | Khôi phục bố cục: khóa `HisConfig`, tự áp cho lưới/cây khi module trong danh sách | `HIS/HIS.Desktop.Utility/CustomizaButtonAndRestoreLayoutInControlProcess.cs:34`, `HIS/HIS.Desktop.Utility/CustomizaButtonAndRestoreLayoutInControlProcess.cs:47`, `HIS/HIS.Desktop.Utility/CustomizaButtonAndRestoreLayoutInControlProcess.cs:131` |
| H25 | Lưu XML khi đổi độ rộng/vị trí cột, sắp xếp; đường dẫn `{StartupPath}\ModuleDesign\{ModuleLink}\{tên}.xml` | `HIS/HIS.Desktop.Utility/RestoreLayoutProcess.cs:47`, `HIS/HIS.Desktop.Utility/RestoreLayoutProcess.cs:55`, `HIS/HIS.Desktop.Utility/RestoreLayoutProcess.cs:168` |
| H26 | `SDA_HIDE_CONTROL` gán `MODULE_LINK`, `APP_CODE` | `HIS/HIS.Desktop.Utility/FormBase.cs:688` |
| H30 | Cột audit trong plugin mẫu (VisibleIndex 23–26) | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.Designer.cs:1093`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.Designer.cs:1131`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1082` |
| H31 | `TimeNumberToTimeString` | `Common/Inventec.Common/Inventec.Common.DateTime/Convert.cs:77`, `Common/Inventec.Common/Inventec.Common.DateTime/Convert.cs:85` |
| H35 | Sắp `MODIFY_TIME DESC` | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:532` |
| H40 | Helper validation của lớp nền: `ErrorType.Warning`, `TruongDuLieuBatBuoc` | `HIS/HIS.Desktop.Utility/FormBase.cs:1111`, `HIS/HIS.Desktop.Utility/FormBase.cs:1118`, `HIS/HIS.Desktop.Utility/FormBase.cs:1152`, `HIS/HIS.Desktop.Utility/UserControlBase.cs:578` |
| H41 | Câu thông báo vi/en | `Common/Inventec.Desktop/Inventec.Desktop.Common.LibraryMessage/MessageViResource.resx:307`, `Common/Inventec.Desktop/Inventec.Desktop.Common.LibraryMessage/MessageEnResource.resx:307` |
| H42 | `ControlEditValidationRule`: theo loại control; `ComboBoxEdit` = 0 là rỗng; hàm tùy biến | `Common/Inventec.Desktop/Inventec.Desktop.Common.Controls.ValidationRule/ControlEditValidationRule.cs:34`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Controls.ValidationRule/ControlEditValidationRule.cs:69`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Controls.ValidationRule/ControlEditValidationRule.cs:90` |
| H43 | Delegate `IsValidControl`, `GetMessageErrorValidControl` | `Common/Inventec.Desktop/Inventec.Desktop.Common.Controls.ValidationRule/Delegate.cs:26` |
| H44 | `ControlMaxLengthValidationRule`: `Encoding.UTF8.GetByteCount` | `Common/Inventec.Desktop/Inventec.Desktop.Common.Controls.ValidationRule/ControlMaxLengthValidationRule.cs:45`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Controls.ValidationRule/ControlMaxLengthValidationRule.cs:51`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Controls.ValidationRule/ControlMaxLengthValidationRule.cs:53` |
| H45 | `LookupEditWithTextEditValidationRule` | `Common/Inventec.Desktop/Inventec.Desktop.Common.Controls.ValidationRule/LookupEditWithTextEditValidationRule.cs:38` |
| H46 | Luồng lưu mẫu: validate → `WaitingManager.Show` → API → `Hide` → `MessageManager.Show` → `SessionManager.ProcessTokenLost`; `Hide` trong catch | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:651`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:654`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:705`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:708`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:712`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:717` |
| H47 | `ValidationFailed` focus control có `TabIndex` nhỏ nhất | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1514`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1532` |
| H48 | Xóa lỗi khi đổi dòng: `ValidationProviderRemoveControlError` | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1195`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Controls/ControlWorker.cs:73` |
| H50 | Thứ tự nạp theo quy ước | `.claude/rules/ui_rules.md:770` |
| H51 | Thứ tự nạp thực tế của plugin mẫu; `InitControlState` đọc JSON | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:147`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:168`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:181` |
| H52 | Quy ước nạp ưu tiên, tab lười | `.claude/rules/ui_rules.md:159`, `.claude/rules/ui_rules.md:169` |
| H53 | Ghi trạng thái khi đổi: kiểm cờ, cập nhật/thêm, `SetData` cả danh sách | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:2413`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:2446`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:2462` |
| H54 | Quy ước 4 cột audit | `.claude/rules/ui_rules.md:47` |
| H55 | Quy ước giá trị `"1"`/`""`; đọc/ghi theo phiên | `.claude/rules/ui_rules.md:615`, `.claude/rules/ui_rules.md:758` |
| H56 | Quy ước tắt cờ trong catch | `.claude/rules/ui_rules.md:641`, `.claude/rules/ui_rules.md:681` |
| H57 | Plugin mẫu: catch của `InitControlState` không tắt cờ | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:188`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:190` |
| H60 | `WaitingManager`: trạng thái `static`, `Show` khởi luồng đếm | `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:34`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:43`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:81` |
| H61 | Khoảng trễ: mặc định 2000, App.config 1000 | `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:35`, `HIS/HIS.Desktop/App.config:114` |
| H62 | `Hide` → `CloseForm` → bộ canh sau `pendingTime * 2` | `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:193`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:207`, `Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:240` |
| H63 | Quy ước chỉ báo chờ | `.claude/rules/ui_rules.md:339` |
| H70 | Phím tắt `BarManager` của plugin mẫu, handler kiểm `Enabled` | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.Designer.cs:419`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.Designer.cs:445`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1572`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1591` |
| H71 | Handler phím tắt màn hình tab kiểm `Enabled` | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom___Shortcut.cs:57`, `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom___Shortcut.cs:61` |
| H72 | Dừng lưu nếu cả hai nút tắt | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:647` |
| H73 | Tắt nút sau thành công, bật lại khi lỗi | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__Button.cs:1443`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__Button.cs:1797` |
| H74 | Tắt nút sửa khi bản ghi bị khóa | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1192` |
| H58 | Quy ước xóa lỗi khi nhấn mới; `HisMachineForm.cs` chỉ gọi xóa lỗi ở một chỗ (`grep -n 'RemoveControlError' …` chỉ ra dòng 1195) | `.claude/rules/ui_rules.md:142` |
| H75 | Quy ước tắt nút ngay khi bấm | `.claude/rules/ui_rules.md:366` |
| H76 | Focus ô mã sau lưu | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:700`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:726` |
| H77 | Enter chuyển ô | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1545` |
| H78 | Quy ước focus sau xóa | `.claude/rules/ui_rules.md:349` |
| H79 | Phím tắt tìm kiếm không kiểm `Enabled` | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1597`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1599`, `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom___Shortcut.cs:45`, `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom___Shortcut.cs:49` |
| H80 | Khai báo `KeyboardAction` cho màn hình tab | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/KeyboardWorker.cs:29`, `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/KeyboardWorker.cs:41` |
| H81 | Shell tìm action theo phím, gọi hàm theo tên bằng reflection | `HIS/HIS.Desktop/Base/ToolStripBuilder.cs:160`, `HIS/HIS.Desktop/Base/ToolStripBuilder.cs:179`, `HIS/HIS.Desktop/Base/ToolStripBuilder.cs:201` |
| H82 | `FormBase.ProcessCmdKey`: Esc, Shift+F11, Ctrl+Shift+H/S/C/G (H, S kiểm `AcsAuthorizeSDO.IsFull`), Shift+F2/F3, Space, Ctrl+F2, Ctrl+Shift+1 | `HIS/HIS.Desktop.Utility/FormBase.cs:652`, `HIS/HIS.Desktop.Utility/FormBase.cs:656`, `HIS/HIS.Desktop.Utility/FormBase.cs:661`, `HIS/HIS.Desktop.Utility/FormBase.cs:669`, `HIS/HIS.Desktop.Utility/FormBase.cs:672`, `HIS/HIS.Desktop.Utility/FormBase.cs:706`, `HIS/HIS.Desktop.Utility/FormBase.cs:744`, `HIS/HIS.Desktop.Utility/FormBase.cs:784`, `HIS/HIS.Desktop.Utility/FormBase.cs:813`, `HIS/HIS.Desktop.Utility/FormBase.cs:821`, `HIS/HIS.Desktop.Utility/FormBase.cs:832`, `HIS/HIS.Desktop.Utility/FormBase.cs:839` |
| H83 | Shell: Esc hỏi xác nhận rồi đóng tab; Space bung nội dung | `HIS/HIS.Desktop/Modules/Main/frmMain.cs:500`, `HIS/HIS.Desktop/Modules/Main/frmMain.cs:508` |
| H84 | `ShortcutReplace`: khóa cấu hình, chế độ 1/2, lọc mẫu, lấy từ trước con trỏ, nhánh `ServiceExecute` | `HIS/HIS.Desktop.Utility/ShortcutReplace.cs:40`, `HIS/HIS.Desktop.Utility/ShortcutReplace.cs:51`, `HIS/HIS.Desktop.Utility/ShortcutReplace.cs:89`, `HIS/HIS.Desktop.Utility/ShortcutReplace.cs:141`, `HIS/HIS.Desktop.Utility/ShortcutReplace.cs:257`, `HIS/HIS.Desktop.Utility/ShortcutReplace.cs:289`, `HIS/HIS.Desktop.Utility/ShortcutReplace.cs:297` |
| H90 | `UcPaging.Init` có lưới → bật nút in | `Common/Inventec.UC/Inventec.UC.Pagging/UcPaging.cs:104`, `Common/Inventec.UC/Inventec.UC.Pagging/UcPaging.cs:109` |
| H91 | Mẫu nạp trang: `LoadPaging(new CommonParam(0, numPageSize))` rồi `ucPaging.Init(LoadPaging, param, …)`, `Param.Count` là tổng | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:507`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:512`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:545` |
| H92 | Kích thước trang: lấy từ thanh phân trang hoặc cấu hình (plugin mẫu đọc thẳng `Get<int>`, không dự phòng); `ConfigApplications.NumPageSize` dự phòng 100; `FormBase` tự dự phòng | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:497`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:504`, `HIS/HIS.Desktop.Utility/FormBase.cs:754`, `HIS/HIS.Desktop.LocalStorage.ConfigApplication/ConfigApplicationWorker.cs:42`, `HIS/HIS.Desktop.LocalStorage.ConfigApplication/ConfigApplicationWorker.cs:98` |
| H93 | `PagingGrid.Innitial`: tính số trang, nhãn, tắt nút | `Common/Inventec.UC/Inventec.UC.Pagging/PagingGrid.cs:284`, `Common/Inventec.UC/Inventec.UC.Pagging/PagingGrid.cs:296`, `Common/Inventec.UC/Inventec.UC.Pagging/PagingGrid.cs:309`, `Common/Inventec.UC/Inventec.UC.Pagging/PagingGrid.cs:163`, `Common/Inventec.UC/Inventec.UC.Pagging/PagingGrid.cs:168` |
| H94 | Nút điều hướng gọi `LoadData(GetParamPaging())` | `Common/Inventec.UC/Inventec.UC.Pagging/UcPaging.cs:492`, `Common/Inventec.UC/Inventec.UC.Pagging/UcPaging.cs:544`, `Common/Inventec.UC/Inventec.UC.Pagging/UcPaging.cs:623` |
| H95 | Đổi kích thước trang | `Common/Inventec.UC/Inventec.UC.Pagging/UcPaging.cs:556` |
| H96 | Danh sách kích thước trang | `Common/Inventec.UC/Inventec.UC.Pagging/UcPaging.cs:234` |
| H98 | Hàm nạp dựng `new CommonParam(startPage, limit)` để gọi API | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:526`, `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:528` |
| H97 | `GetParamPaging`: `Count = MaxRec`, `Start = RecNo`, `Limit = pageSize` | `Common/Inventec.UC/Inventec.UC.Pagging/UcPaging.cs:575`, `Common/Inventec.UC/Inventec.UC.Pagging/UcPaging.cs:582` |
| H100 | Danh mục nhóm UC (quy ước của dự án, tên thư mục đã kiểm bằng `ls UC/`) | `.claude/rules/uc_guide.md:37`, `.claude/rules/uc_guide.md:255` |
| H101 | API chung của UC, ví dụ `IcdProcessor` | `UC/HIS.UC.Icd/IcdProcessor.cs:55`, `UC/HIS.UC.Icd/IcdProcessor.cs:97`, `UC/HIS.UC.Icd/IcdProcessor.cs:164` |

### 6.2 Ánh xạ thuật ngữ trung lập sang code

| Thuật ngữ trong đặc tả | Code hiện tại |
|------------------------|---------------|
| Lớp nền màn hình cửa sổ / tab | `HIS.Desktop.Utility.FormBase` / `HIS.Desktop.Utility.UserControlBase` |
| Kho trạng thái control | `HIS.Desktop.Library.CacheClient.ControlStateWorker` + `ControlStateRDO` |
| Cờ chặn ghi | Trường `isNotLoadWhileChangeControlStateInFirst` trong từng plugin |
| Lưới dữ liệu | DevExpress `GridControl`/`GridView`, `TreeList` |
| Nhóm bố cục, mục bố cục | `LayoutControlGroup`, `LayoutControlItem`, `TabbedControlGroup` |
| Ô nhập, ô chọn, ô ngày, ô số | `TextEdit`/`MemoEdit`, `LookUpEdit`/`GridLookUpEdit`/`ComboBoxEdit`, `DateEdit`, `SpinEdit` |
| Hiển thị lỗi tại control | `DXValidationProvider` + `DXErrorProvider`, `ErrorType.Warning` |
| Chỉ báo chờ | `Inventec.Desktop.Common.Message.WaitingManager` (DevExpress `SplashScreenManager`, `frmWaitForm`) |
| Thanh phím tắt cửa sổ | DevExpress `BarManager` + `BarButtonItem.ItemShortcut` |
| Phím tắt màn hình tab | Thuộc tính `[KeyboardAction]` trên lớp `KeyboardWorker` (`[ExtensionOf(typeof(DesktopToolExtensionPoint))]`) |
| Thanh phân trang | `Inventec.UC.Paging.UcPaging` + `PagingGrid` |
| Thành phần UI dùng chung | `UC/HIS.UC.*`, mỗi cái có `*Processor` với `Run(InitADO)` |

### 6.3 Lệnh đếm lại (ảnh chụp tại thời điểm viết)

```bash
# Số file plugin dùng kho trạng thái control (lúc viết: 223)
grep -rl --include='*.cs' 'ControlStateWorker' HIS/Plugins | wc -l
# Số file dùng phạm vi theo phiên, trừ thư viện (lúc viết: 7)
grep -rl --include='*.cs' 'SetDataBySession\|GetDataBySession' HIS/Plugins | grep -v CacheClient | wc -l
# Số KeyboardWorker khai báo phím tắt tab (lúc viết: 278)
grep -rln --include='KeyboardWorker.cs' 'KeyboardAction' HIS/Plugins | wc -l
# Số plugin bật khôi phục bố cục thủ công / gọi focus mặc định / đăng ký thanh phím tắt (lúc viết: 22 / 4 / 17)
grep -rl --include='*.cs' 'InitRestoreLayoutGridViewFromXml' HIS/Plugins | wc -l
grep -rl --include='*.cs' 'ProcessCustomizeUI()' HIS/Plugins | wc -l
grep -rl --include='*.cs' 'AddBarManager(' HIS/Plugins | wc -l
```

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

- **Luồng phụ + Invoke cho tùy biến**: lớp nền tạo `Thread` rồi `Invoke` về luồng UI. Kết quả là tùy biến chạy sau sự kiện `Load` với thứ tự không xác định (`HIS/HIS.Desktop.Utility/FormBase.cs:508`, `HIS/HIS.Desktop.Utility/FormBase.cs:605`). Bản viết lại nên chạy tùy biến ở một bước "sau nạp" xác định.
- **Cấu hình loại in tự sinh nút đang tắt**: thân `CreateThreadInitPrintTypeCfg` bị comment (`HIS/HIS.Desktop.Utility/FormBase.cs:583`). Không cần chuyển hành vi này.
- **Đường dẫn control phụ thuộc cây control của DevExpress** (`LayoutControl` → `LayoutControlGroup` → `LayoutControlItem` → `Control`). Dữ liệu `SDA_HIDE_CONTROL`, `SDA_CUSTOMIZE_BUTTON`, `SDA_CUSTOMIZE_UI` đang lưu theo cấu trúc này. Nền tảng mới cần một lớp ánh xạ đường dẫn cũ sang control mới, nếu không cấu hình hiện có của bệnh viện sẽ mất tác dụng.
- **Phím tắt tab gọi hàm bằng reflection theo tên** (`HIS/HIS.Desktop/Base/ToolStripBuilder.cs:201`). Nên thay bằng bảng lệnh đăng ký tường minh.
- **Trạng thái control lưu SQLite cục bộ** và câu lệnh SQL ghép chuỗi trực tiếp, không tham số hóa (`HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:141`, `HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:165`). Khi chuyển đổi nên dùng truy vấn tham số. Nếu cần chuyển dữ liệu cũ thì đọc file `CSDB.db`, bảng `CTS_CONTROL_STATE`.
- **Bố cục lưới lưu bằng `SaveLayoutToXml` của DevExpress** (`HIS/HIS.Desktop.Utility/RestoreLayoutProcess.cs:141`). Định dạng XML này không dùng lại được ở nền tảng khác. Người dùng sẽ mất bố cục đã chỉnh, trừ khi viết bộ chuyển đổi.
- **Bung thư viện nội dung thay mọi lần xuất hiện của từ khóa trong ô** (`String.Replace`, `HIS/HIS.Desktop.Utility/ShortcutReplace.cs:297`), không chỉ từ ngay trước con trỏ. Bản viết lại nên chỉ thay đúng vị trí trước con trỏ; nếu cần tương thích tuyệt đối thì giữ hành vi cũ. Ô soạn thảo định dạng (RichEdit DevExpress, `RadRichTextEditor` của Telerik) có nhánh riêng chèn HTML (`HIS/HIS.Desktop.Utility/ShortcutReplace.cs:309`, `HIS/HIS.Desktop.Utility/ShortcutReplace.cs:322`).
- **Chỉ báo chờ dùng `SplashScreenManager` của DevExpress**, trạng thái `static` (`Common/Inventec.Desktop/Inventec.Desktop.Common.Message/WaitingManager.cs:41`). Bản viết lại nên đổi sang một bộ đếm tham chiếu để thao tác lồng nhau không tắt chỉ báo của nhau.
- **Các lệnh gọi API trong plugin mẫu chạy đồng bộ trên luồng UI** (`HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:680`). Nếu nền tảng mới gọi bất đồng bộ thì việc chặn bấm đúp không còn được luồng UI "miễn phí" che đi, và phải tắt nút một cách tường minh (xem mục 8).
- **Tiêu chuẩn độ phân giải 1366×768** chỉ là quy ước của dự án (`.claude/rules/ui_rules.md:36`), không có code kiểm.

## 8. Câu hỏi mở / suy luận chưa xác minh

1. **Thứ tự nạp màn hình**: quy ước của dự án đặt đọc trạng thái control **sau** giá trị mặc định (`.claude/rules/ui_rules.md:770`). Plugin mẫu HisMachine lại đọc **trước** và gán chuỗi ngôn ngữ sau khi nạp lưới (`HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:147`). Chưa rõ thứ tự nào đúng với đa số 223 file đang dùng kho trạng thái. Cần lấy mẫu thêm vài plugin lớn để chốt.
2. **Hợp đồng "gửi đủ danh sách"**: chưa kiểm hết 223 file xem có nơi nào gửi một bản ghi lẻ (làm mất các khóa khác) hay không. [Suy luận] Có thể có vài plugin vô tình xóa trạng thái của nhau theo cách này.
3. [Suy luận] Giá trị JSON có dấu nháy đơn (`'`) sẽ làm câu SQL ghép chuỗi lỗi, khiến trạng thái không được lưu (`HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:141`). Chưa tái hiện.
4. **Màn hình tab không có phím xóa trạng thái control**: `UserControlBase` không xử lý `Ctrl+Shift+R`. Không rõ đây là chủ ý hay thiếu sót.
5. **Quy ước đọc theo phiên** ghi `GetDataBySession()` không tham số (`.claude/rules/ui_rules.md:758`), nhưng code bắt buộc truyền định danh module (`HIS/Plugins/HIS.Desktop.Library.CacheClient/ControlStateWorker.cs:249`). Tài liệu quy ước cần sửa.
6. **Đổi kích thước trang**: thanh phân trang nạp lại với vị trí bắt đầu của trang hiện tại rồi mới đặt nhãn về trang 1 (`Common/Inventec.UC/Inventec.UC.Pagging/UcPaging.cs:562`, `Common/Inventec.UC/Inventec.UC.Pagging/UcPaging.cs:566`). [Suy luận] Nếu đang ở trang khác 1, dữ liệu hiển thị và số trang có thể lệch nhau. Cần thử trên ứng dụng.
7. [Suy luận] **Chống bấm đúp hiện nay dựa vào việc gọi API đồng bộ chặn luồng UI**, cộng với việc tắt nút ở một số màn hình. Chưa có bằng chứng về hành vi khi người dùng bấm nhanh hai lần trước khi luồng UI bị chặn.
8. **Danh mục thành phần UI dùng chung** lấy từ `.claude/rules/uc_guide.md`. File này ghi 134 UC, còn `ls UC | wc -l` hiện cho 138 mục (137 thư mục và 1 file solution). Chưa đối chiếu từng thư mục.
9. **Cờ chặn ghi kẹt ở trạng thái bật**: plugin mẫu không tắt cờ khi đọc trạng thái lỗi (`HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:188`). [Suy luận] Trong phiên đó, ô ký số của màn hình sẽ không lưu thay đổi. Chưa kiểm các plugin khác.
10. **Tab lười nạp, nạp ưu tiên dữ liệu cache, tắt nút ngay khi bấm, focus sau xóa, cột audit chỉ đọc** chỉ có trong quy ước của dự án. Chưa kiểm mức độ tuân thủ thực tế.
