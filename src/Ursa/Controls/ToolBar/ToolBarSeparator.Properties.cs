using Avalonia;
using Avalonia.Layout;

namespace Ursa.Controls;

public partial class ToolBarSeparator
{

    public static readonly StyledProperty<Orientation> OrientationProperty =
        ToolBar.OrientationProperty.AddOwner<ToolBarSeparator>();

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }
}
