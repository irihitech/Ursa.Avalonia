using System.Diagnostics.CodeAnalysis;
using Avalonia;
using Avalonia.Controls.Notifications;

namespace Ursa.Controls;

public partial class Banner
{
    public static readonly StyledProperty<bool> CanCloseProperty =
        AvaloniaProperty.Register<Banner, bool>(nameof(CanClose));

    [ExcludeFromCodeCoverage]
    public bool CanClose
    {
        get => GetValue(CanCloseProperty);
        set => SetValue(CanCloseProperty, value);
    }

    public static readonly StyledProperty<bool> ShowIconProperty =
        AvaloniaProperty.Register<Banner, bool>(
            nameof(ShowIcon),
            true);

    [ExcludeFromCodeCoverage]
    public bool ShowIcon
    {
        get => GetValue(ShowIconProperty);
        set => SetValue(ShowIconProperty, value);
    }

    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<Banner, object?>(nameof(Icon));

    [ExcludeFromCodeCoverage]
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public static readonly StyledProperty<NotificationType> TypeProperty =
        AvaloniaProperty.Register<Banner, NotificationType>(nameof(Type));

    [ExcludeFromCodeCoverage]
    public NotificationType Type
    {
        get => GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }
}
