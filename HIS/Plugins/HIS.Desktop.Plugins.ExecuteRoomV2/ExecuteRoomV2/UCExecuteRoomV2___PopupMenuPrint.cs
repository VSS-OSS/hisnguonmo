using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.ConfigSystem;
using HIS.Desktop.Plugins.ExecuteRoomV2.Config;
using HIS.Desktop.Plugins.ExecuteRoomV2.Resources;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.LanguageManager;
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
    /// Right-click menu: print items. Logic copied from
    /// HIS.Desktop.Plugins.ExecuteRoom\UCExecuteRoom___Popup_Menu_Showing.cs (InPhieuKetQuaDaKy, InBenhAnNgoaiTru)
    /// and Print\UCExecuteRoom___Print.cs (LoadBieuMauPhieuYCBenhAnNgoaiTru).
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        /// <summary>Service request whose outpatient record is being printed.</summary>
        private L_HIS_SERVICE_REQ printServiceReq = null;

        /// <summary>"In phieu ket qua da ky": prints the last version of every signed result document of the treatment.</summary>
        private void MenuPrintSignedResult(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                if (!PopupMenuCFG.IsHasConnectionEmr) return;

                EMR.Filter.EmrDocumentFilter documentFilter = new EMR.Filter.EmrDocumentFilter();
                documentFilter.DOCUMENT_TYPE_ID = IMSys.DbConfig.EMR_RS.EMR_DOCUMENT_TYPE.ID__SERVICE_RESULT;
                documentFilter.TREATMENT_CODE__EXACT = serviceReq.TDL_TREATMENT_CODE;
                List<EMR.EFMODEL.DataModels.EMR_DOCUMENT> documents = new BackendAdapter(new CommonParam()).Get<List<EMR.EFMODEL.DataModels.EMR_DOCUMENT>>(
                    PopupMenuCFG.URI__EMR_DOCUMENT_GET, ApiConsumers.EmrConsumer, documentFilter, null);

                if (documents != null)
                {
                    documents = documents.Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE
                        && o.HIS_CODE != null && o.HIS_CODE.Contains(serviceReq.TDL_TREATMENT_CODE)).ToList();
                }

                if (documents == null || documents.Count == 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(ResourceMessage.KhongTonTaiPhieuDaKy, MenuMessageTitle(), MessageBoxButtons.OK);
                    return;
                }

                foreach (EMR.EFMODEL.DataModels.EMR_DOCUMENT document in documents)
                {
                    PrintLastVersionOfDocument(document.ID);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void PrintLastVersionOfDocument(long documentId)
        {
            try
            {
                CommonParam param = new CommonParam();
                EMR.Filter.EmrVersionFilter filter = new EMR.Filter.EmrVersionFilter();
                filter.DOCUMENT_ID = documentId;
                filter.ORDER_DIRECTION = "DESC";
                filter.ORDER_FIELD = "ID";
                List<EMR.EFMODEL.DataModels.EMR_VERSION> versions = new BackendAdapter(param).Get<List<EMR.EFMODEL.DataModels.EMR_VERSION>>(
                    PopupMenuCFG.URI__EMR_VERSION_GET, ApiConsumers.EmrConsumer, filter, param);
                if (versions == null || versions.Count == 0) return;

                System.IO.Stream stream = Inventec.Fss.Client.FileDownload.GetFile(versions[0].URL);
                DevExpress.XtraPdfViewer.PdfViewer pdfViewer = new DevExpress.XtraPdfViewer.PdfViewer();
                pdfViewer.LoadDocument(stream);
                pdfViewer.Print(new DevExpress.Pdf.PdfPrinterSettings());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>"Benh an ngoai tru": prints the outpatient medical record (Mps000174).</summary>
        private void MenuPrintOutpatientRecord(L_HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                this.printServiceReq = serviceReq;
                Inventec.Common.RichEditor.RichEditorStore richEditorMain = new Inventec.Common.RichEditor.RichEditorStore(
                    ApiConsumers.SarConsumer, ConfigSystems.URI_API_SAR, LanguageManager.GetLanguage(),
                    Inventec.Desktop.Common.LocalStorage.Location.PrintStoreLocation.PrintTemplatePath);
                richEditorMain.RunPrintTemplate(PopupMenuCFG.PRINT_TYPE_CODE__MPS000174, DelegateRunPrintOutpatientRecord);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private bool DelegateRunPrintOutpatientRecord(string printTypeCode, string fileName)
        {
            bool result = false;
            try
            {
                L_HIS_SERVICE_REQ serviceReq = this.printServiceReq;
                if (serviceReq == null) return false;

                WaitingManager.Show();
                CommonParam param = new CommonParam();
                HIS_TREATMENT treatment = GetMenuTreatment(serviceReq.TREATMENT_ID);
                if (treatment == null)
                {
                    WaitingManager.Hide();
                    return false;
                }

                HisPatientViewFilter patientFilter = new HisPatientViewFilter();
                patientFilter.ID = treatment.PATIENT_ID;
                V_HIS_PATIENT patient = FirstOrNull(new BackendAdapter(param).Get<List<V_HIS_PATIENT>>(
                    PopupMenuCFG.URI__PATIENT_GET_VIEW, ApiConsumers.MosConsumer, patientFilter, param));

                HisPatientTypeAlterViewFilter alterFilter = new HisPatientTypeAlterViewFilter();
                alterFilter.TREATMENT_ID = treatment.ID;
                List<V_HIS_PATIENT_TYPE_ALTER> alters = new BackendAdapter(param).Get<List<V_HIS_PATIENT_TYPE_ALTER>>(
                    PopupMenuCFG.URI__PATIENT_TYPE_ALTER_GET_VIEW, ApiConsumers.MosConsumer, alterFilter, param);
                V_HIS_PATIENT_TYPE_ALTER patientTypeAlter = alters != null ? alters.OrderByDescending(o => o.ID).FirstOrDefault() : null;

                HisDepartmentTranViewFilter departmentTranFilter = new HisDepartmentTranViewFilter();
                departmentTranFilter.TREATMENT_ID = treatment.ID;
                List<V_HIS_DEPARTMENT_TRAN> departmentTrans = new BackendAdapter(param).Get<List<V_HIS_DEPARTMENT_TRAN>>(
                    PopupMenuCFG.URI__DEPARTMENT_TRAN_GET_VIEW, ApiConsumers.MosConsumer, departmentTranFilter, param);

                HisExpMestFilter expMestFilter = new HisExpMestFilter();
                expMestFilter.TDL_TREATMENT_ID = treatment.ID;
                List<HIS_EXP_MEST> expMests = new BackendAdapter(param).Get<List<HIS_EXP_MEST>>(
                    PopupMenuCFG.URI__EXP_MEST_GET, ApiConsumers.MosConsumer, expMestFilter, param);
                List<V_HIS_EXP_MEST_MEDICINE> expMestMedicines = null;
                if (expMests != null && expMests.Count > 0)
                {
                    HisExpMestMedicineViewFilter medicineFilter = new HisExpMestMedicineViewFilter();
                    medicineFilter.EXP_MEST_IDs = expMests.Select(o => o.ID).ToList();
                    expMestMedicines = new BackendAdapter(param).Get<List<V_HIS_EXP_MEST_MEDICINE>>(
                        PopupMenuCFG.URI__EXP_MEST_MEDICINE_GET_VIEW, ApiConsumers.MosConsumer, medicineFilter, param);
                }

                HIS_DEPARTMENT requestDepartment = BackendDataWorker.Get<HIS_DEPARTMENT>().FirstOrDefault(o => o.ID == serviceReq.REQUEST_DEPARTMENT_ID);
                string requestDepartmentName = requestDepartment != null ? requestDepartment.DEPARTMENT_NAME : "";
                WaitingManager.Hide();

                V_HIS_SERVICE_REQ viewServiceReq = GetMenuViewServiceReq(serviceReq.ID);
                if (viewServiceReq == null) return false;

                HIS_DHST dhst = null;
                if (viewServiceReq.DHST_ID.HasValue)
                {
                    HisDhstFilter dhstFilter = new HisDhstFilter();
                    dhstFilter.ID = viewServiceReq.DHST_ID.Value;
                    dhst = FirstOrNull(new BackendAdapter(param).Get<List<HIS_DHST>>(
                        PopupMenuCFG.URI__DHST_GET, ApiConsumers.MosConsumer, dhstFilter, param));
                }

                MPS.Processor.Mps000174.PDO.Mps000174PDO.Mps000174ADO ado = new MPS.Processor.Mps000174.PDO.Mps000174PDO.Mps000174ADO();
                if (treatment.TREATMENT_RESULT_ID.HasValue)
                {
                    HIS_TREATMENT_RESULT treatmentResult = BackendDataWorker.Get<HIS_TREATMENT_RESULT>().FirstOrDefault(o => o.ID == treatment.TREATMENT_RESULT_ID.Value);
                    ado.TREATMENT_RESULT_CODE = treatmentResult != null ? treatmentResult.TREATMENT_RESULT_CODE : "";
                    ado.TREATMENT_RESULT_NAME = treatmentResult != null ? treatmentResult.TREATMENT_RESULT_NAME : "";
                }

                List<HIS_SERE_SERV> sereServs = GetSurgerySereServOfExamRooms(treatment.ID);
                List<HIS_ICD> icds = BackendDataWorker.Get<HIS_ICD>();

                MPS.Processor.Mps000174.PDO.Mps000174PDO rdo = new MPS.Processor.Mps000174.PDO.Mps000174PDO(
                    patient, departmentTrans, patientTypeAlter, viewServiceReq, dhst, treatment, icds, expMests, expMestMedicines, requestDepartmentName, ado, sereServs);
                Inventec.Common.SignLibrary.ADO.InputADO inputADO = new HIS.Desktop.Plugins.Library.EmrGenerate.EmrGenerateProcessor()
                    .GenerateInputADOWithPrintTypeCode(treatment.TREATMENT_CODE, printTypeCode, GetRoomId());
                result = MPS.MpsPrinter.Run(new MPS.ProcessorBase.Core.PrintData(printTypeCode, fileName, rdo, MPS.ProcessorBase.PrintConfig.PreviewType.Show, "") { EmrInputADO = inputADO });
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>Surgeries and procedures of the treatment that were requested from an examination room.</summary>
        private List<HIS_SERE_SERV> GetSurgerySereServOfExamRooms(long treatmentId)
        {
            try
            {
                HisSereServFilter filter = new HisSereServFilter();
                filter.TREATMENT_ID = treatmentId;
                filter.TDL_SERVICE_REQ_TYPE_IDs = new List<long>
                {
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PT,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TT
                };
                List<HIS_SERE_SERV> sereServs = new BackendAdapter(new CommonParam()).Get<List<HIS_SERE_SERV>>(
                    PopupMenuCFG.URI__SERE_SERV_GET, ApiConsumers.MosConsumer, filter, null);

                HashSet<long> examRoomIds = new HashSet<long>(BackendDataWorker.Get<V_HIS_EXECUTE_ROOM>().Where(o => o.IS_EXAM == PopupMenuCFG.FLAG__TRUE).Select(o => o.ROOM_ID));
                if (sereServs != null && sereServs.Count > 0 && examRoomIds.Count > 0)
                {
                    sereServs = sereServs.Where(o => examRoomIds.Contains(o.TDL_REQUEST_ROOM_ID)).ToList();
                }
                return sereServs;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        private T FirstOrNull<T>(List<T> data) where T : class
        {
            return (data != null && data.Count > 0) ? data[0] : null;
        }
    }
}
