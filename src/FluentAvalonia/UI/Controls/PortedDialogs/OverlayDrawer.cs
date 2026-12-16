using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using TioUi.Common;


namespace FluentAvalonia.UI.Controls;

public static class FAOverlayDrawer
{
    public static void ShowStandard<TView, TViewModel>(TViewModel vm, string? hostId = null, FADrawerOptions? options = null)
        where TView : Control, new()
    {
        var host = FAOverlayDialogManager.GetHost(hostId, options?.TopLevelHashCode);
        if (host is null) return;
        var drawer = new FAStandardDrawerControl
        {
            Content = new TView(),
            DataContext = vm
        };
        ConfigureStandardDrawer(drawer, options);
        host.AddDrawer(drawer);
    }

    public static void ShowStandard(Control control, object? vm, string? hostId = null,
        FADrawerOptions? options = null)
    {
        var host = FAOverlayDialogManager.GetHost(hostId, options?.TopLevelHashCode);
        if (host is null) return;
        var drawer = new FAStandardDrawerControl
        {
            Content = control,
            DataContext = vm
        };
        ConfigureStandardDrawer(drawer, options);
        host.AddDrawer(drawer);
    }

    public static void ShowStandard(object? vm, string? hostId = null, FADrawerOptions? options = null)
    {
        var host = FAOverlayDialogManager.GetHost(hostId, options?.TopLevelHashCode);
        if (host is null) return;
        var view = host.GetDataTemplate(vm)?.Build(vm);
        if (view is null) view = new ContentControl { Padding = new Thickness(24) };
        view.DataContext = vm;
        var drawer = new FAStandardDrawerControl
        {
            Content = view,
            DataContext = vm
        };
        ConfigureStandardDrawer(drawer, options);
        host.AddDrawer(drawer);
    }

    public static Task<FADialogResult> ShowStandardAsync<TView, TViewModel>(TViewModel vm, string? hostId = null,
        FADrawerOptions? options = null)
        where TView : Control, new()
    {
        var host = FAOverlayDialogManager.GetHost(hostId, options?.TopLevelHashCode);
        if (host is null) return Task.FromResult(FADialogResult.None);
        var drawer = new FAStandardDrawerControl
        {
            Content = new TView(),
            DataContext = vm,
            [KeyboardNavigation.TabNavigationProperty] = KeyboardNavigationMode.Cycle
        };
        ConfigureStandardDrawer(drawer, options);
        host.AddModalDrawer(drawer);
        return drawer.ShowAsync<FADialogResult>();
    }

    public static Task<FADialogResult> ShowStandardAsync(Control control, object? vm, string? hostId = null,
        FADrawerOptions? options = null)
    {
        var host = FAOverlayDialogManager.GetHost(hostId, options?.TopLevelHashCode);
        if (host is null) return Task.FromResult(FADialogResult.None);
        var drawer = new FAStandardDrawerControl
        {
            Content = control,
            DataContext = vm,
            [KeyboardNavigation.TabNavigationProperty] = KeyboardNavigationMode.Cycle
        };
        ConfigureStandardDrawer(drawer, options);
        host.AddModalDrawer(drawer);
        return drawer.ShowAsync<FADialogResult>();
    }

    public static Task<FADialogResult> ShowStandardAsync(object? vm, string? hostId = null, FADrawerOptions? options = null)
    {
        var host = FAOverlayDialogManager.GetHost(hostId, options?.TopLevelHashCode);
        if (host is null) return Task.FromResult(FADialogResult.None);
        var view = host.GetDataTemplate(vm)?.Build(vm);
        if (view is null) view = new ContentControl { Padding = new Thickness(24) };
        view.DataContext = vm;
        var drawer = new FAStandardDrawerControl
        {
            Content = view,
            DataContext = vm,
            [KeyboardNavigation.TabNavigationProperty] = KeyboardNavigationMode.Cycle
        };
        ConfigureStandardDrawer(drawer, options);
        host.AddModalDrawer(drawer);
        return drawer.ShowAsync<FADialogResult>();
    }

    public static void ShowCustom<TView, TViewModel>(TViewModel vm, string? hostId = null,
        FADrawerOptions? options = null)
        where TView : Control, new()
    {
        var host = FAOverlayDialogManager.GetHost(hostId, options?.TopLevelHashCode);
        if (host is null) return;
        var dialog = new FACustomDrawerControl
        {
            Content = new TView(),
            DataContext = vm
        };
        ConfigureCustomDrawer(dialog, options);
        host.AddDrawer(dialog);
    }

    public static void ShowCustom(Control control, object? vm, string? hostId = null, FADrawerOptions? options = null)
    {
        var host = FAOverlayDialogManager.GetHost(hostId, options?.TopLevelHashCode);
        if (host is null) return;
        var dialog = new FACustomDrawerControl
        {
            Content = control,
            DataContext = vm
        };
        ConfigureCustomDrawer(dialog, options);
        host.AddDrawer(dialog);
    }

    public static void ShowCustom(object? vm, string? hostId = null, FADrawerOptions? options = null)
    {
        var host = FAOverlayDialogManager.GetHost(hostId, options?.TopLevelHashCode);
        if (host is null) return;
        var view = host.GetDataTemplate(vm)?.Build(vm);
        if (view is null) view = new ContentControl { Padding = new Thickness(24) };
        view.DataContext = vm;
        var dialog = new FACustomDrawerControl
        {
            Content = view,
            DataContext = vm
        };
        ConfigureCustomDrawer(dialog, options);
        host.AddDrawer(dialog);
    }

