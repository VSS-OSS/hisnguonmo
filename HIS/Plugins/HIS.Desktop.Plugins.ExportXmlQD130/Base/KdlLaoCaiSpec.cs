/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2026 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 */
using System;
using System.Collections.Generic;

namespace HIS.Desktop.Plugins.ExportXmlQD130.Base
{
    /// <summary>
    /// Danh sach truong (dung thu tu) cua 44 data-type Kho du lieu dung chung tinh Lao Cai,
    /// chep tu dac ta So_YTe_UBND_TINH_LAO_CAI_V2.1 (ban 2.1, 01/12/2026) - viec TN-217 (62218/62313).
    /// Ban tin gui DU moi truong theo dung thu tu nay; truong HIS khong co van gui phan tu rong
    /// (huong dan API muc 5.5). Khong sua tay: sinh lai tu 01_truong_dac_ta_v2.1.csv khi dac ta doi.
    /// </summary>
    public static class KdlLaoCaiSpec
    {
        public static readonly Dictionary<string, string[]> FIELDS = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            { "YT_kcb_tonghop", new string[] {
                "MA_LK", "STT", "MA_BN", "HO_TEN", "SO_CCCD", "NGAY_SINH", "GIOI_TINH", "NHOM_MAU", "MA_QUOCTICH",
                "MA_DANTOC", "MA_NGHE_NGHIEP", "DIA_CHI", "MATINH_CU_TRU", "MAHUYEN_CU_TRU", "MAXA_CU_TRU",
                "DIEN_THOAI", "MA_THE_BHYT", "MA_DKBD", "GT_THE_TU", "GT_THE_DEN", "NGAY_MIEN_CCT", "LY_DO_VV",
                "LY_DO_VNT", "MA_LY_DO_VNT", "CHAN_DOAN_VAO", "CHAN_DOAN_RV", "MA_BENH_CHINH", "MA_BENH_KT",
                "MA_BENH_KHAC", "MA_BENH_YHCT", "MA_PTTT_QT", "MA_DOITUONG_KCB", "MA_NOI_DI", "MA_NOI_DEN",
                "MA_TAI_NAN", "NGAY_VAO", "NGAY_VAO_NOI_TRU", "NGAY_RA", "GIAY_CHUYEN_TUYEN", "SO_NGAY_DTRI",
                "PP_DIEU_TRI", "KET_QUA_DTRI", "MA_LOAI_RV", "GHI_CHU", "NGAY_TTOAN", "T_THUOC", "T_VTYT",
                "T_TONGCHI_BV", "T_TONGCHI_BH", "T_BNTT", "T_BNCCT_LK", "T_BNCCT", "T_BHTT", "T_NGUONKHAC",
                "T_BHTT_GDV", "NAM_QT", "THANG_QT", "MA_LOAI_KCB", "MA_KHOA", "MA_CSKCB", "MA_KHUVUC", "CAN_NANG",
                "CAN_NANG_CON", "NAM_NAM_LIEN_TUC", "NGAY_TAI_KHAM", "MA_HSBA", "MA_TTDV", "DU_PHONG"
            } },
            { "YT_kcb_thuoc", new string[] {
                "MA_LK", "STT", "MA_THUOC", "MA_PP_CHEBIEN", "MA_CSKCB_THUOC", "MA_NHOM", "TEN_THUOC",
                "DON_VI_TINH", "HAM_LUONG", "DUONG_DUNG", "DANG_BAO_CHE", "LIEU_DUNG", "CACH_DUNG", "SO_DANG_KY",
                "TT_THAU", "PHAM_VI", "TYLE_TT_BH", "SO_LUONG", "DON_GIA", "THANH_TIEN_BV", "THANH_TIEN_BH",
                "T_NGUONKHAC_NSNN", "T_NGUONKHAC_VTNN", "T_NGUONKHAC_VTTN", "T_NGUONKHAC_CL", "T_NGUONKHAC",
                "MUC_HUONG", "T_BNTT", "T_BNCCT", "T_BHTT", "MA_KHOA", "MA_BAC_SI", "MA_DICH_VU", "NGAY_YL",
                "NGAY_TH_YL", "MA_PTTT", "NGUON_CTRA", "VET_THUONG_TP", "DU_PHONG"
            } },
            { "YT_kcb_dvkt_vtyt", new string[] {
                "MA_LK", "STT", "MA_DICH_VU", "MA_PTTT_QT", "MA_VAT_TU", "MA_NHOM", "GOI_VTYT", "TEN_VAT_TU",
                "TEN_DICH_VU", "MA_XANG_DAU", "DON_VI_TINH", "PHAM_VI", "SO_LUONG", "DON_GIA_BV", "DON_GIA_BH",
                "TT_THAU", "TYLE_TT_DV", "TYLE_TT_BH", "THANH_TIEN_BV", "THANH_TIEN_BH", "T_TRANTT", "MUC_HUONG",
                "T_NGUONKHAC_NSNN", "T_NGUONKHAC_VTNN", "T_NGUONKHAC_VTTN", "T_NGUONKHAC_CL", "T_NGUONKHAC",
                "T_BNTT", "T_BNCCT", "T_BHTT", "MA_KHOA", "MA_GIUONG", "MA_BAC_SI", "NGUOI_THUC_HIEN", "MA_BENH",
                "MA_BENH_YHCT", "NGAY_YL", "NGAY_TH_YL", "NGAY_KQ", "MA_PTTT", "VET_THUONG_TP", "PP_VO_CAM",
                "VI_TRI_TH_DVKT", "MA_MAY", "MA_HIEU_SP", "TAI_SU_DUNG", "DU_PHONG"
            } },
            { "YT_kcb_canlamsang", new string[] {
                "MA_LK", "STT", "MA_DICH_VU", "MA_CHI_SO", "TEN_CHI_SO", "GIA_TRI", "DON_VI_DO", "MO_TA",
                "KET_LUAN", "NGAY_KQ", "MA_BS_DOC_KQ", "DU_PHONG"
            } },
            { "YT_kcb_dienbien", new string[] {
                "MA_LK", "STT", "DIEN_BIEN_LS", "GIAI_DOAN_BENH", "HOI_CHAN", "PHAU_THUAT", "THOI_DIEM_DBLS",
                "NGUOI_THUC_HIEN", "DU_PHONG"
            } },
            { "YT_kcb_hiv", new string[] {
                "MA_LK", "MA_THE_BHYT", "SO_CCCD", "NGAY_SINH", "GIOI_TINH", "DIA_CHI", "MATINH_CU_TRU",
                "MAHUYEN_CU_TRU", "MAXA_CU_TRU", "NGAYKD_HIV", "NOI_LAY_MAU_XN", "NOI_XN_KD", "NOI_BDDT_ARV",
                "BDDT_ARV", "MA_PHAC_DO_DIEU_TRI_BD", "MA_BAC_PHAC_DO_BD", "MA_LYDO_DTRI", "LOAI_DTRI_LAO",
                "SANG_LOC_LAO", "PHACDO_DTRI_LAO", "NGAYBD_DTRI_LAO", "NGAYKT_DTRI_LAO", "KQ_DTRI_LAO",
                "MA_LYDO_XNTL_VR", "NGAY_XN_TLVR", "KQ_XNTL_VR", "NGAY_KQ_XN_TLVR", "MA_LOAI_BN",
                "GIAI_DOAN_LAM_SANG", "NHOM_DOI_TUONG", "MA_TINH_TRANG_DK", "LAN_XN_PCR", "NGAY_XN_PCR",
                "NGAY_KQ_XN_PCR", "MA_KQ_XN_PCR", "NGAY_NHAN_TT_MANG_THAI", "NGAY_BAT_DAU_DT_CTX", "MA_XU_TRI",
                "NGAY_BAT_DAU_XU_TRI", "NGAY_KET_THUC_XU_TRI", "MA_PHAC_DO_DIEU_TRI", "MA_BAC_PHAC_DO",
                "SO_NGAY_CAP_THUOC_ARV", "NGAY_CHUYEN_PHAC_DO", "LY_DO_CHUYEN_PHAC_DO", "MA_CSKCB", "DU_PHONG"
            } },
            { "YT_kcb_giayravien", new string[] {
                "MA_LK", "SO_LUU_TRU", "MA_YTE", "MA_KHOA_RV", "NGAY_VAO", "NGAY_VAO_NOI_TRU", "NGAY_RA",
                "MA_DINH_CHI_THAI", "NGUYENNHAN_DINHCHI", "THOIGIAN_DINHCHI", "TUOI_THAI", "CHAN_DOAN_RV",
                "PP_DIEUTRI", "GHI_CHU", "MA_TTDV", "MA_BS", "TEN_BS", "NGAY_CT", "MA_CHA", "MA_ME", "MA_THE_TAM",
                "HO_TEN_CHA", "HO_TEN_ME", "SO_NGAY_NGHI", "NGOAITRU_TUNGAY", "NGOAITRU_DENNGAY", "DU_PHONG"
            } },
            { "YT_khambenhchuabenh", new string[] {
                "MA_LK", "MA_LOAI_KCB", "HO_TEN_CHA", "HO_TEN_ME", "NGUOI_GIAM_HO", "DON_VI", "NGAY_VAO",
                "NGAY_RA", "CHAN_DOAN_VAO", "CHAN_DOAN_RV", "QT_BENHLY", "TOMTAT_KQ", "PP_DIEUTRI", "NGAY_SINHCON",
                "NGAY_CONCHET", "SO_CONCHET", "KET_QUA_DTRI", "GHI_CHU", "MA_TTDV", "NGAY_CT", "MA_THE_TAM",
                "DU_PHONG"
            } },
            { "YT_kcb_chungsinh", new string[] {
                "MA_LK", "MA_BHXH_NND", "MA_THE_NND", "HO_TEN_NND", "NGAYSINH_NND", "MA_DANTOC_NND", "SO_CCCD_NND",
                "NGAYCAP_CCCD_NND", "NOICAP_CCCD_NND", "NOI_CU_TRU_NND", "MA_QUOCTICH", "MATINH_CU_TRU",
                "MAHUYEN_CU_TRU", "MAXA_CU_TRU", "HO_TEN_CHA", "MA_THE_TAM", "HO_TEN_CON", "GIOI_TINH_CON",
                "SO_CON", "LAN_SINH", "SO_CON_SONG", "CAN_NANG_CON", "NGAY_SINH_CON", "NOI_SINH_CON",
                "TINH_TRANG_CON", "SINHCON_PHAUTHUAT", "SINHCON_DUOI32TUAN", "GHI_CHU", "NGUOI_DO_DE",
                "NGUOI_GHI_PHIEU", "NGAY_CT", "SO", "QUYEN_SO", "MA_TTDV", "DU_PHONG"
            } },
            { "YT_kcb_nghiduongthai", new string[] {
                "MA_LK", "SO_SERI", "SO_CT", "SO_NGAY", "DON_VI", "CHAN_DOAN_RV", "TU_NGAY", "DEN_NGAY", "MA_TTDV",
                "TEN_BS", "MA_BS", "NGAY_CT", "DU_PHONG"
            } },
            { "YT_kcb_nghiviec_bhxh", new string[] {
                "MA_LK", "SO_CT", "SO_SERI", "SO_KCB", "DON_VI", "MA_BHXH", "MA_THE_BHYT", "CHAN_DOAN_RV",
                "PP_DIEUTRI", "MA_DINH_CHI_THAI", "NGUYENNHAN_DINHCHI", "TUOI_THAI", "SO_NGAY_NGHI", "TU_NGAY",
                "DEN_NGAY", "HO_TEN_CHA", "HO_TEN_ME", "MA_TTDV", "MA_BS", "NGAY_CT", "MA_THE_TAM", "MAU_SO",
                "DU_PHONG"
            } },
            { "YT_kcb_giamdinhyk", new string[] {
                "NGUOI_CHU_TRI", "CHUC_VU", "NGAY_HOP", "HO_TEN", "NGAY_SINH", "SO_CCCD", "NGAY_CAP_CCCD",
                "NOI_CAP_CCCD", "DIA_CHI", "MATINH_CU_TRU", "MAHUYEN_CU_TRU", "MAXA_CU_TRU", "MA_BHXH",
                "MA_THE_BHYT", "NGHE_NGHIEP", "DIEN_THOAI", "MA_DOI_TUONG", "KHAM_GIAM_DINH", "SO_BIEN_BAN",
                "TYLE_TTCT_CU", "DANG_HUONG_CHE_DO", "NGAY_CHUNG_TU", "SO_GIAY_GIOI_THIEU", "NGAY_DE_NGHI",
                "MA_DONVI", "GIOI_THIEU_CUA", "KET_QUA_KHAM", "SO_VAN_BAN_CAN_CU", "TYLE_TTCT_MOI",
                "TONG_TYLE_TTCT", "DANG_KHUYETTAT", "MUC_DO_KHUYETTAT", "DE_NGHI", "DUOC_XACDINH", "DU_PHONG"
            } },
            { "YT_kcb_chuyentuyen", new string[] {
                "MA_LK", "SO_HOSO", "SO_CHUYENTUYEN", "GIAY_CHUYEN_TUYEN", "MA_CSKCB", "MA_CSKCB_DI",
                "MA_CSKCB_DEN", "HO_TEN", "NGAY_SINH", "GIOI_TINH", "MA_QUOCTICH", "MA_DANTOC", "MA_NGHE_NGHIEP",
                "DIA_CHI", "MA_THE_BHYT", "GT_THE_DEN", "NGAY_VAO", "NGAY_VAO_NOI_TRU", "NGAY_RA", "DAU_HIEU_LS",
                "CHAN_DOAN_RV", "QT_BENHLY", "TOMTAT_KQ", "PP_DIEUTRI", "MA_BENH_CHINH", "MA_BENH_KT",
                "MA_BENH_YHCT", "TINH_TRANG_CT", "MA_LOAI_RV", "MA_LYDO_CT", "HUONG_DIEU_TRI", "PHUONGTIEN_VC",
                "HOTEN_NGUOI_HT", "CHUCDANH_NGUOI_HT", "MA_BAC_SI", "MA_TTDV", "DU_PHONG"
            } },
            { "YT_kcb_henkhamlai", new string[] {
                "MA_LK", "SO_GIAYHEN_KL", "MA_CSKCB", "HO_TEN", "NGAY_SINH", "GIOI_TINH", "DIA_CHI", "MA_THE_BHYT",
                "GT_THE_DEN", "NGAY_VAO", "NGAY_VAO_NOI_TRU", "NGAY_RA", "NGAY_HEN_KL", "CHAN_DOAN_RV",
                "MA_BENH_CHINH", "MA_BENH_KT", "MA_BENH_YHCT", "MA_DOITUONG_KCB", "MA_BAC_SI", "MA_TTDV",
                "NGAY_CT", "DU_PHONG"
            } },
            { "YT_kcb_lao", new string[] {
                "MA_LK", "STT", "MA_BN", "HO_TEN", "SO_CCCD", "PHANLOAI_LAO_VITRI", "PHANLOAI_LAO_TS",
                "PHANLOAI_LAO_HIV", "PHANLOAI_LAO_VK", "PHANLOAI_LAO_KT", "LOAI_DTRI_LAO", "NGAYBD_DTRI_LAO",
                "PHACDO_DTRI_LAO", "NGAYKT_DTRI_LAO", "KET_QUA_DTRI_LAO", "MA_CSKCB", "NGAYKD_HIV", "BDDT_ARV",
                "NGAY_BAT_DAU_DT_CTX", "DU_PHONG"
            } },
            { "YT_kcb_checkin", new string[] {
                "MA_LK", "STT", "MA_BN", "HO_TEN", "SO_CCCD", "NGAY_SINH", "GIOI_TINH", "MA_THE_BHYT", "MA_DKBD",
                "GT_THE_TU", "GT_THE_DEN", "MA_DOITUONG_KCB", "NGAY_VAO", "NGAY_VAO_NOI_TRU", "LY_DO_VNT",
                "MA_LY_DO_VNT", "MA_LOAI_KCB", "MA_CSKCB", "MA_DICH_VU", "TEN_DICH_VU", "MA_THUOC", "TEN_THUOC",
                "MA_VAT_TU", "TEN_VAT_TU", "NGAY_YL", "DU_PHONG"
            } },
            { "YT_ksk_tre_duoi6", new string[] {
                "HO_TEN", "NGAY_SINH", "SO_CCCD", "TUAN_THAI", "SINH_NON", "GIOI_TINH", "MA_DANTOC", "NHOM_MAU",
                "DIA_CHI", "MATINH_CU_TRU", "MAXA_CU_TRU", "HO_TEN_NGUOI_DI_CUNG", "SO_CCCD_NGUOI_DI_CUNG",
                "MOI_QUAN_HE", "DIEN_THOAI_NGUOI_DI_CUNG", "TS_BAN_THAN_CO", "TS_BAN_THAN", "TS_GIA_DINH_CO",
                "TS_GIA_DINH", "TS_TIEP_XUC_LAO", "LUOT_KHAM", "MA_CSKCB", "MA_CSKCB_GLN", "DOI_TUONG",
                "NGUON_CHI_TRA", "MA_LOAI_KCB", "NGAY_KHAM", "NHIET_DO", "DG_NHIET_DO", "MACH", "DG_MACH",
                "NHIP_THO", "DG_NHIP_THO", "CHIEU_DAI", "CHIEU_DAI_TUOI_SD", "CAN_NANG", "CAN_NANG_TUOI_SD",
                "VONG_DAU", "DG_VONG_DAU", "CHU_VI_CANH_TAY", "DD_BINH_THUONG", "PHU_DINH_DUONG", "THIEU_MAU",
                "COI_XUONG", "SUY_DINH_DUONG", "THUA_CAN_BEO_PHI", "PT_TINH_THAN", "PT_VAN_DONG", "NGUY_CO_TU_KY",
                "TC_LAO_SO_SINH", "TC_VGB_MUI1", "TC_DAY_DU", "MAU_SAC_DA", "LONG_BAN_TAY", "THOP",
                "KICH_THUOC_DAU", "VAN_DONG_CO", "KHOI_BAT_THUONG_DAU_CO", "VI_TRI_MAT", "MI_MAT_KET_MAC",
                "LAC_MAT", "DONG_TU", "TAI_MANG_NHI", "DAP_UNG_AM_THANH", "KHOI_SUNG_SAU_TAI", "CHAY_MU_TAI",
                "HINH_DANG_MUI", "CHAY_NUOC_MUI", "NGHET_MUI", "HONG", "HINH_DANG_MIENG", "RANG_SUA_SO_SINH",
                "HINH_DANG_LUOI", "DINH_THANG_LUOI", "NAM_MIENG", "CAM_NHO", "SAU_RANG", "NHIP_THO_KHONG_DEU",
                "THO_RUT_LOM", "TIENG_THO_BAT_THUONG", "SUY_HO_HAP", "NGHE_PHOI", "VI_TRI_MOM_TIM",
                "MACH_NGOAI_VI", "NGHE_TIM", "HINH_DANG_BUNG_RON", "GAN_LACH_TO", "KHOI_BAT_THUONG_BUNG",
                "LO_HAU_MON", "CQ_SINH_DUC_NGOAI", "VAN_DONG_KHONG_DOI_XUNG", "PX_BU", "PX_NAM", "PX_MORO",
                "TRUONG_LUC_CO", "KHOP_HANG", "PX_CO", "LUNG_COT_SONG", "TU_CHI_KHOP", "DANG_DI", "KL_BINH_THUONG",
                "KL_NGUY_CO_LAO", "KL_CO_VAN_DE", "KL_BENH", "KL_VAN_DE_SUC_KHOE", "HEN_KHAM_LAN_SAU",
                "CHUYEN_CSKCB", "CKS_NGUOI_KET_LUAN", "CKS_CSKB"
            } },
            { "YT_ksk_6_18", new string[] {
                "HO_TEN", "GIOI_TINH", "NGAY_SINH", "DIEN_THOAI", "MA_DANTOC", "SO_CCCD", "NGAY_CAP", "NOI_CAP",
                "HO_TEN_NGUOI_GIAM_HO", "SO_CCCD_NGUOI_GIAM_HO", "DIA_CHI", "MATINH_CU_TRU", "MAXA_CU_TRU",
                "DIEN_THOAI_NGUOI_GIAM_HO", "LY_DO_KHAM", "NHOM_MAU", "LUOT_KHAM", "MA_CSKCB", "MA_CSKCB_GLN",
                "DOI_TUONG", "NGUON_CHI_TRA", "MA_LOAI_KCB", "NGAY_KHAM", "TS_GIA_DINH_CO", "TS_GIA_DINH",
                "SAN_KHOA_BINH_THUONG", "SAN_KHOA_KHONG_BT", "BENH_SAN_KHOA", "TC_BCG", "TC_BH_HG_UV", "TC_SOI",
                "TC_BAI_LIET", "TC_VNNB", "TC_VGB", "TC_KHAC", "TS_BAN_THAN_CO", "TS_BAN_THAN", "DANG_DIEU_TRI",
                "BENH_THUOC_DANG_DUNG", "CHIEU_CAO", "CAN_NANG", "BMI", "MACH", "HUYET_AP", "PL_THE_LUC",
                "KQ_TUAN_HOAN", "CKS_TUAN_HOAN", "KQ_HO_HAP", "CKS_HO_HAP", "KQ_TIEU_HOA", "CKS_TIEU_HOA",
                "KQ_THAN_TN_SD", "CKS_THAN_TN_SD", "KQ_THAN_KINH", "CKS_THAN_KINH", "KQ_TAM_THAN", "CKS_TAM_THAN",
                "KQ_LAM_SANG_KHAC", "CKS_LAM_SANG_KHAC", "TL_KHONG_KINH_MP", "TL_KHONG_KINH_MT", "TL_CO_KINH_MP",
                "TL_CO_KINH_MT", "BENH_MAT", "CKS_MAT", "THINH_LUC_TT_NOI_THUONG", "THINH_LUC_TT_NOI_THAM",
                "THINH_LUC_TP_NOI_THUONG", "THINH_LUC_TP_NOI_THAM", "BENH_TMH", "CKS_TMH", "HAM_TREN", "HAM_DUOI",
                "BENH_RHM", "CKS_RHM", "DV_CLS", "TEN_CHI_SO_CLS", "GIA_TRI_CLS", "DON_VI_CLS", "MO_TA_CLS",
                "KET_LUAN_CLS", "CKS_CLS", "PL_SUC_KHOE", "KL_BENH", "TINH_TRANG_SUC_KHOE", "CKS_NGUOI_KET_LUAN",
                "CKS_CSKB"
            } },
            { "YT_ksk_tu18", new string[] {
                "HO_TEN", "GIOI_TINH", "NGAY_SINH", "MA_DANTOC", "SO_CCCD", "NGAY_CAP", "NOI_CAP", "DIA_CHI",
                "MATINH_CU_TRU", "MAXA_CU_TRU", "MA_NGHE_NGHIEP", "NOI_LAM_VIEC", "DIEN_THOAI", "NHOM_MAU",
                "LY_DO_KHAM", "LUOT_KHAM", "MA_CSKCB", "MA_CSKCB_GLN", "DOI_TUONG", "NGUON_CHI_TRA", "MA_LOAI_KCB",
                "NGAY_KHAM", "TS_GIA_DINH_CO", "TS_GIA_DINH", "TS_BENH_5_NAM", "TS_THAN_KINH", "TS_MAT", "TS_TAI",
                "TS_TIM_MACH", "TS_PT_TIM_MACH", "TS_TANG_HUYET_AP", "TS_KHO_THO", "TS_PHOI", "TS_THAN",
                "TS_NGHIEN_RUOU", "TS_DAI_THAO_DUONG", "TS_TAM_THAN", "TS_MAT_Y_THUC", "TS_NGAT", "TS_TIEU_HOA",
                "TS_GIAC_NGU", "TS_TAI_BIEN", "TS_COT_SONG", "TS_DUNG_RUOU", "TS_MA_TUY", "TS_BENH_KHAC",
                "TS_TEN_BENH_KHAC", "DANG_DIEU_TRI", "TS_BAN_THAN", "THUOC_DANG_DUNG", "TS_THAI_SAN",
                "BENH_THAI_SAN", "THUOC_THAI_SAN", "CHIEU_CAO", "CAN_NANG", "BMI", "MACH", "HUYET_AP",
                "PL_THE_LUC", "KQ_TUAN_HOAN", "PL_TUAN_HOAN", "CKS_TUAN_HOAN", "KQ_HO_HAP", "PL_HO_HAP",
                "CKS_HO_HAP", "KQ_TIEU_HOA", "PL_TIEU_HOA", "CKS_TIEU_HOA", "KQ_THAN_TN_SD", "PL_THAN_TN_SD",
                "CKS_THAN_TN_SD", "KQ_NOI_TIET", "PL_NOI_TIET", "CKS_NOI_TIET", "KQ_CO_XUONG_KHOP",
                "PL_CO_XUONG_KHOP", "CKS_CO_XUONG_KHOP", "KQ_THAN_KINH", "PL_THAN_KINH", "CKS_THAN_KINH",
                "KQ_TAM_THAN", "PL_TAM_THAN", "CKS_TAM_THAN", "KQ_NGOAI_KHOA", "PL_NGOAI_KHOA", "CKS_NGOAI_KHOA",
                "KQ_DA_LIEU", "PL_DA_LIEU", "CKS_DA_LIEU", "KQ_SAN_PHU_KHOA", "PL_SAN_PHU_KHOA",
                "CKS_SAN_PHU_KHOA", "TL_KHONG_KINH_MP", "TL_KHONG_KINH_MT", "TL_CO_KINH_MP", "TL_CO_KINH_MT",
                "BENH_MAT", "PL_MAT", "CKS_MAT", "THINH_LUC_TT_NOI_THUONG", "THINH_LUC_TT_NOI_THAM",
                "THINH_LUC_TP_NOI_THUONG", "THINH_LUC_TP_NOI_THAM", "BENH_TMH", "PL_TMH", "CKS_TMH", "HAM_TREN",
                "HAM_DUOI", "BENH_RHM", "PL_RHM", "CKS_RHM", "DV_CLS", "TEN_CHI_SO_CLS", "GIA_TRI_CLS",
                "DON_VI_CLS", "MO_TA_CLS", "KET_LUAN_CLS", "CKS_CLS", "PL_SUC_KHOE", "KL_BENH",
                "TINH_TRANG_SUC_KHOE", "CKS_NGUOI_KET_LUAN", "CKS_CSKB"
            } },
            { "YT_donthuoc_chung", new string[] {
                "MA_DON_THUOC", "TEN_DON_VI", "DIA_CHI", "DIEN_THOAI", "HO_TEN", "SO_CCCD", "NGAY_SINH",
                "CAN_NANG", "GIOI_TINH", "MA_THE_BHYT", "NOI_CU_TRU", "CHAN_DOAN", "THUOC_DIEU_TRI", "LOI_DAN",
                "NGAY_KE_DON", "BAC_SY_KE_DON", "SDT_LIEN_HE", "HO_TEN_NGUOI_DUA_TRE"
            } },
            { "YT_donthuoc_n", new string[] {
                "MA_DON_THUOC", "TEN_DON_VI", "DIA_CHI", "DIEN_THOAI", "HO_TEN", "SO_CCCD", "NGAY_SINH",
                "CAN_NANG", "GIOI_TINH", "MA_THE_BHYT", "NOI_CU_TRU", "CHAN_DOAN", "DOT_DIEU_TRI",
                "NGAY_BAT_DAU_DOT", "NGAY_KET_THUC_DOT", "THUOC_DIEU_TRI", "LOI_DAN", "NGAY_KE_DON",
                "BAC_SY_KE_DON", "SDT_LIEN_HE", "HO_TEN_NGUOI_DUA_TRE", "SO_CCCD_NGUOI_NHAN"
            } },
            { "YT_donthuoc_h", new string[] {
                "MA_DON_THUOC", "TEN_DON_VI", "DIA_CHI", "DIEN_THOAI", "HO_TEN", "SO_CCCD", "NGAY_SINH",
                "CAN_NANG", "GIOI_TINH", "MA_THE_BHYT", "NOI_CU_TRU", "CHAN_DOAN", "THUOC_DIEU_TRI", "LOI_DAN",
                "NGAY_KE_DON", "BAC_SY_KE_DON", "SDT_LIEN_HE", "HO_TEN_NGUOI_DUA_TRE", "SO_CCCD_NGUOI_NHAN"
            } },
            { "YT_donthuoc_ngoaitru", new string[] {
                "MA_LK", "STT", "SO_DON_THUOC", "MA_THUOC", "TEN_THUOC", "TEN_HOAT_CHAT", "HAM_LUONG",
                "DANG_BAO_CHE", "DON_VI_TINH", "DUONG_DUNG", "LIEU_DUNG", "CACH_DUNG", "SO_LUONG", "SO_NGAY_DUNG",
                "DON_GIA", "THANH_TIEN", "TYLE_TT_BH", "QUY_BHYT_TT", "NGUOI_BENH_TT", "NGAY_KE_DON", "MA_BAC_SI",
                "HO_TEN_BAC_SI", "SO_CCHN_BAC_SI", "MA_KHOA", "CHAN_DOAN_KE_DON", "MA_BENH", "DAN_DO",
                "NGAY_CAP_THUOC", "TRANG_THAI_DON", "MA_NHA_THUOC", "SO_DANG_KY", "GHI_CHU"
            } },
            { "YT_ssk_hanhchinh", new string[] {
                "ID_BENH_NHAN", "HO_TEN", "NGAY_SINH", "GIOI_TINH", "MA_DANTOC", "MA_QUOCTICH", "MA_NGHE_NGHIEP",
                "SO_CCCD", "MA_THE_BHYT", "GT_THE_TU", "GT_THE_DEN", "TEN_NOI_DKBD", "MA_DKBD", "DIEN_THOAI",
                "DIA_CHI", "MATINH_CU_TRU", "MAXA_CU_TRU", "NGAY_TAO", "NGAY_CAP_NHAT"
            } },
            { "YT_ssk_nguoidaidien", new string[] {
                "ID_NGUOI_DAI_DIEN", "ID_BENH_NHAN", "HO_TEN", "MOI_QUAN_HE", "SO_CCCD", "DIEN_THOAI",
                "QUAN_LY_SO_SK", "HIEN_THI_VNEID"
            } },
            { "YT_ssk_tiensu", new string[] {
                "ID_TIEN_SU", "ID_BENH_NHAN", "NGAY_VAO", "NGAY_RA", "MA_CSKCB", "TEN_CSKCB", "CHAN_DOAN_RV",
                "MA_BENH_CHINH", "TEN_BENH_ICD10", "THOI_GIAN_GHI_NHAN"
            } },
            { "YT_ssk_dotkham", new string[] {
                "ID_DOT_KHAM", "ID_BENH_NHAN", "MA_CSKCB", "TEN_CSKCB", "MA_CSKCB_CHUYEN_DI",
                "TEN_CSKCB_CHUYEN_DI", "LY_DO_KHAM", "LOAI_HINH_KCB", "NGAY_VAO", "NGAY_RA", "KET_QUA_DTRI",
                "TINH_TRANG_RV", "MA_CSKCB_CHUYEN_DEN", "TEN_CSKCB_CHUYEN_DEN", "NGAY_TAO", "NGAY_CAP_NHAT"
            } },
            { "YT_ssk_chandoan", new string[] {
                "ID_CHAN_DOAN", "ID_DOT_KHAM", "THU_TU", "CHAN_DOAN", "MA_BENH", "TEN_BENH_ICD10", "GHI_CHU"
            } },
            { "YT_ssk_canlamsang", new string[] {
                "ID_KET_QUA_CLS", "ID_DOT_KHAM", "LOAI_CLS", "MA_NHOM_CLS", "TEN_NHOM_CLS", "MA_CLS", "TEN_CLS",
                "MA_CHI_SO", "TEN_CHI_SO", "KET_QUA", "KHOANG_THAM_CHIEU", "KET_LUAN", "NGAY_GIO_THUC_HIEN",
                "LINK_KET_QUA"
            } },
            { "YT_ssk_thuoc", new string[] {
                "ID_DONG_THUOC", "ID_DOT_KHAM", "MA_THUOC", "TEN_THUOC", "DON_VI_TINH", "DUONG_DUNG", "SO_LUONG",
                "LIEU_DUNG", "CACH_DUNG", "NGAY_KE_DON"
            } },
            { "YT_ssk_pttt", new string[] {
                "ID_PTTT", "ID_DOT_KHAM", "MA_PTTT", "TEN_PTTT", "MO_TA", "NGAY_GIO_THUC_HIEN", "BAC_SI_THUC_HIEN"
            } },
            { "YT_ssk_tomtat", new string[] {
                "ID_TOM_TAT", "ID_DOT_KHAM", "TOM_TAT_BENH_SU", "TOM_TAT_CLS", "TOM_TAT_PP_DIEU_TRI",
                "HUONG_DIEU_TRI", "BAC_SI_KY_SO", "SDT_BAC_SI", "NGAY_GIO_KY_SO", "CHU_KY_SO"
            } },
            { "YT_nguoihanhnghe", new string[] {
                "HO_TEN", "NGAY_SINH", "GIOI_TINH", "DIEN_THOAI", "EMAIL", "MA_QUOCTICH", "LOAI_DINH_DANH",
                "SO_CCCD", "NGAY_CAP_DINH_DANH", "MA_NOI_CAP_DINH_DANH", "TEN_NOI_CAP_DINH_DANH", "MATINH_CU_TRU",
                "TEN_TINH", "MAXA_CU_TRU", "TEN_XA", "DIA_CHI", "SO_CCHN", "NGAY_CAP_CCHN", "MA_NOI_CAP_CCHN",
                "TEN_NOI_CAP_CCHN", "VAN_BANG", "PHAM_VI_CHUYEN_MON", "LINK_CCHN"
            } },
            { "YT_cosokcb", new string[] {
                "MA_SO_THUE", "MA_BHYT", "MA_TCTK", "CAP_DON_VI", "TEN_DON_VI", "ID_CQ_QUAN_LY", "TEN_CQ_QUAN_LY",
                "EMAIL", "DIEN_THOAI", "SO_GPHD", "NGAY_CAP_GPHD", "MA_NOI_CAP", "TEN_NOI_CAP", "TRANG_THAI",
                "TINH_TRANG", "NGUOI_CHIU_TRACH_NHIEM", "MA_TINH", "TEN_TINH", "MA_XA", "TEN_XA", "DIA_CHI",
                "KINH_DO", "VI_DO", "MA_GLN", "MA_LOAI_HINH", "TEN_LOAI_HINH", "MA_PHAN_TUYEN", "TEN_PHAN_TUYEN",
                "MA_HINH_THUC_TC", "TEN_HINH_THUC_TC", "SO_XE_CAP_CUU", "BENH_AN_DIEN_TU", "TRIEN_KHAI_QD06",
                "MA_CHUYEN_KHOA", "TEN_CHUYEN_KHOA"
            } },
            { "YT_thietbi", new string[] {
                "ID", "MA_CSKCB", "TEN_THIET_BI", "KY_HIEU", "CONG_TY_SX", "NUOC_SX", "NAM_SX", "NAM_SU_DUNG",
                "MA_MAY", "SO_LUU_HANH"
            } },
            { "YT_dm_kythuat", new string[] {
                "ID", "STT_KY_THUAT", "TEN_CHUONG", "MA_LIEN_KET", "TEN_KY_THUAT", "NGAY_AP_DUNG", "NGAY_TAO",
                "NGAY_CAP_NHAT"
            } },
            { "YT_dm_loaicoso", new string[] {
                "ID", "STT", "MA_LOAI", "TEN_LOAI", "MO_TA"
            } },
            { "YT_gia_khambenh", new string[] {
                "ID", "ID_LOAI_CO_SO", "DON_GIA", "DON_VI_TINH", "SO_THONG_TU", "NGAY_BAN_HANH", "TRANG_THAI",
                "GHI_CHU"
            } },
            { "YT_dm_dichvugiuong", new string[] {
                "ID", "MA_DICH_VU", "TEN_DICH_VU", "ID_DICH_VU_CHA"
            } },
            { "YT_dm_hangbenhvien", new string[] {
                "ID", "MA_HANG", "TEN_HANG"
            } },
            { "YT_gia_ngaygiuong", new string[] {
                "ID", "ID_DICH_VU", "ID_HANG_BV", "GIA_TIEN", "SO_THONG_TU", "GHI_CHU"
            } },
            { "YT_dm_dichvukythuat", new string[] {
                "ID", "STT_THONG_TU", "STT_TT37", "MA_DICH_VU_BYT", "TEN_DICH_VU", "ID_CHA"
            } },
            { "YT_gia_dichvukythuat", new string[] {
                "ID", "ID_DICH_VU", "GIA", "SO_THONG_TU", "GHI_CHU", "TRANG_THAI"
            } },
            { "YT_chiphi_kcb", new string[] {
                "ID", "ID_TONG_HOP", "MA_CSKCB", "HINH_THUC_KCB", "MA_LOAI_KCB", "HO_TEN", "NGAY_SINH",
                "GIOI_TINH", "MA_THE_BHYT", "MA_BENH_CHINH", "NGAY_VAO", "NGAY_VAO_NOI_TRU", "NGAY_RA",
                "SO_NGAY_DTRI", "T_TONGCHI", "T_PHAMVI_BHYT", "T_BHTT", "T_BNCCT", "T_NGUONKHAC", "T_BNTT",
                "NGAY_TAO", "NGAY_CAP_NHAT"
            } },
        };
    }
}
