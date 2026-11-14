using DevExpress.Utils;
using DevExpress.XtraSplashScreen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventec.Desktop.MessageBox
{
    public class WaitingManager
    {
        public static void Show()
        {
            try
            {
                Hide();
                SplashScreenManager.ShowForm(typeof(frmWaitForm));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        public static void Show(Form formParent)
        {
            try
            {
                Hide();
                SplashScreenManager.ShowForm(formParent, typeof(frmWaitForm));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        public static void Hide()
        {
            try
            {
                SplashScreenManager.CloseForm(false);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
