using System.Diagnostics.CodeAnalysis;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;

namespace Ursa.Controls;

public abstract partial class TimeRangePickerBase
{
    public static readonly StyledProperty<string?> DisplayFormatProperty =
        AvaloniaProperty.Register<TimeRangePickerBase, string?>(
            nameof(DisplayFormat),
            DEFAULT_TIME_DISPLAY_FORMAT);

    public string? DisplayFormat
    {
        get => GetValue(DisplayFormatProperty);
        set => SetValue(DisplayFormatProperty, value);
    }

    public static readonly StyledProperty<string> PanelFormatProperty =
        AvaloniaProperty.Register<TimeRangePickerBase, string>(
            nameof(PanelFormat),
            "HH mm ss");

    public string PanelFormat
    {
        get => GetValue(PanelFormatProperty);
        set => SetValue(PanelFormatProperty, value);
    }

    public static readonly StyledProperty<bool> NeedConfirmationProperty =
        AvaloniaProperty.Register<TimeRangePickerBase, bool>(nameof(NeedConfirmation));

    public bool NeedConfirmation
    {
        get => GetValue(NeedConfirmationProperty);
        set => SetValue(NeedConfirmationProperty, value);
    }

    public static readonly StyledProperty<object?> InnerLeftContentProperty =
        AvaloniaProperty.Register<TimeRangePickerBase, object?>(nameof(InnerLeftContent));

    public object? InnerLeftContent
    {
        get => GetValue(InnerLeftContentProperty);
        set => SetValue(InnerLeftContentProperty, value);
    }

    public static readonly StyledProperty<object?> InnerRightContentProperty =
        AvaloniaProperty.Register<TimeRangePickerBase, object?>(nameof(InnerRightContent));

    public object? InnerRightContent
    {
        get => GetValue(InnerRightContentProperty);
        set => SetValue(InnerRightContentProperty, value);
    }

    public static readonly StyledProperty<object?> PopupInnerTopContentProperty =
        AvaloniaProperty.Register<TimeRangePickerBase, object?>(nameof(PopupInnerTopContent));

    public object? PopupInnerTopContent
    {
        get => GetValue(PopupInnerTopContentProperty);
        set => SetValue(PopupInnerTopContentProperty, value);
    }

    public static readonly StyledProperty<object?> PopupInnerBottomContentProperty =
        AvaloniaProperty.Register<TimeRangePickerBase, object?>(nameof(PopupInnerBottomContent));

    public object? PopupInnerBottomContent
    {
        get => GetValue(PopupInnerBottomContentProperty);
        set => SetValue(PopupInnerBottomContentProperty, value);
    }

    public static readonly StyledProperty<bool> IsDropdownOpenProperty =
        AvaloniaProperty.Register<TimeRangePickerBase, bool>(
            nameof(IsDropdownOpen),
            defaultBindingMode: BindingMode.TwoWay);

    public bool IsDropdownOpen
    {
        get => GetValue(IsDropdownOpenProperty);
        set => SetValue(IsDropdownOpenProperty, value);
    }

    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<TimeRangePickerBase, bool>(nameof(IsReadOnly));

    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    [Obsolete("Use IsReadOnlyProperty instead.")]
    public static readonly StyledProperty<bool> IsReadonlyProperty =
        IsReadOnlyProperty;

    [Obsolete("Use IsReadOnly instead.")]
    [SuppressMessage(
        "AvaloniaProperty",
        "AVP1012",
        Justification = "Obsolete property alias for backward compatibility.")]
    public bool IsReadonly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    public static readonly StyledProperty<IBrush?> PlaceholderForegroundProperty =
        TextBox.PlaceholderForegroundProperty.AddOwner<TimeRangePickerBase>();

    public IBrush? PlaceholderForeground
    {
        get => GetValue(PlaceholderForegroundProperty);
        set => SetValue(PlaceholderForegroundProperty, value);
    }

    public static readonly StyledProperty<string?> StartPlaceholderTextProperty =
        AvaloniaProperty.Register<TimeRangePickerBase, string?>(nameof(StartPlaceholderText));

    public string? StartPlaceholderText
    {
        get => GetValue(StartPlaceholderTextProperty);
        set => SetValue(StartPlaceholderTextProperty, value);
    }

    public static readonly StyledProperty<string?> EndPlaceholderTextProperty =
        AvaloniaProperty.Register<TimeRangePickerBase, string?>(nameof(EndPlaceholderText));

    public string? EndPlaceholderText
    {
        get => GetValue(EndPlaceholderTextProperty);
        set => SetValue(EndPlaceholderTextProperty, value);
    }

    [Obsolete("Use StartPlaceholderTextProperty instead.")]
    public static readonly StyledProperty<string?> StartWatermarkProperty =
        StartPlaceholderTextProperty;

    [Obsolete("Use StartPlaceholderText instead.")]
    public string? StartWatermark
    {
        get => StartPlaceholderText;
        set => SetCurrentValue(StartPlaceholderTextProperty, value);
    }

    [Obsolete("Use EndPlaceholderTextProperty instead.")]
    public static readonly StyledProperty<string?> EndWatermarkProperty =
        EndPlaceholderTextProperty;

    [Obsolete("Use EndPlaceholderText instead.")]
    public string? EndWatermark
    {
        get => EndPlaceholderText;
        set => SetCurrentValue(EndPlaceholderTextProperty, value);
    }
}
