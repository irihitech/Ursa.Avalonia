using Avalonia.Controls;
using Avalonia.Controls.Mixins;
using Avalonia.Input;

namespace Ursa.Controls;

public partial class SelectionListItem: ContentControl, ISelectable
{
    static SelectionListItem()
    {
        SelectableMixin.Attach<SelectionListItem>(IsSelectedProperty);
        PressedMixin.Attach<SelectionListItem>();
        FocusableProperty.OverrideDefaultValue<SelectionListItem>(true);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (ItemsControl.ItemsControlFromItemContainer(this) is SelectionList list)
        {
            int index = list.IndexFromContainer(this);
            list.SelectByIndex(index);
        }
    }
}
