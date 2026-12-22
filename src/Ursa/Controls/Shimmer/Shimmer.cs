using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace Ursa.Controls;

/// <summary>
/// Attached properties that add a shimmer sweep effect to any control — e.g.
/// skeleton screens on <see cref="Rectangle"/> / <see cref="Border"/>.
/// </summary>
/// <remarks>
/// The target's brush property is replaced by an animated gradient.  When
/// <see cref="BrushProperty"/> is unset it is inferred: <c>TextBlock.Foreground</c>,
/// <c>Shape.Fill</c>, else <c>Border/Panel.Background</c>.
/// </remarks>
public static partial class Shimmer
{
    /// <summary>Maps each target visual to its animator (weak, does not prevent GC).</summary>
    private static readonly ConditionalWeakTable<AvaloniaObject, ShimmerAnimator> Animators = new();

    static Shimmer()
    {
        IsActiveProperty.Changed.AddClassHandler<AvaloniaObject>((o, e) => EnsureAnimator(o));
        BaseColorProperty.Changed.AddClassHandler<AvaloniaObject>((o, e) => EnsureAnimator(o));
        HighlightColorProperty.Changed.AddClassHandler<AvaloniaObject>((o, e) => EnsureAnimator(o));
        DurationProperty.Changed.AddClassHandler<AvaloniaObject>((o, e) => EnsureAnimator(o));
        BrushProperty.Changed.AddClassHandler<AvaloniaObject>((o, e) => OnBrushPropertyChanged(o));
    }

    /// <summary>
    /// Ensures an animator exists for <paramref name="target"/>, creating it on
    /// first use.  <see cref="ShimmerText"/> / <see cref="ShimmerSelectableText"/>
    /// call this from their constructors so they share the same animator registry
    /// (and the same property instances) as the attached-property path.
    /// </summary>
    internal static void EnsureAnimator(AvaloniaObject target)
    {
        if (target is not Visual visual)
            return;

        Animators.GetValue(visual, CreateAnimator);
    }

    private static void OnBrushPropertyChanged(AvaloniaObject target)
    {
        if (target is not Visual visual)
            return;

        Animators.Remove(visual);
        EnsureAnimator(visual);
    }

    private static ShimmerAnimator CreateAnimator(AvaloniaObject target)
    {
        var visual = target as Visual
            ?? throw new ArgumentException("Shimmer can only be applied to visuals.", nameof(target));

        var brushProperty = target.GetValue(BrushProperty) as AvaloniaProperty<IBrush?>
            ?? InferBrushProperty(visual)
            ?? throw new InvalidOperationException(
                $"Shimmer: cannot infer a brush property for {target.GetType().Name}; " +
                "set Shimmer.BrushProperty explicitly.");
        
        return new ShimmerAnimator(
            visual,
            brushProperty,
            BaseColorProperty,
            HighlightColorProperty,
            DurationProperty,
            IsActiveProperty,
            OffsetProperty);
    }

    /// <summary>
    /// Infers the brush property to animate from the control type:
    /// <c>TextBlock.Foreground</c>, <c>Shape.Fill</c>, else <c>Border/Panel.Background</c>.
    /// </summary>
    private static AvaloniaProperty<IBrush?>? InferBrushProperty(Visual target) => target switch
    {
        TextBlock => TextBlock.ForegroundProperty,
        Shape => Shape.FillProperty,
        Border => Border.BackgroundProperty,
        Panel => Panel.BackgroundProperty,
        _ => null,
    };
}
