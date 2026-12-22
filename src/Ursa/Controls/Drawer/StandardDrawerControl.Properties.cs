using Avalonia;

namespace Ursa.Controls;

public partial class StandardDrawerControl
{
    public static readonly StyledProperty<DialogButton> ButtonsProperty =
        AvaloniaProperty.Register<StandardDrawerControl, DialogButton>(
            nameof(Buttons),
            DialogButton.OKCancel);

    public DialogButton Buttons
    {
        get => GetValue(ButtonsProperty);
        set => SetValue(ButtonsProperty, value);
    }

    public static readonly StyledProperty<DialogMode> ModeProperty =
        AvaloniaProperty.Register<StandardDrawerControl, DialogMode>(
            nameof(Mode),
            DialogMode.None);

    public DialogMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<StandardDrawerControl, string?>(nameof(Title));

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }
}
