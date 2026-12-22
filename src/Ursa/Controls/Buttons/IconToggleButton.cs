using Avalonia.Controls.Primitives;

namespace Ursa.Controls;

public partial class IconToggleButton : ToggleButton
{
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        IconButton.UpdatePseudoClasses(this);
    }
}