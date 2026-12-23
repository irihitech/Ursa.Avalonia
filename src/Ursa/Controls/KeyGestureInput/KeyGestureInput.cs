using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Irihi.Avalonia.Shared.Contracts;

namespace Ursa.Controls;

[TemplatePart(PART_Placeholder, typeof(Visual))]
[TemplatePart(PART_FocusedPlaceholder, typeof(Visual))]
[PseudoClasses(PC_Empty)]
public partial class KeyGestureInput: TemplatedControl, IClearControl, IInnerContentControl
{
    public const string PC_Empty = ":empty";
    public const string PART_Placeholder = "PART_Placeholder";
    public const string PART_FocusedPlaceholder = "PART_FocusedPlaceholder";

    // Modifier flags cannot distinguish LeftCtrl from RightCtrl, so pending-gesture
    // clearing tracks the physical modifier keys that are still held.
    private readonly HashSet<Key> _heldModifierKeys = [];

    private static readonly IReadOnlyDictionary<Key, KeyModifiers> ModifierKeyMap =
        new Dictionary<Key, KeyModifiers>
        {
            { Key.LeftCtrl, KeyModifiers.Control }, { Key.RightCtrl, KeyModifiers.Control },
            { Key.LeftAlt, KeyModifiers.Alt }, { Key.RightAlt, KeyModifiers.Alt },
            { Key.LeftShift, KeyModifiers.Shift }, { Key.RightShift, KeyModifiers.Shift },
            { Key.LWin, KeyModifiers.Meta }, { Key.RWin, KeyModifiers.Meta },
        };

    // Same modifier order as KeyGesture.ToString("p").
    private static readonly KeyModifiers[] ModifierOrder =
        [KeyModifiers.Control, KeyModifiers.Shift, KeyModifiers.Alt, KeyModifiers.Meta];

    static KeyGestureInput()
    {
        FocusableProperty.OverrideDefaultValue<KeyGestureInput>(true);
        GestureProperty.Changed.AddClassHandler<KeyGestureInput, KeyGesture?>((x, e) =>
        {
            x.PseudoClasses.Set(PC_Empty, e.NewValue.Value is null);
            x.UpdateKeys();
        });
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        PseudoClasses.Set(PC_Empty, Gesture is null);
        UpdateKeys();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        // base.OnKeyDown(e);
        if (IsReadOnly)
        {
            return;
        }

        // Escape clears the gesture unless the user explicitly wants to bind Escape itself.
        if (e.Key == Key.Escape && (AcceptableKeys is null || !AcceptableKeys.Contains(Key.Escape)))
        {
            Clear();
            e.Handled = true;
            return;
        }

        if (AcceptableKeys is not null && !AcceptableKeys.Contains(e.Key))
        {
            return;
        }

        var isModifierKey = ModifierKeyMap.ContainsKey(e.Key);

        if (RequireModifier && !isModifierKey && e.KeyModifiers == KeyModifiers.None)
        {
            return;
        }

        if (!ConsiderKeyModifiers)
        {
            if (isModifierKey)
            {
                return;
            }
            SetCurrentValue(GestureProperty, new KeyGesture(e.Key));
            e.Handled = true;
            return;
        }

        if (isModifierKey)
        {
            // Modifier key presses accumulate: show every modifier currently held
            // (at least the one just pressed) until a regular key completes the gesture.
            _heldModifierKeys.Add(e.Key);
            var modifiers = e.KeyModifiers | ModifierKeyMap[e.Key];
            SetCurrentValue(GestureProperty, new KeyGesture(Key.None, modifiers));
            e.Handled = true;
            return;
        }
        SetCurrentValue(GestureProperty, new KeyGesture(e.Key, e.KeyModifiers));
        e.Handled = true;
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        if (!ModifierKeyMap.TryGetValue(e.Key, out var released))
        {
            return;
        }
        _heldModifierKeys.Remove(e.Key);
        if (IsReadOnly || !ClearOnModifierRelease)
        {
            return;
        }
        var gesture = Gesture;
        // Only a pending modifier-only recording tracks live; completed gestures persist.
        if (gesture is null || gesture.Key is not Key.None || gesture.KeyModifiers == KeyModifiers.None)
        {
            return;
        }
        // The pending gesture follows the physically held modifiers: releasing one drops
        // it from the display, unless its other side (e.g. RightCtrl after releasing
        // LeftCtrl) is still held. Modifier flags alone cannot distinguish the two sides,
        // and some platforms still report the released modifier in the keyup event.
        var sameSideHeld = false;
        foreach (var key in _heldModifierKeys)
        {
            if (ModifierKeyMap[key] == released)
            {
                sameSideHeld = true;
                break;
            }
        }
        var remaining = sameSideHeld ? gesture.KeyModifiers : gesture.KeyModifiers & ~released;
        if (remaining == KeyModifiers.None)
        {
            Clear();
        }
        else
        {
            SetCurrentValue(GestureProperty, new KeyGesture(Key.None, remaining));
        }
        e.Handled = true;
    }

    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        // The control no longer sees keyups once focus moves elsewhere, so a pending
        // modifier-only recording and the held-key tracking would both go stale.
        _heldModifierKeys.Clear();
        if (IsReadOnly || !ClearOnModifierRelease)
        {
            return;
        }
        var gesture = Gesture;
        if (gesture is not null && gesture.Key == Key.None && gesture.KeyModifiers != KeyModifiers.None)
        {
            Clear();
        }
    }

    public void Clear()
    {
        SetCurrentValue(GestureProperty, null);
    }

    private void UpdateKeys()
    {
        var gesture = Gesture;
        if (gesture is null)
        {
            if (Keys.Count > 0)
            {
                Keys = [];
            }
            return;
        }
        var formatInfo = KeyGestureFormatInfo.GetInstance(null);
        // A modifier key is displayed as its platform modifier string (⇧ on macOS,
        // "Shift" elsewhere), merged with the gesture's modifier flags so it never
        // shows twice and keeps the platform's modifier order.
        var modifiers = gesture.KeyModifiers;
        var isModifierKey = ModifierKeyMap.TryGetValue(gesture.Key, out var keyModifier);
        if (isModifierKey)
        {
            modifiers |= keyModifier;
        }
        var keys = new List<string>(5);
        foreach (var modifier in ModifierOrder)
        {
            if (modifiers.HasFlag(modifier))
            {
                keys.Add(GetModifierDisplay(formatInfo, modifier));
            }
        }
        if (!isModifierKey && (gesture.Key is not Key.None || modifiers == KeyModifiers.None))
        {
            keys.Add(formatInfo.FormatKey(gesture.Key));
        }
        Keys = keys;
    }

    private static string GetModifierDisplay(KeyGestureFormatInfo formatInfo, KeyModifiers modifier)
    {
        return modifier switch
        {
            KeyModifiers.Control => formatInfo.Ctrl,
            KeyModifiers.Shift => formatInfo.Shift,
            KeyModifiers.Alt => formatInfo.Alt,
            KeyModifiers.Meta => formatInfo.Meta,
            _ => string.Empty,
        };
    }
}
