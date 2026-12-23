# 0133: A low plant keeps to its tile

Status: accepted. Date: 23 December 2026. Amends 0132: the shapes and the sizes; its greens and its shade stay, its rim is gone.

## Context

The owner, of the plants of 0132: "I like it a lot! Maybe generally a tad too wide/overlap blocks next to them etc.? I want you to carefully review specifically core keeper style and foliage and take inspiration heavily!"

They were 30 to 44 pixels across, on tiles of 16. The pictures the owner gave were measured at their own pixels (`docs/art/view.md`, "What grows low"): there no low plant is wider than its tile, and what is large is tall.

## Decision

All eight kinds are drawn again, in seven rounds (`tools/mockups/greenery.py`):

- **What stands of a plant is a tile wide**, its rim included; the tips of its leaves may pass the edge by two pixels a side. Only its shade may go further.
- **Tall grass is a dark bundle of stalks, half a tile across, that opens**: a blade hooks over at each side at half its height, more above, and the tips part at the top, brightest of all.
- **A fern's side fronds arch and their leaflets hang**; one frond stands, with leaflets to both sides.
- **A bush is a ball of small whole leaves**, light on top and a step of shade round each, never a dark line (the owner, 15:22: "a little less internal contrast"), laid as a sunflower's seeds are so that they never fall into rows.
- **A low clump** is a few thick leaves every way out of one foot, with air between their tips.

The plants, their shapes and their colours are ours; only the proportions were learnt.

## The edge

First each had a dark rim, as in 0132. The owner asked to see them "without harsh outlines? Closer to e.g., our flowers", and chose that (16:12: "version 2 is much better!"): **a plant's edge is a step deeper than the leaf it goes round, never one dark tone** (`Plant.selfcoloured`). With no edge at all a fern is lost in the grass. `PLANT_EDGE=rim` draws the old one.

## Consequences

`MeadowArtTests.ALowPlantKeepsToItsOwnTile` holds the width. What grows where is unchanged, so worlds are too.
