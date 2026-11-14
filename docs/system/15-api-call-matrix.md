# Ma trận tham chiếu API — sửa một API thì phải kiểm tra những chỗ nào

> Phạm vi: 3918 URI `api/<controller>/<hành động>` và mọi chỗ trong mã nguồn tham chiếu tới chúng, trực tiếp hoặc gián tiếp qua cache danh mục · Nguồn chính: toàn bộ tệp mã nguồn trong repo, bộ suy URI của cache danh mục (`HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/`) · Mức xác minh: Một phần (sinh tự động từ nguồn; URI ghép chuỗi lúc chạy và mã trong DLL dựng sẵn ở `lib/` không được tính; phần ngoại suy gắn `[Suy luận]`)

Số liệu là ảnh chụp ngày 29/10/2026. File này giải thích cách đọc và cách tra. Bảng theo URI nằm ở bảy phụ lục. Danh sách từng vị trí (tệp, dòng) nằm trong tệp dữ liệu `data/api-call-matrix.tsv`.

## 1. Mục đích và phạm vi

Khi backend đổi một endpoint (đổi tên, đổi tham số, đổi kiểu trả về, bỏ hẳn), nhóm phát triển cần biết những màn hình nào bị ảnh hưởng. Ma trận trả lời câu hỏi đó theo hai mức:

- **Mức module:** bảy phụ lục, mỗi URI một dòng, liệt kê các module có tham chiếu và số chỗ trong từng module.
- **Mức vị trí:** tệp `data/api-call-matrix.tsv`, mỗi tham chiếu một dòng, có đường dẫn tệp và số dòng.

| Phụ lục | Khoảng URI | Số URI |
|---|---|---|
| [15-api-call-matrix-1.md](15-api-call-matrix-1.md) | `api/Account/Login` … `api/HisCareLevel/Update` | 626 |
| [15-api-call-matrix-2.md](15-api-call-matrix-2.md) | `api/HisCarerCard/CancelLost` … `api/HisFormTypeCfgData/Update` | 625 |
| [15-api-call-matrix-3.md](15-api-call-matrix-3.md) | `api/HisFuexServiceReq/GetView` … `api/HisMediStockPeriod/UpdateInventory` | 630 |
| [15-api-call-matrix-4.md](15-api-call-matrix-4.md) | `api/HisMestInventory/Create` … `api/HisSereServPttt/GetView1` | 624 |
| [15-api-call-matrix-5.md](15-api-call-matrix-5.md) | `api/HisSereServPtttTemp/Create` … `api/HisTreatment/UpdateExtraEndInfo` | 693 |
| [15-api-call-matrix-6.md](15-api-call-matrix-6.md) | `api/HisTreatment/UpdateFundInfo` … `api/sdaProvince/Get` | 623 |
| [15-api-call-matrix-7.md](15-api-call-matrix-7.md) | `api/SdaProvince/GetView` … `api/VvaVoiceCommand/Update` | 97 |
| **Tổng** | | **3918** |

Không thuộc phạm vi:

- URI dựng bằng ghép chuỗi lúc chạy, và mã trong thư viện dựng sẵn không có nguồn trong repo.
- Phía backend: route nào gọi tới service nào.
- Dữ liệu vào/ra của từng URI. Danh sách endpoint xem [05-api-catalog-his.md](05-api-catalog-his.md), [05-api-catalog-others.md](05-api-catalog-others.md), [05-api-extra.md](05-api-extra.md).

## 2. Khái niệm

| Thuật ngữ / cột | Nghĩa |
|---|---|
| Tham chiếu | Một chỗ trong mã nguồn nhắc tới URI. Đây không chắc là lời gọi lúc chạy: chuỗi trong log hoặc khóa từ điển cũng được tính, vì khi đổi URI chúng cũng cần xem lại |
| Chuỗi | Chuỗi URI viết thẳng trong mã, trừ dòng khai báo hằng |
| Hằng | Chỗ dùng một hằng có giá trị là URI. Dòng khai báo hằng không được tính |
| Cache | Chỗ đọc cache danh mục theo kiểu thực thể. Cache tự suy ra URI tải từ tên kiểu (mục 3), nên chỗ này không chứa URI nào nhưng vẫn phụ thuộc vào nó |
| Kiểu cache | Tên kiểu thực thể có URI tải là URI của dòng. Dùng tên này để tìm mọi chỗ đọc cache kiểu đó |
| Danh mục | `chung`: URI có hằng trong kho URI dùng chung. `riêng`: chỉ có ở kho riêng của module hoặc viết thẳng. `suy từ cache`: chỉ xuất hiện qua cách suy URI của cache |
| Module | Dự án chứa tệp có tham chiếu. Tiền tố chung của plugin nghiệp vụ được bỏ cho gọn (xem 6.1). Tên trùng nhau được thêm thư mục cha |
| Số module | Số module có ít nhất một tham chiếu tới URI |

## 3. Đặc tả hành vi

Ma trận được dựng như sau:

1. **Bỏ chú thích.** Mọi chú thích dòng và chú thích khối bị bỏ trước khi tìm. Chuỗi chứa `//` vẫn được giữ.
2. **Chỉ tính tệp được biên dịch.** Tệp mã nguồn không có trong danh sách biên dịch của dự án nào bị loại khỏi phụ lục. Tệp dữ liệu vẫn giữ các dòng này, đánh dấu ở cột `bien_dich`.
3. **Chuỗi.** Mọi chuỗi có dạng `api/<controller>/<hành động>` (có thể có khoảng trắng hoặc `/` ở đầu), trừ dòng khai báo hằng.
4. **Hằng.** Mọi khai báo hằng hoặc trường tĩnh có giá trị là URI được ghi lại theo cặp (lớp, tên). Chỗ dùng `<lớp>.<tên>` được gán về khai báo theo thứ tự ưu tiên: cùng dự án, rồi kho dùng chung, rồi khai báo duy nhất có giá trị đó. Trong tệp khai báo, chỗ dùng tên trần cũng được tính.
5. **Cache.** Mỗi chỗ đọc cache theo kiểu mà không truyền URI tường minh được gán URI theo quy tắc của cache:
   - Kiểu có nhánh riêng trong bộ chọn cách tải: lấy mọi URI của nhánh đó. Ví dụ nhánh dịch vụ có cả `api/HisService/GetView` lẫn biến thể nén `api/HisService/GetViewZip`, chọn theo cấu hình lúc chạy.
   - Kiểu tổng hợp (một danh sách dựng từ vài danh mục khác): lấy hợp các URI của những danh mục đó.
   - Kiểu còn lại: bỏ tiền tố `V_`, đổi tên dạng `CHU_HOA_GACH_DUOI` sang PascalCase, hành động là `GetView` nếu là view, ngược lại là `Get`. Ví dụ `V_HIS_ROOM` thành `api/HisRoom/GetView`.
   - Kiểu không có tiền tố backend đã biết thì không gán URI (mục 6.5).
