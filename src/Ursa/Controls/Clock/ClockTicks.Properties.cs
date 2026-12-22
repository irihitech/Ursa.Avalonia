using Avalonia;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class ClockTicks
{
    public static readonly StyledProperty<bool> ShowHourTicksProperty =
        AvaloniaProperty.Register<ClockTicks, bool>(
            nameof(ShowHourTicks),
            true);

    public bool ShowHourTicks
    {
        get => GetValue(ShowHourTicksProperty);
        set => SetValue(ShowHourTicksProperty, value);
    }

    public static readonly StyledProperty<bool> ShowMinuteTicksProperty =
        AvaloniaProperty.Register<ClockTicks, bool>(
            nameof(ShowMinuteTicks),
            true);

    public bool ShowMinuteTicks
    {
        get => GetValue(ShowMinuteTicksProperty);
        set => SetValue(ShowMinuteTicksProperty, value);
    }

    public static readonly StyledProperty<IBrush?> HourTickForegroundProperty =
        AvaloniaProperty.Register<ClockTicks, IBrush?>(nameof(HourTickForeground));

    public IBrush? HourTickForeground
    {
        get => GetValue(HourTickForegroundProperty);
        set => SetValue(HourTickForegroundProperty, value);
    }

    public static readonly StyledProperty<IBrush?> MinuteTickForegroundProperty =
        AvaloniaProperty.Register<ClockTicks, IBrush?>(nameof(MinuteTickForeground));

    public IBrush? MinuteTickForeground
    {
        get => GetValue(MinuteTickForegroundProperty);
        set => SetValue(MinuteTickForegroundProperty, value);
    }

    public static readonly StyledProperty<double> HourTickLengthProperty =
        AvaloniaProperty.Register<ClockTicks, double>(
            nameof(HourTickLength),
            10);

    public double HourTickLength
    {
        get => GetValue(HourTickLengthProperty);
        set => SetValue(HourTickLengthProperty, value);
    }

    public static readonly StyledProperty<double> MinuteTickLengthProperty =
        AvaloniaProperty.Register<ClockTicks, double>(
            nameof(MinuteTickLength),
            5);

    public double MinuteTickLength
    {
        get => GetValue(MinuteTickLengthProperty);
        set => SetValue(MinuteTickLengthProperty, value);
    }

    public static readonly StyledProperty<double> HourTickWidthProperty =
        AvaloniaProperty.Register<ClockTicks, double>(
            nameof(HourTickWidth),
            2);

    public double HourTickWidth
    {
        get => GetValue(HourTickWidthProperty);
        set => SetValue(HourTickWidthProperty, value);
    }

    public static readonly StyledProperty<double> MinuteTickWidthProperty =
        AvaloniaProperty.Register<ClockTicks, double>(
            nameof(MinuteTickWidth),
            1);

    public double MinuteTickWidth
    {
        get => GetValue(MinuteTickWidthProperty);
        set => SetValue(MinuteTickWidthProperty, value);
    }
}
