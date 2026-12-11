# 0027: The interface is drawn from one layout, at a scale of its own

- **Status:** accepted
- **Date:** 2026-12-11
- **Amended:** 2026-12-11, after the interface's first and second reviews and the owner's asking; what changed is listed under Amendments, and the lines in Decision are as amended.

## Context

The guide's §9 asks for the interface to be drawn each frame from a layout, "a record of every position, worked
out from the window's size and the display's scale", read alike by drawing and clicking, in pixel art at a
whole-number scale of its own, its labels text with a dark outline. Until now there were three small layouts
(the hotbar's, the health bar's and the notices'), each at the world's scale. The bag, the chat and the pause
menu need room together, and a window can be as small as a laptop's or as large as a 4K screen.

## Decision

- **One record** (`Ui/Layout.cs` and its parts by subject: the heads-up display, the bag, the chat, the pause
  menu, and what is under a point). It is a pure function of the window's size and an interface-size setting,
  kept by the interface until either changes. Every place is on the interface's own grid of art pixels.
- **Its scale** is the world's (`Camera.ScaleFor`), moved by the setting (−2 to 2 steps, in the pause menu and
  the settings file), and never so large that the fullest set of things shown together would not fit: that
  needs 320 by 180 of its art pixels. The window is kept no smaller than 640 by 360 (`WindowLimits`), where the
  interface is at a scale of 2; at 1280 by 720 it is 3, at 1920 by 1080 it is 4. The pause menu's "larger" and
  "smaller" step the setting only as far as the scale changes (`Layout.NextSetting`), and one that would change
  nothing is drawn dim and does nothing.
- **No window but the pause menu covers the player.** The chat stops short of the middle of the window, where
  the player stands (`Layout.ChatWidth`). The inventory and the page above it do not fit beside the middle, so
  while they are open the camera eases the player into the part of the window they leave free, left of the
  inventory and under the hearts (`Layout.Free`, `Camera.Lead`), and back as they shut; on any frame the easing
  would leave the player under a part of the interface (a window just opened), they are put there at once
  (`Layout.Covers`, `Camera.SnapLead`). The strip right of the inventory is kept for crafting
  (`Layout.Beside`). `CoverTests` holds it at every size, on every frame from the one a window opens on.
- **What is under a point** (`Layout.At`) and **what the gamepad's focus moves between** (`Layout.Focusable`,
  `Navigation`: the nearest thing that way, along counting once and across twice, no wrapping) read the same
  rectangles drawing does. With the pause menu open its veil covers everything; with the chat open the pointer
  is the interface's; the bag's panel and its slots; with nothing open, only the hotbar.
- **Text on either painter** (`Ui/Lettering.cs`): on the screen through the renderer, on a picture of the CPU
  through the font, in pale letters ringed in Ink a pixel of the interface wide. Every view draws through
  `IPainter` and `Lettering`, so the interface can be painted with no window, for tests and the art lab.
- **The pointer** is a picture painted in code made the system's own cursor at the interface's scale
  (`Pointer`), with no frame of lag; if the system will not take it, its own arrow stays. Screenshots draw it
  into the picture, since the system's cursor is not in it.

## Consequences

- `HotbarLayout`, `HealthLayout` and `NoticeLayout` are gone; positions come only from `Layout`.
- Tests check the layout at twenty window sizes and five settings, with every set of things shown together:
  inside the window, nothing over anything but what it is meant to be inside, everything on its grid, the
  bag's columns over the hotbar's; and that what is under a point is what is painted there.
- The notes column waits while the chat is open, if the two would meet (they do not at any size the window may be).

## Amendments (2026-12-11)

- **The scale steps** (first review, finding 7): "larger" and "smaller" step only as far as the scale changes;
  a choice that would change nothing is drawn dim. Before, the setting could change while nothing seen did.
- **The player never covered** (first review, finding 5; second review, finding 5): the chat stops short of the
  middle; while the inventory is open the camera eases the player into the part of the window it leaves free
  (`Layout.Free`), and puts them there at once on any frame the easing would leave them under a part of the
  interface (`Layout.Covers`, `Camera.SnapLead`). Before, the chat and the bag covered the player, and then
  the panels covered them for the frames the camera took to ease.
- **The heads-up display** (the owner's asking): hearts with Glow's droplets beneath (decision 0033); the
  inventory has no title, and above it a page of gear or skills (decisions 0034, 0035).
