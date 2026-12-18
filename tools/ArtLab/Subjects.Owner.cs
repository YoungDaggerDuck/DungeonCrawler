// Ours beside the owner's own pictures of a meadow (decision 0077; milestone 17). The owner drew the meadow they want
// and said it may be followed closely, so for each part cut from their two pictures (the group 'owner' of parts.json)
// the lab sets ours beside it and matches the two (Matches.cs):
//
//   a thing     ours painted in its setting: on our own grass, in a canvas the size of the owner's part, its foot where
//               the owner's is (the part's mark 'foot'), with its shadow, under the mean day; its own pixels are its shape
//   grass       a stretch of ours, under the mean day
//   a screen    a meadow's middle as the game shows it, lit by the game's own light field (LitScreen), the game's size
//
// The hub is Subjects.cs. The sheets are owner.png (every thing, theirs beside ours) and meadow.png (the screens),
// written by Lab.Report.Owner.cs. Which of our things stands beside which part is the table Beside below: a part with no
// line there is not yet painted, and a test holds the list of those, which may only shrink.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Gen;
using Game.Worlds;
using Game.Rendering;

namespace ArtLab;

public static partial class Subjects
{
    /// <summary>
    /// The day on the mean over a meadow: the sun's warm white times the cloud shadow's mean (Daylight.Drift at half its
    /// depth). Ours is put under it to be set beside the owner's pictures, which show a meadow lit.
    /// </summary>
    public static readonly Rgba MeanDay = MeanDayOf();

    static Rgba MeanDayOf()
    {
        int share = (int)Math.Round(256 * (1 - Daylight.Drift / 2));
        return Daylight.Sun.Scaled(share, share, share);
    }

    /// <summary>Which object of ours stands beside which part of the owner's pictures: its kind and which of its designs.</summary>
    public static readonly (string Part, ushort Kind, int Design)[] Beside =
    [
        ("owner-tree-broad-a", Tiles.LeafTree, 0),
        ("owner-tree-broad-b", Tiles.LeafTree, 1),
        ("owner-tree-broad-c", Tiles.LeafTree, 2),
        ("owner-tree-young", Tiles.YoungTree, 0),
        ("owner-tree-bushy", Tiles.YoungTree, 2),
        ("owner-birch", Tiles.Birch, 0),
        ("owner-birch-gold", Tiles.GoldenBirch, 1),
        ("owner-spruce-a", Tiles.Spruce, 0),
        ("owner-spruce-b", Tiles.Spruce, 1),
        ("owner-spruce-young", Tiles.YoungSpruce, 0),
        ("owner-stump", Tiles.TreeStump, 0),
        ("owner-bush", Tiles.Bush, 0),
        ("owner-boulder", Tiles.Boulder, 0),
        ("owner-bush-white", Tiles.Bush, 3),
        ("owner-fern", Tiles.Fern, 0),
        ("owner-boulders", Tiles.Boulder, 2),
        ("owner-boulders-mossy", Tiles.Boulder, 3),
        ("owner-mushrooms", Tiles.Mushrooms, 1),
        ("owner-log-a", Tiles.LogWest, 0),
        ("owner-log-b", Tiles.LogShortWest, 1),
        ("owner-flowers-yellow", Tiles.Flowers, 1),
        ("owner-flowers-white", Tiles.WhiteFlowers, 2),
        ("owner-flowers-pink", Tiles.PinkFlowers, 0),
        ("owner-flowers-magenta", Tiles.MagentaFlowers, 3),
        ("owner-flowers-peach", Tiles.PeachFlowers, 4),
        ("owner-flowers-blue", Tiles.BlueSpikes, 0),
    ];

    // The picture of a design of a kind as it is set beside the owner's: a log whole, as it lies over its tiles, where the
    // kind is a log's west piece; any other thing as the game draws it.
    static Picture ThingOf(ushort kind, int design, ArtLibrary art) => kind is Tiles.LogWest or Tiles.LogShortWest
        ? new Picture(ObjectArt.WholeLog(design, kind == Tiles.LogShortWest), (kind == Tiles.LogShortWest ? ObjectArt.ShortLogWidth : ObjectArt.LogWidth) / 2, ObjectArt.LogHeight)
        : art.Object(kind, PictureOf(kind, design));

