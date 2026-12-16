# Lấy code, build và chạy HIS trên hệ thống HKPRO

Toàn bộ mã nguồn nằm trên GitLab **https://gitlab.hkpro.vn/linksoft**. Trên máy, đặt code trong **`D:\linksoft\code`**: mỗi nhóm GitLab là một thư mục, mỗi repo clone vào đúng đường dẫn như trên GitLab.

**Người mới làm theo thứ tự:**

1. Chuẩn bị máy: cài phần mềm, đăng nhập GitLab đổi mật khẩu, cấu hình Git, cài DevExpress (mục 2).
2. Lấy 5 repo để chạy HIS (mục 3).
3. Ghi cấu hình địa chỉ API (mục 7).
4. Mở kết nối tới HKPRO (mục 5), rồi chạy `HIS.exe` (mục 8). **Chưa cần build**: thư mục chạy đã có sẵn bản dựng.
5. Khi bắt đầu sửa code: build đầy đủ một lần (mục 9), sau đó mỗi lần sửa chỉ build project của mình.
6. Dùng Claude Code để code: cách mở và cách viết yêu cầu ở mục 13.
7. Phát hành bản cho viện và cài đặt, nâng cấp ở viện bằng HisSetup: mục 14 (người phát hành, người triển khai).

## 1. Bố cục `D:\linksoft\code`

```
D:\linksoft\code\                       = gitlab.hkpro.vn/linksoft
├── frontend\
│   ├── hisnguonmo\     ★ mã nguồn HIS Desktop (plugin, UC, mẫu in MPS)
│   ├── lib\            ★ thư viện dựng sẵn (DLL)
│   ├── common\         ★ thư viện dùng chung
│   ├── yte\            desktop-chc, desktop-test, tools, web
│   └── ...             các repo frontend khác
├── backend\            mã nguồn API: mos, acs, emr, sda, sar, fss, mch, lis, ...
├── report\
│   ├── mrs\            ★ báo cáo MRS
│   └── ...
├── service\            dịch vụ: emr.signprocessor, toolkitcccd, wcfcccd, ...
├── test\
│   └── histest\        ★ thư mục chạy HIS (x64)
├── tools\              gencode, dev-tools, his-setup (bộ cài HIS và script phát hành, mục 14)
├── database\           script cập nhật CSDL theo từng hệ, IMSys.DbConfig (hằng số trạng thái, loại phiếu)
└── document\           tài liệu
```

★ là **5 repo cần để build và chạy HIS**: lấy trước. Các repo khác lấy khi cần, vào đúng thư mục nhóm.

**Danh sách repo theo nhóm**

| Nhóm | Repo |
|---|---|
| `frontend` | card, common, common-legacy, cpi, das, dhs, dkk, ehr, fe-common, fin, giaoban, his, his4, hisnguonmo, imp, kt, kxn, lib, library, lis, mobile, outsource, school, slgiaoban, sockettest, the, tlk, usercontrol, vgt, vtq |
| `frontend/yte` | desktop-chc, desktop-test, tools, web |
| `backend` | acs, acscore, agm, aos, aup, bank, bet, bgw, bos, ccs, cdd, cer, chs, ckt, cms, cos, cpi, cpi_20190708, cpi_new, cps, crm, css, ctt, dbd, dbs, dkk, dkk_new, dll, dms, dss, dws, ehr, eis, emr, emr_v1.77, esq, ets, fgw, fin, fss, hce, hgd, hid, his.desktop.plugins.imphismedistockmety, hsk, hsm, htc, hxt, ifb, inventec.backend, inventec.core, inventec.desktop.core, inventec.netcore, inventec.token, kdt, kgw, ktm, lis, lis.parserinstance, lis_v1.11, lis_v1.7, lms, loc, log, logcore, mch, mos, mos_v1.136, mos_v2.6.2, mpi, msg, msgcore, netcoretemplate, nms, otp, pac, pbs, pgw, plt, pms, pss, rdcache, sar, scn, sda, sda_1.32, sdt, search, service, sms, tcg, tdt, the, ths, tig, tmt, tos, tts, tyt, uas, vdt, vms, vps, vsk, vtq, vva, vxb, vxk, xdt, ydt, ytt, ytt_v1.1.0 |
| `report` | cps, cpsv2, crs, crsv2, fps, frd, mps, mpsv3, mrs, mrs-legacy, mrsv2, qcs, tableau, xml |
| `service` | card, dataextractiontool, emr.signprocessor, his.assignprescription, his.connectemr, log_vplus, pgw, toolkitcccd, wcfcccd |
| `test` | histest |
| `tools` | dev-tools, gencode, his-setup |
| (thẳng dưới `linksoft`) | database, document |

Các hệ đang chạy ở HKPRO: `backend/acs`, `backend/emr`, `backend/fss`, `backend/mch`, `backend/mos`, `backend/sar`, `backend/sda`.

## 2. Chuẩn bị máy

**Phần mềm:**
- Git for Windows.
- **Visual Studio 2019** (có MSBuild) và .NET Framework 4.5 targeting pack: dùng để code, build, debug. Script build ưu tiên MSBuild của VS 2019.
- **DevExpress 15.2.9**: cài sau khi đã có tài khoản và cấu hình Git (cuối mục này).

**DevExpress 15.2 và Visual Studio:** DevExpress 15.2 chỉ tích hợp vào Visual Studio 2010–2015. Với VS 2019, build và chạy bình thường, vì DLL DevExpress có sẵn trong `test\histest\x64\ReferencedAssemblies`. Nhưng **mở form trong designer** có thể thiếu toolbox DevExpress hoặc thỉnh thoảng lỗi hiển thị. Ai thường xuyên sửa giao diện bằng designer mà gặp lỗi này thì cài thêm **Visual Studio 2015** (cài song song với VS 2019 được) và chỉ dùng VS 2015 để mở designer. Không dùng VS 2017: không hơn VS 2019 ở chỗ nào, mà đã hết được Microsoft hỗ trợ.

**Tài khoản GitLab:** mỗi người một tài khoản, đã có quyền Developer trong nhóm `linksoft`. Đăng nhập lần đầu tại https://gitlab.hkpro.vn, GitLab sẽ bắt đổi mật khẩu. Sau đó, lần clone đầu tiên Git sẽ hỏi tên đăng nhập và mật khẩu mới.

| Họ tên | Tên đăng nhập | Mật khẩu ban đầu |
|---|---|---|
| Trần Minh Công | `ls_tranminhcong` | `9dPcpHuDzkrYy8jbiseN` |
| Đặng Khánh Duy | `ls_dangkhanhduy` | `aE9CRwCkNwPlTntnvpPQ` |
| Huỳnh Thành Đạt | `ls_huynhthanhdat` | `c7A2JbtRowvEbwAgPf2D` |
| Đỗ Văn Đạt | `ls_dovandat` | `YtAcIxwFVLVVw1chlcdv` |
| Hoàng Minh Đức | `ls_hoangminhduc` | `AKoQQRVAfzKr2mRwE4Ai` |
| Ngô Quang Hùng | `ls_ngoquanghung` | `m0QWMrfTqOu0e9146xJp` |
| Lê Nguyễn Xuân Huy | `ls_lenguyenxuanhuy` | `d8AlAGGp1kHHncSMVK2w` |
| Nguyễn Lê Minh Khôi | `ls_nguyenleminhkhoi` | `h4LlA31ikmOnjUg9epqK` |
| Lê Chí Linh | `ls_lechilinh` | `jNMht5ttOniU2KdnWoAr` |
| Bùi Hùng Phương | `ls_buihungphuong` | `Aa6OxxFAyFdNIzle7inO` |
| Huỳnh Trấn Tâm | `ls_huynhtrantam` | `sfANzSqWk6RdbucGR7mQ` |
| Lưu Ngọc Thảo | `ls_luungocthao` | `CWsiDUkgFwVkWlRxrdWP` |
| Đặng Quốc Thông | `ls_dangquocthong` | `79C0JcIqJOUOTJz0YxAJ` |

**Cấu hình Git** (chạy một lần):

```bash
git config --global core.longpaths true
```

```bash
git config --global http.postBuffer 1048576000
```

- `core.longpaths`: một số repo có đường dẫn dài hơn 260 ký tự.
- `http.postBuffer`: cần khi push file lớn.

**Cài DevExpress 15.2.9:** lấy repo `tools/dev-tools`, giải nén `D:\linksoft\code\tools\dev-tools\DevExpress 15.2.9.rar` rồi chạy bộ cài.

```bash
git clone https://gitlab.hkpro.vn/linksoft/tools/dev-tools.git D:\linksoft\code\tools\dev-tools
```

## 3. Lấy 5 repo để chạy HIS

Chạy trong PowerShell. Repo `lib` và `histest` khá lớn (vài GB), lần đầu mất khá lâu.

