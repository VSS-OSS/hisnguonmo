/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2026 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 */
using HIS.Desktop.LocalStorage.HisConfig;
using System;

namespace HIS.Desktop.Plugins.Library.KhaiBaoLuuTru.Config
{
    /// <summary>
    /// Tài khoản cơ sở lưu trú do Bộ Công an cấp cho bệnh viện (TN-263):
    /// <c>HIS.KBTT.CONNECTION_INFO</c> = TenDangNhap;MatKhau[;DiaChiApi]. Bỏ trống DiaChiApi thì dùng địa chỉ chính thức của Bộ.
    /// Key trống = viện không dùng khai báo lưu trú (ẩn ô tích, ẩn chức năng gửi).
    /// </summary>
    public class KbttConfig
    {
        public const string CONNECTION_INFO_KEY = "HIS.KBTT.CONNECTION_INFO";
        public const string DEFAULT_BASE_URL = "https://api-tbltkbtt.bocongan.gov.vn";

        public string Username { get; set; }
        public string Password { get; set; }
        public string BaseUrl { get; set; }

        public static bool IsConfigured()
        {
            return Get() != null;
        }

        public static KbttConfig Get()
        {
            try
            {
                string value = HisConfigs.Get<string>(CONNECTION_INFO_KEY);
                if (string.IsNullOrWhiteSpace(value)) return null;
                string[] f = value.Split(';');
                if (f.Length < 2 || string.IsNullOrWhiteSpace(f[0]) || string.IsNullOrWhiteSpace(f[1]))
                {
                    Inventec.Common.Logging.LogSystem.Warn("KBTT: key " + CONNECTION_INFO_KEY + " khong hop le, can TenDangNhap;MatKhau[;DiaChiApi]");
                    return null;
                }
                KbttConfig cfg = new KbttConfig();
                cfg.Username = f[0].Trim();
                cfg.Password = f[1].Trim();
                cfg.BaseUrl = (f.Length > 2 && !string.IsNullOrWhiteSpace(f[2])) ? f[2].Trim().TrimEnd('/') : DEFAULT_BASE_URL;
                return cfg;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }
    }
}
