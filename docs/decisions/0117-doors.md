# 0117. Doors: two tiles that turn into each other, and open by themselves

Status: accepted (the owner's asking, 22 December 2026); the looks and what they cost are proposed, the owner's to judge. Adds to
decisions 0061 (what light passes), 0109 to 0112 (what a player builds with).

## Context

A house could be built and not shut: a doorway let in every creature, and now slimes. The owner, asked what should come next
and told that doors would keep slimes out: "Do doors please."

## Decision

- **A door is an object of two kinds**, one shut and one open, each naming the other (`TileKind.Opens`, `Shuts`), so that whether it is open is
  saved, hashed, drawn and collided with as any tile is, and no list of doors is kept in a save.
- **It opens by itself** (`Doors`): when the player walks at it, half a tile before they reach it, so that it never holds them up; and it shuts
  when they are a tile and a quarter off and nobody stands in it. No key, no click. Walking along the wall opens nothing. A door
  beside another opens with it. No creature opens one.
- **A doorway eases in whoever walks at it off its middle** (`Doors.Aside`): it is a tile wide and the player half a tile, and a frame that
  stops one short is a nuisance many times a day.
- **Shut, it is as a wall**: feet, shots and sight stop at it, by what an object that blocks already does; and light, which knew only
  walls. A shut door takes the light that falls on it and passes none on.
- **Five looks**, each as high as a wall and in a frame of its own: braced oak, palm wood in louvres, blossom wood round painted paper, a cabin's
  planks with a window, and oak bound in iron under a stone arch. A door is seen from the front in a wall that runs across the screen and
  end on in one that runs down it (`DoorShape`); two side by side are one double door. **Light behind it shines through paper and glass**
  (`Picture.Through`), so a house lived in is seen from outside.
- Four of a tree's wood make its door, at a workbench; the castle's takes four wood and three stone.

## Consequences

A gate in a fence is a door that is `Low` with pictures of its own. A door that locks, or that opens for a creature, is a rule in `Doors`. A window
would be a built wall that passes light, which `LightStamp` could ask of its tile as it asks this of a door.
