# 0246 A blade hits each as it gets there

Status: accepted
Date: 2026-12-30
Changes 0244 (when a stroke is felt).

## Context

A sword's stroke was worked out (0244), but all of it was felt at once, in the tick in which it landed: whoever stood where the blade had long been and whoever stood where it had yet to come were hurt together. That was offered to the
owner as one of three ways: as it is; the blade a thing of its own that is moved by forces and strikes what it touches; or a middle way, in which the stroke stays worked out and each is hit as the blade gets to them. He chose
the middle way, on 30 December: "Yes please update to that middle way so things are hit as they are actually strikes somewhat."

## Decision

- **How a blade goes is one thing, said once** (`Content/BladeWay.cs`): when it sets off, for how many ticks it is on its way, from where to where, and how quick it is at first. `Blows.Swords.cs` gives each stroke its own; the picture (`Scene.Swings.Kinds.cs`) and the
  rules (`Sim/Fighting.Blades.cs`) both ask it, so that neither is ahead of the other. How heavy a sword is (`BlowKind.Heft`) went from its looks to its rows for the same reason.
- **Each is hit in the tick in which the blade is at their near edge**, once in a stroke. How far it reaches and who is out of its way is what it was. Whoever is on top of the player is hit as it sets off. A stroke all the way round goes from one to the next; a step in
  hits the nearest first; one that comes down on the ground is felt all at once, as it lands.
- **As it meets the first of them it stands still**, for two ticks and up to three more if it is heavy, and all the rest comes that much later. That was in the picture alone before; now it is in the rules too (`BlowKind.Now`), or the others would be hurt before the blade is there.
- **It takes five ticks to come round, and up to two more if it is heavy**, where it took three and up to one more: in three nobody would have seen one after the other. The arc is the one the owner likes; it only opens a little slower. A stroke takes as long as before in all.
- What a sword does beside comes when it did, but for the whale's call and the honey's sting, which wait until the blade has gone all its way: the call would drive off those it has not yet come to.
- A stroke cut short by the next hits all it had still to come to at once. One that is saved on its way goes on: whom it has hit and where it stood still are saved and hashed (`Swing`).

## Consequences

- `BladeTests` holds the order, that nobody is hit twice, the standing still, and a stroke saved half way.
- The third way, a blade moved by forces, was not taken: it would feel different with every number that is changed, swing through walls or be stopped by them, and cost more for each enemy near. Nothing here is in its way if it is wanted for one weapon.
- The other weapons (hammers, axes, daggers, spears, the pan) land all at once as before: they strike one place, not a sweep.
