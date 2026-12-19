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
using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using HIS.Desktop.LocalStorage.LocalData;
using HIS.Desktop.Utility;
using Inventec.Desktop.Common.LanguageManager;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.TreatmentHistory
{
    /// <summary>
    /// "Tracking" tab of the detail tabs: all treatment sheets of the selected treatment shown as printed pages
    /// (signed document from EMR when the sheet has one, otherwise rendered with Mps000062), newest first.
    /// The view is provided by the module HIS.Desktop.Plugins.HisTrackingList (view only mode), same view as the tab
    /// "DS to dieu tri" of TrackingCreate. Built at runtime, Designer is not touched.
    /// Lazy load: the view is built only when the tab is shown, again when the treatment changes.
    /// </summary>
    public partial class UCPanelControlTreeSere7 : UserControl
    {
        #region Declare Tracking

        private const string MODULE_LINK__HIS_TRACKING_LIST = "HIS.Desktop.Plugins.HisTrackingList";

        private XtraTabPage xtraTabPageTracking;
        private LabelControl lblTrackingMessage;

        /// <summary>Treatment shown in the tracking tab, 0 = no treatment selected.</summary>
        private long trackingTreatmentId;
        private Control trackingView;
        /// <summary>Treatment of the view (or message) being shown, -1 = nothing built yet.</summary>
        private long trackingViewTreatmentId = -1;

        #endregion

        #region Init

        private void InitTrackingTab()
        {
            try
            {
                this.tabSereServ.SuspendLayout();

                this.lblTrackingMessage = new LabelControl();
                this.lblTrackingMessage.Name = "lblTrackingMessage";
                this.lblTrackingMessage.AutoSizeMode = LabelAutoSizeMode.None;
                this.lblTrackingMessage.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                this.lblTrackingMessage.Appearance.ForeColor = Color.Gray;
                this.lblTrackingMessage.Dock = DockStyle.Top;
                this.lblTrackingMessage.Height = 40;
                this.lblTrackingMessage.Padding = new Padding(0, 20, 0, 0);
                this.lblTrackingMessage.Visible = false;

                this.xtraTabPageTracking = new XtraTabPage();
                this.xtraTabPageTracking.Name = "xtraTabPageTracking";
                this.xtraTabPageTracking.Text = GetTrackingLanguage("UCPanelControlTreeSere7.xtraTabPageTracking.Text");
                this.xtraTabPageTracking.Controls.Add(this.lblTrackingMessage);
                this.tabSereServ.TabPages.Add(this.xtraTabPageTracking);
                this.tabSereServ.SelectedPageChanged += new TabPageChangedEventHandler(this.tabSereServ_SelectedPageChanged_Tracking);

                this.tabSereServ.ResumeLayout(false);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private string GetTrackingLanguage(string key)
        {
            try
            {
                if (Resources.ResourceLanguageManager.LanguageResource != null)
                {
                    return Inventec.Common.Resource.Get.Value(key, Resources.ResourceLanguageManager.LanguageResource, LanguageManager.GetCulture());
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return "";
        }

        #endregion

        #region Public

        /// <summary>
        /// Sets the treatment shown in the "Tracking" tab. The view is rebuilt right away only when the tab is selected,
        /// otherwise the next time the tab is opened.
        /// </summary>
        public void SetTreatment(long treatmentId)
        {
            try
            {
                if (this.xtraTabPageTracking == null)
                    return;

                this.trackingTreatmentId = treatmentId;
                ProcessShowTracking();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        #endregion

        #region Event

        private void tabSereServ_SelectedPageChanged_Tracking(object sender, TabPageChangedEventArgs e)
        {
            try
            {
                if (e.Page == this.xtraTabPageTracking)
                    ProcessShowTracking();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        #endregion

        #region Load

        /// <summary>
        /// Builds the view when the tab is shown and the view does not belong to the selected treatment.
        /// Otherwise keeps the view (scroll position and zoom).
        /// </summary>
        private void ProcessShowTracking()
        {
            try
            {
                if (this.tabSereServ.SelectedTabPage != this.xtraTabPageTracking)
                    return;
                if (this.trackingViewTreatmentId == this.trackingTreatmentId)
                    return;
                InitTrackingView();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void InitTrackingView()
        {
            try
            {
                DisposeTrackingView();
                this.lblTrackingMessage.Visible = false;
                this.trackingViewTreatmentId = this.trackingTreatmentId;

                if (this.trackingTreatmentId <= 0)
                {
                    ShowTrackingMessage(GetTrackingLanguage("UCPanelControlTreeSere7.Tracking.NoTreatment"));
                    return;
                }

                Inventec.Desktop.Common.Modules.Module moduleData = GlobalVariables.currentModuleRaws != null
                    ? GlobalVariables.currentModuleRaws.FirstOrDefault(o => o.ModuleLink == MODULE_LINK__HIS_TRACKING_LIST)
                    : null;
                if (moduleData == null || !moduleData.IsPlugin || moduleData.ExtensionInfo == null)
                {
                    Inventec.Common.Logging.LogSystem.Info("Tai khoan khong co chuc nang " + MODULE_LINK__HIS_TRACKING_LIST + ", khong hien thi tab To dieu tri");
                    ShowTrackingMessage(GetTrackingLanguage("UCPanelControlTreeSere7.Tracking.NoPermission"));
                    return;
                }

                Inventec.Desktop.Common.Modules.Module module = PluginInstance.GetModuleWithWorkingRoom(moduleData, this.wkRoomId, this.wkRoomTypeId);
                List<object> listArgs = new List<object>();
                listArgs.Add(this.trackingTreatmentId);
                listArgs.Add(true);//view only
                listArgs.Add(module);
                var extenceInstance = PluginInstance.GetPluginInstance(module, listArgs);
                UserControl view = extenceInstance as UserControl;
                if (view == null)
                {
                    Inventec.Common.Logging.LogSystem.Warn("Module " + MODULE_LINK__HIS_TRACKING_LIST + " khong tra ve UserControl o che do chi xem");
                    ShowTrackingMessage(GetTrackingLanguage("UCPanelControlTreeSere7.Tracking.CannotOpen"));
                    if (extenceInstance is IDisposable)
                        ((IDisposable)extenceInstance).Dispose();
                    return;
                }

                view.Dock = DockStyle.Fill;
                this.xtraTabPageTracking.Controls.Add(view);
                view.BringToFront();
                this.trackingView = view;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void ShowTrackingMessage(string message)
        {
            try
            {
                this.lblTrackingMessage.Text = message;
                this.lblTrackingMessage.Visible = true;
                this.lblTrackingMessage.BringToFront();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void DisposeTrackingView()
        {
            try
            {
                if (this.trackingView != null)
                {
                    Control view = this.trackingView;
                    this.trackingView = null;
                    this.xtraTabPageTracking.Controls.Remove(view);
                    view.Dispose();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        #endregion
    }
}
