# 0028: What the interface asks of the simulation is an order, carried out at the next tick

- **Status:** accepted
- **Date:** 2026-12-11
- **Amended:** 2026-12-11, after the interface's first and second reviews; what changed is listed under Amendments, and the lines in Decision are as amended.

## Context

The guide's §9 has the interface act on input first, and a click over it never reach the world; §8.2 says the
interface belongs to the window and has sessions attached to it. Moving stacks in the bag, throwing and typing
commands change the world, and saving (decision 0024) holds that save, load and play on equals playing straight
through. If the interface changed the bag between ticks, what a frame did would depend on how many ticks fell
in it, and a test could not replay it.

## Decision

- **An order** (`Sim/Order.cs`) is what the interface asks: a click on a slot (left or right), shift and a
  click, a slot swapped with a slot of the hotbar, a throw (all or one), putting a lifted stack back, or a
  line of the console. Orders are queued (`Sim/Orders.cs`) and carried out at the start of the next tick, in
  the order given, after the world is made and put away and before the player steps, so that a stack moved
  into the held slot is held that tick.
- **They are input**, like intents: never saved, never hashed. Tests write them directly (`Play.Ask`).
- **The interface shows the bag as the waiting orders will leave it** (`Orders.Preview`): at more than sixty
  frames a second a frame may run no tick, and a press and its release in two frames must agree.
- **What the interface took** of a frame's input (`Ui/Taken.cs`): the mouse's buttons while a press of them is
  its own or a window is open, every key while the chat is typed into, the number keys over a slot of the open
  bag, the wheel over a window, the gamepad's buttons while the bag or the chat is open, the sticks while the
  chat is (the player stands still), and the right trigger while a pull of it is the interface's. The controls
  leave that alone; with the bag open, the aim still follows the pointer and the sticks still walk.
- **A press belongs to where it began**: begun over the interface, or with a window open, it never reaches the
  world, even dragged out over it; begun in the world, it keeps using until it is let go, even over the hotbar.
  Opening a window ends a use: a mouse button, or the right trigger, held as a window opens or the game pauses
  is the interface's until it is let go, so shutting the window never brings it back. **Escape** ends a pause,
  else shuts the chat, else the bag, else pauses; **B** does the same but never pauses.
- **A click shorter than a frame counts** (guide §9): a mouse button that went down and up between two frames
  counts as down for one (FNA's `Mouse.ClickedEXT`). FNA has no such event for a key, only each frame's state,
  so a key pressed and let go within one frame is lost; what is typed comes as events and is never lost.
- **A frame makes nothing new** for the collector, once its glyphs and lines are made: input is fed into kept
  dictionaries, counts and levels come from kept figures (`Ui/Figures.cs`), lines broken and their widths are
  kept, a line of text is laid out into a struct (`Engine.Text.IGlyphSink`), and flags are tested with `&`,
  because `Enum.HasFlag` boxes until the JIT has optimised a method. `InterfaceCostTests` holds it.
- **The session tells, the interface shows** (`Sim/Note.cs`): what was taken up, no room for a drop, a tile too
  hard for the tool, and the console's answers are notes raised as events. Nothing in the simulation reads them
  back, so the world plays out the same whether anyone shows them.

## Consequences

- `GameSession.Step` carries out the orders after `Keeping` and before `Fighting.Gather`.
- A lifted stack is the session's (decision 0029), so it is saved; the orders that would put it back are not,
  and the interface orders a put-back whenever the bag is shut with something lifted: on shutting it, once a
  world is opened, after dying, whatever else is open (the chat too).
- `Orders.Preview` is the bag itself when nothing waiting moves anything in it, else a copy with the moves
  done. A console command is not foreseen: what it gives shows from the tick that carries it out.
- A test of the interface plays through the window's own frame (`Hands`); a test of the bag's rules writes
  orders.

## Amendments (2026-12-11)

- **What the interface took** (first review, findings 2 and 8; second review, finding 1 and a nit): the pad's
  buttons and the sticks while the chat is open; a mouse button or the right trigger held as a window opens,
  shuts or the pause ends is the interface's until let go, each button on its own (`Taken.LeftButton`,
  `Taken.RightButton`), counting a window open as the frame began, so the press that clicks "Go on" never
  reaches the world. Before, a held click on "Go on" placed a torch or dug, and the right button held through
  a window kept the left from the world.
- **Escape's order** (first review, finding 10): it ends a pause first; B shuts the chat too.
- **A click shorter than a frame counts** (first review, finding 1): the mouse's presses are latched; FNA has
  no event for a key, so a key pressed and let go within one frame is still lost.
- **A frame makes nothing new** (first review, finding 13; second review, a nit): the line breaking that made a
  closure even when kept, `Enum.HasFlag`'s boxing, and the window's reading of the hardware (now two kept
  frames filled in turn) are gone; `InterfaceCostTests` holds a frame, and a reading, to nothing.
- **The preview** (a nit): a console command is not foreseen; and the put-back of a lifted stack happens
  whatever else is open.
