using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.ApiConsumer;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventec.Desktop.LocalStorage.BackendData.Get
{
    class HisTranPatiFormGetListBehavior : BusinessBase, IGetData
    {
        HisTranPatiFormFilter entity;
        internal HisTranPatiFormGetListBehavior(CommonParam param, HisTranPatiFormFilter filter)
            : base(param)
        {
            this.entity = filter;
        }

        object IGetData.Run()
        {
            try
            {
                return new BackendAdapter(param).Get<List<MOS.EFMODEL.DataModels.HIS_TRAN_PATI_FORM>>(HisRequestUriStore.HIS_TRAN_PATI_FORM_GET, ApiConsumers.MosConsumer, entity, param);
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
