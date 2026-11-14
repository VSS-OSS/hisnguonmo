# Danh mục API — kho URI dùng chung của các backend ngoài MOS

> Phạm vi: mọi hằng URI trong tám kho định tuyến URI dùng chung ngoài MOS · Nguồn chính: `HIS/HIS.Desktop.ApiConsumer/*RequestUriStore.cs` (trừ `HisRequestUriStore.cs`) · Mức xác minh: Một phần (bảng sinh tự động từ nguồn; quy tắc kiểm chứng trên chỗ gọi, phần ngoại suy gắn `[Suy luận]`)

Số liệu là ảnh chụp ngày 28/10/2026. Lệnh đếm số hằng: `grep -c 'const string' HIS/HIS.Desktop.ApiConsumer/*RequestUriStore.cs`. Lệnh đếm dòng bảng của file này: `awk '/^## 4\./{s=1;next} /^## /{s=0} s' docs/system/05-api-catalog-others.md | grep '^| ' | grep -vc '^| Thực thể |'`.

| Backend | File kho | Dòng `const string` | Dòng bị chú thích | Hằng không phải URI | Dòng bảng |
|---|---|---|---|---|---|
| ACS | `AcsRequestUriStore.cs` | 5 | 0 | 0 | 5 |
| HTC | `HtcRequestUriStore.cs` | 27 | 0 | 0 | 27 |
| LIS | `LisRequestUriStore.cs` | 1 | 0 | 0 | 1 |
| MRS | `MrsRequestUriStore.cs` | 2 | 0 | 0 | 2 |
| PACS | `PacRequestUriStore.cs` | 4 | 0 | 0 | 4 |
| SAR | `SarRequestUriStore.cs` | 11 | 0 | 0 | 11 |
| SDA | `SdaRequestUriStore.cs` | 18 | 0 | 0 | 18 |
| TOS | `TosRequestUriStore.cs` | 1 | 0 | 0 | 1 |
| **Tổng** | | **69** | **0** | **0** | **69** |

Đối chiếu toàn bộ chín kho: 653 dòng `const string` − 4 dòng bị chú thích (đều ở kho MOS) − 0 hằng không phải URI = 649 dòng bảng (580 ở [05-api-catalog-his.md](05-api-catalog-his.md) + 69 ở file này).

## 1. Mục đích và phạm vi

