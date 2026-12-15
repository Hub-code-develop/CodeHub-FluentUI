using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Primitives;
using TioUi.Common;

namespace FluentAvalonia.UI.Controls;

public static partial class FAOverlayDialogBase
{
    /// <summary>
    ///     Show a Window FAOverlayDialogBase that with all content fully customized. And the owner of the dialog is specified.
    /// </summary>
    /// <param name="vm">FAOverlayDialogBase ViewModel instance</param>
    /// <param name="owner"></param>
    /// <param name="options"></param>
    /// <typeparam name="TView"></typeparam>
    /// <typeparam name="TViewModel"></typeparam>
    /// <returns></returns>
    public static void ShowCustom<TView, TViewModel>(TViewModel? vm, Window? owner = null,
        FADialogOptions? options = null)
        where TView : Control, new()
    {
        var window = new FACustomDialogWindow
        {
            Content = new TView(),
            DataContext = vm
        };
        ConfigureCustomDialogWindow(window, options);
        owner ??= GetMainWindow();
        if (owner is null)
        {
            window.Show();
        }
        else
        {
            window.Icon = owner.Icon;
            window.Show(owner);
        }
    }

    /// <summary>
    ///     Show a Window FAOverlayDialogBase that with all content fully customized. And the owner of the dialog is specified.
    /// </summary>
    /// <param name="view">View to show in FAOverlayDialogBase Window</param>
    /// <param name="vm">ViewModel</param>
    /// <param name="owner">Owner Window</param>
    /// <param name="options">FAOverlayDialogBase options to configure the window. </param>
    public static void ShowCustom(Control view, object? vm, Window? owner = null, FADialogOptions? options = null)
    {
        var window = new FACustomDialogWindow
        {
            Content = view,
            DataContext = vm
        };
        ConfigureCustomDialogWindow(window, options);
        owner ??= GetMainWindow();
        if (owner is null)
        {
            window.Show();
        }
        else
        {
            window.Icon = owner.Icon;
            window.Show(owner);
        }
    }

    /// <summary>
    ///     Show a Modal FAOverlayDialogBase Window with standard style.
    /// </summary>
    /// <param name="vm"></param>
    /// <param name="owner"></param>
    /// <param name="options"></param>
    /// <typeparam name="TView"></typeparam>
    /// <typeparam name="TViewModel"></typeparam>
    /// <returns></returns>
    public static Task<FADialogResult> ShowStandardAsync<TView, TViewModel>(TViewModel vm, Window? owner = null,
        FADialogOptions? options = null)
        where TView : Control, new()
    {
        var window = new FAStandardDialogWindow
        {
            Content = new TView(),
            DataContext = vm
        };
        ConfigureStandardDialogWindow(window, options);
        owner ??= GetMainWindow();
        if (owner is null)
        {
            window.Show();
            return Task.FromResult(FADialogResult.None);
        }

        window.Icon = owner.Icon;
        return window.ShowDialog<FADialogResult>(owner);
    }

    /// <summary>
    ///     Show a Modal FAOverlayDialogBase Window with standard style.
    /// </summary>
    /// <param name="view"></param>
    /// <param name="vm"></param>
    /// <param name="owner"></param>
    /// <param name="options"></param>
    /// <returns></returns>
    public static Task<FADialogResult> ShowStandardAsync(Control view, object? vm, Window? owner = null,
        FADialogOptions? options = null)
    {
        var window = new FAStandardDialogWindow
        {
            Content = view,
            DataContext = vm
        };
        ConfigureStandardDialogWindow(window, options);
        owner ??= GetMainWindow();
        if (owner is null)
        {
            window.Show();
            return Task.FromResult(FADialogResult.None);
        }

        window.Icon = owner.Icon;
        return window.ShowDialog<FADialogResult>(owner);
    }

    /// <summary>
    ///     Show a Modal FAOverlayDialogBase Window with all content fully customized.
    /// </summary>
    /// <param name="vm"></param>
    /// <param name="owner"></param>
    /// <param name="options"></param>
    /// <typeparam name="TView"></typeparam>
    /// <typeparam name="TViewModel"></typeparam>
    /// <typeparam name="TResult"></typeparam>
    /// <returns></returns>
    public static Task<TResult?> ShowCustomAsync<TView, TViewModel, TResult>(TViewModel vm, Window? owner = null,
        FADialogOptions? options = null)
        where TView : Control, new()
    {
        var window = new FACustomDialogWindow
        {
            Content = new TView(),
            DataContext = vm
        };
        ConfigureCustomDialogWindow(window, options);
        owner ??= GetMainWindow();
        if (owner is null)
        {
            window.Show();
            return Task.FromResult(default(TResult));
        }

        window.Icon = owner.Icon;
        return window.ShowDialog<TResult?>(owner);
    }

