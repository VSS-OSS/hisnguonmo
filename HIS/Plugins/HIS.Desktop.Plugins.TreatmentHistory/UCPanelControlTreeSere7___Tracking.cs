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
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Plugins.TreatmentHistory.ADO;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.LanguageManager;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.TreatmentHistory
{
    /// <summary>
    /// "Tracking" tab of the detail tabs (inpatient treatment progress): tracking sheets of the selected treatment,
    /// ordered by TRACKING_TIME ascending (read top-down). Built at runtime, Designer is not touched.
    /// Lazy load: the API is called only when the tab is selected.
    /// </summary>
    public partial class UCPanelControlTreeSere7 : UserControl
    {
        #region Declare Tracking

        private XtraTabPage xtraTabPageTracking;
        private GridControl gridControlTracking;
        private GridView gridViewTracking;
        private RepositoryItemMemoEdit repositoryItemMemoTracking;

        /// <summary>Treatment shown in the tracking tab, 0 = no treatment selected.</summary>
        private long trackingTreatmentId;
        private bool isTrackingLoaded;

        #endregion

        #region Init

        private void InitTrackingTab()
        {
            try
            {
                this.tabSereServ.SuspendLayout();

                this.repositoryItemMemoTracking = new RepositoryItemMemoEdit();
                this.repositoryItemMemoTracking.WordWrap = true;
                this.repositoryItemMemoTracking.ReadOnly = true;

                this.gridControlTracking = new GridControl();
                this.gridControlTracking.Name = "gridControlTracking";
                this.gridControlTracking.Dock = DockStyle.Fill;
                this.gridViewTracking = new GridView(this.gridControlTracking);
                this.gridViewTracking.Name = "gridViewTracking";
                this.gridControlTracking.MainView = this.gridViewTracking;
                this.gridControlTracking.RepositoryItems.Add(this.repositoryItemMemoTracking);

                this.gridViewTracking.OptionsBehavior.Editable = false;
                this.gridViewTracking.OptionsView.ShowGroupPanel = false;
                this.gridViewTracking.OptionsView.ShowIndicator = false;
                this.gridViewTracking.OptionsView.RowAutoHeight = true;
                this.gridViewTracking.OptionsView.ColumnAutoWidth = true;
                this.gridViewTracking.OptionsCustomization.AllowSort = false;
                this.gridViewTracking.OptionsCustomization.AllowFilter = false;
                this.gridViewTracking.CustomDrawEmptyForeground += new DevExpress.XtraGrid.Views.Base.CustomDrawEventHandler(this.gridViewTracking_CustomDrawEmptyForeground);

                int index = 0;
                AddTrackingColumn("TRACKING_TIME_STR", "UCPanelControlTreeSere7.gridColTrackingTime.Caption", 110, false, index++);
                AddTrackingColumn("DEPARTMENT_NAME", "UCPanelControlTreeSere7.gridColTrackingDepartment.Caption", 130, true, index++);
                AddTrackingColumn("ICD_DISPLAY", "UCPanelControlTreeSere7.gridColTrackingIcd.Caption", 170, true, index++);
                AddTrackingColumn("CONTENT", "UCPanelControlTreeSere7.gridColTrackingContent.Caption", 300, true, index++);
                AddTrackingColumn("MEDICAL_INSTRUCTION", "UCPanelControlTreeSere7.gridColTrackingMedicalInstruction.Caption", 250, true, index++);
                AddTrackingColumn("SUBCLINICAL_PROCESSES", "UCPanelControlTreeSere7.gridColTrackingSubclinical.Caption", 200, true, index++);
                AddTrackingColumn("CARE_INSTRUCTION", "UCPanelControlTreeSere7.gridColTrackingCare.Caption", 150, true, index++);

                this.xtraTabPageTracking = new XtraTabPage();
                this.xtraTabPageTracking.Name = "xtraTabPageTracking";
                this.xtraTabPageTracking.Text = GetTrackingLanguage("UCPanelControlTreeSere7.xtraTabPageTracking.Text");
                this.xtraTabPageTracking.Controls.Add(this.gridControlTracking);
                this.tabSereServ.TabPages.Add(this.xtraTabPageTracking);
                this.tabSereServ.SelectedPageChanged += new TabPageChangedEventHandler(this.tabSereServ_SelectedPageChanged_Tracking);

                this.tabSereServ.ResumeLayout(false);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void AddTrackingColumn(string fieldName, string captionKey, int width, bool isMemo, int visibleIndex)
        {
            try
            {
                GridColumn column = new GridColumn();
                column.FieldName = fieldName;
                column.Caption = GetTrackingLanguage(captionKey);
                column.Width = width;
                column.OptionsColumn.AllowEdit = false;
                if (isMemo)
                {
                    column.ColumnEdit = this.repositoryItemMemoTracking;
                }
                column.Visible = true;
                column.VisibleIndex = visibleIndex;
                this.gridViewTracking.Columns.Add(column);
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
        /// Sets the treatment shown in the "Tracking" tab. Data is loaded right away only when the tab is selected,
        /// otherwise the first time the tab is opened.
        /// </summary>
        public void SetTreatment(long treatmentId)
        {
            try
            {
                if (this.gridControlTracking == null)
                    return;

                this.trackingTreatmentId = treatmentId;
                this.isTrackingLoaded = false;
                this.gridControlTracking.BeginUpdate();
                this.gridControlTracking.DataSource = null;
                this.gridControlTracking.EndUpdate();

                if (this.tabSereServ.SelectedTabPage == this.xtraTabPageTracking)
                    LoadTracking();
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
                if (e.Page == this.xtraTabPageTracking && !this.isTrackingLoaded)
                    LoadTracking();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void gridViewTracking_CustomDrawEmptyForeground(object sender, DevExpress.XtraGrid.Views.Base.CustomDrawEventArgs e)
        {
            try
            {
                if (this.gridViewTracking.RowCount > 0)
                    return;

                string message = null;
                if (this.trackingTreatmentId <= 0)
                    message = GetTrackingLanguage("UCPanelControlTreeSere7.Tracking.NoTreatment");
                else if (this.isTrackingLoaded)
                    message = GetTrackingLanguage("UCPanelControlTreeSere7.Tracking.NoData");

                if (String.IsNullOrEmpty(message))
                    return;

                using (StringFormat format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Near;
                    RectangleF bounds = new RectangleF(e.Bounds.X, e.Bounds.Y + 20, e.Bounds.Width, 40);
                    e.Graphics.DrawString(message, e.Appearance.Font, Brushes.Gray, bounds, format);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        #endregion

        #region Load

        private void LoadTracking()
        {
            try
            {
                this.isTrackingLoaded = true;
                List<TrackingADO> trackingADOs = new List<TrackingADO>();
                if (this.trackingTreatmentId > 0)
                {
                    WaitingManager.Show();
                    CommonParam param = new CommonParam();
                    HisTrackingFilter filter = new HisTrackingFilter();
                    filter.TREATMENT_ID = this.trackingTreatmentId;
                    filter.ORDER_FIELD = "TRACKING_TIME";
                    filter.ORDER_DIRECTION = "ASC";
                    List<HIS_TRACKING> trackings = new BackendAdapter(param).Get<List<HIS_TRACKING>>(HisRequestUriStore.HIS_TRACKING_GET, ApiConsumers.MosConsumer, filter, param);
                    if (trackings != null && trackings.Any())
                    {
                        Dictionary<long, string> departmentNames = BackendDataWorker.Get<HIS_DEPARTMENT>()
                            .GroupBy(o => o.ID)
                            .ToDictionary(o => o.Key, o => o.First().DEPARTMENT_NAME);
                        foreach (HIS_TRACKING tracking in trackings.OrderBy(o => o.TRACKING_TIME).ThenBy(o => o.ID))
                        {
                            TrackingADO ado = new TrackingADO(tracking);
                            ado.TRACKING_TIME_STR = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(tracking.TRACKING_TIME);
                            string departmentName = null;
                            if (tracking.DEPARTMENT_ID.HasValue && departmentNames.TryGetValue(tracking.DEPARTMENT_ID.Value, out departmentName))
                                ado.DEPARTMENT_NAME = departmentName;
                            ado.ICD_DISPLAY = GetTrackingIcdDisplay(tracking);
                            trackingADOs.Add(ado);
                        }
                    }
                    WaitingManager.Hide();
                }

                this.gridControlTracking.BeginUpdate();
                this.gridControlTracking.DataSource = trackingADOs;
                this.gridControlTracking.EndUpdate();
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private string GetTrackingIcdDisplay(HIS_TRACKING tracking)
        {
            string result = null;
            try
            {
                if (!String.IsNullOrWhiteSpace(tracking.ICD_CODE))
                    result = String.IsNullOrWhiteSpace(tracking.ICD_NAME) ? tracking.ICD_CODE : tracking.ICD_CODE + " - " + tracking.ICD_NAME;
                if (!String.IsNullOrWhiteSpace(tracking.ICD_TEXT))
                    result = String.IsNullOrEmpty(result) ? tracking.ICD_TEXT : result + Environment.NewLine + tracking.ICD_TEXT;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        #endregion
    }
}
