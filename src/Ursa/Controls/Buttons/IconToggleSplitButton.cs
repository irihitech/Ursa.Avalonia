using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Ursa.Controls;

public partial class IconToggleSplitButton : ToggleSplitButton
{
    protected override Type StyleKeyOverride => GetType();

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        IconButton.UpdatePseudoClasses(this);
    }
}