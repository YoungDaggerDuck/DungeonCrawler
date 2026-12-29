# 0195: The explorer a little slimmer and smaller

Status: accepted (29 December 2026; of three sizes shown beside the old one the owner took the second: "Go with the second smallest character design"). Amends 0144.

## Context

The owner, 28 December 2026: "The character honestly feels a little large, but I love the style!" and "I suggest we manage those, then redo character a tad slimmer and smaller."

## Decision

The same sculpture, built otherwise: how they are built is seven numbers at the head of `tools/mockups/explorer.py` (`BUILD`: how large, how large the head to that, how broad, how deep and how thick the limbs are, how high the hands hang, how high the goggles sit), and everything else is told of the size they were first sculpted at. From 22 by 31 pixels standing to **17 by 28**: a tile broad, and a head shorter than a wall is high. Nothing is drawn again, so whatever they wear follows; every one of the 169 outfits was looked at.

A torch is held close to the body: the hand before the shoulder, the flame beside the head.

## Consequences

- `FigureArt.FrameWidth`, `FrameHeight` and `Shadow` follow, and the art lab's rule on how large a figure is.
- What one strikes, where one fits and how far one reaches are the body's, and as they were.
- The people of the tavern are as they were.
