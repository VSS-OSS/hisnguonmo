using System;
using System.Collections.Generic;
using System.Linq;
using HIS.Desktop.Plugins.ConnectionTest.ADO;
using LIS.EFMODEL.DataModels;

namespace HIS.Desktop.Plugins.ConnectionTest
{
    internal static class TubeSampleTypeOrderProcessor
    {
        internal static List<TestLisResultADO> Order(List<TestLisResultADO> list, Dictionary<string, LIS_SAMPLE_TYPE> sampleTypeByServiceCode)
        {
            if (list == null || list.Count == 0 || sampleTypeByServiceCode == null)
            {
                return list;
            }
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            foreach (TestLisResultADO item in list)
            {
                if (item != null && item.IS_PARENT == 1 && !string.IsNullOrEmpty(item.CHILD_ID) && !dictionary.ContainsKey(item.CHILD_ID))
                {
                    dictionary.Add(item.CHILD_ID, item.SERVICE_CODE);
                }
            }
            List<long> list2 = new List<long>();
            int[] ranks = new int[list.Count];
            for (int i = 0; i < list.Count; i++)
            {
                TestLisResultADO testLisResultADO = list[i];
                ranks[i] = int.MaxValue;
                if (testLisResultADO == null)
                {
                    continue;
                }
                string value = null;
                if (testLisResultADO.IS_PARENT == 1)
                {
                    value = testLisResultADO.SERVICE_CODE;
                }
                else if (!string.IsNullOrEmpty(testLisResultADO.PARENT_ID))
                {
                    dictionary.TryGetValue(testLisResultADO.PARENT_ID, out value);
                }
                if (string.IsNullOrEmpty(value))
                {
                    value = testLisResultADO.SERVICE_CODE;
                }
                LIS_SAMPLE_TYPE value2 = null;
                if (!string.IsNullOrEmpty(value))
                {
                    sampleTypeByServiceCode.TryGetValue(value, out value2);
                }
                int num = int.MaxValue;
                if (value2 != null)
                {
                    int num2 = list2.IndexOf(value2.ID);
                    if (num2 < 0)
                    {
                        list2.Add(value2.ID);
                        num2 = list2.Count - 1;
                    }
                    num = num2;
                }
                ranks[i] = num;
                if (testLisResultADO.IS_PARENT == 1)
                {
                    testLisResultADO.TUBE_SAMPLE_TYPE_NAME = value2?.SAMPLE_TYPE_NAME;
                }
            }
            return (from index in (from num3 in Enumerable.Range(0, list.Count)
                    orderby ranks[num3]
                    select num3).ThenBy((int result) => result)
                select list[index]).ToList();
        }

        internal static Dictionary<string, LIS_SAMPLE_TYPE> BuildSampleTypeByServiceCode(IEnumerable<string> serviceCodes, Dictionary<string, string> hisSampleTypeCodeByServiceCode, List<LIS_SAMPLE_TYPE> sampleTypes)
        {
            Dictionary<string, LIS_SAMPLE_TYPE> dictionary = new Dictionary<string, LIS_SAMPLE_TYPE>();
            if (serviceCodes == null)
            {
                return dictionary;
            }
            foreach (string serviceCode in serviceCodes)
            {
                if (string.IsNullOrEmpty(serviceCode) || dictionary.ContainsKey(serviceCode))
                {
                    continue;
                }
                string value = null;
                hisSampleTypeCodeByServiceCode?.TryGetValue(serviceCode, out value);
                LIS_SAMPLE_TYPE value2 = null;
                if (!string.IsNullOrWhiteSpace(value) && sampleTypes != null)
                {
                    string key = value.Trim();
                    value2 = sampleTypes.FirstOrDefault((LIS_SAMPLE_TYPE o) => o != null && !string.IsNullOrWhiteSpace(o.SAMPLE_TYPE_CODE) && string.Equals(o.SAMPLE_TYPE_CODE.Trim(), key, StringComparison.OrdinalIgnoreCase));
                }
                dictionary.Add(serviceCode, value2);
            }
            return dictionary;
        }
    }
}
