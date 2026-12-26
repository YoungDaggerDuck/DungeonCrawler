# 0126: The keepers' house

Status: accepted. Date: 23 December 2026.

## Context

The ruin the owner kept from the mock-ups: "Should give better items - maybe a spell each. The compass shouldn't just point to the world. ... Should give something nice."

## Decision

- A stamp in three maps, as the temple is (`KeepersPlan`, written by `tools/mockups/export_house.py`; decision 0120): a hall with a stone flower nine tiles across in its floor, and three rooms, one in the mossdeep and one in the cinderways of every world.
- **Each room is woken by hand**, and wakes its own petals. *The garden*: a mirror is turned, five presses, and flowers grow where the daylight passes. *The sun*: a lid is struck off a grate and the sand runs out for 6.5 s. *The court*: a stone is struck from a sluice, the water sinks for 4 s, and stones lead to a chest on an island.
- With all three awake and somebody in the hall, the flower opens and gives the Bloom wand (decision 0124), once.
- The state of a room is its tiles; what is under way (sand running, water sinking, the flower opening) is `HouseState`, saved (`keepers` in `world.json`) and hashed (`Sim/Keepers`).
- What is worked by hand answers a new press whatever is held (`Player.Use`), as a workbench does.
- Its floor is old paving under a roof, not the temple's slabs, which are open to the sky; its channels are kinds of their own for the same reason. A channel, a mural and the petals take the colour of their room (`TempleView`).

## Consequences

Letters of a structure's own legend may not be fixed ones (decision 0052): the small pot is `a` here. The place is felt from what only it has (decision 0073), within the same reach as every other.
