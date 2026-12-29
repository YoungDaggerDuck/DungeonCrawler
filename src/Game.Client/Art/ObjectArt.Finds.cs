// What lies along the shore to be found, and the chests (decisions 0168 and 0169; ObjectArt.cs is the hub; the drawings are FindDrawings.g.cs, written by tools/mockups/export_finds.py as the owner chose them): each set into the sand, with sand blown up before and behind it and its shade on it. A chest has nine pictures, by how far its lid is up and whether anything shines in it,
// and nine more for where it stands on any other ground, with no sand about it. The cross and the hole dug at it lie in the sand, all of them, and one walks over them; its flag alone stands. A trunk of driftwood comes in three shapes. A clam opens and shuts by the world's clock (Finds.Openness), picture by picture, and stands deep in the
// water: what of it is over the water stands there as anything does, and what is under it is laid over the sea as a thing's ground is, the water's colour the deeper it lies, and trembles. And the three lamps made of glass floats.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art;

public static partial class ObjectArt
{
    static bool OfFinds(ushort kind) => kind is >= Tiles.SeaChest and <= Tiles.FloatLampBlue or Tiles.CampChest;

    /// <summary>True for what shows its tile's state: how far a chest is open, how often a cross has been dug at.</summary>
    static bool FindByState(ushort kind) => Tiles.IsChest[kind] || Tiles.IsBed(kind) || kind == Tiles.BuriedCross;

    // Counted once: this is asked for each thing near the view in every frame.
    static readonly int chestDesigns = FindDrawings.Chest.Length, digs = FindDrawings.Cross.Length, drifts = FindDrawings.Drift.Length, clamSteps = FindDrawings.ClamOpen.Length;

    /// <summary>In how many pictures what lies under water trembles, and how many of them pass in a second.</summary>
    const int Trembles = 4;
    const double TrembleRate = 3.5;

    static int FindDesigns(ushort kind) => Tiles.IsChest[kind] ? 2 * chestDesigns : kind switch
    {
        Tiles.BuriedCross => digs,
        Tiles.Driftlog => drifts,
        _ => 1,
    };

    // Which of its pictures a chest shows: shut, or its lid so far up with what shines in it or with nothing that does; and the like of that with no sand about it.
    static int ChestDesign(byte state, bool inSand)
    {
        int lid = Math.Min(Tiles.LidOf(state), Tiles.LidOpen);
        return (lid > 0 && (state & Tiles.Plain) != 0 ? Tiles.LidOpen + lid : lid) + (inSand ? 0 : chestDesigns);
    }

    // On the sand of the shore, with nothing laid over it.
    static bool InSand(World world, int x, int y) => world.GetTile(TileLayer.Ground, x, y) is Tiles.ShoreSand or Tiles.DriftSand or Tiles.SkySilt && world.GetTile(TileLayer.Floor, x, y) == Tiles.None;

    static int FindFrames(ushort kind) => Tiles.IsClam(kind) ? clamSteps * Trembles : 1;

    /// <summary>Which frame a find shows: a clam's by how far it is open just now and how the water bends what of it lies under it; 0 for any other.</summary>
    public static int FindFrame(ushort kind, int x, int y, double clock) => !Tiles.IsClam(kind) ? 0
        : ClamStep(x, y, clock) + clamSteps * (int)(((long)Math.Floor(clock * TrembleRate) + Hash.Below(x, y, 0xF1A3, Trembles)) % Trembles);

    /// <summary>Which of a clam's pictures is nearest to how far it is open just now.</summary>
    public static int ClamStep(int x, int y, double clock)
    {
        double open = Finds.Openness(clock, x, y);
        int best = 0;
        for (int k = 1; k < clamSteps; k++)
            if (Math.Abs(FindDrawings.ClamOpen[k] - open) < Math.Abs(FindDrawings.ClamOpen[best] - open)) best = k;
        return best;
    }

