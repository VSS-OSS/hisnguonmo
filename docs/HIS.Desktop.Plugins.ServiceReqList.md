# HIS.Desktop.Plugins.ServiceReqList — Tai Lieu Module

## 1. Tong Quan

| Thong tin | Gia tri |
|-----------|---------|
| Plugin ID | HIS.Desktop.Plugins.ServiceReqList |
| Loai | Form |
| Muc dich | Danh sach y lenh cua benh nhan dang dieu tri. Loc theo nguoi tao, phong chi dinh, khoa chi dinh, khoa thuc hien, tat ca. |
| Trang thai | Bao tri |

## 2. Quy Trinh Nghiep Vu

### Luong chinh
1. Mo form tu man hinh dieu tri benh nhan
2. Chon bo loc phan loai (Toi tao / Phong chi dinh / Khoa chi dinh / Khoa thuc hien / Tat ca)
3. Hien thi danh sach y lenh theo bo loc
4. Thao tac: xem, sua, xoa, in y lenh

### Cau hinh anh huong
- **MOS.HIS_TREATMENT.RESTRICT_SEARCH_OTHER_DEPARTMENT (GP4)**: Khi bat (=1) va user khong phai admin (IS_ADMIN != 1), an lua chon "Tat ca" khoi dropdown, mac dinh chuyen sang "Toi tao"
- **Filter_Type_For_Treatment_Patient**: Cau hinh gia tri mac dinh cua dropdown bo loc
- **MOS.HIS_SERVICE_REQ.ALLOW_DELETE_BY_SAME_REQUEST_DEPARTMENT** (viec 55703): `= 1` cho phep tai khoan dang lam viec tai khoa chi dinh xoa y lenh do nguoi khac chi dinh (y lenh chua xu ly, chua ky so, chua thanh toan). Khac 1/khong khai bao: giu nguyen quyen xoa cu. Backend (MOS) doc cung key nay de cho phep xoa.
- **MOS.HAS_CONNECTION_EMR**: `= 1` thi xoa theo quy tac cung khoa phai kiem tra van ban ky tren EMR truoc (viec 55703)

## 4. UI Layout

### Hang duoi (chuyen trang, nut in)
Thu tu: chuyen trang (`lciServiceReqPaging`, MinSize 340), Gui lai chi dinh (MinSize 110), cau hinh, In phieu, In don thuoc TH, In phieu chi dinh TH, In tem (F7). Cac o deu co MinSize de man 1366x768 khong bop hang nay; can them nut vao hang duoi thi dat MinSize cho nut moi va kiem tra lai o man 1366x768 (TKT-1236).

### Grid danh sach y lenh
Cac cot hien thi chinh (VisibleIndex): STT, ..., Ma y lenh (8), **Ma vach / SID (9)**, Ma dieu tri (10), Ma BN (11), Ten BN (12), Loai y lenh (13), Phong thuc hien (14), Phong chi dinh (15), Kham chinh (16), Thoi gian y lenh (17), Ngay du tru (18), **Nguoi yeu cau (19)**, **Nguoi thuc hien (20)**, **Thu ky (21)**, Bua an (22), Nam sinh (23), Gui HT cu (24), Thoi gian tao (25), Nguoi tao (26), Thoi gian sua (27), Nguoi sua (28).

Cot **Thu ky** hien thi truc tiep `SECRETARY_USERNAME` tu V_HIS_SERVICE_REQ — Bound column, chi doc, khong cho sua tren luoi, de trong neu y lenh khong co thu ky.

Cot **Ma vach / SID** (`gridColumn_ServiceReq_Barcode`) hien thi truc tiep `BARCODE` cua HIS_SERVICE_REQ — Bound column, chi doc. Day la SID in tren phieu ket qua xet nghiem labconn (mo ta key `MOS.LIS.LABCONN.IS_USING_SID_INSTEAD_OF_SERVICE_REQ_CODE`: "truong SID (truong BARCODE trong HIS_SERVICE_REQ)"), dung de doi chieu phieu labconn voi dung dot y lenh. `BARCODE` da co san trong `filter.ColumnParams` (che do `IsUseGetDynamic`), che do lay ca ban ghi cung tra ve `BARCODE`.

