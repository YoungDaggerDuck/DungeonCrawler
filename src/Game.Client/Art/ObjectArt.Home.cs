// What a home is furnished with (decisions 0207 and 0209; ObjectArt.cs is the hub; the drawings are HomeDrawings.g.cs, written by tools/mockups/export_home.py): the chests, two tiles broad each, after the chest the bells give up in the Blushgrove. What a chest's owner chose for its lid is laid into it, a line of shade under it, and goes up with the lid as far as one sees the
// top of that. A chest is painted whole and cut where its two tiles meet, as a great lump of ore is, so that each half is lit from its own tile and no line runs between them. So is a bed, whose front row of tiles shows all of it; the last of them is a tile broad.

using Engine.Graphics;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Art;

public static partial class ObjectArt
{
    // How a chest may look: shut, a quarter open and half open with each logo or none, and further open, where no logo is seen. Each is two pictures, its west half and its east one.
    static readonly int logos = Logos.All.Length + 1, chestLooks = HomeDrawings.LogoUp.Length * logos + Tiles.LidOpen + 1 - HomeDrawings.LogoUp.Length;

    // How many of a logo's rows there is room for in a lid, and how dark what lies right under it is.
    const int LogoRoom = 12;
    const double LogoShade = 0.62;

    // Right under a chest it is dark, on whatever it stands: a line along its front, between its feet and a little past them.
    static readonly Rgba footDark = Rgba.Hex("#1c1430").WithAlpha(96);

    // And, after all of those, as one of the lands looks that nobody has opened, by its line of FoundChests (decision 0212).
    static int HomeChestDesigns => 2 * (chestLooks + FoundChests.All.Length);

    /// <summary>Which picture a chest for a home shows at one of its two tiles: by the logo its west tile's state says, and how far the lid is up that its east one's does.</summary>
    static int HomeChestAt(World world, ushort kind, int x, int y)
    {
        int east = Tiles.PartOf(kind, world.GetState(TileLayer.Object, x, y)).East;
        if (Chests.SealAt(world, x - east, y) is >= 0 and var line && line < FoundChests.All.Length) return 2 * (chestLooks + line) + east;
        int lid = Math.Min(Chests.LidAt(world, x - east, y), Tiles.LidOpen), logo = Math.Min(Chests.LogoAt(world, x - east, y), logos - 1), shown = HomeDrawings.LogoUp.Length;
        return 2 * (lid < shown ? lid * logos + logo : shown * logos + lid - shown) + east;
    }

    static Picture HomeChestPicture(ushort kind, int design)
    {
        int look = design / 2, shown = HomeDrawings.LogoUp.Length, lid = look < shown * logos ? look / logos : look - shown * logos + shown, logo = look < shown * logos ? look % logos : 0;
        Drawing drawn = look >= chestLooks ? HomeDrawings.ChestsSealed[FoundChests.PictureOf(look - chestLooks)] : HomeDrawings.Chests[(kind - Tiles.OakChest) * (Tiles.LidOpen + 1) + lid];
        if (look >= chestLooks) logo = 0;
        const int beside = 2, below = 2;
        int left = drawn.OriginX + beside, foot = drawn.OriginY, wide = drawn.Width + 2 * beside, high = drawn.Height + below;
        PixelCanvas chest = Placed(drawn.Colour(), wide, high, beside, 0), ground = new(wide, high);
        if (logo > 0) Inlay(chest, HomeDrawings.Logos[logo - 1], left, foot, lid);
        for (int y = foot - 3; y <= foot; y++)
            for (int x = beside + (y == foot ? 1 : 0); x < wide - beside + (y == foot - 1 ? 1 : 0); x++) ground.SetPixel(x, y, footDark);
        PixelCanvas cast = Cast(chest, 7, ShadePlum);
        PixelCanvas? shines = drawn.Shining() is { } own ? Placed(own, wide, high, beside, 0) : null;
        bool west = design % 2 == 0;
        int from = west ? 0 : left, across = west ? left : wide - left;
        return new Picture(Crop(chest, from, across), west ? left - Look.TS / 2 : Look.TS / 2, foot, shines == null ? null : Crop(shines, from, across)) { Ground = Crop(ground, from, across), Cast = Crop(cast, from, west ? across : cast.Width - left) };
    }

