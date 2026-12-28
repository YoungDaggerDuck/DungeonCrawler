# 0177: The explorer in nine layers

Status: accepted (the owner's asking, 27 December 2026). Amends 0144; how anything looks is unchanged.

## Context

The owner: "because there is a world where we add minor character customization, many more armor sets, etc. to not have a gazillion combinations of the character with mix and match of equipment and customization, maybe we already now implement the 'paper doll' or whatever it is called approach to have e.g. hair/hat layer, head layer, body layer, cape/armor layer, leggings, boots, you know? I don't want to change the look of ANYTHING or any animation by implementing this! Just want it to be scalable but look as it does now!"

The explorer was laid together from four parts: legs, body, head, and what hangs over the back. A hat with its hair was one part, and so were a coat and what is round its neck; the body was there twice, with a cloak over it and without. Ten hats and ten ways of wearing one's hair would have been a hundred heads.

## Decision

**Nine layers** (`FigureLayer`): feet, legs; body, neck, pack; face, hair, hat; cloak. Each is a picture of its own in everything there is of it, from four sides, in every pose. What there is to wear adds up and never multiplies.

- **No list says what lies over what.** Each pixel is told with how near us it lies, and of two in one place the nearer is seen: so an arm swings before the coat and a braid falls behind a shoulder, whatever is worn.
- **A hat says what it does to the hair** (`explorer.py`, `UNDER`): free, round (nothing over the brow), pressed flat, or only a fringe that shows. It also says how low the face sits. So a new hat needs no hair of its own, and a new way to wear one's hair no hats.
- **Skin, hair and eyes are colours and nothing else**: rows of tones (`FigureLook.Skin`, `HairColour`, `Eyes`). A new one is a row.
- **What was sculpted in as one looks as it was sculpted, to the pixel.** Where two layers of such an outfit touch, the light of the one fell on the other; a small *touch* puts those pixels right (`SETS`). For anything else worn together, what lies behind a nearer layer right beside it is a tone darker, as it already was between two parts.
- **A picture is laid together when it is first wanted**, and kept for the last six outfits (`Wardrobe`). So it takes no more room for there being more to wear.

**Something new to wear is** a shape in `tools/mockups/explorer.py`, its name in that script's `LAYERS`, a run of `export_figure.py` (eleven seconds, and some minutes the first time a shape is seen), and a line in `Art/FigureWears.cs`, which names its pieces. An item no line names is not seen. A name nobody wrote out stops the game as it starts, with a sentence.

## Consequences

- `FigureLayersTests` holds every one of the 169 outfits there were, from all sides and in every pose, to the pixels they had (`tests/Golden/figures.txt`), and that no new mix has a hole.
- Boots and capes have layers of their own, but no slot of their own in the bag: whether they get one is the owner's to say.
- A screen where one makes one's explorer can be made whenever the owner wants it: skins, hair colours and eyes are there already.
