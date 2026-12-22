using Avalonia;

namespace Ursa.Controls;

public partial class ClassSelectorItem
{
    public static readonly StyledProperty<string?> ClassNameProperty =
        AvaloniaProperty.Register<ClassSelectorItem, string?>(nameof(ClassName));

    public string? ClassName
    {
        get => GetValue(ClassNameProperty);
        set => SetValue(ClassNameProperty, value);
    }

    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<ClassSelectorItem, bool>(nameof(IsSelected));

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    public static readonly DirectProperty<ClassSelectorItem, object?> DisplayContentProperty =
        AvaloniaProperty.RegisterDirect<ClassSelectorItem, object?>(
            nameof(DisplayContent),
            item => item.DisplayContent);

    private object? _displayContent;

    public object? DisplayContent
    {
        get => _displayContent;
        private set => SetAndRaise(DisplayContentProperty, ref _displayContent, value);
    }
}
