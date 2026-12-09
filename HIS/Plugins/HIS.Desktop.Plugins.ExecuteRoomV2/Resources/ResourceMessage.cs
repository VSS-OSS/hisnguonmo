using System;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.Resources
{
    /// <summary>
    /// Messages of this plugin (Resources/Message.Lang.*.resx).
    /// </summary>
    class ResourceMessage
    {
        static System.Resources.ResourceManager languageMessage = new System.Resources.ResourceManager(
            "HIS.Desktop.Plugins.ExecuteRoomV2.Resources.Message.Lang", System.Reflection.Assembly.GetExecutingAssembly());

        private static string Get(string key)
        {
            try
            {
                return Inventec.Common.Resource.Get.Value(key, languageMessage, Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return "";
        }

        /// <summary>Please select a row in the list!</summary>
        internal static string VuiLongChonMotDong { get { return Get("VuiLongChonMotDong"); } }

        /// <summary>Cannot get the service request.</summary>
        internal static string KhongLayDuocThongTinYLenh { get { return Get("KhongLayDuocThongTinYLenh"); } }

        /// <summary>This service request may belong to another room, so it cannot be processed in the working room.</summary>
        internal static string YLenhThuocPhongKhac { get { return Get("YLenhThuocPhongKhac"); } }

        /// <summary>A patient is being called</summary>
        internal static string DangGoiBenhNhan { get { return Get("DangGoiBenhNhan"); } }

        /// <summary>Please sign the assignment form before processing the service</summary>
        internal static string VuiLongKyPhieuChiDinhTruocKhiXuLy { get { return Get("VuiLongKyPhieuChiDinhTruocKhiXuLy"); } }

        /// <summary>The start time must not be earlier than the instruction time</summary>
        internal static string ThoiGianBatDauKhongDuocNhoHonThoiGianYLenh { get { return Get("ThoiGianBatDauKhongDuocNhoHonThoiGianYLenh"); } }

        /// <summary>The patient has an appointment at {0} and arrived {1} minutes early. Do you want to examine now?</summary>
        internal static string XacNhanKhamSomLichHenApp { get { return Get("XacNhanKhamSomLichHenApp"); } }

        /// <summary>The desk has examined more than {0} patients today. Do you want to continue?</summary>
        internal static string BanDaKhamQuaSoBenhNhanBanCoMuonTiepTuc { get { return Get("BanDaKhamQuaSoBenhNhanBanCoMuonTiepTuc"); } }

        /// <summary>The allowed number of patients for today has been reached. Are you sure you want to continue?</summary>
        internal static string DaKhamDuSoLuongBNChoPhepTrongNgay { get { return Get("DaKhamDuSoLuongBNChoPhepTrongNgay"); } }

        /// <summary>The allowed number of health insurance patients for today has been reached. Are you sure you want to continue?</summary>
        internal static string DaKhamDuSoLuongBNBHYTChoPhepTrongNgay { get { return Get("DaKhamDuSoLuongBNBHYTChoPhepTrongNgay"); } }

        /// <summary>The desk has examined more than {0} patients today</summary>
        internal static string BanDaKhamQuaSoBenhNhanTrongNgay { get { return Get("BanDaKhamQuaSoBenhNhanTrongNgay"); } }

        /// <summary>You have processed more than {0} requests today</summary>
        internal static string BanDaXuLyQuaSoYeuCauTrongNgay { get { return Get("BanDaXuLyQuaSoYeuCauTrongNgay"); } }

        /// <summary>You have processed more than {0} health insurance requests today</summary>
        internal static string BanDaXuLyQuaSoYeuCauBhytTrongNgay { get { return Get("BanDaXuLyQuaSoYeuCauBhytTrongNgay"); } }

        /// <summary>Service {0} has no medicine/material prescribed</summary>
        internal static string DichVuChuaKeThuocVatTu { get { return Get("DichVuChuaKeThuocVatTu"); } }

        /// <summary>{0} Do you want to continue?</summary>
        internal static string BanCoMuonTiepTuc { get { return Get("BanCoMuonTiepTuc"); } }

        /// <summary>The request has no signed electronic document and cannot be processed.</summary>
        internal static string YLenhChuaCoVanBan { get { return Get("YLenhChuaCoVanBan"); } }

        /// <summary>The request has no signed electronic document. Do you want to continue?</summary>
        internal static string YLenhChuaCoVanBanQues { get { return Get("YLenhChuaCoVanBanQues"); } }

        /// <summary>{0} Do you want to pay now?</summary>
        internal static string BanCoMuonDongTienKhong { get { return Get("BanCoMuonDongTienKhong"); } }

        /// <summary>Module not found!</summary>
        internal static string KhongTimThayModule { get { return Get("KhongTimThayModule"); } }

        /// <summary>No module link is assigned to this request!</summary>
        internal static string ChuaGanModuleLinkTuongUngVoiYeuCau { get { return Get("ChuaGanModuleLinkTuongUngVoiYeuCau"); } }

        /// <summary>The account is not allowed to unstart a paraclinical request.</summary>
        internal static string KhongCoQuyenHuyBatDauYLenhCls { get { return Get("KhongCoQuyenHuyBatDauYLenhCls"); } }

        /// <summary>Do you want to unstart?</summary>
        internal static string BanCoMuonHuyBatDauKhong { get { return Get("BanCoMuonHuyBatDauKhong"); } }

        /// <summary>Warning</summary>
        internal static string XacNhanHuyBatDau { get { return Get("XacNhanHuyBatDau"); } }

        /// <summary>Room {0} has no default waiting screen</summary>
        internal static string KhongCoManHinhCho { get { return Get("KhongCoManHinhCho"); } }

        /// <summary>You have processed {0} health insurance requests today</summary>
        internal static string SoLuongBhytTrongNgay { get { return Get("SoLuongBhytTrongNgay"); } }

        /// <summary>You have processed {0} requests today</summary>
        internal static string SoLuongTrongNgay { get { return Get("SoLuongTrongNgay"); } }

        /// <summary>The account is not allowed to unfinish a subclinical service request.</summary>
        internal static string TaiKhoanKhongCoQuyenHuyKetThucCls { get { return Get("TaiKhoanKhongCoQuyenHuyKetThucCls"); } }

        /// <summary>The account is not allowed to unstart a subclinical service request.</summary>
        internal static string TaiKhoanKhongCoQuyenHuyBatDauCls { get { return Get("TaiKhoanKhongCoQuyenHuyBatDauCls"); } }

        /// <summary>The service request already has a signed document; continuing will delete it. Do you want to continue?</summary>
        internal static string YLenhDaTonTaiVanBanKy { get { return Get("YLenhDaTonTaiVanBanKy"); } }

        /// <summary>There are no signed results sheets</summary>
        internal static string KhongTonTaiPhieuDaKy { get { return Get("KhongTonTaiPhieuDaKy"); } }

        /// <summary>The expend medi stock has not been chosen</summary>
        internal static string ChuaChonKhoTieuHao { get { return Get("ChuaChonKhoTieuHao"); } }

        /// <summary>You have not ticked any service.</summary>
        internal static string BanChuaChonDichVu { get { return Get("BanChuaChonDichVu"); } }

        /// <summary>The service requests {0} are not of one of these types: {1}</summary>
        internal static string YLenhKhongThuocLoaiChoPhepChonMay { get { return Get("YLenhKhongThuocLoaiChoPhepChonMay"); } }

        /// <summary>The patient has a pending consultation invitation with department {0}. Do you want to create a new one?</summary>
        internal static string BNDangCoPhieuHoiChanChuaHoanTat { get { return Get("BNDangCoPhieuHoiChanChuaHoanTat"); } }

        /// <summary>This feature is under development. Please contact the administrator.</summary>
        internal static string ChucNangDangPhatTrienLienHeQuanTri { get { return Get("ChucNangDangPhatTrienLienHeQuanTri"); } }

        /// <summary>The service has already been prescribed for medical order {0}. Do you want to edit that prescription? Yes to edit, No to create a new prescription, Cancel to skip.</summary>
        internal static string DichVuDaDuocKeVoiYLenh { get { return Get("DichVuDaDuocKeVoiYLenh"); } }

        /// <summary>The service has a mandatory surcharge {0} but no corresponding pricing policy.</summary>
        internal static string DichVuCoDTPTBatBuocNhungKhongCoChinhSachGia { get { return Get("DichVuCoDTPTBatBuocNhungKhongCoChinhSachGia"); } }

        /// <summary>The service has a mandatory payer {0} but no corresponding pricing policy</summary>
        internal static string DichVuCoDTTTBatBuocNhungKhongCoChinhSachGia { get { return Get("DichVuCoDTTTBatBuocNhungKhongCoChinhSachGia"); } }
    }
}
