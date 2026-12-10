# 0020: The game without its window, and a test that plays with keys

- **Status:** accepted
- **Date:** 2026-12-10

## Context

The first playable is to be proved by a scripted play test that does everything a new player can, "by
keyboard and mouse or gamepad". The play helper so far (`tests/Support/Play.cs`) writes intents, which skips
the interface, the controls, the pointer's way from the screen to a tile, the ticker and the camera. Those
lived in `App`, which needs a window.

## Decision

- **`Playing`** (`Game.Client/Program/Playing.cs`) is the game being played with no window: the session, the
  controls, the ticker, the camera and the scene. `Update(input, seconds)` is the first half of the guide's
  frame (§7): the interface acts first, the rest of the input becomes intents, and the session steps as many
  ticks as are due. `Compose(width, height, seconds)` is the second: everything that moves is placed between
  its last two ticks and the camera eases after the player. `App` owns one and adds the window and the GPU.
- **`Hands`** (`tests/Support/Hands.cs`) is the guide's second play helper (§11): it owns a `Playing` and
  feeds it the hardware's state as plain data, a frame at a time: keys held, the pointer kept over a place in
  the world, the left button, a gamepad's sticks, trigger and buttons. It never writes an intent. It can walk
  to a place as a player does, letting go of the key in time to stop, and find a way round what stands
  between by searching the tiles.
- The first playable's script (`tests/Game/FirstPlayableTests.cs`) is written with `Hands`, finds its places
  from the start room as written, and names each moment; a GPU test plays the same script through the real
  renderer and takes a frame of the whole window at each moment (`FirstPlayableFilmTests.cs`).

## Consequences

- What the test plays through is what the window plays through, up to reading the hardware and drawing.
- The guide's last test of this kind, a script that sends real keys to the real window, is still to do: it
  needs a way to send keys to a window under xvfb.
- `Play` stays for tests of the simulation alone, where intents are the right level.
