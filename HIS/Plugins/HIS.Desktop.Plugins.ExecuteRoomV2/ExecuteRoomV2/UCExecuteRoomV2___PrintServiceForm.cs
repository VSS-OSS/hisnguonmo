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
using HIS.Desktop.Controls.Session;
using HIS.Desktop.LocalStorage.ConfigApplication;
using HIS.Desktop.LocalStorage.ConfigSystem;
using HIS.Desktop.LocalStorage.LocalData;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.LanguageManager;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// The two button columns of the list, taken from the "Dich vu yeu cau" list of the screen
    /// "Xu ly yeu cau kham/cls/pttt": barcode of the accession number (ID of the service) and
    /// print of the CLS service form (Mps000503).
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private const string PRINT_TYPE_CODE__MPS000503 = "Mps000503";
        /// <summary>Row printed by PrintServiceForm (read by the print template callback).</summary>
        private SereServRowADO printSereServRow = null;

        private void ShowAccessionBarcode(SereServRowADO row)
        {
            try
            {
                using (HIS.Desktop.Plugins.ExecuteRoomV2.ImageCode.ImageCodeView view = new HIS.Desktop.Plugins.ExecuteRoomV2.ImageCode.ImageCodeView(row.ID.ToString()))
                {
                    view.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void PrintServiceForm(SereServRowADO row)
        {
            try
            {
                this.printSereServRow = row;
                Inventec.Common.RichEditor.RichEditorStore store = new Inventec.Common.RichEditor.RichEditorStore(
                    ApiConsumers.SarConsumer, ConfigSystems.URI_API_SAR, LanguageManager.GetLanguage(),
                    Inventec.Desktop.Common.LocalStorage.Location.PrintStoreLocation.PrintTemplatePath);
                store.RunPrintTemplate(PRINT_TYPE_CODE__MPS000503, DelegatePrintServiceForm);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private bool DelegatePrintServiceForm(string printTypeCode, string fileName)
        {
            bool result = false;
            try
            {
                SereServRowADO row = this.printSereServRow;
                if (row == null) return false;

                WaitingManager.Show();
                CommonParam param = new CommonParam();

                HisTreatmentViewFilter treatmentFilter = new HisTreatmentViewFilter();
                treatmentFilter.ID = row.TDL_TREATMENT_ID;
                V_HIS_TREATMENT treatment = (new BackendAdapter(param).Get<List<V_HIS_TREATMENT>>(
                    HisRequestUriStore.HIS_TREATMENT_GETVIEW, ApiConsumers.MosConsumer, treatmentFilter, param) ?? new List<V_HIS_TREATMENT>()).FirstOrDefault();

                HisServiceReqViewFilter serviceReqFilter = new HisServiceReqViewFilter();
                serviceReqFilter.ID = row.SERVICE_REQ_ID;
                V_HIS_SERVICE_REQ serviceReq = (new BackendAdapter(param).Get<List<V_HIS_SERVICE_REQ>>(
                    HisRequestUriStore.HIS_SERVICE_REQ_GETVIEW, ApiConsumers.MosConsumer, serviceReqFilter, param) ?? new List<V_HIS_SERVICE_REQ>()).FirstOrDefault();

                HisSereServViewFilter sereServFilter = new HisSereServViewFilter();
                sereServFilter.ID = row.ID;
                V_HIS_SERE_SERV sereServ = (new BackendAdapter(param).Get<List<V_HIS_SERE_SERV>>(
                    HisRequestUriStore.HIS_SERE_SERV_GETVIEW, ApiConsumers.MosConsumer, sereServFilter, param) ?? new List<V_HIS_SERE_SERV>()).FirstOrDefault();

                if (treatment == null || serviceReq == null || sereServ == null)
                {
                    WaitingManager.Hide();
                    MessageManager.Show(this.ParentForm, param, false);
                    return false;
                }

                MPS.Processor.Mps000503.PDO.Mps000503PDO pdo = new MPS.Processor.Mps000503.PDO.Mps000503PDO(treatment, serviceReq, sereServ);
                string printerName = GlobalVariables.dicPrinter.ContainsKey(printTypeCode) ? GlobalVariables.dicPrinter[printTypeCode] : "";
                Inventec.Common.SignLibrary.ADO.InputADO inputADO = new HIS.Desktop.Plugins.Library.EmrGenerate.EmrGenerateProcessor()
                    .GenerateInputADOWithPrintTypeCode(treatment.TREATMENT_CODE ?? "", printTypeCode, GetRoomId());
                WaitingManager.Hide();

                MPS.ProcessorBase.PrintConfig.PreviewType previewType = ConfigApplications.CheDoInChoCacChucNangTrongPhanMem == 2
                    ? MPS.ProcessorBase.PrintConfig.PreviewType.PrintNow
                    : MPS.ProcessorBase.PrintConfig.PreviewType.Show;
                result = MPS.MpsPrinter.Run(new MPS.ProcessorBase.Core.PrintData(printTypeCode, fileName, pdo, previewType, printerName) { EmrInputADO = inputADO });
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
    }
}
