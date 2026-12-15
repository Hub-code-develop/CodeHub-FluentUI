using Avalonia;
using Avalonia.Controls;

namespace FluentAvalonia.UI.Controls;

public class FAExpander : Expander
{
    public static readonly StyledProperty<Thickness> IconMarginProperty =
        AvaloniaProperty.Register<FAExpander, Thickness>(nameof(IconMargin), new Thickness(10, 0, 0, 0));

    public Thickness IconMargin
    {
        get => GetValue(IconMarginProperty);
        set => SetValue(IconMarginProperty, value);
    }

    public static readonly StyledProperty<Thickness> HeaderPaddingProperty =
        AvaloniaProperty.Register<FAExpander, Thickness>(nameof(HeaderPadding), new Thickness(0));

    public Thickness HeaderPadding
    {
        get => GetValue(HeaderPaddingProperty);
        set => SetValue(HeaderPaddingProperty, value);
    }

    public static readonly StyledProperty<Thickness> HeaderMarginProperty =
        AvaloniaProperty.Register<FAExpander, Thickness>(nameof(HeaderMargin), new Thickness(0));

    public Thickness HeaderMargin
    {
        get => GetValue(HeaderMarginProperty);
        set => SetValue(HeaderMarginProperty, value);
    }
    
    public static readonly StyledProperty<double> IconWidthProperty =
        AvaloniaProperty.Register<FAExpander, double>(nameof(IconWidth), 10.0);

    public double IconWidth
    {
        get => GetValue(IconWidthProperty);
        set => SetValue(IconWidthProperty, value);
    }

    public static readonly StyledProperty<double> IconHeightProperty =
        AvaloniaProperty.Register<FAExpander, double>(nameof(IconHeight), 10.0);

    public double IconHeight
    {
        get => GetValue(IconHeightProperty);
        set => SetValue(IconHeightProperty, value);
    }

    public static readonly StyledProperty<double> HeaderHeightProperty =
        AvaloniaProperty.Register<FAExpander, double>(nameof(HeaderHeight), 32.0);

    public double HeaderHeight
    {
        get => GetValue(HeaderHeightProperty);
        set => SetValue(HeaderHeightProperty, value);
    }

    public static readonly DirectProperty<FAExpander, Thickness> UpMarginProperty =
        AvaloniaProperty.RegisterDirect<FAExpander, Thickness>(nameof(UpMargin), o => o.UpMargin);

    public static readonly DirectProperty<FAExpander, Thickness> DownMarginProperty =
        AvaloniaProperty.RegisterDirect<FAExpander, Thickness>(nameof(DownMargin), o => o.DownMargin);

    public static readonly DirectProperty<FAExpander, Thickness> LeftMarginProperty =
        AvaloniaProperty.RegisterDirect<FAExpander, Thickness>(nameof(LeftMargin), o => o.LeftMargin);

    public static readonly DirectProperty<FAExpander, Thickness> RightMarginProperty =
        AvaloniaProperty.RegisterDirect<FAExpander, Thickness>(nameof(RightMargin), o => o.RightMargin);

    private Thickness _upMargin;
    private Thickness _downMargin;
    private Thickness _leftMargin;
    private Thickness _rightMargin;

    public Thickness UpMargin => _upMargin;
    public Thickness DownMargin => _downMargin;
    public Thickness LeftMargin => _leftMargin;
    public Thickness RightMargin => _rightMargin;

    static FAExpander()
    {
        HeaderHeightProperty.Changed.AddClassHandler<FAExpander>((x, e) => x.UpdateAllMargins());
    }

    public FAExpander()
    {
        UpdateAllMargins();
    }

    private void UpdateAllMargins()
    {
        double h = HeaderHeight;
        SetAndRaise(UpMarginProperty, ref _upMargin, new Thickness(0, 0, 0, h));
        SetAndRaise(DownMarginProperty, ref _downMargin, new Thickness(0, h, 0, 0));
        SetAndRaise(LeftMarginProperty, ref _leftMargin, new Thickness(0, 0, h, 0));
        SetAndRaise(RightMarginProperty, ref _rightMargin, new Thickness(h, 0, 0, 0));
    }
}