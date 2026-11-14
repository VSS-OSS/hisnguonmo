# Quy trình khám chữa bệnh trên HIS

Trang chia theo bốn đối tượng, mỗi đối tượng một thẻ:

- **Bệnh nhân**: 15 bước từ tiếp đón đến ra viện, trạng thái hồ sơ và giám định BHYT.
- **Thuốc**: vòng đời viên thuốc từ lúc nhập kho đến khi dùng, trả lại hoặc rời kho; thuốc trong đơn; trạng thái phiếu xuất kho.
- **Chỉ định**: vòng đời một chỉ định dịch vụ (y lệnh và dòng dịch vụ), tiền và BHYT.
- **Máu**: vòng đời một đơn vị máu từ lúc nhập kho máu đến khi truyền, thu hồi hoặc rời kho.

Mỗi chặng ghi màn hình (plugin) nào, gọi API nào và API đó ghi vào bảng nào. Nội dung trích từ mã nguồn HIS Desktop, backend MOS và backend EMR.

## Cách xem

Mở `index.html` bằng Chrome hoặc Edge. Lần đầu cần Internet để tải thư viện vẽ sơ đồ (mermaid) và phông chữ; không có mạng thì trang vẫn đọc được, sơ đồ hiện dưới dạng mã.

- Mục lục trên đầu trang luôn hiển thị khi cuộn.
- Mục "15 bước chi tiết" có danh sách bước, bấm để nhảy tới.
- Bảng "API ghi bảng nào" và danh sách tệp mã nguồn của mỗi bước được thu gọn; bấm vào dòng "Bảng được ghi và tệp mã nguồn" hoặc nút "Mở hết bảng chi tiết".

## Thư mục

| Mục | Nội dung |
|---|---|
| `index.html` | Trang chính, một tệp, biểu tượng đã nhúng sẵn |
| `icons/` | Bản gốc của biểu tượng, lấy từ `test/histest/x64/Img/Icon/32` |
| `doi-chieu-code/luong-thuoc.md`, `luong-chi-dinh.md`, `luong-mau.md` | Ghi chép lần theo mã cho ba vòng đời thuốc, chỉ định, máu (14/11/2026): từng chặng kèm tệp và số dòng, mục "Chưa chứng minh được" |
| `doi-chieu-code/kiem-lai-2026-11-14.md` | Kết quả đối chiếu trang với mã nguồn trong `D:\linksoft\code` ngày 14/11/2026: chỗ đã sửa, chỗ chưa kiểm được |
| `doi-chieu-code/buoc-*.md` | Ghi chép đối chiếu chi tiết từng câu của lần kiểm 12/11/2026 |

## Quy ước đường dẫn trong trang

Đường dẫn tính từ `D:\linksoft\code`:

| Viết tắt | Thư mục |
|---|---|
| `FE/<Tên>` | `frontend/hisnguonmo/HIS/Plugins/HIS.Desktop.Plugins.<Tên>` |
| `MOS/` | `backend/mos/MOS.MANAGER` |
| `MOS.DAO/`, `MOS.SDO/` | `backend/mos/MOS.DAO`, `backend/mos/MOS.SDO` |
| `EMR/` | `backend/emr` |

Số dòng ghi trong trang đúng với mã nguồn ngày 14/11/2026; mã thay đổi thì số dòng có thể lệch, tên tệp vẫn dùng để tra.

Riêng các tệp `doi-chieu-code/buoc-*.md` ghi đường dẫn và số dòng theo bản mã nguồn dùng trong lần kiểm 12/11/2026, không trùng hoàn toàn với `D:\linksoft\code`. Chỗ nào hai bản khác nhau thì theo `kiem-lai-2026-11-14.md` và theo trang.

## Khi sửa trang

Mỗi câu trong trang phải tra được trong mã nguồn. Sửa nội dung thì ghi tệp và số dòng vào danh sách "Tệp mã nguồn" của bước đó; câu nào mã không chứng minh được thì ghi rõ là chưa lần hết, không viết theo phỏng đoán.
