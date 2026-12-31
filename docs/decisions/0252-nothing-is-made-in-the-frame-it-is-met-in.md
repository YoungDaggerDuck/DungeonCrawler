# 0252: Nothing is made in the frame it is met in

- **Status:** accepted
- **Date:** 2026-12-31
- **Adds to:** 0174 (sheets made as the window opens), 0005 (the builds players download), guide §7.

## Context

The owner, playing: "Moving from one area to another (e.g., cave to meadow, or cave to slime with chest room - sometimes cause a like 1 frame drop?", and later: "Please also ongoingly explain to me if we can figure out what causes bugs".

A walk of 145 tiles from the cave into a meadow was timed frame by frame, each part of a frame by itself, with what the runtime compiled and allocated in it (seed 3, on a machine that draws in software and takes 20 ms for any frame). The longest frames were 414, 237, 200, 145 and 114 ms. In them, by how much each took:

- **The name of a place**, the first time it comes up: 100 to 200 ms. It stands in letters twice the interface's size with a ring round them, and the ring was found by looking, for every pixel of a letter painted four times too large, at all of a square of 51 by 51 round it.
- **The sheet a ground is painted from**, where nobody had asked for it: the sands and the bare earth of a meadow (75 to 500 ms). The caves' own were made as the window opened (0174).
- **The tables a water moves by** (50 ms each for a pond and for deep water), and the pictures of the Blushgrove, all at once (20 ms).
- **Compiling.** .NET turns a method into machine code as it is first called, and what has a loop in it badly first and well later: 1.2 of the 1.4 seconds that all the game's tables take to make are compiling, and a first pond, bird or page of the bag wants a hundred methods.

## Decision

- The ring round a letter is worked out in two walks along each column and one along each row (`Engine.Text.Widening`): the same to the last bit, some thirty times less work.
- **A rehearsal** (`Program/Rehearsal.cs`) begins with the window, on a thread behind all others: every sheet of every ground and rock, the tables of the waters, the pictures of the two great places; then every method of the game and of FNA is compiled. It calls nothing of the game's and changes nothing. Whoever wants something it is just making waits for that alone.
- **What has a loop in it is compiled well at once** (`TieredCompilationQuickJitForLoops` off, `Directory.Build.props`).
- **The build for players is compiled before it is shipped** (`PublishReadyToRun`, `tools/package.sh`), so that there the rehearsal has little left to do. For it the SDK downloads its own compiler as it downloads the runtime: in the packaging step alone, as 0005 has it.

## Consequences

- The same walk, once rehearsed: the longest frame 43 ms and the median 20, all but a few of those the software's drawing.
- **A new thing that is worked out the first time it is asked for wants a line in `Rehearsal.WorkOut`** if it takes more than some milliseconds: a table of a water, a sheet, pictures that come all at once.
- A package grows by the compiled code, some 20 MB.
- What is left in a frame that enters a new chunk is planning a plot (some 10 ms here), which is done one a tick, ahead of whoever walks there.
