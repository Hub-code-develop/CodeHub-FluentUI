using Avalonia;
using Avalonia.Controls;

namespace FluentAvalonia.UI.Controls;

public class FALoadingIcon : ContentControl
{
    public static readonly StyledProperty<bool> IsLoadingProperty = AvaloniaProperty.Register<FALoadingIcon, bool>(
        nameof(IsLoading));

    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }
}