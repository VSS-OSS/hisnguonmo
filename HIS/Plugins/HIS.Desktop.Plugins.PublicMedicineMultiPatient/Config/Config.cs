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
using HIS.Desktop.LocalStorage.HisConfig;
using System;
using System.Collections.Generic;

namespace HIS.Desktop.Plugins.PublicMedicineMultiPatient.Config
{
    internal class Config
    {
        /// <summary>
        /// Number of day columns on one page of the disclosure form (shared with HIS.Desktop.Plugins.PublicMedicineByPhased)
        /// </summary>
        private const string CONFIG_KEY__PHIEU_CONG_KHAI_THUOC__DAY_SIZE = "HIS.PHIEU_CONG_KHAI_THUOC.DAY_SIZE";
        private const int DAY_SIZE_DEFAULT = 10;

        /// <summary>
        /// Viec 57972: 1 = print only medicines/materials of exp mests approved by the stock (EXECUTE or DONE); 0 = current behavior
        /// </summary>
        private const string CONFIG_KEY__ONLY_APPROVED_EXP_MEST = "HIS.Desktop.Plugins.PublicMedicine.OnlyApprovedExpMest";

        internal static int CongKhaiThuocDaySize = DAY_SIZE_DEFAULT;
        internal static bool IsOnlyApprovedExpMest;

        /// <summary>Exp mest statuses considered approved by the stock</summary>
        internal static List<long> ApprovedExpMestSttIds
        {
            get
            {
                return new List<long> { IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE };
            }
        }

        internal static void LoadConfig()
        {
            try
            {
                int daySize = HisConfigs.Get<int>(CONFIG_KEY__PHIEU_CONG_KHAI_THUOC__DAY_SIZE);
                CongKhaiThuocDaySize = daySize > 0 ? daySize : DAY_SIZE_DEFAULT;
                IsOnlyApprovedExpMest = HisConfigs.Get<string>(CONFIG_KEY__ONLY_APPROVED_EXP_MEST) == "1";
            }
            catch (Exception ex)
            {
                CongKhaiThuocDaySize = DAY_SIZE_DEFAULT;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
