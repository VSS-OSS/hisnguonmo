/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2026 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 */

namespace HIS.Desktop.Plugins.Library.KhaiBaoLuuTru.ADO
{
    /// <summary>Kết quả gửi 1 hồ sơ (1 dòng trên bảng kết quả).</summary>
    public class KbttResultADO
    {
        public long TreatmentId { get; set; }
        public string TreatmentCode { get; set; }
        public string PatientName { get; set; }
        public string RoomName { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        public string StatusText
        {
            get { return IsSuccess ? "Thành công" : "Lỗi"; }
        }
    }
}
