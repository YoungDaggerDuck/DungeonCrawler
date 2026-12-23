# m20-wonders: progress

The lead's log. Branch `m20-wonders`, from `m19-temple`. Generation's versions from 140 to 159 are its own.

## Now

Drawn and filmed for the owner to judge (23 December); **nothing of it is in the game yet**. They pick and steer; then the ruins are built first, with working chests and the torn map.

The owner's words: "Continue with ruins and then take your time working out natural wonders, enchanting, glowing and magical places for the player to find around the world! Some with chests, some with mini bosses,
and some just look magical! ... Really use your art skills too! And game physics, light, etc!" They sent a picture of another game's side chambers with it: only how such a place is built was learnt from (a chamber
with one theme, a decorated back wall, a floor picture under what matters), and nothing of how it looks. It is not in the repository.
While it was being drawn: "Started out amazing, art slowly becoming worse! ... Review fire and shrooms biomes a lot!": both were thrown away and drawn again (`docs/art/view.md`, last section).

## The places (`docs/shots/m20/places.png`; films by `python3 -I tools/mockups/<file>.py out film`)

| Place | File | What it is | What it gives |
| --- | --- | --- | --- |
| The keepers' house (ruin) | `keepers.py`, `murals.py` | A hall with a map of stars and a needle in its floor, three rooms with a sign, a mural and a colour each: garden, sun, water. A torch, a light and a pick wake them; light runs in the floor; the needle turns to the nearest temple | a chest with the torn map |
| The Starwell | `wonder_starwell.py` | Shallow black water full of stars; every step rings (a real wave); to whoever stands still something comes, made of stars | only to look at |
| The Singing Geode | `wonder_geode.py`, `crystals.py` | A ray goes from crystal to crystal; one faces the wall and has to be struck to turn it | a chest in the egg |
| The Moonlit Grove | `wonder_grove.py` | A glade with a night of its own; a pale stag wakes each tree it passes | only to look at; the stag shows the way to another wonder |
| Old Glowback's hollow | `wonder_hollow.py`, `caps.py` | A small hill that is a very old mossback: it is dazed by running into the giant caps, and low caps throw you over its ring | mini boss; the chest on its back |
| The Ember Garden | `wonder_ember.py` | A lake of fire with the keepers' slabs, which sink under whoever stands on them; flowers of ember open to whoever comes near | a chest |

`wonderkit.py` is the stage they stand on (lights that walls stop, bloom, shafts, films), `stage_maps.py` writes their caves, `StageShots` has the game paint them. A cave's stage says `under j` at its end: what its
floor lies on.

## Not decided

Which of them, how often each stands and where, what each chest holds, whether the needle points to the nearest temple or to one not yet found.
