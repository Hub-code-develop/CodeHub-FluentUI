using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using System.Windows.Input;
using TioUi.Common;
using TioUi.Common.Classes;
using TioUi.Common.Helpers;
using TioUi.Common.Interfaces;

namespace FluentAvalonia.UI.Controls;

[TemplatePart(PART_YesButton, typeof(Button))]
[TemplatePart(PART_NoButton, typeof(Button))]
[TemplatePart(PART_OKButton, typeof(Button))]
[TemplatePart(PART_CancelButton, typeof(Button))]
public class FAStandardDrawerControl : FADrawerControlBase
{
    public const string PART_YesButton = "PART_YesButton";
    public const string PART_NoButton = "PART_NoButton";
    public const string PART_OKButton = "PART_OKButton";
    public const string PART_CancelButton = "PART_CancelButton";

    public static readonly StyledProperty<FADialogButton> ButtonsProperty =
        AvaloniaProperty.Register<FAStandardDrawerControl, FADialogButton>(
            nameof(Buttons), FADialogButton.OKCancel);

    public static readonly StyledProperty<FADialogMode> ModeProperty =
        AvaloniaProperty.Register<FAStandardDrawerControl, FADialogMode>(
            nameof(Mode), FADialogMode.None);

    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<FAStandardDrawerControl, string?>(
            nameof(Title));

    public static readonly StyledProperty<ICommand?> TitleCommandProperty =
        AvaloniaProperty.Register<FAStandardDrawerControl, ICommand?>(nameof(TitleCommand));

    private Button? _cancelButton;
    private Button? _noButton;
    private Button? _okButton;

    private Button? _yesButton;

    public FADialogButton Buttons
    {
        get => GetValue(ButtonsProperty);
        set => SetValue(ButtonsProperty, value);
    }

    public FADialogMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// 标题被点击时执行的可选命令。
    /// </summary>
    public ICommand? TitleCommand
    {
        get => GetValue(TitleCommandProperty);
        set => SetValue(TitleCommandProperty, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        Button.ClickEvent.RemoveHandler(OnDefaultButtonClick, _yesButton, _noButton, _okButton, _cancelButton);
        _yesButton = e.NameScope.Find<Button>(PART_YesButton);
        _noButton = e.NameScope.Find<Button>(PART_NoButton);
        _okButton = e.NameScope.Find<Button>(PART_OKButton);
        _cancelButton = e.NameScope.Find<Button>(PART_CancelButton);
        Button.ClickEvent.AddHandler(OnDefaultButtonClick, _yesButton, _noButton, _okButton, _cancelButton);
        SetButtonVisibility();
    }

    private void SetButtonVisibility()
    {
        var closeButtonVisible =
            IsCloseButtonVisible ?? (DataContext is FAIDialogContext || Buttons != FADialogButton.YesNo);
        IsHitTestVisibleProperty.SetValue(closeButtonVisible, _closeButton);
        if (!closeButtonVisible)
        {
            OpacityProperty.SetValue(0, _closeButton);
        }

        switch (Buttons)
        {
            case FADialogButton.None:
                IsVisibleProperty.SetValue(false, _okButton, _cancelButton, _yesButton, _noButton);
                break;
            case FADialogButton.OK:
                IsVisibleProperty.SetValue(true, _okButton);
                IsVisibleProperty.SetValue(false, _cancelButton, _yesButton, _noButton);
                break;
            case FADialogButton.OKCancel:
                IsVisibleProperty.SetValue(true, _okButton, _cancelButton);
                IsVisibleProperty.SetValue(false, _yesButton, _noButton);
                break;
            case FADialogButton.YesNo:
                IsVisibleProperty.SetValue(false, _okButton, _cancelButton);
                IsVisibleProperty.SetValue(true, _yesButton, _noButton);
                break;
            case FADialogButton.YesNoCancel:
                IsVisibleProperty.SetValue(false, _okButton);
                IsVisibleProperty.SetValue(true, _cancelButton, _yesButton, _noButton);
                break;
        }
    }

    private void OnDefaultButtonClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            if (button == _okButton)
                OnElementClosing(this, FADialogResult.OK);
            else if (button == _cancelButton)
                OnElementClosing(this, FADialogResult.Cancel);
            else if (button == _yesButton)
                OnElementClosing(this, FADialogResult.Yes);
            else if (button == _noButton) OnElementClosing(this, FADialogResult.No);
        }
    }

    public override void Close()
    {
        if (DataContext is FAIDialogContext context)
        {
            context.Close();
        }
        else
        {
            var result = Buttons switch
            {
                FADialogButton.None => FADialogResult.None,
                FADialogButton.OK => FADialogResult.OK,
                FADialogButton.OKCancel => FADialogResult.Cancel,
                FADialogButton.YesNo => FADialogResult.No,
                FADialogButton.YesNoCancel => FADialogResult.Cancel,
                _ => FADialogResult.None
            };
            RaiseEvent(new FAResultEventArgs(ClosedEvent, result));
        }
    }

    protected internal override void AnchorAndUpdatePositionInfo()
    {
        // throw new NotImplementedException();
    }
}
