using System.Collections;
using Avalonia;
using Avalonia.Controls;

namespace Ursa.Controls;

public partial class ClassSelector
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "AvaloniaProperty",
        "AVP1010",
        Justification = "Intentional alias of MultiComboBox.SelectedItemsProperty so both names set the same property.")]
    public static readonly StyledProperty<IList?> SelectedClassesProperty =
        SelectedItemsProperty;

    public IList? SelectedClasses
    {
        get => GetValue(SelectedClassesProperty);
        set => SetValue(SelectedClassesProperty, value);
    }

    public static readonly StyledProperty<Control?> TargetProperty =
        AvaloniaProperty.Register<ClassSelector, Control?>(nameof(Target));

    public Control? Target
    {
        get => GetValue(TargetProperty);
        set => SetValue(TargetProperty, value);
    }

    public static readonly AttachedProperty<ClassSelector?> SourceProperty =
        AvaloniaProperty.RegisterAttached<ClassSelector, StyledElement, ClassSelector?>("Source");

    public static ClassSelector? GetSource(StyledElement element) => element.GetValue(SourceProperty);

    public static void SetSource(StyledElement element, ClassSelector? source) =>
        element.SetValue(SourceProperty, source);
}
