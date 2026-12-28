# Milestone 24: lands that run together

The second step of the plan for the whole game (the owner's doc "The whole game: content plan", stage 1, step 2). What it says of it: "One world, soft borders. Every land is on one island, and lands run into each other. Nothing is cut off from the rest."; "Where two
lands meet they are strewn among each other for 20 to 60 tiles"; "Borderlands: six kinds of border have things of their own"; "Outliers: a patch of one land lies deep inside another".

Branch `m24-borders` from `m23-island` (pull request 27, open). Generation versions 220 to 239. Decision records from 0172.

## What the owner has said of it

- 26 December: "I want it substantially larger, and not as cut off biome by biome! ... more like terraria, but our top down."
- 27 December, of the first mock-ups: "Love the BASALT suggestion - that is 100% a go!"; "I like that basalt is unique. Not all new biomes/borderlands have to have a new "shape" could easily just be a texture btw. So let's not overuse this!"
- "generally play towards our tile setup - but with potential for larger structures (eg trees, sunken boats, etc.).. but not random roots etc. stretching many blocks"
- "Think what makes areas more alive is also mixing patches of tiles occasionally and only in a capacity that makes sense!"
- of the edge of a patch: "something I like with some randomness and curves but needs closer to tiles"

## Looks first

`tools/mockups/borderland.py` (basalt, chosen), `borderland2.py` (a warm lagoon and a silver meadow, sent 27 December, his to judge), `grounds.py` (earth, loam, stone, ash and rimstone drawn again, third round, his to judge). `docs/art/process.md`, "A land's own set", holds what was learnt.

## What is built

1. **Basalt**: the columns as a wall block, as ground and as stands on tiles of their own, green toward the damp and aglow low down toward the fire (the owner's yes).
2. **The border**: a belt 20 to 60 tiles broad in which rock, floor and what grows of either land lie strewn in the other, by the tile, with outliers; along stretches of it the basalt.
3. **What lives there**: beasts of both lands.
4. **The grounds**, once chosen.
5. **The lagoon and the silver meadow**, once chosen, as places on a border.
6. **Natural places less alike and less in a grid** (what was left of milestone 23).

Ten worlds painted, a walk across a border filmed in the window, tests, records, notes, a pull request.
