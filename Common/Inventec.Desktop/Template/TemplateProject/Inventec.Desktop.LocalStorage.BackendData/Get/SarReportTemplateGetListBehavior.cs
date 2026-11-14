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
    class SarReportTemplateGetListBehavior : BusinessBase, IGetData
    {
        SarReportTemplateFilter entity;
        internal SarReportTemplateGetListBehavior(CommonParam param, SarReportTemplateFilter filter)
            : base(param)
        {
            this.entity = filter;
        }

        object IGetData.Run()
        {
            try
            {
                return new BackendAdapter(param).Get<List<SAR.EFMODEL.DataModels.SAR_REPORT_TEMPLATE>>(SarRequestUriStore.SAR_REPORT_TEMPLATE_GET, ApiConsumers.SarConsumer, entity, param);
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
