using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class WindowThumb: Control
{
    static WindowThumb()
    {
        IsHitTestVisibleProperty.OverrideDefaultValue<WindowThumb>(true);
    }

    public WindowThumb()
    {
        this.AddHandler(PointerPressedEvent, OnPressed);
        this.AddHandler(DoubleTappedEvent, OnTapped);
    }

    private void OnTapped(object? sender, TappedEventArgs e)
    {
        if (VisualRoot is not Window window) return;
        if (!window.CanResize || !window.CanMaximize) return;
        if ( window.WindowState == WindowState.FullScreen) return;
        window.WindowState = window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }

    private void OnPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        if (e.ClickCount > 1) return;
        if (VisualRoot is Window window)
        {
            window.BeginMoveDrag(e);
        }
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if(Background is not null)
        {
            context.FillRectangle(Background, new Rect(Bounds.Size));
        }
    }
}