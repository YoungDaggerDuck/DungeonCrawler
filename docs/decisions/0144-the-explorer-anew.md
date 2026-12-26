# 0144: The explorer in the style of the little folk

Status: accepted ("No no explorer steps are fine to change", the owner, 24 December 2026). Supersedes the player's figure of 0113 and the worn pictures of 0136.

## Decision

The player is one of the little folk (0142): the same sculpture, in every pose the game asks for (`FigurePose`: standing, eight steps, a blow from three sides, a hand held out, a bow drawn, a flame held up, sitting, cheering). `export_figure.py` writes `FigureDrawings.g.cs` in parts (legs, body, head and what is worn), so that they strike as they walk and wear what they wear. A tool is a picture of its own, turned about the hand (`FigureArt.Hand`, `ArtLibrary.Tool`, `Fist`).

They stand with empty hands ("character should never idle hold weapon"); a flame they carry they hold up.

## Consequences

The pictures of the older figure and its worn drawings are gone. `FigureTests` holds that every pose has a hand where a tool can be, and that the walk goes round.
