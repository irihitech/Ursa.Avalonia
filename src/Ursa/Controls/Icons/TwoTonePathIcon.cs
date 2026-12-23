using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Irihi.Avalonia.Shared.Helpers;

namespace Ursa.Controls;

[PseudoClasses(PC_Active)]
public partial class TwoTonePathIcon: TemplatedControl
{
    public const string PC_Active = ":active";
    
    static TwoTonePathIcon()
    {
        AffectsRender<TwoTonePathIcon>(
            DataProperty, 
            StrokeBrushProperty, 
            ForegroundProperty,
            ActiveForegroundProperty,
            ActiveStrokeBrushProperty);
        IsActiveProperty.AffectsPseudoClass<TwoTonePathIcon>(PC_Active);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        PseudoClasses.Set(PC_Active, IsActive);
    }
}
