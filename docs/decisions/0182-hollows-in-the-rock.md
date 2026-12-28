# 0182: Hollows in the rock

Status: accepted (looks chosen by the owner, 28 December 2026); the names are placeholders. Adds to 0060, 0070, 0073 and 0134.

## Context

What makes one dig on is what one breaks into. The owner, of the first pictures: "not every room needs a 'treasure' point in middle"; of the pools: "Floor looks to raised and not scattered enough around the room"; of the shells: "I want them to be 'in the ground' more - as in - in the stone!"; of the plants: "a tad too dense up against wall", and a colour only from a few flowers. Of the rare rooms he kept two for now, the stone forest and the stone garden.

## Decision

**A hollow is a structure that stands in a mass** (`StructureSite.InMass`, `Structures.Masses.cs`): a room of one to four chambers (`RoomShape`, `Gen/Forms/Room.cs`) with things strewn over its floor by the rules every natural place has. It is shaped by its layer before anything is laid in it, so its water and what stands in it lie in the room there really is, and rock is always left between it and the next layer.

- **Rimstone**: small pools level with the floor, their water lit from within; dripstone; nests of cave pearls; dewleaf and cupleaf in cool mint, and now and then a coral cup.
- **Slate**: shells and prints that lie in the stone, some turned to opal, and now and then a great one, two tiles by two; leaning leaves of slate; a fern rolled up as the shells are; a snail with a light. Some blocks of its walls have a shell in them.
- **Deeprock**: crystals in one colour to a neighbourhood (rose, violet, cyan, and gold now and then), geodes, round stones to break open, flowers of stone, beetles with a gem for a back. Soft reflections in its floor.
**In every layer there is what that layer is known for.** Of the hollows in a layer the first is the full room (rimstone pools, a fossil hollow, a crystal hollow), in the innermost rock at its heart if that is free; the others are of each kind by weight, more small ones with little in them than full ones, for most rooms are to have nothing in the middle. A rare
room lies as far out in its layer as it can, so that there is room beside it. Within 480 tiles of home every world has one of each (`MassTests`, `HollowLookTests.InManyWorlds`).

- **Rare**: the stone forest in slate (trees turned to stone, their leaves opal; one that fell lies alone, the owner: "a few too many fossilized trunks on the ground next to each other"), and the stone garden in deeprock.

**A hollow has a faint light of its own** (`Glimmer.cs`), so one sees the room one has broken into. A room dug by hand has none.

**Everything in it can be taken, carried home and set down.** Plants come back, a nest of pearls fills again, and a crystal seed grows into a small crystal on bare rock. Stone wood is a wood to build with: a floor and a wall.

**A place in the rock is felt from its own ground** as every natural place is, and named as one comes in.

## Consequences

- A thing over several tiles is set down whole or not at all (`Building.CanPlace`).
- Nothing hostile lives in a hollow yet. What belongs there is a later step, with the owner.
- `HollowLookTests` paints one of every kind, as it is and by torchlight.
