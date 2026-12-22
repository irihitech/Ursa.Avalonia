using Avalonia;
using Avalonia.Data;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class Clock
{
    public static readonly StyledProperty<DateTime> TimeProperty = AvaloniaProperty.Register<Clock, DateTime>(
        nameof(Time), defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> ShowHourTicksProperty =
        ClockTicks.ShowHourTicksProperty.AddOwner<Clock>();

    public static readonly StyledProperty<bool> ShowMinuteTicksProperty =
        ClockTicks.ShowMinuteTicksProperty.AddOwner<Clock>();

    public static readonly StyledProperty<IBrush?> HandBrushProperty = AvaloniaProperty.Register<Clock, IBrush?>(
        nameof(HandBrush));

    public static readonly StyledProperty<bool> ShowHourHandProperty = AvaloniaProperty.Register<Clock, bool>(
        nameof(ShowHourHand), true);

    public static readonly StyledProperty<bool> ShowMinuteHandProperty = AvaloniaProperty.Register<Clock, bool>(
        nameof(ShowMinuteHand), true);

    public static readonly StyledProperty<bool> ShowSecondHandProperty = AvaloniaProperty.Register<Clock, bool>(
        nameof(ShowSecondHand), true);

    public static readonly StyledProperty<bool> IsSmoothProperty = AvaloniaProperty.Register<Clock, bool>(
        nameof(IsSmooth));

    public static readonly DirectProperty<Clock, double> HourAngleProperty =
        AvaloniaProperty.RegisterDirect<Clock, double>(
            nameof(HourAngle), o => o.HourAngle);

    public static readonly DirectProperty<Clock, double> MinuteAngleProperty =
        AvaloniaProperty.RegisterDirect<Clock, double>(
            nameof(MinuteAngle), o => o.MinuteAngle);

    public static readonly DirectProperty<Clock, double> SecondAngleProperty =
        AvaloniaProperty.RegisterDirect<Clock, double>(
            nameof(SecondAngle), o => o.SecondAngle, (o, v) => o.SecondAngle = v);

    public DateTime Time
    {
        get => GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
    }

    public bool ShowHourTicks
    {
        get => GetValue(ShowHourTicksProperty);
        set => SetValue(ShowHourTicksProperty, value);
    }

    public bool ShowMinuteTicks
    {
        get => GetValue(ShowMinuteTicksProperty);
        set => SetValue(ShowMinuteTicksProperty, value);
    }

    public IBrush? HandBrush
    {
        get => GetValue(HandBrushProperty);
        set => SetValue(HandBrushProperty, value);
    }

    public bool ShowHourHand
    {
        get => GetValue(ShowHourHandProperty);
        set => SetValue(ShowHourHandProperty, value);
    }

    public bool ShowMinuteHand
    {
        get => GetValue(ShowMinuteHandProperty);
        set => SetValue(ShowMinuteHandProperty, value);
    }

    public bool ShowSecondHand
    {
        get => GetValue(ShowSecondHandProperty);
        set => SetValue(ShowSecondHandProperty, value);
    }

    public bool IsSmooth
    {
        get => GetValue(IsSmoothProperty);
        set => SetValue(IsSmoothProperty, value);
    }

    public double HourAngle
    {
        get;
        private set => SetAndRaise(HourAngleProperty, ref field, value);
    }

    public double MinuteAngle
    {
        get;
        private set => SetAndRaise(MinuteAngleProperty, ref field, value);
    }

    public double SecondAngle
    {
        get;
        private set => SetAndRaise(SecondAngleProperty, ref field, value);
    }
}
