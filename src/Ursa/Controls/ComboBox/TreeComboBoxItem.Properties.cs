using Avalonia;
using Avalonia.Controls;

namespace Ursa.Controls;

public partial class TreeComboBoxItem
{
    public static readonly StyledProperty<bool> IsSelectedProperty =
        TreeViewItem.IsSelectedProperty.AddOwner<TreeComboBoxItem>();

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    public static readonly StyledProperty<bool> IsExpandedProperty =
        TreeViewItem.IsExpandedProperty.AddOwner<TreeComboBoxItem>();

    public bool IsExpanded
    {
        get => GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    public static readonly StyledProperty<bool> IsSelectableProperty =
        AvaloniaProperty.Register<TreeComboBoxItem, bool>(
            nameof(IsSelectable),
            true);

    public bool IsSelectable
    {
        get => GetValue(IsSelectableProperty);
        set => SetValue(IsSelectableProperty, value);
    }

    public static readonly DirectProperty<TreeComboBoxItem, int> LevelProperty =
        AvaloniaProperty.RegisterDirect<TreeComboBoxItem, int>(
            nameof(Level),
            o => o.Level,
            (o, v) => o.Level = v);

    public int Level
    {
        get;
        protected set => SetAndRaise(LevelProperty, ref field, value);
    }
}