    public static Task<TResult?> ShowCustomAsync<TView, TViewModel, TResult>(TViewModel vm, string? hostId = null,
        FADrawerOptions? options = null)
        where TView : Control, new()
    {
        var host = FAOverlayDialogManager.GetHost(hostId, options?.TopLevelHashCode);
        if (host is null) return Task.FromResult<TResult?>(default);
        var dialog = new FACustomDrawerControl
        {
            Content = new TView(),
            DataContext = vm,
            [KeyboardNavigation.TabNavigationProperty] = KeyboardNavigationMode.Cycle
        };
        ConfigureCustomDrawer(dialog, options);
        host.AddModalDrawer(dialog);
        return dialog.ShowAsync<TResult?>();
    }

    public static Task<TResult?> ShowCustomAsync<TResult>(Control control, object? vm, string? hostId = null,
        FADrawerOptions? options = null)
    {
        var host = FAOverlayDialogManager.GetHost(hostId, options?.TopLevelHashCode);
        if (host is null) return Task.FromResult<TResult?>(default);
        var dialog = new FACustomDrawerControl
        {
            Content = control,
            DataContext = vm,
            [KeyboardNavigation.TabNavigationProperty] = KeyboardNavigationMode.Cycle
        };
        ConfigureCustomDrawer(dialog, options);
        host.AddModalDrawer(dialog);
        return dialog.ShowAsync<TResult?>();
    }

    public static Task<TResult?> ShowCustomAsync<TResult>(object? vm, string? hostId = null,
        FADrawerOptions? options = null)
    {
        var host = FAOverlayDialogManager.GetHost(hostId, options?.TopLevelHashCode);
        if (host is null) return Task.FromResult<TResult?>(default);
        var view = host.GetDataTemplate(vm)?.Build(vm);
        if (view is null) view = new ContentControl { Padding = new Thickness(24) };
        view.DataContext = vm;
        var dialog = new FACustomDrawerControl
        {
            Content = view,
            DataContext = vm,
            [KeyboardNavigation.TabNavigationProperty] = KeyboardNavigationMode.Cycle
        };
        ConfigureCustomDrawer(dialog, options);
        host.AddModalDrawer(dialog);
        return dialog.ShowAsync<TResult?>();
    }

    private static void ConfigureCustomDrawer(FACustomDrawerControl drawer, FADrawerOptions? options)
    {
        options ??= FADrawerOptions.Default;
        drawer.Position = options.Position;
        drawer.IsCloseButtonVisible = options.IsCloseButtonVisible;
        drawer.CanLightDismiss = options.CanLightDismiss;
        drawer.CanResize = options.CanResize;
        ScrollViewer.SetHorizontalScrollBarVisibility(drawer, options.HorizontalScrollBarVisibility);
        ScrollViewer.SetVerticalScrollBarVisibility(drawer, options.VerticalScrollBarVisibility);
        if (options.Position == Position.Left || options.Position == Position.Right)
        {
            if (options.MinWidth is not null) drawer.MinWidth = options.MinWidth.Value;
            if (options.MaxWidth is not null) drawer.MaxWidth = options.MaxWidth.Value;
        }

        if (options.Position is Position.Top or Position.Bottom)
        {
            if (options.MinHeight is not null) drawer.MinHeight = options.MinHeight.Value;
            if (options.MaxHeight is not null) drawer.MaxHeight = options.MaxHeight.Value;
        }

        if (!string.IsNullOrWhiteSpace(options.StyleClass))
        {
            var styles = options.StyleClass!.Split(Constants.SpaceSeparator, StringSplitOptions.RemoveEmptyEntries);
            drawer.Classes.AddRange(styles);
        }
    }

    private static void ConfigureStandardDrawer(FAStandardDrawerControl drawer, FADrawerOptions? options)
    {
        options ??= FADrawerOptions.Default;
        drawer.Position = options.Position;
        drawer.IsCloseButtonVisible = options.IsCloseButtonVisible;
        drawer.CanLightDismiss = options.CanLightDismiss;
        drawer.Buttons = options.Buttons;
        drawer.Title = options.Title;
        drawer.TitleCommand = options.TitleCommand;
        drawer.CanResize = options.CanResize;
        ScrollViewer.SetHorizontalScrollBarVisibility(drawer, options.HorizontalScrollBarVisibility);
        ScrollViewer.SetVerticalScrollBarVisibility(drawer, options.VerticalScrollBarVisibility);
        if (options.Position == Position.Left || options.Position == Position.Right)
        {
            if (options.MinWidth is not null) drawer.MinWidth = options.MinWidth.Value;
            if (options.MaxWidth is not null) drawer.MaxWidth = options.MaxWidth.Value;
        }

        if (options.Position is Position.Top or Position.Bottom)
        {
            if (options.MinHeight is not null) drawer.MinHeight = options.MinHeight.Value;
            if (options.MaxHeight is not null) drawer.MaxHeight = options.MaxHeight.Value;
        }

        if (!string.IsNullOrWhiteSpace(options.StyleClass))
        {
            var styles = options.StyleClass!.Split(Constants.SpaceSeparator, StringSplitOptions.RemoveEmptyEntries);
            drawer.Classes.AddRange(styles);
        }
    }
}
