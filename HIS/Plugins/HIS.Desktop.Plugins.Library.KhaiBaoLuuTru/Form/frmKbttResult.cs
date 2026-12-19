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
using HIS.Desktop.Plugins.Library.KhaiBaoLuuTru.ADO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.Library.KhaiBaoLuuTru
{
    /// <summary>Bảng kết quả khai báo lưu trú (giống bảng kết quả gửi Kho dữ liệu).</summary>
    public class frmKbttResult : XtraForm
    {
        private readonly List<KbttResultADO> results;
        private GridControl gridControl;
        private GridView gridView;

        public frmKbttResult(List<KbttResultADO> results)
        {
            this.results = results ?? new List<KbttResultADO>();
            InitControls();
        }

        private void InitControls()
        {
            this.Text = "Kết quả khai báo lưu trú (Bộ Công an)";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(960, 460);
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;

            LabelControl lblSummary = new LabelControl();
            lblSummary.Dock = DockStyle.Top;
            lblSummary.Padding = new Padding(8, 8, 8, 8);
            lblSummary.AutoSizeMode = LabelAutoSizeMode.None;
            lblSummary.Height = 32;
            int notSent = this.results.Count(o => o.IsNotSent);
            lblSummary.Text = string.Format("Đã gửi: {0}    Thành công: {1}    Lỗi: {2}",
                this.results.Count - notSent, this.results.Count(o => o.IsSuccess), this.results.Count(o => !o.IsSuccess && !o.IsNotSent))
                + (notSent > 0 ? "    Chưa gửi: " + notSent : "");

            gridControl = new GridControl();
            gridView = new GridView(gridControl);
            gridControl.MainView = gridView;
            gridControl.Dock = DockStyle.Fill;
            gridView.OptionsBehavior.Editable = false;
            gridView.OptionsView.ShowGroupPanel = false;
            gridView.OptionsView.ColumnAutoWidth = false;
            gridView.OptionsView.RowAutoHeight = true;
            AddColumn("Mã điều trị", "TreatmentCode", 110);
            AddColumn("Tên bệnh nhân", "PatientName", 180);
            AddColumn("Buồng", "RoomName", 120);
            AddColumn("Kết quả", "StatusText", 80);
            AddColumn("Chi tiết", "Message", 420);
            gridView.RowCellStyle += gridView_RowCellStyle;
            gridControl.DataSource = this.results;

            PanelControl pnlBottom = new PanelControl();
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 40;
            pnlBottom.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            SimpleButton btnClose = new SimpleButton();
            btnClose.Text = "Đóng";
            btnClose.Size = new Size(90, 27);
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.Location = new Point(pnlBottom.Width - 100, 6);
            btnClose.Click += (s, e) => this.Close();
            SimpleButton btnCopy = new SimpleButton();
            btnCopy.Text = "Sao chép lỗi";
            btnCopy.Size = new Size(110, 27);
            btnCopy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCopy.Location = new Point(pnlBottom.Width - 216, 6);
            btnCopy.Click += btnCopy_Click;
            pnlBottom.Controls.Add(btnCopy);
            pnlBottom.Controls.Add(btnClose);

            this.Controls.Add(gridControl);
            this.Controls.Add(lblSummary);
            this.Controls.Add(pnlBottom);
            this.CancelButton = btnClose;
        }

        private void AddColumn(string caption, string fieldName, int width)
        {
            GridColumn col = gridView.Columns.AddVisible(fieldName, caption);
            col.Width = width;
            if (fieldName == "Message")
                col.ColumnEdit = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
        }

        private void gridView_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            try
            {
                if (e.Column.FieldName != "StatusText") return;
                KbttResultADO row = gridView.GetRow(e.RowHandle) as KbttResultADO;
                if (row == null) return;
                e.Appearance.ForeColor = row.IsSuccess ? Color.Green : (row.IsNotSent ? Color.DarkOrange : Color.Red);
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
                List<string> lines = this.results
                    .Where(o => !o.IsSuccess)
                    .Select(o => string.Format("{0}\t{1}\t{2}", o.TreatmentCode, o.PatientName, o.Message))
                    .ToList();
                if (lines.Count == 0)
                {
                    XtraMessageBox.Show("Không có hồ sơ lỗi.", "Thông báo");
                    return;
                }
                Clipboard.SetText(string.Join(Environment.NewLine, lines));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
