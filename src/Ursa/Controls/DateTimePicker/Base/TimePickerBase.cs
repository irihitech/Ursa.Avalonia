using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Irihi.Avalonia.Shared.Common;
using Irihi.Avalonia.Shared.Contracts;

namespace Ursa.Controls;

[TemplatePart(PART_TextBox, typeof(TextBox))]
[TemplatePart(PART_Popup, typeof(Popup))]
[TemplatePart(PART_Presenter, typeof(TimePickerPresenter))]
[PseudoClasses(PseudoClassName.PC_Empty)]
public abstract partial class TimePickerBase: TemplatedControl, IInnerContentControl, IPopupInnerContent, IClearControl
{
    public const string PART_TextBox = "PART_TextBox";
    public const string PART_Popup = "PART_Popup";
    public const string PART_Presenter = "PART_Presenter";

    protected const string DEFAULT_TIME_DISPLAY_FORMAT = "HH:mm:ss";

    public abstract void Confirm();
    public abstract void Dismiss();
    public abstract void Clear();
}
