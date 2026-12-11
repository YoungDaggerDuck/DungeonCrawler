# 0039: The crafting window stands beside the bag, at a scale that leaves it room

- **Status:** accepted
- **Date:** 2026-12-11

## Context

The interface (decisions 0027 to 0032) draws everything from one layout record at a whole-number scale, the
world's own unless what is shown together would not fit. The owner asked for a panel of gear and skills above
the bag, so the crafting window goes beside it. The interface's review found panels covering the player in the
middle of the window at common sizes; the crafting window must not add to that.

## Decision

- **`Layout.Crafting.cs`**: a panel to the right of the bag, its foot level with the bag's: its title, the
  recipes three to a row, then one recipe spoken of (`CraftingView.Shown`: the one pointed at, or under the
  gamepad's focus, else the one chosen) with its name, what it needs (a well each, with how many it takes, green
  if enough is carried and in the warning's colour if not) and where it is made (by hand, at a workbench, or
  that none is near), all of that one recipe; and the buttons Make and Make 5, which make the chosen one. It
  starts well right of the window's middle, so it never covers the player.
- **A layout made while it is open** (`Layout.For(…, forCrafting: true)`) has a scale that leaves room for the
  bag and it side by side, 388 of the interface's pixels across (`FitsCrafting`). At every wide window that is
  the scale the interface has anyway; at a squarer one (4:3, or the least window) the interface is drawn a step
  smaller while the window is open. The interface keeps the plain layout the rest of the time, so nothing else
  moves.
- **Opening it:** C, anywhere; E (or the gamepad's A with nothing open), aimed at a workbench within reach,
  which the interface takes (`Taken.Interact`) so the world is not asked to answer it; on the gamepad, the right
  shoulder in the open bag. Tab, Escape, B and C shut it with the bag.
- **Working it:** a click on a recipe chooses it; Make and Make 5 give an order (decision 0036). On the gamepad
  the d-pad moves among the recipes and buttons as among the slots, A chooses or presses, and the shoulders move
  the focus between the bag and the window (the left one back to the slot it left).
- What cannot be made now is drawn under a veil, and so are the buttons when nothing can be.

## Consequences

- When the gear and skills panel comes (the interface's rework), the crafting window is one part to move: its
  place is worked out in `PlaceCrafting` alone.
- The notes column waits while the crafting window lies over it, as it does under the chat.
