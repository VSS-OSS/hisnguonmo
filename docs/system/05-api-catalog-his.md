# Danh mục API — kho URI dùng chung của backend MOS

> Phạm vi: mọi hằng URI trong kho định tuyến URI dùng chung của MOS · Nguồn chính: `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs` · Mức xác minh: Một phần (bảng sinh tự động từ nguồn; quy tắc section 3 và 5 kiểm chứng trên chỗ gọi, phần ngoại suy gắn `[Suy luận]`)

Số liệu là ảnh chụp ngày 28/10/2026. Chạy lại các lệnh ở gốc repo để kiểm tra.

| Số liệu | Giá trị |
|---|---|
| Dòng chứa `const string` | 584 |
| Trong đó là dòng bị chú thích, không phải hằng | 4 |
| Hằng URI đang hiệu lực | 580 |
| Hằng không phải URI | 0 (mọi giá trị đều có dạng `…/<Thực thể>/<Hậu tố>`, xem 3.1) |
| Số dòng bảng ở section 4 | 580 |
| URI khác nhau (bỏ `/` và khoảng trắng đầu) | 561 |
| Thực thể khác nhau | 242 |

Lệnh đếm, theo đúng thứ tự các dòng trên:

```bash
grep -c 'const string' HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs
grep -cE '^[[:space:]]*//.*const string' HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs
grep -cE '^[[:space:]]*public const string' HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs
grep -E '^[[:space:]]*public const string' HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs | cut -d'"' -f2 | grep -cvE '^[ /]*(api/)?[A-Za-z]+/[A-Za-z0-9]+$'
awk '/^## 4\./{s=1;next} /^## /{s=0} s' docs/system/05-api-catalog-his.md | grep '^| ' | grep -vc '^| Thực thể |'
grep -E '^[[:space:]]*public const string' HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs | cut -d'"' -f2 | sed -E 's#^[ /]+##' | sort -u | wc -l
grep -E '^[[:space:]]*public const string' HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs | cut -d'"' -f2 | awk -F/ '{print $(NF-1)}' | sort -u | wc -l
```

Đối chiếu: 584 dòng `const string` − 4 dòng bị chú thích − 0 hằng không phải URI = 580 dòng bảng.
Các backend khác: [05-api-catalog-others.md](05-api-catalog-others.md).

## 1. Mục đích và phạm vi

