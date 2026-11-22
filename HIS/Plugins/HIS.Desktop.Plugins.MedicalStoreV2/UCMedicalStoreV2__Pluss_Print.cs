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
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraTreeList.Nodes;
using MOS.EFMODEL.DataModels;
using Inventec.UC.Paging;
using Inventec.Core;
using Inventec.Common.Adapter;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.LocalData;
using Inventec.Desktop.Common.Message;
using HIS.Desktop.LocalStorage.ConfigApplication;
using MOS.Filter;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Base;
using System.Collections;
using DevExpress.XtraGrid.Views.Grid;
using AutoMapper;
using HIS.Desktop.Controls.Session;
using HIS.Desktop.Plugins.MedicalStoreV2.ADO;
using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid;
using DevExpress.Skins;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.Utils;
using HIS.Desktop.Plugins.MedicalStoreV2.ChooseStore;
using HIS.Desktop.Print;
using HIS.Desktop.Utility;

namespace HIS.Desktop.Plugins.MedicalStoreV2
{
    public partial class UCMedicalStoreV2 : UserControlBase
    {
        MediRecordADO currentMediRecord = null;
        private List<MediRecordADO> printMediRecords = null;

        internal void PrintMediRecord(MediRecordADO mediRecordADO)
        {
            try
            {
                this.currentMediRecord = mediRecordADO;
                PrintProcess(PrintTypeMediRecord.IN_BARCODE_MEDI_RECORD_CODE);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void btnPrintAll_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(gridControlMediRecord.DataSource is List<MediRecordADO> source) || !source.Any())
                {
                    MessageManager.Show(Resources.ResourceMessage.KhongCoBenhAnDeIn);
                }
                else
                {
                    PrintMediRecords(source.ToList());
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void btnPrintSelected_Click(object sender, EventArgs e)
        {
            try
            {
                List<MediRecordADO> list = ((gridControlMediRecord.DataSource is List<MediRecordADO> source) ? source.Where((MediRecordADO o) => o.CheckStore).ToList() : null);
                if (list == null || !list.Any())
                {
                    MessageManager.Show(Resources.ResourceMessage.VuiLongChonBenhAnCanIn);
                }
                else
                {
                    PrintMediRecords(list);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void PrintMediRecords(List<MediRecordADO> mediRecords)
        {
            try
            {
                btnPrintAll.Enabled = false;
                btnPrintSelected.Enabled = false;
                printMediRecords = mediRecords;
                Inventec.Common.RichEditor.RichEditorStore richEditorStore = new Inventec.Common.RichEditor.RichEditorStore(HIS.Desktop.ApiConsumer.ApiConsumers.SarConsumer, HIS.Desktop.LocalStorage.ConfigSystem.ConfigSystems.URI_API_SAR, Inventec.Desktop.Common.LanguageManager.LanguageManager.GetLanguage(), HIS.Desktop.LocalStorage.Location.PrintStoreLocation.PrintTemplatePath);
                richEditorStore.RunPrintTemplate("Mps000094", DelegateRunPrinterMediRecords);
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            finally
            {
                printMediRecords = null;
                btnPrintAll.Enabled = true;
                btnPrintSelected.Enabled = true;
            }
        }

        private bool DelegateRunPrinterMediRecords(string printTypeCode, string fileName)
        {
            bool result = false;
            try
            {
                if (printMediRecords == null || !printMediRecords.Any())
                {
                    return false;
                }
                WaitingManager.Show();
                List<System.IO.MemoryStream> list = new List<System.IO.MemoryStream>();
                List<string> list2 = new List<string>();
                foreach (MediRecordADO printMediRecord in printMediRecords)
                {
                    try
                    {
                        System.IO.MemoryStream memoryStream = RenderMps000094Sheet(printMediRecord, printTypeCode, fileName);
                        if (memoryStream != null)
                        {
                            list.Add(memoryStream);
                        }
                        else
                        {
                            list2.Add(printMediRecord.STORE_CODE);
                        }
                    }
                    catch (Exception ex)
                    {
                        list2.Add(printMediRecord.STORE_CODE);
                        Inventec.Common.Logging.LogSystem.Warn(ex);
                    }
                }
                if (list2.Any())
                {
                    Inventec.Common.Logging.LogSystem.Warn("Batch print MPS000094 not rendered for STORE_CODE: " + string.Join(",", list2));
                }
                System.IO.MemoryStream memoryStream2 = (list.Any() ? MergeSheetsOnePagePerRecord(list) : null);
                WaitingManager.Hide();
                if (memoryStream2 != null)
                {
                    result = PrintMergedSheets(memoryStream2, fileName);
                }
            }
            catch (Exception ex2)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex2);
            }
            return result;
        }

        private System.IO.MemoryStream RenderMps000094Sheet(MediRecordADO mediRecord, string printTypeCode, string fileName)
        {
            MPS.ProcessorBase.Core.PrintData printData = new MPS.ProcessorBase.Core.PrintData(printTypeCode, fileName, CreateMps000094PDO(mediRecord), MPS.ProcessorBase.PrintConfig.PreviewType.SaveFile, "");
            printData.saveMemoryStream = new System.IO.MemoryStream();
            if (!MPS.MpsPrinter.Run(printData) || printData.saveMemoryStream == null || printData.saveMemoryStream.Length == 0)
            {
                return null;
            }
            printData.saveMemoryStream.Position = 0L;
            return printData.saveMemoryStream;
        }

        private System.IO.MemoryStream MergeSheetsOnePagePerRecord(List<System.IO.MemoryStream> sheets)
        {
            sheets[0].Position = 0L;
            if (sheets.Count == 1)
            {
                return sheets[0];
            }
            FlexCel.XlsAdapter.XlsFile xlsFile = new FlexCel.XlsAdapter.XlsFile(aAllowOverwritingFiles: true);
            xlsFile.Open(sheets[0]);
            int activeSheet = xlsFile.ActiveSheet;
            string internalName = FlexCel.Core.TXlsNamedRange.GetInternalName(FlexCel.Core.InternalNameRange.Print_Area);
            int num = xlsFile.FindNamedRange(internalName, activeSheet);
            FlexCel.Core.TXlsNamedRange tXlsNamedRange = ((num > 0) ? xlsFile.GetNamedRange(num) : null);
            int num2 = ((!(tXlsNamedRange != null)) ? 1 : tXlsNamedRange.Top);
            int num3 = ((!(tXlsNamedRange != null)) ? 1 : tXlsNamedRange.Left);
            int num4 = ((tXlsNamedRange != null) ? tXlsNamedRange.Bottom : xlsFile.RowCount);
            int aLastCol = ((tXlsNamedRange != null) ? tXlsNamedRange.Right : GetUsedColCount(xlsFile));
            int num5 = num4 - num2 + 1;
            FlexCel.Core.TXlsCellRange sourceRange = new FlexCel.Core.TXlsCellRange(num2, num3, num4, aLastCol);
            for (int i = 1; i < sheets.Count; i++)
            {
                FlexCel.XlsAdapter.XlsFile xlsFile2 = new FlexCel.XlsAdapter.XlsFile(aAllowOverwritingFiles: true);
                sheets[i].Position = 0L;
                xlsFile2.Open(sheets[i]);
                int num6 = num2 + num5 * i;
                xlsFile.InsertAndCopyRange(sourceRange, num6, num3, 1, FlexCel.Core.TFlxInsertMode.ShiftRowDown, FlexCel.Core.TRangeCopyMode.All, xlsFile2, activeSheet);
                xlsFile.InsertHPageBreak(num6 - 1);
            }
            int aLastRow = num2 + num5 * sheets.Count - 1;
            if (tXlsNamedRange != null)
            {
                xlsFile.SetNamedRange(new FlexCel.Core.TXlsNamedRange(tXlsNamedRange.Name, activeSheet, activeSheet, num2, num3, aLastRow, aLastCol, tXlsNamedRange.OptionFlags));
            }
            else
            {
                xlsFile.SetNamedRange(new FlexCel.Core.TXlsNamedRange(internalName, activeSheet, activeSheet, num2, num3, aLastRow, aLastCol, 32));
            }
            System.IO.MemoryStream memoryStream = new System.IO.MemoryStream();
            xlsFile.Save(memoryStream);
            memoryStream.Position = 0L;
            return memoryStream;
        }

        private int GetUsedColCount(FlexCel.XlsAdapter.XlsFile xls)
        {
            int num = 1;
            for (int i = 1; i <= xls.RowCount; i++)
            {
                num = Math.Max(num, (xls.ColCountInRow(i) <= 0) ? 1 : xls.ColFromIndex(i, xls.ColCountInRow(i)));
            }
            return num;
        }

        private bool PrintMergedSheets(System.IO.MemoryStream merged, string fileName)
        {
            bool flag = ConfigApplications.CheDoInChoCacChucNangTrongPhanMem == 2;
            bool isAllowExport = !MPS.ProcessorBase.PrintConfig.IsExportExcel.HasValue || MPS.ProcessorBase.PrintConfig.IsExportExcel.Value;
            bool isAllowEditTemplateFile = !MPS.ProcessorBase.PrintConfig.IsAllowEditTemplateFile.HasValue || MPS.ProcessorBase.PrintConfig.IsAllowEditTemplateFile.Value;
            Inventec.Common.Print.FlexCelPrintProcessor flexCelPrintProcessor = new Inventec.Common.Print.FlexCelPrintProcessor(merged, "", fileName, 1, isPreview: false, isAllowExport, null, null, null, null, null, null, isAllowEditTemplateFile, isSingleCopy: false, flag);
            if (flag)
            {
                flexCelPrintProcessor.Print();
            }
            else
            {
                flexCelPrintProcessor.PrintPreview();
            }
            return true;
        }

        private MPS.Processor.Mps000094.Mps000094PDO CreateMps000094PDO(MediRecordADO mediRecord)
        {
            V_HIS_TREATMENT_9 v_HIS_TREATMENT_ = new V_HIS_TREATMENT_9();
            v_HIS_TREATMENT_.STORE_CODE = mediRecord?.STORE_CODE;
            return new MPS.Processor.Mps000094.Mps000094PDO(v_HIS_TREATMENT_);
        }

        internal enum PrintTypeMediRecord
        {
            IN_BARCODE_MEDI_RECORD_CODE,
        }

        void PrintProcess(PrintTypeMediRecord printType)
        {
            try
            {
                Inventec.Common.RichEditor.RichEditorStore richEditorMain = new Inventec.Common.RichEditor.RichEditorStore(HIS.Desktop.ApiConsumer.ApiConsumers.SarConsumer, HIS.Desktop.LocalStorage.ConfigSystem.ConfigSystems.URI_API_SAR, Inventec.Desktop.Common.LanguageManager.LanguageManager.GetLanguage(), HIS.Desktop.LocalStorage.Location.PrintStoreLocation.PrintTemplatePath);

                switch (printType)
                {
                    case PrintTypeMediRecord.IN_BARCODE_MEDI_RECORD_CODE:
                        richEditorMain.RunPrintTemplate(PrintTypeCodeStore.PRINT_TYPE_CODE__BIEUMAU__IN_BARCODE_MEDI_RECORD_CODE__MPS000094, DelegateRunPrinter);
                        break;
                    default:
                        break;
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        bool DelegateRunPrinter(string printTypeCode, string fileName)
        {
            bool result = false;
            try
            {
                switch (printTypeCode)
                {
                    case PrintTypeCodeStore.PRINT_TYPE_CODE__BIEUMAU__IN_BARCODE_MEDI_RECORD_CODE__MPS000094:
                        LoadBieuMauInBarCode(printTypeCode, fileName, ref result);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return result;
        }

        private void LoadBieuMauInBarCode(string printTypeCode, string fileName, ref bool result)
        {
            try
            {
                WaitingManager.Show();
                MPS.Processor.Mps000094.Mps000094PDO mps = CreateMps000094PDO(currentMediRecord);

                MPS.ProcessorBase.Core.PrintData printData = null;

                if (ConfigApplications.CheDoInChoCacChucNangTrongPhanMem == 2)
                {
                    printData = new MPS.ProcessorBase.Core.PrintData(printTypeCode, fileName, mps, MPS.ProcessorBase.PrintConfig.PreviewType.ShowDialog, "");
                }
                else
                {
                    printData = new MPS.ProcessorBase.Core.PrintData(printTypeCode, fileName, mps, MPS.ProcessorBase.PrintConfig.PreviewType.ShowDialog, "");
                }
                WaitingManager.Hide();

                Inventec.Common.SignLibrary.ADO.InputADO inputADO = new HIS.Desktop.Plugins.Library.EmrGenerate.EmrGenerateProcessor().GenerateInputADOWithPrintTypeCode(currentMediRecord != null ? currentMediRecord.TDL_TREATMENT_CODES : "", printTypeCode, this.currentModule != null ? currentModule.RoomId : 0);
                printData.EmrInputADO = inputADO;

                result = MPS.MpsPrinter.Run(printData);
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
