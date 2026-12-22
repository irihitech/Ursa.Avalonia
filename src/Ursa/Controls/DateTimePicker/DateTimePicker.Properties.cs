using Avalonia;

namespace Ursa.Controls;

public partial class DateTimePicker
{
    public static readonly StyledProperty<DateTimeKind> DefaultDateKindProperty =
        AvaloniaProperty.Register<DateTimePicker, DateTimeKind>(
            nameof(DefaultDateKind),
            DateTimeKind.Unspecified);

    public DateTimeKind DefaultDateKind
    {
        get => GetValue(DefaultDateKindProperty);
        set => SetValue(DefaultDateKindProperty, value);
    }
}
