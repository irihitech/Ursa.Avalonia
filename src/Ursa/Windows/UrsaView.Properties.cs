using Avalonia;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class UrsaView
{
    /// <summary>
    ///     Defines the visibility of the title bar.
    /// </summary>
    public static readonly StyledProperty<bool> IsTitleBarVisibleProperty =
        UrsaWindow.IsTitleBarVisibleProperty.AddOwner<UrsaView>();

    /// <summary>
    ///     Gets or sets a value indicating whether the title bar is visible.
    /// </summary>
    public bool IsTitleBarVisible
    {
        get => GetValue(IsTitleBarVisibleProperty);
        set => SetValue(IsTitleBarVisibleProperty, value);
    }

    /// <summary>
    ///     Defines the content on the left side of the control.
    /// </summary>
    public static readonly StyledProperty<object?> LeftContentProperty =
        UrsaWindow.LeftContentProperty.AddOwner<UrsaView>();

    /// <summary>
    ///     Gets or sets the content on the left side of the control.
    /// </summary>
    public object? LeftContent
    {
        get => GetValue(LeftContentProperty);
        set => SetValue(LeftContentProperty, value);
    }

    /// <summary>
    ///     Defines the content on the right side of the control.
    /// </summary>
    public static readonly StyledProperty<object?> RightContentProperty =
        UrsaWindow.RightContentProperty.AddOwner<UrsaView>();

    /// <summary>
    ///     Gets or sets the content on the right side of the control.
    /// </summary>
    public object? RightContent
    {
        get => GetValue(RightContentProperty);
        set => SetValue(RightContentProperty, value);
    }

    /// <summary>
    ///     Defines the content of the title bar.
    /// </summary>
    public static readonly StyledProperty<object?> TitleBarContentProperty =
        UrsaWindow.TitleBarContentProperty.AddOwner<UrsaView>();

    /// <summary>
    ///     Gets or sets the content of the title bar.
    /// </summary>
    public object? TitleBarContent
    {
        get => GetValue(TitleBarContentProperty);
        set => SetValue(TitleBarContentProperty, value);
    }

    /// <summary>
    ///     Defines the margin of the title bar.
    /// </summary>
    public static readonly StyledProperty<Thickness> TitleBarMarginProperty =
        UrsaWindow.TitleBarMarginProperty.AddOwner<UrsaView>();

    /// <summary>
    ///     Gets or sets the margin of the title bar.
    /// </summary>
    public Thickness TitleBarMargin
    {
        get => GetValue(TitleBarMarginProperty);
        set => SetValue(TitleBarMarginProperty, value);
    }

    /// <summary>
    ///     Defines the padding of the title bar.
    /// </summary>
    public static readonly StyledProperty<Thickness> TitleBarPaddingProperty =
        UrsaWindow.TitleBarPaddingProperty.AddOwner<UrsaView>();

    /// <summary>
    ///     Gets or sets the padding of the title bar.
    /// </summary>
    public Thickness TitleBarPadding
    {
        get => GetValue(TitleBarPaddingProperty);
        set => SetValue(TitleBarPaddingProperty, value);
    }

    /// <summary>
    ///     Defines the background of the title bar.
    /// </summary>
    public static readonly StyledProperty<IBrush?> TitleBarBackgroundProperty =
        UrsaWindow.TitleBarBackgroundProperty.AddOwner<UrsaView>();

    /// <summary>
    ///     Gets or sets the background of the title bar.
    /// </summary>
    public IBrush? TitleBarBackground
    {
        get => GetValue(TitleBarBackgroundProperty);
        set => SetValue(TitleBarBackgroundProperty, value);
    }
}
