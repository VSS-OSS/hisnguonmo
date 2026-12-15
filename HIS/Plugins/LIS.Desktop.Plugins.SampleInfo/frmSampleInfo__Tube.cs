using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Dynamic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ACS.EFMODEL.DataModels;
using Bartender.PrintClient;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.Controls.Session;
using HIS.Desktop.Library.CacheClient;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.ConfigSystem;
using HIS.Desktop.LocalStorage.LocalData;
using HIS.Desktop.LocalStorage.Location;
using HIS.Desktop.Plugins.Library.PrintServiceReq;
using HIS.Desktop.Utility;
using Inventec.Common.Adapter;
using Inventec.Common.Controls.EditorLoader;
using Inventec.Common.DateTime;
using Inventec.Common.Logging;
using Inventec.Common.Mapper;
using Inventec.Common.RichEditor;
using Inventec.Common.String;
using Inventec.Core;
using Inventec.Desktop.Common.LanguageManager;
using Inventec.Desktop.Common.Message;
using Inventec.Desktop.Common.Modules;
using Inventec.UC.Login.Base;
using LIS.Desktop.Plugins.SampleInfo.ADO;
using LIS.Desktop.Plugins.SampleInfo.Config;
using LIS.Desktop.Plugins.SampleInfo.Validation;
using LIS.EFMODEL.DataModels;
using LIS.Filter;
using LIS.SDO;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.SDO;
using MPS;
using MPS.Processor.Mps000077.PDO;
using MPS.ProcessorBase;
using MPS.ProcessorBase.Core;

namespace LIS.Desktop.Plugins.SampleInfo
{
    public partial class frmSampleInfo : FormBase
    {
        private enum TubeEnsureResult
        {
            NotApplicable,
            Ok,
            Failed
        }

        private const string URI_TUBE_SAMPLE_SERVICE_GET = "api/LisSampleService/Get";

        private const string URI_SET_TUBES = "api/LisSample/SetTubes";

        private const string URI_GET_TUBES = "api/LisSample/GetTubes";

        private const int TUBE_FORM_MIN_WIDTH = 780;

        private const int TUBE_GRID_HEIGHT = 170;

        private const string MSG_TUBE_TITLE = "Thông báo";

        private const string MSG_TUBE_UNASSIGNED = "Còn dịch vụ chưa có loại mẫu, vui lòng chọn";

        private const string MSG_TUBE_MAIN_NOT_IN_GROUPS = "Loại mẫu phải là một trong các loại mẫu của Danh sách ống";

        private const string MSG_TUBE_NOT_TAKEN = "Mẫu chưa lấy, chưa có mã ống. Vui lòng lưu lấy mẫu trước khi in barcode";

        private const string MSG_TUBE_SET_FAILED_SAVE = "Không cấp được mã ống. Vui lòng bấm In barcode để cấp lại";

        private const string MSG_TUBE_SET_FAILED_PRINT = "Không cấp được mã ống, đã in tem theo barcode mẫu";

        private const string MSG_TUBE_NONE_CHECKED = "Chưa chọn ống cần in";

        private const string MSG_TUBE_SET_NOT_TAKEN = "Mẫu chưa lấy, chưa thể cấp mã ống";

        private const string MSG_TUBE_SET_NOT_APPLICABLE = "Mẫu không áp dụng cấp mã ống theo loại mẫu";

        private List<LIS_SAMPLE_SERVICE> tubeSampleServices;

        private Dictionary<string, string> tubeHisSampleTypeCodes;

        private List<TubeResultADO> tubeExistingTubes = new List<TubeResultADO>();

        private Dictionary<string, long> tubeManualSampleTypes = new Dictionary<string, long>();

        private TubeBuildResult tubeBuild;

        private bool tubeMainChosenByUser = false;

        private bool isTubeRebuilding = false;

        private TubeEnsureResult? tubeEnsureResultOfSave;

        private string tubeEnsureMessageOfSave;

        private GridControl gridControlTube;

        private GridView gridViewTube;

        private LayoutControlItem lciTubeGrid;

        private RepositoryItemCheckEdit repositoryTubePrint;

        private RepositoryItemLookUpEdit repositoryTubeSampleType;

        private RepositoryItemMemoEdit repositoryTubeText;

        private Font tubeBoldFont;

        internal bool IsTubeMode { get; private set; }

