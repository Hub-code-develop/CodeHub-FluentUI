using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Mixins;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;
using TioUi.Common.Helpers;

namespace FluentAvalonia.UI.Controls;

/// <summary>
///     Navigation Menu Item
/// </summary>
[PseudoClasses(
    PC_Highlighted,
    PC_HorizontalCollapsed,
    PC_VerticalCollapsed,
    PC_FirstLevel,
    PC_Selector)]
public class FANavMenuItem : HeaderedItemsControl
{
    public const string PC_Highlighted = ":highlighted";
    public const string PC_FirstLevel = ":first-level";
    public const string PC_HorizontalCollapsed = ":horizontal-collapsed";
    public const string PC_VerticalCollapsed = ":vertical-collapsed";
    public const string PC_Selector = ":selector";

    public static readonly StyledProperty<object?> IconProperty = AvaloniaProperty.Register<FANavMenuItem, object?>(
        nameof(Icon));

    public static readonly StyledProperty<IDataTemplate?> IconTemplateProperty =
        AvaloniaProperty.Register<FANavMenuItem, IDataTemplate?>(
            nameof(IconTemplate));

    public static readonly StyledProperty<ICommand?> CommandProperty = Button.CommandProperty.AddOwner<FANavMenuItem>();

    public static readonly StyledProperty<object?> CommandParameterProperty =
        Button.CommandParameterProperty.AddOwner<FANavMenuItem>();

    public static readonly StyledProperty<bool> IsSelectedProperty =
        SelectingItemsControl.IsSelectedProperty.AddOwner<FANavMenuItem>();

    public static readonly RoutedEvent<RoutedEventArgs> IsSelectedChangedEvent =
        RoutedEvent.Register<SelectingItemsControl, RoutedEventArgs>("IsSelectedChanged", RoutingStrategies.Bubble);

