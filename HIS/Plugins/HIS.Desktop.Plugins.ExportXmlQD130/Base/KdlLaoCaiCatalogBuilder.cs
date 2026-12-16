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
using HIS.Desktop.LocalStorage.HisConfig;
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
    /// Viec TN-217: Nguoi hanh nghe, co so KCB, thiet bi, danh muc ky thuat, chi phi KCB va 7 bang dich vu + gia muc V (12 data-type).
    /// Quy tac lay du lieu: 00-KET-LUAN-CHOT.txt (muc 3, 4A, 5) va kiem-lai\04_anh_xa_21_bang_gop.csv (cot CachLay).
    /// Pham vi theo ho so dang gui: nguoi hanh nghe = bac si dieu tri (DOCTOR_LOGINNAME); co so = chi nhanh ho so;
    /// thiet bi / ky thuat / dich vu = nhung cai ho so da dung (HIS_SERE_SERV bo IS_DELETE=1, IS_NO_EXECUTE=1).
    /// </summary>
    public static class KdlLaoCaiCatalogBuilder
    {
        public const string DT_NGUOI_HANH_NGHE = "YT_nguoihanhnghe";
        public const string DT_CO_SO_KCB = "YT_cosokcb";
        public const string DT_THIET_BI = "YT_thietbi";
        public const string DT_DM_KY_THUAT = "YT_dm_kythuat";
        public const string DT_CHI_PHI_KCB = "YT_chiphi_kcb";
        public const string DT_DM_DICH_VU_KY_THUAT = "YT_dm_dichvukythuat";
        public const string DT_GIA_DICH_VU_KY_THUAT = "YT_gia_dichvukythuat";
        public const string DT_DM_DICH_VU_GIUONG = "YT_dm_dichvugiuong";
        public const string DT_GIA_NGAY_GIUONG = "YT_gia_ngaygiuong";
        public const string DT_GIA_KHAM_BENH = "YT_gia_khambenh";
        public const string DT_DM_HANG_BENH_VIEN = "YT_dm_hangbenhvien";
        public const string DT_DM_LOAI_CO_SO = "YT_dm_loaicoso";

        private const string FORMAT_DATE = "yyyy-MM-dd";
        private const string FORMAT_DATE_TIME = "yyyy-MM-ddTHH:mm:ss";
        private const string KEY_MA_MAY_HIEN_THI_NGUON = "HIS.QD_130_BYT.XML3.MA_MAY.HIEN_THI_NGUON_CU_THE";

        /// <summary>Dung ban ghi cua 1 ho so. Ho so khong co du lieu loai nao thi khong tra bang do.</summary>
        public static List<KdlLaoCaiTable> Build(KdlLaoCaiBuildContext c)
        {
            List<KdlLaoCaiTable> tables = new List<KdlLaoCaiTable>();
            try
            {
                if (c == null || c.Treatment == null) return tables;

                //Dong dich vu cua ho so (pham vi thiet bi, ky thuat, dich vu muc V)
                List<HIS_SERE_SERV> sereServs = LoadSereServs(c.Treatment.ID);

                BuildNguoiHanhNghe(c, tables);
                BuildCoSoKcb(c, tables);
                BuildThietBi(c, sereServs, tables);
                BuildChiPhiKcb(c, tables);
                BuildDichVuVaGia(c, sereServs, tables);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
            return tables;
        }

        #region Du lieu chung

        /// <summary>HIS_SERE_SERV cua ho so, bo IS_DELETE=1 va IS_NO_EXECUTE=1 (00-KET-LUAN muc 4A).</summary>
        private static List<HIS_SERE_SERV> LoadSereServs(long treatmentId)
        {
            List<HIS_SERE_SERV> result = new List<HIS_SERE_SERV>();
            try
            {
                HisSereServFilter filter = new HisSereServFilter();
                filter.TREATMENT_ID = treatmentId;
                result = KdlLaoCaiApi.Get<HIS_SERE_SERV>("api/HisSereServ/Get", filter)
                    .Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE
                        && o.IS_NO_EXECUTE != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                    .ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>Lan dung moi nhat cua tung dich vu trong ho so (TDL_INTRUCTION_TIME lon nhat, cung thoi diem lay ID lon nhat).</summary>
        private static Dictionary<long, HIS_SERE_SERV> GetLatestUseByService(List<HIS_SERE_SERV> sereServs)
        {
            Dictionary<long, HIS_SERE_SERV> result = new Dictionary<long, HIS_SERE_SERV>();
            try
            {
                if (sereServs == null) return result;
                foreach (IGrouping<long, HIS_SERE_SERV> g in sereServs.GroupBy(o => o.SERVICE_ID))
                {
                    result[g.Key] = g.OrderByDescending(o => o.TDL_INTRUCTION_TIME).ThenByDescending(o => o.ID).First();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        private static void Set(KdlLaoCaiRecord rec, string field, string value)
        {
            if (rec == null || string.IsNullOrEmpty(field)) return;
            rec.Values[field] = value ?? "";
        }

        private static string Trim(string s)
        {
            return s != null ? s.Trim() : "";
        }

        #endregion

        #region YT_nguoihanhnghe

        /// <summary>
        /// Nguoi hanh nghe = bac si dieu tri cua ho so (HIS_TREATMENT.DOCTOR_LOGINNAME) -> HIS_EMPLOYEE.
        /// IdBanGhi = MaCoSo_SO_CCHN; nhan vien chua co so CCHN (DIPLOMA) thi khong gui (khong co khoa ban ghi).
        /// </summary>
        private static void BuildNguoiHanhNghe(KdlLaoCaiBuildContext c, List<KdlLaoCaiTable> tables)
        {
            try
            {
                string loginname = Trim(c.Treatment.DOCTOR_LOGINNAME);
                if (string.IsNullOrEmpty(loginname))
                {
                    LogSystem.Info("KdlLaoCai - Ho so " + c.Treatment.TREATMENT_CODE + " chua co bac si dieu tri, khong gui " + DT_NGUOI_HANH_NGHE);
                    return;
                }
                HIS_EMPLOYEE emp = BackendDataWorker.Get<HIS_EMPLOYEE>().FirstOrDefault(o => o.LOGINNAME != null && o.LOGINNAME.Trim() == loginname);
                if (emp == null || string.IsNullOrWhiteSpace(emp.DIPLOMA))
                {
                    LogSystem.Info("KdlLaoCai - Bac si " + loginname + " khong co trong danh muc nhan vien hoac chua co so CCHN, khong gui " + DT_NGUOI_HANH_NGHE);
                    return;
                }

                string soCchn = emp.DIPLOMA.Trim();
                KdlLaoCaiRecord rec = new KdlLaoCaiRecord();
                rec.IdBanGhi = c.Id(soCchn);
                Set(rec, "HO_TEN", emp.TDL_USERNAME);
                //DOB luu yyyyMMdd000000 (chi co ngay) -> gui 8 ky tu
                Set(rec, "NGAY_SINH", KdlLaoCaiApi.Time(emp.DOB, "yyyyMMdd"));
                Set(rec, "GIOI_TINH", EmployeeGender(emp.GENDER_ID));
                Set(rec, "DIEN_THOAI", emp.TDL_MOBILE);
                Set(rec, "EMAIL", emp.TDL_EMAIL);
                //Chot 14/12/2026: co dinh VN
                Set(rec, "MA_QUOCTICH", "VN");
                string soDinhDanh = Trim(emp.IDENTIFICATION_NUMBER);
                if (!string.IsNullOrEmpty(soDinhDanh))
                {
                    //Khong co cot loai giay to: suy theo do dai - 12 so CCCD, 9 so CMND, khac Ho chieu
                    Set(rec, "LOAI_DINH_DANH", soDinhDanh.Length == 12 ? "1" : (soDinhDanh.Length == 9 ? "2" : "3"));
                    Set(rec, "SO_CCCD", soDinhDanh);
                }
                Set(rec, "SO_CCHN", soCchn);
                Set(rec, "NGAY_CAP_CCHN", KdlLaoCaiApi.Time(emp.DIPLOMA_DATE, FORMAT_DATE));
                Set(rec, "TEN_NOI_CAP_CCHN", emp.DIPLOMA_PLACE);
                if (emp.CAREER_TITLE_ID.HasValue)
                {
                    HIS_CAREER_TITLE title = BackendDataWorker.Get<HIS_CAREER_TITLE>().FirstOrDefault(o => o.ID == emp.CAREER_TITLE_ID.Value);
                    if (title != null) Set(rec, "VAN_BANG", title.CAREER_TITLE_NAME);
                }
                //Ma pham vi chuyen mon (SPECIALITY_CODES) + pham vi bo sung (PRACTICE_SCOPE_DECISION), noi ';'
                Set(rec, "PHAM_VI_CHUYEN_MON", JoinDistinct(emp.SPECIALITY_CODES, emp.PRACTICE_SCOPE_DECISION));

                KdlLaoCaiApi.Add(tables, DT_NGUOI_HANH_NGHE, rec);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>Theo frmEmpUser (xuat XML nhan vien): GENDER_CODE 02 Nam -> 1, 01 Nu -> 2, khac -> rong.</summary>
        private static string EmployeeGender(short? genderId)
        {
            try
            {
                if (!genderId.HasValue) return "";
                HIS_GENDER gender = BackendDataWorker.Get<HIS_GENDER>().FirstOrDefault(o => o.ID == genderId.Value);
                if (gender == null || gender.GENDER_CODE == null) return "";
                if (gender.GENDER_CODE.Trim() == "02") return "1";
                if (gender.GENDER_CODE.Trim() == "01") return "2";
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return "";
        }

        /// <summary>Noi cac chuoi ma (ngan ';' hoac ','), bo rong, loc trung, ngan ';'.</summary>
        private static string JoinDistinct(params string[] parts)
        {
            List<string> result = new List<string>();
            if (parts == null) return "";
            foreach (string p in parts)
            {
                if (string.IsNullOrWhiteSpace(p)) continue;
                foreach (string s in p.Split(new char[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string v = s.Trim();
                    if (v.Length > 0 && !result.Contains(v)) result.Add(v);
                }
            }
            return string.Join(";", result);
        }

        #endregion

        #region YT_cosokcb

        /// <summary>Co so KCB = chi nhanh cua ho so (HIS_BRANCH). IdBanGhi = MaCoSo_MA_BHYT.</summary>
        private static void BuildCoSoKcb(KdlLaoCaiBuildContext c, List<KdlLaoCaiTable> tables)
        {
            try
            {
                HIS_BRANCH b = c.Branch;
                if (b == null)
                {
                    LogSystem.Info("KdlLaoCai - Khong xac dinh duoc chi nhanh ho so " + c.Treatment.TREATMENT_CODE + ", khong gui " + DT_CO_SO_KCB);
                    return;
                }

                string maBhyt = Trim(b.HEIN_MEDI_ORG_CODE);
                KdlLaoCaiRecord rec = new KdlLaoCaiRecord();
                rec.IdBanGhi = c.Id(maBhyt);
                Set(rec, "MA_SO_THUE", b.TAX_CODE);
                Set(rec, "MA_BHYT", maBhyt);
                //Hang so theo co so (khoa cau hinh); chua khai thi 5 - Co so kham chua benh (04_anh_xa: gan co dinh 5)
                string capDonVi = c.Facility != null ? c.Facility.GetExtra("CAP_DON_VI") : "";
                Set(rec, "CAP_DON_VI", capDonVi.Trim());
                Set(rec, "TEN_DON_VI", b.BRANCH_NAME);
                if (c.Facility != null) Set(rec, "ID_CQ_QUAN_LY", c.Facility.GetExtra("ID_CQ_QUAN_LY"));
                Set(rec, "TEN_CQ_QUAN_LY", b.PARENT_ORGANIZATION_NAME);
                Set(rec, "DIEN_THOAI", b.PHONE);
                bool isActive = b.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                Set(rec, "TRANG_THAI", isActive ? "1" : "0");
                //3 Dang hoat dong, 4 Ngung hoat dong (0/1/2 HIS khong co)
                Set(rec, "TINH_TRANG", isActive ? "3" : "4");
                //Uu tien giam doc; trong thi nguoi dai dien
                Set(rec, "NGUOI_CHIU_TRACH_NHIEM", !string.IsNullOrWhiteSpace(b.DIRECTOR_USERNAME) ? b.DIRECTOR_USERNAME : b.REPRESENTATIVE);
                Set(rec, "MA_TINH", b.PROVINCE_CODE);
                Set(rec, "TEN_TINH", b.PROVINCE_NAME);
                Set(rec, "MA_XA", b.COMMUNE_CODE);
                Set(rec, "TEN_XA", b.COMMUNE_NAME);
                Set(rec, "DIA_CHI", b.ADDRESS);
                //Loai hinh: TYPE 1 Cong lap, 2 Tu nhan (combo cboType man Chi nhanh)
                string tenLoaiHinh = BranchTypeName(b.TYPE);
                if (!string.IsNullOrEmpty(tenLoaiHinh))
                {
                    Set(rec, "MA_LOAI_HINH", b.TYPE.Value.ToString(CultureInfo.InvariantCulture));
                    Set(rec, "TEN_LOAI_HINH", tenLoaiHinh);
                }
                //Phan tuyen (cap chuyen mon) ND 188: HEIN_FACILITY_CLASS
                string tenPhanTuyen = FacilityClassName(b.HEIN_FACILITY_CLASS);
                if (!string.IsNullOrEmpty(tenPhanTuyen))
                {
                    Set(rec, "MA_PHAN_TUYEN", b.HEIN_FACILITY_CLASS.Trim());
                    Set(rec, "TEN_PHAN_TUYEN", tenPhanTuyen);
                }
                //Hinh thuc to chuc: FORM 1..10 theo combo cboForm
                string tenHinhThuc = BranchFormName(b.FORM);
                if (!string.IsNullOrEmpty(tenHinhThuc))
                {
                    Set(rec, "MA_HINH_THUC_TC", b.FORM.Value.ToString(CultureInfo.InvariantCulture));
                    Set(rec, "TEN_HINH_THUC_TC", tenHinhThuc);
                }
                if (c.Facility != null)
                {
                    Set(rec, "BENH_AN_DIEN_TU", c.Facility.GetExtra("BENH_AN_DIEN_TU"));
                    Set(rec, "TRIEN_KHAI_QD06", c.Facility.GetExtra("TRIEN_KHAI_QD06"));
                }
                //Chuyen khoa: tong hop chuyen khoa cac phong thuoc chi nhanh
                string maCk, tenCk;
                GetBranchSpecialities(b.ID, out maCk, out tenCk);
                Set(rec, "MA_CHUYEN_KHOA", maCk);
                Set(rec, "TEN_CHUYEN_KHOA", tenCk);

                KdlLaoCaiApi.Add(tables, DT_CO_SO_KCB, rec);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private static string BranchTypeName(short? type)
        {
            if (!type.HasValue) return "";
            if (type.Value == 1) return "Công lập";
            if (type.Value == 2) return "Tư nhân";
            return "";
        }

        private static string FacilityClassName(string facilityClass)
        {
            string v = Trim(facilityClass);
            if (v == "INITIAL") return "Ban đầu";
            if (v == "BASIC") return "Cơ bản";
            if (v == "SPECIALIZED") return "Chuyên sâu";
            return "";
        }

        private static readonly string[] BRANCH_FORM_NAMES = new string[] {
            "Bệnh viện",
            "Bệnh xá thuộc lực lượng vũ trang nhân dân",
            "Nhà hộ sinh",
            "Phòng khám",
            "Phòng chẩn trị y học cổ truyền",
            "Cơ sở dịch vụ cận lâm sàng",
            "Trạm y tế",
            "Cơ sở cấp cứu ngoại viện",
            "Cơ sở khám bệnh chữa bệnh y học gia đình",
            "Hình thức tổ chức khác"
        };

        private static string BranchFormName(short? form)
        {
            if (!form.HasValue || form.Value < 1 || form.Value > BRANCH_FORM_NAMES.Length) return "";
            return BRANCH_FORM_NAMES[form.Value - 1];
        }

        /// <summary>Chuyen khoa cac phong thuoc chi nhanh (V_HIS_ROOM.SPECIALITY_ID -> HIS_SPECIALITY), noi ';'.</summary>
        private static void GetBranchSpecialities(long branchId, out string codes, out string names)
        {
            codes = "";
            names = "";
            try
            {
                HashSet<long> specialityIds = new HashSet<long>(BackendDataWorker.Get<V_HIS_ROOM>()
                    .Where(o => o.BRANCH_ID == branchId && o.SPECIALITY_ID.HasValue)
                    .Select(o => o.SPECIALITY_ID.Value));
                if (specialityIds.Count == 0) return;
                List<HIS_SPECIALITY> specialities = BackendDataWorker.Get<HIS_SPECIALITY>()
                    .Where(o => specialityIds.Contains(o.ID))
                    .OrderBy(o => o.SPECIALITY_CODE)
                    .ToList();
                codes = string.Join(";", specialities.Select(o => Trim(o.SPECIALITY_CODE)).Where(o => o.Length > 0).Distinct());
                names = string.Join(";", specialities.Select(o => Trim(o.SPECIALITY_NAME)).Where(o => o.Length > 0).Distinct());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        #endregion

        #region YT_thietbi

        /// <summary>
        /// Thiet bi = may da dung cho dich vu cua ho so (HIS_SERE_SERV_EXT.MACHINE_ID va MACHINE_IDS - tich nhieu may).
        /// Cach dung giong nut Xuat XML may (HisMachineForm.GenerateXmlAdo). IdBanGhi = MaCoSo_MA_MAY.
        /// </summary>
        private static void BuildThietBi(KdlLaoCaiBuildContext c, List<HIS_SERE_SERV> sereServs, List<KdlLaoCaiTable> tables)
        {
            try
            {
                if (sereServs == null || sereServs.Count == 0) return;
                HashSet<long> sereServIds = new HashSet<long>(sereServs.Select(o => o.ID));

                HisSereServExtFilter filter = new HisSereServExtFilter();
                filter.TDL_TREATMENT_ID = c.Treatment.ID;
                List<HIS_SERE_SERV_EXT> exts = KdlLaoCaiApi.Get<HIS_SERE_SERV_EXT>("api/HisSereServExt/Get", filter)
                    .Where(o => sereServIds.Contains(o.SERE_SERV_ID))
                    .ToList();

                List<long> machineIds = new List<long>();
                foreach (HIS_SERE_SERV_EXT ext in exts)
                {
                    if (ext.MACHINE_ID.HasValue && !machineIds.Contains(ext.MACHINE_ID.Value)) machineIds.Add(ext.MACHINE_ID.Value);
                    foreach (long id in ParseIds(ext.MACHINE_IDS))
                    {
                        if (!machineIds.Contains(id)) machineIds.Add(id);
                    }
                }
                if (machineIds.Count == 0) return;

                Dictionary<long, HIS_MACHINE> dicMachine = BackendDataWorker.Get<HIS_MACHINE>().GroupBy(o => o.ID).ToDictionary(g => g.Key, g => g.First());
                Dictionary<long, V_HIS_ROOM> dicRoom = BackendDataWorker.Get<V_HIS_ROOM>().GroupBy(o => o.ID).ToDictionary(g => g.Key, g => g.First());
                Dictionary<long, HIS_BRANCH> dicBranch = BackendDataWorker.Get<HIS_BRANCH>().GroupBy(o => o.ID).ToDictionary(g => g.Key, g => g.First());
                string showSourceName = HisConfigs.Get<string>(KEY_MA_MAY_HIEN_THI_NGUON);

                foreach (long machineId in machineIds.OrderBy(o => o))
                {
                    HIS_MACHINE machine;
                    if (!dicMachine.TryGetValue(machineId, out machine) || machine == null) continue;

                    //MA_CSKCB: phong dau tien trong ROOM_IDS -> chi nhanh -> HEIN_MEDI_ORG_CODE
                    string maCsKcb = "";
                    if (!string.IsNullOrWhiteSpace(machine.ROOM_IDS))
                    {
                        long roomId;
                        V_HIS_ROOM room;
                        HIS_BRANCH branch;
                        if (long.TryParse(machine.ROOM_IDS.Split(',')[0].Trim(), out roomId)
                            && dicRoom.TryGetValue(roomId, out room) && room != null
                            && dicBranch.TryGetValue(room.BRANCH_ID, out branch) && branch != null)
                        {
                            maCsKcb = branch.HEIN_MEDI_ORG_CODE ?? "";
                        }
                    }
                    string maMay = BuildHeinMachineCode(machine, showSourceName, maCsKcb);

                    KdlLaoCaiRecord rec = new KdlLaoCaiRecord();
                    rec.IdBanGhi = c.Id(maMay);
                    //Dac ta ghi "so thu tu tu 1"; dung HIS_MACHINE.ID de 1 may luon cung 1 ID giua cac ho so (CachLay cho phep)
                    Set(rec, "ID", KdlLaoCaiApi.Num(machine.ID));
                    Set(rec, "MA_CSKCB", maCsKcb);
                    Set(rec, "TEN_THIET_BI", machine.MACHINE_NAME);
                    Set(rec, "KY_HIEU", machine.SYMBOL);
                    Set(rec, "CONG_TY_SX", machine.MANUFACTURER_NAME);
                    Set(rec, "NUOC_SX", machine.NATIONAL_NAME);
                    Set(rec, "NAM_SX", machine.MANUFACTURED_YEAR.HasValue ? KdlLaoCaiApi.Num((long)machine.MANUFACTURED_YEAR.Value) : "");
                    Set(rec, "NAM_SU_DUNG", machine.USED_YEAR.HasValue ? KdlLaoCaiApi.Num((long)machine.USED_YEAR.Value) : "");
                    Set(rec, "MA_MAY", maMay);
                    Set(rec, "SO_LUU_HANH", machine.CIRCULATION_NUMBER);
                    KdlLaoCaiApi.Add(tables, DT_THIET_BI, rec);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>Ma may QD 130: MACHINE_GROUP_CODE.SOURCE_CODE[SOURCE_NAME].MA_CSKCB.SERIAL_NUMBER (nhu HisMachineForm.BuildHeinMachineCode).</summary>
        private static string BuildHeinMachineCode(HIS_MACHINE machine, string showSourceNameConfig, string mediOrgCode)
        {
            if (machine == null) return "";
            string sourceNamePart = (showSourceNameConfig == "1" && !string.IsNullOrEmpty(machine.SOURCE_NAME))
                ? "[" + machine.SOURCE_NAME + "]"
                : "";
            return string.Format("{0}.{1}{2}.{3}.{4}", machine.MACHINE_GROUP_CODE, machine.SOURCE_CODE, sourceNamePart, mediOrgCode, machine.SERIAL_NUMBER);
        }

        /// <summary>Tach chuoi ID ngan ';' hoac ',' (MACHINE_IDS).</summary>
        private static List<long> ParseIds(string ids)
        {
            List<long> result = new List<long>();
            if (string.IsNullOrWhiteSpace(ids)) return result;
            foreach (string s in ids.Split(new char[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                long id;
                if (long.TryParse(s.Trim(), out id) && !result.Contains(id)) result.Add(id);
            }
            return result;
        }

        #endregion

        #region YT_chiphi_kcb

        /// <summary>
        /// Chi phi KCB 1 dong/ho so, lay tu thu vien XML01BH (Xml01BHProcessor - cung ham file HSTH01BH):
        /// MA_LOAI_KCB, NGAY_SINH, GIOI_TINH, MA_THE_BHYT, NGAY_VAO_NOI_TRU... va tong tien tinh qua bo XML130
        /// (RunXML1_2_3, lam tron tung dong roi cong). IdBanGhi = MaCoSo_ID ho so.
        /// </summary>
        private static void BuildChiPhiKcb(KdlLaoCaiBuildContext c, List<KdlLaoCaiTable> tables)
        {
            try
            {
                V_HIS_TREATMENT_12 t = c.Treatment;

                HisSereServPtttViewFilter ptttFilter = new HisSereServPtttViewFilter();
                ptttFilter.TDL_TREATMENT_ID = t.ID;
                List<V_HIS_SERE_SERV_PTTT> pttts = KdlLaoCaiApi.Get<V_HIS_SERE_SERV_PTTT>("api/HisSereServPttt/GetView", ptttFilter);

                His.Bhyt.ExportXml.XMLTT12.XML01BH.InputXML01BHADO input = new His.Bhyt.ExportXml.XMLTT12.XML01BH.InputXML01BHADO();
                input.HisConfig = BackendDataWorker.Get<HIS_CONFIG>().Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE).ToList();
                input.HisPatientTypes = BackendDataWorker.Get<HIS_PATIENT_TYPE>();
                input.vTreatment12 = new List<V_HIS_TREATMENT_12> { t };
                input.PatientTypeAlter = c.PatientTypeAlters ?? new List<V_HIS_PATIENT_TYPE_ALTER>();
                input.vSereServ2 = c.SereServs ?? new List<V_HIS_SERE_SERV_2>();
                input.vHisSereServPttt = pttts;

                His.Bhyt.ExportXml.XMLTT12.XML01BH.XML01BHADO ado = new His.Bhyt.ExportXml.XMLTT12.XML01BH.Xml01BHProcessor(input).GenerateXml01BhADOData();
                if (ado == null)
                {
                    LogSystem.Warn("KdlLaoCai - Thu vien XML01BH khong sinh duoc du lieu chi phi ho so " + t.TREATMENT_CODE + ", khong gui " + DT_CHI_PHI_KCB);
                    return;
                }

                KdlLaoCaiRecord rec = new KdlLaoCaiRecord();
                rec.IdBanGhi = c.Id(t.ID);
                Set(rec, "ID", KdlLaoCaiApi.Num(t.ID));
                Set(rec, "MA_CSKCB", ado.maCsKcb);
                Set(rec, "HINH_THUC_KCB", HinhThucKcb(t.TDL_TREATMENT_TYPE_ID));
                Set(rec, "MA_LOAI_KCB", ado.maLoaiKcb);
                Set(rec, "HO_TEN", ado.hoTen);
                Set(rec, "NGAY_SINH", ado.ngaySinh);
                Set(rec, "GIOI_TINH", ado.gioiTinh);
                Set(rec, "MA_THE_BHYT", ado.maTheBhyt);
                Set(rec, "MA_BENH_CHINH", ado.maBenhChinh);
                Set(rec, "NGAY_VAO", ado.ngayVao);
                Set(rec, "NGAY_VAO_NOI_TRU", ado.ngayVaoNoiTru);
                Set(rec, "NGAY_RA", ado.ngayRa);
                Set(rec, "SO_NGAY_DTRI", ado.soNgayDieuTri.ToString(CultureInfo.InvariantCulture));
                Set(rec, "T_TONGCHI", KdlLaoCaiApi.Num(ado.tTongChiBv));
                //T_PHAMVI_BHYT = T_TONGCHI_BH (cot 3 mau 01/BH)
                Set(rec, "T_PHAMVI_BHYT", KdlLaoCaiApi.Num(ado.tTongChiBh));
                Set(rec, "T_BHTT", KdlLaoCaiApi.Num(ado.tBhtt));
                Set(rec, "T_BNCCT", KdlLaoCaiApi.Num(ado.tBncct));
                Set(rec, "T_NGUONKHAC", KdlLaoCaiApi.Num(ado.tNguonKhac));
                Set(rec, "T_BNTT", KdlLaoCaiApi.Num(ado.tBntt));
                Set(rec, "NGAY_TAO", KdlLaoCaiApi.Time(t.CREATE_TIME, FORMAT_DATE_TIME));
                Set(rec, "NGAY_CAP_NHAT", KdlLaoCaiApi.Time(t.MODIFY_TIME, FORMAT_DATE_TIME));
                KdlLaoCaiApi.Add(tables, DT_CHI_PHI_KCB, rec);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>4 hinh thuc theo dac ta; dien dieu tri khac (TYTXA, NHANTHUOC, ngoai tru man tinh) chua chot -> rong.</summary>
        private static string HinhThucKcb(long? treatmentTypeId)
        {
            if (!treatmentTypeId.HasValue) return "";
            if (treatmentTypeId.Value == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM) return "NGOAI_TRU";
            if (treatmentTypeId.Value == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU) return "DIEU_TRI_NGOAI_TRU";
            if (treatmentTypeId.Value == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTBANNGAY) return "BAN_NGAY";
            if (treatmentTypeId.Value == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU) return "NOI_TRU";
            return "";
        }

        #endregion

        #region YT_dm_kythuat + 7 bang muc V

        /// <summary>Gia ap dung cho 1 dich vu cua ho so.</summary>
        private class AppliedPrice
        {
            /// <summary>Chinh sach gia duoc chon (null: khong co -> lay ORIGINAL_PRICE).</summary>
            public V_HIS_SERVICE_PATY Paty;
            public decimal Price;
            /// <summary>ID dong gia: ID chinh sach gia; khong co thi ID dong dich vu (HIS_SERE_SERV) lan dung moi nhat.</summary>
            public long Id;
        }

        /// <summary>Hang benh vien tu HIS_MEDI_ORG.RANK_CODE (dung chung cho dm_hangbenhvien va dm_loaicoso).</summary>
        private class HospitalRank
        {
            public long Id;
            public string MaHang;
            public string TenHang;
            public string MaLoai;
            public string TenLoai;
        }

        /// <summary>
        /// RANK_CODE (DB, 1-4) -> dong hang / loai co so. ID va STT theo thu tu dac ta liet ke
        /// (DAC_BIET, HANG_1..HANG_4), dung chung cho ID_HANG_BV / ID_LOAI_CO_SO cua bang gia.
        /// </summary>
        private static HospitalRank GetHospitalRank(HIS_BRANCH branch)
        {
            try
            {
                if (branch == null || string.IsNullOrWhiteSpace(branch.HEIN_MEDI_ORG_CODE)) return null;
                string code = branch.HEIN_MEDI_ORG_CODE.Trim();
                HIS_MEDI_ORG org = BackendDataWorker.Get<HIS_MEDI_ORG>().FirstOrDefault(o => o.MEDI_ORG_CODE != null && o.MEDI_ORG_CODE.Trim() == code);
                if (org == null || string.IsNullOrWhiteSpace(org.RANK_CODE)) return null;
                switch (org.RANK_CODE.Trim().ToUpper())
                {
                    case "DB": return new HospitalRank { Id = 1, MaHang = "DAC_BIET", TenHang = "Bệnh viện hạng Đặc biệt", MaLoai = "BV_DB", TenLoai = "Bệnh viện hạng đặc biệt" };
                    case "1": return new HospitalRank { Id = 2, MaHang = "HANG_1", TenHang = "Bệnh viện hạng I", MaLoai = "BV_H1", TenLoai = "Bệnh viện hạng I" };
                    case "2": return new HospitalRank { Id = 3, MaHang = "HANG_2", TenHang = "Bệnh viện hạng II", MaLoai = "BV_H2", TenLoai = "Bệnh viện hạng II" };
                    case "3": return new HospitalRank { Id = 4, MaHang = "HANG_3", TenHang = "Bệnh viện hạng III", MaLoai = "BV_H3", TenLoai = "Bệnh viện hạng III" };
                    case "4": return new HospitalRank { Id = 5, MaHang = "HANG_4", TenHang = "Bệnh viện hạng IV", MaLoai = "BV_H4", TenLoai = "Bệnh viện hạng IV" };
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return null;
        }

        /// <summary>
        /// Muc IV (danh muc ky thuat) va 7 bang muc V. Phan bang theo TDL_HEIN_SERVICE_TYPE_ID lan dung moi nhat:
        /// KH -> kham; GI_NT/GI_NGT/GI_BN/GI_L -> giuong; XN/CDHA/TDCN/PTTT/TT/DVKTC -> DVKT (va danh muc ky thuat).
        /// </summary>
        private static void BuildDichVuVaGia(KdlLaoCaiBuildContext c, List<HIS_SERE_SERV> sereServs, List<KdlLaoCaiTable> tables)
        {
            try
            {
                //Hang benh vien / loai co so: 1 dong theo hang cua chi nhanh (HIS_BRANCH.HEIN_MEDI_ORG_CODE -> HIS_MEDI_ORG.RANK_CODE)
                HospitalRank rank = GetHospitalRank(c.Branch);
                if (rank != null)
                {
                    KdlLaoCaiRecord hang = new KdlLaoCaiRecord();
                    hang.IdBanGhi = c.Id(rank.MaHang);
                    Set(hang, "ID", KdlLaoCaiApi.Num(rank.Id));
                    Set(hang, "MA_HANG", rank.MaHang);
                    Set(hang, "TEN_HANG", rank.TenHang);
                    KdlLaoCaiApi.Add(tables, DT_DM_HANG_BENH_VIEN, hang);

                    //HIS khong co cot loai co so: suy tu hang (hang 1 -> BV_H1...)
                    KdlLaoCaiRecord loai = new KdlLaoCaiRecord();
                    loai.IdBanGhi = c.Id(rank.MaLoai);
                    Set(loai, "ID", KdlLaoCaiApi.Num(rank.Id));
                    Set(loai, "STT", KdlLaoCaiApi.Num(rank.Id));
                    Set(loai, "MA_LOAI", rank.MaLoai);
                    Set(loai, "TEN_LOAI", rank.TenLoai);
                    KdlLaoCaiApi.Add(tables, DT_DM_LOAI_CO_SO, loai);
                }

                Dictionary<long, HIS_SERE_SERV> latest = GetLatestUseByService(sereServs);
                if (latest.Count == 0) return;

                List<long> khamIds = new List<long>();
                List<long> giuongIds = new List<long>();
                List<long> dvktIds = new List<long>();
                foreach (KeyValuePair<long, HIS_SERE_SERV> kv in latest.OrderBy(o => o.Key))
                {
                    long? hst = kv.Value.TDL_HEIN_SERVICE_TYPE_ID;
                    if (!hst.HasValue) continue;
                    if (hst.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__KH) khamIds.Add(kv.Key);
                    else if (hst.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__GI_NT
                        || hst.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__GI_NGT
                        || hst.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__GI_BN
                        || hst.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__GI_L) giuongIds.Add(kv.Key);
                    else if (hst.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__XN
                        || hst.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__CDHA
                        || hst.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__TDCN
                        || hst.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__PTTT
                        || hst.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__TT
                        || hst.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__DVKTC) dvktIds.Add(kv.Key);
                }

                List<long> allIds = khamIds.Concat(giuongIds).Concat(dvktIds).ToList();
                if (allIds.Count == 0) return;

                Dictionary<long, V_HIS_SERVICE> dicService = BackendDataWorker.Get<V_HIS_SERVICE>().GroupBy(o => o.ID).ToDictionary(g => g.Key, g => g.First());

                //Chinh sach gia cua cac dich vu (moi doi tuong - GetApplied tu xet ca doi tuong ke thua INHERIT_PATIENT_TYPE_IDS)
                List<V_HIS_SERVICE_PATY> paties = KdlLaoCaiApi.GetByIds<V_HIS_SERVICE_PATY>("api/HisServicePaty/GetView", allIds, ids =>
                {
                    HisServicePatyViewFilter f = new HisServicePatyViewFilter();
                    f.SERVICE_IDs = ids;
                    return f;
                });
                Dictionary<long, List<V_HIS_SERVICE_PATY>> dicPaty = paties.GroupBy(o => o.SERVICE_ID).ToDictionary(g => g.Key, g => g.ToList());
                bool canGetApplied = true;

                //Danh muc ky thuat (muc IV) - cac DVKT ho so da dung
                BuildDmKyThuat(c, dvktIds, latest, dicService, dicPaty, canGetApplied, tables);

                //DVKT: danh muc + gia
                foreach (long serviceId in dvktIds)
                {
                    V_HIS_SERVICE service;
                    if (!dicService.TryGetValue(serviceId, out service) || service == null) continue;
                    KdlLaoCaiRecord dm = new KdlLaoCaiRecord();
                    dm.IdBanGhi = c.Id(service.ID);
                    Set(dm, "ID", KdlLaoCaiApi.Num(service.ID));
                    Set(dm, "MA_DICH_VU_BYT", service.HEIN_SERVICE_BHYT_CODE);
                    Set(dm, "TEN_DICH_VU", service.SERVICE_NAME);
                    Set(dm, "ID_CHA", KdlLaoCaiApi.Num(service.PARENT_ID));
                    KdlLaoCaiApi.Add(tables, DT_DM_DICH_VU_KY_THUAT, dm);

                    if (!canGetApplied) continue;
                    AppliedPrice price = GetPrice(c, latest[serviceId], dicPaty);
                    if (price == null) continue;
                    KdlLaoCaiRecord gia = new KdlLaoCaiRecord();
                    gia.IdBanGhi = c.Id(price.Id);
                    Set(gia, "ID", KdlLaoCaiApi.Num(price.Id));
                    Set(gia, "ID_DICH_VU", KdlLaoCaiApi.Num(service.ID));
                    Set(gia, "GIA", KdlLaoCaiApi.Num(price.Price));
                    if (price.Paty != null)
                    {
                        Set(gia, "SO_THONG_TU", price.Paty.ISSUE_NUMBER);
                        Set(gia, "TRANG_THAI", price.Paty.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE ? "1" : "0");
                    }
                    KdlLaoCaiApi.Add(tables, DT_GIA_DICH_VU_KY_THUAT, gia);
                }

                //Giuong: danh muc + gia ngay giuong
                foreach (long serviceId in giuongIds)
                {
                    V_HIS_SERVICE service;
                    if (!dicService.TryGetValue(serviceId, out service) || service == null) continue;
                    string maDichVu = Trim(service.HEIN_SERVICE_BHYT_CODE);
                    KdlLaoCaiRecord dm = new KdlLaoCaiRecord();
                    //Khoa theo MA_DICH_VU; dich vu chua co ma BHYT thi dung ID dich vu de khong trung khoa
                    dm.IdBanGhi = !string.IsNullOrEmpty(maDichVu) ? c.Id(maDichVu) : c.Id(service.ID);
                    Set(dm, "ID", KdlLaoCaiApi.Num(service.ID));
                    Set(dm, "MA_DICH_VU", maDichVu);
                    Set(dm, "TEN_DICH_VU", service.SERVICE_NAME);
                    Set(dm, "ID_DICH_VU_CHA", KdlLaoCaiApi.Num(service.PARENT_ID));
                    KdlLaoCaiApi.Add(tables, DT_DM_DICH_VU_GIUONG, dm);

                    if (!canGetApplied) continue;
                    AppliedPrice price = GetPrice(c, latest[serviceId], dicPaty);
                    if (price == null) continue;
                    KdlLaoCaiRecord gia = new KdlLaoCaiRecord();
                    gia.IdBanGhi = c.Id(price.Id);
                    Set(gia, "ID", KdlLaoCaiApi.Num(price.Id));
                    Set(gia, "ID_DICH_VU", KdlLaoCaiApi.Num(service.ID));
                    if (rank != null) Set(gia, "ID_HANG_BV", KdlLaoCaiApi.Num(rank.Id));
                    Set(gia, "GIA_TIEN", KdlLaoCaiApi.Num(price.Price));
                    if (price.Paty != null) Set(gia, "SO_THONG_TU", price.Paty.ISSUE_NUMBER);
                    KdlLaoCaiApi.Add(tables, DT_GIA_NGAY_GIUONG, gia);
                }

                //Kham: gia kham benh
                if (canGetApplied)
                {
                    foreach (long serviceId in khamIds)
                    {
                        AppliedPrice price = GetPrice(c, latest[serviceId], dicPaty);
                        if (price == null) continue;
                        KdlLaoCaiRecord gia = new KdlLaoCaiRecord();
                        gia.IdBanGhi = c.Id(price.Id);
                        Set(gia, "ID", KdlLaoCaiApi.Num(price.Id));
                        if (rank != null) Set(gia, "ID_LOAI_CO_SO", KdlLaoCaiApi.Num(rank.Id));
                        Set(gia, "DON_GIA", KdlLaoCaiApi.Num(price.Price));
                        if (price.Paty != null)
                        {
                            Set(gia, "SO_THONG_TU", price.Paty.ISSUE_NUMBER);
                            Set(gia, "TRANG_THAI", price.Paty.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE ? "1" : "0");
                        }
                        KdlLaoCaiApi.Add(tables, DT_GIA_KHAM_BENH, gia);
                    }
                }

            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Danh muc ky thuat (muc IV): DVKT ho so da dung, gom theo MA_LIEN_KET (nhieu dich vu cung ma -> 1 dong, lay dich vu ID nho nhat).
        /// Ma tuong duong XX.YYYY.ZZZZ -> MA_LIEN_KET = int(XX).int(YYYY), STT_KY_THUAT = int(YYYY).
        /// Ma khong dung dang tren -> 1 dong/dich vu, khoa theo ID dich vu.
        /// </summary>
        private static void BuildDmKyThuat(KdlLaoCaiBuildContext c, List<long> dvktIds, Dictionary<long, HIS_SERE_SERV> latest,
            Dictionary<long, V_HIS_SERVICE> dicService, Dictionary<long, List<V_HIS_SERVICE_PATY>> dicPaty, bool canGetApplied, List<KdlLaoCaiTable> tables)
        {
            try
            {
                HashSet<string> sentLinks = new HashSet<string>(StringComparer.Ordinal);
                foreach (long serviceId in dvktIds.OrderBy(o => o))
                {
                    V_HIS_SERVICE service;
                    if (!dicService.TryGetValue(serviceId, out service) || service == null) continue;

                    string maLienKet, sttKyThuat;
                    ParseTechniqueCode(service.HEIN_SERVICE_BHYT_CODE, out maLienKet, out sttKyThuat);
                    if (!string.IsNullOrEmpty(maLienKet))
                    {
                        if (sentLinks.Contains(maLienKet)) continue;
                        sentLinks.Add(maLienKet);
                    }

                    KdlLaoCaiRecord rec = new KdlLaoCaiRecord();
                    rec.IdBanGhi = !string.IsNullOrEmpty(maLienKet) ? c.Id(maLienKet) : c.Id(service.ID);
                    Set(rec, "ID", KdlLaoCaiApi.Num(service.ID));
                    Set(rec, "STT_KY_THUAT", sttKyThuat);
                    Set(rec, "MA_LIEN_KET", maLienKet);
                    Set(rec, "TEN_KY_THUAT", service.HEIN_SERVICE_BHYT_NAME);
                    //Nhu TU_NGAY XML TT12: HEIN_LIMIT_PRICE_IN_TIME; khong co thi FROM_TIME dong gia BHYT ap dung
                    long? ngayApDung = service.HEIN_LIMIT_PRICE_IN_TIME;
                    if (!ngayApDung.HasValue && canGetApplied && HisConfigCFG.PATIENT_TYPE_ID__BHYT > 0)
                    {
                        V_HIS_SERVICE_PATY bhyt = GetAppliedPaty(c, latest[serviceId], HisConfigCFG.PATIENT_TYPE_ID__BHYT, dicPaty);
                        if (bhyt != null) ngayApDung = bhyt.FROM_TIME;
                    }
                    Set(rec, "NGAY_AP_DUNG", KdlLaoCaiApi.Time(ngayApDung, FORMAT_DATE));
                    Set(rec, "NGAY_TAO", KdlLaoCaiApi.Time(service.CREATE_TIME, FORMAT_DATE_TIME));
                    Set(rec, "NGAY_CAP_NHAT", KdlLaoCaiApi.Time(service.MODIFY_TIME, FORMAT_DATE_TIME));
                    KdlLaoCaiApi.Add(tables, DT_DM_KY_THUAT, rec);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>XX.YYYY.ZZZZ -> MA_LIEN_KET "int(XX).int(YYYY)" (vd 10.0007.xxxx -> 10.7), STT "int(YYYY)". Sai dang -> rong.</summary>
        private static void ParseTechniqueCode(string code, out string maLienKet, out string stt)
        {
            maLienKet = "";
            stt = "";
            if (string.IsNullOrWhiteSpace(code)) return;
            string[] parts = code.Trim().Split('.');
            if (parts.Length != 3) return;
            int chuong, soTt;
            if (!int.TryParse(parts[0].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out chuong)) return;
            if (!int.TryParse(parts[1].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out soTt)) return;
            maLienKet = chuong.ToString(CultureInfo.InvariantCulture) + "." + soTt.ToString(CultureInfo.InvariantCulture);
            stt = soTt.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Quy tac gia (00-KET-LUAN muc 4A): doi tuong = HIS_TREATMENT.TDL_PATIENT_TYPE_ID; gia = PRICE chinh sach gia
        /// chon bang ServicePatyUtil.GetApplied voi tham so lan dung moi nhat; khong co -> ORIGINAL_PRICE lan dung moi nhat.
        /// </summary>
        private static AppliedPrice GetPrice(KdlLaoCaiBuildContext c, HIS_SERE_SERV latestUse, Dictionary<long, List<V_HIS_SERVICE_PATY>> dicPaty)
        {
            try
            {
                if (latestUse == null) return null;
                AppliedPrice result = new AppliedPrice();
                V_HIS_SERVICE_PATY paty = c.Treatment.TDL_PATIENT_TYPE_ID.HasValue
                    ? GetAppliedPaty(c, latestUse, c.Treatment.TDL_PATIENT_TYPE_ID.Value, dicPaty)
                    : null;
                if (paty != null)
                {
                    result.Paty = paty;
                    result.Price = paty.PRICE;
                    result.Id = paty.ID;
                }
                else
                {
                    result.Price = latestUse.ORIGINAL_PRICE;
                    result.Id = latestUse.ID;
                }
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>Chinh sach gia ap dung cho doi tuong patientTypeId, tham so tu lan dung moi nhat; thoi diem vao vien = IN_TIME.</summary>
        private static V_HIS_SERVICE_PATY GetAppliedPaty(KdlLaoCaiBuildContext c, HIS_SERE_SERV latestUse, long patientTypeId, Dictionary<long, List<V_HIS_SERVICE_PATY>> dicPaty)
        {
            try
            {
                List<V_HIS_SERVICE_PATY> list;
                if (latestUse == null || !dicPaty.TryGetValue(latestUse.SERVICE_ID, out list) || list == null || list.Count == 0) return null;
                return ServicePatyGetApplied(list, latestUse.TDL_EXECUTE_BRANCH_ID, latestUse.TDL_EXECUTE_ROOM_ID, latestUse.TDL_REQUEST_ROOM_ID,
                    latestUse.TDL_REQUEST_DEPARTMENT_ID, latestUse.TDL_INTRUCTION_TIME, c.Treatment.IN_TIME, latestUse.SERVICE_ID, patientTypeId, null);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Gia ap dung: MOS.ServicePaty.ServicePatyUtil.GetApplied - cung ham BE dung khi chi dinh.
        /// </summary>
        private static V_HIS_SERVICE_PATY ServicePatyGetApplied(List<V_HIS_SERVICE_PATY> servicePaties, long executeBranchId, long? executeRoomId, long? requestRoomId,
            long? requestDepartmentId, long instructionTime, long treatmentTime, long serviceId, long patientTypeId, long? instructionNumber)
        {
            return MOS.ServicePaty.ServicePatyUtil.GetApplied(servicePaties, executeBranchId, executeRoomId, requestRoomId, requestDepartmentId,
                instructionTime, treatmentTime, serviceId, patientTypeId, instructionNumber);
        }

        #endregion
    }
}
