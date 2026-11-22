using HIS.Desktop.ApiConsumer;
using HIS.Desktop.Common;
using HIS.Desktop.Controls.Session;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.LocalData;
using HIS.Desktop.Plugins.SampleCollectionRoom.ADO;
using HIS.Desktop.Plugins.SampleCollectionRoom.Config;
using HIS.Desktop.Utility;
using Inventec.Common.Adapter;
using Inventec.Common.Logging;
using Inventec.Common.Mapper;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using LIS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.SampleCollectionRoom
{
    public partial class SampleCollectionRoomUC : HIS.Desktop.Utility.UserControlBase
    {
        private const string URI_GET_TUBES = "api/LisSample/GetTubes";

        private const string MODULE_LINK_SAMPLE_INFO = "LIS.Desktop.Plugins.SampleInfo";

        private List<TubeResultADO> GetSampleTubes(long sampleId)
        {
            if (!LisConfigCFG.IsTubeBarcodeBySampleType || sampleId <= 0)
            {
                return null;
            }
            try
            {
                CommonParam commonParam = new CommonParam();
                TubeGetInputADO tubeGetInputADO = new TubeGetInputADO();
                tubeGetInputADO.SampleIds = new List<long> { sampleId };
                List<TubeResultADO> list = new BackendAdapter(commonParam).Post<List<TubeResultADO>>(URI_GET_TUBES, HIS.Desktop.ApiConsumer.ApiConsumers.LisConsumer, tubeGetInputADO, commonParam);
                if (list == null)
                {
                    LogSystem.Warn("SampleCollectionRoom.GetTubes tra ve null. SampleId=" + sampleId);
                    return null;
                }
                return list.Where((TubeResultADO o) => o != null && o.SampleId == sampleId).ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
        }

        private bool SampleHasTubes(long sampleId)
        {
            return GetSampleTubes(sampleId)?.Any((TubeResultADO o) => !string.IsNullOrWhiteSpace(o.Barcode)) ?? false;
        }

        private bool TryPrintBarcodeByTubes()
        {
            try
            {
                if (!LisConfigCFG.IsTubeBarcodeBySampleType)
                {
                    return false;
                }
                SampleListViewADO sampleListViewADO = rowSample ?? ((SampleListViewADO)gridViewSample.GetFocusedRow());
                if (sampleListViewADO == null || !SampleHasTubes(sampleListViewADO.ID))
                {
                    return false;
                }
                OpenSampleInfoForTubes(sampleListViewADO);
                return true;
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool IsSampleHasTubesAfterSampleInfo(SampleListViewADO row)
        {
            try
            {
                if (!LisConfigCFG.IsTubeBarcodeBySampleType || row == null)
                {
                    return false;
                }
                return SampleHasTubes(row.ID);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return false;
            }
        }

        private void OpenSampleInfoForTubes(SampleListViewADO row)
        {
            WaitingManager.Hide();
            Inventec.Desktop.Common.Modules.Module module = GlobalVariables.currentModuleRaws.Where((Inventec.Desktop.Common.Modules.Module o) => o.ModuleLink == MODULE_LINK_SAMPLE_INFO).FirstOrDefault();
            if (module == null)
            {
                throw new NullReferenceException("Not found module by ModuleLink = 'LIS.Desktop.Plugins.SampleInfo'");
            }
            if (!module.IsPlugin || module.ExtensionInfo == null)
            {
                throw new NullReferenceException("Module 'LIS.Desktop.Plugins.SampleInfo' is not plugins");
            }
            List<object> list = new List<object>();
            V_LIS_SAMPLE v_LIS_SAMPLE = new V_LIS_SAMPLE();
            DataObjectMapper.Map<V_LIS_SAMPLE>(v_LIS_SAMPLE, row);
            list.Add(v_LIS_SAMPLE);
            list.Add(PluginInstance.GetModuleWithWorkingRoom(module, currentModule.RoomId, currentModule.RoomTypeId));
            object pluginInstance = PluginInstance.GetPluginInstance(PluginInstance.GetModuleWithWorkingRoom(module, currentModule.RoomId, currentModule.RoomTypeId), list);
            if (pluginInstance == null)
            {
                throw new ArgumentNullException("moduleData is null");
            }
            ((Form)pluginInstance).ShowDialog();
            FillDataToGridControl();
            gridViewSample.RefreshData();
            WaitingManager.Hide();
        }
    }
}
