using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class ClockTicks: Control
{
    private Matrix _hourRotationMatrix = Matrix.CreateRotation(Math.PI / 6);
    private Matrix _minuteRotationMatrix = Matrix.CreateRotation(Math.PI / 30);

    static ClockTicks()
    {
        AffectsRender<ClockTicks>(
            ShowHourTicksProperty,
            ShowMinuteTicksProperty,
            HourTickForegroundProperty,
            MinuteTickForegroundProperty,
            HourTickLengthProperty,
            MinuteTickLengthProperty,
            HourTickWidthProperty,
            MinuteTickWidthProperty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        double minSize= Math.Min(availableSize.Width, availableSize.Height);
        return new Size(minSize, minSize);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var minSize = Math.Min(finalSize.Width, finalSize.Height);
        return new Size(minSize, minSize);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var size = Math.Min(Bounds.Width, Bounds.Height);
        var center = size / 2;
        IPen hourTickPen = new Pen(HourTickForeground, HourTickWidth);
        IPen minuteTickPen = new Pen(MinuteTickForeground, MinuteTickWidth);
        double hourTickLength = Math.Min(center, HourTickLength);
        double minuteTickLength = Math.Min(center, MinuteTickLength);
        context.PushTransform(Matrix.CreateTranslation(center, center));
        if (ShowHourTicks)
        {
            for (int i = 0; i < 12; i++)
            {
                DrawTick(context, hourTickPen, center, hourTickLength);
                context.PushTransform(_hourRotationMatrix);
            }
        }

        if (ShowMinuteTicks)
        {
            for (int i = 0; i < 60; i++)
            {
                if (i % 5 != 0)
                {
                    DrawTick(context, minuteTickPen, center, minuteTickLength);
                }
                context.PushTransform(_minuteRotationMatrix);
            }
        }
    }

    private void DrawTick(DrawingContext context, IPen pen, double center, double length)
    {
        var start = new Point(0, -center);
        var end = new Point(0, length-center);
        context.DrawLine(pen, start, end);
    }
}