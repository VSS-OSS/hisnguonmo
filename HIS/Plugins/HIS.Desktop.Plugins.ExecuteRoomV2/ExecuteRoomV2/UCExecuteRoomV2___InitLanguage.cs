using System;
using System.Resources;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    public partial class UCExecuteRoomV2
    {
        /// <summary>
        /// Set captions by language. Called in Load after the combos are initialized.
        /// </summary>
        private void SetCaptionByLanguageKey()
        {
            try
            {
                HIS.Desktop.Plugins.ExecuteRoomV2.Resources.ResourceLanguageManager.LanguageResource = new ResourceManager(
                    "HIS.Desktop.Plugins.ExecuteRoomV2.Resources.Lang", typeof(UCExecuteRoomV2).Assembly);
                this.txtPatientKey.Properties.NullValuePrompt = GetLang("UCExecuteRoomV2.txtPatientKey.Properties.NullValuePrompt");
                this.txtSearchKey.Properties.NullValuePrompt = GetLang("UCExecuteRoomV2.txtSearchKey.Properties.NullValuePrompt");
                this.btnSearch.Text = GetLang("UCExecuteRoomV2.btnSearch.Text");
                this.btnRefresh.Text = GetLang("UCExecuteRoomV2.btnRefresh.Text");
                this.colCall.Caption = GetLang("UCExecuteRoomV2.colCall.Caption");
                this.colCall.ToolTip = GetLang("UCExecuteRoomV2.colCall.ToolTip");
                this.colSTT.Caption = GetLang("UCExecuteRoomV2.colSTT.Caption");
                this.colSTT.ToolTip = GetLang("UCExecuteRoomV2.colSTT.ToolTip");
                // icon column: no caption, the name is the tooltip of the header (and the caption in Excel)
                this.colStatus.Caption = " ";
                this.colStatus.ToolTip = GetLang("UCExecuteRoomV2.colStatus.Caption");
                this.colPatientName.Caption = GetLang("UCExecuteRoomV2.colPatientName.Caption");
                this.colBarcode.Caption = GetLang("UCExecuteRoomV2.colBarcode.Caption");
                this.colBarcode.ToolTip = GetLang("UCExecuteRoomV2.colBarcode.ToolTip");
                this.colAccessionNumber.Caption = GetLang("UCExecuteRoomV2.colAccessionNumber.Caption");
                this.colAccessionNumber.ToolTip = GetLang("UCExecuteRoomV2.colAccessionNumber.ToolTip");
                this.colPrint.Caption = GetLang("UCExecuteRoomV2.colPrint.Caption");
                this.colPrint.ToolTip = GetLang("UCExecuteRoomV2.colPrint.ToolTip");
                this.colServiceCode.Caption = GetLang("UCExecuteRoomV2.colServiceCode.Caption");
                this.colServiceCode.ToolTip = GetLang("UCExecuteRoomV2.colServiceCode.ToolTip");
                this.colServiceName.Caption = GetLang("UCExecuteRoomV2.colServiceName.Caption");
                this.colBeginTime.Caption = GetLang("UCExecuteRoomV2.colBeginTime.Caption");
                this.colBeginTime.ToolTip = GetLang("UCExecuteRoomV2.colBeginTime.ToolTip");
                this.colEndTime.Caption = GetLang("UCExecuteRoomV2.colEndTime.Caption");
                this.colEndTime.ToolTip = GetLang("UCExecuteRoomV2.colEndTime.ToolTip");
                this.colPrice.Caption = GetLang("UCExecuteRoomV2.colPrice.Caption");
                this.colInstructionNote.Caption = GetLang("UCExecuteRoomV2.colInstructionNote.Caption");
                this.colDob.Caption = GetLang("UCExecuteRoomV2.colDob.Caption");
                this.colDob.ToolTip = GetLang("UCExecuteRoomV2.colDob.ToolTip");
                this.colGender.Caption = GetLang("UCExecuteRoomV2.colGender.Caption");
                this.colGender.ToolTip = GetLang("UCExecuteRoomV2.colGender.ToolTip");
                this.colPatientCode.Caption = GetLang("UCExecuteRoomV2.colPatientCode.Caption");
                this.colPatientCode.ToolTip = GetLang("UCExecuteRoomV2.colPatientCode.ToolTip");
                this.colTreatmentCode.Caption = GetLang("UCExecuteRoomV2.colTreatmentCode.Caption");
                this.colServiceReqCode.Caption = GetLang("UCExecuteRoomV2.colServiceReqCode.Caption");
                this.colDepartment.Caption = GetLang("UCExecuteRoomV2.colDepartment.Caption");
                this.colRoom.Caption = GetLang("UCExecuteRoomV2.colRoom.Caption");
                this.colIntructionTime.Caption = GetLang("UCExecuteRoomV2.colIntructionTime.Caption");
                this.colIntructionTime.ToolTip = GetLang("UCExecuteRoomV2.colIntructionTime.ToolTip");
                this.colPatientType.Caption = GetLang("UCExecuteRoomV2.colPatientType.Caption");
                this.colMachine.Caption = GetLang("UCExecuteRoomV2.colMachine.Caption");
                SetChipCaptions(false);
                this.btnExportExcel.Text = GetLang("UCExecuteRoomV2.btnExportExcel.Text");
                this.btnAddService.ToolTip = GetLang("UCExecuteRoomV2.btnAddService.ToolTip");
                this.btnAddService.Text = GetLang("UCExecuteRoomV2.btnAddService.Text");
                this.chkPriorityTime.ToolTip = GetLang("UCExecuteRoomV2.chkPriorityTime.ToolTip");
                this.chkPriorityTime.Properties.Caption = GetLang("UCExecuteRoomV2.chkPriorityTime.Properties.Caption");
                this.chkScreenSaver.Properties.Caption = GetLang("UCExecuteRoomV2.chkScreenSaver.Properties.Caption");
                this.btnCallPatient.Text = GetLang("UCExecuteRoomV2.btnCallPatient.Text");
                this.btnRecallPatient.Text = GetLang("UCExecuteRoomV2.btnRecallPatient.Text");
                this.btnMissCall.ToolTip = GetLang("UCExecuteRoomV2.btnMissCall.ToolTip");
                this.btnMissCall.Text = GetLang("UCExecuteRoomV2.btnMissCall.Text");
                this.btnNotEnter.ToolTip = GetLang("UCExecuteRoomV2.btnNotEnter.ToolTip");
                this.btnNotEnter.Text = GetLang("UCExecuteRoomV2.btnNotEnter.Text");
                this.txtGateNumber.Properties.NullValuePrompt = GetLang("UCExecuteRoomV2.txtGateNumber.Properties.NullValuePrompt");
                this.txtStepNumber.Properties.NullValuePrompt = GetLang("UCExecuteRoomV2.txtStepNumber.Properties.NullValuePrompt");
                this.txtSecretaryLoginname.Properties.NullValuePrompt = GetLang("UCExecuteRoomV2.txtSecretaryLoginname.Properties.NullValuePrompt");
                this.btnUnStart.Text = GetLang("UCExecuteRoomV2.btnUnStart.Text");
                this.btnServiceReqList.Text = GetLang("UCExecuteRoomV2.btnServiceReqList.Text");
                this.btnTreatmentHistory.Text = GetLang("UCExecuteRoomV2.btnTreatmentHistory.Text");
                this.btnRoomTran.Text = GetLang("UCExecuteRoomV2.btnRoomTran.Text");
                this.btnBordereau.Text = GetLang("UCExecuteRoomV2.btnBordereau.Text");
                this.btnProcess.Text = GetLang("UCExecuteRoomV2.btnProcess.Text");
                this.lciCboTimeType.Text = GetLang("UCExecuteRoomV2.lciCboTimeType.Text");
                this.lciCboStatus.Text = GetLang("UCExecuteRoomV2.lciCboStatus.Text");
                this.lciCboDepartment.Text = GetLang("UCExecuteRoomV2.lciCboDepartment.Text");
                this.lciCboRoom.Text = GetLang("UCExecuteRoomV2.lciCboRoom.Text");
                this.lciCboPatientType.Text = GetLang("UCExecuteRoomV2.lciCboPatientType.Text");
                this.lciTxtPatientKey.Text = GetLang("UCExecuteRoomV2.lciTxtPatientKey.Text");
                this.lciTxtSearchKey.Text = GetLang("UCExecuteRoomV2.lciTxtSearchKey.Text");
                this.lciCboServiceType.Text = GetLang("UCExecuteRoomV2.lciCboServiceType.Text");
                this.lciCboMachine.Text = GetLang("UCExecuteRoomV2.lciCboMachine.Text");
                this.lciCboGender.Text = GetLang("UCExecuteRoomV2.lciCboGender.Text");
                this.lciCboService.Text = GetLang("UCExecuteRoomV2.lciCboService.Text");
                this.lciCboTreatmentType.Text = GetLang("UCExecuteRoomV2.lciCboTreatmentType.Text");
                this.lciCboKskContract.Text = GetLang("UCExecuteRoomV2.lciCboKskContract.Text");
                this.lciCboSubclinicalPres.Text = GetLang("UCExecuteRoomV2.lciCboSubclinicalPres.Text");
                this.lciCboSubclinicalPres.OptionsToolTip.ToolTip = GetLang("UCExecuteRoomV2.lciCboSubclinicalPres.ToolTip");
                this.lciCboInDebt.Text = GetLang("UCExecuteRoomV2.lciCboInDebt.Text");
                this.chkIsResult.Properties.Caption = GetLang("UCExecuteRoomV2.chkIsResult.Properties.Caption");
                this.chkIsResult.ToolTip = GetLang("UCExecuteRoomV2.chkIsResult.ToolTip");
                this.chkAutoReload.Properties.Caption = GetLang("UCExecuteRoomV2.chkAutoReload.Properties.Caption");
                this.chkAutoReload.ToolTip = GetLang("UCExecuteRoomV2.chkAutoReload.ToolTip");
                this.btnDepositReq.Text = GetLang("UCExecuteRoomV2.btnDepositReq.Text");
                this.lciLblInfoPatientName.Text = GetLang("UCExecuteRoomV2.lciLblInfoPatientName.Text");
                this.lciLblInfoPatientCode.Text = GetLang("UCExecuteRoomV2.lciLblInfoPatientCode.Text");
                this.lciLblInfoDob.Text = GetLang("UCExecuteRoomV2.lciLblInfoDob.Text");
                this.lciLblInfoGender.Text = GetLang("UCExecuteRoomV2.lciLblInfoGender.Text");
                this.lciLblInfoAge.Text = GetLang("UCExecuteRoomV2.lciLblInfoAge.Text");
                this.lciLblInfoPatientType.Text = GetLang("UCExecuteRoomV2.lciLblInfoPatientType.Text");
                this.lciLblInfoBloodType.Text = GetLang("UCExecuteRoomV2.lciLblInfoBloodType.Text");
                this.lciLblInfoStatus.Text = GetLang("UCExecuteRoomV2.lciLblInfoStatus.Text");
                this.lciLblInfoAddress.Text = GetLang("UCExecuteRoomV2.lciLblInfoAddress.Text");
                this.lciLblInfoInDepartment.Text = GetLang("UCExecuteRoomV2.lciLblInfoInDepartment.Text");
                this.lciLblInfoHeinCard.Text = GetLang("UCExecuteRoomV2.lciLblInfoHeinCard.Text");
                this.lciLblInfoIcdMain.Text = GetLang("UCExecuteRoomV2.lciLblInfoIcdMain.Text");
                this.lciLblInfoIcdSub.Text = GetLang("UCExecuteRoomV2.lciLblInfoIcdSub.Text");
                this.lciLblInfoNote.Text = GetLang("UCExecuteRoomV2.lciLblInfoNote.Text");
                this.lciLblInfoPhone.Text = GetLang("UCExecuteRoomV2.lciLblInfoPhone.Text");
                this.lciLblInfoExamEndType.Text = GetLang("UCExecuteRoomV2.lciLblInfoExamEndType.Text");
                this.lciLblInfoExamTreatmentEndType.Text = GetLang("UCExecuteRoomV2.lciLblInfoExamTreatmentEndType.Text");
                this.lciLblInfoExamTreatmentResult.Text = GetLang("UCExecuteRoomV2.lciLblInfoExamTreatmentResult.Text");
                this.lciLblInfoTransferInMediOrg.Text = GetLang("UCExecuteRoomV2.lciLblInfoTransferInMediOrg.Text");
                this.lcgPatientInfo.Text = GetLang("UCExecuteRoomV2.lcgPatientInfo.Text");
                this.lciLblAdditionTotal.Text = GetLang("UCExecuteRoomV2.lciLblAdditionTotal.Text");
                this.lcgAddition.Text = GetLang("UCExecuteRoomV2.lcgAddition.Text");
                this.lcgDocumentReq.Text = GetLang("UCExecuteRoomV2.lcgDocumentReq.Text");
                this.lcgDocumentResult.Text = GetLang("UCExecuteRoomV2.lcgDocumentResult.Text");
                this.lciLblServiceReqCount.Text = GetLang("UCExecuteRoomV2.lciLblServiceReqCount.Text");
                this.lciLblSereServCount.Text = GetLang("UCExecuteRoomV2.lciLblSereServCount.Text");
                this.lciTxtCallPatientCPA.Text = GetLang("UCExecuteRoomV2.lciTxtCallPatientCPA.Text");
                this.lciTxtSecretaryLoginname.Text = GetLang("UCExecuteRoomV2.lciTxtSecretaryLoginname.Text");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Get a text of this plugin by key (Resources/Lang.*.resx).
        /// </summary>
        private string GetLang(string key)
        {
            try
            {
                if (HIS.Desktop.Plugins.ExecuteRoomV2.Resources.ResourceLanguageManager.LanguageResource == null)
                {
                    HIS.Desktop.Plugins.ExecuteRoomV2.Resources.ResourceLanguageManager.LanguageResource = new ResourceManager(
                        "HIS.Desktop.Plugins.ExecuteRoomV2.Resources.Lang", typeof(UCExecuteRoomV2).Assembly);
                }
                return Inventec.Common.Resource.Get.Value(key, HIS.Desktop.Plugins.ExecuteRoomV2.Resources.ResourceLanguageManager.LanguageResource,
                    Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return "";
        }
    }
}