    // The number of the picture of a design of a kind, unmirrored, in its middle frame if it has frames of sway.
    static int PictureOf(ushort kind, int design) =>
        design % ObjectArt.Designs(kind) * ObjectArt.Mirrors(kind) * ObjectArt.Frames(kind) + (ObjectArt.Sways(kind) ? 1 : 0);

    // Our pool in its meadow, as painted: sky grass with a pool of two lobes in it, pads on its middle and reeds at its
    // bank; the part so wide and high about the pool's north bank (a part named for the bank), or about its middle.
    static PixelCanvas PoolPatch(string name, int width, int height, ArtLibrary art)
    {
        string[] rows = [.. Enumerable.Repeat(new string('^', 28), 20)];
        string[] pool = ["..&&&&&&&....", ".&&&&&&&&&&&.", "&&&&&&&&&&&&&", ".&&&&&&&&&&&.", "...&&&&&&&..."];
        for (int y = 0; y < pool.Length; y++)
            rows[7 + y] = rows[7 + y][..7] + pool[y].Replace('.', '^') + rows[7 + y][20..];
        World world = Map(rows);
        foreach ((int x, int y) in new[] { (11, 9), (12, 9), (15, 9), (16, 10), (12, 10) }) world.SetTile(TileLayer.Object, x, y, Tiles.LilyPads);
        var ground = new PixelCanvas(28 * TS, 20 * TS);
        TerrainPainter.PaintGround(world, ground, 0, 0, 0, 0, 27, 19);
        foreach ((int x, int y) in new[] { (8, 7), (19, 8), (9, 11) })
        {
            Picture reeds = art.Object(Tiles.Reeds);
            ground.DrawImage(reeds.Colour, x * TS + TS / 2 - reeds.OriginX, (y + 1) * TS - reeds.OriginY);
        }
        int cx = 13 * TS + TS / 2, cy = name.Contains("bank", StringComparison.Ordinal) ? 7 * TS + 6 : 9 * TS + TS / 2;
        return Part(ground, cx - width / 2, cy - height / 2, width, height);
    }

    // A stretch of our grass under the sky, as painted: so wide and high, from a place of its own by its name.
    static PixelCanvas GrassPatch(string name, int width, int height)
    {
        const int tiles = 32;
        var ground = new PixelCanvas(tiles * TS, tiles * TS);
        TerrainPainter.PaintGround(Map([.. Enumerable.Repeat(new string('^', tiles), tiles)]), ground, 0, 0, 0, 0, tiles - 1, tiles - 1);
        int room = tiles * TS - 6 * TS;
        int x = 3 * TS + Hash.Below(Hash.Text(name), 1, 0x0A7E, Math.Max(1, room - width)), y = 3 * TS + Hash.Below(Hash.Text(name), 2, 0x0A7E, Math.Max(1, room - height));
        return Part(ground, x, y, width, height);
    }

    /// <summary>
    /// A thing of ours in its setting: on our grass, in a canvas so wide and high, the middle of its foot at a place, its
    /// shadow under it as the game lays one. Gives the setting as painted, and the thing's own pixels alone, its shape.
    /// </summary>
    public static (PixelCanvas Setting, PixelCanvas Shape) InSetting(string name, Picture thing, ArtLibrary art, int width, int height, int footX, int footY)
    {
        PixelCanvas setting = GrassPatch(name, width, height);
        var shape = new PixelCanvas(width, height);
        // The thing's lowest row stands on the foot.
        int bottom = thing.Height - 1;
        while (bottom > 0 && !Enumerable.Range(0, thing.Width).Any(x => thing.Colour.GetPixel(x, bottom).A > 0)) bottom--;
        int left = footX - thing.OriginX, top = footY - bottom;
        setting.Blend = BlendMode.SourceOver;
        if (thing.ShadowWidth > 0)
        {
            PixelCanvas shadow = art.Shadow(thing);
            setting.DrawImage(shadow, footX - shadow.Width / 2, top + thing.Height - shadow.Height / 2);
        }
        setting.DrawImage(thing.Colour, left, top);
        shape.DrawImage(thing.Colour, left, top);
        return (setting, shape);
    }

