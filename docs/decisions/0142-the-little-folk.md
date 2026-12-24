# 0142: The little folk: how the people look, and what a small face has room for

Status: accepted; the owner has approved the figures ("This is SO FUCKING GOOD!", 24 December 2026, 14:44) and had the faces reworked the same evening. Supersedes the people of the first mock-ups.

## Context

Five styles were shown and none taken. The owner: "Arms look attached, not as a fluid smooth part of the body! ... Please try to come up with a cozy, unique style?" Then the little folk were approved. In the evening: "eyes and especially from the sides - don't work for all characters ... We need same type for all!!", "some try to show color - white, black, color. This doesn't seem to work!", of two beards "think 3D!", and last: "the ones that work the best have beards - think the reason is that for some of the others we try TOO MUCH with also eyebrows, mouths, etc. despite not having space. Let's focus more on eg. Shading and look rather than forcing a mouth etc.!"

## Decision

**Sculpted, not drawn side by side.** Everybody is a sculpture of rounds that flow into each other (`tools/mockups/sculpt.py`, `little_folk.py`), looked at from the game's angle and cut to pixels in few tones. So any side, any pose and any size is the same person, and an arm grows out of a shoulder. `export_folk.py` writes the pictures (`FolkDrawings.g.cs`): four sides, thirty things to do, and six pictures of what is only theirs.

**One eye for everybody**: a column one pixel wide, a white pixel and two dark ones under it. Only the wizard's third pixel has a colour. From the front two eyes stand five columns apart; from a side three, or four where a beard or hair lies behind the far one. Where they are is set by eye for each person and side (`eyes(fit=…)`).

**A face is one stencil** (`One.draw`): it is laid out once, as they stand still, and moves in whole pixels to where the eyes are. So no eye ever comes nearer the other while they walk or talk.

**No mouth, no brows, no freckles** on so small a face. A mouth opens only while somebody speaks or laughs, and never off the face. Glasses are worn in the portraits alone.

**A face is painted** (`One._painted`): one middle tone; the light the sculpture has as one calm patch, without crumbs; the shade of hair or hat, darkest where it touches as long as there is room above the eyes; chin and far edge a tone darker; a touch of light for a nose; a soft blush. The bearded men keep the sculpture's own shading (`painted=0`), which the owner liked as it was. What lies right under a chin is never in its own deepest shade, or it is read as a mouth.

**A beard turns with the head**: from a side its far half goes round the jaw and its point goes where he looks.

**Hands hide a face.** What is painted on a face is not painted on a hand or a mug before it.

**Portraits** (`little_faces.py`, `export_faces.py`) are the same sculptures, larger, with everything a small face has no room for.

## Consequences

`FigureTests` and `TavernFolkTests` hold the size, the tones and that nobody has an outline. A change to one person redraws that person only (`export_folk.py` keeps what is unchanged); a change to how all are looked at redraws everybody, some twenty minutes on two cores.
