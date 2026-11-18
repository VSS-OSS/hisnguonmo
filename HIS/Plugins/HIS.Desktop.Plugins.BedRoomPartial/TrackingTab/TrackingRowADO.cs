/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2017 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program. If not, see <http://www.gnu.org/licenses/>.
 */
using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace HIS.Desktop.Plugins.BedRoomPartial.TrackingTab
{
    /// <summary>
    /// Task 57970: kind of one order line shown in the "Y lệnh" column of the treatment sheet grid.
    /// The value is also the display order of the lines inside one sheet.
    /// </summary>
    public enum EnumTrackingOrderKind
    {
        /// <summary>Procedure / surgery (Thủ thuật, Phẫu thuật)</summary>
        Procedure = 1,
        /// <summary>Medicine of a prescription (Thuốc)</summary>
        Medicine = 2,
        /// <summary>Subclinical: test, imaging, ultrasound, endoscopy, function test (CLS)</summary>
        Subclinical = 3,
        /// <summary>Material of a prescription (Vật tư)</summary>
        Material = 4,
        /// <summary>Other service (Khác)</summary>
        Other = 5,
        /// <summary>Care instruction of the sheet (Chăm sóc)</summary>
        Care = 6
    }

    /// <summary>
    /// Task 57970: signing state of a treatment sheet, from V_HIS_TRACKING.EMR_DOCUMENT_STT_ID (same mapping as task 57957).
    /// </summary>
    public enum EnumTrackingSignState
    {
        /// <summary>No signed document (Chưa ký)</summary>
        NotSigned = 0,
        /// <summary>Document created, waiting for signers (Đang chờ ký)</summary>
        Waiting = 1,
        /// <summary>Signing finished (Đã ký số)</summary>
        Signed = 2,
        /// <summary>Signing rejected (Từ chối ký)</summary>
        Rejected = 3
    }

    /// <summary>One order line of a sheet: kind label + text.</summary>
    public class TrackingOrderLineADO
    {
        public EnumTrackingOrderKind Kind { get; set; }
        public string Text { get; set; }
    }

    /// <summary>
    /// Task 57970: one row of the treatment sheet grid, fully computed before binding (no lookup while drawing).
    /// </summary>
    public class TrackingRowADO
    {
        public V_HIS_TRACKING Tracking { get; set; }

        /// <summary>dd/MM/yyyy of TRACKING_TIME</summary>
        public string DateText { get; set; }
        /// <summary>Lines under the date: time + treatment day, department, doctor</summary>
        public List<string> InfoLines { get; set; }
        public EnumTrackingSignState SignState { get; set; }
        public string SignText { get; set; }

        /// <summary>Progress of the disease (CONTENT)</summary>
        public string Content { get; set; }

        /// <summary>Order lines shown (every order of the sheet)</summary>
        public List<TrackingOrderLineADO> OrderLines { get; set; }
        /// <summary>
        /// Summary line under the orders when they are cut. Always empty since every order is shown;
        /// kept as the bound field of the "Y lệnh" column (custom drawn).
        /// </summary>
        public string MoreText { get; set; }
        /// <summary>Codes of the service requests attached to the sheet (delete check)</summary>
        public List<string> ServiceReqCodes { get; set; }

        /// <summary>Sheet of another department than the working one: dimmed, view only</summary>
        public bool IsOtherDepartment { get; set; }
        /// <summary>Lower-case unsigned text of progress + orders, for the search box</summary>
        public string SearchText { get; set; }

        public bool IsSigned
        {
            get { return this.SignState == EnumTrackingSignState.Signed || this.SignState == EnumTrackingSignState.Waiting; }
        }

        public TrackingRowADO()
        {
            this.InfoLines = new List<string>();
            this.OrderLines = new List<TrackingOrderLineADO>();
            this.ServiceReqCodes = new List<string>();
        }
    }
}
