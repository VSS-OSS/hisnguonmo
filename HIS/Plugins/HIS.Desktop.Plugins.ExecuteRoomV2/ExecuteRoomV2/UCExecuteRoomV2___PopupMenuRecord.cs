using HIS.Desktop.ADO;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.Controls.Session;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Plugins.ExecuteRoomV2.Config;
using HIS.Desktop.Plugins.ExecuteRoomV2.Resources;
using HIS.Desktop.Utility;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Right-click menu: items that open the treatment record functions of the patient of the row.
    /// The argument lists follow HIS.Desktop.Plugins.ExecuteRoom\UCExecuteRoom___Popup_Menu_Showing.cs
    /// and the Behavior of each target plugin.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        /// <summary>Opens a plugin form whose only input is the treatment id.</summary>
        private void MenuOpenByTreatmentId(string moduleLink, L_HIS_SERVICE_REQ serviceReq, bool isDialog)
        {
            try
            {
                List<object> listArgs = new List<object>();
                listArgs.Add(serviceReq.TREATMENT_ID);
                OpenMenuForm(moduleLink, listArgs, isDialog);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Opens a plugin dialog whose inputs are the treatment id and the module (QR list, tuberculosis).</summary>
        private void MenuOpenByTreatmentIdAndModule(string moduleLink, L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                Inventec.Desktop.Common.Modules.Module module = GetMenuModule(moduleLink, false);
                if (module == null) return;

                List<object> listArgs = new List<object>();
                listArgs.Add(serviceReq.TREATMENT_ID);
                listArgs.Add(module);
                ShowMenuForm(module, listArgs, true);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>"Chi tiet benh an": EMR documents of the treatment.</summary>
        private void MenuDetailMedicalRecord(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                List<object> listArgs = new List<object>();
                listArgs.Add(serviceReq.TDL_TREATMENT_CODE);
                OpenMenuForm(ModuleLinkString.EmrDocument, listArgs, false);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>"Thong tin benh an".</summary>
        private void MenuSummaryInforTreatmentRecords(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                List<object> listArgs = new List<object>();
                listArgs.Add(false);
                listArgs.Add(serviceReq.TREATMENT_ID);
                OpenMenuForm(ModuleLinkString.SummaryInforTreatmentRecords, listArgs, false);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>"Ho so dieu tri": opens the treatment list as a tab, filtered by the treatment code.</summary>
        private void MenuTreatmentList(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                Inventec.Desktop.Common.Modules.Module module = GetMenuModule(ModuleLinkString.TreatmentList, false);
                if (module == null) return;

                List<object> listArgs = new List<object>();
                listArgs.Add(serviceReq.TDL_TREATMENT_CODE);
                UserControl control = PluginInstance.GetPluginInstance(module, listArgs) as UserControl;
                if (control == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("Cannot create the control of moduleLink = " + ModuleLinkString.TreatmentList);
                    return;
                }
                HIS.Desktop.ModuleExt.TabControlBaseProcess.TabCreating(SessionManager.GetTabControlMain(),
                    module.ExtensionInfo.Code + serviceReq.SERVICE_REQ_CODE + serviceReq.TDL_TREATMENT_CODE,
                    serviceReq.TDL_TREATMENT_CODE + " - " + serviceReq.TDL_PATIENT_NAME, control, module);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>"Phan tich hinh anh y khoa AI".</summary>
        private void MenuAnalyzeMedicalImage(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                AnalyzeImageADO analyzeImageAdo = new AnalyzeImageADO();
                analyzeImageAdo.TreatmentId = serviceReq.TREATMENT_ID;
                List<object> listArgs = new List<object>();
                listArgs.Add(analyzeImageAdo);
                OpenMenuForm(ModuleLinkString.AnalyzeMedicalImage, listArgs, false);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>"Bien ban hoi chan".</summary>
        private void MenuDebate(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                Inventec.Desktop.Common.Modules.Module module = GetMenuModule(ModuleLinkString.Debate, true);
                if (module == null) return;

                List<object> listArgs = new List<object>();
                listArgs.Add(serviceReq.TREATMENT_ID);
                ShowMenuForm(module, listArgs, true);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// "Moi hoi chan": warns when the treatment already has an unfinished consultation invitation, then opens the invitation form.
        /// </summary>
        private void MenuInviteConsultation(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                HisSpecialistExamViewFilter filter = new HisSpecialistExamViewFilter();
                filter.INVITE_TYPE = PopupMenuCFG.INVITE_TYPE__CONSULTATION;

                WaitingManager.Show();
                List<V_HIS_SPECIALIST_EXAM> exams = new BackendAdapter(new CommonParam()).Get<List<V_HIS_SPECIALIST_EXAM>>(
                    PopupMenuCFG.URI__SPECIALIST_EXAM_GET_VIEW, ApiConsumers.MosConsumer, filter, new CommonParam());
                WaitingManager.Hide();

                V_HIS_SPECIALIST_EXAM pending = exams != null
                    ? exams.FirstOrDefault(o => o.TREATMENT_ID == serviceReq.TREATMENT_ID
                        && o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE
                        && o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE
                        && o.IS_APPROVAL != PopupMenuCFG.IS_APPROVAL__TRUE)
                    : null;

                if (pending != null)
                {
                    HIS_DEPARTMENT department = BackendDataWorker.Get<HIS_DEPARTMENT>().FirstOrDefault(o => o.ID == pending.EXAM_EXECUTE_DEPARMENT_ID);
                    string message = String.Format(ResourceMessage.BNDangCoPhieuHoiChanChuaHoanTat, department != null ? department.DEPARTMENT_NAME : "");
                    if (DevExpress.XtraEditors.XtraMessageBox.Show(message, MenuMessageTitle(), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        return;
                    }
                }

                MenuInvite(ModuleLinkString.InviteConsultation, serviceReq);
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>Opens the consultation / specialist examination invitation form of the service request.</summary>
        private void MenuInvite(string moduleLink, L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                V_HIS_SERVICE_REQ viewServiceReq = GetMenuViewServiceReq(serviceReq.ID);
                if (viewServiceReq == null) return;

                Inventec.Desktop.Common.Modules.Module module = GetMenuModule(moduleLink, true);
                if (module == null) return;

                List<object> listArgs = new List<object>();
                listArgs.Add(module);
                listArgs.Add(false);
                listArgs.Add(viewServiceReq);
                ShowMenuForm(module, listArgs, true);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>"Phan loai benh nhan".</summary>
        private void MenuPatientClassify(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                Inventec.Desktop.Common.Modules.Module module = GetMenuModule(ModuleLinkString.UpdatePatientClassify, false);
                if (module == null) return;

                L_HIS_TREATMENT_BED_ROOM treatmentBedRoom = new L_HIS_TREATMENT_BED_ROOM();
                HIS_PATIENT_TYPE patientType = BackendDataWorker.Get<HIS_PATIENT_TYPE>().FirstOrDefault(o => o.ID == serviceReq.TDL_PATIENT_TYPE_ID);
                treatmentBedRoom.PATIENT_TYPE_CODE = patientType != null ? patientType.PATIENT_TYPE_CODE : null;
                treatmentBedRoom.TDL_PATIENT_CLASSIFY_ID = serviceReq.TDL_PATIENT_CLASSIFY_ID;
                treatmentBedRoom.PATIENT_ID = serviceReq.TDL_PATIENT_ID;

                List<object> listArgs = new List<object>();
                listArgs.Add(treatmentBedRoom);
                listArgs.Add(module);
                if (ShowMenuForm(module, listArgs, true))
                {
                    FillDataToGridControl();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>"Thong tin dieu tri HIV/AIDS".</summary>
        private void MenuHivTreatment(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                Inventec.Desktop.Common.Modules.Module module = GetMenuModule(ModuleLinkString.HisHivTreatment, false);
                if (module == null) return;

                HIS_TREATMENT treatment = GetMenuTreatment(serviceReq.TREATMENT_ID);
                if (treatment != null)
                {
                    List<object> listArgs = new List<object>();
                    listArgs.Add(treatment);
                    listArgs.Add(module);
                    ShowMenuForm(module, listArgs, true);
                }
                FillDataToGridControl();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>"Sua yeu cau kham" (exam request not yet started).</summary>
        private void MenuUpdateExamServiceReq(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                List<object> listArgs = new List<object>();
                listArgs.Add(serviceReq.ID);
                // true: opened from an examination room
                listArgs.Add(true);
                OpenMenuForm(ModuleLinkString.UpdateExamServiceReq, listArgs, false);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>"Thong tin kham ho so suc khoe" (exam request).</summary>
        private void MenuEnterKskInfomation(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                V_HIS_SERVICE_REQ viewServiceReq = GetMenuViewServiceReq(serviceReq.ID);
                if (viewServiceReq == null) return;

                List<object> listArgs = new List<object>();
                listArgs.Add(viewServiceReq);
                OpenMenuForm(ModuleLinkString.EnterKskInfomantionVer2, listArgs, true);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
