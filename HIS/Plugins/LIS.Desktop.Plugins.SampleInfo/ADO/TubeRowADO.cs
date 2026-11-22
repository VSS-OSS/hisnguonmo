using System.Collections.Generic;

namespace LIS.Desktop.Plugins.SampleInfo.ADO
{
    public class TubeRowADO
    {
        public bool IsPrint { get; set; }

        public long? SampleTypeId { get; set; }

        public string SampleTypeCode { get; set; }

        public string SampleTypeName { get; set; }

        public string TubeTypeName { get; set; }

        public string TubeText { get; set; }

        public string ServiceNames { get; set; }

        public string Barcode { get; set; }

        public bool IsMain { get; set; }

        public bool IsWarning { get; set; }

        public List<string> ServiceCodes { get; set; }

        public TubeRowADO()
        {
            ServiceCodes = new List<string>();
        }
    }
}
