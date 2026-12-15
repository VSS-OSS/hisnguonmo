using System;

namespace HIS.Desktop.Plugins.HisTransReqList
{
    /// <summary>
    /// Cau hinh luong "ngan hang ghi co ngay" - PTTK_TKT63.
    /// MAC DINH TAT. Vien khong khai khoa nay thi man hinh chay y nhu truoc khi sua.
    /// </summary>
    internal static class QrAutoCreditCFG
    {
        internal const string CONFIG_KEY__AUTO_CREDIT_MODE = "MOS.HIS_TRANSACTION.QR_PAYMENT.AUTO_CREDIT_MODE";

        #region Trang thai gach no - cot SETTLE_STT tren HIS_TRANS_REQ

        // Khong them ban ghi moi vao danh muc HIS_TRANS_REQ_STT: danh muc do dung chung moi vien,
        // them gia tri thu 5 thi man hinh va bao cao cua vien khac gap ma la.
        // Giao dich co tien da ve van mang TRANS_REQ_STT_ID = ID__FINISHED (2) nhu moi giao dich
        // thanh cong khac; rieng da gach no hay chua thi doc o cot SETTLE_STT.
        // Vien chua bat khoa cau hinh doc ra NULL o cot nay.

        /// <summary>Tien da ve vien nhung chua lap duoc bien lai - ke toan phai xu ly tay.</summary>
        internal const short SETTLE_STT__CREDITED_UNSETTLED = 1;

        /// <summary>Da gach no (tu dong luc ngan hang bao ghi co, hoac ke toan gach tay).</summary>
        internal const short SETTLE_STT__SETTLED = 2;

        /// <summary>Da hoan tien lai cho nguoi benh.</summary>
        internal const short SETTLE_STT__REFUNDED = 3;

        internal const string SETTLE_STT_NAME__CREDITED_UNSETTLED = "Tiền đã về chưa gạch nợ";
        internal const string SETTLE_STT_NAME__SETTLED = "Đã gạch nợ";
        internal const string SETTLE_STT_NAME__REFUNDED = "Đã hoàn tiền người bệnh";

        #endregion

        /// <summary>Kieu xu ly cua ke toan tren man theo doi.</summary>
        internal const short RESOLVE_TYPE__MANUAL_SETTLE = 1;
        internal const short RESOLVE_TYPE__MARK_REFUNDED = 2;

        private static bool? isEnable;

        /// <summary>
        /// Doc mot lan roi nho. Khoa khong khai hoac khac 1 deu la TAT.
        /// </summary>
        internal static bool IsEnable
        {
            get
            {
                if (isEnable == null)
                {
                    try
                    {
                        isEnable = HIS.Desktop.LocalStorage.HisConfig.HisConfigs.Get<int>(CONFIG_KEY__AUTO_CREDIT_MODE) == 1;
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Warn(ex);
                        isEnable = false;
                    }
                }
                return isEnable.Value;
            }
        }

        /// <summary>Ten hien thi cua trang thai gach no. Tra null neu khong thuoc luong nay.</summary>
        internal static string GetSettleSttName(short? settleStt)
        {
            if (!settleStt.HasValue)
            {
                return null;
            }
            switch (settleStt.Value)
            {
                case SETTLE_STT__CREDITED_UNSETTLED:
                    return SETTLE_STT_NAME__CREDITED_UNSETTLED;
                case SETTLE_STT__SETTLED:
                    return SETTLE_STT_NAME__SETTLED;
                case SETTLE_STT__REFUNDED:
                    return SETTLE_STT_NAME__REFUNDED;
                default:
                    return null;
            }
        }
    }
}
