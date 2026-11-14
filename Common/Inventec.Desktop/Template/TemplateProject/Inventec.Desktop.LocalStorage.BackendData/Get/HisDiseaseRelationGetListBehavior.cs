using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.ApiConsumer;
using Inventec.Desktop.LocalStorage.BackendData.ADO;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventec.Desktop.LocalStorage.BackendData.Get
{
    class HisDiseaseRelationGetListBehavior : BusinessBase, IGetData
    {
        HisDiseaseRelationFilter entity;
        internal HisDiseaseRelationGetListBehavior(CommonParam param, HisDiseaseRelationFilter filter)
            : base(param)
        {
            this.entity = filter;
        }

        object IGetData.Run()
        {
            try
            {
                var diseaseRelations = new BackendAdapter(param).Get<List<DiseaseRelationADO>>(HisRequestUriStore.HIS_DISEASE_RELATION_GET, ApiConsumers.MosConsumer, entity, param);
                if (diseaseRelations != null)
                {
                    foreach (var item in diseaseRelations)
                    {
                        item.DISEASE_RELATION_ID = item.ID;
                        item.ID = 0;
                    }
                }
                return diseaseRelations;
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
