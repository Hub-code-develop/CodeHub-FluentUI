using Avalonia.Controls;
using TioUi.Common;

namespace FluentAvalonia.UI.Controls;

public static partial class FAOverlayDialogBase
{
    /// <summary>
    ///     Show a Modal FAOverlayDialogBase Window with standard style.
    /// </summary>
    [Obsolete("This will be removed in TioUi 2.0 lifecycle. Please use FAOverlayDialogBase.ShowStandardAsync instead.")]
    public static Task<FADialogResult> ShowModal<TView, TViewModel>(TViewModel vm, Window? owner = null,
        FADialogOptions? options = null)
        where TView : Control, new()
    {
        return ShowStandardAsync<TView, TViewModel>(vm, owner, options);
    }

    /// <summary>
    ///     Show a Modal FAOverlayDialogBase Window with standard style.
    /// </summary>
    [Obsolete("This will be removed in TioUi 2.0 lifecycle. Please use FAOverlayDialogBase.ShowStandardAsync instead.")]
    public static Task<FADialogResult> ShowModal(Control view, object? vm, Window? owner = null,
        FADialogOptions? options = null)
    {
        return ShowStandardAsync(view, vm, owner, options);
    }

    /// <summary>
    ///     Show a Modal FAOverlayDialogBase Window with all content fully customized.
    /// </summary>
    [Obsolete("This will be removed in TioUi 2.0 lifecycle. Please use FAOverlayDialogBase.ShowCustomAsync instead.")]
    public static Task<TResult?> ShowCustomModal<TView, TViewModel, TResult>(TViewModel vm, Window? owner = null,
        FADialogOptions? options = null)
        where TView : Control, new()
    {
        return ShowCustomAsync<TView, TViewModel, TResult>(vm, owner, options);
    }

    /// <summary>
    ///     Show a Modal FAOverlayDialogBase Window with all content fully customized.
    /// </summary>
    [Obsolete("This will be removed in TioUi 2.0 lifecycle. Please use FAOverlayDialogBase.ShowCustomAsync instead.")]
    public static Task<TResult?> ShowCustomModal<TResult>(Control view, object? vm, Window? owner = null,
        FADialogOptions? options = null)
    {
        return ShowCustomAsync<TResult>(view, vm, owner, options);
    }
}
