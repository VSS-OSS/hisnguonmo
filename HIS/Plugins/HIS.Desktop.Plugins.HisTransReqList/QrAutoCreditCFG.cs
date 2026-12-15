using System;
using MOS.EFMODEL.DataModels;

namespace HIS.Desktop.Plugins.HisTransReqList
{
    /// <summary>
    /// Cau hinh luong "ngan hang ghi co ngay" - PTTK_TKT63.
    /// MAC DINH TAT. Vien khong khai khoa nay thi man hinh chay y nhu truoc khi sua.
    /// </summary>
    internal static class QrAutoCreditCFG
    {
        internal const string CONFIG_KEY__AUTO_CREDIT_MODE = "MOS.HIS_TRANSACTION.QR_PAYMENT.AUTO_CREDIT_MODE";

        #region Tinh trang gach no - suy ra tu cot san co

        // Luong nay KHONG them cot nao vao HIS_TRANS_REQ. Ba tinh trang duoi deu suy ra tu
        // cot san co cua V_HIS_TRANS_REQ:
        //   - BANK_TRANS_CODE  : ngan hang da bao tien ve (rong = chua den luot luong nay)
        //   - TRANSACTION_CODE : ma bien lai, view lay tu HIS_TRANSACTION qua LEFT JOIN
        //                        (co bien lai nghia la da gach no)
        //   - TRANS_REQ_STT_ID : REQUEST = con treo, CANCEL = da hoan tien nguoi benh
        // Ba gia tri duoi chi la lua chon cua o loc: backend nhan qua filter QR_SETTLE_OPTION
        // roi dich thanh dieu kien tren dung cac cot tren.

        /// <summary>Tien da ve vien nhung chua lap duoc bien lai - ke toan phai xu ly tay.</summary>
        internal const short QR_SETTLE_OPTION__CREDITED_UNSETTLED = 1;

        /// <summary>Da gach no (tu dong luc ngan hang bao ghi co, hoac ke toan gach tay).</summary>
        internal const short QR_SETTLE_OPTION__SETTLED = 2;

        /// <summary>Da hoan tien lai cho nguoi benh.</summary>
        internal const short QR_SETTLE_OPTION__REFUNDED = 3;

        internal const string QR_SETTLE_NAME__CREDITED_UNSETTLED = "Tiền đã về chưa gạch nợ";
        internal const string QR_SETTLE_NAME__SETTLED = "Đã gạch nợ";
        internal const string QR_SETTLE_NAME__REFUNDED = "Đã hoàn tiền người bệnh";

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

        /// <summary>
        /// Ten tinh trang gach no cua mot dong, suy ra tu cac cot san co.
        /// Tra null neu dong khong thuoc luong nay - luc do man hinh giu nguyen chu cu.
        /// </summary>
        internal static string GetQrSettleName(V_HIS_TRANS_REQ data)
        {
            try
            {
                //Chua co ma giao dich ngan hang nghia la tien chua ve: khong phai dien theo doi.
                if (data == null || String.IsNullOrWhiteSpace(data.BANK_TRANS_CODE))
                {
                    return null;
                }
                if (!String.IsNullOrWhiteSpace(data.TRANSACTION_CODE))
                {
                    return QR_SETTLE_NAME__SETTLED;
                }
                if (data.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL)
                {
                    return QR_SETTLE_NAME__REFUNDED;
                }
                if (data.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST)
                {
                    return QR_SETTLE_NAME__CREDITED_UNSETTLED;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return null;
        }

        /// <summary>
        /// Dong dang o tinh trang "Tien da ve chua gach no" - tuong ung
        /// HisTransReqUtil.IsCreditedUnsettled ben backend.
        /// </summary>
        internal static bool IsCreditedUnsettled(V_HIS_TRANS_REQ data)
        {
            try
            {
                return data != null
                    && data.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST
                    && !String.IsNullOrWhiteSpace(data.BANK_TRANS_CODE)
                    && !String.IsNullOrWhiteSpace(data.BANK_JSON_DATA)
                    && String.IsNullOrWhiteSpace(data.TRANSACTION_CODE);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return false;
            }
        }
    }
}
