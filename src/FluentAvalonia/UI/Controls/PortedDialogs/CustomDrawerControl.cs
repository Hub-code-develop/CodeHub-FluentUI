using Avalonia.Controls.Primitives;
using TioUi.Common.Interfaces;

namespace FluentAvalonia.UI.Controls;

public class FACustomDrawerControl : FADrawerControlBase
{
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        if (_closeButton is not null)
        {
            _closeButton.IsVisible = IsCloseButtonVisible ?? true;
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
            OnElementClosing(this, null);
        }
    }

    protected internal override void AnchorAndUpdatePositionInfo()
    {
        // throw new NotImplementedException();
    }
}