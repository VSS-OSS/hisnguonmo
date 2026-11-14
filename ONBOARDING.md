# Lấy code, build và chạy HIS trên hệ thống HKPRO

Toàn bộ mã nguồn nằm trên GitLab **https://gitlab.hkpro.vn/linksoft**. Trên máy, đặt code trong **`D:\linksoft\code`**: mỗi nhóm GitLab là một thư mục, mỗi repo clone vào đúng đường dẫn như trên GitLab.

**Người mới làm theo thứ tự:**

1. Chuẩn bị máy: cài phần mềm, đăng nhập GitLab đổi mật khẩu, cấu hình Git, cài DevExpress (mục 2).
2. Lấy 5 repo để chạy HIS (mục 3).
3. Ghi cấu hình địa chỉ API (mục 7).
4. Mở kết nối tới HKPRO (mục 5), rồi chạy `HIS.exe` (mục 8). **Chưa cần build**: thư mục chạy đã có sẵn bản dựng.
5. Khi bắt đầu sửa code: build đầy đủ một lần (mục 9), sau đó mỗi lần sửa chỉ build project của mình.
6. Dùng Claude Code để code: cách mở và cách viết yêu cầu ở mục 13.

## 1. Bố cục `D:\linksoft\code`

```
D:\linksoft\code\                       = gitlab.hkpro.vn/linksoft
├── frontend\
│   ├── hisnguonmo\     ★ mã nguồn HIS Desktop (plugin, UC, mẫu in MPS)
│   ├── lib\            ★ thư viện dựng sẵn (DLL)
│   ├── common\         ★ thư viện dùng chung
│   ├── yte\            desktop-chc, desktop-hdsd, desktop-test, tools, web
│   └── ...             các repo frontend khác
├── backend\            mã nguồn API: mos, acs, emr, sda, sar, fss, mch, lis, ...
├── report\
│   ├── mrs\            ★ báo cáo MRS
│   └── ...
├── service\            dịch vụ: emr.signprocessor, toolkitcccd, wcfcccd, ...
├── test\
│   └── histest\        ★ thư mục chạy HIS (x64)
├── tools\              gencode, dev-tools
└── document\           tài liệu
```

★ là **5 repo cần để build và chạy HIS**: lấy trước. Các repo khác lấy khi cần, vào đúng thư mục nhóm.

**Danh sách repo theo nhóm**

| Nhóm | Repo |
|---|---|
| `frontend` | card, common, common-legacy, cpi, das, dhs, dkk, ehr, fe-common, fin, giaoban, his, his4, hisnguonmo, imp, kt, kxn, lib, library, lis, mobile, outsource, school, slgiaoban, sockettest, the, tlk, usercontrol, vgt, vtq |
| `frontend/yte` | desktop-chc, desktop-hdsd, desktop-test, tools, web |
| `backend` | acs, acscore, agm, aos, aup, bank, bet, bgw, bos, ccs, cdd, cer, chs, ckt, cms, cos, cpi, cpi_20190708, cpi_new, cps, crm, css, ctt, dbd, dbs, dkk, dkk_new, dll, dms, dss, dws, ehr, eis, emr, emr_v1.77, esq, ets, fgw, fin, fss, hce, hgd, hid, his.desktop.plugins.imphismedistockmety, hsk, hsm, htc, hxt, ifb, inventec.backend, inventec.core, inventec.desktop.core, inventec.netcore, inventec.token, kdt, kgw, ktm, lis, lis.parserinstance, lis_v1.11, lis_v1.7, lms, loc, log, logcore, mch, mos, mos_v1.136, mos_v2.6.2, mpi, msg, msgcore, netcoretemplate, nms, otp, pac, pbs, pgw, plt, pms, pss, rdcache, sar, scn, sda, sda_1.32, sdt, search, service, sms, tcg, tdt, the, ths, tig, tmt, tos, tts, tyt, uas, vdt, vms, vps, vsk, vtq, vva, vxb, vxk, xdt, ydt, ytt, ytt_v1.1.0 |
| `report` | cps, cpsv2, crs, crsv2, fps, frd, mps, mpsv3, mrs, mrs-legacy, mrsv2, qcs, tableau, xml |
| `service` | card, dataextractiontool, emr.signprocessor, his.assignprescription, his.connectemr, log_vplus, pgw, toolkitcccd, wcfcccd |
| `test` | histest |
| `tools` | dev-tools, gencode |
| (thẳng dưới `linksoft`) | document |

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
git clone -b Develop https://gitlab.hkpro.vn/linksoft/frontend/hisnguonmo.git D:\linksoft\code\frontend\hisnguonmo
```

```bash
git clone -b Develop https://gitlab.hkpro.vn/linksoft/frontend/lib.git D:\linksoft\code\frontend\lib
```

```bash
git clone -b Test https://gitlab.hkpro.vn/linksoft/test/histest.git D:\linksoft\code\test\histest
```

```bash
git clone -b Develop https://gitlab.hkpro.vn/linksoft/frontend/common.git D:\linksoft\code\frontend\common
```

```bash
git clone -b Develop https://gitlab.hkpro.vn/linksoft/report/mrs.git D:\linksoft\code\report\mrs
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