    // A bed's pictures: with nobody in it, and with somebody, each half of it in turn, and of each a frame for either end of a breath.
    static int BedAt(World world, ushort kind, int x, int y)
    {
        byte state = world.GetState(TileLayer.Object, x, y);
        return (Tiles.OwnOf(state) > 0 ? Tiles.Of(kind).Wide : 0) + Tiles.PartOf(kind, state).East;
    }

    /// <summary>Which end of a breath it is, for a bed with somebody in it: they breathe slowly, in and out again in three seconds.</summary>
    public static int BreathAt(double clock) => clock % 3 < 1.4 ? 1 : 0;

    static Picture BedPicture(ushort kind, int design, int breath)
    {
        int broad = Tiles.Of(kind).Wide;
        Drawing drawn = design < broad ? HomeDrawings.Beds[kind - Tiles.MossBed] : HomeDrawings.BedsSlept[2 * (kind - Tiles.MossBed) + breath];
        design %= broad;
        PixelCanvas bed = drawn.Colour(), cast = Cast(bed, 7, ShadePlum);
        if (Tiles.Of(kind).Wide == 1) return new Picture(bed, drawn.OriginX, drawn.OriginY) { Cast = cast };
        bool west = design == 0;
        int left = drawn.OriginX, from = west ? 0 : left, across = west ? left : bed.Width - left;
        return new Picture(Crop(bed, from, across), west ? left - Look.TS / 2 : Look.TS / 2, drawn.OriginY) { Cast = Crop(cast, from, west ? across : cast.Width - left) };
    }

    /// <summary>How far up from the foot of a bed the chin is of whoever lies in it, in art pixels: over the edge of what they lie under.</summary>
    public static int PillowOf(ushort bed) => bed == Tiles.Bedroll ? 28 : 31;

    /// <summary>What the player leaves where they fall (decision 0210): a rucksack, and a lantern on a stick that burns.</summary>
    public static Picture PaintPack()
    {
        Drawing drawn = HomeDrawings.Packs[0];
        PixelCanvas pack = drawn.Colour();
        return new Picture(pack, drawn.OriginX, drawn.OriginY, drawn.Shining()) { Cast = Cast(pack, 7, ShadePlum) };
    }

    // Lays a logo into a lid, its middle over the line where the chest's two tiles meet, as much of it as is seen with the lid so far up.
    static void Inlay(PixelCanvas chest, string[] logo, int middle, int foot, int lid)
    {
        int west = middle - (logo[0].Length + 1) / 2, top = (LogoRoom - logo.Length) / 2, first = foot - HomeDrawings.LogoUp[lid];
        for (int r = 0; r < HomeDrawings.LogoRows[lid].Length; r++)
        {
            int row = HomeDrawings.LogoRows[lid][r] - top;
            if (row < 0 || row > logo.Length) continue;
            for (int x = 0; x < logo[0].Length; x++)
            {
                char tone = row < logo.Length ? logo[row][x] : '.';
                if (tone != '.') chest.SetPixel(west + x, first + r, LogoTone(tone));
                else if (row > 0 && logo[row - 1][x] != '.' && chest.GetPixel(west + x, first + r) is { A: > 0 } wood)
                    chest.SetPixel(west + x, first + r, new Rgba((byte)(wood.R * LogoShade), (byte)(wood.G * LogoShade), (byte)(wood.B * LogoShade)));
            }
        }
    }

    static readonly Rgba[] logoTones = [.. HomeDrawings.LogoTones.Select(Rgba.Hex)];

    static Rgba LogoTone(char letter) => logoTones[HomeDrawings.LogoLetters.IndexOf(letter)];

    /// <summary>What the logos are called in the order they were drawn in: that of Content's Logos (HomeChestTests).</summary>
    public static IReadOnlyList<string> LogoNames => HomeDrawings.LogoNames;

    /// <summary>A logo by itself, for the window it is chosen in, by its number from 1.</summary>
    public static PixelCanvas PaintLogo(int logo)
    {
        string[] rows = HomeDrawings.Logos[logo - 1];
        var picture = new PixelCanvas(rows[0].Length, rows.Length);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] != '.') picture.SetPixel(x, y, LogoTone(rows[y][x]));
        return picture;
    }
}
