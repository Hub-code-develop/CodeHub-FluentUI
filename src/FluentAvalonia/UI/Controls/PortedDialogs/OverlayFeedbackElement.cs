using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TioUi.Common.Classes;
using TioUi.Common.Helpers;
using TioUi.Common.Interfaces;

namespace FluentAvalonia.UI.Controls;

public abstract class FAOverlayFeedbackElement : ContentControl
{
    public static readonly StyledProperty<bool> IsClosedProperty =
        AvaloniaProperty.Register<FAOverlayFeedbackElement, bool>(nameof(IsClosed), true);

    public static readonly RoutedEvent<FAResultEventArgs> ClosedEvent =
        RoutedEvent.Register<FADrawerControlBase, FAResultEventArgs>(
            nameof(Closed), RoutingStrategies.Bubble);

    private bool _resizeDragging;
    private Rect _resizeDragStartBounds;
    private Point _resizeDragStartPoint;

    private WindowEdge? _windowEdge;

    protected Panel? ContainerPanel;

    static FAOverlayFeedbackElement()
    {
        FocusableProperty.OverrideDefaultValue<FAOverlayFeedbackElement>(false);
        DataContextProperty.Changed.AddClassHandler<FAOverlayFeedbackElement, object?>((o, e) =>
            o.OnDataContextChange(e));
        ClosedEvent.AddClassHandler<FAOverlayFeedbackElement>((o, e) => o.OnClosed(e));
    }

    public bool IsClosed
    {
        get => GetValue(IsClosedProperty);
        set => SetValue(IsClosedProperty, value);
    }

    internal bool IsShowAsync { get; set; }

    private void OnClosed(FAResultEventArgs args)
    {
        SetCurrentValue(IsClosedProperty, true);
    }

    public event EventHandler<FAResultEventArgs> Closed
    {
        add => AddHandler(ClosedEvent, value);
        remove => RemoveHandler(ClosedEvent, value);
    }

    // 已通过反射订阅 RequestClose 的 DataContext，换 DataContext 时要退订。
    // 必须保存委托实例：AddEventHandler/RemoveEventHandler 要求委托的实际类型精确匹配
    // 事件的 EventHandlerType；直接传方法组会被推断成 Action<object,object> 而在运行时抛
    // "Object of type Action`2 cannot be converted to EventHandler`1"。
    private object? _reflectedContext;
    private EventHandler<object?>? _reflectedHandler;

    private void OnDataContextChange(AvaloniaPropertyChangedEventArgs<object?> args)
    {
        if (args.OldValue.Value is FAIDialogContext oldContext) oldContext.RequestClose -= OnContextRequestClose;
        if (args.NewValue.Value is FAIDialogContext newContext) newContext.RequestClose += OnContextRequestClose;

        // 兼容仍实现 TioUi.Common.Interfaces.IDialogContext 的 ViewModel：
        // 库不能引用 TioUi 程序集，因此用反射按事件名订阅 RequestClose。
        // 这样 Cancel() 触发的 RequestClose 能关闭 FA 对话框（之前接口分裂导致点了不关）。
        UnsubscribeReflected();
        var dc = args.NewValue.Value;
        if (dc is not null and not FAIDialogContext)
        {
            var ev = dc.GetType().GetEvent("RequestClose");
            if (ev is not null && ev.EventHandlerType == typeof(EventHandler<object?>))
            {
                // 显式构造正确类型的委托，不能传方法组（会被推断成 Action<object,object>）
                _reflectedHandler = OnContextRequestClose;
                ev.AddEventHandler(dc, _reflectedHandler);
                _reflectedContext = dc;
            }
        }
    }

    private void UnsubscribeReflected()
    {
        if (_reflectedContext is null) return;
        var ev = _reflectedContext.GetType().GetEvent("RequestClose");
        if (ev is not null && _reflectedHandler is not null)
            ev.RemoveEventHandler(_reflectedContext, _reflectedHandler);
        _reflectedContext = null;
        _reflectedHandler = null;
    }

    protected virtual void OnElementClosing(object? sender, object? args)
    {
        RaiseEvent(new FAResultEventArgs(ClosedEvent, args));
    }

