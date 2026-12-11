# 0005: The builds players download are self-contained, and CI publishes them as artifacts

- **Status:** accepted; the owner has been asked to confirm both halves
- **Date:** 2026-12-10

## Context

The brief asks that CI "publish a Windows and a Linux build that I can download and run". There are two ways to
make one:

- **Self-contained**: the folder carries the .NET runtime. It runs on a machine with nothing installed. To make
  it, the SDK downloads the .NET runtime for the target system from nuget.org (a "runtime pack").
- **Framework-dependent**: the folder is small, and the player must install the .NET 10 runtime first.

The rule "no NuGet packages" is about what the game is built from: .NET, FNA and our own code. A runtime pack is
.NET itself, in the only form the SDK ships it for this purpose.

"Publish" could also mean a release page that anyone can reach. What is published, and to whom, is the owner's
to decide.

## Decision

- `tools/package.sh` makes a **self-contained** build for the system it runs on, adds the licences of everything
  shipped, and starts the result once with `--shot` to prove it runs.
- Only this packaging step uses the network. Building and testing never do: `nuget.config` clears every package
  source, so a build cannot reach the network even by mistake, and `tools/package.sh` names nuget.org on its own
  command line for the one download it needs.
- `tools/package.sh --local` makes a framework-dependent build instead, so the script can be tried offline.
- CI uploads each package as an **artifact of the workflow run**: Linux as a `.tar.gz` (an artifact zip alone
  would lose the executable bit), Windows as the folder. Artifacts can be downloaded by whoever can see the
  repository, and nothing is announced anywhere.

## Consequences

- A package is about 70 MB, most of it the .NET runtime.
- The self-contained path cannot be tried where nuget.org is unreachable; CI is its proof.
- A public release page, a store page or a rolling "latest" release would each be a new decision, made by the
  owner.
