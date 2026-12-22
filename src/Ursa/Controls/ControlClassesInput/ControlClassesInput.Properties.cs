using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;

namespace Ursa.Controls;

public partial class ControlClassesInput
{
    public static readonly StyledProperty<Control?> TargetProperty =
        AvaloniaProperty.Register<ControlClassesInput, Control?>(nameof(Target));

    public Control? Target
    {
        get => GetValue(TargetProperty);
        set => SetValue(TargetProperty, value);
    }

    public static readonly StyledProperty<string> SeparatorProperty =
        TagInput.SeparatorProperty.AddOwner<ControlClassesInput>();

    public string Separator
    {
        get => GetValue(SeparatorProperty);
        set => SetValue(SeparatorProperty, value);
    }

    internal static readonly DirectProperty<ControlClassesInput, ObservableCollection<string>?> TargetClassesProperty =
        AvaloniaProperty.RegisterDirect<ControlClassesInput, ObservableCollection<string>?>(
            nameof(TargetClasses),
            o => o.TargetClasses,
            (o, v) => o.TargetClasses = v);

    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "AvaloniaProperty",
        "AVP1032",
        Justification = "The direct property is internal by design; the public CLR property is the supported surface.")]
    public ObservableCollection<string>? TargetClasses
    {
        get;
        set => SetAndRaise(TargetClassesProperty, ref field, value);
    }

    public static readonly AttachedProperty<ControlClassesInput?> SourceProperty =
        AvaloniaProperty.RegisterAttached<ControlClassesInput, StyledElement, ControlClassesInput?>("Source");

    public static ControlClassesInput? GetSource(StyledElement obj) => obj.GetValue(SourceProperty);

    public static void SetSource(StyledElement obj, ControlClassesInput value) => obj.SetValue(SourceProperty, value);
}
