using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Mixins;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

namespace FluentAvalonia.UI.Controls;

public class FASelectionListItem : ContentControl, ISelectable
{
    public static readonly StyledProperty<bool> IsSelectedProperty =
        SelectingItemsControl.IsSelectedProperty.AddOwner<ListBoxItem>();

    static FASelectionListItem()
    {
        SelectableMixin.Attach<FASelectionListItem>(IsSelectedProperty);
        PressedMixin.Attach<FASelectionListItem>();
        FocusableProperty.OverrideDefaultValue<FASelectionListItem>(true);
    }

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (ItemsControl.ItemsControlFromItemContainer(this) is FASelectionList list)
        {
            int index = list.IndexFromContainer(this);
            list.SelectByIndex(index);
        }
    }
}