# 0201: A wall is tall: what is past its edge is in it

Date: 29 December 2026. Status: built, shown to the owner (`93-mining-sideways-only-the-tip-goes-in.mp4`), his word to come. Amends 0113, 0116, 0193 and 0198 for whoever stands beside a wall.

## Context

A picture is flat: it stands before a wall or behind it as a whole. An arm with a pick is not, and beside a wall both are wrong.

- It stood by the feet of whoever held it. A block beside them stands as far down the screen as its tile goes, so whoever stood high in their tile had their pick behind it, and whoever stood low had it before it. The owner (11:30): "There is something with the pick sometimes hiding behind block when mining sideways. Think it should almost always be on top?"
- So for half an hour everything one used was seen over every block. He (11:58): "But pickaxe above walls now looks like you are above them ruining depth a bit.. What are some other alternatives? It disappearing "into" the walls? Please research, suggest and show options".

Others have met it: a common answer is to tilt the picture in depth, so that its foot is behind what stands before it and its head is not (GameMaker's blog, "Z-Tilting"). And of a stroke with a pick people who animate say: lean back first, then forward and down with weight, and let something come of it where it lands.

Four ways were shown side by side (`91-mining-sideways-four-ways.mp4`, `92-…`): as it was; into the wall, half of it seen; into the wall, faintly seen; and down onto the edge of the block. He (12:11): "The thing is the wall should be relatively tall so to speak? So maybe it is behind the wall, but just the tip - if you get me? No swinging so much down as it would hit the side? So only a small portion has to go behind wall?"

## Decision

**A wall counts as higher than anybody reaches.** Of whatever somebody holds, and of the hand that holds it, all that is past the edge of a block beside them, in the row of tiles they stand in, is in the rock and not drawn, as far up the screen as that wall goes on. It holds for every tool and weapon, on both sides, whichever way they face. The scene works it out from the tiles (`Scene.Player.Room.cs`, `RockCut`), and the renderer draws the picture in three pieces; nothing new is made for it.

**Whoever digs makes room for it.** A pick is some twenty pixels long and one can walk to within four of a wall. So one who digs to a side stands back from it, up to ten pixels, as far as there is room behind them, or steps up to four nearer. They step there as the first stroke begins and back as the last ends. It is the picture's alone: where they are, what they reach, and what strikes them does not change. Whoever strikes or shoots up or down a shaft
steps away from the wall their hand is at.

**The stroke stops at the side** (`FigurePose.Dig`, five places, `explorer.py`'s `DIG`): from behind the head over it, forward and a little down, until the tip meets the block, upright before them with their face free of it; there it goes in a pixel or two and comes loose. In a shaft a tile broad there is no room behind the head, and it begins upright over it (`RoomToDig`). Rock more than a tile off is dug with the whole swing there was.

A tool that is behind somebody (over a shoulder, beyond the head seen from behind) is behind them and yet before the wall beside them. A picture cannot be both, so what they hide of it is cut out of it, once for each moment of a stroke in each outfit (`ArtLibrary.Behind`).

## Consequences

- The figure has five poses more from each side; toward us and away from us they are those of a chop, and take no room.
- A sword swung at a wall one stands at is hardly seen: it is in the rock.
- `StrokeTests` holds it: nothing in the hand is ever seen over a wall beside them, for every kind of tool, all four ways, wherever the feet are; and of a pick at least two thirds are seen while it is in the rock.
