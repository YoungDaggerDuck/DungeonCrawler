# 0003: FNA is built for .NET 10 through its own settings hook

- **Status:** accepted
- **Date:** 2026-12-10

## Context

`lib/FNA/FNA.Core.csproj` (release 26.12) targets `net8.0`. Building a .NET 8 library with only the .NET 10 SDK
installed makes the SDK download the .NET 8 targeting pack from nuget.org. That breaks two rules: no NuGet
packages, and a build that works offline. The submodule must not be edited.

FNA provides a hook for exactly this: its project imports `$(SolutionDir)FNA.Settings.props`, after its own
properties, if that file exists.

Two things about MSBuild got in the way and are worth knowing:

- `SolutionDir` is defined only when a solution is built. Building one project on its own leaves it empty, and
  the hook is not found.
- `dotnet build` passes its own restore-only properties (`-restoreProperty`). When any are present, MSBuild
  ignores ordinary `-property` values during restore. So a property given only with `-p` reaches the build but
  not the restore, and the restore still asks for .NET 8.
- A project that is referenced but is not in the solution is built in its default configuration (Debug), whatever
  the solution was built in.

## Decision

- `FNA.Settings.props` at the root sets FNA's `TargetFramework` to `net10.0`.
- `Directory.Build.rsp` at the root gives every build started inside the repository
  `-p:SolutionDir=<root>` and `-restoreProperty:SolutionDir=<root>`, so the hook is found whether a solution or a
  single project is built.
- `FNA.Core.csproj` is listed in `sandbox.slnx`, so that a Release build of the solution builds FNA in Release.
- `tools/package.sh` passes `SolutionDir` explicitly, because it publishes one project.

## Consequences

- One .NET for everything, no download, and the submodule is untouched.
- When FNA moves its own target on, `FNA.Settings.props` can simply stay or go.
- A hand-typed `dotnet msbuild -restore -p:Something=…` inside the repository ignores `Something` during the
  restore, because of the `-restoreProperty` line. Nothing here depends on that.
- If the hook is ever missed, the symptom is error NU1301 for `FNA.Core.csproj` (offline), or FNA quietly built
  for .NET 8 (online). `CLAUDE.md` says so under "Things that bite".
