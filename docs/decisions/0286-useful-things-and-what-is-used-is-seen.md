# 0286: Useful things for iron and steel, and whatever is used up is seen in the hand

- **Status:** accepted; numbers are first numbers, the owner's to judge by feel
- **Date:** 2 January 2027
- **Adds to:** 0211 (accessories), 0236 (useful things), 0113 and 0177 (what the explorer is seen doing), 0250 (the bag)
- **Mends:** 0187 (a great lump of ore is a middling one once it is broken)

## Context

The owner, 2 January 2027: "stress test against tiers and progression in terraria! This also enables us to see what stages miss more and what stages miss less." Iron and steel had the fewest things that are no weapon. Ten of sheet 389 want no new station, slot or word of his.

Filming the flask showed something older: whoever drank, ate or bound up a wound swung an empty arm, as if there were a sword in it.

## Decision

- **Ten things** (`Items.Aids.cs`; recipes at the end of `Recipes.Arsenal.cs`; what those that are worn or carried do, `Trinkets.Aids.cs`):
  - a *spyglass*: held up, one sees as far again that way, for as long as the button is down (`Playing.ThroughTheGlass`; the client's alone, and never past the ring in which the world is there);
  - a *grapnel*: twelve tiles, and a second line that is thrown while the first still pulls (`ItemKind.Lines`, `HookFar`, `Player.Second`);
  - an *ore hammer*: any lump of ore in one blow, whatever its size (`ItemKind.Lumps`), and nothing else any faster;
  - a *runner's belt*: a tenth faster for each second straight on, a half at the most, and a third of it left after a turn;
  - a *kite shield*: nothing of every fourth blow gets through, and it is seen for that blink;
  - *night boots*: a third quicker wherever no light falls (`Census.Lit`);
  - a *dowsing rod*: turns by itself to the nearest ore within eighteen tiles, or to the ore in the slot to its right (`Dowsing`);
  - a *chest bell*: rings in the bag while there is a chest within twenty-six tiles that nobody has opened, and three arcs say which way;
  - a *big flask*: six gulps, filled again at any pond, brook or spring, never at the sea;
  - a *silver bandage*: two hearts, and for a while neither fire nor poison takes hold.
- **Whatever is drunk, eaten or bound on is seen in the hand that takes it** (`SipArt`, `Scene.Sips.cs`): lifted, at the mouth with their eyes shut, and down again; or wound round an arm by the other hand. Three poses of the explorer's more (`FigurePose.Sip`, `Bind`). What it looks like there is one of five small shapes in tones read off the thing's own picture in the bag, so
  whatever is added to the tables has its own without a picture more. The last of a stack is gone from its slot by the time it is seen, so the scene remembers what was in hand the moment before.
- **A line runs from the hand they hold out after it**, for both hooks: it began at their feet, and went over their face when they were pulled up the screen.
- **A great lump leaves a middling one**, where it was struck. It lies over two tiles, and since 0216 such things were taken whole, and two thirds of its ore with it.

## Consequences

- There is something worth making at iron and at steel for whoever does not need another sword.
- A consumable added later says nothing about how it looks in the hand, unless it is to be a bottle, a jar or a flask (`SipArt.Of`).
- Left out of sheet 389, since they want looks or a word of the owner's first: sheaths, a tool belt with slots of its own, a lantern for the belt.
