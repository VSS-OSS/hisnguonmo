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
using DevExpress.XtraGrid.Views.Grid;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.LocalData;
using HIS.Desktop.Plugins.KhaiBaoLuuTruList.ADO;
using HIS.Desktop.Plugins.Library.KhaiBaoLuuTru;
using HIS.Desktop.Plugins.Library.KhaiBaoLuuTru.ADO;
using HIS.Desktop.Utility;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.KhaiBaoLuuTruList
{
    /// <summary>
    /// TN-263 Danh sách khai báo lưu trú: BN nội trú đang nằm buồng của khoa, vào điều trị hôm nay/hôm qua,
    /// kèm trạng thái gửi Bộ Công an; tích hồ sơ chưa gửi/lỗi để gửi lại.
    /// </summary>
    public partial class UCKhaiBaoLuuTruList : UserControlBase
    {
        private Inventec.Desktop.Common.Modules.Module currentModule;
        private List<KbttTreatmentADO> rows = new List<KbttTreatmentADO>();

        public UCKhaiBaoLuuTruList(Inventec.Desktop.Common.Modules.Module module)
            : base(module)
        {
            InitializeComponent();
            this.currentModule = module;
        }

        private void UCKhaiBaoLuuTruList_Load(object sender, EventArgs e)
        {
            try
            {
                if (!KbttProcessor.IsConfigured())
                {
                    btnSend.Enabled = false;
                    lblInfo.Appearance.ForeColor = Color.Red;
                    lblInfo.Text = "Viện chưa khai báo tài khoản cơ sở lưu trú (cấu hình HIS.KBTT.CONNECTION_INFO) nên chưa gửi được khai báo.";
                }
                LoadData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void LoadData()
        {
            try
            {
                WaitingManager.Show();
                this.rows = new List<KbttTreatmentADO>();
                long? departmentId = null;
                if (this.currentModule != null && WorkPlace.GetWorkPlace(this.currentModule) != null)
                    departmentId = WorkPlace.GetWorkPlace(this.currentModule).DepartmentId;
                if (departmentId.HasValue)
                {
                    CommonParam param = new CommonParam();
                    HisTreatmentBedRoomView1Filter filter = new HisTreatmentBedRoomView1Filter();
                    filter.DEPARTMENT_ID = departmentId.Value;
                    filter.IS_IN_ROOM = true;
                    List<V_HIS_TREATMENT_BED_ROOM_1> inRooms = new BackendAdapter(param).Get<List<V_HIS_TREATMENT_BED_ROOM_1>>("api/HisTreatmentBedRoom/GetView1", ApiConsumers.MosConsumer, filter, param);

                    // 1 hồ sơ 1 dòng: đang có mặt nhiều buồng thì lấy buồng vào sau cùng; chỉ diện điều trị nội trú
                    List<V_HIS_TREATMENT_BED_ROOM_1> latest = (inRooms ?? new List<V_HIS_TREATMENT_BED_ROOM_1>())
                        .Where(o => o.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU)
                        .GroupBy(o => o.TREATMENT_ID)
                        .Select(g => g.OrderByDescending(o => o.ADD_TIME).First())
                        .ToList();
                    Dictionary<long, HIS_TREATMENT> dicTreatment = KbttProcessor.GetTreatments(latest.Select(o => o.TREATMENT_ID).ToList()).ToDictionary(o => o.ID);

                    foreach (V_HIS_TREATMENT_BED_ROOM_1 br in latest)
                    {
                        HIS_TREATMENT t;
                        if (!dicTreatment.TryGetValue(br.TREATMENT_ID, out t)) continue;
                        long? arrival = KbttProcessor.GetArrivalTime(t);
                        if (!KbttProcessor.IsInDeclarableWindow(arrival)) continue;

                        KbttTreatmentADO row = new KbttTreatmentADO();
                        row.TreatmentId = t.ID;
                        row.PatientId = t.PATIENT_ID;
                        row.TreatmentCode = t.TREATMENT_CODE;
                        row.PatientCode = t.TDL_PATIENT_CODE;
                        row.PatientName = t.TDL_PATIENT_NAME;
                        row.DobStr = (t.TDL_PATIENT_IS_HAS_NOT_DAY_DOB == 1)
                            ? (t.TDL_PATIENT_DOB.ToString().Length >= 4 ? t.TDL_PATIENT_DOB.ToString().Substring(0, 4) : "")
                            : Inventec.Common.DateTime.Convert.TimeNumberToDateString(t.TDL_PATIENT_DOB);
                        row.GenderName = t.TDL_PATIENT_GENDER_NAME;
                        row.BedRoomName = br.BED_ROOM_NAME;
                        row.ArrivalTimeStr = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(arrival ?? 0);
                        row.KbttResult = t.KBTT_RESULT;
                        row.KbttTimeStr = t.KBTT_TIME.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeString(t.KBTT_TIME.Value) : "";
                        row.KbttUsername = t.KBTT_USERNAME;
                        row.KbttDesc = t.KBTT_DESC;
                        this.rows.Add(row);
                    }
                }
                this.rows = this.rows.OrderBy(o => o.KbttResult == 1 ? 1 : 0).ThenBy(o => o.BedRoomName).ThenBy(o => o.PatientName).ToList();
                gridControl.DataSource = null;
                gridControl.DataSource = this.rows;
                WaitingManager.Hide();
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                if (!btnSend.Enabled) return;
                gridView.PostEditor();
                gridView.CloseEditor();
                List<KbttTreatmentADO> selected = this.rows.Where(o => o.IsCheck && o.CanCheck).ToList();
                if (selected.Count == 0)
                {
                    XtraMessageBox.Show("Chưa chọn hồ sơ nào. Tích các hồ sơ chưa gửi hoặc gửi lỗi để gửi khai báo.", "Thông báo");
                    return;
                }
                WaitingManager.Show();
                List<KbttInputADO> inputs = selected.Select(o => new KbttInputADO(o.TreatmentId, o.BedRoomName)).ToList();
                List<KbttResultADO> results = KbttProcessor.Send(inputs);
                WaitingManager.Hide();
                KbttProcessor.ShowResult(this.ParentForm, results);
                LoadData();
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>Bấm ô tích thì đảo chọn; hồ sơ đã khai báo thành công không cho chọn.</summary>
        private void gridView_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            try
            {
                KbttTreatmentADO row = gridView.GetRow(e.RowHandle) as KbttTreatmentADO;
                if (row == null) return;
                if (e.Column == colTreatmentLink)
                {
                    OpenPatientUpdate(row);
                    return;
                }
                if (e.Column != colIsCheck || !row.CanCheck) return;
                row.IsCheck = !row.IsCheck;
                gridView.RefreshRow(e.RowHandle);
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
                if (e.Column != colStatus && e.Column != colKbttDesc) return;
                KbttTreatmentADO row = gridView.GetRow(e.RowHandle) as KbttTreatmentADO;
                if (row == null) return;
                if (row.KbttResult == 2) e.Appearance.ForeColor = Color.Red;
                else if (row.KbttResult == 1) e.Appearance.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>Cột "Hồ sơ điều trị": mở màn "Sửa thông tin bệnh nhân" (giống màn Hồ sơ điều trị) để bổ sung thông tin còn thiếu.</summary>
        private void repLink_OpenLink(object sender, DevExpress.XtraEditors.Controls.OpenLinkEventArgs e)
        {
            e.Handled = true;
            OpenPatientUpdate(gridView.GetFocusedRow() as KbttTreatmentADO);
        }

        private void OpenPatientUpdate(KbttTreatmentADO row)
        {
            try
            {
                if (row == null) return;
                Inventec.Desktop.Common.Modules.Module moduleData = GlobalVariables.currentModuleRaws.FirstOrDefault(o => o.ModuleLink == "HIS.Desktop.Plugins.PatientUpdate");
                if (moduleData == null || !moduleData.IsPlugin || moduleData.ExtensionInfo == null)
                {
                    XtraMessageBox.Show("Tài khoản chưa được phân quyền chức năng \"Sửa thông tin bệnh nhân\".", "Thông báo");
                    return;
                }
                Inventec.Desktop.Common.Modules.Module module = PluginInstance.GetModuleWithWorkingRoom(moduleData, this.currentModule.RoomId, this.currentModule.RoomTypeId);
                // Thứ tự tham số theo PatientUpdateBehavior: long đầu = PATIENT_ID, long sau = TREATMENT_ID
                List<object> listArgs = new List<object>();
                listArgs.Add(row.PatientId);
                listArgs.Add(row.TreatmentId);
                object instance = PluginInstance.GetPluginInstance(module, listArgs);
                Form frm = instance as Form;
                if (frm == null) return;
                frm.ShowDialog();
                LoadData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                btnSend_Click(null, null);
                return true;
            }
            if (keyData == Keys.F5)
            {
                LoadData();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
