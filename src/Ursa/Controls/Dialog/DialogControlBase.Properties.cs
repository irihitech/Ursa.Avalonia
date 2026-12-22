using Avalonia;
using Avalonia.Input;

namespace Ursa.Controls;

public abstract partial class DialogControlBase
{
    public static readonly DirectProperty<DialogControlBase, bool> IsFullScreenProperty =
        AvaloniaProperty.RegisterDirect<DialogControlBase, bool>(
            nameof(IsFullScreen),
            o => o.IsFullScreen,
            (o, v) => o.IsFullScreen = v);

    public bool IsFullScreen
    {
        get;
        set => SetAndRaise(IsFullScreenProperty, ref field, value);
    }

    public static readonly StyledProperty<bool> CanResizeProperty =
        AvaloniaProperty.Register<DialogControlBase, bool>(nameof(CanResize));

    public bool CanResize
    {
        get => GetValue(CanResizeProperty);
        set => SetValue(CanResizeProperty, value);
    }

    public static readonly AttachedProperty<bool> CanDragMoveProperty =
        AvaloniaProperty.RegisterAttached<DialogControlBase, InputElement, bool>("CanDragMove");

    public static bool GetCanDragMove(InputElement obj)
    {
        return obj.GetValue(CanDragMoveProperty);
    }

    public static void SetCanDragMove(InputElement obj, bool value)
    {
        obj.SetValue(CanDragMoveProperty, value);
    }

    public static readonly AttachedProperty<bool> CanCloseProperty =
        AvaloniaProperty.RegisterAttached<DialogControlBase, InputElement, bool>("CanClose");

    public static bool GetCanClose(InputElement obj)
    {
        return obj.GetValue(CanCloseProperty);
    }

    public static void SetCanClose(InputElement obj, bool value)
    {
        obj.SetValue(CanCloseProperty, value);
    }
}
