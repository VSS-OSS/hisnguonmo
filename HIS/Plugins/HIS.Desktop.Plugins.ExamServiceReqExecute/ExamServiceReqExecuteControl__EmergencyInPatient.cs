/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2017 INVENTEC
 *
 * TT39/BYT: Kê giường tại phòng Cấp cứu theo mốc N giờ.
 *
 * Vùng "Lưu Cấp cứu" CHỈ ĐỂ XEM, đặt cạnh combo Phân loại cấp cứu của PTTK_19083:
 *   - Thời gian lưu Cấp cứu: tính từ giờ tiếp đón đến hiện tại
 *   - Trạng thái: chưa đủ N giờ (diện Khám) / đã đủ N giờ (đã chuyển diện Nội trú)
 *
 * KHÔNG có nút chuyển diện — việc chuyển diện do máy chủ tự làm. Màn hình chỉ phản ánh
 * trạng thái máy chủ trả về, không tự suy ra từ số giờ.
 *
 * Máy chủ chuyển diện bằng hai đường: tiến trình chạy nền quét theo chu kỳ, và lớp rà soát
 * tại chỗ gắn ở BỐN luồng có dính tiền — kê giường, nhập viện, ra viện, tạo yêu cầu thanh toán.
 * MỞ HỒ SƠ KHÔNG rà soát (xác nhận bằng autotest KGCC-005, lần chạy 3262: vừa tiếp đón BN lùi
 * 5 giờ rồi mở ngay màn này thì trạng thái vẫn là diện Khám). Chấp nhận được vì mọi đường
 * sinh tiền đều đã có chốt riêng; màn hình chỉ chậm tối đa một chu kỳ quét.
 *
 * Một nhãn (thời gian lưu + trạng thái) được tạo LÚC CHẠY trong layoutControl3 nên không đụng Designer:
 *   - combo Phân loại cấp cứu 1 đang ẩn: nhãn thế chỗ combo trong ô của combo, không thêm ô mới,
 *     nên các cột xung quanh giữ nguyên. Chèn ô mới cạnh một ô đang ẩn làm vỡ bố cục
 *     (nhãn bị đẩy xuống hàng Tóm tắt kết quả CLS, cột nút giãn ra).
 *   - combo đang hiện: nhãn thành một hàng riêng ngay dưới combo.
 * Viện không khai số giờ thì không tạo gì, màn hình giữ nguyên như hiện tại.
 */
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Plugins.ExamServiceReqExecute.Base;
using HIS.Desktop.Plugins.ExamServiceReqExecute.Config;
using HIS.Desktop.Utility;
using Inventec.Desktop.Common.LanguageManager;
using MOS.EFMODEL.DataModels;
using System;
using System.Drawing;
using System.Linq;

namespace HIS.Desktop.Plugins.ExamServiceReqExecute
{
    public partial class ExamServiceReqExecuteControl : UserControlBase
    {
        private LabelControl lblEmergencyStay;
        private LayoutControlItem lciEmergencyStay;

        /// <summary>
        /// Lấy chuỗi hiển thị theo ngôn ngữ hiện tại cho vùng Lưu Cấp cứu
        /// </summary>
        private string GetEmergencyInPatientText(string key)
        {
            try
            {
                return Inventec.Common.Resource.Get.Value(
                    "ExamServiceReqExecuteControl." + key,
                    ResourceLangManager.LanguageUCExamServiceReqExecute,
                    LanguageManager.GetCulture());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return "";
            }
        }

