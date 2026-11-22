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
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Plugins.EnterKskInfomantionVer2.ADO;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;

namespace HIS.Desktop.Plugins.EnterKskInfomantionVer2.Run
{
    public partial class frmAutoClsSetting
    {
        private const string CLINICAL_PAGE_CAPTION_PREFIX = "Mặc định ";
        private const string CLINICAL_COLUMN_USED = "Dùng";
        private const string CLINICAL_COLUMN_FIELD = "Chuyên khoa";
        private const string CLINICAL_COLUMN_RESULT = "Kết quả";
        private const string CLINICAL_COLUMN_CONCLUDE = "Kết luận";
        private const string CLINICAL_COLUMN_RANK = "Phân loại";
        private const string CLINICAL_SUGGEST_NORMAL = "Bình thường";

        private class ClinicalDefaultPage
        {
            public KskClinicalDefaultTabADO Tab { get; set; }
            public GridView View { get; set; }
            public GridColumn UsedColumn { get; set; }
            public CheckEdit AutoApply { get; set; }
            public BindingList<KskClinicalDefaultRowADO> Rows { get; set; }
        }

        private List<ClinicalDefaultPage> clinicalDefaultPages = new List<ClinicalDefaultPage>();

        private void InitClinicalDefaultTabs(List<KskClinicalDefaultTabADO> tabs)
        {
            try
            {
                if (tabs == null || tabs.Count == 0) return;

                List<HIS_HEALTH_EXAM_RANK> ranks = BackendDataWorker.Get<HIS_HEALTH_EXAM_RANK>()
                    .Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                    .OrderBy(o => o.HEALTH_EXAM_RANK_CODE)
                    .ToList();

                this.xtraTabControlSetting.SuspendLayout();
                try
                {
                    foreach (KskClinicalDefaultTabADO tab in tabs)
                    {
                        if (tab == null || tab.FIELDS == null || tab.FIELDS.Count == 0) continue;
                        this.clinicalDefaultPages.Add(CreateClinicalDefaultPage(tab, ranks));
                    }
                }
                finally
                {
                    this.xtraTabControlSetting.ResumeLayout();
                }

                if (this.clinicalDefaultPages.Count > 0)
                {
                    this.lciApplyNow.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private ClinicalDefaultPage CreateClinicalDefaultPage(KskClinicalDefaultTabADO tab, List<HIS_HEALTH_EXAM_RANK> ranks)
        {
            ClinicalDefaultPage page = new ClinicalDefaultPage();
            page.Tab = tab;

            KskClinicalDefaultSettingADO saved = KskClinicalDefaultUtil.Load(tab.TAB_KEY);
            Dictionary<string, KskClinicalDefaultRowADO> savedByField = saved.ROWS.ToDictionary(o => o.FIELD_NAME);
            page.Rows = new BindingList<KskClinicalDefaultRowADO>();
            foreach (KskClinicalDefaultFieldADO field in tab.FIELDS)
            {
                KskClinicalDefaultRowADO row = new KskClinicalDefaultRowADO();
                row.FIELD_NAME = field.FIELD_NAME;
                row.FIELD_CAPTION = field.FIELD_CAPTION;
                KskClinicalDefaultRowADO old;
                if (savedByField.TryGetValue(field.FIELD_NAME, out old))
                {
                    row.IS_USED = old.IS_USED;
                    row.RESULT = old.RESULT;
                    row.CONCLUDE = field.HAS_CONCLUDE ? old.CONCLUDE : null;
                    row.RANK_ID = (field.HAS_RANK && old.RANK_ID.HasValue && ranks.Any(o => o.ID == old.RANK_ID.Value)) ? old.RANK_ID : null;
                }
                page.Rows.Add(row);
            }

            XtraTabPage tabPage = new XtraTabPage();
            tabPage.Name = "tabClinicalDefault" + tab.TAB_KEY;
            tabPage.Text = CLINICAL_PAGE_CAPTION_PREFIX + tab.TAB_CAPTION;

            GridControl grid = new GridControl();
            GridView view = new GridView(grid);
            grid.Name = "grdClinicalDefault" + tab.TAB_KEY;
            grid.MainView = view;
            grid.Dock = DockStyle.Fill;
            view.Name = "gvClinicalDefault" + tab.TAB_KEY;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowIndicator = false;
            view.OptionsCustomization.AllowSort = false;
            view.OptionsCustomization.AllowFilter = false;
            view.OptionsCustomization.AllowColumnMoving = false;
            view.OptionsMenu.EnableColumnMenu = false;

            RepositoryItemCheckEdit repoUsed = new RepositoryItemCheckEdit();
            RepositoryItemComboBox repoText = new RepositoryItemComboBox();
            repoText.Items.Add(CLINICAL_SUGGEST_NORMAL);
            RepositoryItemLookUpEdit repoRank = new RepositoryItemLookUpEdit();
            repoRank.DataSource = ranks;
            repoRank.ValueMember = "ID";
            repoRank.DisplayMember = "HEALTH_EXAM_RANK_NAME";
            repoRank.NullText = "";
            repoRank.ShowHeader = false;
            repoRank.Columns.Add(new LookUpColumnInfo("HEALTH_EXAM_RANK_NAME"));
            repoRank.Buttons.Add(new EditorButton(ButtonPredefines.Delete));
            repoRank.ButtonClick += repoClinicalRank_ButtonClick;
            grid.RepositoryItems.AddRange(new RepositoryItem[] { repoUsed, repoText, repoRank });

            page.UsedColumn = AddClinicalColumn(view, "IS_USED", CLINICAL_COLUMN_USED, 50, repoUsed, true, true);
            AddClinicalColumn(view, "FIELD_CAPTION", CLINICAL_COLUMN_FIELD, 190, null, false, true);
            AddClinicalColumn(view, "RESULT", CLINICAL_COLUMN_RESULT, 220, repoText, true, true);
            AddClinicalColumn(view, "CONCLUDE", CLINICAL_COLUMN_CONCLUDE, 180, repoText, true, tab.FIELDS.Any(o => o.HAS_CONCLUDE));
            AddClinicalColumn(view, "RANK_ID", CLINICAL_COLUMN_RANK, 120, repoRank, true, tab.FIELDS.Any(o => o.HAS_RANK));
            view.CellValueChanged += gvClinicalDefault_CellValueChanged;

            CheckEdit autoApply = new CheckEdit();
            autoApply.Name = "chkClinicalAutoApply" + tab.TAB_KEY;
            autoApply.Text = this.chkAutoApplyDefault.Text;
            autoApply.Dock = DockStyle.Top;
            autoApply.Checked = saved.AUTO_APPLY;

            tabPage.Controls.Add(grid);
            tabPage.Controls.Add(autoApply);
            this.xtraTabControlSetting.TabPages.Add(tabPage);

            grid.DataSource = page.Rows;
            page.View = view;
            page.AutoApply = autoApply;
            return page;
        }

        private GridColumn AddClinicalColumn(GridView view, string fieldName, string caption, int width, RepositoryItem editor, bool allowEdit, bool visible)
        {
            GridColumn column = view.Columns.AddField(fieldName);
            column.Caption = caption;
            column.Width = width;
            column.OptionsColumn.AllowEdit = allowEdit;
            column.OptionsColumn.AllowFocus = allowEdit;
            if (editor != null) column.ColumnEdit = editor;
            column.Visible = visible;
            if (visible) column.VisibleIndex = view.VisibleColumns.Count;
            return column;
        }

        private void repoClinicalRank_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            try
            {
                LookUpEdit edit = sender as LookUpEdit;
                if (edit != null && e.Button.Kind == ButtonPredefines.Delete)
                {
                    edit.EditValue = null;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void gvClinicalDefault_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            try
            {
                GridView view = sender as GridView;
                if (view == null || e.Column == null || e.Column.FieldName == "IS_USED") return;
                KskClinicalDefaultRowADO row = view.GetRow(e.RowHandle) as KskClinicalDefaultRowADO;
                if (row == null || row.IS_USED || !row.HasValue) return;
                row.IS_USED = true;
                view.RefreshRow(e.RowHandle);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void CloseClinicalDefaultEditors()
        {
            foreach (ClinicalDefaultPage page in this.clinicalDefaultPages)
            {
                page.View.CloseEditor();
                page.View.UpdateCurrentRow();
            }
        }

        private Dictionary<string, KskClinicalDefaultSettingADO> BuildClinicalSettings()
        {
            Dictionary<string, KskClinicalDefaultSettingADO> result = new Dictionary<string, KskClinicalDefaultSettingADO>();
            try
            {
                CloseClinicalDefaultEditors();
                foreach (ClinicalDefaultPage page in this.clinicalDefaultPages)
                {
                    KskClinicalDefaultSettingADO setting = new KskClinicalDefaultSettingADO();
                    setting.AUTO_APPLY = page.AutoApply.Checked;
                    setting.ROWS = page.Rows.Where(o => o != null && o.HasValue).ToList();
                    result[page.Tab.TAB_KEY] = setting;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        private void SaveClinicalDefaults()
        {
            foreach (KeyValuePair<string, KskClinicalDefaultSettingADO> pair in BuildClinicalSettings())
            {
                KskClinicalDefaultUtil.Save(pair.Key, pair.Value);
            }
        }

        private int CountClinicalRows(Dictionary<string, KskClinicalDefaultSettingADO> clinical)
        {
            return clinical == null ? 0 : clinical.Values.Sum(o => (o == null || o.ROWS == null) ? 0 : o.ROWS.Count);
        }

        private void ImportClinicalDefaults(KskSettingFileADO data, StringBuilder report)
        {
            try
            {
                if (this.clinicalDefaultPages.Count == 0) return;
                CloseClinicalDefaultEditors();
                foreach (ClinicalDefaultPage page in this.clinicalDefaultPages)
                {
                    KskClinicalDefaultSettingADO setting;
                    if (data.CLINICAL == null || !data.CLINICAL.TryGetValue(page.Tab.TAB_KEY, out setting) || setting == null)
                    {
                        report.Append(CLINICAL_PAGE_CAPTION_PREFIX).Append(page.Tab.TAB_CAPTION).Append(": file không có phần này → giữ nguyên\r\n");
                        continue;
                    }

                    Dictionary<string, KskClinicalDefaultRowADO> importedByField = new Dictionary<string, KskClinicalDefaultRowADO>();
                    foreach (KskClinicalDefaultRowADO item in setting.ROWS)
                    {
                        if (item != null && !importedByField.ContainsKey(item.FIELD_NAME)) importedByField.Add(item.FIELD_NAME, item);
                    }

                    int accepted = 0;
                    foreach (KskClinicalDefaultRowADO row in page.Rows)
                    {
                        KskClinicalDefaultFieldADO field = page.Tab.FIELDS.FirstOrDefault(o => o.FIELD_NAME == row.FIELD_NAME);
                        KskClinicalDefaultRowADO imported;
                        if (field == null || !importedByField.TryGetValue(row.FIELD_NAME, out imported))
                        {
                            row.IS_USED = false;
                            row.RESULT = null;
                            row.CONCLUDE = null;
                            row.RANK_ID = null;
                            continue;
                        }
                        row.IS_USED = imported.IS_USED;
                        row.RESULT = imported.RESULT;
                        row.CONCLUDE = field.HAS_CONCLUDE ? imported.CONCLUDE : null;
                        row.RANK_ID = field.HAS_RANK ? imported.RANK_ID : null;
                        accepted++;
                    }
                    page.AutoApply.Checked = setting.AUTO_APPLY;
                    page.View.RefreshData();

                    report.Append(CLINICAL_PAGE_CAPTION_PREFIX).Append(page.Tab.TAB_CAPTION).Append(": nhận ").Append(accepted).Append(" dòng");
                    int dropped = importedByField.Count - accepted;
                    if (dropped > 0) report.Append(", bỏ ").Append(dropped).Append(" dòng không còn ô tương ứng");
                    report.Append("\r\n");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
