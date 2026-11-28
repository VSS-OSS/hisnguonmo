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
using MOS.EFMODEL.DataModels;
using MPS.ProcessorBase.Core;
using System;
using System.Collections.Generic;

namespace MPS.Processor.Mps000529.PDO
{
    public class Mps000529PDO : RDOBase
    {
        public const string printTypeCode = "Mps000529";

        public V_HIS_ANTICIPATE Anticipate { get; set; }
        public List<Mps000529LineADO> Lines { get; set; }

        public Mps000529PDO(V_HIS_ANTICIPATE anticipate, List<Mps000529LineADO> lines)
        {
            try
            {
                this.Anticipate = anticipate;
                this.Lines = lines ?? new List<Mps000529LineADO>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
