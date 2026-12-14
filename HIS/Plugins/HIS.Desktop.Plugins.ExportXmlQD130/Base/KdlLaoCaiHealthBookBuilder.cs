/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2026 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 */
using HIS.Desktop.LocalStorage.BackendData;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace HIS.Desktop.Plugins.ExportXmlQD130.Base
{
    /// <summary>
    /// Viec TN-217: 9 bang so suc khoe (YT_ssk_*).
    /// Quy tac tung truong: common\TN217-phan-tich-kho-DL-Lao-Cai-v2.1\kiem-lai\03_anh_xa_sosuckhoe.csv (cot CachLay)
    /// + 00-KET-LUAN-CHOT.txt muc 3.1, 3.3, 5.
    /// IdBanGhi = MaCoSo_ID cua tung bang (mau body Postman v2.1). Khoa lien ket: ID_BENH_NHAN = HIS_PATIENT.ID,
    /// ID_DOT_KHAM = HIS_TREATMENT.ID (dung chung cho moi bang con).
    /// Dinh dang: DateTime "yyyy-MM-ddTHH:mm:ss", Date "dd/MM/yyyy" (theo mau body Postman); chuoi ngay QD 3176 theo do dai dac ta.
    /// </summary>
    public static class KdlLaoCaiHealthBookBuilder
    {
        /// <summary>Dung ban ghi cua 1 ho so. Ho so khong co du lieu loai nao thi khong tra bang do.</summary>
        public static List<KdlLaoCaiTable> Build(KdlLaoCaiBuildContext c)
        {
            List<KdlLaoCaiTable> tables = new List<KdlLaoCaiTable>();
            try
            {
                if (c == null || c.Treatment == null) return tables;
                V_HIS_TREATMENT_12 treatment = c.Treatment;

                //Du lieu dung chung nhieu bang: goi 1 lan
                HIS_PATIENT patient = KdlLaoCaiApi.Get<HIS_PATIENT>("api/HisPatient/Get", new HisPatientFilter { ID = treatment.PATIENT_ID }).FirstOrDefault();

                List<HIS_SERVICE_REQ> serviceReqs = KdlLaoCaiApi.Get<HIS_SERVICE_REQ>("api/HisServiceReq/Get", new HisServiceReqFilter { TREATMENT_ID = treatment.ID })
                    .Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE).ToList();
                Dictionary<long, HIS_SERVICE_REQ> dicServiceReq = new Dictionary<long, HIS_SERVICE_REQ>();
                foreach (HIS_SERVICE_REQ req in serviceReqs) dicServiceReq[req.ID] = req;

                //Dich vu cua ho so: tu tai (c.SereServs da loc theo doi tuong dang chon o man XML 130). Bo dong xoa, dong khong thuc hien.
                List<V_HIS_SERE_SERV_2> sereServs = KdlLaoCaiApi.Get<V_HIS_SERE_SERV_2>("api/HisSereServ/GetView2", new HisSereServView2Filter { TREATMENT_ID = treatment.ID })
                    .Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE && o.IS_NO_EXECUTE != 1).ToList();

                //Thu tu: bang cha truoc (hanh chinh, dot kham) roi bang con
                AddHanhChinh(tables, c, patient);
                AddNguoiDaiDien(tables, c, patient);
                AddTienSu(tables, c);
                AddDotKham(tables, c, serviceReqs);
                AddChanDoan(tables, c);
                AddCanLamSang(tables, c, patient, sereServs, dicServiceReq);
                AddThuoc(tables, c, dicServiceReq);
                AddPttt(tables, c, sereServs, dicServiceReq);
                AddTomTat(tables, c);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
            return tables;
        }

        #region YT_ssk_hanhchinh
        /// <summary>1 ban ghi / nguoi benh (HIS_PATIENT). IdBanGhi = MaCoSo_ID_BENH_NHAN.</summary>
        private static void AddHanhChinh(List<KdlLaoCaiTable> tables, KdlLaoCaiBuildContext c, HIS_PATIENT patient)
        {
            try
            {
                if (patient == null)
                {
                    LogSystem.Warn("KdlLaoCai - So SK: khong tai duoc HIS_PATIENT, bo qua YT_ssk_hanhchinh. PATIENT_ID: " + c.Treatment.PATIENT_ID);
                    return;
                }

                //NGAY_SINH nhu XML1: chi co nam sinh -> yyyy + "00000000"; con lai cat 12 ky tu (yyyyMMddHHmm)
                string ngaySinh = "";
                string dob = patient.DOB.ToString(CultureInfo.InvariantCulture);
                if (patient.IS_HAS_NOT_DAY_DOB == 1)
                    ngaySinh = dob.Length >= 4 ? dob.Substring(0, 4) + "00000000" : "";
                else
                    ngaySinh = KdlLaoCaiApi.Time(patient.DOB, "yyyyMMddHHmm");

                //Tinh/xa nhu XML1: co ca ma tinh va ma xa thuong tru thi dung, nguoc lai dung ma HT_*
                string maTinh, maXa;
                if (!string.IsNullOrEmpty(patient.PROVINCE_CODE) && !string.IsNullOrEmpty(patient.COMMUNE_CODE))
                {
                    maTinh = patient.PROVINCE_CODE;
                    maXa = patient.COMMUNE_CODE;
                }
                else
                {
                    maTinh = patient.HT_PROVINCE_CODE;
                    maXa = patient.HT_COMMUNE_CODE;
                }

                string id = KdlLaoCaiApi.Num(patient.ID);
                KdlLaoCaiApi.Add(tables, "YT_ssk_hanhchinh", KdlLaoCaiApi.Rec(c.Id(id),
                    "ID_BENH_NHAN", id,
                    "HO_TEN", patient.VIR_PATIENT_NAME,
                    "NGAY_SINH", ngaySinh,
                    "GIOI_TINH", KdlLaoCaiApi.Gender(patient.GENDER_ID),
                    "MA_DANTOC", patient.ETHNIC_CODE,
                    "MA_QUOCTICH", patient.MPS_NATIONAL_CODE, //nhu XML1 130 (ma TT 07/2016/TT-BCA)
                    "MA_NGHE_NGHIEP", patient.CAREER_CODE,
                    "SO_CCCD", FirstNotEmpty(patient.CCCD_NUMBER, patient.CMND_NUMBER, patient.PASSPORT_NUMBER),
                    "MA_THE_BHYT", patient.TDL_HEIN_CARD_NUMBER, //so SK theo nguoi -> the gan nhat tren HIS_PATIENT
                    "GT_THE_TU", KdlLaoCaiApi.Time(patient.TDL_HEIN_CARD_FROM_TIME, "yyyyMMdd"),
                    "GT_THE_DEN", KdlLaoCaiApi.Time(patient.TDL_HEIN_CARD_TO_TIME, "yyyyMMdd"),
                    "TEN_NOI_DKBD", patient.TDL_HEIN_MEDI_ORG_NAME,
                    "MA_DKBD", patient.TDL_HEIN_MEDI_ORG_CODE,
                    "DIEN_THOAI", FirstNotEmpty(patient.MOBILE, patient.PHONE),
                    "DIA_CHI", patient.ADDRESS,
                    "MATINH_CU_TRU", maTinh,
                    "MAXA_CU_TRU", maXa,
                    "NGAY_TAO", KdlLaoCaiApi.Time(patient.CREATE_TIME, "yyyy-MM-ddTHH:mm:ss"),
                    "NGAY_CAP_NHAT", KdlLaoCaiApi.Time(patient.MODIFY_TIME, "yyyy-MM-ddTHH:mm:ss")));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }
        #endregion

        #region YT_ssk_nguoidaidien
        /// <summary>
        /// HIS chi luu 1 nguoi than tren chinh dong HIS_PATIENT (RELATIVE_*) -> ID_NGUOI_DAI_DIEN = HIS_PATIENT.ID (quan he 1-1).
        /// Chi gui khi RELATIVE_NAME co gia tri. QUAN_LY_SO_SK, HIEN_THI_VNEID gui "0" (00-KET-LUAN muc 3.1, da chot 14/12/2026).
        /// Chua dung HIS_KSK_RELATION (CSV ghi can chot nguon chinh).
        /// </summary>
        private static void AddNguoiDaiDien(List<KdlLaoCaiTable> tables, KdlLaoCaiBuildContext c, HIS_PATIENT patient)
        {
            try
            {
                if (patient == null || string.IsNullOrWhiteSpace(patient.RELATIVE_NAME)) return;

                string id = KdlLaoCaiApi.Num(patient.ID);
                KdlLaoCaiApi.Add(tables, "YT_ssk_nguoidaidien", KdlLaoCaiApi.Rec(c.Id(id),
                    "ID_NGUOI_DAI_DIEN", id,
                    "ID_BENH_NHAN", id,
                    "HO_TEN", patient.RELATIVE_NAME,
                    "MOI_QUAN_HE", patient.RELATIVE_TYPE,
                    "SO_CCCD", patient.RELATIVE_CMND_NUMBER,
                    "DIEN_THOAI", FirstNotEmpty(patient.RELATIVE_MOBILE, patient.RELATIVE_PHONE),
                    "QUAN_LY_SO_SK", "0",
                    "HIEN_THI_VNEID", "0"));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }
        #endregion

        #region YT_ssk_tiensu
        /// <summary>
        /// Tien su = cac dot dieu tri cu (da ket thuc) cua nguoi benh trong HIS: moi dot 1 dong, ID_TIEN_SU = HIS_TREATMENT.ID.
        /// "Cu" = vao vien truoc dot dang gui (IN_TIME nho hon), khac dot dang gui.
        /// </summary>
        private static void AddTienSu(List<KdlLaoCaiTable> tables, KdlLaoCaiBuildContext c)
        {
            try
            {
                V_HIS_TREATMENT_12 current = c.Treatment;
                List<HIS_TREATMENT> olds = KdlLaoCaiApi.Get<HIS_TREATMENT>("api/HisTreatment/Get", new HisTreatmentFilter { PATIENT_ID = current.PATIENT_ID, IS_PAUSE = true })
                    .Where(o => o.ID != current.ID && o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE && o.IN_TIME < current.IN_TIME)
                    .OrderBy(o => o.IN_TIME).ToList();
                if (olds.Count == 0) return;

                Dictionary<long, HIS_BRANCH> dicBranch = new Dictionary<long, HIS_BRANCH>();
                foreach (HIS_BRANCH b in BackendDataWorker.Get<HIS_BRANCH>()) dicBranch[b.ID] = b;

                foreach (HIS_TREATMENT tr in olds)
                {
                    HIS_BRANCH branch;
                    dicBranch.TryGetValue(tr.BRANCH_ID, out branch);

                    string id = KdlLaoCaiApi.Num(tr.ID);
                    KdlLaoCaiApi.Add(tables, "YT_ssk_tiensu", KdlLaoCaiApi.Rec(c.Id(id),
                        "ID_TIEN_SU", id,
                        "ID_BENH_NHAN", KdlLaoCaiApi.Num(tr.PATIENT_ID),
                        "NGAY_VAO", KdlLaoCaiApi.Time(tr.IN_TIME, "yyyyMMddHHmm"),
                        "NGAY_RA", KdlLaoCaiApi.Time(tr.OUT_TIME, "yyyyMMddHHmm"),
                        "MA_CSKCB", branch != null ? branch.HEIN_MEDI_ORG_CODE : "",
                        "TEN_CSKCB", branch != null ? branch.BRANCH_NAME : "",
                        "CHAN_DOAN_RV", tr.ICD_NAME + ";" + tr.ICD_TEXT, //nhu CHAN_DOAN_RV XML1
                        "MA_BENH_CHINH", JoinIcd(tr.ICD_CODE, tr.ICD_SUB_CODE),
                        "TEN_BENH_ICD10", tr.ICD_NAME,
                        "THOI_GIAN_GHI_NHAN", KdlLaoCaiApi.Time(tr.OUT_TIME ?? tr.MODIFY_TIME, "yyyy-MM-ddTHH:mm:ss")));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }
        #endregion

        #region YT_ssk_dotkham
        /// <summary>1 ban ghi / ho so (HIS_TREATMENT). IdBanGhi = MaCoSo_ID_DOT_KHAM.</summary>
        private static void AddDotKham(List<KdlLaoCaiTable> tables, KdlLaoCaiBuildContext c, List<HIS_SERVICE_REQ> serviceReqs)
        {
            try
            {
                V_HIS_TREATMENT_12 t = c.Treatment;

                //LY_DO_KHAM: ly do vao vien cua ho so (= LY_DO_VV XML1), rong thi cua phieu kham chinh
                string lyDoKham = t.HOSPITALIZATION_REASON;
                if (string.IsNullOrWhiteSpace(lyDoKham))
                {
                    HIS_SERVICE_REQ mainExam = serviceReqs.FirstOrDefault(o => o.IS_MAIN_EXAM == 1 && !string.IsNullOrWhiteSpace(o.HOSPITALIZATION_REASON));
                    if (mainExam != null) lyDoKham = mainExam.HOSPITALIZATION_REASON;
                }

                //LOAI_HINH_KCB: cap cuu -> 3; dieu tri noi tru -> 2; kham / ngoai tru / ban ngay -> 1; dien khac (TYT xa, nhan thuoc) de rong
                string loaiHinh = "";
                if (t.IS_EMERGENCY == 1)
                    loaiHinh = "3";
                else if (t.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU)
                    loaiHinh = "2";
                else if (t.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM
                    || t.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU
                    || t.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU_MANTINH
                    || t.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTBANNGAY)
                    loaiHinh = "1";

                string id = KdlLaoCaiApi.Num(t.ID);
                KdlLaoCaiApi.Add(tables, "YT_ssk_dotkham", KdlLaoCaiApi.Rec(c.Id(id),
                    "ID_DOT_KHAM", id,
                    "ID_BENH_NHAN", KdlLaoCaiApi.Num(t.PATIENT_ID),
                    "MA_CSKCB", c.Branch != null ? c.Branch.HEIN_MEDI_ORG_CODE : t.HEIN_MEDI_ORG_CODE,
                    "TEN_CSKCB", c.Branch != null ? c.Branch.BRANCH_NAME : "",
                    "MA_CSKCB_CHUYEN_DI", t.TRANSFER_IN_MEDI_ORG_CODE,
                    "TEN_CSKCB_CHUYEN_DI", t.TRANSFER_IN_MEDI_ORG_NAME,
                    "LY_DO_KHAM", lyDoKham,
                    "LOAI_HINH_KCB", loaiHinh,
                    "NGAY_VAO", KdlLaoCaiApi.Time(t.IN_TIME, "yyyyMMddHHmm"),
                    "NGAY_RA", KdlLaoCaiApi.Time(t.OUT_TIME, "yyyyMMddHHmm"),
                    "KET_QUA_DTRI", !string.IsNullOrEmpty(t.TREATMENT_RESULT_CODE) ? t.TREATMENT_RESULT_CODE.Substring(t.TREATMENT_RESULT_CODE.Length - 1) : "", //ky tu cuoi nhu XML1
                    "TINH_TRANG_RV", GetTinhTrangRaVien(t),
                    "MA_CSKCB_CHUYEN_DEN", t.MEDI_ORG_CODE,
                    "TEN_CSKCB_CHUYEN_DEN", t.MEDI_ORG_NAME,
                    "NGAY_TAO", KdlLaoCaiApi.Time(t.CREATE_TIME, "yyyy-MM-ddTHH:mm:ss"),
                    "NGAY_CAP_NHAT", KdlLaoCaiApi.Time(t.MODIFY_TIME, "yyyy-MM-ddTHH:mm:ss")));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        /// <summary>
        /// Nhu MA_LOAI_RV XML1 130 (Xml1Processor.cs): mac dinh 1; tron 3; xin ra vien 4;
        /// chuyen vien theo ly do chuyen (TRAN_PATI_REASON_ID 1 -> 2, 2 -> 5; IMSys khong co hang cho danh muc nay, thu vien XML1 dung so).
        /// </summary>
        private static string GetTinhTrangRaVien(V_HIS_TREATMENT_12 t)
        {
            try
            {
                if (t.TREATMENT_END_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE.ID__TRON) return "3";
                if (t.TREATMENT_END_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE.ID__XINRAVIEN) return "4";
                if (t.TREATMENT_END_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE.ID__CHUYEN)
                {
                    if (t.TRAN_PATI_REASON_ID == 1) return "2";
                    if (t.TRAN_PATI_REASON_ID == 2) return "5";
                }
                return "1";
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "1";
            }
        }
        #endregion

        #region YT_ssk_chandoan
        /// <summary>
        /// HIS luu chan doan dang chuoi tren HIS_TREATMENT -> tach dong: THU_TU 1 = ICD_CODE (benh chinh), 2..n = tung ma tach ';' tu ICD_SUB_CODE.
        /// ID_CHAN_DOAN = HIS_TREATMENT.ID * 100 + THU_TU (on dinh khi gui lai; toi da 99 dong).
        /// </summary>
        private static void AddChanDoan(List<KdlLaoCaiTable> tables, KdlLaoCaiBuildContext c)
        {
            try
            {
                V_HIS_TREATMENT_12 t = c.Treatment;
                List<string> subCodes = SplitSemicolon(t.ICD_SUB_CODE);
                List<string> subTexts = SplitSemicolon(t.ICD_TEXT);
                if (string.IsNullOrWhiteSpace(t.ICD_CODE) && subCodes.Count == 0) return;

                //Ten chuan ICD-10 theo ma
                HashSet<string> codes = new HashSet<string>(subCodes);
                if (!string.IsNullOrWhiteSpace(t.ICD_CODE)) codes.Add(t.ICD_CODE.Trim());
                Dictionary<string, string> dicIcdName = new Dictionary<string, string>();
                foreach (HIS_ICD icd in BackendDataWorker.Get<HIS_ICD>())
                {
                    if (icd.ICD_CODE != null && codes.Contains(icd.ICD_CODE) && !dicIcdName.ContainsKey(icd.ICD_CODE)) dicIcdName[icd.ICD_CODE] = icd.ICD_NAME;
                }

                //Dong 1: benh chinh. GHI_CHU = nguyen nhan ngoai (ICD_CAUSE_*) o dong benh chinh, cac dong khac de trong
                if (!string.IsNullOrWhiteSpace(t.ICD_CODE))
                {
                    string code = t.ICD_CODE.Trim();
                    string ghiChu = "";
                    if (!string.IsNullOrWhiteSpace(t.ICD_CAUSE_CODE) || !string.IsNullOrWhiteSpace(t.ICD_CAUSE_NAME))
                        ghiChu = string.Join(" - ", new string[] { t.ICD_CAUSE_CODE, t.ICD_CAUSE_NAME }.Where(o => !string.IsNullOrWhiteSpace(o)));
                    AddChanDoanRow(tables, c, 1, code, t.ICD_NAME, GetValue(dicIcdName, code), ghiChu);
                }

                //Dong 2..n: benh kem theo; CHAN_DOAN = phan tu cung vi tri khi tach ICD_TEXT theo ';'
                //(ICD_TEXT nhap tay, khong bao dam khop so phan tu; thieu thi dung ten ICD-10 de khong rong truong bat buoc)
                for (int i = 0; i < subCodes.Count; i++)
                {
                    int thuTu = i + 2;
                    if (thuTu > 99)
                    {
                        LogSystem.Warn("KdlLaoCai - So SK: ho so " + t.TREATMENT_CODE + " co hon 98 benh kem theo, bo phan vuot (ID_CHAN_DOAN = ID*100 + THU_TU).");
                        break;
                    }
                    string tenIcd = GetValue(dicIcdName, subCodes[i]);
                    string chanDoan = i < subTexts.Count ? subTexts[i] : tenIcd;
                    AddChanDoanRow(tables, c, thuTu, subCodes[i], chanDoan, tenIcd, "");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        private static void AddChanDoanRow(List<KdlLaoCaiTable> tables, KdlLaoCaiBuildContext c, int thuTu, string maBenh, string chanDoan, string tenIcd, string ghiChu)
        {
            try
            {
                string id = KdlLaoCaiApi.Num(c.Treatment.ID * 100 + thuTu);
                KdlLaoCaiApi.Add(tables, "YT_ssk_chandoan", KdlLaoCaiApi.Rec(c.Id(id),
                    "ID_CHAN_DOAN", id,
                    "ID_DOT_KHAM", KdlLaoCaiApi.Num(c.Treatment.ID),
                    "THU_TU", thuTu.ToString(CultureInfo.InvariantCulture),
                    "CHAN_DOAN", chanDoan,
                    "MA_BENH", maBenh,
                    "TEN_BENH_ICD10", tenIcd,
                    "GHI_CHU", ghiChu));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }
        #endregion

        #region YT_ssk_canlamsang
        /// <summary>
        /// 3 nguon, ID khac bang co the trung so -> them tien to 1 chu so (dac ta ID kieu Integer nen tien to la so):
        ///  "1" + HIS_SERE_SERV_TEIN.ID  : xet nghiem, 1 dong / chi so (LOAI_CLS 1)
        ///  "2" + HIS_SERE_SERV.ID       : CDHA / sieu am / noi soi (LOAI_CLS 2), tham do chuc nang (LOAI_CLS 3), 1 dong / dich vu
        ///  "4" + HIS_DHST.ID + 2 so     : chi so theo doi (LOAI_CLS 4), 1 dong / chi so co gia tri
        /// Dong khong co ket qua (KET_QUA rong - truong bat buoc) thi khong gui.
        /// </summary>
        private static void AddCanLamSang(List<KdlLaoCaiTable> tables, KdlLaoCaiBuildContext c, HIS_PATIENT patient, List<V_HIS_SERE_SERV_2> sereServs, Dictionary<long, HIS_SERVICE_REQ> dicServiceReq)
        {
            try
            {
                long treatmentId = c.Treatment.ID;
                List<V_HIS_SERE_SERV_2> xnSereServs = sereServs.Where(o => o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__XN).ToList();
                List<V_HIS_SERE_SERV_2> cdhaSereServs = sereServs.Where(o => o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__CDHA
                    || o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__SA
                    || o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__NS).ToList();
                List<V_HIS_SERE_SERV_2> tdcnSereServs = sereServs.Where(o => o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__TDCN).ToList();

                //Chi so xet nghiem co ket qua
                List<V_HIS_SERE_SERV_TEIN> teins = new List<V_HIS_SERE_SERV_TEIN>();
                if (xnSereServs.Count > 0)
                {
                    HashSet<long> xnIds = new HashSet<long>(xnSereServs.Select(o => o.ID));
                    teins = KdlLaoCaiApi.Get<V_HIS_SERE_SERV_TEIN>("api/HisSereServTein/GetView", new HisSereServTeinViewFilter { TDL_TREATMENT_ID = treatmentId })
                        .Where(o => xnIds.Contains(o.SERE_SERV_ID)
                            && o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE
                            && !string.IsNullOrWhiteSpace(o.VALUE)).ToList();
                }

                //CDHA/TDCN co ket qua (mo ta hoac ket luan)
                List<V_HIS_SERE_SERV_2> imageSereServs = cdhaSereServs.Concat(tdcnSereServs)
                    .Where(o => !string.IsNullOrWhiteSpace(CleanText(o.DESCRIPTION)) || !string.IsNullOrWhiteSpace(o.CONCLUDE)).ToList();

                //Danh muc dich vu (nhom CLS), file ket qua
                HashSet<long> usedSsIds = new HashSet<long>(imageSereServs.Select(o => o.ID));
                foreach (V_HIS_SERE_SERV_TEIN te in teins) usedSsIds.Add(te.SERE_SERV_ID);
                Dictionary<long, V_HIS_SERE_SERV_2> dicSereServ = new Dictionary<long, V_HIS_SERE_SERV_2>();
                foreach (V_HIS_SERE_SERV_2 ss in sereServs) dicSereServ[ss.ID] = ss;
                HashSet<long> serviceIds = new HashSet<long>(sereServs.Where(o => usedSsIds.Contains(o.ID)).Select(o => o.SERVICE_ID));
                Dictionary<long, V_HIS_SERVICE> dicService = new Dictionary<long, V_HIS_SERVICE>();
                if (serviceIds.Count > 0)
                {
                    foreach (V_HIS_SERVICE sv in BackendDataWorker.Get<V_HIS_SERVICE>())
                    {
                        if (serviceIds.Contains(sv.ID)) dicService[sv.ID] = sv;
                    }
                }
                Dictionary<long, string> dicLink = LoadResultLinks(usedSsIds);

                //1. Xet nghiem
                Dictionary<long, List<V_HIS_TEST_INDEX_RANGE>> dicRange = new Dictionary<long, List<V_HIS_TEST_INDEX_RANGE>>();
                if (teins.Count > 0)
                {
                    HashSet<long> testIndexIds = new HashSet<long>(teins.Where(o => o.TEST_INDEX_ID.HasValue).Select(o => o.TEST_INDEX_ID.Value));
                    foreach (V_HIS_TEST_INDEX_RANGE r in BackendDataWorker.Get<V_HIS_TEST_INDEX_RANGE>())
                    {
                        if (!testIndexIds.Contains(r.TEST_INDEX_ID) || r.IS_ACTIVE != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE) continue;
                        if (!dicRange.ContainsKey(r.TEST_INDEX_ID)) dicRange[r.TEST_INDEX_ID] = new List<V_HIS_TEST_INDEX_RANGE>();
                        dicRange[r.TEST_INDEX_ID].Add(r);
                    }
                }
                foreach (V_HIS_SERE_SERV_TEIN te in teins.OrderBy(o => o.SERE_SERV_ID).ThenBy(o => o.NUM_ORDER).ThenBy(o => o.ID))
                {
                    V_HIS_SERE_SERV_2 ss = dicSereServ[te.SERE_SERV_ID];
                    V_HIS_SERVICE sv = GetValue(dicService, ss.SERVICE_ID);
                    HIS_SERVICE_REQ req = ss.SERVICE_REQ_ID.HasValue ? GetValue(dicServiceReq, ss.SERVICE_REQ_ID.Value) : null;

                    //NGAY_GIO_THUC_HIEN: uu tien HIS_SERE_SERV_EXT.BEGIN_TIME, rong thi HIS_SERVICE_REQ.START_TIME, XN rong nua thi RESULT_TIME
                    long? time = ss.BEGIN_TIME ?? (req != null ? req.START_TIME : null) ?? te.RESULT_TIME;

                    string ketQua = te.VALUE.Trim();
                    if (!string.IsNullOrWhiteSpace(te.TEST_INDEX_UNIT_NAME)) ketQua += " " + te.TEST_INDEX_UNIT_NAME.Trim();

                    string id = "1" + KdlLaoCaiApi.Num(te.ID);
                    KdlLaoCaiApi.Add(tables, "YT_ssk_canlamsang", KdlLaoCaiApi.Rec(c.Id(id),
                        "ID_KET_QUA_CLS", id,
                        "ID_DOT_KHAM", KdlLaoCaiApi.Num(treatmentId),
                        "LOAI_CLS", "1",
                        "MA_NHOM_CLS", sv != null ? FirstNotEmpty(sv.TEST_TYPE_CODE, sv.SERVICE_TYPE_CODE) : "",
                        "TEN_NHOM_CLS", sv != null ? FirstNotEmpty(sv.TEST_TYPE_NAME, sv.SERVICE_TYPE_NAME) : "",
                        "MA_CLS", ss.TDL_SERVICE_CODE,
                        "TEN_CLS", ss.TDL_SERVICE_NAME,
                        "MA_CHI_SO", te.TEST_INDEX_CODE,
                        "TEN_CHI_SO", te.TEST_INDEX_NAME,
                        "KET_QUA", ketQua,
                        "KHOANG_THAM_CHIEU", GetRangeText(te, dicRange, patient, c.Treatment, time),
                        "KET_LUAN", ss.CONCLUDE,
                        "NGAY_GIO_THUC_HIEN", KdlLaoCaiApi.Time(time, "yyyy-MM-ddTHH:mm:ss"),
                        "LINK_KET_QUA", GetValue(dicLink, ss.ID)));
                }

                //2. CDHA / sieu am / noi soi (LOAI_CLS 2), tham do chuc nang (LOAI_CLS 3)
                foreach (V_HIS_SERE_SERV_2 ss in imageSereServs.OrderBy(o => o.TDL_INTRUCTION_TIME).ThenBy(o => o.ID))
                {
                    bool isTdcn = ss.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__TDCN;
                    V_HIS_SERVICE sv = GetValue(dicService, ss.SERVICE_ID);
                    HIS_SERVICE_REQ req = ss.SERVICE_REQ_ID.HasValue ? GetValue(dicServiceReq, ss.SERVICE_REQ_ID.Value) : null;
                    long? time = ss.BEGIN_TIME ?? (req != null ? req.START_TIME : null);

                    string maNhom = "", tenNhom = "";
                    if (sv != null)
                    {
                        maNhom = isTdcn ? FirstNotEmpty(sv.FUEX_TYPE_CODE, sv.SERVICE_TYPE_CODE) : FirstNotEmpty(sv.DIIM_TYPE_CODE, sv.SERVICE_TYPE_CODE);
                        tenNhom = isTdcn ? FirstNotEmpty(sv.FUEX_TYPE_NAME, sv.SERVICE_TYPE_NAME) : FirstNotEmpty(sv.DIIM_TYPE_NAME, sv.SERVICE_TYPE_NAME);
                    }

                    string id = "2" + KdlLaoCaiApi.Num(ss.ID);
                    KdlLaoCaiApi.Add(tables, "YT_ssk_canlamsang", KdlLaoCaiApi.Rec(c.Id(id),
                        "ID_KET_QUA_CLS", id,
                        "ID_DOT_KHAM", KdlLaoCaiApi.Num(treatmentId),
                        "LOAI_CLS", isTdcn ? "3" : "2",
                        "MA_NHOM_CLS", maNhom,
                        "TEN_NHOM_CLS", tenNhom,
                        "MA_CLS", ss.TDL_SERVICE_CODE,
                        "TEN_CLS", ss.TDL_SERVICE_NAME,
                        "KET_QUA", CleanText(ss.DESCRIPTION),
                        "KET_LUAN", ss.CONCLUDE,
                        "NGAY_GIO_THUC_HIEN", KdlLaoCaiApi.Time(time, "yyyy-MM-ddTHH:mm:ss"),
                        "LINK_KET_QUA", GetValue(dicLink, ss.ID)));
                }

                //3. Chi so theo doi (HIS_DHST)
                List<HIS_DHST> dhsts = KdlLaoCaiApi.Get<HIS_DHST>("api/HisDhst/Get", new HisDhstFilter { TREATMENT_ID = treatmentId })
                    .Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE).OrderBy(o => o.EXECUTE_TIME).ThenBy(o => o.ID).ToList();
                foreach (HIS_DHST d in dhsts)
                {
                    AddDhstRow(tables, c, d, "01", "PULSE", "Mạch", KdlLaoCaiApi.Num(d.PULSE));
                    AddDhstRow(tables, c, d, "02", "TEMPERATURE", "Nhiệt độ", KdlLaoCaiApi.Num(d.TEMPERATURE));
                    string huyetAp = (d.BLOOD_PRESSURE_MAX.HasValue || d.BLOOD_PRESSURE_MIN.HasValue) ? KdlLaoCaiApi.Num(d.BLOOD_PRESSURE_MAX) + "/" + KdlLaoCaiApi.Num(d.BLOOD_PRESSURE_MIN) : "";
                    AddDhstRow(tables, c, d, "03", "BLOOD_PRESSURE", "Huyết áp", huyetAp);
                    AddDhstRow(tables, c, d, "04", "WEIGHT", "Cân nặng", KdlLaoCaiApi.Num(d.WEIGHT));
                    AddDhstRow(tables, c, d, "05", "HEIGHT", "Chiều cao", KdlLaoCaiApi.Num(d.HEIGHT));
                    AddDhstRow(tables, c, d, "06", "BREATH_RATE", "Nhịp thở", KdlLaoCaiApi.Num(d.BREATH_RATE));
                    AddDhstRow(tables, c, d, "07", "SPO2", "SpO2", KdlLaoCaiApi.Num(d.SPO2));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        /// <summary>1 chi so cua 1 lan do DHST; chi so khong co gia tri thi bo qua. MA_CLS = ten cot HIS_DHST, MA/TEN_NHOM_CLS co dinh.</summary>
        private static void AddDhstRow(List<KdlLaoCaiTable> tables, KdlLaoCaiBuildContext c, HIS_DHST d, string suffix, string maCls, string tenCls, string value)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value)) return;
                string id = "4" + KdlLaoCaiApi.Num(d.ID) + suffix;
                KdlLaoCaiApi.Add(tables, "YT_ssk_canlamsang", KdlLaoCaiApi.Rec(c.Id(id),
                    "ID_KET_QUA_CLS", id,
                    "ID_DOT_KHAM", KdlLaoCaiApi.Num(c.Treatment.ID),
                    "LOAI_CLS", "4",
                    "MA_NHOM_CLS", "DHST",
                    "TEN_NHOM_CLS", "Dấu hiệu sinh tồn",
                    "MA_CLS", maCls,
                    "TEN_CLS", tenCls,
                    "KET_QUA", value,
                    "NGAY_GIO_THUC_HIEN", KdlLaoCaiApi.Time(d.EXECUTE_TIME, "yyyy-MM-ddTHH:mm:ss")));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        /// <summary>LINK_KET_QUA: noi ';' cac URL file ket qua (HIS_SERE_SERV_FILE.URL) theo SERE_SERV_ID.</summary>
        private static Dictionary<long, string> LoadResultLinks(HashSet<long> sereServIds)
        {
            Dictionary<long, string> result = new Dictionary<long, string>();
            try
            {
                if (sereServIds == null || sereServIds.Count == 0) return result;
                List<HIS_SERE_SERV_FILE> files = KdlLaoCaiApi.GetByIds<HIS_SERE_SERV_FILE>("api/HisSereServFile/Get", sereServIds,
                    ids => new HisSereServFileFilter { SERE_SERV_IDs = ids });
                foreach (IGrouping<long, HIS_SERE_SERV_FILE> g in files
                    .Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE && !string.IsNullOrWhiteSpace(o.URL))
                    .GroupBy(o => o.SERE_SERV_ID))
                {
                    result[g.Key] = string.Join(";", g.OrderBy(o => o.NUM_ORDER).ThenBy(o => o.ID).Select(o => o.URL.Trim()).Distinct());
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
            return result;
        }

        /// <summary>
        /// Khoang tham chieu theo danh muc hien tai (V_HIS_TEST_INDEX_RANGE): chon dong theo TEST_INDEX_ID + gioi + tuoi BN tai thoi diem lam
        /// (cung cach chon cua man Noi dung can lam sang - ContentSubclinical GetTestIndexRange).
        /// NORMAL_VALUE neu co, khong thi "MIN-MAX" + don vi.
        /// </summary>
        private static string GetRangeText(V_HIS_SERE_SERV_TEIN te, Dictionary<long, List<V_HIS_TEST_INDEX_RANGE>> dicRange, HIS_PATIENT patient, V_HIS_TREATMENT_12 treatment, long? time)
        {
            try
            {
                List<V_HIS_TEST_INDEX_RANGE> ranges;
                if (!te.TEST_INDEX_ID.HasValue || !dicRange.TryGetValue(te.TEST_INDEX_ID.Value, out ranges) || ranges.Count == 0) return "";

                long dob = patient != null ? patient.DOB : (treatment.TDL_PATIENT_DOB);
                long genderId = patient != null ? patient.GENDER_ID : treatment.TDL_PATIENT_GENDER_ID;
                DateTime? dobDate = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(dob);
                DateTime? atDate = time.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(time.Value) : null;
                DateTime refDate = atDate ?? DateTime.Now;

                V_HIS_TEST_INDEX_RANGE chosen = null;
                foreach (V_HIS_TEST_INDEX_RANGE r in ranges)
                {
                    double age = 0;
                    TimeSpan span = refDate - (dobDate ?? refDate);
                    if (r.AGE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_AGE_TYPE.ID__YEAR) age = span.TotalDays / 365;
                    else if (r.AGE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_AGE_TYPE.ID__MONTH) age = span.TotalDays / 30;
                    else if (r.AGE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_AGE_TYPE.ID__DAY) age = span.TotalDays;
                    else if (r.AGE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_AGE_TYPE.ID__HOUR) age = span.TotalHours;

                    if (r.AGE_FROM.HasValue && r.AGE_FROM.Value > age) continue;
                    if (r.AGE_TO.HasValue && r.AGE_TO.Value < age) continue;
                    if (genderId == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__MALE && r.IS_MALE != 1) continue;
                    if (genderId == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__FEMALE && r.IS_FEMALE != 1) continue;
                    chosen = r;
                    break;
                }
                if (chosen == null) return "";

                if (!string.IsNullOrWhiteSpace(chosen.NORMAL_VALUE)) return chosen.NORMAL_VALUE.Trim();
                if (string.IsNullOrWhiteSpace(chosen.MIN_VALUE) && string.IsNullOrWhiteSpace(chosen.MAX_VALUE)) return "";
                string text = (chosen.MIN_VALUE ?? "").Trim() + "-" + (chosen.MAX_VALUE ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(te.TEST_INDEX_UNIT_NAME)) text += " " + te.TEST_INDEX_UNIT_NAME.Trim();
                return text;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "";
            }
        }
        #endregion

        #region YT_ssk_thuoc
        /// <summary>
        /// 2 nguon, ID khac bang co the trung so -> tien to 1 chu so:
        ///  "1" + HIS_EXP_MEST_MEDICINE.ID : thuoc ke trong kho
        ///  "2" + HIS_SERVICE_REQ_METY.ID  : thuoc ke ngoai kho (mua ngoai)
        /// </summary>
        private static void AddThuoc(List<KdlLaoCaiTable> tables, KdlLaoCaiBuildContext c, Dictionary<long, HIS_SERVICE_REQ> dicServiceReq)
        {
            try
            {
                long treatmentId = c.Treatment.ID;
                List<HIS_EXP_MEST_MEDICINE> expMedicines = KdlLaoCaiApi.Get<HIS_EXP_MEST_MEDICINE>("api/HisExpMestMedicine/Get", new HisExpMestMedicineFilter { TDL_TREATMENT_ID = treatmentId })
                    .Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE).ToList();
                List<HIS_SERVICE_REQ_METY> outMedicines = KdlLaoCaiApi.Get<HIS_SERVICE_REQ_METY>("api/HisServiceReqMety/Get", new HisServiceReqMetyFilter { TDL_TREATMENT_ID = treatmentId })
                    .Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE).ToList();
                if (expMedicines.Count == 0 && outMedicines.Count == 0) return;

                HashSet<long> typeIds = new HashSet<long>(expMedicines.Where(o => o.TDL_MEDICINE_TYPE_ID.HasValue).Select(o => o.TDL_MEDICINE_TYPE_ID.Value));
                foreach (HIS_SERVICE_REQ_METY m in outMedicines) if (m.MEDICINE_TYPE_ID.HasValue) typeIds.Add(m.MEDICINE_TYPE_ID.Value);
                Dictionary<long, V_HIS_MEDICINE_TYPE> dicType = new Dictionary<long, V_HIS_MEDICINE_TYPE>();
                if (typeIds.Count > 0)
                {
                    foreach (V_HIS_MEDICINE_TYPE mt in BackendDataWorker.Get<V_HIS_MEDICINE_TYPE>())
                    {
                        if (typeIds.Contains(mt.ID)) dicType[mt.ID] = mt;
                    }
                }
                Dictionary<long, string> dicUseForm = new Dictionary<long, string>();
                foreach (HIS_MEDICINE_USE_FORM uf in BackendDataWorker.Get<HIS_MEDICINE_USE_FORM>()) dicUseForm[uf.ID] = uf.MEDICINE_USE_FORM_NAME;

                //1. Thuoc trong kho
                foreach (HIS_EXP_MEST_MEDICINE m in expMedicines.OrderBy(o => o.TDL_SERVICE_REQ_ID).ThenBy(o => o.NUM_ORDER).ThenBy(o => o.ID))
                {
                    V_HIS_MEDICINE_TYPE mt = m.TDL_MEDICINE_TYPE_ID.HasValue ? GetValue(dicType, m.TDL_MEDICINE_TYPE_ID.Value) : null;
                    HIS_SERVICE_REQ req = m.TDL_SERVICE_REQ_ID.HasValue ? GetValue(dicServiceReq, m.TDL_SERVICE_REQ_ID.Value) : null;

                    string id = "1" + KdlLaoCaiApi.Num(m.ID);
                    KdlLaoCaiApi.Add(tables, "YT_ssk_thuoc", KdlLaoCaiApi.Rec(c.Id(id),
                        "ID_DONG_THUOC", id,
                        "ID_DOT_KHAM", KdlLaoCaiApi.Num(treatmentId),
                        "MA_THUOC", mt != null ? mt.ACTIVE_INGR_BHYT_CODE : "", //nhu XML2 (ma hoat chat BHYT)
                        "TEN_THUOC", mt != null ? JoinNotEmpty(" ", mt.MEDICINE_TYPE_NAME, mt.CONCENTRA) : "",
                        "DON_VI_TINH", mt != null ? mt.SERVICE_UNIT_NAME : "",
                        "DUONG_DUNG", mt != null ? mt.MEDICINE_USE_FORM_NAME : "",
                        "SO_LUONG", KdlLaoCaiApi.Num(m.AMOUNT),
                        "LIEU_DUNG", GetLieuDung(m.TUTORIAL, m.MORNING, m.NOON, m.AFTERNOON, m.EVENING),
                        "CACH_DUNG", FirstNotEmpty(m.HTU_TEXT, req != null ? req.ADVISE : null),
                        "NGAY_KE_DON", req != null ? KdlLaoCaiApi.Time(req.INTRUCTION_TIME, "dd/MM/yyyy") : ""));
                }

                //2. Thuoc ke ngoai kho
                foreach (HIS_SERVICE_REQ_METY m in outMedicines.OrderBy(o => o.SERVICE_REQ_ID).ThenBy(o => o.NUM_ORDER).ThenBy(o => o.ID))
                {
                    V_HIS_MEDICINE_TYPE mt = m.MEDICINE_TYPE_ID.HasValue ? GetValue(dicType, m.MEDICINE_TYPE_ID.Value) : null;
                    HIS_SERVICE_REQ req = GetValue(dicServiceReq, m.SERVICE_REQ_ID);
                    string duongDung = m.MEDICINE_USE_FORM_ID.HasValue ? GetValue(dicUseForm, m.MEDICINE_USE_FORM_ID.Value) : null;
                    if (string.IsNullOrWhiteSpace(duongDung) && mt != null) duongDung = mt.MEDICINE_USE_FORM_NAME;

                    string id = "2" + KdlLaoCaiApi.Num(m.ID);
                    KdlLaoCaiApi.Add(tables, "YT_ssk_thuoc", KdlLaoCaiApi.Rec(c.Id(id),
                        "ID_DONG_THUOC", id,
                        "ID_DOT_KHAM", KdlLaoCaiApi.Num(treatmentId),
                        "MA_THUOC", mt != null ? mt.ACTIVE_INGR_BHYT_CODE : "",
                        "TEN_THUOC", JoinNotEmpty(" ", FirstNotEmpty(m.MEDICINE_TYPE_NAME, mt != null ? mt.MEDICINE_TYPE_NAME : null), mt != null ? mt.CONCENTRA : null),
                        "DON_VI_TINH", FirstNotEmpty(m.UNIT_NAME, mt != null ? mt.SERVICE_UNIT_NAME : null),
                        "DUONG_DUNG", duongDung,
                        "SO_LUONG", KdlLaoCaiApi.Num(m.AMOUNT),
                        "LIEU_DUNG", GetLieuDung(m.TUTORIAL, m.MORNING, m.NOON, m.AFTERNOON, m.EVENING),
                        "CACH_DUNG", FirstNotEmpty(m.HTU_TEXT, req != null ? req.ADVISE : null),
                        "NGAY_KE_DON", req != null ? KdlLaoCaiApi.Time(req.INTRUCTION_TIME, "dd/MM/yyyy") : ""));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        /// <summary>LIEU_DUNG: uu tien loi dan (TUTORIAL) nguyen van; rong thi ghep Sang/Trua/Chieu/Toi.</summary>
        private static string GetLieuDung(string tutorial, string morning, string noon, string afternoon, string evening)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(tutorial)) return tutorial.Trim();
                List<string> parts = new List<string>();
                if (!string.IsNullOrWhiteSpace(morning)) parts.Add("Sáng: " + morning.Trim());
                if (!string.IsNullOrWhiteSpace(noon)) parts.Add("Trưa: " + noon.Trim());
                if (!string.IsNullOrWhiteSpace(afternoon)) parts.Add("Chiều: " + afternoon.Trim());
                if (!string.IsNullOrWhiteSpace(evening)) parts.Add("Tối: " + evening.Trim());
                return string.Join(", ", parts);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "";
            }
        }
        #endregion

        #region YT_ssk_pttt
        /// <summary>Dich vu loai Phau thuat / Thu thuat cua ho so (chua xoa, khong IS_NO_EXECUTE). ID_PTTT = HIS_SERE_SERV.ID.</summary>
        private static void AddPttt(List<KdlLaoCaiTable> tables, KdlLaoCaiBuildContext c, List<V_HIS_SERE_SERV_2> sereServs, Dictionary<long, HIS_SERVICE_REQ> dicServiceReq)
        {
            try
            {
                List<V_HIS_SERE_SERV_2> ptttSereServs = sereServs.Where(o => o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__PT
                    || o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__TT)
                    .OrderBy(o => o.TDL_INTRUCTION_TIME).ThenBy(o => o.ID).ToList();
                if (ptttSereServs.Count == 0) return;
                long treatmentId = c.Treatment.ID;

                //Cach thuc PTTT (HIS_SERE_SERV_PTTT.MANNER)
                Dictionary<long, HIS_SERE_SERV_PTTT> dicPttt = new Dictionary<long, HIS_SERE_SERV_PTTT>();
                foreach (HIS_SERE_SERV_PTTT p in KdlLaoCaiApi.Get<HIS_SERE_SERV_PTTT>("api/HisSereServPttt/Get", new HisSereServPtttFilter { TDL_TREATMENT_ID = treatmentId }))
                {
                    if (p.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE) dicPttt[p.SERE_SERV_ID] = p;
                }

                //Phau thuat vien chinh: nguoi trong kip co vai tro IS_SURG_MAIN = 1
                HashSet<long> surgMainRoleIds = new HashSet<long>(BackendDataWorker.Get<HIS_EXECUTE_ROLE>().Where(o => o.IS_SURG_MAIN == 1).Select(o => o.ID));
                List<long> ekipIds = ptttSereServs.Where(o => o.EKIP_ID.HasValue).Select(o => o.EKIP_ID.Value).Distinct().ToList();
                Dictionary<long, string> dicSurgMain = new Dictionary<long, string>();
                if (ekipIds.Count > 0 && surgMainRoleIds.Count > 0)
                {
                    List<HIS_EKIP_USER> ekipUsers = KdlLaoCaiApi.GetByIds<HIS_EKIP_USER>("api/HisEkipUser/Get", ekipIds, ids => new HisEkipUserFilter { EKIP_IDs = ids });
                    foreach (HIS_EKIP_USER u in ekipUsers.Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE && surgMainRoleIds.Contains(o.EXECUTE_ROLE_ID)).OrderBy(o => o.ID))
                    {
                        if (!dicSurgMain.ContainsKey(u.EKIP_ID)) dicSurgMain[u.EKIP_ID] = u.USERNAME;
                    }
                }

                foreach (V_HIS_SERE_SERV_2 ss in ptttSereServs)
                {
                    HIS_SERVICE_REQ req = ss.SERVICE_REQ_ID.HasValue ? GetValue(dicServiceReq, ss.SERVICE_REQ_ID.Value) : null;
                    HIS_SERE_SERV_PTTT pttt = GetValue(dicPttt, ss.ID);

                    //NGAY_GIO_THUC_HIEN: BEGIN_TIME, rong thi START_TIME cua phieu, cuoi cung thoi gian y lenh
                    long? time = ss.BEGIN_TIME ?? (req != null ? req.START_TIME : null) ?? ss.TDL_INTRUCTION_TIME;

                    string bacSi = ss.EKIP_ID.HasValue ? GetValue(dicSurgMain, ss.EKIP_ID.Value) : null;
                    if (string.IsNullOrWhiteSpace(bacSi) && req != null) bacSi = req.EXECUTE_USERNAME;

                    string id = KdlLaoCaiApi.Num(ss.ID);
                    KdlLaoCaiApi.Add(tables, "YT_ssk_pttt", KdlLaoCaiApi.Rec(c.Id(id),
                        "ID_PTTT", id,
                        "ID_DOT_KHAM", KdlLaoCaiApi.Num(treatmentId),
                        "MA_PTTT", ss.TDL_HEIN_SERVICE_BHYT_CODE, //ma DVKT BYT
                        "TEN_PTTT", ss.TDL_SERVICE_NAME,
                        "MO_TA", pttt != null ? pttt.MANNER : "",
                        "NGAY_GIO_THUC_HIEN", KdlLaoCaiApi.Time(time, "yyyy-MM-ddTHH:mm:ss"),
                        "BAC_SI_THUC_HIEN", bacSi));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }
        #endregion

        #region YT_ssk_tomtat
        /// <summary>
        /// Quan he 1-1 voi dot kham -> ID_TOM_TAT = HIS_TREATMENT.ID.
        /// BAC_SI_KY_SO = nguoi ket thuc dieu tri (END_USERNAME), rong thi DOCTOR_USERNAME; NGAY_GIO_KY_SO = thoi diem gui (de xuat CSV).
        /// CHU_KY_SO: nguon EMR_SIGNER cua bac si chinh (00-KET-LUAN muc 3.3) nhung plugin chua tham chieu EMR.EFMODEL/EMR.Filter
        /// va dang gui (anh base64 hay chung thu) chua chot -> de rong.
        /// </summary>
        private static void AddTomTat(List<KdlLaoCaiTable> tables, KdlLaoCaiBuildContext c)
        {
            try
            {
                V_HIS_TREATMENT_12 t = c.Treatment;

                //HUONG_DIEU_TRI: ghep huong dieu tri + loi dan + hen tai kham (neu co)
                List<string> huong = new List<string>();
                if (!string.IsNullOrWhiteSpace(t.TREATMENT_DIRECTION)) huong.Add(t.TREATMENT_DIRECTION.Trim());
                if (!string.IsNullOrWhiteSpace(t.ADVISE)) huong.Add(t.ADVISE.Trim());
                if (t.APPOINTMENT_TIME.HasValue && t.APPOINTMENT_TIME.Value > 0) huong.Add("Hẹn tái khám: " + KdlLaoCaiApi.Time(t.APPOINTMENT_TIME, "dd/MM/yyyy"));

                string loginname = !string.IsNullOrWhiteSpace(t.END_USERNAME) ? t.END_LOGINNAME : t.DOCTOR_LOGINNAME;
                string username = FirstNotEmpty(t.END_USERNAME, t.DOCTOR_USERNAME);
                string sdt = "";
                if (!string.IsNullOrWhiteSpace(loginname))
                {
                    HIS_EMPLOYEE emp = BackendDataWorker.Get<HIS_EMPLOYEE>().FirstOrDefault(o => o.LOGINNAME == loginname);
                    if (emp != null) sdt = emp.TDL_MOBILE;
                }

                string id = KdlLaoCaiApi.Num(t.ID);
                KdlLaoCaiApi.Add(tables, "YT_ssk_tomtat", KdlLaoCaiApi.Rec(c.Id(id),
                    "ID_TOM_TAT", id,
                    "ID_DOT_KHAM", id,
                    "TOM_TAT_BENH_SU", t.CLINICAL_NOTE,
                    "TOM_TAT_CLS", t.SUBCLINICAL_RESULT,
                    "TOM_TAT_PP_DIEU_TRI", t.TREATMENT_METHOD,
                    "HUONG_DIEU_TRI", string.Join("; ", huong),
                    "BAC_SI_KY_SO", username,
                    "SDT_BAC_SI", sdt,
                    "NGAY_GIO_KY_SO", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture)));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }
        #endregion

        #region Ham phu
        private static string FirstNotEmpty(params string[] values)
        {
            if (values == null) return "";
            foreach (string v in values)
            {
                if (!string.IsNullOrWhiteSpace(v)) return v.Trim();
            }
            return "";
        }

        private static string JoinNotEmpty(string separator, params string[] values)
        {
            if (values == null) return "";
            return string.Join(separator, values.Where(o => !string.IsNullOrWhiteSpace(o)).Select(o => o.Trim()));
        }

        private static List<string> SplitSemicolon(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return new List<string>();
            return s.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(o => o.Trim()).Where(o => o.Length > 0).ToList();
        }

        /// <summary>Ma benh: ICD_CODE dung dau, noi ';' voi cac ma trong ICD_SUB_CODE.</summary>
        private static string JoinIcd(string icdCode, string icdSubCode)
        {
            List<string> codes = new List<string>();
            if (!string.IsNullOrWhiteSpace(icdCode)) codes.Add(icdCode.Trim());
            codes.AddRange(SplitSemicolon(icdSubCode).Where(o => !codes.Contains(o)));
            return string.Join(";", codes);
        }

        private static TValue GetValue<TKey, TValue>(Dictionary<TKey, TValue> dic, TKey key) where TValue : class
        {
            TValue v;
            return (dic != null && dic.TryGetValue(key, out v)) ? v : null;
        }

        /// <summary>Mo ta CLS (HIS_SERE_SERV_EXT.DESCRIPTION): bo the HTML neu co, giai ma ky tu, gom khoang trang.</summary>
        private static string CleanText(string s)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(s)) return "";
                string text = s;
                if (text.IndexOf('<') >= 0 && text.IndexOf('>') > 0)
                {
                    text = Regex.Replace(text, @"<(br|/p|/div|/tr|/li)\s*/?>", "\n", RegexOptions.IgnoreCase);
                    text = Regex.Replace(text, @"<[^>]+>", "");
                    text = System.Net.WebUtility.HtmlDecode(text);
                }
                text = Regex.Replace(text, @"[ \t]+", " ");
                text = Regex.Replace(text, @"\s*\n\s*", "\n");
                return text.Trim();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return s ?? "";
            }
        }
        #endregion
    }
}
