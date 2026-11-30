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
using MPS.ProcessorBase;

namespace MPS.Processor.Mps000529
{
    class Mps000529ExtendSingleKey : CommonKey
    {
        internal const string SUPPLY_PERIOD_STR = "SUPPLY_PERIOD_STR";
        internal const string SUBMIT_TIME_STR = "SUBMIT_TIME_STR";
        internal const string PHARMACY_CONFIRM_TIME_STR = "PHARMACY_CONFIRM_TIME_STR";
        internal const string SUPPLY_APPROVE_TIME_STR = "SUPPLY_APPROVE_TIME_STR";
        internal const string SUPPLY_APPROVE_DATE_SEPARATE_STR = "SUPPLY_APPROVE_DATE_SEPARATE_STR";
        internal const string SUM_TOTAL_PRICE = "SUM_TOTAL_PRICE";
        internal const string SUM_VAT_PRICE = "SUM_VAT_PRICE";
        internal const string SUM_TOTAL_PRICE_WITH_VAT = "SUM_TOTAL_PRICE_WITH_VAT";
        internal const string SUM_TOTAL_PRICE_WITH_VAT_TEXT = "SUM_TOTAL_PRICE_WITH_VAT_TEXT";
        internal const string LINE_COUNT = "LINE_COUNT";
        internal const string SUPPLIER_COUNT = "SUPPLIER_COUNT";
    }
}
