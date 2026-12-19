/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2026 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 */
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExportXmlQD130
{
    /// <summary>Dong ket qua gui Kho du lieu dung chung tinh Lao Cai cua 1 data-type cua 1 ho so.</summary>
    public class KdlLaoCaiResultADO
    {
        public const int STATUS__SUCCESS = 1;
        public const int STATUS__FAILED = 2;
        public const int STATUS__SKIPPED = 3;

        private static readonly Dictionary<string, string> DATA_TYPE_NAMES = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "YT_kcb_checkin", "Check-in" },
            { "YT_kcb_tonghop", "XML1 - Tổng hợp" },
            { "YT_kcb_thuoc", "XML2 - Thuốc" },
            { "YT_kcb_dvkt_vtyt", "XML3 - DVKT, VTYT" },
            { "YT_kcb_canlamsang", "XML4 - Cận lâm sàng" },
            { "YT_kcb_dienbien", "XML5 - Diễn biến" },
            { "YT_kcb_hiv", "XML6 - HIV/AIDS" },
            { "YT_kcb_giayravien", "XML7 - Giấy ra viện" },
            { "YT_khambenhchuabenh", "XML8 - Tóm tắt bệnh án" },
            { "YT_kcb_chungsinh", "XML9 - Chứng sinh" },
            { "YT_kcb_nghiduongthai", "XML10 - Nghỉ dưỡng thai" },
            { "YT_kcb_nghiviec_bhxh", "XML11 - Nghỉ việc BHXH" },
            { "YT_kcb_giamdinhyk", "XML12 - Giám định y khoa" },
            { "YT_kcb_chuyentuyen", "XML13 - Chuyển tuyến" },
            { "YT_kcb_henkhamlai", "XML14 - Hẹn khám lại" },
            { "YT_kcb_lao", "XML15 - Lao" },
            { "YT_ksk_tre_duoi6", "KSK trẻ dưới 6 tuổi" },
            { "YT_ksk_6_18", "KSK từ 6 đến dưới 18 tuổi" },
            { "YT_ksk_tu18", "KSK từ đủ 18 tuổi" },
            { "YT_donthuoc_chung", "Đơn thuốc cơ bản" },
            { "YT_donthuoc_n", "Đơn thuốc gây nghiện" },
            { "YT_donthuoc_h", "Đơn thuốc hướng thần" },
            { "YT_donthuoc_ngoaitru", "Đơn thuốc ngoại trú" },
            { "YT_ssk_hanhchinh", "Sổ SK - Hành chính" },
            { "YT_ssk_nguoidaidien", "Sổ SK - Người đại diện" },
            { "YT_ssk_tiensu", "Sổ SK - Tiền sử" },
            { "YT_ssk_dotkham", "Sổ SK - Đợt khám" },
            { "YT_ssk_chandoan", "Sổ SK - Chẩn đoán" },
            { "YT_ssk_canlamsang", "Sổ SK - Cận lâm sàng" },
            { "YT_ssk_thuoc", "Sổ SK - Thuốc" },
            { "YT_ssk_pttt", "Sổ SK - PTTT" },
            { "YT_ssk_tomtat", "Sổ SK - Tóm tắt" },
            { "YT_nguoihanhnghe", "Người hành nghề" },
            { "YT_cosokcb", "Cơ sở KCB" },
            { "YT_thietbi", "Thiết bị" },
            { "YT_dm_kythuat", "Danh mục kỹ thuật" },
            { "YT_chiphi_kcb", "Chi phí KCB" },
            { "YT_dm_dichvukythuat", "Danh mục DVKT" },
            { "YT_gia_dichvukythuat", "Giá DVKT" },
            { "YT_dm_dichvugiuong", "Danh mục dịch vụ giường" },
            { "YT_gia_ngaygiuong", "Giá ngày giường" },
            { "YT_gia_khambenh", "Giá khám bệnh" },
            { "YT_dm_hangbenhvien", "Hạng bệnh viện" },
            { "YT_dm_loaicoso", "Loại cơ sở" },
        };

        public string TreatmentCode { get; set; }
        public string PatientName { get; set; }
        /// <summary>Data-type Kho (YT_...). Null = dong ket qua chung cua ca ho so.</summary>
        public string DataType { get; set; }
        public string IdBanGhi { get; set; }

        public string DataTypeText
        {
            get
            {
                if (string.IsNullOrEmpty(this.DataType)) return "Cả hồ sơ";
                string name;
                return DATA_TYPE_NAMES.TryGetValue(this.DataType, out name) ? name : this.DataType;
            }
        }
        public int Status { get; set; }
        public string Message { get; set; }
        /// <summary>
        /// Bo qua vi ho so khong thuoc dien gui bang nay (vd XML8 voi ho so kham, ho so khong co dong dich vu):
        /// dung quy dinh, khong tinh la "chua thanh cong".
        /// </summary>
        public bool NotApplicable { get; set; }

        public string StatusText
        {
            get
            {
                if (this.Status == STATUS__SUCCESS) return "Thành công";
                if (this.Status == STATUS__FAILED) return "Lỗi";
                if (this.NotApplicable) return "Không thuộc diện";
                return "Bỏ qua";
            }
        }

        /// <summary>Ten hien thi cua 1 data-type (YT_...).</summary>
        internal static string GetDataTypeName(string dataType)
        {
            string name;
            return (dataType != null && DATA_TYPE_NAMES.TryGetValue(dataType, out name)) ? name : dataType;
        }

        /// <summary>
        /// Nhom data-type theo cach gui (UCExportXml___KdlLaoCai.SendKdlTreatmentAsync). Dong ket qua chung cua 1 nhom
        /// (vd "XML1-XML15" khong sinh duoc tep, builder "Đơn thuốc" loi) da noi ro ly do cho ca nhom
        /// -> cac bang trong nhom khong liet ke lai o muc "Không có dữ liệu".
        /// </summary>
        internal static readonly Dictionary<string, string[]> GROUP_DATA_TYPES = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            { "XML1-XML15", new[] { "YT_kcb_tonghop", "YT_kcb_thuoc", "YT_kcb_dvkt_vtyt", "YT_kcb_canlamsang", "YT_kcb_dienbien", "YT_kcb_hiv",
                "YT_kcb_giayravien", "YT_kcb_chungsinh", "YT_kcb_nghiduongthai", "YT_kcb_nghiviec_bhxh", "YT_kcb_giamdinhyk",
                "YT_kcb_chuyentuyen", "YT_kcb_henkhamlai", "YT_kcb_lao" } },
            { "Khám sức khỏe", new[] { "YT_ksk_tre_duoi6", "YT_ksk_6_18", "YT_ksk_tu18" } },
            { "Đơn thuốc", new[] { "YT_donthuoc_chung", "YT_donthuoc_n", "YT_donthuoc_h", "YT_donthuoc_ngoaitru" } },
            { "Sổ sức khỏe", new[] { "YT_ssk_hanhchinh", "YT_ssk_nguoidaidien", "YT_ssk_tiensu", "YT_ssk_dotkham", "YT_ssk_chandoan",
                "YT_ssk_canlamsang", "YT_ssk_thuoc", "YT_ssk_pttt", "YT_ssk_tomtat" } },
            { "Danh mục, chi phí, dịch vụ và giá", new[] { "YT_nguoihanhnghe", "YT_cosokcb", "YT_thietbi", "YT_dm_kythuat", "YT_chiphi_kcb",
                "YT_dm_dichvukythuat", "YT_gia_dichvukythuat", "YT_dm_dichvugiuong", "YT_gia_ngaygiuong", "YT_gia_khambenh",
                "YT_dm_hangbenhvien", "YT_dm_loaicoso" } },
        };

        /// <summary>Du 44 data-type Kho, theo thu tu hien thi.</summary>
        internal static IEnumerable<string> AllDataTypes
        {
            get { return DATA_TYPE_NAMES.Keys; }
        }
    }

    /// <summary>Ket qua gui Kho cua 1 ho so: 1 dong tong hop, Details = tung bang (data-type) da xu ly.</summary>
    public class KdlLaoCaiTreatmentResultADO
    {
        public const int RESULT__OK = 1;
        public const int RESULT__HAS_ERROR = 2;
        public const int RESULT__NOT_SENT = 3;

        public string TreatmentCode { get; set; }
        public string PatientName { get; set; }
        public int Result { get; set; }
        public int SuccessCount { get; set; }
        public int NotSuccessCount { get; set; }
        public int NoDataCount { get; set; }
        public string Summary { get; set; }
        public List<KdlLaoCaiResultADO> Details { get; set; }

        public string ResultText
        {
            get
            {
                if (this.Result == RESULT__OK) return "Đạt";
                if (this.Result == RESULT__HAS_ERROR) return "Có bảng chưa thành công";
                return "Không gửi được";
            }
        }

        /// <summary>Gom dong ket qua theo ho so (giu thu tu gui).</summary>
        internal static List<KdlLaoCaiTreatmentResultADO> Build(List<KdlLaoCaiResultADO> rows)
        {
            List<KdlLaoCaiTreatmentResultADO> result = new List<KdlLaoCaiTreatmentResultADO>();
            if (rows == null) return result;
            Dictionary<string, KdlLaoCaiTreatmentResultADO> dic = new Dictionary<string, KdlLaoCaiTreatmentResultADO>(StringComparer.Ordinal);
            foreach (KdlLaoCaiResultADO row in rows)
            {
                string key = row.TreatmentCode ?? "";
                KdlLaoCaiTreatmentResultADO item;
                if (!dic.TryGetValue(key, out item))
                {
                    item = new KdlLaoCaiTreatmentResultADO();
                    item.TreatmentCode = row.TreatmentCode;
                    item.PatientName = row.PatientName;
                    item.Details = new List<KdlLaoCaiResultADO>();
                    dic[key] = item;
                    result.Add(item);
                }
                item.Details.Add(row);
            }
            foreach (KdlLaoCaiTreatmentResultADO item in result)
            {
                item.Calculate();
            }
            return result;
        }

        private void Calculate()
        {
            List<KdlLaoCaiResultADO> success = this.Details.Where(o => o.Status == KdlLaoCaiResultADO.STATUS__SUCCESS).ToList();
            List<KdlLaoCaiResultADO> failed = this.Details.Where(o => o.Status == KdlLaoCaiResultADO.STATUS__FAILED).ToList();
            List<KdlLaoCaiResultADO> skipped = this.Details.Where(o => o.Status == KdlLaoCaiResultADO.STATUS__SKIPPED && !o.NotApplicable).ToList();
            List<KdlLaoCaiResultADO> notApplicable = this.Details.Where(o => o.Status == KdlLaoCaiResultADO.STATUS__SKIPPED && o.NotApplicable).ToList();
            bool wholeTreatment = this.Details.Any(o => string.IsNullOrEmpty(o.DataType));

            //Bang khong co dong ket qua nao = ho so khong co du lieu loai do nen khong gui
            List<string> noData = new List<string>();
            if (!wholeTreatment)
            {
                HashSet<string> handled = new HashSet<string>(StringComparer.Ordinal);
                foreach (KdlLaoCaiResultADO d in this.Details)
                {
                    handled.Add(d.DataType);
                    string[] group;
                    if (KdlLaoCaiResultADO.GROUP_DATA_TYPES.TryGetValue(d.DataType, out group))
                    {
                        foreach (string g in group) handled.Add(g);
                    }
                }
                noData = KdlLaoCaiResultADO.AllDataTypes.Where(o => !handled.Contains(o)).ToList();
            }

            this.SuccessCount = success.Count;
            this.NotSuccessCount = failed.Count + skipped.Count;
            this.NoDataCount = noData.Count + notApplicable.Sum(o => CountTables(o.DataType));
            if (success.Count == 0)
                this.Result = RESULT__NOT_SENT;
            else if (this.NotSuccessCount > 0)
                this.Result = RESULT__HAS_ERROR;
            else
                this.Result = RESULT__OK;

            StringBuilder sb = new StringBuilder();
            AppendReasons(sb, "Lỗi", failed);
            AppendReasons(sb, "Bỏ qua", skipped);
            if (success.Count > 0)
            {
                sb.AppendLine(string.Format("Thành công ({0}): {1}", success.Count, string.Join(", ", success.Select(o => o.DataTypeText))));
            }
            AppendReasons(sb, "Không thuộc diện gửi", notApplicable);
            if (noData.Count > 0)
            {
                sb.AppendLine(string.Format("Không có dữ liệu nên không gửi ({0}): {1}", noData.Count,
                    string.Join(", ", noData.Select(o => KdlLaoCaiResultADO.GetDataTypeName(o)))));
            }
            this.Summary = sb.ToString().TrimEnd();
        }

        /// <summary>So bang Kho ma 1 dong ket qua dai dien (dong nhom "XML1-XML15" = 14 bang).</summary>
        private static int CountTables(string dataType)
        {
            string[] group;
            if (dataType != null && KdlLaoCaiResultADO.GROUP_DATA_TYPES.TryGetValue(dataType, out group)) return group.Length;
            return 1;
        }

        private static void AppendReasons(StringBuilder sb, string title, List<KdlLaoCaiResultADO> rows)
        {
            if (rows == null || rows.Count == 0) return;
            sb.AppendLine(string.Format("{0} ({1}):", title, rows.Count));
            foreach (KdlLaoCaiResultADO r in rows)
            {
                sb.AppendLine(string.Format("  - {0}: {1}", r.DataTypeText, r.Message));
            }
        }
    }

    /// <summary>Popup ket qua gui Kho du lieu dung chung tinh Lao Cai (viec 62218/62313).</summary>
    public class frmKdlLaoCaiResult : XtraForm
    {
        private readonly List<KdlLaoCaiResultADO> results;
        private readonly List<KdlLaoCaiTreatmentResultADO> treatmentResults;
        private GridControl gridControl;
        private GridView gridView;
        private GridView detailView;
        private CheckEdit chkOnlyNotOk;

        public frmKdlLaoCaiResult(List<KdlLaoCaiResultADO> results)
        {
            this.results = results ?? new List<KdlLaoCaiResultADO>();
            this.treatmentResults = KdlLaoCaiTreatmentResultADO.Build(this.results);
            InitControls();
        }

        private void InitControls()
        {
            this.Text = "Kết quả gửi Kho dữ liệu dùng chung tỉnh Lào Cai";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(1250, 650);
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;

            LabelControl lblSummary = new LabelControl();
            lblSummary.Dock = DockStyle.Top;
            lblSummary.Padding = new Padding(8, 8, 8, 4);
            lblSummary.AutoSizeMode = LabelAutoSizeMode.None;
            lblSummary.Height = 48;
            lblSummary.Text = string.Format("Hồ sơ: {0}    Đạt: {1}    Có bảng chưa thành công: {2}    Không gửi được: {3}"
                + Environment.NewLine + "Bảng đã gửi thành công: {4}    Bảng chưa thành công: {5}",
                this.treatmentResults.Count,
                this.treatmentResults.Count(o => o.Result == KdlLaoCaiTreatmentResultADO.RESULT__OK),
                this.treatmentResults.Count(o => o.Result == KdlLaoCaiTreatmentResultADO.RESULT__HAS_ERROR),
                this.treatmentResults.Count(o => o.Result == KdlLaoCaiTreatmentResultADO.RESULT__NOT_SENT),
                this.results.Count(o => o.Status == KdlLaoCaiResultADO.STATUS__SUCCESS),
                this.results.Count(o => o.Status != KdlLaoCaiResultADO.STATUS__SUCCESS && !o.NotApplicable));

            gridControl = new GridControl();
            gridView = new GridView(gridControl);
            detailView = new GridView(gridControl);
            gridControl.MainView = gridView;
            gridControl.LevelTree.Nodes.Add("Details", detailView);
            gridControl.Dock = DockStyle.Fill;

            //Muc tren: 1 dong / ho so
            gridView.OptionsBehavior.Editable = false;
            gridView.OptionsView.ShowGroupPanel = false;
            gridView.OptionsView.ColumnAutoWidth = false;
            gridView.OptionsView.RowAutoHeight = true;
            gridView.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            gridView.OptionsDetail.ShowDetailTabs = false;
            gridView.OptionsDetail.EnableMasterViewMode = true;
            AddColumn(gridView, "Mã điều trị", "TreatmentCode", 100);
            AddColumn(gridView, "Tên bệnh nhân", "PatientName", 150);
            AddColumn(gridView, "Kết quả", "ResultText", 120);
            AddColumn(gridView, "Bảng thành công", "SuccessCount", 70);
            AddColumn(gridView, "Bảng chưa thành công", "NotSuccessCount", 80);
            AddColumn(gridView, "Bảng không có dữ liệu", "NoDataCount", 80);
            AddColumn(gridView, "Chi tiết (bảng thành công, bảng chưa thành công và lý do)", "Summary", 600);
            gridView.RowCellStyle += gridView_RowCellStyle;

            //Muc duoi: tung bang cua ho so (bam dau + de mo)
            detailView.OptionsBehavior.Editable = false;
            detailView.OptionsView.ShowGroupPanel = false;
            detailView.OptionsView.ColumnAutoWidth = false;
            detailView.OptionsView.RowAutoHeight = true;
            AddColumn(detailView, "Dữ liệu", "DataTypeText", 170);
            AddColumn(detailView, "Mã bản ghi trên Kho", "IdBanGhi", 170);
            AddColumn(detailView, "Kết quả", "StatusText", 80);
            AddColumn(detailView, "Chi tiết", "Message", 520);
            detailView.RowCellStyle += detailView_RowCellStyle;

            gridControl.DataSource = this.treatmentResults;

            PanelControl pnlBottom = new PanelControl();
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 40;
            pnlBottom.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            chkOnlyNotOk = new CheckEdit();
            chkOnlyNotOk.Text = "Chỉ hiện hồ sơ có bảng chưa thành công";
            chkOnlyNotOk.Location = new Point(8, 9);
            chkOnlyNotOk.Width = 300;
            chkOnlyNotOk.CheckedChanged += chkOnlyNotOk_CheckedChanged;
            pnlBottom.Controls.Add(chkOnlyNotOk);
            SimpleButton btnClose = new SimpleButton();
            btnClose.Text = "Đóng";
            btnClose.Size = new Size(90, 27);
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.Location = new Point(pnlBottom.Width - 100, 6);
            btnClose.Click += (s, e) => this.Close();
            SimpleButton btnCopy = new SimpleButton();
            btnCopy.Text = "Sao chép bảng chưa thành công";
            btnCopy.ToolTip = "Chép danh sách bảng chưa thành công kèm lý do (mỗi bảng 1 dòng, dán được vào Excel)";
            btnCopy.Size = new Size(190, 27);
            btnCopy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCopy.Location = new Point(pnlBottom.Width - 296, 6);
            btnCopy.Click += btnCopy_Click;
            pnlBottom.Controls.Add(btnCopy);
            pnlBottom.Controls.Add(btnClose);

            this.Controls.Add(gridControl);
            this.Controls.Add(lblSummary);
            this.Controls.Add(pnlBottom);
            this.CancelButton = btnClose;
        }

        private void AddColumn(GridView view, string caption, string fieldName, int width)
        {
            GridColumn col = view.Columns.AddVisible(fieldName, caption);
            col.Width = width;
            col.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            if (fieldName == "Message" || fieldName == "Summary")
                col.ColumnEdit = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
        }

        private void chkOnlyNotOk_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                gridView.BeginUpdate();
                try
                {
                    gridControl.DataSource = chkOnlyNotOk.Checked
                        ? this.treatmentResults.Where(o => o.Result != KdlLaoCaiTreatmentResultADO.RESULT__OK).ToList()
                        : this.treatmentResults;
                }
                finally
                {
                    gridView.EndUpdate();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void gridView_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            try
            {
                if (e.Column.FieldName != "ResultText") return;
                KdlLaoCaiTreatmentResultADO row = gridView.GetRow(e.RowHandle) as KdlLaoCaiTreatmentResultADO;
                if (row == null) return;
                if (row.Result == KdlLaoCaiTreatmentResultADO.RESULT__OK)
                    e.Appearance.ForeColor = Color.Green;
                else
                    e.Appearance.ForeColor = Color.Red;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void detailView_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            try
            {
                if (e.Column.FieldName != "StatusText") return;
                GridView view = sender as GridView;
                KdlLaoCaiResultADO row = view != null ? view.GetRow(e.RowHandle) as KdlLaoCaiResultADO : null;
                if (row == null) return;
                if (row.Status == KdlLaoCaiResultADO.STATUS__FAILED)
                    e.Appearance.ForeColor = Color.Red;
                else if (row.Status == KdlLaoCaiResultADO.STATUS__SUCCESS)
                    e.Appearance.ForeColor = Color.Green;
                else
                    e.Appearance.ForeColor = Color.Gray;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            try
            {
                //Moi bang chua thanh cong 1 dong: ma dieu tri, ten benh nhan, bang, ket qua, ly do (dan duoc vao Excel)
                List<string> lines = this.treatmentResults
                    .Where(o => o.Result != KdlLaoCaiTreatmentResultADO.RESULT__OK)
                    .SelectMany(t => t.Details.Where(d => d.Status != KdlLaoCaiResultADO.STATUS__SUCCESS && !d.NotApplicable)
                        .Select(d => string.Format("{0}\t{1}\t{2}\t{3}\t{4}", t.TreatmentCode, t.PatientName, d.DataTypeText, d.StatusText,
                            (d.Message ?? "").Replace("\r", " ").Replace("\n", " "))))
                    .ToList();
                if (lines.Count == 0)
                {
                    XtraMessageBox.Show("Không có hồ sơ nào có bảng chưa thành công.", "Thông báo");
                    return;
                }
                lines.Insert(0, "Mã điều trị\tTên bệnh nhân\tDữ liệu\tKết quả\tLý do");
                Clipboard.SetText(string.Join(Environment.NewLine, lines));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
