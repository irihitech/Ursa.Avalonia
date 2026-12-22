using Avalonia;

namespace Ursa.Controls;

public partial class AspectRatioLayoutItem
{
    public static readonly StyledProperty<AspectRatioMode> AcceptAspectRatioModeProperty =
        AvaloniaProperty.Register<AspectRatioLayoutItem, AspectRatioMode>(nameof(AcceptAspectRatioMode));

    public AspectRatioMode AcceptAspectRatioMode
    {
        get => GetValue(AcceptAspectRatioModeProperty);
        set => SetValue(AcceptAspectRatioModeProperty, value);
    }

    public static readonly StyledProperty<double> StartAspectRatioValueProperty =
        AvaloniaProperty.Register<AspectRatioLayoutItem, double>(
            nameof(StartAspectRatioValue),
            defaultValue: double.NaN);

    public double StartAspectRatioValue
    {
        get => GetValue(StartAspectRatioValueProperty);
        set => SetValue(StartAspectRatioValueProperty, value);
    }

    public static readonly StyledProperty<double> EndAspectRatioValueProperty =
        AvaloniaProperty.Register<AspectRatioLayoutItem, double>(
            nameof(EndAspectRatioValue),
            defaultValue: double.NaN);

    public double EndAspectRatioValue
    {
        get => GetValue(EndAspectRatioValueProperty);
        set => SetValue(EndAspectRatioValueProperty, value);
    }
}
