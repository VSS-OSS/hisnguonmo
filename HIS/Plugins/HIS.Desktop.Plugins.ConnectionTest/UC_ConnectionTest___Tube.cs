using ACS.EFMODEL.DataModels;
using ACS.SDO;
using AutoMapper;
using DevExpress.CodeParser;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.Utils.Menu;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraEditors.Popup;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraPrinting;
using DevExpress.XtraRichEdit.Commands;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Columns;
using DevExpress.XtraTreeList.Nodes;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.SDO;
using EMR.TDO;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.Common;
using HIS.Desktop.Controls.Session;
using HIS.Desktop.EventLog;
using HIS.Desktop.LibraryMessage;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.ConfigApplication;
using HIS.Desktop.LocalStorage.HisConfig;
using HIS.Desktop.LocalStorage.LocalData;
using HIS.Desktop.Plugins.ConnectionTest.ADO;
using HIS.Desktop.Plugins.ConnectionTest.Config;
using HIS.Desktop.Plugins.ConnectionTest.ConnectionTest;
using HIS.Desktop.Plugins.ConnectionTest.Resources;
using HIS.Desktop.Plugins.ConnectionTest.Sda.SdaEventLogCreate;
using HIS.Desktop.Plugins.ConnectionTest.Validation;
using HIS.Desktop.Utilities.Extentions;
using HIS.Desktop.Utility;
using Inventec.Common.Adapter;
using Inventec.Common.Controls.EditorLoader;
using Inventec.Common.Logging;
using Inventec.Common.SignLibrary;
using Inventec.Common.SignLibrary.ADO;
using Inventec.Core;
using Inventec.Desktop.Common.LanguageManager;
using Inventec.Desktop.Common.Message;
using Inventec.Desktop.CustomControl.CustomGrid;
using LIS.EFMODEL.DataModels;
using LIS.Filter;
using LIS.SDO;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.SDO;
using MOS.TDO;
using MPS.ProcessorBase.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ConnectionTest
{
    public partial class UC_ConnectionTest : HIS.Desktop.Utility.UserControlBase
    {
        private const string URI_GET_TUBES = "api/LisSample/GetTubes";

        private const string MODULE_LINK_SAMPLE_INFO = "LIS.Desktop.Plugins.SampleInfo";

        private const int TUBE_GET_MAX_SAMPLE = 100;

        private TreeListColumn colTubeSampleType;

        private void InitTubeSampleTypeColumn()
        {
            try
            {
                if (LisConfigCFG.IsTubeBarcodeBySampleType && colTubeSampleType == null)
                {
                    colTubeSampleType = new TreeListColumn();
                    colTubeSampleType.Name = "colTubeSampleType";
                    colTubeSampleType.FieldName = "TUBE_SAMPLE_TYPE_NAME";
                    colTubeSampleType.Caption = "Loại mẫu";
                    colTubeSampleType.ToolTip = "Loại mẫu của dịch vụ theo Danh mục dịch vụ kỹ thuật";
                    colTubeSampleType.OptionsColumn.AllowEdit = false;
                    colTubeSampleType.OptionsColumn.AllowFocus = false;
                    colTubeSampleType.OptionsColumn.ReadOnly = true;
                    colTubeSampleType.OptionsColumn.AllowSort = false;
                    colTubeSampleType.Width = 70;
                    treeListSereServTein.Columns.Add(colTubeSampleType);
                    colTubeSampleType.VisibleIndex = ((grdColIndexName.VisibleIndex >= 0) ? (grdColIndexName.VisibleIndex + 1) : 3);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private GridColumn colTubeCodes;

        private GridColumn colRequestDepartmentName;

        private GridColumn colRequestUsername;

        // Lưới y lệnh: thêm cột Mã ống (trái cột Barcode), Khoa chỉ định, Bác sĩ chỉ định (sau Phòng chỉ định).
        // Chỉ khi bật key mã ống theo loại mẫu. Gọi lại được nhiều lần (sau mỗi lần restore layout): chỉ thêm cột 1 lần, luôn gán lại caption.
        private void InitTubeSampleGridColumns()
        {
            try
            {
                if (!LisConfigCFG.IsTubeBarcodeBySampleType)
                {
                    return;
                }
                bool isNew;
                colTubeCodes = GetOrAddSampleGridColumn("colTubeCodes", "TUBE_CODES", 120, out isNew);
                if (isNew)
                {
                    colTubeCodes.VisibleIndex = ((gridColumnBarCode.VisibleIndex >= 0) ? gridColumnBarCode.VisibleIndex : gridViewSample.VisibleColumns.Count);
                }
                colRequestDepartmentName = GetOrAddSampleGridColumn("colRequestDepartmentName", "REQUEST_DEPARTMENT_NAME", 120, out isNew);
                if (isNew)
                {
                    colRequestDepartmentName.VisibleIndex = ((gridColumn15.VisibleIndex >= 0) ? (gridColumn15.VisibleIndex + 1) : gridViewSample.VisibleColumns.Count);
                }
                colRequestUsername = GetOrAddSampleGridColumn("colRequestUsername", "REQUEST_USERNAME", 120, out isNew);
                if (isNew)
                {
                    colRequestUsername.VisibleIndex = ((colRequestDepartmentName.VisibleIndex >= 0) ? (colRequestDepartmentName.VisibleIndex + 1) : gridViewSample.VisibleColumns.Count);
                }
                colTubeCodes.Caption = GetLangValue("UC_ConnectionTest.colTubeCodes.Caption", "Mã ống");
                colTubeCodes.ToolTip = GetLangValue("UC_ConnectionTest.colTubeCodes.ToolTip", "Mã các ống của y lệnh (ống chính trước, rồi các ống phụ)");
                colRequestDepartmentName.Caption = GetLangValue("UC_ConnectionTest.colRequestDepartmentName.Caption", "Khoa chỉ định");
                colRequestUsername.Caption = GetLangValue("UC_ConnectionTest.colRequestUsername.Caption", "Bác sĩ chỉ định");
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        // Tìm cột theo Name/FieldName trước (tránh nhân đôi khi layout đã lưu có cột này), chưa có mới thêm
        private GridColumn GetOrAddSampleGridColumn(string name, string fieldName, int width, out bool isNew)
        {
            GridColumn gridColumn = gridViewSample.Columns.ColumnByName(name) ?? gridViewSample.Columns.ColumnByFieldName(fieldName);
            isNew = gridColumn == null;
            if (isNew)
            {
                gridColumn = new GridColumn();
                gridColumn.Name = name;
                gridColumn.FieldName = fieldName;
                gridColumn.Width = width;
                gridColumn.OptionsColumn.AllowEdit = false;
                gridColumn.OptionsColumn.ReadOnly = true;
                gridViewSample.Columns.Add(gridColumn);
            }
            return gridColumn;
        }

        // Gán TUBE_CODES cho các y lệnh của trang: 1 lần GetTubes (lô 100). Lỗi API thì để trống, không chặn tải lưới
        private void FillTubeCodes(List<LisSampleADO> samples)
        {
            try
            {
                if (!LisConfigCFG.IsTubeBarcodeBySampleType || samples == null || samples.Count == 0)
                {
                    return;
                }
                List<long> sampleIds = (from o in samples
                    where o != null && o.ID > 0
                    select o.ID).Distinct().ToList();
                Dictionary<long, List<TubeResultADO>> tubesBySampleIds = GetTubesBySampleIds(sampleIds);
                if (tubesBySampleIds == null || tubesBySampleIds.Count == 0)
                {
                    return;
                }
                foreach (LisSampleADO sample in samples)
                {
                    if (sample == null || !tubesBySampleIds.TryGetValue(sample.ID, out var value) || value == null)
                    {
                        continue;
                    }
                    List<string> codes = (from o in value
                        where o != null && !string.IsNullOrWhiteSpace(o.Barcode)
                        orderby o.IsMain descending
                        select o.Barcode.Trim()).Distinct().ToList();
                    sample.TUBE_CODES = ((codes.Count > 0) ? string.Join(", ", codes) : null);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private List<TestLisResultADO> ApplyTubeSampleTypeOrder(List<TestLisResultADO> list)
        {
            try
            {
                if (!LisConfigCFG.IsTubeBarcodeBySampleType || list == null || list.Count == 0)
                {
                    return list;
                }
                List<string> list2 = (from o in list
                    where o != null && !string.IsNullOrEmpty(o.SERVICE_CODE)
                    select o.SERVICE_CODE).Distinct().ToList();
                HashSet<string> hashSet = new HashSet<string>(list2);
                Dictionary<string, string> dictionary = new Dictionary<string, string>();
                List<V_HIS_SERVICE> list3 = BackendDataWorker.Get<V_HIS_SERVICE>();
                if (list3 != null)
                {
                    foreach (V_HIS_SERVICE item in list3)
                    {
                        if (item != null && !string.IsNullOrEmpty(item.SERVICE_CODE) && hashSet.Contains(item.SERVICE_CODE) && !dictionary.ContainsKey(item.SERVICE_CODE))
                        {
                            dictionary.Add(item.SERVICE_CODE, item.SAMPLE_TYPE_CODE);
                        }
                    }
                }
                Dictionary<string, LIS_SAMPLE_TYPE> sampleTypeByServiceCode = TubeSampleTypeOrderProcessor.BuildSampleTypeByServiceCode(list2, dictionary, SampleTypeAllList);
                return TubeSampleTypeOrderProcessor.Order(list, sampleTypeByServiceCode);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return list;
            }
        }

        private List<TubeResultADO> GetSampleTubes(long sampleId)
        {
            if (!LisConfigCFG.IsTubeBarcodeBySampleType || sampleId <= 0)
            {
                return null;
            }
            try
            {
                CommonParam commonParam = new CommonParam();
                TubeGetInputADO tubeGetInputADO = new TubeGetInputADO();
                tubeGetInputADO.SampleIds = new List<long> { sampleId };
                List<TubeResultADO> list = new BackendAdapter(commonParam).Post<List<TubeResultADO>>("api/LisSample/GetTubes", HIS.Desktop.ApiConsumer.ApiConsumers.LisConsumer, tubeGetInputADO, commonParam);
                if (list == null)
                {
                    LogSystem.Warn("ConnectionTest.GetTubes tra ve null. SampleId=" + sampleId);
                    return null;
                }
                return list.Where((TubeResultADO o) => o != null && o.SampleId == sampleId).ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
        }

        private bool SampleHasTubes(long sampleId)
        {
            return GetSampleTubes(sampleId)?.Any((TubeResultADO o) => !string.IsNullOrWhiteSpace(o.Barcode)) ?? false;
        }

        private bool TryPrintBarcodeByTubes()
        {
            try
            {
                if (!LisConfigCFG.IsTubeBarcodeBySampleType)
                {
                    return false;
                }
                LisSampleADO lisSampleADO = (LisSampleADO)gridViewSample.GetFocusedRow();
                if (lisSampleADO == null || !SampleHasTubes(lisSampleADO.ID))
                {
                    return false;
                }
                OpenSampleInfoForTubes(lisSampleADO);
                return true;
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool IsSampleHasTubesAfterSampleInfo(LisSampleADO row)
        {
            try
            {
                if (!LisConfigCFG.IsTubeBarcodeBySampleType || row == null)
                {
                    return false;
                }
                return SampleHasTubes(row.ID);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return false;
            }
        }

        private bool IsTubeReprintAvailable(LisSampleADO row)
        {
            try
            {
                if (!LisConfigCFG.IsTubeBarcodeBySampleType || row == null)
                {
                    return false;
                }
                return SampleHasTubes(row.ID);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return false;
            }
        }

        private void ReprintTubes(LisSampleADO row)
        {
            try
            {
                if (row != null)
                {
                    OpenSampleInfoForTubes(row);
                }
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                LogSystem.Error(ex);
            }
        }

        private void OpenSampleInfoForTubes(LisSampleADO row)
        {
            WaitingManager.Hide();
            Inventec.Desktop.Common.Modules.Module module = GlobalVariables.currentModuleRaws.Where((Inventec.Desktop.Common.Modules.Module o) => o.ModuleLink == "LIS.Desktop.Plugins.SampleInfo").FirstOrDefault();
            if (module == null)
            {
                throw new NullReferenceException("Not found module by ModuleLink = 'LIS.Desktop.Plugins.SampleInfo'");
            }
            if (!module.IsPlugin || module.ExtensionInfo == null)
            {
                throw new NullReferenceException("Module 'LIS.Desktop.Plugins.SampleInfo' is not plugin");
            }
            List<object> list = new List<object>();
            list.Add(row);
            list.Add(PluginInstance.GetModuleWithWorkingRoom(module, currentModule.RoomId, currentModule.RoomTypeId));
            object pluginInstance = PluginInstance.GetPluginInstance(PluginInstance.GetModuleWithWorkingRoom(module, currentModule.RoomId, currentModule.RoomTypeId), list);
            if (pluginInstance == null)
            {
                throw new ArgumentNullException("extenceInstance is null");
            }
            ((Form)pluginInstance).ShowDialog();
            WaitingManager.Show();
            FillDataToGridControl();
            gridViewSample.RefreshData();
            WaitingManager.Hide();
        }

        private List<V_LIS_SAMPLE> ExpandTubesForAggregatePrint(List<V_LIS_SAMPLE> samples)
        {
            try
            {
                if (!LisConfigCFG.IsTubeBarcodeBySampleType || samples == null || samples.Count == 0)
                {
                    return samples;
                }
                Dictionary<long, List<TubeResultADO>> tubesBySampleIds = GetTubesBySampleIds(samples.Select((V_LIS_SAMPLE o) => o.ID).Distinct().ToList());
                if (tubesBySampleIds == null || tubesBySampleIds.Count == 0)
                {
                    return samples;
                }
                List<V_LIS_SAMPLE> list = new List<V_LIS_SAMPLE>();
                foreach (V_LIS_SAMPLE sample in samples)
                {
                    if (!tubesBySampleIds.TryGetValue(sample.ID, out var value) || value == null || !value.Any((TubeResultADO o) => !string.IsNullOrWhiteSpace(o.Barcode)))
                    {
                        list.Add(sample);
                        continue;
                    }
                    foreach (TubeResultADO item in from o in value
                        where !string.IsNullOrWhiteSpace(o.Barcode)
                        orderby o.IsMain descending
                        select o)
                    {
                        V_LIS_SAMPLE v_LIS_SAMPLE = new V_LIS_SAMPLE();
                        Inventec.Common.Mapper.DataObjectMapper.Map<V_LIS_SAMPLE>(v_LIS_SAMPLE, sample);
                        LIS_SAMPLE_TYPE lIS_SAMPLE_TYPE = FindTubeSampleType(item.SampleTypeId);
                        v_LIS_SAMPLE.BARCODE = item.Barcode;
                        v_LIS_SAMPLE.SAMPLE_TYPE_ID = item.SampleTypeId;
                        v_LIS_SAMPLE.SAMPLE_TYPE_CODE = lIS_SAMPLE_TYPE?.SAMPLE_TYPE_CODE;
                        v_LIS_SAMPLE.SAMPLE_TYPE_NAME = lIS_SAMPLE_TYPE?.SAMPLE_TYPE_NAME;
                        v_LIS_SAMPLE.TUBE_TYPE_NAME = lIS_SAMPLE_TYPE?.TUBE_TYPE_NAME;
                        list.Add(v_LIS_SAMPLE);
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return samples;
            }
        }

        private Dictionary<long, List<TubeResultADO>> GetTubesBySampleIds(List<long> sampleIds)
        {
            if (!LisConfigCFG.IsTubeBarcodeBySampleType || sampleIds == null || sampleIds.Count == 0)
            {
                return null;
            }
            Dictionary<long, List<TubeResultADO>> dictionary = new Dictionary<long, List<TubeResultADO>>();
            try
            {
                for (int i = 0; i < sampleIds.Count; i += 100)
                {
                    CommonParam commonParam = new CommonParam();
                    TubeGetInputADO tubeGetInputADO = new TubeGetInputADO();
                    tubeGetInputADO.SampleIds = sampleIds.Skip(i).Take(100).ToList();
                    List<TubeResultADO> list = new BackendAdapter(commonParam).Post<List<TubeResultADO>>("api/LisSample/GetTubes", HIS.Desktop.ApiConsumer.ApiConsumers.LisConsumer, tubeGetInputADO, commonParam);
                    if (list == null)
                    {
                        LogSystem.Warn("ConnectionTest.GetTubes (in gop) tra ve null");
                        return null;
                    }
                    foreach (TubeResultADO item in list.Where((TubeResultADO o) => o != null))
                    {
                        if (!dictionary.TryGetValue(item.SampleId, out var value))
                        {
                            value = new List<TubeResultADO>();
                            dictionary.Add(item.SampleId, value);
                        }
                        value.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
            return dictionary;
        }

        private LIS_SAMPLE_TYPE FindTubeSampleType(long sampleTypeId)
        {
            LIS_SAMPLE_TYPE lIS_SAMPLE_TYPE = ((SampleTypeAllList != null) ? SampleTypeAllList.FirstOrDefault((LIS_SAMPLE_TYPE o) => o != null && o.ID == sampleTypeId) : null);
            if (lIS_SAMPLE_TYPE == null)
            {
                try
                {
                    lIS_SAMPLE_TYPE = BackendDataWorker.Get<LIS_SAMPLE_TYPE>()?.FirstOrDefault((LIS_SAMPLE_TYPE o) => o != null && o.ID == sampleTypeId);
                }
                catch (Exception ex)
                {
                    LogSystem.Warn(ex);
                }
            }
            return lIS_SAMPLE_TYPE;
        }

        private void AddTubeBarcodesForMachineResult(List<string> barcodes)
        {
            try
            {
                if (!LisConfigCFG.IsTubeBarcodeBySampleType || barcodes == null || rowSample == null)
                {
                    return;
                }
                List<TubeResultADO> sampleTubes = GetSampleTubes(rowSample.ID);
                if (sampleTubes == null)
                {
                    return;
                }
                foreach (TubeResultADO item in sampleTubes)
                {
                    if (!string.IsNullOrWhiteSpace(item.Barcode) && !barcodes.Contains(item.Barcode))
                    {
                        barcodes.Add(item.Barcode);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }
    }
}
