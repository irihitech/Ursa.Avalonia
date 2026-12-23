using Avalonia.Controls;
using Avalonia.Layout;

namespace Ursa.Controls;

public partial class Divider : ContentControl
{
    static Divider()
    {
        HorizontalContentAlignmentProperty.OverrideDefaultValue<Divider>(HorizontalAlignment.Center);
    }

    public Divider()
    {
        HorizontalContentAlignment = HorizontalAlignment.Center;
    }
}