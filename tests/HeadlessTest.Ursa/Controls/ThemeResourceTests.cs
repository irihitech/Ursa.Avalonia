using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Styling;
using Semi.Avalonia;
using Ursa.Controls;

namespace HeadlessTest.Ursa.Controls;

public class ThemeResourceTests
{
    [AvaloniaFact]
    public void AvatarUpdatesAnExistingInstanceWhenTheWindowThemeChanges()
    {
        var avatar = new Avatar { Classes = { "Red" } };
        var window = new Window { Content = avatar, RequestedThemeVariant = ThemeVariant.Light };
        try
        {
            window.Show();
            AssertUsesBrush(SemiTokens.Red3, avatar.Background);
            window.RequestedThemeVariant = ThemeVariant.Dark;
            AssertUsesBrush(SemiTokens.Red3, avatar.Background);

            foreach (var variant in new[] { SemiTheme.Aquatic, SemiTheme.Desert, SemiTheme.Dusk, SemiTheme.NightSky })
            {
                window.RequestedThemeVariant = variant;
                AssertUsesBrush(HighContrastTokens.ColorHighlight, avatar.Background);
                AssertUsesBrush(HighContrastTokens.ColorHighlightText, avatar.Foreground);
            }

            window.Resources["AvatarRedBackground"] = Brushes.Magenta;
            Assert.Same(Brushes.Magenta, avatar.Background);
            window.Resources.Remove("AvatarRedBackground");
            window.RequestedThemeVariant = ThemeVariant.Light;
            AssertUsesBrush(SemiTokens.Red3, avatar.Background);
        }
        finally
        {
            window.Close();
        }

        void AssertUsesBrush(string key, IBrush? actual)
        {
            Assert.True(window.TryFindResource(key, window.ActualThemeVariant, out var value));
            Assert.Same(Assert.IsAssignableFrom<ISolidColorBrush>(value), actual);
        }
    }

    [AvaloniaFact]
    public void LegacySharedDictionaryExposesPublishedSizingKeys()
    {
        var source = new Uri("avares://Ursa.Themes.Semi/Themes/Shared/_index.axaml");
        var legacy = new ResourceInclude(source) { Source = source };
        var window = new Window();
        window.Resources.MergedDictionaries.Add(legacy);
        try
        {
            window.Show();
            foreach (var variant in new[] { ThemeVariant.Light, ThemeVariant.Dark, SemiTheme.NightSky })
            {
                window.RequestedThemeVariant = variant;
                Assert.True(legacy.TryGetResource("ComboBoxPopupBorderMargin", variant, out var margin));
                Assert.Equal(new Thickness(4), Assert.IsType<Thickness>(margin));
                Assert.True(legacy.TryGetResource("AvatarMediumWidth", variant, out var width));
                Assert.Equal(48d, Assert.IsType<double>(width));
            }
        }
        finally
        {
            window.Close();
        }
    }
}
