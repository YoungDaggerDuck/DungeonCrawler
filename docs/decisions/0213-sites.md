# 0213: Sites

Date: 29 December 2026. Status: chosen by the owner from pictures 113 to 124 (18:32 and 18:37), being built.

## Context

Step 7 of the plan: small places one comes upon. The owner of the first twenty: "I want some more that ... not only looks like someone has been there but feels alive - can be interacted with ... that make for a game you WANT TO explore. Not just to find another random camp but there is randomness and magic to it!"

## Decision

**A site is a structure like any other, and says it is small** (`StructureKind.Small`). Of each a set number stand on home's land in every world, and more further out by chance. **They are chosen last**: after the great places and after the masses of harder rock (`Gen/Landmarks.cs` goes twice; the masses know the first round alone, `Great`), or a dozen small ones would leave a mass no room. The broadest go first; where there is no room the search is widened step by step (`Plot.RoomFor(…, harder)`), and one may stand beside a plot's own broad place.

**What nobody made is grown in rings, a hollow of a mass, or both; what somebody built is a stamp.** `Structures.Sites.cs` has the first, `Structures.Sites.Folk.cs` the second.

**What comes of being there is one system** (`Sim/Sites`), in files by subject: the bath, the dust, the poppies, the bees, the ring of crystal. What outlasts a moment is tiles; what comes back is the growth table's; only what is under way is kept, saved and hashed. A tile that is used with E says from how far (`TileKind.Handy`).

**A site's name is shown once**, as the map first takes it in (`Ui/PlaceName.cs`), and it has a picture on the map (`Art/MapArt.Sites.cs`).

**Rare rooms near home are dealt the deepest rock first** (`Masses.LayHome`), and a mass may have a second one in another of its layers: so the mother lode and the blind lake are in every world.

## Consequences

- Generation 300 to 319 is this milestone's. Choosing all of it takes some 220 ms, once, as a world is begun.
- `SiteTests` lays each some hundred times and looks for what it is nothing without; `ReachTests` walks to every one of them in 200 worlds.
- The blind lake's fish are its own (`FishWater.Blind`); what lives in it is the client's (`Rendering/Water/OpenWater.Lamp.cs`).
