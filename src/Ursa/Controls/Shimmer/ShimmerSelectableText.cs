using Avalonia.Controls;

namespace Ursa.Controls;

/// <summary>
///     A <see cref="SelectableTextBlock" /> whose text sweeps with a shimmering
///     gradient — a selectable variant of <see cref="ShimmerText" />.
/// </summary>
/// <remarks>
///     A typed wrapper over the <see cref="Shimmer" /> attached properties (shared via
///     <c>AddOwner</c>); text selection works as on any <see cref="SelectableTextBlock" />.
/// </remarks>
public partial class ShimmerSelectableText : SelectableTextBlock
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ShimmerSelectableText" /> class.
    /// </summary>
    public ShimmerSelectableText()
    {
        // The animator lives in Shimmer's shared registry; this only ensures it
        // exists (CreateAnimator infers TextBlock.ForegroundProperty for us).
        Shimmer.EnsureAnimator(this);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride { get; } = typeof(ShimmerSelectableText);
}
