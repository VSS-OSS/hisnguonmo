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
    class HisMedicineTypeAcinGetListBehavior : BusinessBase, IGetData
    {
        HisMedicineTypeAcinViewFilter entity;
        internal HisMedicineTypeAcinGetListBehavior(CommonParam param, HisMedicineTypeAcinViewFilter filter)
            : base(param)
        {
            this.entity = filter;
        }

        object IGetData.Run()
        {
            try
            {
                return new BackendAdapter(param).Get<List<MOS.EFMODEL.DataModels.V_HIS_MEDICINE_TYPE_ACIN>>(HisRequestUriStore.HIS_MEDICINE_TYPE_ACIN_GETVIEW, ApiConsumers.MosConsumer, entity, param);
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