## 5. API Endpoints

| Action | URI | Consumer | Filter |
|--------|-----|----------|--------|
| Lay danh sach y lenh | api/HisServiceReq/GetView | MosConsumer | HisServiceReqViewFilter (da co SECRETARY_USERNAME sau khi cap nhat view) |
| Xoa y lenh | api/HisServiceReq/Delete | MosConsumer | HisServiceReqSDO (Id, RequestRoomId) |
| Kiem tra van ban ky truoc khi xoa cung khoa (viec 55703) | api/EmrDocument/Get (`RequestUriStore.EMR_DOCUMENT_GET`) | EmrConsumer | EmrDocumentFilter.TREATMENT_CODE__EXACT |

## 6. Dependencies

### ACS — Phan quyen
| Ma control | Ten hien thi | Muc dich |
|-----------|-------------|----------|
| HIS000053 | Xoa y lenh giuong | Cho phep xoa y lenh giuong cua tai khoan khac khi loai y lenh la Giuong (`SERVICE_REQ_TYPE.ID__G`) |

Plugin reference `ACS.EFMODEL.dll`. Load quyen qua `GlobalVariables.AcsAuthorizeSDO.ControlInRoles` luu vao co `hasDeleteBedPermission`.

### Dieu kien enable nut "Xoa y lenh" tren grid
Voi `SERVICE_REQ_STT_ID == CXL`, enable khi:
- `accountCanDelete`: loginName la nguoi tao / nguoi chi dinh / admin, **HOAC**
- `bedCanDelete`: loai y lenh la **Giuong (G)** VA tai khoan co quyen **HIS000053**, **HOAC**
- `sameDepartmentCanDelete` (viec 55703): key `ALLOW_DELETE_BY_SAME_REQUEST_DEPARTMENT = 1` VA khoa chi dinh trung khoa cua phong dang lam viec (moi loai y lenh), **HOAC**
- Loai la **Kham (KH)** VA cung khoa chi dinh VA cung phong (yeu cau hoac thuc hien)

Menu chuot phai "Xoa" (1 dong, `DeleteCheck`) va "Xoa tat ca" khi tich nhieu dong (`PopupMenuProcessorCheck`) cung them quy tac cung khoa nhu tren. Logic dung chung o `Base/SameDepartmentDeleteChecker.cs`.

### Xoa theo quy tac cung khoa — kiem tra van ban ky EMR (viec 55703)
Y lenh **chi** xoa duoc nho quy tac cung khoa (tai khoan khong phai nguoi tao / nguoi chi dinh / admin / giuong + HIS000053 / kham cung khoa) thi truoc khi xoa (`frmServiceReqList__Plus__DeleteSameDepartment.cs`, goi o dau `repositoryItemBtnServiceReqDelete_ButtonClick` va `ProcessDataCheckedToDelete`):
- `MOS.HAS_CONNECTION_EMR = 1` thi goi `api/EmrDocument/Get` theo `TREATMENT_CODE__EXACT`, loc van ban chua xoa co `HIS_CODE` chua `SERVICE_REQ_CODE:<ma y lenh>` (ky tu sau ma khong phai chu so).
- Van ban co `SIGNERS` (da co nguoi ky) -> CHAN: "Y lenh ... da duoc ky so ...".
- Van ban chua ky nhung `CREATOR` khac tai khoan dang nhap (khong phai van ban chup `IS_CAPTURE`) -> CHAN: EMR chi cho nguoi tao xoa van ban, neu xoa y lenh se de lai van ban mo coi.
- Khong lay duoc van ban (loi API / mat ket noi) -> CHAN "Khong kiem tra duoc van ban ky".
- Xoa nhieu y lenh: chi can 1 y lenh bi chan la dung ca lan xoa, thong bao liet ke tung y lenh bi chan.
Y lenh co quyen xoa san co giu nguyen luong cu (hoi "da ton tai van ban ky" roi xoa ca van ban). "Chua thanh toan" do Backend kiem tra (HasNoBill/HasNoInvoice/HasNoDeposit/HasNoDebt) nhu truoc.