    /// <summary>
    ///     Show a Modal FAOverlayDialogBase Window with all content fully customized.
    /// </summary>
    /// <param name="view"></param>
    /// <param name="vm"></param>
    /// <param name="owner"></param>
    /// <param name="options"></param>
    /// <typeparam name="TResult"></typeparam>
    /// <returns></returns>
    public static Task<TResult?> ShowCustomAsync<TResult>(Control view, object? vm, Window? owner = null,
        FADialogOptions? options = null)
    {
        var window = new FACustomDialogWindow
        {
            Content = view,
            DataContext = vm
        };
        ConfigureCustomDialogWindow(window, options);
        owner ??= GetMainWindow();
        if (owner is null)
        {
            window.Show();
            return Task.FromResult(default(TResult));
        }

        window.Icon = owner.Icon;
        return window.ShowDialog<TResult?>(owner);
    }

    /// <summary>
    ///     Get the main window of the application as default owner of the dialog.
    /// </summary>
    /// <returns></returns>
    private static Window? GetMainWindow()
    {
        var lifetime = Application.Current?.ApplicationLifetime;
        return lifetime is IClassicDesktopStyleApplicationLifetime { MainWindow: { } w } ? w : null;
    }

    /// <summary>
    ///     Attach options to custom dialog window.
    /// </summary>
    /// <param name="window"></param>
    /// <param name="options"></param>
    private static void ConfigureCustomDialogWindow(FACustomDialogWindow window, FADialogOptions? options)
    {
        if (options is null) options = new FADialogOptions();
        window.WindowStartupLocation = options.StartupLocation;
        window.Title = options.Title;
        window.IsCloseButtonVisible = options.IsCloseButtonVisible;
        window.ShowInTaskbar = options.ShowInTaskBar;
        window.CanDragMove = options.CanDragMove;
        window.CanResize = options.CanResize;
        window.IsManagedResizerVisible = options.CanResize;
        window.MinHeight = options.DialogWindowMinHeight;
        window.MinWidth = options.DialogWindowMinWidth;
        window.MaxHeight = options.DialogWindowMaxHeight;
        window.MaxWidth = options.DialogWindowMaxWidth;
        window.Width = options.DialogWindowWidth;
        window.Height = options.DialogWindowHeight;
        ScrollViewer.SetHorizontalScrollBarVisibility(window, options.HorizontalScrollBarVisibility);
        ScrollViewer.SetVerticalScrollBarVisibility(window, options.VerticalScrollBarVisibility);
        if (options.StartupLocation == WindowStartupLocation.Manual)
        {
            if (options.Position is not null)
                window.Position = options.Position.Value;
            else
                window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }

        if (!string.IsNullOrWhiteSpace(options.StyleClass))
        {
            var styles = options.StyleClass!.Split(Constants.SpaceSeparator, StringSplitOptions.RemoveEmptyEntries);
            window.Classes.AddRange(styles);
        }
    }

    /// <summary>
    ///     Attach options to standard dialog window.
    /// </summary>
    /// <param name="window"></param>
    /// <param name="options"></param>
    private static void ConfigureStandardDialogWindow(FAStandardDialogWindow window, FADialogOptions? options)
    {
        options ??= FADialogOptions.Default;
        
        window.OverrideCancelButtonText = options.OverrideCancelButtonText;
        window.OverrideOkButtonText = options.OverrideOkButtonText;
        window.OverrideYesButtonText = options.OverrideYesButtonText;
        window.OverrideNoButtonText = options.OverrideNoButtonText;
        
        window.WindowStartupLocation = options.StartupLocation;
        window.Title = options.Title;
        window.Buttons = options.Buttons;
        window.Mode = options.Mode;
        window.ShowInTaskbar = options.ShowInTaskBar;
        window.IsCloseButtonVisible = options.IsCloseButtonVisible;
        window.CanDragMove = options.CanDragMove;
        window.IsManagedResizerVisible = options.CanResize;
        window.CanResize = options.CanResize;
        window.MinHeight = options.DialogWindowMinHeight;
        window.MinWidth = options.DialogWindowMinWidth;
        ScrollViewer.SetHorizontalScrollBarVisibility(window, options.HorizontalScrollBarVisibility);
        ScrollViewer.SetVerticalScrollBarVisibility(window, options.VerticalScrollBarVisibility);
        if (options.StartupLocation == WindowStartupLocation.Manual)
        {
            if (options.Position is not null)
                window.Position = options.Position.Value;
            else
                window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }

        if (!string.IsNullOrWhiteSpace(options.StyleClass))
        {
            var styles = options.StyleClass!.Split(Constants.SpaceSeparator, StringSplitOptions.RemoveEmptyEntries);
            window.Classes.AddRange(styles);
        }
    }
}