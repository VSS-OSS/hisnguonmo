namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    partial class UCExecuteRoomV2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCExecuteRoomV2));
            this.imageCollectionMenu = new DevExpress.Utils.ImageCollection(this.components);
            this.imageListStatus = new System.Windows.Forms.ImageList(this.components);
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.cboTimeType = new DevExpress.XtraEditors.GridLookUpEdit();
            this.dtTimeFrom = new DevExpress.XtraEditors.DateEdit();
            this.dtTimeTo = new DevExpress.XtraEditors.DateEdit();
            this.cboStatus = new DevExpress.XtraEditors.GridLookUpEdit();
            this.cboDepartment = new DevExpress.XtraEditors.GridLookUpEdit();
            this.cboRoom = new DevExpress.XtraEditors.GridLookUpEdit();
            this.cboPatientType = new DevExpress.XtraEditors.GridLookUpEdit();
            this.txtPatientKey = new DevExpress.XtraEditors.TextEdit();
            this.txtSearchKey = new DevExpress.XtraEditors.TextEdit();
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.cboMachine = new DevExpress.XtraEditors.GridLookUpEdit();
            this.cboServiceType = new DevExpress.XtraEditors.GridLookUpEdit();
            this.cboGender = new DevExpress.XtraEditors.GridLookUpEdit();
            this.cboService = new DevExpress.XtraEditors.GridLookUpEdit();
            this.cboTreatmentType = new DevExpress.XtraEditors.GridLookUpEdit();
            this.cboKskContract = new DevExpress.XtraEditors.GridLookUpEdit();
            this.cboSubclinicalPres = new DevExpress.XtraEditors.GridLookUpEdit();
            this.cboInDebt = new DevExpress.XtraEditors.GridLookUpEdit();
            this.chkIsResult = new DevExpress.XtraEditors.CheckEdit();
            this.chkAutoReload = new DevExpress.XtraEditors.CheckEdit();
            this.btnDepositReq = new DevExpress.XtraEditors.SimpleButton();
            this.btnCardAll = new DevExpress.XtraEditors.CheckButton();
            this.btnCardWait = new DevExpress.XtraEditors.CheckButton();
            this.btnCardDoing = new DevExpress.XtraEditors.CheckButton();
            this.btnCardDone = new DevExpress.XtraEditors.CheckButton();
            this.btnCardNotFinished = new DevExpress.XtraEditors.CheckButton();
            this.btnCardMissCall = new DevExpress.XtraEditors.CheckButton();
            this.gridControlSereServ = new DevExpress.XtraGrid.GridControl();
            this.gridViewSereServ = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.repositoryItemBtnBarcode = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            this.repositoryItemBtnPrint = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            this.colCall = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSTT = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPatientName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBarcode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAccessionNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrint = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colServiceCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colServiceName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBeginTime = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEndTime = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrice = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colInstructionNote = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDob = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGender = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPatientCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTreatmentCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colServiceReqCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDepartment = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colRoom = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIntructionTime = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPatientType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMachine = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lblPageInfo = new DevExpress.XtraEditors.LabelControl();
            this.ucPaging1 = new Inventec.UC.Paging.UcPaging();
            this.btnExportExcel = new DevExpress.XtraEditors.SimpleButton();
            this.lblInfoPatientName = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoPatientCode = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoGender = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoAge = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoStatus = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoBloodType = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoDob = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoPatientType = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoAddress = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoInDepartment = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoHeinCard = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoIcdMain = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoIcdSub = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoNote = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoPhone = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoExamEndType = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoExamTreatmentEndType = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoExamTreatmentResult = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoTransferInMediOrg = new DevExpress.XtraEditors.LabelControl();
            this.tabAdditionType = new DevExpress.XtraTab.XtraTabControl();
            this.ucViewEmrDocumentReq = new HIS.UC.ViewEmrDocument.UcEmrDocument.UcViewEmrDocument();
            this.ucViewEmrDocumentResult = new HIS.UC.ViewEmrDocument.UcEmrDocument.UcViewEmrDocument();
            this.panelAdditionTree = new DevExpress.XtraEditors.PanelControl();
            this.imageCollectionTree = new DevExpress.Utils.ImageCollection(this.components);
            this.repositoryItemButtonResend = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            this.gridControlExam = new DevExpress.XtraGrid.GridControl();
            this.gridViewExam = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.repositoryItemMemoExam = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            this.colExamLabel = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colExamValue = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lblAdditionTotal = new DevExpress.XtraEditors.LabelControl();
            this.btnAddService = new DevExpress.XtraEditors.SimpleButton();
            this.lblServiceReqCount = new DevExpress.XtraEditors.LabelControl();
            this.lblSereServCount = new DevExpress.XtraEditors.LabelControl();
            this.chkPriorityTime = new DevExpress.XtraEditors.CheckEdit();
            this.chkScreenSaver = new DevExpress.XtraEditors.CheckEdit();
            this.btnCallPatient = new DevExpress.XtraEditors.SimpleButton();
            this.btnRecallPatient = new DevExpress.XtraEditors.SimpleButton();
            this.btnMissCall = new DevExpress.XtraEditors.SimpleButton();
            this.btnNotEnter = new DevExpress.XtraEditors.SimpleButton();
            this.txtGateNumber = new DevExpress.XtraEditors.TextEdit();
            this.txtStepNumber = new DevExpress.XtraEditors.TextEdit();
            this.txtCallPatientCPA = new DevExpress.XtraEditors.LabelControl();
            this.txtSecretaryLoginname = new DevExpress.XtraEditors.TextEdit();
            this.cboSecretary = new DevExpress.XtraEditors.GridLookUpEdit();
            this.btnUnStart = new DevExpress.XtraEditors.SimpleButton();
            this.btnServiceReqList = new DevExpress.XtraEditors.SimpleButton();
            this.btnTreatmentHistory = new DevExpress.XtraEditors.SimpleButton();
            this.btnRoomTran = new DevExpress.XtraEditors.SimpleButton();
            this.btnBordereau = new DevExpress.XtraEditors.SimpleButton();
            this.btnProcess = new DevExpress.XtraEditors.SimpleButton();
            this.lciCboTimeType = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciDtTimeFrom = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciDtTimeTo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCboStatus = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCboDepartment = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCboRoom = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCboPatientType = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnSearch = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciTxtPatientKey = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciTxtSearchKey = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCboServiceType = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCboMachine = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCboGender = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnRefresh = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnCardAll = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnCardWait = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnCardDoing = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnCardDone = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnCardNotFinished = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnCardMissCall = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lciGridControlSereServ = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblPageInfo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciUcPaging1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnExportExcel = new DevExpress.XtraLayout.LayoutControlItem();
            this.splitterMain = new DevExpress.XtraLayout.SplitterItem();
            this.lcgPatientInfo = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciLblInfoPatientName = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoPatientCode = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoDob = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoGender = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoAge = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoPatientType = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoBloodType = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoStatus = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoAddress = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoInDepartment = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoHeinCard = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoIcdMain = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoIcdSub = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoNote = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoPhone = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoExamEndType = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoExamTreatmentEndType = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoExamTreatmentResult = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblInfoTransferInMediOrg = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciTabAdditionType = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciEmrDocumentReq = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciEmrDocumentResult = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcgDocumentReq = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcgDocumentResult = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcgFilter = new DevExpress.XtraLayout.LayoutControlGroup();
            this.tabRightBottom = new DevExpress.XtraLayout.TabbedControlGroup();
            this.splitterInfo = new DevExpress.XtraLayout.SplitterItem();
            this.lcgAddition = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciGridControlAddition = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciGridControlExam = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblAdditionTotal = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lciBtnAddService = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblServiceReqCount = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciLblSereServCount = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciChkPriorityTime = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciChkScreenSaver = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCboService = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCboTreatmentType = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCboKskContract = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCboSubclinicalPres = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCboInDebt = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciChkIsResult = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciChkAutoReload = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnDepositReq = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciTxtCallPatientCPA = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciTxtSecretaryLoginname = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciCboSecretary = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnCallPatient = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnRecallPatient = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnMissCall = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnNotEnter = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciTxtGateNumber = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciTxtStepNumber = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceInfo = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lciBtnUnStart = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnServiceReqList = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnTreatmentHistory = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnRoomTran = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnBordereau = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBtnProcess = new DevExpress.XtraLayout.LayoutControlItem();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            ((System.ComponentModel.ISupportInitialize)(this.imageCollectionMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboTimeType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTimeFrom.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTimeFrom.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTimeTo.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTimeTo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboStatus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboDepartment.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboRoom.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboPatientType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPatientKey.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSearchKey.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboMachine.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboServiceType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboGender.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboService.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboTreatmentType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboKskContract.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboSubclinicalPres.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboInDebt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsResult.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkAutoReload.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlSereServ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewSereServ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemBtnBarcode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemBtnPrint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelAdditionTree)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageCollectionTree)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemButtonResend)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlExam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewExam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoExam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPriorityTime.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkScreenSaver.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGateNumber.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtStepNumber.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSecretaryLoginname.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboSecretary.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboTimeType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciDtTimeFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciDtTimeTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboDepartment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboRoom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboPatientType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTxtPatientKey)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTxtSearchKey)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboServiceType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboMachine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboGender)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnRefresh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnCardAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnCardWait)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnCardDoing)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnCardDone)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnCardNotFinished)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnCardMissCall)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciGridControlSereServ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblPageInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUcPaging1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnExportExcel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcgPatientInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoPatientName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoPatientCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoDob)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoGender)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoPatientType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoBloodType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoAddress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoInDepartment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoHeinCard)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoIcdMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoIcdSub)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoNote)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoPhone)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoExamEndType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoExamTreatmentEndType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoExamTreatmentResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoTransferInMediOrg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTabAdditionType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEmrDocumentReq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEmrDocumentResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcgDocumentReq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcgDocumentResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcgFilter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabRightBottom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabAdditionType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcgAddition)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciGridControlAddition)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciGridControlExam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblAdditionTotal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnAddService)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblServiceReqCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblSereServCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciChkPriorityTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciChkScreenSaver)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboService)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboTreatmentType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboKskContract)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboSubclinicalPres)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboInDebt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciChkIsResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciChkAutoReload)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnDepositReq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTxtCallPatientCPA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTxtSecretaryLoginname)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboSecretary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnCallPatient)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnRecallPatient)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnMissCall)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnNotEnter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTxtGateNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTxtStepNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnUnStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnServiceReqList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnTreatmentHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnRoomTran)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnBordereau)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnProcess)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            this.SuspendLayout();
            //
            // imageCollectionMenu
            //
            this.imageCollectionMenu.ImageStream = ((DevExpress.Utils.ImageCollectionStreamer)(resources.GetObject("imageCollectionMenu.ImageStream")));
            //
            // imageListStatus
            //
            this.imageListStatus.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListStatus.ImageStream")));
            this.imageListStatus.TransparentColor = System.Drawing.Color.Transparent;
            //
            // barManager1
            //
            this.barManager1.Form = this;
            this.barManager1.Images = this.imageCollectionMenu;
            //
            // layoutControl1
            //
            this.layoutControl1.Controls.Add(this.cboTimeType);
            this.layoutControl1.Controls.Add(this.dtTimeFrom);
            this.layoutControl1.Controls.Add(this.dtTimeTo);
            this.layoutControl1.Controls.Add(this.cboStatus);
            this.layoutControl1.Controls.Add(this.cboDepartment);
            this.layoutControl1.Controls.Add(this.cboRoom);
            this.layoutControl1.Controls.Add(this.cboPatientType);
            this.layoutControl1.Controls.Add(this.txtPatientKey);
            this.layoutControl1.Controls.Add(this.txtSearchKey);
            this.layoutControl1.Controls.Add(this.btnSearch);
            this.layoutControl1.Controls.Add(this.btnRefresh);
            this.layoutControl1.Controls.Add(this.cboMachine);
            this.layoutControl1.Controls.Add(this.cboServiceType);
            this.layoutControl1.Controls.Add(this.cboGender);
            this.layoutControl1.Controls.Add(this.cboService);
            this.layoutControl1.Controls.Add(this.cboTreatmentType);
            this.layoutControl1.Controls.Add(this.cboKskContract);
            this.layoutControl1.Controls.Add(this.cboSubclinicalPres);
            this.layoutControl1.Controls.Add(this.cboInDebt);
            this.layoutControl1.Controls.Add(this.chkIsResult);
            this.layoutControl1.Controls.Add(this.chkAutoReload);
            this.layoutControl1.Controls.Add(this.btnDepositReq);
            this.layoutControl1.Controls.Add(this.btnCardAll);
            this.layoutControl1.Controls.Add(this.btnCardWait);
            this.layoutControl1.Controls.Add(this.btnCardDoing);
            this.layoutControl1.Controls.Add(this.btnCardDone);
            this.layoutControl1.Controls.Add(this.btnCardNotFinished);
            this.layoutControl1.Controls.Add(this.btnCardMissCall);
            this.layoutControl1.Controls.Add(this.gridControlSereServ);
            this.layoutControl1.Controls.Add(this.lblPageInfo);
            this.layoutControl1.Controls.Add(this.ucPaging1);
            this.layoutControl1.Controls.Add(this.btnExportExcel);
            this.layoutControl1.Controls.Add(this.lblInfoPatientName);
            this.layoutControl1.Controls.Add(this.lblInfoPatientCode);
            this.layoutControl1.Controls.Add(this.lblInfoGender);
            this.layoutControl1.Controls.Add(this.lblInfoAge);
            this.layoutControl1.Controls.Add(this.lblInfoStatus);
            this.layoutControl1.Controls.Add(this.lblInfoBloodType);
            this.layoutControl1.Controls.Add(this.lblInfoDob);
            this.layoutControl1.Controls.Add(this.lblInfoPatientType);
            this.layoutControl1.Controls.Add(this.lblInfoAddress);
            this.layoutControl1.Controls.Add(this.lblInfoInDepartment);
            this.layoutControl1.Controls.Add(this.lblInfoHeinCard);
            this.layoutControl1.Controls.Add(this.lblInfoIcdMain);
            this.layoutControl1.Controls.Add(this.lblInfoIcdSub);
            this.layoutControl1.Controls.Add(this.lblInfoNote);
            this.layoutControl1.Controls.Add(this.lblInfoPhone);
            this.layoutControl1.Controls.Add(this.lblInfoExamEndType);
            this.layoutControl1.Controls.Add(this.lblInfoExamTreatmentEndType);
            this.layoutControl1.Controls.Add(this.lblInfoExamTreatmentResult);
            this.layoutControl1.Controls.Add(this.lblInfoTransferInMediOrg);
            this.layoutControl1.Controls.Add(this.tabAdditionType);
            this.layoutControl1.Controls.Add(this.ucViewEmrDocumentReq);
            this.layoutControl1.Controls.Add(this.ucViewEmrDocumentResult);
            this.layoutControl1.Controls.Add(this.panelAdditionTree);
            this.layoutControl1.Controls.Add(this.gridControlExam);
            this.layoutControl1.Controls.Add(this.lblAdditionTotal);
            this.layoutControl1.Controls.Add(this.btnAddService);
            this.layoutControl1.Controls.Add(this.lblServiceReqCount);
            this.layoutControl1.Controls.Add(this.lblSereServCount);
            this.layoutControl1.Controls.Add(this.chkPriorityTime);
            this.layoutControl1.Controls.Add(this.chkScreenSaver);
            this.layoutControl1.Controls.Add(this.btnCallPatient);
            this.layoutControl1.Controls.Add(this.btnRecallPatient);
            this.layoutControl1.Controls.Add(this.btnMissCall);
            this.layoutControl1.Controls.Add(this.btnNotEnter);
            this.layoutControl1.Controls.Add(this.txtGateNumber);
            this.layoutControl1.Controls.Add(this.txtStepNumber);
            this.layoutControl1.Controls.Add(this.txtCallPatientCPA);
            this.layoutControl1.Controls.Add(this.txtSecretaryLoginname);
            this.layoutControl1.Controls.Add(this.cboSecretary);
            this.layoutControl1.Controls.Add(this.btnUnStart);
            this.layoutControl1.Controls.Add(this.btnServiceReqList);
            this.layoutControl1.Controls.Add(this.btnTreatmentHistory);
            this.layoutControl1.Controls.Add(this.btnRoomTran);
            this.layoutControl1.Controls.Add(this.btnBordereau);
            this.layoutControl1.Controls.Add(this.btnProcess);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.Root;
            this.layoutControl1.Size = new System.Drawing.Size(1366, 700);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            this.layoutControl1.OptionsView.AlwaysScrollActiveControlIntoView = false;
            //
            // cboTimeType
            //
            this.cboTimeType.Name = "cboTimeType";
            this.cboTimeType.StyleController = this.layoutControl1;
            this.cboTimeType.TabIndex = 1;
            this.cboTimeType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboTimeType.Properties.NullText = "";
            this.cboTimeType.EditValueChanged += new System.EventHandler(this.cboTimeType_EditValueChanged);
            //
            // dtTimeFrom
            //
            this.dtTimeFrom.Name = "dtTimeFrom";
            this.dtTimeFrom.StyleController = this.layoutControl1;
            this.dtTimeFrom.TabIndex = 2;
            this.dtTimeFrom.EditValue = null;
            this.dtTimeFrom.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtTimeFrom.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtTimeFrom.Properties.Mask.EditMask = "dd/MM/yyyy";
            this.dtTimeFrom.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.dtTimeFrom.EditValueChanged += new System.EventHandler(this.cboFilter_EditValueChanged);
            this.dtTimeFrom.Properties.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Right));
            this.dtTimeFrom.Properties.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Left));
            this.dtTimeFrom.Properties.Buttons[0].IsDefaultButton = true;
            this.dtTimeFrom.Properties.Buttons[1].IsLeft = true;
            this.dtTimeFrom.Properties.Buttons[2].IsLeft = true;
            this.dtTimeFrom.Properties.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.dtTimeFrom_ButtonClick);
            //
            // dtTimeTo
            //
            this.dtTimeTo.Name = "dtTimeTo";
            this.dtTimeTo.StyleController = this.layoutControl1;
            this.dtTimeTo.TabIndex = 3;
            this.dtTimeTo.EditValue = null;
            this.dtTimeTo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtTimeTo.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtTimeTo.Properties.Mask.EditMask = "dd/MM/yyyy";
            this.dtTimeTo.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.dtTimeTo.EditValueChanged += new System.EventHandler(this.cboFilter_EditValueChanged);
            //
            // cboStatus
            //
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.StyleController = this.layoutControl1;
            this.cboStatus.TabIndex = 4;
            this.cboStatus.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboStatus.Properties.NullText = "";
            this.cboStatus.EditValueChanged += new System.EventHandler(this.cboStatus_EditValueChanged);
            //
            // cboDepartment
            //
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.StyleController = this.layoutControl1;
            this.cboDepartment.TabIndex = 5;
            this.cboDepartment.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.cboDepartment.Properties.NullText = "";
            this.cboDepartment.Properties.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.cboFilter_ButtonClick);
            this.cboDepartment.EditValueChanged += new System.EventHandler(this.cboFilter_EditValueChanged);
            //
            // cboRoom
            //
            this.cboRoom.Name = "cboRoom";
            this.cboRoom.StyleController = this.layoutControl1;
            this.cboRoom.TabIndex = 6;
            this.cboRoom.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.cboRoom.Properties.NullText = "";
            this.cboRoom.Properties.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.cboFilter_ButtonClick);
            this.cboRoom.EditValueChanged += new System.EventHandler(this.cboFilter_EditValueChanged);
            //
            // cboPatientType
            //
            this.cboPatientType.Name = "cboPatientType";
            this.cboPatientType.StyleController = this.layoutControl1;
            this.cboPatientType.TabIndex = 7;
            this.cboPatientType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.cboPatientType.Properties.NullText = "";
            this.cboPatientType.Properties.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.cboFilter_ButtonClick);
            this.cboPatientType.EditValueChanged += new System.EventHandler(this.cboFilter_EditValueChanged);
            //
            // txtPatientKey
            //
            this.txtPatientKey.Name = "txtPatientKey";
            this.txtPatientKey.StyleController = this.layoutControl1;
            this.txtPatientKey.TabIndex = 8;
            this.txtPatientKey.Properties.NullValuePrompt = "Mã BN (F8), tên BN, mã giường đang nằm";
            this.txtPatientKey.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtPatientKey.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtFilter_KeyDown);
            //
            // txtSearchKey
            //
            this.txtSearchKey.Name = "txtSearchKey";
            this.txtSearchKey.StyleController = this.layoutControl1;
            this.txtSearchKey.TabIndex = 9;
            this.txtSearchKey.Properties.NullValuePrompt = "Từ khóa (F2)";
            this.txtSearchKey.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtSearchKey.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtFilter_KeyDown);
            //
            // btnSearch
            //
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.StyleController = this.layoutControl1;
            this.btnSearch.TabIndex = 10;
            this.btnSearch.Text = "Tìm (Ctrl F)";
            this.btnSearch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.StyleController = this.layoutControl1;
            this.btnRefresh.TabIndex = 11;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // cboMachine
            //
            this.cboMachine.Name = "cboMachine";
            this.cboMachine.StyleController = this.layoutControl1;
            this.cboMachine.TabIndex = 12;
            this.cboMachine.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.cboMachine.Properties.NullText = "";
            this.cboMachine.Properties.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.cboFilter_ButtonClick);
            this.cboMachine.EditValueChanged += new System.EventHandler(this.cboLocalFilter_EditValueChanged);
            //
            // cboServiceType
            //
            this.cboServiceType.Name = "cboServiceType";
            this.cboServiceType.StyleController = this.layoutControl1;
            this.cboServiceType.TabIndex = 13;
            this.cboServiceType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.cboServiceType.Properties.NullText = "";
            this.cboServiceType.Properties.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.cboFilter_ButtonClick);
            this.cboServiceType.EditValueChanged += new System.EventHandler(this.cboFilter_EditValueChanged);
            //
            // cboGender
            //
            this.cboGender.Name = "cboGender";
            this.cboGender.StyleController = this.layoutControl1;
            this.cboGender.TabIndex = 14;
            this.cboGender.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.cboGender.Properties.NullText = "";
            this.cboGender.Properties.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.cboFilter_ButtonClick);
            this.cboGender.EditValueChanged += new System.EventHandler(this.cboLocalFilter_EditValueChanged);
            //
            // cboService
            //
            this.cboService.Name = "cboService";
            this.cboService.StyleController = this.layoutControl1;
            this.cboService.TabIndex = 68;
            this.cboService.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.cboService.Properties.NullText = "";
            this.cboService.Properties.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.cboFilter_ButtonClick);
            this.cboService.EditValueChanged += new System.EventHandler(this.cboLocalFilter_EditValueChanged);
            //
            // cboTreatmentType
            //
            this.cboTreatmentType.Name = "cboTreatmentType";
            this.cboTreatmentType.StyleController = this.layoutControl1;
            this.cboTreatmentType.TabIndex = 69;
            this.cboTreatmentType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.cboTreatmentType.Properties.NullText = "";
            this.cboTreatmentType.Properties.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.cboFilter_ButtonClick);
            this.cboTreatmentType.EditValueChanged += new System.EventHandler(this.cboFilter_EditValueChanged);
            //
            // cboKskContract
            //
            this.cboKskContract.Name = "cboKskContract";
            this.cboKskContract.StyleController = this.layoutControl1;
            this.cboKskContract.TabIndex = 70;
            this.cboKskContract.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.cboKskContract.Properties.NullText = "";
            this.cboKskContract.Properties.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.cboFilter_ButtonClick);
            this.cboKskContract.EditValueChanged += new System.EventHandler(this.cboFilter_EditValueChanged);
            //
            // cboSubclinicalPres
            //
            this.cboSubclinicalPres.Name = "cboSubclinicalPres";
            this.cboSubclinicalPres.StyleController = this.layoutControl1;
            this.cboSubclinicalPres.TabIndex = 71;
            this.cboSubclinicalPres.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.cboSubclinicalPres.Properties.NullText = "";
            this.cboSubclinicalPres.Properties.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.cboFilter_ButtonClick);
            this.cboSubclinicalPres.EditValueChanged += new System.EventHandler(this.cboFilter_EditValueChanged);
            //
            // cboInDebt
            //
            this.cboInDebt.Name = "cboInDebt";
            this.cboInDebt.StyleController = this.layoutControl1;
            this.cboInDebt.TabIndex = 72;
            this.cboInDebt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.cboInDebt.Properties.NullText = "";
            this.cboInDebt.Properties.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.cboFilter_ButtonClick);
            this.cboInDebt.EditValueChanged += new System.EventHandler(this.cboFilter_EditValueChanged);
            //
            // chkIsResult
            //
            this.chkIsResult.Name = "chkIsResult";
            this.chkIsResult.StyleController = this.layoutControl1;
            this.chkIsResult.TabIndex = 73;
            this.chkIsResult.Properties.Caption = "Có KQ";
            this.chkIsResult.Properties.AllowFocused = false;
            this.chkIsResult.ToolTip = "Đã có kết quả";
            this.chkIsResult.CheckedChanged += new System.EventHandler(this.chkIsResult_CheckedChanged);
            //
            // btnCardAll
            //
            this.btnCardAll.Name = "btnCardAll";
            this.btnCardAll.StyleController = this.layoutControl1;
            this.btnCardAll.TabIndex = 15;
            this.btnCardAll.Text = "Tất cả 0";
            this.btnCardAll.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnCardAll.GroupIndex = 1;
            this.btnCardAll.AllowAllUnchecked = true;
            this.btnCardAll.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnCardAll.Appearance.Options.UseFont = true;
            this.btnCardAll.Click += new System.EventHandler(this.btnCard_Click);
            //
            // btnCardWait
            //
            this.btnCardWait.Name = "btnCardWait";
            this.btnCardWait.StyleController = this.layoutControl1;
            this.btnCardWait.TabIndex = 16;
            this.btnCardWait.Text = "Chờ thực hiện 0";
            this.btnCardWait.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnCardWait.GroupIndex = 1;
            this.btnCardWait.AllowAllUnchecked = true;
            this.btnCardWait.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnCardWait.Appearance.Options.UseFont = true;
            this.btnCardWait.Click += new System.EventHandler(this.btnCard_Click);
            this.btnCardWait.Appearance.ForeColor = System.Drawing.Color.DarkOrange;
            this.btnCardWait.Appearance.Options.UseForeColor = true;
            //
            // btnCardDoing
            //
            this.btnCardDoing.Name = "btnCardDoing";
            this.btnCardDoing.StyleController = this.layoutControl1;
            this.btnCardDoing.TabIndex = 17;
            this.btnCardDoing.Text = "Đang thực hiện 0";
            this.btnCardDoing.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnCardDoing.GroupIndex = 1;
            this.btnCardDoing.AllowAllUnchecked = true;
            this.btnCardDoing.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnCardDoing.Appearance.Options.UseFont = true;
            this.btnCardDoing.Click += new System.EventHandler(this.btnCard_Click);
            this.btnCardDoing.Appearance.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnCardDoing.Appearance.Options.UseForeColor = true;
            //
            // btnCardDone
            //
            this.btnCardDone.Name = "btnCardDone";
            this.btnCardDone.StyleController = this.layoutControl1;
            this.btnCardDone.TabIndex = 18;
            this.btnCardDone.Text = "Đã thực hiện 0";
            this.btnCardDone.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnCardDone.GroupIndex = 1;
            this.btnCardDone.AllowAllUnchecked = true;
            this.btnCardDone.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnCardDone.Appearance.Options.UseFont = true;
            this.btnCardDone.Click += new System.EventHandler(this.btnCard_Click);
            this.btnCardDone.Appearance.ForeColor = System.Drawing.Color.ForestGreen;
            this.btnCardDone.Appearance.Options.UseForeColor = true;
            //
            // btnCardNotFinished
            //
            this.btnCardNotFinished.Name = "btnCardNotFinished";
            this.btnCardNotFinished.StyleController = this.layoutControl1;
            this.btnCardNotFinished.TabIndex = 19;
            this.btnCardNotFinished.Text = "Chưa kết thúc 0";
            this.btnCardNotFinished.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnCardNotFinished.GroupIndex = 1;
            this.btnCardNotFinished.AllowAllUnchecked = true;
            this.btnCardNotFinished.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnCardNotFinished.Appearance.Options.UseFont = true;
            this.btnCardNotFinished.Click += new System.EventHandler(this.btnCard_Click);
            this.btnCardNotFinished.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnCardNotFinished.Appearance.Options.UseForeColor = true;
            //
            // btnCardMissCall
            //
            this.btnCardMissCall.Name = "btnCardMissCall";
            this.btnCardMissCall.StyleController = this.layoutControl1;
            this.btnCardMissCall.TabIndex = 20;
            this.btnCardMissCall.Text = "Gọi nhỡ 0";
            this.btnCardMissCall.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnCardMissCall.GroupIndex = 1;
            this.btnCardMissCall.AllowAllUnchecked = true;
            this.btnCardMissCall.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnCardMissCall.Appearance.Options.UseFont = true;
            this.btnCardMissCall.Click += new System.EventHandler(this.btnCard_Click);
            this.btnCardMissCall.Appearance.ForeColor = System.Drawing.Color.Firebrick;
            this.btnCardMissCall.Appearance.Options.UseForeColor = true;
            //
            // gridControlSereServ
            //
            this.gridControlSereServ.MainView = this.gridViewSereServ;
            this.gridControlSereServ.Name = "gridControlSereServ";
            this.gridControlSereServ.TabIndex = 19;
            this.gridControlSereServ.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemBtnBarcode,
            this.repositoryItemBtnPrint});
            this.gridControlSereServ.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewSereServ});
            //
            // gridViewSereServ
            //
            this.gridViewSereServ.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCall,
            this.colPatientName,
            this.colServiceName,
            this.colBeginTime,
            this.colDepartment,
            this.colStatus,
            this.colTreatmentCode,
            this.colSTT,
            this.colBarcode,
            this.colAccessionNumber,
            this.colPrint,
            this.colServiceCode,
            this.colEndTime,
            this.colPrice,
            this.colInstructionNote,
            this.colDob,
            this.colGender,
            this.colPatientCode,
            this.colServiceReqCode,
            this.colRoom,
            this.colIntructionTime,
            this.colPatientType,
            this.colMachine});
            this.gridViewSereServ.GridControl = this.gridControlSereServ;
            this.gridViewSereServ.Name = "gridViewSereServ";
            this.gridViewSereServ.OptionsView.ShowGroupPanel = false;
            this.gridViewSereServ.OptionsView.ShowIndicator = false;
            this.gridViewSereServ.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridViewSereServ.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.gridViewSereServ.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.gridViewSereServ.OptionsDetail.EnableMasterViewMode = false;
            this.gridViewSereServ.OptionsDetail.ShowDetailTabs = false;
            this.gridViewSereServ.OptionsView.ColumnAutoWidth = false;
            this.gridViewSereServ.OptionsSelection.MultiSelect = true;
            this.gridViewSereServ.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            this.gridViewSereServ.OptionsSelection.CheckBoxSelectorColumnWidth = 30;
            this.gridViewSereServ.OptionsSelection.EnableAppearanceFocusedRow = true;
            this.gridViewSereServ.OptionsSelection.EnableAppearanceHideSelection = false;
            this.gridViewSereServ.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(222)))), ((int)(((byte)(251)))));
            this.gridViewSereServ.Appearance.FocusedRow.ForeColor = System.Drawing.Color.Black;
            this.gridViewSereServ.Appearance.FocusedRow.Options.UseBackColor = true;
            this.gridViewSereServ.Appearance.FocusedRow.Options.UseForeColor = true;
            this.gridViewSereServ.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(222)))), ((int)(((byte)(251)))));
            this.gridViewSereServ.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.Black;
            this.gridViewSereServ.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.gridViewSereServ.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.gridViewSereServ.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.gridViewSereServ.Appearance.SelectedRow.ForeColor = System.Drawing.Color.Black;
            this.gridViewSereServ.Appearance.SelectedRow.Options.UseBackColor = true;
            this.gridViewSereServ.Appearance.SelectedRow.Options.UseForeColor = true;
            this.gridViewSereServ.DoubleClick += new System.EventHandler(this.gridViewSereServ_DoubleClick);
            this.gridViewSereServ.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridViewSereServ_FocusedRowChanged);
            this.gridViewSereServ.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.gridViewSereServ_PopupMenuShowing);
            this.gridViewSereServ.RowStyle += new DevExpress.XtraGrid.Views.Grid.RowStyleEventHandler(this.gridViewSereServ_RowStyle);
            this.gridViewSereServ.MouseMove += new System.Windows.Forms.MouseEventHandler(this.gridViewSereServ_MouseMove);
            this.gridViewSereServ.MouseLeave += new System.EventHandler(this.gridViewSereServ_MouseLeave);
            this.gridViewSereServ.CustomDrawCell += new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(this.gridViewSereServ_CustomDrawCell);
            this.gridViewSereServ.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this.gridViewSereServ_RowCellClick);
            //
            // repositoryItemBtnBarcode
            //
            this.repositoryItemBtnBarcode.Name = "repositoryItemBtnBarcode";
            this.repositoryItemBtnBarcode.AutoHeight = false;
            this.repositoryItemBtnBarcode.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            this.repositoryItemBtnBarcode.Buttons.Clear();
            this.repositoryItemBtnBarcode.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph));
            //
            // repositoryItemBtnPrint
            //
            this.repositoryItemBtnPrint.Name = "repositoryItemBtnPrint";
            this.repositoryItemBtnPrint.AutoHeight = false;
            this.repositoryItemBtnPrint.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            this.repositoryItemBtnPrint.Buttons.Clear();
            this.repositoryItemBtnPrint.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph));
            //
            // colCall
            //
            this.colCall.Caption = "STT";
            this.colCall.FieldName = "NUM_ORDER_DISPLAY";
            this.colCall.Name = "colCall";
            this.colCall.ToolTip = "Số thứ tự của y lệnh; bấm để gọi bệnh nhân";
            this.colCall.OptionsColumn.AllowEdit = false;
            this.colCall.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colCall.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colCall.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colCall.AppearanceCell.Options.UseTextOptions = true;
            this.colCall.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colCall.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colCall.AppearanceHeader.Options.UseTextOptions = true;
            this.colCall.Visible = true;
            this.colCall.VisibleIndex = 0;
            this.colCall.Width = 48;
            //
            // colSTT
            //
            this.colSTT.Caption = "STT";
            this.colSTT.FieldName = "NUM_ORDER_DISPLAY";
            this.colSTT.Name = "colSTT";
            this.colSTT.ToolTip = "Số thứ tự của y lệnh";
            this.colSTT.OptionsColumn.AllowEdit = false;
            this.colSTT.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colSTT.AppearanceCell.Options.UseTextOptions = true;
            this.colSTT.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colSTT.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colSTT.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colSTT.AppearanceCell.Options.UseTextOptions = true;
            this.colSTT.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colSTT.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colSTT.AppearanceHeader.Options.UseTextOptions = true;
            this.colSTT.Visible = false;
            this.colSTT.VisibleIndex = -1;
            this.colSTT.Width = 45;
            //
            // colStatus
            //
            this.colStatus.Caption = " ";
            this.colStatus.ToolTip = "Trạng thái";
            this.colStatus.FieldName = "ROW_STATUS_NAME";
            this.colStatus.Name = "colStatus";
            this.colStatus.OptionsColumn.AllowEdit = false;
            this.colStatus.OptionsColumn.AllowSize = false;
            this.colStatus.OptionsColumn.FixedWidth = true;
            this.colStatus.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colStatus.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colStatus.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colStatus.AppearanceCell.Options.UseTextOptions = true;
            this.colStatus.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colStatus.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colStatus.AppearanceHeader.Options.UseTextOptions = true;
            this.colStatus.Visible = false;
            this.colStatus.VisibleIndex = -1;
            this.colStatus.Width = 26;
            //
            // colPatientName
            //
            this.colPatientName.Caption = "Tên bệnh nhân";
            this.colPatientName.FieldName = "TDL_PATIENT_NAME";
            this.colPatientName.Name = "colPatientName";
            this.colPatientName.OptionsColumn.AllowEdit = false;
            this.colPatientName.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colPatientName.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colPatientName.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colPatientName.AppearanceCell.Options.UseTextOptions = true;
            this.colPatientName.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colPatientName.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colPatientName.AppearanceHeader.Options.UseTextOptions = true;
            this.colPatientName.Visible = true;
            this.colPatientName.VisibleIndex = 1;
            this.colPatientName.Width = 160;
            //
            // colBarcode
            //
            this.colBarcode.Caption = "Mã vạch";
            this.colBarcode.FieldName = "BARCODE_COLUMN";
            this.colBarcode.Name = "colBarcode";
            this.colBarcode.ToolTip = "Xem mã vạch số Accession";
            this.colBarcode.OptionsColumn.AllowEdit = false;
            this.colBarcode.OptionsColumn.ShowCaption = false;
            this.colBarcode.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colBarcode.ColumnEdit = this.repositoryItemBtnBarcode;
            this.colBarcode.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;
            this.colBarcode.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colBarcode.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colBarcode.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colBarcode.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colBarcode.AppearanceCell.Options.UseTextOptions = true;
            this.colBarcode.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colBarcode.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colBarcode.AppearanceHeader.Options.UseTextOptions = true;
            this.colBarcode.Visible = false;
            this.colBarcode.VisibleIndex = -1;
            this.colBarcode.Width = 28;
            //
            // colAccessionNumber
            //
            this.colAccessionNumber.Caption = "Accession";
            this.colAccessionNumber.FieldName = "ACCESSION_NUMBER";
            this.colAccessionNumber.Name = "colAccessionNumber";
            this.colAccessionNumber.ToolTip = "Số Accession (mã dịch vụ gửi sang PACS)";
            this.colAccessionNumber.OptionsColumn.AllowEdit = false;
            this.colAccessionNumber.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colAccessionNumber.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colAccessionNumber.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colAccessionNumber.AppearanceCell.Options.UseTextOptions = true;
            this.colAccessionNumber.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colAccessionNumber.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colAccessionNumber.AppearanceHeader.Options.UseTextOptions = true;
            this.colAccessionNumber.Visible = false;
            this.colAccessionNumber.VisibleIndex = -1;
            this.colAccessionNumber.Width = 70;
            //
            // colPrint
            //
            this.colPrint.Caption = "In";
            this.colPrint.FieldName = "PRINT_COLUMN";
            this.colPrint.Name = "colPrint";
            this.colPrint.ToolTip = "In biểu mẫu dịch vụ CLS (Mps000503)";
            this.colPrint.OptionsColumn.AllowEdit = false;
            this.colPrint.OptionsColumn.ShowCaption = false;
            this.colPrint.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colPrint.ColumnEdit = this.repositoryItemBtnPrint;
            this.colPrint.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;
            this.colPrint.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colPrint.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colPrint.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colPrint.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colPrint.AppearanceCell.Options.UseTextOptions = true;
            this.colPrint.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colPrint.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colPrint.AppearanceHeader.Options.UseTextOptions = true;
            this.colPrint.Visible = false;
            this.colPrint.VisibleIndex = -1;
            this.colPrint.Width = 28;
            //
            // colServiceCode
            //
            this.colServiceCode.Caption = "Mã DV";
            this.colServiceCode.FieldName = "TDL_SERVICE_CODE";
            this.colServiceCode.Name = "colServiceCode";
            this.colServiceCode.ToolTip = "Mã dịch vụ";
            this.colServiceCode.OptionsColumn.AllowEdit = false;
            this.colServiceCode.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colServiceCode.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colServiceCode.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colServiceCode.AppearanceCell.Options.UseTextOptions = true;
            this.colServiceCode.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colServiceCode.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colServiceCode.AppearanceHeader.Options.UseTextOptions = true;
            this.colServiceCode.Visible = false;
            this.colServiceCode.VisibleIndex = -1;
            this.colServiceCode.Width = 110;
            //
            // colServiceName
            //
            this.colServiceName.Caption = "Dịch vụ chỉ định";
            this.colServiceName.FieldName = "SERVICE_NAME_DISPLAY";
            this.colServiceName.Name = "colServiceName";
            this.colServiceName.OptionsColumn.AllowEdit = false;
            this.colServiceName.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colServiceName.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colServiceName.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colServiceName.AppearanceCell.Options.UseTextOptions = true;
            this.colServiceName.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colServiceName.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colServiceName.AppearanceHeader.Options.UseTextOptions = true;
            this.colServiceName.Visible = true;
            this.colServiceName.VisibleIndex = 2;
            this.colServiceName.Width = 230;
            //
            // colBeginTime
            //
            this.colBeginTime.Caption = "Thực hiện";
            this.colBeginTime.FieldName = "BEGIN_TIME_DISPLAY";
            this.colBeginTime.Name = "colBeginTime";
            this.colBeginTime.ToolTip = "Thời gian bắt đầu";
            this.colBeginTime.OptionsColumn.AllowEdit = false;
            this.colBeginTime.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colBeginTime.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colBeginTime.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colBeginTime.AppearanceCell.Options.UseTextOptions = true;
            this.colBeginTime.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colBeginTime.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colBeginTime.AppearanceHeader.Options.UseTextOptions = true;
            this.colBeginTime.Visible = true;
            this.colBeginTime.VisibleIndex = 3;
            this.colBeginTime.Width = 115;
            //
            // colEndTime
            //
            this.colEndTime.Caption = "TG kết thúc";
            this.colEndTime.FieldName = "END_TIME_DISPLAY";
            this.colEndTime.Name = "colEndTime";
            this.colEndTime.ToolTip = "Thời gian kết thúc";
            this.colEndTime.OptionsColumn.AllowEdit = false;
            this.colEndTime.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colEndTime.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colEndTime.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colEndTime.AppearanceCell.Options.UseTextOptions = true;
            this.colEndTime.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colEndTime.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colEndTime.AppearanceHeader.Options.UseTextOptions = true;
            this.colEndTime.Visible = false;
            this.colEndTime.VisibleIndex = -1;
            this.colEndTime.Width = 115;
            //
            // colPrice
            //
            this.colPrice.Caption = "Đơn giá";
            this.colPrice.FieldName = "VIR_PRICE";
            this.colPrice.Name = "colPrice";
            this.colPrice.OptionsColumn.AllowEdit = false;
            this.colPrice.DisplayFormat.FormatString = "#,##0.####";
            this.colPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPrice.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPrice.AppearanceCell.Options.UseTextOptions = true;
            this.colPrice.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colPrice.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colPrice.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colPrice.AppearanceCell.Options.UseTextOptions = true;
            this.colPrice.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colPrice.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colPrice.AppearanceHeader.Options.UseTextOptions = true;
            this.colPrice.Visible = false;
            this.colPrice.VisibleIndex = -1;
            this.colPrice.Width = 80;
            //
            // colInstructionNote
            //
            this.colInstructionNote.Caption = "Ghi chú người chỉ định";
            this.colInstructionNote.FieldName = "INSTRUCTION_NOTE";
            this.colInstructionNote.Name = "colInstructionNote";
            this.colInstructionNote.OptionsColumn.AllowEdit = false;
            this.colInstructionNote.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colInstructionNote.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colInstructionNote.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colInstructionNote.AppearanceCell.Options.UseTextOptions = true;
            this.colInstructionNote.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colInstructionNote.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colInstructionNote.AppearanceHeader.Options.UseTextOptions = true;
            this.colInstructionNote.Visible = false;
            this.colInstructionNote.VisibleIndex = -1;
            this.colInstructionNote.Width = 160;
            //
            // colDob
            //
            this.colDob.Caption = "NS";
            this.colDob.FieldName = "DOB_DISPLAY";
            this.colDob.Name = "colDob";
            this.colDob.ToolTip = "Năm sinh";
            this.colDob.OptionsColumn.AllowEdit = false;
            this.colDob.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colDob.AppearanceCell.Options.UseTextOptions = true;
            this.colDob.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colDob.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colDob.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colDob.AppearanceCell.Options.UseTextOptions = true;
            this.colDob.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colDob.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colDob.AppearanceHeader.Options.UseTextOptions = true;
            this.colDob.Visible = false;
            this.colDob.VisibleIndex = -1;
            this.colDob.Width = 45;
            //
            // colGender
            //
            this.colGender.Caption = "Giới";
            this.colGender.FieldName = "TDL_PATIENT_GENDER_NAME";
            this.colGender.Name = "colGender";
            this.colGender.ToolTip = "Giới tính";
            this.colGender.OptionsColumn.AllowEdit = false;
            this.colGender.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colGender.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colGender.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colGender.AppearanceCell.Options.UseTextOptions = true;
            this.colGender.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colGender.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colGender.AppearanceHeader.Options.UseTextOptions = true;
            this.colGender.Visible = false;
            this.colGender.VisibleIndex = -1;
            this.colGender.Width = 45;
            //
            // colPatientCode
            //
            this.colPatientCode.Caption = "Mã BN";
            this.colPatientCode.FieldName = "TDL_PATIENT_CODE";
            this.colPatientCode.Name = "colPatientCode";
            this.colPatientCode.ToolTip = "Mã bệnh nhân";
            this.colPatientCode.OptionsColumn.AllowEdit = false;
            this.colPatientCode.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colPatientCode.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colPatientCode.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colPatientCode.AppearanceCell.Options.UseTextOptions = true;
            this.colPatientCode.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colPatientCode.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colPatientCode.AppearanceHeader.Options.UseTextOptions = true;
            this.colPatientCode.Visible = false;
            this.colPatientCode.VisibleIndex = -1;
            this.colPatientCode.Width = 85;
            //
            // colTreatmentCode
            //
            this.colTreatmentCode.Caption = "Mã điều trị";
            this.colTreatmentCode.FieldName = "TDL_TREATMENT_CODE";
            this.colTreatmentCode.Name = "colTreatmentCode";
            this.colTreatmentCode.OptionsColumn.AllowEdit = false;
            this.colTreatmentCode.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colTreatmentCode.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colTreatmentCode.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colTreatmentCode.AppearanceCell.Options.UseTextOptions = true;
            this.colTreatmentCode.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colTreatmentCode.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colTreatmentCode.AppearanceHeader.Options.UseTextOptions = true;
            this.colTreatmentCode.Visible = false;
            this.colTreatmentCode.VisibleIndex = -1;
            this.colTreatmentCode.Width = 95;
            //
            // colServiceReqCode
            //
            this.colServiceReqCode.Caption = "Mã y lệnh";
            this.colServiceReqCode.FieldName = "SERVICE_REQ_CODE";
            this.colServiceReqCode.Name = "colServiceReqCode";
            this.colServiceReqCode.OptionsColumn.AllowEdit = false;
            this.colServiceReqCode.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colServiceReqCode.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colServiceReqCode.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colServiceReqCode.AppearanceCell.Options.UseTextOptions = true;
            this.colServiceReqCode.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colServiceReqCode.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colServiceReqCode.AppearanceHeader.Options.UseTextOptions = true;
            this.colServiceReqCode.Visible = false;
            this.colServiceReqCode.VisibleIndex = -1;
            this.colServiceReqCode.Width = 95;
            //
            // colDepartment
            //
            this.colDepartment.Caption = "Khoa chỉ định";
            this.colDepartment.FieldName = "REQUEST_DEPARTMENT_NAME";
            this.colDepartment.Name = "colDepartment";
            this.colDepartment.OptionsColumn.AllowEdit = false;
            this.colDepartment.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colDepartment.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colDepartment.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colDepartment.AppearanceCell.Options.UseTextOptions = true;
            this.colDepartment.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colDepartment.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colDepartment.AppearanceHeader.Options.UseTextOptions = true;
            this.colDepartment.Visible = false;
            this.colDepartment.VisibleIndex = -1;
            this.colDepartment.Width = 140;
            //
            // colRoom
            //
            this.colRoom.Caption = "Phòng chỉ định";
            this.colRoom.FieldName = "REQUEST_ROOM_NAME";
            this.colRoom.Name = "colRoom";
            this.colRoom.OptionsColumn.AllowEdit = false;
            this.colRoom.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colRoom.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colRoom.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colRoom.AppearanceCell.Options.UseTextOptions = true;
            this.colRoom.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colRoom.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colRoom.AppearanceHeader.Options.UseTextOptions = true;
            this.colRoom.Visible = false;
            this.colRoom.VisibleIndex = -1;
            this.colRoom.Width = 140;
            //
            // colIntructionTime
            //
            this.colIntructionTime.Caption = "TG chỉ định";
            this.colIntructionTime.FieldName = "INTRUCTION_TIME_DISPLAY";
            this.colIntructionTime.Name = "colIntructionTime";
            this.colIntructionTime.ToolTip = "Thời gian chỉ định";
            this.colIntructionTime.OptionsColumn.AllowEdit = false;
            this.colIntructionTime.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colIntructionTime.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colIntructionTime.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colIntructionTime.AppearanceCell.Options.UseTextOptions = true;
            this.colIntructionTime.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colIntructionTime.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colIntructionTime.AppearanceHeader.Options.UseTextOptions = true;
            this.colIntructionTime.Visible = false;
            this.colIntructionTime.VisibleIndex = -1;
            this.colIntructionTime.Width = 115;
            //
            // colPatientType
            //
            this.colPatientType.Caption = "Đối tượng";
            this.colPatientType.FieldName = "PATIENT_TYPE_NAME";
            this.colPatientType.Name = "colPatientType";
            this.colPatientType.OptionsColumn.AllowEdit = false;
            this.colPatientType.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colPatientType.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colPatientType.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colPatientType.AppearanceCell.Options.UseTextOptions = true;
            this.colPatientType.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colPatientType.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colPatientType.AppearanceHeader.Options.UseTextOptions = true;
            this.colPatientType.Visible = false;
            this.colPatientType.VisibleIndex = -1;
            this.colPatientType.Width = 90;
            //
            // colMachine
            //
            this.colMachine.Caption = "Máy xử lý";
            this.colMachine.FieldName = "MACHINE_NAME";
            this.colMachine.Name = "colMachine";
            this.colMachine.OptionsColumn.AllowEdit = false;
            this.colMachine.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.colMachine.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.colMachine.AppearanceCell.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.colMachine.AppearanceCell.Options.UseTextOptions = true;
            this.colMachine.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colMachine.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colMachine.AppearanceHeader.Options.UseTextOptions = true;
            this.colMachine.Visible = false;
            this.colMachine.VisibleIndex = -1;
            this.colMachine.Width = 140;
            //
            // lblPageInfo
            //
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.StyleController = this.layoutControl1;
            this.lblPageInfo.TabIndex = 20;
            this.lblPageInfo.Text = "Hiển thị 0–0 / 0 dịch vụ · 0 bệnh nhân";
            this.lblPageInfo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            //
            // ucPaging1
            //
            this.ucPaging1.Name = "ucPaging1";
            this.ucPaging1.TabIndex = 21;
            //
            // btnExportExcel
            //
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.StyleController = this.layoutControl1;
            this.btnExportExcel.TabIndex = 22;
            this.btnExportExcel.Text = "Xuất Excel";
            this.btnExportExcel.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            //
            // lblInfoPatientName
            //
            this.lblInfoPatientName.Name = "lblInfoPatientName";
            this.lblInfoPatientName.StyleController = this.layoutControl1;
            this.lblInfoPatientName.TabIndex = 23;
            this.lblInfoPatientName.Text = "";
            this.lblInfoPatientName.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoPatientName.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblInfoPatientName.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoPatientName.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoPatientName.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoPatientCode
            //
            this.lblInfoPatientCode.Name = "lblInfoPatientCode";
            this.lblInfoPatientCode.StyleController = this.layoutControl1;
            this.lblInfoPatientCode.TabIndex = 24;
            this.lblInfoPatientCode.Text = "";
            this.lblInfoPatientCode.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoPatientCode.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoPatientCode.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoPatientCode.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoGender
            //
            this.lblInfoGender.Name = "lblInfoGender";
            this.lblInfoGender.StyleController = this.layoutControl1;
            this.lblInfoGender.TabIndex = 25;
            this.lblInfoGender.Text = "";
            this.lblInfoGender.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoGender.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoGender.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoGender.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoAge
            //
            this.lblInfoAge.Name = "lblInfoAge";
            this.lblInfoAge.StyleController = this.layoutControl1;
            this.lblInfoAge.TabIndex = 26;
            this.lblInfoAge.Text = "";
            this.lblInfoAge.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoAge.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoAge.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoAge.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoStatus
            //
            this.lblInfoStatus.Name = "lblInfoStatus";
            this.lblInfoStatus.StyleController = this.layoutControl1;
            this.lblInfoStatus.TabIndex = 27;
            this.lblInfoStatus.Text = "";
            this.lblInfoStatus.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoStatus.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoStatus.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoStatus.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoBloodType
            //
            this.lblInfoBloodType.Name = "lblInfoBloodType";
            this.lblInfoBloodType.StyleController = this.layoutControl1;
            this.lblInfoBloodType.TabIndex = 28;
            this.lblInfoBloodType.Text = "";
            this.lblInfoBloodType.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoBloodType.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoBloodType.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoBloodType.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoDob
            //
            this.lblInfoDob.Name = "lblInfoDob";
            this.lblInfoDob.StyleController = this.layoutControl1;
            this.lblInfoDob.TabIndex = 29;
            this.lblInfoDob.Text = "";
            this.lblInfoDob.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoDob.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoDob.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoDob.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoPatientType
            //
            this.lblInfoPatientType.Name = "lblInfoPatientType";
            this.lblInfoPatientType.StyleController = this.layoutControl1;
            this.lblInfoPatientType.TabIndex = 30;
            this.lblInfoPatientType.Text = "";
            this.lblInfoPatientType.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoPatientType.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoPatientType.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoPatientType.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoAddress
            //
            this.lblInfoAddress.Name = "lblInfoAddress";
            this.lblInfoAddress.StyleController = this.layoutControl1;
            this.lblInfoAddress.TabIndex = 31;
            this.lblInfoAddress.Text = "";
            this.lblInfoAddress.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoAddress.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoAddress.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoAddress.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoInDepartment
            //
            this.lblInfoInDepartment.Name = "lblInfoInDepartment";
            this.lblInfoInDepartment.StyleController = this.layoutControl1;
            this.lblInfoInDepartment.TabIndex = 32;
            this.lblInfoInDepartment.Text = "";
            this.lblInfoInDepartment.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoInDepartment.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoInDepartment.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoInDepartment.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoHeinCard
            //
            this.lblInfoHeinCard.Name = "lblInfoHeinCard";
            this.lblInfoHeinCard.StyleController = this.layoutControl1;
            this.lblInfoHeinCard.TabIndex = 33;
            this.lblInfoHeinCard.Text = "";
            this.lblInfoHeinCard.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoHeinCard.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoHeinCard.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoHeinCard.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoIcdMain
            //
            this.lblInfoIcdMain.Name = "lblInfoIcdMain";
            this.lblInfoIcdMain.StyleController = this.layoutControl1;
            this.lblInfoIcdMain.TabIndex = 34;
            this.lblInfoIcdMain.Text = "";
            this.lblInfoIcdMain.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoIcdMain.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoIcdMain.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoIcdMain.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoIcdSub
            //
            this.lblInfoIcdSub.Name = "lblInfoIcdSub";
            this.lblInfoIcdSub.StyleController = this.layoutControl1;
            this.lblInfoIcdSub.TabIndex = 35;
            this.lblInfoIcdSub.Text = "";
            this.lblInfoIcdSub.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoIcdSub.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoIcdSub.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoIcdSub.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoNote
            //
            this.lblInfoNote.Name = "lblInfoNote";
            this.lblInfoNote.StyleController = this.layoutControl1;
            this.lblInfoNote.TabIndex = 36;
            this.lblInfoNote.Text = "";
            this.lblInfoNote.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoNote.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoNote.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoNote.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoPhone
            //
            this.lblInfoPhone.Name = "lblInfoPhone";
            this.lblInfoPhone.StyleController = this.layoutControl1;
            this.lblInfoPhone.TabIndex = 80;
            this.lblInfoPhone.Text = "";
            this.lblInfoPhone.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoPhone.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoPhone.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoPhone.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoExamEndType
            //
            this.lblInfoExamEndType.Name = "lblInfoExamEndType";
            this.lblInfoExamEndType.StyleController = this.layoutControl1;
            this.lblInfoExamEndType.TabIndex = 81;
            this.lblInfoExamEndType.Text = "";
            this.lblInfoExamEndType.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoExamEndType.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoExamEndType.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoExamEndType.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoExamTreatmentEndType
            //
            this.lblInfoExamTreatmentEndType.Name = "lblInfoExamTreatmentEndType";
            this.lblInfoExamTreatmentEndType.StyleController = this.layoutControl1;
            this.lblInfoExamTreatmentEndType.TabIndex = 82;
            this.lblInfoExamTreatmentEndType.Text = "";
            this.lblInfoExamTreatmentEndType.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoExamTreatmentEndType.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoExamTreatmentEndType.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoExamTreatmentEndType.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoExamTreatmentResult
            //
            this.lblInfoExamTreatmentResult.Name = "lblInfoExamTreatmentResult";
            this.lblInfoExamTreatmentResult.StyleController = this.layoutControl1;
            this.lblInfoExamTreatmentResult.TabIndex = 83;
            this.lblInfoExamTreatmentResult.Text = "";
            this.lblInfoExamTreatmentResult.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoExamTreatmentResult.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoExamTreatmentResult.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoExamTreatmentResult.Appearance.Options.UseTextOptions = true;
            //
            // lblInfoTransferInMediOrg
            //
            this.lblInfoTransferInMediOrg.Name = "lblInfoTransferInMediOrg";
            this.lblInfoTransferInMediOrg.StyleController = this.layoutControl1;
            this.lblInfoTransferInMediOrg.TabIndex = 84;
            this.lblInfoTransferInMediOrg.Text = "";
            this.lblInfoTransferInMediOrg.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInfoTransferInMediOrg.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfoTransferInMediOrg.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblInfoTransferInMediOrg.Appearance.Options.UseTextOptions = true;
            //
            // tabAdditionType
            //
            this.tabAdditionType.Name = "tabAdditionType";
            this.tabAdditionType.TabIndex = 86;
            this.tabAdditionType.SelectedPageChanged += new DevExpress.XtraTab.TabPageChangedEventHandler(this.tabAdditionType_SelectedPageChanged);
            //
            // ucViewEmrDocumentReq
            //
            this.ucViewEmrDocumentReq.Name = "ucViewEmrDocumentReq";
            this.ucViewEmrDocumentReq.TabIndex = 87;
            //
            // ucViewEmrDocumentResult
            //
            this.ucViewEmrDocumentResult.Name = "ucViewEmrDocumentResult";
            this.ucViewEmrDocumentResult.TabIndex = 88;
            //
            // panelAdditionTree
            //
            this.panelAdditionTree.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelAdditionTree.Name = "panelAdditionTree";
            this.panelAdditionTree.TabIndex = 37;
            //
            // imageCollectionTree
            //
            this.imageCollectionTree.ImageStream = ((DevExpress.Utils.ImageCollectionStreamer)(resources.GetObject("imageCollectionTree.ImageStream")));
            this.imageCollectionTree.Images.SetKeyName(0, "circle-white.png");
            this.imageCollectionTree.Images.SetKeyName(1, "circle-yellow.png");
            this.imageCollectionTree.Images.SetKeyName(2, "circleOrgan.png");
            this.imageCollectionTree.Images.SetKeyName(3, "circle-black.png");
            this.imageCollectionTree.Images.SetKeyName(4, "circle-red.png");
            this.imageCollectionTree.Images.SetKeyName(5, "circle-green.png");
            this.imageCollectionTree.Images.SetKeyName(6, "Show_16x16.png");
            //
            // repositoryItemButtonResend
            //
            this.repositoryItemButtonResend.AutoHeight = false;
            this.repositoryItemButtonResend.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, ((System.Drawing.Image)(resources.GetObject("repositoryItemButtonResend.Buttons"))), new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), null, null, null, null, "Gửi lại yêu cầu xét nghiệm", null, null, true)});
            this.repositoryItemButtonResend.Name = "repositoryItemButtonResend";
            this.repositoryItemButtonResend.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            this.repositoryItemButtonResend.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.repositoryItemButtonResend_ButtonClick);
            //
            // gridControlExam
            //
            this.gridControlExam.MainView = this.gridViewExam;
            this.gridControlExam.Name = "gridControlExam";
            this.gridControlExam.TabIndex = 89;
            this.gridControlExam.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemMemoExam});
            this.gridControlExam.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewExam});
            //
            // gridViewExam
            //
            this.gridViewExam.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colExamLabel,
            this.colExamValue});
            this.gridViewExam.GridControl = this.gridControlExam;
            this.gridViewExam.Name = "gridViewExam";
            this.gridViewExam.OptionsView.ShowGroupPanel = false;
            this.gridViewExam.OptionsView.ShowIndicator = false;
            this.gridViewExam.OptionsView.ShowColumnHeaders = false;
            this.gridViewExam.OptionsView.RowAutoHeight = true;
            this.gridViewExam.OptionsView.ColumnAutoWidth = true;
            this.gridViewExam.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridViewExam.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.gridViewExam.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.gridViewExam.OptionsDetail.EnableMasterViewMode = false;
            this.gridViewExam.OptionsDetail.ShowDetailTabs = false;
            this.gridViewExam.OptionsBehavior.Editable = false;
            this.gridViewExam.OptionsCustomization.AllowSort = false;
            this.gridViewExam.OptionsCustomization.AllowFilter = false;
            //
            // repositoryItemMemoExam
            //
            this.repositoryItemMemoExam.Name = "repositoryItemMemoExam";
            this.repositoryItemMemoExam.ReadOnly = true;
            this.repositoryItemMemoExam.WordWrap = true;
            this.repositoryItemMemoExam.ScrollBars = System.Windows.Forms.ScrollBars.None;
            //
            // colExamLabel
            //
            this.colExamLabel.Caption = "Mục";
            this.colExamLabel.FieldName = "LABEL";
            this.colExamLabel.Name = "colExamLabel";
            this.colExamLabel.OptionsColumn.AllowEdit = false;
            this.colExamLabel.OptionsColumn.FixedWidth = true;
            this.colExamLabel.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colExamLabel.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.colExamLabel.AppearanceCell.Options.UseTextOptions = true;
            this.colExamLabel.Visible = true;
            this.colExamLabel.VisibleIndex = 0;
            this.colExamLabel.Width = 120;
            //
            // colExamValue
            //
            this.colExamValue.Caption = "Nội dung";
            this.colExamValue.FieldName = "VALUE";
            this.colExamValue.Name = "colExamValue";
            this.colExamValue.OptionsColumn.AllowEdit = false;
            this.colExamValue.ColumnEdit = this.repositoryItemMemoExam;
            this.colExamValue.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colExamValue.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.colExamValue.AppearanceCell.Options.UseTextOptions = true;
            this.colExamValue.Visible = true;
            this.colExamValue.VisibleIndex = 1;
            this.colExamValue.Width = 230;
            //
            // lblAdditionTotal
            //
            this.lblAdditionTotal.Name = "lblAdditionTotal";
            this.lblAdditionTotal.StyleController = this.layoutControl1;
            this.lblAdditionTotal.TabIndex = 38;
            this.lblAdditionTotal.Text = "0";
            this.lblAdditionTotal.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblAdditionTotal.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            //
            // btnAddService
            //
            this.btnAddService.Name = "btnAddService";
            this.btnAddService.StyleController = this.layoutControl1;
            this.btnAddService.TabIndex = 39;
            this.btnAddService.Text = "Chỉ định";
            this.btnAddService.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnAddService.Click += new System.EventHandler(this.btnAddService_Click);
            this.btnAddService.ToolTip = "Chỉ định thêm dịch vụ cho y lệnh đang chọn";
            //
            // lblServiceReqCount
            //
            this.lblServiceReqCount.Name = "lblServiceReqCount";
            this.lblServiceReqCount.StyleController = this.layoutControl1;
            this.lblServiceReqCount.TabIndex = 40;
            this.lblServiceReqCount.Text = "";
            this.lblServiceReqCount.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            //
            // lblSereServCount
            //
            this.lblSereServCount.Name = "lblSereServCount";
            this.lblSereServCount.StyleController = this.layoutControl1;
            this.lblSereServCount.TabIndex = 41;
            this.lblSereServCount.Text = "";
            this.lblSereServCount.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            //
            // chkPriorityTime
            //
            this.chkPriorityTime.Name = "chkPriorityTime";
            this.chkPriorityTime.StyleController = this.layoutControl1;
            this.chkPriorityTime.TabIndex = 42;
            this.chkPriorityTime.Properties.Caption = "Ưu tiên TG xử lý";
            this.chkPriorityTime.Properties.AllowFocused = false;
            this.chkPriorityTime.CheckedChanged += new System.EventHandler(this.chkPriorityTime_CheckedChanged);
            this.chkPriorityTime.ToolTip = "Sắp xếp ưu tiên theo thời gian chỉ định và thời gian xử lý";
            //
            // chkAutoReload
            //
            this.chkAutoReload.Name = "chkAutoReload";
            this.chkAutoReload.StyleController = this.layoutControl1;
            this.chkAutoReload.TabIndex = 75;
            this.chkAutoReload.Properties.Caption = "Tự động tải lại";
            this.chkAutoReload.Properties.AllowFocused = false;
            this.chkAutoReload.CheckedChanged += new System.EventHandler(this.chkAutoReload_CheckedChanged);
            //
            // chkScreenSaver
            //
            this.chkScreenSaver.Name = "chkScreenSaver";
            this.chkScreenSaver.StyleController = this.layoutControl1;
            this.chkScreenSaver.TabIndex = 43;
            this.chkScreenSaver.Properties.Caption = "Tự động mở màn hình chờ";
            this.chkScreenSaver.Properties.AllowFocused = false;
            this.chkScreenSaver.CheckedChanged += new System.EventHandler(this.chkScreenSaver_CheckedChanged);
            //
            // btnCallPatient
            //
            this.btnCallPatient.Name = "btnCallPatient";
            this.btnCallPatient.StyleController = this.layoutControl1;
            this.btnCallPatient.TabIndex = 44;
            this.btnCallPatient.Text = "Gọi (F6)";
            this.btnCallPatient.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnCallPatient.Click += new System.EventHandler(this.btnCallPatient_Click);
            //
            // btnRecallPatient
            //
            this.btnRecallPatient.Name = "btnRecallPatient";
            this.btnRecallPatient.StyleController = this.layoutControl1;
            this.btnRecallPatient.TabIndex = 45;
            this.btnRecallPatient.Text = "Gọi lại (F7)";
            this.btnRecallPatient.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnRecallPatient.Click += new System.EventHandler(this.btnRecallPatient_Click);
            //
            // btnMissCall
            //
            this.btnMissCall.Name = "btnMissCall";
            this.btnMissCall.StyleController = this.layoutControl1;
            this.btnMissCall.TabIndex = 46;
            this.btnMissCall.Text = "Gọi BN nhỡ";
            this.btnMissCall.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnMissCall.Click += new System.EventHandler(this.btnMissCall_Click);
            this.btnMissCall.ToolTip = "Gọi bệnh nhân nhỡ";
            //
            // btnNotEnter
            //
            this.btnNotEnter.Name = "btnNotEnter";
            this.btnNotEnter.StyleController = this.layoutControl1;
            this.btnNotEnter.TabIndex = 47;
            this.btnNotEnter.Text = "BN không vào";
            this.btnNotEnter.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnNotEnter.Click += new System.EventHandler(this.btnNotEnter_Click);
            this.btnNotEnter.ToolTip = "Bệnh nhân không vào";
            //
            // txtGateNumber
            //
            this.txtGateNumber.Name = "txtGateNumber";
            this.txtGateNumber.StyleController = this.layoutControl1;
            this.txtGateNumber.TabIndex = 48;
            this.txtGateNumber.Properties.NullValuePrompt = "Cổng";
            this.txtGateNumber.Properties.NullValuePromptShowForEmptyValue = true;
            //
            // txtStepNumber
            //
            this.txtStepNumber.Name = "txtStepNumber";
            this.txtStepNumber.StyleController = this.layoutControl1;
            this.txtStepNumber.TabIndex = 49;
            this.txtStepNumber.Properties.NullValuePrompt = "Bước nhảy";
            this.txtStepNumber.Properties.NullValuePromptShowForEmptyValue = true;
            //
            // txtCallPatientCPA
            //
            this.txtCallPatientCPA.Name = "txtCallPatientCPA";
            this.txtCallPatientCPA.StyleController = this.layoutControl1;
            this.txtCallPatientCPA.TabIndex = 50;
            this.txtCallPatientCPA.Text = "";
            this.txtCallPatientCPA.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.txtCallPatientCPA.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            //
            // txtSecretaryLoginname
            //
            this.txtSecretaryLoginname.Name = "txtSecretaryLoginname";
            this.txtSecretaryLoginname.StyleController = this.layoutControl1;
            this.txtSecretaryLoginname.TabIndex = 51;
            this.txtSecretaryLoginname.Properties.NullValuePrompt = "Tên đăng nhập";
            this.txtSecretaryLoginname.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtSecretaryLoginname.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSecretaryLoginname_KeyDown);
            //
            // cboSecretary
            //
            this.cboSecretary.Name = "cboSecretary";
            this.cboSecretary.StyleController = this.layoutControl1;
            this.cboSecretary.TabIndex = 52;
            this.cboSecretary.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboSecretary.Properties.NullText = "";
            this.cboSecretary.EditValueChanged += new System.EventHandler(this.cboSecretary_EditValueChanged);
            this.cboSecretary.Properties.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete));
            this.cboSecretary.Properties.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.cboSecretary_ButtonClick);
            //
            // btnUnStart
            //
            this.btnUnStart.Name = "btnUnStart";
            this.btnUnStart.StyleController = this.layoutControl1;
            this.btnUnStart.TabIndex = 53;
            this.btnUnStart.Text = "Hủy bắt đầu";
            this.btnUnStart.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnUnStart.Click += new System.EventHandler(this.btnUnStart_Click);
            //
            // btnServiceReqList
            //
            this.btnServiceReqList.Name = "btnServiceReqList";
            this.btnServiceReqList.StyleController = this.layoutControl1;
            this.btnServiceReqList.TabIndex = 54;
            this.btnServiceReqList.Text = "Danh sách y lệnh";
            this.btnServiceReqList.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnServiceReqList.Click += new System.EventHandler(this.btnServiceReqList_Click);
            //
            // btnTreatmentHistory
            //
            this.btnTreatmentHistory.Name = "btnTreatmentHistory";
            this.btnTreatmentHistory.StyleController = this.layoutControl1;
            this.btnTreatmentHistory.TabIndex = 55;
            this.btnTreatmentHistory.Text = "Lịch sử điều trị";
            this.btnTreatmentHistory.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnTreatmentHistory.Click += new System.EventHandler(this.btnTreatmentHistory_Click);
            //
            // btnRoomTran
            //
            this.btnRoomTran.Name = "btnRoomTran";
            this.btnRoomTran.StyleController = this.layoutControl1;
            this.btnRoomTran.TabIndex = 56;
            this.btnRoomTran.Text = "Chuyển phòng";
            this.btnRoomTran.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnRoomTran.Click += new System.EventHandler(this.btnRoomTran_Click);
            //
            // btnBordereau
            //
            this.btnBordereau.Name = "btnBordereau";
            this.btnBordereau.StyleController = this.layoutControl1;
            this.btnBordereau.TabIndex = 57;
            this.btnBordereau.Text = "Bảng kê (F5)";
            this.btnBordereau.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnBordereau.Click += new System.EventHandler(this.btnBordereau_Click);
            //
            // btnDepositReq
            //
            this.btnDepositReq.Name = "btnDepositReq";
            this.btnDepositReq.StyleController = this.layoutControl1;
            this.btnDepositReq.TabIndex = 74;
            this.btnDepositReq.Text = "Yêu cầu tạm ứng";
            this.btnDepositReq.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnDepositReq.Click += new System.EventHandler(this.btnDepositReq_Click);
            //
            // btnProcess
            //
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.StyleController = this.layoutControl1;
            this.btnProcess.TabIndex = 58;
            this.btnProcess.Text = "Xử lý (Ctrl X)";
            this.btnProcess.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnProcess.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnProcess.Appearance.Options.UseFont = true;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            //
            // Root
            //
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcgFilter,
            this.lciBtnCardNotFinished,
            this.lciBtnCardAll,
            this.lciBtnCardWait,
            this.lciBtnCardDoing,
            this.lciBtnCardDone,
            this.lciBtnCardMissCall,
            this.emptySpaceItem1,
            this.lciGridControlSereServ,
            this.lciLblPageInfo,
            this.lciUcPaging1,
            this.lciBtnExportExcel,
            this.splitterMain,
            this.lcgPatientInfo,
            this.splitterInfo,
            this.lciTabAdditionType,
            this.tabRightBottom,
            this.lciLblServiceReqCount,
            this.lciLblSereServCount,
            this.lciChkPriorityTime,
            this.lciChkScreenSaver,
            this.lciChkAutoReload,
            this.lciTxtCallPatientCPA,
            this.lciTxtSecretaryLoginname,
            this.lciCboSecretary,
            this.lciBtnCallPatient,
            this.lciBtnRecallPatient,
            this.lciBtnMissCall,
            this.lciBtnNotEnter,
            this.lciTxtGateNumber,
            this.lciTxtStepNumber,
            this.emptySpaceItem3,
            this.lciBtnUnStart,
            this.lciBtnAddService,
            this.lciBtnServiceReqList,
            this.lciBtnTreatmentHistory,
            this.lciBtnRoomTran,
            this.lciBtnDepositReq,
            this.lciBtnBordereau,
            this.lciBtnProcess});
            this.Root.Location = new System.Drawing.Point(0, 0);
            this.Root.Name = "Root";
            this.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.Root.Size = new System.Drawing.Size(1366, 700);
            this.Root.TextVisible = false;
            //
            // lciCboTimeType
            //
            this.lciCboTimeType.Control = this.cboTimeType;
            this.lciCboTimeType.Location = new System.Drawing.Point(0, 0);
            this.lciCboTimeType.Name = "lciCboTimeType";
            this.lciCboTimeType.Size = new System.Drawing.Size(155, 26);
            this.lciCboTimeType.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciCboTimeType.MaxSize = new System.Drawing.Size(155, 26);
            this.lciCboTimeType.MinSize = new System.Drawing.Size(155, 26);
            this.lciCboTimeType.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciCboTimeType.Text = "Thời gian:";
            this.lciCboTimeType.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCboTimeType.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCboTimeType.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciCboTimeType.TextSize = new System.Drawing.Size(58, 20);
            this.lciCboTimeType.TextToControlDistance = 5;
            //
            // lciDtTimeFrom
            //
            this.lciDtTimeFrom.Control = this.dtTimeFrom;
            this.lciDtTimeFrom.Location = new System.Drawing.Point(155, 0);
            this.lciDtTimeFrom.Name = "lciDtTimeFrom";
            this.lciDtTimeFrom.Size = new System.Drawing.Size(64, 26);
            this.lciDtTimeFrom.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciDtTimeFrom.MaxSize = new System.Drawing.Size(64, 26);
            this.lciDtTimeFrom.MinSize = new System.Drawing.Size(64, 26);
            this.lciDtTimeFrom.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciDtTimeFrom.TextSize = new System.Drawing.Size(0, 0);
            this.lciDtTimeFrom.TextVisible = false;
            //
            // lciDtTimeTo
            //
            this.lciDtTimeTo.Control = this.dtTimeTo;
            this.lciDtTimeTo.Location = new System.Drawing.Point(219, 0);
            this.lciDtTimeTo.Name = "lciDtTimeTo";
            this.lciDtTimeTo.Size = new System.Drawing.Size(91, 26);
            this.lciDtTimeTo.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciDtTimeTo.MaxSize = new System.Drawing.Size(91, 26);
            this.lciDtTimeTo.MinSize = new System.Drawing.Size(91, 26);
            this.lciDtTimeTo.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciDtTimeTo.TextSize = new System.Drawing.Size(0, 0);
            this.lciDtTimeTo.TextVisible = false;
            //
            // lciCboStatus
            //
            this.lciCboStatus.Control = this.cboStatus;
            this.lciCboStatus.Location = new System.Drawing.Point(310, 0);
            this.lciCboStatus.Name = "lciCboStatus";
            this.lciCboStatus.Size = new System.Drawing.Size(152, 26);
            this.lciCboStatus.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciCboStatus.MaxSize = new System.Drawing.Size(152, 26);
            this.lciCboStatus.MinSize = new System.Drawing.Size(152, 26);
            this.lciCboStatus.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciCboStatus.Text = "Trạng thái:";
            this.lciCboStatus.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            this.lciCboStatus.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCboStatus.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCboStatus.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciCboStatus.TextSize = new System.Drawing.Size(57, 20);
            this.lciCboStatus.TextToControlDistance = 5;
            //
            // lciCboDepartment
            //
            this.lciCboDepartment.Control = this.cboDepartment;
            this.lciCboDepartment.Location = new System.Drawing.Point(462, 0);
            this.lciCboDepartment.Name = "lciCboDepartment";
            this.lciCboDepartment.Size = new System.Drawing.Size(152, 26);
            this.lciCboDepartment.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciCboDepartment.MaxSize = new System.Drawing.Size(152, 26);
            this.lciCboDepartment.MinSize = new System.Drawing.Size(152, 26);
            this.lciCboDepartment.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciCboDepartment.Text = "Khoa CĐ:";
            this.lciCboDepartment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.lciCboDepartment.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCboDepartment.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCboDepartment.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciCboDepartment.TextSize = new System.Drawing.Size(49, 20);
            this.lciCboDepartment.TextToControlDistance = 5;
            //
            // lciCboRoom
            //
            this.lciCboRoom.Control = this.cboRoom;
            this.lciCboRoom.Location = new System.Drawing.Point(614, 0);
            this.lciCboRoom.Name = "lciCboRoom";
            this.lciCboRoom.Size = new System.Drawing.Size(152, 26);
            this.lciCboRoom.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciCboRoom.MaxSize = new System.Drawing.Size(152, 26);
            this.lciCboRoom.MinSize = new System.Drawing.Size(152, 26);
            this.lciCboRoom.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciCboRoom.Text = "Phòng CĐ:";
            this.lciCboRoom.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.lciCboRoom.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCboRoom.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCboRoom.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciCboRoom.TextSize = new System.Drawing.Size(55, 20);
            this.lciCboRoom.TextToControlDistance = 5;
            //
            // lciCboPatientType
            //
            this.lciCboPatientType.Control = this.cboPatientType;
            this.lciCboPatientType.Location = new System.Drawing.Point(766, 0);
            this.lciCboPatientType.Name = "lciCboPatientType";
            this.lciCboPatientType.Size = new System.Drawing.Size(152, 26);
            this.lciCboPatientType.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciCboPatientType.MaxSize = new System.Drawing.Size(152, 26);
            this.lciCboPatientType.MinSize = new System.Drawing.Size(152, 26);
            this.lciCboPatientType.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciCboPatientType.Text = "Đối tượng:";
            this.lciCboPatientType.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.lciCboPatientType.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCboPatientType.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCboPatientType.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciCboPatientType.TextSize = new System.Drawing.Size(56, 20);
            this.lciCboPatientType.TextToControlDistance = 5;
            //
            // lciBtnSearch
            //
            this.lciBtnSearch.Control = this.btnSearch;
            this.lciBtnSearch.Location = new System.Drawing.Point(918, 0);
            this.lciBtnSearch.Name = "lciBtnSearch";
            this.lciBtnSearch.Size = new System.Drawing.Size(82, 26);
            this.lciBtnSearch.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnSearch.MaxSize = new System.Drawing.Size(81, 26);
            this.lciBtnSearch.MinSize = new System.Drawing.Size(81, 26);
            this.lciBtnSearch.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnSearch.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnSearch.TextVisible = false;
            //
            // lciTxtPatientKey
            //
            this.lciTxtPatientKey.Control = this.txtPatientKey;
            this.lciTxtPatientKey.Location = new System.Drawing.Point(0, 26);
            this.lciTxtPatientKey.Name = "lciTxtPatientKey";
            this.lciTxtPatientKey.Size = new System.Drawing.Size(310, 26);
            this.lciTxtPatientKey.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciTxtPatientKey.MaxSize = new System.Drawing.Size(310, 26);
            this.lciTxtPatientKey.MinSize = new System.Drawing.Size(310, 26);
            this.lciTxtPatientKey.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciTxtPatientKey.Text = "Bệnh nhân:";
            this.lciTxtPatientKey.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciTxtPatientKey.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciTxtPatientKey.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciTxtPatientKey.TextSize = new System.Drawing.Size(58, 20);
            this.lciTxtPatientKey.TextToControlDistance = 5;
            //
            // lciTxtSearchKey
            //
            this.lciTxtSearchKey.Control = this.txtSearchKey;
            this.lciTxtSearchKey.Location = new System.Drawing.Point(310, 26);
            this.lciTxtSearchKey.Name = "lciTxtSearchKey";
            this.lciTxtSearchKey.Size = new System.Drawing.Size(152, 26);
            this.lciTxtSearchKey.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciTxtSearchKey.MaxSize = new System.Drawing.Size(152, 26);
            this.lciTxtSearchKey.MinSize = new System.Drawing.Size(152, 26);
            this.lciTxtSearchKey.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciTxtSearchKey.Text = "Từ khóa:";
            this.lciTxtSearchKey.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciTxtSearchKey.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciTxtSearchKey.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciTxtSearchKey.TextSize = new System.Drawing.Size(46, 20);
            this.lciTxtSearchKey.TextToControlDistance = 5;
            //
            // lciCboServiceType
            //
            this.lciCboServiceType.Control = this.cboServiceType;
            this.lciCboServiceType.Location = new System.Drawing.Point(462, 26);
            this.lciCboServiceType.Name = "lciCboServiceType";
            this.lciCboServiceType.Size = new System.Drawing.Size(152, 26);
            this.lciCboServiceType.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciCboServiceType.MaxSize = new System.Drawing.Size(152, 26);
            this.lciCboServiceType.MinSize = new System.Drawing.Size(152, 26);
            this.lciCboServiceType.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciCboServiceType.Text = "Loại dịch vụ:";
            this.lciCboServiceType.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.lciCboServiceType.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCboServiceType.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCboServiceType.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciCboServiceType.TextSize = new System.Drawing.Size(64, 20);
            this.lciCboServiceType.TextToControlDistance = 5;
            //
            // lciCboMachine
            //
            this.lciCboMachine.Control = this.cboMachine;
            this.lciCboMachine.Location = new System.Drawing.Point(614, 26);
            this.lciCboMachine.Name = "lciCboMachine";
            this.lciCboMachine.Size = new System.Drawing.Size(152, 26);
            this.lciCboMachine.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciCboMachine.MaxSize = new System.Drawing.Size(152, 26);
            this.lciCboMachine.MinSize = new System.Drawing.Size(152, 26);
            this.lciCboMachine.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciCboMachine.Text = "Máy xử lý:";
            this.lciCboMachine.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.lciCboMachine.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCboMachine.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCboMachine.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciCboMachine.TextSize = new System.Drawing.Size(52, 20);
            this.lciCboMachine.TextToControlDistance = 5;
            //
            // lciCboGender
            //
            this.lciCboGender.Control = this.cboGender;
            this.lciCboGender.Location = new System.Drawing.Point(766, 26);
            this.lciCboGender.Name = "lciCboGender";
            this.lciCboGender.Size = new System.Drawing.Size(152, 26);
            this.lciCboGender.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciCboGender.MaxSize = new System.Drawing.Size(152, 26);
            this.lciCboGender.MinSize = new System.Drawing.Size(152, 26);
            this.lciCboGender.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciCboGender.Text = "Giới tính:";
            this.lciCboGender.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.lciCboGender.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCboGender.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCboGender.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciCboGender.TextSize = new System.Drawing.Size(48, 20);
            this.lciCboGender.TextToControlDistance = 5;
            //
            // lciBtnRefresh
            //
            this.lciBtnRefresh.Control = this.btnRefresh;
            this.lciBtnRefresh.Location = new System.Drawing.Point(918, 26);
            this.lciBtnRefresh.Name = "lciBtnRefresh";
            this.lciBtnRefresh.Size = new System.Drawing.Size(82, 26);
            this.lciBtnRefresh.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnRefresh.MaxSize = new System.Drawing.Size(81, 26);
            this.lciBtnRefresh.MinSize = new System.Drawing.Size(81, 26);
            this.lciBtnRefresh.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnRefresh.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnRefresh.TextVisible = false;
            this.lciBtnRefresh.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            //
            // lciCboService
            //
            this.lciCboService.Control = this.cboService;
            this.lciCboService.Location = new System.Drawing.Point(0, 52);
            this.lciCboService.Name = "lciCboService";
            this.lciCboService.Size = new System.Drawing.Size(310, 26);
            this.lciCboService.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciCboService.MaxSize = new System.Drawing.Size(310, 26);
            this.lciCboService.MinSize = new System.Drawing.Size(310, 26);
            this.lciCboService.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciCboService.Text = "Dịch vụ:";
            this.lciCboService.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.lciCboService.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCboService.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCboService.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciCboService.TextSize = new System.Drawing.Size(58, 20);
            this.lciCboService.TextToControlDistance = 5;
            //
            // lciCboTreatmentType
            //
            this.lciCboTreatmentType.Control = this.cboTreatmentType;
            this.lciCboTreatmentType.Location = new System.Drawing.Point(310, 52);
            this.lciCboTreatmentType.Name = "lciCboTreatmentType";
            this.lciCboTreatmentType.Size = new System.Drawing.Size(152, 26);
            this.lciCboTreatmentType.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciCboTreatmentType.MaxSize = new System.Drawing.Size(152, 26);
            this.lciCboTreatmentType.MinSize = new System.Drawing.Size(152, 26);
            this.lciCboTreatmentType.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciCboTreatmentType.Text = "Diện điều trị:";
            this.lciCboTreatmentType.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.lciCboTreatmentType.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCboTreatmentType.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCboTreatmentType.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciCboTreatmentType.TextSize = new System.Drawing.Size(70, 20);
            this.lciCboTreatmentType.TextToControlDistance = 5;
            //
            // lciCboKskContract
            //
            this.lciCboKskContract.Control = this.cboKskContract;
            this.lciCboKskContract.Location = new System.Drawing.Point(462, 52);
            this.lciCboKskContract.Name = "lciCboKskContract";
            this.lciCboKskContract.Size = new System.Drawing.Size(152, 26);
            this.lciCboKskContract.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciCboKskContract.MaxSize = new System.Drawing.Size(152, 26);
            this.lciCboKskContract.MinSize = new System.Drawing.Size(152, 26);
            this.lciCboKskContract.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciCboKskContract.Text = "Hợp đồng KSK:";
            this.lciCboKskContract.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.lciCboKskContract.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCboKskContract.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCboKskContract.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciCboKskContract.TextSize = new System.Drawing.Size(72, 20);
            this.lciCboKskContract.TextToControlDistance = 5;
            //
            // lciCboSubclinicalPres
            //
            this.lciCboSubclinicalPres.Control = this.cboSubclinicalPres;
            this.lciCboSubclinicalPres.Location = new System.Drawing.Point(614, 52);
            this.lciCboSubclinicalPres.Name = "lciCboSubclinicalPres";
            this.lciCboSubclinicalPres.Size = new System.Drawing.Size(152, 26);
            this.lciCboSubclinicalPres.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciCboSubclinicalPres.MaxSize = new System.Drawing.Size(152, 26);
            this.lciCboSubclinicalPres.MinSize = new System.Drawing.Size(152, 26);
            this.lciCboSubclinicalPres.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciCboSubclinicalPres.Text = "Kê đơn CLS:";
            this.lciCboSubclinicalPres.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.lciCboSubclinicalPres.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCboSubclinicalPres.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCboSubclinicalPres.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciCboSubclinicalPres.TextSize = new System.Drawing.Size(60, 20);
            this.lciCboSubclinicalPres.TextToControlDistance = 5;
            //
            // lciCboInDebt
            //
            this.lciCboInDebt.Control = this.cboInDebt;
            this.lciCboInDebt.Location = new System.Drawing.Point(766, 52);
            this.lciCboInDebt.Name = "lciCboInDebt";
            this.lciCboInDebt.Size = new System.Drawing.Size(152, 26);
            this.lciCboInDebt.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciCboInDebt.MaxSize = new System.Drawing.Size(152, 26);
            this.lciCboInDebt.MinSize = new System.Drawing.Size(152, 26);
            this.lciCboInDebt.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciCboInDebt.Text = "Nợ viện phí:";
            this.lciCboInDebt.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.lciCboInDebt.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciCboInDebt.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciCboInDebt.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciCboInDebt.TextSize = new System.Drawing.Size(62, 20);
            this.lciCboInDebt.TextToControlDistance = 5;
            //
            // lciChkIsResult
            //
            this.lciChkIsResult.Control = this.chkIsResult;
            this.lciChkIsResult.Location = new System.Drawing.Point(918, 52);
            this.lciChkIsResult.Name = "lciChkIsResult";
            this.lciChkIsResult.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.lciChkIsResult.Size = new System.Drawing.Size(82, 26);
            this.lciChkIsResult.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciChkIsResult.MaxSize = new System.Drawing.Size(82, 26);
            this.lciChkIsResult.MinSize = new System.Drawing.Size(82, 26);
            this.lciChkIsResult.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciChkIsResult.TextSize = new System.Drawing.Size(0, 0);
            this.lciChkIsResult.TextVisible = false;
            //
            // lcgFilter
            //
            this.lcgFilter.GroupBordersVisible = false;
            this.lcgFilter.TextVisible = false;
            this.lcgFilter.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.lcgFilter.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcgFilter.LayoutMode = DevExpress.XtraLayout.Utils.LayoutMode.Table;
            this.lcgFilter.OptionsTableLayoutGroup.ColumnDefinitions.Add(new DevExpress.XtraLayout.ColumnDefinition() { SizeType = System.Windows.Forms.SizeType.Absolute, Width = 155D });
            this.lcgFilter.OptionsTableLayoutGroup.ColumnDefinitions.Add(new DevExpress.XtraLayout.ColumnDefinition() { SizeType = System.Windows.Forms.SizeType.Absolute, Width = 64D });
            this.lcgFilter.OptionsTableLayoutGroup.ColumnDefinitions.Add(new DevExpress.XtraLayout.ColumnDefinition() { SizeType = System.Windows.Forms.SizeType.Absolute, Width = 91D });
            this.lcgFilter.OptionsTableLayoutGroup.ColumnDefinitions.Add(new DevExpress.XtraLayout.ColumnDefinition() { SizeType = System.Windows.Forms.SizeType.Percent, Width = 25D });
            this.lcgFilter.OptionsTableLayoutGroup.ColumnDefinitions.Add(new DevExpress.XtraLayout.ColumnDefinition() { SizeType = System.Windows.Forms.SizeType.Percent, Width = 25D });
            this.lcgFilter.OptionsTableLayoutGroup.ColumnDefinitions.Add(new DevExpress.XtraLayout.ColumnDefinition() { SizeType = System.Windows.Forms.SizeType.Percent, Width = 25D });
            this.lcgFilter.OptionsTableLayoutGroup.ColumnDefinitions.Add(new DevExpress.XtraLayout.ColumnDefinition() { SizeType = System.Windows.Forms.SizeType.Percent, Width = 25D });
            this.lcgFilter.OptionsTableLayoutGroup.ColumnDefinitions.Add(new DevExpress.XtraLayout.ColumnDefinition() { SizeType = System.Windows.Forms.SizeType.Absolute, Width = 82D });
            this.lcgFilter.OptionsTableLayoutGroup.RowDefinitions.Add(new DevExpress.XtraLayout.RowDefinition() { SizeType = System.Windows.Forms.SizeType.Absolute, Height = 26D });
            this.lcgFilter.OptionsTableLayoutGroup.RowDefinitions.Add(new DevExpress.XtraLayout.RowDefinition() { SizeType = System.Windows.Forms.SizeType.Absolute, Height = 26D });
            this.lcgFilter.OptionsTableLayoutGroup.RowDefinitions.Add(new DevExpress.XtraLayout.RowDefinition() { SizeType = System.Windows.Forms.SizeType.Absolute, Height = 26D });
            this.lcgFilter.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciCboTimeType,
            this.lciDtTimeFrom,
            this.lciDtTimeTo,
            this.lciCboStatus,
            this.lciCboDepartment,
            this.lciCboRoom,
            this.lciCboPatientType,
            this.lciBtnSearch,
            this.lciTxtPatientKey,
            this.lciTxtSearchKey,
            this.lciCboServiceType,
            this.lciCboMachine,
            this.lciCboGender,
            this.lciBtnRefresh,
            this.lciCboService,
            this.lciCboTreatmentType,
            this.lciCboKskContract,
            this.lciCboSubclinicalPres,
            this.lciCboInDebt,
            this.lciChkIsResult});
            this.lcgFilter.Location = new System.Drawing.Point(0, 0);
            this.lcgFilter.Name = "lcgFilter";
            this.lcgFilter.Size = new System.Drawing.Size(1000, 78);
            this.lciCboTimeType.OptionsTableLayoutItem.RowIndex = 0;
            this.lciCboTimeType.OptionsTableLayoutItem.ColumnIndex = 0;
            this.lciDtTimeFrom.OptionsTableLayoutItem.RowIndex = 0;
            this.lciDtTimeFrom.OptionsTableLayoutItem.ColumnIndex = 1;
            this.lciDtTimeTo.OptionsTableLayoutItem.RowIndex = 0;
            this.lciDtTimeTo.OptionsTableLayoutItem.ColumnIndex = 2;
            this.lciCboStatus.OptionsTableLayoutItem.RowIndex = 0;
            this.lciCboStatus.OptionsTableLayoutItem.ColumnIndex = 3;
            this.lciCboDepartment.OptionsTableLayoutItem.RowIndex = 0;
            this.lciCboDepartment.OptionsTableLayoutItem.ColumnIndex = 4;
            this.lciCboRoom.OptionsTableLayoutItem.RowIndex = 0;
            this.lciCboRoom.OptionsTableLayoutItem.ColumnIndex = 5;
            this.lciCboPatientType.OptionsTableLayoutItem.RowIndex = 0;
            this.lciCboPatientType.OptionsTableLayoutItem.ColumnIndex = 6;
            this.lciBtnSearch.OptionsTableLayoutItem.RowIndex = 0;
            this.lciBtnSearch.OptionsTableLayoutItem.ColumnIndex = 7;
            this.lciTxtPatientKey.OptionsTableLayoutItem.RowIndex = 1;
            this.lciTxtPatientKey.OptionsTableLayoutItem.ColumnIndex = 0;
            this.lciTxtPatientKey.OptionsTableLayoutItem.ColumnSpan = 3;
            this.lciTxtSearchKey.OptionsTableLayoutItem.RowIndex = 1;
            this.lciTxtSearchKey.OptionsTableLayoutItem.ColumnIndex = 3;
            this.lciCboServiceType.OptionsTableLayoutItem.RowIndex = 1;
            this.lciCboServiceType.OptionsTableLayoutItem.ColumnIndex = 4;
            this.lciCboMachine.OptionsTableLayoutItem.RowIndex = 1;
            this.lciCboMachine.OptionsTableLayoutItem.ColumnIndex = 5;
            this.lciCboGender.OptionsTableLayoutItem.RowIndex = 1;
            this.lciCboGender.OptionsTableLayoutItem.ColumnIndex = 6;
            this.lciBtnRefresh.OptionsTableLayoutItem.RowIndex = 1;
            this.lciBtnRefresh.OptionsTableLayoutItem.ColumnIndex = 7;
            this.lciCboService.OptionsTableLayoutItem.RowIndex = 2;
            this.lciCboService.OptionsTableLayoutItem.ColumnIndex = 0;
            this.lciCboService.OptionsTableLayoutItem.ColumnSpan = 3;
            this.lciCboTreatmentType.OptionsTableLayoutItem.RowIndex = 2;
            this.lciCboTreatmentType.OptionsTableLayoutItem.ColumnIndex = 3;
            this.lciCboKskContract.OptionsTableLayoutItem.RowIndex = 2;
            this.lciCboKskContract.OptionsTableLayoutItem.ColumnIndex = 4;
            this.lciCboSubclinicalPres.OptionsTableLayoutItem.RowIndex = 2;
            this.lciCboSubclinicalPres.OptionsTableLayoutItem.ColumnIndex = 5;
            this.lciCboInDebt.OptionsTableLayoutItem.RowIndex = 2;
            this.lciCboInDebt.OptionsTableLayoutItem.ColumnIndex = 6;
            this.lciChkIsResult.OptionsTableLayoutItem.RowIndex = 2;
            this.lciChkIsResult.OptionsTableLayoutItem.ColumnIndex = 7;
            //
            // lciBtnCardAll
            //
            this.lciBtnCardAll.Control = this.btnCardAll;
            this.lciBtnCardAll.Location = new System.Drawing.Point(0, 78);
            this.lciBtnCardAll.Name = "lciBtnCardAll";
            this.lciBtnCardAll.Size = new System.Drawing.Size(120, 28);
            this.lciBtnCardAll.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnCardAll.MaxSize = new System.Drawing.Size(120, 28);
            this.lciBtnCardAll.MinSize = new System.Drawing.Size(120, 28);
            this.lciBtnCardAll.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnCardAll.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnCardAll.TextVisible = false;
            //
            // lciBtnCardWait
            //
            this.lciBtnCardWait.Control = this.btnCardWait;
            this.lciBtnCardWait.Location = new System.Drawing.Point(270, 78);
            this.lciBtnCardWait.Name = "lciBtnCardWait";
            this.lciBtnCardWait.Size = new System.Drawing.Size(162, 28);
            this.lciBtnCardWait.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnCardWait.MaxSize = new System.Drawing.Size(162, 28);
            this.lciBtnCardWait.MinSize = new System.Drawing.Size(162, 28);
            this.lciBtnCardWait.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnCardWait.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnCardWait.TextVisible = false;
            //
            // lciBtnCardDoing
            //
            this.lciBtnCardDoing.Control = this.btnCardDoing;
            this.lciBtnCardDoing.Location = new System.Drawing.Point(432, 78);
            this.lciBtnCardDoing.Name = "lciBtnCardDoing";
            this.lciBtnCardDoing.Size = new System.Drawing.Size(171, 28);
            this.lciBtnCardDoing.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnCardDoing.MaxSize = new System.Drawing.Size(171, 28);
            this.lciBtnCardDoing.MinSize = new System.Drawing.Size(171, 28);
            this.lciBtnCardDoing.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnCardDoing.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnCardDoing.TextVisible = false;
            //
            // lciBtnCardDone
            //
            this.lciBtnCardDone.Control = this.btnCardDone;
            this.lciBtnCardDone.Location = new System.Drawing.Point(603, 78);
            this.lciBtnCardDone.Name = "lciBtnCardDone";
            this.lciBtnCardDone.Size = new System.Drawing.Size(157, 28);
            this.lciBtnCardDone.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnCardDone.MaxSize = new System.Drawing.Size(157, 28);
            this.lciBtnCardDone.MinSize = new System.Drawing.Size(157, 28);
            this.lciBtnCardDone.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnCardDone.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnCardDone.TextVisible = false;
            //
            // lciBtnCardNotFinished
            //
            this.lciBtnCardNotFinished.Control = this.btnCardNotFinished;
            this.lciBtnCardNotFinished.Location = new System.Drawing.Point(120, 78);
            this.lciBtnCardNotFinished.Name = "lciBtnCardNotFinished";
            this.lciBtnCardNotFinished.Size = new System.Drawing.Size(150, 28);
            this.lciBtnCardNotFinished.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnCardNotFinished.MaxSize = new System.Drawing.Size(150, 28);
            this.lciBtnCardNotFinished.MinSize = new System.Drawing.Size(150, 28);
            this.lciBtnCardNotFinished.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnCardNotFinished.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnCardNotFinished.TextVisible = false;
            //
            // lciBtnCardMissCall
            //
            this.lciBtnCardMissCall.Control = this.btnCardMissCall;
            this.lciBtnCardMissCall.Location = new System.Drawing.Point(760, 78);
            this.lciBtnCardMissCall.Name = "lciBtnCardMissCall";
            this.lciBtnCardMissCall.Size = new System.Drawing.Size(120, 28);
            this.lciBtnCardMissCall.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnCardMissCall.MaxSize = new System.Drawing.Size(120, 28);
            this.lciBtnCardMissCall.MinSize = new System.Drawing.Size(120, 28);
            this.lciBtnCardMissCall.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnCardMissCall.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnCardMissCall.TextVisible = false;
            //
            // emptySpaceItem1
            //
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(880, 78);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(120, 28);
            this.emptySpaceItem1.MaxSize = new System.Drawing.Size(0, 28);
            this.emptySpaceItem1.MinSize = new System.Drawing.Size(5, 28);
            this.emptySpaceItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            //
            // lciGridControlSereServ
            //
            this.lciGridControlSereServ.Control = this.gridControlSereServ;
            this.lciGridControlSereServ.Location = new System.Drawing.Point(0, 106);
            this.lciGridControlSereServ.Name = "lciGridControlSereServ";
            this.lciGridControlSereServ.Size = new System.Drawing.Size(1000, 508);
            this.lciGridControlSereServ.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciGridControlSereServ.TextSize = new System.Drawing.Size(0, 0);
            this.lciGridControlSereServ.TextVisible = false;
            //
            // lciLblPageInfo
            //
            this.lciLblPageInfo.Control = this.lblPageInfo;
            this.lciLblPageInfo.Location = new System.Drawing.Point(0, 614);
            this.lciLblPageInfo.Name = "lciLblPageInfo";
            this.lciLblPageInfo.Size = new System.Drawing.Size(265, 30);
            this.lciLblPageInfo.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblPageInfo.MaxSize = new System.Drawing.Size(265, 30);
            this.lciLblPageInfo.MinSize = new System.Drawing.Size(265, 30);
            this.lciLblPageInfo.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciLblPageInfo.TextSize = new System.Drawing.Size(0, 0);
            this.lciLblPageInfo.TextVisible = false;
            //
            // lciUcPaging1
            //
            this.lciUcPaging1.Control = this.ucPaging1;
            this.lciUcPaging1.Location = new System.Drawing.Point(265, 614);
            this.lciUcPaging1.Name = "lciUcPaging1";
            this.lciUcPaging1.Size = new System.Drawing.Size(660, 30);
            this.lciUcPaging1.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciUcPaging1.MaxSize = new System.Drawing.Size(0, 30);
            this.lciUcPaging1.MinSize = new System.Drawing.Size(30, 30);
            this.lciUcPaging1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciUcPaging1.TextSize = new System.Drawing.Size(0, 0);
            this.lciUcPaging1.TextVisible = false;
            //
            // lciBtnExportExcel
            //
            this.lciBtnExportExcel.Control = this.btnExportExcel;
            this.lciBtnExportExcel.Location = new System.Drawing.Point(925, 614);
            this.lciBtnExportExcel.Name = "lciBtnExportExcel";
            this.lciBtnExportExcel.Size = new System.Drawing.Size(75, 30);
            this.lciBtnExportExcel.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnExportExcel.MaxSize = new System.Drawing.Size(75, 30);
            this.lciBtnExportExcel.MinSize = new System.Drawing.Size(75, 30);
            this.lciBtnExportExcel.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnExportExcel.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnExportExcel.TextVisible = false;
            //
            // splitterMain
            //
            this.splitterMain.AllowHotTrack = true;
            this.splitterMain.Location = new System.Drawing.Point(1000, 0);
            this.splitterMain.Name = "splitterMain";
            this.splitterMain.Size = new System.Drawing.Size(6, 644);
            //
            // lciLblInfoPatientName
            //
            this.lciLblInfoPatientName.Control = this.lblInfoPatientName;
            this.lciLblInfoPatientName.Location = new System.Drawing.Point(0, 0);
            this.lciLblInfoPatientName.Name = "lciLblInfoPatientName";
            this.lciLblInfoPatientName.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoPatientName.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoPatientName.Text = "Tên BN:";
            this.lciLblInfoPatientName.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoPatientName.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoPatientName.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoPatientName.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoPatientName.TextToControlDistance = 5;
            //
            // lciLblInfoPatientCode
            //
            this.lciLblInfoPatientCode.Control = this.lblInfoPatientCode;
            this.lciLblInfoPatientCode.Location = new System.Drawing.Point(0, 20);
            this.lciLblInfoPatientCode.Name = "lciLblInfoPatientCode";
            this.lciLblInfoPatientCode.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoPatientCode.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoPatientCode.Text = "Mã BN:";
            this.lciLblInfoPatientCode.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoPatientCode.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoPatientCode.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoPatientCode.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoPatientCode.TextToControlDistance = 5;
            //
            // lciLblInfoDob
            //
            this.lciLblInfoDob.Control = this.lblInfoDob;
            this.lciLblInfoDob.Location = new System.Drawing.Point(0, 40);
            this.lciLblInfoDob.Name = "lciLblInfoDob";
            this.lciLblInfoDob.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoDob.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoDob.Text = "Ngày sinh:";
            this.lciLblInfoDob.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoDob.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoDob.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoDob.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoDob.TextToControlDistance = 5;
            //
            // lciLblInfoGender
            //
            this.lciLblInfoGender.Control = this.lblInfoGender;
            this.lciLblInfoGender.Location = new System.Drawing.Point(0, 60);
            this.lciLblInfoGender.Name = "lciLblInfoGender";
            this.lciLblInfoGender.Size = new System.Drawing.Size(210, 20);
            this.lciLblInfoGender.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoGender.Text = "Giới:";
            this.lciLblInfoGender.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoGender.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoGender.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoGender.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoGender.TextToControlDistance = 5;
            //
            // lciLblInfoAge
            //
            this.lciLblInfoAge.Control = this.lblInfoAge;
            this.lciLblInfoAge.Location = new System.Drawing.Point(210, 60);
            this.lciLblInfoAge.Name = "lciLblInfoAge";
            this.lciLblInfoAge.Size = new System.Drawing.Size(140, 20);
            this.lciLblInfoAge.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoAge.Text = "Tuổi:";
            this.lciLblInfoAge.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoAge.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoAge.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoAge.TextSize = new System.Drawing.Size(59, 20);
            this.lciLblInfoAge.TextToControlDistance = 5;
            //
            // lciLblInfoPatientType
            //
            this.lciLblInfoPatientType.Control = this.lblInfoPatientType;
            this.lciLblInfoPatientType.Location = new System.Drawing.Point(0, 80);
            this.lciLblInfoPatientType.Name = "lciLblInfoPatientType";
            this.lciLblInfoPatientType.Size = new System.Drawing.Size(210, 20);
            this.lciLblInfoPatientType.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoPatientType.Text = "Đối tượng:";
            this.lciLblInfoPatientType.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoPatientType.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoPatientType.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoPatientType.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoPatientType.TextToControlDistance = 5;
            //
            // lciLblInfoBloodType
            //
            this.lciLblInfoBloodType.Control = this.lblInfoBloodType;
            this.lciLblInfoBloodType.Location = new System.Drawing.Point(210, 80);
            this.lciLblInfoBloodType.Name = "lciLblInfoBloodType";
            this.lciLblInfoBloodType.Size = new System.Drawing.Size(140, 20);
            this.lciLblInfoBloodType.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoBloodType.Text = "Nhóm máu:";
            this.lciLblInfoBloodType.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoBloodType.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoBloodType.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoBloodType.TextSize = new System.Drawing.Size(59, 20);
            this.lciLblInfoBloodType.TextToControlDistance = 5;
            //
            // lciLblInfoStatus
            //
            this.lciLblInfoStatus.Control = this.lblInfoStatus;
            this.lciLblInfoStatus.Location = new System.Drawing.Point(0, 100);
            this.lciLblInfoStatus.Name = "lciLblInfoStatus";
            this.lciLblInfoStatus.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoStatus.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoStatus.Text = "Trạng thái:";
            this.lciLblInfoStatus.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoStatus.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoStatus.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoStatus.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoStatus.TextToControlDistance = 5;
            //
            // lciLblInfoAddress
            //
            this.lciLblInfoAddress.Control = this.lblInfoAddress;
            this.lciLblInfoAddress.Location = new System.Drawing.Point(0, 120);
            this.lciLblInfoAddress.Name = "lciLblInfoAddress";
            this.lciLblInfoAddress.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoAddress.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoAddress.Text = "Địa chỉ:";
            this.lciLblInfoAddress.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoAddress.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoAddress.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoAddress.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoAddress.TextToControlDistance = 5;
            //
            // lciLblInfoInDepartment
            //
            this.lciLblInfoInDepartment.Control = this.lblInfoInDepartment;
            this.lciLblInfoInDepartment.Location = new System.Drawing.Point(0, 140);
            this.lciLblInfoInDepartment.Name = "lciLblInfoInDepartment";
            this.lciLblInfoInDepartment.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoInDepartment.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoInDepartment.Text = "Khoa nhập viện:";
            this.lciLblInfoInDepartment.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoInDepartment.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoInDepartment.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoInDepartment.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoInDepartment.TextToControlDistance = 5;
            //
            // lciLblInfoHeinCard
            //
            this.lciLblInfoHeinCard.Control = this.lblInfoHeinCard;
            this.lciLblInfoHeinCard.Location = new System.Drawing.Point(0, 160);
            this.lciLblInfoHeinCard.Name = "lciLblInfoHeinCard";
            this.lciLblInfoHeinCard.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoHeinCard.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoHeinCard.Text = "Số thẻ / hạn thẻ:";
            this.lciLblInfoHeinCard.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoHeinCard.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoHeinCard.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoHeinCard.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoHeinCard.TextToControlDistance = 5;
            //
            // lciLblInfoIcdMain
            //
            this.lciLblInfoIcdMain.Control = this.lblInfoIcdMain;
            this.lciLblInfoIcdMain.Location = new System.Drawing.Point(0, 180);
            this.lciLblInfoIcdMain.Name = "lciLblInfoIcdMain";
            this.lciLblInfoIcdMain.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoIcdMain.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoIcdMain.Text = "CĐ chính:";
            this.lciLblInfoIcdMain.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoIcdMain.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoIcdMain.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoIcdMain.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoIcdMain.TextToControlDistance = 5;
            //
            // lciLblInfoIcdSub
            //
            this.lciLblInfoIcdSub.Control = this.lblInfoIcdSub;
            this.lciLblInfoIcdSub.Location = new System.Drawing.Point(0, 200);
            this.lciLblInfoIcdSub.Name = "lciLblInfoIcdSub";
            this.lciLblInfoIcdSub.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoIcdSub.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoIcdSub.Text = "CĐ phụ:";
            this.lciLblInfoIcdSub.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoIcdSub.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoIcdSub.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoIcdSub.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoIcdSub.TextToControlDistance = 5;
            //
            // lciLblInfoNote
            //
            this.lciLblInfoNote.Control = this.lblInfoNote;
            this.lciLblInfoNote.Location = new System.Drawing.Point(0, 220);
            this.lciLblInfoNote.Name = "lciLblInfoNote";
            this.lciLblInfoNote.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoNote.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoNote.Text = "Ghi chú:";
            this.lciLblInfoNote.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoNote.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoNote.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoNote.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoNote.TextToControlDistance = 5;
            //
            // lciLblInfoPhone
            //
            this.lciLblInfoPhone.Control = this.lblInfoPhone;
            this.lciLblInfoPhone.Location = new System.Drawing.Point(0, 240);
            this.lciLblInfoPhone.Name = "lciLblInfoPhone";
            this.lciLblInfoPhone.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoPhone.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoPhone.Text = "Số điện thoại:";
            this.lciLblInfoPhone.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoPhone.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoPhone.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoPhone.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoPhone.TextToControlDistance = 5;
            this.lciLblInfoPhone.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            //
            // lciLblInfoExamEndType
            //
            this.lciLblInfoExamEndType.Control = this.lblInfoExamEndType;
            this.lciLblInfoExamEndType.Location = new System.Drawing.Point(0, 260);
            this.lciLblInfoExamEndType.Name = "lciLblInfoExamEndType";
            this.lciLblInfoExamEndType.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoExamEndType.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoExamEndType.Text = "TT xử trí:";
            this.lciLblInfoExamEndType.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoExamEndType.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoExamEndType.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoExamEndType.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoExamEndType.TextToControlDistance = 5;
            this.lciLblInfoExamEndType.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            //
            // lciLblInfoExamTreatmentEndType
            //
            this.lciLblInfoExamTreatmentEndType.Control = this.lblInfoExamTreatmentEndType;
            this.lciLblInfoExamTreatmentEndType.Location = new System.Drawing.Point(0, 280);
            this.lciLblInfoExamTreatmentEndType.Name = "lciLblInfoExamTreatmentEndType";
            this.lciLblInfoExamTreatmentEndType.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoExamTreatmentEndType.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoExamTreatmentEndType.Text = "Loại ra viện:";
            this.lciLblInfoExamTreatmentEndType.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoExamTreatmentEndType.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoExamTreatmentEndType.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoExamTreatmentEndType.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoExamTreatmentEndType.TextToControlDistance = 5;
            this.lciLblInfoExamTreatmentEndType.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            //
            // lciLblInfoExamTreatmentResult
            //
            this.lciLblInfoExamTreatmentResult.Control = this.lblInfoExamTreatmentResult;
            this.lciLblInfoExamTreatmentResult.Location = new System.Drawing.Point(0, 300);
            this.lciLblInfoExamTreatmentResult.Name = "lciLblInfoExamTreatmentResult";
            this.lciLblInfoExamTreatmentResult.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoExamTreatmentResult.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoExamTreatmentResult.Text = "Kết quả ra viện:";
            this.lciLblInfoExamTreatmentResult.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoExamTreatmentResult.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoExamTreatmentResult.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoExamTreatmentResult.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoExamTreatmentResult.TextToControlDistance = 5;
            this.lciLblInfoExamTreatmentResult.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            //
            // lciLblInfoTransferInMediOrg
            //
            this.lciLblInfoTransferInMediOrg.Control = this.lblInfoTransferInMediOrg;
            this.lciLblInfoTransferInMediOrg.Location = new System.Drawing.Point(0, 320);
            this.lciLblInfoTransferInMediOrg.Name = "lciLblInfoTransferInMediOrg";
            this.lciLblInfoTransferInMediOrg.Size = new System.Drawing.Size(350, 20);
            this.lciLblInfoTransferInMediOrg.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblInfoTransferInMediOrg.Text = "Nơi chuyển đến:";
            this.lciLblInfoTransferInMediOrg.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblInfoTransferInMediOrg.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblInfoTransferInMediOrg.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblInfoTransferInMediOrg.TextSize = new System.Drawing.Size(85, 20);
            this.lciLblInfoTransferInMediOrg.TextToControlDistance = 5;
            this.lciLblInfoTransferInMediOrg.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            //
            // emptySpaceInfo
            //
            this.emptySpaceInfo.AllowHotTrack = false;
            this.emptySpaceInfo.Location = new System.Drawing.Point(0, 340);
            this.emptySpaceInfo.Name = "emptySpaceInfo";
            this.emptySpaceInfo.Size = new System.Drawing.Size(350, 10);
            this.emptySpaceInfo.MinSize = new System.Drawing.Size(10, 1);
            this.emptySpaceInfo.MaxSize = new System.Drawing.Size(0, 0);
            this.emptySpaceInfo.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.emptySpaceInfo.TextSize = new System.Drawing.Size(0, 0);
            //
            // lcgPatientInfo
            //
            this.lcgPatientInfo.Text = "Thông tin bệnh nhân";
            this.lcgPatientInfo.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lcgPatientInfo.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcgPatientInfo.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciLblInfoPatientName,
            this.lciLblInfoPatientCode,
            this.lciLblInfoDob,
            this.lciLblInfoGender,
            this.lciLblInfoAge,
            this.lciLblInfoPatientType,
            this.lciLblInfoBloodType,
            this.lciLblInfoStatus,
            this.lciLblInfoAddress,
            this.lciLblInfoInDepartment,
            this.lciLblInfoHeinCard,
            this.lciLblInfoIcdMain,
            this.lciLblInfoIcdSub,
            this.lciLblInfoNote,
            this.lciLblInfoPhone,
            this.lciLblInfoExamEndType,
            this.lciLblInfoExamTreatmentEndType,
            this.lciLblInfoExamTreatmentResult,
            this.lciLblInfoTransferInMediOrg,
            this.emptySpaceInfo});
            this.lcgPatientInfo.Location = new System.Drawing.Point(1006, 0);
            this.lcgPatientInfo.Name = "lcgPatientInfo";
            this.lcgPatientInfo.Size = new System.Drawing.Size(360, 270);
            //
            // splitterInfo
            //
            this.splitterInfo.AllowHotTrack = true;
            this.splitterInfo.FixedStyle = DevExpress.XtraLayout.SplitterItemFixedStyles.LeftTop;
            this.splitterInfo.Location = new System.Drawing.Point(1006, 270);
            this.splitterInfo.Name = "splitterInfo";
            this.splitterInfo.Size = new System.Drawing.Size(360, 6);
            //
            // lciGridControlAddition
            //
            this.lciGridControlAddition.Control = this.panelAdditionTree;
            this.lciGridControlAddition.Location = new System.Drawing.Point(0, 0);
            this.lciGridControlAddition.Name = "lciGridControlAddition";
            this.lciGridControlAddition.Size = new System.Drawing.Size(175, 232);
            this.lciGridControlAddition.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciGridControlAddition.TextSize = new System.Drawing.Size(0, 0);
            this.lciGridControlAddition.TextVisible = false;
            //
            // lciGridControlExam
            //
            this.lciGridControlExam.Control = this.gridControlExam;
            this.lciGridControlExam.Location = new System.Drawing.Point(175, 0);
            this.lciGridControlExam.Name = "lciGridControlExam";
            this.lciGridControlExam.Size = new System.Drawing.Size(175, 232);
            this.lciGridControlExam.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciGridControlExam.TextSize = new System.Drawing.Size(0, 0);
            this.lciGridControlExam.TextVisible = false;
            this.lciGridControlExam.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            //
            // lciLblAdditionTotal
            //
            this.lciLblAdditionTotal.Control = this.lblAdditionTotal;
            this.lciLblAdditionTotal.Location = new System.Drawing.Point(0, 232);
            this.lciLblAdditionTotal.Name = "lciLblAdditionTotal";
            this.lciLblAdditionTotal.Size = new System.Drawing.Size(140, 28);
            this.lciLblAdditionTotal.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblAdditionTotal.MaxSize = new System.Drawing.Size(0, 28);
            this.lciLblAdditionTotal.MinSize = new System.Drawing.Size(83, 28);
            this.lciLblAdditionTotal.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciLblAdditionTotal.Text = "Tổng tiền:";
            this.lciLblAdditionTotal.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblAdditionTotal.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblAdditionTotal.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblAdditionTotal.TextSize = new System.Drawing.Size(53, 20);
            this.lciLblAdditionTotal.TextToControlDistance = 5;
            //
            // emptySpaceItem2
            //
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.Location = new System.Drawing.Point(140, 232);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(210, 28);
            this.emptySpaceItem2.MaxSize = new System.Drawing.Size(0, 28);
            this.emptySpaceItem2.MinSize = new System.Drawing.Size(5, 28);
            this.emptySpaceItem2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            //
            // lciBtnAddService
            //
            this.lciBtnAddService.Control = this.btnAddService;
            this.lciBtnAddService.Location = new System.Drawing.Point(885, 670);
            this.lciBtnAddService.Name = "lciBtnAddService";
            this.lciBtnAddService.Size = new System.Drawing.Size(83, 30);
            this.lciBtnAddService.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnAddService.MaxSize = new System.Drawing.Size(83, 30);
            this.lciBtnAddService.MinSize = new System.Drawing.Size(83, 30);
            this.lciBtnAddService.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            this.lciBtnAddService.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnAddService.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnAddService.TextVisible = false;
            //
            // lciTabAdditionType
            //
            this.lciTabAdditionType.Control = this.tabAdditionType;
            this.lciTabAdditionType.Location = new System.Drawing.Point(1006, 276);
            this.lciTabAdditionType.Name = "lciTabAdditionType";
            this.lciTabAdditionType.Size = new System.Drawing.Size(360, 26);
            this.lciTabAdditionType.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 0);
            this.lciTabAdditionType.MaxSize = new System.Drawing.Size(0, 26);
            this.lciTabAdditionType.MinSize = new System.Drawing.Size(50, 26);
            this.lciTabAdditionType.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciTabAdditionType.TextSize = new System.Drawing.Size(0, 0);
            this.lciTabAdditionType.TextVisible = false;
            //
            // lciEmrDocumentReq
            //
            this.lciEmrDocumentReq.Control = this.ucViewEmrDocumentReq;
            this.lciEmrDocumentReq.Location = new System.Drawing.Point(0, 0);
            this.lciEmrDocumentReq.Name = "lciEmrDocumentReq";
            this.lciEmrDocumentReq.Size = new System.Drawing.Size(350, 260);
            this.lciEmrDocumentReq.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.lciEmrDocumentReq.TextSize = new System.Drawing.Size(0, 0);
            this.lciEmrDocumentReq.TextVisible = false;
            //
            // lciEmrDocumentResult
            //
            this.lciEmrDocumentResult.Control = this.ucViewEmrDocumentResult;
            this.lciEmrDocumentResult.Location = new System.Drawing.Point(0, 0);
            this.lciEmrDocumentResult.Name = "lciEmrDocumentResult";
            this.lciEmrDocumentResult.Size = new System.Drawing.Size(350, 260);
            this.lciEmrDocumentResult.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.lciEmrDocumentResult.TextSize = new System.Drawing.Size(0, 0);
            this.lciEmrDocumentResult.TextVisible = false;
            //
            // lcgDocumentReq
            //
            this.lcgDocumentReq.Text = "Phiếu chỉ định";
            this.lcgDocumentReq.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lcgDocumentReq.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciEmrDocumentReq});
            this.lcgDocumentReq.Location = new System.Drawing.Point(0, 0);
            this.lcgDocumentReq.Name = "lcgDocumentReq";
            this.lcgDocumentReq.Size = new System.Drawing.Size(354, 264);
            //
            // lcgDocumentResult
            //
            this.lcgDocumentResult.Text = "Phiếu trả kết quả";
            this.lcgDocumentResult.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lcgDocumentResult.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciEmrDocumentResult});
            this.lcgDocumentResult.Location = new System.Drawing.Point(0, 0);
            this.lcgDocumentResult.Name = "lcgDocumentResult";
            this.lcgDocumentResult.Size = new System.Drawing.Size(354, 264);
            //
            // tabRightBottom
            //
            this.tabRightBottom.Location = new System.Drawing.Point(1006, 302);
            this.tabRightBottom.Name = "tabRightBottom";
            this.tabRightBottom.SelectedTabPage = this.lcgAddition;
            this.tabRightBottom.SelectedTabPageIndex = 0;
            this.tabRightBottom.Size = new System.Drawing.Size(360, 342);
            this.tabRightBottom.ShowTabHeader = DevExpress.Utils.DefaultBoolean.False;
            this.tabRightBottom.TabPages.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcgAddition,
            this.lcgDocumentReq,
            this.lcgDocumentResult});
            this.tabRightBottom.SelectedPageChanged += new DevExpress.XtraLayout.LayoutTabPageChangedEventHandler(this.tabRightBottom_SelectedPageChanged);
            //
            // lcgAddition
            //
            this.lcgAddition.Text = "Chỉ định thêm";
            this.lcgAddition.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lcgAddition.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcgAddition.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciGridControlAddition,
            this.lciGridControlExam,
            this.lciLblAdditionTotal,
            this.emptySpaceItem2});
            this.lcgAddition.Location = new System.Drawing.Point(0, 0);
            this.lcgAddition.Name = "lcgAddition";
            this.lcgAddition.Size = new System.Drawing.Size(354, 264);
            //
            // lciLblServiceReqCount
            //
            this.lciLblServiceReqCount.Control = this.lblServiceReqCount;
            this.lciLblServiceReqCount.Location = new System.Drawing.Point(0, 644);
            this.lciLblServiceReqCount.Name = "lciLblServiceReqCount";
            this.lciLblServiceReqCount.Size = new System.Drawing.Size(234, 26);
            this.lciLblServiceReqCount.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblServiceReqCount.MaxSize = new System.Drawing.Size(234, 26);
            this.lciLblServiceReqCount.MinSize = new System.Drawing.Size(234, 26);
            this.lciLblServiceReqCount.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciLblServiceReqCount.Text = "SLYC đã xử lý / SL tối đa:";
            this.lciLblServiceReqCount.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblServiceReqCount.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblServiceReqCount.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblServiceReqCount.TextSize = new System.Drawing.Size(166, 20);
            this.lciLblServiceReqCount.TextToControlDistance = 5;
            //
            // lciLblSereServCount
            //
            this.lciLblSereServCount.Control = this.lblSereServCount;
            this.lciLblSereServCount.Location = new System.Drawing.Point(234, 644);
            this.lciLblSereServCount.Name = "lciLblSereServCount";
            this.lciLblSereServCount.Size = new System.Drawing.Size(151, 26);
            this.lciLblSereServCount.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciLblSereServCount.MaxSize = new System.Drawing.Size(151, 26);
            this.lciLblSereServCount.MinSize = new System.Drawing.Size(151, 26);
            this.lciLblSereServCount.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciLblSereServCount.Text = "SLDV đã xử lý:";
            this.lciLblSereServCount.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciLblSereServCount.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciLblSereServCount.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciLblSereServCount.TextSize = new System.Drawing.Size(73, 20);
            this.lciLblSereServCount.TextToControlDistance = 5;
            //
            // lciChkPriorityTime
            //
            this.lciChkPriorityTime.Control = this.chkPriorityTime;
            this.lciChkPriorityTime.Location = new System.Drawing.Point(385, 644);
            this.lciChkPriorityTime.Name = "lciChkPriorityTime";
            this.lciChkPriorityTime.Size = new System.Drawing.Size(107, 26);
            this.lciChkPriorityTime.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciChkPriorityTime.MaxSize = new System.Drawing.Size(107, 26);
            this.lciChkPriorityTime.MinSize = new System.Drawing.Size(107, 26);
            this.lciChkPriorityTime.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciChkPriorityTime.TextSize = new System.Drawing.Size(0, 0);
            this.lciChkPriorityTime.TextVisible = false;
            //
            // lciChkScreenSaver
            //
            this.lciChkScreenSaver.Control = this.chkScreenSaver;
            this.lciChkScreenSaver.Location = new System.Drawing.Point(492, 644);
            this.lciChkScreenSaver.Name = "lciChkScreenSaver";
            this.lciChkScreenSaver.Size = new System.Drawing.Size(155, 26);
            this.lciChkScreenSaver.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciChkScreenSaver.MaxSize = new System.Drawing.Size(155, 26);
            this.lciChkScreenSaver.MinSize = new System.Drawing.Size(155, 26);
            this.lciChkScreenSaver.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciChkScreenSaver.TextSize = new System.Drawing.Size(0, 0);
            this.lciChkScreenSaver.TextVisible = false;
            //
            // lciChkAutoReload
            //
            this.lciChkAutoReload.Control = this.chkAutoReload;
            this.lciChkAutoReload.Location = new System.Drawing.Point(647, 644);
            this.lciChkAutoReload.Name = "lciChkAutoReload";
            this.lciChkAutoReload.Size = new System.Drawing.Size(120, 26);
            this.lciChkAutoReload.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciChkAutoReload.MaxSize = new System.Drawing.Size(120, 26);
            this.lciChkAutoReload.MinSize = new System.Drawing.Size(120, 26);
            this.lciChkAutoReload.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciChkAutoReload.TextSize = new System.Drawing.Size(0, 0);
            this.lciChkAutoReload.TextVisible = false;
            //
            // lciTxtCallPatientCPA
            //
            this.lciTxtCallPatientCPA.Control = this.txtCallPatientCPA;
            this.lciTxtCallPatientCPA.Location = new System.Drawing.Point(767, 644);
            this.lciTxtCallPatientCPA.Name = "lciTxtCallPatientCPA";
            this.lciTxtCallPatientCPA.Size = new System.Drawing.Size(286, 26);
            this.lciTxtCallPatientCPA.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciTxtCallPatientCPA.MaxSize = new System.Drawing.Size(0, 26);
            this.lciTxtCallPatientCPA.MinSize = new System.Drawing.Size(81, 26);
            this.lciTxtCallPatientCPA.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciTxtCallPatientCPA.Text = "Đang gọi:";
            this.lciTxtCallPatientCPA.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciTxtCallPatientCPA.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciTxtCallPatientCPA.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciTxtCallPatientCPA.TextSize = new System.Drawing.Size(51, 20);
            this.lciTxtCallPatientCPA.TextToControlDistance = 5;
            //
            // lciTxtSecretaryLoginname
            //
            this.lciTxtSecretaryLoginname.Control = this.txtSecretaryLoginname;
            this.lciTxtSecretaryLoginname.Location = new System.Drawing.Point(1053, 644);
            this.lciTxtSecretaryLoginname.Name = "lciTxtSecretaryLoginname";
            this.lciTxtSecretaryLoginname.Size = new System.Drawing.Size(133, 26);
            this.lciTxtSecretaryLoginname.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciTxtSecretaryLoginname.MaxSize = new System.Drawing.Size(133, 26);
            this.lciTxtSecretaryLoginname.MinSize = new System.Drawing.Size(133, 26);
            this.lciTxtSecretaryLoginname.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciTxtSecretaryLoginname.Text = "Thư ký:";
            this.lciTxtSecretaryLoginname.AppearanceItemCaption.Options.UseTextOptions = true;
            this.lciTxtSecretaryLoginname.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lciTxtSecretaryLoginname.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
            this.lciTxtSecretaryLoginname.TextSize = new System.Drawing.Size(39, 20);
            this.lciTxtSecretaryLoginname.TextToControlDistance = 5;
            //
            // lciCboSecretary
            //
            this.lciCboSecretary.Control = this.cboSecretary;
            this.lciCboSecretary.Location = new System.Drawing.Point(1186, 644);
            this.lciCboSecretary.Name = "lciCboSecretary";
            this.lciCboSecretary.Size = new System.Drawing.Size(180, 26);
            this.lciCboSecretary.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciCboSecretary.MaxSize = new System.Drawing.Size(180, 26);
            this.lciCboSecretary.MinSize = new System.Drawing.Size(180, 26);
            this.lciCboSecretary.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciCboSecretary.TextSize = new System.Drawing.Size(0, 0);
            this.lciCboSecretary.TextVisible = false;
            //
            // lciBtnCallPatient
            //
            this.lciBtnCallPatient.Control = this.btnCallPatient;
            this.lciBtnCallPatient.Location = new System.Drawing.Point(0, 670);
            this.lciBtnCallPatient.Name = "lciBtnCallPatient";
            this.lciBtnCallPatient.Size = new System.Drawing.Size(64, 30);
            this.lciBtnCallPatient.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnCallPatient.MaxSize = new System.Drawing.Size(64, 30);
            this.lciBtnCallPatient.MinSize = new System.Drawing.Size(64, 30);
            this.lciBtnCallPatient.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnCallPatient.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnCallPatient.TextVisible = false;
            //
            // lciBtnRecallPatient
            //
            this.lciBtnRecallPatient.Control = this.btnRecallPatient;
            this.lciBtnRecallPatient.Location = new System.Drawing.Point(64, 670);
            this.lciBtnRecallPatient.Name = "lciBtnRecallPatient";
            this.lciBtnRecallPatient.Size = new System.Drawing.Size(79, 30);
            this.lciBtnRecallPatient.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnRecallPatient.MaxSize = new System.Drawing.Size(79, 30);
            this.lciBtnRecallPatient.MinSize = new System.Drawing.Size(79, 30);
            this.lciBtnRecallPatient.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnRecallPatient.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnRecallPatient.TextVisible = false;
            //
            // lciBtnMissCall
            //
            this.lciBtnMissCall.Control = this.btnMissCall;
            this.lciBtnMissCall.Location = new System.Drawing.Point(143, 670);
            this.lciBtnMissCall.Name = "lciBtnMissCall";
            this.lciBtnMissCall.Size = new System.Drawing.Size(78, 30);
            this.lciBtnMissCall.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnMissCall.MaxSize = new System.Drawing.Size(78, 30);
            this.lciBtnMissCall.MinSize = new System.Drawing.Size(78, 30);
            this.lciBtnMissCall.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnMissCall.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnMissCall.TextVisible = false;
            //
            // lciBtnNotEnter
            //
            this.lciBtnNotEnter.Control = this.btnNotEnter;
            this.lciBtnNotEnter.Location = new System.Drawing.Point(221, 670);
            this.lciBtnNotEnter.Name = "lciBtnNotEnter";
            this.lciBtnNotEnter.Size = new System.Drawing.Size(90, 30);
            this.lciBtnNotEnter.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnNotEnter.MaxSize = new System.Drawing.Size(90, 30);
            this.lciBtnNotEnter.MinSize = new System.Drawing.Size(90, 30);
            this.lciBtnNotEnter.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnNotEnter.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnNotEnter.TextVisible = false;
            //
            // lciTxtGateNumber
            //
            this.lciTxtGateNumber.Control = this.txtGateNumber;
            this.lciTxtGateNumber.Location = new System.Drawing.Point(311, 670);
            this.lciTxtGateNumber.Name = "lciTxtGateNumber";
            this.lciTxtGateNumber.Size = new System.Drawing.Size(46, 30);
            this.lciTxtGateNumber.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciTxtGateNumber.MaxSize = new System.Drawing.Size(46, 30);
            this.lciTxtGateNumber.MinSize = new System.Drawing.Size(46, 30);
            this.lciTxtGateNumber.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciTxtGateNumber.TextSize = new System.Drawing.Size(0, 0);
            this.lciTxtGateNumber.TextVisible = false;
            //
            // lciTxtStepNumber
            //
            this.lciTxtStepNumber.Control = this.txtStepNumber;
            this.lciTxtStepNumber.Location = new System.Drawing.Point(357, 670);
            this.lciTxtStepNumber.Name = "lciTxtStepNumber";
            this.lciTxtStepNumber.Size = new System.Drawing.Size(67, 30);
            this.lciTxtStepNumber.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciTxtStepNumber.MaxSize = new System.Drawing.Size(67, 30);
            this.lciTxtStepNumber.MinSize = new System.Drawing.Size(67, 30);
            this.lciTxtStepNumber.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciTxtStepNumber.TextSize = new System.Drawing.Size(0, 0);
            this.lciTxtStepNumber.TextVisible = false;
            //
            // emptySpaceItem3
            //
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.Location = new System.Drawing.Point(424, 670);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(288, 30);
            this.emptySpaceItem3.MaxSize = new System.Drawing.Size(0, 30);
            this.emptySpaceItem3.MinSize = new System.Drawing.Size(5, 30);
            this.emptySpaceItem3.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            //
            // lciBtnDepositReq
            //
            this.lciBtnDepositReq.Control = this.btnDepositReq;
            this.lciBtnDepositReq.Location = new System.Drawing.Point(712, 670);
            this.lciBtnDepositReq.Name = "lciBtnDepositReq";
            this.lciBtnDepositReq.Size = new System.Drawing.Size(90, 30);
            this.lciBtnDepositReq.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnDepositReq.MaxSize = new System.Drawing.Size(90, 30);
            this.lciBtnDepositReq.MinSize = new System.Drawing.Size(90, 30);
            this.lciBtnDepositReq.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnDepositReq.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnDepositReq.TextVisible = false;
            //
            // lciBtnUnStart
            //
            this.lciBtnUnStart.Control = this.btnUnStart;
            this.lciBtnUnStart.Location = new System.Drawing.Point(802, 670);
            this.lciBtnUnStart.Name = "lciBtnUnStart";
            this.lciBtnUnStart.Size = new System.Drawing.Size(83, 30);
            this.lciBtnUnStart.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnUnStart.MaxSize = new System.Drawing.Size(83, 30);
            this.lciBtnUnStart.MinSize = new System.Drawing.Size(83, 30);
            this.lciBtnUnStart.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnUnStart.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnUnStart.TextVisible = false;
            //
            // lciBtnServiceReqList
            //
            this.lciBtnServiceReqList.Control = this.btnServiceReqList;
            this.lciBtnServiceReqList.Location = new System.Drawing.Point(885, 670);
            this.lciBtnServiceReqList.Name = "lciBtnServiceReqList";
            this.lciBtnServiceReqList.Size = new System.Drawing.Size(107, 30);
            this.lciBtnServiceReqList.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnServiceReqList.MaxSize = new System.Drawing.Size(107, 30);
            this.lciBtnServiceReqList.MinSize = new System.Drawing.Size(107, 30);
            this.lciBtnServiceReqList.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnServiceReqList.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnServiceReqList.TextVisible = false;
            //
            // lciBtnTreatmentHistory
            //
            this.lciBtnTreatmentHistory.Control = this.btnTreatmentHistory;
            this.lciBtnTreatmentHistory.Location = new System.Drawing.Point(992, 670);
            this.lciBtnTreatmentHistory.Name = "lciBtnTreatmentHistory";
            this.lciBtnTreatmentHistory.Size = new System.Drawing.Size(97, 30);
            this.lciBtnTreatmentHistory.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnTreatmentHistory.MaxSize = new System.Drawing.Size(97, 30);
            this.lciBtnTreatmentHistory.MinSize = new System.Drawing.Size(97, 30);
            this.lciBtnTreatmentHistory.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnTreatmentHistory.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnTreatmentHistory.TextVisible = false;
            //
            // lciBtnRoomTran
            //
            this.lciBtnRoomTran.Control = this.btnRoomTran;
            this.lciBtnRoomTran.Location = new System.Drawing.Point(1089, 670);
            this.lciBtnRoomTran.Name = "lciBtnRoomTran";
            this.lciBtnRoomTran.Size = new System.Drawing.Size(94, 30);
            this.lciBtnRoomTran.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnRoomTran.MaxSize = new System.Drawing.Size(94, 30);
            this.lciBtnRoomTran.MinSize = new System.Drawing.Size(94, 30);
            this.lciBtnRoomTran.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnRoomTran.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnRoomTran.TextVisible = false;
            //
            // lciBtnBordereau
            //
            this.lciBtnBordereau.Control = this.btnBordereau;
            this.lciBtnBordereau.Location = new System.Drawing.Point(1183, 670);
            this.lciBtnBordereau.Name = "lciBtnBordereau";
            this.lciBtnBordereau.Size = new System.Drawing.Size(86, 30);
            this.lciBtnBordereau.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnBordereau.MaxSize = new System.Drawing.Size(86, 30);
            this.lciBtnBordereau.MinSize = new System.Drawing.Size(86, 30);
            this.lciBtnBordereau.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnBordereau.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnBordereau.TextVisible = false;
            //
            // lciBtnProcess
            //
            this.lciBtnProcess.Control = this.btnProcess;
            this.lciBtnProcess.Location = new System.Drawing.Point(1269, 670);
            this.lciBtnProcess.Name = "lciBtnProcess";
            this.lciBtnProcess.Size = new System.Drawing.Size(97, 30);
            this.lciBtnProcess.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lciBtnProcess.MaxSize = new System.Drawing.Size(97, 30);
            this.lciBtnProcess.MinSize = new System.Drawing.Size(97, 30);
            this.lciBtnProcess.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lciBtnProcess.TextSize = new System.Drawing.Size(0, 0);
            this.lciBtnProcess.TextVisible = false;
            //
            // UCExecuteRoomV2
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControl1);
            this.Name = "UCExecuteRoomV2";
            this.Size = new System.Drawing.Size(1366, 700);
            this.Load += new System.EventHandler(this.UCExecuteRoomV2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.imageCollectionMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cboSecretary.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSecretaryLoginname.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtStepNumber.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGateNumber.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkScreenSaver.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPriorityTime.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoExam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewExam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlExam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemButtonResend)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageCollectionTree)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelAdditionTree)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemBtnPrint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemBtnBarcode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewSereServ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlSereServ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboService.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboTreatmentType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboKskContract.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboSubclinicalPres.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboInDebt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsResult.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkAutoReload.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboGender.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboServiceType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboMachine.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSearchKey.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPatientKey.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboPatientType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboRoom.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboDepartment.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboStatus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTimeTo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTimeTo.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTimeFrom.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTimeFrom.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboTimeType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboTimeType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciDtTimeFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciDtTimeTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboDepartment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboRoom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboPatientType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTxtPatientKey)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTxtSearchKey)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboServiceType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboMachine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboGender)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnRefresh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnCardAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnCardWait)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnCardDoing)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnCardDone)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnCardNotFinished)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnCardMissCall)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciGridControlSereServ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblPageInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciUcPaging1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnExportExcel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcgPatientInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoPatientName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoPatientCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoDob)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoGender)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoPatientType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoBloodType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoAddress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoInDepartment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoHeinCard)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoIcdMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoIcdSub)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoNote)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoPhone)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoExamEndType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoExamTreatmentEndType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoExamTreatmentResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblInfoTransferInMediOrg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTabAdditionType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEmrDocumentReq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEmrDocumentResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcgDocumentReq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcgDocumentResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcgFilter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabRightBottom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabAdditionType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcgAddition)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciGridControlAddition)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciGridControlExam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblAdditionTotal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnAddService)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblServiceReqCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciLblSereServCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciChkPriorityTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciChkScreenSaver)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboService)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboTreatmentType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboKskContract)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboSubclinicalPres)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboInDebt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciChkIsResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciChkAutoReload)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnDepositReq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTxtCallPatientCPA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTxtSecretaryLoginname)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciCboSecretary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnCallPatient)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnRecallPatient)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnMissCall)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnNotEnter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTxtGateNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTxtStepNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnUnStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnServiceReqList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnTreatmentHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnRoomTran)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnBordereau)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBtnProcess)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.Utils.ImageCollection imageCollectionMenu;
        private System.Windows.Forms.ImageList imageListStatus;
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraEditors.GridLookUpEdit cboTimeType;
        private DevExpress.XtraEditors.DateEdit dtTimeFrom;
        private DevExpress.XtraEditors.DateEdit dtTimeTo;
        private DevExpress.XtraEditors.GridLookUpEdit cboStatus;
        private DevExpress.XtraEditors.GridLookUpEdit cboDepartment;
        private DevExpress.XtraEditors.GridLookUpEdit cboRoom;
        private DevExpress.XtraEditors.GridLookUpEdit cboPatientType;
        private DevExpress.XtraEditors.TextEdit txtPatientKey;
        private DevExpress.XtraEditors.TextEdit txtSearchKey;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.GridLookUpEdit cboMachine;
        private DevExpress.XtraEditors.GridLookUpEdit cboServiceType;
        private DevExpress.XtraEditors.GridLookUpEdit cboGender;
        private DevExpress.XtraEditors.GridLookUpEdit cboService;
        private DevExpress.XtraEditors.GridLookUpEdit cboTreatmentType;
        private DevExpress.XtraEditors.GridLookUpEdit cboKskContract;
        private DevExpress.XtraEditors.GridLookUpEdit cboSubclinicalPres;
        private DevExpress.XtraEditors.GridLookUpEdit cboInDebt;
        private DevExpress.XtraEditors.CheckEdit chkIsResult;
        private DevExpress.XtraEditors.CheckEdit chkAutoReload;
        private DevExpress.XtraEditors.SimpleButton btnDepositReq;
        private DevExpress.XtraEditors.CheckButton btnCardAll;
        private DevExpress.XtraEditors.CheckButton btnCardWait;
        private DevExpress.XtraEditors.CheckButton btnCardDoing;
        private DevExpress.XtraEditors.CheckButton btnCardDone;
        private DevExpress.XtraEditors.CheckButton btnCardNotFinished;
        private DevExpress.XtraEditors.CheckButton btnCardMissCall;
        private DevExpress.XtraGrid.GridControl gridControlSereServ;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewSereServ;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repositoryItemBtnBarcode;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repositoryItemBtnPrint;
        private DevExpress.XtraGrid.Columns.GridColumn colCall;
        private DevExpress.XtraGrid.Columns.GridColumn colSTT;
        private DevExpress.XtraGrid.Columns.GridColumn colStatus;
        private DevExpress.XtraGrid.Columns.GridColumn colPatientName;
        private DevExpress.XtraGrid.Columns.GridColumn colBarcode;
        private DevExpress.XtraGrid.Columns.GridColumn colAccessionNumber;
        private DevExpress.XtraGrid.Columns.GridColumn colPrint;
        private DevExpress.XtraGrid.Columns.GridColumn colServiceCode;
        private DevExpress.XtraGrid.Columns.GridColumn colServiceName;
        private DevExpress.XtraGrid.Columns.GridColumn colBeginTime;
        private DevExpress.XtraGrid.Columns.GridColumn colEndTime;
        private DevExpress.XtraGrid.Columns.GridColumn colPrice;
        private DevExpress.XtraGrid.Columns.GridColumn colInstructionNote;
        private DevExpress.XtraGrid.Columns.GridColumn colDob;
        private DevExpress.XtraGrid.Columns.GridColumn colGender;
        private DevExpress.XtraGrid.Columns.GridColumn colPatientCode;
        private DevExpress.XtraGrid.Columns.GridColumn colTreatmentCode;
        private DevExpress.XtraGrid.Columns.GridColumn colServiceReqCode;
        private DevExpress.XtraGrid.Columns.GridColumn colDepartment;
        private DevExpress.XtraGrid.Columns.GridColumn colRoom;
        private DevExpress.XtraGrid.Columns.GridColumn colIntructionTime;
        private DevExpress.XtraGrid.Columns.GridColumn colPatientType;
        private DevExpress.XtraGrid.Columns.GridColumn colMachine;
        private DevExpress.XtraEditors.LabelControl lblPageInfo;
        private Inventec.UC.Paging.UcPaging ucPaging1;
        private DevExpress.XtraEditors.SimpleButton btnExportExcel;
        private DevExpress.XtraEditors.LabelControl lblInfoPatientName;
        private DevExpress.XtraEditors.LabelControl lblInfoPatientCode;
        private DevExpress.XtraEditors.LabelControl lblInfoGender;
        private DevExpress.XtraEditors.LabelControl lblInfoAge;
        private DevExpress.XtraEditors.LabelControl lblInfoStatus;
        private DevExpress.XtraEditors.LabelControl lblInfoBloodType;
        private DevExpress.XtraEditors.LabelControl lblInfoDob;
        private DevExpress.XtraEditors.LabelControl lblInfoPatientType;
        private DevExpress.XtraEditors.LabelControl lblInfoAddress;
        private DevExpress.XtraEditors.LabelControl lblInfoInDepartment;
        private DevExpress.XtraEditors.LabelControl lblInfoHeinCard;
        private DevExpress.XtraEditors.LabelControl lblInfoIcdMain;
        private DevExpress.XtraEditors.LabelControl lblInfoIcdSub;
        private DevExpress.XtraEditors.LabelControl lblInfoNote;
        private DevExpress.XtraEditors.LabelControl lblInfoPhone;
        private DevExpress.XtraEditors.LabelControl lblInfoExamEndType;
        private DevExpress.XtraEditors.LabelControl lblInfoExamTreatmentEndType;
        private DevExpress.XtraEditors.LabelControl lblInfoExamTreatmentResult;
        private DevExpress.XtraEditors.LabelControl lblInfoTransferInMediOrg;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoPhone;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoExamEndType;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoExamTreatmentEndType;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoExamTreatmentResult;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoTransferInMediOrg;
        private DevExpress.XtraLayout.LayoutControlItem lciTabAdditionType;
        private DevExpress.XtraLayout.LayoutControlItem lciEmrDocumentReq;
        private DevExpress.XtraLayout.LayoutControlItem lciEmrDocumentResult;
        private DevExpress.XtraLayout.LayoutControlGroup lcgDocumentReq;
        private DevExpress.XtraLayout.LayoutControlGroup lcgDocumentResult;
        private DevExpress.XtraLayout.LayoutControlGroup lcgFilter;
        private DevExpress.XtraLayout.TabbedControlGroup tabRightBottom;
        private DevExpress.XtraTab.XtraTabControl tabAdditionType;
        private HIS.UC.ViewEmrDocument.UcEmrDocument.UcViewEmrDocument ucViewEmrDocumentReq;
        private HIS.UC.ViewEmrDocument.UcEmrDocument.UcViewEmrDocument ucViewEmrDocumentResult;
        private DevExpress.XtraEditors.LabelControl lblAdditionTotal;
        private DevExpress.XtraEditors.SimpleButton btnAddService;
        private DevExpress.XtraEditors.LabelControl lblServiceReqCount;
        private DevExpress.XtraEditors.LabelControl lblSereServCount;
        private DevExpress.XtraEditors.CheckEdit chkPriorityTime;
        private DevExpress.XtraEditors.CheckEdit chkScreenSaver;
        private DevExpress.XtraEditors.SimpleButton btnCallPatient;
        private DevExpress.XtraEditors.SimpleButton btnRecallPatient;
        private DevExpress.XtraEditors.SimpleButton btnMissCall;
        private DevExpress.XtraEditors.SimpleButton btnNotEnter;
        private DevExpress.XtraEditors.TextEdit txtGateNumber;
        private DevExpress.XtraEditors.TextEdit txtStepNumber;
        private DevExpress.XtraEditors.LabelControl txtCallPatientCPA;
        private DevExpress.XtraEditors.TextEdit txtSecretaryLoginname;
        private DevExpress.XtraEditors.GridLookUpEdit cboSecretary;
        private DevExpress.XtraEditors.SimpleButton btnUnStart;
        private DevExpress.XtraEditors.SimpleButton btnServiceReqList;
        private DevExpress.XtraEditors.SimpleButton btnTreatmentHistory;
        private DevExpress.XtraEditors.SimpleButton btnRoomTran;
        private DevExpress.XtraEditors.SimpleButton btnBordereau;
        private DevExpress.XtraEditors.SimpleButton btnProcess;
        private DevExpress.XtraLayout.LayoutControlItem lciCboTimeType;
        private DevExpress.XtraLayout.LayoutControlItem lciDtTimeFrom;
        private DevExpress.XtraLayout.LayoutControlItem lciDtTimeTo;
        private DevExpress.XtraLayout.LayoutControlItem lciCboStatus;
        private DevExpress.XtraLayout.LayoutControlItem lciCboDepartment;
        private DevExpress.XtraLayout.LayoutControlItem lciCboRoom;
        private DevExpress.XtraLayout.LayoutControlItem lciCboPatientType;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnSearch;
        private DevExpress.XtraLayout.LayoutControlItem lciTxtPatientKey;
        private DevExpress.XtraLayout.LayoutControlItem lciTxtSearchKey;
        private DevExpress.XtraLayout.LayoutControlItem lciCboServiceType;
        private DevExpress.XtraLayout.LayoutControlItem lciCboMachine;
        private DevExpress.XtraLayout.LayoutControlItem lciCboGender;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnRefresh;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnCardAll;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnCardWait;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnCardDoing;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnCardDone;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnCardNotFinished;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnCardMissCall;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.LayoutControlItem lciGridControlSereServ;
        private DevExpress.XtraLayout.LayoutControlItem lciLblPageInfo;
        private DevExpress.XtraLayout.LayoutControlItem lciUcPaging1;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnExportExcel;
        private DevExpress.XtraLayout.SplitterItem splitterMain;
        private DevExpress.XtraLayout.LayoutControlGroup lcgPatientInfo;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoPatientName;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoPatientCode;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoDob;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoGender;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoAge;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoPatientType;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoBloodType;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoStatus;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoAddress;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoInDepartment;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoHeinCard;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoIcdMain;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoIcdSub;
        private DevExpress.XtraLayout.LayoutControlItem lciLblInfoNote;
        private DevExpress.XtraLayout.SplitterItem splitterInfo;
        private DevExpress.XtraLayout.LayoutControlGroup lcgAddition;
        private DevExpress.XtraLayout.LayoutControlItem lciGridControlAddition;
        private DevExpress.XtraLayout.LayoutControlItem lciGridControlExam;
        private DevExpress.XtraEditors.PanelControl panelAdditionTree;
        private DevExpress.Utils.ImageCollection imageCollectionTree;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repositoryItemButtonResend;
        private DevExpress.XtraGrid.GridControl gridControlExam;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewExam;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit repositoryItemMemoExam;
        private DevExpress.XtraGrid.Columns.GridColumn colExamLabel;
        private DevExpress.XtraGrid.Columns.GridColumn colExamValue;
        private DevExpress.XtraLayout.LayoutControlItem lciLblAdditionTotal;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnAddService;
        private DevExpress.XtraLayout.LayoutControlItem lciLblServiceReqCount;
        private DevExpress.XtraLayout.LayoutControlItem lciLblSereServCount;
        private DevExpress.XtraLayout.LayoutControlItem lciChkPriorityTime;
        private DevExpress.XtraLayout.LayoutControlItem lciChkScreenSaver;
        private DevExpress.XtraLayout.LayoutControlItem lciCboService;
        private DevExpress.XtraLayout.LayoutControlItem lciCboTreatmentType;
        private DevExpress.XtraLayout.LayoutControlItem lciCboKskContract;
        private DevExpress.XtraLayout.LayoutControlItem lciCboSubclinicalPres;
        private DevExpress.XtraLayout.LayoutControlItem lciCboInDebt;
        private DevExpress.XtraLayout.LayoutControlItem lciChkIsResult;
        private DevExpress.XtraLayout.LayoutControlItem lciChkAutoReload;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnDepositReq;
        private DevExpress.XtraLayout.LayoutControlItem lciTxtCallPatientCPA;
        private DevExpress.XtraLayout.LayoutControlItem lciTxtSecretaryLoginname;
        private DevExpress.XtraLayout.LayoutControlItem lciCboSecretary;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnCallPatient;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnRecallPatient;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnMissCall;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnNotEnter;
        private DevExpress.XtraLayout.LayoutControlItem lciTxtGateNumber;
        private DevExpress.XtraLayout.LayoutControlItem lciTxtStepNumber;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceInfo;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnUnStart;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnServiceReqList;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnTreatmentHistory;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnRoomTran;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnBordereau;
        private DevExpress.XtraLayout.LayoutControlItem lciBtnProcess;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
    }
}
