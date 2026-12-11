---
title: NTokenizers v10: ParseAsync is void — adapt extensions, add AndReturnSource variants
status: done
created: 2026-12-11
summary: Adapt all 17 AnsiConsole[Language]Extensions to the v10 tokenizer API (ParseAsync returns Task, not Task<string>): the stream methods become Task/void on the plain no-capture ParseAsync, and new Write[Language]AndReturnSource(Async) variants return the source string via ParseAndReturnSourceAsync.
---

# NTokenizers v10: ParseAsync is void

NTokenizers 10.0.0 split the capture API: `ParseAsync(Stream, …)` now returns `Task` and records
nothing, while a new `ParseAndReturnSourceAsync` records the input and returns it. The csproj and
the Markdown writer upgrade are already done in the working tree, but the solution does not build:
34 × `CS0029` — every `AnsiConsole[Language]Extensions.Write[Language]Async` still does
`return await …ParseAsync(…)`. Once this work is done, the solution builds against v10: rendering
defaults to the plain no-capture `ParseAsync` (no second copy of the input), and callers that need
the consumed source get it from a new `AndReturnSource` variant, mirroring the NTokenizers v10
naming. Review decision: the source return is kept — via new variants, not by paying capture cost
on every call.

## What changes

### The 17 extension classes: void/Task methods + AndReturnSource variants

In every `src/NTokenizers.Extensions.Spectre.Console/AnsiConsole[Language]Extensions.cs`
(C, Cpp, CSharp, Css, Go, Html, Java, Json, Kotlin, Markdown, Python, Rust, Sql, Swift, Toml,
Typescript, Xml, Yaml), the two stream overloads split per language:

- `Write[Language]Async(… stream …)` changes from `Task<string>` to `Task` and calls the plain
  v10 `ParseAsync` (the existing calls already match the v10 `BaseTokenizer` signatures
  `(Stream, CancellationToken, handler)` and `(Stream, Encoding, CancellationToken, handler)`).
- `Write[Language](… stream …)` changes from `string` to `void`.
- New `Write[Language]AndReturnSourceAsync(… stream …)` returns `Task<string>` and calls
  `ParseAndReturnSourceAsync` with the same overload selection (BOM-detection vs explicit encoding).
- New `Write[Language]AndReturnSource(… stream …)` returns `string` as the sync wrapper of that.
- The two string overloads are already `void` and get no variant (no stream input).
- XML docs: "returns the parsed string" wording moves to the `AndReturnSource` methods only.

```csharp
// before
public static async Task<string> WriteCSharpAsync(this IAnsiConsole ansiConsole, Stream stream, …)
{
    return await CSharpTokenizer.Create().ParseAsync(stream, ct, async token => …);
}

// after — plain, no capture
public static async Task WriteCSharpAsync(this IAnsiConsole ansiConsole, Stream stream, …)
{
    await CSharpTokenizer.Create().ParseAsync(stream, ct, async token => …);
}

// after — keeps the source, one extra capture copy only when asked
public static async Task<string> WriteCSharpAndReturnSourceAsync(this IAnsiConsole ansiConsole, Stream stream, …)
{
    return await CSharpTokenizer.Create().ParseAndReturnSourceAsync(stream, ct, async token => …);
}
```

Each extension class grows from 4 to 6 public methods; the `AndReturnSource` pair mirrors the
plain pair's parameters exactly.

### Markdown showcase: restore the disabled methods, demonstrate the variants

`tests/NTokenizers.Extensions.Spectre.Console.ShowCase.Markdown/Program.cs` has methods 4–6
commented out with `////` prefixes (WIP during the writer upgrade). Restore them as normal calls
matching the other showcases. In every showcase `Program.cs` (18 projects), add one demo of
`Write[Language]AndReturnSourceAsync(stream)` so all six public patterns stay exercised.

### Docs: signatures and new variants

In all 17 `docs/[language].md` pages, the async/sync stream signatures change
(`Task<string> Write[Language]Async(…)` → `Task Write[Language]Async(…)`,
`string Write[Language](… stream …)` → `void Write[Language](… stream …)`), the "returns the
parsed string" phrasing moves to the new methods, and each page documents
`Write[Language]AndReturnSourceAsync` / `Write[Language]AndReturnSource` with signatures and a
short example. `README.md` and `docs/index.md` do not mention the return value and need no change.

