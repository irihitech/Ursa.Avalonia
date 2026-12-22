using System.Windows.Input;
using Avalonia;
using Avalonia.Data;

namespace Ursa.Controls;

public partial class PathPicker
{

    public static readonly StyledProperty<string> SuggestedStartPathProperty =
        AvaloniaProperty.Register<PathPicker, string>(
            nameof(SuggestedStartPath), string.Empty);

    public static readonly StyledProperty<UsePickerTypes> UsePickerTypeProperty =
        AvaloniaProperty.Register<PathPicker, UsePickerTypes>(
            nameof(UsePickerType));

    public static readonly StyledProperty<string> SuggestedFileNameProperty =
        AvaloniaProperty.Register<PathPicker, string>(
            nameof(SuggestedFileName), string.Empty);

    public static readonly StyledProperty<string> FileFilterProperty = AvaloniaProperty.Register<PathPicker, string>(
        nameof(FileFilter), string.Empty);

    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<PathPicker, string>(
        nameof(Title), string.Empty);

    public static readonly StyledProperty<object?> ButtonContentProperty =
        AvaloniaProperty.Register<PathPicker, object?>(nameof(ButtonContent));

    public static readonly StyledProperty<string> DefaultFileExtensionProperty =
        AvaloniaProperty.Register<PathPicker, string>(
            nameof(DefaultFileExtension), string.Empty);

    public static readonly DirectProperty<PathPicker, IReadOnlyList<string>> SelectedPathsProperty =
        AvaloniaProperty.RegisterDirect<PathPicker, IReadOnlyList<string>>(
            nameof(SelectedPaths), o => o.SelectedPaths, (o, v) => o.SelectedPaths = v);

    public static readonly StyledProperty<ICommand?> CommandProperty = AvaloniaProperty.Register<PathPicker, ICommand?>(
        nameof(Command));

    public static readonly StyledProperty<bool> AllowMultipleProperty = AvaloniaProperty.Register<PathPicker, bool>(
        nameof(AllowMultiple));

    public static readonly StyledProperty<string?> SelectedPathsTextProperty =
        AvaloniaProperty.Register<PathPicker, string?>(
            nameof(SelectedPathsText), defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> IsOmitCommandOnCancelProperty =
        AvaloniaProperty.Register<PathPicker, bool>(
            nameof(IsOmitCommandOnCancel));

    public static readonly StyledProperty<bool> IsClearSelectionOnCancelProperty =
        AvaloniaProperty.Register<PathPicker, bool>(
            nameof(IsClearSelectionOnCancel));

    public bool IsClearSelectionOnCancel
    {
        get => GetValue(IsClearSelectionOnCancelProperty);
        set => SetValue(IsClearSelectionOnCancelProperty, value);
    }

    public bool IsOmitCommandOnCancel
    {
        get => GetValue(IsOmitCommandOnCancelProperty);
        set => SetValue(IsOmitCommandOnCancelProperty, value);
    }

    public string? SelectedPathsText
    {
        get => GetValue(SelectedPathsTextProperty);
        set => SetValue(SelectedPathsTextProperty, value);
    }

    public bool AllowMultiple
    {
        get => GetValue(AllowMultipleProperty);
        set => SetValue(AllowMultipleProperty, value);
    }

    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public IReadOnlyList<string> SelectedPaths
    {
        get;
        private set => SetAndRaise(SelectedPathsProperty, ref field, value);
    } = [];

    public string SuggestedFileName
    {
        get => GetValue(SuggestedFileNameProperty);
        set => SetValue(SuggestedFileNameProperty, value);
    }

    public string DefaultFileExtension
    {
        get => GetValue(DefaultFileExtensionProperty);
        set => SetValue(DefaultFileExtensionProperty, value);
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public object? ButtonContent
    {
        get => GetValue(ButtonContentProperty);
        set => SetValue(ButtonContentProperty, value);
    }

    public string FileFilter
    {
        get => GetValue(FileFilterProperty);
        set => SetValue(FileFilterProperty, value);
    }

    public UsePickerTypes UsePickerType
    {
        get => GetValue(UsePickerTypeProperty);
        set => SetValue(UsePickerTypeProperty, value);
    }

    public string SuggestedStartPath
    {
        get => GetValue(SuggestedStartPathProperty);
        set => SetValue(SuggestedStartPathProperty, value);
    }
}
