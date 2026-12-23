# m20-wonders: progress

The lead's log. Branch `m20-wonders`, from `m19-temple`. Generation's versions from 140 to 159 are its own.

## Now

Second round, drawn and filmed for the owner to judge (23 December); **nothing of it is in the game yet**. They chose the ruin, the Starwell and the geode: "before going in game, improve art even more for those,
make super nice and unique mechanics! Suggest interesting and something amazing and pretty you want to explore". All three were made again, and the Painted Cave is the suggestion. On their word: the ruin is built
first, with working chests and the torn map, then the Starwell and the geode.

The owner's words: "Continue with ruins and then take your time working out natural wonders, enchanting, glowing and magical places for the player to find around the world! Some with chests, some with mini bosses,
and some just look magical! ... Really use your art skills too! And game physics, light, etc!" They sent a picture of another game's side chambers with it: only how such a place is built was learnt from (a chamber
with one theme, a decorated back wall, a floor picture under what matters), and nothing of how it looks. It is not in the repository.
While it was being drawn: "Started out amazing, art slowly becoming worse! ... Review fire and shrooms biomes a lot!": both were thrown away and drawn again (`docs/art/view.md`, last section).

## The places

Pictures: `docs/shots/m20/second-round.png` (the four of this round), `places.png` (all of the first round). Films: `python3 -I tools/mockups/<file>.py out film`.

| Place | File | What it is, and what is done there | What it gives |
| --- | --- | --- | --- |
| **The keepers' house** (ruin) | `keepers.py`, `murals.py` | A hall whose floor is a map of stars, each a real place. Three rooms wake it: turn a mirror and flowers grow where the daylight passes; strike a lid and the sand runs out; open a sluice and the water sinks. Then step on a star: the needle turns to it | the way to any place on the map; a chest with the torn map |
| **The Starwell** | `wonder_starwell.py` | Shallow water full of stars, with a real wave from every step. Stand still and a whale of stars wakes; she follows ripples. Led over the five stars that sleep on the bottom, she has her calf again, and the two leap over whoever led her | a star that stays by them: a light that never goes out |
| **The Singing Geode** | `wonder_geode.py`, `crystals.py` | Daylight on a dusty crystal; struck, it splits into red, green and blue. Three great crystals turn when struck. Rays are traced: walls, crystals and whoever stands there stop them, colours that cross add up. All three in the egg's windows are white, and it opens | a lantern of any colour |
| **The Painted Cave** (new) | `wonder_painted.py` | Paintings on bare rock that move only in torchlight, and only where there is paint. Feet wet with ochre leave a line, and the herd follows it over the bare rock to its water hole; the painted sun is lit | a painted bird that lives in one's light |
| The Moonlit Grove | `wonder_grove.py` | A glade with a night of its own; a pale stag wakes each tree it passes | only to look at; the stag shows the way to another wonder |
| Old Glowback's hollow | `wonder_hollow.py`, `caps.py` | A small hill that is a very old mossback: it is dazed by running into the giant caps, and low caps throw you over its ring | mini boss; the chest on its back |
| The Ember Garden | `wonder_ember.py` | A lake of fire with the keepers' slabs, which sink under whoever stands on them; flowers of ember open to whoever comes near | a chest |

Two more ideas, in words only: **the Weather Cellar**, a hall with one small cloud that drifts from fire to cold water to frost, and is steam, rain, lightning, snow and a rainbow by turns, herded with a fan;
**the Fallen Star**, a stone from the sky whose pull lifts pebbles, bends arrows round it and lets one leap slowly.

`wonderkit.py` is the stage they stand on (lights that walls stop, bloom, shafts, films), `stage_maps.py` writes their caves, `StageShots` has the game paint them. A cave's stage says `under j` at its end: what its
floor lies on.

## Not decided

How often each stands and where, what each chest holds; whether the map of stars shows only what has been found or everything; what the four gifts (star, lantern, bird, map) do in numbers.
