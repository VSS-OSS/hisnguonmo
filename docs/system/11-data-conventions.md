# Quy ước dữ liệu và thực thể lõi

> Phạm vi: quy ước dữ liệu dùng chung giữa client và backend, thực thể nghiệp vụ lõi và quan hệ · Nguồn chính: `Common/Inventec.Common/Inventec.Common.DateTime/`, cách các module dùng thực thể `HIS_*`/`V_HIS_*` và hằng `IMSys.DbConfig` · Mức xác minh: Một phần

## 1. Mục đích và phạm vi

File này đặc tả những quy ước mà mọi module đều ngầm tuân theo khi đọc và ghi dữ liệu:

- các trường chung có trên bản ghi (khóa, cờ trạng thái, trường audit);
- vòng đời một bản ghi danh mục: tạo, khóa, mở khóa, xóa;
- kiểu thời gian số `yyyyMMddHHmmss` và các phép tính trên nó (khoảng cách, tuổi);
- quy ước cờ đúng/sai, quy ước dùng hằng thay cho số;
- mã BHYT của khoa, cơ sở, dịch vụ;
- thực thể nghiệp vụ lõi và quan hệ giữa chúng.

Không thuộc phạm vi:

- phân trang, tham số request, mã lỗi: xem [04-backend-communication.md](04-backend-communication.md);
- cache danh mục và việc làm mới cache sau khi sửa: xem [06-data-cache.md](06-data-cache.md);
- cách hiển thị bốn cột audit trên lưới: xem [10-ui-conventions.md](10-ui-conventions.md);
- định dạng XML gửi cơ quan BHYT: xem [12-integrations.md](12-integrations.md).

Giới hạn bằng chứng: định nghĩa thực thể và giá trị số của hằng nằm ở repo `lib/`, không có trong workspace. Mọi tên trường, kiểu và quan hệ dưới đây được suy ra từ cách code client truy cập chúng (xem mục 8).

## 2. Khái niệm

