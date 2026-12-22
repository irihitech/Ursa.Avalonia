using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.VisualTree;

namespace Ursa.Controls;

public partial class Timeline: ItemsControl
{
    private static readonly FuncTemplate<Panel?> DefaultPanel = new((Func<Panel>)(() => new TimelinePanel()));

    static Timeline()
    {
        ItemsPanelProperty.OverrideDefaultValue<Timeline>(DefaultPanel);
        ModeProperty.Changed.AddClassHandler<Timeline, TimelineDisplayMode>((t, e) => { t.OnDisplayModeChanged(e); });
    }

    private void OnDisplayModeChanged(AvaloniaPropertyChangedEventArgs<TimelineDisplayMode> e)
    {
        if (this.ItemsPanelRoot is TimelinePanel panel)
        {
            panel.Mode = e.NewValue.Value;
            SetItemMode();
        }
    }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        recycleKey = null;
        return item is not TimelineItem;
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        if (item is TimelineItem t) return t;
        return new TimelineItem();
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is TimelineItem t)
        {
            bool start = index == 0;
            bool end = index == ItemCount - 1;
            t.SetEnd(start, end);
            if (IconMemberBinding is not null)
            {
                t.Bind(TimelineItem.IconProperty, IconMemberBinding);
            }
            if (HeaderMemberBinding != null)
            {
                t.Bind(HeaderedContentControl.HeaderProperty, HeaderMemberBinding);
            }
            if (ContentMemberBinding != null)
            {
                t.Bind(ContentControl.ContentProperty, ContentMemberBinding);
            }
            if (TimeMemberBinding != null)
            {
                t.Bind(TimelineItem.TimeProperty, TimeMemberBinding);
            }

            t.SetIfUnset(TimelineItem.TimeFormatProperty, TimeFormat);
            t.SetIfUnset(TimelineItem.IconTemplateProperty, IconTemplate);
            t.SetIfUnset(HeaderedContentControl.HeaderTemplateProperty, ItemTemplate);
            t.SetIfUnset(ContentControl.ContentTemplateProperty, DescriptionTemplate);
        }

    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var panel = this.ItemsPanelRoot as TimelinePanel;
        if (panel is not null)
        {
            panel.Mode = this.Mode;
        }
        SetItemMode();
        return base.ArrangeOverride(finalSize);
    }

    private void SetItemMode()
    {
        if (ItemsPanelRoot is TimelinePanel panel)
        {
            var items = panel.Children.OfType<TimelineItem>();
            if (Mode == TimelineDisplayMode.Left)
            {
                foreach (var item in items)
                {
                    SetIfUnset(item, TimelineItem.PositionProperty, TimelineItemPosition.Left);
                }
            }
            else if (Mode == TimelineDisplayMode.Right)
            {
                foreach (var item in items)
                {
                    SetIfUnset(item, TimelineItem.PositionProperty, TimelineItemPosition.Right);
                }
            }
            else if (Mode == TimelineDisplayMode.Center)
            {
                foreach (var item in items)
                {
                    SetIfUnset(item, TimelineItem.PositionProperty, TimelineItemPosition.Separate);
                }
            }
            else if (Mode == TimelineDisplayMode.Alternate)
            {
                var left = false;
                foreach (var item in items)
                {
                    SetIfUnset(item, TimelineItem.PositionProperty,
                        left ? TimelineItemPosition.Left : TimelineItemPosition.Right);
                    left = !left;
                }
            }
        }
    }
    
    private void SetIfUnset<T>(AvaloniaObject target, StyledProperty<T> property, T value)
    {
        if (!target.IsSet(property))
            target.SetCurrentValue(property, value);
    }
    
    internal void InvalidateContainers()
    {
        var timelineItems = this.GetVisualDescendants().OfType<TimelineItem>().ToList();
        for (var i = 0; i < timelineItems.Count; i++)
        {
            bool isFirst = i == 0;
            bool isLast = i == timelineItems.Count - 1;
            timelineItems[i].SetEnd(isFirst, isLast);
        }
    }
}