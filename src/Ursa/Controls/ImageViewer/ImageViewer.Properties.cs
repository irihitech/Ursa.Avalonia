using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Metadata;

namespace Ursa.Controls;

public partial class ImageViewer
{
    // These properties are mirrored on the internal ImageViewerPresenter.

    public static readonly StyledProperty<IImage?> SourceProperty =
        AvaloniaProperty.Register<ImageViewer, IImage?>(nameof(Source));

    [Content]
    public IImage? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly StyledProperty<Stretch> StretchProperty =
        AvaloniaProperty.Register<ImageViewer, Stretch>(
            nameof(Stretch),
            Stretch.Uniform);

    /// <summary>Stretch mode used for the initial fit.</summary>
    public Stretch Stretch
    {
        get => GetValue(StretchProperty);
        set => SetValue(StretchProperty, value);
    }

    public static readonly StyledProperty<StretchDirection> StretchDirectionProperty =
        AvaloniaProperty.Register<ImageViewer, StretchDirection>(
            nameof(StretchDirection),
            StretchDirection.Both);

    public StretchDirection StretchDirection
    {
        get => GetValue(StretchDirectionProperty);
        set => SetValue(StretchDirectionProperty, value);
    }

    public static readonly StyledProperty<BitmapBlendingMode> BlendModeProperty =
        AvaloniaProperty.Register<ImageViewer, BitmapBlendingMode>(nameof(BlendMode));

    public BitmapBlendingMode BlendMode
    {
        get => GetValue(BlendModeProperty);
        set => SetValue(BlendModeProperty, value);
    }

    public static readonly StyledProperty<double> ZoomProperty =
        AvaloniaProperty.Register<ImageViewer, double>(
            nameof(Zoom),
            1.0,
            coerce: CoerceZoom);

    /// <summary>
    /// A zoom of 1 displays the image at native size. Values are clamped between <see cref="MinZoom"/> and
    /// <see cref="MaxZoom"/>.
    /// </summary>
    public double Zoom
    {
        get => GetValue(ZoomProperty);
        set => SetValue(ZoomProperty, value);
    }

    public static readonly StyledProperty<double> MinZoomProperty =
        AvaloniaProperty.Register<ImageViewer, double>(
            nameof(MinZoom),
            0.1);

    public double MinZoom
    {
        get => GetValue(MinZoomProperty);
        set => SetValue(MinZoomProperty, value);
    }

    public static readonly StyledProperty<double> MaxZoomProperty =
        AvaloniaProperty.Register<ImageViewer, double>(
            nameof(MaxZoom),
            10.0);

    public double MaxZoom
    {
        get => GetValue(MaxZoomProperty);
        set => SetValue(MaxZoomProperty, value);
    }

    public static readonly StyledProperty<double> OffsetXProperty =
        AvaloniaProperty.Register<ImageViewer, double>(nameof(OffsetX));

    /// <summary>Horizontal offset from center. Positive values move the image right.</summary>
    public double OffsetX
    {
        get => GetValue(OffsetXProperty);
        set => SetValue(OffsetXProperty, value);
    }

    public static readonly StyledProperty<double> OffsetYProperty =
        AvaloniaProperty.Register<ImageViewer, double>(nameof(OffsetY));

    /// <summary>Vertical offset from center. Positive values move the image down.</summary>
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

    public static readonly StyledProperty<double> SmallChangeProperty =
        AvaloniaProperty.Register<ImageViewer, double>(
            nameof(SmallChange),
            defaultValue: 1);

    /// <summary>Pan distance for an arrow key press.</summary>
    public double SmallChange
    {
        get => GetValue(SmallChangeProperty);
        set => SetValue(SmallChangeProperty, value);
    }

    public static readonly StyledProperty<double> LargeChangeProperty =
        AvaloniaProperty.Register<ImageViewer, double>(
            nameof(LargeChange),
            defaultValue: 10);

    /// <summary>Pan distance for Ctrl plus an arrow key.</summary>
    public double LargeChange
    {
        get => GetValue(LargeChangeProperty);
        set => SetValue(LargeChangeProperty, value);
    }
}
