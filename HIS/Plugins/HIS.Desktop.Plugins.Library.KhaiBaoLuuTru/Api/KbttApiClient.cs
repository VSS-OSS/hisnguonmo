/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2026 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 */
using HIS.Desktop.Plugins.Library.KhaiBaoLuuTru.Config;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace HIS.Desktop.Plugins.Library.KhaiBaoLuuTru.Api
{
    /// <summary>Kết quả gọi API khai báo của Bộ Công an cho 1 bản khai báo.</summary>
    internal class KbttSendResult
    {
        internal bool Success { get; set; }
        internal string Message { get; set; }

        /// <summary>Không kết nối được cổng (từ chối kết nối, quá thời gian chờ, lỗi mạng) — khác lỗi nghiệp vụ Bộ trả về.</summary>
        internal bool IsConnectionError { get; set; }
    }

    /// <summary>
    /// Client API khai báo lưu trú Bộ Công an (tài liệu HD_Tichhop-API-CSLT v1.3):
    /// API 1 lấy token: POST /authorization-service/oauth/token (form username/password/grant-type=api_cslt, Basic API_CSLT);
    /// API 2 làm mới: POST /authorization-service/oauth/refresh-token?refresh_token= (Basic API_C06);
    /// API 4 người nước ngoài: POST /client-service/kbtt/kbtt-3th; API 5 người Việt Nam: POST /client-service/kbtt-vn/kbtt-3th.
    /// Body khai báo là mảng JSON; trả {"code":"200"} khi thành công, lỗi nghiệp vụ trả 400 kèm message dạng "Bản khai báo 1: ...".
    /// </summary>
    internal class KbttApiClient
    {
        private const string TOKEN_PATH = "/authorization-service/oauth/token";
        private const string REFRESH_PATH = "/authorization-service/oauth/refresh-token";
        internal const string PATH_FOREIGN = "/client-service/kbtt/kbtt-3th";
        internal const string PATH_VIETNAM = "/client-service/kbtt-vn/kbtt-3th";
        // Thông tin client công khai trong tài liệu tích hợp của Bộ (không phải tài khoản của viện)
        private const string BASIC_TOKEN = "QVBJX0NTTFQ6aTJuVnhCZEdGcjdqMTNkT3FJ";
        private const string BASIC_REFRESH = "QVBJX0MwNjp4aGhtUWE2eVZJbGZDRHA=";
        // Cổng chậm/treo thì mỗi lần gọi chờ tối đa 20 giây (màn Chuyển vào buồng chờ sau khi lưu, màn danh sách gửi song song)
        private const int HTTP_TIMEOUT_MS = 20000;
        private const int TOKEN_SAFETY_SECONDS = 60;
        // Số kết nối đồng thời tới cổng (mặc định .NET chỉ cho 2 kết nối/địa chỉ)
        internal const int MAX_CONNECTIONS = 5;

        private class TokenInfo
        {
            internal string AccessToken;
            internal string RefreshToken;
            internal DateTime ExpireAt;
        }

        // Token dùng chung trong phiên làm việc, theo địa chỉ + tài khoản
        private static readonly Dictionary<string, TokenInfo> tokenCache = new Dictionary<string, TokenInfo>();
        private static readonly object tokenLock = new object();
        // Nhiều luồng gửi cùng lúc thì chỉ 1 luồng đăng nhập, các luồng khác chờ dùng chung token
        private static readonly object loginLock = new object();

        private readonly KbttConfig config;
        // Lượt gửi này (1 đối tượng client) đã đăng nhập thất bại chưa (đọc/ghi trong loginLock)
        private bool loginFailed;
        private string lastLoginError;
        private bool lastLoginConnectionError;

        static KbttApiClient()
        {
            try { ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; }   // TLS 1.2
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Warn(ex); }
        }

        internal KbttApiClient(KbttConfig config)
        {
            this.config = config;
        }

        /// <summary>Gửi 1 bản khai báo (mảng 1 phần tử) để trạng thái ghi đúng theo từng hồ sơ. Gọi được từ nhiều luồng cùng lúc.</summary>
        internal KbttSendResult Send(string path, object record)
        {
            try
            {
                string authError;
                bool authConnectionError;
                string token = GetToken(false, null, out authError, out authConnectionError);
                if (string.IsNullOrEmpty(token))
                    return Fail(authError ?? "Không đăng nhập được hệ thống khai báo lưu trú Bộ Công an.", authConnectionError);

                string json = JsonConvert.SerializeObject(new List<object> { record });
                byte[] body = new UTF8Encoding(false).GetBytes(json);
                string url = this.config.BaseUrl + path;
                Inventec.Common.Logging.LogSystem.Info("KBTT SEND REQ: url=" + url + "; size=" + body.Length);

                int status;
                string error;
                string resp = HttpSend(url, "POST", body, "application/json; charset=UTF-8", "Bearer " + token, out status, out error);
                if (status == 401)
                {
                    token = GetToken(true, token, out authError, out authConnectionError);
                    if (string.IsNullOrEmpty(token))
                        return Fail(authError ?? "Không đăng nhập lại được hệ thống khai báo lưu trú Bộ Công an.", authConnectionError);
                    resp = HttpSend(url, "POST", body, "application/json; charset=UTF-8", "Bearer " + token, out status, out error);
                }
                Inventec.Common.Logging.LogSystem.Info("KBTT SEND RESP: status=" + status + "; body=" + Truncate(resp));
                if (status == 0)
                    return Fail("Hệ thống khai báo lưu trú Bộ Công an (" + this.config.BaseUrl + ") " + error, true);

                JObject jo = ParseJson(resp);
                string code = jo != null ? (string)jo["code"] : null;
                string message = jo != null ? (string)jo["message"] : null;
                if (status == 200 && (string.IsNullOrEmpty(code) || code == "200" || code == "201"))
                    return new KbttSendResult { Success = true, Message = message };

                if (string.IsNullOrWhiteSpace(message))
                    message = "Bộ Công an trả lỗi HTTP " + status + (string.IsNullOrWhiteSpace(resp) ? "" : ": " + Truncate(resp));
                return Fail(CleanMessage(message));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return Fail("Lỗi gửi khai báo lưu trú: " + ex.Message);
            }
        }

        /// <summary>Gửi 1 bản ghi nên bỏ tiền tố "Bản khai báo 1:" Bộ thêm vào mỗi lỗi.</summary>
        private static string CleanMessage(string message)
        {
            string s = Regex.Replace(message, @"Bản khai báo\s*\d+\s*:\s*", "", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"\s*,\s*[\r\n]+\s*", "; ");
            return s.Trim().TrimEnd(',', ';').Trim();
        }

        /// <param name="forceNew">Bị 401: lấy token mới thay cho <paramref name="rejectedToken"/>.</param>
        /// <param name="rejectedToken">Token vừa bị từ chối; luồng khác đã đổi token rồi thì dùng luôn token mới, không đăng nhập lại.</param>
        private string GetToken(bool forceNew, string rejectedToken, out string authError, out bool authConnectionError)
        {
            authError = null;
            authConnectionError = false;
            string cacheKey = this.config.BaseUrl + "|" + this.config.Username;
            TokenInfo cached = ReadCache(cacheKey);
            if (IsUsable(cached, forceNew, rejectedToken))
                return cached.AccessToken;

            lock (loginLock)
            {
                // Luồng khác vừa đăng nhập xong trong lúc chờ khóa
                cached = ReadCache(cacheKey);
                if (IsUsable(cached, forceNew, rejectedToken))
                    return cached.AccessToken;

                // Lượt gửi này đã đăng nhập thất bại: dùng luôn lỗi đó, không đăng nhập lại
                // (cổng chết thì mỗi lần thử mất vài giây; sai tài khoản thì thử lại vẫn sai)
                if (this.loginFailed)
                {
                    authError = this.lastLoginError;
                    authConnectionError = this.lastLoginConnectionError;
                    return null;
                }

                // Hết hạn: thử làm mới bằng RefreshToken trước, không được thì đăng nhập lại
                TokenInfo info = null;
                if (cached != null && !string.IsNullOrEmpty(cached.RefreshToken))
                    info = Refresh(cached.RefreshToken);
                if (info == null)
                    info = Login(out authError, out authConnectionError);
                if (info == null)
                {
                    this.loginFailed = true;
                    this.lastLoginError = authError;
                    this.lastLoginConnectionError = authConnectionError;
                }

                lock (tokenLock)
                {
                    if (info != null) tokenCache[cacheKey] = info;
                    else tokenCache.Remove(cacheKey);
                }
                return info != null ? info.AccessToken : null;
            }
        }

        private static TokenInfo ReadCache(string cacheKey)
        {
            TokenInfo cached;
            lock (tokenLock)
            {
                tokenCache.TryGetValue(cacheKey, out cached);
            }
            return cached;
        }

        private static bool IsUsable(TokenInfo cached, bool forceNew, string rejectedToken)
        {
            if (cached == null || DateTime.Now >= cached.ExpireAt) return false;
            return !forceNew || cached.AccessToken != rejectedToken;
        }

        private TokenInfo Login(out string authError, out bool authConnectionError)
        {
            authError = null;
            authConnectionError = false;
            try
            {
                string form = "username=" + Uri.EscapeDataString(this.config.Username)
                    + "&password=" + Uri.EscapeDataString(this.config.Password)
                    + "&grant-type=api_cslt";
                string url = this.config.BaseUrl + TOKEN_PATH;
                Inventec.Common.Logging.LogSystem.Info("KBTT LOGIN REQ: url=" + url + "; username=" + this.config.Username + "; password=***");
                int status;
                string error;
                string resp = HttpSend(url, "POST", Encoding.UTF8.GetBytes(form), "application/x-www-form-urlencoded", "Basic " + BASIC_TOKEN, out status, out error);
                if (status == 0)
                {
                    authError = "Hệ thống khai báo lưu trú Bộ Công an (" + this.config.BaseUrl + ") " + error;
                    authConnectionError = true;
                    return null;
                }
                TokenInfo info = ReadToken(resp);
                if (status != 200 || info == null)
                {
                    JObject jo = ParseJson(resp);
                    string message = jo != null ? (string)jo["message"] : Truncate(resp);
                    Inventec.Common.Logging.LogSystem.Warn("KBTT LOGIN FAIL: status=" + status + "; " + Truncate(resp));
                    authError = "Đăng nhập hệ thống khai báo lưu trú Bộ Công an thất bại (HTTP " + status + ")"
                        + (string.IsNullOrWhiteSpace(message) ? "" : ": " + message)
                        + ". Kiểm tra tài khoản cơ sở lưu trú trong cấu hình " + KbttConfig.CONNECTION_INFO_KEY + ".";
                    return null;
                }
                Inventec.Common.Logging.LogSystem.Info("KBTT LOGIN OK: het han " + info.ExpireAt.ToString("dd/MM HH:mm:ss"));
                return info;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                authError = "Đăng nhập hệ thống khai báo lưu trú Bộ Công an lỗi: " + ex.Message;
                return null;
            }
        }

        private TokenInfo Refresh(string refreshToken)
        {
            try
            {
                string url = this.config.BaseUrl + REFRESH_PATH + "?refresh_token=" + Uri.EscapeDataString(refreshToken);
                int status;
                string error;
                string resp = HttpSend(url, "POST", new byte[0], "application/x-www-form-urlencoded", "Basic " + BASIC_REFRESH, out status, out error);
                TokenInfo info = (status == 200) ? ReadToken(resp) : null;
                if (info == null)
                    Inventec.Common.Logging.LogSystem.Info("KBTT REFRESH FAIL: status=" + status + "; " + Truncate(resp ?? error));
                return info;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return null;
            }
        }

        private static TokenInfo ReadToken(string resp)
        {
            JObject jo = ParseJson(resp);
            JObject data = jo != null ? jo["data"] as JObject : null;
            string access = data != null ? (string)data["AccessToken"] : null;
            if (string.IsNullOrEmpty(access)) return null;

            TokenInfo info = new TokenInfo();
            info.AccessToken = access;
            info.RefreshToken = (string)data["RefreshToken"];
            info.ExpireAt = DateTime.Now.AddMinutes(30);
            try
            {
                long exp = data["Exp"] != null ? (long)data["Exp"] : 0;
                if (exp > 0)
                {
                    DateTime expLocal = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(exp).ToLocalTime();
                    info.ExpireAt = expLocal.AddSeconds(-TOKEN_SAFETY_SECONDS);
                }
            }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Warn(ex); }
            return info;
        }

        private static string HttpSend(string url, string method, byte[] body, string contentType, string authorization, out int statusCode, out string error)
        {
            statusCode = 0;
            error = null;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = method;
            request.Accept = "application/json";
            request.ContentType = contentType;
            request.Timeout = HTTP_TIMEOUT_MS;
            request.ReadWriteTimeout = HTTP_TIMEOUT_MS;
            if (request.ServicePoint.ConnectionLimit < MAX_CONNECTIONS)
                request.ServicePoint.ConnectionLimit = MAX_CONNECTIONS;
            if (!string.IsNullOrEmpty(authorization))
                request.Headers.Add("Authorization", authorization);
            try
            {
                request.ContentLength = body.Length;
                using (var stream = request.GetRequestStream())
                    stream.Write(body, 0, body.Length);
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    statusCode = (int)response.StatusCode;
                    return ReadBody(response);
                }
            }
            catch (WebException wex)
            {
                HttpWebResponse errResponse = wex.Response as HttpWebResponse;
                if (errResponse == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("KBTT: khong ket noi duoc " + url + " - " + wex.Message, wex);
                    if (wex.Status == WebExceptionStatus.Timeout)
                        error = "không phản hồi sau " + (HTTP_TIMEOUT_MS / 1000) + " giây";
                    else if (wex.Status == WebExceptionStatus.ConnectFailure || wex.Status == WebExceptionStatus.NameResolutionFailure)
                        error = "không kết nối được máy chủ";
                    else
                        error = "lỗi kết nối: " + wex.Message;
                    return null;
                }
                using (errResponse)
                {
                    statusCode = (int)errResponse.StatusCode;
                    return ReadBody(errResponse);
                }
            }
        }

        private static string ReadBody(HttpWebResponse response)
        {
            try
            {
                using (var stream = response.GetResponseStream())
                {
                    if (stream == null) return null;
                    using (var reader = new System.IO.StreamReader(stream, Encoding.UTF8))
                        return reader.ReadToEnd();
                }
            }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Warn(ex); return null; }
        }

        private static JObject ParseJson(string s)
        {
            try { return string.IsNullOrWhiteSpace(s) ? null : JObject.Parse(s); }
            catch { return null; }
        }

        private static KbttSendResult Fail(string message, bool isConnectionError = false)
        {
            return new KbttSendResult { Success = false, Message = message, IsConnectionError = isConnectionError };
        }

        private static string Truncate(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Trim();
            return (s.Length > 1000) ? s.Substring(0, 1000) : s;
        }
    }
}
