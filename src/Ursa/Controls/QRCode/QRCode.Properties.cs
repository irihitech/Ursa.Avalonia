using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class QRCode
{
    /// <summary>
    /// Property for the Background brush (i.e. the area that has no data)
    /// </summary>
    public static readonly StyledProperty<IBrush?> BackgroundProperty =
        Border.BackgroundProperty.AddOwner<QRCode>();

    /// <inheritdoc cref="BackgroundProperty" />
    public IBrush? Background
    {
        get => GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }

    /// <summary>
    /// Property for the Foreground brush (i.e. the actual data)
    /// </summary>
    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        TextElement.ForegroundProperty.AddOwner<TemplatedControl>();

    /// <inheritdoc cref="ForegroundProperty" />
    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    /// <summary>
    /// Property indicating how rounded the corners will be
    /// </summary>
    public static readonly StyledProperty<CornerRadius> CornerRadiusProperty =
        Border.CornerRadiusProperty.AddOwner<QRCode>();

    /// <inheritdoc cref="CornerRadiusProperty" />
    public CornerRadius CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>
    /// Property indicating the corner ratio for rounded QR code symbols.
    /// Value ranges from 0.0 (sharp corners) to 1.0 (fully rounded).
    /// Default is 0.5 (corner radius is half the symbol width).
    /// </summary>
    public static readonly StyledProperty<double> SymbolCornerRatioProperty =
        AvaloniaProperty.Register<QRCode, double>(
            nameof(SymbolCornerRatio),
            0.5,
            coerce: CoerceSymbolCornerRatio);

    /// <inheritdoc cref="SymbolCornerRatioProperty" />
    public double SymbolCornerRatio
    {
        get => GetValue(SymbolCornerRatioProperty);
        set => SetValue(SymbolCornerRatioProperty, value);
    }

    /// <summary>
    /// Property indicating the Quiet Zone (distance between the edge of the control and where the data actually starts)
    ///
    /// Note: The Quiet Zone (aka Padding) is defined in the QR Code standard (ISO 18004) as the width of 4 modules on all
    /// sides, but is implemented separately in this control.  Official support may wish to remove this property as adjusting
    /// it will technically make the generated QRCodes "non-standard".  This implementation does not currently concern itself
    /// with this as the code itself it not meant for public consumption.
    /// </summary>
    public static readonly StyledProperty<Thickness> PaddingProperty =
        Decorator.PaddingProperty.AddOwner<QRCode>();

    /// <inheritdoc cref="PaddingProperty" />
    public Thickness Padding
    {
        get => GetValue(PaddingProperty);
        set => SetValue(PaddingProperty, value);
    }

    /// <summary>
    /// Property indicating whether the Quiet Zone of 4 modules should be added to the QR Code as additional padding.  Default: True
    ///
    /// Note: Disabling the Quiet Zone makes the generated QRCodes "non-standard" according to the ISO 18004 standard.
    /// The padding created by the Quiet Zone depends on the module size and therefore on the amount of data. This can be
    /// disabled and a fixed <see cref="Padding"/> can be set instead to have more control over the layout.
    /// </summary>
    public static readonly StyledProperty<bool> IsQuietZoneEnabledProperty =
        AvaloniaProperty.Register<QRCode, bool>(
            nameof(IsQuietZoneEnabled),
            true);

    /// <inheritdoc cref="IsQuietZoneEnabledProperty" />
    public bool IsQuietZoneEnabled
    {
        get => GetValue(IsQuietZoneEnabledProperty);
        set => SetValue(IsQuietZoneEnabledProperty, value);
    }

    /// <summary>
    /// Property indicating the Error Correction Code of the generated data.  Default: Medium
    ///
    /// Note: See <see cref="EccLevel" /> for the specific definitions of each value.
    /// </summary>
    public static readonly StyledProperty<EccLevel> ErrorCorrectionProperty =
        AvaloniaProperty.Register<QRCode, EccLevel>(
            nameof(ErrorCorrection),
            EccLevel.Medium);

    /// <inheritdoc cref="ErrorCorrectionProperty" />
    public EccLevel ErrorCorrection
    {
        get => GetValue(ErrorCorrectionProperty);
        set => SetValue(ErrorCorrectionProperty, value);
    }

    /// <summary>
    /// Property for the data represented in the QRCode
    /// </summary>
    public static readonly StyledProperty<string?> DataProperty =
        AvaloniaProperty.Register<QRCode, string?>(nameof(Data));

    /// <inheritdoc cref="DataProperty" />
    public string? Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }
}
