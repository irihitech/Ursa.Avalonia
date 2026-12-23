using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Layout;

namespace Ursa.Controls;

public partial class RangeTrack
{
    public static readonly StyledProperty<double> MinimumProperty =
        AvaloniaProperty.Register<RangeTrack, double>(
            nameof(Minimum),
            coerce: CoerceMinimum,
            defaultBindingMode: BindingMode.TwoWay);

    public double Minimum
    {
        get => GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<RangeTrack, double>(
            nameof(Maximum),
            coerce: CoerceMaximum,
            defaultBindingMode: BindingMode.TwoWay);

    public double Maximum
    {
        get => GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public static readonly StyledProperty<double> LowerValueProperty =
        AvaloniaProperty.Register<RangeTrack, double>(
            nameof(LowerValue),
            coerce: CoerceLowerValue,
            defaultBindingMode: BindingMode.TwoWay);

    public double LowerValue
    {
        get => GetValue(LowerValueProperty);
        set => SetValue(LowerValueProperty, value);
    }

    public static readonly StyledProperty<double> UpperValueProperty =
        AvaloniaProperty.Register<RangeTrack, double>(
            nameof(UpperValue),
            coerce: CoerceUpperValue,
            defaultBindingMode: BindingMode.TwoWay);

    public double UpperValue
    {
        get => GetValue(UpperValueProperty);
        set => SetValue(UpperValueProperty, value);
    }

    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<RangeTrack, Orientation>(nameof(Orientation));

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public static readonly StyledProperty<Control?> UpperSectionProperty =
        AvaloniaProperty.Register<RangeTrack, Control?>(nameof(UpperSection));

    public Control? UpperSection
    {
        get => GetValue(UpperSectionProperty);
        set => SetValue(UpperSectionProperty, value);
    }

    public static readonly StyledProperty<Control?> LowerSectionProperty =
        AvaloniaProperty.Register<RangeTrack, Control?>(nameof(LowerSection));

    public Control? LowerSection
    {
        get => GetValue(LowerSectionProperty);
        set => SetValue(LowerSectionProperty, value);
    }

    public static readonly StyledProperty<Control?> InnerSectionProperty =
        AvaloniaProperty.Register<RangeTrack, Control?>(nameof(InnerSection));

    public Control? InnerSection
    {
        get => GetValue(InnerSectionProperty);
        set => SetValue(InnerSectionProperty, value);
    }

    public static readonly StyledProperty<Control?> TrackBackgroundProperty =
        AvaloniaProperty.Register<RangeTrack, Control?>(nameof(TrackBackground));

    public Control? TrackBackground
    {
        get => GetValue(TrackBackgroundProperty);
        set => SetValue(TrackBackgroundProperty, value);
    }

    public static readonly StyledProperty<Thumb?> UpperThumbProperty =
        AvaloniaProperty.Register<RangeTrack, Thumb?>(nameof(UpperThumb));

    public Thumb? UpperThumb
    {
        get => GetValue(UpperThumbProperty);
        set => SetValue(UpperThumbProperty, value);
    }

    public static readonly StyledProperty<Thumb?> LowerThumbProperty =
        AvaloniaProperty.Register<RangeTrack, Thumb?>(nameof(LowerThumb));

    public Thumb? LowerThumb
    {
        get => GetValue(LowerThumbProperty);
        set => SetValue(LowerThumbProperty, value);
    }

    public static readonly StyledProperty<bool> IsDirectionReversedProperty =
        AvaloniaProperty.Register<RangeTrack, bool>(nameof(IsDirectionReversed));

    public bool IsDirectionReversed
    {
        get => GetValue(IsDirectionReversedProperty);
        set => SetValue(IsDirectionReversedProperty, value);
    }
}
