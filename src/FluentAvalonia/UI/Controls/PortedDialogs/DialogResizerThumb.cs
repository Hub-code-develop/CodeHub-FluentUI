using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.LogicalTree;

namespace FluentAvalonia.UI.Controls;

public class FADialogResizerThumb : Thumb
{
    public static readonly StyledProperty<FAResizeDirection> ResizeDirectionProperty =
        AvaloniaProperty.Register<FADialogResizerThumb, FAResizeDirection>(
            nameof(FAResizeDirection));

    private FAOverlayFeedbackElement? _dialog;

    public FAResizeDirection FAResizeDirection
    {
        get => GetValue(ResizeDirectionProperty);
        set => SetValue(ResizeDirectionProperty, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _dialog = this.FindLogicalAncestorOfType<FAOverlayFeedbackElement>();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (_dialog is null) return;
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        var windowEdge = FAResizeDirection switch
        {
            FAResizeDirection.Top => WindowEdge.North,
            FAResizeDirection.TopRight => WindowEdge.NorthEast,
            FAResizeDirection.Right => WindowEdge.East,
            FAResizeDirection.BottomRight => WindowEdge.SouthEast,
            FAResizeDirection.Bottom => WindowEdge.South,
            FAResizeDirection.BottomLeft => WindowEdge.SouthWest,
            FAResizeDirection.Left => WindowEdge.West,
            FAResizeDirection.TopLeft => WindowEdge.NorthWest,
            _ => throw new ArgumentOutOfRangeException()
        };
        _dialog.BeginResizeDrag(windowEdge, e);
    }
}