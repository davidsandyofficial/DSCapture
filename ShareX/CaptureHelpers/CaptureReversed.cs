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
using ShareX.ScreenCaptureLib;

namespace ShareX
{
    /// <summary>Captures the whole desktop or the active window with black and white swapped.</summary>
    public class CaptureReversed : CaptureBase
    {
        private readonly bool activeWindow;

        public CaptureReversed(bool activeWindow)
        {
            this.activeWindow = activeWindow;
        }

        protected override TaskMetadata Execute(TaskSettings taskSettings)
        {
            Screenshot screenshot = TaskHelpers.GetScreenshot(taskSettings);
            TaskMetadata metadata = activeWindow ? CreateMetadata() : CreateMetadata(CaptureHelpers.GetScreenBounds());
            metadata.Image = activeWindow ? screenshot.CaptureActiveWindow() : screenshot.CaptureFullscreen();

            if (metadata.Image != null)
            {
                Screenshot.SwapBlackAndWhite(metadata.Image);
            }

            return metadata;
        }
    }
}
