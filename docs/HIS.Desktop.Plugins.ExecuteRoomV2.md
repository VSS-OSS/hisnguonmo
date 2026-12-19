# Xử lý yêu cầu khám/cls/pttt (bản theo dịch vụ, ExecuteRoomV2) — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.ExecuteRoomV2 |
| Loại | UC (mở dạng tab theo phòng đang làm việc) |
| Mục đích | Danh sách xử lý của phòng xử lý, **mỗi dịch vụ một dòng**, cho mọi loại y lệnh như màn Xử lý yêu cầu (`HIS.Desktop.Plugins.ExecuteRoom`): khám, xét nghiệm, chẩn đoán hình ảnh, thăm dò chức năng, siêu âm, nội soi, giải phẫu bệnh, phẫu thuật, thủ thuật và các loại khác. Người dùng thấy ngay bệnh nhân được chỉ định dịch vụ gì; trạng thái, thời gian bắt đầu, kết thúc, máy xử lý tính theo từng dịch vụ. Phạm vi y lệnh, các kiểm tra trước khi xử lý, các thao tác (Xử lý, Hủy bắt đầu, Gọi, menu chuột phải) làm như màn Xử lý yêu cầu |
| Người tạo | ngoquanghunga6 |
| Ngày tạo | 26/11/2026 |
| Trạng thái | Đang phát triển (việc 59403) |

Màn Xử lý yêu cầu không đổi. Module mới đăng ký bằng script `database/ACS_RS/0074.0/2.sql` (`ACS_MODULE`) và `database/HIS_RS/0618.0/42.sql` (`HIS_ROOM_TYPE_MODULE`, loại phòng 1); quản trị cấp quyền sau khi triển khai.

## 2. Quy Trình Nghiệp Vụ

### Luồng chính
1. Mở màn ở phòng đang làm việc: nạp các y lệnh của phòng (cùng điều kiện màn Xử lý yêu cầu), mỗi dịch vụ của y lệnh một dòng; mặc định ngày hôm nay, trạng thái "Chưa kết thúc".
2. Người dùng lọc (bảng ô lọc, sáu thẻ trạng thái), chọn một dòng: khung phải trên hiện thông tin bệnh nhân (ở phòng khám có thêm thông tin xử trí khám); khung phải dưới là bộ thẻ "Chỉ định thêm" (cây dịch vụ của các y lệnh con như "Dịch vụ chỉ định" của màn cũ, thẻ Khám bệnh, thẻ con theo loại dịch vụ) | "Phiếu chỉ định" | "Phiếu trả kết quả" (văn bản EMR của y lệnh).
3. Gọi bệnh nhân (Gọi, Gọi lại, Gọi BN nhỡ, BN không vào, cột Gọi) theo y lệnh của dòng.
4. Xử lý (Ctrl X hoặc bấm đúp): kiểm và bắt đầu y lệnh (gửi kèm thư ký đang chọn), mở màn xử lý theo `HIS_EXE_SERVICE_MODULE` của y lệnh: màn nhập kết quả (`ServiceExecute`) đứng sẵn ở dịch vụ của dòng; màn xử lý khám (`ExamServiceReqExecute`); màn khác (xét nghiệm, phẫu thuật thủ thuật...) nhận y lệnh và hàm nạp lại.
5. Lưu ở màn xử lý xong (kể cả kết thúc khám) thì màn này nạp lại danh sách và hai số đếm SLYC, SLDV.

### Phạm vi danh sách
- Y lệnh: `api/HisServiceReq/GetLView` với đúng điều kiện của màn Xử lý yêu cầu: phòng xử lý là phòng đang làm việc; không lấy đơn phòng khám, đơn tủ trực, đơn điều trị, đơn máu, y lệnh giường; y lệnh có thực hiện (`HAS_EXECUTE`); khám sức khỏe không cần duyệt hoặc đã duyệt; phẫu thuật chưa duyệt bị ẩn khi bật `MUST_BE_APPROVED_BEFORE_PROCESS_SURGERY` hoặc phòng có `MUST_BE_APPROVED_SURGERY` (trừ cấp cứu).
- Thời gian theo ngày y lệnh; bật `MOS.HIS_SERVICE_REQ.IS_MOVING_TO_EXECUTE_ROOM_BY_USE_TIME` thì y lệnh dự trù hiện vào ngày dự trù. Tìm theo đúng mã bệnh nhân thì bỏ điều kiện thời gian, như màn Xử lý yêu cầu.
- Dòng: các dịch vụ có thực hiện của các y lệnh trên (`api/HisSereServ/GetViewGpbl`). Y lệnh dự trù nằm ngoài khoảng thời gian chỉ định thì nạp dịch vụ theo ID.
- Y lệnh không có dịch vụ thực hiện (ví dụ y lệnh khám không gắn dịch vụ khám) hiện một dòng đại diện cho y lệnh: cột Dịch vụ ghi chữ mờ nghiêng "Không có công khám" với y lệnh khám (trong lượt khám vẫn có thể chỉ định nhiều dịch vụ), "Không có dịch vụ thực hiện" với y lệnh loại khác (không có chip), không có Accession, đơn giá, máy; các thao tác theo y lệnh dùng được, các mục theo dịch vụ (mã vạch, in biểu mẫu, đổi dịch vụ, kê đơn CLS, chọn máy, đo thị lực) không hiện. Dòng này không qua được lọc Loại dịch vụ, Dịch vụ.

### Trạng thái của một dòng

| Trạng thái | Điều kiện |
|---|---|
| Chờ thực hiện | Y lệnh Chưa xử lý |
| Đang thực hiện | Y lệnh Đang xử lý, trừ trường hợp Đã thực hiện dưới đây |
| Đã thực hiện | Y lệnh Hoàn thành; hoặc y lệnh Đang xử lý, kết quả nhập theo từng dịch vụ và dịch vụ đã có dấu đã xử lý |

- Kết quả nhập theo từng dịch vụ: y lệnh mở màn nhập kết quả `ServiceExecute` (CĐHA, TDCN, siêu âm, nội soi, GPBL, thủ thuật...) hoặc màn phẫu thuật thủ thuật `SurgServiceReqExecute`. Dấu đã xử lý: `HIS_SERE_SERV_EXT` có `NOTE`, `CONCLUDE` hoặc `BEGIN_TIME`.
- Khám, xét nghiệm và các loại khác xử lý cả y lệnh: trạng thái các dòng theo trạng thái y lệnh.
- Các cột thông tin là chip hai dòng, không viền, nền nhạt (dòng lưới cao ba hàng chữ để tên dịch vụ dài xuống được hai dòng; chữ trong chip canh giữa theo chiều dọc): dòng trên chữ đậm, dòng dưới chữ nhỏ, nhãn ở đầu phải mỗi dòng. Chỉ tên bệnh nhân và tên dịch vụ nổi bật; nhãn là thông tin phụ nên nền nhạt, chữ cùng màu nhãn, riêng nhãn "Cấp cứu" nền đỏ đậm chữ trắng: Chữ trong các chip canh từ trên xuống (không canh giữa), nên các dòng của mọi chip trong một dòng lưới bắt đầu cùng độ cao.
  - STT: dòng trên số thứ tự của y lệnh (`NUM_ORDER`, số loa đọc và bảng gọi hiện khi gọi), dòng dưới chữ "Gọi"; nền chung như các chip khác, chữ xanh; cả chip là nút gọi bệnh nhân: rê chuột vào dòng thì chip sẫm hơn, rê vào chip thì chip tô xanh chữ trắng. Y lệnh không có số thứ tự thì chip chỉ có chữ "Gọi".
  - Tên bệnh nhân: dòng 1 tên (màu chữ theo quy tắc màu của dòng), nhãn "Cấp cứu" (y lệnh cấp cứu, `IS_EMERGENCY`), nhãn "Ưu tiên" (`PRIORITY` = 1); dòng 2 giới · tuổi · mã BN; dòng 3 mã điều trị, nhãn "Nội trú" (diện điều trị nội trú của hồ sơ), nhãn đối tượng của dịch vụ (màu theo đối tượng: BHYT xanh dương, KSK xanh lá, còn lại xám).
  - Dịch vụ chỉ định: trên cùng tên dịch vụ, xuống dòng giữa hai từ cho tới hết chữ, gạch ngang khi dịch vụ không thực hiện (`IS_NO_EXECUTE`); dòng dưới mã dịch vụ · số lượng và đơn vị tính (`V_HIS_SERVICE.SERVICE_UNIT_NAME`) · đơn giá kèm "đ" (ví dụ "150.000 đ"), nhãn "Acc <số Accession>" ở dòng y lệnh Siêu âm, Nội soi, TDCN, CĐHA; có ghi chú người chỉ định (`HIS_SERE_SERV_EXT.INSTRUCTION_NOTE`) thì thêm ghi chú chữ nhỏ nghiêng màu nâu, xuống dòng cho tới hết chữ. Dưới một đường kẻ mảnh là phần chỉ định: khoa chỉ định · phòng chỉ định; thời gian chỉ định ("dd/MM/yyyy HH:mm") · mã y lệnh (xuống dòng khi dài). Y lệnh không có dịch vụ thực hiện chỉ có phần chỉ định. Dòng lưới nào chip này cần thêm chỗ thì riêng dòng đó cao lên, các dòng khác giữ ba hàng chữ. Dòng y lệnh Siêu âm, Nội soi, TDCN, CĐHA có hai biểu tượng trơn (không nền, không viền) xếp chồng ở mép phải chip: trên là mã vạch số Accession, dưới là In biểu mẫu dịch vụ CLS (Mps000503); rê chuột vào biểu tượng thì có nền xanh nhạt.
  - Thực hiện: biểu tượng trạng thái của màn Xử lý yêu cầu ở bên trái chip (trạng thái thực hiện, không phải trạng thái gọi); bên phải dòng 1 "Bắt đầu" và giờ bắt đầu, dòng 2 "Kết thúc" và giờ kết thúc, dòng 3 máy xử lý; chưa bắt đầu thì thay hai dòng giờ bằng tên trạng thái (ví dụ "Chờ thực hiện"). Chữ nhỏ, không đậm; chữ "Bắt đầu", "Kết thúc" mờ, giờ rõ, ghi đủ "dd/MM/yyyy HH:mm", giờ thẳng cột trên mọi dòng.
  - Ô không có dữ liệu thì để trống, không vẽ chip.
  - Các cột STT, NS, Giới, Mã BN, Đối tượng, Mã DV, Đơn giá, Accession, Ghi chú người chỉ định, TG kết thúc, Máy xử lý, Phòng chỉ định, TG chỉ định, Mã y lệnh đã gộp vào chip nên ẩn trên màn. Xuất Excel vẫn có đủ các cột này, đặt ngay sau cột chip chứa nó; hai cột chip Thực hiện, Chỉ định ra Excel với tên TG bắt đầu, Khoa chỉ định.
  - Chip rộng theo dòng dài nhất của trang đang xem (bệnh nhân tối đa 44 ký tự, dịch vụ 52, nơi chỉ định 52, thực hiện và mã 40); chữ dài hơn hiện "…".
