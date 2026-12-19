/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2026 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 */
using Inventec.Core;
using Inventec.Desktop.Core;
using Inventec.Desktop.Core.Tools;
using System;

namespace HIS.Desktop.Plugins.KhaiBaoLuuTruList.Run
{
    interface IKhaiBaoLuuTruList
    {
        object Run();
    }

    class KhaiBaoLuuTruListFactory
    {
        internal static IKhaiBaoLuuTruList MakeIKhaiBaoLuuTruList(CommonParam param, object[] args)
        {
            try
            {
                return new KhaiBaoLuuTruListBehavior(param, args);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }
    }

    public sealed class KhaiBaoLuuTruListBehavior : Tool<IDesktopToolContext>, IKhaiBaoLuuTruList
    {
        object[] entity;

        public KhaiBaoLuuTruListBehavior(CommonParam param, object[] filter)
            : base()
        {
            this.entity = filter;
        }

        object IKhaiBaoLuuTruList.Run()
        {
            try
            {
                Inventec.Desktop.Common.Modules.Module module = null;
                foreach (var item in entity)
                {
                    if (item is Inventec.Desktop.Common.Modules.Module)
                        module = (Inventec.Desktop.Common.Modules.Module)item;
                }
                return new UCKhaiBaoLuuTruList(module);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }
    }
}
