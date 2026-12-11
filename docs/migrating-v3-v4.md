---
layout: default
title: "Migrating v3 to v4"
---

# Migrating from v3 to v4

Version 4.0 is a breaking release. Its headline change is not here but upstream: NTokenizers 10.0.0 split the capture API — the plain `Parse`/`ParseAsync` entry points return `Task`/`void` and record nothing, while new `...AndReturnSource` variants record the input and return it. The `Write*` extensions of this library follow the same split: rendering no longer returns the parsed source, and a new `...AndReturnSource` pair does. On top of that, four `MarkdownStyles` members that no version ever emitted are gone.

| | 3.x | 4.0 |
|---|---|---|
| `Write[Language]Async(Stream, ...)` | `Task<string>` — renders and returns the parsed source | `Task` — renders only |
| `Write[Language](Stream, ...)` (sync) | `string` | `void` |
| Getting the parsed source | the return value | new `Write[Language]AndReturnSource(Async)` variants |
| `MarkdownStyles.Emphasis`, `.DefinitionTerm`, `.DefinitionDescription`, `.Abbreviation` | present, never emitted | removed |

## 1. The Write methods no longer return the source

Every `Write[Language]Async` stream overload now returns `Task`, and every `Write[Language]` stream overload returns `void`. The migration rule is one line: keep the returned string? Add `AndReturnSource` to the call. Don't? Drop the assignment.

```csharp
// 3.x — captured the source whether you read it or not
string markdown = AnsiConsole.Console.WriteMarkdown(stream);

// 4.0 — you need the source: one extra capture copy, only when asked
string markdown = AnsiConsole.Console.WriteMarkdownAndReturnSource(stream);

// 4.0 — you don't: no capture, no second copy of the input
AnsiConsole.Console.WriteMarkdown(stream);
```

The same applies to the async pair and to all 18 languages (`WriteCSharpAsync` → `WriteCSharpAndReturnSourceAsync`, `WriteJsonAndReturnSource`, and so on).

The string overloads (`Write[Language](string value)`) were always `void` and are unchanged. The plain calls are also the efficient default: NTokenizers v10 no longer pays for a capture buffer that the caller never reads.

## 2. Removed MarkdownStyles members

`MarkdownStyles.Emphasis`, `.DefinitionTerm`, `.DefinitionDescription` and `.Abbreviation` are removed. No tokenizer version ever emitted the corresponding token types, so deleting the properties (and any assignment to them) is a compile-time fix only — no rendering changes.

## Upgrade checklist

- [ ] Bump the `NTokenizers.Extensions.Spectre.Console` package reference to 4.0 (it requires NTokenizers 10.0.0)
- [ ] For every call that keeps the returned string: rename it to the `...AndReturnSource` variant; for every call that ignores it: drop the assignment (the compiler finds them all)
- [ ] Delete every assignment to `MarkdownStyles.Emphasis`, `.DefinitionTerm`, `.DefinitionDescription` and `.Abbreviation`

## What did NOT change

- The `Write[Language](string value)` overloads
- The extension method names, parameters and style types of every language
- The styles and colors of all languages except the four removed Markdown members
- Streaming: tokens still arrive one at a time and render as they are parsed