using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;

namespace Ursa.Controls;

[PseudoClasses(PC_IconEmpty, PC_HeaderEmpty, PC_ContentEmpty)]
[TemplatePart(PART_Icon, typeof(ContentPresenter))]
public partial class DualBadge : HeaderedContentControl
{
    public const string PC_IconEmpty = ":icon-empty";
    public const string PC_HeaderEmpty = ":header-empty";
    public const string PC_ContentEmpty = ":content-empty";
    public const string PART_HeaderPresenter = "PART_HeaderPresenter";
    public const string PART_ContentPresenter = "PART_ContentPresenter";
    public const string PART_Icon = "PART_Icon";

    static DualBadge()
    {
        IconProperty.Changed.AddClassHandler<DualBadge>((o, _) => o.OnIconChanged());
        HeaderProperty.Changed.AddClassHandler<DualBadge>((o, _) => o.OnHeaderChanged());
        ContentProperty.Changed.AddClassHandler<DualBadge>((o, _) => o.OnContentChanged());
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        OnIconChanged();
        OnHeaderChanged();
        OnContentChanged();
    }

    private void OnIconChanged()
    {
        PseudoClasses.Set(PC_IconEmpty, Icon is null);
    }

    private void OnHeaderChanged()
    {
        PseudoClasses.Set(PC_HeaderEmpty, Header is null);
    }

    private void OnContentChanged()
    {
        PseudoClasses.Set(PC_ContentEmpty, Content is null);
    }
}