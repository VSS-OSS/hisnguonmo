-- =====================================================================
-- Viec 59445 - BV HAGL - KSK: chon chi so xet nghiem hien thi theo tung dich vu
-- Plugin  : HIS.Desktop.Plugins.EnterKskInfomantionVer2 (Nhap thong tin KSK)
-- Key = 1 : ap dung. Khac 1: khong ap dung (nhu cu). Mac dinh 0.
-- CONFIG_CODE tu lay so ke tiep.
-- =====================================================================

INSERT INTO HIS_CONFIG (KEY, DEFAULT_VALUE, DESCRIPTION, CONFIG_CODE, MODULE_LINKS)
SELECT 'HIS.Desktop.Plugins.EnterKskInfomantionVer2.IsSelectTestIndex', '0',
'Thiết lập tự động lấy cận lâm sàng ở màn nhập thông tin KSK: cho chọn chỉ số xét nghiệm hiển thị theo từng dịch vụ (lưu theo máy)' || CHR(13) || CHR(10) ||
'- 1: Thêm dịch vụ có từ 2 chỉ số thì hỏi chọn chỉ số; kết quả tự lấy chỉ gồm các chỉ số đã chọn' || CHR(13) || CHR(10) ||
'- Khác 1: Không hỏi, lấy toàn bộ chỉ số như cũ (thiết lập chỉ số đã lưu vẫn giữ)',
(SELECT LPAD(TO_CHAR(NVL(MAX(TO_NUMBER(CONFIG_CODE)), 0) + 1), 5, '0')
   FROM HIS_CONFIG
  WHERE REGEXP_LIKE(CONFIG_CODE, '^0[0-9]{4}$')),
'HIS.Desktop.Plugins.EnterKskInfomantionVer2'
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM HIS_CONFIG WHERE KEY = 'HIS.Desktop.Plugins.EnterKskInfomantionVer2.IsSelectTestIndex');

COMMIT;

-- Bat de test:
-- UPDATE HIS_CONFIG SET VALUE = '1' WHERE KEY = 'HIS.Desktop.Plugins.EnterKskInfomantionVer2.IsSelectTestIndex';
-- COMMIT;
