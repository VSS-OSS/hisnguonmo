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
    class HeinMediOrgGetListBehavior : BusinessBase, IGetData
    {
        internal HeinMediOrgGetListBehavior(CommonParam param)
            : base(param)
        {
        }

        object IGetData.Run()
        {
            try
            {
                return MOS.LibraryHein.Bhyt.HeinMediOrg.HeinMediOrgStore.Get();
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
