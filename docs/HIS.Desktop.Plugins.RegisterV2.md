# RegisterV2 (Tiếp đón 2) — Tài Liệu Module

> Tài liệu khởi tạo tập trung vào nghiệp vụ kiểm tra cổng BHYT & cập nhật Địa chỉ liên hệ.
> Các phần khác của plugin chưa được khảo sát đầy đủ — bổ sung khi có thay đổi liên quan.

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.RegisterV2 |
| Loại | UC (màn hình Tiếp đón 2) |
| Mục đích | Tiếp nhận bệnh nhân: nhập thông tin BN, kiểm tra thẻ BHYT (cổng BHXH), đăng ký khám, tạm ứng, in phiếu |
| Cập nhật gần nhất | 02/06/2026 — huannh |

## 2. Quy Trình Nghiệp Vụ — Kiểm tra cổng BHYT & cập nhật thông tin

### Luồng cập nhật theo cổng BHYT
```
Nhân viên check thẻ BHYT (cổng BHXH) qua Library CheckHeinGOV
  → Cổng phát hiện thông tin nhập (họ tên / địa chỉ / nơi ĐKBĐ...) khác cổng
    → HeinGOVManager hiển thị dialog xác nhận
      → Nhân viên nhấn "Đồng ý"  (set IsThongTinNguoiDungThayDoiSoVoiCong__Choose = true)
        → UCRegister.CheckTTFull cập nhật thông tin theo cổng:
            • Họ tên, ngày sinh, giới tính, thông tin BHYT (ucHeinInfo) — luôn cập nhật
            • Địa chỉ liên hệ (Tỉnh/Huyện/Xã/Địa chỉ chi tiết) — theo cấu hình bên dưới
```

### Cấu hình: giữ Địa chỉ liên hệ khi cập nhật theo cổng BHYT

| KEY | `MOS.HIS_DESKTOP_PLUGINS_REGISTERV2.KEEP_CONTACT_ADDRESS_ON_BHYT_CHECK` |
|-----|------------------------------------------------------------------------|
| Loại | HisConfigs (HIS_CONFIG — toàn viện), kiểu string |
| Đọc khi | Mở màn hình Tiếp đón 2 (constructor `UCRegister`) → field `isKeepContactAddressOnBhytCheck` |
| = 1 (BẬT) | Giữ nguyên Địa chỉ liên hệ (Tỉnh + Huyện + Xã + Địa chỉ chi tiết) nhân viên đã nhập. Các thông tin khác (họ tên, ngày sinh, giới tính, BHYT) **vẫn cập nhật** theo cổng |
| ≠ 1 (mặc định, kể cả chưa khởi tạo = 0) | Giữ hành vi hiện tại: ghi đè toàn bộ địa chỉ liên hệ theo địa chỉ trên thẻ BHYT cổng trả về |

**Điều kiện nghiệp vụ:**
- Quyết định rẽ nhánh đặt **trước** điều kiện ghi đè địa chỉ đã có (`IsAddress || IsThongTinNguoiDungThayDoiSoVoiCong__Choose` + `CheDoTuDongFillDuLieuDiaChiGhiTrenTheVaoODiaChiBenhNhanHayKhong == 1`). Điều kiện cũ **không đổi** → backward compatible tuyệt đối khi config = 0.
- Không thay đổi giao diện.

### Cấu hình: để trống khu vực khi kiểm tra thẻ BHYT của đợt điều trị cũ

| KEY | `HIS.Desktop.Plugins.RegisterV2.IsClearLiveAreaWhenCheckHeinCardOldTreatment` |
|-----|------------------------------------------------------------------------|
| Loại | HisConfigs (HIS_CONFIG — toàn viện), kiểu string. SQL: `docs/SQL_RegisterV2_DeTrongKhuVucTheBHYT.sql` |
| Đọc khi | Mỗi lần xử lý kết quả kiểm tra thẻ (`Config.HisConfigCFG.IsClearLiveAreaWhenCheckHeinCardOldTreatment()`) |
| = 1 (BẬT) | Khu vực **chỉ lấy theo kết quả cổng BHXH**, không giữ khu vực của đợt điều trị cũ: cổng xác nhận được thẻ (000/003/004) → `maKV` (rỗng → để trống); cổng lỗi / mất kết nối (`ResultHistoryLDO = null`) hoặc mã kết quả khác → để trống. Các thông tin khác của đợt cũ vẫn lấy lại. Tuyến/mức hưởng được tính lại như khi người dùng tự xóa/chọn khu vực |
| ≠ 1 (mặc định, kể cả chưa khởi tạo) | Giữ hành vi hiện tại |

**Điều kiện nghiệp vụ:**
- Xử lý trong `UCRegister.ProcessLiveAreaByGovResult(ResultDataADO)`, gọi cuối cả 2 overload `CheckTTProcessResultData` (3 tham số trong `UCRegister__CheckHeinGOV.cs`, 1 tham số trong `UCRegister__Load.cs`), NGOÀI khối `ResultHistoryLDO != null` → áp dụng cho mọi luồng: gõ số thẻ, quét QR BHYT, quét CCCD, tìm BN cũ, đọc thẻ KCB, tự chuyển đối tượng BHYT.
- Không xử lý (giữ nguyên): không gọi cổng (`ResultDataADO = null`: thiếu dữ liệu, chưa cấu hình tài khoản cổng), thẻ thuộc whitelist không kiểm tra trên cổng (mã nội bộ 9999), đối tượng không dùng thẻ.
- Mọi nhánh đều ghi log Info `ProcessLiveAreaByGovResult: ...` kèm `isEnabled`, `resultCode`, `liveAreaCode`.
- Thiết kế: `docs/B_KyThuat_RegisterV2_DeTrongKhuVucTheBHYT.md` (.docx).

### Cấu hình: "Mã" quyết định "Loại" ở khung BHYT (việc 57978)

