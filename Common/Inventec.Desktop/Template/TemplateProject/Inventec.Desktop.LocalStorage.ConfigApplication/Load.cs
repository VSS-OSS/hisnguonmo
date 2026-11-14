using Inventec.Common.Logging;
using Inventec.Common.XmlConfig;
using Inventec.Desktop.Common.LanguageManager;
using System;

namespace Inventec.Desktop.LocalStorage.ConfigApplication
{
    public class Load
    {
        #region Variable
        static XmlApplicationConfig applicationConfig;
        #endregion

        #region Default value
        internal const int DEFAULT_NUM_PAGESIZE = 100;

        #endregion

        public static void Init()
        {
            try
            {
                string filePath = new Uri(System.Reflection.Assembly.GetExecutingAssembly().CodeBase).LocalPath;
                string pathXmlFileConfig = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(filePath), @"ConfigApplication.xml");
                string lang = (LanguageManager.GetLanguage() == LanguageManager.GetLanguageVi() ? "Vi" : "En");
                applicationConfig = new Inventec.Common.XmlConfig.XmlApplicationConfig(pathXmlFileConfig, lang);
                if (applicationConfig != null)
                {
                    ConfigApplications.NumPageSize = GetLongConfigApplication(Keys.CONFIG_KEY__NUM_PAGESIZE);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        #region Utils
        static long GetLongConfigApplication(string key)
        {
            try
            {
                return Inventec.Common.TypeConvert.Parse.ToInt64(GetStringConfigApplication(key));
            }
            catch (Exception ex)
            {
                LogSystem.Warn(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => key), key), ex);
            }
            return 0;
        }

        static decimal GetDecimalConfigApplication(string key)
        {
            try
            {
                return Inventec.Common.TypeConvert.Parse.ToDecimal(GetStringConfigApplication(key));
            }
            catch (Exception ex)
            {
                LogSystem.Warn(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => key), key), ex);
            }
            return 0;
        }

        static int GetIntConfigApplication(string key)
        {
            try
            {
                return Inventec.Common.TypeConvert.Parse.ToInt32(GetStringConfigApplication(key));
            }
            catch (Exception ex)
            {
                LogSystem.Warn(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => key), key), ex);
            }
            return 0;
        }

        static string GetStringConfigApplication(string key)
        {
            try
            {
                if (applicationConfig == null)
                {
                    throw new ArgumentNullException("Khong khoi tao doi tuong applicationConfig.");
                }
                return (applicationConfig.GetKeyValue(key) ?? "").ToString();
            }
            catch (Exception ex)
            {
                LogSystem.Warn(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => key), key), ex);
            }
            return "";
        }
        #endregion

    }
}
