// The moss that lies over a floor, as pictures a tile wide (decision 0121). Moss moves: it draws back from fire and creeps in again, a level at a time (Game.Sim's Overgrowth), so it is no part of
// a chunk's ground, which would be painted again round every tile that changed. Each tile of it has a picture of its own here, kept until how much is shown on it, or on a
// tile two away, has changed. What is shown eases after what is so, in steps of a quarter of a level, so that moss is seen to creep and not to jump.
//
// Nothing of it is state: a new one, made at any moment, shows the world as it is. WorldRenderer.Temple.cs draws it; Overview asks it for a picture at once.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed class MossCover(World world)
{
    const int TS = World.TS;

    /// <summary>The steps in which a level is shown.</summary>
    public const int Steps = 4;

    /// <summary>How fast what is shown follows what is so, in levels a second: as it draws back, and as it creeps in.</summary>
    public const double Back = 14, In = 2.2;

    /// <summary>How many pictures are painted in one frame at the most: the rest are shown as they were until the next.</summary>
    public const int MostAFrame = 200;

    public sealed class Patch
    {
        public int X, Y;

        /// <summary>The moss on the tile, and its thin shade; nothing of it if Any is false.</summary>
        public PixelCanvas Picture { get; } = new(TS, TS);
        public bool Any;

        /// <summary>What can shine in the floor under it, where no moss lies over that; none for most.</summary>
        public PixelCanvas? Light;

        internal double Shown;
        internal int Step, Seen;
        internal bool Stale;
    }

    readonly Dictionary<long, Patch> patches = [];
    readonly Stack<Patch> spare = new();
    readonly List<long> old = [];
    int frame;
    double last = double.NaN, passed;

    /// <summary>Pictures painted in the last frame. Moss that does not move costs none.</summary>
    public int Painted { get; private set; }

    /// <summary>How many tiles of moss are kept.</summary>
    public int Kept => patches.Count;

    static long Key(int x, int y) => ((long)x << 32) | (uint)y;

    /// <summary>Begins a frame at a time of the drawing's clock.</summary>
    public void Begin(double clock)
    {
        frame++;
        passed = double.IsNaN(last) ? 0 : Math.Clamp(clock - last, 0, 0.25);
        last = clock;
        Painted = 0;
    }

    /// <summary>One tile that has moss, or lies beside some: what is shown of it moves on. Every tile seen is asked for before any is painted.</summary>
    public void Move(int x, int y)
    {
        long key = Key(x, y);
        int now = LevelOf(x, y);
        bool known = patches.TryGetValue(key, out Patch? patch);
        if (!known) patches[key] = patch = spare.Count > 0 ? spare.Pop() : new Patch();
        // New here, or not asked for in the last frame: it shows what is so at once, and nothing until it is painted.
        if (!known || patch!.Seen != frame - 1) (patch!.X, patch.Y, patch.Shown, patch.Step, patch.Stale, patch.Any, patch.Light) = (x, y, now, now * Steps, true, false, null);
        patch.Seen = frame;
        if (patch.Shown == now) return;
        patch.Shown = patch.Shown > now ? Math.Max(now, patch.Shown - Back * passed) : Math.Min(now, patch.Shown + In * passed);
        int step = (int)Math.Round(patch.Shown * Steps);
        if (step == patch.Step) return;
        patch.Step = step;
        for (int dy = -MossArt.Reads; dy <= MossArt.Reads; dy++)
            for (int dx = -MossArt.Reads; dx <= MossArt.Reads; dx++)
                if (patches.TryGetValue(Key(x + dx, y + dy), out Patch? near)) near.Stale = true;
    }

    /// <summary>The tile's picture, painted again if what it shows has changed.</summary>
    public Patch? Of(int x, int y)
    {
        if (!patches.TryGetValue(Key(x, y), out Patch? patch)) return null;
        if (patch.Stale && Painted < MostAFrame)
        {
            Span<float> amounts = stackalloc float[MossArt.Window * MossArt.Window];
            for (int j = 0; j < MossArt.Window; j++)
                for (int i = 0; i < MossArt.Window; i++) amounts[j * MossArt.Window + i] = AmountAt(x + i - MossArt.Reads, y + j - MossArt.Reads);
            patch.Any = MossArt.Paint(patch.Picture.Edit(), x, y, amounts);
            patch.Stale = false;
            patch.Light = LightUnder(x, y, patch.Any ? patch.Picture : null);
            Painted++;
        }
        return patch;
    }

    /// <summary>Lets go of what has not been seen for a while.</summary>
    public void End()
    {
        if (frame % 120 != 0) return;
        old.Clear();
        foreach ((long key, Patch patch) in patches)
            if (patch.Seen < frame - 240) old.Add(key);
        foreach (long key in old)
        {
            spare.Push(patches[key]);
            patches.Remove(key);
        }
    }

    /// <summary>The floor changed under a tile, or moss came to it or left it: it is painted again, and so is what is round it.</summary>
    public void Touch(int x, int y)
    {
        for (int dy = -MossArt.Reads; dy <= MossArt.Reads; dy++)
            for (int dx = -MossArt.Reads; dx <= MossArt.Reads; dx++)
                if (patches.TryGetValue(Key(x + dx, y + dy), out Patch? near)) near.Stale = true;
    }

    // What shines in the floor of a tile (TerrainPainter.SlabLight), where moss does not cover it.
    PixelCanvas? LightUnder(int x, int y, PixelCanvas? moss)
    {
        if (TerrainPainter.SlabLight(world.GetTile(TileLayer.Ground, x, y), world.GetState(TileLayer.Ground, x, y)) is not { } light) return null;
        if (moss == null) return light;
        Span<uint> pixels = light.Edit();
        for (int i = 0; i < pixels.Length; i++)
            if (moss.Pixels[i] >> 24 == 255) pixels[i] = 0;
        return light;
    }

    int LevelOf(int x, int y) => world.GetTile(TileLayer.Floor, x, y) == Tiles.MossCarpet ? Moss.Now(world.GetState(TileLayer.Floor, x, y)) : 0;

    // How much moss is shown at the middle of a tile, from 0 to 1. A wall is taken for as mossy as the floor beside it, so that moss does not thin out towards it.
    float AmountAt(int x, int y)
    {
        if (!world.IsWall(x, y)) return ShownAt(x, y);
        float sum = 0;
        int many = 0;
        for (int k = 0; k < 4; k++)
        {
            (int nx, int ny) = k switch { 0 => (x, y - 1), 1 => (x + 1, y), 2 => (x, y + 1), _ => (x - 1, y) };
            if (world.IsWall(nx, ny)) continue;
            sum += ShownAt(nx, ny);
            many++;
        }
        return many == 0 ? 0 : sum / many;
    }

    float ShownAt(int x, int y) => (patches.TryGetValue(Key(x, y), out Patch? patch) ? patch.Step / (float)Steps : LevelOf(x, y)) / Moss.Most;

    /// <summary>True for a tile whose picture may hold moss: it has some, or a tile beside it has, and it is open ground that feet stand on.</summary>
    public static bool Shows(World world, int x, int y)
    {
        if (world.IsWall(x, y) || Tiles.NoFooting(world.GetTile(TileLayer.Ground, x, y))) return false;
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
                if (world.GetTile(TileLayer.Floor, x + dx, y + dy) == Tiles.MossCarpet) return true;
        return false;
    }
}
