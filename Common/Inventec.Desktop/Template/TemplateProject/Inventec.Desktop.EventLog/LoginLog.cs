using Inventec.Desktop.LocalStorage.LocalData;
using System;

namespace Inventec.Desktop.EventLog
{
    public class LoginLog
    {
        public static void LoginSuccessLog()
        {
            try
            {
                string message = String.Format(EventLogUtil.SetLog(His.EventLog.Message.Enum.DangNhap), Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginAddress());
                His.EventLog.Logger.Log(GlobalVariables.APPLICATION_CODE, Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginName(), message, Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginAddress());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
