using Avalonia;
using Avalonia.Controls.Templates;

namespace Ursa.Controls;

public partial class SettingsCardGroup
{
    /// <summary>
    /// Defines the <see cref="Description"/> styled property.
    /// </summary>
    public static readonly StyledProperty<object?> DescriptionProperty =
        AvaloniaProperty.Register<SettingsCardGroup, object?>(nameof(Description));

    /// <summary>
    /// Gets or sets the group description, shown between the header and the card in a muted color.
    /// </summary>
    public object? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="DescriptionTemplate"/> styled property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> DescriptionTemplateProperty =
        AvaloniaProperty.Register<SettingsCardGroup, IDataTemplate?>(nameof(DescriptionTemplate));

    /// <summary>
    /// Gets or sets the template used to render <see cref="Description"/>.
    /// </summary>
    public IDataTemplate? DescriptionTemplate
    {
        get => GetValue(DescriptionTemplateProperty);
        set => SetValue(DescriptionTemplateProperty, value);
    }
}
