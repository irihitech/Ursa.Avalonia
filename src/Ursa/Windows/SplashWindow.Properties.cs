using Avalonia;

namespace Ursa.Controls;

public abstract partial class SplashWindow
{
    public static readonly StyledProperty<TimeSpan?> CountDownProperty = AvaloniaProperty.Register<SplashWindow, TimeSpan?>(
        nameof(CountDown));

    public TimeSpan? CountDown
    {
        get => GetValue(CountDownProperty);
        set => SetValue(CountDownProperty, value);
    }
}
