using Avalonia;
using Avalonia.Controls;

namespace Ursa.Helpers;

public partial class SizeAnimationHelper
{
    public static readonly AttachedProperty<SizeAnimationHelperAnimationGeneratorDelegate> CreateAnimationProperty =
        AvaloniaProperty.RegisterAttached<SizeAnimationHelper, Control, SizeAnimationHelperAnimationGeneratorDelegate>(
            "CreateAnimation",
            CreateAnimationPropertyDefaultValue);

    public static SizeAnimationHelperAnimationGeneratorDelegate GetCreateAnimation(Control obj)
    {
        return obj.GetValue(CreateAnimationProperty);
    }

    public static void SetCreateAnimation(Control obj, SizeAnimationHelperAnimationGeneratorDelegate value)
    {
        obj.SetValue(CreateAnimationProperty, value);
    }

    internal static readonly AttachedProperty<CancellationTokenSource?> AnimationCancellationTokenSourceProperty =
        AvaloniaProperty.RegisterAttached<SizeAnimationHelper, Control, CancellationTokenSource?>(
            "AnimationCancellationTokenSource");

    internal static CancellationTokenSource? GetAnimationCancellationTokenSource(Control obj)
    {
        return obj.GetValue(AnimationCancellationTokenSourceProperty);
    }

    internal static void SetAnimationCancellationTokenSource(Control obj, CancellationTokenSource? value)
    {
        obj.SetValue(AnimationCancellationTokenSourceProperty, value);
    }

    public static readonly AttachedProperty<AvaloniaProperty?> TriggerAvaloniaPropertyProperty =
        AvaloniaProperty.RegisterAttached<SizeAnimationHelper, Control, AvaloniaProperty?>("TriggerAvaloniaProperty");

    public static AvaloniaProperty? GetTriggerAvaloniaProperty(Control obj)
    {
        return obj.GetValue(TriggerAvaloniaPropertyProperty);
    }

    public static void SetTriggerAvaloniaProperty(Control obj, AvaloniaProperty? value)
    {
        obj.SetValue(TriggerAvaloniaPropertyProperty, value);
    }

    public static readonly AttachedProperty<bool> EnableWHAnimationProperty =
        AvaloniaProperty.RegisterAttached<SizeAnimationHelper, Control, bool>("EnableWHAnimation");

    public static bool GetEnableWHAnimation(Control obj)
    {
        return obj.GetValue(EnableWHAnimationProperty);
    }

    public static void SetEnableWHAnimation(Control obj, bool value)
    {
        obj.SetValue(EnableWHAnimationProperty, value);
    }
}
