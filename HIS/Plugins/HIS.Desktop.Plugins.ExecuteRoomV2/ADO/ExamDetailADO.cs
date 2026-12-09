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
namespace HIS.Desktop.Plugins.ExecuteRoomV2.ADO
{
    /// <summary>
    /// One line of the "Kham benh" tab: a caption and its value.
    /// </summary>
    public class ExamDetailADO
    {
        public string LABEL { get; set; }
        public string VALUE { get; set; }

        public ExamDetailADO() { }

        public ExamDetailADO(string label, string value)
        {
            this.LABEL = label;
            this.VALUE = value;
        }
    }
}
