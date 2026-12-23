using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Irihi.Avalonia.Shared.Contracts;

namespace Ursa.Controls;

[PseudoClasses(PC_FixedWidth)]
public partial class Form: ItemsControl
{
    public const string PC_FixedWidth = ":fixed-width";

    static Form()
    {
        LabelWidthProperty.Changed.AddClassHandler<Form, GridLength>((x, args) => x.LabelWidthChanged(args));
    }

    private void LabelWidthChanged(AvaloniaPropertyChangedEventArgs<GridLength> args)
    {
        var newValue = args.NewValue.Value;
        bool isFixed = newValue.IsStar || newValue.IsAbsolute;
        PseudoClasses.Set(PC_FixedWidth, isFixed);
    }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = null;
        return item is not FormItem && item is not FormGroup;
    }
    
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        if (item is not Control control)
        {
            if (item is IFormGroup) return new FormGroup();
            return new FormItem();
        }
        return new FormItem()
        {
            Content = control,
            [!FormItem.LabelProperty] = control[!FormItem.LabelProperty],
            [!FormItem.IsRequiredProperty] = control[!FormItem.IsRequiredProperty],
            [!FormItem.NoLabelProperty] = control[!FormItem.NoLabelProperty],
        };
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if(container is FormItem formItem && !formItem.IsSet(ContentControl.ContentTemplateProperty))
        {
            formItem.ContentTemplate = ItemTemplate;
        }
        if (container is FormGroup group && !group.IsSet(ItemTemplateProperty))
        {
            group.ItemTemplate = ItemTemplate;
        }
    }
}