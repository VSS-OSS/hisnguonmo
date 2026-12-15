/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2026 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 */
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.HisConfig;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace HIS.Desktop.Plugins.ExportXmlQD130.Base
{
    /// <summary>
    /// Viec TN-217: 3 bang kham suc khoe (YT_ksk_tre_duoi6, YT_ksk_6_18, YT_ksk_tu18).
    /// Nguon quy tac: 03_anh_xa_ksk.csv (cot CachLay) + 00-KET-LUAN-CHOT.txt; ma hoa theo Qd1551KskMapper (His.Ksk.QD2062).
    /// Moi luot KSK (1 y lenh co ban ghi HIS_KSK_UNDER_SIX / UNDER_EIGHTEEN / OVER_EIGHTEEN) = 1 ban ghi,
    /// bang chon theo tuoi tron nam tai NGAY_KHAM: &lt;6 / 6-&lt;18 / &gt;=18.
    /// </summary>
    public static class KdlLaoCaiKskBuilder
    {
        private const string DT_DUOI6 = "YT_ksk_tre_duoi6";
        private const string DT_6_18 = "YT_ksk_6_18";
        private const string DT_TU18 = "YT_ksk_tu18";

        private const string URI_GET_KSK_DATA = "api/HisKskSync/GetKskData";
        private const string URI_SERVICE_REQ_GET = "api/HisServiceReq/Get";
        private const string URI_PATIENT_GET = "api/HisPatient/Get";
        private const string URI_DHST_GET = "api/HisDhst/Get";
        private const string CFG_KSK_PATIENT_TYPE_CODE = "MOS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.KSK";

        /// <summary>Dinh dang ngay gui Kho (theo mau Postman: NGAY_SINH/NGAY_KHAM/NGAY_CAP = yyyyMMdd).</summary>
        private const string DATE_FORMAT = "yyyyMMdd";
        /// <summary>Ma danh muc HIS_HEALTH_EXAM_RANK "Khong phan loai suc khoe" (QD 3670/QD-BYT).</summary>
        private const int RANK_KHONG_PHAN_LOAI = 99;

        /// <summary>Ma vac-xin KSK (HIS_VACCINE_TYPE.VACCINE_TYPE_CODE) -> truong Kho (bang 6-18).</summary>
        private static readonly Dictionary<string, string> VACCINE_FIELD = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "KSK01", "TC_BCG" }, { "KSK02", "TC_BH_HG_UV" }, { "KSK03", "TC_SOI" }, { "KSK04", "TC_BAI_LIET" },
            { "KSK05", "TC_VNNB" }, { "KSK06", "TC_VGB" }, { "KSK07", "TC_KHAC" }
        };

        /// <summary>Ma benh HIS_DISEASE_TYPE (01..22, chuan QD 1551 &gt;=18) -> truong Kho (bang tu18).</summary>
        private static readonly string[] DISEASE_FIELD = new string[]
        {
            "TS_BENH_5_NAM", "TS_THAN_KINH", "TS_MAT", "TS_TAI", "TS_TIM_MACH", "TS_PT_TIM_MACH", "TS_TANG_HUYET_AP",
            "TS_KHO_THO", "TS_PHOI", "TS_THAN", "TS_NGHIEN_RUOU", "TS_DAI_THAO_DUONG", "TS_TAM_THAN", "TS_MAT_Y_THUC",
            "TS_NGAT", "TS_TIEU_HOA", "TS_GIAC_NGU", "TS_TAI_BIEN", "TS_COT_SONG", "TS_DUNG_RUOU", "TS_MA_TUY", "TS_BENH_KHAC"
        };

        /// <summary>1 luot KSK = 1 y lenh co ban ghi chi tiet.</summary>
        private class KskVisit
        {
            public HIS_SERVICE_REQ ServiceReq;
            public HIS_KSK_GENERAL General;
            public HIS_KSK_UNDER_SIX UnderSix;
            public HIS_KSK_UNDER_EIGHTEEN UnderEighteen;
            public HIS_KSK_OVER_EIGHTEEN OverEighteen;
            public long ExamTime;
        }

        /// <summary>Du lieu dung chung cua 1 ho so (nap 1 lan).</summary>
        private class KskContext
        {
            public KdlLaoCaiBuildContext C;
            public HIS_PATIENT Patient;
            public string MaLoaiKcb;
            public Dictionary<long, string> RankMap;
            public Dictionary<long, HIS_DHST> DhstById;
            public List<HIS_DHST> TreatmentDhsts;
            public bool TreatmentDhstsLoaded;
            public ILookup<long, HIS_KSK_UNEI_VATY> VatyByU18;
            public ILookup<long, HIS_PERIOD_DRIVER_DITY> DityByO18;
            public Dictionary<long, string> VaccineCodeById;
            public Dictionary<long, string> DiseaseCodeById;
        }

        /// <summary>Dung ban ghi cua 1 ho so. Ho so khong co du lieu loai nao thi khong tra bang do.</summary>
        public static List<KdlLaoCaiTable> Build(KdlLaoCaiBuildContext c)
        {
            List<KdlLaoCaiTable> tables = new List<KdlLaoCaiTable>();
            try
            {
                if (c == null || c.Treatment == null) return tables;
                MOS.SDO.HisKskDataSDO sdo = LoadKskData(c.Treatment.ID);
                if (sdo == null) return tables;

                List<KskVisit> visits = BuildVisits(sdo, c.Treatment);
                if (visits.Count == 0) return tables;

                KskContext k = BuildContext(c, sdo);
                foreach (KskVisit v in visits)
                {
                    string luotKham = S(v.ServiceReq.SERVICE_REQ_CODE);
                    if (luotKham == "")
                    {
                        LogSystem.Warn("KdlLaoCai KSK - y lenh khong co SERVICE_REQ_CODE, bo qua. SERVICE_REQ_ID=" + v.ServiceReq.ID);
                        continue;
                    }
                    KdlLaoCaiRecord rec = new KdlLaoCaiRecord();
                    rec.IdBanGhi = c.Id(luotKham);
                    string dataType = ChooseDataType(k, v);
                    FillCommon(rec, k, v, luotKham);
                    if (dataType == DT_DUOI6) FillUnderSix(rec, k, v);
                    else if (dataType == DT_6_18) FillSixToEighteen(rec, k, v);
                    else FillOverEighteen(rec, k, v);
                    KdlLaoCaiApi.Add(tables, dataType, rec);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
            return tables;
        }

        #region Nap du lieu

        /// <summary>1 call gop api/HisKskSync/GetKskData theo ho so (BE quy doi TREATMENT_ID -> cac y lenh KSK).</summary>
        private static MOS.SDO.HisKskDataSDO LoadKskData(long treatmentId)
        {
            try
            {
                CommonParam param = new CommonParam();
                MOS.Filter.HisKskDataFilter filter = new MOS.Filter.HisKskDataFilter();
                filter.TREATMENT_ID = treatmentId;
                MOS.SDO.HisKskDataSDO result = new Inventec.Common.Adapter.BackendAdapter(param)
                    .Get<MOS.SDO.HisKskDataSDO>(URI_GET_KSK_DATA, ApiConsumers.MosConsumer, filter, param);
                if (result == null && param.HasException)
                {
                    LogSystem.Warn("KdlLaoCai KSK - Goi API that bai: " + URI_GET_KSK_DATA + ", TREATMENT_ID=" + treatmentId);
                }
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error("KdlLaoCai KSK - Goi API loi: " + URI_GET_KSK_DATA, ex);
                return null;
            }
        }

        /// <summary>Gom luot KSK: y lenh co ban ghi U6/U18/O18 (chua xoa) + y lenh chua xoa. Sap theo thoi gian y lenh.</summary>
        private static List<KskVisit> BuildVisits(MOS.SDO.HisKskDataSDO sdo, V_HIS_TREATMENT_12 treatment)
        {
            List<KskVisit> result = new List<KskVisit>();
            try
            {
                Dictionary<long, HIS_KSK_UNDER_SIX> u6 = FirstBySr(sdo.HisKskUnderSixs, o => o.SERVICE_REQ_ID, o => o.IS_DELETE);
                Dictionary<long, HIS_KSK_UNDER_EIGHTEEN> u18 = FirstBySr(sdo.HisKskUnderEighteens, o => o.SERVICE_REQ_ID, o => o.IS_DELETE);
                Dictionary<long, HIS_KSK_OVER_EIGHTEEN> o18 = FirstBySr(sdo.HisKskOverEighteens, o => o.SERVICE_REQ_ID, o => o.IS_DELETE);
                Dictionary<long, HIS_KSK_GENERAL> gen = FirstBySr(sdo.HisKskGenerals, o => o.SERVICE_REQ_ID, o => o.IS_DELETE);

                HashSet<long> srIds = new HashSet<long>(u6.Keys);
                srIds.UnionWith(u18.Keys);
                srIds.UnionWith(o18.Keys);
                if (srIds.Count == 0) return result;

                List<HIS_SERVICE_REQ> srs = KdlLaoCaiApi.GetByIds<HIS_SERVICE_REQ>(URI_SERVICE_REQ_GET, srIds,
                    ids => new MOS.Filter.HisServiceReqFilter { IDs = ids });
                HashSet<long> added = new HashSet<long>();
                foreach (HIS_SERVICE_REQ sr in srs)
                {
                    if (sr == null || sr.IS_DELETE == IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE || !srIds.Contains(sr.ID)) continue;
                    if (!added.Add(sr.ID)) continue;
                    KskVisit v = new KskVisit();
                    v.ServiceReq = sr;
                    v.General = Val(gen, sr.ID);
                    v.UnderSix = Val(u6, sr.ID);
                    v.UnderEighteen = Val(u18, sr.ID);
                    v.OverEighteen = Val(o18, sr.ID);
                    // NGAY_KHAM: thoi gian y lenh KSK; rong -> thoi gian ket luan; rong -> thoi gian vao (CSV STT 27)
                    v.ExamTime = sr.INTRUCTION_TIME > 0 ? sr.INTRUCTION_TIME
                        : (v.General != null && v.General.CONCLUSION_TIME.HasValue && v.General.CONCLUSION_TIME.Value > 0 ? v.General.CONCLUSION_TIME.Value : treatment.IN_TIME);
                    result.Add(v);
                }
                if (result.Count < srIds.Count)
                {
                    LogSystem.Warn("KdlLaoCai KSK - Co " + (srIds.Count - result.Count) + " luot KSK khong lay duoc y lenh (da xoa/loi API). TREATMENT_ID=" + treatment.ID);
                }
                result = result.OrderBy(o => o.ExamTime).ThenBy(o => o.ServiceReq.ID).ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
            return result;
        }

        private static KskContext BuildContext(KdlLaoCaiBuildContext c, MOS.SDO.HisKskDataSDO sdo)
        {
            KskContext k = new KskContext();
            try
            {
                k.C = c;
                k.Patient = KdlLaoCaiApi.Get<HIS_PATIENT>(URI_PATIENT_GET, new MOS.Filter.HisPatientFilter { ID = c.Treatment.PATIENT_ID }).FirstOrDefault();
                if (k.Patient == null)
                {
                    LogSystem.Warn("KdlLaoCai KSK - Khong lay duoc HIS_PATIENT, dung thong tin TDL cua ho so. PATIENT_ID=" + c.Treatment.PATIENT_ID);
                }
                k.MaLoaiKcb = ResolveMaLoaiKcb(c);
                k.RankMap = BuildRankMap(BackendDataWorker.Get<HIS_HEALTH_EXAM_RANK>()
                    .Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE).ToList());

                k.DhstById = new Dictionary<long, HIS_DHST>();
                if (sdo.HisDhsts != null)
                {
                    foreach (HIS_DHST d in sdo.HisDhsts)
                    {
                        if (d != null && !k.DhstById.ContainsKey(d.ID)) k.DhstById[d.ID] = d;
                    }
                }
                k.VatyByU18 = (sdo.HisKskUneiVatys ?? new List<HIS_KSK_UNEI_VATY>())
                    .Where(o => o != null && o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE)
                    .ToLookup(o => o.KSK_UNDER_EIGHTEEN_ID);
                k.DityByO18 = (sdo.HisPeriodDriverDitys ?? new List<HIS_PERIOD_DRIVER_DITY>())
                    .Where(o => o != null && o.KSK_OVER_EIGHTEEN_ID.HasValue && o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE)
                    .ToLookup(o => o.KSK_OVER_EIGHTEEN_ID.Value);
                k.VaccineCodeById = new Dictionary<long, string>();
                foreach (HIS_VACCINE_TYPE t in sdo.HisVaccineTypes ?? new List<HIS_VACCINE_TYPE>())
                {
                    if (t != null) k.VaccineCodeById[t.ID] = S(t.VACCINE_TYPE_CODE);
                }
                k.DiseaseCodeById = new Dictionary<long, string>();
                foreach (HIS_DISEASE_TYPE t in sdo.HisDiseaseTypes ?? new List<HIS_DISEASE_TYPE>())
                {
                    if (t != null) k.DiseaseCodeById[t.ID] = S(t.DISEASE_TYPE_CODE);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
            return k;
        }

        /// <summary>
        /// Sinh hieu cua luot: theo DHST_ID cua bang chi tiet, roi cua HIS_KSK_GENERAL;
        /// khong co -> ban ghi sinh hieu dau tien cua dot dieu tri (CSV: "fallback DHST cung dot dieu tri"), goi API toi da 1 lan/ho so.
        /// </summary>
        private static HIS_DHST GetDhst(KskContext k, long? detailDhstId, KskVisit v)
        {
            try
            {
                HIS_DHST d;
                if (detailDhstId.HasValue && k.DhstById.TryGetValue(detailDhstId.Value, out d)) return d;
                if (v.General != null && v.General.DHST_ID.HasValue && k.DhstById.TryGetValue(v.General.DHST_ID.Value, out d)) return d;
                if (!k.TreatmentDhstsLoaded)
                {
                    k.TreatmentDhstsLoaded = true;
                    k.TreatmentDhsts = KdlLaoCaiApi.Get<HIS_DHST>(URI_DHST_GET, new MOS.Filter.HisDhstFilter { TREATMENT_ID = k.C.Treatment.ID })
                        .Where(o => o != null && o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE)
                        .OrderBy(o => o.ID).ToList();
                }
                return k.TreatmentDhsts != null ? k.TreatmentDhsts.FirstOrDefault() : null;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
        }

        #endregion

        #region Chon bang + truong chung

        /// <summary>Tuoi tron nam tai NGAY_KHAM: &lt;6 -> tre_duoi6, 6-&lt;18 -> 6_18, &gt;=18 -> tu18. Thieu ngay sinh -> theo bang chi tiet co du lieu (O18 &gt; U18 &gt; U6).</summary>
        private static string ChooseDataType(KskContext k, KskVisit v)
        {
            try
            {
                int? age = AgeYears(Dob(k), v.ExamTime);
                if (age.HasValue)
                {
                    if (age.Value < 6) return DT_DUOI6;
                    if (age.Value < 18) return DT_6_18;
                    return DT_TU18;
                }
                if (v.OverEighteen != null) return DT_TU18;
                if (v.UnderEighteen != null) return DT_6_18;
                return DT_DUOI6;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return DT_TU18;
            }
        }

        /// <summary>Cac truong co o ca 3 bang (khong phu thuoc bang chi tiet).</summary>
        private static void FillCommon(KdlLaoCaiRecord rec, KskContext k, KskVisit v, string luotKham)
        {
            try
            {
                V_HIS_TREATMENT_12 t = k.C.Treatment;
                HIS_PATIENT p = k.Patient;
                Set(rec, "HO_TEN", p != null ? p.VIR_PATIENT_NAME : t.TDL_PATIENT_NAME);
                Set(rec, "NGAY_SINH", KdlLaoCaiApi.Time(Dob(k), DATE_FORMAT));
                Set(rec, "GIOI_TINH", KdlLaoCaiApi.Gender(p != null ? p.GENDER_ID : t.TDL_PATIENT_GENDER_ID));
                if (p != null)
                {
                    Set(rec, "SO_CCCD", First(p.CCCD_NUMBER, p.PASSPORT_NUMBER));
                    Set(rec, "MA_DANTOC", p.ETHNIC_CODE);
                    Set(rec, "NHOM_MAU", p.BLOOD_ABO_CODE);
                    Set(rec, "DIA_CHI", p.VIR_ADDRESS);
                    Set(rec, "MATINH_CU_TRU", p.PROVINCE_CODE);
                    Set(rec, "MAXA_CU_TRU", p.COMMUNE_CODE);
                }
                Set(rec, "LUOT_KHAM", luotKham);
                Set(rec, "MA_CSKCB", k.C.Branch != null ? k.C.Branch.HEIN_MEDI_ORG_CODE : "");
                Set(rec, "MA_CSKCB_GLN", k.C.Facility != null ? k.C.Facility.GetExtra("MA_CSKCB_GLN") : "");
                Set(rec, "CKS_CSKB", k.C.Facility != null ? k.C.Facility.GetExtra("CKS_CSKB") : "");
                Set(rec, "MA_LOAI_KCB", k.MaLoaiKcb);
                Set(rec, "NGAY_KHAM", KdlLaoCaiApi.Time(v.ExamTime, DATE_FORMAT));

                HIS_KSK_GENERAL g = v.General;
                if (g != null)
                {
                    Set(rec, "TS_GIA_DINH_CO", HasFlag(g.FAMILY_HISTORY_ICD_CODE));
                    Set(rec, "TS_GIA_DINH", g.FAMILY_HISTORY_ICD_CODE);
                    Set(rec, "KL_BENH", g.CONCLUSION_ICD_CODE);
                }
                // CKS_NGUOI_KET_LUAN: de rong - chua chot gui anh chu ky hay chu ky so (00-KET-LUAN muc 9)
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        /// <summary>Truong chung cua bang 6_18 va tu18 (thong tin hanh chinh, DHST, mat/TMH/RHM).</summary>
        private static void FillAdultLike(KdlLaoCaiRecord rec, KskContext k, KskVisit v, HIS_DHST dhst)
        {
            try
            {
                HIS_PATIENT p = k.Patient;
                if (p != null)
                {
                    Set(rec, "DIEN_THOAI", First(p.MOBILE, p.PHONE));
                    Set(rec, "NGAY_CAP", KdlLaoCaiApi.Time(p.CCCD_DATE, DATE_FORMAT));
                    Set(rec, "NOI_CAP", p.CCCD_PLACE);
                }
                Set(rec, "LY_DO_KHAM", First(v.ServiceReq.HOSPITALIZATION_REASON, k.C.Treatment.HOSPITALIZATION_REASON));
                if (dhst != null)
                {
                    Set(rec, "CHIEU_CAO", KdlLaoCaiApi.Num(dhst.HEIGHT));
                    Set(rec, "CAN_NANG", KdlLaoCaiApi.Num(dhst.WEIGHT));
                    Set(rec, "BMI", Bmi(dhst));
                    Set(rec, "MACH", KdlLaoCaiApi.Num(dhst.PULSE));
                    if (dhst.BLOOD_PRESSURE_MAX.HasValue && dhst.BLOOD_PRESSURE_MIN.HasValue)
                    {
                        Set(rec, "HUYET_AP", dhst.BLOOD_PRESSURE_MAX.Value.ToString(CultureInfo.InvariantCulture) + "/" + dhst.BLOOD_PRESSURE_MIN.Value.ToString(CultureInfo.InvariantCulture));
                    }
                }
                HIS_KSK_GENERAL g = v.General;
                if (g != null)
                {
                    Set(rec, "TS_BAN_THAN", g.PERSONAL_HISTORY_ICD_CODE);
                    Set(rec, "DANG_DIEU_TRI", HasFlag(g.TREATING_DISEASE_ICD_CODE));
                }
                // Khoi CLS (DV_CLS..CKS_CLS) va cac truong CKS_* bac si: de rong - chua chot (00-KET-LUAN muc 9)
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        /// <summary>Thi luc / thinh luc / rang ham mat (cung ten cot o U18 va O18).</summary>
        private static void FillEyeEntStoma(KdlLaoCaiRecord rec, string eyeR, string eyeL, string glassR, string glassL, string eyeDisease,
            string entLN, string entLW, string entRN, string entRW, string entDisease, string upper, string lower, string stomaDisease)
        {
            Set(rec, "TL_KHONG_KINH_MP", eyeR);
            Set(rec, "TL_KHONG_KINH_MT", eyeL);
            Set(rec, "TL_CO_KINH_MP", glassR);
            Set(rec, "TL_CO_KINH_MT", glassL);
            Set(rec, "BENH_MAT", eyeDisease);
            Set(rec, "THINH_LUC_TT_NOI_THUONG", entLN);
            Set(rec, "THINH_LUC_TT_NOI_THAM", entLW);
            Set(rec, "THINH_LUC_TP_NOI_THUONG", entRN);
            Set(rec, "THINH_LUC_TP_NOI_THAM", entRW);
            Set(rec, "BENH_TMH", entDisease);
            Set(rec, "HAM_TREN", upper);
            Set(rec, "HAM_DUOI", lower);
            Set(rec, "BENH_RHM", stomaDisease);
        }

        #endregion

        #region Bang tre duoi 6

        private static void FillUnderSix(KdlLaoCaiRecord rec, KskContext k, KskVisit v)
        {
            try
            {
                V_HIS_TREATMENT_12 t = k.C.Treatment;
                HIS_KSK_UNDER_SIX u = v.UnderSix;
                HIS_KSK_GENERAL g = v.General;
                // Nguoi di cung: SO_CCCD + dien thoai lay tu nguoi nha dot dieu tri (CSV STT 13, 15)
                Set(rec, "SO_CCCD_NGUOI_DI_CUNG", t.TDL_RELATIVE_CMND_NUMBER);
                Set(rec, "DIEN_THOAI_NGUOI_DI_CUNG", First(t.TDL_PATIENT_RELATIVE_MOBILE, t.TDL_PATIENT_RELATIVE_PHONE));
                if (g != null)
                {
                    Set(rec, "TS_BAN_THAN_CO", HasFlag(g.PERSONAL_HISTORY_ICD_CODE));
                    Set(rec, "TS_BAN_THAN", g.PERSONAL_HISTORY_ICD_CODE);
                    FillConclusionUnderSix(rec, g);
                }
                if (u == null)
                {
                    Set(rec, "HO_TEN_NGUOI_DI_CUNG", t.TDL_PATIENT_RELATIVE_NAME);
                    LogSystem.Warn("KdlLaoCai KSK - Tre duoi 6 tuoi nhung luot khong co HIS_KSK_UNDER_SIX, chi gui truong chung. SERVICE_REQ_ID=" + v.ServiceReq.ID);
                    return;
                }
                if (k.Patient == null || S(k.Patient.VIR_ADDRESS) == "") Set(rec, "DIA_CHI", u.RESIDENCE);
                Set(rec, "TUAN_THAI", IntText(u.GESTATIONAL_AGE_WEEK));
                Set(rec, "SINH_NON", Code(u.IS_PREMATURE_BIRTH));
                Set(rec, "HO_TEN_NGUOI_DI_CUNG", First(u.ACCOMPANY_PERSON_NAME, t.TDL_PATIENT_RELATIVE_NAME));
                Set(rec, "MOI_QUAN_HE", RelCode(u.ACCOMPANY_RELATIONSHIP));
                Set(rec, "TS_TIEP_XUC_LAO", Code(u.IS_TB_CONTACT));
                Set(rec, "DOI_TUONG", u.KSK_PATIENT_TYPES);
                Set(rec, "NGUON_CHI_TRA", Code(u.KSK_PAY_SOURCE));
                Set(rec, "CHUYEN_CSKCB", Code(u.IS_TRANSFER_MEDI_ORG));
                FillUnderSixVital(rec, u);
                FillUnderSixExam(rec, u);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        /// <summary>Sinh ton, dinh duong, phat trien, tiem chung tre &lt;6.</summary>
        private static void FillUnderSixVital(KdlLaoCaiRecord rec, HIS_KSK_UNDER_SIX u)
        {
            Set(rec, "NHIET_DO", u.TEMPERATURE);
            Set(rec, "DG_NHIET_DO", Code(u.TEMPERATURE_EVAL));
            Set(rec, "MACH", u.PULSE);
            Set(rec, "DG_MACH", Code(u.PULSE_EVAL));
            Set(rec, "NHIP_THO", u.RESPIRATORY_RATE);
            Set(rec, "DG_NHIP_THO", Code(u.RESPIRATORY_EVAL));
            Set(rec, "CHIEU_DAI", DecText(u.BODY_LENGTH));
            Set(rec, "CHIEU_DAI_TUOI_SD", u.BODY_LENGTH_AGE_SD);
            Set(rec, "CAN_NANG", u.WEIGHT);
            Set(rec, "CAN_NANG_TUOI_SD", u.WEIGHT_AGE_SD);
            Set(rec, "VONG_DAU", DecText(u.HEAD_CIRCUMFERENCE));
            Set(rec, "DG_VONG_DAU", Code(u.HEAD_CIRC_EVAL));
            Set(rec, "CHU_VI_CANH_TAY", DecText(u.ARM_CIRCUMFERENCE));
            Set(rec, "DD_BINH_THUONG", NormalFlag(u.IS_NUTRITIONAL_EDEMA, u.IS_ANEMIA_SIGN, u.IS_RICKETS_SIGN, u.IS_MALNUTRITION, u.IS_OVERWEIGHT));
            Set(rec, "PHU_DINH_DUONG", Code(u.IS_NUTRITIONAL_EDEMA));
            Set(rec, "THIEU_MAU", Code(u.IS_ANEMIA_SIGN));
            Set(rec, "COI_XUONG", Code(u.IS_RICKETS_SIGN));
            Set(rec, "SUY_DINH_DUONG", Code(u.IS_MALNUTRITION));
            Set(rec, "THUA_CAN_BEO_PHI", Code(u.IS_OVERWEIGHT));
            Set(rec, "PT_TINH_THAN", Code(u.MENTAL_DEV_NORMAL));
            Set(rec, "PT_VAN_DONG", Code(u.MOTOR_DEV_NORMAL));
            Set(rec, "NGUY_CO_TU_KY", Code(u.AUTISM_RISK));
            Set(rec, "TC_LAO_SO_SINH", Code(u.VACCINE_TB));
            Set(rec, "TC_VGB_MUI1", Code(u.VACCINE_HEPB1));
            Set(rec, "TC_DAY_DU", Code(u.VACCINE_FULL_BY_AGE));
        }

        /// <summary>Kham lam sang tre &lt;6. Bt01: HIS 1=BT 2=KBT -&gt; Kho 1/0; NGHE_TIM dao (Bt10) theo CSV STT 85.</summary>
        private static void FillUnderSixExam(KdlLaoCaiRecord rec, HIS_KSK_UNDER_SIX u)
        {
            Set(rec, "MAU_SAC_DA", Code(u.SKIN_COLOR));
            Set(rec, "LONG_BAN_TAY", Code(u.PALM_EVAL));
            Set(rec, "THOP", Code(u.FONTANEL));
            Set(rec, "KICH_THUOC_DAU", Bt01(u.HEAD_SHAPE));
            Set(rec, "VAN_DONG_CO", Code(u.NECK_MOTION));
            Set(rec, "KHOI_BAT_THUONG_DAU_CO", Code(u.HEAD_ABNORMAL_MASS));
            Set(rec, "VI_TRI_MAT", Code(u.EYE_POSITION));
            Set(rec, "MI_MAT_KET_MAC", Code(u.EYELID_CONJUNCTIVA));
            Set(rec, "LAC_MAT", Code(u.STRABISMUS));
            Set(rec, "DONG_TU", Bt01(u.PUPIL));
            Set(rec, "TAI_MANG_NHI", Bt01(u.EAR_EARDRUM));
            Set(rec, "DAP_UNG_AM_THANH", Bt01(u.SOUND_RESPONSE));
            Set(rec, "KHOI_SUNG_SAU_TAI", Code(u.EAR_SWELLING));
            Set(rec, "CHAY_MU_TAI", Code(u.EAR_DISCHARGE));
            Set(rec, "HINH_DANG_MUI", Code(u.NOSE_SHAPE));
            Set(rec, "CHAY_NUOC_MUI", Code(u.RUNNY_NOSE));
            Set(rec, "NGHET_MUI", Code(u.STUFFY_NOSE));
            Set(rec, "HONG", Bt01(u.THROAT));
            Set(rec, "HINH_DANG_MIENG", Code(u.MOUTH_SHAPE));
            Set(rec, "RANG_SUA_SO_SINH", Code(u.NEONATAL_TEETH));
            Set(rec, "HINH_DANG_LUOI", Code(u.TONGUE_SHAPE));
            Set(rec, "DINH_THANG_LUOI", Code(u.TONGUE_TIE));
            Set(rec, "NAM_MIENG", Code(u.ORAL_THRUSH));
            Set(rec, "CAM_NHO", Code(u.SMALL_CHIN));
            Set(rec, "SAU_RANG", Code(u.TOOTH_DECAY));
            Set(rec, "NHIP_THO_KHONG_DEU", Code(u.IRREGULAR_BREATH));
            Set(rec, "THO_RUT_LOM", Code(u.CHEST_RETRACTION));
            Set(rec, "TIENG_THO_BAT_THUONG", Code(u.ABNORMAL_BREATH_SOUND));
            Set(rec, "SUY_HO_HAP", Code(u.RESP_FAILURE_SIGN));
            Set(rec, "NGHE_PHOI", Bt01(u.LUNG_AUSCULTATION));
            Set(rec, "VI_TRI_MOM_TIM", Bt01(u.APEX_POSITION));
            Set(rec, "MACH_NGOAI_VI", Code(u.PERIPHERAL_PULSE));
            Set(rec, "NGHE_TIM", Bt10(u.HEART_AUSCULTATION));
            Set(rec, "HINH_DANG_BUNG_RON", Bt01(u.ABDOMEN_NAVEL));
            Set(rec, "GAN_LACH_TO", Code(u.HEPATOSPLENOMEGALY));
            Set(rec, "KHOI_BAT_THUONG_BUNG", Code(u.ABDOMEN_MASS));
            Set(rec, "LO_HAU_MON", Bt01(u.ANUS));
            Set(rec, "CQ_SINH_DUC_NGOAI", Bt01(u.GENITALIA));
            Set(rec, "VAN_DONG_KHONG_DOI_XUNG", Code(u.ASYMMETRIC_MOVEMENT));
            Set(rec, "PX_BU", Code(u.SUCKING_REFLEX));
            Set(rec, "PX_NAM", Code(u.GRASP_REFLEX));
            Set(rec, "PX_MORO", Code(u.MORO_REFLEX));
            Set(rec, "TRUONG_LUC_CO", Code(u.MUSCLE_TONE));
            Set(rec, "KHOP_HANG", Code(u.HIP_JOINT));
            Set(rec, "PX_CO", Bt01(u.MUSCLE_REFLEX));
            Set(rec, "LUNG_COT_SONG", Bt01(u.SPINE_CHECK));
            Set(rec, "TU_CHI_KHOP", Bt01(u.LIMBS_JOINTS));
            Set(rec, "DANG_DI", Bt01(u.GAIT));
        }

        /// <summary>Ket luan tre &lt;6: HEALTH_CONCLUSION_TYPE 1=binh thuong, 2=nguy co lao, 3=co van de; chua chon -> rong.</summary>
        private static void FillConclusionUnderSix(KdlLaoCaiRecord rec, HIS_KSK_GENERAL g)
        {
            if (g.HEALTH_CONCLUSION_TYPE.HasValue)
            {
                Set(rec, "KL_BINH_THUONG", g.HEALTH_CONCLUSION_TYPE.Value == 1 ? "1" : "0");
                Set(rec, "KL_NGUY_CO_LAO", g.HEALTH_CONCLUSION_TYPE.Value == 2 ? "1" : "0");
                Set(rec, "KL_CO_VAN_DE", g.HEALTH_CONCLUSION_TYPE.Value == 3 ? "1" : "0");
            }
            Set(rec, "KL_VAN_DE_SUC_KHOE", g.DISEASES);
            Set(rec, "HEN_KHAM_LAN_SAU", HasFlag(g.TREATMENT_INSTRUCTION));
        }

        #endregion

        #region Bang 6 - 18

        private static void FillSixToEighteen(KdlLaoCaiRecord rec, KskContext k, KskVisit v)
        {
            try
            {
                V_HIS_TREATMENT_12 t = k.C.Treatment;
                HIS_KSK_UNDER_EIGHTEEN u = v.UnderEighteen;
                HIS_KSK_GENERAL g = v.General;
                // Nguoi giam ho = nguoi nha dot dieu tri (CSV STT 9, 10, 14 theo mapper QD2062)
                Set(rec, "HO_TEN_NGUOI_GIAM_HO", t.TDL_PATIENT_RELATIVE_NAME);
                Set(rec, "SO_CCCD_NGUOI_GIAM_HO", t.TDL_RELATIVE_CMND_NUMBER);
                Set(rec, "DIEN_THOAI_NGUOI_GIAM_HO", First(t.TDL_PATIENT_RELATIVE_MOBILE, t.TDL_PATIENT_RELATIVE_PHONE));
                FillAdultLike(rec, k, v, GetDhst(k, u != null ? u.DHST_ID : null, v));
                if (g != null) Set(rec, "BENH_SAN_KHOA", g.OBSTETRIC_DISEASE_ICD_CODE);
                if (u == null)
                {
                    if (g != null)
                    {
                        Set(rec, "PL_SUC_KHOE", RankPlsk(g.HEALTH_EXAM_RANK_ID, k.RankMap));
                        Set(rec, "TINH_TRANG_SUC_KHOE", g.DISEASES);
                    }
                    LogSystem.Warn("KdlLaoCai KSK - Tuoi 6-18 nhung luot khong co HIS_KSK_UNDER_EIGHTEEN, chi gui truong chung. SERVICE_REQ_ID=" + v.ServiceReq.ID);
                    return;
                }
                Set(rec, "DOI_TUONG", u.KSK_PATIENT_TYPES);
                Set(rec, "NGUON_CHI_TRA", Code(u.KSK_PAY_SOURCE));
                if (u.OBSTETRIC_ABNORMAL_CODES.HasValue && u.OBSTETRIC_ABNORMAL_CODES.Value > 0)
                {
                    Set(rec, "SAN_KHOA_BINH_THUONG", "0");
                    Set(rec, "SAN_KHOA_KHONG_BT", Code(u.OBSTETRIC_ABNORMAL_CODES));
                }
                FillVaccines(rec, k, u);
                Set(rec, "TS_BAN_THAN_CO", HasFlag(u.PATHOLOGICAL_HISTORY));
                Set(rec, "BENH_THUOC_DANG_DUNG", JoinNonEmpty(" - ", g != null ? g.TREATING_DISEASE_ICD_NAME : null, u.MEDICINE_USING));
                Set(rec, "PL_THE_LUC", RankText(u.DHST_RANK, k.RankMap));
                Set(rec, "KQ_TUAN_HOAN", u.EXAM_CIRCULATION);
                Set(rec, "KQ_HO_HAP", u.EXAM_RESPIRATORY);
                Set(rec, "KQ_TIEU_HOA", u.EXAM_DIGESTION);
                Set(rec, "KQ_THAN_TN_SD", u.EXAM_KIDNEY_UROLOGY);
                Set(rec, "KQ_THAN_KINH", u.EXAM_NEURO_MENTAL);
                Set(rec, "KQ_TAM_THAN", u.EXAM_MENTAL);
                Set(rec, "KQ_LAM_SANG_KHAC", u.EXAM_CLINICAL_OTHER);
                FillEyeEntStoma(rec, u.EXAM_EYESIGHT_RIGHT, u.EXAM_EYESIGHT_LEFT, u.EXAM_EYESIGHT_GLASS_RIGHT, u.EXAM_EYESIGHT_GLASS_LEFT, u.EXAM_EYE_DISEASE,
                    u.EXAM_ENT_LEFT_NORMAL, u.EXAM_ENT_LEFT_WHISPER, u.EXAM_ENT_RIGHT_NORMAL, u.EXAM_ENT_RIGHT_WHISPER, u.EXAM_ENT_DISEASE,
                    u.EXAM_STOMATOLOGY_UPPER, u.EXAM_STOMATOLOGY_LOWER, u.EXAM_STOMATOLOGY_DISEASE);
                // PL_SUC_KHOE: uu tien bang <18, khong quy doi duoc thi lay HIS_KSK_GENERAL (CSV STT 83)
                string pl = RankPlsk(u.HEALTH_EXAM_RANK_ID, k.RankMap);
                if (pl == "" && g != null) pl = RankPlsk(g.HEALTH_EXAM_RANK_ID, k.RankMap);
                Set(rec, "PL_SUC_KHOE", pl);
                Set(rec, "TINH_TRANG_SUC_KHOE", First(u.PROBLEM_HEALTH, g != null ? g.DISEASES : null));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        /// <summary>Tiem chung 6-18: dong HIS_KSK_UNEI_VATY theo ma vac-xin KSK01..KSK07; CONDITION_TYPE 1-&gt;1, 2-&gt;0, 3-&gt;99.</summary>
        private static void FillVaccines(KdlLaoCaiRecord rec, KskContext k, HIS_KSK_UNDER_EIGHTEEN u)
        {
            foreach (HIS_KSK_UNEI_VATY vaty in k.VatyByU18[u.ID])
            {
                string code;
                string field;
                if (!k.VaccineCodeById.TryGetValue(vaty.VACCINE_TYPE_ID, out code) || !VACCINE_FIELD.TryGetValue(code, out field)) continue;
                if (!vaty.CONDITION_TYPE.HasValue) continue;
                string val = vaty.CONDITION_TYPE.Value == 1 ? "1" : (vaty.CONDITION_TYPE.Value == 2 ? "0" : (vaty.CONDITION_TYPE.Value == 3 ? "99" : ""));
                Set(rec, field, val);
            }
        }

        #endregion

        #region Bang tu 18

        private static void FillOverEighteen(KdlLaoCaiRecord rec, KskContext k, KskVisit v)
        {
            try
            {
                HIS_KSK_OVER_EIGHTEEN o = v.OverEighteen;
                HIS_KSK_GENERAL g = v.General;
                // MA_NGHE_NGHIEP: ma nghe dot dieu tri, rong thi cua benh nhan; KHONG cat 2 ky tu (dac ta 5 ky tu)
                Set(rec, "MA_NGHE_NGHIEP", First(k.C.Treatment.TDL_PATIENT_CAREER_CODE, k.Patient != null ? k.Patient.CAREER_CODE : null));
                if (k.Patient != null) Set(rec, "NOI_LAM_VIEC", k.Patient.WORK_PLACE);
                FillAdultLike(rec, k, v, GetDhst(k, o != null ? o.DHST_ID : null, v));
                if (g != null)
                {
                    Set(rec, "TS_THAI_SAN", HasFlag(g.OBSTETRIC_DISEASE_ICD_CODE));
                    Set(rec, "BENH_THAI_SAN", g.OBSTETRIC_DISEASE_ICD_CODE);
                }
                if (o == null)
                {
                    if (g != null) Set(rec, "TINH_TRANG_SUC_KHOE", g.DISEASES);
                    LogSystem.Warn("KdlLaoCai KSK - Tu 18 tuoi nhung luot khong co HIS_KSK_OVER_EIGHTEEN, chi gui truong chung. SERVICE_REQ_ID=" + v.ServiceReq.ID);
                    return;
                }
                Set(rec, "DOI_TUONG", o.KSK_PATIENT_TYPES);
                Set(rec, "NGUON_CHI_TRA", Code(o.KSK_PAY_SOURCE));
                FillDiseaseHistory(rec, k, o);
                Set(rec, "TS_TEN_BENH_KHAC", IcdCodesOnly(o.PATHOLOGICAL_HISTORY));
                Set(rec, "THUOC_DANG_DUNG", o.MEDICINE_USING);
                Set(rec, "THUOC_THAI_SAN", o.MATERNITY_HISTORY);
                Set(rec, "PL_THE_LUC", RankText(o.DHST_RANK, k.RankMap));
                FillOverEighteenExam(rec, k, o);
                FillEyeEntStoma(rec, o.EXAM_EYESIGHT_RIGHT, o.EXAM_EYESIGHT_LEFT, o.EXAM_EYESIGHT_GLASS_RIGHT, o.EXAM_EYESIGHT_GLASS_LEFT, o.EXAM_EYE_DISEASE,
                    o.EXAM_ENT_LEFT_NORMAL, o.EXAM_ENT_LEFT_WHISPER, o.EXAM_ENT_RIGHT_NORMAL, o.EXAM_ENT_RIGHT_WHISPER, o.EXAM_ENT_DISEASE,
                    o.EXAM_STOMATOLOGY_UPPER, o.EXAM_STOMATOLOGY_LOWER, o.EXAM_STOMATOLOGY_DISEASE);
                Set(rec, "PL_MAT", RankText(o.EXAM_EYE_RANK, k.RankMap));
                Set(rec, "PL_TMH", RankText(o.EXAM_ENT_RANK, k.RankMap));
                Set(rec, "PL_RHM", RankText(o.EXAM_STOMATOLOGY_RANK, k.RankMap));
                Set(rec, "PL_SUC_KHOE", RankPlsk(o.HEALTH_EXAM_RANK_ID, k.RankMap));
                // TINH_TRANG_SUC_KHOE: mo ta phan loai (van de suc khoe) cua bang >=18, rong thi benh tat o phan ket luan
                Set(rec, "TINH_TRANG_SUC_KHOE", First(o.HEALTH_EXAM_RANK_DESCRIPTION, g != null ? g.DISEASES : null));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        /// <summary>Kham lam sang theo chuyen khoa &gt;=18: ket qua + phan loai 1..5.</summary>
        private static void FillOverEighteenExam(KdlLaoCaiRecord rec, KskContext k, HIS_KSK_OVER_EIGHTEEN o)
        {
            SetExam(rec, k, "TUAN_HOAN", o.EXAM_CIRCULATION, o.EXAM_CIRCULATION_RANK);
            SetExam(rec, k, "HO_HAP", o.EXAM_RESPIRATORY, o.EXAM_RESPIRATORY_RANK);
            SetExam(rec, k, "TIEU_HOA", o.EXAM_DIGESTION, o.EXAM_DIGESTION_RANK);
            SetExam(rec, k, "THAN_TN_SD", o.EXAM_KIDNEY_UROLOGY, o.EXAM_KIDNEY_UROLOGY_RANK);
            SetExam(rec, k, "NOI_TIET", o.EXAM_OEND, o.EXAM_OEND_RANK);
            SetExam(rec, k, "CO_XUONG_KHOP", o.EXAM_MUSCLE_BONE, o.EXAM_MUSCLE_BONE_RANK);
            SetExam(rec, k, "THAN_KINH", o.EXAM_NEUROLOGICAL, o.EXAM_NEUROLOGICAL_RANK);
            SetExam(rec, k, "TAM_THAN", o.EXAM_MENTAL, o.EXAM_MENTAL_RANK);
            SetExam(rec, k, "NGOAI_KHOA", o.EXAM_SURGERY, o.EXAM_SURGERY_RANK);
            SetExam(rec, k, "DA_LIEU", o.EXAM_DERMATOLOGY, o.EXAM_DERMATOLOGY_RANK);
            SetExam(rec, k, "SAN_PHU_KHOA", o.EXAM_OBSTETRIC, o.EXAM_OBSTETRIC_RANK);
        }

        private static void SetExam(KdlLaoCaiRecord rec, KskContext k, string suffix, string result, long? rankId)
        {
            Set(rec, "KQ_" + suffix, result);
            Set(rec, "PL_" + suffix, RankText(rankId, k.RankMap));
        }

        /// <summary>Tien su benh &gt;=18: dong HIS_PERIOD_DRIVER_DITY -&gt; DISEASE_TYPE_CODE 01..22 -&gt; TS_*; gia tri = IS_YES_NO.</summary>
        private static void FillDiseaseHistory(KdlLaoCaiRecord rec, KskContext k, HIS_KSK_OVER_EIGHTEEN o)
        {
            foreach (HIS_PERIOD_DRIVER_DITY dity in k.DityByO18[o.ID])
            {
                string code;
                int n;
                if (!k.DiseaseCodeById.TryGetValue(dity.DISEASE_TYPE_ID, out code)) continue;
                if (!int.TryParse(code, NumberStyles.Integer, CultureInfo.InvariantCulture, out n) || n < 1 || n > DISEASE_FIELD.Length) continue;
                Set(rec, DISEASE_FIELD[n - 1], dity.IS_YES_NO);
            }
        }

        #endregion

        #region MA_LOAI_KCB

        /// <summary>
        /// Port TreatmentTypeCodeResolver.ResolveSingle (His.Bhyt.ExportXml.XML130.Common - plugin chua tham chieu DLL nay):
        /// kham=01 (doi tuong KSK -&gt; 100); noi tru 03 (&lt;4h -&gt; 09); ban ngay 04; TYT xa 06; nhan thuoc 07;
        /// ngoai tru 02 (man tinh: 08 neu co DV ngoai kham/don, nguoc lai 05); con lai theo TREATMENT_TYPE_CODE 11..16, mac dinh 10.
        /// </summary>
        private static string ResolveMaLoaiKcb(KdlLaoCaiBuildContext c)
        {
            string result = "10";
            try
            {
                V_HIS_TREATMENT_12 t = c.Treatment;
                switch (t.TDL_TREATMENT_TYPE_ID)
                {
                    case IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM:
                        result = "01";
                        break;
                    case IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU:
                        result = (t.OUT_TIME.HasValue && t.CLINICAL_IN_TIME.HasValue && t.OUT_TIME.Value - t.CLINICAL_IN_TIME.Value > 0
                            && Inventec.Common.DateTime.Calculation.DifferenceTime(t.CLINICAL_IN_TIME.Value, t.OUT_TIME.Value, Inventec.Common.DateTime.Calculation.UnitDifferenceTime.HOUR) < 4)
                            ? "09" : "03";
                        break;
                    case IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTBANNGAY:
                        result = "04";
                        break;
                    case IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__TYTXA:
                        result = "06";
                        break;
                    case IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__NHANTHUOC:
                        result = "07";
                        break;
                    case IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU:
                        result = ResolveOutPatient(t, c.SereServs);
                        break;
                    default:
                        break;
                }
                if (result == "10")
                {
                    string code = S(t.TREATMENT_TYPE_CODE);
                    if (code == "11" || code == "12" || code == "13" || code == "14" || code == "15" || code == "16") result = code;
                }
                if (result == "01")
                {
                    string kskCode = HisConfigs.Get<string>(CFG_KSK_PATIENT_TYPE_CODE);
                    if (!String.IsNullOrEmpty(kskCode) && c.PatientTypeAlters != null
                        && c.PatientTypeAlters.Exists(o => o.PATIENT_TYPE_CODE == kskCode && o.PATIENT_TYPE_ID == t.TDL_PATIENT_TYPE_ID))
                    {
                        result = "100";
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
            return result;
        }

        private static string ResolveOutPatient(V_HIS_TREATMENT_12 t, List<V_HIS_SERE_SERV_2> sereServs)
        {
            // IS_CHRONIC != 1: khong phai man tinh (giu nguyen dieu kien cua TreatmentTypeCodeResolver)
            if (t.IS_CHRONIC != 1) return "02";
            if (sereServs == null || sereServs.Count == 0) return "10";
            bool hasOther = sereServs.Exists(o => o.TDL_SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH
                && o.TDL_SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT
                && o.TDL_SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT
                && o.TDL_SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONK);
            return hasOther ? "08" : "05";
        }

        #endregion

        #region Phan loai suc khoe (theo Qd1551KskMapper)

        /// <summary>ID danh muc HIS_HEALTH_EXAM_RANK -&gt; so phan loai: ma 99 giu 99; boc so 1..5 trong ma; khong co so -&gt; vi tri 1..5 sau sap xep.</summary>
        private static Dictionary<long, string> BuildRankMap(List<HIS_HEALTH_EXAM_RANK> ranks)
        {
            Dictionary<long, string> map = new Dictionary<long, string>();
            try
            {
                if (ranks == null) return map;
                foreach (HIS_HEALTH_EXAM_RANK r in ranks)
                {
                    int v;
                    if (r != null && !map.ContainsKey(r.ID) && int.TryParse(S(r.HEALTH_EXAM_RANK_CODE), out v) && v == RANK_KHONG_PHAN_LOAI)
                        map[r.ID] = RANK_KHONG_PHAN_LOAI.ToString(CultureInfo.InvariantCulture);
                }
                List<HIS_HEALTH_EXAM_RANK> ordered = ranks.Where(r => r != null && !map.ContainsKey(r.ID))
                    .OrderBy(r => { int n = RankLevel(r.HEALTH_EXAM_RANK_CODE); return n > 0 ? n : int.MaxValue; })
                    .ThenBy(r => r.HEALTH_EXAM_RANK_CODE)
                    .ToList();
                for (int i = 0; i < ordered.Count; i++)
                {
                    HIS_HEALTH_EXAM_RANK r = ordered[i];
                    if (map.ContainsKey(r.ID)) continue;
                    int lv = RankLevel(r.HEALTH_EXAM_RANK_CODE);
                    if (lv >= 1 && lv <= 5) map[r.ID] = lv.ToString(CultureInfo.InvariantCulture);
                    else if (i < 5) map[r.ID] = (i + 1).ToString(CultureInfo.InvariantCulture);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
            return map;
        }

        private static int RankLevel(string code)
        {
            if (String.IsNullOrEmpty(code)) return 0;
            Match m = Regex.Match(code, @"\d+");
            int v;
            return (m.Success && int.TryParse(m.Value, out v)) ? v : 0;
        }

        /// <summary>Phan loai 1..5 (khong nhan 99). Khong tra duoc danh muc nhung gia tri goc la 1..5 thi dung luon.</summary>
        private static string RankText(long? rankId, Dictionary<long, string> map)
        {
            if (!rankId.HasValue) return "";
            string code;
            int v;
            if (map.TryGetValue(rankId.Value, out code) && int.TryParse(code, out v) && v > 0)
                return v == RANK_KHONG_PHAN_LOAI ? "" : v.ToString(CultureInfo.InvariantCulture);
            return (rankId.Value >= 1 && rankId.Value <= 5) ? rankId.Value.ToString(CultureInfo.InvariantCulture) : "";
        }

        /// <summary>PL_SUC_KHOE: nhu RankText nhung nhan them 99 "Khong phan loai suc khoe".</summary>
        private static string RankPlsk(long? rankId, Dictionary<long, string> map)
        {
            string code;
            if (rankId.HasValue && map.TryGetValue(rankId.Value, out code) && code == RANK_KHONG_PHAN_LOAI.ToString(CultureInfo.InvariantCulture))
                return code;
            return RankText(rankId, map);
        }

        #endregion

        #region Ham tien ich

        private static void Set(KdlLaoCaiRecord rec, string field, string value)
        {
            rec.Values[field] = value != null ? value.Trim() : "";
        }

        private static string S(string s)
        {
            return s != null ? s.Trim() : "";
        }

        /// <summary>Gia tri dau tien khac rong.</summary>
        private static string First(params string[] values)
        {
            foreach (string v in values)
            {
                if (!String.IsNullOrWhiteSpace(v)) return v.Trim();
            }
            return "";
        }

        private static string JoinNonEmpty(string separator, params string[] values)
        {
            return String.Join(separator, values.Where(o => !String.IsNullOrWhiteSpace(o)).Select(o => o.Trim()));
        }

        /// <summary>"1" neu chuoi co noi dung, nguoc lai "0".</summary>
        private static string HasFlag(string s)
        {
            return String.IsNullOrWhiteSpace(s) ? "0" : "1";
        }

        /// <summary>Ma trung dac ta: gui nguyen gia tri so; null -&gt; rong.</summary>
        private static string Code(short? v)
        {
            return v.HasValue ? v.Value.ToString(CultureInfo.InvariantCulture) : "";
        }

        /// <summary>HIS 1=binh thuong -&gt; 1; 2=khong binh thuong (hoac 0) -&gt; 0; khac -&gt; rong.</summary>
        private static string Bt01(short? v)
        {
            if (!v.HasValue) return "";
            if (v.Value == 1) return "1";
            if (v.Value == 2 || v.Value == 0) return "0";
            return "";
        }

        /// <summary>Dao cua Bt01: HIS 2=khong binh thuong -&gt; 1 (co bat thuong); 1/0 -&gt; 0.</summary>
        private static string Bt10(short? v)
        {
            if (!v.HasValue) return "";
            if (v.Value == 2) return "1";
            if (v.Value == 1 || v.Value == 0) return "0";
            return "";
        }

        /// <summary>Moi quan he nguoi di cung: HIS 1..5 giu nguyen; 6=Khac -&gt; 9.</summary>
        private static string RelCode(short? v)
        {
            if (!v.HasValue) return "";
            return v.Value == 6 ? "9" : v.Value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Binh thuong suy tu cac co bat thuong: tat ca null -&gt; rong; co co =1 -&gt; 0; nguoc lai 1.</summary>
        private static string NormalFlag(params short?[] flags)
        {
            bool any = false;
            foreach (short? f in flags)
            {
                if (!f.HasValue) continue;
                any = true;
                if (f.Value == 1) return "0";
            }
            return any ? "1" : "";
        }

        /// <summary>Chuoi nhap tu do -&gt; so nguyen dau tien (vd "38 tuan" -&gt; "38").</summary>
        private static string IntText(string s)
        {
            if (String.IsNullOrWhiteSpace(s)) return "";
            Match m = Regex.Match(s, @"\d+");
            return m.Success ? m.Value : "";
        }

        /// <summary>Chuoi nhap tu do -&gt; so thap phan dang Kho (chap nhan dau phay). Khong doc duoc -&gt; rong.</summary>
        private static string DecText(string s)
        {
            if (String.IsNullOrWhiteSpace(s)) return "";
            decimal d;
            string norm = s.Trim().Replace(',', '.');
            return decimal.TryParse(norm, NumberStyles.Number, CultureInfo.InvariantCulture, out d) ? KdlLaoCaiApi.Num(d) : "";
        }

        /// <summary>BMI = W/(H/100)^2 cat 1 so le (theo mapper QD2062); thieu chieu cao -&gt; VIR_BMI.</summary>
        private static string Bmi(HIS_DHST d)
        {
            decimal? bmi = null;
            if (d.WEIGHT.HasValue && d.HEIGHT.HasValue && d.HEIGHT.Value != 0)
            {
                decimal h = d.HEIGHT.Value / 100m;
                bmi = d.WEIGHT.Value / (h * h);
            }
            else if (d.VIR_BMI.HasValue)
            {
                bmi = d.VIR_BMI.Value;
            }
            if (!bmi.HasValue) return "";
            decimal truncated = Math.Truncate(bmi.Value * 10m) / 10m;
            return truncated.ToString("0.0", CultureInfo.InvariantCulture);
        }

        /// <summary>Loc cac ma dung dang ICD-10 trong o text tu do, ghep ';'.</summary>
        private static string IcdCodesOnly(string text)
        {
            if (String.IsNullOrWhiteSpace(text)) return "";
            List<string> codes = new List<string>();
            foreach (Match m in Regex.Matches(text.ToUpperInvariant(), @"\b[A-Z]\d{2}(?:\.\d{1,2})?\b"))
            {
                if (!codes.Contains(m.Value)) codes.Add(m.Value);
            }
            return String.Join(";", codes);
        }

        private static long? Dob(KskContext k)
        {
            if (k.Patient != null && k.Patient.DOB > 0) return k.Patient.DOB;
            return k.C.Treatment.TDL_PATIENT_DOB > 0 ? (long?)k.C.Treatment.TDL_PATIENT_DOB : null;
        }

        /// <summary>Tuoi tron nam tai thoi diem (ca hai dang yyyyMMddHHmmss).</summary>
        private static int? AgeYears(long? dob, long at)
        {
            DateTime d;
            DateTime a;
            if (!dob.HasValue || !TryTime(dob.Value, out d) || !TryTime(at, out a)) return null;
            int age = a.Year - d.Year;
            if (a.Month < d.Month || (a.Month == d.Month && a.Day < d.Day)) age--;
            return age < 0 ? 0 : age;
        }

        private static bool TryTime(long t, out DateTime dt)
        {
            return DateTime.TryParseExact(t.ToString(CultureInfo.InvariantCulture), "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt);
        }

        /// <summary>Ban ghi dau tien (chua xoa) theo SERVICE_REQ_ID.</summary>
        private static Dictionary<long, T> FirstBySr<T>(List<T> list, Func<T, long> srId, Func<T, short?> isDelete) where T : class
        {
            Dictionary<long, T> result = new Dictionary<long, T>();
            if (list == null) return result;
            foreach (T o in list)
            {
                if (o == null || isDelete(o) == IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE) continue;
                long id = srId(o);
                if (!result.ContainsKey(id)) result[id] = o;
            }
            return result;
        }

        private static T Val<T>(Dictionary<long, T> dic, long key) where T : class
        {
            T v;
            return dic.TryGetValue(key, out v) ? v : null;
        }

        #endregion
    }
}
