using Avalonia;

namespace Ursa.Controls;

public partial class DateRangePicker
{
    public static readonly StyledProperty<DateTimeKind> DefaultDateKindProperty =
        AvaloniaProperty.Register<DateRangePicker, DateTimeKind>(
            nameof(DefaultDateKind),
            DateTimeKind.Unspecified);

    public DateTimeKind DefaultDateKind
    {
        get => GetValue(DefaultDateKindProperty);
        set => SetValue(DefaultDateKindProperty, value);
    }
}
