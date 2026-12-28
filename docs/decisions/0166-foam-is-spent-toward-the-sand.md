# 0166: The foam of a wave is spent toward the sand

Status: accepted (the owner's asking); its numbers are his to judge from the clip. Date: 27 December 2026. Amends 0162 (an open sea's surf) and 0130 (the hidden beach's).

## Context

The owner, of the island's beach in the game (27 December 2026): "This is all amazing! Main consideration related to beaches is to make the shallow (white foamy) waves fade more toward the edge of the water! Right now they continue up until the very edge which looks a bit odd! Otherwise perfect!"

What he saw: a line of foam stood tallest and whitest over its last thirty pixels and ran on, solid white, until it met the edge; and the front of the wave on the sand was a white line one to three pixels broad all along, with a dark line before it: an outline.

## Decision

- **A line of foam falls in as it nears the shore** (`SeaLook.Dies`: whole at 60 pixels from it, nothing nearer than 5). Its crest thins, breaks up and goes from white to pale; the lace behind it spreads as the crest falls, lasts longer than the crest, thins, and is gone before the sand. Its ends taper too.
- **The wave runs on from there.** A line takes a little longer on its way (it is gone just as the wave begins to run up the land), so that the one goes over into the other.
- **On the sand the foam is faint at the front** and thickest some ten pixels behind it, opens as it goes, and is spent by the top. The front itself is a broken thread, bright only as it sets out. The dark line before it is gone.
- **Wet sand is lighter toward its top**, in two steps, so that no hard line runs along the beach where it dries.
- The hidden beach's surf does the same (`OpenWater.Surf.cs`), so that every beach is of one kind.

All of it is still by the clock and the place alone.

## Consequences

- Where the sea meets rock nothing is changed: it breaks white there.
- `CoastShotsTests` saves a wave in eight frames; a before and after was made for the owner from the same seven seconds of the same shore.
