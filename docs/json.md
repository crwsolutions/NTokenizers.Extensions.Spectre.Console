---
layout: default
title: "Json"
---

# JSON Syntax Highlighting

The `AnsiConsoleJsonExtensions` class provides extension methods for writing JSON content to the console with syntax highlighting.

## Methods

### WriteJsonAsync (Stream, default styles)

Writes JSON content from a stream to the console with default styling asynchronously.

```csharp
Task WriteJsonAsync(this IAnsiConsole ansiConsole, Stream stream)
```

**Parameters:**
- `ansiConsole`: The console to write to.
- `stream`: The stream containing JSON content.

### WriteJsonAsync (Stream, custom styles)

Writes JSON content from a stream to the console with custom styling asynchronously.

```csharp
Task WriteJsonAsync(this IAnsiConsole ansiConsole, Stream stream, JsonStyles jsonStyles)
```

**Parameters:**
- `ansiConsole`: The console to write to.
- `stream`: The stream containing JSON content.
- `jsonStyles`: The styles to use for JSON token coloring.

### WriteJson (Stream, default styles)

Writes JSON content from a stream to the console with default styling synchronously.

```csharp
void WriteJson(this IAnsiConsole ansiConsole, Stream stream)
```

**Parameters:**
- `ansiConsole`: The console to write to.
- `stream`: The stream containing JSON content.

### WriteJson (Stream, custom styles)

Writes JSON content from a stream to the console with custom styling synchronously.

```csharp
void WriteJson(this IAnsiConsole ansiConsole, Stream stream, JsonStyles jsonStyles)
```

**Parameters:**
- `ansiConsole`: The console to write to.
- `stream`: The stream containing JSON content.
- `jsonStyles`: The styles to use for JSON token coloring.

### WriteJsonAndReturnSourceAsync (Stream, default styles)

Writes JSON content from a stream to the console with default styling asynchronously and returns the parsed source string.

```csharp
Task<string> WriteJsonAndReturnSourceAsync(this IAnsiConsole ansiConsole, Stream stream)
```

**Parameters:**
- `ansiConsole`: The console to write to.
- `stream`: The stream containing JSON content.

**Returns:** A task representing the asynchronous operation with the parsed source string.

### WriteJsonAndReturnSourceAsync (Stream, custom styles)

Writes JSON content from a stream to the console with custom styling asynchronously and returns the parsed source string.

```csharp
Task<string> WriteJsonAndReturnSourceAsync(this IAnsiConsole ansiConsole, Stream stream, JsonStyles jsonStyles)
```

**Parameters:**
- `ansiConsole`: The console to write to.
- `stream`: The stream containing JSON content.
- `jsonStyles`: The styles to use for JSON token coloring.

**Returns:** A task representing the asynchronous operation with the parsed source string.

### WriteJsonAndReturnSource (Stream, default styles)

Writes JSON content from a stream to the console with default styling synchronously and returns the parsed source string.

```csharp
string WriteJsonAndReturnSource(this IAnsiConsole ansiConsole, Stream stream)
```

**Parameters:**
- `ansiConsole`: The console to write to.
- `stream`: The stream containing JSON content.

**Returns:** The parsed source string.

### WriteJsonAndReturnSource (Stream, custom styles)

Writes JSON content from a stream to the console with custom styling synchronously and returns the parsed source string.

```csharp
string WriteJsonAndReturnSource(this IAnsiConsole ansiConsole, Stream stream, JsonStyles jsonStyles)
```

**Parameters:**
- `ansiConsole`: The console to write to.
- `stream`: The stream containing JSON content.
- `jsonStyles`: The styles to use for JSON token coloring.

**Returns:** The parsed source string.

### WriteJson (string, default styles)

Writes JSON content from a string to the console with default styling.

```csharp
void WriteJson(this IAnsiConsole ansiConsole, string value)
```

**Parameters:**
- `ansiConsole`: The console to write to.
- `value`: The JSON string to write.

### WriteJson (string, custom styles)

Writes JSON content from a string to the console with custom styling.

```csharp
void WriteJson(this IAnsiConsole ansiConsole, string value, JsonStyles jsonStyles)
```

**Parameters:**
- `ansiConsole`: The console to write to.
- `value`: The JSON string to write.
- `jsonStyles`: The styles to use for JSON token coloring.

## Example Usage

### Basic Usage with String

```csharp
using Spectre.Console;
using NTokenizers.Extensions.Spectre.Console;

var jsonString = """
    {
        "glossary": {
            "title": "example glossary",
            "GlossDiv": {
                "title": "S",
                "GlossList": {
                    "GlossEntry": {
                        "ID": "SGML",
                        "SortAs": "SGML",
                        "GlossTerm": "Standard Generalized Markup Language",
                        "Acronym": "SGML",
                        "Abbrev": "ISO 8879:1986",
                        "GlossDef": {
                            "para": "A meta-markup language, used to create markup languages such as DocBook.",
                            "GlossSeeAlso": ["GML", "XML"]
                        },
                        "GlossSee": "markup"
                    }
                }
            }
        }
    }
    """;

AnsiConsole.Console.WriteJson(jsonString);
```

### Custom Styles

```csharp
using Spectre.Console;
using NTokenizers.Extensions.Spectre.Console;
using NTokenizers.Extensions.Spectre.Console.Styles;

var customJsonStyles = JsonStyles.Default;
customJsonStyles.PropertyName = new Style(Color.Orange1);

AnsiConsole.Console.WriteJson(jsonString, customJsonStyles);
```

### Async with Stream

```csharp
using Spectre.Console;
using NTokenizers.Extensions.Spectre.Console;

await AnsiConsole.Console.WriteJsonAsync(stream);
```

### AndReturnSource with Stream

```csharp
using Spectre.Console;
using NTokenizers.Extensions.Spectre.Console;

string source = await AnsiConsole.Console.WriteJsonAndReturnSourceAsync(stream);
```