using Avalonia;

namespace Ursa.Controls;

public partial class Skeleton
{
    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<Skeleton, bool>(nameof(IsActive));
    public bool IsActive
    {
        get { return GetValue(IsActiveProperty); }
        set { SetValue(IsActiveProperty, value); }
    }

    public static readonly StyledProperty<bool> IsLoadingProperty =
        AvaloniaProperty.Register<Skeleton, bool>(nameof(IsLoading));

    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }
}
