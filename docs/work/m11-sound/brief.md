# m11-sound: sound, built to scale

**The owner's words** (11 December 2026): "Now please work on structural and scalable setups for sound, biomes,
structures, world generation."

**Goal.** The game has sound, built as the guide's §10 describes, so that adding a sound, a family of sounds or a
song later is a line in a table or a recipe, never new plumbing. There are just enough sounds and music to prove
every part of it and to let the owner judge how it sounds.

**In scope.**
- **Offline synthesis.** A `Tape`, the gestures (knock, burst, swish, ting, grains), takes from seeds, pitch
  stray, peak.
- **The mixer.** 48 voices, a most per sound with the oldest voice giving way, a music bus and a sound bus, a
  look-ahead limiter, and fades on every start and stop.
- **The device.** SDL3's audio stream on its own thread (48 kHz, stereo, float). The game posts orders to a queue,
  carried out at the next block, and neither thread waits for the other. With no device the game is silent and
  says why. The same orders give the same samples live or offline.
- **The three layers.**
  - The simulation says what happened and where (its sound events exist already; check them).
  - Content tables say which sound a thing makes, by family (steps, strikes, breaks, places, hits).
  - The library says how each name sounds.
- **`Soundscape`.** It plays each sound from its side, fainter with distance, silent past the edge of hearing,
  with a random source of its own (never the session's).
- **Songs as text.** Bars counted, chords by name, arpeggio, bass and pad drawn from them, and the game's own
  synthesized instruments. There is one original piece for the cave and one for the title, chosen by place. They
  are placeholders for the owner to judge.
- **Volumes.** Music and sounds volumes in the settings file (with defaults), changed from the pause menu.
- **Counters.** Voices, and how hard the limiter works.
- **Renders for the owner.** Every sound's takes and both songs, written as WAV files to `build/sounds/`, with a
  short list of what each is.

**Not in scope.** Music by hour of day, footsteps by surface beyond the ground kinds that exist, a sound for
every future thing.

**Read.** CLAUDE.md, `docs/structure.md`, `docs/work/process.md`, and guide §2, §4 (layers), §7 (the frame),
§8.1–8.2, §10, §11 and §13 step 9. Then the code that raises sound events today (search for where the simulation
says a sound), and how the nearest systems are built (saving's settings, the interface's notes and orders, the
art lab's renders and measurements), so that sound follows their patterns. Read more of the guide or any decision
record whenever it helps the work fit.

**Done when**
1. The same orders give the same samples, live or offline; tests render offline. The tests measure pitch (within
   a few cents of the recipe), loudness, clicks (no step between samples above a set bound at any start, stop or
   voice stolen) and the seam where a song loops.
2. The mixer never plays more than 48 voices; a sound's most is kept by its oldest voice giving way, with a fade;
   the limiter keeps the output in [-1, 1] at a full house of loud sounds.
3. The audio thread allocates nothing per block, and neither thread waits for the other.
4. With `SDL_AUDIO_DRIVER=dummy` (CI) and with no device at all, the game runs. Without a device it is silent and
   says why, once, as a notice.
5. Every sound named anywhere (content tables, the simulation, the interface) exists in the library, and every
   sound in the library is used. Tests read both directions.
6. The world plays out the same, by hash, with and without anyone listening. The simulation draws no random
   number for sound.
7. A song with a bar too long or too short fails to load, naming the bar.
8. The volumes are saved, have defaults, and change what is heard (test offline).
9. Digging, placing, a strike, a hit, a pickup, a step, the interface's click and a level gained make sounds in
   the game.
10. The renders are in `build/sounds/` and their list is in the pull request.
11. (The owner, 11 December 2026: "footsteps should be tied to move speed - ensure that!") A step falls each
    stride walked, at the figure's footfalls, so a faster walk steps faster, a slower one slower, and standing
    still makes none; built as a step at each tile walked (`Player.Stride`), the figure's bob by the same stride.
    A test walks at several speeds (the walking skill's bonus included) and counts.

**Steps** (each about an hour, each ending green, committed and pushed, and logged in `progress.md`)
1. The offline core in `Engine.Core` (it knows nothing of the game): tape, gestures, seeded takes, the
   measurements. Tests.
2. The mixer and its order queue, offline: voices, mosts, buses, limiter, fades. Tests of 1–3 offline.
3. The device in `Engine.Fna`: SDL3's stream, its thread, no device. Test 4.
4. The library and the content families. `Soundscape` in the client: distance, edge of hearing, its own random.
   Tests 5, 6 and 9.
5. Songs as text, the instruments, the two pieces, music by place. Tests 1 (seam) and 7.
6. Volumes in the settings and the pause menu, the counters, and the renders. Tests 8 and 10.
7. Docs: decision records, CHANGELOG, CLAUDE.md (sound's things that bite), roadmap, structure.md, README.

**Decision records:** 0040 to 0044.

**Branch** `m11-sound`, from `work-process`. **Worktree** `/home/claude/dc-m11-sound`.

**For the owner:** how each sound and the two pieces sound, and the default volumes. Synthesized only: no
recorded or downloaded sound, and nothing taken from any game's sounds or music. The melodies are our own.
