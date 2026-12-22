using Avalonia;
using Avalonia.Controls;

namespace Ursa.Controls;

public partial class MessageBoxControl
{
    public static readonly StyledProperty<MessageBoxIcon> MessageIconProperty =
        AvaloniaProperty.Register<MessageBoxControl, MessageBoxIcon>(nameof(MessageIcon));

    public MessageBoxIcon MessageIcon
    {
        get => GetValue(MessageIconProperty);
        set => SetValue(MessageIconProperty, value);
    }

    public static readonly StyledProperty<MessageBoxButton> ButtonsProperty =
        AvaloniaProperty.Register<MessageBoxControl, MessageBoxButton>(nameof(Buttons));

    public MessageBoxButton Buttons
    {
        get => GetValue(ButtonsProperty);
        set => SetValue(ButtonsProperty, value);
    }

    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<MessageBoxControl, string?>(nameof(Title));

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// Observable source for the message title. When set, the control subscribes to this
    /// observable and forwards each value to the <see cref="Title"/> property.
    /// The previous subscription is automatically disposed.
    /// </summary>
    public static readonly StyledProperty<IObservable<string>?> TitleSourceProperty =
        AvaloniaProperty.Register<MessageBoxControl, IObservable<string>?>(nameof(TitleSource));

    public IObservable<string>? TitleSource
    {
        get => GetValue(TitleSourceProperty);
        set => SetValue(TitleSourceProperty, value);
    }

    /// <summary>
    /// Observable source for the message content. When set, the control subscribes to this
    /// observable and forwards each value to the <see cref="ContentControl.Content"/> property.
    /// The previous subscription is automatically disposed.
    /// </summary>
    public static readonly StyledProperty<IObservable<string>?> ContentSourceProperty =
        AvaloniaProperty.Register<MessageBoxControl, IObservable<string>?>(nameof(ContentSource));

    public IObservable<string>? ContentSource
    {
        get => GetValue(ContentSourceProperty);
        set => SetValue(ContentSourceProperty, value);
    }
}