    private void OnContextRequestClose(object? sender, object? args)
    {
        RaiseEvent(new FAResultEventArgs(ClosedEvent, args));
    }

    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromLogicalTree(e);
        UnsubscribeReflected();
        Content = null;
    }

    public Task<T?> ShowAsync<T>(CancellationToken? token = default)
    {
        IsShowAsync = true;
        var tcs = new TaskCompletionSource<T?>();
        token?.Register(() => { Dispatcher.UIThread.Invoke(Close); });

        void OnCloseHandler(object? sender, FAResultEventArgs? args)
        {
            IsShowAsync = false;
            if (args is not null)
                args.Handled = true;
            if (args?.Result is T result)
                tcs.SetResult(result);
            else
                tcs.SetResult(default);
            RemoveHandler(ClosedEvent, OnCloseHandler);
        }

        AddHandler(ClosedEvent, OnCloseHandler);
        return tcs.Task;
    }

    public abstract void Close();

    internal void BeginResizeDrag(WindowEdge windowEdge, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        _resizeDragging = true;
        _resizeDragStartPoint = e.GetPosition(this);
        _resizeDragStartBounds = Bounds;
        _windowEdge = windowEdge;
    }

    internal void BeginMoveDrag(PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        _resizeDragging = true;
        _resizeDragStartPoint = e.GetPosition(this);
        _resizeDragStartBounds = Bounds;
        _windowEdge = null;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ContainerPanel = this.FindAncestorOfType<Panel>();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        _resizeDragging = false;
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        _resizeDragging = false;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (!_resizeDragging || _windowEdge is null) return;
        var point = e.GetPosition(this);
        Vector diff = point - _resizeDragStartPoint;
        var left = Canvas.GetLeft(this);
        var top = Canvas.GetTop(this);
        var width = _windowEdge is WindowEdge.West or WindowEdge.NorthWest or WindowEdge.SouthWest
            ? Bounds.Width
            : _resizeDragStartBounds.Width;
        var height = _windowEdge is WindowEdge.North or WindowEdge.NorthEast or WindowEdge.NorthWest
            ? Bounds.Height
            : _resizeDragStartBounds.Height;
        var newBounds = CalculateNewBounds(left, top, width, height, diff, ContainerPanel?.Bounds, _windowEdge.Value);
        Canvas.SetLeft(this, newBounds.Left);
        Canvas.SetTop(this, newBounds.Top);
        SetCurrentValue(WidthProperty, newBounds.Width);
        SetCurrentValue(HeightProperty, newBounds.Height);
        AnchorAndUpdatePositionInfo();
    }

    private Rect CalculateNewBounds(double left, double top, double width, double height, Vector diff,
        Rect? containerBounds,
        WindowEdge windowEdge)
    {
        diff = CoerceDelta(left, top, width, height, diff, containerBounds, windowEdge);
        switch (windowEdge)
        {
            case WindowEdge.North:
                top += diff.Y;
                height -= diff.Y;
                break;
            case WindowEdge.NorthEast:
                top += diff.Y;
                width += diff.X;
                height -= diff.Y;
                break;
            case WindowEdge.East:
                width += diff.X;
                break;
            case WindowEdge.SouthEast:
                width += diff.X;
                height += diff.Y;
                break;
            case WindowEdge.South:
                height += diff.Y;
                break;
            case WindowEdge.SouthWest:
                left += diff.X;
                width -= diff.X;
                height += diff.Y;
                break;
            case WindowEdge.West:
                left += diff.X;
                width -= diff.X;
                break;
            case WindowEdge.NorthWest:
                left += diff.X;
                top += diff.Y;
                width -= diff.X;
                height -= diff.Y;
                break;
        }

        return new Rect(left, top, width, height);
    }

    private Vector CoerceDelta(double left, double top, double width, double height, Vector diff, Rect? containerBounds,
        WindowEdge windowEdge)
    {
        if (containerBounds is null) return diff;
        var minX = windowEdge is WindowEdge.West or WindowEdge.NorthWest or WindowEdge.SouthWest
            ? -left
            : -width;
        var minY = windowEdge is WindowEdge.North or WindowEdge.NorthEast or WindowEdge.NorthWest
            ? -top
            : -height;
        var maxX = windowEdge is WindowEdge.West or WindowEdge.NorthWest or WindowEdge.SouthWest
            ? width - MinWidth
            : containerBounds.Value.Width - left - width;
        var maxY = windowEdge is WindowEdge.North or WindowEdge.NorthEast or WindowEdge.NorthWest
            ? height - MinWidth
            : containerBounds.Value.Height - top - height;
        return new Vector(MathHelpers.SafeClamp(diff.X, minX, maxX), MathHelpers.SafeClamp(diff.Y, minY, maxY));
    }

    protected internal abstract void AnchorAndUpdatePositionInfo();
}