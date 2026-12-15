using Avalonia;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using TioUi.Common.Classes;
using TioUi.Common.Helpers;

namespace FluentAvalonia.UI.Controls;

public partial class FAOverlayDialogHost
{
    public Thickness SnapThickness { get; set; } = new(0);

    private void ResetDialogPosition(FADialogControlBase control, Size newSize)
    {
        var safePadding = SafePadding;
        var safeWidth = newSize.Width - safePadding.Left - safePadding.Right;
        var safeHeight = newSize.Height - safePadding.Top - safePadding.Bottom;
        control.MaxWidth = safeWidth;
        control.MaxHeight = safeHeight;
        if (control.IsFullScreen)
        {
            control.Width = safeWidth;
            control.Height = safeHeight;
            SetLeft(control, safePadding.Left);
            SetTop(control, safePadding.Top);
            return;
        }

        var width = safeWidth - control.Bounds.Width;
        var height = safeHeight - control.Bounds.Height;
        var newLeft = width * control.HorizontalOffsetRatio ?? 0;
        var newTop = height * control.VerticalOffsetRatio ?? 0;
        if (control.ActualHorizontalAnchor == FAHorizontalPosition.Left) newLeft = 0;
        if (control.ActualHorizontalAnchor == FAHorizontalPosition.Right) newLeft = safeWidth - control.Bounds.Width;
        if (control.ActualVerticalAnchor == FAVerticalPosition.Top) newTop = 0;
        if (control.ActualVerticalAnchor == FAVerticalPosition.Bottom) newTop = safeHeight - control.Bounds.Height;
        SetLeft(control, safePadding.Left + Math.Max(0.0, newLeft));
        SetTop(control, safePadding.Top + Math.Max(0.0, newTop));
    }

    internal void AddDialog(FADialogControlBase control)
    {
        // The dialog theme assigns a css-style TransformOperations RenderTransform, which
        // TransformAnimator silently refuses to animate. Replace it with a plain ScaleTransform
        // so the pop animation can drive ScaleX/ScaleY.
        control.RenderTransform = new ScaleTransform();
        PureRectangle? mask = null;
        if (control.CanLightDismiss) mask = CreateOverlayMask(false, control.CanLightDismiss);
        if (mask is not null) Children.Add(mask);
        Children.Add(control);
        _layers.Add(new DialogPair(mask, control, false));
        var safePadding = SafePadding;
        var safeWidth = Bounds.Width - safePadding.Left - safePadding.Right;
        var safeHeight = Bounds.Height - safePadding.Top - safePadding.Bottom;
        if (control.IsFullScreen)
        {
            control.Width = safeWidth;
            control.Height = safeHeight;
        }

        control.MaxWidth = safeWidth;
        control.MaxHeight = safeHeight;
        control.Measure(new Size(safeWidth, safeHeight));
        control.Arrange(new Rect(control.DesiredSize));
        SetToPosition(control);
        control.AddHandler(FAOverlayFeedbackElement.ClosedEvent, OnDialogControlClosing);
        control.AddHandler(FADialogControlBase.LayerChangedEvent, OnDialogLayerChanged);
        ResetZIndices();
        if (!IsAnimationDisabled) DialogAppearAnimation.RunAsync(control);
    }

    private async void OnDialogControlClosing(object? sender, object? e)
    {
        if (sender is not FADialogControlBase control) return;
        if (control.IsShowAsync is false && e is RoutedEventArgs args)
            args.Handled = true;
        var layer = _layers.FirstOrDefault(a => a.Element == control);
        if (layer is null) return;
        _layers.Remove(layer);

        control.RemoveHandler(FAOverlayFeedbackElement.ClosedEvent, OnDialogControlClosing);
        control.RemoveHandler(FADialogControlBase.LayerChangedEvent, OnDialogLayerChanged);
        layer.Mask?.RemoveHandler(PointerPressedEvent, DragMaskToMoveWindow);
        layer.Mask?.RemoveHandler(PointerReleasedEvent, ClickMaskToCloseDialog);

        if (layer.Mask is not null && layer.Modal)
        {
            _modalCount--;
            IsInModalStatus = _modalCount > 0;
        }

        if (!IsAnimationDisabled)
        {
            control.IsHitTestVisible = false;
            if (layer.Mask is not null) layer.Mask.IsHitTestVisible = false;
            if (control.RenderTransform is not ScaleTransform) control.RenderTransform = new ScaleTransform();
            var disappear = DialogDisappearAnimation.RunAsync(control);
            if (layer.Mask is not null && layer.Modal)
                await Task.WhenAll(disappear, MaskDisappearAnimation.RunAsync(layer.Mask));
            else
                await disappear;
        }

        Children.Remove(control);
        if (layer.Mask is not null) Children.Remove(layer.Mask);

        ResetZIndices();
    }