6. **Gộp.** Mỗi (URI, tệp, dòng, loại) đếm một lần. Một chỗ đọc cache có hai biến thể tải thì được đếm ở cả hai URI.

Sơ đồ ba đường một màn hình phụ thuộc vào một URI:

```mermaid
flowchart LR
    subgraph SC["Chỗ tham chiếu trong màn hình"]
        A1["Chuỗi URI viết thẳng"]
        A2["Tên hằng URI"]
        A3["Đọc cache theo kiểu thực thể<br/>(không nhắc URI)"]
    end
    K["Kho hằng URI<br/>(riêng của module hoặc dùng chung)"]
    subgraph SUY["Bộ suy URI của cache"]
        B1{"Kiểu có nhánh riêng?"}
        B2["Lấy URI của nhánh<br/>(có thể kèm biến thể nén)"]
        B3{"Kiểu tổng hợp?"}
        B4["Hợp URI của các danh mục thành phần"]
        B5["Quy tắc mặc định<br/>V_HIS_ROOM thành api/HisRoom/GetView"]
    end
    U(["URI api/controller/hành động"])
    BE[("Backend theo kênh")]
    A1 --> U
    A2 --> K --> U
    A3 --> B1
    B1 -- có --> B2 --> U
    B1 -- không --> B3
    B3 -- có --> B4 --> U
    B3 -- không --> B5 --> U
    U --> BE
```

Giới hạn:

- Tên hành động chỉ lấy chữ và số, giống [05-api-extra.md](05-api-extra.md) mục 3.
- Không bắt được URI truyền qua biến cục bộ được gán từ biểu thức, hoặc ghép chuỗi lúc chạy.
- Một chuỗi URI có thể nằm ở chỗ không gọi API (log, thông báo). Tra tệp dữ liệu để xem từng dòng.

## 4. Số liệu

| Chỉ số | Giá trị |
|---|---|
| URI trong ma trận | 3918 (chung 634, riêng 3266, suy từ cache 18) |
| URI không có tham chiếu nào trong tệp được biên dịch | 378 (hằng chưa dùng, hoặc chỉ có trong tệp không biên dịch) |
| Tham chiếu loại chuỗi / hằng / cache | 7990 / 5012 / 13148 |
| Module có ít nhất một tham chiếu | 1141 |
| Tham chiếu trong tệp không được biên dịch | 644, trong 96 tệp (mục 6.5) |

**Đối chiếu với danh mục 05.** [05-api-catalog-his.md](05-api-catalog-his.md), [05-api-catalog-others.md](05-api-catalog-others.md) và [05-api-extra.md](05-api-extra.md) có 3513 URI. Trong đó:

- 3487 URI có trong ma trận.
- 26 URI không có, vì chỉ xuất hiện trong chú thích.
- Ma trận có thêm 431 URI so với 05. Phần này gồm chuỗi URI không nằm ở đối số đầu của lời gọi (đường dẫn của dịch vụ cập nhật, API nhà cung cấp ngoài, URI gán qua biến) và 18 URI chỉ suy từ cache.

**URI ảnh hưởng rộng nhất** (theo số module):

| URI | Số module | Chủ yếu qua |
|---|---|---|
| `api/HisRoom/GetView` | 259 | cache `V_HIS_ROOM` |
| `api/HisDepartment/Get` | 217 | cache `HIS_DEPARTMENT` |
| `api/HisPatientType/Get` | 208 | cache `HIS_PATIENT_TYPE` |
| `api/HisTreatment/Get` | 145 | chuỗi và hằng |
| `api/HisService/GetView` | 143 | cache `V_HIS_SERVICE` |
| `api/HisMediStock/GetView` | 129 | cache `V_HIS_MEDI_STOCK` |
| `api/AcsUser/Get` | 129 | cache `ACS_USER` |
| `api/HisService/GetViewZip` | 123 | cache `V_HIS_SERVICE` (biến thể nén) |
| `api/HisServiceReq/Get` | 122 | chuỗi và hằng |
| `api/HisMedicineType/GetView` | 115 | cache `V_HIS_MEDICINE_TYPE` |

## 5. Sửa một API thì ảnh hưởng tới đâu

Mỗi URI có tối đa ba đường đi tới màn hình (mục 3). Cùng một thay đổi ở backend nhưng mỗi đường hỏng theo cách khác nhau. Vì vậy trước khi tra, cần biết hai điều: thay đổi thuộc loại nào, và URI đi qua đường nào.

### 5.1 Ba đường phụ thuộc và cách chúng hỏng

| Đường | Màn hình dùng URI thế nào | Khi URI hỏng, người dùng thấy gì | Phạm vi hỏng |
|---|---|---|---|
| Chuỗi viết thẳng | Màn hình tự gọi URI, tự dựng bộ lọc, tự xử lý lỗi | Chỉ chức năng chứa lời gọi đó lỗi: lưới hoặc ô chọn trống, hoặc báo lỗi khi bấm | Từng chỗ, độc lập với nhau |
| Hằng URI | Như chuỗi, nhưng URI lấy từ một khai báo hằng | Như chuỗi | Mọi chỗ dùng cùng hằng |
| Cache danh mục | Màn hình đọc danh sách đã nạp sẵn theo kiểu thực thể. Cache nạp một lần trong phiên, bằng URI suy từ tên kiểu, với bộ lọc mặc định | Mọi màn hình đọc kiểu đó hỏng cùng lúc: ô chọn trống, tra tên theo mã ra rỗng, có màn hình lỗi ngay khi mở. Lỗi kéo dài cho tới khi cache kiểu đó được làm mới, vì kết quả hỏng cũng được giữ trong cache | Toàn bộ module có đọc kiểu đó |

Khi kiểu thực thể được cấu hình lưu thêm ở bộ nhớ cục bộ trên máy, cache đọc bản cục bộ trước rồi mới gọi API. Do đó lỗi ở đường cache có thể chưa lộ ra cho tới khi xóa dữ liệu cục bộ. Khi kiểm thử phải xóa dữ liệu này trước.

### 5.2 Loại thay đổi: phải sửa gì, phải kiểm thử gì

