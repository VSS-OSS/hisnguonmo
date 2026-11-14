using DevExpress.Utils;
using Inventec.Core;
using Inventec.Desktop.LibraryMessage;
using System;

namespace Inventec.Desktop.MessageBox
{
    public class MessageManager
    {
        public static void Show(CommonParam param, bool? success)
        {
            try
            {
                if (success.HasValue)
                    MessageUtil.SetResultParam(param, success.Value);
                string message = MessageUtil.GetMessageAlert(param);
                if (!String.IsNullOrEmpty(message))
                    DevExpress.XtraEditors.XtraMessageBox.Show(message, MessageUtil.GetMessage(Inventec.Desktop.LibraryMessage.Message.Enum.TieuDeCuaSoThongBaoLaThongBao), DefaultBoolean.True);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        public static void Show(string message)
        {
            try
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(message, MessageUtil.GetMessage(Inventec.Desktop.LibraryMessage.Message.Enum.TieuDeCuaSoThongBaoLaThongBao), DefaultBoolean.True);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