- Lưới hiện 5 cột, thứ tự mặc định: ô chọn, STT (chip gọi), Tên bệnh nhân, Dịch vụ chỉ định (cả nơi chỉ định), Thực hiện. Không cột nào cố định, cuộn ngang thì cả lưới cùng cuộn. Không kẻ đường dọc giữa các cột; giữ đường ngang giữa các dòng để mắt dò theo dòng trên lưới rộng.
- Cột Trạng thái là cột biểu tượng như màn Xử lý yêu cầu (bộ hình `imageListIcon` của màn cũ, chép sang `imageListStatus`): Chờ thực hiện vòng tròn trắng, Đang thực hiện vòng tròn vàng, Đã thực hiện vòng tròn đen. Y lệnh khám đang xử lý mà chờ kết quả CLS (`IS_WAIT_CHILD`) hiện tam giác xanh, chữ "Đang thực hiện - chờ CLS"; đã có đủ kết quả CLS (`HAS_CHILD`) hiện tam giác vàng, chữ "Đang thực hiện - đủ KQ CLS" (màn cũ để hai biểu tượng này ở cột riêng). Rê chuột vào ô thấy chữ trạng thái; Xuất Excel ra chữ, tên cột "Trạng thái".
- TG kết thúc: thời gian kết thúc của dịch vụ; dịch vụ không có thì lấy thời gian kết thúc y lệnh khi dòng Đã thực hiện.

### Khung phải
- Thông tin bệnh nhân: ở phòng khám (`V_HIS_EXECUTE_ROOM.IS_EXAM` = 1 của phòng đang làm việc) có thêm Số điện thoại (`TDL_PATIENT_MOBILE`, không có thì `TDL_PATIENT_PHONE`) và TT xử trí theo `EXAM_END_TYPE` của y lệnh: 1 Khám thêm, 2 Nhập viện, 3 Kết thúc điều trị, 4 Kết thúc khám. Khi Kết thúc điều trị thì hiện thêm Loại ra viện (`EXAM_TREATMENT_END_TYPE_ID`), Kết quả ra viện (`EXAM_TREATMENT_RESULT_ID`), Nơi chuyển đến (`MEDI_ORG_NAME` của hồ sơ). Phòng khác ẩn các dòng này. Như màn Xử lý yêu cầu.
- Chỉ định thêm: giống khung "Dịch vụ chỉ định" của màn cũ (`LoadTreeListSereServChild`). Dịch vụ cả hồ sơ (`api/HisSereServ/Get` theo `TREATMENT_ID`) và y lệnh của hồ sơ (`api/HisServiceReq/GetLView`, phòng `MUST_BE_APPROVED_SURGERY` thì chỉ y lệnh đã duyệt hoặc cấp cứu; số thứ tự, thời gian lấy mẫu, nhận mẫu qua `api/HisServiceReq/GetDynamic`) hiện bằng UC `HIS.UC.TreeSereServ7V2` với các y lệnh con của y lệnh dòng đang chọn (`PARENT_ID`); ô lọc của UC chọn "của chỉ định đang chọn" / "Tất cả" / "Tất cả không gồm nội trú" như màn cũ. Cây nhóm theo phiếu: chấm trạng thái phiếu (trắng chưa xử lý, xanh lá XN đã lấy mẫu, vàng đang xử lý, cam XN đã nhận mẫu, đỏ hoàn thành), nút gửi lại yêu cầu xét nghiệm ở phiếu XN (`/api/HisTestServiceReq/ResendOrderToRoche`), biểu tượng xem kết quả ở dịch vụ (trừ thuốc, vật tư; mở `SereServTein` cho XN, `ExamServiceReqResult` cho khám, `ServiceReqResultView` cho loại khác; theo cấu hình `HIS.Desktop.Plugins.ContentSubclinical.ShowResultWhenReqComplete`). Cột: STT (chỉ thẻ Khám), Mã dịch vụ, Tên dịch vụ, Chú ý (số lượng - đơn vị cho thuốc, vật tư), Số phiếu. Thẻ: "Tất cả" (cây nhóm theo loại), "Khám bệnh" khi y lệnh là y lệnh khám, rồi một thẻ cho mỗi loại dịch vụ có trong cây (xếp theo `HIS_SERVICE_TYPE.NUM_ORDER`, chữ "tên loại (số phiếu hoàn thành/tổng số phiếu)"). Tổng tiền tính trên các dịch vụ của thẻ đang chọn. Đổi dòng thì giữ thẻ đang chọn nếu thẻ đó vẫn có.
- Thẻ Khám bệnh: như thẻ "Khám bệnh" của màn cũ, nạp khi chọn thẻ: `api/HisServiceReq/Get` theo ID y lệnh, `api/HisDhst/Get` theo `DHST_ID`. Các dòng: Lý do khám, Quá trình bệnh lý, Tiền sử bệnh, Khám toàn thân, Khám bộ phận, Mạch, Nhiệt độ, Huyết áp, Nhịp thở, Cân nặng, Chiều cao, BMI (kèm phân loại gầy/bình thường/thừa cân/béo phì), Tóm tắt kết quả CLS, CĐ sơ bộ, Hướng điều trị, CĐ ban đầu, Ng/nhân ngoài, Bệnh phụ.
- Khung Thông tin bệnh nhân là bốn thẻ cùng kiểu chip của lưới (nền nhạt, không viền), mỗi thẻ có tên thẻ chữ nhỏ in hoa màu mờ. Khung đủ rộng thì các thẻ xếp cạnh nhau trên một hàng (mỗi thẻ ít nhất khoảng 220 điểm ảnh, hoặc vừa chữ nếu ít chữ hơn), hết chỗ thì thẻ sau xuống hàng. Bề rộng chia theo chữ của từng thẻ: thẻ ít chữ rộng vừa chữ, phần còn lại cho thẻ nhiều chữ; sau đó dồn bề rộng từ thẻ thấp sang thẻ cao nhất chừng nào hàng còn thấp xuống được, không thẻ nào hẹp đến mức cắt một từ (số thẻ, mã). Các thẻ cùng hàng cao bằng nhau:
  - Bệnh nhân: tên in đậm; dòng dưới mã BN · giới · ngày sinh · tuổi; rồi Nhóm máu, Số điện thoại (phòng khám), Địa chỉ.
  - Bảo hiểm: Đối tượng (nhãn màu như trong lưới), Số thẻ, Hạn thẻ (hai dòng riêng, không dùng dấu "/" ngăn vì trùng dấu "/" của ngày).
  - Chẩn đoán: CĐ chính (đậm), CĐ phụ, Ghi chú.
  - Điều trị: Trạng thái, Khoa nhập viện; ở phòng khám TT xử trí, và sau "Kết thúc điều trị" thêm Loại ra viện, Kết quả ra viện, Nơi chuyển đến.
  - Trong thẻ, các mục "tên mục giá trị" chạy nối nhau trên một dòng (ví dụ Bảo hiểm: Đối tượng BHYT · Số thẻ … · Hạn thẻ …), chật thì mục sau xuống dòng; mục dài hơn bề rộng thẻ (Địa chỉ, CĐ phụ) đứng riêng, giá trị xuống dòng giữa hai từ cho tới hết chữ. Tên mục mờ, giá trị rõ. Mục trống không hiện, thẻ không còn mục nào thì ẩn. Thẻ cao hơn khung thì khung có thanh cuộn dọc (cuộn bằng chuột được).
  - Cột trái chỉ rộng vừa lưới (tổng bề rộng các cột hiện kể cả cột ô chọn, thanh cuộn), không hẹp hơn bộ lọc và hàng thẻ trạng thái; phần còn lại cho khung phải. Cột cuối của lưới giãn lấp phần còn trống bên phải lưới. Màn hẹp không đủ chỗ thì khung phải giữ bề rộng tối thiểu (khoảng 44 ký tự theo cỡ chữ HIS) và lưới cuộn ngang; bố cục không bao giờ rộng hơn màn. Không có thanh ngăn dọc giữa lưới và khung phải.
  - Khung Thông tin bệnh nhân cao vừa các thẻ (tối đa 65% chiều cao cột phải, cao hơn thì có thanh cuộn); bộ thẻ Chỉ định thêm, Phiếu chỉ định, Phiếu trả kết quả bên dưới nhận phần còn lại. Không có thanh ngăn giữa hai khung; đổi dòng thì chiều cao khung đổi theo thẻ của dòng.
- Khung phải dưới có một hàng thẻ chung (`tabAdditionType`, đặt trên `tabRightBottom`, hàng thẻ của `tabRightBottom` ẩn): đầu tiên các thẻ của Chỉ định thêm (Tất cả, Khám bệnh, thẻ theo loại), sau đó "Phiếu chỉ định", "Phiếu trả kết quả"; bấm thẻ nào thì `tabRightBottom` chuyển sang trang tương ứng. Trang đang chọn nhớ theo máy bằng ControlState. Văn bản chỉ nạp khi đang đứng ở thẻ phiếu (chọn thẻ, hoặc đổi dòng trong lúc đang ở thẻ đó), văn bản của y lệnh dòng đang chọn qua `api/EmrDocument/DownloadFile` (gộp file, lọc mã điều trị, loại văn bản, mã HIS "SERVICE_REQ_CODE:<mã y lệnh>"), chỉ khi có kết nối EMR (`MOS.HAS_CONNECTION_EMR`). Như `ProcessLoadDocumentBySereServ` của màn cũ.

### Nút mã vạch, Accession, nút In trên dòng
Chỉ có ở dòng thuộc y lệnh Siêu âm, Nội soi, Thăm dò chức năng, Chẩn đoán hình ảnh, như màn cũ (`UCExecuteRoom___Load.cs`, `ShowColumns`). Dòng loại khác để trống ba ô (cột vẫn giữ), bấm không làm gì.

### Màu chữ của dòng
Như màn Xử lý yêu cầu: bật `MOS.HIS_TREATMENT.EMERGENCY_CLASSIFY` thì hồ sơ mới phân loại cấp cứu mức 1 tô màu của mức; không thì màu phân loại bệnh nhân; không thì có thẻ BHYT màu xanh dương; không thì đối tượng KSK màu xanh lá. Y lệnh ưu tiên in đậm.

