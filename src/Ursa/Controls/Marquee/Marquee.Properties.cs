using Avalonia;

namespace Ursa.Controls;

public partial class Marquee
{
    /// <summary>
    ///     Defines the <see cref="IsRunning" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsRunningProperty =
        AvaloniaProperty.Register<Marquee, bool>(
            nameof(IsRunning),
            true);

    /// <summary>
    ///     Gets or sets a value indicating whether the marquee is running.
    /// </summary>
    public bool IsRunning
    {
        get => GetValue(IsRunningProperty);
        set => SetValue(IsRunningProperty, value);
    }

    /// <summary>
    ///     Defines the <see cref="Direction" /> property.
    /// </summary>
    public static readonly StyledProperty<Direction> DirectionProperty =
        AvaloniaProperty.Register<Marquee, Direction>(nameof(Direction));

    /// <summary>
    ///     Gets or sets the direction of the marquee.
    /// </summary>
    public Direction Direction
    {
        get => GetValue(DirectionProperty);
        set => SetValue(DirectionProperty, value);
    }

    /// <summary>
    ///     Defines the <see cref="Speed" /> property.
    /// </summary>
    public static readonly StyledProperty<double> SpeedProperty =
        AvaloniaProperty.Register<Marquee, double>(
            nameof(Speed),
            60.0,
            coerce: OnCoerceSpeed);

    /// <summary>
    ///     Gets or sets the speed of the marquee. Point per second.
    /// </summary>
    public double Speed
    {
        get => GetValue(SpeedProperty);
        set => SetValue(SpeedProperty, value);
    }
}
