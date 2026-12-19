/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2026 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 */
using HIS.Desktop.Plugins.Library.KhaiBaoLuuTru;
using HIS.Desktop.Plugins.Library.KhaiBaoLuuTru.ADO;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HIS.Desktop.Plugins.HisBedRoomIn
{
    /// <summary>
    /// TN-263: ô tích "Khai báo lưu trú" — lưu tiếp nhận thành công thì gửi thông báo lưu trú lên Bộ Công an.
    /// Chỉ hiện khi viện đã khai báo tài khoản cơ sở lưu trú và hồ sơ là điều trị nội trú.
    /// Hồ sơ đã khai báo thành công thì bỏ tích và khóa (trạng thái lưu theo hồ sơ nên chuyển khoa không gửi trùng).
    /// </summary>
    public partial class FormHisBedRoomIn
    {
        private void InitKbtt()
        {
            try
            {
                bool visible = false;
                if (KbttProcessor.IsConfigured())
                {
                    HIS_TREATMENT treatment = KbttProcessor.GetTreatment(this.treatmentId);
                    if (KbttProcessor.IsInpatient(treatment))
                    {
                        visible = true;
                        if (KbttProcessor.IsSent(treatment))
                        {
                            chkKbtt.Checked = false;
                            chkKbtt.Enabled = false;
                            chkKbtt.Properties.Caption = "Đã khai báo lưu trú";
                            chkKbtt.ToolTip = "Hồ sơ đã khai báo lưu trú thành công lúc "
                                + Inventec.Common.DateTime.Convert.TimeNumberToTimeString(treatment.KBTT_TIME ?? 0)
                                + (string.IsNullOrEmpty(treatment.KBTT_USERNAME) ? "" : " (" + treatment.KBTT_USERNAME + ")");
                        }
                        else
                        {
                            chkKbtt.Checked = true;
                        }
                    }
                }
                lciKbtt.Visibility = visible ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }
            catch (Exception ex)
            {
                lciKbtt.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Gọi sau khi lưu tiếp nhận thành công. Lỗi hay thiếu thông tin vẫn không ảnh hưởng việc tiếp nhận:
        /// trạng thái lỗi được lưu vào hồ sơ và hiện bảng kết quả để người dùng bổ sung rồi gửi lại ở Danh sách khai báo lưu trú.
        /// </summary>
        private void ProcessKbttAfterSave()
        {
            try
            {
                if (lciKbtt.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Always || !chkKbtt.Enabled || !chkKbtt.Checked)
                    return;

                long bedRoomId = Inventec.Common.TypeConvert.Parse.ToInt64((cboBedRoom.EditValue ?? "").ToString());
                V_HIS_BED_ROOM bedRoom = this.listBedRoom != null ? this.listBedRoom.FirstOrDefault(o => o.ID == bedRoomId) : null;
                List<KbttInputADO> inputs = new List<KbttInputADO> { new KbttInputADO(this.treatmentId, bedRoom != null ? bedRoom.BED_ROOM_NAME : null) };
                List<KbttResultADO> results = KbttProcessor.Send(inputs);
                if (results.Any(o => !o.IsSuccess))
                {
                    WaitingManager.Hide();
                    KbttProcessor.ShowResult(this, results);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