File này liệt kê URI trong các kho dùng chung của ACS, HTC, LIS, MRS, PACS, SAR, SDA, TOS. Vai trò từng backend xem [00-index.md mục 5.3](00-index.md#53-các-backend-client-gọi-tới); cách gán base URL cho kênh xem [04 mục 4.5](04-backend-communication.md#45-ánh-xạ-backend--base-url).

Danh mục chỉ phủ kho dùng chung. URI trong kho riêng của module và URI viết thẳng tại chỗ gọi nằm ngoài, với số ước tính và lệnh phát hiện ở [05-api-catalog-his.md mục 1](05-api-catalog-his.md#1-mục-đích-và-phạm-vi). Các backend EMR, FSS, SCN, HID, TYT, QCS, VVA, CRM, MCH, HSSK, HPS, MPS không có kho dùng chung nên không có mặt ở đây.

## 2. Khái niệm

Dùng nguyên các thuật ngữ Thực thể, Hậu tố, Thao tác, Lời gọi, Hằng của [05-api-catalog-his.md mục 2](05-api-catalog-his.md#2-khái-niệm).

## 3. Đặc tả hành vi

Dạng URI, bảng suy thao tác từ hậu tố và quy tắc nhóm giống [05-api-catalog-his.md mục 3](05-api-catalog-his.md#3-đặc-tả-hành-vi). Khác biệt riêng của các kho này:

- ACS: `api/AcsToken/Authorize` và `api/Timer/Sync` không có hậu tố `Get` nhưng được gọi bằng lời gọi đọc. Cột Lời gọi của hai dòng này lấy theo chỗ gọi, không theo quy tắc hậu tố.
- ACS: `api/Timer/Sync` và `api/Token/GetCredentialTracking` có đoạn thực thể không mang tiền tố backend (`Timer`, `Token`).
- SDA: đoạn thực thể `sdaHideControl` viết thường chữ đầu, khác các thực thể còn lại.
- PACS: kho chỉ chứa thực thể tiền tố `Fin` (`FinCrateType`, `FinCrtyCrty`).
- MRS và PACS: mọi URI bắt đầu bằng `/`.
- Phân bố thao tác: Đọc 28, Đọc view 7, Đọc chuyên biệt 1, Tạo 11, Sửa 8, Xóa 5, Đổi khóa 5, Khác 4.

## 4. Contract dữ liệu / giao diện

Mỗi mục là một kho; kênh mặc định là kênh cùng tên backend. Cột Lời gọi suy theo quy tắc hậu tố, trừ hai ngoại lệ ACS nêu ở section 3.

### 4.1 ACS — `HIS/HIS.Desktop.ApiConsumer/AcsRequestUriStore.cs`

| Thực thể | URI | Lời gọi | Thao tác | Hằng |
|---|---|---|---|---|
| AcsModuleGroup | `api/AcsModuleGroup/Get` | đọc | Đọc | `ACS_MODULE_GROUP_GET` |
| AcsToken | `api/AcsToken/Authorize` | đọc | Khác [Suy luận] | `ACS_TOKEN__AUTHORIZE` |
| AcsUser | `api/AcsUser/Get` | đọc | Đọc | `ACS_USER_GET` |
| Timer | `api/Timer/Sync` | đọc | Khác [Suy luận] | `ACS_TIMER__SYNC` |
| Token | `api/Token/GetCredentialTracking` | đọc | Đọc chuyên biệt | `ACS_TOKEN__GETCREDENTIALTRACKING` |

### 4.2 HTC — `HIS/HIS.Desktop.ApiConsumer/HtcRequestUriStore.cs`

| Thực thể | URI | Lời gọi | Thao tác | Hằng |
|---|---|---|---|---|
| HtcExpense | `api/HtcExpense/Get` | đọc | Đọc | `HTC_EXPENSE__GET` |
| HtcExpense | `api/HtcExpense/GetView` | đọc | Đọc view | `HTC_EXPENSE__GETVIEW` |
| HtcExpense | `api/HtcExpense/Create` | ghi | Tạo | `HTC_EXPENSE__CREATE` |
| HtcExpense | `api/HtcExpense/Update` | ghi | Sửa | `HTC_EXPENSE__UPDATE` |
| HtcExpense | `api/HtcExpense/Delete` | ghi | Xóa | `HTC_EXPENSE__DELETE` |
| HtcExpense | `api/HtcExpense/ChangeLock` | ghi | Đổi khóa | `HTC_EXPENSE__CHANGELOCK` |
| HtcExpenseType | `api/HtcExpenseType/Get` | đọc | Đọc | `HTC_EXPENSE_TYPE__GET` |
| HtcExpenseType | `api/HtcExpenseType/Create` | ghi | Tạo | `HTC_EXPENSE_TYPE__CREATE` |
| HtcExpenseType | `api/HtcExpenseType/Update` | ghi | Sửa | `HTC_EXPENSE_TYPE__UPDATE` |
| HtcPeriod | `api/HtcPeriod/Get` | đọc | Đọc | `HTC_PERIOD__GET` |
| HtcPeriod | `api/HtcPeriod/Create` | ghi | Tạo | `HTC_PERIOD__CREATE` |
| HtcPeriod | `api/HtcPeriod/Update` | ghi | Sửa | `HTC_PERIOD__UPDATE` |
| HtcPeriod | `api/HtcPeriod/Delete` | ghi | Xóa | `HTC_PERIOD__DELETE` |
| HtcPeriod | `api/HtcPeriod/ChangeLock` | ghi | Đổi khóa | `HTC_PERIOD__CHANGELOCK` |
| HtcPeriod | `api/HtcPeriod/AllocationIndrectFee` | ghi | Khác [Suy luận] | `HTC_PERIOD__ALLOCATION_INDRECT_FEE` |
| HtcPeriodDepartment | `api/HtcPeriodDepartment/Get` | đọc | Đọc | `HTC_PERIOD_DEPARTMENT__GET` |
| HtcPeriodDepartment | `api/HtcPeriodDepartment/GetView` | đọc | Đọc view | `HTC_PERIOD_DEPARTMENT__GETVIEW` |
| HtcPeriodDepartment | `api/HtcPeriodDepartment/Create` | ghi | Tạo | `HTC_PERIOD_DEPARTMENT__CREATE` |
| HtcPeriodDepartment | `api/HtcPeriodDepartment/Update` | ghi | Sửa | `HTC_PERIOD_DEPARTMENT__UPDATE` |
| HtcPeriodDepartment | `api/HtcPeriodDepartment/Delete` | ghi | Xóa | `HTC_PERIOD_DEPARTMENT__DELETE` |
| HtcPeriodDepartment | `api/HtcPeriodDepartment/ChangeLock` | ghi | Đổi khóa | `HTC_PERIOD_DEPARTMENT__CHANGELOCK` |
| HtcRevenue | `api/HtcRevenue/Get` | đọc | Đọc | `HTC_REVENUE__GET` |
| HtcRevenue | `api/HtcRevenue/Create` | ghi | Tạo | `HTC_REVENUE__CREATE` |
| HtcRevenue | `api/HtcRevenue/CreateT` | ghi | Tạo | `HTC_REVENUE__CREATET` |
| HtcRevenue | `api/HtcRevenue/Update` | ghi | Sửa | `HTC_REVENUE__UPDATE` |
| HtcRevenue | `api/HtcRevenue/Delete` | ghi | Xóa | `HTC_REVENUE__DELETE` |
| HtcRevenue | `api/HtcRevenue/ChangeLock` | ghi | Đổi khóa | `HTC_REVENUE__CHANGELOCK` |

### 4.3 LIS — `HIS/HIS.Desktop.ApiConsumer/LisRequestUriStore.cs`

| Thực thể | URI | Lời gọi | Thao tác | Hằng |
|---|---|---|---|---|
| LisSampleStt | `api/LisSampleStt/Get` | đọc | Đọc | `LIS_SAMPLE_STT_GET` |

### 4.4 MRS — `HIS/HIS.Desktop.ApiConsumer/MrsRequestUriStore.cs`

| Thực thể | URI | Lời gọi | Thao tác | Hằng |
|---|---|---|---|---|
| MrsReport | `/api/MrsReport/Create` | ghi | Tạo | `MRS_REPORT_CREATE` |
| MrsReport | `/api/MrsReport/CreateReq` | ghi | Tạo | `MRS_REPORT_CREATE_REQ` |

### 4.5 PACS — `HIS/HIS.Desktop.ApiConsumer/PacRequestUriStore.cs`

| Thực thể | URI | Lời gọi | Thao tác | Hằng |
|---|---|---|---|---|
| FinCrateType | `/api/FinCrateType/Get` | đọc | Đọc | `FIN_CRATE_TYPE_GET` |
| FinCrtyCrty | `/api/FinCrtyCrty/Get` | đọc | Đọc | `FIN_CRTY_CRTY_GET` |
| FinCrtyCrty | `/api/FinCrtyCrty/GetView` | đọc | Đọc view | `FIN_CRTY_CRTY_GETVIEW` |
| FinCrtyCrty | `/api/FinCrtyCrty/Update` | ghi | Sửa | `FIN_CRTY_CRTY_UPDATE` |

### 4.6 SAR — `HIS/HIS.Desktop.ApiConsumer/SarRequestUriStore.cs`

| Thực thể | URI | Lời gọi | Thao tác | Hằng |
|---|---|---|---|---|
| SarFormField | `api/SarFormField/Get` | đọc | Đọc | `SAR_FORM_FIELD_GET` |
| SarPrint | `api/SarPrint/Get` | đọc | Đọc | `SAR_PRINT_GET` |
| SarPrint | `api/SarPrint/Create` | ghi | Tạo | `SAR_PRINT_CREATE` |
| SarPrint | `api/SarPrint/Update` | ghi | Sửa | `SAR_PRINT_UPDATE` |
| SarPrintType | `api/SarPrintType/Get` | đọc | Đọc | `SAR_PRINT_TYPE_GET` |
| SarReport | `api/SarReport/Create` | ghi | Tạo | `SAR_REPORT_CREATE` |
| SarReportStt | `api/SarReportStt/Get` | đọc | Đọc | `SAR_REPORT_STT_GET` |
| SarReportTemplate | `api/SarReportTemplate/Get` | đọc | Đọc | `SAR_REPORT_TEMPLATE_GET` |
| SarReportType | `api/SarReportType/Get` | đọc | Đọc | `SAR_REPORT_TYPE_GET` |
| SarRetyFofi | `api/SarRetyFofi/Get` | đọc | Đọc | `SAR_RETY_FOFI_GET` |
| SarRetyFofi | `api/SarRetyFofi/GetView` | đọc | Đọc view | `SAR_RETY_FOFI_GETVIEW` |

### 4.7 SDA — `HIS/HIS.Desktop.ApiConsumer/SdaRequestUriStore.cs`

| Thực thể | URI | Lời gọi | Thao tác | Hằng |
|---|---|---|---|---|
| SdaCommune | `api/SdaCommune/Get` | đọc | Đọc | `SDA_COMMUNE_GET` |
| SdaCommune | `api/SdaCommune/GetView` | đọc | Đọc view | `SDA_COMMUNE_GETVIEW` |
| SdaConfig | `api/SdaConfig/Get` | đọc | Đọc | `SDA_CONFIG_GET` |
| SdaDistrict | `api/SdaDistrict/Get` | đọc | Đọc | `SDA_DISTRICT_GET` |
| SdaDistrict | `api/SdaDistrict/GetView` | đọc | Đọc view | `SDA_DISTRICT_GETVIEW` |
| SdaEthnic | `api/SdaEthnic/Get` | đọc | Đọc | `SDA_ETHNIC_GET` |
| SdaGroup | `api/SdaGroup/Get` | đọc | Đọc | `SDA_GROUP_GET` |
| sdaHideControl | `api/sdaHideControl/Get` | đọc | Đọc | `SDA_HIDE_CONTROL_GET` |
| sdaHideControl | `api/sdaHideControl/Create` | ghi | Tạo | `SDA_HIDE_CONTROL_CREATE` |
| sdaHideControl | `api/sdaHideControl/Update` | ghi | Sửa | `SDA_HIDE_CONTROL_UPDATE` |
| sdaHideControl | `api/sdaHideControl/Delete` | ghi | Xóa | `SDA_HIDE_CONTROL_DELETE` |
| sdaHideControl | `api/sdaHideControl/ChangeLock` | ghi | Đổi khóa | `SDA_HIDE_CONTROL_CHANGE_LOCK` |
| SdaLanguage | `api/SdaLanguage/Get` | đọc | Đọc | `SDA_LANGUAGE_GET` |
| SdaModuleField | `api/SdaModuleField/Get` | đọc | Đọc | `SDA_MODULE_FIELD_GET` |
| SdaNational | `api/SdaNational/Get` | đọc | Đọc | `SDA_NATIONAL_GET` |
| SdaProvince | `api/SdaProvince/Get` | đọc | Đọc | `SDA_PROVINCE_GET` |
| SdaProvince | `api/SdaProvince/GetView` | đọc | Đọc view | `SDA_PROVINCE_GETVIEW` |
| SdaTranslate | `api/SdaTranslate/Get` | đọc | Đọc | `SDA_TRANSLATE_GET` |

### 4.8 TOS — `HIS/HIS.Desktop.ApiConsumer/TosRequestUriStore.cs`

| Thực thể | URI | Lời gọi | Thao tác | Hằng |
|---|---|---|---|---|
| TosConnector | `api/TosConnector/ConnectTerminal` | ghi | Khác [Suy luận] | `TOS_CONNECTOR_CONNECT_TERMINAL` |

## 5. Quy tắc và bất biến

- Như kho MOS, kênh do chỗ gọi chọn. Quan sát được: `api/SdaConfig/Get` có chỗ gửi qua kênh MOS thay vì SDA.
- PACS và TOS không có kênh dùng chung (xem [04 mục 4.5](04-backend-communication.md#45-ánh-xạ-backend--base-url)). URI trong hai kho này chỉ dùng được với kênh do module tự tạo.
- Hậu tố không đủ để quyết định lời gọi ở ACS. Bản viết lại phải lấy kiểu lời gọi của `Authorize` và `Sync` theo chỗ gọi.

## 6. Hiện thực hiện tại (C#)

### 6.1 Thành phần

Mỗi backend có một lớp chứa các `public const string`: `HIS/HIS.Desktop.ApiConsumer/AcsRequestUriStore.cs`, `HIS/HIS.Desktop.ApiConsumer/HtcRequestUriStore.cs`, `HIS/HIS.Desktop.ApiConsumer/LisRequestUriStore.cs`, `HIS/HIS.Desktop.ApiConsumer/MrsRequestUriStore.cs`, `HIS/HIS.Desktop.ApiConsumer/PacRequestUriStore.cs`, `HIS/HIS.Desktop.ApiConsumer/SarRequestUriStore.cs`, `HIS/HIS.Desktop.ApiConsumer/SdaRequestUriStore.cs`, `HIS/HIS.Desktop.ApiConsumer/TosRequestUriStore.cs`.
`AcsRequestUriStore` còn có thuộc tính tĩnh `ACS_TOKEN__GETCREDENTIALTRACKING_USER` (`HIS/HIS.Desktop.ApiConsumer/AcsRequestUriStore.cs:35`). Đây không phải `const string`, lệnh đếm không tính, và bảng không liệt kê.

### 6.2 Nguồn cho section 3 và 5

- `Authorize` gọi bằng lời gọi đọc: `HIS/Plugins/HIS.Desktop.Plugins.EmrDocument/EmrDocumentForm.cs:286`; hằng ở `HIS/HIS.Desktop.ApiConsumer/AcsRequestUriStore.cs:30`.
- `Sync` gọi bằng lời gọi đọc: `HIS/Plugins/HIS.Desktop.Plugins.AssignPrescriptionKidney/AssignPrescription/frmAssignPrescription__InitUC.cs:343`; hằng ở `HIS/HIS.Desktop.ApiConsumer/AcsRequestUriStore.cs:31`.
- `sdaHideControl`: `HIS/HIS.Desktop.ApiConsumer/SdaRequestUriStore.cs:28`.
- `api/SdaConfig/Get` gửi qua kênh MOS: `HIS/Plugins/HIS.Desktop.Plugins.TransDepartment/TransDepartment/Load/Loader.cs:42`; hằng ở `HIS/HIS.Desktop.ApiConsumer/SdaRequestUriStore.cs:42`.
- Kho PACS: `HIS/HIS.Desktop.ApiConsumer/PacRequestUriStore.cs:28`. Kho TOS: `HIS/HIS.Desktop.ApiConsumer/TosRequestUriStore.cs:28`. Kênh PACS do module tự tạo: `HIS/Plugins/HIS.Desktop.Plugins.ServiceExecute/PACS/PacsApiConsumer.cs:37`. Kênh TOS do thành phần UI dùng chung tự tạo: `UC/HIS.UC.FormType/ApiConsumerStore.cs:121`.
- Tham chiếu duy nhất tới kho LIS nằm trong `HIS/HIS.Desktop.LocalStorage.BackendData/Core/Get/GetDataBehaviorFactory__v2-bk.cs:1120`. File này không có trong danh sách biên dịch; danh sách chỉ có bản `__v2` (`HIS/HIS.Desktop.LocalStorage.BackendData/HIS.Desktop.LocalStorage.BackendData.csproj:232`).

### 6.3 Lệnh tái sinh

Dùng lệnh `awk` ở [05-api-catalog-his.md mục 6.3](05-api-catalog-his.md#63-lệnh-tái-sinh-và-tái-kiểm-tra), thay tên file kho tương ứng.

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

- Kênh PACS và TOS do module tự tạo từ cấu hình máy trạm, nên bản viết lại cần cơ chế tạo kênh theo module chứ không chỉ một bảng kênh cố định.
- Hằng chưa thấy tham chiếu dạng `<Kho>.<TÊN>` ngoài thư mục kho, ước tính theo văn bản: HTC 12, PACS 4, SAR 2, SDA 5, TOS 1.

## 8. Câu hỏi mở / suy luận chưa xác minh

- [Suy luận] Thao tác của các hậu tố nhãn "Khác" chỉ đoán được từ tên: `AllocationIndrectFee`, `Authorize`, `ConnectTerminal`, `Sync`.
- [Suy luận] Cột Lời gọi của các hằng không có chỗ gọi quét được là ngoại suy từ quy tắc hậu tố.
- Kho PACS chứa thực thể `Fin…` và không có tham chiếu nào. Liên hệ giữa kho này với backend PACS mới chỉ dựa vào tên file. Đây là kho của backend nào?
- Kho TOS không có tham chiếu qua tên kho. Kho LIS chỉ được tham chiếu trong một file không biên dịch. Hai kho này còn dùng không?
- `api/SdaConfig/Get` gửi qua kênh MOS ở một chỗ gọi: MOS có route này thật, hay đây là lỗi chưa lộ?
- [Suy luận] Vai trò của HTC, SAR, MRS, PACS, TOS vẫn theo nhãn ở [00-index.md mục 5.3](00-index.md#53-các-backend-client-gọi-tới).
