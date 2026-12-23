using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Styling;

namespace Ursa.Controls;

[TemplatePart(PART_ClockTicks, typeof(ClockTicks))]
public partial class Clock : TemplatedControl
{
    public const string PART_ClockTicks = "PART_ClockTicks";

    static Clock()
    {
        TimeProperty.Changed.AddClassHandler<Clock, DateTime>((clock, args) => clock.OnTimeChanged(args));
        IsSmoothProperty.Changed.AddClassHandler<Clock, bool>((clock, args) => clock.OnIsSmoothChanged(args));
    }

    private void OnIsSmoothChanged(AvaloniaPropertyChangedEventArgs<bool> args)
    {
        if (args.NewValue.Value && !_cts.IsCancellationRequested )
        {
            _cts.Cancel();
        }
    }

    private Animation _secondsAnimation = new Animation()
    {
        FillMode = FillMode.Forward,
        Duration = TimeSpan.FromSeconds(1),
        Children =
        {
            new KeyFrame
            {
                Cue = new Cue(0.0),
                Setters = { new Setter { Property = SecondAngleProperty } }
            },
            new KeyFrame
            {
                Cue = new Cue(1.0),
                Setters = { new Setter { Property = SecondAngleProperty } }
            }
        }
    };

    private CancellationTokenSource _cts = new CancellationTokenSource();

    private void OnTimeChanged(AvaloniaPropertyChangedEventArgs<DateTime> args)
    {
        var oldSeconds = args.OldValue.Value.Second;
        var time = args.NewValue.Value;
        var hour = time.Hour;
        var minute = time.Minute;
        var second = time.Second;
        var hourAngle = 360.0 / 12 * hour + 360.0 / 12 / 60 * minute;
        var minuteAngle = 360.0 / 60 * minute + 360.0 / 60 / 60 * second;
        if (second == 0) second = 60;
        var oldSecondAngle = 360.0 / 60 * oldSeconds; 
        var secondAngle = 360.0 / 60 * second;
        HourAngle = hourAngle;
        MinuteAngle = minuteAngle;
        if (!IsLoaded || !IsSmooth)
        {
            SecondAngle = secondAngle;
        }
        else
        {
            _cts.Cancel();
            _cts.Dispose();
            _cts = new CancellationTokenSource();
            if (_secondsAnimation.Children[0].Setters[0] is Setter start)
            {
                start.Value = oldSecondAngle;
            }
            if (_secondsAnimation.Children[1].Setters[0] is Setter end)
            {
                end.Value = secondAngle;
            }
            _secondsAnimation.RunAsync(this, _cts.Token);
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var min = Math.Min(availableSize.Height, availableSize.Width);
        var newSize = new Size(min, min);
        var size = base.MeasureOverride(newSize);
        return size;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var min = Math.Min(finalSize.Height, finalSize.Width);
        var newSize = new Size(min, min);
        var size = base.ArrangeOverride(newSize);
        return size;
    }
}
