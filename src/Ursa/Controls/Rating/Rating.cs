using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace Ursa.Controls;

[PseudoClasses(PC_Selected)]
[TemplatePart(PART_ItemsControl, typeof(ItemsControl))]
public partial class Rating : TemplatedControl
{
    public const string PART_ItemsControl = "PART_ItemsControl";
    protected const string PC_Selected = ":selected";

    public Rating()
    {
        Items = [];
    }

    static Rating()
    {
        ValueProperty.Changed.AddClassHandler<Rating>((s, e) => s.OnValueChanged(e));
        CountProperty.Changed.AddClassHandler<Rating>((s, e) => s.OnCountChanged(e));
        AllowHalfProperty.Changed.AddClassHandler<Rating>((s, e) => s.OnAllowHalfChanged(e));
    }

    private void OnValueChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (!IsLoaded) return;
        if (e.NewValue is double newValue)
        {
            UpdateItemsByValue(newValue);
        }
    }

    private void OnCountChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (!IsLoaded) return;
        var currentCount = Items.Count;
        var newCount = e.GetNewValue<int>();

        if (currentCount < newCount)
        {
            var itemsToAdd = newCount - currentCount;
            for (var i = 0; i < itemsToAdd; i++)
            {
                Items.Add(new RatingCharacter
                {
                    Character = Character,
                    AllowHalf = AllowHalf,
                    Size = Size,
                });
            }
        }
        else if (currentCount > newCount)
        {
            var itemsToRemove = currentCount - newCount;
            for (var i = 0; i < itemsToRemove && currentCount > i; i++)
            {
                Items.RemoveAt(currentCount - i - 1);
            }
        }

        UpdateItemsByValue(Value);
    }

    private void OnAllowHalfChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (!IsLoaded) return;
        if (e.NewValue is not bool newValue) return;
        foreach (var item in Items)
        {
            item.AllowHalf = newValue;
        }

        UpdateItemsByValue(Value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        for (var i = 0; i < Count; i++)
        {
            Items.Add(new RatingCharacter
                {
                    Character = Character,
                    AllowHalf = AllowHalf,
                    Size = Size,
                }
            );
        }

        SetCurrentValue(ValueProperty, DefaultValue);
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        UpdateItemsByValue(DefaultValue);
    }

    internal void PointerEnteredHandler(RatingCharacter o)
    {
        var item = Items.FirstOrDefault(item => item.IsLast);
        if (item is not null)
        {
            item.IsHalf = false;
        }

        var index = Items.IndexOf(o);
        UpdateItemsByIndex(index);
    }

    internal void PointerReleasedHandler(RatingCharacter o)
    {
        var index = Items.IndexOf(o);
        double newValue = index + 1;
        if (AllowHalf && o.IsHalf)
        {
            newValue = index + 0.5;
        }

        if (AllowClear && Math.Abs(Value - newValue) < double.Epsilon)
        {
            SetCurrentValue(ValueProperty, 0);
        }
        else
        {
            SetCurrentValue(ValueProperty, newValue);
        }
    }

    internal void UpdateItemsByValue(double newValue)
    {
        RestorePreviousLastItem();
        var index = (int)Math.Ceiling(newValue - 1);
        UpdateItemsByIndex(index);
        UpdateChosenItem(newValue);
    }

    private void RestorePreviousLastItem()
    {
        if (!AllowHalf) return;
        var item = Items.FirstOrDefault(item => item.IsLast);
        if (item is null) return;
        item.Ratio = 1;
        item.ApplyRatio();
    }

    private void UpdateItemsByIndex(int index)
    {
        for (var i = 0; i < Items.Count; i++)
        {
            Items[i].SetSelectedState(i <= index);
            Items[i].IsLast = i == index;
        }
    }

    private void UpdateChosenItem(double newValue)
    {
        var item = Items.FirstOrDefault(item => item.IsLast);
        if (item is null) return;
        var ratio = newValue - Math.Floor(newValue);
        var isFraction = ratio >= double.Epsilon;
        item.SetSelectedState(AllowHalf || !isFraction);
        item.Ratio = AllowHalf && isFraction ? ratio : 1;
        item.ApplyRatio();
    }
}
