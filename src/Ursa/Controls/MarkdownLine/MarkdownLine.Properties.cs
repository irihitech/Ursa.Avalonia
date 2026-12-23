using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class MarkdownLine
{
    public static readonly StyledProperty<string?> MarkdownProperty =
        AvaloniaProperty.Register<MarkdownLine, string?>(nameof(Markdown));

    /// <summary>Parsing this text replaces the contents of <see cref="TextBlock.Inlines"/>.</summary>
    public string? Markdown
    {
        get => GetValue(MarkdownProperty);
        set => SetValue(MarkdownProperty, value);
    }

    public static readonly StyledProperty<IBrush?> CodeBackgroundProperty =
        AvaloniaProperty.Register<MarkdownLine, IBrush?>(nameof(CodeBackground));

    /// <summary>Background for inline code spans. The default is transparent.</summary>
    public IBrush? CodeBackground
    {
        get => GetValue(CodeBackgroundProperty);
        set => SetValue(CodeBackgroundProperty, value);
    }

    public static readonly StyledProperty<FontFamily?> CodeFontFamilyProperty =
        AvaloniaProperty.Register<MarkdownLine, FontFamily?>(nameof(CodeFontFamily));

    /// <summary>Font family for inline code spans.</summary>
    public FontFamily? CodeFontFamily
    {
        get => GetValue(CodeFontFamilyProperty);
        set => SetValue(CodeFontFamilyProperty, value);
    }
}
