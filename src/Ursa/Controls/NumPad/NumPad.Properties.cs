using Avalonia;
using Avalonia.Input;

namespace Ursa.Controls;

public partial class NumPad
{
    public static readonly StyledProperty<InputElement?> TargetProperty =
        AvaloniaProperty.Register<NumPad, InputElement?>(nameof(Target));

    public InputElement? Target
    {
        get => GetValue(TargetProperty);
        set => SetValue(TargetProperty, value);
    }

    public static readonly StyledProperty<bool> NumModeProperty =
        AvaloniaProperty.Register<NumPad, bool>(
            nameof(NumMode),
            defaultValue: true);

    public bool NumMode
    {
        get => GetValue(NumModeProperty);
        set => SetValue(NumModeProperty, value);
    }

    public static readonly AttachedProperty<bool> AttachProperty =
        AvaloniaProperty.RegisterAttached<NumPad, InputElement, bool>("Attach");

    public static bool GetAttach(InputElement obj) => obj.GetValue(AttachProperty);

    public static void SetAttach(InputElement obj, bool value) => obj.SetValue(AttachProperty, value);
}
