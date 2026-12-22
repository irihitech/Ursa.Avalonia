using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Ursa.Controls;

public partial class MarkdownLine
{
    /// <summary>Defines the <see cref="Markdown"/> property.</summary>
    public static readonly StyledProperty<string?> MarkdownProperty =
        AvaloniaProperty.Register<MarkdownLine, string?>(nameof(Markdown));

    /// <summary>Defines the <see cref="CodeBackground"/> property.</summary>
    public static readonly StyledProperty<IBrush?> CodeBackgroundProperty =
        AvaloniaProperty.Register<MarkdownLine, IBrush?>(nameof(CodeBackground));

    /// <summary>Defines the <see cref="CodeFontFamily"/> property.</summary>
    public static readonly StyledProperty<FontFamily?> CodeFontFamilyProperty =
        AvaloniaProperty.Register<MarkdownLine, FontFamily?>(nameof(CodeFontFamily));

    /// <summary>
    /// Gets or sets the Markdown source text.  When set the text is parsed and
    /// the resulting inline elements replace <see cref="TextBlock.Inlines"/>.
    /// </summary>
    public string? Markdown
    {
        get => GetValue(MarkdownProperty);
        set => SetValue(MarkdownProperty, value);
    }

    /// <summary>
    /// Gets or sets the background brush applied to inline code spans
    /// (<c>`code`</c>).  Defaults to <see langword="null"/> (no background).
    /// </summary>
    public IBrush? CodeBackground
    {
        get => GetValue(CodeBackgroundProperty);
        set => SetValue(CodeBackgroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the font family applied to inline code spans
    /// (<c>`code`</c>).  Defaults to <c>Consolas, Menlo, monospace</c>.
    /// </summary>
    public FontFamily? CodeFontFamily
    {
        get => GetValue(CodeFontFamilyProperty);
        set => SetValue(CodeFontFamilyProperty, value);
    }
}
