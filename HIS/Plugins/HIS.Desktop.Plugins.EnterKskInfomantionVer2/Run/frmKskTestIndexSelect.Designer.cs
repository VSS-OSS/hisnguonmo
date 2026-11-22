namespace HIS.Desktop.Plugins.EnterKskInfomantionVer2.Run
{
    partial class frmKskTestIndexSelect
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTop = new DevExpress.XtraEditors.PanelControl();
            this.lblService = new DevExpress.XtraEditors.LabelControl();
            this.cboService = new DevExpress.XtraEditors.LookUpEdit();
            this.grdTestIndex = new DevExpress.XtraGrid.GridControl();
            this.gvTestIndex = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colChecked = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repoChecked = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlBottom = new DevExpress.XtraEditors.PanelControl();
            this.chkAll = new DevExpress.XtraEditors.CheckEdit();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnCancel = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).BeginInit();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboService.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdTestIndex)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvTestIndex)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repoChecked)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlBottom)).BeginInit();
            this.pnlBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkAll.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlTop.Controls.Add(this.lblService);
            this.pnlTop.Controls.Add(this.cboService);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(524, 40);
            this.pnlTop.TabIndex = 0;
            //
            // lblService
            //
            this.lblService.Location = new System.Drawing.Point(12, 13);
            this.lblService.Name = "lblService";
            this.lblService.Size = new System.Drawing.Size(40, 13);
            this.lblService.TabIndex = 0;
            this.lblService.Text = "Dịch vụ:";
            //
            // cboService
            //
            this.cboService.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboService.Location = new System.Drawing.Point(62, 10);
            this.cboService.Name = "cboService";
            this.cboService.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboService.Properties.NullText = "";
            this.cboService.Size = new System.Drawing.Size(450, 20);
            this.cboService.TabIndex = 1;
            this.cboService.EditValueChanged += new System.EventHandler(this.cboService_EditValueChanged);
            //
            // grdTestIndex
            //
            this.grdTestIndex.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdTestIndex.Location = new System.Drawing.Point(0, 40);
            this.grdTestIndex.MainView = this.gvTestIndex;
            this.grdTestIndex.Name = "grdTestIndex";
            this.grdTestIndex.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repoChecked});
            this.grdTestIndex.Size = new System.Drawing.Size(524, 379);
            this.grdTestIndex.TabIndex = 1;
            this.grdTestIndex.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvTestIndex});
            //
            // gvTestIndex
            //
            this.gvTestIndex.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colChecked,
            this.colCode,
            this.colName});
            this.gvTestIndex.GridControl = this.grdTestIndex;
            this.gvTestIndex.Name = "gvTestIndex";
            this.gvTestIndex.OptionsCustomization.AllowColumnMoving = false;
            this.gvTestIndex.OptionsCustomization.AllowFilter = false;
            this.gvTestIndex.OptionsCustomization.AllowSort = false;
            this.gvTestIndex.OptionsMenu.EnableColumnMenu = false;
            this.gvTestIndex.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gvTestIndex.OptionsView.ShowGroupPanel = false;
            this.gvTestIndex.OptionsView.ShowIndicator = false;
            this.gvTestIndex.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gvTestIndex_CellValueChanged);
            //
            // colChecked
            //
            this.colChecked.Caption = "Chọn";
            this.colChecked.ColumnEdit = this.repoChecked;
            this.colChecked.FieldName = "IS_CHECKED";
            this.colChecked.Name = "colChecked";
            this.colChecked.Visible = true;
            this.colChecked.VisibleIndex = 0;
            this.colChecked.Width = 50;
            //
            // repoChecked
            //
            this.repoChecked.AutoHeight = false;
            this.repoChecked.Name = "repoChecked";
            this.repoChecked.CheckedChanged += new System.EventHandler(this.repoChecked_CheckedChanged);
            //
            // colCode
            //
            this.colCode.Caption = "Mã chỉ số";
            this.colCode.FieldName = "TEST_INDEX_CODE";
            this.colCode.Name = "colCode";
            this.colCode.OptionsColumn.AllowEdit = false;
            this.colCode.OptionsColumn.AllowFocus = false;
            this.colCode.Visible = true;
            this.colCode.VisibleIndex = 1;
            this.colCode.Width = 130;
            //
            // colName
            //
            this.colName.Caption = "Tên chỉ số";
            this.colName.FieldName = "TEST_INDEX_NAME";
            this.colName.Name = "colName";
            this.colName.OptionsColumn.AllowEdit = false;
            this.colName.OptionsColumn.AllowFocus = false;
            this.colName.Visible = true;
            this.colName.VisibleIndex = 2;
            this.colName.Width = 330;
            //
            // pnlBottom
            //
            this.pnlBottom.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlBottom.Controls.Add(this.chkAll);
            this.pnlBottom.Controls.Add(this.btnSave);
            this.pnlBottom.Controls.Add(this.btnCancel);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 419);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(524, 42);
            this.pnlBottom.TabIndex = 2;
            //
            // chkAll
            //
            this.chkAll.Location = new System.Drawing.Point(10, 12);
            this.chkAll.Name = "chkAll";
            this.chkAll.Properties.Caption = "Chọn tất cả";
            this.chkAll.Size = new System.Drawing.Size(110, 19);
            this.chkAll.TabIndex = 0;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
            //
            // btnSave
            //
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(316, 8);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(94, 26);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(418, 8);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(94, 26);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Bỏ qua";
            //
            // frmKskTestIndexSelect
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(524, 461);
            this.Controls.Add(this.grdTestIndex);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmKskTestIndexSelect";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chọn chỉ số xét nghiệm hiển thị";
            ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboService.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdTestIndex)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvTestIndex)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repoChecked)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlBottom)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chkAll.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        private DevExpress.XtraEditors.PanelControl pnlTop;
        private DevExpress.XtraEditors.LabelControl lblService;
        private DevExpress.XtraEditors.LookUpEdit cboService;
        private DevExpress.XtraGrid.GridControl grdTestIndex;
        private DevExpress.XtraGrid.Views.Grid.GridView gvTestIndex;
        private DevExpress.XtraGrid.Columns.GridColumn colChecked;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repoChecked;
        private DevExpress.XtraGrid.Columns.GridColumn colCode;
        private DevExpress.XtraGrid.Columns.GridColumn colName;
        private DevExpress.XtraEditors.PanelControl pnlBottom;
        private DevExpress.XtraEditors.CheckEdit chkAll;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
    }
}
