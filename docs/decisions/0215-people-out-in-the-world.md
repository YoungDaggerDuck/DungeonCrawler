# 0215: People out in the world, and the hermit

Date: 29 December 2026. Status: the owner chose him (picture 114); built, his stove and his candles redrawn at his word (21:34 to 21:39: "2 is perfect there", "the tall candle thing is too tall").

## Context

Until now people lived in two great places with maps of their own. The sites bring some who live anywhere: a hermit, raven thieves, whoever carries off lamps.

## Decision

**Their pictures are one export** (`tools/mockups/export_wildfolk.py`: each from four sides, standing, walking in six, at a blow in four, sat down, beaten, talking), read by `Art/WildFolkPictures.cs` as the tavern's friends are.

**Whoever is no beast walks by `Sim/Wild/Walker.cs` and `Wayfinding.cs`**: from a tile to the next on the shortest way over floor feet stand on, asked anew at each tile, so nothing of a way is kept and what was built since is known. A shut door is a way, and opens for them.

**The hermit is one system with one state** (`Sim/Hermit`), one to a world. His hollow is a stamp with the places he can be at (`Content/HermitPlan.cs`); where he goes next is a number of the tick, no chance drawn; at night he sleeps. **He tells one secret a day**: the nearest place neither found nor told of, which goes on to the map with a question over it until one has been there (`Chart.Told`).

**His kettle takes three things out of the hand** (`Content/Brews.cs`): each has a savour, which is a kind of meal; two of a savour make a drink of it, three one that lasts twice as long, three different ones something odd, always the same for the same three. A drink takes the place of the last meal, so nothing piles up. One odd drink is new: mushrooms come up behind whoever has drunk it.

**What such places are furnished with is a list of its own** (`Tiles.Props.cs`, `ObjectArt.Props.cs`, `export_props.py`): what lies over several tiles is one thing, and nothing is taken away unless its line says so.

## Consequences

- `tests/Support/SavedOn.cs` plays any system to a moment, saves it, and plays both on: each new one has such a test.
- The numbers of the drinks are proposed, the owner's to judge.