### Điều kiện nghiệp vụ
- Thẻ trạng thái, có số đếm (là bộ lọc trạng thái, không có ô chọn Trạng thái): Tất cả, Chưa kết thúc (mặc định, gồm Chờ và Đang thực hiện), Chờ thực hiện, Đang thực hiện, Đã thực hiện, Gọi nhỡ. Gọi nhỡ là dòng có y lệnh Chưa xử lý và đã gọi ít nhất một lần (`CALL_COUNT` > 0), cùng điều kiện với màn Xử lý yêu cầu (`ExecuteRoom/UCExecuteRoom___Load.cs:670-706`). Bấm thẻ nào thì lưới lọc theo thẻ đó. Số đếm viết liền sau tên thẻ, không có ngoặc (ví dụ "Tất cả 2.156").
- Bốn thẻ đếm theo trạng thái trên danh sách đã nạp (sau các lọc khác, trước lọc trạng thái); bấm thẻ thì ô Trạng thái đổi theo và lưới lọc theo.
- Bộ lọc chỉ còn các ô nhập: Thời gian (kiểu và ngày), ô "Mã BN (F8), tên BN, mã giường đang nằm", ô Từ khóa (F2), nút Tìm (Ctrl F). Ô tích "Có KQ" ẩn hẳn (đặt ẩn trong Designer nên không chớp lên khi mở màn; ô vẫn còn, không tích nên không lọc). Các ô chọn không hiện trên màn: Trạng thái (thay bằng thẻ trạng thái), Dịch vụ, Khoa chỉ định, Phòng chỉ định, Đối tượng, Loại dịch vụ, Máy xử lý, Giới tính, Diện điều trị, Hợp đồng KSK, Kê đơn CLS, Nợ viện phí; không có nút Làm mới. Bộ lọc gọn hai hàng để cột trái chỉ rộng vừa lưới: hàng 1 kiểu thời gian, ngày (và đến ngày khi chọn Khoảng ngày), Từ khóa ngay sau ngày với ô nhập giãn hết phần còn lại, nút Tìm sát mép phải; hàng 2 ô bệnh nhân rộng hết bề ngang. Các ô lọc ẩn được đưa ra khỏi bảng lọc (ô "đến ngày" vào lại khi chọn Khoảng ngày), nên bộ lọc cao đúng hai hàng, thẻ trạng thái nằm ngay dưới. Hai hàng dưới cùng (SLYC, SLDV, các ô tích, Đang gọi, Thư ký; các nút Gọi… và Hủy bắt đầu… Xử lý) mỗi hàng gồm phần trái và phần phải: đủ chỗ thì trên một dòng, phần phải sát mép phải; thiếu chỗ (1280, 1366 phóng chữ 125%) thì phần phải xuống dòng riêng, màn không bao giờ rộng hơn cửa sổ. Thẻ trạng thái rộng đúng theo chữ và số đang hiện. Bề rộng dùng để xếp lấy từ bề rộng màn trừ khung phải.
- Các ô lọc lấy thêm từ màn Xử lý yêu cầu: Dịch vụ (chọn nhiều, dịch vụ của phòng; bật `HIS.Desktop.Plugins.ExecuteRoom.FilterByParentService` thì chọn theo nhóm cha, "Khác" là dịch vụ không có cha; lọc trên dòng), Diện điều trị, Hợp đồng KSK, Kê đơn CLS, Nợ viện phí, "Có KQ". Các ô này trừ Dịch vụ là điều kiện của y lệnh, gửi lên máy chủ.
- Cột STT là `NUM_ORDER` của y lệnh; các dòng cùng y lệnh có cùng số. Y lệnh có từ hai dịch vụ thì tên dịch vụ nối nhãn "thứ tự/tổng số".
- Bắt đầu, Hủy bắt đầu, Gọi làm theo y lệnh: các dòng cùng y lệnh đổi cùng nhau. Chỉ định thêm ghi theo y lệnh.
- Kiểm trước khi bắt đầu (như màn Xử lý yêu cầu): ghi chú y lệnh, giờ y lệnh (`StartTimeMustBeGreaterThanInstructionTime`, khám sớm theo lịch hẹn APP), giới hạn số y lệnh trong ngày theo người hoặc bàn khám (`WarningOverExam`, `RequestLimitWarningOption`), số phim CĐHA, kiểm thẻ BHYT trên cổng với y lệnh khám tạo từ ngày trước chưa bắt đầu (`HIS.Desktop.Plugins.ExamServiceReqExecute.IsCheckHeinCard`; cổng báo lỗi thì hiện thông báo, mở màn Đối tượng bệnh nhân và không xử lý), trùng thời gian dịch vụ và trùng thời gian chỉ định với y lệnh khám, ký phiếu chỉ định (`MustSignBeforeStart`), cảnh báo ký, thanh toán thẻ ở phòng xử lý.
- Thư ký: ô ở thanh thao tác chọn trong các tài khoản đang hoạt động, nhớ theo máy (ControlState); khi Xử lý bắt đầu một y lệnh thì gửi `SECRETARY_LOGINNAME`, `SECRETARY_USERNAME` trong `api/HisServiceReq/Start`.
- Ô "Mã BN (F8), tên BN, mã giường đang nằm": nhập số thì tìm đúng mã bệnh nhân (tự thêm số 0 cho đủ 10 ký tự, không xét thời gian); nhập chữ thì tìm theo tên và theo giường đang nằm.
- Sắp xếp như màn Xử lý yêu cầu: ngày chỉ định (mới trước), trạng thái y lệnh, ưu tiên, số thứ tự; tích "Ưu tiên TG xử lý" thì thời gian xếp hàng đứng trước trạng thái.
- "Tự động tải lại": chỉ hiện khi `HIS.EXECUTE_ROOM.MAX_TIME_AUTO_RELOAD` (mili giây) lớn hơn 0; tích thì sau khoảng đó danh sách tự nạp lại, ô hiện số giây còn lại; nhớ theo máy.
- "Yêu cầu tạm ứng": chỉ hiện ở phòng cấp cứu (`IS_EMERGENCY`), mở `HIS.Desktop.Plugins.RequestDeposit` cho hồ sơ của dòng.
- Danh sách nạp theo bộ lọc máy chủ rồi giữ trên máy trạm; đếm, lọc trên máy trạm (Trạng thái, Máy xử lý, Giới tính, Dịch vụ), phân trang và Xuất Excel tính trên danh sách đã nạp. Khoảng thời gian lọc càng dài thì nạp càng lâu.

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| L_HIS_SERVICE_REQ | View | Y lệnh của phòng (phạm vi danh sách), số thứ tự, số lần gọi, trạng thái, ưu tiên, chẩn đoán, địa chỉ, chờ CLS |
| V_HIS_SERE_SERV_GPBL | View | Dịch vụ của các y lệnh (mỗi dòng một dịch vụ) |
| HIS_SERVICE_REQ | Table | Thư ký của y lệnh (`SECRETARY_LOGINNAME`, `SECRETARY_USERNAME`) |
| HIS_SERE_SERV | Table | Đơn giá (`VIR_PRICE`); dịch vụ thực hiện của y lệnh chưa có dòng; dịch vụ BHYT khi kiểm thẻ |
| HIS_SERE_SERV_EXT | Table | Ghi chú người chỉ định, máy xử lý, dấu đã xử lý |
| HIS_TREATMENT | Table | Phân loại cấp cứu của hồ sơ (khi bật cấu hình) |
| V_HIS_TREATMENT_4 | View | Khoa nhập viện, hạn thẻ; thông tin kiểm thẻ BHYT |
| V_HIS_PATIENT_TYPE_ALTER | View | Đối tượng gần nhất khi mở màn Đối tượng bệnh nhân sau kiểm thẻ |
| HIS_SERE_SERV | Table | Dịch vụ của hồ sơ cho khung Chỉ định thêm (đưa vào `V_HIS_SERE_SERV_7` của UC cây) |
| L_HIS_SERVICE_REQ | View | Y lệnh của hồ sơ, chọn y lệnh con theo `PARENT_ID`, trạng thái phiếu |
| HIS_DHST | Table | Dấu hiệu sinh tồn của thẻ Khám bệnh |
| HIS_TREATMENT_END_TYPE, HIS_TREATMENT_RESULT | Danh mục (cache) | Loại ra viện, kết quả ra viện ở phòng khám |
| EmrDocumentFileSDO (EMR) | SDO | Văn bản phiếu chỉ định, phiếu trả kết quả |
| HIS_KSK_CONTRACT | Table | Ô Hợp đồng KSK |
| HIS_EXE_SERVICE_MODULE | Danh mục (cache) | Màn xử lý của y lệnh, cách tính trạng thái dòng |
| V_HIS_SERVICE, V_HIS_SERVICE_ROOM | Danh mục (cache) | Ô Dịch vụ |
| HIS_PATIENT_CLASSIFY | Danh mục (cache) | Màu chữ của dòng |
| HIS_MACHINE, HIS_DEPARTMENT, V_HIS_ROOM, V_HIS_EXECUTE_ROOM, HIS_PATIENT_TYPE, HIS_SERVICE_TYPE, HIS_SERVICE_REQ_TYPE, HIS_GENDER, ACS_USER | Danh mục (cache) | Các ô lọc, tên máy, ô Thư ký, phòng xét nghiệm, phòng cấp cứu |

### Quan hệ chính
- HIS_SERVICE_REQ → HIS_SERE_SERV (1-n, qua `SERVICE_REQ_ID`); HIS_SERE_SERV → HIS_SERE_SERV_EXT (1-1, qua `SERE_SERV_ID`).
- Dòng lưới (`ADO/SereServRowADO`) kế thừa `V_HIS_SERE_SERV_GPBL`, ghép thêm y lệnh, giá, ext, thư ký, màu và các chuỗi hiển thị đã tính sẵn trước khi gán vào lưới. Dòng đại diện y lệnh không có dịch vụ có `IsServiceReqOnly` = true, `ID` = 0.

## 4. UI Layout

### Sơ đồ giao diện
```
+--------------------------------------------------------------------------+-------------------------+
| Thời gian [kiểu][◄ ngày ► ▼]([đến]) Trạng thái  Khoa CĐ  Phòng CĐ  Đối tượng  [Tìm]    | Thông tin bệnh nhân     |
| [Mã BN (F8), tên BN, mã giường] [Từ khóa (F2)] Loại DV  Máy xử lý  Giới tính [Làm mới] |  tên, mã, ngày sinh,    |
| Dịch vụ [chọn nhiều]          Diện ĐT  HĐ KSK  Kê đơn CLS  Nợ viện phí  [ ] Có KQ     |  giới, tuổi, đối tượng, |
| [Tất cả n] [Chưa kết thúc n] [Chờ thực hiện n] [Đang thực hiện n] [Đã thực hiện n] [Gọi nhỡ n]|  nhóm máu, trạng thái,  |
+--------------------------------------------------------------------------+  địa chỉ, khoa nhập viện,|
| Lưới 5 cột hiện (chip, cột chữ rộng theo dữ liệu)        |  thẻ, chẩn đoán, ghi chú|
|                                                                          +-------------------------+
|                                                                          |  (+ SĐT, TT xử trí... ở phòng khám)|
|                                                                          | Chỉ định thêm: [Tất cả][XN][CĐHA]..|
|                                                                          |lưới + Tổng tiền [Chỉ định]|
| Hiển thị x–y / n dịch vụ · m bệnh nhân   [phân trang]        [Xuất Excel] | [Chỉ định thêm][Phiếu chỉ định][Phiếu trả KQ] |
+--------------------------------------------------------------------------+-------------------------+
| SLYC đã xử lý/SL tối đa | SLDV đã xử lý | [ ] Ưu tiên TG xử lý | [ ] Tự động mở màn hình chờ | [ ] Tự động tải lại | Đang gọi | Thư ký [..][..] |
| [Gọi F6][Gọi lại F7][Gọi BN nhỡ][BN không vào][Cổng][Bước nhảy] [Yêu cầu tạm ứng][Hủy bắt đầu][Danh sách y lệnh][Lịch sử điều trị][Chuyển phòng][Bảng kê F5][Xử lý] |
+------------------------------------------------------------------------------------------------------+
```

