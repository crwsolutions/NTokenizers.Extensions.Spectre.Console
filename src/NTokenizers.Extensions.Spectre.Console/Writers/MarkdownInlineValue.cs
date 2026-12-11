using NTokenizers.Markdown;
using NTokenizers.Markdown.Metadata;

namespace NTokenizers.Extensions.Spectre.Console.Writers;

/// <summary>
/// Resolves the display text of a markdown inline token. Emoji shortcodes resolve to the
/// actual emoji character(s) via <see cref="EmojiMetadata.TryGetUnicode"/> (unknown names
/// keep their verbatim value); footnote references render as their <c>[^id]</c> marker;
/// every other token passes its value through unchanged.
/// </summary>
internal static class MarkdownInlineValue
{
    /// <summary>
    /// Resolves the text to display for the given markdown token.
    /// </summary>
    /// <param name="token">The markdown token to resolve.</param>
    /// <returns>The display text for the token.</returns>
    internal static string Resolve(MarkdownToken token) => token.Metadata switch
    {
        EmojiMetadata emojiMeta when emojiMeta.TryGetUnicode(out var emoji) => emoji,
        FootnoteMetadata footnoteMeta => $"[^{footnoteMeta.Id}]",
        _ => token.Value
    };
}