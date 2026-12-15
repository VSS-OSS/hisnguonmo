using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Desktop.Plugins.HisTransReqList
{
    class TransReqUriStore
    {
        internal const string TRANS_REQ_GET = "api/HisTransReq/GetView";
        internal const string TRANS_REQ_CHECK = "api/HisTransReq/CheckQrStatus";
        // PTTK_TKT63 muc 3.1.2 - ke toan xu ly giao dich "Tien da ve chua gach no".
        // Backend: MOS.API HisTransReqController.ResolveCreditedUnsettled.
        internal const string TRANS_REQ_RESOLVE_UNSETTLED = "api/HisTransReq/ResolveCreditedUnsettled";
    }
}
