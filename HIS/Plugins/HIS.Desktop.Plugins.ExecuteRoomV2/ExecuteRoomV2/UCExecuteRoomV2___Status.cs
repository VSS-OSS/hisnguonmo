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
using HIS.Desktop.LocalStorage.BackendData;
using Inventec.Common.Adapter;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Hang thong tin phia duoi luoi:
    ///   - "SLYC BHYT da xu ly/SL toi da"
    ///   - "SLDV da xu ly"
    ///   - Tick "Uu tien TG xu ly"
    ///   - Tick "Tu dong mo man hinh cho"
    ///
    /// Chep tu HIS.Desktop.Plugins.ExecuteRoom:
    ///   UCExecuteRoom___Load.cs:3293 (LoadServiceReqCount)
    ///   UCExecuteRoom___Load.cs:3578 (LoadSereServCount)
    ///   UCExecuteRoom.cs:4597       (chkPriorityTime_CheckedChanged)
    ///   UCExecuteRoom.cs:4020       (chkScreenSaver_CheckedChanged)
    ///   UCExecuteRoom.cs:821        (InitControlState)
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        #region Bien luu trang thai o tick

        private HIS.Desktop.Library.CacheClient.ControlStateWorker controlStateWorker = null;
        private List<HIS.Desktop.Library.CacheClient.ControlStateRDO> currentControlStateRDO = null;

        /// <summary>
        /// Chan khong cho su kien CheckedChanged chay khi dang KHOI PHUC trang thai
        /// luc mo man hinh. Neu khong co co nay se nap lai luoi thua.
        /// </summary>
        private bool isNotLoadWhileChangeControlStateInFirst = false;

        private const string ModuleLinkName = "HIS.Desktop.Plugins.ExecuteRoomV2";

        #endregion

        #region Khoi phuc / luu trang thai o tick

        /// <summary>
        /// Khoi phuc trang thai 2 o tick tu bo nho dem cua nguoi dung.
        /// Chep tu UCExecuteRoom.cs:821 (InitControlState).
        /// </summary>
        private void InitControlState()
        {
            try
            {
                isNotLoadWhileChangeControlStateInFirst = true;

                this.controlStateWorker = new HIS.Desktop.Library.CacheClient.ControlStateWorker();
                this.currentControlStateRDO = controlStateWorker.GetData(ModuleLinkName);

                if (this.currentControlStateRDO != null && this.currentControlStateRDO.Count > 0)
                {
                    foreach (var item in this.currentControlStateRDO)
                    {
                        if (item == null || String.IsNullOrWhiteSpace(item.KEY)) continue;

                        if (item.KEY == chkPriorityTime.Name)
                        {
                            chkPriorityTime.Checked = (item.VALUE == "1");
                        }
                        else if (item.KEY == chkScreenSaver.Name)
                        {
                            chkScreenSaver.Checked = (item.VALUE == "1");
                        }
                        else if (item.KEY == chkAutoReload.Name)
                        {
                            chkAutoReload.Checked = (item.VALUE == "1") && HisConfigCFG.MaxTimeAutoReload > 0;
                        }
                        else if (item.KEY == txtGateNumber.Name)
                        {
                            txtGateNumber.Text = item.VALUE;
                        }
                        else if (item.KEY == txtStepNumber.Name)
                        {
                            txtStepNumber.Text = item.VALUE;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            finally
            {
                isNotLoadWhileChangeControlStateInFirst = false;
            }
        }

        /// <summary>Luu trang thai mot control vao bo nho dem.</summary>
        private void SaveControlState(string key, string value)
        {
            try
            {
                if (this.controlStateWorker == null) return;

                var csAddOrUpdate = (this.currentControlStateRDO != null && this.currentControlStateRDO.Count > 0)
                    ? this.currentControlStateRDO.Where(o => o.KEY == key && o.MODULE_LINK == ModuleLinkName).FirstOrDefault()
                    : null;

                if (csAddOrUpdate != null)
                {
                    csAddOrUpdate.VALUE = value;
                }
                else
                {
                    csAddOrUpdate = new HIS.Desktop.Library.CacheClient.ControlStateRDO();
                    csAddOrUpdate.KEY = key;
                    csAddOrUpdate.VALUE = value;
                    csAddOrUpdate.MODULE_LINK = ModuleLinkName;

                    if (this.currentControlStateRDO == null)
                        this.currentControlStateRDO = new List<HIS.Desktop.Library.CacheClient.ControlStateRDO>();

                    this.currentControlStateRDO.Add(csAddOrUpdate);
                }

                this.controlStateWorker.SetData(this.currentControlStateRDO);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// "Uu tien TG xu ly" - doi thu tu sap xep chu KHONG loc bot du lieu.
        /// Chep tu UCExecuteRoom.cs:4597.
        /// </summary>
        private void chkPriorityTime_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (isNotLoadWhileChangeControlStateInFirst) return;

                SaveControlState(chkPriorityTime.Name, chkPriorityTime.Checked ? "1" : "");
                ApplyLocalFilter();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// "Tu dong mo man hinh cho" - chi luu trang thai, khong nap lai luoi.
        /// Chep tu UCExecuteRoom.cs:4020.
        /// </summary>
        private void chkScreenSaver_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (isNotLoadWhileChangeControlStateInFirst) return;

                SaveControlState(chkScreenSaver.Name, chkScreenSaver.Checked ? "1" : "");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Open the waiting screen of the working room when "Tu dong mo man hinh cho" is ticked.
        /// </summary>
        private void LoadDefaultScreenSaver()
        {
            try
            {
                if (!chkScreenSaver.Checked) return;

                Inventec.Desktop.Common.Message.WaitingManager.Hide();
                long roomId = GetRoomId();
                var screenSaverRoom = BackendDataWorker.Get<V_HIS_ROOM>().FirstOrDefault(o => o.ID == roomId);
                if (screenSaverRoom == null) return;

                if (!String.IsNullOrEmpty(screenSaverRoom.SCREEN_SAVER_MODULE_LINK))
                {
                    List<object> listObj = new List<object>();
                    listObj.Add(true);

                    HIS.Desktop.ModuleExt.PluginInstanceBehavior.ShowModule(
                        screenSaverRoom.SCREEN_SAVER_MODULE_LINK, roomId, GetRoomTypeId(), listObj);
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        String.Format(HIS.Desktop.Plugins.ExecuteRoomV2.Resources.ResourceMessage.KhongCoManHinhCho,
                            screenSaverRoom.ROOM_NAME));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        #endregion

        #region Counters

        private const string HIS_SERE_SERV_GET_COUNT = "api/HisSereServ/GetCount";
        private const string HIS_SERVICE_REQ_GET_COUNT = "api/HisServiceReq/GetCount";
        private const string HIS_TREATMENT_GET = "api/HisTreatment/Get";
        private const string LANG_KEY__COUNT_BHYT = "UCExecuteRoom.MAX_BHYT_SERVICE_REQ_PER_DAY.HasValue.Text";
        private const string LANG_KEY__COUNT_ALL = "UCExecuteRoom.MAX_BHYT_SERVICE_REQ_PER_DAY.NotValue.Text";
        /// <summary>Values of the configuration HIS.Desktop.Plugins.ExecuteRoom.NumberExamBhytInDay.</summary>
        private const long NUMBER_EXAM_OPTION__SHOW_LIMIT = 1;
        private const long NUMBER_EXAM_OPTION__FINISHED_TREATMENT = 2;

        /// <summary>Requests processed today by the employee (or at the desk), loaded by LoadServiceReqCount().</summary>
        private long serviceReqCount = 0;
        /// <summary>Employee of the logged-in account, null when the account is not an employee.</summary>
        private HIS_EMPLOYEE employee = null;
        /// <summary>Employee record of the logged-in account read once by GetLoginEmployee().</summary>
        private HIS_EMPLOYEE loginEmployee = null;
        private bool isLoginEmployeeLoaded = false;
        /// <summary>Working desk, only used when RequestLimitWarningOption = 2.</summary>
        private HIS_DESK desk = null;

        /// <summary>
        /// "SLDV da xu ly": processed / assigned services of today in the working room.
        /// </summary>
        private void LoadSereServCount()
        {
            try
            {
                CommonParam param = new CommonParam();
                HisSereServCountFilter filter = new HisSereServCountFilter();
                filter.INTRUCTION_DATE = Inventec.Common.TypeConvert.Parse.ToInt64(DateTime.Now.ToString("yyyyMMdd") + "000000");
                filter.EXECUTE_ROOM_ID = GetRoomId();

                HisSereServCountSDO sereServCount = new BackendAdapter(param).Get<HisSereServCountSDO>(
                    HIS_SERE_SERV_GET_COUNT, ApiConsumers.MosConsumer, filter, param);

                lblSereServCount.Text = (sereServCount != null)
                    ? String.Format("{0}/{1}", sereServCount.TotalProcess, sereServCount.TotalAssign)
                    : "";
            }
            catch (Exception ex)
            {
                lblSereServCount.Text = "";
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// "SLYC da xu ly / SL toi da": requests processed today against the daily limit,
        /// by desk (RequestLimitWarningOption = 2) or by employee. Always recounted on the server.
        /// </summary>
        private void LoadServiceReqCount()
        {
            try
            {
                if (HisConfigCFG.RequestLimitWarningOption == "2")
                {
                    LoadServiceReqCountOfDesk();
                }
                else
                {
                    LoadServiceReqCountOfEmployee();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Request types counted: examination only in an examination room, every executed type otherwise.</summary>
        private List<long> GetCountServiceReqTypeIds(bool isExamOnly)
        {
            if (isExamOnly)
            {
                return new List<long>() { IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH };
            }
            return new List<long>()
            {
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__CDHA,
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__GPBL,
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH,
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KHAC,
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__NS,
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PHCN,
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PT,
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__SA,
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TDCN,
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TT,
                IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN
            };
        }

        private void LoadServiceReqCountOfDesk()
        {
            try
            {
                if (this.desk == null)
                {
                    this.desk = GetWorkingDesk();
                    if (this.desk == null || this.desk.ID <= 0)
                    {
                        this.desk = null;
                        Inventec.Common.Logging.LogSystem.Debug("LoadServiceReqCountOfDesk: the working room has no desk");
                        return;
                    }
                }

                V_HIS_EXECUTE_ROOM executeRoom = GetWorkingExecuteRoom();
                CommonParam param = new CommonParam();
                HisServiceReqCountFilter filter = new HisServiceReqCountFilter();
                filter.INTRUCTION_DATE = Inventec.Common.TypeConvert.Parse.ToInt64(DateTime.Now.ToString("yyyyMMdd") + "000000");
                filter.IS_BHYT = true;
                filter.EXE_DESK_ID = this.desk.ID;
                filter.SERVICE_REQ_STT_IDs = new List<long>()
                {
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT
                };
                filter.SERVICE_REQ_TYPE_IDs = GetCountServiceReqTypeIds(executeRoom != null && executeRoom.IS_EXAM == 1);

                this.serviceReqCount = new BackendAdapter(param).Get<long>(HIS_SERVICE_REQ_GET_COUNT, ApiConsumers.MosConsumer, filter, param);

                lciLblServiceReqCount.Text = GetLang("UCExecuteRoomV2.lciLblServiceReqCount.Desk.Text");
                lblServiceReqCount.Text = this.serviceReqCount + "/" + this.desk.MAX_REQ_PER_DAY;
                lblServiceReqCount.ToolTip = GetLang("UCExecuteRoomV2.lblServiceReqCount.Desk.ToolTip");
                lblServiceReqCount.Appearance.ForeColor =
                    (this.desk.MAX_REQ_PER_DAY.HasValue && this.serviceReqCount > this.desk.MAX_REQ_PER_DAY) ? Color.Red : new Color();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Employee of the logged-in account: from the HIS_EMPLOYEE cache when it is already loaded,
        /// else api/HisEmployee/Get filtered by LOGINNAME (not the whole table). Read once per screen.
        /// </summary>
        private HIS_EMPLOYEE GetLoginEmployee()
        {
            try
            {
                if (isLoginEmployeeLoaded) return loginEmployee;
                string loginName = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginName();
                if (BackendDataWorker.IsExistsKey<HIS_EMPLOYEE>())
                {
                    loginEmployee = BackendDataWorker.Get<HIS_EMPLOYEE>().FirstOrDefault(o => o.LOGINNAME == loginName);
                    isLoginEmployeeLoaded = true;
                }
                else
                {
                    HisEmployeeFilter employeeFilter = new HisEmployeeFilter();
                    employeeFilter.LOGINNAME__EXACT = loginName;
                    List<HIS_EMPLOYEE> employees = new BackendAdapter(new CommonParam()).Get<List<HIS_EMPLOYEE>>(HIS_EMPLOYEE_GET, ApiConsumers.MosConsumer, employeeFilter, null);
                    loginEmployee = employees != null ? employees.FirstOrDefault(o => o.LOGINNAME == loginName) : null;
                    // a failed call (null) is asked again next time
                    isLoginEmployeeLoaded = (employees != null);
                }
                return loginEmployee;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return null;
            }
        }

        private void LoadServiceReqCountOfEmployee()
        {
            try
            {
                string loginName = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginName();
                this.employee = GetLoginEmployee();
                if (this.employee == null || this.employee.ID <= 0)
                {
                    Inventec.Common.Logging.LogSystem.Debug("LoadServiceReqCountOfEmployee: the account is not an employee");
                    return;
                }

                bool hasBhytLimit = this.employee.MAX_BHYT_SERVICE_REQ_PER_DAY.HasValue;
                long? maxCount = this.employee.MAX_BHYT_SERVICE_REQ_PER_DAY ?? this.employee.MAX_SERVICE_REQ_PER_DAY;
                V_HIS_EXECUTE_ROOM executeRoom = GetWorkingExecuteRoom();

                CommonParam param = new CommonParam();
                HisServiceReqCountFilter filter = new HisServiceReqCountFilter();
                filter.INTRUCTION_DATE = Inventec.Common.TypeConvert.Parse.ToInt64(DateTime.Now.ToString("yyyyMMdd") + "000000");
                filter.EXECUTE_LOGINNAME = loginName;
                if (hasBhytLimit && !this.employee.MAX_SERVICE_REQ_PER_DAY.HasValue)
                {
                    filter.IS_BHYT = true;
                }
                filter.SERVICE_REQ_TYPE_IDs = GetCountServiceReqTypeIds(
                    (executeRoom != null && executeRoom.IS_EXAM == 1) || this.employee.IS_SERVICE_REQ_EXAM == 1);

                this.serviceReqCount = new BackendAdapter(param).Get<long>(HIS_SERVICE_REQ_GET_COUNT, ApiConsumers.MosConsumer, filter, param);

                lblServiceReqCount.Text = this.serviceReqCount + "";
                if (Base.ResourceLangManager.LanguageUCExecuteRoom != null)
                {
                    string caption = Inventec.Common.Resource.Get.Value(
                        hasBhytLimit ? LANG_KEY__COUNT_BHYT : LANG_KEY__COUNT_ALL,
                        Base.ResourceLangManager.LanguageUCExecuteRoom,
                        Inventec.Desktop.Common.LanguageManager.LanguageManager.GetCulture());
                    if (!String.IsNullOrWhiteSpace(caption)) lciLblServiceReqCount.Text = caption;
                }

                long numberExamBhytInDay = Inventec.Common.TypeConvert.Parse.ToInt64(
                    HIS.Desktop.LocalStorage.HisConfig.HisConfigs.Get<string>(HisConfigCFG.NUMBER_EXAM_BHYT_IN_DAY));
                if (numberExamBhytInDay == NUMBER_EXAM_OPTION__SHOW_LIMIT)
                {
                    lblServiceReqCount.Text = this.serviceReqCount + "/" + maxCount;
                }
                else if (numberExamBhytInDay == NUMBER_EXAM_OPTION__FINISHED_TREATMENT)
                {
                    this.serviceReqCount = CountFinishedExamTreatment(loginName);
                    lblServiceReqCount.Text = this.serviceReqCount + "/" + maxCount;
                }

                lblServiceReqCount.ToolTip = String.Format(
                    hasBhytLimit
                        ? HIS.Desktop.Plugins.ExecuteRoomV2.Resources.ResourceMessage.SoLuongBhytTrongNgay
                        : HIS.Desktop.Plugins.ExecuteRoomV2.Resources.ResourceMessage.SoLuongTrongNgay,
                    this.serviceReqCount);
                lblServiceReqCount.Appearance.ForeColor = (maxCount.HasValue && this.serviceReqCount > maxCount.Value) ? Color.Red : new Color();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// NumberExamBhytInDay = 2: examination treatments finished today by the doctor
        /// (health insurance only when the employee has a health insurance limit).
        /// </summary>
        private long CountFinishedExamTreatment(string loginName)
        {
            long result = 0;
            try
            {
                CommonParam param = new CommonParam();
                HisTreatmentFilter treatmentFilter = new HisTreatmentFilter();
                treatmentFilter.IS_PAUSE = true;
                treatmentFilter.DOCTOR_LOGINNAME__EXACT = loginName;
                treatmentFilter.OUT_DATE = Inventec.Common.TypeConvert.Parse.ToInt64(DateTime.Now.ToString("yyyyMMdd") + "000000");
                treatmentFilter.TDL_TREATMENT_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM;

                List<HIS_TREATMENT> treatments = new BackendAdapter(param).Get<List<HIS_TREATMENT>>(HIS_TREATMENT_GET, ApiConsumers.MosConsumer, treatmentFilter, param);
                if (treatments != null && this.employee != null)
                {
                    if (this.employee.MAX_BHYT_SERVICE_REQ_PER_DAY.HasValue)
                    {
                        result = treatments.Count(o => o.TDL_PATIENT_TYPE_ID == HisConfigCFG.PatientTypeId__BHYT);
                    }
                    else if (this.employee.MAX_SERVICE_REQ_PER_DAY.HasValue)
                    {
                        result = treatments.Count;
                    }
                }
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
