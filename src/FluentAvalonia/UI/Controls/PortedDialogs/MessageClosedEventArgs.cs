using Avalonia.Interactivity;

namespace FluentAvalonia.UI.Controls;

public class FAMessageClosedEventArgs(FAMessageCloseReason reason) : RoutedEventArgs
{
    public FAMessageCloseReason Reason { get; } = reason;
}
