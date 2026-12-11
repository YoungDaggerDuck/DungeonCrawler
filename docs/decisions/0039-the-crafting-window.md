# 0039: The crafting window stands beside the bag, at a scale that leaves it room

- **Status:** accepted
- **Date:** 2026-12-11

## Context

The interface (decisions 0027 to 0032) draws everything from one layout record at a whole-number scale, the
world's own unless what is shown together would not fit, and no window but the pause menu may cover the player
(0027). The owner asked for a page of gear and skills above the inventory (0034, 0035), so the crafting window
goes beside it, in the strip the interface keeps for it to the right of the inventory and the page
(`Layout.Beside`). That strip is 147 of the interface's pixels high at every scale: the page and the inventory
together. The table now holds ten recipes, four rows of three, and more will come with later stations.

## Decision

- **`Layout.Crafting.cs`**: a panel in `Beside`, its top level with the page's and its foot with the
  inventory's. From the top: the recipes, three to a row, as many rows as there is room for (three), with a bar
  beside them, lit for the rows shown, when there are more; then one recipe spoken of (`CraftingView.Shown`:
  the one pointed at, or under the gamepad's focus, else the one chosen) with its name, what it needs (a well
  each, with how many it takes, green if enough is carried and in the warning's colour if not) and where it is
  made (by hand, at a workbench, or that none is near); and the buttons Make and Make 5, side by side, which
  make the chosen one. Four rows of recipes and the rest do not fit in 147 pixels however it is packed, and the
  list will grow, so **the rows scroll** rather than the window growing over the page or the notes.
- **Scrolling** (`Layout.RecipeTop`, kept by the layout and carried to the next when the size changes): the
  wheel over the window, a row a notch; the gamepad's focus, which scrolls to the recipe it moves to (a recipe
  in a row not shown keeps its place above or below those shown, so the d-pad can move to it, but is neither
  drawn nor pointed at); and opening the window shows the recipe chosen. The d-pad keeps to the window it is in
  while anything of it lies that way (`Navigation`), so down from the last recipes is Make, not the inventory.
- **The player and the workbench:** the player is drawn left of the inventory (`Layout.Free`, which counts
  the crafting window as the inventory). With a station within reach, the camera puts the middle of that part
  half the way from the player to it, so both are seen, when both fit there whole (`Playing.Compose`,
  `Crafting.NearestStation`); where they do not, the player alone is kept in sight.
- **The gaps are the interface's:** a click between the inventory and the page, or between them and the
  crafting window, throws no lifted stack (`Layout.At`).
- **A layout made while it is open** (`Layout.For(…, forCrafting: true)`) has a scale that leaves room for the
  inventory in the middle and the window beside it, 392 of the interface's pixels across (`FitsCrafting`). At
  the common wide windows that is the interface's scale anyway; it is drawn a step smaller while the window is
  open at 1024×768 (3 to 2), 1280×1024 and 1440×900 (4 to 3), 1600×1200 and 1920×1200 (5 to 4), and the least
  window, 640×360 (2 to 1). At 640×360 that is a scale of 1: at 2 the window is 320 pixels across, the inventory takes 226 of them in the middle and leaves 40 on each
  side, so the crafting window (76) has no room beside it, and moving the inventory aside or hiding the page
  would leave the player nowhere to stand clear of them. The interface keeps the plain layout the rest of the
  time, so nothing else moves.
- **Opening it:** C, anywhere; E (or the gamepad's A with nothing open), aimed at a workbench within reach,
  which the interface takes (`Taken.Interact`) so the world is not asked to answer it; on the gamepad, the right
  shoulder in the open inventory (the left one swaps the page). Tab, Escape, B and C shut it with the inventory.
- **Working it:** a click on a recipe chooses it; Make and Make 5 give an order (decision 0036). On the gamepad
  the d-pad moves among the recipes and buttons as among the slots, A chooses or presses, and the right shoulder
  takes the focus to the window and back to the slot it left.
- What cannot be made now is drawn under a veil, and so are the buttons when the chosen recipe cannot be.
- **It has no title**, as the inventory has none (the owner: "Don't call the bag bag - it just is!").
- Notes, and the recipe's name, are written as sentences are: a capital to begin, an item's name in small
  letters after a count or a word ("+5 earth", "Made 1 workbench", "2 fences"; "Workbench" alone).

## Consequences

- A new recipe needs no change to the layout: it adds to the rows that scroll. A recipe that needs more than
  three things does (`RecipeTests`).
- The skills page lays the skills out three to a row, so crafting's level shows beside the others (0035).
- At 640×360 the interface is half as large while the window is open; the owner may prefer another trade.
- The notes column waits while the crafting window lies over it, as it does under the chat; at the sizes tested
  it never does.