## 5. Kết nối tới HKPRO

Máy DB và máy APP nằm sau tường lửa, từ ngoài không vào thẳng được. Máy mình nối tới hai máy đó qua SSH (SSH tunnel). Khi kết nối đang mở, trên máy mình có hai địa chỉ ứng với hai máy chủ: giống địa chỉ máy chủ, chỉ đổi `192` thành `127`, cổng giữ nguyên.

| Máy chủ | Địa chỉ trên máy mình | Cổng |
|---|---|---|
| DB `192.168.1.11` | **`127.168.1.11`** | `1521` |
| APP `192.168.1.12` | **`127.168.1.12`** | `1401`, `1405`, `1408`, `1409`, `1410`, `1411`, `1415`, `1430`, `1450`, `1508` |

Mọi cấu hình trong tài liệu này dùng hai địa chỉ đó. Hai địa chỉ này không trùng với `127.0.0.1`, nên không vướng Oracle hay phần mềm khác cài trên máy.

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
ssh -p 22222 -N -o ServerAliveInterval=30 -L 127.168.1.11:1521:192.168.1.11:1521 -L 127.168.1.12:1401:192.168.1.12:1401 -L 127.168.1.12:1405:192.168.1.12:1405 -L 127.168.1.12:1408:192.168.1.12:1408 -L 127.168.1.12:1409:192.168.1.12:1409 -L 127.168.1.12:1410:192.168.1.12:1410 -L 127.168.1.12:1411:192.168.1.12:1411 -L 127.168.1.12:1415:192.168.1.12:1415 -L 127.168.1.12:1430:192.168.1.12:1430 -L 127.168.1.12:1450:192.168.1.12:1450 -L 127.168.1.12:1508:192.168.1.12:1508 root@160.250.26.174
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

Schema đang có dữ liệu: `HIS_RS`, `ACS_RS`, `SDA_RS`, `SAR_RS`, `EMR_RS`.
Schema rỗng hoặc chưa có: `EMR_FINAL`, `LIS_RS`, `QCS_RS`, `MCH_RS`, `HTC_RS`, `TYT_RS`.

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

Script dùng thư viện trong `frontend\lib`, build xong thì chép DLL vào thư mục chạy `test\histest\x64`. Build theo 4 bước, bước sau dùng DLL của bước trước:

| Bước (`-Stage`) | Nội dung | Chép vào `test\histest\x64\` |
|---|---|---|
| `MpsCore` | `MPS\MPS`, `MPS\MPS.ProcessorBase` | `ReferencedAssemblies` |
| `MpsPdo` | Mọi `MPS\**\*.PDO` | `ReferencedAssemblies` |
| `MpsProcessor` | Các processor còn lại trong `MPS\` | `Plugins\MpsProcessor` |
| `His` | `HIS\HIS.Desktop.sln` (bỏ qua project có trong `.sln` nhưng không có trong repo) | `Plugins\Module`, `ReferencedAssemblies`, `HIS.exe` |

Mẫu in (MPS) được build trước HIS, vì plugin phải biên dịch với PDO đúng phiên bản trong repo.

`build\hkpro.build.targets` xử lý môi trường mà không sửa csproj:
- Ưu tiên DLL trong `test\histest\x64\ReferencedAssemblies`.
- DevExpress luôn lấy từ `ReferencedAssemblies`, không lấy bản trong thư mục project.
- Chuyển `ProjectReference` hỏng thành tham chiếu DLL.
- Bỏ qua `licenses.licx` bị thiếu.
- Lỗi xcopy sau build chỉ là cảnh báo.

Project build lỗi thì giữ nguyên DLL dựng sẵn.

**Tuỳ chọn:**

| Tuỳ chọn | Tác dụng |
|---|---|
| `-Stage His` | Chỉ chạy một bước (nhiều bước: `-Stage MpsPdo,His`) |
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

### `frontend/hisnguonmo`

```
feature/1234-bed-assign ─┐
feature/1250-in-phieu  ──┼─► Develop ──► uat ──────────► release
feature/1261-sua-loi   ──┘   (gom code)  (bản test)      (bản cài cho viện)
     rẽ nhánh từ Develop
                                hotfix/1270-... rẽ từ release ─► release, rồi về Develop
