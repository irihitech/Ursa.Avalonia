using System.Collections;
using Avalonia;
using Avalonia.Data;
using Avalonia.Metadata;

namespace Ursa.Controls;

public partial class EnumItemTuple
{
    public static readonly StyledProperty<string?> DisplayNameProperty =
        AvaloniaProperty.Register<EnumItemTuple, string?>(nameof(DisplayName));

    public string? DisplayName
    {
        get => GetValue(DisplayNameProperty);
        set => SetValue(DisplayNameProperty, value);
    }

    public static readonly StyledProperty<object?> ValueProperty =
        AvaloniaProperty.Register<EnumItemTuple, object?>(nameof(Value));

    [Content]
    public object? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
}

public partial class EnumSelector
{
    public static readonly StyledProperty<Type?> EnumTypeProperty =
        AvaloniaProperty.Register<EnumSelector, Type?>(
            nameof(EnumType),
            validate: OnTypeValidate);

    public Type? EnumType
    {
        get => GetValue(EnumTypeProperty);
        set => SetValue(EnumTypeProperty, value);
    }

    public static readonly StyledProperty<object?> ValueProperty =
        AvaloniaProperty.Register<EnumSelector, object?>(
            nameof(Value),
            defaultBindingMode: BindingMode.TwoWay,
            coerce: OnValueCoerce);

    public object? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public static readonly DirectProperty<EnumSelector, EnumItemTuple?> SelectedValueProperty =
        AvaloniaProperty.RegisterDirect<EnumSelector, EnumItemTuple?>(
            nameof(SelectedValue),
            o => o.SelectedValue,
            (o, v) => o.SelectedValue = v);

    public EnumItemTuple? SelectedValue
    {
        get;
        private set => SetAndRaise(SelectedValueProperty, ref field, value);
    }

    public static readonly DirectProperty<EnumSelector, IList<EnumItemTuple>?> ValuesProperty =
        AvaloniaProperty.RegisterDirect<EnumSelector, IList<EnumItemTuple>?>(
            nameof(Values),
            o => o.Values);

    public IList<EnumItemTuple>? Values
    {
        get;
        private set => SetAndRaise(ValuesProperty, ref field, value);
    }

    public static readonly StyledProperty<bool> DisplayDescriptionProperty =
        AvaloniaProperty.Register<EnumSelector, bool>(nameof(DisplayDescription));

    public bool DisplayDescription
    {
        get => GetValue(DisplayDescriptionProperty);
        set => SetValue(DisplayDescriptionProperty, value);
    }

    public static readonly StyledProperty<IList?> EnumValuesProperty =
        AvaloniaProperty.Register<EnumSelector, IList?>(nameof(EnumValues));

    [Content]
    public IList? EnumValues
    {
        get => GetValue(EnumValuesProperty);
        set => SetValue(EnumValuesProperty, value);
    }
}
