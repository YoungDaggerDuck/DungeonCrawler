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
- [x] the player sits: benches, stools, chairs, logs, with E; whoever sits there talks to them, Liv comes
- [x] the house rebuilt larger (57 by 30, `tavern.py`, new furniture in `tavern_rooms.py`): hall, games room, bathhouse, brewhouse, kitchen,
      snug, five guest rooms, the family's own room, a passage; the hollow 75 by 52, a court with a great maple
- Shown again at 11:37 (evening, rooms, hall, people).

## Built into the game, 24 December

- The people drawn anew as the little folk (14:44, "This is SO FUCKING GOOD!"), the Stranger alone in his corner, the hall wider; then the hollow, its people
  and their days, talk, songs, sitting, trading, the notice board, a friend for hire (decisions 0140 to 0148).
- The Stranger's fight (0149): played and measured (`DareTests`), filmed (`DareFilmTests`); his cloak is seen on the explorer.

## The eyes, the evening of 24 December

- 19:56 to 21:30 the owner on the faces: the far eye on the outermost pixel of the face, two pixels rather than three, "we are just focusing on eyes now!" (the lighter
  faces went back), "Start with just 1 character and many iterations I can choose from!!".
- 21:34 sent: 36 kinds of eyes on the explorer, seven of them large. 21:50 sent: everybody before and after with the lead's favourite (13, the far eye a pixel up).
  22:29 he likes 13 (meant 32), 14, 22 and 25; 23:53, of the sheet of colours: "Love this image - particularly the first two! Let's try to apply across!"
- 25 December, 00:00 sent: 22 and 25 on everybody, each with a colour of their own (decision 0142). In the game since. He guides the last looks in the tavern himself.

## The night to 25 December

- Pull request 24 is open into `m20-wonders`, a draft; its checks are green and both builds come of them.
- What each trader lays out on a stall, by who sells there, laid out and packed up before one's eyes. A friend sits down with the player.
- 01:10 sent: a film of a morning at the stalls, and what each of the six sells.
- Found by the tests written for it, and mended: whoever left vanished where they stood instead of walking down the road; Liv walked round the player's knees for ever at some
  seats; a friend parted with at the tavern walked off and came up the road again; a sign of how a line is said was read out in a friend's bubble; the key hid what somebody said.

- 01:28 the owner of the film: "This is amazing!", and what is next, in his words: things that load after coming into view; "fireplace inside - large mole next to it, fire outside, and roof of stand can all be
  improved! Think 3d-like, top down, amazing pixel art!"; "Large beer keg in the brewery room maybe some small bubbling or particle animation?"; "Jacuzzis can look a tad better"; "Try better/different cobble
  stone tiles at entrance!"; of the Stranger "Really good boss fight! Keep all existing - add a second harder phase and more different attacks here! He should be quite a bit more difficult!!". 01:35 and 01:38: at
  least fifteen tiles out of view in every direction, "likely a good bit more", for enemies and all that is alive too.
- [x] The rings round the player (decision 0151), and the test that finds whatever comes into view all at once.
- [x] Dice with whoever is at the table (decision 0150).
- [x] The looks: before and after to him at 03:05; in the game with what he said of them at 09:15 (decision 0154).
- [x] The brewery's kettle: bubbles, foam and steam (0154).
- [x] The Stranger's second form (decision 0152): film and six pictures sent at 04:03.

## Left for this milestone

- The games room and a few others are dark of an evening; the water barrels are all alike.
- The Blushgrove's old man is still in the older, smaller drawing.

## The owner, 25 December 01:28, on the film of the stalls and the fight

- [x] things came into sight late: the rings round the player (0151), pushed
- [x] new looks for the hearth, the mole, the fire outside, the stalls' roofs, the tubs, the keg in the brewhouse (it bubbles), the court's stones: carved anew
      (`carve.py`, `carve.c`, `tavern_looks.py`, `cobbles.py`), shown to him with a film at 03:05
- [x] the Stranger: "Keep all existing - add a second harder phase and more different attacks here! He should be quite a bit more difficult!!" (0152): built, tested, filmed; its look,
      its song and how hard it is are his to judge

## The owner, 25 December 09:15, on the second form and the looks

"This is amazing! Although please remove the big white feather from the boss in last phase - and it's slash attack - replace this with another. And then increase damage of all attacks in both phases by 100%. Then last thing is improve bonfire a last time (looks like 2 fires) and sleeping mole - looks a bit weird that cloth floating around it! Lastly the look of the cloak you win when equipped! Dash animation is amazing though!"

- [x] No white feather; a whirlwind for the slash; he writes with the tip of a wing (0153)
- [x] Twice the harm in both forms, measured with and without armour (0153)
- [x] The bonfire is one fire; the mole's quilt lies on him (0154)
- [x] The cloak anew, worn and in the bag; the dash is not touched (0154)
- He said nothing of which court: the river stones of the film are in; the other two are an export away.
- [x] Sent at 10:20: a film from the game (the whirlwind twice, the bonfire, the mole, the cloak with its dash) and before beside now. Asked: is he too hard now (armour decides it), and which court.
- [x] Seen in that film: two bubbles moved in from the window's top lay over each other. They stand one under the other now.
- [x] Looked into: the pictures of his whirlwind do not make the atlas start over (two pages of four at the most, all through the fight).

## The owner, 25 December 10:25 and 10:29, on the bonfire, the mole and the cloak

"The new cloak goes a little too high up on the ears! think maybe the before was better (just the green scarf or whatever it is I don't link showing on top of the cloak! As for the bonfire, the old one was better too! As for the mole, this is fine". And of a working picture: "Yeah this is good - we dont show bedroom or backpack when cloak is worn! Same with scarf actually please (red thing I assume?)"

- [x] The old cloak, worn and in the bag; under it neither pack, bedroll nor scarf (0154)
- [x] The old bonfire. Beside it he was shown one whose two flames are grown together ("2"): not in the game unless he says so
- [x] The mole stays
- [x] Sent at 10:44: a picture and a film of 21 seconds
- [x] Every test passes (889). Sent at 11:01: the whole place by day with a number on every room, for him to point at what is to change last

## The owner, 25 December 11:03, on the donkey

"This is really Good! Now maybe for the outside donkey. Can we make that a little nicer looking and a tad smaller? Most animals in our game tend to be a tad smaller. So maybe try smaller, better shading/3d effect, and then show me the donkey stall again! And then this area is done! Maybe we add some more fun (and actually rewarding stuff do to! Quest lines with some of the NPCs (e.g., fishing, finding flowers for herbologist, etc. that also rewards exploring) - i already LOVE the bounty board!" 11:10: "No roof on donkey shed please. just to keep it a bit simple! Rest going well". 11:32, on it: "This si great!"

- [x] The donkey and its stall (0154), generation 162; every test passes (889); picture and film sent at 11:22
- The quest lines are milestone 22 (`docs/work/m22-quests/`)
