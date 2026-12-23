using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;

namespace Ursa.Controls;

/// <summary>
/// A card container for <see cref="SettingsCard"/> rows: below a <see cref="HeaderedItemsControl.Header"/>
/// and an optional <see cref="Description"/>, rows are laid out inside one rounded card, and
/// separator lines are drawn between adjacent rows (except after the last one). The card corner
/// radius is controlled by the inherited <see cref="TemplatedControl.CornerRadius"/>; row
/// hover/press backgrounds inherit the radius on the first/last row sides (see the theme styles).
/// Items can be <see cref="SettingsCard"/> instances directly, or arbitrary models — without an
/// ItemTemplate, a model is automatically wrapped in a <see cref="SettingsCard"/> and shown as
/// its title.
/// </summary>
public partial class SettingsCardGroup : HeaderedItemsControl
{
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = null;
        return item is not Control;
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return ItemTemplate is null ? new SettingsCard() : new ContentPresenter();
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        // A directly supplied ContentPresenter is its own container and keeps its content —
        // assigning the item to it would make the presenter reference itself.
        if (container is ContentPresenter presenter && !ReferenceEquals(presenter, item))
        {
            presenter.Content = item;
            presenter.ContentTemplate = ItemTemplate;
        }
        else if (container is SettingsCard card && !card.IsSet(ContentControl.ContentTemplateProperty))
        {
            card.ContentTemplate = ItemTemplate;
        }
    }
}
