using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Styling;

namespace Ursa.Helpers;

public delegate Animation SizeAnimationHelperAnimationGeneratorDelegate(Control animationTargetControl,
    Size oldDesiredSize,
    Size newDesiredSize);

public partial class SizeAnimationHelper : AvaloniaObject
{
    static SizeAnimationHelper()
    {
        EnableWHAnimationProperty.Changed.AddClassHandler<Control>(OnPropertyChanged);
    }
    
    private static Animation CreateAnimationPropertyDefaultValue(Control animationTargetControl, Size oldDesiredSize,
        Size newDesiredSize)
    {
        return new Animation
        {
            Duration = TimeSpan.FromMilliseconds(300),
            Easing = new CubicEaseInOut(),
            FillMode = FillMode.None,
            Children =
            {
                new KeyFrame
                {
                    Cue = new Cue(0.0),
                    Setters =
                    {
                        new Setter(Layoutable.WidthProperty, oldDesiredSize.Width),
                        new Setter(Layoutable.HeightProperty, oldDesiredSize.Height)
                    }
                },
                new KeyFrame
                {
                    Cue = new Cue(1.0),
                    Setters =
                    {
                        new Setter(Layoutable.WidthProperty, newDesiredSize.Width),
                        new Setter(Layoutable.HeightProperty, newDesiredSize.Height)
                    }
                }
            }
        };
    }

    private static void OnPropertyChanged(Control obj, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property != EnableWHAnimationProperty) return;
        _ = change.NewValue is bool value ? value : throw new ArgumentNullException();
        if (value)
        {
            var triggerProperty = GetTriggerAvaloniaProperty(obj);
            if (triggerProperty == null)
            {
                throw new InvalidOperationException(
                    "SizeAnimationHelper requires TriggerAvaloniaProperty to be set when EnableWHAnimation is true.");
            }

            if (triggerProperty == Visual.BoundsProperty ||
                triggerProperty == Layoutable.DesiredSizeProperty)
            {
                throw new InvalidOperationException(
                    "SizeAnimationHelper does not support Visual.BoundsProperty or Layoutable.DesiredSizeProperty as trigger property.");
            }

            if (obj.IsLoaded)
            {
                obj.PropertyChanged += AnimationTargetOnPropertyChanged;
            }
            else
            {
                obj.Loaded += ObjOnLoaded;
            }
        }
        else
        {
            obj.Loaded -= ObjOnLoaded;
            obj.PropertyChanged -= AnimationTargetOnPropertyChanged;
        }

        void ObjOnLoaded(object? sender, RoutedEventArgs e)
        {
            obj.PropertyChanged += AnimationTargetOnPropertyChanged;
            obj.Loaded -= ObjOnLoaded;
        }
    }

    private static void AnimationTargetOnPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (sender is not Control control ||
            GetEnableWHAnimation(control) is false ||
            e.Property != GetTriggerAvaloniaProperty(control) ||
            e.Property == Visual.BoundsProperty ||
            control.IsLoaded is false ||
            control.IsVisible is false) return;
        var cancellationTokenSource = GetAnimationCancellationTokenSource(control);
        cancellationTokenSource?.Cancel();
        cancellationTokenSource?.Dispose();
        cancellationTokenSource = new CancellationTokenSource();
        SetAnimationCancellationTokenSource(control, cancellationTokenSource);

        var oldValue = control.DesiredSize;
        control.UpdateLayout();
        var newValue = control.DesiredSize;
        control.InvalidateArrange();
        var animation = GetCreateAnimation(control)(control, oldValue, newValue);
        animation.RunAsync(control, cancellationTokenSource.Token);
    }
}