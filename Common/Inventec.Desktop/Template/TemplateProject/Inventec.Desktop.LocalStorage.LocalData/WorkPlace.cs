using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventec.Desktop.LocalStorage.LocalData
{
    public class WorkPlace
    {
        private static MOS.SDO.WorkPlaceSDO workPlaceSDO;
        public static MOS.SDO.WorkPlaceSDO WorkPlaceSDO
        {
            get
            {
                if (workPlaceSDO == null)
                {
                    workPlaceSDO = new MOS.SDO.WorkPlaceSDO();
                }
                return workPlaceSDO;
            }
            set
            {
                workPlaceSDO = value;
            }
        }

        public static string GetRoomName()
        {
            string roomNameParam = "";
            try
            {
                roomNameParam = (WorkPlaceSDO == null ? "" : WorkPlaceSDO.RoomName);
            }
            catch (Exception)
            {
            }
            return roomNameParam;
        }

        public static long GetDepartmentId()
        {
            long departmentIdParam = 0;
            try
            {
                departmentIdParam = (WorkPlaceSDO == null ? 0 : (WorkPlaceSDO.DepartmentId ?? 0));
            }
            catch (Exception)
            {
            }
            return departmentIdParam;
        }

        public static string GetDepartmentName()
        {
            string departmentNameParam = "";
            try
            {
                departmentNameParam = (WorkPlaceSDO == null ? "" : (WorkPlaceSDO.DepartmentName ?? ""));
            }
            catch (Exception)
            {
            }
            return departmentNameParam;
        }

        public static long GetRoomId()
        {
            long roomIdParam = 0;
            try
            {
                roomIdParam = (WorkPlaceSDO == null ? 0 : (WorkPlaceSDO.RoomId ?? 0));
            }
            catch (Exception)
            {
            }
            return roomIdParam;
        }

        //Lay loai room
        public static long GetRoomTypeId()
        {
            long romTypeIdParam = 0;
            try
            {
                romTypeIdParam = (WorkPlaceSDO == null ? 0 : (WorkPlaceSDO.RoomTypeId ?? 0));
            }
            catch (Exception)
            {
            }
            return romTypeIdParam;
        }
    }
}
