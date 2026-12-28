# 0175: The silver meadow

Status: accepted (the owner, 27 December 2026: "Like where we landed for silver and lagoon"); its name, Silverlea, and how many there are, are his to say. Adds to 0070, 0072 and 0085.

## Context

The second of three things the border of Mossdeep and the Cinderways has of its own. In four rounds of mock-ups (`tools/mockups/borderland2.py`, `Silver`) the owner said: "flower in silver we can make much more suited for the area and much more interesting and enchanting looking!"; "Ashe blows up from grass - covers player hair a little! Also the tall flowers i dont really like! Those low ones are great!"

## Decision

Ash fell on moss there long ago, and grass came up through it.

- **It is a place grown in rings**, as the green meadow is, so no two are alike: silver grass, trees and bushes about it with ash on their leaves, and well in the middle one old tree that kept its fire. Whatever else is large keeps off that tree, so what one sees across the grass is the one fire.
- **Its flowers are one kind in two states**: round the tree's foot the emberheart, which has shut an ember in, and farther out, in drifts, the moonheart with a cold light in it. Both are low. Both are picked by hand and grow back, and shine wherever they are set down.
- **A step blows ash up**, in a low puff that drifts off, with a few flakes going higher, never in front of a face. Where the foot came down **the grass is green for nine seconds**, for that is what is under the ash. Whoever walks there does it: the player, a friend, a beast.
- **Ash settles on whoever walks there**: decision 0178.
- **It is open to a sky of its own**, dim and blue: the tree is the warm light and the flowers the cold ones. `Daylight.OnSilver`.
- Nearer the moss the grass is greener by itself (`TileKind.Greens`, the tile's state).
- What lives there: a fox, white rabbits, motewings. No beast comes of itself.

## Consequences

- The tree stands on three tiles and is seen from the middle one. No pick brings it down.
- The green of a trodden place, the puffs and the flakes are the client's (`Scene.Silver.cs`, `WorldRenderer.Trail.cs`), from steps that are kept for as long as something of them is seen. They are not saved.
- All of it together takes 0.04 ms a frame and makes nothing new (`BorderCostTests`).
- `/go silverlea`. On the map it has a picture of its own.
