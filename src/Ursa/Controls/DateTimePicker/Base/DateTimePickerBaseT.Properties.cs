using Avalonia;
using Avalonia.Data;

namespace Ursa.Controls;

#pragma warning disable AVP1002
public abstract partial class DateTimePickerBase<T>
{
    public static readonly StyledProperty<T?> SelectedDateProperty =
        AvaloniaProperty.Register<DateTimePickerBase<T>, T?>(
            nameof(SelectedDate),
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    public T? SelectedDate
    {
        get => GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }
}
