# 0030: Chat and the developer's console

- **Status:** accepted
- **Date:** 2026-12-11

## Context

The guide's §9: "Commands in the chat (`/give`, `/spawn`, `/time`, `/find`) are the developer's console.
People and tests both use them." The game has no players to chat with; it has a console worth having.

## Decision

- **The chat** (`Ui/Chat.cs`, `LineEditor.cs`): Enter opens it (the / key opens it with a / begun), Enter sends,
  Escape shuts it. Typing inserts at the caret; Backspace, Delete, Home, End and the arrows edit; Up and Down
  bring back what was sent; Tab completes a command's or a kind's name, again and again through what it could
  be; Ctrl and V pastes the clipboard's first line. Text comes as the system gives it (`InputFrame.Typed`), and
  the system's text input is on only while the chat is open. While it is open every key is the line's: the
  player stands still. Its log keeps fifty lines; shut, the last lines show for ten seconds and fade.
- **The console is the simulation's** (`Sim/Commands.cs` and its parts): a line that begins with a / is an
  order, carried out at the next tick; its answer is a note, logged in the chat. `/give <item> [1–999]` (what
  does not fit lies at the player's feet), `/spawn <creature> [1–20]` (on open ground nearest the aim, two to
  eight tiles off, never under the player, in a fixed order), `/time` (how long the world has been played) and
  `/time pass <n>[s|m]` (up to ten minutes, run as extra ticks a frame while the player stands still; saved and
  hashed), `/find <tile, creature, item, chamber or start>` (the nearest in the cave about the player, marked in
  the world for ten seconds), `/help [command]`. A kind is found by its name, its title, its name with spaces,
  or the beginning of one alone; a near miss is answered with the nearest name.
- **Nothing is left to chance**: no command draws from the session's random source.

## Consequences

- Tests give things with `/give` as a player would, or with `Play.Command`.
- The console is always on. Whether it ships to players is the owner's to say.
