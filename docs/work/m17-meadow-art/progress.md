# m17-meadow-art: progress

The builder's log (`docs/work/process.md`). The plan is `plan.md`, with its review folded in; the points for review
are after steps 3, 6, 12 and 15, and the end.

## Now

Step 2: grass.

## Done

- **Step 0.** This log begun. The base, `m16-natural-places` at 182e0b2 with the brief and the plan (39ff6c7), is
  green: 610 tests, generation version 63.

- **Step 1.** The owner's pictures in the lab (decision 0077). `references/owner/` 26 and 27, 48 parts cut (masks
  drawn for the three broad trees; three grass boxes moved off flowers, a bush and water; a `foot` mark for each
  thing), `Subject.Against`, `Matches.cs`, the group `owner`, `owner.png` and `meadow.png`, `parts/cut.json` in place
  of a Python check in the tests. Grass and the leaf tree shown only in `terrain`. Round 8 pinned: owner 0.65, the
  "before". Tests added: `EveryOwnerPartHasOursBesideIt`, `NoMatchAgainstAStudyReference`,
  `TheMatchesSeeWhatTheyAreMeantToSee`; the SHA test holds 27 pictures and the cut record. 613 tests.
  - Not as the plan wrote it: the study's parts and `NoMatchAgainstAStudyReference` were for step 13; the test is in
    now, since the lab's refusal is. The study's parts still come at step 13. `owner-edge-*` are of the kind
    `owner-edge` until step 13 makes them `edge`.

## Next

Steps 1 to 18 of the plan, in order.

## Figures written down

Measured from the pictures before anything was painted (`plan.md` §7.5, round 8), for the tests of the light (step 13):

| Picture | Part | Lit ground: 10th centile | 90th centile | 90th over 10th |
| --- | --- | --- | --- | --- |
| A (`meadow-overall.png`) | its middle screen, [300, 320, 960, 540] | 66 | 135 | 2.04 |
| A | its middle, wide, [380, 380, 640, 400] | 70 | 133 | 1.91 |
| B (`meadow-colour.png`) | its screen, [240, 8, 960, 540] (27 % of it dark) | 57 | 142 | 2.50 |
| The study | its lit ground, [330, 175, 150, 100] | 54 | 123 | 2.29 |

Brightness is 0.299 R + 0.587 G + 0.114 B of 255, at one art pixel to a pixel; "lit" is 38 and over, the lab's bound
for near black.

## Open questions for the lead

None yet.
