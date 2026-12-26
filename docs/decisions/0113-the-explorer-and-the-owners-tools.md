# 0113. The explorer: a walk by strides, a hand that holds a tool only while it uses it, and the owner's own tools

Status: accepted (the owner's choice, 22 December 2026). Changes the figure of engine guide §6 and the tools of 0018 and 0037. **How a blow is
drawn is changed by 0116**: the tool turns round the hand, and there is no crescent.

## Context

The owner, shown four looks with a walk and a blow (`tools/mockups/look_player.py`): "I like the explorer character the most!",
and then: "character sahould never idle hold weapon, so fix that." They had drawn tools of their own that day
(`docs/art/licensed/09-tools.png`): "Let's work a lot with that and go that direction more!" Until now the figure stood still in
three pictures, was lifted a pixel through half of each stride, and held nothing, whatever it struck with.

## Decision

- **The player is the explorer** (`FigureLook.Player`): chestnut hair, brass goggles pushed up, a red neckerchief, a cream shirt, a
  leather waistcoat, blue trousers. The delver's drawings are gone; the hare and the miner stay in the mock-ups.
- **A walk of four pictures, by the stride and never by the clock** (`FigureArt.Walk.cs`): a foot down as a stride begins and is
  heard, the body passing over it through the stride's second half, then the other foot. The scene counts which foot is
  next by seeing each stride begin (`Scene.Player.cs`); the simulation knows nothing of feet. The pixel's rise is the mover's
  height, as it was, so a passing picture has legs a pixel longer.
- **The hands are empty but for the moment of a use** (`Doing`, `Scene.DoingOf`): a blow on its way, down, then put away; while the
  button is held the arm comes up again for the next. A shot shows the bow, a placing a hand held out. All of it is read from
  `Player.SinceUse` and `Player.Using`, and is timed to land when the blow does.
- **The tools are the owner's**, pixel for pixel in shape: their small sword and pick in wood, their middle ones in stone, knapped at
  the edge, and a bow by their rules; written out by `tools/mockups/export_tools.py` into `ToolArt.g.cs`. The same picture is in the slot,
  on the ground and in the hand, turned over and never turned round, so every pixel stays one.
- **A blade's path is seen** (`BlowKind.Sweeps`, `SlashArt`): a white crescent for the tenth of a second it takes.

## Consequences

A figure using something is drawn on a wider frame (`FigureArt.BlowWidth`); whatever wants the figure's size asks `FrameWidth`, as
the thinning of crowns does. Worn armour is not yet seen on the figure. Copper, iron and gold, the axe, the shovel and the hoe
are drawn and wait for things to be made of and done with. Another look for the player is a `FigureLook` and its parts.
