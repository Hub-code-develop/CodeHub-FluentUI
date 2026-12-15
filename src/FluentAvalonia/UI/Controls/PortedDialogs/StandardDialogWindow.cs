using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using TioUi.Common;
using TioUi.Common.Helpers;
using TioUi.Common.Interfaces;

namespace FluentAvalonia.UI.Controls;

[TemplatePart(PART_YesButton, typeof(Button))]
[TemplatePart(PART_NoButton, typeof(Button))]
[TemplatePart(PART_OKButton, typeof(Button))]
[TemplatePart(PART_CancelButton, typeof(Button))]
public class FAStandardDialogWindow : FACustomDialogWindow
{
    public const string PART_YesButton = "PART_YesButton";
    public const string PART_NoButton = "PART_NoButton";
    public const string PART_OKButton = "PART_OKButton";
    public const string PART_CancelButton = "PART_CancelButton";

    public static readonly StyledProperty<FADialogButton> ButtonsProperty =
        AvaloniaProperty.Register<FAStandardDialogWindow, FADialogButton>(
            nameof(Buttons));

    public static readonly StyledProperty<FADialogMode> ModeProperty =
        AvaloniaProperty.Register<FAStandardDialogWindow, FADialogMode>(
            nameof(Mode));

    public string? OverrideOkButtonText { get; set; }
    public string? OverrideCancelButtonText { get; set; }
    public string? OverrideYesButtonText { get; set; }
    public string? OverrideNoButtonText { get; set; }

    private Button? _cancelButton;
    private Button? _noButton;
    private Button? _okButton;

    private Button? _yesButton;
    protected override Type StyleKeyOverride { get; } = typeof(FAStandardDialogWindow);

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

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        Button.ClickEvent.RemoveHandler(OnDefaultClose, _okButton, _cancelButton, _yesButton, _noButton);
        _okButton = e.NameScope.Find<Button>(PART_OKButton);
        _cancelButton = e.NameScope.Find<Button>(PART_CancelButton);
        _yesButton = e.NameScope.Find<Button>(PART_YesButton);
        _noButton = e.NameScope.Find<Button>(PART_NoButton);
        Button.ClickEvent.AddHandler(OnDefaultClose, _okButton, _cancelButton, _yesButton, _noButton);
        SetButtonVisibility();

        if (OverrideOkButtonText != null)
            _okButton.Content = OverrideOkButtonText;
        if (OverrideCancelButtonText != null)
            _cancelButton.Content = OverrideCancelButtonText;
        if (OverrideYesButtonText != null)
            _yesButton.Content = OverrideYesButtonText;
        if (OverrideNoButtonText != null)
            _noButton.Content = OverrideNoButtonText;
    }

    private void OnDefaultClose(object? sender, RoutedEventArgs e)
    {
        if (Equals(sender, _yesButton))
            Close(FADialogResult.Yes);
        else if (Equals(sender, _noButton))
            Close(FADialogResult.No);
        else if (Equals(sender, _okButton))
            Close(FADialogResult.OK);
        else if (Equals(sender, _cancelButton))
            Close(FADialogResult.Cancel);
    }

    private void SetButtonVisibility()
    {
        // Close button should be hidden instead if invisible to retain layout. 
        IsVisibleProperty.SetValue(true, _closeButton);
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

    protected override void OnCloseButtonClicked(object? sender, RoutedEventArgs args)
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
            Close(result);
        }
    }
}