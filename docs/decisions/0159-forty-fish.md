# 0159: Forty fish, how rare they are, and twenty errands for Birger

Status: accepted; the looks are the owner's and approved, the numbers are proposed. Date: 25 December 2026. Adds to 0156 and 0157.

## Context

The owner, 25 December 2026, 13:18: "Fishing is amazing! Add more fish though - maybe 40 different ones! Longer quest lines with rewards along the way! Maybe 20 quests from fisherman! Some of the fish are EXTREMELY rare!"; 14:47: "scrutinize all fish again! Better coherent quality! Not parts plastered together! Show them all love"; 15:10: "Remove mouths from fish in general (except axolotl)".

## Decision

**Forty fish, each in one skin** (`tools/mockups/oneskin.py`, `fish_forty.py`, `fish_forty_more.py`). A body is one surface from its nose to its tail, with light on what that makes; a fin is a membrane that leaves the body in the body's own colour. The colours are laid on the skin by where on it they are. Eyes are set by hand once the picture is made. No fish has a mouth but the pond dragon, which smiles.

**Five grades** (`FishGrade`): common, now and then, rare, very rare, and what hardly anybody has seen. What a kind's grade says is held to what it does: of a hundred that bite where and when it bites oftenest, 18 and more; 9 to 50; 2.5 to 20; 0.8 to 4.5; and at most 1.2, the rarest of all one in 770 (`AnglingTests.HowRareEachIsIsAsItIsSaid`). Some keep far from every shore, some to one hour or two of the day, one where no flame burns.

**Luck** (`Angling.Luck`) is one number, 1 to begin with and 1.9 with all that can be had; what is rare bites that many times as often, what is very rare the square of it, and a legend the cube. So good tackle hardly changes what one has for supper, and makes a legend seven times as likely. A fish that somebody has asked for bites three times as often.

**One sees that something rare comes**: the water glints over it, in the colour of its grade, before it takes the float; a legend lights the water. Its card is written in that colour, and what is very rare is held up in light every time, not only the first. **Nobody grills a legend, nor what smiles** (`FishKind.Spared`): a thing one may never see again is not lost to a held button.

**Things on the line for good** (`Tackle`): seven, which Birger gives one after another. They belong to no rod and take no slot: each is held up as it is given, and then goes with the book, whose page shows them. A slot spent on a hook would be a chore, and a hook that could be left at home a trap.

**Twenty errands**, something for every one of them (`ErrandLines.Birger.cs`), and never the same thing asked twice running: a fish for a cat, perch for a soup, ten in one night, thirty kinds, somebody who fishes back. Deeds that count in ways of their own (kinds in the book, centimetres, fish in one night) are `Errands.Hangs.cs`'s. For the last he goes ahead and waits at the pond of an evening (`Errands.Waits.cs`).

**A fish that is not eaten lives somewhere**: in a bowl one sets down at home, whose state is the fish in it (`Bowls.cs`). Birger gives the first two, and Mikkel sells more. (A glass box on the bar of the tavern, where what the player had caught would swim, was built and taken out again the same day at the owner's word: "Remove fish tank from tavern! But keep fish bowls!")

## Consequences

A kind added goes to the end of the table, since a bowl's state and the drawings go by its place in it; `Fishes.All` may hold 255. Everything Birger gives is given by hand of the line, so nothing of it is in any chest or shop, and a world without the tavern has no such luck.
