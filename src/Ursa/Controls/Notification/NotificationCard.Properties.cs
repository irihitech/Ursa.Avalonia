using Avalonia;
using Avalonia.Controls.Notifications;

namespace Ursa.Controls;

public partial class NotificationCard
{
    public static readonly DirectProperty<NotificationCard, NotificationPosition> PositionProperty =
        AvaloniaProperty.RegisterDirect<NotificationCard, NotificationPosition>(
            nameof(Position),
            o => o.Position,
            (o, v) => o.Position = v);

    public NotificationPosition Position
    {
        get;
        set => SetAndRaise(PositionProperty, ref field, value);
    }
}