| KEY | `HIS.Desktop.Plugins.RegisterV2.HeinPatientTypeDecideRightRoute` |
|-----|------------------------------------------------------------------------|
| Loại | HisConfigs (HIS_CONFIG — toàn viện), kiểu string. SQL: repo `linksoft/database`, `HIS_RS/0618.0/99.sql` (mã cấu hình tự lấy kế tiếp; BV Nguyễn Tri Phương bật = 1 trên màn Cấu hình hệ thống) |
| Đọc khi | Mỗi lần chọn "Mã" / tính lại "Mã" (`UCHeinInfo.IsHeinPatientTypeDecideRightRoute`, UC dùng chung `HIS.UC.UCHeniInfo`) |
| = 1 (BẬT) | Chọn "Mã" (`cboHeinPatientType`, `HIS_HEIN_PATIENT_TYPE`) → "Loại" (`cboHeinRightRoute`) tự gán = `RIGHT_ROUTE_TYPE_CODE` (CC/GT/HK/thông tuyến) nếu có, không thì `RIGHT_ROUTE_CODE` (DT/TT); không hỏi, không giữ cặp lệch. Mã không khai cả hai → giữ "Loại". Đổi "Loại" (tay hoặc khi kiểm tra thẻ) → vẫn tự chọn "Mã" như cũ; "Mã" còn lại mà khai tuyến khác "Loại" thì bỏ trống "Mã" |
| = 0 (TẮT, mặc định; trống hoặc chưa khởi tạo cũng là tắt) | Giữ hành vi hiện tại: chọn "Mã" lệch "Loại" thì hỏi "Bạn có muốn cập nhật lại thông tin bệnh nhân theo Đối tượng khám chữa bệnh …", chọn No giữ nguyên |

**Điều kiện nghiệp vụ:**
- Quét/kiểm tra thẻ: tự chọn "Mã" theo `HEIN_MEDI_ORG_CODES` (việc 54218, `InitializeComboHeinPatientType`) trong các mã khớp "Loại" đang có nên "Mã" tự chọn luôn khớp "Loại" (vd nơi ĐKBĐ 79013 → Loại Đúng tuyến → Mã 1.1).
- Mã lệch nhóm điều trị (`TREATMENT_TYPE_IDS`) vẫn hỏi trước khi đổi diện điều trị như cũ (chỉ phần tuyến không hỏi).
- Đổi "Loại" mà còn mã khớp "Loại" thì phần mềm tự chọn mã đó (hành vi cũ), chỉ bỏ trống khi không có mã khớp.
- Không sửa luồng tự chọn thông tuyến `TuDongChonLoaiThongTuyen`, không sửa backend.

### Tự chọn công khám khi chỉ có một công khám phù hợp (việc TK-579)

Không có cấu hình bật/tắt, áp dụng mọi viện. Nằm trong UC dùng chung `HIS.UC.ServiceRoom` (`UCRoomExamService__Data.cs`), dùng cho `RegisterV2`, `RegisterV3`, `RegisterVaccination`.

| Điều | Nội dung |
|---|---|
| Khi nào chạy | Sau khi chọn phòng khám (`SetDataSourceCboExamService`) và khi đổi thời gian y lệnh (`ReceiveIntructionTime`) |
| Xác định công khám phù hợp | Với từng công khám trong danh sách của phòng, gọi `MOS.ServicePaty.ServicePatyUtil.GetApplied` trên `V_HIS_SERVICE_PATY` theo: đối tượng người bệnh (`currentPatientTypeAlter.PATIENT_TYPE_ID`), thời gian y lệnh (dùng cho cả thời gian điều trị), phân loại người bệnh, chi nhánh / phòng / khoa đang làm việc (`WorkPlace`). Truyền phòng thực hiện là từng phòng đang chọn (công khám chỉ tính là phù hợp khi áp dụng được cho mọi phòng đang chọn), không truyền số lần chỉ định, gói, điều kiện dịch vụ, giống cách backend kiểm khi lưu tiếp đón (`AttachmentProcessor`) |
| Đúng 1 công khám có chính sách giá áp dụng | Tự chọn công khám đó vào ô "Yêu cầu" |
| Không có hoặc có từ 2 công khám phù hợp | Giữ như cũ: công khám đã chọn từ lần trước (`serviceId`), phòng chỉ có 1 công khám thì chọn công khám đó, không thì công khám mặc định của phòng (`DEFAULT_SERVICE_ID`), không có thì để trống |
| Đổi thời gian y lệnh | Tính lại, chỉ đổi khi ô đang trống hoặc đang là công khám do chương trình tự chọn; người dùng đã tự chọn công khám khác thì giữ nguyên. Công khám đã tự chọn mà không còn phù hợp ở thời gian mới (vd chính sách giá không áp dụng Chủ nhật) thì ô được xóa trống |
| Chưa có đối tượng người bệnh | Bỏ qua bước tự chọn |
| Không đổi | Danh sách công khám trong ô "Yêu cầu", giao diện, backend |

## 3. EFMODEL / Dữ liệu liên quan

| Entity / Type | Mục đích |
|---------------|----------|
| ResultHistoryLDO (His.Bhyt.InsuranceExpertise.LDO) | Dữ liệu thẻ trả về từ cổng BHXH — field `diaChi`, `hoTen`, `maThe`, `maDKBD`, `gioiTinh`, `ngaySinh` |
| HeinCardData (Inventec.Common.QrCodeBHYT) | Dữ liệu thẻ BHYT |
| HIS.UC.AddressCombo.ADO.UCAddressADO | DTO địa chỉ Tỉnh/Huyện/Xã + Địa chỉ chi tiết (control `ucAddressCombo1`) |
| V_SDA_PROVINCE / V_SDA_DISTRICT / V_SDA_COMMUNE | Danh mục địa giới hành chính (AddressProcessor tách địa chỉ) |
| HIS_PATIENT_TYPE_ALTER | `CO_PAID_ACCUMULATE_AMOUNT` (long?), `PAID_6_MONTH` (C/K), `FREE_CO_PAID_TIME` (long? `yyyyMMdd`) — cập nhật từ cổng BHYT |
| HIS_BHYT_PARAM | `BASE_SALARY` — nguồn tính ngưỡng 06 tháng lương cơ sở |
| ResultMCCTADO (Library.CheckHeinGOV) | Kết quả tra cứu tiền cùng chi trả — `DataCCT[]`, `GhiChu`, `MaKetQua` |

