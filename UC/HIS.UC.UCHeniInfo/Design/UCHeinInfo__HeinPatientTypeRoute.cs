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
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.HisConfig;
using MOS.EFMODEL.DataModels;
using System;
using System.Linq;
using System.Windows.Forms;

namespace HIS.UC.UCHeniInfo
{
    /// <summary>
    /// Viec 57978 - "Mã" (HIS_HEIN_PATIENT_TYPE) decides "Loại" (right route / right route type), behind a config key
    /// (default off = former behaviour: the user is asked and may keep a mismatching pair).
    /// </summary>
    public partial class UCHeinInfo : HIS.Desktop.Utility.UserControlBase
    {
        private const string CONFIG_KEY__HEIN_PATIENT_TYPE_DECIDE_RIGHT_ROUTE = "HIS.Desktop.Plugins.RegisterV2.HeinPatientTypeDecideRightRoute";
        private const string CONFIG_VALUE__ON = "1";

        private static bool IsHeinPatientTypeDecideRightRoute
        {
            get
            {
                bool result = false;
                try
                {
                    result = (HisConfigs.Get<string>(CONFIG_KEY__HEIN_PATIENT_TYPE_DECIDE_RIGHT_ROUTE) ?? "").Trim() == CONFIG_VALUE__ON;
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return result;
            }
        }

        /// <summary>
        /// Value of the "Loại" combo implied by a "Mã": the route type (CC/GT/HK/thông tuyến) when declared, else the
        /// route (DT/TT). Null when the code declares neither (it fits every "Loại").
        /// </summary>
        private static string GetRightRouteByHeinPatientType(HIS_HEIN_PATIENT_TYPE heinPatientType)
        {
            string result = null;
            try
            {
                if (heinPatientType != null)
                {
                    if (!String.IsNullOrEmpty(heinPatientType.RIGHT_ROUTE_TYPE_CODE))
                        result = heinPatientType.RIGHT_ROUTE_TYPE_CODE;
                    else if (!String.IsNullOrEmpty(heinPatientType.RIGHT_ROUTE_CODE))
                        result = heinPatientType.RIGHT_ROUTE_CODE;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        private static HIS_HEIN_PATIENT_TYPE GetActiveHeinPatientType(object code)
        {
            HIS_HEIN_PATIENT_TYPE result = null;
            try
            {
                string heinPatientTypeCode = code != null ? code.ToString() : "";
                if (!String.IsNullOrEmpty(heinPatientTypeCode))
                {
                    result = BackendDataWorker.Get<HIS_HEIN_PATIENT_TYPE>()
                        .FirstOrDefault(o => o.HEIN_PATIENT_TYPE_CODE == heinPatientTypeCode && o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        /// <summary>
        /// "Mã" chosen by the user: "Loại" follows the code, no question, no mismatching pair kept.
        /// A code that does not fit the treatment type still asks before changing the treatment type (former behaviour).
        /// </summary>
        private void ProcessHeinPatientTypeDecideRightRoute()
        {
            isChooseCboPatientType = true;
            try
            {
                HIS_HEIN_PATIENT_TYPE heinPatientType = GetActiveHeinPatientType(this.cboHeinPatientType.EditValue);
                if (heinPatientType == null)
                    return;

                string rightRoute = GetRightRouteByHeinPatientType(heinPatientType);
                string currentRightRoute = this.cboHeinRightRoute.EditValue != null ? this.cboHeinRightRoute.EditValue.ToString() : "";
                if (!String.IsNullOrEmpty(rightRoute) && rightRoute != currentRightRoute)
                {
                    Inventec.Common.Logging.LogSystem.Debug("Viec 57978: Ma " + heinPatientType.HEIN_PATIENT_TYPE_CODE + " => Loai " + rightRoute + " (truoc: " + currentRightRoute + ")");
                    this.cboHeinRightRoute.EditValue = rightRoute;
                }

                this.ProcessHeinPatientTypeTreatmentType(heinPatientType);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                isChooseCboPatientType = false;
            }
        }

        private void ProcessHeinPatientTypeTreatmentType(HIS_HEIN_PATIENT_TYPE heinPatientType)
        {
            try
            {
                if (String.IsNullOrEmpty(heinPatientType.TREATMENT_TYPE_IDS) || String.IsNullOrEmpty(this.TreatmentTypeIdPicked))
                    return;
                var treatmentTypeIds = heinPatientType.TREATMENT_TYPE_IDS.Split(',').Select(id => id.Trim()).Where(id => id.Length > 0).ToList();
                if (!treatmentTypeIds.Any() || treatmentTypeIds.Contains(this.TreatmentTypeIdPicked) || this.dlgSetTreatmentTypeId == null)
                    return;
                var result = DevExpress.XtraEditors.XtraMessageBox.Show(string.Format("Bạn có muốn cập nhật lại thông tin bệnh nhân theo Đối tượng khám chữa bệnh {0} không?", heinPatientType.HEIN_PATIENT_TYPE_CODE), "Cảnh báo", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                    this.dlgSetTreatmentTypeId.Invoke(treatmentTypeIds.First());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// After "Loại" changed (by the user or the card check): a "Mã" that implies another "Loại" is cleared so that it
        /// must be chosen again. A code that declares no route fits every "Loại" and is kept.
        /// </summary>
        private void ClearHeinPatientTypeNotMatchRightRoute()
        {
            try
            {
                if (!IsHeinPatientTypeDecideRightRoute || this.cboHeinPatientType.EditValue == null)
                    return;
                string rightRoute = GetRightRouteByHeinPatientType(GetActiveHeinPatientType(this.cboHeinPatientType.EditValue));
                string currentRightRoute = this.cboHeinRightRoute.EditValue != null ? this.cboHeinRightRoute.EditValue.ToString() : "";
                if (!String.IsNullOrEmpty(rightRoute) && rightRoute != currentRightRoute)
                {
                    Inventec.Common.Logging.LogSystem.Debug("Viec 57978: bo chon Ma " + this.cboHeinPatientType.EditValue + " vi lech Loai " + currentRightRoute);
                    this.cboHeinPatientType.EditValue = null;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
