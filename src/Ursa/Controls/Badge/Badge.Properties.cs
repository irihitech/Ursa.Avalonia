using Avalonia;
using Avalonia.Styling;
using Ursa.Common;

namespace Ursa.Controls;

public partial class Badge
{
    /// <summary>
    /// Defines the theme applied to the badge.
    /// </summary>
    public static readonly StyledProperty<ControlTheme> BadgeThemeProperty =
        AvaloniaProperty.Register<Badge, ControlTheme>(nameof(BadgeTheme));

    /// <summary>
    /// Gets or sets the theme applied to the badge.
    /// </summary>
    public ControlTheme BadgeTheme
    {
        get => GetValue(BadgeThemeProperty);
        set => SetValue(BadgeThemeProperty, value);
    }

    /// <summary>
    /// Defines whether the badge should be displayed as a dot.
    /// </summary>
    public static readonly StyledProperty<bool> DotProperty =
        AvaloniaProperty.Register<Badge, bool>(nameof(Dot));

    /// <summary>
    /// Gets or sets a value indicating whether the badge should be displayed as a dot.
    /// </summary>
    public bool Dot
    {
        get => GetValue(DotProperty);
        set => SetValue(DotProperty, value);
    }

    /// <summary>
    /// Defines the corner position where the badge should be displayed.
    /// </summary>
    public static readonly StyledProperty<CornerPosition> CornerPositionProperty =
        AvaloniaProperty.Register<Badge, CornerPosition>(nameof(CornerPosition));

    /// <summary>
    /// Gets or sets the corner position where the badge should be displayed.
    /// </summary>
    public CornerPosition CornerPosition
    {
        get => GetValue(CornerPositionProperty);
        set => SetValue(CornerPositionProperty, value);
    }

    /// <summary>
    /// Defines the maximum count to display before showing overflow indicator.
    /// </summary>
    public static readonly StyledProperty<int> OverflowCountProperty =
        AvaloniaProperty.Register<Badge, int>(nameof(OverflowCount));

    /// <summary>
    /// Gets or sets the maximum count to display before showing overflow indicator.
    /// </summary>
    public int OverflowCount
    {
        get => GetValue(OverflowCountProperty);
        set => SetValue(OverflowCountProperty, value);
    }

    /// <summary>
    /// Defines the font size of the badge text.
    /// </summary>
    public static readonly StyledProperty<double> BadgeFontSizeProperty =
        AvaloniaProperty.Register<Badge, double>(nameof(BadgeFontSize));

    /// <summary>
    /// Gets or sets the font size of the badge text.
    /// </summary>
    public double BadgeFontSize
    {
        get => GetValue(BadgeFontSizeProperty);
        set => SetValue(BadgeFontSizeProperty, value);
    }
}
