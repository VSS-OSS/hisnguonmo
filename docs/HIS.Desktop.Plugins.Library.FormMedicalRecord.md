# FormMedicalRecord — Tài Liệu Module

## 1. Tổng Quan

| Thông tin | Giá trị |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.Library.FormMedicalRecord |
| Loại | Library plugin (thư viện dùng chung — không có module/màn hình riêng, không đăng ký `[ExtensionOf]`) |
| Mục đích | Dựng menu chọn vỏ bệnh án EMR và gom dữ liệu từ HIS (hành chính, điều trị, DHST, hồ sơ, bệnh án chuyên khoa) rồi đẩy sang vỏ bệnh án điện tử (EMR_MAIN) |
| Lớp chính | `MediRecordMenuPopupProcessor` (menu popup), `Process/MediRecordProcessor` (gom và đẩy dữ liệu) |
| Trạng thái | Bảo trì |

Plugin này không tự mở màn hình. Các plugin nghiệp vụ gọi `MediRecordMenuPopupProcessor` để gắn menu vỏ bệnh án vào right-click hoặc nút bấm; khi người dùng chọn một loại vỏ bệnh án thì `MediRecordProcessor.LoadDataEmr` chạy và mở EMR.

## 2. Quy Trình Nghiệp Vụ

### Luồng chính

```
Plugin nghiệp vụ (BedRoomPartial, ExecuteRoom, AssignService, ...)
  → MediRecordMenuPopupProcessor.InitMenu / InitMenuButton (dựng BarItem theo HIS_EMR_COVER_TYPE)
    → người dùng chọn 1 vỏ bệnh án
      → FormOpenEmr(type, EmrInputADO, maPhieu)
        → MediRecordProcessor.LoadDataEmr(LoaiBenhAnEMR, EmrInputADO, maPhieu)
          → api/HisTreatment/GetForEmr  (1 lần, lấy trọn gói dữ liệu đợt điều trị)
          → dựng HanhChinhBenhNhan, EmrMainADO (ThongTinDieuTri), DHST, HoSo, bệnh án chuyên khoa
          → gọi EMR_MAIN mở vỏ bệnh án
```

Đầu vào là `EmrInputADO`: `Treatment`, `TreatmentId`, `PatientId`, `TreatmentTypeId`, `EmrCoverTypeId`, `lstEmrCoverTypeId`, `roomId`, `DepartmentId`.

### Khối dữ liệu `MediRecordProcessor` dựng

| Khối (region) | Nội dung |
|---|---|
| `HanhChinhBenhNhan` | Mã y tế, mã/tên bệnh nhân, ngày sinh, tuổi, giới tính, nghề nghiệp, dân tộc, ngoại kiều, cha/mẹ, người nhà, địa chỉ, BHYT, CMND/CCCD, nhóm máu và Rh |
| `ThongTinDieuTri` | Thông tin đợt điều trị, khoa, phòng, giường, chẩn đoán, kháng sinh |
| `DHST` / `DauHieuSinhTonMoi` | Dấu hiệu sinh tồn |
| `SoLuuTru, MaYTe` | Số lưu trữ, mã y tế |
| `HoSo` | Hồ sơ bệnh án |
| `Data Benh an` | Hơn 50 loại bệnh án chuyên khoa (nội, ngoại, sản, nhi, mắt, RHM, TMH, YHCT, da liễu, phục hồi chức năng, thận nhân tạo...) |

### Mã y tế

Ghép từ 3 trường của `HIS_TREATMENT`: `IN_TIME`, `IN_CODE`, `IN_CODE_SEED_CODE`.
- Tách `xxx` từ `IN_CODE` (bỏ phần `/IN_CODE_SEED_CODE`); `xxx` ngắn hơn 6 ký tự thì chèn `0` cho đủ 6.
- `mm` = `HEIN_MEDI_ORG_CODE` của `HIS_BRANCH` theo nơi làm việc.
- `yy` = ký tự thứ 3 và 4 của `IN_TIME`.
- Mã y tế = `mm + yy + xxx`. Thiếu một trong 3 trường thì để trống.

### Nhóm máu và Rh (TK-96)

HIS gán thẳng mã danh mục sang vỏ bệnh án:

