# NTokenizers.Extensions.Spectre.Console
**Stream-capable** Spectre.Console rendering extensions for NTokenizers (XML, JSON, Markdown, TypeScript, CSS, HTML, C#, SQL, TOML, C, C++, Go, Java, Kotlin, Python, Rust and Swift), Style-rich console syntax highlighting

This library builds on:
- **[Spectre.Console](https://spectreconsole.net/)** for advanced console rendering
- **[NTokenizers](https://github.com/crwsolutions/NTokenizers)** for modular, stream‑based tokenization

Together, they enable expressive syntax highlighting directly in the console.

> [!WARNING]
>
> **Version 4.0 is a breaking release**: it upgrades to NTokenizers v10, whose capture API split makes the `Write*` stream methods return `Task`/`void` instead of the parsed source — the new `Write*AndReturnSource(Async)` variants return it on request. The never-emitted `MarkdownStyles` members `Emphasis`, `DefinitionTerm`, `DefinitionDescription` and `Abbreviation` are gone. Upgrading from 3.x? Read the [v3 → v4 migration guide](https://crwsolutions.github.io/NTokenizers.Extensions.Spectre.Console/migrating-v3-v4).

```csharp
await AnsiConsole.Console.WriteMarkdownAsync(stream);
```

> **Especially suitable for parsing AI chat streams**, NTokenizers excels at processing real-time tokenized data from AI models, enabling efficient handling of streaming responses and chat conversations without buffering entire responses.
> 
> Check out the [AI Example](https://crwsolutions.github.io/NTokenizers.Extensions.Spectre.Console/ai) to learn more about that.

## Example: Writing a 'simple' string

```csharp
var help = """"
           #### Some extra instructions to accomodate multiline input:
           |Command|Description|
           |**Shift-Enter**|to place a soft new line|
           |**Ctrl-B**|to paste multiline, do not use **Ctrl-V**, because that will input a _<Enter>_'s|
           |**bye**|type bye to end the chat session|
           |**clear**|type clear to clear the chat history|
           """";

AnsiConsole.Console.WriteMarkdown(help);
```

Check out the documentation [Here](https://crwsolutions.github.io/NTokenizers.Extensions.Spectre.Console/).
