# 0004: StbTrueTypeSharp is compiled in as source files

- **Status:** accepted
- **Date:** 2026-12-10

## Context

`Engine.Core` reads TrueType fonts through StbTrueTypeSharp, a submodule that is never edited. Its own project
targets `netstandard2.0`, which the .NET 10 SDK can only build by downloading the .NET Standard reference package
from nuget.org. It also packs itself as a NuGet package in Release. There is no settings hook as FNA has.

## Decision

`Engine.Core.csproj` compiles `lib/StbTrueTypeSharp/src/**/*.cs` directly. The root `.editorconfig` marks
`lib/**.cs` as generated code, so that the library's own style does not trip our warnings-as-errors, without a
single `#pragma` in our code and without touching the submodule.

## Consequences

- No download, and no fifth project.
- The library's types are inside `Engine.Core.dll`, in their own namespace (`StbTrueTypeSharp`). Only `Font`
  uses them.
- If a new release of the library produces a compiler warning that "generated code" does not silence, the
  diagnostic is switched off for `lib/**.cs` in `.editorconfig`, never in the library.
