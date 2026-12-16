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
    /// <summary>Một hồ sơ cần khai báo lưu trú.</summary>
    public class KbttInputADO
    {
        public long TreatmentId { get; set; }

        /// <summary>Số phòng gửi Bộ Công an = tên buồng bệnh BN đang nằm (bắt buộc với cơ sở y tế).</summary>
        public string RoomName { get; set; }

        public KbttInputADO() { }

        public KbttInputADO(long treatmentId, string roomName)
        {
            this.TreatmentId = treatmentId;
            this.RoomName = roomName;
        }
    }
}
