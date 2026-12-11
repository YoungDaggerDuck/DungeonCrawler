# 0035: Skills that level up by use

- **Status:** accepted; the skills and their numbers are the owner's to change
- **Date:** 2026-12-11
- **Amended:** 2026-12-11, after the interface's second review; listed under Amendments, and the line in
  Decision is as amended.

## Context

The owner wrote: "And a click to swap between this [the gear] and "skills" as one could potentially level
up." The model's players get better at what they do by doing it.

## Decision

- **Four skills** (`Content/Skills.cs`, `Content/Skill.cs`), each learnt by doing it, and each level past the
  first giving a little more, all by feel:

  | skill | experience | a level gives |
  |---|---|---|
  | Digging | 1 for each strike that hurts or breaks a tile | strikes take 4% more from a tile |
  | Melee | 2 for each creature a blow lands on | blows harm 3% more |
  | Ranged | 2 for each creature a shot lands on | shots harm 3% more |
  | Walking | 1 for each tile walked | walking is 1% faster |

- **Levels from experience**: from level L to L + 1 takes 10 × L, so level 2 at 10, 3 at 30, 5 at 100,
  10 at 450; the most is 20. A level is worked out from the experience (`Skills.LevelOf`), so only the
  experience is kept: the simulation's (`Player.Train`, `Player.ExperienceIn`, `Player.Times`), saved with a
  default (none) and hashed, with how far the player has walked towards the next tile's experience.
- **A level gained is told** as a note (`NoteKind.LevelUp`: "Digging is now level 2."), once, at the level
  reached however much came at once, and shown among the heads-up display's notes in a golden tone of its own.
- A strike too weak for a tile teaches nothing; whether it is too weak is by the harm alone, not the skill.
- **The skills page** is the other side of the page above the inventory (decision 0034): a tab, or either
  shoulder of the gamepad, swaps it. Each skill shows its level and how far it is to the next.
- Crafting adds a skill of its own in milestone 10.

## Consequences

- `SkillTests` checks the table, each way of learning, what a level gives, the note and the save.
- The numbers are a first guess; the owner may want them faster or slower, or more skills.
- The skills page does not yet say what a level gives in words; `Skills.All` holds the words for it.

## Amendments (2026-12-11)

- **The level shown** (second review, finding 2): the note of a level gained was raised but never shown, as
  the notes column took only what was taken up, no room and a tile too hard. It is shown, in gold
  (`InterfaceTests.ALevelGainedIsShownAmongTheNotes`).
