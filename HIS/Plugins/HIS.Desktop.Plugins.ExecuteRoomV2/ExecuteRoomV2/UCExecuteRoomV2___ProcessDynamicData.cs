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
    /// Service request sent to the execute modules (api/HisServiceReq/GetViewDynamic with the columns they use).
    /// Copied from HIS.Desktop.Plugins.ExecuteRoom\UCExecuteRoom___Load.cs (GetDynamicData).
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private const string HIS_SERVICE_REQ_GET_VIEW_DYNAMIC = "api/HisServiceReq/GetViewDynamic";

        private V_HIS_SERVICE_REQ GetDynamicData(L_HIS_SERVICE_REQ serviceReqInput)
        {
            V_HIS_SERVICE_REQ result = null;
            try
            {
                HisServiceReqViewFilter filter = new HisServiceReqViewFilter();
                filter.ColumnParams = new List<string>();
                filter.ColumnParams.Add("DHST_ID");
                filter.ColumnParams.Add("EXECUTE_LOGINNAME");
                filter.ColumnParams.Add("EXECUTE_ROOM_ID");
                filter.ColumnParams.Add("ID");
                filter.ColumnParams.Add("INTRUCTION_TIME");
                filter.ColumnParams.Add("START_TIME");
                filter.ColumnParams.Add("IS_EMERGENCY");
                filter.ColumnParams.Add("IS_NO_EXECUTE");
                filter.ColumnParams.Add("IS_WAIT_CHILD");
                filter.ColumnParams.Add("NUM_ORDER");
                filter.ColumnParams.Add("PARENT_ID");
                filter.ColumnParams.Add("PRIORITY");
                filter.ColumnParams.Add("REQUEST_DEPARTMENT_ID");
                filter.ColumnParams.Add("REQUEST_ROOM_ID");
                filter.ColumnParams.Add("SERVICE_REQ_CODE");
                filter.ColumnParams.Add("SERVICE_REQ_STT_ID");
                filter.ColumnParams.Add("SERVICE_REQ_TYPE_ID");
                filter.ColumnParams.Add("TDL_HEIN_CARD_NUMBER");
                filter.ColumnParams.Add("TDL_PATIENT_ADDRESS");
                filter.ColumnParams.Add("TDL_PATIENT_AVATAR_URL");
                filter.ColumnParams.Add("TDL_PATIENT_CODE");
                filter.ColumnParams.Add("TDL_PATIENT_DOB");
                filter.ColumnParams.Add("TDL_PATIENT_GENDER_NAME");
                filter.ColumnParams.Add("TDL_PATIENT_NAME");
                filter.ColumnParams.Add("TDL_PATIENT_GENDER_ID");
                filter.ColumnParams.Add("TDL_PATIENT_ID");
                filter.ColumnParams.Add("TDL_TREATMENT_CODE");
                filter.ColumnParams.Add("TDL_TREATMENT_TYPE_ID");
                filter.ColumnParams.Add("TREATMENT_ID");
                filter.ColumnParams.Add("IS_MAIN_EXAM");
                filter.ColumnParams.Add("HEALTH_EXAM_RANK_ID");
                filter.ColumnParams.Add("ICD_CODE");
                filter.ColumnParams.Add("ICD_NAME");
                filter.ColumnParams.Add("ICD_CAUSE_CODE");
                filter.ColumnParams.Add("ICD_CAUSE_NAME");
                filter.ColumnParams.Add("ICD_SUB_CODE");
                filter.ColumnParams.Add("ICD_TEXT");
                filter.ColumnParams.Add("NEXT_TREAT_INTR_CODE");
                filter.ColumnParams.Add("HOSPITALIZATION_REASON");
                filter.ColumnParams.Add("SICK_DAY");
                filter.ColumnParams.Add("SICK_HOUR");
                filter.ColumnParams.Add("HISTORY_ALLERGY");
                filter.ColumnParams.Add("IS_HISTORY_ALLERGY_RELATED");
                filter.ColumnParams.Add("IS_HISTORY_RELATED");
                filter.ColumnParams.Add("IS_HISTORY_FAMILY_RELATED");
                filter.ColumnParams.Add("IS_FULL_EXAM_ABNORMAL");
                filter.ColumnParams.Add("IS_PART_EXAM_ABNORMAL");
                filter.ColumnParams.Add("EXECUTED_SERVICES");
                filter.ColumnParams.Add("SPECIALIST_NOTE");
                filter.ColumnParams.Add("PATHOLOGICAL_PROCESS");
                filter.ColumnParams.Add("SUBCLINICAL");
                filter.ColumnParams.Add("TREATMENT_INSTRUCTION");
                filter.ColumnParams.Add("NOTE");
                filter.ColumnParams.Add("PROVISIONAL_DIAGNOSIS");
                filter.ColumnParams.Add("PATHOLOGICAL_HISTORY_FAMILY");
                filter.ColumnParams.Add("PATHOLOGICAL_HISTORY");
                filter.ColumnParams.Add("EXECUTE_DEPARTMENT_ID");
                filter.ColumnParams.Add("FINISH_TIME");
                filter.ColumnParams.Add("IS_NOT_USE_BHYT");
                filter.ColumnParams.Add("APPOINTMENT_TIME");
                filter.ColumnParams.Add("APPOINTMENT_DESC");

                filter.ColumnParams.Add("TRADITIONAL_ICD_CODE");
                filter.ColumnParams.Add("TRADITIONAL_ICD_NAME");
                filter.ColumnParams.Add("TRADITIONAL_ICD_SUB_CODE");
                filter.ColumnParams.Add("TRADITIONAL_ICD_TEXT");
                // Examination columns are only asked for an examination request, to keep the parameter short
                if (serviceReqInput.EXE_SERVICE_MODULE_ID == IMSys.DbConfig.HIS_RS.HIS_EXE_SERVICE_MODULE.ID__KHAM)
                {
                    filter.ColumnParams.Add("FULL_EXAM");
                    filter.ColumnParams.Add("PART_EXAM");
                    filter.ColumnParams.Add("PART_EXAM_CIRCULATION");
                    filter.ColumnParams.Add("PART_EXAM_RESPIRATORY");
                    filter.ColumnParams.Add("PART_EXAM_DIGESTION");
                    filter.ColumnParams.Add("PART_EXAM_KIDNEY_UROLOGY");
                    filter.ColumnParams.Add("PART_EXAM_MENTAL");
                    filter.ColumnParams.Add("PART_EXAM_NUTRITION");
                    filter.ColumnParams.Add("PART_EXAM_MOTION");
                    filter.ColumnParams.Add("PART_EXAM_OBSTETRIC");
                    filter.ColumnParams.Add("PART_EXAM_NEUROLOGICAL");
                    filter.ColumnParams.Add("PART_EXAM_MUSCLE_BONE");
                    filter.ColumnParams.Add("PART_EXAM_EAR");
                    filter.ColumnParams.Add("PART_EXAM_NOSE");
                    filter.ColumnParams.Add("PART_EXAM_THROAT");
                    filter.ColumnParams.Add("PART_EXAM_STOMATOLOGY");
                    filter.ColumnParams.Add("PART_EXAM_EYE");
                    filter.ColumnParams.Add("PART_EXAM_EYE_TENSION_LEFT");
                    filter.ColumnParams.Add("PART_EXAM_EYE_TENSION_RIGHT");
                    filter.ColumnParams.Add("PART_EXAM_EYESIGHT_LEFT");
                    filter.ColumnParams.Add("PART_EXAM_EYESIGHT_RIGHT");
                    filter.ColumnParams.Add("PART_EXAM_EYESIGHT_GLASS_LEFT");
                    filter.ColumnParams.Add("PART_EXAM_EYESIGHT_GLASS_RIGHT");
                    filter.ColumnParams.Add("PART_EXAM_OEND");
                    filter.ColumnParams.Add("PART_EXAM_DERMATOLOGY");
                    filter.ColumnParams.Add("PART_EXAM_EAR_RIGHT_NORMAL");
                    filter.ColumnParams.Add("PART_EXAM_EAR_RIGHT_WHISPER");
                    filter.ColumnParams.Add("PART_EXAM_EAR_LEFT_NORMAL");
                    filter.ColumnParams.Add("PART_EXAM_EAR_LEFT_WHISPER");
                    filter.ColumnParams.Add("PART_EXAM_UPPER_JAW");
                    filter.ColumnParams.Add("PART_EXAM_LOWER_JAW");
                    filter.ColumnParams.Add("PART_EXAM_HORIZONTAL_SIGHT");
                    filter.ColumnParams.Add("PART_EXAM_VERTICAL_SIGHT");
                    filter.ColumnParams.Add("PART_EXAM_EYE_BLIND_COLOR");
                    filter.ColumnParams.Add("PART_EXAM_HOLE_GLASS_LEFT");
                    filter.ColumnParams.Add("PART_EXAM_HOLE_GLASS_RIGHT");

                    filter.ColumnParams.Add("PART_EXAM_EYE_TENSION");
                    filter.ColumnParams.Add("PART_EXAM_EYE_ST_PLUS");
                    filter.ColumnParams.Add("PART_EXAM_EYE_ST_MINUS");
                    filter.ColumnParams.Add("PART_EXAM_EYE_COUNT_FINGER");
                    filter.ColumnParams.Add("PART_EYE_GLASS_OLD_SPH_LEFT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_OLD_SPH_RIGHT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_OLD_CYL_LEFT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_OLD_CYL_RIGHT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_OLD_AXE_LEFT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_OLD_AXE_RIGHT");
                    filter.ColumnParams.Add("PART_EYESIGHT_GLASS_OLD_LEFT");
                    filter.ColumnParams.Add("PART_EYESIGHT_GLASS_OLD_RIGHT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_OLD_KCDT_LEFT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_OLD_KCDT_RIGHT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_OLD_ADD_LEFT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_OLD_ADD_RIGHT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_SPH_LEFT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_SPH_RIGHT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_CYL_LEFT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_CYL_RIGHT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_AXE_LEFT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_AXE_RIGHT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_KCDT_LEFT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_KCDT_RIGHT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_ADD_LEFT");
                    filter.ColumnParams.Add("PART_EYE_GLASS_ADD_RIGHT");
                    if (HisConfigCFG.isDisablePartExamByExecutor)
                    {
                        filter.ColumnParams.Add("PAEX_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_CIRC_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_RESP_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_DIGE_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_KIDN_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_NEUR_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_MUSC_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_ENT_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_STOM_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_EYE_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_OEND_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_MENT_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_NUTR_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_MOTI_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_OBST_LOGINNAME");
                        filter.ColumnParams.Add("PAEX_DERM_LOGINNAME");
                    }
                    if (HisConfigCFG.AutoFinishAfterUnfinish == "1")
                    {
                        filter.ColumnParams.Add("IS_AUTO_FINISHED");
                    }
                }
                else
                {
                    filter.ColumnParams.Add("JSON_PRINT_ID");
                    filter.ColumnParams.Add("PTTT_APPROVAL_STT_ID");
                    filter.ColumnParams.Add("EKIP_PLAN_ID");
                    filter.ColumnParams.Add("RESULT_APPROVER_LOGINNAME");
                    filter.ColumnParams.Add("RESULT_APPROVER_USERNAME");
                }
                filter.ColumnParams.Add("TDL_SERVICE_IDS");
                filter.ID = serviceReqInput.ID;
                var results = new BackendAdapter(new CommonParam()).Get<List<V_HIS_SERVICE_REQ>>(HIS_SERVICE_REQ_GET_VIEW_DYNAMIC, ApiConsumers.MosConsumer, filter, null);
                if (results != null && results.Count > 0)
                {
                    result = results.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }
    }
}
