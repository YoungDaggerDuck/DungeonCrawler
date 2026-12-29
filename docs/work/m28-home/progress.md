# Progress: milestone 28, keeping things

- **29 December, 15:25.** Drawn and sent: six beds, a small home, chests a tile broad with what they hold painted on their lids, a rucksack where one fell (pictures 103 to 106). Asked: which beds, and what dying costs.
- **15:42 and 15:47.** The owner on the chests (`brief.md`): the logo is chosen, not told from what is inside; darker, clearer light and shade; two tiles, as the flower chest is.
- **16:00.** Drawn anew after the chest of the bells (`tools/mockups/chests.py`, `logos.py`): exact shapes looked at as the ore's rocks are, a flat tone to each board of the lid, wood darker than any floor, each kind with its own way of being bound and shut. Pictures 107 (before and after on four floors) and 108 (the nine).
- **16:10.** In the game: over two tiles (`TileKind.Wide`), the logo in the state of the west tile and the lid in that of the east one; the window of the chest's own wood and metal; a well beside its name, and thirty in the place of its rows to choose from (picture 109). `HomeChestTests`; the tests of chests, windows, saving and what a frame makes all pass.
- What a chest holds most of was painted on its lid for an hour, and worked (every item of a sort): it is gone with the sorts, since the owner chooses.

- **16:23.** The two helpers in the game (decision 0208): Q, or the button beside the bag's tabs, puts the bag's three rows into the chests within fourteen tiles that hold some of the same; what is made takes what the bag has too little of out of them. Things are seen to fly and lids go up for them (`Chests.Nearby.cs`, `Scene.Tosses.cs`, `NearbyChestTests`). Film 110 (`HomeFilmTests`).
- **16:27.** The owner: "This is amazing! What's next?" And on being asked: **the bag waits where one fell**; **all six beds**; and steps 4 and 5 merged into main (pull requests 30 and 31, done at 16:33).
- Next: the beds drawn again to the look of the chests, then in the game; the rucksack.

Temporary tests used for the pictures are kept as text: `ZHomeTests.cs.txt` (beds, with pictures from `home.py export`).

## 29 December, 16:50: beds, sleep, and what falling costs

- `tools/mockups/beds.py`: the six beds drawn as the chests are (exact shapes, dark woods, light from the upper left), and small enough for the bag. `export_home.py` writes them, and the rucksack (`home.pack`).
- `Content/Beds.cs` (a line each), tiles after the steel chest (two tiles by two, the bedroll one by two), items after the chests, recipes.
- `Sim/Rest`: E at a bed; not with something after one; hearts and Glow whole; by day evening, by night morning (seconds slept away, `Tavern.Hours` adds them); from then on one wakes there and a compass points there; bed gone: where one began, and it is said.
- `Sim/Packs`: the three rows of the bag lie where one fell; E or a click takes them up, each to its slot; not in the Stranger's duel. A pin on the map.
- Client: `Scene.Rest.cs` (the head on the pillow, letters of sleep, the rucksack's lantern), `SoundLibrary.Home.cs` (three sounds), the screen dark as at the tavern. Whoever lies in a bed is before it: nothing they are before is seen through.
- `BedTests` (6), `PackTests` (5); all of Tavern, Chest, Saving, Chart, Sound, Layers: 119 passed, 0 failed.
- Next: he sees the beds (111) and the rucksack (112), the film, then the records 0207 to 0210 and the notes.

## 29 December, 17:20: his rounds on the beds, and waking seen

- His words at 16:56 to 17:08: the iron bed's blanket too short, the log and the leaf bed once more, the bedroll wider, all as long and as wide as the patchwork; the light along the left edge that the patchwork has; "Amazing! When in bed, raise the blanket a bit more realistic!"
- `beds.py`: one `cover` for all (same place, length, width; a light column on its left, shade on its right); the log bed of upright logs with a pattern woven into its blanket; the leaf bed with crossed withies and one great leaf whose tip hangs over the foot; the iron foot lower, the blanket down behind its bars. With `who` 1 or 2 somebody lies under it, breathed out or in, and the pattern bends with the cloth.
- A bed with somebody in it says so in its tiles' own bits; two frames by the clock are a breath (`ObjectArt.BreathAt`).
- Whoever falls wakes lying in their bed and gets up; the light goes as they fall and comes back there (`Interface.Fallen`). The rucksack is seen to come down.
- `HomeFilmTests.Falls.cs`: the film of it, `112-going-to-bed-and-falling.mp4`. Sent with `111-the-six-beds.png`.
- Next: the records 0207 to 0210, the notes, the whole suite, the pull request.
