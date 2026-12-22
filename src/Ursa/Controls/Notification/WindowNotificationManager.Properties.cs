using Avalonia;
using Avalonia.Controls.Notifications;

namespace Ursa.Controls;

public partial class WindowNotificationManager
{
    public static readonly StyledProperty<NotificationPosition> PositionProperty =
        AvaloniaProperty.Register<WindowNotificationManager, NotificationPosition>(
            nameof(Position),
            NotificationPosition.TopRight);

    public NotificationPosition Position
    {
        get => GetValue(PositionProperty);
        set => SetValue(PositionProperty, value);
    }
}