## 4. Dependencies

| Library | Mục đích |
|---------|----------|
| HIS.Desktop.Plugins.Library.CheckHeinGOV | Kiểm tra thẻ BHYT qua cổng BHXH, dialog xác nhận cập nhật theo cổng |
| HIS.Desktop.Plugins.Library.RegisterConfig | Cấu hình dùng chung của màn hình tiếp đón (HisConfigCFG, AppConfigs) |
| HIS.UC.AddressCombo | Combo Tỉnh/Huyện/Xã |
| HIS.UC.UCPatientRaw | Nhập thông tin bệnh nhân |
| HIS.UC.UCHeniInfo | Vùng thẻ BHYT (F3). `SetCoPaidAccumulateFromGov()` nhận kết quả tra cứu MCCT và tính 3 trường cùng chi trả |
| His.Bhyt.InsuranceExpertise (repo `common`) | `ApiInsuranceExpertise.TraCuuTienMCCT()` — HTTP header + body JSON |

## 5. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 18/12/2026 | datht2 | **TN-377 (BV Nguyễn Tri Phương) — combo "Diện ĐT" chỉ hiện các diện khoa vào viện cho phép.** Khóa mới `MOS.HIS_DEPARTMENT.CHECK_ALLOW_TREATMENT_TYPE_ON_REGISTER` (mặc định 0 = tắt; máy trạm và backend MOS cùng đọc). Bật thì khoa đối chiếu là khoa của phòng tiếp đón, hoặc khoa của phòng khám đầu tiên khi bật `MOS.IS_AUTO_DETECT_RECEIVING_DEPARTMENT_BY_FIRST_EXAM_EXECUTE_ROOM` (giống backend); combo chỉ còn các diện thuộc `HIS_DEPARTMENT.ALLOW_TREATMENT_TYPE_IDS` của khoa đó; diện đang chọn không còn hợp lệ thì về "Khám" (khoa không có Khám thì để trống); khoa chưa cấu hình diện thì không lọc. Sửa `Config/HisConfigCFG.cs` (`IsCheckAllowTreatmentTypeOnRegister`, `IsAutoDetectReceivingDepartmentByFirstExamRoom`), `RunV3/UCRegister__UCServiceRoom.cs` (`ReloadAllowTreatmentTypes`, gắn `ChangeExamRoom`), gọi khi mở màn (`UCRegister.cs`) và khi làm mới (`UCRegister__New.cs`). UC dùng chung: `HIS.UC.UCOtherServiceReqInfo` thêm `SetAllowTreatmentTypeIds`, `IsAllowTreatmentType` (không gọi thì như cũ — RegisterV3, RegisterVaccination không đổi); các chỗ tự đặt diện (`SetValue` từ `AutoSetTreatmentTypeCombo`, `ReceiveTreatmentTypeId`, `RefreshUserControl`) chỉ đặt diện có trong danh sách. `HIS.UC.ServiceRoom` thêm delegate `RoomExamServiceInitADO.ChangeExamRoom` gọi sau `RoomEditValueChanged`; `HIS.UC.UCServiceRoomInfo` thêm `ServiceRoomInitADO.ChangeExamRoom` truyền xuống. Backend MOS (repo `backend/mos`) chặn khi tạo hồ sơ (`HisPatientRegister.RegisterProfile`, mọi API tiếp đón kể cả kiosk) và khi thêm/sửa lần đổi đối tượng đổi diện (`api/HisPatientTypeAlter/Create`, `Update`). SQL ở repo `linksoft/database` `HIS_RS/0619.0/9.sql` |
| 11/12/2026 | datht2 | **TN-356 (BV Nguyễn Tri Phương) — cảnh báo khi quét CCCD ra họ tên/địa chỉ lỗi kiểu gõ.** Máy quét CCCD đưa dữ liệu vào bằng giả lập gõ phím; bộ gõ Unikey/EVKey trên máy để sai kiểu gõ thì chữ có dấu thành chữ + số (ví dụ "LÂM VĂN LO69 C", "LÊ VĂN TUA68 N"), cổng BHXH trả 060 (sai họ tên). Chỉ sửa UC dùng chung `HIS.UC.UCPatientRaw`: file mới `Base/CccdTypingErrorUtil.cs` — họ tên có chữ số là lỗi; địa chỉ lỗi khi có mẫu chữ + nguyên âm + chữ số 1–9 + khoảng trắng + chữ (so trên chuỗi đã bỏ dấu, ví dụ "TUA68 N", "HU7 U"; không bắt số nhà, "Block A3", "Lô B2", "KP3"). Lỗi không có chữ số (ví dụ "ĐÂ N") không nhận ra được. `ProcessSearchByCode` (nhánh `CccdCardData`): phát hiện lỗi thì **không gọi** `CheckCccdQrCode`, vẫn điền số CCCD, ngày sinh lên form và vẫn tìm bệnh nhân cũ theo số CCCD (không tìm ra thì giữ dữ liệu CCCD, không đưa số CCCD vào ô Số thẻ BHYT); `SearchPatientByCodeOrQrCode` hiện cảnh báo `HIS_UC_UCPatientRaw_TenDocTuCccdBiLoiKieuGo` (vi/en/my) sau khi form đã điền xong rồi `FocusToPatientName()`. Không đổi hành vi khi quét CCCD bình thường, quét QR thẻ BHYT/VssID. Kèm sửa `HeinGOVManager.CheckCccdQrCode` (xem tài liệu `HIS.Desktop.Plugins.Library.CheckHeinGOV`) |
| 07/12/2026 | hieunv | **Việc TK-579 (BV Nguyễn Tri Phương) — tự chọn công khám khi chỉ có một công khám phù hợp chính sách giá** (mục 2, không có cấu hình, áp dụng mọi viện). Chỉ sửa UC dùng chung `HIS.UC.ServiceRoom`: `UCRoomExamService__Data.cs` (`GetSingleApplicableServiceId` gọi `ServicePatyUtil.GetApplied` theo từng phòng đang chọn; thêm nhánh tự chọn trong `SetDataSourceCboExamService`; `ReselectExamServiceByTime` khi đổi thời gian y lệnh, xóa trống công khám tự chọn nếu không còn phù hợp), `HIS.UC.ServiceRoom.csproj` (tham chiếu `MOS.ServicePaty`). Không sửa giao diện, không sửa backend; build lại `RegisterV2`, `RegisterV3`, `RegisterVaccination` |
| 02/12/2026 | datht2 | **TK-272 (BV Nguyễn Tri Phương) — cảnh báo họ tên bệnh nhân sai bảng mã**, tránh lỗi ký "Xử lý thất bại. Lưu file thất bại." do tên gõ VNI/dấu tổ hợp, ký tự ẩn, khoảng trắng đặc biệt. **Không tự sửa tên** (sửa tự động có thể đổi sai tên, ví dụ Thùy/Thuy/Thụy): người dùng tự xóa và gõ lại. Chỉ sửa UC dùng chung `HIS.UC.UCPatientRaw`: file mới `Base/PatientNameUtil.cs` (`NormalizeName` dùng để so sánh, giống hệt bản backend `MOS.MANAGER.HisPatient.HisPatientUtil`); `CheckPatientName()` hiện cảnh báo cạnh ô (`dxErrorProviderControl`, Warning) khi rời ô họ tên và sau khi tự điền tên (QR, CCCD, thẻ BHYT, tìm bệnh nhân cũ), sửa ô thì bỏ cảnh báo; luật `Valid_PatientName_Control` báo lỗi và không cho lưu khi tên còn sai. Thông báo `HIS_UC_UCPatientRaw_HoTenCoKyTuLaHoacSaiBangMa` (vi/en/my). Backend MOS từ chối tên chưa chuẩn khi tạo/sửa bệnh nhân; script sửa dữ liệu cũ ở `linksoft/database` `HIS_RS/0618.0/104.sql`, `EMR_RS/0117.0/2.sql`. Áp dụng mọi màn dùng `UCPatientRaw` (RegisterV2, RegisterV3, RegisterVaccination) |
| 20/11/2026 | thongdq | **Việc 57978 (BV Nguyễn Tri Phương) — khung BHYT: "Mã" quyết định "Loại"**, cấu hình mới `HIS.Desktop.Plugins.RegisterV2.HeinPatientTypeDecideRightRoute` (mặc định tắt, mục 2). Chỉ sửa UC dùng chung `HIS.UC.UCHeniInfo`: file mới `Design/UCHeinInfo__HeinPatientTypeRoute.cs`; `cboHeinPatientType_Closed` (bật cấu hình → gán Loại theo Mã, không hỏi), `InitializeComboHeinPatientType` (bỏ trống Mã lệch Loại). SQL ở repo `linksoft/database` `HIS_RS/0618.0/99.sql`. Áp dụng mọi màn dùng khung BHYT `UCHeinInfo` |
| 27/10/2026 | vuongnd | **Để trống khu vực khi kiểm tra thẻ BHYT của đợt điều trị cũ** — thêm cấu hình `HIS.Desktop.Plugins.RegisterV2.IsClearLiveAreaWhenCheckHeinCardOldTreatment` (mặc định tắt). Sửa `Config/HisConfigCFG.cs`, `RunV3/UCRegister__CheckHeinGOV.cs` (`ProcessLiveAreaByGovResult`); thêm `UCHeinInfo.SetLiveAreaCode()` (`HIS.UC.UCHeniInfo`, chỉ thêm method). Thiết kế: `docs/B_KyThuat_RegisterV2_DeTrongKhuVucTheBHYT.md` |
| 30/10/2026 | vuongnd | **Để trống khu vực — bổ sung**: cổng BHXH lỗi / mất kết nối / báo thẻ không hợp lệ cũng để trống khu vực (trước đây giữ khu vực cũ; test BN 0026003151 cổng lỗi `RegisToken` nên giữ K1). Gọi thêm ở luồng đọc thẻ KCB (`UCRegister__Load.cs`, overload `CheckTTProcessResultData(HeinCardData)`). Thêm log cho mọi nhánh của `ProcessLiveAreaByGovResult`. Chỉ sửa RegisterV2 |
| 25/08/2026 | khainq | **Cập nhật tiền cùng chi trả / miễn cùng chi trả qua cổng BHYT** (`api/TraCuuCCT/TraCuuTienMCCT`). Tự động gọi sau khi kiểm tra thẻ thành công (luôn chạy, không có cấu hình bật/tắt), kèm nút tra cứu thủ công trên ô lũy kế. Suy ra 3 trường `CO_PAID_ACCUMULATE_AMOUNT` / `PAID_6_MONTH` / `FREE_CO_PAID_TIME`. Thêm ô `txtCoPaidAccumulate` vào group `BHYT (F3)` (hàng mới `y=218`, group 239→263), `ADO/CoPaidMcctADO.cs`, `Design/UCHeinInfo__CoPaidMCCT.cs`, `GetCurrentBhytParam()`, cờ `IsAutoCheck`, 10 câu thông báo vi/en/my (`HIS.UC.UCHeniInfo`); móc `CheckTienMCCT` trong `UCRegister__CheckHeinGOV.cs` + nối delegate trong `UCRegister__SetDelegate.cs` (`RegisterV2`). **Tôn trọng cấu hình `IsNotAutoCheck5Y6M`** — khi bật thì không tự tick checkbox 6 tháng. Đường dẫn API và việc tra cứu tự động đều cố định trong code — tính năng không thêm cấu hình nào. Thiết kế: `docs/B_KyThuat_TraCuuTienMCCT_CungChiTraLuyKe.md` Phần 5 |
| 04/08/2026 | sinhnt | Bổ sung mục **5b — Cấu hình đang áp dụng cho màn hình Tiếp đón 2**: liệt kê 18 khóa cấu hình tài khoản/máy trạm + ~75 khóa cấu hình hệ thống theo 8 nhóm, và 2 cơ chế chi phối đối tượng bệnh nhân nằm ở danh mục phòng tiếp đón (`HIS_RECEPTION_ROOM.DEFAULT_PATIENT_TYPE_ID`, `PATIENT_TYPE_IDS`) — không tra được bằng cách tìm khóa `HIS_CONFIG` |
| 04/08/2026 | sinhnt | **Tự động chuyển đối tượng bệnh nhân sang BHYT** khi bệnh nhân tìm được có thẻ BHYT (áp dụng tất cả viện, KHÔNG có cấu hình bật/tắt). Thêm `RunV3/UCRegister__AutoPatientTypeBhyt.cs` (`ProcessAutoSetPatientTypeBhytByHeinCard` + kiểm tra hiệu lực thẻ + nạp dự phòng vùng BHYT từ dữ liệu thẻ trong SDO), gọi trong `UCRegister.FillDataAfterSearchPatientInUCPatientRaw` — đặt SAU mọi cơ chế đối tượng mặc định và TRƯỚC các hàm nạp thông tin thẻ. Loại trừ đối tượng BHYT/Quân nhân; chỉ chặn khi biết chắc thẻ đã hết hạn; không chuyển được thì giữ nguyên + ghi log. Giữ nguyên cơ chế tự chuyển khi quét QR cho bệnh nhân mới. Tham chiếu `PTTK_XXXXX_Tu_Dong_Chuyen_Doi_Tuong_BHYT_Khi_Co_The.md` |
| 02/06/2026 | huannh | Thêm cấu hình `MOS.HIS_DESKTOP_PLUGINS_REGISTERV2.KEEP_CONTACT_ADDRESS_ON_BHYT_CHECK`: khi = 1 thì giữ nguyên Địa chỉ liên hệ nhân viên đã nhập khi đồng ý cập nhật thông tin theo cổng BHYT; mặc định (≠1) giữ hành vi cũ. Sửa `UCRegister__CheckHeinGOV.cs` (thêm nhánh guard trước khối ghi đè địa chỉ) + đọc config khi mở form trong `UCRegister.cs` |
| 02/06/2026 | huannh | Thêm mục menu In ấn "In gộp dịch vụ khám" (gọi **MPS000515**, gộp tất cả phòng khám của BN). Chỉ hiển thị khi config `HIS.REGISTERV2.PRINT_MERGED_EXAM_SERVICE` = 1. Sửa `Config/HisConfigCFG.cs` (method `IsEnablePrintMergedExamService()` đọc config on-demand), `RunV3/UCRegister__Print.cs` (enum `InGopDvKham` + menu item + `DelegateRunPrinterInGopDichVuKham` gọi `Mps000515PDO`), resource key `Plugin_Register_Title_InGopDichVuKham` (vi/en/my) + `ResourceMessage.Title_InGopDichVuKham`, csproj reference `MPS.Processor.Mps000515.PDO` |

