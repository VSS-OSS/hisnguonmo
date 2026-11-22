using System;
using System.Collections.Generic;
using System.Linq;
using Inventec.Common.Logging;
using Inventec.Common.Mapper;
using LIS.Desktop.Plugins.SampleInfo.ADO;
using LIS.EFMODEL.DataModels;

namespace LIS.Desktop.Plugins.SampleInfo
{
    internal static class TubeGroupingProcessor
    {
        internal const string WARNING_PREFIX = "Chưa khai loại mẫu: ";

        internal static TubeBuildResult Build(List<LIS_SAMPLE_SERVICE> services, Dictionary<string, string> hisSampleTypeCodeByServiceCode, List<LIS_SAMPLE_TYPE> sampleTypes, Func<long, LIS_SAMPLE_TYPE> sampleTypeById, List<TubeResultADO> existingTubes, Dictionary<string, long> manualSampleTypeByServiceCode, long? requestedMainSampleTypeId, bool isScanMode, Dictionary<long, bool> previousPrintState)
        {
            TubeBuildResult tubeBuildResult = new TubeBuildResult();
            List<LIS_SAMPLE_SERVICE> activeServices = GetActiveServices(services);
            if (activeServices.Count == 0)
            {
                return tubeBuildResult;
            }
            List<LIS_SAMPLE_TYPE> list = sampleTypes ?? new List<LIS_SAMPLE_TYPE>();
            List<LIS_SAMPLE_TYPE> list2 = list.Where((LIS_SAMPLE_TYPE o) => o != null && o.IS_ACTIVE == 1).ToList();
            Dictionary<string, TubeResultADO> tubeByServiceCode = new Dictionary<string, TubeResultADO>();
            TubeResultADO tubeResultADO = null;
            if (existingTubes != null)
            {
                foreach (TubeResultADO existingTube in existingTubes)
                {
                    if (existingTube == null)
                    {
                        continue;
                    }
                    if (existingTube.IsMain && tubeResultADO == null)
                    {
                        tubeResultADO = existingTube;
                    }
                    if (existingTube.ServiceCodes == null)
                    {
                        continue;
                    }
                    foreach (string serviceCode in existingTube.ServiceCodes)
                    {
                        if (!string.IsNullOrWhiteSpace(serviceCode) && !tubeByServiceCode.ContainsKey(serviceCode))
                        {
                            tubeByServiceCode.Add(serviceCode, existingTube);
                        }
                    }
                }
            }
            List<long> list3 = new List<long>();
            Dictionary<long, List<LIS_SAMPLE_SERVICE>> dictionary = new Dictionary<long, List<LIS_SAMPLE_SERVICE>>();
            List<LIS_SAMPLE_SERVICE> list4 = new List<LIS_SAMPLE_SERVICE>();
            foreach (LIS_SAMPLE_SERVICE item in activeServices)
            {
                long? num = null;
                long manualId;
                if (tubeByServiceCode.TryGetValue(item.SERVICE_CODE, out var value) && value.SampleTypeId > 0)
                {
                    num = value.SampleTypeId;
                }
                else if (manualSampleTypeByServiceCode != null && manualSampleTypeByServiceCode.TryGetValue(item.SERVICE_CODE, out manualId) && manualId > 0 && list2.Any((LIS_SAMPLE_TYPE o) => o.ID == manualId))
                {
                    num = manualId;
                }
                else
                {
                    string value2 = null;
                    hisSampleTypeCodeByServiceCode?.TryGetValue(item.SERVICE_CODE, out value2);
                    LIS_SAMPLE_TYPE lIS_SAMPLE_TYPE = FindSampleTypeByCode(list2, value2);
                    if (lIS_SAMPLE_TYPE != null)
                    {
                        num = lIS_SAMPLE_TYPE.ID;
                    }
                }
                if (num.HasValue)
                {
                    AddToGroup(dictionary, list3, num.Value, item);
                }
                else
                {
                    list4.Add(item);
                }
            }
            long? mainSampleTypeId = null;
            if (tubeResultADO != null && tubeResultADO.SampleTypeId > 0)
            {
                mainSampleTypeId = tubeResultADO.SampleTypeId;
            }
            else if (requestedMainSampleTypeId.HasValue && requestedMainSampleTypeId.Value > 0)
            {
                mainSampleTypeId = requestedMainSampleTypeId;
            }
            else if (list3.Count > 0)
            {
                mainSampleTypeId = list3[0];
            }
            tubeBuildResult.MainSampleTypeId = mainSampleTypeId;
            if (isScanMode && mainSampleTypeId.HasValue && list4.Count > 0)
            {
                foreach (LIS_SAMPLE_SERVICE item2 in list4)
                {
                    AddToGroup(dictionary, list3, mainSampleTypeId.Value, item2);
                }
                list4.Clear();
            }
            if (tubeResultADO != null && mainSampleTypeId.HasValue && list3.Contains(mainSampleTypeId.Value))
            {
                list3.Remove(mainSampleTypeId.Value);
                list3.Insert(0, mainSampleTypeId.Value);
            }
            foreach (long typeId in list3)
            {
                List<LIS_SAMPLE_SERVICE> source = dictionary[typeId];
                LIS_SAMPLE_TYPE lIS_SAMPLE_TYPE2 = FindSampleTypeById(list, sampleTypeById, typeId);
                TubeRowADO tubeRowADO = new TubeRowADO();
                tubeRowADO.SampleTypeId = typeId;
                tubeRowADO.SampleTypeCode = lIS_SAMPLE_TYPE2?.SAMPLE_TYPE_CODE;
                tubeRowADO.SampleTypeName = lIS_SAMPLE_TYPE2?.SAMPLE_TYPE_NAME;
                tubeRowADO.TubeTypeName = lIS_SAMPLE_TYPE2?.TUBE_TYPE_NAME;
                tubeRowADO.TubeText = GetTubeText(lIS_SAMPLE_TYPE2);
                tubeRowADO.ServiceCodes = source.Select((LIS_SAMPLE_SERVICE o) => o.SERVICE_CODE).ToList();
                tubeRowADO.ServiceNames = string.Join(", ", source.Select((LIS_SAMPLE_SERVICE o) => o.SERVICE_NAME ?? o.SERVICE_CODE));
                tubeRowADO.IsMain = mainSampleTypeId.HasValue && typeId == mainSampleTypeId.Value;
                tubeRowADO.IsPrint = previousPrintState == null || !previousPrintState.TryGetValue(typeId, out var value3) || value3;
                tubeRowADO.Barcode = (existingTubes?.FirstOrDefault((TubeResultADO o) => o != null && o.SampleTypeId == typeId && !string.IsNullOrWhiteSpace(o.Barcode)))?.Barcode;
                if (source.Any((LIS_SAMPLE_SERVICE o) => !tubeByServiceCode.ContainsKey(o.SERVICE_CODE)))
                {
                    tubeBuildResult.HasServiceWithoutTube = true;
                }
                tubeBuildResult.Rows.Add(tubeRowADO);
            }
            foreach (LIS_SAMPLE_SERVICE item3 in list4)
            {
                TubeRowADO tubeRowADO2 = new TubeRowADO();
                tubeRowADO2.IsWarning = true;
                tubeRowADO2.IsPrint = false;
                tubeRowADO2.SampleTypeId = null;
                tubeRowADO2.ServiceCodes = new List<string> { item3.SERVICE_CODE };
                tubeRowADO2.ServiceNames = "Chưa khai loại mẫu: " + (item3.SERVICE_NAME ?? item3.SERVICE_CODE);
                tubeBuildResult.Rows.Add(tubeRowADO2);
            }
            return tubeBuildResult;
        }

