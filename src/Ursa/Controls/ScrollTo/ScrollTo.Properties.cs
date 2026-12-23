using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;
using Ursa.Common;

namespace Ursa.Controls;

public partial class ScrollTo
{
    public static readonly AttachedProperty<Position?> DirectionProperty =
        AvaloniaProperty.RegisterAttached<ScrollTo, Control, Position?>("Direction");

    public static Position? GetDirection(Control obj) => obj.GetValue(DirectionProperty);

    public static void SetDirection(Control obj, Position value) => obj.SetValue(DirectionProperty, value);

    public static readonly AttachedProperty<ControlTheme?> ButtonThemeProperty =
        AvaloniaProperty.RegisterAttached<ScrollTo, Control, ControlTheme?>("ButtonTheme");

    public static ControlTheme? GetButtonTheme(Control obj) => obj.GetValue(ButtonThemeProperty);

    public static void SetButtonTheme(Control obj, ControlTheme? value) => obj.SetValue(ButtonThemeProperty, value);
}
