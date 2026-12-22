using Avalonia;

namespace Ursa.Controls;

public partial class StandardDialogControl
{
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<StandardDialogControl, string?>(
            nameof(Title));

    public static readonly StyledProperty<DialogButton> ButtonsProperty =
        AvaloniaProperty.Register<StandardDialogControl, DialogButton>(
            nameof(Buttons));

    public static readonly StyledProperty<DialogMode> ModeProperty =
        AvaloniaProperty.Register<StandardDialogControl, DialogMode>(
            nameof(Mode));

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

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
