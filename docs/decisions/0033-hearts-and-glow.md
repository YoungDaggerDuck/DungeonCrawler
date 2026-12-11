# 0033: Health in hearts, and Glow in droplets beneath them

- **Status:** accepted; the name and the numbers are the owner's to change
- **Date:** 2026-12-11
- **Amended:** 2026-12-11, after the interface's second review; listed under Amendments, and the lines in
  Decision and Consequences are as amended.

## Context

The heads-up display showed health as a bar (decision 0032). The owner, looking at the interface, wrote:
"I want health shown with hearts (like terraria) - mana beneath (droplets!) call it something else!" The model's
side-view inspiration shows health as a row of hearts; nothing of its art or names is taken.

## Decision

- **Hearts.** Health is shown as a row of hearts at the top left (`Ui/VitalsView.cs`, placed by
  `Layout.Hud.cs`), each 10 health (`VitalsView.HealthPerHeart`), so ten for a new player's 100; past 100 the
  row's ten each show a tenth of the most (`VitalsView.PerHeart`). A heart that is partly full is its full
  picture cut off from the right over its empty one, to the art pixel.
- **Glow.** The player has a second store, called **Glow** (droplets of liquid light, for a cave lit by what
  you place). It is the simulation's (`Player.Glow`): from 0 to `GlowStore.Most` (40), filling back by
  `GlowStore.RefillPerSecond` (0.5, so full again from empty in 80 s), saved with a default (full) and
  hashed. Its name, its numbers and the console's command for it are in one file, `Content/GlowStore.cs`, so
  that renaming it is one line.
- **Droplets.** Under the hearts, ten droplets, each `GlowStore.PerDroplet` (4); a droplet partly full is
  filled from the bottom, as a liquid fills.
- **Nothing spends Glow yet.** Skills and enchantments (decisions 0034, 0035) are what it is for, when they
  come. The console's `/glow` says it, or sets it from 0 to the most; anything else (a sign, an exponent,
  NaN, more than the most) is refused.
- The pictures are painted in code (`InterfaceArt`: `Heart`, `HeartEmpty`, `Droplet`, `DropletEmpty`), the
  full ones in the flame and cloth ramps, the empty ones in stone; no outline.

## Consequences

- `GlowTests` checks the refill, the console and the save; `GlowTests.HeartsAndDropletsArePaintedFullAsFarAsTheyAre`
  paints them on the CPU and reads where they are full.
- The art lab's `bars` subject is the hearts and droplets, shown beside the reference's bars, not scored.
- A most health under 100 shows fewer hearts of 10; above 100 the row's ten hearts each show a tenth of it
  (`VitalsView.PerHeart`, `HeartsFor`), so nothing of it goes unshown. The owner may want a second row
  instead: a change to `Layout.Hud.cs`.
- A level gained (decision 0035) is shown among the notes in a golden tone of its own (`InterfaceArt.Gain`).

## Amendments (2026-12-11)

- **A heart's share** (second review, finding 6): this record said a heart's share grows past ten hearts, but
  every heart showed 10 whatever the most was. The code now does what it says (`VitalsView.PerHeart`,
  `HeartsFor`), and `GlowTests` paints 75 of 150 as five full hearts and five empty.
- **A level gained in gold** (second review, finding 2): a level gained was raised as a note and never shown;
  it is shown among the notes in a tone of its own.
