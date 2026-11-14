using Inventec.Core;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventec.Desktop.LocalStorage.BackendData
{
    class GetData : BusinessBase, IGetDataT
    {
        internal GetData(CommonParam param)
            : base(param)
        {
        }

        object IGetDataT.Execute<T>()
        {
            object result = null;
            try
            {
                Type type = typeof(T);
                IGetData behavior = GetDataBehaviorFactory.MakeIGetList(param, type);
                result = behavior != null ? (List<T>)System.Convert.ChangeType(behavior.Run(), typeof(List<T>)) : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
