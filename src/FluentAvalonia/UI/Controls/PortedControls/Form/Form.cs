using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Layout;
using TioUi.Common;
using TioUi.Common.Interfaces;

namespace FluentAvalonia.UI.Controls;

[PseudoClasses(PC_FixedWidth)]
public class FAForm : ItemsControl
{
    public const string PC_FixedWidth = ":fixed-width";

    public static readonly StyledProperty<GridLength> LabelWidthProperty = AvaloniaProperty.Register<FAForm, GridLength>(
        nameof(LabelWidth));

    public static readonly StyledProperty<Position> LabelPositionProperty = AvaloniaProperty.Register<FAForm, Position>(
        nameof(LabelPosition), defaultValue: Position.Top);

    public static readonly StyledProperty<HorizontalAlignment> LabelAlignmentProperty =
        AvaloniaProperty.Register<FAForm, HorizontalAlignment>(
            nameof(LabelAlignment), defaultValue: HorizontalAlignment.Left);

    static FAForm()
    {
        LabelWidthProperty.Changed.AddClassHandler<FAForm, GridLength>((x, args) => x.LabelWidthChanged(args));
    }

    /// <summary>
    /// Behavior:
    /// <para>Fixed Width: all labels are with fixed length. </para>
    /// <para>Star: all labels are aligned by max length. </para>
    /// <para>Auto: labels are not aligned. </para>
    /// </summary>
    public GridLength LabelWidth
    {
        get => GetValue(LabelWidthProperty);
        set => SetValue(LabelWidthProperty, value);
    }

    public Position LabelPosition
    {
        get => GetValue(LabelPositionProperty);
        set => SetValue(LabelPositionProperty, value);
    }

    public HorizontalAlignment LabelAlignment
    {
        get => GetValue(LabelAlignmentProperty);
        set => SetValue(LabelAlignmentProperty, value);
    }

    private void LabelWidthChanged(AvaloniaPropertyChangedEventArgs<GridLength> args)
    {
        var newValue = args.NewValue.Value;
        bool isFixed = newValue.IsStar || newValue.IsAbsolute;
        PseudoClasses.Set(PC_FixedWidth, isFixed);
    }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = null;
        return item is not FAFormItem && item is not FAFormGroup;
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        if (item is not Control control)
        {
            if (item is IFormGroup) return new FAFormGroup();
            return new FAFormItem();
        }

        return new FAFormItem()
        {
            Content = control,
            [!FAFormItem.LabelProperty] = control[!FAFormItem.LabelProperty],
            [!FAFormItem.IsRequiredProperty] = control[!FAFormItem.IsRequiredProperty],
            [!FAFormItem.NoLabelProperty] = control[!FAFormItem.NoLabelProperty],
        };
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is FAFormItem formItem && !formItem.IsSet(ContentControl.ContentTemplateProperty))
        {
            formItem.ContentTemplate = ItemTemplate;
        }

        if (container is FAFormGroup group && !group.IsSet(ItemTemplateProperty))
        {
            group.ItemTemplate = ItemTemplate;
        }
    }
}