using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class TimeBox
{
    public static readonly StyledProperty<TimeSpan?> TimeProperty =
        AvaloniaProperty.Register<TimeBox, TimeSpan?>(
            nameof(Time),
            defaultBindingMode: BindingMode.TwoWay);

    public TimeSpan? Time
    {
        get => GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
    }

    public static readonly StyledProperty<TextAlignment> TextAlignmentProperty =
        TextBox.TextAlignmentProperty.AddOwner<TimeBox>();

    public TextAlignment TextAlignment
    {
        get => GetValue(TextAlignmentProperty);
        set => SetValue(TextAlignmentProperty, value);
    }

    public static readonly StyledProperty<IBrush?> SelectionBrushProperty =
        TextBox.SelectionBrushProperty.AddOwner<TimeBox>();

    public IBrush? SelectionBrush
    {
        get => GetValue(SelectionBrushProperty);
        set => SetValue(SelectionBrushProperty, value);
    }

    public static readonly StyledProperty<IBrush?> SelectionForegroundBrushProperty =
        TextBox.SelectionForegroundBrushProperty.AddOwner<TimeBox>();

    public IBrush? SelectionForegroundBrush
    {
        get => GetValue(SelectionForegroundBrushProperty);
        set => SetValue(SelectionForegroundBrushProperty, value);
    }

    public static readonly StyledProperty<IBrush?> CaretBrushProperty =
        TextBox.CaretBrushProperty.AddOwner<TimeBox>();

    public IBrush? CaretBrush
    {
        get => GetValue(CaretBrushProperty);
        set => SetValue(CaretBrushProperty, value);
    }

    public static readonly StyledProperty<bool> ShowLeadingZeroProperty =
        AvaloniaProperty.Register<TimeBox, bool>(nameof(ShowLeadingZero));

    public bool ShowLeadingZero
    {
        get => GetValue(ShowLeadingZeroProperty);
        set => SetValue(ShowLeadingZeroProperty, value);
    }

    public static readonly StyledProperty<TimeBoxInputMode> InputModeProperty =
        AvaloniaProperty.Register<TimeBox, TimeBoxInputMode>(nameof(InputMode));

    public TimeBoxInputMode InputMode
    {
        get => GetValue(InputModeProperty);
        set => SetValue(InputModeProperty, value);
    }

    public static readonly StyledProperty<bool> AllowDragProperty =
        AvaloniaProperty.Register<TimeBox, bool>(
            nameof(AllowDrag),
            defaultBindingMode: BindingMode.TwoWay);

    public bool AllowDrag
    {
        get => GetValue(AllowDragProperty);
        set => SetValue(AllowDragProperty, value);
    }

    public static readonly StyledProperty<TimeBoxDragOrientation> DragOrientationProperty =
        AvaloniaProperty.Register<TimeBox, TimeBoxDragOrientation>(
            nameof(DragOrientation),
            defaultValue: TimeBoxDragOrientation.Horizontal);

    public TimeBoxDragOrientation DragOrientation
    {
        get => GetValue(DragOrientationProperty);
        set => SetValue(DragOrientationProperty, value);
    }

    public static readonly StyledProperty<bool> IsTimeLoopProperty =
        AvaloniaProperty.Register<TimeBox, bool>(
            nameof(IsTimeLoop),
            defaultBindingMode: BindingMode.TwoWay);

    public bool IsTimeLoop
    {
        get => GetValue(IsTimeLoopProperty);
        set => SetValue(IsTimeLoopProperty, value);
    }
}
