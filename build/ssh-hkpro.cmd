@echo off
rem SSH HKPRO: mo duong ham toi he thong HKPRO, khong hoi mat khau. Bam dup file nay hoac chay build\ssh-hkpro.cmd
rem ssh khong nhan mat khau tren dong lenh, nen no goi lai chinh file nay (SSH_ASKPASS) de lay mat khau;
rem khi do ssh truyen cau hoi lam tham so thu nhat.
if not "%~1"=="" (
  echo OracleLinux@@$$890
  exit /b 0
)

chcp 65001 >nul
setlocal
for /f %%a in ('echo prompt $E ^| cmd') do set "E=%%a"
set "SSH_ASKPASS=%~f0"
set "SSH_ASKPASS_REQUIRE=force"
title SSH HKPRO
cls
echo.
echo    %E%[48;5;30m%E%[97m%E%[1m  SSH HKPRO  %E%[0m%E%[90m   kết nối từ máy này tới hệ thống HKPRO%E%[0m
echo.
echo %E%[93m   Máy DB %E%[0m   192.168.1.11  →  %E%[97m127.168.1.11%E%[0m
echo %E%[97m             1521  %E%[0mOracle%E%[90m   SID orcl%E%[0m
echo.
echo %E%[93m   Máy APP%E%[0m   192.168.1.12  →  %E%[97m127.168.1.12%E%[0m
echo %E%[97m             1401  %E%[0mACS      %E%[90mđăng nhập, phân quyền%E%[0m
echo %E%[97m             1405  %E%[0mFSS      %E%[90mlưu file%E%[0m
echo %E%[97m             1408  %E%[0mMOS      %E%[90mnghiệp vụ HIS%E%[0m
echo %E%[97m             1409  %E%[0mSAR      %E%[90mmẫu in, báo cáo%E%[0m
echo %E%[97m             1410  %E%[0mSDA      %E%[90mcấu hình hệ thống%E%[0m
echo %E%[97m             1411  %E%[0mMRS      %E%[90mbáo cáo%E%[0m
echo %E%[97m             1415  %E%[0mEMR      %E%[90mký số%E%[0m
echo %E%[97m             1430  %E%[0mWS       %E%[90mvỏ bệnh án%E%[0m
echo %E%[97m             1450  %E%[0mMCH      
echo %E%[97m             1508  %E%[0mMOS_PACS 
echo %E%[97m             8202  %E%[0mDMS      %E%[90mkết xuất HL7 vỏ bệnh án%E%[0m
echo %E%[97m            27017  %E%[0mMongoDB  %E%[90mnhật ký thao tác EMR%E%[0m
echo %E%[97m             6770  %E%[0mMRS web  %E%[90mtrang báo cáo MRS, cổng 6770 trên máy APP%E%[0m
echo.
echo %E%[90m  ────────────────────────────────────────────────────────────────────%E%[0m

rem da co duong ham khac dang chay thi dung, khong mo chong len
powershell -NoProfile -Command "$c=New-Object Net.Sockets.TcpClient; try{$c.Connect('127.168.1.12',1408); exit 1}catch{exit 0}finally{$c.Close()}"
if errorlevel 1 (
  echo.
  echo %E%[93m   ■ ĐÃ CÓ KẾT NỐI ĐANG CHẠY%E%[0m  trên máy này ^(cửa sổ SSH HKPRO khác hoặc PuTTY^).
  echo %E%[90m     Không cần mở thêm. Muốn mở lại thì tắt kết nối kia trước.%E%[0m
  echo.
  echo %E%[90m   Bấm phím bất kỳ để đóng cửa sổ.%E%[0m
  pause >nul
  exit /b 0
)

echo.
echo %E%[90m   Đang kết nối 160.250.26.174:22222 ...%E%[0m
rem bao "da ket noi" khi cong MOS mo (chay nen, toi da khoang 25 giay)
start "" /b powershell -NoProfile -Command "$e=[char]27; foreach($i in 1..35){ $c=New-Object Net.Sockets.TcpClient; try{ $c.Connect('127.168.1.12',1408); Write-Host ($e+'[92m   ■ ĐÃ KẾT NỐI'+$e+'[0m   Giữ cửa sổ này trong lúc làm việc, có thể thu nhỏ.'); Write-Host ($e+'[90m     Đóng cửa sổ hoặc bấm Ctrl+C là ngắt kết nối.'+$e+'[0m'); break }catch{ Start-Sleep -Milliseconds 700 }finally{ $c.Close() } }"

ssh -p 22222 -N ^
  -o ServerAliveInterval=30 ^
  -o StrictHostKeyChecking=accept-new ^
  -o ExitOnForwardFailure=yes ^
  -o LogLevel=ERROR ^
  -L 127.168.1.11:1521:192.168.1.11:1521 ^
  -L 127.168.1.12:1401:192.168.1.12:1401 ^
  -L 127.168.1.12:1405:192.168.1.12:1405 ^
  -L 127.168.1.12:1408:192.168.1.12:1408 ^
  -L 127.168.1.12:1409:192.168.1.12:1409 ^
  -L 127.168.1.12:1410:192.168.1.12:1410 ^
  -L 127.168.1.12:1411:192.168.1.12:1411 ^
  -L 127.168.1.12:1415:192.168.1.12:1415 ^
  -L 127.168.1.12:1430:192.168.1.12:1430 ^
  -L 127.168.1.12:1450:192.168.1.12:1450 ^
  -L 127.168.1.12:1508:192.168.1.12:1508 ^
  -L 127.168.1.12:21:192.168.1.12:21 ^
  -L 127.168.1.12:50000:192.168.1.12:50000 ^
  -L 127.168.1.12:50001:192.168.1.12:50001 ^
  -L 127.168.1.12:50002:192.168.1.12:50002 ^
  -L 127.168.1.12:50003:192.168.1.12:50003 ^
  -L 127.168.1.12:50004:192.168.1.12:50004 ^
  -L 127.168.1.12:50005:192.168.1.12:50005 ^
  -L 127.168.1.12:50006:192.168.1.12:50006 ^
  -L 127.168.1.12:50007:192.168.1.12:50007 ^
  -L 127.168.1.12:50008:192.168.1.12:50008 ^
  -L 127.168.1.12:50009:192.168.1.12:50009 ^
  -L 127.168.1.12:8202:192.168.1.12:8202 ^
  -L 127.168.1.12:27017:192.168.1.12:27017 ^
  -L 127.168.1.12:6770:192.168.1.12:6770 ^
  root@160.250.26.174

echo.
echo %E%[91m   ■ KẾT NỐI ĐÃ NGẮT%E%[0m   ^(mã thoát %errorlevel%^)
echo %E%[90m     Kiểm tra mạng rồi chạy lại file này. Nếu vẫn lỗi, gửi dòng báo lỗi phía trên cho người phụ trách.%E%[0m
echo.
echo %E%[90m   Bấm phím bất kỳ để đóng cửa sổ.%E%[0m
pause >nul
