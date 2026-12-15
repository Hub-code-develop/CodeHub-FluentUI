using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Reactive;
using Avalonia.VisualTree;
using TioUi.Common;
using TioUi.Common.Helpers;

namespace FluentAvalonia.UI.Controls;

[PseudoClasses(PC_Horizontal, PC_NoLabel)]
[TemplatePart(PART_Label, typeof(Label))]
public class FAFormItem : ContentControl
{
    public const string PART_Label = "PART_Label";
    public const string PC_Horizontal = ":horizontal";
    public const string PC_NoLabel = ":no-label";

    public static readonly StyledProperty<double> LabelWidthProperty = AvaloniaProperty.Register<FAFormItem, double>(
        nameof(LabelWidth));

    public static readonly StyledProperty<HorizontalAlignment> LabelAlignmentProperty =
        AvaloniaProperty.Register<FAFormItem, HorizontalAlignment>(
            nameof(LabelAlignment));

    private List<IDisposable> _formSubscriptions = new List<IDisposable>();

    private Label? _label;

    static FAFormItem()
    {
        NoLabelProperty.AffectsPseudoClass<FAFormItem>(PC_NoLabel);
        LabelProperty.Changed.AddClassHandler<FAFormItem>((o, e) => o.SetLabelTarget());
        ContentProperty.Changed.AddClassHandler<FAFormItem>((o, e) => o.SetLabelTarget());
    }

    public double LabelWidth
    {
        get => GetValue(LabelWidthProperty);
        set => SetValue(LabelWidthProperty, value);
    }

    public HorizontalAlignment LabelAlignment
    {
        get => GetValue(LabelAlignmentProperty);
        set => SetValue(LabelAlignmentProperty, value);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        var form = this.GetVisualAncestors().OfType<FAForm>().FirstOrDefault();
        if (form is not null)
        {
            _formSubscriptions.Clear();
            var labelSubscription = form
                .GetObservable(FAForm.LabelWidthProperty)
                .Subscribe(new AnonymousObserver<GridLength>(length =>
                {
                    LabelWidth = length.IsAbsolute ? length.Value : double.NaN;
                }));
            var positionSubscription = form
                .GetObservable(FAForm.LabelPositionProperty)
                .Subscribe(new AnonymousObserver<Position>(position =>
                {
                    PseudoClasses.Set(PC_Horizontal, position == Position.Left);
                }));
            var alignmentSubscription = form
                .GetObservable(FAForm.LabelAlignmentProperty)
                .Subscribe(new AnonymousObserver<HorizontalAlignment>(alignment => { LabelAlignment = alignment; }));
            _formSubscriptions.Add(labelSubscription);
            _formSubscriptions.Add(positionSubscription);
            _formSubscriptions.Add(alignmentSubscription);
        }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _label = e.NameScope.Find<Label>(PART_Label);
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        SetLabelTarget();
    }

    private void SetLabelTarget()
    {
        if (_label is null) return;
        // Set it directly if content is a control, this is faster than looking up logical tree. 
        if (Content is InputElement input)
        {
            _label.Target = input;
        }
        else
        {
            var logical = this.LogicalChildren.OfType<InputElement>().FirstOrDefault(a => a.Focusable);
            if (logical is not null)
            {
                _label.Target = logical;
            }
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        foreach (var subscription in _formSubscriptions)
        {
            subscription.Dispose();
        }
    }

    #region Attached Properties

    public static readonly AttachedProperty<object?> LabelProperty =
        AvaloniaProperty.RegisterAttached<FAFormItem, Control, object?>("Label");

    public static void SetLabel(Control obj, object? value) => obj.SetValue(LabelProperty, value);
    public static object? GetLabel(Control obj) => obj.GetValue(LabelProperty);


    public static readonly AttachedProperty<bool> IsRequiredProperty =
        AvaloniaProperty.RegisterAttached<FAFormItem, Control, bool>("IsRequired");

    public static void SetIsRequired(Control obj, bool value) => obj.SetValue(IsRequiredProperty, value);
    public static bool GetIsRequired(Control obj) => obj.GetValue(IsRequiredProperty);

    public static readonly AttachedProperty<bool> NoLabelProperty =
        AvaloniaProperty.RegisterAttached<FAFormItem, Control, bool>("NoLabel");

    public static void SetNoLabel(Control obj, bool value) => obj.SetValue(NoLabelProperty, value);
    public static bool GetNoLabel(Control obj) => obj.GetValue(NoLabelProperty);

    #endregion
}