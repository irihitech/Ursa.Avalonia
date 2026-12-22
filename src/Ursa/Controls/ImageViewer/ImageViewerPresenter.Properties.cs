using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Metadata;

namespace Ursa.Controls;

public partial class ImageViewerPresenter
{
    public static readonly StyledProperty<IImage?> SourceProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, IImage?>(nameof(Source));

    [Content]
    public IImage? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly StyledProperty<Stretch> StretchProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, Stretch>(
            nameof(Stretch),
            Stretch.Uniform);

    /// <summary>Stretch mode used for the initial fit.</summary>
    public Stretch Stretch
    {
        get => GetValue(StretchProperty);
        set => SetValue(StretchProperty, value);
    }

    public static readonly StyledProperty<StretchDirection> StretchDirectionProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, StretchDirection>(
            nameof(StretchDirection),
            StretchDirection.Both);

    public StretchDirection StretchDirection
    {
        get => GetValue(StretchDirectionProperty);
        set => SetValue(StretchDirectionProperty, value);
    }

    public static readonly StyledProperty<BitmapBlendingMode> BlendModeProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, BitmapBlendingMode>(nameof(BlendMode));

    public BitmapBlendingMode BlendMode
    {
        get => GetValue(BlendModeProperty);
        set => SetValue(BlendModeProperty, value);
    }

    public static readonly StyledProperty<double> ZoomProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, double>(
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
        AvaloniaProperty.Register<ImageViewerPresenter, double>(
            nameof(MinZoom),
            0.1);

    public double MinZoom
    {
        get => GetValue(MinZoomProperty);
        set => SetValue(MinZoomProperty, value);
    }

    public static readonly StyledProperty<double> MaxZoomProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, double>(
            nameof(MaxZoom),
            10.0);

    public double MaxZoom
    {
        get => GetValue(MaxZoomProperty);
        set => SetValue(MaxZoomProperty, value);
    }

    public static readonly StyledProperty<double> OffsetXProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, double>(nameof(OffsetX));

    /// <summary>Horizontal offset from center. Positive values move the image right.</summary>
    public double OffsetX
    {
        get => GetValue(OffsetXProperty);
        set => SetValue(OffsetXProperty, value);
    }

    public static readonly StyledProperty<double> OffsetYProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, double>(nameof(OffsetY));

    /// <summary>Vertical offset from center. Positive values move the image down.</summary>
    public double OffsetY
    {
        get => GetValue(OffsetYProperty);
        set => SetValue(OffsetYProperty, value);
    }
}
