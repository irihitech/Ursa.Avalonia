using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;

namespace Ursa.Controls;

/// <summary>
/// An interactive image viewer built around a templated <see cref="ImageViewerPresenter"/>.
/// Handles drag-to-pan, mouse-wheel zoom and double-click-to-fit; passes the resulting
/// <see cref="Zoom"/>, <see cref="OffsetX"/> and <see cref="OffsetY"/> through to the
/// internal presenter via the default control template.
/// </summary>
[TemplatePart(PART_Image, typeof(ImageViewerPresenter))]
[TemplatePart(PART_Layer, typeof(VisualLayerManager))]
[PseudoClasses(PC_Moving)]
public partial class ImageViewer: TemplatedControl
{
    // ── Coerce callback ──────────────────────────────────────────────────────

    private static double CoerceZoom(AvaloniaObject sender, double value)
    {
        if (sender is not ImageViewer viewer) return value;
        return Math.Clamp(value, viewer.MinZoom, viewer.MaxZoom);
    }
    
    public const string PART_Image = "PART_Image";
    public const string PART_Layer = "PART_Layer";
    public const string PC_Moving = ":moving";

    // ── Gesture handler ──────────────────────────────────────────────────────

    private readonly PanZoomGestureHandler _gesture = new();

    // ── Pinch state snapshot (captured when pinch starts) ────────────────────

    private double _pinchStartZoom;
    private double _pinchStartOffsetX;
    private double _pinchStartOffsetY;

    // ── Misc ─────────────────────────────────────────────────────────────────

    private bool _hasInitialFit;

    static ImageViewer()
    {
        OverlayerProperty.Changed.AddClassHandler<ImageViewer, Control?>((o, e) => o.OnOverlayerChanged(e));
    }
    
