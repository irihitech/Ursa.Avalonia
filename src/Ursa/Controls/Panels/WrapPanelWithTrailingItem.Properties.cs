using Avalonia;
using Avalonia.Layout;

namespace Ursa.Controls;

public partial class WrapPanelWithTrailingItem
{
    public static readonly StyledProperty<Layoutable?> TrailingItemProperty =
        AvaloniaProperty.Register<WrapPanelWithTrailingItem, Layoutable?>(
            nameof(TrailingItem));

    public static readonly StyledProperty<double> TrailingWrapWidthProperty =
        AvaloniaProperty.Register<WrapPanelWithTrailingItem, double>(
            nameof(TrailingWrapWidth));

    public Layoutable? TrailingItem
    {
        get => GetValue(TrailingItemProperty);
        set => SetValue(TrailingItemProperty, value);
    }

    public double TrailingWrapWidth
    {
        get => GetValue(TrailingWrapWidthProperty);
        set => SetValue(TrailingWrapWidthProperty, value);
    }
}
