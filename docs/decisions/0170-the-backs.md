# 0170: The backs: eight beasts under a shell of their land

Status: accepted (the looks are the owner's choice, 27 December 2026); every number, and how often each comes, is his to judge by feel. Amends 0018 (the first creature), 0049 (the cinderback) and 0062 (its lines). Adds to guide §8.5 and §8.6.

## Context

The owner: "The mossback needs to look better too btw!" Of four drawn for that, each with a cousin of the Cinderways: "they are very good already! Maybe a tad focus on details such as legs and fangs"; "just front, back, and sides! No diagonal needed"; of a round with thin legs and long jaws: "Think the old ones were maybe actually better? ... That amazing almost 3d look! Wonderful feel! Simple yet quality!"; then "Love them all! So let's keep all!" The plan for the whole game wants a family of such beasts, one kind of them in every land.

Of how they walked: "There seems to be a lot of twitching when they walk? Vs other characters"; of a first cure, one still body with legs that slid about under it, that they were "separate from the body like they are plastered on ... see core keeper, other characters in the game"; and of the walk as it is: "This is really good! Think it was the pixels changing too much before! Remember this! And also that we just have 4 directions!"

## Decision

**Four beasts in Mossdeep, and the same four in the Cinderways, tougher and with fire in them.** Each has one habit (how each bears itself between its blows is decision 0171):

| Mossdeep | Cinderways | What it does |
|---|---|---|
| Mossback | Cinderback | rears up, throws itself forward, bites |
| Stoneback | Slagback | lies among the rocks as one, moss, glowcaps and all, until somebody is within two tiles and a half; gets up in half a second; slow, very hard, and nothing stops its bite once it has begun. Left alone it lies down again where it is |
| Plateback | Emberback | small and quick, by twos and threes |
| Hornback | Scorchback | keeps its distance, snorts, scrapes the ground twice, lowers its horn and runs, more than twice as fast as anybody walks. It turns after one until a third of a second before it goes; then it runs straight, whichever way that is, hits the first it meets once, or crashes into a wall, and stands for a second to get its breath back. A scorchback leaves a fire on every tile it runs over |

One hornback and one scorchback about at a time. A slagback, an emberback and so on leave what their land gives (stone, embers), the others moss and stone.

**They are sculptures** (`tools/mockups/mossback.py`, on `sculpt.py`, as the people are), written out by `export_backs.py` into `BackDrawings.g.cs`: twenty poses from four sides, and which of their pixels shine. No outline: the darkest pixel at a rim is brought up to 42 in its own colour.

**How anything walks from now on** (the owner's "Remember this!"):

- Its colours lie still on it. What tone a place on its back has is settled once, as it stands, and goes with it; no step is shaded afresh.
- The whole beast moves in each step (its weight from side to side, twice up and down, its head a beat behind), legs and all: nothing slides about under a still body.
- Few steps, each held: six to a walk, and a walk as long as its legs are (21 pixels; 17 for the small ones). So they come some twelve times a second, not thirty.
- And none of it by much: the owner found the first of these to "wobble a tad too much", and they now roll and rock a little over half as far.
- Its step goes by where it is on the ground, not by the clock, so its feet never slide and one that is held stands still.
- Four sides, no diagonals.

`WalkTests` holds it: how often a pixel of a body changes its colour in a second as it walks, for the backs, the tavern's people, the explorer and the turkey. The first mossbacks of that day had 20; people have 4 to 7, the explorer 6 to 8, the backs 3 to 10; 10.5 is the most.

**In the rules** a creature's line may say how long it takes to get up (`Rises`, for one that `Hides`) and with what sound (`Wakes`), that it is not put off its blow (`Steady`), and how near it comes (`KeepsOff`); a blow, how long and how fast it runs (`Runs`, `RunsAt`) and whether that burns (`Burns`). The run is `States/Charge.cs`. Nothing new is saved: a run is the creature's state, its time in it and its strike, which are.

**A beast's body is as big as it looks**: half a tile round, 14 pixels at its feet, so it still goes through a tunnel one tile wide.

## Consequences

- Another land's beasts are lines in `Creatures`, `Blows` and `Spawns`, a sculpture and a name in `BackArt`.
- Rarer beasts stand before commoner ones in `Spawns`, since the first line that passes wins.
- The art lab shows those of stone and of fire and does not score them: they are grey because they are stone, as no beast of the references is.
- The spawn numbers are for a player with a stone sword and no armour; the next lands' step (ores, better blades) will want them looked at again.
