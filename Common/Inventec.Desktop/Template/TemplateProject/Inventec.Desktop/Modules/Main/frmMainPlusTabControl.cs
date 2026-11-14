using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraTab;
using System;
using System.Windows.Forms;

namespace Inventec.Desktop.Common.Modules.Main
{
    public partial class frmMain : RibbonForm
    {
        #region TabControl hanlder
        /// <summary>
        /// Tạo thêm tab mới
        /// </summary>
        /// <param name="tabControl">Tên TabControl để thêm tabpage mới vào</param>
        /// <param name="name">Tên tabpage mới</param>
        internal void TabCreating(XtraTabControl tabControl, string name, string text, UserControl uc)
        {
            try
            {
                if (tabControl.Visible == false)
                {
                    tabControl.Visible = true;
                }
                int index = KiemTraTabpageTonTai(tabControl, name);
                if (index >= 0)
                {
                    if (tabControl.TabPages[index].PageVisible == false)
                        tabControl.TabPages[index].PageVisible = true;

                    tabControl.SelectedTabPage = tabControl.TabPages[index];
                }
                else
                {
                    XtraTabPage tabpage = new XtraTabPage { Text = text, Name = name };
                    tabControl.TabPages.Add(tabpage);
                    tabControl.SelectedTabPage = tabpage;

                    uc.Parent = tabpage;
                    uc.Show();
                    uc.Dock = DockStyle.Fill;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        /// <summary>
        /// Tạo thêm tab main mới
        /// </summary>
        /// <param name="tabControl">Tên TabControl để thêm tabpage mới vào</param>
        /// <param name="name">Tên tabpage mới</param>
        internal void TabCreating(string name, string text, UserControl uc)
        {
            try
            {
                if (TabControlMain.Visible == false)
                {
                    TabControlMain.Visible = true;
                }
                int index = KiemTraTabpageTonTai(TabControlMain, name);
                if (index >= 0)
                {
                    if (TabControlMain.TabPages[index].PageVisible == false)
                        TabControlMain.TabPages[index].PageVisible = true;

                    TabControlMain.SelectedTabPage = TabControlMain.TabPages[index];
                }
                else
                {
                    XtraTabPage tabpage = new XtraTabPage { Text = text, Name = name };
                    TabControlMain.TabPages.Add(tabpage);
                    TabControlMain.SelectedTabPage = tabpage;

                    uc.Parent = tabpage;
                    uc.Show();
                    uc.Dock = DockStyle.Fill;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        /// <summary>
        /// Kiểm tra tabpage có tồn tại hay không
        /// </summary>
        /// <param name="tabControlName">Tên TabControl để kiểm tra</param>
        /// <param name="tabName">Tên tabpage cần kiểm tra</param>
        protected int KiemTraTabpageTonTai(XtraTabControl tabControlName, string tabName)
        {
            int result = -1;
            try
            {
                for (int i = 0; i < tabControlName.TabPages.Count; i++)
                {
                    if (tabControlName.TabPages[i].Name == tabName)
                    {
                        result = i;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        //private void tabControlMain_CloseButtonClick(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        XtraTabControl xtab = (XtraTabControl)sender;
        //        int i = xtab.SelectedTabPageIndex;
        //        DevExpress.XtraTab.ViewInfo.ClosePageButtonEventArgs arg = e as DevExpress.XtraTab.ViewInfo.ClosePageButtonEventArgs;
        //        xtab.TabPages.Remove((arg.Page as XtraTabPage));
        //        xtab.SelectedTabPageIndex = i - 1;
        //        //(arg.Page as XtraTabPage).PageVisible = false;
        //        XtraTabPage tabPage = (arg.Page as XtraTabPage);
        //        //if (tabPage.Name.Contains("ExamServiceReqExecuteControl"))
        //        //{
        //        var camera = GetControlByNameInParentControl("cameraControl1", tabPage);
        //        if (camera != null && camera is DevExpress.XtraEditors.Camera.CameraControl)
        //        {
        //            ((DevExpress.XtraEditors.Camera.CameraControl)camera).Stop();
        //        }
        //        //}
        //    }
        //    catch (Exception ex)
        //    {
        //        Inventec.Common.Logging.LogSystem.Warn(ex);
        //    }
        //}

        //private void CloseAllTabpage(XtraTabControl tabControlName)
        //{
        //    try
        //    {
        //        int tab = 0;
        //        while (tabControlName.TabPages.Count > 0)
        //        {
        //            XtraTabPage tabPage = (tabControlName.TabPages[tab]);
        //            var camera = GetControlByNameInParentControl("cameraControl1", tabPage);
        //            if (camera != null && camera is DevExpress.XtraEditors.Camera.CameraControl)
        //            {
        //                ((DevExpress.XtraEditors.Camera.CameraControl)camera).Stop();
        //            }
        //            tabControlName.TabPages.Remove(tabControlName.TabPages[tab]);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Inventec.Common.Logging.LogSystem.Warn(ex);
        //    }
        //}

        //internal void CloseAllTabpage()
        //{
        //    try
        //    {
        //        int tab = 0;
        //        while (tabControlMain.TabPages.Count > 0)
        //        {
        //            XtraTabPage tabPage = (tabControlMain.TabPages[tab]);
        //            var camera = GetControlByNameInParentControl("cameraControl1", tabPage);
        //            if (camera != null && camera is DevExpress.XtraEditors.Camera.CameraControl)
        //            {
        //                ((DevExpress.XtraEditors.Camera.CameraControl)camera).Stop();
        //            }
        //            tabControlMain.TabPages.Remove(tabControlMain.TabPages[tab]);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Inventec.Common.Logging.LogSystem.Warn(ex);
        //    }
        //}

        //private void tabControlMain_SelectedPageChanged(object sender, TabPageChangedEventArgs e)
        //{
        //    try
        //    {
        //        GlobalVariables.CurrentTabPage = e.Page.Name;
        //        XtraTabControl xtab = new XtraTabControl();
        //        xtab = (XtraTabControl)sender;
        //        if (xtab != null)
        //        {
        //            GlobalVariables.SelectedTabPageIndex = xtab.SelectedTabPageIndex;
        //            if (GlobalVariables.CurrentTabPage == "xtraTabPageTreatment")
        //            {
        //                ShortcutSpecialButtonUserControlOnClick(GlobalVariables.CurrentTabPage, "btnSearch");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Inventec.Common.Logging.LogSystem.Warn(ex);
        //    }
        //}

        ////internal void CloseTabPage(XtraTabControl sender, string pageName)
        ////{
        ////    try
        ////    {
        ////XtraTabControl xtab = (XtraTabControl)sender;
        ////int i = xtab.SelectedTabPageIndex;
        ////DevExpress.XtraTab.ViewInfo.ClosePageButtonEventArgs arg = e as DevExpress.XtraTab.ViewInfo.ClosePageButtonEventArgs;
        ////xtab.TabPages.Remove((arg.Page as XtraTabPage));
        ////xtab.SelectedTabPageIndex = i - 1;
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        Inventec.Common.Logging.LogSystem.Warn(ex);
        ////    }
        ////}

        #endregion
    }
}