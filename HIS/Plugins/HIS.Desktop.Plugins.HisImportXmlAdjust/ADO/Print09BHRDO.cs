using System;

namespace HIS.Desktop.Plugins.HisImportXmlAdjust.ADO
{
    /// <summary>
    /// 1 dòng của Bảng kê chi tiết điều chỉnh (Mẫu số 09/BH) khi in để ký EMR.
    /// Bind vào thẻ &lt;#Data.xxx&gt; của mẫu in Tmp\Exp\BANG_KE_09BH.xlsx, đúng thứ tự cột (A)...(T), (1) của biểu.
    /// Giá trị in ra giống giá trị đưa vào XML gửi cổng (ngày dạng yyyyMMddHHmm, trạng thái như thẻ TRANGTHAI).
    /// </summary>
    public class Print09BHRDO
    {
        public string XML1_ID { get; set; }
        public string EXPENSE_ID { get; set; }
        public string XML_TABLE_NUMBER { get; set; }
        public string LINK_CODE { get; set; }
        public string XML_ORDER { get; set; }
        public string PATIENT_CODE { get; set; }
        public string PATIENT_NAME { get; set; }
        public string HEIN_CARD_NUMBER { get; set; }
        public string IN_DATE { get; set; }
        public string OUT_DATE { get; set; }
        public string ORDER_DATE { get; set; }
        public string ORIGINAL_FIELD { get; set; }
        public string ORIGINAL_VALUE { get; set; }
        public string ORIGINAL_REASON { get; set; }
        public string REJECT_REASON { get; set; }
        public string ADJUST_FIELD { get; set; }
        public string ADJUST_VALUE { get; set; }
        public string ADJUST_REASON { get; set; }
        public string STATUS { get; set; }
    }
}
