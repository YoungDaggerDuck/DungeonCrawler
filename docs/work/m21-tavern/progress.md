# Milestone 21: progress

24 December 2026

- The people (`tools/mockups/folk.py`), what stands inside (`taproom.py`) and in the yard (`tavern_yard.py`) are drawn; the house
  and the hollow are put together (`tavern.py`), of an evening with everybody in it.
- Shown to the owner at 11:12 (the people, the hall, the whole hollow of an evening), no word yet; committed and pushed (65130f5).
- What the game needs is wired as the Blushgrove's was: `git grep -n Grove -- src` shows every place (tiles by state, patches, drawings,
  the wall's pieces, the sky's light by hour, the cover of petals, the save, the cues). The export script is `export_grove.py`; the tavern's
  takes its functions over.

## What is decided for the game

- Beds stand north to south, so that a sleeper's face shows on the pillow. Mugs and plates on the tables are the guests' own (they
  come with Liv), so the tables are drawn with a candle and a loaf only.
- Lamps are two kinds of tile, dark and lit; Nils lights them of an evening.
- What a person does next is drawn by what they need (drink, food, company, fun, rest), what they like, the hour and how far it is.
- The calendar is the world's own ticks, and what was slept away (`Calendar`).

## The owner, 24 December 11:16, on the first pictures

"This is great! Though we need at least 3x as many travelers (and the travelers can also sometimes trade or have other interactions!).
Blanket bottom right and blanked with elderly coupe doesn't really fit in - improve those! Player should be able to sit at benches and
table! Bedrooms larger and better! More rooms to the tavern!"

- [x] travellers 5 -> 21 drawn (`folk_more.py`); each with a thing of their own to do with the player, any of them may have something to sell: in the game
- [x] rugs: the hearth's and the bard's drawn anew (quiet wool, a hide), the others of the same family
- [ ] the player sits: benches, stools, chairs, logs, with E; whoever sits there talks to them, Liv comes
- [x] the house rebuilt larger (57 by 30, `tavern.py`, new furniture in `tavern_rooms.py`): hall, games room, bathhouse, brewhouse, kitchen,
      snug, five guest rooms, the family's own room, a passage; the hollow 75 by 52, a court with a great maple
- Shown again at 11:37 (evening, rooms, hall, people).
