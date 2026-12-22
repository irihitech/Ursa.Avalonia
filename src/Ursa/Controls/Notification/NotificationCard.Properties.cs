using Avalonia;
using Avalonia.Controls.Notifications;

namespace Ursa.Controls;

public partial class NotificationCard
{
    public NotificationPosition Position
    {
        get;
        set => SetAndRaise(PositionProperty, ref field, value);
    }

    public static readonly DirectProperty<NotificationCard, NotificationPosition> PositionProperty =
        AvaloniaProperty.RegisterDirect<NotificationCard, NotificationPosition>(nameof(Position),
            o => o.Position, (o, v) => o.Position = v);
}
