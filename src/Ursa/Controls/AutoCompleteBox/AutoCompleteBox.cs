using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Irihi.Avalonia.Shared.Common;
using Irihi.Avalonia.Shared.Contracts;

namespace Ursa.Controls;

public class AutoCompleteBox : Avalonia.Controls.AutoCompleteBox, IClearControl
{
    // ReSharper disable once InconsistentNaming
    private const string PART_TextBox = "PART_TextBox";
    private bool _closeBySelectionFlag;
    
    private TextBox? _textbox;
    private Popup? _popup;
    static AutoCompleteBox()
    {
        MinimumPrefixLengthProperty.OverrideDefaultValue<AutoCompleteBox>(0);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _textbox?.RemoveHandler(PointerPressedEvent, OnBoxPointerPressed);
        _popup?.Child?.RemoveHandler(PointerReleasedEvent, OnPopupChildPointerReleased);
        _textbox = e.NameScope.Find<TextBox>(PART_TextBox);
        _popup = e.NameScope.Find<Popup>(PartNames.PART_Popup);
        _textbox?.AddHandler(PointerPressedEvent, OnBoxPointerPressed, handledEventsToo: true);
        // Releases inside the popup never reach this control's own handlers.
        _popup?.Child?.AddHandler(PointerReleasedEvent, OnPopupChildPointerReleased, RoutingStrategies.Tunnel);
        PseudoClasses.Set(PseudoClassName.PC_Empty, string.IsNullOrEmpty(Text));
    }

    private void OnPopupChildPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if ((e.Source as Control)?.FindAncestorOfType<ListBoxItem>() is not null)
        {
            _closeBySelectionFlag = true;
        }
    }

    public void Clear()
    {
        // Note: this method only resets Text to null. 
        // By default, AutoCompleteBox will clear the SelectedItem when Text is set to null.
        // But user can use custom Predicate to control the behavior when Text is set to null.
        SetCurrentValue(TextProperty, null);
    }

    private void OnBoxPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (Equals(sender, _textbox)
            && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed
            && IsDropDownOpen == false)
        {
            SetCurrentValue(IsDropDownOpenProperty, true);
        }
    }

    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        // Leave focus inside the dropdown: the base OnGotFocus would pull it back to the
        // textbox and close the dropdown before the click is committed on release.
        if (IsInsideDropDown(e.Source as Visual))
        {
            return;
        }
        base.OnGotFocus(e);
        // If the focus is set by pointer navigation, it is handled by PointerPressed, do not open the dropdown.
        if (e.NavigationMethod == NavigationMethod.Pointer) return;
        if (!this.GetTemplateDescendants().Contains(e.Source)) return;
        // If the focus is set by keyboard navigation, open the dropdown.
        if (!_closeBySelectionFlag && IsDropDownOpen == false)
        {
            SetCurrentValue(IsDropDownOpenProperty, true);
        }
        _closeBySelectionFlag = false;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TextProperty)
        {
            var value = change.GetNewValue<string?>();
            PseudoClasses.Set(PseudoClassName.PC_Empty, string.IsNullOrEmpty(value));
        }
    }

    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        var newElement = e.NewFocusedElement;
        if (IsInsideDropDown(newElement as Visual))
        {
            // Avalonia < 12.1.6 closes the dropdown here; the GotFocus that follows must
            // not reopen it.
            _closeBySelectionFlag = true;
            return;
        }
        if (Equals(newElement, _textbox))
        {
            return;
        }
        SetCurrentValue(IsDropDownOpenProperty, false);
    }

    // Mirrors the private base IsInsideDropDown, plus the popup host for overlay popups.
    private bool IsInsideDropDown(Visual? visual) =>
        visual is not null && _popup is not null &&
        (_popup.IsInsidePopup(visual) || (_popup.Child is { } child && child.IsVisualAncestorOf(visual)));
}
