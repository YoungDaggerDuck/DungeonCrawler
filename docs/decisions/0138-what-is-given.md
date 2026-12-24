# 0138: What is given, what is worn, and hearts beyond ten

Status: accepted; every number is proposed, the owner's to judge. Date: 24 December 2026. Amends 0033 (hearts), 0034 (gear) and 0136 (what is worn on the figure); adds to 0113 (the explorer).

## Context

The owner, of the Blushgrove: "The place should also be rewarding, so doing some of the quests should provide something useful. Maybe an armor set or something"; of the first drawings of that set: "New armor way better than old! Fix old in a better style like the new one!" The film of the mock-up showed each thing being given and put on, and worn on the explorer, and that is what was approved.

## Decision

**A gift is a moment** (`Game.Sim`'s `Giving`). It comes from whoever gives it to over the player's head in 0.42 s; they hold it up with both arms until 2.1 s have gone, standing still and out of harm's way; then it is theirs. What is worn is put on if nothing is worn there, else it goes into the bag, else it lies at their feet; a heart is taken in at once. Two gifts come one after the other. A gift under way is saved (`given` in `world.json`) and hashed.

The client shows light behind it, and a card over the hotbar with its name and what it does in one line (`ItemKind.Says`, `Ui/GiftCards.cs`), one card after the other. The same line stands under its name in the bag.

**What it does is numbers on the item**, read from what is worn each tick:

| Item | Numbers |
| --- | --- |
| Blossom hat | 3 armour; `Light` 2 tiles |
| Blossom robe | 5 armour; `GlowSooner` 1: Glow fills twice as fast |
| Blossom sandals | 4 armour; `WalksFaster` 0.1 |
| Koi pearl | a trinket; `Draws` 4 tiles: what lies about flies to the player |
| Tea flask | `Drinks` 40: four hearts back, once a press, anywhere |
| Heart of the old cherry | `Hearts` 1: one more, for good |
| Tea leaves | gathered; nothing yet but for the old man |

**A set** is a line of its own (`WornSets`): the items' `Set` names it, and with as many of its pieces worn as it has, it gives what the line says. The Blossom set: a heart back every ten seconds, and petals in one's steps. The moss set is no set yet, since it gives nothing for being whole.

**Hearts beyond ten.** `Player.HeartsGiven` is saved, ten more at the most; `MaxHealth` follows it. The row at the top left shows twelve hearts at the most; past that each stands for more than ten health (`VitalsView`).

**What is worn is seen on the explorer.** The figure is put together from parts (`FigurePart`): a head, a body with its arms, legs, each seen from the front, the side and the back; what is worn takes the place of a part, or lies over it, in every picture there is: standing, walking, striking, holding up a gift, sitting, carrying a flame, in water. So any piece goes with any other. A figure's picture grew by four rows for hats (`FigureArt.Rise`). The pictures come from `tools/mockups/gear.py` by `export_gear.py`. A figure dressed in one way is painted once and kept.

## Consequences

The simulation knows nothing of pictures: an item says its numbers, the client asks which item is worn where. A new piece of armour is a line in `Items`, a picture in `gear.py`, and a run of the script; `WornTests` saves every piece worn from every side to `build/shots/worn.png`.

Nothing in the game gave hearts back before the spring, the tea and this set. How much they give is for the owner to judge by playing.
