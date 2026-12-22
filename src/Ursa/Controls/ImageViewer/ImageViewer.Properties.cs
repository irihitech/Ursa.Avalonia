using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Metadata;

namespace Ursa.Controls;

public partial class ImageViewer
{
    // These properties are mirrored on the internal ImageViewerPresenter.

    /// <summary>Defines the <see cref="Source"/> property.</summary>
    public static readonly StyledProperty<IImage?> SourceProperty =
        AvaloniaProperty.Register<ImageViewer, IImage?>(nameof(Source));

    /// <summary>Gets or sets the image to display.</summary>
    [Content]
    public IImage? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>Defines the <see cref="Stretch"/> property.</summary>
    public static readonly StyledProperty<Stretch> StretchProperty =
        AvaloniaProperty.Register<ImageViewer, Stretch>(
            nameof(Stretch),
            Stretch.Uniform);

    /// <summary>Gets or sets the stretch mode for the initial fit-to-view.</summary>
    public Stretch Stretch
    {
        get => GetValue(StretchProperty);
        set => SetValue(StretchProperty, value);
    }

    /// <summary>Defines the <see cref="StretchDirection"/> property.</summary>
    public static readonly StyledProperty<StretchDirection> StretchDirectionProperty =
        AvaloniaProperty.Register<ImageViewer, StretchDirection>(
            nameof(StretchDirection),
            StretchDirection.Both);

    /// <summary>Gets or sets the stretch direction.</summary>
    public StretchDirection StretchDirection
    {
        get => GetValue(StretchDirectionProperty);
        set => SetValue(StretchDirectionProperty, value);
    }

    /// <summary>Defines the <see cref="BlendMode"/> property.</summary>
    public static readonly StyledProperty<BitmapBlendingMode> BlendModeProperty =
        AvaloniaProperty.Register<ImageViewer, BitmapBlendingMode>(nameof(BlendMode));

    /// <summary>Gets or sets the blend mode used when drawing the image.</summary>
    public BitmapBlendingMode BlendMode
    {
        get => GetValue(BlendModeProperty);
        set => SetValue(BlendModeProperty, value);
    }

    /// <summary>Defines the <see cref="Zoom"/> property.</summary>
    public static readonly StyledProperty<double> ZoomProperty =
        AvaloniaProperty.Register<ImageViewer, double>(
            nameof(Zoom),
            1.0,
            coerce: CoerceZoom);

    /// <summary>
    /// Gets or sets the current zoom level.  1.0 = native pixel size.
    /// Clamped between <see cref="MinZoom"/> and <see cref="MaxZoom"/>.
    /// </summary>
    public double Zoom
    {
        get => GetValue(ZoomProperty);
        set => SetValue(ZoomProperty, value);
    }

    /// <summary>Defines the <see cref="MinZoom"/> property.</summary>
    public static readonly StyledProperty<double> MinZoomProperty =
        AvaloniaProperty.Register<ImageViewer, double>(
            nameof(MinZoom),
            0.1);

    /// <summary>Gets or sets the minimum allowed zoom level (default 0.1).</summary>
    public double MinZoom
    {
        get => GetValue(MinZoomProperty);
        set => SetValue(MinZoomProperty, value);
    }

    /// <summary>Defines the <see cref="MaxZoom"/> property.</summary>
    public static readonly StyledProperty<double> MaxZoomProperty =
        AvaloniaProperty.Register<ImageViewer, double>(
            nameof(MaxZoom),
            10.0);

    /// <summary>Gets or sets the maximum allowed zoom level (default 10.0).</summary>
    public double MaxZoom
    {
        get => GetValue(MaxZoomProperty);
        set => SetValue(MaxZoomProperty, value);
    }

    /// <summary>Defines the <see cref="OffsetX"/> property.</summary>
    public static readonly StyledProperty<double> OffsetXProperty =
        AvaloniaProperty.Register<ImageViewer, double>(nameof(OffsetX));

    /// <summary>Gets or sets the horizontal pixel offset (positive = right).</summary>
    public double OffsetX
    {
        get => GetValue(OffsetXProperty);
        set => SetValue(OffsetXProperty, value);
    }