    /// <summary>
    ///     Add a dialog as a modal dialog to the host
    /// </summary>
    /// <param name="control"></param>
    internal void AddModalDialog(FADialogControlBase control)
    {
        control.RenderTransform = new ScaleTransform();
        var mask = CreateOverlayMask(true, control.CanLightDismiss);
        _layers.Add(new DialogPair(mask, control));
        control.SetAsModal(true);
        ResetZIndices();
        Children.Add(mask);
        Children.Add(control);
        var safePadding = SafePadding;
        var safeWidth = Bounds.Width - safePadding.Left - safePadding.Right;
        var safeHeight = Bounds.Height - safePadding.Top - safePadding.Bottom;
        if (control.IsFullScreen)
        {
            control.Width = safeWidth;
            control.Height = safeHeight;
        }

        control.MaxWidth = safeWidth;
        control.MaxHeight = safeHeight;
        control.Measure(new Size(safeWidth, safeHeight));
        control.Arrange(new Rect(control.DesiredSize));
        SetToPosition(control);
        control.AddHandler(FAOverlayFeedbackElement.ClosedEvent, OnDialogControlClosing);
        control.AddHandler(FADialogControlBase.LayerChangedEvent, OnDialogLayerChanged);
        if (!IsAnimationDisabled)
        {
            MaskAppearAnimation.RunAsync(mask);
            DialogAppearAnimation.RunAsync(control);
        }

        var element = control.GetVisualDescendants().OfType<InputElement>()
            .FirstOrDefault(FocusHelper.GetDialogFocusHint);
        if (element is null)
            element = control.GetVisualDescendants().OfType<InputElement>().FirstOrDefault(a => a.Focusable);

        element?.Focus();
        _modalCount++;
        IsInModalStatus = _modalCount > 0;
        control.IsClosed = false;
        // control.Focus();
    }

    // Handle dialog layer change event
    private void OnDialogLayerChanged(object? sender, FADialogLayerChangeEventArgs e)
    {
        if (sender is not FADialogControlBase control)
            return;
        var layer = _layers.FirstOrDefault(a => a.Element == control);
        if (layer is null) return;
        var index = _layers.IndexOf(layer);
        _layers.Remove(layer);
        var newIndex = index;
        switch (e.ChangeType)
        {
            case FADialogLayerChangeType.BringForward:
                newIndex = MathHelpers.SafeClamp(index + 1, 0, _layers.Count);
                break;
            case FADialogLayerChangeType.SendBackward:
                newIndex = MathHelpers.SafeClamp(index - 1, 0, _layers.Count);
                break;
            case FADialogLayerChangeType.BringToFront:
                newIndex = _layers.Count;
                break;
            case FADialogLayerChangeType.SendToBack:
                newIndex = 0;
                break;
        }

        _layers.Insert(newIndex, layer);
        ResetZIndices();
    }

    private void SetToPosition(FADialogControlBase? control)
    {
        if (control is null) return;
        var left = GetLeftPosition(control);
        var top = GetTopPosition(control);
        SetLeft(control, left);
        SetTop(control, top);
        control.AnchorAndUpdatePositionInfo();
    }

    private double GetLeftPosition(FADialogControlBase control)
    {
        var safePadding = SafePadding;
        var safeLeft = safePadding.Left;
        var safeWidth = Bounds.Width - safePadding.Left - safePadding.Right;
        var offset = Math.Max(0, control.HorizontalOffset ?? 0);
        var left = safeWidth - control.Bounds.Width;
        if (control.HorizontalAnchor == FAHorizontalPosition.Center)
        {
            left *= 0.5;
            left = MathHelpers.SafeClamp(left, 0, safeWidth * 0.5);
        }
        else if (control.HorizontalAnchor == FAHorizontalPosition.Left)
        {
            left = MathHelpers.SafeClamp(left, 0, offset);
        }
        else if (control.HorizontalAnchor == FAHorizontalPosition.Right)
        {
            var leftOffset = safeWidth - control.Bounds.Width - offset;
            leftOffset = Math.Max(0, leftOffset);
            if (control.HorizontalOffset.HasValue) left = MathHelpers.SafeClamp(left, 0, leftOffset);
        }

        return safeLeft + left;
    }

    private double GetTopPosition(FADialogControlBase control)
    {
        var safePadding = SafePadding;
        var safeTop = safePadding.Top;
        var safeHeight = Bounds.Height - safePadding.Top - safePadding.Bottom;
        var offset = Math.Max(0, control.VerticalOffset ?? 0);
        var top = safeHeight - control.Bounds.Height;
        if (control.VerticalAnchor == FAVerticalPosition.Center)
        {
            top *= 0.5;
            top = MathHelpers.SafeClamp(top, 0, safeHeight * 0.5);
        }
        else if (control.VerticalAnchor == FAVerticalPosition.Top)
        {
            top = MathHelpers.SafeClamp(top, 0, offset);
        }
        else if (control.VerticalAnchor == FAVerticalPosition.Bottom)
        {
            var topOffset = Math.Max(0, safeHeight - control.Bounds.Height - offset);
            top = MathHelpers.SafeClamp(top, 0, topOffset);
        }

        return safeTop + top;
    }
}