## 5b. Cấu hình đang áp dụng cho màn hình Tiếp đón 2

> Khảo sát 04/08/2026. Nguồn: `RegisterV2/Config/` (HisConfigCFG, AppConfigs, BHXHLoginCFG, GateAndStepCFG) + `Library.RegisterConfig/` (HisConfigCFG, AppConfigs).
> **Chưa bao gồm** cấu hình riêng của các UC nhúng trong màn hình (UCPatientRaw, UCHein, UCOtherServiceReqInfo, UCServiceRoomInfo, AddressCombo) và của các Library gọi kèm (CheckHeinGOV, PrintServiceReq...).
> Cột "Đã xác minh" = đã đọc code xác nhận hành vi trong phiên khảo sát; các key còn lại chỉ liệt kê tên, **không suy đoán hành vi**.

### A. Cấu hình tài khoản / máy trạm — `ConfigApplicationWorker.Get<T>()`

| KEY | Đã xác minh |
|-----|-------------|
| `CONFIG_KEY__DEFAULT_CONFIG_PATIENT_TYPE_CODE` | ✔ Mã đối tượng bệnh nhân mặc định. Che cơ chế đối tượng mặc định của phòng tiếp đón (chỉ khi key này trống mới lấy theo phòng) |
| `CONFIG_KEY__DEFAULT_CONFIG_IS_NOT_REQUIRE_FEE` | |
| `CONFIG_KEY__ALERT_EXPRIED_TIME_HEIN_CARD_BHYT` | |
| `CONFIG_KEY__CHE_DO_IN_PHIEU_DANG_KY_DICH_VU_KHAM_BENH` | |
| `CONFIG_KEY__DANG_KY_TIEP_DON__GOI_BENH_NHAN_BANG_CPA` | |
| `CONFIG_KEY__DANG_KY_TIEP_DON__HIEN_THI_THONG_BAO_TIM_THAY_BN_THEO_THONG_TIN_NHAP` | ✔ Hiện thông báo "tìm được 1 bệnh nhân..." sau khi tìm thấy |
| `CONFIG_KEY__DANG_KY_TIEP_DON__THOI_GIAN_LOAD_DANH_SACH_PHONG_KHAM` | |
| `CONFIG_KEY__FILL_DU_LIEU_TU_DONG_VAO_O_DIA_CHI_BENH_NHAN_CHIP_THE_MAN_HINH_DANG_KY` | ✔ Có tự fill địa chỉ trên thẻ vào ô địa chỉ bệnh nhân hay không |
| `CONFIG_KEY__HIEN_THI_NOI_LAM_VIEC_THEO_DINH_DANG_MAN_HINH_DANG_KY` | |
| `CONFIG_KEY__HIS_DESKTOP__CHANGE_ETHNIC` | |
| `CONFIG_KEY__HIS_DESKTOP__PLUGINS_AUTO_CHECK_HEIN_DATE_TO` | |
| `CONFIG_KEY__HIS_DESKTOP__REGISTER__OWE_TYPE_DEFAULT` | |
| `CONFIG_KEY__HIS_DESKTOP__REGISTER__SHOW_DEPOSIT_SERVICE` | |
| `CONFIG_KEY__HIS_DESKTOP__REGISTER__SHOW_LINE_FIRST_ADDRESS` | |
| `CONFIG_KEY__HIS_DESKTOP__REGISTER__TIME__AUTO___CALL_REGISTER_REQ` | |
| `CONFIG_KEY__INSURANCEEXPERTISE_CHECKHEINCONFIG` | |
| `CONFIG_KEY__IS_USE_HID_SYNC` | |
| `CONFIG_KEY__TIEP_DON_HIEN_THI_THONG_TIN_THEM` | |

