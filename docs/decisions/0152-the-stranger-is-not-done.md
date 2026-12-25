# 0152: The Stranger is not done

Status: accepted ("This is amazing!"), amended by 0153: his white quill and what he struck with it are gone, he is a whirlwind instead, and all he does does twice the harm. Date: 25 December 2026. Adds to 0149.

## Context

The owner, of the fight: "Really good boss fight! Keep all existing - add a second harder phase and more different attacks here! He should be quite a bit more difficult!!"

## Decision

**Nothing of the first form is taken away**, and its first part is as it was. Two new tricks come into its second and third part:

- **His ravens abreast** (`Dare.Lines.cs`): they gather along one side of the hall, wing to wing, and fly across it. There is one gap, always where the player can be by the time they are there. Or one makes one: any of them that is struck is gone.
- **Into the floor** (`Dare.Shadow.cs`): he melts, and a pool of shadow comes gliding after somebody, under tables and all. It stops, boils, and he bursts out of it.

**When his third part is gone he goes down on the floor, and it looks as if that were all** (`Dare.Crown.cs`). The music stops; somebody asks whether that was it. Then the candles go out and the evening goes out of the house (`TempleView.Gloom`, on the tavern's own floors alone), all the feathers of the hall come back to him, and he gets up as what he is: half as large again, four wings, cold eyes in all their feathers, a crown of horn, and in his hand the quill he writes with. The same skull and the same two coals of eyes. It throws whoever stands by across the hall and hurts nobody.

**Two parts more, of 220 and 230 health**, and tricks of their own; the old ones come between them:

- **He strikes with the quill** (`Dare.Pen.cs`), its feather for a blade, across all that is before him, two or three times in a breath. Behind him one is safe, and out of its reach.
- **He writes** (`Dare.Pen.cs`): the nib to the floor, and through where somebody stood in one bent stroke, two or three of them. The ink lies there for a moment, and then burns from its beginning to its end.
- **He goes up under the roof and it rains feathers** (`Dare.Sky.cs`), everywhere but in lanes two tiles broad; three times, and then he comes down on somebody.
- **He is three** (`Dare.Three.cs`), one on each side of somebody. Their eyes light up in turn, and in turn they go through where that one stands. The last is he.
- Between the two parts it is **a storm**: feathers and rows of ravens from both sides by turns. Whoever is still on their feet has him before them out of breath.

**Every one of them shows on the floor what it is about to touch**, in the same cold light: a part of a round before the quill, the stroke before it is written, a round where he will burst out or come down, a ring under each feather. What a trick asks for is one thing each time (step aside, get behind him, keep going, find the gap, find the lane), and `KingTests` holds for each that doing it is enough and not doing it hurts. A row's gap and a shower's lane are chosen by how far the player can walk by then, round the tables (`TavernMap.From`).

**From far off he is harder to hurt in his second form** (a quarter, not half): with a bow the fight was over in the time a sword takes for its first half.

**Behind the bar is no place to wait.** Where his wings do not reach he throws feathers, as before, and in his second form every other time he goes up, and it rains there too.

**The house gives advice** about each new trick, twice in a fight, and then they must know; one piece of it at a time, and always where it can be read: a bubble at the window's edge is moved in, and none lies under the hearts (`Scene.HoldWords`).

**Drawn** as the little folk are (`tools/mockups/raven_king.py`, `export_king.py`): nineteen poses from four sides. So many feathers took the sculptor's core twenty seconds a picture; `sculpt_quick.c` asks along each square of the picture only the rounds that can lie there, and meets the same.

**The song** (`Music.King.cs`) is the first one gone over by an organ, quicker, and begins as his wings open.

## Consequences

A fight is five parts and some three minutes. Saved in the middle of each new thing and hashed (`TavernSavingTests`): `strokes`, `shades`, `shower`, `showerFor` and `storm` are new in `dare`. `DareTests` with `SANDBOX_MEASURE=1`, a stone sword and no armour, twelve evenings each: whoever sees his signs a fifth or a third of a second late wins ten and eleven times, but loses more health than they have (116 and 136 of 100; it was half of it) and needs the mugs that are thrown to them; half a second late, never (it was two of six); with a bow, always, for 88. The numbers go up and down by a few from one change to the next: twelve evenings are few. Whoever loses wakes upstairs as before and may sit down again.
