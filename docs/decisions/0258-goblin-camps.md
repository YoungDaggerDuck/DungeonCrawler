# 0258: Goblin camps

- **Status:** accepted
- **Date:** 31 December 2026
- **Adds to:** 0216 (raven camps that live), 0257 (goblins), 0163 (the strand)

## Context

The owner, 31 December 2026: "like some of these goblin things too ... Maybe they also have some camps here and there?" (16:09). Of camps he had said on 29 December: "Maybe they come with either tents, campfires, benches, etc. whatever makes sense as for the type of enemies. If you slay them but don't remove their camp, they / it their type may reappear after some in game days. If you remove camp, maybe new camps can appear on the world where certain criteria are met". And of what I drew: "Half boats and huts can look better and more 3D", "improve lookout tower! And eg fish rack!", "rest is amazing!".

## Decision

**A clearing is nobody's own** (`Content/CampLand.cs`, `CampPlan*.cs`; the structures `clearing`, `clearing-east`, `clearing-long`, `clearing-long-east`, `clearing-round`, `clearing-round-east`): six shapes, each of them once in either land near home, and one plot in 44 farther out. As a world begins the ravens sit in four of them and goblins in four; four are empty. Whoever is killed off comes back after some days (0216); a camp that was torn down is empty, and a day later the same folk settles in the empty clearing, of those that are known, farthest from the player.

**Goblins live there** (`Sim/Camps.*.cs`): they sleep in their huts at night, whoever is hit in one comes out of the door; by day they sit at the fire, walk about, rummage in what they took; the chief is in his hut by day; the witch has a fire of her own. **Whoever is up in the lookout tower** sees fourteen tiles far by day and shoots nine; at night only eight (`TowerSeesAtNight`), so that at night one can come up through the rock behind them, take the lookout down with an arrow and find the others asleep. No blade reaches up there: one shoots, or cuts the tower down. The chief carries the key to their chest. All of it can be taken to pieces; the witch's fire and the chest can be taken home.

**On the strand they have come ashore** (`Gen/Landings.cs`, `Gen/Landing.cs`, `CampPlan.Landing`): half boats for huts, eight to nineteen landings round an island, the nearest some 430 to 710 tiles from home. They are looked for by squares of 112 tiles from the seed and the map alone: asked tile by tile a square took up to 600 ms, this way 0.15. What the sea brings (0168) keeps off them, and the ravens never settle there.

**What a camp is made of is its land's**: hides over poles in Mossdeep, columns of basalt with a hide over them in the Cinderways, boats at the sea.

## Consequences

- Generation is version 315: new clearings, landings, and the hall of the watchers gone (0260).
- `CampsJson` writes a clearing by its place with a letter for its kind before it; `Chart.Finds(ChartPlace)` tells the map of a landing, which is no structure.
- `/go raven-camp`, `/go goblin-camp`, `/go shore-camp`. Tests: `CampTests`, `GoblinCampTests`, `LandingTests`; films `GoblinCampFilmTests` (`build/shots/sites/camps/`).
- Measured with a sword and armour of one metal, a week-old camp costs a careful one, in hearts of ten: goblins 7.5 with copper and 2.3 with iron; ravens 1.7 and 1.1.
- A new kind of folk is a line of `CampSetting` and a `CampFolk`; a new land one of `CampLand`.
