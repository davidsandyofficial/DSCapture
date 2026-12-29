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

using ShareX.HelpersLib;
using ShareX.Localization;
using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ShareX
{
    /// <summary>Asks for a size in pixels, resizes the active window to it and captures the window.</summary>
    public class CaptureActiveWindowCustomSize : CaptureBase
    {
        private const int MaximumLength = 16384;

        // Gives the window time to restore, resize and redraw.
        private const int WindowChangeDelay = 300;

        // The desktop and the taskbar can be the foreground window, but must never be resized.
        private static readonly string[] ShellWindowClasses = ["Progman", "WorkerW", "Shell_TrayWnd", "Shell_SecondaryTrayWnd"];

        private static Size lastSize = new Size(1280, 720);

        protected override TaskMetadata Execute(TaskSettings taskSettings)
        {
            return null;
        }

        protected override async Task<TaskMetadata> ExecuteAsync(TaskSettings taskSettings)
        {
            // The input window takes the focus, so remember the active window first.
            WindowInfo window = new WindowInfo(NativeMethods.GetForegroundWindow());

            if (!window.IsHandleCreated || Array.IndexOf(ShellWindowClasses, window.ClassName) >= 0 || !AskSize(out Size size))
            {
                return null;
            }

            if (window.IsMinimized || window.IsMaximized)
            {
                window.Restore();
                await Task.Delay(WindowChangeDelay);
            }

            // Windows includes invisible resize borders in the window size, but captures leave them out.
            Rectangle outerRectangle = NativeMethods.GetWindowRect(window.Handle);
            Rectangle visibleRectangle = window.Rectangle;
            Rectangle newRectangle = new Rectangle(0, 0,
                size.Width + Math.Max(0, outerRectangle.Width - visibleRectangle.Width),
                size.Height + Math.Max(0, outerRectangle.Height - visibleRectangle.Height));

            window.SetWindowPos(newRectangle, SetWindowPosFlags.SWP_NOMOVE | SetWindowPosFlags.SWP_NOZORDER);
            window.Activate();
            await Task.Delay(WindowChangeDelay);

            if (window.Rectangle.Size != size)
            {
                DebugHelper.WriteLine($"Window size is {window.Rectangle.Size} instead of the requested {size}.");
            }

            TaskMetadata metadata = new TaskMetadata();
            metadata.UpdateInfo(window);
            metadata.Image = TaskHelpers.GetScreenshot(taskSettings).CaptureWindow(window.Handle);
            return metadata;
        }

        /// <summary>Asks until the size is valid. Returns false when the input window is cancelled.</summary>
        private static bool AskSize(out Size size)
        {
            string text = $"{lastSize.Width} x {lastSize.Height}";

            while ((text = InputBoxWindowIntegration.Show(Strings.CaptureActiveWindowCustomSize_Title, text)) != null)
            {
                if (TryParseSize(text, out size))
                {
                    lastSize = size;
                    return true;
                }
            }

            size = Size.Empty;
            return false;
        }

        private static bool TryParseSize(string text, out Size size)
        {
            Match match = Regex.Match(text, @"^\s*([0-9]{1,5})\s*[xX×,; ]\s*([0-9]{1,5})\s*$");

            if (match.Success && int.TryParse(match.Groups[1].Value, out int width) && int.TryParse(match.Groups[2].Value, out int height) &&
                width is > 0 and <= MaximumLength && height is > 0 and <= MaximumLength)
            {
                size = new Size(width, height);
                return true;
            }

            size = Size.Empty;
            return false;
        }
    }
}