```bash
git clone -b release https://gitlab.hkpro.vn/linksoft/frontend/hisnguonmo.git D:\linksoft\code\frontend\hisnguonmo
```

```bash
git clone -b develop https://gitlab.hkpro.vn/linksoft/frontend/lib.git D:\linksoft\code\frontend\lib
```

```bash
git clone -b test https://gitlab.hkpro.vn/linksoft/test/histest.git D:\linksoft\code\test\histest
```

```bash
git clone -b release https://gitlab.hkpro.vn/linksoft/frontend/common.git D:\linksoft\code\frontend\common
```

```bash
git clone -b release https://gitlab.hkpro.vn/linksoft/report/mrs.git D:\linksoft\code\report\mrs
```

**Repo khác** (lấy khi cần), cùng một mẫu:

```
git clone https://gitlab.hkpro.vn/linksoft/<nhóm>/<repo>.git D:\linksoft\code\<nhóm>\<repo>
```

Ví dụ:

```bash
git clone https://gitlab.hkpro.vn/linksoft/backend/mos.git D:\linksoft\code\backend\mos
```

**Cập nhật code mới:** vào thư mục repo rồi chạy `git pull`. Riêng `test\histest` (thư mục chạy, có cấu hình và DLL build trên máy mình): chạy `git checkout -- x64` rồi `git pull`, sau đó chạy lại cấu hình (mục 7) và build (mục 9) nếu cần.

## 4. Hệ thống HKPRO

| Máy | IP nội bộ | Vai trò | Vào từ ngoài |
|---|---|---|---|
| DB | `192.168.1.11` | Oracle Linux, Oracle 12.1.0.2, SID `orcl`, cổng `1521` | SSH `160.250.26.174` cổng `22222` |
| APP | `192.168.1.12` | Windows, chạy API | Remote Desktop `160.250.26.174:33892` |

**Tài khoản máy chủ:**

| Dùng cho | Tài khoản | Mật khẩu |
|---|---|---|
| SSH vào máy DB (cũng là tài khoản của kết nối ở mục 5) | `root` | `OracleLinux@@$$890` |
| Hệ điều hành máy DB, người dùng chạy Oracle | `oracle` | `Linux##8899Aa@` |
| Oracle quản trị (`sys as sysdba`) | `sys` | `orcl` |
| Remote Desktop vào máy APP | `administrator` | `Win6688#@!qaz` |

**Xem log API:** API chạy trên máy APP. Vào máy APP bằng Remote Desktop: mở `mstsc`, Computer `160.250.26.174:33892`, User name `administrator`, mật khẩu `Win6688#@!qaz`.

**Lệnh dòng lệnh vào DB** (khi kết nối ở mục 5 đang mở), dùng được cho cả Claude Code trên máy:

```bash
sqlplus HIS_RS/HIS_RS@"(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.168.1.11)(PORT=1521))(CONNECT_DATA=(SID=orcl)))"
```

Lệnh SSH vào thẳng máy DB (xem log Oracle, dung lượng đĩa...):

```bash
ssh -p 22222 root@160.250.26.174
```

Khi hỏi mật khẩu, nhập `OracleLinux@@$$890`. Vào Oracle bằng quyền quản trị (trên máy DB): `su - oracle` rồi `sqlplus sys/orcl as sysdba`.

**Cổng API trên máy APP:**

| Dịch vụ | Cổng |
|---|---|
| ACS | 1401 |
| MOS | 1408 |
| FSS (lưu file) | 1405 |
| SAR | 1409 |
| SDA | 1410 |
| MRS | 1411 |
| EMR ký số | 1415 |
| WS vỏ bệnh án (lưu/lấy file ảnh) | 1430 |
| MCH | 1450 |
| MOS_PACS | 1508 |
| DMS (kết xuất HL7 của vỏ bệnh án, khóa `URL` trong `Integrate\EMR\MedilinkHL7Server.exe.config`) | 8202 |
| MongoDB (nhật ký thao tác vỏ bệnh án) | 27017 |
| MRS web (trang báo cáo) | 6770 |

## 5. Kết nối tới HKPRO

Máy DB và máy APP nằm sau tường lửa, từ ngoài không vào thẳng được. Máy mình nối tới hai máy đó qua SSH (SSH tunnel). Khi kết nối đang mở, trên máy mình có hai địa chỉ ứng với hai máy chủ: giống địa chỉ máy chủ, chỉ đổi `192` thành `127`, cổng giữ nguyên.

| Máy chủ | Địa chỉ trên máy mình | Cổng |
|---|---|---|
| DB `192.168.1.11` | **`127.168.1.11`** | `1521` |
| APP `192.168.1.12` | **`127.168.1.12`** | `1401`, `1405`, `1408`, `1409`, `1410`, `1411`, `1415`, `1430`, `1450`, `1508`, `8202`, `27017`, `6770` |

Mọi cấu hình trong tài liệu này dùng hai địa chỉ đó. Hai địa chỉ này không trùng với `127.0.0.1`, nên không vướng Oracle hay phần mềm khác cài trên máy.

Trang báo cáo MRS mở tại `http://127.168.1.12:6770`.

Kết nối phải mở suốt lúc chạy HIS, vào DB hay gọi API. Chọn một trong hai cách.

### Cách 1: chạy file có sẵn (không gõ mật khẩu)

Bấm đúp `D:\linksoft\code\frontend\hisnguonmo\build\ssh-hkpro.cmd`, hoặc chạy trong `D:\linksoft\code\frontend\hisnguonmo`:

```bash
build\ssh-hkpro.cmd
```

Cửa sổ **SSH HKPRO** hiện danh sách cổng và trạng thái:

| Dòng trạng thái | Ý nghĩa | Việc cần làm |
|---|---|---|
| `■ ĐÃ KẾT NỐI` (xanh) | Đã nối tới HKPRO | Thu nhỏ cửa sổ, giữ nó trong lúc làm việc |
| `■ ĐÃ CÓ KẾT NỐI ĐANG CHẠY` (vàng) | Máy đang có một kết nối khác | Không cần mở thêm |
| `■ KẾT NỐI ĐÃ NGẮT` (đỏ) | Rớt mạng hoặc đăng nhập lỗi | Kiểm tra mạng rồi chạy lại file |

Đóng cửa sổ hoặc bấm `Ctrl+C` là ngắt kết nối. File dùng lệnh `ssh` có sẵn của Windows 10/11, không cần cài thêm gì.

### Cách 2: gõ lệnh `ssh` (nhập mật khẩu)

Dùng khi muốn tự chạy lệnh trong terminal. Chạy trong PowerShell, khi được hỏi `password:` thì nhập `OracleLinux@@$$890` (lúc gõ không hiện ký tự). Lần đầu sẽ hỏi xác nhận máy chủ, gõ `yes`.

```bash
ssh -p 22222 -N -o ServerAliveInterval=30 -L 127.168.1.11:1521:192.168.1.11:1521 -L 127.168.1.12:1401:192.168.1.12:1401 -L 127.168.1.12:1405:192.168.1.12:1405 -L 127.168.1.12:1408:192.168.1.12:1408 -L 127.168.1.12:1409:192.168.1.12:1409 -L 127.168.1.12:1410:192.168.1.12:1410 -L 127.168.1.12:1411:192.168.1.12:1411 -L 127.168.1.12:1415:192.168.1.12:1415 -L 127.168.1.12:1430:192.168.1.12:1430 -L 127.168.1.12:1450:192.168.1.12:1450 -L 127.168.1.12:1508:192.168.1.12:1508 -L 127.168.1.12:8202:192.168.1.12:8202 -L 127.168.1.12:27017:192.168.1.12:27017 -L 127.168.1.12:6770:192.168.1.12:6770 root@160.250.26.174
```

Nhập mật khẩu xong, cửa sổ đứng yên và không hiện gì thêm: đó là đã kết nối, không phải bị treo. Giữ nguyên cửa sổ trong lúc làm việc.

Ai quen PuTTY hoặc MobaXterm thì khai các cổng trong bảng trên vào mục Tunnels của phiên kết nối (máy chủ `160.250.26.174`, cổng `22222`, tài khoản `root`).

## 6. Kết nối DB (SQL Developer)

| Ô | Giá trị |
|---|---|
| Hostname | `127.168.1.11` |
| Port | `1521` |
| SID | `orcl` |
| Username / Password | Tên schema / mật khẩu trùng tên schema, ví dụ `HIS_RS` / `HIS_RS` |

Schema đang có dữ liệu: `HIS_RS`, `ACS_RS`, `SDA_RS`, `SAR_RS`, `EMR_RS`, `EMR_FINAL`.
Schema rỗng hoặc chưa có: `LIS_RS`, `QCS_RS`, `MCH_RS`, `HTC_RS`, `TYT_RS`.

