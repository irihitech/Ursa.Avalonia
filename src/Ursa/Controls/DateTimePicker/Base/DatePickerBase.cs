using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Irihi.Avalonia.Shared.Common;
using Irihi.Avalonia.Shared.Contracts;

namespace Ursa.Controls;

[TemplatePart(PART_Popup, typeof(Popup))]
[TemplatePart(PART_TextBox, typeof(TextBox))]
[TemplatePart(PART_Calendar, typeof(DatePickerCalendarView))]
[PseudoClasses(PseudoClassName.PC_Empty)]
public abstract partial class DatePickerBase: TemplatedControl, IInnerContentControl, IPopupInnerContent, IClearControl
{
    public const string PART_Popup = "PART_Popup";
    public const string PART_TextBox = "PART_TextBox";
    public const string PART_Calendar = "PART_Calendar";

    protected const string DEFAULT_DATE_DISPLAY_FORMAT = "yyyy-MM-dd";

    public abstract void Clear();
    public abstract void Confirm();
    public abstract void Dismiss();
}
