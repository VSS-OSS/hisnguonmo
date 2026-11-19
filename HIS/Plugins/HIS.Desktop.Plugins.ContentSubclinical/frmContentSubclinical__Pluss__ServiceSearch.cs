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
using HIS.Desktop.Plugins.ContentSubclinical.ADO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ContentSubclinical
{
    /// <summary>
    /// Viec 57967 - search the result tree by CLS service name / code (or test index name / code).
    /// Filters the rows already loaded (no API call): a matching row keeps its ancestors (date, service type,
    /// service) and, for a service row, every index under it.
    /// </summary>
    public partial class frmContentSubclinical : HIS.Desktop.Utility.FormBase
    {
        private string GetServiceKeyword()
        {
            string result = "";
            try
            {
                result = NormalizeSearchText(this.txtServiceKeyword.Text);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        private static string NormalizeSearchText(string text)
        {
            string result = "";
            try
            {
                if (!String.IsNullOrWhiteSpace(text))
                    result = Inventec.Common.String.Convert.UnSignVNese(text.Trim().ToLower());
            }
            catch (Exception ex)
            {
                result = (text ?? "").Trim().ToLower();
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        private static bool IsServiceKeywordMatch(TreeSereServADO row, string keyword)
        {
            bool result = false;
            try
            {
                if (row != null && (row.IS_SERE_SERV_DATA || row.IsLeaf))
                {
                    result = NormalizeSearchText(row.TDL_SERVICE_NAME).Contains(keyword)
                        || NormalizeSearchText(row.TDL_SERVICE_CODE).Contains(keyword)
                        || NormalizeSearchText(row.TEST_INDEX_NAME).Contains(keyword)
                        || NormalizeSearchText(row.TEST_INDEX_CODE).Contains(keyword);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        /// <summary>
        /// Rows kept by the keyword, in their original order. Empty keyword: every row.
        /// </summary>
        /// <param name="rows">Rows to bind</param>
        /// <param name="getParentKey">Parent key used by the tree for these rows</param>
        private List<TreeSereServADO> FilterByServiceKeyword(List<TreeSereServADO> rows, Func<TreeSereServADO, string> getParentKey)
        {
            List<TreeSereServADO> result = rows ?? new List<TreeSereServADO>();
            try
            {
                string keyword = this.GetServiceKeyword();
                if (String.IsNullOrEmpty(keyword) || result.Count == 0)
                    return result;

                Dictionary<string, TreeSereServADO> rowByKey = new Dictionary<string, TreeSereServADO>();
                foreach (TreeSereServADO row in result)
                {
                    if (row != null && !String.IsNullOrEmpty(row.CONCRETE_ID__IN_SETY) && !rowByKey.ContainsKey(row.CONCRETE_ID__IN_SETY))
                        rowByKey[row.CONCRETE_ID__IN_SETY] = row;
                }

                HashSet<string> keptKeys = new HashSet<string>();
                HashSet<string> matchedServiceKeys = new HashSet<string>();
                foreach (TreeSereServADO row in result)
                {
                    if (!IsServiceKeywordMatch(row, keyword))
                        continue;
                    if (row.IS_SERE_SERV_DATA)
                        matchedServiceKeys.Add(row.CONCRETE_ID__IN_SETY);
                    AddRowWithAncestors(row, rowByKey, getParentKey, keptKeys);
                }

                // Index rows under a matching service row stay visible
                foreach (TreeSereServADO row in result)
                {
                    string parentKey = row != null ? getParentKey(row) : null;
                    if (!String.IsNullOrEmpty(parentKey) && matchedServiceKeys.Contains(parentKey))
                        keptKeys.Add(row.CONCRETE_ID__IN_SETY);
                }

                result = result.Where(o => o != null && keptKeys.Contains(o.CONCRETE_ID__IN_SETY)).ToList();
            }
            catch (Exception ex)
            {
                result = rows ?? new List<TreeSereServADO>();
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        private static void AddRowWithAncestors(TreeSereServADO row, Dictionary<string, TreeSereServADO> rowByKey, Func<TreeSereServADO, string> getParentKey, HashSet<string> keptKeys)
        {
            try
            {
                TreeSereServADO current = row;
                int depth = 0;
                while (current != null && depth < 10 && keptKeys.Add(current.CONCRETE_ID__IN_SETY))
                {
                    string parentKey = getParentKey(current);
                    TreeSereServADO parent = null;
                    if (String.IsNullOrEmpty(parentKey) || !rowByKey.TryGetValue(parentKey, out parent))
                        break;
                    current = parent;
                    depth++;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Former single tree (tab mode off): binds the loaded rows filtered by the keyword.
        /// </summary>
        private void BindSereServTree(List<TreeSereServADO> rows)
        {
            try
            {
                List<TreeSereServADO> shownRows = this.FilterByServiceKeyword(rows, o => o.PARENT_ID__IN_SETY);
                this.treeListServiceReq.DataSource = new BindingList<TreeSereServADO>(shownRows);
                this.treeListServiceReq.ExpandAll();
                this.treeSereServ_CheckAllNode(this.treeListServiceReq.Nodes, true, 1);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Re-filters the current tree (current tab in tab mode) without reloading data.
        /// </summary>
        private void ApplyServiceKeyword()
        {
            try
            {
                if (this.IsClsTabActive)
                    this.BindClsTabTree(this.clsTabCurrentCode);
                else if (this.loadedSereServADOs != null)
                    this.BindSereServTree(this.loadedSereServADOs);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void txtServiceKeyword_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                this.tmrServiceKeyword.Stop();
                this.tmrServiceKeyword.Start();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void tmrServiceKeyword_Tick(object sender, EventArgs e)
        {
            try
            {
                this.tmrServiceKeyword.Stop();
                if (this.IsDisposed || this.treeListServiceReq == null || this.treeListServiceReq.IsDisposed)
                    return;
                this.ApplyServiceKeyword();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void txtServiceKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.tmrServiceKeyword.Stop();
                    this.ApplyServiceKeyword();
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Escape && !String.IsNullOrEmpty(this.txtServiceKeyword.Text))
                {
                    this.txtServiceKeyword.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
