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
using HIS.Desktop.Plugins.ExportXmlQD130.ADO;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace HIS.Desktop.Plugins.ExportXmlQD130.Base
{
    /// <summary>
    /// Viec TN-217: 4 bang don thuoc (YT_donthuoc_chung, YT_donthuoc_n, YT_donthuoc_h, YT_donthuoc_ngoaitru).
    /// Quy tac theo TN217-phan-tich-kho-DL-Lao-Cai-v2.1\00-KET-LUAN-CHOT.txt (muc 3.4, 5) va kiem-lai\03_anh_xa_donthuoc.csv.
    /// 1 y lenh don (DONK/DONTT/DONDT) tach thanh toi da 3 don theo nhom thuoc giong HIS.ERXConnect:
    /// gay nghien (-n), huong than (-h), con lai (-c). Moi don 1 ban ghi bang chung/n/h;
    /// ho so kham/ngoai tru them moi dong thuoc 1 ban ghi bang ngoaitru.
    /// </summary>
    public static class KdlLaoCaiPrescriptionBuilder
    {
        private const string DT_CHUNG = "YT_donthuoc_chung";
        private const string DT_N = "YT_donthuoc_n";
        private const string DT_H = "YT_donthuoc_h";
        private const string DT_NGOAITRU = "YT_donthuoc_ngoaitru";

        // Hau to loai don - giong HIS.ERXConnect\Base\Constants.cs (Loai_co_ban/Loai_huong_than/Loai_gay_nghien), giu chu thuong
        private const string LOAI_C = "c";
        private const string LOAI_H = "h";
        private const string LOAI_N = "n";

        private const string FORMAT_DATE = "dd/MM/yyyy";
        private const string FORMAT_DOB = "yyyyMMdd";
        private const string FORMAT_DATETIME = "yyyy-MM-ddTHH:mm:ss";

        /// <summary>1 dong thuoc cua y lenh: trong kho (HIS_EXP_MEST_MEDICINE) hoac ngoai kho (HIS_SERVICE_REQ_METY).</summary>
        private class PresLine
        {
            public HIS_EXP_MEST_MEDICINE Emm;
            public HIS_SERVICE_REQ_METY Mety;
            public HIS_MEDICINE_TYPE Type;
            public bool InStock { get { return this.Emm != null; } }
            public long? NumOrder { get { return this.InStock ? this.Emm.NUM_ORDER : this.Mety.NUM_ORDER; } }
            public long Id { get { return this.InStock ? this.Emm.ID : this.Mety.ID; } }
            public decimal Amount { get { return this.InStock ? this.Emm.AMOUNT : this.Mety.AMOUNT; } }
            public string Tutorial { get { return this.InStock ? this.Emm.TUTORIAL : this.Mety.TUTORIAL; } }
            public long? DayCount { get { return this.InStock ? this.Emm.DAY_COUNT : this.Mety.DAY_COUNT; } }
            public long? UseTimeTo { get { return this.InStock ? this.Emm.USE_TIME_TO : this.Mety.USE_TIME_TO; } }
        }

        /// <summary>1 don (theo hau to c/h/n) cua 1 y lenh.</summary>
        private class PresPart
        {
            public HIS_SERVICE_REQ ServiceReq;
            public string Loai;
            public string MaDonThuoc;
            public List<PresLine> Lines = new List<PresLine>();
        }

        /// <summary>Du lieu nap 1 lan cho ca ho so.</summary>
        private class PresData
        {
            public Dictionary<long, List<HIS_EXP_MEST_MEDICINE>> EmmBySr = new Dictionary<long, List<HIS_EXP_MEST_MEDICINE>>();
            public Dictionary<long, List<HIS_SERVICE_REQ_METY>> MetyBySr = new Dictionary<long, List<HIS_SERVICE_REQ_METY>>();
            public Dictionary<long, HIS_SERE_SERV> SereServByEmm = new Dictionary<long, HIS_SERE_SERV>();
            public Dictionary<long, HIS_EXP_MEST> ExpMestById = new Dictionary<long, HIS_EXP_MEST>();
            public Dictionary<long, List<HIS_EXP_MEST>> SaleBySr = new Dictionary<long, List<HIS_EXP_MEST>>();
            public List<HIS_DHST> Dhsts = new List<HIS_DHST>();
            public Dictionary<long, HIS_MEDICINE_TYPE> Types = new Dictionary<long, HIS_MEDICINE_TYPE>();
            public Dictionary<string, HIS_EMPLOYEE> Employees = new Dictionary<string, HIS_EMPLOYEE>();
            public Dictionary<long, HIS_DEPARTMENT> Departments = new Dictionary<long, HIS_DEPARTMENT>();
            public Dictionary<long, HIS_SERVICE_UNIT> Units = new Dictionary<long, HIS_SERVICE_UNIT>();
            public Dictionary<long, HIS_MEDICINE_USE_FORM> UseForms = new Dictionary<long, HIS_MEDICINE_USE_FORM>();
        }

        /// <summary>Dung ban ghi cua 1 ho so. Ho so khong co du lieu loai nao thi khong tra bang do.</summary>
        public static List<KdlLaoCaiTable> Build(KdlLaoCaiBuildContext c)
        {
            List<KdlLaoCaiTable> tables = new List<KdlLaoCaiTable>();
            try
            {
                if (c == null || c.Treatment == null) return tables;

                List<HIS_SERVICE_REQ> serviceReqs = LoadServiceReqs(c.Treatment.ID);
                if (serviceReqs.Count == 0) return tables;

                bool isOutPatient = IsOutPatient(c.Treatment);
                PresData d = LoadData(c, serviceReqs, isOutPatient);

                foreach (HIS_SERVICE_REQ sr in serviceReqs.OrderBy(o => o.INTRUCTION_TIME).ThenBy(o => o.ID))
                {
                    List<PresPart> parts = SplitParts(c, sr, d);
                    foreach (PresPart part in parts)
                    {
                        string dataType = part.Loai == LOAI_N ? DT_N : (part.Loai == LOAI_H ? DT_H : DT_CHUNG);
                        KdlLaoCaiApi.Add(tables, dataType, BuildPrescription(c, part, d));

                        if (isOutPatient)
                        {
                            foreach (KdlLaoCaiRecord rec in BuildOutPatientLines(c, part, d))
                            {
                                KdlLaoCaiApi.Add(tables, DT_NGOAITRU, rec);
                            }
                        }
                    }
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

        /// <summary>Y lenh don cua ho so: DONK/DONTT/DONDT (giong loc cua man lien thong don thuoc
        /// frmInterconnectionPrescription.cs:265-270); bo y lenh xoa, khong thuc hien, don tam.</summary>
        private static List<HIS_SERVICE_REQ> LoadServiceReqs(long treatmentId)
        {
            List<HIS_SERVICE_REQ> result = new List<HIS_SERVICE_REQ>();
            try
            {
                HisServiceReqFilter filter = new HisServiceReqFilter();
                filter.TREATMENT_ID = treatmentId;
                filter.SERVICE_REQ_TYPE_IDs = new List<long>
                {
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONK,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT
                };
                result = KdlLaoCaiApi.Get<HIS_SERVICE_REQ>("api/HisServiceReq/Get", filter)
                    .Where(o => o.IS_DELETE != 1 && o.IS_NO_EXECUTE != 1 && o.IS_TEMPORARY_PRES != 1)
                    .ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        private static PresData LoadData(KdlLaoCaiBuildContext c, List<HIS_SERVICE_REQ> serviceReqs, bool isOutPatient)
        {
            PresData d = new PresData();
            try
            {
                List<long> srIds = serviceReqs.Select(o => o.ID).Distinct().ToList();

                // Dong thuoc trong kho
                List<HIS_EXP_MEST_MEDICINE> emms = KdlLaoCaiApi.GetByIds<HIS_EXP_MEST_MEDICINE>("api/HisExpMestMedicine/Get", srIds,
                    ids => { HisExpMestMedicineFilter f = new HisExpMestMedicineFilter(); f.TDL_SERVICE_REQ_IDs = ids; return f; });
                foreach (HIS_EXP_MEST_MEDICINE emm in emms)
                {
                    if (emm.IS_DELETE == 1 || !emm.TDL_SERVICE_REQ_ID.HasValue) continue;
                    if (!d.EmmBySr.ContainsKey(emm.TDL_SERVICE_REQ_ID.Value)) d.EmmBySr[emm.TDL_SERVICE_REQ_ID.Value] = new List<HIS_EXP_MEST_MEDICINE>();
                    d.EmmBySr[emm.TDL_SERVICE_REQ_ID.Value].Add(emm);
                }

                // Dong thuoc ngoai kho
                List<HIS_SERVICE_REQ_METY> metys = KdlLaoCaiApi.GetByIds<HIS_SERVICE_REQ_METY>("api/HisServiceReqMety/Get", srIds,
                    ids => { HisServiceReqMetyFilter f = new HisServiceReqMetyFilter(); f.SERVICE_REQ_IDs = ids; return f; });
                foreach (HIS_SERVICE_REQ_METY mety in metys)
                {
                    if (mety.IS_DELETE == 1) continue;
                    if (!d.MetyBySr.ContainsKey(mety.SERVICE_REQ_ID)) d.MetyBySr[mety.SERVICE_REQ_ID] = new List<HIS_SERVICE_REQ_METY>();
                    d.MetyBySr[mety.SERVICE_REQ_ID].Add(mety);
                }

                // Phieu ban theo don (HIS_EXP_MEST.PRESCRIPTION_ID = y lenh) - lay CCCD nguoi nhan, ngay cap thuoc ngoai kho
                List<HIS_EXP_MEST> sales = KdlLaoCaiApi.GetByIds<HIS_EXP_MEST>("api/HisExpMest/Get", srIds,
                    ids => { HisExpMestFilter f = new HisExpMestFilter(); f.PRESCRIPTION_IDs = ids; return f; });
                foreach (HIS_EXP_MEST sale in sales)
                {
                    if (sale.IS_DELETE == 1 || !sale.PRESCRIPTION_ID.HasValue) continue;
                    if (sale.EXP_MEST_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BAN) continue;
                    if (!d.SaleBySr.ContainsKey(sale.PRESCRIPTION_ID.Value)) d.SaleBySr[sale.PRESCRIPTION_ID.Value] = new List<HIS_EXP_MEST>();
                    d.SaleBySr[sale.PRESCRIPTION_ID.Value].Add(sale);
                }

                if (isOutPatient)
                {
                    // Tien theo dong xuat: HIS_SERE_SERV.EXP_MEST_MEDICINE_ID
                    List<HIS_SERE_SERV> sereServs = KdlLaoCaiApi.GetByIds<HIS_SERE_SERV>("api/HisSereServ/Get", srIds,
                        ids => { HisSereServFilter f = new HisSereServFilter(); f.SERVICE_REQ_IDs = ids; return f; });
                    foreach (HIS_SERE_SERV ss in sereServs)
                    {
                        if (ss.IS_DELETE == 1 || ss.IS_NO_EXECUTE == 1 || !ss.EXP_MEST_MEDICINE_ID.HasValue) continue;
                        if (!d.SereServByEmm.ContainsKey(ss.EXP_MEST_MEDICINE_ID.Value)) d.SereServByEmm[ss.EXP_MEST_MEDICINE_ID.Value] = ss;
                    }

                    // Phieu xuat cua dong thuoc trong kho - ngay cap thuoc
                    List<HIS_EXP_MEST> expMests = KdlLaoCaiApi.GetByIds<HIS_EXP_MEST>("api/HisExpMest/Get", srIds,
                        ids => { HisExpMestFilter f = new HisExpMestFilter(); f.SERVICE_REQ_IDs = ids; return f; });
                    foreach (HIS_EXP_MEST em in expMests)
                    {
                        if (em.IS_DELETE == 1) continue;
                        d.ExpMestById[em.ID] = em;
                    }
                }

                // Can nang
                HisDhstFilter dhstFilter = new HisDhstFilter();
                dhstFilter.TREATMENT_ID = c.Treatment.ID;
                d.Dhsts = KdlLaoCaiApi.Get<HIS_DHST>("api/HisDhst/Get", dhstFilter);

                // Danh muc cache
                foreach (HIS_MEDICINE_TYPE t in BackendDataWorker.Get<HIS_MEDICINE_TYPE>() ?? new List<HIS_MEDICINE_TYPE>())
                {
                    d.Types[t.ID] = t;
                }
                foreach (HIS_EMPLOYEE e in BackendDataWorker.Get<HIS_EMPLOYEE>() ?? new List<HIS_EMPLOYEE>())
                {
                    if (!string.IsNullOrWhiteSpace(e.LOGINNAME) && !d.Employees.ContainsKey(e.LOGINNAME)) d.Employees[e.LOGINNAME] = e;
                }
                foreach (HIS_SERVICE_UNIT u in BackendDataWorker.Get<HIS_SERVICE_UNIT>() ?? new List<HIS_SERVICE_UNIT>())
                {
                    d.Units[u.ID] = u;
                }
                if (isOutPatient)
                {
                    foreach (HIS_DEPARTMENT dep in BackendDataWorker.Get<HIS_DEPARTMENT>() ?? new List<HIS_DEPARTMENT>())
                    {
                        d.Departments[dep.ID] = dep;
                    }
                    foreach (HIS_MEDICINE_USE_FORM uf in BackendDataWorker.Get<HIS_MEDICINE_USE_FORM>() ?? new List<HIS_MEDICINE_USE_FORM>())
                    {
                        d.UseForms[uf.ID] = uf;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return d;
        }

        #endregion

        #region Tach don theo nhom thuoc

        /// <summary>
        /// Tach y lenh thanh don c/h/n theo HIS_MEDICINE_TYPE.MEDICINE_GROUP_ID (ID__GN -> n, ID__HT -> h, con lai -> c),
        /// bo thuc pham chuc nang - giong HIS.ERXConnect\ERXConnectProcessor.cs:57-147. Don chi tao khi co dong thuoc.
        /// Thuoc ngoai kho khong chon loai thuoc (MEDICINE_TYPE_ID rong) vao don c (03_anh_xa_donthuoc.csv: gom ca ngoai kho).
        /// </summary>
        private static List<PresPart> SplitParts(KdlLaoCaiBuildContext c, HIS_SERVICE_REQ sr, PresData d)
        {
            List<PresPart> result = new List<PresPart>();
            try
            {
                List<PresLine> lines = new List<PresLine>();
                List<HIS_EXP_MEST_MEDICINE> emms;
                if (d.EmmBySr.TryGetValue(sr.ID, out emms))
                {
                    foreach (HIS_EXP_MEST_MEDICINE emm in emms)
                    {
                        PresLine line = new PresLine();
                        line.Emm = emm;
                        line.Type = FindType(d, emm.TDL_MEDICINE_TYPE_ID);
                        lines.Add(line);
                    }
                }
                List<HIS_SERVICE_REQ_METY> metys;
                if (d.MetyBySr.TryGetValue(sr.ID, out metys))
                {
                    foreach (HIS_SERVICE_REQ_METY mety in metys)
                    {
                        PresLine line = new PresLine();
                        line.Mety = mety;
                        line.Type = FindType(d, mety.MEDICINE_TYPE_ID);
                        lines.Add(line);
                    }
                }

                // Sap theo NUM_ORDER (rong xep sau), trong kho truoc ngoai kho, roi ID
                lines = lines
                    .Where(o => o.Type == null || o.Type.IS_FUNCTIONAL_FOOD != 1)
                    .OrderBy(o => o.NumOrder.HasValue ? 0 : 1).ThenBy(o => o.NumOrder ?? 0)
                    .ThenBy(o => o.InStock ? 0 : 1).ThenBy(o => o.Id)
                    .ToList();

                // Thu tu don giong ERX: h, n, c
                foreach (string loai in new string[] { LOAI_H, LOAI_N, LOAI_C })
                {
                    List<PresLine> partLines = lines.Where(o => GetLoai(o.Type) == loai).ToList();
                    if (partLines.Count == 0) continue;
                    PresPart part = new PresPart();
                    part.ServiceReq = sr;
                    part.Loai = loai;
                    part.MaDonThuoc = MaDonThuoc(c, sr, loai);
                    part.Lines = partLines;
                    result.Add(part);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        private static string GetLoai(HIS_MEDICINE_TYPE type)
        {
            try
            {
                if (type != null && type.MEDICINE_GROUP_ID.HasValue)
                {
                    if (type.MEDICINE_GROUP_ID.Value == IMSys.DbConfig.HIS_RS.HIS_MEDICINE_GROUP.ID__GN) return LOAI_N;
                    if (type.MEDICINE_GROUP_ID.Value == IMSys.DbConfig.HIS_RS.HIS_MEDICINE_GROUP.ID__HT) return LOAI_H;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return LOAI_C;
        }

        private static HIS_MEDICINE_TYPE FindType(PresData d, long? medicineTypeId)
        {
            try
            {
                HIS_MEDICINE_TYPE t;
                if (medicineTypeId.HasValue && d.Types.TryGetValue(medicineTypeId.Value, out t)) return t;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return null;
        }

        /// <summary>
        /// Ma don thuoc = HEIN_MEDI_ORG_CODE chi nhanh + ERXCode.Encode(SERVICE_REQ_CODE) + "-" + loai.
        /// Chep dung quy tac HIS.ERXConnect\ERXConnectProcessor.cs:318,351,387 (MediOrgCode = branch.HEIN_MEDI_ORG_CODE,
        /// frmInterconnectionPrescription.cs:844). Plugin khong tham chieu HIS.ERXConnect nen chep ham Encode (EncodeErx).
        /// </summary>
        private static string MaDonThuoc(KdlLaoCaiBuildContext c, HIS_SERVICE_REQ sr, string loai)
        {
            try
            {
                string mediOrgCode = c.Branch != null ? (c.Branch.HEIN_MEDI_ORG_CODE ?? "") : c.MaCoSo;
                return mediOrgCode + EncodeErx(Inventec.Common.TypeConvert.Parse.ToInt64(sr.SERVICE_REQ_CODE)) + "-" + loai;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "";
            }
        }

        /// <summary>Chep nguyen HIS.ERXConnect\ERXCode.cs Encode: doi he 36 (0-9, A-Z), dem "0" ben trai du 7 ky tu.</summary>
        private static string EncodeErx(long id)
        {
            string result = "";
            try
            {
                long tmp;
                long dn = 0;
                string rs = "";

                for (long l = id; l > 0; l = l / 36)
                {
                    tmp = l % 36;
                    if (tmp < 10)
                        tmp = tmp + 48;
                    else
                        tmp = tmp + 55;
                    dn = dn * 100 + tmp;
                }

                for (long m = dn; m > 0; m = m / 100)
                {
                    long s = m % 100;
                    rs += (char)s;
                }

                if (rs.Length < 7)
                {
                    int cnt = rs.Length;
                    while (7 - cnt > 0)
                    {
                        cnt++;
                        result += "0";
                    }
                }

                result += rs;
            }
            catch (Exception ex)
            {
                result = "0000000";
                LogSystem.Error(ex);
            }
            return result;
        }

        #endregion

        #region YT_donthuoc_chung / _n / _h

        private static KdlLaoCaiRecord BuildPrescription(KdlLaoCaiBuildContext c, PresPart part, PresData d)
        {
            try
            {
                HIS_SERVICE_REQ sr = part.ServiceReq;
                V_HIS_TREATMENT_12 t = c.Treatment;
                HIS_BRANCH b = c.Branch;

                KdlLaoCaiRecord rec = KdlLaoCaiApi.Rec(c.Id(part.MaDonThuoc),
                    "MA_DON_THUOC", part.MaDonThuoc,
                    "TEN_DON_VI", b != null ? b.BRANCH_NAME : "",
                    "DIA_CHI", b != null ? b.ADDRESS : "",
                    "DIEN_THOAI", b != null ? b.PHONE : "",
                    "HO_TEN", sr.TDL_PATIENT_NAME,
                    "SO_CCCD", Cccd(sr.TDL_PATIENT_CCCD_NUMBER, sr.TDL_PATIENT_PASSPORT_NUMBER),
                    "NGAY_SINH", Dob(sr.TDL_PATIENT_DOB, sr.TDL_PATIENT_IS_HAS_NOT_DAY_DOB),
                    "CAN_NANG", Weight(sr, d),
                    "GIOI_TINH", GenderMF(sr.TDL_PATIENT_GENDER_ID),
                    "MA_THE_BHYT", sr.TDL_HEIN_CARD_NUMBER,
                    "NOI_CU_TRU", sr.TDL_PATIENT_ADDRESS,
                    "CHAN_DOAN", ChanDoan(sr),
                    "THUOC_DIEU_TRI", ThuocDieuTri(part, d),
                    "LOI_DAN", LoiDan(sr, t),
                    "NGAY_KE_DON", KdlLaoCaiApi.Time(sr.INTRUCTION_TIME, FORMAT_DATE),
                    "BAC_SY_KE_DON", sr.REQUEST_USERNAME,
                    "SDT_LIEN_HE", SdtLienHe(sr, t),
                    "HO_TEN_NGUOI_DUA_TRE", IsUnder72Months(sr.TDL_PATIENT_DOB, sr.INTRUCTION_TIME) ? t.TDL_PATIENT_RELATIVE_NAME : "");

                if (part.Loai == LOAI_N)
                {
                    rec.Values["DOT_DIEU_TRI"] = KdlLaoCaiApi.Num(sr.PRESCRIPTION_PHASE_NUM ?? 1);
                    rec.Values["NGAY_BAT_DAU_DOT"] = KdlLaoCaiApi.Time(sr.USE_TIME ?? sr.INTRUCTION_TIME, FORMAT_DATE);
                    rec.Values["NGAY_KET_THUC_DOT"] = KdlLaoCaiApi.Time(NgayKetThucDot(part), FORMAT_DATE);
                }
                if (part.Loai == LOAI_N || part.Loai == LOAI_H)
                {
                    rec.Values["SO_CCCD_NGUOI_NHAN"] = CccdNguoiNhan(sr, d);
                }
                return rec;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>Uu tien CCCD; rong thi so ho chieu.</summary>
        private static string Cccd(string cccd, string passport)
        {
            return !string.IsNullOrWhiteSpace(cccd) ? cccd.Trim() : (passport ?? "").Trim();
        }

        /// <summary>
        /// Ngay sinh yyyyMMdd (8 ky tu theo QD 3176, giong mau Postman 19850312).
        /// Chi co nam sinh: yyyy0000 (cach ghi cua Xml1Processor.cs:49, cat 8 ky tu).
        /// </summary>
        private static string Dob(long dob, short? isHasNotDayDob)
        {
            try
            {
                string s = dob > 0 ? dob.ToString(CultureInfo.InvariantCulture) : "";
                if (s.Length < 8) return "";
                if (isHasNotDayDob == 1) return s.Substring(0, 4) + "0000";
                return KdlLaoCaiApi.Time(dob, FORMAT_DOB);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "";
            }
        }

        /// <summary>Can nang: HIS_DHST theo HIS_SERVICE_REQ.DHST_ID; khong co thi ban ghi moi nhat (EXECUTE_TIME) co can nang cua ho so; thieu gui rong.</summary>
        private static string Weight(HIS_SERVICE_REQ sr, PresData d)
        {
            try
            {
                HIS_DHST dhst = null;
                if (sr.DHST_ID.HasValue)
                {
                    dhst = d.Dhsts.FirstOrDefault(o => o.ID == sr.DHST_ID.Value && o.WEIGHT.HasValue);
                }
                if (dhst == null)
                {
                    dhst = d.Dhsts.Where(o => o.WEIGHT.HasValue).OrderByDescending(o => o.EXECUTE_TIME ?? 0).ThenByDescending(o => o.ID).FirstOrDefault();
                }
                return dhst != null ? KdlLaoCaiApi.Num(dhst.WEIGHT) : "";
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "";
            }
        }

        /// <summary>Gioi tinh dac ta don thuoc: M = Nam, F = Nu; chua xac dinh khong co ma -> rong.</summary>
        private static string GenderMF(long? genderId)
        {
            try
            {
                string g = KdlLaoCaiApi.Gender(genderId);
                if (g == "1") return "M";
                if (g == "2") return "F";
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return "";
        }

        /// <summary>Chan doan y lenh: "ICD_CODE - ICD_NAME"; kem theo "ICD_SUB_CODE - ICD_TEXT" (bo ";" thua), noi "; ".</summary>
        private static string ChanDoan(HIS_SERVICE_REQ sr)
        {
            try
            {
                List<string> parts = new List<string>();
                string main = JoinNonEmpty(" - ", sr.ICD_CODE, sr.ICD_NAME);
                if (!string.IsNullOrEmpty(main)) parts.Add(main);
                string sub = JoinNonEmpty(" - ", CleanIcdList(sr.ICD_SUB_CODE, ";"), CleanIcdList(sr.ICD_TEXT, "; "));
                if (!string.IsNullOrEmpty(sub)) parts.Add(sub);
                return string.Join("; ", parts);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "";
            }
        }

        /// <summary>
        /// Chuoi thuoc dieu tri: moi thuoc "Ten Ham_luong x So_luong Don_vi, Cach_dung (n ngay)", noi "; ".
        /// Dong trong kho cung loai thuoc + cung cach dung (tach lo khi xuat) gop 1 dong, cong so luong.
        /// </summary>
        private static string ThuocDieuTri(PresPart part, PresData d)
        {
            try
            {
                List<string> keys = new List<string>();
                Dictionary<string, List<PresLine>> groups = new Dictionary<string, List<PresLine>>();
                foreach (PresLine line in part.Lines)
                {
                    string key = line.InStock
                        ? "T" + (line.Emm.TDL_MEDICINE_TYPE_ID ?? 0) + "|" + (line.Tutorial ?? "")
                        : "N" + line.Mety.ID;
                    if (!groups.ContainsKey(key))
                    {
                        groups[key] = new List<PresLine>();
                        keys.Add(key);
                    }
                    groups[key].Add(line);
                }

                List<string> items = new List<string>();
                foreach (string key in keys)
                {
                    List<PresLine> g = groups[key];
                    PresLine first = g[0];
                    string s = JoinNonEmpty(" ", MedicineName(first), first.Type != null ? first.Type.CONCENTRA : "");
                    s += " x " + JoinNonEmpty(" ", KdlLaoCaiApi.Num(g.Sum(o => o.Amount)), UnitName(first, d));
                    if (!string.IsNullOrWhiteSpace(first.Tutorial)) s += ", " + first.Tutorial.Trim();
                    if (first.DayCount.HasValue && first.DayCount.Value > 0) s += " (" + first.DayCount.Value + " ngày)";
                    items.Add(s);
                }
                return string.Join("; ", items);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "";
            }
        }

        /// <summary>
        /// Loi dan: HIS_SERVICE_REQ.ADVISE (man ke don); rong thi HIS_TREATMENT.ADVISE (ket thuc dieu tri) - cung uu tien DAN_DO;
        /// co lich tai kham (HIS_TREATMENT.APPOINTMENT_TIME) thi noi them.
        /// </summary>
        private static string LoiDan(HIS_SERVICE_REQ sr, V_HIS_TREATMENT_12 t)
        {
            try
            {
                string advise = DanDo(sr, t);
                string hen = t != null && t.APPOINTMENT_TIME.HasValue ? KdlLaoCaiApi.Time(t.APPOINTMENT_TIME, FORMAT_DATE) : "";
                if (!string.IsNullOrEmpty(hen)) hen = "Hẹn tái khám: " + hen;
                return JoinNonEmpty("; ", advise, hen);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "";
            }
        }

        /// <summary>Loi dan y lenh ke don; rong thi loi dan ket thuc dieu tri.</summary>
        private static string DanDo(HIS_SERVICE_REQ sr, V_HIS_TREATMENT_12 t)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(sr.ADVISE)) return sr.ADVISE.Trim();
                return t != null ? (t.ADVISE ?? "").Trim() : "";
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "";
            }
        }

        /// <summary>Uu tien SDT nguoi benh (mobile, phone tren y lenh); khong co thi SDT nguoi nha (mobile, phone tren ho so).</summary>
        private static string SdtLienHe(HIS_SERVICE_REQ sr, V_HIS_TREATMENT_12 t)
        {
            try
            {
                foreach (string s in new string[] { sr.TDL_PATIENT_MOBILE, sr.TDL_PATIENT_PHONE,
                    t != null ? t.TDL_PATIENT_RELATIVE_MOBILE : null, t != null ? t.TDL_PATIENT_RELATIVE_PHONE : null })
                {
                    if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return "";
        }

        /// <summary>Tuoi nguoi benh (tu TDL_PATIENT_DOB den INTRUCTION_TIME) duoi 72 thang.</summary>
        private static bool IsUnder72Months(long dob, long instructionTime)
        {
            try
            {
                DateTime? from = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(dob);
                DateTime? to = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(instructionTime);
                if (!from.HasValue || !to.HasValue) return false;
                int months = (to.Value.Year - from.Value.Year) * 12 + (to.Value.Month - from.Value.Month);
                if (to.Value.Day < from.Value.Day) months--;
                return months < 72;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>Max USE_TIME_TO cac dong thuoc gay nghien cua don; khong co thi HIS_SERVICE_REQ.USE_TIME_TO.</summary>
        private static long? NgayKetThucDot(PresPart part)
        {
            try
            {
                List<long> tos = part.Lines.Where(o => o.UseTimeTo.HasValue && o.UseTimeTo.Value > 0).Select(o => o.UseTimeTo.Value).ToList();
                if (tos.Count > 0) return tos.Max();
                return part.ServiceReq.USE_TIME_TO;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// CCCD nguoi nhan (00-KET-LUAN muc 5): don ban tai nha thuoc BV -> HIS_EXP_MEST.TDL_PATIENT_CCCD_NUMBER (hoac ho chieu)
        /// cua phieu ban (PRESCRIPTION_ID = y lenh, loai BAN); khong co phieu ban -> CCCD (hoac ho chieu) nguoi benh.
        /// </summary>
        private static string CccdNguoiNhan(HIS_SERVICE_REQ sr, PresData d)
        {
            try
            {
                List<HIS_EXP_MEST> sales;
                if (d.SaleBySr.TryGetValue(sr.ID, out sales))
                {
                    foreach (HIS_EXP_MEST sale in sales.OrderByDescending(o => o.ID))
                    {
                        string s = Cccd(sale.TDL_PATIENT_CCCD_NUMBER, sale.TDL_PATIENT_PASSPORT_NUMBER);
                        if (!string.IsNullOrEmpty(s)) return s;
                    }
                }
                return Cccd(sr.TDL_PATIENT_CCCD_NUMBER, sr.TDL_PATIENT_PASSPORT_NUMBER);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "";
            }
        }

        #endregion

        #region YT_donthuoc_ngoaitru

        /// <summary>Ho so kham / dieu tri ngoai tru (ca ngoai tru man tinh).</summary>
        private static bool IsOutPatient(V_HIS_TREATMENT_12 t)
        {
            try
            {
                if (t == null || !t.TDL_TREATMENT_TYPE_ID.HasValue) return false;
                long type = t.TDL_TREATMENT_TYPE_ID.Value;
                return type == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM
                    || type == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU
                    || type == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU_MANTINH;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Moi dong thuoc cua don (trong kho: moi dong HIS_EXP_MEST_MEDICINE; ngoai kho: moi dong HIS_SERVICE_REQ_METY) 1 ban ghi.
        /// SO_DON_THUOC = MA_DON_THUOC (mau Postman); STT danh lai 1..n trong don; IdBanGhi = MaCoSo_SO_DON_THUOC_STT.
        /// </summary>
        private static List<KdlLaoCaiRecord> BuildOutPatientLines(KdlLaoCaiBuildContext c, PresPart part, PresData d)
        {
            List<KdlLaoCaiRecord> result = new List<KdlLaoCaiRecord>();
            try
            {
                HIS_SERVICE_REQ sr = part.ServiceReq;
                V_HIS_TREATMENT_12 t = c.Treatment;

                HIS_EMPLOYEE emp = null;
                if (!string.IsNullOrWhiteSpace(sr.REQUEST_LOGINNAME)) d.Employees.TryGetValue(sr.REQUEST_LOGINNAME, out emp);
                string diploma = emp != null ? (emp.DIPLOMA ?? "").Trim() : "";

                HIS_DEPARTMENT dep = null;
                d.Departments.TryGetValue(sr.REQUEST_DEPARTMENT_ID, out dep);

                string chanDoan = JoinNonEmpty("; ", sr.ICD_NAME, CleanIcdList(sr.ICD_TEXT, "; "));
                string maBenh = JoinNonEmpty(";", sr.ICD_CODE, CleanIcdList(sr.ICD_SUB_CODE, ";"));
                if (maBenh.Length > 100) maBenh = maBenh.Substring(0, 100);

                int stt = 0;
                foreach (PresLine line in part.Lines)
                {
                    stt++;
                    HIS_MEDICINE_TYPE type = line.Type;
                    HIS_SERE_SERV ss = null;
                    if (line.InStock) d.SereServByEmm.TryGetValue(line.Emm.ID, out ss);

                    KdlLaoCaiRecord rec = KdlLaoCaiApi.Rec(c.Id(part.MaDonThuoc, stt),
                        "MA_LK", t.TREATMENT_CODE,
                        "STT", stt.ToString(CultureInfo.InvariantCulture),
                        "SO_DON_THUOC", part.MaDonThuoc,
                        "MA_THUOC", MaThuoc(type),
                        "TEN_THUOC", MedicineName(line),
                        "TEN_HOAT_CHAT", type != null ? type.ACTIVE_INGR_BHYT_NAME : "",
                        "HAM_LUONG", type != null ? type.CONCENTRA : "",
                        "DANG_BAO_CHE", type != null ? type.DOSAGE_FORM : "",
                        "DON_VI_TINH", UnitName(line, d),
                        "DUONG_DUNG", UseFormName(line, d),
                        "LIEU_DUNG", LieuDung(line),
                        "CACH_DUNG", line.Tutorial,
                        "SO_LUONG", KdlLaoCaiApi.Num(line.Amount),
                        "SO_NGAY_DUNG", KdlLaoCaiApi.Num(line.DayCount),
                        "NGAY_KE_DON", KdlLaoCaiApi.Time(sr.INTRUCTION_TIME, FORMAT_DATETIME),
                        "MA_BAC_SI", !string.IsNullOrEmpty(diploma) ? diploma : sr.REQUEST_LOGINNAME,
                        "HO_TEN_BAC_SI", sr.REQUEST_USERNAME,
                        "SO_CCHN_BAC_SI", diploma,
                        "MA_KHOA", dep != null ? dep.BHYT_CODE : "",
                        "CHAN_DOAN_KE_DON", chanDoan,
                        "MA_BENH", maBenh,
                        "DAN_DO", DanDo(sr, t),
                        "NGAY_CAP_THUOC", KdlLaoCaiApi.Time(NgayCapThuoc(line, sr, d), FORMAT_DATETIME),
                        "MA_NHA_THUOC", c.Facility != null ? c.Facility.GetExtra("MA_NHA_THUOC") : "",
                        "SO_DANG_KY", SoDangKy(type, ss),
                        "GHI_CHU", line.InStock && !string.IsNullOrWhiteSpace(line.Emm.DESCRIPTION) ? line.Emm.DESCRIPTION : sr.DESCRIPTION);

                    SetMoney(rec, line, ss);
                    result.Add(rec);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Tien: trong kho theo HIS_SERE_SERV cua dong xuat; ngoai kho DON_GIA = HIS_SERVICE_REQ_METY.PRICE,
        /// THANH_TIEN = AMOUNT x PRICE (neu co gia), TYLE_TT_BH = 0, QUY_BHYT_TT = 0, NGUOI_BENH_TT rong (khong thanh toan qua BV).
        /// </summary>
        private static void SetMoney(KdlLaoCaiRecord rec, PresLine line, HIS_SERE_SERV ss)
        {
            try
            {
                if (line.InStock)
                {
                    if (ss == null) return;
                    rec.Values["DON_GIA"] = KdlLaoCaiApi.Num(ss.VIR_PRICE);
                    rec.Values["THANH_TIEN"] = KdlLaoCaiApi.Num(ss.VIR_TOTAL_PRICE);
                    rec.Values["TYLE_TT_BH"] = KdlLaoCaiApi.Num(TyLeTtBh(ss));
                    rec.Values["QUY_BHYT_TT"] = KdlLaoCaiApi.Num(ss.VIR_TOTAL_HEIN_PRICE);
                    rec.Values["NGUOI_BENH_TT"] = KdlLaoCaiApi.Num(ss.VIR_TOTAL_PATIENT_PRICE);
                }
                else
                {
                    rec.Values["DON_GIA"] = KdlLaoCaiApi.Num(line.Mety.PRICE);
                    rec.Values["THANH_TIEN"] = line.Mety.PRICE.HasValue ? KdlLaoCaiApi.Num(line.Mety.AMOUNT * line.Mety.PRICE.Value) : "";
                    rec.Values["TYLE_TT_BH"] = "0";
                    rec.Values["QUY_BHYT_TT"] = "0";
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Ty le thanh toan BHYT tinh nhu XML130 (Xml2Processor.cs:610-621): chi dong doi tuong BHYT;
        /// HEIN_LIMIT_PRICE / (ORIGINAL_PRICE x (1 + VAT_RATIO)) x 100, khong co tran thi PRICE / ORIGINAL_PRICE x 100, lam tron 0.
        /// </summary>
        private static decimal TyLeTtBh(HIS_SERE_SERV ss)
        {
            try
            {
                if (ss.PATIENT_TYPE_ID != HisConfigCFG.PATIENT_TYPE_ID__BHYT || ss.ORIGINAL_PRICE <= 0) return 0;
                if (ss.HEIN_LIMIT_PRICE.HasValue)
                {
                    return Math.Round((ss.HEIN_LIMIT_PRICE.Value / (ss.ORIGINAL_PRICE * (1 + ss.VAT_RATIO))) * 100, 0);
                }
                return Math.Round((ss.PRICE / ss.ORIGINAL_PRICE) * 100, 0);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return 0;
            }
        }

        /// <summary>Ma thuoc theo XML130: ma hoat chat BHYT; loai thuoc chua khai thi ma loai thuoc noi bo. Thuoc ngoai kho khong chon loai thuoc -> rong.</summary>
        private static string MaThuoc(HIS_MEDICINE_TYPE type)
        {
            if (type == null) return "";
            return !string.IsNullOrWhiteSpace(type.ACTIVE_INGR_BHYT_CODE) ? type.ACTIVE_INGR_BHYT_CODE : type.MEDICINE_TYPE_CODE;
        }

        /// <summary>Trong kho: HIS_MEDICINE_TYPE.MEDICINE_TYPE_NAME; ngoai kho: HIS_SERVICE_REQ_METY.MEDICINE_TYPE_NAME.</summary>
        private static string MedicineName(PresLine line)
        {
            try
            {
                if (line.InStock) return line.Type != null ? line.Type.MEDICINE_TYPE_NAME : "";
                return !string.IsNullOrWhiteSpace(line.Mety.MEDICINE_TYPE_NAME) ? line.Mety.MEDICINE_TYPE_NAME : (line.Type != null ? line.Type.MEDICINE_TYPE_NAME : "");
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "";
            }
        }

        /// <summary>Trong kho: HIS_MEDICINE_TYPE.TDL_SERVICE_UNIT_ID -> HIS_SERVICE_UNIT; ngoai kho: UNIT_NAME (rong thi don vi cua loai thuoc, nhu ERX).</summary>
        private static string UnitName(PresLine line, PresData d)
        {
            try
            {
                if (!line.InStock && !string.IsNullOrWhiteSpace(line.Mety.UNIT_NAME)) return line.Mety.UNIT_NAME;
                HIS_SERVICE_UNIT unit;
                if (line.Type != null && d.Units.TryGetValue(line.Type.TDL_SERVICE_UNIT_ID, out unit)) return unit.SERVICE_UNIT_NAME;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return "";
        }

        /// <summary>HIS_MEDICINE_TYPE.MEDICINE_USE_FORM_ID (ngoai kho: HIS_SERVICE_REQ_METY.MEDICINE_USE_FORM_ID) -> ten duong dung.</summary>
        private static string UseFormName(PresLine line, PresData d)
        {
            try
            {
                long? id = !line.InStock && line.Mety.MEDICINE_USE_FORM_ID.HasValue
                    ? line.Mety.MEDICINE_USE_FORM_ID
                    : (line.Type != null ? line.Type.MEDICINE_USE_FORM_ID : null);
                HIS_MEDICINE_USE_FORM uf;
                if (id.HasValue && d.UseForms.TryGetValue(id.Value, out uf)) return uf.MEDICINE_USE_FORM_NAME;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return "";
        }

        /// <summary>
        /// Lieu dung: ghep "Sáng: x, Trưa: x, Chiều: x, Tối: x" (o nao co nhap) + thoi diem dung HTU_TEXT;
        /// khong nhap sang/trua/chieu/toi thi dung loi dan dong thuoc (TUTORIAL).
        /// </summary>
        private static string LieuDung(PresLine line)
        {
            try
            {
                string morning = line.InStock ? line.Emm.MORNING : line.Mety.MORNING;
                string noon = line.InStock ? line.Emm.NOON : line.Mety.NOON;
                string afternoon = line.InStock ? line.Emm.AFTERNOON : line.Mety.AFTERNOON;
                string evening = line.InStock ? line.Emm.EVENING : line.Mety.EVENING;
                string htu = line.InStock ? line.Emm.HTU_TEXT : line.Mety.HTU_TEXT;

                List<string> parts = new List<string>();
                if (!string.IsNullOrWhiteSpace(morning)) parts.Add("Sáng: " + morning.Trim());
                if (!string.IsNullOrWhiteSpace(noon)) parts.Add("Trưa: " + noon.Trim());
                if (!string.IsNullOrWhiteSpace(afternoon)) parts.Add("Chiều: " + afternoon.Trim());
                if (!string.IsNullOrWhiteSpace(evening)) parts.Add("Tối: " + evening.Trim());
                if (parts.Count == 0) return (line.Tutorial ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(htu)) parts.Add(htu.Trim());
                return string.Join(", ", parts);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "";
            }
        }

        /// <summary>
        /// Ngay cap thuoc: trong kho -> FINISH_TIME phieu xuat cua dong (HIS_EXP_MEST_MEDICINE.EXP_MEST_ID), chua co thi EXP_TIME dong;
        /// ngoai kho -> FINISH_TIME phieu ban theo don (PRESCRIPTION_ID). Thuoc mua ngoai: rong.
        /// </summary>
        private static long? NgayCapThuoc(PresLine line, HIS_SERVICE_REQ sr, PresData d)
        {
            try
            {
                if (line.InStock)
                {
                    HIS_EXP_MEST em;
                    if (line.Emm.EXP_MEST_ID.HasValue && d.ExpMestById.TryGetValue(line.Emm.EXP_MEST_ID.Value, out em) && em.FINISH_TIME.HasValue)
                    {
                        return em.FINISH_TIME;
                    }
                    return line.Emm.EXP_TIME;
                }
                List<HIS_EXP_MEST> sales;
                if (d.SaleBySr.TryGetValue(sr.ID, out sales))
                {
                    HIS_EXP_MEST sale = sales.Where(o => o.FINISH_TIME.HasValue).OrderByDescending(o => o.FINISH_TIME).FirstOrDefault();
                    if (sale != null) return sale.FINISH_TIME;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return null;
        }

        /// <summary>Uu tien SDK theo lo da xuat (HIS_SERE_SERV.TDL_MEDICINE_REGISTER_NUMBER); khong co thi HIS_MEDICINE_TYPE.REGISTER_NUMBER.</summary>
        private static string SoDangKy(HIS_MEDICINE_TYPE type, HIS_SERE_SERV ss)
        {
            if (ss != null && !string.IsNullOrWhiteSpace(ss.TDL_MEDICINE_REGISTER_NUMBER)) return ss.TDL_MEDICINE_REGISTER_NUMBER;
            return type != null ? type.REGISTER_NUMBER : "";
        }

        #endregion

        #region Tien ich

        private static string JoinNonEmpty(string separator, params string[] values)
        {
            return string.Join(separator, values.Where(o => !string.IsNullOrWhiteSpace(o)).Select(o => o.Trim()));
        }

        /// <summary>Chuoi ICD phu dang ";A;B" -> "A;B" (bo phan rong), noi lai bang separator.</summary>
        private static string CleanIcdList(string value, string separator)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            return string.Join(separator, value.Split(';').Select(o => o.Trim()).Where(o => o.Length > 0));
        }

        #endregion
    }
}