`EMR_RS` và `EMR_FINAL` là hai hệ khác nhau, đừng nhầm:
- `EMR_RS`: ký số văn bản (API EMR ở `127.168.1.12:1415`).
- `EMR_FINAL`: dữ liệu vỏ bệnh án và các phiếu (phiếu chăm sóc, phiếu theo dõi...), đọc ghi bởi phần mềm vỏ bệnh án (`Integrate\EMR`). Trong `EMR_RS` cũng có các bảng phiếu cùng tên nhưng rỗng, dữ liệu thật nằm ở `EMR_FINAL`.

### Tạo bảng, thêm cột: chạy ở cả hai nơi

Hiện đang dùng song song hai môi trường DB. Khi tạo bảng hoặc thêm cột mới, chạy cùng một script (trong repo `database`) trên cả hai nơi rồi mới báo merge:

| Nơi | DB | Schema |
|---|---|---|
| VPN | `192.168.1.201:1521/orcl` | `HIS_RS`, `EMR_FINAL`, `MCH_RS` |
| VPN | `192.168.1.245:1521/orcl` | `ACS_RS`, `EMR_RS`, `LIS_RS`, `SAR_RS`, `SDA_RS` |
| SSH (HKPRO) | `192.168.1.11:1521/orcl`, trên máy mình là `127.168.1.11:1521` (mở kết nối ở mục 5) | như bảng đầu mục |

Chạy ở nơi nào bị lỗi thì báo trưởng nhóm để cùng xử lý, đừng để hai nơi lệch nhau.

## 7. Cấu hình thư mục chạy

Thư mục chạy là `D:\linksoft\code\test\histest\x64`: đã có sẵn `HIS.exe`, thư viện trong `ReferencedAssemblies`, plugin và mẫu in, nên chạy được ngay sau khi cấu hình, chưa cần build.

Mọi địa chỉ nằm trong một file: `D:\linksoft\code\frontend\hisnguonmo\build\hkpro.endpoints.json`. File đã điền sẵn theo hai địa chỉ ở mục 5, thường không cần sửa. Chạy trong `D:\linksoft\code\frontend\hisnguonmo`:

```bash
powershell -ExecutionPolicy Bypass -File build\tao-config.ps1
```

Script ghi 3 file trong `D:\linksoft\code\test\histest\x64`:

| File | Nội dung | Lấy từ key |
|---|---|---|
| `ConfigSystem.xml` | Địa chỉ các API | `*_BASE_URI` |
| `HIS.exe.config` | Đăng nhập (ACS), lưu file (FSS) | `ACS_BASE_URI`, `FSS_BASE_URI` |
| `Integrate\EMR\ConnectToEMR.exe.config` | Vỏ bệnh án: DB và WS lưu/lấy file ảnh | `_EMR_DB_HOST`, `_EMR_DB_PORT`, `_EMR_DB_SERVICE`, `_EMR_WS_URI` |

| Key | Giá trị |
|---|---|
| `ACS_BASE_URI` | `http://127.168.1.12:1401/` |
| `MOS_BASE_URI` | `http://127.168.1.12:1408/` |
| `FSS_BASE_URI` | `http://127.168.1.12:1405/` |
| `SAR_BASE_URI` | `http://127.168.1.12:1409/` |
| `SDA_BASE_URI` | `http://127.168.1.12:1410/` |
| `MRS_BASE_URI` | `http://127.168.1.12:1411/` |
| `EMR_BASE_URI` | `http://127.168.1.12:1415/` |
| `MCH_BASE_URI` | `http://127.168.1.12:1450/` |
| `_EMR_DB_HOST` / `_EMR_DB_PORT` / `_EMR_DB_SERVICE` | `127.168.1.11` / `1521` / `orcl` |
| `_EMR_WS_URI` | `http://127.168.1.12:1430/` |

Các key `*_BASE_URI` khác để trống (HKPRO chưa có dịch vụ).

3 file này là cấu hình riêng của máy mình: không commit lên repo `histest`. Sau khi `git pull` repo `histest`, chạy lại `tao-config.ps1`.

## 8. Chạy

1. Mở kết nối tới HKPRO (mục 5).
2. Chạy `D:\linksoft\code\test\histest\x64\HIS.exe`, đăng nhập tài khoản quản trị HIS:

| Tên đăng nhập | Mật khẩu |
|---|---|
| `admin` | `admin1` |

## 9. Build HIS từ mã nguồn

**Lần đầu**: build đầy đủ, chạy trong `D:\linksoft\code\frontend\hisnguonmo` (mất nhiều thời gian vì có hơn 1.000 project):

```bash
powershell -ExecutionPolicy Bypass -File build\build.ps1
```

**Các lần sau**: chỉ build phần mình sửa. Ví dụ sửa plugin `HIS.Desktop.Plugins.BedAssign`:

```bash
powershell -ExecutionPolicy Bypass -File build\build.ps1 -Stage His -Project HIS.Desktop.Plugins.BedAssign
```

Sửa mẫu in thì build bước MPS tương ứng (ví dụ mẫu in `Mps000123`: `-Stage MpsPdo,MpsProcessor -Project "*Mps000123*"`). Sau khi `git pull` nhiều thay đổi thì build đầy đủ lại.

Script dùng thư viện trong `frontend\lib`, build xong thì chép DLL vào thư mục chạy `test\histest\x64`. Build theo 5 bước, bước sau dùng DLL của bước trước:

| Bước (`-Stage`) | Nội dung | Chép vào `test\histest\x64\` |
|---|---|---|
| `MpsCore` | `MPS\MPS`, `MPS\MPS.ProcessorBase` | `ReferencedAssemblies` |
| `MpsPdo` | Mọi `MPS\**\*.PDO` | `ReferencedAssemblies` |
| `MpsProcessor` | Các processor còn lại trong `MPS\` | `Plugins\MpsProcessor` |
| `His` | `HIS\HIS.Desktop.sln` (bỏ qua project có trong `.sln` nhưng không có trong repo) | `Plugins\Module`, `ReferencedAssemblies`, `HIS.exe`; tệp ngôn ngữ `<tên>.resources.dll` vào `vi\`, `en\`, `my\` |
| `Ngoai` | Project không có trong `HIS.Desktop.sln` (repo này và `frontend\common`) mà HIS đang dùng DLL (đã có tệp cùng tên trong `x64`), cùng mọi plugin desktop của repo kể cả plugin mới. Bỏ qua project trùng tên DLL với project đã build ở bước `His` hoặc MPS | Như bước `His` |

Mẫu in (MPS) được build trước HIS, vì plugin phải biên dịch với PDO đúng phiên bản trong repo.

`build\hkpro.build.targets` xử lý môi trường mà không sửa csproj:
- Ưu tiên DLL trong `test\histest\x64\ReferencedAssemblies`.
- DevExpress luôn lấy từ `ReferencedAssemblies`, không lấy bản trong thư mục project.
- Chuyển `ProjectReference` hỏng thành tham chiếu DLL.
- Bỏ qua `licenses.licx` bị thiếu.
- Lỗi xcopy sau build chỉ là cảnh báo.

Project build lỗi thì giữ nguyên DLL dựng sẵn.

**Build trong Visual Studio:** tệp `Directory.Build.targets` ở gốc repo tự áp dụng các quy tắc trên khi bấm Build trong Visual Studio hoặc gọi MSBuild trực tiếp: mỗi project chỉ ra DLL của chính nó trong `bin` (không chép DevExpress, EFMODEL… theo, tránh đầy ổ đĩa), và build xong tự chép DLL vào đúng chỗ đang có tệp cùng tên trong `test\histest\x64` để chạy `HIS.exe` là dùng ngay. Không muốn chép vào `x64` thì thêm `/p:HkproLayout=false`. Khi chạy `build\build.ps1`, tệp này không làm gì thêm.

**Debug (F5):** Visual Studio chạy `D:\linksoft\code\test\histest\x64\HIS.exe` (thư mục làm việc là `x64`), không chạy `bin\Debug\HIS.exe` của project vì ở đó không có DevExpress và các thư viện khác. Đặt plugin nào làm Startup Project cũng mở HIS; mở đúng màn của plugin đó trong HIS là dừng được ở breakpoint, vì DLL và `.pdb` vừa build đã được chép vào `x64`. Sau khi `git pull` có thay đổi `Directory.Build.targets`, đóng và mở lại solution để Visual Studio nạp lại.

**Tuỳ chọn:**

| Tuỳ chọn | Tác dụng |
|---|---|
| `-Stage His` | Chỉ chạy một bước (nhiều bước: `-Stage MpsPdo,His`; plugin ngoài solution: `-Stage Ngoai`) |
| `-Project "HIS.Desktop.Plugins.Camera,*BedAssign*"` | Chỉ build project khớp tên (dùng được `*`) |
| `-RetryFailed` | Chỉ build lại các project trong `failed-projects.txt` |
| `-SkipBuild` | Không build, chỉ chép lại output |

**Log** (`D:\linksoft\code\frontend\hisnguonmo\build\logs\`):
- `errors-<bước>.log`: lỗi của từng bước.
- `failed-projects.txt`: danh sách project lỗi.

Nếu `HIS.exe` đang chạy, file bị khoá không chép được (script liệt kê ở cuối). Tắt `HIS.exe` rồi chạy lại với `-SkipBuild`.

Build ghi đè một số file có sẵn trong repo ở `HIS\HIS.Desktop\bin\`. Trước khi commit, trả các file đó về như cũ: `git checkout -- HIS/HIS.Desktop/bin`.

Build ghi đè DLL trong `test\histest\x64`. Đó là kết quả build trên máy mình: không commit lên repo `histest`. Muốn trả `x64` về bản trên GitLab thì chạy trong `D:\linksoft\code\test\histest`: `git checkout -- x64`, rồi chạy lại `build\tao-config.ps1` (mục 7).

## 10. Nhánh và đẩy code

Áp dụng **[Quy định quản lý và merge source code HISPRO](https://hkpro.notion.site/QUY-NH-QU-N-L-V-MERGE-SOURCE-CODE-HISPRO-436a4e37105080e7a289ea4996af4bd3)** cho mã nguồn HIS và EMR, chung cho đội phát triển HCM và HN: **hai đội, một nguồn code, một nhánh phát hành (`release`), một đầu ra sản phẩm**. Phần quy định này không nói tới thì theo **Quy trình quản lý source code, release và hotfix** (VSS-QT-DEV-01). Mục này hướng dẫn làm theo hai văn bản đó; chỗ nào khác nhau thì theo văn bản.

### `frontend/hisnguonmo` và các repo có nhánh `release`

```
release ──► feature/1234-bed-assign ──► MR vào release (mã việc, changelog) ──► người có quyền merge kiểm tra, merge

