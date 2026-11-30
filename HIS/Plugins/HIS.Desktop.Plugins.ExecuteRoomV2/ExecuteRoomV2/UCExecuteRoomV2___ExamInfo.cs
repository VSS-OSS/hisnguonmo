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
using HIS.Desktop.LocalStorage.BackendData;
using MOS.EFMODEL.DataModels;
using System;
using System.Linq;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Examination lines of the patient panel, shown in an examination room only (V_HIS_EXECUTE_ROOM.IS_EXAM = 1):
    /// phone number, examination end ("TT xu tri") and, when the treatment ended at the examination,
    /// treatment end type, treatment result and transfer place.
    /// Copied from HIS.Desktop.Plugins.ExecuteRoom (UCExecuteRoom___Load.cs, LoadPatientFromServiceReq;
    /// UCExecuteRoom___ThreadLoad.cs, lbTransferInMediOrg; UCExecuteRoom.cs, LoadDefaultData).
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        /// <summary>The working room is an examination room.</summary>
        private bool isExamRoom = false;

        private void InitExamInfo()
        {
            try
            {
                V_HIS_EXECUTE_ROOM executeRoom = GetWorkingExecuteRoom();
                isExamRoom = executeRoom != null && executeRoom.IS_EXAM == 1;
                SetExamInfoVisibility(isExamRoom, false);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Phone and "TT xu tri" in an examination room; the three end lines only after "Ket thuc dieu tri".
        /// The lines are shown in the cards of the patient panel (the label lines stay hidden).
        /// </summary>
        private void SetExamInfoVisibility(bool showExam, bool showTreatmentEnd)
        {
            patientCardExam = showExam;
            patientCardTreatmentEnd = showExam && showTreatmentEnd;
            RefreshPatientCards();
        }

        /// <summary>Examination lines from the request of the row (the transfer place comes with the treatment).</summary>
        private void FillExamInfo(L_HIS_SERVICE_REQ sr)
        {
            try
            {
                lblInfoPhone.Text = "";
                lblInfoExamEndType.Text = "";
                lblInfoExamTreatmentEndType.Text = "";
                lblInfoExamTreatmentResult.Text = "";
                lblInfoTransferInMediOrg.Text = "";
                if (!isExamRoom)
                {
                    SetExamInfoVisibility(false, false);
                    return;
                }
                bool showTreatmentEnd = false;
                if (sr != null)
                {
                    lblInfoPhone.Text = !String.IsNullOrEmpty(sr.TDL_PATIENT_MOBILE) ? sr.TDL_PATIENT_MOBILE : (sr.TDL_PATIENT_PHONE ?? "");
                    if (sr.EXAM_END_TYPE.HasValue && sr.EXAM_END_TYPE.Value != 0)
                    {
                        switch ((ExamEndType)sr.EXAM_END_TYPE.Value)
                        {
                            case ExamEndType.AddExam:
                                lblInfoExamEndType.Text = GetLang("ExamEndType.AddExam");
                                break;
                            case ExamEndType.Hospitalize:
                                lblInfoExamEndType.Text = GetLang("ExamEndType.Hospitalize");
                                break;
                            case ExamEndType.EndTreatment:
                                lblInfoExamEndType.Text = GetLang("ExamEndType.EndTreatment");
                                showTreatmentEnd = true;
                                HIS_TREATMENT_END_TYPE endType = BackendDataWorker.Get<HIS_TREATMENT_END_TYPE>().FirstOrDefault(o => o.ID == sr.EXAM_TREATMENT_END_TYPE_ID);
                                HIS_TREATMENT_RESULT endResult = BackendDataWorker.Get<HIS_TREATMENT_RESULT>().FirstOrDefault(o => o.ID == sr.EXAM_TREATMENT_RESULT_ID);
                                lblInfoExamTreatmentEndType.Text = endType != null ? endType.TREATMENT_END_TYPE_NAME : "";
                                lblInfoExamTreatmentResult.Text = endResult != null ? endResult.TREATMENT_RESULT_NAME : "";
                                break;
                            case ExamEndType.EndExam:
                                lblInfoExamEndType.Text = GetLang("ExamEndType.EndExam");
                                break;
                        }
                    }
                }
                SetExamInfoVisibility(true, showTreatmentEnd);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
