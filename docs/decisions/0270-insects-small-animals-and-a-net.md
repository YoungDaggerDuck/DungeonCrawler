# 0270: Insects, small animals, a net, and Linnea who counts them

- **Status:** accepted
- **Date:** 1 January 2027
- **Adds to:** 0062 (the spawn director), 0074 (critters and their purse), 0083 (shy critters), 0141 (the people of the tavern), 0155 (the map and its book), 0244 (strokes worked out), 0254 (a place is worth coming back to)
- **Amends:** 0074 (a motewing and a butterfly can be struck), 0083 (the butterfly is an insect now, with a picture and a habit of its own)

## Context

The owner, 31 December 2026: "And after creatures insects and critters! Can be killed or caught with net", from a biologist at the tavern; of the sheet of them, that evening: "Love almost all critters and Linnea"; and before that: "Remove glass terrarium from tavern but keep in game! Remove scarab." So: small life in every land, that is there for its own sake; a way to have some of it; and somebody who is glad of each.

## Decision

**Who they are.** Thirty-three new kinds (`Content/Creatures.Small.cs`), and seven that there were (the sun butterfly, the motewing, the lamp snail, the four gem beetles). A coat to a land: butterflies blue, rose, of the moon and of ash; a dragonfly to each water. Each has one habit, and the habit is how one gets at it:

| Who | What it does |
| --- | --- |
| butterflies, ladybirds | from flower to flower by way of everywhere; they sit, and are up when one walks at them |
| lamp moths | to any light they can see. Set down a torch and wait |
| grasshopper, cave cricket | leap when one is near, and must get their breath back; the cricket is quiet when one comes |
| hedgehog, scorpling, hermit crabs | a ball, a lifted sting, a shut door: they stay where they are |
| roller, mouse | off at once, one of them as a marble |
| dragonflies | hang still over the water, and are then elsewhere |
| ducks | a row behind their mother; all come to whoever holds something to eat |
| fireflies, emberflies, glowworms, moon butterflies | give light; fireflies blink in a wave that goes through all of them |

A mouse lives where a chest stands: see one, and something is near. An emberfly struck sets fire to where it was. One in a hundred and sixty is golden, for five kinds.

**They have a round and a purse of their own** (`Sim/Spawning.Small.cs`): between two beats of the director's, at most twenty-six in the world, so that a dozen fireflies never keep a fox away, nor a goblin. A few tries of each round are aimed at one line of a place that is near, on that line's own ground, since a pool is small beside the meadow it lies in. What lives over water is felt from the bank. They keep the two minutes of calm.

**A net is a sword that hurts nobody** (`BlowKind.Nets`): the stroke of decision 0244 in a wide slow arc, hitting each as it gets to them. Whoever is small (`Nets.Holds`) is in the bag. Any other stroke of the player is the end of one, and no blade stops at it. In the bag each is a thing of its own: used, it is let go.

**Linnea** counts insects at the tavern every afternoon and evening. She sells the net, glass and the first dome, and has **a book of forty pages**: whatever is new she draws, pays for, and gives back, with a line about it. At six, fourteen, twenty-four and all thirty-five pages that are not golden she gives something of her own: two domes, her net of silk (longer, and quicker), a looking glass (small animals let one come nearer), and the pin off her hat (golden ones come three times as often). The book the player carries has a page for it too, once one was caught: a shape for each that was not, and where to look.

**Glass.** Melted from sandstone at a furnace. A dome is set down at home and whoever is put in it lives there, doing in small what it does outside; three fireflies in a jar are a lamp. None stands in the tavern: the owner's word.

## Consequences

- What one catches is for the book, for a shelf, or to sell; nothing in the game needs it. Bait for fishing is drawn up and waits for the owner's yes.
- A ladybird carried makes rare things a little less rare; it is asked where the hare's foot is asked (decision 0269).
- `Nets` is saved and hashed: what was caught, how often, and what Linnea has drawn. Where small wings are going is their `Root`, how long they sit their `Rest`, both saved with them.
- Not in the game yet: the penguin, the frosthorn, the cap snail, the spore mite and the grave beetle, who wait for their lands.
- The pictures: `tools/mockups/foes/critters.py`, `netthings.py` (`export_nets.py`), `swordart/hand.py`; Linnea in `little_folk.py`. Tests: `NetTests`; the film `NetFilmTests` (scenes 58 to 66).
