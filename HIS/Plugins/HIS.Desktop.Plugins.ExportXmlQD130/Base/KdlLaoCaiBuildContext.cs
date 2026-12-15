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
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace HIS.Desktop.Plugins.ExportXmlQD130.Base
{
    /// <summary>
    /// Viec TN-217: du lieu chung cua 1 ho so dua cho cac bo dung ban ghi 28 data-type muc I.2 - VI
    /// (KSK, don thuoc, so suc khoe, nguoi hanh nghe, co so KCB, thiet bi, danh muc ky thuat, chi phi, muc V).
    /// Moi bo dung tu goi API phan con thieu qua KdlLaoCaiApi.
    /// </summary>
    public class KdlLaoCaiBuildContext
    {
        /// <summary>Co so dang gui (ma co so, gia tri khai them: MA_CSKCB_GLN...).</summary>
        public KdlLaoCaiFacility Facility { get; set; }
        /// <summary>Ho so (view 12 - du thong tin nguoi benh, the, chan doan, ra vien).</summary>
        public V_HIS_TREATMENT_12 Treatment { get; set; }
        /// <summary>Ho so (view 3) - co the null.</summary>
        public V_HIS_TREATMENT_3 Treatment3 { get; set; }
        /// <summary>Dien doi tuong cua ho so.</summary>
        public List<V_HIS_PATIENT_TYPE_ALTER> PatientTypeAlters { get; set; }
        /// <summary>Dong dich vu cua ho so (V_HIS_SERE_SERV_2) da nap cho tep XML 130 - co the null.</summary>
        public List<V_HIS_SERE_SERV_2> SereServs { get; set; }
        /// <summary>Chi nhanh cua ho so.</summary>
        public HIS_BRANCH Branch { get; set; }

        public string MaCoSo { get { return this.Facility != null ? this.Facility.MaCoSo : ""; } }

        /// <summary>IdBanGhi = MaCoSo_phan1_phan2... (bo phan rong).</summary>
        public string Id(params object[] parts)
        {
            List<string> list = new List<string> { this.MaCoSo };
            if (parts != null)
            {
                foreach (object p in parts)
                {
                    string s = p != null ? Convert.ToString(p, CultureInfo.InvariantCulture) : null;
                    if (!string.IsNullOrWhiteSpace(s)) list.Add(s.Trim());
                }
            }
            return string.Join("_", list);
        }
    }

    /// <summary>Ham dung chung cho cac bo dung ban ghi Kho Lao Cai.</summary>
    public static class KdlLaoCaiApi
    {
        /// <summary>So ID toi da moi lan goi Get (URL ~16KB vuot la API tra null im lang).</summary>
        public const int MAX_IDS_PER_GET = 100;

        /// <summary>Goi Get MOS; loi/null tra danh sach rong (da ghi log).</summary>
        public static List<T> Get<T>(string uri, object filter)
        {
            try
            {
                CommonParam param = new CommonParam();
                List<T> result = new Inventec.Common.Adapter.BackendAdapter(param).Get<List<T>>(uri, ApiConsumers.MosConsumer, filter, param);
                if (result == null && param.HasException)
                {
                    LogSystem.Warn("KdlLaoCai - Goi API that bai: " + uri);
                }
                return result ?? new List<T>();
            }
            catch (Exception ex)
            {
                LogSystem.Error("KdlLaoCai - Goi API loi: " + uri, ex);
                return new List<T>();
            }
        }

        /// <summary>Goi Get theo lo ID (moi lo toi da 100). setIds gan danh sach ID vao filter moi lo.</summary>
        public static List<T> GetByIds<T>(string uri, IEnumerable<long> ids, Func<List<long>, object> makeFilter)
        {
            List<T> result = new List<T>();
            List<long> all = ids != null ? ids.Distinct().ToList() : new List<long>();
            for (int skip = 0; skip < all.Count; skip += MAX_IDS_PER_GET)
            {
                List<long> batch = all.Skip(skip).Take(MAX_IDS_PER_GET).ToList();
                result.AddRange(Get<T>(uri, makeFilter(batch)));
            }
            return result;
        }

        /// <summary>Thoi gian HIS (yyyyMMddHHmmss) -> chuoi theo dinh dang Kho (vd "yyyyMMddHHmm", "yyyyMMdd").</summary>
        public static string Time(long? t, string format)
        {
            if (!t.HasValue || t.Value <= 0) return "";
            DateTime dt;
            if (!DateTime.TryParseExact(t.Value.ToString(), "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt)) return "";
            return dt.ToString(format, CultureInfo.InvariantCulture);
        }

        /// <summary>So -> chuoi dang Kho (dau cham thap phan, khong phan nghin). null -> "".</summary>
        public static string Num(decimal? v)
        {
            return v.HasValue ? v.Value.ToString("0.####", CultureInfo.InvariantCulture) : "";
        }

        public static string Num(long? v)
        {
            return v.HasValue ? v.Value.ToString(CultureInfo.InvariantCulture) : "";
        }

        /// <summary>Gioi tinh dac ta: 1 Nam, 2 Nu, 3 chua xac dinh (HIS: GENDER_ID nu/nam theo IMSys).</summary>
        public static string Gender(long? genderId)
        {
            if (!genderId.HasValue) return "3";
            if (genderId.Value == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__MALE) return "1";
            if (genderId.Value == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__FEMALE) return "2";
            return "3";
        }

        /// <summary>Gom bang theo data-type, them ban ghi; IdBanGhi trung trong bang thi them hau to _2, _3...</summary>
        public static void Add(List<KdlLaoCaiTable> tables, string dataType, KdlLaoCaiRecord rec)
        {
            if (rec == null) return;
            KdlLaoCaiTable table = tables.FirstOrDefault(o => o.DataType == dataType);
            if (table == null)
            {
                table = new KdlLaoCaiTable { DataType = dataType, Records = new List<KdlLaoCaiRecord>() };
                tables.Add(table);
            }
            string id = rec.IdBanGhi;
            if (table.Records.Any(o => o.IdBanGhi == id))
            {
                int n = 2;
                while (table.Records.Any(o => o.IdBanGhi == id + "_" + n)) n++;
                rec.IdBanGhi = id + "_" + n;
            }
            table.Records.Add(rec);
        }

        /// <summary>Tao ban ghi tu cap (truong, gia tri). Gia tri null -> "" (Kho nhan phan tu rong).</summary>
        public static KdlLaoCaiRecord Rec(string idBanGhi, params string[] fieldValues)
        {
            KdlLaoCaiRecord rec = new KdlLaoCaiRecord();
            rec.IdBanGhi = idBanGhi;
            for (int i = 0; i + 1 < fieldValues.Length; i += 2)
            {
                rec.Values[fieldValues[i]] = fieldValues[i + 1] ?? "";
            }
            return rec;
        }
    }
}
