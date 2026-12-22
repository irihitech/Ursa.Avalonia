using Avalonia;
using Avalonia.Controls.Templates;

namespace Ursa.Controls;

public partial class TimelineItem
{
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<TimelineItem, object?>(nameof(Icon));

    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate?> IconTemplateProperty =
        AvaloniaProperty.Register<TimelineItem, IDataTemplate?>(nameof(IconTemplate));

    public IDataTemplate? IconTemplate
    {
        get => GetValue(IconTemplateProperty);
        set => SetValue(IconTemplateProperty, value);
    }

    public static readonly StyledProperty<TimelineItemType> TypeProperty =
        AvaloniaProperty.Register<TimelineItem, TimelineItemType>(nameof(Type));

    public TimelineItemType Type
    {
        get => GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    public static readonly StyledProperty<TimelineItemPosition> PositionProperty =
        AvaloniaProperty.Register<TimelineItem, TimelineItemPosition>(
            nameof(Position),
            defaultValue: TimelineItemPosition.Right);

    public TimelineItemPosition Position
    {
        get => GetValue(PositionProperty);
        set => SetValue(PositionProperty, value);
    }

    public static readonly DirectProperty<TimelineItem, double> LeftWidthProperty =
        AvaloniaProperty.RegisterDirect<TimelineItem, double>(
            nameof(LeftWidth),
            o => o.LeftWidth,
            (o, v) => o.LeftWidth = v);

    public double LeftWidth
    {
        get;
        set => SetAndRaise(LeftWidthProperty, ref field, value);
    }

    public static readonly DirectProperty<TimelineItem, double> IconWidthProperty =
        AvaloniaProperty.RegisterDirect<TimelineItem, double>(
            nameof(IconWidth),
            o => o.IconWidth,
            (o, v) => o.IconWidth = v);

    public double IconWidth
    {
        get;
        set => SetAndRaise(IconWidthProperty, ref field, value);
    }

    public static readonly DirectProperty<TimelineItem, double> RightWidthProperty =
        AvaloniaProperty.RegisterDirect<TimelineItem, double>(
            nameof(RightWidth),
            o => o.RightWidth,
            (o, v) => o.RightWidth = v);

    public double RightWidth
    {
        get;
        set => SetAndRaise(RightWidthProperty, ref field, value);
    }

    public static readonly StyledProperty<DateTime> TimeProperty =
        AvaloniaProperty.Register<TimelineItem, DateTime>(nameof(Time));

    public DateTime Time
    {
        get => GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
    }

    public static readonly StyledProperty<string?> TimeFormatProperty =
        AvaloniaProperty.Register<TimelineItem, string?>(nameof(TimeFormat));

    public string? TimeFormat
    {
        get => GetValue(TimeFormatProperty);
        set => SetValue(TimeFormatProperty, value);
    }
}
