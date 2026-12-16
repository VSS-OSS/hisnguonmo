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
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.Controls.Session;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ServiceReqList
{
    public partial class frmServiceReqList : HIS.Desktop.Utility.FormBase
    {
        private const string URI__DELETE_BLOOD_BAG_SERVICE = "api/HisServiceReq/DeleteBloodBagService";

        /// <summary>
        /// BVNTP: ten cac dong che pham (nhom BHYT Mau hoac Che pham mau) chua xoa cua y lenh xet nghiem,
        /// de hien menu chuot phai "Xoa dong mau". Tra ve null khi khong cau hinh tai khoan kho mau ngoai,
        /// y lenh khong phai xet nghiem hoac khong con dong che pham.
        /// Trang thai kho (hoan tra/huy), nguoi dung, thanh toan do may chu kiem tra khi bam.
        /// </summary>
        private string GetBloodLineNamesForMenu(ADO.ServiceReqADO row)
        {
            try
            {
                if (!HisConfigCFG.IsBloodBagExternalStock || row == null || row.ID <= 0
                    || row.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN)
                    return null;

                HisSereServFilter filter = new HisSereServFilter();
                filter.SERVICE_REQ_ID = row.ID;
                CommonParam param = new CommonParam();
                List<HIS_SERE_SERV> sereServs = new BackendAdapter(param).Get<List<HIS_SERE_SERV>>(RequestUriStore.HIS_SERE_SERV_GET, ApiConsumers.MosConsumer, filter, SessionManager.ActionLostToken, param);
                if (sereServs == null || sereServs.Count == 0)
                    return null;

                List<string> names = sereServs
                    .Where(o => o.IS_DELETE != 1
                        && o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__XN
                        && (o.TDL_HEIN_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__MAU
                            || o.TDL_HEIN_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__CPM))
                    .Select(o => o.TDL_SERVICE_NAME)
                    .Distinct()
                    .ToList();
                return names.Count > 0 ? String.Join(", ", names) : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return null;
            }
        }

        /// <summary>
        /// BVNTP: "Xoa dong mau" - bo dong che pham khoi y lenh tui sau khi kho mau hoan tra/huy, xet nghiem va ket qua giu nguyen
        /// </summary>
        private void Btn_XoaDongMau_ButtonClick()
        {
            try
            {
                if (gridViewServiceReq.FocusedRowHandle < 0)
                    return;
                var data = (ADO.ServiceReqADO)gridViewServiceReq.GetFocusedRow();
                if (data == null || data.ID <= 0)
                    return;

                string names = !String.IsNullOrEmpty(data.BloodLineNames) ? data.BloodLineNames : this.GetBloodLineNamesForMenu(data);
                if (String.IsNullOrEmpty(names))
                    return;

                string confirm = String.Format("Xóa dòng máu {0} khỏi y lệnh {1}? Các xét nghiệm và kết quả của túi giữ nguyên.", names, data.SERVICE_REQ_CODE);
                if (DevExpress.XtraEditors.XtraMessageBox.Show(confirm, Resources.ResourceMessage.ThongBao, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                bool success = false;
                WaitingManager.Show();
                CommonParam param = new CommonParam();
                HisServiceReqSDO sdo = new HisServiceReqSDO();
                sdo.Id = data.ID;
                sdo.RequestRoomId = this.currentModule.RoomId;
                success = new BackendAdapter(param).Post<bool>(URI__DELETE_BLOOD_BAG_SERVICE, ApiConsumers.MosConsumer, sdo, param);
                if (success)
                {
                    FillDataToGrid();
                }
                WaitingManager.Hide();
                MessageManager.Show(this, param, success);
                SessionManager.ProcessTokenLost(param);
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
