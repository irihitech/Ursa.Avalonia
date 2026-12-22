using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Ursa.Controls;

/// <summary>
///     Represents a custom content control with additional properties for managing a title bar and related content.
///     This control can be used as the top level container for platforms without windowing toplevel support.
/// </summary>
public partial class UrsaView : ContentControl
{
    /// <summary>
    ///     The name of the dialog host part in the control template.
    /// </summary>
    public const string PART_DialogHost = "PART_DialogHost";

    /// <summary>
    ///     Applies the control template and initializes the dialog host if present.
    /// </summary>
    /// <param name="e">The event arguments containing the template information.</param>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        var host = e.NameScope.Find<OverlayDialogHost>(PART_DialogHost);
        if (host is not null) LogicalChildren.Add(host);
    }
}