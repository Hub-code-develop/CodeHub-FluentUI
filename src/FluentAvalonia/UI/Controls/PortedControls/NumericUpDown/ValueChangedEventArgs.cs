using Avalonia.Interactivity;

namespace FluentAvalonia.UI.Controls;

public class FAValueChangedEventArgs<T> : RoutedEventArgs where T : struct, IComparable<T>
{
    public FAValueChangedEventArgs(RoutedEvent routedEvent, T? oldValue, T? newValue) : base(routedEvent)
    {
        OldValue = oldValue;
        NewValue = newValue;
    }

    public T? OldValue { get; }
    public T? NewValue { get; }
}