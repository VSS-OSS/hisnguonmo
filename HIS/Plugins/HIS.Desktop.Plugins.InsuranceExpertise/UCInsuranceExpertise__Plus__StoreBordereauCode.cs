using DevExpress.XtraEditors.DXErrorProvider;
using HIS.Desktop.Plugins.InsuranceExpertise.Config;
using HIS.Desktop.Plugins.InsuranceExpertise.Validation;
using System;

namespace HIS.Desktop.Plugins.InsuranceExpertise
{
    /// <summary>
    /// Store bordereau code entered manually (MOS.HIS_TREATMENT.GENERATE_STORE_BORDEREAU_CODE_WHEN_LOCK_HEIN = 3):
    /// locking does not save a code, the box shows the suggested next code, the user keeps or edits it and presses Save (F5).
    /// </summary>
    public partial class UCInsuranceExpertise
    {
        /// <summary>
        /// Manual mode: the box is not required when locking, so check it only when saving
        /// (required, max 5 chars). The error is shown at the box.
        /// </summary>
        private bool ValidStoreBordereauCodeManual()
        {
            bool valid = false;
            try
            {
                ValidationControlTextEditStoreBordereauCode validRule = new ValidationControlTextEditStoreBordereauCode();
                validRule.txtStoreBordereauCode = txtStoreBordereauCode;
                validRule.ErrorType = ErrorType.Warning;
                dxValidationProvider1.SetValidationRule(txtStoreBordereauCode, validRule);
                valid = dxValidationProvider1.Validate(txtStoreBordereauCode);
                // Valid: remove the rule so locking does not require the code.
                // Invalid: keep it so the warning icon stays at the box; ClearStoreBordereauCodeRuleManual removes it before locking.
                if (valid)
                    ClearStoreBordereauCodeRuleManual();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return valid;
        }

        /// <summary>Manual mode: remove the code rule and its warning so locking never requires the code</summary>
        private void ClearStoreBordereauCodeRuleManual()
        {
            try
            {
                if (!HisConfigCFG.IsManualStoreBordereauCode)
                    return;
                dxValidationProvider1.SetValidationRule(txtStoreBordereauCode, null);
                dxValidationProvider1.RemoveControlError(txtStoreBordereauCode);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Manual mode: Save (F5) is enabled for every locked treatment, including one that already has a code</summary>
        private void EnableStoreButtonManual()
        {
            try
            {
                if (!HisConfigCFG.IsManualStoreBordereauCode || !btnLuuTru.Visible)
                    return;
                btnLuuTru.Enabled = this.currentTreatment != null
                    && this.currentTreatment.IS_LOCK_HEIN == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