        internal static List<TubeGroupInputADO> BuildGroupInputs(TubeBuildResult build)
        {
            List<TubeGroupInputADO> list = new List<TubeGroupInputADO>();
            if (build == null)
            {
                return list;
            }
            foreach (TubeRowADO item in build.Rows.Where((TubeRowADO o) => !o.IsWarning && o.SampleTypeId.HasValue))
            {
                TubeGroupInputADO tubeGroupInputADO = new TubeGroupInputADO();
                tubeGroupInputADO.SampleTypeId = item.SampleTypeId.Value;
                tubeGroupInputADO.ServiceCodes = item.ServiceCodes.ToList();
                list.Add(tubeGroupInputADO);
            }
            return list;
        }

        internal static V_LIS_SAMPLE BuildTubeLabelSample(V_LIS_SAMPLE source, TubeRowADO tube)
        {
            V_LIS_SAMPLE v_LIS_SAMPLE = new V_LIS_SAMPLE();
            if (source != null)
            {
                DataObjectMapper.Map<V_LIS_SAMPLE>(v_LIS_SAMPLE, source);
            }
            if (tube != null)
            {
                if (!string.IsNullOrWhiteSpace(tube.Barcode))
                {
                    v_LIS_SAMPLE.BARCODE = tube.Barcode;
                }
                v_LIS_SAMPLE.SAMPLE_TYPE_ID = tube.SampleTypeId;
                v_LIS_SAMPLE.SAMPLE_TYPE_CODE = tube.SampleTypeCode;
                v_LIS_SAMPLE.SAMPLE_TYPE_NAME = tube.SampleTypeName;
                v_LIS_SAMPLE.TUBE_TYPE_NAME = tube.TubeTypeName;
            }
            return v_LIS_SAMPLE;
        }

