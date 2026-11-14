using Inventec.Common.XmlConfig;
using Inventec.Desktop.Common.LanguageManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventec.Desktop.LocalStorage.ConfigSystem
{
    public class Load
    {
        public static void Init()
        {
            XmlApplicationConfig ApplicationConfig = null;
            string filePath = new Uri(System.Reflection.Assembly.GetExecutingAssembly().CodeBase).LocalPath;
            string pathXmlFileConfig = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(filePath), @"ConfigSystem.xml");
            string lang = (LanguageManager.GetLanguage() == LanguageManager.GetLanguageVi() ? "Vi" : "En");
            ApplicationConfig = new Inventec.Common.XmlConfig.XmlApplicationConfig(pathXmlFileConfig, lang);
            if (ApplicationConfig != null)
            {
                try
                {
                    ConfigSystems.URI_API_MOS = (ApplicationConfig.GetKeyValue(Keys.EXE_CONFIG_KEY__MOS_BASE_URI) ?? "").ToString();
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Debug("Khong tim thay key uri resource server FIN. " + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => Keys.EXE_CONFIG_KEY__MOS_BASE_URI), Keys.EXE_CONFIG_KEY__MOS_BASE_URI));
                }
                try
                {
                    ConfigSystems.URI_API_SDA = (ApplicationConfig.GetKeyValue(Keys.EXE_CONFIG_KEY__SDA_BASE_URI) ?? "").ToString();
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Debug("Khong tim thay key uri resource server SDA. " + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => Keys.EXE_CONFIG_KEY__SDA_BASE_URI), Keys.EXE_CONFIG_KEY__SDA_BASE_URI));
                }
                try
                {
                    ConfigSystems.URI_API_SAR = (ApplicationConfig.GetKeyValue(Keys.EXE_CONFIG_KEY__SAR_BASE_URI) ?? "").ToString();
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Debug("Khong tim thay key uri resource server SAR. " + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => Keys.EXE_CONFIG_KEY__SAR_BASE_URI), Keys.EXE_CONFIG_KEY__SAR_BASE_URI));
                }
                try
                {
                    ConfigSystems.URI_API_MRS = (ApplicationConfig.GetKeyValue(Keys.EXE_CONFIG_KEY__MRS_BASE_URI) ?? "").ToString();
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Debug("Khong tim thay key uri resource server MRS. " + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => Keys.EXE_CONFIG_KEY__MRS_BASE_URI), Keys.EXE_CONFIG_KEY__MRS_BASE_URI));
                }
                try
                {
                    ConfigSystems.URI_API_ACS = (ApplicationConfig.GetKeyValue(Keys.EXE_CONFIG_KEY__ACS_BASE_URI) ?? "").ToString();
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Debug("Khong tim thay key uri resource server ACS. " + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => Keys.EXE_CONFIG_KEY__ACS_BASE_URI), Keys.EXE_CONFIG_KEY__ACS_BASE_URI));
                }
                try
                {
                    ConfigSystems.URI_API_FSS = (ApplicationConfig.GetKeyValue(Keys.EXE_CONFIG_KEY__FSS_BASE_URI) ?? "").ToString();
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Debug("Khong tim thay key uri resource server FSS. " + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => Keys.EXE_CONFIG_KEY__FSS_BASE_URI), Keys.EXE_CONFIG_KEY__FSS_BASE_URI));
                }
            }
        }
    }
}
