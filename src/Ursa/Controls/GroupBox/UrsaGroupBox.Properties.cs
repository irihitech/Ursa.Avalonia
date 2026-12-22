using Avalonia;
using Avalonia.Controls.Primitives;

namespace Ursa.Controls;

public partial class UrsaGroupBox
{
    public static readonly StyledProperty<double> HeaderSpacingProperty =
        GroupBoxBorder.HeaderSpacingProperty.AddOwner<UrsaGroupBox>();

    /// <summary>
    /// Extra space on each side of the header in the border gap. Defaults to 4 device-independent pixels.
    /// </summary>
    public double HeaderSpacing
    {
        get => GetValue(HeaderSpacingProperty);
        set => SetValue(HeaderSpacingProperty, value);
    }
}
