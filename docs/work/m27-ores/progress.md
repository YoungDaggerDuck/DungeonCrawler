# Milestone 27: coal, iron, steel, lodestone and gems

Step 5 of the plan. Nothing of it is in the game; the owner has not yet seen or chosen anything (29 December 2026, 02:13).

- **What ore looks like in its rock** was tried in the game's own painter and light: `TerrainPainter.OreTrial.cs.txt` (goes into `src/Game.Client/Art/Terrain/`, with `walls.patch`) and `ZNextTests.cs.txt` (into `tests/Game/`), which paints the page he was sent, `68-next-coal-iron-lodestone-gems.png`.
  - coal: a black seam in rimstone that runs on from block to block and thins out where it ends, broken in blocks with a light side;
  - iron: whole plates in the stack of slate are iron, rust with bare grey streaks; a plate belongs to the block its middle lies in, so it ends where a plate ends;
  - lodestone: black blocks with eight faces in slate, specks of iron round them that have come to them;
  - gems: crystals grown out of a cleft in deeprock, seven colours (ruby, topaz, emerald, aquamarine, sapphire, amethyst, moonstone).
- Tried and dropped: round geodes with a pale rind (buttons), iron as nubs like copper's (shells, eyes), lodestone with a red end (a toy).
- **At the smithy** (`tools/mockups/nextsmithy.py`, `69-next-bellows-jewellers-bench-and-the-bag.png`): no new furnace. A bellows on a tile of its own is set beside the furnace there is, whose fire goes white, and then it makes iron and steel. A jeweller's bench for the gems. In the bag: coal, iron ore, bars of iron and steel, a lodestone, the gems cut, each its own cut.
- **The Knight's set of steel** three ways (`metalgear.py`, `gearsheet.py`, `70-next-steel-the-knights-set-three-ways.png`): the visor (a plume, plate over cream and blue), the bear (mail and a bear's skin), the tower (a castle's tower with a flag for a helmet). Weapons of steel are the same shapes as those of copper and bronze, a red grip.
- **What gems and lodestone are made into** (`nextsmithy.py made`, `71-next-rings-a-charm-and-a-compass.png`): a ring for each gem, one thing each (ruby: what is felled gives health; topaz: every fifth stroke of a pick counts twice; emerald: larger handfuls; aquamarine: water does not slow, and mends; sapphire: Glow comes back faster; amethyst: ore shines through the rock near by; moonstone: the own light reaches farther), a lodestone charm that draws what lies about, a compass that points home or to a mark. Suggestions, none chosen.
