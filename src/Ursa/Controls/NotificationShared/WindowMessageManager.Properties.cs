using Avalonia;

namespace Ursa.Controls;

public abstract partial class WindowMessageManager
{
    /// <summary>
    /// Defines the <see cref="MaxItems"/> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxItemsProperty =
        AvaloniaProperty.Register<WindowMessageManager, int>(
            nameof(MaxItems),
            5);

    /// <summary>
    /// Defines the maximum number of messages visible at once.
    /// </summary>
    public int MaxItems
    {
        get => GetValue(MaxItemsProperty);
        set => SetValue(MaxItemsProperty, value);
    }
}
