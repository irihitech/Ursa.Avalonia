using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class WindowThumb
{
    public static readonly StyledProperty<IBrush?> BackgroundProperty =
        TemplatedControl.BackgroundProperty.AddOwner<WindowThumb>();

    public IBrush? Background
    {
        get => GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }
}
