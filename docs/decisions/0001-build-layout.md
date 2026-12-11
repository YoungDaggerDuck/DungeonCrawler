# 0001: The layout of the build

- **Status:** accepted
- **Date:** 2026-12-10

## Context

The engine guide (§3) fixes the four projects, the folders and the shared build properties. It leaves open where
built files go, which solution format to use, and what the scripts are written in.

## Decision

- Shared properties are in one `Directory.Build.props` at the root: `net10.0`, `Nullable`, `ImplicitUsings`,
  `TreatWarningsAsErrors`, `Deterministic`, `InvariantGlobalization`, `AllowUnsafeBlocks`.
- Everything that is built goes under `build/` (the SDK's artifacts layout, `UseArtifactsOutput`): `build/bin`,
  `build/obj`, and our own `build/natives`, `build/shots` and `build/package`. `build/` is not in git.
- The solution is `sandbox.slnx`, the XML solution format that .NET 10 reads and writes by default.
- Scripts are bash, in `tools/`. On Windows they run in Git Bash, which every Windows CI runner and every git
  installation has. One language for both systems means one script to keep right.
- The executable is called `sandbox` (the project is `Game.Client`), because the window and the data folder are
  called that until the game has a name. Renaming it is one line in `Game.Client.csproj` and one constant in
  `App.cs`.
- Namespaces are `Engine.*` for both engine projects and `Game.*` for both game projects.

## Consequences

- The tree stays clean, and "delete `build/`" is a full clean. FNA's own project is the one exception: it writes
  to `lib/FNA/bin` and `lib/FNA/obj_core`, which FNA's own `.gitignore` covers.
- A project that opens a window sets `UsesNatives`, and `Directory.Build.targets` copies the native libraries
  beside its executable.
- The namespace `Game` hides FNA's class `Game`, so that class is written `Microsoft.Xna.Framework.Game`. It is
  needed in two places (the game's window and the tests' window).
- A Windows developer needs Git Bash to run the scripts. Building in an IDE needs only `sandbox.slnx`, once the
  native libraries have been built.