### B. Cấu hình hệ thống toàn viện — `HisConfigs.Get<T>()` (bảng `HIS_CONFIG`)

**B1. Đối tượng bệnh nhân**

| KEY | Đã xác minh |
|-----|-------------|
| `MOS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.BHYT` | ✔ Mã đối tượng BHYT — dùng để xác định đối tượng BHYT, không cố định ID trong code |
| `HIS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.BHYT` | ✔ Key dự phòng cùng mục đích (đọc khi key `MOS.*` trống) |
| `MOS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.QN` | ✔ Mã đối tượng Quân nhân |
| `MOS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.KSK` | |
| `HIS.Desktop.Plugins.Register.UsingPatientTypeOfPreviousPatient` | ✔ Bấm "Mới" thì giữ đối tượng của bệnh nhân liền trước thay vì xóa trắng |
| `HIS.DESKTOP.REGISTER__DEFAULT_PATIENT_TYPE_CODE_IS_NOT_REQUIRE_EXAM_FEE` | |
| `HIS_DESKTOP_REGISTER__ROOM_CODES__PATIENT_TYPE` | |
| `MOS.HIS_SERE_SERV.IS_SET_PRIMARY_PATIENT_TYPE` | ✔ Hiện/ẩn ô đối tượng thanh toán chính (phụ thu) |
| `HIS.Desktop.Plugins.RegisterV2.PrimaryPatientTypeByService` | |
| `HIS.Desktop.Plugins.RegisterV2.WarningHeinPatientTypeCode` | |

