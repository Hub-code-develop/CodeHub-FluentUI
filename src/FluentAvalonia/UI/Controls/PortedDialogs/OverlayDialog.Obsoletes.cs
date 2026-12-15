using Avalonia.Controls;
using TioUi.Common;

namespace FluentAvalonia.UI.Controls;

public static partial class FAOverlayDialog
{
    [Obsolete("This will be removed in TioUi 2.0 lifecycle. Please use FAOverlayDialog.ShowStandard instead.")]
    public static void Show<TView, TViewModel>(TViewModel vm, string? hostId = null,
        FAOverlayDialogOptions? options = null)
        where TView : Control, new()
    {
        ShowStandard<TView, TViewModel>(vm, hostId, options);
    }

    [Obsolete("This will be removed in TioUi 2.0 lifecycle. Please use FAOverlayDialog.ShowStandard instead.")]
    public static void Show(Control control, object? vm, string? hostId = null,
        FAOverlayDialogOptions? options = null)
    {
        ShowStandard(control, vm, hostId, options);
    }

    [Obsolete("This will be removed in TioUi 2.0 lifecycle. Please use FAOverlayDialog.ShowStandard instead.")]
    public static void Show(object? vm, string? hostId = null, FAOverlayDialogOptions? options = null)
    {
        ShowStandard(vm, hostId, options);
    }

    [Obsolete("This will be removed in TioUi 2.0 lifecycle. Please use FAOverlayDialog.ShowStandardAsync instead.")]
    public static Task<FADialogResult> ShowModal<TView, TViewModel>(TViewModel vm, string? hostId = null,
        FAOverlayDialogOptions? options = null, CancellationToken? token = null)
        where TView : Control, new()
    {
        return ShowStandardAsync<TView, TViewModel>(vm, hostId, options, token);
    }

    [Obsolete("This will be removed in TioUi 2.0 lifecycle. Please use FAOverlayDialog.ShowStandardAsync instead.")]
    public static Task<FADialogResult> ShowModal(Control control, object? vm, string? hostId = null,
        FAOverlayDialogOptions? options = null, CancellationToken? token = null)
    {
        return ShowStandardAsync(control, vm, hostId, options, token);
    }

    [Obsolete("This will be removed in TioUi 2.0 lifecycle. Please use FAOverlayDialog.ShowCustomAsync instead.")]
    public static Task<TResult?> ShowCustomModal<TView, TViewModel, TResult>(TViewModel vm, string? hostId = null,
        FAOverlayDialogOptions? options = null, CancellationToken? token = null)
        where TView : Control, new()
    {
        return ShowCustomAsync<TView, TViewModel, TResult>(vm, hostId, options, token);
    }

    [Obsolete("This will be removed in TioUi 2.0 lifecycle. Please use FAOverlayDialog.ShowCustomAsync instead.")]
    public static Task<TResult?> ShowCustomModal<TResult>(Control control, object? vm, string? hostId = null,
        FAOverlayDialogOptions? options = null, CancellationToken? token = null)
    {
        return ShowCustomAsync<TResult>(control, vm, hostId, options, token);
    }

    [Obsolete("This will be removed in TioUi 2.0 lifecycle. Please use FAOverlayDialog.ShowCustomAsync instead.")]
    public static Task<TResult?> ShowCustomModal<TResult>(object? vm, string? hostId = null,
        FAOverlayDialogOptions? options = null, CancellationToken? token = null)
    {
        return ShowCustomAsync<TResult>(vm, hostId, options, token);
    }
}
