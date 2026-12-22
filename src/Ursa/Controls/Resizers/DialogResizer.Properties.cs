using Avalonia;

namespace Ursa.Controls;

public partial class DialogResizer
{
    public static readonly StyledProperty<ResizeDirection> ResizeDirectionProperty =
        AvaloniaProperty.Register<DialogResizer, ResizeDirection>(
            nameof(ResizeDirection),
            ResizeDirection.All);

    /// <summary>
    /// Defines what direction the dialog is allowed to be resized.
    /// </summary>
    public ResizeDirection ResizeDirection
    {
        get => GetValue(ResizeDirectionProperty);
        set => SetValue(ResizeDirectionProperty, value);
    }
}
