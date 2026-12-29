# DSCapture shortcuts, command line and tests

DSCapture is based on ShareX 22.5.0. **Partly tested:** see [Test results](#test-results) for what was tried on one computer.

## Global capture shortcuts

These are the defaults of a new installation. Hotkeys in existing or imported settings are not changed or added to.

| Shortcut | Action | Job name | Notes |
| --- | --- | --- | --- |
| Print Screen | Current monitor | ActiveMonitor | The monitor under the pointer |
| Alt + Print Screen | Active window | ActiveWindow | |
| Ctrl + Print Screen | All monitors, black and white reversed | FullscreenReversed | Swaps only pure black and pure white pixels, so smoothed text edges keep their color |
| Ctrl + Alt + Print Screen | Active window, black and white reversed | ActiveWindowReversed | As above |
| Ctrl + Shift + F | Current monitor | ActiveMonitor | |
| Ctrl + Shift + V | All monitors | PrintScreen | |
| Ctrl + Shift + W, B | Window or control | WindowOrControl | Finds only controls that are separate Windows windows, so not buttons drawn by browsers or many modern apps |
| Ctrl + Shift + A | Active window | ActiveWindow | |
| Ctrl + Shift + C | Active window without title bar and borders | ActiveWindowClientArea | |
| Ctrl + Shift + R | Region | RectangleRegion | |
| Ctrl + Shift + G, S | Scrolling capture | ScrollingCapture | |
| Ctrl + Shift + H | Freehand region | FreehandRegion | |
| Ctrl + Shift + M | Several regions | MultiRegion | Freehand can be chosen on the toolbar |
| Ctrl + Shift + P | Move the last region | PanLastRegion | Opens with the last region selected. Drag it or use the arrow keys, then press Enter. Several regions become their common rectangle. |
| Ctrl + Shift + F11 | Repeat the last capture | RepeatLastCapture | Remembered until the program closes. Scrolling, OCR and recording are not repeated. |
| Ctrl + Shift + X | Active window at a chosen size | ActiveWindowCustomSize | Asks for width x height. Windows with a fixed or minimum size may not follow. The window keeps the new size. |
| Ctrl + Shift + O | OCR on a region | OCR | Plain text |
| Shift + F11 | Stop auto capture | StopAutoCapture | |
| Shift + Print Screen | Start or stop screen recording | ScreenRecorder | |
| Ctrl + Shift + Print Screen | Start or stop GIF recording | ScreenRecorderGIF | |

**Shortcuts that other programs lose.** Windows gives a global shortcut to one program only. While DSCapture runs, browsers and editors no longer receive keys such as Ctrl + Shift + V, C, R or S. If another capture program runs at the same time, the program that started first keeps the shared keys.

**Inside DSCapture's own editors** the clashing default hotkeys are released while that window is active, so its own shortcuts keep working. A hotkey you set yourself is never released, unless it is the same as a default (same key and same job).

| Active window | Keys released (Ctrl + Shift +) |
| --- | --- |
| Image editor | C, F, P, S |
| Photo editor | B, C, F, G, P, S, V |
| Pixel editor | C, P, S, V, W |
| History | C |

## While selecting

| Key | Action |
| --- | --- |
| Arrow keys, Shift + arrow keys | Move 1 or 10 pixels |
| Ctrl + arrow keys | Move to the edge of the monitor under the pointer |
| Space | Accept the point |
| Ctrl + Space | Capture everything |
| Enter, Esc | Finish, cancel |
| Backspace | Remove the last freehand point |
| Tab or Home | Switch the dragged corner while a region is being drawn |
| F1 | Show or hide the magnifier |
| - | Hide or show the size |
| C * | Copy the size (`640 x 480`) or the color (`#RRGGBB`, decimal after H), then cancel |
| H * | Show the color as decimal, hexadecimal or not at all |
| P * | Move the region while it is being drawn, until P is pressed again |
| R * | Restart: clears all regions |
| S and Shift + S * | Switch between rectangle and ellipse |
| X, Y * | Lock an axis. The region stops following it; the pointer on screen still moves. |
| W * | Width of the lines through the pointer, 1 to 3. Turns them on if they are off. |

\* The drawing tools use some of these keys during region capture, and you can assign any of them to a tool. A tool that has the key keeps it. The selection key works when no tool has it or when annotation is off. To let the selection keys always win, turn on **Task settings > Region capture > Use DSCapture keys instead of toolbar keys while selecting**. It is off by default; the tools can then be chosen with the mouse.

## Image editor and main window

These differ from ShareX or were added.

| Shortcut | Where | Action |
| --- | --- | --- |
| Ctrl + P | Image editor | Print. Pin to screen is Ctrl + Shift + P. In the main window Ctrl + P still pins. |
| Shift + Delete | Image editor | Cut the selected object. "Delete all" is Ctrl + Shift + Delete. In the main window Shift + Delete still deletes files. |
| Ctrl + Insert | Image editor | Copy |
| Alt + Insert | Image editor | Paste as new image in the same window. Does nothing while there are unsaved changes or a capture is waiting for the editor, so work is not lost. |
| Ctrl + Numpad 2, 4, 6, 8 | Image editor | Paste beside the whole image and enlarge it. Needs Num Lock. |
| Ctrl + R | Image editor | Crop tool |
| Ctrl + T | Image editor | Auto crop |
| Page Up, Page Down | Image editor | Previous or next file of the same type, when no object is selected and nothing is unsaved. With an object selected they change its order. |
| Backspace | Image editor | Delete the selected object |
| Ctrl + B | Main window | Copy file path |
| Alt + X | Main window | Open the folder |
| F9, F10 | Main window | Start or stop, pause recording. F9 opens region selection first. |

## Command line

Each job runs by name, for example `DSCapture.exe -RepeatLastCapture`. These switches are available too:

| Switch | Action |
| --- | --- |
| `-snap`, `:x` `:y` `:w` `:h` | Capture. Coordinates are those of the primary monitor. Without `-save` the capture follows your after-capture settings. |
| `-snap:awin`, `-snap:acli` | Active window, with or without its frame |
| `-snap:window`, `-snap:region` | Choose a window or region. Not together with `-save`. |
| `-open` | Opens the image editor, or converts the file together with `-save` |
| `-scale` | Resizes in percent. Only together with `-save`. |
| `-save` | PNG, JPEG, GIF and BMP. JPEG quality with `:qNN`, 75 by default. Replaces an existing file. |

A command with an unsupported option, such as `-print`, does nothing, and the reason is written to the log. DSCapture keeps running, so `start /wait` does not wait for the job when it was not running before. Paths must be complete, such as `C:\Images\test.png`, because a running DSCapture does not know the folder of the command.

## Test results

December 28, 2026: Release x64 build, Windows 10, one 3440 x 1440 monitor at 100 % scaling, separate settings folder, uploads turned off. Some tests ran on earlier builds of the same day; the fixes below were tested again on a build that contains them. The published 22.5.1 installer was then installed and used for the installer, recording and Ctrl + Shift + A, S and V checks. Version 22.5.2 only changes names and texts; its build, the 22 default hotkeys, the command line and the settings window were checked again. Print Screen and numpad keys could not be pressed by the test tool.

| Test plan section | Passed | Not tested |
| --- | --- | --- |
| 1. Build and automatic checks | Build with 0 errors and 0 warnings, logo check | Translation check (needs PowerShell 7) |
| 2. Installation next to ShareX | Name and logo in the main and About windows, taskbar and tray. The published installer (silent install, and silent upgrade from an earlier version), Start menu shortcut and taskbar pin. The portable version starts and keeps its settings in its own folder. | Uninstaller, running next to ShareX, 200 % scaling |
| 3. Global shortcuts | All 22 defaults registered. Ctrl + Shift + A, C, F, G (scrolling), H, M, O (text recognition), P, R, V, W, X and F11 captured. S starts the scrolling capture selection. X at 800 x 600 gave exactly that size; `abc` asks again. Both reversed captures work when started by name. | All Print Screen shortcuts; Ctrl + Shift + B; Shift + F11; X on maximized, fixed-size and minimized windows; other scaling or monitors |
| 4. Selection keys | Space, arrows with Shift and Ctrl, Tab, Esc, F1, -, Y, Ctrl + Space, freehand with Backspace. With the DSCapture keys setting on: C, H, P, R, S, W, X. With it off: H still selects its tool. | Home, swapped mouse buttons, the other keys with the setting off, keys while drawing with the mouse |
| 5. Command line | All listed commands, from a cold start and while running. Rejected commands write nothing. Nothing was uploaded. | |
| 6. Editors | Image editor: default hotkeys are released and come back, a hotkey set by the user stays active, Ctrl + P, R, T, Shift + Delete, Ctrl + Shift + Delete, Backspace, Page Up and Page Down, also with unsaved changes. Main window: Ctrl + B. The photo editor opens and takes a full-screen capture, the pixel editor opens. History: Ctrl + Shift + C copies the file path. | Other photo editor, pixel editor and History functions, Alt + X, F9, F10, Alt + Insert, Ctrl + Insert, Ctrl + Shift + P, Ctrl + Numpad, importing ShareX settings |
| 7. Regression | Region, window, monitor and scrolling captures, OCR of English text, MP4 recording of a region with system sound, GIF recording of a region | Recording with camera, microphone or FFmpeg, uploads, settings import and export, languages |

Defects found and fixed:

1. Exiting while an editor was active showed an error, and settings were not saved.
2. Page Up, Page Down and Alt + Insert did nothing in every image editor window. Alt + Insert was not pressed again after the fix.
3. Freehand with the keyboard: Shift + arrows drew one straight line and Backspace had no visible effect.

Known, same as in ShareX: the image editor says "Image printed" even when printing is cancelled, and a second capture can be started while a selection is open.

## Test plan

### 1. Build and automatic checks

Follow sections 1 and 2 of the [build plan](BUILD-TEST-AND-FORK-PLAN.md).

Pass: no build errors, no translation errors and no logo differences.

### 2. Installation next to ShareX

The DSCapture logo, not the ShareX logo, appears on the program file, installer, taskbar, tray (normal and white icon), About window, start screen and editor title bars, at 100 % and 200 % scaling.

Use a test account or virtual machine, with ShareX installed first.

1. Start DSCapture. Title, tray icon tooltip and About window say DSCapture. About also shows "Based on ShareX", the ShareX copyright and links.
2. Both programs run together, each with its own settings folder.
3. ShareX's settings, startup entry, right-click menu and `.sxcu` / `.sxie` files still work after DSCapture is installed and again after it is removed.
4. "Check for updates" never offers a ShareX release.

### 3. Global shortcuts

Start with an empty DSCapture settings folder and close other capture programs. For each row of the first table press the shortcut and check the image. Also check:

1. Repeat: capture a region, a monitor and the active window, repeating each once. Before any capture, repeat opens region selection.
2. Pan: capture a region, press Ctrl + Shift + P, move it with arrows and mouse, press Enter. The size stays the same. Repeat after unplugging the monitor that had the region.
3. Chosen size: enter `800 x 600`, `800x600`, `abc` and Cancel. Try a normal, maximized and minimized window, a fixed-size window and the desktop. The image is 800 x 600 for the normal window; the desktop is never resized.
4. Reversed: Notepad with black text on white. Colors other than pure black and white do not change.
5. No frame: the title bar and borders are absent, at 100 % and 150 % scaling.

### 4. Selection keys

Test with quick capture on and off, and with annotation on and off.

1. Space, arrow keys, Shift + arrows, Ctrl + arrows, then Space draw an exact region. Shift does not force a square and Ctrl does not move the region.
2. Hold Space: only one point is accepted.
3. Press Space, then Esc: the mouse button is not left pressed in Windows.
4. Set the primary mouse button to right and repeat step 1.
5. Freehand: Backspace removes points while drawing.
6. Ctrl + Space captures everything.
7. While drawing with the mouse and with the keyboard: Tab and Home switch the corner, P moves the region, X and Y lock an axis, R restarts, S changes the shape.
8. F1, -, H, W and C do what the table says. The next capture starts with the normal settings again.
9. With the DSCapture keys setting off, H, P, R, S, X, W and C still select the tool that has them. Assign Y or F1 to a tool: the tool wins. Turn the setting on: the selection keys win.
10. Multiple regions: R clears all of them.

### 5. Command line

Use `-snap:x60:y150:w200:h100 -save C:\Test\a.png`, `-snap:awin -save:jpg:q85 C:\Test\b.jpg`, `-snap:region`, `-open C:\Test\a.png` and `-open C:\Test\a.png -scale:50 -save C:\Test\c.png`, with DSCapture running (main window open and hidden) and not running. `-snap:awin` must not capture DSCapture itself. Check that a relative path, `-print` and `-save:gif x.png` write nothing and **upload nothing**. Existing ShareX commands, such as `-RectangleRegion`, still work.

### 6. Editors

1. In each editor and History, use every released key in the table above. The editor's command runs and no capture starts.
2. Switch to another program: the global shortcuts work again. Repeat with global shortcuts turned off: they stay off.
3. Image editor: Ctrl + P, Ctrl + Shift + P, Shift + Delete, Ctrl + Shift + Delete, Ctrl + R, Ctrl + T, Ctrl + Insert. Typing in a text box is not affected.
4. Main window: Ctrl + B, Alt + X, F9, F10.
5. Image editor: Ctrl + Numpad 2, 4, 6, 8 with images smaller and larger than the canvas, with drawn objects present, then undo. Backspace with and without a selected object.
6. Page Up, Page Down and Alt + Insert with a saved image, with unsaved changes (nothing happens) and when the editor was opened by a capture (nothing happens).
7. Set your own global hotkey, for example Ctrl + Shift + S for "Upload file". It keeps working while the image editor is active.
8. Import ShareX settings: the hotkey list is exactly the imported one.

### 7. Regression

Region, window, monitor and scrolling captures, uploads, recording, OCR, and settings import and export work as in ShareX 22.5.0. Check the new names in Settings in a few languages; the translations were made by machine and need native review.
