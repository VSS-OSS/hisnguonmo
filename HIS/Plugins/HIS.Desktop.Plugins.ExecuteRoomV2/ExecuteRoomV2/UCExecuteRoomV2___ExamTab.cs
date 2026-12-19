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
using System.Threading.Tasks;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// "Kham benh" tab of the "Chi dinh them" panel, as xtraTabPage2 of the old screen: shown only for an examination request;
    /// reason, history, examination, vital signs (HIS_DHST), diagnoses of the request. Loaded when the tab is shown.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private const string EXAM_TAB_TAG = "EXAM";
        /// <summary>Call of the examination detail of each request (running or finished), by request.</summary>
        private Dictionary<long, Task<List<ExamDetailADO>>> examCache = new Dictionary<long, Task<List<ExamDetailADO>>>();

        private void ClearExamCache()
        {
            try
            {
                examCache.Clear();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Examination detail of the request of the row, loaded without blocking the screen, shown when the row is still the focused one.</summary>
        private async void FillExamDetail(SereServRowADO row)
        {
            try
            {
                int version = rowDetailVersion;
                List<ExamDetailADO> data = null;
                if (row != null && row.SERVICE_REQ_ID.HasValue)
                {
                    long serviceReqId = row.SERVICE_REQ_ID.Value;
                    Task<List<ExamDetailADO>> task;
                    if (!examCache.TryGetValue(serviceReqId, out task) || task.IsFaulted || task.IsCanceled)
                    {
                        task = LoadExamDetailAsync(serviceReqId);
                        examCache[serviceReqId] = task;
                    }
                    if (!task.IsCompleted) BindExamDetail(null);
                    data = await task;
                    if (!IsCurrentRowDetail(version) || !EXAM_TAB_TAG.Equals(additionSelectedKey)) return;
                }
                BindExamDetail(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void BindExamDetail(List<ExamDetailADO> data)
        {
            try
            {
                FitExamLabelColumn();
                gridViewExam.BeginUpdate();
                try
                {
                    gridControlExam.DataSource = data ?? new List<ExamDetailADO>();
                }
                finally
                {
                    gridViewExam.EndUpdate();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// api/HisServiceReq/Get by ID, then api/HisDhst/Get by DHST_ID, as the old screen. The calls run on a worker thread;
        /// the lines are built after them on the thread that started the load (the UI thread).
        /// </summary>
        private async Task<List<ExamDetailADO>> LoadExamDetailAsync(long serviceReqId)
        {
            List<ExamDetailADO> result = new List<ExamDetailADO>();
            try
            {
                CommonParam param = new CommonParam();
                HisServiceReqFilter filter = new HisServiceReqFilter();
                filter.ID = serviceReqId;
                List<HIS_SERVICE_REQ> reqs = await GetListAsync<HIS_SERVICE_REQ>(ExecuteRoomV2UriStore.HIS_SERVICE_REQ_GET, filter, param);
                HIS_SERVICE_REQ req = reqs.FirstOrDefault();
                if (req == null) return result;

                HIS_DHST dhst = null;
                if (req.DHST_ID.HasValue && req.DHST_ID.Value > 0)
                {
                    HisDhstFilter dhstFilter = new HisDhstFilter();
                    dhstFilter.ID = req.DHST_ID.Value;
                    List<HIS_DHST> dhsts = await GetListAsync<HIS_DHST>(ExecuteRoomV2UriStore.HIS_DHST_GET, dhstFilter, param);
                    dhst = dhsts.FirstOrDefault();
                }
                if (dhst == null) dhst = new HIS_DHST();

                string perMinute = GetLang("ExamTab.UnitPerMinute");
                result.Add(new ExamDetailADO(GetLang("ExamTab.HospitalizationReason"), req.HOSPITALIZATION_REASON));
                result.Add(new ExamDetailADO(GetLang("ExamTab.PathologicalProcess"), req.PATHOLOGICAL_PROCESS));
                result.Add(new ExamDetailADO(GetLang("ExamTab.PathologicalHistory"), req.PATHOLOGICAL_HISTORY));
                result.Add(new ExamDetailADO(GetLang("ExamTab.FullExam"), req.FULL_EXAM));
                result.Add(new ExamDetailADO(GetLang("ExamTab.PartExam"), req.PART_EXAM));
                result.Add(new ExamDetailADO(GetLang("ExamTab.Pulse"), WithUnit(FormatNumber(dhst.PULSE), perMinute)));
                result.Add(new ExamDetailADO(GetLang("ExamTab.Temperature"), WithUnit(FormatNumber(dhst.TEMPERATURE), "oC")));
                string bloodPressure = (dhst.BLOOD_PRESSURE_MAX.HasValue || dhst.BLOOD_PRESSURE_MIN.HasValue)
                    ? FormatNumber(dhst.BLOOD_PRESSURE_MAX) + "/" + FormatNumber(dhst.BLOOD_PRESSURE_MIN) : "";
                result.Add(new ExamDetailADO(GetLang("ExamTab.BloodPressure"), WithUnit(bloodPressure, "mmHg")));
                result.Add(new ExamDetailADO(GetLang("ExamTab.BreathRate"), WithUnit(FormatNumber(dhst.BREATH_RATE), perMinute)));
                result.Add(new ExamDetailADO(GetLang("ExamTab.Weight"), WithUnit(FormatNumber(dhst.WEIGHT), "kg")));
                result.Add(new ExamDetailADO(GetLang("ExamTab.Height"), WithUnit(FormatNumber(dhst.HEIGHT), "cm")));
                string bmi = dhst.VIR_BMI.HasValue ? FormatNumber(dhst.VIR_BMI) + " (" + GetBmiClass(dhst.VIR_BMI.Value) + ")" : "";
                result.Add(new ExamDetailADO(GetLang("ExamTab.Bmi"), bmi));
                result.Add(new ExamDetailADO(GetLang("ExamTab.Subclinical"), req.SUBCLINICAL));
                result.Add(new ExamDetailADO(GetLang("ExamTab.ProvisionalDiagnosis"), req.PROVISIONAL_DIAGNOSIS));
                result.Add(new ExamDetailADO(GetLang("ExamTab.NextTreatmentInstruction"), JoinCodeName(req.NEXT_TREAT_INTR_CODE, req.NEXT_TREATMENT_INSTRUCTION)));
                result.Add(new ExamDetailADO(GetLang("ExamTab.Icd"), JoinCodeName(req.ICD_CODE, req.ICD_NAME)));
                result.Add(new ExamDetailADO(GetLang("ExamTab.IcdCause"), JoinCodeName(req.ICD_CAUSE_CODE, req.ICD_CAUSE_NAME)));
                result.Add(new ExamDetailADO(GetLang("ExamTab.IcdSub"), JoinCodeName(req.ICD_SUB_CODE, req.ICD_TEXT)));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private static string FormatNumber(decimal? value)
        {
            return value.HasValue ? value.Value.ToString("0.##") : "";
        }

        private static string FormatNumber(long? value)
        {
            return value.HasValue ? value.Value.ToString() : "";
        }

        private static string WithUnit(string value, string unit)
        {
            return String.IsNullOrEmpty(value) ? "" : value + " " + unit;
        }

        private static string JoinCodeName(string code, string name)
        {
            if (String.IsNullOrWhiteSpace(code)) return name;
            if (String.IsNullOrWhiteSpace(name)) return code;
            return code + " - " + name;
        }

        /// <summary>BMI classes of the old screen.</summary>
        private string GetBmiClass(decimal bmi)
        {
            if (bmi < 16) return GetLang("ExamTab.Bmi.Underweight3");
            if (bmi < 17) return GetLang("ExamTab.Bmi.Underweight2");
            if (bmi < 18.5m) return GetLang("ExamTab.Bmi.Underweight1");
            if (bmi < 25) return GetLang("ExamTab.Bmi.Normal");
            if (bmi < 30) return GetLang("ExamTab.Bmi.Overweight");
            if (bmi < 35) return GetLang("ExamTab.Bmi.Obese1");
            if (bmi < 40) return GetLang("ExamTab.Bmi.Obese2");
            return GetLang("ExamTab.Bmi.Obese3");
        }

        /// <summary>The caption column is as wide as the longest caption in the application font.</summary>
        private void FitExamLabelColumn()
        {
            try
            {
                string[] keys = { "ExamTab.HospitalizationReason", "ExamTab.PathologicalProcess", "ExamTab.PathologicalHistory", "ExamTab.FullExam",
                    "ExamTab.PartExam", "ExamTab.Subclinical", "ExamTab.ProvisionalDiagnosis", "ExamTab.NextTreatmentInstruction", "ExamTab.IcdCause" };
                System.Drawing.Font font = gridViewExam.Appearance.Row.Font ?? this.Font;
                int width = keys.Select(k => System.Windows.Forms.TextRenderer.MeasureText(GetLang(k), font).Width).Max();
                colExamLabel.Width = width + 12;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
