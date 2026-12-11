---
layout: default
title: "Home"
---

# NTokenizers.Extensions.Spectre.Console

The **NTokenizers.Extensions.Spectre.Console** library provides advanced syntax highlighting using Spectre.Console for XML, JSON, Markdown, TypeScript, JavaScript, CSS, HTML, C#, SQL, TOML, C, C++, Go, Java, Kotlin, Python, Rust, and Swift.

<blockquote class="warning">
  <b>Warning</b><br/><br/>
  <b>Version 4.0 is a breaking release</b>: it upgrades to NTokenizers v10, whose capture API split makes the <code>Write*</code> stream methods return <code>Task</code>/<code>void</code> instead of the parsed source — the new <code>Write*AndReturnSource(Async)</code> variants return it on request. The never-emitted <code>MarkdownStyles</code> members <code>Emphasis</code>, <code>DefinitionTerm</code>, <code>DefinitionDescription</code> and <code>Abbreviation</code> are gone. Upgrading from 3.x? Read the <a href="/NTokenizers.Extensions.Spectre.Console/migrating-v3-v4">v3 → v4 migration guide</a>.
</blockquote>

## Showcase

![Animated Demo](assets/animated-demo.svg)

This library builds on:
- **[Spectre.Console](https://spectreconsole.net/)** for advanced console rendering
- **[NTokenizers](https://github.com/crwsolutions/NTokenizers)** for modular, stream‑based tokenization

Together, they enable expressive syntax highlighting directly in the console.

## Example Usage

```csharp
await AnsiConsole.Console.WriteMarkdownAsync(stream);
```

> **Especially (but not only!) suitable for parsing AI chat streams**, NTokenizers excels at processing real-time tokenized data from AI models, enabling efficient handling of streaming responses and chat conversations without buffering entire responses.
>
> Check out [AI Example](ai) for an HowTo.

## Token visualization demo

[Watch on YouTube](https://www.youtube.com/watch?v=o4LR8MxP3rg)

## Ai demo

[Watch on YouTube](https://www.youtube.com/watch?v=NleKdlooc_0)

## String output

```csharp
var result = await AnsiConsole.Console.WriteMarkdownAndReturnSourceAsync(stream);
```

In addition to writing to the console, the consumed input is returned. The plain `WriteMarkdownAsync` renders without capturing the source — use the `...AndReturnSource` variant when you need the string.

## Writing a 'simple' string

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