        private void InitTubeMode()
        {
            try
            {
                IsTubeMode = false;
                if (!IsTubeModeAllowedBySample())
                {
                    return;
                }
                tubeSampleServices = LoadTubeSampleServices();
                if (tubeSampleServices == null || tubeSampleServices.Count == 0)
                {
                    return;
                }
                tubeHisSampleTypeCodes = BuildHisSampleTypeCodes(tubeSampleServices);
                List<TubeResultADO> tubesFromLis = GetTubesFromLis(sample.ID);
                tubeExistingTubes = tubesFromLis ?? new List<TubeResultADO>();
                TubeBuildResult tubeBuildResult = BuildTubes(null);
                bool flag = tubeExistingTubes.Count > 0 || tubeBuildResult.GroupCount >= 2 || tubeBuildResult.WarningCount > 0;
                LogSystem.Info("SampleInfo.InitTubeMode. SampleId=" + sample.ID + ", ExistingTubes=" + tubeExistingTubes.Count + ", Groups=" + tubeBuildResult.GroupCount + ", Unassigned=" + tubeBuildResult.WarningCount + ", Enable=" + flag);
                if (flag)
                {
                    tubeBuild = tubeBuildResult;
                    CreateTubeGrid();
                    IsTubeMode = true;
                    if (tubeBuildResult.MainSampleTypeId.HasValue)
                    {
                        ApplyTubeMainSampleType(tubeBuildResult.MainSampleTypeId);
                    }
                    BindTubeRows();
                    UpdateTubeControlState();
                    cboSampleType.EditValueChanged += cboSampleType_TubeEditValueChanged;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private bool IsTubeModeAllowedBySample()
        {
            return LisConfigCFG.IS_TUBE_BARCODE_BY_SAMPLE_TYPE == "1" && LisConfigCFG.IS_AUTO_CREATE_BARCODE == "1" && (sampleList == null || sampleList.Count == 0) && sample != null && sample.ID > 0 && sample.IS_ANTIBIOTIC_RESISTANCE != 1 && sample.IS_AGGREGATION != 1 && !sample.AGGREGATE_SAMPLE_ID.HasValue;
        }

        private List<LIS_SAMPLE_SERVICE> LoadTubeSampleServices()
        {
            List<LIS_SAMPLE_SERVICE> list = null;
            try
            {
                CommonParam commonParam = new CommonParam();
                LisSampleServiceFilter lisSampleServiceFilter = new LisSampleServiceFilter();
                lisSampleServiceFilter.SAMPLE_ID = sample.ID;
                return new BackendAdapter(commonParam).Get<List<LIS_SAMPLE_SERVICE>>("api/LisSampleService/Get", HIS.Desktop.ApiConsumer.ApiConsumers.LisConsumer, lisSampleServiceFilter, commonParam);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
        }

        private Dictionary<string, string> BuildHisSampleTypeCodes(List<LIS_SAMPLE_SERVICE> services)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            try
            {
                HashSet<string> hashSet = new HashSet<string>(from o in services
                    where o != null && !string.IsNullOrWhiteSpace(o.SERVICE_CODE)
                    select o.SERVICE_CODE);
                List<V_HIS_SERVICE> list = BackendDataWorker.Get<V_HIS_SERVICE>();
                if (list == null)
                {
                    return dictionary;
                }
                foreach (V_HIS_SERVICE item in list)
                {
                    if (item != null && !string.IsNullOrWhiteSpace(item.SERVICE_CODE) && hashSet.Contains(item.SERVICE_CODE) && !dictionary.ContainsKey(item.SERVICE_CODE))
                    {
                        dictionary.Add(item.SERVICE_CODE, item.SAMPLE_TYPE_CODE);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
            return dictionary;
        }

        private LIS_SAMPLE_TYPE GetTubeSampleTypeFromCache(long id)
        {
            try
            {
                return BackendDataWorker.Get<LIS_SAMPLE_TYPE>()?.FirstOrDefault((LIS_SAMPLE_TYPE o) => o != null && o.ID == id);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
        }

        private TubeBuildResult BuildTubes(long? requestedMainSampleTypeId)
        {
            Dictionary<long, bool> dictionary = null;
            if (tubeBuild != null)
            {
                dictionary = new Dictionary<long, bool>();
                foreach (TubeRowADO item in tubeBuild.Rows.Where((TubeRowADO o) => !o.IsWarning && o.SampleTypeId.HasValue))
                {
                    if (!dictionary.ContainsKey(item.SampleTypeId.Value))
                    {
                        dictionary.Add(item.SampleTypeId.Value, item.IsPrint);
                    }
                }
            }
            return TubeGroupingProcessor.Build(tubeSampleServices, tubeHisSampleTypeCodes, sampleTypes, GetTubeSampleTypeFromCache, tubeExistingTubes, tubeManualSampleTypes, requestedMainSampleTypeId, scanTime.HasValue, dictionary);
        }

        private void CreateTubeGrid()
        {
            repositoryTubePrint = new RepositoryItemCheckEdit();
            repositoryTubePrint.AutoHeight = false;
            repositoryTubeSampleType = new RepositoryItemLookUpEdit();
            repositoryTubeSampleType.AutoHeight = false;
            repositoryTubeSampleType.ValueMember = "ID";
            repositoryTubeSampleType.DisplayMember = "SAMPLE_TYPE_NAME";
            repositoryTubeSampleType.NullText = "Chọn loại mẫu";
            repositoryTubeSampleType.ShowHeader = false;
            repositoryTubeSampleType.Columns.Add(new LookUpColumnInfo("SAMPLE_TYPE_CODE", "", 70));
            repositoryTubeSampleType.Columns.Add(new LookUpColumnInfo("SAMPLE_TYPE_NAME", "", 200));
            repositoryTubeSampleType.PopupWidth = 300;
            repositoryTubeSampleType.TextEditStyle = TextEditStyles.Standard;
            repositoryTubeSampleType.SearchMode = SearchMode.AutoFilter;
            repositoryTubeText = new RepositoryItemMemoEdit();
            repositoryTubeText.ReadOnly = true;
            gridControlTube = new GridControl();
            gridViewTube = new GridView(gridControlTube);
            gridControlTube.Name = "gridControlTube";
            gridControlTube.MainView = gridViewTube;
            gridControlTube.RepositoryItems.AddRange(new RepositoryItem[3] { repositoryTubePrint, repositoryTubeSampleType, repositoryTubeText });
            gridViewTube.Name = "gridViewTube";
            gridViewTube.OptionsView.ShowGroupPanel = false;
            gridViewTube.OptionsView.ShowIndicator = false;
            gridViewTube.OptionsView.ColumnAutoWidth = true;
            gridViewTube.OptionsView.RowAutoHeight = true;
            gridViewTube.OptionsCustomization.AllowFilter = false;
            gridViewTube.OptionsCustomization.AllowSort = false;
            gridViewTube.OptionsCustomization.AllowGroup = false;
            gridViewTube.OptionsMenu.EnableColumnMenu = false;
            gridViewTube.OptionsDetail.EnableMasterViewMode = false;
            gridViewTube.OptionsBehavior.EditorShowMode = EditorShowMode.MouseDown;
            gridViewTube.Columns.Add(CreateTubeColumn("IsPrint", "In", 35, 0, repositoryTubePrint));
            gridViewTube.Columns.Add(CreateTubeColumn("SampleTypeId", "Loại mẫu", 130, 1, repositoryTubeSampleType));
            gridViewTube.Columns.Add(CreateTubeColumn("TubeText", "Ống", 110, 2, null));
            gridViewTube.Columns.Add(CreateTubeColumn("ServiceNames", "Xét nghiệm", 280, 3, repositoryTubeText));
            gridViewTube.Columns.Add(CreateTubeColumn("Barcode", "Mã ống", 95, 4, null));
            gridViewTube.ShowingEditor += gridViewTube_ShowingEditor;
            gridViewTube.CustomColumnDisplayText += gridViewTube_CustomColumnDisplayText;
            gridViewTube.RowCellStyle += gridViewTube_RowCellStyle;
            gridViewTube.CellValueChanged += gridViewTube_CellValueChanged;
            int num = base.Height;
            int num2 = base.Width;
            layoutControl1.BeginUpdate();
            try
            {
                lciTubeGrid = layoutControlGroup1.AddItem("Danh sách ống:", gridControlTube, layoutControlItem11, InsertType.Bottom);
                lciTubeGrid.Name = "lciTubeGrid";
                lciTubeGrid.TextLocation = Locations.Top;
                lciTubeGrid.SizeConstraintsType = SizeConstraintsType.Custom;
                lciTubeGrid.MinSize = new Size(200, 170);
                lciTubeGrid.MaxSize = new Size(0, 0);
            }
            finally
            {
                layoutControl1.EndUpdate();
            }
            int num3 = Math.Max(num2, 780);
            int num4 = num + 170 + 20;
            base.Size = new Size(num3, num4);
            try
            {
                Rectangle workingArea = Screen.FromControl(this).WorkingArea;
                int val = base.Left - (num3 - num2) / 2;
                int val2 = base.Top - (num4 - num) / 2;
                val = Math.Max(workingArea.Left, Math.Min(val, workingArea.Right - num3));
                val2 = Math.Max(workingArea.Top, Math.Min(val2, workingArea.Bottom - num4));
                base.Location = new Point(val, val2);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private GridColumn CreateTubeColumn(string fieldName, string caption, int width, int visibleIndex, RepositoryItem editor)
        {
            GridColumn gridColumn = new GridColumn();
            gridColumn.FieldName = fieldName;
            gridColumn.Caption = caption;
            gridColumn.Name = "colTube" + fieldName;
            gridColumn.Width = width;
            gridColumn.Visible = true;
            gridColumn.VisibleIndex = visibleIndex;
            gridColumn.OptionsColumn.AllowSort = DefaultBoolean.False;
            gridColumn.OptionsFilter.AllowFilter = false;
            if (editor != null)
            {
                gridColumn.ColumnEdit = editor;
            }
            if (fieldName != "IsPrint" && fieldName != "SampleTypeId")
            {
                gridColumn.OptionsColumn.AllowEdit = false;
            }
            return gridColumn;
        }

        private void BindTubeRows()
        {
            if (gridControlTube != null && tubeBuild != null)
            {
                repositoryTubeSampleType.DataSource = ((sampleTypes != null) ? sampleTypes.Where((LIS_SAMPLE_TYPE o) => o != null && o.IS_ACTIVE == 1).ToList() : new List<LIS_SAMPLE_TYPE>());
                gridControlTube.DataSource = null;
                gridControlTube.DataSource = tubeBuild.Rows;
            }
        }

        private void gridViewTube_ShowingEditor(object sender, CancelEventArgs e)
        {
            try
            {
                TubeRowADO tubeRowADO = gridViewTube.GetFocusedRow() as TubeRowADO;
                GridColumn focusedColumn = gridViewTube.FocusedColumn;
                if (tubeRowADO == null || focusedColumn == null)
                {
                    e.Cancel = true;
                }
                else if (focusedColumn.FieldName == "SampleTypeId")
                {
                    e.Cancel = !tubeRowADO.IsWarning;
                }
                else if (focusedColumn.FieldName == "IsPrint")
                {
                    e.Cancel = tubeRowADO.IsWarning;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void gridViewTube_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            try
            {
                if (e.Column != null && !(e.Column.FieldName != "SampleTypeId") && e.ListSourceRowIndex >= 0 && tubeBuild != null && e.ListSourceRowIndex < tubeBuild.Rows.Count)
                {
                    TubeRowADO tubeRowADO = tubeBuild.Rows[e.ListSourceRowIndex];
                    if (tubeRowADO != null && !tubeRowADO.IsWarning)
                    {
                        e.DisplayText = tubeRowADO.SampleTypeName ?? tubeRowADO.SampleTypeCode ?? "";
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void gridViewTube_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            try
            {
                if (!(gridViewTube.GetRow(e.RowHandle) is TubeRowADO tubeRowADO))
                {
                    return;
                }
                if (tubeRowADO.IsWarning)
                {
                    e.Appearance.BackColor = Color.LightYellow;
                    e.Appearance.ForeColor = Color.Maroon;
                }
                else if (tubeRowADO.IsMain)
                {
                    if (tubeBoldFont == null)
                    {
                        tubeBoldFont = new Font(e.Appearance.Font, FontStyle.Bold);
                    }
                    e.Appearance.Font = tubeBoldFont;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void gridViewTube_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            try
            {
                if (e.Column == null || e.Column.FieldName != "SampleTypeId" || !(gridViewTube.GetRow(e.RowHandle) is TubeRowADO tubeRowADO) || !tubeRowADO.IsWarning || tubeRowADO.ServiceCodes == null || tubeRowADO.ServiceCodes.Count == 0 || e.Value == null)
                {
                    return;
                }
                long num = System.Convert.ToInt64(e.Value);
                if (num > 0)
                {
                    tubeManualSampleTypes[tubeRowADO.ServiceCodes[0]] = num;
                    BeginInvoke((Action)delegate
                    {
                        RebuildTubeRows();
                    });
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void cboSampleType_TubeEditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (IsTubeMode && !isTubeRebuilding)
                {
                    tubeMainChosenByUser = true;
                    RebuildTubeRows();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void RebuildTubeRows()
        {
            if (!IsTubeMode)
            {
                return;
            }
            isTubeRebuilding = true;
            try
            {
                long? requestedMainSampleTypeId = null;
                if (tubeMainChosenByUser && cboSampleType.EditValue != null)
                {
                    requestedMainSampleTypeId = System.Convert.ToInt64(cboSampleType.EditValue);
                }
                tubeBuild = BuildTubes(requestedMainSampleTypeId);
                if (!tubeMainChosenByUser && tubeBuild.MainSampleTypeId.HasValue)
                {
                    ApplyTubeMainSampleType(tubeBuild.MainSampleTypeId);
                }
                BindTubeRows();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            finally
            {
                isTubeRebuilding = false;
            }
        }

        private void ApplyTubeMainSampleType(long? sampleTypeId)
        {
            bool flag = isTubeRebuilding;
            isTubeRebuilding = true;
            try
            {
                if (sampleTypeId.HasValue && (cboSampleType.EditValue == null || System.Convert.ToInt64(cboSampleType.EditValue) != sampleTypeId.Value))
                {
                    cboSampleType.EditValue = sampleTypeId.Value;
                }
            }
            finally
            {
                isTubeRebuilding = flag;
            }
        }

        private void UpdateTubeControlState()
        {
            bool readOnly = tubeExistingTubes != null && tubeExistingTubes.Count > 0;
            cboSampleType.ReadOnly = readOnly;
            txtSampleTypeCode.ReadOnly = readOnly;
            txtBarcode.ReadOnly = true;
            if (!IsTubeSampleTaken())
            {
                btnPrint.Enabled = false;
            }
        }

        private bool IsTubeSampleTaken()
        {
            return sample != null && sample.SAMPLE_STT_ID != 1 && sample.SAMPLE_STT_ID != 6;
        }

        private void PostTubeEditor()
        {
            try
            {
                if (gridViewTube != null)
                {
                    gridViewTube.PostEditor();
                    gridViewTube.CloseEditor();
                    gridViewTube.UpdateCurrentRow();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void FocusFirstTubeWarningRow()
        {
            try
            {
                if (gridViewTube != null && tubeBuild != null)
                {
                    int num = tubeBuild.Rows.FindIndex((TubeRowADO o) => o.IsWarning);
                    if (num >= 0)
                    {
                        gridViewTube.FocusedRowHandle = gridViewTube.GetRowHandle(num);
                        gridViewTube.FocusedColumn = gridViewTube.Columns["SampleTypeId"];
                        gridControlTube.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private bool ValidateTubesBeforeSave()
        {
            tubeEnsureResultOfSave = null;
            tubeEnsureMessageOfSave = null;
            PostTubeEditor();
            if (sample != null && !string.IsNullOrWhiteSpace(sample.BARCODE) && !string.Equals((txtBarcode.Text ?? "").Trim(), sample.BARCODE, StringComparison.Ordinal))
            {
                LogSystem.Warn("SampleInfo che do ong: o barcode khac barcode mau, tra ve barcode mau. SampleId=" + sample.ID);
                txtBarcode.Text = sample.BARCODE;
            }
            if (tubeBuild == null)
            {
                return true;
            }
            if (tubeBuild.WarningCount > 0)
            {
                WaitingManager.Hide();
                XtraMessageBox.Show("Còn dịch vụ chưa có loại mẫu, vui lòng chọn", "Thông báo");
                FocusFirstTubeWarningRow();
                return false;
            }
            if (tubeBuild.GroupCount >= 2 && !tubeBuild.IsMainInGroups)
            {
                WaitingManager.Hide();
                XtraMessageBox.Show("Loại mẫu phải là một trong các loại mẫu của Danh sách ống", "Thông báo");
                return false;
            }
            return true;
        }

        private void SetTubesAfterSave()
        {
            try
            {
                tubeEnsureResultOfSave = EnsureTubes(out var message);
                tubeEnsureMessageOfSave = message;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                tubeEnsureResultOfSave = TubeEnsureResult.Failed;
            }
        }

        private void ShowTubeWarningAfterSave()
        {
            try
            {
                if (tubeEnsureResultOfSave == TubeEnsureResult.Failed)
                {
                    ShowTubeWarning("Không cấp được mã ống. Vui lòng bấm In barcode để cấp lại", tubeEnsureMessageOfSave);
                }
                tubeEnsureResultOfSave = null;
                tubeEnsureMessageOfSave = null;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void ShowTubeWarning(string message, string detail)
        {
            WaitingManager.Hide();
            string text = (string.IsNullOrWhiteSpace(detail) ? message : (message + ". " + detail));
            XtraMessageBox.Show(text, "Thông báo");
        }

        private TubeEnsureResult EnsureTubes(out string message)
        {
            message = null;
            PostTubeEditor();
            if (tubeBuild == null || tubeBuild.GroupCount < 2)
            {
                return TubeEnsureResult.NotApplicable;
            }
            if (!tubeBuild.HasServiceWithoutTube && tubeBuild.Rows.Where((TubeRowADO o) => !o.IsWarning).All((TubeRowADO o) => !string.IsNullOrWhiteSpace(o.Barcode)))
            {
                return TubeEnsureResult.Ok;
            }
            if (!tubeBuild.IsMainInGroups)
            {
                message = "Loại mẫu phải là một trong các loại mẫu của Danh sách ống";
                return TubeEnsureResult.Failed;
            }
            if (sample.SAMPLE_STT_ID != 2 && sample.SAMPLE_STT_ID != 5)
            {
                message = ((sample.SAMPLE_STT_ID == 1) ? "Mẫu chưa lấy, chưa thể cấp mã ống" : "Mẫu không áp dụng cấp mã ống theo loại mẫu");
                LogSystem.Info("SampleInfo.SetTubes bo qua vi trang thai mau. SampleId=" + sample.ID + ", SAMPLE_STT_ID=" + sample.SAMPLE_STT_ID);
                return TubeEnsureResult.Failed;
            }
            TubeSetInputADO tubeSetInputADO = new TubeSetInputADO();
            tubeSetInputADO.SampleId = sample.ID;
            tubeSetInputADO.MainSampleTypeId = tubeBuild.MainSampleTypeId.Value;
            tubeSetInputADO.Groups = TubeGroupingProcessor.BuildGroupInputs(tubeBuild);
            CommonParam commonParam = new CommonParam();
            List<TubeResultADO> list = null;
            try
            {
                LogSystem.Info("SampleInfo.SetTubes. SampleId=" + tubeSetInputADO.SampleId + ", MainSampleTypeId=" + tubeSetInputADO.MainSampleTypeId + ", Groups=" + tubeSetInputADO.Groups.Count);
                list = new BackendAdapter(commonParam).Post<List<TubeResultADO>>("api/LisSample/SetTubes", HIS.Desktop.ApiConsumer.ApiConsumers.LisConsumer, tubeSetInputADO, commonParam);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                list = null;
            }
            message = GetTubeParamMessage(commonParam);
            if (list == null)
            {
                LogSystem.Warn("SampleInfo.SetTubes that bai. SampleId=" + tubeSetInputADO.SampleId);
                return TubeEnsureResult.Failed;
            }
            tubeExistingTubes = list.Where((TubeResultADO o) => o != null && o.SampleId == sample.ID).ToList();
            RebuildTubeRows();
            UpdateTubeControlState();
            RefreshTubeCodesText(tubeExistingTubes);
            if (tubeBuild.HasServiceWithoutTube || tubeBuild.Rows.Where((TubeRowADO o) => !o.IsWarning).Any((TubeRowADO o) => string.IsNullOrWhiteSpace(o.Barcode)))
            {
                LogSystem.Warn("SampleInfo.SetTubes tra ve thieu ma ong. SampleId=" + tubeSetInputADO.SampleId);
                return TubeEnsureResult.Failed;
            }
            return TubeEnsureResult.Ok;
        }

        private List<TubeResultADO> GetTubesFromLis(long sampleId)
        {
            try
            {
                CommonParam commonParam = new CommonParam();
                TubeGetInputADO tubeGetInputADO = new TubeGetInputADO();
                tubeGetInputADO.SampleIds = new List<long> { sampleId };
                List<TubeResultADO> list = new BackendAdapter(commonParam).Post<List<TubeResultADO>>("api/LisSample/GetTubes", HIS.Desktop.ApiConsumer.ApiConsumers.LisConsumer, tubeGetInputADO, commonParam);
                if (list == null)
                {
                    LogSystem.Warn("SampleInfo.GetTubes tra ve null. SampleId=" + sampleId);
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

        private string GetTubeParamMessage(CommonParam param)
        {
            try
            {
                if (param != null && param.Messages != null && param.Messages.Count > 0)
                {
                    return string.Join(". ", param.Messages.Where((string o) => !string.IsNullOrWhiteSpace(o)).Distinct());
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
            return null;
        }

        private bool PrintTubes(ref string warning)
        {
            PostTubeEditor();
            if (tubeBuild == null)
            {
                return false;
            }
            if (tubeBuild.WarningCount > 0)
            {
                WaitingManager.Hide();
                XtraMessageBox.Show("Còn dịch vụ chưa có loại mẫu, vui lòng chọn", "Thông báo");
                FocusFirstTubeWarningRow();
                return true;
            }
            if (tubeBuild.GroupCount < 2)
            {
                return false;
            }
            if (!IsTubeSampleTaken())
            {
                WaitingManager.Hide();
                XtraMessageBox.Show("Mẫu chưa lấy, chưa có mã ống. Vui lòng lưu lấy mẫu trước khi in barcode", "Thông báo");
                return true;
            }
            string message = null;
            TubeEnsureResult tubeEnsureResult;
            if (IsSaveAndPrint && tubeEnsureResultOfSave.HasValue)
            {
                tubeEnsureResult = tubeEnsureResultOfSave.Value;
                message = tubeEnsureMessageOfSave;
            }
            else
            {
                tubeEnsureResult = EnsureTubes(out message);
            }
            tubeEnsureResultOfSave = null;
            tubeEnsureMessageOfSave = null;
            switch (tubeEnsureResult)
            {
            case TubeEnsureResult.NotApplicable:
                return false;
            case TubeEnsureResult.Failed:
                warning = (string.IsNullOrWhiteSpace(message) ? "Không cấp được mã ống, đã in tem theo barcode mẫu" : ("Không cấp được mã ống, đã in tem theo barcode mẫu. " + message));
                return false;
            default:
            {
                List<TubeRowADO> tubes = tubeBuild.Rows.Where((TubeRowADO o) => !o.IsWarning && o.IsPrint && !string.IsNullOrWhiteSpace(o.Barcode)).ToList();
                if (tubes.Count == 0)
                {
                    WaitingManager.Hide();
                    XtraMessageBox.Show("Chưa chọn ống cần in", "Thông báo");
                    return true;
                }
                if (LisConfigCFG.PRINT_BARCODE_BY_BARTENDER == "1")
                {
                    PrintTubesByBartender(tubes);
                }
                else
                {
                    RichEditorStore richEditorStore = new RichEditorStore(HIS.Desktop.ApiConsumer.ApiConsumers.SarConsumer, ConfigSystems.URI_API_SAR, LanguageManager.GetLanguage(), PrintStoreLocation.PrintTemplatePath);
                    richEditorStore.RunPrintTemplate("Mps000077", (string printTypeCode, string fileName) => DelegateRunPrinterTubes(printTypeCode, fileName, tubes));
                }
                return true;
            }
            }
        }

        private bool DelegateRunPrinterTubes(string printTypeCode, string fileName, List<TubeRowADO> tubes)
        {
            bool result = true;
            try
            {
                HisServiceReqViewFilter hisServiceReqViewFilter = new HisServiceReqViewFilter();
                hisServiceReqViewFilter.SERVICE_REQ_CODE = sample.SERVICE_REQ_CODE;
                V_HIS_SERVICE_REQ hisServiceReq = new BackendAdapter(new CommonParam()).Get<List<V_HIS_SERVICE_REQ>>("api/HisServiceReq/GetView", HIS.Desktop.ApiConsumer.ApiConsumers.MosConsumer, hisServiceReqViewFilter, null)?.FirstOrDefault();
                LisSampleViewFilter lisSampleViewFilter = new LisSampleViewFilter();
                lisSampleViewFilter.ID = sample.ID;
                V_LIS_SAMPLE v_LIS_SAMPLE = new BackendAdapter(new CommonParam()).Get<List<V_LIS_SAMPLE>>("api/LisSample/GetView", HIS.Desktop.ApiConsumer.ApiConsumers.LisConsumer, lisSampleViewFilter, null)?.FirstOrDefault();
                if (v_LIS_SAMPLE == null)
                {
                    v_LIS_SAMPLE = sample;
                }
                LisSampleServiceViewFilter lisSampleServiceViewFilter = new LisSampleServiceViewFilter();
                lisSampleServiceViewFilter.SAMPLE_ID = sample.ID;
                List<V_LIS_SAMPLE_SERVICE> sampleServices = new BackendAdapter(new CommonParam()).Get<List<V_LIS_SAMPLE_SERVICE>>("api/LisSampleService/GetView", HIS.Desktop.ApiConsumer.ApiConsumers.LisConsumer, lisSampleServiceViewFilter, null);
                string printerName = "";
                if (GlobalVariables.dicPrinter.ContainsKey(printTypeCode))
                {
                    printerName = GlobalVariables.dicPrinter[printTypeCode];
                }
                bool flag = IsSaveAndPrint || tubes.Count > 1;
                foreach (TubeRowADO tube in tubes)
                {
                    V_LIS_SAMPLE currentBarCode = TubeGroupingProcessor.BuildTubeLabelSample(v_LIS_SAMPLE, tube);
                    List<V_LIS_SAMPLE_SERVICE> lisSampleServices = TubeGroupingProcessor.FilterServicesForTube(sampleServices, tube);
                    Mps000077PDO data = new Mps000077PDO(currentBarCode, hisServiceReq, lisSampleServices);
                    PrintData printData = new PrintData(printTypeCode, fileName, data, (!flag) ? MPS.ProcessorBase.PrintConfig.PreviewType.ShowDialog : MPS.ProcessorBase.PrintConfig.PreviewType.PrintNow, printerName);
                    if (!MpsPrinter.Run(printData))
                    {
                        result = false;
                    }
                }
                if (!IsSaveAndPrint && chkCloseAfterPrint.Checked)
                {
                    Close();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private void PrintTubesByBartender(List<TubeRowADO> tubes)
        {
            try
            {
                if (!StartAppPrintBartenderProcessor.OpenAppPrintBartender())
                {
                    LogSystem.Warn("Khong mo duoc APP Print Bartender");
                    return;
                }
                BartenderPrintClientManager bartenderPrintClientManager = new BartenderPrintClientManager();
                foreach (TubeRowADO tube in tubes)
                {
                    try
                    {
                        V_LIS_SAMPLE label = TubeGroupingProcessor.BuildTubeLabelSample(sample, tube);
                        ClientPrintADO printData = BuildTubeBartenderAdo(label);
                        if (!bartenderPrintClientManager.BartenderPrint(printData))
                        {
                            LogSystem.Error("In barcode Bartender theo ong that bai. Check log BartenderPrint. SampleId=" + sample.ID);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error(ex);
                    }
                }
            }
            catch (Exception ex2)
            {
                LogSystem.Error(ex2);
            }
        }

        private ClientPrintADO BuildTubeBartenderAdo(V_LIS_SAMPLE label)
        {
            ClientPrintADO clientPrintADO = new ClientPrintADO();
            clientPrintADO.Barcode = label.BARCODE;
            if (label.DOB.HasValue)
            {
                clientPrintADO.DobYear = label.DOB.Value.ToString().Substring(0, 4);
                clientPrintADO.DobAge = AgeUtil.CalculateFullAge(label.DOB.Value);
            }
            clientPrintADO.ExecuteRoomCode = label.EXECUTE_ROOM_CODE;
            clientPrintADO.ExecuteRoomName = label.EXECUTE_ROOM_NAME ?? "";
            clientPrintADO.ExecuteRoomName_Unsign = Inventec.Common.String.Convert.UnSignVNese(label.EXECUTE_ROOM_NAME ?? "");
            clientPrintADO.GenderName = (string.IsNullOrWhiteSpace(label.GENDER_CODE) ? "" : ((label.GENDER_CODE == "01") ? "Nữ" : "Nam"));
            clientPrintADO.GenderName_Unsign = Inventec.Common.String.Convert.UnSignVNese(clientPrintADO.GenderName);
            clientPrintADO.PatientCode = label.PATIENT_CODE ?? "";
            clientPrintADO.SampleTypeCode = label.SAMPLE_TYPE_CODE;
            clientPrintADO.SampleTypeName = label.SAMPLE_TYPE_NAME;
            clientPrintADO.PrintTime = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(Inventec.Common.DateTime.Get.Now().GetValueOrDefault());
            List<string> list = new List<string>();
            if (!string.IsNullOrWhiteSpace(label.LAST_NAME))
            {
                list.Add(label.LAST_NAME);
            }
            if (!string.IsNullOrWhiteSpace(label.FIRST_NAME))
            {
                list.Add(label.FIRST_NAME);
            }
            clientPrintADO.PatientName = string.Join(" ", list);
            clientPrintADO.PatientName_Unsign = Inventec.Common.String.Convert.UnSignVNese(clientPrintADO.PatientName);
            clientPrintADO.RequestDepartmentCode = label.REQUEST_DEPARTMENT_CODE ?? "";
            clientPrintADO.RequestDepartmentName = label.REQUEST_DEPARTMENT_NAME ?? "";
            clientPrintADO.RequestDepartmentName_Unsign = Inventec.Common.String.Convert.UnSignVNese(clientPrintADO.RequestDepartmentName);
            clientPrintADO.ServiceReqCode = label.SERVICE_REQ_CODE ?? "";
            clientPrintADO.TreatmentCode = label.TREATMENT_CODE;
            clientPrintADO.RequestRoomName = label.REQUEST_ROOM_NAME;
            clientPrintADO.RequestRoomCode = label.REQUEST_ROOM_CODE;
            clientPrintADO.RequestRoomName_Unsign = Inventec.Common.String.Convert.UnSignVNese(clientPrintADO.RequestRoomName);
            clientPrintADO.SampleTime = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(label.SAMPLE_TIME.GetValueOrDefault());
            clientPrintADO.ResultTime = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(label.RESULT_TIME.GetValueOrDefault());
            clientPrintADO.AppointmentTime = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(label.APPOINTMENT_TIME.GetValueOrDefault());
            return clientPrintADO;
        }

        private LayoutControlItem lciTubeCodes;

        private TextEdit txtTubeCodes;

        /// <summary>
        /// Key mã ống bật, mở 1 mẫu: thêm dòng "Mã ống" (đủ các mã ống của y lệnh) ngay dưới Barcode. Gọi sau InitTubeMode.
        /// </summary>
        private void InitTubeCodesRow()
        {
            try
            {
                if (LisConfigCFG.IS_TUBE_BARCODE_BY_SAMPLE_TYPE != "1" || sample == null
                    || (sampleList != null && sampleList.Count > 0)
                    || lciBarcode.Visibility == LayoutVisibility.Never)
                {
                    return;
                }
                int oldHeight = base.Height;
                int rowHeight = lciBarcode.Height;
                layoutControl1.BeginUpdate();
                try
                {
                    txtTubeCodes = new TextEdit();
                    txtTubeCodes.Name = "txtTubeCodes";
                    txtTubeCodes.StyleController = layoutControl1;
                    txtTubeCodes.Properties.ReadOnly = true;
                    txtTubeCodes.TabStop = false;
                    lciTubeCodes = layoutControlGroup1.AddItem("Mã ống:", txtTubeCodes, lciBarcode, InsertType.Bottom);
                    lciTubeCodes.Name = "lciTubeCodes";
                    lciTubeCodes.AppearanceItemCaption.Options.UseTextOptions = true;
                    lciTubeCodes.AppearanceItemCaption.TextOptions.HAlignment = HorzAlignment.Far;
                    lciTubeCodes.TextAlignMode = TextAlignModeItem.CustomSize;
                    lciTubeCodes.TextSize = new Size(lciBarcode.TextSize.Width, 20);
                    lciTubeCodes.TextToControlDistance = 5;
                }
                finally
                {
                    layoutControl1.EndUpdate();
                }
                List<TubeResultADO> tubes = IsTubeMode ? tubeExistingTubes : GetTubesFromLis(sample.ID);
                RefreshTubeCodesText(tubes);
                ResizeFormForTubeCodesRow(oldHeight, rowHeight);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Mã ống: ống chính (barcode mẫu) đứng đầu, sau đó các ống phụ; chưa có ống thì để trống
        /// </summary>
        private void RefreshTubeCodesText(List<TubeResultADO> tubes)
        {
            try
            {
                if (txtTubeCodes == null)
                {
                    return;
                }
                List<string> codes = (tubes == null) ? new List<string>()
                    : (from o in tubes
                       where o != null && !string.IsNullOrWhiteSpace(o.Barcode)
                       orderby o.IsMain descending
                       select o.Barcode.Trim()).Distinct().ToList();
                txtTubeCodes.Text = string.Join(", ", codes);
                txtTubeCodes.ToolTip = txtTubeCodes.Text;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void ResizeFormForTubeCodesRow(int oldHeight, int addedHeight)
        {
            try
            {
                int newHeight = oldHeight + addedHeight;
                base.Size = new Size(base.Width, newHeight);
                Rectangle workingArea = Screen.FromControl(this).WorkingArea;
                int top = base.Top - addedHeight / 2;
                top = Math.Max(workingArea.Top, Math.Min(top, workingArea.Bottom - newHeight));
                base.Location = new Point(base.Left, top);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }
    }
}
