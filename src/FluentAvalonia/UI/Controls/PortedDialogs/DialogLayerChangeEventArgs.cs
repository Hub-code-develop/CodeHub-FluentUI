using Avalonia.Interactivity;

namespace FluentAvalonia.UI.Controls;

public class FADialogLayerChangeEventArgs : RoutedEventArgs
{
    public FADialogLayerChangeEventArgs(FADialogLayerChangeType type)
    {
        ChangeType = type;
    }

    public FADialogLayerChangeEventArgs(RoutedEvent routedEvent, FADialogLayerChangeType type) : base(routedEvent)
    {
        ChangeType = type;
    }

    public FADialogLayerChangeType ChangeType { get; }
}

public enum FADialogLayerChangeType
{
    BringForward,
    SendBackward,
    BringToFront,
    SendToBack
}
