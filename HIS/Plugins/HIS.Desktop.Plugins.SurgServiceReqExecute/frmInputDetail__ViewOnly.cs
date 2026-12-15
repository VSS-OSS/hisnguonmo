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
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using System;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.SurgServiceReqExecute
{
    public partial class frmInputDetail : Form
    {
        /// <summary>
        /// TN-161: true when the service was cancelled by "Swap service": the detail is shown but cannot be changed.
        /// </summary>
        public bool IsViewOnly { get; set; }

        /// <summary>
        /// Called at the end of frmInputDetail_Load, after data has been filled in.
        /// </summary>
        private void SetViewOnlyMode()
        {
            try
            {
                if (!this.IsViewOnly)
                    return;
                Inventec.Common.Logging.LogSystem.Debug("TN-161: frmInputDetail mo che do chi xem. SERE_SERV_ID=" + (this.sereServ != null ? this.sereServ.ID : 0));
                LockControlsForViewOnly(this.Controls);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void LockControlsForViewOnly(Control.ControlCollection controls)
        {
            try
            {
                foreach (Control control in controls)
                {
                    if (control is BaseEdit)
                    {
                        BaseEdit edit = (BaseEdit)control;
                        edit.Properties.ReadOnly = true;
                        RepositoryItemButtonEdit buttonProperties = edit.Properties as RepositoryItemButtonEdit;
                        if (buttonProperties != null)
                        {
                            foreach (EditorButton button in buttonProperties.Buttons)
                                button.Enabled = false;
                        }
                    }
                    else if (control is SimpleButton)
                    {
                        control.Enabled = false;
                    }
                    else if (control is GridControl)
                    {
                        foreach (BaseView view in ((GridControl)control).Views)
                        {
                            ColumnView columnView = view as ColumnView;
                            if (columnView != null)
                                columnView.OptionsBehavior.Editable = false;
                        }
                    }

                    if (control.HasChildren)
                        LockControlsForViewOnly(control.Controls);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
