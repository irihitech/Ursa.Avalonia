using Avalonia;
using Avalonia.Data;

namespace Ursa.Controls;

public partial class DateTimeOffsetPicker
{
    public static readonly StyledProperty<OffsetDefinitions?> OffsetDefinitionsProperty =
        AvaloniaProperty.Register<DateTimeOffsetPicker, OffsetDefinitions?>(nameof(OffsetDefinitions));

    public OffsetDefinitions? OffsetDefinitions
    {
        get => GetValue(OffsetDefinitionsProperty);
        set => SetValue(OffsetDefinitionsProperty, value);
    }

    public static readonly StyledProperty<OffsetDefinition?> SelectedOffsetProperty =
        AvaloniaProperty.Register<DateTimeOffsetPicker, OffsetDefinition?>(
            nameof(SelectedOffset),
            defaultBindingMode: BindingMode.TwoWay);

    public OffsetDefinition? SelectedOffset
    {
        get => GetValue(SelectedOffsetProperty);
        set => SetValue(SelectedOffsetProperty, value);
    }

    public static readonly StyledProperty<bool> ShowOffsetSelectionProperty =
        AvaloniaProperty.Register<DateTimeOffsetPicker, bool>(
            nameof(ShowOffsetSelection),
            defaultValue: true);

    public bool ShowOffsetSelection
    {
        get => GetValue(ShowOffsetSelectionProperty);
        set => SetValue(ShowOffsetSelectionProperty, value);
    }
}
