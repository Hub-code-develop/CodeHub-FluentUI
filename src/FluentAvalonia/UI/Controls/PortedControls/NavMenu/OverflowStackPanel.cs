using Avalonia.Controls;

namespace FluentAvalonia.UI.Controls;

public class FAOverflowStackPanel : StackPanel
{
    public Panel? OverflowPanel { get; set; }

    public void MoveChildrenToOverflowPanel()
    {
        var children = Children.ToList();
        foreach (var child in children)
        {
            Children.Remove(child);
            OverflowPanel?.Children.Add(child);
        }
    }

    public void MoveChildrenToMainPanel()
    {
        var children = OverflowPanel?.Children.ToList();
        if (children is not null && children.Count > 0)
            foreach (var child in children)
            {
                OverflowPanel?.Children.Remove(child);
                Children.Add(child);
            }
    }
}