- Kích thước nhãn, nút, ô nhập, chiều cao dòng lưới và độ rộng cột được tính lúc chạy theo cỡ chữ HIS đang dùng (`UCExecuteRoomV2___Layout.cs`), nên đổi cỡ chữ ở HIS không làm cắt chữ. Bộ lọc là nhóm `lcgFilter` dạng bảng (`LayoutMode.Table`), số cột ô lọc và số hàng tính lúc chạy (mục Điều kiện nghiệp vụ); các ô thẳng cột ở mọi hàng. Mỗi dòng lưới cao hai hàng chữ (chip bệnh nhân, chip dịch vụ); chữ các cột khác một hàng, không xuống dòng. Cột dữ liệu cùng khuôn (STT, trạng thái, các mã, thời gian, NS, giới, đơn giá, Accession) rộng cố định đo theo cỡ chữ; cột chữ dài ngắn khác nhau (tên BN, dịch vụ, ghi chú, khoa, phòng, đối tượng, máy) rộng theo dữ liệu trang đang xem, tối đa 32 ký tự (dịch vụ 60), chữ dài hơn hiện "…" và xem đủ khi rê chuột. Sau cột Tên bệnh nhân có 3 cột lấy từ màn "Xử lý yêu cầu khám/cls/pttt": nút xem mã vạch số Accession, số Accession (ID dịch vụ), nút in biểu mẫu dịch vụ CLS Mps000503.
- "Có KQ" ẩn hẳn; "Tự động tải lại" chỉ hiện khi có cấu hình thời gian; "Yêu cầu tạm ứng" chỉ hiện ở phòng cấp cứu.
- Tệp `UCExecuteRoomV2.Designer.cs` dùng một `LayoutControl`; nhãn lấy từ `Resources/Lang.vi.resx`, `Lang.en.resx` qua `SetCaptionByLanguageKey()` (`UCExecuteRoomV2___InitLanguage.cs`).
- Lưới chính bật chọn nhiều dòng bằng ô tích (`CheckBoxRowSelect`); các mục "… được chọn" của menu chuột phải áp cho các dòng được tích.
- Menu chuột phải trên dòng: gộp menu trên lưới y lệnh và menu trên danh sách dịch vụ của màn Xử lý yêu cầu; dòng thuộc y lệnh khám có thêm Sửa yêu cầu khám, Thông tin khám hồ sơ sức khỏe, Đo thị lực.

### UC sử dụng
| UC | Vị trí | Mục đích |
|----|-------|----------|
| Inventec.UC.Paging | Dưới lưới | Phân trang trên danh sách đã nạp |

### Tệp mã chính
| Tệp | Vai trò |
|---|---|
| `UCExecuteRoomV2.cs` | Khai báo, Load, các ô lọc, sự kiện lọc và lưới |
| `___Data.cs` | Nạp y lệnh (phạm vi), nạp `GetViewGpbl`, dòng của y lệnh chưa có dòng, ghép thư ký, giá, ext (lô 500 ID), tính trạng thái, màu, nhãn |
| `___Filter.cs`, `___FilterRequest.cs` | Lọc trên máy trạm, bốn thẻ đếm, sắp xếp, phân trang; các ô lọc lấy thêm từ màn cũ |
| `___PatientInfo.cs`, `___ExamInfo.cs`, `___AdditionTab.cs`, `___ExamTab.cs`, `___EmrDocument.cs` | Khung thông tin bệnh nhân, dòng thông tin khám, thẻ Chỉ định thêm (cây dịch vụ, thẻ con theo loại), thẻ Khám bệnh, thẻ Phiếu chỉ định / Phiếu trả kết quả |
| `___SecretaryCombo.cs` | Ô Thư ký |
| `___Process*.cs`, `___Buttons.cs` | Xử lý (kiểm, bắt đầu, mở màn xử lý, kiểm thẻ BHYT), Hủy bắt đầu, các nút mở màn khác |
| `___CallPatient*.cs` | Gọi bệnh nhân (CPA, đọc loa) |
| `___PopupMenu*.cs`, `RowPopupMenuProcessor.cs` | Menu chuột phải |
| `___Status.cs`, `___AutoReload.cs` | ControlState, đếm SLYC, SLDV, màn hình chờ, tự động tải lại |
| `___Shortcut.cs`, `KeyboardWorker.cs` | Xuất Excel, phím tắt |

## 5. API Endpoints

| Action | URI | Consumer | Filter |
|--------|-----|----------|--------|
| Y lệnh của phòng (phạm vi danh sách); tìm theo giường | api/HisServiceReq/GetLView | MosConsumer | HisServiceReqLViewFilter (`EXECUTE_ROOM_ID`, thời gian hoặc thời gian dự trù, `NOT_IN_SERVICE_REQ_TYPE_IDs`, `HAS_EXECUTE`, `IS_NOT_KSK_REQURIED_APROVAL__OR__IS_KSK_APPROVE`, điều kiện duyệt phẫu thuật, `TDL_TREATMENT_TYPE_ID`, `TDL_KSK_CONTRACT_ID`, `IS_ENOUGH_SUBCLINICAL_PRES`, `IS_NOT_IN_DEBT`, `IS_RESULTED`, `TDL_PATIENT_CODE`; `BED_CODE__BED_NAME`) |
| Dịch vụ của phòng | api/HisSereServ/GetViewGpbl | MosConsumer | HisSereServViewGpblFilter (`TDL_EXECUTE_ROOM_ID`, `HAS_EXECUTE`, thời gian, khoa, phòng, đối tượng, loại dịch vụ, mã BN, từ khóa; `IDs` cho y lệnh dự trù) |
| Thư ký của y lệnh | api/HisServiceReq/Get | MosConsumer | HisServiceReqFilter (`IDs`) |
| Đơn giá; dịch vụ của y lệnh chưa có dòng; dịch vụ BHYT | api/HisSereServ/Get | MosConsumer | HisSereServFilter (`IDs`; `SERVICE_REQ_IDs`, `HAS_EXECUTE`; `SERVICE_REQ_ID`) |
| Ghi chú, máy, dấu đã xử lý | api/HisSereServExt/Get | MosConsumer | HisSereServExtFilter (`SERE_SERV_IDs`) |
| Phân loại cấp cứu | api/HisTreatment/Get | MosConsumer | HisTreatmentFilter (`IDs`) |
| Thông tin hồ sơ | api/HisTreatment/GetView4 | MosConsumer | HisTreatmentView4Filter (`ID`) |
| Đối tượng gần nhất | api/HisPatientTypeAlter/GetView | MosConsumer | HisPatientTypeAlterViewFilter (`TREATMENT_ID`) |
| Hợp đồng KSK | api/HisKskContract/GetView | MosConsumer | HisKskContractViewFilter (`IS_ACTIVE`) |
| Chỉ định thêm: dịch vụ của hồ sơ | api/HisSereServ/Get | MosConsumer | HisSereServFilter (`TREATMENT_ID`) |
| Chỉ định thêm: y lệnh của hồ sơ | api/HisServiceReq/GetLView, api/HisServiceReq/GetDynamic | MosConsumer | HisServiceReqLViewFilter (`TREATMENT_ID`), HisServiceReqFilter (`IDs`, `ColumnParams`) |
| Gửi lại yêu cầu xét nghiệm | /api/HisTestServiceReq/ResendOrderToRoche | MosConsumer | ID y lệnh |
| Thẻ Khám bệnh | api/HisServiceReq/Get, api/HisDhst/Get | MosConsumer | HisServiceReqFilter (`ID`), HisDhstFilter (`ID`) |
| Văn bản EMR của y lệnh | api/EmrDocument/DownloadFile | EmrConsumer | EmrDocumentDownloadFileSDO (`EmrDocumentViewFilter`: `TREATMENT_CODE__EXACT`, `DOCUMENT_TYPE_ID` chỉ định/trả kết quả, `IS_DELETE` = false; `HisCode`, `IsMerge`, mã phòng, mã khoa) |
| Bắt đầu, hủy bắt đầu, gọi | api/HisServiceReq/Start, UnStart, Call | MosConsumer | — |
| SLYC, SLDV | api/HisServiceReq/GetCount, api/HisSereServ/GetCount | MosConsumer | HisServiceReqCountFilter, HisSereServCountFilter |

Điều kiện triển khai: viện có view `V_HIS_SERE_SERV_GPBL` và MOS có `GetViewGpbl` (script `HIS_RS/0612.0`).

## 6. Dependencies

### Library Plugins
| Library | Mục đích |
|---------|----------|
| HIS.Desktop.Library.CacheClient (ControlStateWorker) | Nhớ ô tích, cổng, bước nhảy, thư ký |
| HIS.Desktop.Plugins.Library.CheckHeinGOV, HIS.Desktop.Plugins.Library.RegisterConfig | Kiểm thẻ BHYT trên cổng trước khi xử lý khám |
| CPA.WCFClient.CallPatientClient, Inventec.Speech | Gọi bệnh nhân |
| HIS.UC.ViewEmrDocument (UcViewEmrDocument) | Xem văn bản EMR ở thẻ Phiếu chỉ định, Phiếu trả kết quả |

### Inter-Plugin
| Plugin đích | Khi nào mở | Args truyền |
|-------------|-----------|-------------|
| Màn xử lý theo `EXE_SERVICE_MODULE_ID` của y lệnh: `ServiceExecute` | Xử lý, bấm đúp | `ServiceExecuteADO` (y lệnh, hàm nạp lại, `SereServId` = dịch vụ của dòng) |
| `ExamServiceReqExecute` | Xử lý, bấm đúp y lệnh khám | `V_HIS_SERVICE_REQ`, dịch vụ của hồ sơ (khi đã nạp), `DelegateSelectData` nạp lại |
| Màn xử lý khác (xét nghiệm, phẫu thuật thủ thuật...) | Xử lý, bấm đúp | `V_HIS_SERVICE_REQ`, `DelegateSelectData` nạp lại |
| HIS.Desktop.Plugins.CallPatientTypeAlter | Cổng BHYT báo lỗi thẻ khi xử lý khám | `PatientTypeDepartmentADO`, `Module`, `true`, `RefeshReference` nạp lại |
| HIS.Desktop.Plugins.RequestDeposit | Nút Yêu cầu tạm ứng (phòng cấp cứu) | `TREATMENT_ID` |
| HIS.Desktop.Plugins.AssignService | Nút Chỉ định ở khung Chỉ định thêm | `AssignServiceADO(TREATMENT_ID, thời gian chỉ định, ID y lệnh)` |
| HIS.Desktop.Plugins.SereServTein, HIS.Desktop.Plugins.ExamServiceReqResult, HIS.Desktop.Plugins.ServiceReqResultView | Biểu tượng xem kết quả trong cây Chỉ định thêm | ID dịch vụ (`long`) |
| ServiceReqList, TreatmentHistory, ChangeExamRoomProcess, Bordereau và các màn của menu chuột phải | Nút tương ứng | Như màn Xử lý yêu cầu |

## 7. Print

