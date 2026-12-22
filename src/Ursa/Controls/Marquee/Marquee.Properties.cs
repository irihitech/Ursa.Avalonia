using Avalonia;

namespace Ursa.Controls;

public partial class Marquee
{
    public static readonly StyledProperty<bool> IsRunningProperty =
        AvaloniaProperty.Register<Marquee, bool>(
            nameof(IsRunning),
            true);

    public bool IsRunning
    {
        get => GetValue(IsRunningProperty);
        set => SetValue(IsRunningProperty, value);
    }

    public static readonly StyledProperty<Direction> DirectionProperty =
        AvaloniaProperty.Register<Marquee, Direction>(nameof(Direction));

    public Direction Direction
    {
        get => GetValue(DirectionProperty);
        set => SetValue(DirectionProperty, value);
    }

    public static readonly StyledProperty<double> SpeedProperty =
        AvaloniaProperty.Register<Marquee, double>(
            nameof(Speed),
            60.0,
            coerce: OnCoerceSpeed);

    /// <summary>Scroll speed in device-independent pixels per second.</summary>
    public double Speed
    {
        get => GetValue(SpeedProperty);
        set => SetValue(SpeedProperty, value);
    }
}
