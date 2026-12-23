using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Ursa.Controls;

/// <summary>
/// A lightweight control that renders an <see cref="IImage"/> at a given
/// <see cref="Zoom"/> level and pixel <see cref="OffsetX"/>/<see cref="OffsetY"/>.
/// It does not handle any input events — use <see cref="ImageViewer"/> for
/// a full interactive viewer with pan and zoom.
/// </summary>
public partial class ImageViewerPresenter : Control
{
    // ── Static constructor ───────────────────────────────────────────────────

    static ImageViewerPresenter()
    {
        AffectsRender<ImageViewerPresenter>(
            SourceProperty,
            StretchProperty,
            StretchDirectionProperty,
            BlendModeProperty,
            ZoomProperty,
            OffsetXProperty,
            OffsetYProperty);

        AffectsMeasure<ImageViewerPresenter>(
            SourceProperty,
            StretchProperty,
            StretchDirectionProperty);

        ClipToBoundsProperty.OverrideDefaultValue<ImageViewerPresenter>(true);
    }

    // ── Bypass flow direction ────────────────────────────────────────────────

    /// <inheritdoc />
    protected override bool BypassFlowDirectionPolicies => true;

    // ── Coerce callback ──────────────────────────────────────────────────────

    private static double CoerceZoom(AvaloniaObject sender, double value)
    {
        if (sender is not ImageViewerPresenter viewer) return value;
        return Math.Clamp(value, viewer.MinZoom, viewer.MaxZoom);
    }

    // ── Property changes ─────────────────────────────────────────────────────

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == MinZoomProperty || change.Property == MaxZoomProperty)
        {
            CoerceValue(ZoomProperty);
        }
    }

    // ── Layout overrides ─────────────────────────────────────────────────────

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var source = Source;
        if (source is null)
            return new Size();

        return Stretch.CalculateSize(availableSize, source.Size, StretchDirection);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var source = Source;
        if (source is null)
            return new Size();

        return Stretch.CalculateSize(finalSize, source.Size);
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

    // ── Rendering ────────────────────────────────────────────────────────────

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        context.FillRectangle(
            Brushes.Transparent,
            new Rect(Bounds.Size));

        var source = Source;
        if (source is null) return;

        var sourceSize = source.Size;
        if (sourceSize.Width <= 0 || sourceSize.Height <= 0) return;
        if (Bounds.Width <= 0 || Bounds.Height <= 0) return;

        var zoom = Zoom;
        var destWidth = sourceSize.Width * zoom;
        var destHeight = sourceSize.Height * zoom;

        var centerX = Bounds.Width / 2;
        var centerY = Bounds.Height / 2;
        var destX = centerX - destWidth / 2 + OffsetX;
        var destY = centerY - destHeight / 2 + OffsetY;

        var destRect = new Rect(destX, destY, destWidth, destHeight);
        if (!destRect.Intersects(new Rect(Bounds.Size))) return;

        var sourceRect = new Rect(sourceSize);

        using (context.PushRenderOptions(new RenderOptions
               {
                   BitmapBlendingMode = BlendMode
               }))
        {
            context.DrawImage(source, sourceRect, destRect);
        }
    }
}
