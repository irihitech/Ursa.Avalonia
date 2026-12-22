using Avalonia;
using Avalonia.Controls;

namespace Ursa.Controls;

public partial class ElasticWrapPanel
{
    /// <summary>
    /// Ends the line with this child at the right edge in horizontal layout or the bottom edge in vertical
    /// layout.
    /// </summary>
    public static readonly AttachedProperty<bool> FixToRBProperty =
        AvaloniaProperty.RegisterAttached<ElasticWrapPanel, Control, bool>("FixToRB");

    public static bool GetIsFixToRB(Control element)
    {
        _ = element ?? throw new ArgumentNullException(nameof(element));
        return element.GetValue(FixToRBProperty);
    }

    public static void SetFixToRB(Control element, bool value)
    {
        _ = element ?? throw new ArgumentNullException(nameof(element));
        element.SetValue(FixToRBProperty, value);
    }

    public static readonly StyledProperty<bool> IsFillHorizontalProperty =
        AvaloniaProperty.Register<ElasticWrapPanel, bool>(nameof(IsFillHorizontal));

    public bool IsFillHorizontal
    {
        get => GetValue(IsFillHorizontalProperty);
        set => SetValue(IsFillHorizontalProperty, value);
    }

    public static readonly StyledProperty<bool> IsFillVerticalProperty =
        AvaloniaProperty.Register<ElasticWrapPanel, bool>(nameof(IsFillVertical));

    public bool IsFillVertical
    {
        get => GetValue(IsFillVerticalProperty);
        set => SetValue(IsFillVerticalProperty, value);
    }

    public static readonly DirectProperty<ElasticWrapPanel, int> LineCountProperty =
        AvaloniaProperty.RegisterDirect<ElasticWrapPanel, int>(
            nameof(LineCount),
            o => o.LineCount);

    public int LineCount
    {
        get;
        private set => SetAndRaise(LineCountProperty, ref field, value);
    }
}