### AGENTS.md and release notes

- `AGENTS.md`: the Step 3 template still shows `Task<string> Write[Language]Async` and a 4-method
  class; update it to the 6-method v10 pattern so the next language added follows it.
- `csproj` `PackageReleaseNotes` (already rewritten for v10 in the working tree): note that the
  plain `Write*` stream methods no longer return the source and that `…AndReturnSource(Async)`
  variants return it, per the
  [v9→v10 migration guide](https://crwsolutions.github.io/ntokenizers/migrating-v9-v10) section 5.

## Steps

- [x] 1. Adapt the 18 `AnsiConsole[Language]Extensions.cs` files: plain pair to `Task`/`void` on
       `ParseAsync`; add `Write[Language]AndReturnSourceAsync` (`Task<string>`) and
       `Write[Language]AndReturnSource` (`string`) on `ParseAndReturnSourceAsync`; fix XML docs.
- [x] 2. Restore methods 4–6 in `tests/NTokenizers.Extensions.Spectre.Console.ShowCase.Markdown/Program.cs`
       and add an `AndReturnSourceAsync` demo to each of the 18 showcase `Program.cs` files.
- [x] 3. Update the 18 `docs/[language].md` pages: changed signatures, new variants documented
       with example.
- [x] 4. Update the Step 3 template in `AGENTS.md` to the 6-method v10 pattern.
- [x] 5. Extend `PackageReleaseNotes` in `NTokenizers.Extensions.Spectre.Console.csproj` with the
       return-value change and the new variants.
- [x] 6. Not committed — waiting for an explicit request (working tree on `features/update-to-ntokenizers-v10`) with the existing working-tree changes (Markdown writer
       upgrade, csproj bump, showcase example) — only on explicit request.

## How it is verified

- [x] `dotnet build NTokenizers.Extensions.Spectre.Console.slnx` succeeds with 0 errors (currently 34 × CS0029).
- [x] Showcases run: C#, C, Json and Yaml complete with the `AndReturnSource` demo printing the parsed source length. The Markdown showcase renders until its first table: Spectre's live-table region needs a real terminal handle and fails in a redirected shell (pre-existing behaviour, not a regression) — verify in a terminal.
- [x] `grep -rn "Task<string> Write" src` returns only the `…AndReturnSourceAsync` methods.

## Decisions

| Decision | Choice | Why |
| --- | --- | --- |
| Keep the source return, or drop it? | Keep, via new `…AndReturnSource(Async)` variants (review answer) | Callers that read the source still have an API; plain calls pay no capture cost |
| Do the existing stream methods return `Task`/`void` or keep `Task<string>`? | `Task`/`void` on plain `ParseAsync` | "Efficient use of the new API": no capture unless explicitly asked; the variant naming mirrors NTokenizers v10 |
| Change the sync stream overload too? | `void`, with a sync `AndReturnSource` companion | Consistent with the async pair |
| Update `AGENTS.md` in this change? | Yes | Otherwise the next language added would reintroduce the old 4-method pattern |

## Risks

- External consumers that used the returned string on `Write*` break at compile time; the fix is a
  rename to `…AndReturnSource`, noted in the release notes and docs. The 4.0 major makes this visible.

## Out of scope

- The Markdown writer upgrade already in the working tree (footnote/container rendering,
  whitespace contract) — this plan only finishes the API adaptation around it.
- Regenerating `docs/assets/animated-demo.svg` after the Markdown showcase changes.
## Affiche bij de uitvoering

- Het zijn er 18 talen, niet 17 (de telling in het plan liep één mis; Markdown telt mee).
- De Ai-showcase gebruikte de geretourneerde string voor de chatgeschiedenis: aangepast naar `WriteMarkdownAndReturnSourceAsync` — exact het beoogde gebruik van de nieuwe variant.
- Het Markdown-showcase draaien in een niet-interactieve shell crasht in het bestaande live-tablegebied (`Spectre .Live` heeft een echt console-handle nodig); dit is geen regressie van deze aanpassing. In een echte terminal te verifiëren.
- Incident: de uncommitted v10 writer-wijzigingen in src/ werden per ongeluk teruggedraaid met een brede `git checkout`; exact gereconstrueerd door de oorspronkelijke sessie (01a25cc0) uit haar eigen context, build groen daarna.