using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using HIS.Desktop.LocalStorage.BackendData;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.SurgServiceReqExecute2
{
    /// <summary>
    /// Chon NHIEU may cho 1 dich vu phau thuat thu thuat (ban 2).
    /// MACHINE_ID/MACHINE_CODE giu nguyen y nghia cu = may DAU TIEN (cac noi khac van doc 1 may),
    /// MACHINE_IDS/MACHINE_CODES = ca danh sach may da tich, ngan cach bang dau CHAM PHAY.
    /// Port tu man Xu ly dich vu can lam sang (HIS.Desktop.Plugins.ServiceExecute).
    /// </summary>
    public partial class UCSurgServiceReqExecute2
    {
        /// <summary>
        /// Ten cot checkbox chon dong do DevExpress TU SINH khi MultiSelectMode = CheckBoxRowSelect.
        /// Cot nay khong nam trong view.Columns nen chi doi chieu duoc bang ten.
        /// </summary>
        private const string CHECKBOX_SELECTOR_COLUMN_NAME_MM = "DX$CheckboxSelectorColumn";

        /// <summary>
        /// Ky tu ngan cach danh sach may. May tram ghi bang dau cham phay,
        /// van chap nhan dau phay de doc duoc du lieu luu truoc day.
        /// </summary>
        private static readonly char[] MACHINE_SEPARATORS_MM = new char[] { ';', ',' };

        /// <summary>
        /// Cac may cua dich vu dang xu ly, theo dung thu tu nguoi dung da chon.
        /// </summary>
        private List<long> currentMachineIds_MM = new List<long>();

        /// <summary>
        /// Dang tich lai theo du lieu da luu, khong phai nguoi dung thao tac.
        /// </summary>
        private bool isRestoreCheckedMachine_MM;

        /// <summary>
        /// Anh chup danh sach may luc mo popup, de Esc con hoan tac duoc.
        /// null = khong co phien tich nao dang mo.
        /// </summary>
        private List<long> machineOriginIds_MM;

        /// <summary>
        /// Ten CA danh sach may dang chon (ngan cach "; "), de CboMachine_v45072_CustomDisplayText_MultiMachine
        /// hien len o nhap. Tinh san trong DisplayCurrentMachines_MM, khong tra cuu lai moi lan editor ve.
        /// </summary>
        private string currentMachineNames_MM = "";

        /// <summary>
        /// Phim cuoi cung nguoi dung bam khi popup dang mo (Enter/Esc), de biet popup dong vi dau:
        /// CloseMode = Cancel ca khi bam Esc lan khi bam nut mui ten dong popup.
        /// </summary>
        private Keys popupCloseKey_MM = Keys.None;

        /// <summary>
        /// May dang chon tren danh sach luc bam Enter (xem GetPopupPickedMachineId_MM).
        /// </summary>
        private long? popupPickedMachineId_MM;

        /// <summary>
        /// Dang dong popup do click chuot vao cot ma/ten may (MouseDown), khong phai do ban phim.
        /// </summary>
        private bool isClosingByMouse_MM;

        /// <summary>
        /// Dang co it nhat 1 may duoc tich hay khong.
        /// Dung thay cho cboMachine.EditValue != null: EditValue chi mang may dau tien.
        /// </summary>
        private bool HasCheckedMachine_MM()
        {
            return this.currentMachineIds_MM != null && this.currentMachineIds_MM.Count > 0;
        }

        /// <summary>
        /// May co nam trong danh sach dang hien thi tren popup khong.
        /// May da luu nhung bi loc khoi danh sach (theo phong/dich vu) thi khong tich lai duoc,
        /// nen khong duoc coi la nguoi dung da bo tich.
        /// </summary>
        private bool IsMachineInView_MM(GridView view, long machineId)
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
        /// Xu ly khi popup chon may dong:
        /// - Bam Esc: tra danh sach may ve dung trang thai truoc khi mo popup.
        /// - Dong cach khac (bam nut mui ten, click ra ngoai, Enter...): GIU cac may da tich.
        ///   Bam nut mui ten cung ra CloseMode = Cancel nen phai dua vao phim Esc, khong dua vao CloseMode.
        /// - Go tim roi Enter ma chua tich gi: chon dung may dang chon tren danh sach
        ///   (lay o luc bam Enter, khong lay EditValue).
        /// </summary>
        private void CboMachine_v45072_Closed_MultiMachine(object sender, DevExpress.XtraEditors.Controls.ClosedEventArgs e)
        {
            try
            {
                Keys closeKey = this.popupCloseKey_MM;
                long? pickedMachineId = this.popupPickedMachineId_MM;
                this.popupCloseKey_MM = Keys.None;
                this.popupPickedMachineId_MM = null;

                if (e.CloseMode == DevExpress.XtraEditors.PopupCloseMode.Cancel && closeKey == Keys.Escape)
                {
                    if (this.machineOriginIds_MM == null) return;

                    this.currentMachineIds_MM = new List<long>(this.machineOriginIds_MM);
                    this.machineOriginIds_MM = null;
                    DisplayCurrentMachines_MM();
                    return;
                }

                if (e.CloseMode == DevExpress.XtraEditors.PopupCloseMode.Normal
                    && closeKey == Keys.Enter
                    && !this.isClosingByMouse_MM
                    && pickedMachineId.HasValue
                    && this.machineOriginIds_MM != null
                    && this.machineOriginIds_MM.SequenceEqual(this.currentMachineIds_MM))
                {
                    if (!this.currentMachineIds_MM.Contains(pickedMachineId.Value)
                        && GetMachineById_MM(pickedMachineId.Value) != null)
                    {
                        this.currentMachineIds_MM = new List<long> { pickedMachineId.Value };
                    }
                }

                //dong popup binh thuong => bo anh chup, khong Esc lan sau lai hoan tac nham
                this.machineOriginIds_MM = null;

                //dua EditValue ve may dau tien (DevExpress vua gan theo dong dang chon tren danh sach)
                DisplayCurrentMachines_MM();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Tach chuoi ID may (vd "12;15") thanh danh sach, bo trung va bo gia tri khong hop le.
        /// </summary>
        private List<long> ParseMachineIds_MM(string machineIds)
        {
            List<long> result = new List<long>();
            try
            {
                if (string.IsNullOrWhiteSpace(machineIds)) return result;

                string[] tokens = machineIds.Split(MACHINE_SEPARATORS_MM, StringSplitOptions.RemoveEmptyEntries);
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
        /// Cac may da luu cua 1 ban ghi ext: uu tien MACHINE_IDS (nhieu may),
        /// chua co thi lay MACHINE_ID (du lieu cu, truoc khi bo sung tinh nang).
        /// </summary>
        private List<long> GetSavedMachineIds_MM(HIS_SERE_SERV_EXT ext)
        {
            List<long> result = new List<long>();
            try
            {
                if (ext == null) return result;

                result = ParseMachineIds_MM(ext.MACHINE_IDS);
                if (result.Count == 0 && ext.MACHINE_ID.HasValue && ext.MACHINE_ID.Value > 0)
                {
                    result.Add(ext.MACHINE_ID.Value);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        private HIS_MACHINE GetMachineById_MM(long machineId)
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
        /// Tra null khi co dong duoc chon ma khong doc duoc dong nao: tra list rong
        /// se bi hieu nham thanh "nguoi dung da bo tich het".
        /// </summary>
        private List<HIS_MACHINE> GetCheckedMachines_MM(GridView view)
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
        private void ApplyMachinesToExt_MM(HIS_SERE_SERV_EXT ext)
        {
            try
            {
                if (ext == null) return;

                List<long> validIds = new List<long>();
                List<string> codes = new List<string>();
                foreach (long machineId in this.currentMachineIds_MM)
                {
                    var machine = GetMachineById_MM(machineId);
                    if (machine == null) continue;//bo may khong resolve duoc de 2 chuoi luon cung so phan tu
                    validIds.Add(machine.ID);
                    codes.Add(machine.MACHINE_CODE ?? "");
                }

                ext.MACHINE_ID = validIds.Count > 0 ? (long?)validIds[0] : null;
                ext.MACHINE_CODE = codes.Count > 0 ? codes[0] : null;
                ext.MACHINE_IDS = validIds.Count > 0 ? String.Join(";", validIds) : null;
                ext.MACHINE_CODES = codes.Count > 0 ? String.Join(";", codes) : null;

                Inventec.Common.Logging.LogSystem.Debug("ApplyMachinesToExt_MM: MACHINE_IDS=" + (ext.MACHINE_IDS ?? "")
                    + ", MACHINE_CODES=" + (ext.MACHINE_CODES ?? ""));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Hien thi cac may dang chon len o nhap.
        /// EditValue = may DAU TIEN (de editor co gia tri ma ve text); ten CA danh sach may
        /// do CboMachine_v45072_CustomDisplayText_MultiMachine tra ve.
        /// KHONG doi Properties (NullText...) o day: ham nay chay ca khi popup dang mo (vua tich may),
        /// ma doi Properties luc do thi DevExpress dong popup ngay => tich 1 may la popup tat.
        /// </summary>
        private void DisplayCurrentMachines_MM()
        {
            try
            {
                if (cboMachine_v45072 == null) return;

                List<string> names = new List<string>();
                long? firstMachineId = null;
                foreach (long machineId in this.currentMachineIds_MM)
                {
                    var machine = GetMachineById_MM(machineId);
                    if (machine == null) continue;
                    if (!firstMachineId.HasValue) firstMachineId = machine.ID;
                    names.Add(machine.MACHINE_NAME ?? "");
                }
                this.currentMachineNames_MM = String.Join("; ", names);

                //Gan null roi moi gan may dau tien: neu may dau tien khong doi ma gan thang thi khong sinh
                //EditValueChanged, editor khong tinh lai text => o nhap khong hien ten may vua tich them.
                cboMachine_v45072.EditValue = null;
                if (firstMachineId.HasValue) cboMachine_v45072.EditValue = firstMachineId.Value;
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
        private void CboMachine_v45072_CustomDisplayText_MultiMachine(object sender, DevExpress.XtraEditors.Controls.CustomDisplayTextEventArgs e)
        {
            try
            {
                if (this.currentMachineIds_MM == null || this.currentMachineIds_MM.Count == 0) return;
                if (String.IsNullOrEmpty(this.currentMachineNames_MM)) return;

                e.DisplayText = this.currentMachineNames_MM;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Ghi lai phim Enter/Esc bam khi popup dang mo. Su kien nay chay TRUOC khi popup dong.
        /// </summary>
        private void CboMachine_v45072_KeyDown_MultiMachine(object sender, KeyEventArgs e)
        {
            try
            {
                if (cboMachine_v45072 == null || !cboMachine_v45072.IsPopupOpen) return;
                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Escape)
                {
                    this.popupCloseKey_MM = e.KeyCode;
                    this.popupPickedMachineId_MM = e.KeyCode == Keys.Enter ? GetPopupPickedMachineId_MM() : null;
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
        private long? GetPopupPickedMachineId_MM()
        {
            try
            {
                GridView view = cboMachine_v45072 != null ? cboMachine_v45072.Properties.View as GridView : null;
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
        /// Tich lai dung cac may dang chon khi mo popup.
        /// Phai lam o su kien Popup vi luc do DevExpress moi set dong focus theo gia tri hien tai.
        /// </summary>
        private void CboMachine_v45072_Popup_MultiMachine(object sender, EventArgs e)
        {
            try
            {
                GridLookUpEdit cbo = sender as GridLookUpEdit;
                if (cbo == null || cbo.Properties == null) return;

                GridView view = cbo.Properties.View as GridView;
                if (view == null) return;

                List<long> machineIds = new List<long>(this.currentMachineIds_MM);
                this.machineOriginIds_MM = new List<long>(machineIds);//anh chup de Esc con tra lai duoc
                this.popupCloseKey_MM = Keys.None;
                this.popupPickedMachineId_MM = null;

                this.isRestoreCheckedMachine_MM = true;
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
                    this.isRestoreCheckedMachine_MM = false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Ghi trang thai tich NGAY khi nguoi dung tich, khong doi den luc dong popup:
        /// bam sang cho khac deu tra ve CloseMode = Cancel, doi den Closed thi ca phien tich bi vut di.
        /// </summary>
        private void MachineView_v45072_SelectionChanged_MultiMachine(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            try
            {
                if (this.isRestoreCheckedMachine_MM) return;

                GridView view = sender as GridView;
                var machines = GetCheckedMachines_MM(view);
                //null = khong doc duoc dong nao => khong ket luan duoc gi,
                //tuyet doi khong hieu thanh "nguoi dung da bo tich het" roi xoa trang may dang co
                if (machines == null) return;

                List<long> newIds = machines.Select(o => o.ID).ToList();

                //may da luu nhung KHONG nam trong danh sach dang hien thi (bi loc theo phong/dich vu)
                //thi khong the tich lai duoc => phai giu nguyen, khong duoc coi la nguoi dung bo tich
                List<long> hiddenIds = new List<long>();
                foreach (long id in this.currentMachineIds_MM)
                {
                    if (newIds.Contains(id)) continue;
                    if (IsMachineInView_MM(view, id)) continue;//co tren danh sach ma khong tich => nguoi dung da bo
                    hiddenIds.Add(id);
                }

                //giu may an dung vi tri cu de khong dao thu tu nguoi dung da chon
                List<long> newCurrentIds = this.currentMachineIds_MM
                    .Where(o => hiddenIds.Contains(o))
                    .Concat(newIds.Where(o => !hiddenIds.Contains(o)))
                    .ToList();

                //DevExpress cung ban SelectionChanged khi loc lai danh sach luc go tim (danh sach may khong doi):
                //bo qua de khong ghi lai o nhap, xoa mat chu nguoi dung dang go
                if (newCurrentIds.SequenceEqual(this.currentMachineIds_MM)) return;

                this.currentMachineIds_MM = newCurrentIds;
                DisplayCurrentMachines_MM();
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
        private void MachineView_v45072_MouseDown_MultiMachine(object sender, MouseEventArgs e)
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

                if (hitInfo.Column.Name == CHECKBOX_SELECTOR_COLUMN_NAME_MM
                    || hitInfo.Column.FieldName == CHECKBOX_SELECTOR_COLUMN_NAME_MM)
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

                if (cboMachine_v45072 != null)
                {
                    this.isClosingByMouse_MM = true;
                    try
                    {
                        cboMachine_v45072.ClosePopup();
                    }
                    finally
                    {
                        this.isClosingByMouse_MM = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Tich lai cac may da luu khi mo lai man hinh xu ly.
        /// </summary>
        private void RestoreSavedMachines_MM(HIS_SERE_SERV_EXT ext)
        {
            try
            {
                this.currentMachineIds_MM = GetSavedMachineIds_MM(ext);
                DisplayCurrentMachines_MM();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Xoa het may dang chon (nut xoa tren o chon may).
        /// </summary>
        private void ClearMachines_MM()
        {
            try
            {
                this.currentMachineIds_MM = new List<long>();
                DisplayCurrentMachines_MM();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
