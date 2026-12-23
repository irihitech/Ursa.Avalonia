using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls.Primitives;
using Avalonia.Styling;

namespace Ursa.Controls;

public abstract partial class NumberDisplayerBase : TemplatedControl
{
}

public abstract partial class NumberDisplayer<T>: NumberDisplayerBase
{
    private Animation? _animation;
    private CancellationTokenSource _cts = new ();

    static NumberDisplayer()
    {
        ValueProperty.Changed.AddClassHandler<NumberDisplayer<T>, T?>((item, args) =>
        {
            item.OnValueChanged(args.OldValue.Value, args.NewValue.Value);
        });
        InternalValueProperty.Changed.AddClassHandler<NumberDisplayer<T>, T?>((item, args) =>
        {
            item.InternalText = args.NewValue.Value is null ? string.Empty : item.GetString(args.NewValue.Value);
        });
        DurationProperty.Changed.AddClassHandler<NumberDisplayer<T>, TimeSpan>((item, args) =>item.OnDurationChanged(args));
    }
    
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _animation = new Animation
        {
            Duration = Duration,
            FillMode = FillMode.Forward
        };
        _animation.Children.Add(new KeyFrame()
        {
            Cue = new Cue(0.0),
            Setters = { new Setter{Property = InternalValueProperty } }
        });
        _animation.Children.Add(new KeyFrame()
        {
            Cue = new Cue(1.0),
            Setters = { new Setter{Property = InternalValueProperty } }
        });
        Animation.SetAnimator(_animation.Children[0].Setters[0], GetAnimator());
        Animation.SetAnimator(_animation.Children[1].Setters[0], GetAnimator());
        
        // Display value directly to text on initialization in case value equals to default. 
        SetCurrentValue(InternalTextProperty, this.GetString(Value));
    }

    private void OnDurationChanged(AvaloniaPropertyChangedEventArgs<TimeSpan> args)
    {
        if (_animation is null) return;
        _animation.Duration = args.NewValue.Value;
    }

    private void OnValueChanged(T? oldValue, T? newValue)
    {
        if (_animation is null)
        {
            SetCurrentValue(InternalValueProperty, newValue);
            return;
        }
        _cts.Cancel();
        _cts = new CancellationTokenSource();
        (_animation.Children[0].Setters[0] as Setter)!.Value = oldValue;
        (_animation.Children[1].Setters[0] as Setter)!.Value = newValue;
        _animation.RunAsync(this, _cts.Token);
    }

    protected abstract InterpolatingAnimator<T> GetAnimator();
    
    protected abstract string GetString(T? value);
}
