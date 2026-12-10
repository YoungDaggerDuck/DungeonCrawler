# 0002: Which native libraries are built, and from where

- **Status:** accepted
- **Date:** 2026-12-10

## Context

The guide (§3) says: "FNA's native libraries (SDL3, FNA3D and the rest) are built from source by a script. CI
caches them by FNA's commit." FNA's project binds five native libraries: SDL3, FNA3D, FAudio, Theorafile and
dav1dfile. FNA carries the source of all but SDL3 as its own submodules; SDL3 is a separate project.

.NET loads a native library the first time one of its functions is called, not when the program starts.

## Decision

- **Only SDL3 and FNA3D are built.** FAudio is behind FNA's `SoundEffect` and `Song` classes, and Theorafile and
  dav1dfile are behind its video player. The game uses none of those: sound will go through SDL3's audio stream
  directly (guide §10), and there is no video. A library that is never called is never loaded, so it need not
  exist.
- **SDL3's source is fetched by the script** at a release tag named in the script (`release-3.4.22`), into
  `build/natives/src/SDL`, and checked against the tag's commit so that a moved tag is caught. It is not a third
  submodule: `lib/` stays as the guide describes it, FNA and StbTrueTypeSharp only, and nobody who only reads the
  code has to clone SDL.
- FNA3D is built from FNA's own submodule, so it always matches FNA's release tag.
- The result is `build/natives/<os>-<arch>/`: the two libraries under the names FNA's `FNA.dll.config` maps to
  (`libSDL3.so.0`, `libFNA3D.so.0`; `SDL3.dll`, `FNA3D.dll`), and their licences.
- The result carries a stamp: FNA's commit, SDL's commit and the hash of the script. The script does nothing when
  the stamp matches, and CI caches by the same stamp.

## Consequences

- A native build is about three minutes on two cores, once.
- If sound is ever moved onto FAudio, or video is wanted, that library is added to the script.
- Raising SDL3 is a change to two lines of the script (the tag and its commit).
- On Windows the script has not been run by hand: CI is its first and only proof.
