using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using HeadlessTest.Ursa.TestHelpers;
using UrsaControl = Ursa.Controls;

namespace HeadlessTest.Ursa.Controls.AutoCompleteBoxTests;

public class SelectionTests
{
    private static UrsaControl.AutoCompleteBox CreateBox(params string[] items) => new()
    {
        HorizontalAlignment = HorizontalAlignment.Left,
        VerticalAlignment = VerticalAlignment.Top,
        Width = 200,
        Height = 32,
        ItemsSource = items,
    };

    private static ListBox? GetDropDownList(UrsaControl.AutoCompleteBox box)
    {
        var popup = box.GetTemplateChildOfType<Popup>("PART_Popup");
        return popup?.GetLogicalDescendants().OfType<ListBox>().FirstOrDefault();
    }

    [AvaloniaFact]
    public void Selecting_Item_In_Dropdown_Should_Keep_Selection_And_Close_Dropdown()
    {
        var items = new[] { "Alpha", "Bravo", "Charlie", "Delta", "Echo" };
        var window = new Window();
        var box = CreateBox(items);
        window.Content = box;
        window.Show();
        Dispatcher.UIThread.RunJobs();

        box.Focus();
        Dispatcher.UIThread.RunJobs();
        Assert.True(box.IsDropDownOpen);

        var list = GetDropDownList(box);
        Assert.NotNull(list);
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();

        // Click the third item with real pointer input. Avalonia >= 12.1.6 commits on
        // release; older versions close the dropdown and commit as soon as focus enters it.
        var container = list.GetLogicalDescendants().OfType<ListBoxItem>()
            .FirstOrDefault(c => Equals(c.Content, "Charlie"));
        Assert.NotNull(container);
        // Compute the click position before pressing: older versions detach the popup
        // content once the dropdown closes.
        var position = container.TranslatePoint(
            new Point(container.Bounds.Width / 2, container.Bounds.Height / 2), window);
        Assert.NotNull(position);

        window.MouseDown(position.Value, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        window.MouseUp(position.Value, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.False(box.IsDropDownOpen);
        Assert.Equal("Charlie", box.SelectedItem);
        Assert.Equal("Charlie", box.Text);
    }

    [AvaloniaFact]
    public void Releasing_On_Dropdown_Padding_Should_Not_Suppress_Reopen_On_Refocus()
    {
        var window = new Window { Width = 600, Height = 400 };
        var box = CreateBox("Alpha", "Bravo", "Charlie", "Delta", "Echo");
        var other = new TextBox { Width = 100, Height = 32 };
        window.Content = new StackPanel { Children = { box, other } };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        box.Focus();
        Dispatcher.UIThread.RunJobs();
        Assert.True(box.IsDropDownOpen);

        var popup = box.GetTemplateChildOfType<Popup>("PART_Popup");
        var border = Assert.IsType<Border>(popup?.Child);
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();

        // Click the popup padding above the item list, i.e. not on a ListBoxItem.
        var position = border.TranslatePoint(new Point(10, 2.5), window);
        Assert.NotNull(position);
        window.MouseMove(position.Value);
        window.MouseDown(position.Value, MouseButton.Left);
        window.MouseUp(position.Value, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        other.Focus();
        Dispatcher.UIThread.RunJobs();
        Assert.False(box.IsDropDownOpen);

        box.Focus();
        Dispatcher.UIThread.RunJobs();
        Assert.True(box.IsDropDownOpen);
    }
}
