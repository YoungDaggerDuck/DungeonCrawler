# 0032: How the interface looks

- **Status:** proposed: the owner's to judge
- **Date:** 2026-12-11
- **Amended:** 2026-12-11, after the owner's asking and the interface's reviews; listed under Amendments, and the lines in Decision are as amended.

## Context

How the game looks is the owner's. The references that show an interface (01, 08, 20, 22 and 23) give its
proportions: ten slots of 20 by 20 art pixels, 2 apart, along the foot of the screen; a health bar at the top
left; small labels ringed dark. The rest of the screen is left to the dark. Their colours, frames and words are
theirs, and nothing is copied (CLAUDE.md).

## Decision

Our own design, in the shared ramps, made in the art lab's interface group (round A in `docs/art/log.md`):

- **Slots are wells**, sunk into the screen: dark inside (Ink), their top and left rim in shade, their bottom and
  right rim catching the light from the upper left. The slot held has a pale rim all round; the one under the
  pointer is lighter inside. The proportions are the references': a slot every 22 pixels, as the lab measures.
- **Panels** are indigo, nearly opaque, their rim lit along the top and left; **buttons** are raised the same way.
- **Labels** are pale letters ringed in Ink a pixel wide: the one dark outline in the game, and only round
  letters (guide §9). Replies of the console are a cooler pale, warnings copper.
- **The gamepad's focus** is four warm corners just outside a slot: the world's target mark in a warm tone.
- **The pointer** is a pale arrow, its lower right edge a step darker.
- **The interface holds none of the black and the gloom** that are only for what is not seen. Its one dark is
  Ink, the ring of its labels and the inside of its wells.
- **Hearts and droplets** (decision 0033): hearts in the flame ramp, droplets in the cloth ramp, both empty in
  stone; part full, a heart is cut from the right, a droplet fills from the bottom.
- **The page above the inventory** (decisions 0034, 0035): two tabs, Gear and Skills, raised like buttons, the
  one shown lit; gear slots are wells with a faint shape of what they take; a skill is its name, its level, and
  a thin bar of how far to the next.

## Consequences

- The art lab holds the interface to three rules, measured on what is drawn: a label written over a lit floor
  and over black has every letter pixel ringed and its tones far enough apart; items read in their wells; and
  no picture of the interface's own holds a tone within a few steps of the unseen's black or gloom (Ink
  excepted, by name), nor any screen of it one of those tones. It shows, never scores, how far apart the slots
  are and how dark.
- The references' slots are lighter inside (66 of 255 against our 20): the owner may want ours lighter.

## Amendments (2026-12-11)

- **Hearts and droplets, and the page above the inventory** (the owner's asking): added to Decision.
- **A level gained** (second review, finding 2) is a note in a golden tone of its own (`InterfaceArt.Gain`);
  before, it was never shown.
- **The rules measured on what is drawn** (first review, a nit): added to Consequences.
- **The name of what is pointed at** goes above the pointer where below it would run off the window.
