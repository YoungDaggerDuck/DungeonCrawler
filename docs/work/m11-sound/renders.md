# The renders

A copy of `build/sounds/list.md` as review 1's fixes left it, for the pull request. The WAV files themselves are not
committed: `tools/check.sh` writes them to `build/sounds/`, and CI uploads them as the artifact `sounds`.

Every take of every sound, both songs, and a stretch of play, as WAV files (48 kHz, 16-bit). Made by
`SoundRenderTests` in `tools/check.sh`. Synthesized in code, nothing recorded; the melodies are our own.

| File | What it is | Length | Peak | Loudness (RMS) |
| --- | --- | --- | --- | --- |
| `play.wav` | a stretch of play as heard at the default volumes: the cave's song, steps, digging, taking up, placing, a fight, the bag, a level | 14.76 s | -6.6 dB | -24.5 dB |
| `music/title.wav` | the title's song, once through (45.7 s) and 8 s on past where it loops, at full music volume | 53.72 s | -4.3 dB | -16.3 dB |
| `music/cave.wav` | the cave's song, once through (54.9 s) and 8 s on past where it loops, at full music volume | 62.86 s | -3.4 dB | -16.8 dB |
| `effects/ui.click-1.wav` | a button of the interface: a small dry tick (the interface's) | 0.09 s | -16.0 dB | -32.5 dB |
| `effects/ui.click-2.wav` | take 2 | 0.09 s | -16.0 dB | -32.5 dB |
| `effects/ui.click-3.wav` | take 3 | 0.09 s | -16.0 dB | -32.6 dB |
| `effects/ui.open-1.wav` | a window opens: two soft wooden taps going up, and a breath of air (the interface's) | 0.20 s | -18.0 dB | -32.6 dB |
| `effects/ui.open-2.wav` | take 2 | 0.20 s | -18.0 dB | -32.7 dB |
| `effects/ui.shut-1.wav` | a window shuts: the same going down (the interface's) | 0.20 s | -19.0 dB | -33.7 dB |
| `effects/ui.shut-2.wav` | take 2 | 0.20 s | -19.0 dB | -34.0 dB |
| `effects/level.up-1.wav` | a level gained: bells rising up a major chord (the interface's) | 1.40 s | -11.0 dB | -26.0 dB |
| `effects/pickup-1.wav` | something taken up: two quick bright drops | 0.25 s | -15.0 dB | -27.6 dB |
| `effects/pickup-2.wav` | take 2 | 0.25 s | -15.0 dB | -28.1 dB |
| `effects/pickup-3.wav` | take 3 | 0.25 s | -15.0 dB | -28.6 dB |
| `effects/craft-1.wav` | something made: tap, tap on wood, and a bell | 0.80 s | -11.0 dB | -26.2 dB |
| `effects/craft-2.wav` | take 2 | 0.80 s | -11.0 dB | -26.3 dB |
| `effects/wake-1.wav` | waking where the player began: a swell of air and two soft bells | 1.60 s | -12.0 dB | -25.1 dB |
| `effects/step.earth-1.wav` | a step on earth: a soft thud with a little grit | 0.11 s | -14.0 dB | -29.9 dB |
| `effects/step.earth-2.wav` | take 2 | 0.11 s | -14.0 dB | -30.0 dB |
| `effects/step.earth-3.wav` | take 3 | 0.11 s | -14.0 dB | -30.0 dB |
| `effects/step.earth-4.wav` | take 4 | 0.11 s | -14.0 dB | -30.0 dB |
| `effects/step.stone-1.wav` | a step on stone: a harder, drier tap | 0.07 s | -15.0 dB | -30.5 dB |
| `effects/step.stone-2.wav` | take 2 | 0.07 s | -15.0 dB | -30.3 dB |
| `effects/step.stone-3.wav` | take 3 | 0.07 s | -15.0 dB | -30.3 dB |
| `effects/step.stone-4.wav` | take 4 | 0.07 s | -15.0 dB | -30.9 dB |
| `effects/step.wood-1.wav` | a step on wood: a hollow knock (no wooden floor yet) | 0.15 s | -15.0 dB | -31.2 dB |
| `effects/step.wood-2.wav` | take 2 | 0.15 s | -15.0 dB | -31.3 dB |
| `effects/step.wood-3.wav` | take 3 | 0.15 s | -15.0 dB | -31.4 dB |
| `effects/step.wood-4.wav` | take 4 | 0.15 s | -15.0 dB | -31.1 dB |
| `effects/dig.earth-1.wav` | a strike into earth: a dull thump and crumbs | 0.35 s | -9.0 dB | -26.6 dB |
| `effects/dig.earth-2.wav` | take 2 | 0.35 s | -9.0 dB | -27.1 dB |
| `effects/dig.earth-3.wav` | take 3 | 0.35 s | -9.0 dB | -26.9 dB |
| `effects/dig.earth-4.wav` | take 4 | 0.35 s | -9.0 dB | -26.9 dB |
| `effects/dig.stone-1.wav` | a strike into stone: a ringing tink, chips and grit | 0.21 s | -9.0 dB | -29.6 dB |
| `effects/dig.stone-2.wav` | take 2 | 0.21 s | -9.0 dB | -28.7 dB |
| `effects/dig.stone-3.wav` | take 3 | 0.21 s | -9.0 dB | -28.9 dB |
| `effects/dig.stone-4.wav` | take 4 | 0.21 s | -9.0 dB | -29.6 dB |
| `effects/dig.wood-1.wav` | a strike into wood: a chop | 0.27 s | -9.0 dB | -26.3 dB |
| `effects/dig.wood-2.wav` | take 2 | 0.26 s | -9.0 dB | -26.9 dB |
| `effects/dig.wood-3.wav` | take 3 | 0.26 s | -9.0 dB | -26.9 dB |
| `effects/dig.wood-4.wav` | take 4 | 0.26 s | -9.0 dB | -27.1 dB |
| `effects/break.earth-1.wav` | earth breaking: a deep thump and a fall of crumbs | 0.70 s | -7.0 dB | -24.8 dB |
| `effects/break.earth-2.wav` | take 2 | 0.72 s | -7.0 dB | -23.8 dB |
| `effects/break.earth-3.wav` | take 3 | 0.71 s | -7.0 dB | -24.4 dB |
| `effects/break.stone-1.wav` | stone breaking: a crack and a rattle of rubble | 0.51 s | -7.0 dB | -26.2 dB |
| `effects/break.stone-2.wav` | take 2 | 0.52 s | -7.0 dB | -25.9 dB |
| `effects/break.stone-3.wav` | take 3 | 0.51 s | -7.0 dB | -26.9 dB |
| `effects/break.wood-1.wav` | wood breaking: a splintering crack and two knocks | 0.44 s | -8.0 dB | -26.2 dB |
| `effects/break.wood-2.wav` | take 2 | 0.44 s | -8.0 dB | -25.9 dB |
| `effects/break.wood-3.wav` | take 3 | 0.44 s | -8.0 dB | -26.0 dB |
| `effects/place.earth-1.wav` | earth placed: a soft pat | 0.22 s | -10.0 dB | -26.2 dB |
| `effects/place.earth-2.wav` | take 2 | 0.23 s | -10.0 dB | -25.5 dB |
| `effects/place.earth-3.wav` | take 3 | 0.23 s | -10.0 dB | -26.2 dB |
| `effects/place.stone-1.wav` | stone placed: a clack | 0.27 s | -10.0 dB | -26.4 dB |
| `effects/place.stone-2.wav` | take 2 | 0.27 s | -10.0 dB | -27.7 dB |
| `effects/place.stone-3.wav` | take 3 | 0.27 s | -10.0 dB | -26.0 dB |
| `effects/place.wood-1.wav` | wood placed: a hollow knock | 0.30 s | -10.0 dB | -27.7 dB |
| `effects/place.wood-2.wav` | take 2 | 0.30 s | -10.0 dB | -27.8 dB |
| `effects/place.wood-3.wav` | take 3 | 0.30 s | -10.0 dB | -27.5 dB |
| `effects/clank-1.wav` | a tool too weak for what it strikes: a ringing clank | 1.00 s | -10.0 dB | -29.7 dB |
| `effects/clank-2.wav` | take 2 | 1.00 s | -10.0 dB | -29.2 dB |
| `effects/clank-3.wav` | take 3 | 1.00 s | -10.0 dB | -29.9 dB |
| `effects/swing.light-1.wav` | a fist or a pick through the air: a short swish | 0.12 s | -17.0 dB | -30.8 dB |
| `effects/swing.light-2.wav` | take 2 | 0.12 s | -17.0 dB | -30.9 dB |
| `effects/swing.light-3.wav` | take 3 | 0.12 s | -17.0 dB | -30.6 dB |
| `effects/swing.blade-1.wav` | a sword through the air: a longer, higher swish | 0.18 s | -13.0 dB | -27.6 dB |
| `effects/swing.blade-2.wav` | take 2 | 0.18 s | -13.0 dB | -27.0 dB |
| `effects/swing.blade-3.wav` | take 3 | 0.18 s | -13.0 dB | -27.7 dB |
| `effects/bite-1.wav` | a creature's bite: a low rush and a snap | 0.30 s | -9.0 dB | -27.5 dB |
| `effects/bite-2.wav` | take 2 | 0.30 s | -9.0 dB | -27.3 dB |
| `effects/bite-3.wav` | take 3 | 0.30 s | -9.0 dB | -28.2 dB |
| `effects/loose.bow-1.wav` | a bow loosed: a twang and a whoosh | 0.40 s | -11.0 dB | -26.2 dB |
| `effects/loose.bow-2.wav` | take 2 | 0.40 s | -11.0 dB | -26.1 dB |
| `effects/loose.bow-3.wav` | take 3 | 0.40 s | -11.0 dB | -26.0 dB |
| `effects/shot.lands-1.wav` | a shot landing on a wall: a thunk | 0.20 s | -10.0 dB | -27.8 dB |
| `effects/shot.lands-2.wav` | take 2 | 0.20 s | -10.0 dB | -27.7 dB |
| `effects/shot.lands-3.wav` | take 3 | 0.20 s | -10.0 dB | -27.5 dB |
| `effects/hurt.beast-1.wav` | a creature hurt: a thump and a falling cry of air | 0.40 s | -9.0 dB | -24.9 dB |
| `effects/hurt.beast-2.wav` | take 2 | 0.40 s | -9.0 dB | -25.2 dB |
| `effects/hurt.beast-3.wav` | take 3 | 0.40 s | -9.0 dB | -24.5 dB |
| `effects/die.beast-1.wav` | a creature dying: a heavy thump, a long falling breath, grit | 1.00 s | -8.0 dB | -23.8 dB |
| `effects/die.beast-2.wav` | take 2 | 1.00 s | -8.0 dB | -24.0 dB |
| `effects/hurt.player-1.wav` | the player hurt: a thump with a little ring | 0.30 s | -9.0 dB | -25.1 dB |
| `effects/hurt.player-2.wav` | take 2 | 0.30 s | -9.0 dB | -25.8 dB |
| `effects/hurt.player-3.wav` | take 3 | 0.30 s | -9.0 dB | -26.4 dB |
| `effects/die.player-1.wav` | the player dying: a deep thump, falling air, three falling bells | 1.80 s | -8.0 dB | -20.8 dB |

In the stretch of play the mixer's counters said: 3 voices at the most, the limiter 0.0 dB down at the most, 0 samples held at full scale, 0 orders dropped.
