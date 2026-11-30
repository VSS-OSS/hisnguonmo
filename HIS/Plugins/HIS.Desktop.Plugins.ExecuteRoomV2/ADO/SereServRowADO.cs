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
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ADO
{
    /// <summary>
    /// One grid row of the "Phong chan doan hinh anh" screen: one service (HIS_SERE_SERV).
    /// Inherits V_HIS_SERE_SERV_GPBL and adds the data joined on the client
    /// (service request, price, ext, secretary) plus the pre-computed display texts.
    /// All display fields are computed BEFORE binding, never in grid events.
    /// </summary>
    public class SereServRowADO : V_HIS_SERE_SERV_GPBL
    {
        #region Service request (api/HisServiceReq/GetLView + api/HisServiceReq/Get)
        /// <summary>Service request of this row. Rows of one request share the same object.</summary>
        public L_HIS_SERVICE_REQ ServiceReq { get; set; }
        /// <summary>HIS_SERVICE_REQ.NUM_ORDER.</summary>
        public long? NUM_ORDER { get; set; }
        public string NUM_ORDER_DISPLAY { get; set; }
        /// <summary>HIS_SERVICE_REQ.CALL_COUNT.</summary>
        public long? CALL_COUNT { get; set; }
        /// <summary>Current status of the service request (HIS_SERVICE_REQ_STT).</summary>
        public long REQ_STT_ID { get; set; }
        public long? PRIORITY { get; set; }
        public decimal? ORDER_TIME { get; set; }
        public long INTRUCTION_DATE { get; set; }
        public string SECRETARY_LOGINNAME { get; set; }
        public string SECRETARY_USERNAME { get; set; }
        #endregion

        #region Service (api/HisSereServ/Get + api/HisSereServExt/Get)
        public decimal? VIR_PRICE { get; set; }
        public string INSTRUCTION_NOTE { get; set; }
        public List<long> MachineIds { get; set; }
        public string MACHINE_NAME { get; set; }
        /// <summary>True when HIS_SERE_SERV_EXT has NOTE, CONCLUDE or BEGIN_TIME.</summary>
        public bool IsProcessed { get; set; }
        /// <summary>
        /// True for the row of a service request that has no executable service (for example an examination
        /// request without service): the row stands for the request, ID is 0 and the service actions are not offered.
        /// </summary>
        public bool IsServiceReqOnly { get; set; }
        #endregion

        #region Display
        /// <summary>Value of RowStatus (Wait, Doing, Done).</summary>
        public int ROW_STATUS { get; set; }
        public string ROW_STATUS_NAME { get; set; }
        /// <summary>Value of StatusIcon drawn in the status column; ROW_STATUS_NAME is its tooltip and its text in Excel.</summary>
        public int ROW_STATUS_ICON { get; set; }
        /// <summary>Value of PatientTag: colour of the patient type tag in the patient chip.</summary>
        public int PATIENT_TAG { get; set; }
        /// <summary>Emergency service request (IS_EMERGENCY): "Cap cuu" tag of the patient chip.</summary>
        public bool IS_EMERGENCY_ROW { get; set; }
        /// <summary>Inpatient treatment: "Noi tru" tag of the patient chip.</summary>
        public bool IS_INPATIENT_ROW { get; set; }
        public string SERVICE_UNIT_NAME { get; set; }
        /// <summary>Service name (value of the service column: hint, sort, Excel).</summary>
        public string SERVICE_NAME_DISPLAY { get; set; }
        public string DOB_DISPLAY { get; set; }
        public string AGE_DISPLAY { get; set; }
        public string INTRUCTION_TIME_DISPLAY { get; set; }
        public string BEGIN_TIME_DISPLAY { get; set; }
        public string END_TIME_DISPLAY { get; set; }
        /// <summary>
        /// Row of an ultrasound, endoscopy, functional exploration or diagnostic imaging request: only these rows have
        /// the barcode, the accession number and the print button, like the old screen (UCExecuteRoom___Load.cs, ShowColumns).
        /// </summary>
        public bool IS_IMAGING_ROW { get; set; }
        /// <summary>Accession number: ID of the service, empty for a request row without service or a row of another request type.</summary>
        public string ACCESSION_NUMBER { get; set; }
        /// <summary>Text colour of the row (emergency classification, patient classification, insurance, KSK), null: default.</summary>
        public System.Drawing.Color? ROW_FORE_COLOR { get; set; }
        /// <summary>Priority request: the row is drawn in bold.</summary>
        public bool IS_PRIORITY_ROW { get; set; }
        /// <summary>Dummy field of the "Goi" button column.</summary>
        public string CALL_COLUMN { get; set; }
        #endregion

        public SereServRowADO()
        {
            this.MachineIds = new List<long>();
        }

        public SereServRowADO(V_HIS_SERE_SERV_GPBL data)
        {
            try
            {
                this.MachineIds = new List<long>();
                if (data != null)
                {
                    Inventec.Common.Mapper.DataObjectMapper.Map<SereServRowADO>(this, data);
                    this.REQ_STT_ID = data.SERVICE_REQ_STT_ID;
                    this.SERVICE_NAME_DISPLAY = data.TDL_SERVICE_NAME;
                    this.DOB_DISPLAY = data.TDL_PATIENT_DOB > 0 ? data.TDL_PATIENT_DOB.ToString().Substring(0, 4) : null;
                    this.AGE_DISPLAY = CalculateAge(data.TDL_PATIENT_DOB);
                    this.INTRUCTION_TIME_DISPLAY = FormatTime(data.TDL_INTRUCTION_TIME);
                    // BEGIN_TIME is decimal? in the view (it goes through NVL), cast before formatting
                    this.BEGIN_TIME_DISPLAY = FormatTime(data.BEGIN_TIME.HasValue ? (long?)data.BEGIN_TIME.Value : null);
                    this.END_TIME_DISPLAY = FormatTime(data.END_TIME);
                    this.IS_IMAGING_ROW = IsImagingRequestType(data.SERVICE_REQ_TYPE_ID);
                    this.ACCESSION_NUMBER = (data.ID > 0 && this.IS_IMAGING_ROW) ? data.ID.ToString() : null;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Row of a service request without executable service: the fields of the view are taken from the request;
        /// the service fields stay empty.
        /// </summary>
        public SereServRowADO(L_HIS_SERVICE_REQ serviceReq, string requestDepartmentName, string requestRoomName, string patientTypeName)
        {
            try
            {
                this.MachineIds = new List<long>();
                if (serviceReq != null)
                {
                    this.IsServiceReqOnly = true;
                    this.ID = 0;
                    this.SERVICE_REQ_ID = serviceReq.ID;
                    this.SERVICE_REQ_CODE = serviceReq.SERVICE_REQ_CODE;
                    this.SERVICE_REQ_TYPE_ID = serviceReq.SERVICE_REQ_TYPE_ID;
                    this.SERVICE_REQ_STT_ID = serviceReq.SERVICE_REQ_STT_ID;
                    this.REQ_STT_ID = serviceReq.SERVICE_REQ_STT_ID;
                    this.TDL_PATIENT_ID = serviceReq.TDL_PATIENT_ID;
                    this.TDL_PATIENT_CODE = serviceReq.TDL_PATIENT_CODE;
                    this.TDL_PATIENT_NAME = serviceReq.TDL_PATIENT_NAME;
                    this.TDL_PATIENT_DOB = serviceReq.TDL_PATIENT_DOB;
                    this.TDL_PATIENT_GENDER_NAME = serviceReq.TDL_PATIENT_GENDER_NAME;
                    this.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;
                    this.TDL_TREATMENT_CODE = serviceReq.TDL_TREATMENT_CODE;
                    this.TDL_REQUEST_DEPARTMENT_ID = serviceReq.REQUEST_DEPARTMENT_ID;
                    this.TDL_REQUEST_ROOM_ID = serviceReq.REQUEST_ROOM_ID;
                    this.TDL_EXECUTE_ROOM_ID = serviceReq.EXECUTE_ROOM_ID;
                    this.REQUEST_DEPARTMENT_NAME = requestDepartmentName;
                    this.REQUEST_ROOM_NAME = requestRoomName;
                    this.PATIENT_TYPE_ID = serviceReq.TDL_PATIENT_TYPE_ID ?? 0;
                    this.PATIENT_TYPE_NAME = patientTypeName;
                    this.TDL_INTRUCTION_TIME = serviceReq.INTRUCTION_TIME;
                    this.BEGIN_TIME = serviceReq.START_TIME;
                    this.END_TIME = serviceReq.FINISH_TIME;
                    this.DOB_DISPLAY = serviceReq.TDL_PATIENT_DOB > 0 ? serviceReq.TDL_PATIENT_DOB.ToString().Substring(0, 4) : null;
                    this.AGE_DISPLAY = CalculateAge(serviceReq.TDL_PATIENT_DOB);
                    this.INTRUCTION_TIME_DISPLAY = FormatTime(serviceReq.INTRUCTION_TIME);
                    this.BEGIN_TIME_DISPLAY = FormatTime(serviceReq.START_TIME);
                    this.END_TIME_DISPLAY = FormatTime(serviceReq.FINISH_TIME);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>Ultrasound, endoscopy, functional exploration or diagnostic imaging request.</summary>
        internal static bool IsImagingRequestType(long serviceReqTypeId)
        {
            return serviceReqTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__SA
                || serviceReqTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__NS
                || serviceReqTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TDCN
                || serviceReqTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__CDHA;
        }

        /// <summary>
        /// Age from a yyyyMMdd... number to today. Null when the date of birth is not valid.
        /// </summary>
        internal static string CalculateAge(long dob)
        {
            try
            {
                if (dob <= 0) return null;
                string raw = dob.ToString();
                if (raw.Length < 4) return null;
                int year;
                if (!int.TryParse(raw.Substring(0, 4), out year)) return null;
                if (year <= 0 || year > DateTime.Now.Year) return null;
                int age = DateTime.Now.Year - year;
                if (raw.Length >= 8)
                {
                    int month, day;
                    if (int.TryParse(raw.Substring(4, 2), out month)
                        && int.TryParse(raw.Substring(6, 2), out day)
                        && month >= 1 && month <= 12 && day >= 1 && day <= 31)
                    {
                        if (DateTime.Now.Month < month || (DateTime.Now.Month == month && DateTime.Now.Day < day))
                        {
                            age = age - 1;
                        }
                    }
                }
                return age >= 0 ? age.ToString() : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// yyyyMMddHHmmss number to "dd/MM/yyyy HH:mm". Null when the number is not a valid time.
        /// </summary>
        internal static string FormatTime(long? time)
        {
            try
            {
                if (!time.HasValue || time.Value <= 0) return null;
                DateTime? value = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(time.Value);
                return value.HasValue ? value.Value.ToString("dd/MM/yyyy HH:mm") : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }
    }
}
