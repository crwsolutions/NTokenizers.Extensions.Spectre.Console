using NTokenizers.Extensions.Spectre.Console.Extensions;
using NTokenizers.Extensions.Spectre.Console.Styles;
using NTokenizers.Markdown;
using NTokenizers.Markdown.Metadata;
using Spectre.Console;

namespace NTokenizers.Extensions.Spectre.Console.Writers;

/// <summary>
/// Renders a markdown table in a live region that grows as the tokenizer streams the table's
/// content: every token is applied to the table and the region is refreshed, so the table
/// restructures in place as new rows and cells arrive. The caller must not wait for
/// <see cref="WriteAsync"/> to complete from the token callback (the tokenizer only streams the
/// table content after the callback returns); the region closes itself when the content completes.
/// </summary>
internal class MarkdownTableWriter(IAnsiConsole ansiConsole, MarkdownStyles markdownStyles)
{
    internal async Task WriteAsync(TableMetadata metadata)
    {
        var spectreTable = new Table();

        var column = -1;
        var cellParagraphs = new List<Paragraph>();
        Paragraph liveParagraph = new();

        await ansiConsole.Live(spectreTable)
        .StartAsync(async ctx =>
        {
            await metadata.ParseInlinesAsync(async inlineToken =>
            {
                if (inlineToken.TokenType == MarkdownTokenType.TableAlignments)
                {
                    HandleAlignments(spectreTable, metadata);
                }
                else if (inlineToken.TokenType == MarkdownTokenType.TableRow)
                {
                    // Handle new row
                    column = -1;

                    if (spectreTable.Columns.Count > 0)
                    {
                        cellParagraphs = Enumerable.Range(0, spectreTable.Columns.Count).Select(_ => new Paragraph()).ToList();
                        spectreTable.AddRow(new TableRow(cellParagraphs));
                    }
                }
                else if (inlineToken.TokenType == MarkdownTokenType.TableCell)
                {
                    column++;
                    if (spectreTable.Rows.Count == 0)
                    {
                        liveParagraph = new Paragraph();
                        spectreTable.AddColumn(new TableColumn(liveParagraph));
                    }
                    else
                    {
                        if (column < cellParagraphs.Count)
                        {
                            liveParagraph = cellParagraphs[column];
                        }
                    }
                }
                else // Write cell content
                {
                    WriteCell(liveParagraph, inlineToken);
                }

                ctx.Refresh();
            });

            ctx.Refresh();
        });
    }

    private void WriteCell(Paragraph liveParagraph, MarkdownToken token)
    {
        // The cell's display text is the token's resolved value: emoji shortcodes resolve to
        // the actual emoji character, footnote references render as their [^id] marker.
        var value = MarkdownInlineValue.Resolve(token);
        if (string.IsNullOrEmpty(value))
        {
            return;
        }

        var style = token.TokenType switch
        {
            MarkdownTokenType.Bold => markdownStyles.Bold,
            MarkdownTokenType.BoldItalic => markdownStyles.BoldItalic,
            MarkdownTokenType.Italic => markdownStyles.Italic,
            MarkdownTokenType.Strikethrough => markdownStyles.Strikethrough,
            MarkdownTokenType.CodeInline => markdownStyles.CodeInline,
            MarkdownTokenType.Link => markdownStyles.Link,
            MarkdownTokenType.Emoji => markdownStyles.Emoji,
            MarkdownTokenType.FootnoteReference => markdownStyles.FootnoteReference,
            _ => markdownStyles.TableCell
        };

        // Paragraph.Append renders literal text (it does not parse markup), so the value is
        // appended as-is: escaping it would double the markup characters (Markup.Escape turns
        // '[' into '[[' in Spectre.Console 0.57.x, and the literal append would show both).
        liveParagraph.Append(value, style);
    }

    private static void HandleAlignments(Table spectreTable, TableMetadata metadata)
    {
        if (metadata.Alignments == null || metadata.Alignments.Count == 0)
        {
            return;
        }

        var aligns = metadata.Alignments;

        if (spectreTable.Columns.Count == 0)
        {
            foreach (var justify in aligns)
            {
                var col = new TableColumn("")
                {
                    Alignment = justify.ToSpectreJustify()
                };
                spectreTable.AddColumn(col);
            }
        }
        else
        {
            // Case B: Columns already exist -> update only
            for (var i = 0; i < spectreTable.Columns.Count; i++)
            {
                if (i < aligns.Count)
                {
                    // Alignment provided -> apply it
                    spectreTable.Columns[i].Alignment = aligns[i].ToSpectreJustify();
                }
            }

            // Case C: More alignments than columns -> append new columns
            for (var i = spectreTable.Columns.Count; i < aligns.Count; i++)
            {
                var col = new TableColumn("")
                {
                    Alignment = aligns[i].ToSpectreJustify()
                };
                spectreTable.AddColumn(col);
            }
        }
    }
}
