using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace FluentAvalonia.UI.Controls;

public class FAFormGroup : HeaderedItemsControl
{
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = null;
        return item is not FAFormItem;
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        if (item is not Control control) return new FAFormItem();
        return new FAFormItem
        {
            Content = control,
            [!FAFormItem.LabelProperty] = control[!FAFormItem.LabelProperty],
            [!FAFormItem.IsRequiredProperty] = control[!FAFormItem.IsRequiredProperty],
        };
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is FAFormItem formItem && !formItem.IsSet(ContentControl.ContentTemplateProperty))
        {
            formItem.ContentTemplate = ItemTemplate;
        }
    }
}