"Phải sửa" là dòng mã cần đổi theo backend. "Phải kiểm thử" luôn là toàn bộ cột Module của URI, gồm cả module không phải sửa dòng nào.

| Thay đổi ở backend | Chỗ dùng chuỗi | Chỗ dùng hằng | Chỗ đọc cache |
|---|---|---|---|
| Đổi tên hoặc bỏ URI | Sửa từng dòng | Sửa dòng khai báo hằng. Ma trận không đếm dòng khai báo, nên phải tìm theo giá trị URI. Một URI có thể được khai báo ở nhiều kho | Không có dòng nào ở màn hình để sửa; URI nằm ở bộ chọn cách tải. Kiểu có nhánh riêng thì dòng URI đó đã có trong cột Chuỗi, thuộc module cache. Kiểu đi theo quy tắc mặc định thì không có dòng nào, phải khai báo thêm URI mới cho kiểu đó. Nếu quên, cache nạp thất bại và mọi module đọc kiểu đó hỏng |
| Đổi tham số lọc đầu vào | Sửa bộ lọc ở từng chỗ gọi | Như chuỗi | Cache gọi với bộ lọc mặc định. Chỉ cần xác nhận backend vẫn trả đủ danh sách khi không lọc |
| Đổi tên hoặc bỏ trường dữ liệu trả về | Sửa đoạn đọc kết quả ngay sau chỗ gọi | Như chuỗi | Sửa mọi chỗ đọc trường đó trên danh sách cache, trong mọi module đọc kiểu đó. Ma trận không đi tới mức trường, nên phải tìm theo tên trường trong các tệp của nhánh cache |
| Đổi ý nghĩa dữ liệu (ví dụ chỉ trả bản ghi đang hoạt động) | Không sửa, chỉ kiểm thử | Như chuỗi | Không sửa, nhưng mọi module đọc kiểu đó nhận dữ liệu mới. Ví dụ màn hình cần hiển thị cả bản ghi đã khóa sẽ mất dữ liệu |

### 5.3 Các bước tra

1. Tìm dòng của URI trong phụ lục. Đọc ba cột Chuỗi, Hằng, Cache để biết URI đi qua đường nào.
2. Xác định loại thay đổi, rồi dùng bảng 5.2 để biết đường nào phải sửa mã.
3. Lấy danh sách chỗ phải sửa (tệp và dòng) từ tệp dữ liệu. Bỏ các dòng thuộc tệp không biên dịch.
4. Lấy danh sách phải kiểm thử từ cột Module. Nhóm theo nghiệp vụ để giao cho người kiểm thử (ví dụ ở mục 6.4).
5. Nếu URI có biến thể nén (`…Zip`), tra cả biến thể đó. Hai bản được chọn theo cấu hình lúc chạy nên phải đổi cùng nhau.
6. Tra cả cách viết khác hoa thường của URI (xem [05-api-extra.md](05-api-extra.md) mục 4.3). Ma trận coi chúng là hai URI riêng.

```mermaid
flowchart TD
    S(["Backend đổi URI X"]) --> P["Tìm X trong phụ lục<br/>đọc cột Chuỗi, Hằng, Cache"]
    P --> T{"Loại thay đổi?"}
    T -- "đổi tên hoặc bỏ URI" --> A1["Sửa: từng dòng chuỗi<br/>+ mọi khai báo hằng có giá trị X<br/>+ khai báo URI mới cho kiểu cache"]
    T -- "đổi tham số lọc" --> A2["Sửa: bộ lọc ở chỗ dùng chuỗi và hằng<br/>cache: xác nhận gọi không lọc vẫn đủ"]
    T -- "đổi trường trả về" --> A3["Sửa: chỗ đọc kết quả sau lời gọi<br/>+ mọi chỗ đọc trường đó trên cache"]
    T -- "đổi ý nghĩa dữ liệu" --> A4["Không sửa mã<br/>chỉ kiểm thử"]
    A1 & A2 & A3 & A4 --> V["Tra thêm biến thể nén<br/>và cách viết khác hoa thường"]
    V --> K(["Kiểm thử toàn bộ cột Module<br/>nhóm theo nghiệp vụ<br/>xóa dữ liệu cache cục bộ trước khi thử"])
```

## 6. Hiện thực hiện tại (C#)

### 6.1 Thành phần

| Thành phần | Vai trò |
|---|---|
| `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:73` | Đọc cache theo kiểu, không truyền URI; bản có filter ở `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:196` |
| `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:50` | Bộ chọn cách tải: các nhánh riêng theo kiểu, nhánh mặc định gọi `ExecuteType` ở `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:306` |
| `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:350` | `GetUriByType`: suy URI từ tên kiểu, ghép ở `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:361` bằng `ToCamelCase` (`HIS/HIS.Desktop.LocalStorage.BackendData/Core/Util.cs:29`) và `FirstCharUpper` (`HIS/HIS.Desktop.LocalStorage.BackendData/Core/Util.cs:40`) |
| `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/SdaCommuneADOGetListBehavior.cs:60` | Kiểu tổng hợp `CommuneADO`: dựng từ cache xã, huyện, tỉnh |
| `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/MedicineMaterialTypeComboGetBehavior.cs:48` | Kiểu tổng hợp `MedicineMaterialTypeComboADO`: dựng từ cache loại thuốc và loại vật tư |
| `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:37` | Bộ nhớ cache trong RAM theo kiểu. Kết quả nạp, kể cả `null`, được thêm vào ở `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:136` và đọc lại ở `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:150` mà không nạp lại. Làm mới một kiểu ở `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Reset/BackendDataReset.cs:39`, xóa toàn bộ ở `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:523` |
| `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:313` | Đọc bản cục bộ trước khi gọi API, nếu kiểu có trong danh sách lưu cục bộ. Lỗi nạp thì trả `null` ở `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:347` |
| `docs/system/data/api-call-matrix.tsv` | Tệp dữ liệu mức vị trí |

Trong cột Module, tiền tố `HIS.Desktop.Plugins.` được bỏ. Ví dụ `RevenueList` là dự án `HIS.Desktop.Plugins.RevenueList`.

### 6.2 Tra nhanh

Tệp dữ liệu phân cách bằng tab, có dòng tiêu đề. Các cột: `uri`, `loai` (chuỗi/hằng/cache), `kieu_cache`, `module`, `tep`, `dong`, `bien_dich` (có/không).

