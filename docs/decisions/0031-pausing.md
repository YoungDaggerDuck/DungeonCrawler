# 0031: Pausing

- **Status:** accepted
- **Date:** 2026-12-11
- **Amended:** 2026-12-11, after the interface's first and second reviews; listed under Amended below.

## Context

The guide's §7: "While paused, the simulation is not stepped and the interface still is." §8.9: save on
pausing. Escape used to close the window.

## Decision

- **Escape with nothing open, or a gamepad's Start from anywhere, pauses.** A veil of Ink covers the window and
  a menu stands in the middle: go on; the interface larger or smaller (kept in the settings file); save and quit.
  Windows open under it stay as they were.
- **No tick runs while paused, and none is caught up after**: the tick's clock is not fed while paused.
- **The game saves once as it pauses** (`Playing.Save`). A world of `--seed`, which is never kept, says so.
- **Save and quit** closes the window, which saves and lets go of the world as it closes (`Playing.Close`);
  so does the window's own close button.

## Consequences

- Escape no longer closes the window; CLAUDE.md's keys say so.
- The menu reacts to the pointer, the arrow keys and Enter, and the gamepad's d-pad and A.

## Amended (the review)

- A save asked for on pausing while another is still being written is begun as soon as that one has finished,
  on a later frame, paused or not (`Playing.SaveWaits`); before, it was skipped.
- A place `/find` marked does not blink or run out while the game is paused, and is not drawn under the menu.

## Amendments (2026-12-11)

The section above, "Amended (the review)", is this record's amendment of 2026-12-11, after the first review's
finding 9 (a pause during a save skipped its save) and finding 6 (the mark blinking under the pause). After the
second review, finding 7, the test of a pause during a save holds the worker (`Saving.HoldWrites`) so that the
case is met every time, not by chance; and finding 1: a held click on "Go on" is the interface's to the end.
