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
            this.txtTreatmentCode = new DevExpress.XtraEditors.TextEdit();
            this.lblInfo = new DevExpress.XtraEditors.LabelControl();
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.btnReset = new DevExpress.XtraEditors.SimpleButton();
            this.gridControl = new DevExpress.XtraGrid.GridControl();
            this.gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colStt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsCheck = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repCheck = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colPatientUpdate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repEye = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            this.colTreatmentCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPatientCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPatientName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDob = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGender = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBedRoom = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colArrival = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKbttDesc = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKbttTime = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKbttUser = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlBottom = new DevExpress.XtraEditors.PanelControl();
            this.btnSend = new DevExpress.XtraEditors.SimpleButton();
            this.lblCount = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).BeginInit();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtTreatmentCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheck)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repEye)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlBottom)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlTop.Controls.Add(this.lblInfo);
            this.pnlTop.Controls.Add(this.btnReset);
            this.pnlTop.Controls.Add(this.btnSearch);
            this.pnlTop.Controls.Add(this.txtTreatmentCode);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1100, 30);
            this.pnlTop.TabIndex = 0;
            //
            // txtTreatmentCode
            //
            this.txtTreatmentCode.Location = new System.Drawing.Point(3, 5);
            this.txtTreatmentCode.Name = "txtTreatmentCode";
            this.txtTreatmentCode.Properties.NullValuePrompt = "Mã điều trị";
            this.txtTreatmentCode.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtTreatmentCode.Properties.ShowNullValuePromptWhenFocused = true;
            this.txtTreatmentCode.Size = new System.Drawing.Size(180, 20);
            this.txtTreatmentCode.TabIndex = 0;
            this.txtTreatmentCode.ToolTip = "Nhập mã điều trị rồi Enter để tìm; để trống để hiện tất cả";
            this.txtTreatmentCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTreatmentCode_KeyDown);
            //
            // btnSearch
            //
            this.btnSearch.Location = new System.Drawing.Point(189, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 22);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Tìm kiếm (Ctrl F)";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // btnReset
            //
            this.btnReset.Location = new System.Drawing.Point(305, 4);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(110, 22);
            this.btnReset.TabIndex = 2;
            this.btnReset.Text = "Làm lại (Ctrl R)";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            //
            // lblInfo
            //
            this.lblInfo.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblInfo.Location = new System.Drawing.Point(427, 8);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(600, 13);
            this.lblInfo.TabIndex = 3;
            this.lblInfo.Text = "Bệnh nhân nội trú đang nằm buồng của khoa, vào điều trị hôm nay hoặc hôm qua (Bộ Công an chỉ nhận ngày đến là hôm nay hoặc hôm qua).";
            //
            // gridControl
            //
            this.gridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl.Location = new System.Drawing.Point(0, 30);
            this.gridControl.MainView = this.gridView;
            this.gridControl.Name = "gridControl";
            this.gridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repCheck,
            this.repEye});
            this.gridControl.Size = new System.Drawing.Size(1100, 538);
            this.gridControl.TabIndex = 0;
            this.gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView});
            //
            // gridView
            //
            this.gridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colStt,
            this.colIsCheck,
            this.colPatientUpdate,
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
            this.gridView.OptionsView.ColumnAutoWidth = true;
            this.gridView.OptionsView.ShowGroupPanel = false;
            this.gridView.OptionsView.ShowIndicator = false;
            this.gridView.CustomUnboundColumnData += new DevExpress.XtraGrid.Views.Base.CustomColumnDataEventHandler(this.gridView_CustomUnboundColumnData);
            this.gridView.RowCellStyle += new DevExpress.XtraGrid.Views.Grid.RowCellStyleEventHandler(this.gridView_RowCellStyle);
            this.gridView.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this.gridView_RowCellClick);
            //
            // colStt
            //
            this.colStt.AppearanceCell.Options.UseTextOptions = true;
            this.colStt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colStt.Caption = "STT";
            this.colStt.FieldName = "Stt";
            this.colStt.Name = "colStt";
            this.colStt.OptionsColumn.AllowEdit = false;
            this.colStt.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colStt.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
            this.colStt.Visible = true;
            this.colStt.VisibleIndex = 0;
            this.colStt.Width = 35;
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
            this.colIsCheck.VisibleIndex = 1;
            this.colIsCheck.Width = 25;
            //
            // repCheck
            //
            this.repCheck.AutoHeight = false;
            this.repCheck.Name = "repCheck";
            //
            // colPatientUpdate
            //
            this.colPatientUpdate.Caption = " ";
            this.colPatientUpdate.ColumnEdit = this.repEye;
            this.colPatientUpdate.FieldName = "PatientUpdate";
            this.colPatientUpdate.Name = "colPatientUpdate";
            this.colPatientUpdate.OptionsColumn.AllowEdit = false;
            this.colPatientUpdate.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colPatientUpdate.OptionsFilter.AllowFilter = false;
            this.colPatientUpdate.ToolTip = "Sửa thông tin bệnh nhân";
            this.colPatientUpdate.UnboundType = DevExpress.Data.UnboundColumnType.Object;
            this.colPatientUpdate.Visible = true;
            this.colPatientUpdate.VisibleIndex = 2;
            this.colPatientUpdate.Width = 25;
            //
            // repEye
            //
            this.repEye.AutoHeight = false;
            this.repEye.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/show_16x16.png"), new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), null, "Sửa thông tin bệnh nhân", null, null, true)});
            this.repEye.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.repEye.Name = "repEye";
            this.repEye.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            //
            // colTreatmentCode
            //
            this.colTreatmentCode.Caption = "Mã điều trị";
            this.colTreatmentCode.FieldName = "TreatmentCode";
            this.colTreatmentCode.Name = "colTreatmentCode";
            this.colTreatmentCode.OptionsColumn.AllowEdit = false;
            this.colTreatmentCode.Visible = true;
            this.colTreatmentCode.VisibleIndex = 3;
            this.colTreatmentCode.Width = 100;
            //
            // colPatientCode
            //
            this.colPatientCode.Caption = "Mã bệnh nhân";
            this.colPatientCode.FieldName = "PatientCode";
            this.colPatientCode.Name = "colPatientCode";
            this.colPatientCode.OptionsColumn.AllowEdit = false;
            this.colPatientCode.Visible = true;
            this.colPatientCode.VisibleIndex = 4;
            this.colPatientCode.Width = 90;
            //
            // colPatientName
            //
            this.colPatientName.Caption = "Tên bệnh nhân";
            this.colPatientName.FieldName = "PatientName";
            this.colPatientName.Name = "colPatientName";
            this.colPatientName.OptionsColumn.AllowEdit = false;
            this.colPatientName.Visible = true;
            this.colPatientName.VisibleIndex = 5;
            this.colPatientName.Width = 180;
            //
            // colDob
            //
            this.colDob.Caption = "Ngày sinh";
            this.colDob.FieldName = "DobStr";
            this.colDob.Name = "colDob";
            this.colDob.OptionsColumn.AllowEdit = false;
            this.colDob.Visible = true;
            this.colDob.VisibleIndex = 6;
            this.colDob.Width = 75;
            //
            // colGender
            //
            this.colGender.Caption = "Giới tính";
            this.colGender.FieldName = "GenderName";
            this.colGender.Name = "colGender";
            this.colGender.OptionsColumn.AllowEdit = false;
            this.colGender.Visible = true;
            this.colGender.VisibleIndex = 7;
            this.colGender.Width = 55;
            //
            // colBedRoom
            //
            this.colBedRoom.Caption = "Buồng";
            this.colBedRoom.FieldName = "BedRoomName";
            this.colBedRoom.Name = "colBedRoom";
            this.colBedRoom.OptionsColumn.AllowEdit = false;
            this.colBedRoom.Visible = true;
            this.colBedRoom.VisibleIndex = 8;
            this.colBedRoom.Width = 110;
            //
            // colArrival
            //
            this.colArrival.Caption = "Vào điều trị";
            this.colArrival.FieldName = "ArrivalTimeStr";
            this.colArrival.Name = "colArrival";
            this.colArrival.OptionsColumn.AllowEdit = false;
            this.colArrival.Visible = true;
            this.colArrival.VisibleIndex = 9;
            this.colArrival.Width = 115;
            //
            // colStatus
            //
            this.colStatus.Caption = "Trạng thái";
            this.colStatus.FieldName = "StatusText";
            this.colStatus.Name = "colStatus";
            this.colStatus.OptionsColumn.AllowEdit = false;
            this.colStatus.Visible = true;
            this.colStatus.VisibleIndex = 10;
            this.colStatus.Width = 80;
            //
            // colKbttDesc
            //
            this.colKbttDesc.Caption = "Lỗi";
            this.colKbttDesc.FieldName = "KbttDesc";
            this.colKbttDesc.Name = "colKbttDesc";
            this.colKbttDesc.OptionsColumn.AllowEdit = false;
            this.colKbttDesc.Visible = true;
            this.colKbttDesc.VisibleIndex = 11;
            this.colKbttDesc.Width = 300;
            //
            // colKbttTime
            //
            this.colKbttTime.Caption = "Thời gian gửi";
            this.colKbttTime.FieldName = "KbttTimeStr";
            this.colKbttTime.Name = "colKbttTime";
            this.colKbttTime.OptionsColumn.AllowEdit = false;
            this.colKbttTime.Visible = true;
            this.colKbttTime.VisibleIndex = 12;
            this.colKbttTime.Width = 115;
            //
            // colKbttUser
            //
            this.colKbttUser.Caption = "Người gửi";
            this.colKbttUser.FieldName = "KbttUsername";
            this.colKbttUser.Name = "colKbttUser";
            this.colKbttUser.OptionsColumn.AllowEdit = false;
            this.colKbttUser.Visible = true;
            this.colKbttUser.VisibleIndex = 13;
            this.colKbttUser.Width = 130;
            //
            // pnlBottom
            //
            this.pnlBottom.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlBottom.Controls.Add(this.lblCount);
            this.pnlBottom.Controls.Add(this.btnSend);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 568);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1100, 32);
            this.pnlBottom.TabIndex = 1;
            //
            // btnSend
            //
            this.btnSend.Location = new System.Drawing.Point(3, 4);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(150, 24);
            this.btnSend.TabIndex = 0;
            this.btnSend.Text = "Gửi khai báo (Ctrl S)";
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.Appearance.Options.UseTextOptions = true;
            this.lblCount.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblCount.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblCount.Location = new System.Drawing.Point(895, 9);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(200, 13);
            this.lblCount.TabIndex = 1;
            //
            // UCKhaiBaoLuuTruList
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridControl);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.Name = "UCKhaiBaoLuuTruList";
            this.Size = new System.Drawing.Size(1100, 600);
            this.Load += new System.EventHandler(this.UCKhaiBaoLuuTruList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtTreatmentCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repCheck)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repEye)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlBottom)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlTop;
        private DevExpress.XtraEditors.TextEdit txtTreatmentCode;
        private DevExpress.XtraEditors.LabelControl lblInfo;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraEditors.SimpleButton btnReset;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraGrid.Columns.GridColumn colStt;
        private DevExpress.XtraGrid.Columns.GridColumn colIsCheck;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repCheck;
        private DevExpress.XtraGrid.Columns.GridColumn colPatientUpdate;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repEye;
        private DevExpress.XtraGrid.Columns.GridColumn colTreatmentCode;
        private DevExpress.XtraGrid.Columns.GridColumn colPatientCode;
        private DevExpress.XtraGrid.Columns.GridColumn colPatientName;
        private DevExpress.XtraGrid.Columns.GridColumn colDob;
        private DevExpress.XtraGrid.Columns.GridColumn colGender;
        private DevExpress.XtraGrid.Columns.GridColumn colBedRoom;
        private DevExpress.XtraGrid.Columns.GridColumn colArrival;
        private DevExpress.XtraGrid.Columns.GridColumn colStatus;
        private DevExpress.XtraGrid.Columns.GridColumn colKbttDesc;
        private DevExpress.XtraGrid.Columns.GridColumn colKbttTime;
        private DevExpress.XtraGrid.Columns.GridColumn colKbttUser;
        private DevExpress.XtraEditors.PanelControl pnlBottom;
        private DevExpress.XtraEditors.SimpleButton btnSend;
        private DevExpress.XtraEditors.LabelControl lblCount;
    }
}