```bash
# Mọi vị trí tham chiếu tới một URI, chỉ tính tệp được biên dịch
awk -F'\t' '$1=="api/HisDepartment/Get" && $7=="có" {print $5":"$6"  ["$2"] "$4}' docs/system/data/api-call-matrix.tsv

# Tìm theo URI không phân biệt hoa thường
awk -F'\t' 'tolower($1)==tolower("api/HisBhytWhitelist/Get") {print $1"  "$5":"$6}' docs/system/data/api-call-matrix.tsv

# Đếm số chỗ theo module cho một URI
awk -F'\t' '$1=="api/HisRoom/GetView" && $7=="có" {print $4}' docs/system/data/api-call-matrix.tsv | sort | uniq -c | sort -rn
```

Ba lệnh tương ứng với bảng 5.2:

```bash
# Chỗ phải sửa khi đổi tên URI: chuỗi và hằng (đường cache tách riêng)
awk -F'\t' '$1=="api/HisDepartment/Get" && $7=="có" && $2!="cache" {print $5":"$6"  ["$2"]"}' docs/system/data/api-call-matrix.tsv

# Mọi khai báo hằng có giá trị là URI (ma trận không đếm dòng khai báo)
grep -rnE --include='*.cs' '(const|static|readonly)[^=]*=\s*"/?api/HisDepartment/Get"' HIS UC Common

# Tệp đọc cache của URI, để tìm tiếp theo tên trường khi đổi trường trả về
awk -F'\t' '$1=="api/HisDepartment/Get" && $7=="có" && $2=="cache" {print $5}' docs/system/data/api-call-matrix.tsv | sort -u \
  | while IFS= read -r f; do grep -Hn 'DEPARTMENT_NAME' "$f"; done
```

Muốn số liệu mới nhất mà không sinh lại toàn bộ, có thể tìm thẳng trong nguồn. Ví dụ với `api/HisDepartment/Get`, chạy `grep -rn 'HisDepartment/Get' --include='*.cs' .`, rồi tìm chỗ đọc cache bằng `grep -rnE 'Get<([A-Za-z.]*\.)?HIS_DEPARTMENT>' --include='*.cs' .`. Cách này bỏ sót chỗ dùng hằng.

### 6.3 Lệnh tái sinh

Chạy ở gốc repo, mất khoảng 3 phút. Script ghi bảy phụ lục và tệp dữ liệu vào thư mục truyền vào, rồi in số liệu dạng JSON.

```bash
python3 -I gen_matrix.py docs/system > /tmp/matrix-stats.json
```

