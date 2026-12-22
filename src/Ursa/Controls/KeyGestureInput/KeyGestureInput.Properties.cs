using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class KeyGestureInput
{
    public static readonly StyledProperty<KeyGesture?> GestureProperty =
        AvaloniaProperty.Register<KeyGestureInput, KeyGesture?>(nameof(Gesture));

    public KeyGesture? Gesture
    {
        get => GetValue(GestureProperty);
        set => SetValue(GestureProperty, value);
    }

    public static readonly DirectProperty<KeyGestureInput, IReadOnlyList<string>> KeysProperty =
        AvaloniaProperty.RegisterDirect<KeyGestureInput, IReadOnlyList<string>>(
            nameof(Keys),
            o => o.Keys,
            (o, v) => o.Keys = v);

    /// <summary>
    /// Gets the platform-styled display strings of the current gesture, one per key, in
    /// the same order as <see cref="KeyGesture.ToString(string,System.IFormatProvider)"/> ("p" format).
    /// Modifier keys are always displayed as their platform modifier strings (e.g. ⇧ on macOS,
    /// "Shift" elsewhere) instead of raw key names like "LeftShift".
    /// </summary>
    public IReadOnlyList<string> Keys
    {
        get;
        private set => SetAndRaise(KeysProperty, ref field, value);
    } = [];

    public static readonly StyledProperty<IList<Key>?> AcceptableKeysProperty =
        AvaloniaProperty.Register<KeyGestureInput, IList<Key>?>(nameof(AcceptableKeys));

    public IList<Key>? AcceptableKeys
    {
        get => GetValue(AcceptableKeysProperty);
        set => SetValue(AcceptableKeysProperty, value);
    }

    public static readonly StyledProperty<bool> ConsiderKeyModifiersProperty =
        AvaloniaProperty.Register<KeyGestureInput, bool>(
            nameof(ConsiderKeyModifiers),
            true);

    public bool ConsiderKeyModifiers
    {
        get => GetValue(ConsiderKeyModifiersProperty);
        set => SetValue(ConsiderKeyModifiersProperty, value);
    }

    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<KeyGestureInput, bool>(nameof(IsReadOnly));

    /// <summary>
    /// Gets or sets whether the control only displays the current gesture and ignores key input.
    /// </summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    public static readonly StyledProperty<bool> RequireModifierProperty =
        AvaloniaProperty.Register<KeyGestureInput, bool>(nameof(RequireModifier));

    /// <summary>
    /// Gets or sets whether a gesture is only accepted when at least one modifier key is held,
    /// so plain keys like single letters are not recorded.
    /// </summary>
    public bool RequireModifier
    {
        get => GetValue(RequireModifierProperty);
        set => SetValue(RequireModifierProperty, value);
    }

    public static readonly StyledProperty<bool> ClearOnModifierReleaseProperty =
        AvaloniaProperty.Register<KeyGestureInput, bool>(
            nameof(ClearOnModifierRelease),
            true);

    /// <summary>
    /// Gets or sets whether a pending modifier-only recording follows the modifiers as
    /// they are released, dropping each one from the display and clearing the gesture
    /// once none is held anymore. Turn off to keep the recorded modifier-only gesture.
    /// </summary>
    public bool ClearOnModifierRelease
    {
        get => GetValue(ClearOnModifierReleaseProperty);
        set => SetValue(ClearOnModifierReleaseProperty, value);
    }

    public static readonly StyledProperty<string?> PlaceholderTextProperty =
        TextBox.PlaceholderTextProperty.AddOwner<KeyGestureInput>();

    public string? PlaceholderText
    {
        get => GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    public static readonly StyledProperty<bool> AllowClearProperty =
        AvaloniaProperty.Register<KeyGestureInput, bool>(
            nameof(AllowClear),
            true);

    /// <summary>
    /// Gets or sets whether the built-in clear button is available on focus/hover.
    /// Unlike text inputs, a gesture cannot be removed by backspace, so clearing is on
    /// by default.
    /// </summary>
    public bool AllowClear
    {
        get => GetValue(AllowClearProperty);
        set => SetValue(AllowClearProperty, value);
    }

    public static readonly StyledProperty<string?> FocusedPlaceholderTextProperty =
        AvaloniaProperty.Register<KeyGestureInput, string?>(nameof(FocusedPlaceholderText));

    /// <summary>
    /// Gets or sets the hint shown while the control is focused and empty, e.g. an
    /// "enter a shortcut" prompt. When null, the unfocused <see cref="PlaceholderText"/>
    /// is hidden on focus without a replacement.
    /// </summary>
    public string? FocusedPlaceholderText
    {
        get => GetValue(FocusedPlaceholderTextProperty);
        set => SetValue(FocusedPlaceholderTextProperty, value);
    }

    public static readonly StyledProperty<IBrush?> PlaceholderForegroundProperty =
        TextBox.PlaceholderForegroundProperty.AddOwner<KeyGestureInput>();

    public IBrush? PlaceholderForeground
    {
        get => GetValue(PlaceholderForegroundProperty);
        set => SetValue(PlaceholderForegroundProperty, value);
    }

    public static readonly StyledProperty<HorizontalAlignment> HorizontalContentAlignmentProperty =
        ContentControl.HorizontalContentAlignmentProperty.AddOwner<KeyGestureInput>(
            new StyledPropertyMetadata<HorizontalAlignment>(HorizontalAlignment.Center));

    public HorizontalAlignment HorizontalContentAlignment
    {
        get => GetValue(HorizontalContentAlignmentProperty);
        set => SetValue(HorizontalContentAlignmentProperty, value);
    }

    public static readonly StyledProperty<VerticalAlignment> VerticalContentAlignmentProperty =
        ContentControl.VerticalContentAlignmentProperty.AddOwner<KeyGestureInput>(
            new StyledPropertyMetadata<VerticalAlignment>(VerticalAlignment.Center));

    public VerticalAlignment VerticalContentAlignment
    {
        get => GetValue(VerticalContentAlignmentProperty);
        set => SetValue(VerticalContentAlignmentProperty, value);
    }

    public static readonly StyledProperty<object?> InnerLeftContentProperty =
        AvaloniaProperty.Register<KeyGestureInput, object?>(nameof(InnerLeftContent));

    public object? InnerLeftContent
    {
        get => GetValue(InnerLeftContentProperty);
        set => SetValue(InnerLeftContentProperty, value);
    }

    public static readonly StyledProperty<object?> InnerRightContentProperty =
        AvaloniaProperty.Register<KeyGestureInput, object?>(nameof(InnerRightContent));

    public object? InnerRightContent
    {
        get => GetValue(InnerRightContentProperty);
        set => SetValue(InnerRightContentProperty, value);
    }
}
