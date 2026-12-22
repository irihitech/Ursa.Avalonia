using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Ursa.Common;

namespace Ursa.Controls;

/// <summary>
/// Represents a Badge control that can display a notification indicator or count on top of other content.
/// </summary>
[TemplatePart(PART_BadgeContainer, typeof(Control))]
public partial class Badge : HeaderedContentControl
{
    public const string PART_ContentPresenter = "PART_ContentPresenter";
    public const string PART_BadgeContainer = "PART_BadgeContainer";
    public const string PART_HeaderPresenter = "PART_HeaderPresenter";

    private Control? _badgeContainer;

    static Badge()
    {
        CornerPositionProperty.Changed.AddClassHandler<Badge>((badge, _) => badge.UpdateBadgePosition());
        DotProperty.Changed.AddClassHandler<Badge>((badge, _) => badge.UpdateBadgePosition());
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        _badgeContainer?.RemoveHandler(SizeChangedEvent, OnBadgeSizeChanged);
        base.OnApplyTemplate(e);
        _badgeContainer = e.NameScope.Find<Control>(PART_BadgeContainer);
        _badgeContainer?.AddHandler(SizeChangedEvent, OnBadgeSizeChanged);
    }

    /// <summary>
    /// Handles the size changed event of the badge container and updates its position.
    /// </summary>
    private void OnBadgeSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        UpdateBadgePosition();
    }

    /// <summary>
    /// Updates the badge position based on the current corner position and size.
    /// </summary>
    private void UpdateBadgePosition()
    {
        var vertical = CornerPosition is CornerPosition.BottomLeft or CornerPosition.BottomRight ? 1 : -1;
        var horizontal = CornerPosition is CornerPosition.TopRight or CornerPosition.BottomRight ? 1 : -1;
        if (_badgeContainer is not null && Presenter?.Child is not null)
            _badgeContainer.RenderTransform = new TransformGroup
            {
                Children =
                [
                    new TranslateTransform(
                        horizontal * _badgeContainer.Bounds.Width / 2,
                        vertical * _badgeContainer.Bounds.Height / 2)
                ]
            };
    }
}