**B2. Thẻ BHYT / cổng BHXH**

`HIS.Desktop.Plugins.Register.IsCheckHeinCard` (✔ chế độ tự kiểm tra thẻ trên cổng BHXH) · `HIS.CHECK_HEIN_CARD.BHXH.LOGIN.USER_PASS` · `HIS.DESKTOP.REGISTER.HEIN_CARD.NOT_CHECK_EXPIRED.IS_SHOW` · `HIS.Desktop.Plugins.RegisterV2.IsRequiredToUpdateNewBhytCardInCaseOfExpiry` · `HIS.Desktop.Plugins.Register.WarningInvalidCheckHistoryHeinCard` · `HIS.Desktop.Plugins.IsBlockingInvalidBhyt` · `MOS.HIS_PATIENT_TYPE_ALTER.NOT_AUTO_CHECK_5_YEAR_6_MONTH` (✔ không tự tích 5 năm / 6 tháng) · `HIS.UC.UCHein.IS_OBLIGATORY_TRANFER_MEDI_ORG` · `HIS.UC.UCHein.IsTempQN` · `HIS.Desktop.WarningOverExamBhyt` · `HIS.Desktop.Plugins.RegisterV2.WarningOverMonthsTransfer` · `MOS.HIS_DESKTOP_PLUGINS_REGISTERV2.KEEP_CONTACT_ADDRESS_ON_BHYT_CHECK` (mục 2)

**B3. Tuyến / thông tuyến**

`HIS.Desktop.Plugins.Register.IsDefaultRightRouteType` · `HIS.Desktop.Plugins.IsAllowedRouteTypeByDefault` · `HIS.Desktop.Plugins.Register.NotDisplayedRouteTypeOver` · `HIS.Desktop.Plugins.Register.IsNotRequiredRightTypeInCaseOfHavingAreaCode` · `HIS.Desktop.Plugins.Register.IsAutoShowTransferFormInCaseOfAppointment`

**B4. Phòng khám / đăng ký khám / số thứ tự**

`HIS.Desktop.Plugins.Register.IsShowingExamRoomInArea` · `HIS.Desktop.Plugins.Register.IsShowingExamRoomInDepartment` · `HIS.HIS_DESKTOP_REGISTER.EXECUTE_ROOM_CODE.SHOW` · `HIS.Desktop.Plugins.RegisterV2.FocusExecuteRoomOption` · `HIS.Desktop.Plugins.Register.ByPassTextboxRoomCode` · `HIS.Desktop.Plugins.Register.SetDefaultRequestRoomByExamRoomWhenAssigningService` · `HIS.Desktop.Plugins.RegisterV2.IsDefaultTreatmentTypeExam` (✔ mặc định loại điều trị = Khám) · `MOS.HIS_DEPARTMENT.CHECK_ALLOW_TREATMENT_TYPE_ON_REGISTER` (✔ TN-377: combo "Diện ĐT" chỉ hiện diện khoa vào viện cho phép) · `MOS.IS_AUTO_DETECT_RECEIVING_DEPARTMENT_BY_FIRST_EXAM_EXECUTE_ROOM` (✔ TN-377: khoa vào viện là khoa phòng khám đầu tiên) · `MOS.HIS_SERVICE_REQ.NUM_ORDER_ISSUE_OPTION` · `MOS.HIS_SERVICE_REQ.RESERVED_NUM_ORDER` · `HIS.Desktop.Plugins.Register.AutoFocusToSavePrintAfterChoosingExam` · `HIS.IS_AUTO_FILL_DATA_RECENT_SERVICE_ROOM`

**B5. Thông tin bệnh nhân / validate / danh mục mặc định**

