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
using Inventec.Desktop.Core;
using Inventec.Desktop.Core.Actions;
using Inventec.Desktop.Core.Tools;

namespace HIS.Desktop.Plugins.ExecuteRoomV2
{
    [KeyboardAction("FindShortcut", "HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2.UCExecuteRoomV2", "FindShortcut", KeyStroke = XKeys.Control | XKeys.F)]
    [KeyboardAction("ExecuteShortcut", "HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2.UCExecuteRoomV2", "ExecuteShortcut", KeyStroke = XKeys.Control | XKeys.X)]
    [KeyboardAction("BordereauShortcut", "HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2.UCExecuteRoomV2", "BordereauShortcut", KeyStroke = XKeys.F5)]
    [KeyboardAction("CallShortcut", "HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2.UCExecuteRoomV2", "CallShortcut", KeyStroke = XKeys.F6)]
    [KeyboardAction("RecallShortcut", "HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2.UCExecuteRoomV2", "RecallShortcut", KeyStroke = XKeys.F7)]
    [KeyboardAction("FocusKeywordShortcut", "HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2.UCExecuteRoomV2", "FocusKeywordShortcut", KeyStroke = XKeys.F2)]
    [KeyboardAction("FocusPatientKeyShortcut", "HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2.UCExecuteRoomV2", "FocusPatientKeyShortcut", KeyStroke = XKeys.F8)]
    [ExtensionOf(typeof(DesktopToolExtensionPoint))]
    public sealed class KeyboardWorker : Tool<IDesktopToolContext>
    {
        public KeyboardWorker() : base() { }

        public override IActionSet Actions
        {
            get
            {
                return base.Actions;
            }
        }

        public override void Initialize()
        {
            base.Initialize();
        }
    }
}
