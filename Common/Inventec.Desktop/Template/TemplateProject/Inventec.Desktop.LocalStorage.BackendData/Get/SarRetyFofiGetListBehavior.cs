using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.ApiConsumer;
using SAR.EFMODEL.DataModels;
using SAR.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventec.Desktop.LocalStorage.BackendData.Get
{
    class SarRetyFofiGetListBehavior : BusinessBase, IGetData
    {
        SarRetyFofiViewFilter entity;
        internal SarRetyFofiGetListBehavior(CommonParam param, SarRetyFofiViewFilter filter)
            : base(param)
        {
            this.entity = filter;
        }

        object IGetData.Run()
        {
            try
            {
                return new BackendAdapter(param).Get<List<SAR.EFMODEL.DataModels.V_SAR_RETY_FOFI>>(SarRequestUriStore.SAR_RETY_FOFI_GETVIEW, ApiConsumers.SarConsumer, entity, param);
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
