// The fish as the game shows them (decision 0157): in a slot, large in the book, and at a tilt as they leap or hang on a line, their heads to the east, or mirrored to the west. FishDrawings.g.cs holds them, written from tools/mockups/fish_forty.py (each fish in one skin) and fishes.py (the things). Also the small things of fishing: the float, whose colour is the hour's,
// the bubbles, a drop, and the sign that something has bitten.

using System.Numerics;
using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class FishArt
{
    readonly PixelCanvas?[] tilted = new PixelCanvas?[2 * 5 * (Fishes.All.Length + 1)], larges = new PixelCanvas?[2 * (Fishes.All.Length + 1)];

    /// <summary>The place of a kind in the drawings: Grandfather's is the last.</summary>
    public static int Place(FishKind kind) => kind == Fishes.Grandfather ? Fishes.All.Length : Fishes.IndexOf(kind.Name);

    /// <summary>A fish at a tilt, so many degrees with its head down (up, below 0), looking east or west: the nearest of the five there are. Its middle is the picture's.</summary>
    public PixelCanvas Tilted(FishKind kind, double degrees, bool west)
    {
        int best = 0, place = Place(kind);
        for (int k = 1; k < FishDrawings.Tilts.Count; k++)
            if (Math.Abs(FishDrawings.Tilts[k] - degrees) < Math.Abs(FishDrawings.Tilts[best] - degrees)) best = k;
        int at = 2 * (5 * place + best) + (west ? 1 : 0);
        return tilted[at] ??= west ? Sprites.Mirrored(Tilted(kind, FishDrawings.Tilts[best], false)) : PackedPicture.Of(place == Fishes.All.Length ? FishDrawings.Great(best) : FishDrawings.Tilted(5 * place + best));
    }

    /// <summary>A fish large, as the book has it; or its shape alone, in one ink, for one that nobody has caught yet.</summary>
    public PixelCanvas Large(FishKind kind, bool shape = false)
    {
        int at = 2 * Place(kind) + (shape ? 1 : 0);
        if (larges[at] is { } made) return made;
        PixelCanvas picture = PackedPicture.Of(FishDrawings.RawLarge(Place(kind)));
        if (shape)
            for (int y = 0; y < picture.Height; y++)
                for (int x = 0; x < picture.Width; x++)
                    if (picture.GetPixel(x, y).A > 0) picture.SetPixel(x, y, MapInks.InkLight);
        return larges[at] = picture;
    }

    /// <summary>A fish small, as a slot of the bag has it; or its shape alone, faint.</summary>
    public PixelCanvas Small(FishKind kind, bool shape = false)
    {
        int at = 2 * Place(kind) + (shape ? 1 : 0);
        if (smalls[at] is { } made) return made;
        // Grandfather, whom no bag holds, is the last of the tiny ones.
        PixelCanvas picture = Place(kind) < Fishes.All.Length ? PackedPicture.Of(FishDrawings.Raw(Place(kind))) : PackedPicture.Of(FishDrawings.Tiny(Fishes.All.Length));
        if (shape)
            for (int y = 0; y < picture.Height; y++)
                for (int x = 0; x < picture.Width; x++)
                    if (picture.GetPixel(x, y).A > 0) picture.SetPixel(x, y, MapInks.InkFaint);
        return smalls[at] = picture;
    }
    readonly PixelCanvas?[] smalls = new PixelCanvas?[2 * (Fishes.All.Length + 1)];

    /// <summary>A fish as large as the book has it, its head to the east, or mirrored to the west: for one that is seen from near.</summary>
    public PixelCanvas Whole(FishKind kind, bool west) => west ? wholes[Place(kind)] ??= Sprites.Mirrored(Large(kind)) : Large(kind);
    readonly PixelCanvas?[] wholes = new PixelCanvas?[Fishes.All.Length + 1];

    /// <summary>An item that is a fish, raw or grilled, or belongs to fishing, small or large; null for any other.</summary>
    internal static PixelCanvas? Item(ushort item, bool large)
    {
        int raw = item - Items.FirstFish, grilled = item - Items.FirstGrilled, many = Fishes.All.Length;
        if (raw >= 0 && raw < many) return PackedPicture.Of(large ? FishDrawings.RawLarge(raw) : FishDrawings.Raw(raw));
        if (grilled >= 0 && grilled < many) return PackedPicture.Of(large ? FishDrawings.GrilledLarge(grilled) : FishDrawings.Grilled(grilled));
        int gear = item switch { Items.OldRod => 0, Items.GoodRod => 1, Items.ShipsBell => 2, Items.Whisker => 3, Items.Campfire => 4, Items.SailorsKnot => 5, _ => item >= Items.FirstTackle && item <= Items.BirgersRod ? 6 + item - Items.FirstTackle : -1 };
        return gear < 0 ? null : PackedPicture.Of(large ? FishDrawings.GearLarge(gear) : FishDrawings.Gear(gear));
    }

    // ---- The float ----

    static readonly string[] floatRows = [".tt..", ".tT..", "aAAb.", "aAab.", "wWWv.", ".wv.."];

    /// <summary>What hour the float shows: red by day, amber of an evening, blue by night (it glows a little then).</summary>
    public static int FloatHour(double hour) => hour is >= 6 and < 17 ? 0 : hour is >= 17 and < 21 ? 1 : 2;

    /// <summary>The float at an hour (FloatHour), so many rows of it under the water: its foot is the picture's.</summary>
    public PixelCanvas Float(int hour, int sunk = 0) => floats[hour * floatRows.Length + sunk] ??= Sprites.Sprite(floatRows[..^sunk], hour switch
    {
        0 => new Pal { { 't', "#7a5036" }, { 'T', "#b07f50" }, { 'a', "#c43a3c" }, { 'A', "#f4705a" }, { 'b', "#8e2a3a" }, { 'w', "#e8dcc8" }, { 'W', "#fffaf0" }, { 'v', "#b8a8a4" } },
        1 => new Pal { { 't', "#7a5036" }, { 'T', "#b07f50" }, { 'a', "#e08a2c" }, { 'A', "#ffc45a" }, { 'b', "#a85a24" }, { 'w', "#e8dcc8" }, { 'W', "#fffaf0" }, { 'v', "#b8a8a4" } },
        _ => new Pal { { 't', "#5a4a5a" }, { 'T', "#8a7a86" }, { 'a', "#4a90f0" }, { 'A', "#a4dcff" }, { 'b', "#2c5cb8" }, { 'w', "#c4d4ec" }, { 'W', "#eefaff" }, { 'v', "#8c9cc4" } },
    });
    readonly PixelCanvas?[] floats = new PixelCanvas?[3 * 6];

    /// <summary>What of the float shines of itself, at an hour.</summary>
    public PixelCanvas FloatGlow(int hour) => floatGlows[hour] ??= Sprites.Sprite([".....", ".....", "aAAa.", "aAAa.", ".....", "....."], hour switch { 0 => new Pal { { 'a', "#e0503e" }, { 'A', "#ff9a7a" } }, 1 => new Pal { { 'a', "#f09a34" }, { 'A', "#ffd98a" } }, _ => new Pal { { 'a', "#4a90f0" }, { 'A', "#a4dcff" } } });
    readonly PixelCanvas?[] floatGlows = new PixelCanvas?[3];

    /// <summary>The colours of a fish seen from above, through water: its back's and its sides', the mean of the upper half of its picture and of the lower.</summary>
    public (Vector4 Back, Vector4 Side) Tones(FishKind kind)
    {
        int place = Place(kind);
        if (tones[place] is { } made) return made;
        PixelCanvas picture = Tilted(kind, 0, false);
        Span<Vector4> all = stackalloc Vector4[2];
        int middle = picture.Height / 2;
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
                if (picture.GetPixel(x, y) is { A: > 0 } p) all[y < middle ? 0 : 1] += new Vector4(p.R, p.G, p.B, 1);
        (Vector4, Vector4) mean = (new Vector4(all[0].X, all[0].Y, all[0].Z, 0) / Math.Max(1, all[0].W), new Vector4(all[1].X, all[1].Y, all[1].Z, 0) / Math.Max(1, all[1].W));
        tones[place] = mean;
        return mean;
    }
    readonly (Vector4 Back, Vector4 Side)?[] tones = new (Vector4, Vector4)?[Fishes.All.Length + 1];

    /// <summary>A bubble that rises, in three sizes, and as it bursts.</summary>
    public PixelCanvas Bubble(int size) => bubbles[size & 3] ??= Sprites.Sprite((size & 3) switch
    {
        0 => ["b"],
        1 => [".b.", "b.A", ".b."],
        2 => [".bb.", "b.Ab", "b..b", ".bb."],
        _ => ["b..b", "....", "....", "b..b"],
    }, new Pal { { 'A', "#ffffff" }, { 'b', "#c8ecf6" } });
    readonly PixelCanvas?[] bubbles = new PixelCanvas?[4];

    /// <summary>A drop of water in the air, large or small.</summary>
    public PixelCanvas Drop(bool large) => large ? drop ??= Sprites.Sprite(["aA", "ba"], new Pal { { 'a', "#bfe6f4" }, { 'A', "#ffffff" }, { 'b', "#7fb8d4" } }) : droplet ??= Sprites.Sprite(["a"], new Pal { { 'a', "#dcf4fc" } });
    PixelCanvas? drop, droplet;

    /// <summary>The sign over whoever fishes that something has bitten: strike now.</summary>
    public PixelCanvas Bitten => bitten ??= Sprites.Sprite([".bbbbb.", "bYYyyob", "bYYyyob", "bYYyyob", "bYyyyob", ".bYyob.", ".bYyob.", ".bYyob.", "..bbb..", ".bbbbb.", ".bYyob.", ".bYoob.", ".bbbbb."], new Pal { { 'b', "#6a2f22" }, { 'Y', "#fff6be" }, { 'y', "#ffd24e" }, { 'o', "#f49a30" } });
    PixelCanvas? bitten;

    /// <summary>Where a line would fall: a ring on the water, broken.</summary>
    public PixelCanvas Aim => aim ??= Sprites.Sprite(["...aaa...aaa...", ".aa.........aa.", "a.............a", "...............", ".......b.......", "...............", "a.............a", ".aa.........aa.", "...aaa...aaa..."], new Pal { { 'a', "#e8fbff" }, { 'b', "#ffffff" } });
    PixelCanvas? aim;

    /// <summary>The frame of what shows how tight the line is: sixteen pixels of it between two of rim.</summary>
    public PixelCanvas Gauge => gauge ??= Sprites.Sprite([".rrrrrrrrrrrrrrrrrr.", "riiiiiiiiiiiiiiiiiir", "riiiiiiiiiiiiiiiiiir", "riiiiiiiiiiiiiiiiiir", "riiiiiiiiiiiiiiiiiir", ".rrrrrrrrrrrrrrrrrr."], new Pal { { 'r', "#d8c8a4" }, { 'i', "#2c2036" } });
    PixelCanvas? gauge;

    /// <summary>So many rows of a fish that are out of the water, the rest cut away along a line that is not quite straight: kept for each.</summary>
    public PixelCanvas Above(PixelCanvas fish, int rows, bool west)
    {
        if (!above.TryGetValue((fish, rows), out PixelCanvas? cut))
        {
            above[(fish, rows)] = cut = new PixelCanvas(fish.Width, rows);
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < fish.Width; x++)
                {
                    // Lower at his head than at his tail, and a ripple along it.
                    double along = west ? 1 - x / (double)fish.Width : x / (double)fish.Width;
                    if (y < rows - 7 + 7 * along + 0.9 * Math.Sin(x * 0.8) && fish.GetPixel(x, y) is { A: > 0 } p) cut.SetPixel(x, y, p);
                }
        }
        return cut;
    }
    readonly Dictionary<(PixelCanvas, int), PixelCanvas> above = [];

    /// <summary>What hangs over the bar of the tavern once it is earned (decision 0156): Grandfather in oils, 0; the ship's bell, swung to the left, still and to the right, 1 to 3.</summary>
    public PixelCanvas Hung(int which) => hung[which] ??= PackedPicture.Of(FishDrawings.Hung(which));
    readonly PixelCanvas?[] hung = new PixelCanvas?[4];

    /// <summary>A fish tiny, as it swims behind glass (decision 0159), its head to the east, or mirrored to the west. Its middle is the picture's.</summary>
    public PixelCanvas Tiny(FishKind kind, bool west)
    {
        int at = 2 * Place(kind) + (west ? 1 : 0);
        return tinies[at] ??= west ? Sprites.Mirrored(Tiny(kind, false)) : PackedPicture.Of(FishDrawings.Tiny(Place(kind)));
    }
    readonly PixelCanvas?[] tinies = new PixelCanvas?[2 * Fishes.All.Length];

    /// <summary>What they swim in, whole and then what of it lies before them: a bowl, 0 and 1.</summary>
    public PixelCanvas Glass(int which) => glass[which] ??= PackedPicture.Of(FishDrawings.Glass(which));
    readonly PixelCanvas?[] glass = new PixelCanvas?[2];

    /// <summary>A light that is drawn behind something held up, in another colour: the rays about a rare fish.</summary>
    public PixelCanvas Coloured(PixelCanvas light, Rgba tone)
    {
        if (coloured.TryGetValue((light, tone), out PixelCanvas? made)) return made;
        made = new PixelCanvas(light.Width, light.Height);
        for (int y = 0; y < light.Height; y++)
            for (int x = 0; x < light.Width; x++)
                if (light.GetPixel(x, y) is { A: > 0 } p) made.SetPixel(x, y, tone.WithAlpha(p.A));
        return coloured[(light, tone)] = made;
    }
    readonly Dictionary<(PixelCanvas, Rgba), PixelCanvas> coloured = [];

    /// <summary>One pixel of a colour: the rod and the line are drawn of them.</summary>
    public PixelCanvas Dot(Rgba tone)
    {
        if (!dots.TryGetValue(tone, out PixelCanvas? dot))
        {
            dots[tone] = dot = new PixelCanvas(1, 1);
            dot.SetPixel(0, 0, tone);
        }
        return dot;
    }
    readonly Dictionary<Rgba, PixelCanvas> dots = [];
}
