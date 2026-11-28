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
using MOS.EFMODEL.DataModels;
using MPS.Processor.Mps000528.PDO;
using MPS.ProcessorBase.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MPS.Processor.Mps000528
{
    public class Mps000528Processor : AbstractProcessor
    {
        Mps000528PDO rdo;

        public Mps000528Processor(CommonParam param, PrintData printData)
            : base(param, printData)
        {
            rdo = (Mps000528PDO)rdoBase;
        }

        public override bool ProcessData()
        {
            bool result = false;
            try
            {
                Inventec.Common.FlexCellExport.ProcessSingleTag singleTag = new Inventec.Common.FlexCellExport.ProcessSingleTag();
                Inventec.Common.FlexCellExport.ProcessObjectTag objectTag = new Inventec.Common.FlexCellExport.ProcessObjectTag();

                List<Mps000528DetailADO> details = rdo.Details != null ? rdo.Details.Where(o => o != null).ToList() : new List<Mps000528DetailADO>();
                details = details.OrderBy(o => o.IS_MATERIAL ? 1 : 0).ThenBy(o => o.TYPE_NAME).ToList();
                int stt = 1;
                foreach (var detail in details)
                {
                    detail.STT = stt++;
                }

                SetSingleKeyPlus(details);
                store.ReadTemplate(System.IO.Path.GetFullPath(fileName));
                singleTag.ProcessData(store, singleValueDictionary);
                objectTag.AddObjectData(store, "Details", details);
                result = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        void SetSingleKeyPlus(List<Mps000528DetailADO> details)
        {
            try
            {
                V_HIS_SUPPLY_ORDER supplyOrder = rdo.SupplyOrder;
                if (supplyOrder != null)
                {
                    SetSingleKey(new KeyValue(Mps000528ExtendSingleKey.ORDER_TIME_STR, supplyOrder.ORDER_TIME.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeString(supplyOrder.ORDER_TIME.Value) : ""));
                    SetSingleKey(new KeyValue(Mps000528ExtendSingleKey.ORDER_DATE_SEPARATE_STR, DateSeparateString(supplyOrder.ORDER_TIME)));
                }

                decimal sumTotalPrice = details.Sum(o => o.TOTAL_PRICE);
                decimal sumVatPrice = details.Sum(o => o.VAT_PRICE);
                decimal sumTotalPriceWithVat = details.Sum(o => o.TOTAL_PRICE_WITH_VAT);
                SetSingleKey(new KeyValue(Mps000528ExtendSingleKey.SUM_TOTAL_PRICE, sumTotalPrice));
                SetSingleKey(new KeyValue(Mps000528ExtendSingleKey.SUM_VAT_PRICE, sumVatPrice));
                SetSingleKey(new KeyValue(Mps000528ExtendSingleKey.SUM_TOTAL_PRICE_WITH_VAT, sumTotalPriceWithVat));
                SetSingleKey(new KeyValue(Mps000528ExtendSingleKey.SUM_TOTAL_PRICE_WITH_VAT_TEXT, MoneyToText(sumTotalPriceWithVat)));
                SetSingleKey(new KeyValue(Mps000528ExtendSingleKey.LINE_COUNT, details.Count));

                AddObjectKeyIntoListkey(supplyOrder);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        static string MoneyToText(decimal money)
        {
            try
            {
                string number = string.Format("{0:0.####}", Inventec.Common.Number.Convert.NumberToNumberRoundMax4(Math.Round(money, 0)));
                return Inventec.Common.String.Convert.UppercaseFirst(Inventec.Common.String.Convert.CurrencyToVneseStringNoUpcase(number));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return "";
        }

        static string DateSeparateString(long? time)
        {
            if (!time.HasValue || time.Value < 10000000000000)
            {
                return "";
            }
            string text = time.Value.ToString();
            return "Ngày " + text.Substring(6, 2) + " tháng " + text.Substring(4, 2) + " năm " + text.Substring(0, 4);
        }

        public override string ProcessPrintLogData()
        {
            string result = "";
            try
            {
                if (rdo != null && rdo.SupplyOrder != null)
                {
                    result = "SUPPLY_ORDER_CODE: " + rdo.SupplyOrder.SUPPLY_ORDER_CODE;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
    }
}
