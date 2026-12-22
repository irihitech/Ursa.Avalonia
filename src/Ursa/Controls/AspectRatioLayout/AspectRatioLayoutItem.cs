using Avalonia.Controls;

namespace Ursa.Controls;

public partial class AspectRatioLayoutItem : ContentControl
{
    public bool IsUseAspectRatioRange =>
        !double.IsNaN(StartAspectRatioValue)
        && !double.IsNaN(EndAspectRatioValue)
        && !(StartAspectRatioValue > EndAspectRatioValue);
}
