using Avalonia.Controls;
using Irihi.Avalonia.Shared.Helpers;

namespace Ursa.Controls;

public partial class ButtonGroup: ItemsControl
{
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = null;
        return item is not Button;
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new Button();
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if(container is Button button)
        {
            button.TryBind(Button.CommandProperty, CommandBinding);
            button.TryBind(Button.CommandParameterProperty, CommandParameterBinding);
            button.TryBind(ContentControl.ContentProperty, ContentBinding);
            button.TryBind(ContentControl.ContentTemplateProperty, this[!ItemTemplateProperty]);
        }
    }
}