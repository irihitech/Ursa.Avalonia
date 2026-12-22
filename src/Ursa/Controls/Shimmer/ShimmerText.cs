using Avalonia.Controls;

namespace Ursa.Controls;

/// <summary>
///     A <see cref="TextBlock" /> whose text sweeps with a shimmering gradient —
///     a common loading effect in AI chat applications.
/// </summary>
/// <remarks>
///     A typed wrapper over the <see cref="Shimmer" /> attached properties (shared via
///     <c>AddOwner</c>).  Use <see cref="ShimmerSelectableText" /> for a selectable
///     variant.
/// </remarks>
public partial class ShimmerText : TextBlock
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ShimmerText" /> class.
    /// </summary>
    public ShimmerText()
    {
        // The animator lives in Shimmer's shared registry; this only ensures it
        // exists (CreateAnimator infers TextBlock.ForegroundProperty for us).
        Shimmer.EnsureAnimator(this);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride { get; } = typeof(ShimmerText);
}
