using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Desktop.ApiConsumer;
using Inventec.Desktop.Common.LanguageManager;
using Inventec.Desktop.Common.Theme;
using Inventec.Desktop.EventLog;
using Inventec.Desktop.LocalStorage.LocalData;
using Inventec.Desktop.Common.Modules.Main;
using System;
using System.Windows.Forms;
using System.Drawing;
using Inventec.Desktop.LocalStorage.Location;
using System.Configuration;

namespace Inventec.Desktop.Common.Modules.Login
{
    public partial class frmLogin : DevExpress.XtraEditors.XtraForm
    {
        private Inventec.UC.Login.MainLogin LoginMain = new Inventec.UC.Login.MainLogin();
        UserControl UCLogin;

        public frmLogin()
        {
            try
            {
                InitializeComponent();
                LoadLabelLanguage();
                //Load cau hinh trong file SystemConfig client
                Inventec.Desktop.LocalStorage.ConfigSystem.Load.Init();
                Inventec.Desktop.LocalStorage.ConfigApplication.Load.Init();
                Inventec.UC.Login.UCD.InitUCD DataLogin = SetDataInitUCLogin();
                UCLogin = LoginMain.Init(Inventec.UC.Login.MainLogin.EnumTemplate.TEMPLATE1, DataLogin);
                UCLogin.Dock = DockStyle.Fill;
                this.Controls.Add(UCLogin);
                SetDelegateForUCLogin();
                try
                {
                    this.Icon = Icon.ExtractAssociatedIcon(System.IO.Path.Combine(ApplicationStoreLocation.ApplicationDirectory, ConfigurationSettings.AppSettings["Inventec.Desktop.Icon"]));
                }
                catch (Exception ex)
                {
                    LogSystem.Warn(ex);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        #region Load keys from language
        private void LoadLabelLanguage()
        {
            try
            {
                this.Text = Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMLOGIN_FRM_LOGIN", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmLogin, LanguageManager.LanguageManager.GetCulture());
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }
        #endregion

        #region UCLogin Handler

        private Inventec.UC.Login.UCD.InitUCD SetDataInitUCLogin()
        {
            Inventec.UC.Login.UCD.InitUCD result = null;
            try
            {
                result = new Inventec.UC.Login.UCD.InitUCD(ApiConsumers.SdaConsumer, GlobalVariables.APPLICATION_CODE, RegistryConstant.COMPANY_FOLDER, RegistryConstant.APP_FOLDER);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        private void SetDelegateForUCLogin()
        {
            try
            {
                if (LoginMain.SetDelegateInforLogin(UCLogin, LoginSuccess))
                {
                    //
                }
                if (LoginMain.SetDelegateButtonConfig(UCLogin, ButtonConfigClick))
                {
                    //
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void LoginSuccess(Inventec.UC.Login.UCD.LoginSuccessUCD SuccessData)
        {
            try
            {
                GlobalVariables.isLogouter = true;
                GlobalVariables.IsLostToken = false;

                if (!LanguageManager.LanguageManager.Change((SuccessData.LANGUAGE == LanguageManager.LanguageManager.LanguageVi ? LanguageManager.LanguageManager.LanguageEnum.VI : LanguageManager.LanguageManager.LanguageEnum.EN)))
                    Inventec.Common.Logging.LogSystem.Debug("Set ngon ngu client cho nguoi dung " + SuccessData.LOGINNAME + " dang nhap vao he thong khong thanh cong. Time=" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss fff"));

                LoadLabelLanguage();

                var tokenData = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetTokenData();
                if (tokenData != null) ApiConsumers.SetConsunmer(tokenData.TokenCode);

                //Kiem tra va chon phong lam viec
                ChoiceRoomForSessionLogin();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        ///Kiem tra cau hinh phong lam viec cua tai khoan dang nhap
        ///Neu chua duoc cau hinh phong=> hien thi thong bao
        ///Neu co phong lam viec: 
        ///-- 1. Neu nguoi dung co 1 phong lam viec hoac da cau hinh phong lam viec trong cau hinh phan mem => chon phong lam viec do va vao form main luon
        ///-- 2. Nguoc lai, neu co tu 2 phong lam thi mo form chon phong lam viec
        /// </summary>
        private void ChoiceRoomForSessionLogin()
        {
            try
            {
                //Hide form login
                this.Hide();

                //Hien thi form tai cau hinh
                frmLoadConfigSystem frmLoad = new frmLoadConfigSystem();
                frmLoad.ShowDialog();

                //Khoi tao du lieu menu luu vao ram
                new Base.Menu().Init();

                if (!GlobalVariables.IsLostToken)
                {
                    LoginLog.LoginSuccessLog();

                    LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => GlobalVariables.IsLostToken), GlobalVariables.IsLostToken));
                    //Vao trang chu
                    frmMain fMain = new frmMain();
                    fMain.Init();
                    fMain.ShowDialog();

                    //Show form login
                    // to start new instance of application
                    System.Diagnostics.Process.Start(Application.ExecutablePath);

                    //close this one
                    System.Diagnostics.Process.GetCurrentProcess().Kill();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void ButtonConfigClick()
        {
            try
            {
                //frmSystemConfig fServerConfig = new frmSystemConfig();
                //fServerConfig.ShowDialog();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        #endregion

        void InitTheme()
        {
            try
            {
                if (String.IsNullOrEmpty(DevExpressTheme.THEME_NAME))
                {
                    DevExpressTheme.THEME_NAME = DevExpressConstant.THEME_OFFICE_2013;
                }
                DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(DevExpressTheme.THEME_NAME);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        public void InitToken()
        {
            try
            {
                CommonParam param = new CommonParam();
                //Goi api kiem tra token server
                var tokenData = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.Init(param);
                if (tokenData != null)
                {
                    this.Hide();

                    //Load cau hinh trong file SystemConfig client
                    Inventec.Desktop.LocalStorage.ConfigSystem.Load.Init();

                    LogSystem.Debug("Co du lieu token cua phien lam viec truoc do: " + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => tokenData), tokenData));
                    //Neu da ton tai token va kiem tra trong registry thong tin token hop le thi cap nhat token code cho api consumer
                    ApiConsumers.SetConsunmer(tokenData.TokenCode);
                    if (tokenData.User != null)
                    {
                        ChoiceRoomForSessionLogin();
                    }
                    else
                    {
                        LogSystem.Debug("Khong lay duoc thong tin token cua phien lam viec truoc do");
                        //Neu token khong ton tai hoac khong hop le thi vao dang nhap
                        this.Show();
                        LoadOnFocus();
                    }
                }
                else
                {
                    LogSystem.Debug("Khong co du lieu token cua phien lam viec truoc, nguoi dung vao trang dang nhap");
                    //Neu token khong ton tai hoac khong hop le thi vao dang nhap
                    LoadOnFocus();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        #region Form Events
        private void frmLogin_Load(object sender, EventArgs e)
        {
            try
            {

                GlobalVariables.isLogouter = true;
                GlobalVariables.IsLostToken = false;
                LoadOnFocus();

                Inventec.Common.LocalStorage.SdaConfig.ApiConsumerConfig.SdaConsumer = ApiConsumer.ApiConsumers.SdaConsumer;
                //Load cau hinh Sdaconfig
                Inventec.Common.LocalStorage.SdaConfig.ConfigLoader.Refresh();
                InitTheme();
                InitToken();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                Application.Exit();
                try
                {
                    System.Diagnostics.Process.GetCurrentProcess().Kill();
                }
                catch (Exception ex)
                {
                    LogSystem.Debug("Tat process Inventec.Desktop.exe that bai. ", ex);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }
        #endregion
        
        public void LoadOnFocus()
        {
            try
            {
                LoginMain.SetLoadFocus(UCLogin);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}