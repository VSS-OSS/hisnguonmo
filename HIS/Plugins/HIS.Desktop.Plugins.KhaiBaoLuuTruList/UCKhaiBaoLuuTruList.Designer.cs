namespace HIS.Desktop.Plugins.KhaiBaoLuuTruList
{
    partial class UCKhaiBaoLuuTruList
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

        private void InitializeComponent()
        {
            this.pnlTop = new DevExpress.XtraEditors.PanelControl();
            this.lblInfo = new DevExpress.XtraEditors.LabelControl();
            this.btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.btnSend = new DevExpress.XtraEditors.SimpleButton();
            this.gridControl = new DevExpress.XtraGrid.GridControl();
            this.gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colIsCheck = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repCheck = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colTreatmentCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPatientCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPatientName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDob = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGender = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBedRoom = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colArrival = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKbttTime = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKbttUser = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKbttDesc = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repMemo = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            this.colTreatmentLink = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repLink = new DevExpress.XtraEditors.Repository.RepositoryItemHyperLinkEdit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).BeginInit();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheck)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repMemo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repLink)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlTop.Controls.Add(this.lblInfo);
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Controls.Add(this.btnSend);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1100, 38);
            this.pnlTop.TabIndex = 0;
            //
            // btnSend
            //
            this.btnSend.Location = new System.Drawing.Point(6, 6);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(130, 26);
            this.btnSend.TabIndex = 0;
            this.btnSend.Text = "Gửi khai báo (Ctrl S)";
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(142, 6);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 26);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Tải lại (F5)";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // lblInfo
            //
            this.lblInfo.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblInfo.Location = new System.Drawing.Point(254, 12);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(600, 13);
            this.lblInfo.TabIndex = 2;
            this.lblInfo.Text = "Bệnh nhân nội trú đang nằm buồng của khoa, vào điều trị hôm nay hoặc hôm qua (Bộ Công an chỉ nhận ngày đến là hôm nay hoặc hôm qua).";
            //
            // gridControl
            //
            this.gridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl.Location = new System.Drawing.Point(0, 38);
            this.gridControl.MainView = this.gridView;
            this.gridControl.Name = "gridControl";
            this.gridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repCheck,
            this.repMemo,
            this.repLink});
            this.gridControl.Size = new System.Drawing.Size(1100, 562);
            this.gridControl.TabIndex = 1;
            this.gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView});
            //
            // gridView
            //
            this.gridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colIsCheck,
            this.colTreatmentLink,
            this.colTreatmentCode,
            this.colPatientCode,
            this.colPatientName,
            this.colDob,
            this.colGender,
            this.colBedRoom,
            this.colArrival,
            this.colStatus,
            this.colKbttDesc,
            this.colKbttTime,
            this.colKbttUser});
            this.gridView.GridControl = this.gridControl;
            this.gridView.Name = "gridView";
            this.gridView.OptionsView.ColumnAutoWidth = false;
            this.gridView.OptionsView.RowAutoHeight = true;
            this.gridView.OptionsView.ShowGroupPanel = false;
            this.gridView.OptionsView.ShowIndicator = true;
            this.gridView.RowCellStyle += new DevExpress.XtraGrid.Views.Grid.RowCellStyleEventHandler(this.gridView_RowCellStyle);
            this.gridView.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this.gridView_RowCellClick);
            //
            // colIsCheck
            //
            this.colIsCheck.Caption = " ";
            this.colIsCheck.ColumnEdit = this.repCheck;
            this.colIsCheck.FieldName = "IsCheck";
            this.colIsCheck.Name = "colIsCheck";
            this.colIsCheck.OptionsColumn.AllowEdit = false;
            this.colIsCheck.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colIsCheck.ToolTip = "Chọn hồ sơ chưa gửi hoặc gửi lỗi để gửi khai báo";
            this.colIsCheck.Visible = true;
            this.colIsCheck.VisibleIndex = 0;
            this.colIsCheck.Width = 30;
            //
            // repCheck
            //
            this.repCheck.AutoHeight = false;
            this.repCheck.Name = "repCheck";
            //
            // colTreatmentLink
            //
            this.colTreatmentLink.Caption = "Hồ sơ điều trị";
            this.colTreatmentLink.ColumnEdit = this.repLink;
            this.colTreatmentLink.FieldName = "TreatmentLink";
            this.colTreatmentLink.Name = "colTreatmentLink";
            this.colTreatmentLink.OptionsColumn.AllowEdit = false;
            this.colTreatmentLink.ToolTip = "Mở màn sửa thông tin bệnh nhân của hồ sơ để bổ sung thông tin còn thiếu";
            this.colTreatmentLink.Visible = true;
            this.colTreatmentLink.VisibleIndex = 1;
            this.colTreatmentLink.Width = 90;
            //
            // repLink
            //
            this.repLink.AutoHeight = false;
            this.repLink.Name = "repLink";
            this.repLink.SingleClick = true;
            this.repLink.OpenLink += new DevExpress.XtraEditors.Controls.OpenLinkEventHandler(this.repLink_OpenLink);
            //
            // colTreatmentCode
            //
            this.colTreatmentCode.Caption = "Mã điều trị";
            this.colTreatmentCode.FieldName = "TreatmentCode";
            this.colTreatmentCode.Name = "colTreatmentCode";
            this.colTreatmentCode.OptionsColumn.AllowEdit = false;
            this.colTreatmentCode.Visible = true;
            this.colTreatmentCode.VisibleIndex = 2;
            this.colTreatmentCode.Width = 100;
            //
            // colPatientCode
            //
            this.colPatientCode.Caption = "Mã bệnh nhân";
            this.colPatientCode.FieldName = "PatientCode";
            this.colPatientCode.Name = "colPatientCode";
            this.colPatientCode.OptionsColumn.AllowEdit = false;
            this.colPatientCode.Visible = true;
            this.colPatientCode.VisibleIndex = 3;
            this.colPatientCode.Width = 95;
            //
            // colPatientName
            //
            this.colPatientName.Caption = "Họ tên";
            this.colPatientName.FieldName = "PatientName";
            this.colPatientName.Name = "colPatientName";
            this.colPatientName.OptionsColumn.AllowEdit = false;
            this.colPatientName.Visible = true;
            this.colPatientName.VisibleIndex = 4;
            this.colPatientName.Width = 160;
            //
            // colDob
            //
            this.colDob.Caption = "Ngày sinh";
            this.colDob.FieldName = "DobStr";
            this.colDob.Name = "colDob";
            this.colDob.OptionsColumn.AllowEdit = false;
            this.colDob.Visible = true;
            this.colDob.VisibleIndex = 5;
            this.colDob.Width = 75;
            //
            // colGender
            //
            this.colGender.Caption = "Giới tính";
            this.colGender.FieldName = "GenderName";
            this.colGender.Name = "colGender";
            this.colGender.OptionsColumn.AllowEdit = false;
            this.colGender.Visible = true;
            this.colGender.VisibleIndex = 6;
            this.colGender.Width = 55;
            //
            // colBedRoom
            //
            this.colBedRoom.Caption = "Buồng";
            this.colBedRoom.FieldName = "BedRoomName";
            this.colBedRoom.Name = "colBedRoom";
            this.colBedRoom.OptionsColumn.AllowEdit = false;
            this.colBedRoom.Visible = true;
            this.colBedRoom.VisibleIndex = 7;
            this.colBedRoom.Width = 110;
            //
            // colArrival
            //
            this.colArrival.Caption = "Vào điều trị";
            this.colArrival.FieldName = "ArrivalTimeStr";
            this.colArrival.Name = "colArrival";
            this.colArrival.OptionsColumn.AllowEdit = false;
            this.colArrival.Visible = true;
            this.colArrival.VisibleIndex = 8;
            this.colArrival.Width = 110;
            //
            // colStatus
            //
            this.colStatus.Caption = "Trạng thái";
            this.colStatus.FieldName = "StatusText";
            this.colStatus.Name = "colStatus";
            this.colStatus.OptionsColumn.AllowEdit = false;
            this.colStatus.Visible = true;
            this.colStatus.VisibleIndex = 9;
            this.colStatus.Width = 85;
            //
            // colKbttDesc
            //
            this.colKbttDesc.Caption = "Lỗi";
            this.colKbttDesc.ColumnEdit = this.repMemo;
            this.colKbttDesc.FieldName = "KbttDesc";
            this.colKbttDesc.Name = "colKbttDesc";
            this.colKbttDesc.OptionsColumn.AllowEdit = false;
            this.colKbttDesc.Visible = true;
            this.colKbttDesc.VisibleIndex = 10;
            this.colKbttDesc.Width = 340;
            //
            // repMemo
            //
            this.repMemo.Name = "repMemo";
            //
            // colKbttTime
            //
            this.colKbttTime.Caption = "Thời gian gửi";
            this.colKbttTime.FieldName = "KbttTimeStr";
            this.colKbttTime.Name = "colKbttTime";
            this.colKbttTime.OptionsColumn.AllowEdit = false;
            this.colKbttTime.Visible = true;
            this.colKbttTime.VisibleIndex = 11;
            this.colKbttTime.Width = 110;
            //
            // colKbttUser
            //
            this.colKbttUser.Caption = "Người gửi";
            this.colKbttUser.FieldName = "KbttUsername";
            this.colKbttUser.Name = "colKbttUser";
            this.colKbttUser.OptionsColumn.AllowEdit = false;
            this.colKbttUser.Visible = true;
            this.colKbttUser.VisibleIndex = 12;
            this.colKbttUser.Width = 120;
            //
            // UCKhaiBaoLuuTruList
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridControl);
            this.Controls.Add(this.pnlTop);
            this.Name = "UCKhaiBaoLuuTruList";
            this.Size = new System.Drawing.Size(1100, 600);
            this.Load += new System.EventHandler(this.UCKhaiBaoLuuTruList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheck)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repMemo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repLink)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlTop;
        private DevExpress.XtraEditors.LabelControl lblInfo;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.SimpleButton btnSend;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraGrid.Columns.GridColumn colIsCheck;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repCheck;
        private DevExpress.XtraGrid.Columns.GridColumn colTreatmentLink;
        private DevExpress.XtraEditors.Repository.RepositoryItemHyperLinkEdit repLink;
        private DevExpress.XtraGrid.Columns.GridColumn colTreatmentCode;
        private DevExpress.XtraGrid.Columns.GridColumn colPatientCode;
        private DevExpress.XtraGrid.Columns.GridColumn colPatientName;
        private DevExpress.XtraGrid.Columns.GridColumn colDob;
        private DevExpress.XtraGrid.Columns.GridColumn colGender;
        private DevExpress.XtraGrid.Columns.GridColumn colBedRoom;
        private DevExpress.XtraGrid.Columns.GridColumn colArrival;
        private DevExpress.XtraGrid.Columns.GridColumn colStatus;
        private DevExpress.XtraGrid.Columns.GridColumn colKbttDesc;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit repMemo;
        private DevExpress.XtraGrid.Columns.GridColumn colKbttTime;
        private DevExpress.XtraGrid.Columns.GridColumn colKbttUser;
    }
}
