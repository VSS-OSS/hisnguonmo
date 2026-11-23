using HIS.Desktop.Common;
using Inventec.Core;
using Inventec.Desktop.Common.Modules;
using Inventec.Desktop.Core;
using Inventec.Desktop.Core.Tools;
using System;

namespace HIS.Desktop.Plugins.TreatmentOutPaper.TreatmentOutPaper
{
    class TreatmentOutPaperBehavior : Tool<IDesktopToolContext>, ITreatmentOutPaper
    {
        object[] entity;
        CommonParam param;

        internal TreatmentOutPaperBehavior(CommonParam param, object[] filter)
            : base()
        {
            this.param = param;
            this.entity = filter;
        }

        object ITreatmentOutPaper.Run()
        {
            try
            {
                Module moduleData = null;
                long treatmentId = 0;
                DelegateRefreshData delegateRefresh = null;
                if (entity != null)
                {
                    for (int i = 0; i < entity.Length; i++)
                    {
                        if (entity[i] is Module) moduleData = (Module)entity[i];
                        else if (entity[i] is long) treatmentId = (long)entity[i];
                        else if (entity[i] is DelegateRefreshData) delegateRefresh = (DelegateRefreshData)entity[i];
                    }
                }
                if (treatmentId <= 0)
                {
                    Inventec.Common.Logging.LogSystem.Warn("TreatmentOutPaper: khong co treatmentId trong tham so dau vao");
                    return null;
                }
                // Only system administrators (HIS_EMPLOYEE.IS_ADMIN = 1) may use the discharge paper screen.
                string loginName = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginName();
                if (!HIS.Desktop.IsAdmin.CheckLoginAdmin.IsAdmin(loginName))
                {
                    Inventec.Common.Logging.LogSystem.Warn("TreatmentOutPaper: tai khoan khong phai quan tri he thong. loginName=" + loginName);
                    DevExpress.XtraEditors.XtraMessageBox.Show(Resources.ResourceMessage.ChiQuanTriHeThong,
                        HIS.Desktop.LibraryMessage.MessageUtil.GetMessage(HIS.Desktop.LibraryMessage.Message.Enum.TieuDeCuaSoThongBaoLaThongBao),
                        System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                    return null;
                }
                return new frmTreatmentOutPaper(moduleData, treatmentId, delegateRefresh);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (param != null) param.HasException = true;
                return null;
            }
        }
    }
}