`HIS.Desktop.Plugins.RegisterV2.PhoneRequired` · `MOS.HIS_PATIENT.MUST_HAVE_NCS_INFO_FOR_CHILD` (✔ bắt buộc thông tin người nhà với trẻ < 6 tuổi) · `MOS.HIS_PATIENT.CCCD_NUMBER.CHECK_DUPLICATION` · `HIS.DESKTOP.REGISTER.VALIDATE__ETHNIC` · `HIS.DESKTOP.REGISTER.VALIDATE__T_H_X` · `HIS.Desktop.Plugins.Register.HideAddressLevel` · `HIS.Desktop.Plugins.Register.RelativesInforOption` · `HIS.Desktop.Plugins.RegisterV2.EditOldPatientInformationOption` · `HIS.Desktop.Plugins.Register.IsNotAutoFocusOnExistsPatient` · `HIS.Desktop.Plugins.Register.SuggestCardHolderInformationByUsingPhoneNumber` · `HIS.HIS_DESKTOP_REGISTER.VISIBILITY_CONTROL_FOR_TIM` · `MOS.HR.ADDRESS` · `HIS.DESKTOP.VVN_KYC.IS_USING_RECOGNITION` · `RAE.HIS_GENDER_CODE__BASE` · `EXE.HIS_CAREER_CODE__BASE` · `EXE.HIS_CAREER_CODE__UNDER_6_AGE` · `HIS.DESKTOP.REGISTER.HIS_CAREER.CARRER_CODE_HS` · `EXE.ETHNIC_CODE_BASE` · `EXE.NATIONAL_CODE_BASE`

**B6. Kiểm tra trùng / nợ / đơn thuốc / đợt điều trị**

`HIS.Desktop.Plugins.Register.IS_CHECK_EXAM_HISTORY_TODAY` · `HIS.Desktop.Plugins.Register.IsCheckExamination` · `MOS.HIS_TREATMENT.CHECK_PREVIOUS_DEBT_OPTION` · `MOS.HIS_TREATMENT.IS_CHECK_PREVIOUS_DEBT` · `MOS.HIS_TREATMENT.IS_CHECK_PREVIOUS_PRESCRIPTION` · `MOS.HIS_TREATMENT.IS_CHECK_TODAY_FINISH_TREATMENT` · `MOS.HIS_TREATMENT.IS_MANUAL_IN_CODE` · `HIS.Desktop.Plugins.RegisterV2.IsAllowProgramPatientOld` · `MOS.HIS_TREATMENT.GUARANTEE_CONNECTION_INFO` · `HIS.Desktop.Plugins.ExamServiceReqExecute.InHospitalizationReasonRequired`

**B7. In ấn / hóa đơn / tạm ứng**

`EXE.SERVICE_REQUEST_REGISTER.IS_PRINT_AFTER_SAVE` · `EXE.SERVICE_REQUEST_REGISTER.IS_VISIBLE_BILL` · `HIS.REGISTERV2.PRINT_MERGED_EXAM_SERVICE` (mục 7) · `HIS.Desktop.Plugins.Register.AutoCheckPrintExam.PatientTypeCode` · `HIS_RS.HIS_DEPOSIT.DEFAULT_PRICE_FOR_BHYT_OUT_PATIENT`

**B8. Khác**

`HIS.Desktop.Plugins.AutoCheckIcd` · `HIS.Desktop.ApplyRestoreLayout.ModuleLinks` · `HIS.Desktop.FormClosingOption` · `HIS.Desktop.FormClosingOption.ModuleLinkApply` · `HIS.DESKTOP.CALL_PATIENT_CPA.OPTION` · `HIS.IS_DANG_KY_QUA_TONG_DAI`

### C. Cơ chế chi phối đối tượng bệnh nhân KHÔNG phải khóa cấu hình

Tra bằng cách tìm khóa `HIS_CONFIG` sẽ **không thấy** 2 cơ chế sau — chúng nằm ở danh mục **phòng tiếp đón** (`HIS_RECEPTION_ROOM`):

| Cột | Tác dụng |
|-----|----------|
| `DEFAULT_PATIENT_TYPE_ID` | Đối tượng mặc định của phòng tiếp đón — chỉ áp dụng khi cấu hình tài khoản `CONFIG_KEY__DEFAULT_CONFIG_PATIENT_TYPE_CODE` để trống |
| `PATIENT_TYPE_IDS` | Giới hạn danh sách đối tượng hiển thị trong ô Đối tượng của phòng. Đối tượng không nằm trong danh sách thì **không đặt được bằng code** (hàm đặt đối tượng chỉ ghi log rồi bỏ qua) |

## 6. Test Cases

### Tra cứu tiền cùng chi trả (MCCT)

- [ ] `MaKetQua=200`, lũy kế > LIMIT, có đợt vượt ngưỡng → điền đủ 3 trường, TDMC CT = ngày ra viện đợt vượt **lần đầu**
- [ ] `MaKetQua=204` → **giữ nguyên** 3 control, không xóa giá trị đang có
- [ ] Cấu hình `IsNotAutoCheck5Y6M` bật → điền lũy kế và TDMC CT nhưng **không tự tick** checkbox 6 tháng
- [ ] Mã thẻ 11 ký tự → chặn tại client, không gọi cổng
- [ ] Cổng timeout → không treo form, luồng kiểm tra thẻ vẫn hoàn tất bình thường
- [ ] Số cổng khác số trên form → hộp thoại Có/Không; chọn Không thì giữ nguyên
- [ ] `HIS_BHYT_PARAM` không có bản ghi hiệu lực → chỉ điền lũy kế
- [ ] Lũy kế vượt ngưỡng mà TDMC CT trống → bấm Lưu bị chặn kèm cảnh báo
- [ ] Nút tra cứu thủ công trên ô lũy kế hoạt động độc lập với lần gọi tự động
- [ ] Làm mới form → ô lũy kế reset trắng
- [ ] Lưu xong kiểm tra DB: `CO_PAID_ACCUMULATE_AMOUNT` có giá trị


- [ ] Config chưa khởi tạo (không có key) → check cổng + Đồng ý → địa chỉ ghi đè theo cổng (hành vi cũ)
- [ ] Config = 0 → check cổng + Đồng ý → địa chỉ ghi đè theo cổng (hành vi cũ)
- [ ] Config = 1 → nhập địa chỉ liên hệ tay → check cổng + Đồng ý → Tỉnh/Huyện/Xã/Địa chỉ chi tiết **giữ nguyên**; họ tên/ngày sinh/giới tính/BHYT vẫn cập nhật theo cổng
- [ ] Config = 1 → đổi giá trị config khi đang mở form → chỉ có hiệu lực sau khi mở lại màn hình (config đọc lúc mở form)