Không in trực tiếp. Nút In trên dòng in Mps000503; mục "In phiếu kết quả đã ký" của menu chuột phải làm như màn Xử lý yêu cầu.

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 26/11/2026 | ngoquanghunga6 | Tạo mới plugin (việc 59403): danh sách mỗi dịch vụ một dòng trên `api/HisSereServ/GetViewGpbl`, bộ lọc, bốn thẻ đếm, lưới 21 cột, khung thông tin bệnh nhân, khung Chỉ định thêm, ô Thư ký, Xuất Excel, các thao tác và menu chuột phải như màn Xử lý yêu cầu. Kèm sửa `HIS.Desktop.Plugins.ServiceExecute` và `HIS.Desktop.ADO.ServiceExecuteADO` (`SereServId`) để màn nhập kết quả mở đúng dịch vụ được chọn. |
| 28/11/2026 | ngoquanghunga6 | Đổi mã plugin từ `HIS.Desktop.Plugins.ExecuteRoomPartialCDHA` thành `HIS.Desktop.Plugins.ExecuteRoomV2`, tên chức năng thành "Xử lý yêu cầu khám/cls/pttt V2": màn là bản theo dịch vụ của màn Xử lý yêu cầu, trước mắt dùng cho CĐHA, TDCN, sau mở dần cho các loại khác. Chưa phát hành nên không cần chuyển dữ liệu quyền. |
| 28/11/2026 | ngoquanghunga6 | Tên chức năng trên menu đặt trùng tên màn cũ "Xử lý yêu cầu khám/cls/pttt" để người dùng quen; phân biệt hai màn bằng `MODULE_LINK`. Mã plugin, tên project vẫn là V2. |
| 28/11/2026 | ngoquanghunga6 | Xử lý đủ mọi loại y lệnh như màn Xử lý yêu cầu: phạm vi danh sách lấy theo y lệnh của phòng với đúng điều kiện màn cũ (loại trừ đơn thuốc, đơn máu, giường; khám sức khỏe chưa duyệt; phẫu thuật chưa duyệt theo cấu hình; y lệnh dự trù theo ngày dự trù; tìm mã BN không xét thời gian); y lệnh không có dịch vụ thực hiện hiện một dòng đại diện; trạng thái dòng theo loại (nhập kết quả theo dịch vụ ở `ServiceExecute`, `SurgServiceReqExecute`, còn lại theo y lệnh; y lệnh khám ghi chờ/đủ kết quả CLS; TG kết thúc lấy của y lệnh khi cần); màu chữ dòng như màn cũ; hàng lọc thứ ba (Dịch vụ, Diện điều trị, Hợp đồng KSK, Kê đơn CLS, Nợ viện phí, Có KQ ở phòng xét nghiệm); tự động tải lại theo `HIS.EXECUTE_ROOM.MAX_TIME_AUTO_RELOAD`; nút Yêu cầu tạm ứng ở phòng cấp cứu; kiểm thẻ BHYT trên cổng trước khi xử lý khám (`IsCheckHeinCard`). Cột Accession đổi sang trường `ACCESSION_NUMBER`. `UCExecuteRoomV2.Designer.cs` sửa trực tiếp để thêm các ô mới. |