```python
import collections, json, os, re, sys

OUT = sys.argv[1]
SNAP = "29/10/2026"
GET_DIR = "HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get"
FACTORY = GET_DIR + "/GetDataBehaviorFactory__v2.cs"
CENTRAL_DIR = "HIS/HIS.Desktop.ApiConsumer/"
URI = r'"\s*/?(api/[A-Za-z0-9]+/[A-Za-z0-9]+)(?=["?/{_-]|\s*")'
re_uri = re.compile(URI)
re_def = re.compile(r'\b(?:const|static|readonly)\b[^=;(]*?\b(\w+)\s*=\s*' + URI)
re_cls = re.compile(r"\b(?:class|struct)\s+(\w+)")
re_ref = re.compile(r"\b(\w+)\s*\.\s*(?=([A-Z][A-Za-z0-9_]*)\b)")
re_cache = re.compile(r"\bBackendDataWorker(?:Async)?\s*\.\s*Get\s*<\s*([\w.]+)\s*>\s*\(\s*([^)]{0,40})")
PREFIX = ("HIS", "SDA", "SAR", "HTC", "LIS", "ACS", "EMR")


def strip_comments(text):
    out, i, n, st = [], 0, len(text), None
    while i < n:
        c = text[i]
        if st is None:
            if text.startswith("//", i):
                j = text.find("\n", i)
                i = n if j < 0 else j
                continue
            if text.startswith("/*", i):
                j = text.find("*/", i + 2)
                j = n if j < 0 else j + 2
                out.append(re.sub(r"[^\n]", " ", text[i:j]))
                i = j
                continue
            if text.startswith('@"', i):
                st = "v"; out.append('@"'); i += 2; continue
            st = "s" if c == '"' else "c" if c == "'" else None
            out.append(c); i += 1
            continue
        out.append(c)
        if st == "v":
            if c == '"' and text[i + 1:i + 2] == '"':
                out.append('"'); i += 2; continue
            if c == '"':
                st = None
        elif c == "\\":
            out.append(text[i + 1:i + 2]); i += 2; continue
        elif c == "\n" or (st == "s" and c == '"') or (st == "c" and c == "'"):
            st = None
        i += 1
    return "".join(out)


cs, projs = [], []
for root, dirs, files in os.walk("."):
    for f in files:
        p = os.path.join(root, f)[2:]
        if f.endswith(".cs"):
            cs.append(p)
        elif f.endswith(".csproj"):
            projs.append(p)
cs.sort()
proj_dirs = {os.path.dirname(p) for p in projs}
compiled, open_projs = set(), set()
for pj in projs:
    d = os.path.dirname(pj)
    items = re.findall(r'<Compile\s+Include="([^"]+)"', open(pj, encoding="utf-8", errors="replace").read())
    if not items:
        open_projs.add(d)
    for it in items:
        compiled.add(os.path.normpath(os.path.join(d, it.replace("\\", "/"))))


def project(p):
    d = os.path.dirname(p)
    while d and d not in proj_dirs:
        d = os.path.dirname(d)
    return d or "(gốc)"


def is_compiled(p):
    return p in compiled or project(p) in open_projs


def line_of(t, pos):
    return t.count("\n", 0, pos) + 1


code = {p: strip_comments(open(p, encoding="utf-8", errors="replace").read()) for p in cs}
defs = collections.defaultdict(list)
def_at = collections.defaultdict(dict)
for p, t in code.items():
    if "api/" not in t:
        continue
    classes = [(m.start(), m.group(1)) for m in re_cls.finditer(t)]
    for m in re_def.finditer(t):
        cls = ([name for pos, name in classes if pos < m.start()] or [None])[-1]
        ln = line_of(t, m.start())
        defs[(cls, m.group(1))].append((m.group(2), p, ln, project(p)))
        def_at[p][m.group(1)] = (m.group(2), ln)
def_classes = {c for c, _ in defs}


def resolve(cls, name, proj):
    cands = defs.get((cls, name))
    if not cands:
        return None
    for pick in ([c for c in cands if c[3] == proj], [c for c in cands if c[1].startswith(CENTRAL_DIR)]):
        if pick:
            return pick[0]
    return cands[0] if len({c[0] for c in cands}) == 1 else "AMBIG"


def derive_plain(short):
    name = short[2:] if short.startswith("V_") else short
    if name.split("_")[0] not in PREFIX:
        return []
    pascal = "".join(s[:1].upper() + s[1:] for s in name.lower().split("_") if s)
    return ["api/%s/%s" % (pascal, "GetView" if short.startswith("V_") else "Get")]


def build_special():
    t = code[FACTORY].split("static IGetDataT ExecuteType")[0]
    parts = re.split(r"if\s*\(\s*type\s*==\s*typeof\(\s*([\w.]+)\s*\)\s*\)", t)
    special = {}
    for i in range(1, len(parts) - 1, 2):
        body = parts[i + 1]
        uris = {m.group(1) for m in re_uri.finditer(body)}
        for m in re.finditer(r"\b(\w+RequestUriStore)\.(\w+)", body):
            r = resolve(m.group(1), m.group(2), project(FACTORY))
            if r and r != "AMBIG":
                uris.add(r[0])
        for b in re.findall(r"new\s+(\w+Behavior)\s*\(", body):
            bp = "%s/%s.cs" % (GET_DIR, b)
            for m in re_cache.finditer(code.get(bp, "")):
                uris.update(derive_plain(m.group(1).split(".")[-1]))
        special[parts[i].split(".")[-1]] = sorted(uris)
    return special


SPECIAL = build_special()


def derive(typ):
    short = typ.split(".")[-1]
    return SPECIAL[short] if short in SPECIAL else derive_plain(short)


sites = collections.defaultdict(set)
cache_types = collections.defaultdict(set)
stats, no_uri = collections.Counter(), collections.defaultdict(list)
for p, t in code.items():
    proj, comp = project(p), is_compiled(p)
    local = def_at.get(p, {})
    def_lines = {v[1] for v in local.values()}
    for m in re_uri.finditer(t):
        ln = line_of(t, m.start())
        if ln not in def_lines:
            sites[m.group(1)].add((p, ln, proj, "chuỗi", "", comp))
    for m in re_ref.finditer(t):
        cls, name = m.groups()
        if not (cls.endswith("UriStore") or cls in def_classes):
            continue
        r = resolve(cls, name, proj)
        if r == "AMBIG":
            stats["hằng mơ hồ"] += 1
        elif r:
            sites[r[0]].add((p, line_of(t, m.start()), proj, "hằng", "", comp))
    for name, (u, dln) in local.items():
        for m in re.finditer(r"(?<![.\w])%s\b" % re.escape(name), t):
            ln = line_of(t, m.start())
            if ln != dln:
                sites[u].add((p, ln, proj, "hằng", "", comp))
    if "BackendDataWorker" in t and p != FACTORY:
        for m in re_cache.finditer(t):
            arg = m.group(2).strip()
            if arg.startswith('"') or "UriStore" in arg or "URI" in arg:
                continue
            short = m.group(1).split(".")[-1]
            uris = derive(m.group(1))
            if not uris:
                no_uri[short].append("%s:%d" % (p, line_of(t, m.start())))
                continue
            for u in uris:
                sites[u].add((p, line_of(t, m.start()), proj, "cache", short, comp))
                cache_types[u].add(short)

central_uris = {d[0] for v in defs.values() for d in v if d[1].startswith(CENTRAL_DIR)}
defined_uris = {d[0] for v in defs.values() for d in v}
for u in defined_uris:
    sites.setdefault(u, set())

base_names = collections.Counter(os.path.basename(d) for d in proj_dirs)


def mod_label(d):
    b = os.path.basename(d)
    if base_names[b] > 1:
        b = "%s/%s" % (os.path.basename(os.path.dirname(d)), b)
    return b[len("HIS.Desktop.Plugins."):] if b.startswith("HIS.Desktop.Plugins.") else b


rows, tsv = [], []
for u in sorted(sites, key=lambda x: (x.lower(), x)):
    live = [s for s in sites[u] if s[5]]
    kinds = collections.Counter(s[3] for s in live)
    mods = collections.Counter()
    for s in {(s[0], s[1], s[2]) for s in live}:
        mods[mod_label(s[2])] += 1
    cat = "chung" if u in central_uris else "riêng" if u in defined_uris or any(s[3] != "cache" for s in sites[u]) else "suy từ cache"
    dead = len(sites[u]) - len(live)
    stats["uri"] += 1
    stats["uri " + cat] += 1
    stats["uri không chỗ dùng"] += 0 if live else 1
    for k, v in kinds.items():
        stats["chỗ " + k] += v
    stats["chỗ trong tệp không biên dịch"] += dead
    mod_s = ", ".join("%s (%d)" % kv for kv in sorted(mods.items(), key=lambda kv: (-kv[1], kv[0].lower())))
    rows.append((u.split("/")[1], "| `%s` | %s | %d | %d | %d | %s | %d | %s |" % (
        u, cat, kinds["chuỗi"], kinds["hằng"], kinds["cache"],
        ", ".join("`%s`" % c for c in sorted(cache_types[u])) or "—", len(mods), mod_s or "—")))
    for s in sorted(sites[u]):
        tsv.append("\t".join([u, s[3], s[4], mod_label(s[2]), s[0], str(s[1]), "có" if s[5] else "không"]))
stats["module có tham chiếu"] = len({mod_label(s[2]) for v in sites.values() for s in v if s[5]})

HEAD = "| URI | Danh mục | Chuỗi | Hằng | Cache | Kiểu cache | Số module | Module (số chỗ) |\n|---|---|---|---|---|---|---|---|"
LIMIT = -(-len(rows) // -(-len(rows) // 680))
chunks, cur = [], []
for i, (ctl, row) in enumerate(rows):
    if len(cur) >= LIMIT + 40 or (len(cur) >= LIMIT - 30 and ctl != rows[i - 1][0]):
        chunks.append(cur); cur = []
    cur.append((ctl, row))
chunks.append(cur)
parts = []
for n, g in enumerate(chunks, 1):
    first, last = g[0][1].split("`")[1], g[-1][1].split("`")[1]
    name = "15-api-call-matrix-%d.md" % n
    body = ["# Phụ lục ma trận tham chiếu API — phần %d/%d" % (n, len(chunks)), "",
            "> Phạm vi: %d URI, từ `%s` đến `%s` · Nguồn: toàn bộ tệp mã nguồn trong repo · Mức xác minh: Sinh tự động từ nguồn ngày %s; chỉ tính tệp được biên dịch" % (len(g), first, last, SNAP), "",
            "Đây là phụ lục dữ liệu của [15-api-call-matrix.md](15-api-call-matrix.md). Ý nghĩa các cột, cách tra và cách sinh lại xem ở file đó. Sắp theo URI, không phân biệt hoa thường.", "",
            "## Danh sách", "", HEAD] + [r for _, r in g]
    open(os.path.join(OUT, name), "w", encoding="utf-8").write("\n".join(body) + "\n")
    parts.append({"file": name, "count": len(g), "first": first, "last": last})
os.makedirs(os.path.join(OUT, "data"), exist_ok=True)
with open(os.path.join(OUT, "data", "api-call-matrix.tsv"), "w", encoding="utf-8") as f:
    f.write("uri\tloai\tkieu_cache\tmodule\ttep\tdong\tbien_dich\n" + "\n".join(tsv) + "\n")
top = sorted(((u, len({mod_label(s[2]) for s in v if s[5]})) for u, v in sites.items()), key=lambda x: -x[1])[:15]
json.dump({"stats": stats, "parts": parts, "top": top, "no_uri": {k: v[:3] + [len(v)] for k, v in no_uri.items()},
           "special": SPECIAL, "central": len(central_uris), "tsv": len(tsv)}, sys.stdout, ensure_ascii=False, indent=1)
```

