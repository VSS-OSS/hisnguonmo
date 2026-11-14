using Inventec.Core;
using Inventec.Desktop.Common;
using Inventec.Desktop.Core;
using Inventec.Desktop.Common.Modules;
using Inventec.Desktop.Plugins.Dashboard.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventec.Desktop.Plugins.Dashboard
{
    [ExtensionOf(typeof(DesktopRootExtensionPoint),
       "MODULE_WORKING_TABLE",
       "Bàn làm việc",
       "Common",
       0,
       "A",
       Module.MODULE_TYPE_ID__UC,
       true,
       true)
    ]
    public class CrateTypeProcessor : BusinessBase, IDesktopRoot
    {
        public CrateTypeProcessor()
            : base()
        {

        }
        public CrateTypeProcessor(CommonParam param)
            : base(param)
        {

        }

        public object Run(object[] args)
        {
            CommonParam param = new CommonParam();
            UserControl result = null;
            try
            {
                IDashboard behavior = DashboardFactory.MakeICrateType(param, null);
                result = behavior != null ? (UserControl)(behavior.Run()) : null;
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