| 29/11/2026 | ngoquanghunga6 | Làm giống màn Xử lý yêu cầu ở bốn chỗ: nút mã vạch, số Accession, nút In chỉ ở dòng y lệnh Siêu âm, Nội soi, TDCN, CĐHA (dòng khác để trống ô); phòng khám hiện thêm Số điện thoại, TT xử trí, Loại ra viện, Kết quả ra viện, Nơi chuyển đến; khung phải dưới thành bộ thẻ "Chỉ định thêm" (chia thẻ con theo loại dịch vụ) | "Phiếu chỉ định" | "Phiếu trả kết quả" (văn bản EMR, chỉ nạp khi đứng ở thẻ phiếu), nhớ thẻ đang chọn; bộ lọc thành bảng, mỗi ô lọc tối thiểu đủ hiện "Chưa kết thúc" và nút, thiếu chỗ thì giảm số cột, thêm hàng. Khung Thông tin bệnh nhân cao theo nội dung, các dòng giữ chiều cao cố định, phần thừa dồn xuống khoảng trống cuối khung; thanh ngăn giữ phía khung thông tin (`FixedStyle = LeftTop`). Thêm tham chiếu `HIS.UC.ViewEmrDocument`, `EMR.SDO`; `UCExecuteRoomV2.Designer.cs` sửa trực tiếp. |
| 29/11/2026 | ngoquanghunga6 | Sửa lỗi bố cục trên HIS thật (màn 1910): nội dung chỉ rộng khoảng 1590 và dịch sang phải mỗi lần bấm. Nguyên nhân: bảng lọc đặt cột tuyệt đối có tổng bằng bề rộng ô danh sách, bảng cần rộng hơn vài điểm ảnh nên đẩy ô danh sách rộng thêm, lần xếp sau lại lấy bề rộng mới (vòng tăng dần); khi thu nhỏ, bảng giữ bề rộng cũ làm bố cục rộng hơn màn, bấm control thì cuộn ngang. Sửa: bề rộng lấy từ bề rộng màn trừ khung phải và thanh ngăn, cột ô lọc là cột phần trăm, chỉ xếp lại khi bề rộng đổi và sau khi bố cục đổi cỡ xong; nhãn "Đang gọi" co được. |
| 29/11/2026 | ngoquanghunga6 | Cột Trạng thái thành cột biểu tượng như màn Xử lý yêu cầu (bộ hình của màn cũ, `imageListStatus`; tam giác cho y lệnh khám chờ/đủ kết quả CLS), rê chuột thấy chữ, Xuất Excel vẫn ra chữ. Bộ lọc không còn ô trống: mọi nhãn cùng độ rộng; ô lọc đang hiện xếp nối tiếp, từ hàng thứ tư cột đầu cũng nhận ô lọc, ô cuối giãn tới hết hàng, ô ẩn không giữ chỗ. Sửa lỗi nhóm lọc giữ chiều cao cũ khi số hàng đổi lúc mở màn (hàng cuối đè lên hàng thẻ đếm): xếp bảng lọc sau khi khối cập nhật bố cục kết thúc. `UCExecuteRoomV2.Designer.cs`, `UCExecuteRoomV2.resx` sửa trực tiếp. |
| 29/11/2026 | ngoquanghunga6 | Cột Tên bệnh nhân và cột Dịch vụ chỉ định thành chip hai dòng (bệnh nhân: tên, Cấp cứu, Ưu tiên; giới, tuổi, mã BN, Nội trú, đối tượng; dịch vụ: tên, i/n, gạch ngang khi không thực hiện; mã, số lượng và đơn vị, đơn giá); ẩn các cột NS, Giới, Mã BN, Đối tượng, Mã DV, Đơn giá (vẫn có trong Excel); dòng lưới cao hai hàng chữ. Ô chọn Thư ký co được tới độ rộng một tên ngắn để hàng trạng thái vừa màn 1366 với chữ tiếng Việt thật. Thêm khóa `PatientChip.*` trong `Lang.vi/en.resx`. |
| 29/11/2026 | ngoquanghunga6 | Gộp tiếp thành chip hai dòng: Thực hiện (bắt đầu → kết thúc; máy xử lý), Nơi chỉ định (khoa; phòng, thời gian chỉ định), Mã ĐT / Mã YL; số Accession thành nhãn trong chip dịch vụ. Ẩn các cột Accession, TG kết thúc, Máy xử lý, Phòng chỉ định, TG chỉ định, Mã y lệnh (vẫn có trong Excel, ba cột chip ra Excel đúng tên cột gốc). Ô không có dữ liệu để trống. Dòng y lệnh không có dịch vụ để trống cột Dịch vụ (trước ghi tên loại y lệnh). Bỏ cố định cột Gọi, STT, Trạng thái, Tên bệnh nhân. Thêm khóa `colExecuteChip`, `colRequestChip`, `colCodeChip`, `ServiceChip.Accession` trong `Lang.vi/en.resx`. |
| 29/11/2026 | ngoquanghunga6 | Gộp cột Gọi và cột STT thành một chip (số thứ tự trên, "Gọi" dưới; bấm cả chip để gọi); cột STT ẩn trên màn, vẫn có trong Excel. Bỏ viền các chip. Thêm khóa `UCExecuteRoomV2.colCallChip.ToolTip` trong `Lang.vi/en.resx`. |
| 29/11/2026 | ngoquanghunga6 | Đơn giá trong chip dịch vụ kèm "đ"; chip Thực hiện ghi rõ "Bắt đầu …" / "Kết thúc …"; chip Nơi chỉ định rộng tối đa 52 ký tự; bỏ đường kẻ dọc của lưới; cột Ghi chú người chỉ định đặt ngay sau chip dịch vụ, chữ hai dòng ngắt theo từ. Thêm khóa `ExecuteChip.Begin`, `ExecuteChip.End`, `ServiceChip.Price` trong `Lang.vi/en.resx`. |
| 29/11/2026 | ngoquanghunga6 | Nút mã vạch và nút In thành hai biểu tượng trơn trong chip dịch vụ (ẩn hai cột nút); tên dịch vụ dài xuống hai dòng; dòng lưới cao ba hàng chữ, chữ trong chip canh giữa. Thêm `ServiceChipAction` trong `EnumExecuteRoomV2.cs`. |
| 29/11/2026 | ngoquanghunga6 | Bỏ nhãn "1/2", "2/2" trên tên dịch vụ: các dịch vụ cùng y lệnh đã nhận ra qua cùng số STT, cùng mã y lệnh, nằm liền nhau. |
| 29/11/2026 | ngoquanghunga6 | Ghi chú người chỉ định vào chip dịch vụ thành dòng thứ ba (chữ nhỏ nghiêng); dịch vụ có ghi chú thì tên một dòng. Ẩn cột Ghi chú người chỉ định (vẫn có trong Excel, sau cột Dịch vụ chỉ định). |
| 29/11/2026 | ngoquanghunga6 | Ghi chú người chỉ định xuống dòng cho tới hết chữ, dòng lưới đó tự cao lên (`gridViewSereServ_CalcRowHeight`); tên dịch vụ vẫn được hai dòng khi có ghi chú. Chip Thực hiện chữ nhỏ, không đậm. |
| 29/11/2026 | ngoquanghunga6 | Nhãn trong chip đổi sang nền nhạt chữ cùng màu (trừ "Cấp cứu" giữ nền đỏ đậm); tên dịch vụ xuống dòng cho tới hết chữ, không giới hạn hai dòng. |
| 29/11/2026 | ngoquanghunga6 | Chip Thực hiện ba dòng: "Bắt đầu" giờ, "Kết thúc" giờ, máy xử lý; chữ nhãn mờ, giờ rõ, đủ năm, thẳng cột. Giờ chỉ định trong chip Nơi chỉ định đủ năm. Khóa `ExecuteChip.Begin`, `ExecuteChip.End` chỉ còn chữ nhãn. |
| 29/11/2026 | ngoquanghunga6 | Chip STT và chip Tên bệnh nhân dùng nền chung như các chip khác (nền xanh trước đây trùng màu dòng đang chọn); số và chữ "Gọi" giữ màu xanh. |
| 29/11/2026 | ngoquanghunga6 | Thứ tự cột mặc định: STT, Trạng thái, Tên bệnh nhân, Mã ĐT / Mã YL, Dịch vụ chỉ định, Nơi chỉ định, Thực hiện (`SetGridColumnOrder`). Nhãn "Nội trú" và nhãn đối tượng chuyển từ chip bệnh nhân sang chip Mã ĐT / Mã YL; chip bệnh nhân chỉ còn nhãn Cấp cứu, Ưu tiên. |
| 29/11/2026 | ngoquanghunga6 | Khung Thông tin bệnh nhân thành bốn thẻ Bệnh nhân, Bảo hiểm, Chẩn đoán, Điều trị (`PatientCardView.cs`, `UCExecuteRoomV2___PatientCards.cs`), dựng từ các nhãn cũ (các dòng nhãn ẩn); mục trống, thẻ trống không hiện; chữ dài xuống dòng; có thanh cuộn. Khác tệp thiết kế của viện (khung dạng dòng nhãn), nội dung các mục giữ nguyên. Thêm khóa `PatientCard.*` trong `Lang.vi/en.resx`. |
| 29/11/2026 | ngoquanghunga6 | Cột trái rộng vừa lưới, khung phải nhận phần còn lại (`FitPanelToGrid`); bỏ thanh ngăn dọc `splitterMain`. Thứ tự cột đặt cả trong Designer. Thẻ Bảo hiểm tách Số thẻ, Hạn thẻ thành hai dòng (khóa `PatientCard.CardNumber`, `PatientCard.CardExpiry`). |
| 29/11/2026 | ngoquanghunga6 | Dòng y lệnh không có dịch vụ: cột Dịch vụ ghi chữ mờ nghiêng "Chưa có dịch vụ" (khóa `ServiceChip.NoService`), không vẽ chip. |
| 29/11/2026 | ngoquanghunga6 | Chữ ô trống đổi thành "Không có công khám" (y lệnh khám) hoặc "Không có dịch vụ thực hiện" (khóa `ServiceChip.NoExamFee`, `ServiceChip.NoService`). Gộp biểu tượng trạng thái vào chip STT, ẩn cột Trạng thái (vẫn có trong Excel, sau cột STT). |
| 29/11/2026 | ngoquanghunga6 | Biểu tượng trạng thái chuyển từ chip STT sang chip Thực hiện (tránh hiểu là trạng thái gọi). Bỏ cột Mã ĐT / Mã YL: mã điều trị cùng nhãn Nội trú, đối tượng thành dòng 3 chip Bệnh nhân; mã y lệnh thành dòng 3 chip Chỉ định (đổi tên từ Nơi chỉ định). Excel: Mã điều trị sau Mã BN, Trạng thái sau TG bắt đầu, Mã y lệnh sau TG chỉ định. |
| 30/11/2026 | ngoquanghunga6 | Gộp chip Chỉ định vào chip Dịch vụ chỉ định (phần chỉ định dưới đường kẻ mảnh), bỏ chữ mờ ở dòng y lệnh không có dịch vụ. Ẩn các lọc ít dùng (Giới tính, Diện điều trị, Hợp đồng KSK, Kê đơn CLS, Nợ viện phí), nút Làm mới và ô chọn Trạng thái; thêm thẻ "Chưa kết thúc" (mặc định) và "Gọi nhỡ" (khóa `Card.NotFinished`, `Card.MissCall`). Khung Thông tin bệnh nhân cao vừa thẻ, bỏ thanh ngăn dưới khung (`FitPatientPanelHeight`). |
| 30/11/2026 | ngoquanghunga6 | Bộ lọc chỉ còn Thời gian, ô bệnh nhân, Từ khóa, Tìm, Có KQ (ẩn các ô chọn còn lại, Máy xử lý). Chữ trong chip canh trên. Cột cuối giãn lấp chỗ trống của lưới (`StretchLastColumn`). Thẻ bệnh nhân xếp cạnh nhau khi đủ rộng, các mục trong thẻ chạy nối trên một dòng. Đặt lại thứ tự cột sau lần nạp dữ liệu đầu và ghi thứ tự cột, chỗ dời cột vào LogSystem (STT bị dời ra cuối trên một số máy). |
| 30/11/2026 | ngoquanghunga6 | Bỏ thanh cuộn ngang của lưới khi các cột rộng thêm 1–2 điểm ảnh: khung phải luôn hẹp lại khi danh sách cần thêm chỗ (trước bỏ qua lệch ≤ 2 điểm ảnh), cột cuối co lại tối đa 8 điểm ảnh khi các cột lố; khung phải tối thiểu khoảng 44 ký tự (trước 48) để màn 1366 phóng chữ 125% không cuộn ngang. |
| 30/11/2026 | ngoquanghunga6 | Sửa dòng lưới cắt mất dòng cuối của chip dịch vụ khi khoa/phòng chỉ định dài xuống dòng: chiều cao dòng tính từ đúng nội dung chip và cùng bề rộng xuống dòng với lúc vẽ (`GetChipWrapWidth`, `MeasureChipTextHeight`). |
| 30/11/2026 | ngoquanghunga6 | Sửa khung thẻ bệnh nhân đè lên đầu bộ thẻ Chỉ định thêm (dải xám) khi đổi sang bệnh nhân có thẻ thấp hơn: bố cục không thu nhỏ khung thẻ theo ô, nay chiều cao khung thẻ đặt theo ô sau mỗi lần đổi (`FitPatientCardViewToItem`). |
| 30/11/2026 | ngoquanghunga6 | Hai hàng dưới cùng tự xuống dòng khi thiếu chỗ (`UCExecuteRoomV2___BottomBar.cs`): màn 1280×1024, 1280×720, 1093×614 (1366 phóng chữ 125%) không còn rộng hơn cửa sổ. Các ô lọc ẩn đưa ra khỏi bảng lọc (bỏ khoảng trống dưới bộ lọc). "Có KQ" ẩn hẳn, đặt ẩn trong Designer. Nút "Thêm" ở khung Chỉ định thêm đổi thành "Chỉ định" (khóa `UCExecuteRoomV2.btnAddService.Text`). |
| 30/11/2026 | ngoquanghunga6 | Khung Chỉ định thêm làm giống khung "Dịch vụ chỉ định" của màn Xử lý yêu cầu: thay lưới bằng UC `HIS.UC.TreeSereServ7V2` (dịch vụ cả hồ sơ, lọc y lệnh con), thêm thẻ "Khám bệnh" (ẩn hiện theo loại y lệnh như màn cũ), số phiếu hoàn thành/tổng trên thẻ loại, chấm trạng thái phiếu, xem kết quả, gửi lại yêu cầu xét nghiệm, cột Chú ý, Số phiếu. Bỏ `ADO/AdditionADO.cs`, thêm `___ExamTab.cs`, `ADO/ExamDetailADO.cs`, tham chiếu `HIS.UC.TreeSereServ7V2`. |
| 30/11/2026 | ngoquanghunga6 | Khung Thông tin bệnh nhân chưa có thẻ (chưa chọn dòng) để nền trắng; có thẻ mới dùng nền xám nhạt (`PATIENT_PANEL_EMPTY_BACK`). |
| 30/11/2026 | ngoquanghunga6 | Sửa khung Chỉ định thêm trống và khung bệnh nhân thiếu hạn thẻ: dòng lấy từ `GetViewGpbl` có thể không có `TDL_TREATMENT_ID`, nay lấy mã hồ sơ từ y lệnh khi ghép y lệnh vào dòng (`JoinServiceReq`). |
| 30/11/2026 | ngoquanghunga6 | Hàng thẻ Tất cả / Khám bệnh / thẻ loại dịch vụ đưa ra ngoài, đứng đầu hàng thẻ chung với Phiếu chỉ định, Phiếu trả kết quả; bỏ thẻ "Chỉ định thêm" (ẩn hàng thẻ của `tabRightBottom`, `ShowTabHeader = False`). |
| 30/11/2026 | ngoquanghunga6 | Nút "Chỉ định" dời xuống hàng nút dưới (sau "Hủy bắt đầu", trước "Danh sách y lệnh"), chỉ hiện ở phòng có dịch vụ CĐHA, siêu âm, nội soi, TDCN (`V_HIS_SERVICE_ROOM` của phòng, `InitAddServiceButton`); Designer đặt ẩn sẵn. Khung Chỉ định thêm chỉ còn Tổng tiền ở đáy. |
| 30/11/2026 | ngoquanghunga6 | Nút "Chỉ định" mờ khi chưa chọn dòng (`InitEnableControl`); thời gian chỉ định mở `AssignService` là thời điểm bấm, như `btnAssignService_Click` của màn cũ. |
| 30/11/2026 | ngoquanghunga6 | Thẻ Thông tin bệnh nhân rộng theo chữ, cân chiều cao trong hàng (`PatientCardView.BalanceRow`), khung tối đa 65% chiều cao. Bộ lọc: Từ khóa sát ngày, ô Từ khóa giãn hết chỗ, nút Tìm sát mép phải. Thẻ "Tất cả" đứng trước "Chưa kết thúc"; số đếm bỏ ngoặc (`Card.*` trong `Lang.vi/en.resx`). Cột STT hẹp hơn; chip dịch vụ giới hạn 46 ký tự cho tên, dòng chi tiết không bị cắt. |
| 30/11/2026 | ngoquanghunga6 | Sửa cột STT bị dời ra cuối: trên HIS, cột ô chọn của lưới (`DX$CheckboxSelectorColumn`) là cột hiện ở vị trí 0, `SetGridColumnOrder` giờ đặt thứ tự từ sau cột này (nhật ký cho thấy STT bị đẩy về cuối). Bộ lọc hai hàng gọn, thẻ trạng thái rộng theo chữ (`FitCardWidths`) để cột trái chỉ rộng vừa lưới. |
| 30/11/2026 | ngoquanghunga6 | Thu gọn chiều ngang danh sách: thẻ Cấp cứu, Ưu tiên, Nội trú, đối tượng bệnh nhân chuyển xuống một dòng riêng dưới mã điều trị (xếp từ trái); cột Thực hiện đặt nhãn "Bắt đầu", "Kết thúc" trên một dòng và giờ ở dòng dưới. Dòng nào cần nhiều dòng hơn thì tự cao thêm. |
| 01/12/2026 | ngoquanghunga6 | Sửa khoảng trống thừa bên phải danh sách lúc mới mở màn (lần đầu khung bệnh nhân được tính khi lưới chưa xếp xong; nay tính lại sau khi bố cục ổn định). Phần rộng còn thừa của danh sách dồn vào cột Dịch vụ thay cho cột Thực hiện; cột Thực hiện chỉ rộng bằng giờ, tên máy xuống dòng (tối đa 3 dòng, dài hơn mới "..."). Bỏ dòng "Tổng tiền" và hàng nút Thu gọn/lọc dưới cây dịch vụ khung bên phải để cây lấp hết thẻ. Thẻ trạng thái dùng tên ngắn (Chờ, Đang làm, Xong, Chưa xong…), tên đầy đủ ở gợi ý khi rê chuột, lề chữ hẹp hơn. |
| 01/12/2026 | ngoquanghunga6 | Khung "Chỉ định thêm" bỏ cây `HIS.UC.TreeSereServ7V2` và hàng thẻ theo loại: thay bằng hàng chip (`AdditionChipBar`: Tất cả, Khám bệnh, mỗi loại dịch vụ một chip xanh khi xong hết hoặc cam kèm "đã xong/tổng phiếu", rồi Phiếu chỉ định, Phiếu trả kết quả; chip tự xuống dòng) và khung thẻ phiếu tự vẽ (`ServiceReqCardView`: nhóm theo loại, mỗi phiếu một thẻ có chấm trạng thái, mã phiếu, STT với phiếu khám, phòng và khoa thực hiện, các dịch vụ; biểu tượng xem kết quả theo `ShowResultWhenReqComplete`, gửi lại phiếu xét nghiệm). Bấm chip loại thì lọc thẻ theo loại. Luôn hiện mọi dịch vụ của hồ sơ (như lựa chọn "Tất cả" của cây cũ). |
| 01/12/2026 | ngoquanghunga6 | Thẻ phiếu (`ServiceReqCardView`) rộng hết khung, xếp dọc theo nhóm, không còn thẻ dài nhảy sang cột bên cạnh; phiếu nhiều dịch vụ chia dịch vụ thành cột trong thẻ (mỗi cột tối thiểu 44 ký tự, điền từ trên xuống), mã dịch vụ cùng cột thẳng hàng. Sáu nút lọc trạng thái (Tất cả, Chưa xong, Chờ, Đang làm, Xong, Gọi nhỡ) thay bằng hàng chip `AdditionChipBar` (thêm màu riêng từng chip `AccentColor`), chip tự xuống dòng khi cột danh sách hẹp; bấm chip lọc như nút cũ (`SelectStatus`). |
| 01/12/2026 | ngoquanghunga6 | Bỏ thanh tiêu đề và viền nhóm "Thông tin bệnh nhân" (`GroupBordersVisible = false`, đệm 0) để dành chỗ cho thẻ bệnh nhân và hàng chip. Khung dưới hàng chip (thẻ phiếu, phiếu chỉ định, phiếu trả kết quả) không còn viền: nhóm tab `tabRightBottom` luôn vẽ khung trang (không có thuộc tính tắt), nên các ô nội dung được chuyển ra cột chứa nó và nhóm tab bị ẩn (`FillRightBottomPages`); chip nào thì hiện ô đó (`ShowRightBottomItems`), nhóm tab ẩn vẫn giữ trang đang chọn cho phần tải tài liệu EMR. Khung thẻ phiếu và khung bệnh nhân (kể cả khi chưa chọn bệnh nhân) dùng chung nền xám nhạt `PATIENT_PANEL_BACK`. Mở màn luôn chọn chip "Tất cả"; bỏ nhớ trang tab theo ControlState. |
| 01/12/2026 | ngoquanghunga6 | Khung thẻ phiếu dùng thanh cuộn mảnh tự vẽ `ThinScrollBar` thay thanh cuộn DevExpress: rộng 10px, đầu kéo 6px bo tròn màu xám chip, đậm khi rê chuột, không có mũi tên; kéo đầu kéo, bấm rãnh để lật một trang, lăn chuột; nền trùng nền khung. |
| 01/12/2026 | ngoquanghunga6 | Khung thẻ bệnh nhân (`PatientCardView`) và lưới danh sách cũng dùng `ThinScrollBar`. Lưới: ô của lưới chứa một khung (`gridHost`) gồm lưới và thanh mảnh bên phải, khung tự vẽ viền 1px, lưới bỏ viền và ẩn thanh cuộn dọc của DevExpress; thanh theo dòng đầu đang hiện (`TopRowIndex`, cập nhật khi cuộn và sau mỗi lần vẽ lưới), kéo thanh thì cuộn lưới (`UCExecuteRoomV2___GridScroll.cs`). Tính bề rộng lưới (`FitPanelToGrid`, kéo giãn cột cuối) theo bề rộng thanh mảnh thay bề rộng thanh cuộn hệ thống. |
| 01/12/2026 | ngoquanghunga6 | Sửa cột danh sách bị co hẹp làm thanh phân trang hiện thanh cuộn ngang: `FitPanelToGrid` giữ cột đủ rộng cho hàng trạng thái bằng tổng bề rộng 6 nút, nay 5 nút ẩn và ô còn lại chứa thanh chip (bề rộng tối thiểu 1px); dùng `AdditionChipBar.SingleLineWidth` (bề rộng các chip trên một dòng) thay cho tổng đó. |
| 01/12/2026 | ngoquanghunga6 | Thanh phân trang không còn hiện thanh cuộn: `UcPaging` có bố cục riêng, hiện thanh cuộn khi nhỏ hơn kích thước tối thiểu của bố cục đó; ô `lciUcPaging1` nay lấy đúng kích thước tối thiểu ấy (ngang và cao, đo lại sau khi nạp trang, `FitPagingItem`), và cột danh sách giữ đủ rộng cho cả hàng phân trang (`PagingRowWidth`). Không sửa thư viện `Inventec.UC.Paging`. |
| 01/12/2026 | ngoquanghunga6 | Ẩn nút xuất Excel (XLS) có sẵn trong thanh phân trang (`HidePagingExportButton`, ẩn ô chứa `btnPrint` của `UcPaging` từ phía plugin): nút này xuất nguyên lưới như đang vẽ, các cột chip ra file trống; giữ nút "Xuất Excel" của màn (`ExportRows`). Tiêu đề cột của lưới danh sách tự vẽ không viền (`CustomDrawColumnHeader`): nền xám nhạt như chip, chữ tiêu đề, phần bên trong do lưới vẽ (ô chọn tất cả, mũi tên sắp xếp). Nút "Tìm" không nhận tiêu điểm (`AllowFocus = false`): sau khi bấm không còn viền "đang giữ tiêu điểm" của skin; Ctrl+F vẫn gọi tìm kiếm. |
| 01/12/2026 | ngoquanghunga6 | `ThinScrollBar` thêm phần đầu `TopInset`/`TopInsetColor` nằm ngoài rãnh cuộn: thanh cuộn của lưới danh sách để phần đầu cao bằng hàng tiêu đề cột, tô cùng màu tiêu đề, rãnh bắt đầu từ dòng đầu tiên; hết ô trắng cạnh hàng tiêu đề. |
| 18/12/2026 | ngoquanghunga6 | Theo phản hồi BV ĐH Y Dược Hoàng Anh Gia Lai: hiện các ô lọc như màn cũ (khoa, phòng chỉ định, đối tượng, loại dịch vụ, dịch vụ, máy xử lý, giới tính, diện điều trị, hợp đồng KSK, kê đơn CLS, nợ viện phí, "Có KQ"); ô trạng thái vẫn ẩn vì đã có thanh thẻ trạng thái. Nút Xử lý rộng theo chữ dài nhất để "Hủy kết thúc (Ctrl X)" không bị cắt chữ. |
| 18/12/2026 | ngoquanghunga6 | Vùng lọc thu gọn/mở rộng (`UCExecuteRoomV2___FilterToggle.cs`): thu gọn chỉ còn thời gian, ô bệnh nhân, từ khóa trên một hàng; nút "Thu gọn"/"Mở rộng (n)" (n = số ô đang ẩn còn giá trị lọc). Chuột phải nút chọn Tự động (thu gọn khi danh sách còn dưới 3 dòng), Luôn thu gọn, Luôn mở rộng; nhớ theo máy (ControlState `FilterCollapsed`). Bảng lọc xếp lại theo bề rộng (1–4 cột ô), đặt tạm ô ra hàng riêng trước khi xếp để DevExpress không dời ô chồng lên nhau. |
| 18/12/2026 | ngoquanghunga6 | Giảm giật khi mở màn và khi đổi dòng: bố cục Load dựng trong 3 khối cập nhật; danh sách Thư ký (ACS_USER) nạp nền sau khi hiện màn; hợp đồng KSK nạp khi cần; danh sách nạp song song (`LoadListDataAsync`), các tra cứu dựng một lần (`UCExecuteRoomV2___Lookups.cs`); khung bệnh nhân, tab phụ, tài liệu EMR nạp không chặn, bỏ kết quả của dòng cũ khi đã chọn dòng khác; tự tải lại chạy nền, giữ dòng đang chọn và vị trí cuộn; lọc phía máy chủ chờ 300 ms sau thay đổi cuối. Ghi thời gian từng bước Load vào log (`UCExecuteRoomV2.Load timing`). |
| 19/12/2026 | ngoquanghunga6 | Trạng thái dòng chỉ theo y lệnh: chưa xử lý là Chờ, đang xử lý là Đang làm (kể cả dịch vụ nhập kết quả riêng đã lưu kết quả), đã Kết thúc là Xong (trước đây dịch vụ đã lưu kết quả sang Xong khi y lệnh chưa Kết thúc). |
| 19/12/2026 | ngoquanghunga6 | Cột danh sách rộng theo lưới ở cả hai chế độ lọc, mở rộng không làm danh sách giãn và khung bệnh nhân co lại. Bảng lọc mở rộng: cột đầu rộng bằng hàng thời gian; bỏ cột nút riêng, "Có KQ", "Tìm", "Làm mới", "Thu gọn" nằm cuối dòng lọc cuối. |
| 19/12/2026 | ngoquanghunga6 | Thu gọn nhanh (2,5 s còn khoảng 0,15 s): gỡ/gắn các ô lọc trong một lần cập nhật bố cục (`SyncConditionalFilterItems`), bật/tắt vùng lọc trong một khối và vẽ lại một lần; log thời gian từng bước (`filter toggle`). |
| 19/12/2026 | ngoquanghunga6 | Mở màn không còn nhảy hình (`UCExecuteRoomV2___LoadingCover.cs`): nền trơn phủ màn từ lúc tạo, cửa sổ chờ `frmWaitForm` của HIS với SplashScreenManager riêng (WaitingManager tự đóng cửa sổ của nó 4 giây sau mỗi lần Hide, HIS gọi Hide ngay trước Load); gỡ nền và đóng cửa sổ chờ một lần khi Load và các lần xếp lại xong. |
| 19/12/2026 | ngoquanghunga6 | Loại thời gian (Ngày / Tháng / Khoảng ngày) chọn từ nhãn thay cho combo (`UCExecuteRoomV2___TimeTypeLabel.cs`): nhãn "Tháng" kèm mũi tên tự vẽ nằm ở chỗ chữ "Thời gian:", căn phải như các nhãn bên dưới, bấm vào hiện menu ba loại; combo `cboTimeType` vẫn giữ (ẩn) để lọc, lưu trạng thái, tải lại chạy như cũ. Sau mỗi lần xếp bảng lọc, nhãn được nới/thu theo vị trí thật của ô ngày và ô Bệnh nhân để hai ô thẳng mép trái. |
| 19/12/2026 | ngoquanghunga6 | Chọn Khoảng ngày không còn đẩy giao diện: cột đầu bảng lọc luôn rộng bằng hàng thời gian của Khoảng ngày (loại thời gian + hai ô ngày), ở Ngày/Tháng ô ngày giãn ra cho bằng; ô "từ ngày" của Khoảng ngày (ẩn hai mũi tên) thu bằng ô "đến ngày". Cột "đến ngày" của bảng chỉ tạo khi chọn Khoảng ngày (cột rộng 0 vẫn chiếm vài pixel sau khi từng có ô, làm các ô dưới lệch khi trả lại Ngày/Tháng). Đổi loại thời gian thì tính lại bề rộng khung bệnh nhân. |

