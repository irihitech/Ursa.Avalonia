using Avalonia;
using Avalonia.Data;

namespace Ursa.Controls;

#pragma warning disable AVP1002
public abstract partial class NumberDisplayerBase
{
    public static readonly DirectProperty<NumberDisplayerBase, string?> InternalTextProperty =
        AvaloniaProperty.RegisterDirect<NumberDisplayerBase, string?>(
            nameof(InternalText),
            o => o.InternalText,
            (o, v) => o.InternalText = v);

    public string? InternalText
    {
        get;
        set => SetAndRaise(InternalTextProperty, ref field, value);
    }

    public static readonly StyledProperty<TimeSpan> DurationProperty =
        AvaloniaProperty.Register<NumberDisplayerBase, TimeSpan>(nameof(Duration));

    public TimeSpan Duration
    {
        get => GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    public static readonly StyledProperty<string> StringFormatProperty =
        AvaloniaProperty.Register<NumberDisplayerBase, string>(nameof(StringFormat));

    public string StringFormat
    {
        get => GetValue(StringFormatProperty);
        set => SetValue(StringFormatProperty, value);
    }

    public static readonly StyledProperty<bool> IsSelectableProperty =
        AvaloniaProperty.Register<NumberDisplayerBase, bool>(nameof(IsSelectable));

    public bool IsSelectable
    {
        get => GetValue(IsSelectableProperty);
        set => SetValue(IsSelectableProperty, value);
    }
}

public abstract partial class NumberDisplayer<T>
{
    public static readonly StyledProperty<T?> ValueProperty =
        AvaloniaProperty.Register<NumberDisplayer<T>, T?>(
            nameof(Value),
            defaultBindingMode: BindingMode.TwoWay);

    public T? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    private static readonly StyledProperty<T?> InternalValueProperty =
        AvaloniaProperty.Register<NumberDisplayer<T>, T?>(
            nameof(InternalValue),
            defaultBindingMode: BindingMode.TwoWay);

    private T? InternalValue
    {
        get => GetValue(InternalValueProperty);
        set => SetValue(InternalValueProperty, value);
    }
}
