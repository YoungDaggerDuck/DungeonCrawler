# m11-sound: for the owner to judge

Everything here is synthesized in code; nothing is recorded, and the melodies are our own. The files are made by
`tools/check.sh` in `build/sounds/` and uploaded by CI as the artifact `sounds` (download it from the pull
request's latest run). `build/sounds/list.md` says what every file is, how long and how loud. Each item below
has one question; a short answer to each is all that is needed.

| What | Files | The question |
| --- | --- | --- |
| The interface | `effects/ui.click-*.wav`, `ui.open-*`, `ui.shut-*` | Are the click and the window's open and shut soft and short enough to hear a hundred times? |
| What happens to the player | `effects/pickup-*`, `craft-*`, `wake-1`, `level.up-1` | Do taking up, making, waking and a level gained each sound like what they are? |
| Steps | `effects/step.earth-*`, `step.stone-*`, `step.wood-*` | Do earth and stone sound different underfoot, and are the steps quiet enough under everything else? |
| Step cadence | `play.wav`, from 2 s to 3.2 s (walking east) | A step falls at each tile walked, 4.5 a second at the starting speed and faster with the walking skill: is that the right pace, or should a stride be longer? |
| Digging | `effects/dig.earth-*`, `dig.stone-*`, `dig.wood-*` | Does each strike sound like a pick into earth, stone and wood? |
| Breaking | `effects/break.earth-*`, `break.stone-*`, `break.wood-*` | Does the last strike sound like the thing giving way? |
| Placing | `effects/place.earth-*`, `place.stone-*`, `place.wood-*` | Are placing sounds right, and different enough from digging? |
| Too hard | `effects/clank-*` | Is the ring of a tool off stone it cannot break clear without being harsh? |
| Fighting | `effects/swing.light-*`, `swing.blade-*`, `bite-*`, `loose.bow-*`, `shot.lands-*` | Do the swings, the mossback's bite and the bow read at once in a fight? |
| Hurt and dying | `effects/hurt.beast-*`, `die.beast-*`, `hurt.player-*`, `die.player-1` | Is the player's hurt told apart from a creature's, and do the deaths feel final? |
| The title's piece | `music/title.wav` (46 s, then 8 s past where it loops) | Is a gentle flute and bell piece in G the right feel for the title? |
| The cave's piece | `music/cave.wav` (55 s, then 8 s past where it loops) | Is a slow bell, pluck and pad piece in D minor the right feel underground? |
| The music's width | both songs | Every instrument plays in the middle (mono). Should the parts be spread left and right? |
| A room's tail | everything | Every sound is dry, with no echo. Should the cave have a little reverb? |
| The default volumes | `play.wav` | Music at 60% and sounds at 80% (each heard as its square): is the music under the sounds by the right amount? |
| The lift on sounds | `play.wav` | Every sound effect is lifted 6 dB against the music (`Soundscape.Lift`): louder, quieter, or right? |
| Pausing | in the game | The music plays on while paused (only the world stops). Should it be hushed while paused? |