        internal static List<V_LIS_SAMPLE_SERVICE> FilterServicesForTube(List<V_LIS_SAMPLE_SERVICE> sampleServices, TubeRowADO tube)
        {
            List<V_LIS_SAMPLE_SERVICE> list = new List<V_LIS_SAMPLE_SERVICE>();
            if (sampleServices == null || tube == null || tube.ServiceCodes == null)
            {
                return list;
            }
            HashSet<string> hashSet = new HashSet<string>(tube.ServiceCodes.Where((string o) => !string.IsNullOrWhiteSpace(o)));
            foreach (V_LIS_SAMPLE_SERVICE sampleService in sampleServices)
            {
                if (sampleService != null && !string.IsNullOrWhiteSpace(sampleService.SERVICE_CODE) && hashSet.Contains(sampleService.SERVICE_CODE))
                {
                    V_LIS_SAMPLE_SERVICE v_LIS_SAMPLE_SERVICE = new V_LIS_SAMPLE_SERVICE();
                    DataObjectMapper.Map<V_LIS_SAMPLE_SERVICE>(v_LIS_SAMPLE_SERVICE, sampleService);
                    if (!string.IsNullOrWhiteSpace(tube.Barcode))
                    {
                        v_LIS_SAMPLE_SERVICE.BARCODE = tube.Barcode;
                    }
                    list.Add(v_LIS_SAMPLE_SERVICE);
                }
            }
            return list;
        }

        internal static string GetTubeText(LIS_SAMPLE_TYPE type)
        {
            if (type == null || string.IsNullOrEmpty(type.TUBE_TYPE_NAME))
            {
                return null;
            }
            return type.TUBE_TYPE_NAME + ": " + type.AMOUNT;
        }

        internal static LIS_SAMPLE_TYPE FindSampleTypeByCode(List<LIS_SAMPLE_TYPE> sampleTypes, string code)
        {
            if (sampleTypes == null || string.IsNullOrWhiteSpace(code))
            {
                return null;
            }
            string key = code.Trim();
            return sampleTypes.FirstOrDefault((LIS_SAMPLE_TYPE o) => o != null && !string.IsNullOrWhiteSpace(o.SAMPLE_TYPE_CODE) && string.Equals(o.SAMPLE_TYPE_CODE.Trim(), key, StringComparison.OrdinalIgnoreCase));
        }

        private static LIS_SAMPLE_TYPE FindSampleTypeById(List<LIS_SAMPLE_TYPE> sampleTypes, Func<long, LIS_SAMPLE_TYPE> sampleTypeById, long id)
        {
            LIS_SAMPLE_TYPE lIS_SAMPLE_TYPE = sampleTypes?.FirstOrDefault((LIS_SAMPLE_TYPE o) => o != null && o.ID == id);
            if (lIS_SAMPLE_TYPE == null && sampleTypeById != null)
            {
                try
                {
                    lIS_SAMPLE_TYPE = sampleTypeById(id);
                }
                catch (Exception ex)
                {
                    LogSystem.Warn(ex);
                }
            }
            return lIS_SAMPLE_TYPE;
        }

        private static List<LIS_SAMPLE_SERVICE> GetActiveServices(List<LIS_SAMPLE_SERVICE> services)
        {
            List<LIS_SAMPLE_SERVICE> list = new List<LIS_SAMPLE_SERVICE>();
            if (services == null)
            {
                return list;
            }
            HashSet<string> hashSet = new HashSet<string>();
            IOrderedEnumerable<LIS_SAMPLE_SERVICE> orderedEnumerable = from o in services
                where o != null && !string.IsNullOrWhiteSpace(o.SERVICE_CODE) && o.IS_ACTIVE != 0 && o.IS_DELETE != 1 && o.IS_NO_EXECUTE != 1
                orderby (!o.SERVICE_NUM_ORDER.HasValue) ? 1 : 0, o.SERVICE_NUM_ORDER, o.ID
                select o;
            foreach (LIS_SAMPLE_SERVICE item in orderedEnumerable)
            {
                if (hashSet.Add(item.SERVICE_CODE))
                {
                    list.Add(item);
                }
            }
            return list;
        }

        private static void AddToGroup(Dictionary<long, List<LIS_SAMPLE_SERVICE>> groups, List<long> groupOrder, long sampleTypeId, LIS_SAMPLE_SERVICE service)
        {
            if (!groups.TryGetValue(sampleTypeId, out var value))
            {
                value = new List<LIS_SAMPLE_SERVICE>();
                groups.Add(sampleTypeId, value);
                groupOrder.Add(sampleTypeId);
            }
            value.Add(service);
        }
    }
}
