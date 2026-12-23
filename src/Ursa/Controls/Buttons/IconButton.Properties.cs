using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Ursa.Common;

namespace Ursa.Controls;

public partial class IconButton
{
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<IconButton, object?>(nameof(Icon));

    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public static object? GetIcon(ContentControl o) => o.GetValue(IconProperty);

    public static void SetIcon(ContentControl o, object? value) => o.SetValue(IconProperty, value);

    public static readonly StyledProperty<IDataTemplate?> IconTemplateProperty =
        AvaloniaProperty.Register<IconButton, IDataTemplate?>(nameof(IconTemplate));

    public IDataTemplate? IconTemplate
    {
        get => GetValue(IconTemplateProperty);
        set => SetValue(IconTemplateProperty, value);
    }

    public static IDataTemplate? GetIconTemplate(ContentControl o) => o.GetValue(IconTemplateProperty);

    public static void SetIconTemplate(ContentControl o, IDataTemplate? value) =>
        o.SetValue(IconTemplateProperty, value);

    public static readonly StyledProperty<bool> IsLoadingProperty =
        AvaloniaProperty.Register<IconButton, bool>(nameof(IsLoading));

    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    public static bool GetIsLoading(ContentControl o) => o.GetValue(IsLoadingProperty);

    public static void SetIsLoading(ContentControl o, bool value) => o.SetValue(IsLoadingProperty, value);

    public static readonly StyledProperty<Position> IconPlacementProperty =
        AvaloniaProperty.Register<IconButton, Position>(
            nameof(IconPlacement),
            defaultValue: Position.Left);

    public Position IconPlacement
    {
        get => GetValue(IconPlacementProperty);
        set => SetValue(IconPlacementProperty, value);
    }

    public static Position GetIconPlacement(ContentControl o) => o.GetValue(IconPlacementProperty);

    public static void SetIconPlacement(ContentControl o, Position value) => o.SetValue(IconPlacementProperty, value);
}
