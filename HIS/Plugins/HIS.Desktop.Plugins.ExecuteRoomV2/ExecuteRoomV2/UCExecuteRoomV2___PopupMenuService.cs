using HIS.Desktop.ADO;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using HIS.Desktop.Plugins.ExecuteRoomV2.Config;
using HIS.Desktop.Plugins.ExecuteRoomV2.Resources;
using Inventec.Common.Adapter;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Right-click menu: medicine/material and service items. Logic copied from
    /// HIS.Desktop.Plugins.ExecuteRoom\UCExecuteRoom___Popup_Menu_Showing.cs (FormKeThuocVatTu, FormMachine)
    /// and UCExecuteRoom.cs (frmShowKeThuocVatTu, frmShowDoiDichVu, frmShowChonMayXuLy, OpenOptometristFromSereServ).
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        #region Expend prescription of the ticked service requests

        /// <summary>"Thiet lap kho tieu hao": chooses the expend medi stock of the working room.</summary>
        private void MenuSetExpendMediStock()
        {
            try
            {
                HIS.Desktop.Plugins.Library.MediStockExpend.MediStockExpendProcessor.GetMediStock(GetRoomId(), true);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>"Ke thuoc/vat tu tieu hao cho cac chi dinh duoc chon": expend prescription by configuration for each ticked service request.</summary>
        private void MenuExpendPrescription()
        {
            try
            {
                long? mediStockId = HIS.Desktop.Plugins.Library.MediStockExpend.MediStockExpendProcessor.GetMediStock(GetRoomId(), false);
                if (mediStockId == null || mediStockId == 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(ResourceMessage.ChuaChonKhoTieuHao, MenuMessageTitle(), MessageBoxButtons.OK);
                    return;
                }

                List<L_HIS_SERVICE_REQ> serviceReqs = GetTickedServiceReqs();
                if (serviceReqs.Count == 0) return;

                HIS.Desktop.Plugins.ExecuteRoomV2.ReqChangeService.FormKeThuoc form = new HIS.Desktop.Plugins.ExecuteRoomV2.ReqChangeService.FormKeThuoc(mediStockId, serviceReqs.Count, GetRoomId(), serviceReqs);
                form.Show();
                System.Threading.Thread.Sleep(1000);
                form.GetDataExpPresCreateByConfig();
                FillDataToGridControl();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        #endregion

        #region Subclinical prescription of the service of the row

        /// <summary>
        /// "Ke don can lam sang": edits the subclinical prescription already made for the service, or creates a new one.
        /// </summary>
        private void MenuSubclinicalPrescription(L_HIS_SERVICE_REQ serviceReq, SereServRowADO row)
        {
            try
            {
                if (row == null) return;
                V_HIS_SERE_SERV sereServ = GetMenuViewSereServ(row.ID);
                if (sereServ == null) return;

                List<HIS_SERVICE_REQ> prescriptions = GetSubclinicalPrescriptions(serviceReq, sereServ);
                if (prescriptions.Count <= 1)
                {
                    CallAssignPrescriptionCLS(serviceReq, prescriptions.FirstOrDefault(), sereServ);
                    return;
                }

                HIS_SERVICE_REQ lastPrescription = prescriptions.OrderByDescending(o => o.ID).First();
                DialogResult answer = DevExpress.XtraEditors.XtraMessageBox.Show(
                    String.Format(ResourceMessage.DichVuDaDuocKeVoiYLenh, lastPrescription.SERVICE_REQ_CODE), MenuMessageTitle(), MessageBoxButtons.YesNoCancel);
                if (answer == DialogResult.Yes)
                {
                    CallAssignPrescriptionCLS(serviceReq, lastPrescription, sereServ);
                }
                else if (answer == DialogResult.No)
                {
                    CallAssignPrescriptionCLS(serviceReq, null, sereServ);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private V_HIS_SERE_SERV GetMenuViewSereServ(long sereServId)
        {
            try
            {
                CommonParam param = new CommonParam();
                HisSereServViewFilter filter = new HisSereServViewFilter();
                filter.ID = sereServId;
                List<V_HIS_SERE_SERV> data = new BackendAdapter(param).Get<List<V_HIS_SERE_SERV>>(
                    PopupMenuCFG.URI__SERE_SERV_GET_VIEW, ApiConsumers.MosConsumer, filter, param);
                V_HIS_SERE_SERV result = data != null ? data.FirstOrDefault() : null;
                if (result == null)
                {
                    Inventec.Common.Logging.LogSystem.Warn("V_HIS_SERE_SERV is null, ID = " + sereServId);
                }
                return result;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        /// <summary>
        /// Unfinished subclinical prescriptions of the service request that contain a medicine or a material of the service.
        /// </summary>
        private List<HIS_SERVICE_REQ> GetSubclinicalPrescriptions(L_HIS_SERVICE_REQ serviceReq, V_HIS_SERE_SERV sereServ)
        {
            List<HIS_SERVICE_REQ> result = new List<HIS_SERVICE_REQ>();
            try
            {
                CommonParam param = new CommonParam();
                HisServiceReqFilter filter = new HisServiceReqFilter();
                filter.TREATMENT_ID = serviceReq.TREATMENT_ID;
                filter.PARENT_ID = sereServ.SERVICE_REQ_ID;
                List<HIS_SERVICE_REQ> prescriptions = new BackendAdapter(param).Get<List<HIS_SERVICE_REQ>>(
                    PopupMenuCFG.URI__SERVICE_REQ_GET, ApiConsumers.MosConsumer, filter, param);
                prescriptions = prescriptions != null
                    ? prescriptions.Where(o => o.PRESCRIPTION_TYPE_ID == PopupMenuCFG.PRESCRIPTION_TYPE_ID__CLS
                        && o.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT).ToList()
                    : null;
                if (prescriptions == null || prescriptions.Count == 0) return result;

                List<long> prescriptionIds = prescriptions.Select(o => o.ID).ToList();
                HashSet<long> usedIds = new HashSet<long>();

                HisExpMestMedicineFilter medicineFilter = new HisExpMestMedicineFilter();
                medicineFilter.TDL_SERVICE_REQ_IDs = prescriptionIds;
                List<HIS_EXP_MEST_MEDICINE> medicines = new BackendAdapter(param).Get<List<HIS_EXP_MEST_MEDICINE>>(
                    HIS.Desktop.ApiConsumer.HisRequestUriStore.HIS_EXP_MEST_MEDICINE_GET, ApiConsumers.MosConsumer, medicineFilter, param);
                if (medicines != null)
                {
                    foreach (HIS_EXP_MEST_MEDICINE medicine in medicines)
                    {
                        if (medicine.SERE_SERV_PARENT_ID == sereServ.ID && medicine.TDL_SERVICE_REQ_ID.HasValue) usedIds.Add(medicine.TDL_SERVICE_REQ_ID.Value);
                    }
                }

                HisExpMestMaterialFilter materialFilter = new HisExpMestMaterialFilter();
                materialFilter.TDL_SERVICE_REQ_IDs = prescriptionIds;
                List<HIS_EXP_MEST_MATERIAL> materials = new BackendAdapter(param).Get<List<HIS_EXP_MEST_MATERIAL>>(
                    HIS.Desktop.ApiConsumer.HisRequestUriStore.HIS_EXP_MEST_MATERIAL_GET, ApiConsumers.MosConsumer, materialFilter, param);
                if (materials != null)
                {
                    foreach (HIS_EXP_MEST_MATERIAL material in materials)
                    {
                        if (material.SERE_SERV_PARENT_ID == sereServ.ID && material.TDL_SERVICE_REQ_ID.HasValue) usedIds.Add(material.TDL_SERVICE_REQ_ID.Value);
                    }
                }

                result = prescriptions.Where(o => usedIds.Contains(o.ID)).ToList();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>Opens AssignPrescriptionCLS: edit mode when a prescription is given, else a new prescription.</summary>
        private void CallAssignPrescriptionCLS(L_HIS_SERVICE_REQ serviceReq, HIS_SERVICE_REQ prescription, V_HIS_SERE_SERV sereServ)
        {
            try
            {
                Inventec.Desktop.Common.Modules.Module module = GetMenuModule(ModuleLinkString.AssignPrescriptionCLS, false);
                if (module == null) return;

                AssignPrescriptionADO assignAdo = new AssignPrescriptionADO(serviceReq.TREATMENT_ID, serviceReq.INTRUCTION_TIME, serviceReq.ID, sereServ);
                assignAdo.IsCabinet = true;
                assignAdo.TreatmentId = serviceReq.TREATMENT_ID;
                assignAdo.IsAutoCheckExpend = true;
                assignAdo.DgProcessDataResult = SubclinicalPrescriptionSaved;

                if (prescription != null)
                {
                    assignAdo.TreatmentCode = prescription.TDL_TREATMENT_CODE;
                    assignAdo.GenderName = prescription.TDL_PATIENT_GENDER_NAME;
                    assignAdo.PatientDob = prescription.TDL_PATIENT_DOB;
                    assignAdo.PatientName = prescription.TDL_PATIENT_NAME;
                    assignAdo.PatientId = prescription.TDL_PATIENT_ID;

                    HisExpMestFilter expMestFilter = new HisExpMestFilter();
                    expMestFilter.SERVICE_REQ_ID = prescription.ID;
                    List<HIS_EXP_MEST> expMests = new BackendAdapter(new CommonParam()).Get<List<HIS_EXP_MEST>>(
                        PopupMenuCFG.URI__EXP_MEST_GET, ApiConsumers.MosConsumer, expMestFilter, HIS.Desktop.Controls.Session.SessionManager.ActionLostToken, null);
                    HIS_EXP_MEST expMest = (expMests != null && expMests.Count == 1) ? expMests[0] : null;
                    assignAdo.AssignPrescriptionEditADO = new AssignPrescriptionEditADO(prescription, expMest, null);
                }
                else
                {
                    assignAdo.TreatmentCode = serviceReq.TDL_TREATMENT_CODE;
                    assignAdo.HeinCardnumber = serviceReq.TDL_HEIN_CARD_NUMBER;
                    assignAdo.GenderName = serviceReq.TDL_PATIENT_GENDER_NAME;
                    assignAdo.PatientName = serviceReq.TDL_PATIENT_NAME;
                    assignAdo.PatientDob = serviceReq.TDL_PATIENT_DOB;
                }

                List<object> listArgs = new List<object>();
                listArgs.Add(assignAdo);
                ShowMenuForm(module, listArgs, true);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>Called by AssignPrescriptionCLS after saving: the prescription starts the service request, so the list is reloaded.</summary>
        private void SubclinicalPrescriptionSaved(object data)
        {
            try
            {
                if (data == null)
                {
                    Inventec.Common.Logging.LogSystem.Warn("AssignPrescriptionCLS returned no data");
                    return;
                }
                FillDataToGridControl();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        #endregion

        #region Change service, machine, optometrist

        /// <summary>"Yeu cau doi dich vu" for the service of the row.</summary>
        private void MenuSwapService(L_HIS_SERVICE_REQ serviceReq, SereServRowADO row)
        {
            try
            {
                if (row == null) return;
                CommonParam param = new CommonParam();
                HisSereServFilter filter = new HisSereServFilter();
                filter.ID = row.ID;
                List<HIS_SERE_SERV> data = new BackendAdapter(param).Get<List<HIS_SERE_SERV>>(
                    PopupMenuCFG.URI__SERE_SERV_GET, ApiConsumers.MosConsumer, filter, param);
                HIS_SERE_SERV sereServ = data != null ? data.FirstOrDefault() : null;
                if (sereServ == null)
                {
                    Inventec.Common.Logging.LogSystem.Warn("HIS_SERE_SERV is null, ID = " + row.ID);
                    return;
                }

                HIS.Desktop.Plugins.ExecuteRoomV2.ReqChangeService.SwapService form = new HIS.Desktop.Plugins.ExecuteRoomV2.ReqChangeService.SwapService(
                    this.currentModule, serviceReq, sereServ, BackendDataWorker.Get<HIS_PATIENT_TYPE>().ToList());
                form.ShowDialog();
                FillDataToGridControl();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// "Chon may xu ly cho cac dich vu duoc chon": one machine for the services of the ticked rows.
        /// Only services of endoscopy, ultrasound, test, functional exploration and diagnostic imaging requests are accepted.
        /// </summary>
        private void MenuChooseMachine()
        {
            try
            {
                List<SereServRowADO> rows = GetTickedRows().Where(o => o.SERVICE_REQ_ID.HasValue && !o.IsServiceReqOnly).ToList();
                if (rows.Count == 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(ResourceMessage.BanChuaChonDichVu, MenuMessageTitle(), MessageBoxButtons.OK);
                    return;
                }

                HashSet<long> allowTypeIds = new HashSet<long>()
                {
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__NS,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__SA,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TDCN,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__CDHA
                };

                List<string> invalidCodes = rows.Where(o => !allowTypeIds.Contains(o.SERVICE_REQ_TYPE_ID)).Select(o => o.SERVICE_REQ_CODE).Distinct().ToList();
                if (invalidCodes.Count > 0)
                {
                    List<string> typeNames = BackendDataWorker.Get<HIS_SERVICE_REQ_TYPE>().Where(o => allowTypeIds.Contains(o.ID)).Select(o => o.SERVICE_REQ_TYPE_NAME).ToList();
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        String.Format(ResourceMessage.YLenhKhongThuocLoaiChoPhepChonMay, String.Join(", ", invalidCodes), String.Join("; ", typeNames)),
                        MenuMessageTitle(), MessageBoxButtons.OK);
                    return;
                }

                // The two lists are parallel: serviceReqIds[i] is the request of sereServIds[i]
                List<long> serviceReqIds = rows.Select(o => o.SERVICE_REQ_ID.Value).ToList();
                List<long> sereServIds = rows.Select(o => o.ID).ToList();
                HIS.Desktop.Plugins.ExecuteRoomV2.Machine.frmMachine form = new HIS.Desktop.Plugins.ExecuteRoomV2.Machine.frmMachine(MachineChosen, serviceReqIds, sereServIds);
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void MachineChosen(bool isSuccess)
        {
            try
            {
                if (isSuccess) FillDataToGridControl();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>"Do thi luc" (exam request).</summary>
        private void MenuOptometrist(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                Inventec.Desktop.Common.Modules.Module module = GetMenuModule(ModuleLinkString.Optometrist, false);
                if (module == null) return;

                V_HIS_SERVICE_REQ viewServiceReq = GetMenuViewServiceReq(serviceReq.ID);
                if (viewServiceReq == null) return;

                List<object> listArgs = new List<object>();
                listArgs.Add(Inventec.Desktop.Common.Modules.Module.MODULE_TYPE_ID__FORM);
                listArgs.Add(module);
                listArgs.Add(viewServiceReq);
                ShowMenuForm(module, listArgs, true);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        #endregion
    }
}
