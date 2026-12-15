using ACS.SDO;
using HIS.Desktop.ApiConsumer;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.LanguageManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HIS.Desktop.Modules.Login
{
    /// <summary>
    /// TN-357: limit one login session per machine for accounts having the roles configured
    /// in HIS.Desktop.SingleSessionPerMachine.RoleCodes (independent of HIS.Desktop.IsUsingSingleSession).
    /// </summary>
    public partial class frmLogin
    {
        /// <summary>
        /// Returns true when the login may continue into HIS.
        /// Returns false when the user refused to revoke other sessions, or checking/revoking failed
        /// (caller logs out the new session and stays at the login screen).
        /// </summary>
        private bool CheckSingleSessionPerMachine(Inventec.Token.Core.TokenData tokenData)
        {
            bool result = true;
            try
            {
                if (!IsSingleSessionPerMachineAccount(tokenData))
                    return true;

                CommonParam param = new CommonParam();
                List<AcsCredentialTrackingSDO> otherSessions = new BackendAdapter(param).Get<List<AcsCredentialTrackingSDO>>(AcsRequestUriStore.ACS_TOKEN__GET_OTHER_SESSION_IN_MACHINE, ApiConsumers.AcsConsumer, null, param);
                if (otherSessions == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("CheckSingleSessionPerMachine: goi API lay phien khac tren may that bai." + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param));
                    ShowSingleSessionMessage("frmLogin.SingleSessionPerMachine.CheckFail", param);
                    return false;
                }
                if (!otherSessions.Any())
                    return true;

                Inventec.Common.Logging.LogSystem.Info("CheckSingleSessionPerMachine: may " + Environment.MachineName + " dang co " + otherSessions.Count + " phien khac. Tai khoan dang nhap: " + tokenData.User.LoginName);
                string confirm = String.Format(GetLoginLang("frmLogin.SingleSessionPerMachine.Confirm"), BuildSessionLines(otherSessions));
                if (DevExpress.XtraEditors.XtraMessageBox.Show(confirm, HIS.Desktop.LibraryMessage.MessageUtil.GetMessage(LibraryMessage.Message.Enum.TieuDeCuaSoThongBaoLaCanhBao), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                {
                    Inventec.Common.Logging.LogSystem.Info("CheckSingleSessionPerMachine: nguoi dung chon Khong, giu cac phien khac.");
                    return false;
                }

                param = new CommonParam();
                bool removed = new BackendAdapter(param).Post<bool>(AcsRequestUriStore.ACS_TOKEN__REMOVE_OTHER_SESSION_IN_MACHINE, ApiConsumers.AcsConsumer, null, param);
                if (!removed)
                {
                    Inventec.Common.Logging.LogSystem.Error("CheckSingleSessionPerMachine: thu hoi phien khac tren may that bai." + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param));
                    ShowSingleSessionMessage("frmLogin.SingleSessionPerMachine.RemoveFail", param);
                    return false;
                }
                Inventec.Common.Logging.LogSystem.Info("CheckSingleSessionPerMachine: da thu hoi " + otherSessions.Count + " phien khac tren may.");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                ShowSingleSessionMessage("frmLogin.SingleSessionPerMachine.CheckFail", null);
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Account is limited when its RoleDatas (including inherited roles) contain a role code in the config key.
        /// Empty config: not applied.
        /// </summary>
        private bool IsSingleSessionPerMachineAccount(Inventec.Token.Core.TokenData tokenData)
        {
            try
            {
                HIS.Desktop.LocalStorage.HisConfig.ConfigLoader.Refresh();
                string roleCodes = HIS.Desktop.LocalStorage.HisConfig.HisConfigs.Get<string>(HisConfigKeys.CONFIG_KEY__SingleSessionPerMachine_RoleCodes);
                if (String.IsNullOrWhiteSpace(roleCodes))
                    return false;
                if (tokenData == null || tokenData.RoleDatas == null || !tokenData.RoleDatas.Any())
                    return false;

                string wrapped = ";" + roleCodes.Replace(" ", "") + ";";
                bool result = tokenData.RoleDatas.Any(o => !String.IsNullOrWhiteSpace(o.RoleCode) && wrapped.Contains(";" + o.RoleCode.Trim() + ";"));
                Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => roleCodes), roleCodes) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => result), result));
                return result;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return false;
            }
        }

        private string BuildSessionLines(List<AcsCredentialTrackingSDO> sessions)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                string lineFormat = GetLoginLang("frmLogin.SingleSessionPerMachine.SessionLine");
                foreach (var session in sessions)
                {
                    if (sb.Length > 0) sb.Append(Environment.NewLine);
                    sb.Append(String.Format(lineFormat, session.LoginName, session.UserName, session.LoginTime.ToString("dd/MM/yyyy HH:mm:ss")));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return sb.ToString();
        }

        private void ShowSingleSessionMessage(string key, CommonParam param)
        {
            try
            {
                string message = GetLoginLang(key);
                string detail = (param != null) ? param.GetMessage() : null;
                if (!String.IsNullOrWhiteSpace(detail))
                    message += Environment.NewLine + detail;
                DevExpress.XtraEditors.XtraMessageBox.Show(message, HIS.Desktop.LibraryMessage.MessageUtil.GetMessage(LibraryMessage.Message.Enum.TieuDeCuaSoThongBaoLaThongBao));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private string GetLoginLang(string key)
        {
            try
            {
                return Inventec.Common.Resource.Get.Value(key, HIS.Desktop.Resources.ResourceLanguageManager.LanguageFrmLogin, LanguageManager.GetCulture());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return "";
            }
        }
    }
}
