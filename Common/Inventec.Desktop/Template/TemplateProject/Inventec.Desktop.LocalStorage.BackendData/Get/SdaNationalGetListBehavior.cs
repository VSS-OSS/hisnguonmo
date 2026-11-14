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
    class SdaNationalGetListBehavior : BusinessBase, IGetData
    {
        SdaNationalFilter entity;
        internal SdaNationalGetListBehavior(CommonParam param, SdaNationalFilter filter)
            : base(param)
        {
            this.entity = filter;
        }

        object IGetData.Run()
        {
            try
            {
                return new BackendAdapter(param).Get<List<SDA.EFMODEL.DataModels.SDA_NATIONAL>>(SdaRequestUriStore.SDA_NATIONAL_GET, ApiConsumers.SdaConsumer, entity, param);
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
