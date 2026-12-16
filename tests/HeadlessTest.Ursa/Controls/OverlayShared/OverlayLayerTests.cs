using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Irihi.Avalonia.Shared.Shapes;
using Ursa.Controls;

namespace HeadlessTest.Ursa.Controls.OverlayShared;

public class OverlayLayerTests
{
    [AvaloniaTheory]
    [InlineData(DialogLayerChangeType.BringForward, "A", "CAD")]
    [InlineData(DialogLayerChangeType.SendBackward, "C", "CAD")]
    [InlineData(DialogLayerChangeType.BringToFront, "A", "CDA")]
    [InlineData(DialogLayerChangeType.SendToBack, "D", "DAC")]
    public async Task Layer_commands_skip_closing_layers(DialogLayerChangeType change, string target, string expected)
    {
        var (window, host) = CreateHost();
        var closingDialog = ShowDialog(host, "X");
        ShowDialog(host, "A");
        var drawer = ShowDrawer(host);
        ShowDialog(host, "C");
        ShowDialog(host, "D");
        await Pump(TimeSpan.FromMilliseconds(350));
        drawer.Close();
        closingDialog.Close();
        Assert.Contains(drawer, host.Children);

        var dialogs = host.Children.OfType<CustomDialogControl>();
        dialogs.Single(d => d.Content is Border b && b.Name == target).UpdateLayer(change);

        Assert.Equal(expected, string.Concat(dialogs.OrderBy(d => d.ZIndex).Select(d => (d.Content as Border)?.Name)));
        Assert.Distinct(host.Children.Select(c => c.ZIndex));
        window.Close();
        Assert.Empty(host.Children);
    }

    [AvaloniaFact]
    public async Task New_mask_is_above_exiting_drawer_and_fading_dialog_mask()
    {
        var (window, host) = CreateHost();
        _ = ShowDialog(host, "A");
        var drawer = ShowDrawer(host);
        await Pump(TimeSpan.FromMilliseconds(350));
        drawer.Close();
        host.Children.OfType<CustomDialogControl>().Single().Close();
        var exiting = host.Children.ToArray();
        Assert.Contains(drawer, exiting);
        Assert.Equal(2, exiting.OfType<PureRectangle>().Count());

        var next = ShowDialog(host, "C");
        var mask = host.Children.Except(exiting).OfType<PureRectangle>().Single();
        Assert.True(mask.ZIndex < next.ZIndex);
        Assert.All(exiting, child =>
        {
            Assert.True(child.ZIndex < mask.ZIndex);
            Assert.False(child.IsHitTestVisible);
        });
        await Pump(TimeSpan.FromMilliseconds(50));
        Assert.Same(mask, FindHostChild(window.InputHitTest(new Point(790, 20)) as Visual, host));
        window.Close();
        Assert.Empty(host.Children);
        Assert.False(host.IsInModalStatus);
    }

    [AvaloniaFact]
    public async Task Closing_a_drawer_during_entrance_does_not_cover_a_new_dialog()
    {
        var (window, host) = CreateHost();
        var drawer = ShowDrawer(host);
        drawer.Close();
        var exiting = host.Children.ToArray();
        var next = ShowDialog(host, "C");
        var mask = host.Children.OfType<PureRectangle>().Single(m => !exiting.Contains(m));

        Assert.True(host.IsInModalStatus);
        Assert.True(mask.ZIndex < next.ZIndex);
        Assert.False(drawer.IsHitTestVisible);
        Assert.All(exiting, child => Assert.False(child.IsHitTestVisible));
        await Pump(TimeSpan.FromMilliseconds(50));
        Assert.Same(mask, FindHostChild(window.InputHitTest(new Point(790, 20)) as Visual, host));

        await Pump(TimeSpan.FromMilliseconds(1200));

        Assert.False(host.Children.Contains(drawer),
            $"Drawer remained at left={Canvas.GetLeft(drawer)}, bounds={drawer.Bounds}, hit={drawer.IsHitTestVisible}; " +
            $"children={string.Join(", ", host.Children.Select(c => $"{c.GetType().Name}@{c.ZIndex}:{c.Opacity:0.00}"))}");
        Assert.Contains(next, host.Children);
        Assert.True(host.IsInModalStatus);
        window.Close();
        Assert.Empty(host.Children);
    }

    [AvaloniaFact]
    public void Non_modal_drawer_does_not_clear_modal_status_with_animations_disabled()
    {
        var (window, host) = CreateHost();
        host.IsAnimationDisabled = true;
        var dialog = ShowDialog(host, "A");
        OverlayDrawer.ShowCustom(new Border(), null, host.HostId);
        host.Children.OfType<CustomDrawerControl>().Single().Close();
        Assert.True(host.IsInModalStatus);
        Assert.Equal(2, host.Children.Count);
        dialog.Close();
        Assert.Empty(host.Children);
        Assert.False(host.IsInModalStatus);
        window.Close();
    }

    [AvaloniaFact]
    public void Detaching_host_completes_open_and_already_closing_overlays()
    {
        var (window, host) = CreateHost();
        var firstTask = OverlayDialog.ShowCustomAsync<object>(new Border(), null, host.HostId);
        var first = host.Children.OfType<CustomDialogControl>().Single();
        var drawerTask = OverlayDrawer.ShowCustomAsync<object>(new Border { Width = 250 }, null, host.HostId);
        var drawer = host.Children.OfType<CustomDrawerControl>().Single();
        var lastTask = OverlayDialog.ShowCustomAsync<object>(new Border(), null, host.HostId);

        first.Close();
        drawer.Close();
        window.Close();

        Assert.True(firstTask.IsCompleted);
        Assert.True(drawerTask.IsCompleted);
        Assert.True(lastTask.IsCompleted);
        Assert.Empty(host.Children);
        Assert.False(host.IsInModalStatus);
    }

    private static (Window, OverlayDialogHost) CreateHost()
    {
        var host = new OverlayDialogHost { HostId = Guid.NewGuid().ToString() };
        var window = new Window { Width = 800, Height = 600, Content = host };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (window, host);
    }

    private static CustomDialogControl ShowDialog(OverlayDialogHost host, string name)
    {
        _ = OverlayDialog.ShowCustomAsync<object>(new Border { Name = name }, null, host.HostId);
        return host.Children.OfType<CustomDialogControl>().Last();
    }

    private static CustomDrawerControl ShowDrawer(OverlayDialogHost host)
    {
        _ = OverlayDrawer.ShowCustomAsync<object>(new Border { Width = 250 }, null, host.HostId);
        return host.Children.OfType<CustomDrawerControl>().Single();
    }

    private static Control? FindHostChild(Visual? visual, OverlayDialogHost host) =>
        visual?.GetSelfAndVisualAncestors().OfType<Control>()
            .FirstOrDefault(c => ReferenceEquals(c.GetVisualParent(), host));

    private static async Task Pump(TimeSpan duration)
    {
        var timer = System.Diagnostics.Stopwatch.StartNew();
        while (timer.Elapsed < duration)
        {
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(16);
        }
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }
}
