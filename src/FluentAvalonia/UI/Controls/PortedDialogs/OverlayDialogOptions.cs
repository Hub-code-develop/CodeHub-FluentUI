using Avalonia;
using Avalonia.Controls.Primitives;
using TioUi.Common;

namespace FluentAvalonia.UI.Controls;

public enum FAHorizontalPosition
{
    Left,
    Center,
    Right
}

public enum FAVerticalPosition
{
    Top,
    Center,
    Bottom
}

public class FAOverlayDialogOptions
{
    internal static FAOverlayDialogOptions Default { get; } = new();
    public bool FullScreen { get; set; }
    public FAHorizontalPosition HorizontalAnchor { get; set; } = FAHorizontalPosition.Center;
    public FAVerticalPosition VerticalAnchor { get; set; } = FAVerticalPosition.Center;

    /// <summary>
    ///     This attribute is only used when HorizontalAnchor is not Center
    /// </summary>
    public double? HorizontalOffset { get; set; } = null;

    /// <summary>
    ///     This attribute is only used when VerticalAnchor is not Center
    /// </summary>
    public double? VerticalOffset { get; set; } = null;

    /// <summary>
    ///     Only works for DefaultDialogControl
    /// </summary>
    public FADialogMode Mode { get; set; } = FADialogMode.None;

    /// <summary>
    ///     Only works for DefaultDialogControl
    /// </summary>
    public FADialogButton Buttons { get; set; } = FADialogButton.OKCancel;

    /// <summary>
    ///     Only works for DefaultDialogControl
    /// </summary>
    public string? Title { get; set; } = null;

    /// <summary>
    ///     Only works for FACustomDialogControl
    /// </summary>
    public bool? IsCloseButtonVisible { get; set; } = true;

    [Obsolete] public bool ShowCloseButton { get; set; } = true;

    public bool CanLightDismiss { get; set; }
    public bool CanDragMove { get; set; } = true;
    public Thickness CloseBtnMargin { get; set; } = new(0, 24, 24, 0);

    /// <summary>
    ///     The hash code of the top level dialog host. This is used to identify the dialog host if there are multiple dialog
    ///     hosts with the same id. If this is not provided, the dialog will be added to the first dialog host with the same
    ///     id.
    /// </summary>
    public int? TopLevelHashCode { get; set; }

    public bool CanResize { get; set; }

    public string? StyleClass { get; set; }

    /// <summary>
    /// Visibility of the horizontal scrollbar inside the dialog content area. Default is <see cref="ScrollBarVisibility.Auto"/>.
    /// </summary>
    public ScrollBarVisibility HorizontalScrollBarVisibility { get; set; } = ScrollBarVisibility.Auto;

    /// <summary>
    /// Visibility of the vertical scrollbar inside the dialog content area. Default is <see cref="ScrollBarVisibility.Auto"/>.
    /// </summary>
    public ScrollBarVisibility VerticalScrollBarVisibility { get; set; } = ScrollBarVisibility.Auto;

    /// <summary>
    /// </summary>
    internal Delegate? OnDialogControlClosed { set; get; }

    public string? OverrideOkButtonText { get; set; }
    public string? OverrideCancelButtonText { get; set; }
    public string? OverrideYesButtonText { get; set; }
    public string? OverrideNoButtonText { get; set; }
}