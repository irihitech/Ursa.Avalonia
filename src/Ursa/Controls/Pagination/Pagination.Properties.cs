using System.Windows.Input;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Data;
using Avalonia.Styling;

namespace Ursa.Controls;

public partial class Pagination
{
    public static readonly StyledProperty<int?> CurrentPageProperty =
        AvaloniaProperty.Register<Pagination, int?>(
            nameof(CurrentPage),
            coerce: CoerceCurrentPage,
            defaultBindingMode: BindingMode.TwoWay);

    public int? CurrentPage
    {
        get => GetValue(CurrentPageProperty);
        set => SetValue(CurrentPageProperty, value);
    }

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<Pagination, ICommand?>(nameof(Command));

    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<Pagination, object?>(nameof(CommandParameter));

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public static readonly StyledProperty<int> TotalCountProperty =
        AvaloniaProperty.Register<Pagination, int>(nameof(TotalCount));

    /// <summary>
    ///     Total count of items.
    /// </summary>
    public int TotalCount
    {
        get => GetValue(TotalCountProperty);
        set => SetValue(TotalCountProperty, value);
    }

    public static readonly StyledProperty<int> PageSizeProperty =
        AvaloniaProperty.Register<Pagination, int>(
            nameof(PageSize),
            10);

    /// <summary>
    ///     Page size.
    /// </summary>
    public int PageSize
    {
        get => GetValue(PageSizeProperty);
        set => SetValue(PageSizeProperty, value);
    }

    public static readonly DirectProperty<Pagination, int> PageCountProperty =
        AvaloniaProperty.RegisterDirect<Pagination, int>(
            nameof(PageCount),
            o => o.PageCount,
            (o, e) => o.PageCount = e);

    /// <summary>
    ///     Page count.
    /// </summary>
    public int PageCount
    {
        get;
        private set => SetAndRaise(PageCountProperty, ref field, value);
    }

    public static readonly StyledProperty<AvaloniaList<int>> PageSizeOptionsProperty =
        AvaloniaProperty.Register<Pagination, AvaloniaList<int>>(nameof(PageSizeOptions));

    public AvaloniaList<int> PageSizeOptions
    {
        get => GetValue(PageSizeOptionsProperty);
        set => SetValue(PageSizeOptionsProperty, value);
    }

    public static readonly StyledProperty<ControlTheme> PageButtonThemeProperty =
        AvaloniaProperty.Register<Pagination, ControlTheme>(nameof(PageButtonTheme));

    public ControlTheme PageButtonTheme
    {
        get => GetValue(PageButtonThemeProperty);
        set => SetValue(PageButtonThemeProperty, value);
    }

    public static readonly StyledProperty<bool> ShowPageSizeSelectorProperty =
        AvaloniaProperty.Register<Pagination, bool>(nameof(ShowPageSizeSelector));

    public bool ShowPageSizeSelector
    {
        get => GetValue(ShowPageSizeSelectorProperty);
        set => SetValue(ShowPageSizeSelectorProperty, value);
    }

    public static readonly StyledProperty<bool> ShowQuickJumpProperty =
        AvaloniaProperty.Register<Pagination, bool>(nameof(ShowQuickJump));

    public bool ShowQuickJump
    {
        get => GetValue(ShowQuickJumpProperty);
        set => SetValue(ShowQuickJumpProperty, value);
    }

    public static readonly StyledProperty<bool> DisplayCurrentPageInQuickJumperProperty =
        AvaloniaProperty.Register<Pagination, bool>(nameof(DisplayCurrentPageInQuickJumper));

    public bool DisplayCurrentPageInQuickJumper
    {
        get => GetValue(DisplayCurrentPageInQuickJumperProperty);
        set => SetValue(DisplayCurrentPageInQuickJumperProperty, value);
    }
}
