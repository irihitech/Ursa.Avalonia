using Avalonia;
using Avalonia.Controls;

namespace Ursa.Controls;

public partial class MessageBoxWindow
{
    public static readonly StyledProperty<MessageBoxIcon> MessageIconProperty =
        AvaloniaProperty.Register<MessageBoxWindow, MessageBoxIcon>(nameof(MessageIcon));

    public MessageBoxIcon MessageIcon
    {
        get => GetValue(MessageIconProperty);
        set => SetValue(MessageIconProperty, value);
    }

    public static readonly StyledProperty<IObservable<string>?> TitleSourceProperty =
        AvaloniaProperty.Register<MessageBoxWindow, IObservable<string>?>(nameof(TitleSource));

    /// <summary>
    /// Updates the message title on each emission. Replacing the source disposes the previous subscription.
    /// </summary>
    public IObservable<string>? TitleSource
    {
        get => GetValue(TitleSourceProperty);
        set => SetValue(TitleSourceProperty, value);
    }

    public static readonly StyledProperty<IObservable<string>?> ContentSourceProperty =
        AvaloniaProperty.Register<MessageBoxWindow, IObservable<string>?>(nameof(ContentSource));

    /// <summary>
    /// Updates the message content on each emission. Replacing the source disposes the previous
    /// subscription.
    /// </summary>
    public IObservable<string>? ContentSource
    {
        get => GetValue(ContentSourceProperty);
        set => SetValue(ContentSourceProperty, value);
    }
}
