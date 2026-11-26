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
using HIS.Desktop.LocalStorage.ConfigApplication;
using HIS.Desktop.LocalStorage.ConfigSystem;
using HIS.Desktop.LocalStorage.LocalData;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HIS.Desktop.Plugins.MedicineSaleBill
{
    /// <summary>
    /// Viec 55506 (BVNTP): payment receipt as its own print type Mps000527 (copied from the receipt template of Mps000092,
    /// keeps &lt;#INVOICE_LOOKUP_CODE_QR;&gt;). Enabled by config HIS.Desktop.Plugins.MedicineSaleBill.ReceiptPrintTypeCode = Mps000527:
    /// - "In bien lai" ticked: Luu ky / Luu / Luu In print the receipt straight to its printer (no template choice, no preview).
    /// - Menu In -> "In bien lai": reprint with Mps000527, print mode of the common config.
    /// Config empty: former behaviour (Mps000092).
    /// </summary>
    public partial class frmMedicineSaleBill : HIS.Desktop.Utility.FormBase
    {
        private const string PRINT_TYPE_CODE__BIEN_NHAN_THANH_TOAN = "Mps000527";

        private bool IsReceiptOwnPrintType
        {
            get
            {
                bool result = false;
                try
                {
                    result = String.Equals(Config.ReceiptPrintTypeCode, PRINT_TYPE_CODE__BIEN_NHAN_THANH_TOAN, StringComparison.OrdinalIgnoreCase);
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                }
                return result;
            }
        }

        /// <summary>
        /// Runs the receipt print type: the template file is chosen by RichEditorStore (one file => no choice dialog).
        /// previewType null = print mode of the common config.
        /// </summary>
        private void PrintReceiptOwnPrintType(MPS.ProcessorBase.PrintConfig.PreviewType? previewType)
        {
            try
            {
                if (this.transactionBillResult == null)
                    return;
                this.receiptPreviewType = previewType;
                Inventec.Common.RichEditor.RichEditorStore store = new Inventec.Common.RichEditor.RichEditorStore(ApiConsumers.SarConsumer, ConfigSystems.URI_API_SAR, Inventec.Desktop.Common.LanguageManager.LanguageManager.GetLanguage(), GlobalVariables.TemnplatePathFolder);
                store.RunPrintTemplate(PRINT_TYPE_CODE__BIEN_NHAN_THANH_TOAN, deletePrintTemplate);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            finally
            {
                this.receiptPreviewType = null;
            }
        }

        /// <summary>
        /// Data of the sale bill just saved: export forms, medicines, materials and recovery import forms.
        /// </summary>
        private void LoadSaleBillPrintData(out List<V_HIS_EXP_MEST> expMests, out List<V_HIS_EXP_MEST_MEDICINE> expMestMedicines, out List<V_HIS_EXP_MEST_MATERIAL> expMestMaterials, out List<V_HIS_IMP_MEST> hisImpMest)
        {
            expMests = new List<V_HIS_EXP_MEST>();
            expMestMedicines = new List<V_HIS_EXP_MEST_MEDICINE>();
            expMestMaterials = new List<V_HIS_EXP_MEST_MATERIAL>();
            hisImpMest = new List<V_HIS_IMP_MEST>();
            try
            {
                CommonParam param = new CommonParam();
                HisExpMestViewFilter expMestFilter = new HisExpMestViewFilter();
                expMestFilter.BILL_ID = this.transactionBillResult.ID;
                expMests = new BackendAdapter(param).Get<List<V_HIS_EXP_MEST>>("api/HisExpMest/GetView", ApiConsumers.MosConsumer, expMestFilter, param) ?? new List<V_HIS_EXP_MEST>();
                List<long> expMestIds = expMests.Select(s => s.ID).ToList();

                HisExpMestMedicineViewFilter expMestMedicineFilter = new HisExpMestMedicineViewFilter();
                expMestMedicineFilter.EXP_MEST_IDs = expMestIds;
                expMestMedicines = new BackendAdapter(param).Get<List<V_HIS_EXP_MEST_MEDICINE>>("api/HisExpMestMedicine/GetView", ApiConsumers.MosConsumer, expMestMedicineFilter, param);

                HisExpMestMaterialViewFilter expMestMaterialFilter = new HisExpMestMaterialViewFilter();
                expMestMaterialFilter.EXP_MEST_IDs = expMestIds;
                expMestMaterials = new BackendAdapter(param).Get<List<V_HIS_EXP_MEST_MATERIAL>>("api/HisExpMestMaterial/GetView", ApiConsumers.MosConsumer, expMestMaterialFilter, param);

                HisImpMestViewFilter hisImpMestFilter = new HisImpMestViewFilter();
                hisImpMestFilter.MOBA_EXP_MEST_IDs = expMestIds;
                hisImpMest = new BackendAdapter(param).Get<List<V_HIS_IMP_MEST>>("api/HisImpMest/GetView", ApiConsumers.MosConsumer, hisImpMestFilter, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// deletePrintTemplate case Mps000527: builds the receipt data and prints to the printer set for Mps000527.
        /// </summary>
        private void InBienNhanThanhToan(ref bool result, string printTypeCode, string fileName)
        {
            try
            {
                if (this.transactionBillResult == null)
                    return;
                WaitingManager.Show();
                List<V_HIS_EXP_MEST> expMests;
                List<V_HIS_EXP_MEST_MEDICINE> expMestMedicines;
                List<V_HIS_EXP_MEST_MATERIAL> expMestMaterials;
                List<V_HIS_IMP_MEST> hisImpMest;
                this.LoadSaleBillPrintData(out expMests, out expMestMedicines, out expMestMaterials, out hisImpMest);
                MPS.Processor.Mps000527.PDO.Mps000527PDO rdo = new MPS.Processor.Mps000527.PDO.Mps000527PDO(expMests, expMestMedicines, expMestMaterials, this.transactionBillResult, hisImpMest);

                string printerName = "";
                if (GlobalVariables.dicPrinter != null && GlobalVariables.dicPrinter.ContainsKey(printTypeCode))
                    printerName = GlobalVariables.dicPrinter[printTypeCode];

                MPS.ProcessorBase.PrintConfig.PreviewType previewType;
                if (this.receiptPreviewType.HasValue)
                    previewType = this.receiptPreviewType.Value;
                else if (ConfigApplications.CheDoInChoCacChucNangTrongPhanMem == 2)
                    previewType = MPS.ProcessorBase.PrintConfig.PreviewType.PrintNow;
                else
                    previewType = MPS.ProcessorBase.PrintConfig.PreviewType.ShowDialog;

                Inventec.Common.Logging.LogSystem.Debug("Viec 55506: in bien nhan " + printTypeCode + ", TRANSACTION_ID=" + this.transactionBillResult.ID + ", previewType=" + previewType + ", printer=" + printerName);
                WaitingManager.Hide();
                result = MPS.MpsPrinter.Run(new MPS.ProcessorBase.Core.PrintData(printTypeCode, fileName, rdo, previewType, printerName));
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
        }
    }
}
