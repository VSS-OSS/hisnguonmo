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
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using HIS.Desktop.Plugins.ExecuteRoomV2.Config;
using HIS.UC.TreeSereServ7V2;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TreeSereServADO = HIS.UC.TreeSereServ7V2.SereServADO;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// "Chi dinh them" panel, as "Dich vu chi dinh" of the old screen (UCExecuteRoom___Load.cs, LoadTreeListSereServChild):
    /// the services of the treatment (api/HisSereServ/Get), shown by the tree UC HIS.UC.TreeSereServ7V2 for the requests
    /// whose parent is the request of the row; tab "Tat ca", tab "Kham benh" for an examination request, one tab per service type
    /// in the tree with "(finished/total)" requests; status icons, result button, resend of a test request.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private const int SERVICE_CODE__MAX_LENGTH = 6;
        private const int SERVICE_REQ_CODE__MAX_LENGTH = 9;
        private const string TREE_COLUMN__RESEND = "SendTestServiceReq";
        private const string TREE_COLUMN__TICKET_NUMBER = "SO_PHIEU";

        private class AdditionTreatmentData
        {
            internal List<TreeSereServADO> SereServs = new List<TreeSereServADO>();
            internal List<L_HIS_SERVICE_REQ> ServiceReqs = new List<L_HIS_SERVICE_REQ>();
        }

        private Dictionary<long, AdditionTreatmentData> additionTreatmentCache = new Dictionary<long, AdditionTreatmentData>();
        private TreeSereServ7V2Processor additionTreeProcessor;
        private UserControl additionTreeAll;
        private Dictionary<long, UserControl> additionTreeByType = new Dictionary<long, UserControl>();
        private List<TreeSereServADO> additionSereServs = new List<TreeSereServADO>();
        private List<L_HIS_SERVICE_REQ> additionChildReqs = new List<L_HIS_SERVICE_REQ>();
        private SereServRowADO additionRow;
        /// <summary>Set while the tabs are rebuilt, so the page change does not show several times.</summary>
        private bool isBuildingAdditionTabs = false;

        private void ClearAdditionCache()
        {
            try
            {
                additionTreatmentCache.Clear();
                ClearExamCache();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Load the services of the treatment of the row, reload the trees, then rebuild the tabs.</summary>
        private void FillAddition(SereServRowADO row, bool reload)
        {
            try
            {
                additionRow = row;
                additionSereServs = new List<TreeSereServADO>();
                additionChildReqs = new List<L_HIS_SERVICE_REQ>();
                if (row != null && row.SERVICE_REQ_ID.HasValue && row.TDL_TREATMENT_ID.HasValue)
                {
                    AdditionTreatmentData data = GetAdditionTreatmentData(row.TDL_TREATMENT_ID.Value, reload);
                    long serviceReqId = row.SERVICE_REQ_ID.Value;
                    additionSereServs = data.SereServs;
                    additionChildReqs = data.ServiceReqs.Where(o => o.PARENT_ID == serviceReqId).ToList();
                }
                EnsureAdditionTreeAll();
                additionTreeProcessor.Reload(additionTreeAll, additionSereServs, additionChildReqs);
                BindAdditionTabs(row != null && row.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private AdditionTreatmentData GetAdditionTreatmentData(long treatmentId, bool reload)
        {
            AdditionTreatmentData data;
            if (!reload && additionTreatmentCache.TryGetValue(treatmentId, out data)) return data;
            data = LoadAdditionTreatmentData(treatmentId);
            additionTreatmentCache[treatmentId] = data;
            return data;
        }

        /// <summary>
        /// Services and requests of the treatment, as LoadSereServByTreatment, LoadServiceReqByTreatment
        /// and LoadTreeListSereServChild of the old screen.
        /// </summary>
        private AdditionTreatmentData LoadAdditionTreatmentData(long treatmentId)
        {
            AdditionTreatmentData result = new AdditionTreatmentData();
            try
            {
                CommonParam param = new CommonParam();
                HisSereServFilter ssFilter = new HisSereServFilter();
                ssFilter.TREATMENT_ID = treatmentId;
                List<HIS_SERE_SERV> sereServs = new BackendAdapter(param).Get<List<HIS_SERE_SERV>>(
                    ExecuteRoomV2UriStore.HIS_SERE_SERV_GET, ApiConsumers.MosConsumer, ssFilter, param) ?? new List<HIS_SERE_SERV>();

                HisServiceReqLViewFilter reqFilter = new HisServiceReqLViewFilter();
                reqFilter.TREATMENT_ID = treatmentId;
                V_HIS_EXECUTE_ROOM executeRoom = GetWorkingExecuteRoom();
                if (executeRoom != null && executeRoom.MUST_BE_APPROVED_SURGERY == 1)
                {
                    reqFilter.IS__APPROVED_SURGERY__OR__IS_EMERGENCY = true;
                }
                result.ServiceReqs = new BackendAdapter(param).Get<List<L_HIS_SERVICE_REQ>>(
                    ExecuteRoomV2UriStore.HIS_SERVICE_REQ_GET_LVIEW, ApiConsumers.MosConsumer, reqFilter, param) ?? new List<L_HIS_SERVICE_REQ>();

                // order number and sample times of the requests (not in the L view)
                Dictionary<long, HIS_SERVICE_REQ> reqExtras = new Dictionary<long, HIS_SERVICE_REQ>();
                List<long> reqIds = sereServs.Where(o => o.SERVICE_REQ_ID.HasValue).Select(o => o.SERVICE_REQ_ID.Value).Distinct().ToList();
                if (reqIds.Any())
                {
                    HisServiceReqFilter dynFilter = new HisServiceReqFilter();
                    dynFilter.IDs = reqIds;
                    dynFilter.ColumnParams = new List<string>() { "ID", "NUM_ORDER", "SAMPLE_TIME", "SERVICE_REQ_STT_ID", "RECEIVE_SAMPLE_TIME" };
                    List<HIS_SERVICE_REQ> extras = new BackendAdapter(param).Get<List<HIS_SERVICE_REQ>>(
                        ExecuteRoomV2UriStore.HIS_SERVICE_REQ_GET_DYNAMIC, ApiConsumers.MosConsumer, dynFilter, param);
                    if (extras != null) reqExtras = extras.GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First());
                }

                Dictionary<long, L_HIS_SERVICE_REQ> reqById = result.ServiceReqs.GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First());
                Dictionary<long, V_HIS_SERVICE> services = BackendDataWorker.Get<V_HIS_SERVICE>().GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First());
                Dictionary<long, HIS_DEPARTMENT> departments = BackendDataWorker.Get<HIS_DEPARTMENT>().GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First());
                Dictionary<long, V_HIS_ROOM> rooms = BackendDataWorker.Get<V_HIS_ROOM>().GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First());
                bool filterByReq = result.ServiceReqs.Any();
                foreach (HIS_SERE_SERV ss in sereServs)
                {
                    long reqId = ss.SERVICE_REQ_ID ?? 0;
                    if (filterByReq && !reqById.ContainsKey(reqId)) continue;
                    TreeSereServADO ado = new TreeSereServADO();
                    Inventec.Common.Mapper.DataObjectMapper.Map<TreeSereServADO>(ado, ss);
                    HIS_SERVICE_REQ extra;
                    if (reqExtras.TryGetValue(reqId, out extra))
                    {
                        ado.NUM_ORDER = extra.NUM_ORDER;
                        ado.SAMPLE_TIME = extra.SAMPLE_TIME;
                        ado.RECEIVE_SAMPLE_TIME = extra.RECEIVE_SAMPLE_TIME;
                    }
                    V_HIS_SERVICE service;
                    if (services.TryGetValue(ss.SERVICE_ID, out service))
                    {
                        ado.TDL_SERVICE_CODE = service.SERVICE_CODE;
                        ado.TDL_SERVICE_NAME = service.SERVICE_NAME;
                        ado.TDL_SERVICE_TYPE_ID = service.SERVICE_TYPE_ID;
                        ado.SERVICE_TYPE_NAME = service.SERVICE_TYPE_NAME;
                        ado.SERVICE_TYPE_CODE = service.SERVICE_TYPE_CODE;
                        ado.SERVICE_UNIT_CODE = service.SERVICE_UNIT_CODE;
                        ado.SERVICE_UNIT_NAME = service.SERVICE_UNIT_NAME;
                    }
                    HIS_DEPARTMENT department;
                    if (departments.TryGetValue(ss.TDL_REQUEST_DEPARTMENT_ID, out department))
                    {
                        ado.REQUEST_DEPARTMENT_CODE = department.DEPARTMENT_CODE;
                        ado.REQUEST_DEPARTMENT_NAME = department.DEPARTMENT_NAME;
                    }
                    V_HIS_ROOM room;
                    if (rooms.TryGetValue(ss.TDL_REQUEST_ROOM_ID, out room))
                    {
                        ado.REQUEST_ROOM_CODE = room.ROOM_CODE;
                        ado.REQUEST_ROOM_NAME = room.ROOM_NAME;
                    }
                    L_HIS_SERVICE_REQ req;
                    if (reqById.TryGetValue(reqId, out req))
                    {
                        ado.SERVICE_REQ_STT_ID = req.SERVICE_REQ_STT_ID;
                    }
                    result.SereServs.Add(ado);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        #region Trees
        private void EnsureAdditionTreeAll()
        {
            if (additionTreeProcessor == null) additionTreeProcessor = new TreeSereServ7V2Processor();
            if (additionTreeAll != null) return;
            additionTreeAll = CreateAdditionTree(false, false);
        }

        private UserControl CreateAdditionTree(bool isNotGroup, bool hasOrderColumn)
        {
            UserControl tree = (UserControl)additionTreeProcessor.Run(InitAdditionTree(isNotGroup, hasOrderColumn));
            if (tree != null)
            {
                tree.Dock = DockStyle.Fill;
                tree.Visible = false;
                panelAdditionTree.Controls.Add(tree);
            }
            return tree;
        }

        /// <summary>Tree of one service type, created when the type first appears (as the tabs of the old screen).</summary>
        private UserControl GetAdditionTreeOfType(long serviceTypeId)
        {
            UserControl tree;
            if (!additionTreeByType.TryGetValue(serviceTypeId, out tree) || tree == null)
            {
                tree = CreateAdditionTree(true, serviceTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH);
                additionTreeByType[serviceTypeId] = tree;
            }
            return tree;
        }

        /// <summary>Columns and events of the tree, as InitTreeSereServ of the old screen.</summary>
        private TreeSereServ7ADO InitAdditionTree(bool isNotGroup, bool hasOrderColumn)
        {
            TreeSereServ7ADO ado = new TreeSereServ7ADO();
            try
            {
                ado.SelectImageCollection = this.imageCollectionTree;
                ado.StateImageCollection = this.imageCollectionTree;
                ado.TreeSereServ7_GetStateImage = additionTree_GetStateImage;
                ado.TreeSereServ7_StateImageClick = additionTree_StateImageClick;
                ado.TreeSereServ7_GetSelectImage = additionTree_GetSelectImage;
                ado.TreeSereServ7_CustomNodeCellEdit = additionTree_CustomNodeCellEdit;
                ado.SereServNodeCellStyle = additionTree_NodeCellStyle;
                ado.TreeSereServ7_CustomUnboundColumnData = additionTree_CustomUnboundColumnData;
                ado.TreeSereServ7_ReloadFilter = additionTree_ReloadFilter;
                ado.IsShowSearchPanel = false;
                ado.IsNotGroupServiceType = isNotGroup;
                ado.TreeSereServ7Columns = new List<TreeSereServ7V2Column>();

                int index = 1;
                TreeSereServ7V2Column resendCol = new TreeSereServ7V2Column("   ", TREE_COLUMN__RESEND, 30, true);
                resendCol.VisibleIndex = index++;
                ado.TreeSereServ7Columns.Add(resendCol);
                if (hasOrderColumn)
                {
                    TreeSereServ7V2Column orderCol = new TreeSereServ7V2Column(GetLang("AdditionTree.Stt"), "NUM_ORDER", 40, false);
                    orderCol.VisibleIndex = index++;
                    orderCol.UnboundColumnType = DevExpress.XtraTreeList.Data.UnboundColumnType.Bound;
                    ado.TreeSereServ7Columns.Add(orderCol);
                }
                TreeSereServ7V2Column codeCol = new TreeSereServ7V2Column(GetLang("AdditionTree.ServiceCode"), "TDL_SERVICE_CODE", 100, false);
                codeCol.VisibleIndex = index++;
                ado.TreeSereServ7Columns.Add(codeCol);
                TreeSereServ7V2Column nameCol = new TreeSereServ7V2Column(GetLang("AdditionTree.ServiceName"), "TDL_SERVICE_NAME", 300, false);
                nameCol.VisibleIndex = index++;
                ado.TreeSereServ7Columns.Add(nameCol);
                TreeSereServ7V2Column noteCol = new TreeSereServ7V2Column(GetLang("AdditionTree.Note"), "NOTE_ADO", 200, false);
                noteCol.VisibleIndex = index++;
                ado.TreeSereServ7Columns.Add(noteCol);
                TreeSereServ7V2Column ticketCol = new TreeSereServ7V2Column(GetLang("AdditionTree.TicketNumber"), TREE_COLUMN__TICKET_NUMBER, 250, false);
                ticketCol.VisibleIndex = index++;
                ticketCol.UnboundColumnType = DevExpress.XtraTreeList.Data.UnboundColumnType.String;
                ado.TreeSereServ7Columns.Add(ticketCol);

                var workPlace = HIS.Desktop.LocalStorage.LocalData.WorkPlace.WorkPlaceSDO
                    .FirstOrDefault(o => o.RoomId == GetRoomId());
                if (workPlace != null) ado.DepartmentID = workPlace.DepartmentId;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return ado;
        }

        private void additionTree_ReloadFilter()
        {
            try
            {
                FillAddition(additionRow, false);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Request node: white (not processed; green for a test with sample taken), yellow (processing; orange for a test with sample received), red (finished).</summary>
        private void additionTree_GetSelectImage(TreeSereServADO data, DevExpress.XtraTreeList.GetSelectImageEventArgs e)
        {
            try
            {
                e.NodeImageIndex = -1;
                if (data == null || data.SERVICE_REQ_STT_ID <= 0 || !e.Node.HasChildren) return;
                bool isTest = data.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__XN;
                if (data.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                    e.NodeImageIndex = (isTest && data.SAMPLE_TIME != null) ? 5 : 0;
                else if (data.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL)
                    e.NodeImageIndex = (isTest && data.RECEIVE_SAMPLE_TIME != null) ? 2 : 1;
                else if (data.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)
                    e.NodeImageIndex = 4;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Service node: "view result" icon, except medicine and material.</summary>
        private void additionTree_GetStateImage(TreeSereServADO data, DevExpress.XtraTreeList.GetStateImageEventArgs e)
        {
            try
            {
                e.NodeImageIndex = -1;
                if (data == null || e.Node.HasChildren) return;
                if (data.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC
                    || data.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__VT) return;
                if (CanShowAdditionResult(data)) e.NodeImageIndex = 6;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Config ShowResultWhenReqComplete: "1" finished requests only; "2" finished requests only for tests; other values always.</summary>
        private bool CanShowAdditionResult(TreeSereServADO data)
        {
            string option = HisConfigCFG.ShowResultWhenReqComplete;
            bool finished = data.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT;
            if (option == "1") return finished;
            if (option == "2") return data.TDL_SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__XN || finished;
            return true;
        }

        /// <summary>View result: test indexes (SereServTein), examination result, other result (ServiceReqResultView).</summary>
        private void additionTree_StateImageClick(TreeSereServADO data)
        {
            try
            {
                if (data == null || !CanShowAdditionResult(data)) return;
                string moduleLink;
                if (data.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__XN)
                    moduleLink = ModuleLinkString.SereServTein;
                else if (data.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH)
                    moduleLink = ModuleLinkString.ExamServiceReqResult;
                else
                    moduleLink = ModuleLinkString.ServiceReqResultView;
                List<object> listArgs = new List<object>();
                listArgs.Add(data.ID);
                HIS.Desktop.ModuleExt.PluginInstanceBehavior.ShowModule(moduleLink, GetRoomId(), GetRoomTypeId(), listArgs);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>Resend button on the node of a test request.</summary>
        private void additionTree_CustomNodeCellEdit(TreeSereServADO data, DevExpress.XtraTreeList.GetCustomNodeCellEditEventArgs e)
        {
            try
            {
                if (data != null && e.Node.HasChildren && e.Column.FieldName == TREE_COLUMN__RESEND
                    && data.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__XN)
                {
                    e.RepositoryItem = repositoryItemButtonResend;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void additionTree_NodeCellStyle(TreeSereServADO data, DevExpress.XtraTreeList.GetCustomNodeCellStyleEventArgs e)
        {
            try
            {
                if (data == null) return;
                e.Appearance.ForeColor = Color.Black;
                if (e.Node.HasChildren) e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void additionTree_CustomUnboundColumnData(TreeSereServADO data, DevExpress.XtraTreeList.TreeListCustomColumnDataEventArgs e)
        {
            try
            {
                if (data != null && e.Column.FieldName == TREE_COLUMN__TICKET_NUMBER && e.IsGetData)
                {
                    e.Value = String.Format("{0}-{1}", KeepCodeTail(data.TDL_SERVICE_REQ_CODE, SERVICE_REQ_CODE__MAX_LENGTH),
                        KeepCodeTail(data.TDL_SERVICE_CODE, SERVICE_CODE__MAX_LENGTH));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private static string KeepCodeTail(string code, int maxLength)
        {
            if (!String.IsNullOrWhiteSpace(code) && code.Length >= maxLength) return code.Substring(code.Length - maxLength);
            return code;
        }

        /// <summary>Resend the test request of the focused node to the analyser (Roche).</summary>
        private void repositoryItemButtonResend_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            CommonParam param = new CommonParam();
            bool success = false;
            try
            {
                UserControl tree = GetShownAdditionTree();
                V_HIS_SERE_SERV_7 focused = tree != null ? additionTreeProcessor.GetValueFocus(tree) as V_HIS_SERE_SERV_7 : null;
                if (focused == null || !focused.SERVICE_REQ_ID.HasValue) return;
                WaitingManager.Show();
                success = new BackendAdapter(param).Post<bool>(ExecuteRoomV2UriStore.HIS_TEST_SERVICE_REQ_RESEND, ApiConsumers.MosConsumer, focused.SERVICE_REQ_ID.Value, param);
                WaitingManager.Hide();
                MessageManager.Show(param, success);
                SessionManager.ProcessTokenLost(param);
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
        #endregion

        #region Tabs
        private const string DOCUMENT_REQ_TAB_TAG = "DOC_REQ";
        private const string DOCUMENT_RESULT_TAB_TAG = "DOC_RESULT";

        /// <summary>
        /// One row of tabs above the bottom right panel (the tab headers of tabRightBottom are hidden):
        /// first the tabs of "Chi dinh them" ("Tat ca", "Kham benh" for an examination request, one tab per service type
        /// of the services in the tree, text "type (finished/total)"), then "Phieu chi dinh", "Phieu tra ket qua".
        /// Keep the selected tab when it is still there.
        /// </summary>
        private void BindAdditionTabs(bool isExamRequest)
        {
            try
            {
                object selectedTag;
                if (tabAdditionType.TabPages.Count > 0)
                    selectedTag = tabAdditionType.SelectedTabPage != null ? tabAdditionType.SelectedTabPage.Tag : null;
                else
                    selectedTag = GetTabTagOfRightBottomPage();
                HashSet<long> typeIdsInTree = new HashSet<long>(additionTreeProcessor.GetListAll(additionTreeAll)
                    .Where(o => o.IsLeaf == true).Select(o => o.TDL_SERVICE_TYPE_ID));
                List<HIS_SERVICE_TYPE> types = BackendDataWorker.Get<HIS_SERVICE_TYPE>()
                    .Where(o => typeIdsInTree.Contains(o.ID))
                    .OrderBy(o => o.NUM_ORDER ?? long.MaxValue).ThenBy(o => o.ID).ToList();

                isBuildingAdditionTabs = true;
                tabAdditionType.BeginUpdate();
                try
                {
                    tabAdditionType.TabPages.Clear();
                    DevExpress.XtraTab.XtraTabPage allPage = AddAdditionTab(GetLang("AdditionTab.All"), null);
                    DevExpress.XtraTab.XtraTabPage selectedPage = allPage;
                    if (isExamRequest)
                    {
                        DevExpress.XtraTab.XtraTabPage examPage = AddAdditionTab(GetLang("ExamTab.Title"), EXAM_TAB_TAG);
                        if (EXAM_TAB_TAG.Equals(selectedTag)) selectedPage = examPage;
                    }
                    foreach (HIS_SERVICE_TYPE type in types)
                    {
                        UserControl tree = GetAdditionTreeOfType(type.ID);
                        List<TreeSereServADO> ofType = additionSereServs.Where(o => o.TDL_SERVICE_TYPE_ID == type.ID).ToList();
                        additionTreeProcessor.Reload(tree, ofType, additionChildReqs);
                        DevExpress.XtraTab.XtraTabPage page = AddAdditionTab(type.SERVICE_TYPE_NAME + " " + additionTreeProcessor.GetTitleCount(tree), (long?)type.ID);
                        if (selectedTag is long && (long)selectedTag == type.ID) selectedPage = page;
                    }
                    DevExpress.XtraTab.XtraTabPage reqPage = AddAdditionTab(GetLang("UCExecuteRoomV2.lcgDocumentReq.Text"), DOCUMENT_REQ_TAB_TAG);
                    if (DOCUMENT_REQ_TAB_TAG.Equals(selectedTag)) selectedPage = reqPage;
                    DevExpress.XtraTab.XtraTabPage resultPage = AddAdditionTab(GetLang("UCExecuteRoomV2.lcgDocumentResult.Text"), DOCUMENT_RESULT_TAB_TAG);
                    if (DOCUMENT_RESULT_TAB_TAG.Equals(selectedTag)) selectedPage = resultPage;
                    tabAdditionType.SelectedTabPage = selectedPage;
                }
                finally
                {
                    tabAdditionType.EndUpdate();
                    isBuildingAdditionTabs = false;
                }
                ShowSelectedTab();
            }
            catch (Exception ex)
            {
                isBuildingAdditionTabs = false;
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private DevExpress.XtraTab.XtraTabPage AddAdditionTab(string text, object tag)
        {
            DevExpress.XtraTab.XtraTabPage page = new DevExpress.XtraTab.XtraTabPage();
            page.Text = text;
            page.Tag = tag;
            tabAdditionType.TabPages.Add(page);
            return page;
        }

        private void tabAdditionType_SelectedPageChanged(object sender, DevExpress.XtraTab.TabPageChangedEventArgs e)
        {
            try
            {
                if (isBuildingAdditionTabs) return;
                ShowSelectedTab();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private object GetTabTagOfRightBottomPage()
        {
            if (tabRightBottom.SelectedTabPage == lcgDocumentReq) return DOCUMENT_REQ_TAB_TAG;
            if (tabRightBottom.SelectedTabPage == lcgDocumentResult) return DOCUMENT_RESULT_TAB_TAG;
            return null;
        }

        private bool IsDocumentTab(object tag)
        {
            return DOCUMENT_REQ_TAB_TAG.Equals(tag) || DOCUMENT_RESULT_TAB_TAG.Equals(tag);
        }

        /// <summary>Page of tabRightBottom for the selected tab (its change loads the documents and is kept with ControlState), then the tree.</summary>
        private void ShowSelectedTab()
        {
            try
            {
                object tag = tabAdditionType.SelectedTabPage != null ? tabAdditionType.SelectedTabPage.Tag : null;
                DevExpress.XtraLayout.LayoutControlGroup page = DOCUMENT_REQ_TAB_TAG.Equals(tag) ? lcgDocumentReq
                    : DOCUMENT_RESULT_TAB_TAG.Equals(tag) ? lcgDocumentResult : lcgAddition;
                if (tabRightBottom.SelectedTabPage != page) tabRightBottom.SelectedTabPage = page;
                if (!IsDocumentTab(tag)) ShowAdditionOfSelectedTab();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private UserControl GetShownAdditionTree()
        {
            object tag = tabAdditionType.SelectedTabPage != null ? tabAdditionType.SelectedTabPage.Tag : null;
            if (tag is long)
            {
                UserControl tree;
                return additionTreeByType.TryGetValue((long)tag, out tree) ? tree : null;
            }
            return (EXAM_TAB_TAG.Equals(tag) || IsDocumentTab(tag)) ? null : additionTreeAll;
        }

        /// <summary>Show the tree of the selected tab (or the examination detail); the total is the total of the services of the tree.</summary>
        private void ShowAdditionOfSelectedTab()
        {
            try
            {
                bool isExamTab = tabAdditionType.SelectedTabPage != null && EXAM_TAB_TAG.Equals(tabAdditionType.SelectedTabPage.Tag);
                UserControl shown = GetShownAdditionTree();
                foreach (Control control in panelAdditionTree.Controls)
                {
                    control.Visible = control == shown;
                }
                // a tree reloaded while hidden keeps its nodes collapsed
                if (shown != null) additionTreeProcessor.Expand(shown, true);
                layoutControl1.BeginUpdate();
                try
                {
                    lciGridControlAddition.Visibility = isExamTab ? DevExpress.XtraLayout.Utils.LayoutVisibility.Never : DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    lciGridControlExam.Visibility = isExamTab ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                }
                finally
                {
                    layoutControl1.EndUpdate();
                }
                if (isExamTab) FillExamDetail(additionRow);

                List<TreeSereServADO> rows = shown != null ? additionTreeProcessor.GetListAll(shown) : additionTreeProcessor.GetListAll(additionTreeAll);
                decimal total = rows.Where(o => o.IsLeaf == true).Sum(o => o.VIR_TOTAL_PRICE ?? 0);
                lblAdditionTotal.Text = total.ToString("#,##0.####");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion
    }
}
