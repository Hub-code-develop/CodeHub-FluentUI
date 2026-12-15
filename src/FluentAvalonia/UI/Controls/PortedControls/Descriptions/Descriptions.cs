using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Metadata;
using TioUi.Common;

namespace FluentAvalonia.UI.Controls;

[PseudoClasses(PC_FixedWidth)]
public class FADescriptions : ItemsControl
{
    public const string PC_FixedWidth = ":fixed-width";

    public static readonly StyledProperty<IDataTemplate?> LabelTemplateProperty =
        FALabeledContentControl.LabelTemplateProperty.AddOwner<FADescriptions>();

    public static readonly StyledProperty<BindingBase?> LabelMemberBindingProperty =
        AvaloniaProperty.Register<FADescriptions, BindingBase?>(
            nameof(LabelMemberBinding));

    public static readonly StyledProperty<Position> LabelPositionProperty =
        FADescriptionsItem.LabelPositionProperty.AddOwner<FADescriptions>();

    public static readonly StyledProperty<GridLength> LabelWidthProperty =
        AvaloniaProperty.Register<FADescriptions, GridLength>(nameof(LabelWidth));

    public static readonly StyledProperty<ItemAlignment> ItemAlignmentProperty =
        FADescriptionsItem.ItemAlignmentProperty.AddOwner<FADescriptions>();

    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<FADescriptions, Orientation>(nameof(Orientation), Orientation.Vertical);

    private IDataTemplate? _labelDisplayMemberItemTemplate;

    private IDataTemplate? _valueDisplayMemberItemTemplate;

    static FADescriptions()
    {
        LabelWidthProperty.Changed.AddClassHandler<FADescriptions>((x, args) => x.OnLabelWidthChanged(args));
        ItemAlignmentProperty.Changed.AddClassHandler<FADescriptions, ItemAlignment>((x, args) =>
            x.OnItemAlignmentChanged(args));
    }

    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public IDataTemplate? LabelTemplate
    {
        get => GetValue(LabelTemplateProperty);
        set => SetValue(LabelTemplateProperty, value);
    }

    [AssignBinding]
    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public BindingBase? LabelMemberBinding
    {
        get => GetValue(LabelMemberBindingProperty);
        set => SetValue(LabelMemberBindingProperty, value);
    }

    /// <summary>
    /// The position of the header relative to the content. Only Top and Left are supported.
    /// </summary>
    public Position LabelPosition
    {
        get => GetValue(LabelPositionProperty);
        set => SetValue(LabelPositionProperty, value);
    }

    public GridLength LabelWidth
    {
        get => GetValue(LabelWidthProperty);
        set => SetValue(LabelWidthProperty, value);
    }

    public ItemAlignment ItemAlignment
    {
        get => GetValue(ItemAlignmentProperty);
        set => SetValue(ItemAlignmentProperty, value);
    }

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    private void OnItemAlignmentChanged(AvaloniaPropertyChangedEventArgs<ItemAlignment> args)
    {
        PseudoClasses.Set(PC_FixedWidth, args.GetNewValue<ItemAlignment>() != ItemAlignment.Plain);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        PseudoClasses.Set(PC_FixedWidth, this.ItemAlignment != ItemAlignment.Plain);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LabelMemberBindingProperty)
        {
            if (change.NewValue != null && LabelTemplate != null)
                throw new InvalidOperationException("Cannot set both LabelMemberBinding and LabelTemplate.");
            _labelDisplayMemberItemTemplate = null;
            RefreshContainers();
        }

        if (change.Property == LabelTemplateProperty)
        {
            if (change.NewValue != null && LabelMemberBinding != null)
            {
                throw new InvalidOperationException("Cannot set both LabelMemberBinding and LabelTemplate.");
            }

            RefreshContainers();
        }
    }

    private void OnLabelWidthChanged(AvaloniaPropertyChangedEventArgs e)
    {
        foreach (var item in this.GetLogicalDescendants().OfType<FADescriptionsItem>())
        {
            item.LabelWidth = LabelWidth.IsAbsolute ? LabelWidth.Value : double.NaN;
        }
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new FADescriptionsItem();
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is not FADescriptionsItem descriptionItem) return;
        if (container == item) return;
        SetupBindings(descriptionItem, item);
    }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = null;
        if (item is not FADescriptionsItem descriptionItem) return true;
        SetupBindings(descriptionItem, null);
        return false;
    }

    private void SetupBindings(FADescriptionsItem container, object? item)
    {
        var effectiveLabelTemplate = GetLabelTemplate();
        if (effectiveLabelTemplate is not null && !container.IsSet(FALabeledContentControl.LabelTemplateProperty))
        {
            container.LabelTemplate = effectiveLabelTemplate;
        }

        var effectiveContentTemplate = GetContentTemplate();
        if (effectiveContentTemplate is not null && !container.IsSet(ContentControl.ContentTemplateProperty))
        {
            container.ContentTemplate = effectiveContentTemplate;
        }

        if (!container.IsSet(FALabeledContentControl.LabelProperty))
        {
            container.Label = item;
        }

        if (!container.IsSet(LabelPositionProperty))
        {
            container[!LabelPositionProperty] = this[!LabelPositionProperty];
        }

        if (!container.IsSet(FADescriptionsItem.ItemAlignmentProperty))
        {
            container[!FADescriptionsItem.ItemAlignmentProperty] = this[!ItemAlignmentProperty];
        }

        if (!container.IsSet(FADescriptionsItem.LabelWidthProperty))
        {
            container.LabelWidth = LabelWidth.IsAbsolute ? LabelWidth.Value : double.NaN;
        }
    }

    private IDataTemplate? GetContentTemplate()
    {
        IDataTemplate? itemTemplate = this.ItemTemplate;
        if (itemTemplate != null)
            return itemTemplate;
        if (this._valueDisplayMemberItemTemplate == null)
        {
            BindingBase? binding = this.DisplayMemberBinding;
            if (binding != null)
                _valueDisplayMemberItemTemplate =
                    new FuncDataTemplate<object>((o, s) => new TextBlock { [!TextBlock.TextProperty] = binding });
        }

        return _valueDisplayMemberItemTemplate;
    }

    private IDataTemplate? GetLabelTemplate()
    {
        IDataTemplate? itemTemplate = this.LabelTemplate;
        if (itemTemplate != null)
            return itemTemplate;
        if (this._labelDisplayMemberItemTemplate == null)
        {
            BindingBase? binding = this.LabelMemberBinding;
            if (binding != null)
                _labelDisplayMemberItemTemplate =
                    new FuncDataTemplate<object>((o, s) => new TextBlock { [!TextBlock.TextProperty] = binding });
        }

        return _labelDisplayMemberItemTemplate;
    }
}