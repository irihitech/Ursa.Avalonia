using Avalonia;
using Avalonia.Data;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class TwoTonePathIcon
{
    public static readonly StyledProperty<IBrush?> StrokeBrushProperty =
        AvaloniaProperty.Register<TwoTonePathIcon, IBrush?>(nameof(StrokeBrush));

    public IBrush? StrokeBrush
    {
        get => GetValue(StrokeBrushProperty);
        set => SetValue(StrokeBrushProperty, value);
    }

    public static readonly StyledProperty<Geometry> DataProperty =
        AvaloniaProperty.Register<TwoTonePathIcon, Geometry>(nameof(Data));

    public Geometry Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<TwoTonePathIcon, bool>(
            nameof(IsActive),
            defaultBindingMode: BindingMode.TwoWay);

    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    public static readonly StyledProperty<IBrush?> ActiveForegroundProperty =
        AvaloniaProperty.Register<TwoTonePathIcon, IBrush?>(nameof(ActiveForeground));

    public IBrush? ActiveForeground
    {
        get => GetValue(ActiveForegroundProperty);
        set => SetValue(ActiveForegroundProperty, value);
    }

    public static readonly StyledProperty<IBrush?> ActiveStrokeBrushProperty =
        AvaloniaProperty.Register<TwoTonePathIcon, IBrush?>(nameof(ActiveStrokeBrush));

    public IBrush? ActiveStrokeBrush
    {
        get => GetValue(ActiveStrokeBrushProperty);
        set => SetValue(ActiveStrokeBrushProperty, value);
    }

    public static readonly StyledProperty<double> StrokeThicknessProperty =
        AvaloniaProperty.Register<TwoTonePathIcon, double>(nameof(StrokeThickness));

    public double StrokeThickness
    {
        get => GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }
}
