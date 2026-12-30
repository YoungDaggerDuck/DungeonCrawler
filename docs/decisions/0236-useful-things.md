# 0236 Useful things out of chests

- Status: proposed (which things there are is the owner's choice, 29 December: a list of seventeen, "Not smoke pot. Yes roll-out bridge"; their numbers and how they look are ours, for him to judge)
- Date: 30 December 2026

## Context

A chest that holds a treasure and ore is opened once and forgotten. The owner wants them to hold "simple loot" as well: odd weapons, things used once, potions. What such a thing does has to be seen at once, and must not be a better sword: each does one thing nothing else in the game does.

## Decision

- **Weapons of a kind of their own**, a treasure each, in the lands' own chests: the *throwing stick* goes out and comes back and strikes both ways; the *blowpipe* shoots darts that slow whatever they hit for three seconds (half the pace, in all it does); the *slingshot*'s pebbles bounce once off rock; *throwing knives* go three at a time and lie where they ended,
  to be picked up; the *spark stick* leaps from one to two more within 4½ tiles; the *wren staff* calls a wren for two minutes, which pecks at whatever is after the player.
- **Things used once.** The *bomb* has a fuse of 1.3 s, reaches 2.4 tiles, breaks what a bronze pick breaks, and hurts whoever threw it by half; it leaves chests, things one uses, deeprock and gems alone, and sets other bombs off. The *jar of fire* burns the floor for six seconds. The *straw man* is taken for the player by all that is near, for 90 health or thirty seconds.
  *Glow berries* stick where they land and are a light for good. The *roll-out bridge* goes over eight tiles of water, or of nothing, and stays; taken up it is wood. It will not go out onto the open sea. The *torn map* marks a chest under the sand or the earth, 42 to 92 tiles off, with a cross on the map.
- **Five draughts** (`Content/Draughts.cs`): stoneskin (90 s, half the harm), miner's brew (120 s, a pick half as fast again), ore sight (90 s, ore within 11 tiles seen through the rock, a gem in its own colour), water-walking (60 s), the horn of rage (45 s: strikes half as hard again, and is hurt a third more). Each blinks for its last five seconds. Whoever is out on the water when it
  ends is washed back to where they last stood dry, for a heart.
- **They are data**: how a shot slows, leaps, bursts, burns, sets or litters is on its line (`ShotKind`), what a thing does when used is its `Trick`, what a drink does its `Draught`. What is under way (bombs lit, straw men, wrens, bridges rolling, maps read) is one system, `Sim/Kit`, saved and hashed; a draught is the player's.
- **Water stops feet apart from a hole** (`Layers.Water`, `Layers.Edge`): whoever walks on water still falls into nothing, and bodies that swim or fly say which of the two they cross.
- **A floor may carry one over water** (`TileKind.Bears`): the bridge's boards. Nothing else changes what water is.
- **The small halls have a paving of their own** (`hall-paving`). They were paved as the temple is, and so were felt as it: they had its name and its song, and a grove beside one had them too.

## Consequences

- A new thing of this kind is a line in `Items.Useful.cs`, one in `Shots` or `Draughts`, and a share in `Hoards`; only something that lasts needs a case in `Kit`.
- `KitTests` holds each of them to what its card says; `KitFilmTests` films each (`build/shots/kit/film/`).
- Generation is version 309 (what the lands' chests hold, and the halls' paving).
