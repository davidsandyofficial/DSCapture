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
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ShareX
{
    /// <summary>
    /// Runs the command line switches -snap, -open, -scale and -save.
    /// A command line with a switch or option that is not supported does nothing, instead of doing something else.
    /// </summary>
    public static class CaptureCommandLine
    {
        private const int DefaultJpegQuality = 75;

        private static readonly string[] supportedSwitches = ["snap", "open", "scale", "save"];
        private static readonly string[] unsupportedSwitches = ["print", "colsubst", "quicksave", "initfrom", "dumpopts", "readopts", "defprn"];
        private static readonly string[] saveExtensions = [".png", ".jpg", ".jpeg", ".gif", ".bmp"];

        /// <summary>Whether these arguments capture the screen, so the main window must not come in front of it.</summary>
        public static bool IsCapture(string[] args)
        {
            return args.Any(x => x.Equals("-snap", StringComparison.OrdinalIgnoreCase) || x.StartsWith("-snap:", StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Returns false when the command line has none of these switches.</summary>
        public static async Task<bool> TryRunAsync(List<CLICommand> commands)
        {
            List<(string Name, string Options, string Parameter)> switches = commands.Where(x => x.IsCommand).Select(Split).ToList();

            if (!switches.Any(x => supportedSwitches.Contains(x.Name) || unsupportedSwitches.Contains(x.Name)))
            {
                return false;
            }

            try
            {
                await RunAsync(commands, switches);
            }
            catch (Exception e)
            {
                DebugHelper.WriteException(e, "Command line failed.");
            }

            return true;
        }

        private static (string Name, string Options, string Parameter) Split(CLICommand command)
        {
            int index = command.Command.IndexOfAny([':', ',']);
            return index < 0
                ? (command.Command.ToLowerInvariant(), "", command.Parameter)
                : (command.Command[..index].ToLowerInvariant(), command.Command[(index + 1)..], command.Parameter);
        }

        private static async Task RunAsync(List<CLICommand> commands, List<(string Name, string Options, string Parameter)> switches)
        {
            if (switches.FirstOrDefault(x => unsupportedSwitches.Contains(x.Name)).Name is string unsupported)
            {
                throw new NotSupportedException($"-{unsupported} is not supported.");
            }

            (string Name, string Options, string Parameter) Find(string name) => switches.FirstOrDefault(x => x.Name == name);

            var snap = Find("snap");
            var open = Find("open");
            var scale = Find("scale");
            var save = Find("save");

            // A file can also be given without -open.
            string openPath = open.Name == null
                ? commands.FirstOrDefault(x => !x.IsCommand)?.Command
                : string.IsNullOrEmpty(open.Options) ? open.Parameter : open.Options;

            if ((snap.Name == null) == string.IsNullOrEmpty(openPath))
            {
                throw new NotSupportedException("Use either -snap or -open with a file.");
            }

            if (save.Name == null)
            {
                if (scale.Name != null)
                {
                    throw new NotSupportedException("-scale needs -save.");
                }

                if (snap.Name == null)
                {
                    await TaskHelpers.ExecuteJob(HotkeyType.ImageEditor, GetFullPath(openPath));
                }
                else
                {
                    CreateCapture(snap.Options).Capture(TaskSettings.GetDefaultTaskSettings());
                }

                return;
            }

            // Check everything before capturing, so a mistake never leaves a half finished job.
            (string savePath, int quality) = ParseSave(save.Options, save.Parameter);
            double percent = scale.Name == null ? 100 : ParseScale(scale.Options);

            using SKBitmap image = snap.Name == null ? SkiaImageHelpers.LoadImage(GetFullPath(openPath)) : CaptureImage(snap.Options);

            if (image == null)
            {
                throw new InvalidOperationException("There is no image to save.");
            }

            if (percent == 100)
            {
                Save(image, savePath, quality);
            }
            else
            {
                SKImageInfo size = image.Info.WithSize(Math.Max(1, (int)Math.Round(image.Width * percent / 100)),
                    Math.Max(1, (int)Math.Round(image.Height * percent / 100)));
                using SKBitmap scaled = image.Resize(size, new SKSamplingOptions(SKCubicResampler.Mitchell)) ??
                    throw new InvalidOperationException("The image could not be scaled.");
                Save(scaled, savePath, quality);
            }
        }

        private static CaptureBase CreateCapture(string options)
        {
            return options.ToLowerInvariant() switch
            {
                "window" => new CaptureRegion { Mode = CaptureRegionMode.WindowOrControl },
                "region" => new CaptureRegion(),
                "awin" => new CaptureActiveWindow(),
                "acli" => new CaptureActiveWindowClientArea(),
                _ => new CaptureFixedRectangle(ParseRectangle(options))
            };
        }

        private static SKBitmap CaptureImage(string options)
        {
            Screenshot screenshot = TaskHelpers.GetScreenshot();

            switch (options.ToLowerInvariant())
            {
                case "window":
                case "region":
                    throw new NotSupportedException($"-snap:{options} cannot be used with -save.");
                case "awin":
                    screenshot.CaptureClientArea = false;
                    return screenshot.CaptureActiveWindow();
                case "acli":
                    screenshot.CaptureClientArea = true;
                    return screenshot.CaptureActiveWindow();
                default:
                    return screenshot.CaptureRectangle(ParseRectangle(options));
            }
        }

        // x60:y150:w200:h100, or w:320 which means the same. Coordinates are those of the primary monitor.
        private static Rectangle ParseRectangle(string options)
        {
            Rectangle screen = CaptureHelpers.GetPrimaryScreenBounds();
            int x = 0, y = 0;
            int? width = null, height = null;
            string[] parts = options.Split(':', StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < parts.Length; i++)
            {
                char name = char.ToLowerInvariant(parts[i][0]);
                string text = parts[i].Length > 1 ? parts[i][1..] : i + 1 < parts.Length ? parts[++i] : "";

                if (!int.TryParse(text, out int value))
                {
                    throw new NotSupportedException($"-snap:{options} is not supported.");
                }

                switch (name)
                {
                    case 'x': x = value; break;
                    case 'y': y = value; break;
                    case 'w': width = value; break;
                    case 'h': height = value; break;
                    default: throw new NotSupportedException($"-snap:{options} is not supported.");
                }
            }

            Rectangle rectangle = new(screen.X + x, screen.Y + y, width ?? screen.Width - x, height ?? screen.Height - y);

            if (rectangle.Width <= 0 || rectangle.Height <= 0 || !rectangle.IntersectsWith(CaptureHelpers.GetScreenBounds()))
            {
                throw new ArgumentException($"-snap:{options} is outside the screen.");
            }

            return rectangle;
        }

        private static double ParseScale(string options)
        {
            return int.TryParse(options, out int percent) && percent is > 0 and <= 1000
                ? percent
                : throw new ArgumentException("-scale needs a percentage from 1 to 1000.");
        }

        private static (string Path, int Quality) ParseSave(string options, string parameter)
        {
            string path = GetFullPath(parameter);
            int quality = DefaultJpegQuality;
            string format = "";

            foreach (string option in options.ToLowerInvariant().Split(':', StringSplitOptions.RemoveEmptyEntries))
            {
                if (option is "png" or "jpg" or "gif" or "bmp")
                {
                    format = option;
                }
                else if (option[0] == 'q' && int.TryParse(option[1..], out int value) && value is >= 0 and <= 100)
                {
                    quality = value;
                }
                else
                {
                    throw new NotSupportedException($"-save:{options} is not supported.");
                }
            }

            if (!Path.HasExtension(path))
            {
                path += "." + (format.Length > 0 ? format : "bmp");
            }

            string extension = Path.GetExtension(path).ToLowerInvariant();

            if (!saveExtensions.Contains(extension) || (format.Length > 0 && format != extension[1..].Replace("jpeg", "jpg")))
            {
                throw new NotSupportedException($"Saving {extension} with -save:{options} is not supported.");
            }

            return (path, quality);
        }

        // The running program does not know the folder the command was typed in, so a relative path could mean the wrong file.
        private static string GetFullPath(string path)
        {
            return !string.IsNullOrEmpty(path) && Path.IsPathFullyQualified(path)
                ? Path.GetFullPath(path)
                : throw new ArgumentException($"A full path is needed: {path}");
        }

        private static void Save(SKBitmap image, string path, int quality)
        {
            if (Path.GetExtension(path).ToLowerInvariant() is ".jpg" or ".jpeg")
            {
                FileHelpers.CreateDirectoryFromFilePath(path);
                using SKData data = image.Encode(SKEncodedImageFormat.Jpeg, quality) ??
                    throw new InvalidOperationException("The image could not be encoded.");
                using FileStream stream = File.Create(path);
                data.SaveTo(stream);
            }
            else
            {
                SkiaImageHelpers.SaveImage(image, path);
            }
        }
    }
}
