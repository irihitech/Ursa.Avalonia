using System.Diagnostics.CodeAnalysis;
using Avalonia;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class Avatar
{
    public static readonly StyledProperty<IImage?> SourceProperty =
        AvaloniaProperty.Register<Avatar, IImage?>(nameof(Source));

    [ExcludeFromCodeCoverage]
    public IImage? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly StyledProperty<object?> HoverMaskProperty =
        AvaloniaProperty.Register<Avatar, object?>(nameof(HoverMask));

    [ExcludeFromCodeCoverage]
    public object? HoverMask
    {
        get => GetValue(HoverMaskProperty);
        set => SetValue(HoverMaskProperty, value);
    }
}
