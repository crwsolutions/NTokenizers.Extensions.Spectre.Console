using System.Text;
using NTokenizers.CSharp;
using NTokenizers.Extensions.Spectre.Console.Styles;
using NTokenizers.Extensions.Spectre.Console.Writers;
using Spectre.Console;

namespace NTokenizers.Extensions.Spectre.Console;

/// <summary>
/// Provides extension methods for <see cref="IAnsiConsole"/> to render C# code with syntax highlighting.
/// </summary>
public static class AnsiConsoleCSharpExtensions
{
    /// <summary>
    /// Writes C# code to the console with syntax highlighting using the specified styles.
    /// </summary>
    /// <param name="ansiConsole">The <see cref="IAnsiConsole"/> to write to.</param>
    /// <param name="stream">The stream containing C# code to render.</param>
    /// <param name="csharpStyles">The styles to use for syntax highlighting.</param>
    /// <param name="encoding">The character encoding to use. If null, encoding will be detected from the stream's byte order mark (BOM).</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    public static async Task WriteCSharpAsync(this IAnsiConsole ansiConsole, Stream stream, CSharpStyles? csharpStyles = null, Encoding? encoding = null, CancellationToken ct = default)
    {
        var csharpWriter = new CSharpWriter(ansiConsole, csharpStyles ?? CSharpStyles.Default);
        if (encoding is null)
        {
            // Call overload without encoding to preserve BOM detection
            await CSharpTokenizer.Create().ParseAsync(
                stream,
                ct,
                csharpWriter.WriteToken
            );
        }
        else
        {
            // Call overload with encoding and cancellation token
            await CSharpTokenizer.Create().ParseAsync(
                stream,
                encoding,
                ct,
                csharpWriter.WriteToken
            );
        }
    }

    /// <summary>
    /// Writes C# code to the console with syntax highlighting using the specified styles.
    /// </summary>
    /// <param name="ansiConsole">The <see cref="IAnsiConsole"/> to write to.</param>
    /// <param name="stream">The stream containing C# code to render.</param>
    /// <param name="csharpStyles">The styles to use for syntax highlighting.</param>
    /// <param name="encoding">The character encoding to use. If null, encoding will be detected from the stream's byte order mark (BOM).</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    public static void WriteCSharp(this IAnsiConsole ansiConsole, Stream stream, CSharpStyles? csharpStyles = null, Encoding? encoding = null, CancellationToken ct = default)
    {
        WriteCSharpAsync(ansiConsole, stream, csharpStyles, encoding, ct).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Writes C# code to the console with syntax highlighting using the specified styles and returns the parsed source string.
    /// </summary>
    /// <param name="ansiConsole">The <see cref="IAnsiConsole"/> to write to.</param>
    /// <param name="stream">The stream containing C# code to render.</param>
    /// <param name="csharpStyles">The styles to use for syntax highlighting.</param>
    /// <param name="encoding">The character encoding to use. If null, encoding will be detected from the stream's byte order mark (BOM).</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>A task representing the asynchronous operation with the parsed source string.</returns>
    public static async Task<string> WriteCSharpAndReturnSourceAsync(this IAnsiConsole ansiConsole, Stream stream, CSharpStyles? csharpStyles = null, Encoding? encoding = null, CancellationToken ct = default)
    {
        var csharpWriter = new CSharpWriter(ansiConsole, csharpStyles ?? CSharpStyles.Default);
        if (encoding is null)
        {
            // Call overload without encoding to preserve BOM detection
            return await CSharpTokenizer.Create().ParseAndReturnSourceAsync(
                stream,
                ct,
                csharpWriter.WriteToken
            );
        }
        else
        {
            // Call overload with encoding and cancellation token
            return await CSharpTokenizer.Create().ParseAndReturnSourceAsync(
                stream,
                encoding,
                ct,
                csharpWriter.WriteToken
            );
        }
    }

    /// <summary>
    /// Writes C# code to the console with syntax highlighting using the specified styles and returns the parsed source string.
    /// </summary>
    /// <param name="ansiConsole">The <see cref="IAnsiConsole"/> to write to.</param>
    /// <param name="stream">The stream containing C# code to render.</param>
    /// <param name="csharpStyles">The styles to use for syntax highlighting.</param>
    /// <param name="encoding">The character encoding to use. If null, encoding will be detected from the stream's byte order mark (BOM).</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The parsed source string.</returns>
    public static string WriteCSharpAndReturnSource(this IAnsiConsole ansiConsole, Stream stream, CSharpStyles? csharpStyles = null, Encoding? encoding = null, CancellationToken ct = default)
    {
        return WriteCSharpAndReturnSourceAsync(ansiConsole, stream, csharpStyles, encoding, ct).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Writes C# code to the console with syntax highlighting using default styles.
    /// </summary>
    /// <param name="ansiConsole">The <see cref="IAnsiConsole"/> to write to.</param>
    /// <param name="value">The C# code to render.</param>
    public static void WriteCSharp(this IAnsiConsole ansiConsole, string value) =>
        WriteCSharp(ansiConsole, value, CSharpStyles.Default);

    /// <summary>
    /// Writes C# code to the console with syntax highlighting using the specified styles.
    /// </summary>
    /// <param name="ansiConsole">The <see cref="IAnsiConsole"/> to write to.</param>
    /// <param name="value">The C# code to render.</param>
    /// <param name="csharpStyles">The styles to use for syntax highlighting.</param>
    public static void WriteCSharp(this IAnsiConsole ansiConsole, string value, CSharpStyles csharpStyles)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(value));
        WriteCSharpAsync(ansiConsole, stream, csharpStyles, Encoding.UTF8, default).GetAwaiter().GetResult();
    }
}