    static Picture FindPicture(ushort kind, int design, int frame)
    {
        if (Tiles.Of(kind).Unseen) return new Picture(new PixelCanvas(1, 1), 0, 1);
        switch (kind)
        {
            case Tiles.CoralClam or Tiles.VioletClam or Tiles.CoralClamBare or Tiles.VioletClamBare:
            {
                FindDrawing clam = (kind switch { Tiles.CoralClam => FindDrawings.CoralClam, Tiles.VioletClam => FindDrawings.VioletClam, Tiles.CoralClamBare => FindDrawings.CoralBare, _ => FindDrawings.VioletBare })[frame % clamSteps];
                return new Picture(Aside(clam.Itself.Colour()), clam.Itself.OriginX + 1, clam.Itself.OriginY) { Ground = Drowned(clam.Behind!.Colour(), frame / clamSteps) };
            }
            case Tiles.FloatLampGreen or Tiles.FloatLampAmber or Tiles.FloatLampBlue:
            {
                Drawing lamp = FindDrawings.Lamps[kind - Tiles.FloatLampGreen];
                return new Picture(lamp.Colour(), lamp.OriginX, lamp.OriginY, lamp.Shining()) { ShadowWidth = 12 };
            }
        }
        if (Tiles.IsChest[kind])
        {
            bool captain = kind == Tiles.CaptainsChest;
            if (design < chestDesigns) return Set((captain ? FindDrawings.Captain : FindDrawings.Chest)[design], 0);
            Drawing indoors = (captain ? FindDrawings.CaptainIndoors : FindDrawings.ChestIndoors)[design - chestDesigns].Itself;
            PixelCanvas chest = indoors.Colour();
            return new Picture(chest, indoors.OriginX, indoors.OriginY) { Cast = Cast(chest, 7, ShadePlum) };
        }
        FindDrawing drawn = kind switch
        {
            Tiles.SeaCask => FindDrawings.Cask[0],
            Tiles.LetterBottle => FindDrawings.Bottle[0],
            Tiles.BuriedCross => FindDrawings.Cross[design],
            Tiles.GreatShell => FindDrawings.Conch[0],
            Tiles.NetFloats => FindDrawings.Net[0],
            Tiles.OldBoat => FindDrawings.Boat[0],
            Tiles.OldAnchor => FindDrawings.Anchor[0],
            Tiles.Driftlog => FindDrawings.Drift[design],
            _ => throw new ArgumentException($"There is no picture for the find '{Tiles.Of(kind).Name}'."),
        };
        // A thing two or four tiles broad has its foot in the middle of them all, half a tile east of its own.
        return Set(drawn, Finds.Of(kind) is { } find && find.Wide % 2 == 0 ? Look.TS / 2 : 0);
    }

    // A thing set into the sand: itself, the sand behind it on the ground, and its shade.
    static Picture Set(FindDrawing drawn, int across) =>
        new(drawn.Itself.Colour(), drawn.Itself.OriginX - across, drawn.Itself.OriginY) { Ground = drawn.Behind?.Colour(), Cast = drawn.Shade == null ? null : ShadeOf(drawn.Shade) };

    static PixelCanvas ShadeOf(string[] rows)
    {
        var shade = new PixelCanvas(rows.Max(r => r.Length), rows.Length);
        Rgba tone = SandShade.WithAlpha(CastLight);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] == '#') shade.SetPixel(x, y, tone);
        return shade;
    }

    // What of a thing lies under water, as one sees it through the water: each row of it a pixel aside at times, as the water's surface bends what is under it. Its colours are the drawing's, which knows how deep each pixel lies; the sea that is painted under it comes through a little.
    static PixelCanvas Drowned(PixelCanvas dry, int frame)
    {
        var wet = new PixelCanvas(dry.Width + 2, dry.Height);
        for (int y = 0; y < dry.Height; y++)
        {
            double bends = Math.Sin(y * 0.62 + frame * 2 * Math.PI / Trembles) + 0.5 * Math.Sin(y * 1.7 - frame * 2 * Math.PI / Trembles);
            int aside = 1 + (bends > 0.95 ? 1 : bends < -0.95 ? -1 : 0);
            for (int x = 0; x < dry.Width; x++)
                if (dry.GetPixel(x, y) is { A: > 0 } c) wet.SetPixel(x + aside, y, c.WithAlpha(DrownedAlpha));
        }
        return wet;
    }

    // The same picture with a pixel of room on either side, so that it has one corner with what is under water.
    static PixelCanvas Aside(PixelCanvas of)
    {
        var wide = new PixelCanvas(of.Width + 2, of.Height);
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++) wide.SetPixel(x + 1, y, of.GetPixel(x, y));
        return wide;
    }

    /// <summary>How much of a sunk thing is seen, the rest being the water over it.</summary>
    const byte DrownedAlpha = 218;
}
