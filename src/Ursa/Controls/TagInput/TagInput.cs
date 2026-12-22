using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Irihi.Avalonia.Shared.Common;
using Irihi.Avalonia.Shared.Helpers;

namespace Ursa.Controls;

[TemplatePart(PART_ItemsControl, typeof(ItemsControl))]
[TemplatePart(PART_Placeholder, typeof(Visual))]
[PseudoClasses(PseudoClassName.PC_Empty)]
public partial class TagInput : TemplatedControl
{
    public const string PART_ItemsControl = "PART_ItemsControl";
    public const string PART_Placeholder = "PART_Placeholder";

    private ItemsControl? _itemsControl;
    private TextPresenter? _presenter;
    private IDisposable? _tagsSubscription;

    internal TextBox? InputTextBox;

    public TagInput()
    {
        SetCurrentValue(TagsProperty, new ObservableCollection<string>());
    }

    private void OnTextBox_LostFocus(object? sender, RoutedEventArgs e)
    {
        switch (LostFocusBehavior)
        {
            case LostFocusBehavior.Add:
                AddTags(InputTextBox?.Text);
                break;
            case LostFocusBehavior.Clear:
                if (InputTextBox is not null) InputTextBox.Text = string.Empty;
                break;
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TagsProperty)
        {
            _tagsSubscription?.Dispose();
            _tagsSubscription = null;
            if (Tags is INotifyCollectionChanged observable)
            {
                _tagsSubscription = observable.GetWeakCollectionChangedObservable().Subscribe(_ => CheckEmpty());
            }

            CheckEmpty();
        }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _itemsControl = e.NameScope.Find<ItemsControl>(PART_ItemsControl);
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        InputTextBox = (_itemsControl?.ItemsPanelRoot as WrapPanelWithTrailingItem)?.TrailingItem as TextBox;
        if (InputTextBox is null) return;

        InputTextBox.AddHandler(KeyDownEvent, OnTextBoxKeyDown, RoutingStrategies.Tunnel);
        InputTextBox.AddHandler(LostFocusEvent, OnTextBox_LostFocus, RoutingStrategies.Bubble);

        InputTextBox[~AcceptsReturnProperty] = this[~AcceptsReturnProperty];
        InputTextBox.GetObservable(TextBox.TextProperty).Subscribe(_ => CheckEmpty());

        _presenter = InputTextBox.GetTemplateDescendants().OfType<TextPresenter>().FirstOrDefault();
        _presenter?.GetObservable(TextPresenter.PreeditTextProperty).Subscribe(_ => CheckEmpty());
    }

    private void CheckEmpty()
    {
        if (string.IsNullOrWhiteSpace(_presenter?.PreeditText) && string.IsNullOrEmpty(InputTextBox?.Text) &&
            (Tags is null || Tags.Count == 0))
            PseudoClasses.Set(PseudoClassName.PC_Empty, true);
        else
            PseudoClasses.Set(PseudoClassName.PC_Empty, false);
    }

    private void OnTextBoxKeyDown(object? sender, KeyEventArgs args)
    {
        if (!AcceptsReturn && args.Key == Key.Enter)
        {
            AddTags(InputTextBox?.Text);
        }
        else if (AcceptsReturn && args.Key == Key.Enter)
        {
            var texts = InputTextBox?.Text?.Split(["\r", "\n"], StringSplitOptions.RemoveEmptyEntries) ?? [];
            foreach (var text in texts)
            {
                AddTags(text);
            }

            args.Handled = true;
        }
        else if (args.Key == Key.Delete || args.Key == Key.Back)
        {
            if (string.IsNullOrEmpty(InputTextBox?.Text))
            {
                if (Tags is null || Tags.Count == 0) return;
                Tags.RemoveAt(Tags.Count - 1);
            }
        }
    }

    private void AddTags(string? text)
    {
        if (!(text?.Length > 0)) return;
        if (Tags is null) return;
        if (Tags.Count >= MaxCount) return;
        string[] values;
        if (!string.IsNullOrEmpty(Separator))
        {
            values = text.Split([Separator], StringSplitOptions.RemoveEmptyEntries);
        }
        else
        {
            values = [text];
        }

        if (!AllowDuplicates)
            values = values.Distinct().Except(Tags).ToArray();

        foreach (var value in values) Tags.Add(value);
        InputTextBox?.Clear();
    }

    public void Close(object o)
    {
        if (o is not ClosableTag presenter) return;
        if (Tags is null) return;
        var index = _itemsControl?.IndexFromContainer(presenter);
        if (index is >= 0 && index < Tags.Count)
            Tags.RemoveAt(index.Value);
    }
}