## 7. Print

### Nut "In KQ tong hop XN" (dropdown btnDropDownPrint)
Menu item thu 4 trong `GeneratePopupMenu()`. Handler `OnClickInKQTongHopXN` (file `frmServiceReqList__Plus__InKQTongHopXN.cs`).

| Loai in | PrintTypeCode | Co che | PDO |
|---------|--------------|--------|-----|
| KQ tong hop xet nghiem | Mps000517 | RichEditorStore.RunPrintTemplate -> DelegateRunPrinterMps000517 -> MpsPrinter.Run | MPS.Processor.Mps000517.PDO.Mps000517PDO(patientTypeAlter, treatment, List\<V_LIS_SAMPLE\>, List\<HIS_SERVICE_REQ\>, List\<V_HIS_TEST_INDEX\>, List\<V_LIS_RESULT\>, List\<V_HIS_TEST_INDEX_RANGE\>, genderId, List\<V_HIS_SERVICE\>, serviceParent) |

Du lieu build PDO (callback `DelegateRunPrinterMps000517`):
- `treatment`: api/HisTreatment/Get theo TREATMENT_ID. `patientTypeAlter`: api/HisPatientTypeAlter/GetLastByTreatmentId.
- `currentServiceReqs`: map tu cac ServiceReqADO da chon (Mapper sang HIS_SERVICE_REQ).
- `currentSamples`: api/LisSample/GetView (LisConsumer) theo tung SERVICE_REQ_CODE__EXACT.
- `lisResults`: api/LisResult/GetView (LisConsumer) theo tung SAMPLE_ID.
- `testIndexs` / `testIndexRanges` / `listService`: BackendDataWorker (cache RAM), loc theo SERVICE_CODE cua ket qua + dich vu cha.
- `genderId`: TDL_PATIENT_GENDER_ID cua y lenh. `serviceParent`: null (in da mau, processor tu gom theo mau).
- PreviewType theo `ConfigApplications.CheDoInChoCacChucNangTrongPhanMem` (==2: PrintNow, khac: Show + EMR InputADO).

Quy trinh kiem tra truoc khi in (4 buoc):
1. Phai co y lenh **xet nghiem** (`HIS_SERVICE_REQ_TYPE.ID__XN`) duoc tich chon — neu khong -> canh bao `ChuaChonYLenhXetNghiem`.
2. Cac y lenh da chon phai cung 1 benh nhan (`TDL_PATIENT_ID` distinct <= 1) — kiem tra tren object trong bo nho, khong goi API. Neu khac -> canh bao `CacYLenhKhongCungBenhNhan`.
3. Goi `api/LisSample/GetView` (LisConsumer) loc theo tung `SERVICE_REQ_CODE__EXACT`; neu con mau co `RESULT_TIME == null` -> canh bao `CoXetNghiemChuaCoKetQua` (liet ke ma y lenh + phong thuc hien).
4. Dat tat ca -> goi bieu in Mps000517.

## 8. Changelog

