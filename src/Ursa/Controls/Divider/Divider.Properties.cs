using Avalonia;
using Avalonia.Layout;

namespace Ursa.Controls;

public partial class Divider
{

    public static readonly StyledProperty<Orientation> OrientationProperty = AvaloniaProperty.Register<Divider, Orientation>(
            nameof(Orientation));
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }
}
