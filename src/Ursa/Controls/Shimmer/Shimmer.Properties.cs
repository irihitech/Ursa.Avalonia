using Avalonia;
using Avalonia.Media;

namespace Ursa.Controls;

public static partial class Shimmer
{
    /// <summary>Defines the <see cref="GetIsActive"/> / <see cref="SetIsActive"/> attached property.</summary>
    public static readonly AttachedProperty<bool> IsActiveProperty =
        AvaloniaProperty.RegisterAttached<AvaloniaObject, bool>(
            "IsActive",
            typeof(Shimmer),
            true);

    /// <summary>Gets the value of <see cref="IsActiveProperty"/>.</summary>
    public static bool GetIsActive(AvaloniaObject element) => element.GetValue(IsActiveProperty);

    /// <summary>Sets the value of <see cref="IsActiveProperty"/>.</summary>
    public static void SetIsActive(AvaloniaObject element, bool value)
    {
        element.SetValue(IsActiveProperty, value);
        // Setting the default value does not raise a change event, so create the
        // animator eagerly here (the property observable covers binding scenarios).
        EnsureAnimator(element);
    }

    /// <summary>Defines the <see cref="GetBaseColor"/> / <see cref="SetBaseColor"/> attached property.</summary>
    public static readonly AttachedProperty<Color?> BaseColorProperty =
        AvaloniaProperty.RegisterAttached<AvaloniaObject, Color?>(
            "BaseColor",
            typeof(Shimmer));

    /// <summary>Gets the value of <see cref="BaseColorProperty"/>.</summary>
    public static Color? GetBaseColor(AvaloniaObject element) => element.GetValue(BaseColorProperty);

    /// <summary>Sets the value of <see cref="BaseColorProperty"/>.</summary>
    public static void SetBaseColor(AvaloniaObject element, Color? value) => element.SetValue(BaseColorProperty, value);

    /// <summary>Defines the <see cref="GetHighlightColor"/> / <see cref="SetHighlightColor"/> attached property.</summary>
    public static readonly AttachedProperty<Color?> HighlightColorProperty =
        AvaloniaProperty.RegisterAttached<AvaloniaObject, Color?>(
            "HighlightColor",
            typeof(Shimmer));

    /// <summary>Gets the value of <see cref="HighlightColorProperty"/>.</summary>
    public static Color? GetHighlightColor(AvaloniaObject element) => element.GetValue(HighlightColorProperty);

    /// <summary>Sets the value of <see cref="HighlightColorProperty"/>.</summary>
    public static void SetHighlightColor(AvaloniaObject element, Color? value) =>
        element.SetValue(HighlightColorProperty, value);

    /// <summary>Defines the <see cref="GetDuration"/> / <see cref="SetDuration"/> attached property.</summary>
    public static readonly AttachedProperty<TimeSpan> DurationProperty =
        AvaloniaProperty.RegisterAttached<AvaloniaObject, TimeSpan>(
            "Duration",
            typeof(Shimmer),
            TimeSpan.FromSeconds(1.5));

    /// <summary>Gets the value of <see cref="DurationProperty"/>.</summary>
    public static TimeSpan GetDuration(AvaloniaObject element) => element.GetValue(DurationProperty);

    /// <summary>Sets the value of <see cref="DurationProperty"/>.</summary>
    public static void SetDuration(AvaloniaObject element, TimeSpan value) => element.SetValue(DurationProperty, value);

    /// <summary>
    /// Defines the <see cref="GetBrushProperty"/> / <see cref="SetBrushProperty"/> attached property:
    /// the target <see cref="IBrush"/> property to animate.  When unset it is inferred from the
    /// control type.
    /// </summary>
    public static readonly AttachedProperty<AvaloniaProperty?> BrushProperty =
        AvaloniaProperty.RegisterAttached<AvaloniaObject, AvaloniaProperty?>(
            "BrushProperty",
            typeof(Shimmer));

    /// <summary>Gets the value of <see cref="BrushProperty"/>.</summary>
    public static AvaloniaProperty? GetBrushProperty(AvaloniaObject element) => element.GetValue(BrushProperty);

    /// <summary>Sets the value of <see cref="BrushProperty"/>.</summary>
    public static void SetBrushProperty(AvaloniaObject element, AvaloniaProperty? value)
    {
        element.SetValue(BrushProperty, value);
        OnBrushPropertyChanged(element);
    }

    /// <summary>Internal animation driver: the gradient offset property.</summary>
    internal static readonly AttachedProperty<double> OffsetProperty =
        AvaloniaProperty.RegisterAttached<AvaloniaObject, double>(
            "Offset",
            typeof(Shimmer),
            0d);
}
