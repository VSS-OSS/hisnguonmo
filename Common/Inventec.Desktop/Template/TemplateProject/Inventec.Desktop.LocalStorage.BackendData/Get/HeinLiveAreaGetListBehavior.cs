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
    class HeinLiveAreaGetListBehavior : BusinessBase, IGetData
    {
        internal HeinLiveAreaGetListBehavior(CommonParam param)
            : base(param)
        {
        }

        object IGetData.Run()
        {
            try
            {
                return MOS.LibraryHein.Bhyt.HeinLiveArea.HeinLiveAreaStore.Get();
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
