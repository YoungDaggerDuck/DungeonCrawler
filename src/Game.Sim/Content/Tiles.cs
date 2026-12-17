// The table of tile kinds, and flat arrays made from it once for the inner loops (engine guide §8.3).
// An id is a constant here. Tiles are not entities and have no logic.
//
// A new kind of tile is a line here, a picture in the client's art (Game.Client/Art), and whatever its system
// needs. A test checks that every kind has its picture.

using Engine.Graphics;

namespace Game.Content;

public static class Tiles
{
    public const ushort None = 0;

    // Ground
    public const ushort EarthGround = 1;
    public const ushort StoneGround = 2;

    // Walls
    public const ushort EarthWall = 3;
    public const ushort StoneWall = 4;

    // Objects
    public const ushort Torch = 5;
    public const ushort Fence = 6;
    public const ushort Roots = 7;
    public const ushort LooseStones = 8;
    public const ushort Workbench = 9;

    // The rock beyond the first area (decision 0037)
    public const ushort RimstoneGround = 10;
    public const ushort RimstoneWall = 11;

    // The ring's biomes and the great wall (decisions 0046 and 0047): a mossy rock on loam, basalt on ash, and
    // deeprock, which nothing digs; and the glowcaps that light mossdeep.
    public const ushort Loam = 12;
    public const ushort Ash = 13;
    public const ushort MossrockWall = 14;
    public const ushort BasaltWall = 15;
    public const ushort DeeprockWall = 16;
    public const ushort Glowcap = 17;

    // What a place gives back (decision 0066): what roots cut and loose stones taken leave, which come back in time.
    public const ushort RootStump = 18;
    public const ushort StoneChips = 19;

    // The plant (decision 0067): moss planted grows through a sprout and a clump into a glowcap.
    public const ushort MossSprout = 20;
    public const ushort MossClump = 21;

