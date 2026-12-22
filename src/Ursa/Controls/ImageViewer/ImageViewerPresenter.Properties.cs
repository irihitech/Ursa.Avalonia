using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Metadata;

namespace Ursa.Controls;

public partial class ImageViewerPresenter
{
    // ── Styled properties ────────────────────────────────────────────────────

    /// <summary>Defines the <see cref="Source"/> property.</summary>
    public static readonly StyledProperty<IImage?> SourceProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, IImage?>(nameof(Source));

    /// <summary>Defines the <see cref="Stretch"/> property.</summary>
    public static readonly StyledProperty<Stretch> StretchProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, Stretch>(
            nameof(Stretch), Stretch.Uniform);

    /// <summary>Defines the <see cref="StretchDirection"/> property.</summary>
    public static readonly StyledProperty<StretchDirection> StretchDirectionProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, StretchDirection>(
            nameof(StretchDirection), StretchDirection.Both);

    /// <summary>Defines the <see cref="BlendMode"/> property.</summary>
    public static readonly StyledProperty<BitmapBlendingMode> BlendModeProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, BitmapBlendingMode>(
            nameof(BlendMode));

    /// <summary>Defines the <see cref="Zoom"/> property.</summary>
    public static readonly StyledProperty<double> ZoomProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, double>(
            nameof(Zoom), 1.0,
            coerce: CoerceZoom);

    /// <summary>Defines the <see cref="MinZoom"/> property.</summary>
    public static readonly StyledProperty<double> MinZoomProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, double>(nameof(MinZoom), 0.1);

    /// <summary>Defines the <see cref="MaxZoom"/> property.</summary>
    public static readonly StyledProperty<double> MaxZoomProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, double>(nameof(MaxZoom), 10.0);

    /// <summary>Defines the <see cref="OffsetX"/> property.</summary>
    public static readonly StyledProperty<double> OffsetXProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, double>(nameof(OffsetX));

    /// <summary>Defines the <see cref="OffsetY"/> property.</summary>
    public static readonly StyledProperty<double> OffsetYProperty =
        AvaloniaProperty.Register<ImageViewerPresenter, double>(nameof(OffsetY));

    // ── CLR property wrappers ────────────────────────────────────────────────

    /// <summary>Gets or sets the image to display.</summary>
    [Content]
    public IImage? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>
    /// Gets or sets a value controlling how the image will be stretched
    /// for the initial fit-to-view and automatic resizing.
    /// </summary>
    public Stretch Stretch
    {
        get => GetValue(StretchProperty);
        set => SetValue(StretchProperty, value);
    }

    /// <summary>
    /// Gets or sets a value controlling in what direction the image will be
    /// stretched when <see cref="Stretch"/> is applied.
    /// </summary>
    public StretchDirection StretchDirection
    {
        get => GetValue(StretchDirectionProperty);
        set => SetValue(StretchDirectionProperty, value);
    }

    /// <summary>Gets or sets the blend mode used when drawing the image.</summary>
    public BitmapBlendingMode BlendMode
    {
        get => GetValue(BlendModeProperty);
        set => SetValue(BlendModeProperty, value);
    }

    /// <summary>
    /// Gets or sets the current zoom level.  1.0 = native pixel size.
    /// Clamped between <see cref="MinZoom"/> and <see cref="MaxZoom"/>.
    /// </summary>
    public double Zoom
    {
        get => GetValue(ZoomProperty);
        set => SetValue(ZoomProperty, value);
    }

    /// <summary>
    /// Gets or sets the minimum allowed zoom level (default 0.1).
    /// </summary>
    public double MinZoom
    {
        get => GetValue(MinZoomProperty);
        set => SetValue(MinZoomProperty, value);
    }

    /// <summary>
    /// Gets or sets the maximum allowed zoom level (default 10.0).
    /// </summary>
    public double MaxZoom
    {
        get => GetValue(MaxZoomProperty);
        set => SetValue(MaxZoomProperty, value);
    }

    /// <summary>
    /// Gets or sets the horizontal pixel offset applied after centering.
    /// Positive values shift the image to the right.
    /// </summary>
    public double OffsetX
    {
        get => GetValue(OffsetXProperty);
        set => SetValue(OffsetXProperty, value);
    }

    /// <summary>
    /// Gets or sets the vertical pixel offset applied after centering.
    /// Positive values shift the image downward.
    /// </summary>
    public double OffsetY
    {
        get => GetValue(OffsetYProperty);
        set => SetValue(OffsetYProperty, value);
    }
}
