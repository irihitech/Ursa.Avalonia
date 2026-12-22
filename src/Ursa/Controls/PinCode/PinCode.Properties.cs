using System.Windows.Input;
using Avalonia;

namespace Ursa.Controls;

public partial class PinCode
{
    public static readonly StyledProperty<ICommand?> CompleteCommandProperty =
        AvaloniaProperty.Register<PinCode, ICommand?>(nameof(CompleteCommand));

    public ICommand? CompleteCommand
    {
        get => GetValue(CompleteCommandProperty);
        set => SetValue(CompleteCommandProperty, value);
    }

    public static readonly StyledProperty<int> CountProperty =
        AvaloniaProperty.Register<PinCode, int>(nameof(Count));

    public int Count
    {
        get => GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    public static readonly StyledProperty<char> PasswordCharProperty =
        AvaloniaProperty.Register<PinCode, char>(nameof(PasswordChar));

    public char PasswordChar
    {
        get => GetValue(PasswordCharProperty);
        set => SetValue(PasswordCharProperty, value);
    }

    public static readonly StyledProperty<PinCodeMode> ModeProperty =
        AvaloniaProperty.Register<PinCode, PinCodeMode>(
            nameof(Mode),
            defaultValue: PinCodeMode.Digit | PinCodeMode.Letter);

    public PinCodeMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    public static readonly DirectProperty<PinCode, IList<string>> DigitsProperty =
        AvaloniaProperty.RegisterDirect<PinCode, IList<string>>(
            nameof(Digits),
            o => o.Digits);

    public IList<string> Digits
    {
        get;
        private set => SetAndRaise(DigitsProperty, ref field, value);
    } = [];
}
