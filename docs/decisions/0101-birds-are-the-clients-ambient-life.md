# 0101: Birds are the client's ambient life

- **Status:** accepted (milestone 18); extends decision 0075 from sound to sight. The birds' art is the owner's, from the
  film rounds of 18 and 19 December (`tools/mockups/look_birds_behaviour.py`); their numbers are a first try, the
  owner's to judge
- **Date:** 2026-12-20

## Context

The owner (19 December): "Now we need a little wildlife!" Birds should "sit in trees, fly if player gets too close
(sometimes) a bit of randomness, and engaging! Can fly from one tree to another. not crowded with them, just a few
around". They were drawn and filmed in mock-up rounds until the owner judged them right: sitting seen from the side,
flying seen from the side, from in front or from behind, the side in flight going on from the side on a branch.

## Decision

- **Birds decide nothing, so they are the client's.** A bird blocks nothing, can be neither struck nor taken, and
  nothing in the world changes because one flew. As for wind and birdsong in decision 0075, the simulation knows nothing of
  them, and they are neither saved nor hashed. A world plays out the same with them or without them. The flock
  (`Game.Client/Life/Flock`) is moved by the game's clock, `Session.Clock` plus the part of a tick
  between frames, so the birds stop when the game is paused and keep the frame rate's pace. It has a random source of
  its own (`Mulberry32` of the world's seed). So the same world played the same way shows the same birds, and a test
  can count on that.
- **Where they are.** Within 20 tiles of the player, every broadleaf and birch on ground under the sky is a roost. A
  roost's perches are worked out from its picture: points on the top of its crown, at least 9 pixels apart. With two
  or more roosts near, the flock wants as many birds as there are roosts, and never more than 6: a few, never a crowd.
  Those first wanted are seated at once. After that a bird flies in every 4 to 9 s, from beyond the view, to a tree
  more than 6 tiles from the player, until the flock is full. A bird 30 tiles off is let go, and so is one whose tree
  has gone.
- **Kinds**: bluebird (weight 3), robin (3), goldfinch (2, flies bounding and often in pairs), cardinal (1). Each kind
  has its own pace, its own times on a branch and on the ground, and its own range of boldness. A bird draws its
  boldness once from that range.
- **What a bird does**: on a branch it idles, blinks, flicks its tail, chirps, flicks its wings and pecks. Now and then
  it flies to another tree or down to the grass to forage in hops, and back. When the player comes within its kind's
  reach (2 to 3 tiles in a tree, more on the ground), it may take fright. The chance is smaller the bolder the bird
  and the slower the player; a bird does not draw again until the player has gone and come back. One that takes
  fright flies off to a tree away from the player, and may frighten the birds within 5 tiles. A bold bird may come
  down near a player who stands still.
- **How it is drawn**: 27 frames per kind (`BirdArt.g.cs`, written by `tools/mockups/export_birds.py`):
  - 6 sitting;
  - 7 each for flight seen from the side, from in front and from behind, the seventh a glide.
  The view in flight follows the heading. A flight's first 0.15 s and last 0.2 s are side-on, so a bird leaves and
  lands as it sits. A bird in flight is a `Mover` with `Depth` at the bottom of the screen, so it is drawn over what
  stands. It casts a shadow picture of its own (`Mover.Cast`), moved off by its height as the sun moves the shadows of
  what stands. A bird on a branch is drawn just in front of its tree (`Depth`).

## Consequences

- Nothing about birds goes into a save. A test of saving or hashing never sees them, and
  `SavingTests.SavedLoadedAndPlayedOnIsPlayedStraightThrough` is untouched.
- `BirdTests`:
  - birds sit in a meadow's crowns and take fright when walked up to;
  - the flock is the same for the same world played the same way;
  - birds stop while the game is paused;
  - a GPU test films a meadow (`build/shots/film/meadow/`, every other frame at 60 per second).
- Other ambient life (butterflies, fish in a pond) goes into `Game.Client/Life` the same way.
- Birds give no sound of their own yet: the birdsong of decision 0075 still comes from the boughs, not from the
  birds.