    /// <summary>Defines the <see cref="OffsetY"/> property.</summary>
    public static readonly StyledProperty<double> OffsetYProperty =
        AvaloniaProperty.Register<ImageViewer, double>(nameof(OffsetY));

    /// <summary>Gets or sets the vertical pixel offset (positive = down).</summary>
    public double OffsetY
    {
        get => GetValue(OffsetYProperty);
        set => SetValue(OffsetYProperty, value);
    }

    public static readonly StyledProperty<Control?> OverlayerProperty =
        AvaloniaProperty.Register<ImageViewer, Control?>(nameof(Overlayer));

    public Control? Overlayer
    {
        get => GetValue(OverlayerProperty);
        set => SetValue(OverlayerProperty, value);
    }

    [Obsolete($"Replace with {nameof(ZoomProperty)}")]
    public static readonly DirectProperty<ImageViewer, double> ScaleProperty =
        AvaloniaProperty.RegisterDirect<ImageViewer, double>(
            nameof(Scale),
            o => o.Scale,
            (o, v) => o.Scale = v,
            unsetValue: 1);

    [Obsolete($"Replace with {nameof(Zoom)}")]
    public double Scale
    {
        get => GetValue(ZoomProperty);
        set => SetValue(ZoomProperty, value);
    }

    [Obsolete($"Replace with {nameof(MinZoomProperty)}")]
    public static readonly DirectProperty<ImageViewer, double> MinScaleProperty =
        AvaloniaProperty.RegisterDirect<ImageViewer, double>(
            nameof(MinScale),
            o => o.MinScale,
            (o, v) => o.MinScale = v,
            unsetValue: 0.1);

    [Obsolete($"Replace with {nameof(MinZoom)}")]
    public double MinScale
    {
        get => GetValue(MinZoomProperty);
        set => SetValue(MinZoomProperty, value);
    }

    [Obsolete($"Replace with {nameof(OffsetXProperty)}")]
    public static readonly DirectProperty<ImageViewer, double> TranslateXProperty =
        AvaloniaProperty.RegisterDirect<ImageViewer, double>(
            nameof(TranslateX),
            o => o.TranslateX,
            (o, v) => o.TranslateX = v,
            unsetValue: 0);

    [Obsolete($"Replace with {nameof(OffsetX)}")]
    public double TranslateX
    {
        get => GetValue(OffsetXProperty);
        set => SetValue(OffsetXProperty, value);
    }

    [Obsolete($"Replace with {nameof(OffsetYProperty)}")]
    public static readonly DirectProperty<ImageViewer, double> TranslateYProperty =
        AvaloniaProperty.RegisterDirect<ImageViewer, double>(
            nameof(TranslateY),
            o => o.TranslateY,
            (o, v) => o.TranslateY = v,
            unsetValue: 0);

    [Obsolete($"Replace with {nameof(OffsetY)}")]
    public double TranslateY
    {
        get => GetValue(OffsetYProperty);
        set => SetValue(OffsetYProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="SmallChange"/> property.
    /// </summary>
    public static readonly StyledProperty<double> SmallChangeProperty =
        AvaloniaProperty.Register<ImageViewer, double>(
            nameof(SmallChange),
            defaultValue: 1);

    /// <summary>
    /// Gets or sets the amount to pan when the arrow keys are pressed without Ctrl.
    /// </summary>
    public double SmallChange
    {
        get => GetValue(SmallChangeProperty);
        set => SetValue(SmallChangeProperty, value);
    }

    /// <summary>
    /// Defines the <see cref="LargeChange"/> property.
    /// </summary>
    public static readonly StyledProperty<double> LargeChangeProperty =
        AvaloniaProperty.Register<ImageViewer, double>(
            nameof(LargeChange),
            defaultValue: 10);

    /// <summary>
    /// Gets or sets the amount to pan when the arrow keys are pressed with Ctrl.
    /// </summary>
    public double LargeChange
    {
        get => GetValue(LargeChangeProperty);
        set => SetValue(LargeChangeProperty, value);
    }
}
