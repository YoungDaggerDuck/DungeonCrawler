# 0250: Arrows, coins of three kinds, and one bag

- **Status:** accepted; the numbers are proposed, the owner's to judge
- **Date:** 2026-12-31
- **Changes:** 0029 and 0034 (the bag and its slots), 0039 and 0205 (the crafting window), 0146 (coins), 0196 and 0198 (bows), 0027 (the camera beside an open window). How the bag's window looks is 0251's.

## Context

The owner, on 31 December, in seven messages: "regular bow shoots way too fast. And it should use arrows - this also allows for different types later - fire arrows, skeleton arrows, ice arrows, etc."; "Have dedicated inventory slots for e.g., coins (and have different types of coins for value - these should be smaller than regular items
both when dropped and in inventory slots. Arrows and bullets similarly have "ammo" slots"; "C and Tab are different bags? Have just on tab but include crafting etc. Dont move camera when opening"; "have crafting to the left of inventory - option to turn it into a list ... Always craftable items top"; "remove the "make and make 5"";
"coins and arrows should both still have that "inventory slot" look - so you can drag and drop. Coins automatically go into the coin slot etc. but you can technically move to regular inventory slot"; and "I want enchantments to be on items themselves! So maybe those are artifacts".

## Decision

- **Bows.** A bow is slow (0.90 s between two shots for one of wood, 0.79 s for one of steel; it was 0.3) and takes an arrow for each. What flies is the arrow's (`ItemKind.Flies`), and the bow says how much harder and faster it goes (`Pulls`, `PullsFaster`); `Bowshots` puts the two together, so a new arrow is a line of `Items.Small`, one of `Shots` and a picture, and
  fits every bow. The three bows with a shot of their own make that of any arrow. One arrow in three that hits nobody lies there to be found again. With none left there is a dry sound and a word. A new player has forty; ten are made of a branch and a stone, by hand; many a chest has some, raven bowmen leave theirs, and two who trade sell them.
- **Coins.** Every amount in the tables is in coppers. Ten coppers are a silver, ten silvers a gold, and they change by themselves (`Money`, `Bag.Earn`, `Bag.Pay`). A price is told in as few coins as make it (`MoneyView`).
- **Slots.** After the forty and what is worn come nine smaller ones (`Bag.Purse.cs`): six for what is shot, three for coins. What is picked up goes there by itself; any of it may be laid anywhere by hand, and is worth and counts the same there. They are saved and hashed; putting away (Q) and falling (0210) leave them.
- **One bag**, on Tab or C (its look and places: 0251). Crafting is always in it, to the left, as pictures or as a list; what can be made stands first, in an order that is made anew only when what is carried changes and never under the pointer. **A click makes one, shift and a click five, a press held goes on.** What a recipe needs is told beside the pointer. The camera stays where it is.
- **Artifacts.** The two slots that waited for enchantments are for artifacts, of which there are none yet: rare things with one great power each. Enchantments will be laid on the item itself.
- An empty slot that takes only some things says which when it is pointed at.

## Consequences

- Damage a second with arrows of wood: about 26, 36, 48, 62 and 80 from wood to steel (it was 33 to 100); swords do 49 to 130. The Stranger, meant to be prepared for, is beaten with a bow of bronze and no longer with one of wood (`DareTests`, measured: 0, 6, 12 and 12 evenings of twelve for wood, copper, bronze and iron, in blossom).
- A test that takes a bow has arrows (`Play.HasArrows`); one that counts money asks `Bag.Coins`, never a slot. `PurseTests` holds the rules, and that money is worth what it was whatever is done with it.
- The slots of a chest that is open are numbered from 60.