## 9. Test Cases

### Danh sách và lọc
- [ ] Ở phòng xử lý, menu có thêm một mục "Xử lý yêu cầu khám/cls/pttt" (mã `HIS.Desktop.Plugins.ExecuteRoomV2`); mở ra dạng tab. Màn Xử lý yêu cầu vẫn chạy như cũ.
- [ ] Cùng phòng, cùng ngày, cùng trạng thái: tập y lệnh trên màn này trùng tập y lệnh của màn Xử lý yêu cầu (phòng khám, phòng xét nghiệm, phòng CĐHA, phòng phẫu thuật thủ thuật); không có đơn thuốc, đơn máu, y lệnh giường.
- [ ] Mặc định lọc hôm nay: mỗi dịch vụ một dòng, đủ 24 cột; y lệnh hai dịch vụ ra hai dòng liền nhau, cùng số STT, cùng mã y lệnh. Y lệnh khám không có dịch vụ hiện một dòng, cột Dịch vụ ghi chữ mờ "Không có công khám".
- [ ] TG bắt đầu, TG kết thúc, Máy xử lý, Đơn giá, Ghi chú người chỉ định của từng dòng khớp dữ liệu của dịch vụ đó.
- [ ] Trạng thái: y lệnh CĐHA đang xử lý có một dịch vụ đã trả kết quả thì dòng đó Đã thực hiện, dòng còn lại Đang thực hiện; y lệnh khám, xét nghiệm đang xử lý thì mọi dòng Đang thực hiện, kết thúc thì Đã thực hiện và có TG kết thúc; y lệnh khám chờ CLS ghi "Đang thực hiện - chờ CLS".
- [ ] Sáu thẻ trạng thái đếm đúng, mặc định "Chưa kết thúc"; bấm thẻ thì lưới lọc theo; "Gọi nhỡ" ra đúng các dòng đã gọi mà chưa xử lý. Không còn ô chọn Trạng thái, nút Làm mới, các ô Giới tính, Diện điều trị, Hợp đồng KSK, Kê đơn CLS, Nợ viện phí.
- [ ] Các lọc Thời gian, Khoa chỉ định, Phòng chỉ định, Đối tượng, Loại dịch vụ, Máy xử lý, Dịch vụ cho kết quả đúng; không có "Có KQ" ở mọi phòng, kể cả lúc mở màn. Ô tìm ra đúng theo mã BN (mọi ngày), tên BN, mã giường; ô Từ khóa tìm được. Khung Thông tin bệnh nhân cao vừa thẻ, bộ thẻ Chỉ định thêm nhận phần còn lại.
- [ ] Bật `MOS.HIS_SERVICE_REQ.IS_MOVING_TO_EXECUTE_ROOM_BY_USE_TIME`: y lệnh dự trù hiện vào ngày dự trù.
- [ ] Màu chữ dòng như màn Xử lý yêu cầu (BHYT xanh dương, KSK xanh lá, màu phân loại bệnh nhân, cấp cứu); y lệnh ưu tiên in đậm.
- [ ] Dòng "Hiển thị x–y / n dịch vụ · m bệnh nhân", đổi số dòng mỗi trang, chuyển trang đúng. Xuất Excel ra đúng các dòng đang lọc (mọi trang).
- [ ] Màn ở độ rộng 1366 không vỡ bố cục; ở 1280×1024, 1280×720 và 1366 phóng chữ 125% không có thanh cuộn ngang, hàng nút dưới xuống dòng, không nút nào bị cắt.
- [ ] Dưới bộ lọc không có khoảng trống; nút ở khung Chỉ định thêm ghi "Chỉ định".

