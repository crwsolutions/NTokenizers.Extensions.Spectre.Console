using System.Text;
using NTokenizers.Extensions.Spectre.Console.Styles;
using NTokenizers.Extensions.Spectre.Console.Writers;
using NTokenizers.Rust;
using Spectre.Console;

namespace NTokenizers.Extensions.Spectre.Console;

/// <summary>
/// Provides extension methods for <see cref="IAnsiConsole"/> to render Rust code with syntax highlighting.
/// </summary>
public static class AnsiConsoleRustExtensions
{
    /// <summary>
    /// Writes Rust code to the console with syntax highlighting using the specified styles.
    /// </summary>
    /// <param name="ansiConsole">The <see cref="IAnsiConsole"/> to write to.</param>
    /// <param name="stream">The stream containing Rust code to render.</param>
    /// <param name="rustStyles">The styles to use for syntax highlighting.</param>
    /// <param name="encoding">The character encoding to use. If null, encoding will be detected from the stream's byte order mark (BOM).</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    public static async Task WriteRustAsync(
        this IAnsiConsole ansiConsole, Stream stream,
        RustStyles? rustStyles = null, Encoding? encoding = null,
        CancellationToken ct = default)
    {
        var rustWriter = new RustWriter(ansiConsole, rustStyles ?? RustStyles.Default);
        if (encoding is null)
        {
            await RustTokenizer.Create().ParseAsync(
                stream, ct, rustWriter.WriteToken);
        }
        else
        {
            await RustTokenizer.Create().ParseAsync(
                stream, encoding, ct, rustWriter.WriteToken);
        }
    }

    /// <summary>
    /// Writes Rust code to the console with syntax highlighting using the specified styles.
    /// </summary>
    /// <param name="ansiConsole">The <see cref="IAnsiConsole"/> to write to.</param>
    /// <param name="stream">The stream containing Rust code to render.</param>
    /// <param name="rustStyles">The styles to use for syntax highlighting.</param>
    /// <param name="encoding">The character encoding to use. If null, encoding will be detected from the stream's byte order mark (BOM).</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    public static void WriteRust(this IAnsiConsole ansiConsole, Stream stream,
        RustStyles? rustStyles = null, Encoding? encoding = null, CancellationToken ct = default)
    {
        WriteRustAsync(ansiConsole, stream, rustStyles, encoding, ct).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Writes Rust code to the console with syntax highlighting using the specified styles and returns the parsed source string.
    /// </summary>
    /// <param name="ansiConsole">The <see cref="IAnsiConsole"/> to write to.</param>
    /// <param name="stream">The stream containing Rust code to render.</param>
    /// <param name="rustStyles">The styles to use for syntax highlighting.</param>
    /// <param name="encoding">The character encoding to use. If null, encoding will be detected from the stream's byte order mark (BOM).</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>A task representing the asynchronous operation with the parsed source string.</returns>
    public static async Task<string> WriteRustAndReturnSourceAsync(
        this IAnsiConsole ansiConsole, Stream stream,
        RustStyles? rustStyles = null, Encoding? encoding = null,
        CancellationToken ct = default)
    {
        var rustWriter = new RustWriter(ansiConsole, rustStyles ?? RustStyles.Default);
        if (encoding is null)
        {
            return await RustTokenizer.Create().ParseAndReturnSourceAsync(
                stream, ct, rustWriter.WriteToken);
        }
        else
        {
            return await RustTokenizer.Create().ParseAndReturnSourceAsync(
                stream, encoding, ct, rustWriter.WriteToken);
        }
    }

    /// <summary>
    /// Writes Rust code to the console with syntax highlighting using the specified styles and returns the parsed source string.
    /// </summary>
    /// <param name="ansiConsole">The <see cref="IAnsiConsole"/> to write to.</param>
    /// <param name="stream">The stream containing Rust code to render.</param>
    /// <param name="rustStyles">The styles to use for syntax highlighting.</param>
    /// <param name="encoding">The character encoding to use. If null, encoding will be detected from the stream's byte order mark (BOM).</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The parsed source string.</returns>
    public static string WriteRustAndReturnSource(this IAnsiConsole ansiConsole, Stream stream, RustStyles? rustStyles = null, Encoding? encoding = null, CancellationToken ct = default)
    {
        return WriteRustAndReturnSourceAsync(ansiConsole, stream, rustStyles, encoding, ct).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Writes Rust code to the console with syntax highlighting using default styles.
    /// </summary>
    /// <param name="ansiConsole">The <see cref="IAnsiConsole"/> to write to.</param>
    /// <param name="value">The Rust code to render.</param>
    public static void WriteRust(this IAnsiConsole ansiConsole, string value) =>
        WriteRust(ansiConsole, value, RustStyles.Default);

    /// <summary>
    /// Writes Rust code to the console with syntax highlighting using the specified styles.
    /// </summary>
    /// <param name="ansiConsole">The <see cref="IAnsiConsole"/> to write to.</param>
    /// <param name="value">The Rust code to render.</param>
    /// <param name="rustStyles">The styles to use for syntax highlighting.</param>
    public static void WriteRust(this IAnsiConsole ansiConsole, string value, RustStyles rustStyles)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(value));
        WriteRustAsync(ansiConsole, stream, rustStyles, Encoding.UTF8, default).GetAwaiter().GetResult();
    }
}