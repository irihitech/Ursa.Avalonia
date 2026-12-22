using Avalonia;
using Avalonia.Controls;

namespace Ursa.Controls;

public partial class VirtualizingUniformGrid
{
    // ─────────────────────────────────────────────────────────────
    //  Styled properties
    // ─────────────────────────────────────────────────────────────

    /// <summary>Defines the <see cref="Columns"/> property.</summary>
    public static readonly StyledProperty<int> ColumnsProperty =
        AvaloniaProperty.Register<VirtualizingUniformGrid, int>(
            nameof(Columns), defaultValue: 4,
            validate: static v => v > 0);

    /// <summary>Defines the <see cref="ItemWidth"/> property.</summary>
    public static readonly StyledProperty<double> ItemWidthProperty =
        AvaloniaProperty.Register<VirtualizingUniformGrid, double>(
            nameof(ItemWidth), defaultValue: double.NaN);

    /// <summary>Defines the <see cref="ItemHeight"/> property.</summary>
    public static readonly StyledProperty<double> ItemHeightProperty =
        AvaloniaProperty.Register<VirtualizingUniformGrid, double>(
            nameof(ItemHeight), defaultValue: double.NaN);

    /// <summary>Defines the <see cref="CacheLength"/> property.</summary>
    /// <remarks>
    /// Buffer factor applied to the viewport size on each side.  A value of 0.5
    /// means the panel keeps half a viewport's worth of extra rows above and
    /// below the visible area.  Range: 0 to 2.
    /// </remarks>
    public static readonly StyledProperty<double> CacheLengthProperty =
        AvaloniaProperty.Register<VirtualizingUniformGrid, double>(
            nameof(CacheLength), 0.5,
            validate: static v => v is >= 0 and <= 2);

    /// <summary>Defines the <see cref="UniformItemHeight"/> property.</summary>
    /// <remarks>
    /// When <see langword="true"/> (default), all items share the same cell height
    /// and the grid extent is <c>Rows * CellHeight</c>.  When <see langword="false"/>,
    /// each row takes the height of its tallest item — useful for text blocks or
    /// cards whose content varies in length.
    /// </remarks>
    public static readonly StyledProperty<bool> UniformItemHeightProperty =
        AvaloniaProperty.Register<VirtualizingUniformGrid, bool>(
            nameof(UniformItemHeight), defaultValue: true);

    // ─────────────────────────────────────────────────────────────
    //  Recycle-key attached property (marks container reuse key)
    // ─────────────────────────────────────────────────────────────

    private static readonly AttachedProperty<object?> RecycleKeyProperty =
        AvaloniaProperty.RegisterAttached<VirtualizingUniformGrid, Control, object?>("RecycleKey");

    // ─────────────────────────────────────────────────────────────
    //  CLR properties
    // ─────────────────────────────────────────────────────────────

    public int Columns
    {
        get => GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    public double ItemWidth
    {
        get => GetValue(ItemWidthProperty);
        set => SetValue(ItemWidthProperty, value);
    }

    public double ItemHeight
    {
        get => GetValue(ItemHeightProperty);
        set => SetValue(ItemHeightProperty, value);
    }

    public double CacheLength
    {
        get => GetValue(CacheLengthProperty);
        set => SetValue(CacheLengthProperty, value);
    }

    /// <summary>
    /// Gets or sets whether all rows share the same height (default <see langword="true"/>).
    /// When <see langword="false"/>, each row height is determined by its tallest item.
    /// </summary>
    public bool UniformItemHeight
    {
        get => GetValue(UniformItemHeightProperty);
        set => SetValue(UniformItemHeightProperty, value);
    }
}