### 6.4 Ví dụ: backend đổi `api/HisDepartment/Get`

Dòng của URI này trong phụ lục cho biết: 217 module có tham chiếu, gồm 33 chỗ chuỗi (27 module), 7 chỗ hằng (4 module) và 479 chỗ đọc cache kiểu `HIS_DEPARTMENT` (197 module). Một module có thể nằm ở nhiều đường.

**Ba đường trong mã thật.**

| Đường | Ví dụ | Màn hình làm gì |
|---|---|---|
| Chuỗi | `HIS/Plugins/HIS.Desktop.Plugins.TreatmentList/UCTreatmentList.cs:492` | Tự gọi URI với bộ lọc chỉ lấy khoa đang hoạt động, đổ vào danh sách chọn khoa |
| Hằng | `HIS/Plugins/HIS.Desktop.Plugins.HisDepartment/HIS.Desktop.Plugins.HisDepartment/HisDepartment/frmHisDepartment.cs:599` | Màn hình danh mục khoa gọi có phân trang, URI lấy từ hằng `MOSHIS_DEPARTMENT_GET` |
| Cache | `HIS/Plugins/HIS.Desktop.Plugins.RevenueList/UCRevenueList.cs:160` | Ô chọn khoa lấy thẳng từ cache rồi sắp theo thứ tự, không gọi API |

**Kịch bản A: đổi tên URI.** Phải sửa ba nhóm:

1. 33 dòng chuỗi trong 27 module. Lấy danh sách bằng lệnh "Chỗ phải sửa khi đổi tên URI" ở mục 6.2.
2. Năm khai báo hằng có giá trị này. Ba khai báo đang được dùng, ở 7 chỗ:
   - `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:239`, dùng ở hai dự án `CashierRoomDepartment` và `HIS.UC.CashierRoomDepartment`;
   - `HIS/Plugins/HIS.Desktop.Plugins.HisDepartment/HIS.Desktop.Plugins.HisDepartment/HisRequestUriStore.cs:31`;
   - `UC/HIS.UC.FormType/RequestUriStore.cs:217`.

   Hai khai báo chưa có chỗ dùng: `HIS/Plugins/HIS.Desktop.Plugins.PaanExecuteList/HisRequestUriStore.cs:35` (viết có `/` đầu) và `Common/Inventec.Desktop/Inventec.Desktop.Plugins.PrintLog/HisRequestUriStore.cs:31`.
3. Kiểu `HIS_DEPARTMENT` không có nhánh riêng. URI của nó suy theo quy tắc mặc định (`HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2.cs:350`), nên trong 197 module không có dòng nào chứa URI để sửa. Cần khai báo URI mới cho kiểu này ở bộ chọn cách tải.

Nếu bỏ sót nhóm 3, lần nạp cache trả `null` (`HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:347`). Giá trị `null` được giữ trong cache (`HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:136`) và các lần đọc sau lấy lại nó mà không nạp lại (`HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:150`). Tình trạng này kéo dài cho tới khi kiểu đó được làm mới (`HIS/HIS.Desktop.LocalStorage.BackendData/Core/Reset/BackendDataReset.cs:39`) hoặc toàn bộ cache bị xóa (`HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorker.cs:523`). Chỗ đọc như `HIS/Plugins/HIS.Desktop.Plugins.RevenueList/UCRevenueList.cs:160` sắp xếp thẳng trên kết quả, nên ném ngoại lệ. Ngoại lệ này rơi vào khối bắt lỗi của phương thức, và ô chọn khoa để trống [Suy luận: người dùng thấy ô trống chứ không thấy thông báo lỗi].

**Kịch bản B: đổi tên trường `DEPARTMENT_NAME`.**

- Ở đường chuỗi và hằng, phải sửa đoạn đọc kết quả gần 40 chỗ gọi.
- Ở đường cache, 314 tệp có đọc cache `HIS_DEPARTMENT`. Trong đó 224 tệp có chữ `DEPARTMENT_NAME`, tổng 738 dòng (lệnh cuối ở mục 6.2). Đây là cận trên phải đọc qua [Suy luận: trường cùng tên còn có trên các kiểu khác như phòng hoặc điều trị, nên chỉ một phần số dòng này đọc từ cache khoa].

**Phải kiểm thử: 217 module, nhóm theo nghiệp vụ.** Danh sách giống nhau cho mọi kịch bản. Nhóm được xếp theo từ khóa trong tên module [Suy luận: vài module có thể thuộc nghiệp vụ khác với tên gọi].