Thuật ngữ nghiệp vụ (Bệnh nhân, Điều trị, Yêu cầu dịch vụ, Dịch vụ thực hiện, Phiếu xuất, Phiếu nhập, Khoa, Phòng, Giường, Giao dịch) dùng đúng định nghĩa ở [00-index.md mục 5.2](00-index.md#52-thuật-ngữ-nghiệp-vụ). Thuật ngữ kỹ thuật (Thực thể backend, ADO, Cache danh mục) ở [mục 5.1](00-index.md#51-thuật-ngữ-kỹ-thuật).

Khái niệm riêng của file này:

| Khái niệm | Ý nghĩa |
|-----------|---------|
| Thời gian số | Một mốc thời gian biểu diễn bằng số nguyên 14 chữ số `yyyyMMddHHmmss`, ví dụ `20261028143000` |
| Ngày số | Thời gian số có phần giờ là `000000`, dùng cho trường chỉ mang ngày |
| Cờ | Trường số nhỏ mang nghĩa đúng/sai. Đúng khi bằng `1` |
| Hằng nghiệp vụ | Tên ký hiệu cho một giá trị ID cố định của bảng loại/trạng thái, ví dụ `HIS_SERVICE_TYPE.ID__THUOC` |
| Trường sao chép `TDL_*` | Trường trên bản ghi con mang sẵn giá trị của bản ghi cha (mã, tên, ID), để không phải tra cứu lại |
| Trường tính `VIR_*` | Trường đọc được trên bản ghi nhưng client không bao giờ ghi, ví dụ `VIR_TOTAL_PRICE` [Suy luận] |
| Khóa / mở khóa | Chuyển `IS_ACTIVE` giữa hai trạng thái. Bản ghi bị khóa vẫn tồn tại nhưng không được chọn mới |
| Xóa mềm | Bản ghi được đánh dấu `IS_DELETE = 1` thay vì bị loại khỏi kho dữ liệu |

## 3. Đặc tả hành vi

Mã `[Dn]` trong section 3–5 trỏ tới bảng bằng chứng ở mục 6.1.

### 3.1 Vòng đời một bản ghi danh mục

```mermaid
stateDiagram-v2
    state "Đang hoạt động" as ACTIVE
    state "Bị khóa" as LOCKED
    state "Đã xóa" as DELETED
    [*] --> ACTIVE: Tạo mới, gửi IS_ACTIVE bằng 1
    ACTIVE --> LOCKED: ChangeLock theo ID, IS_ACTIVE thành 0
    LOCKED --> ACTIVE: ChangeLock theo ID, IS_ACTIVE thành 1
    ACTIVE --> DELETED: Delete theo ID, IS_DELETE thành 1
    DELETED --> [*]
```

| Bước | Input client gửi | Output | Xử lý phía client | Bằng chứng |
|------|------------------|--------|-------------------|------------|
| Tạo | Bản ghi đầy đủ, `IS_ACTIVE` = `COMMON.IS_ACTIVE__TRUE` | Bản ghi đã tạo, hoặc rỗng nếu lỗi | Rỗng thì báo lỗi; có dữ liệu thì tải lại danh sách | [D1] |
| Khóa | Chỉ `ID` | Bản ghi sau thay đổi | Cùng một endpoint, cùng body `ID` cho cả khóa và mở khóa. Trạng thái đích do backend quyết định (đảo trạng thái) [Suy luận] | [D2] |
| Mở khóa | Chỉ `ID` | Bản ghi sau thay đổi | Như khóa | [D2] |
| Xóa | Chỉ `ID` | Đúng/sai | Client không tự gán `IS_DELETE`. Thành công thì tải lại danh sách và làm mới cache | [D3] |
| Sau mọi thay đổi | — | — | Làm mới cache danh mục của loại bản ghi đó (xem [06-data-cache.md](06-data-cache.md)) | [D4] |

Điều kiện thao tác trên giao diện, theo trạng thái bản ghi [D5]:

- Chỉ bản ghi đang hoạt động mới được sửa và được xóa.
- Nút khóa/mở khóa hiển thị theo `IS_ACTIVE` hiện tại.

Việc backend xóa mềm hay xóa hẳn không quan sát được từ client. Client chỉ thấy bằng chứng gián tiếp ở mục 3.2. Khẳng định "không bao giờ xóa vật lý" lấy từ quy ước dự án, chưa có code chứng minh [Suy luận].

### 3.2 Đọc danh sách có cờ trạng thái

| Tình huống | Hành vi | Bằng chứng |
|------------|---------|------------|
| Lọc theo khóa | Tham số `IS_ACTIVE` để trống: lấy tất cả. Bằng `1`: chỉ bản ghi đang hoạt động. Bằng `0`: chỉ bản ghi bị khóa | [D6] |
| Thứ tự mặc định của danh sách quản trị | `ORDER_FIELD = "MODIFY_TIME"`, `ORDER_DIRECTION = "DESC"`: bản ghi sửa gần nhất lên đầu | [D7] |
| Chọn danh mục để nhập liệu | Chỉ lấy bản ghi có `IS_ACTIVE = 1` (thường lọc thêm theo chi nhánh, loại phòng…) | [D8] |
| Danh sách có thể chứa bản ghi đã xóa | Một số danh sách con (ví dụ yêu cầu dịch vụ của một hồ sơ điều trị) trả về cả bản ghi `IS_DELETE = 1`. Client tự lọc `IS_DELETE != 1` trước khi dùng | [D9] |
| Hiển thị bản ghi đã hủy | Văn bản bệnh án điện tử đã hủy vẫn được trả về và hiển thị trạng thái "Xóa". Thời điểm hủy lấy từ `MODIFY_TIME` vì không có trường thời gian hủy riêng | [D10] |

### 3.3 Chuyển đổi thời gian số

Mọi phép chuyển đổi đều **không ném lỗi**. Khi đầu vào sai, kết quả là giá trị "rỗng" theo bảng dưới.

| Phép | Input | Output | Khi đầu vào sai | Bằng chứng |
|------|-------|--------|-----------------|------------|
| Mốc thời gian → thời gian số | Ngày giờ | Số `yyyyMMddHHmmss` | Rỗng | [T1] |
| Thời gian số → mốc thời gian | Số | Ngày giờ, đọc theo định dạng cố định, không phụ thuộc ngôn ngữ máy | Số ≤ 0 hoặc sai định dạng: rỗng | [T2] |
| Hiện tại | — | Thời gian số theo giờ máy trạm | Rỗng | [T3] |
| Đầu ngày / cuối ngày | Thời gian số hoặc hiện tại | Giữ `yyyyMMdd`, phần giờ thay bằng `000000` hoặc `235959` | Rỗng | [T4] |
| Kiểm tra hợp lệ | Số hoặc chuỗi | Đúng nếu đọc được đủ 14 chữ số theo định dạng | Sai | [T5] |
| Cộng thời gian | Thời gian số, giá trị, đơn vị (ngày, giờ, phút, giây, mili giây) | Thời gian số mới | Rỗng | [T6] |
| Khoảng cách | Hai thời gian số, đơn vị | Số nguyên, phần lẻ bị cắt bỏ | `-1` | [T7] |

Định dạng hiển thị chuẩn:

| Hiển thị | Mẫu | Độ dài số tối thiểu | Bằng chứng |
|----------|-----|---------------------|------------|
| Ngày | `dd/MM/yyyy` | 8 | [T8] |
| Ngày giờ | `dd/MM/yyyy HH:mm:ss` | 14 | [T9] |
| Ngày giờ không giây | `dd/MM/yyyy HH:mm` | 14 | [T9] |
| Tháng | `MM/yyyy` | 8 | [T10] |
| Ngày dạng chữ | `Ngày dd tháng MM năm yyyy` | 14 | [T11] |
| Ngày dạng chữ khi không có giá trị | Chuỗi khung trống `Ngày     tháng     năm       ` để in viết tay | — | [T12] |

Trường chỉ mang ngày được dựng bằng cách lấy 8 chữ số đầu rồi nối `000000`. Bộ lọc khoảng thời gian dùng đầu ngày cho cận dưới [T13].

### 3.4 Tính tuổi

Có hai dạng kết quả.

**Tuổi số (năm):** số năm tròn giữa ngày sinh và mốc tính (mặc định là hôm nay), trừ đi 1 nếu chưa tới sinh nhật trong năm. Lỗi trả `-1` [T14].

**Tuổi dạng chữ** (dùng cho phiếu in), mốc tính mặc định là hiện tại [T15]:

```mermaid
flowchart TD
    A["Ngày sinh, mốc tính"] --> B{"Dưới 24 giờ?"}
    B -- "Có" --> H["N giờ tuổi"]
    B -- "Không" --> C{"Dưới 1 tháng?"}
    C -- "Có" --> D["N ngày tuổi"]
    C -- "Không" --> E{"Dưới 72 tháng?"}
    E -- "Có" --> M["N tháng tuổi"]
    E -- "Không" --> Y["N tuổi"]
```

- Nhãn "giờ tuổi", "ngày tuổi", "tháng tuổi", "tuổi" do bên gọi truyền vào. Để trống thì dùng nhãn tiếng Việt mặc định.
- Ở nhánh "N tuổi" có hai chế độ. Chế độ "tuổi hiện tại" lấy năm hiện tại trừ năm sinh, không xét sinh nhật. Chế độ còn lại trừ 1 nếu chưa tới sinh nhật tính theo mốc tính.
- Lỗi trả chuỗi rỗng.

Các biến thể hiện tại cho kết quả khác nhau ở biên. Xem mục 7.2 trước khi chọn một biến thể làm chuẩn.

## 4. Contract dữ liệu

### 4.1 Trường chung của bản ghi

Bộ trường dưới đây xuất hiện đầy đủ khi một module sao chép bản ghi danh mục sang mô hình phía client [D11]. Kiểu ghi theo cách client dùng, chưa đối chiếu được với định nghĩa gốc.

| Trường | Kiểu quan sát | Ý nghĩa | Ai ghi | Bằng chứng |
|--------|---------------|---------|--------|------------|
| `ID` | Số nguyên 64 bit | Khóa chính. Khóa ngoại cùng kiểu | Backend sinh [Suy luận] | [D11], [D12] |
| `<TÊN>_CODE` | Chuỗi | Mã nghiệp vụ người dùng nhìn thấy, ví dụ `BED_CODE`, `EXP_MEST_CODE` | Người dùng hoặc backend | [D13] |
| `<TÊN>_NAME` | Chuỗi | Tên hiển thị. Ô chọn danh mục hiển thị `_NAME`, giá trị chọn là `ID` | Người dùng | [D8] |
| `IS_ACTIVE` | Cờ, có thể rỗng | `1` đang hoạt động, `0` bị khóa | Client khi tạo; backend khi khóa/mở | [D1], [D6], [D14] |
| `IS_DELETE` | Cờ, có thể rỗng | `1` đã xóa mềm | Backend khi xóa [Suy luận]; một số module gán `0` khi tạo | [D9], [D16], [D26] |
| `CREATE_TIME` | Thời gian số, có thể rỗng | Lúc tạo | Backend [Suy luận] | [D14], [D15] |
| `CREATOR` | Chuỗi | Tên đăng nhập người tạo | Backend [Suy luận] | [D17] |
| `MODIFY_TIME` | Thời gian số, có thể rỗng | Lúc sửa cuối | Backend [Suy luận] | [D7], [D15] |
| `MODIFIER` | Chuỗi | Người sửa cuối, tên đăng nhập theo tương tự `CREATOR` [Suy luận] | Backend [Suy luận] | [D11] |
| `APP_CREATOR`, `APP_MODIFIER` | Chuỗi | Chưa rõ, client chỉ sao chép nguyên giá trị | — | [D11] |
| `GROUP_CODE` | Chuỗi | Mã nhóm của người dùng đăng nhập, client chỉ gán ở một chỗ | Client hoặc backend | [D11], [D18] |

Trường người thực hiện một sự kiện nghiệp vụ đi theo cặp `<SỰ_KIỆN>_LOGINNAME` (tên đăng nhập) và `<SỰ_KIỆN>_USERNAME` (họ tên), ví dụ `APPROVAL_*`, `EXP_*`, `CANCEL_*`, `REQUEST_*`. Thời điểm của sự kiện đó là `<SỰ_KIỆN>_TIME` [D19].

### 4.2 Cờ đúng/sai

| Quy ước | Chi tiết | Bằng chứng |
|---------|----------|------------|
| Đúng | Giá trị `1` | [D20] |
| Sai khi ghi | Không thống nhất: nhiều cờ ghi rỗng (ví dụ `IS_EXPEND`), một số module ghi `0` (ví dụ `IS_DELETE` khi tạo) | [D20], [D26] |
| Sai khi đọc | Rỗng và `0` đều là sai. Client so sánh `!= 1` hoặc `== null \|\| == 0` | [D21], [D22] |
| Ngoại lệ | `IS_ACTIVE` dùng `0` có nghĩa (bị khóa), khác với rỗng trong bộ lọc (lấy tất cả) | [D6] |
| Khác biệt theo backend | Bộ lọc văn bản bệnh án điện tử nhận `IS_DELETE` dạng đúng/sai, trong khi bản ghi trả về vẫn dùng `1` | [D10] |

### 4.3 Hằng nghiệp vụ

Giá trị của các bảng loại và trạng thái được tham chiếu bằng **tên ký hiệu** dạng `<BẢNG>.ID__<MÃ>`, không bằng số. Bảng dưới liệt kê các nhóm dùng nhiều nhất, xếp theo số lần xuất hiện (lệnh đếm ở mục 6.3). Nghĩa của mã được đoán từ tên viết tắt tiếng Việt [Suy luận]. **Giá trị số của mọi hằng chưa xác định được** (xem mục 8).

| Nhóm | Số lần dùng | Thành viên hay dùng | Nghĩa [Suy luận] |
|------|-------------|---------------------|------------------|
| `COMMON` (HIS) | 3506 | `IS_ACTIVE__TRUE`, `IS_ACTIVE__FALSE`, `IS_DELETE__TRUE` | Giá trị cờ chung |
| `HIS_SERVICE_TYPE` | 2443 | `ID__THUOC`, `ID__VT`, `ID__XN`, `ID__TT`, `ID__KH`, `ID__PT`, `ID__G`, `ID__CDHA` | Loại dịch vụ: thuốc, vật tư, xét nghiệm, thủ thuật, khám, phẫu thuật, giường, chẩn đoán hình ảnh |
| `HIS_SERVICE_REQ_TYPE` | 1468 | `ID__KH`, `ID__DONDT`, `ID__DONK`, `ID__XN`, `ID__DONTT`, `ID__DONM`, `ID__CDHA`, `ID__G` | Loại yêu cầu: khám, các loại đơn, xét nghiệm, chẩn đoán hình ảnh, giường |
| `HIS_EXP_MEST_STT` | 1173 | `ID__DRAFT`, `ID__REQUEST`, `ID__REJECT`, `ID__APPROVAL`, `ID__EXECUTE`, `ID__DONE`, `ID__EXPORT` | Trạng thái phiếu xuất |
| `HIS_EXP_MEST_TYPE` | 854 | — | Loại phiếu xuất |
| `HIS_HEIN_SERVICE_TYPE` | 841 | — | Nhóm dịch vụ theo BHYT |
| `HIS_TREATMENT_TYPE` | 768 | `ID__KHAM`, `ID__DTNGOAITRU`, `ID__DTNOITRU`, `ID__DTBANNGAY`, `ID__TYTXA`, `ID__NHANTHUOC` | Diện điều trị: khám, ngoại trú, nội trú, ban ngày, trạm y tế xã, nhận thuốc |
| `HIS_MEDICINE_GROUP` | 693 | — | Nhóm thuốc |
| `HIS_IMP_MEST_TYPE` | 667 | — | Loại phiếu nhập |
| `HIS_SERVICE_REQ_STT` | 551 | `ID__CXL`, `ID__DXL`, `ID__HT` | Trạng thái yêu cầu: chưa xử lý, đang xử lý, hoàn thành |
| `LIS_SAMPLE_STT` (LIS) | 479 | — | Trạng thái mẫu xét nghiệm |
| `HIS_TREATMENT_END_TYPE` | 337 | — | Hình thức ra viện |
| `HIS_PAY_FORM` | 318 | `ID__TM`, `ID__CK`, `ID__TMCK`, `ID__QUET_THE`, `ID__THE`, `ID__QR`, `ID__KEYPAY` | Hình thức thanh toán |
| `HIS_IMP_MEST_STT` | 293 | — | Trạng thái phiếu nhập |
| `HIS_TRANSACTION_TYPE` | 245 | — | Loại giao dịch |
| `HIS_GENDER` | 232 | `ID__MALE`, `ID__FEMALE`, `ID__UNKNOWN` | Giới tính |
| `HIS_ROOM_TYPE` | 172 | `ID__XL` … | Loại phòng |

Các backend khác cũng có nhóm `COMMON` riêng (SDA, SAR, LIS, ACS, EMR…). Mỗi backend có bộ hằng tách biệt [D23].

### 4.4 Mã BHYT

| Đối tượng | Trường mã dùng cho BHYT | Không nhầm với | Dùng ở đâu | Bằng chứng |
|-----------|-------------------------|----------------|------------|------------|
| Khoa | `BHYT_CODE` trên bản ghi khoa | `DEPARTMENT_CODE` (mã nội bộ) | Phần tử `MA_KHOA` trong XML gửi BHYT; khóa in `DEPARTMENT_BHYT_CODE` | [B1], [B2], [B3] |
| Khoa chỉ định / khoa thực hiện của dịch vụ | `BHYT_CODE` của khoa tìm theo `REQUEST_DEPARTMENT_ID` / `TDL_EXECUTE_DEPARTMENT_ID` | — | Xuất XML theo quy định BHYT | [B1] |
| Cơ sở khám chữa bệnh (chi nhánh) | `HEIN_MEDI_ORG_CODE` | — | Mã cơ sở gửi kèm request ra ngoài | [B4] |
| Dịch vụ | `HEIN_SERVICE_BHYT_CODE`, sao chép thành `TDL_HEIN_SERVICE_BHYT_CODE` | Mã dịch vụ nội bộ | Bảng kê, XML | [B5] |
| Nhóm dịch vụ BHYT | `BHYT_CODE` của nhóm dịch vụ BHYT, giá trị 1..18 | — | Gom nhóm trên hóa đơn | [B6] |
| Hoạt chất | `ACTIVE_INGR_BHYT_CODE` | — | Kê đơn, kiểm tra trùng hoạt chất | [B7] |

Tên `DEPARTMENT_BHYT_CODE` **không phải tên trường của thực thể khoa**. Đó là tên khóa trong mẫu in và tên thuộc tính của mô hình phía client, luôn được gán từ `BHYT_CODE` của khoa [B2], [B3].

### 4.5 Thực thể lõi và quan hệ

Chú giải sơ đồ: nét liền `--` là quan hệ thấy qua việc truy cập trường khóa ngoại trên bản ghi hoặc view. Nét đứt `..` là quan hệ mới chỉ thấy qua tham số lọc hoặc payload gửi đi, chưa thấy trên bản ghi (mức tin cậy thấp hơn). Bản số (1–n) được suy từ cách dùng [Suy luận].

**Khối lâm sàng và viện phí**

```mermaid
erDiagram
    HIS_PATIENT ||--o{ HIS_TREATMENT : "PATIENT_ID"
    HIS_TREATMENT ||--o{ HIS_SERVICE_REQ : "TREATMENT_ID"
    HIS_SERVICE_REQ ||--o{ HIS_SERE_SERV : "SERVICE_REQ_ID"
    HIS_TREATMENT ||--o{ HIS_SERE_SERV : "TDL_TREATMENT_ID"
    HIS_SERVICE ||--o{ HIS_SERE_SERV : "SERVICE_ID"
    HIS_TREATMENT ||..o{ HIS_PATIENT_TYPE_ALTER : "TREATMENT_ID"
    HIS_TREATMENT ||..o{ HIS_DEPARTMENT_TRAN : "TREATMENT_ID"
    HIS_TREATMENT ||..o{ HIS_TRANSACTION : "TREATMENT_ID"
    HIS_SERVICE_REQ ||--o{ HIS_EXP_MEST : "SERVICE_REQ_ID"
    HIS_TREATMENT ||--o{ HIS_EXP_MEST : "TDL_TREATMENT_ID"
    HIS_EXP_MEST ||--o{ HIS_EXP_MEST_MEDICINE : "EXP_MEST_ID"
    HIS_PATIENT {
        int64 ID PK
    }
    HIS_TREATMENT {
        int64 ID PK
        int64 PATIENT_ID FK
    }
    HIS_SERVICE_REQ {
        int64 ID PK
        int64 TREATMENT_ID FK
        int64 REQUEST_ROOM_ID FK
        int64 EXECUTE_ROOM_ID FK
    }
    HIS_SERE_SERV {
        int64 ID PK
        int64 SERVICE_REQ_ID FK
        int64 SERVICE_ID FK
        int64 TDL_TREATMENT_ID FK
    }
    HIS_EXP_MEST {
        int64 ID PK
        int64 SERVICE_REQ_ID FK
        int64 TDL_TREATMENT_ID FK
        int64 MEDI_STOCK_ID FK
    }
    HIS_EXP_MEST_MEDICINE {
        int64 ID PK
        int64 EXP_MEST_ID FK
    }
    HIS_PATIENT_TYPE_ALTER {
        int64 ID PK
        int64 TREATMENT_ID FK
        int64 LOG_TIME
    }
```

**Khối tổ chức, kho và giường**

```mermaid
erDiagram
    HIS_DEPARTMENT ||--o{ HIS_ROOM : "DEPARTMENT_ID"
    HIS_ROOM ||--o{ HIS_SERVICE_REQ : "REQUEST_ROOM_ID, EXECUTE_ROOM_ID"
    HIS_ROOM ||--o| HIS_MEDI_STOCK : "ROOM_ID"
    HIS_MEDI_STOCK ||..o{ HIS_EXP_MEST : "MEDI_STOCK_ID"
    HIS_MEDI_STOCK ||..o{ HIS_IMP_MEST : "MEDI_STOCK_ID"
    HIS_ROOM ||--o| HIS_BED_ROOM : "ROOM_ID"
    HIS_BED_ROOM ||--o{ HIS_BED : "BED_ROOM_ID"
    HIS_BED_ROOM ||--o{ HIS_TREATMENT_BED_ROOM : "BED_ROOM_ID"
    HIS_TREATMENT ||..o{ HIS_TREATMENT_BED_ROOM : "TREATMENT_ID"
    HIS_TREATMENT_BED_ROOM ||--o{ HIS_BED_LOG : "TREATMENT_BED_ROOM_ID"
    HIS_BED ||--o{ HIS_BED_LOG : "BED_ID"
    HIS_DEPARTMENT ||--o{ HIS_DEPARTMENT_TRAN : "DEPARTMENT_ID"
    HIS_DEPARTMENT {
        int64 ID PK
        string DEPARTMENT_CODE
        string BHYT_CODE
    }
    HIS_ROOM {
        int64 ID PK
        int64 DEPARTMENT_ID FK
    }
    HIS_BED {
        int64 ID PK
        int64 BED_ROOM_ID FK
        string BED_CODE
    }
    HIS_TREATMENT_BED_ROOM {
        int64 ID PK
        int64 TREATMENT_ID FK
        int64 BED_ROOM_ID FK
        int64 BED_ID FK
    }
```

Bảng quan hệ, kèm nơi thấy khóa:

| # | Quan hệ | Khóa | Thấy ở | Tin cậy | Bằng chứng |
|---|---------|------|--------|---------|------------|
| R1 | Bệnh nhân 1–n Điều trị | `PATIENT_ID` trên điều trị | Trường bản ghi + tham số lọc | Cao | [R1] |
| R2 | Điều trị 1–n Yêu cầu dịch vụ | `TREATMENT_ID` | Trường bản ghi + tham số lọc | Cao | [R2] |
| R3 | Yêu cầu dịch vụ 1–n Dịch vụ thực hiện | `SERVICE_REQ_ID` | Trường bản ghi + tham số lọc | Cao | [R3] |
| R4 | Điều trị 1–n Dịch vụ thực hiện | `TDL_TREATMENT_ID` | Trường bản ghi | Cao | [R4] |
| R5 | Dịch vụ (danh mục) 1–n Dịch vụ thực hiện | `SERVICE_ID` | Trường bản ghi | Cao | [R5] |
| R6 | Yêu cầu dịch vụ 1–n Phiếu xuất (đơn thuốc) | `SERVICE_REQ_ID` trên phiếu xuất | Trường bản ghi + tham số lọc | Cao | [R6] |
| R7 | Điều trị 1–n Phiếu xuất | `TDL_TREATMENT_ID` | Trường bản ghi + tham số lọc | Cao | [R7] |
| R8 | Phiếu xuất 1–n Chi tiết thuốc xuất | `EXP_MEST_ID` | Trường bản ghi + tham số lọc | Cao | [R8] |
| R9 | Kho 1–n Phiếu xuất / Phiếu nhập | `MEDI_STOCK_ID` | Chỉ tham số lọc view (`MEDI_STOCK_IDs`) | Trung bình | [R9] |
| R10 | Phòng 1–0..1 Kho | `ROOM_ID` trên kho | Trường view | Cao (bản số [Suy luận]) | [R10] |
| R11 | Khoa 1–n Phòng | `DEPARTMENT_ID` trên phòng | Trường bản ghi và view | Cao | [R11] |
| R12 | Phòng 1–n Yêu cầu dịch vụ | `REQUEST_ROOM_ID`, `EXECUTE_ROOM_ID` | Trường bản ghi | Cao | [R12] |
| R13 | Phòng 1–0..1 Buồng bệnh | `ROOM_ID` trên buồng | Trường view | Cao (bản số [Suy luận]) | [R13] |
| R14 | Buồng 1–n Giường | `BED_ROOM_ID` trên giường | Trường bản ghi | Cao | [R14] |
| R15 | Điều trị 1–n Lượt nằm buồng | `TREATMENT_ID` | Payload vào buồng + tham số lọc view | Trung bình | [R15] |
| R16 | Buồng 1–n Lượt nằm buồng | `BED_ROOM_ID` | Trường view + payload | Cao | [R16] |
| R17 | Lượt nằm buồng 1–n Nhật ký giường | `TREATMENT_BED_ROOM_ID` | Trường bản ghi | Cao | [R17] |
| R18 | Giường 1–n Nhật ký giường | `BED_ID` | Trường bản ghi | Cao | [R18] |
| R19 | Điều trị 1–n Đối tượng thanh toán theo thời gian | `TREATMENT_ID` | Chỉ tham số lọc view | Trung bình | [R19] |
| R20 | Điều trị 1–n Chuyển khoa; Khoa 1–n Chuyển khoa | `TREATMENT_ID`, `DEPARTMENT_ID` | Tham số lọc; `DEPARTMENT_ID` thấy cả trên bản ghi | Trung bình / Cao | [R20] |
| R21 | Điều trị 1–n Giao dịch | `TREATMENT_ID` | Chỉ tham số lọc | Trung bình | [R21] |

## 5. Quy tắc và bất biến

1. Mọi mốc thời gian lưu và trao đổi dưới dạng thời gian số `yyyyMMddHHmmss`. Định dạng này không mang múi giờ. Giá trị là giờ địa phương của máy tạo ra nó [T1], [T3].
2. Thời gian số không hợp lệ hoặc ≤ 0 được coi là "không có giá trị". Mọi phép chuyển đổi trả về rỗng thay vì báo lỗi [T2].
3. Trường chỉ mang ngày có phần giờ `000000`. Cận trên của khoảng lọc theo ngày là `235959` [T4], [T13].
4. Cờ đúng khi và chỉ khi bằng `1`. Bản viết lại phải đọc rỗng và `0` là sai. Khi ghi, phải giữ đúng quy ước của từng trường (nhiều cờ dùng rỗng cho sai) [D20], [D21].
5. `IS_ACTIVE` là ngoại lệ ba giá trị khi lọc: rỗng = tất cả, `1` = đang hoạt động, `0` = bị khóa [D6].
6. Tạo mới bản ghi danh mục luôn gửi `IS_ACTIVE = 1` [D1].
7. Khóa và mở khóa dùng chung một thao tác theo `ID`. Client không gửi trạng thái đích. Việc backend đảo trạng thái là [Suy luận] [D2].
8. Thao tác xóa chỉ gửi `ID`. Client không tự gán `IS_DELETE = 1` [D3].
9. Bản ghi bị khóa không được sửa, không được xóa, không xuất hiện trong ô chọn danh mục để nhập mới [D5], [D8].
10. Danh sách con có thể chứa bản ghi đã xóa mềm. Mọi phép tổng hợp, in ấn phải tự loại `IS_DELETE = 1` [D9].
11. Không viết giá trị số của loại/trạng thái trực tiếp trong logic. Luôn tham chiếu qua hằng nghiệp vụ có tên [D23].
12. Mã khoa gửi cho BHYT là `BHYT_CODE` của khoa, không phải `DEPARTMENT_CODE` [B1], [B2].
13. Đối tượng thanh toán hiện hành của một hồ sơ điều trị là bản ghi có `LOG_TIME` lớn nhất [D24].
14. Trường `TDL_*` là bản sao giá trị của bản ghi cha. Khi client tự dựng bản ghi con thì client phải điền các trường này [D25].
15. Người tạo được nhận diện bằng tên đăng nhập trong `CREATOR`. Quyền sửa/xóa bản ghi cá nhân so sánh `CREATOR` với tên đăng nhập hiện tại [D17].

## 6. Hiện thực hiện tại (C#)

### 6.1 Bảng bằng chứng

**Thời gian** (thư viện `Inventec.Common.DateTime`, các lớp `Convert`, `Get`, `Check`, `Calculation`)

| Mã | Nguồn | Ghi chú |
|----|-------|---------|
| T1 | `Common/Inventec.Common/Inventec.Common.DateTime/Convert.cs:227` | `SystemDateTimeToTimeNumber`: `ToString("yyyyMMddHHmmss")` |
| T2 | `Common/Inventec.Common/Inventec.Common.DateTime/Convert.cs:242` | `TimeNumberToSystemDateTime`: chỉ đọc khi `time > 0`, `ParseExact` với `InvariantCulture` |
| T3 | `Common/Inventec.Common/Inventec.Common.DateTime/Get.cs:32` | `Get.Now()` dùng `DateTime.Now` |
| T4 | `Common/Inventec.Common/Inventec.Common.DateTime/Get.cs:24` | Hằng `START_TIME = "000000"`, `END_TIME = "235959"` (dòng 25); `StartDay` dòng 131, `EndDay` dòng 178 |
| T5 | `Common/Inventec.Common/Inventec.Common.DateTime/Check.cs:29` | `IsValidTime` |
| T6 | `Common/Inventec.Common/Inventec.Common.DateTime/Calculation.cs:134` | `Add`; enum `UnitDifferenceTime` ở dòng 63 |
| T7 | `Common/Inventec.Common/Inventec.Common.DateTime/Calculation.cs:72` | `DifferenceTime`, ép `(int)` cắt phần lẻ; `DifferenceDate` dòng 43; trả `-1` khi lỗi (dòng 38) |
| T8 | `Common/Inventec.Common/Inventec.Common.DateTime/Convert.cs:65` | `TimeNumberToDateString`, cần ≥ 8 ký tự |
| T9 | `Common/Inventec.Common/Inventec.Common.DateTime/Convert.cs:83` | `TimeNumberToTimeString`, cần ≥ 14 ký tự; bản không giây ở dòng 101 |
| T10 | `Common/Inventec.Common/Inventec.Common.DateTime/Convert.cs:34` | `TimeNumberToMonthString` |
| T11 | `Common/Inventec.Common/Inventec.Common.DateTime/Convert.cs:144` | `TimeNumberToDateStringSeparateString` |
| T12 | `Common/Inventec.Common/Inventec.Common.DateTime/Convert.cs:25` | Hằng `DATE_SEPARATE`, trả về khi rỗng ở dòng 128 |
| T13 | `HIS/Plugins/HIS.Desktop.Plugins.RegisterV3/Register/Exam/ServiceRequestRegisterExamBehavior.cs:99` | `INTRUCTION_DATE` = 8 chữ số đầu + `"000000"`; bộ lọc `CREATE_TIME_FROM` tương tự ở `HIS/Plugins/QCS.Desktop.Plugins.QcsQuery/Sql/UCQcsQueryList__Template4.cs:277` |
| T14 | `Common/Inventec.Common/Inventec.Common.DateTime/Calculation.cs:111` | `Age(dob)`; trừ 1 khi chưa tới sinh nhật ở dòng 121; `Age(dob, inTime)` ở dòng 228 |
| T15 | `Common/Inventec.Common/Inventec.Common.DateTime/Calculation.cs:288` | `AgeStringWithTime`: < 24 giờ (dòng 316), < 1 tháng (dòng 325–338), < 72 tháng (dòng 343), năm (dòng 350–368) |

**Trường chung và vòng đời** (module mẫu `HisMachine` cho vòng đời danh mục)

| Mã | Nguồn | Ghi chú |
|----|-------|---------|
| D1 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:678` | Tạo mới gán `IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE` |
| D2 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1408` | Khóa; mở khóa ở dòng 1448, cùng URI `api/HisMachine/ChangeLock` (`HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisRequestUriStore.cs:32`), body là `data.ID` |
| D3 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1487` | Xóa: `Post<bool>` tới `api/HisMachine/Delete` với `rowData.ID` |
| D4 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1412` | `BackendDataWorker.Reset<HIS_MACHINE>()` sau khi khóa; sau khi xóa ở dòng 1496 |
| D5 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1127` | Nút khóa theo `IS_ACTIVE`; nút xóa chỉ bật khi đang hoạt động (dòng 1131); nút sửa (dòng 1192) |
| D6 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionList/frmTransactionList.cs:715` | `filter.IS_ACTIVE` = `null` / `1` (dòng 719) / `0` (dòng 723) |
| D7 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:533` | `ORDER_FIELD = "MODIFY_TIME"`, `ORDER_DIRECTION = "DESC"` (dòng 532); tương tự `HIS/Plugins/HIS.Desktop.Plugins.BloodList/UCBloodList.cs:340` |
| D8 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:153` | Lọc `o.IS_ACTIVE == 1` (số trực tiếp, tương đương `IS_ACTIVE__TRUE`) và hiển thị `"ROOM_NAME"`, giá trị `"ID"` |
| D9 | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintBordereau/MpsBehavior/Mps000512/Mps000512Behavior.cs:139` | `serviceReqs.Where(o => o.IS_DELETE != 1)`; danh sách lấy theo `TREATMENT_ID` ở dòng 131 |
| D10 | `HIS/Plugins/HIS.Desktop.Plugins.EmrDocument/EmrDocumentForm.cs:2607` | Trạng thái "Xóa" khi `IS_DELETE == 1`; thời điểm hủy = `MODIFY_TIME` (dòng 2653); bộ lọc `filter.IS_DELETE = true` dạng bool (dòng 1270) |
| D11 | `HIS/Plugins/HIS.Desktop.Plugins.Pharmacology/ActiveIngredientADO.cs:19` | Sao chép đủ bộ `ID`, `APP_CREATOR`, `APP_MODIFIER`, `CREATE_TIME`, `CREATOR`, `GROUP_CODE`, `IS_ACTIVE`, `IS_DELETE`, `MODIFIER`, `MODIFY_TIME` (dòng 19–30) |
| D12 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedRoomIn/HisBedRoomIn/FormHisBedRoomIn.cs:244` | Khóa ngoại parse bằng `ToInt64` |
| D13 | `HIS/Plugins/HIS.Desktop.Plugins.HisBed/HisBed/frmHisBed.cs:1540` | `BED_CODE`; `EXP_MEST_CODE` ở `HIS/Plugins/HIS.Desktop.Plugins.ApprovalPrescriptionPK/ADO/PrescriptionADO.cs:71` |
| D14 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1025` | `pData.IS_ACTIVE ?? -1`: trường có thể rỗng |
| D15 | `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:1086` | `CREATE_TIME ?? 0` định dạng bằng `TimeNumberToTimeString`; `MODIFY_TIME` ở dòng 1098 |
| D16 | `HIS/Plugins/HIS.Desktop.Plugins.AppointmentInfo/fromAppointmentInfo.cs:981` | So với `IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE` |
| D17 | `HIS/Plugins/HIS.Desktop.Plugins.TextLibrary/FormTextLibrary.cs:1293` | `row.CREATOR == loginName`; `HIS/Plugins/HIS.Desktop.Plugins.AccountBook/UCHisAccountBookList.cs:2146` |
| D18 | `HIS/Plugins/HIS.Desktop.Plugins.RepayService/RepayService/frmRepayService.cs:1507` | `GROUP_CODE = ClientTokenManager.GetGroupCode()` |
| D19 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalPrescriptionPK/ADO/PrescriptionADO.cs:57` | `APPROVAL_LOGINNAME` / `APPROVAL_USERNAME` (dòng 59), `APPROVAL_TIME` (dòng 58); `CANCEL_*` ở `HIS/Plugins/HIS.Desktop.Plugins.EmrDocument/EmrDocumentForm.cs:2640` |
| D20 | `HIS/Plugins/HIS.Desktop.Plugins.Bordereau/frmBordereau.cs:790` | `IS_EXPEND = 1` hoặc `= null` (dòng 792) |
| D21 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentFinish/FormTreatmentFinish_Print.cs:459` | `IS_EXPEND != 1` |
| D22 | `HIS/Plugins/HIS.Desktop.Plugins.EnterKskInfomantionQD831/Run/frmEnterKskInfomantionQD831___MedicalHistoryTab.cs:65` | `IS_DELETE == null \|\| IS_DELETE == 0` |
| D23 | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintTestTotal/Mps000222Processor.cs:568` | Mẫu dùng `IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH`; lệnh đếm ở mục 6.3 |
| D24 | `HIS/Plugins/HIS.Desktop.Plugins.RepayService/RepayService/frmRepayServicePlus_Print.cs:202` | `OrderByDescending(o => o.LOG_TIME).FirstOrDefault()`; bộ lọc sắp theo `LOG_TIME` ở `HIS/Plugins/HIS.Desktop.Plugins.SereServTein/frmSereServTein.cs:1200` |
| D25 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionKidney/Worker/ExpMestWorker.cs:39` | `TDL_INTRUCTION_DATE = input.INTRUCTION_DATE` |
| D26 | `HIS/Plugins/HIS.Desktop.Plugins.EnterKskInfomantionQD831/Run/frmEnterKskInfomantionQD831___ExamDataCollect.cs:85` | Tạo bản ghi gán `IS_ACTIVE = 1`, `IS_DELETE = 0` (dòng 84–85) |

**BHYT**

| Mã | Nguồn | Ghi chú |
|----|-------|---------|
| B1 | `HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD130/ADO/TreatmentDetailExportADO.cs:54` | `REQUEST_DEPARTMENT_BHYT_CODE = reqdepa.BHYT_CODE`, khoa tìm theo `REQUEST_DEPARTMENT_ID` (dòng 49); khoa thực hiện theo `TDL_EXECUTE_DEPARTMENT_ID` (dòng 57, 62) |
| B2 | `HIS/Plugins/HIS.Desktop.Plugins.HisDepartment/HIS.Desktop.Plugins.HisDepartment/HisDepartment/frmHisDepartment.cs:3033` | `MaKhoa = dept.BHYT_CODE`; ô nhập `BHYT_CODE` riêng ở dòng 1380; `MA_KHOA` cũng lấy từ `BHYT_CODE` ở `HIS/Plugins/HIS.Desktop.Plugins.EmpUser/frmEmpUser.cs:4440` |
| B3 | `MPS/MPS.Processor/MPS.Processor.Mps000510/Mps000510Processor.SingleKey.cs:367` | Khóa in `DEPARTMENT_BHYT_CODE` = `department.BHYT_CODE` |
| B4 | `HIS/HIS.Desktop.Utility/FormBase.cs:1219` | `dco.BHYT_CODE = BranchDataWorker.Branch.HEIN_MEDI_ORG_CODE` |
| B5 | `HIS/Plugins/HIS.Desktop.Plugins.AssignServiceTest/ADO/SereServADO.cs:74` | `TDL_HEIN_SERVICE_BHYT_CODE = service.HEIN_SERVICE_BHYT_CODE` |
| B6 | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/Template/Template12.cs:196` | `hein.BHYT_CODE` của `HIS_HEIN_SERVICE_TYPE` |
| B7 | `HIS/Plugins/HIS.Desktop.Plugins.ApprovalPrescriptionPK/ADO/PrescriptionADO.cs:145` | `ACTIVE_INGR_BHYT_CODE` |

**Quan hệ thực thể**

| Mã | Nguồn |
|----|-------|
| R1 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentFinish/FormTreatmentFinish.cs:2468` (`HisTreatmentFilter.PATIENT_ID = currentHisTreatment.PATIENT_ID`); `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/Run/UCBedRoomPartial__Pluss__Print.cs:110` |
| R2 | `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintBordereau/MpsBehavior/Mps000512/Mps000512Behavior.cs:131`; `HIS/Plugins/HIS.Desktop.Plugins.SurgServiceReqExecute/SurgServiceReqExecuteControl__Print_Init.cs:1805` (`serviceReq.TREATMENT_ID`) |
| R3 | `HIS/Plugins/HIS.Desktop.Plugins.AssignServiceTest/Get/SereServGet.cs:40`; `HIS/Plugins/HIS.Desktop.Plugins.AssignServiceTest/AssignService/frmDetail.cs:225` |
| R4 | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/Template/TemplateFactory.cs:133`; lọc theo điều trị ở `HIS/Plugins/HIS.Desktop.Plugins.AssignServiceTest/AssignService/frmAssignService__Load.cs:698` |
| R5 | `HIS/Plugins/HIS.Desktop.Plugins.SereServTein/frmSereServTein.cs:572` |
| R6 | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionKidney/ADO/threadMedicineADO.cs:43`; `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqUpdateInstruction/frmServiceReqUpdateInstruction.cs:215` |
| R7 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestViewDetail/ExpMestViewDetail/frmExpMestViewDetailPlus_Print.cs:2277`; `HIS/Plugins/HIS.Desktop.Plugins.ExamServiceReqExecute/Print/ExamServiceReqExcuteControl__Print___PhieuKhamBenhVaoVien.cs:124` |
| R8 | `HIS/Plugins/HIS.Desktop.Plugins.ContactDrugstore/frmContactDrugstore.cs:907`; `HIS/Plugins/HIS.Desktop.Plugins.ExpMestViewDetail/ExpMestViewDetail/frmExpMestViewDetail.cs:2071` |
| R9 | `HIS/Plugins/HIS.Desktop.Plugins.ExpMestAggregate/Run/UCExpMestAggregate__Pluss__Load.cs:207` (`HisExpMestViewFilter`); `HIS/Plugins/HIS.Desktop.Plugins.ImpMestAggregate/Run/UCImpMestAggregate__Pluss__Load.cs:72` (`HisImpMestView2Filter`) |
| R10 | `HIS/Plugins/HIS.Desktop.Plugins.DrugStoreDebt/frmDrugStoreDebt.cs:177` (`V_HIS_MEDI_STOCK.ROOM_ID`) |
| R11 | `HIS/Plugins/HIS.Desktop.Plugins.AggrExpMestPrintFilter/Run/frmAggregateExpMestPrintFilter.cs:228`; `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/UCTreeListService.cs:1045` (`HIS_ROOM.DEPARTMENT_ID`) |
| R12 | `HIS/Plugins/HIS.Desktop.Plugins.UpdateExamServiceReq/Load/frmUpdateExamServiceReq__Load.cs:924`; `HIS/Plugins/HIS.Desktop.Plugins.Library.PrintTestTotal/Mps000222Processor.cs:568` |
| R13 | `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/Run/UCBedRoomPartial.cs:188` |
| R14 | `HIS/Plugins/HIS.Desktop.Plugins.HisBed/HisBed/frmHisBed.cs:1540` |
| R15 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedRoomIn/HisBedRoomIn/FormHisBedRoomIn.cs:241` (`HisTreatmentBedRoomSDO`); `HIS/Plugins/HIS.Desktop.Plugins.ServiceReqList/frmServiceReqList__Plus__Print.cs:2155` |
| R16 | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteBedRoomSummary/UCBedRoom.cs:215` (`V_HIS_TREATMENT_BED_ROOM`); `HIS/Plugins/HIS.Desktop.Plugins.HisBedRoomIn/HisBedRoomIn/FormHisBedRoomIn.cs:244` |
| R17 | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentFinish/FormTreatmentFinish_Warning.cs:959` |
| R18 | `HIS/Plugins/HIS.Desktop.Plugins.HisBedRoomIn/HisBedRoomIn/FormHisBedRoomIn__BedService.cs:514` (danh sách `HIS_BED_LOG` lấy ở dòng 507) |
| R19 | `HIS/Plugins/HIS.Desktop.Plugins.SereServTein/frmSereServTein.cs:1199` (`HisPatientTypeAlterViewFilter`) |
| R20 | `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/UCTreeListService.cs:1044`; `HIS/Plugins/HIS.Desktop.Plugins.BedRoomPartial/Run/UCBedRoomPartial__Pluss__Popup.cs:1179` |
| R21 | `HIS/Plugins/HIS.Desktop.Plugins.TransactionDebtCollect/frmTransactionDebtCollect.cs:740` |

### 6.2 Mô hình phía client (ADO)

- Mô hình hiển thị của một module thường **kế thừa trực tiếp** lớp thực thể rồi thêm trường hiển thị: `HIS/Plugins/HIS.Desktop.Plugins.HisMachine/ADO/MachineADO.cs:10` (`MachineADO : HIS_MACHINE`), `HIS/HIS.Desktop.ADO/HisSereServADO.cs:26` (`: V_HIS_SERE_SERV`), `HIS/HIS.Desktop.ADO/DHSTADO.cs:27`.
- Sao chép thực thể sang ADO bằng `AutoMapper.Mapper.CreateMap`/`Map` (`HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:541`) hoặc `Inventec.Common.Mapper.DataObjectMapper.Map` (`HIS/Plugins/HIS.Desktop.Plugins.ExportXmlQD130/ADO/TreatmentDetailExportADO.cs:47`), hoặc gán tay từng trường (D11).
- Khi gửi lên API, một số module dựng lại thực thể gốc để không mang theo trường phụ của lưới: `HIS/Plugins/HIS.Desktop.Plugins.Pharmacology/ActiveIngredientADO.cs:50`.
- `HIS.Desktop.ADO` còn chứa ADO tham số đầu vào giữa các module, không kế thừa thực thể, ví dụ `HIS/HIS.Desktop.ADO/AssignServiceADO.cs:27`. Xem [03-plugin-lifecycle.md](03-plugin-lifecycle.md).
- `HIS/HIS.Desktop.LocalStorage.BackendData/Core/TypeCollection.cs:33` liệt kê các kiểu danh mục (`AcceptTypes`), nhưng chỗ kiểm tra danh sách này đã bị comment (`HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:44`). Danh sách chỉ còn giá trị tham khảo. Xem [06-data-cache.md](06-data-cache.md).

### 6.3 Hằng `IMSys.DbConfig`

- Dạng đầy đủ: `IMSys.DbConfig.<BACKEND>_RS.<BẢNG>.<THÀNH_VIÊN>`, ví dụ `IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL` (`HIS/Plugins/HIS.Desktop.Plugins.HisMachine/HisMachineForm.cs:153`).
- Assembly chứa định nghĩa thuộc repo `lib/`, không có trong workspace.
- Code vẫn trộn số trực tiếp với hằng. Ví dụ `o.IS_ACTIVE == 1` xuất hiện khoảng 790 lần, song song với `IS_ACTIVE__TRUE`. Khi chuyển đổi, cần chuẩn hóa về một cách.

Lệnh đếm lại (chạy ở gốc repo, ảnh chụp ngày viết):

```bash
# Số lần dùng theo nhóm (bảng mục 4.3); 99 nhóm khác nhau
grep -rhoE "IMSys\.DbConfig\.[A-Za-z_]+\.[A-Za-z_]+" HIS UC MPS --include='*.cs' | sort | uniq -c | sort -rn
# Thành viên của một nhóm
grep -rhoE "IMSys\.DbConfig\.HIS_RS\.HIS_SERVICE_TYPE\.[A-Za-z_]+" HIS UC MPS --include='*.cs' | sort | uniq -c | sort -rn
# Số lần so sánh IS_ACTIVE với số 1 trực tiếp
grep -rnE "o\.IS_ACTIVE\s*==\s*1\b" HIS UC --include='*.cs' | wc -l
```

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

### 7.1 Kiểu dữ liệu

- Thời gian số là `long` trong .NET. Ngôn ngữ đích phải dùng số nguyên 64 bit; số 14 chữ số vượt giới hạn số nguyên 32 bit. Nếu ngôn ngữ đích chỉ có số thực (ví dụ JavaScript `number`), 14 chữ số vẫn nằm trong vùng biểu diễn chính xác, nhưng không được làm phép tính số học trực tiếp trên giá trị này.
- `TimeNumberToSystemDateTimeUTC` (`Common/Inventec.Common/Inventec.Common.DateTime/Convert.cs:255`) chỉ gắn nhãn `DateTimeKind.Utc` (dòng 264), không đổi múi giờ. Bản viết lại không nên coi đó là phép chuyển UTC thật.
- Cờ là `short?` (có thể rỗng) trên thực thể (D14). Một số bộ lọc của backend EMR dùng `bool?` cho cùng tên trường (D10). Serializer phía đích phải giữ được giá trị rỗng, không tự đổi thành `0`.
- Khóa và FK là `long`. Code parse bằng `ToInt64` (D12).

### 7.2 Khác biệt giữa các biến thể tính tuổi

| Biến thể | Hành vi ở nhánh năm | Nguồn |
|----------|---------------------|-------|
| `Age(dob)` / `Age(dob, inTime)` | Có trừ 1 khi chưa tới sinh nhật | `Common/Inventec.Common/Inventec.Common.DateTime/Calculation.cs:120` |
| `AgeCaption` | Năm hiện tại trừ năm sinh, không xét sinh nhật; không có nhánh "ngày tuổi" | `Common/Inventec.Common/Inventec.Common.DateTime/Calculation.cs:208` |
| `AgeString` | Gọi `AgeStringWithTime(..., time = null, true)`: tham số `time` luôn bị bỏ qua, luôn ở chế độ "tuổi hiện tại" | `Common/Inventec.Common/Inventec.Common.DateTime/Calculation.cs:275` |
| `AgeStringWithTime(..., isTuoiHienTai = false)` | Có trừ 1 theo tháng/ngày so với mốc tính | `Common/Inventec.Common/Inventec.Common.DateTime/Calculation.cs:359` |

Số tháng được tính bằng cách dựng `new DateTime(ticks)` từ độ dài khoảng thời gian rồi lấy `(Year-1)*12 + Month-1` (dòng 322–334). Đây là phép xấp xỉ theo độ dài, không theo lịch. Bản viết lại muốn giữ đúng số liệu trên phiếu in cũ thì phải tái hiện đúng phép này.

### 7.3 Lưu ý khác

- `DifferenceDate`/`DifferenceTime` trả `-1` khi lỗi. `-1` cũng là một kết quả hợp lệ khi hai mốc đảo thứ tự. Bản viết lại nên tách lỗi khỏi giá trị.
- Chuỗi khung trống `DATE_SEPARATE` và nhãn tuổi mặc định ("tháng tuổi", "giờ tuổi"…) đang viết cứng tiếng Việt trong thư viện, không đi qua kho chuỗi ngôn ngữ. Xem [09-localization.md](09-localization.md).
- Mọi hàm thời gian nuốt exception và không ghi log. Lỗi dữ liệu thời gian sẽ biến mất mà không để lại dấu vết.

## 8. Câu hỏi mở / suy luận chưa xác minh

**Khoảng trống do thiếu `lib/`** (EFMODEL `HIS_*`/`V_HIS_*` và `IMSys.DbConfig`):

- Không biết giá trị số của bất kỳ hằng nào trong mục 4.3, kể cả `IS_ACTIVE__FALSE` và `IS_DELETE__TRUE`. `IS_ACTIVE__TRUE` = `1` chỉ suy ra được vì code dùng lẫn `== 1` với hằng này (D8). `IS_ACTIVE__FALSE` = `0` suy từ bộ lọc ở D6.
- Không biết danh sách trường đầy đủ, kiểu chính xác, trường nào bắt buộc, độ dài chuỗi của mỗi thực thể.
- Không biết định nghĩa của view `V_HIS_*` (join những bảng nào). Các quan hệ R9, R15, R19, R20, R21 mới chỉ thấy qua tham số lọc hoặc payload. Có thể tham số lọc được backend ánh xạ sang trường khác tên.
- Bản số 1–0..1 giữa Phòng–Kho và Phòng–Buồng chỉ suy từ việc code lấy `FirstOrDefault` theo `ROOM_ID`.
- Nghĩa của các mã viết tắt trong mục 4.3 (`DONK`, `DONTT`, `XL`, `TMQT`…) đoán từ tên.

**Suy luận về hành vi backend:**

- Backend xóa mềm (gán `IS_DELETE = 1`) thay vì xóa hẳn: lấy từ `CLAUDE.md` mục 4. Client chỉ thấy bản ghi đã xóa vẫn được trả về ở vài danh sách (D9, D10).
- `MODIFIER` chứa tên đăng nhập: suy theo tương tự `CREATOR`, chưa thấy chỗ so sánh.
- Backend tự điền `CREATE_TIME`, `CREATOR`, `MODIFY_TIME`, `MODIFIER`: client không gán các trường này ở những chỗ đã đọc, nhưng chưa có bằng chứng phía server.
- `ChangeLock` đảo trạng thái: suy từ việc khóa và mở khóa gửi cùng URI, cùng body (D2).
- `ID` do backend sinh.

**Ý nghĩa trường chưa rõ:**

- `APP_CREATOR`, `APP_MODIFIER`: client chỉ sao chép, chưa thấy chỗ đọc có nghĩa.
- `GROUP_CODE`: mới thấy một chỗ client gán bằng mã nhóm của phiên đăng nhập (D18).
- `VIR_*`: suy là trường tính sẵn chỉ đọc, chưa thấy định nghĩa.
- Tiền tố `TDL_` chưa rõ viết tắt của gì. Chưa rõ backend có tự đồng bộ các trường `TDL_*` khi bản ghi cha đổi hay không.
- Các trường tiền và đơn giá (`PRICE`, `AMOUNT`, `VIR_TOTAL_PRICE`…): chưa xác định kiểu và độ chính xác thập phân.

**Khác với tài liệu dự án:**

- `CLAUDE.md` viết `MA_KHOA = DEPARTMENT_BHYT_CODE`. Trong code, trường của thực thể khoa là `BHYT_CODE`. `DEPARTMENT_BHYT_CODE` chỉ là tên khóa in và tên thuộc tính ADO (B2, B3). Quy tắc "không dùng `DEPARTMENT_CODE`" vẫn đúng.

**Cần quyết định khi viết lại:**

- Chọn biến thể tính tuổi nào làm chuẩn cho từng loại phiếu (mục 7.2). Cần nghiệp vụ xác nhận màn hình nào đang dùng biến thể nào.
- Thời gian số không mang múi giờ, lấy theo giờ máy trạm (T3). Cần xác nhận backend có ghi đè bằng giờ server hay không.
