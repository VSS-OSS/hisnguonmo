using DevExpress.XtraEditors;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// The time type (Ngay / Thang / Khoang ngay) is chosen from a caption in place of "Thoi gian:" (HAGL: the date range
    /// pushed the screen to the right). The caption "Khoang ngay" with a drawn arrow is right aligned in the caption column like the captions
    /// under it, so the date box lines up with the boxes under it; a click opens a menu of the three types. The combo
    /// cboTimeType stays, hidden, and keeps the value (filter, control state, reload); the caption follows it.
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private LabelControl lblTimeType = null;
        private ContextMenuStrip timeTypeMenu = null;
        /// <summary>Arrow after the caption: a chevron drawn like the arrow of a combo (the character "▾" was too small).</summary>
        private const int TIME_TYPE_ARROW_WIDTH = 9;
        private const int TIME_TYPE_ARROW_GAP = 4;
        private bool isAligningTimeLabel = false;

        /// <summary>Puts the caption in the item of the combo (ApplyLayoutSizing, once).</summary>
        private void InitTimeTypeLabel()
        {
            if (lblTimeType != null) return;
            try
            {
                lblTimeType = new LabelControl();
                lblTimeType.Name = "lblTimeType";
                lblTimeType.AutoSizeMode = LabelAutoSizeMode.None;
                lblTimeType.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                lblTimeType.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                lblTimeType.Appearance.Options.UseTextOptions = true;
                lblTimeType.Appearance.Image = CreateTimeTypeArrow();
                lblTimeType.ImageAlignToText = ImageAlignToText.RightCenter;
                lblTimeType.IndentBetweenImageAndText = TIME_TYPE_ARROW_GAP;
                lblTimeType.Cursor = Cursors.Hand;
                lblTimeType.ToolTip = (lciCboTimeType.Text ?? "").TrimEnd(':', ' ');
                lblTimeType.Click += lblTimeType_Click;
                layoutControl1.Controls.Add(lblTimeType);
                lciCboTimeType.Control = lblTimeType;
                lciCboTimeType.TextVisible = false;
                // the combo leaves the layout and stays hidden: it keeps the value and its events
                cboTimeType.Visible = false;
                Controls.Add(cboTimeType);
                UpdateTimeTypeLabel();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Longest caption of the three time types with its arrow (the caption column is at least as wide).</summary>
        private int GetTimeTypeLabelWidth(Font font)
        {
            int width = 0;
            foreach (string key in new string[] { "TimeType.Date", "TimeType.Month", "TimeType.Range" })
            {
                width = Math.Max(width, Measure(GetLang(key), font).Width);
            }
            return Math.Max(width, Measure("Khoảng ngày", font).Width) + TIME_TYPE_ARROW_GAP + TIME_TYPE_ARROW_WIDTH + 4;
        }

        private static Bitmap CreateTimeTypeArrow()
        {
            Bitmap bitmap = new Bitmap(TIME_TYPE_ARROW_WIDTH, 6);
            using (Graphics g = Graphics.FromImage(bitmap))
            using (Pen pen = new Pen(Color.FromArgb(90, 90, 90), 1.6f))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.DrawLines(pen, new PointF[] { new PointF(0.8f, 1f), new PointF(TIME_TYPE_ARROW_WIDTH / 2f, 4.6f), new PointF(TIME_TYPE_ARROW_WIDTH - 0.8f, 1f) });
            }
            return bitmap;
        }

        /// <summary>
        /// After the filter is arranged: the date box starts exactly where the box under it starts (patient box). The widths
        /// of captions, paddings and editor borders do not add up the same on every machine (HAGL: a few pixels off), so
        /// the caption item takes the difference measured on the screen, once per arrangement.
        /// </summary>
        private void AlignTimeTypeLabelToBoxes()
        {
            if (lblTimeType == null || isAligningTimeLabel || isLayoutBatch || filterRowHeight == 0) return;
            try
            {
                if (!dtTimeFrom.Visible || !txtPatientKey.Visible || dtTimeFrom.Width <= 0 || txtPatientKey.Width <= 0) return;
                int diff = txtPatientKey.Left - dtTimeFrom.Left;
                if (diff == 0 || Math.Abs(diff) > 40) return;
                isAligningTimeLabel = true;
                int width = Math.Max(1, lciCboTimeType.MinSize.Width + diff);
                lciCboTimeType.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
                lciCboTimeType.MinSize = new Size(width, lciCboTimeType.MinSize.Height);
                lciCboTimeType.MaxSize = new Size(width, lciCboTimeType.MaxSize.Height);
                filterTimeTypeWidth = width;
                filterTableSignature = null;
                ArrangeFilterTable();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                isAligningTimeLabel = false;
            }
        }

        private string GetTimeTypeName(TimeType type)
        {
            return GetLang(type == TimeType.Month ? "TimeType.Month" : (type == TimeType.Range ? "TimeType.Range" : "TimeType.Date"));
        }

        /// <summary>Caption of the chosen type (called when the combo value changes).</summary>
        private void UpdateTimeTypeLabel()
        {
            try
            {
                if (lblTimeType == null) return;
                lblTimeType.Text = GetTimeTypeName(GetTimeType());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void lblTimeType_Click(object sender, EventArgs e)
        {
            try
            {
                if (timeTypeMenu == null)
                {
                    timeTypeMenu = new ContextMenuStrip();
                    foreach (TimeType type in new TimeType[] { TimeType.Date, TimeType.Month, TimeType.Range })
                    {
                        ToolStripMenuItem item = new ToolStripMenuItem(GetTimeTypeName(type));
                        item.Tag = type;
                        item.Click += timeTypeMenuItem_Click;
                        timeTypeMenu.Items.Add(item);
                    }
                }
                TimeType current = GetTimeType();
                foreach (ToolStripItem item in timeTypeMenu.Items)
                {
                    ToolStripMenuItem menuItem = item as ToolStripMenuItem;
                    if (menuItem != null) menuItem.Checked = menuItem.Tag is TimeType && (TimeType)menuItem.Tag == current;
                }
                timeTypeMenu.Show(lblTimeType, new Point(0, lblTimeType.Height));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void timeTypeMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                ToolStripMenuItem item = sender as ToolStripMenuItem;
                if (item == null || !(item.Tag is TimeType)) return;
                TimeType type = (TimeType)item.Tag;
                if (type == GetTimeType()) return;
                // the combo raises EditValueChanged: mask, filter layout, reload and the caption, as before
                cboTimeType.EditValue = (long)type;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
