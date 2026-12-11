---
layout: default
title: "Typescript"
---

# TypeScript/ Javascript Syntax Highlighting

The `AnsiConsoleTypescriptExtensions` class provides extension methods for `IAnsiConsole` to render TypeScript code with syntax highlighting.

> This Typescript writer also supports JavaScript since TypeScript is a superset of JavaScript.

## Methods

### WriteTypescriptAsync (Stream, default styles)

Writes TypeScript code from a stream to the console with default styling asynchronously.

```csharp
Task WriteTypescriptAsync(this IAnsiConsole ansiConsole, Stream stream)
```

**Parameters:**
- `ansiConsole`: The `IAnsiConsole` to write to.
- `stream`: The `Stream` containing TypeScript code.

### WriteTypescriptAsync (Stream, custom styles)

Writes TypeScript code from a stream to the console with custom styling asynchronously.

```csharp
Task WriteTypescriptAsync(this IAnsiConsole ansiConsole, Stream stream, TypescriptStyles typescriptStyles)
```

**Parameters:**
- `ansiConsole`: The `IAnsiConsole` to write to.
- `stream`: The `Stream` containing TypeScript code.
- `typescriptStyles`: The `TypescriptStyles` to use for styling.

### WriteTypescript (Stream, default styles)

Writes TypeScript code from a stream to the console with default styling synchronously.

```csharp
void WriteTypescript(this IAnsiConsole ansiConsole, Stream stream)
```

**Parameters:**
- `ansiConsole`: The `IAnsiConsole` to write to.
- `stream`: The `Stream` containing TypeScript code.

### WriteTypescript (Stream, custom styles)

Writes TypeScript code from a stream to the console with custom styling synchronously.

```csharp
void WriteTypescript(this IAnsiConsole ansiConsole, Stream stream, TypescriptStyles typescriptStyles)
```

**Parameters:**
- `ansiConsole`: The `IAnsiConsole` to write to.
- `stream`: The `Stream` containing TypeScript code.
- `typescriptStyles`: The `TypescriptStyles` to use for styling.

### WriteTypescriptAndReturnSourceAsync (Stream, default styles)

Writes TypeScript code from a stream to the console with default styling asynchronously and returns the parsed source string.

```csharp
Task<string> WriteTypescriptAndReturnSourceAsync(this IAnsiConsole ansiConsole, Stream stream)
```

**Parameters:**
- `ansiConsole`: The `IAnsiConsole` to write to.
- `stream`: The `Stream` containing TypeScript code.

**Returns:** A task representing the asynchronous operation with the parsed source string.

### WriteTypescriptAndReturnSourceAsync (Stream, custom styles)

Writes TypeScript code from a stream to the console with custom styling asynchronously and returns the parsed source string.

```csharp
Task<string> WriteTypescriptAndReturnSourceAsync(this IAnsiConsole ansiConsole, Stream stream, TypescriptStyles typescriptStyles)
```

**Parameters:**
- `ansiConsole`: The `IAnsiConsole` to write to.
- `stream`: The `Stream` containing TypeScript code.
- `typescriptStyles`: The `TypescriptStyles` to use for styling.

**Returns:** A task representing the asynchronous operation with the parsed source string.

### WriteTypescriptAndReturnSource (Stream, default styles)

Writes TypeScript code from a stream to the console with default styling synchronously and returns the parsed source string.

```csharp
string WriteTypescriptAndReturnSource(this IAnsiConsole ansiConsole, Stream stream)
```

**Parameters:**
- `ansiConsole`: The `IAnsiConsole` to write to.
- `stream`: The `Stream` containing TypeScript code.

**Returns:** The parsed source string.

### WriteTypescriptAndReturnSource (Stream, custom styles)

Writes TypeScript code from a stream to the console with custom styling synchronously and returns the parsed source string.

```csharp
string WriteTypescriptAndReturnSource(this IAnsiConsole ansiConsole, Stream stream, TypescriptStyles typescriptStyles)
```

**Parameters:**
- `ansiConsole`: The `IAnsiConsole` to write to.
- `stream`: The `Stream` containing TypeScript code.
- `typescriptStyles`: The `TypescriptStyles` to use for styling.

**Returns:** The parsed source string.

### WriteTypescript (string, default styles)

Writes TypeScript code from a string to the console with default styling.

```csharp
void WriteTypescript(this IAnsiConsole ansiConsole, string value)
```

**Parameters:**
- `ansiConsole`: The `IAnsiConsole` to write to.
- `value`: The TypeScript code as a string.

### WriteTypescript (string, custom styles)

Writes TypeScript code from a string to the console with custom styling.

```csharp
void WriteTypescript(this IAnsiConsole ansiConsole, string value, TypescriptStyles typescriptStyles)
```

**Parameters:**
- `ansiConsole`: The `IAnsiConsole` to write to.
- `value`: The TypeScript code as a string.
- `typescriptStyles`: The `TypescriptStyles` to use for styling.

## Example Usage

### Basic Usage with String

```csharp
using Spectre.Console;
using NTokenizers.Extensions.Spectre.Console;

var typescriptCode = """
    // Single-line comment: Declare variables
    const message = "Hello, \"world\"!"; // Escaped double quotes
    let age = 25; // Dynamic variable
    var isActive = true; // Boolean value

    /*
    Multi-line comment:
    This block showcases variable declaration,
    string manipulation, and escaping characters.
    */
    const multiLineString = `This is a multiline
    string with embedded \`special characters\`.`;

    function greet(name: string) {
        // Template literal for string interpolation
        const greeting = `Hi, ${name}!`;
        return greeting;
    }

    // Control structure: if-else statement
    if (isActive && age > 18) {
        console.log(message);
        console.log(greet("Alice"));
    } else {
        console.warn('Inactive or age is below threshold.');
    }

    // Array and map
    const numbers: number[] = [1, 2, 3, 4, 5];
    const squared = numbers.map(num => num ** 2);

    // Output using template literals
    console.log(`Squared values: ${squared.join(", ")}`);
    """;

AnsiConsole.Console.WriteTypescript(typescriptCode);
```

### Custom Styles

```csharp
using Spectre.Console;
using NTokenizers.Extensions.Spectre.Console;
using NTokenizers.Extensions.Spectre.Console.Styles;

var customTypescriptStyles = TypescriptStyles.Default;
customTypescriptStyles.Keyword = new Style(Color.Orange1);

AnsiConsole.Console.WriteTypescript(typescriptCode, customTypescriptStyles);
```

### Async with Stream

```csharp
using Spectre.Console;
using NTokenizers.Extensions.Spectre.Console;

await AnsiConsole.Console.WriteTypescriptAsync(stream);
```

### AndReturnSource with Stream

```csharp
using Spectre.Console;
using NTokenizers.Extensions.Spectre.Console;

string source = await AnsiConsole.Console.WriteTypescriptAndReturnSourceAsync(stream);
```