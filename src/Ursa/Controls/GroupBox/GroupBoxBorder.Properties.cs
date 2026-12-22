using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class GroupBoxBorder
{
    // -------------------------------------------------------------------------
    // Styled properties
    // -------------------------------------------------------------------------

    /// <summary>Defines the <see cref="Background"/> property.</summary>
    public static readonly StyledProperty<IBrush?> BackgroundProperty =
        Border.BackgroundProperty.AddOwner<GroupBoxBorder>();

    /// <summary>Defines the <see cref="BorderBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> BorderBrushProperty =
        Border.BorderBrushProperty.AddOwner<GroupBoxBorder>();

    /// <summary>Defines the <see cref="BorderThickness"/> property.</summary>
    public static readonly StyledProperty<Thickness> BorderThicknessProperty =
        Border.BorderThicknessProperty.AddOwner<GroupBoxBorder>();

    /// <summary>Defines the <see cref="CornerRadius"/> property.</summary>
    public static readonly StyledProperty<CornerRadius> CornerRadiusProperty =
        Border.CornerRadiusProperty.AddOwner<GroupBoxBorder>();

    /// <summary>Defines the <see cref="Header"/> property.</summary>
    public static readonly StyledProperty<Control?> HeaderProperty =
        AvaloniaProperty.Register<GroupBoxBorder, Control?>(nameof(Header));

    /// <summary>Defines the <see cref="HeaderSpacing"/> property.</summary>
    public static readonly StyledProperty<double> HeaderSpacingProperty =
        AvaloniaProperty.Register<GroupBoxBorder, double>(nameof(HeaderSpacing), 4.0);

    // -------------------------------------------------------------------------
    // CLR property wrappers
    // -------------------------------------------------------------------------

    /// <summary>Gets or sets the background brush painted inside the border.</summary>
    public IBrush? Background
    {
        get => GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }

    /// <summary>Gets or sets the brush used to draw the border stroke.</summary>
    public IBrush? BorderBrush
    {
        get => GetValue(BorderBrushProperty);
        set => SetValue(BorderBrushProperty, value);
    }

    /// <summary>Gets or sets the thickness of the border stroke.</summary>
    public Thickness BorderThickness
    {
        get => GetValue(BorderThicknessProperty);
        set => SetValue(BorderThicknessProperty, value);
    }

    /// <summary>Gets or sets the corner radius of the border.</summary>
    public CornerRadius CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the control displayed in the cut-out gap at the top of the border.
    /// When <see langword="null"/> a closed rounded-rectangle border is drawn.
    /// </summary>
    public Control? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>
    /// Gets or sets the extra space (in device-independent pixels) added on each side of
    /// the <see cref="Header"/> control within the border gap.  Defaults to 4.
    /// </summary>
    public double HeaderSpacing
    {
        get => GetValue(HeaderSpacingProperty);
        set => SetValue(HeaderSpacingProperty, value);
    }
}
