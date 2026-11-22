/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2017 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program. If not, see <http://www.gnu.org/licenses/>.
 */
using System;
using System.Linq;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.LocalData;
using Inventec.Common.Adapter;
using Inventec.Common.Logging;
using Inventec.Core;
using SDA.SDO;

namespace HIS.Desktop.Plugins.EnterKskInfomantionVer2.Run
{
    internal static class KskEventLogUtil
    {
        private const string URI_CREATE = "/api/SdaEventLog/Create";
        private const int DESCRIPTION_MAX_LENGTH = 1500;

        internal static void Create(string message)
        {
            try
            {
                if (string.IsNullOrEmpty(message)) return;
                CommonParam param = new CommonParam();
                SdaEventLogSDO data = new SdaEventLogSDO();
                data.Description = message.Length > DESCRIPTION_MAX_LENGTH ? message.Substring(0, DESCRIPTION_MAX_LENGTH) : message;
                data.IsSuccess = true;
                data.Ip = GetLocalIp();
                data.LogginName = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginName();
                data.EventTime = Inventec.Common.DateTime.Get.Now();
                data.AppCode = GlobalVariables.APPLICATION_CODE;
                new BackendAdapter(param).Post<bool>(URI_CREATE, ApiConsumers.SdaConsumer, data, param);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private static string GetLocalIp()
        {
            try
            {
                System.Net.IPAddress address = System.Net.Dns.GetHostAddresses(System.Net.Dns.GetHostName())
                    .LastOrDefault(o => o.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);
                return address == null ? "" : address.ToString();
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return "";
            }
        }
    }
}
