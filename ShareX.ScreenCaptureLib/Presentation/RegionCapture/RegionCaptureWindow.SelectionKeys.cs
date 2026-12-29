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

#nullable enable

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using ShareX.HelpersLib;
using ShareX.ImageEditor.Core.Annotations;
using SkiaSharp;
using System;
using DrawingColor = System.Drawing.Color;
using DrawingPoint = System.Drawing.Point;

namespace ShareX.ScreenCaptureLib.Presentation.RegionCapture;

/// <summary>
/// Keyboard control while a region is selected.
/// A key that a toolbar item uses stays with that item, unless the user prefers the selection keys in the task settings.
/// Everything changed here only lasts for the current capture.
/// </summary>
public partial class RegionCaptureWindow
{
    private enum ColorDisplay
    {
        Setting,
        Decimal,
        Hexadecimal,
        Hidden
    }

    private const int CursorLineWidthMaximum = 3;

    private bool? _magnifierOverride;
    private bool? _selectionInfoOverride;
    private ColorDisplay _colorDisplay;
    private bool _isPanningSelection;
    private double? _lockedX;
    private double? _lockedY;

    private bool IsSelectionInfoShown => (_selectionInfoOverride ?? _request?.RegionCaptureOptions.ShowInfo) == true;

    private bool IsDraggingCorner => _interaction == RegionInteraction.Creating && _freehandPoints == null &&
        RegionSelectionOverlay.IsValid(_regionOverlay.SelectionRectangle);

    private bool TryHandleSelectionKey(Key key, KeyModifiers modifiers)
    {
        if (modifiers == KeyModifiers.Shift && key != Key.S || modifiers is not (KeyModifiers.None or KeyModifiers.Shift))
        {
            return false;
        }

        Action? action = key switch
        {
            Key.Tab or Key.Home when IsDraggingCorner => SwitchDraggedCorner,
            Key.F1 => ToggleMagnifier,
            Key.OemMinus or Key.Subtract => ToggleSelectionInfo,
            Key.C => CopySizeOrColor,
            Key.H => SwitchColorDisplay,
            Key.P when IsDraggingCorner => TogglePanning,
            Key.R => RestartSelection,
            Key.S => SwitchRegionShape,
            Key.X => ToggleLockX,
            Key.Y => ToggleLockY,
            Key.W => SwitchCursorLineWidth,
            _ => null
        };

        if (action == null || IsToolbarKey(key, modifiers))
        {
            return false;
        }

        action();
        return true;
    }

    private bool IsToolbarKey(Key key, KeyModifiers modifiers)
    {
        if (_viewModel == null || _request?.RegionCaptureOptions.PreferSelectionKeys == true)
        {
            return false;
        }

        // Selecting the rectangle region again while a rectangle is drawn does nothing, so its key is free then.
        string? ignoredItemId = IsDraggingCorner && _regionShape == RegionShape.Rectangle
            ? RegionCaptureToolbar.RectangleRegionItemId
            : null;
        return _viewModel.IsToolbarHotkey(key, modifiers, ignoredItemId);
    }

    /// <summary>Keeps the pointer on the locked axes.</summary>
    private Point LockAxes(Point point) => new(_lockedX ?? point.X, _lockedY ?? point.Y);

    private void ToggleLockX() => _lockedX = _lockedX.HasValue ? null : _lastPointerPoint.X;

    private void ToggleLockY() => _lockedY = _lockedY.HasValue ? null : _lastPointerPoint.Y;

    /// <summary>Holds the dragged corner where it is and drags the opposite one instead.</summary>
    private void SwitchDraggedCorner()
    {
        Point corner = _pressPoint;
        _pressPoint = _lastPointerPoint;
        _lastPointerPoint = corner;
        _lastCreationPoint = corner;
        _lockedX = _lockedX.HasValue ? corner.X : null;
        _lockedY = _lockedY.HasValue ? corner.Y : null;

        MovePointerTo(corner);
    }

    private void MovePointerTo(Point point)
    {
        _lastPointerPoint = point;
        CaptureHelpers.SetCursorPosition(new DrawingPoint(
            _request!.ScreenBounds.X + (int)Math.Round(point.X),
            _request.ScreenBounds.Y + (int)Math.Round(point.Y)));
        UpdateHud(point);
    }

    private void ToggleMagnifier()
    {
        bool show = !IsMagnifierShown;
        _magnifierOverride = show;

        if (show)
        {
            _magnifierHiddenByWheel = false;
            RecreateMagnifierBitmap();
        }

        UpdateHud(_lastPointerPoint);
    }

    private void ToggleSelectionInfo()
    {
        _selectionInfoOverride = !IsSelectionInfoShown;
        UpdateSelectionInfo();
    }

    private void SwitchColorDisplay()
    {
        _colorDisplay = _colorDisplay == ColorDisplay.Hidden ? ColorDisplay.Decimal : _colorDisplay + 1;
        UpdateHud(_lastPointerPoint);
    }

    /// <summary>Copies the size of the selection, or the color under the pointer without a selection, and cancels.</summary>
    private void CopySizeOrColor()
    {
        Rect selection = _regionOverlay.SelectionRectangle;
        string text = RegionSelectionOverlay.IsValid(selection)
            ? $"{Math.Max(1, (int)Math.Round(selection.Width))} x {Math.Max(1, (int)Math.Round(selection.Height))}"
            : GetPixelColorText(
                Math.Clamp((int)Math.Round(_lastPointerPoint.X), 0, _imageWidth - 1),
                Math.Clamp((int)Math.Round(_lastPointerPoint.Y), 0, _imageHeight - 1));

        ClipboardHelpers.CopyText(text);
        CancelCapture();
    }

    private string GetPixelColorText(int imageX, int imageY)
    {
        SKColor pixel = _editorWorkspace.GetWorkspacePixel(imageX, imageY);
        return _colorDisplay == ColorDisplay.Decimal
            ? $"{pixel.Red}, {pixel.Green}, {pixel.Blue}"
            : "#" + ColorHelpers.ColorToHex(DrawingColor.FromArgb(pixel.Red, pixel.Green, pixel.Blue));
    }

    /// <summary>Moves the whole region with the pointer until the key is pressed again, as holding Ctrl does.</summary>
    private void TogglePanning()
    {
        _isPanningSelection = !_isPanningSelection;
        _isMovingSelectionDuringCreation = false;
        _wasControlHeldDuringCreation = false;
        _lastCreationPoint = _lastPointerPoint;
    }

    private void RestartSelection()
    {
        ReleaseKeyboardLeftButton();
        _regions.Clear();
        _regionOverlay.Regions = [];
        _lockedX = null;
        _lockedY = null;
        ClearSelection();
        UpdateHud(_lastPointerPoint);
    }

    // With two shapes both directions are the same.
    private void SwitchRegionShape()
    {
        ReleaseKeyboardLeftButton();
        ActivateRegionTool(_regionShape == RegionShape.Rectangle ? RegionShape.Ellipse : RegionShape.Rectangle);
    }

    private void SwitchCursorLineWidth()
    {
        if (_regionOverlay.ShowCursorCrosshair)
        {
            _regionOverlay.CursorLineWidth = _regionOverlay.CursorLineWidth % CursorLineWidthMaximum + 1;
        }
        else
        {
            _regionOverlay.ShowCursorCrosshair = true;
        }
    }
}
