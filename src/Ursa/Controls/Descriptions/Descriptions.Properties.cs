using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Metadata;
using Ursa.Common;

namespace Ursa.Controls;

public partial class Descriptions
{
    public static readonly StyledProperty<IDataTemplate?> LabelTemplateProperty =
        LabeledContentControl.LabelTemplateProperty.AddOwner<Descriptions>();

    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public IDataTemplate? LabelTemplate
    {
        get => GetValue(LabelTemplateProperty);
        set => SetValue(LabelTemplateProperty, value);
    }

    public static readonly StyledProperty<BindingBase?> LabelMemberBindingProperty =
        AvaloniaProperty.Register<Descriptions, BindingBase?>(nameof(LabelMemberBinding));

    [AssignBinding]
    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public BindingBase? LabelMemberBinding
    {
        get => GetValue(LabelMemberBindingProperty);
        set => SetValue(LabelMemberBindingProperty, value);
    }

    public static readonly StyledProperty<Position> LabelPositionProperty =
        DescriptionsItem.LabelPositionProperty.AddOwner<Descriptions>();

    /// <summary>
    /// The position of the header relative to the content. Only Top and Left are supported.
    /// </summary>
    public Position LabelPosition
    {
        get => GetValue(LabelPositionProperty);
        set => SetValue(LabelPositionProperty, value);
    }

    public static readonly StyledProperty<GridLength> LabelWidthProperty =
        AvaloniaProperty.Register<Descriptions, GridLength>(nameof(LabelWidth));

    public GridLength LabelWidth
    {
        get => GetValue(LabelWidthProperty);
        set => SetValue(LabelWidthProperty, value);
    }

    public static readonly StyledProperty<ItemAlignment> ItemAlignmentProperty =
        DescriptionsItem.ItemAlignmentProperty.AddOwner<Descriptions>();

    public ItemAlignment ItemAlignment
    {
        get => GetValue(ItemAlignmentProperty);
        set => SetValue(ItemAlignmentProperty, value);
    }

    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<Descriptions, Orientation>(
            nameof(Orientation),
            Orientation.Vertical);

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }
}
