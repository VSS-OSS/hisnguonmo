# Tích hợp ngoài

> Phạm vi: các điểm client nói chuyện với hệ thống, thiết bị hoặc dịch vụ không phải backend chính (cổng BHYT, ký số/EMR, MIMS, hóa đơn điện tử, dịch vụ cục bộ, thiết bị, lưu trữ file, QR, giọng nói, DICOM, tờ khai y tế) · Nguồn chính: `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/`, `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/`, `HIS/HIS.Desktop.MIMS.Integration/`, `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/`, `Common/` · Mức xác minh: Một phần (phần lõi của BHYT, ký số, kênh thẻ, POS, bảng ký, IPOS, DICOM nằm trong thư viện đóng không có trong workspace)

## 1. Mục đích và phạm vi

File này đặc tả, ở mức client, mỗi tích hợp ngoài: dùng để làm gì, đi qua kênh nào, client gửi gì và nhận gì, cấu hình nào bật/tắt, lỗi được xử lý ra sao. Mục tiêu là nhóm viết lại client biết phải dựng lại cái gì và chỗ nào phụ thuộc thư viện đóng hoặc nền tảng Windows.

Không thuộc phạm vi:

- Contract chung của lời gọi backend (envelope, tham số chung, mất phiên, chỉ báo chờ): xem [04-backend-communication.md](04-backend-communication.md).
- Danh sách URI backend: xem [05-api-catalog-his.md](05-api-catalog-his.md) và [05-api-catalog-others.md](05-api-catalog-others.md).
- Cách nạp từng lớp cấu hình (L1, L2, L5, L7, L10): xem [07-configuration.md](07-configuration.md).
- Pipeline in và các chế độ xem trước/in/ký của mẫu in: xem [08-print-pipeline.md](08-print-pipeline.md).
- Quy tắc nghiệp vụ BHYT chi tiết: xem docs module `docs/HIS.Desktop.Plugins.Library.CheckHeinGOV.md`.
- Logic phía cổng BHXH, nhà cung cấp hóa đơn, MIMS, ngân hàng.

Mọi địa chỉ, tài khoản, mật khẩu, khóa, token, serial chứng thư và mã PIN trong file này đều được thay bằng placeholder `<...>`. File chỉ nêu tên khóa cấu hình, không nêu giá trị.

## 2. Khái niệm

