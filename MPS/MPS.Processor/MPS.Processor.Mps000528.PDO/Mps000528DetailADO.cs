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
using System;

namespace MPS.Processor.Mps000528.PDO
{
    public class Mps000528DetailADO
    {
        public int STT { get; set; }
        public bool IS_MATERIAL { get; set; }
        public string KIND_NAME { get; set; }
        public string TYPE_CODE { get; set; }
        public string TYPE_NAME { get; set; }
        public string SERVICE_UNIT_NAME { get; set; }
        public string CONCENTRA { get; set; }
        public string PACKING_TYPE_NAME { get; set; }
        public decimal AMOUNT { get; set; }
        public string IMP_UNIT_NAME { get; set; }
        public decimal? IMP_UNIT_AMOUNT { get; set; }
        public decimal? IMP_PRICE { get; set; }
        public decimal? IMP_VAT_RATIO { get; set; }

        public string PACKING
        {
            get { return !string.IsNullOrWhiteSpace(PACKING_TYPE_NAME) ? PACKING_TYPE_NAME : CONCENTRA; }
        }

        public string AMOUNT_DISPLAY
        {
            get
            {
                if (IMP_UNIT_AMOUNT.HasValue && !string.IsNullOrWhiteSpace(IMP_UNIT_NAME))
                {
                    return IMP_UNIT_AMOUNT.Value.ToString("#,##0.####") + " " + IMP_UNIT_NAME + " (" + AMOUNT.ToString("#,##0.####") + " " + SERVICE_UNIT_NAME + ")";
                }
                return AMOUNT.ToString("#,##0.####") + " " + SERVICE_UNIT_NAME;
            }
        }

        public decimal? VAT_PERCENT
        {
            get { return IMP_VAT_RATIO.HasValue ? IMP_VAT_RATIO.Value * 100 : (decimal?)null; }
        }

        public decimal TOTAL_PRICE
        {
            get { return Math.Round(AMOUNT * IMP_PRICE.GetValueOrDefault(), 4); }
        }

        public decimal VAT_PRICE
        {
            get { return Math.Round(TOTAL_PRICE * IMP_VAT_RATIO.GetValueOrDefault(), 4); }
        }

        public decimal TOTAL_PRICE_WITH_VAT
        {
            get { return TOTAL_PRICE + VAT_PRICE; }
        }
    }
}
