# 0030: Chat and the developer's console

- **Status:** accepted
- **Date:** 2026-12-11
- **Amended:** 2026-12-11, after the interface's first review and the owner's asking; listed under Amendments, and the lines in Decision are as amended.

## Context

The guide's §9: "Commands in the chat (`/give`, `/spawn`, `/time`, `/find`) are the developer's console.
People and tests both use them." The game has no players to chat with; it has a console worth having.

## Decision

- **The chat** (`Ui/Chat.cs`, `LineEditor.cs`): Enter opens it (the / key opens it with a / begun), Enter sends,
  Escape shuts it. Typing inserts at the caret; Backspace, Delete, Home, End and the arrows edit; Up and Down
  bring back what was sent; Tab completes a command's or a kind's name, again and again through what it could
  be; Ctrl and V pastes the clipboard's first line. Text comes as the system gives it (`InputFrame.Typed`), and
  the system's text input is on only while the chat is open. While it is open every key is the line's, and
  the gamepad too: the player stands still. B shuts it as Escape does. Its log keeps fifty lines; shut, the last
  lines show for ten seconds and fade. The line typed is cut at both ends of its field, the caret always in it.
  Text, Backspace and Delete repeat at the system's own rate, as in any field one types in; the caret's arrows
  repeat at the engine's (§9), counted so that a slow frame loses none.
- **The console is the simulation's** (`Sim/Commands.cs` and its parts): a line that begins with a / is an
  order, carried out at the next tick; its answer is a note, logged in the chat. `/give <item> [1–999]` (what
  does not fit lies at the player's feet), `/spawn <creature> [1–20]` (on open ground nearest the aim, two to
  eight tiles off, never under the player, in a fixed order), `/time` (how long the world has been played) and
  `/time pass <n>[s|m]` (up to ten minutes, run as extra ticks a frame while the player stands still; saved and
  hashed), `/find <tile, creature, item, chamber or start>` (the nearest in the cave about the player, marked in
  the world for ten seconds), `/glow [amount]` (decision 0033), `/help [command]`. A kind is found by its name,
  its title, its name with spaces, or the beginning of one alone; a beginning of several is answered with
  those, to choose from ("'wood' could be wood-pick, wood-sword or wood-bow."); a near miss with the nearest
  name. Tab completes only what the command takes there: an item after /give, a creature after /spawn.
- **Nothing is left to chance**: no command draws from the session's random source.

## Consequences

- Tests give things with `/give` as a player would, or with `Play.Command`.
- The console is always on. Whether it ships to players is the owner's to say.

## Amendments (2026-12-11)

- **The player stands still** with the gamepad too, and B shuts the chat (first review, findings 2 and 10).
- **The line typed** is cut at both ends of its field, from one running width kept by the chat (first review,
  finding 3; second review, finding 3: the cache was static, and is now the chat's own, `LineFit`).
- **Repeats** (a nit): the caret's arrows repeat at the engine's rate, counted so that a slow frame loses
  none; text, Backspace and Delete at the system's.
- **Names** (first review, finding 11): a beginning of several is answered with them; Tab completes only what
  the command takes.
- **`/glow`** (the owner's asking, decision 0033); it refuses NaN, infinity, a sign and an exponent.
