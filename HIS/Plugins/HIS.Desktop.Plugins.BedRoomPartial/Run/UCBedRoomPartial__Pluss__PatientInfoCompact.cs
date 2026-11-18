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
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using Inventec.Desktop.Common.LanguageManager;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.BedRoomPartial
{
    /// <summary>
    /// Task 57970 (NTP) - "Thông tin bệnh nhân" block made compact like the web ward-round screen:
    /// rows are 20px high instead of 24px, and a "Thu gọn / Mở rộng" button in the group caption keeps
    /// only the first rows (code, name, birth date, gender / patient type, card / address, main ICD).
    /// Collapsed by default; the user's choice is remembered with ControlStateWorker.
    /// </summary>
    public partial class UCBedRoomPartial
    {
        const int PATIENT_INFO_ROW_HEIGHT = 20;
        /// <summary>Row height of the designer layout, used to find the row of each item.</summary>
        const int PATIENT_INFO_DESIGN_ROW_HEIGHT = 24;
        /// <summary>Rows kept when collapsed: 0 code/name/birth/gender, 1 patient type/card, 2 address/main ICD.</summary>
        const int PATIENT_INFO_COLLAPSED_ROWS = 3;
        const string PATIENT_INFO_STATE_KEY = "btnPatientInfoToggle";
        /// <summary>ControlState values; no value / other = collapsed (default)</summary>
        const string PATIENT_INFO_STATE_COLLAPSED = "1";
        const string PATIENT_INFO_STATE_EXPANDED = "0";
        const string LANG_KEY__PATIENT_INFO_COLLAPSE = "UCBedRoomPartial.PatientInfo.Collapse";
        const string LANG_KEY__PATIENT_INFO_EXPAND = "UCBedRoomPartial.PatientInfo.Expand";

        SimpleButton btnPatientInfoToggle;
        Dictionary<BaseLayoutItem, int> patientInfoItemRows;
        Dictionary<BaseLayoutItem, LayoutVisibility> patientInfoItemVisibility;
        int patientInfoRowCount;
        int patientInfoChromeHeight;
        bool isPatientInfoCollapsed;

        /// <summary>Called in Load after InitControlState (needs currentControlStateRDO).</summary>
        private void InitPatientInfoCompact()
        {
            try
            {
                this.patientInfoItemRows = new Dictionary<BaseLayoutItem, int>();
                this.patientInfoItemVisibility = new Dictionary<BaseLayoutItem, LayoutVisibility>();
                this.patientInfoChromeHeight = this.groupBoxPatientInfo.Height - this.layoutControl5.Height;

                this.layoutControl5.BeginUpdate();
                try
                {
                    foreach (BaseLayoutItem item in this.layoutControlGroup4.Items)
                    {
                        if (item == this.layoutControlItem27)
                            continue; // avatar spans every row
                        int row = item.Location.Y / PATIENT_INFO_DESIGN_ROW_HEIGHT;
                        this.patientInfoItemRows[item] = row;
                        this.patientInfoItemVisibility[item] = item.Visibility;
                        this.patientInfoRowCount = Math.Max(this.patientInfoRowCount, row + 1);

                        // LayoutControlItem also covers EmptySpaceItem
                        LayoutControlItem lci = item as LayoutControlItem;
                        if (lci == null)
                            continue;
                        lci.SizeConstraintsType = SizeConstraintsType.Custom;
                        lci.MinSize = new Size(Math.Max(lci.MinSize.Width, 1), PATIENT_INFO_ROW_HEIGHT);
                        lci.MaxSize = new Size(0, PATIENT_INFO_ROW_HEIGHT);
                    }
                    this.patientInfoItemVisibility[this.layoutControlItem27] = this.layoutControlItem27.Visibility;
                }
                finally
                {
                    this.layoutControl5.EndUpdate();
                }

                // Long secondary ICD text: "…" at the end, full text in the tooltip
                this.lblIcdText.AutoEllipsis = true;
                this.lblIcdText.TextChanged += this.lblIcdText_TextChanged;

                this.CreatePatientInfoToggleButton();
                this.isPatientInfoCollapsed = this.GetPatientInfoCollapsedState();
                this.ApplyPatientInfoState();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void lblIcdText_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.lblIcdText.ToolTip = this.lblIcdText.Text;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void CreatePatientInfoToggleButton()
        {
            try
            {
                this.btnPatientInfoToggle = new SimpleButton();
                this.btnPatientInfoToggle.Name = PATIENT_INFO_STATE_KEY;
                this.btnPatientInfoToggle.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
                this.btnPatientInfoToggle.AllowFocus = false;
                this.btnPatientInfoToggle.Appearance.ForeColor = Color.FromArgb(37, 99, 235);
                this.btnPatientInfoToggle.Appearance.Options.UseForeColor = true;
                this.btnPatientInfoToggle.Size = new Size(90, 17);
                this.btnPatientInfoToggle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                this.btnPatientInfoToggle.Location = new Point(this.groupBoxPatientInfo.ClientSize.Width - this.btnPatientInfoToggle.Width - 6, 0);
                this.btnPatientInfoToggle.Click += this.btnPatientInfoToggle_Click;
                this.groupBoxPatientInfo.Controls.Add(this.btnPatientInfoToggle);
                this.btnPatientInfoToggle.BringToFront();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void btnPatientInfoToggle_Click(object sender, EventArgs e)
        {
            try
            {
                this.isPatientInfoCollapsed = !this.isPatientInfoCollapsed;
                this.ApplyPatientInfoState();
                this.SavePatientInfoCollapsedState();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Shows / hides the rows after the first ones and fits the block height to the visible rows.</summary>
        private void ApplyPatientInfoState()
        {
            try
            {
                if (this.patientInfoItemRows == null)
                    return;
                bool collapsed = this.isPatientInfoCollapsed;
                int visibleRows = collapsed ? Math.Min(PATIENT_INFO_COLLAPSED_ROWS, this.patientInfoRowCount) : this.patientInfoRowCount;

                this.layoutControl3.BeginUpdate();
                this.layoutControl5.BeginUpdate();
                try
                {
                    foreach (var pair in this.patientInfoItemRows)
                    {
                        LayoutVisibility visibility = collapsed && pair.Value >= PATIENT_INFO_COLLAPSED_ROWS
                            ? LayoutVisibility.Never
                            : this.patientInfoItemVisibility[pair.Key];
                        if (pair.Key.Visibility != visibility)
                            pair.Key.Visibility = visibility;
                    }
                    LayoutVisibility avatarVisibility = collapsed ? LayoutVisibility.Never : this.patientInfoItemVisibility[this.layoutControlItem27];
                    if (this.layoutControlItem27.Visibility != avatarVisibility)
                        this.layoutControlItem27.Visibility = avatarVisibility;

                    int height = this.patientInfoChromeHeight + visibleRows * PATIENT_INFO_ROW_HEIGHT
                        + this.layoutControlItem4.Padding.Top + this.layoutControlItem4.Padding.Bottom + 2;
                    this.layoutControlItem4.SizeConstraintsType = SizeConstraintsType.Custom;
                    this.layoutControlItem4.MinSize = new Size(24, height);
                    this.layoutControlItem4.MaxSize = new Size(0, height);
                }
                finally
                {
                    this.layoutControl5.EndUpdate();
                    this.layoutControl3.EndUpdate();
                }

                if (this.btnPatientInfoToggle != null)
                {
                    this.btnPatientInfoToggle.Text = Inventec.Common.Resource.Get.Value(
                        collapsed ? LANG_KEY__PATIENT_INFO_EXPAND : LANG_KEY__PATIENT_INFO_COLLAPSE,
                        Resources.ResourceLanguageManager.LanguageResource,
                        LanguageManager.GetCulture());
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private bool GetPatientInfoCollapsedState()
        {
            try
            {
                var state = this.currentControlStateRDO != null
                    ? this.currentControlStateRDO.FirstOrDefault(o => o.KEY == PATIENT_INFO_STATE_KEY && o.MODULE_LINK == ModuleLinkName)
                    : null;
                // collapsed by default: only an explicit "0" (user expanded it) keeps the block open
                return state == null || state.VALUE != PATIENT_INFO_STATE_EXPANDED;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return true;
        }

        private void SavePatientInfoCollapsedState()
        {
            try
            {
                if (this.controlStateWorker == null)
                    return;
                if (this.currentControlStateRDO == null)
                    this.currentControlStateRDO = new List<HIS.Desktop.Library.CacheClient.ControlStateRDO>();
                var state = this.currentControlStateRDO.FirstOrDefault(o => o.KEY == PATIENT_INFO_STATE_KEY && o.MODULE_LINK == ModuleLinkName);
                if (state == null)
                {
                    state = new HIS.Desktop.Library.CacheClient.ControlStateRDO();
                    state.KEY = PATIENT_INFO_STATE_KEY;
                    state.MODULE_LINK = ModuleLinkName;
                    this.currentControlStateRDO.Add(state);
                }
                state.VALUE = this.isPatientInfoCollapsed ? PATIENT_INFO_STATE_COLLAPSED : PATIENT_INFO_STATE_EXPANDED;
                this.controlStateWorker.SetData(this.currentControlStateRDO);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
