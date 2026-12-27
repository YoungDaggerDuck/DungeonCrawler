// What lies along the shore to be found (decision 0168; ObjectArt.cs is the hub; the drawings are FindDrawings.g.cs, written by tools/mockups/export_finds.py as the owner chose them): each set into the sand, with sand blown up before and behind it and its shade on that. A chest has a picture for each step of its lid and one empty; a cross one
// for each time it has been dug at; a trunk of driftwood comes in three shapes. A clam opens and shuts by the world's clock (Finds.Openness), picture by picture. A chest that lies sunk is no thing that stands: it is seen through the water, blue, half of it the water's own colours, and trembles as what one sees through moving water does; it is laid on
// the sea as a thing's ground is. And the three lamps made of glass floats.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    static bool OfFinds(ushort kind) => kind is >= Tiles.SeaChest and <= Tiles.FloatLampBlue;

    /// <summary>True for a find whose picture is its tile's state: how far a chest is open, how often a cross has been dug at.</summary>
    static bool FindByState(ushort kind) => kind is Tiles.SeaChest or Tiles.CaptainsChest or Tiles.SunkenChest or Tiles.BareChest or Tiles.BuriedCross;

    // Counted once: this is asked for each thing near the view in every frame.
    static readonly int chestSteps = FindDrawings.Chest.Length - 1, digs = FindDrawings.Cross.Length, drifts = FindDrawings.Drift.Length, clamSteps = FindDrawings.ClamOpen.Length;

    /// <summary>In how many pictures what lies under water trembles, and how many of them pass in a second.</summary>
    const int Trembles = 8;
    const double TrembleRate = 5;

    static int FindDesigns(ushort kind) => kind switch
    {
        Tiles.SeaChest or Tiles.CaptainsChest or Tiles.SunkenChest => chestSteps,
        Tiles.BareChest => 2,
        Tiles.BuriedCross => digs,
        Tiles.Driftlog => drifts,
        _ => 1,
    };

    static int FindFrames(ushort kind) => kind is Tiles.SunkenChest or Tiles.BareSunkenChest ? Trembles : Tiles.IsClam(kind) ? clamSteps : 1;

    /// <summary>Which frame a find shows: a clam's by how far it is open just now, a sunk thing's by the clock; 0 for any other.</summary>
    public static int FindFrame(ushort kind, int x, int y, double clock)
    {
        if (!Tiles.IsClam(kind)) return FindFrames(kind) == 1 ? 0 : (int)(((long)Math.Floor(clock * TrembleRate) + Hash.Below(x, y, 0xF1A3, Trembles)) % Trembles);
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
            case Tiles.SunkenChest: return Drowned(FindDrawings.Chest[design].Itself, frame);
            case Tiles.BareSunkenChest: return Drowned(FindDrawings.Chest[^1].Itself, frame);
            case Tiles.CoralClam or Tiles.VioletClam or Tiles.CoralClamBare or Tiles.VioletClamBare:
            {
                Drawing clam = (kind switch { Tiles.CoralClam => FindDrawings.CoralClam, Tiles.VioletClam => FindDrawings.VioletClam, Tiles.CoralClamBare => FindDrawings.CoralBare, _ => FindDrawings.VioletBare })[frame];
                PixelCanvas shell = clam.Colour();
                return new Picture(shell, clam.OriginX, clam.OriginY) { Cast = Cast(shell, 7, SeaShade) };
            }
            case Tiles.FloatLampGreen or Tiles.FloatLampAmber or Tiles.FloatLampBlue:
            {
                Drawing lamp = FindDrawings.Lamps[kind - Tiles.FloatLampGreen];
                return new Picture(lamp.Colour(), lamp.OriginX, lamp.OriginY, lamp.Shining()) { ShadowWidth = 12 };
            }
        }
        FindDrawing drawn = kind switch
        {
            Tiles.SeaChest => FindDrawings.Chest[design],
            Tiles.CaptainsChest => FindDrawings.Captain[design],
            Tiles.BareChest => (design == 1 ? FindDrawings.Captain : FindDrawings.Chest)[^1],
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
        int across = Finds.Of(kind) is { } find && find.Wide % 2 == 0 ? Look.TS / 2 : 0;
        return new Picture(drawn.Itself.Colour(), drawn.Itself.OriginX - across, drawn.Itself.OriginY) { Ground = drawn.Behind?.Colour(), Cast = drawn.Shade == null ? null : ShadeOf(drawn.Shade) };
    }

    static PixelCanvas ShadeOf(string[] rows)
    {
        var shade = new PixelCanvas(rows.Max(r => r.Length), rows.Length);
        Rgba tone = SandShade.WithAlpha(CastLight);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] == '#') shade.SetPixel(x, y, tone);
        return shade;
    }

    /// <summary>
    /// A thing that lies on the bed of the shallows, as one sees it through the water: its colours gone over to the water's, and the water's own coming through it; each row of it a pixel aside at times, as the water's surface bends what is under it.
    /// </summary>
    static Picture Drowned(Drawing drawn, int frame)
    {
        PixelCanvas dry = drawn.Colour();
        var wet = new PixelCanvas(dry.Width + 2, dry.Height);
        for (int y = 0; y < dry.Height; y++)
        {
            double bends = Math.Sin(y * 0.62 + frame * 2 * Math.PI / Trembles) + 0.5 * Math.Sin(y * 1.7 - frame * 2 * Math.PI / Trembles);
            int aside = 1 + (bends > 0.95 ? 1 : bends < -0.95 ? -1 : 0);
            for (int x = 0; x < dry.Width; x++)
                if (dry.GetPixel(x, y) is { A: > 0 } c) wet.SetPixel(x + aside, y, new Rgba((byte)(c.R * 0.62 + 10), (byte)(c.G * 0.86 + 30), (byte)(c.B * 0.88 + 30), DrownedAlpha));
        }
        return new Picture(new PixelCanvas(wet.Width, wet.Height), drawn.OriginX + 1, drawn.OriginY) { Ground = wet };
    }

    /// <summary>How much of a sunk thing is seen, the rest being the water over it.</summary>
    const byte DrownedAlpha = 150;
}
