---
name: phat-hanh
description: Phát hành gói Release/HIS theo quy trình VSS-QT-DEV-01: mọi DLL dựng từ mã nhánh release (trừ DLL đối tác, NuGet, nhà cung cấp khác); phần chưa dựng được giữ bản trong gói; tệp dựng sẵn histest khác gói thì duyệt, mã chưa vào release thì bỏ; commit SVN kèm commit nguồn và đánh nhãn
user-invocable: true
argument-hint: <không bắt buộc, VD: "chỉ build lại MOS" hoặc "áp dụng" khi đã duyệt xong>
---

# Phát hành gói HIS

Yêu cầu: $ARGUMENTS

Quy trình đầy đủ ở hướng dẫn nội bộ `D:\linksoft\code\onboarding\README.md` (repo `linksoft/onboarding`), mục **14. Phát hành và cài đặt ở viện**. Script: `D:\linksoft\code\tools\his-setup\phat-hanh\phat-hanh.ps1`. Nguồn từng phần ở `phat-hanh.json` cạnh script.

Theo quy trình VSS-QT-DEV-01 (Điều 4.5), bản giao cho viện phải build từ commit có trên nhánh `release` và truy được về commit đó. Script lấy mọi mã nguồn từ `release` và ghi mã commit vào gói, lời commit SVN.

**Mọi DLL dựng từ mã nguồn trên `release`**, trừ DLL đối tác, gói NuGet, thư viện nhà cung cấp khác. Không đề xuất lấy DLL dựng sẵn (histest, DLL của mình trong `frontend/lib`) thay cho mã. Chỗ chưa dựng được thì tìm nguyên nhân trong mã, sửa qua MR vào `release`; tạm thời gói giữ bản đang có.

## Trước khi chạy

1. Kiểm máy đủ điều kiện, ghi theo mục 14.1 của hướng dẫn nội bộ:
   - đã clone `tools/his-setup`, `frontend/hisnguonmo`, `frontend/common`, `frontend/lib`, `database`, `test/histest` và các repo backend trong `phat-hanh.json`;
   - có `svn.exe`;
   - tài khoản SVN đọc, ghi được `Release/HIS`;
   - có Visual Studio kèm MSBuild.

   Thiếu gì thì báo người dùng đúng lệnh trong mục 14.1, không tự cài.
2. Không sửa thư mục làm việc của các repo. Script lấy mã nguồn bằng `git worktree` vào `tools\his-setup\.phat-hanh\nguon`.

## Bước 1: chuẩn bị

```powershell
powershell -ExecutionPolicy Bypass -File D:\linksoft\code\tools\his-setup\phat-hanh\phat-hanh.ps1
```

Lâu (build DESKTOP khoảng 1 giờ), chạy nền. Khi xong, đọc `tools\his-setup\.phat-hanh\ket-qua\`:

- `duyet-dung-san.csv`: mỗi dòng là một commit `histest` có tệp build không sinh ra mà khác bản trong gói, kèm người commit, ngày, nội dung, số tệp.
- `desktop-tep.csv`: mọi tệp DESKTOP sẽ ghi vào gói, cột `Nguon`: `release` (build), `dung-san` (bản dựng sẵn gói chưa có), `duyet` (chờ duyệt).
- `build\<API>.log`: API nào build lỗi thì giữ bản cũ trong gói. Báo người dùng API đó và dòng lỗi chính.
- `build\thu-vien\<thư viện>.log`, `thu-vien-thieu-ma.csv`: thư viện của mình không dựng được từ mã, hoặc mã trên `release` thiếu so với DLL đang dùng. Báo người dùng để đưa mã đúng vào `release`.
- Nhóm DESKTOP báo `MSBuild loi truoc khi build project`: MSBuild dừng trước khi build. Chạy lại đúng dòng MSBuild trong `build.ps1` bằng Windows PowerShell 5.1 để xem lỗi, không kết luận là lỗi mã.
- `build\DESKTOP.log`, `build\DESKTOP-project-loi.txt`: project DESKTOP build lỗi. Báo số project lỗi, nhất là project mới lỗi so với danh sách ở mục 12 của hướng dẫn nội bộ.

Trình bày cho người dùng bảng commit cần duyệt, **nhóm theo người commit**, kèm lý do tệp không dựng được từ `release` (mã chưa vào `release`, project lỗi biên dịch, DLL đối tác). Đề xuất bỏ (K) mọi tệp mà mã của mình chưa vào `release`; chỉ DLL đối tác, NuGet, nhà cung cấp khác mới có thể lấy (C).

- Không tự quyết thay người dùng.
- Không chọn hết "lấy" khi chưa được nói.

## Bước 2: áp dụng

Ghi lựa chọn của người dùng vào cột `Lay` của `duyet-dung-san.csv`: `C` hoặc `K`, mọi dòng phải có. Tệp không có dòng nào thì không cần điền. Sau đó chạy:

```powershell
powershell -ExecutionPolicy Bypass -File D:\linksoft\code\tools\his-setup\phat-hanh\phat-hanh.ps1 -Buoc ap-dung
```

Báo số tệp thêm, sửa, xóa trong gói (`svn status`) và các API giữ nguyên. **Chờ người dùng đồng ý** rồi mới sang bước 3.

## Bước 3: commit, tạo phiên bản và đánh nhãn

Soạn changelog của lần phát hành (mục 10 của hướng dẫn nội bộ, mẫu Changelog) từ các merge request đã vào `release` kể từ nhãn phiên bản trước, trình bày cho người dùng duyệt, rồi ghi vào một tệp văn bản, mỗi dòng một dòng changelog.

```powershell
powershell -ExecutionPolicy Bypass -File D:\linksoft\code\tools\his-setup\phat-hanh\phat-hanh.ps1 -Buoc xong -TinhNang <tệp tính năng>
```

- Số phiên bản tự lấy tiếp theo (`2.425.0` → `2.426.0`); người dùng muốn số khác thì thêm `-PhienBan`.
- Lời commit không ghi công Claude. Script tự thêm tính năng và mục "Nguồn" (mã commit từng repo).
- Script sao gói thành `Release/HisVersion/<phiên bản>` và in lệnh đánh nhãn `<phiên bản>` trên đúng commit đã build ở từng repo. Chỉ Maintainer đánh nhãn được.
- Hỏi người dùng có đánh nhãn ngay không. Không tự push nhãn khi chưa được đồng ý.

## Vá một phiên bản

Người dùng nói vá phiên bản nào (`-Tu 2.425.0`), tệp vá ở đâu (thư mục giữ cây thư mục như trong gói) và dòng `[Hotfix]`. Chạy:

```powershell
powershell -ExecutionPolicy Bypass -File D:\linksoft\code\tools\his-setup\phat-hanh\phat-hanh.ps1 -Buoc va -Tu 2.425.0 -Tep <thư mục tệp vá> -TinhNang <tệp tính năng>
```

Script tạo bản vá `2.425.1`, không đụng `2.425.0` và `Release/HIS`. Nhắc người dùng đánh nhãn trên commit nhánh hotfix, tạo merge request từ nhánh hotfix vào `release` ngay sau khi build bản vá xong, và chỉ đóng task hotfix khi bản vá đã vào `release`.

## Không làm

- Không sửa, commit hay merge vào `release`, `develop`, `test` của các repo khi phát hành.
- Không ghi đè cấu hình trong gói: script tự gộp khóa mới và giữ giá trị cũ.
- Không xóa thư mục `.phat-hanh` khi người dùng chưa bảo. Lần sau script dùng lại bản checkout ở đó cho nhanh.
