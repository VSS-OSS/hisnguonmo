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
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.HisConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Desktop.Plugins.PublicMedicineByPhased.Config
{
   internal class Config
    {
        private const string CONFIG_KEY__PATIENT_TYPE_CODE__BHYT = "MOS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.BHYT";//Doi tuong BHYT
        private const string CONFIG_KEY__PHIEU_CONG_KHAI_THUOC__DAY_SIZE = "HIS.PHIEU_CONG_KHAI_THUOC.DAY_SIZE";
        internal static long PatientTypeId__BHYT;
        /// <summary>Viec 57972: 1 = print only medicines of exp mests approved by the stock (EXECUTE or DONE); 0 = current behavior</summary>
        private const string CONFIG_KEY__ONLY_APPROVED_EXP_MEST = "HIS.Desktop.Plugins.PublicMedicine.OnlyApprovedExpMest";
        internal static int congKhaiThuoc_DaySize;
        internal static bool IsOnlyApprovedExpMest;

        /// <summary>Exp mest statuses considered approved by the stock</summary>
        internal static List<long> ApprovedExpMestSttIds
        {
            get { return new List<long> { IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE }; }
        }

        internal static void LoadConfig()
        {
            try
            {
                IsOnlyApprovedExpMest = HisConfigs.Get<string>(CONFIG_KEY__ONLY_APPROVED_EXP_MEST) == "1";
                PatientTypeId__BHYT = GetPatientTypeByCode(HisConfigs.Get<string>(CONFIG_KEY__PATIENT_TYPE_CODE__BHYT)).ID;
                congKhaiThuoc_DaySize = HisConfigs.Get<int>(CONFIG_KEY__PHIEU_CONG_KHAI_THUOC__DAY_SIZE) == 0 ? 10 : HisConfigs.Get<int>(CONFIG_KEY__PHIEU_CONG_KHAI_THUOC__DAY_SIZE);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        static MOS.EFMODEL.DataModels.HIS_PATIENT_TYPE GetPatientTypeByCode(string code)
        {
            MOS.EFMODEL.DataModels.HIS_PATIENT_TYPE result = new MOS.EFMODEL.DataModels.HIS_PATIENT_TYPE();
            try
            {
                result = BackendDataWorker.Get<MOS.EFMODEL.DataModels.HIS_PATIENT_TYPE>().FirstOrDefault(o => o.PATIENT_TYPE_CODE == code);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return result ?? new MOS.EFMODEL.DataModels.HIS_PATIENT_TYPE();
        }
    }
}
