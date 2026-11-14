using ACS.Filter;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.ApiConsumer;
using SDA.Filter;
using System;
using System.Collections.Generic;

namespace Inventec.Desktop.LocalStorage.BackendData
{
    public static class BackendDataWorker
    {
        private static Dictionary<Type, object> dic = new Dictionary<Type, object>();
        private static Object thisLock = new Object();

        public static List<T> Get<T>() where T : class
        {
            object result = null;
            try
            {
                Type type = typeof(T);
                lock (thisLock)
                {
                    if (!dic.TryGetValue(type, out result))
                    {
                        result = GetDataByType<T>();
                        dic.Add(type, result);
                    }
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return (List<T>)result;
        }

        static object GetDataByType<T>()
        {
            CommonParam param = new CommonParam();
            IGetDataT delegacy = new GetData(param);
            return delegacy.Execute<T>();
        }
    }
}
