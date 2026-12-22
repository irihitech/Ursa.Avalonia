using Avalonia;
using Avalonia.Controls;

namespace Ursa.Controls;

public partial class ProportionalCanvas
{
    /// <summary>An unset edge has a NaN scalar. Test it with <see cref="double.IsNaN(double)"/>.</summary>
    internal static readonly RelativeScalar UnsetValue =
        new(double.NaN, RelativeUnit.Absolute);

    public static readonly AttachedProperty<RelativeScalar> LeftProperty =
        AvaloniaProperty.RegisterAttached<ProportionalCanvas, Control, RelativeScalar>(
            "Left",
            UnsetValue,
            true);

    public static RelativeScalar GetLeft(Control element) => element.GetValue(LeftProperty);

    public static void SetLeft(Control element, RelativeScalar value) => element.SetValue(LeftProperty, value);

    public static readonly AttachedProperty<RelativeScalar> TopProperty =
        AvaloniaProperty.RegisterAttached<ProportionalCanvas, Control, RelativeScalar>(
            "Top",
            UnsetValue,
            true);

    public static RelativeScalar GetTop(Control element) => element.GetValue(TopProperty);

    public static void SetTop(Control element, RelativeScalar value) => element.SetValue(TopProperty, value);

    public static readonly AttachedProperty<RelativeScalar> RightProperty =
        AvaloniaProperty.RegisterAttached<ProportionalCanvas, Control, RelativeScalar>(
            "Right",
            UnsetValue,
            true);

    public static RelativeScalar GetRight(Control element) => element.GetValue(RightProperty);

    public static void SetRight(Control element, RelativeScalar value) => element.SetValue(RightProperty, value);

    public static readonly AttachedProperty<RelativeScalar> BottomProperty =
        AvaloniaProperty.RegisterAttached<ProportionalCanvas, Control, RelativeScalar>(
            "Bottom",
            UnsetValue,
            true);

    public static RelativeScalar GetBottom(Control element) => element.GetValue(BottomProperty);

    public static void SetBottom(Control element, RelativeScalar value) => element.SetValue(BottomProperty, value);
}