| Trường vỏ bệnh án | Nguồn HIS |
|---|---|
| `HanhChinhBenhNhan.NhomMau` | `V_HIS_PATIENT.BLOOD_ABO_CODE` (`A`, `B`, `AB`, `O`) |
| `HanhChinhBenhNhan.RH` | `V_HIS_PATIENT.BLOOD_RH_CODE` (`+` hoặc `-`) |

Phiếu bên EMR tự ghép hai giá trị này thành `A+`, `O-`... Phiếu chỉ nhận ra Rh khi chuỗi `RH` chứa dấu `+` hoặc `-`; danh mục `HIS_BLOOD_RH` của HIS đúng là hai mã đó nên không phải quy đổi. Bệnh nhân chưa nhập nhóm máu thì hai trường để trống, phiếu vẫn tạo được.

## 3. EFMODEL Sử Dụng

| Entity | Loại | Mục đích |
|--------|------|----------|
| V_HIS_PATIENT | View | Thông tin hành chính bệnh nhân (địa chỉ, nghề nghiệp, CMND/CCCD, nhóm máu, Rh) |
| HIS_TREATMENT | Table | Đợt điều trị (mã y tế, thời gian vào, chẩn đoán) |
| V_HIS_PATIENT_TYPE_ALTER | View | Thông tin thẻ BHYT |
| HIS_BRANCH | Table | Sở y tế, bệnh viện, mã cơ sở KCB |
| HIS_EMR_COVER_TYPE | Table | Danh mục loại vỏ bệnh án (dựng menu) |
| HIS_MILITARY_RANK | Table | Cấp bậc |
| HIS_DHST | Table | Dấu hiệu sinh tồn |
| V_HIS_DEPARTMENT_TRAN | View | Chuyển khoa |
| V_HIS_SERVICE_REQ / V_HIS_SERE_SERV | View | Yêu cầu và dịch vụ đã thực hiện (CLS, PTTT) |
| V_HIS_EXP_MEST_MEDICINE | View | Thuốc đã xuất |
| V_HIS_TREATMENT_BED_ROOM | View | Giường, buồng |
| HIS_BABY | Table | Thông tin trẻ sơ sinh (sản khoa) |
| SDA_HIDE_CONTROL | Table | Ẩn/hiện control theo cấu hình |

### Quan hệ chính
- `HIS_TREATMENT.PATIENT_ID` → `HIS_PATIENT.ID`; `V_HIS_PATIENT` lấy `PATI.*` nên có sẵn `BLOOD_ABO_CODE`, `BLOOD_RH_CODE`.
- `api/HisTreatment/GetForEmr` trả về `HisTreatmentForEmrSDO` gom sẵn `Patient`, `Treatment`, `PatientTypeAlter`, `Dhst`, `Baby`, `DepartmentTrans`, `ServiceReqs`, `SereServs`, `ExpMestMedicines`.

## 4. UI Layout

Plugin không có màn hình nghiệp vụ. Hai form phụ chỉ phục vụ cấu hình:

| Form | Mục đích |
|------|----------|
| `FromConfig/frmConfigHide` | Cấu hình ẩn control trên vỏ bệnh án |
| `FromConfig/frmPhieu` | Chọn phiếu trong vỏ bệnh án |

Menu popup do `InitMenu` / `InitMenuButton` dựng từ `HIS_EMR_COVER_TYPE`, gắn vào `PopupMenu` và `BarManager` của plugin gọi. Nút cấu hình dùng mã `HIS000025`.

## 5. API Endpoints

| Action | URI | Consumer |
|--------|-----|----------|
| Lấy trọn gói dữ liệu đợt điều trị cho EMR | `api/HisTreatment/GetForEmr` | MosConsumer |
| Cập nhật vỏ bệnh án của đợt điều trị | `api/HisTreatment/UpdateEmrCover` | MosConsumer |
| Bật/tắt loại vỏ bệnh án | `api/HisEmrCoverType/ChangeActive` | MosConsumer |
| Lấy biểu mẫu EMR | `api/HisEmrForm/Get` | MosConsumer |
| Lấy dấu hiệu sinh tồn | `api/HisDhst/Get` | MosConsumer |
| Lấy chuyển khoa | `api/HisDepartmentTran/GetView` | MosConsumer |
| Lấy thông tin BHYT | `api/HisPatientTypeAlter/Get` | MosConsumer |
| Lấy cấu hình EMR | `api/EmrConfig/Get` | EmrConsumer |
| Lấy tài liệu EMR | `api/EmrDocument/GetView` | EmrConsumer |
| Lấy đợt điều trị bên EMR | `api/EmrTreatment/Get` | EmrConsumer |

