namespace Inventec.Desktop.LibraryMessage
{
    public partial class Message
    {
        private string GetMessage(Enum enumBC)
        {
            string message = "";
            if (Language == LanguageEnum.Vietnamese)
            {
                switch (enumBC)
                {
                    case Enum.HeThongTBKQXLYCCuaFrontendThanhCong: message = MessageViResource.HeThongTBKQXLYCCuaFrontendThanhCong; break;
                    case Enum.HeThongTBKQXLYCCuaFrontendThatBai: message = MessageViResource.HeThongTBKQXLYCCuaFrontendThatBai; break;
                    case Enum.HeThongTBXuatHienExceptionChuaKiemDuocSoat: message = MessageViResource.HeThongTBXuatHienExceptionChuaKiemDuocSoat; break;
                    case Enum.TaiKhoanKhongCoQuyenThucHienChucNang: message = MessageViResource.TaiKhoanKhongCoQuyenThucHienChucNang; break;
                    case Enum.NguoiDungChuaNhapTaiKhoanDeDangNhap: message = MessageViResource.NguoiDungChuaNhapTaiKhoanDeDangNhap; break;
                    case Enum.NguoiDungChuaNhapMatKhauDeDangNhap: message = MessageViResource.NguoiDungChuaNhapMatKhauDeDangNhap; break;
                    case Enum.TieuDeCuaSoThongBaoLaThongBao: message = MessageViResource.TieuDeCuaSoThongBaoLaThongBao; break;
                    case Enum.TieuDeCuaSoThongBaoLaCanhBao: message = MessageViResource.TieuDeCuaSoThongBaoLaCanhBao; break;
                    case Enum.TieuDeCuaSoThongBaoLaLoi: message = MessageViResource.TieuDeCuaSoThongBaoLaLoi; break;
                    case Enum.PhanMemKhongKetNoiDuocToiMayChuHeThong: message = MessageViResource.PhanMemKhongKetNoiDuocToiMayChuHeThong; break;
                    case Enum.HeThongThongBaoTienDoHoanThanhTaiCauHinhHeThong: message = MessageViResource.HeThongThongBaoTienDoHoanThanhTaiCauHinhHeThong; break;
                    case Enum.NguoiDungNhapTaiKhoanHoacMatKhauKhongChinhXacDeDangNhap: message = MessageViResource.NguoiDungNhapTaiKhoanHoacMatKhauKhongChinhXacDeDangNhap; break;
                    case Enum.HeThongThongBaoMoTaChoWaitDialogForm: message = MessageViResource.HeThongThongBaoMoTaChoWaitDialogForm; break;
                    case Enum.HeThongThongBaoTieuDeChoWaitDialogForm: message = MessageViResource.HeThongThongBaoTieuDeChoWaitDialogForm; break;
                    case Enum.HeThongTBKhongTimThayPluginsCuaChucNangNay: message = MessageViResource.HeThongTBKhongTimThayPluginsCuaChucNangNay; break;
                    case Enum.NguoiDungNhapPhieuTuDeTaoPhieuThuChiKhongHopLe: message = MessageViResource.NguoiDungNhapPhieuTuDeTaoPhieuThuChiKhongHopLe; break;
                    case Enum.HeThongTBCuaSoThongBaoBanCoMuonHuyDuLieuKhong: message = MessageViResource.HeThongTBCuaSoThongBaoBanCoMuonHuyDuLieuKhong; break;
                    case Enum.HeThongTBCuaSoThongBaoBanCoMuonKhoaDuLieuKhong: message = MessageViResource.HeThongTBCuaSoThongBaoBanCoMuonKhoaDuLieuKhong; break;
                    case Enum.HeThongTBCuaSoThongBaoBanCoMuonXoaDuLieuKhong: message = MessageViResource.HeThongTBCuaSoThongBaoBanCoMuonXoaDuLieuKhong; break;
                    case Enum.HeThongTBCuaSoThongBaoBanCoMuonDuyetKhoaDuLieuKhong: message = MessageViResource.HeThongTBCuaSoThongBaoBanCoMuonDuyetKhoaDuLieuKhong; break;
                    case Enum.HeThongTBCuaSoThongBaoBanCoMuonBoDuyetKhoaDuLieuKhong: message = MessageViResource.HeThongTBCuaSoThongBaoBanCoMuonBoDuyetKhoaDuLieuKhong; break;
                    case Enum.NguoiDungNhapNguoiDungKhongDuocGanQuyenVaoPhong: message = MessageViResource.NguoiDungNhapNguoiDungKhongDuocGanQuyenVaoPhong; break;
                    case Enum.NguoiDungDoiMatKhauMatKhauXacNhanKhongChinhXac: message = MessageViResource.NguoiDungDoiMatKhauMatKhauXacNhanKhongChinhXac; break;
                    case Enum.TieuDeThongTinHienThiPhanTrang: message = MessageViResource.TieuDeThongTinHienThiPhanTrang; break;
                    case Enum.HeThongTBNguoiDungDaHetPhienLamViecVuiLongDangNhapLai: message = MessageViResource.HeThongTBNguoiDungDaHetPhienLamViecVuiLongDangNhapLai; break;
                    case Enum.HeThongTBKetNoiDenMayChuTot: message = MessageViResource.HeThongTBKetNoiDenMayChuTot; break;
                    case Enum.HeThongTBKetNoiDenMayChuKhongTot: message = MessageViResource.HeThongTBKetNoiDenMayChuKhongTot; break;
                    case Enum.HeThongTBKetNoiDenMayChuKhongOnDinh: message = MessageViResource.HeThongTBKetNoiDenMayChuKhongOnDinh; break;
                    case Enum.HeThongTBKetNoiDenMayChuThatBai: message = MessageViResource.HeThongTBKetNoiDenMayChuThatBai; break;
                    case Enum.HeThongTBCuaSoThongBaoBanCoMuonBoKhoaDuLieuKhong: message = MessageViResource.HeThongTBCuaSoThongBaoBanCoMuonBoKhoaDuLieuKhong; break;
                    case Enum.HeThongTBDuLieuNhapVaoKhongHopLe: message = MessageViResource.HeThongTBDuLieuNhapVaoKhongHopLe; break;
                    case Enum.NguoiDungNhapNguoiDungDuocCauHinhVaoPhongKhongDuocGanQuyenVuiLongKiemTraLaiCauHinh: message = MessageViResource.NguoiDungNhapNguoiDungDuocCauHinhVaoPhongKhongDuocGanQuyenVuiLongKiemTraLaiCauHinh; break;
                    case Enum.ChucNangDangPhatTrienVuiLongThuLaiSau: message = MessageViResource.ChucNangDangPhatTrienVuiLongThuLaiSau; break;
                    case Enum.NguoiDungNhapNguoiDungChuaDuocCauHinhVaoPhongLamViec: message = MessageViResource.NguoiDungNhapNguoiDungChuaDuocCauHinhVaoPhongLamViec; break;
                    case Enum.HeThongTBBanQuyenKhongHopLe: message = MessageViResource.HeThongTBBanQuyenKhongHopLe; break;
                    case Enum.NguoiDungNhapDuLieuKhongHopLe: message = MessageViResource.NguoiDungNhapDuLieuKhongHopLe; break;
                    case Enum.TruongDuLieuBatBuoc: message = MessageViResource.TruongDuLieuBatBuoc; break;
                    case Enum.HeThongThongBaoKetQuaTraVeCuaBackendKhongHopLe: message = MessageViResource.HeThongThongBaoKetQuaTraVeCuaBackendKhongHopLe; break;
                    case Enum.HeThongThongBaoMoTaChoUpdatingDialogForm: message = MessageViResource.HeThongThongBaoMoTaChoUpdatingDialogForm; break;
                    case Enum.HeThongThongBaoTieuDeChoWaitDialogFormIsPleaseWaiting: message = MessageViResource.HeThongThongBaoTieuDeChoWaitDialogFormIsPleaseWaiting; break;
                    case Enum.ThongBaoTaiTruocCacDuLieuCauHinhVeMayTram: message = MessageViResource.ThongBaoTaiTruocCacDuLieuCauHinhVeMayTram; break;

                    default: message = defaultViMessage; break;
                }
            }
            else if (Language == LanguageEnum.English)
            {
                switch (enumBC)
                {
                    default: message = defaultEnMessage; break;
                }
            }
            return message;
        }
    }
}
