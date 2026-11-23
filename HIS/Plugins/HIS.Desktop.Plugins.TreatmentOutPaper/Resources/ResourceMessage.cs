using System;

namespace HIS.Desktop.Plugins.TreatmentOutPaper.Resources
{
    class ResourceMessage
    {
        static System.Resources.ResourceManager languageMessage = new System.Resources.ResourceManager(
            "HIS.Desktop.Plugins.TreatmentOutPaper.Resources.Message.Lang",
            System.Reflection.Assembly.GetExecutingAssembly());

        /// <summary>Không tìm thấy hồ sơ điều trị.</summary>
        internal static string KhongTimThayHoSo
        {
            get
            {
                try
                {
                    return Inventec.Common.Resource.Get.Value("KhongTimThayHoSo", languageMessage, Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return "";
            }
        }

        /// <summary>Bạn không có quyền sử dụng chức năng Giấy ra viện. Chức năng này chỉ dành cho tài khoản quản trị hệ thống, vui lòng liên hệ quản trị viên để được cấp quyền.</summary>
        internal static string ChiQuanTriHeThong
        {
            get
            {
                try
                {
                    return Inventec.Common.Resource.Get.Value("ChiQuanTriHeThong", languageMessage, Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return "";
            }
        }

        /// <summary>Đã kết thúc điều trị</summary>
        internal static string TrangThaiDaKetThuc
        {
            get
            {
                try
                {
                    return Inventec.Common.Resource.Get.Value("TrangThaiDaKetThuc", languageMessage, Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return "";
            }
        }

        /// <summary>Chưa kết thúc điều trị</summary>
        internal static string TrangThaiDangDieuTri
        {
            get
            {
                try
                {
                    return Inventec.Common.Resource.Get.Value("TrangThaiDangDieuTri", languageMessage, Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return "";
            }
        }

        /// <summary>Chưa có giấy ra viện riêng. Nội dung đang lấy từ hồ sơ điều trị, bấm Lưu để tạo. Giấy ra viện riêng không ảnh hưởng XML và Kết thúc điều trị.</summary>
        internal static string ChuaCoGiayRaVienRieng
        {
            get
            {
                try
                {
                    return Inventec.Common.Resource.Get.Value("ChuaCoGiayRaVienRieng", languageMessage, Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return "";
            }
        }

        /// <summary>Giấy ra viện riêng, sửa lần cuối {0} bởi {1}. Không ảnh hưởng XML và Kết thúc điều trị.</summary>
        internal static string GiayRaVienSuaLanCuoi
        {
            get
            {
                try
                {
                    return Inventec.Common.Resource.Get.Value("GiayRaVienSuaLanCuoi", languageMessage, Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return "";
            }
        }

        /// <summary>Nội dung đã thay đổi nhưng chưa lưu. Lưu rồi in?</summary>
        internal static string XacNhanLuuTruocKhiIn
        {
            get
            {
                try
                {
                    return Inventec.Common.Resource.Get.Value("XacNhanLuuTruocKhiIn", languageMessage, Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return "";
            }
        }

        /// <summary>Nội dung đã thay đổi nhưng chưa lưu. Vẫn đóng?</summary>
        internal static string XacNhanDongKhiChuaLuu
        {
            get
            {
                try
                {
                    return Inventec.Common.Resource.Get.Value("XacNhanDongKhiChuaLuu", languageMessage, Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return "";
            }
        }
    }
}
