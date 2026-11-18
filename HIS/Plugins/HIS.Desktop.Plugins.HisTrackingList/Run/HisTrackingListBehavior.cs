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
using Inventec.Core;
using HIS.Desktop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIS.Desktop.Plugins.HisTrackingList;
using Inventec.Desktop.Core.Actions;
using Inventec.Desktop.Core;
using Inventec.Desktop.Core.Tools;
using System.Windows.Forms;
using MOS.SDO;
using HIS.Desktop.Plugins.HisTrackingList.Run;
using MOS.EFMODEL.DataModels;
using MOS.Filter;

namespace HIS.Desktop.Plugins.HisTrackingList.Run
{
    public sealed class HisTrackingListBehavior : Tool<IDesktopToolContext>, IHisTrackingList
    {
        object[] entity;
        Inventec.Desktop.Common.Modules.Module currentModule;
        long treatmentId = 0;
        HIS_DHST currentDhst;
        HisTreatmentBedRoomLViewFilter dataTransferTreatmentBedRoomFilter;
        bool isViewOnly;
        /// <summary>Task 57970: sheet ticked when the list opens (arg V_HIS_TRACKING)</summary>
        V_HIS_TRACKING selectedTracking;
        /// <summary>
        /// Task 57970: sheet ticked and printed right away - the template chooser opens as soon as the print data is loaded
        /// (arg List&lt;V_HIS_TRACKING&gt; with one item, "In" button of the "Tờ điều trị" tab of BedRoomPartial)
        /// </summary>
        V_HIS_TRACKING printTracking;

        public HisTrackingListBehavior()
            : base()
        {
        }

        public HisTrackingListBehavior(CommonParam param, object[] filter)
            : base()
        {
            this.entity = filter;
        }

        object IHisTrackingList.Run()
        {
            object result = null;
            try
            {
                if (entity != null && entity.Count() > 0)
                {
                    foreach (var item in entity)
                    {
                        if (item is Inventec.Desktop.Common.Modules.Module)
                        {
                            currentModule = (Inventec.Desktop.Common.Modules.Module)item;
                        }
                        else if (item is long)
                        {
                            treatmentId = (long)item;
                        }
                        else if (item is HIS_DHST)
                        {
                            currentDhst = (HIS_DHST)item;
                        }
                        else if (item is HisTreatmentBedRoomLViewFilter)
                        {
                            dataTransferTreatmentBedRoomFilter = (HisTreatmentBedRoomLViewFilter)item;
                        }
                        else if (item is bool)
                        {
                            isViewOnly = (bool)item;
                        }
                        else if (item is V_HIS_TRACKING)
                        {
                            selectedTracking = (V_HIS_TRACKING)item;
                        }
                        else if (item is List<V_HIS_TRACKING>)
                        {
                            printTracking = ((List<V_HIS_TRACKING>)item).FirstOrDefault();
                        }
                    }
                    if (currentModule != null && treatmentId > 0 && isViewOnly)
                    {
                        //Read only treatment sheet view embedded in another module (tab "DS tờ điều trị" of TrackingCreate)
                        result = new HIS.Desktop.Plugins.HisTrackingList.TrackingView.UcTrackingListView(currentModule, treatmentId);
                    }
                    else if (currentModule != null && treatmentId > 0 && currentDhst != null)
                    {
                        result = new frmHisTrackingList(currentModule, treatmentId, currentDhst, dataTransferTreatmentBedRoomFilter);
                    }
                    else if (currentModule != null && treatmentId > 0)
                    {
                        frmHisTrackingList form = new frmHisTrackingList(currentModule, treatmentId, dataTransferTreatmentBedRoomFilter);
                        if (printTracking != null && printTracking.TREATMENT_ID == treatmentId)
                            form.SetSelectedTracking(printTracking.ID, true);
                        else if (selectedTracking != null && selectedTracking.TREATMENT_ID == treatmentId)
                            form.SetSelectedTracking(selectedTracking.ID, false);
                        result = form;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
