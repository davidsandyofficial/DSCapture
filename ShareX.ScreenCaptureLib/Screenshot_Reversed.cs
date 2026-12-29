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

using SkiaSharp;
using System;

namespace ShareX.ScreenCaptureLib
{
    public partial class Screenshot
    {
        /// <summary>
        /// Swaps pure black and pure white pixels in place and leaves every other color alone, so a dark window can be
        /// printed on white paper without inverting its pictures.
        /// </summary>
        public static unsafe void SwapBlackAndWhite(SKBitmap bitmap)
        {
            ArgumentNullException.ThrowIfNull(bitmap);

            if (bitmap.ColorType is not SKColorType.Bgra8888 and not SKColorType.Rgba8888)
            {
                throw new NotSupportedException($"Unsupported color type: {bitmap.ColorType}");
            }

            const uint colorMask = 0x00FFFFFF;
            byte* pixels = (byte*)bitmap.GetPixels();

            for (int y = 0; y < bitmap.Height; y++)
            {
                uint* row = (uint*)(pixels + (long)y * bitmap.RowBytes);

                for (int x = 0; x < bitmap.Width; x++)
                {
                    // Black and white are the same in both byte orders, and the alpha byte is always the highest one.
                    uint color = row[x] & colorMask;

                    if (color is 0 or colorMask)
                    {
                        row[x] ^= colorMask;
                    }
                }
            }

            bitmap.NotifyPixelsChanged();
        }
    }
}
