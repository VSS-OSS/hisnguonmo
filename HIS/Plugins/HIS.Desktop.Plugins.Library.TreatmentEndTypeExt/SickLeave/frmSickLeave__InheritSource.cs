using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Utility;
using Inventec.Common.Adapter;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;

namespace HIS.Desktop.Plugins.Library.TreatmentEndTypeExt.SickLeave
{
    /// <summary>
    /// TK-713: pre-fill the administrative fields of the sick-leave dialog from the latest previous
    /// treatment of the same patient that was finished with the same end type ext.
    /// The ext type ID follows the dialog type: NGHI_OM = ID 1 ("Nghi viec huong BHXH", code "XH" at BV Me Kong,
    /// code may differ per site; ID 3 was merged into ID 1 in 2019), NGHI_DUONG_THAI = ID 2.
    /// </summary>
    public partial class frmSickLeave : FormBase
    {
        const string LangResourceName = "HIS.Desktop.Plugins.Library.TreatmentEndTypeExt.Resources.Lang";
        const string InheritSourceLangKey = "frmSickLeave.lblInheritSource.Text";
        const string InheritSourceDateFormat = "dd/MM/yyyy";

        private long GetCurrentEndTypeExtId()
        {
            try
            {
                if (this.type == FormEnum.TYPE.NGHI_OM)
                    return IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE_EXT.ID__NGHI_OM;
                if (this.type == FormEnum.TYPE.NGHI_DUONG_THAI)
                    return IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE_EXT.ID__NGHI_DUONG_THAI;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return 0;
        }

        /// <summary>
        /// Called only when the dialog has no data entered in this finish session.
        /// Skipped when the current treatment already saved this ext type (keep its own data).
        /// </summary>
        private void FillFromSourceTreatment()
        {
            try
            {
                SetInheritSourceText("");
                long extId = GetCurrentEndTypeExtId();
                if (this.treatment == null || extId <= 0 || this.treatment.TREATMENT_END_TYPE_EXT_ID == extId)
                    return;

                HIS_TREATMENT source = GetSourceTreatment(extId);
                if (source == null)
                    return;

                FillInheritFields(source);
                SetInheritSourceText(BuildInheritSourceText(source));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Source line is hidden unless the dialog was filled from a source treatment</summary>
        private void SetInheritSourceText(string text)
        {
            try
            {
                lblInheritSource.Text = text ?? "";
                lciInheritSource.Visibility = String.IsNullOrEmpty(text)
                    ? DevExpress.XtraLayout.Utils.LayoutVisibility.Never
                    : DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private HIS_TREATMENT GetSourceTreatment(long extId)
        {
            HIS_TREATMENT result = null;
            try
            {
                CommonParam param = new CommonParam();
                HisTreatmentFilter filter = new HisTreatmentFilter();
                filter.PATIENT_ID = this.treatment.PATIENT_ID;
                filter.TREATMENT_END_TYPE_EXT_ID = extId;
                Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => filter), filter));
                var treatments = new BackendAdapter(param).Get<List<HIS_TREATMENT>>("api/HisTreatment/Get", ApiConsumers.MosConsumer, filter, param);
                if (treatments != null)
                {
                    result = treatments
                        .Where(o => o.ID != this.treatment.ID && o.OUT_TIME.HasValue)
                        .OrderByDescending(o => o.OUT_TIME)
                        .FirstOrDefault();
                }
                Inventec.Common.Logging.LogSystem.Debug("TK-713 source treatment id: " + (result != null ? result.ID.ToString() : "none"));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>Inherited fields: empty in source => empty here. Per-treatment fields are not touched.</summary>
        private void FillInheritFields(HIS_TREATMENT source)
        {
            try
            {
                txtPatientMotherName.Text = source.TDL_PATIENT_MOTHER_NAME;
                txtPatientFatherName.Text = source.TDL_PATIENT_FATHER_NAME;
                txtRelativeName.Text = source.TDL_PATIENT_RELATIVE_NAME;
                cboRelativeType.EditValue = source.TDL_PATIENT_RELATIVE_TYPE;
                txtPatientWorkPlace.Text = source.TDL_PATIENT_WORK_PLACE;

                cboWorkPlace.EditValue = null;
                if (!String.IsNullOrWhiteSpace(source.TDL_PATIENT_WORK_PLACE_NAME))
                {
                    var workPlace = BackendDataWorker.Get<HIS_WORK_PLACE>().FirstOrDefault(o => o.WORK_PLACE_NAME == source.TDL_PATIENT_WORK_PLACE_NAME);
                    if (workPlace != null)
                        cboWorkPlace.EditValue = workPlace.ID;
                }

                txtCCCDNumber.Text = "";
                cboDateCCCD.EditValue = null;
                if (!String.IsNullOrEmpty(source.TDL_PATIENT_CCCD_NUMBER))
                {
                    txtCCCDNumber.Text = source.TDL_PATIENT_CCCD_NUMBER;
                    SetCccdDate(source.TDL_PATIENT_CCCD_DATE);
                }
                else if (!String.IsNullOrEmpty(source.TDL_PATIENT_PASSPORT_NUMBER))
                {
                    txtCCCDNumber.Text = source.TDL_PATIENT_PASSPORT_NUMBER;
                    SetCccdDate(source.TDL_PATIENT_PASSPORT_DATE);
                }

                txtSoThe.Text = FormatHeinCardForMask(source.SICK_HEIN_CARD_NUMBER);
                txtSoThe.Enabled = true;
                txtBhxhCode.Text = source.TDL_SOCIAL_INSURANCE_NUMBER;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void SetCccdDate(long? timeNumber)
        {
            try
            {
                if (!timeNumber.HasValue)
                    return;
                DateTime? dt = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(timeNumber.Value);
                if (dt.HasValue && dt.Value != DateTime.MinValue)
                    cboDateCCCD.DateTime = dt.Value;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private string BuildInheritSourceText(HIS_TREATMENT source)
        {
            try
            {
                string departmentName = "";
                if (source.END_DEPARTMENT_ID.HasValue)
                {
                    var department = BackendDataWorker.Get<HIS_DEPARTMENT>().FirstOrDefault(o => o.ID == source.END_DEPARTMENT_ID.Value);
                    if (department != null)
                        departmentName = department.DEPARTMENT_NAME;
                }

                string outDate = "";
                DateTime? outTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(source.OUT_TIME.Value);
                if (outTime.HasValue)
                    outDate = outTime.Value.ToString(InheritSourceDateFormat);

                ResourceManager langResource = new ResourceManager(LangResourceName, typeof(frmSickLeave).Assembly);
                string format = Inventec.Common.Resource.Get.Value(InheritSourceLangKey, langResource, Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
                return String.Format(format ?? "", departmentName, outDate);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return "";
        }
    }
}
