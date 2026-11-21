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
namespace HIS.Desktop.Plugins.EnterKskInfomantionVer2.ADO
{
    public class KskClinicalDefaultRowADO
    {
        public bool IS_USED { get; set; }
        public string FIELD_NAME { get; set; }
        public string FIELD_CAPTION { get; set; }
        public string RESULT { get; set; }
        public string CONCLUDE { get; set; }
        public long? RANK_ID { get; set; }

        public bool HasValue
        {
            get
            {
                return !string.IsNullOrEmpty(RESULT) || !string.IsNullOrEmpty(CONCLUDE) || RANK_ID.HasValue;
            }
        }
    }
}
