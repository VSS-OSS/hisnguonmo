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
using HIS.Desktop.Plugins.ManuImpMestUpdate.ADO;
using System;
using System.Drawing;

namespace HIS.Desktop.Plugins.ManuImpMestUpdate
{
    /// <summary>
    /// TK-161: "Vo thoi han" check box next to the expired date (materials only).
    /// Checked => expired date is cleared and locked, HIS_MATERIAL.IS_NO_EXPIRED_DATE = 1, EXPIRED_DATE = null.
    /// </summary>
    public partial class frmManuImpMestUpdate
    {
        /// <summary>Enabled state of the expired date controls before the check box was checked.</summary>
        private bool? expiredDateEnabledBeforeUnlimited;

        /// <summary>The check box is enabled (material selected) and checked.</summary>
        private bool IsNoExpiredDateChecked()
        {
            try
            {
                return this.chkExpiredUnlimited.Enabled && this.chkExpiredUnlimited.Checked;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return false;
        }

        /// <summary>A material row flagged "no expired date".</summary>
        private static bool IsNoExpiredDateRow(VHisServiceADO data)
        {
            return data != null && !data.IsMedicine && data.HisMaterial != null && data.HisMaterial.IS_NO_EXPIRED_DATE == 1;
        }

        /// <summary>
        /// Material selected: enable the check box (unchecked). Medicine selected or form reset: uncheck and disable.
        /// </summary>
        private void SetEnableNoExpiredDate(bool isMaterial)
        {
            try
            {
                this.chkExpiredUnlimited.Checked = false;
                this.chkExpiredUnlimited.Enabled = isMaterial;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>Edit a row: restore the check box from the row flag.</summary>
        private void SetNoExpiredDateByServiceAdo(VHisServiceADO data)
        {
            try
            {
                SetEnableNoExpiredDate(data != null && !data.IsMedicine);
                if (IsNoExpiredDateRow(data))
                {
                    this.chkExpiredUnlimited.Checked = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void chkExpiredUnlimited_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.chkExpiredUnlimited.Checked)
                {
                    if (!this.expiredDateEnabledBeforeUnlimited.HasValue)
                        this.expiredDateEnabledBeforeUnlimited = this.txtExpiredDate.Enabled;
                    this.dtExpiredDate.EditValue = null;
                    this.txtExpiredDate.Text = "";
                    this.txtExpiredDate.Enabled = false;
                    this.dtExpiredDate.Enabled = false;

                    DevExpress.XtraEditors.DXErrorProvider.ValidationRule validationRule = new DevExpress.XtraEditors.DXErrorProvider.ValidationRule();
                    this.dxValidationProvider2.SetValidationRule(this.dtExpiredDate, validationRule);
                    this.dxValidationProvider2.SetValidationRule(this.txtExpiredDate, validationRule);
                    this.dxValidationProvider2.RemoveControlError(this.dtExpiredDate);
                    this.dxValidationProvider2.RemoveControlError(this.txtExpiredDate);
                    this.lciExpiredDate.AppearanceItemCaption.ForeColor = Color.Black;
                }
                else
                {
                    if (this.expiredDateEnabledBeforeUnlimited.HasValue)
                    {
                        this.txtExpiredDate.Enabled = this.expiredDateEnabledBeforeUnlimited.Value;
                        this.dtExpiredDate.Enabled = this.expiredDateEnabledBeforeUnlimited.Value;
                        this.expiredDateEnabledBeforeUnlimited = null;
                    }

                    if (this.currrentServiceAdo != null && !this.currrentServiceAdo.IsMedicine
                        && !this.currrentServiceAdo.IsAllowMissingPkgInfo && this.currrentServiceAdo.IsRequireHsd)
                    {
                        ValidControlExpiredDate1(this.dtExpiredDate);
                        ValidControlExpiredDate1(this.txtExpiredDate);
                        this.lciExpiredDate.AppearanceItemCaption.ForeColor = Color.Maroon;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>Add/update a row: apply the check box to the row being saved.</summary>
        private void ApplyNoExpiredDateToServiceAdo(VHisServiceADO data)
        {
            try
            {
                if (data == null || data.IsMedicine)
                    return;

                bool isNoExpiredDate = IsNoExpiredDateChecked();
                if (isNoExpiredDate)
                    data.EXPIRED_DATE = null;
                if (data.HisMaterial != null)
                {
                    data.HisMaterial.IS_NO_EXPIRED_DATE = isNoExpiredDate ? (short?)1 : null;
                    if (isNoExpiredDate)
                        data.HisMaterial.EXPIRED_DATE = null;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void gridViewImpMestDetail_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            try
            {
                if (e.Column == null || e.Column.FieldName != "EXPIRED_DATE_STR" || e.ListSourceRowIndex < 0)
                    return;

                VHisServiceADO data = this.gridViewImpMestDetail.GetRow(this.gridViewImpMestDetail.GetRowHandle(e.ListSourceRowIndex)) as VHisServiceADO;
                if (IsNoExpiredDateRow(data))
                {
                    e.DisplayText = KeyLanguage("IVT_LANGUAGE_KEY__FORM_MANU_IMP_MEST_EDIT__EXPIRED_UNLIMITED");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
