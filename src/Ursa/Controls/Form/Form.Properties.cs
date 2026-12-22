using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Ursa.Common;

namespace Ursa.Controls;

public partial class Form
{
    public static readonly StyledProperty<GridLength> LabelWidthProperty =
        AvaloniaProperty.Register<Form, GridLength>(nameof(LabelWidth));

    /// <summary>
    /// A fixed width applies to every label. Star sizing aligns labels to the widest one. Auto sizes each
    /// label independently.
    /// </summary>
    public GridLength LabelWidth
    {
        get => GetValue(LabelWidthProperty);
        set => SetValue(LabelWidthProperty, value);
    }

    public static readonly StyledProperty<Position> LabelPositionProperty =
        AvaloniaProperty.Register<Form, Position>(
            nameof(LabelPosition),
            defaultValue: Position.Top);

    public Position LabelPosition
    {
        get => GetValue(LabelPositionProperty);
        set => SetValue(LabelPositionProperty, value);
    }

    public static readonly StyledProperty<HorizontalAlignment> LabelAlignmentProperty =
        AvaloniaProperty.Register<Form, HorizontalAlignment>(
            nameof(LabelAlignment),
            defaultValue: HorizontalAlignment.Left);

    public HorizontalAlignment LabelAlignment
    {
        get => GetValue(LabelAlignmentProperty);
        set => SetValue(LabelAlignmentProperty, value);
    }
}
