using System.Collections.Generic;

namespace LIS.Desktop.Plugins.SampleInfo.ADO
{
    public class TubeResultADO
    {
        public long SampleId { get; set; }

        public string Barcode { get; set; }

        public bool IsMain { get; set; }

        public long SampleTypeId { get; set; }

        public List<string> ServiceCodes { get; set; }
    }
}
