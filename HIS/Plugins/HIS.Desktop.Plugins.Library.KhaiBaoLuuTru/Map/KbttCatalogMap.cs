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
using Inventec.Common.Adapter;
using Inventec.Core;
using SDA.EFMODEL.DataModels;
using SDA.Filter;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace HIS.Desktop.Plugins.Library.KhaiBaoLuuTru.Map
{
    /// <summary>
    /// Đối chiếu danh mục HIS sang danh mục Bộ Công an.
    /// Tỉnh/xã: bảng SDA_PROVINCE_MAP / SDA_COMMUNE_MAP với PARTNER_CODE = 'BCA_KBTT' (script TN263_buoc2_sda_map.sql).
    /// Quốc tịch: mã ISO 2 chữ của HIS đổi sang ISO 3 chữ của Bộ (riêng Đức Bộ dùng "D").
    /// </summary>
    internal class KbttCatalogMap
    {
        internal const string PARTNER_CODE = "BCA_KBTT";

        private static Dictionary<string, string> provinceByHisCode;              // mã tỉnh HIS -> maTT
        private static Dictionary<string, string> communeByPartnerProvince;      // maTT|mã xã HIS -> maPX
        private static readonly object loadLock = new object();

        internal static void EnsureLoaded()
        {
            lock (loadLock)
            {
                if (provinceByHisCode != null && communeByPartnerProvince != null) return;
                CommonParam param = new CommonParam();

                SdaProvinceMapFilter pFilter = new SdaProvinceMapFilter();
                pFilter.PARTNER_CODE__EXACT = PARTNER_CODE;
                pFilter.IS_ACTIVE = 1;
                List<SDA_PROVINCE_MAP> provinces = new BackendAdapter(param).Get<List<SDA_PROVINCE_MAP>>("api/SdaProvinceMap/Get", ApiConsumers.SdaConsumer, pFilter, param);

                SdaCommuneMapFilter cFilter = new SdaCommuneMapFilter();
                cFilter.PARTNER_CODE__EXACT = PARTNER_CODE;
                cFilter.IS_ACTIVE = 1;
                List<SDA_COMMUNE_MAP> communes = new BackendAdapter(param).Get<List<SDA_COMMUNE_MAP>>("api/SdaCommuneMap/Get", ApiConsumers.SdaConsumer, cFilter, param);

                Dictionary<string, string> p = new Dictionary<string, string>();
                if (provinces != null)
                {
                    foreach (SDA_PROVINCE_MAP m in provinces.Where(o => !string.IsNullOrWhiteSpace(o.PROVINCE_CODE) && !string.IsNullOrWhiteSpace(o.PARTNER_PROVINCE_CODE)))
                        p[m.PROVINCE_CODE.Trim()] = m.PARTNER_PROVINCE_CODE.Trim();
                }
                Dictionary<string, string> c = new Dictionary<string, string>();
                if (communes != null)
                {
                    foreach (SDA_COMMUNE_MAP m in communes.Where(o => !string.IsNullOrWhiteSpace(o.COMMUNE_CODE) && !string.IsNullOrWhiteSpace(o.PARTNER_PROVINCE_CODE)))
                        c[m.PARTNER_PROVINCE_CODE.Trim() + "|" + m.COMMUNE_CODE.Trim()] = m.PARTNER_COMMUNE_CODE;
                }
                Inventec.Common.Logging.LogSystem.Info("KBTT: nap doi chieu tinh=" + p.Count + ", xa=" + c.Count);
                // Không nạp được (lỗi mạng) thì không cache để lần sau nạp lại
                if (p.Count > 0)
                {
                    provinceByHisCode = p;
                    communeByPartnerProvince = c;
                }
            }
        }

        /// <summary>Mã tỉnh Bộ Công an theo mã tỉnh HIS, null nếu chưa đối chiếu (địa chỉ cũ trước sáp nhập...).</summary>
        internal static string GetProvince(string hisProvinceCode)
        {
            if (string.IsNullOrWhiteSpace(hisProvinceCode) || provinceByHisCode == null) return null;
            string v;
            return provinceByHisCode.TryGetValue(hisProvinceCode.Trim(), out v) ? v : null;
        }

        /// <summary>Mã phường/xã Bộ Công an theo cặp tỉnh Bộ + mã xã HIS.</summary>
        internal static string GetCommune(string partnerProvinceCode, string hisCommuneCode)
        {
            if (string.IsNullOrWhiteSpace(partnerProvinceCode) || string.IsNullOrWhiteSpace(hisCommuneCode) || communeByPartnerProvince == null) return null;
            string v;
            return communeByPartnerProvince.TryGetValue(partnerProvinceCode + "|" + hisCommuneCode.Trim(), out v) ? v : null;
        }

        /// <summary>Người Việt Nam: quốc tịch trống hoặc VN/VNM.</summary>
        internal static bool IsVietnamese(string hisNationalCode)
        {
            if (string.IsNullOrWhiteSpace(hisNationalCode)) return true;
            string code = hisNationalCode.Trim().ToUpperInvariant();
            return code == "VN" || code == "VNM";
        }

        /// <summary>Mã quốc tịch Bộ Công an (ISO 3 chữ, Đức = "D"); null nếu không đổi được.</summary>
        internal static string GetNational(string hisNationalCode)
        {
            if (string.IsNullOrWhiteSpace(hisNationalCode)) return null;
            string code = hisNationalCode.Trim().ToUpperInvariant();
            string iso3 = null;
            if (code.Length == 3)
                iso3 = code;
            else if (code.Length == 2)
            {
                try { iso3 = new RegionInfo(code).ThreeLetterISORegionName; }
                catch (ArgumentException) { iso3 = null; }
            }
            if (iso3 == "DEU") return "D";
            return iso3;
        }
    }
}
