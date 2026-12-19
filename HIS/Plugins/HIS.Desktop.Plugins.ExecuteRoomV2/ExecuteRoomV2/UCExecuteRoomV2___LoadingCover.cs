using System;
using System.Drawing;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Cover of the screen while it opens: the layout is built in several steps of the Load (filter table, right panel,
    /// list) and each step showed (HAGL: the screen changed about 8 times in 11 s). A plain panel lies over the layout from
    /// the constructor, with the waiting window of HIS (frmWaitForm) during the Load; both go away once, when the Load and
    /// the arrangements it posted are done. The waiting window has its own SplashScreenManager: WaitingManager.Hide() and
    /// CloseForm() start a thread that closes the window of WaitingManager 4 s later, and HIS calls Hide() just before the
    /// Load (PluginInstanceBehavior.ShowModule), so the window of WaitingManager closed in the middle of the Load.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        /// <summary>Time left after the Load for the arrangements it posted (resize, filter, panel width) before the cover goes.</summary>
        private const int LOADING_COVER_SETTLE_MS = 150;
        private Panel loadingCover = null;
        private DevExpress.XtraSplashScreen.SplashScreenManager loadingWait = null;

        /// <summary>Puts the cover over the whole screen (constructor, after InitializeComponent).</summary>
        private void ShowLoadingCover()
        {
            try
            {
                loadingCover = new Panel();
                loadingCover.Dock = DockStyle.Fill;
                loadingCover.BackColor = Color.White;
                Controls.Add(loadingCover);
                loadingCover.BringToFront();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Start of the Load: the waiting window of HIS, shown at once (HIS closed its own just before the Load).
        /// The list load of the Load does not show and hide WaitingManager on its own (IsLoadingCovered).
        /// </summary>
        private void ShowLoadingWait()
        {
            try
            {
                if (loadingCover == null || loadingWait != null) return;
                loadingWait = new DevExpress.XtraSplashScreen.SplashScreenManager(FindForm(), typeof(Inventec.Desktop.Common.Message.frmWaitForm), true, true, false);
                loadingWait.ShowWaitForm();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>True while the screen is covered: the waiting window belongs to the Load.</summary>
        private bool IsLoadingCovered
        {
            get { return loadingCover != null; }
        }

        /// <summary>
        /// End of the Load: the cover goes after the messages the Load posted (BeginInvoke runs after them) and a short time
        /// for those they post in turn.
        /// </summary>
        private void HideLoadingCoverWhenSettled()
        {
            try
            {
                if (loadingCover == null) return;
                if (!IsHandleCreated)
                {
                    HideLoadingCover();
                    return;
                }
                BeginInvoke(new Action(() =>
                {
                    try
                    {
                        Timer timer = new Timer();
                        timer.Interval = LOADING_COVER_SETTLE_MS;
                        timer.Tick += (s, e) =>
                        {
                            timer.Stop();
                            timer.Dispose();
                            HideLoadingCover();
                        };
                        timer.Start();
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Warn(ex);
                        HideLoadingCover();
                    }
                }));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                HideLoadingCover();
            }
        }

        private void CloseLoadingWait()
        {
            try
            {
                if (loadingWait == null) return;
                DevExpress.XtraSplashScreen.SplashScreenManager wait = loadingWait;
                loadingWait = null;
                if (wait.IsSplashFormVisible) wait.CloseWaitForm();
                wait.Dispose();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void HideLoadingCover()
        {
            try
            {
                if (loadingCover == null || IsDisposed) return;
                Panel cover = loadingCover;
                loadingCover = null;
                CloseLoadingWait();
                Controls.Remove(cover);
                cover.Dispose();
                Refresh();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