    public static readonly DirectProperty<FANavMenuItem, bool> IsHighlightedProperty =
        AvaloniaProperty.RegisterDirect<FANavMenuItem, bool>(
            nameof(IsHighlighted), o => o.IsHighlighted, (o, v) => o.IsHighlighted = v,
            defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> IsHorizontalCollapsedProperty =
        FANavMenu.IsHorizontalCollapsedProperty.AddOwner<FANavMenuItem>();

    public static readonly StyledProperty<bool> IsVerticalCollapsedProperty =
        AvaloniaProperty.Register<FANavMenuItem, bool>(
            nameof(IsVerticalCollapsed));

    public static readonly StyledProperty<double> SubMenuIndentProperty =
        FANavMenu.SubMenuIndentProperty.AddOwner<FANavMenuItem>();

    internal static readonly DirectProperty<FANavMenuItem, int> LevelProperty =
        AvaloniaProperty.RegisterDirect<FANavMenuItem, int>(
            nameof(Level), o => o.Level, (o, v) => o.Level = v);

    public static readonly StyledProperty<bool> IsSeparatorProperty = AvaloniaProperty.Register<FANavMenuItem, bool>(
        nameof(IsSeparator));

    private bool _isHighlighted;
    private bool _isPointerDown = false;
    private int _level;
    private Panel? _overflowPanel;
    private Popup? _popup;

    static FANavMenuItem()
    {
        // SelectableMixin.Attach<FANavMenuItem>(IsSelectedProperty);
        PressedMixin.Attach<FANavMenuItem>();
        FocusableProperty.OverrideDefaultValue<FANavMenuItem>(true);
        LevelProperty.Changed.AddClassHandler<FANavMenuItem, int>((item, args) => item.OnLevelChange(args));
        IsHighlightedProperty.AffectsPseudoClass<FANavMenuItem>(PC_Highlighted);
        IsHorizontalCollapsedProperty.AffectsPseudoClass<FANavMenuItem>(PC_HorizontalCollapsed);
        IsVerticalCollapsedProperty.AffectsPseudoClass<FANavMenuItem>(PC_VerticalCollapsed);
        IsSelectedProperty.AffectsPseudoClass<FANavMenuItem>(PseudoClassName.PC_Selected, IsSelectedChangedEvent);
        IsHorizontalCollapsedProperty.Changed.AddClassHandler<FANavMenuItem, bool>((item, args) =>
            item.OnIsHorizontalCollapsedChanged(args));
    }

    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public IDataTemplate? IconTemplate
    {
        get => GetValue(IconTemplateProperty);
        set => SetValue(IconTemplateProperty, value);
    }

    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    public bool IsHighlighted
    {
        get => _isHighlighted;
        private set => SetAndRaise(IsHighlightedProperty, ref _isHighlighted, value);
    }

    public bool IsHorizontalCollapsed
    {
        get => GetValue(IsHorizontalCollapsedProperty);
        set => SetValue(IsHorizontalCollapsedProperty, value);
    }

    public bool IsVerticalCollapsed
    {
        get => GetValue(IsVerticalCollapsedProperty);
        set => SetValue(IsVerticalCollapsedProperty, value);
    }

    public double SubMenuIndent
    {
        get => GetValue(SubMenuIndentProperty);
        set => SetValue(SubMenuIndentProperty, value);
    }

    public int Level
    {
        get => _level;
        set => SetAndRaise(LevelProperty, ref _level, value);
    }

    public bool IsSeparator
    {
        get => GetValue(IsSeparatorProperty);
        set => SetValue(IsSeparatorProperty, value);
    }

    internal FANavMenu? RootMenu { get; private set; }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<FANavMenuItem>(item, out recycleKey);
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new FANavMenuItem();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        RootMenu = GetRootMenu();
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        SetCurrentValue(LevelProperty, CalculateDistanceFromLogicalParent<FANavMenu>(this));
        _popup = e.NameScope.Find<Popup>("PART_Popup");
        _overflowPanel = e.NameScope.Find<Panel>("PART_OverflowPanel");
        if (RootMenu is not null)
        {
            this.TryBind(IconProperty, RootMenu.IconBinding);
            this.TryBind(HeaderProperty, RootMenu.HeaderBinding);
            this.TryBind(ItemsSourceProperty, RootMenu.SubMenuBinding);
            this.TryBind(CommandProperty, RootMenu.CommandBinding);
            this[!IconTemplateProperty] = RootMenu[!FANavMenu.IconTemplateProperty];
            this[!HeaderTemplateProperty] = RootMenu[!FANavMenu.HeaderTemplateProperty];
            this[!SubMenuIndentProperty] = RootMenu[!FANavMenu.SubMenuIndentProperty];
            this[!IsHorizontalCollapsedProperty] = RootMenu[!FANavMenu.IsHorizontalCollapsedProperty];
        }
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        var root = ItemsPanelRoot;
        if (root is FAOverflowStackPanel stack)
        {
            stack.OverflowPanel = _overflowPanel;
            if (IsHorizontalCollapsed)
            {
                stack.MoveChildrenToOverflowPanel();
            }
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Handled) return;

        if (e.Key is Key.Enter)
        {
            if (IsSeparator)
            {
                e.Handled = true;
                return;
            }
            else if (ItemCount == 0)
            {
                SelectAndExecute();
                e.Handled = true;
                return;
            }
        }

        if (!IsHorizontalCollapsed)
        {
            var handler = e.Key switch
            {
                Key.Left => ApplyToItemOrRecursivelyIfCtrl(FocusAwareCollapseItem, e.KeyModifiers),
                Key.Right => ApplyToItemOrRecursivelyIfCtrl(ExpandItem, e.KeyModifiers),
                Key.Enter => ApplyToItemOrRecursivelyIfCtrl(IsVerticalCollapsed ? ExpandItem : CollapseItem,
                    e.KeyModifiers),
                Key.Subtract => FocusAwareCollapseItem,
                Key.Add => ExpandItem,
                Key.Divide => ApplyToSubtree(CollapseItem),
                Key.Multiply => ApplyToSubtree(ExpandItem),
                _ => null
            };

            if (handler is not null)
                e.Handled = handler(this);

            static bool ToggleCollapse(FANavMenuItem item, bool collapse)
            {
                if (item.ItemCount > 0 && item.IsVerticalCollapsed != collapse)
                {
                    item.SetCurrentValue(IsVerticalCollapsedProperty, collapse);
                    return true;
                }

                return false;
            }

            static bool ExpandItem(FANavMenuItem item) => ToggleCollapse(item, false);
            static bool CollapseItem(FANavMenuItem item) => ToggleCollapse(item, true);

            static bool FocusAwareCollapseItem(FANavMenuItem item)
            {
                if (item.ItemCount > 0 && !item.IsVerticalCollapsed)
                {
                    if (item.IsFocused)
                        item.SetCurrentValue(IsVerticalCollapsedProperty, true);
                    else
                        item.Focus(NavigationMethod.Directional);

                    return true;
                }

                return false;
            }

            static Func<FANavMenuItem, bool> ApplyToItemOrRecursivelyIfCtrl(Func<FANavMenuItem, bool> f,
                KeyModifiers keyModifiers) => keyModifiers.HasFlag(KeyModifiers.Control)
                ? ApplyToSubtree(f)
                : f;

            static Func<FANavMenuItem, bool> ApplyToSubtree(Func<FANavMenuItem, bool> f) => i => Subtree(i)
                .ToList()
                .Select(i => f(i))
                .Aggregate(false, (p, c) => p || c);

            static IEnumerable<FANavMenuItem> Subtree(FANavMenuItem item)
            {
                yield return item;

                var children = item.LogicalChildren
                    .OfType<FANavMenuItem>()
                    .SelectMany(child => Subtree(child));
                foreach (var child in children) yield return child;
            }
        }
        else if (e.Key is Key.Right or Key.Enter)
        {
            TogglePopup(e.Source, true, true);
        }
        else if (e.Key is Key.Left or Key.Escape)
        {
            TogglePopup(e.Source, false, false);
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        if (IsSeparator)
        {
            e.Handled = true;
            return;
        }

        base.OnPointerPressed(e);
        if (e.Handled) return;

        var p = e.GetCurrentPoint(this);
        if (p.Properties.PointerUpdateKind is not PointerUpdateKind.LeftButtonPressed) return;

        if (p.Pointer.Type == PointerType.Mouse)
            ActivateMenuItem(e);
        else
            _isPointerDown = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (e.Handled || !_isPointerDown) return;

        _isPointerDown = false;

        if (e.InitialPressMouseButton is MouseButton.Left)
        {
            var point = e.GetCurrentPoint(this);
            if (new Rect(Bounds.Size).ContainsExclusive(point.Position) && e.Pointer.Type == PointerType.Touch)
                ActivateMenuItem(e);
        }
    }

    private void OnIsHorizontalCollapsedChanged(AvaloniaPropertyChangedEventArgs<bool> args)
    {
        if (args.NewValue.Value)
        {
            if (ItemsPanelRoot is FAOverflowStackPanel s) s.MoveChildrenToOverflowPanel();
        }
        else
        {
            if (ItemsPanelRoot is FAOverflowStackPanel s) s.MoveChildrenToMainPanel();
        }
    }

    private void OnLevelChange(AvaloniaPropertyChangedEventArgs<int> args)
    {
        PseudoClasses.Set(PC_FirstLevel, args.NewValue.Value == 1);
    }

    public FANavMenuItem? CollapsedAwareContainerFromIndex(int index) =>
        IsHorizontalCollapsed && _overflowPanel is not null
            ? index >= 0 && index < _overflowPanel.Children.Count
                ? (FANavMenuItem?)_overflowPanel.Children[index]
                : null
            : (FANavMenuItem?)ContainerFromIndex(index);

    public FANavMenuItem? CollapsedAwareContainerFromItem(object item)
    {
        var index = Items.IndexOf(item);
        return index >= 0 ? CollapsedAwareContainerFromIndex(index) : null;
    }

    public int CollapsedAwareIndexFromContainer(FANavMenuItem container) =>
        IsHorizontalCollapsed && _overflowPanel is not null
            ? _overflowPanel.Children.IndexOf(container)
            : IndexFromContainer((Control)container);

    public object? CollapsedAwareItemFromContainer(FANavMenuItem container)
    {
        var index = CollapsedAwareIndexFromContainer(container);
        return index >= 0 && index < Items.Count ? Items[index] : null;
    }

    public IEnumerable<Control> CollapsedAwareRealizedContainers() =>
        IsHorizontalCollapsed && _overflowPanel is not null
            ? _overflowPanel.Children
            : GetRealizedContainers();

    internal bool SelectItem(FANavMenuItem item)
    {
        if (item == this && RootMenu?.CanChangeSelection(item) != true)
        {
            return false;
        }

        SetCurrentValue(IsSelectedProperty, item == this);
        SetCurrentValue(IsHighlightedProperty, true);

        if (Parent is FANavMenuItem menuItem)
        {
            menuItem.SelectItem(item);
            var items = menuItem.LogicalChildren.OfType<FANavMenuItem>();
            foreach (var child in items)
                if (child != this)
                    child.ClearSelection();
        }
        else if (Parent is FANavMenu menu)
        {
            menu.SelectItem(item, this);
        }

        _popup?.Close();
        return true;
    }

    internal void ClearSelection()
    {
        SetCurrentValue(IsHighlightedProperty, false);
        SetCurrentValue(IsSelectedProperty, false);
        foreach (var child in LogicalChildren)
            if (child is FANavMenuItem item)
                item.ClearSelection();
    }

    private void SelectAndExecute()
    {
        bool canExecute = SelectItem(this);
        if (canExecute)
        {
            Command?.Execute(CommandParameter);
        }
    }

    private void ActivateMenuItem(RoutedEventArgs e)
    {
        if (ItemCount == 0)
        {
            SelectAndExecute();
            e.Handled = true;
            return;
        }

        if (!IsHorizontalCollapsed)
        {
            SetCurrentValue(IsVerticalCollapsedProperty, !IsVerticalCollapsed);
            e.Handled = true;
        }
        else if (_popup is not null)
        {
            TogglePopup(e.Source, true, !_popup.IsOpen);
        }
    }

    private void TogglePopup(object? source, bool outsidePopup, bool open)
    {
        if (ItemCount > 0 &&
            _popup is not null &&
            source is Visual visual &&
            _popup.IsInsidePopup(visual) != outsidePopup &&
            _popup.IsOpen != open)
            _popup.IsOpen = open;
    }

    internal IEnumerable<FANavMenuItem> GetLeafMenus()
    {
        if (ItemCount == 0)
        {
            yield return this;
            yield break;
        }

        foreach (var child in LogicalChildren)
            if (child is FANavMenuItem item)
            {
                var items = item.GetLeafMenus();
                foreach (var i in items) yield return i;
            }
    }

    internal void CloseAllOpenPopups()
    {
        var items = GetItemsWithChildren(this).Reverse();
        foreach (var item in items)
            if (item._popup is { IsOpen: true } popup)
                popup.Close();

        static IEnumerable<FANavMenuItem> GetItemsWithChildren(FANavMenuItem item)
        {
            if (item.ItemCount > 0)
            {
                yield return item;

                var children = item.LogicalChildren
                    .OfType<FANavMenuItem>()
                    .SelectMany(child => GetItemsWithChildren(child));
                foreach (var child in children) yield return child;
            }
        }
    }

    private FANavMenu? GetRootMenu()
    {
        var root = this.FindAncestorOfType<FANavMenu>() ?? this.FindLogicalAncestorOfType<FANavMenu>();
        return root;
    }

    private static int CalculateDistanceFromLogicalParent<T>(ILogical? logical, int @default = -1) where T : class
    {
        var result = 0;

        while (logical is not null and not T)
        {
            if (logical is FANavMenuItem) result++;
            logical = logical.LogicalParent;
        }

        return logical is not null ? result : @default;
    }
}