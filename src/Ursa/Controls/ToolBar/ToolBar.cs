using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Layout;

namespace Ursa.Controls;

[PseudoClasses(PC_Overflow)]
[TemplatePart(PART_OverflowPanel, typeof(Panel))]
public partial class ToolBar: HeaderedItemsControl
{
    public const string PART_OverflowPanel = "PART_OverflowPanel";
    public const string PC_Overflow = ":overflow";
    
    internal Panel? OverflowPanel { get; private set; }
    
    private static readonly ITemplate<Panel?> DefaultTemplate =
        new FuncTemplate<Panel?>(() => new ToolBarPanel() { Orientation = Orientation.Horizontal });

    private bool _hasOverflowItems;
    internal bool HasOverflowItems
    {
        get => _hasOverflowItems;
        set
        {
            _hasOverflowItems = value;
            PseudoClasses.Set(PC_Overflow, value);
        }
    }

    static ToolBar()
    {
        IsTabStopProperty.OverrideDefaultValue<ToolBar>(false);
        ItemsPanelProperty.OverrideDefaultValue<ToolBar>(DefaultTemplate);
        OrientationProperty.OverrideDefaultValue<ToolBar>(Orientation.Horizontal);
        // TODO: use helper method after merged and upgrade helper dependency. 
        IsOverflowItemProperty.Changed.AddClassHandler<Control, bool>((o, e) =>
        {
            PseudoClassesExtensions.Set(o.Classes, PC_Overflow, e.NewValue.Value);
        });
    }
    
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<Control>(item, out recycleKey);
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        if(item is Control c)
        {
            return c;
        }
        if(ItemTemplate is not null && ItemTemplate.Match(item))
        {
            return ItemTemplate.Build(item)?? new ContentPresenter();
        }
        return new ContentPresenter();
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        OverflowPanel = e.NameScope.Find<Panel>(PART_OverflowPanel);
    }
}