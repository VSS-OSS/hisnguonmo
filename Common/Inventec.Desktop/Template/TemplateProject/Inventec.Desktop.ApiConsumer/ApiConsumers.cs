using Inventec.Desktop.LocalStorage.ConfigSystem;
using Inventec.Desktop.LocalStorage.LocalData;
using System;

namespace Inventec.Desktop.ApiConsumer
{
    public class ApiConsumers
    {
        public static void SetConsunmer(string tokenCode)
        {
            try
            {
                MosConsumer.SetTokenCode(tokenCode);
                SdaConsumer.SetTokenCode(tokenCode);
                SarConsumer.SetTokenCode(tokenCode);
                MrsConsumer.SetTokenCode(tokenCode);
                AcsConsumer.SetTokenCode(tokenCode);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private static Inventec.Common.WebApiClient.ApiConsumer mosConsumer;
        public static Inventec.Common.WebApiClient.ApiConsumer MosConsumer
        {
            get
            {
                if (mosConsumer == null)
                {
                    mosConsumer = new Inventec.Common.WebApiClient.ApiConsumer(ConfigSystems.URI_API_MOS, GlobalVariables.APPLICATION_CODE);
                }
                return mosConsumer;
            }
            set
            {
                mosConsumer = value;
            }
        }

        private static Inventec.Common.WebApiClient.ApiConsumer sdaConsumer;
        public static Inventec.Common.WebApiClient.ApiConsumer SdaConsumer
        {
            get
            {
                if (sdaConsumer == null)
                {
                    sdaConsumer = new Inventec.Common.WebApiClient.ApiConsumer(ConfigSystems.URI_API_SDA, GlobalVariables.APPLICATION_CODE);
                }
                return sdaConsumer;
            }
            set
            {
                sdaConsumer = value;
            }
        }

        private static Inventec.Common.WebApiClient.ApiConsumer acsConsumer;
        public static Inventec.Common.WebApiClient.ApiConsumer AcsConsumer
        {
            get
            {
                if (acsConsumer == null)
                {
                    acsConsumer = new Inventec.Common.WebApiClient.ApiConsumer(ConfigSystems.URI_API_ACS, GlobalVariables.APPLICATION_CODE);
                }
                return acsConsumer;
            }
            set
            {
                acsConsumer = value;
            }
        }

        private static Inventec.Common.WebApiClient.ApiConsumer sarConsumer;
        public static Inventec.Common.WebApiClient.ApiConsumer SarConsumer
        {
            get
            {
                if (sarConsumer == null)
                {
                    sarConsumer = new Inventec.Common.WebApiClient.ApiConsumer(ConfigSystems.URI_API_SAR, GlobalVariables.APPLICATION_CODE);
                }
                return sarConsumer;
            }
            set
            {
                sarConsumer = value;
            }
        }

        private static Inventec.Common.WebApiClient.ApiConsumer mrsConsumer;
        public static Inventec.Common.WebApiClient.ApiConsumer MrsConsumer
        {
            get
            {
                if (mrsConsumer == null)
                {
                    mrsConsumer = new Inventec.Common.WebApiClient.ApiConsumer(ConfigSystems.URI_API_MRS, GlobalVariables.APPLICATION_CODE);
                }
                return mrsConsumer;
            }
            set
            {
                mrsConsumer = value;
            }
        }
    }
}
