# 0171: How they fight: each in a way of its own, and never in a heap

Status: accepted (the owner's asking, 27 December 2026); every number is his to judge by feel. Amends 0018 and guide §8.6 (the chase), 0114 (how the slimes come on), 0148 (what a friend shoots) and 0170 (a bite is a run).

## Context

The owner, of the eight backs and the slimes: "Also add more attack/fight behavior to these, slimes, etc. they shouldn't necessarily just run towards player - they will all end up in a big clump on top of each other! Need more randomness in terms of circling, how far back they go between attacks etc. altså beetles can dash not only horizontal! Any direction towards player etc.! Much more engaging fights with personalities by enemy!"

And of the first film of it: "I do notice in this video, there is a little bit of a long window where none of them try to attack the player - maybe because he is moving around messing with their distance criteria? Feel like should be easier for them to trigger 'attack preparation' and once triggered they try - although may miss!" And: "I do agree that some weapons can cancel attack buffers - keep in mind and maybe give to some melee weapons - although eg not ranged pistol for example".

Until now a creature that had noticed somebody walked straight at them and struck as soon as it could, and so did all the others, by the same line.

## Decision

**Who each of them is, is a line in a table** (`Content/Manners.cs`; what each number means is `MannerKind.cs`'s). The words are the design, the numbers how it is done:

| | who it is |
|---|---|
| Mossback | stubborn: goes round close by, rears, throws itself at you, gives a little ground. Struck, it springs back or bites straight back; hurt, it only gets angrier |
| Cinderback | hot-headed: closer in, sooner back, and as often as not it bites twice |
| Stoneback | gives no ground and goes round nobody. Struck three times it shuts itself up, a stone again, and hardly anything gets through; then it bursts open, and whoever stands beside it is thrown |
| Slagback | the same, and it bursts open in flames |
| Plateback | cowards, and a pack: they ring you in, dart in one at a time, nip and are off, or only pretend. One that is struck runs, and as one falls all of them do |
| Emberback | a pack that has lost its fear: two at once, from two sides, leaving little fires |
| Hornback | paces far out, looks you over, charges. If it has missed it may wheel round and charge again on the spot |
| Scorchback | does not know when to stop: up to three charges, criss-cross |
| Moss slime | playful: zigzags up, sits and wobbles at you, comes and thinks better of it, leaps, bounces off |
| Petal slime | pushy: hardly gives way, often leaps twice; the two that are left of it go round you opposite ways and take turns |
| Puddle slime | lies in wait; if you were quicker it slinks off and lies in wait somewhere else |
| Ember slime | hops round you first and sets the ground alight about you, then comes in to go off |
| Bone slime | would rather not be near you: spits its skull and makes off until it has it back |

**Between its blows it is up to something** (`Ploy`, `Ploys.cs`): it goes round, stands and looks, comes in, gives ground, runs, springs aside. What, for how long, which way about and how far off is drawn each time it changes its mind, a second or so apart, from the session's own chances; one time in five it goes a good deal farther off than it mostly does. So no two goes are alike, and none of them trembles. Each of a kind does it a little faster, longer or farther off than the next, by its number. Under a share of its health some are beside themselves (`Wild`): faster, sooner back, one blow more; one that is roused steams.

**They are not one heap** (`Crowd.cs`):

- They take turns. Two at the most are at a blow at once, of all kinds together (`Crowd.Together`), and of some kinds one. Next is whoever is most due: has been ready longest, but for how much farther than the others it would have to come; and one of a pack goes the sooner for somebody who has their back to it. So nobody waits for one that is running after them and does not get near.
- They keep out of each other's way, and while they wait they spread: each goes round to where there is most room (`Crowd.Room`, `Spreads`), so that five platebacks stand all round one within some three seconds.
- One that hops does not come down on top of another.

**It is never quiet for long.** A blow begins from as far off as it can still get somebody (`StrikesWithin`, three and a half tiles for a bite), and from farther yet by one that has been ready for a while (`Mob.Itches`), which also breaks into a run. Whoever walks up to one is not run from: it is ready the sooner (`Bristles`) and gives less ground (`Yields`). One that has been struck again and again strikes back the surer. `MannerTests.ItIsNeverQuietForLong` measures it, with somebody who stands, one who walks about without a pause, and one who fights: with three or more of them there, nine times in ten the next makes ready within 2.7 seconds (five platebacks round one who walks about: 0.9; before, 3.0, and once 7.7).

**A bite is a short run**, as a hornback's charge is a long one (`BlowKind.Runs`, `Charge.cs`), straight at whoever it is after, whichever way that is, and a little past where they were (`Past`). It turns after them until it has made up its mind (`SetFor`, a quarter of a second before it goes), and then reckons with the way they are going, now more of it and now less (`Leads`, `LeadsTo`): one who only walks on is met about one time in four or five, one who steps aside in that quarter of a second never.

**Once it has begun it comes.** No blow or shot puts it off, unless it is a heavy one, in hand (`BlowKind.Breaks`): the frying pan is the first, Ulf's fists the second, and hammers and maces may follow. Whatever is struck with one while it makes ready loses that blow, and stands there for a second with stars over its head (`Ploy.Dazed`). The horned ones and those of stone are too heavy even for that (`CreatureKind.Steady`).

**A blow may be answered**: some spring aside as one swings at them; struck, one springs back, another strikes back at once, steaming.

What a creature is up to is saved with it (`mind`) and hashed.

**How hard each is** is measured (`SANDBOX_MEASURE=1 tools/check.sh MannerTests`): `BeastFighter`, somebody with a stone sword and no armour who goes by what can be seen, told how late they notice a warning. Hearts it costs them, of ten, a careful one and a careless one, after this decision:

| | careful | careless |
|---|---|---|
| a mossback; four of them | 0.4; 2.4 | 0.5; 4.7 |
| a stoneback | 0 | 1.8 |
| three platebacks | 0.1 | 1.2 |
| a hornback | 1.0 | 6.0 |
| two cinderbacks | 3.4 | 3.7 |
| a slagback | 0.2 | 3.6 |
| three emberbacks | 0.9 | 3.0 |
| a scorchback | 4.3 | 9.8 |
| two moss slimes; two petal slimes | 0.7; 0.6 | 1.0; 1.1 |
| a bone slime; a puddle slime | 0; 0.5 | 0.8; 0.5 |

**A friend's shots** go where their mark will be (`Company.Fights.Leads`), and faster, since nobody stands still any more.

## Consequences

- A new creature is a line in `Manners` as well as in `Creatures`; with none it is refused by a test. `Manners.None` comes straight on, as the queen of the petal slimes does.
- A test of a creature may no longer count on it walking straight up to the player: let it come (`StepUntil`), or give the world a seed.
- A new weapon says whether it `Breaks`; nothing that is shot does.
- What is drawn from the session's chances in a fight has changed, so a scripted fight plays another way than it did.
- Whoever changes a number measures it again, and looks at the films: `BackFilmTests`, `SlimeFilmTests` (`FightStage`).
