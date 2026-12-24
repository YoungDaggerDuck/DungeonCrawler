# 0136: What is worn, drawn again

Status: accepted for the pictures; what is worn on the figure waits for the owner's word. Date: 23 December 2026. Amends 0115 (what is worn: its pictures) and 0120 (the crown's).

## Context

For the Blushgrove a set of armour was drawn (`tools/mockups/gear.py`: a straw hat with a blossom, a robe, sandals). The owner saw it beside the armour the game has: "New armor way better than old! Fix old in a better style like the new one!"

The old pieces were each one colour in three flat tones, with nothing on them to look at. Decision 0115 asked for few tones in large clusters, after the owner's word on noise; that stays. What was missing is what the new ones have.

## Decision

What is worn is drawn so, all of it:

- **Three materials to a piece**, each in clean tones with its light on the upper left: moss, leather and fleece; straw, ribbon and blossom.
- **One thing on it to look at**: a sprout on the hood, a glowing mushroom cut into the charm, a blossom on the hat.
- **A shape one knows at a glance**, seen from the front and a little above, with an inside where there is one: into the hood, into the ring of the crown.

The moss hood, tunic and leggings, the pebble charm and the glowcap crown are drawn again so (`look_items.py`, from `WORN` on) and are in the game's inventory. The crown was drawn in C# by hand; it is exported with the others now.

**On the figure** each piece has a picture of its own for the front, the side and the back (`gear.py`): a head, a body with its arms, legs. Each keeps colours of its own, so any piece goes with any other. The game does not show them yet.

A sprout of two leaves alike read as a frog's eyes on the hood; one leaf large and one small does not.

## Consequences

`ItemArt.Temple.cs` holds the altar mask alone. Items, what they do and saved worlds are as they were. To put worn things on the figure, `FigureArt` would take its head, body, arms and legs from what is worn, for the walk and for blows alike.
