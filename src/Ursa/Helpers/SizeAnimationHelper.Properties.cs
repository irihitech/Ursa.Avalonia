using Avalonia;
using Avalonia.Controls;

namespace Ursa.Helpers;

public partial class SizeAnimationHelper
{
    public static readonly AttachedProperty<SizeAnimationHelperAnimationGeneratorDelegate> CreateAnimationProperty =
        AvaloniaProperty
            .RegisterAttached<SizeAnimationHelper, Control, SizeAnimationHelperAnimationGeneratorDelegate>(
                "CreateAnimation", CreateAnimationPropertyDefaultValue);

    internal static readonly AttachedProperty<CancellationTokenSource?> AnimationCancellationTokenSourceProperty =
        AvaloniaProperty.RegisterAttached<SizeAnimationHelper, Control, CancellationTokenSource?>(
            "AnimationCancellationTokenSource");

    public static readonly AttachedProperty<AvaloniaProperty?> TriggerAvaloniaPropertyProperty =
        AvaloniaProperty.RegisterAttached<SizeAnimationHelper, Control, AvaloniaProperty?>("TriggerAvaloniaProperty");

    public static readonly AttachedProperty<bool> EnableWHAnimationProperty =
        AvaloniaProperty.RegisterAttached<SizeAnimationHelper, Control, bool>("EnableWHAnimation");

    public static void SetCreateAnimation(Control obj, SizeAnimationHelperAnimationGeneratorDelegate value)
    {
        obj.SetValue(CreateAnimationProperty, value);
    }

    public static SizeAnimationHelperAnimationGeneratorDelegate GetCreateAnimation(Control obj)
    {
        return obj.GetValue(CreateAnimationProperty);
    }

    internal static void SetAnimationCancellationTokenSource(Control obj, CancellationTokenSource? value)
    {
        obj.SetValue(AnimationCancellationTokenSourceProperty, value);
    }

    internal static CancellationTokenSource? GetAnimationCancellationTokenSource(Control obj)
    {
        return obj.GetValue(AnimationCancellationTokenSourceProperty);
    }

    public static void SetTriggerAvaloniaProperty(Control obj, AvaloniaProperty? value)
    {
        obj.SetValue(TriggerAvaloniaPropertyProperty, value);
    }

    public static AvaloniaProperty? GetTriggerAvaloniaProperty(Control obj)
    {
        return obj.GetValue(TriggerAvaloniaPropertyProperty);
    }

    public static void SetEnableWHAnimation(Control obj, bool value)
    {
        obj.SetValue(EnableWHAnimationProperty, value);
    }

    public static bool GetEnableWHAnimation(Control obj)
    {
        return obj.GetValue(EnableWHAnimationProperty);
    }
}
