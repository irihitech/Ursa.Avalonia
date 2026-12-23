using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace Ursa.Controls;

/// <summary>
/// A settings-style row: an optional leading <see cref="Icon"/>, a title (<see cref="Content"/>),
/// optional content next to the title (<see cref="Trailing"/>), a secondary line
/// (<see cref="Description"/>), the current value (<see cref="Note"/>) and an action area
/// (<see cref="RightContent"/>) on the right side, and an optional trailing chevron.
/// The row derives from <see cref="Button"/> and is always focusable for keyboard navigation,
/// but only expandable (<see cref="Detail"/>) or navigable
/// (<see cref="Button.Command"/> or <see cref="ShowChevron"/>) rows are interactive: they get
/// hover/press feedback. Plain rows and rows whose right side hosts an input control stay
/// quiet, following desktop conventions. The chevron of a detail row points down when
/// collapsed and rotates 180 degrees
/// when expanded; interactions on embedded controls (pointer, keyboard or bubbling clicks,
/// in the header or the detail area) never collapse the row.
/// </summary>
[TemplatePart(PART_DetailHost, typeof(Control))]
[PseudoClasses(PC_Expanded, PC_HasDetail, PC_OverDetail, PC_Interactive)]
public partial class SettingsCard : Button
{
    /// <summary>The name of the detail host part in the control template.</summary>
    public const string PART_DetailHost = "PART_DetailHost";

    private const string PC_Expanded = ":expanded";
    private const string PC_HasDetail = ":has-detail";
    private const string PC_OverDetail = ":over-detail";
    private const string PC_Interactive = ":interactive";

    private Control? _detailHost;

    static SettingsCard()
    {
        FocusableProperty.OverrideDefaultValue<SettingsCard>(true);
        DetailProperty.Changed.AddClassHandler<SettingsCard>((s, e) => s.OnDetailChanged(e));
        IsExpandedProperty.Changed.AddClassHandler<SettingsCard>((s, e) => s.OnIsExpandedChanged(e));
        CommandProperty.Changed.AddClassHandler<SettingsCard>((s, e) => s.OnCommandChanged(e));
        ShowChevronProperty.Changed.AddClassHandler<SettingsCard>((s, e) => s.OnShowChevronChanged(e));
    }

    public SettingsCard()
    {
        Click += OnCardClick;
        UpdateInteractive();
    }

    private void OnCardClick(object? sender, RoutedEventArgs e)
    {
        if (Detail is null) return;
        // Only clicks raised by the row itself toggle expansion. Click bubbles up from
        // embedded buttons and check boxes (header or detail), but those clicks belong
        // to the embedded controls.
        if (!ReferenceEquals(e.Source, this))
        {
            return;
        }

        SetCurrentValue(IsExpandedProperty, !IsExpanded);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_detailHost is { } old)
        {
            old.PointerEntered -= OnDetailPointerEntered;
            old.PointerExited -= OnDetailPointerExited;
            old.RemoveHandler(PointerPressedEvent, OnDetailPointerPressed);
        }

        base.OnApplyTemplate(e);
        _detailHost = e.NameScope.Find(PART_DetailHost) as Control;
        if (_detailHost is { } neu)
        {
            neu.PointerEntered += OnDetailPointerEntered;
            neu.PointerExited += OnDetailPointerExited;
            // Pointer presses inside the detail area end there instead of bubbling to the row
            // button; otherwise controls that do not handle presses themselves (e.g.
            // KeyGestureInput) would trigger the row's press-release cycle and collapse it.
            neu.AddHandler(PointerPressedEvent, OnDetailPointerPressed);
        }
    }

    private void OnDetailPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        // Forward focus to the nearest focusable control at the press position: such controls
        // do not handle presses on their own, and still need to work with keyboard input after
        // bubbling has been intercepted.
        if (e.Source is Visual source && _detailHost is { } host)
        {
            FindFocusableBelow(source, host)?.Focus(NavigationMethod.Pointer);
        }

        e.Handled = true;
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        // The same rule as for the detail area applies to embedded header editors that do
        // not handle presses themselves (e.g. KeyGestureInput in RightContent): forward
        // focus instead of letting the inherited button arm and later click the row.
        if (e.Source is Visual source && !ReferenceEquals(e.Source, this) &&
            FindFocusableBelow(source, this) is { } editor)
        {
            editor.Focus(NavigationMethod.Pointer);
            e.Handled = true;
            return;
        }

        base.OnPointerPressed(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        // Key events from embedded editors (e.g. a TextBox in Detail) route through the
        // row; without this guard Enter/Space would activate the inherited button and
        // collapse the row while the user is editing.
        if (!ReferenceEquals(e.Source, this))
        {
            return;
        }

        base.OnKeyDown(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (!ReferenceEquals(e.Source, this))
        {
            return;
        }

        base.OnKeyUp(e);
    }

    /// <summary>
    /// Finds the nearest focusable <see cref="InputElement"/> at or above <paramref name="source"/>,
    /// stopping below <paramref name="boundary"/> (exclusive).
    /// </summary>
    private static InputElement? FindFocusableBelow(Visual source, Visual boundary)
    {
        return source.GetSelfAndVisualAncestors()
            .OfType<InputElement>()
            .TakeWhile(i => !ReferenceEquals(i, boundary))
            .FirstOrDefault(i => i.Focusable);
    }

    private void OnDetailPointerEntered(object? sender, PointerEventArgs e)
        => PseudoClasses.Set(PC_OverDetail, true);

    private void OnDetailPointerExited(object? sender, PointerEventArgs e)
        => PseudoClasses.Set(PC_OverDetail, false);

    private void OnDetailChanged(AvaloniaPropertyChangedEventArgs e)
    {
        // SetCurrentValue keeps a two-way binding on IsExpanded alive.
        if (e.NewValue is null) SetCurrentValue(IsExpandedProperty, false);
        PseudoClasses.Set(PC_HasDetail, e.NewValue is not null);
        UpdateInteractive();
    }

    private void OnIsExpandedChanged(AvaloniaPropertyChangedEventArgs e)
    {
        PseudoClasses.Set(PC_Expanded, IsExpanded);
        // Once collapsed the detail is no longer hoverable; a stale :over-detail would
        // suppress the row highlight on the next hover of the row header.
        if (!IsExpanded) PseudoClasses.Set(PC_OverDetail, false);
    }

    private void OnCommandChanged(AvaloniaPropertyChangedEventArgs e) => UpdateInteractive();

    private void OnShowChevronChanged(AvaloniaPropertyChangedEventArgs e) => UpdateInteractive();

    /// <summary>
    /// Only interactive rows (expandable or navigable) get hover/press feedback; plain rows
    /// and rows whose right side hosts an input control stay quiet, avoiding the impression
    /// that the whole row is clickable. Rows stay focusable either way.
    /// </summary>
    private void UpdateInteractive()
    {
        var interactive = Detail is not null || Command is not null || ShowChevron;
        PseudoClasses.Set(PC_Interactive, interactive);
    }
}
