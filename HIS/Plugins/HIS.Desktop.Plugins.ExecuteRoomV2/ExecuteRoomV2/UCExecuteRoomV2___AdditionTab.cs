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
using System.Threading.Tasks;
using System.Windows.Forms;
using TreeSereServADO = HIS.UC.TreeSereServ7V2.SereServADO;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// "Chi dinh them" panel, as "Dich vu chi dinh" of the old screen (UCExecuteRoom___Load.cs, LoadTreeListSereServChild):
    /// all the services of the treatment (api/HisSereServ/Get), drawn as request cards grouped by service type (ServiceReqCardView);
    /// a bar of chips above (AdditionChipBar): "Tat ca", "Kham benh" for an examination request, one chip per service type
    /// (green when its requests are finished, amber with "finished/total" else) that filters the cards, then the two documents;
    /// status icons, "view result" icon, resend of a test request.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private class AdditionTreatmentData
        {
            internal List<TreeSereServADO> SereServs = new List<TreeSereServADO>();
            internal List<L_HIS_SERVICE_REQ> ServiceReqs = new List<L_HIS_SERVICE_REQ>();
        }

        /// <summary>Call of the services of each treatment (running or finished), by treatment.</summary>
        private Dictionary<long, Task<AdditionTreatmentData>> additionTreatmentCache = new Dictionary<long, Task<AdditionTreatmentData>>();
        private List<TreeSereServADO> additionSereServs = new List<TreeSereServADO>();
        private SereServRowADO additionRow;
        /// <summary>Data of the cards shown, to not rebuild them when the same row is shown again with the same data.</summary>
        private AdditionTreatmentData additionShownData;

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

        /// <summary>Automatic reload: the cache of the treatments and requests still in the list is kept.</summary>
        private void KeepAdditionCacheOf(HashSet<long> treatmentIds, HashSet<long> serviceReqIds)
        {
            try
            {
                foreach (long id in additionTreatmentCache.Keys.Where(o => !treatmentIds.Contains(o)).ToList())
                {
                    additionTreatmentCache.Remove(id);
                }
                foreach (long id in examCache.Keys.Where(o => !serviceReqIds.Contains(o)).ToList())
                {
                    examCache.Remove(id);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Load the services of the treatment of the row (again when reload), then rebuild the tabs.</summary>
        private void FillAddition(SereServRowADO row, bool reload)
        {
            try
            {
                ShowAdditionAsync(row, reload, rowDetailVersion);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Services of the treatment of the row from the cache or the server (without blocking the screen), shown when the
        /// row is still the focused one. Without call (no row, data in the cache) the tabs are built at once.
        /// </summary>
        private async void ShowAdditionAsync(SereServRowADO row, bool reload, int version)
        {
            try
            {
                Task<AdditionTreatmentData> task = GetAdditionTreatmentDataAsync(row, reload);
                AdditionTreatmentData data = null;
                if (task != null)
                {
                    // the cards of the row shown before are not left while the services of this row are loaded
                    if (!task.IsCompleted && additionCardView != null && !ReferenceEquals(additionRow, row))
                    {
                        additionRow = row;
                        additionSereServs = new List<TreeSereServADO>();
                        additionShownData = null;
                        additionCardView.SetGroups(new List<ReqCardGroup>());
                    }
                    data = await task;
                    if (!IsCurrentRowDetail(version)) return;
                }
                BindAddition(row, data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void BindAddition(SereServRowADO row, AdditionTreatmentData data)
        {
            try
            {
                bool isSame = data != null && ReferenceEquals(data, additionShownData) && additionCardView != null
                    && GetRowKey(row) == GetRowKey(additionRow);
                additionRow = row;
                if (isSame) return;
                additionShownData = data;
                additionSereServs = data != null ? data.SereServs : new List<TreeSereServADO>();
                EnsureAdditionViews();
                BindAdditionTabs(row != null && row.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>Call of the services of the treatment of the row: from the cache, else started. Null for a row without request or treatment.</summary>
        private Task<AdditionTreatmentData> GetAdditionTreatmentDataAsync(SereServRowADO row, bool reload)
        {
            try
            {
                if (row == null || !row.SERVICE_REQ_ID.HasValue || !row.TDL_TREATMENT_ID.HasValue) return null;
                long treatmentId = row.TDL_TREATMENT_ID.Value;
                Task<AdditionTreatmentData> task;
                if (!reload && additionTreatmentCache.TryGetValue(treatmentId, out task) && !task.IsFaulted && !task.IsCanceled) return task;
                V_HIS_EXECUTE_ROOM executeRoom = GetWorkingExecuteRoom();
                bool isApprovedSurgeryOnly = executeRoom != null && executeRoom.MUST_BE_APPROVED_SURGERY == 1;
                task = LoadAdditionTreatmentDataAsync(treatmentId, isApprovedSurgeryOnly, GetScreenLookups());
                additionTreatmentCache[treatmentId] = task;
                return task;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Services and requests of the treatment, as LoadSereServByTreatment, LoadServiceReqByTreatment
        /// and LoadTreeListSereServChild of the old screen. The services and the requests are asked at the same time,
        /// the order numbers as soon as the services are known; worker thread, no control is read.
        /// </summary>
        private static async Task<AdditionTreatmentData> LoadAdditionTreatmentDataAsync(long treatmentId, bool isApprovedSurgeryOnly, ScreenLookups lookups)
        {
            AdditionTreatmentData result = new AdditionTreatmentData();
            try
            {
                CommonParam param = new CommonParam();
                HisSereServFilter ssFilter = new HisSereServFilter();
                ssFilter.TREATMENT_ID = treatmentId;
                Task<List<HIS_SERE_SERV>> sereServTask = GetListAsync<HIS_SERE_SERV>(ExecuteRoomV2UriStore.HIS_SERE_SERV_GET, ssFilter, param);

                HisServiceReqLViewFilter reqFilter = new HisServiceReqLViewFilter();
                reqFilter.TREATMENT_ID = treatmentId;
                if (isApprovedSurgeryOnly)
                {
                    reqFilter.IS__APPROVED_SURGERY__OR__IS_EMERGENCY = true;
                }
                Task<List<L_HIS_SERVICE_REQ>> reqTask = GetListAsync<L_HIS_SERVICE_REQ>(ExecuteRoomV2UriStore.HIS_SERVICE_REQ_GET_LVIEW, reqFilter, param);

                List<HIS_SERE_SERV> sereServs = await sereServTask.ConfigureAwait(false);
                // order number and sample times of the requests (not in the L view)
                Task<List<HIS_SERVICE_REQ>> extraTask = null;
                List<long> reqIds = sereServs.Where(o => o.SERVICE_REQ_ID.HasValue).Select(o => o.SERVICE_REQ_ID.Value).Distinct().ToList();
                if (reqIds.Any())
                {
                    HisServiceReqFilter dynFilter = new HisServiceReqFilter();
                    dynFilter.IDs = reqIds;
                    dynFilter.ColumnParams = new List<string>() { "ID", "NUM_ORDER", "SAMPLE_TIME", "SERVICE_REQ_STT_ID", "RECEIVE_SAMPLE_TIME" };
                    extraTask = GetListAsync<HIS_SERVICE_REQ>(ExecuteRoomV2UriStore.HIS_SERVICE_REQ_GET_DYNAMIC, dynFilter, param);
                }
                result.ServiceReqs = await reqTask.ConfigureAwait(false);
                Dictionary<long, HIS_SERVICE_REQ> reqExtras = new Dictionary<long, HIS_SERVICE_REQ>();
                if (extraTask != null)
                {
                    List<HIS_SERVICE_REQ> extras = await extraTask.ConfigureAwait(false);
                    reqExtras = extras.GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First());
                }

                Dictionary<long, L_HIS_SERVICE_REQ> reqById = result.ServiceReqs.GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First());
                Dictionary<long, V_HIS_SERVICE> services = lookups.Services;
                Dictionary<long, HIS_DEPARTMENT> departments = lookups.Departments;
                Dictionary<long, V_HIS_ROOM> rooms = lookups.Rooms;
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

        #region Request cards
        /// <summary>Images of imageCollectionTree: request status and "view result".</summary>
        private const int IMAGE_NOT_PROCESSED = 0;
        private const int IMAGE_PROCESSING = 1;
        private const int IMAGE_SAMPLE_RECEIVED = 2;
        private const int IMAGE_FINISHED = 4;
        private const int IMAGE_SAMPLE_TAKEN = 5;
        private const int IMAGE_VIEW_RESULT = 6;

        /// <summary>Chip bar in place of the row of tabs, card view in place of the trees.</summary>
        private AdditionChipBar additionChipBar;
        private ServiceReqCardView additionCardView;
        /// <summary>Key of the selected chip: null for "Tat ca" (the chip selected when the screen opens), a service type id, EXAM_TAB_TAG or a document tag.</summary>
        private object additionSelectedKey;

        /// <summary>Creates the chip bar (in the place of the tab row) and the card view (in the panel of the trees), once.</summary>
        private void EnsureAdditionViews()
        {
            if (additionCardView != null) return;
            HideAdditionTotal();
            additionCardView = new ServiceReqCardView();
            additionCardView.Dock = DockStyle.Fill;
            additionCardView.Font = DevExpress.Utils.AppearanceObject.DefaultFont;
            additionCardView.ResultImage = imageCollectionTree.Images[IMAGE_VIEW_RESULT];
            additionCardView.ResendImage = repositoryItemButtonResend.Buttons.Count > 0 ? repositoryItemButtonResend.Buttons[0].Image : null;
            additionCardView.ResultToolTip = GetLang("AdditionCard.ResultToolTip");
            additionCardView.ResendToolTip = GetLang("AdditionCard.ResendToolTip");
            additionCardView.EmptyText = GetLang("AdditionCard.Empty");
            additionCardView.ViewResultClicked += additionCardView_ViewResultClicked;
            additionCardView.ResendClicked += additionCardView_ResendClicked;
            panelAdditionTree.Controls.Add(additionCardView);

            additionChipBar = new AdditionChipBar();
            additionChipBar.Font = DevExpress.Utils.AppearanceObject.DefaultFont;
            additionChipBar.ChipClicked += additionChipBar_ChipClicked;
            additionChipBar.NaturalHeightChanged += additionChipBar_NaturalHeightChanged;
            layoutControl1.BeginUpdate();
            try
            {
                // the item takes the chip bar in place of the tab control; assigning Control adds it to the layout,
                // and the tab control is taken out of the layout (a control left in Controls without an item of its
                // own is put in a new item by the layout, which showed as an empty box over the chips)
                lciTabAdditionType.Control = additionChipBar;
                layoutControl1.Controls.Remove(tabAdditionType);
                tabAdditionType.Visible = false;
                lciTabAdditionType.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
                FillRightBottomPages();
            }
            finally
            {
                layoutControl1.EndUpdate();
            }
        }

        /// <summary>
        /// The pages under the chips (cards, request documents, result documents) fill their area without a frame:
        /// the tab group draws a frame around its page that no setting hides (its headers are already hidden), so its
        /// content items leave it for the column where it stands and the tab group is hidden. The tab group still holds
        /// the selected page (the documents load reads it); ShowRightBottomItems shows the item of that page.
        /// The area takes the background of the patient panel, the cards stand out on it.
        /// </summary>
        private void FillRightBottomPages()
        {
            try
            {
                DevExpress.XtraLayout.Utils.Padding none = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
                lciEmrDocumentResult.Move(tabRightBottom, DevExpress.XtraLayout.Utils.InsertType.Bottom);
                lciEmrDocumentReq.Move(tabRightBottom, DevExpress.XtraLayout.Utils.InsertType.Bottom);
                lciGridControlAddition.Move(tabRightBottom, DevExpress.XtraLayout.Utils.InsertType.Bottom);
                lciGridControlExam.Move(lciGridControlAddition, DevExpress.XtraLayout.Utils.InsertType.Right);
                tabRightBottom.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                foreach (DevExpress.XtraLayout.LayoutControlItem item in new DevExpress.XtraLayout.LayoutControlItem[] { lciGridControlAddition, lciGridControlExam, lciEmrDocumentReq, lciEmrDocumentResult })
                {
                    item.Padding = none;
                    item.Spacing = none;
                }
                panelAdditionTree.BackColor = PATIENT_PANEL_BACK;
                additionCardView.BackColor = PATIENT_PANEL_BACK;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Shows the item of the selected chip under the chips: cards, examination detail, or one of the two document pages.</summary>
        private void ShowRightBottomItems(object tag)
        {
            bool isReq = DOCUMENT_REQ_TAB_TAG.Equals(tag);
            bool isResult = DOCUMENT_RESULT_TAB_TAG.Equals(tag);
            bool isExam = EXAM_TAB_TAG.Equals(tag);
            layoutControl1.BeginUpdate();
            try
            {
                lciGridControlAddition.Visibility = (!isReq && !isResult && !isExam) ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                lciGridControlExam.Visibility = isExam ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                lciEmrDocumentReq.Visibility = isReq ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                lciEmrDocumentResult.Visibility = isResult ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }
            finally
            {
                layoutControl1.EndUpdate();
            }
        }

        /// <summary>The "Tong tien" line under the tabs is not shown: the cards take its room.</summary>
        private void HideAdditionTotal()
        {
            try
            {
                layoutControl1.BeginUpdate();
                try
                {
                    lciLblAdditionTotal.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    emptySpaceItem2.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                }
                finally
                {
                    layoutControl1.EndUpdate();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>The chip bar is as tall as its lines of chips.</summary>
        private void additionChipBar_NaturalHeightChanged(object sender, EventArgs e)
        {
            try
            {
                int height = Math.Max(additionChipBar.Font.Height + 12, additionChipBar.NaturalHeight);
                if (lciTabAdditionType.MinSize.Height == height && lciTabAdditionType.MaxSize.Height == height) return;
                layoutControl1.BeginUpdate();
                try
                {
                    lciTabAdditionType.MinSize = new Size(Math.Max(1, lciTabAdditionType.MinSize.Width), height);
                    lciTabAdditionType.MaxSize = new Size(0, height);
                }
                finally
                {
                    layoutControl1.EndUpdate();
                }
                // a second line of chips takes its room from the tabs below, not from the patient panel
                FitPatientPanelHeight();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void additionChipBar_ChipClicked(object key)
        {
            try
            {
                additionSelectedKey = key;
                ShowSelectedTab();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Service types of the services of the treatment, in the order of the service type list.</summary>
        private List<HIS_SERVICE_TYPE> GetAdditionServiceTypes()
        {
            HashSet<long> typeIds = new HashSet<long>(additionSereServs.Select(o => o.TDL_SERVICE_TYPE_ID));
            return BackendDataWorker.Get<HIS_SERVICE_TYPE>()
                .Where(o => typeIds.Contains(o.ID))
                .OrderBy(o => o.NUM_ORDER ?? long.MaxValue).ThenBy(o => o.ID).ToList();
        }

        /// <summary>Requests of the services of one type: finished ones and all (as the tab title "(finished/total)" of the tree).</summary>
        private static void CountRequests(List<TreeSereServADO> services, out int finished, out int total)
        {
            finished = 0;
            total = 0;
            foreach (IGrouping<long?, TreeSereServADO> request in services.GroupBy(o => o.SERVICE_REQ_ID))
            {
                TreeSereServADO first = request.First();
                if (first.SERVICE_REQ_STT_ID <= 0) continue;
                total++;
                if (first.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT) finished++;
            }
        }

        /// <summary>
        /// One chip per entry above the right bottom panel: "Tat ca", "Kham benh" for an examination request, one per service type
        /// (green when all its requests are finished, amber with "finished/total" else), then "Phieu chi dinh", "Phieu tra ket qua".
        /// The selected chip is kept when it is still there.
        /// </summary>
        private void BindAdditionTabs(bool isExamRequest)
        {
            try
            {
                List<AdditionChip> chips = new List<AdditionChip>();
                chips.Add(new AdditionChip() { Key = null, Text = GetLang("AdditionTab.All"), Kind = AdditionChipKind.Neutral });
                if (isExamRequest) chips.Add(new AdditionChip() { Key = EXAM_TAB_TAG, Text = GetLang("ExamTab.Title"), Kind = AdditionChipKind.Neutral });
                foreach (HIS_SERVICE_TYPE type in GetAdditionServiceTypes())
                {
                    int finished, total;
                    CountRequests(additionSereServs.Where(o => o.TDL_SERVICE_TYPE_ID == type.ID).ToList(), out finished, out total);
                    bool done = total > 0 && finished == total;
                    chips.Add(new AdditionChip()
                    {
                        Key = type.ID,
                        Text = done ? type.SERVICE_TYPE_NAME : String.Format("{0} {1}/{2}", type.SERVICE_TYPE_NAME, finished, total),
                        Kind = done ? AdditionChipKind.Done : AdditionChipKind.Pending,
                        ToolTip = FormatLang("AdditionChip.ToolTip", String.Format("{0}/{1}", finished, total))
                    });
                }
                chips.Add(new AdditionChip() { Key = DOCUMENT_REQ_TAB_TAG, Text = GetLang("UCExecuteRoomV2.lcgDocumentReq.Text"), Kind = AdditionChipKind.Document });
                chips.Add(new AdditionChip() { Key = DOCUMENT_RESULT_TAB_TAG, Text = GetLang("UCExecuteRoomV2.lcgDocumentResult.Text"), Kind = AdditionChipKind.Document });
                if (!chips.Any(o => Equals(o.Key, additionSelectedKey))) additionSelectedKey = null;
                additionChipBar.SetChips(chips, additionSelectedKey);
                ShowSelectedTab();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Image of the request in imageCollectionTree, as the request node of the tree: white, green (sample taken), yellow, orange (sample received), red.</summary>
        private static int GetRequestImageIndex(TreeSereServADO data)
        {
            if (data == null || data.SERVICE_REQ_STT_ID <= 0) return -1;
            bool isTest = data.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__XN;
            if (data.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                return (isTest && data.SAMPLE_TIME != null) ? IMAGE_SAMPLE_TAKEN : IMAGE_NOT_PROCESSED;
            if (data.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL)
                return (isTest && data.RECEIVE_SAMPLE_TIME != null) ? IMAGE_SAMPLE_RECEIVED : IMAGE_PROCESSING;
            if (data.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT) return IMAGE_FINISHED;
            return -1;
        }

        /// <summary>Groups of request cards of the services, of one service type or of all.</summary>
        private List<ReqCardGroup> BuildAdditionGroups(long? serviceTypeId)
        {
            List<ReqCardGroup> result = new List<ReqCardGroup>();
            ScreenLookups lookups = GetScreenLookups();
            Dictionary<long, V_HIS_ROOM> rooms = lookups.Rooms;
            Dictionary<long, HIS_DEPARTMENT> departments = lookups.Departments;
            foreach (HIS_SERVICE_TYPE type in GetAdditionServiceTypes())
            {
                if (serviceTypeId.HasValue && type.ID != serviceTypeId.Value) continue;
                List<TreeSereServADO> ofType = additionSereServs.Where(o => o.TDL_SERVICE_TYPE_ID == type.ID).ToList();
                int finished, total;
                CountRequests(ofType, out finished, out total);
                ReqCardGroup group = new ReqCardGroup();
                group.Title = type.SERVICE_TYPE_NAME;
                group.Summary = String.Format("{0}/{1}", finished, total);
                group.IsDone = total > 0 && finished == total;
                foreach (IGrouping<long?, TreeSereServADO> request in ofType.GroupBy(o => o.SERVICE_REQ_ID).OrderBy(o => o.First().TDL_SERVICE_REQ_CODE))
                {
                    group.Cards.Add(BuildRequestCard(type, request.ToList(), rooms, departments));
                }
                result.Add(group);
            }
            return result;
        }

        private ReqCard BuildRequestCard(HIS_SERVICE_TYPE type, List<TreeSereServADO> services, Dictionary<long, V_HIS_ROOM> rooms, Dictionary<long, HIS_DEPARTMENT> departments)
        {
            TreeSereServADO first = services.First();
            ReqCard card = new ReqCard();
            int image = GetRequestImageIndex(first);
            card.StatusImage = image >= 0 ? imageCollectionTree.Images[image] : null;
            card.Code = first.TDL_SERVICE_REQ_CODE;
            if (type.ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH && first.NUM_ORDER.HasValue) card.Order = FormatLang("AdditionCard.Order", first.NUM_ORDER.Value.ToString());
            V_HIS_ROOM room;
            HIS_DEPARTMENT department;
            rooms.TryGetValue(first.TDL_EXECUTE_ROOM_ID, out room);
            departments.TryGetValue(first.TDL_EXECUTE_DEPARTMENT_ID, out department);
            card.Place = JoinParts(room != null ? room.ROOM_NAME : null, department != null ? department.DEPARTMENT_NAME : null);
            card.CanResend = type.ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__XN && first.SERVICE_REQ_ID.HasValue;
            card.Tag = first.SERVICE_REQ_ID;
            bool isMedicine = type.ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC || type.ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__VT;
            foreach (TreeSereServADO service in services.OrderBy(o => o.TDL_SERVICE_CODE))
            {
                ReqCardService line = new ReqCardService();
                line.Code = service.TDL_SERVICE_CODE;
                line.Name = service.TDL_SERVICE_NAME;
                // medicine and material: amount and unit, as the column "Chu y" of the tree
                if (isMedicine) line.Note = JoinParts(service.AMOUNT.ToString("#,##0.####"), service.SERVICE_UNIT_NAME);
                line.CanViewResult = !isMedicine && CanShowAdditionResult(service);
                line.Tag = service;
                card.Services.Add(line);
            }
            return card;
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
        private void additionCardView_ViewResultClicked(object tag)
        {
            try
            {
                TreeSereServADO data = tag as TreeSereServADO;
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

        /// <summary>Resend the test request of the card to the analyser (Roche).</summary>
        private void additionCardView_ResendClicked(object tag)
        {
            CommonParam param = new CommonParam();
            bool success = false;
            try
            {
                long? serviceReqId = tag as long?;
                if (!serviceReqId.HasValue) return;
                WaitingManager.Show();
                success = new BackendAdapter(param).Post<bool>(ExecuteRoomV2UriStore.HIS_TEST_SERVICE_REQ_RESEND, ApiConsumers.MosConsumer, serviceReqId.Value, param);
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

        /// <summary>The resend button of the tree is no longer shown (the card has its own icon); kept for the designer.</summary>
        private void repositoryItemButtonResend_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            Inventec.Common.Logging.LogSystem.Debug("repositoryItemButtonResend_ButtonClick: replaced by the resend icon of the request card");
        }
        #endregion

        #region Tabs
        private const string DOCUMENT_REQ_TAB_TAG = "DOC_REQ";
        private const string DOCUMENT_RESULT_TAB_TAG = "DOC_RESULT";

        /// <summary>The row of tabs is replaced by the chip bar; kept for the designer.</summary>
        private void tabAdditionType_SelectedPageChanged(object sender, DevExpress.XtraTab.TabPageChangedEventArgs e)
        {
            Inventec.Common.Logging.LogSystem.Debug("tabAdditionType_SelectedPageChanged: replaced by the chip bar");
        }

        private bool IsDocumentTab(object tag)
        {
            return DOCUMENT_REQ_TAB_TAG.Equals(tag) || DOCUMENT_RESULT_TAB_TAG.Equals(tag);
        }

        /// <summary>Page of tabRightBottom for the selected chip (its change loads the documents and is kept with ControlState), then the cards.</summary>
        private void ShowSelectedTab()
        {
            try
            {
                object tag = additionSelectedKey;
                DevExpress.XtraLayout.LayoutControlGroup page = DOCUMENT_REQ_TAB_TAG.Equals(tag) ? lcgDocumentReq
                    : DOCUMENT_RESULT_TAB_TAG.Equals(tag) ? lcgDocumentResult : lcgAddition;
                if (tabRightBottom.SelectedTabPage != page) tabRightBottom.SelectedTabPage = page;
                ShowRightBottomItems(tag);
                if (IsDocumentTab(tag)) LoadEmrDocumentOfRow(GetFocusedRow());
                else ShowAdditionOfSelectedTab();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Cards of the selected service type (all for "Tat ca"), or the examination detail.</summary>
        private void ShowAdditionOfSelectedTab()
        {
            try
            {
                bool isExamTab = EXAM_TAB_TAG.Equals(additionSelectedKey);
                if (isExamTab)
                {
                    FillExamDetail(additionRow);
                    return;
                }
                additionCardView.SetGroups(BuildAdditionGroups(additionSelectedKey as long?));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
        #endregion
    }
}
