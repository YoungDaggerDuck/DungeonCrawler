# 0192: Wind, and plants that give way

Status: proposed, the owner's to judge (28 December 2026: "can you give all shrubs etc. a nice shake when player walks through? ... Also trees and flowers need to move just a little bit in the wind to make it feel more alive"). Replaces the sway of crowns by frames (0076).

## Context

Nothing moved when one walked through tall grass, and only three kinds of tree swayed, by three pictures each. Nothing was found published on how the game he named does it; the usual way is a foot that stays, a top that goes aside, and a spring.

## Decision

**A picture bends by whole rows** (`Art/Pliant.cs`). Its foot stays; each row above goes aside by whole art pixels, the more the higher it is. No pixel is lost and none is new, so a plant that bends is the plant, and there is nothing to draw for a new one: a line in `ObjectArt.Pliant.cs` says how far its top goes in the wind, how much it gives when pushed, and how much of it is still. A flower's head goes as one.

**The wind** (`Rendering/Breeze.cs`) is by the place and the clock alone: a light air that is always there, and gusts from the west that go over a meadow at some three tiles a second. The top of grass goes aside by three pixels at the most, a crown by two. There is none under rock, a little under a dim sky, more by the sea.

**Whoever walks through it pushes it** (`Life/Rustling.cs`), the player, a friend, a beast: the way they go, or to the side they are not on. Each plant is a spring that swings back past where it stood and is still in some two seconds. What a pick strikes shakes too, a tree by its crown. It rustles, very softly.

## Consequences

- It is the client's own: nothing of it is saved or hashed, and nothing is decided by it.
- `CrownsSway`, `SwayFrames` and the two further pictures of each spruce and young tree are gone; `Look.Wind` is the one setting.
- A frame makes nothing new (`PlaceCostTests`); `RustlingTests` holds the rest.
- What belongs to a picture over several tiles (the Blushgrove's tea and trees) stands still, by his word on that place (0139).
