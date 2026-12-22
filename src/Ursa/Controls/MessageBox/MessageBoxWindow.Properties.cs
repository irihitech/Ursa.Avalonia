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

    /// <summary>
    /// Observable source for the message title. When set, the control subscribes to this
    /// observable and forwards each value to the <see cref="Window.Title"/> property.
    /// The previous subscription is automatically disposed.
    /// </summary>
    public static readonly StyledProperty<IObservable<string>?> TitleSourceProperty =
        AvaloniaProperty.Register<MessageBoxWindow, IObservable<string>?>(nameof(TitleSource));

    /// <summary>
    /// Observable source for the message content. When set, the control subscribes to this
    /// observable and forwards each value to the <see cref="ContentControl.Content"/> property.
    /// The previous subscription is automatically disposed.
    /// </summary>
    public static readonly StyledProperty<IObservable<string>?> ContentSourceProperty =
        AvaloniaProperty.Register<MessageBoxWindow, IObservable<string>?>(nameof(ContentSource));

    public IObservable<string>? TitleSource
    {
        get => GetValue(TitleSourceProperty);
        set => SetValue(TitleSourceProperty, value);
    }

    public IObservable<string>? ContentSource
    {
        get => GetValue(ContentSourceProperty);
        set => SetValue(ContentSourceProperty, value);
    }
}