### Để trống khu vực khi kiểm tra thẻ BHYT của đợt điều trị cũ
- [ ] Config = 1, BN cũ có K1, cổng trả thẻ không có khu vực → ô Khu vực trống; địa chỉ/liên hệ/nơi ĐKBĐ vẫn lấy lại; Lưu thành công, `LIVE_AREA_CODE` rỗng
- [ ] Config = 1, BN cũ K1, cổng trả K2 → ô Khu vực = K2
- [ ] Config = 1, cổng lỗi / không kết nối → ô Khu vực trống (log `resultCode: null`)
- [ ] Config = 1, cổng báo thẻ không tồn tại / sai thông tin → ô Khu vực trống
- [ ] Config = 1, đầu thẻ thuộc whitelist không kiểm tra trên cổng → giữ K1
- [ ] Config = 1, đọc thẻ KCB, BN cũ K1 → xử lý khu vực như gõ số thẻ
- [ ] Config = 1, BN K1 trước đúng tuyến nhờ khu vực → làm trống khu vực → tuyến tính lại theo nơi ĐKBĐ
- [ ] Config = 1, quét QR BHYT / quét CCCD / tự chuyển đối tượng BHYT → như ca đầu
- [ ] Config = 0 hoặc chưa khởi tạo → giữ K1 (hành vi cũ)

### "Mã" quyết định "Loại" ở khung BHYT (việc 57978)
- [ ] Config = 1, quét thẻ có nơi ĐKBĐ 79013 → Mã = 1.1, Loại = Đúng tuyến
- [ ] Config = 1, chọn Mã 2 → Loại = Cấp cứu; Mã 1.3 → Giới thiệu; Mã 1.5 → Hẹn khám; Mã 1.18 → Trái tuyến; không hiện hộp thoại hỏi
- [ ] Config = 1, chọn Mã không khai tuyến (vd 7) → Loại giữ nguyên
- [ ] Config = 1, đổi Loại tay sang loại không có mã khớp → ô Mã trống, phải chọn lại
- [ ] Config = 1, lưu hồ sơ → `HIS_PATIENT_TYPE_ALTER.RIGHT_ROUTE_CODE`, `RIGHT_ROUTE_TYPE_CODE` khớp Mã
- [ ] Config = 0 → chọn Mã lệch Loại vẫn hỏi như cũ
- [ ] Màn khác dùng khung BHYT `UCHeinInfo` (nhập viện, sửa đối tượng…) → như Tiếp đón

### In gộp dịch vụ khám
- [ ] Config `HIS.REGISTERV2.PRINT_MERGED_EXAM_SERVICE` ≠ 1 → mở menu In ấn → KHÔNG có mục "In gộp dịch vụ khám"
- [ ] Config = 1 → mở menu In ấn → có mục "In gộp dịch vụ khám" ngay dưới "In dịch vụ khám", trên "In phiếu yêu cầu khám"
- [ ] Config = 1 → chưa đăng ký khám / đang ở chế độ thêm mới → chọn mục → hiện thông báo "không có dữ liệu đăng ký khám" và dừng
- [ ] Config = 1 → đã đăng ký nhiều phòng khám → chọn mục → phiếu MPS000515 gộp đủ tất cả phòng khám của BN
- [ ] Checkbox "Xem trước" bật → hiện preview; tắt + CheDoInChoCacChucNangTrongPhanMem = 2 → in trực tiếp

### Tự chọn công khám khi chỉ có một công khám phù hợp (việc TK-579)
Dữ liệu thử trên HKPRO: phòng PKNTQ có `02.03` (chính sách giá cho đối tượng 01, 02, 06) và `02.03_DV` (01, 02, 03; đối tượng 03 không áp dụng Chủ nhật).
- [ ] Đối tượng 06 CLS, chọn PKNTQ → ô "Yêu cầu" tự có `02.03`; lưu tiếp đón thành công
- [ ] Đối tượng 03 Dịch vụ, chọn PKNTQ → ô "Yêu cầu" tự có `02.03_DV`
- [ ] Đối tượng 03, đổi thời gian y lệnh sang Chủ nhật → `02.03_DV` không còn áp dụng, ô không tự chọn nó
- [ ] Đối tượng 01 hoặc 02 (cả hai công khám đều phù hợp) → như trước khi sửa: công khám mặc định của phòng nếu có, không thì để trống
- [ ] Phòng chỉ có một công khám → như trước khi sửa
- [ ] Tự chọn xong, người dùng chọn công khám khác rồi đổi thời gian y lệnh → giữ công khám người dùng chọn
- [ ] Danh sách công khám trong ô "Yêu cầu" vẫn đủ các công khám của phòng
- [ ] Tiếp đón ở `RegisterV3`, `RegisterVaccination` vẫn chạy bình thường

## 7. Print — In ấn

| Loại in | PrintTypeCode | MPS / PDO | Ghi chú |
|---------|--------------|-----------|---------|
| In dịch vụ khám (phòng được chọn) | Mps000001 | PrintServiceReqProcessor | Không đổi |
| In gộp dịch vụ khám (tất cả phòng) | Mps000515 | Mps000515PDO | Chỉ khi config `HIS.REGISTERV2.PRINT_MERGED_EXAM_SERVICE` = 1 |
| In phiếu yêu cầu khám | Mps000309 | Mps000309PDO | |
| In thẻ bệnh nhân | Mps000178 | Mps000178PDO | |
| Bảng kiểm trước tiêm chủng | Mps000358 | Mps000358PDO | |
| In biên lai/hóa đơn | Mps000420 | Mps000420PDO | |

**Gọi PDO MPS000515 (In gộp dịch vụ khám):** RegisterV2 gọi
`Mps000515PDO(V_HIS_PATIENT currentPatient, V_HIS_PATIENT_TYPE_ALTER patyAlterBhyt, HIS_TREATMENT treatment, List<V_HIS_SERVICE_REQ> serviceReqs, List<V_HIS_SERE_SERV> sereServs, string gate)`
với `serviceReqs`/`sereServs` = toàn bộ phòng khám BN đã đăng ký lần này (lấy từ `currentHisExamServiceReqResultSDO`, không lọc theo dòng chọn), `gate` = số quầy từ `txtGateNumber`.