nhãn bản viện đang chạy ──► hotfix/1270-sua-in-phieu ──► build bản vá, gửi bộ phận xử lý triển khai
(vd 2.425.0)                                        └─► ngay sau khi build xong: MR vào release ([Hotfix])
```

| Nhánh | Dùng để | Đưa code vào bằng |
|---|---|---|
| `release` | Mã nguồn chính thức của các tính năng và bản vá đã phát hành cho viện, luôn khớp bản viện đang chạy. Bản giao cho viện phải build từ commit có trên nhánh này | Merge request, chỉ người có quyền merge được merge |
| `feature/<mã việc>-<mô tả ngắn>` | Mỗi việc một nhánh, **rẽ từ `release`** | Người làm tự commit, push |
| `hotfix/<mã việc>-<mô tả ngắn>` | Sửa gấp lỗi đang xảy ra ở viện, **rẽ từ nhãn bản phát hành viện đang chạy** | Như trên |

`release` được bảo vệ: **không ai push thẳng**, chỉ vào qua merge request. Push thẳng vào `release`, hay merge khi không có quyền, là vi phạm quy định.

**Bản giao cho viện chỉ build từ `release`.** Không build từ nhánh khác để bàn giao chính thức; build sai nhánh gây lệch code, mất tính năng hoặc ảnh hưởng viện thì người chịu trách nhiệm bị trừ điểm KPI theo mức ảnh hưởng.

**Phân quyền:**

| Vai trò | Được làm | Không được làm |
|---|---|---|
| Thành viên phát triển | Tạo nhánh làm việc; commit, push lên nhánh đó; tạo merge request | Merge; push thẳng vào `release` |
| Người có quyền merge: **chỉ hai trưởng nhóm, một ở HCM, một ở HN** | Kiểm tra nội dung thay đổi, gỡ hoặc yêu cầu người làm gỡ xung đột, merge vào `release` | |

Merge request **chỉ cần một trong hai** người có quyền merge kiểm tra và merge. **Không dùng approve trên GitLab**, không cần cả hai cùng xác nhận. Người merge chịu trách nhiệm về lần merge của mình.

Xung đột với `release` thì gộp `origin/release` vào nhánh của mình rồi gỡ.

Việc sửa cả mã nguồn lẫn script `database` thì rẽ nhánh **cùng tên** ở hai repo, tạo merge request ở cả hai, để hai bên vào `release` cùng lúc.

Việc cần dùng code của một việc khác chưa vào `release` thì rẽ từ nhánh của việc đó, hoặc chờ việc đó vào `release` rồi mới rẽ.

### Làm một việc

```bash
git fetch origin
```

```bash
git checkout -b feature/1234-bed-assign origin/release
```

Sửa code, build phần mình sửa (mục 9), chạy thử. Xong thì đẩy nhánh và **tạo merge request vào `release`** (Claude được phép chạy lệnh này, xem `.claude/settings.json`):

```bash
git push -u origin feature/1234-bed-assign -o merge_request.create -o merge_request.target=release -o merge_request.remove_source_branch "-o" "merge_request.title=Việc 1234: <mô tả ngắn>"
```

Lệnh in ra link merge request. Lệnh lỗi thì tạo bằng tay trên GitLab. Sau đó:

1. **Ghi changelog vào phần mô tả** merge request, đúng mẫu ở dưới.
2. **Gửi link merge request và changelog vào Nhóm duyệt release**, theo mẫu ở dưới. Merge request gửi ngoài nhóm không được tính là đã gửi duyệt.
3. **Tự gỡ xung đột** trên nhánh của mình, kể cả xung đột phát sinh sau khi đã mở merge request.
4. Merge xong thì **xóa nhánh làm việc** (lệnh trên đã tích "Delete source branch").

Người làm chịu trách nhiệm về chất lượng code của mình, không làm mất hay ảnh hưởng tính năng đang có.

Merge request vào `release` được merge khi:
- không còn xung đột;
- tiêu đề có mã việc, mô tả có changelog;
- một trong hai người có quyền merge đã kiểm tra nội dung thay đổi.

### Changelog

Mỗi tính năng hoặc bản sửa một dòng: loại (`[Tính năng]`, `[Sửa lỗi]`, `[Hotfix]`), mã công việc, phân hệ, nội dung người dùng hoặc bộ phận Vận hành cần biết. Có cấu hình hoặc script SQL cần chạy khi triển khai thì ghi thêm ngay dưới, trong mục "Yêu cầu triển khai".

```
- [Tính năng] HIS-1234 | Viện phí | Bổ sung bộ lọc theo khoa trên báo cáo thu viện phí.
- [Sửa lỗi] HIS-1250 | Khám bệnh | Sửa lỗi in phiếu chỉ định khi hồ sơ có nhiều dịch vụ.

