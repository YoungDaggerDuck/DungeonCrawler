# 0157: Fishing

Status: accepted; the numbers are proposed, the owner's to judge. Date: 25 December 2026. Adds to 0035 (a sixth skill) and 0156 (Birger's line leads to it). Forty kinds, how rare each is, and what is tied to a line for good are 0159's.

## Context

"Quest lines … e.g., fishing" (the owner, 25 December 2026). It is to be calm, to be played with one button, to have something to get better at, and to give a reason to look for water everywhere.

## Decision

**One button.** With a rod in hand a press on water within reach throws the line there (`Angling.Reaches`: in sight, with water round the float; pointed at the shore it goes a little further out). The float lies on the real water and makes its real ripples. Something nibbles, which is to be left alone, and then takes it under, which is to be struck within 0.8 s. On the line, to hold is to pull. While the fish rests that brings it in; while it fights it tightens the line, which breaks when it is as tight as it can be. Never pulled, it is gone too. To lean the other way from where it runs helps: that is the whole of the art. Some leap, and then one lets go at once. To walk pulls the line in, once one has stood still.

**What one goes by is on the water**: the float, the line's colour and a small gauge at the feet. The pointer is hidden while a line is out, and no window opens.

**What bites goes by the water and the hour** (`Content/Fishes.cs`: a line to a kind, and one of whom there is one). The float is red by day and blue at night, which is how one knows the hour under the ground. Bubbles show where fish stand just now; where they are is worked out from the seed, the place and the time, so nothing of it is kept.

**A fish is good for something**: held over any fire it is grilled, and a grilled one, eaten, does one thing for some minutes: more light, harder blows, faster steps, faster digging, a thicker skin, more Glow. One such meal lasts at a time. Beside the droplets a small sign says which and for how long. A campfire can be made (four wood, four stones) and set down for it, and is taken up again with a pick; so the campfire of an oasis can be too, which 0086 and 0129 had kept for good.

**Everything of a line that is out decides something**, so all of it is saved and hashed (`Saves/AnglingJson.cs`); a world saved in the middle of a fight goes on in the middle of it. The catch is saved by the fishes' names.

**Grandfather cannot be lost for good.** He comes only for whoever was sent to him, at night, in a dark pond, with a red cheese in the bag; he gives a whisker and goes home.

## Consequences

Measured with a hand that notices a quarter of a second late, a small fish takes 4 to 7 seconds, a middling one 9 to 17, a hard one 22 to 36, and Grandfather 66, or 27 for one who leans (`AnglingTests.EveryFishCanBeCaughtByAnOrdinaryHand`). A new kind of fish is a line in the table and a drawing in `tools/mockups/fish_forty.py`; a new kind of water a line in `Fishes.WaterOf`.