```

| Nhánh | Dùng để | Đưa code vào bằng |
|---|---|---|
| `feature/<mã việc>-<mô tả ngắn>` | Mỗi việc một nhánh, rẽ từ `Develop` | Người làm tự commit, push |
| `Develop` | Gom code của mọi người, phải build được | Merge request từ `feature/...`, anh Hùng hoặc Tâm duyệt và merge |
| `uat` | Bản đưa lên môi trường test để kiểm | Merge request `Develop` → `uat` theo đợt |
| `release` | Bản đã test xong, cài cho viện | Merge request `uat` → `release` khi phát hành |
| `hotfix/<mã việc>-<mô tả ngắn>` | Sửa gấp lỗi đang xảy ra ở viện, rẽ từ `release` | Merge request vào `release`, rồi merge request `release` → `Develop` |

`Develop`, `uat`, `release` được bảo vệ: **không ai push thẳng**, chỉ vào qua merge request. **Người duyệt và merge: Ngô Quang Hùng (`ls_ngoquanghung`) và Huỳnh Trấn Tâm (`ls_huynhtrantam`)**; hai người này quản lý nhánh `uat`, `release`. Các thành viên khác chỉ tạo merge request: **Reviewer** gán `ls_huynhtrantam`, **Assignee** gán `ls_ngoquanghung`. Một người vắng thì người kia duyệt và merge; cả hai đều thấy mọi merge request ở mục **Merge requests** của repo.

**Làm một việc:**

```bash
git checkout Develop
```

```bash
git pull
```

```bash
git checkout -b feature/1234-bed-assign
```

Sửa code, build phần mình sửa (mục 9), chạy thử. Xong thì đẩy nhánh lên:

```bash
git push -u origin feature/1234-bed-assign
```

Trên GitLab, tạo merge request từ `feature/1234-bed-assign` vào `Develop`, ghi rõ làm gì và đã kiểm những gì. Trước khi tạo merge request, `git pull origin Develop` vào nhánh của mình để gỡ xung đột trước.

**Trước khi tạo merge request, tự kiểm:**
- Build được phần mình sửa, không phát sinh lỗi mới.
- Đã chạy `HIS.exe` thử đúng chức năng sửa.
- Không commit file cấu hình riêng của máy, `bin\`, `obj\`, `build\logs\`.

### Các repo khác

| Repo | Nhánh làm việc |
|---|---|
| `frontend/lib`, `frontend/common`, `report/mrs` | `Develop` |
| `test/histest` | `Test` |
| Các repo còn lại | `develop` |

Cũng làm theo cách rẽ nhánh `feature/...` từ nhánh làm việc rồi tạo merge request vào nhánh làm việc, gán cho `ls_ngoquanghung` hoặc `ls_huynhtrantam` merge.

### Đẩy file lớn

- Mỗi lần push nên dưới khoảng 40 MB. Commit nhiều file lớn (DLL, bộ cài) thì chia nhỏ rồi push từng phần; push quá lớn sẽ bị ngắt giữa chừng.
- File trên 1 GB không push được.

## 11. Lỗi đã biết

| Lỗi | Nguyên nhân | Trạng thái |
|---|---|---|
| HIS hoặc DB không kết nối được | Chưa mở kết nối tới HKPRO, hoặc cửa sổ SSH HKPRO đã bị đóng | Mở lại theo mục 5 |
| `git clone` báo `Filename too long` | Chưa bật `core.longpaths` | Chạy lệnh ở mục 2 rồi clone lại |

Log của HIS nằm ở `D:\linksoft\code\test\histest\x64\Logs\LogSystem.txt`. Tìm dòng `Loi khi goi API` để xem API nào lỗi.

## 12. Project chưa build được

Build đầy đủ nhánh `Develop` (commit `ccbd5c2`): **86 trên 1.408 project chưa build được**, gồm 36 project HIS và 50 project MPS. Các chức năng tương ứng vẫn chạy bằng DLL dựng sẵn trong `test\histest\x64`. Danh sách mới nhất sau mỗi lần build nằm ở `build\logs\failed-projects.txt`, lỗi chi tiết ở `build\logs\errors-<bước>.log`.

### HIS (36 project)

**Thiếu tham chiếu thư viện hoặc thiếu file trong `.csproj` (18 project)**: code gọi tới kiểu, namespace mà project chưa tham chiếu.

| Project | Không tìm thấy |
|---|---|
| `SdaConfigApp`, `SdaConfigAppUser`, `ServiceMachine`, `PrepareList` | `HIS.Desktop.Utility` |
| `HisRoleUser` | `HIS.Desktop.Library` |
| `HisDeathInfo` | `HIS.Desktop.Plugins.Library` |
| `HIS.UC.PatientPackagePicker` | `HIS.Desktop` |
| `HisCoTreatmentCreate` | `HIS.Desktop.LocalStorage.ConfigSystem` |
| `MobaImpMestCreate`, `ApproveAggrExpMest` | `HIS.Desktop.LocalStorage.SdaConfigKey.Config` |
| `DebtManager` | `SdaConfigKey` |
| `LisDeliveryNoteList` | `Inventec.Desktop.Common.Message` |
| `SAR.Desktop.Plugins.SarReportTemplate` | `Inventec.Common.Controls.PopupLoader` |
| `EmrDocumentType` | namespace `SAR` |
| `ActiveIngredientAndConflict` | `HIS.UC.ConflictActiveIngredient` |
| `TrackingCreate` | `HIS.Desktop.Plugins.HisRegimenTemp` |
| `TreatmentPatientUpdate` | `HIS.Desktop.Plugins.TreatmentPatientUpdate.Config.HisConfigCFG` |
| `ExportBlood` | Hai phần của `frmExpMestBlood` khai báo lớp cha khác nhau |

**Code lệch với DLL backend hoặc PDO mẫu in (12 project)**: kiểu, trường hoặc hàm tạo trong code khác với DLL đang có.

| Project | Chỗ lệch |
|---|---|
| `HIS.UC.FormType` | `THE_BRANCH.BANK_BRANCH_CODE` không có |
| `BedAssign` | Truyền `L_HIS_TREATMENT_BED_ROOM` vào chỗ nhận `V_HIS_TREATMENT_BED_ROOM` |
| `MedicalStoreV2` | Truyền `V_HIS_MEDI_RECORD_1` vào chỗ nhận `V_HIS_TREATMENT_9` |
| `HisHeinServiceBhyt` | `HisHeinServiceBhytFilter` không có |
| `HisMobaImpMestList` | `MOS.Filter.HisMobaImpMestViewFilter` không có |
| `AggrApprove` | Kiểu danh sách `HIS_EXP_MEST_METY_REQ` không khớp tham số |
| `ExpMestDepaCreate` | Gán `long?` cho `long` |
| `ImportRegisterByXml` | `Contains` trên `IEnumerable<long>` với giá trị `long?` |
| `ImpMestChmsCreate` | `Mps000143PDO` không có hàm tạo 5 tham số |
| `ExamServiceAdd` | `Mps000071PDO` không có hàm tạo 7 tham số |
| `RegisterVaccination` | `Mps000178PDO` thiếu tham số `departmentTran` |
| `UploadFileAUP` | `Inventec.Aup.Client.FileUpload` không có |

**Thiếu file trong repo (6 project)**

| Project | File thiếu |
|---|---|
| `ManuImpMestEdit` | `Validation\MatchDateValidationRule.cs` |
| `HisWorkPlace` | `Validation\ValidateBudRelUnitCode.cs` |
| `TreatmentFunList`, `CompareBhytInfo` | `Properties\Resources.resx` |
| `HisBidList` | `Resources\hmenu-lock.png` |
| `ImpMestAggregate` | `Resources\dau_tich_02.jpg` |

### MPS (50 project)

37 project PDO và 13 project processor. Chỉ 8 project nằm trong `MPS\MPS.sln`: `Mps000079.PDO`, `Mps000269.PDO`, `Mps000077`, `Mps000084`, `Mps000127`, `Mps000196`, `Mps000315`, `Mps000361`. 42 project còn lại không có trong `MPS.sln`, là các mẫu in dùng kiểu backend không còn.

| Nguyên nhân | Project |
|---|---|
| Dùng `V_HIS_PATY_ALTER_BHYT` (không còn trong backend) | `Mps000002.PDO`, `Mps000003.PDO`, `Mps000013.PDO`, `Mps000032.PDO`, `Mps000043.PDO`, `Mps000051.PDO`, `Mps000052.PDO`, `Mps000060.PDO`, `Mps000066.PDO`, `Mps000075.PDO`, `Mps000079.PDO`, `Mps000080.PDO`, `Mps000082.PDO` |
| Dùng `V_HIS_TRAN_PATI` (không còn) | `Mps000016.PDO`, `Mps000018.PDO`, `Mps000021.PDO`, `Mps000023.PDO`, `Mps000024.PDO`, `Mps000045.PDO`, `Mps000076.PDO`, `Mps000087.PDO`, `Mps000098.PDO` |
| Dùng view hoặc SDO khác không còn: `V_HIS_EXPE_EXP_MEST`, `V_HIS_EXAM_SERVICE_REQ`, `V_HIS_REHA_SERVICE_REQ`, `V_HIS_AGGR_IMP_MEST`, `V_HIS_BILL`, `V_HIS_MOBA_IMP_MEST`, `V_HIS_MANU_IMP_MEST`, `HisExamServiceReqResultSDO`, `HisExpMestBltySDO` | `Mps000034.PDO`, `Mps000064.PDO`, `Mps000067.PDO`, `Mps000068.PDO`, `Mps000093.PDO`, `Mps000104.PDO`, `Mps000140.PDO`, `Mps000144.PDO`, `Mps000153.PDO`, `Mps000166.PDO` |
| Thiếu file trong repo | `Mps000017.PDO` (`Mps000017PDO.cs`), `Mps000054.PDO` (`Class1.cs`), `Mps000473` (`Mps000473ExtendSingleKey.cs`), `Mps000035.PDO` và `Mps000422.PDO` (`Properties\Resources.resx`) |
| Thiếu kiểu ADO trong code | `Mps000127`, `Mps000194`, `Mps000196` (`SurchargeADO`), `Mps000209` (`RoomCounterADO`), `Mps000269.PDO` (`Mps000269ADO`) |
| Trường không có trong DLL backend | `Mps000012` (`V_HIS_TREATMENT`), `Mps000205` (`V_HIS_EXP_MEST_MEDICINE`), `Mps000382` (`HIS_TREATMENT`) |
| Thiếu tham chiếu hoặc tên chưa khai báo | `Mps000077` (namespace `PDO`), `Mps000084`, `Mps000361` (`Utilities`), `Mps000480` (`MedicineMaterials`) |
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
Tạo nhánh feature/1234-bed-assign từ Develop, commit phần đã sửa
(không commit cấu hình máy, bin, obj, build\logs), push và tạo merge request vào Develop,
Reviewer ls_huynhtrantam, Assignee ls_ngoquanghung.
```

### Quy tắc khi dùng Claude

- **Luôn làm trên nhánh `feature/...`**, không để Claude push thẳng `Develop`, `uat`, `release` (GitLab cũng chặn).
- **Dữ liệu DB là dữ liệu thật của viện**: chỉ cho Claude đọc. Muốn sửa dữ liệu thì bảo Claude viết script kèm script khôi phục, mình đọc lại rồi mới chạy.
- **Đọc lại thay đổi trước khi commit**: bảo Claude liệt kê file đã sửa và lý do.
- Không dán mật khẩu hay dữ liệu bệnh nhân vào nơi công khai; tài liệu này chỉ dùng nội bộ.
