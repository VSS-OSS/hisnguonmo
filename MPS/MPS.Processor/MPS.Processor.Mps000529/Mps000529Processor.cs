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
using MPS.Processor.Mps000529.PDO;
using MPS.ProcessorBase.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MPS.Processor.Mps000529
{
    public class Mps000529Processor : AbstractProcessor
    {
        const string NO_SUPPLIER_NAME = "(Chưa chọn nhà cung cấp)";

        Mps000529PDO rdo;

        public Mps000529Processor(CommonParam param, PrintData printData)
            : base(param, printData)
        {
            rdo = (Mps000529PDO)rdoBase;
        }

        public override bool ProcessData()
        {
            bool result = false;
            try
            {
                Inventec.Common.FlexCellExport.ProcessSingleTag singleTag = new Inventec.Common.FlexCellExport.ProcessSingleTag();
                Inventec.Common.FlexCellExport.ProcessObjectTag objectTag = new Inventec.Common.FlexCellExport.ProcessObjectTag();

                List<Mps000529LineADO> lines = PrepareLines();
                List<Mps000529SupplierADO> suppliers = BuildSuppliers(lines);
                SetSingleKeyPlus(lines);

                store.ReadTemplate(System.IO.Path.GetFullPath(fileName));
                singleTag.ProcessData(store, singleValueDictionary);
                objectTag.AddObjectData(store, "Suppliers", suppliers);
                objectTag.AddObjectData(store, "Lines", lines);
                objectTag.AddRelationship(store, "Suppliers", "Lines", "SUPPLIER_KEY", "SUPPLIER_KEY");
                result = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        List<Mps000529LineADO> PrepareLines()
        {
            List<Mps000529LineADO> lines = rdo.Lines != null ? rdo.Lines.Where(o => o != null).ToList() : new List<Mps000529LineADO>();
            foreach (var line in lines)
            {
                line.SUPPLIER_KEY = line.SUPPLIER_ID.GetValueOrDefault();
                if (!line.SUPPLIER_ID.HasValue)
                {
                    line.SUPPLIER_NAME = NO_SUPPLIER_NAME;
                }
            }

            lines = lines
                .OrderBy(o => o.SUPPLIER_KEY == 0 ? 1 : 0)
                .ThenBy(o => o.SUPPLIER_NAME)
                .ThenBy(o => o.IS_MATERIAL ? 1 : 0)
                .ThenBy(o => o.TYPE_NAME)
                .ToList();

            foreach (var group in lines.GroupBy(o => o.SUPPLIER_KEY))
            {
                int stt = 1;
                foreach (var line in group)
                {
                    line.STT = stt++;
                }
            }
            return lines;
        }

        List<Mps000529SupplierADO> BuildSuppliers(List<Mps000529LineADO> lines)
        {
            List<Mps000529SupplierADO> suppliers = new List<Mps000529SupplierADO>();
            int stt = 1;
            foreach (var group in lines.GroupBy(o => o.SUPPLIER_KEY))
            {
                Mps000529LineADO first = group.First();
                Mps000529SupplierADO supplier = new Mps000529SupplierADO();
                supplier.SUPPLIER_KEY = group.Key;
                supplier.STT = stt++;
                supplier.SUPPLIER_CODE = first.SUPPLIER_CODE;
                supplier.SUPPLIER_NAME = first.SUPPLIER_NAME;
                supplier.LINE_COUNT = group.Count();
                supplier.SUM_TOTAL_PRICE = group.Sum(o => o.TOTAL_PRICE);
                supplier.SUM_VAT_PRICE = group.Sum(o => o.VAT_PRICE);
                supplier.SUM_TOTAL_PRICE_WITH_VAT = group.Sum(o => o.TOTAL_PRICE_WITH_VAT);
                suppliers.Add(supplier);
            }
            return suppliers;
        }

        void SetSingleKeyPlus(List<Mps000529LineADO> lines)
        {
            try
            {
                V_HIS_ANTICIPATE anticipate = rdo.Anticipate;
                if (anticipate != null)
                {
                    SetSingleKey(new KeyValue(Mps000529ExtendSingleKey.SUPPLY_PERIOD_STR, PeriodToString(anticipate.SUPPLY_PERIOD)));
                    SetSingleKey(new KeyValue(Mps000529ExtendSingleKey.SUBMIT_TIME_STR, TimeToString(anticipate.SUBMIT_TIME)));
                    SetSingleKey(new KeyValue(Mps000529ExtendSingleKey.PHARMACY_CONFIRM_TIME_STR, TimeToString(anticipate.PHARMACY_CONFIRM_TIME)));
                    SetSingleKey(new KeyValue(Mps000529ExtendSingleKey.SUPPLY_APPROVE_TIME_STR, TimeToString(anticipate.SUPPLY_APPROVE_TIME)));
                    SetSingleKey(new KeyValue(Mps000529ExtendSingleKey.SUPPLY_APPROVE_DATE_SEPARATE_STR, DateSeparateString(anticipate.SUPPLY_APPROVE_TIME)));
                }

                decimal sumTotalPrice = lines.Sum(o => o.TOTAL_PRICE);
                decimal sumVatPrice = lines.Sum(o => o.VAT_PRICE);
                decimal sumTotalPriceWithVat = lines.Sum(o => o.TOTAL_PRICE_WITH_VAT);
                SetSingleKey(new KeyValue(Mps000529ExtendSingleKey.SUM_TOTAL_PRICE, sumTotalPrice));
                SetSingleKey(new KeyValue(Mps000529ExtendSingleKey.SUM_VAT_PRICE, sumVatPrice));
                SetSingleKey(new KeyValue(Mps000529ExtendSingleKey.SUM_TOTAL_PRICE_WITH_VAT, sumTotalPriceWithVat));
                SetSingleKey(new KeyValue(Mps000529ExtendSingleKey.SUM_TOTAL_PRICE_WITH_VAT_TEXT, MoneyToText(sumTotalPriceWithVat)));
                SetSingleKey(new KeyValue(Mps000529ExtendSingleKey.LINE_COUNT, lines.Count));
                SetSingleKey(new KeyValue(Mps000529ExtendSingleKey.SUPPLIER_COUNT, lines.Select(o => o.SUPPLIER_KEY).Distinct().Count()));

                AddObjectKeyIntoListkey(anticipate);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        internal static string MoneyToText(decimal money)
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

        /// <summary>SUPPLY_PERIOD (yyyyMMddHHmmss) -> "MM/yyyy"</summary>
        internal static string PeriodToString(long? period)
        {
            if (!period.HasValue || period.Value < 10000000000000)
            {
                return "";
            }
            string text = period.Value.ToString();
            return text.Substring(4, 2) + "/" + text.Substring(0, 4);
        }

        internal static string TimeToString(long? time)
        {
            return time.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeString(time.Value) : "";
        }

        internal static string DateSeparateString(long? time)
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
                if (rdo != null && rdo.Anticipate != null)
                {
                    result = "ANTICIPATE_CODE: " + rdo.Anticipate.ANTICIPATE_CODE;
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
