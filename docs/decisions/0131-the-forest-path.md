# 0131: The forest path

Status: accepted. Date: 23 December 2026.

## Context

The owner of the first drawing of a jungle path: "Love it - but looks more like a forest path! Keep that for now though", and later: "Dirt path, water ... needs to follow tiles a little closer".

## Decision

- One stamp in two maps (`ForestPlan`, written by `tools/mockups/export_forest.py`), two to a world, in the mossdeep; in at one side and out at the other. `/go forest`.
- **The path** is a ground (`forest-path`, `TileStyle.Soil`) the grass laps over by its own edge. **The brook** (`brook-water`) is an `OpenWater` with `Flows` and `Banks`: it is carried south, dark between banks of earth, and breaks against the stones in it.
- **The stepping stones** are a ground (`stepping-stone`) that stands in the brook as a landing does in a spring (0129), one to a tile.
- Its trees are the owner's broadleaf in other leaves (`deep-tree` in four greens, `gold-tree` in two golds), with a broader shade. They are kinds of their own because the place is felt by them: its grass is the meadow's.
- Two waystones of the keepers' stand by the brook. The sign on one lights as somebody comes near and goes out behind them; the client's alone.
- Fawns, rabbits, bluebirds and butterflies come there (`Spawns.cs`).

## Consequences

Cut down all its trees and what is left is felt as a meadow. A plot now asks the map for up to 7,171 tiles, when a great place looks for room in it.
