# 0033: Health in hearts, and Glow in droplets beneath them

- **Status:** accepted; the name and the numbers are the owner's to change
- **Date:** 2026-12-11

## Context

The heads-up display showed health as a bar (decision 0032). The owner, looking at the interface, wrote:
"I want health shown with hearts (like terraria) - mana beneath (droplets!) call it something else!" The model's
side-view inspiration shows health as a row of hearts; nothing of its art or names is taken.

## Decision

- **Hearts.** Health is shown as a row of ten hearts at the top left (`Ui/VitalsView.cs`, placed by
  `Layout.Hud.cs`), each a tenth of the most health (`VitalsView.HealthPerHeart`, 10 of 100). A heart that
  is partly full is its full picture cut off from the right over its empty one, to the art pixel.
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
