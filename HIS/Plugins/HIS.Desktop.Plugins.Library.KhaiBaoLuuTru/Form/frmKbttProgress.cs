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
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.Library.KhaiBaoLuuTru
{
    /// <summary>Hộp tiến trình khi gửi nhiều hồ sơ: "Đang gửi x/y", tự đóng khi gửi xong. Không cho đóng tay giữa chừng.</summary>
    public class frmKbttProgress : XtraForm
    {
        private LabelControl lblText;
        private ProgressBarControl progressBar;
        private bool finished;

        public frmKbttProgress()
        {
            this.Text = "Khai báo lưu trú (Bộ Công an)";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.ControlBox = false;
            this.ShowInTaskbar = false;
            this.ClientSize = new Size(420, 90);

            lblText = new LabelControl();
            lblText.AutoSizeMode = LabelAutoSizeMode.None;
            lblText.Location = new Point(15, 15);
            lblText.Size = new Size(390, 16);
            lblText.Text = "Đang chuẩn bị dữ liệu khai báo...";

            progressBar = new ProgressBarControl();
            progressBar.Location = new Point(15, 42);
            progressBar.Size = new Size(390, 22);
            progressBar.Properties.ShowTitle = true;
            progressBar.Properties.PercentView = false;
            progressBar.Properties.Minimum = 0;

            this.Controls.Add(lblText);
            this.Controls.Add(progressBar);
        }

        /// <summary>Gọi từ luồng gửi.</summary>
        public void SetProgress(int done, int total)
        {
            RunOnUi(() =>
            {
                progressBar.Properties.Maximum = Math.Max(total, 1);
                progressBar.Position = Math.Min(done, total);
                lblText.Text = string.Format("Đang gửi khai báo lưu trú: {0}/{1} hồ sơ", done, total);
            });
        }

        /// <summary>Gọi từ luồng gửi khi xong: đóng hộp.</summary>
        public void Finish()
        {
            RunOnUi(() =>
            {
                this.finished = true;
                this.Close();
            });
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!this.finished && e.CloseReason == CloseReason.UserClosing)
                e.Cancel = true;
            base.OnFormClosing(e);
        }

        private void RunOnUi(Action action)
        {
            try
            {
                if (this.IsDisposed) return;
                if (this.InvokeRequired) this.BeginInvoke(action);
                else action();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
