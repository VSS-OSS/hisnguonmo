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
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using Inventec.Common.Adapter;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Right panels: patient information and additional requests of the focused row.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        /// <summary>Delay before loading the detail of the focused row, so moving through rows does not call the API for each row.</summary>
        private const int ROW_DETAIL_DELAY_MS = 300;

        private System.Windows.Forms.Timer timerRowDetail = null;
        private Dictionary<long, V_HIS_TREATMENT_4> treatmentCache = new Dictionary<long, V_HIS_TREATMENT_4>();

        private void ClearRowDetailCache()
        {
            try
            {
                treatmentCache.Clear();
                ClearAdditionCache();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Show at once what the row itself has, then load the rest (treatment, additional requests) after a short delay.
        /// </summary>
        private void RequestLoadRowDetail()
        {
            try
            {
                SereServRowADO row = GetFocusedRow();
                FillPatientInfoFromRow(row);
                if (timerRowDetail == null)
                {
                    timerRowDetail = new System.Windows.Forms.Timer();
                    timerRowDetail.Interval = ROW_DETAIL_DELAY_MS;
                    timerRowDetail.Tick += timerRowDetail_Tick;
                }
                timerRowDetail.Stop();
                timerRowDetail.Start();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void timerRowDetail_Tick(object sender, EventArgs e)
        {
            try
            {
                timerRowDetail.Stop();
                SereServRowADO row = GetFocusedRow();
                FillTreatmentInfo(row);
                FillAddition(row, false);
                LoadEmrDocumentOfRow(row);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void FillPatientInfoFromRow(SereServRowADO row)
        {
            L_HIS_SERVICE_REQ sr = row != null ? row.ServiceReq : null;
            lblInfoPatientName.Text = row != null ? row.TDL_PATIENT_NAME : "";
            lblInfoPatientCode.Text = row != null ? row.TDL_PATIENT_CODE : "";
            lblInfoGender.Text = row != null ? row.TDL_PATIENT_GENDER_NAME : "";
            lblInfoAge.Text = row != null ? row.AGE_DISPLAY : "";
            lblInfoStatus.Text = row != null ? row.ROW_STATUS_NAME : "";
            lblInfoDob.Text = (row != null && row.TDL_PATIENT_DOB > 0) ? Inventec.Common.DateTime.Convert.TimeNumberToDateString(row.TDL_PATIENT_DOB) : "";
            lblInfoPatientType.Text = row != null ? row.PATIENT_TYPE_NAME : "";
            lblInfoBloodType.Text = sr != null ? ((sr.TDL_PATIENT_BLOOD_ABO_CODE ?? "") + (sr.TDL_PATIENT_BLOOD_RH_CODE ?? "")) : "";
            lblInfoAddress.Text = sr != null ? sr.TDL_PATIENT_ADDRESS : "";
            lblInfoIcdMain.Text = sr != null ? JoinText(" - ", sr.ICD_CODE, sr.ICD_NAME) : "";
            lblInfoIcdSub.Text = sr != null ? JoinText(" - ", SpaceAfterSemicolon(sr.ICD_SUB_CODE), SpaceAfterSemicolon(sr.ICD_TEXT)) : "";
            lblInfoNote.Text = sr != null ? sr.NOTE : "";
            lblInfoHeinCard.Text = sr != null ? sr.TDL_HEIN_CARD_NUMBER : "";
            lblInfoInDepartment.Text = "";
            patientCardTag = row != null ? row.PATIENT_TAG : 0;
            patientCardHeinExpiry = null;
            FillExamInfo(sr);
            SetInfoToolTip();
            FitInfoLabels();
        }

        /// <summary>
        /// "A;B;C" to "A; B; C" so that a long ICD list can wrap.
        /// </summary>
        private string SpaceAfterSemicolon(string text)
        {
            if (String.IsNullOrEmpty(text)) return text;
            return String.Join("; ", text.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(o => o.Trim()));
        }

        /// <summary>
        /// The full text of every information label is also shown as its tooltip; the cards of the panel are rebuilt from the labels.
        /// </summary>
        private void SetInfoToolTip()
        {
            try
            {
                DevExpress.XtraEditors.LabelControl[] labels = new DevExpress.XtraEditors.LabelControl[] {
                    lblInfoPatientName, lblInfoPatientCode, lblInfoGender, lblInfoAge, lblInfoStatus, lblInfoBloodType, lblInfoDob,
                    lblInfoPatientType, lblInfoAddress, lblInfoInDepartment, lblInfoHeinCard, lblInfoIcdMain, lblInfoIcdSub, lblInfoNote,
                    lblInfoPhone, lblInfoExamEndType, lblInfoExamTreatmentEndType, lblInfoExamTreatmentResult, lblInfoTransferInMediOrg };
                foreach (DevExpress.XtraEditors.LabelControl label in labels)
                {
                    label.ToolTip = label.Text;
                }
                RefreshPatientCards();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private string JoinText(string separator, params string[] parts)
        {
            return String.Join(separator, parts.Where(o => !String.IsNullOrWhiteSpace(o)));
        }

        /// <summary>
        /// api/HisTreatment/GetView4: admission department, card expiry.
        /// </summary>
        private void FillTreatmentInfo(SereServRowADO row)
        {
            try
            {
                if (row == null || !row.TDL_TREATMENT_ID.HasValue) return;
                long treatmentId = row.TDL_TREATMENT_ID.Value;
                V_HIS_TREATMENT_4 treatment;
                if (!treatmentCache.TryGetValue(treatmentId, out treatment))
                {
                    CommonParam param = new CommonParam();
                    HisTreatmentView4Filter filter = new HisTreatmentView4Filter();
                    filter.ID = treatmentId;
                    List<V_HIS_TREATMENT_4> data = new BackendAdapter(param).Get<List<V_HIS_TREATMENT_4>>(
                        ExecuteRoomV2UriStore.HIS_TREATMENT_GET_VIEW4, ApiConsumers.MosConsumer, filter, param);
                    treatment = (data != null) ? data.FirstOrDefault() : null;
                    treatmentCache[treatmentId] = treatment;
                }
                if (treatment == null) return;
                lblInfoInDepartment.Text = treatment.HOPITALIZE_DEPARTMENT_NAME;
                if (isExamRoom) lblInfoTransferInMediOrg.Text = treatment.MEDI_ORG_NAME;
                // number and expiry of the card on two lines of the insurance card
                if (!String.IsNullOrEmpty(treatment.TDL_HEIN_CARD_NUMBER)) lblInfoHeinCard.Text = treatment.TDL_HEIN_CARD_NUMBER;
                patientCardHeinExpiry = treatment.TDL_HEIN_CARD_TO_TIME.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToDateString(treatment.TDL_HEIN_CARD_TO_TIME.Value) : null;
                SetInfoToolTip();
                FitInfoLabels();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// "Chi dinh": open the service assignment for the request of the focused row, then reload the panel.
        /// </summary>
        private void btnAddService_Click(object sender, EventArgs e)
        {
            try
            {
                SereServRowADO row = GetFocusedRow();
                L_HIS_SERVICE_REQ serviceReq = GetServiceReqOfFocusedRow(true);
                if (row == null || serviceReq == null) return;
                // instruction time = now, as btnAssignService_Click of the old screen
                long intructionTime = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now) ?? 0;
                HIS.Desktop.ADO.AssignServiceADO ado = new HIS.Desktop.ADO.AssignServiceADO(serviceReq.TREATMENT_ID, intructionTime, serviceReq.ID);
                List<object> listArgs = new List<object>();
                listArgs.Add(ado);
                HIS.Desktop.ModuleExt.PluginInstanceBehavior.ShowModule(ModuleLinkString.AssignService, GetRoomId(), GetRoomTypeId(), listArgs);
                FillAddition(row, true);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
