using Avalonia;
using Avalonia.Media;

namespace Ursa.Controls;

public static partial class Shimmer
{
    public static readonly AttachedProperty<bool> IsActiveProperty =
        AvaloniaProperty.RegisterAttached<AvaloniaObject, bool>(
            "IsActive",
            typeof(Shimmer),
            true);

    public static bool GetIsActive(AvaloniaObject element) => element.GetValue(IsActiveProperty);

    public static void SetIsActive(AvaloniaObject element, bool value)
    {
        element.SetValue(IsActiveProperty, value);
        // Assigning the default value does not raise a change event.
        EnsureAnimator(element);
    }

    public static readonly AttachedProperty<Color?> BaseColorProperty =
        AvaloniaProperty.RegisterAttached<AvaloniaObject, Color?>(
            "BaseColor",
            typeof(Shimmer));

    public static Color? GetBaseColor(AvaloniaObject element) => element.GetValue(BaseColorProperty);

    public static void SetBaseColor(AvaloniaObject element, Color? value) => element.SetValue(BaseColorProperty, value);

    public static readonly AttachedProperty<Color?> HighlightColorProperty =
        AvaloniaProperty.RegisterAttached<AvaloniaObject, Color?>(
            "HighlightColor",
            typeof(Shimmer));

    public static Color? GetHighlightColor(AvaloniaObject element) => element.GetValue(HighlightColorProperty);

    public static void SetHighlightColor(AvaloniaObject element, Color? value) =>
        element.SetValue(HighlightColorProperty, value);

    public static readonly AttachedProperty<TimeSpan> DurationProperty =
        AvaloniaProperty.RegisterAttached<AvaloniaObject, TimeSpan>(
            "Duration",
            typeof(Shimmer),
            TimeSpan.FromSeconds(1.5));

    public static TimeSpan GetDuration(AvaloniaObject element) => element.GetValue(DurationProperty);

    public static void SetDuration(AvaloniaObject element, TimeSpan value) => element.SetValue(DurationProperty, value);

    /// <summary>
    /// Brush property to animate. When omitted, the target control type determines the property.
    /// </summary>
    public static readonly AttachedProperty<AvaloniaProperty?> BrushProperty =
        AvaloniaProperty.RegisterAttached<AvaloniaObject, AvaloniaProperty?>(
            "BrushProperty",
            typeof(Shimmer));

    public static AvaloniaProperty? GetBrushProperty(AvaloniaObject element) => element.GetValue(BrushProperty);

    public static void SetBrushProperty(AvaloniaObject element, AvaloniaProperty? value)
    {
        element.SetValue(BrushProperty, value);
        OnBrushPropertyChanged(element);
    }

    /// <summary>Animation offset for the moving gradient.</summary>
    internal static readonly AttachedProperty<double> OffsetProperty =
        AvaloniaProperty.RegisterAttached<AvaloniaObject, double>(
            "Offset",
            typeof(Shimmer),
            0d);
}
