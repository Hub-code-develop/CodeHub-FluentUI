using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace FluentAvalonia.UI.Controls;

/// <summary>
/// Fluent 滚动视图：基于原生 <see cref="ScrollViewer"/>，保留 TioUi ScrollView 的
/// 属性名（ScrollMode 等）以兼容现有 XAML。视觉由 Fluent 主题的 ScrollViewer 提供。
/// </summary>
public class FAScrollView : ScrollViewer
{
    public static readonly StyledProperty<ScrollMode> VerticalScrollModeProperty =
        AvaloniaProperty.Register<FAScrollView, ScrollMode>(nameof(VerticalScrollMode), ScrollMode.Auto);

    public static readonly StyledProperty<ScrollMode> HorizontalScrollModeProperty =
        AvaloniaProperty.Register<FAScrollView, ScrollMode>(nameof(HorizontalScrollMode), ScrollMode.Auto);

    public ScrollMode VerticalScrollMode
    {
        get => GetValue(VerticalScrollModeProperty);
        set => SetValue(VerticalScrollModeProperty, value);
    }

    public ScrollMode HorizontalScrollMode
    {
        get => GetValue(HorizontalScrollModeProperty);
        set => SetValue(HorizontalScrollModeProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == VerticalScrollModeProperty)
            VerticalScrollBarVisibility = ToVisibility(change.GetNewValue<ScrollMode>());
        else if (change.Property == HorizontalScrollModeProperty)
            HorizontalScrollBarVisibility = ToVisibility(change.GetNewValue<ScrollMode>());
    }

    private static ScrollBarVisibility ToVisibility(ScrollMode mode) => mode switch
    {
        ScrollMode.Disabled => ScrollBarVisibility.Disabled,
        ScrollMode.Enabled => ScrollBarVisibility.Visible,
        _ => ScrollBarVisibility.Auto
    };
}
