using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using Inventec.Common.Logging;
using Inventec.Desktop.Base;
using Inventec.Desktop.Common.LanguageManager;
using Inventec.Desktop.Common.Theme;
using Inventec.Desktop.LocalStorage.LocalData;
using Inventec.Desktop.LocalStorage.Location;
using System;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace Inventec.Desktop.Common.Modules.Main
{
    public partial class frmMain : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public frmMain()
        {
            try
            {
                InitializeComponent();
                try
                {
                    this.Icon = Icon.ExtractAssociatedIcon(System.IO.Path.Combine(ApplicationStoreLocation.ApplicationDirectory, ConfigurationSettings.AppSettings["Inventec.Desktop.Icon"]));
                }
                catch (Exception ex)
                {
                    LogSystem.Warn(ex);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Fatal(ex);
            }
        }

        /// <summary>
        /// Gets the <see cref="TabControlMain"/> object that manages workspace tab groups.
        /// </summary>
        public DevExpress.XtraTab.XtraTabControl TabControlMain
        {
            get { return tabControlMain; }
        }

        /// <summary>
        /// Function init call after new formMain
        /// Set language, generate menu
        /// </summary>
        public void Init()
        {
            try
            {
                //Khoi tao menu ung dung
                LoadKeysFromlanguage();

                //Load dong menu
                new Base.Menu().GenerateMenu(ribbonMain);

                //Set shortcut menu ship
                var currentModules = GlobalVariables.currentModules.Where(o => o.Visible).ToList();
                BuildToolStrip(currentModules);

                SetDefaultControl();

                InitStatusBar();

            }
            catch (Exception ex)
            {
                LogSystem.Fatal(ex);
            }
        }

        /// <summary>
        /// Set language text for control
        /// </summary>
        void LoadKeysFromlanguage()
        {
            try
            {
                this.Text = Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_FRMMAIN", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.LanguageManager.GetCulture());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        void SetDefaultControl()
        {
            try
            {
                Inventec.Desktop.Common.Modules.Module moduleData = GlobalVariables.currentModuleRaws.FirstOrDefault(o => o.ModuleCode == ModuleCodeConstant.MODULE_WORKING_TABLE);
                if (moduleData == null) throw new NullReferenceException("e.Item.Tag (Inventec.Desktop.Common.Modules.Module) is null");
                if (moduleData.IsPlugin && moduleData.ExtensionInfo != null)
                {
                    var extenceInstance = PluginInstance.GetPluginInstance(moduleData);
                    if (extenceInstance == null) throw new NullReferenceException("Create extenceInstance (of UserControl) is null");
                    if (extenceInstance != null)
                    {
                        TabControlBaseProcess.TabCreating(TabControlMain, moduleData.ExtensionInfo.Code, moduleData.text, (System.Windows.Forms.UserControl)extenceInstance, moduleData);
                    }
                }

                TabControlMain.SelectedTabPageIndex = 0;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Change room
        /// generate menu, close all tabpage opened and select tabpage working table
        /// </summary>
        public void ChooseRoomType()
        {
            try
            {
                //Choose room type -> visible all tabpage, show tabpage default
                new Base.Menu().GenerateMenu(ribbonMain);

                //Close all tabpage has opened except tabpage working tab page
                CloseAllTabpage(TabControlMain);

                //Set shortcut menu ship
                var currentModules = GlobalVariables.currentModules.Where(o => o.Visible).ToList();
                BuildToolStrip(currentModules);

                //Set default tabcontrol
                SetDefaultControl();
                InitStatusBar();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        public void ResetAllTabpageToDefault()
        {
            try
            {
                //Close all tabpage has opened except tabpage working tab page
                CloseAllTabpage(TabControlMain);
                SetDefaultControl();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// CLose all tabpage of tabcontrol main except workingTable tabpage
        /// </summary>
        /// <param name="tabControlName"></param>
        internal void CloseAllTabpage(XtraTabControl tabControlName)
        {
            try
            {
                while (tabControlName.TabPages.Count > 0)
                {
                    CloseButtonHandlerClick(tabControlName.TabPages[tabControlName.TabPages.Count - 1], tabControlName);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void CloseButtonHandlerClick(XtraTabPage page, XtraTabControl xtab)
        {
            try
            {
                if (page == null || xtab == null) throw new ArgumentNullException("XtraTabPage or XtraTabControl is null");

                UserControl container = null;
                if (page.Controls.Count > 0)
                {
                    var control = page.Controls[0];

                    if (control != null && control is UserControl)
                    {
                        container = page.Controls[0] as UserControl;
                    }
                    else if (control != null && control is XtraUserControl)
                    {
                        container = page.Controls[0] as XtraUserControl;
                    }
                }

                int i = xtab.SelectedTabPageIndex;
                xtab.TabPages.Remove(page);
                xtab.SelectedTabPageIndex = i - 1;

                RefeshUserControlWorker(container, page);

                page.Controls.Clear();
                if (container != null)
                {
                    container.Dispose();
                    container = null;
                }
                page.Dispose();
                page = null;

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        void RefeshUserControlWorker(UserControl container, XtraTabPage page)
        {
            try
            {
                if (container != null)
                {
                   
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Change theme in gallery item
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void skinRibbonGalleryBarItem1_GalleryItemClick(object sender, DevExpress.XtraBars.Ribbon.GalleryItemClickEventArgs e)
        {
            try
            {
                DevExpressTheme.THEME_NAME = e.Item.Caption;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }

        }

        /// <summary>
        /// Close main form 
        /// extit application and stop process in computer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                //if (MessageBox.Show("Bạn có muốn thoát phần mềm", "Hỏi đáp", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                //{
                //    LOGIC.Token.TokenManager token = new LOGIC.Token.TokenManager();
                //    if (Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetUserData() != null && !token.Logout())
                //        Inventec.Common.Logging.LogSystem.Debug("frmMain FormClosing: goi api logout that bai.");
                //    GlobalVariables.isLogouter = true;
                //}

                if (GlobalVariables.isLogouter)
                {
                    Application.Exit();
                    try
                    {
                        System.Diagnostics.Process.GetCurrentProcess().Kill();
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Debug("Kill process Inventec.Desktop.exe that bai. ", ex);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Close one tabpage in tabcontrol
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tabControlMain_CloseButtonClick(object sender, EventArgs e)
        {
            try
            {
                XtraTabPage page = (e as DevExpress.XtraTab.ViewInfo.ClosePageButtonEventArgs).Page as XtraTabPage;
                CloseButtonHandlerClick(page, (XtraTabControl)sender);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Select tabpage
        /// Set tabpage name and tabpage index selected in ram
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tabControlMain_SelectedPageChanged(object sender, TabPageChangedEventArgs e)
        {
            try
            {
                GlobalVariables.CurrentTabPage = e.Page.Name;
                XtraTabControl xtab = new XtraTabControl();
                xtab = (XtraTabControl)sender;
                if (xtab != null)
                {
                    GlobalVariables.CurrentModule = (Inventec.Desktop.Common.Modules.Module)(xtab.TabPages[xtab.SelectedTabPageIndex].Tag);
                    GlobalVariables.SelectedTabPageIndex = xtab.SelectedTabPageIndex;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void InitStatusBar()
        {
            try
            {
                lblLoginName.Caption = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginName();
                lblUserName.Caption = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetUserName();
                lblRoomName.Caption = WorkPlace.GetRoomName();
                lblDepartmentName.Caption = WorkPlace.GetDepartmentName().ToUpper();

                if (GlobalVariables.UserDelegateLoginName != null)
                {
                    blblUserDalegate.Caption = GlobalVariables.UserDelegateLoginName;
                }
                else
                {
                    blblUserDalegate.Caption = "Chưa có người ủy quyền";
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private string GetCurrentDatetime()
        {
            try
            {
                string ngay = string.Format("{0:00}", DateTime.Now.Day);
                string thang = string.Format("{0:00}", DateTime.Now.Month);
                string nam = DateTime.Now.Year.ToString();
                string gio = string.Format("{0:00}", DateTime.Now.Hour);
                string phut = string.Format("{0:00}", DateTime.Now.Minute);
                string giay = string.Format("{0:00}", DateTime.Now.Second);
                return "" + ngay + "/" + thang + "/" + nam + " " + gio + ":" + phut + ":" + giay + "";
            }
            catch { }

            return "";
        }

        private void timerApplicationRuntime_Tick(object sender, EventArgs e)
        {
            try
            {
                CreateThreadUpdateApplicationTime();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        void UpdateApplicationTime()
        {
            try
            {
                lblApplicationRuntime.Caption = GetCurrentDatetime();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        void CreateThreadUpdateApplicationTime()
        {
            Thread thread = new System.Threading.Thread(new System.Threading.ThreadStart(UpdateApplicationTimeNewThread));
            thread.Priority = ThreadPriority.Highest;
            try
            {
                thread.Start();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                thread.Abort();
            }
        }

        void UpdateApplicationTimeNewThread()
        {
            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(delegate { UpdateApplicationTime(); }));
                }
                else
                {
                    UpdateApplicationTime();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

    }
}