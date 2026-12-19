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
using DevExpress.XtraBars;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using HIS.Desktop.Plugins.ExecuteRoomV2.Base;
using HIS.Desktop.Plugins.ExecuteRoomV2.Config;
using HIS.Desktop.Plugins.Library.FormMedicalRecord;
using HIS.Desktop.Plugins.Library.FormMedicalRecord.Base;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.LanguageManager;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>Items of the right-click menu on a grid row.</summary>
    enum RowMenuType
    {
        DetailMedicalRecord,
        Execute,
        UnExecute,
        ServiceExecuteGroup,
        UnStart,
        SuaYeuCauKham,
        Khamsuckhoe,
        InPhieuKetQuaDaKy,
        Bordereau,
        AggrHospitalFees,
        TreatmentList,
        AnalyzeMedicalImageAI,
        ServiceReqList,
        TreatmentHistory,
        OtherForms,
        BenhAnNgoaiTru,
        Debate,
        MoiHoiChan,
        MoiKhamChuyenKhoa,
        AssignPaan,
        PhanLoaiBenhNhan,
        AllergyCard,
        ThongTinChuyenDen,
        SummaryInforTreatmentRecords,
        RoomTran,
        KeThuocVatTu,
        Thietlapkhotieuhao,
        HivTreatment,
        HisTransReqList,
        TuberclusisTreatment,
        KeDonCanLamSang,
        DoiDichVu,
        ChonMayXuLy,
        DoThiLuc
    }

    delegate void RowMenuItemClick(RowMenuType type);

    /// <summary>Returns a text of the plugin language file (Resources/Lang.*.resx) by key.</summary>
    delegate string RowMenuGetLang(string key);

    /// <summary>Input of the right-click menu.</summary>
    class RowPopupMenuADO
    {
        /// <summary>Right-clicked row (one service).</summary>
        internal SereServRowADO Row { get; set; }
        /// <summary>Service request of the right-clicked row.</summary>
        internal L_HIS_SERVICE_REQ ServiceReq { get; set; }
        /// <summary>Distinct service requests of the ticked rows.</summary>
        internal List<L_HIS_SERVICE_REQ> TickedServiceReqs { get; set; }
        internal long RoomId { get; set; }
        internal BarManager BarManager { get; set; }
        internal MediRecordMenuPopupProcessor EmrMenuPopupProcessor { get; set; }
        internal RowMenuItemClick ItemClick { get; set; }
        internal RowMenuGetLang GetLang { get; set; }
    }

    /// <summary>
    /// Builds the right-click menu of a grid row: the two menus of the old screen merged into one
    /// (HIS.Desktop.Plugins.ExecuteRoom\ExecuteRoomPopupMenuProcessor.cs for the service request,
    /// HIS.Desktop.Plugins.ExecuteRoom\PopupMenuProcessor.cs for the service), same captions, same conditions.
    /// </summary>
    class RowPopupMenuProcessor
    {
        private const int IMAGE__NONE = -1;

        private RowPopupMenuADO ado;
        private PopupMenu menu;

        internal RowPopupMenuProcessor(RowPopupMenuADO ado)
        {
            this.ado = ado;
        }

        /// <summary>The menu is open (the automatic reload waits).</summary>
        internal bool IsMenuOpen
        {
            get
            {
                try
                {
                    return menu != null && menu.Visible;
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn(ex);
                    return false;
                }
            }
        }

        internal void InitMenu()
        {
            try
            {
                if (ado == null || ado.ServiceReq == null || ado.BarManager == null) return;

                menu = new PopupMenu(ado.BarManager);
                menu.ItemLinks.Clear();

                InitEmrMenuGroup(GetTreatment());

                List<BarItem> items = new List<BarItem>();
                AddExecuteItems(items);
                AddRecordItems(items);
                AddServiceItems(items);

                menu.AddItems(items.ToArray());
                menu.ShowPopup(System.Windows.Forms.Cursor.Position);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private HIS_TREATMENT GetTreatment()
        {
            try
            {
                CommonParam param = new CommonParam();
                HisTreatmentFilter filter = new HisTreatmentFilter();
                filter.ID = ado.ServiceReq.TREATMENT_ID;
                List<HIS_TREATMENT> treatments = new BackendAdapter(param).Get<List<HIS_TREATMENT>>(
                    HIS.Desktop.ApiConsumer.HisRequestUriStore.HIS_TREATMENT_GET, ApiConsumers.MosConsumer, filter, param);
                HIS_TREATMENT treatment = treatments != null ? treatments.FirstOrDefault() : null;
                if (treatment == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("Cannot get HIS_TREATMENT, the medical record menu group is skipped."
                        + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => filter), filter));
                }
                return treatment;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        /// <summary>
        /// Medical record (EMR cover) menu group of the patient. The cover type comes from the treatment,
        /// else from HIS_EMR_COVER_CONFIG of the working room, else of the department of the working room.
        /// A failure here must not prevent the rest of the menu from showing.
        /// </summary>
        private void InitEmrMenuGroup(HIS_TREATMENT treatment)
        {
            try
            {
                if (treatment == null || ado.EmrMenuPopupProcessor == null) return;

                EmrInputADO emrInputAdo = new EmrInputADO();
                emrInputAdo.TreatmentId = treatment.ID;
                emrInputAdo.PatientId = treatment.PATIENT_ID;

                var workPlace = HIS.Desktop.LocalStorage.LocalData.WorkPlace.WorkPlaceSDO.FirstOrDefault(o => o.RoomId == ado.RoomId);
                long? departmentId = workPlace != null ? (long?)workPlace.DepartmentId : null;
                if (workPlace == null)
                {
                    Inventec.Common.Logging.LogSystem.Warn("InitEmrMenuGroup: no WorkPlaceSDO of roomId = " + ado.RoomId);
                }

                if (treatment.EMR_COVER_TYPE_ID != null)
                {
                    emrInputAdo.EmrCoverTypeId = treatment.EMR_COVER_TYPE_ID.Value;
                }
                else
                {
                    List<HIS_EMR_COVER_CONFIG> activeConfigs = BackendDataWorker.Get<HIS_EMR_COVER_CONFIG>()
                        .Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE
                            && o.TREATMENT_TYPE_ID == treatment.TDL_TREATMENT_TYPE_ID).ToList();
                    List<HIS_EMR_COVER_CONFIG> configs = activeConfigs.Where(o => o.ROOM_ID == ado.RoomId).ToList();
                    if (configs.Count == 0 && departmentId.HasValue)
                    {
                        configs = activeConfigs.Where(o => o.DEPARTMENT_ID == departmentId.Value).ToList();
                    }

                    if (configs.Count == 1)
                    {
                        emrInputAdo.EmrCoverTypeId = configs[0].EMR_COVER_TYPE_ID;
                    }
                    else if (configs.Count > 1)
                    {
                        emrInputAdo.lstEmrCoverTypeId = configs.Select(o => o.EMR_COVER_TYPE_ID).ToList();
                    }
                }

                emrInputAdo.roomId = ado.RoomId;
                if (departmentId.HasValue)
                {
                    emrInputAdo.DepartmentId = departmentId.Value;
                }
                emrInputAdo.TreatmentTypeId = ado.ServiceReq.TDL_TREATMENT_TYPE_ID;
                emrInputAdo.Treatment = treatment;
                ado.EmrMenuPopupProcessor.InitMenu(menu, ado.BarManager, emrInputAdo);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("InitEmrMenuGroup failed, the medical record menu group is skipped.", ex);
            }
        }

        /// <summary>Items that process the service request.</summary>
        private void AddExecuteItems(List<BarItem> items)
        {
            try
            {
                L_HIS_SERVICE_REQ sr = ado.ServiceReq;
                bool isFinished = sr.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT;
                bool isExam = sr.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH;

                items.Add(NewItem(GetLang("UCExecuteRoomV2.Menu.DetailMedicalRecord"), RowMenuType.DetailMedicalRecord, 1));

                if (isFinished)
                {
                    items.Add(NewItemOld("UCExecuteRoom.btnUnFinish.Text", RowMenuType.UnExecute, 3));
                }
                else
                {
                    items.Add(NewItemOld("UCExecuteRoom.btnExecute.Text", RowMenuType.Execute, 2));
                }

                if (ado.TickedServiceReqs != null
                    && ado.TickedServiceReqs.Count(o => o.EXE_SERVICE_MODULE_ID == IMSys.DbConfig.HIS_RS.HIS_EXE_SERVICE_MODULE.ID__XULYDV) > 1)
                {
                    items.Add(NewItemOld("UCExecuteRoom.btnitemServiceExecuteGroup.Text", RowMenuType.ServiceExecuteGroup, 2));
                }

                if (sr.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL)
                {
                    items.Add(NewItemOld("UCExecuteRoom.btnUnStart.Text", RowMenuType.UnStart, 2));
                }

                if (isExam && sr.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                {
                    items.Add(NewItemOld("UCExecuteRoom.menu3.Text", RowMenuType.SuaYeuCauKham, 3));
                }

                if (isExam)
                {
                    items.Add(NewItemOld("UCExecuteRoom.menu2.Text", RowMenuType.Khamsuckhoe, 3));
                }

                if (isFinished && !isExam)
                {
                    items.Add(NewItemOld("UCExecuteRoom.btnInKetQuaDaKy.Text", RowMenuType.InPhieuKetQuaDaKy, 1));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Items about the treatment record of the patient.</summary>
        private void AddRecordItems(List<BarItem> items)
        {
            try
            {
                L_HIS_SERVICE_REQ sr = ado.ServiceReq;

                items.Add(NewItemOld("UCExecuteRoom.btnBordereau.Text", RowMenuType.Bordereau, 5));
                items.Add(NewItemOld("UCExecuteRoom.btnAggrHospitalFees.Text", RowMenuType.AggrHospitalFees, 2));
                items.Add(NewItemOld("UCExecuteRoom.menu1.Text", RowMenuType.TreatmentList, 3));
                if (!String.IsNullOrEmpty(PopupMenuCFG.AiConnectionInfo))
                {
                    items.Add(NewItemOld("UCExecuteRoom.btnAnalyzeMedicalImageAI.Text", RowMenuType.AnalyzeMedicalImageAI, 3));
                }
                items.Add(NewItemOld("UCExecuteRoom.btnServiceReqList.Text", RowMenuType.ServiceReqList, 5));
                items.Add(NewItemOld("UCExecuteRoom.btnTreatmentHistory.Text", RowMenuType.TreatmentHistory, 3));
                items.Add(NewItemOld("UCExecuteRoom.btnBieuMauKhac.Text", RowMenuType.OtherForms, 5));
                items.Add(NewItemOld("UCExecuteRoom.btnBenhAnNgoaiTru.Text", RowMenuType.BenhAnNgoaiTru, 3));
                items.Add(NewItemOld("UCExecuteRoom.btnBienBanHoiChan.Text", RowMenuType.Debate, 2));
                items.Add(NewItemOld("UCExecuteRoom.btnMoiHoiChan.Text", RowMenuType.MoiHoiChan, 2));
                items.Add(NewItem(GetLang("UCExecuteRoomV2.Menu.MoiKhamChuyenKhoa"), RowMenuType.MoiKhamChuyenKhoa, 2));
                items.Add(NewItemOld("UCExecuteRoom.btnAssignPaan.Text", RowMenuType.AssignPaan, 3));
                items.Add(NewItem(GetLang("UCExecuteRoomV2.Menu.PhanLoaiBenhNhan"), RowMenuType.PhanLoaiBenhNhan, 5));
                items.Add(NewItemOld("UCExecuteRoom.menu4.Text", RowMenuType.AllergyCard, 3));
                items.Add(NewItemOld("UCExecuteRoom.btnThongTinChuyenDen.Text", RowMenuType.ThongTinChuyenDen, 1));
                items.Add(NewItemOld("UCExecuteRoom.btnSummaryInforTreatmentRecords.Text", RowMenuType.SummaryInforTreatmentRecords, 1));

                if (sr.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL
                    && sr.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)
                {
                    items.Add(NewItemOld("UCExecuteRoom.btnRoomTran.Text", RowMenuType.RoomTran, 5));
                }

                items.Add(NewItemOld("UCExecuteRoom.btnKeThuocVatTu.Text", RowMenuType.KeThuocVatTu, 4));
                items.Add(NewItemOld("UCExecuteRoom.btnThietlapkhotieuhao.Text", RowMenuType.Thietlapkhotieuhao, 7));
                items.Add(NewItemOld("UCExecuteRoom.btnHivTreatment.Text", RowMenuType.HivTreatment, 7));
                items.Add(NewItem(GetLang("UCExecuteRoomV2.Menu.HisTransReqList"), RowMenuType.HisTransReqList, 7));
                items.Add(NewItem(GetLang("UCExecuteRoomV2.Menu.TuberclusisTreatment"), RowMenuType.TuberclusisTreatment, 8));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Items of the service of the row and of the ticked services.</summary>
        private void AddServiceItems(List<BarItem> items)
        {
            try
            {
                L_HIS_SERVICE_REQ sr = ado.ServiceReq;
                // a request row without service has no service item
                if (ado.Row != null && ado.Row.IsServiceReqOnly) return;
                long serviceTypeId = ado.Row != null ? ado.Row.TDL_SERVICE_TYPE_ID : 0;

                bool isSubclinicalService = serviceTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__NS
                    || serviceTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__SA
                    || serviceTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__XN
                    || serviceTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__TDCN
                    || serviceTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__CDHA;

                if (isSubclinicalService && sr.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)
                {
                    items.Add(NewItem(GetLang("UCExecuteRoomV2.Menu.KeDonCanLamSang"), RowMenuType.KeDonCanLamSang, IMAGE__NONE));
                    if (sr.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                    {
                        items.Add(NewItem(GetLang("UCExecuteRoomV2.Menu.DoiDichVu"), RowMenuType.DoiDichVu, IMAGE__NONE));
                    }
                }

                // One item replaces "...cho cac chi dinh duoc chon" and "...cho cac dich vu duoc chon" of the old screen.
                items.Add(NewItem(GetLang("UCExecuteRoomV2.Menu.ChonMayXuLy"), RowMenuType.ChonMayXuLy, 7));

                if (serviceTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH)
                {
                    items.Add(NewItem(GetLang("UCExecuteRoomV2.Menu.DoThiLuc"), RowMenuType.DoThiLuc, IMAGE__NONE));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private string GetLang(string key)
        {
            try
            {
                return ado.GetLang != null ? ado.GetLang(key) : "";
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return "";
        }

        /// <summary>Item whose caption is in the language file copied from the old screen (Resources/LangExecuteRoom.*.resx).</summary>
        private BarButtonItem NewItemOld(string languageKey, RowMenuType type, int imageIndex)
        {
            string caption = "";
            try
            {
                if (ResourceLangManager.LanguageUCExecuteRoom == null)
                {
                    ResourceLangManager.InitResourceLanguageManager();
                }
                caption = Inventec.Common.Resource.Get.Value(languageKey, ResourceLangManager.LanguageUCExecuteRoom, LanguageManager.GetCulture());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return NewItem(caption, type, imageIndex);
        }

        private BarButtonItem NewItem(string caption, RowMenuType type, int imageIndex)
        {
            BarButtonItem item = imageIndex == IMAGE__NONE
                ? new BarButtonItem(ado.BarManager, caption)
                : new BarButtonItem(ado.BarManager, caption, imageIndex);
            item.Tag = type;
            item.ItemClick += new ItemClickEventHandler(Item_ItemClick);
            return item;
        }

        private void Item_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                if (e.Item != null && e.Item.Tag is RowMenuType && ado.ItemClick != null)
                {
                    ado.ItemClick((RowMenuType)e.Item.Tag);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
