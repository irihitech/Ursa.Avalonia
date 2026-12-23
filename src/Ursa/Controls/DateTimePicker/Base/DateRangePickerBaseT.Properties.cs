using Avalonia;
using Avalonia.Data;

namespace Ursa.Controls;

#pragma warning disable AVP1002
public abstract partial class DateRangePickerBase<T>
{
    public static readonly StyledProperty<T?> SelectedStartDateProperty =
        AvaloniaProperty.Register<DateRangePickerBase<T>, T?>(
            nameof(SelectedStartDate),
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    public T? SelectedStartDate
    {
        get => GetValue(SelectedStartDateProperty);
        set => SetValue(SelectedStartDateProperty, value);
    }

    public static readonly StyledProperty<T?> SelectedEndDateProperty =
        AvaloniaProperty.Register<DateRangePickerBase<T>, T?>(
            nameof(SelectedEndDate),
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    public T? SelectedEndDate
    {
        get => GetValue(SelectedEndDateProperty);
        set => SetValue(SelectedEndDateProperty, value);
    }
}
