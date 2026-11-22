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
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using DevExpress.XtraTab;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Plugins.EnterKskInfomantionVer2.ADO;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;

namespace HIS.Desktop.Plugins.EnterKskInfomantionVer2.Run
{
    public partial class frmEnterKskInfomantionVer2
    {
        private class ClinicalDefaultTarget
        {
            public string FieldName { get; set; }
            public string Caption { get; set; }
            public BaseEdit Result { get; set; }
            public BaseEdit Conclude { get; set; }
            public GridLookUpEdit Rank { get; set; }
        }

        private Dictionary<string, List<ClinicalDefaultTarget>> clinicalDefaultTargets;

        private void BuildClinicalDefaultCatalog()
        {
            if (this.clinicalDefaultTargets != null) return;
            try
            {
                Dictionary<string, List<ClinicalDefaultTarget>> targets = new Dictionary<string, List<ClinicalDefaultTarget>>();

                targets[KskClinicalDefaultUtil.TAB_OVER_EIGHTEEN] = new List<ClinicalDefaultTarget>()
                {
                    NewClinicalDefaultTarget(labelControl19.Text, txtExamCirculation2, null, cboExamCirculationRank2),
                    NewClinicalDefaultTarget(lblKls1.Text, txtExamRespiratory2, null, cboExamRespiratoryRank2),
                    NewClinicalDefaultTarget(lblKls2.Text, txtExamDigestion2, null, cboExamDigestionRank2),
                    NewClinicalDefaultTarget(lblKls3.Text, txtExamKidneyUrology2, null, cboExamKidneyUrologyRank2),
                    NewClinicalDefaultTarget(lblKls4.Text, txtExamOend2, null, cboExamOend2),
                    NewClinicalDefaultTarget(lblKls5.Text, txtExamMuscleBone2, null, cboExamMuscleBoneRank2),
                    NewClinicalDefaultTarget(lblKls6.Text, txtExamNeurological2, null, cboExamNeurologicalRank2),
                    NewClinicalDefaultTarget(lblKls7.Text, txtExamMental2, null, cboExamMentalRank2),
                    NewClinicalDefaultTarget(labelControl61.Text, txtExamSurgery2, null, cboExamSurgeryRank2),
                    NewClinicalDefaultTarget(labelControl62.Text, txtExamObstetric2, null, cboExamObstetricRank2),
                    NewClinicalDefaultTarget(labelControl63.Text, txtExamEyeDisease2, null, cboExamEyeRank2),
                    NewClinicalDefaultTarget(labelControl65.Text, txtExamEntDisease2, null, cboExamEntDiseaseRank2),
                    NewClinicalDefaultTarget(labelControl66.Text, txtExamStomatologyDisease2, null, cboExamStomatologyRank2),
                    NewClinicalDefaultTarget(labelControl67.Text, txtExamDernatology2, null, cboExamDernatologyRank2)
                };

                targets[KskClinicalDefaultUtil.TAB_UNDER_EIGHTEEN] = new List<ClinicalDefaultTarget>()
                {
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamCirculation3), txtExamCirculation3, null, cboExamCirculationRank3),
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamRespiratory3), txtExamRespiratory3, null, cboExamRespiratoryRank3),
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamDigestion3), txtExamDigestion3, null, cboExamDigestionRank3),
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamKidneyUrology3), txtExamKidneyUrology3, null, cboExamKidneyUrologyRank3),
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamNeuroMental3), txtExamNeuroMental3, null, cboExamNeuroMental3),
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamMental3), txtExamMental3, null, cboExamMentalRank3),
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamClinicalOther3), txtExamClinicalOther3, null, cboExamClinicalOther3),
                    NewClinicalDefaultTarget(labelControl70.Text, txtExamEyeDisease3, null, cboExamEyeRank3),
                    NewClinicalDefaultTarget(labelControl71.Text, txtExamEntDisease3, null, cboExamEntDiseaseRank3),
                    NewClinicalDefaultTarget(labelControl72.Text, txtExamStomatologyDisease3, null, cboExamStomatologyRank3)
                };

                targets[KskClinicalDefaultUtil.TAB_PERIOD_DRIVER] = new List<ClinicalDefaultTarget>()
                {
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamMental4), txtExamMental4, txtExamMentalConclude4, cboExamMentalRank4),
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamNeurological4), txtExamNeurological4, txtNeurologicalConclude4, cboNeurologicalRank4),
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamEyeDisease4), txtExamEyeDisease4, txtExamEyeConclude4, cboExamEyeRank4),
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamEntDisease4), txtExamEntDisease4, txtExamEntConclude4, cboExamEntDiseaseRank4),
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamCardiovascular4), txtExamCardiovascular4, txtExamCardiovascularConclude4, cboExamCardiovascularRank4),
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamRespiratory4), txtExamRespiratory4, txtExamRespiratoryConclude4, cboExamRespiratoryRank4),
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamMuscleBone4), txtExamMuscleBone4, txtExamMuscleBoneConclude4, cboExamMuscleBoneRank4),
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamOend4), txtExamOend4, txtExamOendConclude4, cboExamOendRank4),
                    NewClinicalDefaultTarget(GetLayoutCaption(txtExamMaternity4), txtExamMaternity4, txtExamMaternityConclude4, cboExamMaternityRank4)
                };

                this.clinicalDefaultTargets = targets;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.clinicalDefaultTargets = new Dictionary<string, List<ClinicalDefaultTarget>>();
            }
        }

        private ClinicalDefaultTarget NewClinicalDefaultTarget(string caption, BaseEdit result, BaseEdit conclude, GridLookUpEdit rank)
        {
            ClinicalDefaultTarget target = new ClinicalDefaultTarget();
            target.FieldName = result.Name;
            target.Caption = CleanCaption(caption).TrimStart('-', ' ');
            target.Result = result;
            target.Conclude = IsLayoutItemShown(conclude) ? conclude : null;
            target.Rank = IsLayoutItemShown(rank) ? rank : null;
            return target;
        }

        private LayoutControlItem FindLayoutItem(Control control)
        {
            if (control == null) return null;
            LayoutControl layout = control.Parent as LayoutControl;
            return layout == null ? null : layout.GetItemByControl(control);
        }

        private string GetLayoutCaption(Control control)
        {
            LayoutControlItem item = FindLayoutItem(control);
            return item == null ? "" : item.Text;
        }

        private bool IsLayoutItemShown(Control control)
        {
            LayoutControlItem item = FindLayoutItem(control);
            return item != null && !item.IsHidden && item.Visibility != LayoutVisibility.Never;
        }

        private List<KskClinicalDefaultTabADO> BuildClinicalDefaultTabs()
        {
            List<KskClinicalDefaultTabADO> result = new List<KskClinicalDefaultTabADO>();
            try
            {
                BuildClinicalDefaultCatalog();
                AddClinicalDefaultTab(result, KskClinicalDefaultUtil.TAB_OVER_EIGHTEEN, this.xtraTabPage2);
                AddClinicalDefaultTab(result, KskClinicalDefaultUtil.TAB_UNDER_EIGHTEEN, this.xtraTabPage3);
                AddClinicalDefaultTab(result, KskClinicalDefaultUtil.TAB_PERIOD_DRIVER, this.xtraTabPage4);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        private void AddClinicalDefaultTab(List<KskClinicalDefaultTabADO> tabs, string tabKey, XtraTabPage page)
        {
            List<ClinicalDefaultTarget> targets;
            if (page == null || !page.PageVisible || !this.clinicalDefaultTargets.TryGetValue(tabKey, out targets)) return;

            KskClinicalDefaultTabADO tab = new KskClinicalDefaultTabADO();
            tab.TAB_KEY = tabKey;
            tab.TAB_CAPTION = page.Text;
            foreach (ClinicalDefaultTarget target in targets)
            {
                tab.FIELDS.Add(new KskClinicalDefaultFieldADO()
                {
                    FIELD_NAME = target.FieldName,
                    FIELD_CAPTION = target.Caption,
                    HAS_CONCLUDE = target.Conclude != null,
                    HAS_RANK = target.Rank != null
                });
            }
            tabs.Add(tab);
        }

        private string GetSelectedClinicalDefaultTabKey()
        {
            if (this.xtraTabControl1 == null) return null;
            XtraTabPage page = this.xtraTabControl1.SelectedTabPage;
            if (page == this.xtraTabPage2) return KskClinicalDefaultUtil.TAB_OVER_EIGHTEEN;
            if (page == this.xtraTabPage3) return KskClinicalDefaultUtil.TAB_UNDER_EIGHTEEN;
            if (page == this.xtraTabPage4) return KskClinicalDefaultUtil.TAB_PERIOD_DRIVER;
            return null;
        }

        private int ApplyClinicalDefaults(string tabKey, KskClinicalDefaultSettingADO setting, bool overwriteFilled)
        {
            int applied = 0;
            try
            {
                BuildClinicalDefaultCatalog();
                List<ClinicalDefaultTarget> targets;
                if (setting == null || setting.ROWS == null || !this.clinicalDefaultTargets.TryGetValue(tabKey, out targets)) return 0;

                Dictionary<string, ClinicalDefaultTarget> targetByName = targets.ToDictionary(o => o.FieldName);
                HashSet<long> rankIds = new HashSet<long>(BackendDataWorker.Get<HIS_HEALTH_EXAM_RANK>()
                    .Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                    .Select(o => o.ID));

                foreach (KskClinicalDefaultRowADO row in setting.ROWS)
                {
                    ClinicalDefaultTarget target;
                    if (row == null || !row.IS_USED || !targetByName.TryGetValue(row.FIELD_NAME, out target)) continue;

                    if (SetClinicalDefaultText(target.Result, row.RESULT, overwriteFilled)) applied++;
                    if (SetClinicalDefaultText(target.Conclude, row.CONCLUDE, overwriteFilled)) applied++;
                    if (target.Rank != null && target.Rank.Enabled && row.RANK_ID.HasValue && rankIds.Contains(row.RANK_ID.Value)
                        && (overwriteFilled || target.Rank.EditValue == null))
                    {
                        target.Rank.EditValue = row.RANK_ID.Value;
                        applied++;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
            return applied;
        }

        private bool SetClinicalDefaultText(BaseEdit edit, string value, bool overwriteFilled)
        {
            if (edit == null || string.IsNullOrEmpty(value) || !edit.Enabled || edit.Properties.ReadOnly) return false;
            if (!overwriteFilled && !string.IsNullOrWhiteSpace(edit.Text)) return false;
            edit.Text = value;
            return true;
        }

        private void ApplyClinicalDefaultsOnNewRecord(string tabKey)
        {
            try
            {
                KskClinicalDefaultSettingADO setting = KskClinicalDefaultUtil.Load(tabKey);
                if (!setting.AUTO_APPLY) return;
                ApplyClinicalDefaults(tabKey, setting, false);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void ApplyClinicalDefaultsNow(string tabKey)
        {
            try
            {
                ApplyClinicalDefaults(tabKey, KskClinicalDefaultUtil.Load(tabKey), true);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }
    }
}
