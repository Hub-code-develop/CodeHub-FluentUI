using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using TioUi.Common.Helpers;
using TioUi.Common.Interfaces;

namespace FluentAvalonia.UI.Controls;

[TemplatePart(PART_CloseButton, typeof(Button))]
[TemplatePart(PART_TitleArea, typeof(Panel))]
public class FACustomDialogWindow : Window
{
    public const string PART_CloseButton = "PART_CloseButton";
    public const string PART_TitleArea = "PART_TitleArea";

    public static readonly StyledProperty<bool> IsManagedResizerVisibleProperty =
        AvaloniaProperty.Register<FACustomDialogWindow, bool>(
            nameof(IsManagedResizerVisible));

    protected internal Button? _closeButton;

    private Panel? _titleArea;

    static FACustomDialogWindow()
    {
        DataContextProperty.Changed.AddClassHandler<FACustomDialogWindow, object?>((window, e) =>
            window.OnDataContextChange(e));
    }

    public bool IsManagedResizerVisible
    {
        get => GetValue(IsManagedResizerVisibleProperty);
        set => SetValue(IsManagedResizerVisibleProperty, value);
    }

    public bool CanDragMove { get; set; } = true;
    internal bool? IsCloseButtonVisible { get; set; }

    protected override Type StyleKeyOverride { get; } = typeof(FACustomDialogWindow);


    private void OnDataContextChange(AvaloniaPropertyChangedEventArgs<object?> args)
    {
        if (args.OldValue.Value is FAIDialogContext oldContext) oldContext.RequestClose -= OnContextRequestClose;

        if (args.NewValue.Value is FAIDialogContext newContext) newContext.RequestClose += OnContextRequestClose;
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        Button.ClickEvent.RemoveHandler(OnCloseButtonClicked, _closeButton);
        _titleArea?.RemoveHandler(PointerPressedEvent, OnTitlePointerPressed);
        _closeButton = e.NameScope.Find<Button>(PART_CloseButton);
        IsVisibleProperty.SetValue(IsCloseButtonVisible ?? true, _closeButton);
        Button.ClickEvent.AddHandler(OnCloseButtonClicked, _closeButton);
        _titleArea = e.NameScope.Find<Panel>(PART_TitleArea);
        IsHitTestVisibleProperty.SetValue(CanDragMove, _titleArea);
        _titleArea?.AddHandler(PointerPressedEvent, OnTitlePointerPressed, RoutingStrategies.Bubble);
    }

    private void OnContextRequestClose(object? sender, object? args)
    {
        Close(args);
    }

    protected virtual void OnCloseButtonClicked(object? sender, RoutedEventArgs args)
    {
        if (DataContext is FAIDialogContext context)
            context.Close();
        else
            Close(null);
    }

    private void OnTitlePointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (CanDragMove)
            BeginMoveDrag(e);
    }
}