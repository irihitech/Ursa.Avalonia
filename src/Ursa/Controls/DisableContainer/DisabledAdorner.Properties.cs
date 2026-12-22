using Avalonia;
using Avalonia.Input;

namespace Ursa.Controls;

public partial class DisabledAdorner
{
    public static readonly AttachedProperty<bool> IsEnabledProperty =
        AvaloniaProperty.RegisterAttached<DisabledAdorner, InputElement, bool>("IsEnabled");

    public static bool GetIsEnabled(InputElement obj) => obj.GetValue(IsEnabledProperty);

    public static void SetIsEnabled(InputElement obj, bool value) => obj.SetValue(IsEnabledProperty, value);

    public static readonly AttachedProperty<object?> DisabledTipProperty =
        AvaloniaProperty.RegisterAttached<DisabledAdorner, InputElement, object?>("DisabledTip");

    public static object? GetDisabledTip(InputElement obj) => obj.GetValue(DisabledTipProperty);

    public static void SetDisabledTip(InputElement obj, object? value) => obj.SetValue(DisabledTipProperty, value);
}
