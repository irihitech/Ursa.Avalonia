using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Irihi.Avalonia.Shared.Helpers;
using Irihi.Avalonia.Shared.Shapes;
using Ursa.Controls.OverlayShared;

namespace Ursa.Controls;

public partial class OverlayDialogHost: Canvas
{
    private static readonly Animation MaskAppearAnimation;
    private static readonly Animation MaskDisappearAnimation;

    private readonly List<DialogPair> _layers = new List<DialogPair>(10);
    
    private class DialogPair(PureRectangle? mask, OverlayFeedbackElement element, bool modal = true)
    {
        internal readonly PureRectangle? Mask = mask;
        internal readonly OverlayFeedbackElement Element = element;
        internal readonly bool Modal = modal;
        internal bool IsClosing;
    }

    private int _modalCount;
    private bool _isDetaching;
    private bool ShouldAnimateClose => !IsAnimationDisabled && !_isDetaching && this.IsAttachedToVisualTree();

    private DialogPair? FindActiveLayer(OverlayFeedbackElement element) =>
        _layers.FirstOrDefault(a => !a.IsClosing && a.Element == element);

    private void BeginCloseLayer(DialogPair layer)
    {
        layer.IsClosing = true;
        layer.Element.IsHitTestVisible = false;
        if (layer.Mask is { } mask)
        {
            mask.IsHitTestVisible = false;
            mask.RemoveHandler(PointerReleasedEvent, ClickMaskToCloseDialog);
            mask.RemoveHandler(PointerPressedEvent, DragMaskToMoveWindow);
        }
        if (layer.Modal)
        {
            _modalCount--;
            SetCurrentValue(IsInModalStatusProperty, _modalCount > 0);
        }
    }

    private void CompleteCloseLayer(DialogPair layer)
    {
        if (!_layers.Remove(layer)) return;
        if (layer.Element.Parent == this) Children.Remove(layer.Element);
        if (layer.Mask is not null) Children.Remove(layer.Mask);
        ResetZIndices();
    }

    public static readonly AttachedProperty<bool> IsModalStatusScopeProperty =
        AvaloniaProperty.RegisterAttached<OverlayDialogHost, Control, bool>("IsModalStatusScope");

    public static void SetIsModalStatusScope(Control obj, bool value) => obj.SetValue(IsModalStatusScopeProperty, value);
    internal static bool GetIsModalStatusScope(Control obj) => obj.GetValue(IsModalStatusScopeProperty);

    public static readonly AttachedProperty<bool> IsInModalStatusProperty =
        AvaloniaProperty.RegisterAttached<OverlayDialogHost, Control, bool>(nameof(IsInModalStatus));

    internal static void SetIsInModalStatus(Control obj, bool value) => obj.SetValue(IsInModalStatusProperty, value);
    public static bool GetIsInModalStatus(Control obj) => obj.GetValue(IsInModalStatusProperty);

    public static readonly StyledProperty<bool> IsModalStatusReporterProperty = AvaloniaProperty.Register<OverlayDialogHost, bool>(
        nameof(IsModalStatusReporter));

    public bool IsModalStatusReporter
    {
        get => GetValue(IsModalStatusReporterProperty);
        set => SetValue(IsModalStatusReporterProperty, value);
    }

    public bool IsInModalStatus
    {
        get => GetValue(IsInModalStatusProperty);
        set => SetValue(IsInModalStatusProperty, value);
    }
    
    public bool IsAnimationDisabled { get; set; }
    public bool IsTopLevel { get; set; }
    
    static OverlayDialogHost()
    {
        ClipToBoundsProperty.OverrideDefaultValue<OverlayDialogHost>(true);
        MaskAppearAnimation = CreateOpacityAnimation(true);
        MaskDisappearAnimation = CreateOpacityAnimation(false);
    }
    
    private static Animation CreateOpacityAnimation(bool appear)
    {
        var animation = new Animation
        {
            FillMode = FillMode.Forward
        };
        var keyFrame1 = new KeyFrame{ Cue = new Cue(0.0) };
        keyFrame1.Setters.Add(new Setter() { Property = OpacityProperty, Value = appear ? 0.0 : 1.0 });
        var keyFrame2 = new KeyFrame{ Cue = new Cue(1.0) };
        keyFrame2.Setters.Add(new Setter() { Property = OpacityProperty, Value = appear ? 1.0 : 0.0 });
        animation.Children.Add(keyFrame1);
        animation.Children.Add(keyFrame2);
        animation.Duration = TimeSpan.FromSeconds(0.2);
        return animation;
    }
    
    public string? HostId { get; set; }
    
    public DataTemplates DialogDataTemplates { get; set; } = new DataTemplates();
    