File này liệt kê mọi URI có trong kho định tuyến URI dùng chung của MOS, kèm thực thể, kiểu lời gọi và thao tác suy ra từ hậu tố. Cách dựng request, đọc response và xử lý lỗi xem [04-backend-communication.md](04-backend-communication.md). Vai trò từng backend xem [00-index.md mục 5.3](00-index.md#53-các-backend-client-gọi-tới).

**Danh mục này không phải toàn bộ URI client gọi.** Kho dùng chung chỉ chứa một phần nhỏ. Hai nguồn nằm ngoài danh mục (số ước tính, lệnh ở 6.3):

| Nguồn ngoài danh mục | Ước tính |
|---|---|
| Kho URI riêng của từng module (lớp `*RequestUriStore` đặt trong thư mục module) | 449 file, 3207 dòng `const string`, 1591 URI `api/…` khác nhau không có trong kho dùng chung |
| Chuỗi URI viết thẳng tại chỗ gọi | 1815 URI khác nhau, 1572 không có trong kho dùng chung |
| Gộp hai nguồn trên | 2884 URI khác nhau không có trong kho dùng chung, so với khoảng 630 URI khác nhau (649 hằng) trong chín kho dùng chung |

Danh sách đầy đủ 2884 URI này, kèm kênh, lời gọi và vị trí: [05-api-extra.md](05-api-extra.md).

Không thuộc phạm vi: ý nghĩa nghiệp vụ và dữ liệu vào/ra của từng URI, logic phía backend.

## 2. Khái niệm

Kênh backend, lời gọi đọc, lời gọi ghi, gói tham số gửi, envelope kết quả: định nghĩa ở [04-backend-communication.md mục 2](04-backend-communication.md#2-khái-niệm). Kho định tuyến URI, thực thể backend: [00-index.md mục 5.1](00-index.md#51-thuật-ngữ-kỹ-thuật).

| Thuật ngữ | Định nghĩa |
|---|---|
| Thực thể | Đoạn đường dẫn ngay trước đoạn cuối của URI, ví dụ `HisTreatment` trong `api/HisTreatment/GetView` |
| Hậu tố | Đoạn cuối của URI, ví dụ `GetView` |
| Thao tác | Nhãn suy từ hậu tố theo bảng 3.2 |
| Lời gọi | `đọc` hoặc `ghi`, theo nghĩa lời gọi đọc / lời gọi ghi ở file 04 |
| Hằng | Tên định danh mà mã nguồn dùng để lấy URI từ kho |

## 3. Đặc tả hành vi

### 3.1 Dạng URI

- URI là đường dẫn tương đối dạng `api/<Thực thể>/<Hậu tố>`, ghép sau base URL của kênh backend như mô tả ở [04 mục 3.3](04-backend-communication.md#33-dựng-request).
- URI không chứa tham số đường dẫn hay chuỗi truy vấn. Mọi tham số đi trong gói tham số gửi.
- Đoạn thực thể là tên thực thể backend viết liền: `HisTreatment` ứng với `HIS_TREATMENT`, view của nó là `V_HIS_TREATMENT`.
- Giá trị trong kho có ba biến thể lệch dạng chuẩn: 130 hằng bắt đầu bằng `/`, 1 hằng bắt đầu bằng khoảng trắng, 1 hằng thiếu `api/`. Bảng ghi nguyên văn. Hệ quả xem section 8.

### 3.2 Suy ra thao tác và lời gọi từ hậu tố

| Hậu tố | Thao tác | Lời gọi | Dữ liệu trả về quan sát được | Số hằng trong file |
|---|---|---|---|---|
| `Get` | Đọc | đọc | Danh sách bản ghi của thực thể bảng | 162 |
| `GetView`, `GetView<n>` | Đọc view | đọc | Danh sách bản ghi của view `V_…`, hoặc `V_…_<n>` khi có số | 149 |
| `Get` + phần khác | Đọc chuyên biệt | đọc | Theo từng URI | 56 |
| `Create…` | Tạo | ghi | Theo từng URI | 76 |
| `Update…` | Sửa | ghi | Theo từng URI | 60 |
| `Delete` | Xóa | ghi | Đúng/sai; dữ liệu gửi là ID trần ([04 mục 3.2](04-backend-communication.md#32-các-kiểu-gọi)) | 34 |
| `ChangeLock` | Đổi khóa | ghi | Theo từng URI | 6 |
| `Lock`, `UnLock` | Khóa, Mở khóa | ghi | — | 4 |
| Hậu tố khác | Khác [Suy luận] | ghi | Theo từng URI | 33 |

Quy tắc lời gọi: hậu tố bắt đầu bằng `Get` thì dùng lời gọi đọc, còn lại dùng lời gọi ghi. Quy tắc này khớp với mọi chỗ gọi quét được của kho MOS. Chọn bản có envelope hay không là việc của chỗ gọi, URI không quyết định: cùng một URI `Get` được gọi theo cả hai cách.

### 3.3 Quy tắc nhóm và sắp xếp bảng

- Nhóm theo thực thể lấy từ URI, không lấy từ tên hằng. Tên hằng có thể lệch URI, ví dụ hằng có tên `…TREATMENT_LOG_DELETE_DEPARTMENT` trỏ tới `HisDepartmentTran/Delete`.
- Sắp theo thực thể (không phân biệt hoa thường), rồi theo thứ tự thao tác ở bảng 3.2, rồi hậu tố, rồi tên hằng.
- Mỗi hằng một dòng. URI trùng giữa nhiều hằng vẫn liệt kê đủ: 19 URI có từ hai hằng trở lên.

## 4. Contract dữ liệu / giao diện

Nguồn: mọi hằng hiệu lực trong `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs`. Kênh mặc định là MOS ([04 mục 4.5](04-backend-communication.md#45-ánh-xạ-backend--base-url)); ngoại lệ xem section 5. Cột Lời gọi suy theo quy tắc 3.2. Phân bố thao tác: Đọc 162, Đọc view 149, Đọc chuyên biệt 56, Tạo 76, Sửa 60, Xóa 34, Đổi khóa 6, Khóa 2, Mở khóa 2, Khác 33.

| Thực thể | URI | Lời gọi | Thao tác | Hằng |
|---|---|---|---|---|
| HisAccidentHurt | `api/HisAccidentHurt/Get` | đọc | Đọc | `HIS_ACCIDENT_HURT_GET` |
| HisAccidentHurt | `api/HisAccidentHurt/GetView` | đọc | Đọc view | `HIS_ACCIDENT_HURT_GETVIEW` |
| HisAccidentHurt | `api/HisAccidentHurt/Create` | ghi | Tạo | `HIS_ACCIDENT_HURT_CREATE` |
| HisAccidentHurt | `api/HisAccidentHurt/Update` | ghi | Sửa | `HIS_ACCIDENT_HURT_UPDATE` |
| HisAccidentHurt | `api/HisAccidentHurt/Delete` | ghi | Xóa | `HIS_ACCIDENT_HURT_DELETE` |
| HisAccidentHurt | `api/HisAccidentHurt/ChangeLock` | ghi | Đổi khóa | `HIS_ACCIDENT_HURT_CHANGE_LOG` |
| HisAccidentHurtType | `api/HisAccidentHurtType/Get` | đọc | Đọc | `HIS_ACCIDENT_HURT_TYPE_GET` |
| HisAccountBook | `api/HisAccountBook/Get` | đọc | Đọc | `HIS_ACCOUNT_BOOK_GET` |
| HisAccountBook | `api/HisAccountBook/GetView` | đọc | Đọc view | `HIS_ACCOUNT_BOOK_GETVIEW` |
| HisAccountBook | `api/HisAccountBook/Create` | ghi | Tạo | `HIS_ACCOUNT_BOOK_CREATE` |
| HisAccountBook | `api/HisAccountBook/Update` | ghi | Sửa | `HIS_ACCOUNT_BOOK_UPDATE` |
| HisAccountBook | `api/HisAccountBook/Delete` | ghi | Xóa | `HIS_ACCOUNT_BOOK_DELETE` |
| HisAccountBook | `api/HisAccountBook/ChangeLock` | ghi | Đổi khóa | `HIS_ACCOUNT_BOOK_CHANGE_LOG` |
| HisAcinInteractive | `/api/HisAcinInteractive/Get` | đọc | Đọc | `HIS_ACIN_INTERACTIVE_GET` |
| HisAcinInteractive | `/api/HisAcinInteractive/GetView` | đọc | Đọc view | `HIS_ACIN_INTERACTIVE_GETVIEW` |
| HisActiveIngrBhyt | `api/HisActiveIngrBhyt/Get` | đọc | Đọc | `HIS_ACTIVE_INGR_BHYT_GET` |
| HisAggrExpMest | `api/HisAggrExpMest/GetView` | đọc | Đọc view | `HIS_AGGR_EXP_MEST_GETVIEW` |
| HisAggrExpMest | `/api/HisAggrExpMest/Create` | ghi | Tạo | `HIS_AGGREGATE_EXP_MEST_CREATE` |
| HisAggrExpMest | `api/HisAggrExpMest/Create` | ghi | Tạo | `HIS_AGGR_EXP_MEST_CREATE` |
| HisAggrExpMest | `api/HisAggrExpMest/CreateSdo` | ghi | Tạo | `HIS_AGGR_EXP_MEST_CREATE_SDO` |
| HisAggrImpMest | `api/HisAggrImpMest/GetView` | đọc | Đọc view | `HIS_AGGR_IMP_MEST_GETVIEW` |
| HisAggrImpMest | `/api/HisAggrImpMest/Create` | ghi | Tạo | `HIS_AGGREGATE_IMP_MEST_CREATE` |
| HisAggrImpMest | `api/HisAggrImpMest/Create` | ghi | Tạo | `HIS_AGGR_IMP_MEST_CREATE` |
| HisAggrImpMest | `api/HisAggrImpMest/CreateOdd` | ghi | Tạo | `HIS_AGGR_IMP_MEST_CREATE_ODD` |
| HisAnticipate | `/api/HisAnticipate/Get` | đọc | Đọc | `HIS_ANTICIPATE_GET` |
| HisAnticipate | `api/HisAnticipate/GetView` | đọc | Đọc view | `HIS_ANTICIPATE_GETVIEW` |
| HisAnticipate | `api/HisAnticipate/Create` | ghi | Tạo | `HIS_ANTICIPATE_CREATE` |
| HisAnticipate | `/api/HisAnticipate/Delete` | ghi | Xóa | `HIS_ANTICIPATE_DELETE` |
| HisAnticipateBlty | `api/HisAnticipateBlty/GetView` | đọc | Đọc view | `HIS_ANTICIPATE_BLTY_GETVIEW` |
| HisAnticipateMaty | `api/HisAnticipateMaty/GetView` | đọc | Đọc view | `HIS_ANTICIPATE_MATY_GETVIEW` |
| HisAnticipateMety | `api/HisAnticipateMety/GetView` | đọc | Đọc view | `HIS_ANTICIPATE_METY_GETVIEW` |
| HisAnticipateType | `api/HisAnticipateType/GetView` | đọc | Đọc view | `HIS_ANTICIPATE_TYPE_GETVIEW` |
| HisAppointment | `/api/HisAppointment/Get` | đọc | Đọc | `HIS_APPOINTMENT_GET` |
| HisAwareness | `api/HisAwareness/Get` | đọc | Đọc | `HIS_AWARENESS_GET` |
| HisAwareness | `api/HisAwareness/Create` | ghi | Tạo | `HIS_AWARENESS_CREATE` |
| HisAwareness | `api/HisAwareness/Update` | ghi | Sửa | `HIS_AWARENESS_UPDATE` |
| HisAwareness | `api/HisAwareness/Delete` | ghi | Xóa | `HIS_AWARENESS_DELETE` |
| HisBaby | `api/HisBaby/GetView` | đọc | Đọc view | `HIS_BABY_GETVIEW` |
| HisBaby | `api/HisBaby/Create` | ghi | Tạo | `HIS_BABY_CREATE` |
| HisBaby | `api/HisBaby/Update` | ghi | Sửa | `HIS_BABY_UPDATE` |
| HisBaby | `api/HisBaby/Delete` | ghi | Xóa | `HIS_BABY_DELETE` |
| HisBed | `api/HisBed/GetView` | đọc | Đọc view | `HIS_BED_GETVIEW` |
| HisBedBsty | `/api/HisBedBsty/GetView` | đọc | Đọc view | `HIS_BED_BSTY_GETVIEW` |
| HisBedLog | `/api/HisBedLog/Create` | ghi | Tạo | `HIS_BED_LOG_CREATE` |
| HisBedLog | `api/HisBedLog/Update` | ghi | Sửa | `HIS_BED_LOG_UPDATE` |
| HisBedRoom | `api/HisBedRoom/GetView` | đọc | Đọc view | `HIS_BED_ROOM_GETVIEW` |
| HisBedServiceType | `api/HisBedServiceType/Get` | đọc | Đọc | `HIS_BED_SERVICE_TYPE_GET` |
| HisBedServiceType | `api/HisBedServiceType/GetView` | đọc | Đọc view | `HIS_BED_SERVICE_TYPE_GETVIEW` |
| HisBedType | `api/HisBedType/Get` | đọc | Đọc | `HIS_BED_TYPE_GET` |
| HisBedType | `api/HisBedType/Create` | ghi | Tạo | `HIS_BED_TYPE_CREATE` |
| HisBedType | `api/HisBedType/Update` | ghi | Sửa | `HIS_BED_TYPE_UPDATE` |
| HisBedType | `api/HisBedType/Delete` | ghi | Xóa | `HIS_BED_TYPE_DELETE` |
| HisBhytBlacklist | `api/HisBhytBlacklist/Get` | đọc | Đọc | `HIS_BHYT_BLACKLIST_GET` |
| HisBhytWhitelist | `api/HisBhytWhitelist/Get` | đọc | Đọc | `HIS_BHYT_WHITELIST_GET` |
| HisBid | `api/HisBid/Get` | đọc | Đọc | `HIS_BID_GET` |
| HisBid | `api/HisBid/GetView` | đọc | Đọc view | `HIS_BID_GETVIEW` |
| HisBid | `api/HisBid/Create` | ghi | Tạo | `HIS_BID_CREATE` |
| HisBid | `api/HisBid/Delete` | ghi | Xóa | `HIS_BID_DELETE` |
| HisBidBloodType | `api/HisBidBloodType/GetView` | đọc | Đọc view | `HIS_BID_BLOOD_TYPE_GETVIEW` |
| HisBidMaterialType | `api/HisBidMaterialType/GetView` | đọc | Đọc view | `HIS_BID_MATERIAL_TYPE_GETVIEW` |
| HisBidMedicineType | `api/HisBidMedicineType/GetView` | đọc | Đọc view | `HIS_BID_MEDICINE_TYPE_GETVIEW` |
| HisBill | `api/HisBill/Get` | đọc | Đọc | `HIS_BILL_GET` |
| HisBill | `api/HisBill/GetView` | đọc | Đọc view | `HIS_BILL_GETVIEW` |
| HisBill | `api/HisBill/Create` | ghi | Tạo | `HIS_BILL_CREATE` |
| HisBill | `api/HisBill/Cancel` | ghi | Khác [Suy luận] | `HIS_BILL_CANCEL` |
| HisBlood | `api/HisBlood/Get` | đọc | Đọc | `HIS_BLOOD_GET` |
| HisBlood | `api/HisBlood/GetView` | đọc | Đọc view | `HIS_BLOOD_GETVIEW` |
| HisBloodABO | `api/HisBloodABO/Get` | đọc | Đọc | `HIS_BLOOD_ABO__GET` |
| HisBloodRh | `api/HisBloodRh/Get` | đọc | Đọc | `HIS_BLOOD_RH__GET` |
| HisBloodType | `/api/HisBloodType/Get` | đọc | Đọc | `HIS_BLOOD_TYPE_GET` |
| HisBloodType | `api/HisBloodType/GetView` | đọc | Đọc view | `HIS_BLOOD_TYPE_GETVIEW` |
| HisBloodType | `/api/HisBloodType/GetInStockBloodType` | đọc | Đọc chuyên biệt | `HIS_BLOOD_TYPE_GETVIEW_BY_IN_STOCK` |
| HisBloodType | `api/HisBloodType/Create` | ghi | Tạo | `HIS_BLOOD_TYPE_CREATE` |
| HisBloodType | `api/HisBloodType/Update` | ghi | Sửa | `HIS_BLOOD_TYPE_UPDATE` |
| HisBloodType | `api/HisBloodType/Delete` | ghi | Xóa | `HIS_BLOOD_TYPE_DELETE` |
| HisBloodType | `api/HisBloodType/ChangeLock` | ghi | Đổi khóa | `HIS_BLOOD_TYPE_CHANGE_LOCK` |
| HisBornPosition | `api/HisBornPosition/Get` | đọc | Đọc | `HIS_BORN_POSITION_GET` |
| HisBornResult | `api/HisBornResult/Get` | đọc | Đọc | `HIS_BORN_RESULT_GET` |
| HisBornType | `api/HisBornType/Get` | đọc | Đọc | `HIS_BORN_TYPE_GET` |
| HisBranch | `/api/HisBranch/Get` | đọc | Đọc | `HIS_BRANCH_GET` |
| HisCacheMonitor | `api/HisCacheMonitor/Get` | đọc | Đọc | `HIS_CACHE_MONITOR_GET` |
| HisCacheMonitor | `api/HisCacheMonitor/Create` | ghi | Tạo | `HIS_CACHE_MONITOR_CREATE` |
| HisCacheMonitor | `api/HisCacheMonitor/Update` | ghi | Sửa | `HIS_CACHE_MONITOR_UPDATE` |
| HisCacheMonitor | `api/HisCacheMonitor/Delete` | ghi | Xóa | `HIS_CACHE_MONITOR_DELETE` |
| HisCard | `api/HisCard/GetViewByCode` | đọc | Đọc chuyên biệt | `HIS_CARD_GETVIEWBYSERVICECODE` |
| HisCard | `/api/HisCard/GetViewByCode` | đọc | Đọc chuyên biệt | `HIS_CARD_GET_VIEW_BY_CODE` |
| HisCare | `api/HisCare/Get` | đọc | Đọc | `HIS_CARE_GET` |
| HisCare | `api/HisCare/Create` | ghi | Tạo | `HIS_CARE_CREATE` |
| HisCare | `api/HisCare/Update` | ghi | Sửa | `HIS_CARE_UPDATE` |
| HisCare | `api/HisCare/Delete` | ghi | Xóa | `HIS_CARE_DELETE` |
| HisCareDetail | `api/HisCareDetail/GetView` | đọc | Đọc view | `HIS_CARE_DETAIL_GETVIEW` |
| HisCareDetail | `api/HisCareDetail/Create` | ghi | Tạo | `HIS_CARE_DETAIL_CREATE` |
| HisCareDetail | `api/HisCareDetail/Update` | ghi | Sửa | `HIS_CARE_DETAIL_UPDATE` |
| HisCareDetail | `api/HisCareDetail/Delete` | ghi | Xóa | `HIS_CARE_DETAIL_DELETE` |
| HisCareer | `api/HisCareer/Get` | đọc | Đọc | `HIS_CAREER_GET` |
| HisCareSum | `api/HisCareSum/GetView` | đọc | Đọc view | `HIS_CARE_SUM_GETVIEW` |
| HisCareSum | `api/HisCareSum/Create` | ghi | Tạo | `HIS_CARE_SUM_CREATE` |
| HisCareSum | `api/HisCareSum/Update` | ghi | Sửa | `HIS_CARE_SUM_UPDATE` |
| HisCareSum | `/api/HisCareSum/Delete` | ghi | Xóa | `HIS_CARE_SUM_DELETE` |
| HisCareType | `api/HisCareType/Get` | đọc | Đọc | `HIS_CARE_TYPE_GET` |
| HisCareType | `api/HisCareType/Create` | ghi | Tạo | `HIS_CARE_TYPE_CREATE` |
| HisCaroAccountBook | `api/HisCaroAccountBook/Get` | đọc | Đọc | `HIS_CARO_ACCOUNT_BOOK_GET` |
| HisCashierRoom | `api/HisCashierRoom/Get` | đọc | Đọc | `HIS_CASHIER_ROOM_GET` |
| HisCashierRoom | `api/HisCashierRoom/GetView` | đọc | Đọc view | `HIS_CASHIER_ROOM_GETVIEW` |
| HisChmsExpMest | `api/HisChmsExpMest/GetView` | đọc | Đọc view | `HIS_CHMS_EXP_MEST_GETVIEW` |
| HisChmsExpMest | `api/HisChmsExpMest/GetView1` | đọc | Đọc view | `HIS_CHMS_EXP_MEST_1_GETVIEW` |
| HisChmsExpMest | `api/HisChmsExpMest/Create` | ghi | Tạo | `HIS_CHMS_EXP_MEST_CREATE` |
| HisChmsExpMest | `api/HisChmsExpMest/Update` | ghi | Sửa | `HIS_CHMS_EXP_MEST_UPDATE` |
| HisChmsImpMest | `api/HisChmsImpMest/GetView` | đọc | Đọc view | `HIS_CHMS_IMP_MEST_GETVIEW` |
| HisChmsImpMest | `/api/HisChmsImpMest/Create` | ghi | Tạo | `HIS_CHMS_IMP_MEST_CREATE` |
| HisConfig | `/api/HisConfig/ResetAll` | ghi | Khác [Suy luận] | `HIS_CONFIG_RESET` |
| HisDataStore | `api/HisDataStore/GetView` | đọc | Đọc view | `HIS_DATA_STORE_GETVIEW` |
| HisDeath | `api/HisDeath/Get` | đọc | Đọc | `HIS_DEATH_GET` |
| HisDeath | `/api/HisDeath/Get` | đọc | Đọc | `V_HIS_DEATH_GET` |
| HisDeath | `/api/HisDeath/Update` | ghi | Sửa | `HIS_DEATH_UPDATE` |
| HisDeath | `/api/HisDeath/Delete` | ghi | Xóa | `HIS_DEATH_DELETE` |
| HisDeathCause | `/api/HisDeathCause/Get` | đọc | Đọc | `HIS_DEATH_CAUSE_GET` |
| HisDeathWithin | `/api/HisDeathWithin/Get` | đọc | Đọc | `HIS_DEATH_WITHIN_GET` |
| HisDebate | `api/HisDebate/Get` | đọc | Đọc | `HIS_DEBATE_GET` |
| HisDebate | `/api/HisDebate/Create` | ghi | Tạo | `HIS_DEBATE_CREATE` |
| HisDebate | `api/HisDebate/CreateAutoTracking` | ghi | Tạo | `HIS_DEBATE_CREATE_AUTO_TRACKING` |
| HisDebate | `/api/HisDebate/Update` | ghi | Sửa | `HIS_DEBATE_UPDATE` |
| HisDebate | `api/HisDebate/UpdateWithTracking` | ghi | Sửa | `HIS_DEBATE_UPDATE_WITH_TRACKING` |
| HisDebate | `/api/HisDebate/Delete` | ghi | Xóa | `HIS_DEBATE_DELETE` |
| HisDebateUser | `api/HisDebateUser/Get` | đọc | Đọc | `HIS_DEBATE_USER_GET` |
| HisDepaExpMest | `api/HisDepaExpMest/GetView` | đọc | Đọc view | `HIS_DEPA_EXP_MEST_GETVIEW` |
| HisDepaExpMest | `api/HisDepaExpMest/Create` | ghi | Tạo | `HIS_DEPA_EXP_MEST_CREATE` |
| HisDepaExpMest | `api/HisDepaExpMest/Update` | ghi | Sửa | `HIS_DEPA_EXP_MEST_UPDATE` |
| HisDepartment | `api/HisDepartment/Get` | đọc | Đọc | `HIS_DEPARTMENT_GET` |
| HisDepartmentTran | `api/HisDepartmentTran/Get` | đọc | Đọc | `HIS_DEPARTMENT_TRAN_GET` |
| HisDepartmentTran | `/api/HisDepartmentTran/GetView` | đọc | Đọc view | `HIS_DEPARTMENT_TRAN_GETVIEW` |
| HisDepartmentTran | `api/HisDepartmentTran/GetHospitalInOut` | đọc | Đọc chuyên biệt | `HIS_DEPARTMENT_TRAN_GETHOSPITALINOUT` |
| HisDepartmentTran | `api/HisDepartmentTran/Create` | ghi | Tạo | `HIS_DEPARTMENT_TRAN_CREATE` |
| HisDepartmentTran | `/api/HisDepartmentTran/Create` | ghi | Tạo | `HIS_TREATMENT_LOG_CREATE_DEPARTMENT_TRAN` |
| HisDepartmentTran | `api/HisDepartmentTran/Update` | ghi | Sửa | `HIS_DEPARTMENT_TRAN_UPDATE` |
| HisDepartmentTran | `/api/HisDepartmentTran/Update` | ghi | Sửa | `HIS_TREATMENT_LOG_UPDATE_DEPARTMENT_TRAN` |
| HisDepartmentTran | `/api/HisDepartmentTran/Delete` | ghi | Xóa | `HIS_TREATMENT_LOG_DELETE_DEPARTMENT` |
| HisDepartmentTran | `api/HisDepartmentTran/Receive` | ghi | Khác [Suy luận] | `HIS_DEPARTMENT_TRAN_RECEIVE` |
| HisDeposit | `api/HisDeposit/Delete` | ghi | Xóa | `HIS_DEPOSIT_DELETE` |
| HisDereDetail | `api/HisDereDetail/Get` | đọc | Đọc | `HIS_DERE_DETAIL_GET` |
| HisDereDetail | `api/HisDereDetail/GetView` | đọc | Đọc view | `HIS_DERE_DETAIL_GETVIEW` |
| HisDhst | `api/HisDhst/Get` | đọc | Đọc | `HIS_DHST_GET` |
| HisDhst | `api/HisDhst/Create` | ghi | Tạo | `HIS_DHST_CREATE` |
| HisDhst | `api/HisDhst/Update` | ghi | Sửa | `HIS_DHST_UPDATE` |
| HisDhst | `api/HisDhst/Delete` | ghi | Xóa | `HIS_DHST_DELETE` |
| HisDiimServiceReq | `/api/HisDiimServiceReq/GetView` | đọc | Đọc view | `HIS_DIIM_SERVICE_REQ_GET` |
| HisDiimServiceType | `api/HisDiimServiceType/Get` | đọc | Đọc | `HIS_DIIM_SERVICE_TYPE_GET` |
| HisDiimServiceType | `api/HisDiimServiceType/GetView` | đọc | Đọc view | `HIS_DIIM_SERVICE_TYPE_GETVIEW` |
| HisDiseaseRelation | `/api/HisDiseaseRelation/Get` | đọc | Đọc | `HIS_DISEASE_RELATION` |
| HisDiseaseRelation | `api/HisDiseaseRelation/Get` | đọc | Đọc | `HIS_DISEASE_RELATION_GET` |
| HisEkipUser | `api/HisEkipUser/GetView` | đọc | Đọc view | `HIS_EKIP_USER_GETVIEW` |
| HisEmergencyWTime | `/api/HisEmergencyWTime/Get` | đọc | Đọc | `HIS_EMERGENCY_TIME_GET` |
| HisEmergencyWtime | `/api/HisEmergencyWtime/Get` | đọc | Đọc | `HIS_EMERGENCY_WTIME_GET` |
| HisEmotionlessMethod | `api/HisEmotionlessMethod/Get` | đọc | Đọc | `HIS_EMOTIONLESS_METHOD_GET` |
| HisEmteMaterialType | `api/HisEmteMaterialType/GetView` | đọc | Đọc view | `HIS_EMTE_MATERIAL_TYPE_GETVIEW` |
| HisEmteMedicineType | `api/HisEmteMedicineType/GetView` | đọc | Đọc view | `HIS_EMTE_MEDICINE_TYPE_GETVIEW` |
| HisEndoServiceReq | `/api/HisEndoServiceReq/GetView` | đọc | Đọc view | `HIS_ENDO_SERVICE_REQ_GETVIEW` |
| HisEndoServiceType | `api/HisEndoServiceType/Get` | đọc | Đọc | `HIS_ENDO_SERVICE_TYPE_GET` |
| HisEndoServiceType | `api/HisEndoServiceType/GetView` | đọc | Đọc view | `HIS_ENDO_SERVICE_TYPE_GETVIEW` |
| HisExamSereDire | `/api/HisExamSereDire/GetView` | đọc | Đọc view | `HIS_EXAM_SERE_DIRE_GETVIEW` |
| HisExamServiceReq | `api/HisExamServiceReq/Get` | đọc | Đọc | `HIS_EXAM_SERVICE_REQ_GET` |
| HisExamServiceReq | `api/HisExamServiceReq/GetView` | đọc | Đọc view | `HIS_EXAM_SERVICE_REQ_GETVIEW` |
| HisExamServiceReq | `/api/HisExamServiceReq/Update` | ghi | Sửa | `HIS_EXAM_SERVICE_REQ_UPDATE` |
| HisExamServiceReq | `api/HisExamServiceReq/Register` | ghi | Khác [Suy luận] | `HIS_EXAM_SERVICE_REQ_REGISTER` |
| HisExamServiceType | `api/HisExamServiceType/Get` | đọc | Đọc | `HIS_EXAM_SERVICE_TYPE_GET` |
| HisExamServiceType | `api/HisExamServiceType/GetView` | đọc | Đọc view | `HIS_EXAM_SERVICE_TYPE_GETVIEW` |
| HisExecuteGroup | `api/HisExecuteGroup/Get` | đọc | Đọc | `HIS_EXECUTE_GROUP_GET` |
| HisExecuteRole | `api/HisExecuteRole/Get` | đọc | Đọc | `HIS_EXECUTE_ROLE_GET` |
| HisExecuteRoom | `api/HisExecuteRoom/Get` | đọc | Đọc | `HIS_EXECUTE_ROOM_GET` |
| HisExecuteRoom | `api/HisExecuteRoom/GetView` | đọc | Đọc view | `HIS_EXECUTE_ROOM_GETVIEW` |
| HisExpMest | `api/HisExpMest/Get` | đọc | Đọc | `HIS_EXP_MEST_GET` |
| HisExpMest | `api/HisExpMest/GetView` | đọc | Đọc view | `HIS_EXP_MEST_GETVIEW` |
| HisExpMest | `api/HisExpMest/GetView1` | đọc | Đọc view | `HIS_EXP_MEST_1_GETVIEW` |
| HisExpMest | `api/HisExpMest/GetViewWithoutDataDomainFilter` | đọc | Đọc chuyên biệt | `HIS_EXP_MEST_GETVIEW_WITHOUT_DATA_DOMAIN` |
| HisExpMest | `api/HisExpMest/GetWithoutDataDomainFilter` | đọc | Đọc chuyên biệt | `HIS_EXP_MEST_GET_WITHOUT_DATA_DOMAIN` |
| HisExpMest | `api/HisExpMest/UpdateStatus` | ghi | Sửa | `HIS_EXP_MEST_UPDATE_STATUS` |
| HisExpMest | `/api/HisExpMest/Delete` | ghi | Xóa | `HIS_EXP_MEST_DELETE` |
| HisExpMest | `api/HisExpMest/Export` | ghi | Khác [Suy luận] | `HIS_EXP_MEST_EXPORT` |
| HisExpMest | `api/HisExpMest/ExportBlood` | ghi | Khác [Suy luận] | `HIS_EXP_MEST_EXPORTBLOOD` |
| HisExpmest | `api/HisExpmest/RemoveAggr` | ghi | Khác [Suy luận] | `HIS_EXPMEST_REMOVEAGGR` |
| HisExpMestBlood | `api/HisExpMestBlood/Get` | đọc | Đọc | `HIS_EXP_MEST_BLOOD_GET` |
| HisExpMestBlood | `api/HisExpMestBlood/GetView` | đọc | Đọc view | `HIS_EXP_MEST_BLOOD_GETVIEW` |
| HisExpMestBlty | `api/HisExpMestBlty/Get` | đọc | Đọc | `HIS_EXP_MEST_BLTY_GET` |
| HisExpMestBlty | `api/HisExpMestBlty/GetView` | đọc | Đọc view | `HIS_EXP_MEST_BLTY_GETVIEW` |
| HisExpMestBlty | `api/HisExpMestBlty/Create` | ghi | Tạo | `HIS_EXP_MEST_BLTY_CREATE` |
| HisExpMestMaterial | `api/HisExpMestMaterial/Get` | đọc | Đọc | `HIS_EXP_MEST_MATERIAL_GET` |
| HisExpMestMaterial | `api/HisExpMestMaterial/GetView` | đọc | Đọc view | `HIS_EXP_MEST_MATERIAL_GETVIEW` |
| HisExpMestMaterial | `api/HisExpMestMaterial/GetView1` | đọc | Đọc view | `HIS_EXP_MEST_MATERIAL_GETVIEW1` |
| HisExpMestMaterial | `api/HisExpMestMaterial/GetViewByAggrExpMestIdAndGroupByMaterial` | đọc | Đọc chuyên biệt | `HIS_EXP_MEST_MATERIAL_GETVIEW_BY_AGGR_EMPMEST_ID_GROUPBY_MATERIAL` |
| HisExpMestMaty | `/api/HisExpMestMaty/GetView` | đọc | Đọc view | `HIS_EXP_MEST_MATY_GETVIEW` |
| HisExpMestMedicine | `api/HisExpMestMedicine/Get` | đọc | Đọc | `HIS_EXP_MEST_MEDICINE_GET` |
| HisExpMestMedicine | `api/HisExpMestMedicine/GetView` | đọc | Đọc view | `HIS_EXP_MEST_MEDICINE` |
| HisExpMestMedicine | `api/HisExpMestMedicine/GetView` | đọc | Đọc view | `HIS_EXP_MEST_MEDICINE_GETVIEW` |
| HisExpMestMedicine | `api/HisExpMestMedicine/GetView1` | đọc | Đọc view | `HIS_EXP_MEST_MEDICINE_GETVIEW1` |
| HisExpMestMedicine | `/api/HisExpMestMedicine/GetSdoByTreatmentId` | đọc | Đọc chuyên biệt | `HIS_EXP_MEST_MEDICINE_GETSDO_BY_TREATMENT_ID` |
| HisExpMestMedicine | `api/HisExpMestMedicine/GetViewAndIncludeChildrenByExpMestId` | đọc | Đọc chuyên biệt | `HIS_EXP_MEST_MEDICINE_GETVIEWANDINCLUDECHIILDRENBYEXPMESTID` |
| HisExpMestMedicine | `api/HisExpMestMedicine/GetViewByAggrExpMestIdAndGroupByMedicine` | đọc | Đọc chuyên biệt | `HIS_EXP_MEST_MEDICINE_GETVIEW_BY_AGGR_EMPMEST_ID_GROUPBY_MEDICINE` |
| HisExpMestMety | `/api/HisExpMestMety/GetView` | đọc | Đọc view | `HIS_EXP_MEST_METY_GETVIEW` |
| HisExpMestOther | `/api/HisExpMestOther/GetView` | đọc | Đọc view | `HIS_EXP_MEST_OTHER_GETVIEW` |
| HisExpMestReason | `api/HisExpMestReason/Get` | đọc | Đọc | `HIS_EXP_MEST_REASON_GET` |
| HisExpMestStt | `api/HisExpMestStt/Get` | đọc | Đọc | `HIS_EXP_MEST_STT_GET` |
| HisExpMestTemplate | `api/HisExpMestTemplate/Get` | đọc | Đọc | `HIS_EXP_MEST_TEMPLATE_GET` |
| HisExpMestTemplate | `api/HisExpMestTemplate/Create` | ghi | Tạo | `HIS_EXP_MEST_TEMPLATE_CREATE` |
| HisExpMestType | `api/HisExpMestType/Get` | đọc | Đọc | `HIS_EXP_MEST_TYPE_GET` |
| HisFuexServiceReq | `/api/HisFuexServiceReq/GetView` | đọc | Đọc view | `HIS_FUEX_SERVICE_REQ_GETVIEW` |
| HisFuexServiceType | `api/HisFuexServiceType/Get` | đọc | Đọc | `HIS_FUEX_SERVICE_TYPE_GET` |
| HisFuexServiceType | `api/HisFuexServiceType/GetView` | đọc | Đọc view | `HIS_FUEX_SERVICE_TYPE_GETVIEW` |
| HisFund | `api/HisFund/Get` | đọc | Đọc | `HIS_FUND_GET` |
| HisGender | `api/HisGender/Get` | đọc | Đọc | `HIS_GENDER_GET` |
| HisGibaImpMest | `api/HisGibaImpMest/Create` | ghi | Tạo | `HIS_GIBA_IMP_MEST_CREATE` |
| HisHeinApproval | `api/HisHeinApproval/Get` | đọc | Đọc | `HIS_HEIN_APPROVAL_GET` |
| HisHeinApprovalBhyt | `/api/HisHeinApprovalBhyt/Create` | ghi | Tạo | `HIS_HEIN_APPROVAL_BHYT_CREATE` |
| HisHeinApprovalBhyt | `/api/HisHeinApprovalBhyt/CreateNew` | ghi | Tạo | `HIS_HEIN_APPROVAL_BHYT_CREATENEW` |
| HisHeinService | `api/HisHeinService/Get` | đọc | Đọc | `HIS_HEIN_SERVICE_GET` |
| HisHeinServiceBhyt | `api/HisHeinServiceBhyt/GetView` | đọc | Đọc view | `HIS_HEIN_SERVICE_BHYT_GETVIEW` |
| HisHeinServiceBhyt | `api/HisHeinServiceBhyt/Create` | ghi | Tạo | `HIS_HEIN_SERVICE_BHYT_CREATE` |
| HisHeinServicePrice | `/api/HisHeinServicePrice/Get` | đọc | Đọc | `HIS_HEIN_SERVICE_PRICE_GET` |
| HisHeinServiceType | `api/HisHeinServiceType/Get` | đọc | Đọc | `HIS_HEIN_SERVICE_TYPE_GET` |
| HisHtu | `/api/HisHtu/Get` | đọc | Đọc | `HIS_HTU_GET` |
| HisIcd | `/api/HisIcd/Get` | đọc | Đọc | `HIS_ICD` |
| HisIcd | `api/HisIcd/Get` | đọc | Đọc | `HIS_ICD_GET` |
| HisIcdCm | `api/HisIcdCm/Get` | đọc | Đọc | `HIS_ICD_CM_GET` |
| HisIcdSkinPathology | `api/HisIcdSkinPathology/Get` | đọc | Đọc | `HIS_ICD_SKIN_PATHOLOGY_GET` |
| HisIcdSkinPathology | `api/HisIcdSkinPathology/Create` | ghi | Tạo | `HIS_ICD_SKIN_PATHOLOGY_CREATE` |
| HisIcdSkinPathology | `api/HisIcdSkinPathology/Update` | ghi | Sửa | `HIS_ICD_SKIN_PATHOLOGY_UPDATE` |
| HisIcdSkinPathology | `api/HisIcdSkinPathology/Delete` | ghi | Xóa | `HIS_ICD_SKIN_PATHOLOGY_DELETE` |
| HisImpMest | `api/HisImpMest/Get` | đọc | Đọc | `HIS_IMP_MEST_GET` |
| HisImpMest | `api/HisImpMest/GetView` | đọc | Đọc view | `HIS_IMP_MEST_GETVIEW` |
| HisImpMest | `api/HisImpMest/GetViewWithoutDataDomainFilter` | đọc | Đọc chuyên biệt | `HIS_IMP_MEST_GETVIEW_WITHOUT_DATA_DOMAIN` |
| HisImpMest | `api/HisImpMest/GetWithoutDataDomainFilter` | đọc | Đọc chuyên biệt | `HIS_IMP_MEST_GET_WITHOUT_DATA_DOMAIN` |
| HisImpMest | `api/HisImpMest/UpdateStatus` | ghi | Sửa | `HIS_IMP_MEST_UPDATE_STATUS` |
| HisImpMest | `/api/HisImpMest/Delete` | ghi | Xóa | `HIS_IMP_MEST_DELETE` |
| HisImpMest | `api/HisImpMest/Import` | ghi | Khác [Suy luận] | `HIS_IMP_MEST_IMPORT` |
| HisImpMestBlood | `api/HisImpMestBlood/GetView` | đọc | Đọc view | `HIS_IMP_MEST_BLOOD_GETVIEW` |
| HisImpMestMaterial | `api/HisImpMestMaterial/Get` | đọc | Đọc | `HIS_IMP_MEST_MATERIAL_GET` |
| HisImpMestMaterial | `api/HisImpMestMaterial/GetView` | đọc | Đọc view | `HIS_IMP_MEST_MATERIAL_GETVIEW` |
| HisImpMestMaterial | `api/HisImpMestMaterial/GetViewAndIncludeChildrenByImpMestId` | đọc | Đọc chuyên biệt | `HIS_IMP_MEST_MATERIAL_GETVIEW_AND_INCLUDE_CHILDREN_BY_IMP_MEST_ID` |
| HisImpMestMaterial | `api/HisImpMestMaterial/GetViewByAggrImpMestIdAndGroupByMaterial` | đọc | Đọc chuyên biệt | `HIS_IMP_MEST_MATERIAL_GETVIEW_BY_AGGR_IMPMEST_ID_GROUPBY_MATERIAL` |
| HisImpMestMaterial | `/api/HisImpMestMaterial/GetViewWithInStockAmount` | đọc | Đọc chuyên biệt | `HIS_IMP_MEST_MATERIAL_GETVIEW_WITH_IN_STOCK_AMOUNT` |
| HisImpMestMedicine | `api/HisImpMestMedicine/Get` | đọc | Đọc | `HIS_IMP_MEST_MEDICINE_GET` |
| HisImpMestMedicine | `api/HisImpMestMedicine/GetView` | đọc | Đọc view | `HIS_IMP_MEST_MEDICINE_GETVIEW` |
| HisImpMestMedicine | `api/HisImpMestMedicine/GetViewAndIncludeChildrenByImpMestId` | đọc | Đọc chuyên biệt | `HIS_IMP_MEST_MEDICINE_GETVIEW_AND_INCLUDE_CHILDREN_BY_IMP_MEST_ID` |
| HisImpMestMedicine | `api/HisImpMestMedicine/GetViewByAggrImpMestIdAndGroupByMedicine` | đọc | Đọc chuyên biệt | `HIS_IMP_MEST_MEDICINE_GETVIEW_BY_AGGR_IMPMEST_ID_GROUPBY_MEDICINE` |
| HisImpMestMedicine | `/api/HisImpMestMedicine/GetViewWithInStockAmount` | đọc | Đọc chuyên biệt | `HIS_IMP_MEST_MEDICINE_GETVIEW_WITH_IN_STOCK_AMOUNT` |
| HisImpMestStt | `api/HisImpMestStt/Get` | đọc | Đọc | `HIS_IMP_MEST_STT_GET` |
| HisImpMestType | `api/HisImpMestType/Get` | đọc | Đọc | `HIS_IMP_MEST_TYPE_GET` |
| HisImpSource | `api/HisImpSource/Get` | đọc | Đọc | `HIS_IMP_SOURCE_GET` |
| HisInfusion | `api/HisInfusion/Get` | đọc | Đọc | `HIS_INFUSION_GET` |
| HisInfusion | `api/HisInfusion/GetView` | đọc | Đọc view | `HIS_INFUSION_GETVIEW` |
| HisInfusion | `api/HisInfusion/GetCommonInfo` | đọc | Đọc chuyên biệt | `HIS_INFUSION_GETCOMMON_INFO` |
| HisInfusion | `api/HisInfusion/GetFeeView` | đọc | Đọc chuyên biệt | `HIS_INFUSION_GETFEEVIEW` |
| HisInfusion | `api/HisInfusion/GetSdoWasInDepartment` | đọc | Đọc chuyên biệt | `HIS_INFUSION_GET_SDO_WAS_IN_DEPARTMENT` |
| HisInfusion | `/api/HisInfusion/Create` | ghi | Tạo | `HIS_INFUSION_CREATE` |
| HisInfusion | `api/HisInfusion/Delete` | ghi | Xóa | `HIS_INFUSION_DELETE` |
| HisInfusion | `api/HisInfusion/Finish` | ghi | Khác [Suy luận] | `HIS_INFUSION_FINISH` |
| HisInfusion | `/api/HisInfusion/Unfinish` | ghi | Khác [Suy luận] | `HIS_INFUSION_UNFINISH` |
| HisInfusionDetail | `api/HisInfusionDetail/GetView` | đọc | Đọc view | `HIS_INFUSION_DETAIL_GETVIEW` |
| HisInfusionStt | `api/HisInfusionStt/Get` | đọc | Đọc | `HIS_INFUSION_STT_GET` |
| HisInfusionSum | `api/HisInfusionSum/GetView` | đọc | Đọc view | `HIS_INFUSION_SUM_GETVIEW` |
| HisInfusionSum | `api/HisInfusionSum/Create` | ghi | Tạo | `HIS_INFUSION_SUM_CREATE` |
| HisInfusionSum | `api/HisInfusionSum/Update` | ghi | Sửa | `HIS_INFUSION_SUM_UPDATE` |
| HisInfusionSum | `/api/HisInfusionSum/Delete` | ghi | Xóa | `HIS_INFUSION_SUM_DELETE` |
| HisInitImpMest | `api/HisInitImpMest/Get` | đọc | Đọc | `HIS_INIT_IMP_MEST_GET` |
| HisInitImpMest | `api/HisInitImpMest/Create` | ghi | Tạo | `HIS_INIT_IMP_MEST_CREATE` |
| HisInitImpMest | `api/HisInitImpMest/Update` | ghi | Sửa | `HIS_INIT_IMP_MEST_UPDATE` |
| HisInveImpMest | `api/HisInveImpMest/Get` | đọc | Đọc | `HIS_INVE_IMP_MEST_GET` |
| HisInveImpMest | `api/HisInveImpMest/Create` | ghi | Tạo | `HIS_INVE_IMP_MEST_CREATE` |
| HisInveImpMest | `api/HisInveImpMest/Update` | ghi | Sửa | `HIS_INVE_IMP_MEST_UPDATE` |
| HisInvoice | `api/HisInvoice/GetView` | đọc | Đọc view | `HIS_INVOICE_GET__VIEW` |
| HisInvoice | `api/HisInvoice/Create` | ghi | Tạo | `HIS_INVOICE__CREATE` |
| HisInvoiceBook | `api/HisInvoiceBook/GetView` | đọc | Đọc view | `HIS_INVOICE_BOOK_GET__VIEW` |
| HisInvoiceBook | `api/HisInvoiceBook/Create` | ghi | Tạo | `HIS_INVOICE_BOOK_CREATE` |
| HisInvoiceBook | `api/HisInvoiceBook/Delete` | ghi | Xóa | `HIS_INVOICE_BOOK_DELETE` |
| HisInvoiceDetail | `api/HisInvoiceDetail/Get` | đọc | Đọc | `HIS_INVOICE_DETAIL` |
| HisInvoicePrint | `api/HisInvoicePrint/Create` | ghi | Tạo | `HIS_INVOICE_PRINT_CREATE` |
| HisKskContract | `api/HisKskContract/Get` | đọc | Đọc | `HIS_KSK_CONTRACT_GET` |
| HisManuExpMest | `/api/HisManuExpMest/Create` | ghi | Tạo | `HIS_MANU_EXP_MEST_CREATE` |
| HisManufacturer | `api/HisManufacturer/Get` | đọc | Đọc | `HIS_MANUFACTURER_GET` |
| HisManufacturer | `api/HisManufacturer/Create` | ghi | Tạo | `HIS_MANUFACTURER_CREATE` |
| HisManuImpMest | `api/HisManuImpMest/Get` | đọc | Đọc | `HIS_MANU_IMP_MEST_GET` |
| HisManuImpMest | `api/HisManuImpMest/GetView` | đọc | Đọc view | `HIS_MANU_IMP_MEST_GETVIEW` |
| HisManuImpMest | `api/HisManuImpMest/Create` | ghi | Tạo | `HIS_MANU_IMP_MEST_CREATE` |
| HisManuImpMest | `api/HisManuImpMest/Update` | ghi | Sửa | `HIS_MANU_IMP_MEST_UPDATE` |
| HisManuImpMest | `api/HisManuImpMest/UpdateInfo` | ghi | Sửa | `HIS_MANU_IMP_MEST_UPDATE_INFO` |
| HisMaterial | `/api/HisMaterial/GetView` | đọc | Đọc view | `HIS_MATERIAL_GETVIEW` |
| HisMaterial | `api/HisMaterial/GetView1` | đọc | Đọc view | `HIS_MATERIAL_1_GETVIEW` |
| HisMaterial | `/api/HisMaterial/GetInStockMaterialWithTypeTree` | đọc | Đọc chuyên biệt | `HIS_MATERIAL_GETVIEW_IN_STOCK_MATERIAL_TYPE_TREE` |
| HisMaterial | `/api/HisMaterial/GetInStockMaterialWithTypeTreeOrderByExpiredDate` | đọc | Đọc chuyên biệt | `HIS_MATERIAL_GETVIEW_IN_STOCK_MATERIAL_TYPE_TREE_EXPRIRED_DATE` |
| HisMaterial | `api/HisMaterial/Update` | ghi | Sửa | `HIS_MATERIAL_UPDATE` |
| HisMaterial | `api/HisMaterial/Lock` | ghi | Khóa | `HIS_MATERIAL_LOCK` |
| HisMaterial | `api/HisMaterial/UnLock` | ghi | Mở khóa | `HIS_MATERIAL_UNLOCK` |
| HisMaterialType | `api/HisMaterialType/Get` | đọc | Đọc | `HIS_MATERIAL_TYPE_GET` |
| HisMaterialType | `api/HisMaterialType/GetView` | đọc | Đọc view | `HIS_MATERIAL_TYPE_GETVIEW` |
| HisMaterialType | `api/HisMaterialType/GetInStockMaterialType` | đọc | Đọc chuyên biệt | `HIS_MATERIAL_TYPE_GET_IN_STOCK` |
| HisMaterialType | ` api/HisMaterialType/GetInStockMaterialType` | đọc | Đọc chuyên biệt | `HIS_METERIAL_TYPE_GET_IN_STOCK_MATERIAL_TYPE` |
| HisMedicine | `/api/HisMedicine/GetView` | đọc | Đọc view | `HIS_MEDICINE_GETVIEW` |
| HisMedicine | `api/HisMedicine/GetView1` | đọc | Đọc view | `HIS_MEDICINE_1_GETVIEW` |
| HisMedicine | `/api/HisMedicine/GetInStockMedicineWithTypeTree` | đọc | Đọc chuyên biệt | `HIS_MEDICINE_GETVIEW_IN_STOCK_MEDICINE_TYPE_TREE` |
| HisMedicine | `/api/HisMedicine/GetInStockMedicineWithTypeTreeOrderByExpiredDate` | đọc | Đọc chuyên biệt | `HIS_MEDICINE_GETVIEW_IN_STOCK_MEDICINE_TYPE_TREE_BY_EXPIRED_DATE` |
| HisMedicine | `api/HisMedicine/Update` | ghi | Sửa | `HIS_MEDICINE_UPDATE` |
| HisMedicine | `api/HisMedicine/Lock` | ghi | Khóa | `HIS_MEDICINE_LOCK` |
| HisMedicine | `api/HisMedicine/UnLock` | ghi | Mở khóa | `HIS_MEDICINE_UNLOCK` |
| HisMedicineGroup | `api/HisMedicineGroup/Get` | đọc | Đọc | `HIS_MEDICINE_GROUP_GET` |
| HisMedicineLine | `/api/HisMedicineLine/Get` | đọc | Đọc | `HIS_MEDICINE_LINE_GET` |
| HisMedicineLine | `/api/HisMedicineLine/Create` | ghi | Tạo | `HIS_MEDICINE_LINE_CREATE` |
| HisMedicinePaty | `/api/HisMedicinePaty/Get` | đọc | Đọc | `HIS_MEDICINE_PATY_GET` |
| HisMedicineType | `api/HisMedicineType/Get` | đọc | Đọc | `HIS_MEDICINE_TYPE_GET` |
| HisMedicineType | `api/HisMedicineType/GetView` | đọc | Đọc view | `HIS_MEDICINE_TYPE_GETVIEW` |
| HisMedicineType | `api/HisMedicineType/GetView` | đọc | Đọc view | `HIS_METERIAL_TYPE_GET` |
| HisMedicineType | `api/HisMedicineType/GetInStockMedicineType` | đọc | Đọc chuyên biệt | `HIS_MEDICINE_TYPE_GETINSTOCKMEDICINETYPE` |
| HisMedicineType | `api/HisMedicineType/GetInStockMedicineType` | đọc | Đọc chuyên biệt | `HIS_MEDICINE_TYPE_IN_STOCK` |
| HisMedicineType | `api/HisMedicineType/Create` | ghi | Tạo | `HIS_MEDICINE_TYPE_CREATE` |
| HisMedicineType | `api/HisMedicineType/Update` | ghi | Sửa | `HIS_MEDICINE_TYPE_UPDATE` |
| HisMedicineType | `api/HisMedicineType/Delete` | ghi | Xóa | `HIS_MEDICINE_TYPE_DELETE` |
| HisMedicineType | `api/HisMedicineType/ChangeLock` | ghi | Đổi khóa | `HIS_MEDICINE_TYPE_CHANGE_LOCK` |
| HisMedicineTypeAcin | `api/HisMedicineTypeAcin/Get` | đọc | Đọc | `HIS_MEDICINE_TYPE_ACIN_GET` |
| HisMedicineTypeAcin | `api/HisMedicineTypeAcin/GetView` | đọc | Đọc view | `HIS_MEDICINE_TYPE_ACIN_GETVIEW` |
| HisMedicineTypeTut | `/api/HisMedicineTypeTut/Get` | đọc | Đọc | `HIS_MEDICINE_TYPE_TUT_GET` |
| HisMedicineUseForm | `api/HisMedicineUseForm/Get` | đọc | Đọc | `HIS_MEDICINE_USE_FORM_GET` |
| HisMedicineUseForm | `api/HisMedicineUseForm/Create` | ghi | Tạo | `HIS_MEDICINE_USE_FORM_CREATE` |
| HisMediOrg | `api/HisMediOrg/Get` | đọc | Đọc | `HIS_MEDI_ORG_GET` |
| HisMediReact | `api/HisMediReact/Get` | đọc | Đọc | `HIS_MEDI_REACT_GET` |
| HisMediReact | `api/HisMediReact/GetView` | đọc | Đọc view | `HIS_MEDI_REACT_GETVIEW` |
| HisMediReact | `api/HisMediReact/GetCommonInfo` | đọc | Đọc chuyên biệt | `HIS_MEDI_REACT_GETCOMMON_INFO` |
| HisMediReact | `api/HisMediReact/GetFeeView` | đọc | Đọc chuyên biệt | `HIS_MEDI_REACT_GETFEEVIEW` |
| HisMediReact | `api/HisMediReact/GetSdoWasInDepartment` | đọc | Đọc chuyên biệt | `HIS_MEDI_REACT_GET_SDO_WAS_IN_DEPARTMENT` |
| HisMediReact | `api/HisMediReact/Create` | ghi | Tạo | `HIS_MEDI_REACT_CREATE` |
| HisMediReact | `api/HisMediReact/Delete` | ghi | Xóa | `HIS_MEDI_REACT_DELETE` |
| HisMediReact | `api/HisMediReact/Check` | ghi | Khác [Suy luận] | `HIS_MEDI_REACT_CHECK` |
| HisMediReact | `api/HisMediReact/Execute` | ghi | Khác [Suy luận] | `HIS_MEDI_REACT_EXECUTE` |
| HisMediReact | `api/HisMediReact/Finish` | ghi | Khác [Suy luận] | `HIS_MEDI_REACT_FINISH` |
| HisMediReact | `api/HisMediReact/UnCheck` | ghi | Khác [Suy luận] | `HIS_MEDI_REACT_UN_CHECK` |
| HisMediReact | `api/HisMediReact/UnExecute` | ghi | Khác [Suy luận] | `HIS_MEDI_REACT_UN_EXECUTE` |
| HisMediReact | `/api/HisMediReact/Unfinish` | ghi | Khác [Suy luận] | `HIS_MEDI_REACT_UNFINISH` |
| HisMediReactDetail | `api/HisMediReactDetail/GetView` | đọc | Đọc view | `HIS_MEDI_REACT_DETAIL_GETVIEW` |
| HisMediReactStt | `api/HisMediReactStt/Get` | đọc | Đọc | `HIS_MEDI_REACT_STT_GET` |
| HisMediReactType | `api/HisMediReactType/Get` | đọc | Đọc | `HIS_MEDI_REACT_TYPE_GET` |
| HisMediRecord | `api/HisMediRecord/GetView` | đọc | Đọc view | `HIS_MEDI_RECORD_GETVIEW` |
| HisMediRecord | `/api/HisMediRecord/Create` | ghi | Tạo | `HIS_TREATMENT_LOG_CREATE_MEDI_RECORD` |
| HisMediRecord | `/api/HisMediRecord/Update` | ghi | Sửa | `HIS_TREATMENT_LOG_UPDATE_MEDI_RECORD` |
| HisMediRecord | `api/HisMediRecord/UpdateDataStoreId` | ghi | Sửa | `HIS_MEDI_RECORD_UPDATE_DATA_STORE_ID` |
| HisMediRecord | `api/HisMediRecord/UpdateListDataStoreId` | ghi | Sửa | `HIS_MEDI_RECORD_UPDATE_LIST_DATA_STORE_ID` |
| HisMediRecord | `/api/HisMediRecord/Delete` | ghi | Xóa | `HIS_TREATMENT_LOG_DELETE_MEDI_RECORD` |
| HisMediStock | `api/HisMediStock/Get` | đọc | Đọc | `HIS_MEDI_STOCK_GET` |
| HisMediStock | `api/HisMediStock/GetView` | đọc | Đọc view | `HIS_MEDI_STOCK_GETVIEW` |
| HisMediStock | `api/HisMediStock/GetDHisMediStock1` | đọc | Đọc chuyên biệt | `HIS_MEDISTOCKDISDO_GET1` |
| HisMediStock | `api/HisMediStock/GetInStockSdo` | đọc | Đọc chuyên biệt | `HIS_MEDISTOCKDISDO_GET` |
| HisMediStockMaty | `/api/HisMediStockMaty/Get` | đọc | Đọc | `HIS_MEDI_STOCK_MATY_GET` |
| HisMediStockMaty | `/api/HisMediStockMaty/GetView` | đọc | Đọc view | `HIS_MEDI_STOCK_MATY_GETVIEW` |
| HisMediStockMety | `/api/HisMediStockMety/Get` | đọc | Đọc | `HIS_MEDI_STOCK_METY_GET` |
| HisMediStockMety | `/api/HisMediStockMety/GetView` | đọc | Đọc view | `HIS_MEDI_STOCK_METY_GETVIEW` |
| HisMediStockPeriod | `api/HisMediStockPeriod/GetView` | đọc | Đọc view | `HIS_MEDI_STOCK_PERIOD_GETVIEW` |
| HisMediStockPeriod | `/api/HisMediStockPeriod/Create` | ghi | Tạo | `HIS_MEST_STOCK_PERIOD_CREATE` |
| HisMestMetyDepa | `api/HisMestMetyDepa/Get` | đọc | Đọc | `HIS_MEST_METY_DEPA_GET` |
| HisMestMetyDepa | `api/HisMestMetyDepa/GetView` | đọc | Đọc view | `HIS_MEST_METY_DEPA_GETVIEW` |
| HisMestPatientType | `api/HisMestPatientType/Get` | đọc | Đọc | `HIS_MEST_PATIENT_TYPE_GET` |
| HisMestPeriodMaty | `/api/HisMestPeriodMaty/GetView` | đọc | Đọc view | `HIS_MEST_PERIOD_MATY_GETVIEW` |
| HisMestPeriodMety | `/api/HisMestPeriodMety/GetView` | đọc | Đọc view | `HIS_MEST_PERIOD_METY_GETVIEW` |
| HisMestRoom | `api/HisMestRoom/GetView` | đọc | Đọc view | `HIS_MEST_ROOM_GETVIEW` |
| HisMilitaryRank | `api/HisMilitaryRank/Get` | đọc | Đọc | `HIS_MILITARY_RANK_GET` |
| HisMisuServiceType | `api/HisMisuServiceType/Get` | đọc | Đọc | `HIS_MISU_SERVICE_TYPE_GET` |
| HisMisuServiceType | `api/HisMisuServiceType/GetView` | đọc | Đọc view | `HIS_MISU_SERVICE_TYPE_GETVIEW` |
| HisMobaImpMest | `api/HisMobaImpMest/GetView` | đọc | Đọc view | `HIS_MOBA_GETVIEW` |
| HisMoBaImpMest | `api/HisMoBaImpMest/GetView` | đọc | Đọc view | `HIS_MOBA_IMP_MEST_GETVIEW` |
| HisMobaImpMest | `api/HisMobaImpMest/Create` | ghi | Tạo | `HIS_MOBA_IMP_MEST_CREATE` |
| HisOtherImpMest | `api/HisOtherImpMest/Get` | đọc | Đọc | `HIS_OTHER_IMP_MEST_GET` |
| HisOtherImpMest | `api/HisOtherImpMest/Create` | ghi | Tạo | `HIS_OTHER_IMP_MEST_CREATE` |
| HisOtherImpMest | `api/HisOtherImpMest/Update` | ghi | Sửa | `HIS_OTHER_IMP_MEST_UPDATE` |
| HisOtherServiceReq | `/api/HisOtherServiceReq/GetView` | đọc | Đọc view | `HIS_OTHER_SERVICE_REQ_GETVIEW` |
| HisOtherServiceType | `api/HisOtherServiceType/Get` | đọc | Đọc | `HIS_OTHER_SERVICE_TYPE_GET` |
| HisOtherServiceType | `api/HisOtherServiceType/GetView` | đọc | Đọc view | `HIS_OTHER_SERVICE_TYPE_GETVIEW` |
| HisOweType | `api/HisOweType/Get` | đọc | Đọc | `HIS_OWE_TYPE_GET` |
| HisPackage | `api/HisPackage/Get` | đọc | Đọc | `HIS_PACKAGE_GET` |
| HisPackingType | `api/HisPackingType/Get` | đọc | Đọc | `HIS_PACKING_TYPE_GET` |
| HisPatient | `api/HisPatient/Get` | đọc | Đọc | `HIS_PATIENT_GET` |
| HisPatient | `api/HisPatient/GetView` | đọc | Đọc view | `HIS_PATIENT_GETVIEW` |
| HisPatient | `/api/HisPatient/Update` | ghi | Sửa | `HIS_PATIENT_UPDAT` |
| HisPatient | `api/HisPatient/Update` | ghi | Sửa | `HIS_PATIENT_UPDATE` |
| HisPatient | `api/HisPatient/RegisterProfile` | ghi | Khác [Suy luận] | `HIS_PATIENT_REGISTER_PROFILE` |
| HisPatientType | `api/HisPatientType/Get` | đọc | Đọc | `HIS_PATIENT_TYPE_GET` |
| HisPatientTypeAllow | `api/HisPatientTypeAllow/Get` | đọc | Đọc | `HIS_PATIENT_TYPE_ALLOW_GET` |
| HisPatientTypeAllow | `api/HisPatientTypeAllow/GetView` | đọc | Đọc view | `HIS_PATIENT_TYPE_ALLOW_GETVIEW` |
| HisPatientTypeAlter | `/api/HisPatientTypeAlter/Get` | đọc | Đọc | `HIS_PATIENT_TYPE_ALTER_GET` |
| HisPatientTypeAlter | `/api/HisPatientTypeAlter/GetView` | đọc | Đọc view | `HIS_PATIENT_TYPE_ALTER_GET_VIEW` |
| HisPatientTypeAlter | `api/HisPatientTypeAlter/GetView` | đọc | Đọc view | `HIS_PATIENT_TYPE_ALTER__GETVIEW` |
| HisPatientTypeAlter | `/api/HisPatientTypeAlter/GetApplied` | đọc | Đọc chuyên biệt | `HIS_PATIENT_TYPE_ALTER_GET_APPLIED` |
| HisPatientTypeAlter | `/api/HisPatientTypeAlter/GetLastByTreatmentId` | đọc | Đọc chuyên biệt | `HIS_PATIENT_TYPE_ALTER_GET_LAST_BY_TREATMENTID` |
| HisPatientTypeAlter | `api/HisPatientTypeAlter/Create` | ghi | Tạo | `HIS_PATIENT_TYPE_ALTER_CREATE` |
| HisPatientTypeAlter | `api/HisPatientTypeAlter/Update` | ghi | Sửa | `HIS_PATIENT_TYPE_ALTER_AND_TRAN_PATI_UPDATE` |
| HisPatientTypeAlter | `api/HisPatientTypeAlter/Update` | ghi | Sửa | `HIS_PATIENT_TYPE_ALTER_UPDATE` |
| HisPatientTypeAlter | `/api/HisPatientTypeAlter/Delete` | ghi | Xóa | `HIS_TREATMENT_LOG_DELETE_PATIENT_TYPE_ALTER` |
| HisPatyAlterBhyt | `api/HisPatyAlterBhyt/GetViewByHeinCardNumber` | đọc | Đọc chuyên biệt | `HIS_PATY_ALTER_BHYT_GETVIEW_BY_HEIN_CARD_NUMBER` |
| HisPatyAlterBhyt | `/api/HisPatyAlterBhyt/GetViewDistinct` | đọc | Đọc chuyên biệt | `HIS_PATY_ALTER_BHYT_GETVIEW_DISTINCT` |
| HisPayForm | `api/HisPayForm/Get` | đọc | Đọc | `HIS_PAY_FORM_GET` |
| HisPrescription | `api/HisPrescription/GetView` | đọc | Đọc view | `HIS_PRESCRIPTION_GETVIEW` |
| HisPrescription | `api/HisPrescription/GetView1` | đọc | Đọc view | `HIS_PRESCRIPTION_1_GETVIEW` |
| HisPrescription | `api/HisPrescription/GetView5` | đọc | Đọc view | `HIS_PRESCRIPTION_GETVIEW_5` |
| HisPrescription | `/api/HisPrescription/Create` | ghi | Tạo | `HIS_PRESCRIPTION_CREATE` |
| HisPrescription | `/api/HisPrescription/CreateList` | ghi | Tạo | `HIS_PRESCRIPTION_CREATELIST` |
| HisPricePolicy | `api/HisPricePolicy/Get` | đọc | Đọc | `HIS_PRICE_POLICY_GET` |
| HisPtttCatastrophe | `api/HisPtttCatastrophe/Get` | đọc | Đọc | `HIS_PTTT_CATASTROPHE_GET` |
| HisPtttCondition | `api/HisPtttCondition/Get` | đọc | Đọc | `HIS_PTTT_CONDITION_GET` |
| HisPtttGroup | `/api/HisPtttGroup/Get` | đọc | Đọc | `HIS_PTTT_GROUP_GET` |
| HisPtttMethod | `api/HisPtttMethod/Get` | đọc | Đọc | `HIS_PTTT_METHOD_GET` |
| HisRegisterGate | `/api/HisRegisterGate/Get` | đọc | Đọc | `HIS_REGISTER_GATE_GET` |
| HisRegisterReq | `/api/HisRegisterReq/Create` | ghi | Tạo | `HIS_REGISTER_REQ_CREATE` |
| HisRehaServiceReq | `/api/HisRehaServiceReq/Get` | đọc | Đọc | `HIS_REHA_SERVICE_REQ_GET` |
| HisRehaServiceReq | `api/HisRehaServiceReq/GetView` | đọc | Đọc view | `HIS_REHA_SERVICE_REQ_GETVIEW` |
| HisRehaServiceReq | `/api/HisRehaServiceReq/Update` | ghi | Sửa | `HIS_REHA_SERVICE_REQ_UPDATE` |
| HisRehaServiceType | `api/HisRehaServiceType/Get` | đọc | Đọc | `HIS_REHA_SERVICE_TYPE_GET` |
| HisRehaServiceType | `api/HisRehaServiceType/GetView` | đọc | Đọc view | `HIS_REHA_SERVICE_TYPE_GETVIEW` |
| HisRehaSum | `api/HisRehaSum/GetView` | đọc | Đọc view | `HIS_REHA_SUM_GETVIEW` |
| HisRehaSum | `api/HisRehaSum/Create` | ghi | Tạo | `HIS_REHA_SUM_CREATE` |
| HisRehaSum | `api/HisRehaSum/Update` | ghi | Sửa | `HIS_REHA_SUM_UPDATE` |
| HisRehaSum | `/api/HisRehaSum/Delete` | ghi | Xóa | `HIS_REHA_SUM_DELETE` |
| HisRehaTrain | `api/HisRehaTrain/GetView` | đọc | Đọc view | `HIS_REHA_TRAIN_GETVIEW` |
| HisRehaTrain | `api/HisRehaTrain/GetViewByRehaSumId` | đọc | Đọc chuyên biệt | `HIS_REHA_TRAIN_GET_BY_REHA_SUM_ID` |
| HisRehaTrain | `api/HisRehaTrain/GetViewByServiceReqId` | đọc | Đọc chuyên biệt | `HIS_REHA_TRAIN_GET_BY_SERVICE_REQ_ID` |
| HisRehaTrain | `api/HisRehaTrain/CreateList` | ghi | Tạo | `HIS_REHA_TRAIN__CREATE` |
| HisRehaTrain | `api/HisRehaTrain/Delete` | ghi | Xóa | `HIS_REHA_TRAIN__DELETE` |
| HisRehaTrainType | `api/HisRehaTrainType/Get` | đọc | Đọc | `HIS_REHA_TRAIN_TYPE_GET` |
| HisRehaTrainType | `api/HisRehaTrainType/GetView` | đọc | Đọc view | `HIS_REHA_TRAIN_TYPE_GETVIEW` |
| HisRestRetrType | `api/HisRestRetrType/GetView` | đọc | Đọc view | `HIS_REST_RETR_TYPE_GETVIEW` |
| HisRoom | `api/HisRoom/GetView` | đọc | Đọc view | `HIS_ROOM_GETVIEW` |
| HisRoom | `api/HisRoom/GetCounterView` | đọc | Đọc chuyên biệt | `HIS_ROOM_GETVIEW_COUNTER` |
| HisRoomType | `api/HisRoomType/Get` | đọc | Đọc | `HIS_ROOM_TYPE_GET` |
| HisRoomTypeModule | `api/HisRoomTypeModule/Get` | đọc | Đọc | `HIS_ROOM_TYPE_MODULE__GET` |
| HisSaleExpMest | `api/HisSaleExpMest/GetView` | đọc | Đọc view | `HIS_SALE_EXP_MEST_GETVIEW` |
| HisSaleExpMest | `api/HisSaleExpMest/Create` | ghi | Tạo | `HIS_SALE_EXP_MEST_CREATE` |
| HisSaleExpMest | `api/HisSaleExpMest/Update` | ghi | Sửa | `HIS_SALE_EXP_MEST_UPDATE` |
| HisSereServ | `/api/HisSereServ/Get` | đọc | Đọc | `HIS_SERE_SERV_GET` |
| HisSereServ | `api/HisSereServ/GetView` | đọc | Đọc view | `HIS_SERE_SERV_GETVIEW` |
| HisSereServ | `api/HisSereServ/GetView2` | đọc | Đọc view | `HIS_SERE_SERV_GETVIEW2` |
| HisSereServ | `api/HisSereServ/GetView2` | đọc | Đọc view | `HIS_SERE_SERV_GETVIEW_2` |
| HisSereServ | `api/HisSereServ/GetView4` | đọc | Đọc view | `HIS_SERE_SERV_GETVIEW_4` |
| HisSereServ | `api/HisSereServ/GetView6` | đọc | Đọc view | `HIS_SERE_SERV_GETVIEW_6` |
| HisSereServ | `api/HisSereServ/GetView7` | đọc | Đọc view | `HIS_SERE_SERV_GETVIEW_7` |
| HisSereServ | `/api/HisSereServ/UpdateDiscount` | ghi | Sửa | `HIS_SERE_SERV_UPDATEDISCOUNT` |
| HisSereServ | `/api/HisSereServ/UpdatePatientTypeInfo` | ghi | Sửa | `HIS_SERE_SERV_UPDATE` |
| HisSereServ | `/api/HisSereServ/UpdatePatientTypeInfoList` | ghi | Sửa | `HIS_SERE_SERV_UPDATE_PATENT_TYPE_INFO_LIST` |
| HisSereServ | `/api/HisSereServ/UpdateWithFile` | ghi | Sửa | `HIS_SERE_SERV_UPDATE_WITH_FILE` |
| HisSereServFile | `/api/HisSereServFile/Get` | đọc | Đọc | `HIS_SERE_SERV_FILE_GET` |
| HisSereServHein | `/api/HisSereServHein/GetView` | đọc | Đọc view | `HIS_SERE_SERV_HEIN_GETVIEW` |
| HisSereServPttt | `api/HisSereServPttt/GetView` | đọc | Đọc view | `HIS_SERE_SERV_PTTT_GETVIEW` |
| HisSereServReha | `api/HisSereServReha/GetView` | đọc | Đọc view | `HIS_SERE_SERV_REHA_GETVIEW` |
| HisSereServReha | `api/HisSereServReha/Create` | ghi | Tạo | `HIS_SERE_SERV_REHA__CREATE` |
| HisSereServReha | `HisSereServReha/CreateSingle` | ghi | Tạo | `HIS_SERE_SERV_REHA_CREATE_SINGLE` |
| HisSereServTein | `/api/HisSereServTein/GetView` | đọc | Đọc view | `HIS_SERE_SERV_TEIN_GET` |
| HisSereServTemp | `api/HisSereServTemp/Get` | đọc | Đọc | `HIS_SERE_SERV_TEMP_GET` |
| HisSereServTemp | `api/HisSereServTemp/Create` | ghi | Tạo | `HIS_SERE_SERV_TEMP_CREATE` |
| HisSereServTemp | `api/HisSereServTemp/Update` | ghi | Sửa | `HIS_SERE_SERV_TEMP_UPDATE` |
| HisSereServTemp | `api/HisSereServTemp/Delete` | ghi | Xóa | `HIS_SERE_SERV_TEMP_DELETE` |
| HisSereServViex | `/api/HisSereServViex/Get` | đọc | Đọc | `HIS_SERE_SERV_VIEX_GET` |
| HisSereServViex | `/api/HisSereServViex/GetView` | đọc | Đọc view | `HIS_SERE_SERV_VIEX_GETVIEW` |
| HisSereServViex | `/api/HisSereServViex/Create` | ghi | Tạo | `HIS_SERE_SERV_VIEX_CREATE` |
| HisSereServViex | `/api/HisSereServViex/Update` | ghi | Sửa | `HIS_SERE_SERV_VIEX_UPDATE` |
| HisService | `api/HisService/Get` | đọc | Đọc | `HIS_SERVICE_GET` |
| HisService | `api/HisService/GetView` | đọc | Đọc view | `HIS_SERVICE_GETVIEW` |
| HisServiceFollow | `api/HisServiceFollow/Get` | đọc | Đọc | `HIS_SERVICE_FOLLOW_GET` |
| HisServiceFollow | `api/HisServiceFollow/GetView` | đọc | Đọc view | `HIS_SERVICE_FOLLOW_GETVIEW` |
| HisServiceGroup | `api/HisServiceGroup/Get` | đọc | Đọc | `HIS_SERVICE_GROUP_GET` |
| HisServicePackage | `/api/HisServicePackage/GetView` | đọc | Đọc view | `HIS_SERVICE_PACKAGE_GETVIEW` |
| HisServicePaty | `api/HisServicePaty/GetView` | đọc | Đọc view | `HIS_SERVICE_PATY_GETVIEW` |
| HisServicePaty | `api/HisServicePaty/GetAppliedView` | đọc | Đọc chuyên biệt | `HIS_SERVICE_PATY_GET_APPLIED_VIEW` |
| HisServicePatyPrPo | `/api/HisServicePatyPrPo/GetView` | đọc | Đọc view | `HIS_SERVICE_PATY_PRPO__GETVIEW` |
| HisServiceReport | `api/HisServiceReport/Get` | đọc | Đọc | `HIS_SERVICE_REPORT_GET` |
| HisServiceReq | `api/HisServiceReq/Get` | đọc | Đọc | `HIS_SERVICE_REQ_GET` |
| HisServiceReq | `/api/HisServiceReq/Get` | đọc | Đọc | `HIS_SERVICE_REQ_GET_` |
| HisServiceReq | `api/HisServiceReq/GetView` | đọc | Đọc view | `HIS_SERVICE_REQ_GETVIEW` |
| HisServiceReq | `api/HisServiceReq/GetView1` | đọc | Đọc view | `HIS_SERVICE_REQ_GETVIEW_1` |
| HisServiceReq | `api/HisServiceReq/GetView2` | đọc | Đọc view | `HIS_SERVICE_REQ_GETVIEW_2` |
| HisServiceReq | `api/HisServiceReq/GetDHisServiceReq2` | đọc | Đọc chuyên biệt | `HIS_SERVICE_REQ_GET_D_HIS_SERVICE_REQ_2` |
| HisServiceReq | `api/HisServiceReq/GetGroupByDate` | đọc | Đọc chuyên biệt | `HIS_SERVICE_REQ_GET_GROUP_BY_DATE` |
| HisServiceReq | `api/HisServiceReq/GetViewUsingOrder` | đọc | Đọc chuyên biệt | `HIS_SERVICE_REQ_GETVIEWUSINGORDER` |
| HisServiceReq | `api/HisServiceReq/GetViewWithHospitalFeeInfo` | đọc | Đọc chuyên biệt | `HIS_SERVICE_REQ_GET_VIEW_WITH_HOSPITAL_FEE_INFO` |
| HisServiceReq | `api/HisServiceReq/CreateList` | ghi | Tạo | `HIS_SERVICE_REQ_CREATE_COMBO` |
| HisServiceReq | `/api/HisServiceReq/UpdateJsonPrintId` | ghi | Sửa | `HIS_SERVICE_REQ_UPDATE_JSON` |
| HisServiceReq | `/api/HisServiceReq/UpdateSereServ` | ghi | Sửa | `HIS_SERVICE_REQ_UPDATE` |
| HisServiceReq | `/api/HisServiceReq/Delete` | ghi | Xóa | `HIS_SERVICE_REQ_DELETE` |
| HisServiceReq | `/api/HisServiceReq/BloodPresCreate` | ghi | Khác [Suy luận] | `HIS_SERVICE_REQ__BLOODPRESCREATE` |
| HisServiceReq | `api/HisServiceReq/Call` | ghi | Khác [Suy luận] | `HIS_SERVICE_REQ_CALL` |
| HisServiceReq | `/api/HisServiceReq/ChangeRoom` | ghi | Khác [Suy luận] | `HIS_SERVICE_REQ_CHANGEROOM` |
| HisServiceReq | `/api/HisServiceReq/ChangeRoomList` | ghi | Khác [Suy luận] | `HIS_SERVICE_REQ_CHANGEROOMLIST` |
| HisServiceReq | `api/HisServiceReq/ExamRegister` | ghi | Khác [Suy luận] | `HIS_SERVICE_REQ_EXAMREGISTER` |
| HisServiceReq | `/api/HisServiceReq/Finish` | ghi | Khác [Suy luận] | `HIS_SERVICE_REQ_FINISH` |
| HisServiceReq | `api/HisServiceReq/Start` | ghi | Khác [Suy luận] | `HIS_SERVICE_REQ_START` |
| HisServiceReq | `/api/HisServiceReq/Unfinish` | ghi | Khác [Suy luận] | `HIS_SERVICE_REQ_UNFINISH` |
| HisServiceReq | `api/HisServiceReq/UnStart` | ghi | Khác [Suy luận] | `HIS_SERVICE_REQ_UNSTART` |
| HisServiceReqStt | `api/HisServiceReqStt/Get` | đọc | Đọc | `HIS_SERVICE_REQ_STT_GET` |
| HisServiceReqType | `api/HisServiceReqType/Get` | đọc | Đọc | `HIS_SERVICE_REQ_TYPE_GET` |
| HisServiceRoom | `api/HisServiceRoom/GetView` | đọc | Đọc view | `HIS_SERVICE_ROOM_GETVIEW` |
| HisServiceType | `api/HisServiceType/Get` | đọc | Đọc | `HIS_SERVICE_TYPE_GET` |
| HisServiceUnit | `api/HisServiceUnit/Get` | đọc | Đọc | `HIS_SERVICE_UNIT_GET` |
| HisServiceUnit | `api/HisServiceUnit/Get` | đọc | Đọc | `HIS_SERVICE_UNIT_GET_RAW` |
| HisServSegr | `api/HisServSegr/Get` | đọc | Đọc | `HIS_SERV_SEGR_GET` |
| HisServSegr | `api/HisServSegr/GetView` | đọc | Đọc view | `HIS_SERV_SEGR_GETVIEW` |
| HisSpecialistExam | `api/HisSpecialistExam/Create` | ghi | Tạo | `HIS_SPECIALIST_EXAM_CREATE` |
| HisSuimServiceReq | `/api/HisSuimServiceReq/GetView` | đọc | Đọc view | `HIS_SUMI_SERVICE_REQ_GETVIEW` |
| HisSuimServiceType | `api/HisSuimServiceType/Get` | đọc | Đọc | `HIS_SUIM_SERVICE_TYPE_GET` |
| HisSuimServiceType | `api/HisSuimServiceType/GetView` | đọc | Đọc view | `HIS_SUIM_SERVICE_TYPE_GETVIEW` |
| HisSupplier | `api/HisSupplier/Get` | đọc | Đọc | `HIS_SUPPLIER_GET` |
| HisSurgServiceReq | `/api/HisSurgServiceReq/Update` | ghi | Sửa | `HIS_SURG_SERVICE_REQ_UPDATE` |
| HisSurgServiceType | `api/HisSurgServiceType/Get` | đọc | Đọc | `HIS_SURG_SERVICE_TYPE_GET` |
| HisSurgServiceType | `api/HisSurgServiceType/GetView` | đọc | Đọc view | `HIS_SURG_SERVICE_TYPE_GETVIEW` |
| HisTestIndex | `/api/HisTestIndex/GetView` | đọc | Đọc view | `HIS_TEST_INDEX_GET` |
| HisTestIndexRange | `/api/HisTestIndexRange/GetView` | đọc | Đọc view | `HIS_TEST_INDEX_RANGE_GET` |
| HisTestIndexRange | `api/HisTestIndexRange/GetView` | đọc | Đọc view | `HIS_TEST_INDEX_RANGE_GETVIEW` |
| HisTestServiceReq | `/api/HisTestServiceReq/GetView` | đọc | Đọc view | `HIS_TEST_SERVICE_REQ_GET` |
| HisTestServiceReq | `/api/HisTestServiceReq/UpdateResult` | ghi | Sửa | `HIS_TEST_SERVICE_REQ_UPDATE` |
| HisTestServiceReq | `/api/HisTestServiceReq/ResendOrderToRoche` | ghi | Khác [Suy luận] | `HIS_TEST_SERVICE_REQ_RESEND` |
| HisTestServiceType | `api/HisTestServiceType/Get` | đọc | Đọc | `HIS_TEST_SERVICE_TYPE_GET` |
| HisTestServiceType | `api/HisTestServiceType/GetView` | đọc | Đọc view | `HIS_TEST_SERVICE_TYPE_GETVIEW` |
| HisTextLib | `api/HisTextLib/Get` | đọc | Đọc | `HIS_TEXT_LIB_GET` |
| HisTracking | `api/HisTracking/Get` | đọc | Đọc | `HIS_TRACKING_GET` |
| HisTracking | `api/HisTracking/GetView` | đọc | Đọc view | `HIS_TRACKING_GETVIEW` |
| HisTracking | `api/HisTracking/Create` | ghi | Tạo | `HIS_TRACKING_CREATE` |
| HisTracking | `api/HisTracking/Update` | ghi | Sửa | `HIS_TRACKING_UPDATE` |
| HisTracking | `api/HisTracking/Delete` | ghi | Xóa | `HIS_TRACKING_DELETE` |
| HisTrackingSum | `api/HisTrackingSum/GetView` | đọc | Đọc view | `HIS_TRACKING_SUM_GETVIEW` |
| HisTrackingSum | `api/HisTrackingSum/Create` | ghi | Tạo | `HIS_TRACKING_SUM_CREATE` |
| HisTrackingSum | `api/HisTrackingSum/Update` | ghi | Sửa | `HIS_TRACKING_SUM_UPDATE` |
| HisTrackingSum | `/api/HisTrackingSum/Delete` | ghi | Xóa | `HIS_TRACKING_SUM_DELETE` |
| HisTranPati | `api/HisTranPati/Get` | đọc | Đọc | `HIS_TRAN_PATI_GET` |
| HisTranPati | `api/HisTranPati/GetView` | đọc | Đọc view | `HIS_TRAN_PATI_GETVIEW` |
| HisTranPati | `api/HisTranPati/Create` | ghi | Tạo | `HIS_TRAN_PATI_CREATE` |
| HisTranPati | `api/HisTranPati/Update` | ghi | Sửa | `HIS_TRAN_PATI_UPDATE` |
| HisTranPati | `api/HisTranPati/Delete` | ghi | Xóa | `HIS_TRAN_PATI_DELETE` |
| HisTranPatiForm | `api/HisTranPatiForm/Get` | đọc | Đọc | `HIS_TRAN_PATI_FORM_GET` |
| HisTranPatiReason | `api/HisTranPatiReason/Get` | đọc | Đọc | `HIS_TRAN_PATI_REASON_GET` |
| HisTranPatiTech | `api/HisTranPatiTech/Get` | đọc | Đọc | `HIS_TRAN_PATI_TECH_GET` |
| HisTranPatiType | `api/HisTranPatiType/Get` | đọc | Đọc | `HIS_TRAN_PATI_TYPE_GET` |
| HisTransaction | `api/HisTransaction/GetView` | đọc | Đọc view | `HIS_TRANSACTION_GETVIEW` |
| HisTransaction | `api/HisTransaction/CreateDeposit` | ghi | Tạo | `HIS_DEPOSIT_CREATE` |
| HisTransaction | `api/HisTransaction/CreateRepay` | ghi | Tạo | `HIS_REPAY_CREATE` |
| HisTransaction | `api/HisTransaction/ChangeLock` | ghi | Đổi khóa | `HIS_TRANSACTION_CHANGE_LOCK` |
| HisTransactionType | `api/HisTransactionType/Get` | đọc | Đọc | `HIS_TRANSACTION_TYPE_GET` |
| HisTreatment | `api/HisTreatment/Get` | đọc | Đọc | `HIS_TREATMENT_GET` |
| HisTreatment | `api/HisTreatment/GetView` | đọc | Đọc view | `HIS_TREATMENT_GETVIEW` |
| HisTreatment | `api/HisTreatment/GetView1` | đọc | Đọc view | `HIS_TREATMENT_GETVIEW_1` |
| HisTreatment | `api/HisTreatment/GetView2` | đọc | Đọc view | `HIS_TREATMENT_GETVIEW_2` |
| HisTreatment | `api/HisTreatment/GetView3` | đọc | Đọc view | `HIS_TREATMENT_GETVIEW_3` |
| HisTreatment | `/api/HisTreatment/GetView5` | đọc | Đọc view | `HIS_TREATMENT_GET_VIEW_5` |
| HisTreatment | `api/HisTreatment/GetCommonInfo` | đọc | Đọc chuyên biệt | `HIS_TREATMENT_GETCOMMON_INFO` |
| HisTreatment | `api/HisTreatment/GetCommonInfoWithoutProfile` | đọc | Đọc chuyên biệt | `HIS_TREATMENT_GETCOMMON_INFO_WITHOUT_PROFILE` |
| HisTreatment | `api/HisTreatment/GetFeeView` | đọc | Đọc chuyên biệt | `HIS_TREATMENT_GETFEEVIEW` |
| HisTreatment | `api/HisTreatment/GetProfileInfo` | đọc | Đọc chuyên biệt | `HIS_TREATMENT_GETCOMMON_GET_PROFILE_INFO` |
| HisTreatment | `api/HisTreatment/GetSdoWasInDepartment` | đọc | Đọc chuyên biệt | `HIS_TREATMENT_GET_SDO_WAS_IN_DEPARTMENT` |
| HisTreatment | `api/HisTreatment/GetSummaryView` | đọc | Đọc chuyên biệt | `HIS_TREATMENT_GETSUMMARYVIEW` |
| HisTreatment | `/api/HisTreatment/GetViewByPatientTypeId` | đọc | Đọc chuyên biệt | `HIS_TREATMENT_GETVIEW_PATIENT_TYPE_ID` |
| HisTreatment | `/api/HisTreatment/UpdateJsonPrintId` | ghi | Sửa | `HIS_TREATMENT_UPDATE_JSON` |
| HisTreatment | `api/HisTreatment/UpdatePatient` | ghi | Sửa | `HIS_TREATMENT_UPDATE_PATIENT` |
| HisTreatment | `api/HisTreatment/ChangeLock` | ghi | Đổi khóa | `HIS_TREATMENT_CHANGE_LOCK` |
| HisTreatment | `api/HisTreatment/Finish` | ghi | Khác [Suy luận] | `HIS_TREATMENT_FINISH` |
| HisTreatment | `api/HisTreatment/LockHein` | ghi | Khác [Suy luận] | `HIS_TREATMENT_LOCK_HEIN` |
| HisTreatment | `/api/HisTreatment/Unfinish` | ghi | Khác [Suy luận] | `HIS_TREATMENT_UNFINISH` |
| HisTreatment | `api/HisTreatment/UnlockHein` | ghi | Khác [Suy luận] | `HIS_TREATMENT_UNLOCK_HEIN` |
| HisTreatmentBedRoom | `/api/HisTreatmentBedRoom/GetView` | đọc | Đọc view | `HIS_TREATMENT_BED_ROOM_GETVIEW` |
| HisTreatmentBedRoom | `/api/HisTreatmentBedRoom/GetViewCurrentIn` | đọc | Đọc chuyên biệt | `HIS_TREATMENT_BED_ROOM_GETVIEW_CURRENT_IN` |
| HisTreatmentBedRoom | `/api/HisTreatmentBedRoom/GetViewSdoCurrentInByBedRoomId` | đọc | Đọc chuyên biệt | `HIS_TREATMENT_BED_ROOM_GETVIEW_CURRENT_IN_BY_BED_ROOM_ID` |
| HisTreatmentBedRoom | `api/HisTreatmentBedRoom/Create` | ghi | Tạo | `HIS_TREATMENT_BEDROOM_CREATE` |
| HisTreatmentBedRoom | `api/HisTreatmentBedRoom/CreateSdo` | ghi | Tạo | `HIS_TREATMENT_BEDROOM_CREATE_SDO` |
| HisTreatmentBedRoom | `/api/HisTreatmentBedRoom/Remove` | ghi | Khác [Suy luận] | `HIS_TREATMENT_BEDROOM_REMOVE` |
| HisTreatmentEndType | `api/HisTreatmentEndType/Get` | đọc | Đọc | `HIS_TREATMENT_END_TYPE_GET` |
| HisTreatmentLock | `api/HisTreatmentLock/Get` | đọc | Đọc | `HIS_TREATMENT_LOCK_GET` |
| HisTreatmentLog | `/api/HisTreatmentLog/GetCombo` | đọc | Đọc chuyên biệt | `HIS_TREATMENT_LOG_GET` |
| HisTreatmentLogType | `api/HisTreatmentLogType/Get` | đọc | Đọc | `HIS_TREATMENT_LOG_TYPE_GET` |
| HisTreatmentOut | `api/HisTreatmentOut/GetView` | đọc | Đọc view | `HIS_TREATMENT_OUT_GETVIEW` |
| HisTreatmentResult | `api/HisTreatmentResult/Get` | đọc | Đọc | `HIS_TREATMENT_RESULT_GET` |
| HisTreatmentType | `api/HisTreatmentType/Get` | đọc | Đọc | `HIS_TREATMENT_TYPE_GET` |
| HisUserAccountBook | `api/HisUserAccountBook/Get` | đọc | Đọc | `HIS_USER_ACCOUNT_BOOK_GET` |
| HisUserInvoiceBook | `api/HisUserInvoiceBook/GetView` | đọc | Đọc view | `HIS_USER_INVOICE_BOOK_GET__VIEW` |
| HisUserInvoiceBook | `api/HisUserInvoiceBook/Create` | ghi | Tạo | `HIS_USER_INVOICE_BOOK_CREATE` |
| HisUserRoom | `api/HisUserRoom/Get` | đọc | Đọc | `HIS_USER_ROOM_GET` |
| HisUserRoom | `api/HisUserRoom/GetView` | đọc | Đọc view | `HIS_USER_ROOM_GETVIEW` |
| HisWorkPlace | `api/HisWorkPlace/Get` | đọc | Đọc | `HIS_WORK_PLACE_GET` |
| HisWorkPlace | `api/HisWorkPlace/Create` | ghi | Tạo | `HIS_WORK_PLACE_CREATE` |
| LisConfig | `api/LisConfig/ResetAll` | ghi | Khác [Suy luận] | `HIS_RESET_LIS_CONFIG` |
| Token | `api/Token/UpdateWorkInfo` | ghi | Sửa | `TOKEN__UPDATE_WORK_PLACE_INFO` |
| Token | `api/Token/UpdateWorkplace` | ghi | Sửa | `TOKEN__UPDATE_WORK_PLACE` |
| Token | `api/Token/UpdateWorkPlaceList` | ghi | Sửa | `TOKEN__UPDATE_WORK_PLACE_LIST` |

## 5. Quy tắc và bất biến

- Kho chỉ giữ chuỗi URI. Kênh backend do chỗ gọi chọn, nên một URI trong kho MOS có thể được gửi qua kênh khác. Quan sát được: `api/LisConfig/ResetAll` gửi qua kênh LIS; `/api/HisConfig/ResetAll` có nhánh gửi qua một kênh tạo riêng tại chỗ gọi, dùng base URL khác và token của kênh MOS. Bản viết lại phải giữ ánh xạ URI → kênh theo từng chỗ gọi.
- Xóa, khóa, mở khóa và mọi hậu tố không bắt đầu bằng `Get` đi bằng lời gọi ghi. Xóa gửi ID trần ([04 mục 3.2](04-backend-communication.md#32-các-kiểu-gọi)).
- URI là định danh thật của thao tác. Tên hằng chỉ là nhãn phía client, có thể trùng nghĩa hoặc lệch nghĩa.
- Phân biệt hoa thường trong đoạn thực thể không nhất quán (`HisEmergencyWtime` và `HisEmergencyWTime` cùng tồn tại). Bản viết lại không được tự đổi hoa thường khi chưa xác nhận backend chấp nhận.

## 6. Hiện thực hiện tại (C#)

### 6.1 Thành phần

- Lớp `HisRequestUriStore` (khai báo `partial`, trong repo chỉ có một phần): `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:26`. Mỗi URI là một `public const string`.
- Nhiều module có lớp riêng cùng tên `HisRequestUriStore` trong namespace của module, ví dụ `HIS/Plugins/HIS.Desktop.Plugins.HisPtttCatastrophe/HisRequestUriStore.cs:26`. Trong module đó, tên `HisRequestUriStore` trỏ tới lớp của module chứ không phải kho dùng chung.

### 6.2 Nguồn cho section 3 và 5

- Dạng URI chuẩn: `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:28`. Mọi giá trị hiệu lực khớp mẫu `^[ /]*(api/)?[A-Za-z]+/[A-Za-z0-9]+$` (lệnh thứ tư ở đầu file trả `0`), nên không có tham số đường dẫn hay chuỗi truy vấn. Ba biến thể lệch: `/` đầu `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:38`; khoảng trắng đầu `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:473`; thiếu `api/` `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:779`.
- Thực thể ↔ kiểu trả về: `Get` → `HIS_TREATMENT` tại `HIS/Plugins/HIS.Desktop.Plugins.SereServTein/frmSereServTein.cs:129`; `GetView` → `V_HIS_TREATMENT` tại `HIS/Plugins/HIS.Desktop.Plugins.RepayService/RepayService/frmRepayServicePlus_Print.cs:118`; `GetView2` → `V_HIS_SERE_SERV_2` tại `HIS/Plugins/HIS.Desktop.Plugins.InsuranceExpertise/UCInsuranceExpertise__Plus__Button.cs:522`.
- Cùng URI `Get` gọi kèm envelope: `HIS/Plugins/HIS.Desktop.Plugins.TranPatiDocumentInfo/UCTranPatiDocumentInfo.cs:148`.
- Xóa bằng lời gọi ghi: `HIS/Plugins/HIS.Desktop.Plugins.AccountBook/UCHisAccountBookList_Event.cs:917`. Hậu tố khác (`Unfinish`) bằng lời gọi ghi gửi ID trần: `HIS/Plugins/HIS.Desktop.Plugins.Hemodialysis/UCHemodialysis.cs:1059`.
- Tên hằng lệch URI: `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:339`, `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:373`. URI trùng: `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:224` và `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:286`.
- Kênh chọn tại chỗ gọi: `HIS/Plugins/HIS.Desktop.Plugins.LisConfig/LisConfig/frmLisConfig.cs:1157` và `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2225` (kênh LIS); `HIS/HIS.Desktop/Modules/Main/frmMain.cs:2188` (kênh tạo riêng ở dòng trước đó).
- Hoa thường lệch: `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:51` và `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:438`.
- Dòng bị chú thích: `HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs:350`, `:351`, `:353`, `:354`.
- Quy tắc lời gọi kiểm chứng bằng quét chỗ gọi cùng dòng: 309 trên 649 hằng của chín kho có chỗ gọi quét được; 0 hằng có hậu tố `Get…` bị gọi bằng lời gọi ghi. Hai ngoại lệ chiều ngược lại thuộc ACS, xem [05-api-catalog-others.md](05-api-catalog-others.md). Kiểu trả về: 896 chỗ gọi `GetView…` trả `V_…`, 5 chỗ không; 519 chỗ gọi `Get` trả thực thể bảng, 8 chỗ trả `V_…`. Số liệu là ước tính vì quét theo văn bản không tách được lớp cùng tên ở module.

### 6.3 Lệnh tái sinh và tái kiểm tra

Sinh lại các dòng bảng (thực thể, hậu tố, URI, hằng), sắp theo thực thể rồi hậu tố theo chữ cái; thứ tự trong cùng thực thể vì vậy khác bảng ở section 4:

```bash
awk '!/^[[:space:]]*\/\// && /const string/ {split($0,q,"\""); u=q[2]; gsub(/^[ \/]+/,"",u); n=split(u,p,"/"); match($0,/const string [A-Za-z0-9_]+/); print p[n-1] "\t" p[n] "\t" q[2] "\t" substr($0,RSTART+13,RLENGTH-13)}' HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs | sort -f
```

Kiểm tra không có hằng `Get…` nào bị gọi bằng lời gọi ghi (kết quả mong đợi `0`):

```bash
grep -rhoE --include='*.cs' '\.Post(RO)?<[^(]*>\( *(HIS\.Desktop\.ApiConsumer\.)?HisRequestUriStore\.[A-Z0-9_]+' . | grep -oE '[A-Z0-9_]+$' | sort -u |
  while read n; do grep -E "const string $n *=" HIS/HIS.Desktop.ApiConsumer/HisRequestUriStore.cs; done | grep -cE '/Get[A-Za-z0-9]*"'
```

Ước tính URI ngoài danh mục (section 1):

```bash
# Kho URI riêng của module: số file, số dòng const string
grep -rlE --include='*.cs' 'class \w*RequestUriStore' . | grep -v 'HIS/HIS.Desktop.ApiConsumer/' > /tmp/modstores.txt; wc -l < /tmp/modstores.txt
tr '\n' '\0' < /tmp/modstores.txt | xargs -0 grep -hE 'const string' | wc -l
# URI trong chín kho dùng chung
grep -hE '^[[:space:]]*public const string' HIS/HIS.Desktop.ApiConsumer/*RequestUriStore.cs | grep -oE 'api/[A-Za-z0-9]+/[A-Za-z0-9]+' | sort -u > /tmp/central.txt
# URI trong kho module, không có trong kho dùng chung
tr '\n' '\0' < /tmp/modstores.txt | xargs -0 grep -hoE 'const string \w+ *= *" */?api/[A-Za-z0-9]+/[A-Za-z0-9]+' | grep -oE 'api/[A-Za-z0-9]+/[A-Za-z0-9]+' | sort -u > /tmp/mod.txt
comm -23 /tmp/mod.txt /tmp/central.txt | wc -l
# URI viết thẳng tại chỗ gọi
grep -rhoE --include='*.cs' '\.(Get|GetRO|Post|PostRO|GetAsync|PostAsync|GetZip|PostWithFile|GetROAsync|PostROAsync) *(<.+>)? *\( *" */?api/[A-Za-z0-9]+/[A-Za-z0-9]+"' . | grep -oE 'api/[A-Za-z0-9]+/[A-Za-z0-9]+' | sort -u > /tmp/inline.txt
wc -l < /tmp/inline.txt; comm -23 /tmp/inline.txt /tmp/central.txt | wc -l
# Gộp
sort -u /tmp/mod.txt /tmp/inline.txt | comm -23 - /tmp/central.txt | wc -l
```

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

- URI là hằng biên dịch, không đọc từ cấu hình. Bản viết lại có thể chuyển thành bảng dữ liệu, nhưng cần giữ nguyên chuỗi gửi đi cho tới khi xác nhận backend chấp nhận dạng chuẩn hóa.
- Lớp kho trùng tên giữa kho dùng chung và kho module, nên tìm theo tên lớp không phân biệt được hai nguồn. Khi lập danh mục đầy đủ, cần tách theo namespace.
- Hằng chưa thấy tham chiếu dạng `HisRequestUriStore.<TÊN>` ở bất kỳ file nào ngoài kho: 216. Bản viết lại có thể bỏ sau khi xác nhận; số này là ước tính theo văn bản.
- URI trùng nhiều tên hằng nên gộp về một định danh trong bản viết lại.

## 8. Câu hỏi mở / suy luận chưa xác minh

- [Suy luận] Thao tác của 26 hậu tố khác nhau (33 hằng) nhãn "Khác" chỉ đoán được từ tên: `BloodPresCreate`, `Call`, `Cancel`, `ChangeRoom`, `ChangeRoomList`, `Check`, `ExamRegister`, `Execute`, `Export`, `ExportBlood`, `Finish`, `Import`, `LockHein`, `Receive`, `Register`, `RegisterProfile`, `Remove`, `RemoveAggr`, `ResendOrderToRoche`, `ResetAll`, `Start`, `UnCheck`, `UnExecute`, `UnStart`, `Unfinish`, `UnlockHein`.
- [Suy luận] Cột Lời gọi của các hằng không có chỗ gọi quét được là ngoại suy từ quy tắc 3.2.
- [Suy luận] 130 URI bắt đầu bằng `/`. Theo quy tắc ghép URL chuẩn, `/` đầu làm mất phần đường dẫn của base URL. Nếu base URL có đường dẫn con, các URI này sẽ trỏ sai. Liên quan [04 mục 7](04-backend-communication.md#7-điểm-gắn-nền-tảng-và-lưu-ý-khi-chuyển-đổi). Cần kiểm tra cấu hình base URL thực tế.
- `HIS_METERIAL_TYPE_GET_IN_STOCK_MATERIAL_TYPE` có khoảng trắng đầu và đang được dùng. Chưa kiểm chứng thư viện HTTP xử lý khoảng trắng này thế nào.
- `HIS_SERE_SERV_REHA_CREATE_SINGLE` thiếu `api/` và không có tham chiếu. Có thể là lỗi chưa lộ vì không ai gọi.
- `HisEmergencyWtime` và `HisEmergencyWTime`: backend có phân biệt hoa thường trong route không?
- `api/LisConfig/ResetAll` nằm trong kho MOS nhưng gửi qua kênh LIS. Nên xếp URI này vào backend nào khi viết lại?
- 2884 URI ngoài danh mục (section 1) đã được liệt kê ở [05-api-extra.md](05-api-extra.md). Còn mở: các câu hỏi ở mục 8 của file đó.
