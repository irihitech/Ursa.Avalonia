using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;

namespace Ursa.Controls;

public partial class SettingsCard
{
    /// <summary>
    /// Defines the <see cref="Icon"/> styled property.
    /// </summary>
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<SettingsCard, object?>(nameof(Icon));

    /// <summary>
    /// Gets or sets the leading icon of the row. A raw <see cref="Avalonia.Media.Geometry"/>
    /// value is rendered through a PathIcon.
    /// </summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="IconTemplate"/> styled property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> IconTemplateProperty =
        AvaloniaProperty.Register<SettingsCard, IDataTemplate?>(nameof(IconTemplate));

    /// <summary>
    /// Gets or sets the template used to render <see cref="Icon"/>.
    /// </summary>
    public IDataTemplate? IconTemplate
    {
        get => GetValue(IconTemplateProperty);
        set => SetValue(IconTemplateProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="Description"/> styled property.
    /// </summary>
    public static readonly StyledProperty<object?> DescriptionProperty =
        AvaloniaProperty.Register<SettingsCard, object?>(nameof(Description));

    /// <summary>
    /// Gets or sets the secondary text below the title, rendered in a muted color.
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
        AvaloniaProperty.Register<SettingsCard, IDataTemplate?>(nameof(DescriptionTemplate));

    /// <summary>
    /// Gets or sets the template used to render <see cref="Description"/>.
    /// </summary>
    public IDataTemplate? DescriptionTemplate
    {
        get => GetValue(DescriptionTemplateProperty);
        set => SetValue(DescriptionTemplateProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="Note"/> styled property.
    /// </summary>
    public static readonly StyledProperty<object?> NoteProperty =
        AvaloniaProperty.Register<SettingsCard, object?>(nameof(Note));

    /// <summary>
    /// Gets or sets the current value text on the right side (e.g. "Not set", "Shift"),
    /// placed before the action area.
    /// </summary>
    public object? Note
    {
        get => GetValue(NoteProperty);
        set => SetValue(NoteProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="NoteTemplate"/> styled property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> NoteTemplateProperty =
        AvaloniaProperty.Register<SettingsCard, IDataTemplate?>(nameof(NoteTemplate));

    /// <summary>
    /// Gets or sets the template used to render <see cref="Note"/>.
    /// </summary>
    public IDataTemplate? NoteTemplate
    {
        get => GetValue(NoteTemplateProperty);
        set => SetValue(NoteTemplateProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="RightContent"/> styled property.
    /// </summary>
    public static readonly StyledProperty<object?> RightContentProperty =
        AvaloniaProperty.Register<SettingsCard, object?>(nameof(RightContent));

    /// <summary>
    /// Gets or sets the action area on the right side; hosts ToggleSwitch, RadioButton,
    /// NumericUpDown and similar controls.
    /// </summary>
    public object? RightContent
    {
        get => GetValue(RightContentProperty);
        set => SetValue(RightContentProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="RightContentTemplate"/> styled property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> RightContentTemplateProperty =
        AvaloniaProperty.Register<SettingsCard, IDataTemplate?>(nameof(RightContentTemplate));

    /// <summary>
    /// Gets or sets the template used to render <see cref="RightContent"/>.
    /// </summary>
    public IDataTemplate? RightContentTemplate
    {
        get => GetValue(RightContentTemplateProperty);
        set => SetValue(RightContentTemplateProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="Trailing"/> styled property.
    /// </summary>
    public static readonly StyledProperty<object?> TrailingProperty =
        AvaloniaProperty.Register<SettingsCard, object?>(nameof(Trailing));

    /// <summary>
    /// Gets or sets supplementary content next to the title, such as a "modified" badge.
    /// </summary>
    public object? Trailing
    {
        get => GetValue(TrailingProperty);
        set => SetValue(TrailingProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="TrailingTemplate"/> styled property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> TrailingTemplateProperty =
        AvaloniaProperty.Register<SettingsCard, IDataTemplate?>(nameof(TrailingTemplate));

    /// <summary>
    /// Gets or sets the template used to render <see cref="Trailing"/>.
    /// </summary>
    public IDataTemplate? TrailingTemplate
    {
        get => GetValue(TrailingTemplateProperty);
        set => SetValue(TrailingTemplateProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="Detail"/> styled property.
    /// </summary>
    public static readonly StyledProperty<object?> DetailProperty =
        AvaloniaProperty.Register<SettingsCard, object?>(nameof(Detail));

    /// <summary>
    /// Gets or sets the inline detail settings. When not null, the row shows a chevron and
    /// clicking the row expands or collapses the detail area.
    /// </summary>
    public object? Detail
    {
        get => GetValue(DetailProperty);
        set => SetValue(DetailProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="DetailTemplate"/> styled property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> DetailTemplateProperty =
        AvaloniaProperty.Register<SettingsCard, IDataTemplate?>(nameof(DetailTemplate));

    /// <summary>
    /// Gets or sets the template used to render <see cref="Detail"/>.
    /// </summary>
    public IDataTemplate? DetailTemplate
    {
        get => GetValue(DetailTemplateProperty);
        set => SetValue(DetailTemplateProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="ShowChevron"/> styled property.
    /// </summary>
    public static readonly StyledProperty<bool> ShowChevronProperty =
        AvaloniaProperty.Register<SettingsCard, bool>(nameof(ShowChevron));

    /// <summary>
    /// Gets or sets a value indicating whether the trailing chevron is always shown.
    /// Used for navigable rows bound to <see cref="Button.Command"/>; detail rows show
    /// the chevron automatically.
    /// </summary>
    public bool ShowChevron
    {
        get => GetValue(ShowChevronProperty);
        set => SetValue(ShowChevronProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="IsExpanded"/> styled property.
    /// </summary>
    public static readonly StyledProperty<bool> IsExpandedProperty =
        AvaloniaProperty.Register<SettingsCard, bool>(
            nameof(IsExpanded),
            defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    /// Gets or sets a value indicating whether <see cref="Detail"/> is expanded.
    /// Binds two-way.
    /// </summary>
    public bool IsExpanded
    {
        get => GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }
}
