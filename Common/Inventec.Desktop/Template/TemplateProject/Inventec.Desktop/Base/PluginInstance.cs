using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Desktop.ApiConsumer;
using Inventec.Desktop.Core;
using Inventec.Desktop.LocalStorage.LocalData;
using System;
using System.Collections.Generic;

namespace Inventec.Desktop.Base
{
    class PluginInstance
    {
        internal static object GetPluginInstance(Inventec.Desktop.Common.Modules.Module moduleData)
        {
            object extenceInstance = null;
            try
            {
                var asm = moduleData.PluginInfo.AssemblyResolve;
                if (asm != null)
                {
                    Type type = asm.GetType(moduleData.ExtensionInfo.FormalName);
                    if (type != null)
                    {
                        var obj = Activator.CreateInstance(type) as IDesktopRoot;
                        if (obj != null)
                        {
                            List<object> lst = new List<object>();
                            AddItemIntoListArg(asm, ref lst);
                            extenceInstance = obj.Run(lst.ToArray());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }

            return extenceInstance;
        }

        static void AddItemIntoListArg(System.Reflection.Assembly asm, ref List<object> lst)
        {
            //TODO
            if (asm.FullName.Contains("Inventec.Desktop.Plugins.ConfigApplication"))
            {
                lst.Add((Inventec.UC.ConfigApplication.Refesh)RefeshDataConfigApplication);
            }
            else if (asm.FullName.Contains("Inventec.Desktop.Plugins.ChangePassword"))
            {
                lst.Add(ApiConsumers.SdaConsumer);
                lst.Add((Inventec.UC.ChangePassword.HasExceptionApi)HasExceptionApi);
                lst.Add("APP.ico");
            }
            else if (asm.FullName.Contains("Inventec.Desktop.Plugins.EventLog"))
            {
                lst.Add(ApiConsumers.SdaConsumer);
                lst.Add((Inventec.UC.EventLogControl.ProcessHasException)HasExceptionApi);
                lst.Add(GlobalVariables.NumPageSize);
            }
        }

        static void RefeshDataConfigApplication()
        {
            try
            {
                Inventec.Desktop.LocalStorage.ConfigApplication.Load.Init();
                var formMain = (Inventec.Desktop.Common.Modules.Main.frmMain)Inventec.Desktop.Controls.Session.SessionManager.GetFormMain();
                if (formMain != null)
                {
                    formMain.ResetAllTabpageToDefault();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        static void HasExceptionApi(CommonParam param)
        {
            Inventec.Desktop.Controls.Session.SessionManager.ProcessTokenLost(param);
        }
    }
}
