using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace Ursa.Controls;

[TemplatePart(PART_CloseButton, typeof(Button))]
public partial class ClosableTag : ContentControl
{
    public const string PART_CloseButton = "PART_CloseButton";
}