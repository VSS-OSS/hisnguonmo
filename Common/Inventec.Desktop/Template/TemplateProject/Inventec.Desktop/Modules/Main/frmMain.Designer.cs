namespace Inventec.Desktop.Common.Modules.Main
{
    partial class frmMain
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            DevExpress.Utils.SuperToolTip superToolTip1 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipItem toolTipItem1 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip2 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipItem toolTipItem2 = new DevExpress.Utils.ToolTipItem();
            this.ribbonMain = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.lblLanguage = new DevExpress.XtraBars.BarSubItem();
            this.lblLoginName = new DevExpress.XtraBars.BarStaticItem();
            this.lblUserName = new DevExpress.XtraBars.BarStaticItem();
            this.lblRoomName = new DevExpress.XtraBars.BarStaticItem();
            this.lblDepartmentName = new DevExpress.XtraBars.BarStaticItem();
            this.blblUserDalegate = new DevExpress.XtraBars.BarStaticItem();
            this.bbtnVersion = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnDeverloper = new DevExpress.XtraBars.BarButtonItem();
            this.skinRibbonGalleryBarItem1 = new DevExpress.XtraBars.SkinRibbonGalleryBarItem();
            this.lblApplicationRuntime = new DevExpress.XtraBars.BarStaticItem();
            this.barHeaderItem1 = new DevExpress.XtraBars.BarHeaderItem();
            this.barHeaderItem2 = new DevExpress.XtraBars.BarHeaderItem();
            this.barButtonGroup1 = new DevExpress.XtraBars.BarButtonGroup();
            this.lblVersion = new DevExpress.XtraBars.BarButtonItem();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.tabControlMain = new DevExpress.XtraTab.XtraTabControl();
            this.timerApplicationRuntime = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.ribbonMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabControlMain)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbonMain
            // 
            this.ribbonMain.ExpandCollapseItem.Id = 0;
            this.ribbonMain.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbonMain.ExpandCollapseItem,
            this.lblLanguage,
            this.lblLoginName,
            this.lblUserName,
            this.lblRoomName,
            this.lblDepartmentName,
            this.blblUserDalegate,
            this.bbtnVersion,
            this.bbtnDeverloper,
            this.skinRibbonGalleryBarItem1,
            this.lblApplicationRuntime,
            this.barHeaderItem1,
            this.barHeaderItem2,
            this.barButtonGroup1,
            this.lblVersion});
            this.ribbonMain.LargeImages = this.imageList1;
            this.ribbonMain.Location = new System.Drawing.Point(0, 0);
            this.ribbonMain.MaxItemId = 16;
            this.ribbonMain.Name = "ribbonMain";
            this.ribbonMain.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2013;
            this.ribbonMain.Size = new System.Drawing.Size(1160, 49);
            this.ribbonMain.StatusBar = this.ribbonStatusBar;
            // 
            // lblLanguage
            // 
            this.lblLanguage.Caption = "Tiếng việt";
            this.lblLanguage.Id = 2;
            this.lblLanguage.Name = "lblLanguage";
            // 
            // lblLoginName
            // 
            this.lblLoginName.Id = 3;
            this.lblLoginName.Name = "lblLoginName";
            this.lblLoginName.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lblUserName
            // 
            this.lblUserName.Id = 4;
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lblRoomName
            // 
            this.lblRoomName.Caption = "Chưa chọn phòng";
            this.lblRoomName.Id = 5;
            this.lblRoomName.Name = "lblRoomName";
            this.lblRoomName.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lblDepartmentName
            // 
            this.lblDepartmentName.Id = 6;
            this.lblDepartmentName.Name = "lblDepartmentName";
            this.lblDepartmentName.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // blblUserDalegate
            // 
            this.blblUserDalegate.Id = 7;
            this.blblUserDalegate.Name = "blblUserDalegate";
            this.blblUserDalegate.TextAlignment = System.Drawing.StringAlignment.Center;
            this.blblUserDalegate.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // 
            // bbtnVersion
            // 
            this.bbtnVersion.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.bbtnVersion.Glyph = ((System.Drawing.Image)(resources.GetObject("bbtnVersion.Glyph")));
            this.bbtnVersion.Id = 8;
            this.bbtnVersion.LargeGlyph = ((System.Drawing.Image)(resources.GetObject("bbtnVersion.LargeGlyph")));
            this.bbtnVersion.Name = "bbtnVersion";
            toolTipItem1.Text = "Phát triển";
            superToolTip1.Items.Add(toolTipItem1);
            this.bbtnVersion.SuperTip = superToolTip1;
            // 
            // bbtnDeverloper
            // 
            this.bbtnDeverloper.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.bbtnDeverloper.Glyph = ((System.Drawing.Image)(resources.GetObject("bbtnDeverloper.Glyph")));
            this.bbtnDeverloper.Id = 9;
            this.bbtnDeverloper.LargeGlyph = ((System.Drawing.Image)(resources.GetObject("bbtnDeverloper.LargeGlyph")));
            this.bbtnDeverloper.Name = "bbtnDeverloper";
            toolTipItem2.Text = "Phiên bản";
            superToolTip2.Items.Add(toolTipItem2);
            this.bbtnDeverloper.SuperTip = superToolTip2;
            // 
            // skinRibbonGalleryBarItem1
            // 
            this.skinRibbonGalleryBarItem1.Caption = "Giao diện";
            this.skinRibbonGalleryBarItem1.Id = 10;
            this.skinRibbonGalleryBarItem1.Name = "skinRibbonGalleryBarItem1";
            this.skinRibbonGalleryBarItem1.GalleryItemClick += new DevExpress.XtraBars.Ribbon.GalleryItemClickEventHandler(this.skinRibbonGalleryBarItem1_GalleryItemClick);
            // 
            // lblApplicationRuntime
            // 
            this.lblApplicationRuntime.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.lblApplicationRuntime.Id = 11;
            this.lblApplicationRuntime.Name = "lblApplicationRuntime";
            this.lblApplicationRuntime.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // barHeaderItem1
            // 
            this.barHeaderItem1.Caption = "Phiên bản: 2.0 @";
            this.barHeaderItem1.Id = 12;
            this.barHeaderItem1.Name = "barHeaderItem1";
            this.barHeaderItem1.ShowItemShortcut = DevExpress.Utils.DefaultBoolean.True;
            // 
            // barHeaderItem2
            // 
            this.barHeaderItem2.Caption = "barHeaderItem2";
            this.barHeaderItem2.Id = 13;
            this.barHeaderItem2.Name = "barHeaderItem2";
            // 
            // barButtonGroup1
            // 
            this.barButtonGroup1.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonGroup1.CategoryGuid = new System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537");
            this.barButtonGroup1.Id = 14;
            this.barButtonGroup1.Name = "barButtonGroup1";
            this.barButtonGroup1.ShowMenuCaption = true;
            // 
            // lblVersion
            // 
            this.lblVersion.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.lblVersion.Caption = "Phiên bản: 2.04";
            this.lblVersion.Id = 15;
            this.lblVersion.Name = "lblVersion";
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "LineStyle_32x32.png");
            this.imageList1.Images.SetKeyName(1, "Support_32x32.png");
            this.imageList1.Images.SetKeyName(2, "NewItem_32x32.png");
            this.imageList1.Images.SetKeyName(3, "Task_32x32.png");
            this.imageList1.Images.SetKeyName(4, "ShowTestReport_32x32.png");
            this.imageList1.Images.SetKeyName(5, "Build_32x32.png");
            this.imageList1.Images.SetKeyName(6, "ChartsShowLegend_32x32.png");
            this.imageList1.Images.SetKeyName(7, "DrillDownOnSeries_Chart_32x32.png");
            this.imageList1.Images.SetKeyName(8, "ShowProduct_32x32.png");
            this.imageList1.Images.SetKeyName(9, "ShowProduct_32x32.png");
            this.imageList1.Images.SetKeyName(10, "PrintStartDate_32x32.png");
            this.imageList1.Images.SetKeyName(11, "PublicFix_32x32.png");
            this.imageList1.Images.SetKeyName(12, "GettingStarted_32x32.png");
            this.imageList1.Images.SetKeyName(13, "ExpandCollapse_32x32.png");
            this.imageList1.Images.SetKeyName(14, "ConvertToRange_32x32.png");
            this.imageList1.Images.SetKeyName(15, "SeriesLines_32x32.png");
            this.imageList1.Images.SetKeyName(16, "Comment_32x32.png");
            this.imageList1.Images.SetKeyName(17, "Currency_32x32.png");
            this.imageList1.Images.SetKeyName(18, "Palette_32x32.png");
            this.imageList1.Images.SetKeyName(19, "Windows_32x32.png");
            this.imageList1.Images.SetKeyName(20, "CrossbandBox_32x32.png");
            this.imageList1.Images.SetKeyName(21, "Subreport_32x32.png");
            this.imageList1.Images.SetKeyName(22, "Table_32x32.png");
            this.imageList1.Images.SetKeyName(23, "TableOfContent_32x32.png");
            this.imageList1.Images.SetKeyName(24, "Add_32x32.png");
            this.imageList1.Images.SetKeyName(25, "AddItem_32x32.png");
            this.imageList1.Images.SetKeyName(26, "ClearFormatting_32x32.png");
            this.imageList1.Images.SetKeyName(27, "Close_32x32.png");
            this.imageList1.Images.SetKeyName(28, "DeleteList2_32x32.png");
            this.imageList1.Images.SetKeyName(29, "LoadFrom_32x32.png");
            this.imageList1.Images.SetKeyName(30, "New_32x32.png");
            this.imageList1.Images.SetKeyName(31, "Refresh_32x32.png");
            this.imageList1.Images.SetKeyName(32, "Refresh2_32x32.png");
            this.imageList1.Images.SetKeyName(33, "Reset_32x32.png");
            this.imageList1.Images.SetKeyName(34, "Show_32x32.png");
            this.imageList1.Images.SetKeyName(35, "HideProduct_32x32.png");
            this.imageList1.Images.SetKeyName(36, "Export_32x32.png");
            this.imageList1.Images.SetKeyName(37, "Cards_32x32.png");
            this.imageList1.Images.SetKeyName(38, "Grid_32x32.png");
            this.imageList1.Images.SetKeyName(39, "Pivot_32x32.png");
            this.imageList1.Images.SetKeyName(40, "HistoryItem_32x32.png");
            this.imageList1.Images.SetKeyName(41, "Redo_32x32.png");
            this.imageList1.Images.SetKeyName(42, "Undo_32x32.png");
            this.imageList1.Images.SetKeyName(43, "Comment_32x32.png");
            this.imageList1.Images.SetKeyName(44, "Content_32x32.png");
            this.imageList1.Images.SetKeyName(45, "Currency_32x32.png");
            this.imageList1.Images.SetKeyName(46, "Design_32x32.png");
            this.imageList1.Images.SetKeyName(47, "Language_32x32.png");
            this.imageList1.Images.SetKeyName(48, "Palette_32x32.png");
            this.imageList1.Images.SetKeyName(49, "ViewOnWeb_32x32.png");
            this.imageList1.Images.SetKeyName(50, "Navigate_32x32.png");
            this.imageList1.Images.SetKeyName(51, "Employees_32x32.png");
            this.imageList1.Images.SetKeyName(52, "Media_32x32.png");
            this.imageList1.Images.SetKeyName(53, "open_book_32x32.png");
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.ItemLinks.Add(this.skinRibbonGalleryBarItem1);
            this.ribbonStatusBar.ItemLinks.Add(this.lblLanguage);
            this.ribbonStatusBar.ItemLinks.Add(this.lblLoginName, true);
            this.ribbonStatusBar.ItemLinks.Add(this.lblUserName, true);
            this.ribbonStatusBar.ItemLinks.Add(this.lblRoomName, true, "", "", true);
            this.ribbonStatusBar.ItemLinks.Add(this.lblDepartmentName);
            this.ribbonStatusBar.ItemLinks.Add(this.blblUserDalegate);
            this.ribbonStatusBar.ItemLinks.Add(this.lblApplicationRuntime, true);
            this.ribbonStatusBar.ItemLinks.Add(this.lblVersion);
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 736);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbonMain;
            this.ribbonStatusBar.Size = new System.Drawing.Size(1160, 31);
            // 
            // tabControlMain
            // 
            this.tabControlMain.ClosePageButtonShowMode = DevExpress.XtraTab.ClosePageButtonShowMode.InAllTabPageHeaders;
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Location = new System.Drawing.Point(0, 49);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.Size = new System.Drawing.Size(1160, 687);
            this.tabControlMain.TabIndex = 2;
            this.tabControlMain.SelectedPageChanged += new DevExpress.XtraTab.TabPageChangedEventHandler(this.tabControlMain_SelectedPageChanged);
            this.tabControlMain.CloseButtonClick += new System.EventHandler(this.tabControlMain_CloseButtonClick);
            // 
            // timerApplicationRuntime
            // 
            this.timerApplicationRuntime.Enabled = true;
            this.timerApplicationRuntime.Interval = 1000;
            this.timerApplicationRuntime.Tick += new System.EventHandler(this.timerApplicationRuntime_Tick);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1160, 767);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbonMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMain";
            this.Ribbon = this.ribbonMain;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar;
            this.Text = "Phần mềm tài chính quản trị (FSD)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.ribbonMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabControlMain)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private System.Windows.Forms.ImageList imageList1;
        internal DevExpress.XtraBars.BarSubItem lblLanguage;
        internal DevExpress.XtraBars.BarStaticItem lblLoginName;
        internal DevExpress.XtraBars.BarStaticItem lblUserName;
        internal DevExpress.XtraBars.BarStaticItem lblRoomName;
        internal DevExpress.XtraBars.BarStaticItem lblDepartmentName;
        internal DevExpress.XtraBars.BarStaticItem blblUserDalegate;
        internal DevExpress.XtraBars.BarButtonItem bbtnVersion;
        internal DevExpress.XtraBars.BarButtonItem bbtnDeverloper;
        internal DevExpress.XtraBars.SkinRibbonGalleryBarItem skinRibbonGalleryBarItem1;
        internal DevExpress.XtraTab.XtraTabControl tabControlMain;
        public DevExpress.XtraBars.Ribbon.RibbonControl ribbonMain;
        private DevExpress.XtraBars.BarStaticItem lblApplicationRuntime;
        private System.Windows.Forms.Timer timerApplicationRuntime;
        private DevExpress.XtraBars.BarHeaderItem barHeaderItem1;
        private DevExpress.XtraBars.BarHeaderItem barHeaderItem2;
        private DevExpress.XtraBars.BarButtonGroup barButtonGroup1;
        private DevExpress.XtraBars.BarButtonItem lblVersion;
    }
}