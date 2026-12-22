using Avalonia;
using Avalonia.Controls;

namespace Ursa.Controls;

public partial class SelectionList
{
    public static readonly StyledProperty<Control?> IndicatorProperty =
        AvaloniaProperty.Register<SelectionList, Control?>(
            nameof(Indicator));

    public Control? Indicator
    {
        get => GetValue(IndicatorProperty);
        set => SetValue(IndicatorProperty, value);
    }
}
