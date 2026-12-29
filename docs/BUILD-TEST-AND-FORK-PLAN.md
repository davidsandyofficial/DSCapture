# Build, test and release plan

On December 28, 2026, the restore and build commands in section 2 ran with .NET SDK 11.0.101 on Windows 10 x64: Release x64, 0 errors, 0 warnings. Part of the test plan passed; see the [test results](SHORTCUTS-AND-TESTS.md#test-results). Still to do: the remaining tests, the translation check and ARM64.

## 1. What to install

| Tool | Version | Needed for | Source |
| --- | --- | --- | --- |
| Windows | 10 or 11, x64 | Everything | |
| .NET SDK | **11.0.101** x64, released December 8, 2026 | Build | <https://dotnet.microsoft.com/en-us/download/dotnet/11.0> |
| PowerShell | 7 | Translation check (Windows PowerShell 5.1 cannot run it) | <https://github.com/PowerShell/PowerShell/releases> |
| Inno Setup | 6, in `C:\Program Files (x86)\Inno Setup 6` | Installer only | <https://jrsoftware.org/isdl.php> |
| FFmpeg | 9.1, win64 GPL build | Screen recording | [Archive used by the build workflow](https://github.com/BtbN/FFmpeg-Builds/releases/download/latest/ffmpeg-n9.1-latest-win64-gpl-9.1.zip) |
| .NET Framework 4.8 Developer Pack | 4.8 | Only if `ShareX.Steam` reports missing reference assemblies; the SDK normally gets them from NuGet | <https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48> |
| Node.js | Any current version | Only to redraw the logo | <https://nodejs.org> |

The source has no `global.json`, and upstream's workflow asks for `11.0.x`, so 11.0.101 is the current matching version rather than one that ShareX pins. The FFmpeg link always points to the newest 9.1 build, so its content can change.

No API keys are needed to build. Upload services that need ShareX's private keys will not work until DSCapture has its own.

### NuGet packages

`dotnet restore` downloads these from <https://www.nuget.org>, plus the packages they depend on. Versions are fixed in `Directory.Packages.props`; the project does not change any of them.

| Package | Version |
| --- | --- |
| Avalonia, Avalonia.Controls.ColorPicker, Avalonia.Desktop, Avalonia.Fonts.Inter, Avalonia.Themes.Fluent | 12.2.0 |
| AvaloniaUI.DiagnosticsSupport | 2.2.3 |
| CommunityToolkit.Mvvm | 8.4.2 |
| FluentFTP | 55.1.0 |
| Microsoft.Data.Sqlite, Microsoft.Data.Sqlite.Core | 11.0.0 |
| Microsoft.ML.OnnxRuntime.DirectML | 1.24.4 |
| Newtonsoft.Json | 13.0.4 |
| SkiaSharp | 3.119.4 |
| SSH.NET | 2026.0.1 |
| Vortice.Direct2D1, Vortice.Direct3D11, Vortice.DXGI, Vortice.MediaFoundation | 3.8.3 |
| ZXing.Net | 0.16.11 |

## 2. Build

Run in the source folder. Stop at the first step that fails.

```powershell
dotnet --version
```

```powershell
dotnet restore --runtime win-x64 ShareX.sln
```

```powershell
dotnet build --no-restore --configuration Release -p:Platform=x64 --self-contained true /m ShareX.sln
```

```powershell
pwsh -File Scripts/ValidateTranslations.ps1
```

```powershell
node Branding/generate.js --check
```

Result: `ShareX\bin\Release\win-x64\DSCapture.exe`. For recording, put `ffmpeg.exe` next to it.

For the installer, publish and then run the setup tool, as the workflow does:

```powershell
dotnet publish --no-build --configuration Release -p:Platform=x64 --self-contained true -o ShareX\bin\Release\win-x64 ShareX\ShareX.csproj
```

```powershell
& ShareX.Setup\bin\Release\win-x64\ShareX.Setup.exe -silent -job Release -platform x64
```

Look first at these places if the build fails, because they hold the most new code:

1. `ShareX.ScreenCaptureLib/Presentation/RegionCapture/RegionCaptureWindow.SelectionKeys.cs`
2. `ShareX/CaptureCommandLine.cs`
3. `ShareX/HotkeyFocusGuard.cs` and `ShareX/HotkeyManager.cs`
4. `ShareX.ImageEditor/Presentation/Views/EditorView.ImageInsert.cs`

## 3. Test

Test in a virtual machine or a separate Windows account first. Follow the [test plan](SHORTCUTS-AND-TESTS.md#test-plan). Do not publish a build before its sections 2, 3 and 7 pass.

## 4. Branches and releases

* `main` holds DSCapture. `develop` and `master` are unchanged copies of ShareX's branches.
* DSCapture started from ShareX's tag `v22.5.0`. DSCapture's own versions start at 22.5.1.
* To release, change `<Version>` in `Directory.build.props` and push a tag such as `v22.5.1`. The build workflow then creates a draft release with the installer, portable version and checksums. Test the installer before publishing the draft.

### Later ShareX releases

Merge the new ShareX tag into the DSCapture branch. Project folders, namespaces and image names were kept to limit conflicts. Expect conflicts in the translation files.
