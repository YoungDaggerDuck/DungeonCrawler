# 0028: What the interface asks of the simulation is an order, carried out at the next tick

- **Status:** accepted
- **Date:** 2026-12-11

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
  bag, the wheel over a window, the gamepad's buttons while the bag is open. The controls leave that alone; the
  aim still follows the pointer and the sticks still walk.
- **A press belongs to where it began**: begun over the interface, or with a window open, it never reaches the
  world, even dragged out over it; begun in the world, it keeps using until it is let go, even over the hotbar.
  Opening a window ends a use. **Escape** shuts the chat, else the bag, else ends a pause, else pauses.
- **The session tells, the interface shows** (`Sim/Note.cs`): what was taken up, no room for a drop, a tile too
  hard for the tool, and the console's answers are notes raised as events. Nothing in the simulation reads them
  back, so the world plays out the same whether anyone shows them.

## Consequences

- `GameSession.Step` carries out the orders after `Keeping` and before `Fighting.Gather`.
- A lifted stack is the session's (decision 0029), so it is saved; the orders that would put it back are not,
  and the interface orders a put-back whenever the bag is shut with something lifted: on shutting it, once a
  world is opened, after dying.
- A test of the interface plays through the window's own frame (`Hands`); a test of the bag's rules writes
  orders.
