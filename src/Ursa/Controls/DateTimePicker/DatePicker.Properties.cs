using Avalonia;

namespace Ursa.Controls;

public partial class DatePicker
{
    public static readonly StyledProperty<DateTimeKind> DefaultDateKindProperty =
        AvaloniaProperty.Register<DatePicker, DateTimeKind>(
            nameof(DefaultDateKind),
            DateTimeKind.Unspecified);

    public DateTimeKind DefaultDateKind
    {
        get => GetValue(DefaultDateKindProperty);
        set => SetValue(DefaultDateKindProperty, value);
    }
}
