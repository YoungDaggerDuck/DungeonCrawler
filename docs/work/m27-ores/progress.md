# Milestone 27: coal, iron, steel, lodestone and gems

Step 5 of the plan, and before it the grass-covered walls (decision 0202, in the game since 29 December).

## Where it stands (29 December, 11:30)

| what | drawn | his word |
|---|---|---|
| gems in deeprock, seven | `gems-calmer.py.txt`, picture 82 | "This is really good!" (10:43): as they are |
| lumps on the floor, of rock and metal | `orerocks.py` (0200) | the same: every new ore comes up as those do, low, small, few |
| armour of iron and of steel | `plate.py` (0196), pictures 83 and 84 | the third helmet of each (10:58) |
| rings, seven, each one number | `jewels.py`, picture 85 | the numbers: "I like them"; the look a second round, sent at 11:05 |
| charm and compass | `jewels.py` (`charm`, `compass`) | not shown since they were drawn anew |
| coal, iron and lodestone in the wall | the trial below, picture 68 | none yet; he saw them in the morning |
| coal, iron and lodestone on the floor | `lumpsnext2.py.txt` (`orerocks.py` with three rows of tones more, and `Octa`), written over the copper and tin by `lumpstrial.py.txt` for `ZNext2Tests.cs.txt`; picture 90 | of the first tries, slate as leaves on edge and rust as specks: "not even close to as good as our other ores" (11:30). Drawn again in the approved shapes: the same clusters, slate as boulders, each side of a piece of metal one flat tone, iron in blocks as tin is, bare on top and rust down its sides, lodestone in eight faces with one bright edge |
| bellows beside the furnace, jeweller's bench | `nextsmithy.py`, pictures 69 and 78 | none yet |

Rings by the metal of their band, copper, bronze, iron, steel: ruby melee harm, emerald ranged, amethyst magic, each 10, 15, 20, 25 %; topaz 8, 12, 16, 20 % of what lands counts double; aquamarine a heart every 20, 16, 12, 10 s, in a fight too; sapphire Glow 25, 40, 55, 70 % sooner; moonstone 1, 1, 2, 3 hearts. Asked, not answered: two slots of their own for rings, beside the two for charms.

## How it was drawn, first round

