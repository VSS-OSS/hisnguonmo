using Inventec.Common.Logging;
using System;
using System.Resources;

namespace Inventec.Desktop.Base
{
    class ResouceManager
    {
        internal static void InitResourceLanguageManager()
        {
            try
            {
                Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmLogin = new ResourceManager("Inventec.Desktop.Resources.Lang", typeof(Inventec.Desktop.Common.Modules.Login.frmLogin).Assembly);
                Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain = new ResourceManager("Inventec.Desktop.Resources.Lang", typeof(Inventec.Desktop.Common.Modules.Main.frmMain).Assembly);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }
    }
}
