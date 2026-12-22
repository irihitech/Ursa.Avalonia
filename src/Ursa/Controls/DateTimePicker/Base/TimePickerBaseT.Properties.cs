using Avalonia;
using Avalonia.Data;

namespace Ursa.Controls;

#pragma warning disable AVP1002
public abstract partial class TimePickerBase<T>
{
    public static readonly StyledProperty<T?> SelectedTimeProperty =
        AvaloniaProperty.Register<TimePickerBase<T>, T?>(
            nameof(SelectedTime),
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    public T? SelectedTime
    {
        get => GetValue(SelectedTimeProperty);
        set => SetValue(SelectedTimeProperty, value);
    }
}
