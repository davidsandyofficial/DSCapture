#region License Information (GPL v3)

/*
    ShareX - A program that allows you to take screenshots and share any file type
    Copyright (c) 2007-2026 ShareX Team
    DSCapture additions: Copyright (c) 2026 David Sandy <https://davidsandyofficial.com/>, see NOTICE.md

    This program is free software; you can redistribute it and/or
    modify it under the terms of the GNU General Public License
    as published by the Free Software Foundation; either version 2
    of the License, or (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program; if not, write to the Free Software
    Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.

    Optionally you can also view the license at <http://www.gnu.org/licenses/>.
*/

#endregion License Information (GPL v3)

using Avalonia;
using Avalonia.Controls;
using ShareX.HelpersLib;
using System.Collections.Generic;

namespace ShareX
{
    /// <summary>
    /// The default hotkeys use Ctrl + Shift + letter as global hotkeys, which Windows never passes on to a window. The
    /// editors and the history window use some of the same keys, for example for "Save as", so those keys are released
    /// while one of these windows is active. Hotkeys that the user set are never released.
    /// </summary>
    public static class HotkeyFocusGuard
    {
        // Default Ctrl + Shift shortcuts of each window's assembly that are also default global hotkeys.
        private static readonly Dictionary<string, InputKey[]> windowKeys = new()
        {
            ["ShareX.ImageEditor"] = [InputKey.C, InputKey.F, InputKey.P, InputKey.S],
            ["ShareX.PhotoEditor"] = [InputKey.B, InputKey.C, InputKey.F, InputKey.G, InputKey.P, InputKey.S, InputKey.V],
            ["ShareX.PixelEditor"] = [InputKey.C, InputKey.P, InputKey.S, InputKey.V, InputKey.W],
            ["ShareX.HistoryLib"] = [InputKey.C]
        };

        private static HotkeyManager hotkeyManager;
        private static WindowBase activeWindow;

        public static void Initialize(HotkeyManager manager)
        {
            if (hotkeyManager == null)
            {
                WindowBase.IsActiveProperty.Changed.AddClassHandler<WindowBase>((window, _) => OnActiveChanged(window));
            }

            hotkeyManager = manager;
        }

        private static void OnActiveChanged(WindowBase window)
        {
            if (window.IsActive)
            {
                activeWindow = window;
            }
            else if (activeWindow == window)
            {
                activeWindow = null;
            }
            else
            {
                return;
            }

            string assemblyName = activeWindow?.GetType().Assembly.GetName().Name;
            hotkeyManager.ReleaseKeys(assemblyName != null && windowKeys.TryGetValue(assemblyName, out InputKey[] keys) ? keys : []);
        }
    }
}
