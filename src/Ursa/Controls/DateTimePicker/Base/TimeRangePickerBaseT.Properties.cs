using Avalonia;
using Avalonia.Data;

namespace Ursa.Controls;

#pragma warning disable AVP1002
public abstract partial class TimeRangePickerBase<T>
{
    public static readonly StyledProperty<T?> SelectedStartTimeProperty =
        AvaloniaProperty.Register<TimeRangePickerBase<T>, T?>(
            nameof(SelectedStartTime),
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    public T? SelectedStartTime
    {
        get => GetValue(SelectedStartTimeProperty);
        set => SetValue(SelectedStartTimeProperty, value);
    }

    public static readonly StyledProperty<T?> SelectedEndTimeProperty =
        AvaloniaProperty.Register<TimeRangePickerBase<T>, T?>(
            nameof(SelectedEndTime),
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    public T? SelectedEndTime
    {
        get => GetValue(SelectedEndTimeProperty);
        set => SetValue(SelectedEndTimeProperty, value);
    }
}
