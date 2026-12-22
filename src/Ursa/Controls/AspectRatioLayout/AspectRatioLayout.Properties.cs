using Avalonia;
using Avalonia.Metadata;

namespace Ursa.Controls;

public partial class AspectRatioLayout
{
    public static readonly StyledProperty<List<AspectRatioLayoutItem>> ItemsProperty =
        AvaloniaProperty.Register<AspectRatioLayout, List<AspectRatioLayoutItem>>(
            nameof(Items));

    public static readonly StyledProperty<double> AspectRatioToleranceProperty =
        AvaloniaProperty.Register<AspectRatioLayout, double>(
            nameof(AspectRatioTolerance), 0.2);

    public static readonly DirectProperty<AspectRatioLayout, AspectRatioMode> CurrentAspectRatioModeProperty =
        AvaloniaProperty.RegisterDirect<AspectRatioLayout, AspectRatioMode>(
            nameof(CurrentAspectRatioMode), o => o.CurrentAspectRatioMode);

    public AspectRatioMode CurrentAspectRatioMode
    {
        get;
        set => SetAndRaise(CurrentAspectRatioModeProperty, ref field, value);
    }

    public static readonly StyledProperty<double> AspectRatioValueProperty =
        AvaloniaProperty.Register<AspectRatioLayout, double>(
            nameof(AspectRatioValue));

    public double AspectRatioValue
    {
        get => GetValue(AspectRatioValueProperty);
        set => SetValue(AspectRatioValueProperty, value);
    }

    [Content]
    public List<AspectRatioLayoutItem> Items
    {
        get => GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    public double AspectRatioTolerance
    {
        get => GetValue(AspectRatioToleranceProperty);
        set => SetValue(AspectRatioToleranceProperty, value);
    }
}
