using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Ursa.Controls;

public partial class IconDropDownButton : DropDownButton
{
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        IconButton.UpdatePseudoClasses(this);
    }
}