Thuật ngữ nền (Lớp truy cập backend, Kho định tuyến URI, Tham số chung, Token phiên, Cấu hình máy trạm) định nghĩa ở [00-index.md mục 5](00-index.md#5-thuật-ngữ). Thuật ngữ về lời gọi (Lời gọi đọc, Lời gọi ghi, Biến thể đa phần, Biến thể thô, Envelope) định nghĩa ở [04-backend-communication.md mục 2](04-backend-communication.md#2-khái-niệm).

| Thuật ngữ | Tên trong code | Định nghĩa |
|-----------|----------------|------------|
| Kênh chuẩn | `BackendAdapter` | Lời gọi đi qua lớp truy cập backend của [04](04-backend-communication.md), dùng chung token phiên và envelope |
| Kênh đi vòng | `HttpWebRequest`, `HttpClient`, thư viện nhà cung cấp | Lời gọi ra ngoài không qua lớp truy cập backend: không có envelope, không có hành động mất phiên, tự xử lý lỗi |
| Cổng BHXH | `His.Bhyt.InsuranceExpertise` | Dịch vụ giám định của BHXH, tra lịch sử khám chữa bệnh theo số thẻ. Client gọi qua thư viện đóng |
| Kết quả tra thẻ | `ResultHistoryLDO` | Đối tượng cổng trả về: mã kết quả, thông tin thẻ, lịch sử khám, lịch sử kiểm tra thẻ |
| Mã kết quả giả | `maKetQua` = `9999`, `8888` | Giá trị client tự gán (không do cổng trả) để báo trạng thái nội bộ |
| Danh sách trắng BHYT | `HIS_BHYT_WHITELIST` | Danh mục đầu mã thẻ được miễn tra cổng |
| Tài liệu EMR | `EMR_DOCUMENT` | Văn bản bệnh án điện tử sinh từ mẫu in, có luồng ký |
| Kiểu ký | `SignType` | USB token, HSM, hoặc chọn mặc định theo một trong hai |
| Người ký cấu hình | `EmrSigners`, `SignerConfigs` | Danh sách người ký hợp lệ và người ký mà mẫu in yêu cầu |
| Bảng ký | `IsUsingSignPad`, `DeviceSignPadName` | Thiết bị chữ ký tay gắn vào máy trạm, chọn theo người dùng |
| Mã MIMS | `MIMS_GUID`, `IS_MIMS_MAPPED` | Định danh thuốc/hoạt chất trong cơ sở tri thức MIMS, gắn vào danh mục ATC hoặc hoạt chất |
| Nhật ký tương tác | `HIS_MIMS_INTERACTION_LOG` | Bản ghi kết quả kiểm tra tương tác thuốc lưu ở backend chính |
| Nhà cung cấp hóa đơn | `ProviderType` | Đơn vị phát hành hóa đơn điện tử (VNPT, BKAV, Viettel, MISA, …) |
| Dịch vụ cục bộ | tiến trình nghe trên máy trạm | Chương trình chạy cùng máy, client gọi qua net.tcp để nói chuyện với thiết bị (đầu đọc thẻ, POS, máy in nhãn, vân tay) |
| Terminal | `TerminalCode` | Thiết bị cổng COM đã đăng ký ở backend TOS, cần bắt tay lấy khóa phiên |
| Lưu trữ file | FSS | Dịch vụ lưu file riêng (upload, download, delete), có base URL riêng |

## 3. Đặc tả hành vi

### 3.1 Bảng tổng hợp

| Tích hợp | Mục đích | Kênh | Thư viện | Module dùng tiêu biểu | Bật/tắt | Bằng chứng |
|----------|----------|------|----------|------------------------|---------|-----------|
| Cổng BHYT | Tra thẻ và lịch sử khám chữa bệnh | Đi vòng, thư viện đóng | `HIS.Desktop.Plugins.Library.CheckHeinGOV` + `His.Bhyt.InsuranceExpertise` | Tiếp đón, phòng khám, kết thúc điều trị, kiosk | L7 chế độ tự kiểm tra thẻ > 0, L5 tài khoản cổng | E1–E6 |
| QR BHYT / CCCD | Đọc dữ liệu thẻ từ chuỗi quét | Cục bộ | `Inventec.Common.QrCodeBHYT`, `Inventec.Common.QrCodeCCCD` | Ô nhập bệnh nhân | Luôn bật | E14–E17 |
| Ký số / EMR | Tạo tài liệu EMR từ mẫu in, ký USB/HSM, bảng ký | Kênh chuẩn tới backend EMR + thư viện ký đóng | `HIS.Desktop.Plugins.Library.EmrGenerate`, `Inventec.Common.SignLibrary` | Mọi mẫu in có chế độ EMR | L5 kiểu ký, cờ ký số của mẫu in | E18–E27 |
| MIMS | Kiểm tra tương tác, chống chỉ định, thai kỳ | Đi vòng, POST XML | `HIS.Desktop.MIMS.Integration` | Kê đơn (phòng khám, CLS, thận, YHCT) | L5 cờ kết nối = `2`, L2 tài khoản và địa chỉ | E28–E42 |
| Hóa đơn điện tử | Phát hành, hủy, chuyển đổi, tra cứu hóa đơn | Đi vòng theo nhà cung cấp (SOAP/REST) | `HIS.Desktop.Plugins.Library.ElectronicBill` + thư viện từng nhà cung cấp | Thanh toán, hóa đơn, hủy giao dịch (18 module) | L5 nhà cung cấp, L7 tài khoản | E43–E56 |
| QR thanh toán | Sinh mã QR chuyển khoản | Kênh chuẩn (`OPEN_API`) hoặc sinh cục bộ | `Inventec.Common.BankQrCode`, `HIS.Desktop.Common.BankQrCode` | Yêu cầu thanh toán, bảng kê | L5 cấu hình theo ngân hàng | E57–E62 |
| BankHub | Ủy quyền OAuth tài khoản ngân hàng | Trình duyệt nhúng + kênh chuẩn | `HIS.Desktop.Plugins.Library.BankHub` | Hoàn tiền chuyển khoản | L5 | E63–E64 |
| Dịch vụ cục bộ | Đọc thẻ, nạp/hủy tiền thẻ, POS, ký, gọi bệnh nhân | net.tcp tới máy cục bộ | DLL đóng `CARD.WCF`, `POS.WCF`, `Inventec.WCF.*` | Tạm ứng, thanh toán, tiếp đón | Cấu hình client trong tệp chạy (L2) | E65–E74 |
| Thiết bị cổng COM | Bắt tay terminal, đọc thẻ, đọc mã vạch | Cổng nối tiếp | `Inventec.Common.ConnectDevice`, `Inventec.Common.Rs232` | Kết nối thiết bị mẫu, khám bệnh | L2 tham số cổng | E75–E85 |
| Màn hình QR (IPOS) | Hiển thị QR/tiền cho bệnh nhân | Dịch vụ cục bộ hoặc COM hoặc SDK đóng | `HIS.Desktop.Common.BankQrCode` (`PosProcessor`) | Thanh toán QR | Lựa chọn cổng/thư viện | E86–E89 |
| Máy xét nghiệm | Nhận kết quả máy | Kênh chuẩn tới backend LIS (client không nối máy) | `LIS.Desktop.Plugins.LisMachineResult` | Kết quả máy XN | L5 LIS | E90 |
| Lưu trữ file | Upload/download/delete file đính kèm, file ký, ảnh PACS | Đi vòng, HTTP | `Inventec.Fss.Client` | Ký số, báo cáo, CĐHA | L1 địa chỉ, L2 hằng FSS | E91–E97 |
| Giọng nói (đọc) | Đọc số thứ tự, tên bệnh nhân | Đi vòng, HTTP tới dịch vụ TTS + cache file | `Inventec.Speech` | Gọi bệnh nhân | L5 loại giọng, L2 thư mục và timeout | E98–E102 |
| Lệnh giọng nói | Nhận lệnh từ micro | Websocket/HTTP tới dịch vụ nhận dạng | `Inventec.VoiceCommand` | Khám bệnh, tiêm chủng | Hằng trong code | E103–E106 |
| DICOM | Xem ảnh chẩn đoán | Tiến trình ngoài | `Inventec.DicomViewer` | Phòng CĐHA | — | E107–E109 |
| Tờ khai y tế | Lấy tờ khai từ QR người dân | Đi vòng, HTTP | `Inventec.Common.ToKhaiYTe` | Cập nhật mẫu xét nghiệm | — | E110–E112 |

### 3.2 Cổng BHYT

Mục đích: xác nhận thẻ BHYT còn hiệu lực, lấy thông tin thẻ mới nếu đã đổi, cảnh báo khác biệt họ tên/ngày sinh/địa chỉ và lịch sử khám gần nhất.

```mermaid
sequenceDiagram
    autonumber
    actor ND as Người dùng
    participant MH as Màn hình tiếp đón
    participant CK as Bộ kiểm tra thẻ
    participant TV as Thư viện cổng BHXH
    participant CG as Cổng BHXH
    ND->>MH: Nhập hoặc quét thẻ
    MH->>CK: Kiểm tra (dữ liệu thẻ, thời điểm chỉ định)
    alt Chế độ tự kiểm tra tắt hoặc thiếu họ tên, ngày sinh, số thẻ
        CK-->>MH: Không kết quả
    else Đầu mã thẻ thuộc danh sách trắng
        CK-->>MH: Bỏ qua tra cổng
    else Tra cổng
        CK->>MH: Khóa nút lưu
        CK->>TV: Tra lịch sử (tài khoản, địa chỉ, mã thẻ, họ tên, ngày sinh, cán bộ)
        TV->>CG: Gọi cổng chính
        CG-->>TV: Kết quả
        opt Lịch sử khám rỗng và có cổng phụ
            TV->>CG: Gọi cổng phụ, gộp lịch sử
        end
        TV-->>CK: Kết quả tra thẻ
        CK->>CK: Đối chiếu, gán mã kết quả giả nếu cần
        CK-->>MH: Kết quả + thông điệp
        MH->>MH: Mở lại nút lưu, hiện hộp thoại nếu có thông điệp
    end
```

Các bước:

| Bước | Hành vi | Bằng chứng |
|------|---------|-----------|
| 1 | Chỉ chạy khi chế độ tự kiểm tra thẻ (L7) lớn hơn 0 | E2 |
| 2 | Bắt buộc có họ tên, ngày sinh, số thẻ; thiếu thì trả rỗng, không gọi cổng | E2 |
| 3 | Nếu thẻ khớp danh sách trắng (`IS_NOT_CHECK_BHYT = 1`, số thẻ bắt đầu bằng mã trong danh sách) thì không tra cổng | E3 |
| 4 | Khóa nút lưu trong lúc tra cổng | E2 |
| 5 | Dựng yêu cầu: mã thẻ, ngày sinh, họ tên (đã giải mã hex nếu từ QR), họ tên và CCCD cán bộ. Cán bộ lấy từ cấu hình cổng, nếu trống thì lấy từ nhân viên đang đăng nhập | E2, E5 |
| 6 | Chỉ gọi cổng khi ít nhất một trong tài khoản, mật khẩu, địa chỉ cổng khác rỗng; nếu cả ba rỗng thì ghi log lỗi và trả rỗng | E2 |
| 7 | Nếu cổng báo lỗi đăng ký phiên thì hiện thông điệp lỗi xác thực tài khoản cổng | E2 |
| 8 | Nếu lịch sử khám theo chuẩn cũ rỗng thì gọi lại địa chỉ cổng phụ và gộp lịch sử chuẩn mới | E2 |
| 9 | Đối chiếu kết quả: thẻ mới, thẻ hết hạn, khác địa chỉ, ngày ra viện, tình trạng thẻ | E2 |
| 10 | Khi không cần hiện thông điệp: gán mã giả `9999` (thành công không thông báo) hoặc `8888` (có lịch sử kiểm tra thẻ) | E2 |
| 11 | Mở lại nút lưu, gom thông điệp kèm mã lỗi cổng và hiện hộp thoại | E2 |

Biến thể: tra theo QR CCCD dùng cùng luồng với khóa chế độ như trên (E4). Tra chi tiết một lần khám (`ChiTietKCB`) là lời gọi riêng (E4).

### 3.3 Đọc QR BHYT và CCCD

Thứ tự phân loại chuỗi quét ở ô nhập bệnh nhân (E17):

| Thứ tự | Điều kiện | Xử lý |
|--------|-----------|-------|
| 1 | Dài hơn 12 ký tự, chứa `\|`, loại tìm kiếm là CCCD | Đọc QR CCCD |
| 2 | Đúng 12 ký tự, đã có họ tên và ngày sinh, loại tìm kiếm là CCCD | Coi là CCCD nhập tay |
| 3 | Dài hơn 10 ký tự, chứa `\|` | Đọc QR BHYT |
| 4 | Còn lại | Tìm bệnh nhân qua backend theo mã |

Đọc QR là thao tác cục bộ, không gọi mạng. Định dạng trường ở mục 4.2.

### 3.4 Ký số và EMR

Mục đích: biến một mẫu in thành tài liệu EMR, ký ngay hoặc mở màn hình ký, và cho phép in sau ký.

```mermaid
sequenceDiagram
    autonumber
    actor ND as Người dùng
    participant MI as Pipeline in
    participant EG as Bộ sinh EMR
    participant TK as Thư viện ký
    participant EMR as Backend EMR
    participant FS as Lưu trữ file
    ND->>MI: Chọn chế độ EMR (xem, ký ngay, ký và in)
    MI->>EG: Dựng đầu vào ký (mã điều trị, mã tài liệu, tên, phòng)
    EG-->>MI: Đầu vào ký (kiểu ký, địa chỉ backend, phòng, khoa, bảng ký)
    MI->>MI: Chuyển tài liệu sang PDF base64
    alt Ký ngay và người ký hợp lệ
        MI->>TK: Ký ngay
    else Còn lại
        MI->>TK: Mở màn hình ký
    end
    TK->>EMR: Tạo tài liệu, ghi luồng ký
    TK->>FS: Lưu file đã ký
    EMR-->>TK: Kết quả
    TK-->>MI: Kết quả, đóng màn hình nếu người dùng chọn
```

Hai bước tạo tài liệu và lưu file đã ký do thư viện ký đóng thực hiện, suy ra từ chuỗi phiên mang địa chỉ EMR và FSS (E19); xem Q7.

| Quy tắc | Bằng chứng |
|---------|-----------|
| Kiểu ký lấy từ cấu hình L5: 1 USB, 2 HSM, 3 mặc định USB có hỏi, 4 mặc định HSM có hỏi; không khớp thì USB | E19, E20 |
| Đầu vào ký mang mã điều trị, mã và tên tài liệu, mã nơi khám chữa bệnh BHYT, thông tin phòng/khoa, cờ ký và cờ chỉ in nội dung | E19 |
| Đầu vào ký mang chuỗi gồm địa chỉ các backend ACS, EMR, FSS, HPS, token phiên và tên đăng nhập | E19 |
| Mở cấu hình tài liệu: lấy tài liệu EMR theo mã tài liệu, chọn bản có ID lớn nhất, mở màn hình ký của EMR | E19 |
| Chưa có chứng thư bệnh nhân: mở màn hình đăng ký chứng thư bệnh nhân | E19 |
| Trạng thái "đóng sau khi ký", "dùng bảng ký", "tên thiết bị bảng ký" được nhớ theo người dùng trên máy trạm | E21 |
| "Ký ngay" chỉ chạy khi mọi người ký mà mẫu yêu cầu đều nằm trong danh sách người ký hợp lệ đang hoạt động; nếu không thì cảnh báo và mở màn hình ký | E24, E25 |
| Các plugin EMR khác chỉ làm thao tác đọc/ghi backend EMR qua kênh chuẩn (tài liệu, luồng ký, mẫu ký, người ký) | E26 |

### 3.5 MIMS

Mục đích: trước khi lưu đơn thuốc, gửi danh sách thuốc, chẩn đoán và hồ sơ bệnh nhân tới MIMS để nhận cảnh báo tương tác, dị ứng, trùng thuốc, thai kỳ, cho con bú. Có kiểm tra chống chỉ định theo dữ liệu Việt Nam làm bổ sung.

```mermaid
sequenceDiagram
    autonumber
    actor BS as Bác sĩ
    participant KD as Màn hình kê đơn
    participant DV as Dịch vụ kiểm tra MIMS
    participant MI as Máy chủ MIMS
    participant VN as Dịch vụ chống chỉ định VN
    participant BE as Backend chính
    BS->>KD: Lưu đơn
    alt Cờ kết nối khác 2
        KD->>BE: Lưu đơn bình thường
    else Cờ kết nối bằng 2
        KD->>DV: Kiểm tra và cảnh báo
        DV->>DV: Ánh xạ thuốc sang mã MIMS
        alt Không thuốc nào ánh xạ được
            DV-->>KD: Không kiểm tra được
        else Có thuốc ánh xạ
            DV->>MI: POST yêu cầu XML
            MI-->>DV: XML kết quả hoặc lỗi
            DV->>VN: Kiểm tra chống chỉ định
            VN-->>DV: Kết quả
            DV->>BS: Hộp thoại cảnh báo
            BS-->>DV: Xác nhận hoặc hủy
            DV-->>KD: Đồng ý lưu hoặc dừng
        end
        KD->>BE: Lưu đơn
        KD->>BE: Ghi nhật ký tương tác nếu có cảnh báo
    end
```

| Bước | Hành vi | Bằng chứng |
|------|---------|-----------|
| 1 | Chỉ chạy khi cờ kết nối can thiệp thuốc (L5) bằng `2`; nếu kiểm tra trả "dừng" thì không lưu đơn | E39 |
| 2 | Ánh xạ thuốc: loại thuốc → ATC có `IS_MIMS_MAPPED = 1` lấy `MIMS_GUID`; nếu không thì qua hoạt chất của thuốc | E35 |
| 3 | Phạm vi thuốc đã kê đem đối chiếu theo L5: 1 đơn hiện tại, 2 hồ sơ điều trị, 3 bệnh nhân; số ngày nhìn lại mặc định 30 | E40 |
| 4 | Không thuốc nào ánh xạ được: trả lỗi "Không có thông tin thuốc kiểm tra tương tác" | E31 |
| 5 | Gửi POST dạng form với tham số `prescriptionquery` (XML mã hóa URL) và `responsetype=xml`, kèm tham số lọc cảnh báo | E30, E31 |
| 6 | Lỗi timeout, không kết nối được, không phân giải tên: đánh dấu lỗi kết nối, báo "Kiểm tra kết nối MIMS" | E30, E31 |
| 7 | Phản hồi chứa phần tử `Error`: đánh dấu phản hồi lỗi | E31 |
| 8 | Phản hồi hợp lệ: chuyển XML sang HTML bằng bảng biến đổi, lọc theo thuốc đang kê, hiển thị trong trình duyệt nhúng | E31, E37, E38 |
| 9 | Có cảnh báo MIMS (thai kỳ từ mức "Plus" trở lên cũng tính) thì hiện hộp thoại; người dùng xác nhận thì giữ nhật ký tương tác | E32 |
| 10 | Kiểm tra bổ sung chống chỉ định VN và giữ nhật ký riêng | E32, E36 |
| 11 | Lỗi kết nối hoặc phản hồi lỗi: hiện hộp thoại báo lỗi. Không có cảnh báo hoặc ngoại lệ: cho phép lưu | E32 |
| 12 | Sau khi lưu đơn thành công, nếu nhật ký có cảnh báo thì gắn ID điều trị, bệnh nhân, yêu cầu dịch vụ, phiếu xuất rồi ghi lên backend chính | E41 |

### 3.6 Hóa đơn điện tử

Mục đích: sau khi tạo giao dịch thanh toán ở backend chính, phát hành hóa đơn điện tử qua nhà cung cấp rồi ghi thông tin hóa đơn ngược về giao dịch.

```mermaid
sequenceDiagram
    autonumber
    actor TN as Thu ngân
    participant MH as Màn hình thanh toán
    participant HD as Bộ xử lý hóa đơn
    participant NCC as Nhà cung cấp hóa đơn
    participant BE as Backend chính
    participant ZL as Kênh gửi Zalo
    TN->>MH: Lưu thanh toán
    MH->>BE: Tạo giao dịch thanh toán
    BE-->>MH: Giao dịch
    alt Hình thức thanh toán là QR
        MH-->>TN: Không phát hành ngay
    else Hình thức khác
        MH->>HD: Phát hành (giao dịch, sổ hóa đơn, dịch vụ)
        HD->>HD: Chọn nhà cung cấp và tài khoản, kiểm tra đầu vào
        HD->>NCC: Gọi API nhà cung cấp
        NCC-->>HD: Kết quả
        opt Thành công và bật gửi Zalo
            HD->>ZL: Gửi hóa đơn
        end
        HD-->>MH: Kết quả hóa đơn
        alt Thất bại
            MH-->>TN: Thông điệp, hỏi phát hành lại
        else Thành công
            MH->>BE: Cập nhật thông tin hóa đơn cho giao dịch
        end
    end
```

| Bước | Hành vi | Bằng chứng |
|------|---------|-----------|
| 1 | Tạo giao dịch thanh toán ở backend chính qua kênh chuẩn | E53 |
| 2 | Hình thức thanh toán QR thì không phát hành ở bước này | E53 |
| 3 | Dựng đầu vào: tiền tệ `VND`, ký hiệu, mẫu số, loại hóa đơn lấy từ sổ hóa đơn, thời gian giao dịch dạng `yyyyMMddHHmmss` | E54 |
| 4 | Chọn cấu hình dịch vụ (L5) và tài khoản (L7). Nếu sổ có loại hóa đơn thì cấu hình dịch vụ thay bằng `<NHÀ_CUNG_CẤP>\|<giá trị loại hóa đơn>` và chọn khóa tài khoản theo nhà cung cấp | E48 |
| 5 | Kiểm tra đầu vào (mục 5) | E50 |
| 6 | Nhà cung cấp = đoạn đầu của cấu hình dịch vụ khi tách theo `\|`; không thuộc danh sách thì ném lỗi | E51 |
| 7 | Gọi nhà cung cấp theo thao tác (tạo, hủy, chuyển đổi, lấy link, đính kèm bảng kê, …) | E44, E49 |
| 8 | Tạo thành công và bật cấu hình gửi Zalo: gửi hóa đơn | E49 |
| 9 | Thất bại: gom thông điệp, đánh dấu cần phát hành lại, hỏi người dùng | E53 |
| 10 | Thành công: ghi mã hóa đơn, hệ thống, số thứ tự, thời gian, mã tra cứu, người phát hành về giao dịch; ghi lỗi thì báo riêng | E53 |

Kênh theo nhà cung cấp (E52): VNPT và BKAV dùng SOAP qua thư viện riêng (`Inventec.Common.ElectronicBill`, `Inventec.Common.EHoaDon`). Viettel, MISA, MOIT, SoftDreams dùng REST qua thư viện riêng. CyberBill, M-Invoice, MobiFone, VNInvoice, SafeCert, CTO, Bạch Mai dùng REST gọi trực tiếp trong bộ xử lý; Bạch Mai có dùng thêm kênh chuẩn.

### 3.7 QR thanh toán và BankHub

| Hành vi | Bằng chứng |
|---------|-----------|
| Đầu vào: cấu hình hệ thống, cấu hình ứng dụng, mã giao dịch, số tiền, nội dung, thông tin người trả; kết quả: thông điệp, dữ liệu QR. Bắt buộc có cấu hình hệ thống, mã giao dịch và số tiền > 0; nếu không trả "Dữ liệu đầu vào không hợp lệ" | E57, E58 |
| Ngân hàng hỗ trợ: BIDV, VietinBank, PVCB, LPBank (và loại DYNAMIC dùng cho khóa mẫu in) | E57, E58 |
| Chuỗi QR theo chuẩn EMVCo dạng TLV | E59 |
| Với BIDV và PVCB, nếu cấu hình có `GenQrMethod = OPEN_API` thì xin ảnh/chuỗi QR từ backend chính qua kênh chuẩn; nếu không thì sinh cục bộ từ số tiền, mã yêu cầu thanh toán, nội dung = mã điều trị | E60, E61 |
| Mẫu in QR chọn theo ngân hàng; AGR dùng mẫu của LPBank | E62 |
| BankHub: đăng nhập OAuth2 có PKCE trong trình duyệt nhúng, lưu và đọc token ủy quyền qua backend chính | E63, E64 |

### 3.8 Dịch vụ cục bộ qua net.tcp

Client có 9 điểm cuối dịch vụ cục bộ, tất cả trỏ về máy trạm (E65). Thiết bị thật (đầu đọc thẻ, POS, máy in nhãn, vân tay, ký) do chương trình cục bộ điều khiển.

| Hợp đồng | Mục đích |
|----------|----------|
| `CRMRequest.ICRMRequest` | Yêu cầu CRM |
| `CallPatientService.ICallPatient` | Gọi bệnh nhân |
| `CheckHeinCardService.ICheckHeinCard` | Kiểm tra thẻ BHYT |
| `TransactionService.ITransaction` | Nạp/hủy tiền thẻ |
| `FingerprintService.IFingerprint` | Vân tay |
| `BartenderPrintService.IPrintService` | In nhãn |
| `ServiceSign.ISignProcessor` | Ký |
| `ConnectService.IServiceConnect` | Kết nối thiết bị |
| `PaxSv.IService1` | Máy POS |

Luồng nạp tiền thẻ khi tạm ứng (E68–E71):

| Bước | Hành vi |
|------|---------|
| 1 | Kiểm tra giao dịch tạm ứng ở backend chính |
| 2 | Gọi dịch vụ cục bộ nạp tiền thẻ; mã kết quả phải là `00`, nếu không thì ánh xạ mã lỗi thẻ hoặc báo "Kiểm tra lại phần mềm kết nối thiết bị" |
| 3 | Thành công: gắn mã thẻ, mã giao dịch thẻ, thời gian vào giao dịch rồi lưu ở backend chính |
| 4 | Lưu backend thất bại: gọi hủy giao dịch thẻ |

Luồng POS (E70, E72):

| Bước | Hành vi |
|------|---------|
| 1 | Nếu chưa có tiến trình dịch vụ POS thì khởi chạy chương trình cục bộ |
| 2 | Dựng yêu cầu {số tiền, mã hóa đơn ngẫu nhiên 20 ký tự, người tạo} → JSON → UTF-8 → Base64 |
| 3 | Gọi bán; mã phản hồi `00` thì lưu số thẻ che, chủ thẻ, số hóa đơn POS và nguyên JSON kết quả vào giao dịch; khác `00` thì báo mã lỗi |

Đọc thẻ chạm khi tiếp đón: client mở một dịch vụ nghe trên máy trạm ở luồng riêng và đăng ký hàm nhận dữ liệu thẻ (E73).

### 3.9 Thiết bị

**Terminal cổng COM có bắt tay (E75–E81).** Khung tin: `$$$` + nội dung + `%%%`. Nội dung: `<mã tin>,<lệnh>,<tham số>` kèm checksum, mã hóa TripleDES bằng khóa phiên khi đã có khóa.

```mermaid
sequenceDiagram
    autonumber
    participant CL as Client
    participant TB as Terminal (COM)
    participant TOS as Backend TOS
    CL->>TB: Mở cổng, gửi WHO
    TB-->>CL: WHO kèm mã terminal
    CL->>CL: Sinh khóa ngẫu nhiên 24 ký tự
    CL->>TOS: Kết nối terminal (mã connector, mã terminal, khóa)
    TOS-->>CL: Giấy phép mã hóa, khóa mã hóa
    CL->>CL: Đặt khóa phiên
    CL->>TB: CONNECT (giấy phép, khóa)
    TB-->>CL: READCARD khi có thẻ
```

| Hành vi | Bằng chứng |
|---------|-----------|
| Lệnh: `WHO`, `CONNECT`, `OPEN`, `DISCONNECT`, `READCARD`; mã thành công `0` | E76 |
| Lỗi mở cổng: cổng đã bị thiết bị khác chiếm, hoặc chưa cắm thiết bị | E77 |
| Nhận tin: giải mã, kiểm checksum, tách theo `,`; `READCARD` gọi hàm nhận thẻ, còn lại định tuyến theo mã tin | E77 |
| Timeout gửi tin mặc định 15000 ms | E81 |
| Bộ đệm nhận gom tới khi gặp footer rồi bỏ header/footer | E83 |

**Đầu đọc mã vạch COM (E84).** Mặc định 9600 baud, 8 bit; bật DTR/RTS. Mỗi mã kết thúc bằng CR, LF hoặc TAB; bỏ ký tự điều khiển, cắt khoảng trắng.

**Màn hình QR IPOS (E86–E89).** Ba cách gửi: dịch vụ cục bộ, cổng COM, hoặc SDK đóng. Qua COM, khung là `MF` + độ dài 4 chữ số + JSON + `ED`. Lệnh QR `{"C":"03","A":"<số tiền>","D":"<chuỗi QR>"}`, lệnh chữ `{"C":"04","T":"<nội dung>"}`. Qua dịch vụ cục bộ, kênh lỗi thì kết nối lại một lần.

**Sinh ảnh mã vạch (E85).** Mã hóa chuỗi theo loại mã vạch, trả về ảnh, cục bộ.

**Bảng ký (E21).** Chọn thiết bị và bật/tắt theo người dùng; điều khiển thiết bị nằm trong thư viện ký đóng.

**Máy xét nghiệm (E90).** Trong workspace không thấy mã nối trực tiếp máy xét nghiệm. Kết quả máy đi qua backend LIS; client đọc, trả kết quả và cập nhật barcode qua kênh chuẩn.

### 3.10 Lưu trữ file

| Thao tác | Hành vi | Bằng chứng |
|----------|---------|-----------|
| Upload | POST multipart (trường `file`) tới đường dẫn upload, tham số `keepOriginalFileName`; header mã client và vị trí lưu; không gửi token phiên. Thành công trả danh sách {tên gốc, đường dẫn}; lỗi ném ngoại lệ kèm mã HTTP | E92, E93 |
| Download | Đường dẫn bắt đầu bằng `/` hoặc `\`: GET thẳng base + đường dẫn. Ngược lại: POST gói tham số gửi với dữ liệu là đường dẫn, nhận mảng byte JSON | E94 |
| Delete | POST gói tham số gửi, đọc cờ thành công trong envelope | E95 |
| PACS | Ảnh CĐHA tải qua base URL lưu trữ file riêng cho PACS | E96, E97 |

Vị trí lưu là chuỗi do module tự đặt (mã điều trị, thư mục file đã ký, mẫu báo cáo) (E97). Chứng thư HTTPS: cùng hành vi đã ghi ở [04 mục 7](04-backend-communication.md#7-điểm-gắn-nền-tảng-và-lưu-ý-khi-chuyển-đổi) (E93).

### 3.11 Giọng nói

| Hành vi | Bằng chứng |
|---------|-----------|
| Đọc câu gọi bệnh nhân bằng cách ghép nhiều file âm thanh theo từ, phát tuần tự | E100 |
| Mỗi từ được cache thành file trong thư mục giọng nói; thiếu thì tải từ dịch vụ TTS rồi đổi sang định dạng phát được | E99, E100 |
| Loại dịch vụ theo cấu hình L5: 1 Google, 2 FPT, còn lại dịch vụ mặc định | E100, E101 |
| Lệnh giọng nói: thu micro 16000 Hz, mono, 2 byte/mẫu, khối 500 ms, gửi tới dịch vụ nhận dạng (mặc định VAIS), nhận văn bản lệnh | E103–E106 |

### 3.12 DICOM

Mở trình xem DICOM ngoài như một tiến trình riêng, danh sách file nối bằng `####@####`. Đọc thẻ DICOM của file để lấy định danh ảnh (E107, E108). Ảnh lấy từ dịch vụ PACS qua biến thể thô và từ lưu trữ file PACS (E109, E96).

### 3.13 Tờ khai y tế

Chuỗi QR phải có đúng 3 phần, phần đầu là `user`. Client đăng ký phiên với dịch vụ tờ khai, rồi lấy danh sách tờ khai của người dùng đó (E110, E111).

## 4. Contract dữ liệu / giao diện

### 4.1 Cổng BHYT

Đầu vào kiểm tra (E2):

| Trường | Ý nghĩa |
|--------|---------|
| Dữ liệu thẻ | Xem 4.2 |
| Cờ chuyển focus, cờ kiểm tra khi đổi | Điều khiển màn hình gọi |
| Địa chỉ bệnh nhân | Dùng đối chiếu địa chỉ |
| Thời điểm chỉ định | Dùng đối chiếu hạn thẻ |
| Cờ đọc từ QR | Bật giải mã hex họ tên |
| Cờ hiện thông điệp | Tắt thì dùng mã kết quả giả |

Yêu cầu gửi cổng (E2): `maThe`, `ngaySinh`, `hoTen`, `hoTenCb`, `cccdCb`, kèm `<tài khoản>`, `<mật khẩu>`, `<địa chỉ cổng>`, `<tùy chọn địa chỉ>`.

Kết quả trả màn hình (E6): kết quả tra thẻ, dữ liệu thẻ, cờ hỏi đổi hạn thẻ, cờ đến ngày, cờ khác địa chỉ, cờ thành công không thông báo, cờ thông tin người dùng khác cổng, cờ dùng thẻ mới, chi tiết lần khám.

Mã kết quả (E1, E2):

| Mã | Nguồn | Ý nghĩa ở client |
|----|-------|------------------|
| `000` | Cổng | Thẻ hợp lệ |
| `003`, `004` | Cổng | Các mã cổng mà client xử lý riêng |
| `9999` | Client | Thành công, không cần thông báo |
| `8888` | Client | Có lịch sử kiểm tra thẻ |

Cấu hình cổng (E5):

| Khóa | Nội dung |
|------|---------|
| `HIS.CHECK_HEIN_CARD.BHXH.LOGIN.USER_PASS` | `<tài khoản>:<mật khẩu>` |
| `HIS.CHECK_HEIN_CARD.BHXH__ADDRESS` | `<địa chỉ cổng>` |
| `HIS.CHECK_HEIN_CARD.BHXH__ADDRESS__OPTION` | `<tùy chọn>` |
| `HIS.CHECK_HEIN_CARD.BHXH__API` | `<cổng chính>\|<họ tên cán bộ>\|<CCCD cán bộ>\|<cổng phụ>` |

### 4.2 QR BHYT và CCCD

QR BHYT, tách theo `|` (E14, E15):

| Vị trí | Trường |
|--------|--------|
| 0 | Số thẻ |
| 1 | Họ tên (hex UTF-8) |
| 2 | Ngày sinh |
| 3 | Giới tính |
| 4 | Địa chỉ (hex UTF-8) |
| 5 | Mã nơi đăng ký (bỏ `-`, `–`, khoảng trắng) |
| 6, 7 | Từ ngày, đến ngày |
| 8 | Ngày cấp |
| 9 | Mã quản lý BHXH |
| 10 | Tên cha/mẹ |
| 11 | Mã nơi sống |
| 12 | Thời điểm đủ 5 năm liên tục |

Ngày được bổ sung số 0 cho đủ định dạng. Thiếu trường thì trả đối tượng điền dở, không báo lỗi (E14).

QR CCCD, tách theo `|`, phải có ít nhất 7 trường và trường đầu toàn chữ số (E16):

| Vị trí | Trường |
|--------|--------|
| 0 | Số CCCD |
| 1 | Số CMND cũ |
| 2 | Họ tên |
| 3 | Ngày sinh (4, 6 hoặc 8 ký tự) |
| 4 | Giới tính |
| 5 | Địa chỉ |
| 6 | Ngày cấp |

### 4.3 Ký số

Chế độ của mẫu in liên quan EMR (E22): xem tài liệu, ký ngay, ký và in ngay, tạo tài liệu, ký rồi xem trước khi in. Mẫu in có cờ ký số riêng (E23).

Đầu vào ký (E19):

| Nhóm | Trường |
|------|--------|
| Định danh | mã điều trị, mã tài liệu, tên tài liệu, mã loại mẫu in, mã nghiệp vụ |
| Ngữ cảnh | phòng, khoa, mã nơi khám chữa bệnh BHYT, cờ ngoài điều trị |
| Phiên | chuỗi `<ACS>\|<EMR>\|<FSS>\|<token>\|<tên đăng nhập>\|<tên người dùng>\|<HPS>` |
| Hành vi | cờ ký, cờ chỉ in nội dung, kiểu ký, đóng sau khi ký |
| Bảng ký | cờ dùng bảng ký, tên thiết bị, hàm chọn thiết bị |
| Hàm gọi lại | mở cấu hình tài liệu, đăng ký chứng thư bệnh nhân |

### 4.4 MIMS

Cấu hình máy trạm (L2, E29): `MIMS.Username`, `MIMS.Password`, `MIMS.CDS.ApiUrl`, `MIMS.VNContra.ApiUrl`, `MIMS.Resource.BasePath`, `MIMS.StyleSheet.File`. Thiếu khóa nào thì ném lỗi "Thiếu cấu hình bắt buộc".

Cấu hình toàn viện (L5, E40):

| Khóa | Ý nghĩa |
|------|---------|
| `HIS.Desktop.Plugins.AssignPrescription.ConnectDrugInterventionInfo` | `2` = bật kiểm tra MIMS |
| `HIS.Desktop.Mims.IsCheckPregnancyLactation` | Bật kiểm tra thai kỳ, cho con bú |
| `HIS.Desktop.Mims.InteractionScopeOption` | 1 đơn hiện tại, 2 hồ sơ điều trị, 3 bệnh nhân |
| `HIS.Desktop.Mims.PreviousPrescriptionDayRange` | Số ngày nhìn lại, mặc định 30 |
| `HIS.Desktop.Mims.CrossPrescriptionRequestMode` | Chế độ đối chiếu chéo đơn |

Yêu cầu XML (E34):

```xml
<Request>
  <Interaction>
    <Prescribing><Product reference="<guid>"/></Prescribing>
    <Prescribed><GenericItem reference="<guid>"/></Prescribed>
    <HealthIssueCodes><HealthIssueCode code="<ICD>" codeType="ICD10"/></HealthIssueCodes>
    <References/>
    <DuplicateTherapy checkSameDrug="true"/>
  </Interaction>
  <PatientProfile>...</PatientProfile>
</Request>
```

Phần tử tham chiếu có thể là `Product`, `GGPI` hoặc `GenericItem` (E34).

Nhật ký tương tác (E33, E36, E41):

| Trường | MIMS | Chống chỉ định VN |
|--------|------|-------------------|
| `MODULE_TYPE` | 4 | 5 |
| `REQUEST_TYPE` | `INTERACTION` | — |
| Mức nặng cao nhất | theo kết quả MIMS | `CONTRAINDICATED` khi mức chứa "Chống chỉ định" |
| Liên kết | ID điều trị, bệnh nhân, yêu cầu dịch vụ, phiếu xuất gắn sau khi lưu đơn | như trên |

### 4.5 Hóa đơn điện tử

Thao tác (E44): `CREATE_INVOICE`, `GET_INVOICE_LINK`, `DELETE_INVOICE`, `CANCEL_INVOICE`, `CONVERT_INVOICE`, `CREATE_INVOICE_DATA`, `GET_INVOICE_INFO`, `GET_INVOICE_SHOW`, `REPLACE_INVOICE`, `RESEARCH_INVOICE`, `ATTACH_BORDEREAU`.

Nhà cung cấp (E43): `VNPT`, `VIETSENS`, `BKAV`, `VIETEL`, `MOIT`, `SODR`, `MISA`, `SAFECERT`, `CTO_PROXY`, `BACH_MAI`, `MOBIFONE`, `CYBERBILL`, `MINVOICE`, `VNINVOICE`. Lưu ý mã Viettel viết là `VIETEL`.

Mã thuế suất (E43): 1 = 0%, 2 = 5%, 3 = 10%, 4 = không chịu thuế, 5 = không kê khai nộp thuế, 6 = khác.

Đầu vào (E46):

| Nhóm | Trường |
|------|--------|
| Tiền | phương thức thanh toán, tiền tệ, tỉ giá, chiết khấu, tỉ lệ chiết khấu, số tiền |
| Hóa đơn | mã đối tác, loại hóa đơn, mẫu số, ký hiệu, số thứ tự, mã hóa đơn, số hóa đơn điện tử |
| Giao dịch | giao dịch, danh sách giao dịch, mã giao dịch, thời gian, chi nhánh |
| Hủy | thời gian, lý do, người hủy |
| Nghiệp vụ | hồ sơ điều trị kèm viện phí, dịch vụ, dịch vụ đã thanh toán, đối tượng gần nhất |
| Đính kèm | tên file, nội dung base64, cờ ký file đính kèm |

Kết quả (E45): cờ thành công, mã hóa đơn, hệ thống, thông điệp, link, số thứ tự, người phát hành, mã tra cứu, thời gian, nội dung PDF, ID hóa đơn theo chuẩn 68, trạng thái.

Ghi ngược về giao dịch (E53): `EinvoiceLoginname`, `InvoiceCode`, `InvoiceSys`, `EinvoiceNumOrder`, `EInvoiceTime`, `Id`, `InvoiceLookupCode` gửi tới `api/HisTransaction/UpdateInvoiceInfo`.

Cấu hình (E47, E48): nhà cung cấp `HIS.DESKTOP.LIBRARY.ELECTRONIC_BILL.CONFIG` (L5) dạng `<NHÀ_CUNG_CẤP>\|<tham số>`; tài khoản `CONFIG_KEY__HIS_DESKTOP__ELECTRONIC_BILL__ACCOUNT` và biến thể theo nhà cung cấp (L7); gửi Zalo `HIS.DESKTOP.LIBRARY.ELECTRONIC_BILL.SEND_ZALO` (L5); mẫu `HIS.Desktop.Plugins.Library.ElectronicBill.Template`.

### 4.6 Dữ liệu dịch vụ cục bộ

| Đối tượng | Trường | Bằng chứng |
|-----------|--------|-----------|
| Chủ thẻ | mã thẻ ngân hàng, danh sách BHYT, mã thẻ, số thẻ, người, mã dịch vụ | E66 |
| BHYT | địa chỉ, số thẻ, từ ngày, mã nơi sống, mã và tên nơi khám chữa bệnh, đến ngày | E66 |
| Bán | mã bán, số tiền, danh sách mã dịch vụ | E66 |
| Kết quả bán | số tiền, khóa kiểm toán, mã truy vết, phí, mã kết quả cổng thanh toán, mã kết quả, số dư, mã dịch vụ | E66 |
| Yêu cầu POS | số tiền, mã hóa đơn, người tạo (JSON → Base64) | E70 |
| Kết quả POS | mã phản hồi, số thẻ che, chủ thẻ, số hóa đơn | E70 |

### 4.7 Khung tin thiết bị

| Thiết bị | Khung | Bằng chứng |
|----------|-------|-----------|
| Terminal TOS | `$$$` + `<mã tin>,<lệnh>,<tham số>` + checksum (mã hóa khi có khóa phiên) + `%%%` | E76, E78 |
| CONNECT | `<mã tin>,CONNECT,<giấy phép mã hóa>,<khóa mã hóa>` | E79 |
| Kết nối terminal (TOS) | gửi mã connector, mã terminal, khóa; nhận giấy phép và khóa đã mã hóa | E80 |
| Mã vạch | chuỗi ASCII kết thúc CR/LF/TAB | E84 |
| IPOS qua COM | `MF` + `NNNN` + JSON + `ED`; phản hồi thành công `{"C":"03","R":"00"}ED` | E87 |

Tham số cổng COM (L2, E82): `PortConfig.BaudRate`, `PortConfig.Parity`, `PortConfig.StopBits`, `PortConfig.Handshake`, `PortConfig.DataBits`, `PortConfig.PortName`. Terminal: `Tos.Connector.Code`, `Cos.SendToDevice.TimeOut` (E81).

### 4.8 Lưu trữ file

| Mục | Giá trị | Bằng chứng |
|-----|---------|-----------|
| Khóa cấu hình | `fss.uri.base`, `fss.uri.upload`, `fss.uri.delete`, `fss.uri.download`, `fss.StorageMode`, `fss.timeout` | E91 |
| Đường dẫn mặc định | xóa `api/File/Delete`, tải `api/File/Download` | E91 |
| Header | `fss-client-code`, `fss-file-store-location` | E91 |
| Bắt buộc | `fss.timeout` phải là số nguyên, thiếu thì lỗi khởi tạo | E91 |
| Kết quả upload | danh sách {`OriginalName`, `Url`} | E92 |

## 5. Quy tắc và bất biến

| # | Quy tắc | Bằng chứng |
|---|---------|-----------|
| R1 | Tra cổng BHYT chỉ khi chế độ tự kiểm tra > 0 và có đủ họ tên, ngày sinh, số thẻ | E2 |
| R2 | Điều kiện gọi cổng là HOẶC: chỉ cần một trong tài khoản, mật khẩu, địa chỉ khác rỗng | E2 |
| R3 | Nút lưu bị khóa trong lúc tra cổng và luôn được mở lại sau khi có kết quả | E2 |
| R4 | `9999` và `8888` là mã do client gán, không được gửi đi hoặc coi là mã cổng | E2 |
| R5 | Khối "lịch sử kiểm tra thẻ" chỉ xử lý khi lịch sử khám chuẩn cũ khác rỗng, ở cả ba luồng tra (thẻ, chi tiết, CCCD) | E2, E4 |
| R6 | Chuỗi quét được phân loại theo đúng thứ tự ở 3.3; CCCD được ưu tiên trước BHYT | E17 |
| R7 | "Ký ngay" chỉ khi mọi người ký mẫu yêu cầu đều có trong danh sách người ký đang hoạt động | E25 |
| R8 | Kiểm tra MIMS chỉ chạy khi cờ kết nối bằng đúng chuỗi `2`; lỗi kết nối hay ngoại lệ không chặn lưu đơn | E32, E39 |
| R9 | Nhật ký tương tác chỉ ghi khi có cảnh báo (`HAS_ALERT > 0`) và sau khi lưu đơn thành công | E41 |
| R10 | Hóa đơn: thiếu cấu hình nhà cung cấp là lỗi; thiếu tài khoản là lỗi trừ SafeCert; tạo hóa đơn phải có giao dịch; danh sách giao dịch phải cùng một hồ sơ điều trị ("Các giao dịch không cùng hồ sơ điều trị") | E50 |
| R11 | Nhà cung cấp hóa đơn quyết định bởi đoạn đầu cấu hình dịch vụ; giá trị lạ là lỗi | E51 |
| R12 | Không phát hành hóa đơn ngay khi thanh toán bằng QR | E53 |
| R13 | Phát hành thất bại không hủy giao dịch đã tạo; người dùng được hỏi phát hành lại | E53 |
| R14 | QR ngân hàng: số tiền phải > 0 và có mã giao dịch | E57 |
| R15 | Dịch vụ thẻ trả `00` mới là thành công; giao dịch backend thất bại thì phải hủy giao dịch thẻ | E69, E71 |
| R16 | Terminal phải bắt tay WHO → kết nối TOS → CONNECT trước khi tin khác được mã hóa | E78, E80 |
| R17 | Upload file không mang token phiên; quyền dựa trên mã client và vị trí lưu | E92 |
| R18 | Tham số khóa FSS `fss.timeout` là bắt buộc | E91 |
| R19 | File âm thanh đã tải được dùng lại, không tải lại | E100 |

## 6. Hiện thực hiện tại (C#)

### 6.1 Cổng BHYT và QR

| Mã | Khẳng định | Nguồn |
|----|-----------|-------|
| E1 | Lớp và hằng mã kết quả cổng, cán bộ lấy từ cấu hình | `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:37`, `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:39`, `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:44` |
| E2 | Luồng `Check`: khóa chế độ 133, trường bắt buộc 136–148, danh sách trắng 150, mã giả 158, khóa nút 165, dựng yêu cầu 172–184, điều kiện HOẶC 187–197, lỗi đăng ký phiên 199–209, cổng phụ 469–490, khối B 513–517, `8888` 587, kết thúc 596–623, `LoadDataOld` 641–819 | `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:128`, `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:187`, `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:469`, `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:513`, `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:601`, `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:717` |
| E3 | Danh sách trắng | `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:80`, `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:88` |
| E4 | Chi tiết lần khám và tra theo CCCD (khối B ở 1368) | `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:838`, `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:1072`, `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HeinGOVManager.cs:1368` |
| E5 | Khóa cấu hình cổng và cách tách giá trị | `HIS/Plugins/HIS.Desktop.Plugins.Library.RegisterConfig/BHXHLoginCFG.cs:30`, `HIS/Plugins/HIS.Desktop.Plugins.Library.RegisterConfig/BHXHLoginCFG.cs:49` |
| E6 | Đối tượng kết quả trả màn hình | `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/ResultDataADO.cs:28` |
| E7 | DLL cổng BHXH tham chiếu qua HintPath ngoài workspace | `HIS/Plugins/HIS.Desktop.Plugins.Library.CheckHeinGOV/HIS.Desktop.Plugins.Library.CheckHeinGOV.csproj:45` |
| E8 | Chế độ tự kiểm tra hạn thẻ (L7) | `HIS/Plugins/HIS.Desktop.Plugins.Library.RegisterConfig/AppConfigs.cs:44`, `HIS/Plugins/HIS.Desktop.Plugins.Library.RegisterConfig/AppConfigs.cs:76` |
| E9 | Cờ cảnh báo lịch sử thẻ không hợp lệ (L5) | `HIS/Plugins/HIS.Desktop.Plugins.Library.RegisterConfig/HisConfigCFG.cs:125` |
| E14 | Đọc QR BHYT | `Common/Inventec.Common/Inventec.Common.QrCodeBHYT/ReadQrCodeHeinCard.cs:70`, `Common/Inventec.Common/Inventec.Common.QrCodeBHYT/ReadQrCodeHeinCard.cs:92` |
| E15 | Trường dữ liệu thẻ | `Common/Inventec.Common/Inventec.Common.QrCodeBHYT/HeinCardData.cs:24` |
| E16 | Đọc và nhận dạng QR CCCD | `Common/Inventec.Common/Inventec.Common.QrCodeCCCD/ReadQrCodeCCCD.cs:28`, `Common/Inventec.Common/Inventec.Common.QrCodeCCCD/ReadQrCodeCCCD.cs:75` |
| E17 | Thứ tự phân loại chuỗi quét | `UC/HIS.UC.UCPatientRaw/UCPatientRaw__ReadDataByQRCode.cs:54`, `UC/HIS.UC.UCPatientRaw/UCPatientRaw__ReadDataByQRCode.cs:68` |

Nơi khởi tạo bộ kiểm tra thẻ: các module CallPatientTypeAlter, ExecuteRoom, Register, RegisterV2, RegisterExamKiosk, TreatmentFinish và `UC/HIS.UC.UCPatientRaw` (tìm `new HeinGOVManager`). Lớp cấu hình cổng có bản sao ở nhiều plugin (Register, RegisterV2, RegisterV3, RegisterExamKiosk, CallPatientTypeAlter, CheckInfoBHYT, TreatmentList).

### 6.2 Ký số và EMR

| Mã | Khẳng định | Nguồn |
|----|-----------|-------|
| E18 | Bộ sinh EMR | `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:38` |
| E19 | Kiểu ký, mở cấu hình tài liệu, dựng đầu vào, chuỗi phiên (77), log đầu vào (119), đăng ký chứng thư (123) | `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:48`, `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:68`, `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:77`, `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:81`, `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:101`, `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:147` |
| E20 | Khóa kiểu ký và ẩn thông tin ký (L5) | `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/HisConfigCFG.cs:30` |
| E21 | Trạng thái nhớ theo người dùng: đóng sau ký, dùng bảng ký, tên thiết bị | `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:277`, `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:300`, `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:368`, `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:399` |
| E22 | Chế độ xem trước liên quan EMR | `MPS/MPS.ProcessorBase/PrintConfig.cs:26` |
| E23 | Cờ ký số của mẫu in | `MPS/MPS.ProcessorBase/Core/ProcessorBase.cs:149` |
| E24 | Nhánh chế độ, xem EMR, ký ngay, ký và in | `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:380`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1390`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1436`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1463`, `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1490` |
| E25 | Kiểm tra người ký | `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1663` |
| E26 | Plugin EMR chỉ đọc/ghi backend EMR | `HIS/Plugins/EMR.Desktop.Plugins.EmrSign/FormEmrSign.cs:216`, `HIS/Plugins/EMR.Desktop.Plugins.EmrSign/FormEmrSign.cs:228`; tương tự ở EmrSignDocumentList, EmrSignerFlow, EmrSignTemplate, HIS.Desktop.Plugins.EmrSigner |
| E27 | Thư viện ký `Inventec.Common.SignLibrary` là DLL ngoài workspace | Khoảng trống bằng chứng |

### 6.3 MIMS

| Mã | Khẳng định | Nguồn |
|----|-----------|-------|
| E28 | Thư mục tích hợp | `HIS/HIS.Desktop.MIMS.Integration/` |
| E29 | Khóa L2 và lỗi thiếu khóa | `HIS/HIS.Desktop.MIMS.Integration/Core/MimsConfig.cs:9`, `HIS/HIS.Desktop.MIMS.Integration/Core/MimsConfig.cs:39` |
| E30 | POST XML, TLS 1.2, xác thực, timeout 15000 ms, tham số form, phân loại lỗi kết nối | `HIS/HIS.Desktop.MIMS.Integration/Core/MimsClient.cs:24`, `HIS/HIS.Desktop.MIMS.Integration/Core/MimsClient.cs:47`, `HIS/HIS.Desktop.MIMS.Integration/Core/MimsClient.cs:56`, `HIS/HIS.Desktop.MIMS.Integration/Core/MimsClient.cs:60`, `HIS/HIS.Desktop.MIMS.Integration/Core/MimsClient.cs:100` |
| E31 | `Check`: ánh xạ, không thuốc, gửi, timeout, phản hồi lỗi, chuyển HTML, lọc | `HIS/HIS.Desktop.MIMS.Integration/Modules/DrugHealthService.cs:87`, `HIS/HIS.Desktop.MIMS.Integration/Modules/DrugHealthService.cs:108`, `HIS/HIS.Desktop.MIMS.Integration/Modules/DrugHealthService.cs:130`, `HIS/HIS.Desktop.MIMS.Integration/Modules/DrugHealthService.cs:137`, `HIS/HIS.Desktop.MIMS.Integration/Modules/DrugHealthService.cs:153`, `HIS/HIS.Desktop.MIMS.Integration/Modules/DrugHealthService.cs:173` |
| E32 | `CheckAndAlert`: hộp thoại, kiểm tra VN, lỗi, không chặn khi ngoại lệ | `HIS/HIS.Desktop.MIMS.Integration/Modules/DrugHealthService.cs:228`, `HIS/HIS.Desktop.MIMS.Integration/Modules/DrugHealthService.cs:254`, `HIS/HIS.Desktop.MIMS.Integration/Modules/DrugHealthService.cs:288`, `HIS/HIS.Desktop.MIMS.Integration/Modules/DrugHealthService.cs:314`, `HIS/HIS.Desktop.MIMS.Integration/Modules/DrugHealthService.cs:326` |
| E33 | Dựng nhật ký MIMS | `HIS/HIS.Desktop.MIMS.Integration/Modules/DrugHealthService.cs:332` |
| E34 | Dựng XML yêu cầu | `HIS/HIS.Desktop.MIMS.Integration/Core/MimsRequestBuilder.cs:19`, `HIS/HIS.Desktop.MIMS.Integration/Core/MimsRequestBuilder.cs:146`, `HIS/HIS.Desktop.MIMS.Integration/Core/MimsRequestBuilder.cs:219` |
| E35 | Ánh xạ thuốc sang mã MIMS | `HIS/HIS.Desktop.MIMS.Integration/Core/BaseService.cs:23`, `HIS/HIS.Desktop.MIMS.Integration/Core/BaseService.cs:69`, `HIS/HIS.Desktop.MIMS.Integration/Core/BaseService.cs:86` |
| E36 | Chống chỉ định VN và nhật ký | `HIS/HIS.Desktop.MIMS.Integration/Core/BaseService.cs:179`, `HIS/HIS.Desktop.MIMS.Integration/Core/BaseService.cs:284` |
| E37 | Biến đổi XSLT cho phép script | `HIS/HIS.Desktop.MIMS.Integration/Core/MimsResponseTransformer.cs:27` |
| E38 | Kết quả hộp thoại cảnh báo | `HIS/HIS.Desktop.MIMS.Integration/View/WebViewHelper.cs:87` |
| E39 | Cổng chặn khi lưu đơn và điểm gọi | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription.cs:2629`, `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription.cs:14228`, `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription.cs:14281` |
| E40 | Khóa L5 MIMS và phạm vi | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/Config/HisConfigCFG.cs:123`, `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/Config/HisConfigCFG.cs:463`, `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/Config/HisConfigCFG.cs:472` |
| E41 | Ghi nhật ký sau lưu đơn | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__Save.cs:1262` |
| E42 | Module kê đơn khác cũng ghi nhật ký (CLS, Kidney, YHCT) | `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionCLS/AssignPrescription/frmAssignPrescription__Save.cs:451`, `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionKidney/AssignPrescription/frmAssignPrescription__Save.cs:300`, `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionYHCT/AssignPrescription/frmAssignPrescription__Save.cs:1010` |

### 6.4 Hóa đơn điện tử và thanh toán

| Mã | Khẳng định | Nguồn |
|----|-----------|-------|
| E43 | Nhà cung cấp và mã thuế | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/Base/ProviderType.cs:28`, `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/Base/ProviderType.cs:52` |
| E44 | Thao tác | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/Base/ElectronicBillType.cs:28` |
| E45 | Kết quả | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/Base/ElectronicBillResult.cs:26` |
| E46 | Đầu vào | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/Base/ElectronicBillDataInput.cs:27` |
| E47 | Khóa tài khoản (L7) và nhà cung cấp, Zalo, mẫu (L5) | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/Config/SdaConfigKey.cs:28`, `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/Config/HisConfigCFG.cs:32`, `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/Config/HisConfigCFG.cs:39`, `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/Config/HisConfigCFG.cs:56` |
| E48 | Chọn cấu hình dịch vụ và tài khoản, ghi đè theo loại hóa đơn | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ElectronicBillProcessor.cs:139`, `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ElectronicBillProcessor.cs:144` |
| E49 | `Run`: kiểm tra, chọn bộ xử lý, gọi, gửi Zalo | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ElectronicBillProcessor.cs:129`, `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ElectronicBillProcessor.cs:216`, `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ElectronicBillProcessor.cs:264` |
| E50 | Kiểm tra đầu vào | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ElectronicBillProcessor.cs:619` |
| E51 | Xác định nhà cung cấp | `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ElectronicBillProcessor.cs:674` |
| E52 | Thư viện theo nhà cung cấp | `Common/Inventec.Common/Inventec.Common.ElectronicBill/` |
| E53 | Tạo giao dịch, phát hành, ghi ngược, phát hành lại | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__Button.cs:1660`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__Button.cs:1706`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__Button.cs:1714`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__Button.cs:1731`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__Button.cs:1741` |
| E54 | Dựng đầu vào phát hành | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__Button.cs:3864`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__Button.cs:3884` |
| E55 | Thao tác khác: chuyển đổi, lấy link, đính kèm bảng kê | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__Button.cs:2157`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__Button.cs:2369`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/frmTransactionBill__Plus__AttachBordereau.cs:129` |
| E56 | URI tạo giao dịch thanh toán | `HIS/Plugins/HIS.Desktop.Plugins.TransactionBill/Config/UriStores.cs:28` |
| E57 | Kiểm tra đầu vào và chọn ngân hàng | `Common/Inventec.Common/Inventec.Common.BankQrCode/BankQrCodeProcessor.cs:39`, `Common/Inventec.Common/Inventec.Common.BankQrCode/BankQrCodeProcessor.cs:51` |
| E58 | Loại ngân hàng, đầu vào, kết quả | `Common/Inventec.Common/Inventec.Common.BankQrCode/ProvinceType.cs:26`, `Common/Inventec.Common/Inventec.Common.BankQrCode/ADO/BankQrCodeInputADO.cs:28`, `Common/Inventec.Common/Inventec.Common.BankQrCode/ADO/ResultQrCode.cs:28` |
| E59 | Sinh chuỗi EMVCo | `Common/Inventec.Common/Inventec.Common.BankQrCode/Provider/Qrcode.cs:32`, `Common/Inventec.Common/Inventec.Common.BankQrCode/Provider/Qrcode.cs:176` |
| E60 | `OPEN_API` qua backend chính | `HIS/HIS.Desktop.Common.BankQrCode/QrCodeProcessor.cs:51`, `HIS/HIS.Desktop.Common.BankQrCode/QrCodeProcessor.cs:86` |
| E61 | Sinh cục bộ | `HIS/HIS.Desktop.Common.BankQrCode/QrCodeProcessor.cs:185` |
| E62 | Khóa mẫu in theo ngân hàng | `HIS/HIS.Desktop.Common.BankQrCode/QrCodeProcessor.cs:275` |
| E63 | OAuth2 PKCE | `HIS/Plugins/HIS.Desktop.Plugins.Library.BankHub/BankHubAuthService.cs:14` |
| E64 | Lưu/đọc token ủy quyền và cấu hình ngân hàng | `HIS/Plugins/HIS.Desktop.Plugins.Library.BankHub/BankHubProcess.cs:27`, `HIS/Plugins/HIS.Desktop.Plugins.Library.BankHub/Config/HisConfigData.cs:13` |

Module gọi bộ xử lý hóa đơn: AdjustmentTransaction, CreateTransReqQR, DebtManager, EInvoiceCreate, ElectronicBillTotal, ExamServiceReqExecute, ExpMestSaleTransactionList, HisExportMestMedicine, InvoiceCreate, InvoiceCreateForTreatment, MedicineSaleBill, MedicineVaccinBill, Transaction, TransactionBill, TransactionBillOther, TransactionBillTwoInOne, TransactionCancel, TransactionList.

### 6.5 Dịch vụ cục bộ và thiết bị

| Mã | Khẳng định | Nguồn |
|----|-----------|-------|
| E65 | 9 điểm cuối dịch vụ cục bộ, binding | `HIS/HIS.Desktop/App.config:207`, `HIS/HIS.Desktop/App.config:235` |
| E66 | Đối tượng trao đổi | `Common/Inventec.WCF/Inventec.WCF.DCO/CardOwnerDCO.cs:28`, `Common/Inventec.WCF/Inventec.WCF.DCO/BhytDCO.cs:28`, `Common/Inventec.WCF/Inventec.WCF.DCO/SaleDCO.cs:28`, `Common/Inventec.WCF/Inventec.WCF.DCO/ResultSaleDCO.cs:28` |
| E67 | Serialize và deserialize dùng mã hóa khác nhau | `Common/Inventec.WCF/Inventec.WCF.JsonConvert/JsonConvert.cs:37`, `Common/Inventec.WCF/Inventec.WCF.JsonConvert/JsonConvert.cs:45` |
| E68 | Nạp và hủy tiền thẻ | `HIS/Plugins/HIS.Desktop.Plugins.TransactionDeposit/frmTransactionDeposit.cs:1871`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionDeposit/frmTransactionDeposit.cs:1898` |
| E69 | Kiểm tra trước, mã `00`, gắn thông tin thẻ | `HIS/Plugins/HIS.Desktop.Plugins.TransactionDeposit/frmTransactionDeposit.cs:2110`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionDeposit/frmTransactionDeposit.cs:2120`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionDeposit/frmTransactionDeposit.cs:2152` |
| E70 | Nhánh POS | `HIS/Plugins/HIS.Desktop.Plugins.TransactionDeposit/frmTransactionDeposit.cs:2161`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionDeposit/frmTransactionDeposit.cs:2169`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionDeposit/frmTransactionDeposit.cs:2196`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionDeposit/frmTransactionDeposit.cs:2199` |
| E71 | Hủy giao dịch thẻ khi backend thất bại | `HIS/Plugins/HIS.Desktop.Plugins.TransactionDeposit/frmTransactionDeposit.cs:2276` |
| E72 | Khởi chạy chương trình POS cục bộ | `HIS/Plugins/HIS.Desktop.Plugins.TransactionDeposit/frmTransactionDeposit.cs:2581` |
| E73 | Dịch vụ nghe thẻ chạm khi tiếp đón | `HIS/Plugins/HIS.Desktop.Plugins.Register/Run/UCRegister__ReadCard.cs:38`, `HIS/Plugins/HIS.Desktop.Plugins.Register/Run/UCRegister__ReadCard.cs:62` |
| E74 | DLL thẻ và POS tham chiếu ngoài workspace | `HIS/Plugins/HIS.Desktop.Plugins.TransactionDeposit/HIS.Desktop.Plugins.TransactionDeposit.csproj:38`, `HIS/Plugins/HIS.Desktop.Plugins.TransactionDeposit/HIS.Desktop.Plugins.TransactionDeposit.csproj:207` |
| E75 | Thư viện kết nối terminal | `Common/Inventec.Common/Inventec.Common.ConnectDevice/` |
| E76 | Hằng khung và lệnh | `Common/Inventec.Common/Inventec.Common.ConnectDevice/Store/ConnectConstant.cs:29` |
| E77 | Mở cổng, gửi, nhận, định tuyến | `Common/Inventec.Common/Inventec.Common.ConnectDevice/ConnectToDevice.cs:83`, `Common/Inventec.Common/Inventec.Common.ConnectDevice/ConnectToDevice.cs:134`, `Common/Inventec.Common/Inventec.Common.ConnectDevice/ConnectToDevice.cs:290` |
| E78 | Bắt tay WHO | `Common/Inventec.Common/Inventec.Common.ConnectDevice/Message/Receive/ReceiveBehaviorWho.cs:40` |
| E79 | Tin CONNECT | `Common/Inventec.Common/Inventec.Common.ConnectDevice/Message/Send/SendBehaviorConnect.cs:32` |
| E80 | Dữ liệu kết nối terminal và URI TOS | `Common/Inventec.Common/Inventec.Common.ConnectDevice/Data/GetConnectTerminalInfo.cs:33`, `HIS/HIS.Desktop.ApiConsumer/TosRequestUriStore.cs:28` |
| E81 | Khóa connector và timeout | `Common/Inventec.Common/Inventec.Common.ConnectDevice/Store/Config.cs:28` |
| E82 | Khóa tham số cổng COM | `Common/Inventec.Common/Inventec.Common.Rs232/DeviceConfig.cs:30` |
| E83 | Gửi UTF-8 và đệm nhận theo footer | `Common/Inventec.Common/Inventec.Common.Rs232/Connector.cs:77`, `Common/Inventec.Common/Inventec.Common.Rs232/Connector.cs:127` |
| E84 | Đầu đọc mã vạch COM | `HIS/Plugins/HIS.Desktop.Plugins.TestConnectDeviceSample/Worker/ComPortReader.cs:28`, `HIS/Plugins/HIS.Desktop.Plugins.TestConnectDeviceSample/Worker/ComPortReader.cs:60`, `HIS/Plugins/HIS.Desktop.Plugins.TestConnectDeviceSample/Worker/ComPortReader.cs:165` |
| E85 | Sinh ảnh mã vạch | `Common/Inventec.Common/Inventec.Common.BarcodeLib/BarcodeLib.cs:304` |
| E86 | IPOS: kiểu gửi, SDK đóng | `HIS/HIS.Desktop.Common.BankQrCode/PosProcessor.cs:33`, `HIS/HIS.Desktop.Common.BankQrCode/PosProcessor.cs:46` |
| E87 | IPOS: định dạng lệnh, khung COM | `HIS/HIS.Desktop.Common.BankQrCode/PosProcessor.cs:64`, `HIS/HIS.Desktop.Common.BankQrCode/PosProcessor.cs:272` |
| E88 | IPOS qua dịch vụ cục bộ, kết nối lại | `HIS/HIS.Desktop.Common.BankQrCode/PosProcessor.cs:77`, `HIS/HIS.Desktop.Common.BankQrCode/PosProcessor.cs:224` |
| E89 | Mở IPOS | `HIS/HIS.Desktop.Common.BankQrCode/PosProcessor.cs:410` |
| E90 | Kết quả máy xét nghiệm qua backend LIS | `HIS/Plugins/LIS.Desktop.Plugins.LisMachineResult/LisMachineResult/UcLisMachineResult.cs:354`, `HIS/Plugins/LIS.Desktop.Plugins.LisMachineResult/LisMachineResult/UcLisMachineResult.cs:609` |

Chưa tìm thấy nơi khởi tạo `ConnectToDevice` trong `HIS/` và `UC/`. Module khác dùng dịch vụ cục bộ: TransactionCancel, TransactionBill, ExpMestSaleCreate, TransactionBillTwoInOne, DepositService.

### 6.6 Lưu trữ file, giọng nói, DICOM, tờ khai

| Mã | Khẳng định | Nguồn |
|----|-----------|-------|
| E91 | Khóa và header FSS | `Common/Inventec.Fss.Client/Inventec.Fss.Utility/FssConstant.cs:12` |
| E92 | Upload | `Common/Inventec.Fss.Client/Inventec.Fss.Client/FileUpload.cs:185`, `Common/Inventec.Fss.Client/Inventec.Fss.Client/FileUpload.cs:194`, `Common/Inventec.Fss.Client/Inventec.Fss.Client/FileUpload.cs:206`, `Common/Inventec.Fss.Client/Inventec.Fss.Client/FileUpload.cs:215` |
| E93 | Bỏ qua chứng thư HTTPS ở upload | `Common/Inventec.Fss.Client/Inventec.Fss.Client/FileUpload.cs:77` |
| E94 | Download | `Common/Inventec.Fss.Client/Inventec.Fss.Client/FileDownload.cs:41`, `Common/Inventec.Fss.Client/Inventec.Fss.Client/FileDownload.cs:64` |
| E95 | Delete | `Common/Inventec.Fss.Client/Inventec.Fss.Client/FileDelete.cs:53` |
| E96 | Base URL FSS cho PACS | `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:122` |
| E97 | Đối tượng kết quả upload | `Common/Inventec.Fss.Client/Inventec.Fss.Utility/FileUploadInfo.cs:11` |
| E98 | Khóa giọng nói L2 | `Common/Inventec.Speech/Inventec.Speech/SpeechServiceConstant.cs:31`, `Common/Inventec.Speech/Inventec.Speech/SpeechServiceConstant.cs:34` |
| E99 | Tải giọng và đổi định dạng | `Common/Inventec.Speech/Inventec.Speech/SpeechService.cs:37`, `Common/Inventec.Speech/Inventec.Speech/SpeechService.cs:78`, `Common/Inventec.Speech/Inventec.Speech/SpeechService.cs:89`, `Common/Inventec.Speech/Inventec.Speech/SpeechService.cs:152` |
| E100 | Phát và cache theo từ | `Common/Inventec.Speech/Inventec.Speech/SpeechPlayer.cs:32`, `Common/Inventec.Speech/Inventec.Speech/SpeechPlayer.cs:68`, `Common/Inventec.Speech/Inventec.Speech/SpeechPlayer.cs:107` |
| E101 | Loại giọng từ L5 | `HIS/Plugins/HIS.Desktop.Plugins.VaccinationExam/UCVaccinationExam__CallPatient.cs:181`, `HIS/Plugins/HIS.Desktop.Plugins.RegisterV2/RunV3/UCRegister__CallPatient.cs:420`, `HIS/Plugins/HIS.Desktop.Plugins.RegisterReqNumOrder/frmWaitingScreen.cs:423` |
| E102 | Module gọi bệnh nhân dùng giọng nói | `HIS/Plugins/HIS.Desktop.Plugins.VaccinationExam/UCVaccinationExam__CallPatient.cs:197` |
| E103 | Tham số âm thanh, loại dịch vụ nhận dạng | `Common/Inventec.VoiceCommand/CommandCFG.cs:28`, `Common/Inventec.VoiceCommand/CommandCFG.cs:39` |
| E104 | Thu micro và gửi khối | `Common/Inventec.VoiceCommand/VoiceCommandProcessor.cs:61`, `Common/Inventec.VoiceCommand/VoiceCommandProcessor.cs:245`, `Common/Inventec.VoiceCommand/VoiceCommandProcessor.cs:513` |
| E105 | Nhận dạng VAIS qua thư viện websocket ngoài | `Common/Inventec.VoiceCommand/ProcessSpeechVais.cs:39` |
| E106 | Kết quả lệnh | `Common/Inventec.VoiceCommand/ResultCommandADO.cs:31` |
| E107 | Mở trình xem ngoài | `Common/Inventec.DicomViewer/Inventec.DicomViewer/DicomProcessor.cs:36`, `Common/Inventec.DicomViewer/Inventec.DicomViewer/DicomProcessor.cs:44` |
| E108 | Đọc file DICOM | `Common/Inventec.DicomViewer/Inventec.DicomViewer/DicomProcessor.cs:100` |
| E109 | Lấy ảnh PACS qua biến thể thô | `HIS/Plugins/HIS.Desktop.Plugins.ExecuteRoom/UCExecuteRoom___PACS_Process.cs:145` |
| E110 | Kiểm tra QR tờ khai và đăng ký phiên | `Common/Inventec.Common/Inventec.Common.ToKhaiYTe/ToKhaiYTeProcessor.cs:115`, `Common/Inventec.Common/Inventec.Common.ToKhaiYTe/ToKhaiYTeProcessor.cs:148` |
| E111 | Lấy danh sách tờ khai | `Common/Inventec.Common/Inventec.Common.ToKhaiYTe/ToKhaiYTeProcessor.cs:61` |
| E112 | Nơi dùng | `HIS/Plugins/HIS.Desktop.Plugins.LisSampleUpdate/frmUpdateLisSample.cs:3312` |

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

### 7.1 Thư viện đóng (khoảng trống bằng chứng)

Các DLL dưới đây không có trong workspace. Muốn viết lại phải có tài liệu hoặc mã nguồn của chúng, hoặc thay bằng bản tương đương.

| Thư viện | Vai trò | Hệ quả |
|----------|---------|--------|
| `His.Bhyt.InsuranceExpertise` | Gọi cổng BHXH | Không biết giao thức, mã hóa, ký yêu cầu với cổng (E7) |
| `Inventec.Common.SignLibrary` | Ký USB/HSM, bảng ký, tạo tài liệu EMR, lưu file đã ký | Không biết định dạng chữ ký, cách nói chuyện với token USB, HSM, bảng ký (E27) |
| `CARD.WCF.*`, `POS.WCF`, `IPOS.WCFService.Client` | Thẻ, POS, màn hình QR | Không biết hợp đồng dịch vụ cục bộ ngoài tên (E74, E88) |
| `mpos_sdk.dll` | SDK màn hình QR | Hàm gốc Windows (E86) |
| `objMic2Wss` | Websocket nhận dạng giọng | (E105) |
| `ClearCanvas` | Trình xem DICOM | Tiến trình Windows riêng (E107) |

### 7.2 Phụ thuộc nền tảng Windows

| Điểm | Lưu ý |
|------|-------|
| Dịch vụ cục bộ net.tcp | Giao thức WCF, chỉ chạy tự nhiên trên .NET Framework. Bản viết lại cần cầu nối hoặc thay chương trình cục bộ bằng giao thức mở (HTTP cục bộ, gRPC) |
| Cổng COM | `System.IO.Ports`; bản viết lại cần thư viện serial của nền tảng mới |
| Âm thanh | Phát qua `SoundPlayer`, thu qua NAudio; định dạng wav |
| Trình duyệt nhúng | Hộp thoại MIMS và đăng nhập BankHub cần web view |
| Tiến trình ngoài | POS và DICOM được khởi chạy bằng đường dẫn exe cố định |
| Biến đổi XSLT | Bảng biến đổi MIMS chạy với script được bật (E37). Bộ xử lý XSLT khác có thể không hỗ trợ script nhúng, và bật script là bề mặt thực thi mã |

### 7.3 Bí mật và log (chỉ nêu vị trí)

Các vị trí dưới đây chứa giá trị nhạy cảm hard-code hoặc ghi dữ liệu nhạy cảm ra log. File này không chép giá trị. Bản viết lại nên chuyển giá trị vào kho bí mật và bỏ log.

| Vị trí | Vấn đề |
|--------|--------|
| `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ElectronicBillProcessor.cs:140` | Dòng chú thích chứa giá trị cấu hình hóa đơn |
| `Common/Inventec.VoiceCommand/CommandCFG.cs:34` | Token dịch vụ nhận dạng hard-code (34–37) |
| `Common/Inventec.Common/Inventec.Common.ToKhaiYTe/ToKhaiYTeProcessor.cs:141` | Header ủy quyền hard-code |
| `Common/Inventec.Common/Inventec.Common.ToKhaiYTe/ToKhaiYTeProcessor.cs:73` | Ghi nguyên phản hồi (có thông tin cá nhân) ở mức Info |
| `Common/Inventec.Speech/Inventec.Speech/SpeechServiceConstant.cs:32` | Địa chỉ dịch vụ và tham số mặc định hard-code (32, 35–36) |
| `HIS/Plugins/HIS.Desktop.Plugins.Library.EmrGenerate/EmrGenerateProcessor.cs:119` | Ghi log đầu vào ký, trong đó có token phiên (dựng ở dòng 77) |
| `Common/Inventec.Common/Inventec.Common.ConnectDevice/ConnectToDevice.cs:285` | Ghi log khóa phiên terminal |
| `HIS/HIS.Desktop.MIMS.Integration/Core/MimsConfig.cs:9` | Tài khoản MIMS nằm trong tệp cấu hình máy trạm dạng rõ |

### 7.4 Lưu ý khác

- **Kênh đi vòng không có hành động mất phiên.** MIMS, FSS, hóa đơn điện tử, giọng nói, tờ khai không qua lớp truy cập backend, nên token hết hạn hay lỗi HTTP không đi qua luồng xử lý chung ở [04](04-backend-communication.md). Mỗi tích hợp tự xử lý lỗi.
- **Chứng thư HTTPS.** Upload FSS dùng cùng cách bỏ qua chứng thư đã ghi ở [04 mục 7](04-backend-communication.md#7-điểm-gắn-nền-tảng-và-lưu-ý-khi-chuyển-đổi).
- **Mã hóa ký tự không đối xứng.** Bộ chuyển JSON của dịch vụ cục bộ serialize bằng mã hóa mặc định của hệ điều hành nhưng deserialize bằng UTF-16 (E67). Bản viết lại nên thống nhất UTF-8 và kiểm tra tương thích với chương trình cục bộ hiện có.
- **Kiểm tra tiến trình POS lỏng.** Client coi dịch vụ POS đang chạy nếu có bất kỳ tiến trình nào tên chứa "WCF" (E72).
- **Bộ chọn ngân hàng không có nhánh mặc định.** Loại ngân hàng không thuộc 4 loại hỗ trợ dẫn tới lỗi tham chiếu rỗng thay vì thông điệp (E57).
- **Bản sao cấu hình cổng BHYT.** Lớp đọc cấu hình cổng có nhiều bản sao giữa các plugin; bản viết lại nên gom về một nơi.
- **Tài liệu module lệch code.** Xem mục 8.

## 8. Câu hỏi mở / suy luận chưa xác minh

| # | Nội dung | Cách xác minh |
|---|----------|---------------|
| Q1 | Docs module `docs/HIS.Desktop.Plugins.Library.CheckHeinGOV.md` ghi đã bỏ ràng buộc lịch sử khám chuẩn cũ khác rỗng, nhưng code vẫn yêu cầu ở cả ba vị trí (E2 dòng 513, 717; E4 dòng 1368). Code là nguồn đúng cho file này | Hỏi chủ module; đối chiếu bản build đang chạy |
| Q2 | `[Suy luận]` Ý nghĩa nghiệp vụ chính xác của mã cổng `003`, `004` và các tình trạng thẻ 1–5 | Tài liệu đặc tả cổng BHXH hoặc mã nguồn `His.Bhyt.InsuranceExpertise` |
| Q3 | `[Suy luận]` Nhánh POS không thấy bước hủy giao dịch POS khi lưu ở backend thất bại; chỉ nhánh thẻ có hủy (E71) | Đọc kỹ luồng lỗi nhánh POS, hỏi chủ module tạm ứng |
| Q4 | `[Suy luận]` TOS là backend quản lý terminal/thiết bị (dựa trên URI kết nối terminal, E80). `00-index.md` đang ghi TOS chưa rõ | Xác nhận với nhóm backend, cập nhật index ở phase rà soát chéo |
| Q5 | Chưa thấy nơi khởi tạo bộ kết nối terminal trong `HIS/` và `UC/`; có thể chỉ dùng trong thư viện đóng hoặc đã bỏ | Tìm trong `lib/`, `common/` bản đầy đủ |
| Q6 | `[Suy luận]` Hợp đồng chi tiết của 9 dịch vụ cục bộ (phương thức, tham số) chỉ biết qua tên | Lấy WSDL/metadata từ chương trình cục bộ đang chạy |
| Q7 | `[Suy luận]` Giao thức của thư viện ký với backend EMR và FSS khi lưu file đã ký | Mã nguồn `Inventec.Common.SignLibrary` |
| Q8 | `[Suy luận]` Ý nghĩa chi tiết các giá trị của `HIS.Desktop.Mims.CrossPrescriptionRequestMode` | Đọc nơi dùng giá trị trong module kê đơn, hỏi chủ module |
| Q9 | Phạm vi của tích hợp thiết bị vân tay, máy in nhãn, gọi bệnh nhân qua dịch vụ cục bộ chưa được lần theo tới module dùng | Tìm theo tên hợp đồng trong `HIS/Plugins/` |