    private void OnOverlayerChanged(AvaloniaPropertyChangedEventArgs args)
    {
        var control = args.GetNewValue<Control?>();
        if (control is { } c)
        {
            AdornerLayer.SetAdorner(this, c);
        }
    }
    // ── Property changes ─────────────────────────────────────────────────────

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SourceProperty ||
            change.Property == StretchProperty ||
            change.Property == StretchDirectionProperty)
        {
            _hasInitialFit = false;
            SetCurrentValue(OffsetXProperty, 0);
            SetCurrentValue(OffsetYProperty, 0);

            if (Source is not null && Bounds is { Width: > 0, Height: > 0 })
            {
                FitToView();
                _hasInitialFit = true;
            }
        }

        if (change.Property == MinZoomProperty || change.Property == MaxZoomProperty)
        {
            CoerceValue(ZoomProperty);
        }
    }
    
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);

        _gesture.Pan -= OnGesturePan;
        _gesture.PinchStarted -= OnGesturePinchStarted;
        _gesture.PinchUpdated -= OnGesturePinchUpdated;
        _gesture.Complete();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        _gesture.Pan += OnGesturePan;
        _gesture.PinchStarted += OnGesturePinchStarted;
        _gesture.PinchUpdated += OnGesturePinchUpdated;
    }

    // ── Size changes ─────────────────────────────────────────────────────────

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);

        if (Source is not null && !_hasInitialFit && Bounds is { Width: > 0, Height: > 0 })
        {
            FitToView();
            _hasInitialFit = true;
        }
    }

    // ── Fit-to-view ──────────────────────────────────────────────────────────

    /// <summary>
    /// Resets the zoom and offsets so the image fits the control bounds
    /// according to <see cref="Stretch"/> and <see cref="StretchDirection"/>.
    /// </summary>
    public void FitToView()
    {
        if (Source is null) return;

        var imageSize = Source.Size;
        if (imageSize.Width <= 0 || imageSize.Height <= 0) return;
        if (Bounds.Width <= 0 || Bounds.Height <= 0) return;

        var scaling = Stretch.CalculateScaling(Bounds.Size, imageSize, StretchDirection);

        var fitZoom = Stretch == Stretch.Fill
            ? Math.Max(scaling.X, scaling.Y)
            : scaling.X;

        SetCurrentValue(ZoomProperty, fitZoom);
        SetCurrentValue(OffsetXProperty, 0.0);
        SetCurrentValue(OffsetYProperty, 0.0);
    }

    // ── Pointer / input handling ─────────────────────────────────────────────

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        var point = e.GetCurrentPoint(this);
        if (point.Properties.IsLeftButtonPressed)
        {
            PseudoClasses.Set(PC_Moving, true);
        }
        _gesture.PointerPressed(e, this);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        _gesture.PointerMoved(e, this);
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        PseudoClasses.Set(PC_Moving, false);
        _gesture.PointerReleased(e, this);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        PseudoClasses.Set(PC_Moving, false);
        _gesture.PointerCaptureLost();
    }

    // ── Gesture event handlers ───────────────────────────────────────────────

    private void OnGesturePan(double deltaX, double deltaY)
    {
        OffsetX += deltaX;
        OffsetY += deltaY;
    }

    private void OnGesturePinchStarted()
    {
        _pinchStartZoom = Zoom;
        _pinchStartOffsetX = OffsetX;
        _pinchStartOffsetY = OffsetY;
    }

    private void OnGesturePinchUpdated(PinchUpdateEventArgs e)
    {
        // --- Pan: accumulate translation since pinch start ---
        var tempOffsetX = _pinchStartOffsetX + e.CumulativeTranslationX;
        var tempOffsetY = _pinchStartOffsetY + e.CumulativeTranslationY;

        // --- Zoom: cumulative scale since pinch start, anchored at centre ---
        var newZoom = Math.Clamp(_pinchStartZoom * e.CumulativeScale, MinZoom, MaxZoom);

        var ccx = Bounds.Width / 2;
        var ccy = Bounds.Height / 2;
        var dx = e.CenterX - ccx - tempOffsetX;
        var dy = e.CenterY - ccy - tempOffsetY;

        SetCurrentValue(ZoomProperty, newZoom);
        SetCurrentValue(OffsetXProperty, e.CenterX - ccx - dx * (newZoom / _pinchStartZoom));
        SetCurrentValue(OffsetYProperty, e.CenterY - ccy - dy * (newZoom / _pinchStartZoom));
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);

        if (Source is null) return;

        var oldZoom = Zoom;
        var zoomDelta = e.Delta.Y > 0 ? 1.1 : 1.0 / 1.1;
        var newZoom = Math.Clamp(oldZoom * zoomDelta, MinZoom, MaxZoom);

        // Keep the point under the cursor fixed on screen.
        var point = e.GetCurrentPoint(this);
        var mouseX = point.Position.X;
        var mouseY = point.Position.Y;
        var centerX = Bounds.Width / 2;
        var centerY = Bounds.Height / 2;

        var dx = mouseX - centerX - OffsetX;
        var dy = mouseY - centerY - OffsetY;

        SetCurrentValue(ZoomProperty, newZoom);
        SetCurrentValue(OffsetXProperty, mouseX - centerX - dx * (newZoom / oldZoom));
        SetCurrentValue(OffsetYProperty, mouseY - centerY - dy * (newZoom / oldZoom));

        e.Handled = true;
    }

    protected override void OnDoubleTapped(TappedEventArgs e)
    {
        base.OnDoubleTapped(e);
        FitToView();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        double step = e.KeyModifiers.HasFlag(KeyModifiers.Control) || e.KeyModifiers.HasFlag(KeyModifiers.Meta) ?
            LargeChange :
            SmallChange;
        switch (e.Key)
        {
            case Key.Left:
                OffsetX -= step;
                break;
            case Key.Right:
                OffsetX += step;
                break;
            case Key.Up:
                OffsetY -= step;
                break;
            case Key.Down:
                OffsetY += step;
                break;
        }
        base.OnKeyDown(e);
    }
}
