using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;

namespace Ursa.Controls;

public partial class PopConfirm
{
    public static readonly StyledProperty<object?> PopupHeaderProperty =
        AvaloniaProperty.Register<PopConfirm, object?>(nameof(PopupHeader));

    public object? PopupHeader
    {
        get => GetValue(PopupHeaderProperty);
        set => SetValue(PopupHeaderProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate?> PopupHeaderTemplateProperty =
        AvaloniaProperty.Register<PopConfirm, IDataTemplate?>(nameof(PopupHeaderTemplate));

    public IDataTemplate? PopupHeaderTemplate
    {
        get => GetValue(PopupHeaderTemplateProperty);
        set => SetValue(PopupHeaderTemplateProperty, value);
    }

    public static readonly StyledProperty<object?> PopupContentProperty =
        AvaloniaProperty.Register<PopConfirm, object?>(nameof(PopupContent));

    public object? PopupContent
    {
        get => GetValue(PopupContentProperty);
        set => SetValue(PopupContentProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate?> PopupContentTemplateProperty =
        AvaloniaProperty.Register<PopConfirm, IDataTemplate?>(nameof(PopupContentTemplate));

    public IDataTemplate? PopupContentTemplate
    {
        get => GetValue(PopupContentTemplateProperty);
        set => SetValue(PopupContentTemplateProperty, value);
    }

    public static readonly StyledProperty<ICommand?> ConfirmCommandProperty =
        AvaloniaProperty.Register<PopConfirm, ICommand?>(nameof(ConfirmCommand));

    public ICommand? ConfirmCommand
    {
        get => GetValue(ConfirmCommandProperty);
        set => SetValue(ConfirmCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand?> CancelCommandProperty =
        AvaloniaProperty.Register<PopConfirm, ICommand?>(nameof(CancelCommand));

    public ICommand? CancelCommand
    {
        get => GetValue(CancelCommandProperty);
        set => SetValue(CancelCommandProperty, value);
    }

    public static readonly StyledProperty<object?> ConfirmCommandParameterProperty =
        AvaloniaProperty.Register<PopConfirm, object?>(nameof(ConfirmCommandParameter));

    public object? ConfirmCommandParameter
    {
        get => GetValue(ConfirmCommandParameterProperty);
        set => SetValue(ConfirmCommandParameterProperty, value);
    }

    public static readonly StyledProperty<object?> CancelCommandParameterProperty =
        AvaloniaProperty.Register<PopConfirm, object?>(nameof(CancelCommandParameter));

    public object? CancelCommandParameter
    {
        get => GetValue(CancelCommandParameterProperty);
        set => SetValue(CancelCommandParameterProperty, value);
    }

    public static readonly StyledProperty<PopConfirmTriggerMode> TriggerModeProperty =
        AvaloniaProperty.Register<PopConfirm, PopConfirmTriggerMode>(
            nameof(TriggerMode),
            PopConfirmTriggerMode.Click);

    public PopConfirmTriggerMode TriggerMode
    {
        get => GetValue(TriggerModeProperty);
        set => SetValue(TriggerModeProperty, value);
    }

    public static readonly StyledProperty<bool> HandleAsyncCommandProperty =
        AvaloniaProperty.Register<PopConfirm, bool>(
            nameof(HandleAsyncCommand),
            true);

    public bool HandleAsyncCommand
    {
        get => GetValue(HandleAsyncCommandProperty);
        set => SetValue(HandleAsyncCommandProperty, value);
    }

    public static readonly StyledProperty<bool> IsDropdownOpenProperty =
        AvaloniaProperty.Register<PopConfirm, bool>(nameof(IsDropdownOpen));

    public bool IsDropdownOpen
    {
        get => GetValue(IsDropdownOpenProperty);
        set => SetValue(IsDropdownOpenProperty, value);
    }

    public static readonly StyledProperty<PlacementMode> PlacementProperty =
        Popup.PlacementProperty.AddOwner<PopConfirm>(
            new StyledPropertyMetadata<PlacementMode>(
                coerce: static (_, value) => value is PlacementMode.Custom ? PlacementMode.Center : value));

    public PlacementMode Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    public static readonly StyledProperty<object?> IconProperty =
        Banner.IconProperty.AddOwner<PopConfirm>();

    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }
}