| Ngay | Nguoi sua | Mo ta thay doi |
|------|-----------|-----------------|
| 18/12/2026 | datht2 | TKT-1236 (BV Xuyen A Duc Hoa): man hinh 1366x768 thanh chuyen trang (`ucPaging1`) o hang duoi bi thanh cuon ngang rieng cua UcPaging che mat nua duoi, kho bam. Nguyen nhan: viec 57990 chen nut "Gui lai chi dinh" (`lciResendIntegration`, 170) vao hang duoi, o chuyen trang con 290 va khi man hep bi co duoi muc toi thieu cua UcPaging (~280 + nhan "1 - 10/10"). Sua `frmServiceReqList.Designer.cs`: `lciServiceReqPaging` MinSize 104 -> 340 (Size 290 -> 340); nut "Gui lai chi dinh" 170 -> 120 (MinSize 110); 5 nut con lai (cau hinh, In phieu, In don thuoc TH, In phieu chi dinh TH, In tem) dat MinSize bang Size hien tai, MaxSize cao 28, SizeConstraintsType Custom. Man hep thi cot ben phai (thong tin y lenh, chi tiet dich vu) co lai thay vi hang duoi; hep qua nua thi LayoutControl hien thanh cuon ngang chung o day form, khong che hang chuyen trang. Khong sua code, backend, DB. |
| 17/11/2026 | datht2 | Viec 57949 (BV Nguyen Tri Phuong): them cot "Ma vach / SID" (`gridColumn_ServiceReq_Barcode`, FieldName `BARCODE`) ngay sau cot "Ma y lenh" trong luoi danh sach y lenh, de doi chieu SID in tren phieu ket qua labconn voi dung dot y lenh. Bound column, chi doc, dung chung `repositoryItemTextEdit` voi cot ma y lenh (click van nap chi tiet dong). VisibleIndex cac cot phia sau day len 1. Tieu de 3 ngon ngu vi/en/my, gan trong `SetCaptionByLanguageKey`. Khong sua `filter.ColumnParams` vi `BARCODE` da co san. Khong dung backend, DB. |
| 28/11/2026 | huannh | Viec 48132 (BV Nguyen Thi Thap): khi bat key `HIS.Desktop.Plugins.AssignPrescription.IsAllowOddConvertUnitAmount` = 1, cot "So luong quy doi" (`CONVERT_AMOUNT`) cua chi tiet don lam tron R4 (6 - so chu so phan nguyen cua ty le quy doi) qua helper `ListMedicineADO.RoundConvertAmount48132` -> hien 190 lit thay vi 190,0003. Cot so luong don vi goc (kg/chai) giu nguyen. Key tat: nhu cu. |
| 06/10/2026 | dangth2 | Viec 55703 (BV Nguyen Tri Phuong): cho phep nguoi cung khoa chi dinh xoa y lenh do nguoi khac chi dinh, bat bang key `MOS.HIS_SERVICE_REQ.ALLOW_DELETE_BY_SAME_REQUEST_DEPARTMENT = 1` (mac dinh tat, giu nguyen nhu cu). Them quy tac cung khoa vao 3 duong xoa: nut Xoa tren luoi (`gridViewServiceReq_CustomRowCellEdit`), menu chuot phai 1 dong (`DeleteCheck`), "Xoa tat ca" khi tich nhieu dong (`PopupMenuProcessorCheck`). Y lenh chi xoa duoc nho quy tac nay phai qua kiem tra van ban EMR (chan neu da ky so / van ban chua ky do nguoi khac tao / khong lay duoc EMR) — file moi `frmServiceReqList__Plus__DeleteSameDepartment.cs`, `Base/SameDepartmentDeleteChecker.cs`; `HisConfigCFG` doc them `MOS.HAS_CONNECTION_EMR`; `RequestUriStore.EMR_DOCUMENT_GET`; 4 thong bao moi `XoaCungKhoa*` (vi/en/my). Can Backend MOS ban co cung key (HisServiceReqTruncateCheck.IsAllow) — Backend cu van chan "Du lieu do nguoi dung khac tao ra". |
| 21/09/2026 | sinhnt | Viec 3352 (PT-56263): cot "Ngay du tru" (`USE_TIME_STR`) hien them gio phut theo quy uoc `USE_TIME % 1000000 != 0` (helper `FormatUseTimeDisplay`); them `gridViewServiceReq_CustomColumnSort` so theo so `USE_TIME` + `gridColumn12.SortMode = Custom`, noi Width 100 -> 115. Sua loi CO SAN o key in: `dicParam.Add("USE_TIME", ... currentServiceReqPrint.USE_TIME.Value)` nem loi voi y lenh KHONG du tru (USE_TIME null) khien cac key in phia sau (START_TIME_STR...) khong duoc them — doi sang `?? 0`; bo sung key moi `USE_TIME_STR` dang "dd/MM/yyyy HH:mm" cho mau in can gio du tru. |
| 11/08/2026 | nampp | **Bo sung config gate**: them key `MOS.HIS_TREATMENT.EMERGENCY_CLASSIFY_COLUMN` vao `HisConfigCFG.cs` (+ `IsEmergencyClassifyColumnEnabled`). `= 1` chay cach hien thi moi (nhan mau tren tieu de nhom, khong to mau chu toan luoi); khac `1`/khong khai bao thi GIU NGUYEN Y HET code cu (mau cap cuu to ForeColor toan luoi va uu tien hon mau cam don thuoc tam, khong doi caption nhom). `ApplyEmergencyClassifyBadge` return ngay truoc moi lenh ghi khi key tat; clamp mau 0-255 chi ap dung khi key bat. |
| 11/08/2026 | nampp | PTTK phan loai cap cuu: GO nhanh to ForeColor TOAN LUOI theo muc phan loai cap cuu trong `gridViewServiceReq_RowCellStyle` -> don thuoc tam (`IS_TEMPORARY_PRES`) hien thi lai mau cam. Muc phan loai chuyen thanh NHAN CO MAU tren tieu de nhom "Thong tin chung" (`ApplyEmergencyClassifyBadge`: AppearanceCaption BackColor/BackColor2 = mau muc, ForeColor tuong phan, in dam; khoi phuc caption goc khi BN khong co muc) — form chi co 1 benh nhan nen KHONG dung cot rieng (moi dong se lap cung gia tri). `InitEmergencyClassifyColor` lay them `PATIENT_CLASSIFY_NAME` + clamp mau 0-255. |
| 16/04/2026 | phuongnm | Fix default filter fallback: khi GP4 loai bo "Tat ca", mac dinh chuyen sang "Toi tao" (ID=0) thay vi "Khoa chi dinh" (ID=2) |
| 22/04/2026 | tuanln | Them cot "Thu ky" (SECRETARY_USERNAME) canh cot "Nguoi thuc hien" trong grid danh sach y lenh — bound column, chi doc, hien thi ten day du thu ky (trong neu khong co). VisibleIndex cac cot phia sau da duoc day len 1. Resources da cap nhat cho 3 ngon ngu vi/en/my. |
| 22/05/2026 | dangth2 | Viec 44693 (Tai lieu 2671): Bo sung dieu kien enable nut "Xoa y lenh" trong `frmServiceReqList.cs:gridViewServiceReq_CustomRowCellEdit` — neu loai y lenh la Giuong VA tai khoan co quyen HIS000053 thi enable. Cac truong hop khac giu nguyen. Them `Base/ControlCode.cs`, field `hasDeleteBedPermission`, method `LoadDeleteBedPermission()`. Reference `ACS.EFMODEL.dll`. |
| 24/06/2026 | huannh | B.4.2: Them nut "In KQ tong hop XN" vao dropdown `btnDropDownPrint` (`GeneratePopupMenu`). Them partial `frmServiceReqList__Plus__InKQTongHopXN.cs` voi 4 buoc kiem tra (chon y lenh XN, cung benh nhan, kiem tra V_LIS_SAMPLE.RESULT_TIME qua `api/LisSample/GetView`) truoc khi goi bieu in Mps000517. Them reference LIS.EFMODEL, LIS.Filter; URI `LIS_SAMPLE_GETVIEW`; 3 message (vi/en/my). |
| 30/06/2026 | huannh | Hoan thien in Mps000517: build day du Mps000517PDO trong `DelegateRunPrinterMps000517` (load treatment, patientTypeAlter, V_LIS_SAMPLE, V_LIS_RESULT, test index/range/service) va goi `MpsPrinter.Run` (PreviewType theo cau hinh). Them reference `MPS.Processor.Mps000517.PDO`. |
| 01/07/2026 | huannh | YC4: Them cot "So Serial" (`gridColumnSerialNumber`, FieldName `SERIAL_NUMBER`) vao cuoi grid chi tiet thuoc/vat tu `grdViewSereServServiceReq`, chi hien thi khi xem y lenh loai Don dieu tri (`ID__DONDT`) hoac Don tu truc (`ID__DONTT`). Them property `SERIAL_NUMBER` vao `ADO/ListMedicineADO.cs`. Bo sung `SERIAL_NUMBER` vao GroupBy khi gom vat tu trong `FillDataGridDetail` (tu `api/HisExpMestMaterial/Get`) → moi dong vat tu ung dung 1 serial, khong gop sai. Toggle `gridColumnSerialNumber.Visible` theo loai y lenh truoc khi bind (an cho loai OT). Resources cap nhat 3 ngon ngu vi/en/my. |

