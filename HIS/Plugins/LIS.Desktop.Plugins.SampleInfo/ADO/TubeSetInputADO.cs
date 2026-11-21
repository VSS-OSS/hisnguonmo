using System.Collections.Generic;

namespace LIS.Desktop.Plugins.SampleInfo.ADO
{
    public class TubeSetInputADO
    {
        public long SampleId { get; set; }

        public long MainSampleTypeId { get; set; }

        public List<TubeGroupInputADO> Groups { get; set; }
    }
}
