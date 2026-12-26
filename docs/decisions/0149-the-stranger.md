# 0149: The Stranger gets up

Status: accepted; the look and the fight are approved ("Really good boss fight!"), its music and his cloak are for the owner to judge. Added to by 0152: a second form, and more tricks. Amended by 0153: every attack does twice the harm; and by 0154: how his cloak is seen on the explorer. Date: 24 December 2026.

## Context

The owner: "maybe the hooded stranger when talked to turns into a mini boss enemy! Barkeeper hides behind bar - panic across the room!" And of him: he "should just sit alone at a table not talking or doing anything really!"

## Decision

**It begins only by sitting down across from him**, with E or a click on the chair. He looks up, and the candles turn blue from his table outwards. Whoever gets up within 3.2 seconds has only been looked at. Then he rises, opens his wings and throws them off their chair.

**The house runs and hides** (`Tavern.Panic.cs`, `TavernHides.cs`): a fright goes out from him, and whoever it reaches runs to a place of their own: behind the bar (Holger always), under the tables, where only their eyes are seen, into corners and doorways. Frode and Agnete finish their game, Jonas sleeps, and Berit calls from the kitchen. What is called out never hides him or the player (`AddBubbles`), and nobody says what somebody else has just said.

**Three parts, of 210 health each** (`Sim/Dare`), and each of his tricks shows itself first:

- A wing drawn back, and then he goes through where the player stood. After it there is nothing in his wings for a moment.
- A fan of feathers, which stand in the floor and are called home to him a moment later: nobody should stand between them and him. In the last part they are a ring of twelve.
- One beat of both wings for whoever stays under him, which only pushes.
- At the end of a part he comes apart into ravens, and one of them has his eyes. Struck, he falls to the floor, dazed. In the last part its eyes shut now and then.

Holger throws a mug once a part to a player who is badly off.

**Won**, he is on his chair again as if nothing had been, pays for the glasses, and the house cheers. For the rest of that evening there is somebody he will talk to. The first time he gives his cloak. Each time he tells which way a hidden place of the world lies. At four in the morning he is gone, and 62 hours later he is back and can be fought again.

**Lost**, the player wakes in the bed upstairs an hour later; nothing is lost.

**His cloak** (`Player.Ravens.cs`): the same way walked twice, quickly, is gone as a burst of ravens, some four tiles, over low things, water and pits, never through a wall, a tree or a door; for 7 Glow and half a second's rest. That it was twice is the client's to say (`TwoSteps.cs`, `PlayerInput.Dashes`). It is worn as a trinket and **seen on the explorer**: a fourth part of the figure, over whatever else is worn (`FigureLook.Back`, `explorer.py`'s `BACKS`): violet cloth, three rows of feathers, a raven's skull on one shoulder. Its picture in the bag is the same cloak.

**The fight is a system of its own**, as the waking stone's is (0122): a `DareState` only while he is up. He and his ravens are beings that any blow, shot or friend can strike.

**Not a note** while he looks up. Then the piano in the hall plays by itself, the house's own tune in E minor (`Music.Dare.cs`).

## Consequences

Saved in the middle of it (`DareJson`) and hashed; `TavernSavingTests` saves as he looks up, with his feathers in the air, as ravens, and with the player as ravens. `DareTests` plays it by the rules with somebody who sees a sign a third of a second late (`DareFighter`): with a stone sword and no armour they win in about a minute and a half, six times of six, and lose half their health; whoever sees it half a second late wins two of six (`SANDBOX_MEASURE=1`). `DareFilmTests` plays it in the window with keys alone.
