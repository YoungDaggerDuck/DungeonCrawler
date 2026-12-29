# 0205: Rings that count, a charm and a compass; and a window that lists what can be made here

Date: 29 December 2026. Status: built. The rings' numbers and look are the owner's ("I like them"; cut gems held by claws, ring and stone seen from one spot); how the charm and the compass look, and where the rings' slots stand, are his to judge. Adds to 0034, 0036, 0039 and 0138.

## Context

"For rings it is mostly the stats. I want them to be a tad more useful.. buff magical damage, melee, ranged, mana regen, hp regen, hp etc." And with 28 of them there would be 118 recipes in one list three wide.

## Decision

**Seven rings, one to a gem, each one number, stronger by the metal of its band** (`Content/GemRings.cs`): ruby blows, emerald shots, amethyst wands, each 10, 15, 20, 25 % more; topaz 8, 12, 16, 20 of a hundred hits count double; aquamarine a heart back every 20, 16, 12, 10 s, in a fight too; sapphire Glow 25, 40, 55, 70 % sooner; moonstone 1, 2, 3, 4 hearts while it is worn (they come empty, and go
with what was in them). `ShotKind.Magic` says what is a wand's and no shot.

**Two slots of their own**, 49 and 50, one over the other at the right end of the gear; the slots of an open chest are 51 to 80. Two rings add up, two of one gem too. The ring with a lit stone, from the tavern, is worn there as well.

**The charm of lodestone** draws what lies about from six tiles off (the koi's pearl from four). **The compass** points where home is: where one began, until one uses it, and then where one stood. Its needle turns in the bag and in the hotbar alike (`ArtLibrary.Needle`).

**Hearts go in two rows** past the twelfth, and what is under them moves down. Nineteen is the most there can be now.

**The crafting window lists what can be made where one stands**: by hand, and at every station near. Opened by E at a station, what is made at that one alone; a bellows and its furnace count as one. Nothing is written "no workbench near" any more: what cannot be made here is not there. What a recipe makes says what it is good for when pointed at.

## Consequences

- A hit asks for chance only if a topaz is worn, so every fight without one goes as it did.
- What a ring has gathered towards the next heart, and where home is, are saved and hashed.
- A new station shows in the window by its recipes alone. A list longer than the window scrolls as before; at a workbench there are some forty.
