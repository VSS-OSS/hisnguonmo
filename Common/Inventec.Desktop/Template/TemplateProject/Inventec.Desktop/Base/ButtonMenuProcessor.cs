using DevExpress.XtraBars;
using Inventec.Common.Logging;
using Inventec.Desktop.Controls.Session;
using Inventec.Desktop.LocalStorage.LocalData;
using Inventec.Desktop.Common.Token;
using System;
using Inventec.Desktop.LibraryMessage;

namespace Inventec.Desktop.Base
{
    internal class ButtonMenuProcessor
    {
        internal static void MenuItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                if (e.Item.Tag != null && e.Item.Tag is Inventec.Desktop.Common.Modules.Module)
                {
                    Inventec.Desktop.Common.Modules.Module moduleData = e.Item.Tag as Inventec.Desktop.Common.Modules.Module;
                    if (moduleData == null) throw new NullReferenceException("e.Item.Tag (Inventec.Desktop.Common.Modules.Module) is null");
                    if (moduleData.IsPlugin && moduleData.ExtensionInfo != null)
                    {
                        var extenceInstance = PluginInstance.GetPluginInstance(moduleData);
                        if (extenceInstance == null) throw new NullReferenceException("Create extenceInstance (of UserControl) is null");
                        if (extenceInstance != null)
                        {
                            switch (moduleData.ModuleTypeId)
                            {
                                case Inventec.Desktop.Common.Modules.Module.MODULE_TYPE_ID__FORM:
                                    ((System.Windows.Forms.Form)extenceInstance).ShowDialog();
                                    break;
                                case Inventec.Desktop.Common.Modules.Module.MODULE_TYPE_ID__UC:
                                    TabControlBaseProcess.TabCreating(SessionManager.GetTabControlMain(), moduleData.ExtensionInfo.Code, moduleData.text, (System.Windows.Forms.UserControl)extenceInstance, moduleData);
                                    break;
                                default:
                                    TabControlBaseProcess.TabCreating(SessionManager.GetTabControlMain(), moduleData.ExtensionInfo.Code, moduleData.text, (System.Windows.Forms.UserControl)extenceInstance, moduleData);
                                    break;
                            }
                        }
                    }
                    else
                    {
                        switch (moduleData.ModuleCode)
                        {
                            case ModuleCodeConstant.MODULE_LOG_OUT:
                                try
                                {
                                    GlobalVariables.isLogouter = false;
                                    if (Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetUserData() != null && !TokenManager.Logout())
                                        Inventec.Common.Logging.LogSystem.Debug(TabWorker.formClosing);

                                    GlobalVariables.currentModules = null;
                                    SessionManager.GetFormMain().Hide();
                                }
                                catch (Exception ex)
                                {
                                    LogSystem.Warn(ex);
                                }
                                break;
                            default:
                                Inventec.Desktop.Common.Message.MessageManager.Show(MessageUtil.GetMessage(LibraryMessage.Message.Enum.HeThongTBKhongTimThayPluginsCuaChucNangNay));
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
