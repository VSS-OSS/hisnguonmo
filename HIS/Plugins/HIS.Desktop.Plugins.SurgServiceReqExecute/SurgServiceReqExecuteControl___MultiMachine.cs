using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.Plugins.SurgServiceReqExecute.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.SurgServiceReqExecute
{
    /// <summary>
    /// Chon NHIEU may cho 1 dich vu phau thuat thu thuat.
    /// MACHINE_ID/MACHINE_CODE giu nguyen y nghia cu = may DAU TIEN (cac noi khac van doc 1 may),
    /// MACHINE_IDS/MACHINE_CODES = ca danh sach may da tich, ngan cach bang dau CHAM PHAY.
    /// Port tu man Xu ly dich vu can lam sang (HIS.Desktop.Plugins.ServiceExecute).
    /// </summary>
    public partial class SurgServiceReqExecuteControl
    {
        /// <summary>
        /// Ten cot checkbox chon dong do DevExpress TU SINH khi MultiSelectMode = CheckBoxRowSelect.
        /// Cot nay khong nam trong view.Columns nen chi doi chieu duoc bang ten.
        /// </summary>
        private const string CHECKBOX_SELECTOR_COLUMN_NAME = "DX$CheckboxSelectorColumn";

        /// <summary>
        /// Ky tu ngan cach danh sach may. May tram ghi bang dau cham phay,
        /// van chap nhan dau phay de doc duoc du lieu luu truoc day.
        /// </summary>
        private static readonly char[] MACHINE_SEPARATORS = new char[] { ';', ',' };

        /// <summary>
        /// Anh chup danh sach may luc mo popup, de Esc con hoan tac duoc.
        /// null = khong co phien tich nao dang mo.
        /// </summary>
        private List<long> machineOriginIds_MultiMachine;

        /// <summary>
        /// Dang tich lai theo du lieu da luu, khong phai nguoi dung thao tac.
        /// </summary>
        private bool isRestoreCheckedMachine_MultiMachine;

        /// <summary>
        /// Cac may cua dich vu dang xu ly, theo dung thu tu nguoi dung da chon.
        /// </summary>
        private List<long> currentMachineIds_MultiMachine = new List<long>();

        /// <summary>
        /// Ten CA danh sach may dang chon (ngan cach "; "), de cboMachine_CustomDisplayText hien len o nhap.
        /// Tinh san trong DisplayCurrentMachines_MultiMachine, khong tra cuu lai moi lan editor ve.
        /// </summary>
        private string currentMachineNames_MultiMachine = "";

        /// <summary>
        /// Phim cuoi cung nguoi dung bam khi popup dang mo (Enter/Esc), de cboMachine_Closed biet
        /// popup dong vi dau: CloseMode = Cancel ca khi bam Esc lan khi bam nut mui ten dong popup.
        /// </summary>
        private Keys popupCloseKey_MultiMachine = Keys.None;

        /// <summary>
        /// May dang chon tren danh sach luc bam Enter (xem GetPopupPickedMachineId_MultiMachine).
        /// </summary>
        private long? popupPickedMachineId_MultiMachine;

        /// <summary>
        /// Dang dong popup do click chuot vao cot ma/ten may (gridView3_MouseDown), khong phai do ban phim.
        /// </summary>
        private bool isClosingByMouse_MultiMachine;

        /// <summary>
        /// Tach chuoi ID may (vd "12;15") thanh danh sach, bo trung va bo gia tri khong hop le.
        /// </summary>
        private List<long> ParseMachineIds_MultiMachine(string machineIds)
        {
            List<long> result = new List<long>();
            try
            {
                if (string.IsNullOrWhiteSpace(machineIds)) return result;

                string[] tokens = machineIds.Split(MACHINE_SEPARATORS, StringSplitOptions.RemoveEmptyEntries);
                foreach (string token in tokens)
                {
                    long machineId;
                    if (long.TryParse(token.Trim(), out machineId) && machineId > 0 && !result.Contains(machineId))
                    {
                        result.Add(machineId);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        /// <summary>
        /// Cac may da luu cua dich vu: uu tien MACHINE_IDS (nhieu may),
        /// chua co thi lay MACHINE_ID (du lieu cu, truoc khi bo sung tinh nang).
        /// </summary>
        private List<long> GetSavedMachineIds_MultiMachine()
        {
            List<long> result = new List<long>();
            try
            {
                if (this.SereServExt == null) return result;

                result = ParseMachineIds_MultiMachine(this.SereServExt.MACHINE_IDS);
                if (result.Count == 0 && this.SereServExt.MACHINE_ID.HasValue && this.SereServExt.MACHINE_ID.Value > 0)
                {
                    result.Add(this.SereServExt.MACHINE_ID.Value);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        private HIS_MACHINE GetMachineById_MultiMachine(long machineId)
        {
            try
            {
                if (machineId <= 0) return null;

                var allMachines = BackendDataWorker.Get<HIS_MACHINE>();
                return allMachines != null ? allMachines.FirstOrDefault(o => o.ID == machineId) : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return null;
        }

        /// <summary>
        /// Danh sach may dang duoc tich tren popup, theo dung thu tu dong hien thi.
        /// Tra null khi co dong duoc chon ma khong doc duoc dong nao (DataSource khong phai HIS_MACHINE):
        /// tra list rong se bi hieu nham thanh "nguoi dung da bo tich het".
        /// </summary>
        private List<HIS_MACHINE> GetCheckedMachines_MultiMachine(GridView view)
        {
            List<HIS_MACHINE> result = new List<HIS_MACHINE>();
            try
            {
                if (view == null) return result;

                int[] rowHandles = view.GetSelectedRows();
                if (rowHandles == null || rowHandles.Length == 0) return result;

                bool anyCast = false;
                foreach (int rowHandle in rowHandles.OrderBy(o => o))
                {
                    var machine = view.GetRow(rowHandle) as HIS_MACHINE;
                    if (machine == null) continue;
                    anyCast = true;
                    if (machine.ID <= 0) continue;
                    if (result.Any(o => o.ID == machine.ID)) continue;
                    result.Add(machine);
                }

                if (!anyCast) return null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        /// <summary>
        /// Gan may vao ext truoc khi luu.
        /// Gan VO DIEU KIEN ke ca khi khong con may nao: neu chi gan trong nhanh "co may"
        /// thi chuoi may cu se dong lai vinh vien, bo tich het ma van luu ten may cu.
        /// </summary>
        private void ApplyMachinesToExt(HIS_SERE_SERV_EXT ext)
        {
            try
            {
                if (ext == null) return;

                List<long> validIds = new List<long>();
                List<string> codes = new List<string>();
                foreach (long machineId in this.currentMachineIds_MultiMachine)
                {
                    var machine = GetMachineById_MultiMachine(machineId);
                    if (machine == null) continue;//bo may khong resolve duoc de 2 chuoi luon cung so phan tu
                    validIds.Add(machine.ID);
                    codes.Add(machine.MACHINE_CODE ?? "");
                }

                ext.MACHINE_ID = validIds.Count > 0 ? (long?)validIds[0] : null;
                ext.MACHINE_CODE = codes.Count > 0 ? codes[0] : null;
                ext.MACHINE_IDS = validIds.Count > 0 ? String.Join(";", validIds) : null;
                ext.MACHINE_CODES = codes.Count > 0 ? String.Join(";", codes) : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Hien thi cac may dang chon len o nhap va o ma may.
        /// EditValue = may DAU TIEN (de editor co gia tri ma ve text); ten CA danh sach may
        /// do cboMachine_CustomDisplayText tra ve.
        /// </summary>
        private void DisplayCurrentMachines_MultiMachine()
        {
            try
            {
                List<string> codes = new List<string>();
                List<string> names = new List<string>();
                long? firstMachineId = null;
                foreach (long machineId in this.currentMachineIds_MultiMachine)
                {
                    var machine = GetMachineById_MultiMachine(machineId);
                    if (machine == null) continue;
                    if (!firstMachineId.HasValue) firstMachineId = machine.ID;
                    codes.Add(machine.MACHINE_CODE ?? "");
                    names.Add(machine.MACHINE_NAME ?? "");
                }
                this.currentMachineNames_MultiMachine = String.Join("; ", names);

                if (this.cboMachine != null)
                {
                    //Gan null roi moi gan may dau tien: neu may dau tien khong doi ma gan thang thi khong sinh
                    //EditValueChanged, editor khong tinh lai text => o nhap khong hien ten may vua tich them.
                    this.cboMachine.EditValue = null;
                    if (firstMachineId.HasValue) this.cboMachine.EditValue = firstMachineId.Value;

                    //KHONG doi Properties (NullText, Buttons...) khi popup dang mo: DevExpress coi la doi cau hinh
                    //editor va dong popup ngay (OnPropertiesChanged_SyncPopup) => tich 1 may la popup tat.
                    //Nut xoa duoc cap nhat lai khi popup dong (cboMachine_Closed goi lai ham nay).
                    if (!this.cboMachine.IsPopupOpen)
                    {
                        bool hasMachine = this.currentMachineIds_MultiMachine.Count > 0;
                        if (this.cboMachine.Properties.Buttons[1].Visible != hasMachine)
                        {
                            this.cboMachine.Properties.Buttons[1].Visible = hasMachine;
                        }
                    }
                }

                //gan o ma may SAU EditValue de EditValueChanged khong ghi de
                if (this.txtMachineCode != null)
                {
                    this.txtMachineCode.Text = String.Join(";", codes);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// O nhap hien ten CA danh sach may dang chon. EditValue chi mang duoc may dau tien,
        /// nen de DevExpress tu tra ten theo EditValue thi chi ra ten 1 may.
        /// </summary>
        private void cboMachine_CustomDisplayText(object sender, DevExpress.XtraEditors.Controls.CustomDisplayTextEventArgs e)
        {
            try
            {
                if (this.currentMachineIds_MultiMachine == null || this.currentMachineIds_MultiMachine.Count == 0) return;
                if (String.IsNullOrEmpty(this.currentMachineNames_MultiMachine)) return;

                e.DisplayText = this.currentMachineNames_MultiMachine;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Ghi lai phim Enter/Esc bam khi popup dang mo. Su kien nay chay TRUOC khi popup dong.
        /// </summary>
        private void cboMachine_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (this.cboMachine == null || !this.cboMachine.IsPopupOpen) return;
                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Escape)
                {
                    this.popupCloseKey_MultiMachine = e.KeyCode;
                    this.popupPickedMachineId_MultiMachine = e.KeyCode == Keys.Enter ? GetPopupPickedMachineId_MultiMachine() : null;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// May nguoi dung dang chon tren danh sach luc bam Enter: dong dang focus, hoac dong duy nhat
        /// con lai sau khi go tim (go tim xong DevExpress chua focus dong nao). Khong doc EditValue:
        /// khi dong popup DevExpress van tra ve may cu neu chua focus dong nao.
        /// </summary>
        private long? GetPopupPickedMachineId_MultiMachine()
        {
            try
            {
                GridView view = this.cboMachine != null ? this.cboMachine.Properties.View as GridView : null;
                if (view == null) return null;

                HIS_MACHINE machine = null;
                if (view.IsDataRow(view.FocusedRowHandle))
                {
                    machine = view.GetRow(view.FocusedRowHandle) as HIS_MACHINE;
                }
                if (machine == null && view.RowCount == 1 && view.IsDataRow(0))
                {
                    machine = view.GetRow(0) as HIS_MACHINE;
                }
                return machine != null && machine.ID > 0 ? (long?)machine.ID : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return null;
        }

        /// <summary>
        /// Xu ly khi popup chon may dong:
        /// - Bam Esc: tra danh sach may ve dung trang thai truoc khi mo popup.
        /// - Dong cach khac (bam nut mui ten, click ra ngoai, Enter...): GIU cac may da tich.
        ///   Bam nut mui ten cung ra CloseMode = Cancel nen phai dua vao phim Esc, khong dua vao CloseMode.
        /// - Go tim roi Enter ma chua tich gi: chon dung may dang chon tren danh sach (giong go ma may roi Enter).
        ///   Lay may o luc bam Enter (cboMachine_KeyDown), khong lay EditValue.
        /// Tra ve true neu popup dong binh thuong (khong phai Esc).
        /// </summary>
        private bool ProcessPopupClosed_MultiMachine(PopupCloseMode closeMode)
        {
            bool result = true;
            try
            {
                Keys closeKey = this.popupCloseKey_MultiMachine;
                long? pickedMachineId = this.popupPickedMachineId_MultiMachine;
                this.popupCloseKey_MultiMachine = Keys.None;
                this.popupPickedMachineId_MultiMachine = null;

                if (closeMode == PopupCloseMode.Cancel && closeKey == Keys.Escape)
                {
                    RestoreMachinesOnCancel_MultiMachine();
                    return false;
                }

                if (closeMode == PopupCloseMode.Normal
                    && closeKey == Keys.Enter
                    && !this.isClosingByMouse_MultiMachine
                    && pickedMachineId.HasValue
                    && this.machineOriginIds_MultiMachine != null
                    && this.machineOriginIds_MultiMachine.SequenceEqual(this.currentMachineIds_MultiMachine))
                {
                    if (!this.currentMachineIds_MultiMachine.Contains(pickedMachineId.Value)
                        && GetMachineById_MultiMachine(pickedMachineId.Value) != null)
                    {
                        this.currentMachineIds_MultiMachine = new List<long> { pickedMachineId.Value };
                    }
                }

                //bo anh chup, khong Esc lan sau lai hoan tac nham
                this.machineOriginIds_MultiMachine = null;

                //dua EditValue ve may dau tien (DevExpress vua gan theo dong dang chon tren danh sach)
                //va cap nhat nut xoa (khong doi duoc luc popup con mo)
                DisplayCurrentMachines_MultiMachine();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        /// <summary>
        /// Tich lai dung cac may dang chon khi mo popup.
        /// Phai lam o su kien Popup vi luc do DevExpress moi set dong focus theo gia tri hien tai,
        /// tich truoc do (luc do du lieu combo) se bi xoa.
        /// </summary>
        private void cboMachine_Popup(object sender, EventArgs e)
        {
            try
            {
                GridLookUpEditBase cbo = sender as GridLookUpEditBase;
                if (cbo == null || cbo.Properties == null) return;

                GridView view = cbo.Properties.View as GridView;
                if (view == null) return;

                List<long> machineIds = new List<long>(this.currentMachineIds_MultiMachine);
                this.machineOriginIds_MultiMachine = new List<long>(machineIds);//anh chup de Esc con tra lai duoc
                this.popupCloseKey_MultiMachine = Keys.None;
                this.popupPickedMachineId_MultiMachine = null;

                //dua may dang tich len dau danh sach (truoc khi tich lai: sap xep lai lam doi so dong)
                RefreshCheckedOnTop_MultiMachine(view, machineIds);

                this.isRestoreCheckedMachine_MultiMachine = true;
                try
                {
                    view.BeginSelection();
                    view.ClearSelection();
                    for (int rowHandle = 0; rowHandle < view.RowCount; rowHandle++)
                    {
                        var machine = view.GetRow(rowHandle) as HIS_MACHINE;
                        if (machine == null || !machineIds.Contains(machine.ID)) continue;
                        view.SelectRow(rowHandle);
                    }
                    view.EndSelection();
                }
                finally
                {
                    this.isRestoreCheckedMachine_MultiMachine = false;
                }

                view.TopRowIndex = 0;

                //gan phim cho o tim, dua chu nguoi dung vua go vao o tim
                PrepareFindBoxOnPopup_MultiMachine();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Ghi trang thai tich NGAY khi nguoi dung tich, khong doi den luc dong popup:
        /// bam sang cho khac deu tra ve CloseMode = Cancel, doi den Closed thi ca phien tich bi vut di.
        /// Esc van hoan tac duoc nho anh chup machineOriginIds_MultiMachine.
        /// </summary>
        private void gridView3_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            try
            {
                if (this.isRestoreCheckedMachine_MultiMachine) return;

                GridView view = sender as GridView;
                var machines = GetCheckedMachines_MultiMachine(view);
                //null = khong doc duoc dong nao (DataSource khong phai HIS_MACHINE) => khong ket luan duoc gi,
                //tuyet doi khong hieu thanh "nguoi dung da bo tich het" roi xoa trang may dang co
                if (machines == null) return;

                List<long> newIds = machines.Select(o => o.ID).ToList();

                //may da luu nhung KHONG nam trong danh sach dang hien thi (bi loc theo phong/dich vu)
                //thi khong the tich lai duoc => phai giu nguyen, khong duoc coi la nguoi dung bo tich
                List<long> hiddenIds = new List<long>();
                foreach (long id in this.currentMachineIds_MultiMachine)
                {
                    if (newIds.Contains(id)) continue;
                    if (IsMachineInView_MultiMachine(view, id)) continue;//co tren danh sach ma khong tich => nguoi dung da bo
                    hiddenIds.Add(id);
                }

                //giu may an dung vi tri cu de khong dao thu tu nguoi dung da chon
                List<long> newCurrentIds = this.currentMachineIds_MultiMachine
                    .Where(o => hiddenIds.Contains(o))
                    .Concat(newIds.Where(o => !hiddenIds.Contains(o)))
                    .ToList();

                //DevExpress cung ban SelectionChanged khi loc lai danh sach luc go tim (danh sach may khong doi):
                //bo qua de khong ghi lai o nhap, xoa mat chu nguoi dung dang go
                //So theo TAP HOP, khong theo thu tu: dang tich >= 2 may ma chu go loc an may dau tien thi may an
                //bi day len dau => thu tu doi du khong ai tich/bo tich gi, so SequenceEqual se ghi lai o nhap
                //=> go chu "noi soi" van bi nhay ky tu. Cung tap may thi giu nguyen thu tu cu.
                if (newCurrentIds.Count == this.currentMachineIds_MultiMachine.Count
                    && !newCurrentIds.Except(this.currentMachineIds_MultiMachine).Any()) return;

                this.currentMachineIds_MultiMachine = newCurrentIds;
                DisplayCurrentMachines_MultiMachine();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Xu ly click tren danh sach may ngay o MouseDown va bao DevExpress la da xu ly (Handled):
        /// de DevExpress tu xu ly thi o MouseUp GridLookUpEdit dong popup khi click vao BAT KY dong nao,
        /// ke ca o tich.
        /// - Click o tich: tich/bo tich may do, GIU popup de chon tiep may khac.
        /// - Click cot ma/ten may: giu thao tac cu, chon dung may do (khi dang tich toi da 1 may) va dong popup.
        /// </summary>
        private void gridView3_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                if (e.Button != MouseButtons.Left) return;

                GridView view = sender as GridView;
                if (view == null) return;

                GridHitInfo hitInfo = view.CalcHitInfo(e.Location);
                if (hitInfo == null || !hitInfo.InRowCell || !view.IsDataRow(hitInfo.RowHandle)) return;
                if (hitInfo.Column == null) return;

                DevExpress.Utils.DXMouseEventArgs.GetMouseArgs(e).Handled = true;

                if (hitInfo.Column.Name == CHECKBOX_SELECTOR_COLUMN_NAME
                    || hitInfo.Column.FieldName == CHECKBOX_SELECTOR_COLUMN_NAME)
                {
                    if (view.IsRowSelected(hitInfo.RowHandle))
                        view.UnselectRow(hitInfo.RowHandle);
                    else
                        view.SelectRow(hitInfo.RowHandle);
                    return;//dang tich nhieu may, giu popup
                }

                //dang tich tu 2 may tro len thi chi dong popup, khong duoc pha lua chon cua nguoi dung
                int[] selected = view.GetSelectedRows();
                if (selected == null || selected.Length <= 1)
                {
                    view.BeginSelection();
                    view.ClearSelection();
                    view.SelectRow(hitInfo.RowHandle);
                    view.EndSelection();
                }

                if (this.cboMachine != null)
                {
                    this.isClosingByMouse_MultiMachine = true;
                    try
                    {
                        this.cboMachine.ClosePopup();
                    }
                    finally
                    {
                        this.isClosingByMouse_MultiMachine = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Dang co it nhat 1 may duoc tich hay khong.
        /// Dung thay cho cboMachine.EditValue != null: EditValue chi mang may dau tien.
        /// </summary>
        private bool HasCheckedMachine_MultiMachine()
        {
            return this.currentMachineIds_MultiMachine != null && this.currentMachineIds_MultiMachine.Count > 0;
        }

        /// <summary>
        /// May co nam trong danh sach dang hien thi tren popup khong.
        /// May da luu nhung bi loc khoi danh sach (theo phong/dich vu) thi khong tich lai duoc,
        /// nen khong duoc coi la nguoi dung da bo tich.
        /// </summary>
        private bool IsMachineInView_MultiMachine(GridView view, long machineId)
        {
            try
            {
                if (view == null) return false;

                for (int rowHandle = 0; rowHandle < view.RowCount; rowHandle++)
                {
                    var machine = view.GetRow(rowHandle) as HIS_MACHINE;
                    if (machine != null && machine.ID == machineId) return true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return false;
        }

        /// <summary>
        /// Bam Esc: tra danh sach may ve dung trang thai truoc khi mo popup.
        /// </summary>
        private void RestoreMachinesOnCancel_MultiMachine()
        {
            try
            {
                if (this.machineOriginIds_MultiMachine == null) return;

                this.currentMachineIds_MultiMachine = new List<long>(this.machineOriginIds_MultiMachine);
                this.machineOriginIds_MultiMachine = null;
                DisplayCurrentMachines_MultiMachine();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Xoa het may dang chon (doi sang dich vu chua co du lieu, hoac bam nut xoa).
        /// </summary>
        private void ClearMachines_MultiMachine()
        {
            try
            {
                this.currentMachineIds_MultiMachine = new List<long>();
                if (this.txtMachineCode != null)
                {
                    this.txtMachineCode.Text = "";
                }
                DisplayCurrentMachines_MultiMachine();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Tich lai cac may da luu khi mo lai man hinh xu ly.
        /// Goi sau khi combo may da nap xong du lieu.
        /// </summary>
        private void RestoreSavedMachines_MultiMachine()
        {
            try
            {
                this.currentMachineIds_MultiMachine = GetSavedMachineIds_MultiMachine();
                DisplayCurrentMachines_MultiMachine();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
