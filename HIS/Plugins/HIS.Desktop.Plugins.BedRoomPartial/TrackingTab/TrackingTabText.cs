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
using Inventec.Desktop.Common.LanguageManager;
using System;
using System.Resources;

namespace HIS.Desktop.Plugins.BedRoomPartial.TrackingTab
{
    /// <summary>
    /// Task 57970: texts of the "Tờ điều trị" tab. Labels come from Resources/Lang.*.resx (key prefix
    /// "UCBedRoomPartial.TrackingTab."), messages from Resources/Message.Lang.*.resx (key prefix "TrackingTab_").
    /// </summary>
    internal static class TrackingTabText
    {
        internal const string TAB_CAPTION = "UCBedRoomPartial.TrackingTab.Caption";
        internal const string BTN_CREATE = "UCBedRoomPartial.TrackingTab.BtnCreate";
        internal const string ACTION_EDIT = "UCBedRoomPartial.TrackingTab.ActionEdit";
        internal const string ACTION_COPY = "UCBedRoomPartial.TrackingTab.ActionCopy";
        internal const string ACTION_PRINT = "UCBedRoomPartial.TrackingTab.ActionPrint";
        internal const string ACTION_DELETE = "UCBedRoomPartial.TrackingTab.ActionDelete";
        internal const string ACTION_HINT = "UCBedRoomPartial.TrackingTab.ActionHint";
        internal const string SEARCH_NULL_TEXT = "UCBedRoomPartial.TrackingTab.SearchNullText";
        internal const string DEPARTMENT_ALL = "UCBedRoomPartial.TrackingTab.DepartmentAll";
        internal const string DEPARTMENT_PREFIX = "UCBedRoomPartial.TrackingTab.DepartmentPrefix";
        internal const string COL_DATE = "UCBedRoomPartial.TrackingTab.ColDate";
        internal const string COL_CONTENT = "UCBedRoomPartial.TrackingTab.ColContent";
        internal const string COL_ORDERS = "UCBedRoomPartial.TrackingTab.ColOrders";
        internal const string COL_ACTION = "UCBedRoomPartial.TrackingTab.ColAction";
        internal const string TREATMENT_DAY = "UCBedRoomPartial.TrackingTab.TreatmentDay";
        internal const string DOCTOR_PREFIX = "UCBedRoomPartial.TrackingTab.DoctorPrefix";
        internal const string SIGN_NOT_SIGNED = "UCBedRoomPartial.TrackingTab.SignNotSigned";
        internal const string SIGN_WAITING = "UCBedRoomPartial.TrackingTab.SignWaiting";
        internal const string SIGN_SIGNED = "UCBedRoomPartial.TrackingTab.SignSigned";
        internal const string SIGN_REJECTED = "UCBedRoomPartial.TrackingTab.SignRejected";
        internal const string KIND_PROCEDURE = "UCBedRoomPartial.TrackingTab.KindProcedure";
        internal const string KIND_MEDICINE = "UCBedRoomPartial.TrackingTab.KindMedicine";
        internal const string KIND_SUBCLINICAL = "UCBedRoomPartial.TrackingTab.KindSubclinical";
        internal const string KIND_MATERIAL = "UCBedRoomPartial.TrackingTab.KindMaterial";
        internal const string KIND_OTHER = "UCBedRoomPartial.TrackingTab.KindOther";
        internal const string KIND_CARE = "UCBedRoomPartial.TrackingTab.KindCare";
        internal const string FOOTER_SUMMARY = "UCBedRoomPartial.TrackingTab.FooterSummary";
        internal const string FOOTER_HINT = "UCBedRoomPartial.TrackingTab.FooterHint";
        internal const string FOOTER_OTHER_DEPARTMENT = "UCBedRoomPartial.TrackingTab.FooterOtherDepartment";
        internal const string EMPTY_TEXT = "UCBedRoomPartial.TrackingTab.EmptyText";

        internal const string MSG_SELECT_ROW = "TrackingTab_ChonToDieuTri";
        internal const string MSG_NO_PERMISSION = "TrackingTab_KhongCoQuyen";
        internal const string MSG_OTHER_DEPARTMENT = "TrackingTab_ToKhoaKhacChiXem";
        internal const string MSG_CONFIRM_DELETE = "TrackingTab_XacNhanXoa";
        internal const string MSG_HAS_ORDERS_BLOCK = "TrackingTab_CoYLenhKhongXoa";
        internal const string MSG_HAS_ORDERS_CONFIRM = "TrackingTab_CoYLenhHoiXoa";
        internal const string MSG_SIGNED_DOCUMENT_CONFIRM = "TrackingTab_DaCoVanBanKy";
        internal const string MSG_CANNOT_CHECK_EMR = "TrackingTab_KhongKiemTraDuocEmr";

        static ResourceManager messageResource;

        /// <summary>Label text from Resources/Lang.*.resx</summary>
        internal static string Get(string key)
        {
            try
            {
                return Inventec.Common.Resource.Get.Value(key, Resources.ResourceLanguageManager.LanguageResource, LanguageManager.GetCulture()) ?? "";
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return "";
        }

        /// <summary>Message text from Resources/Message.Lang.*.resx</summary>
        internal static string Msg(string key)
        {
            try
            {
                if (messageResource == null)
                    messageResource = new ResourceManager("HIS.Desktop.Plugins.BedRoomPartial.Resources.Message.Lang", typeof(TrackingTabText).Assembly);
                return Inventec.Common.Resource.Get.Value(key, messageResource, LanguageManager.GetCulture()) ?? "";
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return "";
        }
    }
}
