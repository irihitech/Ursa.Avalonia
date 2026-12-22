using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace Ursa.Controls;

[PseudoClasses(PC_Left, PC_Right, PC_Selected)]
public partial class PaginationButton: RepeatButton
{
    public const string PC_Left = ":left";
    public const string PC_Right = ":right";
    public const string PC_Selected = ":selected";
    internal bool IsFastForward { get; private set; }
    internal bool IsFastBackward { get; private set; }
    
    internal void SetStatus(int page, bool isSelected, bool isLeft, bool isRight)
    {
        PseudoClasses.Set(PC_Selected, isSelected);
        PseudoClasses.Set(PC_Left, isLeft);
        PseudoClasses.Set(PC_Right, isRight);
        IsFastForward = isLeft;
        IsFastBackward = isRight;
        SetCurrentValue(PageProperty, page);
    }

    internal void SetSelected(bool isSelected)
    {
        PseudoClasses.Set(PC_Selected, isSelected);
    }
}