- **What ore looks like in its rock** was tried in the game's own painter and light: `TerrainPainter.OreTrial.cs.txt` (goes into `src/Game.Client/Art/Terrain/`, with `walls.patch`) and `ZNextTests.cs.txt` (into `tests/Game/`), which paints the page he was sent, `68-next-coal-iron-lodestone-gems.png`.
  - coal: a black seam in rimstone that runs on from block to block, made of whole, angular pieces so that its edge goes by theirs; it lies deeper than the rock, whose light drips stand before it;
  - iron: whole plates in the stack of slate are iron, rust with bare grey streaks; a plate belongs to the block its middle lies in, so it ends where a plate ends;
  - lodestone: a black stone with eight faces set between the plates of slate, one face in the light, the plate before it hiding its lowest corner; splinters of iron stand on it;
  - **gems, drawn again on 29 December** (the owner: "Crystals in deeprock can look much better, more varied, more lodged in and 3d almost"; of the first: "maybe ... a bit over the top? Can we tune down a little? ... nudged in, semi 3d ... a tad smaller?"; `82-gems-in-deeprock.png`): each kind grows in a shape of its own: ruby in thick columns with flat ends, emerald
    in long beams, sapphire in spindles, topaz in chisels, amethyst in points side by side, aquamarine in thin pipes, moonstone in eight faces. One cluster of two or three crystals to a block at the most, two to a vein, in a dark hollow whose lip hides their feet; between them one to three small ones, each in a crack of its own. `gemfacets.py.txt` works out each side of a
    crystal exactly, one flat tone a side, a line of light where two meet; `gems.py.txt` are the first ones (too many, too large) and what is small in `few`; `gems-calmer.py.txt` is what he was shown after; `ZGemTests.cs.txt` shows them in a cave of the game laid out by `gems-plan.txt`. In the game the cracks they lie in should be the painter's own;
  - gems at first: a dark hollow in deeprock and crystals grown up out of its floor, a great one that leans and four less, seven colours (ruby, topaz, emerald, aquamarine, sapphire, amethyst, moonstone).
  - All of them lie IN the rock (drawn again before the owner woke, since the first round sat on it "as a plaster", what he had said of copper); each shows on the top too.
  - **On the floor** (`lumpsnext.py.txt`, which writes over `OreDrawings.g.cs` for the one picture, and `ZNextLumpsTests.cs.txt`): coal a heap of black angular pieces come up through rimstone (`lumps.py`'s heap, in cubes); iron an outcrop of slate, leaf on leaf, with rust in some of them. Tried and dropped: a boulder with coal in it (a beetle), iron as rounds like copper's, leaves that grow smaller upward (cakes, a burger).
- Tried and dropped: coal in round pieces (berries) or in one smooth band (a rope), lodestones as small pyramids (teeth), crystals in an even fan (a flower), round geodes with a pale rind (buttons), iron as nubs like copper's (shells, eyes), lodestone with a red end (a toy).
- **At the smithy** (`tools/mockups/nextsmithy.py`, `69-next-bellows-jewellers-bench-and-the-bag.png`): no new furnace. A bellows on a tile of its own is set beside the furnace there is, whose fire goes white, and then it makes iron and steel. A jeweller's bench for the gems. In the bag: coal, iron ore, bars of iron and steel, a lodestone, the gems cut, each its own cut.
  In the game's own room it is filmed with `smithy.patch`, `nextdraw.py.txt` (writes `NextDrawings.g.cs`) and `ZBellowsTests.cs.txt`: `78-next-the-bellows-at-work.mp4`. There they show in the place of the anvil and the cold furnace, which a trial can do without.
- Steel was drawn as a Knight's set at first, three ways (`metalgear.py`: the visor, the bear, the tower). That is over: metal is plain (0196), and those are for what is unique.
- **What gems and lodestone are made into** (`nextsmithy.py made`, `71-next-rings-a-charm-and-a-compass.png`): a ring for each gem, one thing each (ruby: what is felled gives health; topaz: every fifth stroke of a pick counts twice; emerald: larger handfuls; aquamarine: water does not slow, and mends; sapphire: Glow comes back faster; amethyst: ore shines through the rock near by; moonstone: the own light reaches farther), a lodestone charm that draws what lies about, a compass that points home or to a mark. That is over too: see the table.

## 29 December, 12:36 to 13:20: rock under grass

- 12:36, of the pick beside a wall: "Looks great! Let's run with this! What's next?" (to a message that asked too whether the step before may be merged and whether rings get slots of their own: taken for a yes to both, and told so; pull request 29 is merged, `fd75004`).
- 12:37: "there were also these grass covered walls that looked amazing of different sorts! We have to remember those as well". So they came first: laid by a line of the tables (0202). In the first try they stood in the dark, for a meadow ended in three tiles of grass where no day comes; so the roof is open over them.
- Sent: `94-meadow-before-and-now.png`, `95-valley-before-and-now.png`, `96-grove-pond-and-forest-path.png`. Told: the edge of a meadow is light now where it had faded; the Blushgrove and the tavern keep their rock.

## 29 December, 13:51 to 15:20: the brook, the ores in the world, iron and steel, rings

- 13:51, to pictures 94 to 96: "Very nice! For forest path use one of our newly established waterfall things here and make the water better ad more tile-based matching other waters we have created recently:". So 0202 is approved, and the brook was made anew (0206); sent as 97 and 98.
- The ores carved, laid in the world and measured (0203); sent as 99 and 100, with "They aren't in the worlds yet": they are since 14:20.
- Iron and steel worn, swung and made (0204), rings, charm, compass and the bench (0205). The film of it all is `SteelFilmTests`, played in world 18, where coal, iron and a gem can each be walked up to.
- Not told yet, and to be told with the film: moonstone gives 1, 2, 3 and 4 hearts, not 1, 1, 2, 3, so that every metal counts; the ring with a lit stone is worn in a ring's slot now; the crafting window lists only what can be made where one stands.
