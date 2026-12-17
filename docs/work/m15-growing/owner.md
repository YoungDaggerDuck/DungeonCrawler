# m15-growing: for the owner

What only you can judge in this milestone: how long things take to come back and to grow, by feel, and how the plant
and what is left behind look. Each item has its picture and one short question. Everything here is a number or a
picture that changes in one line, so any answer is quick to put in.

To try it yourself: begin a new world (worlds of milestone 14 do not open in this build). Cut the roots in the hall and
take up the loose stones by the pillar; `/give moss 6`, hold it and click on the earth to plant it. `/time pass 8m`
lets eight minutes go by at once (it takes ten at most at a time). Or plant, `/go mossdeep`, `/time pass 10m`,
`/go start`: what grew while you were away is the same as if you had stood by.

## 1. How long roots and stones take to come back

`docs/shots/m15/near-film.png` (standing by) and `docs/shots/m15/away-film.png` (gone to mossdeep and back, twice).
Each frame's caption counts what is there.

- Roots cut come back in **6 to 12 minutes**, each at a time of its own; loose stones in **4 to 8**.
- A stump or chips cleared with a stroke never come back there, so a floor can be kept clear.

**Question:** do 6 to 12 minutes for roots and 4 to 8 for stones feel right, or should they come back sooner or later?

## 2. How long the plant takes, and what it gives

The same two films; `docs/shots/m15/near-5-min.png` is the start room five and a half minutes after planting (clumps,
and the first glowcap).

- Moss planted is a **sprout**, then a **clump** after 2 to 3 minutes, then a **glowcap** 3 to 5 minutes after that:
  5 to 8 minutes in all. A glowcap gives light, and one or two moss when taken up; taken up earlier, the moss comes
  back. Moss grows only on earth and loam.
- Sixty glowcaps grown in the first area make it feel like mossdeep (its name shows, and mossdeep's creatures may come
  there in the dark).

**Question:** do 5 to 8 minutes to a glowcap, and one or two moss from each, feel right?

## 3. How the four new things look

`docs/shots/m15/cut-and-taken.png` (the start room just after two roots were cut, two stones taken up and six moss
planted: the stumps by the workbench, the chips by the pillar, the sprouts round the player, all bare),
`docs/shots/m15/objects.png` (the art lab's sheet, at the game's size and enlarged) and `docs/shots/m15/garden.png`
(the start room after twelve and a half minutes: six glowcaps grown, the roots and stones back).

- The **root stump**: the stub the roots grew from, cut off low, its cut face a ring of the wood's middle tones round a
  dark heart, a band of bark below, and the roots' ends spreading along the floor at its foot. (Its first two looks
  read as a flower and, at the game's size, a beetle; this is the third.)
- The **stone chips**: grit too small to take up.
- The **moss sprout**: a low tuft in the moss's own green, lying flat.
- The **moss clump**: a mound of moss with two dark buds of glowcap rising from it.

**Question:** do they read as what they are? The clump is the moss's own bright green on the clay: too bright?

## 4. The names

"Root stump", "Stone chips", "Moss sprout", "Moss clump". They show in `/find` and wherever a tile is named.

**Question:** keep these names, or would you rather others (and would a "root cutting" you can plant suit too)?

## 5. Holding the button through a cut

With the button held, a pick cuts roots and then went on to clear their stump at the next swing, so nothing would
ever come back for a player who digs with the button held. Now every stump and chip a hold leaves stays until the
button is let go, however the pick is swept back and forth; a new click, or a new hold, clears them, and a hold can
clear the stumps an earlier one left. While the button is held on a stump it left, the pick goes on swinging at it and
nothing happens. `GivenBackTests.AHoldSweptBackLeavesEveryStumpItCut` plays it.

**Question:** is that how it should feel (the pick swinging at nothing), or should a stump be cleared some other way?

## 6. Worlds of milestone 14

An m14 world is refused on the title ("made by an earlier version of the game … Begin a new world"), and left as it
is. You said that was fine; nothing more to judge unless you want old worlds kept.
