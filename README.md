<p align="center"><img src="Branding/DSCapture.svg" alt="DSCapture screenshot tool logo" width="112"></p>

<h1 align="center">DSCapture: free screenshot and screen recorder for Windows</h1>

<p align="center">Capture a region, window, scrolling page or the whole screen, annotate it and save it. Open source, no ads, keyboard shortcuts for every capture type.</p>

<p align="center">
<a href="https://github.com/davidsandyofficial/DSCapture/releases/latest"><b>Download for Windows</b></a> ·
<a href="https://davidsandyofficial.com/app/">More free apps</a> ·
<a href="https://davidsandyofficial.com/">David Sandy Official</a>
</p>

[![Latest release](https://img.shields.io/github/v/release/davidsandyofficial/DSCapture)](https://github.com/davidsandyofficial/DSCapture/releases/latest) [![License: GPL v3](https://img.shields.io/badge/license-GPLv3-blue)](LICENSE.txt) ![Windows 10 and 11](https://img.shields.io/badge/Windows-10%20%7C%2011-0e7c86)

DSCapture is a free screen capture, screenshot annotation and screen recording program for Windows 10 and 11. It is a fork of [ShareX](https://github.com/ShareX/ShareX) 22.5.0 by [David Sandy](https://davidsandyofficial.com/), with its own set of default keyboard shortcuts.

![DSCapture main window with the list of screenshot shortcuts](docs/images/dscapture-main-window.png)

> **Early version.** See the [test results](docs/SHORTCUTS-AND-TESTS.md#test-results) for what has and has not been tested. The installer is not code-signed, so Windows SmartScreen may show a warning.

## Download and install

1. Open the [latest release](https://github.com/davidsandyofficial/DSCapture/releases/latest).
2. Download `DSCapture-…-setup-x64.exe`, or the `portable-x64.zip` to run it without installing.
3. Compare the file with the SHA-256 checksum on the release page if you want to be sure that it is unchanged.

## Features

* **Screenshots:** region, freehand, several regions, active window, window without its frame, window at an exact size, monitor, all monitors and scrolling capture.
* **Keyboard selection:** move by 1 or 10 pixels, jump to the screen edge, lock an axis and read pixel sizes and colors without the mouse.
* **Annotation:** arrows, text, shapes, highlight, blur, numbered steps, crop and auto-trim.
* **Screen recording:** video and animated GIF.
* **OCR:** copy text from the screen.
* **Command line:** the `-snap`, `-open`, `-scale` and `-save` switches for capturing and converting from scripts.

## Screenshot keyboard shortcuts

| Shortcut | Action |
| --- | --- |
| `Print Screen` | Current monitor |
| `Alt + Print Screen` | Active window |
| `Ctrl + Shift + R` | Region |
| `Ctrl + Shift + W` | Window or control |
| `Ctrl + Shift + C` | Active window without title bar and borders |
| `Ctrl + Shift + H` | Freehand region |
| `Ctrl + Shift + M` | Several regions |
| `Ctrl + Shift + S` | Scrolling capture |
| `Ctrl + Shift + F11` | Repeat the last capture |
| `Ctrl + Shift + O` | OCR |

See [all shortcuts and command line switches](docs/SHORTCUTS-AND-TESTS.md).

## What is different from ShareX

New default shortcuts, the added capture types and keyboard selection above, command line switches, and its own logo, settings folder and installer, so both programs can be installed. Everything else comes from ShareX. Its feature overview is kept in [docs/UPSTREAM-README.md](docs/UPSTREAM-README.md), and its [documentation](https://getsharex.com/docs) mostly applies here too.

## Build from source

You need Windows and the .NET 11 SDK. The installer also needs Inno Setup 6. See the [build plan](docs/BUILD-TEST-AND-FORK-PLAN.md).

```powershell
dotnet restore --runtime win-x64 ShareX.sln
dotnet build --no-restore --configuration Release -p:Platform=x64 --self-contained true /m ShareX.sln
```

The program is then `ShareX\bin\Release\win-x64\DSCapture.exe`. Project and namespace names stay `ShareX` so that upstream changes are easy to merge.

## License and credits

DSCapture is licensed under the [GNU General Public License v3.0](LICENSE.txt), the same license as ShareX.

* ShareX: Copyright (c) 2007-2026 ShareX Team, <https://github.com/ShareX/ShareX>
* DSCapture changes and logo: Copyright (c) 2026 David Sandy, <https://davidsandyofficial.com/>
* Third-party licenses are in the [Licenses](Licenses) folder.

**Reusing DSCapture:** keep the author attribution with its link to [davidsandyofficial.com](https://davidsandyofficial.com/), as [NOTICE.md](NOTICE.md) describes.

DSCapture is a separate project. It is not made or endorsed by the ShareX Team. The ShareX name is used only to describe where DSCapture comes from.

## More from David Sandy

* [Free browser games and business tools](https://davidsandyofficial.com/app/)
* [David Sandy Official](https://davidsandyofficial.com/)
