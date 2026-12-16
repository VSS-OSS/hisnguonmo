/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2026 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 */

namespace HIS.Desktop.Plugins.KhaiBaoLuuTruList.ADO
{
    /// <summary>1 dòng danh sách khai báo lưu trú = 1 hồ sơ nội trú đang nằm buồng của khoa.</summary>
    public class KbttTreatmentADO
    {
        public bool IsCheck { get; set; }
        public long TreatmentId { get; set; }
        public long PatientId { get; set; }
        public string TreatmentCode { get; set; }
        public string PatientCode { get; set; }
        public string PatientName { get; set; }
        public string DobStr { get; set; }
        public string GenderName { get; set; }
        public string BedRoomName { get; set; }
        public string ArrivalTimeStr { get; set; }

        /// <summary>HIS_TREATMENT.KBTT_RESULT: null chưa gửi, 1 thành công, 2 lỗi.</summary>
        public short? KbttResult { get; set; }
        public string KbttTimeStr { get; set; }
        public string KbttUsername { get; set; }
        public string KbttDesc { get; set; }

        /// <summary>Chỉ cho tích hồ sơ chưa gửi hoặc gửi lỗi.</summary>
        public bool CanCheck
        {
            get { return KbttResult != 1; }
        }

        public string StatusText
        {
            get
            {
                if (KbttResult == 1) return "Đã khai báo";
                if (KbttResult == 2) return "Lỗi";
                return "Chưa gửi";
            }
        }

        public string TreatmentLink
        {
            get { return "Sửa thông tin"; }
        }
    }
}
