using Avalonia;

namespace Ursa.Controls;

public partial class StandardDialogWindow
{
    public static readonly StyledProperty<DialogButton> ButtonsProperty =
        AvaloniaProperty.Register<StandardDialogWindow, DialogButton>(
            nameof(Buttons));

    public static readonly StyledProperty<DialogMode> ModeProperty =
        AvaloniaProperty.Register<StandardDialogWindow, DialogMode>(
            nameof(Mode));

    public DialogButton Buttons
    {
        get => GetValue(ButtonsProperty);
        set => SetValue(ButtonsProperty, value);
    }

    public DialogMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }
}
