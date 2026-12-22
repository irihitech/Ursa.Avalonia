using Avalonia;

namespace Ursa.Controls;

public partial class ClassSelectorItem
{
    private object? _displayContent;

    public static readonly StyledProperty<string?> ClassNameProperty =
        AvaloniaProperty.Register<ClassSelectorItem, string?>(nameof(ClassName));

    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<ClassSelectorItem, bool>(nameof(IsSelected));

    public static readonly DirectProperty<ClassSelectorItem, object?> DisplayContentProperty =
        AvaloniaProperty.RegisterDirect<ClassSelectorItem, object?>(
            nameof(DisplayContent),
            item => item.DisplayContent);

    public string? ClassName
    {
        get => GetValue(ClassNameProperty);
        set => SetValue(ClassNameProperty, value);
    }

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    public object? DisplayContent
    {
        get => _displayContent;
        private set => SetAndRaise(DisplayContentProperty, ref _displayContent, value);
    }
}
