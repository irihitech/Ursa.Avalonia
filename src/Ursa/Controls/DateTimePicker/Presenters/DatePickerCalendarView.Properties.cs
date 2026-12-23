using Avalonia;

namespace Ursa.Controls;

public partial class DatePickerCalendarView
{
    internal static readonly DirectProperty<DatePickerCalendarView, DatePickerCalendarViewMode> ModeProperty =
        AvaloniaProperty.RegisterDirect<DatePickerCalendarView, DatePickerCalendarViewMode>(
            nameof(Mode),
            o => o.Mode,
            (o, v) => o.Mode = v);

    internal DatePickerCalendarViewMode Mode
    {
        get;
        set => SetAndRaise(ModeProperty, ref field, value);
    }

    public static readonly StyledProperty<bool> IsTodayHighlightedProperty =
        DatePickerBase.IsTodayHighlightedProperty.AddOwner<DatePickerCalendarView>();

    public bool IsTodayHighlighted
    {
        get => GetValue(IsTodayHighlightedProperty);
        set => SetValue(IsTodayHighlightedProperty, value);
    }

    public static readonly StyledProperty<DayOfWeek> FirstDayOfWeekProperty =
        DatePickerBase.FirstDayOfWeekProperty.AddOwner<DatePickerCalendarView>();

    public DayOfWeek FirstDayOfWeek
    {
        get => GetValue(FirstDayOfWeekProperty);
        set => SetValue(FirstDayOfWeekProperty, value);
    }

    internal static readonly DirectProperty<DatePickerCalendarView, DatePickerCalendarContext> ContextDateProperty =
        AvaloniaProperty.RegisterDirect<DatePickerCalendarView, DatePickerCalendarContext>(
            nameof(ContextDate),
            o => o.ContextDate,
            (o, v) => o.ContextDate = v);

    internal DatePickerCalendarContext ContextDate
    {
        get;
        set => SetAndRaise(ContextDateProperty, ref field, value);
    } = new();
}
