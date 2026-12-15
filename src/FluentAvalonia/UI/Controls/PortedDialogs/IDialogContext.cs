namespace FluentAvalonia.UI.Controls;

public interface FAIDialogContext
{
    public void Close();
    public event EventHandler<object?>? RequestClose;
}