    public static readonly TileKind[] All =
    [
        new() { Id = None, Name = "none", Title = "Nothing", Layer = TileLayer.Ground },
        new() { Id = EarthGround, Name = "earth-ground", Title = "Earth", Layer = TileLayer.Ground, Family = "earth", Rank = 1 },
        new() { Id = StoneGround, Name = "stone-ground", Title = "Stone", Layer = TileLayer.Ground, Family = "stone", Rank = 2 },
        new() { Id = EarthWall, Name = "earth-wall", Title = "Earth wall", Layer = TileLayer.Wall, Family = "earth", Under = "earth-ground", Blocks = true, Health = 150, Threshold = 1, Drops = "earth" },
        new() { Id = StoneWall, Name = "stone-wall", Title = "Stone wall", Layer = TileLayer.Wall, Family = "stone", Under = "stone-ground", Blocks = true, Health = 445, Threshold = 81, Drops = "stone" },
        new() { Id = Torch, Name = "torch", Title = "Torch", Layer = TileLayer.Object, Family = "wood", Health = 1, Drops = "torch", Light = new LightKind(7.5, new Rgba(255, 214, 160), Flicker: 0.06) },
        new() { Id = Fence, Name = "fence", Title = "Fence", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 40, Drops = "fence" },
        // Roots grow out of earth walls onto the floor beside them. A wooden pick cuts them at a stroke; bare
        // hands take twenty. They block nothing. Cut, they give two or three wood and leave a stump, from which they
        // grow back (decision 0066).
        new() { Id = Roots, Name = "roots", Title = "Roots", Layer = TileLayer.Object, Family = "wood", Health = 40, Drops = "wood", DropCount = 2, DropsUpTo = 3, Flat = true, Leaves = "root-stump" },
        // Stones lying loose at the foot of stone walls and on slate: taken up by hand at a stroke. They leave chips,
        // and in time there are stones there again.
        new() { Id = LooseStones, Name = "loose-stones", Title = "Loose stones", Layer = TileLayer.Object, Family = "stone", Health = 1, Drops = "stone", Flat = true, Leaves = "stone-chips" },
        // A workbench: what is made at one needs one within reach (Recipes.cs, Crafting). It stops feet and not shots, like a fence.
        new() { Id = Workbench, Name = "workbench", Title = "Workbench", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 60, Drops = "workbench" },
        new() { Id = RimstoneGround, Name = "rimstone-ground", Title = "Rimstone", Layer = TileLayer.Ground, Family = "stone", Rank = 3 },
        // Harder than a stone pick can strike: past the first area there is nothing to dig yet.
        new() { Id = RimstoneWall, Name = "rimstone-wall", Title = "Rimstone wall", Layer = TileLayer.Wall, Family = "stone", Under = "rimstone-ground", Blocks = true, Health = 2000, Threshold = 400 },
        new() { Id = Loam, Name = "loam", Title = "Loam", Layer = TileLayer.Ground, Family = "earth", Rank = 4 },
        new() { Id = Ash, Name = "ash", Title = "Ash", Layer = TileLayer.Ground, Family = "earth", Rank = 5 },
        // A soft rock furred with moss: a stone pick breaks it in a few strikes.
        new() { Id = MossrockWall, Name = "mossrock-wall", Title = "Mossrock wall", Layer = TileLayer.Wall, Family = "stone", Under = "loam", Blocks = true, Health = 300, Threshold = 60, Drops = "stone" },
        // Hard dark rock: a stone pick breaks it, slowly (twenty strikes, where stone takes eight); a wooden pick
        // rings off it.
        new() { Id = BasaltWall, Name = "basalt-wall", Title = "Basalt wall", Layer = TileLayer.Wall, Family = "stone", Under = "ash", Blocks = true, Health = 600, Threshold = 110, Drops = "stone" },
        // The great wall's rock. Nothing digs it (no health): the world's content ends at it, for now.
        new() { Id = DeeprockWall, Name = "deeprock-wall", Title = "Deeprock", Layer = TileLayer.Wall, Family = "stone", Under = "rimstone-ground", Blocks = true },
        // Mushrooms that glow, at the foot of mossrock: mossdeep's light (decision 0049). Taken up at a stroke for one or
        // two moss (decision 0067). Moss planted grows into one.
        new() { Id = Glowcap, Name = "glowcap", Title = "Glowcap", Layer = TileLayer.Object, Family = "wood", Health = 1, Drops = "moss", DropsUpTo = 2, Light = new LightKind(4.5, new Rgba(130, 225, 190)) },
        // What roots cut and stones taken leave: flat, giving nothing, and cleared at a stroke, after which nothing comes
        // back there. Left alone, they are roots and stones again in time (Growths.cs).
        new() { Id = RootStump, Name = "root-stump", Title = "Root stump", Layer = TileLayer.Object, Family = "wood", Health = 1, Flat = true },
        new() { Id = StoneChips, Name = "stone-chips", Title = "Stone chips", Layer = TileLayer.Object, Family = "stone", Health = 1, Flat = true },
        // Moss planted on earth or loam (decision 0067): a sprout that lies flat, then a clump that stands, then a glowcap.
        // Taken up before it is grown, it gives back the moss that was planted.
        new() { Id = MossSprout, Name = "moss-sprout", Title = "Moss sprout", Layer = TileLayer.Object, Family = "wood", Health = 1, Drops = "moss", Flat = true },
        new() { Id = MossClump, Name = "moss-clump", Title = "Moss clump", Layer = TileLayer.Object, Family = "wood", Health = 1, Drops = "moss" },
    ];

    static readonly Dictionary<string, TileKind> byName = All.ToDictionary(k => k.Name);

    public static int Count => All.Length;

    public static TileKind Of(ushort id) => All[id];

    /// <summary>The kind with this name, or nothing if there is none.</summary>
    public static TileKind? Named(string name) => byName.GetValueOrDefault(name);

    static Tiles()
    {
        for (int i = 0; i < All.Length; i++)
            if (All[i].Id != i) throw new InvalidOperationException($"The tile '{All[i].Name}' is at line {i} of the table but has id {All[i].Id}.");
    }
}
