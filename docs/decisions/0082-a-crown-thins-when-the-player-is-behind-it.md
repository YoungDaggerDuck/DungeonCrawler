# 0082: A crown thins when the player is behind it

- **Status:** accepted (milestone 17, step 7). Whether it reads well is the owner's to judge, on the film; one line
  turns it off
- **Date:** 2026-12-18

## Context

A broad tree is four tiles across and its crown stands three tiles up the screen from its trunk (decision 0078). What
stands is drawn by depth, so a figure north of a tree is behind its crown: review 1 measured 222 of the player's 222
pixels hidden a tile and a half north of a trunk, and a meadow has some twenty trees. The player would lose
themselves every few steps. There is no shader of our own, what stands has hard edges (each pixel wholly there or
not), and a frame makes nothing.

## Decision

- **A tree whose crown is big enough to hide the player has a second picture for each of its frames, thinned**: every
  other pixel of its crown rows dropped, as a chessboard (those where x + y is odd), its trunk below them whole
  (`Picture.Thins` says how many rows from the top are crown; `ArtLibrary.Thinned` makes the picture once and keeps
  it). The broad tree, the birches and the spruce have it; a young tree, a bush and the blossom tree hide little
  and do not.
- **It is shown while the player's figure stands behind the tree's base line with its box over the crown's**
  (`WorldRenderer`, pass 5: the mover of the player's order, 4). So about half of the figure shows through the crown,
  and the crown still reads as a crown.
- **Only the player.** A critter or a creature behind a crown is hidden still: what hides in the trees is hidden.
- **`Look.CrownsThin`**, one line, turns it off; a renderer is made with it (`WorldRenderer.CrownsThin`), as with
  `CrownsSway`.
- It is the client's alone: nothing of it is in the simulation, nothing is saved.

## Consequences

- A thinned picture doubles a tree's pictures in the library when first needed (at most 76 by 80 each).
- The swap is at once, with no fade: a fade would need pixels partly there. The owner judges it on the film.
- `WorldRendererTests.AFigureBehindACrownIsSeenThroughIt`: 30 to 65 in a hundred of the figure's pixels behind a tree
  show (108 of 222 behind a broad tree); none with the setting off; a critter thins nothing; nor the player beside
  or in front; a thinned picture is made once, holds only pixels of the whole one, and its trunk is whole.
