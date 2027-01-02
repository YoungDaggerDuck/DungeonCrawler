# 0285: Arms for every way of fighting, from the first day to steel

- **Status:** accepted; numbers are first numbers, the owner's to judge by feel
- **Date:** 2 January 2027
- **Adds to:** 0124 (wands), 0168 (a gun), 0236 (useful things), 0250 (arrows and bullets in slots of their own), 0282 and 0284

## Context

The owner, 2 January 2027, 00:59: "stress test against tiers and progression in terraria! This also enables us to see what stages miss more and what stages miss less." Sorted by stage and by way of fighting, what there was to fight with at home looked like this (a weapon each, by stage: the first days, copper, bronze, iron, steel):

| | first days | copper | bronze | iron | steel |
|---|---|---|---|---|---|
| close | 2 | 7 | 9 | 10 | 9 |
| shooting | 3 | 3 | 3 | 3 | 2 |
| throwing | 1 | 5 | 3 | 1 | 0 |
| magic | 0 | 2 | 2 | 1 | 0 |

So whoever liked to cast had nothing on the first day and nothing at steel, whoever liked to throw had nothing worth it from iron on, and whoever liked to shoot had bows alone. Of the sheets 381 and 389 thirty things mend that and want nothing new: no station, no spell, no friend, no slot.

## Decision

- **Thirty things** (`Items.Arsenal.cs`; what they shoot `Shots.Arsenal.cs`; what they are made of `Recipes.Arsenal.cs`), so that there is now: magic 1, 4, 3, 2, 1; throwing 2, 5, 3, 5, 3; shooting 3, 5, 4, 5, 5.
  - *the first days, by hand:* a firefly twig (three small lights that look for somebody), sharp stones, a walking stick (one walks a tenth faster with it in the hand);
  - *copper:* spark stones (a short wide shower of sparks, no Glow), a bubble wand, a short bow (half as far and twice as quick), a sling staff (over walls);
  - *bronze:* a bone bow (its arrows splinter in whom they hit), a gong (a ring of sound all round one, which throws them back);
  - *iron:* iron stars (each lies where it stuck), a bola (down they go, and are bound), glass knives (they splinter), a disc of lodestone (it comes back and brings home whatever lies loose on its way), an iron crossbow, a blunderbuss (six balls), a dust devil (a whirl of sand that hurts again and again), thunder stones;
  - *steel:* steel arrows (through two), steel glaives (two, one round either side), steel javelins (through all in a line), a repeater (three bolts out of one arrow, one behind another), a long gun, an opal staff (five colours, and each does something else);
  - *what the far lands give to any bow and any gun:* fire arrows and fire bullets, feather arrows (twice as far), frost bullets, coral shot (seven small ones), spore shot (a cloud).
- **Within a stage all of them do about as much**: what differs is how. What each does in a second to somebody who stands still is measured in every run of the tests (`ArsenalTests.WithinAStageTheyDoAboutAsMuchAsEachOther`) and held to within three tenths of what its stage is meant to do. Short reach, danger and slowness are paid for, and what holds
  somebody or throws them back does less harm.
- **Thunder glass is made by nobody but lightning**: a small cloud (0269) leaves some where it strikes sand, one stroke in three. So a creature that was a nuisance is worth leading onto a beach.
- **A gun and a crossbow keep what is put in them** (`Bowshots`): a bow sends the arrow itself, harder and faster; a gun's ball and a crossbow's bolt are its own, with the cold, the fire, the spores or the weight of the load laid over them. A new arrow fits every bow and every crossbow, a new bullet every gun, without a line more. The five shooters there is only
  one of make something of their own of whatever is put in them, as before.
- **New words of a shot** (`ShotKind`): `Over` (over rock), `Bends` (two that come round from either side), `Trails` (one behind another), `Gathers`, `Splinters`, `Floors`, `Venom`; of a thing (`ItemKind`): `PullsFar`, `PullsInto`, `KeepsLoad`. Each is a number or a name on a line, and any new weapon may use it.
- **What is shot leaves from what is held**: a ball at the mouth of the gun, and the fire and smoke there too (until now they were beside it when one aimed aslant); a bolt at the nose of the crossbow; what is thrown at the hand.
- Whoever falls over and whoever is poisoned is one rule for blows and for shots (`Fighting.Lays`).

## Consequences

- One can begin as a thrower or a caster on the first evening and stay one.
- What is thrown is used up, and is made in handfuls of five or ten out of one bar: throwing costs ore, as shooting costs arrows and casting Glow.
- The whole suite was not run before 0284 was pushed, and four tests that list whole tables failed in CI. A decision that adds to the tables runs all of it first.
- Left out: what wants something new of the owner's choosing (arrows that put to sleep, friends for hire of brass and steel, fishing tackle, spells).
