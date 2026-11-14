using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.ApiConsumer;
using SDA.EFMODEL.DataModels;
using SDA.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventec.Desktop.LocalStorage.BackendData.Get
{
    class SdaProvinceGetListBehavior : BusinessBase, IGetData
    {
        SdaProvinceViewFilter entity;
        internal SdaProvinceGetListBehavior(CommonParam param, SdaProvinceViewFilter filter)
            : base(param)
        {
            this.entity = filter;
        }

        object IGetData.Run()
        {
            try
            {
                return new BackendAdapter(param).Get<List<SDA.EFMODEL.DataModels.V_SDA_PROVINCE>>(SdaRequestUriStore.SDA_PROVINCE_GETVIEW, ApiConsumers.SdaConsumer, entity, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
