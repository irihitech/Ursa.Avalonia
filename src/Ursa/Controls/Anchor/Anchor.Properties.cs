using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Metadata;

namespace Ursa.Controls;

public partial class Anchor
{
    public static readonly StyledProperty<ScrollViewer?> TargetContainerProperty =
        AvaloniaProperty.Register<Anchor, ScrollViewer?>(
            nameof(TargetContainer));

    public static readonly StyledProperty<bool> IsAnimatedProperty =
        AvaloniaProperty.Register<Anchor, bool>(
            nameof(IsAnimated), true);

    public static readonly AttachedProperty<string?> IdProperty =
        AvaloniaProperty.RegisterAttached<Anchor, Visual, string?>("Id");

    public ScrollViewer? TargetContainer
    {
        get => GetValue(TargetContainerProperty);
        set => SetValue(TargetContainerProperty, value);
    }

    public bool IsAnimated
    {
        get => GetValue(IsAnimatedProperty);
        set => SetValue(IsAnimatedProperty, value);
    }

    public static void SetId(Visual obj, string? value)
    {
        obj.SetValue(IdProperty, value);
    }

    public static string? GetId(Visual obj)
    {
        return obj.GetValue(IdProperty);
    }

    public static readonly StyledProperty<double> TopOffsetProperty = AvaloniaProperty.Register<Anchor, double>(
        nameof(TopOffset));

    public double TopOffset
    {
        get => GetValue(TopOffsetProperty);
        set => SetValue(TopOffsetProperty, value);
    }

    public static readonly StyledProperty<BindingBase?> AnchorIdMemberBindingProperty =
        AvaloniaProperty.Register<Anchor, BindingBase?>(
            nameof(AnchorIdMemberBinding));

    [AssignBinding]
    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public BindingBase? AnchorIdMemberBinding
    {
        get => GetValue(AnchorIdMemberBindingProperty);
        set => SetValue(AnchorIdMemberBindingProperty, value);
    }
}
