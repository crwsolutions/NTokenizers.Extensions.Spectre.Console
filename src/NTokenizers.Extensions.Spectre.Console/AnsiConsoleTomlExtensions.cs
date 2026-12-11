using System.Text;
using NTokenizers.Extensions.Spectre.Console.Styles;
using NTokenizers.Extensions.Spectre.Console.Writers;
using NTokenizers.Toml;
using Spectre.Console;

namespace NTokenizers.Extensions.Spectre.Console;

/// <summary>
/// Provides extension methods for writing TOML content to the console with syntax highlighting.
/// This class enables style-rich console output for TOML data using the Spectre.Console library
/// and NTokenizers for tokenization.
/// </summary>
public static class AnsiConsoleTomlExtensions
{
    /// <summary>
    /// Writes TOML content from a stream to the console with custom styling.
    /// </summary>
    /// <param name="ansiConsole">The console to write to.</param>
    /// <param name="stream">The stream containing TOML content.</param>
    /// <param name="tomlStyles">The styles to use for TOML token coloring.</param>
    /// <param name="encoding">The character encoding to use. If null, encoding will be detected from the stream's byte order mark (BOM).</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    public static async Task WriteTomlAsync(this IAnsiConsole ansiConsole, Stream stream, TomlStyles? tomlStyles = null, Encoding? encoding = null, CancellationToken ct = default)
    {
        var tomlWriter = new TomlWriter(ansiConsole, tomlStyles ?? TomlStyles.Default);
        if (encoding is null)
        {
            // Call overload without encoding to preserve BOM detection
            await TomlTokenizer.Create().ParseAsync(
                stream,
                ct,
                tomlWriter.WriteToken
            );
        }
        else
        {
            // Call overload with encoding and cancellation token
            await TomlTokenizer.Create().ParseAsync(
                stream,
                encoding,
                ct,
                tomlWriter.WriteToken
            );
        }
    }

    /// <summary>
    /// Writes TOML content from a stream to the console with custom styling.
    /// </summary>
    /// <param name="ansiConsole">The console to write to.</param>
    /// <param name="stream">The stream containing TOML content.</param>
    /// <param name="tomlStyles">The styles to use for TOML token coloring.</param>
    /// <param name="encoding">The character encoding to use. If null, encoding will be detected from the stream's byte order mark (BOM).</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    public static void WriteToml(this IAnsiConsole ansiConsole, Stream stream, TomlStyles? tomlStyles = null, Encoding? encoding = null, CancellationToken ct = default)
    {
        WriteTomlAsync(ansiConsole, stream, tomlStyles, encoding, ct).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Writes TOML content from a stream to the console with custom styling and returns the parsed source string.
    /// </summary>
    /// <param name="ansiConsole">The console to write to.</param>
    /// <param name="stream">The stream containing TOML content.</param>
    /// <param name="tomlStyles">The styles to use for TOML token coloring.</param>
    /// <param name="encoding">The character encoding to use. If null, encoding will be detected from the stream's byte order mark (BOM).</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>A task representing the asynchronous operation with the parsed source string.</returns>
    public static async Task<string> WriteTomlAndReturnSourceAsync(this IAnsiConsole ansiConsole, Stream stream, TomlStyles? tomlStyles = null, Encoding? encoding = null, CancellationToken ct = default)
    {
        var tomlWriter = new TomlWriter(ansiConsole, tomlStyles ?? TomlStyles.Default);
        if (encoding is null)
        {
            // Call overload without encoding to preserve BOM detection
            return await TomlTokenizer.Create().ParseAndReturnSourceAsync(
                stream,
                ct,
                tomlWriter.WriteToken
            );
        }
        else
        {
            // Call overload with encoding and cancellation token
            return await TomlTokenizer.Create().ParseAndReturnSourceAsync(
                stream,
                encoding,
                ct,
                tomlWriter.WriteToken
            );
        }
    }

    /// <summary>
    /// Writes TOML content from a stream to the console with custom styling and returns the parsed source string.
    /// </summary>
    /// <param name="ansiConsole">The console to write to.</param>
    /// <param name="stream">The stream containing TOML content.</param>
    /// <param name="tomlStyles">The styles to use for TOML token coloring.</param>
    /// <param name="encoding">The character encoding to use. If null, encoding will be detected from the stream's byte order mark (BOM).</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The parsed source string.</returns>
    public static string WriteTomlAndReturnSource(this IAnsiConsole ansiConsole, Stream stream, TomlStyles? tomlStyles = null, Encoding? encoding = null, CancellationToken ct = default)
    {
        return WriteTomlAndReturnSourceAsync(ansiConsole, stream, tomlStyles, encoding, ct).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Writes TOML content from a string to the console with default styling.
    /// </summary>
    /// <param name="ansiConsole">The console to write to.</param>
    /// <param name="value">The TOML string to write.</param>
    public static void WriteToml(this IAnsiConsole ansiConsole, string value) =>
        WriteToml(ansiConsole, value, TomlStyles.Default);

    /// <summary>
    /// Writes TOML content from a string to the console with custom styling.
    /// </summary>
    /// <param name="ansiConsole">The console to write to.</param>
    /// <param name="value">The TOML string to write.</param>
    /// <param name="tomlStyles">The styles to use for TOML token coloring.</param>
    public static void WriteToml(this IAnsiConsole ansiConsole, string value, TomlStyles tomlStyles)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(value));
        WriteTomlAsync(ansiConsole, stream, tomlStyles, Encoding.UTF8, default).GetAwaiter().GetResult();
    }
}