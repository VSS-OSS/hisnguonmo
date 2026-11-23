using DevExpress.XtraEditors;
using HIS.Desktop.Common;
using HIS.Desktop.Controls.Session;
using HIS.Desktop.LibraryMessage;
using HIS.Desktop.Plugins.TreatmentOutPaper.Worker;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using MOS.SDO;
using System;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.TreatmentOutPaper.TreatmentOutPaper
{
    /// <summary>
    /// Separate discharge paper (task 57943). Reads / writes HIS_TREATMENT_OUT_PAPER only.
    /// When the treatment has no paper yet, the fields are prefilled from HIS_TREATMENT / HIS_TREATMENT_EXT
    /// (the treatment finish data); nothing is written to those tables.
    /// </summary>
    public partial class frmTreatmentOutPaper : HIS.Desktop.Utility.FormBase
    {
        #region Declare
        private Inventec.Desktop.Common.Modules.Module currentModule;
        private long treatmentId;
        private DelegateRefreshData delegateRefresh;
        private HIS_TREATMENT currentTreatment;
        private HIS_TREATMENT_EXT currentTreatmentExt;
        private HIS_TREATMENT_OUT_PAPER currentOutPaper;
        private bool isDirty = false;
        private bool isFilling = false;
        #endregion

        public frmTreatmentOutPaper(Inventec.Desktop.Common.Modules.Module module, long treatmentId, DelegateRefreshData delegateRefresh)
            : base(module)
        {
            InitializeComponent();
            this.currentModule = module;
            this.treatmentId = treatmentId;
            this.delegateRefresh = delegateRefresh;
            SetIcon();
        }

        private void SetIcon()
        {
            try
            {
                string iconPath = System.IO.Path.Combine(
                    HIS.Desktop.LocalStorage.Location.ApplicationStoreLocation.ApplicationStartupPath,
                    System.Configuration.ConfigurationSettings.AppSettings["Inventec.Desktop.Icon"]);
                this.Icon = Icon.ExtractAssociatedIcon(iconPath);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void frmTreatmentOutPaper_Load(object sender, EventArgs e)
        {
            try
            {
                SetCaptionByLanguageKey();
                LoadData();
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SetCaptionByLanguageKey()
        {
            try
            {
                Resources.ResourceLanguageManager.LanguageResource = new ResourceManager(
                    "HIS.Desktop.Plugins.TreatmentOutPaper.Resources.Lang", typeof(frmTreatmentOutPaper).Assembly);
                this.Text = GetLang("frmTreatmentOutPaper.Text");
                this.lciTreatmentCode.Text = GetLang("frmTreatmentOutPaper.lciTreatmentCode.Text");
                this.lciPatientName.Text = GetLang("frmTreatmentOutPaper.lciPatientName.Text");
                this.lciTreatmentStatus.Text = GetLang("frmTreatmentOutPaper.lciTreatmentStatus.Text");
                this.lciTimeIn.Text = GetLang("frmTreatmentOutPaper.lciTimeIn.Text");
                this.lciTimeOut.Text = GetLang("frmTreatmentOutPaper.lciTimeOut.Text");
                this.lciTreatmentMethod.Text = GetLang("frmTreatmentOutPaper.lciTreatmentMethod.Text");
                this.lciAdvise.Text = GetLang("frmTreatmentOutPaper.lciAdvise.Text");
                this.lciClinicalNote.Text = GetLang("frmTreatmentOutPaper.lciClinicalNote.Text");
                this.lciSurgery.Text = GetLang("frmTreatmentOutPaper.lciSurgery.Text");
                this.lciSubclinicalResult.Text = GetLang("frmTreatmentOutPaper.lciSubclinicalResult.Text");
                this.btnSave.Text = GetLang("frmTreatmentOutPaper.btnSave.Text");
                this.btnPrint.Text = GetLang("frmTreatmentOutPaper.btnPrint.Text");
                this.btnPrint.ToolTip = GetLang("frmTreatmentOutPaper.btnPrint.ToolTip");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private string GetLang(string key)
        {
            return Inventec.Common.Resource.Get.Value(key, Resources.ResourceLanguageManager.LanguageResource,
                Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
        }

        private void LoadData()
        {
            CommonParam param = new CommonParam();
            try
            {
                WaitingManager.Show();
                this.currentTreatment = TreatmentOutPaperWorker.GetTreatment(this.treatmentId, param);
                this.currentTreatmentExt = TreatmentOutPaperWorker.GetTreatmentExt(this.treatmentId, param);
                this.currentOutPaper = TreatmentOutPaperWorker.GetOutPaper(this.treatmentId, param);
                WaitingManager.Hide();
                SessionManager.ProcessTokenLost(param);

                if (this.currentTreatment == null)
                {
                    XtraMessageBox.Show(Resources.ResourceMessage.KhongTimThayHoSo,
                        MessageUtil.GetMessage(LibraryMessage.Message.Enum.TieuDeCuaSoThongBaoLaThongBao),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SetEnableAction(false);
                    return;
                }

                FillTreatmentInfo();
                if (this.currentOutPaper != null)
                    FillFromOutPaper(this.currentOutPaper);
                else
                    FillFromTreatment();
                FillPaperStatus();
                this.isDirty = false;
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SetEnableAction(bool enable)
        {
            btnSave.Enabled = enable;
            btnPrint.Enabled = enable;
        }

        /// <summary>Treatment header: read-only (code, patient, status, time in / out).</summary>
        private void FillTreatmentInfo()
        {
            try
            {
                txtTreatmentCode.Text = this.currentTreatment.TREATMENT_CODE;
                txtPatientName.Text = this.currentTreatment.TDL_PATIENT_NAME;
                txtTreatmentStatus.Text = this.currentTreatment.IS_PAUSE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE
                    ? Resources.ResourceMessage.TrangThaiDaKetThuc
                    : Resources.ResourceMessage.TrangThaiDangDieuTri;
                dtTimeIn.EditValue = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(this.currentTreatment.IN_TIME);
                dtTimeOut.EditValue = this.currentTreatment.OUT_TIME.HasValue
                    ? Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(this.currentTreatment.OUT_TIME.Value)
                    : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void FillPaperStatus()
        {
            try
            {
                if (this.currentOutPaper == null)
                {
                    lblPaperStatus.Text = Resources.ResourceMessage.ChuaCoGiayRaVienRieng;
                }
                else
                {
                    string modifyTime = this.currentOutPaper.MODIFY_TIME.HasValue
                        ? Inventec.Common.DateTime.Convert.TimeNumberToTimeString(this.currentOutPaper.MODIFY_TIME.Value)
                        : "";
                    lblPaperStatus.Text = String.Format(Resources.ResourceMessage.GiayRaVienSuaLanCuoi,
                        modifyTime, this.currentOutPaper.MODIFIER);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Prefill from the treatment finish data (HIS_TREATMENT / HIS_TREATMENT_EXT).</summary>
        private void FillFromTreatment()
        {
            try
            {
                this.isFilling = true;
                txtTreatmentMethod.Text = this.currentTreatment != null ? this.currentTreatment.TREATMENT_METHOD : null;
                txtAdvise.Text = this.currentTreatment != null ? this.currentTreatment.ADVISE : null;
                txtSurgery.Text = this.currentTreatment != null ? this.currentTreatment.SURGERY : null;
                txtClinicalNote.Text = this.currentTreatmentExt != null ? this.currentTreatmentExt.CLINICAL_NOTE : null;
                txtSubclinicalResult.Text = this.currentTreatmentExt != null ? this.currentTreatmentExt.SUBCLINICAL_RESULT : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                this.isFilling = false;
            }
        }

        private void FillFromOutPaper(HIS_TREATMENT_OUT_PAPER paper)
        {
            try
            {
                this.isFilling = true;
                txtTreatmentMethod.Text = paper.TREATMENT_METHOD;
                txtAdvise.Text = paper.ADVISE;
                txtSurgery.Text = paper.SURGERY;
                txtClinicalNote.Text = paper.CLINICAL_NOTE;
                txtSubclinicalResult.Text = paper.SUBCLINICAL_RESULT;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                this.isFilling = false;
            }
        }

        private void txtContent_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (!this.isFilling) this.isDirty = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!btnSave.Enabled) return;
                btnSave.Enabled = false;
                try
                {
                    SaveProcess();
                }
                finally
                {
                    btnSave.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void bbtnSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            btnSave_Click(null, null);
        }

        /// <returns>true when saved successfully</returns>
        private bool SaveProcess()
        {
            bool success = false;
            CommonParam param = new CommonParam();
            try
            {
                if (this.currentTreatment == null) return false;
                HisTreatmentOutPaperSDO sdo = new HisTreatmentOutPaperSDO();
                sdo.TreatmentId = this.treatmentId;
                sdo.TreatmentMethod = GetText(txtTreatmentMethod);
                sdo.Advise = GetText(txtAdvise);
                sdo.Surgery = GetText(txtSurgery);
                sdo.ClinicalNote = GetText(txtClinicalNote);
                sdo.SubclinicalResult = GetText(txtSubclinicalResult);

                WaitingManager.Show();
                HIS_TREATMENT_OUT_PAPER result = TreatmentOutPaperWorker.Save(sdo, param);
                if (result != null)
                {
                    success = true;
                    // Re-load so that MODIFY_TIME / MODIFIER set by the database are shown.
                    this.currentOutPaper = TreatmentOutPaperWorker.GetOutPaper(this.treatmentId, new CommonParam()) ?? result;
                    this.isDirty = false;
                    FillPaperStatus();
                }
                WaitingManager.Hide();
                MessageManager.Show(this, param, success);
                SessionManager.ProcessTokenLost(param);

                // Audit is written by the backend (SDA_EVENT_LOG HisTreatment_SuaGiayRaVien).
                if (success && this.delegateRefresh != null)
                {
                    this.delegateRefresh();
                }
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return success;
        }

        private static string GetText(MemoEdit edit)
        {
            string text = edit.Text;
            return String.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.currentTreatment == null) return;
                if (this.isDirty)
                {
                    if (XtraMessageBox.Show(Resources.ResourceMessage.XacNhanLuuTruocKhiIn,
                            MessageUtil.GetMessage(LibraryMessage.Message.Enum.TieuDeCuaSoThongBaoLaThongBao),
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;
                    if (!SaveProcess()) return;
                }
                PrintOutPaper();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void bbtnPrint_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            btnPrint_Click(null, null);
        }
    }
}
