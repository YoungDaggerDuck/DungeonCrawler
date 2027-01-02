# 0244 Strokes are worked out, in rows, whichever way one aims

- Status: accepted (the owner, 30 December 2026: "For swing go with arc. Some swords can have that three hit combo! ... we are too limited by sword art, making the animation of hitting not as natural with hand and sword placement for example! Free yourself more from this!"; of the film: "very fucking good animations!"; of the swords in the hand: "This is fucking great!")
- Date: 30 December 2026
- Amends: 0113 and 0116 (a tool turned round the hand in sixteen ways) and 0196, for swords alone; a pick keeps its stroke (0193, 0201), bows and wands theirs

## Context

A sword's picture turned in sixteen steps about the hand looked stiff, struck in four directions, and had to be small. He asked for five ways to swing to choose from, and took the arc.

## Decision

- **Strokes come in a row** (`Content/Blows.Swords.cs`): from the right, then from the left; seven of those there is only one of have a third that is their own: right round, a step in and one straight line, or over the head and down. Left off for a moment, or with another in the hand, one begins again. What a sword does beside its strokes comes with the last of the row.
- **A stroke is seen, not turned** (`Rendering/Scene.Swings*.cs`, `Art/SwingPainter*.cs`): the sword is seen drawn back and at rest, in the fist; between the two there is only its arc, painted afresh for the angle and the moment in the colours of what the sword is of. It is felt just where the arc is seen. A stroke stands still for a moment as it meets somebody.
- **Whichever way one aims**, not four or eight: the explorer has poses for sixteen ways an arm can point, and the arc any angle.
- **A sword for the hand is a relief** (`tools/mockups/swordart/hand.py`, `Art/SwordRelief.cs`): what it is of and which way it faces, place by place, so that the light finds it as it finds the explorer whichever way it points. No rim. Its picture in the bag is another, for eighteen pixels.
- **Two of them live**: the fire sword burns upward like a torch, and waves roll along the wave sword and break at its point, while they are held.
- **Nothing of a stroke is seen in rock**, and none hits through it.

## Consequences

- A new sword: a relief in `hand.py`, a line of its look in `SwingLook`, its row in `Blows.Swords.cs`. `SwingTests`, `SwordRowTests` and `SwingCostTests` hold the rest (a frame makes nothing new once each picture was made).
- All within the arc and in front are hit at once, at the moment it lands. A blade that hits each as it passes (its line swept along the arc) has been suggested to the owner and is not built.