## 9. Test Cases

### Cot Ma vach / SID — viec 57949
- [ ] Mo "Danh sach y lenh", chon benh nhan co nhieu y lenh xet nghiem -> cot "Ma vach / SID" nam ngay sau cot "Ma y lenh", co gia tri cho cac y lenh xet nghiem
- [ ] Gia tri trung SID in tren phieu ket qua labconn cua dung dot
- [ ] Chay ca 2 che do `IsUseGetDynamic` bat/tat -> cot deu co du lieu
- [ ] Doi ngon ngu sang tieng Anh -> tieu de cot "Barcode / SID"
- [ ] Nguoi dung da luu bo cuc luoi cu (`ModuleDesign\HIS.Desktop.Plugins.ServiceReqList\*.xml`) -> kiem tra cot moi co hien khong

### Xoa y lenh cung khoa — viec 55703
- [ ] Key tat (rong/0): nut Xoa, menu Xoa giu nguyen nhu cu (y lenh nguoi khac chi dinh thi tat)
- [ ] Key = 1, y lenh nguoi khac chi dinh, cung khoa voi phong dang lam viec, chua xu ly -> nut Xoa BAT, menu chuot phai co "Xoa", tich nhieu dong co "Xoa tat ca"
- [ ] Key = 1, y lenh khoa khac / dang xu ly / hoan thanh / dang muon the -> nut Xoa TAT
- [ ] Xoa y lenh cung khoa chua co van ban EMR -> hoi xac nhan -> xoa thanh cong (Backend ban moi)
- [ ] Y lenh da ky so tren EMR -> chan, thong bao ma y lenh + ten van ban + nguoi ky, KHONG goi api xoa
- [ ] Y lenh co van ban chua ky do nguoi khac tao -> chan, thong bao tai khoan tao van ban
- [ ] Y lenh co van ban chua ky do chinh minh tao -> xoa duoc ca y lenh lan van ban
- [ ] EMR loi / mat ket noi -> chan "Khong kiem tra duoc van ban ky"
- [ ] Xoa nhieu y lenh, co 1 y lenh da ky -> dung ca lan xoa, thong bao liet ke dung y lenh da ky
- [ ] Y lenh da thanh toan / tam ung -> Backend chan nhu cu
- [ ] Hoi quy: nguoi tao / nguoi chi dinh / admin xoa y lenh cua minh nhu cu (ke ca y lenh co van ban ky)
- [ ] Backend cu (chua co key) -> thong bao "Du lieu do nguoi dung khac tao ra, khong cho phep xoa", y lenh con nguyen
