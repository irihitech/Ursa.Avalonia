using System.Collections;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls.Primitives;

namespace Ursa.Controls;

public partial class EnumItemTuple: AvaloniaObject
{
}

public partial class EnumSelector: TemplatedControl
{
    
    private static bool OnTypeValidate(Type? arg)
    {
        if (arg is null) return true;
        return arg.IsEnum;
    }

    private static object? OnValueCoerce(AvaloniaObject o,  object? value)
    {
        if (o is not EnumSelector selector) return null;
        if (!selector.IsInitialized) return value;
        if (value is null) return null;
        if (selector.EnumType is not null && value.GetType() != selector.EnumType) return null;
        var first = selector.Values?.FirstOrDefault(a => Equals(a.Value, value));
        if (first is null) return null;
        return value;
    }
    
    static EnumSelector()
    {
        EnumTypeProperty.Changed.AddClassHandler<EnumSelector, Type?>((o, e) => o.OnTypeChanged(e));
        SelectedValueProperty.Changed.AddClassHandler<EnumSelector, EnumItemTuple?>((o, e) => o.OnSelectedValueChanged(e));
        ValueProperty.Changed.AddClassHandler<EnumSelector, object?>((o, e) => o.OnValueChanged(e));
        EnumValuesProperty.Changed.AddClassHandler<EnumSelector, IList?>((o, e) => o.OnEnumValuesChanged(e));
    }

    private void OnValueChanged(AvaloniaPropertyChangedEventArgs<object?> args)
    {
        if (_updateFromComboBox) return;
        var newValue = args.NewValue.Value;
        if (newValue is null)
        {
            if (Values?.Any() == true)
            {
                SetCurrentValue(SelectedValueProperty, null);
            }
        }
        else
        {
            if (newValue.GetType() != EnumType)
            {
                SetCurrentValue(SelectedValueProperty, null);
            }
            var tuple = Values?.FirstOrDefault(x => Equals(x.Value, newValue));
            SetCurrentValue(SelectedValueProperty, tuple);
        }   
    }

    private bool _updateFromComboBox;

    private void OnSelectedValueChanged(AvaloniaPropertyChangedEventArgs<EnumItemTuple?> args)
    {
        _updateFromComboBox = true;
        var newValue = args.NewValue.Value;
        SetCurrentValue(ValueProperty, newValue?.Value);
        _updateFromComboBox = false;
    }

    private void OnTypeChanged(AvaloniaPropertyChangedEventArgs<Type?> args)
    {
        Values?.Clear();
        var newType = args.GetNewValue<Type?>();
        if (newType is null || !newType.IsEnum)
        {
            return;
        }
        Values = GenerateItemTuple();
        var first = Values?.FirstOrDefault(a => Equals(a.Value, this.Value));
        SetCurrentValue(SelectedValueProperty, first);
    }

    private void OnEnumValuesChanged(AvaloniaPropertyChangedEventArgs<IList?> args)
    {
        Values?.Clear();
        Values = GenerateItemTuple();
        var first = Values?.FirstOrDefault(a => Equals(a.Value, this.Value));
        SetCurrentValue(SelectedValueProperty, first);
    }

    private List<EnumItemTuple> GenerateItemTuple()
    {
        // Add a special case when user explictly set EnumValues as tuple list, then we take it directly. 
        if (EnumValues is IList<EnumItemTuple> enumList) return enumList.ToList();
        
        if (EnumType is null) return new List<EnumItemTuple>();
        var values = Enum.GetValuesAsUnderlyingType(EnumType);
        var enumValues = EnumValues;
        values = GetValidValues(values, enumValues, EnumType);
        List<EnumItemTuple> list = new();
        foreach (var value in values)
        {
            // value is underlying type like int/byte/short
            var enumValue = Enum.ToObject(EnumType, value);
            var displayName = Enum.GetName(EnumType, value);
            if(displayName is null) continue;
            var field = EnumType.GetField(displayName);
            var description = field?.GetCustomAttributes(typeof(DescriptionAttribute), false).FirstOrDefault();
            if (description is not null)
            {
                displayName = ((DescriptionAttribute) description).Description;
            }
            list.Add(new EnumItemTuple()
            {
                DisplayName = displayName,
                Value = enumValue
            });
        }

        return list;
    }

    private static Array GetValidValues(Array values, IList? enumValues, Type enumType)
    {
        if (enumValues is null || enumValues.Count == 0) return values;
        var result = new List<object>();
        foreach (var item in enumValues)
        {
            if (item is null) continue;
            if(item.GetType()!=enumType) continue;
            result.Add(item);
        }
        return result.ToArray();
    }
}
