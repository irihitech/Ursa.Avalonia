using Avalonia;

namespace Ursa.Controls;

public partial class ThemeToggleButton
{
    public static readonly StyledProperty<bool> IsThreeStateProperty = AvaloniaProperty.Register<ThemeToggleButton, bool>(
        nameof(IsThreeState));

    public bool IsThreeState
    {
        get => GetValue(IsThreeStateProperty);
        set => SetValue(IsThreeStateProperty, value);
    }
}
