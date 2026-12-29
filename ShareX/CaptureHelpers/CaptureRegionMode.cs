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

namespace ShareX
{
    /// <summary>How a region capture starts. Applies to that capture only and never changes the saved settings.</summary>
    public enum CaptureRegionMode
    {
        /// <summary>Follows the region capture settings.</summary>
        Default,
        /// <summary>Starts with the freehand region tool.</summary>
        Freehand,
        /// <summary>Selects several regions.</summary>
        MultiRegion,
        /// <summary>Detects windows and the controls inside them.</summary>
        WindowOrControl,
        /// <summary>Starts with the last region selected, so it can be moved and captured again.</summary>
        PanLastRegion
    }
}
