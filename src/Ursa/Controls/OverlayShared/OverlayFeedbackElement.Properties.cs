using Avalonia;

namespace Ursa.Controls.OverlayShared;

public abstract partial class OverlayFeedbackElement
{
    public static readonly StyledProperty<bool> IsClosedProperty =
        AvaloniaProperty.Register<OverlayFeedbackElement, bool>(
            nameof(IsClosed),
            true);

    public bool IsClosed
    {
        get => GetValue(IsClosedProperty);
        set => SetValue(IsClosedProperty, value);
    }
}