Yêu cầu triển khai
- Chạy script SQL HIS-1234.sql trước khi cập nhật ứng dụng.
```

### Mẫu gửi vào Nhóm duyệt release

| Mục | Nội dung |
|---|---|
| Loại | Release / Hotfix |
| Phiên bản | vX.Y.Z |
| Link merge request | [link] |
| Mã task | [mã task] (bắt buộc với hotfix, kèm xác nhận `Right Now` của Kinh doanh) |
| Changelog | Thêm: … / Sửa: … / Thay đổi: … |
| Ghi chú | Ảnh hưởng, lưu ý khi triển khai (nếu có) |

### Hạn tạo merge request vào `release`

- **Gửi bản có tính năng mới cho bộ phận Vận hành triển khai**: trong **02 giờ làm việc** kể từ lúc gửi, phải tạo merge request vào `release` với changelog `[Tính năng]` kèm mã task.
- **Hotfix**: **ngay sau khi build bản vá xong**, phải tạo merge request từ nhánh `hotfix/...` vào `release` với changelog `[Hotfix]` kèm mã task.

Bản giao cho viện mà mã nguồn chưa có trên `release` thì viện chạy code không có trong `release` (lệch code). Quy trình trừ điểm KPI cho trường hợp này.

### Hotfix

Chỉ làm hotfix khi có **đủ cả ba**:
1. đã có task cho yêu cầu sửa lỗi trên hệ thống quản lý công việc;
2. có xác nhận của Bộ phận Kinh doanh (trên task hoặc kênh trao đổi chính thức);
3. task được xác nhận mức `Right Now`.

Thiếu một trong ba thì làm như việc thường.

Rẽ từ **nhãn (hoặc commit) của bản viện đang chạy**, không rẽ từ đầu `release`: sau lần phát hành đó `release` có thể đã có thêm việc chưa giao cho viện, rẽ từ đầu nhánh thì bản vá kéo theo cả những việc đó.

Các bước:
1. Tìm nhãn của bản viện đang chạy: nhãn trùng số phiên bản viện đã cài (biên bản nâng cấp của HisSetup ghi số này, ví dụ `2.425.0`; mục Nhãn phát hành).
2. Rẽ nhánh từ nhãn đó, sửa, build, phát hành bản vá thành phiên bản mới `2.425.1` (mục 14.2, Vá một phiên bản) và gửi bộ phận Vận hành triển khai:

```bash
git checkout -b hotfix/1270-sua-in-phieu 2.425.0
```

3. Ngay sau khi build bản vá xong: tạo merge request từ nhánh hotfix vào `release`, changelog `[Hotfix]` kèm mã task, gửi vào Nhóm duyệt release.
4. Một trong hai người có quyền merge kiểm tra và merge vào `release`.
5. **Chỉ đóng task hotfix khi mã nguồn bản vá đã có trên `release`.**

**Merge request hotfix báo xung đột** (sau nhãn đó, `release` đã có việc khác sửa đúng những dòng này): không gỡ trên nhánh hotfix, vì nhánh đó là bản đã giao cho viện. Rẽ nhánh mới từ `origin/release`, chép bản vá sang rồi gỡ xung đột ở đó, tạo merge request nhánh mới vào `release`:

```bash
git checkout -b hotfix/1270-sua-in-phieu-vao-release origin/release
```

```bash
git cherry-pick <commit bản vá>
```

Việc khác trên `release` đã sửa chính lỗi này theo cách khác thì giữ cách sửa đó, bỏ bản vá; merge request vẫn tạo, changelog `[Hotfix]` ghi rõ lỗi đã được sửa ở việc nào. Lần phát hành sau từ `release` phải chạy thử lại đúng lỗi đã vá.

### Nhãn phát hành

Mỗi lần phát hành gói SVN `Release/HIS` (mục 14.2), đánh nhãn **trên đúng commit đã build** ở **mọi repo đã dùng, cùng một tên**. Bước cuối của script phát hành in sẵn các lệnh, mỗi repo một lệnh, kèm mã commit, ví dụ:

```bash
cd D:\linksoft\code\frontend\hisnguonmo; git tag -a 2.425.0 a709295e -m "Phat hanh HIS 2.425.0 (Release/HIS r1234)"; git push origin 2.425.0
```

Tên nhãn là **số phiên bản** `a.b.c`, cùng số với thư mục phiên bản trên SVN (mục 14.2), nối tiếp cách đánh số HIS trước đây: mỗi lần phát hành tăng số giữa (`2.425.0` → `2.426.0`), bản vá một phiên bản tăng số cuối (`2.425.1`). Lời nhãn ghi số bản SVN của gói (`r1234`). Bản vá đánh nhãn trên commit của nhánh hotfix đã build.

Nhãn ở `test/histest` ghi lại bản dựng sẵn đã lấy cho những tệp build không sinh ra.

**Chỉ Maintainer đánh được nhãn**. Mọi repo đã đặt quy tắc bảo vệ nhãn, thành viên khác không tạo hay xóa nhãn được.

| Cần gì | Lệnh |
|---|---|
| Xem các phiên bản đã phát hành | `git tag -l "2.*" --sort=-v:refname` |
| Xem một bản gồm những gì | `git log 2.425.0..2.426.0` |
| Rẽ hotfix cho viện đang chạy bản đó | `git checkout -b hotfix/1270-sua-in-phieu 2.425.0` |

### Trước khi tạo merge request, tự kiểm

- Build được phần mình sửa, không phát sinh lỗi mới.
- Đã chạy `HIS.exe` thử đúng chức năng sửa.
- Không commit file cấu hình riêng của máy, `bin\`, `obj\`, `build\logs\`.
- Nhánh rẽ từ `release`: `git log --oneline origin/release..HEAD` chỉ ra commit của việc mình.

Claude của thành viên **không được** push vào `release`, `test`, push đè (`--force`) hay merge merge request.

### Các repo khác

| Repo | Nhánh làm việc | Cách đẩy code |
|---|---|---|
| `frontend/common`, `report/mrs`, `database`, `backend/acs`, `backend/aup`, `backend/dms`, `backend/emr`, `backend/fss`, `backend/lis`, `backend/mch`, `backend/mos`, `backend/sar`, `backend/sda`, `backend/vtq` | `release` | Như `frontend/hisnguonmo`: rẽ `feature/...` từ `release`, merge request vào `release` |
| `frontend/lib` | `develop` | Push thẳng vào `develop`; không tạo được nhánh mới |
| `test/histest` | `test` | Push thẳng vào `test`; không tạo được nhánh mới |
| Các repo còn lại (chưa có nhánh `release`) | `develop` | Cần sửa repo nào thì báo trưởng nhóm để tạo nhánh `release` cho repo đó trước, rồi làm như các repo trên. Repo đã có `release` thì không rẽ nhánh từ `develop`, không merge request vào `develop` |

Tên nhánh ở mọi repo đều viết thường. Với `frontend/lib` và `test/histest`: `git pull` trước khi push, GitLab không cho ghi đè lịch sử (`git push --force`).

### Đẩy file lớn

- Mỗi lần push nên dưới khoảng 40 MB. Commit nhiều file lớn (DLL, bộ cài) thì chia nhỏ rồi push từng phần; push quá lớn sẽ bị ngắt giữa chừng.
- File trên 1 GB không push được.

## 11. Lỗi đã biết

| Lỗi | Nguyên nhân | Trạng thái |
|---|---|---|
| HIS hoặc DB không kết nối được | Chưa mở kết nối tới HKPRO, hoặc cửa sổ SSH HKPRO đã bị đóng | Mở lại theo mục 5 |
| `git clone` báo `Filename too long` | Chưa bật `core.longpaths` | Chạy lệnh ở mục 2 rồi clone lại |
| `git pull` báo không tìm thấy nhánh `Develop` hoặc `Test` | Bản trên máy còn dùng tên nhánh viết hoa; nhánh chính là `develop`, `test` viết thường | Trong thư mục repo chạy lần lượt `git fetch --prune origin`, `git branch -M Develop develop`, `git branch -u origin/develop develop`. Repo `test\histest` thay `Develop`, `develop` bằng `Test`, `test` |

Log của HIS nằm ở `D:\linksoft\code\test\histest\x64\Logs\LogSystem.txt`. Tìm dòng `Loi khi goi API` để xem API nào lỗi.

## 12. Project chưa build được

Build đầy đủ nhánh `release` ngày 04/12/2026 (cả bước `Ngoai`): **206 project chưa build được**:
- 55 project HIS và MPS liệt kê ở dưới;
- 148 project khác ngoài `HIS.Desktop.sln` (bước `Ngoai`), phần lớn dùng kiểu, trường backend không còn;
- 3 project trong `HIS.Desktop.sln` mới lỗi: `HIS.Desktop.Plugins.AssignService`, `HIS.Desktop.Plugins.ReportTypeList`, `His.Bhyt.ExportXml.XML130`.

Các chức năng tương ứng vẫn chạy bằng DLL dựng sẵn trong `test\histest\x64`, nhưng DLL đó không build từ `release`. **Việc phải sửa một project trong danh sách thì phải làm cho project đó build được trước**, không thì bản sửa không vào được bản phát hành build từ `release`. Danh sách mới nhất sau mỗi lần build nằm ở `build\logs\failed-projects.txt`, lỗi chi tiết ở `build\logs\errors-<bước>.log`.

### HIS (9 project)

`ExportBlood` không còn trong `HIS.Desktop.sln`: plugin đã tự tắt (`IsEnable()` trả về `false`) và dùng kiểu, API đã bị bỏ ở backend. Mã nguồn vẫn giữ trong `HIS\Plugins\HIS.Desktop.Plugins.ExportBlood`; màn đang dùng để gắn túi máu cho đơn máu là `BrowseExportTicket`.

**Dùng kiểu hoặc trường không có trong mã nguồn backend MOS (7 project)**: muốn build được phải viết lại theo backend đang có, hoặc có DLL backend chứa các kiểu này.

| Project | Kiểu, trường không có trong backend |
|---|---|
| `AggrApprove` | `PRESCRIPTION_ID` của `V_HIS_EXP_MEST_MEDICINE`, `V_HIS_EXP_MEST_MATERIAL`; `PRESCRIPTION_IDs` của filter; tham số `Mps000046PDO` không khớp |
| `ApproveAggrExpMest` | `V_HIS_AGGR_EXP_MEST`, `V_HIS_PRESCRIPTION_3`, `HIS.Desktop.LocalStorage.SdaConfigKey.Config` |
| `BedAssign` | `HIS_PTTT_GROUP.BED_SERVICE_TYPE_ID`; truyền `L_HIS_TREATMENT_BED_ROOM` vào chỗ nhận `V_HIS_TREATMENT_BED_ROOM` |
| `ExamServiceAdd` | `ICD_ID` của `V_HIS_SERVICE_REQ`, `HIS_TREATMENT`; `Mps000071PDO` không có hàm tạo 7 tham số |
| `HisHeinServiceBhyt` | `HIS_HEIN_SERVICE_BHYT`, `HisHeinServiceBhytFilter` |
| `HisMobaImpMestList` | `MOS.Filter.HisMobaImpMestViewFilter` |
| `MobaImpMestCreate` | `HisMobaImpMestResultSDO`, `HIS.Desktop.LocalStorage.SdaConfigKey.Config` |

**Code không khớp PDO mẫu in (1 project)**

| Project | Chỗ lệch |
|---|---|
| `MedicalStoreV2` | Gọi `Mps000094PDO` với `V_HIS_MEDI_RECORD_1`, trong khi `Mps000094PDO` chỉ có hàm tạo nhận `V_HIS_TREATMENT_9` |

**Thiếu mã nguồn thư viện (1 project)**

| Project | Thiếu |
|---|---|
| `UploadFileAUP` | Lớp `Inventec.Aup.Client.FileUpload`: file `Common\Inventec.Aup.Client\Inventec.Aup.Client\FileUpload.cs` có trong repo nhưng chưa nằm trong project `Inventec.Aup.Client` |

### MPS (46 project)

36 project PDO và 10 project processor. Chỉ 4 project nằm trong `MPS\MPS.sln`: `Mps000079.PDO`, `Mps000127`, `Mps000196`, `Mps000315`. 42 project còn lại không có trong `MPS.sln`, là các mẫu in dùng kiểu backend không còn.

| Nguyên nhân | Project |
|---|---|
| Dùng `V_HIS_PATY_ALTER_BHYT` (không còn trong backend) | `Mps000002.PDO`, `Mps000003.PDO`, `Mps000013.PDO`, `Mps000032.PDO`, `Mps000043.PDO`, `Mps000051.PDO`, `Mps000052.PDO`, `Mps000060.PDO`, `Mps000066.PDO`, `Mps000075.PDO`, `Mps000079.PDO`, `Mps000080.PDO`, `Mps000082.PDO` |
| Dùng `V_HIS_TRAN_PATI` (không còn) | `Mps000016.PDO`, `Mps000018.PDO`, `Mps000021.PDO`, `Mps000023.PDO`, `Mps000024.PDO`, `Mps000045.PDO`, `Mps000076.PDO`, `Mps000087.PDO`, `Mps000098.PDO` |
| Dùng view hoặc SDO khác không còn: `V_HIS_EXPE_EXP_MEST`, `V_HIS_EXAM_SERVICE_REQ`, `V_HIS_REHA_SERVICE_REQ`, `V_HIS_AGGR_IMP_MEST`, `V_HIS_BILL`, `V_HIS_MOBA_IMP_MEST`, `V_HIS_MANU_IMP_MEST`, `HisExamServiceReqResultSDO`, `HisExpMestBltySDO` | `Mps000034.PDO`, `Mps000064.PDO`, `Mps000067.PDO`, `Mps000068.PDO`, `Mps000093.PDO`, `Mps000104.PDO`, `Mps000140.PDO`, `Mps000144.PDO`, `Mps000153.PDO`, `Mps000166.PDO` |
| Thiếu file trong repo | `Mps000017.PDO` (`Mps000017PDO.cs`), `Mps000054.PDO` (`Class1.cs`), `Mps000473` (`Mps000473ExtendSingleKey.cs`), `Mps000035.PDO` và `Mps000422.PDO` (`Properties\Resources.resx`) |
| Biến hoặc kiểu chưa khai báo trong code | `Mps000127`, `Mps000196` (biến `heinServiceTypeADOs`), `Mps000194` (`SurchargeADO`), `Mps000209` (`RoomCounterADO`), `Mps000480` (`MedicineMaterials`) |
| Trường không có trong DLL backend | `Mps000012` (`V_HIS_TREATMENT`), `Mps000205` (`V_HIS_EXP_MEST_MEDICINE`), `Mps000382` (`HIS_TREATMENT`) |
| Tham chiếu DLL sai đường dẫn | `Mps000315` (`HIS.Desktop.LocalStorage.BackendData.dll`) |

## 13. Làm việc với Claude Code

### Mở đúng chỗ

Mở Claude Code trong `D:\linksoft\code\frontend\hisnguonmo` (repo đang sửa). Claude tự đọc `CLAUDE.md` ở gốc repo, trong đó đã có quy tắc code, cấu trúc plugin và chỉ tới hướng dẫn này. Lần đầu nên bảo Claude:

```
Đọc ONBOARDING.md và CLAUDE.md, tóm tắt cách build, chạy HIS và kết nối DB trên máy này.
```

Trước khi nhờ Claude vào DB hay gọi API: mở kết nối tới HKPRO (mục 5) và giữ cửa sổ đó.

### Một yêu cầu tốt gồm

| Phần | Ví dụ |
|---|---|
| Mã việc và tên màn hình / plugin | Việc 1234, màn hình "Phân giường" (`HIS.Desktop.Plugins.BedAssign`) |
| Các bước thao tác để thấy lỗi hoặc dùng chức năng | Chọn khoa Nội, chọn bệnh nhân, bấm "Phân giường" |
| Hiện tượng: câu báo lỗi, ảnh chụp toàn màn hình, log | Dán câu báo lỗi; đính kèm ảnh; trích dòng trong `test\histest\x64\Logs\LogSystem.txt` |
| Kết quả mong muốn | Phân giường xong thì danh sách giường cập nhật ngay |
| Mẫu báo cáo / mẫu phiếu (nếu có) | Mã mẫu in `Mps000123`, file mẫu đính kèm |
| Giới hạn | Chỉ sửa plugin BedAssign, không đổi API |

Thiếu phần nào thì Claude sẽ phải đoán, dễ sửa sai chỗ.

### Prompt mẫu

**Sửa lỗi:**

```
Việc 1234 - màn hình Phân giường (HIS.Desktop.Plugins.BedAssign).
Các bước: chọn khoa Nội, chọn bệnh nhân Nguyễn Văn A, bấm Phân giường.
Lỗi: báo "Không tìm thấy giường" dù khoa còn giường trống (ảnh đính kèm).
Log: (dán đoạn trong LogSystem.txt quanh dòng "Loi khi goi API").
Mong muốn: hiện đủ giường trống của khoa.
Tìm nguyên nhân trong code và DB trước, trình bày rồi chờ tôi duyệt mới sửa.
```

**Thêm chức năng:**

```
Việc 1250 - thêm cột "Người sửa" vào lưới danh sách ở màn hình HisMachine.
Làm theo quy tắc trong CLAUDE.md (4 cột audit, đa ngôn ngữ vi/en).
Trình bày thiết kế trước, tôi duyệt rồi mới code.
```

**Tra DB:**

```
Vào DB schema HIS_RS (mục 4, 6 trong ONBOARDING.md; kết nối ở mục 5 đang mở).
Tìm điều trị mã 000123 và các dịch vụ đã chỉ định, chỉ đọc, không sửa dữ liệu.
```

**Build và chạy thử:**

```
Build lại plugin HIS.Desktop.Plugins.BedAssign theo mục 9 của ONBOARDING.md,
báo lỗi build nếu có, rồi nhắc tôi chạy HIS.exe để thử.
```

**Đẩy code:**

```
Tạo nhánh feature/1234-bed-assign từ origin/release, commit phần đã sửa
(không commit cấu hình máy, bin, obj, build\logs), push và tạo merge request vào release,
tích xóa nhánh nguồn, ghi changelog vào mô tả theo mục 10 ([Tính năng] hoặc [Sửa lỗi], mã việc, phân hệ, nội dung),
rồi soạn tin gửi Nhóm duyệt release theo mẫu ở mục 10.
```

### Quy tắc khi dùng Claude

- **Luôn làm trên nhánh `feature/...` rẽ từ `release`**, không để Claude push thẳng `release` (GitLab cũng chặn).
- **Dữ liệu DB là dữ liệu thật của viện**: chỉ cho Claude đọc. Muốn sửa dữ liệu thì bảo Claude viết script kèm script khôi phục, mình đọc lại rồi mới chạy.
- **Đọc lại thay đổi trước khi commit**: bảo Claude liệt kê file đã sửa và lý do.
- Không dán mật khẩu hay dữ liệu bệnh nhân vào nơi công khai; tài liệu này chỉ dùng nội bộ.

## 14. Phát hành và cài đặt ở viện

Mục này dành cho **người phát hành** (Maintainer: dựng gói, commit SVN, đánh nhãn) và **người triển khai** (cài, nâng cấp HIS ở máy chủ của viện). Lập trình viên chỉ code thì không cần đọc.

```
GitLab (mã nguồn)                 SVN (bản để cài)                      Máy chủ viện
backend/*, report/mrs ─ build ─┐  (nhánh release)
database ──────────────────────┤
frontend/hisnguonmo ── build ──┼─► Release/HIS ──────┐
test/histest (bản dựng sẵn) ───┘   (gói phát hành)   ├─► HisSetup ─► API, HIS máy trạm, database
tools/his-setup ─── build ───────► Release/HisSetup ─┘   (bộ cài, tự cập nhật)
```

**SVN** là `https://svn.hkpro.vn/svn/Linksoft/Release/...` (VisualSVN): `HIS`, `HisSetup`, `EMRRelease`, `MRS`, `EMR_DiBuong`. HisSetup ở viện đọc kho bằng tài khoản chỉ đọc dùng chung, có sẵn trong bộ cài.

### 14.1 Chuẩn bị máy (một lần)

Máy mới **chưa có** quyền vào SVN `Release/HIS` hay `Release/HisSetup`, và cũng chưa có các repo dùng cho phát hành. Cần làm:

1. **Tài khoản SVN:** nhờ quản trị SVN tạo tài khoản trên VisualSVN và cấp quyền:
   - người phát hành: đọc, ghi `Release/HIS` và `Release/HisSetup`;
   - người triển khai: đọc `Release/HisSetup`.
2. **TortoiseSVN:** khi cài, chọn thêm **command line client tools** để có `svn.exe`. Mở `https://svn.hkpro.vn/svn/Linksoft/Release/HIS` bằng TortoiseSVN (Repo-browser) một lần, nhập tài khoản và tích lưu mật khẩu. Script phát hành dùng tài khoản đã lưu này.
3. **Visual Studio:** như mục 2, có thêm workload **ASP.NET and web development** để build được API.
4. **Repo:** ngoài 5 repo ở mục 3, người phát hành lấy thêm:

```bash
git clone -b develop https://gitlab.hkpro.vn/linksoft/tools/his-setup.git D:\linksoft\code\tools\his-setup
```

```bash
git clone -b release https://gitlab.hkpro.vn/linksoft/database.git D:\linksoft\code\database
```

   Cùng mẫu đó (nhánh `release`), lấy các repo backend có trong `tools\his-setup\phat-hanh\phat-hanh.json`: `backend/acs`, `aup`, `dms`, `emr`, `fss`, `mch`, `mos`, `sar`, `sda`. Mỗi repo đặt ở `D:\linksoft\code\backend\<tên>`.

### 14.2 Phát hành

**Phát hành** là dựng lại gói SVN `Release/HIS` để viện nâng cấp. Theo quy trình VSS-QT-DEV-01 (Điều 4.5), bản giao cho viện phải **build từ commit có trên nhánh `release` và truy được về commit đó**, trừ hotfix.

**Mọi DLL dựng từ mã nguồn trên `release`.** Chỉ DLL của đối tác, gói NuGet và thư viện của nhà cung cấp khác được lấy dựng sẵn từ `frontend/lib`. Không lấy DLL dựng sẵn trong `test/histest` hay DLL của mình trong `frontend/lib` thay cho mã nguồn. Phần nào chưa dựng được từ mã thì gói giữ bản đang có, và phải bổ sung mã vào `release` để lần sau dựng được.

Nguồn từng phần:

| Phần trong gói | Lấy từ | Cách lấy |
|---|---|---|
| `BACKEND\<API>` | `backend/<api>`, `report/mrs`, nhánh `release` | Script build bằng MSBuild. Cấu hình trong gói giữ giá trị cũ, chỉ thêm khóa mới. DLL chỉ có trong gói (chép tay lên máy chủ) được giữ |
| Thư viện của mình mà API tham chiếu (`..\..\..\RELEASE\...`) | Project cùng AssemblyName trong `frontend/common`, `frontend/hisnguonmo`, nhánh `release` | Script dựng rồi thay vào bản trong `frontend/lib` trước khi build API, chỉ khi bản dựng có đủ mọi kiểu, hàm public của bản đang dùng. Thiếu thì giữ DLL cũ và ghi vào `thu-vien-thieu-ma.csv` |
| `BACKEND\AUPCore`, `WS`, `MOS_PACS` | (chưa có mã nguồn trên GitLab) | Giữ nguyên bản trong gói |
| `DATABASE\*_RS` | `database`, nhánh `release` | Tệp đổi trong git từ lần phát hành trước |
| `DESKTOP\x64` | `frontend/hisnguonmo`, `frontend/common`, nhánh `release` | Build bằng `build\build.ps1` (cả bước `Ngoai`, mục 9). Chỉ đưa vào gói DLL của project có tệp đổi trong git từ commit của lần phát hành trước (ghi trong `phat-hanh.json` của gói), project tham chiếu project đổi, và tệp gói chưa có. Lần đầu phát hành build từ `release` thì đưa mọi tệp build, làm mốc |
| `DESKTOP\x64`, tệp build không sinh ra | `test/histest`, nhánh `test` (bản dựng sẵn) | DLL đối tác, ảnh, mẫu, `Integrate`… Gói chưa có thì thêm. Project build lỗi thì gói giữ DLL đang có. **Gói đã có mà bản dựng sẵn khác thì phải duyệt**: mã của tệp chưa có trên `release` thì bỏ |

`frontend/lib` (DLL dựng sẵn mà các project tham chiếu) chưa có nhánh `release`, script dùng `develop`.

Điều kiện để build được từ mã:
- `build\build.ps1` chạy bằng Windows PowerShell 5.1 (script phát hành gọi như vậy), không chỉ PowerShell 7.
- Project mẫu in MPS nhắm .NET Framework 4.5. Thư viện chúng tham chiếu (ví dụ `Inventec.UC.Login`) phải giữ `TargetFrameworkVersion` là `v4.5`. Visual Studio có thể tự đổi lên 4.5.2 khi mở project, cần kiểm lại trước khi commit.
- Project dùng lớp của thư viện khác phải tham chiếu đủ DLL chứa lớp cha (ví dụ `catch (CmcException)` cần tham chiếu `Inventec.Common.IntegrationError`).

Danh sách repo, nhánh và project nằm ở `tools\his-setup\phat-hanh\phat-hanh.json`. Đổi nguồn thì sửa tệp này, không sửa script.

**Truy về commit:** mã commit của từng repo đã dùng được ghi vào `phat-hanh.json` trong gói (kèm danh sách tệp dựng sẵn và commit `histest` của từng tệp) và vào lời commit SVN. Sau khi commit gói, đánh nhãn trên đúng các commit đó.

**Phiên bản:** mỗi lần phát hành là một phiên bản `a.b.c` (mục 10, Nhãn phát hành), giữ riêng một thư mục trên SVN:

```
Release/HIS/                  bản mới nhất
Release/HisVersion/2.425.0/   bản đã phát hành, giữ nguyên như lúc giao
Release/HisVersion/2.425.1/   bản vá của 2.425.0
```

Thư mục phiên bản tạo bằng `svn copy` trên máy chủ nên không tốn thêm chỗ. Thư mục đã phát hành **không sửa đè**: vá thì tạo phiên bản mới. `phat-hanh.json` của mỗi thư mục ghi số phiên bản, tính năng (changelog), phần thay đổi và phiên bản gốc nếu là bản vá. HisSetup đọc các thư mục này để người cài chọn phiên bản (mục 14.3).

**Cách nhanh nhất:** mở Claude Code trong `frontend\hisnguonmo` và gõ `phát hành` (skill `/phat-hanh`). Claude sẽ chạy 3 bước dưới đây, trình bày danh sách tệp dựng sẵn cần duyệt theo người commit, và chờ người phát hành quyết định trước khi commit.

**Chạy tay**, trong PowerShell:

1. **Chuẩn bị** (lâu: build DESKTOP hơn 1.400 project khoảng 1 giờ; lần đầu còn tải gói SVN và mã nguồn vài GB):

```bash
powershell -ExecutionPolicy Bypass -File D:\linksoft\code\tools\his-setup\phat-hanh\phat-hanh.ps1
```

   Script làm những việc sau, chưa ghi gì vào gói:
   - lấy gói SVN về `tools\his-setup\.phat-hanh\Release-HIS`;
   - lấy mã nguồn nhánh `release` bằng `git worktree` vào `.phat-hanh\nguon`, không đụng thư mục làm việc của mình;
   - dựng thư viện của mình từ mã, build các API, chép DATABASE;
   - build DESKTOP vào `.phat-hanh\nguon\test\histest\x64` (khởi đầu bằng bản dựng sẵn của `histest`), log ở `.phat-hanh\ket-qua\build\DESKTOP.log`, project lỗi ở `DESKTOP-project-loi.txt`;
   - ghi danh sách tệp dựng sẵn khác gói ra `.phat-hanh\ket-qua\duyet-dung-san.csv`;
   - ghi thư viện không dựng được hoặc mã thiếu so với DLL đang dùng ra `.phat-hanh\ket-qua\thu-vien-thieu-ma.csv`.

2. **Duyệt tệp dựng sẵn:** mở `duyet-dung-san.csv` bằng Excel. Mỗi dòng là một commit `histest` có tệp mà build không sinh ra và khác bản trong gói (thường là DLL của project chưa build được). Điền cột `Lay`: `K` (bỏ) khi mã của tệp chưa có trên `release` hoặc project chưa build được từ `release`; `C` (lấy) chỉ với DLL đối tác, NuGet, nhà cung cấp khác đã được duyệt. Không có dòng nào thì bỏ qua bước điền. Sau đó chạy:

```bash
powershell -ExecutionPolicy Bypass -File D:\linksoft\code\tools\his-setup\phat-hanh\phat-hanh.ps1 -Buoc ap-dung
```

   Script ghi vào bản checkout gói, chạy `svn add`, `svn delete`, ghi `manifest.json` và `phat-hanh.json` (nguồn, commit đã dùng). Xem lại bằng TortoiseSVN (Check for modifications).

3. **Commit, tạo phiên bản và đánh nhãn:** ghi changelog của lần phát hành vào một tệp văn bản, mỗi dòng một dòng changelog (mục 10, Changelog), rồi chạy:

```bash
powershell -ExecutionPolicy Bypass -File D:\linksoft\code\tools\his-setup\phat-hanh\phat-hanh.ps1 -Buoc xong -TinhNang D:\tinh-nang.txt
```

   Script:
   - lấy số phiên bản tiếp theo (số giữa của phiên bản cao nhất cộng 1; muốn số khác thì thêm `-PhienBan 2.430.0`);
   - ghi số phiên bản, tính năng, phần thay đổi vào `phat-hanh.json` của gói;
   - commit `Release/HIS` (lời commit kèm tính năng và mục "Nguồn" gồm mã commit của từng repo);
   - sao thành `Release/HisVersion/<phiên bản>`;
   - in lệnh đánh nhãn `<phiên bản>` trên đúng commit đã build ở từng repo, theo mục 10 (Nhãn phát hành).

**Vá một phiên bản** (hotfix, mục 10): build nhánh hotfix, chép riêng các tệp cần vá vào một thư mục, **giữ cây thư mục như trong gói** (ví dụ `D:\va\DESKTOP\x64\HIS.Desktop.Plugins.AssignService.dll`, `D:\va\BACKEND\MOS\bin\MOS.API.dll`), ghi dòng `[Hotfix]` vào tệp tính năng, rồi chạy:

```bash
powershell -ExecutionPolicy Bypass -File D:\linksoft\code\tools\his-setup\phat-hanh\phat-hanh.ps1 -Buoc va -Tu 2.425.0 -Tep D:\va -TinhNang D:\va.txt
```

   Script sao `HisVersion/2.425.0` thành bản vá `2.425.1` (số cuối tiếp theo), chép các tệp vá vào, ghi thêm tính năng vào `phat-hanh.json` rồi commit. Chỉ tải về thư mục của các tệp vá, không tải cả gói. `2.425.0` và `Release/HIS` giữ nguyên. Sau đó đánh nhãn `2.425.1` trên commit nhánh hotfix đã build, và đưa bản vá vào `release` theo mục 10.

Lỗi thường gặp:

| Lỗi | Cách xử lý |
|---|---|
| `Chưa có repo ...` | Clone đúng lệnh script in ra (mục 14.1) |
| `svn checkout lỗi` | Tài khoản SVN chưa có quyền, hoặc chưa lưu mật khẩu trong TortoiseSVN (mục 14.1) |
| Một API `build lỗi` | Gói giữ bản cũ của API đó. Xem `.phat-hanh\ket-qua\build\<API>.log`, sửa ở repo rồi phát hành lại |
| `Build DESKTOP không ra HIS.exe` | Xem `.phat-hanh\ket-qua\build\DESKTOP.log` |
| `[MpsCore] MSBuild loi truoc khi build project` | MSBuild dừng trước khi build (sai tham số, lệch .NET). Chạy lại dòng MSBuild trong `build.ps1` bằng Windows PowerShell 5.1 để xem lỗi |
| `thư viện dựng từ mã bị lỗi, dùng DLL frontend/lib` | Xem log ở `.phat-hanh\ket-qua\build\thu-vien\<thư viện>.log`, sửa project trong `frontend/common` |
| `DLL trong frontend/lib có kiểu, hàm mà mã nguồn trên git không có` | Mã của thư viện trên `release` cũ hơn DLL đang dùng. Xem `thu-vien-thieu-ma.csv`, đưa mã đúng vào `release` |
| `Gói trên máy còn thay đổi chưa commit` | Lần trước chưa commit xong: chạy `-Buoc xong`, hoặc Revert trong TortoiseSVN rồi chạy lại |

### 14.3 Cài đặt, nâng cấp ở viện (HisSetup)

**HisSetup** là bộ cài chạy ngay trên máy chủ API của viện, nâng cùng lúc API (IIS), HIS máy trạm (qua AUP), database và Vỏ bệnh án.

**Chọn phiên bản:** ở bước 1, bấm **Xem các phiên bản** để thấy các phiên bản đã phát hành kèm tính năng và BE thay đổi; chọn phiên bản cần cài rồi bấm Tải. Mặc định là bản mới nhất. Biên bản nâng cấp ghi phiên bản đã cài và tính năng đi kèm.

**Lấy về máy chủ viện:** dùng TortoiseSVN checkout `https://svn.hkpro.vn/svn/Linksoft/Release/HisSetup` vào `D:\HisSetup`. Cần tài khoản SVN có quyền đọc (mục 14.1).

| Thư mục, tệp | Nội dung |
|---|---|
| `HisSetup.exe`, `LIB\` | Bộ cài |
| `SVN\BIN\` | `svn.exe` đi kèm (Apache Subversion, giấy phép trong `SVN\LICENSES`): máy viện không phải cài TortoiseSVN |
| `cai-dat.mau.json` | Địa chỉ SVN và tài khoản dùng chung của nhóm |
| `cai-dat.json` | Thiết lập của máy, tự tạo khi đổi thiết lập (không có trên SVN) |
| `GOI\HIS`, `GOI\VBA` | Gói HIS và Vỏ bệnh án tải về |
| `NHAT-KY\` | Sao lưu, nhật ký, biên bản, cấu hình máy chủ xuất ra, bộ HIS máy trạm xuất ra |

**Chạy:** mở `HisSetup.exe`, chọn **Yes** khi Windows hỏi quyền quản trị. Bộ cài tự kiểm bản mới của chính nó trên SVN; có bản mới thì cập nhật, tự tắt rồi mở lại. Sau đó làm theo 6 bước ở thanh bên:

| Bước | Làm gì |
|---|---|
| 1. Bản mới | Tải gói mới nhất (lần đầu checkout, sau đó chỉ tải phần đổi). Vỏ bệnh án chỉ tải khi lần này có nâng |
| 2. Nơi cài | Quét IIS: bộ cài ghép từng API với trang IIS theo tệp chương trình trong thư mục, không theo tên. Sai thì chọn lại; chưa có trang thì bấm **Tạo trang mới** |
| 3. Tệp thay đổi | Tự so gói với máy chủ, xem tệp nào sẽ chép |
| 4. Cấu hình | Xem khóa cấu hình mới hoặc khác gói. Giá trị của viện được giữ |
| 5. Database | Chọn đợt script cần chạy |
| 6. Nâng cấp | Xem kế hoạch, chạy, xem biên bản. Có **Khôi phục** tệp và **Xuất bộ HIS máy trạm** (để cài máy trạm mới) |

**Máy chủ mới chưa có cấu hình HIS** (bước 2, mục Cấu hình máy chủ):

| Nút | Dùng khi |
|---|---|
| **Xuất ra tệp** | Trên máy chủ đang chạy: lưu trang IIS và cấu hình của viện ra tệp (có mật khẩu database, không đưa lên SVN) |
| **Nhập từ tệp** | Trên máy chủ đích: tạo lại trang IIS và ghi cấu hình từ tệp trên, đổi địa chỉ máy nguồn sang máy này |
| **Khởi tạo** | Máy chủ chưa từng cài HIS: nhập địa chỉ máy chủ, database, mật khẩu schema; bộ cài điền vào cấu hình mẫu của gói |

### 14.4 Sửa HisSetup

- Mã nguồn ở repo `tools/his-setup` (nhánh `develop`, rẽ `feature/...` từ `develop`, merge request vào `develop`). Mở `HisSetup.sln`, build ra `src\HisSetup\bin\Debug\net48`.
- Đưa bản mới cho viện: chép `HisSetup.exe` và `LIB\` vào bản checkout `Release/HisSetup` rồi commit SVN. Bộ cài ở viện tự cập nhật lần mở sau.
- Chạy thử không cần quyền quản trị:
  - `HisSetup.exe --chup <thư mục>` vẽ 6 trang ra ảnh;
  - `HisSetup.exe --kiem-cap-nhat <tệp nhật ký>` chỉ kiểm cập nhật.

  Mở kiểu thường thì bộ cài tự xin quyền quản trị.
