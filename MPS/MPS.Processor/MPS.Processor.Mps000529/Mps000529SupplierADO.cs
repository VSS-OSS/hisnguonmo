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
namespace MPS.Processor.Mps000529
{
    public class Mps000529SupplierADO
    {
        public long SUPPLIER_KEY { get; set; }
        public int STT { get; set; }
        public string SUPPLIER_CODE { get; set; }
        public string SUPPLIER_NAME { get; set; }
        public int LINE_COUNT { get; set; }
        public decimal SUM_TOTAL_PRICE { get; set; }
        public decimal SUM_VAT_PRICE { get; set; }
        public decimal SUM_TOTAL_PRICE_WITH_VAT { get; set; }
    }
}
