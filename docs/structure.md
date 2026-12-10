# The structure guide

Where things go, and each shared pattern with the files that show it. It is a living document: a new pattern is
written in here in the same pull request that introduces it. The engine guide (`docs/engine-guide.md`) says why;
this says where.

## The projects

| Project | Holds | May use |
| --- | --- | --- |
| `src/Engine.Core` | What any pixel game needs and nothing of this game: numbers, colour, the CPU canvas, PNG, fonts, the test runner | .NET, StbTrueTypeSharp's source files |
| `src/Engine.Fna` | The half of the engine that touches the GPU and the hardware: the renderer, GPU pictures, input, the window GPU tests run in | Engine.Core, FNA |
| `src/Game.Sim` | Content, Worlds, Gen, Sim, Saves: everything that happens | Engine.Core |
| `src/Game.Client` | Art, Rendering, Ui, Audio, Input, Program: everything that is seen and heard | all of the above |
| `tests` | One executable holding every test | all of the above |

The compiler holds the lines between projects: `Game.Sim` cannot see a window, a texture or a key
(`tests/Game/LayersTests.cs` checks the project files).

Namespaces follow the folders: `Engine`, `Engine.Graphics`, `Engine.Testing`; `Game.Client` and so on. Both
engine projects share the `Engine` namespaces, so a caller does not care which half a type is in.

## Every new thing answers four questions

| Question | Place |
| --- | --- |
| What is it? | `Game.Sim/Content`: a line in a table |
| What does it do? | `Game.Sim/Sim`: the system that all of its kind go through |
| What does it look like? | `Game.Client/Art`, in a file for its subject |
| How is it shown? | `Game.Client/Rendering` or `Game.Client/Ui` |

And, where they apply: its sound (a line in a table), its save (a field with a default), its test, its docs.

## Patterns

### A file opens with a comment in prose

What the file holds, and where the rest of the thing is. One type to a file; a big type is split by subject
into partial files named `Type.Subject.cs`, and the file with the bare name is the hub.
Shown by: every file, for instance `src/Engine.Core/Testing/TestRun.cs`.

### A test is a sentence

A public static method marked `[Test]`, or `[GpuTest]` for one that takes the `Renderer2D`. Its name says what
is true, and every check carries a sentence saying what should be true. Test files mirror the source tree:
`tests/Engine/…` for the engine, `tests/Game/…` for the game. Screenshots go through `Repo.SaveShot`, into
`build/shots/`, and are looked at.
Shown by: `tests/Engine/PngTests.cs`, `tests/Engine/WindowTests.cs`, `tests/Support/Repo.cs`.

### The runner is in two halves

`Engine.Core`'s `TestRun` finds and runs tests and knows nothing of the GPU. `Engine.Fna`'s `GpuTestHost` opens
one small real window and hands each GPU test the renderer.
Shown by: `src/Engine.Core/Testing/TestRun.cs`, `src/Engine.Fna/Testing/GpuTestHost.cs`, `tests/Program.cs`.

### The command line is parsed apart from the program

`Options.Parse` turns arguments into a record and refuses mistakes with a sentence; `Program` acts on it.
Shown by: `src/Game.Client/Program/Options.cs`, `tests/Game/OptionsTests.cs`.

### Everything built goes under `build/`

Binaries, native libraries, screenshots and packages. The tree holds only what is written by hand.
Shown by: `Directory.Build.props`, `tools/build-natives.sh`.
