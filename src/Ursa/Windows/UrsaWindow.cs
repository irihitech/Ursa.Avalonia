using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;

namespace Ursa.Controls;

/// <summary>
///     Ursa Window is an advanced Window control that provides a lot of features and customization options.
/// </summary>
public partial class UrsaWindow : Window
{
    public const string KEY_URSAWINDOW_DRAWN_DECORATIONS = "KEY_URSAWINDOW_DRAWN_DECORATIONS";
    /// <summary>
    /// The name of the dialog host part in the control template.
    /// </summary>
    public const string PART_DialogHost = "PART_DialogHost";

    private bool _canClose;
    
    /// <summary>
    /// Gets the style key override for the control.
    /// </summary>
    protected override Type StyleKeyOverride => typeof(UrsaWindow);

    private TitleBar? _titleBar;
    private OverlayDialogHost? _dialogHost;
    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _dialogHost = e.NameScope.Find<OverlayDialogHost>(PART_DialogHost);
        if (_dialogHost is not null) LogicalChildren.Add(_dialogHost);
        _titleBar = e.NameScope.Find<TitleBar>("PART_TitleBar");
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        var decorations = this.GetLogicalDescendants().OfType<WindowDrawnDecorations>().FirstOrDefault();
        var buttons = decorations?.GetLogicalDescendants().OfType<Button>().ToList();
        Button? maxX = null;
        if (buttons is { Count: > 0 })
        {
            maxX = buttons.MaxBy(a => a.Bounds.X);
        }
        var marginRight = maxX?.Bounds.Right;
        var height = decorations?.TitleBarHeight;
        if (marginRight is not null && _titleBar is not null)
        {
            _titleBar.Margin = new Thickness(_titleBar.Margin.Left, _titleBar.Margin.Top, marginRight.Value,
                _titleBar.Margin.Bottom);
            _titleBar.MinHeight = height ?? 0;
        }
    }

    /// <summary>
    /// Determines whether the window can close.
    /// </summary>
    /// <returns>A task that resolves to true if the window can close; otherwise, false.</returns>
    protected virtual async Task<bool> CanClose()
    {
        return await Task.FromResult(true);
    }

    /// <summary>
    /// Handles the window closing event and determines whether the window should close.
    /// </summary>
    /// <param name="e">The event arguments for the closing event.</param>
    protected override async void OnClosing(WindowClosingEventArgs e)
    {
        VerifyAccess();
        if (!_canClose)
        {
            e.Cancel = true;
            _canClose = await CanClose();
            if (_canClose)
            {
                Close();
                return;
            }
        }
        base.OnClosing(e);
    }
}
