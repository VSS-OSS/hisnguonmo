using System.Collections.Generic;
using System.Linq;
using LIS.Desktop.Plugins.SampleInfo.ADO;

namespace LIS.Desktop.Plugins.SampleInfo
{
    internal class TubeBuildResult
    {
        internal List<TubeRowADO> Rows { get; set; }

        internal long? MainSampleTypeId { get; set; }

        internal int GroupCount => Rows.Count((TubeRowADO o) => !o.IsWarning);

        internal int WarningCount => Rows.Count((TubeRowADO o) => o.IsWarning);

        internal bool IsMainInGroups => MainSampleTypeId.HasValue && Rows.Any((TubeRowADO o) => !o.IsWarning && o.SampleTypeId == MainSampleTypeId);

        internal bool HasServiceWithoutTube { get; set; }

        internal TubeBuildResult()
        {
            Rows = new List<TubeRowADO>();
        }
    }
}
