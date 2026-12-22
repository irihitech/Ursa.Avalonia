using Avalonia;
using Avalonia.Data;

namespace Ursa.Controls;

public partial class DateOffsetRangePicker
{
    public static readonly StyledProperty<OffsetDefinitions?> OffsetDefinitionsProperty =
        AvaloniaProperty.Register<DateOffsetRangePicker, OffsetDefinitions?>(nameof(OffsetDefinitions));

    public static readonly StyledProperty<OffsetDefinition?> SelectedOffsetProperty =
        AvaloniaProperty.Register<DateOffsetRangePicker, OffsetDefinition?>(
            nameof(SelectedOffset), defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> ShowOffsetSelectionProperty =
        AvaloniaProperty.Register<DateOffsetRangePicker, bool>(nameof(ShowOffsetSelection), defaultValue: true);

    public OffsetDefinitions? OffsetDefinitions
    {
        get => GetValue(OffsetDefinitionsProperty);
        set => SetValue(OffsetDefinitionsProperty, value);
    }

    public OffsetDefinition? SelectedOffset
    {
        get => GetValue(SelectedOffsetProperty);
        set => SetValue(SelectedOffsetProperty, value);
    }

    public bool ShowOffsetSelection
    {
        get => GetValue(ShowOffsetSelectionProperty);
        set => SetValue(ShowOffsetSelectionProperty, value);
    }
}
