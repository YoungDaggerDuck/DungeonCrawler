# 0281: The far lands move: wind in the snow, caps that answer, ice like our own, penguins that slip

- **Status:** accepted; which of the three things the caps do stay is the owner's to judge (film 366)
- **Date:** 2 January 2027
- **Adds to:** 0192, 0271 and 0274

## Context

The owner, 1 January 2027: "Ice on lakes can look a little more like our game! Otherwise really nice! Have a rare mechanic where penguins can slip and fall (cute) [...] Lastly, mushroom cave and snow place look a bit like walking on a picture - shrooms arent impacted by wind and snowy trees dont seem to be
either? Suggest some ideas for solving this please! I suggest snowy is just wind! Mushroom tbd".

Most of why it was so turned out to be a mistake. Falling snow, footprints, spores and sparks had all been made, and were left out as "off the screen" wherever they were more than a window away from the corner of the world: `Scene.OffScreen` measured from the corner of the tavern or the grove, and everywhere else that
corner is (0, 0). On the small stage they were drawn on, near the corner, all of it was seen.

## Decision

- **What is off the screen is asked in the world's own pixels** (`OffScreen`); a place that counts from its own corner asks `PlaceOffScreen`. `FarFromHomeTests` and `FarLivesTests` look far from home.
- **Whitefell has wind**: its trees and grasses go twice as far in it, gusts carry loose snow over the ground in thin streaks (`Scene.SnowWind.cs`) and shake snow off the trees they pass; flakes are driven by the same gusts (`Breeze.Gust`), and over snow each has a shade, since white on white is not seen.
- **The Underglow has no wind**: what grows there sways slowly and both ways, as if it stood in deep water (`Breeze.Deep`), a cap as one on a stalk that bends. And **it answers**: a step sends a ring of light out through the threads in the earth, a cap that is brushed nods, shines up, lets go a few spores and has a note
  of its own, one of five that go together (`Scene.Answers.cs`, `TempleView.Answer`, `Playing.CapNotes`).
- **Ice is the owner's choice of eight** (6 and 8 of picture 362): dark blue or a lighter one, a lake at a time, calm, with spots of snow on it, what stands at it seen in it, and no cracks (`PlainLook.Far.cs`, `PlainLook.IceAt`).
- **Penguins go their own ways** and stay about each other (`CreatureKind.Flocks`; no row any more: "remove the penguin line! I just meant randomly when walking"). Over ice they walk; once in some 90 seconds of that the feet of one go from under it (`Slips`, `States/Slip.cs`): it slides on its back, turning, sits there
  a moment, gets up and looks round; the others stop and look. It is saved and hashed (`Mob.Slipping`). One that flees lies down and slides.
- **The house of snow** has a way in of its own blocks, seen from above: the snow goes in through the door, as light as outside where the sun reaches and bluer farther in, and a fire flickers where it ends (`whitefell.igloo`; "seems like an image plastered on? I want it to actual show the snow below").

## Consequences

- None of what moves decides anything or is kept, but for a penguin that lies there.
- A view that takes rings of light from the scene draws the threads and caps once more where one passes: some 200 small quads beside the player at the most, and nothing anywhere else.
- A new thing that is small, soft and many is looked at far from home before it is done.
