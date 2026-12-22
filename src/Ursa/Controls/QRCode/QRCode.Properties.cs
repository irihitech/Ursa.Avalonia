using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class QRCode
{
    public static readonly StyledProperty<IBrush?> BackgroundProperty =
        Border.BackgroundProperty.AddOwner<QRCode>();

    public IBrush? Background
    {
        get => GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }

    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        TextElement.ForegroundProperty.AddOwner<TemplatedControl>();

    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    public static readonly StyledProperty<CornerRadius> CornerRadiusProperty =
        Border.CornerRadiusProperty.AddOwner<QRCode>();

    public CornerRadius CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    public static readonly StyledProperty<double> SymbolCornerRatioProperty =
        AvaloniaProperty.Register<QRCode, double>(
            nameof(SymbolCornerRatio),
            0.5,
            coerce: CoerceSymbolCornerRatio);

    /// <summary>
    /// Rounding of individual modules, from 0 (square) to 1 (fully rounded). The default is 0.5.
    /// </summary>
    public double SymbolCornerRatio
    {
        get => GetValue(SymbolCornerRatioProperty);
        set => SetValue(SymbolCornerRatioProperty, value);
    }

    public static readonly StyledProperty<Thickness> PaddingProperty =
        Decorator.PaddingProperty.AddOwner<QRCode>();

    /// <summary>Fixed space around the code, in addition to the optional quiet zone.</summary>
    public Thickness Padding
    {
        get => GetValue(PaddingProperty);
        set => SetValue(PaddingProperty, value);
    }

    public static readonly StyledProperty<bool> IsQuietZoneEnabledProperty =
        AvaloniaProperty.Register<QRCode, bool>(
            nameof(IsQuietZoneEnabled),
            true);

    /// <summary>Adds a four-module margin on each side. Disabling it leaves only <see cref="Padding"/>.</summary>
    public bool IsQuietZoneEnabled
    {
        get => GetValue(IsQuietZoneEnabledProperty);
        set => SetValue(IsQuietZoneEnabledProperty, value);
    }

    public static readonly StyledProperty<EccLevel> ErrorCorrectionProperty =
        AvaloniaProperty.Register<QRCode, EccLevel>(
            nameof(ErrorCorrection),
            EccLevel.Medium);

    public EccLevel ErrorCorrection
    {
        get => GetValue(ErrorCorrectionProperty);
        set => SetValue(ErrorCorrectionProperty, value);
    }

    public static readonly StyledProperty<string?> DataProperty =
        AvaloniaProperty.Register<QRCode, string?>(nameof(Data));

    public string? Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }
}
