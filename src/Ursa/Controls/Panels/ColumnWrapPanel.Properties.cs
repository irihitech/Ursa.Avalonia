using Avalonia;

namespace Ursa.Controls;

public partial class ColumnWrapPanel
{
    public static readonly StyledProperty<int> ColumnProperty =
        AvaloniaProperty.Register<ColumnWrapPanel, int>(
            nameof(Column),
            int.MaxValue,
            validate: a => a > 0);

    public int Column
    {
        get => GetValue(ColumnProperty);
        set => SetValue(ColumnProperty, value);
    }
}
