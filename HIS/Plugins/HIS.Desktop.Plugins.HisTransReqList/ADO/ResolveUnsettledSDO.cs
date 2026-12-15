using System;

namespace HIS.Desktop.Plugins.HisTransReqList.ADO
{
    /// <summary>
    /// Du lieu gui len API ke toan xu ly giao dich "Tien da ve chua gach no".
    /// PTTK_TKT63 muc 3.1.2.
    /// </summary>
    public class ResolveUnsettledSDO
    {
        /// <summary>Khoa cua yeu cau thanh toan can xu ly.</summary>
        public long TRANS_REQ_ID { get; set; }

        /// <summary>1 = gach no tay; 2 = danh dau da hoan tien nguoi benh.</summary>
        public short RESOLVE_TYPE { get; set; }

        /// <summary>Ghi chu xu ly - bat buoc nhap.</summary>
        public string NOTE { get; set; }
    }

    /// <summary>
    /// Mot dong trong o loc tinh trang gach no.
    /// ID khop kieu voi filter QR_SETTLE_OPTION cua backend (short?), null la "tat ca".
    /// Day la lua chon cua o loc, khong phai cot tren bang.
    /// </summary>
    public class QrSettleOptionItemADO
    {
        public QrSettleOptionItemADO()
        {
        }

        public QrSettleOptionItemADO(short? id, string name)
        {
            this.ID = id;
            this.NAME = name;
        }

        public short? ID { get; set; }
        public string NAME { get; set; }
    }
}
