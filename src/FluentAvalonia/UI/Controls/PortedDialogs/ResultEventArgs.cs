using Avalonia.Interactivity;

namespace FluentAvalonia.UI.Controls;

public class FAResultEventArgs : RoutedEventArgs
{
    public FAResultEventArgs(object? result)
    {
        Result = result;
    }

    public FAResultEventArgs(RoutedEvent routedEvent, object? result) : base(routedEvent)
    {
        Result = result;
    }

    public object? Result { get; set; }
}