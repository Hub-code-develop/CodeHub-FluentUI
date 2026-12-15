using Avalonia;
using Avalonia.Controls.Primitives;
using TioUi.Common.Helpers;
using TioUi.Common.Interfaces;

namespace FluentAvalonia.UI.Controls;

public class FACustomDialogControl : FADialogControlBase
{
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        var closeButtonVisible = IsCloseButtonVisible ?? DataContext is FAIDialogContext;
        IsHitTestVisibleProperty.SetValue(closeButtonVisible, _closeButton);
        if (!closeButtonVisible) OpacityProperty.SetValue(0, _closeButton);
    }

    public override void Close()
    {
        if (DataContext is FAIDialogContext context)
            context.Close();
        else
            OnElementClosing(this, null);
    }
}