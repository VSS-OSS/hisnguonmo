using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.ConfigSystem;
using HIS.Desktop.LocalStorage.LocalData;
using HIS.Desktop.LocalStorage.Location;
using HIS.Desktop.Plugins.SupplyAnticipateCreate.ADO;
using HIS.Desktop.Plugins.SupplyAnticipateCreate.Base;
using Inventec.Common.RichEditor;
using Inventec.Desktop.Common.LanguageManager;
using MOS.EFMODEL.DataModels;
using MPS.Processor.Mps000529.PDO;
using MPS.ProcessorBase.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HIS.Desktop.Plugins.SupplyAnticipateCreate
{
    public partial class frmSupplyAnticipateCreate
    {
        private const string PRINT_TYPE_CODE__ANTICIPATE = "Mps000529";

        /// <summary>
        /// Print the approved anticipate (Mps000529), lines grouped by supplier
        /// </summary>
        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.btnPrint.Visible || this.anticipate == null || this.CurrentStt() != SupplyConstant.STT__APPROVED)
                {
                    return;
                }
                RichEditorStore richEditorStore = new RichEditorStore(ApiConsumers.SarConsumer, ConfigSystems.URI_API_SAR, LanguageManager.GetLanguage(), PrintStoreLocation.ROOT_PATH);
                richEditorStore.RunPrintTemplate(PRINT_TYPE_CODE__ANTICIPATE, this.DelegateRunPrinter);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private bool DelegateRunPrinter(string printTypeCode, string fileName)
        {
            bool result = false;
            try
            {
                Mps000529PDO pdo = new Mps000529PDO(this.anticipate, this.BuildPrintLines());
                string printerName = GlobalVariables.dicPrinter != null && GlobalVariables.dicPrinter.ContainsKey(printTypeCode) ? GlobalVariables.dicPrinter[printTypeCode] : "";
                result = MPS.MpsPrinter.Run(new PrintData(printTypeCode, fileName, pdo, MPS.ProcessorBase.PrintConfig.PreviewType.ShowDialog, printerName));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private List<Mps000529LineADO> BuildPrintLines()
        {
            List<Mps000529LineADO> result = new List<Mps000529LineADO>();
            Dictionary<long, HIS_SUPPLIER> dicSupplier = new Dictionary<long, HIS_SUPPLIER>();
            foreach (HIS_SUPPLIER supplier in (this.suppliers ?? new List<HIS_SUPPLIER>()).Concat(BackendDataWorker.Get<HIS_SUPPLIER>() ?? new List<HIS_SUPPLIER>()))
            {
                if (supplier != null && !dicSupplier.ContainsKey(supplier.ID))
                {
                    dicSupplier[supplier.ID] = supplier;
                }
            }
            foreach (SupplyLineADO line in this.lines)
            {
                Mps000529LineADO printLine = new Mps000529LineADO();
                printLine.SUPPLIER_ID = line.SUPPLIER_ID;
                HIS_SUPPLIER supplier;
                if (line.SUPPLIER_ID.HasValue && dicSupplier.TryGetValue(line.SUPPLIER_ID.Value, out supplier))
                {
                    printLine.SUPPLIER_CODE = supplier.SUPPLIER_CODE;
                    printLine.SUPPLIER_NAME = supplier.SUPPLIER_NAME;
                }
                printLine.IS_MATERIAL = line.IS_MATERIAL;
                printLine.KIND_NAME = line.KIND_NAME;
                printLine.TYPE_CODE = line.TYPE_CODE;
                printLine.TYPE_NAME = line.TYPE_NAME;
                printLine.SERVICE_UNIT_NAME = line.SERVICE_UNIT_NAME;
                printLine.PACKING = line.PACKING;
                printLine.AMOUNT = line.AMOUNT;
                printLine.APPROVAL_AMOUNT = line.APPROVAL_AMOUNT;
                printLine.IMP_PRICE = line.IMP_PRICE;
                printLine.IMP_VAT_RATIO = line.IMP_VAT_RATIO;
                printLine.NOTE = line.NOTE;
                result.Add(printLine);
            }
            return result;
        }
    }
}