| Nghiệp vụ | Số module | Ví dụ |
|---|---|---|
| Khám, chỉ định, thực hiện dịch vụ | 58 | ExamServiceReqExecute, SurgServiceReqExecute, ServiceExecute, AssignService, Register |
| Dược, kho | 36 | AssignPrescriptionPK, MediStockSummary, ExpMestViewDetail, MedicineTypeCreate |
| Danh mục, quản trị, hệ thống | 25 | HisDepartment, HisBranch, EmpUser, LocalCacheManager |
| Viện phí, thanh toán | 23 | Transaction, TransactionList, RevenueList, ExpenseList, CashierRoomDepartment |
| Điều trị, ra viện, hồ sơ | 21 | TreatmentList, TreatmentFinish, TreatmentHistory |
| In ấn, mẫu in | 15 | Library.PrintPrescription, Library.PrintBordereau, MPS.Processor.Mps000044 |
| Giường, chuyển khoa | 14 | BedRoomPartial, TransDepartment, AssignBed |
| Báo cáo, XML BHYT | 12 | ExportXmlQD130, ReportCountTreatment, PeriodDepartmentList |
| Bệnh án điện tử, ký số | 10 | EMR.Desktop.Plugins.EmrSign, EMR.Desktop.Plugins.EmrTreatmentList |
| Thành phần dùng chung | 3 | HIS.UC.FormType, HIS.UC.Icd, HIS.UC.UCServiceRoomInfo |

<details>
<summary>Danh sách đủ 217 module theo nhóm</summary>

- **Khám, chỉ định, thực hiện dịch vụ (58):** AntibioticRequest, AntibioticRequestList, ApprovaleDebate, ApprovaleDebateList, ApprovalExamAnesthesia, ApprovalExamSpecialist, ApprovalSurgery, AssignNoneMediService, AssignService, AssignServiceEdit, CallOutInputTreatment, ChangeExamRoomProcess, ChooseRoom, ConfirmPresBlood, Debate, DebateDiagnostic, EnterKskInfomantion, ExamServiceReqExecute, ExamSpecialist, ExecuteRoom, HemodialysisSchedule, HIS.UC.ExamTreatmentFinish, HIS.UC.TreeSereServ7, HIS.UC.TreeSereServ7V2, HisAssignBlood, HisExamSchedule, HisExecuteRoom, HisImportExecuteRoom, HisSampleRoom, HisTrackingList, InviteConsultation, InviteSpecialistExam, KidneyShiftSchedule, KskContract, KskInfomantionOfficials, OtherFormAssTreatment, PaanExecuteList, PayClinicalResult, PublicServices_NT, Register, RegisterExamKiosk, RegisterV2, ReturnMicrobiologicalResults, SamplePathologyReq, SereServTein, SereServTeinBacterium, ServiceExecute, ServiceReqList, ServiceReqResultView, ServiceReqUpdateInstruction, SurgServiceReqExecute, SurgServiceReqExecute2, SurgTreatmentList, TestServiceReqExcute, TextLibrary, TrackingCreate, TrackingInMediRecord, VaccinationExam
- **Dược, kho (36):** AggrImpMestList, AnticipateCreateV2, AssignNutritionRefectory, AssignPrescriptionCLS, AssignPrescriptionKidney, AssignPrescriptionPK, AssignPrescriptionYHCT, DepartmentExpeMaty, ExpMestAggregate, ExpMestChmsCreate, ExpMestChmsUpdate, ExpMestDetailBCS, ExpMestViewDetail, HisAggrExpMestList, HisExpMestMediMate, HisImportMediStock, HisMediStock, HisMestMatyDepaList, HisMestMetyDepa, HisRationSum, HisRefectory, HistoryMaterial, HistoryMedicine, InterconnectionPrescription, Library.DrugInterventionInfo, ListMediStock, MaterialTypeCreate, MedicalStore, MedicalStoreV2, MedicineTypeCreate, MediStockSummary, MediStockSummaryWithImpExp, MobaPrescriptionCreate, PublicMedicineByDate, PublicMedicineByPhased, PublicMedicineMultiPatient
- **Danh mục, quản trị, hệ thống (25):** ConnectionTest, Employee, EmpUser, HisAlert, HisAlertDepartment, HisArea, HisBranch, HisContactPointList, HisDataStore, HisDepaPatientTypeList, HisDepartment, HisHoldReturn, HisImportEmpUser, HisMachine, HisReceptionRoom, HisRegimenTemp, HisSpeciality, HisStation, Import, ImportDepartment, LocalCacheManager, SdaNotify, SupportRequestManagement, UpdateResponsibilityOfRoom, UserInfo
- **Viện phí, thanh toán (23):** AdjustmentTransaction, BaseCompensationBillCreate, CallPatientCashierV3, CashierRoomDepartment, EInvoiceCreate, ExpenseCreate, ExpenseList, ExpMestSaleTransactionList, FeeHospitalWarning, HIS.UC.CashierRoomDepartment, HisCashierRoom, HisImportServicePaty, HisServicePatyList, Library.ElectronicBill, PharmacyCashier, RepartitionRatioCreate, RevenueList, ServicePatyListImport, Transaction, TransactionBill, TransactionBillTwoInOne, TransactionList, TreatmentGuaranteeList
- **Điều trị, ra viện, hồ sơ (21):** DeathInformationList, HIS.UC.TreatmentFinish, HisCoTreatmentCreate, HisCoTreatmentReceive, HisImportMediRecordBorrow, HisMediRecordBorrow, HisTreatmentRecordChecking, HisTreatmentRoom, InfantInformationList, InformationAllowGoHome, NcdInformationList, PatientDocumentIssued, TreatmentAppointment, TreatmentBorrowList, TreatmentFinish, TreatmentHistory, TreatmentInspection, TreatmentInspectionV2, TreatmentLatchApproveStore, TreatmentList, TreatmentLog
- **In ấn, mẫu in (15):** AggrExpMestPrintFilter, AggrImpMestPrintFilter, Bordereau, Library.FormMedicalRecord, Library.PrintBordereau, Library.PrintOtherForm, Library.PrintPrescription, Library.PrintPublicMedicines, Library.PrintServiceReq, Library.PrintTreatmentFinish, MPS.Processor.Mps000044, MPS.Processor.Mps000346, MPS.Processor.Mps000347, MPS.Processor.Mps000421, RationSumPrint
- **Giường, chuyển khoa (14):** AssignBed, BedAssign, BedHistory, BedLog, BedRoomPartial, BedRoomWithIn, ExecuteBedRoomSummary, HisBed, HisBedRoomIn, HisBedRoomList, HisImportBedRoom, ImportHisBedBsty, TransDepartment, TreatmentBedRoomList
- **Báo cáo, XML BHYT (12):** DrugUsageAnalysis, ExportXmlQD130, ExportXmlQD4210, InfectiousDiseaseReport, Library.XmlPrecheck, PeriodDepartmentList, PeriodList, ReportAll, ReportCountTreatment, ReportCreate, ReportTypeList, SAR.Desktop.Plugins.SarRetyFofi
- **Bệnh án điện tử, ký số (10):** EMR.Desktop.Plugins.EmrBusiness, EMR.Desktop.Plugins.EmrDocumentListAll, EMR.Desktop.Plugins.EmrSign, EMR.Desktop.Plugins.EmrSignDocumentList, EMR.Desktop.Plugins.EmrTreatmentList, EMR.Desktop.Plugins.ImportEmrSigner, EMR.Desktop.Plugins.ImportEmrViewer, EmrSigner, EmrViewerReq, HisEmrCoverConfig
- **Thành phần dùng chung (3):** HIS.UC.FormType, HIS.UC.Icd, HIS.UC.UCServiceRoomInfo

