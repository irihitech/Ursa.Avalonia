using Avalonia;
using Avalonia.Controls.Primitives;

namespace Ursa.Controls;

public partial class AnchorItem
{
    public static readonly StyledProperty<string?> AnchorIdProperty =
        AvaloniaProperty.Register<AnchorItem, string?>(nameof(AnchorId));

    public string? AnchorId
    {
        get => GetValue(AnchorIdProperty);
        set => SetValue(AnchorIdProperty, value);
    }

    public static readonly StyledProperty<bool> IsSelectedProperty =
        SelectingItemsControl.IsSelectedProperty.AddOwner<AnchorItem>();

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    internal static readonly DirectProperty<AnchorItem, int> LevelProperty =
        AvaloniaProperty.RegisterDirect<AnchorItem, int>(
            nameof(Level),
            o => o.Level,
            (o, v) => o.Level = v);

    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "AvaloniaProperty",
        "AVP1032",
        Justification = "The AvaloniaProperty is internal plumbing; the public CLR property is the supported surface.")]
    public int Level
    {
        get;
        set => SetAndRaise(LevelProperty, ref field, value);
    }
}
