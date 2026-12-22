using Avalonia;
using Avalonia.Controls;

namespace Ursa.Controls;

public partial class VirtualizingUniformGrid
{
    public static readonly StyledProperty<int> ColumnsProperty =
        AvaloniaProperty.Register<VirtualizingUniformGrid, int>(
            nameof(Columns),
            defaultValue: 4,
            validate: static v => v > 0);

    public int Columns
    {
        get => GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    public static readonly StyledProperty<double> ItemWidthProperty =
        AvaloniaProperty.Register<VirtualizingUniformGrid, double>(
            nameof(ItemWidth),
            defaultValue: double.NaN);

    public double ItemWidth
    {
        get => GetValue(ItemWidthProperty);
        set => SetValue(ItemWidthProperty, value);
    }

    public static readonly StyledProperty<double> ItemHeightProperty =
        AvaloniaProperty.Register<VirtualizingUniformGrid, double>(
            nameof(ItemHeight),
            defaultValue: double.NaN);

    public double ItemHeight
    {
        get => GetValue(ItemHeightProperty);
        set => SetValue(ItemHeightProperty, value);
    }

    public static readonly StyledProperty<double> CacheLengthProperty =
        AvaloniaProperty.Register<VirtualizingUniformGrid, double>(
            nameof(CacheLength),
            0.5,
            validate: static v => v is >= 0 and <= 2);

    /// <summary>
    /// Extra space cached on each side, in viewport lengths. Accepts 0 to 2 and defaults to 0.5.
    /// </summary>
    public double CacheLength
    {
        get => GetValue(CacheLengthProperty);
        set => SetValue(CacheLengthProperty, value);
    }

    public static readonly StyledProperty<bool> UniformItemHeightProperty =
        AvaloniaProperty.Register<VirtualizingUniformGrid, bool>(
            nameof(UniformItemHeight),
            defaultValue: true);

    /// <summary>By default all rows share one height. When disabled, each row uses its tallest item.</summary>
    public bool UniformItemHeight
    {
        get => GetValue(UniformItemHeightProperty);
        set => SetValue(UniformItemHeightProperty, value);
    }

    // Recycle-key attached property (marks container reuse key)
    private static readonly AttachedProperty<object?> RecycleKeyProperty =
        AvaloniaProperty.RegisterAttached<VirtualizingUniformGrid, Control, object?>("RecycleKey");
}