## 6. Dependencies

### Thư viện ngoài

| DLL | Mục đích |
|-----|----------|
| `EMR_MAIN` (tham chiếu từ `histest\x64\ReferencedAssemblies`) | Lớp `HanhChinhBenhNhan`, `LoaiBenhAnEMR`, mở vỏ bệnh án |
| `EMR.EFMODEL`, `EMR.Filter` | Dữ liệu và filter EMR |
| `MOS.EFMODEL`, `MOS.Filter` | Dữ liệu HIS |
| `IMSys.DbConfig.HIS_RS`, `IMSys.DbConfig.EMR_RS` | Hằng số danh mục |

### Plugin gọi tới thư viện này

`BedRoomPartial`, `ExecuteRoom`, `ExecuteRoomV2`, `ExamServiceReqExecute`, `ExamSpecialist`, `AssignBed`, `AssignService`, `AssignPrescriptionPK`, `AssignPrescriptionYHCT`, `ApprovalExamAnesthesia`, `ServiceReqList`, `HisContactPointList`, `PaanExecuteList`.

### Cấu hình

| Key | Ý nghĩa |
|-----|---------|
| `HIS.Desktop.FormMedicalRecord.IsHideCoverTypeWhenAfterCreate` | Ẩn loại vỏ bệnh án sau khi đã tạo |
| `HIS.Desktop.Plugins.Library.FormMedicalRecord.HospitalizeTimeOption` | Cách lấy thời gian nhập viện |
| `EMR.EMR_DOCUMENT.DULICATE_HIS_CODE.WARNING_OPTION` | Cảnh báo trùng mã tài liệu |
| `HIS.Desktop.Plugins.BedRoomPartial.EmrFormOption` | Tùy chọn biểu mẫu EMR |
| `HIS.Desktop.Plugins.Library.FormMedicalRecord.BeforeAfterSurgeryICDOption` | Chẩn đoán trước và sau phẫu thuật |

## 7. Print

Plugin không in trực tiếp. Việc in và ký số do vỏ bệnh án EMR xử lý.

## 8. Changelog

| Ngày | Người sửa | Mô tả thay đổi |
|------|-----------|-----------------|
| 09/12/2026 | Lê Nguyễn Xuân Huy | TK-96 (Vcong 43259, BV ĐH Y Dược HAGL): gán `HanhChinhBenhNhan.NhomMau` từ `V_HIS_PATIENT.BLOOD_ABO_CODE` và `HanhChinhBenhNhan.RH` từ `V_HIS_PATIENT.BLOOD_RH_CODE` trong `MediRecordProcessor.LoadDataEmr`, để Phiếu gây mê hồi sức (`GMHSDTT32-PLUGINS`) tự có Nhóm máu và Rh |

## 9. Test Cases

### Nhóm máu, Rh sang vỏ bệnh án (TK-96)
- [ ] Bệnh nhân có cả ABO và Rh trên HIS → mở vỏ bệnh án, tạo Phiếu gây mê hồi sức mới → ô Nhóm máu và ô Rh đúng giá trị HIS
- [ ] Bệnh nhân chỉ có ABO, không có Rh → phiếu hiện nhóm ABO, không lỗi
- [ ] Bệnh nhân chỉ có Rh, không có ABO → không lỗi
- [ ] Bệnh nhân chưa có nhóm máu → hai ô để trống, tạo phiếu không lỗi
- [ ] Phiếu khám tiền mê, Bảng kiểm chuẩn bị và bàn giao người bệnh trước phẫu thuật → mở không lỗi

### Luồng chung
- [ ] Right-click trong màn Buồng bệnh → menu vỏ bệnh án hiện đủ loại đang hoạt động
- [ ] Chọn một loại vỏ bệnh án → EMR mở, thông tin hành chính đúng bệnh nhân
- [ ] Mã y tế hiển thị đúng `mm + yy + xxx`; thiếu `IN_CODE` hoặc `IN_CODE_SEED_CODE` thì để trống
- [ ] Bệnh nhân BHYT → số thẻ, nơi đăng ký, ngày hiệu lực đúng
