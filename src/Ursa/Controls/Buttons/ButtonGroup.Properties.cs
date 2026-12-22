using Avalonia;
using Avalonia.Data;
using Avalonia.Metadata;

namespace Ursa.Controls;

public partial class ButtonGroup
{
    public static readonly StyledProperty<BindingBase?> CommandBindingProperty = AvaloniaProperty.Register<ButtonGroup, BindingBase?>(
        nameof(CommandBinding));

    [AssignBinding]
    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public BindingBase? CommandBinding
    {
        get => GetValue(CommandBindingProperty);
        set => SetValue(CommandBindingProperty, value);
    }

    public static readonly StyledProperty<BindingBase?> CommandParameterBindingProperty = AvaloniaProperty.Register<ButtonGroup, BindingBase?>(
        nameof(CommandParameterBinding));

    [AssignBinding]
    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public BindingBase? CommandParameterBinding
    {
        get => GetValue(CommandParameterBindingProperty);
        set => SetValue(CommandParameterBindingProperty, value);
    }

    public static readonly StyledProperty<BindingBase?> ContentBindingProperty = AvaloniaProperty.Register<ButtonGroup, BindingBase?>(
        nameof(ContentBinding));

    [AssignBinding]
    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public BindingBase? ContentBinding
    {
        get => GetValue(ContentBindingProperty);
        set => SetValue(ContentBindingProperty, value);
    }
}
