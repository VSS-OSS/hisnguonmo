using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.SurgServiceReqExecute
{
    /// <summary>
    /// O TIM KIEM o dau danh sach chon May thuc hien (cboMachine la SearchLookUpEdit).
    /// - O nhap chinh chi hien ten cac may da chon, khong go truc tiep (truoc day go thang vao o nhap
    ///   bi ghi de ten may => go tieng Viet bi nhay ky tu). Go chu bat ky => mo danh sach va dua chu vao o tim.
    /// - Tim theo ma hoac ten may, co dau hoac KHONG dau, nhieu tu thi phai khop DU cac tu (vd "noi soi tai").
    /// - Loc an may dang tich thi DevExpress tu bo tich dong do: tich lai ngay khi danh sach loc thay doi,
    ///   khong thi lan tich sau se hieu nham la nguoi dung da bo may do.
    /// - Phim trong o tim / trong luoi khong di qua cboMachine.KeyDown nen ghi nhan Enter/Esc tai day
    ///   (ProcessPopupClosed_MultiMachine dua vao phim de phan biet Esc voi bam nut mui ten).
    /// - May dang tich xep len dau danh sach moi lan mo (giu nguyen thu tu khi dang tich de dong khong nhay).
    /// - Popup gon: bo nut Find/Clear tieng Anh (Clear cua SearchLookUpEdit la xoa gia tri, lam lech danh sach may),
    ///   bo chan popup va le; o tim co nhan "Tim kiem:" + chu an goi y.
    /// Kiem chung hanh vi DevExpress 15.2 (o tim, bo tich khi loc, Enter, ky tu dau) bang app thu rieng 11/12/2026.
    /// </summary>
    public partial class SurgServiceReqExecuteControl
    {
        /// <summary>
        /// Ten o tim DevExpress tu tao trong popup cua SearchLookUpEdit.
        /// </summary>
        private const string MACHINE_FIND_BOX_NAME = "teFind";

        /// <summary>
        /// Chu go luc danh sach chua mo, cho popup mo xong moi dua vao o tim
        /// (DevExpress 15.2 lam mat ky tu dau tien neu de no tu xu ly).
        /// </summary>
        private string pendingFindText_MultiMachine;

        /// <summary>
        /// O tim da gan su kien phim, tranh gan lap moi lan mo popup.
        /// </summary>
        private TextEdit hookedFindBox_MultiMachine;

        /// <summary>
        /// Ma + ten may da bo dau, chu thuong: tinh 1 lan khi nap danh sach, khong tinh lai moi lan loc.
        /// </summary>
        private Dictionary<long, string> machineSearchTexts_MultiMachine = new Dictionary<long, string>();

        private bool isMachineSearchEventsAttached_MultiMachine;

        /// <summary>
        /// Cot an dung de sap may dang tich len dau (khong hien, khong co trong du lieu).
        /// </summary>
        private const string MACHINE_SORT_COLUMN_NAME = "SORT_CHECKED_ON_TOP_MM";

        /// <summary>
        /// Chu an trong o tim.
        /// </summary>
        private const string MACHINE_FIND_PROMPT = "Nhập mã hoặc tên máy (có dấu hoặc không dấu)...";

        /// <summary>
        /// Cac may dang tich LUC MO danh sach, theo thu tu da chon: dung de sap len dau.
        /// Chup 1 lan khi mo, khong cap nhat khi dang tich de cac dong khong nhay vi tri duoi tay nguoi dung.
        /// </summary>
        private List<long> checkedOnTopIds_MultiMachine = new List<long>();

        /// <summary>
        /// Dat chu an cho o nhap Windows ben trong TextEdit (EM_SETCUEBANNER, wParam = 1: hien ca khi dang focus).
        /// NullValuePrompt cua DevExpress khong hien duoc o day: o tim luon co focus, o nhap that cua Windows de len.
        /// </summary>
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private const int EM_SETCUEBANNER = 0x1501;

        /// <summary>
        /// Nap danh sach may vao cboMachine va bat o tim.
        /// Thay cho ControlEditorLoader.Load: ham do chi nhan LookUpEdit/GridLookUpEdit, voi SearchLookUpEdit se khong lam gi.
        /// </summary>
        private void InitMachineCombo_MultiMachine(List<HIS_MACHINE> datas)
        {
            try
            {
                if (this.cboMachine == null) return;
                GridView view = this.cboMachine.Properties.View as GridView;
                if (view == null) return;

                this.machineSearchTexts_MultiMachine = new Dictionary<long, string>();
                if (datas != null)
                {
                    foreach (var machine in datas)
                    {
                        if (machine == null || this.machineSearchTexts_MultiMachine.ContainsKey(machine.ID)) continue;
                        this.machineSearchTexts_MultiMachine[machine.ID] = NormalizeSearchText_MultiMachine((machine.MACHINE_CODE ?? "") + " " + (machine.MACHINE_NAME ?? ""));
                    }
                }

                this.cboMachine.Properties.DataSource = datas;
                this.cboMachine.Properties.DisplayMember = "MACHINE_NAME";
                this.cboMachine.Properties.ValueMember = "ID";
                this.cboMachine.ForceInitialize();

                view.Columns.Clear();
                AddMachineColumn_MultiMachine(view, "MACHINE_CODE", 120, 1);
                AddMachineColumn_MultiMachine(view, "MACHINE_NAME", 280, 2);

                GridColumn sortColumn = view.Columns.AddField(MACHINE_SORT_COLUMN_NAME);
                sortColumn.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
                sortColumn.Visible = false;
                sortColumn.OptionsColumn.ShowInCustomizationForm = false;
                sortColumn.SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;

                view.OptionsView.ColumnAutoWidth = true;
                view.OptionsView.ShowIndicator = false;
                view.OptionsView.ShowGroupPanel = false;
                view.OptionsView.ShowColumnHeaders = false;
                view.OptionsView.ShowAutoFilterRow = false;

                view.OptionsFind.FindMode = DevExpress.XtraEditors.FindMode.Always;
                view.OptionsFind.FindDelay = 200;

                //bo nut Clear/Add New (tieng Anh; Clear la xoa gia tri chu khong phai xoa chu tim) va chan popup
                this.cboMachine.Properties.ShowClearButton = false;
                this.cboMachine.Properties.ShowAddNewButton = false;
                this.cboMachine.Properties.ShowFooter = false;
                this.cboMachine.Properties.PopupFormSize = new System.Drawing.Size(Math.Max(this.cboMachine.Width, 460), 380);

                if (!this.isMachineSearchEventsAttached_MultiMachine)
                {
                    view.CustomRowFilter += MachineView_CustomRowFilter_MultiMachine;
                    view.CustomUnboundColumnData += MachineView_CustomUnboundColumnData_MultiMachine;
                    view.ColumnFilterChanged += MachineView_FilterChanged_MultiMachine;
                    view.RowCountChanged += MachineView_FilterChanged_MultiMachine;
                    view.KeyDown += MachineView_KeyDown_MultiMachine;
                    this.cboMachine.KeyPress += cboMachine_KeyPress_MultiMachine;
                    this.isMachineSearchEventsAttached_MultiMachine = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void AddMachineColumn_MultiMachine(GridView view, string fieldName, int width, int visibleIndex)
        {
            GridColumn column = view.Columns.AddField(fieldName);
            column.Caption = "";
            column.Visible = true;
            column.VisibleIndex = visibleIndex;
            column.Width = width;
        }

        /// <summary>
        /// Bo dau + chu thuong de so khop khong phan biet dau. Chuan hoa ve dang dung san (FormC) truoc,
        /// vi UnSignVNese chi doi duoc ky tu dung san, chu go bang bang ma to hop se khong bo dau duoc.
        /// </summary>
        private string NormalizeSearchText_MultiMachine(string text)
        {
            if (String.IsNullOrEmpty(text)) return "";
            string result = text;
            try
            {
                result = text.Normalize(System.Text.NormalizationForm.FormC);
            }
            catch (Exception)
            {
                result = text;
            }
            return (Inventec.Common.String.Convert.UnSignVNese(result) ?? result).ToLower();
        }

        /// <summary>
        /// Tu loc thay cho o tim mac dinh cua DevExpress 15.2: ban do phan biet dau ("noi" khong ra "noi" co dau)
        /// va nhieu tu thi chi can khop 1 tu ("soi tai" ra ca may noi soi da day).
        /// Khi o tim trong thi de DevExpress xu ly nhu binh thuong.
        /// </summary>
        private void MachineView_CustomRowFilter_MultiMachine(object sender, RowFilterEventArgs e)
        {
            try
            {
                GridView view = sender as GridView;
                if (view == null) return;

                string findText = view.FindFilterText;
                if (String.IsNullOrWhiteSpace(findText)) return;

                IList source = this.cboMachine != null ? this.cboMachine.Properties.DataSource as IList : null;
                if (source == null || e.ListSourceRow < 0 || e.ListSourceRow >= source.Count) return;

                HIS_MACHINE machine = source[e.ListSourceRow] as HIS_MACHINE;
                if (machine == null) return;

                string searchText;
                if (!this.machineSearchTexts_MultiMachine.TryGetValue(machine.ID, out searchText))
                {
                    searchText = NormalizeSearchText_MultiMachine((machine.MACHINE_CODE ?? "") + " " + (machine.MACHINE_NAME ?? ""));
                }

                string[] words = NormalizeSearchText_MultiMachine(findText).Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                e.Visible = words.All(word => searchText.Contains(word));
                e.Handled = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Danh sach vua loc lai: tich lai dung cac may dang chon tren nhung dong dang hien.
        /// Loc an may dang tich thi DevExpress bo tich dong do (va khong tu tich lai khi dong hien ra),
        /// neu khong tich lai thi lan tich tiep theo gridView3_SelectionChanged se coi nhu nguoi dung da bo may do.
        /// </summary>
        private void MachineView_FilterChanged_MultiMachine(object sender, EventArgs e)
        {
            try
            {
                if (this.isRestoreCheckedMachine_MultiMachine) return;

                GridView view = sender as GridView;
                if (view == null) return;

                this.isRestoreCheckedMachine_MultiMachine = true;
                try
                {
                    view.BeginSelection();
                    for (int rowHandle = 0; rowHandle < view.RowCount; rowHandle++)
                    {
                        var machine = view.GetRow(rowHandle) as HIS_MACHINE;
                        if (machine == null) continue;

                        bool isChecked = this.currentMachineIds_MultiMachine.Contains(machine.ID);
                        if (isChecked && !view.IsRowSelected(rowHandle)) view.SelectRow(rowHandle);
                        else if (!isChecked && view.IsRowSelected(rowHandle)) view.UnselectRow(rowHandle);
                    }
                    view.EndSelection();
                }
                finally
                {
                    this.isRestoreCheckedMachine_MultiMachine = false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Gia tri cot an de sap xep: may dang tich = vi tri trong danh sach da chon (len dau, dung thu tu chon),
        /// may khac = sau het, giu thu tu goc cua danh sach.
        /// </summary>
        private void MachineView_CustomUnboundColumnData_MultiMachine(object sender, CustomColumnDataEventArgs e)
        {
            try
            {
                if (e.Column == null || e.Column.FieldName != MACHINE_SORT_COLUMN_NAME || !e.IsGetData) return;

                HIS_MACHINE machine = e.Row as HIS_MACHINE;
                int index = machine != null ? this.checkedOnTopIds_MultiMachine.IndexOf(machine.ID) : -1;
                e.Value = index >= 0 ? index : 1000000 + e.ListSourceRowIndex;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Goi khi mo danh sach: chup cac may dang tich roi sap lai de chung len dau.
        /// </summary>
        private void RefreshCheckedOnTop_MultiMachine(GridView view, List<long> checkedIds)
        {
            try
            {
                if (view == null) return;
                this.checkedOnTopIds_MultiMachine = checkedIds != null ? new List<long>(checkedIds) : new List<long>();
                view.RefreshData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Lam gon popup cua SearchLookUpEdit (DevExpress tu dung bang LayoutControl, ten cac muc co dinh):
        /// an nut Find + vach ngan + nhom nut duoi, bo le, o tim co nhan "Tim kiem:" va gian het chieu ngang
        /// (o tim mac dinh bi gioi han rong 300). Goi moi lan mo, lam lai cung khong sao.
        /// </summary>
        private void TunePopupLayout_MultiMachine(TextEdit findBox)
        {
            try
            {
                if (findBox == null) return;

                Control root = findBox;
                while (root.Parent != null && !(root is DevExpress.XtraLayout.LayoutControl)) root = root.Parent;
                DevExpress.XtraLayout.LayoutControl layout = root as DevExpress.XtraLayout.LayoutControl;
                if (layout == null) return;

                var zero = new DevExpress.XtraLayout.Utils.Padding(0);
                layout.BeginUpdate();
                try
                {
                    foreach (DevExpress.XtraLayout.BaseLayoutItem item in layout.Items)
                    {
                        item.Padding = zero;
                        item.Spacing = zero;

                        DevExpress.XtraLayout.LayoutControlGroup group = item as DevExpress.XtraLayout.LayoutControlGroup;
                        if (group != null) group.GroupBordersVisible = false;

                        //nut Find, vach ngan duoi o tim, nhom nut Clear/Add New o duoi
                        if (item.Name == "lciButtonFind" || item.Name == "layoutControlItem1" || item.Name == "lcgAction")
                        {
                            item.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        }

                        DevExpress.XtraLayout.LayoutControlItem controlItem = item as DevExpress.XtraLayout.LayoutControlItem;
                        if (controlItem != null && controlItem.Control == findBox)
                        {
                            controlItem.Text = "Tìm kiếm:";
                            controlItem.TextVisible = true;
                            controlItem.TextLocation = DevExpress.Utils.Locations.Left;
                            controlItem.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
                            controlItem.TextToControlDistance = 4;
                            controlItem.Padding = new DevExpress.XtraLayout.Utils.Padding(4, 0, 1, 1);
                            controlItem.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
                            controlItem.MinSize = new System.Drawing.Size(100, 24);
                            controlItem.MaxSize = new System.Drawing.Size(0, 24);
                        }
                    }
                    layout.Root.Padding = zero;
                    layout.Root.Spacing = zero;
                }
                finally
                {
                    layout.EndUpdate();
                }

                findBox.MaximumSize = System.Drawing.Size.Empty;//mac dinh 300, khong cho o tim gian ra
                findBox.Properties.NullValuePrompt = MACHINE_FIND_PROMPT;
                findBox.Properties.NullValuePromptShowForEmptyValue = true;
                findBox.Properties.ShowNullValuePromptWhenFocused = true;
                this.BeginInvoke(new Action(() => SetFindBoxCueBanner_MultiMachine(findBox)));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void SetFindBoxCueBanner_MultiMachine(TextEdit findBox)
        {
            try
            {
                if (findBox == null || findBox.IsDisposed) return;
                foreach (Control child in findBox.Controls)
                {
                    //o nhap that ben trong TextEdit la TextBoxMaskBox (ke thua TextBox)
                    bool isInnerTextBox = child is TextBoxBase || child.GetType().Name.Contains("MaskBox");
                    if (isInnerTextBox && child.IsHandleCreated)
                    {
                        SendMessage(child.Handle, EM_SETCUEBANNER, (IntPtr)1, MACHINE_FIND_PROMPT);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Xoa het chu trong o tim ma danh sach van con loc (DevExpress 15.2 khong loc lai khi o tim rong,
        /// ket qua cua CustomRowFilter lan truoc dong lai cho toi khi dong popup) => ep loc lai ca danh sach.
        /// </summary>
        private void FindBox_EditValueChanged_MultiMachine(object sender, EventArgs e)
        {
            try
            {
                TextEdit findBox = sender as TextEdit;
                if (findBox == null || !String.IsNullOrEmpty(findBox.Text)) return;

                this.BeginInvoke(new Action(() =>
                {
                    try
                    {
                        if (this.cboMachine == null || !this.cboMachine.IsPopupOpen || !String.IsNullOrEmpty(findBox.Text)) return;
                        GridView view = this.cboMachine.Properties.View as GridView;
                        if (view == null) return;
                        view.ApplyFindFilter("");
                        view.RefreshData();
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Warn(ex);
                    }
                }));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Tim o tim trong popup (DevExpress tu tao, ten "teFind").
        /// </summary>
        private TextEdit GetMachineFindBox_MultiMachine()
        {
            try
            {
                GridView view = this.cboMachine != null ? this.cboMachine.Properties.View as GridView : null;
                if (view == null || view.GridControl == null) return null;

                Control root = view.GridControl;
                while (root.Parent != null) root = root.Parent;

                return FindTextEditByName_MultiMachine(root, MACHINE_FIND_BOX_NAME);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return null;
        }

        private TextEdit FindTextEditByName_MultiMachine(Control parent, string name)
        {
            foreach (Control child in parent.Controls)
            {
                TextEdit textEdit = child as TextEdit;
                if (textEdit != null && textEdit.Name == name) return textEdit;

                TextEdit found = FindTextEditByName_MultiMachine(child, name);
                if (found != null) return found;
            }
            return null;
        }

        /// <summary>
        /// Goi cuoi cboMachine_Popup: gan phim cho o tim va dua chu dang cho vao o tim.
        /// </summary>
        private void PrepareFindBoxOnPopup_MultiMachine()
        {
            try
            {
                TextEdit findBox = GetMachineFindBox_MultiMachine();
                if (findBox == null) return;

                if (findBox != this.hookedFindBox_MultiMachine)
                {
                    findBox.KeyDown += FindBox_KeyDown_MultiMachine;
                    findBox.EditValueChanged += FindBox_EditValueChanged_MultiMachine;
                    this.hookedFindBox_MultiMachine = findBox;
                }

                TunePopupLayout_MultiMachine(findBox);

                if (!String.IsNullOrEmpty(this.pendingFindText_MultiMachine))
                {
                    string text = this.pendingFindText_MultiMachine;
                    this.pendingFindText_MultiMachine = null;
                    //popup chua ve xong, de no on dinh roi moi dua chu vao
                    this.BeginInvoke(new Action(() => AppendFindText_MultiMachine(findBox, text)));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void AppendFindText_MultiMachine(TextEdit findBox, string text)
        {
            try
            {
                if (findBox == null || findBox.IsDisposed || this.cboMachine == null || !this.cboMachine.IsPopupOpen) return;

                findBox.Focus();
                findBox.Text = (findBox.Text ?? "") + text;
                findBox.SelectionStart = findBox.Text.Length;
                findBox.SelectionLength = 0;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Go chu vao o May thuc hien: mo danh sach va dua chu vao o tim (o nhap chinh khong cho go).
        /// </summary>
        private void cboMachine_KeyPress_MultiMachine(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (char.IsControl(e.KeyChar)) return;
                if (this.cboMachine == null || this.cboMachine.ReadOnly || !this.cboMachine.Enabled) return;

                e.Handled = true;

                TextEdit findBox = this.cboMachine.IsPopupOpen ? GetMachineFindBox_MultiMachine() : null;
                if (findBox != null)
                {
                    AppendFindText_MultiMachine(findBox, e.KeyChar.ToString());
                }
                else
                {
                    this.pendingFindText_MultiMachine = (this.pendingFindText_MultiMachine ?? "") + e.KeyChar;
                    if (!this.cboMachine.IsPopupOpen) this.cboMachine.ShowPopup();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Phim trong o tim:
        /// - Esc: ghi nhan de luc dong biet la Esc (hoan tac), DevExpress tu dong popup.
        /// - Enter: DevExpress 15.2 khong lam gi => tu xu ly:
        ///   + da tich/bo tich trong lan mo nay: dong popup, giu cac may da tich;
        ///   + loc con dung 1 may: chon may do (giong go ma may roi Enter);
        ///   + con nhieu may: chuyen xuong dong dau danh sach de chon bang mui ten / Space.
        /// </summary>
        private void FindBox_KeyDown_MultiMachine(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.popupCloseKey_MultiMachine = Keys.Escape;
                    return;
                }
                if (e.KeyCode != Keys.Enter) return;

                e.Handled = true;
                GridView view = this.cboMachine != null ? this.cboMachine.Properties.View as GridView : null;
                if (view == null) return;

                bool isCheckChanged = this.machineOriginIds_MultiMachine != null
                    && !IsSameMachineSet_MultiMachine(this.machineOriginIds_MultiMachine, this.currentMachineIds_MultiMachine);
                if (isCheckChanged)
                {
                    this.popupCloseKey_MultiMachine = Keys.Enter;
                    this.popupPickedMachineId_MultiMachine = null;
                    this.cboMachine.ClosePopup();
                    return;
                }

                if (view.RowCount == 1)
                {
                    var machine = view.GetRow(0) as HIS_MACHINE;
                    if (machine != null && machine.ID > 0)
                    {
                        this.popupCloseKey_MultiMachine = Keys.Enter;
                        this.popupPickedMachineId_MultiMachine = machine.ID;
                        this.cboMachine.ClosePopup();
                    }
                    return;
                }

                if (view.RowCount > 1)
                {
                    view.GridControl.Focus();
                    view.FocusedRowHandle = 0;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Phim trong luoi may (sau khi mui ten xuong tu o tim): ghi nhan Enter/Esc cho ProcessPopupClosed_MultiMachine.
        /// Enter = chon may dang dung (DevExpress tu dong popup).
        /// </summary>
        private void MachineView_KeyDown_MultiMachine(object sender, KeyEventArgs e)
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

        private bool IsSameMachineSet_MultiMachine(List<long> first, List<long> second)
        {
            if (first == null || second == null) return first == second;
            return first.Count == second.Count && !first.Except(second).Any();
        }
    }
}