</details>

Ma trận chỉ theo vết tới module có tham chiếu trực tiếp. Thành phần dùng chung (`HIS.UC.*`) và thư viện in (`Library.Print*`) được nhúng vào màn hình của module khác. Vì vậy màn hình dùng chúng cũng bị ảnh hưởng, dù không có trong danh sách trên (mục 8).

```mermaid
flowchart LR
    X(["Backend đổi tên<br/>api/HisDepartment/Get"])
    X --> FIX["Phải sửa mã"]
    X --> TEST["Phải kiểm thử<br/>217 module"]
    FIX --> F1["33 dòng chuỗi<br/>trong 27 module"]
    FIX --> F2["5 khai báo hằng<br/>3 đang dùng ở 7 chỗ"]
    FIX --> F3["Khai báo URI mới cho kiểu HIS_DEPARTMENT<br/>quên thì 197 module mất danh sách khoa"]
    TEST --> T1["Khám, chỉ định, thực hiện dịch vụ: 58"]
    TEST --> T2["Dược, kho: 36"]
    TEST --> T3["Danh mục, quản trị, hệ thống: 25"]
    TEST --> T4["Viện phí, thanh toán: 23"]
    TEST --> T5["Điều trị, ra viện, hồ sơ: 21"]
    TEST --> T6["In ấn, mẫu in: 15"]
    TEST --> T7["Giường, chuyển khoa: 14"]
    TEST --> T8["Báo cáo, XML BHYT: 12"]
    TEST --> T9["Bệnh án điện tử, ký số: 10"]
    TEST --> T10["Thành phần dùng chung: 3"]
```

Muốn làm ví dụ cho URI khác, thay URI trong các lệnh ở mục 6.2.

### 6.5 Phát hiện khi dựng ma trận

- **Kiểu cache không có URI tải.** `AgeADO` (8 chỗ) và `HeinLiveAreaData` (2 chỗ) là dữ liệu dựng tại chỗ, không gọi API (`HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/HisAgeGetListBehavior.cs:43`, `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/HeinLiveListAreaBehavior.cs:43`).
- **`HeinRightRouteTypeData` rơi vào nhánh suy URI.** Kiểu này không có nhánh riêng nhưng có tên đầy đủ bắt đầu bằng `MOS.`. Vì vậy nhánh mặc định lấy đoạn thứ tư của tên làm tên thực thể. Chỗ đọc: `HIS/Plugins/HIS.Desktop.Plugins.LocalCacheManager/LocalCacheManager/ProcessData.cs:761`, `HIS/Plugins/HIS.Desktop.Plugins.ReportAll/frmMainReportProcessFormTypeDelegate.cs:110` [Suy luận: URI suy ra là `/api/Heinrightroutetype/Get`, không có trong danh mục nào, nên lời đọc này nhiều khả năng trả rỗng hoặc lỗi].
- **`HID_HOUSEHOLD_RELATION` không có cách tải.** Bộ chọn cách tải không có nhánh cho tiền tố `HID`, nên đối tượng tải là rỗng và bị coi là lỗi. Chỗ đọc ở `UC/HIS.UC.PlusInfo/Design/UCHouseHoldRelative.cs:145` chỉ chạy khi khóa đã có trong cache (`UC/HIS.UC.PlusInfo/Design/UCHouseHoldRelative.cs:143`); nhánh còn lại gọi HID trực tiếp.
- **644 tham chiếu nằm trong 96 tệp không được biên dịch.** Riêng bản sao lưu của bộ chọn cách tải chiếm 291 (`HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2-bk.cs:54` là một ví dụ). Tìm theo chuỗi trong repo sẽ ra những tệp này; khi đổi API thì bỏ qua chúng.
- **Trùng URI với API nhà cung cấp ngoài.** Ma trận gom theo chuỗi URI, không theo backend. Ví dụ `api/Account/Login` có thêm chỗ dùng ở `HIS/Plugins/HIS.Desktop.Plugins.Library.ElectronicBill/ProviderBehavior/MOBIFONE/MIBIFONEBehavior.cs:660`. Đây là API đăng nhập của nhà cung cấp hóa đơn điện tử, không phải của hệ thống. Khi tra, cần xem kênh gọi ở từng dòng.
- Hai chỗ đọc cache với tham số kiểu chung `T` (ví dụ `HIS/HIS.Desktop.LocalStorage.BackendData/Core/BackendDataWorkerSet.cs:50`) không gán được URI tĩnh.

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

- **Phụ thuộc ngầm qua tên kiểu là nguồn ảnh hưởng lớn nhất.** 13148/26150 tham chiếu đi qua cache, URI không xuất hiện ở chỗ dùng. Bản viết lại nên khai báo tường minh bảng (kiểu → URI tải → biến thể nén) để công cụ tra ảnh hưởng đọc được trực tiếp.
- **Gom URI vào một danh mục duy nhất.** Khi mọi chỗ gọi đều dùng hằng từ một nguồn, tra ảnh hưởng chỉ cần tìm theo tên hằng; không cần ma trận sinh từ nguồn như hiện nay.
- Nên đưa bước sinh lại ma trận vào quy trình kiểm tra trước khi đổi API phía backend.

## 8. Câu hỏi mở / suy luận chưa xác minh

- Mã trong DLL dựng sẵn ở `lib/` có tham chiếu thêm URI nào không? Ma trận chưa tính phần này.
- [Suy luận] Lời đọc cache `HeinRightRouteTypeData` có thật sự thất bại lúc chạy không, hay dữ liệu được nạp vào cache bằng đường khác trước đó?
- Màn hình nào nhúng thành phần dùng chung hoặc thư viện in có tham chiếu tới URI? Ma trận chưa theo vết tầng gián tiếp này, nên danh sách phải kiểm thử ở mục 6.4 có thể thiếu.
- Có bao nhiêu URI được ghép chuỗi lúc chạy (ví dụ `"api/" + tên + "/Get"`)? Ma trận không bắt được những URI này.
