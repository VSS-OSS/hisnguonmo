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
namespace HIS.Desktop.Plugins.BedRoomPartial.TrackingTab
{
    partial class UCTrackingSheet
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
            this.pnlToolbar = new DevExpress.XtraEditors.PanelControl();
            this.flpFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.cboDepartment = new DevExpress.XtraEditors.ComboBoxEdit();
            this.dteTo = new DevExpress.XtraEditors.DateEdit();
            this.lblDateSeparator = new DevExpress.XtraEditors.LabelControl();
            this.dteFrom = new DevExpress.XtraEditors.DateEdit();
            this.txtSearch = new DevExpress.XtraEditors.ButtonEdit();
            this.flpButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCreate = new DevExpress.XtraEditors.SimpleButton();
            this.grdTracking = new DevExpress.XtraGrid.GridControl();
            this.grdViewTracking = new HIS.Desktop.Plugins.BedRoomPartial.TrackingTab.TrackingGridView();
            this.grdColDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grdColContent = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grdColOrders = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grdColAction = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlFooter = new DevExpress.XtraEditors.PanelControl();
            this.lblFooterRight = new DevExpress.XtraEditors.LabelControl();
            this.lblFooterLeft = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.pnlToolbar)).BeginInit();
            this.pnlToolbar.SuspendLayout();
            this.flpFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboDepartment.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteTo.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteTo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFrom.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFrom.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSearch.Properties)).BeginInit();
            this.flpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdTracking)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewTracking)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlFooter)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlToolbar
            //
            this.pnlToolbar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlToolbar.Controls.Add(this.flpButtons);
            this.pnlToolbar.Controls.Add(this.flpFilters);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 0);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Padding = new System.Windows.Forms.Padding(2, 4, 2, 2);
            this.pnlToolbar.Size = new System.Drawing.Size(900, 34);
            this.pnlToolbar.TabIndex = 0;
            //
            // flpFilters
            //
            this.flpFilters.AutoSize = true;
            this.flpFilters.Controls.Add(this.cboDepartment);
            this.flpFilters.Controls.Add(this.dteTo);
            this.flpFilters.Controls.Add(this.lblDateSeparator);
            this.flpFilters.Controls.Add(this.dteFrom);
            this.flpFilters.Controls.Add(this.txtSearch);
            this.flpFilters.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpFilters.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpFilters.Location = new System.Drawing.Point(420, 4);
            this.flpFilters.Margin = new System.Windows.Forms.Padding(0);
            this.flpFilters.Name = "flpFilters";
            this.flpFilters.Size = new System.Drawing.Size(478, 28);
            this.flpFilters.TabIndex = 1;
            this.flpFilters.WrapContents = false;
            //
            // cboDepartment
            //
            this.cboDepartment.Margin = new System.Windows.Forms.Padding(3, 1, 0, 0);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboDepartment.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboDepartment.Size = new System.Drawing.Size(170, 20);
            this.cboDepartment.TabIndex = 4;
            this.cboDepartment.SelectedIndexChanged += new System.EventHandler(this.cboDepartment_SelectedIndexChanged);
            //
            // dteTo
            //
            this.dteTo.EditValue = null;
            this.dteTo.Margin = new System.Windows.Forms.Padding(0, 1, 3, 0);
            this.dteTo.Name = "dteTo";
            this.dteTo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteTo.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dteTo.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.dteTo.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteTo.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            this.dteTo.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteTo.Properties.Mask.EditMask = "dd/MM/yyyy";
            this.dteTo.Size = new System.Drawing.Size(92, 20);
            this.dteTo.TabIndex = 3;
            this.dteTo.Closed += new DevExpress.XtraEditors.Controls.ClosedEventHandler(this.dteRange_Closed);
            this.dteTo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dteRange_KeyDown);
            //
            // lblDateSeparator
            //
            this.lblDateSeparator.Margin = new System.Windows.Forms.Padding(2, 4, 2, 0);
            this.lblDateSeparator.Name = "lblDateSeparator";
            this.lblDateSeparator.Size = new System.Drawing.Size(6, 13);
            this.lblDateSeparator.TabIndex = 6;
            this.lblDateSeparator.Text = "–";
            //
            // dteFrom
            //
            this.dteFrom.EditValue = null;
            this.dteFrom.Margin = new System.Windows.Forms.Padding(6, 1, 0, 0);
            this.dteFrom.Name = "dteFrom";
            this.dteFrom.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteFrom.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dteFrom.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.dteFrom.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteFrom.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            this.dteFrom.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteFrom.Properties.Mask.EditMask = "dd/MM/yyyy";
            this.dteFrom.Size = new System.Drawing.Size(92, 20);
            this.dteFrom.TabIndex = 2;
            this.dteFrom.Closed += new DevExpress.XtraEditors.Controls.ClosedEventHandler(this.dteRange_Closed);
            this.dteFrom.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dteRange_KeyDown);
            //
            // txtSearch
            //
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Search)});
            this.txtSearch.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtSearch.Size = new System.Drawing.Size(200, 20);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.EditValueChanged += new System.EventHandler(this.txtSearch_EditValueChanged);
            //
            // flpButtons
            //
            this.flpButtons.Controls.Add(this.btnCreate);
            this.flpButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpButtons.Location = new System.Drawing.Point(2, 4);
            this.flpButtons.Margin = new System.Windows.Forms.Padding(0);
            this.flpButtons.Name = "flpButtons";
            this.flpButtons.Size = new System.Drawing.Size(418, 28);
            this.flpButtons.TabIndex = 0;
            this.flpButtons.WrapContents = false;
            //
            // btnCreate
            //
            this.btnCreate.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(120, 23);
            this.btnCreate.TabIndex = 0;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            //
            // grdTracking
            //
            this.grdTracking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdTracking.Location = new System.Drawing.Point(0, 34);
            this.grdTracking.MainView = this.grdViewTracking;
            this.grdTracking.Name = "grdTracking";
            this.grdTracking.Size = new System.Drawing.Size(900, 444);
            this.grdTracking.TabIndex = 1;
            this.grdTracking.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grdViewTracking});
            //
            // grdViewTracking
            //
            this.grdViewTracking.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.grdColDate,
            this.grdColContent,
            this.grdColOrders,
            this.grdColAction});
            this.grdViewTracking.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.grdViewTracking.GridControl = this.grdTracking;
            this.grdViewTracking.Name = "grdViewTracking";
            this.grdViewTracking.OptionsBehavior.Editable = false;
            this.grdViewTracking.OptionsCustomization.AllowColumnMoving = false;
            this.grdViewTracking.OptionsCustomization.AllowFilter = false;
            this.grdViewTracking.OptionsCustomization.AllowGroup = false;
            this.grdViewTracking.OptionsCustomization.AllowSort = false;
            this.grdViewTracking.OptionsMenu.EnableColumnMenu = false;
            this.grdViewTracking.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.grdViewTracking.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.grdViewTracking.OptionsSelection.EnableAppearanceHideSelection = false;
            this.grdViewTracking.OptionsView.ColumnAutoWidth = true;
            this.grdViewTracking.OptionsView.EnableAppearanceEvenRow = false;
            this.grdViewTracking.OptionsView.ShowGroupPanel = false;
            this.grdViewTracking.OptionsView.ShowIndicator = false;
            this.grdViewTracking.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.True;
            this.grdViewTracking.CustomDrawCell += new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(this.grdViewTracking_CustomDrawCell);
            this.grdViewTracking.CalcRowHeight += new DevExpress.XtraGrid.Views.Grid.RowHeightEventHandler(this.grdViewTracking_CalcRowHeight);
            this.grdViewTracking.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.grdViewTracking_FocusedRowChanged);
            this.grdViewTracking.CustomDrawEmptyForeground += new DevExpress.XtraGrid.Views.Base.CustomDrawEventHandler(this.grdViewTracking_CustomDrawEmptyForeground);
            this.grdViewTracking.MouseDown += new System.Windows.Forms.MouseEventHandler(this.grdViewTracking_MouseDown);
            this.grdViewTracking.MouseMove += new System.Windows.Forms.MouseEventHandler(this.grdViewTracking_MouseMove);
            this.grdViewTracking.DoubleClick += new System.EventHandler(this.grdViewTracking_DoubleClick);
            //
            // grdColDate
            //
            this.grdColDate.FieldName = "DateText";
            this.grdColDate.Name = "grdColDate";
            this.grdColDate.OptionsColumn.AllowEdit = false;
            this.grdColDate.Visible = true;
            this.grdColDate.VisibleIndex = 0;
            this.grdColDate.Width = 150;
            //
            // grdColContent
            //
            this.grdColContent.FieldName = "Content";
            this.grdColContent.Name = "grdColContent";
            this.grdColContent.OptionsColumn.AllowEdit = false;
            this.grdColContent.Visible = true;
            this.grdColContent.VisibleIndex = 1;
            this.grdColContent.Width = 330;
            //
            // grdColOrders
            //
            this.grdColOrders.FieldName = "MoreText";
            this.grdColOrders.Name = "grdColOrders";
            this.grdColOrders.OptionsColumn.AllowEdit = false;
            this.grdColOrders.Visible = true;
            this.grdColOrders.VisibleIndex = 2;
            this.grdColOrders.Width = 360;
            //
            // grdColAction
            //
            this.grdColAction.Name = "grdColAction";
            this.grdColAction.OptionsColumn.AllowEdit = false;
            this.grdColAction.OptionsColumn.FixedWidth = true;
            this.grdColAction.Visible = true;
            this.grdColAction.VisibleIndex = 3;
            this.grdColAction.Width = 84;
            //
            // pnlFooter
            //
            this.pnlFooter.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlFooter.Controls.Add(this.lblFooterRight);
            this.pnlFooter.Controls.Add(this.lblFooterLeft);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 478);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(4, 4, 4, 2);
            this.pnlFooter.Size = new System.Drawing.Size(900, 22);
            this.pnlFooter.TabIndex = 2;
            //
            // lblFooterRight
            //
            this.lblFooterRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblFooterRight.Name = "lblFooterRight";
            this.lblFooterRight.TabIndex = 1;
            //
            // lblFooterLeft
            //
            this.lblFooterLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblFooterLeft.Name = "lblFooterLeft";
            this.lblFooterLeft.TabIndex = 0;
            //
            // UCTrackingSheet
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grdTracking);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlToolbar);
            this.Name = "UCTrackingSheet";
            this.Size = new System.Drawing.Size(900, 500);
            ((System.ComponentModel.ISupportInitialize)(this.pnlToolbar)).EndInit();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.flpFilters.ResumeLayout(false);
            this.flpFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboDepartment.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteTo.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteTo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFrom.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteFrom.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSearch.Properties)).EndInit();
            this.flpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdTracking)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdViewTracking)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlFooter)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpButtons;
        private System.Windows.Forms.FlowLayoutPanel flpFilters;
        private DevExpress.XtraEditors.SimpleButton btnCreate;
        private DevExpress.XtraEditors.ButtonEdit txtSearch;
        private DevExpress.XtraEditors.DateEdit dteFrom;
        private DevExpress.XtraEditors.LabelControl lblDateSeparator;
        private DevExpress.XtraEditors.DateEdit dteTo;
        private DevExpress.XtraEditors.ComboBoxEdit cboDepartment;
        private DevExpress.XtraGrid.GridControl grdTracking;
        private HIS.Desktop.Plugins.BedRoomPartial.TrackingTab.TrackingGridView grdViewTracking;
        private DevExpress.XtraGrid.Columns.GridColumn grdColDate;
        private DevExpress.XtraGrid.Columns.GridColumn grdColContent;
        private DevExpress.XtraGrid.Columns.GridColumn grdColOrders;
        private DevExpress.XtraGrid.Columns.GridColumn grdColAction;
        private DevExpress.XtraEditors.PanelControl pnlFooter;
        private DevExpress.XtraEditors.LabelControl lblFooterLeft;
        private DevExpress.XtraEditors.LabelControl lblFooterRight;
    }
}