    /// <summary>
    /// Ours beside the owner's own pictures: each thing that has a line in Beside, in its setting; a stretch of our grass
    /// for each of their stretches; and a screen of a meadow's middle.
    /// </summary>
    public static List<Subject> Owner(ArtLibrary art, IReadOnlyList<Subject> references)
    {
        var subjects = new List<Subject>();
        foreach (Subject part in references.Where(r => r.Group == "owner"))
        {
            string name = part.Name["owner-".Length..];
            if (part.Kind == "owner-grass")
            {
                PixelCanvas grass = GrassPatch(name, 160, 96);
                subjects.Add(new Subject(name, "owner", "owner-grass", grass) { Ours = true, Lit = Under(grass, MeanDay), Against = part.Name });
            }
            if (part.Kind == "owner-water")
            {
                // Our pool beside the owner's pond (review 3, S4): its bank, its middle with its pads, or the whole.
                PixelCanvas pool = PoolPatch(name, part.Picture.Width, part.Picture.Height, art);
                subjects.Add(new Subject(name, "owner", "owner-water", pool) { Ours = true, Lit = Under(pool, MeanDay), Against = part.Name });
            }
            if (part.Kind != "owner-thing") continue;
            (string _, ushort kind, int design) = Beside.FirstOrDefault(b => b.Part == part.Name);
            if (kind == Tiles.None) continue;
            int[] foot = part.Marks.TryGetValue("foot", out int[]? given) ? given : [part.Picture.Width / 2, part.Picture.Height - 3];
            (PixelCanvas setting, PixelCanvas shape) = InSetting(name, ThingOf(kind, design, art), art, part.Picture.Width, part.Picture.Height, foot[0], foot[1]);
            subjects.Add(new Subject(name, "owner", "owner-thing", setting) { Ours = true, Lit = Under(setting, MeanDay), Shape = shape, Against = part.Name });
        }
        subjects.Add(new Subject("meadow-screen", "owner", "owner-scene", MeadowScreen(art)) { Ours = true, Exact = false });
        return subjects;
    }

    /// <summary>The parts of the owner's pictures that show a thing, or grass, and have nothing of ours beside them yet.</summary>
    public static List<string> NotYetPainted(IReadOnlyList<Subject> ours, IReadOnlyList<Subject> references) =>
        [.. references.Where(r => r.Kind is "owner-thing" or "owner-grass" or "owner-water" && !ours.Any(o => o.Against == r.Name)).Select(r => r.Name)];

    /// <summary>Every design of the thing of ours that stands beside a part, each on our grass under the mean day; none if it is not painted yet.</summary>
    public static List<PixelCanvas> DesignsBeside(string part, ArtLibrary art)
    {
        var designs = new List<PixelCanvas>();
        (string _, ushort kind, int _) = Beside.FirstOrDefault(b => b.Part == part);
        if (kind == Tiles.None) return designs;
        for (int design = 0; design < ObjectArt.Designs(kind); design++)
        {
            Picture thing = ThingOf(kind, design, art);
            (PixelCanvas setting, _) = InSetting($"{part}-{design}", thing, art, thing.Width + 12, thing.Height + 10, 6 + thing.OriginX, thing.Height + 3);
            designs.Add(Under(setting, MeanDay));
        }
        return designs;
    }

    /// <summary>The first seed from 1 with a meadow within five plots of the start, its plan, and the meadow nearest the start.</summary>
    public static (Plan Plan, Laid Meadow) FirstMeadow()
    {
        for (int seed = 1; ; seed++)
        {
            var plan = new Plan(seed);
            int index = plan.Structures.IndexOf("meadow");
            if (plan.PlacedIn(-320, -320, 319, 319).Where(l => l.Kind == index).MinBy(l => Math.Abs(l.X) + Math.Abs(l.Y)) is { } meadow) return (plan, meadow);
        }
    }

    /// <summary>
    /// A screen of ours to set beside the owner's: the middle of the first meadow (FirstMeadow), lit by the game's own
    /// light field, the game's size, 480 by 270.
    /// </summary>
    public static PixelCanvas MeadowScreen(ArtLibrary art)
    {
        (Plan plan, Laid meadow) = FirstMeadow();
        (int x, int y) = meadow.Middle;
        PixelCanvas lit = LitScreen(plan, art, x, y, ScreenWide, ScreenHigh);
        return Part(lit, 0, Look.TopRise + 1, 480, 270);
    }
}
