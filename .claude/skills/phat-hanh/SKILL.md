---
name: phat-hanh
description: Phát hành gói ChuongTrinh/HIS (BACKEND, DATABASE mới nhất từ git; DESKTOP từ histest, duyệt từng DLL chưa phát hành theo người commit), commit SVN và đánh nhãn
user-invocable: true
argument-hint: <không bắt buộc, VD: "chỉ build lại MOS" hoặc "áp dụng" khi đã duyệt xong>
---

# Phát hành gói HIS

Yêu cầu: $ARGUMENTS

Quy trình đầy đủ ở `ONBOARDING.md`, mục **14. Phát hành và cài đặt ở viện**. Script: `D:\linksoft\code\tools\his-setup\phat-hanh\phat-hanh.ps1`. Nguồn từng phần ở `phat-hanh.json` cạnh script.

## Trước khi chạy

1. Kiểm máy đủ điều kiện, ghi theo mục 14.1 của `ONBOARDING.md`:
   - đã clone `tools/his-setup`, `frontend/lib`, `database`, `test/histest` và các repo backend trong `phat-hanh.json`;
   - có `svn.exe`;
   - tài khoản SVN đọc, ghi được `ChuongTrinh/HIS`;
   - có Visual Studio kèm MSBuild.

   Thiếu gì thì báo người dùng đúng lệnh trong mục 14.1, không tự cài.
2. Không sửa thư mục làm việc của các repo. Script lấy mã nguồn bằng `git worktree` vào `tools\his-setup\.phat-hanh\nguon`.

## Bước 1: chuẩn bị

```powershell
powershell -ExecutionPolicy Bypass -File D:\linksoft\code\tools\his-setup\phat-hanh\phat-hanh.ps1
```

Lâu, nên chạy nền. Khi xong, đọc `tools\his-setup\.phat-hanh\ket-qua\`:

- `duyet-desktop.csv`: mỗi dòng là một commit `histest` có DLL khác gói, kèm người commit, ngày, nội dung, số tệp.
- `build\<API>.log`: API nào build lỗi thì giữ bản cũ trong gói. Báo người dùng API đó và dòng lỗi chính.

Trình bày cho người dùng bảng commit cần duyệt, **nhóm theo người commit**. Người dùng sẽ đi hỏi từng người, rồi trả lời commit nào lấy (C), commit nào bỏ (K).

- Không tự quyết thay người dùng.
- Không chọn hết "lấy" khi chưa được nói.

## Bước 2: áp dụng

Ghi lựa chọn của người dùng vào cột `Lay` của `duyet-desktop.csv`: `C` hoặc `K`, mọi dòng phải có. Sau đó chạy:

```powershell
powershell -ExecutionPolicy Bypass -File D:\linksoft\code\tools\his-setup\phat-hanh\phat-hanh.ps1 -Buoc ap-dung
```

Báo số tệp thêm, sửa, xóa trong gói (`svn status`) và các API giữ nguyên. **Chờ người dùng đồng ý** rồi mới sang bước 3.

## Bước 3: commit và đánh nhãn

```powershell
powershell -ExecutionPolicy Bypass -File D:\linksoft\code\tools\his-setup\phat-hanh\phat-hanh.ps1 -Buoc xong -LoiCommit "Phát hành yyyy.MM.dd: <tóm tắt>"
```

- Lời commit không ghi công Claude.
- Script in lệnh đánh nhãn `yyyy.MM.dd` cho `test/histest` và `frontend/hisnguonmo`. Chỉ Maintainer đánh nhãn được.
- Hỏi người dùng có đánh nhãn ngay không. Không tự push nhãn khi chưa được đồng ý.

## Không làm

- Không sửa hay commit vào `develop`, `test` của các repo khi phát hành.
- Không ghi đè cấu hình trong gói: script tự gộp khóa mới và giữ giá trị cũ.
- Không xóa thư mục `.phat-hanh` khi người dùng chưa bảo. Lần sau script dùng lại bản checkout ở đó cho nhanh.