    public static readonly StyledProperty<IBrush?> OverlayMaskBrushProperty =
        AvaloniaProperty.Register<OverlayDialogHost, IBrush?>(
            nameof(OverlayMaskBrush));

    public IBrush? OverlayMaskBrush
    {
        get => GetValue(OverlayMaskBrushProperty);
        set => SetValue(OverlayMaskBrushProperty, value);
    }

    public static readonly StyledProperty<Thickness> SafePaddingProperty =
        AvaloniaProperty.Register<OverlayDialogHost, Thickness>(nameof(SafePadding));

    public Thickness SafePadding
    {
        get => GetValue(SafePaddingProperty);
        set => SetValue(SafePaddingProperty, value);
    }
    
    private PureRectangle CreateOverlayMask(bool modal, bool canCloseOnClick)
    {
        PureRectangle rec = new()
        {
            Width = this.Bounds.Width,
            Height = this.Bounds.Height,
            IsVisible = true,
        };
        if (modal)
        {
            rec[!PureRectangle.BackgroundProperty] = this[!OverlayMaskBrushProperty];
        }
        else if(canCloseOnClick) 
        { 
            rec.SetCurrentValue(PureRectangle.BackgroundProperty, Brushes.Transparent);
        }
        if (canCloseOnClick)
        {
            rec.AddHandler(PointerReleasedEvent, ClickMaskToCloseDialog);
        }
        else if(IsTopLevel)
        {
            rec.AddHandler(PointerPressedEvent, DragMaskToMoveWindow);
        }
        return rec;
    }

    private void DragMaskToMoveWindow(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }
        if (sender is not PureRectangle mask) return;
        if(TopLevel.GetTopLevel(mask) is Window window)
        {
            window.BeginMoveDrag(e);
        }
    }

    private void ClickMaskToCloseDialog(object? sender, PointerReleasedEventArgs e)
    {
        if (sender is not PureRectangle border) return;
        var layer = _layers.FirstOrDefault(a => !a.IsClosing && a.Mask == border);
        layer?.Element.Close();
    }
    private IDisposable? _modalStatusSubscription;
    private int? _toplevelHash;
    protected sealed override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _toplevelHash = TopLevel.GetTopLevel(this)?.GetHashCode();
        var modalHost = this.GetVisualAncestors().OfType<Control>().FirstOrDefault(GetIsModalStatusScope);
        if (modalHost is not null)
        {
            _modalStatusSubscription = this.GetObservable(IsInModalStatusProperty)
                .Subscribe(a =>
                {
                    if (IsModalStatusReporter)
                    {
                        SetIsInModalStatus(modalHost, a);
                    }
                });
        }
        OverlayDialogManager.RegisterHost(this, HostId, _toplevelHash);
    }
    
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        OverlayDialogManager.UnregisterHost(HostId, _toplevelHash);
        _isDetaching = true;
        try
        {
            foreach (var layer in _layers.ToArray())
            {
                if (layer.IsClosing)
                    CompleteCloseLayer(layer);
                else
                    layer.Element.Close();
            }
        }
        finally
        {
            _isDetaching = false;
        }
        _modalStatusSubscription?.Dispose();
        base.OnDetachedFromVisualTree(e);
    }
    
    
    protected sealed override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        for (int i = 0; i < _layers.Count; i++)
        {
            if (_layers[i].Mask is { } rect)
            {
                rect.Width = this.Bounds.Width;
                rect.Height = this.Bounds.Height;
            }
            if (_layers[i].IsClosing) continue;
            if (_layers[i].Element is DialogControlBase d)
            {
                ResetDialogPosition(d, e.NewSize);
            }
            else if (_layers[i].Element is DrawerControlBase drawer)
            {
                ResetDrawerPosition(drawer, e.NewSize);
            }
        }
    }
    
    private void ResetZIndices()
    {
        var index = 0;
        foreach (var layer in _layers)
        {
            if (layer.Mask is { } mask) mask.ZIndex = index++;
            // A dialog leaves immediately; a drawer remains until its slide completes.
            if (!layer.IsClosing || layer.Element is DrawerControlBase)
                layer.Element.ZIndex = index++;
        }
    }
    
    internal IDataTemplate? GetDataTemplate(object? o)
    {
        if (o is null) return null;
        var templates = this.DialogDataTemplates;
        var result = templates.FirstOrDefault(a => a.Match(o));
        if (result != null) return result;
        var keys = this.Resources.Keys;
        foreach (var key in keys)
        {
            if (Resources.TryGetValue(key, out var value) && value is IDataTemplate t)
            {
                result = t;
                break;
            }
        }
        return result;
    }

    internal T? Recall<T>()
    {
        var element = _layers.LastOrDefault(a => !a.IsClosing && a.Element.Content?.GetType() == typeof(T));
        return element?.Element.Content is T t ? t : default;
    }
}