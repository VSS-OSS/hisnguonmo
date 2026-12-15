using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.Plugins.HisTransReqList.ADO;
using Inventec.Common.Adapter;
using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.HisTransReqList.HisTransReqList
{
    /// <summary>
    /// PTTK_TKT63 - theo doi giao dich "Tien da ve chua gach no".
    ///
    /// Toan bo phan nay nam sau khoa cau hinh MOS.HIS_TRANSACTION.QR_PAYMENT.AUTO_CREDIT_MODE.
    /// Khoa TAT thi InitAutoCredit thoat ngay o dong dau: khong them control, khong them cot,
    /// khong them dieu kien loc nao. Vien khac mo man hinh nay thay dung nhu truoc.
    /// </summary>
    public partial class frmTransReqList
    {
        #region Control va cot them luc chay

        private LookUpEdit cboQrSettleOption;
        private SimpleButton btnManualSettle;
        private SimpleButton btnMarkRefunded;
        private DevExpress.XtraGrid.Columns.GridColumn colCreditTime;
        private DevExpress.XtraGrid.Columns.GridColumn colUnsettledReason;
        private DevExpress.XtraGrid.Columns.GridColumn colResolver;

        internal const string FIELD__CREDIT_TIME_STR = "AC_CREDIT_TIME_STR";
        internal const string FIELD__UNSETTLED_REASON = "AC_UNSETTLED_REASON";
        internal const string FIELD__RESOLVER = "AC_RESOLVER";

        #endregion

        /// <summary>
        /// Goi o dau frmTransReqList_Load, TRUOC khi nap du lieu.
        /// </summary>
        private void InitAutoCredit()
        {
            try
            {
                if (!QrAutoCreditCFG.IsEnable)
                {
                    return;
                }

                BuildStatusFilter();
                BuildActionButtons();
                BuildGridColumns();

                this.gridView1.FocusedRowChanged += gridView1_FocusedRowChanged__AutoCredit;
                RefreshActionButtonState();
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        #region Dung giao dien

        /// <summary>
        /// Them o loc trang thai vao nhom loc ben canh khoang ngay.
        /// Mac dinh chon dung nhom can xu ly de ke toan mo ra la thay viec.
        /// </summary>
        private void BuildStatusFilter()
        {
            try
            {
                List<QrSettleOptionItemADO> source = new List<QrSettleOptionItemADO>();
                source.Add(new QrSettleOptionItemADO(null, "-- Tất cả --"));
                source.Add(new QrSettleOptionItemADO(QrAutoCreditCFG.QR_SETTLE_OPTION__CREDITED_UNSETTLED,
                    QrAutoCreditCFG.QR_SETTLE_NAME__CREDITED_UNSETTLED));
                source.Add(new QrSettleOptionItemADO(QrAutoCreditCFG.QR_SETTLE_OPTION__SETTLED,
                    QrAutoCreditCFG.QR_SETTLE_NAME__SETTLED));
                source.Add(new QrSettleOptionItemADO(QrAutoCreditCFG.QR_SETTLE_OPTION__REFUNDED,
                    QrAutoCreditCFG.QR_SETTLE_NAME__REFUNDED));

                this.cboQrSettleOption = new LookUpEdit();
                this.cboQrSettleOption.Name = "cboQrSettleOption";
                this.cboQrSettleOption.Properties.DataSource = source;
                this.cboQrSettleOption.Properties.DisplayMember = "NAME";
                this.cboQrSettleOption.Properties.ValueMember = "ID";
                this.cboQrSettleOption.Properties.ShowHeader = false;
                this.cboQrSettleOption.Properties.ShowFooter = false;
                this.cboQrSettleOption.Properties.NullText = "-- Tất cả --";
                this.cboQrSettleOption.Properties.Columns.Add(
                    new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NAME"));
                // Mo tu ho so dieu tri thi ke toan dang xem giao dich cua chinh ho so do,
                // loc san se lam luoi rong. Chi loc san khi mo tu menu.
                this.cboQrSettleOption.EditValue = this.treatmentID > 0
                    ? (short?)null
                    : QrAutoCreditCFG.QR_SETTLE_OPTION__CREDITED_UNSETTLED;

                this.layoutControl4.Controls.Add(this.cboQrSettleOption);

                LayoutControlItem item = new LayoutControlItem();
                item.Name = "lciQrSettleOption";
                item.Control = this.cboQrSettleOption;
                item.Text = "Trạng thái:";
                // Phai copy ca TextAlignMode, khong thi DevExpress bo qua TextSize va tu co nhan lai
                // -> o nhap lech trai so voi "Tu:" / "Den:". Xem [[o-nhap-cung-nhom-phai-bang-nhau]].
                item.AppearanceItemCaption.Options.UseTextOptions = true;
                item.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                item.TextAlignMode = this.layoutControlItem9.TextAlignMode;
                item.TextSize = this.layoutControlItem9.TextSize;
                item.TextToControlDistance = this.layoutControlItem9.TextToControlDistance;
                item.MinSize = new Size(10, 24);
                item.MaxSize = new Size(0, 24);
                this.layoutControlGroup3.AddItem(item, this.layoutControlItem9, InsertType.Bottom);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Hai nut xu ly, dat ngay duoi nut Tim / Nhap lai.
        /// </summary>
        private void BuildActionButtons()
        {
            try
            {
                this.btnManualSettle = new SimpleButton();
                this.btnManualSettle.Name = "btnManualSettle";
                this.btnManualSettle.Text = "Gạch nợ tay";
                this.btnManualSettle.Click += btnManualSettle_Click;

                this.btnMarkRefunded = new SimpleButton();
                this.btnMarkRefunded.Name = "btnMarkRefunded";
                this.btnMarkRefunded.Text = "Đã hoàn tiền";
                this.btnMarkRefunded.Click += btnMarkRefunded_Click;

                // LayoutControl lay be rong hien tai cua nut lam co uu tien khi chia o.
                // Khong ep bang nhau thi "Gach no tay" va "Da hoan tien" ra hai co lech nhau.
                this.btnManualSettle.Width = this.btnSearch.Width;
                this.btnMarkRefunded.Width = this.btnSearch.Width;

                this.layoutControl3.Controls.Add(this.btnManualSettle);
                this.layoutControl3.Controls.Add(this.btnMarkRefunded);

                LayoutControlItem itemSettle = new LayoutControlItem();
                itemSettle.Name = "lciManualSettle";
                itemSettle.Control = this.btnManualSettle;
                itemSettle.TextVisible = false;
                itemSettle.MinSize = new Size(10, 26);
                itemSettle.MaxSize = new Size(0, 26);

                LayoutControlItem itemRefund = new LayoutControlItem();
                itemRefund.Name = "lciMarkRefunded";
                itemRefund.Control = this.btnMarkRefunded;
                itemRefund.TextVisible = false;
                itemRefund.MinSize = new Size(10, 26);
                itemRefund.MaxSize = new Size(0, 26);

                // Chen thang hai nut vao hang cua Tim / Nhap lai se lam o chia lai khong deu
                // (Tim 142 / Nhap lai 117). Bo hai nut vao mot nhom con chiem tron be ngang,
                // dat ngay duoi hang cu, thi moi hang tu chia doi deu nhau.
                LayoutControlGroup groupAction = new LayoutControlGroup();
                groupAction.Name = "lcgQrAction";
                groupAction.GroupBordersVisible = false;
                groupAction.TextVisible = false;
                groupAction.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.False;
                groupAction.MinSize = new Size(10, 26);
                groupAction.MaxSize = new Size(0, 26);
                // Gan nhom vao bo cuc TRUOC roi moi nhet hai nut vao: luc do DevExpress da biet
                // be ngang that cua hang nen chia doi deu. Lam nguoc lai thi no chia theo be rong
                // tam cua nut, ra hai o lech nhau (126 / 133).
                this.layoutControlGroup2.AddGroup(groupAction, this.layoutControlItem7, InsertType.Bottom);

                groupAction.AddItem(itemSettle);
                groupAction.AddItem(itemRefund, itemSettle, InsertType.Right);

            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Ba cot bo sung, dat o cuoi luoi.
        /// FixedWidth de cot khong bi co ve 0 khi them luc chay.
        /// </summary>
        private void BuildGridColumns()
        {
            try
            {
                this.colCreditTime = AddUnboundColumn(FIELD__CREDIT_TIME_STR, "Thời điểm ghi có", 130);
                this.colUnsettledReason = AddUnboundColumn(FIELD__UNSETTLED_REASON, "Lý do chưa gạch nợ", 220);
                this.colResolver = AddUnboundColumn(FIELD__RESOLVER, "Người xử lý", 110);

                // Luc InitAutoCredit chay, luoi chua nap du lieu nen DevExpress chua dung
                // danh sach cot hien thi. Gan VisibleIndex o day khong an: nap du lieu xong
                // ba cot moi bi chen xen ke vao giua (STT > Thoi diem ghi co > Cap nhat > ...).
                // Phai day ve cuoi SAU moi lan luoi doi nguon du lieu.
                this.gridControl1.DataSourceChanged += gridControl1_DataSourceChanged__AutoCredit;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void gridControl1_DataSourceChanged__AutoCredit(object sender, EventArgs e)
        {
            try
            {
                MoveAutoCreditColumnsToEnd();
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        /// <summary>Day ba cot bo sung ve cuoi luoi, sau tat ca cot nghiep vu san co.</summary>
        private void MoveAutoCreditColumnsToEnd()
        {
            if (this.colCreditTime == null || this.colUnsettledReason == null || this.colResolver == null)
            {
                return;
            }

            int maxVisibleIndex = -1;
            foreach (DevExpress.XtraGrid.Columns.GridColumn item in this.gridView1.Columns)
            {
                if (item == this.colCreditTime || item == this.colUnsettledReason || item == this.colResolver)
                {
                    continue;
                }
                if (item.Visible && item.VisibleIndex > maxVisibleIndex)
                {
                    maxVisibleIndex = item.VisibleIndex;
                }
            }

            this.colCreditTime.VisibleIndex = maxVisibleIndex + 1;
            this.colUnsettledReason.VisibleIndex = maxVisibleIndex + 2;
            this.colResolver.VisibleIndex = maxVisibleIndex + 3;
        }

        private DevExpress.XtraGrid.Columns.GridColumn AddUnboundColumn(string fieldName, string caption, int width)
        {
            DevExpress.XtraGrid.Columns.GridColumn column = this.gridView1.Columns.AddField(fieldName);
            column.Caption = caption;
            column.UnboundType = DevExpress.Data.UnboundColumnType.Object;
            column.OptionsColumn.AllowEdit = false;
            column.OptionsColumn.FixedWidth = true;
            column.Width = width;
            column.Visible = true;
            return column;
        }

        #endregion

        #region Loc va hien thi

        /// <summary>
        /// Tra ve lua chon tinh trang gach no dang chon o o loc.
        /// Khoa tat thi tra null (khong them dieu kien loc nao).
        /// </summary>
        internal short? GetAutoCreditFilterOption()
        {
            try
            {
                if (!QrAutoCreditCFG.IsEnable || this.cboQrSettleOption == null || this.cboQrSettleOption.EditValue == null)
                {
                    return null;
                }
                return Convert.ToInt16(this.cboQrSettleOption.EditValue);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
        }

        /// <summary>
        /// Ten trang thai gach no de hien o cot Trang thai.
        /// Tra null khi dong khong thuoc luong nay - luc do giu nguyen chu cu.
        /// Giao dich co tien da ve mang TRANS_REQ_STT_ID = Hoan thanh, chu "Hoan thanh" khong noi
        /// duoc da gach no hay chua, nen uu tien hien trang thai gach no.
        /// </summary>
        internal string GetAutoCreditStatusName(V_HIS_TRANS_REQ data)
        {
            if (!QrAutoCreditCFG.IsEnable || data == null)
            {
                return null;
            }
            return QrAutoCreditCFG.GetQrSettleName(data);
        }

        /// <summary>Dong dang o tinh trang "Tien da ve chua gach no".</summary>
        internal static bool IsCreditedUnsettled(V_HIS_TRANS_REQ data)
        {
            return QrAutoCreditCFG.IsEnable && QrAutoCreditCFG.IsCreditedUnsettled(data);
        }

        /// <summary>Gia tri cho ba cot bo sung. Tra false neu khong phai cot cua phan nay.</summary>
        internal bool TryGetAutoCreditCellValue(string fieldName, V_HIS_TRANS_REQ data, out object value)
        {
            value = null;
            try
            {
                if (!QrAutoCreditCFG.IsEnable || data == null || string.IsNullOrEmpty(fieldName))
                {
                    return false;
                }

                if (fieldName == FIELD__CREDIT_TIME_STR)
                {
                    long? creditTime = ResolveCreditTime(data);
                    value = creditTime.HasValue
                        ? Inventec.Common.DateTime.Convert.TimeNumberToTimeString(creditTime.Value)
                        : null;
                    return true;
                }
                if (fieldName == FIELD__UNSETTLED_REASON)
                {
                    value = ResolveUnsettledReason(data);
                    return true;
                }
                if (fieldName == FIELD__RESOLVER)
                {
                    value = ResolveResolver(data);
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
            return false;
        }

        #region Nguon du lieu ba cot bo sung

        // Khong co cot rieng cho luong nay: ba cot duoi deu doc tu cot san co cua
        // V_HIS_TRANS_REQ, dung dung cho ma backend ghi vao.
        // Dong khong thuoc luong ghi co doc ra null -> o trong.

        /// <summary>Thoi diem ngan hang bao ghi co - backend ghi vao BANK_QUERY_TIME.</summary>
        private static long? ResolveCreditTime(V_HIS_TRANS_REQ data)
        {
            return String.IsNullOrWhiteSpace(data.BANK_TRANS_CODE) ? null : data.BANK_QUERY_TIME;
        }

        /// <summary>Ly do chua gach no - backend ghi vao BANK_MESSAGE.</summary>
        private static string ResolveUnsettledReason(V_HIS_TRANS_REQ data)
        {
            return String.IsNullOrWhiteSpace(data.BANK_TRANS_CODE) ? null : data.BANK_MESSAGE;
        }

        /// <summary>Nguoi xu ly - ke toan gach no hay danh dau hoan tien se thanh MODIFIER.</summary>
        private static string ResolveResolver(V_HIS_TRANS_REQ data)
        {
            return String.IsNullOrWhiteSpace(data.BANK_TRANS_CODE) ? null : data.MODIFIER;
        }

        #endregion

        #endregion

        #region Ke toan xu ly

        private void gridView1_FocusedRowChanged__AutoCredit(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            RefreshActionButtonState();
        }

        /// <summary>Hai nut chi bat khi dong dang chon thuoc dien can xu ly.</summary>
        private void RefreshActionButtonState()
        {
            try
            {
                if (this.btnManualSettle == null || this.btnMarkRefunded == null)
                {
                    return;
                }
                bool canResolve = IsCreditedUnsettled(this.gridView1.GetFocusedRow() as V_HIS_TRANS_REQ);
                this.btnManualSettle.Enabled = canResolve;
                this.btnMarkRefunded.Enabled = canResolve;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void btnManualSettle_Click(object sender, EventArgs e)
        {
            ResolveUnsettled(QrAutoCreditCFG.RESOLVE_TYPE__MANUAL_SETTLE, "Gạch nợ tay");
        }

        private void btnMarkRefunded_Click(object sender, EventArgs e)
        {
            ResolveUnsettled(QrAutoCreditCFG.RESOLVE_TYPE__MARK_REFUNDED, "Đánh dấu đã hoàn tiền người bệnh");
        }

        private void ResolveUnsettled(short resolveType, string title)
        {
            CommonParam param = new CommonParam();
            try
            {
                V_HIS_TRANS_REQ data = this.gridView1.GetFocusedRow() as V_HIS_TRANS_REQ;
                if (!IsCreditedUnsettled(data))
                {
                    return;
                }

                string note = ShowNoteInputDialog("Nhập ghi chú xử lý:", title);
                if (note == null)
                {
                    return;
                }
                if (string.IsNullOrWhiteSpace(note))
                {
                    MessageBox.Show(this, "Phải nhập ghi chú xử lý.", title,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string confirm = string.Format("{0}\r\n\r\nGiao dịch: {1}\r\nSố tiền: {2:#,##0}\r\n\r\nXác nhận?",
                    title, data.TRANS_REQ_CODE, data.AMOUNT);
                if (MessageBox.Show(this, confirm, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                ResolveUnsettledSDO sdo = new ResolveUnsettledSDO();
                sdo.TRANS_REQ_ID = data.ID;
                sdo.RESOLVE_TYPE = resolveType;
                sdo.NOTE = note.Trim();

                WaitingManager.Show();
                V_HIS_TRANS_REQ success = new BackendAdapter(param).Post<V_HIS_TRANS_REQ>(
                    TransReqUriStore.TRANS_REQ_RESOLVE_UNSETTLED, ApiConsumers.MosConsumer, sdo, param);
                WaitingManager.Hide();

                if (success != null)
                {
                    FillDataToControl();
                }
                MessageManager.Show(this, param, success != null);
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Hop thoai nhap ghi chu. Dung form dung tai cho vi DevExpress 15.2 khong co XtraInputBox.
        /// </summary>
        /// <returns>Chuoi nguoi dung nhap, hoac null neu bam Huy bo.</returns>
        private string ShowNoteInputDialog(string prompt, string caption)
        {
            Form dialog = new Form();
            try
            {
                LabelControl lblPrompt = new LabelControl();
                MemoEdit txtNote = new MemoEdit();
                SimpleButton btnOk = new SimpleButton();
                SimpleButton btnCancel = new SimpleButton();

                dialog.SuspendLayout();

                lblPrompt.Text = prompt;
                lblPrompt.AutoSizeMode = LabelAutoSizeMode.None;
                lblPrompt.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                lblPrompt.Location = new Point(12, 12);
                lblPrompt.Size = new Size(400, 18);

                txtNote.Location = new Point(12, 36);
                txtNote.Size = new Size(400, 70);
                txtNote.Properties.MaxLength = 500;

                btnOk.Text = "Đồng ý";
                btnOk.DialogResult = DialogResult.OK;
                btnOk.Location = new Point(256, 118);
                btnOk.Size = new Size(75, 24);

                btnCancel.Text = "Hủy bỏ";
                btnCancel.DialogResult = DialogResult.Cancel;
                btnCancel.Location = new Point(337, 118);
                btnCancel.Size = new Size(75, 24);

                dialog.Text = caption;
                dialog.ClientSize = new Size(424, 154);
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.ShowInTaskbar = false;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.Controls.AddRange(new Control[] { lblPrompt, txtNote, btnOk, btnCancel });
                dialog.CancelButton = btnCancel;

                dialog.ResumeLayout(false);

                return dialog.ShowDialog(this) == DialogResult.OK ? txtNote.Text : null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
            finally
            {
                dialog.Dispose();
            }
        }

        #endregion
    }
}
