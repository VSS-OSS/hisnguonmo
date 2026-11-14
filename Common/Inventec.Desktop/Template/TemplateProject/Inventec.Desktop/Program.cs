using AutoMapper;
using DevExpress.Skins;
using DevExpress.UserSkins;
using Inventec.Common.Logging;
using Inventec.Desktop.Base;
using Inventec.Desktop.Core;
using Inventec.Desktop.Common.LanguageManager;
using Inventec.Desktop.Common.Message;
using Inventec.Desktop.Utilities;
using System;
using System.Windows.Forms;

namespace Inventec.Desktop
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //Always at least try to let our application code handle the exception.
            //Setting this to "catch" means the Application.ThreadException event
            //will fire first, essentially causing the app to crash right away and shut down.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);

            Platform.PluginManager.PluginLoaded += new EventHandler<PluginLoadedEventArgs>(OnPluginProgress);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            log4net.Config.DOMConfigurator.Configure();

            try
            {
                Mapper.AssertConfigurationIsValid();//Check mapper

                MessageBoxManager.Register(); //Dang ky su dung
                LanguageManager.Init();

                OfficeSkins.Register();
                BonusSkins.Register();
                SkinManager.EnableFormSkins();

                Inventec.Desktop.Base.ResouceManager.InitResourceLanguageManager();

                LogSystem.Info("Application_Start. Time=" + DateTime.Now.ToString("yyyyMMddhhmmss"));
            }
            catch (Exception ex)
            {
                LogSystem.Info("Application_Start error. Message=" + ex.Message + ". Time=" + DateTime.Now.ToString("yyyyMMddhhmmss"));
            }
            Application.Run(new Inventec.Desktop.Common.Modules.Login.frmLogin());
        }

        private static void OnPluginProgress(object sender, PluginLoadedEventArgs e)
        {
            Platform.CheckForNullReference(e, "e");
#if !MONO
            //SplashScreenManager.SetStatus(e.Message);

            if (e.PluginAssembly != null)
            {
                //SplashScreenManager.AddAssemblyIcon(e.PluginAssembly);
            }
#endif
        }
    }
}
