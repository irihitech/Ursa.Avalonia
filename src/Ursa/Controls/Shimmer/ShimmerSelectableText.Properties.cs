using Avalonia;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class ShimmerSelectableText
{
    public static readonly AttachedProperty<Color?> BaseColorProperty =
        Shimmer.BaseColorProperty.AddOwner<ShimmerSelectableText>();

    /// <summary>Resting text color. Defaults to the current foreground.</summary>
    public Color? BaseColor
    {
        get => GetValue(BaseColorProperty);
        set => SetValue(BaseColorProperty, value);
    }

    public static readonly AttachedProperty<Color?> HighlightColorProperty =
        Shimmer.HighlightColorProperty.AddOwner<ShimmerSelectableText>();

    /// <summary>Highlight color. Defaults to the theme accent.</summary>
    public Color? HighlightColor
    {
        get => GetValue(HighlightColorProperty);
        set => SetValue(HighlightColorProperty, value);
    }

    public static readonly AttachedProperty<TimeSpan> DurationProperty =
        Shimmer.DurationProperty.AddOwner<ShimmerSelectableText>();

    /// <summary>Duration of one sweep. Defaults to 1.5 seconds.</summary>
    public TimeSpan Duration
    {
        get => GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    public static readonly AttachedProperty<bool> IsActiveProperty =
        Shimmer.IsActiveProperty.AddOwner<ShimmerSelectableText>();

    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    public static readonly AttachedProperty<double> ShimmerOffsetProperty =
        Shimmer.OffsetProperty.AddOwner<ShimmerSelectableText>();

    /// <summary>The animation moves the gradient offset from -1 to 2.</summary>
    public double ShimmerOffset
    {
        get => GetValue(ShimmerOffsetProperty);
        set => SetValue(ShimmerOffsetProperty, value);
    }
}
