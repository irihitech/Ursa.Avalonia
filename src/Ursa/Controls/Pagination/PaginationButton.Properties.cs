using Avalonia;

namespace Ursa.Controls;

public partial class PaginationButton
{
    public static readonly StyledProperty<int> PageProperty = AvaloniaProperty.Register<PaginationButton, int>(
        nameof(Page));

    public int Page
    {
        get => GetValue(PageProperty);
        set => SetValue(PageProperty, value);
    }
}
