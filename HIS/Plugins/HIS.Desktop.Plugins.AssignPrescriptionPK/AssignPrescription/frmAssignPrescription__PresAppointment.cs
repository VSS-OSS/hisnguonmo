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
using System;

namespace HIS.Desktop.Plugins.AssignPrescriptionPK.AssignPrescription
{
    public partial class frmAssignPrescription : HIS.Desktop.Utility.FormBase
    {
        private const int PRES_APPOINTMENT_DAY_MAX = 999;
        private const int PRES_APPOINTMENT_DAY_CONTROL_WIDTH_FIRST_IN_ROW = 55;
        private const int PRES_APPOINTMENT_DAY_CONTROL_WIDTH_IN_FULL_ROW = 34;

        private bool isSyncingPresAppointment = false;
        private int presAppointmentDayDesignTextWidth = 0;

        private void SetPresAppointmentDayLayout()
        {
            try
            {
                if (this.presAppointmentDayDesignTextWidth <= 0)
                {
                    this.presAppointmentDayDesignTextWidth = this.lciPresAppointmentDay.TextSize.Width;
                }

                bool isFirstInRow = this.lciForchkPreKidneyShift.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                int textWidth = isFirstInRow ? this.lciForchkPreKidneyShift.TextSize.Width : this.presAppointmentDayDesignTextWidth;
                int controlWidth = isFirstInRow ? PRES_APPOINTMENT_DAY_CONTROL_WIDTH_FIRST_IN_ROW : PRES_APPOINTMENT_DAY_CONTROL_WIDTH_IN_FULL_ROW;
                int itemWidth = textWidth
                    + this.lciPresAppointmentDay.TextToControlDistance
                    + controlWidth
                    + this.lciPresAppointmentDay.Padding.Width;
                int itemHeight = this.lciPresAppointmentTime.Size.Height;

                this.lciPresAppointmentDay.TextSize = new System.Drawing.Size(textWidth, this.lciPresAppointmentDay.TextSize.Height);
                this.lciPresAppointmentDay.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
                this.lciPresAppointmentDay.MinSize = new System.Drawing.Size(itemWidth, itemHeight);
                this.lciPresAppointmentDay.MaxSize = new System.Drawing.Size(itemWidth, itemHeight);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private DateTime? GetPresAppointmentBaseDate()
        {
            return this.GetPresAppointmentBaseDate(this.InstructionTime);
        }

        private DateTime? GetPresAppointmentBaseDate(long instructionTime)
        {
            DateTime? result = null;
            try
            {
                if (instructionTime > 0)
                {
                    DateTime? time = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(instructionTime);
                    if (time.HasValue)
                    {
                        result = time.Value.Date;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        private bool TryGetPresAppointmentDay(out int days)
        {
            days = 0;
            string text = (this.txtPresAppointmentDay.Text ?? "").Trim();
            return text.Length > 0
                && int.TryParse(text, out days)
                && days >= 0
                && days <= PRES_APPOINTMENT_DAY_MAX;
        }

        private bool HasPresAppointmentTime()
        {
            return this.dtPresAppointmentTime.EditValue != null
                && this.dtPresAppointmentTime.DateTime != DateTime.MinValue;
        }

        private void SetPresAppointmentTimeByDay(DateTime? baseDate)
        {
            if (this.isSyncingPresAppointment) return;
            try
            {
                this.isSyncingPresAppointment = true;
                int days;
                if (!this.TryGetPresAppointmentDay(out days))
                {
                    this.dtPresAppointmentTime.EditValue = null;
                }
                else if (baseDate.HasValue)
                {
                    this.dtPresAppointmentTime.EditValue = baseDate.Value.AddDays(days);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                this.isSyncingPresAppointment = false;
            }
        }

        private void SetPresAppointmentDayByTime(DateTime? baseDate)
        {
            if (this.isSyncingPresAppointment) return;
            try
            {
                this.isSyncingPresAppointment = true;
                string dayText = null;
                if (this.HasPresAppointmentTime() && baseDate.HasValue)
                {
                    int days = (this.dtPresAppointmentTime.DateTime.Date - baseDate.Value).Days;
                    if (days >= 0 && days <= PRES_APPOINTMENT_DAY_MAX)
                    {
                        dayText = days.ToString();
                    }
                }
                this.txtPresAppointmentDay.EditValue = dayText;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                this.isSyncingPresAppointment = false;
            }
        }

        private void SetPresAppointmentDayByInstructionTime(long instructionTime)
        {
            try
            {
                this.SetPresAppointmentDayByTime(this.GetPresAppointmentBaseDate(instructionTime));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void SyncPresAppointmentByInstructionTime()
        {
            try
            {
                int days;
                if (this.TryGetPresAppointmentDay(out days))
                {
                    this.SetPresAppointmentTimeByDay(this.GetPresAppointmentBaseDate());
                }
                else
                {
                    this.SetPresAppointmentDayByTime(this.GetPresAppointmentBaseDate());
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void txtPresAppointmentDay_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                this.SetPresAppointmentTimeByDay(this.GetPresAppointmentBaseDate());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void dtPresAppointmentTime_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                this.SetPresAppointmentDayByTime(this.GetPresAppointmentBaseDate());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
