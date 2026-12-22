using Avalonia;
using Avalonia.Data;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class Clock
{
    public static readonly StyledProperty<DateTime> TimeProperty =
        AvaloniaProperty.Register<Clock, DateTime>(
            nameof(Time),
            defaultBindingMode: BindingMode.TwoWay);

    public DateTime Time
    {
        get => GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
    }

    public static readonly StyledProperty<bool> ShowHourTicksProperty =
        ClockTicks.ShowHourTicksProperty.AddOwner<Clock>();

    public bool ShowHourTicks
    {
        get => GetValue(ShowHourTicksProperty);
        set => SetValue(ShowHourTicksProperty, value);
    }

    public static readonly StyledProperty<bool> ShowMinuteTicksProperty =
        ClockTicks.ShowMinuteTicksProperty.AddOwner<Clock>();

    public bool ShowMinuteTicks
    {
        get => GetValue(ShowMinuteTicksProperty);
        set => SetValue(ShowMinuteTicksProperty, value);
    }

    public static readonly StyledProperty<IBrush?> HandBrushProperty =
        AvaloniaProperty.Register<Clock, IBrush?>(nameof(HandBrush));

    public IBrush? HandBrush
    {
        get => GetValue(HandBrushProperty);
        set => SetValue(HandBrushProperty, value);
    }

    public static readonly StyledProperty<bool> ShowHourHandProperty =
        AvaloniaProperty.Register<Clock, bool>(
            nameof(ShowHourHand),
            true);

    public bool ShowHourHand
    {
        get => GetValue(ShowHourHandProperty);
        set => SetValue(ShowHourHandProperty, value);
    }

    public static readonly StyledProperty<bool> ShowMinuteHandProperty =
        AvaloniaProperty.Register<Clock, bool>(
            nameof(ShowMinuteHand),
            true);

    public bool ShowMinuteHand
    {
        get => GetValue(ShowMinuteHandProperty);
        set => SetValue(ShowMinuteHandProperty, value);
    }

    public static readonly StyledProperty<bool> ShowSecondHandProperty =
        AvaloniaProperty.Register<Clock, bool>(
            nameof(ShowSecondHand),
            true);

    public bool ShowSecondHand
    {
        get => GetValue(ShowSecondHandProperty);
        set => SetValue(ShowSecondHandProperty, value);
    }

    public static readonly StyledProperty<bool> IsSmoothProperty =
        AvaloniaProperty.Register<Clock, bool>(nameof(IsSmooth));

    public bool IsSmooth
    {
        get => GetValue(IsSmoothProperty);
        set => SetValue(IsSmoothProperty, value);
    }

    public static readonly DirectProperty<Clock, double> HourAngleProperty =
        AvaloniaProperty.RegisterDirect<Clock, double>(
            nameof(HourAngle),
            o => o.HourAngle);

    public double HourAngle
    {
        get;
        private set => SetAndRaise(HourAngleProperty, ref field, value);
    }

    public static readonly DirectProperty<Clock, double> MinuteAngleProperty =
        AvaloniaProperty.RegisterDirect<Clock, double>(
            nameof(MinuteAngle),
            o => o.MinuteAngle);

    public double MinuteAngle
    {
        get;
        private set => SetAndRaise(MinuteAngleProperty, ref field, value);
    }

    public static readonly DirectProperty<Clock, double> SecondAngleProperty =
        AvaloniaProperty.RegisterDirect<Clock, double>(
            nameof(SecondAngle),
            o => o.SecondAngle,
            (o, v) => o.SecondAngle = v);

    public double SecondAngle
    {
        get;
        private set => SetAndRaise(SecondAngleProperty, ref field, value);
    }
}
