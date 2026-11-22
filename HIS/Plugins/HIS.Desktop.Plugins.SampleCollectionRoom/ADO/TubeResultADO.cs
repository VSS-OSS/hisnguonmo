using System.Collections.Generic;

namespace HIS.Desktop.Plugins.SampleCollectionRoom.ADO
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
