using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using Avalonia;
using Avalonia.Controls.Templates;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Metadata;

namespace Ursa.Controls;

public partial class MultiAutoCompleteBox
{
    public static readonly StyledProperty<int> CaretIndexProperty =
        TextBox.CaretIndexProperty.AddOwner<MultiAutoCompleteBox>(
            new(
                defaultValue: 0,
                defaultBindingMode: BindingMode.TwoWay));

    public int CaretIndex
    {
        get => GetValue(CaretIndexProperty);
        set => SetValue(CaretIndexProperty, value);
    }

    [SuppressMessage(
        "AvaloniaProperty",
        "AVP1013",
        Justification = "Obsolete property alias for backward compatibility.")]
    public static readonly StyledProperty<string?> PlaceholderTextProperty =
        TextBox.PlaceholderTextProperty.AddOwner<MultiAutoCompleteBox>();

    public string? PlaceholderText
    {
        get => GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    public static readonly StyledProperty<IBrush?> PlaceholderForegroundProperty =
        TextBox.PlaceholderForegroundProperty.AddOwner<MultiAutoCompleteBox>();

    public IBrush? PlaceholderForeground
    {
        get => GetValue(PlaceholderForegroundProperty);
        set => SetValue(PlaceholderForegroundProperty, value);
    }

    [Obsolete("Use PlaceholderTextProperty instead.")]
    public static readonly StyledProperty<string?> WatermarkProperty =
        PlaceholderTextProperty;

    [Obsolete("Use PlaceholderText instead.")]
    [SuppressMessage(
        "AvaloniaProperty",
        "AVP1012",
        Justification = "Obsolete property alias for backward compatibility.")]
    public string? Watermark
    {
        get => PlaceholderText;
        set => PlaceholderText = value;
    }

    public static readonly StyledProperty<int> MinimumPrefixLengthProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, int>(
            nameof(MinimumPrefixLength),
            validate: IsValidMinimumPrefixLength);

    /// <summary>
    /// Minimum input length for automatic suggestions. Use 0 to allow empty input or -1 to disable
    /// automatic suggestions.
    /// </summary>
    public int MinimumPrefixLength
    {
        get => GetValue(MinimumPrefixLengthProperty);
        set => SetValue(MinimumPrefixLengthProperty, value);
    }

    public static readonly StyledProperty<TimeSpan> MinimumPopulateDelayProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, TimeSpan>(
            nameof(MinimumPopulateDelay),
            TimeSpan.Zero,
            validate: IsValidMinimumPopulateDelay);

    /// <summary>Delay after typing before suggestions are loaded. Must be nonnegative.</summary>
    public TimeSpan MinimumPopulateDelay
    {
        get => GetValue(MinimumPopulateDelayProperty);
        set => SetValue(MinimumPopulateDelayProperty, value);
    }

    public static readonly StyledProperty<double> MaxDropDownHeightProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, double>(
            nameof(MaxDropDownHeight),
            double.PositiveInfinity,
            validate: IsValidMaxDropDownHeight);

    /// <summary>Maximum drop-down height. Use <see cref="double.PositiveInfinity"/> for no limit.</summary>
    public double MaxDropDownHeight
    {
        get => GetValue(MaxDropDownHeightProperty);
        set => SetValue(MaxDropDownHeightProperty, value);
    }

    public static readonly StyledProperty<bool> IsTextCompletionEnabledProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, bool>(nameof(IsTextCompletionEnabled));

    /// <summary>Completes the input with the first matching suggestion.</summary>
    public bool IsTextCompletionEnabled
    {
        get => GetValue(IsTextCompletionEnabledProperty);
        set => SetValue(IsTextCompletionEnabledProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate> ItemTemplateProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, IDataTemplate>(nameof(ItemTemplate));

    /// <summary>
    /// Template for suggestions in the drop-down. Use <see cref="SelectedItemTemplate"/> for selected
    /// items.
    /// </summary>
    public IDataTemplate ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    public static readonly StyledProperty<bool> IsDropDownOpenProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, bool>(nameof(IsDropDownOpen));

    public bool IsDropDownOpen
    {
        get => GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    public static readonly StyledProperty<string?> TextProperty =
        TextBlock.TextProperty.AddOwner<MultiAutoCompleteBox>(
            new(
                string.Empty,
                defaultBindingMode: BindingMode.TwoWay,
                enableDataValidation: true));

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public static readonly DirectProperty<MultiAutoCompleteBox, string?> SearchTextProperty =
        AvaloniaProperty.RegisterDirect<MultiAutoCompleteBox, string?>(
            nameof(SearchText),
            o => o.SearchText,
            unsetValue: string.Empty);

    /// <summary>Input used for filtering before text completion.</summary>
    public string? SearchText
    {
        get;
        private set
        {
            try
            {
                _allowWrite = true;
                SetAndRaise(SearchTextProperty, ref field, value);
            }
            finally
            {
                _allowWrite = false;
            }
        }
    } = string.Empty;

    public static readonly StyledProperty<AutoCompleteFilterMode> FilterModeProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, AutoCompleteFilterMode>(
            nameof(FilterMode),
            defaultValue: AutoCompleteFilterMode.StartsWith,
            validate: IsValidFilterMode);

    /// <summary>Changing the filter mode replaces <see cref="TextFilter"/>.</summary>
    public AutoCompleteFilterMode FilterMode
    {
        get => GetValue(FilterModeProperty);
        set => SetValue(FilterModeProperty, value);
    }

    public static readonly StyledProperty<AutoCompleteFilterPredicate<object?>?> ItemFilterProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, AutoCompleteFilterPredicate<object?>?>(nameof(ItemFilter));

    /// <summary>
    /// Filters the original items. Setting a predicate selects custom filtering and clears
    /// <see cref="TextFilter"/>. Clearing it disables filtering.
    /// </summary>
    public AutoCompleteFilterPredicate<object?>? ItemFilter
    {
        get => GetValue(ItemFilterProperty);
        set => SetValue(ItemFilterProperty, value);
    }

    public static readonly StyledProperty<AutoCompleteFilterPredicate<string?>?> TextFilterProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, AutoCompleteFilterPredicate<string?>?>(
            nameof(TextFilter),
            defaultValue: AutoCompleteSearch.GetFilter(AutoCompleteFilterMode.StartsWith));

    /// <summary>Filters the display text of each item. Takes precedence over <see cref="ItemFilter"/>.</summary>
    public AutoCompleteFilterPredicate<string?>? TextFilter
    {
        get => GetValue(TextFilterProperty);
        set => SetValue(TextFilterProperty, value);
    }

    public static readonly StyledProperty<AutoCompleteSelector<object>?> ItemSelectorProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, AutoCompleteSelector<object>?>(nameof(ItemSelector));

    public AutoCompleteSelector<object>? ItemSelector
    {
        get => GetValue(ItemSelectorProperty);
        set => SetValue(ItemSelectorProperty, value);
    }

    public static readonly StyledProperty<AutoCompleteSelector<string?>?> TextSelectorProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, AutoCompleteSelector<string?>?>(nameof(TextSelector));

    public AutoCompleteSelector<string?>? TextSelector
    {
        get => GetValue(TextSelectorProperty);
        set => SetValue(TextSelectorProperty, value);
    }

    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, IEnumerable?>(nameof(ItemsSource));

    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public static readonly StyledProperty<Func<string?, CancellationToken, Task<IEnumerable<object>>>?> AsyncPopulatorProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, Func<string?, CancellationToken, Task<IEnumerable<object>>>?>(
            nameof(AsyncPopulator));

    /// <summary>
    /// Loads suggestions for the search text. Honor the cancellation token when a newer search starts.
    /// </summary>
    public Func<string?, CancellationToken, Task<IEnumerable<object>>>? AsyncPopulator
    {
        get => GetValue(AsyncPopulatorProperty);
        set => SetValue(AsyncPopulatorProperty, value);
    }

    public static readonly StyledProperty<int> MaxLengthProperty =
        TextBox.MaxLengthProperty.AddOwner<MultiAutoCompleteBox>();

    /// <summary>Limits typed input. Programmatic changes to <see cref="Text"/> are unrestricted.</summary>
    public int MaxLength
    {
        get => GetValue(MaxLengthProperty);
        set => SetValue(MaxLengthProperty, value);
    }

    public static readonly StyledProperty<object?> InnerLeftContentProperty =
        TextBox.InnerLeftContentProperty.AddOwner<MultiAutoCompleteBox>();

    public object? InnerLeftContent
    {
        get => GetValue(InnerLeftContentProperty);
        set => SetValue(InnerLeftContentProperty, value);
    }

    public static readonly StyledProperty<object?> InnerRightContentProperty =
        TextBox.InnerRightContentProperty.AddOwner<MultiAutoCompleteBox>();

    public object? InnerRightContent
    {
        get => GetValue(InnerRightContentProperty);
        set => SetValue(InnerRightContentProperty, value);
    }

    public static readonly StyledProperty<IList?> SelectedItemsProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, IList?>(nameof(SelectedItems));

    /// <summary>
    /// Supply a mutable list to store selections. Use an observable collection to reflect external changes.
    /// </summary>
    public IList? SelectedItems
    {
        get => GetValue(SelectedItemsProperty);
        set => SetValue(SelectedItemsProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate?> SelectedItemTemplateProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, IDataTemplate?>(nameof(SelectedItemTemplate));

    [InheritDataTypeFromItems(nameof(SelectedItems))]
    public IDataTemplate? SelectedItemTemplate
    {
        get => GetValue(SelectedItemTemplateProperty);
        set => SetValue(SelectedItemTemplateProperty, value);
    }

    public static readonly StyledProperty<object?> PopupInnerTopContentProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, object?>(nameof(PopupInnerTopContent));

    public object? PopupInnerTopContent
    {
        get => GetValue(PopupInnerTopContentProperty);
        set => SetValue(PopupInnerTopContentProperty, value);
    }

    public static readonly StyledProperty<object?> PopupInnerBottomContentProperty =
        AvaloniaProperty.Register<MultiAutoCompleteBox, object?>(nameof(PopupInnerBottomContent));

    public object? PopupInnerBottomContent
    {
        get => GetValue(PopupInnerBottomContentProperty);
        set => SetValue(PopupInnerBottomContentProperty, value);
    }

    /// <summary>
    /// Extracts display text from each item and supplies the default <see cref="ItemTemplate"/>.
    /// </summary>
    [AssignBinding]
    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public BindingBase? ValueMemberBinding
    {
        get => _valueBindingEvaluator?.ValueBinding;
        set
        {
            if (ValueMemberBinding != value)
            {
                _valueBindingEvaluator = new BindingEvaluator<string>(value);
                OnValueMemberBindingChanged(value);
            }
        }
    }

    public partial class BindingEvaluator<T>
    {
        [SuppressMessage(
            "AvaloniaProperty",
            "AVP1002:AvaloniaProperty objects should not be owned by a generic type",
            Justification = "This property is not supposed to be used from XAML.")]
        public static readonly StyledProperty<T> ValueProperty =
            AvaloniaProperty.Register<BindingEvaluator<T>, T>(nameof(Value));

        public T Value
        {
            get => GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }
    }
}
