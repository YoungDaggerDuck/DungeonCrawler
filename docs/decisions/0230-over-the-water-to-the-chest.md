# 0230 Over the water to the chest: by a mushroom in the moss, over stones that sink in the ash

- Status: accepted (a chest on an island, for the roll-out bridge, is the owner's word; how else one gets there is ours, for him to judge)
- Date: 30 December 2026

## Context

The owner asked for a chest with water round it, for the bridge that rolls out. Until somebody has such a bridge there was nothing to do there but look at it, and with one there was nothing more to it than using it up. He asked of every place "what can be improved - functionally, mechanically, interestingly".

## Decision

- **In the moss, bounce caps stand at the water** (decision 0222's), four to six of them, and one on the island. From the right one, pointing over the water, one is thrown over, and from the one there back again. Which is the right one is to be found out: `BounceTests.OneIsThrownOntoTheIslandAndBack` finds one in every world.
- Four to six pale lilies lie on the water there and light it: it was a dark hole with a chest in it.
- **In the ash, stones of basalt stand in scalding water** (`scald-water`: a hot spring's to look at, which lights the cave about it; nobody bathes in it, and nothing lives there) (`basalt-step`), a way of five to eleven that winds from the shore to the island (`RingedRule.Crossing`, `Gen/Forms/Crossing.cs`: the shortest way where each tile of water costs what chance says; it neither runs along the shore nor along the island). Each bears somebody for three quarters of a second: it shakes, goes down behind them, and is up again six seconds later. Whoever goes on gets over dry. Whoever stops is in the water, and out of it at the nearest bank, ten of a hundred the worse.
- A stone is ground and water at once, as a landing is: its ground never changes, so nothing of the water's picture is made anew; what is on it while it is down is a thing nobody sees that stops feet. The stone itself is a thing that moves (`Scene.Steps.cs`), so that it is mirrored in the water like all that stands there.
- Which stones have been stepped on and for how long is saved and hashed with the rest of the sites.

## Consequences

- The bridge that rolls out is still of use: at the moss's islands with nobody who can aim, at every pond, and over a pit.
- Another place may have a `Crossing` of its own: a letter over a letter to a letter.
