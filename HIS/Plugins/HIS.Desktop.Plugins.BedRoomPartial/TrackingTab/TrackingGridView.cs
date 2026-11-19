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
using DevExpress.XtraGrid.Views.Grid;

namespace HIS.Desktop.Plugins.BedRoomPartial.TrackingTab
{
    /// <summary>
    /// Task 57970: grid view of the "Tờ điều trị" tab.
    /// DevExpress 15.2 turns pixel scrolling off as soon as the CalcRowHeight event is handled
    /// (GridView.CheckIsPixelScrolling asks IsAllowPixelScrollingAutoRowHeight, which returns false), so the
    /// view scrolled by whole rows even with OptionsBehavior.AllowPixelScrolling = True. Rows of the sheet grid
    /// all have their own height (CalcRowHeight), pixel scrolling is allowed again here.
    /// </summary>
    public class TrackingGridView : GridView
    {
        public TrackingGridView()
            : base()
        {
        }

        protected override bool IsAllowPixelScrollingAutoRowHeight
        {
            get { return true; }
        }
    }
}
