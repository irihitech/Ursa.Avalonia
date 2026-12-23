using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Mixins;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using Irihi.Avalonia.Shared.Common;
using Irihi.Avalonia.Shared.Contracts;
using Irihi.Avalonia.Shared.Helpers;
using Size = Avalonia.Size;

namespace Ursa.Controls;

[TemplatePart(PartNames.PART_Popup, typeof(Popup))]
[PseudoClasses(PC_DropdownOpen)]
public partial class TreeComboBox: ItemsControl, IClearControl, IInnerContentControl, IPopupInnerContent
{
    public const string PC_DropdownOpen = ":dropdownopen";
    
    private Popup? _popup;
    
    private static readonly FuncTemplate<Panel?> DefaultPanel =
        new FuncTemplate<Panel?>(() => new VirtualizingStackPanel());
    
    static TreeComboBox()
    {
        ItemsPanelProperty.OverrideDefaultValue<TreeComboBox>(DefaultPanel);
        FocusableProperty.OverrideDefaultValue<TreeComboBox>(true);
        SelectedItemProperty.Changed.AddClassHandler<TreeComboBox, object?>((box, args) => box.OnSelectedItemChanged(args));
        IsDropDownOpenProperty.AffectsPseudoClass<TreeComboBox>(PC_DropdownOpen);
        PressedMixin.Attach<TreeComboBox>();
    }

    private void OnSelectedItemChanged(AvaloniaPropertyChangedEventArgs<object?> args)
    {
        MarkContainerSelection(args.OldValue.Value, false);
        MarkContainerSelection(args.NewValue.Value, true);
        UpdateSelectionBoxItem(args.NewValue.Value);
    }
    
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _popup = e.NameScope.Find<Popup>(PartNames.PART_Popup);
    }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<TreeComboBoxItem>(item, out recycleKey);
    }

    internal bool NeedsContainerInternal(object? item, int index, out object? recycleKey)
    {
        return NeedsContainerOverride(item, index, out recycleKey);
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new TreeComboBoxItem();
    }

    internal Control CreateContainerForItemInternal(object? item, int index, object? recycleKey)
    {
        return CreateContainerForItemOverride(item, index, recycleKey);
    }

    internal void ContainerForItemPreparedInternal(Control container, object? item, int index)
    {
        ContainerForItemPreparedOverride(container, item, index);
    }
    
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled)
            return;
        
        // F4 or Alt+Down/Up toggles dropdown
        if ((e.Key == Key.F4 && !e.KeyModifiers.HasFlag(KeyModifiers.Alt)) || 
            ((e.Key == Key.Down || e.Key == Key.Up) && e.KeyModifiers.HasFlag(KeyModifiers.Alt)))
        {
            SetCurrentValue(IsDropDownOpenProperty, !IsDropDownOpen);
            e.Handled = true;
        }
        // Escape closes dropdown
        else if (IsDropDownOpen && e.Key == Key.Escape)
        {
            SetCurrentValue(IsDropDownOpenProperty, false);
            e.Handled = true;
        }
        // Enter or Space opens dropdown when closed
        else if (!IsDropDownOpen && (e.Key == Key.Return || e.Key == Key.Space))
        {
            SetCurrentValue(IsDropDownOpenProperty, true);
            e.Handled = true;
        }
        // Tab closes dropdown
        else if (IsDropDownOpen && e.Key == Key.Tab)
        {
            SetCurrentValue(IsDropDownOpenProperty, false);
            e.Handled = true;
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (e is { InitialPressMouseButton: MouseButton.Left, Source: Visual source })
        {
            if (_popup is not null && _popup.IsOpen && _popup.IsInsidePopup(source))
            {
                var container = GetContainerFromEventSource(source);
                if (container is null || !container.IsSelectable) return;
                var item = TreeItemFromContainer(container);
                if (item is null) return;
                if (SelectedItem is not null)
                {
                    var selectedContainer = TreeContainerFromItem(SelectedItem);
                    if(selectedContainer is TreeComboBoxItem selectedTreeComboBoxItem)
                    {
                        selectedTreeComboBoxItem.IsSelected = false;
                    }
                }
                this.SelectedItem = item;
                container.IsSelected = true;
                SetCurrentValue(IsDropDownOpenProperty, false);
            }
            else
            {
                SetCurrentValue(IsDropDownOpenProperty, !IsDropDownOpen);
            }
            
        }
    }

    private void UpdateSelectionBoxItem(object? item)
    {
        if(item is null) SelectionBoxItem = null;
        if (item is ContentControl contentControl)
        {
            item = contentControl.Content;
        }
        else if(item is HeaderedItemsControl headeredItemsControl)
        {
            item = headeredItemsControl.Header;
        }

        if (item is Control control)
        {
            if (VisualRoot == null) return;
            control.Measure(Size.Infinity);
            SelectionBoxItem = new Rectangle
            {
                Width = control.DesiredSize.Width,
                Height = control.DesiredSize.Height,
                Fill = new VisualBrush
                {
                    Visual = control,
                    Stretch = Stretch.None,
                    AlignmentX = AlignmentX.Left,
                }
            };
            // TODO: Implement flow direction udpate
        }
        else
        {
            if (ItemTemplate is null && DisplayMemberBinding is { } binding)
            {
                var template = new FuncDataTemplate<object?>((a,_) => new TextBlock
                {
                    [DataContextProperty] = a,
                    [!TextBlock.TextProperty] = binding,
                });
                var textBlock = template.Build(item);
                SelectionBoxItem = textBlock;
            }
            else
            {
                SelectionBoxItem = item;
            }
        }
    }

    private TreeComboBoxItem? GetContainerFromEventSource(object eventSource)
    {
        if (eventSource is Visual visual)
        {
            var item = visual.GetSelfAndVisualAncestors().OfType<TreeComboBoxItem>().FirstOrDefault();
            return item?.Owner == this ? item : null!;
        }

        return null;
    }

    private object? TreeItemFromContainer(Control container)
    {
        return TreeItemFromContainer(this, container);
    }
    
    private Control? TreeContainerFromItem(object item)
    {
        return TreeContainerFromItem(this, item);
    }
    
    private static Control? TreeContainerFromItem(ItemsControl itemsControl, object item)
    {
        if (itemsControl.ContainerFromItem(item) is { } container)
        {
            return container;
        }
        foreach (var child in itemsControl.GetRealizedContainers())
        {
            if(child is ItemsControl childItemsControl && TreeContainerFromItem(childItemsControl, item) is { } childContainer)
            {
                return childContainer;
            }
        }
        return null;
    }
    
    private static object? TreeItemFromContainer(ItemsControl itemsControl, Control container)
    {
        if (itemsControl.ItemFromContainer(container) is { } item)
        {
            return item;
        }
        foreach (var child in itemsControl.GetRealizedContainers())
        {
            if(child is ItemsControl childItemsControl && TreeItemFromContainer(childItemsControl, container) is { } childItem)
            {
                return childItem;
            }
        }
        return null;
    }

    private void MarkContainerSelection(object? item, bool selected)
    {
        if (item is null) return;
        var container = TreeContainerFromItem(item);
        if (container is TreeComboBoxItem treeComboBoxItem)
        {
            treeComboBoxItem.IsSelected = selected;
        }
    }

    public void Clear()
    {
        SelectedItem = null;
    }
} 
