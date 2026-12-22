using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Ursa.Controls;

public partial class FormItem
{
    public static readonly AttachedProperty<object?> LabelProperty =
        AvaloniaProperty.RegisterAttached<FormItem, Control, object?>("Label");

    public static object? GetLabel(Control obj) => obj.GetValue(LabelProperty);

    public static void SetLabel(Control obj, object? value) => obj.SetValue(LabelProperty, value);

    public static readonly AttachedProperty<bool> IsRequiredProperty =
        AvaloniaProperty.RegisterAttached<FormItem, Control, bool>("IsRequired");

    public static bool GetIsRequired(Control obj) => obj.GetValue(IsRequiredProperty);

    public static void SetIsRequired(Control obj, bool value) => obj.SetValue(IsRequiredProperty, value);

    public static readonly AttachedProperty<bool> NoLabelProperty =
        AvaloniaProperty.RegisterAttached<FormItem, Control, bool>("NoLabel");

    public static bool GetNoLabel(Control obj) => obj.GetValue(NoLabelProperty);

    public static void SetNoLabel(Control obj, bool value) => obj.SetValue(NoLabelProperty, value);

    public static readonly StyledProperty<double> LabelWidthProperty =
        AvaloniaProperty.Register<FormItem, double>(nameof(LabelWidth));

    public double LabelWidth
    {
        get => GetValue(LabelWidthProperty);
        set => SetValue(LabelWidthProperty, value);
    }

    public static readonly StyledProperty<HorizontalAlignment> LabelAlignmentProperty =
        AvaloniaProperty.Register<FormItem, HorizontalAlignment>(nameof(LabelAlignment));

    public HorizontalAlignment LabelAlignment
    {
        get => GetValue(LabelAlignmentProperty);
        set => SetValue(LabelAlignmentProperty, value);
    }
}