### Thao tác
- [ ] Xử lý (Ctrl X) một dòng chưa bắt đầu: y lệnh được bắt đầu, mở đúng màn xử lý theo loại (nhập kết quả, khám, xét nghiệm, phẫu thuật thủ thuật); lưu hoặc kết thúc khám xong quay lại, danh sách và SLYC, SLDV cập nhật.
- [ ] Y lệnh hai dịch vụ CĐHA: chọn dòng 2/2 rồi Xử lý hoặc bấm đúp thì màn nhập kết quả đứng sẵn ở dịch vụ thứ hai. Mở màn nhập kết quả từ màn Xử lý yêu cầu vẫn như trước.
- [ ] Các kiểm trước khi xử lý cho kết quả như màn Xử lý yêu cầu (giờ y lệnh, giới hạn số khám, khám sớm theo APP, số phim, trùng thời gian, ký phiếu chỉ định); bật `IsCheckHeinCard`, y lệnh khám BHYT tạo hôm trước chưa bắt đầu và cổng báo lỗi thẻ thì hiện thông báo, mở màn Đối tượng bệnh nhân, không xử lý.
- [ ] Hủy bắt đầu, Danh sách y lệnh, Lịch sử điều trị, Chuyển phòng, Bảng kê (F5) chạy như ở màn Xử lý yêu cầu, đúng bệnh nhân. Ở phòng cấp cứu có nút Yêu cầu tạm ứng.
- [ ] Gọi (F6), Gọi lại (F7), Gọi BN nhỡ, BN không vào, cột Gọi chạy như ở màn Xử lý yêu cầu, cả chế độ CPA và đọc loa.
- [ ] Khung thông tin bệnh nhân đổi theo dòng đang chọn, đủ các mục. Ở phòng khám có Số điện thoại, TT xử trí; y lệnh khám Kết thúc điều trị có thêm Loại ra viện, Kết quả ra viện, Nơi chuyển đến; phòng xét nghiệm, X quang, phòng mổ không có các dòng này.
- [ ] Nút mã vạch, số Accession, nút In chỉ có ở dòng y lệnh Siêu âm, Nội soi, TDCN, CĐHA; dòng khám, xét nghiệm, phẫu thuật thủ thuật để trống ba ô.
- [ ] Chọn thẻ Phiếu chỉ định, Phiếu trả kết quả: hiện văn bản của y lệnh dòng đang chọn, đổi dòng thì đổi văn bản; ở thẻ Chỉ định thêm thì không nạp văn bản; đóng mở lại màn vẫn đứng ở thẻ đã chọn.
- [ ] Ở 1366 và 1920 mọi ô lọc đủ hiện "Chưa kết thúc" kèm nút; kéo thanh ngăn sang phải thì ô lọc xuống hàng thay vì co lại.
- [ ] Ở 1280, 1366, 1600, 1920 và khi kéo thanh ngăn, đổi cỡ cửa sổ: bộ lọc không có ô trống, nhãn thẳng cột, hàng cuối không đè hàng thẻ đếm, không để trống chỗ.
- [ ] Chip bệnh nhân: tên đậm; y lệnh cấp cứu có nhãn "Cấp cứu", y lệnh ưu tiên có nhãn "Ưu tiên"; dòng dưới đúng giới, tuổi, mã BN; bệnh nhân nội trú có nhãn "Nội trú"; nhãn và nền đúng màu đối tượng (BHYT, KSK, khác).
- [ ] Chip Thực hiện: "Bắt đầu" và "Kết thúc" mờ, giờ rõ dạng dd/MM/yyyy HH:mm, thẳng cột giữa các dòng; dòng 3 máy xử lý. Đơn giá trong chip dịch vụ có "đ". Dịch vụ có ghi chú người chỉ định dài: ghi chú nghiêng hiện đủ chữ, dòng lưới đó cao hơn các dòng khác. Chip Thực hiện chữ nhỏ, không đậm. Lưới không có đường kẻ dọc. Chip Thực hiện có biểu tượng trạng thái bên trái, chưa bắt đầu thì hiện tên trạng thái. Chip Chỉ định: khoa; phòng · giờ chỉ định; mã y lệnh. Chip Bệnh nhân dòng 3: mã điều trị, nhãn Nội trú, đối tượng. Ô không có dữ liệu để trống, không có chip rỗng.
- [ ] Dòng y lệnh Siêu âm, Nội soi, TDCN, CĐHA: chip dịch vụ có biểu tượng mã vạch (trên) và In (dưới), không nền không viền; rê chuột có nền nhạt, con trỏ hình bàn tay; bấm mã vạch hiện mã vạch Accession, bấm In in Mps000503. Dòng khác không có biểu tượng. Tên dịch vụ dài xuống dòng cho tới hết chữ, không cắt giữa từ, dòng lưới cao theo. Nhãn Nội trú, đối tượng, Ưu tiên, Acc nền nhạt; nhãn Cấp cứu nền đỏ đậm.
- [ ] Khung Thông tin bệnh nhân: bốn thẻ Bệnh nhân, Bảo hiểm, Chẩn đoán, Điều trị; mục trống không hiện; CĐ phụ dài xuống dòng đủ chữ; thẻ cao hơn khung thì cuộn được bằng thanh cuộn và con lăn chuột; đổi dòng thì thẻ đổi theo; ở phòng khám có Số điện thoại, TT xử trí.
- [ ] Chip STT: số thứ tự trên, "Gọi" dưới; bấm vào chip thì gọi đúng bệnh nhân của dòng; rê chuột vào chip thì chip tô xanh; y lệnh không có số thứ tự chỉ có chữ "Gọi". Excel có cột STT.
- [ ] Cuộn ngang lưới: không cột nào đứng yên. Xuất Excel: có đủ các cột ẩn, ba cột chip mang tên TG bắt đầu, Khoa chỉ định, Mã điều trị.
- [ ] Chip dịch vụ: tên đậm, không có nhãn số thứ tự dịch vụ; dịch vụ không thực hiện bị gạch ngang; dòng dưới đúng mã, số lượng, đơn vị, đơn giá. Excel có đủ các cột NS, Giới, Mã BN, Đối tượng, Mã DV, Đơn giá.
- [ ] Ở 1366, cỡ chữ 8,75: cả màn vừa khung, không cuộn ngang.
- [ ] Cột Trạng thái: vòng tròn trắng / vàng / đen theo Chờ / Đang / Đã thực hiện; y lệnh khám chờ CLS tam giác xanh, đủ kết quả CLS tam giác vàng; rê chuột thấy chữ; file Excel có cột "Trạng thái" bằng chữ.
- [ ] Khung Chỉ định thêm giống khung Dịch vụ chỉ định của màn cũ cùng bệnh nhân: cùng các thẻ (Tất cả, Khám bệnh ở y lệnh khám, thẻ theo loại kèm số phiếu hoàn thành/tổng), cùng cây nhóm theo phiếu, chấm trạng thái, cột Chú ý, Số phiếu; bấm thẻ thì cây và Tổng tiền đổi theo.
- [ ] Thẻ Khám bệnh chỉ có ở y lệnh khám, hiện đúng lý do khám, bệnh sử, khám, sinh hiệu, BMI, chẩn đoán như màn cũ.
- [ ] Biểu tượng xem kết quả mở đúng màn kết quả theo loại dịch vụ; nút gửi lại ở phiếu xét nghiệm báo thành công/thất bại.
- [ ] Nút Chỉ định mở màn chỉ định, lưu xong cây có dịch vụ mới.
- [ ] SLYC, SLDV đúng như màn Xử lý yêu cầu cùng phòng, cùng ngày. Các ô tích chạy và nhớ trạng thái; có cấu hình `HIS.EXECUTE_ROOM.MAX_TIME_AUTO_RELOAD` thì "Tự động tải lại" đếm lùi và nạp lại.
- [ ] Ô Thư ký chọn được người; đóng rồi mở lại màn vẫn hiện người đó. Xử lý một dòng chưa bắt đầu thì y lệnh ghi đúng thư ký đang chọn; không chọn ai thì y lệnh để trống thư ký.
- [ ] Chuột phải vào một dòng: menu có đủ các mục như hai menu của màn Xử lý yêu cầu, đúng điều kiện hiện; từng mục chạy đúng bệnh nhân, đúng y lệnh, đúng dịch vụ của dòng. Dòng y lệnh không có dịch vụ không có các mục theo dịch vụ. Chọn máy xử lý cho nhiều dòng được tích thì cột Máy xử lý của các dòng đó đổi theo.
