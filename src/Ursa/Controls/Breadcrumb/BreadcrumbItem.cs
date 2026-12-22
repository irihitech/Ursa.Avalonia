using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Input;

namespace Ursa.Controls;

[PseudoClasses(PC_Last)]
public partial class BreadcrumbItem : IconButton
{
    public const string PC_Last = ":last";

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        if (!IsReadOnly)
        {
            base.OnPointerReleased(e);
        }
    }

    internal void SetPseudoClassLast(bool isLast)
    {
        PseudoClasses.Set(PC_Last, isLast);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        var parent = this.Parent as Breadcrumb;
        parent?.InvalidateContainers();
    }
}