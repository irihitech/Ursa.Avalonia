using Avalonia;
using Avalonia.Controls;

namespace Ursa.Controls;

public partial class ProportionalCanvas
{
    /// <summary>
    /// A special <see cref="RelativeScalar"/> used as the default value for all four
    /// attached properties.  Callers can detect "not set" by checking
    /// <c>double.IsNaN(value.Scalar)</c>.
    /// </summary>
    internal static readonly RelativeScalar UnsetValue =
        new(double.NaN, RelativeUnit.Absolute);

    /// <summary>
    /// Defines the <c>ProportionalCanvas.Left</c> attached property.
    /// </summary>
    public static readonly AttachedProperty<RelativeScalar> LeftProperty =
        AvaloniaProperty.RegisterAttached<ProportionalCanvas, Control, RelativeScalar>(
            "Left",
            UnsetValue,
            true);

    /// <summary>Gets the value of the <c>ProportionalCanvas.Left</c> attached property.</summary>
    public static RelativeScalar GetLeft(Control element) => element.GetValue(LeftProperty);

    /// <summary>Sets the value of the <c>ProportionalCanvas.Left</c> attached property.</summary>
    public static void SetLeft(Control element, RelativeScalar value) => element.SetValue(LeftProperty, value);

    /// <summary>
    /// Defines the <c>ProportionalCanvas.Top</c> attached property.
    /// </summary>
    public static readonly AttachedProperty<RelativeScalar> TopProperty =
        AvaloniaProperty.RegisterAttached<ProportionalCanvas, Control, RelativeScalar>(
            "Top",
            UnsetValue,
            true);

    /// <summary>Gets the value of the <c>ProportionalCanvas.Top</c> attached property.</summary>
    public static RelativeScalar GetTop(Control element) => element.GetValue(TopProperty);

    /// <summary>Sets the value of the <c>ProportionalCanvas.Top</c> attached property.</summary>
    public static void SetTop(Control element, RelativeScalar value) => element.SetValue(TopProperty, value);

    /// <summary>
    /// Defines the <c>ProportionalCanvas.Right</c> attached property.
    /// </summary>
    public static readonly AttachedProperty<RelativeScalar> RightProperty =
        AvaloniaProperty.RegisterAttached<ProportionalCanvas, Control, RelativeScalar>(
            "Right",
            UnsetValue,
            true);

    /// <summary>Gets the value of the <c>ProportionalCanvas.Right</c> attached property.</summary>
    public static RelativeScalar GetRight(Control element) => element.GetValue(RightProperty);

    /// <summary>Sets the value of the <c>ProportionalCanvas.Right</c> attached property.</summary>
    public static void SetRight(Control element, RelativeScalar value) => element.SetValue(RightProperty, value);

    /// <summary>
    /// Defines the <c>ProportionalCanvas.Bottom</c> attached property.
    /// </summary>
    public static readonly AttachedProperty<RelativeScalar> BottomProperty =
        AvaloniaProperty.RegisterAttached<ProportionalCanvas, Control, RelativeScalar>(
            "Bottom",
            UnsetValue,
            true);

    /// <summary>Gets the value of the <c>ProportionalCanvas.Bottom</c> attached property.</summary>
    public static RelativeScalar GetBottom(Control element) => element.GetValue(BottomProperty);

    /// <summary>Sets the value of the <c>ProportionalCanvas.Bottom</c> attached property.</summary>
    public static void SetBottom(Control element, RelativeScalar value) => element.SetValue(BottomProperty, value);
}