        /// <summary>
        /// Tạo nhãn chỉ đọc trong layoutControl3, ở ô của combo Phân loại cấp cứu 1.
        /// Gọi sau UpdateEmergencyClassifyVisibility để biết combo đang ẩn hay hiện; gọi lại cũng không tạo trùng.
        /// </summary>
        private void InitEmergencyInPatientArea()
        {
            try
            {
                if (HisConfigCFG.EmergencyInPatientHours <= 0) return;
                if (this.lblEmergencyStay != null) return;
                if (this.layoutControl3 == null || this.cboEmergencyClassifyId1 == null) return;

                LayoutControlItem baseItem = this.layoutControl3.GetItemByControl(this.cboEmergencyClassifyId1) as LayoutControlItem;
                if (baseItem == null) return;

                // Nhãn không tự giãn theo chữ (AutoSizeMode None) và ô không ép bề rộng tối thiểu,
                // để chữ dài không đẩy các cột khác trong layoutControl3.
                this.lblEmergencyStay = new LabelControl();
                this.lblEmergencyStay.Name = "lblEmergencyStay";
                this.lblEmergencyStay.AutoSizeMode = LabelAutoSizeMode.None;
                this.lblEmergencyStay.AllowHtmlString = true;
                this.lblEmergencyStay.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                this.lblEmergencyStay.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
                this.lblEmergencyStay.Text = "—";

                this.layoutControl3.BeginUpdate();
                try
                {
                    if (baseItem.Visibility == LayoutVisibility.Always)
                    {
                        this.lciEmergencyStay = new LayoutControlItem();
                        this.lciEmergencyStay.Name = "lciEmergencyStay";
                        this.lciEmergencyStay.Control = this.lblEmergencyStay;
                        this.lciEmergencyStay.SizeConstraintsType = SizeConstraintsType.Custom;
                        this.lciEmergencyStay.MinSize = new Size(1, 20);
                        this.lciEmergencyStay.MaxSize = new Size(0, 20);
                        baseItem.Parent.AddItem(this.lciEmergencyStay, baseItem, InsertType.Bottom);
                    }
                    else
                    {
                        // Combo không dùng (khóa phân loại cấp cứu tắt hoặc không phải phòng Cấp cứu): nhãn thế chỗ combo
                        this.cboEmergencyClassifyId1.Visible = false;
                        baseItem.Control = this.lblEmergencyStay;
                        this.lciEmergencyStay = baseItem;
                    }
                    this.lciEmergencyStay.TextVisible = false;
                }
                finally
                {
                    this.layoutControl3.EndUpdate();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Ẩn/hiện vùng "Lưu Cấp cứu" theo: (viện có khai số giờ) AND (phòng hiện tại là phòng Cấp cứu).
        /// </summary>
        private void UpdateEmergencyInPatientVisibility()
        {
            try
            {
                if (this.lciEmergencyStay == null) return;

                bool show = false;
                if (HisConfigCFG.EmergencyInPatientHours > 0 && this.moduleData != null)
                {
                    var execRoom = BackendDataWorker.Get<V_HIS_EXECUTE_ROOM>()
                        .FirstOrDefault(o => o.ROOM_ID == this.moduleData.RoomId);
                    show = execRoom != null && execRoom.IS_EMERGENCY == 1;
                }

                this.lciEmergencyStay.Visibility = show ? LayoutVisibility.Always : LayoutVisibility.Never;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Đổ thời gian lưu và trạng thái diện điều trị hiện hành lên nhãn.
        /// Diện lấy theo dữ liệu máy chủ trả về (hồ sơ đã được rà soát trước khi trả),
        /// không tự suy ra từ số giờ để tránh lệch với dữ liệu thật.
        /// </summary>
        private void LoadEmergencyInPatientValues()
        {
            try
            {
                if (this.lblEmergencyStay == null) return;
                if (this.treatment == null) return;

                int hours = HisConfigCFG.EmergencyInPatientHours;

                string stayText = "—";
                DateTime? inTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(this.treatment.IN_TIME);
                if (inTime.HasValue)
                {
                    TimeSpan stay = DateTime.Now - inTime.Value;
                    if (stay.TotalMinutes < 0) stay = TimeSpan.Zero;
                    stayText = string.Format(
                        this.GetEmergencyInPatientText("lblEmergencyStayTime.Format"),
                        (int)stay.TotalHours, stay.Minutes);
                }

                bool isInPatient = this.treatment.TDL_TREATMENT_TYPE_ID.HasValue
                    && this.treatment.TDL_TREATMENT_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU;

                string statusText = string.Format(
                    this.GetEmergencyInPatientText(isInPatient ? "lblEmergencyStayStatus.Done" : "lblEmergencyStayStatus.NotYet"), hours);

                this.lblEmergencyStay.Text = string.Format("{0}: <b>{1}</b>    {2}: <color={3}>{4}</color>",
                    this.GetEmergencyInPatientText("lciEmergencyStayTime.Text"), stayText,
                    this.GetEmergencyInPatientText("lciEmergencyStayStatus.Text"),
                    isInPatient ? "Green" : "Gray", statusText);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
