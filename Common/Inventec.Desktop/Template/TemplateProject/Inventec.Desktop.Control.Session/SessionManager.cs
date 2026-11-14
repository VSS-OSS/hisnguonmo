using DevExpress.XtraTab;
using Inventec.Core;
using Inventec.Desktop.Controls;
using Inventec.Desktop.LibraryMessage;
using Inventec.Desktop.LocalStorage.LocalData;
using Inventec.Desktop.Common.Message;
using Inventec.Desktop.Common.Token;
using System;
using System.Reflection;
using System.Windows.Forms;

namespace Inventec.Desktop.Controls.Session
{
    public class SessionManager
    {
        const string frmLoginName = "frmLogin";
        const string frmMainName = "frmMain";
        const int timeWatingForError = 3000;
        static DevExpress.Utils.WaitDialogForm waitLoad = null;

        public static void ProcessTokenLost(CommonParam param)
        {
            try
            {
                if (param.HasException)
                {
                    GlobalVariables.isLogouter = false;
                    if (!GlobalVariables.IsLostToken)
                    {
                        WaitingManager.Show();
                        System.Threading.Thread.Sleep(timeWatingForError);

                        if (Application.OpenForms != null && Application.OpenForms.Count > 0)
                        {
                            for (int i = 0; i < Application.OpenForms.Count; i++)
                            {
                                Form f = Application.OpenForms[i];
                                if (f.Name != frmLoginName)
                                    f.Hide();
                            }

                            for (int i = 0; i < Application.OpenForms.Count; i++)
                            {
                                Form f = Application.OpenForms[i];
                                if (f.Name == frmLoginName)
                                {
                                    f.Show();
                                    f.Activate();
                                    f.Focus();
                                    try
                                    {
                                        Type classType = f.GetType();
                                        MethodInfo methodInfo = classType.GetMethod("LoadOnFocus");
                                        methodInfo.Invoke(f, null);
                                    }
                                    catch { }
                                }
                            }

                            if (Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetTokenData() != null && !TokenManager.Logout())
                                Inventec.Common.Logging.LogSystem.Warn("ProcessHasException: goi api logout that bai.");
                        }

                        WaitingManager.Hide();
                    }
                    GlobalVariables.IsLostToken = true;

                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn("ProcessHasException fail.", ex);
                WaitingManager.Hide();
            }
        }

        public static Form GetFormMain()
        {
            try
            {
                if (Application.OpenForms != null && Application.OpenForms.Count > 0)
                {
                    for (int i = 0; i < Application.OpenForms.Count; i++)
                    {
                        Form f = Application.OpenForms[i];
                        if (f.Name == frmMainName)
                        {
                            return f;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn("GetFormMain fail.", ex);
            }
            return null;
        }

        public static XtraTabControl GetTabControlMain()
        {
            return (XtraTabControl)(ControlWorker.GetControlByNameInParentControl("tabControlMain", GetFormMain()));
        }

        public static Form GetFormLogin()
        {
            try
            {
                if (Application.OpenForms != null && Application.OpenForms.Count > 0)
                {
                    for (int i = 0; i < Application.OpenForms.Count; i++)
                    {
                        Form f = Application.OpenForms[i];
                        if (f.Name == frmLoginName)
                        {
                            return (Form)f;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn("GetFormLogin fail.", ex);
            }
            return null;
        }
    }
}
